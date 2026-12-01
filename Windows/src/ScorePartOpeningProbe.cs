using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class ScorePartOpeningProbe
{
    private static readonly BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;

    private static object Field(object target, string name)
    {
        return target.GetType().GetField(name, Fields).GetValue(target);
    }

    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }

    private static void WaitFor(ReaderForm reader, int partIndex)
    {
        DateTime end = DateTime.UtcNow.AddSeconds(20);
        while (DateTime.UtcNow < end)
        {
            Application.DoEvents();
            Thread.Sleep(10);
            var chart = (BeatChart)Field(reader, "beatChart");
            if (!(bool)Field(reader, "loadingFile") && chart != null &&
                chart.SelectedPartIndex == partIndex) return;
        }
        throw new Exception("The selected musical part did not finish opening.");
    }

    private static void CheckOpenedPart(string path)
    {
        byte[] original = File.ReadAllBytes(path);
        using (var reader = ReaderProbeSetup.Create())
        {
            reader.GetType().GetField("openingPartChoiceOverride", Fields)
                .SetValue(reader, new Func<string, string[], int?>((title, names) => 0));
            reader.Show();
            Application.DoEvents();
            reader.OpenPath(path);
            WaitFor(reader, 0);
            var chart = (BeatChart)Field(reader, "beatChart");
            Check(chart.AvailablePartNames.SequenceEqual(new[] { "Soprano", "Alto", "Tenor", "Bass" }),
                "The four SATB voices remain available in score order");
            Check(chart.SelectedPartName == "Soprano" &&
                chart.Beats.Any(beat => !String.IsNullOrWhiteSpace(beat.LyricCue)),
                "Selecting Soprano when opening " + Path.GetExtension(path) + " retains its lyrics");
            typeof(ReaderForm).GetMethod("ImportChosenStructuredPart", Fields)
                .Invoke(reader, new object[] { path, 3 });
            WaitFor(reader, 3);
            chart = (BeatChart)Field(reader, "beatChart");
            Check(chart.SelectedPartName == "Bass" &&
                chart.Beats.Any(beat => !String.IsNullOrWhiteSpace(beat.LyricCue)),
                "Manually selecting Bass loads its printed lyrics");
            reader.Close();
        }
        Check(original.SequenceEqual(File.ReadAllBytes(path)),
            "Opening choice does not edit the original " + Path.GetExtension(path) + " score");
    }

    private static string CreateCompressedScore(string folder, string source)
    {
        string path = Path.Combine(folder, "satb-practice.mxl");
        using (var archive = ZipFile.Open(path, ZipArchiveMode.Create))
        using (var input = File.OpenRead(source))
        using (var output = archive.CreateEntry("score.musicxml").Open())
            input.CopyTo(output);
        return path;
    }

    private static string CreateMuseScore(string folder)
    {
        string[] names = { "Soprano", "Alto", "Tenor", "Bass" };
        var score = new StringBuilder("<museScore version='4.0'><Score><Division>480</Division>");
        for (int i = 0; i < names.Length; i++)
            score.Append("<Part><Staff id='").Append(i + 1)
                .Append("'/><trackName>").Append(names[i])
                .Append("</trackName><Instrument><longName>").Append(names[i])
                .Append("</longName><instrumentId>voice.").Append(names[i].ToLowerInvariant())
                .Append("</instrumentId></Instrument></Part>");
        for (int i = 0; i < names.Length; i++)
            score.Append("<Staff id='").Append(i + 1)
                .Append("'><Measure><voice><TimeSig><sigN>4</sigN><sigD>4</sigD></TimeSig>")
                .Append("<Chord><durationType>whole</durationType><Lyrics><text>Sing</text></Lyrics>")
                .Append("<Note><pitch>").Append(72 - 5 * i)
                .Append("</pitch></Note></Chord></voice></Measure></Staff>");
        score.Append("</Score></museScore>");
        string path = Path.Combine(folder, "satb-practice.mscz");
        using (var archive = ZipFile.Open(path, ZipArchiveMode.Create))
        using (var output = new StreamWriter(archive.CreateEntry("score.mscx").Open()))
            output.Write(score.ToString());
        return path;
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            string samples = Environment.GetEnvironmentVariable("SPEAKTAB_SAMPLES");
            if (String.IsNullOrEmpty(samples))
                samples = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    "..", "Samples"));
            string satb = Path.Combine(samples, "06-SATB.musicxml");
            string single = Path.Combine(samples, "01-Piano.musicxml");
            Check(File.Exists(satb) && File.Exists(single),
                "The original SpeakTab practice scores are available");
            string folder = Path.Combine(Path.GetTempPath(),
                "SpeakTab-ScorePartOpening-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            string musicXml = CreateCompressedScore(folder, satb);
            string museScore = CreateMuseScore(folder);
            CheckOpenedPart(satb);
            CheckOpenedPart(musicXml);
            CheckOpenedPart(museScore);
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.Show();
                Application.DoEvents();
                reader.OpenPath(single);
                WaitFor(reader, 0);
                Check(((BeatChart)Field(reader, "beatChart")).SelectedPartName == "Piano",
                    "A one-part piano score opens directly");
                reader.Close();
            }
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.OpenPath(musicXml);
                Check(((BeatChart)Field(reader, "beatChart")).SelectedPartIndex == 0,
                    "Headless import keeps its default and does not display a modal part choice");
            }

            Type type = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.ScorePartChoiceForm", true);
            using (var dialog = (Form)Activator.CreateInstance(type, new object[] {
                "SATB practice", new[] { "Soprano", "Alto", "Tenor", "Bass" },
                "Soprano", 0, false }))
            {
                var list = dialog.Controls.OfType<ListBox>().Single();
                var heading = dialog.Controls.OfType<Label>().Single();
                Check(dialog.AccessibleName == "Choose musical part" &&
                    list.AccessibleName == "Musical parts in the score" &&
                    list.Items.Count == 4 && list.SelectedIndex == 0 &&
                    dialog.Text.Contains("SATB practice") && heading.Text.Contains("4 readable musical parts") &&
                    list.AccessibleDescription.Contains("Escape to return"),
                    "The manual chooser names the default voice and explains Enter and Escape");
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine("FAIL: " + error.GetBaseException().Message);
            return 1;
        }
    }
}
