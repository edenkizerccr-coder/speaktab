using System;
using System.Collections.Generic;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    // Local reimplementation of the exact audio feature stage used by
    // Studio Player's lv-chordia model: librosa tuning estimation followed by
    // hybrid_cqt (pseudo CQT for high bins, recursive VQT for low bins).
    internal static class AudioChordCqt
    {
        public const int TargetRate = 22050;
        public const int HopLength = 512;
        public const int BinsPerOctave = 36;
        public const int NumBins = 288;
        public const int ModelStartBin = 18;
        public const int ModelBins = 252;
        private const double HannWindowBandwidth = 1.50018310546875;
        public static readonly double FminBase = 440.0 * Math.Pow(2.0, (18.0 - 69.0) / 12.0);

        private sealed class SparseBasis
        {
            public int Rows;
            public int[] RowStart;
            public int[] Columns;
            public float[] Re;
            public float[] Im;
        }

        public static float[] BuildModelInput(float[][] cqt, int frames)
        {
            float[] input = new float[frames * ModelBins];
            for (int frame = 0; frame < frames; frame++)
            {
                int offset = frame * ModelBins;
                for (int bin = 0; bin < ModelBins; bin++)
                    input[offset + bin] = cqt[ModelStartBin + bin][frame];
            }
            return input;
        }

        public static double EstimateTuning(float[] y, CancellationToken token)
        {
            const int nFft = 2048;
            const int hop = 512;
            const int half = nFft / 2;
            int bins = half + 1;
            double[] window = PeriodicHann(nFft);
            RealFftPlan plan = new RealFftPlan(nFft);
            double[] input = new double[nFft];
            double[] outRe = new double[bins];
            double[] outIm = new double[bins];
            float[] mags = new float[bins];
            List<float> peakPitch = new List<float>(65536);
            List<float> peakMag = new List<float>(65536);
            int kMin = -1, kMax = -1;
            for (int k = 0; k <= half; k++)
            {
                double frequency = (double)k * TargetRate / nFft;
                if (frequency >= 150.0 && frequency < 4000.0)
                {
                    if (kMin < 0) kMin = k;
                    kMax = k;
                }
            }
            int frames = 1 + y.Length / hop;
            for (int frame = 0; frame < frames; frame++)
            {
                if ((frame & 127) == 0) token.ThrowIfCancellationRequested();
                int start = frame * hop - half;
                Array.Clear(input, 0, nFft);
                int from = Math.Max(0, -start);
                int to = Math.Min(nFft, y.Length - start);
                for (int i = from; i < to; i++)
                    input[i] = (double)y[start + i] * window[i];
                plan.Transform(input, outRe, outIm);
                float maxMagnitude = 0f;
                for (int k = 0; k < bins; k++)
                {
                    float re = (float)outRe[k];
                    float im = (float)outIm[k];
                    float magnitude = (float)Math.Sqrt((double)re * re + (double)im * im);
                    mags[k] = magnitude;
                    if (magnitude > maxMagnitude) maxMagnitude = magnitude;
                }
                if (maxMagnitude <= 0f) continue;
                double threshold = 0.1 * (double)maxMagnitude;
                for (int k = kMin; k <= kMax; k++)
                {
                    float center = mags[k];
                    if (!(center > mags[k - 1])) continue;
                    if (k == half)
                    {
                        if (!(center > mags[k - 2])) continue;
                    }
                    else if (!(center >= mags[k + 1])) continue;
                    if (!((double)center > threshold)) continue;
                    float plus = k + 1 < bins ? mags[k + 1] : 0f;
                    float minus = mags[k - 1];
                    double a = (double)plus + (double)minus - 2.0 * (double)center;
                    double b = 0.5 * ((double)plus - (double)minus);
                    double shift = 0.0;
                    if (Math.Abs(b) < Math.Abs(a)) shift = -b / a;
                    double skew = 0.5 * b * shift;
                    float pitch = (float)(((double)k + shift) * (double)TargetRate / nFft);
                    float magnitudeValue = (float)((double)center + skew);
                    if (pitch > 0f)
                    {
                        peakPitch.Add(pitch);
                        peakMag.Add(magnitudeValue);
                    }
                }
            }
            if (peakMag.Count == 0) return 0.0;
            float[] sortedMags = peakMag.ToArray();
            Array.Sort(sortedMags);
            double median;
            int count = sortedMags.Length;
            if ((count & 1) == 1) median = sortedMags[count / 2];
            else median = ((double)sortedMags[count / 2 - 1] + (double)sortedMags[count / 2]) / 2.0;
            double[] edges = new double[101];
            double step = 1.0 / 100.0;
            for (int i = 0; i <= 100; i++) edges[i] = (double)i * step + (-0.5);
            int[] histogram = new int[100];
            for (int i = 0; i < peakMag.Count; i++)
            {
                if (!((double)peakMag[i] >= median)) continue;
                double frequency = (double)peakPitch[i];
                double octaves = Math.Log(frequency / 27.5, 2.0);
                double residual = (36.0 * octaves) % 1.0;
                if (residual < 0.0) residual += 1.0;
                if (residual >= 0.5) residual -= 1.0;
                int bin = 0;
                for (int k = 1; k < 100; k++)
                {
                    if (edges[k] <= residual) bin = k;
                    else break;
                }
                histogram[bin]++;
            }
            int best = 0;
            for (int i = 1; i < 100; i++)
                if (histogram[i] > histogram[best]) best = i;
            return edges[best];
        }

        public static float[][] ComputeHybridCqt(float[] y, Action<int> progress, CancellationToken token)
        {
            if (y == null) throw new ArgumentNullException("y");
            double tuning = EstimateTuning(y, token);
            Report(progress, 12);
            double fminTuned = FminBase * Math.Pow(2.0, tuning / BinsPerOctave);
            double[] freqsAll = CqtFrequencies(NumBins, fminTuned);
            double[] alphaAll = RelativeBandwidth(freqsAll);
            double[] lengthsAll;
            double cutoffAll;
            WaveletLengths(freqsAll, TargetRate, alphaAll, out lengthsAll, out cutoffAll);
            int nBinsPseudo = 0;
            double fminPseudo = 0.0;
            bool foundPseudo = false;
            for (int i = 0; i < NumBins; i++)
            {
                double paddedLength = Math.Pow(2.0, Math.Ceiling(Math.Log(lengthsAll[i], 2.0)));
                if (paddedLength < 2.0 * HopLength)
                {
                    nBinsPseudo++;
                    if (!foundPseudo)
                    {
                        fminPseudo = freqsAll[i];
                        foundPseudo = true;
                    }
                }
            }
            int nBinsFull = NumBins - nBinsPseudo;
            int nOctaves = (int)Math.Ceiling((double)nBinsFull / BinsPerOctave);
            int nFilters = Math.Min(BinsPerOctave, nBinsFull);

            double[] freqsFull = IntervalFrequenciesEqual(nBinsFull, fminTuned, BinsPerOctave);
            double[] alphaFull = RelativeBandwidth(freqsFull);
            double[] lengthsFullOriginal;
            double cutoffFull;
            WaveletLengths(freqsFull, TargetRate, alphaFull, out lengthsFullOriginal, out cutoffFull);
            int earlyCount = EarlyDownsampleCount(TargetRate / 2.0, cutoffFull, HopLength, nOctaves);
            int earlyFactor = 1 << earlyCount;
            double srAfterEarly = (double)TargetRate / earlyFactor;
            int hopAfterEarly = HopLength / earlyFactor;

            int originalLength = y.Length;
            int pseudoFrames = 1 + originalLength / HopLength;
            int tempLength = originalLength;
            for (int i = 0; i < earlyCount; i++) tempLength = (tempLength + 1) / 2;
            double tempSr = srAfterEarly;
            int tempHop = hopAfterEarly;
            int minFrames = pseudoFrames;
            int[] octaveStarts = new int[nOctaves];
            int[] octaveCounts = new int[nOctaves];
            double[] octaveRates = new double[nOctaves];
            int[] octaveHops = new int[nOctaves];
            for (int i = 0; i < nOctaves; i++)
            {
                int start, stop;
                if (i == 0)
                {
                    start = nBinsFull - nFilters;
                    stop = nBinsFull;
                }
                else
                {
                    start = NormalizeSliceIndex(-nFilters * (i + 1), nBinsFull);
                    stop = NormalizeSliceIndex(-nFilters * i, nBinsFull);
                }
                octaveStarts[i] = start;
                octaveCounts[i] = stop - start;
                octaveRates[i] = tempSr;
                octaveHops[i] = tempHop;
                int stageFrames = 1 + tempLength / tempHop;
                if (stageFrames < minFrames) minFrames = stageFrames;
                if (i < nOctaves - 1)
                {
                    double fMaxNext = freqsFull[start - 1];
                    if (tempHop % 2 == 0 && fMaxNext <= tempSr / 5.0)
                    {
                        tempHop /= 2;
                        tempSr /= 2.0;
                        tempLength = (tempLength + 1) / 2;
                    }
                }
            }

            float[][] result = new float[NumBins][];
            for (int i = 0; i < NumBins; i++) result[i] = new float[minFrames];

            if (nBinsPseudo > 0)
            {
                double[] freqsPseudo = CqtFrequencies(nBinsPseudo, fminPseudo);
                int pseudoNfft;
                SparseBasis pseudoBasis = BuildPseudoBasis(freqsPseudo, TargetRate, HopLength, out pseudoNfft);
                ComputePseudoResponse(y, minFrames, pseudoBasis, pseudoNfft, HopLength, result, nBinsFull, progress, token);
            }
            Report(progress, 30);

            if (nBinsFull > 0)
            {
                float[] myY = y;
                for (int i = 0; i < earlyCount; i++)
                {
                    token.ThrowIfCancellationRequested();
                    myY = AudioChordResampler.Decimate2(myY, Math.Sqrt(2.0), token);
                }
                double[] lengthsFullEarly;
                double unusedCutoff;
                WaveletLengths(freqsFull, srAfterEarly, alphaFull, out lengthsFullEarly, out unusedCutoff);
                double[] sqrtLengths = new double[nBinsFull];
                for (int i = 0; i < nBinsFull; i++) sqrtLengths[i] = Math.Sqrt(lengthsFullEarly[i]);
                for (int i = 0; i < nOctaves; i++)
                {
                    token.ThrowIfCancellationRequested();
                    int start = octaveStarts[i];
                    int count = octaveCounts[i];
                    double[] freqsOctave = Slice(freqsFull, start, count);
                    double[] alphaOctave = Slice(alphaFull, start, count);
                    double mySr = octaveRates[i];
                    int myHop = octaveHops[i];
                    int nfft;
                    SparseBasis basis = BuildFullBasis(freqsOctave, alphaOctave, mySr, out nfft);
                    double scale = Math.Sqrt(srAfterEarly / mySr);
                    if (scale != 1.0)
                    {
                        for (int p = 0; p < basis.Re.Length; p++)
                        {
                            basis.Re[p] = (float)((double)basis.Re[p] * scale);
                            basis.Im[p] = (float)((double)basis.Im[p] * scale);
                        }
                    }
                    double[] rowSqrtLengths = new double[count];
                    for (int r = 0; r < count; r++) rowSqrtLengths[r] = sqrtLengths[start + r];
                    int basePercent = 30 + (int)((55.0 * i) / Math.Max(1, nOctaves));
                    ComputeFullResponse(myY, minFrames, basis, nfft, myHop, result, start, rowSqrtLengths,
                        progress, basePercent, 30 + (int)((55.0 * (i + 1)) / Math.Max(1, nOctaves)), token);
                    if (i < nOctaves - 1)
                    {
                        double fMaxNext = freqsFull[start - 1];
                        if (myHop % 2 == 0 && fMaxNext <= mySr / 5.0)
                        {
                            myY = AudioChordResampler.Decimate2(myY, Math.Sqrt(2.0), token);
                        }
                    }
                }
            }
            Report(progress, 86);
            return result;
        }

        private static int NormalizeSliceIndex(int index, int length)
        {
            if (index < 0) index += length;
            if (index < 0) index = 0;
            if (index > length) index = length;
            return index;
        }

        private static double[] Slice(double[] values, int start, int count)
        {
            double[] result = new double[count];
            Array.Copy(values, start, result, 0, count);
            return result;
        }

        private static double[] CqtFrequencies(int nBins, double fmin)
        {
            double[] result = new double[nBins];
            for (int k = 0; k < nBins; k++)
                result[k] = fmin * Math.Pow(2.0, (double)k / BinsPerOctave);
            return result;
        }

        private static double[] IntervalFrequenciesEqual(int nBins, double fmin, int bpo)
        {
            double[] ratios = new double[bpo];
            for (int i = 0; i < bpo; i++) ratios[i] = Math.Pow(2.0, (double)i / bpo);
            int nOctaves = (int)Math.Ceiling((double)nBins / bpo);
            double[] all = new double[nOctaves * bpo];
            for (int octave = 0; octave < nOctaves; octave++)
            {
                double factor = Math.Pow(2.0, octave);
                for (int i = 0; i < bpo; i++)
                    all[octave * bpo + i] = factor * ratios[i];
            }
            Array.Sort(all);
            double[] result = new double[nBins];
            for (int i = 0; i < nBins; i++) result[i] = all[i] * fmin;
            return result;
        }

        private static double[] RelativeBandwidth(double[] freqs)
        {
            int n = freqs.Length;
            double[] result = new double[n];
            if (n <= 1)
            {
                double r = Math.Pow(2.0, 1.0 / BinsPerOctave);
                result[0] = (r * r - 1.0) / (r * r + 1.0);
                return result;
            }
            double[] logf = new double[n];
            for (int i = 0; i < n; i++) logf[i] = Math.Log(freqs[i], 2.0);
            for (int i = 0; i < n; i++)
            {
                double bpo;
                if (i == 0) bpo = 1.0 / (logf[1] - logf[0]);
                else if (i == n - 1) bpo = 1.0 / (logf[n - 1] - logf[n - 2]);
                else bpo = 2.0 / (logf[i + 1] - logf[i - 1]);
                double power = Math.Pow(2.0, 2.0 / bpo);
                result[i] = (power - 1.0) / (power + 1.0);
            }
            return result;
        }

        private static void WaveletLengths(double[] freqs, double sr, double[] alpha,
            out double[] lengths, out double cutoff)
        {
            int n = freqs.Length;
            lengths = new double[n];
            cutoff = Double.NegativeInfinity;
            for (int i = 0; i < n; i++)
            {
                double q = 1.0 / alpha[i];
                lengths[i] = q * sr / freqs[i];
                double factor = 1.0 + (0.5 * HannWindowBandwidth) / q;
                double value = freqs[i] * factor;
                if (value > cutoff) cutoff = value;
            }
        }

        private static int EarlyDownsampleCount(double nyquist, double filterCutoff, int hopLength, int nOctaves)
        {
            int count1 = Math.Max(0, (int)Math.Ceiling(Math.Log(nyquist / filterCutoff, 2.0)) - 1 - 1);
            int numTwos = NumTwoFactors(hopLength);
            int count2 = Math.Max(0, numTwos - nOctaves + 1);
            return Math.Min(count1, count2);
        }

        private static int NumTwoFactors(int x)
        {
            if (x <= 0) return 0;
            int count = 0;
            while (x % 2 == 0) { count++; x /= 2; }
            return count;
        }

        private static int PaddedLength(double maxLength)
        {
            return (int)Math.Pow(2.0, Math.Ceiling(Math.Log(maxLength, 2.0)));
        }

        private static double[] ComputeFilterLengths(double[] freqs, double[] alpha, double sr)
        {
            double[] lengths = new double[freqs.Length];
            for (int i = 0; i < freqs.Length; i++)
            {
                double q = 1.0 / alpha[i];
                lengths[i] = q * sr / freqs[i];
            }
            return lengths;
        }

        private static void BuildWaveletRows(double[] freqs, double[] lengths, double sr, int paddedLength,
            out float[] rowsRe, out float[] rowsIm)
        {
            int nRows = freqs.Length;
            rowsRe = new float[nRows * paddedLength];
            rowsIm = new float[nRows * paddedLength];
            double twoPi = 2.0 * Math.PI;
            for (int row = 0; row < nRows; row++)
            {
                double ilen = lengths[row];
                double start = Math.Floor(-ilen / 2.0);
                double stop = Math.Floor(ilen / 2.0);
                int n = (int)(stop - start);
                double[] re = new double[n];
                double[] im = new double[n];
                double frequency = freqs[row];
                for (int j = 0; j < n; j++)
                {
                    double k = start + (double)j;
                    double angle = ((k * 2.0) * Math.PI * frequency) / sr;
                    double window = 0.5 - 0.5 * Math.Cos((twoPi * (double)j) / (double)n);
                    re[j] = Math.Cos(angle) * window;
                    im[j] = Math.Sin(angle) * window;
                }
                double norm = 0.0;
                for (int j = 0; j < n; j++)
                    norm += Math.Sqrt(re[j] * re[j] + im[j] * im[j]);
                int leftPad = (paddedLength - n) / 2;
                int offset = row * paddedLength + leftPad;
                for (int j = 0; j < n; j++)
                {
                    rowsRe[offset + j] = (float)(re[j] / norm);
                    rowsIm[offset + j] = (float)(im[j] / norm);
                }
            }
        }

        private static SparseBasis BuildPseudoBasis(double[] freqs, double sr, int hopLength, out int nfft)
        {
            double[] alpha = RelativeBandwidth(freqs);
            double[] lengths = ComputeFilterLengths(freqs, alpha, sr);
            double maxLength = 0.0;
            for (int i = 0; i < lengths.Length; i++)
                if (lengths[i] > maxLength) maxLength = lengths[i];
            int padded = PaddedLength(maxLength);
            nfft = padded;
            int hopTarget = 1 << (1 + (int)Math.Ceiling(Math.Log((double)hopLength, 2.0)));
            if (nfft < hopTarget) nfft = hopTarget;
            float[] rowsRe, rowsIm;
            BuildWaveletRows(freqs, lengths, sr, padded, out rowsRe, out rowsIm);
            int rows = freqs.Length;
            int bins = nfft / 2 + 1;
            float[] fftRe = new float[rows * bins];
            float[] fftIm = new float[rows * bins];
            ComplexFftPlan plan = new ComplexFftPlan(nfft);
            double[] inputRe = new double[nfft];
            double[] inputIm = new double[nfft];
            for (int row = 0; row < rows; row++)
            {
                double factor = lengths[row] / (double)nfft;
                Array.Clear(inputRe, 0, nfft);
                Array.Clear(inputIm, 0, nfft);
                int baseOffset = row * padded;
                for (int i = 0; i < padded; i++)
                {
                    inputRe[i] = (float)((double)rowsRe[baseOffset + i] * factor);
                    inputIm[i] = (float)((double)rowsIm[baseOffset + i] * factor);
                }
                plan.Transform(inputRe, inputIm);
                int outOffset = row * bins;
                for (int k = 0; k < bins; k++)
                {
                    fftRe[outOffset + k] = (float)inputRe[k];
                    fftIm[outOffset + k] = (float)inputIm[k];
                }
            }
            return SparsifyRows(fftRe, fftIm, rows, bins, true);
        }

        private static SparseBasis BuildFullBasis(double[] freqs, double[] alpha, double sr, out int nfft)
        {
            double[] lengths = ComputeFilterLengths(freqs, alpha, sr);
            double maxLength = 0.0;
            for (int i = 0; i < lengths.Length; i++)
                if (lengths[i] > maxLength) maxLength = lengths[i];
            int padded = PaddedLength(maxLength);
            nfft = padded;
            float[] rowsRe, rowsIm;
            BuildWaveletRows(freqs, lengths, sr, padded, out rowsRe, out rowsIm);
            int rows = freqs.Length;
            int bins = nfft / 2 + 1;
            float[] fftRe = new float[rows * bins];
            float[] fftIm = new float[rows * bins];
            ComplexFftPlan plan = new ComplexFftPlan(nfft);
            double[] inputRe = new double[nfft];
            double[] inputIm = new double[nfft];
            for (int row = 0; row < rows; row++)
            {
                double factor = lengths[row] / (double)nfft;
                int baseOffset = row * padded;
                for (int i = 0; i < padded; i++)
                {
                    inputRe[i] = (float)((double)rowsRe[baseOffset + i] * factor);
                    inputIm[i] = (float)((double)rowsIm[baseOffset + i] * factor);
                }
                plan.Transform(inputRe, inputIm);
                int outOffset = row * bins;
                for (int k = 0; k < bins; k++)
                {
                    fftRe[outOffset + k] = (float)inputRe[k];
                    fftIm[outOffset + k] = (float)inputIm[k];
                }
            }
            return SparsifyRows(fftRe, fftIm, rows, bins, false);
        }

        private static SparseBasis SparsifyRows(float[] fftRe, float[] fftIm, int rows, int cols, bool takeAbs)
        {
            SparseBasis basis = new SparseBasis();
            basis.Rows = rows;
            basis.RowStart = new int[rows + 1];
            List<int> columns = new List<int>(rows * 16);
            List<float> reList = new List<float>(rows * 16);
            List<float> imList = new List<float>(rows * 16);
            float[] magnitudes = new float[cols];
            float[] sorted = new float[cols];
            float[] cumulative = new float[cols];
            float quantile = 0.01f;
            for (int row = 0; row < rows; row++)
            {
                basis.RowStart[row] = columns.Count;
                int offset = row * cols;
                float norm = 0f;
                for (int c = 0; c < cols; c++)
                {
                    float re = fftRe[offset + c];
                    float im = fftIm[offset + c];
                    float magnitude = (float)Math.Sqrt((double)re * re + (double)im * im);
                    magnitudes[c] = magnitude;
                    sorted[c] = magnitude;
                    norm += magnitude;
                }
                Array.Sort(sorted);
                float accumulated = 0f;
                for (int c = 0; c < cols; c++)
                {
                    accumulated += sorted[c] / norm;
                    cumulative[c] = accumulated;
                }
                int thresholdIndex = -1;
                for (int c = 0; c < cols; c++)
                {
                    if (!(cumulative[c] < quantile)) { thresholdIndex = c; break; }
                }
                if (thresholdIndex < 0) thresholdIndex = 0;
                float threshold = sorted[thresholdIndex];
                for (int c = 0; c < cols; c++)
                {
                    if (!(magnitudes[c] >= threshold)) continue;
                    if (takeAbs)
                    {
                        if (magnitudes[c] == 0f) continue;
                        columns.Add(c);
                        reList.Add(magnitudes[c]);
                        imList.Add(0f);
                    }
                    else
                    {
                        float re = fftRe[offset + c];
                        float im = fftIm[offset + c];
                        if (re == 0f && im == 0f) continue;
                        columns.Add(c);
                        reList.Add(re);
                        imList.Add(im);
                    }
                }
            }
            basis.RowStart[rows] = columns.Count;
            basis.Columns = columns.ToArray();
            basis.Re = reList.ToArray();
            basis.Im = takeAbs ? null : imList.ToArray();
            return basis;
        }

        private static void ComputePseudoResponse(float[] y, int frames, SparseBasis basis, int nfft, int hop,
            float[][] result, int rowOffset, Action<int> progress, CancellationToken token)
        {
            double[] window = PeriodicHann(nfft);
            RealFftPlan plan = new RealFftPlan(nfft);
            int bins = nfft / 2 + 1;
            double[] input = new double[nfft];
            double[] outRe = new double[bins];
            double[] outIm = new double[bins];
            float[] specMagnitude = new float[bins];
            for (int frame = 0; frame < frames; frame++)
            {
                if ((frame & 63) == 0)
                {
                    token.ThrowIfCancellationRequested();
                    if (frame > 0) Report(progress, 12 + (int)(18.0 * frame / Math.Max(1, frames)));
                }
                int start = frame * hop - (nfft / 2);
                Array.Clear(input, 0, nfft);
                int from = Math.Max(0, -start);
                int to = Math.Min(nfft, y.Length - start);
                for (int i = from; i < to; i++)
                    input[i] = (double)y[start + i] * window[i];
                plan.Transform(input, outRe, outIm);
                for (int k = 0; k < bins; k++)
                {
                    float re = (float)outRe[k];
                    float im = (float)outIm[k];
                    specMagnitude[k] = (float)Math.Sqrt((double)re * re + (double)im * im);
                }
                for (int row = 0; row < basis.Rows; row++)
                {
                    double sum = 0.0;
                    int startIndex = basis.RowStart[row];
                    int endIndex = basis.RowStart[row + 1];
                    for (int p = startIndex; p < endIndex; p++)
                        sum += (double)basis.Re[p] * (double)specMagnitude[basis.Columns[p]];
                    float response = (float)sum;
                    result[rowOffset + row][frame] = (float)((double)response / 32.0);
                }
            }
        }

        private static void ComputeFullResponse(float[] y, int frames, SparseBasis basis, int nfft, int hop,
            float[][] result, int rowOffset, double[] sqrtLengths, Action<int> progress, int startPercent,
            int endPercent, CancellationToken token)
        {
            RealFftPlan plan = new RealFftPlan(nfft);
            int bins = nfft / 2 + 1;
            double[] input = new double[nfft];
            double[] outRe = new double[bins];
            double[] outIm = new double[bins];
            float[] specRe = new float[bins];
            float[] specIm = new float[bins];
            for (int frame = 0; frame < frames; frame++)
            {
                if ((frame & 63) == 0)
                {
                    token.ThrowIfCancellationRequested();
                    if (frame > 0)
                        Report(progress, startPercent + (int)((endPercent - startPercent) * (double)frame / Math.Max(1, frames)));
                }
                int start = frame * hop - (nfft / 2);
                Array.Clear(input, 0, nfft);
                int from = Math.Max(0, -start);
                int to = Math.Min(nfft, y.Length - start);
                for (int i = from; i < to; i++) input[i] = (double)y[start + i];
                plan.Transform(input, outRe, outIm);
                for (int k = 0; k < bins; k++)
                {
                    specRe[k] = (float)outRe[k];
                    specIm[k] = (float)outIm[k];
                }
                for (int row = 0; row < basis.Rows; row++)
                {
                    double sumRe = 0.0, sumIm = 0.0;
                    int startIndex = basis.RowStart[row];
                    int endIndex = basis.RowStart[row + 1];
                    for (int p = startIndex; p < endIndex; p++)
                    {
                        int column = basis.Columns[p];
                        float br = basis.Re[p];
                        float bi = basis.Im[p];
                        float dr = specRe[column];
                        float di = specIm[column];
                        sumRe += (double)br * dr - (double)bi * di;
                        sumIm += (double)br * di + (double)bi * dr;
                    }
                    float responseRe = (float)sumRe;
                    float responseIm = (float)sumIm;
                    double sqrtLength = sqrtLengths[row];
                    float scaledRe = (float)((double)responseRe / sqrtLength);
                    float scaledIm = (float)((double)responseIm / sqrtLength);
                    result[rowOffset + row][frame] =
                        (float)Math.Sqrt((double)scaledRe * scaledRe + (double)scaledIm * scaledIm);
                }
            }
        }

        private static double[] PeriodicHann(int length)
        {
            double[] window = new double[length];
            double twoPi = 2.0 * Math.PI;
            for (int i = 0; i < length; i++)
                window[i] = 0.5 - 0.5 * Math.Cos((twoPi * (double)i) / (double)length);
            return window;
        }

        private static void Report(Action<int> progress, int percent)
        {
            if (progress != null) progress(Math.Max(0, Math.Min(100, percent)));
        }

        private sealed class ComplexFftPlan
        {
            private readonly int n;
            private readonly int[] bitReverse;
            private readonly double[] rootsRe;
            private readonly double[] rootsIm;

            public ComplexFftPlan(int size)
            {
                n = size;
                int levels = 0;
                while ((1 << levels) < n) levels++;
                bitReverse = new int[n];
                for (int i = 0; i < n; i++)
                {
                    int value = i, reversed = 0;
                    for (int b = 0; b < levels; b++)
                    {
                        reversed = (reversed << 1) | (value & 1);
                        value >>= 1;
                    }
                    bitReverse[i] = reversed;
                }
                rootsRe = new double[n / 2];
                rootsIm = new double[n / 2];
                double twoPi = 2.0 * Math.PI;
                for (int i = 0; i < n / 2; i++)
                {
                    double angle = -twoPi * (double)i / (double)n;
                    rootsRe[i] = Math.Cos(angle);
                    rootsIm[i] = Math.Sin(angle);
                }
            }

            public void Transform(double[] re, double[] im)
            {
                for (int i = 0; i < n; i++)
                {
                    int j = bitReverse[i];
                    if (i < j)
                    {
                        double tr = re[i]; re[i] = re[j]; re[j] = tr;
                        double ti = im[i]; im[i] = im[j]; im[j] = ti;
                    }
                }
                for (int length = 2; length <= n; length <<= 1)
                {
                    int half = length >> 1;
                    int step = n / length;
                    for (int i = 0; i < n; i += length)
                    {
                        for (int j = 0; j < half; j++)
                        {
                            int twiddle = j * step;
                            double wr = rootsRe[twiddle];
                            double wi = rootsIm[twiddle];
                            int u = i + j;
                            int v = u + half;
                            double vr = re[v] * wr - im[v] * wi;
                            double vi = re[v] * wi + im[v] * wr;
                            re[v] = re[u] - vr;
                            im[v] = im[u] - vi;
                            re[u] += vr;
                            im[u] += vi;
                        }
                    }
                }
            }
        }

        private sealed class RealFftPlan
        {
            private readonly int n;
            private readonly int m;
            private readonly ComplexFftPlan halfPlan;
            private readonly double[] twiddleCos;
            private readonly double[] twiddleSin;
            private readonly double[] zRe;
            private readonly double[] zIm;

            public RealFftPlan(int size)
            {
                n = size;
                m = n / 2;
                halfPlan = new ComplexFftPlan(m);
                twiddleCos = new double[m + 1];
                twiddleSin = new double[m + 1];
                double twoPi = 2.0 * Math.PI;
                for (int k = 0; k <= m; k++)
                {
                    double angle = twoPi * (double)k / (double)n;
                    twiddleCos[k] = Math.Cos(angle);
                    twiddleSin[k] = Math.Sin(angle);
                }
                zRe = new double[m];
                zIm = new double[m];
            }

            public void Transform(double[] input, double[] outRe, double[] outIm)
            {
                for (int j = 0; j < m; j++)
                {
                    zRe[j] = input[2 * j];
                    zIm[j] = input[2 * j + 1];
                }
                halfPlan.Transform(zRe, zIm);
                for (int k = 0; k <= m; k++)
                {
                    int other = k == 0 || k == m ? 0 : m - k;
                    double zr = k == m ? zRe[0] : zRe[k];
                    double zi = k == m ? zIm[0] : zIm[k];
                    double sr = zRe[other];
                    double si = zIm[other];
                    double er = 0.5 * (zr + sr);
                    double ei = 0.5 * (zi - si);
                    double or = 0.5 * (zi + si);
                    double oi = 0.5 * (sr - zr);
                    double c = twiddleCos[k];
                    double s = twiddleSin[k];
                    double wor = c * or + s * oi;
                    double woi = c * oi - s * or;
                    outRe[k] = er + wor;
                    outIm[k] = ei + woi;
                }
            }
        }
    }
}
