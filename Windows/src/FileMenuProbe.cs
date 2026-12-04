using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Xml;
using AccessibleGuitarTabReader;

class FileMenuProbe
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
    private const BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic;

    private static void Check(bool valid, string message)
    {
        if (!valid) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    [STAThread]
    static int Main()
    {
        string config = Path.Combine(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT"), "file-menu-shortcuts.json");
        var existingRepair = Keys.Control | Keys.Shift | Keys.F11;
        var existingOtherFile = Keys.Control | Keys.Alt | Keys.Shift | Keys.F11;
        var existingShow = Keys.Control | Keys.Shift | Keys.F12;
        var existingCopy = Keys.Control | Keys.Alt | Keys.Shift | Keys.F12;
        var existingExport = Keys.Control | Keys.Alt | Keys.Shift | Keys.F8;
        var existingBraille = Keys.Control | Keys.Alt | Keys.Shift | Keys.F9;
        File.WriteAllText(config, "{\"File > Remediate current file with AI...\":" + (int)existingRepair +
            ",\"File > Remediate another file with AI...\":" + (int)existingOtherFile +
            ",\"File > Show saved reading in folder\":" + (int)existingShow +
            ",\"File > Copy saved reading path\":" + (int)existingCopy +
            ",\"File > Export reading copy as text, Markdown or HTML...\":" + (int)existingExport +
            ",\"File > Export textual braille BRF...\":" + (int)existingBraille + "}");
        typeof(ReaderForm).GetField("ShortcutSettingsPathOverride", Static).SetValue(null, config);
        using (var reader = ReaderProbeSetup.Create())
        {
            var menu = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().ToArray();
            var file = menu[0];
            var commands = file.DropDownItems.OfType<ToolStripMenuItem>().ToArray();
            Console.WriteLine("File commands: " + String.Join(" | ",
                commands.Select(item => item.Text + "=" + item.ShortcutKeys)));
            string access = String.Concat(commands.Select(item => item.Text[item.Text.IndexOf('&') + 1]));
            Check(commands.Length == 12 && access.ToUpperInvariant() == "OS7JEDF890LI",
                "File omits the library entry and keeps its other access keys");
            Check(!commands.Any(item => item.Text.Replace("&", "").StartsWith("Open saved reading")) &&
                !commands.Any(item => item.Text.Replace("&", "").StartsWith("Return to composer")) &&
                !commands.Any(item => item.Text.Replace("&", "").StartsWith("My readings")),
                "Visible File menu has no saved-reading library or duplicate open command");
            var edit = commands.Single(item => item.Text.Replace("&", "").StartsWith("Edit as composition"));
            Check(edit.ShortcutKeys == (Keys.Control | Keys.Alt | Keys.E) &&
                edit.AccessibleName.Contains("shortcut Ctrl+Alt+E") &&
                edit.AccessibleDescription.Contains("Menu keys Alt F, then E"),
                "Edit as composition shows Ctrl+Alt+E and Alt+F,E");
            var oldFileCommands = (IDictionary<char, ToolStripMenuItem>)file.DropDown.GetType()
                .GetField("previousCommands", Instance).GetValue(file.DropDown);
            Check(!oldFileCommands.ContainsKey('5') && !oldFileCommands.ContainsKey('E'),
                "Former File 5 and hidden E aliases do not override Edit as composition");
            var settings = menu.Single(item => item.Text.Replace("&", "") == "Settings");
            var savedReadings = settings.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Replace("&", "") == "Saved readings");
            var savedPath = savedReadings.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Replace("&", "") == "Saved reading path");
            var folderChoice = savedReadings.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Replace("&", "") == "Choose saved readings folder...");
            Check(savedReadings.AccessibleDescription.Contains("Menu keys Alt S, then S") &&
                savedPath.ShortcutKeys == (Keys.Control | Keys.D5) &&
                savedPath.AccessibleDescription.Contains("Menu keys Alt S, then S, then P") &&
                folderChoice.AccessibleDescription.Contains("Menu keys Alt S, then S, then F"),
                "Ctrl+5 and both Settings menu keyboard routes are available");
            Check(!menu[1].DropDownItems.OfType<ToolStripMenuItem>().Any(item =>
                item.Text.Replace("&", "") == "Saved reading path"),
                "Saved reading path is no longer a Navigate action");
            var repair=commands.Single(item=>item.Text.Replace("&", "").StartsWith("PDF and score repair"));
            var directFind=commands.Single(item=>item.Name=="FileFindMusic");
            var find=commands.Single(item=>item.Text.Replace("&", "").StartsWith("Find tabs or notation; import web music"));
            Check(directFind.Text=="&Find music..." && !directFind.HasDropDownItems &&
                directFind.AccessibleName.StartsWith("Find music") && directFind.AccessibleDescription.Contains("Alt F, then F"),
                "File Find music opens directly with Alt+F, then F");
            Check(find.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.Text.Replace("&", "").StartsWith("Find song tabs and chord charts") && item.ShortcutKeys==Keys.F2) &&
                find.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.Text.Replace("&", "").StartsWith("Find notation") && item.ShortcutKeys==(Keys.Control|Keys.Shift|Keys.F)) &&
                commands.Any(item=>item.Text.Replace("&", "").StartsWith("Open practice demo") && item.ShortcutKeys==(Keys.Control|Keys.D)) &&
                find.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.Text.Replace("&", "").StartsWith("Import tab from web address")),
                "Specific search and web import remain grouped while the practice demo is direct");
            Check(new[] { 'F', 'Q', 'I' }.All(key =>
                find.DropDownItems.OfType<ToolStripMenuItem>().Any(item =>
                    item.Text.IndexOf("&" + key, StringComparison.OrdinalIgnoreCase)>=0 && item.AccessibleDescription.Contains("Alt F, then 8, then " + key))),
                "Specific search and import routes retain their access keys and spoken descriptions");
            var findAliases=(IDictionary<char, ToolStripMenuItem>)find.DropDown.GetType()
                .GetField("oldCommands",Instance).GetValue(find.DropDown);
            Check(findAliases['D']==commands.Single(item=>item.Text.Replace("&", "").StartsWith("Open practice demo")),
                "Old Alt+F,8,D still opens the now-direct practice demo");
            Check(repair.DropDownItems.OfType<ToolStripMenuItem>().Single(item => item.Text.Replace("&", "").StartsWith("Repair with AI")).ShortcutKeys == existingRepair,
                "An existing custom shortcut for current-file repair follows the renamed command");
            Check(repair.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.Text.Replace("&", "").StartsWith("Review repair notes")) &&
                !repair.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.Text.Contains("Acknowledge")) &&
                !repair.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.Text.Contains("Ask about or correct")),
                "Repair notes can be reviewed without an acknowledgment or misplaced reading question");
            Check(commands[0].Text == "&Open file..." && commands[0].ShortcutKeys == (Keys.Control | Keys.O) &&
                !repair.DropDownItems.OfType<ToolStripMenuItem>().Any(item =>
                    item.Text.Contains("sc&anned music") || item.Text.StartsWith("Open repaired")),
                "One visible Open handles all file types and the repair group contains only repair tasks");
            var reference = commands.Single(item => item.Text == "Manage reference fi&le...");
            var clipboard = commands.Single(item => item.Text.Replace("&", "").StartsWith("Use tabs and chord charts from the clipboard"));
            var matchChords = clipboard.DropDownItems.OfType<ToolStripMenuItem>().Single(item => item.Text == "Mat&ch copied chords to score");
            Check(reference.AccessibleDescription.Contains("tab, score, chord or lyric") &&
                matchChords.ShortcutKeys == (Keys.Control | Keys.Shift | Keys.A) &&
                matchChords.AccessibleDescription.Contains("does not attach a reference file"),
                "One reference manager accepts music files while chord matching keeps its original separate key");
            var shortcutActions=(IEnumerable<ReaderShortcutAction>)typeof(ReaderForm)
                .GetField("readerShortcutActions",Instance).GetValue(reader);
            Check(shortcutActions.Any(action => action.Id == "File > Attach copied chord chart to score" && action.Item == matchChords) &&
                shortcutActions.Any(action => action.Id == "File > Companion chord or lyric sheet..." && action.Item == reference),
                "Legacy saved shortcut identities follow both renamed visible controls");
            var review=shortcutActions.Single(action=>action.Id=="Ask or correct reading text (Ctrl+R)");
            Check(review.Key==(Keys.Control|Keys.R) && review.Item.Owner==null,
                "The older reading review keeps Ctrl+R without a File menu entry");
            var saveFile = commands.Single(item => item.Text.StartsWith("&Save file"));
            Check(saveFile.ShortcutKeys == (Keys.Control | Keys.S) &&
                saveFile.AccessibleDescription.Contains("original music file is unchanged"),
                "Save file keeps Ctrl+S and explains that the source is unchanged");
            var choosePart = menu[1].DropDownItems.OfType<ToolStripMenuItem>().Single(item => item.Text.StartsWith("Choose musical part"));
            Check(choosePart.Text.Contains("(&1)") && choosePart.ShortcutKeys == (Keys.Control | Keys.T),
                "Navigate exposes the part chooser with its original direct shortcut");
            var aliases = (IDictionary<char, ToolStripMenuItem>)file.DropDown.GetType().GetField("previousCommands", Instance).GetValue(file.DropDown);
            var repairAnother = shortcutActions.Single(action =>
                action.Item.Text == "Repair a&nother file with AI...");
            Check(!aliases.ContainsKey('E') && !aliases.ContainsKey('5') &&
                repair.DropDownItems.OfType<ToolStripMenuItem>().Contains(repairAnother.Item) &&
                repairAnother.Item.Text == "Repair a&nother file with AI..." &&
                repairAnother.Item.AccessibleDescription.Contains("Alt F, then 9, then N") &&
                repairAnother.Key == existingOtherFile && aliases['T'] == choosePart &&
                aliases['H'].ShortcutKeys == existingShow && aliases['Y'].ShortcutKeys == existingCopy &&
                aliases['W'].ShortcutKeys == existingExport && aliases['U'].ShortcutKeys == existingBraille,
                "Other-file repair is visible at Alt+F,9,N and keeps its custom shortcut");
            Check(aliases['G'].Text.Replace("&", "").StartsWith("My readings") &&
                aliases['V'].ShortcutKeys == (Keys.Alt | Keys.Shift | Keys.O) &&
                aliases['2'].ShortcutKeys == (Keys.Alt | Keys.W) &&
                aliases['3'].Text.StartsWith("Export MIDI") && aliases['6'].Text.StartsWith("Export Guitar Pro as MusicXML"),
                "Existing File G, V, 2, 3 and 6 routes keep their actions");
            CheckExportChoices(reader,commands.Single(item=>item.Name=="FileExport"),"Export music files",3,"MusicXML from Guitar Pro");
            using (var composer = new ScoreComposerForm())
            {
                composer.Owner = reader;
                typeof(ScoreComposerForm).GetMethod("InstallMenus", Instance).Invoke(composer, null);
                var cloned = (ToolStripMenuItem)composer.MainMenuStrip.Items[0];
                Check(cloned.DropDown.GetType() == file.DropDown.GetType(), "Composer keeps the same File key routes");
                Check(cloned.DropDownItems.OfType<ToolStripMenuItem>().Count()==file.DropDownItems.OfType<ToolStripMenuItem>().Count()&&
                    cloned.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.Name=="ComposerSaveAs")&&
                    !cloned.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.Text.Contains("Edit as composition")),
                    "Composer adds Save as without the misleading Reader-only Edit as composition action");
                CheckExportChoices(composer,cloned.DropDownItems.OfType<ToolStripMenuItem>().Single(item=>item.Name=="FileExport"),
                    "Export composition",3,"MusicXML score");
            }
            CheckNativeMnemonics(file.DropDown.GetType());
            CheckMusicPicker();
            CheckSavedReadingActions(reader);
            CheckNotesOnScore(reader);
            CheckReadingFormats(reader);
        }
        CheckSaveMenuAvailability();
        CheckEditMnemonicDispatch();
        return 0;
    }

    private static void CheckSaveMenuAvailability()
    {
        using (var reader = ReaderProbeSetup.Create())
        {
            reader.Show();
            Application.DoEvents();
            var file = (ToolStripMenuItem)reader.MainMenuStrip.Items[0];
            var saveFile = file.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.StartsWith("&Save file"));
            var edit = file.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Contains("Edit as composition"));
            var repair = file.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Contains("PDF and score repair"));
            var correct = repair.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Contains("Correct music in a copy"));
            var notes = repair.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Contains("Review repair notes"));
            var clipboard = file.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Contains("Use tabs and chord charts"));
            var match = clipboard.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Contains("copied chords"));
            OpenFileMenu(file);
            Check(file.DropDown.Visible && !saveFile.Visible && saveFile.Enabled,
                "File hides Save file when no reading is open without disabling Ctrl+S");
            Check(!edit.Enabled && !correct.Enabled && !notes.Enabled && !match.Enabled,
                "Current-score-only commands are unavailable before a reading opens");
            file.HideDropDown();
            string path = Path.Combine(Path.GetTempPath(), "SpeakTab-menu-reading-" +
                Guid.NewGuid().ToString("N") + ".txt");
            File.WriteAllText(path, "Menu probe\ne|--0--2--|\nB|--------|\nG|--------|\nD|--------|\nA|--------|\nE|--------|");
            reader.OpenPath(path);
            var loading = typeof(ReaderForm).GetField("loadingFile", Instance);
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while ((bool)loading.GetValue(reader) && DateTime.UtcNow < deadline)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
            }
            Check(!(bool)loading.GetValue(reader) &&
                (bool)typeof(ReaderForm).GetMethod("HasReading", Instance).Invoke(reader, null),
                "Synthetic music opens before checking the active File menu");
            OpenFileMenu(file);
            Check(file.DropDown.Visible && saveFile.Visible,
                "File shows Save file after a reading opens");
            Check(!edit.Enabled && !correct.Enabled && notes.Enabled && !match.Enabled,
                "Text reading enables repair-notes review but not score-only commands");
            file.HideDropDown();
        }
    }

    private static void CheckEditMnemonicDispatch()
    {
        using (var reader = ReaderProbeSetup.Create())
        {
            reader.Show(); Application.DoEvents();
            string samples = Environment.GetEnvironmentVariable("SPEAKTAB_SAMPLES") ?? "Samples";
            string source = Path.GetFullPath(Path.Combine(samples, "01-Piano.musicxml"));
            Check(File.Exists(source), "Original MusicXML sample is available for File mnemonic check");
            typeof(ReaderForm).GetField("currentPath", Instance).SetValue(reader, source);
            var file = (ToolStripMenuItem)reader.MainMenuStrip.Items[0];
            var edit = file.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Replace("&", "") == "Edit as composition...");
            var repair = file.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Replace("&", "").StartsWith("PDF and score repair"));
            var another = repair.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.Replace("&", "") == "Repair another file with AI...");
            bool editClicked = false, repairClicked = false, reviewOpened = false;
            edit.Click += delegate { editClicked = true; };
            another.Click += delegate { repairClicked = true; };
            OpenFileMenu(file);
            Check(edit.Enabled, "Edit as composition is enabled for MusicXML");
            var mnemonic = file.DropDown.GetType().GetMethod("ProcessMnemonic", Instance);
            using (var timer = new Timer { Interval = 25 })
            {
                timer.Tick += delegate {
                    var review = Application.OpenForms.Cast<Form>().FirstOrDefault(form =>
                        form.Text == "Review editable music copy");
                    if (review == null) return;
                    reviewOpened = true;
                    timer.Stop();
                    review.Close();
                };
                timer.Start();
                bool handled = (bool)mnemonic.Invoke(file.DropDown, new object[] { 'E' });
                var deadline = DateTime.UtcNow.AddSeconds(5);
                while (!reviewOpened && DateTime.UtcNow < deadline)
                {
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(20);
                }
                timer.Stop();
                Console.WriteLine("Mnemonic E result: handled=" + handled +
                    ", edit clicked=" + editClicked + ", review=" + reviewOpened +
                    ", repair clicked=" + repairClicked);
                Check(handled && editClicked && reviewOpened && !repairClicked,
                    "Actual Alt+F,E opens Edit as composition, not other-file repair");
            }
            OpenFileMenu(file);
            Check(!(bool)mnemonic.Invoke(file.DropDown, new object[] { '5' }),
                "Former Alt+F,5 no longer invokes Edit as composition");
            file.HideDropDown();

            // Exercise the real repair submenu's mnemonic dispatcher with a
            // harmless stand-in bearing the visible item's same access text.
            int index = repair.DropDownItems.IndexOf(another);
            using (var sentinel = new ToolStripMenuItem(another.Text))
            {
                bool dispatched = false;
                sentinel.Click += delegate { dispatched = true; };
                repair.DropDownItems.RemoveAt(index);
                repair.DropDownItems.Insert(index, sentinel);
                try
                {
                    repair.ShowDropDown();
                    bool handled = (bool)repair.DropDown.GetType()
                        .GetMethod("ProcessMnemonic", Instance)
                        .Invoke(repair.DropDown, new object[] { 'N' });
                    Check(handled && dispatched,
                        "Actual Alt+F,9,N mnemonic dispatches the visible other-file repair slot");
                }
                finally
                {
                    repair.DropDownItems.Remove(sentinel);
                    repair.DropDownItems.Insert(index, another);
                    repair.HideDropDown();
                }
            }
        }
    }

    private static void CheckExportChoices(Form owner,ToolStripMenuItem command,string title,int count,string first)
    {
        bool verified=false;
        using(var timer=new Timer { Interval=40 })
        {
            timer.Tick+=delegate {
                var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(form=>form.Text==title);
                if(dialog==null)return;
                var list=dialog.Controls.OfType<ListBox>().Single();
                verified=list.AccessibleName=="Export format"&&list.SelectedIndex==0&&
                    list.Items.Count==count&&list.Items[0].ToString().StartsWith(first);
                timer.Stop();
                dialog.DialogResult=DialogResult.Cancel;
                dialog.Close();
            };
            timer.Start();
            command.PerformClick();
            Check(verified, "Export opens one labelled format list with MusicXML first in "+owner.GetType().Name);
        }
    }

    private static void OpenFileMenu(ToolStripMenuItem file)
    {
        file.ShowDropDown();
        Application.DoEvents();
    }

    private static void CheckNativeMnemonics(Type type)
    {
        var actions = new Dictionary<char, ToolStripMenuItem>();
        string pressed = "";
        foreach (char key in "ETHYWU")
        {
            var item = new ToolStripMenuItem(key.ToString());
            item.Click += delegate { pressed += key; };
            actions.Add(key, item);
        }
        using (var host = new Form())
        using (var strip = new MenuStrip())
        {
            var file = new ToolStripMenuItem("&File");
            var menu = (ToolStripDropDown)Activator.CreateInstance(type, Instance, null, new object[] { actions }, null);
            file.DropDown = menu;
            file.DropDownItems.Add(new ToolStripMenuItem("&Open"));
            strip.Items.Add(file);
            host.Controls.Add(strip);
            host.MainMenuStrip = strip;
            host.Show();
            foreach (char key in "ethywu")
            {
                file.ShowDropDown();
                var message = Message.Create(menu.Handle, 0x0102, new IntPtr(key), IntPtr.Zero);
                Check(menu.PreProcessMessage(ref message), "File processes the original " + key + " mnemonic");
            }
            Check(pressed == "ETHYWU", "Each old File key invokes exactly its original action");
        }
        foreach (var item in actions.Values) item.Dispose();
    }

    private static void CheckSavedReadingActions(ReaderForm reader)
    {
        string root = (string)typeof(ReaderForm).GetField("workspaceRootOverride", Instance).GetValue(reader);
        string scorePath = MakeScore(Path.Combine(Path.GetDirectoryName(root), "linked.musicxml"));
        string reading = SavedReadingStore.Encode("", new SavedReadingData { SourceText = "[C]Practice line" });
        string linkedReading=WorkspaceStore.Save(root, new SongWorkspace { Title = "Linked score", Identity = "linked-score", OriginalPath = scorePath }, reading);
        string missingOriginal=Path.Combine(Path.GetDirectoryName(root),"missing-original.musicxml");
        WorkspaceStore.Save(root, new SongWorkspace { Title = "Missing original", Identity = "missing-original", OriginalPath = missingOriginal }, reading);
        WorkspaceStore.Save(root, new SongWorkspace { Title = "Selected reading", Identity = "file-menu-fixture" },
            reading);
        Exception failure = null;
        using (var timer = new Timer { Interval = 40 })
        {
            timer.Tick += delegate
            {
                var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.Text == "My readings");
                if (dialog == null) return;
                timer.Stop();
                try
                {
                    var buttons = dialog.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().ToArray();
                    var show = buttons.SingleOrDefault(b => b.Text == "&Show in folder");
                    var copy = buttons.SingleOrDefault(b => b.Text == "Cop&y path");
                    Check(show != null && copy != null, "My readings assigns Alt+S and Alt+Y to the saved-file actions");
                    Check(show.Enabled && copy.Enabled, "My readings offers folder and path actions for the selected saved file");
                    var showOriginal=buttons.SingleOrDefault(b=>b.Text=="Sho&w linked original in folder");
                    var copyOriginal=buttons.SingleOrDefault(b=>b.Text=="Copy original pa&th");
                    var list = dialog.Controls.OfType<ListBox>().Single();
                    Check(showOriginal!=null && copyOriginal!=null && showOriginal.Enabled && copyOriginal.Enabled,
                        "My readings exposes Alt+W and Alt+T for its linked original file");
                    var source = buttons.Single(b => b.Text == "Open score file (&1)");
                    var resume = buttons.Single(b => b.Text == "R&esume saved reading");
                    Check(source.Enabled && dialog.AcceptButton == resume && resume.Enabled &&
                        list.AccessibleDescription.Contains("Alt+1 opens the linked playable score"),
                        "Enter reopens saved Text while Alt+1 opens its linked score for another part");
                    list.SelectedIndex = 1;
                    Check(!source.Enabled && showOriginal.Enabled && copyOriginal.Enabled &&
                        list.AccessibleDescription.Contains("linked original is missing"),
                        "A missing original keeps its recorded path available for locating it");
                    showOriginal.PerformClick();
                    Check(dialog.Controls.OfType<TextBox>().Single(box=>box.AccessibleName=="Saved reading status").Text
                        .Contains("The saved Text reading can still open"),
                        "Showing a missing original explains that the saved Text reading still works");
                    list.SelectedIndex = 2;
                    Check(!source.Enabled && dialog.AcceptButton == resume && list.AccessibleDescription.Contains("No linked playable score"),
                        "A text-only result is identified and its reading remains available");
                    Check(!showOriginal.Enabled && !copyOriginal.Enabled,
                        "No original-file action is offered when the reading has no linked source");
                    list.SelectedIndex = -1;
                    Check(!show.Enabled && !copy.Enabled && !showOriginal.Enabled && !copyOriginal.Enabled,
                        "Saved and original file actions require a selected reading");
                    list.SelectedIndex = 0;
                    ((Button)dialog.AcceptButton).PerformClick();
                }
                catch (Exception error) { failure = error; dialog.DialogResult = DialogResult.Cancel; }
            };
            timer.Start();
            typeof(ReaderForm).GetMethod("ShowMyReadings", Instance).Invoke(reader, null);
        }
        if (failure != null) throw failure;
        Check((string)typeof(ReaderForm).GetField("currentPath", Instance).GetValue(reader) == linkedReading &&
            ((TextBox)typeof(ReaderForm).GetField("sourceBox", Instance).GetValue(reader)).Text.Contains("Practice line"),
            "The default library action opens the saved reading rather than the multipart source score");
    }

    private static void CheckMusicPicker()
    {
        var picker = typeof(ReaderForm).GetMethod("CreateMusicFilePicker", Static);
        using (var all = (OpenFileDialog)picker.Invoke(null, new object[] { false }))
        using (var parts = (OpenFileDialog)picker.Invoke(null, new object[] { true }))
        {
            Check(all.FilterIndex == 1 && all.Filter.StartsWith("All files (*.*)|*.*|") && all.Filter.Contains("*.musicxml") && all.Filter.Contains("*.txt") && all.Filter.Contains("*.pdf"),
                "Ctrl+O shows all files immediately and retains optional filters");
            Check(parts.Title.Contains("no selectable parts") && parts.Filter == String.Join("|", all.Filter.Split('|').Skip(2).Take(2)),
                "Part selection from text opens a score-only picker with a reason");
        }
    }

    private static string MakeScore(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, "<score-partwise><part-list><score-part id='G'><part-name>Guitar</part-name></score-part>" +
            "<score-part id='P'><part-name>Piano</part-name></score-part></part-list>" +
            "<part id='G'><measure number='1'><attributes><divisions>1</divisions></attributes>" +
            "<note><pitch><step>G</step><octave>4</octave></pitch><duration>1</duration></note></measure></part>" +
            "<part id='P'><measure number='1'><attributes><divisions>1</divisions></attributes>" +
            "<note><pitch><step>C</step><octave>4</octave></pitch><duration>1</duration></note></measure></part></score-partwise>");
        return path;
    }

    private static void CheckNotesOnScore(ReaderForm reader)
    {
        string root = (string)typeof(ReaderForm).GetField("workspaceRootOverride", Instance).GetValue(reader);
        string source = MakeScore(Path.Combine(Path.GetDirectoryName(root), "practice.musicxml"));
        reader.OpenPath(source);
        string original = File.ReadAllText(source);
        var command = Message.Create(reader.Handle, 0x100, new IntPtr((int)Keys.Y), IntPtr.Zero);
        bool noteDialogOpened = false;
        using (var timer = new Timer { Interval = 40 })
        {
            timer.Tick += delegate
            {
                var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.Text.StartsWith("Personal note: "));
                if (dialog == null) return;
                timer.Stop();
                noteDialogOpened = true;
                dialog.Controls.OfType<TextBox>().Single().Text = "Practice this entrance slowly.";
                dialog.Controls.OfType<Button>().Single(button => button.DialogResult == DialogResult.OK).PerformClick();
            };
            timer.Start();
            Check((bool)typeof(ReaderForm).GetMethod("ProcessCmdKey", Instance).Invoke(reader,
                new object[] { command, Keys.Control | Keys.Shift | Keys.Y }) && noteDialogOpened,
                "Ctrl+Shift+Y opens a reminder for the current MusicXML beat");
        }
        reader.OpenPath(source);
        string notes = (string)typeof(ReaderForm).GetMethod("PersonalNotesForExport", Instance).Invoke(reader, null);
        Check(notes.Contains("Practice this entrance slowly.") && File.ReadAllText(source) == original &&
            typeof(ReaderForm).GetField("lastSavedPath", Instance).GetValue(reader) == null,
            "A reminder survives reopening the score without changing MusicXML or saving a text reading");
    }

    private static void CheckReadingFormats(ReaderForm reader)
    {
        var create = typeof(ReaderForm).GetMethod("CreateSaveReadingDialog", Instance);
        using (var dialog = (SaveFileDialog)create.Invoke(reader, null))
        {
            Check(dialog.Title == "Save file" && dialog.FilterIndex == 1 &&
                dialog.Filter.Split('|').Length == 12,
                "Ctrl+S uses one native Save dialog with six formats and Text first");
        }
        string sourceFile = (string)typeof(ReaderForm).GetField("currentPath", Instance).GetValue(reader);
        string chosen = Path.Combine(Path.GetDirectoryName(sourceFile), "saved reading probe.txt");
        Check((bool)typeof(ReaderForm).GetMethod("SaveCurrentWorkspaceAtPath", Instance).Invoke(reader, new object[] { chosen }),
            "The selected Text filename saves without a separate format chooser");
        string saved = (string)typeof(ReaderForm).GetField("lastSavedPath", Instance).GetValue(reader);
        var data = saved == null ? null : SavedReadingStore.Decode(File.ReadAllText(saved));
        Check(saved == chosen && data != null && data.Chart != null && data.Workspace.PracticeXml.Contains("Practice this entrance slowly.") &&
            File.ReadAllText(saved).Contains("## M1"),
            "Text saves a reopenable part with measure headings and portable practice notes");
        string word = Path.Combine(Environment.GetEnvironmentVariable("SPEAKTAB_WORD_EVIDENCE") ??
            Path.GetDirectoryName(saved), "Reading headings sample.docx");
        typeof(ReaderForm).GetMethod("WritePracticeWord", Instance).Invoke(reader, new object[] { word });
        using (var stream = File.OpenRead(word))
        using (var package = new ZipArchive(stream, ZipArchiveMode.Read))
        {
            var xml = new XmlDocument { XmlResolver = null };
            using (var part = package.GetEntry("word/document.xml").Open()) xml.Load(part);
            var names = new XmlNamespaceManager(xml.NameTable);
            names.AddNamespace("w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
            Check(xml.SelectSingleNode("//w:p[w:pPr/w:pStyle/@w:val='Heading1']/w:r/w:t", names).InnerText == "Measure 1" &&
                xml.SelectSingleNode("//w:p[w:pPr/w:pStyle/@w:val='Heading2']/w:r/w:t", names).InnerText == "Beat 1" &&
                xml.InnerText.Contains("Practice this entrance slowly."),
                "Word uses native measure and beat heading levels and includes saved practice notes");
        }
        string source = (string)typeof(ReaderForm).GetField("currentPath", Instance).GetValue(reader);
        string portable = Path.Combine(Path.GetDirectoryName(source), "copied", "practice.musicxml");
        Directory.CreateDirectory(Path.GetDirectoryName(portable));
        File.Copy(source, portable);
        File.SetLastWriteTimeUtc(portable, File.GetLastWriteTimeUtc(source));
        string markdown = (string)typeof(ReaderForm).GetMethod("BuildPracticeMarkdown", Instance).Invoke(reader, null);
        using (var other = ReaderProbeSetup.Create())
        {
            other.OpenPath(portable);
            Check((int)typeof(ReaderForm).GetMethod("ApplyPracticeMarkdown", Instance).Invoke(other, new object[] { markdown }) == 1 &&
                ((string)typeof(ReaderForm).GetMethod("PersonalNotesForExport", Instance).Invoke(other, null))
                    .Contains("Practice this entrance slowly."),
                "Markdown moves the note to a copy of the same score and part at a different path");
        }
    }
}
