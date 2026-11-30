using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class PatternAccessProbe
{
    static Control Find(Control parent, string name)
    {
        foreach (Control child in parent.Controls)
        {
            if (child.AccessibleName == name) return child;
            var nested = Find(child, name);
            if (nested != null) return nested;
        }
        return null;
    }

    static void Check(bool result, string message)
    {
        if (!result) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    [STAThread]
    static int Main()
    {
        try
        {
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.ShowInTaskbar = false;
                reader.Opacity = 0;
                reader.Show();
                Application.DoEvents();
                var details = Find(reader, "Full description of current beat");
                Check(details != null && details.Parent is TableLayoutPanel && details.TabStop,
                    "Beat attributes remain a dedicated text control in the Reader tab order");
                foreach (var size in new[] { new Size(900, 700), new Size(1320, 850) })
                {
                    reader.Size = size;
                    reader.PerformLayout();
                    Application.DoEvents();
                    Check(details.Visible, "Beat attributes remain visible at " + size.Width + " pixels");
                }
                var navigate = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                    .Single(i => i.Text.Replace("&", "") == "Navigate");
                Check(!navigate.DropDownItems.OfType<ToolStripMenuItem>()
                    .Any(i => i.Text.Replace("&", "") == "Go to Beat attributes") &&
                    reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                    .Single(i => i.Text.Replace("&", "") == "Navigate")
                    .DropDownItems.OfType<ToolStripMenuItem>()
                    .Any(i => i.Text.Replace("&", "") == "Explanation of current beat" &&
                        i.ShortcutKeys == (Keys.Control | Keys.D3)),
                    "Ctrl+3 retains the explanation route without a duplicate Navigate item");
                Check(navigate.DropDownItems.OfType<ToolStripMenuItem>()
                    .Any(i => i.Text.Replace("&", "") == "Written picking and strumming" &&
                        i.ShortcutKeys == (Keys.Control | Keys.Shift | Keys.W)),
                    "Ctrl+Shift+W opens the existing written-pattern view directly");
                var settings = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                    .Single(i => i.Text.Replace("&", "") == "Settings");
                var reading = settings.DropDownItems.OfType<ToolStripMenuItem>()
                    .Single(i => i.Text.Replace("&", "") == "Reading");
                Check(reading.DropDownItems.OfType<ToolStripMenuItem>()
                    .Any(i => i.Text.Replace("&", "").StartsWith("Skip Beat attributes now") &&
                        i.ShortcutKeyDisplayString == "F3"),
                    "F3 one-shot skip is available under Settings > Reading");
                reader.Close();
            }
            Check(WrittenPatterns.Read("Practice strumming\n1 & 2 & 3 & 4 &\nD U D U D U D U").Count == 1,
                "Existing written-pattern recognition is preserved");
            Check(WrittenPatterns.Read("C G Am F").Count == 0,
                "Chords alone do not fabricate strumming");
            string source = "Practice strumming\n1 & 2 & 3 & 4 &\nD U D U D U D U\nBass note, then strings 3 2 1 2 3.\n[Verse]\nC          G\nPlain sample words\nC          G\nMore sample words\n";
            BeatChart chart; string reason;
            Check(ChordFileLoader.TryParse(source, out chart, out reason) && chart.Beats.Count > 1,
                "Text chart with written patterns supplies multiple reading positions");
            using (var reader = ReaderProbeSetup.Create())
            {
                var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                reader.ShowInTaskbar = false; reader.Opacity = 0; reader.Show(); Application.DoEvents();
                typeof(ReaderForm).GetMethod("DisplayBeatChart", flags).Invoke(reader, new object[] { chart, "pattern.txt", false });
                var full = typeof(ReaderForm).GetMethod("FullBeatDescription", flags);
                string opening = (string)full.Invoke(reader, new object[] { 0 });
                string later = (string)full.Invoke(reader, new object[] { 1 });
                Check(opening.Contains("Written source pattern, shown at the opening position") &&
                    opening.Contains("Written count grid") && opening.Contains("Down strum") &&
                    opening.Contains("Step 2: String 3") && opening.Contains("not assigned this guidance to the selected beat or part"),
                    "Opening full Beat attributes includes recognized source-wide strumming and picking without assigning a beat");
                Check(!later.Contains("Written source pattern, shown at the opening position"),
                    "Later Beat attributes do not repeat the source-wide pattern");
                chart.Beats[0].WrittenStroke = "Downstroke";
                opening = (string)full.Invoke(reader, new object[] { 0 });
                Check(opening.Contains("Downstrum") && !opening.Contains("Written source pattern, shown at the opening position"),
                    "Beat-specific written stroke stays visible without a duplicate source-wide pattern");
                reader.Close();
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine(error.GetBaseException().Message);
            return 1;
        }
    }
}
