using System;
using System.Collections;
using System.Reflection;
using System.Text.RegularExpressions;
using AccessibleGuitarTabReader;

class ItalianPracticeProbe
{
    static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
    static Type app = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale", true);
    static Type form = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.PracticeLessonsForm", true);
    static BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Static;
    static void Select(string language) { app.GetMethod("Select", hidden).Invoke(null, new object[] { language }); }
    static string Local(string method, params object[] args) { return (string)form.GetMethod(method, hidden).Invoke(null, args); }
    static string Catalog(string key, string english) { return (string)app.GetMethod("PracticeText", hidden).Invoke(null, new object[] { key, english }); }
    [STAThread]
    static int Main()
    {
        try
        {
            var names = (string[])form.GetField("Names", hidden).GetValue(null);
            var lessons = (IList)form.GetField("Lessons", hidden).GetValue(null);
            Check(names.Length == 20 && lessons.Count == 20, "Twenty checked lessons");
            Select("it-IT");
            int steps = 0;
            for (int i = 0; i < names.Length; ++i)
            {
                string name = Local("LocalName", i);
                Check(name.Length > 0 && name != names[i], "Italian lesson name " + i);
                var list = (IList)lessons[i];
                for (int j = 0; j < list.Count; ++j)
                {
                    object item = list[j];
                    Type type = item.GetType();
                    string originalText = (string)type.GetField("Text", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(item);
                    string originalResult = (string)type.GetField("Result", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(item);
                    string italianText = Local("LocalText", i, j);
                    string italianResult = Local("LocalResult", i, j);
                    Check(italianText.Length > 0 && italianResult.Length > 0 &&
                          italianText != originalText && italianResult != originalResult,
                        "Italian action and result " + i + "." + j);
                    foreach (Match match in Regex.Matches(i == 4 || i >= 9 ? originalText : "", @"(?:measure 1 beat 1|m1 b1)[^\r\n.]*"))
                        Check(italianText.Contains(match.Value), "Typed English music example preserved " + i + "." + j);
                    Check(!italianText.Contains("banconota") && !italianText.Contains("movimento completo"),
                        "Music terms are reviewed " + i + "." + j);
                    steps++;
                }
            }
            string[] dynamicKeys = {
                "error.navigation","error.score","feedback.current","feedback.fractionalRest",
                "feedback.changedChord","feedback.location","feedback.currentTempo",
                "feedback.styledExplanation","feedback.secondChordMeasure","feedback.firstChord",
                "complete","expected","whole.title","whole.intro","expected.heading",
                "error.open","check.complete","check.needs","check.return","error.check",
                "delete.question.prefix","delete.question.suffix","delete.title","delete.done",
                "composer.pending","composer.empty","composer.applied","composer.more",
                "error.delete"
            };
            foreach (string suffix in dynamicKeys)
                Check(Catalog("practice." + suffix, "SENTINEL") != "SENTINEL", "Italian runtime feedback " + suffix);
            Select("en-US");
            for (int i = 0; i < names.Length; ++i)
            {
                Check(Local("LocalName", i) == names[i], "English name restored " + i);
                var list = (IList)lessons[i];
                for (int j = 0; j < list.Count; ++j)
                {
                    object item = list[j]; Type type = item.GetType();
                    Check(Local("LocalText", i, j) == (string)type.GetField("Text", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(item),
                        "English step restored " + i + "." + j);
                    Check(Local("LocalResult", i, j) == (string)type.GetField("Result", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(item),
                        "English expected result restored " + i + "." + j);
                }
            }
            Console.WriteLine("Italian checked practice: " + names.Length + " lessons, " + steps +
                " steps, runtime feedback and English round trip passed.");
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
