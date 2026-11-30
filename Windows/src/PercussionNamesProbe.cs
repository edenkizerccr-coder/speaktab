using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

// Lasting regression for named unpitched percussion in the native reader.
// The four-bar score is an original synthetic fixture, not a song transcription.
class PercussionNamesProbe
{
    static readonly BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly string[] Names = { "Bass drum", "Snare drum", "Closed hi-hat", "Open hi-hat" };
    static readonly int[] DrumMidiKeys = { 36, 38, 42, 46 };
    static void Check(bool good, string message) { if (!good) throw new Exception(message); Console.WriteLine("PASS: " + message); }
    static object Get(object target, string name) { return target.GetType().GetField(name, F).GetValue(target); }
    static object Call(object target, string name, params object[] args) { return target.GetType().GetMethod(name, F).Invoke(target, args); }
    static bool Command(ReaderForm reader, Keys key)
    {
        Message message = Message.Create(reader.Handle, 0x100, new IntPtr((int)(key & System.Windows.Forms.Keys.KeyCode)), IntPtr.Zero);
        return (bool)Call(reader, "ProcessCmdKey", message, key);
    }
    static string Snapshot(BeatChart chart)
    {
        return SavedReadingStore.Encode("Original percussion report", new SavedReadingData { Chart = chart, SourceText = chart.SourceText, SourceExtension = ".musicxml" });
    }
    static bool NoFalsePitches(string text)
    {
        return !Regex.IsMatch(text, @"\b(?:C2|D2|F\s*sharp2|B\s*flat2)\b", RegexOptions.IgnoreCase) &&
            !Regex.IsMatch(text, @"\b(?:String\s+[1-6]|fret|Suggested fingering)\b", RegexOptions.IgnoreCase);
    }
    static void Open(ReaderForm reader, string path)
    {
        reader.OpenPath(path); DateTime until = DateTime.UtcNow.AddSeconds(30);
        while ((bool)Get(reader, "loadingFile") && DateTime.UtcNow < until) { Application.DoEvents(); Thread.Sleep(10); }
        Check(!(bool)Get(reader, "loadingFile"), "Percussion fixture/saved reading finishes opening");
    }
    static void CheckChart(BeatChart chart, string label)
    {
        Check(chart != null && chart.Beats.Count == 31 && chart.Beats.Select(b => b.Bar).Distinct().Count() == 4, label + " retains all31 positions across four written bars");
        var notes = chart.Beats.SelectMany(b => b.PlaybackNotes).ToArray();
        Check(notes.Length == 45 && notes.All(n => n.IsPercussion && n.StringIndex == -1), label + " retains all45 unpitched attacks and no guitar string assignments");
        Check(notes.Count(n => n.Midi == 36) == 8 && notes.Count(n => n.Midi == 38) == 7 && notes.Count(n => n.Midi == 42) == 28 && notes.Count(n => n.Midi == 46) == 2, label + " preserves exact drum MIDI keys and repeated-attack counts");
        Check(notes.All(n => Math.Abs(n.Duration - .5) < .000001) && Math.Abs(chart.PlaybackEndQuarter - 16) < .000001 && chart.PlaybackTempos.Any(t => Math.Abs(t.Bpm - 100) < .000001), label + " preserves written note lengths, endpoint and tempo");
        Check(chart.Beats.Any(b => Math.Abs(b.PlaybackQuarter) < .000001 && b.PlaybackNotes.Any(n => n.Midi == 36) && b.PlaybackNotes.Any(n => n.Midi == 42)), label + " retains the simultaneous opening kick and hi-hat");
        Check(chart.Beats.Any(b => Math.Abs(b.PlaybackQuarter - 11) < .000001 && b.PlaybackNotes.Count == 0 && b.PlaybackRests.Any(r => Math.Abs(r.Duration - 1) < .000001)), label + " retains the explicit bar3 beat4 rest");
        for (int i = 0; i < Names.Length; i++)
            Check(notes.Where(n => n.Midi == DrumMidiKeys[i]).All(n => n.UnpitchedName == Names[i]), label + " retains supplied name " + Names[i]);
    }
    static void CheckReader(ReaderForm reader, string label)
    {
        var chart = (BeatChart)Get(reader, "beatChart"); CheckChart(chart, label);
        string before = Snapshot(chart);
        var list = (StableScoreList)Get(reader, "eventList");
        string rows = String.Join("\n", list.Items.Cast<object>().Select(x => x.ToString()));
        Check(Names.All(n => rows.Contains(n)), label + " native score rows name all four written percussion instruments");
        Check(NoFalsePitches(rows), label + " native rows do not turn drum MIDI keys into pitches or guitar strings");
        reader.Show(); Application.DoEvents();
        for (int i = 0; i < Names.Length; i++)
        {
            int key = DrumMidiKeys[i]; int position = chart.Beats.FindIndex(b => b.PlaybackNotes.Any(n => n.Midi == key));
            Call(reader, "GoToGlobalPosition", position, false); list.Focus(); Application.DoEvents();
            string description = (string)Call(reader, "ShortPositionForDisplay", position);
            Check(description.Contains(Names[i]) && NoFalsePitches(description), label + " arrow-position description names " + Names[i] + " without a false pitched label");
            Check(Command(reader, System.Windows.Forms.Keys.F3), label + " F3 dispatches at " + Names[i]);
            string full = ((TextBox)Get(reader, "detailBox")).Text;
            Check(full.Contains(Names[i]) && NoFalsePitches(full), label + " full explanation names " + Names[i] + " without false pitches or guitar labels");
        }
        string opening = (string)Call(reader, "FullBeatDescription", 0);
        Check(opening.Contains("Bass drum") && opening.Contains("Closed hi-hat"), label + " simultaneous full explanation includes both supplied drum names");
        int rest = chart.Beats.FindIndex(b => b.PlaybackRests.Count > 0);
        Check(((string)Call(reader, "FullBeatDescription", rest)).IndexOf("rest", StringComparison.OrdinalIgnoreCase) >= 0, label + " written drum rest remains readable");
        Check(Snapshot(chart) == before, label + " display leaves every note, drum name, timing, tempo and source field byte-identical");
    }
    [STAThread] static int Main()
    {
        try
        {
            var named = new PlaybackNote { Midi = 36, IsPercussion = true, UnpitchedName = "Bass drum", WrittenMidi = 60, WrittenPitchName = "C4" };
            Check(StaffNotation.WrittenPitch(named) == "Bass drum" && StaffNotation.WrittenPitch(named, true) == "Bass drum", "Supplied unpitched name overrides unrelated GM-key pitch and sounding-pitch labels");
            var unnamed = new PlaybackNote { Midi = 38, IsPercussion = true, WrittenMidi = 60, WrittenPitchName = "C4" };
            Check(StaffNotation.WrittenPitch(unnamed) == "Unpitched percussion" && StaffNotation.WrittenPitch(unnamed, true) == "Unpitched percussion", "Unlabelled percussion stays explicitly unpitched rather than acquiring D2 or C4");
            unnamed.UnpitchedName = " "; Check(StaffNotation.WrittenPitch(unnamed, true) == "Unpitched percussion", "Blank supplied percussion names use the unpitched fallback");
            var violin = new PlaybackNote { Midi = 69, WrittenMidi = 69, WrittenPitchName = "A4", SourceInstrumentName = "Violin" };
            Check(StaffNotation.WrittenPitch(violin) == "A4" && StaffNotation.WrittenPitch(violin, true) == "A4", "Pitched violin keeps its written pitch");
            var timpani = new PlaybackNote { Midi = 60, WrittenMidi = 62, WrittenPitchName = "D4", SourceInstrumentName = "Timpani" };
            Check(StaffNotation.WrittenPitch(timpani) == "D4" && StaffNotation.WrittenPitch(timpani, true) == "D4 (sounds C4)", "Pitched timpani control retains both written and distinct sounding pitches");
            string fixture = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "fixtures", "original-drum-kit-practice.musicxml"));
            byte[] original = File.ReadAllBytes(fixture);
            string folder = Path.GetFullPath(Path.Combine("work", "percussion-names-" + Guid.NewGuid().ToString("N"))); Directory.CreateDirectory(folder);
            string source = Path.Combine(folder, "drum-original.musicxml"); File.WriteAllBytes(source, original); string saved;
            using (var reader = ReaderProbeSetup.Create())
            {
                Open(reader, source); CheckReader(reader, "Fresh drum reading");
                Call(reader, "SaveCurrentWorkspace", (object)null); saved = (string)Get(reader, "lastSavedPath");
                Check(!String.IsNullOrWhiteSpace(saved) && File.Exists(saved), "Explicit save creates a reopenable percussion reading");
            }
            File.Delete(source); string savedBytes = File.ReadAllText(saved);
            using (var reader = ReaderProbeSetup.Create()) { Open(reader, saved); CheckReader(reader, "Saved drum reading"); }
            Check(File.ReadAllText(saved) == savedBytes && File.ReadAllBytes(fixture).SequenceEqual(original), "Display/reopen leaves original fixture and saved-reading bytes unchanged");
            Console.WriteLine("Percussion name checks passed. Physical audio and screen-reader speech remain separate listening checks."); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
