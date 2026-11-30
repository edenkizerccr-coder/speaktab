using System;
using System.Linq;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public partial class ReaderForm
    {
        // Keep the free reader microphone's useful actions available without
        // speech recognition. The same command handlers supply the result to a
        // screen reader through the ordinary, focusable reader status field.
        private void AddVoiceCommandMenus(MenuStrip menu, ToolStripMenuItem navigate, ToolStripMenuItem voiceMenu)
        {
            var describe = new ToolStripMenuItem("Describe current music");
            AddOfflineDescription(describe, "&Where am I", "where am i");
            AddOfflineDescription(describe, "E&xplain this beat", "explain this");
            AddOfflineDescription(describe, "Ex&plain next beat", "explain next beat");
            AddOfflineDescription(describe, "Exp&lain previous beat", "explain previous beat");
            AddOfflineDescription(describe, "Expl&ain next measure", "explain next measure");
            AddOfflineDescription(describe, "Expla&in previous measure", "explain previous measure");
            AddOfflineDescription(describe, "Explai&n next chord", "explain next chord");
            AddOfflineDescription(describe, "Explain pre&vious chord", "explain previous chord");
            describe.DropDownItems.Add(new ToolStripSeparator());
            AddOfflineDescription(describe, "&Strings played at this beat", "which strings are played this beat");
            AddOfflineDescription(describe, "S&trings used in this measure", "read measure strings");
            AddOfflineDescription(describe, "Printe&d lyrics at this beat", "read lyrics");
            AddOfflineDescription(describe, "&Current measure summary", "read measure");
            AddOfflineDescription(describe, "C&urrent chord or suggestions", "what chord");
            AddOfflineDescription(describe, "Reader tunin&g", "read tuning");
            AddOfflineDescription(describe, "Practice te&mpo", "read tempo");

            var sections = new ToolStripMenuItem("Move through sections and strings");
            AddOfflineMovement(sections, "&Last measure", "last measure");
            AddOfflineMovement(sections, "&Previous section", "previous section");
            AddOfflineMovement(sections, "&Next section", "next section");
            AddOfflineMovement(sections, "&Go to intro", "go to the intro");
            AddOfflineMovement(sections, "G&o to verse", "go to the verse");
            AddOfflineMovement(sections, "Go &to chorus", "go to the chorus");
            AddOfflineMovement(sections, "Go to &bridge", "go to the bridge");
            AddOfflineMovement(sections, "Go to o&utro", "go to the outro");
            sections.DropDownItems.Add(new ToolStripSeparator());
            AddOfflineDescription(sections, "F&irst string at this beat", "first string");
            AddOfflineDescription(sections, "P&revious string at this beat", "previous string");
            AddOfflineDescription(sections, "N&ext string at this beat", "next string");
            AddOfflineDescription(sections, "L&ast string at this beat", "last string");

            navigate.DropDownItems.Add(new ToolStripSeparator());
            navigate.DropDownItems.Add(describe);
            navigate.DropDownItems.Add(sections);

            foreach (ToolStripItem topLevel in menu.Items)
            {
                var practice = topLevel as ToolStripMenuItem;
                if (practice == null || practice.Text.Replace("&", "") != "Practice") continue;
                practice.DropDownItems.Insert(2, NewMenuItem("Loop current measure", Keys.None, delegate
                {
                    RunOfflineMenuCommand("loop this measure", false);
                }));
                break;
            }

            voiceMenu.DropDownItems.Add(NewMenuItem("Voice control settings", Keys.None, delegate { ShowVoiceCommands(); voiceNavigation.FocusMicrophoneSettings(); }));
            voiceMenu.DropDownItems.Add(new ToolStripSeparator());
            voiceMenu.DropDownItems.Add(NewMenuItem("Voice control phrases", Keys.None, delegate
            {
                ShowVoiceCommands();
                voiceNavigation.ShowExactPhrases();
            }));

        }

        // Collect shortcut actions first, then detach entries Eden removed from the
        // visible Navigate menu. The detached items retain their click handlers and
        // factory or user-assigned Windows keys in readerShortcutActions.
        private void SimplifyNavigateMenu(ToolStripMenuItem navigate)
        {
            DetachNavigateItem(navigate, "Next played note");
            DetachNavigateItem(navigate, "Copy current explanation (Ctrl+C in score)");
            DetachNavigateItem(navigate, "Go to Beat attributes");

            var details = NavigateGroup(navigate, "Read position and musical details");
            foreach (string label in new[] { "Explain this beat", "Explain next beat",
                "Explain previous beat", "Strings played at this beat", "Report current tuning" })
                DetachNavigateItem(details, label);

            var sections = NavigateGroup(navigate, "Move through sections and strings");
            foreach (string label in new[] { "Start of last measure", "First string at this beat",
                "Previous string at this beat", "Next string at this beat", "Last string at this beat" })
                DetachNavigateItem(sections, label);
            sections.Text = "Move t&hrough sections";
            RemoveTrailingSeparators(sections);

            var piano = NavigateGroup(navigate, "Piano staff");
            foreach (string label in new[] { "Next staff", "Previous staff",
                "Next note on selected staff", "Previous note on selected staff",
                "Current selected staff" })
                DetachNavigateItem(piano, label);
        }

        private static ToolStripMenuItem NavigateGroup(ToolStripMenuItem parent, string name)
        {
            var item = parent.DropDownItems.OfType<ToolStripMenuItem>().FirstOrDefault(i =>
                i.Text.Replace("&", "").StartsWith(name, StringComparison.Ordinal));
            if (item == null) throw new InvalidOperationException("Missing Navigate group: " + name);
            return item;
        }

        private static void DetachNavigateItem(ToolStripMenuItem parent, string name)
        {
            var item = parent.DropDownItems.OfType<ToolStripMenuItem>().FirstOrDefault(i =>
                System.Text.RegularExpressions.Regex.Replace(i.Text.Replace("&", ""),
                    @" \([A-Z0-9]\)$", String.Empty).Equals(name, StringComparison.Ordinal));
            if (item == null) throw new InvalidOperationException("Missing Navigate item: " + name);
            parent.DropDownItems.Remove(item);
        }

        private static void RemoveTrailingSeparators(ToolStripMenuItem parent)
        {
            while (parent.DropDownItems.Count > 0 &&
                parent.DropDownItems[parent.DropDownItems.Count - 1] is ToolStripSeparator)
            {
                var separator = parent.DropDownItems[parent.DropDownItems.Count - 1];
                parent.DropDownItems.Remove(separator);
                separator.Dispose();
            }
        }

        private void AddOfflineDescription(ToolStripMenuItem parent, string label, string command)
        {
            parent.DropDownItems.Add(NewMenuItem(label, Keys.None, delegate
            {
                RunOfflineMenuCommand(command, false);
            }));
        }

        private void AddOfflineMovement(ToolStripMenuItem parent, string label, string command)
        {
            parent.DropDownItems.Add(NewMenuItem(label, Keys.None, delegate
            {
                RunOfflineMenuCommand(command, true);
            }));
        }

        private void RunOfflineMenuCommand(string command, bool focusScoreAfterMove)
        {
            int before = SelectedGlobalIndex();
            string result = HandleVoiceCommand(command);
            statusBox.Text = String.IsNullOrWhiteSpace(result) ? Loc.T("No reading is available for that command.") : result;
            if (focusScoreAfterMove && SelectedGlobalIndex() != before && eventList.Items.Count > 0)
            {
                eventList.Focus();
                return;
            }
            statusBox.Focus();
            statusBox.SelectionStart = 0;
            statusBox.SelectionLength = 0;
        }
    }
}
