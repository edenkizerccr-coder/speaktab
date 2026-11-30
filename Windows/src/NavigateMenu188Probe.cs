using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class NavigateMenu188Probe
{
    private static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    [STAThread]
    private static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",
                BindingFlags.Static | BindingFlags.NonPublic).SetValue(null,
                    Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json"));
            using (var reader = ReaderProbeSetup.Create())
            {
                var navigate = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                    .Single(item => Plain(item) == "Navigate");
                string[][] groups = {
                    new[] { "Choose musical part... (1)", "Music source or score summary",
                        "Beats and chords: return to score", "Explanation of current beat",
                        "Reader status: latest message", "Tuning", "Score information (K)",
                        "Read position and musical details (G)" },
                    new[] { "Jump to bar or measure", "Previous measure", "Next measure",
                        "Previous position (Left Arrow in score)",
                        "Next position (Right Arrow in score)", "Move by beat across all staves",
                        "First note group (Ctrl+Home in score)",
                        "Last note group (Ctrl+End in score)",
                        "Previous chord change", "Next chord change",
                        "Measure chords and lyrics...", "Piano staff (D)",
                        "Move through sections" },
                    new[] { "Find a marking...", "Find musical markings",
                        "Written picking and strumming (Z)", "Braille music panel (5)",
                        "Return to open Composer (W)" }
                };
                var expected = groups.SelectMany(group => group).ToArray();
                var items = navigate.DropDownItems.OfType<ToolStripMenuItem>().ToArray();
                Check(items.Select(Plain).SequenceEqual(expected),
                    "Navigate groups current reading, movement and special searches");
                Check(navigate.DropDownItems.Count == expected.Length + 2 &&
                    navigate.DropDownItems[groups[0].Length] is ToolStripSeparator &&
                    navigate.DropDownItems[groups[0].Length + groups[1].Length + 1]
                        is ToolStripSeparator,
                    "Two separators make the Navigate groups clear");
                CheckMenuAccess(navigate, "Alt N");

                var status = Item(navigate, "Reader status: latest message");
                var find = Item(navigate, "Find a marking...");
                Check(status.ShortcutKeys == (Keys.Shift | Keys.F11) &&
                    status.ShortcutKeyDisplayString == "Shift+F11" &&
                    status.AccessibleName.Contains("shortcut Shift+F11") &&
                    Mnemonic(status) == 'R',
                    "Latest message shows Shift+F11 and keeps Alt+N,R");
                Check(find.ShortcutKeys == (Keys.Control | Keys.Shift | Keys.G) &&
                    find.ShortcutKeyDisplayString == "Ctrl+Shift+G" &&
                    Mnemonic(find) == 'A',
                    "Find a marking shows its active Ctrl+Shift+G key and Alt+N,A route");
                var beatGroup = Item(navigate, "Move by beat across all staves");
                Console.WriteLine("Beat group: " + beatGroup.Text + "; children: " +
                    String.Join(" | ", beatGroup.DropDownItems.OfType<ToolStripMenuItem>()
                        .Select(item => item.Text + "=" + item.ShortcutKeys)));
                Check(Mnemonic(beatGroup) == 'S' &&
                    Item(beatGroup, "Previous beat").ShortcutKeys == (Keys.Control | Keys.Shift | Keys.Up) &&
                    Item(beatGroup, "Next beat").ShortcutKeys == (Keys.Control | Keys.Shift | Keys.Down) &&
                    Mnemonic(Item(beatGroup, "Previous beat")) == 'P' &&
                    Mnemonic(Item(beatGroup, "Next beat")) == 'N',
                    "Alt+N,S keeps its route and both cross-staff beats have direct keys");
                var returnComposer = Item(navigate, "Return to open Composer (W)");
                Console.WriteLine("Composer menu: " + returnComposer.Text + "=" +
                    returnComposer.ShortcutKeys + "; " + returnComposer.AccessibleName);
                Check(Mnemonic(returnComposer) == 'W' &&
                    returnComposer.ShortcutKeys == (Keys.Alt | Keys.W) &&
                    returnComposer.AccessibleName.Contains("shortcut Alt+W"),
                    "Navigate offers Alt+N,W and Alt+W for the same open Composer");
                var actions = (List<ReaderShortcutAction>)typeof(ReaderForm)
                    .GetField("readerShortcutActions", Private).GetValue(reader);
                Check(actions.Any(action => action.Id == "Navigate > Return to open Composer" &&
                    action.Item == returnComposer && action.Key == (Keys.Alt | Keys.W)) &&
                    !actions.Any(action => action.Id.StartsWith("File > Return to composer")),
                    "Keyboard registry and command palette identify the moved Navigate action");
                foreach (var action in actions.Where(a => a.Id.StartsWith("Navigate >",
                    StringComparison.Ordinal) && a.Item.Owner != null))
                    Check(action.Item.ShortcutKeys == action.Key && action.Item.ShowShortcutKeys &&
                        (action.Key == Keys.None || action.Item.AccessibleName.Contains(
                            "shortcut " + ReaderShortcutAction.KeyText(action.Key))),
                        "Assigned Navigate shortcut is displayed: " + action.DisplayId);
                var findAction = actions.Single(a => a.Id == "Navigate > Find a marking...");
                var custom = Keys.Control | Keys.Alt | Keys.Shift | Keys.F11;
                Check(actions.All(a => a == findAction || a.Key != custom),
                    "Test custom key is available");
                findAction.Key = custom;
                typeof(ReaderForm).GetMethod("ApplyReaderShortcuts", Private).Invoke(reader, null);
                Check(find.ShortcutKeys == custom &&
                    find.ShortcutKeyDisplayString == "Ctrl+Alt+Shift+F11",
                    "Find a marking displays a changed user assignment");
                findAction.Key = Keys.Control | Keys.Shift | Keys.G;
                typeof(ReaderForm).GetMethod("ApplyReaderShortcuts", Private).Invoke(reader, null);

                var chart = new BeatChart { Title = "Navigate menu check",
                    SourceText = "Supplied score" };
                chart.Beats.Add(new BeatStep { Bar = 1, Beat = 1, PlaybackQuarter = 0,
                    SpokenText = "C4 quarter" });
                chart.Beats.Add(new BeatStep { Bar = 2, Beat = 1, PlaybackQuarter = 4,
                    SpokenText = "D4 quarter" });
                chart.Beats[0].PlaybackNotes.Add(new PlaybackNote { Midi = 60,
                    Duration = 1, SourceStaff = "1", SourceVoice = "1" });
                chart.Beats[1].PlaybackNotes.Add(new PlaybackNote { Midi = 62,
                    Duration = 1, SourceStaff = "1", SourceVoice = "1" });
                typeof(ReaderForm).GetMethod("DisplayBeatChart", Private).Invoke(reader,
                    new object[] { chart, Path.GetFullPath("navigate-menu.musicxml"), false });
                reader.Show(); Application.DoEvents();
                Item(navigate, "Music source or score summary").PerformClick();
                Check(((Control)Field(reader, "sourceBox")).Focused,
                    "Music source focuses its readable text");
                Item(navigate, "Beats and chords: return to score").PerformClick();
                Check(((Control)Field(reader, "eventList")).Focused,
                    "Return to score focuses the selected music");
                Item(navigate, "Explanation of current beat").PerformClick();
                Check(((Control)Field(reader, "detailBox")).Focused,
                    "Explanation focuses its readable text");
                Check(Key(reader, Keys.Shift | Keys.F11),
                    "Shift+F11 invokes the latest message command directly");
                Application.DoEvents();
                var report = Application.OpenForms.OfType<Form>().FirstOrDefault(form =>
                    form.Text == "SpeakTab - Reader status");
                Check(report != null && report.Visible,
                    "Latest message opens a readable report");
                report.Close();
                Item(navigate, "Next measure").PerformClick();
                Check((int)typeof(ReaderForm).GetMethod("SelectedGlobalIndex", Private)
                    .Invoke(reader, null) == 1,
                    "Next measure selects the next measure");
                Check(Key(reader, Keys.Control | Keys.Shift | Keys.Up) &&
                    (int)typeof(ReaderForm).GetMethod("SelectedGlobalIndex", Private)
                        .Invoke(reader, null) == 0 &&
                    Key(reader, Keys.Control | Keys.Shift | Keys.Down) &&
                    (int)typeof(ReaderForm).GetMethod("SelectedGlobalIndex", Private)
                        .Invoke(reader, null) == 1,
                    "Direct cross-staff keys move one beat backward and forward");
                bool findOpened = false, findFocused = false;
                using (var timer = new Timer { Interval = 25 })
                {
                    timer.Tick += delegate
                    {
                        var dialog = Application.OpenForms.OfType<Form>()
                            .FirstOrDefault(form => form.Text == "Find a marking");
                        if (dialog == null) return;
                        findOpened = true;
                        findFocused = dialog.Controls.OfType<TableLayoutPanel>()
                            .SelectMany(panel => panel.Controls.OfType<ListBox>())
                            .Any(list => list.AccessibleName == "Marking and direction" &&
                                list.Focused);
                        timer.Stop();
                        dialog.DialogResult = DialogResult.Cancel;
                        dialog.Close();
                    };
                    timer.Start();
                    find.PerformClick();
                }
                Check(findOpened && findFocused,
                    "Find a marking opens its choice list with focus");
                using (var composer = new ScoreComposerForm())
                {
                    typeof(ReaderForm).GetField("composerWindow", Private).SetValue(reader, composer);
                    composer.Show(reader); Application.DoEvents();
                    typeof(ReaderForm).GetMethod("TrackOpenComposer", Private).Invoke(reader, null);
                    var tabs = (TabControl)Field(reader, "openWindowTabs");
                    Check(tabs.Visible && tabs.TabPages.Count == 2 &&
                        tabs.TabPages[0].AccessibleName == "Reader tab" &&
                        tabs.TabPages[1].AccessibleName == "Open Composer tab",
                        "Opening Composer exposes a clear Reader and Open Composer tab pair");
                    var score = (ComposerDocument)typeof(ScoreComposerForm)
                        .GetField("score", Private).GetValue(composer);
                    score.Settings.Title = "Unfinished composition remains open";
                    reader.Activate(); Application.DoEvents();
                    string screenshot = Path.Combine(Directory.GetCurrentDirectory(),
                        "CheckOutput188Menu", "Reader-open-composer-tab.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(screenshot));
                    using (var bitmap = new Bitmap(reader.Width, reader.Height))
                    {
                        reader.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
                        bitmap.Save(screenshot);
                    }
                    tabs.SelectedIndex = 1; Application.DoEvents();
                    Console.WriteLine("Composer tab activation: same=" +
                        Object.ReferenceEquals(Field(reader, "composerWindow"), composer) +
                        ", title=" + score.Settings.Title + ", visible=" + composer.Visible +
                        ", active=" + (Form.ActiveForm == null ? "none" : Form.ActiveForm.Text) +
                        ", selected=" + tabs.SelectedIndex);
                    Check(Object.ReferenceEquals(Field(reader, "composerWindow"), composer) &&
                        score.Settings.Title == "Unfinished composition remains open" &&
                        composer.Visible && tabs.SelectedIndex == 1,
                        "Open Composer tab activates the same unfinished composition");
                    reader.Activate(); Application.DoEvents();
                    Item(navigate, "Return to open Composer (W)").PerformClick(); Application.DoEvents();
                    Check(Object.ReferenceEquals(Field(reader, "composerWindow"), composer) &&
                        composer.Visible && score.Settings.Title == "Unfinished composition remains open",
                        "Navigate Return to open Composer activates the same window");
                    reader.Activate(); Application.DoEvents();
                    Check(Key(reader, Keys.Alt | Keys.W) &&
                        Object.ReferenceEquals(Field(reader, "composerWindow"), composer) &&
                        score.Settings.Title == "Unfinished composition remains open",
                        "Alt+W keeps its direct return to the same Composer");
                    composer.Close(); Application.DoEvents();
                    Check(tabs.TabPages.Count == 1 && !tabs.Visible &&
                        Field(reader, "composerWindow") == null,
                        "Closing Composer removes its open tab");
                }
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
    }

    private static object Field(object target, string name)
    { return target.GetType().GetField(name, Private).GetValue(target); }

    private static bool Key(ReaderForm reader, Keys key)
    {
        var args = new object[] { new Message(), key };
        return (bool)typeof(ReaderForm).GetMethod("ProcessCmdKey", Private)
            .Invoke(reader, args);
    }

    private static ToolStripMenuItem Item(ToolStripMenuItem parent, string name)
    { return parent.DropDownItems.OfType<ToolStripMenuItem>().Single(item => Plain(item) == name); }

    private static string Plain(ToolStripMenuItem item)
    { return item.Text.Replace("&", ""); }

    private static char Mnemonic(ToolStripMenuItem item)
    {
        int at = item.Text.IndexOf('&');
        return at < 0 ? '\0' : Char.ToUpperInvariant(item.Text[at + 1]);
    }

    private static void CheckMenuAccess(ToolStripMenuItem parent, string route)
    {
        var entries = parent.DropDownItems.OfType<ToolStripMenuItem>().ToArray();
        Check(entries.All(item => Mnemonic(item) != '\0' &&
            !String.IsNullOrWhiteSpace(item.AccessibleName) &&
            (item.AccessibleDescription ?? "").Contains("Menu keys " + route +
                ", then " + Mnemonic(item))),
            route + " lists each action with an accessible key and description");
        Check(entries.Select(Mnemonic).Distinct().Count() == entries.Length,
            route + " has no duplicate access letters");
        foreach (var child in entries.Where(item => item.DropDownItems.OfType<ToolStripMenuItem>().Any()))
            CheckMenuAccess(child, route + ", then " + Mnemonic(child));
    }

    private static void Check(bool passed, string description)
    {
        if (!passed) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }
}
