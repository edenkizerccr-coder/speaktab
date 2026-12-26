using System;
using System.Globalization;
using System.IO;
using System.Reflection;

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

        public static float[] ResampleToTarget(float[] input, int sourceRate, int targetRate)
        {
            if (input == null) throw new ArgumentNullException("input");
            if (sourceRate <= 0 || targetRate <= 0) throw new ArgumentOutOfRangeException("sourceRate");
            if (sourceRate == targetRate) return input;
            // librosa.load resamples without the scale=True energy factor.
            if (sourceRate == targetRate * 2) return Decimate2(input, 1.0);
            return ResampleWindowedSinc(input, sourceRate, targetRate, 1.0);
        }

        public static float[] Decimate2(float[] input, double scale)
        {
            if (input == null) throw new ArgumentNullException("input");
            int length = input.Length;
            int outputLength = (length + 1) / 2;
            float[] output = new float[outputLength];
            if (length == 0) return output;
            for (int k = 0; k < outputLength; k++)
            {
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

        private static float[] ResampleWindowedSinc(float[] input, int sourceRate, int targetRate, double scale)
        {
            int inputLength = input.Length;
            if (inputLength == 0) return new float[0];
            long outputLengthLong = ((long)inputLength * targetRate + sourceRate - 1) / sourceRate;
            if (outputLengthLong < 1) outputLengthLong = 1;
            int outputLength = (int)outputLengthLong;
            double ratio = (double)sourceRate / targetRate;
            double cutoff = sourceRate > targetRate ? (double)targetRate / sourceRate : 1.0;
            cutoff *= 0.96;
            double halfWidth = 32.0 / Math.Min(1.0, cutoff);
            int radius = (int)Math.Ceiling(halfWidth);
            double beta = 9.0;
            double i0Beta = BesselI0(beta);
            double[] weights = new double[2 * radius + 2];
            float[] output = new float[outputLength];
            for (int j = 0; j < outputLength; j++)
            {
                double position = j * (double)sourceRate / targetRate;
                int start = (int)Math.Floor(position) - radius + 1;
                int end = (int)Math.Floor(position) + radius;
                double sum = 0.0;
                double weightSum = 0.0;
                int used = 0;
                for (int i = start; i <= end; i++)
                {
                    if (i < 0 || i >= inputLength) continue;
                    double x = position - i;
                    double normalized = x / halfWidth;
                    if (normalized <= -1.0 || normalized >= 1.0) continue;
                    double window = BesselI0(beta * Math.Sqrt(1.0 - normalized * normalized)) / i0Beta;
                    double arg = Math.PI * cutoff * x;
                    double sinc = Math.Abs(arg) < 1e-12 ? 1.0 : Math.Sin(arg) / arg;
                    double w = cutoff * sinc * window;
                    weights[used] = w;
                    sum += w * input[i];
                    weightSum += w;
                    used++;
                }
                if (used == 0 || Math.Abs(weightSum) < 1e-12) output[j] = 0f;
                else output[j] = (float)(scale * sum / weightSum);
            }
            return output;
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
