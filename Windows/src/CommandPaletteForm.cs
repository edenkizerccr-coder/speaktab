using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed class CommandPaletteEntry
    {
        public string Name { get; private set; }
        public string Keys { get; private set; }
        public string Location { get; private set; }
        public string Note { get; private set; }
        internal ToolStripMenuItem MenuItem { get; private set; }
        public bool CanRun { get { return MenuItem != null; } }

        internal CommandPaletteEntry(string name, string keys, string location, string note, ToolStripMenuItem menuItem)
        {
            Name = name; Keys = keys; Location = location; Note = note; MenuItem = menuItem;
        }
        public override string ToString()
        {
            return Name + (String.IsNullOrWhiteSpace(Keys) ? "" : " — " + Keys) + " — " + Location;
        }
        internal bool Matches(string query)
        {
            string text = (Name + " " + Keys + " " + Location + " " + Note).ToLowerInvariant();
            return query.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .All(word => text.Contains(word.ToLowerInvariant()));
        }
    }

    // The menu tree supplies executable commands and their real key routes.
    // Contextual keys are listed separately so that a search for any key can
    // explain where it works without pretending it is a global shortcut.
    public sealed class CommandPaletteForm : EscapeDialog
    {
        private readonly Form reader;
        private readonly TextBox search;
        private readonly ListBox results;
        private readonly TextBox detail;
        private readonly Label count;
        private readonly Button run;
        private readonly List<CommandPaletteEntry> all;
        public IList<CommandPaletteEntry> Commands { get { return all.AsReadOnly(); } }

        public CommandPaletteForm(Form reader, MenuStrip menu)
        {
            this.reader = reader;
            Text = "SpeakTab command palette";
            AccessibleName = Text;
            MinimumSize = new Size(690, 480);
            Size = new Size(950, 680);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10);
            KeyPreview = true;
            all = BuildCommands(menu);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 62));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(layout);
            layout.Controls.Add(new Label {
                AutoSize = true, Dock = DockStyle.Fill,
                Text = "Type a command, key, or menu name. Results include every main-menu action and contextual keyboard keys. Up and Down choose a result; Enter runs a menu action. Escape closes this window."
            }, 0, 0);
            search = new TextBox {
                Dock = DockStyle.Fill, AccessibleName = "Search commands, keyboard shortcuts, and menu paths",
                AccessibleDescription = "Type words or a key such as Ctrl+Alt+L. Press Down Arrow for results, or Enter to run the first result."
            };
            layout.Controls.Add(search, 0, 1);
            count = new Label { AutoSize = true, Dock = DockStyle.Fill, AccessibleName = "Command result count" };
            layout.Controls.Add(count, 0, 2);
            results = new ListBox {
                Dock = DockStyle.Fill, IntegralHeight = false, HorizontalScrollbar = true,
                AccessibleName = "Command palette results",
                AccessibleDescription = "Each row gives the command, its keyboard key when available, and its menu. Enter runs a menu command. Tab reads the details."
            };
            layout.Controls.Add(results, 0, 3);
            detail = new TextBox {
                Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
                ScrollBars = ScrollBars.Vertical, AccessibleRole = AccessibleRole.Text,
                AccessibleName = "Selected command details"
            };
            layout.Controls.Add(detail, 0, 4);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            run = new Button { Text = "&Run selected command", AutoSize = true, AccessibleName = "Run selected command" };
            run.Click += delegate { RunSelection(); };
            var close = new Button { Text = "&Close", AutoSize = true, AccessibleName = "Close command palette", DialogResult = DialogResult.Cancel };
            close.Click += delegate { Close(); };
            buttons.Controls.Add(run); buttons.Controls.Add(close);
            layout.Controls.Add(buttons, 0, 5);
            CancelButton = close;
            search.TextChanged += delegate { Filter(); };
            search.KeyDown += delegate(object sender, KeyEventArgs e) {
                if (e.KeyCode == System.Windows.Forms.Keys.Down) { results.Focus(); e.SuppressKeyPress = true; }
                else if (e.KeyCode == System.Windows.Forms.Keys.Enter) { RunSelection(); e.SuppressKeyPress = true; }
            };
            results.SelectedIndexChanged += delegate { DescribeSelection(); };
            results.KeyDown += delegate(object sender, KeyEventArgs e) {
                if (e.KeyCode == System.Windows.Forms.Keys.Enter) { RunSelection(); e.SuppressKeyPress = true; }
            };
            results.DoubleClick += delegate { RunSelection(); };
            Shown += delegate { search.Focus(); search.SelectAll(); };
            Filter();
        }

        private void Filter()
        {
            CommandPaletteEntry selected = results.SelectedItem as CommandPaletteEntry;
            results.BeginUpdate();
            try {
                results.Items.Clear();
                foreach (var entry in all)
                    if (entry.Matches(search.Text ?? "")) results.Items.Add(entry);
                int previous = selected == null ? -1 : results.Items.IndexOf(selected);
                if (results.Items.Count > 0) results.SelectedIndex = previous >= 0 ? previous : 0;
            } finally { results.EndUpdate(); }
            count.Text = String.Format(Loc.T("{0} of {1} commands and contextual keys shown."), results.Items.Count, all.Count);
            DescribeSelection();
        }

        private void DescribeSelection()
        {
            var entry = results.SelectedItem as CommandPaletteEntry;
            run.Enabled = entry != null && entry.CanRun && entry.MenuItem.Enabled;
            detail.Text = entry == null
                ? Loc.T("No matching command. Try an action, menu name, or key such as Ctrl+P.")
                : entry.Name + "\r\n" + Loc.T("Keyboard: ") + (String.IsNullOrWhiteSpace(entry.Keys) ? Loc.T("Use the menu keys below.") : entry.Keys)
                    + "\r\n" + Loc.T("Location: ") + entry.Location + "\r\n" + entry.Note
                    + (entry.CanRun ? "\r\n" + Loc.T("Press Enter or Run selected command to choose this menu action.")
                        : "\r\n" + Loc.T("This key works in the named control or dialog; use it there."));
        }

        private void RunSelection()
        {
            var entry = results.SelectedItem as CommandPaletteEntry;
            if (entry == null || !entry.CanRun) { DescribeSelection(); return; }
            if (!entry.MenuItem.Enabled) { detail.Text = entry.Name + Loc.T(" is unavailable in the current reader state."); return; }
            ToolStripMenuItem command = entry.MenuItem;
            Close();
            if (!reader.IsDisposed && reader.IsHandleCreated)
                reader.BeginInvoke((MethodInvoker)delegate { if (!reader.IsDisposed && command.Enabled) command.PerformClick(); });
        }

        internal static List<CommandPaletteEntry> BuildCommands(MenuStrip menu)
        {
            var commands = new List<CommandPaletteEntry>();
            foreach (ToolStripMenuItem heading in menu.Items.OfType<ToolStripMenuItem>())
                AddMenu(commands, heading.DropDownItems, Clean(heading.Text));
            AddContextKeys(commands);
            return commands;
        }

        private static void AddMenu(List<CommandPaletteEntry> commands, ToolStripItemCollection items, string parent)
        {
            foreach (ToolStripMenuItem item in items.OfType<ToolStripMenuItem>())
            {
                string name = Clean(item.Text);
                string path = parent + " > " + name;
                if (item.DropDownItems.OfType<ToolStripMenuItem>().Any()) { AddMenu(commands, item.DropDownItems, path); continue; }
                string direct = (item.ShortcutKeys == System.Windows.Forms.Keys.None ?
                    item.ShortcutKeyDisplayString : new KeysConverter().ConvertToString(item.ShortcutKeys)) ?? "";
                string description = item.AccessibleDescription ?? "";
                string routePrefix = description.IndexOf("Tasti del menu ", StringComparison.OrdinalIgnoreCase) >= 0
                    ? "Tasti del menu " : "Menu keys ";
                int mark = description.IndexOf(routePrefix, StringComparison.OrdinalIgnoreCase);
                string menuKeys = "";
                if (mark >= 0)
                {
                    string route = description.Substring(mark + routePrefix.Length);
                    int end = route.IndexOf(". ", StringComparison.Ordinal);
                    if (end >= 0) route = route.Substring(0, end);
                    menuKeys = route.Replace("Alt ", "Alt+").Replace(", then ", ",").Replace(", poi ", ",").TrimEnd('.');
                }
                if (String.IsNullOrWhiteSpace(menuKeys))
                {
                    string access = item.AccessibleName ?? "";
                    int markEn = access.LastIndexOf("menu keys ", StringComparison.OrdinalIgnoreCase);
                    int markZh = access.LastIndexOf("菜单键 ", StringComparison.Ordinal);
                    if (markZh >= 0 && markZh > markEn) menuKeys = access.Substring(markZh + "菜单键 ".Length).Replace(", 然后 ", ",").Replace("，然后 ", ",").TrimEnd('。').TrimEnd('.');
                    else if (markEn >= 0) menuKeys = access.Substring(markEn + "menu keys ".Length);
                }
                string keys = direct;
                if (!String.IsNullOrWhiteSpace(menuKeys) &&
                    !String.Equals(direct, menuKeys, StringComparison.OrdinalIgnoreCase))
                    keys += (keys.Length > 0 ? "; " : "") + menuKeys;
                string note=Loc.T("The menu route is available from the SpeakTab reader.");
                if(path=="Navigate > Next chord change"||path==Loc.Plain("Navigate")+" > "+Loc.T("Next chord change"))note=Loc.T("Alt+Right Arrow moves directly to the next written or inferred chord change, skipping a held continuation. Alt+Left Arrow moves back. These keys work throughout the main reader without opening a menu. Ctrl+2 returns to the music list.");
                if(name=="Printed lyrics at this beat"||name==Loc.T("Printed lyrics at this beat"))note=Loc.T("Lyrics only for the selected beat or chord. Focus moves to Reader status with the full supplied lyric text, without notes or strings. Read with screen-reader text commands or Braille; Ctrl+2 returns to the same music position. A message says when no words are supplied here.");
                commands.Add(new CommandPaletteEntry(name, keys, path, note, item));
            }
        }

        private static string Clean(string text) { return (text ?? "").Replace("&", ""); }

        private static void AddContextKeys(List<CommandPaletteEntry> commands)
        {
            Add(commands, "Move to previous beat or note group", "Left Arrow", "Score list", "After Ctrl+2 focuses the score, follows the staff chosen with Up or Down in a multi-staff score. Without a staff choice, Left and Right move in time across all supplied staves. Text fields keep normal caret movement.");
            Add(commands, "Move to next beat or note group", "Right Arrow", "Score list", "After Ctrl+2 focuses the score, follows the staff chosen with Up or Down in a multi-staff score. Without a staff choice, Left and Right move in time across all supplied staves. Text fields keep normal caret movement.");
            Add(commands, "Choose previous staff or simultaneous row", "Up Arrow", "Score list", "In a score with two or more supplied staves, chooses the previous staff at this same beat. Otherwise moves through simultaneous notes or strings.");
            Add(commands, "Choose next staff or simultaneous row", "Down Arrow", "Score list", "In a score with two or more supplied staves, chooses the next staff at this same beat. Otherwise moves through simultaneous notes or strings.");
            Add(commands, "Previous measure", "Ctrl+Left", "Score list or measure selector", "Ctrl+PageUp is the menu shortcut and also works elsewhere in the reader.");
            Add(commands, "Next measure", "Ctrl+Right", "Score list or measure selector", "Ctrl+PageDown is the menu shortcut and also works elsewhere in the reader.");
            Add(commands, "Previous chord change", "Alt+Left", "Score list", "Moves to a printed or supported inferred chord change.");
            Add(commands, "Next chord change", "Alt+Right", "Score list", "Moves to a printed or supported inferred chord change.");
            Add(commands, "First note group", "Ctrl+Home", "Score list or measure selector", "Moves to the start of the reading.");
            Add(commands, "Last note group", "Ctrl+End", "Score list or measure selector", "Moves to the end of the reading.");
            Add(commands, "Copy current explanation", "Ctrl+C", "Score list", "Copies the selected position's explanation. Ctrl+3 opens it as selectable text.");
            Add(commands, "Paste copied music or ordinary text", "Ctrl+V", "Score list, reading field, or editable tab", "From the score, imports copied music. In an editable text field, pastes text normally.");
            Add(commands, "Submit measure number", "Enter", "Go to bar or measure field", "First use Ctrl+G or Navigate > Jump to bar or measure, then enter the number.");
            Add(commands, "Confirm selected musical part", "Enter", "Choose musical part window", "Open Navigate > Choose musical part (Ctrl+T; Alt+N, then 1), select a part, then press Enter.");
            Add(commands, "Inspect selected pattern", "Enter", "Written picking and strumming window", "First open Navigate > Written picking and strumming.");
            Add(commands, "Choose selected search result", "Enter or Alt+D", "Find music or F2 search result list", "Opens Checked music in SpeakTab or a labeled Website page in your browser.");
            Add(commands, "Focus search query", "Ctrl+F", "Find music or F2 search window", "First open File > Find music (Alt+F, then F), or press F2 to search tabs and chord charts.");
            Add(commands, "Focus search results", "Ctrl+L", "Find music or F2 search window", "First open File > Find music (Alt+F, then F), or press F2 to search tabs and chord charts.");
            Add(commands, "Paste page text", "Ctrl+Shift+V", "Find music or F2 search window", "Opens the paste-page-text action in search.");
            Add(commands, "Send typed ChatGPT question", "Enter", "Ask ChatGPT question box", "F5 focuses the question. Enter sends only while this box has focus.");
            Add(commands, "Send AI repair", "F5", "Repair music with AI in SpeakTab window", "First open File > PDF and score repair > Repair with AI (Alt+F, then 9, then R).");
            Add(commands, "Focus AI repair answer", "F6", "Repair music with AI in SpeakTab window", "First open File > PDF and score repair > Repair with AI (Alt+F, then 9, then R).");
            Add(commands, "Ask about current reading", "Ctrl+Enter", "Reading review question field", "Ctrl+R opens the older reading review window. F5 opens ChatGPT for questions about the reading.");
            Add(commands, "Read full review answer", "F6", "Reading review window", "Ctrl+R opens the older reading review window. F5 opens ChatGPT for questions about the reading.");
            Add(commands, "Import pasted music", "Tab, then Space", "Paste copied webpage tab window", "First open File > Use tabs and chord charts from the clipboard > Paste copied webpage tab (Ctrl+Shift+V; Alt+F, then 0, then P). Tab to Import text and press Space.");
            Add(commands, "Move between controls", "Tab or Shift+Tab", "Reader and app dialogs", "The focused window determines the next control.");
            Add(commands, "Activate focused button or menu item", "Enter or Space", "Reader and app dialogs", "A list may use Enter for its own documented action.");
            Add(commands, "Close dialog or stop playback", "Escape", "Reader, chat, and app dialogs", "Escape closes a dialog; in chat it stops and returns to the score. With score focus and chat closed, it stops playback.");
            Add(commands, "Switch between reader and tutorial", "Alt+Tab", "Windows task switcher", "The Guided tutorials window may stay open while the reader is used.");
        }

        private static void Add(List<CommandPaletteEntry> commands, string name, string keys, string location, string note)
        {
                        // Round 2 rereview RM-05, consequential: palette entries are list text, never buttons, so strip any explicit (&X) access-key marker (Plain) instead of showing it literally.
            commands.Add(new CommandPaletteEntry(Loc.Plain(name), keys, Loc.T(location), Loc.T(note), null));
        }
    }
}
