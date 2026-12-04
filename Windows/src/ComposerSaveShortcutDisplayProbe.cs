using System;
using System.Linq;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class ComposerSaveShortcutDisplayProbe
{
    static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    [STAThread]
    static int Main()
    {
        try
        {
            using (var reader = ReaderProbeSetup.Create())
            using (var composer = new ScoreComposerForm())
            {
                reader.Show();
                composer.Show(reader);
                Application.DoEvents();
                var file = composer.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                    .Single(item => item.Text.Replace("&", "") == "File");
                var save = file.DropDownItems.OfType<ToolStripMenuItem>()
                    .Single(item => item.Text.Replace("&", "").StartsWith("Save project", StringComparison.Ordinal));
                Check(save.ShortcutKeyDisplayString == "Ctrl+S" &&
                    save.AccessibleName.Contains("Ctrl+S") &&
                    save.AccessibleDescription.Contains("Ctrl+S"),
                    "Composer File > Save project consistently announces and displays Ctrl+S");
                Check(!save.ShortcutKeyDisplayString.Contains("Reader"),
                    "Composer Save project no longer displays a Reader-only shortcut");
                composer.Close();
                reader.Close();
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
