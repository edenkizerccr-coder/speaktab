using System;
using System.Collections.Generic;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    /// <summary>
    /// Optional post-processing for the existing licensed acoustic-guitar WAV.
    /// It does not change the score, note times, or the default playback path.
    /// Long or unsupported WAVs stay on the original renderer.
    /// </summary>
    public static class EnhancedGuitarRenderer
    {
        private const int HeaderBytes = 44;
        private const int SampleRate = 44100;
        private const int MaximumEnhancedSeconds = 180;
        private const int AttackFrames = 1103; // 25 ms
        private const int LeftEarlyFrames = 529; // 12 ms
        private const int RightEarlyFrames = 750; // 17 ms
        private const int LeftLateFrames = 1808; // 41 ms
        private const int RightLateFrames = 2337; // 53 ms

        /// <summary>
        /// Converts a standard 44.1 kHz mono 16-bit PCM WAV to stereo with a
        /// restrained pluck transient and short, asymmetric room reflections.
        /// Returns false, leaving <paramref name="result"/> as the original
        /// bytes, if the input format is unsupported or exceeds three minutes.
        /// No extra sample bank, network access, or user music is required.
        /// </summary>
        public static bool TryEnhance(byte[] original, IEnumerable<double> attackSeconds,
            CancellationToken cancellationToken, out byte[] result)
        {
            result = original;
            int frames;
            if (!IsSupported(original, out frames) || frames > SampleRate * MaximumEnhancedSeconds)
                return false;

            cancellationToken.ThrowIfCancellationRequested();
            int[] attacks = AttackFramesFromTimes(attackSeconds, frames);
            byte[] stereo = new byte[HeaderBytes + frames * 4];
            Buffer.BlockCopy(original, 0, stereo, 0, HeaderBytes);
            WriteInt32(stereo, 4, 36 + frames * 4);
            WriteInt16(stereo, 22, 2); // two channels
            WriteInt32(stereo, 28, SampleRate * 4); // byte rate
            WriteInt16(stereo, 32, 4); // block alignment
            WriteInt32(stereo, 40, frames * 4);

            int nextAttack = 0;
            int mostRecentAttack = -AttackFrames;
            for (int frame = 0; frame < frames; frame++)
            {
                if ((frame & 8191) == 0) cancellationToken.ThrowIfCancellationRequested();
                while (nextAttack < attacks.Length && attacks[nextAttack] <= frame)
                    mostRecentAttack = attacks[nextAttack++];
                int age = frame - mostRecentAttack;
                double transient = age >= 0 && age < AttackFrames
                    ? 1.0 + .06 * (1.0 - age / (double)AttackFrames)
                    : 1.0;

                int dry = ReadSample(original, frame);
                double left = .92 * transient * dry
                    + .055 * ReadSample(original, frame - LeftEarlyFrames)
                    + .028 * ReadSample(original, frame - LeftLateFrames);
                double right = .92 * transient * dry
                    + .055 * ReadSample(original, frame - RightEarlyFrames)
                    + .028 * ReadSample(original, frame - RightLateFrames);
                WriteInt16(stereo, HeaderBytes + frame * 4, ClampSample(left));
                WriteInt16(stereo, HeaderBytes + frame * 4 + 2, ClampSample(right));
            }
            result = stereo;
            return true;
        }

        private static bool IsSupported(byte[] data, out int frames)
        {
            frames = 0;
            if (data == null || data.Length < HeaderBytes ||
                !Matches(data, 0, "RIFF") || !Matches(data, 8, "WAVE") ||
                !Matches(data, 12, "fmt ") || !Matches(data, 36, "data") ||
                ReadInt32(data, 16) != 16 || ReadInt16(data, 20) != 1 ||
                ReadInt16(data, 22) != 1 || ReadInt32(data, 24) != SampleRate ||
                ReadInt16(data, 32) != 2 || ReadInt16(data, 34) != 16)
                return false;
            int dataBytes = ReadInt32(data, 40);
            if (dataBytes < 0 || (dataBytes & 1) != 0 || dataBytes != data.Length - HeaderBytes ||
                ReadInt32(data, 4) != data.Length - 8)
                return false;
            frames = dataBytes / 2;
            return true;
        }

        private static int[] AttackFramesFromTimes(IEnumerable<double> seconds, int totalFrames)
        {
            var frames = new List<int>();
            if (seconds != null)
            {
                foreach (double second in seconds)
                    if (!Double.IsNaN(second) && !Double.IsInfinity(second) && second >= 0 &&
                        second < totalFrames / (double)SampleRate)
                        frames.Add((int)Math.Round(second * SampleRate));
            }
            frames.Sort();
            return frames.ToArray();
        }

        private static bool Matches(byte[] bytes, int offset, string ascii)
        {
            for (int i = 0; i < ascii.Length; i++)
                if (bytes[offset + i] != (byte)ascii[i]) return false;
            return true;
        }

        private static int ReadInt16(byte[] bytes, int offset)
        {
            return bytes[offset] | (bytes[offset + 1] << 8);
        }

        private static int ReadInt32(byte[] bytes, int offset)
        {
            return bytes[offset] | (bytes[offset + 1] << 8) |
                (bytes[offset + 2] << 16) | (bytes[offset + 3] << 24);
        }

        private static int ReadSample(byte[] bytes, int frame)
        {
            if (frame < 0) return 0;
            int offset = HeaderBytes + frame * 2;
            return (short)(bytes[offset] | (bytes[offset + 1] << 8));
        }

        private static short ClampSample(double value)
        {
            return (short)Math.Max(-32768, Math.Min(32767, Math.Round(value)));
        }

        private static void WriteInt16(byte[] bytes, int offset, int value)
        {
            bytes[offset] = (byte)value;
            bytes[offset + 1] = (byte)(value >> 8);
        }

        private static void WriteInt32(byte[] bytes, int offset, int value)
        {
            bytes[offset] = (byte)value;
            bytes[offset + 1] = (byte)(value >> 8);
            bytes[offset + 2] = (byte)(value >> 16);
            bytes[offset + 3] = (byte)(value >> 24);
        }
    }
}
