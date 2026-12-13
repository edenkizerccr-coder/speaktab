using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class TutorialProbe
{
    static void Check(bool ok, string message) { if (!ok) throw new Exception(message); Console.WriteLine("PASS: " + message); }
    static System.Collections.Generic.IEnumerable<Control> All(Control root)
    {
        foreach (Control child in root.Controls) { yield return child; foreach (Control item in All(child)) yield return item; }
    }
    static object Field(object target, string name) { return target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target); }
    static bool Escape(Form form, Control focus)
    {
        Message message = Message.Create(focus.Handle, 0x100, new IntPtr((int)Keys.Escape), IntPtr.Zero);
        object[] args = { message, Keys.Escape };
        return (bool)form.GetType().GetMethod("ProcessCmdKey", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(form, args);
    }

    [STAThread] static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            Check(TutorialsForm.Topics.Length == 41 && TutorialsForm.Lessons.Length == 41,
                "Forty-one offline lessons cover composing and the complete reader learning path");
            Check(TutorialsForm.Topics[40] == "Read a ten-hole harmonica tab" &&
                TutorialsForm.Lessons[40].Contains("Ctrl+N") &&
                TutorialsForm.Lessons[40].Contains("Ctrl+Enter"),
                "Harmonica reading topic names its import shortcuts");
            Check(TutorialsForm.Lessons[9].Contains("Markdown")&&TutorialsForm.Lessons[10].Contains("provisional reading")&&TutorialsForm.Lessons[11].Contains("ChatGPT saved connection, Claude API key or Gemini API key in Repair assistant")&&TutorialsForm.Lessons[11].Contains("Correct previous ChatGPT result")&&TutorialsForm.Lessons[12].Contains("Ctrl+Shift+C")&&TutorialsForm.Lessons[12].Contains("Ctrl+Alt+J")&&!TutorialsForm.Lessons[12].Contains("Convert original file"),"Guided lessons keep PDF repair together and written questions focused on text answers");
            Check(TutorialsForm.Lessons.All(s => s.Length > 350 && s.Contains("What to do")), "All guided lessons include full task instructions");
            Check(TutorialsForm.Lessons[1].Contains("Alt+R") && TutorialsForm.Lessons[1].Contains("Practice"), "Practice lesson names its menu access");
            Check(TutorialsForm.Lessons[3].Contains("estimated positions") && TutorialsForm.Lessons[3].Contains("1.25"), "Timing lesson explains inferred beat positions");
            Check(TutorialsForm.Lessons[6].Contains("First measure included") &&
                TutorialsForm.Lessons[6].Contains("Set loop start at selected beat") &&
                TutorialsForm.Lessons[6].Contains("Set loop end and enable repeat") &&
                TutorialsForm.Lessons[6].Contains("Ctrl+Shift+0"), "Loop lesson explains its range and beat controls");
            Check(TutorialsForm.Lessons[7].Contains("Ctrl+Shift+X") &&
                TutorialsForm.Lessons[7].Contains("read all notes here") &&
                TutorialsForm.Lessons[7].Contains("next played note"),
                "Voice control lesson teaches phrase help, chord inspection and time movement");
            Check(TutorialsForm.Lessons[8].Contains("1-0") && TutorialsForm.Lessons[8].Contains("2-3"), "Tab lesson teaches compact string pairs");
            Check(TutorialContent76.All[11].Steps.Length==3 &&
                !TutorialsForm.Lessons[11].Contains("Repaired score format") &&
                !TutorialsForm.Lessons[11].Contains("Alt+X") &&
                TutorialsForm.Lessons[11].Contains("Ctrl+O") &&
                TutorialsForm.Lessons[11].Contains("Alt+T: Read available PDF text") &&
                TutorialsForm.Lessons[11].Contains("Alt+A: Open in-app AI repair") &&
                TutorialsForm.Lessons[11].Contains("Alt+W: Prepare ChatGPT website") &&
                TutorialsForm.Lessons[11].Contains("Local printed-staff recognition is unavailable") &&
                !TutorialsForm.Lessons[11].Contains("Read downloaded sheet music") &&
                TutorialsForm.Lessons[11].Contains("Choose PDF reading") &&
                TutorialsForm.Lessons[11].Contains("Tab to Yes") &&
                TutorialsForm.Lessons[11].Contains("Tab to No") &&
                TutorialsForm.Lessons[11].Contains("Tab to Cancel") &&
                !TutorialsForm.Lessons[11].Contains("Read printed sheet locally") &&
                TutorialsForm.Lessons[11].Contains("F5: Send the PDF") &&
                TutorialsForm.Lessons[11].Contains("F6: Read progress") &&
                TutorialsForm.Lessons[11].Contains("Alt+O: Open"),
                "Basic PDF lesson teaches the original file, paused local recognition, connected choices, coverage choice, and repair result");
            Check(!TutorialsForm.Lessons[12].Contains("F9"), "Written ChatGPT lesson stays independent of the AI teacher stop key");
            Check(TutorialsForm.Lessons[7].Contains("stop listening") &&
                TutorialsForm.Lessons[7].Contains("default microphone") &&
                TutorialsForm.Lessons[7].Contains("Ctrl+Alt+L") &&
                TutorialsForm.Lessons[7].Contains("screen reader or Braille display"),
                "Local voice lesson explains microphone, listening, text replies and stop control");
            Check(TutorialsForm.Lessons[13].Contains("Save and close") && TutorialsForm.Lessons[13].Contains("Clear selected optional shortcut") && TutorialsForm.Lessons[13].Contains("Cancel") && TutorialsForm.Lessons[13].Contains("cannot detect"), "Shortcut tutorial covers assignment, clearing with the actual control name, persistence, cancellation and screen-reader limits");
            Check(TutorialContent76.All[24].Steps[0].Contains("Ctrl+O") && TutorialContent76.All[24].Steps[0].Contains("Alt+Shift+O"),
                "saved reading lesson teaches the current open routes");
            Check(TutorialsForm.Lessons.Any(lesson => lesson.Contains("Alt+F, then S")),
                "reading export lesson uses the Save file route");
            Check(TutorialContent76.All[0].Steps[0].Contains("Ctrl+O") &&
                TutorialContent76.All[0].Introduction.Contains("Samples/01-Piano.musicxml") &&
                TutorialContent76.All[0].Introduction.Contains("Samples/03-Voice-and-piano.musicxml") &&
                TutorialContent76.All[0].Steps[2].Contains("full Beat attributes") &&
                !TutorialContent76.All[0].Steps[2].Contains("Compact") &&
                TutorialContent76.All[8].Title == "Choose concise or compact reading" &&
                TutorialContent76.All[8].Steps[0].Contains("Alt+Shift+Q") &&
                TutorialContent76.All[8].Steps[1].Contains("Alt+Shift+F") &&
                TutorialContent76.All[3].Introduction.Contains("pitch together with any supplied string and fret") &&
                TutorialContent76.All[3].Steps[1].Contains("ordinary reading includes its pitch") &&
                TutorialContent76.All[4].FullText.Contains("Alt+F, then F") && TutorialContent76.All[4].FullText.Contains("F2") &&
                TutorialContent76.All[4].FullText.Contains("Checked music") && TutorialContent76.All[4].FullText.Contains("Website page") &&
                TutorialContent76.All[4].Steps[3].Contains("Ctrl+2") &&
                TutorialContent76.All[4].Steps[3].Contains("Ctrl+V") &&
                !TutorialContent76.All[4].Steps[3].Contains("Ctrl+Shift+V") &&
                !TutorialContent76.All[4].Steps[3].Contains("Alt+I") &&
                !TutorialContent76.All[4].FullText.Contains("Ctrl+Shift+F") &&
                TutorialContent76.All[29].Title == "Search written score collections" &&
                TutorialContent76.All[29].FullText.Contains("Find notation (Ctrl+Shift+F)"),
                "opening and reading precede optional search, with direct clipboard import and two-staff examples");
            Check(TutorialContent76.All[5].Steps[0].Contains("F12") &&
                TutorialContent76.All[5].Steps[0].Contains("automatic note, beat and measure announcements") &&
                TutorialContent76.All[5].Steps[0].Contains("Ctrl+P:") &&
                TutorialContent76.All[5].Steps[0].Contains("Ctrl+Shift+P:"),
                "beginner playback lesson distinguishes the music controls from playback announcement speech");
            Check(TutorialContent76.All[20].Steps[1].Contains("Delete selected event") && TutorialContent76.All[20].Steps[1].Contains("Space") && TutorialContent76.All[20].Steps[1].Contains("Ctrl+Shift+Enter"),
                "composer lesson uses reviewed deletion");
            Check(TutorialContent76.All[37].Steps[3].Contains("Ctrl+Alt+Enter") && TutorialContent76.All[37].Steps[3].Contains("Ctrl+P") && TutorialContent76.All[37].Steps[3].Contains("Ctrl+Alt+Z"),
                "bass playback lesson gives direct Reader and recovery keys");
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.Show(); Application.DoEvents();
                string original = ((TextBox)Field(reader, "sourceBox")).Text;
                var help = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(i => i.Text.Replace("&", "") == "Help");
                var menu = help.DropDownItems.OfType<ToolStripMenuItem>().Single(i => i.Text.Replace("&", "") == "Guided tutorials...");
                Check(menu.AccessibleDescription.Contains("Alt H") && menu.AccessibleDescription.Contains("G"),
                    "Help menu announces the guided tutorial route");
                var practice = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(i => i.Text.Replace("&", "") == "Practice");
                string[] loopItems = { "Loop a measure range", "Set loop start at selected beat", "Set loop end and enable repeat", "Clear loop" };
                Check(practice.AccessibleDescription.Contains("Alt R") &&
                    loopItems.All(label => practice.DropDownItems.OfType<ToolStripMenuItem>().Any(item => item.Text.Replace("&", "").StartsWith(label))),
                    "Practice menu route and loop commands match the new tutorial");
                var audioCalls = new System.Collections.Generic.List<string>();
                var audioTokens = new System.Collections.Generic.List<CancellationToken>();
                var letSpeechStop = new ManualResetEventSlim(false);
                var stoppingSpeech = new ManualResetEventSlim(false);
                Func<string, CancellationToken, Task> fakeAudio = delegate(string text, CancellationToken token)
                {
                    audioCalls.Add(text); audioTokens.Add(token);
                    var pending = new TaskCompletionSource<bool>();
                    bool simulateSlowDevice = audioTokens.Count == 2;
                    token.Register(delegate
                    {
                        if (simulateSlowDevice)
                        {
                            stoppingSpeech.Set();
                            letSpeechStop.Wait(TimeSpan.FromSeconds(3));
                        }
                        pending.TrySetCanceled();
                    });
                    return pending.Task;
                };
                using (var form = new TutorialsForm(fakeAudio))
                {
                    form.Show(reader); Application.DoEvents();
                    Check(reader.Enabled && form.Visible, "Tutorial stays open while the reader remains usable");
                    Check(All(form).OfType<Button>().Any(b=>b.Text.Contains("Using tutorials")), "Separate accessible tutorial-window help is available");
                    var topics = All(form).OfType<ListBox>().Single();
                    var steps = All(form).OfType<TextBox>().Single(t => t.AccessibleName == "Tutorial steps");
                    var audioStatus = All(form).OfType<TextBox>().Single(t => t.AccessibleName == "Tutorial audio status");
                    var buttons = All(form).OfType<Button>().ToArray();
                    var play = buttons.Single(b => b.AccessibleName.StartsWith("Read displayed text"));
                    var stop = buttons.Single(b => b.AccessibleName.StartsWith("Stop tutorial audio"));
                    Check(topics.Focused && topics.SelectedIndex == 0 && steps.Text.Contains("Ctrl+O") && steps.Text.Contains(TutorialContent76.All[0].Steps[0]),
                        "Topic list starts focused with first lesson ready");
                    Check(steps.ReadOnly && steps.Multiline && steps.AccessibleRole == AccessibleRole.Text &&
                        topics.AccessibleName == "Tutorial topics" && steps.AccessibleName == "Tutorial steps" &&
                        audioStatus.ReadOnly && audioStatus.AccessibleRole == AccessibleRole.Text,
                        "Lessons are a read-only accessible text control");
                    var whole=All(form).OfType<CheckBox>().Single(c=>c.AccessibleName.StartsWith("Show whole lesson"));
                    var nextStep=buttons.Single(b=>b.AccessibleName.StartsWith("Next step"));
                    var previousStep=buttons.Single(b=>b.AccessibleName.StartsWith("Previous step"));
                    int visited=0;
                    for(int lessonNumber=0;lessonNumber<TutorialContent76.All.Length;lessonNumber++)
                    {
                        topics.SelectedIndex=lessonNumber;
                        var lesson=TutorialContent76.All[lessonNumber];
                        Check(!lesson.Introduction.Contains("Next step")&&!lesson.Introduction.Contains("Alt+Tab"),
                            "Lesson introduction gives task context for " + lesson.Title);
                        for(int step=0;step<lesson.Steps.Length;step++)
                        {
                            Application.DoEvents();
                            if(steps.Text!=lesson.Title+"\r\n\r\n"+lesson.Steps[step])
                                throw new Exception("Displayed step differs in " + lesson.Title + ", step " + (step+1));
                            visited++;
                            if(step+1<lesson.Steps.Length)nextStep.PerformClick();
                        }
                        if(nextStep.Enabled)throw new Exception("Next step remained available at the end of " + lesson.Title);
                    }
                    var returnButton=buttons.Single(b=>b.AccessibleName.StartsWith("Return to SpeakTab"));
                    int retained = topics.SelectedIndex;
                    returnButton.PerformClick();Application.DoEvents();
                    Check(form.Visible&&topics.SelectedIndex==retained,"Return to SpeakTab leaves the current tutorial topic and step open");
                    form.Activate();Application.DoEvents();
                    Check(visited==TutorialContent76.All.Sum(lesson=>lesson.Steps.Length),
                        "Every authored step opens from the 41-topic guided tutorial window");
                    topics.SelectedIndex=0;Application.DoEvents();
                    Check(!whole.Checked&&steps.Text.Contains("Step 1 of")&&!previousStep.Enabled&&nextStep.Enabled,"First instruction appears by default with correct step bounds");
                    nextStep.PerformClick();Application.DoEvents();
                    Check(steps.Focused&&steps.Text.Contains("Step 2 of")&&previousStep.Enabled,"Next step advances one instruction and focuses its beginning");
                    previousStep.PerformClick();Application.DoEvents();
                    Check(steps.Text.Contains("Step 1 of")&&!previousStep.Enabled,"Previous step returns without changing lesson");
                    whole.Checked=true;Application.DoEvents();
                    Check(steps.Text==TutorialsForm.Lessons[0]&&!nextStep.Enabled&&!previousStep.Enabled,"Whole lesson retains complete reference and disables step controls");
                    topics.SelectedIndex = 8;
                    Check(steps.Text == TutorialsForm.Lessons[8] && steps.Text.Contains("1-0") && steps.Text.Contains("2-3"),
                        "Changing a topic changes the lesson without opening music");
                    Check(buttons.Length == 11 && buttons.All(b => b.AccessibleName.Contains("Alt ")) &&
                        buttons.Any(b => b.AccessibleName.StartsWith("Braille music reading lessons")) &&
                        buttons.Any(b => b.AccessibleName.StartsWith("Braille music checked exercises")),
                        "Lesson, audio, and Braille course controls announce access keys");
                    Check(stop.Enabled == false && play.Enabled && audioStatus.Text.Contains("Audio stopped"),
                        "Local audio is off until the learner starts it");
                    play.PerformClick(); Application.DoEvents();
                    Console.WriteLine("Tutorial audio state: calls="+audioCalls.Count+" match="+(audioCalls.Count>0&&audioCalls[0]==steps.Text)+" stop="+stop.Enabled+" play="+play.Enabled+" status="+audioStatus.Text);
                    Check(audioCalls.Count == 1 && audioCalls[0] == steps.Text && stop.Enabled && !play.Enabled,
                        "Read displayed text sends the displayed steps to the speech reader");
                    stop.PerformClick(); Application.DoEvents();
                    Check(SpinWait.SpinUntil(() => audioTokens[0].IsCancellationRequested, 2000) && !stop.Enabled && play.Enabled && audioStatus.Text.Contains("stopped"),
                        "Stop audio cancels lesson speech while retaining the written steps");
                    play.PerformClick(); Application.DoEvents();
                    topics.SelectedIndex = 7; Application.DoEvents();
                    try
                    {
                        Check(stoppingSpeech.Wait(2000) && audioCalls.Count == 2 && !stop.Enabled &&
                            steps.Text.Contains("Voice control phrases"),
                            "Changing lessons shows the next text while the speech device is still stopping");
                        returnButton.PerformClick();
                        form.Activate();
                        Application.DoEvents();
                        Check(form.Visible && reader.Enabled && topics.SelectedIndex == 7,
                            "The reader and current tutorial can be revisited while speech is still stopping");
                    }
                    finally { letSpeechStop.Set(); }
                    play.PerformClick(); Application.DoEvents();
                    steps.Focus();Application.DoEvents();
                    Check(ContextHelp.TextFor(form).IndexOf("tutorial",StringComparison.OrdinalIgnoreCase)>=0 && ContextHelp.TextFor(form).Contains("local Windows"),
                        "F1 context explains tutorial navigation and local audio");
                    Check(Escape(form, steps) && !form.Visible && form.DialogResult == DialogResult.Cancel,
                        "Escape closes the tutorial from its text without applying anything");
                    Check(SpinWait.SpinUntil(() => audioTokens[2].IsCancellationRequested, 2000),
                        "Closing tutorials stops local audio");
                }
                Check(((TextBox)Field(reader, "sourceBox")).Text == original,
                    "Opening and reading tutorials leaves current source music unchanged");
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
