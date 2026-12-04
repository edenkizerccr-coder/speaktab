using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class KeyboardTopicMouseClickProbe
{
    static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    [STAThread]
    static int Main()
    {
        try
        {
            using (var form = new KeyboardReferenceForm(File.ReadAllText("Keyboard Shortcuts.txt")))
            {
                form.Show();
                Application.DoEvents();
                var layout = form.Controls.OfType<TableLayoutPanel>().Single();
                var topics = layout.Controls.OfType<ListBox>().Single();
                var body = layout.Controls.OfType<TextBox>().Single(c => c.AccessibleName == "Keyboard topic text");

                topics.Focus();
                topics.SelectedIndex = 1;
                Application.DoEvents();
                Check(topics.Focused && body.Text.StartsWith("Save and export"),
                    "Keyboard selection previews a topic while focus stays in the list");

                var item = topics.GetItemRectangle(1);
                var click = new MouseEventArgs(MouseButtons.Left, 1, item.Left + 4, item.Top + item.Height / 2, 0);
                typeof(Control).GetMethod("OnMouseClick", BindingFlags.NonPublic | BindingFlags.Instance)
                    .Invoke(topics, new object[] { click });
                Application.DoEvents();
                Check(body.Focused && body.Text.StartsWith("Save and export") && body.SelectionStart == 0,
                    "One mouse click opens the selected keyboard topic at its first command");

                topics.Focus();
                topics.SelectedIndex = 2;
                Application.DoEvents();
                Check(topics.Focused && body.Text.StartsWith("Read and navigate a score"),
                    "Arrow-style topic selection can continue without moving focus");
                typeof(Control).GetMethod("OnKeyDown", BindingFlags.NonPublic | BindingFlags.Instance)
                    .Invoke(topics, new object[] { new KeyEventArgs(Keys.Enter) });
                Application.DoEvents();
                Check(body.Focused, "Enter still opens the selected topic text");
                form.Close();
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
