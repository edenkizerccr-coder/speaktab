using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class ChatConnection168Probe
{
    private static readonly BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;
    private static object Get(object target, string name) { return target.GetType().GetField(name, Fields).GetValue(target); }
    private static void Set(object target, string name, object value) { target.GetType().GetField(name, Fields).SetValue(target, value); }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }
    private static string Plain(ToolStripMenuItem item) { return item.Text.Replace("&", ""); }
    private static char Mnemonic(ToolStripMenuItem item)
    {
        int at = item.Text.IndexOf('&');
        return at < 0 || at + 1 == item.Text.Length ? '\0' : Char.ToUpperInvariant(item.Text[at + 1]);
    }
    private static ToolStripMenuItem Child(ToolStripItemCollection items, string start)
    {
        return items.OfType<ToolStripMenuItem>().Single(i => Plain(i).StartsWith(start, StringComparison.Ordinal));
    }
    private static bool ShowsKey(ToolStripMenuItem item, string key)
    {
        return (item.ShortcutKeyDisplayString ?? "").IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 ||
            (item.ShortcutKeys != Keys.None && new KeysConverter().ConvertToString(item.ShortcutKeys)
                .IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0);
    }
    private static bool Invoke(ReaderForm reader, Keys key)
    {
        var method = typeof(ReaderForm).GetMethod("HandleChatShortcut", Fields);
        return ((Task<bool>)method.Invoke(reader, new object[] { key })).GetAwaiter().GetResult();
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            using (var reader = ReaderProbeSetup.Create())
            {
                var menu = reader.MainMenuStrip.Items;
                var chat = Child(menu, "ChatGPT");
                var items = chat.DropDownItems.OfType<ToolStripMenuItem>().ToArray();
                string[] labels = {
                    "Open or hide written AI questions", "Focus written question",
                    "Read full written answer", "Answer service status",
                    "Temporarily silence written answer speech", "Resume written answer speech",
                    "Replay written answer"
                };
                char[] letters = { 'O', 'F', 'E', 'N', 'L', 'U', 'Y' };
                Check(Plain(chat) == "ChatGPT, Claude and Gemini" && items.Length >= labels.Length && Mnemonic(chat) == 'C',
                    "ChatGPT, Claude and Gemini menu preserves Alt+C and written-question actions");
                for (int i = 0; i < labels.Length; i++)
                {
                    var action = items.Single(item => Plain(item).StartsWith(labels[i], StringComparison.Ordinal));
                    Check(Mnemonic(action) == letters[i] &&
                        (action.AccessibleDescription ?? "").Contains("Menu keys Alt C, then " + letters[i]),
                        "Written ChatGPT action and menu route: " + labels[i]);
                }
                Check(ShowsKey(items.Single(item => Plain(item).StartsWith(labels[0], StringComparison.Ordinal)), "Ctrl+Shift+C") &&
                    ShowsKey(items.Single(item => Plain(item).StartsWith(labels[1], StringComparison.Ordinal)), "F5") &&
                    ShowsKey(items.Single(item => Plain(item).StartsWith(labels[2], StringComparison.Ordinal)), "F6") &&
                    ShowsKey(items.Single(item => Plain(item).StartsWith(labels[3], StringComparison.Ordinal)), "Ctrl+Alt+C") &&
                    ShowsKey(items.Single(item => Plain(item).StartsWith(labels[6], StringComparison.Ordinal)), "F7"),
                    "Written ChatGPT shortcuts remain visible");
                var chooseService = items.Single(item => Plain(item).StartsWith("Choose answer service", StringComparison.Ordinal));
                Check(Mnemonic(chooseService) == 'J' && ShowsKey(chooseService, "Ctrl+Alt+J") &&
                    (chooseService.AccessibleDescription ?? "").Contains("Menu keys Alt C, then J"),
                    "ChatGPT, Claude and Gemini have a direct, discoverable service choice");

                var teacherMenu = Child(menu, "AI teacher");
                var teacherItems = teacherMenu.DropDownItems.OfType<ToolStripMenuItem>().ToArray();
                string[] teacherLabels = { "Start continuous AI teacher", "Stop AI teacher and microphone",
                    "Read AI teacher status", "Test AI teacher voice" };
                char[] teacherLetters = { 'S', 'T', 'B', 'F' };
                Check(Mnemonic(teacherMenu) == 'A' && teacherItems.Length == teacherLabels.Length,
                    "AI teacher has its own Alt+A action menu");
                for (int i = 0; i < teacherLabels.Length; i++)
                    Check(Plain(teacherItems[i]).StartsWith(teacherLabels[i], StringComparison.Ordinal) &&
                        Mnemonic(teacherItems[i]) == teacherLetters[i],
                        "AI teacher action and access key: " + teacherLabels[i]);
                Check(ShowsKey(teacherItems[0], "F8") && ShowsKey(teacherItems[1], "F9") &&
                    ShowsKey(teacherItems[2], "Ctrl+Alt+I") &&
                    ShowsKey(teacherItems[3], "Ctrl+Alt+T"),
                    "AI teacher direct keys are preserved");

                var voiceMenu = Child(menu, "Voice control");
                var voiceItems = voiceMenu.DropDownItems.OfType<ToolStripMenuItem>().ToArray();
                Check(Mnemonic(voiceMenu) == 'V' && voiceItems.Length == 2 &&
                    Plain(voiceItems[0]).StartsWith("Voice control on/off") &&
                    Plain(voiceItems[1]).StartsWith("Voice control window") &&
                    Mnemonic(voiceItems[0]) == 'G' && Mnemonic(voiceItems[1]) == 'J' &&
                    ShowsKey(voiceItems[0], "Ctrl+Alt+L"),
                    "Voice control Alt+V has only local microphone actions");
                Check(items.Concat(teacherItems).Concat(voiceItems).All(i =>
                    !Plain(i).Contains("settings") && !Plain(i).Contains("setup") &&
                    !Plain(i).Contains("help") && !Plain(i).StartsWith("Connect ") &&
                    !Plain(i).Contains("model")),
                    "Visible action menus contain no configuration or mixed help leaves");

                var settings = Child(menu, "Settings");
                Check(!settings.DropDownItems.OfType<ToolStripMenuItem>().Any(i =>
                    Plain(i) == "Voice and ChatGPT"), "Settings no longer has a mixed Voice and ChatGPT group");
                var chatSettings = Child(settings.DropDownItems, "ChatGPT");
                var teacherSettings = Child(settings.DropDownItems, "AI teacher");
                var voiceSettings = Child(settings.DropDownItems, "Voice control");
                Check(Mnemonic(settings) == 'S' && Mnemonic(chatSettings) == 'C' &&
                    Mnemonic(teacherSettings) == 'A' && Mnemonic(voiceSettings) == 'V',
                    "Settings has separate ChatGPT, AI teacher and Voice control groups");
                var chooseSetting = Child(chatSettings.DropDownItems, "Choose written answer model");
                var connectSetting = Child(chatSettings.DropDownItems, "Connect ChatGPT for questions and repair");
                var setupSetting = Child(teacherSettings.DropDownItems, "AI teacher voice and key setup");
                Check(Mnemonic(chooseSetting) == 'H' && Mnemonic(connectSetting) == 'N' &&
                    ShowsKey(chooseSetting, "Ctrl+Alt+M") && ShowsKey(connectSetting, "F4") &&
                    ShowsKey(setupSetting, "Ctrl+Alt+O") &&
                    teacherSettings.DropDownItems.OfType<ToolStripMenuItem>().All(i =>
                        !Plain(i).StartsWith("Remember ")),
                    "Connection, model and one AI teacher setup are in Settings");

                var oldVoiceRoutes = (Dictionary<char, ToolStripMenuItem>)Get(voiceMenu.DropDown, "oldCommands");
                var oldSettingsRoutes = (Dictionary<char, ToolStripMenuItem>)Get(voiceSettings.DropDown, "oldCommands");
                Check("STILREADOBFHWGJX".All(c => oldVoiceRoutes.ContainsKey(c)) &&
                    !oldVoiceRoutes.ContainsKey('M') && !oldVoiceRoutes.ContainsKey('U') &&
                    !oldVoiceRoutes.ContainsKey('K'),
                    "Surviving old Alt+V letters work; retired remember, routing report and mixed help do not");
                Check("LAC TSOHN".Replace(" ", "").All(c => oldSettingsRoutes.ContainsKey(c)),
                    "Old Alt+S,V settings letters route to their surviving controls");

                var help = Child(menu, "Help");
                var helpKeys = Child(help.DropDownItems, "Keyboard");
                var settingsKeyboard = Child(settings.DropDownItems, "Keyboard");
                var customize = Child(settingsKeyboard.DropDownItems, "Customize keyboard shortcuts");
                var oldHelpKeys = (Dictionary<char, ToolStripMenuItem>)Get(helpKeys.DropDown, "oldCommands");
                Check(Mnemonic(settingsKeyboard) == 'K' && Mnemonic(customize) == 'M' &&
                    helpKeys.DropDownItems.OfType<ToolStripMenuItem>().Count() == 2 &&
                    oldHelpKeys.ContainsKey('M') && Object.ReferenceEquals(oldHelpKeys['M'], customize),
                    "Shortcut customization is visible only at Settings > Keyboard Alt+S,K,M; old Alt+H,K,M still routes there");
                Check(ShowsKey(Child(helpKeys.DropDownItems, "Help for focused control"), "F1") &&
                    Child(helpKeys.DropDownItems, "Complete keyboard reference") != null &&
                    ShowsKey(Child(help.DropDownItems, "Guided tutorials"), "Ctrl+Shift+H") &&
                    ShowsKey(Child(help.DropDownItems, "User guide"), "Ctrl+Shift+U") &&
                    ShowsKey(Child(help.DropDownItems, "Find a command"), "Ctrl+Alt+P") &&
                    ShowsKey(Child(help.DropDownItems, "Voice control phrases"), "Ctrl+Shift+X"),
                    "Central Help exposes F1, manual, tutorials, command finder, key reference and voice phrases");

                var actions = (List<ReaderShortcutAction>)Get(reader, "readerShortcutActions");
                var keys = new[] { Keys.Control | Keys.Shift | Keys.C, Keys.F4, Keys.Control | Keys.Alt | Keys.M };
                foreach (Keys key in keys)
                    Check(actions.Count(a => a.Key == key) == 1,
                        "One registered action owns " + ReaderShortcutAction.KeyText(key));
                Check(actions.All(a => a.Key != (Keys.Control | Keys.Alt | Keys.R) &&
                    a.Key != (Keys.Control | Keys.Alt | Keys.W)),
                    "Retired Ctrl+Alt+R and Ctrl+Alt+W are not registered reader commands");
                Check(actions.Any(a => a.Id == "ChatGPT > Show or hide chat panel" &&
                    a.Key == (Keys.Control | Keys.Shift | Keys.C)) &&
                    actions.Any(a => a.Id == "ChatGPT > Connect ChatGPT" && a.Key == Keys.F4) &&
                    actions.Any(a => a.Id == "ChatGPT > Choose model" &&
                        a.Key == (Keys.Control | Keys.Alt | Keys.M)),
                    "Existing saved shortcut action IDs remain usable");

                var panel = (MainChatPanel)Get(reader, "mainChat");
                Set(panel, "loading", true);
                var tabs = (TabControl)Get(panel, "conversations");
                var teacher = (PracticeGuideForm)Get(panel, "teacherGuide");
                var window = (Form)Get(reader, "chatWindow");
                var readerStatus = (TextBox)Get(reader, "statusBox");
                Check(tabs.TabPages[0].Text == "Written ChatGPT questions" &&
                    tabs.TabPages[1].Text == "AI teacher", "The two chat tabs name their distinct purposes");
                reader.ShowInTaskbar = false;
                reader.Opacity = 0;
                reader.Show();
                Application.DoEvents();
                var oldVoiceMnemonic = voiceMenu.DropDown.GetType().GetMethod("ProcessMnemonic", Fields);
                bool quietBefore = (bool)Get(reader, "quietPlaybackAnnouncements");
                Check(oldVoiceMnemonic != null &&
                    (bool)oldVoiceMnemonic.Invoke(voiceMenu.DropDown, new object[] { 'I' }),
                    "Old Alt+V,I route dispatches its moved playback command");
                Application.DoEvents();
                Check((bool)Get(reader, "quietPlaybackAnnouncements") != quietBefore,
                    "Old Alt+V,I changes playback announcement state");
                oldVoiceMnemonic.Invoke(voiceMenu.DropDown, new object[] { 'I' });
                Application.DoEvents();
                Check((bool)Get(reader, "quietPlaybackAnnouncements") == quietBefore,
                    "Old Alt+V,I can restore the original playback announcement state");

                var findCommand = Child(help.DropDownItems, "Find a command");
                var readerKeyDown = typeof(ReaderForm).GetMethod("OnReaderKeyDown", Fields);
                readerKeyDown.Invoke(reader, new object[] { reader,
                    new KeyEventArgs(Keys.Control | Keys.Alt | Keys.P) });
                Application.DoEvents();
                var commandPalette = (Form)Get(reader, "commandPalette");
                Check(commandPalette != null && commandPalette.Visible,
                    "Ctrl+Alt+P opens the command finder");
                commandPalette.Close();
                Check(Mnemonic(help) == 'H' && Mnemonic(findCommand) == 'F' &&
                    (findCommand.AccessibleDescription ?? "").Contains("Menu keys Alt H, then F"),
                    "Help > Find a command has the Alt+H,F keyboard route");
                findCommand.PerformClick();
                Application.DoEvents();
                commandPalette = (Form)Get(reader, "commandPalette");
                Check(commandPalette != null && commandPalette.Visible,
                    "Help > Find a command opens the command finder");
                commandPalette.Close();

                var rememberKey = (CheckBox)Get(teacher, "remember");
                bool rememberedBefore = rememberKey.Checked;
                Check(!Invoke(reader, Keys.Control | Keys.Alt | Keys.R) &&
                    !Invoke(reader, Keys.Control | Keys.Alt | Keys.W) &&
                    rememberKey.Checked == rememberedBefore,
                    "Retired Ctrl+Alt+R/W cannot toggle the teacher key or open a routing report");

                var writtenGuide = (PracticeGuideForm)Get(panel, "guide");
                bool inactiveF5 = Invoke(reader, Keys.F5);
                Check(!panel.LiveTeacherActive && inactiveF5 &&
                    window.Visible && tabs.SelectedIndex == 0 &&
                    ((TextBox)Get(writtenGuide, "question")).Focused && !panel.LiveTeacherActive,
                    "F5 opens and focuses written questions without starting the teacher");

                var fake = new LiveGuitarTeacher(() => Task.FromResult("test"));
                Set(teacher, "teacher", fake);
                Set(fake, "messageSendOverride", new Func<object, Task>(o => Task.FromResult(0)));

                panel.HandleShortcutAsync(Keys.F8).GetAwaiter().GetResult();
                Check(panel.LiveTeacherActive && tabs.SelectedIndex == 1,
                    "F8 starts the separate live teacher without using written chat");
                Check(Invoke(reader, Keys.Control | Keys.Shift | Keys.C) && window.Visible &&
                    tabs.SelectedIndex == 0 && panel.LiveTeacherActive,
                    "Ctrl+Shift+C shows written questions while leaving the teacher running");
                Check(readerStatus.Text.Contains("F9") && readerStatus.Text.Contains("teacher"),
                    "Switching to written questions announces how to stop the active teacher");
                tabs.SelectedIndex = 1;
                readerStatus.Clear();
                Check(Invoke(reader, Keys.F5) && tabs.SelectedIndex == 0 && panel.LiveTeacherActive &&
                    ((TextBox)Get(writtenGuide, "question")).Focused &&
                    readerStatus.Text.IndexOf("teacher", StringComparison.OrdinalIgnoreCase) < 0 &&
                    readerStatus.Text.IndexOf("F9", StringComparison.OrdinalIgnoreCase) < 0,
                    "F5 focuses written questions without a teacher status or state change");
                tabs.SelectedIndex = 1;
                readerStatus.Clear();
                tabs.SelectedIndex = 0;
                Check(panel.LiveTeacherActive,
                    "Manual tab switch leaves the active teacher connected");
                Check(Invoke(reader, Keys.Control | Keys.Shift | Keys.C) && !window.Visible &&
                    panel.LiveTeacherActive,
                    "Repeating Ctrl+Shift+C returns to the score without stopping the teacher");
                Check(readerStatus.Text.Contains("F9") && readerStatus.Text.Contains("teacher"),
                    "Returning to the score announces how to stop the active teacher");
                panel.HandleShortcutAsync(Keys.F9).GetAwaiter().GetResult();
                Check(!panel.LiveTeacherActive, "F9 still stops the teacher and microphone");

                tabs.SelectedIndex = 1;
                Check(Invoke(reader, Keys.Control | Keys.Shift | Keys.C) && window.Visible &&
                    tabs.SelectedIndex == 0,
                    "Ctrl+Shift+C selects written questions from an inactive teacher tab");
                reader.Close();
            }
            Console.WriteLine("No real microphone, account sign-in, browser, or AI request used.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetBaseException());
            return 1;
        }
    }
}
