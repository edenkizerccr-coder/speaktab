using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    public static class MidiScoreLoader
    {
        private sealed class Message
        {
            public long Tick;
            public int Status, A, B;
        }

        private sealed class Note
        {
            public long Start, End;
            public int Pitch, Channel, Program, Velocity;
        }

        private const int MaximumEvents = 500000;

        public static bool TryImport(string path, out BeatChart chart, out string error)
        {
            return TryImport(path, 0, out chart, out error);
        }

        internal static bool TryImport(string path, int partIndex, out BeatChart chart, out string error)
        {
            chart = null;
            error = null;
            try
            {
                using (var stream = File.OpenRead(path))
                    chart = ReadParts(stream, Path.GetFileNameWithoutExtension(path), partIndex, CancellationToken.None)[0];
                return true;
            }
            catch (Exception ex)
            {
                if (!(ex is IOException || ex is InvalidDataException ||
                    ex is UnauthorizedAccessException || ex is OverflowException)) throw;
                error = String.Format(Loc.T("Could not read the MIDI file. {0}"), ex.Message);
                return false;
            }
        }

        internal static BeatChart[] LoadParts(string path, CancellationToken token)
        {
            using (var stream = File.OpenRead(path))
                return ReadParts(stream, Path.GetFileNameWithoutExtension(path), null, token);
        }

        public static BeatChart Read(Stream stream, string title)
        {
            return ReadParts(stream, title, 0, CancellationToken.None)[0];
        }

        private static BeatChart[] ReadParts(Stream stream, string title, int? selectedPart, CancellationToken token)
        {
            if (stream.Length > 25 * 1024 * 1024)
                throw new InvalidDataException(Loc.T("The MIDI file exceeds 25 MB."));
            using (var reader = new BinaryReader(stream, Encoding.UTF8, true))
            {
                if (Encoding.ASCII.GetString(reader.ReadBytes(4)) != "MThd")
                    throw new InvalidDataException(Loc.T("Expected a Standard MIDI File header."));
                long headerLength = BigEndian(reader, 4);
                if (headerLength < 6 || headerLength > stream.Length - stream.Position)
                    throw new InvalidDataException(Loc.T("The MIDI header is incomplete."));
                long afterHeader = stream.Position + headerLength;
                int format = (int)BigEndian(reader, 2);
                int tracks = (int)BigEndian(reader, 2);
                int division = (int)BigEndian(reader, 2);
                if (format > 1 || tracks == 0 || (format == 0 && tracks != 1) || division == 0 || division >= 32768)
                    throw new InvalidDataException(Loc.T("Open a format 0 or 1 MIDI file with ticks-per-quarter timing."));
                stream.Position = afterHeader;

                var messages = new List<Message>();
                var tempos = new SortedDictionary<long, int> { { 0, 500000 } };
                var meters = new SortedDictionary<long, Tuple<int, int>> { { 0, Tuple.Create(4, 4) } };
                var keys = new SortedDictionary<long, string>();
                long lastTick = 0;
                for (int track = 0; track < tracks;)
                {
                    token.ThrowIfCancellationRequested();
                    string tag = Encoding.ASCII.GetString(reader.ReadBytes(4));
                    long size = BigEndian(reader, 4);
                    if (size > stream.Length - stream.Position)
                        throw new InvalidDataException(Loc.T("A MIDI track is truncated."));
                    long end = stream.Position + size;
                    if (tag == "MTrk")
                    {
                        lastTick = Math.Max(lastTick, ReadTrack(reader, end, messages, tempos, meters, keys));
                        track++;
                    }
                    stream.Position = end;
                }
                var notes = PairNotes(messages, lastTick);
                if (notes.Count == 0) throw new InvalidDataException(Loc.T("The MIDI file contains no playable notes."));
                var channels = notes.GroupBy(note => note.Channel).OrderBy(channel => channel.Key).ToArray();
                string[] instruments = channels.Select(channel => ChannelInstrument(channel)).ToArray();
                var names = new List<string> { "All MIDI channels" };
                if (channels.Length > 1)
                    for (int channel = 0; channel < channels.Length; channel++)
                        names.Add(instruments[channel] + ", channel " + (channels[channel].Key + 1));
                if (selectedPart.HasValue && (selectedPart.Value < 0 || selectedPart.Value >= names.Count))
                    throw new InvalidDataException(Loc.T("The MIDI channel list changed. Reopen the file to choose a part."));
                double scoreEnd = (double)notes.Max(note => note.End) / division;
                var parts = selectedPart.HasValue ? new[] { selectedPart.Value } : Enumerable.Range(0, names.Count).ToArray();
                return parts.Select(part =>
                {
                    token.ThrowIfCancellationRequested();
                    var selected = part == 0 ? notes : channels[part - 1].ToList();
                    var chart = CreateChart(title, division, selected, tempos, meters, keys, scoreEnd);
                    chart.AvailablePartNames.AddRange(names);
                    chart.SelectedPartIndex = part;
                    chart.SelectedPartName = names[part];
                    chart.SourceInstrumentName = part == 0 ? "MIDI" : instruments[part - 1];
                    return chart;
                }).ToArray();
            }
        }

        private static long ReadTrack(BinaryReader reader, long end, List<Message> messages,
            SortedDictionary<long, int> tempos, SortedDictionary<long, Tuple<int, int>> meters,
            SortedDictionary<long, string> keys)
        {
            long tick = 0;
            int running = 0;
            while (reader.BaseStream.Position < end)
            {
                tick += Variable(reader, end);
                int status = Take(reader, end);
                int first = -1;
                if (status < 128)
                {
                    first = status;
                    status = running;
                    if (status == 0) throw new InvalidDataException(Loc.T("Missing MIDI running status."));
                }
                if (status == 255 || status == 240 || status == 247)
                {
                    running = 0;
                    int type = status == 255 ? Take(reader, end) : -1;
                    int size = Variable(reader, end);
                    long next = reader.BaseStream.Position + size;
                    if (next > end) throw new InvalidDataException(Loc.T("A MIDI event exceeds its track."));
                    if (type == 0x51 && size == 3)
                    {
                        int tempo = (int)BigEndian(reader, 3);
                        if (tempo > 0) tempos[tick] = tempo;
                    }
                    if (type == 0x58 && size == 4)
                    {
                        int numerator = Take(reader, end), power = Take(reader, end);
                        if (numerator > 0 && power < 8) meters[tick] = Tuple.Create(numerator, 1 << power);
                    }
                    if (type == 0x59 && size == 2)
                    {
                        int fifths = unchecked((sbyte)Take(reader, end));
                        int mode = Take(reader, end);
                        if (fifths >= -7 && fifths <= 7 && mode <= 1)
                            keys[tick] = MusicReadingHelp.MajorOrMinorKey(fifths, mode == 1);
                    }
                    reader.BaseStream.Position = next;
                    if (type == 0x2f) break;
                    continue;
                }
                if (status < 128 || status >= 240) throw new InvalidDataException(Loc.T("Unsupported MIDI message."));
                running = status;
                int command = status & 240;
                int a = first >= 0 ? first : Take(reader, end);
                int b = command == 192 || command == 208 ? 0 : Take(reader, end);
                if (a >= 128 || b >= 128) throw new InvalidDataException(Loc.T("Invalid MIDI channel data."));
                if (command == 128 || command == 144 || command == 192 ||
                    (command == 176 && (a == 64 || a == 120 || a == 123)))
                    messages.Add(new Message { Tick = tick, Status = status, A = a, B = b });
                if (messages.Count + tempos.Count + meters.Count + keys.Count > MaximumEvents)
                    throw new InvalidDataException(Loc.T("The MIDI file contains too many events."));
            }
            return tick;
        }

        private static List<Note> PairNotes(List<Message> messages, long lastTick)
        {
            var result = new List<Note>();
            var programs = new int[16];
            var pedal = new bool[16];
            var keys = new Dictionary<int, Queue<Note>>();
            var held = Enumerable.Range(0, 16).Select(_ => new List<Note>()).ToArray();
            foreach (var e in messages.OrderBy(item => item.Tick))
            {
                int channel = e.Status & 15;
                int command = e.Status & 240;
                int key = channel * 128 + e.A;
                if (command == 192) { programs[channel] = e.A; continue; }
                if (command == 176)
                {
                    if (e.A == 64 && e.B >= 64) { pedal[channel] = true; continue; }
                    pedal[channel] = false;
                    foreach (var note in held[channel]) note.End = Math.Max(note.Start + 1, e.Tick);
                    held[channel].Clear();
                    if (e.A != 64)
                        foreach (var queue in keys.Where(item => item.Key / 128 == channel).Select(item => item.Value))
                            while (queue.Count > 0)
                            {
                                var note = queue.Dequeue();
                                note.End = Math.Max(note.Start + 1, e.Tick);
                            }
                    continue;
                }
                Queue<Note> active;
                if (command == 144 && e.B > 0)
                {
                    if (!keys.TryGetValue(key, out active)) keys[key] = active = new Queue<Note>();
                    var note = new Note {
                        Start = e.Tick, Pitch = e.A, Velocity = e.B, Channel = channel, Program = programs[channel]
                    };
                    active.Enqueue(note);
                    result.Add(note);
                }
                else if (keys.TryGetValue(key, out active) && active.Count > 0)
                {
                    var note = active.Dequeue();
                    if (pedal[channel]) held[channel].Add(note);
                    else note.End = Math.Max(note.Start + 1, e.Tick);
                }
            }
            foreach (var note in result)
                if (note.End == 0) note.End = Math.Max(note.Start + 1, lastTick);
            return result;
        }

        private static string ChannelInstrument(IGrouping<int, Note> channel)
        {
            if (channel.Key == 9) return "Drum kit";
            var programs = channel.Select(note => note.Program).Distinct().ToArray();
            if (programs.Length > 1) return "Multiple instruments";
            return programs[0] == 0 ? "Piano" :
                GuitarProLoader.SourceProgramName(programs[0], "MIDI program " + (programs[0] + 1));
        }

        private static BeatChart CreateChart(string title, int division, List<Note> notes,
            SortedDictionary<long, int> tempos, SortedDictionary<long, Tuple<int, int>> meters,
            SortedDictionary<long, string> keys, double end)
        {
            var chart = new BeatChart {
                Title = title,
                IsMidiImport = true, UsesScoreChordInference = true, TuningProvenanceRecorded = true,
                ImportNotice = "Measure and beat positions are reconstructed from MIDI timing. The reading uses sounding pitches and preserves note velocities, program changes and sustain. It omits pitch bends and other continuous controls.",
                PlaybackEndQuarter = end
            };
            foreach (var tempo in tempos)
                chart.PlaybackTempos.Add(new PlaybackTempo { Quarter = (double)tempo.Key / division, Bpm = 60000000.0 / tempo.Value });

            var attacks = notes.GroupBy(note => note.Start).ToDictionary(group => group.Key, group => group.ToList());
            var positions = new SortedSet<long>(attacks.Keys) { 0 };
            var meterChanges = meters.ToArray();
            var keyChanges = keys.ToArray();
            int keyIndex = 0;
            string currentKey = String.Empty, openingKey;
            if (keys.TryGetValue(0, out openingKey)) chart.OpeningKeySignature = openingKey;

            int meterIndex = 0;
            int bar = 1;
            double barStart = 0;
            double meterLength = meterChanges[0].Value.Item1 * 4.0 * division / meterChanges[0].Value.Item2;
            foreach (long tick in positions)
            {
                while (meterIndex + 1 < meterChanges.Length && meterChanges[meterIndex + 1].Key <= tick)
                {
                    double boundary = meterChanges[++meterIndex].Key;
                    bar = checked(bar + (int)Math.Ceiling((boundary - barStart) / meterLength));
                    barStart = boundary;
                    meterLength = meterChanges[meterIndex].Value.Item1 * 4.0 * division / meterChanges[meterIndex].Value.Item2;
                }
                int advance = checked((int)((tick - barStart) / meterLength));
                bar = checked(bar + advance);
                barStart += advance * meterLength;
                int numerator = meterChanges[meterIndex].Value.Item1;
                int denominator = meterChanges[meterIndex].Value.Item2;
                double at = 1 + (tick - barStart) * denominator / (4 * division);
                while (keyIndex < keyChanges.Length && keyChanges[keyIndex].Key <= tick)
                    currentKey = keyChanges[keyIndex++].Value;
                var step = new BeatStep {
                    Bar = bar, Beat = (int)Math.Floor(at), PlaybackQuarter = (double)tick / division,
                    WrittenMeterNumerator = numerator, WrittenMeterDenominator = denominator,
                    CurrentWrittenKeySignature = currentKey
                };
                List<Note> group;
                if (attacks.TryGetValue(tick, out group))
                    foreach (var note in group)
                        step.PlaybackNotes.Add(new PlaybackNote {
                            Midi = note.Pitch, MidiProgram = note.Program, SourceVoice = (note.Channel + 1).ToString(CultureInfo.InvariantCulture),
                            IsPercussion = note.Channel == 9, Duration = (double)(note.End - note.Start) / division,
                            StartGain = note.Velocity / 100.0, EndGain = note.Velocity / 100.0
                        });
                string names = String.Join(", ", step.PlaybackNotes.Select(note =>
                    note.IsPercussion ? "Percussion " + note.Midi : ScoreComposer.PitchName(note.Midi).Replace("#", " sharp ")));
                // Stored reading text stays in the canonical English form;
                // the reading display localizes it at composition time.
                step.SpokenText = "Measure " + bar + ", beat " + at.ToString("0.###", CultureInfo.InvariantCulture) + ". " +
                    (names.Length == 0 ? "Rest." : names + ".");
                step.Detail = step.SpokenText;
                chart.Beats.Add(step);
            }
            // The MIDI stream has a common timeline and has already expanded any score repeats.
            chart.PlaybackMeasures.Add(new PlaybackMeasure {
                FirstStep = 0, AfterStep = chart.Beats.Count, StartQuarter = 0, EndQuarter = end
            });
            chart.SourceText = "Standard MIDI File. " + notes.Count + " notes on " +
                notes.Select(note => note.Channel).Distinct().Count() + " channels. " + chart.ImportNotice;
            return chart;
        }

        private static int Take(BinaryReader reader, long end)
        {
            if (reader.BaseStream.Position >= end) throw new InvalidDataException(Loc.T("A MIDI event is truncated."));
            return reader.ReadByte();
        }
        private static long BigEndian(BinaryReader reader, int size)
        {
            long value = 0;
            for (int i = 0; i < size; i++) value = (value << 8) | reader.ReadByte();
            return value;
        }
        private static int Variable(BinaryReader reader, long end)
        {
            int value = 0;
            for (int i = 0; i < 4; i++)
            {
                int b = Take(reader, end);
                value = (value << 7) | (b & 127);
                if (b < 128) return value;
            }
            throw new InvalidDataException(Loc.T("A MIDI variable-length value exceeds four bytes."));
        }
    }
}
