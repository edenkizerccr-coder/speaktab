using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

// The real publisher PDF is supplied privately through an environment variable.
// No song title, lyric, or arrangement is stored in the source handoff.
class PdfNashvilleChoiceProbe
{
    private const BindingFlags PrivateStatic = BindingFlags.Static | BindingFlags.NonPublic;
    private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
    private const int WmCommand = 0x111, WmClose = 0x10, IdYes = 6, IdNo = 7;
    private delegate bool EnumWindow(IntPtr window, IntPtr parameter);
    [DllImport("user32.dll")] private static extern bool EnumThreadWindows(uint thread, EnumWindow callback, IntPtr parameter);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr window, StringBuilder text, int length);
    [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();

    private static void Check(bool valid, string description)
    {
        if (!valid) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }

    private static object Read(string path)
    {
        return typeof(ReaderForm).GetMethod("ReadFilePart", PrivateStatic)
            .Invoke(null, new object[] { path, 0 });
    }

    private static T Field<T>(object value, string name)
    {
        return (T)value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .GetValue(value);
    }

    private static IEnumerable<Control> AllControls(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (Control descendant in AllControls(child)) yield return descendant;
        }
    }

    private static void CheckOtherPdf(string relativePath)
    {
        string path = Path.Combine(Directory.GetCurrentDirectory(), relativePath);
        Check(File.Exists(path), "public regression PDF fixture is available");
        object result = Read(path);
        BeatChart chart = Field<BeatChart>(result, "Chart");
        Check(chart != null && chart.Beats.Count > 0 && Field<BeatChart>(result, "PdfAlternativeChart") == null,
            "ordinary PDF keeps its existing import route without a Nashville choice");
    }

    private static void CheckPdfChoice(ReaderForm reader, string path, object result,
        BeatChart expected, bool chooseNumbers)
    {
        bool sawChoice = false, sawUnexpectedPicker = false;
        DateTime deadline = DateTime.UtcNow.AddSeconds(5);
        using (var timer = new Timer { Interval = 25 })
        {
            timer.Tick += delegate
            {
                EnumThreadWindows(GetCurrentThreadId(), delegate(IntPtr window, IntPtr ignored)
                {
                    var caption = new StringBuilder(100);
                    GetWindowText(window, caption, caption.Capacity);
                    if (caption.ToString() == "Choose PDF reading")
                    {
                        sawChoice = true;
                        PostMessage(window, WmCommand, new IntPtr(chooseNumbers ? IdYes : IdNo), IntPtr.Zero);
                    }
                    else if (caption.ToString() == "Open")
                    {
                        sawUnexpectedPicker = true;
                        PostMessage(window, WmClose, IntPtr.Zero, IntPtr.Zero);
                    }
                    else if (DateTime.UtcNow > deadline && window != reader.Handle)
                        PostMessage(window, WmClose, IntPtr.Zero, IntPtr.Zero);
                    return true;
                }, IntPtr.Zero);
            };
            timer.Start();
            typeof(ReaderForm).GetMethod("FinishOpenPath", PrivateInstance)
                .Invoke(reader, new object[] { path, result });
            timer.Stop();
        }
        Check(sawChoice && !sawUnexpectedPicker,
            "the PDF offers a Nashville-versus-TAB choice and does not open the common picker");
        BeatChart opened = (BeatChart)typeof(ReaderForm).GetField("beatChart", PrivateInstance).GetValue(reader);
        Check(opened != null && opened.Beats.Count == expected.Beats.Count &&
            (!chooseNumbers || opened.Beats.Where(beat => beat.Beat == 1).All(beat => beat.ChordName.StartsWith("1") ||
                beat.ChordName.StartsWith("2") || beat.ChordName.StartsWith("3") ||
                beat.ChordName.StartsWith("4") || beat.ChordName.StartsWith("5") ||
                beat.ChordName.StartsWith("6") || beat.ChordName.StartsWith("7") ||
                beat.ChordName.StartsWith("b") || beat.ChordName.StartsWith("#"))),
            chooseNumbers ? "the chosen PDF reading uses the complete printed number-chart section" :
                "the alternate PDF choice retains the selectable string/fret reading");
        if (chooseNumbers)
        {
            typeof(ReaderForm).GetMethod("GoToGlobalPosition", PrivateInstance)
                .Invoke(reader, new object[] { 1, false });
            var list = Field<StableScoreList>(reader, "eventList");
            string row = list.SelectedItem.ToString();
            string answer = (string)typeof(ReaderForm).GetMethod("ShortPositionForDisplay", PrivateInstance)
                .Invoke(reader, new object[] { 1 });
            Check(!Field<System.Collections.Generic.List<int>>(reader,"visiblePositionIndexes").Contains(1) &&
                opened.Beats[1].Beat==2 && !row.Contains("Hold ") &&
                !answer.Contains("Hold ") && !answer.Contains("Chord:"),
                "The unchanged PDF count retains its timing without an empty navigation row or synthetic hold");
        }
    }

    private static void CheckRecoveryRoute(ReaderForm reader)
    {
        bool sawRecovery = false, sawSheetReader = false, sawUnexpectedPicker = false;
        DateTime deadline = DateTime.UtcNow.AddSeconds(5);
        using (var timer = new Timer { Interval = 25 })
        {
            timer.Tick += delegate
            {
                var recovery = Application.OpenForms.OfType<ImportRecoveryForm>().FirstOrDefault();
                if (recovery != null && !sawRecovery)
                {
                    sawRecovery = true;
                    var action = AllControls(recovery).OfType<Button>()
                        .Single(button => button.Text.Replace("&", "") == "Read printed sheet locally");
                    action.PerformClick();
                }
                var sheet = Application.OpenForms.OfType<SheetMusicReaderForm>().FirstOrDefault();
                if (sheet != null)
                {
                    sawSheetReader = true;
                    sheet.Close();
                    timer.Stop();
                }
                EnumThreadWindows(GetCurrentThreadId(), delegate(IntPtr window, IntPtr ignored)
                {
                    var caption = new StringBuilder(100);
                    GetWindowText(window, caption, caption.Capacity);
                    if (caption.ToString() == "Open")
                    {
                        sawUnexpectedPicker = true;
                        PostMessage(window, WmClose, IntPtr.Zero, IntPtr.Zero);
                    }
                    return true;
                }, IntPtr.Zero);
                if (DateTime.UtcNow > deadline)
                {
                    timer.Stop();
                    foreach (Form form in Application.OpenForms.Cast<Form>().Where(form => form != reader).ToArray())
                        form.Close();
                }
            };
            timer.Start();
            typeof(ReaderForm).GetMethod("OfferImportRecovery", PrivateInstance)
                .Invoke(reader, new object[] { null, "No verified music positions.", true });
            while (timer.Enabled && DateTime.UtcNow < deadline)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
            }
            timer.Stop();
        }
        Check(sawRecovery && sawSheetReader && !sawUnexpectedPicker,
            "Read printed sheet locally opens the local recognizer, not the common picker");
    }

    private static void CheckTextOnlyReader()
    {
        string path = Path.Combine(Path.GetTempPath(), "speaktab-text-only-" + Guid.NewGuid().ToString("N") + ".txt");
        const string words = "First supplied line\nSecond supplied line";
        File.WriteAllText(path, words, new UTF8Encoding(false));
        try
        {
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.OpenPath(path);
                var source = (TextBox)typeof(ReaderForm).GetField("sourceBox", PrivateInstance).GetValue(reader);
                var status = (TextBox)typeof(ReaderForm).GetField("statusBox", PrivateInstance).GetValue(reader);
                var chart = (BeatChart)typeof(ReaderForm).GetField("beatChart", PrivateInstance).GetValue(reader);
                int positions = (int)typeof(ReaderForm).GetMethod("PositionCount", PrivateInstance).Invoke(reader, null);
                Check(source.ReadOnly && source.Text.Replace("\r\n", "\n") == words &&
                    source.AccessibleName == "Text only, read only" && chart == null && positions == 0 &&
                    status.Text.Contains("No chord, fret, or measure positions were found"),
                    "lyrics-only TXT remains exact read-only text with no invented music positions");
                string question = (string)typeof(ReaderForm).GetMethod("BuildMainChatPrompt", PrivateInstance)
                    .Invoke(reader, new object[] { "What is the first line of the song?", false });
                Check(question.Contains(source.Text) && question.Contains("no verified chords, notes, beats, or measures"),
                    "written questions receive the opened text-only source without invented measures");
            }
        }
        finally { File.Delete(path); }
    }

    [STAThread]
    static int Main()
    {
        try
        {
            string path = Environment.GetEnvironmentVariable("SPEAKTAB_PRIVATE_NASHVILLE_PDF");
            Check(!String.IsNullOrWhiteSpace(path) && File.Exists(path),
                "private original publisher PDF is available outside source fixtures");
            object result = Read(path);
            Check(String.IsNullOrEmpty(Field<string>(result, "Error")), "private PDF imports without an error");
            BeatChart chart = Field<BeatChart>(result, "Chart");
            BeatChart alternative = Field<BeatChart>(result, "PdfAlternativeChart");
            Check(chart != null && alternative != null && alternative.Beats.Count > 0,
                "publisher PDF keeps both the number chart and possible selectable TAB");
            var positions = chart.Beats.Where(beat => beat.Beat == 1).ToArray();
            Check(positions.Length == 117 && positions.Count(beat => !String.IsNullOrWhiteSpace(beat.LyricCue)) == 114 &&
                positions.All(beat => System.Text.RegularExpressions.Regex.IsMatch(beat.ChordName, @"^[b#]?[1-7]")),
                "all 117 printed number positions and 114 supplied lyric cues survive");
            Check(chart.Beats.Where(beat => beat.Beat > 1).All(beat =>
                !beat.SpokenText.Contains("Hold ") && !beat.Detail.Contains("Hold ") &&
                !beat.SpokenText.Contains("Chord ")),
                "publisher PDF does not invent a held chord on unchanged practice beats");
            Check(chart.TimingIsInferred && chart.SourceText.IndexOf("NASHVILLE NUMBER CHART", StringComparison.OrdinalIgnoreCase) >= 0 &&
                chart.ImportNotice.Contains("Other editions in the PDF were kept separate"),
                "number chart reports inferred timing and keeps other PDF editions separate");
            CheckOtherPdf(Path.Combine("fixtures", "practice-tab.pdf"));
            CheckOtherPdf(Path.Combine("fixtures", "original-diagram-lyric-chart.pdf"));
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.Show();
                CheckPdfChoice(reader, path, result, chart, true);
                CheckPdfChoice(reader, path, result, alternative, false);
                CheckRecoveryRoute(reader);
            }
            CheckTextOnlyReader();
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
    }
}
