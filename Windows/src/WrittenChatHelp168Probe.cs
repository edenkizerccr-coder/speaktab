using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class WrittenChatHelp168Probe
{
    private static readonly BindingFlags InstancePrivate = BindingFlags.Instance | BindingFlags.NonPublic;
    private static object Get(object target, string name) { return target.GetType().GetField(name, InstancePrivate).GetValue(target); }
    private static object Call(object target, string name, params object[] args)
    {
        return target.GetType().GetMethod(name, InstancePrivate).Invoke(target, args);
    }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    [STAThread]
    private static int Main()
    {
        var overrideField = typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",
            BindingFlags.Static | BindingFlags.NonPublic);
        object previous = overrideField.GetValue(null);
        overrideField.SetValue(null, Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json"));
        try
        {
            using (var reader = ReaderProbeSetup.Create())
            {
                var chat = (MainChatPanel)Get(reader, "mainChat");
                chat.GetType().GetField("loading", InstancePrivate).SetValue(chat, true);
                var chart = new BeatChart { Title = "App help context", SourceText = "One written C major chord" };
                chart.Beats.Add(new BeatStep { Bar = 1, Beat = 1, Detail = "C major" });
                Call(reader, "DisplayBeatChart", chart, "app-help.musicxml", false);
                reader.ShowInTaskbar = false;
                reader.Opacity = 0;
                reader.Show();
                Application.DoEvents();
                var score = (Control)Get(reader, "eventList");
                score.Focus();
                Check(score.Focused, "Score control is focused before F5");
                var handle = (Task<bool>)Call(reader, "HandleChatShortcut", Keys.F5);
                Check(handle.GetAwaiter().GetResult() && !chat.LiveTeacherActive,
                    "F5 opens written questions without starting the AI teacher");

                string operation = (string)Call(reader, "BuildMainChatPrompt",
                    "How do I save a reading in SpeakTab?", false);
                Check(operation.Contains("CURRENT COMMAND KEYS:") &&
                    operation.Contains("File > Save reading") && operation.Contains("Ctrl+S"),
                    "App question receives the current Save reading route and key");
                Check(operation.Contains("PRIOR FOCUSED CONTROL HELP:") &&
                    operation.Contains("Left/Right moves through musical time"),
                    "App question receives help for the reader control focused before F5");
                Check(operation.Contains("APP REFERENCE EXCERPT") &&
                    !operation.Contains("SUPPORTED LIVE READER ACTIONS") &&
                    !operation.Contains("reader_action") &&
                    !operation.Contains("Executable command path"),
                    "Written help includes local reference excerpts without live teacher tool directions");

                string move = (string)Call(reader, "BuildMainChatPrompt",
                    "How do I go to the next measure?", false);
                Check(move.Contains("CURRENT COMMAND KEYS:") &&
                    move.Contains("Next measure") && move.Contains("Ctrl+PageDown"),
                    "Natural next-measure question retrieves its current keyboard command");
                string location = (string)Call(reader, "BuildMainChatPrompt", "Where am I?", false);
                Check(location.Contains("CURRENT COMMAND KEYS:") &&
                    location.Contains("Where am I") && location.Contains("F11"),
                    "Natural location question retrieves the quick Where am I command");

                string music = (string)Call(reader, "BuildMainChatPrompt",
                    "Explain the C major chord in measure 1", false);
                Check(!music.Contains("CURRENT COMMAND KEYS:") &&
                    !music.Contains("APP REFERENCE EXCERPT") &&
                    !music.Contains("PRIOR FOCUSED CONTROL HELP:"),
                    "Ordinary music question is not flooded with app-operation help");
                Check(!music.Contains("PracticeTeacherInstructions") &&
                    !music.Contains("WorkspaceContext") &&
                    !music.Contains("SUPPORTED LIVE READER ACTIONS") &&
                    !music.Contains("reader_action"),
                    "Ordinary written music context excludes live teacher commands");
                string panelSource = File.ReadAllText(Path.Combine("src", "MainChatPanel.cs"));
                int askStart = panelSource.IndexOf("private async Task<string> AskAsync(", StringComparison.Ordinal);
                int askEnd = panelSource.IndexOf("public bool RegularSpeechMuted", askStart, StringComparison.Ordinal);
                Check(askStart >= 0 && askEnd > askStart,
                    "Written question prompt construction is available for isolation check");
                string askBody = panelSource.Substring(askStart, askEnd - askStart);
                Check(askBody.Contains("SpeakTabAppGuide.WrittenMusicTeachingInstructions") &&
                    !askBody.Contains("SpeakTabAppGuide.MusicTeachingInstructions") &&
                    !askBody.Contains("PracticeTeacherInstructions") &&
                    !askBody.Contains("WorkspaceContext") &&
                    !askBody.Contains("reader_action"),
                    "Written question request uses written guidance without live teacher tool payload");
                reader.Close();
            }
            Console.WriteLine("No account connection, microphone, browser, or network request used.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetBaseException());
            return 1;
        }
        finally { overrideField.SetValue(null, previous); }
    }
}
