using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    public sealed class AudioChordSegment
    {
        public double Start;
        public double End;
        public string Chord;
    }

    public sealed class AudioChordAnalysisResult
    {
        public BeatChart Chart;
        public double DurationSeconds;
        public double Bpm;
        public int KeyRoot;
        public bool KeyMinor;
        public string KeyName;
        public List<AudioChordSegment> Segments = new List<AudioChordSegment>();
        public string Notice;
    }

    // Estimates a chord chart from a PCM WAV recording with a small, local
    // chroma + template + Viterbi analysis. It does not use a neural model or
    // a network service. Results are practice estimates, not verified
    // transcriptions: the UI labels them as provisional and keeps the source
    // audio unchanged.
    public static class AudioChordAnalyzer
    {
        private const int TargetRate = 22050;
        private const int FftSize = 8192;
        private const int HopSize = 2048;
        private const double MinChordSeconds = 0.40;
        private const double SilenceRms = 0.0012;
        private const int MaxMeasures = 500;

        private sealed class ChordTemplate
        {
            public string Name;
            public double[] Vector;
            public double Penalty;
        }

        private static readonly string[] PitchNames = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };
        private static readonly string[] ItalianPitchNames = { "Do", "Do#", "Re", "Re#", "Mi", "Fa", "Fa#", "Sol", "Sol#", "La", "La#", "Si" };
        private static readonly double[] MajorProfile = { 6.35, 2.23, 3.48, 2.33, 4.38, 4.09, 2.52, 5.19, 2.39, 3.66, 2.29, 2.88 };
        private static readonly double[] MinorProfile = { 6.33, 2.68, 3.52, 5.38, 2.60, 3.53, 2.54, 4.75, 3.98, 2.69, 3.34, 3.17 };
        private static readonly ChordTemplate[] Templates = BuildTemplates();

        public static AudioChordAnalysisResult Analyze(string path, Action<int> progress, CancellationToken token)
        {
            if (String.IsNullOrWhiteSpace(path)) throw new ArgumentException("An audio file path is required.", "path");
            if (!File.Exists(path)) throw new FileNotFoundException("The audio file could not be found.", path);
            Report(progress, 2);
            int originalRate;
            float[] samples = LoadWavMono(path, TargetRate, out originalRate);
            if (samples.Length == 0) throw new InvalidDataException("The audio file contains no samples.");
            Report(progress, 8);
            AudioChordAnalysisResult result = AnalyzeSamples(samples, TargetRate, progress, token);
            result.Chart.AudioSourcePath = path;
            result.Chart.AudioChordCues = result.Segments;
            return result;
        }

        // Public for probes and future decoders. Samples are mono at sampleRate.
        public static AudioChordAnalysisResult AnalyzeSamples(float[] samples, int sampleRate, Action<int> progress, CancellationToken token)
        {
            if (samples == null) throw new ArgumentNullException("samples");
            if (sampleRate <= 0) throw new ArgumentOutOfRangeException("sampleRate");
            if (samples.Length < 512) throw new InvalidDataException("The audio is too short to analyze.");
            token.ThrowIfCancellationRequested();
            float[] mono = sampleRate == TargetRate ? samples : Resample(samples, sampleRate, TargetRate);
            int frameCount = (mono.Length + HopSize - 1) / HopSize;
            int half = FftSize / 2;
            double hopSeconds = (double)HopSize / TargetRate;

            double[] window = new double[FftSize];
            for (int i = 0; i < FftSize; i++)
                window[i] = 0.5 - 0.5 * Math.Cos(2.0 * Math.PI * i / (FftSize - 1));

            int[] binPc1 = new int[half + 1];
            int[] binPc2 = new int[half + 1];
            double[] binW1 = new double[half + 1];
            double[] binW2 = new double[half + 1];
            for (int k = 0; k <= half; k++)
            {
                double frequency = (double)k * TargetRate / FftSize;
                if (frequency < 55.0 || frequency > 2200.0) continue;
                double midi = 69.0 + 12.0 * Math.Log(frequency / 440.0) / Math.Log(2.0);
                int low = (int)Math.Floor(midi);
                double fraction = midi - low;
                binPc1[k] = ((low % 12) + 12) % 12;
                binPc2[k] = (((low + 1) % 12) + 12) % 12;
                binW1[k] = 1.0 - fraction;
                binW2[k] = fraction;
            }

            double[][] chromaFrames = new double[frameCount][];
            bool[] silentFrames = new bool[frameCount];
            double[] onset = new double[frameCount];
            double[] previousMagnitude = new double[half + 1];
            double[] magnitude = new double[half + 1];
            double[] re = new double[FftSize];
            double[] im = new double[FftSize];

            for (int frame = 0; frame < frameCount; frame++)
            {
                token.ThrowIfCancellationRequested();
                int start = frame * HopSize;
                double energy = 0.0;
                for (int i = 0; i < FftSize; i++)
                {
                    int source = start + i;
                    double sample = source < mono.Length ? mono[source] : 0.0;
                    energy += sample * sample;
                    re[i] = sample * window[i];
                    im[i] = 0.0;
                }
                int available = Math.Min(FftSize, mono.Length - start);
                double rms = Math.Sqrt(energy / Math.Max(1, available));
                silentFrames[frame] = rms < SilenceRms;
                Fft(re, im);

                double flux = 0.0;
                double[] chroma = new double[12];
                for (int k = 1; k <= half; k++)
                {
                    double mag = Math.Sqrt(re[k] * re[k] + im[k] * im[k]);
                    magnitude[k] = mag;
                    double difference = mag - previousMagnitude[k];
                    if (difference > 0.0) flux += difference;
                    int pc1 = binPc1[k];
                    if (pc1 >= 0 && mag > 0.0)
                    {
                        chroma[pc1] += mag * binW1[k];
                        chroma[binPc2[k]] += mag * binW2[k];
                    }
                }
                onset[frame] = flux;
                double norm = 0.0;
                for (int c = 0; c < 12; c++) norm += chroma[c] * chroma[c];
                norm = Math.Sqrt(norm);
                if (norm > 1e-12 && !silentFrames[frame])
                    for (int c = 0; c < 12; c++) chroma[c] /= norm;
                else
                    for (int c = 0; c < 12; c++) chroma[c] = 0.0;
                chromaFrames[frame] = chroma;
                double[] swap = previousMagnitude;
                previousMagnitude = magnitude;
                magnitude = swap;
                if ((frame & 31) == 0) Report(progress, 8 + (int)(72.0 * frame / Math.Max(1, frameCount)));
            }

            Report(progress, 82);
            int stateCount = Templates.Length + 1; // last state is "no chord"
            int noChordState = Templates.Length;
            double[,] back = new double[frameCount, stateCount];
            int[,] backIndex = new int[frameCount, stateCount];
            double[] previous = new double[stateCount];
            double[] current = new double[stateCount];
            int[] stateAtFrame = new int[frameCount];
            for (int frame = 0; frame < frameCount; frame++)
            {
                double[] chroma = chromaFrames[frame];
                bool silent = silentFrames[frame];
                double hidden = -0.25;
                double noChord = silent ? 0.62 : -0.35;
                double globalBest = Double.NegativeInfinity;
                int globalBestIndex = 0;
                if (frame > 0)
                {
                    for (int s = 0; s < stateCount; s++)
                        if (previous[s] > globalBest) { globalBest = previous[s]; globalBestIndex = s; }
                }
                for (int s = 0; s < stateCount; s++)
                {
                    double emission;
                    if (s == noChordState) emission = noChord;
                    else if (silent || chroma == null) emission = hidden;
                    else
                    {
                        double dot = 0.0;
                        double[] vector = Templates[s].Vector;
                        for (int c = 0; c < 12; c++) dot += chroma[c] * vector[c];
                        emission = dot - Templates[s].Penalty;
                    }
                    if (frame == 0)
                    {
                        current[s] = emission;
                        back[frame, s] = 0.0;
                        backIndex[frame, s] = s;
                    }
                    else
                    {
                        double stay = previous[s] + 0.14;
                        if (stay >= globalBest)
                        {
                            current[s] = stay + emission;
                            backIndex[frame, s] = s;
                        }
                        else
                        {
                            current[s] = globalBest + emission;
                            backIndex[frame, s] = globalBestIndex;
                        }
                    }
                }
                double[] swap = previous;
                previous = current;
                current = swap;
            }
            int lastState = 0;
            double lastScore = previous[0];
            for (int s = 1; s < stateCount; s++)
                if (previous[s] > lastScore) { lastScore = previous[s]; lastState = s; }
            int cursor = lastState;
            for (int frame = frameCount - 1; frame >= 0; frame--)
            {
                stateAtFrame[frame] = cursor;
                cursor = backIndex[frame, cursor];
            }

            List<AudioChordSegment> spans = BuildSpans(stateAtFrame, noChordState, hopSeconds);
            MergeShortSpans(spans, MinChordSeconds);
            if (spans.Count == 0) throw new InvalidDataException("No recognizable chords were found in the audio.");
            Report(progress, 90);

            double[] globalChroma = new double[12];
            for (int frame = 0; frame < frameCount; frame++)
            {
                if (silentFrames[frame]) continue;
                double[] chroma = chromaFrames[frame];
                for (int c = 0; c < 12; c++) globalChroma[c] += chroma[c];
            }
            int keyRoot;
            bool keyMinor;
            DetectKey(globalChroma, out keyRoot, out keyMinor);

            double bpm;
            int beatOffset;
            int downbeat;
            EstimateTempo(onset, stateAtFrame, hopSeconds, out bpm, out beatOffset, out downbeat);
            List<ChordMeasure> measures = BuildMeasures(spans, hopSeconds, bpm, beatOffset, downbeat);
            if (measures.Count == 0) measures = BuildFallbackMeasures(spans);
            if (measures.Count > MaxMeasures)
                measures.RemoveRange(MaxMeasures, measures.Count - MaxMeasures);

            string title = "Audio analysis";
            string keyName = KeyName(keyRoot, keyMinor);
            BeatChart chart = BeatChart.FromMeasures(title, measures);
            chart.PlaybackTempos.Add(new PlaybackTempo { Quarter = 0, Bpm = bpm });
            chart.SourceText = BuildSourceText(title, measures, keyName, bpm);
            chart.ImportNotice = AppLocale.Text("audio.analysis.notice",
                "Estimated from audio analysis: chords, key and tempo are approximate. Compare with the original recording.");

            AudioChordAnalysisResult result = new AudioChordAnalysisResult();
            result.Chart = chart;
            result.DurationSeconds = (double)mono.Length / TargetRate;
            result.Bpm = bpm;
            result.KeyRoot = keyRoot;
            result.KeyMinor = keyMinor;
            result.KeyName = keyName;
            result.Segments = spans;
            result.Notice = chart.ImportNotice;
            Report(progress, 100);
            return result;
        }

        private static List<AudioChordSegment> BuildSpans(int[] states, int noChordState, double hopSeconds)
        {
            List<AudioChordSegment> spans = new List<AudioChordSegment>();
            int start = 0;
            for (int frame = 1; frame <= states.Length; frame++)
            {
                if (frame < states.Length && states[frame] == states[start]) continue;
                if (states[start] != noChordState)
                {
                    AudioChordSegment segment = new AudioChordSegment();
                    segment.Start = start * hopSeconds;
                    segment.End = frame * hopSeconds;
                    segment.Chord = Templates[states[start]].Name;
                    spans.Add(segment);
                }
                start = frame;
            }
            return spans;
        }

        private static void MergeShortSpans(List<AudioChordSegment> spans, double minimumSeconds)
        {
            bool changed = true;
            while (changed)
            {
                changed = false;
                for (int i = 0; i < spans.Count; i++)
                {
                    if (spans[i].End - spans[i].Start >= minimumSeconds) continue;
                    if (spans.Count == 1) return;
                    if (i > 0)
                    {
                        spans[i - 1].End = spans[i].End;
                        spans.RemoveAt(i);
                    }
                    else
                    {
                        spans[1].Start = spans[0].Start;
                        spans.RemoveAt(0);
                    }
                    changed = true;
                    break;
                }
            }
            for (int i = 1; i < spans.Count; )
            {
                if (String.Equals(spans[i - 1].Chord, spans[i].Chord, StringComparison.Ordinal))
                {
                    spans[i - 1].End = spans[i].End;
                    spans.RemoveAt(i);
                }
                else i++;
            }
        }

        private static void DetectKey(double[] chroma, out int root, out bool minor)
        {
            double[] normalized = new double[12];
            double total = 0.0;
            for (int i = 0; i < 12; i++) total += chroma[i] * chroma[i];
            total = Math.Sqrt(total);
            if (total <= 1e-12) { root = 0; minor = false; return; }
            for (int i = 0; i < 12; i++) normalized[i] = chroma[i] / total;
            double best = Double.NegativeInfinity;
            root = 0;
            minor = false;
            for (int tonic = 0; tonic < 12; tonic++)
            {
                double majorScore = Correlation(normalized, MajorProfile, tonic);
                double minorScore = Correlation(normalized, MinorProfile, tonic);
                if (majorScore > best) { best = majorScore; root = tonic; minor = false; }
                if (minorScore > best) { best = minorScore; root = tonic; minor = true; }
            }
        }

        private static double Correlation(double[] chroma, double[] profile, int tonic)
        {
            double[] rotated = new double[12];
            double meanProfile = 0.0, meanChroma = 0.0;
            for (int i = 0; i < 12; i++)
            {
                rotated[i] = profile[((i - tonic) % 12 + 12) % 12];
                meanProfile += rotated[i];
                meanChroma += chroma[i];
            }
            meanProfile /= 12.0;
            meanChroma /= 12.0;
            double numerator = 0.0, denominatorProfile = 0.0, denominatorChroma = 0.0;
            for (int i = 0; i < 12; i++)
            {
                double p = rotated[i] - meanProfile;
                double c = chroma[i] - meanChroma;
                numerator += p * c;
                denominatorProfile += p * p;
                denominatorChroma += c * c;
            }
            if (denominatorProfile <= 1e-12 || denominatorChroma <= 1e-12) return 0.0;
            return numerator / Math.Sqrt(denominatorProfile * denominatorChroma);
        }

        private static void EstimateTempo(double[] onset, int[] states, double hopSeconds, out double bpm, out int beatOffset, out int downbeat)
        {
            int length = onset.Length;
            double mean = 0.0;
            for (int i = 0; i < length; i++) mean += onset[i];
            mean /= Math.Max(1, length);
            double[] flux = new double[length];
            double variance = 0.0;
            for (int i = 0; i < length; i++)
            {
                flux[i] = Math.Max(0.0, onset[i] - mean);
                variance += flux[i] * flux[i];
            }
            if (length < 16 || variance < 1e-9)
            {
                bpm = 120.0;
                beatOffset = 0;
                downbeat = 0;
                return;
            }
            int bestLag = 0;
            double bestScore = 0.0;
            double[] autocorrelation = new double[17];
            for (int lag = 4; lag <= 11; lag++)
            {
                double sum = 0.0;
                for (int i = 0; i + lag < length; i++) sum += flux[i] * flux[i + lag];
                autocorrelation[lag] = sum / variance;
                double candidateBpm = 60.0 / (lag * hopSeconds);
                double prior = Math.Exp(-0.5 * Math.Pow((candidateBpm - 110.0) / 42.0, 2.0));
                double score = autocorrelation[lag] * prior;
                if (score > bestScore) { bestScore = score; bestLag = lag; }
            }
            if (bestLag == 0 || autocorrelation[bestLag] < 0.03)
            {
                bpm = 120.0;
                beatOffset = 0;
                downbeat = 0;
                return;
            }
            double before = bestLag > 4 ? autocorrelation[bestLag - 1] : autocorrelation[bestLag];
            double after = bestLag < 11 ? autocorrelation[bestLag + 1] : autocorrelation[bestLag];
            double denominator = before - 2.0 * autocorrelation[bestLag] + after;
            double shift = Math.Abs(denominator) > 1e-9 ? 0.5 * (before - after) / denominator : 0.0;
            if (shift < -0.5) shift = -0.5;
            if (shift > 0.5) shift = 0.5;
            double refinedLag = bestLag + shift;
            bpm = 60.0 / (refinedLag * hopSeconds);
            if (bpm < 50.0 || bpm > 200.0) bpm = 120.0;
            int lagStep = bestLag;
            int bestPhase = 0;
            double bestPhaseScore = Double.NegativeInfinity;
            for (int phase = 0; phase < lagStep; phase++)
            {
                double score = 0.0;
                for (int frame = phase; frame < length; frame += lagStep) score += flux[frame];
                if (score > bestPhaseScore) { bestPhaseScore = score; bestPhase = phase; }
            }
            beatOffset = bestPhase;
            downbeat = 0;
            double bestBarScore = Double.NegativeInfinity;
            int beatCount = (length - beatOffset) / lagStep;
            for (int phase = 0; phase < 4; phase++)
            {
                double score = 0.0;
                for (int beat = phase; beat < beatCount; beat += 4)
                {
                    int frame = beatOffset + beat * lagStep;
                    if (frame < length) score += flux[frame];
                    int previousFrame = beatOffset + (beat - 1) * lagStep;
                    if (beat > 0 && frame < length && previousFrame >= 0 && states[frame] != states[previousFrame]) score += 0.12;
                }
                if (score > bestBarScore) { bestBarScore = score; downbeat = phase; }
            }
        }

        private static List<ChordMeasure> BuildMeasures(List<AudioChordSegment> spans, double hopSeconds, double bpm, int beatOffset, int downbeat)
        {
            List<ChordMeasure> measures = new List<ChordMeasure>();
            double beatSeconds = 60.0 / bpm;
            int lagFrames = Math.Max(1, (int)Math.Round(beatSeconds / hopSeconds));
            double firstBarStart = (beatOffset + downbeat * lagFrames) * hopSeconds;
            double barLength = 4.0 * beatSeconds;
            double lastEnd = spans[spans.Count - 1].End;
            string lastChord = null;
            for (int bar = 0; bar < MaxMeasures; bar++)
            {
                double start = firstBarStart + bar * barLength;
                if (start >= lastEnd - 0.2 * barLength) break;
                double end = start + barLength;
                string bestChord = null;
                double bestOverlap = 0.0;
                for (int i = 0; i < spans.Count; i++)
                {
                    double overlap = Math.Min(end, spans[i].End) - Math.Max(start, spans[i].Start);
                    if (overlap > bestOverlap)
                    {
                        bestOverlap = overlap;
                        bestChord = spans[i].Chord;
                    }
                }
                if (bestChord == null)
                {
                    if (lastChord == null) continue;
                    bestChord = lastChord;
                }
                ChordMeasure measure = new ChordMeasure();
                measure.ChordName = bestChord;
                measures.Add(measure);
                lastChord = bestChord;
            }
            return measures;
        }

        private static List<ChordMeasure> BuildFallbackMeasures(List<AudioChordSegment> spans)
        {
            List<ChordMeasure> measures = new List<ChordMeasure>();
            for (int i = 0; i < spans.Count && measures.Count < MaxMeasures; i++)
            {
                ChordMeasure measure = new ChordMeasure();
                measure.ChordName = spans[i].Chord;
                measures.Add(measure);
            }
            return measures;
        }

        private static string BuildSourceText(string title, List<ChordMeasure> measures, string keyName, double bpm)
        {
            StringBuilder source = new StringBuilder();
            source.AppendLine(title);
            source.AppendLine(AppLocale.Text("audio.analysis.source.guide",
                "Chord guide estimated from audio analysis: 4 beats per bar, one chord per bar."));
            source.AppendLine(String.Format(CultureInfo.InvariantCulture,
                AppLocale.Text("audio.analysis.source.key", "Estimated key: {0}. Estimated tempo: {1:0} BPM."),
                keyName, bpm));
            source.AppendLine(AppLocale.Text("audio.analysis.source.warning",
                "Chords and timing are automatic estimates; compare with the original audio."));
            for (int i = 0; i < measures.Count; i++)
                source.AppendLine(String.Format(CultureInfo.InvariantCulture,
                    AppLocale.Text("audio.analysis.source.bar", "Bar {0}: {1}."), i + 1, measures[i].ChordName));
            return source.ToString();
        }

        private static string KeyName(int root, bool minor)
        {
            bool italian = AppLocale.Language == "it-IT";
            string name = italian ? ItalianPitchNames[((root % 12) + 12) % 12] : PitchNames[((root % 12) + 12) % 12];
            if (italian) return name + (minor ? " minore" : " maggiore");
            return name + (minor ? " minor" : " major");
        }

        private static void Report(Action<int> progress, int percent)
        {
            if (progress != null) progress(Math.Max(0, Math.Min(100, percent)));
        }

        private static ChordTemplate[] BuildTemplates()
        {
            string[] suffixes = { "", "m", "7", "m7", "maj7", "sus4", "sus2", "dim" };
            int[][] intervals =
            {
                new[] { 0, 4, 7 },
                new[] { 0, 3, 7 },
                new[] { 0, 4, 7, 10 },
                new[] { 0, 3, 7, 10 },
                new[] { 0, 4, 7, 11 },
                new[] { 0, 5, 7 },
                new[] { 0, 2, 7 },
                new[] { 0, 3, 6 }
            };
            double[][] weights =
            {
                new[] { 1.0, 0.9, 0.8 },
                new[] { 1.0, 0.9, 0.8 },
                new[] { 1.0, 0.9, 0.8, 0.65 },
                new[] { 1.0, 0.9, 0.8, 0.65 },
                new[] { 1.0, 0.9, 0.8, 0.65 },
                new[] { 1.0, 0.85, 0.8 },
                new[] { 1.0, 0.8, 0.85 },
                new[] { 1.0, 0.9, 0.8 }
            };
            List<ChordTemplate> list = new List<ChordTemplate>();
            for (int root = 0; root < 12; root++)
            {
                for (int type = 0; type < suffixes.Length; type++)
                {
                    double[] vector = new double[12];
                    for (int i = 0; i < intervals[type].Length; i++)
                        vector[(root + intervals[type][i]) % 12] = weights[type][i];
                    double norm = 0.0;
                    for (int i = 0; i < 12; i++) norm += vector[i] * vector[i];
                    norm = Math.Sqrt(norm);
                    for (int i = 0; i < 12; i++) vector[i] /= norm;
                    ChordTemplate template = new ChordTemplate();
                    template.Name = PitchNames[root] + suffixes[type];
                    template.Vector = vector;
                    template.Penalty = type >= 2 ? 0.018 : type >= 5 ? 0.012 : 0.0;
                    list.Add(template);
                }
            }
            return list.ToArray();
        }

        private static void Fft(double[] re, double[] im)
        {
            int n = re.Length;
            int j = 0;
            for (int i = 1; i < n; i++)
            {
                int bit = n >> 1;
                while ((j & bit) != 0) { j ^= bit; bit >>= 1; }
                j ^= bit;
                if (i < j)
                {
                    double temp = re[i]; re[i] = re[j]; re[j] = temp;
                    temp = im[i]; im[i] = im[j]; im[j] = temp;
                }
            }
            for (int length = 2; length <= n; length <<= 1)
            {
                double angle = -2.0 * Math.PI / length;
                double wRe = Math.Cos(angle);
                double wIm = Math.Sin(angle);
                for (int i = 0; i < n; i += length)
                {
                    double curRe = 1.0, curIm = 0.0;
                    for (int k = 0; k < length / 2; k++)
                    {
                        int u = i + k;
                        int v = u + length / 2;
                        double tRe = re[v] * curRe - im[v] * curIm;
                        double tIm = re[v] * curIm + im[v] * curRe;
                        re[v] = re[u] - tRe; im[v] = im[u] - tIm;
                        re[u] += tRe; im[u] += tIm;
                        double nextRe = curRe * wRe - curIm * wIm;
                        curIm = curRe * wIm + curIm * wRe;
                        curRe = nextRe;
                    }
                }
            }
        }

        private static float[] Resample(float[] input, int sourceRate, int targetRate)
        {
            if (sourceRate == targetRate) return input;
            int outputLength = (int)Math.Round((double)input.Length * targetRate / sourceRate);
            if (outputLength < 1) outputLength = 1;
            float[] output = new float[outputLength];
            double ratio = (double)sourceRate / targetRate;
            for (int i = 0; i < outputLength; i++)
            {
                double position = i * ratio;
                int index = (int)position;
                double fraction = position - index;
                float a = input[Math.Min(index, input.Length - 1)];
                float b = input[Math.Min(index + 1, input.Length - 1)];
                output[i] = (float)(a + (b - a) * fraction);
            }
            return output;
        }

        private static float[] LoadWavMono(string path, int targetRate, out int originalRate)
        {
            originalRate = 0;
            using (FileStream stream = File.OpenRead(path))
            using (BinaryReader reader = new BinaryReader(stream))
            {
                if (stream.Length < 12) throw new InvalidDataException("The file is not a WAV audio file.");
                string riff = new string(reader.ReadChars(4));
                reader.ReadUInt32();
                string wave = new string(reader.ReadChars(4));
                if (riff != "RIFF" || wave != "WAVE") throw new InvalidDataException("The file is not a RIFF WAVE audio file.");
                int formatTag = 0, channels = 0, sampleRate = 0, bitsPerSample = 0, blockAlign = 0;
                long dataOffset = -1;
                long dataLength = 0;
                while (stream.Position + 8 <= stream.Length)
                {
                    string id = new string(reader.ReadChars(4));
                    uint size = reader.ReadUInt32();
                    long chunkStart = stream.Position;
                    if (id == "fmt " && size >= 16)
                    {
                        formatTag = reader.ReadUInt16();
                        channels = reader.ReadUInt16();
                        sampleRate = (int)reader.ReadUInt32();
                        reader.ReadUInt32();
                        blockAlign = reader.ReadUInt16();
                        bitsPerSample = reader.ReadUInt16();
                        long consumed = 16;
                        if (formatTag == 0xFFFE && size >= 40)
                        {
                            reader.ReadUInt16();
                            reader.ReadUInt16();
                            reader.ReadUInt32();
                            formatTag = reader.ReadUInt16();
                            reader.ReadBytes(14);
                            consumed = 40;
                        }
                        if (size > consumed) stream.Seek(size - consumed, SeekOrigin.Current);
                    }
                    else if (id == "data")
                    {
                        dataOffset = stream.Position;
                        dataLength = size;
                        stream.Seek(size, SeekOrigin.Current);
                    }
                    else
                    {
                        stream.Seek(size, SeekOrigin.Current);
                    }
                    if ((size & 1) != 0 && stream.Position < stream.Length) stream.Seek(1, SeekOrigin.Current);
                    if (stream.Position < chunkStart) break;
                }
                if (formatTag == 0 || channels <= 0 || sampleRate <= 0 || dataOffset < 0 || dataLength <= 0)
                    throw new InvalidDataException("The WAV file has no readable PCM audio data.");
                if (formatTag != 1 && formatTag != 3)
                    throw new InvalidDataException("Only PCM and IEEE float WAV files are supported.");
                int bytesPerSample = bitsPerSample / 8;
                if (bytesPerSample <= 0 || (formatTag == 3 && bytesPerSample != 4 && bytesPerSample != 8))
                    throw new InvalidDataException("Unsupported WAV sample format.");
                long maxBytes = Math.Min(dataLength, stream.Length - dataOffset);
                int frameBytes = bytesPerSample * channels;
                if (frameBytes <= 0) throw new InvalidDataException("Invalid WAV channel layout.");
                long frameCountLong = maxBytes / frameBytes;
                if (frameCountLong <= 0) throw new InvalidDataException("The WAV file contains no samples.");
                if (frameCountLong > 22050L * 60L * 30L)
                    throw new InvalidDataException("The audio file is longer than the 30-minute analysis limit.");
                stream.Seek(dataOffset, SeekOrigin.Begin);
                byte[] data = reader.ReadBytes((int)(frameCountLong * frameBytes));
                float[] mono = new float[frameCountLong];
                int position = 0;
                for (long frame = 0; frame < frameCountLong; frame++)
                {
                    double sum = 0.0;
                    for (int channel = 0; channel < channels; channel++)
                    {
                        double value;
                        if (formatTag == 3 && bytesPerSample == 4) value = BitConverter.ToSingle(data, position);
                        else if (formatTag == 3 && bytesPerSample == 8) value = BitConverter.ToDouble(data, position);
                        else if (bytesPerSample == 1) value = (data[position] - 128) / 128.0;
                        else if (bytesPerSample == 2) value = BitConverter.ToInt16(data, position) / 32768.0;
                        else if (bytesPerSample == 3)
                        {
                            int sample = data[position] | (data[position + 1] << 8) | ((sbyte)data[position + 2] << 16);
                            value = sample / 8388608.0;
                        }
                        else if (bytesPerSample == 4) value = BitConverter.ToInt32(data, position) / 2147483648.0;
                        else throw new InvalidDataException("Unsupported WAV sample width.");
                        sum += value;
                        position += bytesPerSample;
                    }
                    mono[frame] = (float)(sum / channels);
                }
                originalRate = sampleRate;
                return Resample(mono, sampleRate, targetRate);
            }
        }
    }
}
