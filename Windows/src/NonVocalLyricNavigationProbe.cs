using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

// Focused local regression: import actual MusicXML files for piano and guitar,
// then inspect the native row selected by ordinary score navigation.
internal static class NonVocalLyricNavigationProbe
{
    private static readonly BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;

    private static object Get(object target, string name)
    {
        return target.GetType().GetField(name, Fields).GetValue(target);
    }

    private static object Call(object target, string name, params object[] arguments)
    {
        return target.GetType().GetMethod(name, Fields).Invoke(target, arguments);
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    private static bool Command(ReaderForm reader, Keys key)
    {
        Message message = Message.Create(reader.Handle, 0x100,
            new IntPtr((int)(key & Keys.KeyCode)), IntPtr.Zero);
        return (bool)Call(reader, "ProcessCmdKey", message, key);
    }

    private static string Note(string pitch, int octave, int duration,
        string staff, string voice, string words, string technical)
    {
        return "<note><pitch><step>" + pitch + "</step><octave>" + octave +
            "</octave></pitch><duration>" + duration + "</duration><voice>" +
            voice + "</voice><type>" + (duration == 2 ? "half" : "quarter") +
            "</type><staff>" + staff + "</staff>" + technical +
            (words.Length == 0 ? "" : "<lyric number='1'><syllabic>single</syllabic><text>" +
                words + "</text></lyric>") + "</note>";
    }

    private static string Score(string part, string attributes, string first,
        string second, string third, string fourth, string bassFirst, string bassSecond)
    {
        string piano = part == "Piano" ?
            "<backup><duration>2</duration></backup>" + bassFirst : "";
        string pianoSecond = part == "Piano" ?
            "<backup><duration>2</duration></backup>" + bassSecond : "";
        return "<score-partwise version='4.0'><part-list><score-part id='P1'>" +
            "<part-name>" + part + "</part-name><score-instrument id='I1'>" +
            "<instrument-name>" + part + "</instrument-name></score-instrument>" +
            "</score-part></part-list><part id='P1'><measure number='1'>" +
            attributes + first + second + piano + "</measure><measure number='2'>" +
            third + fourth + pianoSecond + "</measure></part></score-partwise>";
    }

    private static string PianoScore()
    {
        string attributes = "<attributes><divisions>1</divisions><time><beats>2</beats>" +
            "<beat-type>4</beat-type></time><staves>2</staves><clef number='1'>" +
            "<sign>G</sign><line>2</line></clef><clef number='2'><sign>F</sign>" +
            "<line>4</line></clef></attributes>";
        return Score("Piano", attributes,
            Note("C", 5, 1, "1", "1", "Soft", ""),
            Note("D", 5, 1, "1", "1", "", ""),
            Note("E", 5, 1, "1", "1", "Again", ""),
            Note("F", 5, 1, "1", "1", "", ""),
            Note("C", 3, 2, "2", "2", "", ""),
            Note("C", 3, 2, "2", "2", "", ""));
    }

    private static string GuitarNote(string pitch, int octave, int fret, string words)
    {
        string technical = "<notations><technical><string>1</string><fret>" + fret +
            "</fret></technical></notations>";
        return Note(pitch, octave, 1, "1", "1", words, technical);
    }

    private static string GuitarScore()
    {
        string attributes = "<attributes><divisions>1</divisions><time><beats>2</beats>" +
            "<beat-type>4</beat-type></time><clef><sign>G</sign><line>2</line>" +
            "</clef></attributes>";
        return Score("Acoustic Guitar", attributes,
            GuitarNote("E", 4, 0, "Pluck"),
            GuitarNote("F", 4, 1, ""),
            GuitarNote("G", 4, 3, "Return"),
            GuitarNote("A", 4, 5, ""), "", "");
    }

    private static void CheckScore(string path, string name, string first,
        string followingMeasure, bool guitar)
    {
        byte[] original = File.ReadAllBytes(path);
        BeatChart chart;
        string error;
        Check(MusicXmlLoader.TryImport(path, out chart, out error),
            name + " MusicXML imports: " + error);
        Check(chart.SelectedPartName == name && chart.Beats.Count == 4 &&
            chart.Beats[0].LyricCue == first && chart.Beats[1].LyricCue.Length == 0 &&
            chart.Beats[2].LyricCue == followingMeasure && !chart.Beats[0].LyricIsVocal,
            name + " retains note-aligned nonvocal lyric text across measures");
        Check(chart.Beats[0].PlaybackNotes.Count > 0 &&
            chart.Beats[2].PlaybackNotes.Count > 0 &&
            (guitar ? chart.Beats.SelectMany(b => b.PlaybackNotes).All(n => n.StringIndex == 0) :
                chart.Beats.SelectMany(b => b.PlaybackNotes)
                    .Select(n => n.SourceStaff).Distinct().Count() == 2),
            name + " retains supplied note and staff/string information");

        using (var reader = ReaderProbeSetup.Create())
        {
            Call(reader, "DisplayBeatChart", chart, path, false);
            reader.Show();
            Application.DoEvents();
            var list = (StableScoreList)Get(reader, "eventList");
            list.Focus();
            Application.DoEvents();
            Call(reader, "GoToGlobalPosition", 0, false);
            string selected = Convert.ToString(list.SelectedItem);
            Console.WriteLine(name + " opening selected row: " + selected);
            Check(selected.Contains("Text beneath notes:") && selected.Contains(first) &&
                selected.Contains(guitar ? "String 1" : "Staff 1"),
                name + " opening selected score row speaks its supplied text");
            Check(selected.IndexOf("Staff not supplied", StringComparison.OrdinalIgnoreCase) < 0,
                name + " opening selected row has no false missing-staff announcement");

            Check(Command(reader, Keys.Right) && (int)Call(reader, "SelectedGlobalIndex") == 1,
                name + " Right Arrow selects the next ordinary score position");
            selected = Convert.ToString(list.SelectedItem);
            Console.WriteLine(name + " unmarked selected row: " + selected);
            Check(selected.IndexOf(first, StringComparison.Ordinal) < 0 &&
                selected.IndexOf(followingMeasure, StringComparison.Ordinal) < 0,
                name + " unmarked note does not repeat an earlier or future lyric");

            Check(Command(reader, Keys.Right) && (int)Call(reader, "SelectedGlobalIndex") == 2,
                name + " Right Arrow crosses into the next measure");
            selected = Convert.ToString(list.SelectedItem);
            Console.WriteLine(name + " next-measure selected row: " + selected);
            Check(selected.Contains("Text beneath notes:") && selected.Contains(followingMeasure) &&
                selected.IndexOf(first, StringComparison.Ordinal) < 0,
                name + " next-measure selected row speaks only its current text");
            Call(reader, "FocusFullBeatDescription");
            string full = ((TextBox)Get(reader, "detailBox")).Text;
            Check(full.Contains(followingMeasure) && full.Contains("Text beneath notes:") &&
                full.IndexOf(first, StringComparison.Ordinal) < 0,
                name + " F3 keeps the full printed text available");
        }
        Check(original.SequenceEqual(File.ReadAllBytes(path)),
            name + " original MusicXML bytes remain unchanged");
    }

    [STAThread]
    private static int Main()
    {
        string folder = Path.Combine(Path.GetTempPath(),
            "SpeakTab54-NonVocalLyrics-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(folder);
            string piano = Path.Combine(folder, "piano.musicxml");
            string guitar = Path.Combine(folder, "guitar.musicxml");
            File.WriteAllText(piano, PianoScore());
            File.WriteAllText(guitar, GuitarScore());
            CheckScore(piano, "Piano", "Soft", "Again", false);
            CheckScore(guitar, "Acoustic Guitar", "Pluck", "Return", true);
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("FAIL: " + error.GetBaseException().Message);
            return 1;
        }
        finally
        {
            // Only these two exact temporary fixtures were created by this probe.
            foreach (string name in new[] { "piano.musicxml", "guitar.musicxml" })
            {
                string path = Path.Combine(folder, name);
                if (File.Exists(path)) File.Delete(path);
            }
            if (Directory.Exists(folder)) Directory.Delete(folder, false);
        }
    }
}
