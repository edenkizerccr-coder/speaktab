using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Media;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Speech.Recognition;
using System.Linq;

namespace AccessibleGuitarTabReader
{
    public sealed class SpokenOnboardingResult{public bool Accepted;public string Message;}
    internal sealed class VoiceStatusBox : TextBox { public void Announce() { AccessibilityNotifyClients(AccessibleEvents.SystemAlert, -1); } }
    internal sealed class QuestionSendTextBox : TextBox
    {
        public event EventHandler SendRequested;
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                var send = SendRequested;
                if (send != null) send(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
    public sealed class PracticeGuideForm : EscapeDialog
    {
        private readonly Func<string, bool, string, CancellationToken, Task<string>> ask;
        private readonly TextBox question, answer, voiceKey, status;
        private readonly ComboBox voice;
        private ComboBox speechSpeed;
        private Button saveVoiceButton, previewButton;
        private CheckBox handsFree;
        private string lastHeard = "", lastSent = "";
        private DateTime lastSentAt = DateTime.MinValue;
        private readonly CheckBox infer, speak, windowsVoice;
        private readonly Button record, askButton, replay, stop;
        private readonly System.Windows.Forms.Timer recordingLimit = new System.Windows.Forms.Timer();
        private readonly List<string> history = new List<string>();
        private int writtenRequestSerial;
        private CancellationTokenSource operation;
        private MicrophoneRecording microphone;
        private SoundPlayer player;
        private bool closing;
        private bool speechMuted;private CancellationTokenSource speechOnly;
        private string writtenProviderName="ChatGPT";
        public bool SpeechMuted {get{return speechMuted;}}
        public void SetSpeechMuted(bool muted,bool announce=true){if(dedicatedTeacher==true||teacher!=null){speechMuted=false;if(teacher!=null)teacher.SpeakReplies=true;if(announce)status.Text=Loc.T("AI teacher uses spoken replies. F9 ends the teacher and microphone.");return;}speechMuted=muted;if(muted){if(speechOnly!=null)speechOnly.Cancel();if(player!=null)player.Stop();}if(announce)status.Text=muted?Loc.T(writtenProviderName+" speech silenced. Teacher and microphone unchanged."):Loc.T(writtenProviderName+" speech resumed. Teacher and microphone unchanged.");}
        private bool restoringVoicePreferences=true;
        private bool? dedicatedTeacher;
        public Action StartTeacherRequested,StopTeacherRequested;
        public Action AskChatGptRequested;
        public Action FocusChatGptAnswerRequested;
        private Label modeIntro;
        private string ConversationButtonText {get{return dedicatedTeacher==true?Loc.T("Start teacher (F8)"):dedicatedTeacher==false?Loc.T("Start microphone questions (sends on pause)"):Loc.T("Conversation / send (F8)");}}
        private bool IsTeacherRoute { get { return dedicatedTeacher.HasValue?dedicatedTeacher.Value:liveLesson.Checked&&!windowsVoice.Checked; } }
        private bool conversationWanted;
        private SpeechRecognitionEngine conversationRecognizer;
        private readonly System.Windows.Forms.Timer microphoneStatusTimer = new System.Windows.Forms.Timer();
        private int microphonePeak;
        private string recognitionStatus = "";
        private Button closeGuideButton;
        private FlowLayoutPanel voiceSettings;
        public event Action<string> StatusChanged;
        private Button converse;
        private CheckBox remember;
        private string lastAnswer = "";
        private CheckBox liveLesson;
        private LiveGuitarTeacher teacher;
        private CancellationTokenSource teacherConnecting;
        public Func<string> LiveReadingContext;
        public Func<string,string,string> LiveReaderTool;
        public Func<string,string,string,CancellationToken,Task<string>> LiveLessonAction;
        public Action ReturnToReading;
        private CancellationTokenSource referenceAction;
        private string liveSources="";
        private ComboBox lessonMicrophone;
        public Func<string> AnswerModelDescription;
        private Label routingLabel;
        public void RefreshModelRouting() { if (routingLabel != null) routingLabel.Text = ModelRoutingDescription(); }
        public string ModelRoutingDescription()
        {
            if(dedicatedTeacher==true)return Loc.T("AI teacher: live voice. F8 starts; F9 stops.");
            string selected = AnswerModelDescription == null ? Loc.T("the answer provider's selected model") : AnswerModelDescription();
            if(dedicatedTeacher==false)return Loc.T(writtenProviderName+": ")+selected+Loc.T(". ")+(speak.Checked?Loc.T("Windows voice on."):Loc.T("Written replies."));
            return IsTeacherRoute
                ? Loc.T("F8 starts the live teacher; F9 stops. Live teacher: ") + LiveGuitarTeacher.Model + Loc.T(" using your OpenAI teacher API access key. The answer-model selection does not change the live teacher.")
                : Loc.T("F8 records a regular question; F9 stops. Answers: ") + selected + Loc.T(". Speech: ") + (windowsVoice.Checked ? Loc.T("Windows voice, no voice API charge.") : Loc.T("gpt-4o-mini-tts using your OpenAI teacher API access key."));
        }
        public PracticeGuideForm(string provider, string initialVoiceKey, bool suggestions, Func<string, bool, string, CancellationToken, Task<string>> ask)
        {
            this.ask=ask; Text="ChatGPT conversation"; AccessibleName=Text; Size=new Size(520,700); MinimumSize=new Size(400,500); Font=new Font("Segoe UI",10); KeyPreview=true;
            var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=7,Padding=new Padding(8)};Controls.Add(layout);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            for(int i=0;i<7;i++)layout.RowStyles.Add(new RowStyle(i==4?SizeType.Percent:SizeType.AutoSize,i==4?100:0));
            layout.Controls.Add(modeIntro=new Label{Text="F8 follows the selected mode: Windows voice for regular answers, or Live AI teacher with AI voice for a live lesson. The separate Voice control uses Ctrl+Alt+L for fixed commands. Ask to find a song by title and artist; the teacher can speak checked search options. Ultimate Guitar membership searches open in your browser. F9 turns off the microphone and ends the lesson. Windows voice remains available.",AutoSize=true,MaximumSize=new Size(420,0)});
            var settings=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,WrapContents=true};layout.Controls.Add(settings);voiceSettings=settings;
            string savedVoiceKey=VoiceProfile.Load();
            windowsVoice=new CheckBox{Text="Windows voice (no API charge)",Checked=String.IsNullOrWhiteSpace(initialVoiceKey)&&savedVoiceKey.Length==0,AutoSize=true,AccessibleName="Windows voice",AccessibleDescription="Control Alt W changes the optional ChatGPT speech output."};settings.Controls.Add(windowsVoice);
            Loc.SetText(windowsVoice,"Windows voice (no API charge)");Loc.SetAccessibleName(windowsVoice,"Windows voice");  // RM-01
            speak=new CheckBox{Text="Speak answers (off: screen reader only)",Checked=true,AutoSize=true};settings.Controls.Add(speak);
            speak.AccessibleName="Speak answers";speak.AccessibleDescription="Control Alt S toggles this saved choice. Unchecked uses the screen reader.";
            speak.CheckedChanged += delegate {
                if(dedicatedTeacher==true&&!speak.Checked){speak.Checked=true;return;}
                if(teacher!=null)teacher.SpeakReplies=true;
                if(restoringVoicePreferences || status==null)return;
                try { SaveVoicePreferences(); RefreshModelRouting(); status.Text=speak.Checked?Loc.T("Spoken answers on. Choice saved."):Loc.T("Screen reader only. Spoken answers off. Choice saved; microphone state unchanged. F6 reads the answer."); }
                catch(Exception ex){status.Text=Loc.T("Reply choice changed for this session, but could not save it: ")+ex.Message;}
            };
            settings.Controls.Add(new Label{Text="AI teacher API access key (Ctrl+Shift+K):",AutoSize=true});
            voiceKey=new TextBox{Width=210,UseSystemPasswordChar=true,Text=String.IsNullOrWhiteSpace(initialVoiceKey)?savedVoiceKey:initialVoiceKey,AccessibleName="AI teacher API access key"};settings.Controls.Add(voiceKey);
            voice=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=90,AccessibleName="AI voice"};voice.Items.AddRange(new object[]{"marin","cedar","coral","sage","nova","ash"});voice.SelectedIndex=0;settings.Controls.Add(voice);
            remember=new CheckBox{Text="Remember AI teacher API access key securely on this Windows account",AutoSize=true,Checked=savedVoiceKey.Length>0};settings.Controls.Add(remember);
            var saveVoice=new Button{Text="Save voice setup",AutoSize=true};saveVoice.Click+=delegate{try{if(dedicatedTeacher==false){SaveVoicePreferences();status.Text=Loc.T(writtenProviderName+" speech choice saved.");return;}if(remember.Checked){if(!HaveVoiceKey())return;VoiceProfile.Save(voiceKey.Text);}else VoiceProfile.Forget();SaveVoicePreferences();status.Text=Loc.T("Voice setup saved. AI voice requires API credit separately from ChatGPT.");}catch(Exception ex){status.Text=ex.Message;}};settings.Controls.Add(saveVoice);saveVoiceButton=saveVoice;
            var preview=new Button{Text="Test voice (Ctrl+Alt+T)",AutoSize=true,AccessibleName="Test selected voice, Control Alt T"};preview.Click+=async delegate{await TestVoiceAsync();};settings.Controls.Add(preview);previewButton=preview;
            settings.Controls.Add(new Label{Text="Speed:",AutoSize=true});speechSpeed=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=75,AccessibleName="Speech speed, Control Alt Up faster, Control Alt Down slower"};speechSpeed.Items.AddRange(new object[]{"1.0x","1.25x","1.5x","1.75x","2.0x"});speechSpeed.SelectedIndex=1;settings.Controls.Add(speechSpeed);
            handsFree=new CheckBox{Text="Restart ChatGPT question dictation after replies",Checked=true,AutoSize=true};settings.Controls.Add(handsFree);
            liveLesson=new CheckBox{Text="Live AI teacher (gpt-realtime-1.5, API voice)",Checked=true,AutoSize=true,AccessibleName="Live AI teacher"};settings.Controls.Add(liveLesson);
            var routing = new Label { AutoSize = true, MaximumSize = new Size(420, 0), AccessibleName = "Answer and voice model routing" }; routingLabel = routing; settings.Controls.Add(routing);
            Action refreshRouting = delegate { routing.Text = ModelRoutingDescription(); };
            windowsVoice.CheckedChanged += delegate { refreshRouting(); };
            liveLesson.CheckedChanged += delegate { refreshRouting(); };
            settings.Enter += delegate { refreshRouting(); };
            Shown += delegate { refreshRouting(); };
            refreshRouting();
            settings.Controls.Add(new Label{Text="Lesson microphone:",AutoSize=true});
            lessonMicrophone=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=220,AccessibleName="Teacher microphone"};lessonMicrophone.Items.Add("Windows default microphone");foreach(string device in LiveVoiceAudio.Microphones())lessonMicrophone.Items.Add(device);lessonMicrophone.SelectedIndex=0;settings.Controls.Add(lessonMicrophone);
            RestoreVoicePreferences();
            infer=new CheckBox{Text="Allow labelled chord suggestions",Checked=suggestions,AutoSize=true};layout.Controls.Add(infer);
            question=new QuestionSendTextBox{Dock=DockStyle.Fill,AccessibleName="Ask ChatGPT",AccessibleDescription="F5 focuses this question. Enter sends."};
            ((QuestionSendTextBox)question).SendRequested+=async delegate{await AskAsync();};layout.Controls.Add(question);
            answer=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,AccessibleName="ChatGPT answer",AccessibleDescription="F6 focuses this answer.",Text=""};layout.Controls.Add(answer);
            question.TextChanged+=delegate{if(operation==null && lastAnswer.Length>0){lastAnswer="";answer.Clear();replay.Enabled=false;}};
            status=new VoiceStatusBox{Multiline=true,ReadOnly=true,Height=80,Dock=DockStyle.Fill,AccessibleName="Status",Text="Microphone off. F8 starts conversation. AI voice uses separate API credits; Windows voice does not."};layout.Controls.Add(status);
            var buttons=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,WrapContents=true};layout.Controls.Add(buttons);
            converse=new Button{Text="Conversation / send (F8)",AutoSize=true};converse.Click+=async delegate{await ToggleRecordingAsync();};buttons.Controls.Add(converse);
            record=new Button{Text="Conversation / send (F8)",AutoSize=true,Visible=false};record.Click+=async delegate{await ToggleRecordingAsync();};buttons.Controls.Add(record);
            askButton=new Button{Text="Send (Enter)",AutoSize=true};askButton.Click+=async delegate{await AskAsync();};buttons.Controls.Add(askButton);
            replay=new Button{Text="Replay answer (F7)",AutoSize=true,Enabled=false};replay.Click+=async delegate{await ReplayAsync();};buttons.Controls.Add(replay);
            stop=new Button{Text="Stop (F9)",AutoSize=true};stop.Click+=delegate{Stop();};buttons.Controls.Add(stop);
            var close=new Button{Text="Close",AutoSize=true,DialogResult=DialogResult.Cancel};buttons.Controls.Add(close);closeGuideButton=close;CancelButton=close;
            KeyDown+=async delegate(object sender,KeyEventArgs e){if(await HandleShortcutAsync(e.KeyData))e.SuppressKeyPress=true;};
            layout.SizeChanged+=delegate{foreach(Control c in layout.Controls)if(c is Label)c.MaximumSize=new Size(Math.Max(200,layout.ClientSize.Width-20),0);};
            recordingLimit.Interval=60000;recordingLimit.Tick+=async delegate{await FinishRecordingAsync(false);};
            microphoneStatusTimer.Interval=4000;microphoneStatusTimer.Tick+=delegate{
                if(!conversationWanted || conversationRecognizer==null || operation!=null)return;
                string message=(recognitionStatus.StartsWith("Repeated")||recognitionStatus.StartsWith("\u91cd\u590d\u7684\u9ea6\u514b\u98ce\u8f93\u5165\u5df2\u5ffd\u7565"))?recognitionStatus:dedicatedTeacher==false
                    ?microphonePeak>0?Loc.T(writtenProviderName+" dictation receives sound. Speak a question, then pause. Stop "+writtenProviderName+" ends dictation."):Loc.T(writtenProviderName+" dictation is listening; no sound detected yet. Speak when ready, or choose Stop "+writtenProviderName+".")
                    :microphonePeak>0?Loc.T("Microphone receives sound. Speak a question, then pause. F8 sends; F9 cancels."):Loc.T("Listening; no sound detected yet. This does not mean your microphone is missing. Speak when ready. F9 stops.");
                if(status.Text!=message)status.Text=message;
                microphoneStatusTimer.Stop();
            };
            status.TextChanged+=delegate{
                // Routine turn progress stays readable without interrupting the lesson.
                // Only a real connection/microphone transition or failure is an alert.
                if(IsImportantStatus(status.Text)){
                    // The main reader owns the one important-status announcement.
                    var handler=StatusChanged;if(handler!=null)handler(status.Text);
                }
            };
            restoringVoicePreferences=false;
            FormClosed+=delegate{closing=true;Stop();voiceKey.Text="";history.Clear();recordingLimit.Dispose();microphoneStatusTimer.Dispose();};
        }
        public void ConfigureRoute(bool teacherOnly)
        {
            infer.Visible=!teacherOnly;dedicatedTeacher=teacherOnly;Text=teacherOnly?Loc.Plain("AI teacher"):"ChatGPT";Loc.SetAccessibleName(this,teacherOnly?"AI teacher":"ChatGPT");Loc.SetAccessibleName(voiceSettings,teacherOnly?"Teacher voice settings":"ChatGPT speech settings");
            bool prior=restoringVoicePreferences;restoringVoicePreferences=true;
            try {var saved=VoicePreferences.Load();speak.Checked=teacherOnly||saved!=null&&saved.RegularSpeak;speak.Visible=speak.Enabled=!teacherOnly;Loc.SetText(speak,"Speak ChatGPT answers (off: text only)");Loc.SetAccessibleName(speak,"Speak ChatGPT answers");if(teacherOnly)speechMuted=false;}finally{restoringVoicePreferences=prior;}
            windowsVoice.Visible=false;liveLesson.Visible=false;handsFree.Visible=!teacherOnly;
            if(!teacherOnly){windowsVoice.Checked=true;voiceKey.Clear();remember.Checked=false;}
            voiceKey.Visible=voice.Visible=remember.Visible=lessonMicrophone.Visible=teacherOnly;
            foreach(Control c in voiceSettings.Controls)if(c is Label && (Loc.OriginalText(c).StartsWith("AI teacher API access key")||Loc.OriginalText(c)=="Lesson microphone:"))c.Visible=teacherOnly;
            Loc.SetAccessibleDescription(voiceSettings,teacherOnly?"Saved API key is used only for the teacher.":"Optional spoken ChatGPT answers use local Windows voice, not the teacher API key.");
            if(teacherOnly)voiceSettings.Visible=false;
            Loc.SetText(converse,teacherOnly?"Start teacher (F8)":"Start microphone questions (sends on pause)");Loc.SetAccessibleName(converse,teacherOnly?"Start teacher (F8)":"Start microphone questions (sends on pause)");
            Loc.SetText(stop,teacherOnly?"Stop teacher (F9)":"Stop ChatGPT");
            Loc.SetText(askButton,teacherOnly?"Send to teacher":"Send (Enter)");
            Loc.SetAccessibleName(question,teacherOnly?"Ask AI teacher":"Ask ChatGPT");Loc.SetAccessibleDescription(question,teacherOnly?"Enter sends a typed message to the active AI teacher.":"F5 focuses this written question. Enter sends it.");
            Loc.SetAccessibleName(answer,teacherOnly?"AI teacher reply":"ChatGPT answer");Loc.SetAccessibleDescription(answer,teacherOnly?"Read the AI teacher reply here. F6 switches to the separate written ChatGPT answer.":"F6 focuses the full written ChatGPT answer.");
            Loc.SetText(modeIntro,teacherOnly?"AI teacher gives spoken conversational music guidance and can run supported app actions. F8 connects its voice service and starts listening; F9 ends the teacher and microphone. Replies remain readable as a transcript. F12 quiets playback announcements only; the teacher stays spoken.":"Ask music questions here. F5 focuses the question; Enter sends; F6 reads the answer. Speak ChatGPT answers enables optional local read-aloud; leave it off for text only. Start microphone questions sends recognized questions after a pause and can restart after replies. Stop ChatGPT ends it.");
            status.Text=Loc.T("Ready.");
            RefreshModelRouting();
        }
        public void SetWrittenProviderName(string name)
        {
            if(dedicatedTeacher==true)return;
            writtenProviderName=name=="Claude"?"Claude":name=="Gemini"?"Gemini":"ChatGPT";
            Text=AccessibleName=writtenProviderName;
            Loc.SetAccessibleName(question,"Ask "+writtenProviderName,Loc.IsChinese?"向"+writtenProviderName+"提问":"Ask "+writtenProviderName);
            Loc.SetAccessibleName(answer,writtenProviderName+" answer",Loc.IsChinese?writtenProviderName+"的答案":writtenProviderName+" answer");
            Loc.SetAccessibleDescription(answer,"F6 focuses the full written "+writtenProviderName+" answer.",Loc.IsChinese?"F6 聚焦完整的"+writtenProviderName+"书面答案。":"F6 focuses the full written "+writtenProviderName+" answer.");
            Loc.SetComposedText(speak,"Speak "+writtenProviderName+" answers (off: text only)","朗读"+writtenProviderName+"的答案（关：仅文本）");
            Loc.SetAccessibleName(speak,"Speak "+writtenProviderName+" answers",Loc.IsChinese?"朗读"+writtenProviderName+"的答案":"Speak "+writtenProviderName+" answers");
            Loc.SetComposedText(handsFree,"Restart "+writtenProviderName+" question dictation after replies","回复后重新开始"+writtenProviderName+"问题听写");
            Loc.SetComposedText(stop,"Stop "+writtenProviderName,"停止"+writtenProviderName);
            Loc.SetAccessibleName(voiceSettings,writtenProviderName+" speech settings",Loc.IsChinese?writtenProviderName+"语音设置":writtenProviderName+" speech settings");
            Loc.SetAccessibleDescription(voiceSettings,"Optional spoken "+writtenProviderName+" answers use local Windows voice, not the teacher API key.",Loc.IsChinese?"可选的"+writtenProviderName+"语音答案使用本地 Windows 语音，不使用教师 API 密钥。":"Optional spoken "+writtenProviderName+" answers use local Windows voice, not the teacher API key.");
            Loc.SetComposedText(modeIntro,"Ask music questions here. F5 focuses the question; Enter sends; F6 reads the answer. Speak "+writtenProviderName+" answers enables optional local read-aloud; leave it off for text only. Start microphone questions sends recognized questions after a pause and can restart after replies. Stop "+writtenProviderName+" ends it.","在此提问音乐问题。F5 聚焦问题；Enter 发送；F6 阅读答案。朗读"+writtenProviderName+"的答案启用可选的本地朗读；保持关闭则仅文本。开始麦克风提问会在停顿后发送识别的问题并可在回复后重新开始。停止"+writtenProviderName+"结束它。");
            RefreshModelRouting();
        }
        public bool ShowTeacherSetupDialog(IWin32Window owner, string focusTarget)
        {
            if(dedicatedTeacher!=true)return false;
            var current=new VoicePreferences {
                Voice=Convert.ToString(voice.SelectedItem),
                Microphone=Convert.ToString(lessonMicrophone.SelectedItem),
                Speed=speechSpeed.SelectedIndex
            };
            using(var dialog=new TeacherVoiceSetupDialog(voiceKey.Text,remember.Checked,current,focusTarget))
            {
                if(dialog.ShowDialog(owner)!=DialogResult.OK)return false;
                try
                {
                    if(dialog.RememberKey)VoiceProfile.Save(dialog.KeyText);
                    else VoiceProfile.Forget();
                    voiceKey.Text=dialog.KeyText;
                    remember.Checked=dialog.RememberKey;
                    voice.SelectedItem=dialog.VoiceName;
                    lessonMicrophone.SelectedItem=dialog.MicrophoneName;
                    speechSpeed.SelectedIndex=dialog.SpeedIndex;
                    SaveVoicePreferences();
                    status.Text=Loc.T("AI teacher setup saved. F8 starts the teacher; F9 stops it.");
                    return true;
                }
                catch(Exception ex)
                {
                    status.Text=Loc.T("AI teacher setup could not be saved: ")+ex.Message;
                    FocusVoiceStatus();
                    return false;
                }
            }
        }
        private void RestoreVoicePreferences()
        {
            var saved = VoicePreferences.Load();
            if (saved == null) return;
            int selected = voice.Items.IndexOf(saved.Voice);
            if (selected >= 0) voice.SelectedIndex = selected;
            selected = lessonMicrophone.Items.IndexOf(saved.Microphone);
            lessonMicrophone.SelectedIndex = selected >= 0 ? selected : 0;
            speechSpeed.SelectedIndex = Math.Max(0, Math.Min(speechSpeed.Items.Count - 1, saved.Speed));
            windowsVoice.Checked = saved.WindowsVoice;
            speak.Checked = saved.Speak;
            handsFree.Checked = saved.HandsFree;
            liveLesson.Checked = saved.LiveLesson;
        }
        private void SaveVoicePreferences()
        {
            var saved=VoicePreferences.Load()??new VoicePreferences();
            saved.Voice=Convert.ToString(voice.SelectedItem);saved.Microphone=Convert.ToString(lessonMicrophone.SelectedItem);saved.Speed=speechSpeed.SelectedIndex;
            saved.WindowsVoice=windowsVoice.Checked;saved.HandsFree=handsFree.Checked;saved.LiveLesson=liveLesson.Checked;
            if(dedicatedTeacher==true)saved.TeacherSpeak=true;else if(dedicatedTeacher==false)saved.RegularSpeak=speak.Checked;else saved.Speak=speak.Checked;
            saved.Save();
        }
        public async Task<bool> HandleShortcutAsync(Keys keys)
        {
            if(keys==(Keys.Control|Keys.D2) && ReturnToReading!=null){ReturnToReading();return true;}
            if(teacher!=null && (keys==(Keys.Control|Keys.Alt|Keys.H) || keys==(Keys.Control|Keys.Alt|Keys.Up) || keys==(Keys.Control|Keys.Alt|Keys.Down))){status.Text=Loc.T("Live lesson is active. F9 stops it before changing voice settings.");return true;}
            if(keys==(Keys.Control|Keys.Alt|Keys.V)){if(dedicatedTeacher==true)ShowTeacherSetupDialog(ParentForm,"voice");else{voiceSettings.Visible=true;voice.Focus();}return true;}
            if(keys==(Keys.Control|Keys.Alt|Keys.S)){if(dedicatedTeacher==true){status.Text=Loc.T("AI teacher always uses spoken replies. Speak written answers changes only the separate written question conversation.");return true;}speak.Checked=!speak.Checked;return true;}
            if(keys==(Keys.Control|Keys.Alt|Keys.H)){if(dedicatedTeacher==true){status.Text=Loc.T("This preference belongs to ChatGPT question dictation. AI teacher listens after F8 until F9. Voice control uses Ctrl+Alt+L separately.");}else{handsFree.Checked=!handsFree.Checked;status.Text=Loc.IsChinese?"回复后重新开始"+writtenProviderName+"问题听写："+(handsFree.Checked?"开。":"关。")+"明确开始听写以开始。停止"+writtenProviderName+"结束书面问题听写。F9 停止单独的 AI 教师。语音控制是分开的。":Loc.T("Restart "+writtenProviderName+" question dictation after replies: ")+(handsFree.Checked?Loc.T("on."):Loc.T("off."))+Loc.T(" Start dictation explicitly to begin. Stop "+writtenProviderName+" ends written question dictation. F9 stops the separate AI teacher. Voice control is separate.");}FocusVoiceStatus();return true;}
            if(keys==(Keys.Control|Keys.Alt|Keys.Up)){speechSpeed.SelectedIndex=Math.Min(speechSpeed.Items.Count-1,speechSpeed.SelectedIndex+1);return true;}
            if(keys==(Keys.Control|Keys.Alt|Keys.Down)){speechSpeed.SelectedIndex=Math.Max(0,speechSpeed.SelectedIndex-1);return true;}
            if(keys==(Keys.Control|Keys.Alt|Keys.O)){if(dedicatedTeacher==true)ShowTeacherSetupDialog(ParentForm,"key");else{voiceSettings.Visible=true;speak.Focus();}return true;}
            if(keys==(Keys.Control|Keys.Alt|Keys.I)){FocusVoiceStatus();return true;}
            if(keys==Keys.F5){if(AskChatGptRequested!=null)AskChatGptRequested();else FocusQuestion();return true;}
            if(keys==Keys.Enter && question.Focused){await AskAsync();return true;}
            if(keys==(Keys.Control|Keys.Enter)&&dedicatedTeacher==true){await AskAsync();return true;}
            if(keys==Keys.F6){if(dedicatedTeacher==true && FocusChatGptAnswerRequested!=null)FocusChatGptAnswerRequested();else FocusAnswer();return true;}
            if(keys==Keys.F7){await ReplayAsync();return true;}
            if(keys==Keys.F8){if(dedicatedTeacher==false && StartTeacherRequested!=null)StartTeacherRequested();else if(dedicatedTeacher==true)await ReaderTeacherCommandAsync("start teacher");else await ToggleRecordingAsync();return true;}
            if(keys==Keys.F9){if(dedicatedTeacher==false && StopTeacherRequested!=null)StopTeacherRequested();else Stop();return true;}
            if(keys==(Keys.Control|Keys.Alt|Keys.F)){await AddReferenceAsync();return true;}
            if(keys==(Keys.Control|Keys.Shift|Keys.K)){ShowTeacherSetupDialog(ParentForm,"key");return true;}
            return false;
        }
        private bool ReaderMenuOpen()
        {
            for(Control parent=Parent;parent!=null;parent=parent.Parent){var reader=parent as ReaderForm;if(reader==null)continue;foreach(ToolStripMenuItem menu in reader.MainMenuStrip.Items)if(menu.DropDown.Visible)return true;}
            return false;
        }
        private bool TryReaderMenuMnemonic(Keys keys)
        {
            if((keys&Keys.Modifiers)!=Keys.Alt)return false;
            Keys code=keys&Keys.KeyCode;if(code<Keys.A || code>Keys.Z)return false;
            for(Control parent=Parent;parent!=null;parent=parent.Parent){var reader=parent as ReaderForm;if(reader==null)continue;
                foreach(ToolStripMenuItem menu in reader.MainMenuStrip.Items){int at=menu.Text.IndexOf('&');if(at>=0 && at+1<menu.Text.Length && Char.ToUpperInvariant(menu.Text[at+1])==(char)code){menu.Select();menu.ShowDropDown();return true;}}
            }
            return false;
        }
        public void PrepareEmbedded(){TopLevel=false;FormBorderStyle=FormBorderStyle.None;MinimumSize=Size.Empty;Dock=DockStyle.Fill;CancelButton=null;closeGuideButton.Visible=false;voiceSettings.Visible=false;}
        public void FocusQuestion()
        {
            if(dedicatedTeacher!=true && operation==null && lastAnswer.Length>0)
            {
                lastAnswer="";
                answer.Clear();
                replay.Enabled=false;
            }
            question.Focus();
        }
        public void FocusAnswer(){answer.Focus();answer.Select(0,0);}
        protected override bool ProcessCmdKey(ref Message msg,Keys keyData){if(!TopLevel && ReaderMenuOpen())return base.ProcessCmdKey(ref msg,keyData);if(!TopLevel && TryReaderMenuMnemonic(keyData))return true;if(keyData==Keys.Escape && ReturnToReading!=null){StopConversation();ReturnToReading();return true;}if(keyData==(Keys.Control|Keys.D2) && ReturnToReading!=null){ReturnToReading();return true;}return base.ProcessCmdKey(ref msg,keyData);}
        private bool onboardingAfterConnection;
        private Func<LiveGuitarTeacher,string,Task> onboardingSendOverride;
        private Task SendOnboardingAsync(LiveGuitarTeacher session){
            const string request="Start spoken onboarding now. Call teacher_profile get, then ask its next unanswered question in one short spoken turn. Wait for my answer. If every question is already answered, say so and ask which preference I want to review. Accept skip or stop onboarding.";
            return onboardingSendOverride==null?session.AskTextAsync(request):onboardingSendOverride(session,request);
        }
        private async Task CompleteQueuedOnboardingAsync(LiveGuitarTeacher session,string context){
            bool requested=onboardingAfterConnection;onboardingAfterConnection=false;
            if(Object.ReferenceEquals(teacher,session)&&requested&&!context.Contains("SPOKEN_ONBOARDING_REQUESTED"))await SendOnboardingAsync(session);
        }
        public async Task<SpokenOnboardingResult> StartSpokenOnboardingAsync(){
            SpokenOnboardingResult result;
            if(teacherConnecting!=null){onboardingAfterConnection=true;result=new SpokenOnboardingResult{Accepted=true,Message=Loc.T("Spoken onboarding is waiting for the teacher connection. F9 cancels the connection.")};}
            else if(teacher!=null){await SendOnboardingAsync(teacher);result=new SpokenOnboardingResult{Accepted=true,Message=Loc.T("Spoken onboarding requested from the connected teacher. Wait for the next question; F9 ends the lesson.")};}
            else{string message=await ReaderTeacherCommandAsync("start teacher");result=new SpokenOnboardingResult{Accepted=teacher!=null,Message=teacher!=null?Loc.T("Live teacher connected for spoken onboarding. Wait for the first question; F9 ends the lesson."):message};}
            status.Text=result.Message;FocusVoiceStatus();return result;
        }
        public bool LiveTeacherActive { get { return teacher!=null||teacherConnecting!=null; } }
        public async Task<string> ReaderTeacherCommandAsync(string command)
        {
            if(command=="stop teacher") { Stop();return Loc.T("Teacher off. The Voice control is unchanged."); }
            if(command!="start teacher")return Loc.T("Unknown teacher command. No change.");
            if(LiveTeacherActive)return teacherConnecting!=null?Loc.T("Live teacher is already connecting."):Loc.T("Live teacher is already active.");
            if(operation!=null||microphone!=null||conversationWanted)return Loc.T("Stop the current regular answer or recording with F9 before starting the live teacher.");
            if(!IsTeacherRoute)return Loc.T("Choose Live AI teacher and turn off Use Windows voice in Voice settings first. No mode changed.");
            if(String.IsNullOrWhiteSpace(voiceKey.Text))return Loc.T("Set up your voice API key in Voice settings first. The Voice control needs no key.");
            await StartLiveLessonAsync();
            return teacher!=null?Loc.T("Teacher on. Speak naturally."):status.Text;
        }
        public void StopConversation(){Stop();ClearWrittenQuestion();}
        private void ClearWrittenQuestion()
        {
            if(dedicatedTeacher==true)return;
            writtenRequestSerial++;
            history.Clear();
            lastAnswer="";
            question.Clear();
            answer.Clear();
            replay.Enabled=false;
        }
        public void Shutdown(){closing=true;Stop();recordingLimit.Dispose();microphoneStatusTimer.Dispose();}
        public void SetConnectionStatus(string text){status.Text=text;}
        private static bool IsImportantStatus(string text){
            return text.StartsWith("Set up your voice API key") || text.StartsWith("Choose Live AI teacher") || text.StartsWith("Stop the current regular answer") || text.StartsWith("Teacher listening.") || text.StartsWith("Microphone listening.") ||
                text.StartsWith("Microphone recognition stopped:") || text.StartsWith("Microphone listening ended.") || text.StartsWith("Microphone stopped.") || text.StartsWith("Live lesson ended.") ||
                text.StartsWith("Live lesson stopped.") || text.StartsWith("Live lesson cancelled.") ||
                text.StartsWith("Could not ") || text.StartsWith("Live voice test failed:") ||
                text.StartsWith("Microphone on, but the input is silent.") ||
                text.StartsWith("请先在语音设置中设置语音 API 密钥") || text.StartsWith("请先选择“实时 AI 教师”") || text.StartsWith("请先按 F9 停止当前的常规回答或录音") ||
                text.StartsWith("麦克风识别已停止：") || text.StartsWith("麦克风监听已结束。") || text.StartsWith("麦克风已停止。") || text.StartsWith("实时课程已结束。") ||
                text.StartsWith("实时课程已停止。") || text.StartsWith("实时课程已取消。") ||
                text.StartsWith("无法") || text.StartsWith("实时语音测试失败：");
        }

        private void FocusVoiceStatus()
        {
            status.Focus(); status.Select(0, 0);
        }
        private async Task TestVoiceAsync()
        {
            if(teacher!=null || teacherConnecting!=null){status.Text=Loc.T("Live lesson is active or connecting. Press F9 before testing voice.");return;}
            if(IsTeacherRoute){await TestLiveVoiceAsync();return;}
            if(operation!=null){status.Text=Loc.T("Voice test not started. Another task is running. ")+(dedicatedTeacher==false?Loc.T("Choose Stop "+writtenProviderName+" to end it, then Test voice again."):Loc.T("Press F9 to stop it, then Test voice again."));FocusVoiceStatus();return;}
            if(!windowsVoice.Checked&&!HaveVoiceKey())return;
            Stop();
            var current=BeginOperation();
            Loc.SetText(previewButton,"Testing voice...");
            try
            {
                status.Text=windowsVoice.Checked?Loc.T("Testing Windows voice. No API key is being checked. ")+(dedicatedTeacher==false?Loc.T("Choose Stop "+writtenProviderName+" to cancel."):Loc.T("F9 cancels.")):Loc.T("Testing AI voice. Contacting voice service; this can take up to 30 seconds. F9 cancels.");
                FocusVoiceStatus();
                // Let the status paint and reach assistive technology before starting audio.
                await Task.Delay(350,current.Token);
                await PlayAsync("Hello. I am ready for your question.",current.Token);
                if(!closing)status.Text=windowsVoice.Checked?Loc.T("Windows voice test finished. The API key was not tested. Uncheck Windows voice to test AI voice."):Loc.T("AI voice test finished. The service returned playable audio. If you heard nothing, check Windows volume and your selected speakers or headset.");
            }
            catch(OperationCanceledException){if(!closing)status.Text=Loc.T("Voice test cancelled. Press Test voice to try again.");}
            catch(Exception ex){if(!closing)status.Text=Loc.T("Voice test failed. ")+ex.Message;}
            finally
            {
                EndOperation(current);
                if(!closing){Loc.SetText(previewButton,"Test voice (Ctrl+Alt+T)");FocusVoiceStatus();}
            }
        }
        private async Task TestLiveVoiceAsync()
        {
            if(operation!=null){status.Text=Loc.T("Another task is running. F9 stops it before testing.");return;}
            if(!HaveVoiceKey())return;
            var current=BeginOperation();previewButton.Enabled=false;Loc.SetText(previewButton,"Testing live voice...");
            var clock=System.Diagnostics.Stopwatch.StartNew();double firstAudio=-1;
            using(var session=new LiveGuitarTeacher(()=>Task.FromResult("No song needed for voice test.")))
            using(var timeout=CancellationTokenSource.CreateLinkedTokenSource(current.Token))
            {
                timeout.CancelAfter(TimeSpan.FromSeconds(30));var finished=new TaskCompletionSource<bool>();
                session.Status+=text=>{if(text.StartsWith("Teacher speaking") && firstAudio<0)firstAudio=clock.Elapsed.TotalSeconds;LiveUi(delegate{status.Text=text;});};
                session.Transcript+=(text,student)=>{if(!student)finished.TrySetResult(true);};
                session.Failed+=ex=>finished.TrySetException(ex);
                try
                {
                    status.Text=Loc.T("Testing live teacher voice. Microphone stays off. F9 cancels.");FocusVoiceStatus();
                    await session.ConnectAsync(voiceKey.Text,new[]{"marin","cedar","coral","sage","ash"}.Contains(voice.Text)?voice.Text:"marin","No song loaded.",false,timeout.Token);
                    clock.Restart();await session.AskTextAsync("Say exactly: Your live music teacher is ready.");
                    var cancelled=Task.Delay(Timeout.Infinite,timeout.Token);
                    if(await Task.WhenAny(finished.Task,cancelled)!=finished.Task)timeout.Token.ThrowIfCancellationRequested();
                    await finished.Task;
                    while(session.Playing)await Task.Delay(100,timeout.Token);
                    if(!closing)status.Text=Loc.T("Live voice test finished. Speech began ")+firstAudio.ToString("0.0")+Loc.T(" seconds after the request. Microphone remained off. F8 starts a live lesson.");
                }
                catch(OperationCanceledException){if(!closing)status.Text=current.IsCancellationRequested?Loc.T("Live voice test cancelled. Microphone off."):Loc.T("Live voice test timed out. Microphone off. Try again or use Windows voice.");}
                catch(Exception ex){if(!closing)status.Text=Loc.T("Live voice test failed: ")+ex.Message+Loc.T(" Microphone off.");}
                finally{EndOperation(current);if(!closing){previewButton.Enabled=true;Loc.SetText(previewButton,"Test voice (Ctrl+Alt+T)");FocusVoiceStatus();}}
            }
        }
        private bool HaveVoiceKey() { if (!String.IsNullOrWhiteSpace(voiceKey.Text)) return true; status.Text = Loc.T("Enter your OpenAI API key in AI teacher API access key to record or speak. Typed questions still work. Claude or Gemini keys and ChatGPT sign-in cannot be used as the voice key."); voiceKey.Focus(); return false; }
        private void SetBusy(bool busy) { askButton.Enabled = !busy; record.Enabled = !busy; replay.Enabled = !busy && lastAnswer.Length > 0; voiceKey.Enabled = voice.Enabled = infer.Enabled = windowsVoice.Enabled = !busy; }
        private CancellationTokenSource BeginOperation() { var current = new CancellationTokenSource(); operation = current; SetBusy(true); return current; }
                private async void EndOperation(CancellationTokenSource current) {
            if(Object.ReferenceEquals(operation,current)){
                operation=null;
                if(!closing){SetBusy(false);if(conversationWanted && handsFree.Checked){await Task.Delay(1000);if(!closing && operation==null && conversationWanted)ResumeConversation();}else if(!handsFree.Checked)conversationWanted=false;}
            }
            current.Dispose();
        }
        private async Task ToggleRecordingAsync()
        {
            if(teacherConnecting!=null){status.Text=Loc.T("Live teacher is connecting. F9 cancels.");return;}
            if(teacher!=null){status.Text=Loc.T("AI teacher is already listening continuously. Speak naturally; F9 stops.");return;}
            if(IsTeacherRoute){await StartLiveLessonAsync();return;}
            if(conversationWanted){if(lastHeard.Length>0){PauseConversationMicrophone();question.Text=lastHeard;await AskAsync();}else status.Text=dedicatedTeacher==false?Loc.T(writtenProviderName+" dictation is listening. Say your question and pause; Stop "+writtenProviderName+" ends dictation."):Loc.T("Listening. Say your question and pause; F9 stops.");return;}
            if (microphone != null) { await FinishRecordingAsync(true); return; }
            if (operation != null) return;
            StartConversation(); return;
        }
        private async Task FinishRecordingAsync(bool send)
        {
            if (microphone == null) return;
            recordingLimit.Stop(); byte[] wav;
            try { wav = microphone.Finish(); }
            catch (Exception ex) { status.Text = ex.Message; microphone.Dispose(); microphone = null; Loc.SetText(record,"&Conversation / send (F8)"); SetBusy(false); return; }
            microphone = null; Loc.SetText(record,"&Conversation / send (F8)");
            var current = BeginOperation(); bool recognized = false;
            try { status.Text = Loc.T("Microphone off. Recognizing your question."); string text = await NaturalVoiceClient.TranscribeAsync(voiceKey.Text, wav, current.Token); current.Token.ThrowIfCancellationRequested(); if (!closing) { question.Text = text; status.Text = Loc.T("Heard: ") + text + (send ? "" : Loc.T(" Recording reached 60 seconds. Check the words, then press Ask.")); recognized = true; } }
            catch (OperationCanceledException) { if (!closing) status.Text = Loc.T("Stopped. Microphone off."); }
            catch (Exception ex) { if (!closing) status.Text = Loc.T("Could not recognize speech. ") + ex.Message + Loc.T(" You can type the question."); }
            finally { EndOperation(current); }
            if (recognized && send && !closing) await AskAsync();
        }
        private async Task AskAsync()
        {
            if(dedicatedTeacher==true && teacher==null && teacherConnecting==null){status.Text=Loc.T("Start AI teacher with F8 before sending it a written message.");return;}
            if(teacherConnecting!=null){status.Text=Loc.T("Live teacher is connecting. Please wait, or F9 cancels.");return;}
            if(teacher!=null){string message=question.Text.Trim();if(message.Length>0){try{status.Text=Loc.T("Sending typed message to AI teacher. Please wait.");await teacher.AskTextAsync(message);}catch(Exception ex){Stop();status.Text=Loc.T("Live lesson stopped: ")+ex.Message;}}return;}
            if (operation != null || microphone != null) return;
            PauseConversationMicrophone();
            string input = question.Text.Trim(); if (input.Length == 0) { question.Focus(); ResumeConversation(); return; }
            var current = BeginOperation();
            int requestSerial=++writtenRequestSerial;
            lastAnswer = "";
            answer.Text = "Waiting for the answer to this question.";
            answer.Select(0, 0);
            replay.Enabled = false;
            question.Clear();
            try
            {
                status.Text = dedicatedTeacher==false?Loc.T("Asking "+writtenProviderName+". Please wait."):Loc.T("Asking. Microphone off. ") + ModelRoutingDescription();
                string result = await ask(input, infer.Checked, String.Join("\n", history.ToArray()), current.Token); current.Token.ThrowIfCancellationRequested();
                if (closing || requestSerial!=writtenRequestSerial) return;
                if (String.IsNullOrWhiteSpace(result)) throw new InvalidOperationException(writtenProviderName+" returned no answer.");
                lastAnswer = result; answer.Text = result; answer.Select(0, 0);
                history.Add("Student: " + input + "\nGuide: " + result); if (history.Count > 10) history.RemoveAt(0);
                status.Text = Loc.T("Answer ready. You can ask a follow-up.");
                if (speak.Checked && (windowsVoice.Checked || !String.IsNullOrWhiteSpace(voiceKey.Text))) await PlayAsync(result, current.Token, true);
                else if (speak.Checked) status.Text += Loc.T(" Add a voice API key to hear it.");
            }
            catch (OperationCanceledException) { if (!closing && requestSerial==writtenRequestSerial) { answer.Text = Loc.T("This question was stopped before an answer arrived."); status.Text = Loc.T("Stopped. Microphone off. No answer arrived for this question."); } }
            catch (Exception ex) { if (!closing && requestSerial==writtenRequestSerial) { conversationWanted=false;converse.Text=ConversationButtonText;answer.Text = Loc.T("Could not answer this question. ") + ex.Message;status.Text = Loc.T("Could not finish this question. ") + ex.Message + Loc.T(" Conversation stopped."); } }
            finally { EndOperation(current); }
        }
        private async Task ReplayAsync()
        {
            if(teacher!=null){try{await teacher.AskTextAsync("Please repeat your last explanation.");}catch(Exception ex){Stop();status.Text=ex.Message;}return;}
            if (operation != null || lastAnswer.Length == 0 || (speak.Checked && !windowsVoice.Checked && !HaveVoiceKey())) return;
            PauseConversationMicrophone();
            var current = BeginOperation();
            try { await PlayAsync(lastAnswer, current.Token, true); } catch (OperationCanceledException) { if (!closing) status.Text = Loc.T("Voice stopped."); } catch (Exception ex) { if (!closing) status.Text = ex.Message + Loc.T(" The answer is still readable above."); } finally { EndOperation(current); }
        }
        private async Task PlayAsync(string text,CancellationToken token,bool recover=false)
        {
            if(speechMuted)return;
            using(var current=CancellationTokenSource.CreateLinkedTokenSource(token)){
                speechOnly=current;try{await PlayCoreAsync(text,current.Token,recover);}catch(OperationCanceledException){if(!speechMuted)throw;}finally{if(Object.ReferenceEquals(speechOnly,current))speechOnly=null;}
            }
        }
        private async Task PlayCoreAsync(string text, CancellationToken token, bool recover = false)
        {
            if (dedicatedTeacher==false || windowsVoice.Checked)
            {
                status.Text = dedicatedTeacher==false?Loc.T("Speaking the written "+writtenProviderName+" answer with Windows voice. Stop "+writtenProviderName+" stops it. Microphone off."):Loc.T("Speaking with Windows voice. F9 stops it. Microphone off.");
                await WindowsReaderVoice.SpeakAsync(text, token, speechSpeed.SelectedIndex*2);
                if (!closing) status.Text = Loc.T("Finished speaking. Ready for your next question.");
                return;
            }
            var chunks=NaturalVoiceClient.SpeechChunks(text);
            for(int chunkIndex=0;chunkIndex<chunks.Count;chunkIndex++)
            {
                status.Text = Loc.T("Preparing AI voice. If delayed, Windows voice will read the answer. F9 stops.");
                byte[] wav=null; string fallbackReason=null;
                try
                {
                    using(var voiceDeadline=CancellationTokenSource.CreateLinkedTokenSource(token))
                    {
                        if(recover)voiceDeadline.CancelAfter(TimeSpan.FromSeconds(8));
                        wav=await NaturalVoiceClient.SpeakAsync(voiceKey.Text,chunks[chunkIndex],voice.Text,voiceDeadline.Token,1.0+speechSpeed.SelectedIndex*.25);
                    }
                    token.ThrowIfCancellationRequested();
                }
                catch(Exception ex)
                {
                    token.ThrowIfCancellationRequested();
                    if(!recover)throw;
                    fallbackReason=ex is OperationCanceledException ? Loc.T("AI voice took too long.") : Loc.T("AI voice unavailable: ")+ex.Message;
                }
                if(fallbackReason!=null)
                {
                    status.Text=fallbackReason+Loc.T(" Reading with Windows voice instead. F9 stops.");
                    await WindowsReaderVoice.SpeakAsync(String.Join(" ",chunks.Skip(chunkIndex).ToArray()),token,speechSpeed.SelectedIndex*2);
                    if(!closing)status.Text=fallbackReason+Loc.T(" Answer read with Windows voice. Ready for your next question.");
                    return;
                }
                using (var stream = new MemoryStream(wav))
                using (var sound = new SoundPlayer(stream))
                {
                    player = sound; status.Text = Loc.T("Speaking. F9 stops playback. Microphone off.");
                    try { using (token.Register(delegate { sound.Stop(); })) await Task.Run(delegate { token.ThrowIfCancellationRequested(); sound.PlaySync(); }, token); }
                    finally { player = null; }
                    token.ThrowIfCancellationRequested();
                }
            }
            if (!closing) status.Text = Loc.T("Finished speaking. Ready for your next question.");
        }
        private void Stop()
        {
            bool wasListening=teacher!=null || teacherConnecting!=null || conversationWanted || conversationRecognizer!=null || microphone!=null;
            bool wasBusy=operation!=null || player!=null;
            if(referenceAction!=null)referenceAction.Cancel();
            if(teacherConnecting!=null)teacherConnecting.Cancel();
            var oldTeacher=teacher;teacher=null;if(oldTeacher!=null)oldTeacher.Dispose();SetLiveControls(false);
            conversationWanted=false;PauseConversationMicrophone();if(!closing)converse.Text=ConversationButtonText;
            recordingLimit.Stop(); if (microphone != null) { microphone.Dispose(); microphone = null; }
            if (operation != null) operation.Cancel(); if (player != null) player.Stop(); player = null;
            if (!closing) { Loc.SetText(record,"&Conversation / send (F8)"); status.Text = wasListening?Loc.T("Microphone stopped."):wasBusy?Loc.T("Stopped."):Loc.T("Ready."); if (operation == null) SetBusy(false); }
        }
        private void LiveUi(Action action)
        {
            if(closing || IsDisposed || !IsHandleCreated)return;
            try{BeginInvoke((MethodInvoker)delegate{if(!closing && !IsDisposed)action();});}catch(InvalidOperationException){}
        }
        private void SetLiveControls(bool active)
        {
            liveLesson.Enabled=lessonMicrophone.Enabled=windowsVoice.Enabled=voiceKey.Enabled=voice.Enabled=handsFree.Enabled=previewButton.Enabled=saveVoiceButton.Enabled=!active;
        }
        private async Task StartLiveLessonAsync()
        {
            if(operation!=null || teacherConnecting!=null || !HaveVoiceKey())return;
            PauseConversationMicrophone();conversationWanted=false;
            var session=new LiveGuitarTeacher(delegate{
                var ready=new TaskCompletionSource<string>();
                if(closing || IsDisposed){ready.SetCanceled();return ready.Task;}
                LiveUi(delegate{try{ready.TrySetResult(LiveReadingContext==null?"No reading context is available.":LiveReadingContext());}catch(Exception e){ready.TrySetException(e);}});
                return ready.Task;
            });
            teacher=session;var connectCancel=new CancellationTokenSource();teacherConnecting=connectCancel;
            string microphoneName=Convert.ToString(lessonMicrophone.SelectedItem);
            if(lessonMicrophone.SelectedIndex>0){int actual=Array.IndexOf(LiveVoiceAudio.Microphones(),microphoneName);if(actual<0){teacher=null;teacherConnecting=null;session.Dispose();connectCancel.Dispose();status.Text=Loc.T("The selected microphone is no longer available. Choose the connected microphone in Voice settings, then F8 retries.");return;}session.MicrophoneDevice=actual;}
            else session.MicrophoneDevice=-1;
            liveSources="";
            session.ReadingTool=(name,args)=>{
                var ready=new TaskCompletionSource<string>();
                if(closing || IsDisposed){ready.SetCanceled();return ready.Task;}
                LiveUi(delegate{try{ready.TrySetResult(LiveReaderTool!=null?LiveReaderTool(name,args):LiveReadingContext==null?"No reading context.":LiveReadingContext());}catch(Exception ex){ready.TrySetException(ex);}});
                return ready.Task;
            };
            session.LessonAction=(name,args,token)=>{
                var ready=new TaskCompletionSource<string>();
                if(closing || IsDisposed){ready.TrySetCanceled();return ready.Task;}
                token.Register(()=>ready.TrySetCanceled());
                LiveUi(async delegate{bool picker=name=="attach_reference_file" || name=="open_song_option" || name=="reader_action" && args.Contains("run app command");try{token.ThrowIfCancellationRequested();if(picker)await session.PauseInputAsync(true);ready.TrySetResult(LiveLessonAction==null?"Lesson action unavailable.":await LiveLessonAction(name,args,voiceKey.Text,token));}catch(OperationCanceledException){ready.TrySetCanceled();}catch(Exception ex){ready.TrySetException(ex);}finally{if(picker)session.ResumeInput();}});
                return ready.Task;
            };
            session.Sources+=text=>LiveUi(delegate{if(Object.ReferenceEquals(teacher,session)){liveSources=text;answer.AppendText(Loc.T("\r\nReference lookup:\r\n")+text);}});
            session.Status+=text=>LiveUi(delegate{if(Object.ReferenceEquals(teacher,session))status.Text=text;});
            session.TurnStarted+=turn=>LiveUi(async delegate{if(!Object.ReferenceEquals(teacher,session)||LiveLessonAction==null)return;try{await LiveLessonAction("lesson_memory_begin",new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{turn_id=turn}),"",CancellationToken.None);}catch(Exception ex){status.Text=Loc.T("Lesson memory could not start: ")+ex.Message;}});
            session.MemoryTranscript+=(text,student,turn)=>LiveUi(async delegate{if(!Object.ReferenceEquals(teacher,session)||LiveLessonAction==null)return;try{string result=await LiveLessonAction("lesson_memory_record",new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{text=text,student=student,turn_id=turn}),"",CancellationToken.None);if(result.StartsWith("Lesson memory could not"))status.Text=result;}catch(Exception ex){status.Text=Loc.T("Lesson memory could not save: ")+ex.Message;}});
            session.Transcript+=(text,student)=>LiveUi(delegate{if(!Object.ReferenceEquals(teacher,session))return;if(student)question.Text=text;else{lastAnswer=text;answer.Text=text+(liveSources.Length>0?Loc.T("\r\nReference lookup:\r\n")+liveSources:"");answer.Select(0,0);replay.Enabled=true;}});
            session.Ended+=()=>LiveUi(delegate{if(Object.ReferenceEquals(teacher,session)){teacher=null;SetLiveControls(false);converse.Text=ConversationButtonText;status.Text=Loc.T("Live lesson ended. Microphone off. F8 starts another lesson.");}});
            session.Failed+=ex=>LiveUi(delegate{if(teacher==null || Object.ReferenceEquals(teacher,session)){if(Object.ReferenceEquals(teacher,session))teacher=null;SetLiveControls(false);status.Text=Loc.T("Live lesson stopped. ")+ex.Message+Loc.T(" Microphone off. F8 retries; Windows voice remains available in Voice settings.");}});
            try
            {
                SetLiveControls(true);session.SpeakReplies=true;handsFree.Checked=true;
                string context=LiveReadingContext==null?"No song loaded.":LiveReadingContext();
                string selectedVoice=new[]{"marin","cedar","coral","sage","ash"}.Contains(voice.Text)?voice.Text:"marin";
                if(remember.Checked)VoiceProfile.Save(voiceKey.Text);
                await session.ConnectAsync(voiceKey.Text,selectedVoice,context,true,connectCancel.Token);
                await CompleteQueuedOnboardingAsync(session,context);
                if(Object.ReferenceEquals(teacher,session))Loc.SetText(converse,"AI teacher listening continuously (F9 stops)");
            }
            catch(OperationCanceledException){if(Object.ReferenceEquals(teacher,session)){teacher=null;session.Dispose();status.Text=Loc.T("Live lesson cancelled. Microphone off.");}}
            catch(Exception ex){if(Object.ReferenceEquals(teacher,session)){teacher=null;session.Dispose();status.Text=Loc.T("Could not start live lesson. ")+ex.Message+Loc.T(" Microphone off.");}}
            finally{onboardingAfterConnection=false;if(Object.ReferenceEquals(teacherConnecting,connectCancel))teacherConnecting=null;connectCancel.Dispose();if(teacher==null)SetLiveControls(false);}
        }
        private async Task AddReferenceAsync()
        {
            if(referenceAction!=null){status.Text=Loc.T("A reference file is already being read. F9 cancels.");return;}
            if(LiveLessonAction==null){status.Text=Loc.T("Alternate references are available on the main lesson screen.");return;}
            var current=new CancellationTokenSource();referenceAction=current;
            var active=teacher;
            try{if(active!=null)await active.PauseInputAsync(true);string result=await LiveLessonAction("attach_reference_file","{}",voiceKey.Text,current.Token);if(!closing)status.Text=result;}
            catch(OperationCanceledException){if(!closing)status.Text=Loc.T("Reference loading cancelled. Current song unchanged.");}
            catch(Exception ex){if(!closing)status.Text=Loc.T("Could not attach reference: ")+ex.Message;}
            finally{if(active!=null)active.ResumeInput();if(Object.ReferenceEquals(referenceAction,current))referenceAction=null;current.Dispose();}
        }
        private void StartConversation()
        {
            if(operation!=null || microphone!=null || (speak.Checked && !windowsVoice.Checked && !HaveVoiceKey()))return;
            try{if(!windowsVoice.Checked && remember.Checked && !String.IsNullOrWhiteSpace(voiceKey.Text))VoiceProfile.Save(voiceKey.Text);}catch(Exception ex){status.Text=Loc.T("Could not remember voice key: ")+ex.Message;return;}
            conversationWanted=true;converse.Text=dedicatedTeacher==false?Loc.T("Send spoken question now"):Loc.T("Send question (F8)");ResumeConversation();
        }
        private void ResumeConversation()
        {
            if(!conversationWanted || closing || operation!=null || conversationRecognizer!=null)return;
            try
            {
                var info=SpeechRecognitionEngine.InstalledRecognizers().FirstOrDefault(r=>r.Culture.TwoLetterISOLanguageName=="en");
                if(info==null)throw new InvalidOperationException(Loc.T("Windows English speech recognition is not installed. Use the typed question field; Windows speech recognition must be installed for microphone questions."));
                var engine=new SpeechRecognitionEngine(info);conversationRecognizer=engine;
                engine.LoadGrammar(new DictationGrammar());engine.EndSilenceTimeout=TimeSpan.FromMilliseconds(750);engine.EndSilenceTimeoutAmbiguous=TimeSpan.FromMilliseconds(1100);
                lastHeard="";engine.SpeechHypothesized+=delegate(object sender,SpeechHypothesizedEventArgs e){lastHeard=e.Result.Text;};
                engine.SpeechRecognized+=delegate(object sender,SpeechRecognizedEventArgs e)
                {
                    if(closing || !IsHandleCreated || String.IsNullOrWhiteSpace(e.Result.Text))return;string heard=e.Result.Text;
                    try { BeginInvoke((MethodInvoker)(async delegate {
                        if(!conversationWanted || operation!=null || !Object.ReferenceEquals(conversationRecognizer,engine))return;
                        string command=heard.Trim().TrimEnd('.','!','?').ToLowerInvariant();
                        if(command=="stop conversation" || command=="stop listening" || command=="cancel"){Stop();return;}
                        if(String.Equals(heard,lastSent,StringComparison.OrdinalIgnoreCase) && (DateTime.UtcNow-lastSentAt).TotalSeconds<5){recognitionStatus=Loc.T("Repeated microphone input ignored. Ask your next question.");return;}
                        lastSent=heard;lastSentAt=DateTime.UtcNow;lastHeard="";
                        PauseConversationMicrophone();question.Text=heard;await AskAsync();
                    })); } catch(InvalidOperationException) { }
                };
                microphonePeak=0; recognitionStatus=Loc.T("Say a complete question, then pause.");
                engine.AudioLevelUpdated += delegate(object sender,AudioLevelUpdatedEventArgs e) { microphonePeak=Math.Max(microphonePeak,e.AudioLevel); };
                engine.SpeechDetected += delegate { recognitionStatus=Loc.T("Speech detected; waiting for words. Pause at the end of your question."); };
                engine.SpeechRecognitionRejected += delegate { try { BeginInvoke((MethodInvoker)delegate { if(conversationRecognizer==engine && operation==null)status.Text=Loc.T("I heard sound but could not recognize the words. Try again, or focus the question box with F5 and type."); }); } catch(InvalidOperationException){} };
                engine.RecognizeCompleted += delegate(object sender,RecognizeCompletedEventArgs e) {
                    if(closing || !IsHandleCreated || !Object.ReferenceEquals(conversationRecognizer,engine))return;
                    try { BeginInvoke((MethodInvoker)delegate {
                        if(!Object.ReferenceEquals(conversationRecognizer,engine))return;
                        conversationWanted=false;PauseConversationMicrophone();converse.Text=ConversationButtonText;
                        status.Text=e.Error==null ? Loc.T("Microphone listening ended. Choose Start conversation to restart.") : Loc.T("Microphone recognition stopped: ")+e.Error.Message;
                    }); } catch(InvalidOperationException) { }
                };
                engine.SetInputToDefaultAudioDevice();engine.RecognizeAsync(RecognizeMode.Multiple);microphoneStatusTimer.Start();
                status.Text=dedicatedTeacher==false?Loc.T(writtenProviderName+" dictation is listening. Pause to send. Stop "+writtenProviderName+" ends dictation."):Loc.T("Listening. Ask any question or follow up on the last answer. Pause when finished. F9 ends conversation; microphone pauses while the guide answers.");
            }
            catch(Exception ex){conversationWanted=false;PauseConversationMicrophone();converse.Text=ConversationButtonText;status.Text=Loc.T("Could not start conversation: ")+ex.Message;}
        }
        private void PauseConversationMicrophone()
        {
            microphoneStatusTimer.Stop();
            var old=conversationRecognizer;conversationRecognizer=null;
            if(old!=null){try{old.RecognizeAsyncCancel();}catch(InvalidOperationException){}finally{old.Dispose();}}
        }
        private static string Limit(string text, int length) { return text.Length <= length ? text : text.Substring(0, length); }
    }
}

