using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class ItalianBrailleUiProbe
{
    static void Check(bool okay, string label)
    {
        if (!okay) throw new Exception(label);
        Console.WriteLine("PASS: " + label);
    }

    static object Invoke(MethodInfo method, object target, params object[] arguments)
    {
        try { return method.Invoke(target, arguments); }
        catch (TargetInvocationException error) { throw error.InnerException; }
    }

    static T Find<T>(Control root, string accessibleName) where T : Control
    {
        if (root is T && root.AccessibleName == accessibleName) return (T)root;
        foreach (Control child in root.Controls)
        {
            T found = Find<T>(child, accessibleName);
            if (found != null) return found;
        }
        return null;
    }

    [STAThread]
    static int Main()
    {
        string fixture = Path.Combine(Path.GetTempPath(), "SpeakTabItalianBraille-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(fixture, "Italiano"));
        try
        {
            var assembly = typeof(ScoreComposer).Assembly;
            var locale = assembly.GetType("AccessibleGuitarTabReader.AppLocale", true);
            var select = locale.GetMethod("Select", BindingFlags.Static | BindingFlags.NonPublic);
            var brailleForm = assembly.GetType("AccessibleGuitarTabReader.BrailleMusicForm", true);
            var read = brailleForm.GetMethod("ReadReadingLessons", BindingFlags.Static | BindingFlags.NonPublic);
            var readingForm = assembly.GetType("AccessibleGuitarTabReader.BrailleReadingCourseForm", true);
            string italianPath = Path.Combine(fixture, "Italiano", "SpeakTab Braille Music Lessons.txt");
            File.WriteAllText(Path.Combine(fixture, "SpeakTab Braille Music Lessons.txt"), "English fixture");
            File.WriteAllText(italianPath, "Lezioni italiane di prova");
            select.Invoke(null, new object[] { "it-IT" });
            try
            {
                Check((string)Invoke(read, null, fixture) == "Lezioni italiane di prova",
                    "Italian mode chooses the Italiano Braille course path");
                File.Delete(italianPath);
                bool missingItalian = false;
                try { Invoke(read, null, fixture); }
                catch (FileNotFoundException error) { missingItalian = error.Message.Contains("italiane"); }
                Check(missingItalian, "Missing Italian course never falls back to the English course");

                using (var course = (Form)Activator.CreateInstance(brailleForm,
                    BindingFlags.Instance | BindingFlags.NonPublic, null,
                    new object[] { null, null, "", false, null, true }, null))
                {
                    course.Show(); Application.DoEvents();
                    var lessons = Find<ComboBox>(course, "Lezione di musica Braille");
                    Check(course.Text.StartsWith("Corso di musica Braille") && lessons != null &&
                        lessons.Items.Count == 23 && lessons.Items[0].ToString().StartsWith("1. ") &&
                        !lessons.Items[0].ToString().Contains("Read C4 notes"),
                        "Italian checked course title and all 23 lesson choices are localized");
                    var directions = Find<TextBox>(course, "Istruzioni per la lezione e la pratica");
                    Check(directions != null && directions.Text.StartsWith("Lezione di pratica 1 di 23") &&
                        directions.Text.Contains("Prova tu.") && !directions.Text.Contains("Practice lesson"),
                        "Italian checked course instructions use Italian prose and source Braille notation");
                    course.Close();
                }

                string developerCourse = (string)Invoke(read, null, AppDomain.CurrentDomain.BaseDirectory);
                Check(developerCourse.StartsWith("Corso di lettura") && developerCourse.Contains("01 "),
                    "Developer layout loads the complete Italian 22-lesson reading course");
                using (var course = (Form)Activator.CreateInstance(readingForm,
                    BindingFlags.Instance | BindingFlags.NonPublic, null,
                    new object[] { developerCourse }, null))
                {
                    course.Show(); Application.DoEvents();
                    var current = Find<TextBox>(course, "Lezione corrente di musica Braille");
                    Check(current != null && current.Text.StartsWith("Lezione 1 di 22") &&
                        !current.Text.Contains("Lesson 1 of 22"),
                        "Italian Braille reading window displays its numbered lessons in Italian");
                    course.Close();
                }
            }
            finally { select.Invoke(null, new object[] { "en-US" }); }
            Check(((string)Invoke(read, null, fixture)).StartsWith("SpeakTab Braille Music Reading Course"),
                "Returning to English restores the embedded English Braille course");
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine(error.GetBaseException());
            return 1;
        }
        finally
        {
            try { Directory.Delete(fixture, true); } catch (IOException) { }
        }
    }
}
