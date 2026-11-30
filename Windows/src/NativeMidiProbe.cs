using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class NativeMidiProbe
{
    private const int Q = ScoreComposer.Quarter;
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly Type Exporter = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.NativeMidiExport");

    private sealed class Event
    {
        internal int Track, Tick, Command, Meta;
        internal byte[] Data;
    }

    private static void Check(bool success, string message)
    {
        if (!success) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    private static byte[] Export(string method, params object[] args)
    {
        return (byte[])Exporter.GetMethod(method, BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, args);
    }

    private static int Number(BinaryReader input, int bytes)
    {
        int value = 0;
        for (int i = 0; i < bytes; i++) value = (value << 8) | input.ReadByte();
        return value;
    }

    private static int Delta(BinaryReader input)
    {
        int value = 0;
        for (int i = 0; i < 4; i++)
        {
            int b = input.ReadByte();
            value = (value << 7) | (b & 127);
            if ((b & 128) == 0) return value;
        }
        throw new InvalidDataException("Invalid MIDI delta time.");
    }

    private static List<Event> Read(byte[] bytes, int trackCount)
    {
        var result = new List<Event>();
        using (var file = new BinaryReader(new MemoryStream(bytes)))
        {
            Check(new string(file.ReadChars(4)) == "MThd" && Number(file, 4) == 6 &&
                Number(file, 2) == 1 && Number(file, 2) == trackCount && Number(file, 2) == Q,
                "Standard MIDI header, track count and timing division");
            for (int track = 0; track < trackCount; track++)
            {
                if (new string(file.ReadChars(4)) != "MTrk") throw new InvalidDataException("Missing track chunk.");
                int length = Number(file, 4);
                long end = file.BaseStream.Position + length;
                int tick = 0;
                while (file.BaseStream.Position < end)
                {
                    tick += Delta(file);
                    int command = file.ReadByte(), meta = -1;
                    int count;
                    if (command == 255) { meta = file.ReadByte(); count = Delta(file); }
                    else count = (command & 0xf0) == 0xc0 ? 1 : 2;
                    result.Add(new Event { Track = track, Tick = tick, Command = command, Meta = meta, Data = file.ReadBytes(count) });
                }
                if (file.BaseStream.Position != end || result.Last().Meta != 47)
                    throw new InvalidDataException("Track did not end at its declared length.");
            }
            if (file.BaseStream.Position != bytes.Length) throw new InvalidDataException("Unexpected data after the MIDI tracks.");
        }
        return result;
    }

    private static int[] Starts(IEnumerable<Event> events, int pitch)
    {
        return events.Where(e => (e.Command & 0xf0) == 0x90 && e.Data[0] == pitch && e.Data[1] > 0)
            .Select(e => e.Tick).ToArray();
    }

    private static BeatChart Chart(string name, int pitch, int program, bool drums = false)
    {
        var chart = new BeatChart { Title = "MIDI practice", SelectedPartName = name,
            SourceInstrumentName = name, PlaybackEndQuarter = 7 };
        for (int i = 0; i < 3; i++)
        {
            var step = new BeatStep { Bar = i < 2 ? 1 : 2, Beat = i == 1 ? 2 : 1,
                PlaybackQuarter = i == 2 ? 4 : i, WrittenMeterNumerator = i == 2 ? 3 : 4,
                WrittenMeterDenominator = 4 };
            step.PlaybackNotes.Add(new PlaybackNote { Midi = pitch, MidiProgram = program,
                Duration = 1, Tie = i == 1, IsPercussion = drums });
            chart.Beats.Add(step);
        }
        chart.PlaybackMeasures.Add(new PlaybackMeasure { FirstStep = 0, AfterStep = 2, StartQuarter = 0, EndQuarter = 4 });
        chart.PlaybackMeasures.Add(new PlaybackMeasure { FirstStep = 2, AfterStep = 3, StartQuarter = 4, EndQuarter = 7 });
        return chart;
    }

    [STAThread]
    static int Main()
    {
        var guitar = Chart("Guitar", 64, 24);
        var keys = Chart("Keys", 60, 0);
        var drums = Chart("Drums", 36, 0, true);
        guitar.PlaybackMeasures[0].RepeatStart = guitar.PlaybackMeasures[0].RepeatEnd = true;
        guitar.PlaybackTempos.Add(new PlaybackTempo { Quarter = 0, Bpm = 120 });
        guitar.PlaybackTempos.Add(new PlaybackTempo { Quarter = 4, Bpm = 80 });
        var mix = Export("SelectedParts", guitar.Title, new[] { guitar, keys, drums }, new[] { 1, 2 }, guitar.PlaybackTempos, 96, 75);
        var read = Read(mix, 3);
        Check(Starts(read, 64).Length == 0 && Starts(read, 60).SequenceEqual(new[] { 0, 4 * Q, 8 * Q }) &&
            Starts(read, 36).SequenceEqual(new[] { 0, 4 * Q, 8 * Q }),
            "Backing export omits guitar and expands its written repeat for the selected tracks");
        Check(read.Where(e => e.Command == 0x80 && e.Data[0] == 60).Select(e => e.Tick)
            .SequenceEqual(new[] { 2 * Q, 6 * Q, 9 * Q }), "Tied notes produce one attack with the held duration");
        Check(read.Where(e => e.Meta == 81).Select(e => e.Tick).SequenceEqual(new[] { 0, 8 * Q }) &&
            read.Where(e => e.Meta == 88).Select(e => e.Data[0]).SequenceEqual(new byte[] { 4, 3 }),
            "Tempo and meter changes use the performed bar positions");
        Check(read.Where(e => e.Meta == 81).Select(e => (e.Data[0] << 16) | (e.Data[1] << 8) | e.Data[2])
            .SequenceEqual(new[] { 666667, 1000000 }), "A 75 percent export scales both tempo changes with the written beat positions intact");
        Check(read.Any(e => e.Command == 0x99) &&
            read.Where(e => e.Meta == 3).Select(e => Encoding.UTF8.GetString(e.Data)).SequenceEqual(new[] { "MIDI practice", "Keys", "Drums" }),
            "Drums use channel 10 and the chosen parts have separate named tracks");
        Check(read.Where(e => e.Meta == 47).All(e => e.Tick == 11 * Q), "Trailing rests are included in the track length");

        var composition = new ComposerDocument();
        composition.Parts.Add(new ComposerPart { Id = "P2", Name = "Violin", Kind = "Violin" });
        composition.Parts[1].MixMuted = true;
        composition.Events.Add(new ComposerEvent { Id = "E1", Pitches = new List<ComposerPitch> { new ComposerPitch { Name = "C4" } } });
        composition.Events.Add(new ComposerEvent { Id = "E2", PartId = "P2", Beat = 2,
            Pitches = new List<ComposerPitch> { new ComposerPitch { Name = "A4" } } });
        var composed = Read(Export("Composition", composition), 3);
        Check(Starts(composed, 60).SequenceEqual(new[] { 0 }) && Starts(composed, 69).SequenceEqual(new[] { Q }) &&
            composed.Any(e => e.Command == 0xc1 && e.Data[0] == 40),
            "Composer exports applied parts with their programs, independent of practice mutes");

        var chords = BeatChart.FromMeasures("Plain chord chart", new List<ChordMeasure> {
            new ChordMeasure { ChordName = "C", Frets = new[] { 0, 1, 0, 2, 3, -1 } } });
        var text = Read(Export("Reading", chords.Title, chords, null,
            new[] { 64, 59, 55, 50, 45, 40 }, 100, false, null, 100), 2);
        Check(Starts(text, 48).SequenceEqual(new[] { 0 }) && Starts(text, 60).Length == 1 &&
            text.Single(e => e.Meta == 81).Data.SequenceEqual(new byte[] { 9, 39, 192 }),
            "Text reading exports existing practice pitches and its practice tempo");

        string destination = Path.Combine(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT"), "MIDI backing.mid");
        var save = Exporter.GetMethod("Save", BindingFlags.Static | BindingFlags.NonPublic);
        save.Invoke(null, new object[] { destination, mix });
        save.Invoke(null, new object[] { destination, mix });
        var independent = new MeltySynth.MidiFile(destination);
        Check(independent.Length > TimeSpan.Zero && File.ReadAllBytes(destination).SequenceEqual(mix),
            "Saved MIDI reopens with an independent MIDI player");

        string galaxy = Environment.GetEnvironmentVariable("SPEAKTAB_GALAXY_INPUT");
        if (!String.IsNullOrEmpty(galaxy))
        {
            var parts = new BeatChart[4];
            string error;
            for (int i = 0; i < parts.Length; i++)
                Check(MusicXmlLoader.TryImport(galaxy, i, out parts[i], out error), "Galaxy Express source part imports");
            var midi = Export("SelectedParts", "Galaxy Express", parts, new[] { 0, 1 },
                ScorePartMix.WrittenTempos(parts), 96, 100);
            var backing = Read(midi, (midi[10] << 8) | midi[11]);
            var tempo = backing.First(e => e.Meta == 81);
            Check(tempo.Data.SequenceEqual(new byte[] { 6, 91, 155 }) &&
                backing.Where(e => e.Track > 0 && e.Meta == 3).Select(e => Encoding.UTF8.GetString(e.Data))
                    .Distinct().SequenceEqual(new[] { parts[0].SelectedPartName, parts[1].SelectedPartName }),
                "Galaxy Express exports the chosen violin backing at the actual written tempo");
            bool rejected = false;
            try { Export("SelectedParts", "Galaxy Express", parts, new[] { 0, 3 }, ScorePartMix.WrittenTempos(parts), 96, 100); }
            catch (TargetInvocationException failure) { rejected = failure.GetBaseException().Message.Contains("without assigned MIDI sounds"); }
            Check(rejected, "Galaxy Express's unmapped percussion is explained instead of silently dropping its notes");
        }

        string guitarPro = Environment.GetEnvironmentVariable("SPEAKTAB_MIX_GP");
        if (!String.IsNullOrEmpty(guitarPro))
        {
            GuitarProSong song;
            string error;
            Check(GuitarProLoader.TryParse(guitarPro, out song, out error), "Careless Whisper Guitar Pro source opens");
            var parts = new BeatChart[song.Tracks.Count];
            for (int i = 0; i < parts.Length; i++)
                if (!GuitarProLoader.ConvertToChart(song, i + 1, out parts[i], out error)) throw new Exception(error);
            var all = Export("SelectedParts", song.Title, parts, Enumerable.Range(0, parts.Length).ToArray(),
                ScorePartMix.WrittenTempos(parts), 96, 70);
            var tracks = Read(all, (all[10] << 8) | all[11]);
            Check(tracks.Count(e => e.Track > 0 && e.Meta == 3) >= parts.Length,
                "Careless Whisper exports all Guitar Pro parts in one slowed MIDI file");
        }

        var dialogType = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.PlaybackPartsDialog");
        using (var dialog = (Form)Activator.CreateInstance(dialogType, new object[] {
            new[] { "Guitar", "Keys", "Drums" }, 0, new[] { 0 }, true, 75 }))
        {
            var parts = (CheckedListBox)dialogType.GetField("parts", Private).GetValue(dialog);
            var buttons = dialog.Controls.OfType<TableLayoutPanel>().Single().Controls
                .OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().ToArray();
            typeof(Button).GetMethod("OnClick", Private).Invoke(buttons.Single(b => b.Text == "Other parts"), new object[] { EventArgs.Empty });
            Check(dialog.Text == "MIDI parts" && parts.AccessibleName == "Parts to export" &&
                parts.CheckedIndices.Cast<int>().SequenceEqual(new[] { 1, 2 }) &&
                buttons.Single(b => b.Text == "Export checked parts").Enabled,
                "MIDI chooser names its controls and selects accompaniment without the reading part");
            var speed = (NumericUpDown)dialogType.GetField("exportSpeed", Private).GetValue(dialog);
            Check(speed.AccessibleName == "Speed percent" && speed.Value == 75,
                "MIDI chooser starts with the practice speed and exposes an editable percentage");
            typeof(Button).GetMethod("OnClick", Private).Invoke(buttons.Single(b => b.Text == "All parts"), new object[] { EventArgs.Empty });
            Check(parts.CheckedIndices.Count == 3, "All parts includes every part in the one exported file");
        }

        using (var reader = ReaderProbeSetup.Create())
        using (var composer = new ScoreComposerForm())
        {
            composer.Owner = reader;
            typeof(ScoreComposerForm).GetMethod("InstallMenus", Private).Invoke(composer, null);
            foreach (var form in new Form[] { reader, composer })
            {
                var file=form.MainMenuStrip.Items.OfType<ToolStripMenuItem>().First();
                var aliases=(System.Collections.Generic.IDictionary<char,ToolStripMenuItem>)
                    file.DropDown.GetType().GetField("previousCommands",Private).GetValue(file.DropDown);
                Check(aliases['3'].Text.StartsWith("Export MIDI"),"File then 3 retains MIDI in "+form.GetType().Name);
            }
        }
        return 0;
    }
}
