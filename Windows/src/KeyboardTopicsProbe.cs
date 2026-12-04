using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class KeyboardTopicsProbe
{
    static void Check(bool result, string message) { if (!result) throw new Exception(message); }

    [STAThread]
    static int Main()
    {
        try
        {
            string reference = File.ReadAllText("Keyboard Shortcuts.txt");
            var sections = KeyboardReferenceDocument.Topics(reference);
            Check(sections.Count == 12 && sections[0].Heading == "Open and import music" &&
                sections[11].Heading == "Menu routes", "All printed keyboard topics are navigable");
            Check(sections.All(section => section.Text.Split('\n').All(raw =>
                String.IsNullOrWhiteSpace(raw) || raw.TrimStart().StartsWith("### ") ||
                raw.IndexOf(": ", StringComparison.Ordinal) > 0)),
                "Every keyboard command has its own key and action line");
            using (var form = new KeyboardReferenceForm(reference))
            {
                form.Show(); Application.DoEvents();
                var layout = form.Controls.OfType<TableLayoutPanel>().Single();
                var topics = layout.Controls.OfType<ListBox>().Single();
                var body = layout.Controls.OfType<TextBox>().Single(c => c.AccessibleName == "Keyboard topic text");
                Check(!layout.Controls.OfType<Label>().Any() &&
                    !layout.Controls.OfType<TextBox>().Any(c => c.AccessibleName == "Keyboard topic status"),
                    "Keyboard reference opens directly on topics without beginner key instructions");
                Check(topics.Focused && topics.AccessibleName == "Keyboard topics" && topics.Items.Count == 12,
                    "Keyboard topics open with accessible list focus");
                for (int i = 0; i < sections.Count; i++)
                {
                    topics.SelectedIndex = i; Application.DoEvents();
                    Check(body.Text.StartsWith(sections[i].Heading + "\r\n") && body.Text.Contains(": "),
                        "Selecting topic " + sections[i].Heading + " displays its commands");
                }
                topics.SelectedIndex = 1; Application.DoEvents();
                Check(body.Text.StartsWith("Save and export") && body.Text.Contains("Ctrl+S") &&
                    !body.Text.Contains("Alt+F: Open the File menu"), "Selecting a topic displays its own commands");
                typeof(Control).GetMethod("OnKeyDown", BindingFlags.NonPublic | BindingFlags.Instance)
                    .Invoke(topics, new object[] { new KeyEventArgs(Keys.Enter) });
                Application.DoEvents();
                Check(body.Focused, "Enter moves from the topic to its text");
                topics.Focus();
                topics.SelectedIndex = 11; Application.DoEvents();
                Check(body.Text.StartsWith("Menu routes") && body.Text.Contains("Alt+F, then O: Open file"),
                    "The complete menu routes can be selected");
                form.GetType().GetMethod("ProcessCmdKey", BindingFlags.NonPublic | BindingFlags.Instance)
                    .Invoke(form, new object[] { new Message(), Keys.Escape });
                Application.DoEvents();
                Check(!form.Visible, "Escape closes keyboard topics");
            }
            using (var missing = new KeyboardReferenceForm("Keyboard help is missing."))
            {
                missing.Show(); Application.DoEvents();
                var layout = missing.Controls.OfType<TableLayoutPanel>().Single();
                var topics = layout.Controls.OfType<ListBox>().Single();
                var body = layout.Controls.OfType<TextBox>().Single(c => c.AccessibleName == "Keyboard topic text");
                Check(topics.Items.Count == 1 && body.Text.Contains("Keyboard help is missing."),
                    "Missing-file guidance remains readable");
                missing.Close();
            }
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.Show(); Application.DoEvents();
                var help = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                    .Single(item => item.Text.Replace("&", "") == "Help");
                var keyboard = help.DropDownItems.OfType<ToolStripMenuItem>()
                    .Single(item => item.Text.Replace("&", "") == "Keyboard");
                keyboard.DropDownItems.OfType<ToolStripMenuItem>()
                    .Single(item => item.Text.Replace("&", "") == "Complete keyboard reference")
                    .PerformClick();
                Application.DoEvents();
                var opened = Application.OpenForms.OfType<KeyboardReferenceForm>().Single();
                int menuTopicCount = opened.Controls.OfType<TableLayoutPanel>().Single()
                    .Controls.OfType<ListBox>().Single().Items.Count;
                Check(opened.Visible && menuTopicCount == 12,
                    "Help menu opens the navigable keyboard reference (visible " + opened.Visible +
                    ", topics " + menuTopicCount + ")");
                opened.Close();
            }
            Console.WriteLine("Keyboard topics: selection, Enter reading, command index, Escape, missing-file guidance and Help menu route passed.");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
