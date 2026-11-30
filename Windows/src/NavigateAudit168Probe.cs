using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class NavigateAudit168Probe
{
    private static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static object Field(object instance, string name)
    { return instance.GetType().GetField(name, Private).GetValue(instance); }
    private static object Call(object instance, string name, params object[] args)
    { return instance.GetType().GetMethod(name, Private).Invoke(instance, args); }
    private static void Check(bool condition, string label)
    { if (!condition) throw new Exception(label); Console.WriteLine("PASS: " + label); }
    private static bool Key(ReaderForm reader, Keys key)
    {
        Message message = Message.Create(reader.Handle, 0x100,
            new IntPtr((int)(key & Keys.KeyCode)), IntPtr.Zero);
        return (bool)Call(reader, "ProcessCmdKey", message, key);
    }
    private static string Plain(ToolStripMenuItem item)
    { return item.Text.Replace("&", String.Empty); }
    private static ToolStripMenuItem Child(ToolStripMenuItem parent, string label)
    { return parent.DropDownItems.OfType<ToolStripMenuItem>().Single(i => Plain(i) == label); }
    private static void Print(ToolStripMenuItem parent, string indent)
    {
        foreach (ToolStripMenuItem item in parent.DropDownItems.OfType<ToolStripMenuItem>())
        {
            Console.WriteLine("MENU: " + indent + Plain(item) +
                (item.ShortcutKeys == Keys.None ? String.Empty : " [" + ReaderShortcutAction.KeyText(item.ShortcutKeys) + "]"));
            Print(item, indent + "  ");
        }
    }
    [STAThread] private static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            string folder = Path.GetFullPath("work/navigate-audit-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",
                BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, Path.Combine(folder, "keys.json"));
            string path = Path.Combine(folder, "original.txt");
            File.WriteAllText(path, "Navigate audit\ne|--0--2--|\nB|--1--3--|\nG|--------|\nD|--------|\nA|--------|\nE|--------|");
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.OpenPath(path); reader.Show(); Application.DoEvents();
                ToolStripMenuItem navigate = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                    .Single(i => Plain(i) == "Navigate");
                Console.WriteLine("Navigate menu inventory:"); Print(navigate, "  ");
                string[] retired = { "Next played note", "Copy current explanation (Ctrl+C in score)",
                    "Go to Beat attributes", "Saved reading path" };
                Check(retired.All(name => !navigate.DropDownItems.OfType<ToolStripMenuItem>()
                    .Any(i => Plain(i) == name)), "Requested direct Navigate entries are removed");
                var detail = Child(navigate, "Read position and musical details");
                Check(new[] { "Explain this beat", "Explain next beat", "Explain previous beat",
                    "Strings played at this beat", "Report current tuning" }.All(name =>
                    !detail.DropDownItems.OfType<ToolStripMenuItem>().Any(i => Plain(i) == name)),
                    "Duplicate beat, string and tuning reports are absent from the submenu");
                var sections = Child(navigate, "Move through sections");
                Check(new[] { "Start of last measure", "First string at this beat",
                    "Previous string at this beat", "Next string at this beat", "Last string at this beat" }
                    .All(name => !sections.DropDownItems.OfType<ToolStripMenuItem>()
                    .Any(i => Plain(i) == name)), "Section submenu excludes retired ending and string actions");
                Check(Child(navigate, "Tuning").ShortcutKeys == (Keys.Control | Keys.D4),
                    "One visible Tuning action retains Ctrl+4");
                Check(Child(detail, "Where am I").AccessibleDescription.Contains("F11") &&
                    Child(detail, "Practice tempo").AccessibleDescription.Contains("Ctrl+F11"),
                    "Menu accessibility explains both new quick keys");
                var actions = (List<ReaderShortcutAction>)Field(reader, "readerShortcutActions");
                var dispatch = (Dictionary<Keys, ToolStripMenuItem>)Field(reader, "directReaderShortcuts");
                var former = new[] {
                    new { Name="Strings played at this beat", Key=Keys.Alt | Keys.Shift | Keys.S },
                    new { Name="First string at this beat", Key=Keys.Alt | Keys.Shift | Keys.Home },
                    new { Name="Previous string at this beat", Key=Keys.Alt | Keys.Shift | Keys.Up },
                    new { Name="Next string at this beat", Key=Keys.Alt | Keys.Shift | Keys.Down },
                    new { Name="Last string at this beat", Key=Keys.Alt | Keys.Shift | Keys.End },
                    new { Name="Copy current explanation (Ctrl+C in score)", Key=Keys.Control | Keys.Shift | Keys.E },
                    new { Name="Explain this beat", Key=Keys.Alt | Keys.Shift | Keys.E }
                };
                foreach (var route in former)
                {
                    var action = actions.Single(a => a.Id.EndsWith(" > " + route.Name));
                    ToolStripMenuItem command;
                    Check(action.Item.Owner == null && action.Key == route.Key &&
                        dispatch.TryGetValue(route.Key, out command) && Object.ReferenceEquals(command, action.Item),
                        "Retired menu action keeps direct key " + ReaderShortcutAction.KeyText(route.Key));
                }
                int at = (int)Call(reader, "SelectedGlobalIndex");
                var status = (TextBox)Field(reader, "statusBox");
                Check(Key(reader, Keys.F11) && status.Text.Contains("Measure") &&
                    (int)Call(reader, "SelectedGlobalIndex") == at,
                    "F11 reports location without moving the score");
                Check(Key(reader, Keys.Control | Keys.F11) && status.Text.Contains("Effective tempo") &&
                    (int)Call(reader, "SelectedGlobalIndex") == at,
                    "Ctrl+F11 reports effective tempo without moving the score");
                var loop = actions.Single(a => a.Id == "Practice > Loop current measure");
                Check(ReaderShortcutStore.Validate(actions, loop, Keys.F11) == null,
                    "Existing customization can assign F11 to another optional action");
                loop.Key = Keys.F11; Call(reader, "ApplyReaderShortcuts");
                Check(Key(reader, Keys.F11) && (bool)Field(reader, "loopEnabled"),
                    "A customized F11 action takes precedence over the new location fallback");
                var source = (TextBox)Field(reader, "sourceBox");
                string supplied = (string)Call(reader, "TextTabTuningDescription");
                Check(supplied.Contains("Printed source string labels") &&
                    supplied.Contains("Current playback tuning setting"),
                    "Text tuning distinguishes printed source labels from playback setting");
                string original = source.Text;
                source.Text = "No tuning metadata\n1|--0--|\n2|--0--|\n3|--0--|\n4|--0--|\n5|--0--|\n6|--0--|";
                Check(((string)Call(reader, "TextTabTuningDescription")).Contains(
                    "Source tuning cannot be determined"),
                    "Tuning says explicitly when plain-text source tuning is unknown");
                source.Text = "Malformed edited tab\n1|--0--|\n2|--0--|";
                string malformed = (string)Call(reader, "TextTabTuningDescription");
                Check(malformed.Contains("Source tuning cannot be determined") &&
                    malformed.Contains("Current playback tuning setting"),
                    "Malformed source edit keeps tuning readable and labels playback separately");
                source.Text = original;
                string repeated = Path.Combine(folder, "repeated.txt");
                File.WriteAllText(repeated,
                    "Repeated chords\ne|--0--|--0--|--3--|\nB|--1--|--1--|--0--|\n" +
                    "G|--0--|--0--|--0--|\nD|--2--|--2--|--0--|\n" +
                    "A|--3--|--3--|--2--|\nE|-----|-----|--3--|");
                reader.OpenPath(repeated); Application.DoEvents();
                var measures = (System.Collections.IList)Field(reader, "measureChoices");
                Check(measures.Count == 3, "Text tab has three separate measures for C, C, G");
                int[] positions = new int[3];
                for (int i = 0; i < measures.Count; i++)
                {
                    var type = measures[i].GetType();
                    type.GetField("InferredChord").SetValue(measures[i], i == 2 ? "G" : "C");
                    positions[i] = ((List<int>)type.GetField("PositionIndexes").GetValue(measures[i]))[0];
                }
                Check((int)Call(reader, "FindChordChange", positions[0], 1) == positions[2] &&
                    (int)Call(reader, "FindChordChange", positions[2], -1) == positions[0],
                    "Text-tab chord navigation skips repeated C in both directions");
            }
            Console.WriteLine("Navigate audit checks passed.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
