using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AlphaTab.Core.EcmaScript;
using AlphaTab.Io;
using AlphaTab.Midi;

namespace AccessibleGuitarTabReader
{
    internal static class NativeMidiExport
    {
        internal const string Command = "Export MIDI...";
        private const int Quarter = ScoreComposer.Quarter;
        private const int MaxTick = 0x0fffffff;

        private sealed class Note
        {
            internal int Start, End, Pitch, Velocity, Program;
            internal bool Percussion;
        }

        private sealed class Part
        {
            internal string Name;
            internal readonly List<Note> Notes = new List<Note>();
        }

        private sealed class Region
        {
            internal int First, After;
            internal double Start, End;
            internal bool JumpAfter;
        }

        private sealed class TrackNameEvent : MidiEvent
        {
            private readonly Uint8Array name;

            internal TrackNameEvent(int track, string label)
                : base(track, 0, (MidiEventType)0xff)
            {
                name = new Uint8Array(Encoding.UTF8.GetBytes(label ?? ""));
            }

            public override void WriteTo(IWriteable destination)
            {
                destination.WriteByte(0xff);
                destination.WriteByte(0x03);
                MidiFile.WriteVariableInt(destination, name.Length);
                destination.Write(name, 0, name.Length);
            }
        }

        internal static bool HasWrittenTiming(BeatChart chart)
        {
            return chart != null && !chart.TimingIsInferred && chart.Beats.Count != 0 &&
                chart.Beats.All(step => step.PlaybackQuarter >= 0);
        }

        internal static byte[] Reading(string title, BeatChart chart, TabDocument tab, int[] tuning,
            int practiceTempo, bool strum, IEnumerable<PlaybackTempo> writtenTempos, int speedPercent,
            int capoOverride = -1)
        {
            if (HasWrittenTiming(chart))
                return Score(title, new[] { chart }, writtenTempos ?? chart.PlaybackTempos, practiceTempo, speedPercent);

            var playback = GuitarPlayback.Plan(chart, tab, tuning, 0, 1, practiceTempo, strum, -1, false, 0, capoOverride);
            var part = new Part { Name = String.IsNullOrWhiteSpace(title) ? "Reading" : title };
            foreach (var sound in playback.Sounds)
            {
                int start = Ticks(sound.Start * practiceTempo / 60.0);
                part.Notes.Add(MakeNote(start, Ticks((sound.Start + sound.Duration) * practiceTempo / 60.0),
                    sound.Midi, sound.Gain, sound.IsPercussion, sound.MidiProgram,
                    sound.InstrumentName ?? "Acoustic guitar"));
            }
            return Encode(title, new[] { part }, new List<MidiEvent> { Tempo(0, practiceTempo * speedPercent / 100.0) },
                Ticks(playback.Duration * practiceTempo / 60.0));
        }

        internal static byte[] Composition(ComposerDocument score)
        {
            var parts = MusicXmlLoader.ReadCompositionForMidi(score);
            if (parts.Length == 0) throw new InvalidOperationException("Apply notes to the composition before exporting MIDI.");
            return Score(score.Settings.Title, parts, parts[0].PlaybackTempos, score.Settings.Tempo, 100);
        }

        internal static byte[] SelectedParts(string title, BeatChart[] parts, int[] selected,
            IEnumerable<PlaybackTempo> writtenTempos, int practiceTempo, int speedPercent)
        {
            if (selected.Length == 0 || selected.Any(index => index < 0 || index >= parts.Length))
                throw new InvalidOperationException("Choose at least one available MIDI part.");
            var tracks = selected.Select(index => parts[index]).ToArray();
            var measures = tracks.Length == 1 ? null : ScorePartMix.SharedMeasures(tracks[0], parts, true);
            return Score(title, tracks, writtenTempos, practiceTempo, speedPercent, measures);
        }

        private static byte[] Score(string title, BeatChart[] charts, IEnumerable<PlaybackTempo> writtenTempos,
            int fallbackTempo, int speedPercent, IList<PlaybackMeasure> measures = null)
        {
            var tempos = writtenTempos.Where(t => t.Quarter >= 0 && t.Bpm > 0 && !Double.IsInfinity(t.Bpm))
                .OrderBy(t => t.Quarter).ToArray();
            var conductor = new List<MidiEvent>();
            double referenceEnd = -1;
            var parts = new List<Part>();
            for (int i = 0; i < charts.Length; i++)
            {
                double end;
                parts.Add(Collect(charts[i], tempos, fallbackTempo, speedPercent / 100.0,
                    i == 0 ? conductor : null, measures, out end));
                if (i > 0 && Math.Abs(referenceEnd - end) > 1.0 / Quarter)
                    throw new InvalidOperationException("The composition parts give different score lengths.");
                referenceEnd = end;
            }
            return Encode(title, parts, conductor, Ticks(referenceEnd));
        }

        private static Part Collect(BeatChart chart, PlaybackTempo[] tempos, int fallbackTempo, double speed,
            List<MidiEvent> conductor, IList<PlaybackMeasure> sharedMeasures, out double end)
        {
            var part = new Part { Name = String.IsNullOrWhiteSpace(chart.SelectedPartName)
                ? chart.SourceInstrumentName : chart.SelectedPartName };
            // Written pitches already sound at the chart's baked capo; a
            // playback capo override shifts string notes by the difference.
            int capoShift = chart.CapoOverride >= 0
                ? Math.Max(0, Math.Min(12, chart.CapoOverride)) - Math.Max(0, Math.Min(12, chart.Capo)) : 0;
            if (chart.HasUnmappedPercussion)
                throw new InvalidOperationException(part.Name + " contains percussion without assigned MIDI sounds. Choose other parts or use a score with mapped percussion.");
            var held = new Dictionary<Tuple<string, string, int, int>, Note>();
            double elapsed = 0;
            int beats = 0, unit = 0;
            double lastTempo = 0;
            foreach (var region in Regions(chart, sharedMeasures))
            {
                if (conductor != null)
                {
                    double initial = tempos.Where(t => t.Quarter <= region.Start).Select(t => t.Bpm)
                        .DefaultIfEmpty(fallbackTempo).Last();
                    AddTempo(conductor, ref lastTempo, elapsed, initial * speed);
                    foreach (var tempo in tempos.Where(t => t.Quarter > region.Start && t.Quarter < region.End))
                        AddTempo(conductor, ref lastTempo, elapsed + tempo.Quarter - region.Start, tempo.Bpm * speed);
                }
                for (int i = region.First; i < region.After; i++)
                {
                    var step = chart.Beats[i];
                    double position = elapsed + Math.Max(0, step.PlaybackQuarter - region.Start);
                    int at = Ticks(position);
                    int numerator = step.WrittenMeterNumerator, denominator = step.WrittenMeterDenominator;
                    if (conductor != null && (beats != numerator || unit != denominator) &&
                        numerator > 0 && numerator <= 255 && denominator > 0 &&
                        (denominator & (denominator - 1)) == 0)
                    {
                        conductor.Add(new TimeSignatureEvent(0, at, numerator, Math.Log(denominator, 2), 24, 8));
                        beats = numerator;
                        unit = denominator;
                    }
                    foreach (var note in step.PlaybackNotes)
                    {
                        int release = Ticks(position + Math.Max(0, note.Duration));
                        var identity = Tuple.Create(note.SourceStaff, note.SourceVoice, note.StringIndex, note.Midi);
                        Note previous;
                        if (note.Tie && held.TryGetValue(identity, out previous) && previous.End >= at - 1)
                        {
                            previous.End = Math.Max(previous.End, release);
                            continue;
                        }
                        string instrument = String.IsNullOrWhiteSpace(note.SourceInstrumentName)
                            ? chart.SourceInstrumentName : note.SourceInstrumentName;
                        int pitch = capoShift != 0 && note.StringIndex >= 0 && !note.IsPercussion
                            ? Math.Max(0, Math.Min(127, note.Midi + capoShift)) : note.Midi;
                        var sounding = MakeNote(at, release, pitch, note.StartGain,
                            note.IsPercussion, note.MidiProgram, instrument);
                        part.Notes.Add(sounding);
                        held[identity] = sounding;
                    }
                }
                elapsed += region.End - region.Start;
                if (region.JumpAfter)
                {
                    int boundary = Ticks(elapsed);
                    foreach (var note in held.Values)
                        note.End = Math.Max(note.Start + 1, Math.Min(note.End, boundary));
                    held.Clear();
                }
            }
            end = elapsed;
            return part;
        }

        private static IEnumerable<Region> Regions(BeatChart chart, IList<PlaybackMeasure> sharedMeasures)
        {
            var measures = chart.PlaybackMeasures;
            var order = GuitarPlayback.WrittenMeasureOrder(sharedMeasures ?? measures);
            if (order == null)
            {
                double end = chart.Beats.Max(b => b.PlaybackQuarter + b.PlaybackNotes
                    .Select(n => n.Duration).DefaultIfEmpty(0).Max());
                yield return new Region { First = 0, After = chart.Beats.Count,
                    Start = 0, End = Math.Max(chart.PlaybackEndQuarter, end) };
                yield break;
            }
            for (int visit = 0; visit < order.Count; visit++)
            {
                var measure = measures[order[visit]];
                yield return new Region { First = measure.FirstStep, After = measure.AfterStep,
                    Start = measure.StartQuarter, End = measure.EndQuarter,
                    JumpAfter = visit + 1 < order.Count && order[visit + 1] != order[visit] + 1 };
            }
        }

        private static Note MakeNote(int start, int end, int pitch, double gain,
            bool percussion, int program, string instrument)
        {
            if (pitch < 0 || pitch > 127)
                throw new InvalidOperationException("A note is outside the MIDI pitch range.");
            return new Note { Start = start, End = Math.Max(start + 1, end), Pitch = pitch,
                Velocity = Math.Max(1, Math.Min(127, (int)Math.Round(80 * gain))),
                Percussion = percussion, Program = percussion ? 0 : MultiInstrumentPlayback.MidiProgramFor(instrument, program) };
        }

        private static int Ticks(double quarter)
        {
            double ticks = Math.Round(quarter * Quarter);
            if (Double.IsNaN(ticks) || ticks < 0 || ticks >= MaxTick)
                throw new InvalidOperationException("The MIDI timing is invalid or exceeds the export limit.");
            return (int)ticks;
        }

        private static TempoChangeEvent Tempo(int at, double bpm)
        {
            return new TempoChangeEvent(at, Math.Max(1, Math.Min(0xffffff, Math.Round(60000000 / bpm))));
        }

        private static void AddTempo(List<MidiEvent> conductor, ref double last, double quarter, double bpm)
        {
            if (Math.Abs(last - bpm) < .0001) return;
            conductor.Add(Tempo(Ticks(quarter), bpm));
            last = bpm;
        }

        private static byte[] Encode(string title, IEnumerable<Part> parts, List<MidiEvent> conductor, int end)
        {
            var file = new MidiFile { Format = MidiFileFormat.MultiTrack, Division = Quarter };
            var tracks = parts.SelectMany(p => p.Notes.GroupBy(n => new { n.Percussion, n.Program })
                .DefaultIfEmpty().Select(g => new { Part = p, Notes = g })).ToArray();
            if (tracks.All(t => t.Notes == null))
                throw new InvalidOperationException("This reading or composition contains no playable notes to export.");
            if (tracks.Count(t => t.Notes != null && !t.Notes.Key.Percussion) > 15)
                throw new InvalidOperationException("MIDI export can fit up to 15 independent pitched tracks plus percussion.");
            int finish = Math.Max(end, tracks.Where(t => t.Notes != null).Max(t => t.Notes.Max(n => n.End)));
            conductor.Insert(0, new TrackNameEvent(0, title));
            WriteTrack(file, 0, conductor, finish);
            int track = 0, nextChannel = 0;
            foreach (var part in tracks)
            {
                track++;
                var events = new List<MidiEvent> { new TrackNameEvent(track, part.Part.Name) };
                if (part.Notes == null)
                {
                    WriteTrack(file, track, events, finish);
                    continue;
                }
                int channel = part.Notes.Key.Percussion ? 9 : nextChannel++;
                if (!part.Notes.Key.Percussion && channel >= 9) channel++;
                if (channel != 9) events.Add(new ProgramChangeEvent(track, 0, channel, part.Notes.Key.Program));
                foreach (var pitch in part.Notes.GroupBy(n => n.Pitch))
                {
                    var attacks = pitch.GroupBy(n => n.Start).OrderBy(g => g.Key).ToArray();
                    for (int i = 0; i < attacks.Length; i++)
                    {
                        var sameTime = attacks[i];
                        int release = sameTime.Max(n => n.End);
                        // One MIDI channel has one sounding instance of a key.
                        // Release overlapping unisons before the next written attack.
                        if (i + 1 < attacks.Length) release = Math.Min(release, attacks[i + 1].Key);
                        events.Add(new NoteOnEvent(track, sameTime.Key, channel, pitch.Key, sameTime.Max(n => n.Velocity)));
                        events.Add(new NoteOffEvent(track, release, channel, pitch.Key, 0));
                    }
                }
                WriteTrack(file, track, events, finish);
            }
            var data = file.ToBinary();
            var bytes = new byte[(int)data.Length];
            for (int i = 0; i < bytes.Length; i++) bytes[i] = (byte)data[i];
            return bytes;
        }

        private static void WriteTrack(MidiFile file, int track, List<MidiEvent> events, int finish)
        {
            foreach (var message in events.OrderBy(e => e.Tick).ThenBy(e => e is NoteOffEvent ? 0 : 1))
                file.AddEvent(message);
            file.AddEvent(new EndOfTrackEvent(track, finish));
        }

        internal static void Save(string path, byte[] data)
        {
            string extension = Path.GetExtension(path);
            if (!extension.Equals(".mid", StringComparison.OrdinalIgnoreCase) &&
                !extension.Equals(".midi", StringComparison.OrdinalIgnoreCase))
                throw new IOException("Use a .mid or .midi file name for MIDI export.");
            string temporary = path + ".writing-" + Guid.NewGuid().ToString("N");
            try
            {
                File.WriteAllBytes(temporary, data);
                if (File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
    }
}
