using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.Automation;
namespace AccessibleGuitarTabReader
{
    // Keep a second native edit control from reporting the selected note again.
    // The full current text remains available to copy/voice routes at all times;
    // materialize it for native text navigation when the explanation receives focus.
    internal sealed class ReaderExplanationBox : TextBox
    {
        private string currentText = String.Empty;
        private bool materializing;
        private const string Prompt = "Press Tab from the score to read the beat attributes.";
        private static string PromptText
        {
            get { return AppLocale.Text("reader.explanation.prompt", Prompt); }
        }
        public override string Text
        {
            get { return materializing ? base.Text : currentText ?? String.Empty; }
            set { currentText = value ?? String.Empty; if (Focused) Materialize(currentText); }
        }
        private void Materialize(string value)
        {
            materializing = true;
            try { base.Text = value; } finally { materializing = false; }
        }
        public new int TextLength { get { return Text.Length; } }
        public new void Clear() { Text = String.Empty; }
        protected override void OnEnter(EventArgs e)
        {
            Materialize(Text);
            SelectionStart = 0; SelectionLength = 0;
            base.OnEnter(e);
        }
        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            Materialize(PromptText);
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Materialize(Focused ? Text : PromptText);
        }
    }
    // Announce only explicit operation results, not every score-selection update.
    internal sealed class ReaderStatusBox : TextBox
    {
        // Status messages are English literals at their call sites. Translate
        // exact catalog entries at display time; dynamic messages with file
        // names or counts keep their English wording until they are localized
        // with a semantic key.
        public override string Text
        {
            get { return base.Text; }
            set { base.Text = AppLocale.UiTextLoose(value); }
        }
        private string liveCueDescription;
        public void BeginLiveCues()
        {
            if (liveCueDescription != null) return;
            liveCueDescription = AccessibleDescription ?? String.Empty;
            AccessibleDescription = String.Empty;
        }
        public void EndLiveCues()
        {
            if (liveCueDescription == null) return;
            AccessibleDescription = liveCueDescription;
            liveCueDescription = null;
        }
        public void Announce(string message)
        {
            string text = AppLocale.UiTextLoose(message);
            Text=text;AccessibleName=text;AccessibleRole=AccessibleRole.Alert;
            AccessibilityNotifyClients(AccessibleEvents.NameChange,-1);
            AccessibilityNotifyClients(AccessibleEvents.ValueChange,-1);
            AccessibilityNotifyClients(AccessibleEvents.SystemAlert,-1);
        }
        protected override void OnTextChanged(EventArgs e)
        {
            AccessibleName=AppLocale.Text("reader.status.name","Reader status");AccessibleRole=AccessibleRole.Text;base.OnTextChanged(e);
        }
    }
    // Dedicated UIA live region for live chord cues. Keeping it separate from
    // the status box preserves normal status alerts and lets NVDA speak the
    // chord text without appending the localized Alert role word.
    internal sealed class LiveChordRegion : Label, IAutomationLiveRegion
    {
        public LiveChordRegion()
        {
            AutoSize = false;
            Size = new Size(1, 1);
            TabStop = false;
            AccessibleRole = AccessibleRole.StaticText;
            LiveSetting = AutomationLiveSetting.Off;
        }
        public void Announce(string message)
        {
            string text = AppLocale.UiTextLoose(message);
            LiveSetting = AutomationLiveSetting.Off;
            Text = text;
            AccessibleName = text;
            LiveSetting = AutomationLiveSetting.Assertive;
            try { AccessibilityObject.RaiseLiveRegionChanged(); }
            catch (InvalidOperationException) { }
        }
    }
    public partial class ReaderForm
    {
        private string userProvidedTuning = String.Empty;
        private bool userTuningEdited;
        private void AnnounceReaderStatus(string message) { ((ReaderStatusBox)statusBox).Announce(message); }
        private void AnnounceLiveMessage(string message)
        {
            string text = AppLocale.UiTextLoose(message);
            statusBox.Text = text;
            statusBox.AccessibleName = text;
            if (liveChordRegion != null) liveChordRegion.Announce(text);
        }
        private void AnnounceLiveChord(string chord) { AnnounceLiveMessage(chord); }
        private BeatChart compactAvailabilityChart;
        private int compactAvailabilityCount = -1;
        private bool compactAvailability;
        private bool CompactPairsAvailable()
        {
            if (beatChart == null) return document != null && document.Events.Count > 0;
            if (!Object.ReferenceEquals(compactAvailabilityChart, beatChart) || compactAvailabilityCount != beatChart.Beats.Count)
            {
                compactAvailability = StaffNotation.HasSuppliedFrets(beatChart);
                compactAvailabilityChart = beatChart;
                compactAvailabilityCount = beatChart.Beats.Count;
            }
            return compactAvailability;
        }
        private bool CompactPairsActive { get { return compactReading && CompactPairsAvailable(); } }
        private void FocusCurrentExplanation()
        {
            explicitFullBeatDetails=false;
            OnSelectionChanged(this,EventArgs.Empty);
            detailBox.AccessibleName=CompactPairsActive?"Compact string-fret explanation":conciseReading?"Concise explanation of current notes":"Full description of current beat";
            if(!conciseReading&&!CompactPairsActive)detailBox.Text=FullBeatDescription(SelectedGlobalIndex());
            detailBox.SelectionStart=0;detailBox.SelectionLength=0;
            selectedStyleExplanationFocus=true;
            try{detailBox.Focus();}finally{selectedStyleExplanationFocus=false;}
            detailBox.ScrollToCaret();
        }
        private void FocusMusicSource()
        {
            SetSourceVisible(true);sourceBox.Focus();sourceBox.SelectionStart=0;sourceBox.SelectionLength=0;sourceBox.ScrollToCaret();
        }
        private void FocusFullBeatDescription()
        {
            explicitFullBeatDetails=true;
            detailBox.Text=FullBeatDescription(SelectedGlobalIndex());
            detailBox.AccessibleName = "Beat attributes";
            detailBox.SelectionStart=0;detailBox.SelectionLength=0;detailBox.Focus();detailBox.ScrollToCaret();
        }
        private void SetReadingStyle(bool concise,bool compact)
        {
            if (compact && !CompactPairsAvailable())
            {
                AnnounceReaderStatus("This score has no supplied string and fret notation. Read its notes with Full or Concise explanations.");
                return;
            }
            int position=Math.Max(0,SelectedGlobalIndex());
            conciseReading=concise;compactReading=compact;
            SavePracticePreferences();RebuildMeasureChoices(position);
            OnSelectionChanged(this,EventArgs.Empty);
            detailBox.SelectionStart=0;detailBox.SelectionLength=0;detailBox.ScrollToCaret();
            AnnounceReaderStatus((compact?"Compact string-fret pairs":concise?"Concise explanations":"Full explanations")+" selected. Ctrl+3 collects this beat in readable text. Navigation gives essential musical facts; full details collect simultaneous and continuing context.");
        }
        private string ImportedTuningDescription()
        {
            if(beatChart!=null&&StaffNotation.Instrument(beatChart)=="Voice")return "Vocal part. Guitar string and fret labels do not apply.";
            if(beatChart==null)return "No imported part is open. Ctrl+4 selects tuning for editable text tabs.";
            var text=new StringBuilder();
            text.AppendLine("Selected part: "+(String.IsNullOrWhiteSpace(beatChart.SelectedPartName)?"Unnamed part":beatChart.SelectedPartName)+".");
            int before=text.Length;
            AppendShortReadingMetadata(text,true,reportTuningAvailability:true);
            if(text.Length==before)
                text.AppendLine(IsFrettedPart() ? "The score does not supply string tuning." :
                    "No source string tuning applies to this selected part.");
            if(!String.IsNullOrWhiteSpace(userProvidedTuning))
                text.AppendLine("User-provided tuning note, not supplied by the score: "+userProvidedTuning+
                    ". This note does not change score playback pitches.");
            return text.ToString();
        }
        private bool ImportedSourceTuningKnown()
        {
            if(beatChart==null)return false;
            string source=beatChart.SourceText??String.Empty;
            return beatChart.TuningIsSupplied || !beatChart.TuningProvenanceRecorded &&
                (source.Contains("Tuning, high to low MIDI notes:") ||
                 source.Contains("Guitar tuning comes from the score;"));
        }
        private bool IsFrettedPart()
        {
            if(beatChart==null)return false;
            string instrument=StaffNotation.Instrument(beatChart);
            if(instrument=="Voice" || instrument=="Piano/keyboard")return false;
            string part=StaffNotation.DisplayInstrument(beatChart);
            if(StaffNotation.IsNonFrettedInstrumentName(part))return false;
            return StaffNotation.HasSuppliedFrets(beatChart) ||
                beatChart.SourceStaffClefs.Any(c=>String.Equals(c.Sign,"TAB",StringComparison.OrdinalIgnoreCase)) ||
                instrument=="Guitar" || StaffNotation.IsFrettedInstrumentName(part);
        }
        private bool CanEnterStructuredTuning()
        { return IsFrettedPart() && !ImportedSourceTuningKnown(); }
        private string TextTabSourceTuningDescription(out bool known)
        {
            known=false;
            string source=sourceBox.Text??String.Empty;
            TabDocument parsed=null;
            try { parsed=TabParser.Parse(source); }
            catch(FormatException) { /* The edit is not a reliable source for string tuning. */ }
            string supplied=String.Empty;
            if(parsed!=null&&parsed.HasPrintedStringLabels&&parsed.StringLabels!=null)
            {
                known=true;
                supplied="Printed source string labels, high to low: "+
                    String.Join(", ",parsed.StringLabels)+
                    ". These labels establish the note names; their octaves are estimated near standard guitar tuning.";
            }
            else if(parsed!=null)
            {
                int[] written=null;string notice=String.Empty;
                foreach(string line in source.Replace("\r\n","\n").Split('\n'))
                    if(WrittenTabTuning.TryHeader(line,out written,out notice))break;
                if(written!=null)
                {
                    known=true;
                    supplied="Source-supplied tuning, high to low: "+
                        String.Join(", ",written.Select(n=>NoteName(n)).ToArray())+". "+notice;
                }
            }
            if(supplied.Length==0)
                supplied="Source tuning cannot be determined from this text reading.";
            return supplied;
        }
        private string TextTabTuningDescription()
        {
            bool known;
            string supplied=TextTabSourceTuningDescription(out known);
            int[] playback;string error;
            string setting=TryGetTuning(out playback,out error)
                ?"Current playback tuning setting, high to low: "+
                    String.Join(", ",playback.Select(n=>NoteName(n)).ToArray())+"."
                :"Current playback tuning setting is invalid: "+error;
            return supplied+"\r\n"+setting+
                (String.IsNullOrWhiteSpace(userProvidedTuning)?String.Empty:
                    "\r\nUser-provided tuning, not supplied by the source: "+userProvidedTuning+". The current playback setting is listed separately above.")+
                " This playback setting is separate from what the source supplies.\r\n"+
                "If source tuning is unknown, you can enter a user-provided tuning. Choose Edit playback tuning to change the practice sound separately, or Close to keep it.";
        }
        private void ResetUserTuning()
        { userProvidedTuning=String.Empty;userTuningEdited=false; }
        private void SetTextPlaybackTuning(int[] openPitches)
        {
            if(openPitches==null||openPitches.Length!=6)return;
            customTuningBox.Text=String.Join(" ",openPitches.Select(note=>NoteName(note).Replace(" sharp ","#").Replace(" ","")).ToArray());
            tuningBox.SelectedIndex=3;
            customTuningBox.Enabled=true;
            int[] sounding;string error;
            if(TryGetTuning(out sounding,out error)){openMidiNotes=sounding;RefreshEventNames();}
        }
        private void RestoreUserTuning(SavedReadingData saved)
        {
            if(saved==null||String.IsNullOrWhiteSpace(saved.UserProvidedTuning))return;
            userProvidedTuning=saved.UserProvidedTuning.Trim();userTuningEdited=false;
            if(beatChart==null && tuningBox.Enabled && saved.Tuning!=null && saved.Tuning.Length==6)
            {
                int[] open=saved.Tuning.Select(note=>note-textCapo).ToArray();
                if(open.All(note=>note>=0&&note<=127))SetTextPlaybackTuning(open);
            }
        }
        private void FocusCurrentTuning()
        {
            bool editable=beatChart==null&&tuningBox.Enabled;
            bool known=false;
            string description=editable?TextTabTuningDescription():ImportedTuningDescription();
            if(editable)TextTabSourceTuningDescription(out known);
            bool canEnter=editable?!known:CanEnterStructuredTuning();
            using(var dialog=new TuningInformationDialog(description,editable,canEnter,userProvidedTuning))
            {
                DialogResult choice=dialog.ShowDialog(this);
                if(choice==DialogResult.Yes)
                {
                    userProvidedTuning=dialog.UserEntry;userTuningEdited=true;
                    if(editable)SetTextPlaybackTuning(dialog.UserPitches);
                    string result=editable
                        ?"User-provided tuning applied to text-tab practice playback. "+dialog.UserNotice
                        :"User-provided tuning note retained for this reading. Score playback pitches are unchanged.";
                    result+=" Press Ctrl+S, choose Text in Save as type, and save this reading and tuning for reopening. The original score is unchanged.";
                    AnnounceReaderStatus(result);
                }
                else if(choice==DialogResult.OK&&editable)
                {
                    RevealReaderRow(tuningBox,9,42);
                    tuningBox.AccessibleName="Playback tuning selector";
                    tuningBox.AccessibleDescription="Changes practice playback only. The preceding Tuning report states whether the source supplies a tuning.";
                    tuningBox.Focus();
                }
            }
        }
        private string ActiveLoopDescription()
        {
            if(loopStart<0||loopStart>=PositionCount())return "Loop off. No start or end is set.";
            if(loopEnd<loopStart||loopEnd>=PositionCount())return "Loop off. Start: "+PracticeLocationLabel(loopStart)+". End not set.";
            return "Loop "+(loopEnabled?"active":"off")+". From "+PracticeLocationLabel(loopStart)+" through "+PracticeLocationLabel(loopEnd)+", inclusive.";
        }
        private double CurrentPlaybackQuarter()
        { int index=SelectedGlobalIndex();return beatChart!=null&&index>=0&&index<beatChart.Beats.Count?Math.Max(0,beatChart.Beats[index].PlaybackQuarter):0; }
        private void ShowVoiceModeHelp()
        {
            using(var dialog=new HelpForm(VoiceModeHelp,AppLocale.Language=="it-IT"?"SpeakTab - Strumenti vocali":"SpeakTab - Speech tools",AppLocale.Language=="it-IT"?"Strumenti vocali e Aiuto":"Speech tools and central Help"))dialog.ShowDialog(this);
        }
        private const string EnglishVoiceModeHelp = "SPEAKTAB SPEECH TOOLS\n\nWritten ChatGPT (Alt+C) answers typed questions in text. F4 connects the saved ChatGPT account for written questions and default in-app repair. F5 focuses the written question; Enter sends it; F6 focuses the full answer. It can use the current local guide, keyboard reference and focused-control help to answer how-to questions. Ctrl+Alt+S controls optional local Windows read-aloud. Check named actions with F1 focused-control help or Ctrl+Alt+P Find a command.\n\nAI teacher (Alt+A) is a separate live spoken lesson. Ctrl+Shift+K opens the masked OpenAI API key, Remember, AI voice, microphone and speed in one Save/Cancel dialog. F8 starts its conversation and microphone; F9 ends both. A saved ChatGPT account sign-in is not the teacher key. Provider charges can apply. Ctrl+2 returns to music without ending a running lesson; Escape, Close chat or closing the chat window stops it.\n\nVoice control (Alt+V) recognizes supported fixed app commands locally. Ctrl+Alt+L toggles listening. Ctrl+Shift+X opens the exact phrase list through Help. Say go to measure twelve, loop measures four through eight, play, stop music, slower, faster or normal speed. Say stop listening or press Ctrl+Alt+L while on to stop. It needs Windows English speech recognition and microphone permission, but no AI account. Results remain text for a screen reader or Braille display.\n\nF12 quiets automatic playback announcements only; it does not end music, a teacher conversation or microphone listening. Help (Alt+H) holds the User guide, Guided tutorials, Keyboard reference and Find a command. F1 opens help for the focused control.";
        public static string VoiceModeHelp { get { return AppLocale.ComposerReferenceText("speech.tools", EnglishVoiceModeHelp); } }
    }
    internal sealed class TuningInformationDialog : EscapeDialog
    {
        internal string UserEntry {get;private set;}
        internal int[] UserPitches {get;private set;}
        internal string UserNotice {get;private set;}
        internal TuningInformationDialog(string description,bool editable,bool allowEntry,string previousEntry)
        {
            Text="SpeakTab - Tuning";AccessibleName=Text;
            StartPosition=FormStartPosition.CenterParent;
            Size=new Size(760,480);MinimumSize=new Size(520,340);
            Font=new Font("Segoe UI",10F);
            var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=allowEntry?5:2};
            layout.RowStyles.Add(new RowStyle(SizeType.Percent,100F));
            if(allowEntry)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute,34F));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute,42F));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute,66F));
            }
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,56F));
            var body=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,
                Dock=DockStyle.Fill,Text=description,AccessibleName="Tuning and source availability",
                AccessibleRole=AccessibleRole.Text};
            layout.Controls.Add(body,0,0);
            TextBox entry=null;
            TextBox feedback=null;
            if(allowEntry)
            {
                var label=new Label{Text="User-provided tuning (high to low):",Dock=DockStyle.Fill,
                    TextAlign=ContentAlignment.BottomLeft};
                layout.Controls.Add(label,0,1);
                entry=new TextBox{Dock=DockStyle.Fill,MaxLength=120,Text=previousEntry??String.Empty,
                    AccessibleName="User-provided tuning, high to low",
                    AccessibleDescription=editable
                        ?"Type Standard, Drop D, DADGAD, half step down, or six high-to-low note names such as E B G D A E. Octaves may be supplied. This changes text-tab practice playback."
                        :"Type a tuning name or known string notes for this part. This user note is saved with the reading and does not change score playback."};
                layout.Controls.Add(entry,0,2);
                feedback=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,
                    AccessibleName="Tuning entry guidance and validation",
                    Text=editable
                        ?"Enter six string notes high to low, or a supported tuning name. Missing octaves are inferred near standard guitar tuning and disclosed after you use the entry."
                        :"This is your note, not tuning supplied by the score. Score playback pitches stay unchanged."};
                layout.Controls.Add(feedback,0,3);
            }
            var buttons=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft};
            var close=new Button{Text="Close",DialogResult=DialogResult.Cancel,Width=110};
            buttons.Controls.Add(close);CancelButton=close;
            if(editable)
            {
                var edit=new Button{Text="Edit playback tuning",DialogResult=DialogResult.OK,Width=180};
                buttons.Controls.Add(edit);
            }
            if(allowEntry)
            {
                var input=entry;
                var response=feedback;
                var use=new Button{Text=editable?"Use entered tuning":"Use entered tuning note",Width=180};
                use.Click+=delegate
                {
                    string value=(input.Text??String.Empty).Trim();
                    string error=null;
                    int[] pitches=null;string notice=String.Empty;
                    if(value.Length==0)error="Type the tuning you know, or choose Close to leave it unchanged.";
                    else if(value.Length>120||value.Any(Char.IsControl))error="Keep the tuning on one line within 120 characters.";
                    else if(editable&&!UserTuningInput.TryText(value,out pitches,out notice,out error)){}
                    if(error!=null)
                    {
                        response.Text=error;
                        MessageBox.Show(this,error,"Tuning entry",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                        input.Focus();input.SelectAll();
                        return;
                    }
                    UserEntry=value;UserPitches=pitches;UserNotice=notice;
                    DialogResult=DialogResult.Yes;
                    Close();
                };
                buttons.Controls.Add(use);AcceptButton=use;
            }
            layout.Controls.Add(buttons,0,allowEntry?4:1);Controls.Add(layout);
            Shown+=delegate{body.Focus();body.SelectionStart=0;body.SelectionLength=0;};
        }
    }
    internal static class UserTuningInput
    {
        internal static bool TryText(string entry,out int[] pitches,out string notice,out string error)
        {
            pitches=null;notice=String.Empty;error=null;
            string name=System.Text.RegularExpressions.Regex.Replace(entry.Trim().ToLowerInvariant(),@"[\s_-]+"," ");
            if(name=="standard")pitches=new[]{64,59,55,50,45,40};
            else if(name=="drop d")pitches=new[]{64,59,55,50,45,38};
            else if(name=="dadgad")pitches=new[]{62,57,55,50,45,38};
            else if(name=="half step down")pitches=new[]{63,58,54,49,44,39};
            if(pitches!=null)
            {
                notice="The named tuning was entered by you, not supplied by the source.";
                return true;
            }
            string[] labels=entry.IndexOf(',')>=0||entry.IndexOf(';')>=0
                ?entry.Split(new[]{',',';'},StringSplitOptions.RemoveEmptyEntries).Select(s=>s.Trim()).ToArray()
                :entry.Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
            if(labels.Length!=6)
            {
                error="For text-tab playback, enter Standard, Drop D, DADGAD, half step down, or exactly six string notes high to low, such as E B G D A E. No tuning was changed.";
                return false;
            }
            if(!WrittenTabTuning.TryLabels(labels,out pitches,out notice))
            {
                error="Could not read all six string notes. Use names such as F#3 or Bb2, with optional octaves, in high-to-low order. No tuning was changed.";
                return false;
            }
            notice=notice.Replace("Written string pitch names","Your string pitch names").Replace("Written string pitches","Your string pitches");
            return true;
        }
    }
    public static class PlaybackTempoDescription
    {
        public static string Describe(BeatChart chart,int speed,int practiceBpm,double quarter)
        {
            bool timed=chart!=null&&chart.Beats.Count>0&&chart.Beats.All(b=>b.PlaybackQuarter>=0);
            var tempos=chart==null?new PlaybackTempo[0]:chart.PlaybackTempos.Where(t=>t.Bpm>0).OrderBy(t=>t.Quarter).ToArray();
            double bpm=practiceBpm;bool supplied=false;
            if(timed)foreach(var tempo in tempos){if(tempo.Quarter>quarter)break;bpm=tempo.Bpm;supplied=true;}
            Func<double,string> number=n=>n.ToString("0.##",CultureInfo.InvariantCulture);
            if (AppLocale.Language == "it-IT")
                return (supplied
                        ? String.Format(AppLocale.Text("music.tempo.summary.written",
                            "Written tempo at the selected position: {0} BPM. Practice BPM does not override supplied score tempo. Use Playback speed to slow or speed this score; later written tempo changes are retained. "), number(bpm))
                        : String.Format(AppLocale.Text("music.tempo.summary.practice",
                            "Practice tempo at the selected position: {0} BPM. No written tempo applies here. "), practiceBpm)) +
                    " " + String.Format(AppLocale.Text("music.tempo.summary.effective",
                        "Effective tempo at {0} percent playback speed: {1} BPM. "), speed, number(bpm * speed / 100.0)) +
                    " " + AppLocale.Text(timed ? "music.tempo.summary.timed" : "music.tempo.summary.estimated",
                        timed ? "Written note spacing and rests are retained." : "Timing is a practice estimate, not verified song rhythm.");
            return (supplied?"Written tempo at the selected position: "+number(bpm)+" BPM. Practice BPM does not override supplied score tempo. Use Playback speed to slow or speed this score; later written tempo changes are retained. ":
                "Practice tempo at the selected position: "+practiceBpm+" BPM. No written tempo applies here. ")+
                "Effective tempo at "+speed+" percent playback speed: "+number(bpm*speed/100.0)+" BPM. "+
                (timed?"Written note spacing and rests are retained.":"Timing is a practice estimate, not verified song rhythm.");
        }
    }
}
