using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class CommandPalette188Probe
{
    private static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    private static void Check(bool value, string name)
    {
        if (!value) throw new Exception(name);
        Console.WriteLine("PASS: " + name);
    }

    private static object Field(object target, string name)
    { return target.GetType().GetField(name, Private).GetValue(target); }

    private static IEnumerable<Control> All(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (Control nested in All(child)) yield return nested;
        }
    }

    private static CommandPaletteEntry Entry(CommandPaletteForm palette, string path)
    { return palette.Commands.Single(command => command.CanRun && command.Location == path); }

    private static void CheckKeys(CommandPaletteForm palette, string path, params string[] expected)
    {
        var entry = Entry(palette, path);
        Check(expected.All(key => entry.Keys.Contains(key)),
            path + " shows " + String.Join(" and ", expected));
    }

    private static void CheckItalianComposerChoice(ScoreComposerForm composer)
    {
        var locale = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale", true);
        var select = locale.GetMethod("Select", BindingFlags.Static | BindingFlags.NonPublic);
        select.Invoke(null, new object[] { "it-IT" });
        try
        {
            Exception failure = null;
            bool accepted = false;
            using (var timer = new Timer { Interval = 25 })
            {
                timer.Tick += delegate {
                    var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form =>
                        form.Owner == composer && All(form).OfType<ListBox>().Any());
                    if (dialog == null) return;
                    timer.Stop();
                    try
                    {
                        var list = All(dialog).OfType<ListBox>().Single();
                        var choice = list.Items.Cast<object>().FirstOrDefault(item =>
                            item.ToString() == "Aggiungi armonico di chitarra");
                        Check(choice != null, "Composer command displays its Italian label");
                        list.SelectedItem = choice;
                        var accept = (Func<bool>)dialog.GetType().GetField("Accept").GetValue(dialog);
                        accepted = accept();
                    }
                    catch (Exception error) { failure = error; }
                    finally { dialog.Close(); }
                };
                timer.Start();
                typeof(ScoreComposerForm).GetMethod("ShowComposerCommands", Private)
                    .Invoke(composer, null);
                timer.Stop();
            }
            if (failure != null) throw failure;
            Check(accepted, "Translated Composer command retains its action identity");
        }
        finally { select.Invoke(null, new object[] { "en-US" }); }
    }

    private static void Run(ReaderForm reader, string path)
    {
        using (var palette = new CommandPaletteForm(reader, reader.MainMenuStrip))
        {
            palette.Show(reader); Application.DoEvents();
            var list = (ListBox)Field(palette, "results");
            int selected = list.Items.Cast<CommandPaletteEntry>().ToList()
                .FindIndex(entry => entry.CanRun && entry.Location == path);
            Check(selected >= 0, "Palette can select " + path);
            list.SelectedIndex = selected;
            typeof(CommandPaletteForm).GetMethod("RunSelection", Private).Invoke(palette, null);
            Application.DoEvents();
        }
    }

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
                reader.Show(); Application.DoEvents();
                using (var palette = new CommandPaletteForm(reader, reader.MainMenuStrip))
                {
                    var runnable = palette.Commands.Where(command => command.CanRun).ToArray();
                    Check(runnable.Select(command => command.Location).Distinct().Count() == runnable.Length,
                        "Every visible runnable menu path appears once");
                    Check(runnable.All(command => command.Keys.Contains("Alt+")),
                        "Every runnable menu entry exposes its actual Alt menu route");
                    Check(!runnable.Any(command => command.Location.Contains("Other music commands") ||
                        command.Location.StartsWith("File > Return to composer") ||
                        command.Location.StartsWith("File > Open saved reading")),
                        "Removed and renamed File labels do not linger in the palette");
                    CheckKeys(palette, "Navigate > Reader status: latest message",
                        "Shift+F11", "Alt+N,R");
                    CheckKeys(palette, "File > Edit as composition...",
                        "Ctrl+Alt+E", "Alt+F,E");
                    CheckKeys(palette, "Navigate > Move by beat across all staves > Previous beat",
                        "Ctrl+Shift+Up", "Alt+N,S,P");
                    CheckKeys(palette, "Navigate > Move by beat across all staves > Next beat",
                        "Ctrl+Shift+Down", "Alt+N,S,N");
                    CheckKeys(palette, "Navigate > Return to open Composer (W)",
                        "Alt+W", "Alt+N,W");
                    CheckKeys(palette, "Navigate > Find a marking...",
                        "Ctrl+Shift+G", "Alt+N,A");
                    CheckKeys(palette, "Help > Guided tutorials...",
                        "Ctrl+Shift+H", "Alt+H,G");
                    CheckKeys(palette, "Help > User guide",
                        "Ctrl+Shift+U", "Alt+H,U");
                    Check(!palette.Commands.Any(command => command.Location ==
                        "Help > Help for focused control"),
                        "F1 help is not a visible menu command");
                    CheckKeys(palette, "Help > Keyboard commands",
                        "Alt+H,K");
                    CheckKeys(palette, "Help > Find a command...",
                        "Ctrl+Alt+P", "Alt+H,F");
                    Check(palette.Commands.Any(command => !command.CanRun &&
                        command.Name == "Confirm selected musical part" &&
                        command.Note.Contains("Alt+N, then 1")) &&
                        !palette.Commands.Any(command => command.Note.Contains("Other music commands") ||
                            command.Note.Contains("Alt+N, then 2")),
                        "Contextual notes use current menu names and the Alt+N,1 part route");
                }

                var actions = (List<ReaderShortcutAction>)Field(reader, "readerShortcutActions");
                var find = actions.Single(action => action.Id == "Navigate > Find a marking...");
                var original = find.Key;
                find.Key = Keys.Control | Keys.Alt | Keys.Shift | Keys.F11;
                typeof(ReaderForm).GetMethod("ApplyReaderShortcuts", Private).Invoke(reader, null);
                using (var customized = new CommandPaletteForm(reader, reader.MainMenuStrip))
                {
                    var entry = Entry(customized, "Navigate > Find a marking...");
                    Check(entry.Keys.Contains("Ctrl+Alt+Shift+F11") &&
                        !entry.Keys.Contains("Ctrl+Shift+G"),
                        "Palette follows a customized optional key, not its old default");
                }
                find.Key = original;
                typeof(ReaderForm).GetMethod("ApplyReaderShortcuts", Private).Invoke(reader, null);

                var chart = new BeatChart { Title = "Palette navigation", SourceText = "Test score" };
                chart.Beats.Add(new BeatStep { Bar = 1, Beat = 1, PlaybackQuarter = 0,
                    SpokenText = "C4 quarter" });
                chart.Beats.Add(new BeatStep { Bar = 2, Beat = 1, PlaybackQuarter = 4,
                    SpokenText = "D4 quarter" });
                chart.Beats[0].PlaybackNotes.Add(new PlaybackNote { Midi = 60,
                    Duration = 1, SourceStaff = "1", SourceVoice = "1" });
                chart.Beats[1].PlaybackNotes.Add(new PlaybackNote { Midi = 62,
                    Duration = 1, SourceStaff = "1", SourceVoice = "1" });
                typeof(ReaderForm).GetMethod("DisplayBeatChart", Private).Invoke(reader,
                    new object[] { chart, Path.GetFullPath("palette-check.musicxml"), false });
                Run(reader, "Navigate > Move by beat across all staves > Next beat");
                Check((int)typeof(ReaderForm).GetMethod("SelectedGlobalIndex", Private)
                    .Invoke(reader, null) == 1,
                    "Selecting Next beat in the palette moves the Reader forward");
                Run(reader, "Navigate > Move by beat across all staves > Previous beat");
                Check((int)typeof(ReaderForm).GetMethod("SelectedGlobalIndex", Private)
                    .Invoke(reader, null) == 0,
                    "Selecting Previous beat in the palette moves the Reader back");
                Run(reader, "Navigate > Reader status: latest message");
                var status = Application.OpenForms.Cast<Form>().FirstOrDefault(form =>
                    form.Text == "SpeakTab - Reader status");
                Check(status != null && status.Visible,
                    "Selecting Latest message opens its readable status window");
                status.Close();

                bool findOpened = false;
                using (var timer = new Timer { Interval = 25 })
                {
                    timer.Tick += delegate {
                        var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form =>
                            form.Text == "Find a marking");
                        if (dialog == null) return;
                        findOpened = true; timer.Stop(); dialog.Close();
                    };
                    timer.Start();
                    Run(reader, "Navigate > Find a marking...");
                }
                Check(findOpened, "Selecting Find a marking opens its dialog");

                string sampleFolder = Environment.GetEnvironmentVariable("SPEAKTAB_SAMPLES") ?? "Samples";
                string sample = Path.GetFullPath(Path.Combine(sampleFolder, "01-Piano.musicxml"));
                Check(File.Exists(sample), "Original piano sample is available for edit import");
                typeof(ReaderForm).GetField("currentPath", Private).SetValue(reader, sample);
                bool editReviewOpened = false;
                using (var timer = new Timer { Interval = 25 })
                {
                    timer.Tick += delegate {
                        var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form =>
                            form.Text == "Review editable music copy");
                        if (dialog == null) return;
                        editReviewOpened = true; timer.Stop(); dialog.Close();
                    };
                    timer.Start();
                    Run(reader, "File > Edit as composition...");
                    var deadline = DateTime.UtcNow.AddSeconds(5);
                    while (!editReviewOpened && DateTime.UtcNow < deadline)
                    {
                        Application.DoEvents();
                        System.Threading.Thread.Sleep(20);
                    }
                    timer.Stop();
                }
                Check(editReviewOpened,
                    "Selecting Edit as composition starts the Reader's editable-copy review");

                Run(reader, "Help > Guided tutorials...");
                var tutorials = Application.OpenForms.OfType<TutorialsForm>()
                    .FirstOrDefault(form => form.Visible);
                Check(tutorials != null,
                    "Selecting Guided tutorials opens the Reader's learning window");
                tutorials.Close();

                using (var composer = new ScoreComposerForm())
                {
                    typeof(ReaderForm).GetField("composerWindow", Private).SetValue(reader, composer);
                    composer.Show(reader); Application.DoEvents();
                    typeof(ReaderForm).GetMethod("TrackOpenComposer", Private).Invoke(reader, null);
                    var score = (ComposerDocument)Field(composer, "score");
                    score.Settings.Title = "Keep this same composition";
                    reader.Activate(); Application.DoEvents();
                    Run(reader, "Navigate > Return to open Composer (W)");
                    Check(Object.ReferenceEquals(Field(reader, "composerWindow"), composer) &&
                        score.Settings.Title == "Keep this same composition" && composer.Visible,
                        "Selecting Return to open Composer keeps the same unfinished score");

                    var composerFile = composer.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                        .Single(item => item.Text.Replace("&", "") == "File");
                    Check(!composerFile.DropDownItems.OfType<ToolStripMenuItem>().Any(item =>
                        item.Text.Contains("Edit as composition")) &&
                        !composer.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                            .Single(item => item.Text.Replace("&", "") == "Navigate")
                            .DropDownItems.OfType<ToolStripMenuItem>()
                            .Any(item => item.Text.Contains("Return to open Composer")),
                        "Composer menu omits misleading Reader-only Edit and Return actions");
                    Check(composerFile.DropDownItems.OfType<ToolStripMenuItem>()
                        .Single(item => item.Text.Replace("&", "").StartsWith("Open practice demo"))
                            .ShortcutKeyDisplayString == "Reader: Ctrl+D" &&
                        composer.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                            .Single(item => item.Text.Replace("&", "") == "Navigate")
                            .DropDownItems.OfType<ToolStripMenuItem>()
                            .Single(item => item.Text.Replace("&", "").StartsWith("Reader status"))
                            .ShortcutKeyDisplayString == "Reader: Shift+F11",
                        "Composer menu labels delegated Reader shortcuts as Reader-only");
                    var saveAs = composerFile.DropDownItems.OfType<ToolStripMenuItem>()
                        .Single(item => item.Name == "ComposerSaveAs");
                    Check(saveAs.ShortcutKeyDisplayString == "Ctrl+Shift+S" &&
                        saveAs.AccessibleDescription.Contains("Menu keys Alt F, then X"),
                        "Composer Save as displays Ctrl+Shift+S and Alt+F,X");
                    var composerScore = new ComposerDocument();
                    composerScore.Events.Add(new ComposerEvent {
                        Id = "one", PartId = composerScore.Parts[0].Id,
                        Measure = 1, Beat = 1, Staff = 1, Voice = 1,
                        Duration = "quarter",
                        Pitches = new List<ComposerPitch> { new ComposerPitch { Name = "C4" } }
                    });
                    typeof(ScoreComposerForm).GetField("score", Private).SetValue(composer, composerScore);
                    typeof(ScoreComposerForm).GetMethod("RefreshScore", Private).Invoke(composer, null);
                    ((Control)Field(composer, "events")).Focus();
                    bool editOpened = false;
                    using (var timer = new Timer { Interval = 25 })
                    {
                        timer.Tick += delegate {
                            var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form =>
                                form != composer && form != reader && form.Text.Contains("Edit musical"));
                            if (dialog == null) return;
                            editOpened = true; timer.Stop(); dialog.Close();
                        };
                        timer.Start();
                        bool handled = (bool)typeof(ScoreComposerForm).GetMethod("ProcessCmdKey", Private)
                            .Invoke(composer, new object[] { new Message(), Keys.Control | Keys.Alt | Keys.E });
                        Check(handled, "Composer handles Ctrl+Alt+E in its own key dispatcher");
                    }
                    Check(editOpened, "Composer Ctrl+Alt+E opens selected event editing");

                    bool commandsOpened = false;
                    using (var timer = new Timer { Interval = 25 })
                    {
                        timer.Tick += delegate {
                            var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form =>
                                form.Text == "Composer commands");
                            if (dialog == null) return;
                            var list = All(dialog).OfType<ListBox>().FirstOrDefault(control =>
                                control.AccessibleName == "Matching Composer commands");
                            if (list == null) return;
                            var names = list.Items.Cast<object>().Select(item => item.ToString()).ToArray();
                            commandsOpened = names.Any(name => name.Contains("Choose notes and rhythm (Ctrl+E)")) &&
                                names.Any(name => name.Contains("Describe music to add or change (Ctrl+D)")) &&
                                names.Any(name => name.Contains("Edit selected event (Ctrl+Alt+E)")) &&
                                names.Any(name => name.Contains("Read score in SpeakTab (Ctrl+Alt+Enter)")) &&
                                names.Any(name => name.Contains("Lyrics at selected note (Ctrl+L)")) &&
                                !names.Any(name => name.Contains("File >") || name.Contains("Other music commands"));
                            timer.Stop(); dialog.Close();
                        };
                        timer.Start();
                        typeof(ScoreComposerForm).GetMethod("ShowComposerCommands", Private)
                            .Invoke(composer, null);
                    }
                    Check(commandsOpened,
                        "Composer Ctrl+K lists its own current keys without stale Reader File routes");
                    CheckItalianComposerChoice(composer);
                    typeof(ScoreComposerForm).GetField("dirty", Private).SetValue(composer, false);
                    composerFile.DropDownItems.OfType<ToolStripMenuItem>()
                        .Single(item => item.Text.Replace("&", "") == "Exit").PerformClick();
                    Application.DoEvents();
                    Check(!composer.Visible && reader.Visible,
                        "Composer File > Exit closes Composer and leaves Reader open");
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
}
