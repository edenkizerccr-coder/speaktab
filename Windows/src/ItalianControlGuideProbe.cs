using System;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using AccessibleGuitarTabReader;

internal static class ItalianControlGuideProbe
{
    private static void Require(bool condition, string label)
    {
        if (!condition) throw new InvalidOperationException(label);
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            var entries = ControlGuide.Entries.ToArray();
            Require(entries.Length == 192, "expected F1 help inventory");
            var english = entries.Select(entry => entry.Text()).ToArray();
            var locale = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale", true);
            var select = locale.GetMethod("Select", BindingFlags.Static | BindingFlags.NonPublic);
            select.Invoke(null, new object[] { "it-IT" });
            try
            {
                for (int i = 0; i < entries.Length; i++)
                {
                    string italian = entries[i].Text();
                    Require(italian.Contains("Come usarlo\r\n") &&
                        italian.Contains("Che cosa succede dopo\r\n") &&
                        italian.Contains("Se cambi idea\r\n"),
                        "Italian F1 sections: " + entries[i].LocaleKey);
                    Require(!italian.Contains("How to use it\r\n") &&
                        !italian.Contains("What happens next\r\n") &&
                        !italian.Contains("If you change your mind\r\n"),
                        "English F1 section leaked: " + entries[i].LocaleKey);
                    foreach (Match shortcut in Regex.Matches(english[i],
                        @"\b(?:Ctrl|Alt|Shift|Control)(?:\+(?:Page\s+(?:Up|Down)|[A-Za-z0-9]+)){1,5}\b"))
                        Require(italian.Contains(shortcut.Value),
                            "F1 shortcut changed: " + shortcut.Value + " in " + entries[i].LocaleKey);
                }
                var speed = ControlGuide.Find("Playback", "Playback speed percent");
                Require(speed != null && speed.Text().StartsWith("Percentuale della velocità di riproduzione"),
                    "specific playback F1 title is Italian");
            }
            finally { select.Invoke(null, new object[] { "en-US" }); }
            for (int i = 0; i < entries.Length; i++)
                Require(entries[i].Text() == english[i], "English F1 text round trip: " + entries[i].LocaleKey);
            Console.WriteLine("All 192 Italian F1 entries and English round trip passed.");
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine(error.GetBaseException());
            return 1;
        }
    }
}
