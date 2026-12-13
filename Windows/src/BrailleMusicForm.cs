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

        private static string CourseText(string english) { return AppLocale.BrailleCourseText(english); }

        internal static void ShowExercises(IWin32Window owner)
        {
            using (var dialog = new BrailleMusicForm(null, null, "", false, null, exercisesOnly: true))
                dialog.ShowDialog(owner);
        }

        internal static string ReadReadingLessons(string appFolder)
        {
            if (AppLocale.Language == "it-IT")
            {
                string[] italianPaths = {
                    Path.Combine(appFolder, @"Italiano\SpeakTab Braille Music Lessons.txt"),
                    Path.Combine(appFolder, @"..\Italiano\SpeakTab Braille Music Lessons.txt")
                };
                foreach (string path in italianPaths)
                    if (File.Exists(path)) return File.ReadAllText(path, Encoding.UTF8);
                throw new FileNotFoundException("Le lezioni italiane di musica Braille mancano. Estrai il pacchetto SpeakTab completo e tieni la cartella Italiano accanto a SpeakTab.exe.");
            }
            const string resource = "SpeakTabHelp.braille_music_course";
            using (var embedded = typeof(BrailleMusicForm).Assembly.GetManifestResourceStream(resource))
                if (embedded != null)
                    using (var reader = new StreamReader(embedded, Encoding.UTF8))
                        return reader.ReadToEnd();
            string[] paths = {
                Path.Combine(appFolder, @"MusicRecognition\SpeakTab\Guides\SpeakTab Braille Music Lessons.txt"),
                Path.Combine(appFolder, @"Guides\SpeakTab Braille Music Lessons.txt"),
                Path.Combine(appFolder, @"docs\Braille Music Lessons.txt"),
                Path.Combine(appFolder, @"..\docs\Braille Music Lessons.txt")
            };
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
                MessageBox.Show(owner, ex.Message, AppLocale.Language == "it-IT" ? "Lezioni di lettura della musica Braille" : "Braille music reading lessons",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(owner, AppLocale.Language == "it-IT"
                    ? "Windows non consente di leggere le lezioni di musica Braille. Controlla le autorizzazioni della cartella SpeakTab."
                    : "Windows did not allow the Braille music reading lessons to be read. Check the SpeakTab folder permissions.",
                    AppLocale.Language == "it-IT" ? "Lezioni di lettura della musica Braille" : "Braille music reading lessons", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidDataException ex)
            {
                MessageBox.Show(owner, ex.Message, AppLocale.Language == "it-IT" ? "Lezioni di lettura della musica Braille" : "Braille music reading lessons",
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
            Text = (AppLocale.Language == "it-IT"
                ? exercisesOnly ? "Corso di musica Braille" : "Inserimento di musica Braille"
                : AccessibleName) + " - SpeakTab";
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
                lessons.Items.Add((index + 1) + ". " + CourseText(BrailleMusicEntry.Titles[BrailleCourse.Lessons[index].Exercise]));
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
                    workedExample.Text = CourseText(lesson.Example);
                }
                foreach (Control field in new Control[] { signList, signExplanation, signCells, workedExample, workedCells, computerDisplay })
                    field.Visible = !composing;
                foreach (int row in new[] { 4, 5, 6, 7 })
                    layout.RowStyles[row].Height = composing ? 0 : heights[row];
                layout.RowStyles[12].Height = 0;
                directions.Text = composing
                    ? ComposerEntrySession.Position(score, position) + ". " + CourseText(BrailleMusicEntry.Directions)
                    : AppLocale.Language == "it-IT"
                        ? "Lezione di pratica " + (lessons.SelectedIndex + 1) + " di " + BrailleCourse.Lessons.Length +
                            ". " + CourseText(BrailleMusicEntry.Titles[ExerciseIndex]) + ".\r\n\r\n" +
                            CourseText(lesson.Explanation) + "\r\n\r\nProva tu. " + CourseText(BrailleMusicEntry.Lessons[ExerciseIndex]) +
                            "\r\n\r\nUsa punti numerati, il Braille a sei tasti o il display. Con i punti numerati, gli spazi separano le celle e la barra separa le battute. Enter nel campo della musica inizia una seconda mano su una nuova riga se l'esercizio lo richiede; non verifica la risposta. Premi Tab fino a Verifica esercizio, poi Space per ricevere un riscontro. Se il riscontro indica una differenza, correggi quella posizione e verifica ancora. Leggi la lezione di esercitazione selezionata mostra la risposta svolta senza verifica."
                        : "Practice lesson " + (lessons.SelectedIndex + 1) + " of " + BrailleCourse.Lessons.Length +
                            ". " + CourseText(BrailleMusicEntry.Titles[ExerciseIndex]) + ".\r\n\r\n" +
                            CourseText(lesson.Explanation) + "\r\n\r\nTry it. " + CourseText(BrailleMusicEntry.Lessons[ExerciseIndex]) +
                            "\r\n\r\nUse numbered dots, six-key Braille or your display. In numbered entry, spaces separate cells and a slash divides measures. Enter in the music field starts a second hand on a new line when the task requires one; it does not check the exercise. Tab to Check exercise and press Space for feedback. If feedback names a difference, correct that position and check again. Read selected practice lesson gives the worked answer without checking.";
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
            button.Click += delegate { try { action(); } catch (Exception e) { Report(BrailleMusicEntry.LocalizeError(e.GetBaseException().Message)); } };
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
            signExplanation.Text = sign == null ? "" : CourseText(sign.Name) + (AppLocale.Language == "it-IT" ? ". Punti " : ". Dots ") + sign.Dots + ". " + CourseText(sign.Meaning);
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
            field.AccessibleName = ItalianControls.Translate(computerDisplay.Checked ? "Braille music display line" : label, false);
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
                MessageBox.Show(owner, BrailleMusicEntry.LocalizeError(error.Message), AppLocale.Language == "it-IT" ? "Esporta musica Braille" : "Export Braille music", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static void TranslateMusicXml(IWin32Window owner)
        {
            using (var file = new OpenFileDialog {
                Title = AppLocale.Language == "it-IT" ? "Scegli uno spartito MusicXML" : "Choose a MusicXML score",
                Filter = AppLocale.Language == "it-IT" ? "Spartiti MusicXML (*.musicxml;*.mxl;*.xml)|*.musicxml;*.mxl;*.xml" : "MusicXML scores (*.musicxml;*.mxl;*.xml)|*.musicxml;*.mxl;*.xml"
            })
            {
                if (file.ShowDialog(owner) == DialogResult.OK) PreviewTranslatedScore(owner,file.FileName);
            }
        }

        private static void PreviewTranslatedScore(IWin32Window owner,string source)
        {
            string brf=PianoBrailleTranscription.FromMusicXml(source);
            string name=System.IO.Path.GetFileNameWithoutExtension(source)+" - Braille music.brf";
            using(var preview=new BrailleScoreViewer(brf,
                AppLocale.Language == "it-IT" ? "Musica Braille trascritta" : "Translated Braille music",
                AppLocale.Language == "it-IT" ? "Salva la musica trascritta come BRF" : "Save translated music as BRF",
                AppLocale.Language == "it-IT" ? "Chiudi la musica trascritta" : "Close translated music",
                window=>SaveBrfAndConfirm(brf,name,window)))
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
                    Report(AppLocale.Language == "it-IT" ? "Musica Braille salvata come BRF." : "Saved the Braille music as BRF.");
            }
            else SaveBrfAndConfirm(contents, suggestedName, owner);
        }

        private static void SaveBrfAndConfirm(string contents, string suggestedName, IWin32Window owner)
        {
            if (SaveBrfToFile(contents, suggestedName, owner))
                MessageBox.Show(owner,AppLocale.Language == "it-IT" ? "Musica Braille salvata come BRF." : "Saved the Braille music as BRF.",AppLocale.Language == "it-IT" ? "Musica Braille" : "Braille music");
        }

        private static bool SaveBrfToFile(string contents, string suggestedName, IWin32Window owner)
        {
            using (var file = new SaveFileDialog {
                Title = AppLocale.Language == "it-IT" ? "Salva la musica Braille come BRF" : "Save Braille music as BRF",
                Filter = AppLocale.Language == "it-IT" ? "Formato Braille Ready (*.brf)|*.brf" : "Braille Ready Format (*.brf)|*.brf",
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
            Report(feedback ?? (AppLocale.Language == "it-IT"
                ? "Corretto. Scegli un altro esercizio di musica Braille oppure premi Ascolta il passaggio per riascoltarlo."
                : "Correct. Choose another Braille music exercise or Hear passage to listen again."));
        }

        private void ReadSelectedPracticeLesson()
        {
            var lesson = CurrentLesson;
            if (lesson == null) return;
            string title = CourseText(BrailleMusicEntry.Titles[lesson.Exercise]);
            var reading = new StringBuilder();
            bool italian = AppLocale.Language == "it-IT";
            reading.AppendLine((italian ? "Lezione di pratica " : "Practice lesson ") + (lessons.SelectedIndex + 1) +
                (italian ? " di " : " of ") + BrailleCourse.Lessons.Length + ". " + title + ".");
            reading.AppendLine();
            reading.AppendLine(italian ? "Segni musicali" : "Music signs");
            reading.AppendLine(CourseText(lesson.Explanation));
            foreach (var sign in lesson.Signs)
                reading.AppendLine(CourseText(sign.Name) + (italian ? ": punti " : ": dots ") + sign.Dots + ". " + CourseText(sign.Meaning));
            reading.AppendLine();
            reading.AppendLine(italian ? "Esempio svolto" : "Worked example");
            reading.AppendLine(CourseText(lesson.Example));
            reading.AppendLine(lesson.ExampleDots);
            reading.AppendLine();
            reading.AppendLine(italian ? "Esercizio facoltativo con verifica" : "Optional checked task");
            reading.AppendLine(CourseText(BrailleMusicEntry.Lessons[lesson.Exercise]));
            reading.AppendLine();
            reading.AppendLine(italian ? "Risposta di esempio in punti numerati" : "Example answer in numbered dots");
            reading.AppendLine(BrailleMusicEntry.Answers[lesson.Exercise]);
            reading.AppendLine();
            reading.AppendLine(italian
                ? "Se una verifica successiva segnala una differenza, correggi la prima posizione indicata e verifica ancora. Puoi confrontare le tue celle con la risposta di esempio."
                : "If a later check reports a difference, correct the first named position and check again. You can compare your cells with the example answer here.");
            reading.AppendLine();
            reading.AppendLine(italian
                ? "Chiudi questa lettura per tornare al corso. Per inserire una risposta e ricevere un riscontro, scegli Avvia esercitazione verificata (Alt+S). Leggere questa lezione non richiede una verifica."
                : "Close this reading to return to the course. To enter an answer for feedback, choose Start checked practice (Alt+S). Reading this lesson does not require a check.");
            using (var viewer = new HelpForm(reading.ToString(),
                (italian ? "SpeakTab - Lezione di pratica: " : "SpeakTab - Practice lesson: ") + title,
                italian ? "Lezione di pratica Braille selezionata" : "Selected Braille music practice lesson"))
                viewer.ShowDialog(this);
        }

        private void StartCheckedPractice()
        {
            if (CurrentLesson == null) return;
            feedback.Announce(AppLocale.Language == "it-IT"
                ? "Esercitazione verificata: " + CourseText(BrailleMusicEntry.Titles[ExerciseIndex]) +
                    ". Inserisci il passaggio in celle Braille musicali o punti numerati. Premi Tab fino a Verifica esercizio, poi Space per ricevere un riscontro."
                : "Checked practice for " + BrailleMusicEntry.Titles[ExerciseIndex] +
                    ". Enter the passage in Braille music cells or numbered dots. Tab to Check exercise and press Space for feedback.");
            cells.Focus();
            cells.SelectionStart = 0;
        }

        private void Answer()
        {
            answerDots = BrailleMusicEntry.Answers[ExerciseIndex];
            feedback.Text = (AppLocale.Language == "it-IT" ? "Risposta di esempio in punti numerati. " : "Example answer in numbered dots. ") +
                answerDots + (AppLocale.Language == "it-IT" ? "\r\nPremi Tab per leggere le celle della risposta." : "\r\nTab to feel the answer cells.");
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
            if (plan.Sounds.Count == 0) { Report(AppLocale.Language == "it-IT" ? "Questo passaggio contiene solo pause." : "This passage contains rests only."); return; }
            audio.PlayWave(MultiInstrumentPlayback.Render(plan, new BeatChart { SourceInstrumentName = "Piano" }, CancellationToken.None, stereo: true));
            Report(AppLocale.Language == "it-IT"
                ? clipped ? "Riproduzione della prima parte di questo lungo passaggio Braille." : "Riproduzione del passaggio Braille."
                : clipped ? "Playing the first part of this long Braille passage." : "Playing the Braille passage.");
        }

        private void PlayLast()
        {
            try
            {
                var document = Passage();
                var entry = document.Events.Last();
                string name = entry.Rest
                    ? AppLocale.Language == "it-IT" ? "Pausa" : "Rest"
                    : String.Join(AppLocale.Language == "it-IT" ? " più " : " plus ", entry.Pitches.Select(ScoreComposer.NoteName));
                string description = AppLocale.Language == "it-IT"
                    ? name + ", " + ItalianDuration(entry.Duration) + ", battuta " + entry.Measure + ", movimento " + entry.Beat.ToString("0.##", CultureInfo.InvariantCulture)
                    : name + ", " + entry.Duration + ", measure " + entry.Measure + ", beat " + entry.Beat.ToString("0.##", CultureInfo.InvariantCulture);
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
            catch (Exception error) { feedback.Text = BrailleMusicEntry.LocalizeError(error.GetBaseException().Message); }
        }

        private static string ItalianDuration(string written)
        {
            string[] english = { "whole", "half", "quarter", "eighth", "sixteenth", "32nd", "64th", "128th" };
            string[] italian = { "semibreve", "minima", "semiminima", "croma", "semicroma", "biscroma", "semibiscroma", "fusa" };
            string value = (written ?? "").Trim();
            for (int index = 0; index < english.Length; index++)
                if (String.Equals(value, english[index], StringComparison.OrdinalIgnoreCase)) return italian[index];
            if (value.StartsWith("dotted ", StringComparison.OrdinalIgnoreCase))
                return ItalianDuration(value.Substring(7)) + " puntata";
            if (value.StartsWith("double dotted ", StringComparison.OrdinalIgnoreCase))
                return ItalianDuration(value.Substring(14)) + " con doppio punto";
            return value.Replace("beats", "movimenti").Replace("beat", "movimento");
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
                throw new InvalidDataException(AppLocale.Language == "it-IT"
                    ? "Il corso di lettura della musica Braille è vuoto."
                    : "The Braille music reading course is empty.");
            var headings = Regex.Matches(source, @"(?m)^(?<number>[0-9]{2})[ \t]+(?<title>[^\r\n]+)");
            if (headings.Count != 22)
                throw new InvalidDataException(AppLocale.Language == "it-IT"
                    ? "Il corso di lettura della musica Braille deve contenere 22 lezioni numerate. Reinstalla il pacchetto SpeakTab completo."
                    : "The Braille music reading course must have 22 numbered lessons. Please reinstall the complete SpeakTab package.");
            introduction = source.Substring(0, headings[0].Index).Trim();
            var result = new ReadingLesson[headings.Count];
            for (int index = 0; index < headings.Count; index++)
            {
                Match heading = headings[index];
                int number = Int32.Parse(heading.Groups["number"].Value, CultureInfo.InvariantCulture);
                if (number != index + 1)
                    throw new InvalidDataException(AppLocale.Language == "it-IT"
                        ? "I numeri delle lezioni del corso di musica Braille sono fuori ordine."
                        : "The Braille music reading course lesson numbers are out of order.");
                int start = heading.Index + heading.Length;
                int end = index + 1 < headings.Count ? headings[index + 1].Index : source.Length;
                string body = source.Substring(start, end - start).Trim();
                if (body.Length == 0)
                    throw new InvalidDataException(AppLocale.Language == "it-IT"
                        ? "La lezione di lettura della musica Braille " + number + " non contiene testo."
                        : "Braille music reading lesson " + number + " has no text.");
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
            string prefix = (AppLocale.Language == "it-IT" ? "Lezione " : "Lesson ") + (index + 1) +
                (AppLocale.Language == "it-IT" ? " di " : " of ") + Lessons.Length + ". " + lesson.Title + ".";
            CourseStatus.Text = prefix;
            LessonText.Text = prefix + "\r\n\r\n" + lesson.Body;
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
