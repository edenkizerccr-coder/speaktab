using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using AccessibleGuitarTabReader;

internal static class ReaderSettingsMenuProbe
{
    [STAThread]
    private static void Main()
    {
        typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale", true)
            .GetMethod("Select", BindingFlags.Static | BindingFlags.NonPublic)
            .Invoke(null, new object[] { "en-US" });
        typeof(ReaderForm).GetField("ShortcutSettingsPathOverride", BindingFlags.Static | BindingFlags.NonPublic)
            .SetValue(null, System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid() + ".json"));
        using (var reader = ReaderProbeSetup.Create())
        {
            var menu = reader.MainMenuStrip.Items;
            var settings = Item(menu, "Settings");
            var reading = Item(settings.DropDownItems, "Reading");
            var playback = Item(settings.DropDownItems, "Playback and practice");
            var writtenChat = Item(settings.DropDownItems, "ChatGPT");
            var teacher = Item(settings.DropDownItems, "AI teacher");
            var voice = Item(settings.DropDownItems, "Voice control");
            var keyboardSettings = Item(settings.DropDownItems, "Keyboard");
            var help = Item(menu, "Help");
            var keyboard = Item(help.DropDownItems, "Keyboard commands");
            Require(menu.OfType<ToolStripMenuItem>().All(i => Plain(i) != "Keyboard"),
                "Keyboard commands is a Help item, not a top-level menu");
            Require(reading.DropDownItems.OfType<ToolStripMenuItem>().Count() == 9, "reading settings count");
            var noteNames = Item(reading.DropDownItems, "Note names");
            Require(noteNames.AccessibleDescription.Contains("Alt S, then R, then M"),
                "independent note-name setting is discoverable by its menu route");
            Require(Item(reading.DropDownItems, "Nashville numbers").Text.StartsWith("&N") &&
                Item(reading.DropDownItems, "Nashville numbers").AccessibleDescription.Contains("major tonic"),
                "Nashville key choice is in Reading with an exact access key and purpose");
            Require(playback.DropDownItems.OfType<ToolStripMenuItem>().Count() == 10, "playback settings count");
            Require(Item(playback.DropDownItems, "MIDI foot pedal control").ShortcutKeys ==
                (Keys.Control | Keys.Alt | Keys.F7), "MIDI pedal setting keeps its direct shortcut");
            Require(writtenChat.DropDownItems.OfType<ToolStripMenuItem>().Count() == 5 &&
                teacher.DropDownItems.OfType<ToolStripMenuItem>().Count() == 3 &&
                voice.DropDownItems.OfType<ToolStripMenuItem>().Count() == 1,
                "ChatGPT, AI teacher and local Voice control settings are separate");
            Require(settings.DropDownItems.OfType<ToolStripMenuItem>().All(i =>
                Plain(i) != "Voice and ChatGPT"), "mixed Voice and ChatGPT group is absent");
            Require(Item(teacher.DropDownItems, "AI teacher voice and key setup").AccessibleDescription.Contains("Ctrl+Shift+K") &&
                Item(teacher.DropDownItems, "Teacher profile and spoken onboarding").AccessibleDescription.Contains("AI teacher voice and key setup"),
                "teacher key and profile guidance is adjacent to the one setup dialog");
            Require(settings.DropDownItems.OfType<ToolStripMenuItem>().All(i => !Plain(i).Contains("Explain settings")),
                "no separate settings explanation");
            Require(Item(keyboardSettings.DropDownItems, "Customize keyboard shortcuts").Text.Contains("&"),
                "shortcut customization is in Settings > Keyboard");
            Require(Item(settings.DropDownItems, "Set up Braille for JAWS").Text.Contains("&"),
                "JAWS setup remains available");
            Require(Item(settings.DropDownItems, "Show welcome guide at startup").Text.Contains("&"),
                "welcome preference remains available");
            foreach (var leaf in SettingsLeaves(settings))
                Require((leaf.AccessibleDescription ?? "").Length > 35 &&
                    (leaf.AccessibleDescription ?? "").Contains("Menu keys "),
                    "setting has purpose and access route: " + Plain(leaf));
            Require(!keyboard.HasDropDownItems && keyboard.Text.Contains("&K"),
                "Help Keyboard commands opens directly with K");
            Require(!help.DropDownItems.OfType<ToolStripMenuItem>().Any(i =>
                Plain(i).Contains("Customize") || Plain(i).Contains("focused control")),
                "Help has no visible shortcut setting or focused-control action");
            Require(Item(help.DropDownItems, "Find a command").ShortcutKeys ==
                (Keys.Control | Keys.Alt | Keys.P), "command finder is a direct Help item with its shortcut retained");
            Require(help.DropDownItems.OfType<ToolStripMenuItem>().All(i =>
                !Plain(i).Contains("Welcome")), "Help has no duplicate Welcome");
            Require(help.DropDownItems.OfType<ToolStripMenuItem>().Count(i =>
                Plain(i).Contains("Keyboard")) == 1, "Help has one direct Keyboard commands item");
            Require(help.DropDownItems.OfType<ToolStripMenuItem>().Count(i =>
                Plain(i).Contains("Braille music")) == 1, "one Braille course entry in Help");
            Require(Plain(Item(help.DropDownItems, "Braille music course")).Contains("(8)"),
                "Braille course access key 8");
            Require(Item(reading.DropDownItems, "Skip Beat attributes now").AccessibleDescription.Contains("F3"),
                "one-shot Skip Beat attributes command and explanation are in Settings");
            Require(Item(reading.DropDownItems, "Skip Beat attributes now").ShortcutKeyDisplayString == "F3",
                "Settings route displays the preserved F3 command");
            var actions = (List<ReaderShortcutAction>)typeof(ReaderForm).GetField("readerShortcutActions",
                BindingFlags.Instance | BindingFlags.NonPublic).GetValue(reader);
            var skip = actions.Single(a => a.Id == "Settings > Reading > Skip Beat attributes now...");
            var direct = (Dictionary<Keys, ToolStripMenuItem>)typeof(ReaderForm).GetField("directReaderShortcuts",
                BindingFlags.Instance | BindingFlags.NonPublic).GetValue(reader);
            var focusedHelp = actions.Single(a => a.Id == "Help > Help for focused control");
            Require(focusedHelp.Key == Keys.F1 && direct.ContainsKey(Keys.F1) &&
                ReferenceEquals(direct[Keys.F1], focusedHelp.Item),
                "F1 help remains registered without a visible menu item");
            Require(skip.Key == Keys.F3 && direct.ContainsKey(Keys.F3) &&
                ReferenceEquals(direct[Keys.F3], skip.Item),
                "F3 still dispatches the one-shot skip action immediately");
            reader.Show(); Application.DoEvents();
            var processKey = typeof(ReaderForm).GetMethod("ProcessCmdKey",
                BindingFlags.Instance | BindingFlags.NonPublic);
            object[] aliasArgs = { Message.Create(reader.Handle, 0x0104, IntPtr.Zero, IntPtr.Zero), Keys.Alt | Keys.K };
            Require((bool)processKey.Invoke(reader, aliasArgs) &&
                Application.OpenForms.OfType<KeyboardReferenceForm>().Any(form => form.Visible),
                "former Alt+K opens Keyboard commands directly");
            Application.OpenForms.OfType<KeyboardReferenceForm>().Single().Close();
            CheckSettingDialog(false);
            CheckSettingDialog(true);
            CheckChoiceSettingDialog();
            CheckPlaybackExplanations();
            CheckVoiceSettingDialog(Item(writtenChat.DropDownItems, "Speak written answers on/off"));
            CheckBrailleCourse();
        }
        CheckShortcutMigration("Help > Keyboard shortcuts", "Help > Keyboard commands");
        CheckShortcutMigration("Keyboard > Complete keyboard reference", "Help > Keyboard commands");
        CheckShortcutMigration("Help > Keyboard > Complete keyboard reference", "Help > Keyboard commands");
        CheckShortcutMigration("Help > Keyboard commands", "Help > Keyboard commands");
        CheckShortcutMigration("Keyboard > Customize keyboard shortcuts...",
            "Settings > Keyboard > Customize keyboard shortcuts...");
        CheckShortcutMigration("Help > Keyboard > Customize keyboard shortcuts...",
            "Settings > Keyboard > Customize keyboard shortcuts...");
        CheckShortcutMigration("Navigate > Full description of beat", "Navigate > Go to Beat attributes");
        Console.WriteLine("Reader Settings, Keyboard, Help, Braille course, and adjacent explanations passed.");
    }

    private static void CheckShortcutMigration(string savedId, string currentId)
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        Keys key = Keys.Control | Keys.Alt | Keys.F11;
        File.WriteAllText(path, new JavaScriptSerializer().Serialize(
            new Dictionary<string, int> { { savedId, (int)key } }));
        typeof(ReaderForm).GetField("ShortcutSettingsPathOverride", BindingFlags.Static | BindingFlags.NonPublic)
            .SetValue(null, path);
        for (int pass = 0; pass < 2; pass++)
        {
            using (var reader = ReaderProbeSetup.Create())
            {
                var field = typeof(ReaderForm).GetField("readerShortcutActions",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                var actions = (List<ReaderShortcutAction>)field.GetValue(reader);
                var action = actions.Single(a => a.Id == currentId);
                Require(action.Key == key && action.Item.ShortcutKeys == key,
                    "saved shortcut survives migration: " + savedId);
                ReaderShortcutStore.Save(path, actions);
                Require(ReaderShortcutStore.Load(path).ContainsKey(currentId),
                    "saved shortcut uses current visible route");
            }
        }
    }

    private static void CheckSettingDialog(bool welcome)
    {
        Type type = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.ReaderSettingDialog", true);
        var constructor = type.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).Single();
        using (var dialog = (Form)constructor.Invoke(new object[] {
            welcome ? "Show welcome guide at startup" : "Pitch-only reading",
            "Explanation of this setting.", false, null, 0, welcome
        }))
        {
            var panel = dialog.Controls.OfType<TableLayoutPanel>().Single();
            var setting = panel.Controls.OfType<CheckBox>().Single();
            var explanation = panel.Controls.OfType<TextBox>().Single();
            Require(setting.TabIndex == 0 && explanation.TabIndex == 1 &&
                explanation.ReadOnly && explanation.Text == "Explanation of this setting.",
                "one Tab from selected setting to explanation");
            dialog.Show();
            Application.DoEvents();
            Require(setting.Focused, "setting has initial focus");
            dialog.SelectNextControl(setting, true, true, true, true);
            Application.DoEvents();
            Require(explanation.Focused, "one Tab reaches the setting explanation");
            dialog.SelectNextControl(explanation, false, true, true, true);
            Application.DoEvents();
            Require(setting.Focused, "Shift+Tab returns from explanation to the setting");
            var actions = panel.Controls.OfType<FlowLayoutPanel>().Single();
            Require(actions.Controls.OfType<Button>().Any(b => b.Text.Contains("Apply")), "Apply remains explicit");
            Require(actions.Controls.OfType<Button>().Count(b => b.Text.Contains("Open welcome guide now")) ==
                (welcome ? 1 : 0), "welcome reopen button in same dialog");
            dialog.Close();
        }
    }

    private static void CheckPlaybackExplanations()
    {
        using (var dialog = new PlaybackSettingsForm(100, 90, false, null, 0, false, true))
        {
            var panel = dialog.Controls.OfType<FlowLayoutPanel>().Single();
            var speed = panel.Controls.OfType<NumericUpDown>().Single(n =>
                n.AccessibleName == "Playback speed percent");
            var tempo = panel.Controls.OfType<NumericUpDown>().Single(n =>
                n.AccessibleName == "Practice beats per minute");
            Require(panel.Controls.GetChildIndex(speed) + 1 ==
                panel.Controls.GetChildIndex(panel.Controls.OfType<TextBox>().Single(t =>
                    t.AccessibleName == "Playback speed explanation")), "speed explanation follows speed");
            Require(panel.Controls.GetChildIndex(tempo) + 1 ==
                panel.Controls.GetChildIndex(panel.Controls.OfType<TextBox>().Single(t =>
                    t.AccessibleName == "Practice tempo explanation")), "tempo explanation follows tempo");
            CheckNextExplanation(panel, panel.Controls.OfType<CheckBox>().Single(c =>
                c.Text.StartsWith("Steady down-strums", StringComparison.Ordinal)), "Steady down-strums explanation");
            CheckNextExplanation(panel, panel.Controls.OfType<CheckBox>().Single(c =>
                c.AccessibleName == "Enhanced acoustic guitar sound"), "Enhanced acoustic guitar sound explanation");
            var speedHelp = panel.Controls.OfType<TextBox>().Single(t =>
                t.AccessibleName == "Playback speed explanation");
            dialog.Show(); Application.DoEvents();
            Require(speed.Focused, "default playback speed receives initial focus");
            CheckFocusRoundTrip(dialog, speed, speedHelp, "default playback speed");
            dialog.Close();
        }
        using (var dialog = new PlaybackSettingsForm(100, 90, false, new BeatChart(), 0, false))
        {
            var panel = dialog.Controls.OfType<FlowLayoutPanel>().Single();
            CheckNextExplanation(panel, panel.Controls.OfType<ComboBox>().Single(c =>
                c.AccessibleName == "Instrument sound for this reading"), "Instrument sound explanation");
            var instrument = panel.Controls.OfType<ComboBox>().Single(c => c.AccessibleName == "Instrument sound for this reading");
            var explanation = panel.Controls.OfType<TextBox>().Single(t => t.AccessibleName == "Instrument sound explanation");
            dialog.Show(); Application.DoEvents();
            Require(instrument.Focused, "current-reading instrument sound receives initial focus");
            CheckFocusRoundTrip(dialog, instrument, explanation, "current-reading instrument sound");
            dialog.Close();
        }
    }

    private static void CheckVoiceSettingDialog(ToolStripMenuItem route)
    {
        Require((route.AccessibleDescription ?? "").Contains("ChatGPT"),
            "ChatGPT speech preference explains its purpose in Settings");
        Type type = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.ReaderSettingDialog", true);
        var constructor = type.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).Single();
        using (var dialog = (Form)constructor.Invoke(new object[] {
            "Speak ChatGPT answers on/off", "Choose whether SpeakTab speaks ChatGPT answers.",
            null, null, 0, false
        }))
        {
            var panel = dialog.Controls.OfType<TableLayoutPanel>().Single();
            var action = panel.Controls.OfType<Button>().Single();
            var explanation = panel.Controls.OfType<TextBox>().Single();
            dialog.Show(); Application.DoEvents();
            Require(action.Focused && action.Text.Replace("&", "").Contains("Continue"),
                "Voice preference starts at the named Continue action before change");
            CheckFocusRoundTrip(dialog, action, explanation, "Voice preference");
            dialog.Close();
        }
    }

    private static void CheckFocusRoundTrip(Form dialog, Control setting, TextBox explanation, string label)
    {
        dialog.SelectNextControl(setting, true, true, true, true);
        Application.DoEvents();
        Require(explanation.Focused && explanation.ReadOnly,
            "one Tab from " + label + " reaches its explanation");
        dialog.SelectNextControl(explanation, false, true, true, true);
        Application.DoEvents();
        Require(setting.Focused, "Shift+Tab returns from " + label + " explanation to choice");
    }

    private static void CheckChoiceSettingDialog()
    {
        Type type = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.ReaderSettingDialog", true);
        var constructor = type.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).Single();
        using (var dialog = (Form)constructor.Invoke(new object[] {
            "Pitch labels", "Explanation of this setting.", null, new[] { "As supplied", "Sounding pitch" }, 0, false
        }))
        {
            var panel = dialog.Controls.OfType<TableLayoutPanel>().Single();
            Require(panel.Controls.OfType<ComboBox>().Single().TabIndex == 0 &&
                panel.Controls.OfType<TextBox>().Single().TabIndex == 1,
                "choice setting is followed by its explanation");
            dialog.Show();
            Application.DoEvents();
            var choice = panel.Controls.OfType<ComboBox>().Single();
            var explanation = panel.Controls.OfType<TextBox>().Single();
            Require(choice.Focused, "choice setting has initial focus");
            dialog.SelectNextControl(choice, true, true, true, true);
            Application.DoEvents();
            Require(explanation.Focused, "one Tab from choice reaches explanation");
            dialog.SelectNextControl(explanation, false, true, true, true);
            Application.DoEvents();
            Require(choice.Focused, "Shift+Tab returns to the selected choice");
            dialog.Close();
        }
    }

    private static void CheckNextExplanation(FlowLayoutPanel panel, Control setting, string explanationName)
    {
        var explanation = panel.Controls.OfType<TextBox>().Single(t => t.AccessibleName == explanationName);
        var next = panel.Controls.Cast<Control>().Skip(panel.Controls.GetChildIndex(setting) + 1)
            .First(c => c.TabStop);
        Require(ReferenceEquals(next, explanation) &&
            explanation.ReadOnly, "Tab from " + setting.AccessibleName + " reaches its explanation");
    }

    private static IEnumerable<ToolStripMenuItem> SettingsLeaves(ToolStripMenuItem item)
    {
        var children = item.DropDownItems.OfType<ToolStripMenuItem>().ToArray();
        if (children.Length == 0) { yield return item; yield break; }
        foreach (var child in children)
            foreach (var leaf in SettingsLeaves(child)) yield return leaf;
    }

    private static void CheckBrailleCourse()
    {
        Type type = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.BrailleMusicForm", true);
        var constructor = type.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).Single();
        using (var form = (Form)constructor.Invoke(new object[] { null, null, "", false, null, true }))
        {
            Require(form.AccessibleName == "Braille music course", "course title");
            var panel = form.Controls.OfType<TableLayoutPanel>().Single();
            var chooser = panel.Controls.OfType<TableLayoutPanel>().Single();
            var lessonList = chooser.Controls.OfType<ComboBox>().Single(c => c.AccessibleName == "Braille music lesson");
            var reading = chooser.Controls.OfType<Button>().Single(b => b.Text.Contains("Read 22 Braille music lessons"));
            Require(lessonList.Items.Count == 23 && lessonList.Items.Cast<object>().Select(i => i.ToString()).Distinct().Count() == 23,
                "all 23 unique checked Braille exercises are available in the course");
            Require(panel.Controls.Count == panel.RowStyles.Count && panel.RowStyles.Count == 13,
                "course button does not shift teaching rows");
            Require(chooser.Controls.GetChildIndex(reading) == chooser.Controls.GetChildIndex(lessonList) + 1,
                "reading lessons follow chooser in Tab order");
            Require(panel.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>()
                .Any(b => b.Text.Contains("Check exercise")), "checked exercises remain interactive");
            var load = type.GetMethod("ReadReadingLessons", BindingFlags.Static | BindingFlags.NonPublic);
            string text = (string)load.Invoke(null, new object[] { AppDomain.CurrentDomain.BaseDirectory });
            Require(Regex.Matches(text, @"(?m)^\d\d ").Count == 22 &&
                text.Contains("22 Read a four measure piano piece"), "all 22 reading lessons load");
            form.Show();
            Application.DoEvents();
            Require(chooser.Visible && reading.Visible && lessonList.Visible &&
                panel.Controls.OfType<TextBox>().Any(t => t.AccessibleName == "Worked example explanation" && t.Visible),
                "course chooser, reading button and worked example are visible");
            form.Close();
        }
    }

    private static ToolStripMenuItem Item(ToolStripItemCollection items, string caption)
    {
        return items.OfType<ToolStripMenuItem>().Single(item =>
            Plain(item).StartsWith(caption, StringComparison.Ordinal));
    }

    private static string Plain(ToolStripMenuItem item) { return item.Text.Replace("&", ""); }
    private static void Require(bool condition, string label)
    {
        if (!condition) throw new InvalidOperationException(label);
    }
}
