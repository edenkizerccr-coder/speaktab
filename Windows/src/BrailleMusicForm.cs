using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    internal sealed class BrailleMusicForm : EscapeDialog
    {
        private readonly ComposerDocument score;
        private readonly ComposerContext position;
        private readonly TextBox cells = new TextBox { Multiline = true, AcceptsReturn = true, Height = 52, MaxLength = 2000,
            AccessibleName = BrailleMusicEntry.InputName,
            AccessibleDescription = "Enter the selected exercise here. Enter starts a second hand on a new line only when needed; it does not check your work. Tab to Check exercise and press Space." };
        private readonly TextBox directions = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
        private readonly FeedbackTextBox feedback = new FeedbackTextBox();
        private readonly ComboBox lessons = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Braille music lesson",
            AccessibleDescription = "The first checked exercise is selected. Use Up or Down for another exercise, then Tab to Lesson and practice instructions. Enter the passage in Braille music cells or numbered dots and Tab to Check exercise." };
        private readonly ComboBox signList = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList,
            AccessibleName = "Signs in this lesson", Dock = DockStyle.Top };
        private readonly TextBox signExplanation = TeachingField("Sign explanation");
        private readonly TextBox signCells = TeachingField("Sign cells");
        private readonly TextBox workedExample = TeachingField("Worked example explanation");
        private readonly TextBox workedCells = TeachingField("Worked example cells");
        private readonly TextBox answerCells = TeachingField("Answer cells");
        private readonly CheckBox computerDisplay = new CheckBox { Text = "Use computer Braille display", AutoSize = true,
            AccessibleName = "Use computer Braille display" };
        private string answerDots;
        private readonly AudioPlayer audio = new AudioPlayer();
        private readonly System.Windows.Forms.Timer noteDelay = new System.Windows.Forms.Timer { Interval = 420 };
        private readonly CheckBox speakNotes = new CheckBox { Text = "Play the last complete note as you type", AutoSize = true, Checked = true };
        private readonly CheckBox computerBraille = new CheckBox { Text = "Use computer Braille input", AccessibleDescription = "Turn on if the display sends computer Braille characters. Leave off for numbered dots or Unicode cells.", AutoSize = true };
        private readonly CheckBox sixKeyBraille = new CheckBox { Text = "Use six-key Braille input", AccessibleName = "Use six-key Braille input", AccessibleDescription = "Press F, D, S, J, K and L together for dots 1 through 6. Release them to enter the cell.", AutoSize = true };
        private readonly SixKeyChord chord = new SixKeyChord();
        private readonly Action<string, bool> saveDraft;
        private readonly bool exercisesOnly;
        private string compositionDraft;
        private bool compositionAscii;
        private bool changingLesson;
        private string lastFeedback = "";
        internal ComposerProposal Proposal { get; private set; }

        private sealed class FeedbackTextBox : TextBox
        {
            internal FeedbackTextBox()
            {
                Multiline = true;
                ReadOnly = true;
                ScrollBars = ScrollBars.Vertical;
            }

            internal void Announce(string text)
            {
                Text = text;
                AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
            }
        }

        private int ExerciseIndex { get { return CurrentLesson == null ? -1 : CurrentLesson.Exercise; } }

        private BrailleCourseLesson CurrentLesson
        {
            get
            {
                int index = lessons.SelectedIndex - (exercisesOnly ? 0 : 1);
                return index < 0 ? null : BrailleCourse.Lessons[index];
            }
        }

        private static TextBox TeachingField(string name)
        {
            return new TextBox { AccessibleName = name, ReadOnly = true, Multiline = true,
                ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill };
        }

        internal static void ShowExercises(IWin32Window owner)
        {
            using (var dialog = new BrailleMusicForm(null, null, "", false, null, exercisesOnly: true))
                dialog.ShowDialog(owner);
        }

        internal static string ReadReadingLessons(string appFolder)
        {
            string embedded = SpeakTabAppGuide.LocalizedResourceText("SpeakTabHelp.braille_music_course");
            if (embedded != null) return embedded;
            string[] paths = {
                Path.Combine(appFolder, @"MusicRecognition\SpeakTab\Guides\SpeakTab Braille Music Lessons.txt"),
                Path.Combine(appFolder, @"Guides\SpeakTab Braille Music Lessons.txt"),
                Path.Combine(appFolder, @"docs\Braille Music Lessons.txt"),
                Path.Combine(appFolder, @"..\docs\Braille Music Lessons.txt")
            };
            if (Loc.IsChinese)
            {
                foreach (string path in paths)
                {
                    string zhPath = Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path) + " zh-CN" + Path.GetExtension(path));
                    if (File.Exists(zhPath)) return File.ReadAllText(zhPath, Encoding.UTF8);
                }
            }
            foreach (string path in paths)
                if (File.Exists(path)) return File.ReadAllText(path, Encoding.UTF8);
            throw new FileNotFoundException("The Braille music reading lessons are missing. Extract the complete SpeakTab package and keep its Guides folder with SpeakTab.exe.");
        }

        internal static void ShowReadingLessons(IWin32Window owner)
        {
            try
            {
                using (var reader = new BrailleReadingCourseForm(ReadReadingLessons(AppDomain.CurrentDomain.BaseDirectory)))
                    reader.ShowDialog(owner);
            }
            catch (IOException ex)
            {
                MessageBox.Show(owner, ex.Message, Loc.T("Braille music reading lessons"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(owner, Loc.T("Windows did not allow the Braille music reading lessons to be read. Check the SpeakTab folder permissions."),
                    Loc.T("Braille music reading lessons"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidDataException ex)
            {
                MessageBox.Show(owner, ex.Message, "Braille music reading lessons",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        internal BrailleMusicForm(ComposerDocument score, ComposerContext position, string draft, bool ascii,
            Action<string, bool> saveDraft, bool exercisesOnly = false)
        {
            this.score = score;
            this.position = position;
            this.saveDraft = saveDraft;
            this.exercisesOnly = exercisesOnly;
            compositionDraft = draft;
            compositionAscii = ascii;
            AccessibleName = exercisesOnly ? "Braille music course" : "Braille music entry";
            Text = AccessibleName + " - SpeakTab";
            Size = new Size(870, 660);
            MinimumSize = new Size(720, 580);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(14) };
            Controls.Add(layout);
            layout.AutoScroll = true;
            var heading = new Label { AutoSize = true, MaximumSize = new Size(760, 0), Text = exercisesOnly
                ? "Choose an exercise with the arrow keys. Read selected practice lesson opens its full worked reading without a check. Start checked practice focuses the entry field when you want feedback."
                : "Choose Compose with Braille or a lesson with checked practice." };
            layout.Controls.Add(heading);
            if (!exercisesOnly) lessons.Items.Add("Compose with Braille");
            for (int index = 0; index < BrailleCourse.Lessons.Length; index++)
                lessons.Items.Add((index + 1) + ". " + BrailleMusicEntry.Titles[BrailleCourse.Lessons[index].Exercise]);
            var lessonChooser = new TableLayoutPanel { ColumnCount = 1, AutoSize = true, Dock = DockStyle.Top };
            lessons.Dock = DockStyle.Top;
            lessonChooser.Controls.Add(lessons);
            if (exercisesOnly)
            {
                var readingLessons = new Button { Text = "Read 22 Braille music lessons...", AutoSize = true,
                    AccessibleName = "Read 22 Braille music lessons" };
                readingLessons.Click += delegate { ShowReadingLessons(this); };
                lessonChooser.Controls.Add(readingLessons);
                var readPractice = new Button { Text = "&Read selected practice lesson", AutoSize = true,
                    AccessibleName = "Read selected practice lesson",
                    AccessibleDescription = "Read the selected exercise, music signs, worked example and example answer without entering or checking anything." };
                readPractice.Click += delegate { ReadSelectedPracticeLesson(); };
                lessonChooser.Controls.Add(readPractice);
                var startPractice = new Button { Text = "&Start checked practice", AutoSize = true,
                    AccessibleName = "Start checked practice",
                    AccessibleDescription = "Focus the Braille music cells or numbered dots field for the selected exercise." };
                startPractice.Click += delegate { StartCheckedPractice(); };
                lessonChooser.Controls.Add(startPractice);
            }
            layout.Controls.Add(lessonChooser);
            directions.AccessibleName = "Lesson and practice instructions";
            directions.Dock = DockStyle.Fill;
            layout.Controls.Add(directions);
            layout.Controls.Add(signList);
            layout.Controls.Add(signExplanation);
            layout.Controls.Add(signCells);
            layout.Controls.Add(workedExample);
            layout.Controls.Add(workedCells);
            layout.Controls.Add(computerDisplay);
            cells.Dock = DockStyle.Top;
            layout.Controls.Add(cells);
            var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, WrapContents = true };
            layout.Controls.Add(actions);
            var preview = exercisesOnly ? null : AddButton(actions, "Preview Braille passage", Preview);
            var check = AddButton(actions, "Check exercise", Check);
            var answer = AddButton(actions, "Show example answer", Answer);
            AddButton(actions, "Hear passage", Hear);
            AddButton(actions, "Stop passage audio", () => { noteDelay.Stop(); audio.Stop(); });
            AddButton(actions, "Show entered Braille cells", () => ShowBrailleScore(
                BrailleMusicEntry.EnteredBrf(Entry()), "Entered Braille music", "Braille music.brf", "Save entered music as BRF", "Close entered Braille music"));
            AddButton(actions, "Save entered music as BRF", SaveBraille);
            if (!exercisesOnly) AddButton(actions, "Translate MusicXML to Braille music", TranslateMusicXml);
            AddButton(actions, "Close Braille music", Close);
            actions.Controls.Add(speakNotes);
            actions.Controls.Add(computerBraille);
            actions.Controls.Add(sixKeyBraille);
            feedback.AccessibleName = "Braille music feedback";
            feedback.Dock = DockStyle.Fill;
            layout.Controls.Add(feedback);
            answerCells.Visible = false;
            layout.Controls.Add(answerCells);
            int[] heights = { 0, 0, 104, 0, 56, 40, 63, 68, 0, 0, 0, 62, 65 };
            foreach (int height in heights)
                layout.RowStyles.Add(height == 0 ? new RowStyle(SizeType.AutoSize) : new RowStyle(SizeType.Absolute, height));
            signList.SelectedIndexChanged += delegate { ReadTeachingSign(); };
            computerDisplay.CheckedChanged += delegate { RefreshTeachingCells(); };
            lessons.SelectedIndexChanged += delegate {
                changingLesson = true;
                noteDelay.Stop();
                audio.Stop();
                lastFeedback = "";
                bool wasComposing = !exercisesOnly && signList.Items.Count == 0;
                bool composing = ExerciseIndex < 0;
                cells.Text = composing ? compositionDraft : "";
                if (composing || wasComposing)
                {
                    computerBraille.Checked = composing && compositionAscii;
                    sixKeyBraille.Checked = false;
                }
                changingLesson = false;
                if (preview != null) preview.Enabled = composing;
                check.Enabled = answer.Enabled = !composing;
                answerDots = null;
                answerCells.Visible = false;
                signList.Items.Clear();
                var lesson = CurrentLesson;
                if (!composing)
                {
                    signList.Items.AddRange(lesson.Signs.Cast<object>().ToArray());
                    signList.SelectedIndex = 0;
                    workedExample.Text = lesson.Example;
                }
                foreach (Control field in new Control[] { signList, signExplanation, signCells, workedExample, workedCells, computerDisplay })
                    field.Visible = !composing;
                foreach (int row in new[] { 4, 5, 6, 7 })
                    layout.RowStyles[row].Height = composing ? 0 : heights[row];
                layout.RowStyles[12].Height = 0;
                directions.Text = composing
                    ? ComposerEntrySession.Position(score, position) + ". " + BrailleMusicEntry.Directions
                    : (Loc.IsChinese
                        ? "\u7ec3\u4e60\u8bfe\u7b2c " + (lessons.SelectedIndex + 1) + " \u8bfe\uff0c\u5171 " + BrailleCourse.Lessons.Length + " \u8bfe\u3002 " + BrailleMusicEntry.Titles[ExerciseIndex] + "\u3002\r\n\r\n" +
                            lesson.Explanation + "\r\n\r\n\u8bd5\u4e00\u8bd5\u3002 " + BrailleMusicEntry.Lessons[ExerciseIndex] +
                            "\r\n\r\n\u7528\u6570\u5b57\u70b9\u4f4d\u3001\u516d\u952e\u76f2\u6587\u6216\u4f60\u7684\u70b9\u663e\u5668\u8f93\u5165\u3002\u6570\u5b57\u8f93\u5165\u91cc\uff0c\u7a7a\u683c\u5206\u9694\u76f2\u6587\u65b9\u683c\uff0c\u659c\u6760\u5206\u9694\u5c0f\u8282\u3002\u5728\u97f3\u4e50\u5b57\u6bb5\u91cc\u6309 Enter \u53ef\u5728\u4efb\u52a1\u9700\u8981\u65f6\u53e6\u8d77\u4e00\u884c\u5f00\u59cb\u53e6\u4e00\u53ea\u624b\uff1b\u8fd9\u4e0d\u4f1a\u68c0\u67e5\u7ec3\u4e60\u3002\u6309 Tab \u5230\u201c\u68c0\u67e5\u7ec3\u4e60\u201d\uff0c\u6309\u7a7a\u683c\u83b7\u53d6\u53cd\u9988\u3002\u5982\u679c\u53cd\u9988\u6307\u51fa\u67d0\u5904\u4e0d\u540c\uff0c\u8bf7\u5728\u8be5\u4f4d\u7f6e\u6539\u6b63\u5e76\u518d\u6b21\u68c0\u67e5\u3002\u201c\u8bfb\u6240\u9009\u7ec3\u4e60\u8bfe\u201d\u4f1a\u7ed9\u51fa\u5b8c\u6574\u7b54\u6848\uff0c\u4e0d\u505a\u68c0\u67e5\u3002"
                        : "Practice lesson " + (lessons.SelectedIndex + 1) + " of " + BrailleCourse.Lessons.Length +
                            ". " + BrailleMusicEntry.Titles[ExerciseIndex] + ".\r\n\r\n" +
                            lesson.Explanation + "\r\n\r\nTry it. " + BrailleMusicEntry.Lessons[ExerciseIndex] +
                            "\r\n\r\nUse numbered dots, six-key Braille or your display. In numbered entry, spaces separate cells and a slash divides measures. Enter in the music field starts a second hand on a new line when the task requires one; it does not check the exercise. Tab to Check exercise and press Space for feedback. If feedback names a difference, correct that position and check again. Read selected practice lesson gives the worked answer without checking.");
                RefreshTeachingCells();
                feedback.Clear();
            };
            cells.TextChanged += delegate {
                if (changingLesson) return;
                StoreDraft();
                noteDelay.Stop();
                if (speakNotes.Checked) noteDelay.Start();
            };
            computerBraille.CheckedChanged += delegate {
                if (computerBraille.Checked) sixKeyBraille.Checked = false;
                StoreDraft(); lastFeedback = "";
            };
            sixKeyBraille.CheckedChanged += delegate {
                chord.Reset();
                if (sixKeyBraille.Checked) computerBraille.Checked = false;
            };
            cells.KeyDown += delegate(object sender, KeyEventArgs e) {
                if (!sixKeyBraille.Checked || e.Modifiers != Keys.None || !chord.Press(e.KeyCode)) return;
                e.SuppressKeyPress = true;
            };
            cells.KeyUp += delegate(object sender, KeyEventArgs e) {
                if (!sixKeyBraille.Checked) return;
                char value;
                if (chord.Release(e.KeyCode, out value)) e.Handled = true;
                if (value != '\0' && cells.TextLength - cells.SelectionLength < cells.MaxLength)
                    cells.SelectedText = value.ToString();
            };
            cells.LostFocus += delegate { chord.Reset(); };
            noteDelay.Tick += delegate { noteDelay.Stop(); PlayLast(); };
            lessons.SelectedIndex = 0;
            Shown += delegate { (exercisesOnly ? (Control)lessons : cells).Focus(); };
            FormClosed += delegate { noteDelay.Dispose(); audio.Dispose(); };
        }

        private sealed class SixKeyChord
        {
            private static readonly Keys[] Dots = { Keys.F, Keys.D, Keys.S, Keys.J, Keys.K, Keys.L };
            private int held, dots;

            internal bool Press(Keys key)
            {
                int index = Array.IndexOf(Dots, key);
                if (index < 0) return false;
                held |= 1 << index;
                dots |= 1 << index;
                return true;
            }

            internal bool Release(Keys key, out char value)
            {
                value = '\0';
                int index = Array.IndexOf(Dots, key);
                if (index < 0 || (held & (1 << index)) == 0) return false;
                held &= ~(1 << index);
                if (held == 0)
                {
                    value = (char)(0x2800 + dots);
                    dots = 0;
                }
                return true;
            }

            internal void Reset() { held = dots = 0; }
        }

        private void StoreDraft()
        {
            if (changingLesson || exercisesOnly || ExerciseIndex >= 0) return;
            compositionDraft = cells.Text;
            compositionAscii = computerBraille.Checked;
            saveDraft(compositionDraft, compositionAscii);
        }

        private string Entry()
        {
            return computerBraille.Checked ? BrailleMusicEntry.DecodeAscii(cells.Text) : cells.Text;
        }

        private Button AddButton(Control parent, string label, Action action)
        {
            var button = new Button { Text = label, AccessibleName = label, AutoSize = true };
            button.Click += delegate { try { action(); } catch (Exception e) { Report(e.GetBaseException().Message); } };
            parent.Controls.Add(button);
            return button;
        }

        private void Report(string text)
        {
            feedback.Text = text;
            feedback.Focus();
            feedback.Select(0, 0);
        }

        private void ReadTeachingSign()
        {
            var sign = signList.SelectedItem as BrailleTeachingSign;
            signExplanation.Text = sign == null ? "" : sign.Name + (Loc.IsChinese ? "\u3002\u70b9\u4f4d " : ". Dots ") + sign.Dots + (Loc.IsChinese ? "\u3002" : ". ") + sign.Meaning;
            signExplanation.Select(0, 0);
            RefreshTeachingCells();
        }

        private void RefreshTeachingCells()
        {
            var sign = signList.SelectedItem as BrailleTeachingSign;
            SetTeachingCells(signCells, sign == null ? null : sign.Dots, "Sign cells");
            SetTeachingCells(workedCells, CurrentLesson == null ? null : CurrentLesson.ExampleDots, "Worked example cells");
            SetTeachingCells(answerCells, answerDots, "Answer cells");
        }

        private void SetTeachingCells(TextBox field, string dots, string label)
        {
            field.AccessibleName = computerDisplay.Checked ? "Braille music display line" : label;
            field.Text = dots == null ? "" : computerDisplay.Checked
                ? BrailleMusicEntry.EnteredBrf(dots).TrimEnd('\r','\n')
                : BrailleMusicEntry.EnteredCells(dots);
            field.Select(0, 0);
        }

        private void SaveBraille()
        {
            string contents = BrailleMusicEntry.EnteredBrf(Entry());
            SaveBrf(contents, "Braille music.brf");
        }

        private void TranslateMusicXml()
        {
            TranslateMusicXml(this);
        }

        internal static void TranslateMusicXmlForReader(ReaderForm owner,string source)
        {
            try {
                if(MusicXmlLoader.CanImportComposition(source)&&System.IO.File.Exists(source))
                    PreviewTranslatedScore(owner,source);
                else TranslateMusicXml(owner);
            }
            catch (Exception error) {
                MessageBox.Show(owner, error.Message, Loc.T("Export Braille music"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static void TranslateMusicXml(IWin32Window owner)
        {
            using (var file = new OpenFileDialog {
                Title = Loc.T("Choose a MusicXML score"), Filter = "MusicXML scores (*.musicxml;*.mxl;*.xml)|*.musicxml;*.mxl;*.xml"
            })
            {
                if (file.ShowDialog(owner) == DialogResult.OK) PreviewTranslatedScore(owner,file.FileName);
            }
        }

        private static void PreviewTranslatedScore(IWin32Window owner,string source)
        {
            string brf=PianoBrailleTranscription.FromMusicXml(source);
            string name=System.IO.Path.GetFileNameWithoutExtension(source)+" - Braille music.brf";
            using(var preview=new BrailleScoreViewer(brf,"Translated Braille music","Save translated music as BRF",
                "Close translated music",window=>SaveBrfAndConfirm(brf,name,window)))
                preview.ShowDialog(owner);
        }

        private void ShowBrailleScore(string brf, string label, string name, string saveLabel, string closeLabel)
        {
            using (var preview = new BrailleScoreViewer(brf, label, saveLabel, closeLabel, owner => SaveBrf(brf, name, owner)))
                preview.ShowDialog(this);
        }

        private void SaveBrf(string contents, string suggestedName, IWin32Window owner = null)
        {
            if (owner == null || owner == this)
            {
                if (SaveBrfToFile(contents, suggestedName, this))
                    Report(Loc.T("Saved the Braille music as BRF."));
            }
            else SaveBrfAndConfirm(contents, suggestedName, owner);
        }

        private static void SaveBrfAndConfirm(string contents, string suggestedName, IWin32Window owner)
        {
            if (SaveBrfToFile(contents, suggestedName, owner))
                MessageBox.Show(owner,Loc.T("Saved the Braille music as BRF."),Loc.T("Braille music"));
        }

        private static bool SaveBrfToFile(string contents, string suggestedName, IWin32Window owner)
        {
            using (var file = new SaveFileDialog {
                Title = Loc.T("Save Braille music as BRF"), Filter = "Braille Ready Format (*.brf)|*.brf",
                DefaultExt = "brf", AddExtension = true, FileName = suggestedName
            })
                if (file.ShowDialog(owner) == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(file.FileName, contents, System.Text.Encoding.ASCII);
                    return true;
                }
            return false;
        }

        private void Preview()
        {
            var proposal = BrailleMusicEntry.Build(score, position, Entry());
            ScoreComposer.Apply(score, proposal);
            Proposal = proposal;
            DialogResult = DialogResult.OK;
        }

        private void Check()
        {
            string feedback = BrailleMusicEntry.LessonFeedback(ExerciseIndex, Entry());
            Report(feedback ?? "Correct. Choose another Braille music exercise or Hear passage to listen again.");
        }

        private void ReadSelectedPracticeLesson()
        {
            var lesson = CurrentLesson;
            if (lesson == null) return;
            string title = BrailleMusicEntry.Titles[lesson.Exercise];
            var reading = new StringBuilder();
            reading.AppendLine("Practice lesson " + (lessons.SelectedIndex + 1) + " of " + BrailleCourse.Lessons.Length + ". " + title + ".");
            reading.AppendLine();
            reading.AppendLine("Music signs");
            reading.AppendLine(lesson.Explanation);
            foreach (var sign in lesson.Signs)
                reading.AppendLine(sign.Name + ": dots " + sign.Dots + ". " + sign.Meaning);
            reading.AppendLine();
            reading.AppendLine("Worked example");
            reading.AppendLine(lesson.Example);
            reading.AppendLine(lesson.ExampleDots);
            reading.AppendLine();
            reading.AppendLine("Optional checked task");
            reading.AppendLine(BrailleMusicEntry.Lessons[lesson.Exercise]);
            reading.AppendLine();
            reading.AppendLine("Example answer in numbered dots");
            reading.AppendLine(BrailleMusicEntry.Answers[lesson.Exercise]);
            reading.AppendLine();
            reading.AppendLine("If a later check reports a difference, correct the first named position and check again. You can compare your cells with the example answer here.");
            reading.AppendLine();
            reading.AppendLine("Close this reading to return to the course. To enter an answer for feedback, choose Start checked practice (Alt+S). Reading this lesson does not require a check.");
            using (var viewer = new HelpForm(reading.ToString(),
                "SpeakTab - Practice lesson: " + title, "Selected Braille music practice lesson"))
                viewer.ShowDialog(this);
        }

        private void StartCheckedPractice()
        {
            if (CurrentLesson == null) return;
            feedback.Announce("Checked practice for " + BrailleMusicEntry.Titles[ExerciseIndex] +
                ". Enter the passage in Braille music cells or numbered dots. Tab to Check exercise and press Space for feedback.");
            cells.Focus();
            cells.SelectionStart = 0;
        }

        private void Answer()
        {
            answerDots = BrailleMusicEntry.Answers[ExerciseIndex];
            feedback.Text = "Example answer in numbered dots. " + answerDots + "\r\nTab to feel the answer cells.";
            RefreshTeachingCells();
            ((TableLayoutPanel)answerCells.Parent).RowStyles[12].Height = 65;
            answerCells.Visible = true;
            feedback.Focus();
        }

        private ComposerDocument Passage()
        {
            return ExerciseIndex >= 0 ? BrailleMusicEntry.Practice(Entry())
                : ScoreComposer.Apply(score, BrailleMusicEntry.Build(score, position, Entry()));
        }

        private void Hear()
        {
            noteDelay.Stop();
            audio.Stop();
            var document = Passage();
            var entered = document.Events.Skip(ExerciseIndex < 0 ? score.Events.Count : 0);
            int first = entered.Min(entry => entry.Measure), last = entered.Max(entry => entry.Measure);
            var starts = ScoreComposer.Starts(document);
            double start = ComposerPlayback.Seconds(document, starts[first - 1]);
            int through = first;
            while (through < last && ComposerPlayback.Seconds(document, starts[through + 1]) - start <= 30) through++;
            var plan = ComposerPlayback.Plan(document, first, through, ExerciseIndex < 0 ? position.PartId : "");
            bool clipped = through < last || plan.Duration > 30;
            plan.Duration = Math.Min(plan.Duration, 30);
            plan.Sounds.RemoveAll(sound => sound.Start >= plan.Duration);
            foreach (var sound in plan.Sounds) sound.Duration = Math.Min(sound.Duration, plan.Duration - sound.Start);
            if (plan.Sounds.Count == 0) { Report("This passage contains rests only."); return; }
            audio.PlayWave(MultiInstrumentPlayback.Render(plan, new BeatChart { SourceInstrumentName = "Piano" }, CancellationToken.None, stereo: true));
            Report(clipped ? "Playing the first part of this long Braille passage." : "Playing the Braille passage.");
        }

        private void PlayLast()
        {
            try
            {
                var document = Passage();
                var entry = document.Events.Last();
                string name = entry.Rest ? "Rest" : String.Join(" plus ", entry.Pitches.Select(ScoreComposer.NoteName));
                string description = name + ", " + entry.Duration + ", measure " + entry.Measure + ", beat " + entry.Beat.ToString("0.##", CultureInfo.InvariantCulture);
                if (lastFeedback == description) return;
                lastFeedback = description;
                if (!entry.Rest)
                {
                    var plan = new GuitarPlaybackPlan { Duration = .42 };
                    var part = document.Parts.First(item => item.Id == entry.PartId);
                    foreach (var pitch in entry.Pitches)
                        plan.Sounds.Add(new GuitarSound {
                            Midi = ScoreComposer.Pitch(pitch.Name), Duration = .28,
                            InstrumentName = ComposerInstruments.PlaybackName(part),
                            MidiProgram = ComposerInstruments.Program(part), IsPercussion = part.Kind == "Percussion"
                        });
                    audio.PlayWave(MultiInstrumentPlayback.Render(plan, new BeatChart { SourceInstrumentName = "Piano" }, CancellationToken.None, stereo: true));
                }
                feedback.Announce(description);
            }
            catch (System.IO.InvalidDataException) { } // The user may be in the middle of a multi-cell sign.
            catch (Exception error) { feedback.Text = error.GetBaseException().Message; }
        }
    }

    internal sealed class BrailleReadingCourseForm : EscapeDialog
    {
        internal sealed class ReadingLesson
        {
            internal readonly string Title, Body;
            internal ReadingLesson(string title, string body) { Title = title; Body = body; }
            public override string ToString() { return Title; }
        }

        internal readonly ListBox LessonList;
        internal readonly TextBox LessonText;
        internal readonly TextBox CourseStatus;
        internal readonly ReadingLesson[] Lessons;
        internal readonly string Introduction;
        private readonly Button previous, next;

        internal static ReadingLesson[] ParseLessons(string source, out string introduction)
        {
            if (String.IsNullOrWhiteSpace(source))
                throw new InvalidDataException("The Braille music reading course is empty.");
            var headings = Regex.Matches(source, @"(?m)^(?<number>[0-9]{2})[ \t]+(?<title>[^\r\n]+)");
            if (headings.Count != 22)
                throw new InvalidDataException("The Braille music reading course must have 22 numbered lessons. Please reinstall the complete SpeakTab package.");
            introduction = source.Substring(0, headings[0].Index).Trim();
            var result = new ReadingLesson[headings.Count];
            for (int index = 0; index < headings.Count; index++)
            {
                Match heading = headings[index];
                int number = Int32.Parse(heading.Groups["number"].Value, CultureInfo.InvariantCulture);
                if (number != index + 1)
                    throw new InvalidDataException("The Braille music reading course lesson numbers are out of order.");
                int start = heading.Index + heading.Length;
                int end = index + 1 < headings.Count ? headings[index + 1].Index : source.Length;
                string body = source.Substring(start, end - start).Trim();
                if (body.Length == 0)
                    throw new InvalidDataException("Braille music reading lesson " + number + " has no text.");
                result[index] = new ReadingLesson(heading.Groups["title"].Value.Trim(), body);
            }
            return result;
        }

        internal BrailleReadingCourseForm(string source)
        {
            string introduction;
            Lessons = ParseLessons(source, out introduction);
            Introduction = introduction;
            Text = AccessibleName = "SpeakTab - Braille music reading course";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(800, 620);
            MinimumSize = new Size(570, 440);
            Font = new Font("Segoe UI", 10F);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            CourseStatus = new TextBox { Dock = DockStyle.Fill, ReadOnly = true,
                AccessibleName = "Braille reading course position", AccessibleRole = AccessibleRole.Text };
            layout.Controls.Add(CourseStatus, 0, 0);
            LessonList = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false,
                AccessibleName = "Braille music lessons",
                AccessibleDescription = "Use Up and Down to choose a lesson. Ctrl+Page Down or Ctrl+Page Up moves between lessons from anywhere in this course." };
            LessonList.Items.AddRange(Lessons);
            layout.Controls.Add(LessonList, 0, 1);
            LessonText = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
                ScrollBars = ScrollBars.Vertical, AccessibleRole = AccessibleRole.Text,
                AccessibleName = "Current Braille music lesson",
                AccessibleDescription = "Read this lesson with your screen reader or Braille display. Ctrl+L focuses the lesson list; Ctrl+Page Down or Ctrl+Page Up moves between lessons." };
            layout.Controls.Add(LessonText, 0, 2);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
            previous = new Button { Text = "&Previous lesson", AutoSize = true, AccessibleName = "Previous lesson" };
            next = new Button { Text = "&Next lesson", AutoSize = true, AccessibleName = "Next lesson" };
            var introductionButton = new Button { Text = "Read course &introduction", AutoSize = true, AccessibleName = "Read course introduction" };
            var exercisesButton = new Button { Text = "Checked practice &exercises", AutoSize = true, AccessibleName = "Checked practice exercises" };
            var close = new Button { Text = "&Close reading course", AutoSize = true, AccessibleName = "Close reading course" };
            previous.Click += delegate { MoveLesson(-1); };
            next.Click += delegate { MoveLesson(1); };
            introductionButton.Click += delegate {
                using (var information = new HelpForm(Introduction, "SpeakTab - Braille music course introduction", "Braille music course introduction"))
                    information.ShowDialog(this);
            };
            exercisesButton.Click += delegate { BrailleMusicForm.ShowExercises(this); };
            close.Click += delegate { Close(); };
            actions.Controls.Add(previous);
            actions.Controls.Add(next);
            actions.Controls.Add(introductionButton);
            actions.Controls.Add(exercisesButton);
            actions.Controls.Add(close);
            layout.Controls.Add(actions, 0, 3);
            Controls.Add(layout);
            CancelButton = close;
            LessonList.SelectedIndexChanged += delegate { ShowLesson(); };
            LessonList.SelectedIndex = 0;
            Shown += delegate { LessonText.Focus(); LessonText.SelectionStart = 0; };
        }

        private void ShowLesson()
        {
            int index = LessonList.SelectedIndex;
            if (index < 0) return;
            var lesson = Lessons[index];
            Loc.SetComposedText(CourseStatus, "Lesson " + (index + 1) + " of " + Lessons.Length + ". " + lesson.Title + ".", "第" + (index + 1) + "课，共" + Lessons.Length + "课。" + lesson.Title + "。");
            LessonText.Text = Loc.IsChinese ? "第" + (index + 1) + "课，共" + Lessons.Length + "课。" + lesson.Title + "。\r\n\r\n" + lesson.Body : "Lesson " + (index + 1) + " of " + Lessons.Length + ". " + lesson.Title + ".\r\n\r\n" + lesson.Body;
            LessonText.SelectionStart = 0;
            previous.Enabled = index > 0;
            next.Enabled = index + 1 < Lessons.Length;
        }

        private void MoveLesson(int direction)
        {
            int destination = LessonList.SelectedIndex + direction;
            if (destination < 0 || destination >= Lessons.Length) return;
            LessonList.SelectedIndex = destination;
            LessonText.Focus();
            LessonText.SelectionStart = 0;
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.L)) { LessonList.Focus(); return true; }
            if (keyData == (Keys.Control | Keys.PageDown)) { MoveLesson(1); return true; }
            if (keyData == (Keys.Control | Keys.PageUp)) { MoveLesson(-1); return true; }
            return base.ProcessCmdKey(ref message, keyData);
        }
    }
}
