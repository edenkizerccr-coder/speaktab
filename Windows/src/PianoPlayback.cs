using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    // Uses the same timing and attack plan as guitar playback. Only the
    // instrument sample bank changes for a piano/keyboard score.
    public static class PianoPlayback
    {
        public const int SampleRate = 44100;
        private const int LowestMidi = 21;
        private const int HighestMidi = 108;
        private static readonly Lazy<Dictionary<int, float[]>> samples =
            new Lazy<Dictionary<int, float[]>>(LoadSamples, true);

        public static byte[] Render(GuitarPlaybackPlan plan, BeatChart chart, CancellationToken token)
        {
            if (chart == null || chart.PlaybackPedals == null || chart.PlaybackPedals.Count == 0)
                return Render(plan, token);
            GuitarPlaybackPlan sustained = PedalPlayback.SustainPianoPlan(plan, chart);
            if (!Object.ReferenceEquals(sustained, plan))
                plan.Notice += " Written sustain-pedal timing is approximated using the retained piano recordings.";
            return Render(sustained, token);
        }

        public static byte[] Render(GuitarPlaybackPlan plan, CancellationToken token)
        {
            PlaybackLimits.CheckRender(plan);
            token.ThrowIfCancellationRequested();
            int length = checked((int)Math.Ceiling(plan.Duration * SampleRate));
            float[] mix = new float[length];
            var library = samples.Value;
            foreach (var note in plan.Sounds)
            {
                token.ThrowIfCancellationRequested();
                int nearest = Math.Max(LowestMidi, Math.Min(HighestMidi, note.Midi));
                float[] sample = library[nearest];
                double ratio = Math.Pow(2, (note.Midi - nearest) / 12.0);
                int offset = (int)Math.Round(note.Start * SampleRate);
                int gate = Math.Max(1, (int)(note.Duration * SampleRate));
                int release = Math.Max(1, (int)Math.Round(note.ReleaseSeconds * SampleRate));
                for (int j = 0; j < gate + release && offset + j < length; j++)
                {
                    if ((j & 8191) == 0) token.ThrowIfCancellationRequested();
                    double position = j * ratio;
                    int sampleIndex = (int)position;
                    if (sampleIndex + 1 >= sample.Length) break;
                    double value = sample[sampleIndex] +
                        (sample[sampleIndex + 1] - sample[sampleIndex]) * (position - sampleIndex);
                    double envelope = j < gate ? 1 : Math.Max(0, 1 - (j - gate) / (double)release);
                    mix[offset + j] += (float)(value * envelope * note.Gain);
                }
            }
            double peak = 0;
            foreach (float value in mix) peak = Math.Max(peak, Math.Abs(value));
            double gain = peak > .88 ? .88 / peak : 1;
            using (var memory = new MemoryStream(44 + length * 2))
            using (var writer = new BinaryWriter(memory))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + length * 2);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(SampleRate);
                writer.Write(SampleRate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                writer.Write(length * 2);
                for (int i = 0; i < length; i++)
                {
                    if ((i & 16383) == 0) token.ThrowIfCancellationRequested();
                    writer.Write((short)Math.Max(-32767,
                        Math.Min(32767, Math.Round(mix[i] * gain * 32767))));
                }
                return memory.ToArray();
            }
        }

        private static Dictionary<int, float[]> LoadSamples()
        {
            var result = new Dictionary<int, float[]>();
            var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("PianoSamples");
            if (resource == null) throw new InvalidDataException("Piano sample bank is missing.");
            using (resource)
            using (var packed = new DeflateStream(resource, CompressionMode.Decompress))
            using (var reader = new BinaryReader(packed))
            {
                if (reader.ReadInt32() != SampleRate)
                    throw new InvalidDataException("Unexpected piano sample rate.");
                int count = reader.ReadInt32();
                if (count != HighestMidi - LowestMidi + 1)
                    throw new InvalidDataException("Incomplete piano sound library.");
                for (int expected = LowestMidi; expected <= HighestMidi; expected++)
                {
                    int midi = reader.ReadInt32();
                    int frames = reader.ReadInt32();
                    if (midi != expected || frames < 2 || frames > SampleRate * 8)
                        throw new InvalidDataException("Invalid piano sample.");
                    float[] sample = new float[frames];
                    for (int i = 0; i < frames; i++) sample[i] = reader.ReadInt16() / 32768f;
                    result.Add(midi, sample);
                }
                if (packed.ReadByte() != -1)
                    throw new InvalidDataException("Unexpected extra piano sample data.");
            }
            return result;
        }
    }
}
