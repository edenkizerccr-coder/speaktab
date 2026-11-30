using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class CommandPaletteProbe
{
    private static BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
    private static object Field(object instance, string name) { return instance.GetType().GetField(name, flags).GetValue(instance); }
    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }
    private static int LeafCount(ToolStripItemCollection items)
    {
        int count = 0;
        foreach (ToolStripMenuItem item in items.OfType<ToolStripMenuItem>())
            count += item.DropDownItems.OfType<ToolStripMenuItem>().Any() ? LeafCount(item.DropDownItems) : 1;
        return count;
    }
    [STAThread] static int Main()
    {
        try
        {
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.Show(); Application.DoEvents();
                var help = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(i => i.Text.Replace("&", "") == "Help");
                var open = help.DropDownItems.OfType<ToolStripMenuItem>().Single(i => i.Text.Replace("&", "").StartsWith("Find a command"));
                Check(open.ShortcutKeys == (Keys.Control | Keys.Alt | Keys.P), "Help has the direct Ctrl+Alt+P command finder route");
                open.PerformClick(); Application.DoEvents();
                var palette = (CommandPaletteForm)Field(reader, "commandPalette");
                Check(palette != null && palette.Visible && reader.Enabled, "Palette remains accessible while reader stays enabled");
                Check(palette.Commands.Any(c=>c.Location=="Navigate > Next chord change"&&c.Keys.StartsWith("Alt+Right")&&c.Note.Contains("Ctrl+2")&&c.Note.Contains("without opening a menu")),"Palette identifies the direct Alt+Right chord shortcut and where it works");
                Check(palette.Commands.Any(c=>c.Name=="Printed lyrics at this beat"&&c.Keys.StartsWith("Alt+Shift+L")&&c.Note.Contains("Lyrics only")&&c.Note.Contains("Reader status")),"Palette gives direct lyrics-only access and explains the focused result and return key");
                Check(palette.Commands.Count(c => c.CanRun) == LeafCount(reader.MainMenuStrip.Items), "Palette lists every executable leaf action in the main menus");
                Check(palette.Commands.Any(c => c.Location.StartsWith("Help > Voice control phrases") && c.CanRun),
                    "Exact offline microphone phrases are directly reachable from Help and palette");
                Check(palette.Commands.Any(c => c.Location.StartsWith("Practice > Loop current measure") && c.CanRun),
                    "One-step current-measure loop has a menu and palette route");
                Check(palette.Commands.Any(c => c.Location.StartsWith("Navigate > Read position and musical details") &&
                    c.Location.Contains("Strings used in this measure") && c.CanRun)
                    && palette.Commands.Any(c => c.Location.StartsWith("Navigate > Move through sections") &&
                        c.Location.Contains("Next section") && c.CanRun),
                    "Measure strings and section movement retain executable palette routes");
                Check(!palette.Commands.Any(c=>c.Location.StartsWith("Voice > Voice control feedback: screen reader only")||c.Location.StartsWith("Voice > Stop Voice control feedback")),"Retired duplicate app-feedback actions are absent from the palette");
                foreach (var key in new[] { "Left Arrow", "Right Arrow", "Up Arrow", "Down Arrow",
                    "Ctrl+Left", "Ctrl+Right", "Alt+Left", "Alt+Right", "Ctrl+Home", "Ctrl+End",
                    "Ctrl+C", "Ctrl+V", "Ctrl+F", "Ctrl+L", "Tab or Shift+Tab", "Escape" })
                    Check(palette.Commands.Any(c => c.Keys == key), "Contextual key is discoverable: " + key);
                Check(palette.Commands.Any(c => c.Name == "Confirm selected musical part" && c.Keys == "Enter"
                    && c.Location == "Choose musical part window" && !c.CanRun),
                    "Musical part chooser Enter key is listed with its context");
                var search = (TextBox)Field(palette, "search");
                var results = (ListBox)Field(palette, "results");
                search.Text = "Ctrl+Alt+L"; Application.DoEvents();
                Check(results.Items.Cast<CommandPaletteEntry>().Any(c => c.Name.Contains("Voice control") && c.CanRun),
                    "Searching a shortcut finds its executable microphone command");
                search.Text = "Voice control phrases"; Application.DoEvents();
                results.SelectedIndex = results.Items.Cast<CommandPaletteEntry>().ToList().FindIndex(c => c.Location.StartsWith("Help > Voice control phrases"));
                Check(results.SelectedIndex >= 0, "Phrase list is searchable by name");
                palette.GetType().GetMethod("RunSelection", flags).Invoke(palette, null);
                Application.DoEvents();
                var voice = (VoiceNavigationForm)Field(reader, "voiceNavigation");
                Check(voice != null && voice.Visible && !voice.IsListening, "Running exact phrases opens readable text without starting microphone");
                var status = (TextBox)Field(voice, "status");
                Check(status.Focused && status.Text == VoiceNavigationForm.ExactPhraseHelp,
                    "Exact phrase text receives focus for a screen reader");
                voice.Close();
            }
            Console.WriteLine("Command palette checks passed. Live JAWS, NVDA, Braille, and microphone hardware were not tested.");
            return 0;
        }
        catch (Exception ex) { Console.WriteLine(ex.GetBaseException()); return 1; }
    }
}

