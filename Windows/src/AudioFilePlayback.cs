using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    // Decoded PCM data for playing an original WAV recording through the same
    // LiveVoiceAudio stream used by synthesized playback.
    internal sealed class AudioPcmData
    {
        public int SampleRate;
        public int Channels;
        public byte[] Pcm16;
        public double DurationSeconds;

        public GuitarPlaybackPlan PlanReading(BeatChart chart, int startIndex, int endExclusive)
        {
            var plan = PlanRange(chart, startIndex, endExclusive);
            if (startIndex == 0 && endExclusive < 0 && plan.AudioStartSeconds > 0)
            {
                // The guide may begin after the recording. Play the lead-in
                // and keep every cursor event on its original recording time.
                double leadIn = plan.AudioStartSeconds;
                foreach (var cursor in plan.Positions) cursor.Seconds += leadIn;
                plan.Duration += leadIn;
                plan.AudioStartSeconds = 0;
            }
            return plan;
        }

        public GuitarPlaybackPlan PlanRange(BeatChart chart, int startIndex, int endExclusive)
        {
            if (startIndex < 0 || startIndex >= chart.Beats.Count)
                throw new InvalidOperationException("Choose a position in the audio guide.");
            double bpm = chart.PlaybackTempos.Count > 0 ? chart.PlaybackTempos[0].Bpm : 120;
            if (!(bpm > 0) || Double.IsInfinity(bpm)) bpm = 120;
            double secondsPerBeat = 60.0 / bpm;
            // First-beat playback includes any lead-in inside the saved range.
            // Later beats and all chord cues stay on the original recording's clock.
            double rangeStart = chart.AudioPlaybackStartSeconds > 0 ? chart.AudioPlaybackStartSeconds : 0;
            double rangeEnd = chart.AudioPlaybackEndSeconds > 0
                ? Math.Min(chart.AudioPlaybackEndSeconds, DurationSeconds) : DurationSeconds;
            double downbeat = chart.AudioFirstDownbeatSeconds > rangeStart ? chart.AudioFirstDownbeatSeconds : rangeStart;
            Func<int, double> beatTime = index => index == 0 ? rangeStart : downbeat + index * secondsPerBeat;
            double start = beatTime(startIndex);
            int endIndex = endExclusive < 0 ? chart.Beats.Count : Math.Min(chart.Beats.Count, endExclusive);
            double end = endIndex == chart.Beats.Count ? rangeEnd : Math.Min(rangeEnd, beatTime(endIndex));
            if (start >= end) throw new InvalidOperationException(AppLocale.Text("audio.analysis.play.beyond",
                "The recording ends before this beat. Choose an earlier beat."));
            var plan = new GuitarPlaybackPlan { AudioStartSeconds = start, Duration = end - start };
            for (int i = startIndex; i < endIndex; i++)
            {
                double at = beatTime(i);
                if (at >= end) break;
                plan.Positions.Add(new PlaybackCursor { Index = i, Seconds = at - start });
            }
            return plan;
        }

        public IEnumerable<byte[]> Blocks(GuitarPlaybackPlan plan)
        {
            int blockBytes = Math.Max(2 * Channels, SampleRate * Channels * 2 / 20);
            blockBytes -= blockBytes % (2 * Channels);
            if (blockBytes <= 0) blockBytes = 2 * Channels;
            int frameBytes = 2 * Channels;
            int totalFrames = Pcm16.Length / frameBytes;
            int first = (int)Math.Min(totalFrames, Math.Round(plan.AudioStartSeconds * SampleRate));
            int last = (int)Math.Min(totalFrames, Math.Round((plan.AudioStartSeconds + plan.Duration) * SampleRate));
            int end = last * frameBytes;
            int offset = first * frameBytes;
            while (offset < end)
            {
                int length = Math.Min(blockBytes, end - offset);
                byte[] block = new byte[length];
                Buffer.BlockCopy(Pcm16, offset, block, 0, length);
                offset += length;
                yield return block;
            }
        }
    }

    internal static class WavPcmFile
    {
        // Supports PCM and IEEE float WAV files. Multi-channel files above two
        // channels are mixed down to mono so the output device receives a
        // supported channel count.
        public static AudioPcmData Load(string path, CancellationToken token)
        {
            using (FileStream stream = File.OpenRead(path))
            using (BinaryReader reader = new BinaryReader(stream))
            {
                if (stream.Length < 12) throw new InvalidDataException("The file is not a WAV audio file.");
                string riff = new string(reader.ReadChars(4));
                reader.ReadUInt32();
                string wave = new string(reader.ReadChars(4));
                if (riff != "RIFF" || wave != "WAVE") throw new InvalidDataException("The file is not a RIFF WAVE audio file.");
                int formatTag = 0, channels = 0, sampleRate = 0, bitsPerSample = 0;
                long dataOffset = -1, dataLength = 0;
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
                        reader.ReadUInt16();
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
                    else stream.Seek(size, SeekOrigin.Current);
                    if ((size & 1) != 0 && stream.Position < stream.Length) stream.Seek(1, SeekOrigin.Current);
                    if (stream.Position < chunkStart) break;
                }
                if (formatTag == 0 || channels <= 0 || sampleRate <= 0 || dataOffset < 0 || dataLength <= 0)
                    throw new InvalidDataException("The WAV file has no readable audio data.");
                if (formatTag != 1 && formatTag != 3) throw new InvalidDataException("Only PCM and IEEE float WAV files are supported.");
                int bytesPerSample = bitsPerSample / 8;
                if (bytesPerSample <= 0 || (formatTag == 3 && bytesPerSample != 4 && bytesPerSample != 8))
                    throw new InvalidDataException("Unsupported WAV sample format.");
                int frameBytes = bytesPerSample * channels;
                long maxBytes = Math.Min(dataLength, stream.Length - dataOffset);
                long frameCount = maxBytes / frameBytes;
                if (frameCount <= 0) throw new InvalidDataException("The WAV file contains no samples.");
                if (frameCount > (long)sampleRate * 60L * 30L) throw new IOException("The audio file is longer than the 30-minute playback limit.");
                int outChannels = channels == 2 ? 2 : 1;
                byte[] pcm = new byte[frameCount * outChannels * 2];
                stream.Seek(dataOffset, SeekOrigin.Begin);
                int position = 0;
                for (long frame = 0; frame < frameCount; frame++)
                {
                    if ((frame & 4095) == 0) token.ThrowIfCancellationRequested();
                    double mono = 0.0;
                    double left = 0.0, right = 0.0;
                    for (int channel = 0; channel < channels; channel++)
                    {
                        double value;
                        if (formatTag == 3 && bytesPerSample == 4) value = reader.ReadSingle();
                        else if (formatTag == 3 && bytesPerSample == 8) value = reader.ReadDouble();
                        else if (bytesPerSample == 1) value = (reader.ReadByte() - 128) / 128.0;
                        else if (bytesPerSample == 2) value = reader.ReadInt16() / 32768.0;
                        else if (bytesPerSample == 3)
                        {
                            int b0 = reader.ReadByte(), b1 = reader.ReadByte(), b2 = reader.ReadByte();
                            int sample = b0 | (b1 << 8) | ((sbyte)b2 << 16);
                            value = sample / 8388608.0;
                        }
                        else if (bytesPerSample == 4) value = reader.ReadInt32() / 2147483648.0;
                        else throw new InvalidDataException("Unsupported WAV sample width.");
                        mono += value;
                        if (channel == 0) left = value;
                        else if (channel == 1) right = value;
                    }
                    if (outChannels == 2)
                    {
                        Write16(pcm, position, left); position += 2;
                        Write16(pcm, position, right); position += 2;
                    }
                    else
                    {
                        Write16(pcm, position, mono / channels); position += 2;
                    }
                }
                AudioPcmData data = new AudioPcmData();
                data.SampleRate = sampleRate;
                data.Channels = outChannels;
                data.Pcm16 = pcm;
                data.DurationSeconds = (double)frameCount / sampleRate;
                return data;
            }
        }

        private static void Write16(byte[] buffer, int offset, double value)
        {
            if (value > 1.0) value = 1.0;
            if (value < -1.0) value = -1.0;
            short sample = (short)Math.Round(value * 32767.0);
            buffer[offset] = (byte)(sample & 0xFF);
            buffer[offset + 1] = (byte)((sample >> 8) & 0xFF);
        }
    }
}
