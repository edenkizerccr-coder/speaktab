using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

// The source still records why a fingering was suggested. Repeated reader
// headings need only name the fingering; tuning is available on demand.
class QuietTuningHeadingProbe
{
    static readonly BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic;
    const string Source = "Quiet tuning heading fixture\nVerse:\nBefore [D]these words [G]and keep them [D]whole\n";
    static object Get(object reader, string field) { return reader.GetType().GetField(field, F).GetValue(reader); }
    static object Call(object reader, string method, params object[] args) { return reader.GetType().GetMethod(method, F).Invoke(reader, args); }
    static void Check(bool ok, string message) { if (!ok) throw new Exception(message); Console.WriteLine("PASS: " + message); }
    static bool HasRepeatedHeading(string text) { return text.IndexOf("standard-tuning", StringComparison.OrdinalIgnoreCase) >= 0; }
    static string Snapshot(BeatChart chart)
    {
        return SavedReadingStore.Encode("Unchanged test report", new SavedReadingData { Chart = chart, SourceText = chart.SourceText, SourceExtension = ".txt" });
    }
    static bool Command(ReaderForm reader, Keys key)
    {
        Message message = Message.Create(reader.Handle, 0x100, new IntPtr((int)(key & Keys.KeyCode)), IntPtr.Zero);
        return (bool)Call(reader, "ProcessCmdKey", message, key);
    }
    static void CheckReader(ReaderForm reader, string label)
    {
        BeatChart chart = (BeatChart)Get(reader, "beatChart");
        Check(chart != null && chart.Beats.Count == 12, label + " retains all three chords and twelve practice positions");
        Check(chart.Beats[0].Detail.Contains("Suggested standard-tuning fingering:"), label + " retains the original stored fingering label for legacy compatibility");
        string before = Snapshot(chart);
        foreach (int index in new[] { 0, 1, 4, 5, 8, 11 })
        {
            string full = (string)Call(reader, "FullBeatDescription", index);
            Check(full.Contains("Suggested fingering:") && !HasRepeatedHeading(full), label + " full explanation uses the shorter heading at position " + index);
            for (int stringIndex = 0; stringIndex < chart.Beats[index].Frets.Length; stringIndex++)
            {
                int fret = chart.Beats[index].Frets[stringIndex];
                string expected = "String " + (stringIndex + 1) + (fret < 0 ? ", muted" : ", fret " + fret);
                Check(full.Contains(expected), label + " retains exact " + expected + " at position " + index);
            }
            Check(full.Contains("Before these words and keep them whole"), label + " full explanation retains the complete lyric line at position " + index);
        }
        var rows = (StableScoreList)Get(reader, "eventList");
        Check(rows.Items.Cast<object>().All(row => !HasRepeatedHeading(row.ToString())), label + " native score rows omit the repeated tuning heading");
        Check(((string)Call(reader, "ShortPositionForDisplay", 0)).Contains("Lyrics: these words") &&
              !((string)Call(reader, "ShortPositionForDisplay", 0)).Contains("Before these words"), label + " retains the working chord-linked lyric cue");
        reader.Show(); Application.DoEvents();
        foreach (int index in new[] { 0, 4, 8 })
        {
            Call(reader, "GoToGlobalPosition", index, false);
            Check(Command(reader, Keys.F3), label + " F3 is dispatched at position " + index);
            string full = ((TextBox)Get(reader, "detailBox")).Text;
            Check(full.Contains("Suggested fingering:") && !HasRepeatedHeading(full) && full.Contains("Before these words and keep them whole"), label + " F3 retains notes and lyrics without repeating tuning at position " + index);
        }
        Check(Snapshot(chart) == before, label + " formatting leaves every stored chord, fret, lyric, cue, timing and source field unchanged");
    }
    [STAThread]
    static int Main()
    {
        try
        {
            string folder = Path.GetFullPath(Path.Combine("work", "quiet-tuning-heading-" + Guid.NewGuid().ToString("N")));
            Directory.CreateDirectory(folder);
            string sourcePath = Path.Combine(folder, "source.txt"); File.WriteAllText(sourcePath, Source);
            string savedPath = Path.Combine(folder, "legacy-accessible-reading.txt");
            using (ReaderForm reader = ReaderProbeSetup.Create())
            {
                reader.OpenPath(sourcePath);
                CheckReader(reader, "Fresh chord guide");
                BeatChart chart = (BeatChart)Get(reader, "beatChart");
                File.WriteAllText(savedPath, Snapshot(chart));
            }
            string savedBytes = File.ReadAllText(savedPath);
            File.Delete(sourcePath);
            using (ReaderForm reader = ReaderProbeSetup.Create())
            {
                reader.OpenPath(savedPath);
                CheckReader(reader, "Saved legacy-label guide");
                BeatChart chart = (BeatChart)Get(reader, "beatChart");
                chart.TuningIsSupplied = true;
                chart.TuningProvenanceRecorded = true;
                chart.OpenMidiNotes = new[] { 62, 59, 55, 50, 43, 38 };
                string before = Snapshot(chart);
                string tuning = (string)Call(reader, "ImportedTuningDescription");
                string information = (string)Call(reader, "ScoreInformationDescription");
                Check(tuning.Contains("String 1: D 4") && tuning.Contains("String 5: G 2") && tuning.Contains("String 6: D 2"), "On-demand imported tuning still reports all supplied string pitches");
                Check(information.Contains(tuning) && information.Contains("Score information"), "On-demand score information retains the imported tuning description");
                Check(Snapshot(chart) == before, "On-demand tuning and information leave music and metadata unchanged");
            }
            Check(File.ReadAllText(savedPath) == savedBytes, "Opening and displaying a saved reading does not rewrite its stored source or fingering data");
            Console.WriteLine("Quiet tuning-heading checks passed. Physical screen-reader speech remains a separate user test.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
