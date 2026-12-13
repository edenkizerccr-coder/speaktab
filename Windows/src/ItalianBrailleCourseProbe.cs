using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using AccessibleGuitarTabReader;

internal static class ItalianBrailleCourseProbe
{
    private const BindingFlags Flags = BindingFlags.Static | BindingFlags.Instance |
        BindingFlags.NonPublic | BindingFlags.Public;

    private static void Require(bool condition, string label)
    {
        if (!condition) throw new InvalidOperationException(label);
    }

    private static object Field(object item, string name)
    {
        return item.GetType().GetField(name, Flags).GetValue(item);
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            var assembly = typeof(ReaderForm).Assembly;
            var locale = assembly.GetType("AccessibleGuitarTabReader.AppLocale", true);
            var select = locale.GetMethod("Select", Flags);
            var courseText = locale.GetMethod("BrailleCourseText", Flags);
            var course = assembly.GetType("AccessibleGuitarTabReader.BrailleCourse", true);
            var entry = assembly.GetType("AccessibleGuitarTabReader.BrailleMusicEntry", true);
            var lessons = ((IEnumerable)course.GetField("Lessons", Flags).GetValue(null)).Cast<object>().ToArray();
            var titles = (string[])entry.GetField("Titles", Flags).GetValue(null);
            var tasks = (string[])entry.GetField("Lessons", Flags).GetValue(null);
            var directions = (string)entry.GetField("Directions", Flags).GetRawConstantValue();
            var inputs = titles.Concat(tasks).Concat(new[] { directions }).ToList();
            Require(lessons.Length == 23 && titles.Length == 23 && tasks.Length == 23,
                "expected 23 checked Braille exercises");
            foreach (var lesson in lessons)
            {
                inputs.Add((string)Field(lesson, "Explanation"));
                inputs.Add((string)Field(lesson, "Example"));
                foreach (var sign in ((IEnumerable)Field(lesson, "Signs")).Cast<object>())
                {
                    inputs.Add((string)Field(sign, "Name"));
                    inputs.Add((string)Field(sign, "Meaning"));
                }
            }
            var unique = inputs.Distinct().ToArray();
            Require(unique.Length == 221, "expected complete Braille teaching text inventory");
            select.Invoke(null, new object[] { "it-IT" });
            try
            {
                int translated = 0;
                foreach (string source in unique)
                {
                    string result = (string)courseText.Invoke(null, new object[] { source });
                    Require(!String.IsNullOrWhiteSpace(result), "blank Italian Braille text: " + source);
                    if (result != source) translated++;
                }
                Require(translated >= 210, "too many English Braille content fields");
                string first = (string)courseText.Invoke(null, new object[] { titles[0] });
                Require(first == "Melodia pianistica di due battute", "Italian first exercise title");
                string last = (string)courseText.Invoke(null, new object[] { tasks[22] });
                Require(last.Contains("ottava 3"), "Italian final exercise guidance");
                var localizeError = entry.GetMethod("LocalizeError", Flags);
                Require(((string)localizeError.Invoke(null, new object[] { "This pitch already has a tie." }))
                    .Contains("legatura di valore"), "Italian detailed Braille error");
            }
            finally { select.Invoke(null, new object[] { "en-US" }); }
            foreach (string source in unique)
                Require((string)courseText.Invoke(null, new object[] { source }) == source,
                    "English Braille content round trip");
            Console.WriteLine("All 221 Braille teaching strings and 23 exercises passed.");
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine(error.GetBaseException());
            return 1;
        }
    }
}
