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
                if (Loc.IsChinese) return ChineseExactPhraseHelp();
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
        // Chinese framing for the exact-phrase reference. The spoken
        // phrases themselves stay in English verbatim because the
        // recognizer matches English; section headings keep their
        // English "##" markers. "Also accepted:" introduces an
        // alternative accepted wording.
        private static string ChineseExactPhraseHelp()
        {
            var help = new System.Text.StringBuilder();
            help.Append("语音控制：确切短语\r\n一次说一个完整短语。以下示例是你可以使用的指令，不是新命令。语音命令本身是英文短语，请按原文说出。\r\n\r\n如何用语音转到某小节\r\n在音乐打开且语音控制聆听时，说：\r\ngo to measure twelve\r\n把 twelve 换成你想要的原始小节号。不要说 NUMBER 一词。一到九百九十九的数字可接受，且该小节必须存在于读谱中。你也可以说 go to bar twelve、measure twelve 或 bar twelve。\r\n\r\n如何用语音循环某些小节\r\nloop measures four through eight\r\nplay\r\n第一句设置包含两端的范围；play 开始它。把 four 与 eight 换成存在的首末小节号。说 stop looping 或 clear loop 移除范围。stop music 停止播放但保留范围。\r\n\r\n如何用语音改变音乐速度\r\nslower\r\nfaster\r\nnormal speed\r\nslower 把播放降低十个百分点，例如 100 到 90 percent。faster 提高十个百分点。normal speed 恢复 100 percent。这些改变音乐播放，不是答题语音速率，并禁用自动渐进加速。current playback speed 报告百分比。read tempo 报告练习 BPM 与播放百分比；设置 > 播放与练习 > 速度、节拍与乐器声音（Alt+S，然后 P，然后 S）解释书面与有效节拍。固定麦克风没有 set exact BPM 或 set exact percentage 短语。用该设置对话框设置确切值，或用循环设置打开合并的循环与可选渐进速度窗口。说 play 听结果。\r\n\r\n不停止聆听地返回音乐\r\nEscape、Ctrl+2、Return to music，或关闭此语音控制窗口，返回乐谱并保持麦克风状态。在用键盘导航时继续说读谱器命令。Stop listening、Ctrl+Alt+L 或说出的 stop listening 有意将其关闭。退出 SpeakTab 也会停止它。\r\n\r\n打开语音控制\r\nCtrl+Alt+L 切换它。语音 > 语音控制开/关是同一命令。语音 > 语音控制窗口打开其窗口而不启动它；如果它关着，选择 Start listening。窗口的 Exact phrases 按钮与语音 > 语音控制短语显示此参考。需要 Windows 英文语音识别与麦克风权限。这些读谱器命令不需要 AI 账号或密钥。\r\n\r\n唤醒词与聆听\r\n语音控制设置有“要求 SpeakTab 唤醒词”，默认关。关时说 go to measure twelve。开时说 SpeakTab go to measure twelve、SpeakTab loop measures four through eight 或 SpeakTab slower。麦克风必须已经在聆听。关着的麦克风听不到让它自己打开的命令。说 stop speaking 中断本地语音回复但保持麦克风开。说 stop listening 关闭此聆听器。在活动实时教师课程期间，普通读谱请求转给教师；本地聆听器保留教师开始/停止与聆听/回复控件，以免移动两次。\r\n\r\n按菜单顺序的命令\r\n各组遵循文件、导航、播放、练习、ChatGPT、语音与帮助。可接受的替代说法出现在其主短语旁，标有 Also accepted:。\r\n");
            help.Append("\r\n简短语音建议\r\nwhat can I say\r\nnext\r\nstop help\r\n说 what can I say 获取四个有用命令。回复结束后，说 next 获取另一简短组。next 只翻建议页；next measure 仍在你的乐谱中移动。stop help 离开建议。任何普通读谱器命令也离开建议。唤醒词设置适用。建议是由你的读屏播报的文本；语音控制命令不添加单独的应用语音。\r\n");
            help.Append("\r\n## File voice commands\r\n");
            foreach(string phrase in new string[] { "open file", "save reading" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
            help.Append("\r\n## Navigate voice commands\r\n");
            help.Append("转到特定小节\r\n示例：go to measure twelve\r\n模式：go to measure NUMBER; go to bar NUMBER; measure NUMBER; bar NUMBER。把 NUMBER 换成一到九百九十九；不要说 NUMBER。原始小节必须存在。\r\n\r\n");
            foreach(string phrase in new string[] { "next staff", "previous staff", "first staff", "last staff", "which staff", "next note on staff", "previous note on staff", "read staff", "next played note", "where am I", "read details", "read all notes here", "next note in chord", "previous note in chord", "explain this", "explain current beat", "explain next beat", "explain previous beat", "explain next measure", "explain previous measure", "explain next chord", "explain previous chord", "read strings", "which strings are played this beat", "read measure strings", "read source", "read lyrics", "read tempo", "read tuning", "next beat", "previous beat", "next measure", "previous measure", "next bar", "previous bar", "next note", "previous note", "next string", "previous string", "first string", "last string", "next chord", "previous chord", "next section", "previous section", "start over", "first measure", "last measure", "go to the chorus", "go to chorus", "go to the verse", "go to verse", "go to the bridge", "go to bridge", "go to the intro", "go to the outro", "read notes", "read measure", "what chord", "read chord suggestions", "repeat", "repeat that" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
            help.Append("\r\n一个位置上的和弦音高\r\n说 read all notes here 听在此位置一起发声的每个所给音高。说 next note in chord 或 previous note in chord 由低到高或由高到低检查那些音高。这些命令不在音乐时间中移动。next note 移到下一个可导航的书面位置，它可以是休止；next played note 跳到所给的有音高攻击。\r\n");
            help.Append("\r\n编号钢琴谱表命令\r\n示例：go to staff two; next note on staff two; previous note on staff two; read staff two。\r\n模式：go to staff NUMBER; staff NUMBER; next note on staff NUMBER; previous note on staff NUMBER; read staff NUMBER。一到十六的谱表号需要所给的数字谱表标签。read staff two 阅读而不移动。其他所给标签使用谱表选择器或 next/previous staff 命令。谱表号不是手分配。\r\n段落跳转需要音乐中的段落标签。\r\n");
            help.Append("\r\n## Playback voice commands\r\n");
            foreach(string phrase in new string[] { "play", "play music", "pause", "resume", "slower", "faster", "normal speed", "current playback speed", "stop", "stop music" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
            help.Append("\r\n## Practice voice commands\r\n");
            help.Append("循环小节范围\r\n示例：loop measures four through eight，然后说 play。\r\n模式：loop measures FIRST through LAST; loop measures FIRST to LAST; loop measure FIRST through LAST; loop measure FIRST to LAST。每个数字是一到九百九十九且必须构成有效的存在范围。不要说 FIRST 或 LAST。\r\n\r\n");
            foreach(string phrase in new string[] { "read practice note", "next practice note", "previous practice note", "loop settings", "loop this measure", "stop looping", "clear loop", "count in on", "count in off", "bookmark here", "go to bookmark" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
            help.Append("\r\n## ChatGPT voice commands\r\n");
            help.Append("语音控制处理固定说出命令。对于书面 AI 问题，用 Alt+C 打开 ChatGPT、Claude 与 Gemini。Ctrl+Shift+C 打开问题窗口；那里的 Ctrl+Alt+J 选择 ChatGPT、Claude 或 Gemini。F4 连接 ChatGPT；Claude 与 Gemini 使用单独的 API 密钥。F5 聚焦问题，Enter 发送，F6 阅读答案。talk to guide 打开书面问题字段而不启动教师。\r\n");
            help.Append("\r\n## Speech and live teacher commands\r\n");
            foreach(string phrase in new string[] { "silence speech", "resume speech", "start teacher", "stop teacher", "talk to guide", "stop listening", "stop speaking", "speak replies on", "speak replies off" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
            help.Append("start teacher 连接已配置的实时课程，实时模式及其语音 API 密钥已设置好。stop teacher 结束该课程并保留已打开的语音控制聆听器。talk to guide 打开书面 AI 问题字段；只有明确的 start teacher 命令启动付费教师连接。voice help 显示此参考；它不会悄悄打开麦克风。\r\n");
            help.Append("\r\n## Help voice commands\r\n");
            foreach(string phrase in new string[] { "voice help", "list commands", "keyboard help", "user guide" }) { help.Append(phrase).Append("\r\n"); foreach(var alternative in AlternativePhrases.Where(p=>p.Value==phrase).OrderBy(p=>p.Key)) help.Append("Also accepted:\r\n").Append(alternative.Key).Append("\r\n"); }
            help.Append("\r\n文件命令打开普通键盘对话框。在另一读谱器命令之前完成或取消对话框。Escape 离开对话框。Ctrl+Alt+L 切换语音控制；确切的可选快捷键分配显示在实时菜单中。\r\n"); return help.ToString();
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
            wakeWord.CheckedChanged += delegate { try { new ReaderMicrophoneSettings { RequireWakeWord=wakeWord.Checked }.Save(); status.Text = WakeWordStatus; } catch(Exception ex) { status.Text=Loc.T("Wake word changed for this session; could not save: ")+ex.Message; } };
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
        public string WakeWordStatus { get { return RequireWakeWord ? Loc.T("Wake word on. Start each Voice control command with SpeakTab, for example SpeakTab next beat.") : Loc.T("Wake word off. Say ordinary reader commands such as next beat; no SpeakTab prefix required."); } }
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
            if(command=="stop listening") { Stop();return Loc.T("Voice control off. Use Ctrl+Alt+L or Start listening to turn it on again."); }
            if(command=="stop speaking") { CancelReply();return "Voice control returns text only. Its listening state is unchanged; use your screen reader controls to stop reading its text."; }
            if(command=="speak replies off") { CancelReply();speakResults.Checked=false;return "Voice control feedback uses your screen reader only. Replies remain as text. Voice control state is unchanged."; }
            if(command=="speak replies on") { speakResults.Checked=false;return Loc.T("Command replies use your screen reader."); }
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
            status.Text=Loc.T("Command replies use your screen reader.");status.Focus();
        }
        public void StopSpokenReply()
        {
            if (IsDisposed) return;
            CancelReply();
            status.Text = Loc.T("Voice control feedback is text only; use your screen reader controls to stop reading. Voice control remains ") + (IsListening ? Loc.T("on.") : Loc.T("off."));
            status.Focus();
        }
        private void Start()
        {
            try
            {
                var info = SpeechRecognitionEngine.InstalledRecognizers().FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "en");
                if (info == null) throw new InvalidOperationException(Loc.T("Windows has no English speech recognizer installed. Add English speech recognition in Windows language settings. Typed and keyboard controls still work."));
                engine = new SpeechRecognitionEngine(info); engine.LoadGrammar(CommandGrammar(info.Culture));
                var currentEngine=engine;
                engine.RecognizeCompleted += delegate(object sender, RecognizeCompletedEventArgs e) {
                    if(IsDisposed||!IsHandleCreated)return;
                    try { BeginInvoke((MethodInvoker)delegate {
                        if(!Object.ReferenceEquals(engine,currentEngine))return;
                        Stop();status.Text=Loc.T("Voice control listening ended. ")+(e.Error==null?Loc.T("Use Start listening or Ctrl+Alt+L to restart."):e.Error.Message);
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
                            status.Text = Loc.T("Heard: ") + e.Result.Text + ".\r\n" + result;
                            if(AnnounceReply!=null && !String.IsNullOrWhiteSpace(result) && !result.StartsWith("Speech silenced.") && !result.StartsWith("Speech resumed"))AnnounceReply(result);
                            // Avoid sending our local spoken confirmation into the live teacher's input.
                            if (speakResults.Checked && !(LiveTeacherActive!=null&&LiveTeacherActive()) && !String.IsNullOrWhiteSpace(result)) await SpeakReplyAsync(result);
                        } catch (Exception ex) { if(!IsDisposed)status.Text = Loc.T("Could not perform that command. ") + ex.Message; }
                    }); } catch (InvalidOperationException) { }
                };
                engine.SetInputToDefaultAudioDevice(); engine.RecognizeAsync(RecognizeMode.Multiple); Loc.SetText(listen,"Stop listening"); status.Text = Loc.T("Voice control is listening for supported spoken commands. ")+WakeWordStatus+Loc.T(" Say ")+(RequireWakeWord?"SpeakTab stop listening":"stop listening")+Loc.T(" or use this button to turn the microphone off.");
            }
            catch (Exception ex) { Stop(); status.Text = ex.Message; }
        }
        public void Stop()
        {
            CancelReply();
            suggestionPage=-1;
            var old = engine; engine = null; if (old != null) { try { old.RecognizeAsyncCancel(); } catch (InvalidOperationException) { } finally { old.Dispose(); } }
            if (!IsDisposed) { Loc.SetText(listen,"Start listening"); status.Text = Loc.T("Voice control off."); }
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
            catch (Exception ex) { if (!IsDisposed) status.Text += "\r\n" + String.Format(Loc.T("Windows voice could not speak this reply: {0}"), ex.Message); }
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


