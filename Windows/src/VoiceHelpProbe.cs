using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class VoiceHelpProbe
{
    static void Check(bool value, string message) { if (!value) throw new Exception(message); Console.WriteLine("PASS: " + message); }
    static void Examples(string text, string location)
    {
        foreach (string phrase in new[] { "go to measure twelve", "loop measures four through eight", "slower", "faster", "normal speed" })
            Check(text.IndexOf(phrase, StringComparison.OrdinalIgnoreCase) >= 0, location + " includes " + phrase);
    }
    [STAThread] static int Main()
    {
        try
        {
            string help = VoiceNavigationForm.ExactPhraseHelp;
            Examples(help, "Exact phrases");
            int previous = -1;
            foreach (string menu in new[] { "File voice commands", "Navigate voice commands", "Playback voice commands", "Practice voice commands", "ChatGPT voice commands", "Speech and live teacher commands", "Help voice commands" })
            {
                int found = help.IndexOf("## " + menu, StringComparison.Ordinal);
                Check(found > previous, "Full phrase list follows menu order: " + menu); previous = found;
            }
            Check(help.IndexOf("go to measure twelve", StringComparison.Ordinal) < 400 && help.IndexOf("normal speed", StringComparison.Ordinal) < 1500,
                "Common measure, loop and speed examples appear before the long reference");
            var lines = help.Split(new[] { "\r\n" }, StringSplitOptions.None);
            foreach (string phrase in VoiceNavigationForm.Commands) Check(lines.Contains(phrase), "Reference retains fixed phrase: " + phrase);
            foreach (string phrase in VoiceNavigationForm.AlternativePhrases.Keys) Check(help.Contains("Also accepted:\r\n" + phrase + "\r\n"), "Reference retains alternative: " + phrase);
            foreach (string pattern in new[] { "go to measure NUMBER", "go to bar NUMBER", "measure NUMBER", "bar NUMBER", "loop measures FIRST through LAST", "loop measures FIRST to LAST", "loop measure FIRST through LAST", "loop measure FIRST to LAST", "go to staff NUMBER", "staff NUMBER", "next note on staff NUMBER", "previous note on staff NUMBER", "read staff NUMBER" })
                Check(help.Contains(pattern), "Reference retains numbered pattern: " + pattern);
            Check(help.Contains("ten percentage points") && help.Contains("set exact BPM") && help.Contains("100 percent") && help.Contains("wake word"),
                "Playback, exact-value limits and optional wake prefix are explained");
            using (var form = new VoiceNavigationForm(command => command))
            {
                var status = (TextBox)typeof(VoiceNavigationForm).GetField("status", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form);
                Examples(status.Text, "Initial hands-free window");
                string focusedHelp = ContextHelp.TextFor(form);
                foreach (string phrase in new[] { "go to measure twelve", "read all notes here", "next note in chord", "previous note in chord", "Ctrl+Shift+X" })
                    Check(focusedHelp.IndexOf(phrase, StringComparison.OrdinalIgnoreCase) >= 0,
                        "Focused voice help includes " + phrase);
                form.Show(); form.ShowExactPhrases(); Application.DoEvents();
                Check(status.Focused && status.ReadOnly && status.SelectionStart == 0 && status.SelectionLength == 0,
                    "Exact phrases focuses accessible read-only text at its beginning");
            }
            string guide = File.ReadAllText("SpeakTab User Guide.txt");
            var sections = UserGuideDocument.Sections(guide);
            Check(sections.Any(section => section.Heading == "Using voice commands and asking questions" && section.Text.Contains("Control a reading by voice") && section.Text.Contains("read all notes here") && section.Text.Length > 200),
                "Native guide exposes the voice task and its reading procedure");
            Check(sections.Any(section => section.Heading == "Appendix B. Windows keyboard shortcuts" && section.Text.Contains("Voice control commands in the Reader")),
                "Native guide keeps the complete voice command reference in Appendix B");
            Console.WriteLine("Phrase/help discoverability verified against the actual accepted fixed phrases, alternatives and numbered patterns.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
