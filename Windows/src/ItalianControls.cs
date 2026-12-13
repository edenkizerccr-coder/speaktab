using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    // Translate the visible controls without changing existing keyboard commands.
    internal static class ItalianControls
    {
        private sealed class EnglishLabels
        {
            internal string AccessibleName;
            internal string Text;
        }

        // F1 guidance still uses the original English control identifiers.
        // Keep them off the control itself so screen readers receive Italian.
        private static readonly ConditionalWeakTable<Control, EnglishLabels> OriginalLabels =
            new ConditionalWeakTable<Control, EnglishLabels>();

        internal static string EnglishAccessibleName(Control control)
        {
            EnglishLabels labels;
            return control != null && OriginalLabels.TryGetValue(control, out labels)
                ? labels.AccessibleName : control == null ? null : control.AccessibleName;
        }

        internal static string EnglishText(Control control)
        {
            EnglishLabels labels;
            return control != null && OriginalLabels.TryGetValue(control, out labels)
                ? labels.Text : control == null ? null : control.Text;
        }

        private static readonly Dictionary<string, string> TextKeys = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "File", "reader.menu.file" },
            { "Navigate", "reader.menu.navigate" },
            { "Playback", "reader.menu.playback" },
            { "Practice", "reader.menu.practice" },
            { "Settings", "reader.menu.settings" },
            { "Reading", "reader.settings.reading" },
            { "Playback and practice", "reader.settings.playback" },
            { "ChatGPT, Claude and Gemini", "reader.settings.chat" },
            { "Open or hide written ChatGPT questions", "reader.chat.open" },
            { "Choose answer service", "reader.chat.service" },
            { "Connect ChatGPT", "reader.chat.connect" },
            { "Refresh models", "reader.chat.refresh" },
            { "Focus ChatGPT question", "reader.chat.question" },
            { "Read full answer", "reader.chat.answer" },
            { "Choose model", "reader.chat.model" },
            { "Connection status", "reader.chat.connection" },
            { "Speak written answers on/off...", "reader.chat.speech" },
            { "Restart written question dictation after replies...", "reader.chat.dictation" },
            { "Choose written answer model...", "reader.chat.written.model" },
            { "Connect ChatGPT for questions and repair...", "reader.chat.settings.connect" },
            { "Refresh selected answer models...", "reader.chat.settings.refresh" },
            { "AI teacher", "reader.settings.teacher" },
            { "Voice control", "reader.settings.voice" },
            { "Keyboard", "reader.settings.keyboard" },
            { "Saved readings", "reader.settings.saved" },
            { "Help", "reader.menu.help" },
            { "Voice", "reader.menu.voice" },
            { "Interface language... — Alt+S, then L", "reader.language.menu" },
            { "Reader", "reader.tab" },
            { "Reader tab", "reader.tab.accessible" },
            { "Open SpeakTab windows", "reader.tabs.accessible" },
            { "Open file...", "reader.open.file" },
            { "Find music...", "reader.find.music" },
            { "Save file...", "reader.save.reading" },
            { "My readings...", "reader.my.readings" },
            { "Beats and chords: return to score", "reader.return.score" },
            { "Explanation of current beat", "reader.explanation.current" },
            { "Previous measure", "reader.previous.measure" },
            { "Next measure", "reader.next.measure" },
            { "Jump to bar or measure", "reader.jump.measure" },
            { "Move by beat across all staves", "reader.move.beat" },
            { "Previous beat", "reader.previous.beat" },
            { "Next beat", "reader.next.beat" },
            { "Play or pause", "reader.play.pause" },
            { "Stop", "common.stop" },
            { "Cancel", "common.cancel" },
            { "Close", "common.close" },
            { "Apply", "common.apply" },
            { "Save", "common.save" },
            { "Continue", "common.continue" },
            { "Yes", "common.yes" },
            { "No", "common.no" },
            { "Browse...", "common.browse" },
            { "Back", "common.back" },
            { "Guided tutorials...", "reader.guided.tutorials" },
            { "User guide", "reader.user.guide" },
            { "Keyboard commands", "reader.keyboard.reference" },
            { "Find a command...", "reader.find.command" },
            { "Music source or score summary (Ctrl+1):", "reader.source.label" },
            { "Music source or score summary", "reader.source.accessible" },
            { "Current beat (Ctrl+2; Left and Right Arrow continue across measures):", "reader.current.beat.label" },
            { "Notes and chords", "reader.notes.chords" },
            { "Beat attributes (Tab from the score):", "reader.attributes.label" },
            { "Full description of current beat", "reader.full.description" },
            { "Playback tuning (open Tuning with Ctrl+4):", "reader.tuning.label" },
            { "Playback tuning selector", "reader.tuning.selector" },
            { "Custom, high to low:", "reader.tuning.custom.label" },
            { "Custom open string notes, high to low", "reader.tuning.custom.accessible" },
            { "Status", "reader.status" },
            { "Current app status", "reader.status.accessible" },
            { "Saved text file path (Ctrl+5):", "reader.saved.path.label" },
            { "Saved description text file path", "reader.saved.path.accessible" },
            { "New score — SpeakTab composer", "composer.window.new" },
            { "SpeakTab score composer", "composer.window.accessible" },
            { "New score (Ctrl+Shift+N)", "composer.new.score" },
            { "Open... (Ctrl+O)", "composer.open" },
            { "Save project (Ctrl+S)", "composer.save.project" },
            { "Read score in SpeakTab (Ctrl+Alt+Enter)", "composer.read.score" },
            { "Return to Reader (Ctrl+2)", "composer.return.reader" },
            { "Composer commands (Ctrl+K)", "composer.commands" },
            { "Score", "composer.tab.score" },
            { "Enter music", "composer.tab.enter" },
            { "Review changes", "composer.tab.review" },
            { "Written music text", "composer.tab.written" },
            { "ChatGPT conversation", "composer.tab.chat" },
            { "Time and key signature (Ctrl+Shift+T)", "composer.time.key" },
            { "Score tools", "composer.score.tools" },
            { "Score settings", "composer.score.settings" },
            { "Add part", "composer.add.part" },
            { "Part settings", "composer.part.settings" },
            { "Remove part", "composer.remove.part" },
            { "Measure tools", "composer.measure.tools" },
            { "Expression over passage", "composer.expression" },
            { "Add guitar harmonic", "composer.guitar.harmonic" },
            { "Guitar or ukulele pattern", "composer.fretted.pattern" },
            { "String or harp markings", "composer.string.markings" },
            { "Applied score reading", "composer.applied.name" },
            { "Applied score reading — Tab here from Describe music", "composer.applied.from.description" },
            { "Add notes or rest (Ctrl+E)", "composer.add.notes" },
            { "Edit selected event (Enter in list)", "composer.edit.selected" },
            { "Delete selected event", "composer.delete.selected" },
            { "Lyrics at selected note", "composer.lyrics.selected" },
            { "Copy lyrics to aligned voices", "composer.lyrics.copy" },
            { "Playback part", "composer.playback.part" },
            { "Play measures", "composer.play.measures" },
            { "through", "composer.through" },
            { "First playback measure", "composer.playback.first" },
            { "Last playback measure", "composer.playback.last" },
            { "Play score (Ctrl+P)", "composer.play.score" },
            { "Part", "composer.part" },
            { "Entry part", "composer.entry.part" },
            { "Starting position and options", "composer.start.options" },
            { "Measure", "composer.measure" },
            { "Entry measure", "composer.entry.measure" },
            { "Beat", "composer.beat" },
            { "Entry beat", "composer.entry.beat" },
            { "Staff", "composer.staff" },
            { "Entry staff", "composer.entry.staff" },
            { "Rhythm line", "composer.rhythm.line" },
            { "Rhythm line — normally 1", "composer.rhythm.line.one" },
            { "Duration", "composer.duration" },
            { "Default note duration", "composer.duration.default" },
            { "Describe music to add or change", "composer.describe" },
            { "Choose notes and rhythm (Ctrl+E)", "composer.choose.notes" },
            { "Preview described music (Ctrl+Enter)", "composer.preview.description" },
            { "Start dictation", "composer.dictation.start" },
            { "Start or stop local dictation", "composer.dictation.accessible" },
            { "Interpret with ChatGPT (optional, Alt+I)", "composer.interpret.chat" },
            { "Exact proposed score changes", "composer.proposal.exact" },
            { "Apply reviewed changes (Ctrl+Shift+Enter)", "composer.apply.reviewed" },
            { "Discard proposal", "composer.discard" },
            { "Hear proposed score", "composer.hear.proposal" },
            { "Composer status", "composer.status" },
            { "Notes already added, normal text view, Ctrl+Alt+R", "composer.written.accessible" },
            { "Choose notes and rhythm (Ctrl+E) for direct note entry, or describe music here and press Ctrl+Enter to preview the wording.", "composer.entry.intro" },
            { "Ctrl+O: Open music.\r\nAlt+F, then F: Find music.", "reader.intro" },
            { "Ctrl+O opens a file. Ctrl+V pastes a tab link or music.", "reader.initial.status" },
            { "New piano score: 4/4, no sharps or flats, 88 quarter notes per minute, four measures. Use New score to choose parts, time signature and key signature. Ctrl+Shift+T changes time and key in an existing score. Composer commands (Ctrl+K) explains other actions.", "composer.initial.status" },
            { "Use your exercise’s notes. Full words or shorthand work. Ctrl+Enter previews.", "composer.example.exercise" },
            { "Example: measure 1 beat 1 Acoustic Snare quarter. Ctrl+Enter previews.", "composer.example.percussion" },
            { "Example: m1 b1 1-0 qn then 1-2 qn. Ctrl+Enter previews.", "composer.example.fretted" },
            { "Example: m1 b1 C4 qn then E4 qn. Ctrl+Enter previews.", "composer.example.pitch" }
        };

        private static string Normalized(string value)
        {
            string plain = (value ?? "").Replace("&", "");
            return Regex.Replace(plain, @"\s+\([A-Z0-9]\)$", "");
        }

        internal static string Translate(string value, bool preserveAccessLetter)
        {
            if (AppLocale.Language != "it-IT" || String.IsNullOrEmpty(value)) return value;
            string normalized = Normalized(value);
            string key;
            if (TextKeys.TryGetValue(normalized, out key))
                return preserveAccessLetter ? AppLocale.MenuText(key, value) : AppLocale.Text(key, value);
            // The UI catalog is keyed by the English text itself. It covers
            // menus, dialogs and descriptions that have no semantic key yet.
            if (!preserveAccessLetter)
            {
                string ui = AppLocale.UiText(value);
                return ui == null ? value : ui;
            }
            return AppLocale.UiMenuText(value);
        }

        private static string TranslateAccessible(string value)
        {
            if (String.IsNullOrEmpty(value)) return value;
            int suffix = value.LastIndexOf(", Alt ", StringComparison.Ordinal);
            if (suffix > 0)
            {
                string before = value.Substring(0, suffix);
                string translated = Translate(before, false);
                return translated == before ? value : translated + value.Substring(suffix);
            }
            return Translate(value, false);
        }

        // Menu descriptions begin with the keyboard route and then explain the
        // command. Translate the route mechanically and the explanation from
        // the explanation or UI catalog, so a translated setting note also
        // translates the matching menu description.
        private static string TranslateDefinition(string value)
        {
            if (AppLocale.Language != "it-IT" || String.IsNullOrEmpty(value)) return value;
            string whole = Translate(value, false);
            if (whole != value) return whole;
            if (!value.StartsWith("Menu keys ", StringComparison.Ordinal)) return value;
            int dot = value.IndexOf(". ", StringComparison.Ordinal);
            string route;
            string body;
            if (dot < 0)
            {
                route = value;
                body = "";
            }
            else
            {
                route = value.Substring(0, dot + 1);
                body = value.Substring(dot + 2);
            }
            string localizedRoute = ("Tasti del menu " + route.Substring("Menu keys ".Length))
                .Replace(", then ", ", poi ");
            if (body.Length == 0) return localizedRoute;
            string localizedBody = AppLocale.ExplanationText(body);
            if (localizedBody == body)
            {
                string ui = AppLocale.UiText(body);
                if (ui != null) localizedBody = ui;
            }
            return localizedRoute + " " + localizedBody;
        }

        internal static void Apply(Control root)
        {
            if (AppLocale.Language != "it-IT") return;
            ApplyControl(root);
            var form = root as Form;
            if (form != null && form.MainMenuStrip != null)
                foreach (ToolStripItem item in form.MainMenuStrip.Items) ApplyMenu(item);
        }

        private static void ApplyControl(Control control)
        {
            OriginalLabels.GetValue(control, c => new EnglishLabels
            {
                AccessibleName = c.AccessibleName,
                Text = c is Form || c is ButtonBase ? c.Text : null
            });
            if (control is Form || control is Label || control is ButtonBase || control is TabPage || control is GroupBox)
                control.Text = Translate(control.Text, true);
            control.AccessibleName = TranslateAccessible(control.AccessibleName);
            control.AccessibleDescription = Translate(control.AccessibleDescription, false);
            // ListBox entries are display text: Welcome topics and similar
            // lists can be translated without affecting stored command data.
            var list = control as ListBox;
            if (list != null)
            {
                for (int i = 0; i < list.Items.Count; i++)
                {
                    string item = list.Items[i] as string;
                    if (item == null) continue;
                    string translated = Translate(item, false);
                    if (translated != item) list.Items[i] = translated;
                }
            }
            foreach (Control child in control.Controls) ApplyControl(child);
        }

        private static void ApplyMenu(ToolStripItem item)
        {
            string previous = item.Text;
            string translated = Translate(previous, true);
            if (translated != previous)
            {
                item.Text = translated;
                var menu = item as ToolStripMenuItem;
                string shortcut = menu != null && menu.ShortcutKeys != Keys.None
                    ? new KeysConverter().ConvertToString(menu.ShortcutKeys)
                    : menu == null ? "" : menu.ShortcutKeyDisplayString;
                item.AccessibleName = Normalized(translated) +
                    (String.IsNullOrEmpty(shortcut) ? "" : ", " + shortcut);
            }
            else
            {
                string accessible = TranslateAccessible(item.AccessibleName);
                if (accessible != item.AccessibleName) item.AccessibleName = accessible;
            }
            string description = item.AccessibleDescription;
            if (!String.IsNullOrEmpty(description))
            {
                string translatedDescription = TranslateDefinition(description);
                if (translatedDescription != description)
                    item.AccessibleDescription = translatedDescription;
            }
            var parent = item as ToolStripMenuItem;
            if (parent != null)
                foreach (ToolStripItem child in parent.DropDownItems) ApplyMenu(child);
        }
    }

    public sealed partial class ReaderForm
    {
        private bool italianControlsShown;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (italianControlsShown) return;
            italianControlsShown = true;
            AddInterfaceLanguageMenu();
            if (AppLocale.Language != "it-IT") return;
            ItalianControls.Apply(this);
            var language = MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                .SelectMany(item => item.DropDownItems.OfType<ToolStripMenuItem>())
                .FirstOrDefault(item => item.Name == "InterfaceLanguage");
            if (language != null)
                language.AccessibleDescription = AppLocale.Text("reader.language.description",
                    "Menu keys Alt S, then L. Choose English or Italian controls, music reading, help, tutorials and manuals. Source music text stays as supplied. The new language takes effect next time SpeakTab opens.");
            eventList.AccessibleDescription = AppLocale.Text("reader.notes.description",
                "In a score with multiple supplied staves, Up and Down move through every item at the current beat. Left and Right follow the selected item's staff to its previous or next new note. Without a staff choice, Left and Right move through score time. Control Left and Control Right jump by measure. Alt Left and Alt Right go to chord changes.");
            detailBox.AccessibleDescription = AppLocale.Text("reader.details.description",
                "Full details of the selected beat. F1 explains the reading styles. Read with text navigation keys in NVDA, JAWS, or another screen reader.");
            if (statusBox.Text == "Ctrl+O opens a file. Ctrl+V pastes a tab link or music.")
                statusBox.Text = AppLocale.Text("reader.initial.status", statusBox.Text);
        }

        private void AddInterfaceLanguageMenu()
        {
            var settings = MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                .FirstOrDefault(item => item.Text.Replace("&", "") == "Settings");
            if (settings == null) return;
            var language = new ToolStripMenuItem("Interface &language... — Alt+S, then L")
            {
                Name = "InterfaceLanguage",
                AccessibleName = "Interface language",
                AccessibleDescription = "Menu keys Alt S, then L. Choose English or Italian controls, music reading, help, tutorials and manuals. Source music text stays as supplied. The new language takes effect next time SpeakTab opens."
            };
            language.Click += delegate { ChooseInterfaceLanguage(); };
            settings.DropDownItems.Add(language);
        }

        private void ChooseInterfaceLanguage()
        {
            bool italian = AppLocale.Language == "it-IT";
            using (var dialog = new EscapeDialog
            {
                Text = italian ? "Lingua dell'interfaccia" : "Interface language",
                AccessibleName = italian ? "Lingua dell'interfaccia" : "Interface language",
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(620, 285), MinimumSize = new Size(520, 250)
            })
            {
                var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15), ColumnCount = 1, RowCount = 3 };
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.Controls.Add(new Label
                {
                    Text = italian
                        ? "Controlli, lettura musicale, aiuto, tutorial e manuali in italiano. Il testo della musica originale resta com'è scritto. La scelta avrà effetto al prossimo avvio."
                        : "English or Italian controls, music reading, help, tutorials and manuals. Source music text stays as written. Your choice takes effect the next time SpeakTab opens.",
                    AutoSize = true, MaximumSize = new Size(560, 0)
                }, 0, 0);
                var choices = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Top,
                    AccessibleName = italian ? "Scegli la lingua dell'interfaccia" : "Choose interface language",
                    TabIndex = 0
                };
                choices.Items.AddRange(new object[] { "English", "Italiano" });
                choices.SelectedIndex = italian ? 1 : 0;
                layout.Controls.Add(choices, 0, 1);
                var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft };
                var cancel = new Button { Text = italian ? "&Annulla" : "&Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
                var save = new Button { Text = italian ? "&Salva" : "&Save", AutoSize = true, DialogResult = DialogResult.OK };
                actions.Controls.Add(cancel); actions.Controls.Add(save);
                layout.Controls.Add(actions, 0, 2);
                dialog.Controls.Add(layout);
                dialog.AcceptButton = save; dialog.CancelButton = cancel;
                dialog.Shown += delegate { choices.Focus(); };
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                string selected = choices.SelectedIndex == 1 ? "it-IT" : "en-US";
                bool saved = AppLocale.SavePreference(selected);
                string message = saved
                    ? (italian ? "Lingua salvata. Chiudi e riapri SpeakTab per applicarla." : "Language saved. Close and reopen SpeakTab to apply it.")
                    : (italian ? "Impossibile salvare la lingua. Riprova." : "The language could not be saved. Please try again.");
                MessageBox.Show(this, message, dialog.Text, MessageBoxButtons.OK,
                    saved ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
        }

        private void ChooseNoteNames()
        {
            bool italian = AppLocale.Language == "it-IT";
            using (var dialog = new EscapeDialog
            {
                Text = italian ? "Nomi delle note" : "Note names",
                AccessibleName = italian ? "Nomi delle note" : "Note names",
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(620, 285), MinimumSize = new Size(520, 250)
            })
            {
                var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15), ColumnCount = 1, RowCount = 3 };
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.Controls.Add(new Label
                {
                    Text = italian
                        ? "Scegli i nomi delle note nelle descrizioni musicali. Vale sia per l'interfaccia italiana sia per quella inglese. Le sigle degli accordi e il testo fornito dal file non cambiano. La scelta avrà effetto al prossimo avvio."
                        : "Choose note names in music descriptions. This works with either interface language. Chord symbols and text supplied by the file stay as written. Your choice takes effect the next time SpeakTab opens.",
                    AutoSize = true, MaximumSize = new Size(560, 0)
                }, 0, 0);
                var choices = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Top,
                    AccessibleName = italian ? "Scegli i nomi delle note" : "Choose note names", TabIndex = 0
                };
                choices.Items.AddRange(new object[] { "Do, Re, Mi", "C, D, E" });
                choices.SelectedIndex = AppLocale.UseSolfege ? 0 : 1;
                layout.Controls.Add(choices, 0, 1);
                var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft };
                var cancel = new Button { Text = italian ? "&Annulla" : "&Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
                var save = new Button { Text = italian ? "&Salva" : "&Save", AutoSize = true, DialogResult = DialogResult.OK };
                actions.Controls.Add(cancel); actions.Controls.Add(save);
                layout.Controls.Add(actions, 0, 2);
                dialog.Controls.Add(layout);
                dialog.AcceptButton = save; dialog.CancelButton = cancel;
                dialog.Shown += delegate { choices.Focus(); };
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                bool saved = AppLocale.SavePitchPreference(choices.SelectedIndex == 0);
                MessageBox.Show(this,
                    saved ? (italian ? "Nomi delle note salvati. Chiudi e riapri SpeakTab per applicarli."
                        : "Note names saved. Close and reopen SpeakTab to apply them.")
                        : (italian ? "Impossibile salvare i nomi delle note. Riprova."
                        : "The note names could not be saved. Please try again."),
                    dialog.Text, MessageBoxButtons.OK, saved ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
        }
    }

    public sealed partial class ScoreComposerForm
    {
        private bool italianControlsShown;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (italianControlsShown || AppLocale.Language != "it-IT") return;
            italianControlsShown = true;
            ItalianControls.Apply(this);
            composerConversationPage.Text = ItalianControls.Translate(composerConversationPage.Text, false);
            const string initialStatus = "New piano score: 4/4, no sharps or flats, 88 quarter notes per minute, four measures. Use New score to choose parts, time signature and key signature. Ctrl+Shift+T changes time and key in an existing score. Composer commands (Ctrl+K) explains other actions.";
            if (status.Text == initialStatus)
                status.Text = AppLocale.Text("composer.initial.status", initialStatus);
            part.SelectedIndexChanged += delegate { LocalizeComposerChoiceLabels(); };
            LocalizeComposerChoiceLabels();
        }

        private void LocalizeComposerChoiceLabels()
        {
            if (AppLocale.Language != "it-IT") return;
            Text = score.Settings.Title + (dirty ? " *" : "") + " — Compositore SpeakTab";
            entryExample.Text = ItalianControls.Translate(entryExample.Text, false);
            if (staff.Items.Count > 0)
            {
                int selected = staff.SelectedIndex;
                bool grand = part.SelectedIndex >= 0 && ComposerInstruments.GrandStaff(SelectedPart());
                bool harp = grand && SelectedPart().Kind == "Harp";
                for (int i = 0; i < staff.Items.Count; i++)
                    staff.Items[i] = !grand
                        ? AppLocale.Text("composer.staff.single.choice", "Single staff (staff 1)")
                        : i == 0
                            ? AppLocale.Text(harp ? "composer.staff.upper.harp" : "composer.staff.upper.piano",
                                harp ? "Upper harp staff (staff 1)" : "Upper piano staff (staff 1)")
                            : AppLocale.Text(harp ? "composer.staff.lower.harp" : "composer.staff.lower.piano",
                                harp ? "Lower harp staff (staff 2)" : "Lower piano staff (staff 2)");
                staff.SelectedIndex = selected;
            }
            if (voice.Items.Count > 0)
            {
                int selected = voice.SelectedIndex;
                for (int i = 0; i < voice.Items.Count; i++)
                    voice.Items[i] = String.Format(
                        AppLocale.Text(i == 0 ? "composer.voice.normal" : "composer.voice.other",
                            i == 0 ? "{0} — normal entry" : "{0} — another rhythm on this staff"), i + 1);
                voice.SelectedIndex = selected;
            }
        }
    }
}
