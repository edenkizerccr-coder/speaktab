using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    // FreePats Spanish classical guitar recordings for automatic nylon guitar playback.
    public static class NylonGuitarPlayback
    {
        private const int SampleRate = 44100;
        private sealed class Sample
        {
            public int Root;
            public float[] Audio;
        }

        private static readonly Lazy<Sample[]> samples = new Lazy<Sample[]>(LoadSamples, true);

        public static byte[] Render(GuitarPlaybackPlan plan, CancellationToken token)
        {
            PlaybackLimits.CheckRender(plan);
            token.ThrowIfCancellationRequested();
            int length = checked((int)Math.Ceiling(plan.Duration * SampleRate));
            float[] mix = new float[length];
            Sample[] library = samples.Value;
            foreach (GuitarSound note in plan.Sounds)
            {
                token.ThrowIfCancellationRequested();
                if (note.IsCountIn) { AddCountIn(mix, note); continue; }
                if (note.IsPercussion || note.Midi < 0 || note.Midi > 127 || note.Gain <= 0) continue;
                Sample source = library[note.Midi];
                double ratio = Math.Pow(2, (note.Midi - source.Root) / 12.0);
                int offset = (int)Math.Round(note.Start * SampleRate);
                int gate = Math.Max(1, (int)Math.Round(note.Duration * SampleRate));
                int release = Math.Max(1, (int)Math.Round((note.ReleaseSeconds < .03 ? note.ReleaseSeconds : .25) * SampleRate));
                int available = Math.Min(source.Audio.Length - 1, (int)Math.Ceiling((gate + release) * ratio));
                for (int frame = 0; frame * ratio < available && offset + frame < length; frame++)
                {
                    if ((frame & 8191) == 0) token.ThrowIfCancellationRequested();
                    double sourcePosition = frame * ratio;
                    int index = (int)sourcePosition;
                    if (index + 1 >= source.Audio.Length) break;
                    double value = source.Audio[index] +
                        (source.Audio[index + 1] - source.Audio[index]) * (sourcePosition - index);
                    double envelope = frame < gate ? 1 : Math.Max(0, 1 - (frame - gate) / (double)release);
                    double fraction = Math.Min(1, frame / (double)gate);
                    double dynamic = 1 + (note.EndGainRatio - 1) * fraction;
                    mix[offset + frame] += (float)(value * envelope * note.Gain * Math.Max(0, dynamic));
                }
            }
            double peak = 0;
            foreach (float value in mix) peak = Math.Max(peak, Math.Abs(value));
            double scale = peak > .88 ? .88 / peak : 1;
            using (var memory = new MemoryStream(44 + length * 2))
            using (var writer = new BinaryWriter(memory))
            {
                writer.Write(Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + length * 2);
                writer.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16);
                writer.Write((short)1); writer.Write((short)1); writer.Write(SampleRate);
                writer.Write(SampleRate * 2); writer.Write((short)2); writer.Write((short)16);
                writer.Write(Encoding.ASCII.GetBytes("data")); writer.Write(length * 2);
                for (int i = 0; i < length; i++)
                {
                    if ((i & 16383) == 0) token.ThrowIfCancellationRequested();
                    writer.Write((short)Math.Max(-32767, Math.Min(32767, Math.Round(mix[i] * scale * 32767))));
                }
                return memory.ToArray();
            }
        }

        private static void AddCountIn(float[] mix, GuitarSound note)
        {
            int offset = Math.Max(0, (int)Math.Round(note.Start * SampleRate));
            int count = Math.Min((int)(.055 * SampleRate), mix.Length - offset);
            double frequency = note.Midi == 88 ? 1046.5 : 783.99;
            for (int i = 0; i < count; i++)
            {
                double fade = Math.Exp(-i / (SampleRate * .012));
                mix[offset + i] += (float)(.15 * fade * Math.Sin(2 * Math.PI * frequency * i / SampleRate));
            }
        }

        private static Sample[] LoadSamples()
        {
            var roots = new List<Sample>();
            using (var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("NylonGuitarSamples"))
            {
                if (resource == null) throw new InvalidDataException("The nylon guitar recordings are missing.");
                using (var packed = new DeflateStream(resource, CompressionMode.Decompress))
                using (var reader = new BinaryReader(packed))
                {
                    if (reader.ReadInt32() != SampleRate || reader.ReadInt32() != 48)
                        throw new InvalidDataException("Invalid nylon guitar recording bank.");
                    for (int i = 0; i < 48; i++)
                    {
                        int root = reader.ReadInt32(), count = reader.ReadInt32();
                        if (root < 0 || root > 127 || count < 1 || count > SampleRate * 6 ||
                            roots.Any(sample => sample.Root == root))
                            throw new InvalidDataException("Invalid nylon guitar sample.");
                        var audio = new float[count];
                        for (int frame = 0; frame < count; frame++) audio[frame] = reader.ReadInt16() / 32768f;
                        roots.Add(new Sample { Root = root, Audio = audio });
                    }
                    if (packed.ReadByte() != -1) throw new InvalidDataException("Unexpected nylon guitar sample data.");
                }
            }
            var byPitch = new Sample[128];
            for (int pitch = 0; pitch < byPitch.Length; pitch++)
            {
                int key = pitch;
                byPitch[pitch] = roots.OrderBy(sample => Math.Abs(sample.Root - key)).First();
            }
            return byPitch;
        }
    }
}
