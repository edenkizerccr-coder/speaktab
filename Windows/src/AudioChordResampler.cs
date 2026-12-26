using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    // High quality resampling used by the local audio chord model.
    // The exact 2:1 soxr_hq decimation kernel was measured from soxr and is
    // embedded; other rational rates use a windowed-sinc (Kaiser) resampler.
    internal static class AudioChordResampler
    {
        private const int KernelHalf = 192;
        private static readonly double[] DecimateKernel = LoadDecimateKernel();

        private static double[] LoadDecimateKernel()
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SoxrDecimate2.bin"))
            {
                if (stream == null) throw new InvalidOperationException("The resampling kernel resource is missing.");
                byte[] bytes = new byte[(KernelHalf + 1) * 8];
                int offset = 0;
                while (offset < bytes.Length)
                {
                    int read = stream.Read(bytes, offset, bytes.Length - offset);
                    if (read <= 0) throw new InvalidDataException("The resampling kernel resource is truncated.");
                    offset += read;
                }
                double[] result = new double[KernelHalf + 1];
                for (int i = 0; i < result.Length; i++)
                    result[i] = BitConverter.ToDouble(bytes, i * 8);
                return result;
            }
        }

        public static float[] ResampleToTarget(float[] input, int sourceRate, int targetRate, CancellationToken token)
        {
            if (input == null) throw new ArgumentNullException("input");
            if (sourceRate <= 0 || targetRate <= 0) throw new ArgumentOutOfRangeException("sourceRate");
            if (sourceRate == targetRate) return input;
            // librosa.load resamples without the scale=True energy factor.
            if (sourceRate == targetRate * 2) return Decimate2(input, 1.0, token);
            return ResampleRational(input, sourceRate, targetRate, 1.0, token);
        }

        public static float[] Decimate2(float[] input, double scale, CancellationToken token)
        {
            if (input == null) throw new ArgumentNullException("input");
            int length = input.Length;
            int outputLength = (length + 1) / 2;
            float[] output = new float[outputLength];
            if (length == 0) return output;
            for (int k = 0; k < outputLength; k++)
            {
                if ((k & 1023) == 0) token.ThrowIfCancellationRequested();
                int center = k * 2;
                double sum = DecimateKernel[0] * input[center];
                int maxLag = Math.Min(KernelHalf, Math.Max(center, length - 1 - center));
                for (int lag = 1; lag <= maxLag; lag++)
                {
                    double pair = 0.0;
                    int left = center - lag;
                    int right = center + lag;
                    if (left >= 0) pair += input[left];
                    if (right < length) pair += input[right];
                    sum += DecimateKernel[lag] * pair;
                }
                output[k] = (float)(sum * scale);
            }
            return output;
        }

        private static float[] ResampleRational(float[] input, int sourceRate, int targetRate, double scale, CancellationToken token)
        {
            int inputLength = input.Length;
            if (inputLength == 0) return new float[0];
            long outputLengthLong = ((long)inputLength * targetRate + sourceRate - 1) / sourceRate;
            if (outputLengthLong < 1) outputLengthLong = 1;
            int outputLength = (int)outputLengthLong;
            int divisor = Gcd(sourceRate, targetRate);
            int num = sourceRate / divisor;
            int den = targetRate / divisor;
            double cutoff = sourceRate > targetRate ? (double)targetRate / sourceRate : 1.0;
            cutoff *= 0.96;
            double halfWidth = 16.0 / Math.Min(1.0, cutoff);
            int radius = (int)Math.Ceiling(halfWidth);
            int taps = 2 * radius;
            double beta = 9.0;
            double i0Beta = BesselI0(beta);
            int[] phaseBase = new int[den];
            double[] weights = new double[(int)((long)den * taps)];
            for (int phase = 0; phase < den; phase++)
            {
                if ((phase & 1023) == 0) token.ThrowIfCancellationRequested();
                long numerator = (long)phase * num;
                phaseBase[phase] = (int)(numerator / den);
                double fraction = (double)(numerator % den) / den;
                int offset = phase * taps;
                for (int tap = 0; tap < taps; tap++)
                {
                    double x = fraction + radius - 1 - tap;
                    double normalized = x / halfWidth;
                    if (normalized <= -1.0 || normalized >= 1.0)
                    {
                        weights[offset + tap] = 0.0;
                        continue;
                    }
                    double window = BesselI0(beta * Math.Sqrt(1.0 - normalized * normalized)) / i0Beta;
                    double arg = Math.PI * cutoff * x;
                    double sinc = Math.Abs(arg) < 1e-12 ? 1.0 : Math.Sin(arg) / arg;
                    weights[offset + tap] = cutoff * sinc * window;
                }
            }
            float[] output = new float[outputLength];
            int currentPhase = 0;
            long baseIndex = 0;
            for (int j = 0; j < outputLength; j++)
            {
                if ((j & 1023) == 0) token.ThrowIfCancellationRequested();
                int center = (int)(baseIndex + phaseBase[currentPhase]);
                int start = center - radius + 1;
                int offset = currentPhase * taps;
                double sum = 0.0;
                double weightSum = 0.0;
                int first = Math.Max(0, -start);
                int last = Math.Min(taps, inputLength - start);
                for (int tap = first; tap < last; tap++)
                {
                    double w = weights[offset + tap];
                    if (w == 0.0) continue;
                    sum += w * input[start + tap];
                    weightSum += w;
                }
                output[j] = Math.Abs(weightSum) < 1e-12 ? 0f : (float)(scale * sum / weightSum);
                currentPhase++;
                if (currentPhase == den)
                {
                    currentPhase = 0;
                    baseIndex += num;
                }
            }
            return output;
        }

        private static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int t = a % b;
                a = b;
                b = t;
            }
            return a;
        }

        private static double BesselI0(double x)
        {
            double sum = 1.0;
            double term = 1.0;
            double half = x / 2.0;
            for (int k = 1; k < 64; k++)
            {
                term *= (half / k) * (half / k);
                sum += term;
                if (Math.Abs(term) < 1e-16 * Math.Abs(sum)) break;
            }
            return sum;
        }
    }
}
