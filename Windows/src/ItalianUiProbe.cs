using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

// Checks the Italian UI catalog without a screen reader. It covers the Reader
// menu labels, menu descriptions, Settings explanations and a round trip back
// to English.
internal static class ItalianUiProbe
{
    private sealed class MenuEntry
    {
        public string Text;
        public string Description;
    }

    [STAThread]
    private static void Main()
    {
        var locale = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale", true);
        var select = locale.GetMethod("Select", BindingFlags.Static | BindingFlags.NonPublic);
        var english = Menu("en-US", select);
        var italian = Menu("it-IT", select);
        Require(english.Count == italian.Count, "the menu keeps its shape in Italian");

        var allowedSame = new HashSet<string>(StringComparer.Ordinal)
        {
            "File", "Vibrato", "ChatGPT, Claude and Gemini", "AI teacher", "Voice control",
            "Settings", "Reading", "Playback and practice", "Keyboard", "Saved readings",
            "Help", "Playback", "Practice", "Navigate", "Score", "Enter music"
        };
        var untranslated = new List<string>();
        for (int i = 0; i < english.Count; i++)
        {
            if (String.IsNullOrEmpty(english[i].Text)) continue;
            if (english[i].Text == italian[i].Text && !allowedSame.Contains(english[i].Text))
                untranslated.Add(english[i].Text);
        }
        Require(untranslated.Count == 0,
            "every Reader menu label is translated or explicitly allowed: " + String.Join(" | ", untranslated.ToArray()));

        string[] described =
        {
            "File", "Navigate", "Playback", "Practice", "Help",
            "Pitch-only reading...", "Show staff and voice labels...", "Pitch labels...",
            "Playback parts...", "Customize keyboard shortcuts...", "Show welcome guide at startup..."
        };
        foreach (string text in described)
        {
            int index = english.FindIndex(item => item.Text == text);
            Require(index >= 0, "menu item is present: " + text);
            Require(english[index].Description != italian[index].Description,
                "menu description is translated: " + text);
        }

        CheckSettingsExplanations(select);
        CheckStatusMessages(select);
        CheckAccessLetterCatalog(select);
        CheckPlaybackDialog(select);
        CheckWelcomeDialog(select);
        CheckComposerStatus(select);
        CheckComposerMenu(select);
        CheckPracticeDialog(select);
        CheckEnglishRoundTrip(english, select);
        int describedCount = 0;
        int descriptionCount = 0;
        int bodyCount = 0;
        int bodyTranslated = 0;
        var missingBodies = new List<string>();
        for (int i = 0; i < english.Count; i++)
        {
            if (String.IsNullOrEmpty(english[i].Description)) continue;
            descriptionCount++;
            if (english[i].Description != italian[i].Description) describedCount++;
            string enBody = Body(english[i].Description);
            string itBody = Body(italian[i].Description);
            if (enBody.Length == 0) continue;
            bodyCount++;
            if (enBody != itBody) bodyTranslated++;
            else missingBodies.Add(enBody);
        }
        Console.WriteLine("Italian descriptions: " + describedCount + " of " + descriptionCount + " menu descriptions.");
        Console.WriteLine("Italian explanation bodies: " + bodyTranslated + " of " + bodyCount + ".");
        Require(describedCount == descriptionCount, "every Reader menu description is translated");
        Require(bodyTranslated == bodyCount,
            "every Reader menu explanation body is translated: " + String.Join(" | ", missingBodies.ToArray()));
        Console.WriteLine("Italian Reader menu labels, descriptions, Settings explanations and English round trip passed.");
    }

    private static string Body(string description)
    {
        if (String.IsNullOrEmpty(description) || !description.StartsWith("Menu keys ", StringComparison.Ordinal))
            return description ?? "";
        int dot = description.IndexOf(". ", StringComparison.Ordinal);
        return dot < 0 ? "" : description.Substring(dot + 2);
    }

    private static void CheckAccessLetterCatalog(MethodInfo select)
    {
        select.Invoke(null, new object[] { "it-IT" });
        Type locale = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale", true);
        var uiText = locale.GetMethod("UiText", BindingFlags.Static | BindingFlags.NonPublic);
        var menuText = locale.GetMethod("UiMenuText", BindingFlags.Static | BindingFlags.NonPublic);
        Require((string)uiText.Invoke(null, new object[] { "&Save project..." }) == "Salva progetto...",
            "access-letter caption finds its Italian catalog entry");
        Require((string)menuText.Invoke(null, new object[] { "&Save project..." }) == "&Salva progetto...",
            "an Italian caption retains the original access letter");
        Require((string)menuText.Invoke(null, new object[] { "&Keep reading open" }) == "Mantieni aperta la lettura (&K)",
            "an unavailable access letter keeps its keyboard route");
    }

    private static void CheckSettingsExplanations(MethodInfo select)
    {
        select.Invoke(null, new object[] { "it-IT" });
        Type type = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.ReaderSettingDialog", true);
        var constructor = type.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).Single();
        var notes = typeof(ReaderForm).GetMethod("SettingNotes", BindingFlags.Static | BindingFlags.NonPublic);
        string[] names =
        {
            "Pitch-only reading", "Show staff and voice labels", "Pitch labels", "Concise explanations",
            "Compact string-fret pairs (2-0 = string 2 open)", "Skip empty measures during navigation",
            "Skip Beat attributes", "Playback settings", "Default speed, tempo and guitar options...",
            "Apply playback defaults to this reading", "Follow playback", "Play notes as you move",
            "Four-beat count-in before playback", "Use automatic SoundFont", "Choose SoundFont file...",
            "Use built-in sounds", "SoundFont acoustic guitar", "Original acoustic guitar",
            "Playback parts...", "Voice control settings", "Voice settings",
            "Add alternate lesson reference file...", "Choose AI voice", "Teacher profile and spoken onboarding...",
            "Speak ChatGPT answers on/off", "Restart ChatGPT dictation after replies", "Choose model",
            "Connect ChatGPT", "Refresh models", "Customize keyboard shortcuts...",
            "Set up Braille for JAWS...", "Show welcome guide at startup"
        };
        foreach (string name in names)
        {
            string explanation = (string)notes.Invoke(null, new object[] { name });
            using (var dialog = (Form)constructor.Invoke(new object[] { name, explanation, null, null, 0, false }))
            {
                var panel = dialog.Controls.OfType<TableLayoutPanel>().Single();
                var help = panel.Controls.OfType<TextBox>().Single(t => t.ReadOnly && t.Multiline);
                Require(help.Text != explanation, "Settings explanation is translated: " + name);
                Require(help.AccessibleName.EndsWith(" spiegazione", StringComparison.Ordinal),
                    "Settings explanation name is translated: " + name);
            }
        }
    }

    private static void CheckStatusMessages(MethodInfo select)
    {
        select.Invoke(null, new object[] { "it-IT" });
        using (var reader = ReaderProbeSetup.Create())
        {
            reader.Show();
            Application.DoEvents();
            var status = (TextBox)typeof(ReaderForm)
                .GetField("statusBox", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(reader);
            Require(reader.AccessibleDescription == "SpeakTab - un lettore accessibile di tablature e spartiti",
                "main window description is translated: " + reader.AccessibleDescription);
            var source = (TextBox)typeof(ReaderForm)
                .GetField("sourceBox", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(reader);
            Require(source.AccessibleDescription.StartsWith("Incolla o digita una tablatura"),
                "tab editor description is translated: " + source.AccessibleDescription);
            var fileMenu = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                .First(item => item.Text.Replace("&", "") == "File");
            var repairMenu = fileMenu.DropDownItems.OfType<ToolStripMenuItem>()
                .First(item => item.Text.Replace("&", "").StartsWith("Riparazione di PDF"));
            Require(repairMenu.AccessibleDescription.Contains(
                    "Riparazione significa recupero o correzione assistita"),
                "repair description explains the term: " + repairMenu.AccessibleDescription);
            var explanationType = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.ReaderExplanationBox", true);
            string prompt = (string)explanationType
                .GetProperty("PromptText", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null, null);
            Require(prompt == "Premi Tab dallo spartito per leggere gli attributi del movimento.",
                "explanation prompt is translated: " + prompt);
            var announce = typeof(ReaderForm)
                .GetMethod("AnnounceReaderStatus", BindingFlags.Instance | BindingFlags.NonPublic);
            announce.Invoke(reader, new object[] { "Playback stopped." });
            Require(status.Text == "Riproduzione interrotta.",
                "status announcement is translated: " + status.Text);
            status.Text = "Current explanation copied.";
            Require(status.Text == "Spiegazione corrente copiata.",
                "status text is translated: " + status.Text);
            status.Text = "Playback stopped. Ctrl+P starts from the selected position.";
            Require(status.Text == "Riproduzione interrotta. Ctrl+P parte dalla posizione selezionata.",
                "playback status is translated: " + status.Text);
            reader.Close();
        }
        Application.DoEvents();
    }

    private static void CheckPlaybackDialog(MethodInfo select)
    {
        select.Invoke(null, new object[] { "it-IT" });
        using (var dialog = new PlaybackSettingsForm(100, 90, false))
        {
            dialog.Show();
            Application.DoEvents();
            Require(All(dialog).OfType<Label>().Any(label =>
                    label.Text == "Velocità di riproduzione, percentuale (100 = normale):"),
                "Playback speed label is translated");
            var sound = All(dialog).OfType<ComboBox>().Single(combo =>
                combo.AccessibleName == "Suono dello strumento per questa lettura");
            Require(Convert.ToString(sound.Items[0]) == "Automatico (usa lo strumento dello spartito)",
                "Automatic instrument choice is translated");
            Require(All(dialog).OfType<Button>().Any(button => button.Text.Replace("&", "") == "Applica"),
                "Playback dialog Apply button is translated");
            dialog.Close();
        }
        Application.DoEvents();
    }

    private static void CheckWelcomeDialog(MethodInfo select)
    {
        select.Invoke(null, new object[] { "it-IT" });
        using (var welcome = new WelcomeForm(true))
        {
            welcome.Show();
            Application.DoEvents();
            var topics = All(welcome).OfType<ListBox>().Single();
            Require(Convert.ToString(topics.Items[0]) == "Che cosa può fare SpeakTab",
                "Welcome topic list is translated");
            Require(All(welcome).OfType<Label>().Any(label => label.Text.StartsWith("Benvenuto in SpeakTab")),
                "Welcome heading is translated");
            Require(All(welcome).OfType<CheckBox>().Any(box =>
                    box.Text == "Mostra questa introduzione a ogni avvio di SpeakTab"),
                "Welcome startup checkbox is translated");
            var pageBox = All(welcome).OfType<TextBox>().First(box => box.Multiline && box.ReadOnly);
            Require(pageBox.Text.StartsWith("SpeakTab per Windows"),
                "Welcome page text is translated: " + pageBox.Text.Substring(0, Math.Min(60, pageBox.Text.Length)));
            topics.SelectedIndex = 5;
            Application.DoEvents();
            Require(pageBox.Text.StartsWith("Riproduzione >"),
                "later Welcome page is translated: " + pageBox.Text.Substring(0, Math.Min(60, pageBox.Text.Length)));
            welcome.Close();
        }
        Application.DoEvents();
    }

    private static void CheckComposerStatus(MethodInfo select)
    {
        select.Invoke(null, new object[] { "it-IT" });
        using (var composer = new ScoreComposerForm())
        {
            composer.Show();
            Application.DoEvents();
            var status = (TextBox)typeof(ScoreComposerForm)
                .GetField("status", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(composer);
            status.Text = "Changes applied. Undo remains available.";
            Require(status.Text == "Modifiche applicate. L'annullamento resta disponibile.",
                "Composer status text is translated: " + status.Text);
            status.GetType().GetMethod("Announce").Invoke(status,
                new object[] { "Dictation ended; transcript retained." });
            Require(status.Text == "Dettatura terminata; la trascrizione è conservata.",
                "Composer announcement is translated: " + status.Text);
            composer.Close();
        }
        Application.DoEvents();
    }

    private static void CheckComposerMenu(MethodInfo select)
    {
        select.Invoke(null, new object[] { "it-IT" });
        using (var reader = ReaderProbeSetup.Create())
        {
            reader.Show();
            Application.DoEvents();
            using (var composer = new ScoreComposerForm())
            {
                composer.Show(reader);
                Application.DoEvents();
                Require(composer.MainMenuStrip != null, "Composer menu is installed in Italian");
                var file = composer.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                    .Single(item => item.Text.Replace("&", "") == "File");
                var save = file.DropDownItems.OfType<ToolStripMenuItem>()
                    .Single(item => item.Tag is ToolStripMenuItem &&
                        ((ToolStripMenuItem)item.Tag).ShortcutKeys == (Keys.Control | Keys.S));
                Require(save.Text.Replace("&", "").StartsWith("Salva progetto", StringComparison.Ordinal),
                    "Composer Save command is identified after Reader menu translation: " + save.Text);
                Require(file.DropDownItems.OfType<ToolStripMenuItem>()
                    .Any(item => item.Name == "ComposerSaveAs" && item.Text.Replace("&", "").StartsWith("Salva come", StringComparison.Ordinal)),
                    "Composer Save as command is installed and translated");
                var exit = file.DropDownItems.OfType<ToolStripMenuItem>()
                    .Single(item => item.Tag is ToolStripMenuItem &&
                        ((ToolStripMenuItem)item.Tag).ShortcutKeys == (Keys.Alt | Keys.F4));
                exit.PerformClick();
                Application.DoEvents();
                Require(reader.Visible && !reader.IsDisposed, "Composer Exit keeps the Reader open");
            }
            reader.Close();
        }
        Application.DoEvents();
    }

    private static void CheckPracticeDialog(MethodInfo select)
    {
        select.Invoke(null, new object[] { "it-IT" });
        Func<string, bool, string, CancellationToken, Task<string>> ask =
            delegate { return Task.FromResult(""); };
        using (var form = new PracticeGuideForm("ChatGPT", "", false, ask))
        {
            form.Show();
            Application.DoEvents();
            var status = (TextBox)typeof(PracticeGuideForm)
                .GetField("status", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form);
            status.Text = "Could not attach reference: demo.xml";
            Require(status.Text == "Impossibile allegare il riferimento: demo.xml",
                "Practice status prefix is translated: " + status.Text);
            Require(All(form).OfType<Label>().Any(label =>
                    label.Text.StartsWith("F8 segue la modalità selezionata")),
                "Practice introduction is translated");
            form.Close();
        }
        Application.DoEvents();
    }

    private static IEnumerable<Control> All(Control root)
    {
        yield return root;
        foreach (Control child in root.Controls)
            foreach (Control item in All(child)) yield return item;
    }

    private static void CheckEnglishRoundTrip(List<MenuEntry> baseline, MethodInfo select)
    {
        var restored = Menu("en-US", select);
        Require(restored.Count == baseline.Count, "English menu shape is restored");
        for (int i = 0; i < baseline.Count; i++)
        {
            Require(restored[i].Text == baseline[i].Text, "English menu text is restored: " + baseline[i].Text);
            Require(restored[i].Description == baseline[i].Description,
                "English menu description is restored: " + baseline[i].Text);
        }
    }

    private static List<MenuEntry> Menu(string language, MethodInfo select)
    {
        select.Invoke(null, new object[] { language });
        var result = new List<MenuEntry>();
        using (var reader = ReaderProbeSetup.Create())
        {
            reader.Show();
            Application.DoEvents();
            Walk(reader.MainMenuStrip.Items, result);
            reader.Close();
        }
        Application.DoEvents();
        return result;
    }

    private static void Walk(ToolStripItemCollection items, List<MenuEntry> result)
    {
        foreach (ToolStripItem item in items)
        {
            result.Add(new MenuEntry { Text = item.Text.Replace("&", ""), Description = item.AccessibleDescription ?? "" });
            var menu = item as ToolStripMenuItem;
            if (menu != null && menu.HasDropDownItems) Walk(menu.DropDownItems, result);
        }
    }

    private static void Require(bool condition, string label)
    {
        if (!condition) throw new InvalidOperationException(label);
    }
}
