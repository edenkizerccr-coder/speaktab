using System;
using System.IO;
using System.Threading;
using AccessibleGuitarTabReader;

internal static class EnhancedGuitarRendererProbe
{
    private const int Rate = 44100;

    private static void Check(bool condition, string label)
    {
        if (!condition) throw new Exception(label);
        Console.WriteLine("PASS " + label);
    }

    private static void Write16(byte[] bytes, int offset, int value)
    {
        bytes[offset] = (byte)value;
        bytes[offset + 1] = (byte)(value >> 8);
    }

    private static void Write32(byte[] bytes, int offset, int value)
    {
        bytes[offset] = (byte)value;
        bytes[offset + 1] = (byte)(value >> 8);
        bytes[offset + 2] = (byte)(value >> 16);
        bytes[offset + 3] = (byte)(value >> 24);
    }

    private static int Read16(byte[] bytes, int offset)
    {
        return bytes[offset] | (bytes[offset + 1] << 8);
    }

    private static int Read32(byte[] bytes, int offset)
    {
        return bytes[offset] | (bytes[offset + 1] << 8) |
            (bytes[offset + 2] << 16) | (bytes[offset + 3] << 24);
    }

    private static byte[] SyntheticGuitarLikeWave()
    {
        const int seconds = 2;
        int frames = seconds * Rate;
        byte[] wave = new byte[44 + frames * 2];
        Buffer.BlockCopy(System.Text.Encoding.ASCII.GetBytes("RIFF"), 0, wave, 0, 4);
        Write32(wave, 4, wave.Length - 8);
        Buffer.BlockCopy(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "), 0, wave, 8, 8);
        Write32(wave, 16, 16);
        Write16(wave, 20, 1);
        Write16(wave, 22, 1);
        Write32(wave, 24, Rate);
        Write32(wave, 28, Rate * 2);
        Write16(wave, 32, 2);
        Write16(wave, 34, 16);
        Buffer.BlockCopy(System.Text.Encoding.ASCII.GetBytes("data"), 0, wave, 36, 4);
        Write32(wave, 40, frames * 2);
        double[] starts = { .15, .75, 1.25 };
        double[] pitches = { 196, 246.94, 329.63 };
        for (int frame = 0; frame < frames; frame++)
        {
            double time = frame / (double)Rate;
            double mix = 0;
            for (int note = 0; note < starts.Length; note++)
            {
                double age = time - starts[note];
                if (age < 0 || age > .55) continue;
                double envelope = (1 - Math.Exp(-age * 120)) * Math.Exp(-age * 5);
                double phase = 2 * Math.PI * pitches[note] * age;
                mix += envelope * (Math.Sin(phase) + .3 * Math.Sin(2 * phase) +
                    .1 * Math.Sin(3 * phase)) * 6500;
            }
            Write16(wave, 44 + frame * 2, (short)Math.Max(-25000, Math.Min(25000, mix)));
        }
        return wave;
    }

    public static int Main(string[] args)
    {
        try
        {
            byte[] original = SyntheticGuitarLikeWave();
            byte[] enhanced;
            Check(EnhancedGuitarRenderer.TryEnhance(original,
                new[] { .15, .75, 1.25 }, CancellationToken.None, out enhanced),
                "Known mono PCM WAV enhances");
            Check(Read16(enhanced, 22) == 2 && Read16(enhanced, 32) == 4 &&
                Read32(enhanced, 28) == Rate * 4, "Stereo header is coherent");
            Check(Read32(enhanced, 40) == (original.Length - 44) * 2 &&
                enhanced.Length == 44 + Read32(enhanced, 40),
                "Frame count and duration stay unchanged");
            int first = (int)(.15 * Rate);
            bool changed = false, stereoWidth = false;
            for (int frame = first; frame < first + Rate / 5; frame++)
            {
                int mono = (short)Read16(original, 44 + frame * 2);
                int left = (short)Read16(enhanced, 44 + frame * 4);
                int right = (short)Read16(enhanced, 46 + frame * 4);
                if (left != mono) changed = true;
                if (left != right) stereoWidth = true;
            }
            Check(changed && stereoWidth, "Post-processing changes sound and creates stereo width");
            byte[] unsupported = new byte[10], fallback;
            Check(!EnhancedGuitarRenderer.TryEnhance(unsupported, null,
                CancellationToken.None, out fallback) &&
                Object.ReferenceEquals(unsupported, fallback),
                "Unsupported input preserves original playback bytes");
            using (var cancelled = new CancellationTokenSource())
            {
                cancelled.Cancel();
                bool sawCancellation = false;
                try { EnhancedGuitarRenderer.TryEnhance(original, null,
                    cancelled.Token, out fallback); }
                catch (OperationCanceledException) { sawCancellation = true; }
                Check(sawCancellation, "Cancellation remains responsive");
            }
            if (args.Length > 0)
            {
                Directory.CreateDirectory(args[0]);
                File.WriteAllBytes(Path.Combine(args[0], "synthetic-original.wav"), original);
                File.WriteAllBytes(Path.Combine(args[0], "synthetic-enhanced.wav"), enhanced);
                Console.WriteLine("Synthetic A/B WAV files written for optional listening.");
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("FAIL " + error);
            return 1;
        }
    }
}
