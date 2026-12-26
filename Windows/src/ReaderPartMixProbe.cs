using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using AccessibleGuitarTabReader;
using MeltySynth;

class ReaderPartMixProbe
{
    private static readonly BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;

    private static void Check(bool passed, string description)
    {
        if (!passed) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }

    private static BeatChart Part(int part, string instrument, int midi, double firstQuarter)
    {
        var chart = new BeatChart { SelectedPartIndex = part, SelectedPartName = instrument,
            SourceInstrumentName = instrument, PlaybackEndQuarter = 8 };
        var note = new BeatStep { PlaybackQuarter = firstQuarter, Bar = 1, Beat = 1 };
        note.PlaybackNotes.Add(new PlaybackNote { Midi = midi, Duration = .5,
            SourceInstrumentName = instrument, IsPercussion = instrument == "Drum kit" });
        var next = new BeatStep { PlaybackQuarter = 4, Bar = 2, Beat = 1 };
        next.PlaybackNotes.Add(new PlaybackNote { Midi = midi, Duration = .5,
            SourceInstrumentName = instrument, IsPercussion = instrument == "Drum kit" });
        chart.Beats.Add(note);
        chart.Beats.Add(next);
        chart.PlaybackMeasures.Add(new PlaybackMeasure { FirstStep = 0, AfterStep = 1, StartQuarter = 0, EndQuarter = 4 });
        chart.PlaybackMeasures.Add(new PlaybackMeasure { FirstStep = 1, AfterStep = 2, StartQuarter = 4, EndQuarter = 8 });
        return chart;
    }

    private static bool Audible(byte[] wave, double from, double to)
    {
        int first = (int)(from * GuitarPlayback.SampleRate);
        int limit = Math.Min((wave.Length - 44) / 2, (int)(to * GuitarPlayback.SampleRate));
        for (int i = first; i < limit; i++)
            if (Math.Abs((int)BitConverter.ToInt16(wave, 44 + i * 2)) > 30) return true;
        return false;
    }

    [STAThread]
    static int Main()
    {
        var guitar = Part(0, "Guitar", 64, 0);
        var piano = Part(1, "Piano", 60, 1);
        var drums = Part(2, "Drum kit", 38, 2);
        var score = new[] { guitar, piano, drums };
        Check(ScorePartMix.WrittenTempos(score).Count == 0, "A score without tempo metadata is detected");
        guitar.PlaybackTempos.Add(new PlaybackTempo { Quarter = 0, Bpm = 120 });
        guitar.PlaybackMeasures[0].RepeatStart = true;
        guitar.PlaybackMeasures[0].RepeatEnd = true;
        guitar.PlaybackMeasures[0].RepeatCount = 2;
        var unchanged = SavedReadingStore.Encode("", new SavedReadingData { Chart = guitar });
        GuitarPlaybackPlan plan;
        var lateReading=Part(1,"Piano",72,1);
        var combined=Part(0,"Piano",60,0);
        combined.IsMidiImport=true;
        combined.PlaybackTempos.Add(new PlaybackTempo { Quarter=0,Bpm=120 });
        var lateNote=new BeatStep { PlaybackQuarter=1,Bar=1,Beat=2 };
        lateNote.PlaybackNotes.Add(new PlaybackNote { Midi=72,Duration=.5,SourceVoice="2" });
        combined.Beats.Insert(1,lateNote);
        combined.PlaybackMeasures[0].AfterStep=2;
        combined.PlaybackMeasures[1].FirstStep=2;
        combined.PlaybackMeasures[1].AfterStep=3;
        var midiPlan=typeof(ScorePartMix).GetMethod("PlanMidi",BindingFlags.Static|BindingFlags.NonPublic);
        var midi=(GuitarPlaybackPlan)midiPlan.Invoke(null,new object[]{lateReading,combined,0,-1,1d,120,null});
        Check(midi.Sounds.Any(s=>s.Midi==60 && s.Start==0) && midi.Sounds.Any(s=>s.Midi==72 && s.Start==.5) &&
            midi.Positions[0].Seconds==.5,"A later selected MIDI channel retains the earlier channel and aligns its own follow cursor");
        var midiLoop=(GuitarPlaybackPlan)midiPlan.Invoke(null,new object[]{lateReading,combined,0,1,1d,120,null});
        Check(midiLoop.Sounds.Count==1 && midiLoop.Sounds[0].Midi==72 && midiLoop.Sounds[0].Start==0,
            "MIDI looping from the first note of a late channel respects its selected beat");
        var earlyGuitar=Part(0,"Guitar",64,0);
        earlyGuitar.PlaybackTempos.Add(new PlaybackTempo { Quarter=0,Bpm=120 });
        byte[] lateMix=ScorePartMix.Render(lateReading,new[]{earlyGuitar,lateReading},new[]{0},0,-1,1,120,false,
            CancellationToken.None,out plan);
        Check(Audible(lateMix,0,.2) && Math.Abs(plan.Positions.First().Seconds-.5)<.0001,
            "An earlier part sounds at the opening while the reading part enters on beat two");
        var livePlan=typeof(GuitarPlayback).GetMethod("PlanReading",BindingFlags.Static|BindingFlags.NonPublic);
        var delayed=(GuitarPlaybackPlan)livePlan.Invoke(null,new object[]{lateReading,null,lateReading.OpenMidiNotes,0,1d,120,false,-1,false});
        Check(Math.Abs(delayed.Sounds[0].Start-.5)<.0001,"A part played alone preserves its initial silence");
        var preview=GuitarPlayback.Plan(lateReading,null,lateReading.OpenMidiNotes,0,1,120,false,1,true,.4);
        Check(preview.Sounds[0].Start==0,"An explicitly selected note preview still starts at its attack");
        var loopPlan=(GuitarPlaybackPlan)livePlan.Invoke(null,new object[]{lateReading,null,lateReading.OpenMidiNotes,0,1d,120,false,1,false});
        Check(loopPlan.Sounds[0].Start==0,"A loop on the first written attack begins exactly there");
        lateReading.PlaybackMeasures[0].RepeatStart=true;
        lateReading.PlaybackMeasures[0].RepeatEnd=true;
        lateReading.PlaybackMeasures[0].RepeatCount=2;
        var repeated=(GuitarPlaybackPlan)livePlan.Invoke(null,new object[]{lateReading,null,lateReading.OpenMidiNotes,0,1d,120,false,-1,false});
        Check(repeated.Sounds.Count==3 && Math.Abs(repeated.Sounds[0].Start-.5)<.0001 &&
            Math.Abs(repeated.Sounds[1].Start-2.5)<.0001,"Written repeats preserve the rest before the first attack on each visit");
        byte[] mix = ScorePartMix.Render(guitar, score, new[] { 1, 2 }, 0, -1, 1, 90, false,
            CancellationToken.None, out plan);
        Check(!Audible(mix, 0, .45) && Audible(mix, .5, .74) && Audible(mix, 1, 1.24),
            "Keys and drums play at the written times while guitar is muted");
        Check(plan.Positions.Select(p => p.Index).SequenceEqual(new[] { 0, 0, 1 }) &&
            Math.Abs(plan.Positions.Last().Seconds - 4) < .0001, "Reader stays on guitar and follows shared repeats at the muted part's tempo");
        byte[] solo = ScorePartMix.Render(guitar, score, new[] { 1 }, 0, 1, 1, 90, false,
            CancellationToken.None, out plan);
        Check(Audible(solo, .5, .74) && !Audible(solo, 0, .45) && Math.Abs(plan.Duration - 2.12) < .001,
            "Solo and loop end preserve the exact shared beat range");
        var laterNote = piano.Beats[1].PlaybackNotes.Single();
        laterNote.Midi += 12;
        byte[] soloWithDifferentLaterNote = ScorePartMix.Render(guitar, score, new[] { 1 }, 0, 1, 1, 90, false,
            CancellationToken.None, out plan);
        laterNote.Midi -= 12;
        Check(solo.SequenceEqual(soloWithDifferentLaterNote),
            "A note beyond the loop range is excluded even when held notes leave a release tail");
        Check(unchanged == SavedReadingStore.Encode("", new SavedReadingData { Chart = guitar }),
            "Mix playback does not modify reading notes, measures or tempo");
        string fontPath = Environment.GetEnvironmentVariable("SPEAKTAB_TEST_SOUNDFONT");
        if (!String.IsNullOrEmpty(fontPath))
        {
            var bank = new SoundFont(fontPath);
            int[] checkedParts = { 0, 1 };
            byte[] builtIn = ScorePartMix.Render(guitar, score, checkedParts, 0, 1, 1, 90, false,
                CancellationToken.None, out plan);
            byte[] selectedBank = ScorePartMix.Render(guitar, score, checkedParts, 0, 1, 1, 90, false,
                CancellationToken.None, out plan, false, bank);
            byte[] selectedBankWithOriginal = ScorePartMix.Render(guitar, score, checkedParts, 0, 1, 1, 90, false,
                CancellationToken.None, out plan, true, bank);
            Check(Audible(selectedBank, 0, plan.Duration) && !selectedBank.SequenceEqual(builtIn),
                "The selected SoundFont renders guitar and piano in a mix");
            Check(selectedBank.SequenceEqual(selectedBankWithOriginal),
                "The selected SoundFont takes precedence over the built-in original guitar");
        }
        using (var reader = ReaderProbeSetup.Create())
        {
            var playback = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Replace("&", "") == "Playback");
            var commands = playback.DropDownItems.OfType<ToolStripMenuItem>().ToArray();
            var settings = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Replace("&", "") == "Settings");
            var sound = settings.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Replace("&", "") == "Playback and practice");
            Check(sound.DropDownItems.OfType<ToolStripMenuItem>().Any(c =>
                    c.Text.Replace("&", "").StartsWith("Playback parts") &&
                    c.AccessibleDescription.Contains("Menu keys Alt S")) &&
                commands.Any(c => c.Text == "Pl&ay checked parts" && c.AccessibleDescription.Contains("Alt P, then A")),
                "Settings offers playback-part selection and Playback, then A plays the chosen mix");
            Check(commands.Any(c => c.Text.Contains("Play or pause") && c.ShortcutKeys == (Keys.Control | Keys.P)),
                "Ctrl+P is the shared Play or pause command");
            Check(commands.Any(c => c.Text == "&Stop" && c.ShortcutKeys == (Keys.Control | Keys.Shift | Keys.P)),
                "Alt+P then S and Ctrl+Shift+P still run the same Stop command");
            using (var pending = new CancellationTokenSource())
            {
                var type = typeof(ReaderForm);
                type.GetField("playingPartMix", Private).SetValue(reader, true);
                type.GetField("playbackPending", Private).SetValue(reader, pending);
                var transport = type.GetMethod("ReaderPlayPause", Private);
                Check(((string)transport.Invoke(reader, new object[] { null })).Contains("paused") &&
                    !pending.IsCancellationRequested && (bool)type.GetField("playingPartMix", Private).GetValue(reader),
                    "Pausing a preparing mix preserves the pending playback and selected parts");
                Check(((string)transport.Invoke(reader, new object[] { null })).Contains("resumed") &&
                    !pending.IsCancellationRequested, "The same command resumes the original mix");
                bool stopped = (bool)type.GetMethod("ProcessCmdKey", Private).Invoke(reader,
                    new object[] { new Message(), Keys.Escape });
                Check(stopped && pending.IsCancellationRequested &&
                    !(bool)type.GetField("playingPartMix", Private).GetValue(reader),
                    "Escape cancels an active mix at the reader command entry point");
            }
        }
        using (var cancelStream = new CancellationTokenSource())
        {
            var stream = typeof(ScorePartMix).GetMethod("Stream", BindingFlags.Static | BindingFlags.NonPublic);
            var pcm = (System.Collections.Generic.IEnumerable<byte[]>)stream.Invoke(null, new object[] {
                guitar, score, new[] { 0, 1 }, 0, -1, 1d, 90, true, cancelStream.Token, null, false, null, false });
            using (var first = pcm.GetEnumerator())
            {
                Check(first.MoveNext() && first.Current.Length == GuitarPlayback.SampleRate / 5 &&
                    first.Current.Any(value => value != 0), "Streaming starts with a single audible tenth of a second");
                cancelStream.Cancel();
                bool canceled = false;
                try { first.MoveNext(); } catch (OperationCanceledException) { canceled = true; }
                Check(canceled, "The remaining multipart audio has yet to be rendered and can be cancelled");
            }
        }
        var dialogType = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.PlaybackPartsDialog");
        using (var dialog = (Form)Activator.CreateInstance(dialogType, new object[] {
            new[] { "Guitar", "Piano", "Drums" }, 0, new[] { 0 } }))
        {
            var list = (CheckedListBox)dialogType.GetField("parts", Private).GetValue(dialog);
            var buttons = dialog.Controls.OfType<TableLayoutPanel>().Single().Controls
                .OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().ToArray();
            Action<string> activate = name => typeof(Button).GetMethod("OnClick", Private)
                .Invoke(buttons.Single(b => b.Text == name), new object[] { EventArgs.Empty });
            activate("Other parts");
            Check(list.CheckedIndices.Cast<int>().SequenceEqual(new[] { 1, 2 }), "Other parts mutes the reading part");
            list.SelectedIndex = 2;
            activate("Solo highlighted part");
            Check(list.CheckedIndices.Cast<int>().SequenceEqual(new[] { 2 }), "Solo selects the highlighted drum part");
            activate("All parts");
            Check(list.CheckedIndices.Count == 3, "All parts checks the whole score");
            for (int i = 0; i < 3; i++) list.SetItemChecked(i, false);
            Check(!buttons.Single(b => b.Text == "OK").Enabled, "A mix needs at least one checked part");
        }
        using (var form = new RemediationForm("test.pdf", ""))
        {
            var update = form.GetType().GetMethod("ShowRepairProgress", Private);
            var status = (TextBox)form.GetType().GetField("status", Private).GetValue(form);
            foreach (string stage in new[] { "ChatGPT accepted the request.", "Receiving ChatGPT's reply.", "Checking the reply." })
            {
                update.Invoke(form, new object[] { stage, "Page 2, measures 3 through 6." });
                Check(status.AccessibleName == "Repair status" && status.Lines.SequenceEqual(
                    new[] { stage, "Page 2, measures 3 through 6." }), "Repair status starts with " + stage);
            }
        }
        string galaxy = Environment.GetEnvironmentVariable("SPEAKTAB_GALAXY_INPUT");
        if (!String.IsNullOrWhiteSpace(galaxy))
        {
            var originalBytes = File.ReadAllBytes(galaxy);
            var parts = new BeatChart[4];
            string error;
            for (int i = 0; i < parts.Length; i++)
                Check(MusicXmlLoader.TryImport(galaxy, i, out parts[i], out error), "Galaxy Express part " + (i + 1) + " imports");
            Check(ScorePartMix.WrittenTempos(parts).First().Bpm == 144 && parts[2].PlaybackTempos.Count == 0,
                "Galaxy Express uses the violin's actual tempo while piano is selected for reading");
            mix = ScorePartMix.Render(parts[2], parts, new[] { 0, 1, 3 }, 0, 20, 1, 90, false,
                CancellationToken.None, out plan);
            Check(Audible(mix, 0, plan.Duration) && plan.Positions.All(p => p.Index < 20) &&
                parts[2].PlaybackMeasures.Count == 62, "Galaxy Express renders violin and percussion backing with piano cursor positions");
            Check(originalBytes.SequenceEqual(File.ReadAllBytes(galaxy)), "Galaxy Express original remains byte-identical");
        }
        foreach (string variable in new[] { "SPEAKTAB_MIX_GP", "SPEAKTAB_MIX_MUSE" })
        {
            string file = Environment.GetEnvironmentVariable(variable);
            if (String.IsNullOrWhiteSpace(file)) continue;
            var load = typeof(ReaderForm).GetMethod("LoadPlaybackParts", BindingFlags.NonPublic | BindingFlags.Static);
            var parts = (BeatChart[])load.Invoke(null, new object[] {
                file, variable == "SPEAKTAB_MIX_GP" ? 12 : 4, CancellationToken.None });
            mix = ScorePartMix.Render(parts[0], parts, Enumerable.Range(1, parts.Length - 1).ToArray(),
                0, Math.Min(30, parts[0].Beats.Count), 1, 100, false, CancellationToken.None, out plan);
            Check(Audible(mix, 0, plan.Duration), "Multi-part original plays for " + Path.GetExtension(file));
        }
        return 0;
    }
}
