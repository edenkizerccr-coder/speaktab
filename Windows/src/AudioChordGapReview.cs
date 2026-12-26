using System;
using System.Collections.Generic;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    // The model sometimes marks a ringing, sparsely voiced chord as unknown.
    // Review only those intervals. Require multiple independent, stable pitches
    // before giving a name, and report a fifth when a third cannot be heard.
    internal sealed class AudioChordGapReview
    {
        private const double HopSeconds = 0.20;
        private static readonly string[] Roots = { "C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B" };

        private readonly int rate;
        private readonly double[] window, real, imaginary, magnitude;
        private readonly double[] chroma = new double[12];
        private readonly double[] low = new double[12];
        private readonly List<Peak> peaks = new List<Peak>();

        private struct Peak
        {
            public double Frequency, Strength;
        }

        private struct Evidence
        {
            public int Root, Third;
            public bool Active;
        }

        private AudioChordGapReview(int sampleRate)
        {
            rate = sampleRate;
            int size = 512;
            while (size < 0.30 * rate && size < 32768) size *= 2;
            window = new double[size];
            real = new double[size];
            imaginary = new double[size];
            magnitude = new double[size / 2 + 1];
            for (int i = 0; i < size; i++)
                window[i] = 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / (size - 1));
        }

        internal static List<AudioChordSegment> Review(List<AudioChordSegment> spans, float[] mono, int sampleRate, CancellationToken token)
        {
            var result = new List<AudioChordSegment>(spans.Count);
            AudioChordGapReview reviewer = null;
            foreach (AudioChordSegment span in spans)
            {
                token.ThrowIfCancellationRequested();
                if ((span.Chord != "N" && span.Chord != "X") || span.End - span.Start < 3 * HopSeconds)
                {
                    result.Add(span);
                    continue;
                }
                if (reviewer == null) reviewer = new AudioChordGapReview(sampleRate);
                reviewer.ReviewGap(span, mono, result, token);
            }
            return result;
        }

        private void ReviewGap(AudioChordSegment span, float[] samples, List<AudioChordSegment> result, CancellationToken token)
        {
            int count = (int)Math.Ceiling((span.End - span.Start) / HopSeconds);
            var frames = new Evidence[count];
            // Analyze only samples within this unknown interval so chords already
            // identified by the model cannot leak into our first or last frame.
            int first = Math.Max(0, (int)Math.Round(span.Start * rate));
            int last = Math.Min(samples.Length, (int)Math.Round(span.End * rate));
            for (int i = 0; i < count; i++)
            {
                token.ThrowIfCancellationRequested();
                int center = (int)Math.Round((span.Start + (i + 0.5) * HopSeconds) * rate);
                frames[i] = Listen(samples, center, first, last);
            }

            // Bridge one uncertain frame only when both immediately adjacent
            // observations support the same root. Do not invent missing thirds.
            for (int i = 1; i + 1 < count; i++)
                if (frames[i].Active && frames[i].Root < 0 && frames[i - 1].Root >= 0 &&
                    frames[i - 1].Root == frames[i + 1].Root)
                    frames[i].Root = frames[i - 1].Root;

            double cursor = span.Start;
            for (int start = 0; start < count; )
            {
                int root = frames[start].Root, major = 0, minor = 0, end = start;
                while (end < count && frames[end].Root == root)
                {
                    // The same root can change from major to minor. Split only
                    // on a sustained conflicting third, not on one passing note.
                    int third = frames[end].Third;
                    if (end + 2 < count && ((third == 3 && major >= 3) || (third == 4 && minor >= 3)) &&
                        frames[end + 1].Root == root && frames[end + 1].Third == third &&
                        frames[end + 2].Root == root && frames[end + 2].Third == third) break;
                    if (frames[end].Third == 4) major++;
                    if (frames[end].Third == 3) minor++;
                    end++;
                }
                double from = span.Start + start * HopSeconds;
                double to = Math.Min(span.End, span.Start + end * HopSeconds);
                if (root >= 0 && to - from >= 0.75)
                {
                    int votes = (end - start + 1) / 2;
                    string quality = major >= votes && major > minor ? "maj" :
                                     minor >= votes && minor > major ? "min" : "5";
                    Add(result, cursor, from, span.Chord);
                    Add(result, from, to, Roots[root] + ":" + quality);
                    cursor = to;
                }
                start = end;
            }
            Add(result, cursor, span.End, span.Chord);
        }

        private static void Add(List<AudioChordSegment> result, double start, double end, string label)
        {
            if (end > start)
                result.Add(new AudioChordSegment { Start = start, End = end, Chord = label });
        }

        private Evidence Listen(float[] samples, int center, int first, int last)
        {
            var unknown = new Evidence { Root = -1 };
            int offset = center - window.Length / 2;
            double energy = 0, cellEnergy = 0;
            int cellRadius = (int)Math.Round(HopSeconds * rate / 2);
            for (int i = 0; i < window.Length; i++)
            {
                int j = offset + i;
                double value = j >= first && j < last ? samples[j] * window[i] : 0;
                energy += value * value;
                if (Math.Abs(j - center) < cellRadius) cellEnergy += value * value;
                real[i] = value;
                imaginary[i] = 0;
            }
            if (cellEnergy < 2 * cellRadius * 0.000001 || energy < window.Length * 0.000001) return unknown;
            unknown.Active = true;
            AudioChordAnalyzer.Fft(real, imaginary);
            int min = Math.Max(2, (int)(32.0 * window.Length / rate));
            int max = Math.Min(magnitude.Length - 2, (int)(700.0 * window.Length / rate));
            double largest = 0;
            for (int k = min - 1; k <= max + 1; k++)
            {
                magnitude[k] = Math.Sqrt(real[k] * real[k] + imaginary[k] * imaginary[k]);
                largest = Math.Max(largest, magnitude[k]);
            }
            Array.Clear(chroma, 0, chroma.Length);
            Array.Clear(low, 0, low.Length);
            peaks.Clear();
            for (int k = min; k <= max; k++)
            {
                double strength = magnitude[k], a = magnitude[k - 1], b = magnitude[k + 1];
                if (strength <= 0 || strength < largest * 0.07 || strength <= a || strength < b) continue;
                // Parabolic interpolation on the log spectrum resolves low guitar pitches between FFT bins.
                double left = Math.Log(Math.Max(1e-12, a) / strength);
                double right = Math.Log(Math.Max(1e-12, b) / strength);
                double shift = 0.5 * (left - right) / (left + right);
                double frequency = (k + shift) * rate / window.Length;
                double midi = 69 + 12 * Math.Log(frequency / 440, 2);
                int note = (int)Math.Round(midi);
                if (Math.Abs(midi - note) > 0.30) continue;
                // A single sung or played note has many harmonics. Those are not
                // evidence of a second note, even when they land on a chord tone.
                bool overtone = false;
                foreach (Peak lower in peaks)
                {
                    double ratio = frequency / lower.Frequency;
                    double harmonic = Math.Round(ratio);
                    if (harmonic >= 2 && harmonic <= 12 && Math.Abs(ratio / harmonic - 1) < 0.018 &&
                        lower.Strength >= strength * 0.12)
                    {
                        overtone = true;
                        break;
                    }
                }
                peaks.Add(new Peak { Frequency = frequency, Strength = strength });
                if (overtone) continue;
                int pc = note % 12;
                chroma[pc] = Math.Max(chroma[pc], strength);
                if (frequency <= 260) low[pc] = Math.Max(low[pc], strength);
            }

            int bestRoot = -1, bestThird = 0;
            double best = 0, runnerUp = 0, total = 0;
            foreach (double value in chroma) total += value;
            for (int root = 0; root < 12; root++)
            {
                int fifth = (root + 7) % 12;
                double pair = Math.Min(chroma[root], chroma[fifth]);
                if (pair < largest * 0.13 || pair <= 0) continue;
                double major = chroma[(root + 4) % 12], minor = chroma[(root + 3) % 12];
                double third = Math.Max(major, minor);
                bool hasThird = third >= largest * 0.14 && third >= 1.8 * Math.Min(major, minor);
                // A bare fifth should have both independently sounding low notes.
                // This avoids treating a high voice and its upper partials as a chord.
                if (!hasThird && Math.Min(low[root], low[fifth]) < largest * 0.12) continue;
                double tones = chroma[root] + chroma[fifth] + (hasThird ? third : 0);
                if (tones < total * 0.64) continue;
                double score = pair + 0.35 * tones + (hasThird ? 0.5 * third : 0);
                if (score > best)
                {
                    runnerUp = best;
                    best = score;
                    bestRoot = root;
                    bestThird = hasThird ? (major > minor ? 4 : 3) : 0;
                }
                else runnerUp = Math.Max(runnerUp, score);
            }
            if (bestRoot < 0 || best < 1.12 * runnerUp) return unknown;
            return new Evidence { Root = bestRoot, Third = bestThird, Active = true };
        }
    }
}

