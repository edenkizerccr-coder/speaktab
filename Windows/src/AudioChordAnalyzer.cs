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

    // Estimates a chord chart from an audio recording with the same
    // lv-chordia model pipeline used by Studio Player: exact tuning estimation
    // and hybrid CQT features, a five-model ChordNet ensemble via ONNX Runtime,
    // and XHMM decoding over the embedded submission chord dictionary.
    // Results are practice estimates, not verified transcriptions: the UI
    // labels them as provisional and keeps the source audio unchanged.
    public static class AudioChordAnalyzer
    {
        private const int TargetRate = 22050;
        private const int FftSize = 8192;
        private const int HopSize = 2048;

        private static readonly string[] PitchNames = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };
        private static readonly string[] ItalianPitchNames = { "Do", "Do#", "Re", "Re#", "Mi", "Fa", "Fa#", "Sol", "Sol#", "La", "La#", "Si" };
        private static readonly double[] MajorProfile = { 6.35, 2.23, 3.48, 2.33, 4.38, 4.09, 2.52, 5.19, 2.39, 3.66, 2.29, 2.88 };
        private static readonly double[] MinorProfile = { 6.33, 2.68, 3.52, 5.38, 2.60, 3.53, 2.54, 4.75, 3.98, 2.69, 3.34, 3.17 };

        public static AudioChordAnalysisResult Analyze(string path, Action<int> progress, CancellationToken token)
        {
            if (String.IsNullOrWhiteSpace(path)) throw new ArgumentException("An audio file path is required.", "path");
            if (!File.Exists(path)) throw new FileNotFoundException("The audio file could not be found.", path);
            Report(progress, 2);
            int originalRate;
            float[] samples = AudioFileDecoder.LoadMono(path, TargetRate, out originalRate, token);
            if (samples.Length == 0) throw new InvalidDataException("The audio file contains no samples.");
            Report(progress, 8);
            AudioChordAnalysisResult result = AnalyzeCore(samples, TargetRate, progress, token, path);
            result.Chart.AudioSourcePath = path;
            return result;
        }

        // Public for probes and future decoders. Samples are mono at sampleRate.
        public static AudioChordAnalysisResult AnalyzeSamples(float[] samples, int sampleRate, Action<int> progress, CancellationToken token)
        {
            return AnalyzeCore(samples, sampleRate, progress, token, null);
        }

        private static AudioChordAnalysisResult AnalyzeCore(float[] samples, int sampleRate, Action<int> progress, CancellationToken token, string path)
        {
            if (samples == null) throw new ArgumentNullException("samples");
            if (sampleRate <= 0) throw new ArgumentOutOfRangeException("sampleRate");
            if (samples.Length < 512) throw new InvalidDataException("The audio is too short to analyze.");
            token.ThrowIfCancellationRequested();
            float[] mono = sampleRate == TargetRate ? samples : AudioChordResampler.ResampleToTarget(samples, sampleRate, TargetRate, token);

            double[] onset;
            double[] globalChroma;
            ComputeTempoFeatures(mono, progress, token, out onset, out globalChroma);
            int keyRoot;
            bool keyMinor;
            DetectKey(globalChroma, out keyRoot, out keyMinor);
            Report(progress, 17);

            float[][] cqt = AudioChordCqt.ComputeHybridCqt(mono, delegate(int percent)
            {
                Report(progress, 17 + (int)(63.0 * percent / 100.0));
            }, token);
            int frameCount = cqt[0].Length;
            float[] modelInput = AudioChordCqt.BuildModelInput(cqt, frameCount);
            Report(progress, 71);

            float[][] probabilities;
            using (AudioChordOnnx onnx = new AudioChordOnnx(token))
            {
                probabilities = onnx.ComputeEnsemble(modelInput, frameCount, token, delegate(int percent)
                {
                    Report(progress, 71 + (int)(23.0 * percent / 100.0));
                });
            }
            Report(progress, 95);
            List<AudioChordSegment> spans = AudioChordDecoder.Decode(probabilities, frameCount, TargetRate, token);
            if (spans == null || spans.Count == 0) throw new InvalidDataException("No recognizable chords were found in the audio.");
            Report(progress, 97);

            double hopSeconds = (double)HopSize / TargetRate;
            int[] tempoStates = BuildTempoStates(spans, onset.Length, hopSeconds);
            double bpm;
            int beatOffset;
            int downbeat;
            EstimateTempo(onset, tempoStates, hopSeconds, out bpm, out beatOffset, out downbeat);
            double secondsPerBeat = 60.0 / bpm;
            int lagFrames = Math.Max(1, (int)Math.Round(secondsPerBeat / hopSeconds));
            double firstBarStart = (beatOffset + downbeat * lagFrames) * hopSeconds;
            double duration = (double)mono.Length / TargetRate;
            if (firstBarStart >= duration) firstBarStart = 0;
            spans = AudioChordGapReview.Review(spans, mono, TargetRate, token);
            foreach (var span in spans) span.Chord = AudioChordNames.Display(span.Chord);
            if (path != null) Report(progress, 98);
            bool explicitTiming = false;
            var lyrics = path == null ? new List<AudioLyricCue>() : AudioGuideLyrics.Load(path, duration, token, out explicitTiming);
            token.ThrowIfCancellationRequested();
            string keyName = KeyName(keyRoot, keyMinor);
            BeatChart chart = BuildPracticeChart(spans, lyrics, explicitTiming, duration, firstBarStart, bpm, keyName, "Audio analysis");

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

        private static void ComputeTempoFeatures(float[] mono, Action<int> progress, CancellationToken token,
            out double[] onset, out double[] globalChroma)
        {
            int frameCount = (mono.Length + HopSize - 1) / HopSize;
            int half = FftSize / 2;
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

            onset = new double[frameCount];
            globalChroma = new double[12];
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
                bool silent = rms < 0.0012;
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
                if (norm > 1e-12 && !silent)
                    for (int c = 0; c < 12; c++) globalChroma[c] += chroma[c] / norm;
                double[] swap = previousMagnitude;
                previousMagnitude = magnitude;
                magnitude = swap;
                if ((frame & 31) == 0)
                    Report(progress, 8 + (int)(8.0 * frame / Math.Max(1, frameCount)));
            }
        }

        private static int[] BuildTempoStates(List<AudioChordSegment> spans, int frameCount, double hopSeconds)
        {
            int[] states = new int[frameCount];
            int cursor = 0;
            int current = 0;
            for (int frame = 0; frame < frameCount; frame++)
            {
                double time = frame * hopSeconds;
                while (cursor < spans.Count && spans[cursor].End <= time) cursor++;
                if (cursor < spans.Count && spans[cursor].Start <= time)
                    current = cursor + 1;
                else
                    current = 0;
                states[frame] = current;
            }
            return states;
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

        internal static List<ChordMeasure> BuildMeasures(List<AudioChordSegment> spans, double duration,
            double firstBarStart, double barLength)
        {
            var measures = new List<ChordMeasure>();
            int firstSpan = 0;
            for (int bar = 0; ; bar++)
            {
                double start = firstBarStart + bar * barLength;
                if (start >= duration) break;
                double end = Math.Min(start + barLength, duration);
                while (firstSpan + 1 < spans.Count && spans[firstSpan].End <= start) firstSpan++;
                string bestChord = spans[firstSpan].Chord;
                double bestOverlap = 0.0;
                for (int i = firstSpan; i < spans.Count && spans[i].Start < end; i++)
                {
                    double overlap = Math.Min(end, spans[i].End) - Math.Max(start, spans[i].Start);
                    if (overlap > bestOverlap)
                    {
                        bestOverlap = overlap;
                        bestChord = spans[i].Chord;
                    }
                }
                measures.Add(new ChordMeasure { ChordName = bestChord });
            }
            return measures;
        }

        private static bool HasChord(AudioChordSegment cue)
        {
            return cue != null && !String.IsNullOrWhiteSpace(cue.Chord) && cue.Chord != "N" && cue.Chord != "X"
                && cue.Chord != "No chord" && cue.Chord != "Nessun accordo" && !IsUnclearGuideLabel(cue.Chord);
        }

        internal static bool IsUnclearGuideLabel(string label)
        {
            if (String.IsNullOrEmpty(label)) return false;
            return label == "Chord unclear" || label.StartsWith("Chord unclear.", StringComparison.Ordinal) ||
                label == "Accordo non identificato" || label.StartsWith("Accordo non identificato.", StringComparison.Ordinal);
        }

        private static string GapLabel(string previous, string first, bool italian)
        {
            string label = italian ? "Accordo non identificato" : "Chord unclear";
            if (previous != null)
                return label + (italian ? ". L'ultimo accordo identificato era " : ". Last clear chord was ") + previous;
            if (first != null)
                return label + (italian ? ". Il primo accordo identificato è " : ". First clear chord is ") + first;
            return label;
        }

        // Raw model labels stay available in the analysis result. Playback cues
        // and beat navigation share these descriptions, including implicit gaps.
        private static List<AudioChordSegment> PracticeCues(List<AudioChordSegment> spans, double duration, string first, bool italian)
        {
            var cues = new List<AudioChordSegment>();
            double cursor = 0;
            string previous = null;
            foreach (var span in spans)
            {
                double from = Math.Max(cursor, span.Start), to = Math.Min(duration, span.End);
                if (to <= from) continue;
                if (from > cursor)
                    cues.Add(new AudioChordSegment { Start = cursor, End = from, Chord = GapLabel(previous, first, italian) });
                bool named = HasChord(span);
                string label = named ? span.Chord : GapLabel(previous, first, italian);
                cues.Add(new AudioChordSegment { Start = from, End = to, Chord = label });
                if (named) previous = label;
                cursor = to;
            }
            if (cursor < duration)
                cues.Add(new AudioChordSegment { Start = cursor, End = duration, Chord = GapLabel(previous, first, italian) });
            return cues;
        }

        internal static BeatChart BuildPracticeChart(List<AudioChordSegment> spans, List<AudioLyricCue> lyrics,
            bool explicitTiming, double duration, double firstBarStart, double bpm, string keyName, string title)
        {
            int firstNamed = spans.FindIndex(HasChord);
            int lastNamed = spans.FindLastIndex(HasChord);
            bool italian = AppLocale.Language == "it-IT";
            string firstChord = firstNamed >= 0 ? spans[firstNamed].Chord : null;
            if (firstNamed < 0 && lyrics.Count == 0)
                throw new InvalidDataException(italian ? "Nessun accordo o testo sincronizzato identificato nella registrazione."
                    : "No chords or timed lyrics could be identified in this recording.");
            double start = firstNamed >= 0 ? spans[firstNamed].Start : lyrics[0].Start;
            double end = lastNamed >= 0 ? Math.Min(duration, spans[lastNamed].End) : lyrics[lyrics.Count-1].End;
            if (explicitTiming && lyrics.Count > 0)
            {
                start = Math.Min(start, lyrics[0].Start);
                end = Math.Max(end, Math.Min(duration, lyrics[lyrics.Count-1].End));
            }
            // For a trimmed intro, put the first playable event at measure one.
            // With a near-zero first chord, retain the model's estimated downbeat.
            double beatLength = 60 / bpm;
            double downbeat = start > 0 || firstBarStart >= end ? start : Math.Max(0, firstBarStart);
            var cues = PracticeCues(spans, duration, firstChord, italian);
            var measures = BuildMeasures(cues, end, downbeat, 4 * beatLength);
            if (measures.Count == 0) throw new InvalidDataException(italian ? "Nessun passaggio suonabile." : "No playable passage was found.");
            var chart = BeatChart.FromMeasures(title, measures);
            chart.AudioFirstDownbeatSeconds = downbeat;
            chart.AudioPlaybackStartSeconds = start;
            chart.AudioPlaybackEndSeconds = end;
            chart.AudioChordCues = cues;
            chart.AudioLyricCues = lyrics.FindAll(line => line.End > start && line.Start < end);
            chart.PlaybackTempos.Add(new PlaybackTempo { Quarter = 0, Bpm = bpm });
            int spanIndex = 0, lyricIndex = 0;
            string previous = null;
            for (int i=0; i<chart.Beats.Count; i++)
            {
                double from = i == 0 ? start : downbeat + i * beatLength;
                if (from >= end) { chart.Beats.RemoveRange(i, chart.Beats.Count-i); break; }
                double until = Math.Min(end, downbeat + (i+1) * beatLength);
                while (spanIndex+1 < cues.Count && cues[spanIndex].End <= from) spanIndex++;
                AudioChordSegment best = null;
                double longest = 0;
                for (int j=spanIndex; j<cues.Count && cues[j].Start < until; j++)
                {
                    double overlap = Math.Min(until,cues[j].End) - Math.Max(from,cues[j].Start);
                    if (overlap > longest) { longest = overlap; best = cues[j]; }
                }
                var beat = chart.Beats[i];
                beat.ChordName = best != null ? best.Chord : GapLabel(previous, firstChord, italian);
                if (i == 0 && firstNamed >= 0 && start == spans[firstNamed].Start)
                    beat.ChordName = firstChord;
                bool identified = !IsUnclearGuideLabel(beat.ChordName);
                beat.IsChange = identified && beat.ChordName != previous;
                if (identified) previous = beat.ChordName;
                AudioGuideLyrics.AttachToBeat(beat, chart.AudioLyricCues, ref lyricIndex, from, until);
            }
            for (int i=0; i<chart.Beats.Count; i++)
                chart.Beats[i].NextChordName = i+1 < chart.Beats.Count && !IsUnclearGuideLabel(chart.Beats[i+1].ChordName)
                    ? chart.Beats[i+1].ChordName : String.Empty;
            chart.SourceText = BuildSourceHeader(title,keyName,bpm);
            RefreshGuideSource(chart);
            chart.ImportNotice = AppLocale.Text("audio.analysis.notice",
                "Estimated from audio analysis: chords, key and tempo are approximate. Compare with the original recording.");
            return chart;
        }

        // The full active chord remains in the chart for explicit queries.
        // Ordinary reading uses events, not the held state on every beat.
        internal static string RoutineLabel(string chord)
        {
            string label = (chord ?? String.Empty).Trim();
            switch (label)
            {
                case "": case "N": case "X": case "No chord": case "No chord identified":
                case "Nessun accordo": case "Nessun accordo identificato": return String.Empty;
            }
            return IsUnclearGuideLabel(label) ? String.Empty : label;
        }

        internal static string RoutineChordAt(BeatChart chart, int index)
        {
            string chord = RoutineLabel(chart.Beats[index].ChordName);
            if (chord.Length == 0) return String.Empty;
            for (int prior=index-1; prior>=0; prior--)
            {
                string last = RoutineLabel(chart.Beats[prior].ChordName);
                if (last.Length > 0)
                    return String.Equals(chord,last,StringComparison.OrdinalIgnoreCase) ? String.Empty : chord;
            }
            return chord;
        }

        internal static string RoutineLyricsAt(BeatChart chart, int index)
        {
            var lines = chart.AudioLyricCues;
            if (lines == null || lines.Count == 0)
            {
                var beat = chart.Beats[index];
                string here = !String.IsNullOrWhiteSpace(beat.LyricCue) ? beat.LyricCue : beat.LyricText;
                if (String.IsNullOrWhiteSpace(here) || index == 0) return here ?? String.Empty;
                var prior = chart.Beats[index-1];
                string last = !String.IsNullOrWhiteSpace(prior.LyricCue) ? prior.LyricCue : prior.LyricText;
                return String.Equals(here,last,StringComparison.Ordinal) ? String.Empty : here;
            }

            double bpm = chart.PlaybackTempos.Count > 0 ? chart.PlaybackTempos[0].Bpm : 120;
            if (!(bpm > 0) || Double.IsInfinity(bpm)) bpm = 120;
            double beatLength = 60 / bpm;
            double downbeat = Math.Max(chart.AudioPlaybackStartSeconds, chart.AudioFirstDownbeatSeconds);
            double start = index == 0 ? chart.AudioPlaybackStartSeconds : downbeat + index * beatLength;
            double end = downbeat + (index+1) * beatLength;
            if (chart.AudioPlaybackEndSeconds > 0) end = Math.Min(end, chart.AudioPlaybackEndSeconds);

            int low=0, high=lines.Count;
            while (low < high)
            {
                int middle = low + (high-low)/2;
                if (lines[middle].Start < start) low=middle+1; else high=middle;
            }
            var words = new List<string>();
            for (int i=Math.Max(0,low-1); i<lines.Count && lines[i].Start < end; i++)
            {
                var line = lines[i];
                if (line.End <= start) continue;
                if (line.Words == null || line.Words.Count == 0)
                {
                    if ((line.Start >= start || index == 0) && !String.IsNullOrWhiteSpace(line.Text))
                        words.Add(line.Text.Trim());
                }
                else foreach (var word in line.Words)
                {
                    if (word.Start < end && (word.Start >= start || (index == 0 && word.End > start)) &&
                        !String.IsNullOrWhiteSpace(word.Text)) words.Add(word.Text.Trim());
                }
            }
            return String.Join(" ",words);
        }

        internal static void RefreshGuideSource(BeatChart chart)
        {
            if (chart == null || chart.Beats == null || chart.Beats.Count == 0 ||
                (String.IsNullOrWhiteSpace(chart.AudioSourcePath) && (chart.AudioChordCues == null || chart.AudioChordCues.Count == 0)))
                return;
            bool italian = AppLocale.Language == "it-IT";
            string text = chart.SourceText ?? String.Empty;
            string[] lines = text.Replace("\r\n","\n").Split('\n');
            // Keep the saved title, key, tempo and notices. Replace just the
            // generated measure listing, never arbitrary authored source text.
            bool generated = lines.Length > 1 && (lines[1].StartsWith("Chord guide",StringComparison.OrdinalIgnoreCase) ||
                lines[1].StartsWith("Guida agli accordi",StringComparison.OrdinalIgnoreCase));
            var source = new StringBuilder();
            if (generated)
            {
                foreach (string line in lines)
                {
                    if (System.Text.RegularExpressions.Regex.IsMatch(line,@"^(?:Measure|Bar|Battuta)\s+\d+[.:]",System.Text.RegularExpressions.RegexOptions.IgnoreCase)) break;
                    if (line.Length > 0) source.AppendLine(line);
                }
            }
            int lastPrintedBar = -1;
            for (int i=0; i<chart.Beats.Count; i++)
            {
                var beat = chart.Beats[i];
                string chord = RoutineChordAt(chart,i);
                string lyric = RoutineLyricsAt(chart,i);
                string position = String.Format(italian ? "Battuta {0}, movimento {1}." : "Measure {0}, beat {1}.",beat.Bar,beat.Beat);
                beat.SpokenText = chord.Length > 0 ? position + " " + chord + "." : position;
                beat.Detail = beat.SpokenText;
                beat.IsChange = chord.Length > 0;
                if (chart.AudioLyricCues != null && chart.AudioLyricCues.Count > 0) beat.LyricCue = lyric;
                if (generated && (chord.Length > 0 || lyric.Length > 0))
                {
                    if (beat.Bar != lastPrintedBar) {
                        if (lastPrintedBar >= 0) source.AppendLine();
                        source.Append(italian ? "Battuta " : "Measure ").Append(beat.Bar).Append('.');
                        lastPrintedBar = beat.Bar;
                    }
                    if (beat.Beat != 1) source.Append(italian ? " Movimento " : " Beat ").Append(beat.Beat).Append('.');
                    if (chord.Length > 0) source.Append(' ').Append(chord).Append('.');
                    if (lyric.Length > 0) source.Append(' ').Append(lyric);
                }
            }
            if (generated) chart.SourceText = source.ToString().TrimEnd();
            chart.AudioGuideReadoutVersion = 1;
        }

        private static string BuildSourceHeader(string title, string keyName, double bpm)
        {
            bool italian = AppLocale.Language == "it-IT";
            return title + Environment.NewLine + (italian ? "Guida agli accordi stimata dall'analisi audio." : "Chord guide estimated from audio.") +
                Environment.NewLine + String.Format(CultureInfo.InvariantCulture,
                    AppLocale.Text("audio.analysis.source.key","Estimated key: {0}. Estimated tempo: {1:0} BPM."),keyName,bpm);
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

        internal static void Fft(double[] re, double[] im)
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

        internal static float[] LoadWavMono(string path, int targetRate, out int originalRate, CancellationToken token)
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
                if (frameCountLong > (long)sampleRate * 60L * 30L)
                    throw new IOException("The audio file is longer than the 30-minute analysis limit.");
                stream.Seek(dataOffset, SeekOrigin.Begin);
                // Read frames in blocks so cancellation does not wait for a complete WAV read.
                int blockFrames = Math.Max(1, 65536 / frameBytes);
                byte[] data = new byte[blockFrames * frameBytes];
                float[] mono = new float[frameCountLong];
                int position = 0;
                for (long frame = 0; frame < frameCountLong; frame++)
                {
                    if (frame % blockFrames == 0)
                    {
                        token.ThrowIfCancellationRequested();
                        int needed = (int)Math.Min(blockFrames, frameCountLong - frame) * frameBytes;
                        int read = 0;
                        while (read < needed)
                        {
                            int count = stream.Read(data, read, needed - read);
                            if (count == 0) throw new EndOfStreamException();
                            read += count;
                        }
                        position = 0;
                    }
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
                return AudioChordResampler.ResampleToTarget(mono, sampleRate, targetRate, token);
            }
        }
    }
}

