using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader
{
    public partial class ReaderForm
    {
        private bool recallStyleNavigation;
        private bool showStaffAndVoiceLabels;
        private enum PitchLabelMode { AsSupplied, Sounding, GuitarStaff }
        private PitchLabelMode pitchLabelMode;

        private static readonly string[] PitchLabels = {
            "As supplied", "Sounding pitch", "Guitar staff octave"
        };

        private string ReadingPitch(PlaybackNote note, bool includeSounding = false)
        {
            if (note.IsPercussion || pitchLabelMode == PitchLabelMode.AsSupplied)
                return StaffNotation.WrittenPitch(note, includeSounding);
            if (pitchLabelMode == PitchLabelMode.Sounding) return MusicReadingHelp.Note(note.Midi);
            bool guitar = note.MidiProgram >= 24 && note.MidiProgram <= 39 ||
                (beatChart != null && UsesGuitarStaffOctave());
            return guitar ? GuitarStaffPitch(note.Midi, note) : StaffNotation.WrittenPitch(note, includeSounding);
        }

        private bool UsesGuitarStaffOctave()
        {
            if (beatChart == null) return true;
            string instrument = StaffNotation.DisplayInstrument(beatChart);
            if (instrument.IndexOf("ukulele", StringComparison.OrdinalIgnoreCase) >= 0 ||
                instrument.IndexOf("mandolin", StringComparison.OrdinalIgnoreCase) >= 0) return false;
            return instrument == "Guitar" ||
                instrument.IndexOf("guitar", StringComparison.OrdinalIgnoreCase) >= 0 ||
                beatChart.SourceStringCount == 4 && instrument.IndexOf("bass", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string GuitarStaffPitch(int midi, PlaybackNote note)
        {
            return note != null && note.WrittenMidi == midi + 12
                ? StaffNotation.WrittenPitch(note) : MusicReadingHelp.Note(midi + 12);
        }

        private string ReadingStringPitch(int midi, PlaybackNote note = null)
        {
            return pitchLabelMode == PitchLabelMode.GuitarStaff && UsesGuitarStaffOctave()
                ? GuitarStaffPitch(midi, note) : MusicReadingHelp.Note(midi);
        }

        private void SetPitchLabels(PitchLabelMode mode)
        {
            if (pitchLabelMode == mode) return;
            int selected = SelectedGlobalIndex();
            pitchLabelMode = mode;
            SavePracticePreferences();
            if (HasReading()) RebuildMeasureChoices(selected);
            AnnounceReaderStatus("Pitch labels. " + PitchLabels[(int)mode] + ".");
        }

        private void AddReadingAreaNavigation(ToolStripMenuItem navigate)
        {
            var style = NewMenuItem("Pitch-only reading (&7)", Keys.None,
                delegate { SetNavigationStyle(!recallStyleNavigation); });
            navigate.DropDownOpening += delegate { style.Checked = recallStyleNavigation; };
            navigate.DropDownItems.Add(style);
            var staffLabels = NewMenuItem("Show staff and voice labels (&8)", Keys.None, delegate
            {
                int selected = SelectedGlobalIndex();
                bool showDetails = detailBox.Focused && explicitFullBeatDetails;
                showStaffAndVoiceLabels = !showStaffAndVoiceLabels;
                RefreshPianoStaffMenu();
                SavePracticePreferences();
                if (HasReading())
                {
                    RebuildMeasureChoices(selected);
                    if (showDetails) FocusFullBeatDescription();
                }
                AnnounceReaderStatus(showStaffAndVoiceLabels ?
                    "Staff and voice labels on." : "Staff and voice labels off.");
            });
            navigate.DropDownOpening += delegate { staffLabels.Checked = showStaffAndVoiceLabels; };
            navigate.DropDownItems.Add(staffLabels);
            var labels = new ToolStripMenuItem("Pitch labels (&9)");
            for (int i = 0; i < PitchLabels.Length; i++)
            {
                var mode = (PitchLabelMode)i;
                var option = NewMenuItem(PitchLabels[i] + " (&" + (i + 1) + ")", Keys.None,
                    delegate { SetPitchLabels(mode); });
                labels.DropDownItems.Add(option);
            }
            labels.DropDownOpening += delegate
            {
                for (int i = 0; i < labels.DropDownItems.Count; i++)
                    ((ToolStripMenuItem)labels.DropDownItems[i]).Checked = i == (int)pitchLabelMode;
            };
            navigate.DropDownItems.Add(labels);
            navigate.DropDownItems.Add(NewMenuItem("Skip Beat attributes", Keys.None, delegate
            {
                if (musicalPartSelector.CanSelect) musicalPartSelector.Focus();
                else if (HasReading()) FocusScore();
            }));
        }

        private void SetNavigationStyle(bool recall)
        {
            if (recallStyleNavigation != recall)
            {
                int selected = SelectedGlobalIndex();
                recallStyleNavigation = recall;
                SavePracticePreferences();
                if (HasReading()) RebuildMeasureChoices(selected);
            }
            AnnounceReaderStatus(recall ? "Pitch-only reading on. Press Tab for note details." :
                "Pitch-only reading off. SpeakTab reading restored.");
        }

        private bool TryMoveReadingTab(Keys keyData)
        {
            if (HasReading())
            {
                if (keyData == Keys.Tab && eventList.Focused)
                {
                    FocusFullBeatDescription();
                    return true;
                }
                if (keyData == Keys.Tab && detailBox.Focused && musicalPartSelector.CanSelect)
                {
                    musicalPartSelector.Focus();
                    return true;
                }
                if (detailBox.Focused &&
                    (keyData == (Keys.Shift | Keys.Tab) || keyData == Keys.Tab))
                {
                    FocusScore();
                    return true;
                }
            }
            return false;
        }

        private bool TryReadBeatAttribute(Keys keyData)
        {
            Keys digit = keyData & Keys.KeyCode;
            if (!recallStyleNavigation || !detailBox.Focused || !explicitFullBeatDetails || (keyData & Keys.Modifiers) != Keys.Control ||
                digit < Keys.D1 || digit > Keys.D9) return false;

            int index = digit - Keys.D1;
            var lines = detailBox.Text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            AnnounceReaderStatus(index < lines.Length ? lines[index] : "No attribute on line " + (index + 1) + ".");
            return true;
        }

        private string ScoreInformationDescription()
        {
            var text=new StringBuilder("Score information, read only.\r\n\r\n");
            if(PositionCount()==0)return text+"Open a reading first. Escape closes this window.";
            string source=beatChart==null?sourceBox.Text:beatChart.SourceText??"";
            if(beatChart!=null){
                text.AppendLine("Title: "+beatChart.Title+".");
                text.AppendLine("Selected part: "+(String.IsNullOrWhiteSpace(beatChart.SelectedPartName)?"Not supplied":beatChart.SelectedPartName)+".");
                text.AppendLine(String.IsNullOrWhiteSpace(beatChart.OpeningKeySignature)?"Key signature: not supplied by this reading.":"Opening key signature: "+beatChart.OpeningKeySignature+".");
                int index=SelectedGlobalIndex();
                var step=beatChart.Beats[Math.Max(0,Math.Min(index,beatChart.Beats.Count-1))];
                if(!String.IsNullOrWhiteSpace(step.CurrentWrittenKeySignature))
                    text.AppendLine("Written key signature at the selected position: "+step.CurrentWrittenKeySignature+".");
                text.AppendLine(step.WrittenMeterNumerator>0&&step.WrittenMeterDenominator>0?"Time signature at the selected position: "+step.WrittenMeterNumerator+"/"+step.WrittenMeterDenominator+".":"Time signature: not supplied by this reading.");
                if(!String.IsNullOrWhiteSpace(beatChart.PercussionSourceNotice))
                    text.AppendLine(beatChart.PercussionSourceNotice);
                if(!String.IsNullOrWhiteSpace(beatChart.PercussionDetailSummary))
                    text.AppendLine(beatChart.PercussionDetailSummary);
            }else{
                text.AppendLine("Key and time signature: not established as structured metadata in this text reading. Check the original source with Ctrl+1.");
            }
            if(beatChart==null)
            {
                var capo=PositiveCapoLines(source).Take(4).ToArray();
                if(capo.Length>0)text.AppendLine("Source capo information: "+String.Join(" ",capo));
            }
            text.AppendLine();
            if(beatChart!=null) {
                if(IsFrettedPart())text.AppendLine(ImportedTuningDescription());
            } else {
                int[] notes;string error;
                text.AppendLine("Reader tuning setting (not proof of source tuning): "+tuningBox.Text+".");
                if(TryGetTuning(out notes,out error))text.AppendLine("Open strings, high to low: "+String.Join(", ",notes.Select(n=>NoteName(n)).ToArray())+".");
                else text.AppendLine(error);
                if(!String.IsNullOrWhiteSpace(textTuningNotice))text.AppendLine(textTuningNotice);
            }
            text.AppendLine(PlaybackTempoDescription.Describe(beatChart,playbackSpeed,practiceBpm,CurrentPlaybackQuarter()));
            text.AppendLine("Only available source facts are shown. Older saved readings may need their original score reopened to recover missing information. Escape returns to your unchanged score position; Ctrl+2 focuses the score.");
            return text.ToString();
        }
        private void ShowScoreInformation()
        {
            using(var dialog=new HelpForm(ScoreInformationDescription(),"SpeakTab - Score information","Score information"))dialog.ShowDialog(this);
        }
    }
}
