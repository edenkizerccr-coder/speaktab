using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class BeatPerformanceProbe
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;

    [STAThread]
    private static int Main()
    {
        string path = Path.Combine(Path.GetTempPath(), "beat-performance-" + Guid.NewGuid() + ".musicxml");
        try
        {
            File.WriteAllText(path, @"<score-partwise>
<part-list><score-part id='P1'><part-name>Guitar</part-name></score-part></part-list>
<part id='P1'>
  <measure number='1'>
    <barline location='left'><repeat direction='forward'/></barline>
    <attributes><divisions>1</divisions><key><fifths>0</fifths><mode>major</mode></key>
      <time><beats>4</beats><beat-type>4</beat-type></time><staff-details><staff-lines>6</staff-lines>
        <staff-tuning line='1'><tuning-step>E</tuning-step><tuning-octave>2</tuning-octave></staff-tuning>
        <staff-tuning line='2'><tuning-step>A</tuning-step><tuning-octave>2</tuning-octave></staff-tuning>
        <staff-tuning line='3'><tuning-step>D</tuning-step><tuning-octave>3</tuning-octave></staff-tuning>
        <staff-tuning line='4'><tuning-step>G</tuning-step><tuning-octave>3</tuning-octave></staff-tuning>
        <staff-tuning line='5'><tuning-step>B</tuning-step><tuning-octave>3</tuning-octave></staff-tuning>
        <staff-tuning line='6'><tuning-step>E</tuning-step><tuning-octave>4</tuning-octave></staff-tuning>
      </staff-details></attributes>
    <direction><sound tempo='120'/></direction>
    <note><pitch><step>E</step><octave>4</octave></pitch><duration>1</duration>
      <notations><technical><string>1</string><fret>0</fret></technical></notations></note>
  </measure>
  <measure number='2'>
    <attributes><key><fifths>1</fifths><mode>major</mode></key>
      <time><beats>3</beats><beat-type>4</beat-type></time></attributes>
    <barline location='left'><ending number='1' type='start'/></barline>
    <direction><sound tempo='90'/></direction>
    <note><pitch><step>F</step><octave>4</octave></pitch><duration>1</duration>
      <notations><technical><string>1</string><fret>1</fret></technical></notations></note>
    <note><pitch><step>G</step><octave>4</octave></pitch><duration>1</duration>
      <notations><technical><string>1</string><fret>3</fret></technical></notations></note>
    <direction><sound fine='yes'/></direction>
    <barline location='right'><ending number='1' type='stop'/><repeat direction='backward' times='3'/></barline>
  </measure>
</part></score-partwise>");
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.OpenPath(path);
                reader.Show();
                Application.DoEvents();
                var score = (StableScoreList)Field(reader, "eventList");
                var details = (TextBox)Field(reader, "detailBox");
                Call(reader, "SetReadingStyle", false, false);
                Call(reader, "GoToGlobalPosition", 0, true);
                string opening = score.SelectedItem.ToString();
                Check(opening.Contains("String 1: open, E4") && !opening.Contains("Tuning"),
                    "The first note is readable and tuning stays off the score rows.");
                Check(((string)Call(reader, "ImportedTuningDescription")).Contains("E4, B3, G3, D3, A2, E2"),
                    "Ctrl+4 still exposes the selected part's tuning.");
                Check(!((string)Call(reader, "FullBeatDescription", 0)).Contains("Tuning"),
                    "The first beat's expanded notes leave tuning to Ctrl+4.");
                string text = (string)Call(reader, "BuildExportText");
                string html = (string)Call(reader, "BuildPracticeHeadingHtml");
                foreach (string exported in new[] { text, html })
                    Check(exported.Contains("E4, B3, G3, D3, A2, E2") &&
                        exported.Contains("S1 F1, F4") && exported.Contains("S1 F3, G4"),
                        "Exports retain tuning and include the notes on later beats.");
                var chart = (BeatChart)Field(reader, "beatChart");
                chart.Beats[2].WrittenSourceNotes = "double-dotted; Fermata Medium";
                chart.Beats[2].Detail += " double-dotted; Fermata Medium";
                Call(reader, "RebuildMeasureChoices", 2);
                Call(reader, "GoToGlobalPosition", 2, true);
                Check(score.SelectedItem.ToString().Contains("fret 3"), "SpeakTab style keeps the string and fret on the note.");
                Check(!details.Text.Contains("Performance information:"), "The ordinary reading stays concise.");
                var tab = Message.Create(score.Handle, 0x100, new IntPtr((int)Keys.Tab), IntPtr.Zero);
                ReaderProbeSetup.NeutralPostedKeyModifiers();
                Check(score.PreProcessMessage(ref tab) && details.Focused, "Tab reaches Beat attributes.");
                string expanded = details.Text;
                Check(expanded.Contains("String 1, fret 3") && expanded.Contains("Performance information:"),
                    "The performance information follows the expanded note details.");
                Check(expanded.Contains("90 BPM") && expanded.Contains("Time signature: 3/4") &&
                    expanded.IndexOf("key signature G major", StringComparison.OrdinalIgnoreCase) >= 0,
                    "The selected measure uses the changed tempo, meter and key.");
                Check(expanded.Contains("Play the repeated section 3 times") &&
                    expanded.Contains("Alternate ending for pass 1") && expanded.Contains("Fine in this measure"),
                    "Repeat count, ending and navigation signs are available in the same pane.");
                Check(!expanded.Contains("Repeat starts at this measure."), "An earlier repeat start is not carried forward.");
                Call(reader, "SetNavigationStyle", true);
                Call(reader, "GoToGlobalPosition", 2, true);
                Check(score.SelectedItem.ToString() == "G4.", "Recall style keeps pitch with octave.");
                Check(!score.Items.Cast<object>().Any(row => row.ToString().Contains("double-dotted")),
                    "Pitch-only note rows omit rhythm dots.");
                Check(score.PreProcessMessage(ref tab) && details.Focused && details.Text == expanded &&
                    details.Text.Contains("double-dotted"),
                    "Both note styles retain rhythm dots in the same expanded details.");
                var detailTab = Message.Create(details.Handle, 0x100, new IntPtr((int)Keys.Tab), IntPtr.Zero);
                Check(details.PreProcessMessage(ref detailTab) && score.Focused,
                    "For a single-part score, Tab from Beat attributes returns to the score.");
            }
            CheckPartSelector(path);
            CheckMutedStrings();
            CheckHarpLabels();
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine("FAIL: " + error.GetBaseException().Message);
            return 1;
        }
        finally { File.Delete(path); }
    }

    private static void CheckMutedStrings()
    {
        var track = new GuitarProTrack { Number = 1, Name = "Guitar", IsStringed = true, StringCount = 6,
            Tuning = new[] { 64, 59, 55, 50, 45, 40 } };
        var measure = new GuitarProMeasure { Number = 1, Numerator = 4, Denominator = 4 };
        var beat = new GuitarProBeat { Number = 1, VoiceNumber = 1, DurationTicks = 480, BeatPosition = 1 };
        beat.Notes.Add(new GuitarProNote { StringNumber = 2, Fret = -1, IsDead = true });
        beat.Notes.Add(new GuitarProNote { StringNumber = 4, Fret = -1, IsDead = true });
        measure.Beats.Add(beat);
        track.Measures.Add(measure);
        var song = new GuitarProSong { Title = "Muted strings", Format = "Guitar Pro" };
        song.Tracks.Add(track);
        BeatChart chart;
        string why;
        Check(GuitarProLoader.ConvertToChart(song, 1, out chart, out why), why ?? "Muted-string Guitar Pro fixture builds.");
        using (var reader = ReaderProbeSetup.Create())
        {
            Call(reader, "DisplayBeatChart", chart, "Muted.gp", false);
            var score = (StableScoreList)Field(reader, "eventList");
            string[] rows = score.Items.Cast<object>().Select(row => row.ToString()).ToArray();
            Check(rows.Any(row => row.Contains("String 2: muted, 0.5 beats")) &&
                rows.Any(row => row.Contains("String 4: muted, 0.5 beats")) && rows.All(row => !row.Contains("; 0.5 beats")),
                "Full reading puts each muted string before its duration.");
            Call(reader, "SetNavigationStyle", true);
            rows = score.Items.Cast<object>().Select(row => row.ToString()).ToArray();
            Check(rows.Contains("String 2: muted.") && rows.Contains("String 4: muted.") &&
                rows.All(row => !row.Contains("0.5 beats")), "Pitch-only reading names each muted string without duration.");
        }
    }

    private static void CheckHarpLabels()
    {
        var chart = new BeatChart { SourceInstrumentName = "Harp", SelectedPartName = "Harp" };
        var beat = new BeatStep { Bar = 1, Beat = 1, PlaybackQuarter = 0, SpokenText = "Measure 1, beat 1.",
            Frets = new int[0], NotationContext = "Staff 2: trill begins; Continuing dynamic on staff 1: piano",
            PedalState = "Pedal continuing on staff 1, 2" };
        beat.PlaybackNotes.Add(new PlaybackNote { Midi = 48, SourceStaff = "2", SourceVoice = "9", Duration = 1 });
        beat.PlaybackNotes.Add(new PlaybackNote { Midi = 60, SourceStaff = "1", SourceVoice = "1", Duration = 1 });
        chart.Beats.Add(beat);
        using (var reader = ReaderProbeSetup.Create())
        {
            Call(reader, "DisplayBeatChart", chart, "Harp.musicxml", false);
            var rows = ((StableScoreList)Field(reader, "eventList")).Items.Cast<object>()
                .Select(row => row.ToString()).ToArray();
            Check(rows.Any(row => row.Contains("C3")) && rows.Any(row => row.Contains("C4")) &&
                rows.All(row => !row.Contains("Staff ") && !row.Contains("voice") && !row.Contains("Voice ")),
                "Main harp rows omit generated staff and voice labels while retaining both pitches.");
            string details = (string)Call(reader, "FullBeatDescription", 0);
            Check(details.Contains("C3") && details.Contains("C4") &&
                details.IndexOf("staff ", StringComparison.OrdinalIgnoreCase) < 0 &&
                details.IndexOf("voice ", StringComparison.OrdinalIgnoreCase) < 0 &&
                details.Contains("trill begins") && details.Contains("Pedal continuing"),
                "Expanded harp details omit numbered labels by default and retain both pitches.");
            var navigate = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(item => item.Text == "&Navigate");
            var staffLabels = navigate.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.StartsWith("Show staff and voice labels"));
            Check(staffLabels.Text.Contains("&8"), "Alt+N then 8 toggles expanded staff and voice labels.");
            staffLabels.PerformClick();
            details = (string)Call(reader, "FullBeatDescription", 0);
            Check(details.Contains("Staff 2, voice 9") && details.Contains("Staff 1, voice 1"),
                "Opting in identifies each staff and voice in expanded details.");
            Check(((StableScoreList)Field(reader, "eventList")).Items.Cast<object>()
                .Any(row => row.ToString().Contains("Staff 2: Voice 9: C3")),
                "Opting in reveals staff and voice labels on the score rows.");
            staffLabels.PerformClick();
            Check(!((string)Call(reader, "FullBeatDescription", 0)).Contains("Staff "),
                "The same menu command hides the labels again.");
        }
    }

    private static void CheckPartSelector(string path)
    {
        string xml = File.ReadAllText(path).Replace("</part-list>",
            "<score-part id='P2'><part-name>Piano</part-name></score-part></part-list>").Replace("</score-partwise>",
            "<part id='P2'><measure number='1'><note><pitch><step>C</step><octave>4</octave></pitch>" +
            "<duration>1</duration></note></measure></part></score-partwise>");
        File.WriteAllText(path, xml);
        using (var reader = ReaderProbeSetup.Create())
        {
            reader.OpenPath(path);
            reader.Show();
            Application.DoEvents();
            var score = (StableScoreList)Field(reader, "eventList");
            var details = (TextBox)Field(reader, "detailBox");
            var parts = (ComboBox)Field(reader, "musicalPartSelector");
            Check(parts.CanSelect && parts.AccessibleName == "Musical part" &&
                parts.Items.Count == 2 && parts.Text == "Guitar",
                "The combo box exposes both parts and starts on the active one.");
            var scoreTab = Message.Create(score.Handle, 0x100, new IntPtr((int)Keys.Tab), IntPtr.Zero);
            var detailsTab = Message.Create(details.Handle, 0x100, new IntPtr((int)Keys.Tab), IntPtr.Zero);
            Check(score.PreProcessMessage(ref scoreTab) && details.Focused &&
                details.PreProcessMessage(ref detailsTab) && parts.Focused,
                "Two Tab presses from the score reach Musical part.");
            parts.SelectedIndex = 1;
            Check(((BeatChart)Field(reader, "beatChart")).SelectedPartIndex == 0,
                "Browsing keeps the current reading until the choice is confirmed.");
            var enter = Message.Create(parts.Handle, 0x100, new IntPtr((int)Keys.Enter), IntPtr.Zero);
            Check(parts.PreProcessMessage(ref enter), "Enter confirms a part from the combo box.");
            DateTime deadline = DateTime.UtcNow.AddSeconds(10);
            while (((BeatChart)Field(reader, "beatChart")).SelectedPartIndex != 1 && DateTime.UtcNow < deadline)
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }
            Check(((BeatChart)Field(reader, "beatChart")).SelectedPartName == "Piano" &&
                score.Focused && parts.Text == "Piano",
                "The chosen part loads and focus returns to its music.");
            Call(reader, "SetNavigationStyle", true);
            Call(reader, "FocusScore");
            Check(score.PreProcessMessage(ref scoreTab) && details.PreProcessMessage(ref detailsTab) &&
                parts.Focused, "Pitch-only reading uses the same two-Tab route.");
            var playTogether = (Button)Field(reader, "playPartsButton");
            var chooseParts = (Button)Field(reader, "choosePlaybackPartsButton");
            var partTab = Message.Create(parts.Handle, 0x100, new IntPtr((int)Keys.Tab), IntPtr.Zero);
            var playTab = Message.Create(playTogether.Handle, 0x100, new IntPtr((int)Keys.Tab), IntPtr.Zero);
            Check(parts.PreProcessMessage(ref partTab) && playTogether.Focused && playTogether.Text == "Play parts together",
                "The third Tab from the score reaches Play parts together.");
            Check(playTogether.PreProcessMessage(ref playTab) && chooseParts.Focused && chooseParts.Text == "Choose playback parts",
                "The fourth Tab reaches Choose playback parts.");
            bool opened = false;
            using (var timer = new System.Windows.Forms.Timer { Interval = 40 })
            {
                timer.Tick += delegate
                {
                    var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.Text == "Playback parts");
                    if (dialog == null) return;
                    opened = true;
                    dialog.DialogResult = DialogResult.Cancel;
                };
                timer.Start();
                var chooseEnter = Message.Create(chooseParts.Handle, 0x100, new IntPtr((int)Keys.Enter), IntPtr.Zero);
                Check(chooseParts.PreProcessMessage(ref chooseEnter) && opened, "Enter opens the existing playback part checklist.");
            }
            playTogether.Focus();
            var playEnter = Message.Create(playTogether.Handle, 0x100, new IntPtr((int)Keys.Enter), IntPtr.Zero);
            Check(playTogether.PreProcessMessage(ref playEnter) && Field(reader, "playbackPending") != null,
                "Enter starts preparing a mix from the score.");
            var mixes = (Dictionary<string, int[]>)Field(reader, "checkedPlaybackParts");
            Check(mixes[Path.GetFullPath(path)].SequenceEqual(new[] { 0, 1 }), "The first quick playback chooses both parts.");
            Call(reader, "StopPlayback");
            mixes[Path.GetFullPath(path)] = new[] { 1 };
            Check(playTogether.PreProcessMessage(ref playEnter) && mixes[Path.GetFullPath(path)].SequenceEqual(new[] { 1 }),
                "Quick playback honors the existing checked mix.");
            Call(reader, "StopPlayback");
        }
    }

    private static object Field(ReaderForm reader, string name)
    {
        return typeof(ReaderForm).GetField(name, Instance).GetValue(reader);
    }

    private static object Call(ReaderForm reader, string name, params object[] args)
    {
        return typeof(ReaderForm).GetMethod(name, Instance).Invoke(reader, args);
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        Console.WriteLine("PASS: " + message);
    }
}
