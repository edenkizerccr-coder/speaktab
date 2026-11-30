using System;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class SequentialWebImportProbe
{
    [STAThread]
    private static void Main()
    {
        using (var reader = ReaderProbeSetup.Create())
        {
            reader.Show();
            Application.DoEvents();
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var open = typeof(ReaderForm).GetMethod("OpenImportedWebTab", flags);
            var source = (TextBox)typeof(ReaderForm).GetField("sourceBox", flags).GetValue(reader);
            var status = (TextBox)typeof(ReaderForm).GetField("statusBox", flags).GetValue(reader);
            var score = (StableScoreList)typeof(ReaderForm).GetField("eventList", flags).GetValue(reader);
            var first = new SongDownloadPage {
                Url = "https://example.com/first",
                ChartText = LongTab()
            };
            var second = new SongDownloadPage {
                Url = "https://example.com/second",
                ChartText = "Title: Second practice chart\r\ne|--5---|--7--|\r\nB|--6---|-----|\r\nG|------|--7--|\r\nD|------|-----|\r\nA|------|-----|\r\nE|------|-----|"
            };
            open.Invoke(reader, new object[] { first });
            Require(source.Text.Contains("First practice chart") && status.Text.Contains("Opened First practice chart"),
                "first web chart opened");
            Require(score.Items.Count >= 100, "first web chart has many native score rows");
            open.Invoke(reader, new object[] { second });
            Require(source.Text.Contains("Second practice chart") && !source.Text.Contains("First practice chart") &&
                status.Text.Contains("Opened Second practice chart"), "second web chart replaced the first");
            Require(score.Items.Count > 0 && score.Items.Count < 100, "new score rows replaced previous chart");
            reader.Close();
        }
        Console.WriteLine("Two web charts opened sequentially in one Reader without a blocked state.");
    }

    private static string LongTab()
    {
        var result = new StringBuilder("Title: First practice chart\r\n");
        foreach (char stringName in "eBGDAE")
        {
            result.Append(stringName).Append('|');
            for (int bar = 0; bar < 138; bar++) result.Append(stringName == 'e' ? "--0--|" : "-----|");
            result.Append("\r\n");
        }
        return result.ToString();
    }

    private static void Require(bool condition, string label)
    {
        if (!condition) throw new InvalidOperationException(label);
    }
}
