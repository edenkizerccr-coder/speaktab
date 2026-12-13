using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class ItalianTutorialProbe
{
    static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    static void Select(string language)
    {
        var type = typeof(TutorialsForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale", true);
        type.GetMethod("Select", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { language });
    }
    static TutorialLesson Localized(int index)
    {
        var method = typeof(TutorialsForm).GetMethod("LocalizedLesson", BindingFlags.Static | BindingFlags.NonPublic);
        return (TutorialLesson)method.Invoke(null, new object[] { index });
    }
    static T Find<T>(Control root) where T : Control
    {
        if (root is T) return (T)root;
        foreach (Control child in root.Controls)
        {
            T found = Find<T>(child);
            if (found != null) return found;
        }
        return null;
    }
    [STAThread]
    static int Main()
    {
        try
        {
            Check(TutorialContent76.All.Length == 41, "Expected 41 guided lessons");
            Select("it-IT");
            for (int index = 0; index < TutorialContent76.All.Length; index++)
            {
                var source = TutorialContent76.All[index];
                var translated = Localized(index);
                Check(translated.Title != source.Title && translated.Steps.Length == source.Steps.Length,
                    "Italian lesson title and step coverage: " + index);
                foreach (string step in translated.Steps)
                    Check(step.Contains("Cosa fare") && step.Contains("Cosa aspettarsi") &&
                          step.Contains("Se qualcosa non va") && !step.Contains("What to do"),
                        "Italian action, result and recovery headings: " + index);
            }
            Check(!Localized(11).FullText.Contains("Read printed sheet locally") &&
                  Localized(11).FullText.Contains("non è disponibile"),
                "Italian PDF lesson does not offer paused printed-staff recognition");
            using (var form = new TutorialsForm())
            {
                form.Show(); Application.DoEvents();
                var topics = Find<ListBox>(form);
                var steps = form.Controls.OfType<Control>().SelectMany(c => c.Controls.Cast<Control>())
                    .OfType<TextBox>().FirstOrDefault(box => box.Multiline && box.ReadOnly);
                Check(topics != null && topics.Items.Count == 41 &&
                      (string)topics.Items[0] == Localized(0).Title,
                    "Italian topic list uses Italian lesson titles");
                Check(steps != null && steps.Text.Contains("Cosa fare") && !steps.Text.Contains("What to do"),
                    "Italian dialog shows Italian tutorial content");
            }
            Select("en-US");
            for (int index = 0; index < TutorialContent76.All.Length; index++)
                Check(Localized(index).FullText == TutorialContent76.All[index].FullText,
                    "English lesson is unchanged: " + index);
            using (var form = new TutorialsForm())
            {
                form.Show(); Application.DoEvents();
                var topics = Find<ListBox>(form);
                Check(topics != null && (string)topics.Items[0] == TutorialContent76.All[0].Title,
                    "English topic list remains English");
            }
            Console.WriteLine("Italian guided tutorial language isolation and 41-lesson coverage passed.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
        finally { Select("en-US"); }
    }
}
