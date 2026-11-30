using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    // These lessons are local text. Opening one never changes the current music.
    public sealed class TutorialsForm : EscapeDialog
    {
        public static string[] Topics { get { return Loc.IsChinese ? TutorialContent76.TopicsZh : TutorialContent76.Topics; } }
        public static string[] Lessons { get { return Loc.IsChinese ? TutorialContent76.LessonsZh : TutorialContent76.Lessons; } }
        private int stepIndex;
        private CheckBox wholeLesson;
        private Button previousStep, nextStep;
        private readonly ListBox topics;
        private readonly TextBox steps;
        private readonly TextBox audioStatus;
        private readonly Button playAudio;
        private readonly Button stopAudio;
        private readonly Func<string, CancellationToken, Task> readAloud;
        private CancellationTokenSource audioPlayback;
        private Form returnTarget;

        public TutorialsForm(Func<string, CancellationToken, Task> audioReader = null, int initialTopic = 0, Action practice = null)
        {
            readAloud = audioReader ?? ((text, token) => WindowsReaderVoice.SpeakAsync(text, token, 0));
            Text = "SpeakTab - Guided tutorials";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(800, 620);
            MinimumSize = new Size(570, 440);
            Font = new Font("Segoe UI", 10F);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 8, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var directions = new Label {
                Text = "Choose a lesson. Read one step or show the whole lesson. Checked practice is optional.",
                AutoSize = true, Dock = DockStyle.Fill
            };
            layout.Controls.Add(directions, 0, 0);

            topics = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false, AccessibleName = "Tutorial topics",
                AccessibleDescription = "Reading and composing written lessons are together. Braille music reading lessons and checked exercises have their own buttons after the lesson text." };
            topics.Items.AddRange(Topics);
            topics.SelectedIndexChanged += delegate { if (topics.SelectedIndex >= 0) { stepIndex=0; DisplayStep(false); } };
            layout.Controls.Add(topics, 0, 1);

            steps = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
                ScrollBars = ScrollBars.Vertical, AccessibleName = "Tutorial steps", AccessibleRole = AccessibleRole.Text,
                AccessibleDescription = "Read with a screen reader's text navigation or read-all command, or a Braille display; Read displayed text uses Windows voice" };
            layout.Controls.Add(steps, 0, 3);

            audioStatus = new TextBox { Dock = DockStyle.Fill, ReadOnly = true, AccessibleName = "Tutorial audio status",
                AccessibleRole = AccessibleRole.Text, Text = "Audio stopped. Select Read displayed text to hear the current lesson." };
            layout.Controls.Add(audioStatus, 0, 4);

            var lessonActions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
            var practiceActions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
            var footerActions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
            var close = new Button { Text = "&Close", Width = 110, AccessibleName = "Close tutorials" };
            close.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            var previous = new Button { Text = "Previous l&esson", Width = 135, AccessibleName = "Previous lesson" };
            previous.Click += delegate { if (topics.SelectedIndex > 0) topics.SelectedIndex--; topics.Focus(); };
            var next = new Button { Text = "Next &lesson", Width = 125, AccessibleName = "Next lesson" };
            next.Click += delegate { if (topics.SelectedIndex < topics.Items.Count - 1) topics.SelectedIndex++; topics.Focus(); };
            playAudio = new Button { Text = "&Read displayed text", Width = 170, AccessibleName = "Read displayed text" };
            playAudio.Click += async delegate { await ReadLessonAloudAsync(); };
            stopAudio = new Button { Text = "&Stop audio", Width = 110, Enabled = false, AccessibleName = "Stop tutorial audio" };
            stopAudio.Click += delegate { StopLessonAudio(); };
            var usingTutorials = new Button { Text = "&Using tutorials", AutoSize = true, AccessibleName = Loc.T("Using tutorials") };
            usingTutorials.Click += delegate { MessageBox.Show(this, Loc.T("Ctrl+Shift+H opens Guided tutorials. Choose a lesson with Up or Down, then Tab to its text. Previous step and Next step move within the lesson; Show whole lesson displays every step. Checked practice is optional. Choose Read whole practice lesson there to read all its steps without checking your work. Alt+Tab returns to SpeakTab to try an action."), Loc.T("Using tutorials"), MessageBoxButtons.OK, MessageBoxIcon.Information); };
            if (practice != null)
            {
                var handsOn = new Button { Text = "Checked practice exercises", AutoSize = true, AccessibleName = "Checked practice exercises", AccessibleDescription = "Opens the separate exercises. Your guided topic stays selected." };
                handsOn.Click += delegate { practice(); };
                practiceActions.Controls.Add(handsOn);
            }
            var returnToApp = new Button { Text = "Return to SpeakTab", AutoSize = true, AccessibleName = "Return to SpeakTab" };
            returnToApp.Click += delegate { var target = returnTarget != null && !returnTarget.IsDisposed ? returnTarget : Owner; if (target != null) target.Activate(); };
            lessonActions.Controls.Add(previous);
            lessonActions.Controls.Add(next);
            lessonActions.Controls.Add(playAudio);
            lessonActions.Controls.Add(stopAudio);
            var brailleReading = new Button { Text = Loc.T("Braille music reading lessons"), AutoSize = true,
                AccessibleName = Loc.T("Braille music reading lessons"),
                AccessibleDescription = "Open the 22 Braille music reading lessons. Closing them returns to this Guided tutorials window and keeps your selected topic." };
            brailleReading.Click += delegate { BrailleMusicForm.ShowReadingLessons(this); };
            practiceActions.Controls.Add(brailleReading);
            var brailleExercises = new Button { Text = "Braille music checked exercises", AutoSize = true,
                AccessibleName = "Braille music checked exercises",
                AccessibleDescription = "Open the 23 interactive Braille music exercises. Closing them returns to this Guided tutorials window and keeps your selected topic." };
            brailleExercises.Click += delegate { BrailleMusicForm.ShowExercises(this); };
            practiceActions.Controls.Add(brailleExercises);
            footerActions.Controls.Add(usingTutorials);
            footerActions.Controls.Add(returnToApp);
            footerActions.Controls.Add(close);
            layout.Controls.Add(lessonActions, 0, 5);
            layout.Controls.Add(practiceActions, 0, 6);
            layout.Controls.Add(footerActions, 0, 7);
            topics.TabIndex=0;steps.TabIndex=2;audioStatus.TabIndex=3;
            lessonActions.TabIndex=4;practiceActions.TabIndex=5;footerActions.TabIndex=6;
            var stepActions=new FlowLayoutPanel {Dock=DockStyle.Fill,AutoSize=true,WrapContents=true,TabIndex=1};
            previousStep=new Button{Text="&Previous step",AutoSize=true,AccessibleName="Previous step"};
            nextStep=new Button{Text="&Next step",AutoSize=true,AccessibleName="Next step"};
            wholeLesson=new CheckBox{Text="Show &whole lesson",AutoSize=true,AccessibleName="Show whole lesson"};
            previousStep.Click+=delegate{if(stepIndex>0){stepIndex--;DisplayStep(true);}};
            nextStep.Click+=delegate{if(topics.SelectedIndex>=0&&stepIndex<TutorialContent76.All[topics.SelectedIndex].Steps.Length-1){stepIndex++;DisplayStep(true);}};
            wholeLesson.CheckedChanged+=delegate{DisplayStep(false);};
            stepActions.Controls.Add(previousStep);stepActions.Controls.Add(nextStep);stepActions.Controls.Add(wholeLesson);
            layout.Controls.Add(stepActions,0,2);
            Controls.Add(layout);
            CancelButton = close;
            Shown += delegate { topics.SelectedIndex = Math.Max(0,Math.Min(initialTopic,Topics.Length-1)); topics.Focus(); };
            FormClosing += delegate { StopLessonAudio(); };
        }

        internal void SetReturnTarget(Form target) { returnTarget = target; }

        private void DisplayStep(bool focusText)
        {
            if(topics.SelectedIndex<0||steps==null||wholeLesson==null)return;
            StopLessonAudio();
            var lesson=TutorialContent76.Current[topics.SelectedIndex];
            steps.Text=wholeLesson.Checked?lesson.FullText:lesson.Title+"\r\n\r\n"+lesson.Steps[stepIndex];
            steps.SelectionStart=0;steps.SelectionLength=0;steps.ScrollToCaret();
            previousStep.Enabled=!wholeLesson.Checked&&stepIndex>0;
            nextStep.Enabled=!wholeLesson.Checked&&stepIndex<lesson.Steps.Length-1;
            audioStatus.Text=String.Format(wholeLesson.Checked?Loc.T("Lesson {0} of {1}. Whole lesson. Audio stopped."):Loc.T("Lesson {0} of {1}. Step {2} of {3}. Audio stopped."),topics.SelectedIndex+1,Topics.Length,stepIndex+1,lesson.Steps.Length);
            if(focusText)steps.Focus();
        }

        private async Task ReadLessonAloudAsync()
        {
            if (topics.SelectedIndex < 0) return;
            StopLessonAudio();
            var current = new CancellationTokenSource();
            audioPlayback = current;
            playAudio.Enabled = false;
            stopAudio.Enabled = true;
            audioStatus.Text = String.Format(Loc.T("Reading {0} with local Windows voice. Press Stop audio to interrupt."), Topics[topics.SelectedIndex]);
            try
            {
                await readAloud(steps.Text, current.Token);
                if (Object.ReferenceEquals(audioPlayback, current) && !IsDisposed)
                    audioStatus.Text = String.Format(Loc.T("Finished reading {0}."), Topics[topics.SelectedIndex]);
            }
            catch (OperationCanceledException)
            {
                if (Object.ReferenceEquals(audioPlayback, current) && !IsDisposed) audioStatus.Text = Loc.T("Lesson audio stopped.");
            }
            catch (Exception ex)
            {
                if (Object.ReferenceEquals(audioPlayback, current) && !IsDisposed)
                    audioStatus.Text = Loc.T("Windows voice could not read this lesson. ") + ex.Message + Loc.T(" The written steps remain available.");
            }
            finally
            {
                if (Object.ReferenceEquals(audioPlayback, current))
                {
                    audioPlayback = null;
                    if (!IsDisposed) { playAudio.Enabled = true; stopAudio.Enabled = false; }
                }
                current.Dispose();
            }
        }

        private void StopLessonAudio()
        {
            var current = audioPlayback;
            audioPlayback = null;
            if (current == null) return;
            // Windows speech can wait for the audio device while cancelling.
            // Keep the tutorial and its owner responsive during that wait.
            ThreadPool.QueueUserWorkItem(delegate
            {
                try { current.Cancel(); }
                catch (ObjectDisposedException) { } // The reader already finished.
                catch (AggregateException error) { System.Diagnostics.Debug.WriteLine(error); }
            });
            if (!IsDisposed) { playAudio.Enabled = true; stopAudio.Enabled = false; audioStatus.Text = Loc.T("Lesson audio stopped."); }
        }
    }
}

