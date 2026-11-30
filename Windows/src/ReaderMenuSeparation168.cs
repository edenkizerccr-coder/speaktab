using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public partial class ReaderForm
    {
        private static ToolStripMenuItem MoveMenuAction(ToolStripMenuItem source,
            ToolStripMenuItem destination, string oldCaption, string newCaption = null)
        {
            var item = FindSettingCommand(source, oldCaption);
            source.DropDownItems.Remove(item);
            if (newCaption != null) item.Text = newCaption;
            destination.DropDownItems.Add(item);
            return item;
        }

        private void RetireMenuAction(ToolStripMenuItem source, string caption)
        {
            var item = FindSettingCommand(source, caption);
            source.DropDownItems.Remove(item);
            var action = readerShortcutActions.FirstOrDefault(a => Object.ReferenceEquals(a.Item, item));
            if (action != null)
            {
                var inert = new ToolStripMenuItem("Retired command; use Settings or Help");
                action.Item = inert;
                action.BasicKey = Keys.None;
                action.DefaultKey = Keys.None;
                action.Key = Keys.None;
                Disposed += delegate { inert.Dispose(); };
            }
            item.Dispose();
        }

        private void SeparateConversationMenus(MenuStrip menu, ToolStripMenuItem playback,
            ToolStripMenuItem chat, ToolStripMenuItem voiceMenu, ToolStripMenuItem help)
        {
            // These letters are the former Voice menu's final access keys. Keep
            // surviving routes for existing keyboard users without showing mixed
            // actions in the new local Voice control menu.
            var oldVoiceKeys = new Dictionary<char, ToolStripMenuItem>();
            foreach (var item in voiceMenu.DropDownItems.OfType<ToolStripMenuItem>())
            {
                int mark = item.Text.IndexOf('&');
                if (mark >= 0 && mark + 1 < item.Text.Length)
                    oldVoiceKeys.Add(Char.ToUpperInvariant(item.Text[mark + 1]), item);
            }

            var teacher = new ToolStripMenuItem("&AI teacher");
            menu.Items.Insert(menu.Items.IndexOf(voiceMenu), teacher);
            voiceMenu.Text = "&Voice control";

            MoveMenuAction(voiceMenu, teacher, "Start continuous AI teacher");
            MoveMenuAction(voiceMenu, teacher, "Stop AI teacher and microphone");
            MoveMenuAction(voiceMenu, playback, "Silence or resume playback announcements");
            MoveMenuAction(voiceMenu, chat, "Temporarily silence ChatGPT speech");
            MoveMenuAction(voiceMenu, chat, "Resume ChatGPT speech");
            var replayWritten = MoveMenuAction(voiceMenu, chat, "Replay answer", "Repla&y written answer");
            replayWritten.Click += delegate { mainChat.SelectWrittenTab(); };
            var teacherStatus = MoveMenuAction(voiceMenu, teacher, "Read voice status", "Read AI teacher status (&B)");
            teacherStatus.Click += delegate { mainChat.SelectTeacherTab(); };
            var teacherTest = MoveMenuAction(voiceMenu, teacher, "Test voice", "Test AI teacher voice (&F)");
            teacherTest.Click += delegate { mainChat.SelectTeacherTab(); };
            MoveMenuAction(voiceMenu, help, "Voice control phrases", "Voice control phrases (&X)");

            // Setup commands keep their original direct-key actions and old menu
            // mnemonics, but are only visible through the matching Settings group.
            foreach (string caption in new[] { "Save voice setup", "AI teacher API access key",
                "Faster speech", "Slower speech" })
                voiceMenu.DropDownItems.Remove(FindSettingCommand(voiceMenu, caption));

            var retired = new HashSet<ToolStripMenuItem>();
            foreach (string caption in new[] { "Remember AI teacher access key on/off",
                "Explain conversation speech routing", "Voice control, AI teacher and speech help" })
            {
                var item = FindSettingCommand(voiceMenu, caption);
                retired.Add(item);
                RetireMenuAction(voiceMenu, caption);
            }

            // The Settings menu owns local microphone setup. Only the local
            // microphone toggle and window remain visible here.
            for (int i = voiceMenu.DropDownItems.Count - 1; i >= 0; i--)
                if (voiceMenu.DropDownItems[i] is ToolStripSeparator)
                {
                    var separator = voiceMenu.DropDownItems[i];
                    voiceMenu.DropDownItems.RemoveAt(i);
                    separator.Dispose();
                }
            FindSettingCommand(voiceMenu, "Voice control on/off").Text = "Voice control on/off (&G)";
            FindSettingCommand(voiceMenu, "Voice control window").Text = "Voice control window (&J)";

            var voiceCompatibility = LegacyMenuDropDown.Attach(voiceMenu);
            foreach (var pair in oldVoiceKeys)
                if (!retired.Contains(pair.Value)) voiceCompatibility.Keep(pair.Key, pair.Value);
            // This reference chooser moved to Settings before oldVoiceKeys was
            // captured; its former Alt+V,D route still opens the same chooser.
            var referenceAction = readerShortcutActions.First(a => a.Id ==
                "Voice > Add alternate lesson reference file...").Item;
            voiceCompatibility.Keep('D', referenceAction);

            // Older ChatGPT menu letters still reach the moved Settings actions.
            var chatCompatibility = LegacyMenuDropDown.Attach(chat);
            chatCompatibility.Keep('C', chatConnectSetting);
            chatCompatibility.Keep('H', chatModelSetting);
            chatCompatibility.Keep('R', chatRefreshSetting);
            FindSettingCommand(chat, "Open or hide written ChatGPT questions").Text =
                "&Open or hide written AI questions";
            FindSettingCommand(chat, "Focus ChatGPT question").Text = "&Focus written question";
            FindSettingCommand(chat, "Read full answer").Text = "R&ead full written answer";
            FindSettingCommand(chat, "Connection status").Text = "Answer service status (&N)";
            FindSettingCommand(chat, "Temporarily silence ChatGPT speech").Text =
                "Temporarily si&lence written answer speech";
            FindSettingCommand(chat, "Resume ChatGPT speech").Text =
                "Res&ume written answer speech";

            // F12 is playback feedback, independent of either AI conversation.
            FindSettingCommand(playback, "Silence or resume playback announcements").Text =
                "Silence or resume playback announcements (&Q)";
            FindSettingCommand(teacher, "Start continuous AI teacher").Text =
                "&Start continuous AI teacher";
            FindSettingCommand(teacher, "Stop AI teacher and microphone").Text =
                "S&top AI teacher and microphone";
        }
    }
}
