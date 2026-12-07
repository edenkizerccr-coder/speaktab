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
            AnnounceReaderStatus(Loc.IsChinese ? "音高标注：" + Loc.T(PitchLabels[(int)mode]) + "。"
                : Loc.T("Pitch labels. ") + PitchLabels[(int)mode] + ".");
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
            if(Loc.IsChinese)return ChineseScoreInformationDescription();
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
        private string ChineseScoreInformationDescription()
        {
            var text=new StringBuilder("乐谱信息，只读。\r\n\r\n");
            if(PositionCount()==0)return text+"请先打开读谱。Esc 关闭此窗。";
            string source=beatChart==null?sourceBox.Text:beatChart.SourceText??"";
            if(beatChart!=null){
                text.AppendLine("标题："+beatChart.Title+"。");
                text.AppendLine("所选声部："+(String.IsNullOrWhiteSpace(beatChart.SelectedPartName)?"未提供":beatChart.SelectedPartName)+"。");
                text.AppendLine(String.IsNullOrWhiteSpace(beatChart.OpeningKeySignature)?"调号：本读谱未提供。":"开头调号："+ChineseKeySignature(beatChart.OpeningKeySignature)+"。");
                int index=SelectedGlobalIndex();
                var step=beatChart.Beats[Math.Max(0,Math.Min(index,beatChart.Beats.Count-1))];
                if(!String.IsNullOrWhiteSpace(step.CurrentWrittenKeySignature))
                    text.AppendLine("当前位置书面调号："+ChineseKeySignature(step.CurrentWrittenKeySignature)+"。");
                text.AppendLine(step.WrittenMeterNumerator>0&&step.WrittenMeterDenominator>0?"当前位置拍号："+step.WrittenMeterNumerator+"/"+step.WrittenMeterDenominator+"。":"拍号：本读谱未提供。");
                if(!String.IsNullOrWhiteSpace(beatChart.PercussionSourceNotice))
                    text.AppendLine(LocalizedPercussionSourceNotice(beatChart.PercussionSourceNotice));
                if(!String.IsNullOrWhiteSpace(beatChart.PercussionDetailSummary))
                    text.AppendLine(LocalizedPercussionDetailSummary(beatChart.PercussionDetailSummary));
            }else{
                text.AppendLine("调号与拍号：文本读谱未确立为结构化元数据。请用 Ctrl+1 查原文。");
            }
            if(beatChart==null)
            {
                var capo=PositiveCapoLines(source).Take(4).ToArray();
                if(capo.Length>0)text.AppendLine("来源变调夹信息："+String.Join(" ",capo));
            }
            text.AppendLine();
            if(beatChart!=null) {
                if(IsFrettedPart())text.AppendLine(LocalizedImportedTuningDescription());
            } else {
                int[] notes;string error;
                text.AppendLine("读谱调弦设置（非来源调弦证明）："+tuningBox.Text+"。");
                if(TryGetTuning(out notes,out error))text.AppendLine("空弦音（高到低）："+String.Join("，",notes.Select(n=>ItalianMusicReadout.NoteName(n)).ToArray())+"。");
                else text.AppendLine(error);
                if(!String.IsNullOrWhiteSpace(textTuningNotice))text.AppendLine(textTuningNotice);
            }
            text.AppendLine(LocalizedTempoDescription());
            text.AppendLine("仅显示可得的来源事实。较旧的已保存读谱可能需要重新打开原谱才能恢复缺失信息。Esc 返回不变的乐谱位置；Ctrl+2 回到乐谱。");
            return text.ToString();
        }
        private static string LocalizedPercussionSourceNotice(string notice)
        {
            if(Loc.IsChinese){
                if(notice=="Possible right/left hand or sticking text was found in readable MusicXML fields; inspect the affected beats and source text.")
                    return "可读的 MusicXML 字段中可能有左右手或粘贴文本；请查相关拍与源文本。";
                if(notice=="No right/left sticking labels were found in readable MusicXML note or text fields.")
                    return "可读 MusicXML 音符或文本字段中未找到左右手标记。";
                return notice;
            }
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
            if(Loc.IsChinese){
                if(!summary.StartsWith(heading,StringComparison.Ordinal))return summary;
                string zhBody=summary.Substring(heading.Length);
                bool zhPeriod=zhBody.EndsWith(".",StringComparison.Ordinal);
                if(zhPeriod)zhBody=zhBody.Substring(0,zhBody.Length-1);
                var zhSections=zhBody.Split(new[]{"; "},StringSplitOptions.None);
                for(int i=0;i<zhSections.Length;i++)
                {
                    string section=zhSections[i];
                    if(section.StartsWith("played labels ",StringComparison.Ordinal))
                    {
                        string labels=ItalianMusicReadout.PitchLabel(section.Substring("played labels ".Length))
                            .Replace(" (source label Hit)","（来源标记 Hit）");
                        labels=Regex.Replace(labels, @", and (\d+) more$",m=>"，另有"+m.Groups[1].Value+"个");
                        zhSections[i]="演奏标记："+labels;
                    }
                    else if(section.StartsWith("tuplets ",StringComparison.Ordinal))
                    {
                        string ratios=Regex.Replace(section.Substring("tuplets ".Length),@"(\d+) notes in the time of (\d+)",m=>m.Groups[1].Value+"个音符占"+m.Groups[2].Value+"个时值");
                        zhSections[i]="连音组："+ratios;
                    }
                    else if(section.StartsWith("markings ",StringComparison.Ordinal))
                    {
                        string[] marks=section.Substring("markings ".Length).Split(new[]{", "},StringSplitOptions.None);
                        for(int j=0;j<marks.Length;j++)
                        {
                            if(marks[j]=="strong accents")marks[j]="强重音";
                            else if(marks[j]=="accents")marks[j]="重音";
                            else if(marks[j]=="staccato")marks[j]="断音";
                            else if(marks[j]=="tenuto")marks[j]="保持音";
                            else if(marks[j]=="fermatas")marks[j]="延长记号";
                            else if(marks[j]=="rolls")marks[j]="滚奏";
                        }
                        zhSections[i]="记号："+String.Join("，",marks);
                    }
                    else if(section=="written repeat barlines")
                        zhSections[i]="书面反复小节线";
                    else
                    {
                        Match ending=Regex.Match(section,@"^alternate endings for pass(?:es)? (\d+(?:, \d+)*)$");
                        if(ending.Success)
                            zhSections[i]="替代结尾（第"+ending.Groups[1].Value.Replace(", ","、")+"遍）";
                    }
                }
                return "书面打击乐清单："+String.Join("；",zhSections)+(zhPeriod?"。":String.Empty);
            }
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
            if(Loc.IsChinese){
                var zhPrefixes=new[] {
                    new[]{"Selected part: ","所选声部："},
                    new[]{"Tuning before capo, strings 1 to ","变调夹前调弦，第1至"},
                    new[]{"Open-string tuning, strings 1 to ","空弦调弦，第1至"},
                    new[]{"Stored open-string pitches, strings 1 to ","已存空弦音高，第1至"},
                    new[]{"The score does not supply string tuning.","乐谱未提供弦调弦。"},
                    new[]{"Any suggested strings and frets are estimated from the note pitches.","建议的弦与品据音高估计。"},
                    new[]{"No source string tuning applies to this selected part.","所选声部不适用来源弦调弦。"},
                    new[]{"User-provided tuning note, not supplied by the score: ","用户提供的调弦说明（非乐谱提供）："}
                };
                var zhLines=english.Replace("\r\n","\n").Split('\n');
                for(int i=0;i<zhLines.Length;i++)
                    for(int p=0;p<zhPrefixes.Length;p++)
                    {
                        var pair=zhPrefixes[p];
                        if(zhLines[i].StartsWith(pair[0],StringComparison.Ordinal))
                        {
                            zhLines[i]=pair[1]+zhLines[i].Substring(pair[0].Length);
                            if(p>=1&&p<=3){
                                zhLines[i]=Regex.Replace(zhLines[i],@"^(.*?)(\d+): ",m=>m.Groups[1].Value+m.Groups[2].Value+"弦：");
                                zhLines[i]=ItalianMusicReadout.PitchLabel(zhLines[i]);
                            }
                            break;
                        }
                    }
                return String.Join("\r\n",zhLines);
            }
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
            if(Loc.IsChinese){
                bool zhTimed=beatChart!=null&&beatChart.Beats.Count>0&&beatChart.Beats.All(b=>b.PlaybackQuarter>=0);
                var zhTempos=beatChart==null?new PlaybackTempo[0]:beatChart.PlaybackTempos.Where(t=>t.Bpm>0).OrderBy(t=>t.Quarter).ToArray();
                double zhQuarter=CurrentPlaybackQuarter(),zhBpm=practiceBpm;bool zhSupplied=false;
                if(zhTimed)foreach(var tempo in zhTempos){if(tempo.Quarter>zhQuarter)break;zhBpm=tempo.Bpm;zhSupplied=true;}
                Func<double,string> zhNumber=n=>n.ToString("0.##",CultureInfo.InvariantCulture);
                return (zhSupplied?"当前位置书面速度："+zhNumber(zhBpm)+" BPM。练习 BPM 不覆盖乐谱速度；用播放速度调整本谱，后续书面速度变化保留。"
                    :"当前位置练习速度："+practiceBpm+" BPM。此处无书面速度。")+
                    "当前有效速度（播放速度 "+playbackSpeed+"%）："+zhNumber(zhBpm*playbackSpeed/100.0)+" BPM。"+
                    (zhTimed?"书面音距与休止保留。":"时值为练习估计，非核实歌曲节奏。");
            }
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
            using(var dialog=new HelpForm(ScoreInformationDescription(),Loc.IsChinese?"SpeakTab - 乐谱信息":AppLocale.Text("music.info.dialog.title", "SpeakTab - Score information"),Loc.IsChinese?"乐谱信息":AppLocale.Text("music.info.dialog.accessible", "Score information")))dialog.ShowDialog(this);
        }
    }
}
