using System;
using System.Globalization;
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
                return ItalianMusicReadout.PitchLabel(StaffNotation.WrittenPitch(note, includeSounding));
            if (pitchLabelMode == PitchLabelMode.Sounding) return ItalianMusicReadout.PitchLabel(MusicReadingHelp.Note(note.Midi));
            bool guitar = note.MidiProgram >= 24 && note.MidiProgram <= 39 ||
                (beatChart != null && UsesGuitarStaffOctave());
            return guitar ? GuitarStaffPitch(note.Midi, note) : ItalianMusicReadout.PitchLabel(StaffNotation.WrittenPitch(note, includeSounding));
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
            return ItalianMusicReadout.PitchLabel(note != null && note.WrittenMidi == midi + 12
                ? StaffNotation.WrittenPitch(note) : MusicReadingHelp.Note(midi + 12));
        }

        private string ReadingStringPitch(int midi, PlaybackNote note = null)
        {
            return pitchLabelMode == PitchLabelMode.GuitarStaff && UsesGuitarStaffOctave()
                ? GuitarStaffPitch(midi, note) : ItalianMusicReadout.PitchLabel(MusicReadingHelp.Note(midi));
        }

        private void SetPitchLabels(PitchLabelMode mode)
        {
            if (pitchLabelMode == mode) return;
            int selected = SelectedGlobalIndex();
            pitchLabelMode = mode;
            SavePracticePreferences();
            if (HasReading()) RebuildMeasureChoices(selected);
            AnnounceReaderStatus(Loc.T("Pitch labels. ") + PitchLabels[(int)mode] + ".");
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
                    Loc.T("Staff and voice labels on.") : Loc.T("Staff and voice labels off."));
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
            AnnounceReaderStatus(recall ? Loc.T("Pitch-only reading on. Press Tab for note details.") :
                Loc.T("Pitch-only reading off. SpeakTab reading restored."));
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
            AnnounceReaderStatus(index < lines.Length ? lines[index] : String.Format(Loc.T("No attribute on line {0}."), index + 1));
            return true;
        }

        private string ScoreInformationDescription()
        {
            var text=new StringBuilder(AppLocale.Text("music.info.heading", "Score information, read only.\r\n\r\n"));
            if(PositionCount()==0)return text+AppLocale.Text("music.info.open.first", "Open a reading first. Escape closes this window.");
            string source=beatChart==null?sourceBox.Text:beatChart.SourceText??"";
            if(beatChart!=null){
                text.AppendLine(AppLocale.Text("music.info.title", "Title: ")+beatChart.Title+".");
                text.AppendLine(AppLocale.Text("music.info.selected.part", "Selected part: ")+(String.IsNullOrWhiteSpace(beatChart.SelectedPartName)?AppLocale.Text("music.info.not.supplied", "Not supplied"):beatChart.SelectedPartName)+".");
                text.AppendLine(String.IsNullOrWhiteSpace(beatChart.OpeningKeySignature)?AppLocale.Text("music.info.key.not.supplied", "Key signature: not supplied by this reading."):AppLocale.Text("music.info.opening.key", "Opening key signature: ")+ItalianMusicReadout.KeySignature(beatChart.OpeningKeySignature)+".");
                int index=SelectedGlobalIndex();
                var step=beatChart.Beats[Math.Max(0,Math.Min(index,beatChart.Beats.Count-1))];
                if(!String.IsNullOrWhiteSpace(step.CurrentWrittenKeySignature))
                    text.AppendLine(AppLocale.Text("music.info.written.key", "Written key signature at the selected position: ")+ItalianMusicReadout.KeySignature(step.CurrentWrittenKeySignature)+".");
                text.AppendLine(step.WrittenMeterNumerator>0&&step.WrittenMeterDenominator>0?AppLocale.Text("music.info.time.signature", "Time signature at the selected position: ")+step.WrittenMeterNumerator+"/"+step.WrittenMeterDenominator+".":AppLocale.Text("music.info.time.not.supplied", "Time signature: not supplied by this reading."));
                if(!String.IsNullOrWhiteSpace(beatChart.PercussionSourceNotice))
                    text.AppendLine(LocalizedPercussionSourceNotice(beatChart.PercussionSourceNotice));
                if(!String.IsNullOrWhiteSpace(beatChart.PercussionDetailSummary))
                    text.AppendLine(LocalizedPercussionDetailSummary(beatChart.PercussionDetailSummary));
            }else{
                text.AppendLine(AppLocale.Text("music.info.text.metadata", "Key and time signature: not established as structured metadata in this text reading. Check the original source with Ctrl+1."));
            }
            if(beatChart==null)
            {
                var capo=PositiveCapoLines(source).Take(4).ToArray();
                if(capo.Length>0)text.AppendLine(AppLocale.Text("music.info.source.capo", "Source capo information: ")+String.Join(" ",capo));
            }
            text.AppendLine();
            if(beatChart!=null) {
                if(IsFrettedPart())text.AppendLine(LocalizedImportedTuningDescription());
            } else {
                int[] notes;string error;
                text.AppendLine(AppLocale.Text("music.info.reader.tuning", "Reader tuning setting (not proof of source tuning): ")+tuningBox.Text+".");
                if(TryGetTuning(out notes,out error))text.AppendLine(AppLocale.Text("music.info.open.strings", "Open strings, high to low: ")+String.Join(", ",notes.Select(n=>ItalianMusicReadout.NoteName(n)).ToArray())+".");
                else text.AppendLine(error);
                if(!String.IsNullOrWhiteSpace(textTuningNotice))text.AppendLine(textTuningNotice);
            }
            text.AppendLine(LocalizedTempoDescription());
            text.AppendLine(AppLocale.Text("music.info.facts.limit", "Only available source facts are shown. Older saved readings may need their original score reopened to recover missing information. Escape returns to your unchanged score position; Ctrl+2 focuses the score."));
            return text.ToString();
        }
        private static string LocalizedPercussionSourceNotice(string notice)
        {
            if(AppLocale.Language!="it-IT")return notice;
            if(notice=="Possible right/left hand or sticking text was found in readable MusicXML fields; inspect the affected beats and source text.")
                return AppLocale.Text("music.info.percussion.sticking.possible",notice);
            if(notice=="No right/left sticking labels were found in readable MusicXML note or text fields.")
                return AppLocale.Text("music.info.percussion.sticking.none",notice);
            return notice;
        }
        private static string LocalizedPercussionDetailSummary(string summary)
        {
            const string heading="Written percussion inventory: ";
            if(AppLocale.Language!="it-IT"||!summary.StartsWith(heading,StringComparison.Ordinal))return summary;
            string body=summary.Substring(heading.Length);
            bool period=body.EndsWith(".",StringComparison.Ordinal);
            if(period)body=body.Substring(0,body.Length-1);
            var sections=body.Split(new[]{"; "},StringSplitOptions.None);
            for(int i=0;i<sections.Length;i++)
            {
                string section=sections[i];
                if(section.StartsWith("played labels ",StringComparison.Ordinal))
                {
                    string labels=section.Substring("played labels ".Length)
                        .Replace(" (source label Hit)",AppLocale.Text("music.info.percussion.source.hit"," (source label Hit)"));
                    labels=Regex.Replace(labels, @", and (\d+) more$",m=>
                        String.Format(AppLocale.Text("music.info.percussion.and.more",", and {0} more"),m.Groups[1].Value));
                    sections[i]=AppLocale.Text("music.info.percussion.played.labels","played labels ")+labels;
                }
                else if(section.StartsWith("tuplets ",StringComparison.Ordinal))
                {
                    string ratios=Regex.Replace(section.Substring("tuplets ".Length),@"(\d+) notes in the time of (\d+)",m=>
                        String.Format(AppLocale.Text("music.info.percussion.tuplet.ratio","{0} notes in the time of {1}"),m.Groups[1].Value,m.Groups[2].Value));
                    sections[i]=AppLocale.Text("music.info.percussion.tuplets","tuplets ")+ratios;
                }
                else if(section.StartsWith("markings ",StringComparison.Ordinal))
                {
                    string[] marks=section.Substring("markings ".Length).Split(new[]{", "},StringSplitOptions.None);
                    for(int j=0;j<marks.Length;j++)
                    {
                        string key=marks[j]=="strong accents"?"music.info.percussion.mark.strong.accents":
                            "music.info.percussion.mark."+marks[j];
                        marks[j]=AppLocale.Text(key,marks[j]);
                    }
                    sections[i]=AppLocale.Text("music.info.percussion.markings","markings ")+String.Join(", ",marks);
                }
                else if(section=="written repeat barlines")
                    sections[i]=AppLocale.Text("music.info.percussion.repeats",section);
                else
                {
                    Match ending=Regex.Match(section,@"^alternate endings for pass(?:es)? (\d+(?:, \d+)*)$");
                    if(ending.Success)
                        sections[i]=String.Format(AppLocale.Text("music.info.percussion.endings","alternate endings for passes {0}"),ending.Groups[1].Value);
                }
            }
            return AppLocale.Text("music.info.percussion.inventory",heading)+String.Join("; ",sections)+(period?".":String.Empty);
        }
        private string LocalizedImportedTuningDescription()
        {
            string english=ImportedTuningDescription();
            if(AppLocale.Language!="it-IT"&&!AppLocale.UseSolfege)return english;
            // Only fixed app-generated prefixes are translated. Source tuning,
            // capo lines and user-provided notes remain exactly as supplied.
            var prefixes=new[] {
                new[]{"Selected part: ",AppLocale.Text("music.info.selected.part", "Selected part: ")},
                new[]{"Tuning before capo, strings 1 to ",AppLocale.Text("music.info.tuning.before.capo", "Tuning before capo, strings 1 to ")},
                new[]{"Open-string tuning, strings 1 to ",AppLocale.Text("music.info.tuning.open", "Open-string tuning, strings 1 to ")},
                new[]{"Stored open-string pitches, strings 1 to ",AppLocale.Text("music.info.tuning.stored", "Stored open-string pitches, strings 1 to ")},
                new[]{"The score does not supply string tuning.",AppLocale.Text("music.info.tuning.unknown", "The score does not supply string tuning.")},
                new[]{"Any suggested strings and frets are estimated from the note pitches.",AppLocale.Text("music.info.tuning.estimated", "Any suggested strings and frets are estimated from the note pitches.")},
                new[]{"No source string tuning applies to this selected part.",AppLocale.Text("music.info.tuning.not.applicable", "No source string tuning applies to this selected part.")},
                new[]{"User-provided tuning note, not supplied by the score: ",AppLocale.Text("music.info.tuning.user.note", "User-provided tuning note, not supplied by the score: ")}
            };
            var lines=english.Replace("\r\n","\n").Split('\n');
            for(int i=0;i<lines.Length;i++)
                for(int p=0;p<prefixes.Length;p++)
                {
                    var pair=prefixes[p];
                    if(lines[i].StartsWith(pair[0],StringComparison.Ordinal))
                    {
                        lines[i]=pair[1]+lines[i].Substring(pair[0].Length);
                        if(p>=1&&p<=3)lines[i]=ItalianMusicReadout.PitchLabel(lines[i]);
                        break;
                    }
                }
            return String.Join("\r\n",lines);
        }
        private string LocalizedTempoDescription()
        {
            if(AppLocale.Language!="it-IT")return PlaybackTempoDescription.Describe(beatChart,playbackSpeed,practiceBpm,CurrentPlaybackQuarter());
            bool timed=beatChart!=null&&beatChart.Beats.Count>0&&beatChart.Beats.All(b=>b.PlaybackQuarter>=0);
            var tempos=beatChart==null?new PlaybackTempo[0]:beatChart.PlaybackTempos.Where(t=>t.Bpm>0).OrderBy(t=>t.Quarter).ToArray();
            double quarter=CurrentPlaybackQuarter(),bpm=practiceBpm;bool supplied=false;
            if(timed)foreach(var tempo in tempos){if(tempo.Quarter>quarter)break;bpm=tempo.Bpm;supplied=true;}
            Func<double,string> number=n=>n.ToString("0.##",CultureInfo.InvariantCulture);
            return (supplied?AppLocale.Text("music.info.tempo.written", "Written tempo at the selected position: ")+number(bpm)+AppLocale.Text("music.info.tempo.written.explain", " BPM. Practice BPM does not override supplied score tempo. Use Playback speed to slow or speed this score; later written tempo changes are retained. "):
                AppLocale.Text("music.info.tempo.practice", "Practice tempo at the selected position: ")+practiceBpm+AppLocale.Text("music.info.tempo.practice.explain", " BPM. No written tempo applies here. "))+
                AppLocale.Text("music.info.tempo.effective", "Effective tempo at ")+playbackSpeed+AppLocale.Text("music.info.tempo.percent", " percent playback speed: ")+number(bpm*playbackSpeed/100.0)+" BPM. "+
                (timed?AppLocale.Text("music.info.tempo.timed", "Written note spacing and rests are retained."):AppLocale.Text("music.info.tempo.estimated", "Timing is a practice estimate, not verified song rhythm."));
        }
        private void ShowScoreInformation()
        {
            using(var dialog=new HelpForm(ScoreInformationDescription(),AppLocale.Text("music.info.dialog.title", "SpeakTab - Score information"),AppLocale.Text("music.info.dialog.accessible", "Score information")))dialog.ShowDialog(this);
        }
    }
}
