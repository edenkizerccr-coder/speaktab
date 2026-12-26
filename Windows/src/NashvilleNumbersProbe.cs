using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

public static class NashvilleNumbersProbe
{
    private static readonly BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    private static void Check(bool result, string name)
    {
        if (!result) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }

    private static string Number(string chord, string tonic)
    {
        Type type = typeof(BeatChart).Assembly.GetType("AccessibleGuitarTabReader.NashvilleNumbers", true);
        object[] arguments = { chord, tonic, null };
        bool converted = (bool)type.GetMethod("TryNumberChord", Hidden).Invoke(null, arguments);
        return converted ? (string)arguments[2] : null;
    }

    private static string Expand(string number, string tonic)
    {
        Type type = typeof(BeatChart).Assembly.GetType("AccessibleGuitarTabReader.NashvilleNumbers", true);
        object[] arguments = { number, tonic, null };
        bool converted = (bool)type.GetMethod("TryExpandChord", Hidden).Invoke(null, arguments);
        return converted ? (string)arguments[2] : null;
    }

    private static void Set(object target, string name, object value)
    {
        target.GetType().GetField(name, Hidden).SetValue(target, value);
    }

    private static object Get(object target, string name)
    {
        return target.GetType().GetField(name, Hidden).GetValue(target);
    }

    private static object Call(object target, string name, params object[] arguments)
    {
        try { return target.GetType().GetMethod(name, Hidden).Invoke(target, arguments); }
        catch (TargetInvocationException error) { throw error.InnerException; }
    }

    private static BeatStep Step(int bar, int beat, double quarter, string chord, string lyric, string key)
    {
        return new BeatStep {
            Bar = bar, Beat = beat, PlaybackQuarter = quarter, ChordName = chord,
            IsChange = !String.IsNullOrEmpty(chord), LyricText = lyric,
            CurrentWrittenKeySignature = key,
            SpokenText = "Measure " + bar + ", beat " + beat + ": " + chord + "."
        };
    }

    [STAThread]
    public static int Main()
    {
        try
        {
            Check(Number("C", "C") == "1", "C major tonic");
            Check(Number("Am", "C") == "6m", "minor quality");
            Check(Number("G7", "C") == "5(7)", "dominant seventh quality");
            Check(Number("Cmaj7", "C") == "1maj7", "major seventh quality");
            Check(Number("G/B", "C") == "5/7", "slash bass degree");
            Check(Number("Bb", "C") == "b7" && Number("F#", "C") == "#4",
                "chromatic spelling in C major");
            Check(Number("C", "G") == "4" && Number("F", "G") == "b7",
                "G major and flat seventh");
            Check(Number("Mystery", "C") == null && Number("N.C.", "C") == null,
                "unsupported symbols never invent numbers");
            Check(Expand("6m", "C") == "Am" && Expand("5/7", "C") == "G/B" &&
                Expand("#4", "G") == "C#" && Expand("5(7)", "C") == "G7",
                "number chords resolve to spelled source symbols");
            BeatChart numberChart; string chartReason;
            Check(ChordFileLoader.TryParse("Nashville number chart\r\n| 1 | 4 | 5/7 | 6m |",
                out numberChart, out chartReason) && numberChart.Beats.Count == 16 &&
                numberChart.Beats[0].ChordName == "1" && numberChart.Beats[4].ChordName == "4" &&
                numberChart.Beats[8].ChordName == "5/7" && numberChart.Beats[12].ChordName == "6m" &&
                numberChart.Beats.All(b => b.Frets.All(f => f < 0)) &&
                numberChart.ImportNotice.Contains("Printed Nashville"),
                "pasted numeric chord bars stay readable without inferred pitches");
            Check(numberChart.Beats.Where(b => b.Beat > 1).All(b =>
                !b.SpokenText.Contains("Hold ") && !b.Detail.Contains("Hold ") &&
                !b.SpokenText.Contains("Chord ")),
                "unchanged inferred beats announce only their position, not a held chord");
            var repeated = BeatChart.FromMeasures("Repeated printed chord", new[] {
                new ChordMeasure { ChordName = "C", SourceNote = "Written instruction: hold the last note if marked." },
                new ChordMeasure { ChordName = "C" }
            });
            Check(repeated.Beats[0].SpokenText.Contains("Printed chord C") &&
                repeated.Beats[4].SpokenText.Contains("Printed chord C") &&
                !repeated.Beats.Any(b => b.SpokenText.Contains("Keep C") || b.SpokenText.Contains("Hold C")) &&
                repeated.Beats[0].Detail.Contains("hold the last note if marked"),
                "reprinted chord is named once per position without inventing Keep or Hold; source note remains");
            BeatChart repairedLyrics;
            Check(ChordFileLoader.TryParse("Nashville number chart\r\n[Verse]\r\n[1]We sing to[5/7]gether with[6m] every friend",
                out repairedLyrics, out chartReason) && repairedLyrics.Beats.Count == 12 &&
                repairedLyrics.Beats[0].LyricCue == "We sing" &&
                repairedLyrics.Beats[4].LyricCue == "together with" &&
                repairedLyrics.Beats[8].LyricCue == "every friend" &&
                repairedLyrics.Beats[0].LyricText == "We sing together with every friend",
                "inline Nashville markers inside words retain whole lyric cues and the complete line");
            var questionChart = new BeatChart { TimingIsInferred = true };
            questionChart.Beats.Add(new BeatStep { Bar = 1, Beat = 1, ChordName = "1", IsChange = true, LyricCue = "First line" });
            questionChart.Beats.Add(new BeatStep { Bar = 2, Beat = 1, ChordName = "5/7", IsChange = true, LyricCue = "next line" });
            string numberAnswer = ChartQuestions.Answer("What word does the 5/7 chord start on?", questionChart, null, 0);
            Check(numberAnswer.Contains("5/7: starts near 'next'") && numberAnswer.Contains("inferred practice bars"),
                "a lyric question names the printed Nashville slash chord without inventing timing");

            var guitar = new ComposerDocument();
            guitar.Settings.NashvilleTonic = "C";
            guitar.Parts[0] = new ComposerPart { Name = "Guitar", Kind = "Guitar" };
            var context = new ComposerContext();
            var proposal = ComposerLanguage.Local(guitar, context, "Nashville 6m chord quarter");
            Check(proposal.Actions.Count == 1 && proposal.Actions[0].Event.ChordSymbol == "Am" &&
                proposal.Actions[0].Event.Pitches.Count == 5, "Guitar number entry previews played shape and printed symbol");
            var applied = ScoreComposer.Apply(guitar, proposal);
            Check(applied.Events.Count == 1 && applied.Events[0].ChordSymbol == "Am",
                "number chord survives Apply");
            proposal = ComposerLanguage.Local(guitar, context, "Nashville 5/7 chord quarter");
            Check(proposal.Actions[0].Event.ChordSymbol == "G/B",
                "slash bass number entered in Composer");
            string json = ComposerJson.Write(guitar);
            string folder = Path.Combine(Path.GetTempPath(), "SpeakTabNashvilleProbe" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            string project = Path.Combine(folder, "number-chord.speaktab");
            File.WriteAllText(project, json);
            var reopened = ComposerJson.Read<ComposerDocument>(File.ReadAllText(project));
            Check(reopened.Settings.NashvilleTonic == "C", "Composer tonic survives project save and reopen");

            var piano = new ComposerDocument();
            piano.Settings.NashvilleTonic = "C";
            proposal = ComposerLanguage.Local(piano, context, "Nashville 1 chord octave 4 quarter");
            Check(proposal.Actions.Count == 1 && proposal.Actions[0].Event.ChordSymbol == "C" &&
                proposal.Actions[0].Event.Pitches.Select(p => p.Name).SequenceEqual(new[] { "C4", "E4", "G4" }),
                "Piano number entry uses supplied octave and prints resolved symbol");
            proposal = ComposerLanguage.Local(piano, context, "Nashville #4 chord octave 4 quarter");
            Check(proposal.Actions.Count == 1 && proposal.Actions[0].Event.ChordSymbol == "F#",
                "explicit sharp-degree chord resolves in Composer");
            proposal = ComposerLanguage.Local(piano, context, "#4 chord octave 4 quarter");
            Check(proposal.Actions.Count == 1 && proposal.Actions[0].Event.ChordSymbol == "F#",
                "bare sharp-degree chord resolves in Composer");
            proposal = ComposerLanguage.Local(piano, context, "Nashville b7 chord octave 4 quarter");
            Check(proposal.Actions.Count == 1 && proposal.Actions[0].Event.ChordSymbol == "Bb",
                "flat-degree chord resolves in Composer");
            bool neededOctave = false;
            try { ComposerLanguage.Local(piano, context, "Nashville 1 chord quarter"); }
            catch (Exception error) { neededOctave = error.Message.Contains("octave"); }
            Check(neededOctave, "Piano refuses to guess octave");

            var chart = new BeatChart { OpeningKeySignature = "C major", SelectedPartName = "Guitar" };
            chart.Beats.Add(Step(1, 1, 0, "C", "first", "C major"));
            chart.Beats.Add(Step(1, 1, 0, "C", "first", "C major"));
            chart.Beats.Add(Step(1, 2, 1, "", "second", "C major"));
            chart.Beats.Add(Step(1, 3, 2, "G/B", "third", "C major"));
            chart.Beats.Add(Step(2, 1, 4, "G", "", "G major"));
            chart.Beats.Add(Step(3, 1, 8, "", "", "G major"));
            using (var reader = ReaderProbeSetup.Create())
            {
                var menus = reader.MainMenuStrip;
                var navigate = menus.Items.OfType<ToolStripMenuItem>().First(item =>
                    item.Text.Replace("&", "") == "Navigate");
                var measureCommand = navigate.DropDownItems.OfType<ToolStripMenuItem>().First(item =>
                    item.Text.Replace("&", "").StartsWith("Measure chords and lyrics"));
                Console.WriteLine("MEASURE MENU " + measureCommand.Text);
                Check(measureCommand.ShortcutKeys == (Keys.Control | Keys.Alt | Keys.Y) &&
                    measureCommand.Text.Contains("&y"), "measure view has Ctrl+Alt+Y and Alt+N, Y");
                var settings = menus.Items.OfType<ToolStripMenuItem>().First(item =>
                    item.Text.Replace("&", "") == "Settings");
                var reading = settings.DropDownItems.OfType<ToolStripMenuItem>().First(item =>
                    item.Text.Replace("&", "") == "Reading");
                var nashville = reading.DropDownItems.OfType<ToolStripMenuItem>().First(item =>
                    item.Text.Replace("&", "").StartsWith("Nashville numbers"));
                Console.WriteLine("NASHVILLE MENU " + nashville.Text);
                Check(nashville.Text.StartsWith("&N"), "Reader setting has Alt+S, R, N route");
                Set(reader, "beatChart", chart);
                Set(reader, "nashvilleChoice", 1);
                string first = (string)Call(reader, "MeasureChordsAndLyricsText", 0);
                Check(first.Contains("beat 1: Printed chord: C (Nashville 1). Supplied lyrics: first") &&
                    first.Contains("beat 2: Supplied lyrics: second") &&
                    first.Contains("beat 3: Printed chord: G/B (Nashville 5/7). Supplied lyrics: third") &&
                    first.Split(new[] { "Supplied lyrics: first" }, StringSplitOptions.None).Length == 2,
                    "measure view orders chords and lyrics and removes simultaneous duplicates");
                string second = (string)Call(reader, "MeasureChordsAndLyricsText", 4);
                Check(second.Contains("Nashville tonic: G major") && second.Contains("No supplied lyrics"),
                    "measure view follows written major key change and reports absent lyrics");
                string third = (string)Call(reader, "MeasureChordsAndLyricsText", 5);
                Check(third.Contains("No printed chord names") &&
                    third.Contains("Most recent supplied chord before this measure: G") &&
                    third.Contains("The source does not repeat it here"),
                    "measure with no chord gives only labelled prior context");
                Set(reader, "beatChart", numberChart);
                Call(reader, "RebuildMeasureChoices", 0);
                Call(reader, "GoToGlobalPosition", 1, false);
                string countRow = ((StableScoreList)Get(reader, "eventList")).SelectedItem.ToString();
                string countAnswer = (string)Call(reader, "ShortPositionForDisplay", 1);
                var visiblePositions=(System.Collections.Generic.List<int>)Get(reader,"visiblePositionIndexes");
                Check(!visiblePositions.Contains(1) && (int)Call(reader,"SelectedGlobalIndex")!=1 &&
                    numberChart.Beats[1].Beat==2 && !countRow.Contains("Hold ") &&
                    !countAnswer.Contains("Hold ") && !countAnswer.Contains("Chord:") && !countAnswer.Contains("Printed chord:"),
                    "The unchanged count keeps its timing without an extra native score row or synthetic chord speech");
                string numbered = (string)Call(reader, "MeasureChordsAndLyricsText", 0);
                Check(numbered.Contains("Printed chord: 1.") &&
                    !numbered.Contains("Nashville number unavailable") &&
                    numbered.Contains("Inferred practice measure") &&
                    numbered.Split(new[] { "Printed chord: 1." }, StringSplitOptions.None).Length == 2,
                    "numbered source reads once per inferred measure with timing notice");
                Set(reader, "beatChart", chart);

                string source = Path.Combine(folder, "source.musicxml");
                File.WriteAllText(source, "test source for isolated practice state");
                Set(reader, "currentPath", source);
                Set(reader, "practiceStorageOverride", folder);
                Call(reader, "SavePracticePosition");
                using (var restored = ReaderProbeSetup.Create())
                {
                    Set(restored, "beatChart", chart);
                    Set(restored, "currentPath", source);
                    Set(restored, "practiceStorageOverride", folder);
                    Call(restored, "RestorePracticePosition");
                    Check((int)Get(restored, "nashvilleChoice") == 1,
                        "Reader Nashville choice survives saved practice state and reopen");
                }
                string savedPath = Path.Combine(folder, "number-reading.txt");
                File.WriteAllText(savedPath, SavedReadingStore.Encode("Number reading",
                    new SavedReadingData { Chart = chart, NashvilleChoice = 1,
                        SourceExtension = ".musicxml", SourcePath = source }));
                using (var reopenedReader = ReaderProbeSetup.Create())
                {
                    reopenedReader.OpenPath(savedPath);
                    Check((int)Get(reopenedReader, "nashvilleChoice") == 1 &&
                        ((string)Call(reopenedReader, "MeasureChordsAndLyricsText", 0)).Contains("Nashville 1"),
                        "saved Text reading reopens with its Nashville choice");
                    reopenedReader.Show();
                    Application.DoEvents();
                    Check((int)Call(reopenedReader, "SelectedGlobalIndex") >= 0,
                        "reopened reading selects a current measure for the dialog");
                    bool completeDialog = false, escapeHandled = false, shortcutHandled = false;
                    string dialogFailure = null;
                    DateTime deadline = DateTime.UtcNow.AddSeconds(3);
                    using (var inspect = new Timer { Interval = 25 })
                    {
                        inspect.Tick += delegate {
                            var modal = Application.OpenForms.Cast<Form>().FirstOrDefault(form =>
                                form.Text == "Measure chords and lyrics");
                            if (modal == null) return;
                            try
                            {
                                var box = modal.Controls.OfType<TextBox>().Single();
                                if (!box.Focused && DateTime.UtcNow < deadline) return;
                                completeDialog = modal.AccessibleName == "Measure chords and lyrics" &&
                                    box.AccessibleName == "Printed chords and supplied lyrics for the selected measure" &&
                                    box.ReadOnly && box.Multiline && box.Focused &&
                                    box.Text.Contains("beat 1: Printed chord: C (Nashville 1). Supplied lyrics: first") &&
                                    box.Text.Contains("beat 3: Printed chord: G/B (Nashville 5/7). Supplied lyrics: third");
                                object[] keys = { new Message(), Keys.Escape };
                                escapeHandled = (bool)typeof(EscapeDialog).GetMethod("ProcessCmdKey", Hidden)
                                    .Invoke(modal, keys);
                            }
                            catch (Exception error) { dialogFailure = error.ToString(); }
                            finally { if (!modal.IsDisposed) modal.Close(); }
                        };
                        inspect.Start();
                        object[] shortcut = {
                            Message.Create(reopenedReader.Handle, 0x100, new IntPtr((int)Keys.Y), IntPtr.Zero),
                            Keys.Control | Keys.Alt | Keys.Y
                        };
                        shortcutHandled = (bool)reopenedReader.GetType()
                            .GetMethod("ProcessCmdKey", Hidden).Invoke(reopenedReader, shortcut);
                        inspect.Stop();
                    }
                    Check(dialogFailure == null && shortcutHandled && completeDialog && escapeHandled,
                        "Ctrl+Alt+Y dialog focuses complete read-only measure text; Escape closes it");
                }
                var legacy = BeatChart.FromMeasures("Older saved reading", new[] {
                    new ChordMeasure { ChordName = "C", SourceNote = "Written instruction: hold the last note if marked." },
                    new ChordMeasure { ChordName = "C" }
                });
                legacy.ChordLyricCueVersion = 1;
                legacy.Beats[1].SpokenText = "Bar 1, beat 2: Hold C.";
                legacy.Beats[1].Detail = legacy.Beats[1].SpokenText + " Written instruction: hold the last note if marked.";
                legacy.Beats[4].SpokenText = "Bar 2, beat 1: Keep C.";
                legacy.Beats[4].Detail = legacy.Beats[4].SpokenText;
                string legacyPath = Path.Combine(folder, "older-number-reading.txt");
                File.WriteAllText(legacyPath, SavedReadingStore.Encode("Older number reading",
                    new SavedReadingData { Chart = legacy, SourceExtension = ".txt" }));
                using (var restoredLegacy = ReaderProbeSetup.Create())
                {
                    restoredLegacy.OpenPath(legacyPath);
                    var corrected = (BeatChart)Get(restoredLegacy, "beatChart");
                    Check(corrected.Beats[1].SpokenText == "Bar 1, beat 2." &&
                        corrected.Beats[4].SpokenText == "Bar 2, beat 1: Printed chord C." &&
                        corrected.Beats[1].Detail.Contains("hold the last note if marked"),
                        "older saved chord speech is corrected without deleting written instructions");
                }
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine("FAIL: " + error);
            return 1;
        }
    }
}
