using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MeltySynth;

namespace AccessibleGuitarTabReader
{
    internal sealed class PlaybackPartsDialog : Form
    {
        private readonly CheckedListBox parts = new CheckedListBox();
        private readonly Button play = new Button { Text = "Play checked parts", AutoSize = true };
        private NumericUpDown exportSpeed;
        public int[] CheckedParts { get { return parts.CheckedIndices.Cast<int>().ToArray(); } }
        public int ExportSpeed { get { return exportSpeed == null ? 100 : (int)exportSpeed.Value; } }

        public PlaybackPartsDialog(string[] names, int readingPart, int[] checkedParts)
            : this(names, readingPart, checkedParts, false)
        {
        }

        public PlaybackPartsDialog(string[] names, int readingPart, int[] checkedParts, bool midi)
            : this(names, readingPart, checkedParts, false, 100, midi, false)
        {
        }

        public PlaybackPartsDialog(string[] names, int readingPart, int[] checkedParts, bool midi, bool playWhenConfirmed)
            : this(names, readingPart, checkedParts, false, 100, midi, playWhenConfirmed)
        {
        }

        public PlaybackPartsDialog(string[] names, int readingPart, int[] checkedParts, bool exportMidi, int speed)
            : this(names, readingPart, checkedParts, exportMidi, speed, false, false)
        {
        }

        private PlaybackPartsDialog(string[] names, int readingPart, int[] checkedParts, bool exportMidi, int speed, bool midi, bool playWhenConfirmed)
        {
            Text = exportMidi ? "MIDI parts" : "Playback parts";
            play.Text = exportMidi ? "Export checked parts" : playWhenConfirmed ? "Play checked parts" : "OK";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(660, 430);
            MinimumSize = new Size(520, 340);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12),
                ColumnCount = 1, RowCount = 3 };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(new Label { AutoSize = true, MaximumSize = new Size(600, 0),
                Text = exportMidi
                    ? "Up and Down choose a part. Space checks or unchecks it. Speed percent changes the MIDI tempo. Export checked parts saves one MIDI file."
                    : "Up and Down choose a part. Space checks or unchecks it. Enter confirms the checked parts. Ctrl+Shift+M plays them from the reader." }, 0, 0);
            parts.Dock = DockStyle.Fill;
            parts.CheckOnClick = true;
            parts.AccessibleName = exportMidi ? "Parts to export" : "Parts to hear";
            parts.AccessibleDescription = "Use Up and Down to choose a part. Press Space to check or uncheck it.";
            for (int i = 0; i < names.Length; i++)
            {
                string name = names[i];
                if (names.Count(n => String.Equals(n, name, StringComparison.OrdinalIgnoreCase)) > 1)
                    name = "Part " + (i + 1) + " " + name;
                parts.Items.Add(name + (i == readingPart ? " (reading part)" : ""), checkedParts.Contains(i));
            }
            parts.SelectedIndex = Math.Max(0, readingPart);
            layout.Controls.Add(parts, 0, 1);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
            if (exportMidi)
            {
                buttons.Controls.Add(new Label { Text = "Speed percent", AutoSize = true });
                exportSpeed = new NumericUpDown { AccessibleName = "Speed percent",
                    Minimum = 25, Maximum = 200, Value = Math.Max(25, Math.Min(200, speed)), Width = 65 };
                buttons.Controls.Add(exportSpeed);
            }
            if (!exportMidi || names.Length > 1)
            {
                AddButton(buttons, "All parts", () => CheckParts(i => true));
                if (readingPart >= 0) AddButton(buttons, "Other parts", () => CheckParts(i => i != readingPart));
                AddButton(buttons, "Solo highlighted part", () => CheckParts(i => i == parts.SelectedIndex));
                AddButton(buttons, "Mute highlighted part", () =>
                {
                    if (parts.SelectedIndex >= 0) parts.SetItemChecked(parts.SelectedIndex, false);
                    parts.Focus();
                });
                AddButton(buttons, "Clear all", () => CheckParts(i => false));
            }
            play.Enabled = parts.CheckedItems.Count > 0;
            parts.ItemCheck += (sender, e) =>
            {
                int count = parts.CheckedItems.Count;
                if (e.CurrentValue == CheckState.Checked) count--;
                if (e.NewValue == CheckState.Checked) count++;
                play.Enabled = count > 0;
            };
            play.DialogResult = DialogResult.OK;
            buttons.Controls.Add(play);
            var cancel = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
            buttons.Controls.Add(cancel);
            layout.Controls.Add(buttons, 0, 2);
            Controls.Add(layout);
            AcceptButton = play;
            CancelButton = cancel;
            Shown += delegate { if (exportMidi && names.Length == 1) exportSpeed.Focus(); else parts.Focus(); };
            // Plain Form (not EscapeDialog): no OnShown translation hook.
            Loc.ApplyToForm(this);
        }

        private static void AddButton(FlowLayoutPanel panel, string name, Action action)
        {
            var button = new Button { Text = name, AutoSize = true };
            button.Click += delegate { action(); };
            panel.Controls.Add(button);
        }

        private void CheckParts(Func<int, bool> include)
        {
            for (int i = 0; i < parts.Items.Count; i++) parts.SetItemChecked(i, include(i));
            parts.Focus();
        }
    }

    public static class ScorePartMix
    {
        private const double Tolerance = .00001;

        public static List<PlaybackTempo> WrittenTempos(IEnumerable<BeatChart> parts)
        {
            return WrittenTempos(parts, false);
        }

        internal static List<PlaybackTempo> WrittenTempos(IEnumerable<BeatChart> parts, bool exporting)
        {
            var result = new List<PlaybackTempo>();
            foreach (var tempo in parts.SelectMany(p => p.PlaybackTempos).Where(t => t.Bpm > 0).OrderBy(t => t.Quarter))
            {
                var last = result.LastOrDefault();
                if (last == null || Math.Abs(last.Quarter - tempo.Quarter) > Tolerance)
                    result.Add(tempo);
                else if (Math.Abs(last.Bpm - tempo.Bpm) > .01)
                    throw new InvalidOperationException("The score gives different tempos at the same position." +
                        (exporting ? " Export the reading part by itself." : " Use Ctrl+P to play the reading part."));
            }
            return result;
        }

        internal static List<PlaybackMeasure> SharedMeasures(BeatChart reading, IEnumerable<BeatChart> parts,
            bool exporting = false)
        {
            var sources = parts.ToArray();
            string next = exporting ? " Export one part at a time." : " Use Ctrl+P for the reading part.";
            int count = reading.PlaybackMeasures.Count;
            if (count == 0 || reading.TimingIsInferred || sources.Any(p => p.TimingIsInferred || p.PlaybackMeasures.Count != count))
                throw new InvalidOperationException("The parts need matching written measures to stay in sync." + next);
            var result = new List<PlaybackMeasure>();
            for (int i = 0; i < count; i++)
            {
                var reference = reading.PlaybackMeasures[i];
                var bars = sources.Select(p => p.PlaybackMeasures[i]).ToArray();
                if (bars.Any(b => Math.Abs(b.StartQuarter - reference.StartQuarter) > Tolerance ||
                                  Math.Abs(b.EndQuarter - reference.EndQuarter) > Tolerance))
                    throw new InvalidOperationException("The written parts disagree on the timing of measure " + (i + 1) + "." + next);
                var repeats = bars.Where(b => b.RepeatEnd).Select(b => b.RepeatCount).Distinct().ToArray();
                var endings = bars.Where(b => b.EndingPasses.Count > 0).Select(b => b.EndingPasses).ToArray();
                if (repeats.Length > 1 || (endings.Length > 1 && endings.Skip(1).Any(e => !e.SequenceEqual(endings[0]))))
                    throw new InvalidOperationException("The parts give different repeat instructions for measure " + (i + 1) + ".");
                result.Add(new PlaybackMeasure { StartQuarter = reference.StartQuarter, EndQuarter = reference.EndQuarter,
                    RepeatStart = bars.Any(b => b.RepeatStart), RepeatEnd = repeats.Length > 0,
                    RepeatCount = repeats.FirstOrDefault(), EndingPasses = endings.FirstOrDefault() ?? new List<int>() });
            }
            return result;
        }

        private sealed class PartPlan
        {
            public BeatChart Chart;
            public GuitarPlaybackPlan Plan;
            public List<int> ReadingIndexes;
        }

        // Add silent positions on shared measure, start and loop boundaries.
        // The normal planner then uses identical repeat visits and time origins
        // for every part, even when their first attacks occur at different times.
        private static PartPlan MakePlan(BeatChart source, IList<PlaybackMeasure> sourceMeasures, List<PlaybackMeasure> measures,
            List<PlaybackTempo> tempos, double start, double? end, double speed, int practiceBpm)
        {
            var chart = new BeatChart { SelectedPartName = source.SelectedPartName,
                SourceInstrumentName = source.SourceInstrumentName, PlaybackSound = source.PlaybackSound,
                IsMidiImport = source.IsMidiImport,
                OpenMidiNotes = source.OpenMidiNotes, PlaybackTempos = tempos, PlaybackPedals = source.PlaybackPedals,
                PlaybackEndQuarter = measures.Last().EndQuarter };
            var indexes = new List<int>();
            for (int m = 0; m < measures.Count; m++)
            {
                var original = sourceMeasures[m];
                var bar = measures[m];
                var events = Enumerable.Range(original.FirstStep, original.AfterStep - original.FirstStep)
                    .Select(i => Tuple.Create(source.Beats[i], i)).ToList();
                var anchors = new List<double> { bar.StartQuarter };
                if (start >= bar.StartQuarter && start < bar.EndQuarter) anchors.Add(start);
                if (end.HasValue && end.Value >= bar.StartQuarter && end.Value < bar.EndQuarter) anchors.Add(end.Value);
                foreach (double time in anchors.Distinct())
                    events.Add(Tuple.Create(new BeatStep { PlaybackQuarter = time }, -1));
                int first = chart.Beats.Count;
                foreach (var entry in events.OrderBy(e => e.Item1.PlaybackQuarter))
                {
                    chart.Beats.Add(entry.Item1);
                    indexes.Add(entry.Item2);
                }
                chart.PlaybackMeasures.Add(new PlaybackMeasure { FirstStep = first, AfterStep = chart.Beats.Count,
                    StartQuarter = bar.StartQuarter, EndQuarter = bar.EndQuarter, RepeatStart = bar.RepeatStart,
                    RepeatEnd = bar.RepeatEnd, RepeatCount = bar.RepeatCount, EndingPasses = bar.EndingPasses });
            }
            int firstIndex = chart.Beats.FindIndex(b => b.PlaybackQuarter >= start - Tolerance);
            int lastIndex = end.HasValue ? chart.Beats.FindIndex(b => b.PlaybackQuarter >= end.Value - Tolerance) : -1;
            if (end.HasValue && lastIndex < 0) lastIndex = chart.Beats.Count;
            return new PartPlan { Chart = chart, ReadingIndexes = indexes,
                Plan = GuitarPlayback.Plan(chart, null, chart.OpenMidiNotes, firstIndex, speed, practiceBpm, false, lastIndex, true) };
        }

        internal static GuitarPlaybackPlan PlanMidi(BeatChart reading, BeatChart combined,
            int startIndex, int endExclusive, double speed, int practiceBpm, HashSet<string> voices = null)
        {
            double start = reading.Beats[startIndex].PlaybackQuarter;
            double? end = endExclusive < 0 ? (double?)null : endExclusive < reading.Beats.Count
                ? reading.Beats[endExclusive].PlaybackQuarter : combined.PlaybackEndQuarter;
            var timeline = combined.PlaybackMeasures;
            var mix = MakePlan(combined, timeline, timeline, combined.PlaybackTempos, start, end, speed, practiceBpm).Plan;
            if (voices != null) mix.Sounds.RemoveAll(sound => !voices.Contains((sound.MidiChannel + 1).ToString()));
            if (mix.Sounds.Count == 0)
                throw new InvalidOperationException("There are no notes in the playback range.");
            var follow = GuitarPlayback.Plan(reading, null, reading.OpenMidiNotes,
                startIndex, speed, practiceBpm, false, endExclusive, true);
            mix.Positions = follow.Positions;
            mix.Notice = "Playing all MIDI parts.";
            return mix;
        }

        public static byte[] Render(BeatChart reading, BeatChart[] original, int[] checkedParts,
            int startIndex, int endExclusive, double speed, int practiceBpm, bool countIn,
            CancellationToken token, out GuitarPlaybackPlan cursorPlan, bool originalAcousticGuitar = false)
        {
            return Render(reading, original, checkedParts, startIndex, endExclusive, speed, practiceBpm,
                countIn, token, out cursorPlan, originalAcousticGuitar, null);
        }

        public static byte[] Render(BeatChart reading, BeatChart[] original, int[] checkedParts,
            int startIndex, int endExclusive, double speed, int practiceBpm, bool countIn,
            CancellationToken token, out GuitarPlaybackPlan cursorPlan, bool originalAcousticGuitar, SoundFont bank)
        {
            return Render(reading, original, checkedParts, startIndex, endExclusive, speed, practiceBpm,
                countIn, token, out cursorPlan, originalAcousticGuitar, bank, false);
        }

        public static byte[] Render(BeatChart reading, BeatChart[] original, int[] checkedParts,
            int startIndex, int endExclusive, double speed, int practiceBpm, bool countIn,
            CancellationToken token, out GuitarPlaybackPlan cursorPlan, bool originalAcousticGuitar,
            SoundFont bank, bool automaticNylon)
        {
            var audible = Prepare(reading, original, checkedParts, startIndex, endExclusive, speed, practiceBpm,
                countIn, token, out cursorPlan);
            if (reading.IsMidiImport)
                return ReaderForm.RenderReaderPlayback(cursorPlan, audible[0].Chart, bank, false, token, stereo: false);
            return RenderMix(cursorPlan, audible, token, originalAcousticGuitar, bank, automaticNylon);
        }

        internal static IEnumerable<byte[]> Stream(BeatChart reading, BeatChart[] original, int[] checkedParts,
            int startIndex, int endExclusive, double speed, int practiceBpm, bool countIn,
            CancellationToken token, out GuitarPlaybackPlan cursorPlan, bool originalAcousticGuitar,
            SoundFont bank, bool automaticNylon = false)
        {
            var audible = Prepare(reading, original, checkedParts, startIndex, endExclusive, speed, practiceBpm,
                countIn, token, out cursorPlan);
            if (reading.IsMidiImport)
                return MultiInstrumentPlayback.PcmBlocks(cursorPlan, audible[0].Chart, token, bank, false, true);
            return MixBlocks(cursorPlan, audible, token, originalAcousticGuitar, bank, automaticNylon);
        }

        private static PartPlan[] Prepare(BeatChart reading, BeatChart[] original, int[] checkedParts,
            int startIndex, int endExclusive, double speed, int practiceBpm, bool countIn,
            CancellationToken token, out GuitarPlaybackPlan cursorPlan)
        {
            token.ThrowIfCancellationRequested();
            string notice = "Playing " + String.Join(", ", checkedParts.Select(i => original[i].SelectedPartName)) + ".";
            double start = reading.Beats[startIndex].PlaybackQuarter;
            var tempos = WrittenTempos(original);
            if (!tempos.Any(t => t.Quarter <= start)) notice += " The mix starts at the practice tempo of " + practiceBpm + " BPM.";
            if (reading.IsMidiImport)
            {
                var combined = original[0];
                var voices = new HashSet<string>(checkedParts.Select(i => original[i].Beats
                    .SelectMany(beat => beat.PlaybackNotes).First().SourceVoice));
                cursorPlan = PlanMidi(reading, combined, startIndex, endExclusive, speed, practiceBpm, voices);
                cursorPlan.Notice = notice;
                if (countIn) ReaderForm.AddCountIn(cursorPlan, practiceBpm, (int)Math.Round(speed * 100));
                return new[] { new PartPlan { Chart = combined, Plan = cursorPlan } };
            }
            var all = original.ToArray();
            var sourceReading = original[reading.SelectedPartIndex];
            var reference = reading;
            if (reading.PlaybackMeasures.Count == 0)
            {
                // Older saved MuseScore readings already retain positions but
                // did not retain the measure boundaries needed for a mix.
                if (!reading.Beats.Select(b => b.PlaybackQuarter).SequenceEqual(sourceReading.Beats.Select(b => b.PlaybackQuarter)))
                    throw new InvalidOperationException("Reopen the original score to use playback parts with this saved reading.");
                reference = sourceReading;
            }
            all[reading.SelectedPartIndex] = reference;
            var measures = SharedMeasures(reference, all);
            double? end = endExclusive < 0 ? (double?)null : endExclusive < reading.Beats.Count
                ? reading.Beats[endExclusive].PlaybackQuarter : measures.Last().EndQuarter;
            // A loop endpoint can fall between two notes at the same time.
            if (end.HasValue && end.Value <= start + Tolerance)
                end = reading.Beats.Skip(startIndex + 1).Select(b => b.PlaybackQuarter)
                    .Where(q => q > start + Tolerance).DefaultIfEmpty(measures.Last().EndQuarter).First();
            var parts = new Dictionary<int, PartPlan>();
            foreach (int index in checkedParts.Concat(new[] { reading.SelectedPartIndex }).Distinct())
            {
                token.ThrowIfCancellationRequested();
                var chart = index == reading.SelectedPartIndex ? reading : all[index];
                parts[index] = MakePlan(chart, all[index].PlaybackMeasures, measures, tempos, start, end, speed, practiceBpm);
            }
            var audible = checkedParts.Select(i => parts[i]).Where(p => p.Plan.Sounds.Count > 0).ToArray();
            if (audible.Length == 0) throw new InvalidOperationException("The checked parts contain rests in this range. Choose another starting position or check a part with notes.");
            if (countIn)
            {
                foreach (var item in parts.Values)
                {
                    ReaderForm.AddCountIn(item.Plan, practiceBpm, (int)Math.Round(speed * 100));
                    if (item != audible[0]) item.Plan.Sounds.RemoveAll(s => s.IsCountIn);
                }
            }
            var read = parts[reading.SelectedPartIndex];
            cursorPlan = new GuitarPlaybackPlan {
                Duration = Math.Max(read.Plan.Duration, audible.Max(p => p.Plan.Duration)),
                Notice = notice,
                Positions = read.Plan.Positions.Where(p => read.ReadingIndexes[p.Index] >= 0)
                    .Select(p => new PlaybackCursor { Index = read.ReadingIndexes[p.Index], Seconds = p.Seconds }).ToList()
            };
            return audible;
        }

        private static IEnumerable<byte[]> MixBlocks(GuitarPlaybackPlan cursorPlan, PartPlan[] audible,
            CancellationToken token, bool originalAcousticGuitar, SoundFont bank, bool automaticNylon)
        {
            var sources = audible.Select(item => {
                if (MultiInstrumentPlayback.UseRecordedNylonSamples(item.Chart, automaticNylon))
                    return ReaderForm.WavePcmBlocks(NylonGuitarPlayback.Render(item.Plan, token), 1).GetEnumerator();
                if (MultiInstrumentPlayback.UseOriginalGuitarSamples(item.Chart, originalAcousticGuitar, bank != null))
                    return ReaderForm.WavePcmBlocks(GuitarPlayback.Render(item.Plan, token), 1).GetEnumerator();
                return MultiInstrumentPlayback.PcmBlocks(item.Plan, item.Chart, token, bank, false, true).GetEnumerator();
            }).ToArray();
            try
            {
                int frames = checked((int)Math.Ceiling(cursorPlan.Duration * GuitarPlayback.SampleRate));
                int blockFrames = GuitarPlayback.SampleRate / 10;
                var mixed = new int[blockFrames];
                for (int offset = 0; offset < frames; offset += blockFrames)
                {
                    token.ThrowIfCancellationRequested();
                    int count = Math.Min(blockFrames, frames - offset);
                    Array.Clear(mixed, 0, count);
                    foreach (var source in sources)
                    {
                        if (!source.MoveNext()) continue;
                        byte[] data = source.Current;
                        for (int i = 0; i < Math.Min(count, data.Length / 2); i++)
                            mixed[i] += (short)(data[2 * i] | data[2 * i + 1] << 8);
                    }
                    var pcm = new byte[count * 2];
                    double gain = 1.0 / Math.Sqrt(sources.Length);
                    for (int i = 0; i < count; i++)
                    {
                        int sample = (int)Math.Max(-32767, Math.Min(32767, mixed[i] * gain));
                        pcm[2 * i] = (byte)sample;
                        pcm[2 * i + 1] = (byte)(sample >> 8);
                    }
                    yield return pcm;
                }
            }
            finally
            {
                foreach (var source in sources) source.Dispose();
            }
        }

        private static byte[] RenderMix(GuitarPlaybackPlan cursorPlan, PartPlan[] audible,
            CancellationToken token, bool originalAcousticGuitar, SoundFont bank, bool automaticNylon)
        {
            int frames = checked((int)Math.Ceiling(cursorPlan.Duration * GuitarPlayback.SampleRate));
            int[] mixed = new int[frames];
            foreach (var item in audible)
            {
                token.ThrowIfCancellationRequested();
                byte[] wave = ReaderForm.RenderReaderPlayback(item.Plan, item.Chart, bank, false, token,
                    stereo: false, originalGuitar: originalAcousticGuitar, automaticNylon: automaticNylon);
                if (wave.Length < 44 || BitConverter.ToInt16(wave, 22) != 1 ||
                    BitConverter.ToInt16(wave, 34) != 16 || BitConverter.ToInt32(wave, 24) != GuitarPlayback.SampleRate)
                    throw new InvalidDataException("One part returned an incompatible practice sound.");
                int available = Math.Min(frames, (wave.Length - 44) / 2);
                for (int i = 0, offset = 44; i < available; i++, offset += 2)
                {
                    if ((i & 65535) == 0) token.ThrowIfCancellationRequested();
                    mixed[i] += (short)(wave[offset] | wave[offset + 1] << 8);
                }
            }
            int peak = 1;
            for (int i = 0; i < mixed.Length; i++)
            {
                if ((i & 65535) == 0) token.ThrowIfCancellationRequested();
                peak = Math.Max(peak, Math.Abs(mixed[i]));
            }
            double gain = Math.Min(1, 30000.0 / peak);
            using (var stream = new MemoryStream(44 + frames * 2))
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + frames * 2);
                writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(GuitarPlayback.SampleRate);
                writer.Write(GuitarPlayback.SampleRate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(Encoding.ASCII.GetBytes("data"));
                writer.Write(frames * 2);
                for (int i = 0; i < mixed.Length; i++)
                {
                    if ((i & 65535) == 0) token.ThrowIfCancellationRequested();
                    writer.Write((short)(mixed[i] * gain));
                }
                return stream.ToArray();
            }
        }
    }

    public sealed partial class ReaderForm
    {
        private readonly Dictionary<string, int[]> checkedPlaybackParts = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
        private string loadedMixPath;
        private long loadedMixLength;
        private DateTime loadedMixWriteTime;
        private BeatChart[] loadedMixParts;
        private bool playingPartMix;

        private string PlaybackPartsSource()
        {
            if (beatChart == null || beatChart.AvailablePartNames.Count < 2) return null;
            foreach (string path in new[] { currentPath, savedOriginalScorePath })
                if (IsPlayableScorePath(path) && File.Exists(path))
                    return Path.GetFullPath(path);
            return null;
        }

        private int FirstPlaybackPartIndex { get { return beatChart.IsMidiImport ? 1 : 0; } }

        private int[] AllPlaybackPartIndexes()
        {
            return Enumerable.Range(FirstPlaybackPartIndex, beatChart.AvailablePartNames.Count - FirstPlaybackPartIndex).ToArray();
        }

        private int[] InitialPlaybackParts(string path)
        {
            int[] saved;
            if (checkedPlaybackParts.TryGetValue(path, out saved)) return saved;
            return !beatChart.IsMidiImport && beatChart.SelectedPartIndex >= FirstPlaybackPartIndex
                ? new[] { beatChart.SelectedPartIndex } : AllPlaybackPartIndexes();
        }

        private void PlayPartsTogether()
        {
            string path = PlaybackPartsSource();
            if (path == null || loadingFile) return;

            if (!checkedPlaybackParts.ContainsKey(path))
                checkedPlaybackParts[path] = AllPlaybackPartIndexes();
            PlayCheckedParts(false);
        }

        private void ChoosePlaybackParts()
        {
            ChoosePlaybackPartsCore(false);
        }

        private void ChoosePlaybackPartsCore(bool playWhenConfirmed)
        {
            string path = PlaybackPartsSource();
            if (path == null || loadingFile)
            {
                statusBox.Text = Loc.T("Open an original MusicXML, MuseScore or Guitar Pro score with several parts to choose a mix.");
                statusBox.Focus();
                return;
            }
            int offset = FirstPlaybackPartIndex;
            int[] selected = InitialPlaybackParts(path).Select(index => index - offset).ToArray();
            using (var dialog = new PlaybackPartsDialog(beatChart.AvailablePartNames.Skip(offset).ToArray(),
                beatChart.SelectedPartIndex - offset, selected, beatChart.IsMidiImport, playWhenConfirmed))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                checkedPlaybackParts[path] = dialog.CheckedParts.Select(index => index + offset).ToArray();
            }
            if (playWhenConfirmed) PlayCheckedParts(true);
            else
            {
                statusBox.Text = "Playback parts saved. Ctrl+Shift+M plays them from the selected position.";
                FocusScore();
            }
        }

        private static BeatChart[] LoadPlaybackParts(string path, int count, CancellationToken token)
        {
            if (IsMidiPath(path)) return MidiScoreLoader.LoadParts(path, token);
            var parts = new BeatChart[count];
            for (int i = 0; i < count; i++)
            {
                token.ThrowIfCancellationRequested();
                string error;
                bool loaded = IsGuitarProPath(path) ? GuitarProImportWorker.TryImport(path, i + 1, out parts[i], out error)
                    : IsMuseScorePath(path) ? MuseScoreLoader.TryImport(path, i, out parts[i], out error)
                    : MusicXmlLoader.TryImport(path, i, out parts[i], out error);
                if (!loaded) throw new InvalidOperationException("Could not load musical part " + (i + 1) + ". " + error);
            }
            return parts;
        }

        private async void PlayCheckedParts(bool continuing)
        {
            string path = PlaybackPartsSource();
            int[] checkedParts;
            if (path == null || loadingFile || !checkedPlaybackParts.TryGetValue(path, out checkedParts))
            {
                if (!continuing) ChoosePlaybackPartsCore(true);
                return;
            }
            StopPracticeDrums();
            StopPlaybackCore(false);
            playingPartMix = true;
            var pending = new CancellationTokenSource();
            playbackPending = pending;
            BeatChart reading = beatChart;
            int selected = loopEnabled ? loopStart : TimeStart(Math.Max(0, SelectedGlobalIndex()));
            int end = loopEnabled ? loopEnd + 1 : -1;
            double speed = playbackSpeed / 100.0;
            int bpm = practiceBpm;
            bool countIn = countInEnabled;
            try
            {
                statusBox.Text = Loc.T("Preparing the checked parts. Escape cancels.");
                var info = new FileInfo(path);
                long length = info.Length;
                DateTime writeTime = info.LastWriteTimeUtc;
                var parts = loadedMixParts;
                if (!String.Equals(loadedMixPath, path, StringComparison.OrdinalIgnoreCase) ||
                    length != loadedMixLength || writeTime != loadedMixWriteTime)
                {
                    parts = await Task.Run(() => LoadPlaybackParts(path, reading.AvailablePartNames.Count, pending.Token), pending.Token);
                    if (!MixStillCurrent(pending, reading)) return;
                    info.Refresh();
                    if (info.Length != length || info.LastWriteTimeUtc != writeTime ||
                        parts.Length != reading.AvailablePartNames.Count ||
                        !parts[0].AvailablePartNames.SequenceEqual(reading.AvailablePartNames))
                        throw new InvalidOperationException("The source score changed. Reopen it before mixing parts.");
                    loadedMixParts = parts;
                    loadedMixPath = path;
                    loadedMixLength = length;
                    loadedMixWriteTime = writeTime;
                }
                bool originalGuitar = originalAcousticGuitar;
                bool automaticNylon = readerSoundFontPreference.Length == 0 ||
                    readerSoundFontPreference == BuiltInSoundFontPreference;
                var bank = await SelectedSoundFont();
                if (!MixStillCurrent(pending, reading)) return;
                await Task.Run(() =>
                {
                    GuitarPlaybackPlan plan;
                    var blocks = ScorePartMix.Stream(reading, parts, checkedParts, selected, end, speed, bpm,
                        countIn, pending.Token, out plan, originalGuitar, bank, automaticNylon);
                    StreamReaderPlayback(plan, pending, "", 1, blocks);
                }, pending.Token);
            }
            catch (OperationCanceledException) { }
            catch (Exception error)
            {
                if (MixStillCurrent(pending, reading)) {
                    StopPlaybackCore(false,false);
                    ShowPlaybackError(Loc.T("Could not play the checked parts. ") + error.Message);
                }
            }
            finally
            {
                if (ReferenceEquals(playbackPending, pending))
                {
                    playbackPending = null;
                    if (playbackPlan == null) playingPartMix = false;
                }
                pending.Dispose();
            }
        }

        private bool MixStillCurrent(CancellationTokenSource pending, BeatChart reading)
        {
            return !IsDisposed && !loadingFile && !pending.IsCancellationRequested &&
                ReferenceEquals(playbackPending, pending) && ReferenceEquals(beatChart, reading);
        }
    }
}
