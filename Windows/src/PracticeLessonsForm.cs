using System;
using System.Drawing;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace AccessibleGuitarTabReader
{
    public sealed partial class ReaderForm
    {
        private const string NavigationPracticeLesson="Read a MusicXML score";
        private PracticeLessonsForm practiceLessons;
        private readonly Dictionary<string, ScoreComposerForm> practiceComposers = new Dictionary<string, ScoreComposerForm>();
        private string lessonFile;
        private bool lessonPlayed, lessonStopped;

        internal void ShowPracticeLessons()
        {
            if (practiceLessons != null && !practiceLessons.IsDisposed)
            {
                practiceLessons.Activate();
                return;
            }
            practiceLessons = new PracticeLessonsForm(this);
            practiceLessons.Show();
        }

        internal string LessonFile(string lesson)
        {
            // Keep the original two-measure practice copy for people who used earlier lessons.
            string fileName = lesson == NavigationPracticeLesson
                ? "Read a MusicXML score - navigation practice.musicxml" : lesson + ".musicxml";
            return Path.Combine(PracticeFolder, "Learning", fileName);
        }

        private bool IsLessonFile
        {
            get { return lessonFile != null && String.Equals(currentPath, lessonFile, StringComparison.OrdinalIgnoreCase); }
        }

        internal bool OpenLessonTask(string lesson, string task, bool start)
        {
            int template = PracticeLessonsForm.ComposerTemplate(lesson);
            if (template >= 0)
            {
                ScoreComposerForm composer;
                if (!practiceComposers.TryGetValue(lesson, out composer) || composer.IsDisposed)
                {
                    composer = new ScoreComposerForm(mainChat.Connection);
                    composer.BeginPracticeScore(lesson, template);
                    practiceComposers[lesson] = composer;
                    composer.Show(this);
                }
                composer.Activate();
                composer.OpenPracticeTask(task);
                return true;
            }
            string path = LessonFile(lesson);
            Activate();
            if (!String.Equals(currentPath, path, StringComparison.OrdinalIgnoreCase))
            {
                if (!ConfirmDiscard()) return false;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                if (!File.Exists(path))
                {
                    if(lesson==NavigationPracticeLesson)WriteNavigationLessonScore(path);
                    else WriteLessonScore(path);
                }
                var result = ReadFile(path);
                int expected=lesson==NavigationPracticeLesson?13:8;
                if (result.Chart == null || result.Chart.Beats.Count != expected)
                    throw new InvalidDataException(lesson==NavigationPracticeLesson
                        ? "The navigation lesson needs its original three-measure score. Delete this lesson's practice copy and open the task again."
                        : "The lesson needs its original two-measure score. Delete this practice copy and open the task again.");
                SavePracticePosition();
                CancelPendingOpen();
                loopEnabled = false;
                loopStart = loopEnd = -1;
                gradualSpeed.Disable();
                gradualSpeedNotice = "";
                FinishOpenPath(path, result);
            }
            lessonFile = path;
            if (start)
            {
                lessonPlayed = lessonStopped = false;
                StopPlayback();
                GoToGlobalPosition(0, true);
            }
            FocusScore();
            if (task == "loop") ShowMeasureLoop();
            if (task == "note") EditPositionNote();
            return true;
        }

        internal bool LessonCheck(string lesson, string check)
        {
            if (PracticeLessonsForm.ComposerTemplate(lesson) >= 0)
            {
                ScoreComposerForm composer;
                return practiceComposers.TryGetValue(lesson, out composer) && !composer.IsDisposed &&
                    composer.CheckPracticeTask(check);
            }
            if (!String.Equals(currentPath, LessonFile(lesson), StringComparison.OrdinalIgnoreCase))return false;
            if(lesson==NavigationPracticeLesson)return CheckNavigationLesson(check);
            if(PositionCount()!=8)return false;
            int at = SelectedGlobalIndex();
            switch (check)
            {
                case "beat2": return at == 1;
                case "measure2": return at == 4;
                case "beginning": return at == 0;
                case "played": return lessonPlayed;
                case "stopped": return lessonStopped && !playTimer.Enabled && playbackPending == null;
                case "beatLoop": return loopEnabled && loopStart == 1 && loopEnd == 4;
                case "loop": return loopEnabled && loopStart == 0 && loopEnd == 3;
                case "clear": return !loopEnabled && loopStart == -1 && loopEnd == -1;
                case "note":
                    return at == 0 && ReadState().DocumentElement.GetElementsByTagName("note")
                        .Cast<XmlElement>().Any(x => x.GetAttribute("position") == "0" && !String.IsNullOrWhiteSpace(x.InnerText));
                case "noteCleared":
                    return at == 0 && !ReadState().DocumentElement.GetElementsByTagName("note")
                        .Cast<XmlElement>().Any(x => x.GetAttribute("position") == "0" && !String.IsNullOrWhiteSpace(x.InnerText));
                case "bookmarkRemoved":
                    var state = ReadState().DocumentElement;
                    return !state.GetElementsByTagName("mark").Cast<XmlElement>().Any(x => x.GetAttribute("position") == "0") &&
                        state.GetElementsByTagName("note").Cast<XmlElement>().Any(x => x.GetAttribute("position") == "0" && !String.IsNullOrWhiteSpace(x.InnerText));
                case "dynamicLater": return at == 5;
                case "bookmark":
                case "return":
                    return at == 0 && ReadState().DocumentElement.GetAttribute("bookmark") == "0";
                default: return false;
            }
        }

        internal string LessonCheckFeedback(string lesson,string check)
        {
            if(lesson==NavigationPracticeLesson)
            {
                string current=PositionCount()>0&&IsLessonFile
                    ?"Current selection: "+PracticeLocationLabel(Math.Max(0,SelectedGlobalIndex()))+". ":"";
                switch(check)
                {
                    case "fractionalRest":return current+"Press Ctrl+2, then Right Arrow once from the first C. Press Tab for full Beat attributes at the written rest on beat 1.75.";
                    case "changedChord":return current+"Select the first C at measure 1 beat 1, then press Alt+Right Arrow. The repeated C in measure 2 is skipped.";
                    case "location":return current+"Select G at measure 3 beat 1, then press F11. Read Where am I in the status text.";
                    case "currentTempo":return current+"Select G at measure 3 beat 1, then press Ctrl+F11. Read both written and effective tempo in the status text.";
                    case "styledExplanation":return current+"Select G at measure 3 beat 1, then press Ctrl+3. Tab on the music opens full Beat attributes instead.";
                    case "secondChordMeasure":return current+"Select the first C in measure 1, then press Ctrl+PageDown to reach measure 2 beat 1.";
                    case "firstChord":return current+"Press Ctrl+2 to focus music, then return to measure 1 beat 1 with Left Arrow or Alt+Left Arrow as this step directs.";
                }
            }
            ScoreComposerForm composer;
            return practiceComposers.TryGetValue(lesson,out composer)&&!composer.IsDisposed
                ?composer.PracticeCheckFeedback():"";
        }

        private bool CheckNavigationLesson(string check)
        {
            if(beatChart==null||beatChart.Beats.Count!=13)return false;
            int at=SelectedGlobalIndex();
            if(at<0||at>=beatChart.Beats.Count)return false;
            BeatStep selected=beatChart.Beats[at];
            bool firstC=at==0&&selected.Bar==1&&selected.ChordName=="C";
            bool secondC=selected.Bar==2&&selected.ChordName=="C"&&
                Math.Abs(selected.PlaybackQuarter-4)<0.000001;
            bool thirdG=selected.Bar==3&&selected.ChordName=="G"&&
                Math.Abs(selected.PlaybackQuarter-8)<0.000001;
            switch(check)
            {
                case "fractionalRest":return selected.Bar==1&&
                    Math.Abs(selected.PlaybackQuarter-.75)<0.000001&&
                    selected.PlaybackRests.Count>0&&detailBox.Focused&&explicitFullBeatDetails;
                case "firstChord":return firstC;
                case "changedChord":return thirdG;
                case "location":return thirdG&&statusBox.Text.StartsWith("Measure 3",StringComparison.Ordinal);
                case "currentTempo":return thirdG&&statusBox.Text.Contains("Written tempo at the selected position: 90 BPM")&&
                    statusBox.Text.Contains("Effective tempo");
                case "styledExplanation":return thirdG&&detailBox.Focused&&!explicitFullBeatDetails;
                case "secondChordMeasure":return secondC;
                default:return false;
            }
        }

        private static void WriteNavigationLessonScore(string path)
        {
            var xml=new StringBuilder("<score-partwise version='4.0'><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part></part-list><part id='P1'>");
            xml.Append("<measure number='1'><attributes><divisions>4</divisions><time><beats>4</beats><beat-type>4</beat-type></time><clef><sign>G</sign><line>2</line></clef></attributes>");
            xml.Append("<direction><direction-type><metronome><beat-unit>quarter</beat-unit><per-minute>120</per-minute></metronome></direction-type><sound tempo='120'/></direction>");
            xml.Append("<harmony><root><root-step>C</root-step></root><kind>major</kind></harmony>");
            xml.Append("<note><pitch><step>C</step><octave>4</octave></pitch><duration>3</duration><type>eighth</type><dot/></note>");
            xml.Append("<note><rest/><duration>1</duration><type>16th</type></note>");
            foreach(string note in new[]{"D","E","F"})xml.Append("<note><pitch><step>").Append(note).Append("</step><octave>4</octave></pitch><duration>4</duration><type>quarter</type></note>");
            xml.Append("</measure><measure number='2'><harmony><root><root-step>C</root-step></root><kind>major</kind></harmony>");
            foreach(string note in new[]{"C","D","E","F"})xml.Append("<note><pitch><step>").Append(note).Append("</step><octave>4</octave></pitch><duration>4</duration><type>quarter</type></note>");
            xml.Append("</measure><measure number='3'><direction><direction-type><metronome><beat-unit>quarter</beat-unit><per-minute>90</per-minute></metronome></direction-type><sound tempo='90'/></direction>");
            xml.Append("<harmony><root><root-step>G</root-step></root><kind>major</kind></harmony>");
            foreach(string note in new[]{"G","A","B","C"})xml.Append("<note><pitch><step>").Append(note).Append("</step><octave>4</octave></pitch><duration>4</duration><type>quarter</type></note>");
            xml.Append("</measure></part></score-partwise>");
            using(var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write))
            using(var writer=new StreamWriter(stream,new UTF8Encoding(false)))writer.Write(xml.ToString());
        }

        internal bool DeleteLessonCopy(string lesson)
        {
            if (PracticeLessonsForm.ComposerTemplate(lesson) >= 0)
            {
                ScoreComposerForm composer;
                if (practiceComposers.TryGetValue(lesson, out composer) && !composer.IsDisposed)
                    composer.DiscardPracticeCopy();
                practiceComposers.Remove(lesson);
                return true;
            }
            string path = LessonFile(lesson);
            if (!File.Exists(path)) return true;
            var result = ReadFile(path);
            if (String.Equals(currentPath, path, StringComparison.OrdinalIgnoreCase) && !StartNewTab())
                return false;
            if (result.Chart != null) File.Delete(PracticeStatePath(path, result.Chart.SelectedPartName));
            File.Delete(path);
            return true;
        }

        private static void WriteLessonScore(string path)
        {
            var xml = new StringBuilder("<score-partwise version=\"4.0\"><part-list><score-part id=\"P1\"><part-name>Piano</part-name></score-part></part-list><part id=\"P1\">");
            string[] notes = {"C", "D", "E", "G", "F", "E", "D", "C"};
            for (int i = 0; i < notes.Length; i++)
            {
                if (i % 4 == 0) xml.Append("<measure number=\"").Append(i / 4 + 1).Append("\">");
                if (i == 0) xml.Append("<attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time><clef><sign>G</sign><line>2</line></clef></attributes>");
                if (i == 1) xml.Append("<direction><direction-type><dynamics><mf/></dynamics></direction-type></direction>");
                if (i == 5) xml.Append("<direction><direction-type><dynamics><p/></dynamics></direction-type></direction>");
                xml.Append("<note><pitch><step>").Append(notes[i]).Append("</step><octave>4</octave></pitch><duration>1</duration><type>quarter</type></note>");
                if (i % 4 == 3) xml.Append("</measure>");
            }
            xml.Append("</part></score-partwise>");
            using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
            using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                writer.Write(xml.ToString());
        }
    }

    internal sealed class PracticeLessonsForm : EscapeDialog
    {
        private sealed class Step
        {
            internal readonly string Text, Result, Check, Task;
            internal Step(string text, string result, string check, string task = "")
            { Text = text; Result = result; Check = check; Task = task; }
        }

        internal const string Composition = "Compose and review marked music";
        private static readonly string[] Names = {
            "Read a MusicXML score", "Play and stop", "Loop a measure", "Save a note and bookmark", Composition,
            "Find written dynamics", "Loop across a barline by beat", "Delete one bookmark and keep the note",
            "Clear a practice reminder", "Enter and undo a piano note", "Write fractional rhythms over a held bass",
            "Strum and repeat a guitar chord", "Write a natural harmonic", "Write a guitar hammer-on",
            "Add a sung word and dynamic", "Write wide violin vibrato", "Mark violin bow direction",
            "Write a harp pedal diagram", "Write named drum hits", "Write pitched timpani"
        };
        // Keep exercise IDs stable while listing Reader practice before Composer practice.
        private static readonly int[] DisplayOrder = {
            0, 1, 2, 3, 5, 6, 7, 8, 4, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19
        };

        internal static int ComposerTemplate(string lesson)
        {
            switch (lesson)
            {
                case Composition:
                case "Enter and undo a piano note":
                case "Write fractional rhythms over a held bass": return 0;
                case "Strum and repeat a guitar chord":
                case "Write a natural harmonic":
                case "Write a guitar hammer-on": return 1;
                case "Add a sung word and dynamic": return 2;
                case "Write wide violin vibrato":
                case "Mark violin bow direction": return 6;
                case "Write a harp pedal diagram": return 7;
                case "Write named drum hits": return 22;
                case "Write pitched timpani": return 24;
                default: return -1;
            }
        }

        private static Step Phrase(string phrase, string result, string check)
        {
            return new Step("Choose Open this step's task to use its separate practice score. On Enter music, type the example below, keeping its line breaks.\r\n\r\n" +
                phrase + "\r\n\r\nPress Ctrl+Enter to preview the music. Read Review changes before using Ctrl+Shift+Enter to apply it. Choose Discard proposal if the preview needs correction. Ctrl+Z outside a text field undoes an applied change.", result, check, "compose");
        }
        private static readonly Step[][] LessonsEn = {
            new[] {
                new Step("Tab to Open this step's task and press Space to open the three-measure MusicXML practice score. Press Ctrl+2 to focus the music. Right Arrow moves to the next written position, including rests. Press Right Arrow once, then Tab for full Beat attributes. Listen for the written rest at measure 1 beat 1.75. Left Arrow returns to the previous written position.", "The selected position is the written rest at measure 1 beat 1.75, and full Beat attributes have focus.", "fractionalRest"),
                new Step("Press Ctrl+2 to return to the music, then Left Arrow once. The selected position is the first C chord at measure 1 beat 1.", "The first C chord is selected at measure 1 beat 1.", "firstChord"),
                new Step("Press Alt+Right Arrow for the next chord change. Measure 2 repeats C, so the next changed chord is G at measure 3 beat 1. The second C must be skipped.", "The changed G chord is selected at measure 3 beat 1.", "changedChord"),
                new Step("At that G chord, press F11 for Where am I? Read the location in the status text. If you move away, use Ctrl+2 and Alt+Right Arrow from the first C to return to G.", "Where am I reports measure 3 beat 1 while G remains selected.", "location"),
                new Step("At the same G chord, press Ctrl+F11 for the tempo at this position. This measure has written tempo 90 BPM; the report also gives the effective playback tempo.", "The status reports written tempo 90 BPM and effective tempo at the selected G chord.", "currentTempo"),
                new Step("Press Ctrl+3 for the selected position's explanation in your chosen detail style. This focuses the explanation. Tab on the music gives full Beat attributes instead.", "The chosen-style explanation has focus at the G chord.", "styledExplanation"),
                new Step("Press Ctrl+2 to return to the music, then Alt+Left Arrow for the previous chord change. The C in measure 2 repeats the C in measure 1, so the previous changed chord is the first C in measure 1.", "The first C chord is selected at measure 1 beat 1.", "firstChord"),
                new Step("Press Ctrl+PageDown to move to the first written position of the next measure. Left and Right Arrows move between written positions, including the rest at beat 1.75; Ctrl+PageDown and Ctrl+PageUp move between measures.", "The repeated C chord is selected at measure 2 beat 1.", "secondChordMeasure"),
                new Step("Press Ctrl+PageUp to return to the first written position of measure 1.", "The first C chord is selected at measure 1 beat 1.", "firstChord")
            },
            new[] {
                new Step("Open this step's task to focus the practice score. Press Ctrl+P and wait for playback to start.", "The app starts piano playback.", "played"),
                new Step("Return to the reader with Open this step's task or Alt+Tab. Press Ctrl+Shift+P, even if the short sample has already finished.", "The reader has received Stop and playback is stopped.", "stopped")
            },
            new[] {
                new Step("Open this step's task opens Loop a measure range. The reader shortcut is Ctrl+Shift+9. Tab to First measure included in loop and Last measure included in loop and set both to 1. Tab through the choices, leave gradual speed off, then Tab to Enable loop and press Space.", "The saved loop covers all of measure 1.", "loop", "loop"),
                new Step("Return to the reader. Press Ctrl+Shift+0 with the 0 above the letters to clear the loop. In the Practice menu, Alt+R then C also clears it. You can also use Ctrl+P to hear the loop and Ctrl+Shift+P to stop playback before clearing it.", "The reader no longer has a loop range.", "clear")
            },
            new[] {
                new Step("Open this step's task opens the practice note for measure 1 beat 1. Ctrl+Shift+Y opens the same editor from the reader. Type a reminder, then Tab to Save note and press Space. To delete a note, clear its text and choose Save note again.", "A nonempty practice note is saved at measure 1 beat 1.", "note", "note"),
                new Step("Return to the reader and press Ctrl+B to bookmark this position.", "Measure 1 beat 1 has the latest bookmark.", "bookmark"),
                new Step("Press Ctrl+PageDown to move away from the bookmark.", "Measure 2, beat 1.", "measure2"),
                new Step("Press Ctrl+Shift+J to go to the most recent bookmark.", "The reader returns to measure 1 beat 1.", "return")
            },
            new[] {
                new Step("For your own score, press Ctrl+Shift+N in Reader or Composer. In Composer, you can also Tab to New score and press Space. In the template chooser, use Up or Down in Parts, then Tab to Create score and press Space. For this exercise, Tab to Open this step's task and press Space to use its separate practice score. Tab to Describe music to add or change on Enter music. If another page is selected, Ctrl+Tab can switch to Enter music first. For example, type m1 b1 C4 qn p then D4 qn. You can also write measure 1 beat 1 C4 quarter note p then D4 quarter note. To add the crescendo now, press Enter for a new line and type crescendo from beat 1 to beat 2. The check looks for the notes and the p marking. Press Ctrl+Enter to preview. In Review changes, Tab to Apply reviewed changes and press Space or Enter. Ctrl+Shift+Enter is the direct shortcut.", "Measure 1 has C4 quarter at beat 1 marked piano (p), then D4 quarter at beat 2.", "markedNotes", "compose"),
                new Step("A crescendo means gradually getting louder. If you added the crescendo with the notes, choose Check this step and continue. Otherwise, Tab to Open this step's task and press Space. To use choices, press Ctrl+K for Composer commands, type louder, press Down Arrow, and press Enter on Add crescendo. Tab through the fields. Choose Piano and the upper staff, set Start measure and End measure to 1, Start beat to 1 and End beat to 2. Leave Starting dynamic at p and Ending dynamic at f. Tab to Preview change and press Space. To type it instead, enter crescendo from beat 1 to beat 2 in Describe music to add or change and press Ctrl+Enter. You can also type get louder or cresc. in place of crescendo. To enter notes and a crescendo together, put the crescendo instruction on its own line beneath the notes and preview the whole entry. Read Review changes, then press Ctrl+Shift+Enter or Tab to Apply reviewed changes and press Space.", "A crescendo is applied between the two notes.", "crescendo", "compose"),
                new Step("Tab to Open this step's task and press Space. The practice composition opens in the SpeakTab Reader. Press Ctrl+2 to focus the music. Use Left and Right to move between written positions, Ctrl+Page Up and Ctrl+Page Down to move by measure, and Tab for the full description. Press Ctrl+P to play and Ctrl+Shift+P to stop. Composer stays open and usable. Alt+Tab switches windows while the preview is open. Press Alt+F4 in the Reader preview to return to Composer, then Alt+Tab back to the lesson and choose Check this step and continue.", "The practice score has opened in the navigable Reader.", "reader", "reader"),
                new Step("Open this step's task to focus Authored music in measure order on the Score tab. If needed, use Ctrl+Tab until Score is selected and Tab to the list. Select D4 at measure 1 beat 2 with Up or Down. Tab to Delete selected event and press Space. Check that Review changes names only that event, then apply. In Review changes, Tab to Apply reviewed changes and press Space or Enter. Ctrl+Shift+Enter is the direct shortcut. To remove a single pitch from a chord, use Edit selected event instead.", "The D4 is gone. The marked C4 remains.", "deletedNote", "score"),
                new Step("Return to the practice Composer. Focus the Score list or an ordinary button, then press Ctrl+Z. You can also Tab to Undo and press Space. Ctrl+Y outside text fields redoes an applied change.", "The D4 returns beside the marked C4.", "markedNotes", "score")
            },
            new[] {
                new Step("Press Alt+O to open this step's separate two-measure practice score at measure 1 beat 1. Press Ctrl+Shift+D in the Reader to go to the next written dynamic, then Tab for full beat detail. Ctrl+2 returns to the music.", "Measure 1 beat 2, with mezzo forte.", "beat2"),
                new Step("Press Ctrl+Shift+D again. Right and Left Arrow move between written positions, and Ctrl+PageDown or Ctrl+PageUp moves by measure around each result.", "Measure 2 beat 2, with piano.", "dynamicLater"),
                new Step("Press Ctrl+Alt+D to find the previous written dynamic.", "Measure 1 beat 2 again.", "beat2")
            },
            new[] {
                new Step("Press Alt+O to open this step's separate two-measure practice score at measure 1 beat 1. In the Reader press Right Arrow once, then Ctrl+Shift+1 to set the loop start. Ctrl+PageDown moves to the first beat of measure 2. Press Ctrl+Shift+2 to set the end and enable repetition.", "A loop starts at measure 1 beat 2 and ends at measure 2 beat 1.", "beatLoop"),
                new Step("Use Ctrl+P to try the passage and Ctrl+Shift+P to stop. Press Ctrl+Shift+0 with the 0 above the letters to clear the loop. In the Practice menu, Alt+R then C also clears it.", "The loop has no remaining start or end.", "clear")
            },
            new[] {
                new Step("Press Alt+O to open this step's separate practice score and its note editor at measure 1 beat 1. Type a practice reminder, then Tab to Save note and press Space. Ctrl+Shift+Y opens this editor again later. The note belongs to the beat.", "A practice note is saved at the opening beat.", "note", "note"),
                new Step("Press Ctrl+B at this same position. This saves a bookmark alongside the practice note.", "The opening beat has the latest bookmark.", "bookmark"),
                new Step("Press Alt+Shift+K for Choose a saved bookmark. Use Up or Down to select the opening bookmark. Tab to Delete selected bookmark and press Space. Tab to Yes and press Space when the named confirmation appears.", "The bookmark is gone and the note remains.", "bookmarkRemoved")
            },
            new[] {
                new Step("Press Alt+O to open this step's separate practice score and its note editor at measure 1 beat 1. Enter a reminder, then Tab to Save note and press Space. Ctrl+Shift+Y opens this editor again later.", "The opening beat has a practice reminder.", "note", "note"),
                new Step("Press Ctrl+Shift+Y again. In the note field use Ctrl+A followed by Delete. Tab to Save note and press Space.", "The practice reminder is cleared.", "noteCleared", "note")
            },
            new[] {
                Phrase("measure 1 beat 1 C4 quarter", "One C4 quarter note is applied at the opening.", "pianoNote"),
                new Step("On the Score tab, focus the authored list or Tab to Undo and press Space. Ctrl+Z outside a text field runs the same action.", "The applied note is gone.", "empty", "score"),
                new Step("Press Ctrl+Y outside a text field, or Tab to Redo and press Space.", "The C4 quarter note returns.", "pianoNote", "score")
            },
            new[] {
                Phrase("measure 1 beat 1 left hand C3 whole note\r\nmeasure 1 beat 1 right hand C4 plus E4 plus G4 for 1.5 beats\r\nbeat 2.5 E4 eighth note", "Lower-staff C3 holds four beats. The upper-staff chord lasts one and a half beats, then E4 starts at beat 2.5.", "fractionalPiano")
            },
            new[] {
                Phrase("measure 1 beat 1 downstrum 6-3 plus 5-2 plus 4-0 plus 3-0 plus 2-3 plus 1-3 for 2.5 beats then upstroke repeat chord for 1.5 beats", "The same six-string chord has a downstroke at beat 1 and an upstroke at beat 3.5.", "guitarStrum")
            },
            new[] {
                Phrase("measure 1 beat 1 string 1 fret 0 natural harmonic touch fret 12 for 1 beat", "Open string 1 touched at fret 12 sounds E5 for one beat.", "harmonic")
            },
            new[] {
                Phrase("measure 1 beat 1 string 1 fret 3 eighth then hammer-on to fret 5 eighth", "Two eighth notes on string 1 use fret 3 then fret 5, with a hammer-on on the second note.", "hammerOn")
            },
            new[] {
                Phrase("measure 1 beat 1 C4 quarter mf lyric \"blue\"", "The C4 quarter carries mezzo forte and the sung word blue.", "sungWord")
            },
            new[] {
                Phrase("measure 1 beat 1 C4 half wide vibrato", "The Violin part has one half note with wide vibrato.", "vibrato")
            },
            new[] {
                Phrase("measure 1 beat 1 A4 quarter", "An A4 quarter is applied to the Violin part.", "bowNote"),
                new Step("Press Ctrl+Tab until Score is selected. Tab to Authored music in measure order and use Up or Down to select A4. Tab or Shift+Tab to String or harp markings and press Space. Tab to Bow direction and choose Down bow. Tab to Preview change and press Space. Read the review. In Review changes, Tab to Apply reviewed changes and press Space or Enter. Ctrl+Shift+Enter is the direct shortcut.", "The same A4 carries a down-bow mark.", "bowMarked", "score")
            },
            new[] {
                Phrase("measure 1 beat 1 C4 quarter", "One C4 quarter is applied to the Harp part.", "harpNote"),
                new Step("Press Ctrl+Tab until Score is selected. Tab to Authored music in measure order and select C4. Tab or Shift+Tab to String or harp markings and press Space. Tab to Write a seven-pedal setting at this position and press Space. Set B to -1 and F to 1, leaving the others at 0. Tab to Preview change and press Space. Read the review. In Review changes, Tab to Apply reviewed changes and press Space or Enter. Ctrl+Shift+Enter is the direct shortcut.", "C4 keeps its pitch and has all seven pedal settings, including B flat and F sharp.", "harpMarked", "score")
            },
            new[] {
                Phrase("measure 1 beat 1 Bass Drum 1 plus Closed Hi-Hat quarter\r\nmeasure 1 beat 2 Acoustic Snare quarter", "Bass Drum 1 and Closed Hi-Hat start together. Acoustic Snare starts on beat 2.", "drumHits")
            },
            new[] {
                Phrase("measure 1 beat 1 D2 quarter then A2 quarter", "Timpani plays D2 at beat 1 and A2 at beat 2.", "timpani")
            }
        };
        private static Step[][] Lessons{get{return Loc.IsChinese?LessonsZh:LessonsEn;}}
        static Step[][] lessonsZh;static string[] namesZh;
        private static Step[][] LessonsZh{get{if(lessonsZh==null)LoadZh();return lessonsZh;}}
        private static string[] NamesZh{get{if(namesZh==null)LoadZh();return namesZh;}}
        static void LoadZh()
        {
            var zh=new Step[LessonsEn.Length][];
            var zhNames=new string[Names.Length];
            string text=SpeakTabAppGuide.EmbeddedResourceText("SpeakTabHelp.practice_lessons_zh-CN");
            var parsed=new List<Step[]>();var parsedNames=new List<string>();
            if(text!=null)ParseZhPractice(text,parsed,parsedNames);
            for(int i=0;i<LessonsEn.Length;i++)
            {
                if(i<parsed.Count&&parsed[i]!=null&&parsed[i].Length==LessonsEn[i].Length&&!String.IsNullOrEmpty(parsedNames[i]))
                {
                    zh[i]=new Step[LessonsEn[i].Length];
                    for(int j=0;j<LessonsEn[i].Length;j++)zh[i][j]=new Step(parsed[i][j].Text,parsed[i][j].Result,LessonsEn[i][j].Check,LessonsEn[i][j].Task);
                    zhNames[i]=parsedNames[i];
                }
                else{zh[i]=LessonsEn[i];zhNames[i]=Names[i];}
            }
            lessonsZh=zh;namesZh=zhNames;
        }
        static void ParseZhPractice(string text,List<Step[]> lessons,List<string> names)
        {
            string name=null;var steps=new List<Step>();string stepText=null;var textB=new StringBuilder();var resultB=new StringBuilder();int section=0;
            foreach(string raw in text.Replace("\r","").Split('\n'))
            {
                if(raw.StartsWith("@@LESSON ",StringComparison.Ordinal))
                {
                    if(name!=null){if(stepText!=null)steps.Add(new Step(textB.ToString().Trim(),resultB.ToString().Trim(),"",""));lessons.Add(steps.ToArray());names.Add(name);}
                    name=null;steps=new List<Step>();stepText=null;textB.Clear();resultB.Clear();section=1;continue;
                }
                if(raw=="@@STEP")
                {
                    if(stepText!=null)steps.Add(new Step(textB.ToString().Trim(),resultB.ToString().Trim(),"",""));
                    stepText="";textB.Clear();resultB.Clear();section=2;continue;
                }
                if(raw=="@@RESULT"){section=3;continue;}
                if(section==1){name=raw;section=0;continue;}
                if(section==2)textB.AppendLine(raw);
                else if(section==3)resultB.AppendLine(raw);
            }
            if(name!=null){if(stepText!=null)steps.Add(new Step(textB.ToString().Trim(),resultB.ToString().Trim(),"",""));lessons.Add(steps.ToArray());names.Add(name);}
        }
        private readonly ReaderForm reader;
        private readonly ComboBox lessons;
        private readonly TextBox instructions, result;
        private readonly int[] steps = new int[Names.Length];
        private readonly bool[] started = new bool[Names.Length];
        private int SelectedLesson { get { return lessons.SelectedIndex < 0 ? -1 : DisplayOrder[lessons.SelectedIndex]; } }

        internal PracticeLessonsForm(ReaderForm reader)
        {
            this.reader = reader;
            Text = AccessibleName = "SpeakTab checked practice exercises";
            Size = new Size(760, 470);
            MinimumSize = new Size(580, 380);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 6 };
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(new Label { Text = "Choose an exercise. Read all steps, or open a task and check your work.", AutoSize = true }, 0, 0);
            lessons = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Practice lesson" };
            lessons.Items.AddRange(DisplayOrder.Select(index => Loc.IsChinese ? NamesZh[index] : Names[index]).ToArray());
            panel.Controls.Add(lessons, 0, 1);
            instructions = ReadBox("Current lesson step");
            result = ReadBox("Step check result");
            panel.Controls.Add(instructions, 0, 2);
            panel.Controls.Add(result, 0, 3);
            var lessonActions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
            Add(lessonActions, "Read whole practice lesson", ReadWholeLesson);
            Add(lessonActions, "Open this step's task", Open);
            Add(lessonActions, "Check this step and continue", Check);
            panel.Controls.Add(lessonActions, 0, 4);
            var otherActions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
            Add(otherActions, "Delete this lesson's practice copy", DeleteCopy);
            CancelButton = Add(otherActions, "Close lesson", Close);
            panel.Controls.Add(otherActions, 0, 5);
            Controls.Add(panel);
            lessons.SelectedIndexChanged += delegate { DisplayStep(); };
            lessons.SelectedIndex = 0;
            Shown += delegate { lessons.Focus(); };
        }

        private static TextBox ReadBox(string label)
        {
            return new TextBox { AccessibleName = label, Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
        }

        private static Button Add(Control panel, string label, Action action)
        {
            var button = new Button { Text = label, AccessibleName = label, AutoSize = true };
            button.Click += delegate { action(); };
            panel.Controls.Add(button);
            return button;
        }

        private void DisplayStep()
        {
            int lesson = SelectedLesson;
            int at = steps[lesson];
            var items = Lessons[lesson];
            instructions.Text = at == items.Length ? (Loc.IsChinese ? "\u8bfe\u7a0b\u5b8c\u6210\u3002\u9009\u62e9\u53e6\u4e00\u9879\u5e26\u68c0\u67e5\u7684\u7ec3\u4e60\uff0c\u6216\u5220\u9664\u672c\u8bfe\u7684\u7ec3\u4e60\u526f\u672c\u3002" : "Lesson complete. Choose another practice lesson or delete this practice copy.") :
                (Loc.IsChinese ? "\u7b2c " + (at + 1) + " \u6b65\uff0c\u5171 " + items.Length + " \u6b65\u3002" + items[at].Text + "\r\n\r\n\u9884\u671f\u7ed3\u679c\uff1a" + items[at].Result : "Step " + (at + 1) + Loc.T(" of ") + items.Length + ". " + items[at].Text + "\r\n\r\nExpected result. " + items[at].Result);
            instructions.SelectionStart = 0;
            result.Text = "";
        }

        private void Report(string text)
        {
            result.Text = text;
            result.SelectionStart = 0;
            result.Focus();
        }

        private void ReadWholeLesson()
        {
            int lesson = SelectedLesson;
            if (lesson < 0) return;
            using (var view = new HelpForm(WholeLessonText(lesson),
                "SpeakTab - " + Names[lesson] + " practice lesson", "Whole practice lesson"))
                view.ShowDialog(this);
        }

        private static string WholeLessonText(int lesson)
        {
            var text = new StringBuilder();
            text.AppendLine(Names[lesson]);
            text.AppendLine();
            text.AppendLine("Read at your own pace. Closing this view returns to your current checked step without changing your practice work.");
            text.AppendLine();
            var items = Lessons[lesson];
            for (int index = 0; index < items.Length; index++)
            {
                text.AppendLine("Step " + (index + 1) + " of " + items.Length);
                text.AppendLine(items[index].Text);
                text.AppendLine();
                text.AppendLine("Expected result");
                text.AppendLine(items[index].Result);
                text.AppendLine();
            }
            return text.ToString();
        }

        private void Open()
        {
            int lesson = SelectedLesson;
            int at = steps[lesson];
            try
            {
                string task = at < Lessons[lesson].Length ? Lessons[lesson][at].Task : "";
                if (reader.OpenLessonTask(Names[lesson], task, !started[lesson])) started[lesson] = true;
            }
            catch (Exception ex) { Report("Could not open this practice task. " + ex.Message); }
        }

        private void Check()
        {
            int lesson = SelectedLesson;
            int at = steps[lesson];
            var items = Lessons[lesson];
            if (at == items.Length) { Report(Loc.IsChinese ? "\u672c\u8bfe\u5df2\u5b8c\u6210\u3002\u9009\u62e9\u53e6\u4e00\u9879\u5e26\u68c0\u67e5\u7684\u7ec3\u4e60\u3002" : "This lesson is complete. Choose another practice lesson."); return; }
            try
            {
                if (!started[lesson] || !reader.LessonCheck(Names[lesson], items[at].Check))
                {
                    string feedback = reader.LessonCheckFeedback(Names[lesson],items[at].Check);
                    Report((Loc.IsChinese ? "\u8fd9\u4e00\u6b65\u9700\u8981" + items[at].Result : "This step needs " + items[at].Result) +
                        (String.IsNullOrEmpty(feedback) ? "" : "\r\n\r\n" + feedback) +
                        (Loc.IsChinese ? "\r\n\r\n\u6309 Tab \u5230\u201c\u6253\u5f00\u672c\u6b65\u9aa4\u7684\u4efb\u52a1\u201d\uff0c\u6309\u7a7a\u683c\u952e\u56de\u5230\u7ec3\u4e60\u526f\u672c\u3002" : "\r\n\r\nTab to Open this step's task and press Space to return to the practice copy."));
                    return;
                }
                steps[lesson]++;
                DisplayStep();
                instructions.Focus();
            }
            catch (Exception ex) { Report("Could not check the step. " + ex.Message); }
        }

        private void DeleteCopy()
        {
            int lesson = SelectedLesson;
            if (MessageBox.Show(this, Loc.T("Delete the practice work for ") + Names[lesson] + Loc.T(" and reset this lesson? Files you saved or exported separately remain in their folders."), Loc.T("Delete lesson practice copy"), MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                if (!reader.DeleteLessonCopy(Names[lesson])) return;
                started[lesson] = false;
                steps[lesson] = 0;
                DisplayStep();
                Report("Practice copy deleted and lesson reset.");
            }
            catch (Exception ex) { Report("Could not delete the practice copy. " + ex.Message); }
        }
    }
}

