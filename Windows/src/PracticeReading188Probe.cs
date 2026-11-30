using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class PracticeReading188Probe
{
    private static System.Collections.Generic.IEnumerable<Control> All(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (Control nested in All(child)) yield return nested;
        }
    }

    private static void Check(bool passed, string name)
    {
        if (!passed) throw new Exception(name);
        Console.WriteLine("PASS: " + name);
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            var whole = typeof(PracticeLessonsForm).GetMethod("WholeLessonText",
                BindingFlags.Static | BindingFlags.NonPublic);
            var names = typeof(PracticeLessonsForm).GetField("Names",
                BindingFlags.Static | BindingFlags.NonPublic).GetValue(null) as string[];
            Check(names != null && names.Length == 20, "All 20 practice lessons remain available");
            for (int index = 0; index < names.Length; index++)
            {
                var text = (string)whole.Invoke(null, new object[] { index });
                Check(text.StartsWith(names[index]) && text.Contains("Step 1 of ") &&
                    text.Contains("Expected result"), "Practice lesson " + (index + 1) + " is readable in full");
            }

            using (var reader = ReaderProbeSetup.Create())
            using (var practice = new PracticeLessonsForm(reader))
            {
                reader.Opacity = 0;
                reader.ShowInTaskbar = false;
                reader.Show();
                practice.Show(reader);
                Application.DoEvents();
                using (var image = new Bitmap(practice.Width, practice.Height))
                {
                    practice.DrawToBitmap(image, new Rectangle(0, 0, image.Width, image.Height));
                    image.Save(System.IO.Path.Combine("CheckOutput188PracticeRead", "Practice.png"), ImageFormat.Png);
                }
                var read = All(practice).OfType<Button>()
                    .Single(button => button.AccessibleName.StartsWith("Read whole practice lesson"));
                var current = All(practice).OfType<TextBox>()
                    .Single(box => box.AccessibleName == "Current lesson step");
                var lessonList = All(practice).OfType<ComboBox>()
                    .Single(box => box.AccessibleName == "Practice lesson");
                Check((string)lessonList.Items[4] == "Find written dynamics" &&
                    (string)lessonList.Items[8] == PracticeLessonsForm.Composition,
                    "Reader practice precedes Composer practice");
                for (int index = 4; index <= 7; index++)
                {
                    lessonList.SelectedIndex = index;
                    Check(current.Text.Contains("Alt+O") && current.Text.Contains("separate"),
                        "Reader practice lesson " + (index + 1) + " opens its own score first");
                }
                lessonList.SelectedIndex = 0;
                var progress = (int[])typeof(PracticeLessonsForm).GetField("steps",
                    BindingFlags.Instance | BindingFlags.NonPublic).GetValue(practice);
                var before = progress.ToArray();
                var currentText = current.Text;
                string openedText = null;
                using (var timer = new Timer { Interval = 20 })
                {
                    timer.Tick += delegate
                    {
                        var viewer = Application.OpenForms.OfType<HelpForm>().FirstOrDefault();
                        if (viewer == null) return;
                        openedText = All(viewer).OfType<TextBox>().Single().Text;
                        timer.Stop();
                        viewer.Close();
                    };
                    timer.Start();
                    read.PerformClick();
                }
                Check(openedText != null && openedText.Contains("Step 9 of 9"),
                    "Read whole practice lesson opens all steps without checks");
                Check(before.SequenceEqual(progress) && current.Text == currentText,
                    "Reading leaves checked progress and current step alone");
                practice.Close();
                reader.Close();
            }

            using (var tutorials = new TutorialsForm(null, 0, delegate { }))
            {
                tutorials.Show();
                Application.DoEvents();
                using (var image = new Bitmap(tutorials.Width, tutorials.Height))
                {
                    tutorials.DrawToBitmap(image, new Rectangle(0, 0, image.Width, image.Height));
                    image.Save(System.IO.Path.Combine("CheckOutput188PracticeRead", "Tutorials.png"), ImageFormat.Png);
                }
                Check(All(tutorials).OfType<Button>().Any(b => b.AccessibleName.StartsWith("Checked practice exercises")) &&
                    All(tutorials).OfType<CheckBox>().Any(b => b.AccessibleName.StartsWith("Show whole lesson")) &&
                    All(tutorials).OfType<TextBox>().Any(b => b.AccessibleName == "Tutorial steps"),
                    "Guided tutorials keep reading and optional practice separate");
                tutorials.Close();
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
    }
}
