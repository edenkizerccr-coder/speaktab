using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class MenuCleanup165Probe
{
    static readonly BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
    static void Check(bool value, string label) { if (!value) throw new Exception(label); Console.WriteLine("PASS " + label); }
    static object Field(object value, string name) { return value.GetType().GetField(name, Flags).GetValue(value); }
    static object Call(object value, string name, params object[] args) { return value.GetType().GetMethod(name, Flags).Invoke(value, args); }
    static string Plain(ToolStripMenuItem item) { return item.Text.Replace("&", ""); }
    static ToolStripMenuItem Child(ToolStripMenuItem parent, string label)
    {
        var matches = parent.DropDownItems.OfType<ToolStripMenuItem>().Where(item => Plain(item) == label).ToArray();
        if (matches.Length != 1) throw new Exception("Expected " + label + " under " + Plain(parent) + "; found " +
            String.Join(" | ", parent.DropDownItems.OfType<ToolStripMenuItem>().Select(Plain).ToArray()));
        return matches[0];
    }
    static ToolStripMenuItem Heading(ReaderForm reader, string label)
    {
        return reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(item => Plain(item) == label);
    }
    static char Mnemonic(ToolStripMenuItem item)
    {
        int mark = item.Text.IndexOf('&'); return mark < 0 ? '\0' : Char.ToUpperInvariant(item.Text[mark + 1]);
    }
    static string Command(ReaderForm reader, string phrase) { return (string)Call(reader, "HandleVoiceCommand", phrase); }
    static bool Key(ReaderForm reader, Keys key)
    {
        Message message = Message.Create(reader.Handle, 0x100, new IntPtr((int)(key & Keys.KeyCode)), IntPtr.Zero);
        return (bool)Call(reader, "ProcessCmdKey", message, key);
    }
    static IEnumerable<ToolStripMenuItem> Leaves(ToolStripItemCollection items)
    {
        foreach (var item in items.OfType<ToolStripMenuItem>())
        {
            if (item.DropDownItems.OfType<ToolStripMenuItem>().Any()) foreach (var child in Leaves(item.DropDownItems)) yield return child;
            else yield return item;
        }
    }
    [STAThread] static int Main()
    {
        string folder = Path.Combine(Path.GetTempPath(), "SpeakTabMenu165-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        string settings = Path.Combine(folder, "keyboard-shortcuts.json");
        var overrideField = typeof(ReaderForm).GetField("ShortcutSettingsPathOverride", BindingFlags.Static | BindingFlags.NonPublic);
        try
        {
            Application.EnableVisualStyles();
            overrideField.SetValue(null, settings);
            using (var reader = ReaderProbeSetup.Create())
            {
                var navigate = Heading(reader, "Navigate");
                var report = Child(navigate, "Read position and musical details");
                var sections = Child(navigate, "Move through sections and strings");
                Check(Mnemonic(report) == 'U' && Mnemonic(sections) == 'H', "Navigate submenu letters stay U and H");
                foreach (var old in new[] { "Read original source text", "Read current notes and explanation", "Repeat current position" })
                    Check(!report.DropDownItems.OfType<ToolStripMenuItem>().Any(item => Plain(item) == old), "Removed redundant report menu item: " + old);
                Check(!sections.DropDownItems.OfType<ToolStripMenuItem>().Any(item => Plain(item) == "First measure"), "Removed redundant First measure menu item");
                Check(Mnemonic(Child(navigate, "Beats and chords: return to score")) == 'B' &&
                    Mnemonic(Child(navigate, "Explanation of current beat")) == 'E' &&
                    Mnemonic(Child(navigate, "Tuning control")) == 'T' &&
                    Mnemonic(Child(navigate, "Reader status: latest message")) == 'R' &&
                    Mnemonic(Child(navigate, "Saved reading path")) == 'S', "Five clarified Navigate labels retain their access letters");
                Check(Mnemonic(Child(report, "Report current tuning")) == 'G' &&
                    Mnemonic(Child(sections, "Start of last measure")) == 'L', "Tuning report and final-measure start retain access letters");
                Check(Child(report, "Where am I").ShortcutKeys == (Keys.Alt | Keys.Shift | Keys.P) &&
                    Child(report, "Explain this beat").ShortcutKeys == (Keys.Alt | Keys.Shift | Keys.E), "Existing location and explanation direct keys remain");
                foreach (var label in new[] { "Explain next beat", "Explain previous beat", "Explain next measure", "Explain previous measure", "Explain next chord", "Explain previous chord" })
                    Check(Child(report, label).AccessibleDescription.Contains("Move to the") &&
                        Child(report, label).AccessibleDescription.Contains("Reader status"), "Move-and-report action explains its distinct result: " + label);
                var file = Heading(reader, "File");
                var practice = Heading(reader, "Practice");
                var settingsMenu = Heading(reader, "Settings");
                Check(Mnemonic(Child(file, "Manage reference file...")) == 'L', "Reference manager remains Alt+F,L");
                var addReference = Child(Child(settingsMenu, "AI teacher"), "Add reference file...");
                Check(Mnemonic(addReference) == 'D' && addReference.ShortcutKeyDisplayString.Contains("Ctrl+Alt+F") &&
                    addReference.AccessibleDescription.Contains("same reference file picker"),
                    "Settings adds the same reference file with Alt+S,A,D or Ctrl+Alt+F");
                var import = Child(practice, "Review import summary and uncertainties");
                Check(Mnemonic(import) == 'Y' && import.ShortcutKeys == (Keys.Alt | Keys.Shift | Keys.I), "Import review retains Alt+R,Y and Alt+Shift+I");
                Check(!practice.DropDownItems.OfType<ToolStripMenuItem>().Any(item => Plain(item).Contains("Compact notation key")), "Practice has no separate notation explanation");
                Check(Mnemonic(Child(practice, "Jump to numbered bookmark (Q)")) == 'Q' &&
                    Mnemonic(Child(practice, "Jump to numbered practice note (Z)")) == 'Z' &&
                    Mnemonic(Child(practice, "Import practice notes from Markdown... (0)")) == '0',
                    "Practice numbered and Markdown menu routes keep Q, Z and 0");
                Check(!Leaves(settingsMenu.DropDownItems).Any(item => Plain(item).Contains("AI teacher setup")), "Settings has no instruction-only AI teacher setup entry");
                var all = Leaves(reader.MainMenuStrip.Items).ToArray();
                var direct = all.Where(item => item.ShortcutKeys != Keys.None).Select(item => item.ShortcutKeys).ToArray();
                Check(direct.Distinct().Count() == direct.Length, "Visible menu direct keys are unique");
                using (var paletteForm = new CommandPaletteForm(reader, reader.MainMenuStrip))
                    Check(!paletteForm.Commands.Any(item => item.Location.Contains("Read original source text") || item.Location.Contains("Compact notation key") || item.Location.Contains("AI teacher setup")), "Command palette omits retired menu items");

                string tab = Path.Combine(folder, "location.txt");
                File.WriteAllText(tab, "Location fixture\ne|--0--2--|--3--5--|\nB|--------|--------|\nG|--------|--------|\nD|--------|--------|\nA|--------|--------|\nE|--------|--------|");
                reader.OpenPath(tab); reader.Show(); Application.DoEvents();
                int before = (int)Call(reader, "SelectedGlobalIndex");
                Control score = (Control)Field(reader, "eventList"); score.Focus(); Application.DoEvents();
                string where = Command(reader, "where am i");
                string explained = Command(reader, "explain this");
                Check(where.StartsWith("Measure ") && where.Contains("beat") && !where.Contains("String ") && !where.Contains("fret") &&
                    !where.Contains("Lyrics") && explained.Length > where.Length && (int)Call(reader, "SelectedGlobalIndex") == before && score.Focused,
                    "Text-tab Where am I gives location only without moving or changing focus");
                Child(report, "Explain next beat").PerformClick(); Application.DoEvents();
                Check((int)Call(reader, "SelectedGlobalIndex") == before + 1 && ((TextBox)Field(reader, "statusBox")).Focused,
                    "Explain next beat moves then focuses its report");
                Child(navigate, "Next position (Right Arrow in score)").PerformClick(); Application.DoEvents();
                Check((int)Call(reader, "SelectedGlobalIndex") == before + 2 && score.Focused,
                    "Ordinary Next position moves and keeps score focus");

                var chart = new BeatChart { Title = "Named part location", SelectedPartName = "Piano", SourceInstrumentName = "Piano", SourceText = "Structured source" };
                var beat = new BeatStep { Bar = 4, Beat = 2, PlaybackQuarter = 12, SpokenText = "C4 quarter note" };
                beat.PlaybackNotes.Add(new PlaybackNote { Midi = 60, Duration = 1, SourceStaff = "1", SourceVoice = "1" });
                chart.Beats.Add(beat);
                Call(reader, "DisplayBeatChart", chart, Path.Combine(folder, "part.musicxml"), false);
                score.Focus(); Application.DoEvents(); before = (int)Call(reader, "SelectedGlobalIndex");
                where = Command(reader, "where am i");
                Check(where.Contains("Measure 4") && where.Contains("beat 2") && where.Contains("Part: Piano") &&
                    !where.Contains("C4") && !where.Contains("Staff") && (int)Call(reader, "SelectedGlobalIndex") == before && score.Focused,
                    "Named-part score Where am I reports location and part without musical detail");
            }

            var previous = new Dictionary<string, int> {
                { "Navigate > Describe current music > Read original source text", (int)(Keys.Control | Keys.Alt | Keys.Shift | Keys.F1) },
                { "Navigate > Describe current music > Read current notes and explanation", (int)(Keys.Control | Keys.Alt | Keys.Shift | Keys.F2) },
                { "Navigate > Describe current music > Repeat current position", (int)(Keys.Control | Keys.Alt | Keys.Shift | Keys.F3) },
                { "Navigate > Move through sections and strings > First measure", (int)(Keys.Control | Keys.Alt | Keys.Shift | Keys.F8) },
                { "Practice > Compact notation key...", (int)(Keys.Control | Keys.Alt | Keys.Shift | Keys.F5) },
                { "Voice > AI teacher setup...", (int)(Keys.Control | Keys.Alt | Keys.Shift | Keys.F6) },
                { "Practice > Import summary and uncertainties", (int)(Keys.Control | Keys.Alt | Keys.Shift | Keys.F7) }
            };
            File.WriteAllText(settings, new JavaScriptSerializer().Serialize(previous));
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.Show(); Application.DoEvents();
                var actions = (List<ReaderShortcutAction>)Field(reader, "readerShortcutActions");
                var dispatch = (Dictionary<Keys, ToolStripMenuItem>)Field(reader, "directReaderShortcuts");
                foreach (var route in previous)
                {
                    var action = actions.Single(item => item.Id == route.Key);
                    Check(action.Key == (Keys)route.Value && dispatch.ContainsKey((Keys)route.Value), "Saved custom key survives retirement or move: " + route.Key);
                }
                Check(actions.Where(item => previous.ContainsKey(item.Id) && item.Id != "Practice > Import summary and uncertainties")
                    .All(item => item.Item.Owner == null), "Retired shortcut aliases are absent from the visible menu");
                string tab = Path.Combine(folder, "legacy-keys.txt");
                File.WriteAllText(tab, "Saved key fixture\ne|--0--2--|--3--5--|\nB|--------|--------|\nG|--------|--------|\nD|--------|--------|\nA|--------|--------|\nE|--------|--------|");
                reader.OpenPath(tab); Application.DoEvents();
                Check(Key(reader, Keys.Control | Keys.Alt | Keys.Shift | Keys.F1) &&
                    ((TextBox)Field(reader, "sourceBox")).Focused, "Retired source key opens the fully revealed source field");
                Check(Key(reader, Keys.Control | Keys.Alt | Keys.Shift | Keys.F2) &&
                    ((TextBox)Field(reader, "detailBox")).Focused, "Retired explanation key opens the refreshed explanation field");
                string expectedRepeat = Command(reader, "repeat");
                bool repeated = Key(reader, Keys.Control | Keys.Alt | Keys.Shift | Keys.F3);
                Check(repeated && ((TextBox)Field(reader, "statusBox")).Text == expectedRepeat,
                    "Retired repeat key still gives the former repeat command's exact report");
                Command(reader, "next measure");
                Check((int)Call(reader, "SelectedGlobalIndex") > 0 &&
                    Key(reader, Keys.Control | Keys.Alt | Keys.Shift | Keys.F8) &&
                    (int)Call(reader, "SelectedGlobalIndex") == 0, "Retired First measure key keeps its movement behavior");
                bool compactOpened = false;
                using (var timer = new Timer { Interval = 30 })
                {
                    timer.Tick += delegate {
                        var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.Text == "Compact notation key");
                        if (dialog == null) return;
                        compactOpened = true; timer.Stop(); dialog.Close();
                    };
                    timer.Start();
                    Check(Key(reader, Keys.Control | Keys.Alt | Keys.Shift | Keys.F5) && compactOpened,
                        "Retired compact key opens its familiar reference for a saved shortcut");
                }
                bool teacherOpened = false;
                using (var timer = new Timer { Interval = 30 })
                {
                    timer.Tick += delegate {
                        var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.Text == "AI music teacher setup");
                        if (dialog == null) return;
                        teacherOpened = true; timer.Stop(); dialog.Close();
                    };
                    timer.Start();
                    Check(Key(reader, Keys.Control | Keys.Alt | Keys.Shift | Keys.F6) && teacherOpened,
                        "Retired teacher setup key still opens its familiar guide for a saved shortcut");
                }
                bool importOpened = false;
                using (var timer = new Timer { Interval = 30 })
                {
                    timer.Tick += delegate {
                        var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.Text == "Review import summary and uncertainties");
                        if (dialog == null) return;
                        importOpened = true; timer.Stop(); dialog.Close();
                    };
                    timer.Start();
                    Check(Key(reader, Keys.Control | Keys.Alt | Keys.Shift | Keys.F7) && importOpened,
                    "Saved custom import-review key works after the label clarification");
                }
                ReaderShortcutStore.Save(settings, actions);
                var reloaded = ReaderShortcutStore.Load(settings);
                Check(previous.All(route => reloaded.ContainsKey(route.Key) && reloaded[route.Key] == route.Value),
                    "Saving keyboard settings preserves all retired and moved custom keys");
            }
            overrideField.SetValue(null, null);
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); overrideField.SetValue(null, null); return 1; }
    }
}
