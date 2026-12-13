using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Speech.Recognition;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed class VoiceNavigationForm : EscapeDialog
    {
        private readonly Func<string, string> action;
        private readonly TextBox status;
        private readonly Button listen;
        private readonly CheckBox speakResults;
        private readonly CheckBox wakeWord;
        private int teacherCommandVersion;
        public Func<string,Task<string>> TeacherCommand;
        public Func<bool> LiveTeacherActive;
        public Action ReturnToReading;
        public Action ToggleMicrophone;
        public Action<string> AnnounceReply;
        public Func<bool,string> SpeechMute;
        private SpeechRecognitionEngine engine;
        private CancellationTokenSource replySpeech;
        private bool replySpeaking;
        private int suggestionPage = -1;
        public static readonly string[] Commands = { "silence speech", "resume speech", "read practice note", "next practice note", "previous practice note", "what can I say", "next", "stop help", "start teacher", "stop teacher", "loop settings", "next staff", "previous staff", "first staff", "last staff", "which staff", "next note on staff", "previous note on staff", "read staff", "next played note", "voice help", "list commands", "open file", "save reading", "keyboard help", "user guide", "where am I", "read details", "read all notes here", "next note in chord", "previous note in chord", "explain this", "explain current beat", "explain next beat", "explain previous beat", "explain next measure", "explain previous measure", "explain next chord", "explain previous chord", "read strings", "which strings are played this beat", "read measure strings", "read source", "read lyrics", "read tempo", "read tuning", "current playback speed", "bookmark here", "go to bookmark", "count in on", "count in off", "loop this measure", "next beat", "previous beat", "next measure", "previous measure", "next bar", "previous bar", "next note", "previous note", "next string", "previous string", "first string", "last string", "next chord", "previous chord", "next section", "previous section", "start over", "first measure", "last measure", "go to the chorus", "go to chorus", "go to the verse", "go to verse", "go to the bridge", "go to bridge", "go to the intro", "go to the outro", "read notes", "read measure", "what chord", "read chord suggestions", "talk to guide", "repeat", "repeat that", "play", "play music", "pause", "resume", "slower", "faster", "normal speed", "stop", "stop music", "stop listening", "stop speaking", "speak replies on", "speak replies off", "stop looping", "clear loop" };
        public static readonly Dictionary<string, string> AlternativePhrases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "talk to teacher", "start teacher" }, { "end teacher lesson", "stop teacher" }, { "disconnect teacher", "stop teacher" },
            { "next staff note", "next note on staff" }, { "previous staff note", "previous note on staff" }, { "read this staff", "read staff" }, { "set loop options", "loop settings" }, { "gradual speed settings", "loop settings" },
            { "move to next measure", "next measure" }, { "go to next measure", "next measure" }, { "move to previous measure", "previous measure" }, { "go to previous measure", "previous measure" },
            { "move to next beat", "next beat" }, { "go to next beat", "next beat" }, { "move to previous beat", "previous beat" }, { "go to previous beat", "previous beat" },
            { "go to next chord", "next chord" }, { "go to previous chord", "previous chord" }, { "go to next section", "next section" }, { "go to previous section", "previous section" },
            { "where are we", "where am I" }, { "tell me where I am", "where am I" }, { "describe this beat", "explain this" }, { "tell me about this beat", "explain this" },
            { "describe next beat", "explain next beat" }, { "describe previous beat", "explain previous beat" }, { "describe next measure", "explain next measure" }, { "describe previous measure", "explain previous measure" },
            { "which strings are played now", "which strings are played this beat" }, { "what strings are played this beat", "which strings are played this beat" }, { "what strings are played in this measure", "read measure strings" },
            { "what chord is this", "what chord" }, { "tell me the chord", "what chord" }, { "read the lyrics", "read lyrics" }, { "what are the lyrics", "read lyrics" },
            { "start playing", "play" }, { "play from here", "play" }, { "pause playback", "pause" }, { "continue playing", "resume" }, { "play slower", "slower" }, { "play faster", "faster" }, { "stop playback", "stop" },
            { "tell me the voice commands", "voice help" }, { "show voice commands", "list commands" }
        };
        public static string CanonicalCommand(string spoken)
        {
            string mapped;
            return AlternativePhrases.TryGetValue(spoken ?? "", out mapped) ? mapped : spoken;
        }
        public static string ExactPhraseHelp
        {
            get
            {
                if (AppLocale.Language == "it-IT") return ComposerLanguageReference.VoiceWords;
                var help = new System.Text.StringBuilder();
                help.Append("VOICE CONTROL: EXACT PHRASES\r\nSay one complete phrase at a time. The following examples are instructions you can use, not new commands.\r\n\r\nHOW TO GO TO A MEASURE BY VOICE\r\nWith your music open and Voice control listening, say:\r\ngo to measure twelve\r\nReplace twelve with the original measure number you want. Do not say the word NUMBER. Numbers one through nine hundred ninety nine are accepted, and that measure must exist in the reading. You can also say go to bar twelve, measure twelve, or bar twelve.\r\n\r\nHOW TO LOOP CERTAIN MEASURES BY VOICE\r\nloop measures four through eight\r\nplay\r\nThe first phrase sets an inclusive range; play starts it. Replace four and eight with existing first and last measure numbers. Say stop looping or clear loop to remove the range. Stop music stops playback while keeping the range.\r\n\r\nHOW TO CHANGE MUSIC SPEED BY VOICE\r\nslower\r\nfaster\r\nnormal speed\r\nSlower reduces playback by ten percentage points, for example 100 to 90 percent. Faster raises it by ten points. Normal speed restores 100 percent. These change music playback, not answer speech rate, and disable automatic gradual increases. Current playback speed reports the percentage. Read tempo reports practice BPM and playback percentage; Settings > Playback and practice > Speed, tempo and instrument sound (Alt+S, then P, then S) explains written versus effective tempo. The fixed microphone does not have a set exact BPM or set exact percentage phrase. Use that Settings dialog for exact values, or loop settings for the combined loop and optional gradual-speed window. Say play to hear the result.\r\n\r\nRETURN TO YOUR MUSIC WITHOUT STOPPING LISTENING\r\nEscape, Ctrl+2, Return to music, or closing this Voice control window returns to the score and keeps the microphone state. Keep speaking reader commands while navigating with the keyboard. Stop listening, Ctrl+Alt+L, or the spoken stop listening deliberately turns it off. Exiting SpeakTab also stops it.\r\n\r\nTURN THE VOICE CONTROL ON\r\nCtrl+Alt+L toggles it. Voice > Voice control on/off is the same command. Voice > Voice control window opens its window without starting it; choose Start listening if it is off. The window's Exact phrases button and Voice > Voice control phrases show this reference. Windows English speech recognition and microphone permission are needed. No AI account or key is needed for these reader commands.\r\n\r\nWAKE WORD AND LISTENING\r\nVoice control settings has Require SpeakTab wake word, off by default. When off, say go to measure twelve. When on, say SpeakTab go to measure twelve, SpeakTab loop measures four through eight, or SpeakTab slower. The microphone must already be listening. A microphone that is off cannot hear a command to turn itself on. Say stop speaking to interrupt a local spoken reply while keeping the microphone on. Say stop listening to turn this listener off. During an active live teacher lesson, ordinary reader requests go to the teacher; the local listener keeps teacher start/stop and listening/reply controls to avoid moving twice.\r\n\r\nCOMMANDS IN MENU ORDER\r\nThe groups follow File, Navigate, Playback, Practice, ChatGPT, Voice and Help. Accepted alternatives appear beside their main phrase.\r\n");
                help.Append("\r\nSHORT SPOKEN SUGGESTIONS\r\nwhat can I say\r\nnext\r\nstop help\r\nSay what can I say for four useful commands. After the reply finishes, say next for another short group. Next only pages suggestions; next measure still moves in your score. Stop help leaves suggestions. Any ordinary reader command also leaves suggestions. Wake-word settings apply. Suggestions are text announced by your screen reader; Voice control commands add no separate app voice.\r\n");
                help.Append("\r\n## File voice commands\r\n");
                foreach(string phrase in new string[] { "open file", "save reading" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
                help.Append("\r\n## Navigate voice commands\r\n");
                help.Append("GO TO A SPECIFIC MEASURE\r\nExample: go to measure twelve\r\nPatterns: go to measure NUMBER; go to bar NUMBER; measure NUMBER; bar NUMBER. Replace NUMBER with one through nine hundred ninety nine; do not say NUMBER. The original measure must exist.\r\n\r\n");
                foreach(string phrase in new string[] { "next staff", "previous staff", "first staff", "last staff", "which staff", "next note on staff", "previous note on staff", "read staff", "next played note", "where am I", "read details", "read all notes here", "next note in chord", "previous note in chord", "explain this", "explain current beat", "explain next beat", "explain previous beat", "explain next measure", "explain previous measure", "explain next chord", "explain previous chord", "read strings", "which strings are played this beat", "read measure strings", "read source", "read lyrics", "read tempo", "read tuning", "next beat", "previous beat", "next measure", "previous measure", "next bar", "previous bar", "next note", "previous note", "next string", "previous string", "first string", "last string", "next chord", "previous chord", "next section", "previous section", "start over", "first measure", "last measure", "go to the chorus", "go to chorus", "go to the verse", "go to verse", "go to the bridge", "go to bridge", "go to the intro", "go to the outro", "read notes", "read measure", "what chord", "read chord suggestions", "repeat", "repeat that" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
                help.Append("\r\nCHORD PITCHES AT ONE POSITION\r\nSay read all notes here to hear every supplied pitch sounding together at this position. Say next note in chord or previous note in chord to inspect those pitches from low to high or high to low. These commands do not move through musical time. Next note moves to the next navigable written position, which may be a rest; next played note skips ahead to a supplied pitched attack.\r\n");
                help.Append("\r\nNUMBERED PIANO STAFF COMMANDS\r\nExamples: go to staff two; next note on staff two; previous note on staff two; read staff two.\r\nPatterns: go to staff NUMBER; staff NUMBER; next note on staff NUMBER; previous note on staff NUMBER; read staff NUMBER. Staff numbers one through sixteen need supplied numeric staff labels. Read staff two reads without moving. Other supplied labels use the staff chooser or next/previous staff commands. Staff numbers are not hand assignments.\r\nSection jumps need section labels in the music.\r\n");
                help.Append("\r\n## Playback voice commands\r\n");
                foreach(string phrase in new string[] { "play", "play music", "pause", "resume", "slower", "faster", "normal speed", "current playback speed", "stop", "stop music" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
                help.Append("\r\n## Practice voice commands\r\n");
                help.Append("LOOP A MEASURE RANGE\r\nExample: loop measures four through eight, then say play.\r\nPatterns: loop measures FIRST through LAST; loop measures FIRST to LAST; loop measure FIRST through LAST; loop measure FIRST to LAST. Each number is one through nine hundred ninety nine and must form a valid existing range. Do not say FIRST or LAST.\r\n\r\n");
                foreach(string phrase in new string[] { "read practice note", "next practice note", "previous practice note", "loop settings", "loop this measure", "stop looping", "clear loop", "count in on", "count in off", "bookmark here", "go to bookmark" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
                help.Append("\r\n## ChatGPT voice commands\r\n");
                help.Append("Voice control handles fixed spoken commands. For written AI questions, open ChatGPT, Claude and Gemini with Alt+C. Ctrl+Shift+C opens the question window; Ctrl+Alt+J there chooses ChatGPT, Claude or Gemini. F4 connects ChatGPT; Claude and Gemini use separate API keys. F5 focuses the question, Enter sends it, and F6 reads the answer. Talk to guide opens the written question field without starting the teacher.\r\n");
                help.Append("\r\n## Speech and live teacher commands\r\n");
                foreach(string phrase in new string[] { "silence speech", "resume speech", "start teacher", "stop teacher", "talk to guide", "stop listening", "stop speaking", "speak replies on", "speak replies off" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
                help.Append("Start teacher connects the configured live lesson, with live mode and its voice API key already set up. Stop teacher ends that lesson and leaves an already-on Voice control listener available. Talk to guide opens the written AI question field; only an explicit start teacher command starts the paid teacher connection. Voice help shows this reference; it does not silently turn the microphone on.\r\n");
                help.Append("\r\n## Help voice commands\r\n");
                foreach(string phrase in new string[] { "voice help", "list commands", "keyboard help", "user guide" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
                help.Append("\r\nFile commands open normal keyboard dialogs. Finish or cancel the dialog before another reader command. Escape leaves a dialog. Ctrl+Alt+L toggles the Voice control; exact optional shortcut assignments are shown in the live menus.\r\n"); return help.ToString();
            }
        }
        public static string NumberWords(int number)
        {
            string[] small={"zero","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"};
            string[] tens={"","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"};
            if(number<20)return small[number];if(number<100)return tens[number/10]+(number%10>0?" "+small[number%10]:"");
            return small[number/100]+" hundred"+(number%100>0?" "+NumberWords(number%100):"");
        }
        public static int MeasureNumber(string text)
        {
            string value=(text??"").ToLowerInvariant().Replace("go to ","").Replace("measure ","").Replace("bar ","").Replace(" and "," ").Trim();
            int n;if(Int32.TryParse(value,out n))return n;
            for(int i=1;i<=999;i++)if(NumberWords(i)==value)return i;
            return -1;
        }
        public static Grammar CommandGrammar(System.Globalization.CultureInfo culture)
        {
            var phrases=new Choices(Commands);foreach(string alternative in AlternativePhrases.Keys)phrases.Add(alternative);var numbers=new Choices();for(int i=1;i<=999;i++){numbers.Add(NumberWords(i));numbers.Add(i.ToString());}
            for(int staff=1;staff<=16;staff++)foreach(string prefix in new[]{"go to staff","staff","next note on staff","previous note on staff","read staff"}){phrases.Add(prefix+" "+NumberWords(staff));phrases.Add(prefix+" "+staff); }
            var jump=new GrammarBuilder{Culture=culture};jump.Append(new Choices("go to measure","go to bar","measure","bar"));jump.Append(numbers);
            var loop=new GrammarBuilder{Culture=culture};loop.Append(new Choices("loop measures","loop measure"));loop.Append(numbers);loop.Append(new Choices("through","to"));loop.Append(numbers);phrases.Add(loop);phrases.Add(jump);var builder=new GrammarBuilder{Culture=culture};builder.Append(new Choices(new GrammarBuilder("speak tab") { Culture=culture }, new GrammarBuilder("speaktab") { Culture=culture }),0,1);builder.Append(phrases);return new Grammar(builder);
        }
        public VoiceNavigationForm(Func<string, string> action)
        {
            this.action = action; Text = "Voice control"; AccessibleName = Text; Size = new Size(780, 580); MinimumSize = Size; Font = new Font("Segoe UI", 10); StartPosition = FormStartPosition.CenterParent;
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) }; Controls.Add(panel);
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize)); panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(new Label { Text = "Voice control lets you operate SpeakTab by speaking supported commands into your microphone. Use it when your hands are on your instrument: move to a measure, play or stop music, change speed, set a loop or request a description. Results appear as text for your screen reader or Braille display; Voice control adds no separate app voice. Press Ctrl+Alt+L or choose Start listening; read the status to confirm. Say what can I say for suggestions, then next for more. Exact phrases lists all commands. Stop listening turns Voice control off; Return to music keeps its state. AI teacher is separate: F8 starts it, F9 ends it. F12 silences or resumes automatic note, beat and measure announcements during playback; music and teacher speech continue.", AutoSize = true, MaximumSize = new Size(720, 0) });
            status = new TextBox { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical, AccessibleName = "Voice control status, exact phrases, and current reading", Text = "Voice control off.\r\n\r\n" + ExactPhraseHelp }; panel.Controls.Add(status);
            var buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill }; panel.Controls.Add(buttons);
            speakResults = new CheckBox { Text = "&Speak command replies with Windows voice (off: screen reader only)", Checked = false, Visible = false, Enabled = false, AutoSize = true, AccessibleName = "Voice control feedback uses the screen reader only" }; buttons.Controls.Add(speakResults);
            speakResults.CheckedChanged += delegate { if(!speakResults.Checked)CancelReply(); };
            wakeWord = new CheckBox { Text = "Require SpeakTab &wake word before reader commands", Checked = ReaderMicrophoneSettings.Load().RequireWakeWord, AutoSize = true, AccessibleName = "Require SpeakTab wake word before reader commands" }; buttons.Controls.Add(wakeWord);
            wakeWord.CheckedChanged += delegate { try { new ReaderMicrophoneSettings { RequireWakeWord=wakeWord.Checked }.Save(); status.Text = WakeWordStatus; } catch(Exception ex) { status.Text="Wake word changed for this session; could not save: "+ex.Message; } };
            var phrases = new Button { Text = "&Exact phrases", AutoSize = true, AccessibleName = "Exact voice command phrases" }; phrases.Click += delegate { ShowExactPhrases(); }; buttons.Controls.Add(phrases);
            listen = new Button { Text = "&Start listening", AutoSize = true }; listen.Click += delegate { if (engine == null) { Start(); if(IsListening) ReturnToMusic(); } else Stop(); }; buttons.Controls.Add(listen);
            var close = new Button { Text = "&Return to music (keep microphone state)", AutoSize = true }; close.Click += delegate { ReturnToMusic(); }; buttons.Controls.Add(close); close.DialogResult = DialogResult.None;
            FormClosed += delegate { Stop(); };
        }
        public void ReturnToScore() { ReturnToMusic(); }
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if(keyData==Keys.Escape || keyData==(Keys.Control|Keys.D2)) { ReturnToMusic(); return true; }
            return base.ProcessDialogKey(keyData);
        }
        private void ReturnToMusic()
        {
            // Returning from this modeless window must not enter dialog cancellation
            // or dispose recognition. The owner supplies the actual score focus path.
            if (IsDisposed) return;
            DialogResult = DialogResult.None;
            Hide();
            if (Owner != null && !Owner.IsDisposed) Owner.Activate();
            var back = ReturnToReading;
            if (back != null) back();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && Owner != null && !Owner.IsDisposed)
            {
                e.Cancel = true;
                ReturnToMusic();
                return;
            }
            base.OnFormClosing(e);
        }
        public bool RequireWakeWord { get { return wakeWord.Checked; } set { wakeWord.Checked=value; } }
        public string WakeWordStatus { get { return RequireWakeWord ? "Wake word on. Start each Voice control command with SpeakTab, for example SpeakTab next beat." : "Wake word off. Say ordinary reader commands such as next beat; no SpeakTab prefix required."; } }
        public void FocusMicrophoneSettings() { wakeWord.Focus(); }
        public static string AcceptedCommand(string spoken, bool requireWakeWord)
        {
            string value=(spoken??"").Trim().ToLowerInvariant();
            bool prefixed=value.StartsWith("speak tab ",StringComparison.Ordinal)||value.StartsWith("speaktab ",StringComparison.Ordinal);
            if(requireWakeWord&&!prefixed)return null;
            if(prefixed)value=value.Substring(value.StartsWith("speak tab ",StringComparison.Ordinal)?10:9).Trim();
            return CanonicalCommand(value);
        }
        private async Task<string> ProcessSpokenCommandAsync(string spoken)
        {
            string command=AcceptedCommand(spoken,RequireWakeWord);
            if(command==null)return null;
            if(command=="silence speech"||command=="resume speech")return SpeechMute==null?"Speech control unavailable.":SpeechMute(command=="silence speech");
            if(command=="stop listening") { Stop();return "Voice control off. Use Ctrl+Alt+L or Start listening to turn it on again."; }
            if(command=="stop speaking") { CancelReply();return "Voice control returns text only. Its listening state is unchanged; use your screen reader controls to stop reading its text."; }
            if(command=="speak replies off") { CancelReply();speakResults.Checked=false;return "Voice control feedback uses your screen reader only. Replies remain as text. Voice control state is unchanged."; }
            if(command=="speak replies on") { speakResults.Checked=false;return "Command replies use your screen reader."; }
            if(command=="start teacher"||command=="stop teacher")
            {
                CancelReply();int request=++teacherCommandVersion;
                string result=TeacherCommand==null?"Teacher connection unavailable in this window.":await TeacherCommand(command);
                return request==teacherCommandVersion?result:null;
            }
            if(LiveTeacherActive!=null&&LiveTeacherActive())return null;
            if(replySpeaking)return null;
            if(command=="what can i say") { suggestionPage=0; return SuggestionReply(); }
            if(command=="next") { if(suggestionPage<0)return "Say what can I say to start short command suggestions. To move in your music, say next measure or next beat."; suggestionPage=(suggestionPage+1)%SuggestionGroups.Length; return SuggestionReply(); }
            if(command=="stop help") { suggestionPage=-1; return "Command suggestions closed. Voice control state is unchanged. Say a reader command when ready."; }
            suggestionPage=-1;
            return action(command);
        }
        private static readonly string[] SuggestionGroups = {
            "Move and read: next measure; previous measure; go to measure twelve; read measure. Replace twelve with an existing measure number.",
            "Playback: play; pause; resume; stop music.",
            "Practice: loop measures four through eight; stop looping; slower; normal speed. Replace four and eight with existing measure numbers.",
            "Chord pitches: read all notes here; next note in chord; previous note in chord. These stay at the selected musical position.",
            "Guitar details: read strings; read measure strings; read tuning; what chord. These need the corresponding source information.",
            "Piano staff: next staff; next note on staff; previous note on staff; read staff. These need supplied staff information.",
            "Position and help: where am I; read details; user guide; list commands. List commands gives the complete reference."
        };
        private string SuggestionReply() {
            string prefix=RequireWakeWord?"SpeakTab ":"";
            return "Command suggestions, group "+(suggestionPage+1)+" of "+SuggestionGroups.Length+". "+SuggestionGroups[suggestionPage]+(RequireWakeWord?" Start each command with SpeakTab.":"")+" After I finish, say "+prefix+"next for more, "+prefix+"stop help to leave, or any reader command to use it.";
        }
        public bool SpeakRepliesEnabled { get { return speakResults.Checked; } }
        public void ShowExactPhrases()
        {
            status.Text = ExactPhraseHelp;
            status.Focus();
            status.SelectionStart = 0;
            status.SelectionLength = 0;
        }
        public void SetSpeakReplies(bool enabled)
        {
            if(IsDisposed)return;CancelReply();speakResults.Checked=false;
            status.Text="Command replies use your screen reader.";status.Focus();
        }
        public void StopSpokenReply()
        {
            if (IsDisposed) return;
            CancelReply();
            status.Text = String.Format(AppLocale.Text("voice.feedback.text", "Voice control feedback is text only; use your screen reader controls to stop reading. Voice control remains {0}"), IsListening ? AppLocale.Text("voice.feedback.on", "on.") : AppLocale.Text("voice.feedback.off", "off."));
            status.Focus();
        }
        private void Start()
        {
            try
            {
                var info = SpeechRecognitionEngine.InstalledRecognizers().FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "en");
                if (info == null) throw new InvalidOperationException("Windows has no English speech recognizer installed. Add English speech recognition in Windows language settings. Typed and keyboard controls still work.");
                engine = new SpeechRecognitionEngine(info); engine.LoadGrammar(CommandGrammar(info.Culture));
                var currentEngine=engine;
                engine.RecognizeCompleted += delegate(object sender, RecognizeCompletedEventArgs e) {
                    if(IsDisposed||!IsHandleCreated)return;
                    try { BeginInvoke((MethodInvoker)delegate {
                        if(!Object.ReferenceEquals(engine,currentEngine))return;
                        Stop();status.Text="Voice control listening ended. "+(e.Error==null?"Use Start listening or Ctrl+Alt+L to restart.":e.Error.Message);
                    }); } catch(InvalidOperationException) { }
                };
                engine.SpeechRecognized += delegate(object sender, SpeechRecognizedEventArgs e)
                {
                    if (e.Result.Confidence < 0.75f || IsDisposed || !IsHandleCreated) return;
                    try { BeginInvoke((MethodInvoker)async delegate {
                        if (!Object.ReferenceEquals(engine,currentEngine) || IsDisposed) return;
                        try {
                            string result = await ProcessSpokenCommandAsync(e.Result.Text);
                            if(IsDisposed||result==null)return;
                            status.Text = "Heard: " + e.Result.Text + ".\r\n" + result;
                            if(AnnounceReply!=null && !String.IsNullOrWhiteSpace(result) && !result.StartsWith("Speech silenced.") && !result.StartsWith("Speech resumed"))AnnounceReply(result);
                            // Avoid sending our local spoken confirmation into the live teacher's input.
                            if (speakResults.Checked && !(LiveTeacherActive!=null&&LiveTeacherActive()) && !String.IsNullOrWhiteSpace(result)) await SpeakReplyAsync(result);
                        } catch (Exception ex) { if(!IsDisposed)status.Text = "Could not perform that command. " + ex.Message; }
                    }); } catch (InvalidOperationException) { }
                };
                engine.SetInputToDefaultAudioDevice(); engine.RecognizeAsync(RecognizeMode.Multiple); listen.Text = "S&top listening"; status.Text = "Voice control is listening for supported spoken commands. "+WakeWordStatus+" Say "+(RequireWakeWord?"SpeakTab stop listening":"stop listening")+" or use this button to turn the microphone off.";
            }
            catch (Exception ex) { Stop(); status.Text = ex.Message; }
        }
        public void Stop()
        {
            CancelReply();
            suggestionPage=-1;
            var old = engine; engine = null; if (old != null) { try { old.RecognizeAsyncCancel(); } catch (InvalidOperationException) { } finally { old.Dispose(); } }
            if (!IsDisposed) { listen.Text = "&Start listening"; status.Text = "Voice control off."; }
        }
        public bool IsListening { get { return engine != null; } }
        public void StartListening() { if (engine == null) Start(); }
        private void CancelReply() { if (replySpeech != null) replySpeech.Cancel(); }
        private async System.Threading.Tasks.Task SpeakReplyAsync(string reply)
        {
            CancelReply();
            var current = new CancellationTokenSource(); replySpeech = current; replySpeaking = true;
            try {
                if (reply == ExactPhraseHelp || reply.StartsWith("Saved practice note ",StringComparison.Ordinal))
                {
                    int start = 0;
                    while (start < reply.Length)
                    {
                        int length = Math.Min(1400, reply.Length - start);
                        if (start + length < reply.Length)
                        {
                            int end = reply.LastIndexOf("\r\n", start + length - 1, length, StringComparison.Ordinal);
                            if (end > start) length = end + 2 - start;
                        }
                        await WindowsReaderVoice.SpeakAsync(reply.Substring(start, length), current.Token, 2);
                        start += length;
                    }
                }
                else
                {
                    string shortReply = reply.Length > 1600 ? reply.Substring(0, 1600) + " Remaining text is in the command status." : reply;
                    await WindowsReaderVoice.SpeakAsync(shortReply, current.Token, 2);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { if (!IsDisposed) status.Text += "\r\nWindows voice could not speak this reply: " + ex.Message; }
            finally { if (Object.ReferenceEquals(replySpeech, current)) { replySpeech = null; replySpeaking = false; } current.Dispose(); }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape || keyData == (Keys.Control | Keys.D2)) { ReturnToMusic(); return true; }
            if (keyData == (Keys.Control | Keys.Alt | Keys.L)) { if(ToggleMicrophone!=null)ToggleMicrophone();else if (IsListening) Stop(); else Start(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}


