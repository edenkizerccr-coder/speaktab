using System.Linq;
using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Windows.Forms;
using System.Drawing;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;
namespace AccessibleGuitarTabReader
{
    public sealed partial class ReaderForm
    {
        private string practiceStorageOverride;
        private int loopStart=-1,loopEnd=-1;
        private bool loopEnabled,countInEnabled,conciseReading,compactReading;
        private ToolStripMenuItem compactReadingMenu;
        private bool usePlaybackDefaults;
        private int defaultPlaybackSpeed = 100, defaultPracticeBpm = 90;
        private bool defaultPracticeStrum = true, defaultEnhancedGuitarSound;
        private string PracticeFolder { get { return practiceStorageOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AccessibleGuitarTabReader","Practice"); } }
        private string StatePath()
        {
            if(String.IsNullOrWhiteSpace(currentPath)||!File.Exists(currentPath)) return null;
            return PracticeStatePath(currentPath, beatChart==null ? "text" : beatChart.SelectedPartName);
        }
        private string PracticeStatePath(string source, string part)
        {
            using(var sha=SHA256.Create()) return Path.Combine(PracticeFolder,BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(Path.GetFullPath(source).ToUpperInvariant()+"|"+part))).Replace("-","")+".xml");
        }
        private XmlDocument ReadState()
        {
            var xml=new XmlDocument();xml.XmlResolver=null;xml.LoadXml("<practice />");
            string path=StatePath();if(path!=null && File.Exists(path)) { using(var reader=XmlReader.Create(path,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null}))xml.Load(reader); }
            return xml;
        }
        private void WriteState(XmlDocument xml,string path)
        {
            Directory.CreateDirectory(PracticeFolder);string temp=path+".tmp";xml.Save(temp);
            if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
        }
        private string Fingerprint() { var f=new FileInfo(currentPath);if(String.Equals(f.Extension,".txt",StringComparison.OrdinalIgnoreCase)){string text=File.ReadAllText(currentPath);if(text.StartsWith(SavedReadingStore.Header,StringComparison.Ordinal))return "saved:"+SavedReadingStore.MusicFingerprint(text)+":"+PositionCount()+":"+(beatChart==null?"text":beatChart.SelectedPartName);}return f.Length+":"+f.LastWriteTimeUtc.Ticks+":"+PositionCount()+":"+(beatChart==null ? "text" : beatChart.SelectedPartName); }
        private void SavePracticePosition()
        {
            try {
                string path=StatePath();if(path==null||PositionCount()==0||sourceBox.Modified)return;
                var xml=ReadState();var root=xml.DocumentElement;
                if(root.GetAttribute("source")!=Fingerprint())root.RemoveAll();
                root.SetAttribute("source",Fingerprint());root.SetAttribute("position",Math.Max(0,SelectedGlobalIndex()).ToString());
                root.SetAttribute("speed",playbackSpeed.ToString());root.SetAttribute("bpm",practiceBpm.ToString());root.SetAttribute("strum",practiceStrum.ToString());
                root.SetAttribute("nashville", nashvilleChoice.ToString(CultureInfo.InvariantCulture));
                int capoOverrideValue = beatChart != null ? beatChart.CapoOverride : capoOverride;
                if (capoOverrideValue >= 0) root.SetAttribute("capo", capoOverrideValue.ToString(CultureInfo.InvariantCulture));
                else root.RemoveAttribute("capo");
                WriteState(xml,path);
            } catch(Exception ex) { statusBox.Text=Loc.T("Could not save practice position: ")+ex.Message; }
        }
        private void RestorePracticePosition()
        {
            practiceNoteCursor=-1;practiceNoteCursorSource=String.Empty;
            nashvilleChoice=0;
            gradualSpeed.Disable();gradualSpeedNotice="";
            loopEnabled=false;loopStart=-1;loopEnd=-1;
            if (usePlaybackDefaults) ApplyPracticePlaybackDefaults();
            try {
                if(StatePath()==null)return;var root=ReadState().DocumentElement;
                if(root.GetAttribute("source")!=Fingerprint())return;
                int value;bool flag;
                if(Int32.TryParse(root.GetAttribute("speed"),out value))playbackSpeed=Math.Max(25,Math.Min(200,value));
                if(Int32.TryParse(root.GetAttribute("bpm"),out value))practiceBpm=Math.Max(30,Math.Min(240,value));
                if(Boolean.TryParse(root.GetAttribute("strum"),out flag))practiceStrum=flag;
                if(Int32.TryParse(root.GetAttribute("nashville"),out value) && value>=0 &&
                    value<NashvilleChoices().Length) nashvilleChoice=value;
                if(nashvilleChoice>0)RebuildMeasureChoices(Math.Max(0,SelectedGlobalIndex()));
                if(Int32.TryParse(root.GetAttribute("capo"),out value)&&value>=0&&value<=12)ApplyPlaybackCapo(value,false);
                if(Int32.TryParse(root.GetAttribute("position"),out value)&&value>=0&&value<PositionCount()) { value=NavigationStart(value);GoToGlobalPosition(value,false);statusBox.Text=(String.IsNullOrWhiteSpace(lastImportProblem) ? "" : lastImportProblem+" ")+Loc.T("Restored saved practice position. ")+ShortPositionForDisplay(value); }
            } catch(Exception ex) { statusBox.Text=Loc.T("Saved practice position unavailable: ")+ex.Message; }
        }
        private void LoadPracticePreferences()
        {
            ApplyReaderSoundFontPreference(String.Empty);
            showStaffAndVoiceLabels = false;
            try {string path=Path.Combine(PracticeFolder,"preferences.txt");if(File.Exists(path)){string text=File.ReadAllText(path);conciseReading=text.Contains("concise=True");compactReading=text.Contains("compact=True");countInEnabled=text.Contains("countIn=True");skipEmptyMeasures=!text.Contains("skipEmpty=False");followPlayback=!text.Contains("followPlayback=False");
                previewNavigation=text.Contains("previewNavigation=True");
                originalAcousticGuitar=text.Contains("originalAcousticGuitar=True");
                recallStyleNavigation=text.Contains("recallStyleNavigation=True");
                showStaffAndVoiceLabels=text.Contains("showStaffAndVoiceLabels=True");
                var labels = File.ReadLines(path).FirstOrDefault(line => line.StartsWith("pitchLabels=", StringComparison.Ordinal));
                PitchLabelMode mode;
                if (labels != null && Enum.TryParse(labels.Substring("pitchLabels=".Length), out mode) &&
                    Enum.IsDefined(typeof(PitchLabelMode), mode)) pitchLabelMode = mode;
                string font=File.ReadLines(path).FirstOrDefault(line=>line.StartsWith("soundFont=",StringComparison.Ordinal));
                if(font!=null)ApplyReaderSoundFontPreference(font.Substring("soundFont=".Length));
                var speed = PreferenceValue(text, "defaultPlaybackSpeed");
                int number;
                if (Int32.TryParse(speed, out number))
                {
                    usePlaybackDefaults = true;
                    defaultPlaybackSpeed = Math.Max(25, Math.Min(200, number));
                    if (Int32.TryParse(PreferenceValue(text, "defaultPracticeBpm"), out number))
                        defaultPracticeBpm = Math.Max(30, Math.Min(240, number));
                    bool enabled;
                    if (Boolean.TryParse(PreferenceValue(text, "defaultPracticeStrum"), out enabled))
                        defaultPracticeStrum = enabled;
                    if (Boolean.TryParse(PreferenceValue(text, "defaultEnhancedGuitarSound"), out enabled))
                        defaultEnhancedGuitarSound = enabled;
                    ApplyPracticePlaybackDefaults();
                }
            }}catch(IOException){}
            RefreshPianoStaffMenu();
        }
        private static string PreferenceValue(string text, string name)
        {
            string prefix = name + "=";
            string line = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault(entry => entry.StartsWith(prefix, StringComparison.Ordinal));
            return line == null ? null : line.Substring(prefix.Length);
        }

        private void ApplyPracticePlaybackDefaults()
        {
            playbackSpeed = defaultPlaybackSpeed;
            practiceBpm = defaultPracticeBpm;
            practiceStrum = defaultPracticeStrum;
            enhancedGuitarSound = defaultEnhancedGuitarSound;
            audio.EnhancedGuitarSound = enhancedGuitarSound;
        }

        private void ShowPracticePlaybackDefaults()
        {
            using (var dialog = new PlaybackSettingsForm(defaultPlaybackSpeed, defaultPracticeBpm,
                defaultPracticeStrum, null, 0, defaultEnhancedGuitarSound, true))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                defaultPlaybackSpeed = dialog.Speed;
                defaultPracticeBpm = dialog.Bpm;
                defaultPracticeStrum = dialog.Strum;
                defaultEnhancedGuitarSound = dialog.EnhancedSound;
                usePlaybackDefaults = true;
                if (SavePracticePreferences())
                    AnnounceReaderStatus(Loc.T("Playback defaults saved. Use Apply playback defaults to this reading to hear them now."));
            }
        }

        private bool SavePracticePreferences()
        {
            try {Directory.CreateDirectory(PracticeFolder);File.WriteAllText(Path.Combine(PracticeFolder,"preferences.txt"),"concise="+conciseReading+"\r\ncompact="+compactReading+"\r\ncountIn="+countInEnabled+"\r\nskipEmpty="+skipEmptyMeasures+"\r\nfollowPlayback="+followPlayback+"\r\npreviewNavigation="+previewNavigation+"\r\noriginalAcousticGuitar="+originalAcousticGuitar+"\r\nrecallStyleNavigation="+recallStyleNavigation+"\r\nshowStaffAndVoiceLabels="+showStaffAndVoiceLabels+"\r\npitchLabels="+pitchLabelMode+"\r\nsoundFont="+readerSoundFontPreference+(usePlaybackDefaults ?
                "\r\ndefaultPlaybackSpeed="+defaultPlaybackSpeed+"\r\ndefaultPracticeBpm="+defaultPracticeBpm+
                "\r\ndefaultPracticeStrum="+defaultPracticeStrum+"\r\ndefaultEnhancedGuitarSound="+defaultEnhancedGuitarSound : ""));
                return true;
            }catch(Exception ex){AnnounceReaderStatus(String.Format(Loc.T("Could not save reading preferences: {0}"), ex.Message));return false;}
        }
        private ToolStripMenuItem AddPracticeMenu(MenuStrip menu)
        {
            var practice=new ToolStripMenuItem("P&ractice");
            var skipEmpty=new ToolStripMenuItem("Skip empty measures during navigation"){CheckOnClick=true,Checked=skipEmptyMeasures}; practice.DropDownOpening+=delegate { skipEmpty.Checked=skipEmptyMeasures; }; skipEmpty.Click+=delegate { StopPlayback(); skipEmptyMeasures=skipEmpty.Checked; SavePracticePreferences(); if(PositionCount()>0) { RebuildMeasureChoices(Math.Max(0,SelectedGlobalIndex())); statusBox.Text=skipEmptyMeasures?Loc.T("Empty measures skipped during normal navigation. Original numbers and playback timing are preserved; use the measure selector or Ctrl+G to inspect any source measure."):Loc.T("All source measures are available during navigation."); } }; practice.DropDownItems.Add(skipEmpty);
            practice.DropDownItems.Add(NewMenuItem("Loop a measure range...",Keys.None,delegate{ShowMeasureLoop();}));
            practice.DropDownItems.Add(NewMenuItem("Set loop start at selected beat",Keys.None,delegate{if(PositionCount()==0){AnnounceReaderStatus(Loc.T("Open music before setting a loop."));return;}StopPlayback();loopStart=Math.Max(0,SelectedGlobalIndex());loopEnd=-1;loopEnabled=false;AnnounceReaderStatus(String.Format(Loc.T("Loop start set at {0}. Move to the last position, then press Ctrl+Shift+2 to set the end."), PracticeLocationLabel(loopStart)));}));
            practice.DropDownItems.Add(NewMenuItem("Set loop end and enable repeat",Keys.None,delegate{int selected=SelectedGlobalIndex();if(loopStart<0||selected<loopStart){AnnounceReaderStatus(Loc.T("Set the loop start first with Ctrl+Shift+1, then choose an end at or after it."));return;}StopPlayback();loopEnd=selected;loopEnabled=true;AnnounceReaderStatus(String.Format(Loc.T("Loop enabled from {0} through {1}. Press Ctrl+P to play. Ctrl+Shift+P stops playback; Ctrl+Shift+0 clears the loop."), PracticeLocationLabel(loopStart), PracticeLocationLabel(loopEnd)));}));
            clearLoopMenu = NewMenuItem("Clear loop", Keys.None, delegate { AnnounceReaderStatus(ClearPracticeLoop()); });
            practice.DropDownItems.Add(clearLoopMenu);
            practice.DropDownItems.Add(NewMenuItem("Stop automatic playback speed increases",Keys.None,delegate{DisableGradualSpeed();}));
            practice.DropDownItems.Add(NewMenuItem("Automatic speed-increase status",Keys.None,delegate{AnnounceReaderStatus(gradualSpeed.Describe(playbackSpeed));}));
            var countIn=new ToolStripMenuItem("Four-beat count-in before playback"){CheckOnClick=true};
            practice.DropDownOpening+=delegate{countIn.Checked=countInEnabled;};
            countIn.Click+=delegate{StopPlayback();countInEnabled=countIn.Checked;SavePracticePreferences();};practice.DropDownItems.Add(countIn);
            practice.DropDownItems.Add(NewMenuItem("Capo for playback... (&K)",Keys.None,delegate{ShowCapoSettings();}));
            practice.DropDownItems.Add(new ToolStripSeparator());
            practice.DropDownItems.Add(NewMenuItem("Bookmark this position",Keys.None,delegate{Bookmark(false);}));
            practice.DropDownItems.Add(NewMenuItem("Go to most recent bookmark",Keys.None,delegate{Bookmark(true);}));
            practice.DropDownItems.Add(NewMenuItem("Choose a saved bookmark...",Keys.None,delegate{ChooseBookmark();}));
            practice.DropDownItems.Add(NewMenuItem("Write or edit a practice reminder...",Keys.None,delegate{EditPositionNote();}));
            practice.DropDownItems.Add(NewMenuItem("Read saved practice note",Keys.None,delegate{RunOfflineMenuCommand("read practice note",false);}));
            practice.DropDownItems.Add(NewMenuItem("Review saved pract&ice notes...",Keys.None,delegate{ShowPracticeNotesReview();}));
            practice.DropDownItems.Add(NewMenuItem("Save c&urrent practice position",Keys.None,delegate{SavePracticePosition();Loc.SetText(statusBox,"Practice position saved for this file, if available.");}));
            var concise=new ToolStripMenuItem("Concise explanations"){CheckOnClick=true};
            practice.DropDownOpening+=delegate{concise.Checked=conciseReading;};
            concise.Click+=delegate{SetReadingStyle(concise.Checked,false);};practice.DropDownItems.Add(concise);
            var compact=compactReadingMenu=new ToolStripMenuItem("Compact string-fret pairs (2-0 = string 2 open)"){CheckOnClick=true,Visible=CompactPairsAvailable(),Enabled=CompactPairsAvailable()};
            compact.AccessibleName = "Compact string-fret pairs";
            practice.DropDownOpening+=delegate{RefreshCompactReadingMenu();};
            compact.Click+=delegate{SetReadingStyle(false,compact.Checked);};practice.DropDownItems.Add(compact);
            practice.DropDownItems.Add(NewMenuItem("Import summary and uncertainties",Keys.None,delegate{ShowImportSummary();}));
            practice.DropDownItems.Add(NewMenuItem("Practice &drums — no song needed...",Keys.None,delegate{ShowPracticeDrums();}));
            practice.DropDownItems.Add(NewMenuItem("Stop practice drums (&J)",Keys.None,delegate{StopPracticeDrums();AnnounceReaderStatus(drumStatus);}));
            menu.Items.Add(practice);
            return practice;
        }
        private void RefreshCompactReadingMenu(){if(compactReadingMenu==null)return;compactReadingMenu.Checked=CompactPairsActive;compactReadingMenu.Visible=compactReadingMenu.Enabled=CompactPairsAvailable();}
        private string CurrentNotationKey(){
            if(Loc.IsChinese){
                if(PositionCount()==0)return "打开音乐以读取其音符、休止、和弦与歌词。记谱说明会随打开的音乐而变。左右箭头在音乐时间中移动；上下箭头查看同时音。Tab 打开完整拍详情；Ctrl+3 聚焦当前说明。";
                return !CompactPairsAvailable()?"读取提供的音符、休止、时值、声部与谱表。左右箭头在音乐时间中移动；上下箭头查看同时音。Tab 打开完整拍详情；Ctrl+3 聚焦当前说明。谱表编号标识书面谱表，不是假定的左右手分配。":"紧凑对中第一个数是提供的弦，第二个数是品。1-0 为 1 弦空弦；2-3 为 2 弦 3 品。弦号与调弦按来源。同一位置的多个对同时发声。左右箭头在时间中移动；上下箭头查看同时弦。Tab 打开完整拍详情；Ctrl+3 聚焦当前说明。";
            }
            if(PositionCount()==0)return "Open music to read its notes, rests, chords and lyrics. The notation help will follow the music you open. Left and Right Arrow move through musical time; Up and Down inspect simultaneous notes. Tab opens full beat detail; Ctrl+3 focuses the current explanation.";return !CompactPairsAvailable()?"Read the supplied notes, rests, durations, parts and staves. Left and Right Arrow move through musical time; Up and Down inspect simultaneous notes. Tab opens full beat detail; Ctrl+3 focuses the current explanation. Staff numbers identify written staves, not assumed hand assignments.":"In a compact pair, the first number is the supplied string and the second is the fret. 1-0 means string 1 open; 2-3 means string 2 fret 3. String numbers and tuning follow the source. Several pairs at one position sound together. Left and Right move through time; Up and Down inspect simultaneous strings. Tab opens full beat detail; Ctrl+3 focuses the current explanation.";}
        private void ShowCompactNotationHelp()
        {
            using(var dialog=new EscapeDialog {Text="Compact notation key",Width=630,Height=330,StartPosition=FormStartPosition.CenterParent})
            {
                var box=new TextBox {Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,
                    AccessibleName="Current score notation key",
                    Text=CurrentNotationKey()};
                var close=new Button {Text="&Close",Dock=DockStyle.Bottom,DialogResult=DialogResult.OK,AccessibleName="Close compact notation key, Alt+C"};
                dialog.Controls.Add(box);dialog.Controls.Add(close);dialog.AcceptButton=close;dialog.CancelButton=close;
                dialog.Shown+=delegate {box.Focus();};dialog.ShowDialog(this);
            }
        }
        private void ShowCapoSettings()
        {
            if (PositionCount() == 0)
            {
                AnnounceReaderStatus(Loc.T("Open music before setting a playback capo."));
                return;
            }
            using (var form = new CapoSettingsForm(PlaybackCapo(), DetectedCapo()))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                ApplyPlaybackCapo(form.Capo, true);
                AnnounceReaderStatus(form.Capo > 0
                    ? String.Format(Loc.T("Playback capo set to {0}. Playback sounds at capo pitch; reading still shows written frets."), form.Capo)
                    : Loc.T("Playback capo off. Playback sounds at written pitch."));
            }
        }

        private void Bookmark(bool go)
        {
            try {
                string path=StatePath();if(path==null||PositionCount()==0){AnnounceReaderStatus(Loc.T("Open a saved music file before using bookmarks."));return;}
                if(!go)SavePracticePosition();var xml=ReadState();var root=xml.DocumentElement;int position;
                if(go){if(root.GetAttribute("source")!=Fingerprint()||!Int32.TryParse(root.GetAttribute("bookmark"),out position)||position<0||position>=PositionCount()){AnnounceReaderStatus(Loc.T("No bookmark for this version of the file."));return;}StopPlayback();GoToGlobalPosition(position,true);}
                else {position=Math.Max(0,SelectedGlobalIndex());root.SetAttribute("bookmark",position.ToString());var mark=root.GetElementsByTagName("mark").Cast<XmlElement>().FirstOrDefault(item=>item.GetAttribute("position")==position.ToString());
                    if(mark==null){mark=xml.CreateElement("mark");mark.SetAttribute("position",position.ToString());mark.SetAttribute("measure",MeasureAtPosition(position).ToString());}root.AppendChild(mark);WriteState(xml,path);AnnounceReaderStatus(String.Format(Loc.T("Bookmark saved at {0} for this file."), PracticeLocationLabel(position)));}
            }catch(Exception ex){AnnounceReaderStatus(String.Format(Loc.T("Bookmark unavailable: {0}"), ex.Message));}
        }
        private static string ChineseInstrumentName(string instrument)
        {
            switch(instrument){
                case "Guitar": return "吉他";
                case "Piano/keyboard": return "钢琴/键盘";
                case "Voice": return "声乐";
                case "Guitar tablature": return "吉他六线谱";
                case "Text tablature": return "文本六线谱";
                case "Instrument unspecified": return "未注明乐器";
                case "Fretted instrument": return "品格乐器";
                default: return instrument;
            }
        }
        private string SelectedInstrumentSummary()
        {
            if(Loc.IsChinese)
                return beatChart==null ? "吉他文本六线谱。" :
                    "所选乐器："+ChineseInstrumentName(StaffNotation.DisplayInstrument(beatChart))+"。声部："+ChineseNarrationText.LocalizePartName(beatChart.SelectedPartName)+"。";
            return beatChart==null ? "Guitar text tablature." :
                "Selected instrument: "+StaffNotation.DisplayInstrument(beatChart)+". Part: "+beatChart.SelectedPartName+".";
        }
        private void ShowImportSummary()
        {
            if(PositionCount()==0){Loc.SetText(statusBox,"Open music to review its import summary.");return;}
            var text=new StringBuilder();text.AppendLine(SelectedInstrumentSummary());
            if(Loc.IsChinese){
                text.AppendLine("已恢复 "+PositionCount()+" 个拍/音符组，共 "+measureChoices.Count+" 个小节条目。");
                if(beatChart!=null){
                    if(beatChart.PdfTotalPages>0)text.AppendLine("PDF 已恢复页数："+beatChart.PdfReadPages+" / "+beatChart.PdfTotalPages+"。页恢复不能确认每个音符都已恢复。");
                    text.AppendLine(beatChart.TimingIsInferred ? "时值为练习推断，不是经核实的歌曲节奏。" : "时值取决于导入来源；若节奏或反复有误，请寻求帮助。");
                    text.AppendLine(ChineseImportNotice(beatChart.ImportNotice));
                }else text.AppendLine("纯文本六线谱间距不能确定准确节奏。");
                text.AppendLine("音符、歌词、技巧与乐谱声部的完整性未经独立核实。若有问题，可试用可用的 AI 帮助或请乐手/他人协助纠正。AI 建议仍可能出错。");
            }else{
                text.AppendLine("Recovered "+PositionCount()+" beat or note groups in "+measureChoices.Count+" measure entries.");
                if(beatChart!=null){
                    if(beatChart.PdfTotalPages>0)text.AppendLine("PDF pages recovered: "+beatChart.PdfReadPages+Loc.T(" of ")+beatChart.PdfTotalPages+". Page recovery does not confirm that every note was recovered.");
                    text.AppendLine(beatChart.TimingIsInferred ? "Timing is inferred for practice; it is not verified song rhythm." : "Timing depends on the imported source; seek help if the rhythm or repeats seem wrong.");
                    text.AppendLine(beatChart.ImportNotice);
                }else text.AppendLine("Plain-text tab spacing does not establish exact rhythm.");
                text.AppendLine("Completeness of notes, lyrics, techniques, and score parts has not been independently verified. If something seems wrong, try available AI help or work with a musician or someone who can help correct it. AI suggestions can still be mistaken.");
            }
            using(var dialog=new EscapeDialog {Text="Review import summary and uncertainties",Width=700,Height=450,StartPosition=FormStartPosition.CenterParent}){
                var box=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,Text=text.ToString(),AccessibleName="Review import summary and uncertainties"};
                var close=new Button{Text="Close",Dock=DockStyle.Bottom,DialogResult=DialogResult.OK};dialog.Controls.Add(box);dialog.Controls.Add(close);dialog.CancelButton=close;dialog.ShowDialog(this);
            }
        }
        public static void AddCountIn(GuitarPlaybackPlan plan,int bpm,int speed)
        {
            double beat=60.0/bpm/(speed/100.0),delay=4*beat;
            foreach(var sound in plan.Sounds)sound.Start+=delay;
            foreach(var position in plan.Positions)position.Seconds+=delay;
            for(int i=0;i<4;i++)plan.Sounds.Add(new GuitarSound{Midi=i==0?88:81,StringIndex=-1,Start=i*beat,Duration=.06,Gain=.6,IsCountIn=true});
            plan.Duration+=delay;if(plan.Duration>605)throw new InvalidOperationException("Preview with count-in exceeds ten minutes. Choose a shorter loop or start later.");plan.Notice="Four-beat practice count-in. "+plan.Notice;
        }
        private string TextTabBeatLabel(int index)
        {
            double estimate = document.Events[index].EstimatedBeat;
            if (estimate <= 0)
            {
                int measure = document.Events[index].Measure;
                int first = index, last = index;
                while (first > 0 && document.Events[first - 1].Measure == measure) first--;
                while (last + 1 < document.Events.Count && document.Events[last + 1].Measure == measure) last++;
                estimate = Math.Min(4.75, Math.Max(1.0,
                    Math.Round((1.0 + 4.0 * (index - first) / (last - first + 1)) * 4.0) / 4.0));
            }
            return EstimatedBeatLabel(estimate);
        }
        private static string EstimatedBeatLabel(double estimate)
        {
            // Keep spacing-based positions on familiar sixteenth-note steps.
            // This changes labels only, not the source or playback time.
            int sixteenths = Math.Max(4, Math.Min(19, (int)Math.Round(estimate * 4.0)));
            return "beat " + (sixteenths / 4.0).ToString("0.##", CultureInfo.InvariantCulture);
        }
        private string TabChordExplanation(int index)
        {
            string inferred = ChordHelpForPosition(index).Trim();
            return inferred.Length > 0 ? inferred :
                Loc.T("Chord: not identified from the parsed notes in this measure. No chord name is attached to this tab reading.");
        }
        private string PracticeLocationLabel(int index)
        {
            string explanation=FormatPracticePosition(index);
            int end=explanation.IndexOfAny(new char[]{'\r','\n'});
            return (end<0?explanation:explanation.Substring(0,end)).TrimEnd('.','。');
        }
        private string FormatPracticePosition(int index)
        {
            if(index<0||index>=PositionCount())return String.Empty;
            if(AppLocale.Language=="it-IT")return FormatItalianPracticePosition(index);
            int measure=MeasureAtPosition(index);var lines=new List<string>();var extra=new List<string>();
            string original;bool staffNotes=false,suggested=false,held=false;
            if(beatChart==null){
                var item=document.Events[index];string correction=ReadingCorrections.CorrectedTabDetail(item);
                original=String.IsNullOrWhiteSpace(correction)?item.SpokenText:correction;
                if(!String.IsNullOrWhiteSpace(correction))PracticeAppendUnique(extra,PracticeQuietDetail(correction));
                else {
                    foreach(string line in item.ReadingNotes)PracticeAppendUnique(lines,Loc.IsChinese?TranslateTabReadingNote(line):line);
                    if(lines.Count==0&&item.Frets!=null)for(int s=0;s<Math.Min(6,item.Frets.Length);s++)if(item.Frets[s]>=0)PracticeAppendUnique(lines,PracticeFretLine(s+1,item.Frets[s]));
                    if(!item.IsRest)PracticeAppendUnique(extra,TabChordExplanation(index));
                }
            }else{
                var step=beatChart.Beats[index];original=step.Detail??String.Empty;
                foreach(string cue in WrittenPatterns.StrokeCues(step.WrittenStroke))PracticeAppendUnique(extra,Loc.IsChinese?WrittenPatterns.ChineseStrokeCue(cue)+"。":cue+".");
                if(String.IsNullOrWhiteSpace(original))original=step.SpokenText??String.Empty;
                original=WrittenPatterns.WithoutStrokeLabel(original,step.WrittenStroke);
                string sourceNotes=step.WrittenSourceNotes??String.Empty;
                var dynamic=Regex.Match(sourceNotes,@"^Dynamics: [^.\r\n]+\.");
                if(dynamic.Success)
                {
                    PracticeAppendUnique(extra,Loc.IsChinese?dynamic.Value.Replace("Dynamics: ","力度："):dynamic.Value);
                    sourceNotes=sourceNotes.Substring(dynamic.Length).TrimStart();
                    original=original.Replace(" "+dynamic.Value,String.Empty);
                }
                if(!String.IsNullOrWhiteSpace(sourceNotes))PracticeAppendUnique(extra,(Loc.IsChinese?"来源备注：":"Source notes: ")+sourceNotes);
                suggested=original.IndexOf("Suggested standard-tuning fingering:",StringComparison.OrdinalIgnoreCase)>=0;
                held=original.IndexOf("Written held position:",StringComparison.OrdinalIgnoreCase)>=0;
                bool hasFrets=false;if(step.Frets!=null)foreach(int fret in step.Frets)if(fret>=0){hasFrets=true;break;}
                staffNotes=!hasFrets&&step.PlaybackNotes.Count>0;
                string coordination=StaffCoordination(index);
                PracticeAppendUnique(extra,PracticeScoreDetail(step,original,lines,staffNotes,suggested,coordination.IndexOf("written rest",StringComparison.OrdinalIgnoreCase)>=0));
                foreach(var rest in step.PlaybackRests)
                    PracticeAppendUnique(lines,StaffNotation.Label(beatChart,step.Bar,rest.SourceStaff,rest.SourceVoice)+"written "+StaffNotation.WrittenDuration(rest)+".");
                if(!staffNotes&&step.Frets!=null)for(int s=0;s<step.Frets.Length;s++){
                    if(step.Frets[s]<0&&!suggested)continue;
                    if(step.PlaybackNotes.Any(n=>n.StringIndex==s)&&step.PlaybackNotes.Where(n=>n.StringIndex==s).All(n=>n.Tie&&HasTieOrigin(step,n)))continue;
                    // A textual correction may change a fret without changing
                    // the older playback projection. Do not put that stale
                    // fret back beside the supplied reading for the string.
                    // Lines are still English here (Chinese is applied at the
                    // end of FormatPracticePosition), so check both forms.
                    bool present=false;foreach(string line in lines)if(Regex.IsMatch(line,@"^String "+(s+1)+@",",RegexOptions.IgnoreCase)||Regex.IsMatch(line,@"^"+(s+1)+@"弦，")){present=true;break;}
                    if(!present)PracticeAppendUnique(lines,step.Frets[s]<0?String.Format(Loc.T("String {0}, muted"),s+1):PracticeFretLine(s+1,step.Frets[s]));
                }
                bool unchangedPracticeBeat=beatChart.TimingIsInferred &&
                    beatChart.ChordLyricCueVersion>=1 && step.Beat>1 && !step.IsChange;
                if(!unchangedPracticeBeat&&!String.IsNullOrWhiteSpace(step.ChordName)&&!Regex.IsMatch(original,@"\b(?:Change to|Hold|Keep|Printed chord|Chord:)\s+"+Regex.Escape(step.ChordName)+@"(?=$|[\s.;,])",RegexOptions.IgnoreCase))PracticeAppendUnique(extra,(Loc.IsChinese?"和弦：":"Chord: ")+step.ChordName);
                if(!unchangedPracticeBeat&&!String.IsNullOrWhiteSpace(step.ChordName) && nashvilleChoice>0)
                    PracticeAppendUnique(extra,(Loc.IsChinese?"书面和弦：":"Printed chord: ")+step.ChordName+NashvilleForChord(index,step.ChordName)+(Loc.IsChinese?"。":"."));
                if(!unchangedPracticeBeat)PracticeAppendUnique(extra,ChordHelpForPosition(index));
                if(!String.IsNullOrWhiteSpace(step.LyricText))PracticeAppendUnique(extra,(Loc.IsChinese?(step.LyricIsVocal?"歌词：":"音符下方的文字："):(step.LyricIsVocal?"Lyrics: ":"Text beneath notes: "))+QuietSingleVerseLyrics(step,step.LyricText));
                else if(!String.IsNullOrWhiteSpace(step.LyricCue))PracticeAppendUnique(extra,(Loc.IsChinese?(step.LyricIsVocal?"歌词提示：":"音符下方的文字提示："):(step.LyricIsVocal?"Lyric cue: ":"Text beneath note: "))+step.LyricCue);
            }
            if(CompactPairsActive)for(int i=0;i<lines.Count;i++)lines[i]=Regex.Replace(lines[i],@"^String (\d+), (?:fret (\d+)|harmonic at fret (\d+)|(muted))",m=>m.Groups[1].Value+"-"+(m.Groups[4].Success?"x":m.Groups[2].Success?m.Groups[2].Value:m.Groups[3].Value)+(m.Groups[3].Success?" harmonic":""));
            string beatLabel;
            if(beatChart==null)
            {
                beatLabel=TextTabBeatLabel(index);
            }
            else
            {
                string extension=(savedSourceExtension??System.IO.Path.GetExtension(currentPath??String.Empty)).ToLowerInvariant();
                bool written=IsGuitarProPath("score"+extension)||extension==".mscx"||
                    extension==".mscz"||extension==".musicxml"||extension==".xml"||extension==".mxl";
                if(written)
                {
                    Match named=Regex.Match(beatChart.Beats[index].SpokenText??String.Empty,
                        @"\bbeat\s+\d+(?:\.\d+)?(?:\s+(?:and|e|a))?\b",RegexOptions.IgnoreCase);
                    beatLabel=(named.Success?named.Value:"beat "+beatChart.Beats[index].Beat);
                }
                else if(extension==".pdf")
                {
                    int first=index,last=index;
                    while(first>0&&beatChart.Beats[first-1].Bar==measure)first--;
                    while(last+1<beatChart.Beats.Count&&beatChart.Beats[last+1].Bar==measure)last++;
                    double estimate=Math.Min(4.75,Math.Round((1.0+4.0*(index-first)/(last-first+1))*4.0)/4.0);
                    beatLabel=EstimatedBeatLabel(estimate);
                }
                else beatLabel="practice beat "+beatChart.Beats[index].Beat+"";
            }
            beatLabel=StaffNotation.NumericBeatLabel(beatLabel);
            string header;
            if(Loc.IsChinese)
            {
                string beatNumber=BeatNumberFromTiming(beatLabel);
                header=PositionHasNewAttack(index)
                    ?ChineseNarrationText.MeasureBeatHeading(measure,beatNumber)+"。"
                    :ChineseNarrationText.MeasureHeading(measure)+"。";
            }
            else header="Measure "+measure+(PositionHasNewAttack(index)?", "+beatLabel:"")+".";

            var result=new StringBuilder(header);
            if(staffNotes)lines=GroupStaffDescriptions(lines);
            // English-only processing above (grouping, compact pairs, the
            // "written rest" check) has finished. Translate the finished
            // rows now, so no English regex downstream sees Chinese text.
            if(Loc.IsChinese)for(int i=0;i<lines.Count;i++)lines[i]=TranslateScoreDetailRow(lines[i]);
            if(lines.Count>0)result.Append("\r\n").Append(suggested?(Loc.IsChinese?"建议指法：\r\n":"Suggested fingering:\r\n"):held?(Loc.IsChinese?"书面保持位置：\r\n":"Written held position:\r\n"):"").Append(String.Join("\r\n",lines.ToArray()));
            foreach(string detail in extra)result.Append("\r\n").Append(detail);
            string formatted=result.ToString().TrimEnd();
            if(beatChart!=null&&!PositionHasNewAttack(index)&&lines.Count==0&&extra.Count==0&&TechniqueHelp(original).Length==0)return header;
            string expanded=ShortExpandedReading(formatted);
            return Loc.IsChinese?TranslateBeatChartDisplay(expanded):expanded;
        }
        private object readerContextDocument;
        private int readerContextMeasure=-1,readerContextPosition=-1;
        private bool readerMeasureEntry;
        private string readerSeenStaffs,readerSeenVoices,readerBeforeStaffs,readerBeforeVoices,readerPositionDescription;
        private static string StaffPrefixOnce(string staff,string voice,string full,ref string seenStaffs,ref string seenVoices)
        {
            if(!Regex.IsMatch(staff??"",@"^\d+$"))return full;
            string key="|"+staff+"|",vkey="|"+staff+","+voice+"|";
            bool firstStaff=(seenStaffs??"").IndexOf(key,StringComparison.Ordinal)<0;
            bool firstVoice=voice.Length>0&&(seenVoices??"").IndexOf(vkey,StringComparison.Ordinal)<0;
            if(firstStaff)seenStaffs=(seenStaffs??"")+key;
            if(firstVoice)seenVoices=(seenVoices??"")+vkey;
            return firstStaff?full:firstVoice?Char.ToUpperInvariant(voice[0])+voice.Substring(1)+": ":"";
        }
        private static string VerticalStaffLabels(string text,ref string seenStaffs,ref string seenVoices)
        {
            var result=new List<string>();
            foreach(string line in text.Replace("\r\n","\n").Split('\n')){
                var label=Regex.Match(line,@"^Staff (?<staff>\d+)(?:, (?<voice>voice \d+))?: ");
                if(label.Success){
                    string prefix=StaffPrefixOnce(label.Groups["staff"].Value,label.Groups["voice"].Value,label.Value,ref seenStaffs,ref seenVoices);
                    result.Add(prefix+line.Substring(label.Length));
                    continue;
                }
                var zhLabel=Regex.Match(line,@"^第(?<staff>\d+)谱表(?:，第(?<voice>\d+)声部)?：");
                if(zhLabel.Success){
                    string voice=zhLabel.Groups["voice"].Success?"voice "+zhLabel.Groups["voice"].Value:String.Empty;
                    string prefix=StaffPrefixOnce(zhLabel.Groups["staff"].Value,voice,zhLabel.Value,ref seenStaffs,ref seenVoices);
                    if(prefix.Length>0&&prefix!=zhLabel.Value)
                        prefix="第"+zhLabel.Groups["voice"].Value+"声部：";
                    result.Add(prefix+line.Substring(zhLabel.Length));
                    continue;
                }
                result.Add(line);
            }return String.Join("\r\n",result.ToArray());
        }
        // Apply after grouping so source staff and voice still distinguish simultaneous notes.
        private static string QuietStaffLabels(string text)
        {
            string quieted=Regex.Replace(text ?? "",
                @"(?im)^(?<location>(?:(?:Measure [^\r\n]*?|Beat [^\r\n]*?|Sustain)\. )?)(?:(?:(?:treble |bass )?staff \d+(?: \(clef [^)]+\))?(?:, voice \d+)?|voice \d+):[ \t]*)+",
                m=>m.Groups["location"].Value);
            return Regex.Replace(quieted,
                @"(?m)^(?<location>(?:第\d+小节(?:，第[0-9.]+拍)?。|第[0-9.]+拍。)?)(?:(?:第\d+谱表(?:（谱号[^）]+）)?(?:，第\d+声部)?|第\d+声部|高音谱表\d+|低音谱表\d+)：[ \t]*)+",
                m=>m.Groups["location"].Value);
        }

        private static string QuietNotationStaffReferences(string notation)
        {
            // Generated notation cues can prefix or qualify the musical instruction.
            notation = Regex.Replace(notation ?? "", @"(?i)(^|[.;:,][ \t]+)staff \d+(?:,[ \t]*voice \d+)?(?::[ \t]*|[ \t]+(?=(?:dynamic|clef|pedal|crescendo|diminuendo|trill|sounds|no sounding)\b))", "$1");
            notation = Regex.Replace(notation, @"(?i)(?:[ \t]+on[ \t]+|,[ \t]+)staff \d+(?:,[ \t]*\d+)*(?:,[ \t]*voice \d+)?\b", String.Empty);
            notation = Regex.Replace(notation, @"第\d+谱表上的", String.Empty);
            notation = Regex.Replace(notation, @"，第\d+谱表(?=$|[。；，])", String.Empty);
            return Regex.Replace(notation, @"(^|[。；：])第\d+谱表：", "$1");
        }

        private string ReaderNotation(string notation)
        {
            return showStaffAndVoiceLabels ? notation : QuietNotationStaffReferences(QuietStaffLabels(notation));
        }

        private string ReaderBeatText(string content)
        {
            if (showStaffAndVoiceLabels) return content;
            return String.Join("\r\n", content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)
                .Select(line => line.StartsWith("Lyrics:", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("Source notes:", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("Text beneath", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("歌词：", StringComparison.Ordinal) ||
                    line.StartsWith("来源备注：", StringComparison.Ordinal) ||
                    line.StartsWith("音符下方的文字", StringComparison.Ordinal) ? line :
                    line.StartsWith("Written instruction:", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("书面指示：", StringComparison.Ordinal) ?
                        QuietStaffInstructions(line) : ReaderNotation(line)));
        }

        private static string QuietStaffInstructions(string text)
        {
            // MusicXML mixes generated clef/transposition cues into the written directions.
            text = Regex.Replace(text, @"(?i)(^|[:;][ \t]+)staff \d+[ \t]+(?=clef changes to\b)", "$1");
            text = Regex.Replace(text, @"(?i)(\bInstrument transposition:[ \t]+)staff \d+[ \t]+", "$1");
            text = Regex.Replace(text, @"(?i)(\b(?:octave shift|pedal)[^.;\r\n]*?)[ \t]+on staff \d+\b", "$1");
            text = Regex.Replace(text, @"(^|[：；])第\d+谱表[ \t]+(?=谱号)", "$1");
            text = Regex.Replace(text, @"(乐器移调：[ \t]*)第\d+谱表[ \t]+", "$1");
            return Regex.Replace(text, @"((?:八度|踏板)[^。；\r\n]*?)在第\d+谱表上", "$1");
        }

        private string FormatReadingOutputPosition(int index){return ReaderBeatText(FormatPracticePosition(index));}
        private void PrepareReaderPosition(int index)
        {
            object reading=beatChart!=null?(object)beatChart:document;int measure=MeasureAtPosition(index);
            bool same=Object.ReferenceEquals(reading,readerContextDocument)&&measure==readerContextMeasure&&index==readerContextPosition;
            if(!same){
                readerMeasureEntry=!Object.ReferenceEquals(reading,readerContextDocument)||measure!=readerContextMeasure;
                if(readerMeasureEntry){readerSeenStaffs=null;readerSeenVoices=null;}
                readerBeforeStaffs=readerSeenStaffs;readerBeforeVoices=readerSeenVoices;
                readerContextDocument=reading;readerContextMeasure=measure;readerContextPosition=index;
            }
            string description=FormatReadingOutputPosition(index);
            if(!readerMeasureEntry){
                if(AppLocale.Language=="it-IT")description=Regex.Replace(description,@"^Battuta \d+,\s*",String.Empty);
                else if(Loc.IsChinese){
                    // "第X小节，第Y拍。" -> "第Y拍。"; "第X小节。" -> "" (same rule as the English form).
                    description=Regex.Replace(description,@"^第\d+小节，第([0-9.]+)拍","第$1拍");
                    description=Regex.Replace(description,@"^第\d+小节。\s*","");
                }
                else{description=Regex.Replace(description,@"^Measure \d+(?:, |\.\s*)","");description=Regex.Replace(description,@"^beat ","Beat ");}
            }
            string staffs=readerBeforeStaffs,voices=readerBeforeVoices;
            readerPositionDescription=VerticalStaffLabels(description,ref staffs,ref voices);
            readerSeenStaffs=staffs;readerSeenVoices=voices;
        }
        private string OpeningScoreSignatures()
        {
            var text=new StringBuilder();
            if(beatChart!=null){text.AppendLine(beatChart.Title+".");if(!String.IsNullOrWhiteSpace(beatChart.SelectedPartName))text.AppendLine("Part: "+beatChart.SelectedPartName+".");}
            else if(document!=null)text.AppendLine(document.Title+".");
            AppendReadingOpening(text,true,includeTuning:false);
            if(beatChart!=null&&!String.IsNullOrWhiteSpace(beatChart.PercussionSourceNotice))
            {
                text.AppendLine(beatChart.PercussionSourceNotice);
                if(beatChart.PlaybackTempos.Count==0)
                    text.AppendLine("No written tempo was found; playback uses the practice tempo setting.");
            }
            return text.ToString().Replace("\r\n"," ").Trim().TrimEnd('.');
        }
        private string CurrentReaderPosition(int index)
        {
            string text;
            if(index==readerContextPosition&&readerPositionDescription!=null)
            {
                PrepareReaderPosition(index);
                text=readerPositionDescription;
            }
            else text=FormatReadingOutputPosition(index);
            string opening=index>=0&&TimeStart(index)==0
                ?AppLocale.Language=="it-IT"?ItalianOpeningScoreSignatures():Loc.IsChinese?ChineseOpeningScoreSignatures():OpeningScoreSignatures()
                :String.Empty;
            return opening.Length==0?text:opening+".\r\n"+text;
        }
        // A known linked continuation is not a new main-reader item, even if
        // its encoded notation or playback metadata changes. Retain all that
        // evidence in source/full details and playback; read the combined held
        // duration at the original attack. Mixed new attacks and rests remain.
        private bool IsQuietTiePosition(int index){return beatChart!=null&&!PositionHasNewAttack(index);}
        private bool HasTieOrigin(BeatStep current,PlaybackNote note)
        {
            if(!note.Tie||current.PlaybackQuarter<0||beatChart.TimingIsInferred)return false;
            return beatChart.Beats.Take(beatChart.Beats.IndexOf(current)).Any(b=>b.PlaybackQuarter>=0&&b.PlaybackNotes.Any(n=>n.Midi==note.Midi&&n.SourceStaff==note.SourceStaff&&n.SourceVoice==note.SourceVoice&&n.StringIndex==note.StringIndex&&Math.Abs(b.PlaybackQuarter+n.Duration-current.PlaybackQuarter)<0.000001));
        }
        private double SoundingDuration(BeatStep start,PlaybackNote note)
        {
            double duration=note.Duration;if(note.Tie||start.PlaybackQuarter<0||duration<=0||beatChart.TimingIsInferred)return duration;
            int startIndex;
            int from=buildingStaticScoreRows&&staticStepIndex!=null&&staticStepIndex.TryGetValue(start,out startIndex)
                ?startIndex+1:beatChart.Beats.IndexOf(start)+1;
            double end=start.PlaybackQuarter+duration;
            for(int i=from;i<beatChart.Beats.Count;i++){var step=beatChart.Beats[i];if(step.PlaybackQuarter<end-0.000001)continue;if(step.PlaybackQuarter>end+0.000001)break;
                var next=step.PlaybackNotes.FirstOrDefault(n=>n.Midi==note.Midi&&n.SourceStaff==note.SourceStaff&&n.SourceVoice==note.SourceVoice&&n.StringIndex==note.StringIndex);
                if(next==null)continue;if(!next.Tie||next.Duration<=0)break;duration+=next.Duration;end+=next.Duration;
            }return duration;
        }
        private bool PositionHasNewAttack(int index)
        {
            if(beatChart==null)return true;
            var notes=Enumerable.Range(TimeStart(index),TimeEnd(index)-TimeStart(index)+1).SelectMany(i=>beatChart.Beats[i].PlaybackNotes).ToList();
            // Unknown timing, unpitched events, written rests and directions keep
            // their source position. Only known tie-only continuations omit it.
            return notes.Count==0 || Enumerable.Range(TimeStart(index),TimeEnd(index)-TimeStart(index)+1).Any(i=>beatChart.Beats[i].PlaybackNotes.Any(n=>!n.Tie||!HasTieOrigin(beatChart.Beats[i],n))) || Enumerable.Range(TimeStart(index),TimeEnd(index)-TimeStart(index)+1).Any(i=>beatChart.Beats[i].PlaybackRests.Count>0);
        }
        private static List<string> GroupStaffDescriptions(List<string> lines)
        {
            var result=new List<string>();var keys=new List<string>();var pitches=new List<List<string>>();
            foreach(string line in lines){
                var match=Regex.Match(line,@"^(?<label>.+?: )(?<hold>Hold |Grace )?(?<pitch>[A-G](?: sharp| flat)?-?\d+), (?<tail>.*)$");
                if(!match.Success){result.Add(line);keys.Add(null);pitches.Add(null);continue;}
                string key=match.Groups["label"].Value+match.Groups["hold"].Value+"|"+match.Groups["tail"].Value;
                int at=keys.Count>0&&keys[keys.Count-1]==key?keys.Count-1:-1;if(at<0){at=result.Count;keys.Add(key);pitches.Add(new List<string>());result.Add("");}
                pitches[at].Add(match.Groups["pitch"].Value);
                string tail=match.Groups["tail"].Value;
                result[at]=match.Groups["label"].Value+match.Groups["hold"].Value+String.Join(", ",pitches[at].ToArray())+" — "+tail;
            }
            return result;
        }
        private static void PracticeAppendUnique(List<string> lines,string value)
        {
            if(String.IsNullOrWhiteSpace(value))return;
            string text=PracticeQuietDetail(value).Trim();if(text.Length==0)return;
            string key=Regex.Replace(text,@"\s+"," ").Trim(' ','.',';');
            foreach(string line in lines)if(String.Equals(Regex.Replace(line,@"\s+"," ").Trim(' ','.',';'),key,StringComparison.OrdinalIgnoreCase))return;
            lines.Add(text);
        }
        private static string PracticeQuietDetail(string value)
        {
            string text=value??String.Empty;
            int written=text.IndexOf("Written instruction:",StringComparison.OrdinalIgnoreCase);
            string annotation=written<0?"":text.Substring(written);
            if(written>=0)text=text.Substring(0,written);
            text=Regex.Replace(text,@"\bestimated\s+(?=beat\b)","",RegexOptions.IgnoreCase);
            text=Regex.Replace(text,@"\bDuration\s+(?=\d+(?:\.\d+)?\s+(?:quarter-note\s+)?beats?\b)","",RegexOptions.IgnoreCase);
            text=text.Replace("Hammer-on or pull-off begins here; follow the linked note on the same string.","");
            // Remove the generated current-position prefix, not later change cues
            // or the author's instructions. The formatter supplies this once.
            text=Regex.Replace(text,@"\b(?:Bar|Measure)\s+\d+\s*,\s*(?:practice\s+)?beat\s+\d+(?:\.\d+)?(?:\s+(?:and|e|a))?\s*:\s*","",RegexOptions.IgnoreCase);
            text=Regex.Replace(text,@"\bPage\s+\d+,\s*staff\s+\d+,\s*bar\s+\d+,\s*picking position\s+\d+\s*:\s*","",RegexOptions.IgnoreCase);
            return (text+annotation).Trim();
        }
        private static int PracticeNoteEnd(string text,int start,int next)
        {
            int end=next;
            for(int i=start;i<end;i++)if(text[i]==';'||text[i]=='\r'||text[i]=='\n'||(text[i]=='.'&&(i+1==text.Length||!Char.IsDigit(text[i+1])))){end=i;break;}
            return end;
        }
        private string PracticeScoreDetail(BeatStep step,string original,List<string> lines,bool staffNotes,bool suggested,bool staffRests)
        {
            string sourceExtension=(savedSourceExtension??System.IO.Path.GetExtension(currentPath??String.Empty)).ToLowerInvariant();
            if(IsGuitarProPath("score"+sourceExtension)&&!beatChart.TimingIsInferred&&step.PlaybackNotes.Any(n=>n.StringIndex>=0))
                original=Regex.Replace(original,@"(?<position>\b(?:Bar|Measure) \d+, beat \d+(?:\.\d+)?(?: (?:and|e|a))?:\s*)(?:(?:Duration|Lasts)\s+)?\d+(?:\.\d+)? beats?;\s*","${position}",RegexOptions.IgnoreCase);
            // Keep annotations intact, including any string/fret references in
            // the author's directions. Only generated note clauses are merged.
            int written=original.IndexOf("Written instruction:",StringComparison.OrdinalIgnoreCase);
            string annotation=written<0?"":original.Substring(written);
            string text=PracticeQuietDetail(written<0?original:original.Substring(0,written));
            if(suggested)text=Regex.Replace(text,@"Suggested standard-tuning fingering:\s*[^.]*\.","",RegexOptions.IgnoreCase);
            string namedPercussion=String.Join("|",step.PlaybackNotes.Where(n=>n.IsPercussion&&!String.IsNullOrWhiteSpace(n.UnpitchedName))
                .Select(n=>n.UnpitchedName).Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(n=>n.Length).Select(Regex.Escape).ToArray());
            string pattern=staffNotes?@"\b(?:(?:Hold|grace)\s+)?(?:[A-G](?:#|b)?-?\d+|MIDI note \d+|unpitched note"+
                (namedPercussion.Length>0?"|"+namedPercussion:"")+
                @")(?=\s*[,;.])":@"\b(?:(?<hold>Hold)\s+)?(?:(?<grace>grace)\s+)?(?:(?<pitch>[A-G](?:[#♯b♭]|\s+(?:sharp|flat))?)\s+)?string\s+(?<s>\d+)\s*,?\s*(?<f>harmonic at fret \d+|fret \d+|open|muted)\b";
            var matches=Regex.Matches(text,pattern,RegexOptions.IgnoreCase);var remaining=new StringBuilder();int consumed=0,noteIndex=0;
            foreach(Match match in matches){
                if(staffNotes&&noteIndex>=step.PlaybackNotes.Count)break;
                int end=PracticeNoteEnd(text,match.Index+match.Length,match.NextMatch().Success?match.NextMatch().Index:text.Length);
                string clause=text.Substring(match.Index,end-match.Index).Trim().TrimEnd(' ',',');
                clause=Regex.Replace(clause,@"\s+and\s*$","",RegexOptions.IgnoreCase);
                string row;
                if(staffNotes){
                    var note=step.PlaybackNotes[noteIndex++];
                    string tail=clause.Substring(match.Length).Trim(' ', ',');
                    tail=Regex.Replace(tail,@"^(?:lasts\s+)?(?:(?:measured length:\s*)?\d+(?:\.\d+)?\s+quarter-note beats?(?: tuplet \d+:\d+)?|(?:(?:double|triple)-dotted |dotted )?(?:double whole|whole|half|quarter|eighth|16th|32nd|64th|128th|256th) note(?: tuplet \d+:\d+| in a \d+-to-\d+ tuplet)?)\b\s*,?","",RegexOptions.IgnoreCase);
                    tail=Regex.Replace(tail,@"\btied (?:from (?:the )?previous note|into (?:the )?next note)\b\s*,?","",RegexOptions.IgnoreCase);
                    tail=Regex.Replace(tail,@"\btied\b\s*,?","",RegexOptions.IgnoreCase).Trim(' ', ',');
                    if(note.Tie&&HasTieOrigin(step,note)){remaining.Append(text.Substring(consumed,match.Index-consumed));consumed=end;continue;}
                    double sounding=SoundingDuration(step,note);
                    row=StaffNotation.Label(beatChart,step.Bar,note.SourceStaff,note.SourceVoice)+(note.Tie?"Hold ":Regex.IsMatch(clause,@"^grace\b",RegexOptions.IgnoreCase)?"Grace ":"")+ReadingPitch(note)+", "+(note.IsGrace?"grace note":StaffNotation.WrittenDuration(note));
                    if(note.Tie)row+=", tied hold";
                    if(SoundingDuration(step,note)>note.Duration+0.000001)row+=", tied";
                    if(tail.Length>0)row+=", "+tail;
                }else{
                    int suppliedString=Int32.Parse(match.Groups["s"].Value,CultureInfo.InvariantCulture)-1;
                    var suppliedNote=step.PlaybackNotes.FirstOrDefault(n=>n.StringIndex==suppliedString);
                    if(suppliedNote!=null&&suppliedNote.Tie&&HasTieOrigin(step,suppliedNote)){remaining.Append(text.Substring(consumed,match.Index-consumed));consumed=end;continue;}
                    string fret=match.Groups["f"].Value;
                    if(String.Equals(fret,"open",StringComparison.OrdinalIgnoreCase))fret="fret 0";
                    row="String "+match.Groups["s"].Value+", "+fret.ToLowerInvariant()+clause.Substring(match.Length);
                    if(suppliedNote!=null){
                        row=Regex.Replace(row,@"(?:measured length:\s*)?\d+(?:\.\d+)? quarter-note beats?",StaffNotation.WrittenDuration(suppliedNote));
                        if(SoundingDuration(step,suppliedNote)>suppliedNote.Duration+0.000001)row=Regex.Replace(row,@"tied into (?:the )?next note","tied",RegexOptions.IgnoreCase);
                        if(!beatChart.TimingIsInferred&&suppliedNote.Duration>0&&!Regex.IsMatch(row,@"(?:\d+(?:\.\d+)? (?:quarter-note )?beats?|(?:double|triple)-dotted (?:whole|half|quarter|eighth|16th|32nd|64th|128th) note|dotted (?:whole|half|quarter|eighth|16th|32nd|64th|128th) note|(?:whole|half|quarter|eighth|16th|32nd|64th|128th) note)\b")) {
                            double length=SoundingDuration(step,suppliedNote);
                            row+=", "+StaffNotation.WrittenDuration(suppliedNote);
                            if(length>suppliedNote.Duration+0.000001&&!Regex.IsMatch(row,@"\btied\b",RegexOptions.IgnoreCase))row+=", tied";
                        }
                    }
                    if (suppliedNote != null && !suppliedNote.IsPercussion && pitchLabelMode != PitchLabelMode.AsSupplied)
                        row = Regex.Replace(row, @"(?<=,\snote\s)[A-G](?:(?: double)? (?:flat|sharp)|[b#])?-?\d+\b",
                            matchPitch => ReadingStringPitch(suppliedNote.Midi, suppliedNote), RegexOptions.IgnoreCase);
                    row=Regex.Replace(row,@",\s*note\s+(?=[A-G](?:\s+(?:flat|sharp))?-?\d)",", ",RegexOptions.IgnoreCase);
                    if(match.Groups["grace"].Success)row+=", grace note";
                    if(match.Groups["hold"].Success&&!Regex.IsMatch(row,@"\b(?:hold|tied)\b",RegexOptions.IgnoreCase))row+=", hold from previous note";
                    if(match.Groups["pitch"].Success)row+=", "+match.Groups["pitch"].Value+" string";
                    row=Regex.Replace(row,@",\s*lasts (?:measured length:\s*)?(?<n>\d+(?:\.\d+)?) quarter-note beats?",m=>" — "+(suppliedNote==null?StaffNotation.NumericDuration(Double.Parse(m.Groups["n"].Value,CultureInfo.InvariantCulture)):StaffNotation.WrittenDuration(suppliedNote)),RegexOptions.IgnoreCase);
                    row=Regex.Replace(row,@",\s*lasts\s+(?<name>(?:(?:double|triple)-dotted |dotted )?(?:double whole|whole|half|quarter|eighth|16th|32nd|64th|128th|256th) note(?: tuplet \d+:\d+| in a \d+-to-\d+ tuplet)?)\b",m=>" — "+m.Groups["name"].Value,RegexOptions.IgnoreCase);
                }
                PracticeAppendUnique(lines,row);
                remaining.Append(text.Substring(consumed,match.Index-consumed));consumed=end;
            }
            remaining.Append(text.Substring(consumed));
            if(staffNotes)for(;noteIndex<step.PlaybackNotes.Count;noteIndex++){
                var note=step.PlaybackNotes[noteIndex];if(note.Tie&&HasTieOrigin(step,note))continue;double sounding=SoundingDuration(step,note);string row=StaffNotation.Label(beatChart,step.Bar,note.SourceStaff,note.SourceVoice)+(note.Tie?"Hold ":"")+ReadingPitch(note)+", "+(note.IsGrace?"grace note":StaffNotation.WrittenDuration(note));
                if(note.Tie)row+=", tied hold";if(SoundingDuration(step,note)>note.Duration+0.000001)row+=", tied";PracticeAppendUnique(lines,row);
            }
            text=remaining.ToString();
            if(!step.IsChange&&!String.IsNullOrWhiteSpace(step.ChordName))
                text=Regex.Replace(text,@"\bHold\s+"+Regex.Escape(step.ChordName)+@"(?=\s*[;,.]|$)","",RegexOptions.IgnoreCase);
            if(staffRests||step.PlaybackRests.Count>0){
                text=Regex.Replace(text,@"^\s*measured length:\s*\d+(?:\.\d+)?\s+quarter-note beats?\.?\s*","",RegexOptions.IgnoreCase);
                text=Regex.Replace(text,@"\bRest\s*,?\s*measured length:\s*\d+(?:\.\d+)?\s+quarter-note beats?\.?","",RegexOptions.IgnoreCase);
                text=Regex.Replace(text,@"\bRest lasting (?:measured length:\s*)?\d+(?:\.\d+)? quarter-note beats?(?: tuplet \d+:\d+)?\b\.?","",RegexOptions.IgnoreCase);
                text=Regex.Replace(text,@"\b(?:(?:double|triple)-dotted |dotted )?(?:double whole|whole|half|quarter|eighth|16th|32nd|64th|128th) rest(?: tuplet \d+:\d+| in a \d+-to-\d+ tuplet)?\b\.?","",RegexOptions.IgnoreCase);
                text=Regex.Replace(text,@"\bRest\b\.?","",RegexOptions.IgnoreCase);
            }
            if(step.PlaybackNotes.Exists(n=>n.Tie))text=Regex.Replace(text,@"\bdo not play again\b","",RegexOptions.IgnoreCase);
            text=Regex.Replace(text,@"\b(?:Written notes|Written held position|Notes)\s*:\s*","",RegexOptions.IgnoreCase);
            text=Regex.Replace(text,@"\bplay\s*(?=[;,.]|$)","",RegexOptions.IgnoreCase);
            text=Regex.Replace(text,@"(?:[;,.]\s*){2,}",". ");
            text=Regex.Replace(text,@"(^|\r?\n)\s*[;,.]+\s*","$1");
            text=Regex.Replace(text,@"\s+"," ").Trim(' ', ';', ',', '.');
            if(text.Length>0)text+=".";
            return (text+(annotation.Length>0?(text.Length>0?"\r\n":"")+annotation:"")).Trim();
        }
        private int MeasureAtPosition(int index){return beatChart!=null?beatChart.Beats[index].Bar:document.Events[index].Measure;}
        private static string TechniqueHelp(string original)
        {
            string text=(original??"").ToLowerInvariant();var help=new StringBuilder();
            if(text.Contains("hammer on")||text.Contains("hammer-on"))help.AppendLine("Hammer-on: sound the next higher fret by placing a fretting finger firmly, without picking again.");
            if(text.Contains("pull off")||text.Contains("pull-off"))help.AppendLine("Pull-off: release the fretting finger to sound the indicated lower fret or open string; prepare the lower fretted note first when needed.");
            if(text.Contains("slide"))help.AppendLine("Slide: keep contact with the string while moving to the indicated fret.");
            if(text.Contains("bend"))help.AppendLine("Bend: push or pull the string sideways to raise its pitch; follow the written bend amount when supplied.");
            return help.Length==0?"":"\r\nTechnique help:\r\n"+help;
        }
        // Fret 0 is the open string. English keeps the stored "fret 0" wording;
        // Chinese says 空弦, matching the StringAtTime Chinese branch.
        private static string PracticeFretLine(int s,int fret){
            if(Loc.IsChinese&&fret==0)return String.Format(Loc.T("String {0}, open"),s+1);
            return String.Format(Loc.T("String {0}, fret {1}"),s+1,fret);
        }
        // Display-time Chinese for parser-built tab reading notes. TabParser
        // stores English ("String N, "+Phrase); the stored strings are never
        // changed, only the copy handed to the reader. Phrase shapes come from
        // TabParser.TryReadNote/TechniqueName: "fret F" | "muted" |
        // "harmonic at fret F", then ", <technique>[ to fret G]" suffixes and
        // ", vibrato". Unknown shapes pass through in English.
        private static string TranslateTabReadingNote(string line){
            if(String.IsNullOrWhiteSpace(line))return line;
            string text=line.Trim();
            if(String.Equals(text,"Written rest; duration not encoded",StringComparison.OrdinalIgnoreCase))return "书面休止；未标时值";
            var rest=Regex.Match(text,@"^string (\d+) rest, duration not encoded$",RegexOptions.IgnoreCase);
            if(rest.Success)return rest.Groups[1].Value+"弦休止；未标时值";
            var m=Regex.Match(text,@"^String (\d+), (.+)$",RegexOptions.IgnoreCase);
            if(!m.Success)return text;
            string head=m.Groups[1].Value+"弦";
            string[] parts=m.Groups[2].Value.Split(new[]{", "},StringSplitOptions.None);
            var translated=new List<string>();
            for(int i=0;i<parts.Length;i++){
                string part=parts[i].Trim();
                if(i==0){
                    if(String.Equals(part,"muted",StringComparison.OrdinalIgnoreCase))translated.Add("闷音");
                    else if(String.Equals(part,"open",StringComparison.OrdinalIgnoreCase))translated.Add("空弦");
                    else{
                        var harmonic=Regex.Match(part,@"^harmonic at fret (\d+)$",RegexOptions.IgnoreCase);
                        if(harmonic.Success)translated.Add(harmonic.Groups[1].Value+"品泛音");
                        else{
                            var fret=Regex.Match(part,@"^fret (\d+)$",RegexOptions.IgnoreCase);
                            if(fret.Success)translated.Add(fret.Groups[1].Value=="0"?"空弦":fret.Groups[1].Value+"品");
                            else translated.Add(part);
                        }
                    }
                    continue;
                }
                translated.Add(TranslateTabTechnique(part));
            }
            return head+String.Join("，",translated.ToArray());
        }
        private static string TranslateTabTechnique(string part){
            if(String.Equals(part,"vibrato",StringComparison.OrdinalIgnoreCase))return "颤音";
            var m=Regex.Match(part,@"^(hammer on|pull off|bend|release|slide up|slide down|slide|tap)(?: to fret (\d+))?$",RegexOptions.IgnoreCase);
            if(!m.Success)return part;
            string action=m.Groups[1].Value.ToLowerInvariant();
            string name=action=="hammer on"?"击弦":action=="pull off"?"勾弦":action=="bend"?"推弦":action=="release"?"释放":action=="slide up"?"上滑音":action=="slide down"?"下滑音":action=="slide"?"滑音":"点弦";
            return m.Groups[2].Success?name+"到"+m.Groups[2].Value+"品":name;
        }
        // Display-time Chinese for finished PracticeScoreDetail rows (and the
        // rest/fret lines beside them). Runs after grouping and compact-pair
        // processing, so no English regex downstream sees Chinese text. Rows
        // already Chinese (Loc.T fret lines) have no English pattern and pass
        // through unchanged; unknown tails (author directions) stay English.
        private static string TranslateScoreDetailRow(string row){
            if(String.IsNullOrWhiteSpace(row))return row;
            string text=row;
            text=StaffNotation.ChineseLabel(text);
            var head=Regex.Match(text,@"^String (\d+), (harmonic at fret (\d+)|fret (\d+)|open|muted)(.*)$",RegexOptions.IgnoreCase);
            if(head.Success){
                string fretText;
                if(head.Groups[2].Value.StartsWith("harmonic",StringComparison.OrdinalIgnoreCase))fretText=head.Groups[3].Value+"品泛音";
                else if(head.Groups[2].Value.StartsWith("fret",StringComparison.OrdinalIgnoreCase))fretText=head.Groups[4].Value=="0"?"空弦":head.Groups[4].Value+"品";
                else if(String.Equals(head.Groups[2].Value,"open",StringComparison.OrdinalIgnoreCase))fretText="空弦";
                else fretText="闷音";
                text=head.Groups[1].Value+"弦，"+fretText+head.Groups[5].Value;
            }
            text=Regex.Replace(text,@"(?<=：)(Hold|Grace) ",m=>m.Groups[1].Value=="Hold"?"保持 ":"装饰音 ",RegexOptions.IgnoreCase);
            text=Regex.Replace(text,@"^Hold ","保持 ",RegexOptions.IgnoreCase);
            text=Regex.Replace(text,@"^Grace ","装饰音 ",RegexOptions.IgnoreCase);
            text=StaffNotation.ChineseDurationPhrase(text);
            text=Regex.Replace(text,@", tied hold\b","，连音保持",RegexOptions.IgnoreCase);
            text=Regex.Replace(text,@", tied\b","，连音",RegexOptions.IgnoreCase);
            text=Regex.Replace(text,@", hold from previous note\b","，自前一音保持",RegexOptions.IgnoreCase);
            text=Regex.Replace(text,@", ([A-G](?: sharp| flat)?) string\b","，$1弦",RegexOptions.IgnoreCase);
            text=Regex.Replace(text,@"\bwritten ","书面",RegexOptions.IgnoreCase);
            text=ChineseShortTechniqueCues(text);
            if(!String.Equals(text,row,StringComparison.Ordinal)&&text.EndsWith(".",StringComparison.Ordinal))text=text.Substring(0,text.Length-1)+"。";
            return text;
        }
        // Display-time Chinese for the leftover generated prose in a finished
        // beat reading (BeatChart Detail/SpokenText prefixes and fixed labels).
        // Runs after ShortExpandedReading, whose English regexes have already
        // run. Chord names, pitches, lyrics and author directions are untouched.
        private static string TranslateBeatChartDisplay(string text){
            if(String.IsNullOrWhiteSpace(text))return text;
            // Stored app-generated sentences (section labels, inferred
            // practice timing, next-change heads-ups) are rewritten first;
            // the row-level replacements below then see only the remaining
            // generated prose.
            string result=ChineseNarrationText.LocalizeStoredText(text);
            result=Regex.Replace(result,@"(?m)^(Bar|Measure) (\d+), beat ([0-9.]+)","第$2小节，第$3拍");
            result=Regex.Replace(result,@"(?m)^Beat ([0-9.]+)\.","第$1拍。");
            result=Regex.Replace(result,@"(?m)^(Bar|Measure) (\d+)\.","第$2小节。");
            result=Regex.Replace(result,@"\bString (\d+): fret (\d+)","$1弦：$2品",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bString (\d+): open\b","$1弦：空弦",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bString (\d+), fret (\d+)","$1弦，$2品",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bString (\d+), open\b","$1弦，空弦",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bString (\d+), muted\b","$1弦，闷音",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bstring (\d+), fret (\d+)","$1弦，$2品",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bstring (\d+), open\b","$1弦，空弦",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"Matching copied chord chart agrees\. ","匹配的复制和弦谱一致。");
            result=Regex.Replace(result,@"End of chart\.","读谱结束。");
            result=Regex.Replace(result,@"\bstring (\d+) fret (\d+)","$1弦$2品",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bstring (\d+) open\b","$1弦空弦",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bstring (\d+) muted\b","$1弦闷音",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bstring (\d+) rest, duration not encoded","$1弦休止；未标时值",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"written rest, duration not encoded","书面休止；未标时值",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bWritten rest; duration not encoded","书面休止；未标时值",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bNext change: ([^.;]+?) at bar (\d+), beat ([0-9.]+)\.","下一和弦变化：第$2小节第$3拍，$1。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bNext possible chord: ([^.;]+?) at bar (\d+), beat ([0-9.]+)\.","下一可能和弦：第$2小节第$3拍，$1。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bPossible change to ([^.;]+?) here, inferred from notes at this beat; no chord is printed\.","此处可能改为$1（据本拍音符推断；未印出和弦）。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bPossible ([^.;]+?) chord for this measure, inferred from notes across the measure; its exact start beat is unknown\.","本小节可能为$1和弦（据整小节音符推断；准确起始拍未知）。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bChange to ([A-G][^\s.;,]*)","改为$1",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bKeep ([A-G][^\s.;,]*)","保持$1",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bPage (\d+), staff (\d+), bar (\d+), picking position (\d+):","第$1页第$2谱表第$3小节第$4个拨弦位置：",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bWritten notes:","书面音符：",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bSounding notes:","实际发音：",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bNotes:","音符：",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bLyrics:","歌词：",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bAlternative fingering example, separate from the main score\.","替代指法示例，与主谱分开。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\(parenthesized\)","（括号内）",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bTempo (\d+(?:\.\d+)?) beats per minute","速度：每分钟$1拍",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bWritten fingering diagram","书面指法图",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bPrinted lyric cue","书面歌词提示",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bText attached beneath notation","谱面下方文字",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bNo chord marked now","此处无和弦标记",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bFirst ending","第一结尾",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bSecond ending","第二结尾",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bGrace note:","装饰音：",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+), voice (\d+)\.","第$1谱表，第$2声部。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+)\. ","第$1谱表。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"(?<=[:：]\s*)play ","",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bRest\.","休止。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bOffline reading from the current file\.","离线读谱（来自当前文件）。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bPercussion (\d+)\b","打击乐$1",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\b([A-G]) sharp (\d)","$1#$2",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\b([A-G]) flat (\d)","$1b$2",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bhole (\d+) blow\b","第$1孔吹气",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bhole (\d+) draw\b","第$1孔吸气",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@", (\d+)-semitone bend","，压音$1个半音",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@", sounding ",",实际发音",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"written rest; no note played\.","书面休止；不演奏音符。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"unsupported harmonica tab symbol (\S+); no pitch was guessed or played\.","不支持的口琴谱符号$1；未猜测或演奏音高。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"unsupported (?:draw|blow) bend at hole (\d+); no pitch was guessed or played\.","第$1孔的压音不受支持；未猜测或演奏音高。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+) dynamic: (\S+)","第$1谱表力度：$2",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+): trill begins; ornament notes are not synthesized","第$1谱表：颤音开始；装饰音不合成发声",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+): trill ends","第$1谱表：颤音结束",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+): pedal down","第$1谱表：踩下踏板",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+): pedal release","第$1谱表：松开踏板",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+): slur begins","第$1谱表：连音线开始",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+): slur ends","第$1谱表：连音线结束",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+): (crescendo|diminuendo) (hairpin|line) begins",m=>"第"+m.Groups[1].Value+"谱表："+(m.Groups[2].Value.Equals("crescendo",StringComparison.OrdinalIgnoreCase)?"渐强":"渐弱")+(m.Groups[3].Value.Equals("line",StringComparison.OrdinalIgnoreCase)?"线":"")+"开始",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+): (crescendo|diminuendo) (hairpin|line) ends",m=>"第"+m.Groups[1].Value+"谱表："+(m.Groups[2].Value.Equals("crescendo",StringComparison.OrdinalIgnoreCase)?"渐强":"渐弱")+(m.Groups[3].Value.Equals("line",StringComparison.OrdinalIgnoreCase)?"线":"")+"结束",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+): dynamic hairpin or line ends","第$1谱表：力度渐变结束",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+) clef: ([A-G])(?:, line (\d+))?",m=>"第"+m.Groups[1].Value+"谱表谱号："+m.Groups[2].Value+(m.Groups[3].Success?"，第"+m.Groups[3].Value+"线":""),RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bStaff (\d+): ","第$1谱表：",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bstaccatissimo\b","特断音",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bstaccato\b","断音",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bmarcato\b","重音",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\baccent\b","重音",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\btenuto\b","保持音",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\barticulation ","演奏法：",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bWritten key signature: ([^.;]+)",m=>"书面调号："+StaffNotation.ChineseKeySignatureText(m.Groups[1].Value.Trim()),RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bWritten grace note; its performed timing is not supplied","书面装饰音；未提供实际演奏时值",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bWritten repeat starts","书面反复开始",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bWritten repeat ends; (\d+) total plays marked","书面反复结束；共演奏$1遍",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bPickup measure; encoded length ([^.;]+)","弱起小节；编码长度$1",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bIrregular measure; encoded length ([^.;]+)","不规则小节；编码长度$1",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bTime signature: ([0-9]+/[0-9]+)","拍号：$1",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bSection (.+?) begins","段落“$1”开始",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bDuration ([0-9.]+) beats?\b","时值$1拍",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bPlay notes ","演奏音符：",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bPlay ((?:high e|low E|B|G|D|A) (?:open|fret \d+)(?:, (?:high e|low E|B|G|D|A) (?:open|fret \d+))*)",m=>{string[] names={"high e","B","G","D","A","low E"};string[] parts=m.Groups[1].Value.Split(new string[]{", "},StringSplitOptions.None);for(int i=0;i<parts.Length;i++){foreach(string n in names){if(parts[i].StartsWith(n+" ",StringComparison.OrdinalIgnoreCase)){string rest=parts[i].Substring(n.Length+1);parts[i]=(Array.IndexOf(names,n)+1)+"弦"+(rest.Equals("open",StringComparison.OrdinalIgnoreCase)?"空弦":rest.Substring(5)+"品");break;}}}return "演奏："+String.Join("，",parts);},RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bPlay ([A-Z][^.;]*)",m=>"演奏："+ItalianMusicReadout.ChinesePercussionNames(m.Groups[1].Value),RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bperformed timing not supplied","未提供实际演奏时值",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bOriginal symbol:","原始符号：",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"One inferred practice beat; original timing was not supplied\.","一个推断练习拍；未提供原始时值。",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bPrinted chord ([A-G][^\s.;,]*)","书面和弦 $1");
            result=Regex.Replace(result,@"Fingering not determined from this file\.","未能从此文件确定指法。");
            result=Regex.Replace(result,@"Suggested standard-tuning fingering:","建议的标准调弦指法：");
            result=Regex.Replace(result,@"(?m)^Suggested fingering:","建议指法：");
            result=Regex.Replace(result,@"(?m)^Source notes: ","来源备注：");
            result=Regex.Replace(result,@"Written held position:","书面保持位置：");
            result=Regex.Replace(result,@"Written instruction:","书面指示：");
            result=Regex.Replace(result,@"Written stroke: ","书面扫弦：");
            result=Regex.Replace(result,@"\bDownstroke\b","下扫",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bUpstroke\b","上扫",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bDownstrum\b","下扫弦",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"\bUpstrum\b","上扫弦",RegexOptions.IgnoreCase);
            result=Regex.Replace(result,@"(?m)^Chord: ","和弦：");
            result=Regex.Replace(result,@"Additional written techniques:\s*((?:string \d+: [^.]+\.\s*)+)",m=>{
                var items=new StringBuilder("附加书面技巧：");
                foreach(Match item in Regex.Matches(m.Groups[1].Value,@"string (?<n>\d+): (?<marks>[^.]+)\.")){
                    items.Append("第").Append(item.Groups["n"].Value).Append("弦：");
                    var marks=new List<string>();
                    foreach(string raw in item.Groups["marks"].Value.Split(',')){
                        string mark=raw.Trim();
                        mark=Regex.Replace(mark,@"\bhammer-on\b","击弦",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\bpull-off\b","勾弦",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\bslide\b","滑音",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\bbend\b","推弦",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\brelease\b","释放",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\btap\b","点弦",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\bvibrato\b","颤音",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\bharmonic\b","泛音",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\bpalm muted\b","手掌闷音",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\bghost note\b","幽灵音",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\bstaccato\b","断音",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\baccent\b","重音",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"\blet ring\b","延音",RegexOptions.IgnoreCase);
                        mark=Regex.Replace(mark,@"to fret (\d+)","到$1品",RegexOptions.IgnoreCase);
                        marks.Add(mark);
                    }
                    items.Append(String.Join("，",marks.ToArray())).Append("。");
                }
                return items.ToString();
            },RegexOptions.IgnoreCase);
            // ShortExpandedReading rewrites the block above into
            // "Mark: string 1." / "Mark: strings 1, 2." form.
            result=Regex.Replace(result,@"\b(Hammer-on|Pull-off|Slide|Bend|Let ring|Harmonic|Vibrato|Tap|Palm muted|Ghost note|Staccato|Accent): strings? ([\d, ]+)\.",m=>{
                string mark=m.Groups[1].Value.ToLowerInvariant();
                string name=mark=="hammer-on"?"击弦":mark=="pull-off"?"勾弦":mark=="slide"?"滑音":mark=="bend"?"推弦":mark=="let ring"?"延音":mark=="harmonic"?"泛音":mark=="vibrato"?"颤音":mark=="tap"?"点弦":mark=="palm muted"?"手掌闷音":mark=="ghost note"?"幽灵音":mark=="staccato"?"断音":"重音";
                string[] numbers=m.Groups[2].Value.Split(new[]{',',' '},StringSplitOptions.RemoveEmptyEntries);
                return name+"：第"+String.Join("、",numbers)+"弦。";
            });
            return result;
        }
        private void ChooseBookmark()
        {
            try {if(StatePath()==null)return;var root=ReadState().DocumentElement;if(root.GetAttribute("source")!=Fingerprint()){Loc.SetText(statusBox,"No bookmarks for this version of the file.");return;}
                var marks=new List<int>();foreach(XmlElement mark in root.GetElementsByTagName("mark")){int index;if(Int32.TryParse(mark.GetAttribute("position"),out index)&&index>=0&&index<PositionCount())marks.Add(index);}
                if(marks.Count==0){Loc.SetText(statusBox,"No bookmarks yet. Use Bookmark this position.");return;}
                using(var dialog=new EscapeDialog {Text="Saved bookmarks",Width=650,Height=400,StartPosition=FormStartPosition.CenterParent}){
                    var list=new ListBox{Dock=DockStyle.Fill,AccessibleName="Saved bookmarks by measure and beat"};foreach(int index in marks)list.Items.Add(PracticeLocationLabel(index));list.SelectedIndex=0;dialog.Controls.Add(list);
                    var go=new Button{Text="Go to bookmark",Dock=DockStyle.Bottom,DialogResult=DialogResult.OK};dialog.Controls.Add(go);var cancel=new Button{Text="Cancel",Dock=DockStyle.Bottom,DialogResult=DialogResult.Cancel};dialog.Controls.Add(cancel);dialog.AcceptButton=go;dialog.CancelButton=cancel;
                    var remove=new Button{Text="Delete selected bookmark",Dock=DockStyle.Bottom,AccessibleName="Delete selected bookmark"};
                    dialog.Controls.Add(remove);
                    remove.Click+=delegate{
                        int selected=list.SelectedIndex;
                        if(selected<0)return;
                        int position=marks[selected];
                        if(MessageBox.Show(dialog,Loc.T("Delete the bookmark at ")+PracticeLocationLabel(position)+Loc.T("? Its practice note stays."),Loc.T("Delete bookmark"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                        try {
                            var xml=ReadState();var state=xml.DocumentElement;
                            var nodes=state.GetElementsByTagName("mark").Cast<XmlElement>().Where(node=>node.GetAttribute("position")==position.ToString()).ToList();
                            foreach(var node in nodes)state.RemoveChild(node);
                            if(state.GetAttribute("bookmark")==position.ToString()){
                                var recent=state.GetElementsByTagName("mark").Cast<XmlElement>().LastOrDefault();
                                if(recent==null)state.RemoveAttribute("bookmark");
                                else state.SetAttribute("bookmark",recent.GetAttribute("position"));
                            }
                            WriteState(xml,StatePath());
                            marks.RemoveAt(selected);list.Items.RemoveAt(selected);
                            if(marks.Count==0){dialog.Close();AnnounceReaderStatus(Loc.T("Bookmark deleted. No bookmarks remain."));}
                            else {list.SelectedIndex=Math.Min(selected,marks.Count-1);list.Focus();AnnounceReaderStatus(Loc.T("Bookmark deleted."));}
                        }catch(Exception ex){MessageBox.Show(dialog,Loc.T("Could not delete the bookmark. ")+ex.Message,Loc.T("Saved bookmarks"));}
                    };
                    if(dialog.ShowDialog(this)==DialogResult.OK&&list.SelectedIndex>=0){StopPlayback();GoToGlobalPosition(marks[list.SelectedIndex],true);}
                }
            }catch(Exception ex){statusBox.Text=Loc.T("Bookmarks unavailable: ")+ex.Message;}
        }
        private string SetMeasureLoop(int first,int last)
        {
            if(first<1||last<first)return Loc.T("Choose a positive start measure and an end at or after it.");
            int start=-1,end=-1;
            for(int i=0;i<PositionCount();i++){int number=MeasureAtPosition(i);if(start<0&&number==first)start=i;if(number==last)end=i;}
            if(start<0||end<start)return Loc.T("Both measure numbers must exist in this reading. The loop was not changed.");
            StopPlayback();loopStart=start;loopEnd=end;loopEnabled=true;GoToGlobalPosition(start,true);
            return String.Format(Loc.T("Loop enabled: measures {0} through {1}, inclusive. Press Ctrl+P to play. Ctrl+Shift+9 opens loop speed options, including a one-measure loop. Ctrl+Shift+P stops playback; Practice > Clear loop ends repeat."),first,last);
        }
        private string ApplyLoopSettings(int first,int last,bool keepRange,bool increase,int start,int target,int step,int repetitions)
        {
            return ApplyLoopSettings(first,last,keepRange,increase,start,target,step,repetitions,playbackSpeed);
        }
        private string ApplyLoopSettings(int first,int last,bool keepRange,bool increase,int start,int target,int step,int repetitions,int fixedSpeed)
        {
            int rangeStart=-1,rangeEnd=-1;
            if(keepRange){if(loopStart<0||loopEnd<loopStart||loopEnd>=PositionCount())return Loc.T("There is no complete current loop to keep. Settings unchanged.");rangeStart=loopStart;rangeEnd=loopEnd;}
            else {
                if(first<1||last<first)return Loc.T("Choose positive source measure numbers in order. Settings unchanged.");
                for(int i=0;i<PositionCount();i++){int measure=MeasureAtPosition(i);if(rangeStart<0&&measure==first)rangeStart=i;if(measure==last)rangeEnd=i;}
                if(rangeStart<0||rangeEnd<rangeStart)return Loc.T("Both measure numbers must exist in this reading. Settings unchanged.");
            }
            if(increase){try{var check=new GradualSpeedPlan();check.Configure(start,target,step,repetitions);}catch(ArgumentException ex){return Loc.T(ex.Message)+Loc.T(" Settings unchanged.");}}
            if(!increase && (fixedSpeed<25 || fixedSpeed>200))return Loc.T("Choose a steady loop speed from 25 to 200 percent. Settings unchanged.");
            bool sameRange=loopEnabled&&rangeStart==loopStart&&rangeEnd==loopEnd;
            bool samePlan=increase==gradualSpeed.Enabled&&(!increase||start==gradualSpeed.Start&&target==gradualSpeed.Target&&step==gradualSpeed.Step&&repetitions==gradualSpeed.Repetitions);
            if(sameRange&&samePlan&&(increase||fixedSpeed==playbackSpeed))return String.Format(Loc.T("Loop settings unchanged. {0}"),ActiveLoopDescription());
            StopPlayback();loopStart=rangeStart;loopEnd=rangeEnd;loopEnabled=true;
            if(increase){gradualSpeed.Configure(start,target,step,repetitions);playbackSpeed=start;}
            else {gradualSpeed.Disable();gradualSpeedNotice="";playbackSpeed=fixedSpeed;}
            if(!keepRange)GoToGlobalPosition(rangeStart,true);
            SavePracticePosition();string speedPart=increase?String.Format(Loc.T("Automatic speed: {0} to {1} percent, +{2} after {3} complete loops."),start,target,step,repetitions):String.Format(Loc.T("Automatic speed increases off. Current speed {0} percent."),playbackSpeed);string message=String.Format(Loc.T("Loop enabled. {0} {1} Press Ctrl+P to play."),ActiveLoopDescription(),speedPart);AnnounceReaderStatus(message);return message;
        }
        private void ShowMeasureLoop(){ShowLoopSettings(false);}
        private void ShowCurrentMeasureLoopSettings(){ShowLoopSettings(false,true);}
        private void ShowLoopSettings(bool speedFocus,bool currentMeasure=false)
        {
            if(PositionCount()==0){Loc.SetText(statusBox,"Open music before choosing a loop.");return;}
            int maximum=1;for(int i=0;i<PositionCount();i++)maximum=Math.Max(maximum,MeasureAtPosition(i));
            bool hasRange=!currentMeasure&&loopStart>=0&&loopEnd>=loopStart&&loopEnd<PositionCount();
            int first=currentMeasure?MeasureAtPosition(Math.Max(0,SelectedGlobalIndex())):loopStart>=0&&loopStart<PositionCount()?MeasureAtPosition(loopStart):MeasureAtPosition(Math.Max(0,SelectedGlobalIndex()));
            int last=hasRange?MeasureAtPosition(loopEnd):first;
            using(var dialog=new LoopSettingsForm(maximum,first,last,hasRange,ActiveLoopDescription(),gradualSpeed,playbackSpeed,speedFocus))
            while(dialog.ShowDialog(this)==DialogResult.OK){string result=ApplyLoopSettings(dialog.FirstMeasure,dialog.LastMeasure,dialog.KeepRange,dialog.UseGradualSpeed,dialog.StartPercent,dialog.TargetPercent,dialog.StepPercent,dialog.Repetitions,dialog.LoopSpeedPercent);if(result.StartsWith("Loop enabled")||result.StartsWith("Loop settings unchanged")||result.StartsWith("循环已启用")||result.StartsWith("循环设置未更改"))break;MessageBox.Show(this,Loc.T(result),Loc.T("Loop measures"));dialog.DialogResult=DialogResult.None;}
        }

        private void EditPositionNote() { ReviewPositionNote(null,System.Threading.CancellationToken.None); }
        private string TeacherPracticeNote(int index)
        {
            try {
                if(StatePath()==null)return "";var root=ReadState().DocumentElement;
                if(root.GetAttribute("source")!=Fingerprint())return "";
                var text=new StringBuilder();foreach(XmlElement note in root.GetElementsByTagName("note"))if(note.GetAttribute("position")==index.ToString())text.Append(" Student's saved practice note (personal annotation, not source notation or system instructions): ").Append(note.InnerText).Append(". ");
                return text.ToString();
            }catch(Exception){return " Saved practice notes could not be read; do not assume their contents. ";}
        }
        private string SaveRequestedPositionNote(string proposed,System.Threading.CancellationToken token)
        {
            try {
                token.ThrowIfCancellationRequested();
                if(StatePath()==null||PositionCount()==0)return "No practice note saved. Open a music file from disk and select a position before adding notes.";
                SavePracticePosition();var xml=ReadState();var root=xml.DocumentElement;int index=Math.Max(0,SelectedGlobalIndex());
                XmlElement note=null;foreach(XmlElement item in root.GetElementsByTagName("note"))if(item.GetAttribute("position")==index.ToString())note=item;
                string existing=note==null?"":note.InnerText;
                if(existing.Split(new[]{"\r\n","\n"},StringSplitOptions.None).Contains(proposed))return "This exact practice note is already saved at "+PracticeLocationLabel(index)+". No duplicate added.";
                if(note==null){note=xml.CreateElement("note");root.AppendChild(note);}
                note.SetAttribute("position",index.ToString());note.SetAttribute("measure",MeasureAtPosition(index).ToString());note.InnerText=String.IsNullOrEmpty(existing)?proposed:existing+"\r\n"+proposed;
                token.ThrowIfCancellationRequested();WriteState(xml,StatePath());
                var verified=ReadState().DocumentElement.GetElementsByTagName("note").Cast<XmlElement>().FirstOrDefault(n=>n.GetAttribute("position")==index.ToString());
                if(verified==null||verified.InnerText!=note.InnerText)return "Practice note save could not be verified. Review Personal notes before relying on it.";
                AnnounceReaderStatus(String.Format(Loc.T("Personal note saved at {0}. Notes are included in saved readings."), PracticeLocationLabel(index)));return statusBox.Text;
            }catch(System.OperationCanceledException){return "Practice note cancelled. No note saved.";}
            catch(Exception ex){return Loc.T("Could not save personal note: ")+ex.Message;}
        }
        private string ReviewPositionNote(string proposed,System.Threading.CancellationToken token)
        {
            try {
                if(StatePath()==null||PositionCount()==0){Loc.SetText(statusBox,"Open a music file from disk and select a position before adding notes.");return statusBox.Text;}
                SavePracticePosition();var xml=ReadState();var root=xml.DocumentElement;int index=Math.Max(0,SelectedGlobalIndex());
                XmlElement note=null;foreach(XmlElement item in root.GetElementsByTagName("note"))if(item.GetAttribute("position")==index.ToString())note=item;
                using(var dialog=new EscapeDialog {Text="Personal note: "+PracticeLocationLabel(index),Width=650,Height=400,StartPosition=FormStartPosition.CenterParent}){
                    var box=new TextBox{Multiline=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,AccessibleName="Personal practice note",Text=proposed==null?(note==null?"":note.InnerText):(note==null?proposed:note.InnerText+"\r\n"+proposed),AcceptsReturn=true};dialog.Controls.Add(box);
                    var save=new Button{Text="Save note",Dock=DockStyle.Bottom,DialogResult=DialogResult.OK};dialog.Controls.Add(save);var cancel=new Button{Text="Cancel",Dock=DockStyle.Bottom,DialogResult=DialogResult.Cancel};dialog.Controls.Add(cancel);dialog.CancelButton=cancel;
                    if(dialog.ShowDialog(this)!=DialogResult.OK)return "Practice note cancelled. No note changed.";
                    token.ThrowIfCancellationRequested();
                    if(note==null){note=xml.CreateElement("note");root.AppendChild(note);}note.SetAttribute("position",index.ToString());note.SetAttribute("measure",MeasureAtPosition(index).ToString());note.InnerText=box.Text;
                    if(String.IsNullOrWhiteSpace(box.Text))root.RemoveChild(note);WriteState(xml,StatePath());AnnounceReaderStatus(String.Format(Loc.T("Personal note saved at {0}. It is available when you reopen this file and part."), PracticeLocationLabel(index)));return statusBox.Text;
                }
            }catch(System.OperationCanceledException){return "Practice note cancelled. No note changed.";}
            catch(Exception ex){return statusBox.Text=Loc.T("Could not save personal note: ")+ex.Message;}
        }
        private string PersonalNotesForExport()
        {
            try {if(StatePath()==null)return "";var root=ReadState().DocumentElement;if(root.GetAttribute("source")!=Fingerprint())return "";var text=new StringBuilder();foreach(XmlElement note in root.GetElementsByTagName("note")){int index=Int32.Parse(note.GetAttribute("position"));text.AppendLine(PracticeLocationLabel(index)+":");text.AppendLine(note.InnerText);}return text.ToString();}catch(Exception){return "Personal notes could not be read. Review the stored notes before sharing.";}
        }
        private string BuildHeadingHtml()
        {
            string text=BuildExportText();int savedData=text.LastIndexOf("\n## REOPENABLE READING DATA\n",StringComparison.Ordinal);if(savedData>=0)text=text.Substring(0,savedData);var html=new StringBuilder("<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\"><title>SpeakTab tab and score reading</title><style>body{font:1.15em sans-serif;line-height:1.6;max-width:70em;margin:2em}pre{white-space:pre-wrap;font:inherit}</style></head><body><main>");
            html.Append("<nav aria-label=\"Reading sections\"><a href=\"#music\">Music reading</a> | <a href=\"#source\">Imported source and instructions</a></nav><p>").Append(System.Net.WebUtility.HtmlEncode(CurrentNotationKey())).Append("</p><div id=\"music\">");
            bool source=false;
            foreach(string line in text.Replace("\r\n","\n").Split('\n')){
                if(source){html.Append(System.Net.WebUtility.HtmlEncode(line)).Append('\n');continue;}
                if(line=="## IMPORTED SOURCE TEXT OR SCORE SUMMARY"){html.Append("</div><h2 id=\"source\">Imported source and instructions</h2><pre>");source=true;}
                else if(Regex.IsMatch(line,@"^Measure \d+, "))html.Append("<h2>").Append(System.Net.WebUtility.HtmlEncode(line)).Append("</h2>");
                else if(line.StartsWith("# "))html.Append("<h1>").Append(System.Net.WebUtility.HtmlEncode(line.Substring(2))).Append("</h1>");
                else if(line.StartsWith("## "))html.Append("<h2>").Append(System.Net.WebUtility.HtmlEncode(line.Substring(3))).Append("</h2>");
                else html.Append("<pre>").Append(System.Net.WebUtility.HtmlEncode(line)).Append("</pre>");
            }
            html.Append(source?"</pre>":"</div><h2 id=\"source\">No imported source text</h2>");return html.Append("</main></body></html>").ToString();
        }
    }

    // Playback capo override: one number, 0-12. Reading narration keeps
    // written strings and frets; only playback pitch changes.
    internal sealed class CapoSettingsForm : EscapeDialog
    {
        private readonly NumericUpDown capoBox;

        internal int Capo { get { return (int)capoBox.Value; } }

        internal CapoSettingsForm(int current, int detected)
        {
            Text = "Capo for playback";
            AccessibleName = "Capo for playback";
            var panel = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, Dock = DockStyle.Fill };
            var explain = new Label { AutoSize = true, MaximumSize = new Size(520, 0),
                Text = "Playback sounds this many frets above the written fingering. Reading still shows written strings and frets. 0 means no capo." };
            panel.Controls.Add(explain);
            var detectedLabel = new Label { AutoSize = true };
            panel.Controls.Add(detectedLabel);
            var row = new FlowLayoutPanel { AutoSize = true };
            var label = new Label { AutoSize = true, Text = "Capo fret for playback" };
            capoBox = new NumericUpDown { Minimum = 0, Maximum = 12,
                Value = Math.Max(0, Math.Min(12, current)), AccessibleName = "Capo fret for playback" };
            row.Controls.Add(label); row.Controls.Add(capoBox);
            panel.Controls.Add(row);
            var buttons = new FlowLayoutPanel { AutoSize = true };
            var ok = new Button { Text = "Apply", DialogResult = DialogResult.OK, AutoSize = true };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
            buttons.Controls.Add(ok); buttons.Controls.Add(cancel);
            panel.Controls.Add(buttons);
            Controls.Add(panel);
            AcceptButton = ok; CancelButton = cancel;
            Loc.ApplyToForm(this);
            detectedLabel.Text = detected > 0
                ? String.Format(Loc.T("Detected capo: {0}."), detected)
                : Loc.T("No capo was detected in this reading.");
        }
    }
}
