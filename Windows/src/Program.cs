using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            // Enable .NET Framework 4.8 WinForms accessibility improvements
            // (UIA live regions and notifications) before any control is created.
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures", false);
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures.2", false);
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures.3", false);
            AppDomain.CurrentDomain.AssemblyResolve += ResolveEmbeddedAssembly;
            if (GuitarProImportWorker.IsInspectionCommand(args))
            {
                GuitarProImportWorker.RunInspection(args[1], args[2]);
                return;
            }
            if (GuitarProImportWorker.IsWorkerCommand(args))
            {
                int part = 0;
                if (args.Length == 4 && !Int32.TryParse(args[3], out part)) return;
                GuitarProImportWorker.Run(args[1], args[2], part);
                return;
            }
            if (PdfImportWorker.IsWorkerCommand(args))
            {
                PdfImportWorker.Run(args[1], args[2]);
                return;
            }
            if (args.Length > 0 && args[0] == "--install-speaktab-update") { Environment.Exit(SpeakTabUpdates.Install(args)); return; }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AppLocale.LoadPreference();
            ReaderForm form = new ReaderForm();
            if (args.Length > 0 && File.Exists(args[0]))
            {
                string firstFile = args[0];
                form.Shown += delegate { form.OpenPath(firstFile); };
            }
            form.Shown += delegate { SpeakTabUpdates.Startup(form); };
            if (args.Length == 0) form.Shown += delegate { form.BeginInvoke((MethodInvoker)delegate { form.ShowWelcome(true); }); };
            Application.Run(form);
        }

        private static Assembly ResolveEmbeddedAssembly(object sender, ResolveEventArgs args)
        {
            string name = new AssemblyName(args.Name).Name;
            string resource = "Embedded." + name + ".dll";
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource))
            {
                if (stream == null) return null;
                byte[] bytes = new byte[stream.Length];
                int offset = 0;
                while (offset < bytes.Length)
                {
                    int count = stream.Read(bytes, offset, bytes.Length - offset);
                    if (count == 0) throw new EndOfStreamException(resource);
                    offset += count;
                }
                return Assembly.Load(bytes);
            }
        }
    }

    // Every app dialog closes on Escape, including multiline edit controls.
    // Embedded conversation keeps its own stop-and-return behavior.
    internal static class ShortcutAccess
    {
        internal const string NoAutomaticMnemonicTag="SpeakTab.NoAutomaticMnemonic";
        private static char Key(string text, System.Collections.Generic.HashSet<char> used)
        {
            int mark=(text??"").IndexOf('&');
            if(mark>=0 && mark+1<text.Length){char preferred=Char.ToUpperInvariant(text[mark+1]);if(Char.IsLetterOrDigit(preferred)&&used.Add(preferred))return preferred;}
            foreach(char value in (text??"")+"ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789")
            {char key=Char.ToUpperInvariant(value);if(Char.IsLetterOrDigit(key)&&used.Add(key))return key;}
            return '\0';
        }
        private static string Label(string text,char key)
        {
            text=(text??"").Replace("&","");int index=text.ToUpperInvariant().IndexOf(key);
            return index<0?text+" (&"+key+")":text.Insert(index,"&");
        }
        public static void Menus(ToolStripItemCollection items,string path)
        {
            var used=new System.Collections.Generic.HashSet<char>();
            var choosePart=items.OfType<ToolStripMenuItem>().FirstOrDefault(item=>item.Text.Replace("&","").StartsWith("Choose musical part...",StringComparison.Ordinal));
            if(choosePart!=null)used.Add('1');
            foreach(ToolStripItem entry in items){var item=entry as ToolStripMenuItem;if(item==null)continue;char key=item==choosePart?'1':Key(VoiceControlNames.Legacy(item.Text),used);if(key=='\0')continue;if(item==choosePart)item.Text="Choose musical part...";item.Text=Label(item.Text,key);
                string route=path.Length==0?"Alt "+key:path+", then "+key;
                string direct=item.ShortcutKeys==Keys.None?(String.IsNullOrEmpty(item.ShortcutKeyDisplayString)?"":", shortcut "+item.ShortcutKeyDisplayString):", shortcut "+new KeysConverter().ConvertToString(item.ShortcutKeys);
                item.AccessibleName=item.Text.Replace("&","")+direct;
                string details=item.AccessibleDescription??"";
                if(details.StartsWith("Menu keys ",StringComparison.Ordinal)){
                    int separator=details.IndexOf(". ",StringComparison.Ordinal);
                    details=separator<0?"":details.Substring(separator+2);
                }
                item.AccessibleDescription="Menu keys "+route+(details.Length==0?"":". "+details);
                Menus(item.DropDownItems,route);
            }
        }
        public static void Buttons(Control root)
        {
            var used=new System.Collections.Generic.HashSet<char>("FNPHCVR");
            Buttons(root,used);
        }
        private static void Buttons(Control root,System.Collections.Generic.HashSet<char> used)
        {
            foreach(Control control in root.Controls){if((control is ButtonBase||control is ComboBox||control is Panel||control is GroupBox)&&!String.IsNullOrEmpty(control.AccessibleName)&&control.AccessibleName.Length>100){control.AccessibleDescription=control.AccessibleName;control.AccessibleName=String.IsNullOrWhiteSpace(control.Text)?"Controls":control.Text.Replace("&","");}var button=control as Button;
                if(button!=null&&!Object.Equals(button.Tag,NoAutomaticMnemonicTag)){char key=Key(button.Text,used);if(key!='\0'){string name=String.IsNullOrWhiteSpace(button.AccessibleName)?button.Text.Replace("&",""):button.AccessibleName;name=System.Text.RegularExpressions.Regex.Replace(name,@"(?:, Alt [A-Z0-9])+$","");if(name.Length>80){button.AccessibleDescription=name;name=button.Text.Replace("&","");}button.Text=Label(button.Text,key);button.UseMnemonic=true;button.AccessibleName=name+", Alt "+key;}}
                Buttons(control,used);
            }
        }
    }
    public class EscapeDialog : Form
    {
        private bool italianApplied;
        protected override void OnShown(EventArgs e){if(TopLevel)ShortcutAccess.Buttons(this);base.OnShown(e);ScoreWindowNavigation.Attach(this);
            if(!italianApplied){italianApplied=true;ItalianControls.Apply(this);}}
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData==(Keys.Control|Keys.D2)&&!Modal&&ScoreWindowNavigation.Return(this))return true;
            if(keyData == Keys.F1) { if (!(this is HelpForm)) ContextHelp.Show(this); return true; }
            if(keyData == Keys.Escape && TopLevel)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg,keyData);
        }
    }
    public sealed partial class ReaderForm : Form
    {
        private static string ReaderTitle { get { return "SpeakTab " + SpeakTabVersion.Display(typeof(ReaderForm).Assembly.GetName().Version); } }
        private readonly TextBox sourceBox;
        private StableScoreList eventList;
        private readonly ReaderExplanationBox detailBox;
        private readonly ComboBox tuningBox;
        private readonly TextBox customTuningBox;
        private int textCapo;
        private string textTuningNotice = String.Empty;
        private readonly TextBox statusBox;
        private readonly LiveChordRegion liveChordRegion;
        private readonly TextBox savedFileBox;
        private readonly Label introLabel;
        private readonly Label listLabel;
        private readonly Timer playTimer;
        private readonly AudioPlayer audio;
        private TabDocument document;
        private BeatChart beatChart;
        private string currentPath;
        private string lastSavedPath;
        private int[] openMidiNotes;
        private int nextPlayIndex;
        private string lastAudioPlaybackChord;
        private string lastNamedAudioPlaybackChord;
        private AudioLyricCue lastAudioPlaybackLyric;
        private AudioPcmData activeAudioPcm;
        private BeatChart activeAudioChart;
        private System.Threading.CancellationTokenSource playbackPending;
        private GuitarPlaybackPlan playbackPlan;
        private bool quietPlaybackAnnouncements;
        private bool followPlayback = true;
        private bool advancingPlaybackSelection;
        private readonly System.Diagnostics.Stopwatch playbackClock = new System.Diagnostics.Stopwatch();
        private readonly object readerPlaybackGate = new object();
        private LiveVoiceAudio readerPlaybackOutput;
        private bool readerPlaybackPaused;
        private int playbackSpeed = 100;
        private int playbackVolume = 100;
        private bool playbackMuted;
        private int practiceBpm = 90;
        private bool practiceStrum = true;
        private bool enhancedGuitarSound;
        private bool loadingFile;
        private bool openDialogPending;
        private int openGeneration;
        private string lastImportProblem;
        // The position list contains one measure at a time. These indexes map
        // its visible rows back to the complete imported score.
        private readonly List<int> visiblePositionIndexes = new List<int>();
        private readonly List<MeasureChoice> measureChoices = new List<MeasureChoice>();
        private readonly List<int> choiceIndexForPosition = new List<int>();
        private int selectedMeasureIndex = -1;
        private bool changingMeasure;
        private VoiceNavigationForm voiceNavigation;
        private int voiceStringIndex = -1;

        private sealed class MeasureChoice
        {
            public int Number;
            public int Ordinal;
            public int Total;
            public int Count;
            public bool TextTab;
            public int MeterNumerator, MeterDenominator;
            public string Summary;
            public string InferredChord;
            public readonly List<int> PositionIndexes = new List<int>();

            public override string ToString()
            {
                string meter = !TextTab && MeterNumerator > 0 && MeterDenominator > 0
                    ? MeterNumerator + "/" + MeterDenominator + ", " : String.Empty;
                return "Measure " + Number + " (" + Ordinal + " of " + Total + "), " + meter + Count +
                    (TextTab ? (Count == 1 ? " note group" : " note groups")
                             : (Count == 1 ? " reading position" : " reading positions")) +
                    (String.IsNullOrWhiteSpace(Summary) ? "." : ". " + Summary);
            }
        }

        private sealed class OpenResult
        {
            public string Text;
            public SavedReadingData Saved;
            public BeatChart Chart;
            public BeatChart PdfAlternativeChart;
            public string Error;
            public int PdfTotalPages;
            public int PdfSelectableTextPages;
            public int PdfOcrCandidatePages;
        }

        private sealed class PartInspectionResult
        {
            public GuitarProSongChoices Choices;
            public string Error;
        }


        private const string EnglishFindTabsText =
            "HOW TO FIND A TAB THIS APP CAN READ\r\n\r\n" +
            "Press Ctrl+O to open a song file, or copy selectable tab text from a webpage and press Ctrl+Shift+V. " +
            "Press Ctrl+D for the included practice example. A complete tester package also has original sample files in its fixtures folder. " +
            "Opening compatible music creates an accessible reading text file. Press Ctrl+5 to read its path.\r\n\r\n" +
            "For beat-by-beat chord practice in another song, choose a plain-text or PDF chart " +
            "with printed chord names, such as | F | G | Am | G |, chords above lyrics, or [G] inline before words. Each printed chord is counted as a four-beat practice bar. " +
            "This is a practice count unless the source states it matches the recording.\r\n\r\n" +
            "Guitar Pro score files ending in .gp3, .gp4, .gp5, .gpx, or .gp contain note timing and fret data. " +
            "Download the file itself and open it with Ctrl+O. Written chords are announced when supplied. When no chord symbols exist, some played note groups can support a possible chord suggestion at a beat; sparse or ambiguous notes remain unnamed. " +
            "For a dependable complete chord guide, choose a chart with printed chord names.\r\n\r\n" +
            "MuseScore .mscz or .mscx and MusicXML .musicxml, .xml, or .mxl scores can be opened with Ctrl+O. " +
            "These are notation files; named chords are available when the score contains chord symbols.\r\n\r\n" +
            "The app also opens six-string plain-text fret tabs: six nearby labelled lines with fret numbers such as 0, 2, or 3. " +
            "If timing is absent, the reader uses estimated beat labels based on spacing. It does not invent a printed chord name.\r\n\r\n" +
            "If you downloaded a Guitar Pro file, text file, or PDF: press Ctrl+O in this app. Choose the folder holding your file, select it, and press Enter. Playable readings can be saved as accessible description text.\r\n\r\n" +
            "If a web page shows chord bars or six-string tab lines as selectable text: copy the text, return to this app, " +
            "then press Ctrl+V from the beat list, or Ctrl+Shift+V from anywhere in the app. The app pastes, reads, and saves the description text. " +
            "F2 searches supported public sources and lists music only after an import check. Enter or Alt+D opens a selected music result in SpeakTab. Open selected page and Ultimate Guitar in browser are separate website actions. No checked result does not prove a song is unavailable. Open a saved MusicXML or other supported score with Ctrl+O.\r\n\r\n" +
            "For a PDF, choose Read available PDF text (limited) only when it contains a real chord chart or six-string tab. That choice can use local OCR on a scan, but it does not turn printed staff notes into a MusicXML score. Check extracted words and chords with Ctrl+1 because OCR can make mistakes. " +
            "A chord-and-lyrics page without beat marks " +
            "gets an inferred four-beat practice count, not exact recording timing. " +
            "The optional practice demo uses a beat-by-beat practice count because its chord sheet " +
            "does not contain six-string fret tab or exact recorded rhythm. Press Ctrl+D to open that example.";
        private static string FindTabsText { get { return AppLocale.ComposerReferenceText("reader.find-tabs-help", EnglishFindTabsText); } }

        private MainChatPanel mainChat;
        private TableLayoutPanel readerLayout;
        private string textRepairNotes;
        private readonly Form chatWindow;
        private TutorialsForm tutorialsForm;
        private CommandPaletteForm commandPalette;
        public ReaderForm()
        {
            Text = ReaderTitle;
            Name = "AccessibleGuitarTabReader";
            AccessibleName = "SpeakTab";
            AccessibleDescription = "SpeakTab - an accessible tab and score reader";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1000, 700);
            Size = new Size(1340, 900);
            Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Dpi;
            KeyPreview = true;
            KeyDown += OnReaderKeyDown;

            audio = new AudioPlayer();
            playTimer = new Timer();
            playTimer.Interval = 25;
            playTimer.Tick += OnPlayTick;
            openMidiNotes = StandardTuning();

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 13;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.AccessibleName = "Music reader";
            layout.AccessibleRole = AccessibleRole.Grouping;
            mainChat = new MainChatPanel(BuildMainChatPrompt, BuildLiveLessonContext, ReadLiveLessonTool, HandleLiveLessonActionAsync);
            mainChat.ReturnToReading = ReturnToReading;
            mainChat.TogglePlaybackAnnouncementsRequested = delegate
            {
                quietPlaybackAnnouncements = !quietPlaybackAnnouncements;
                AnnounceLiveMessage(quietPlaybackAnnouncements
                    ? AppLocale.Text("audio.analysis.announcements.quiet", "Playback announcements quiet.")
                    : AppLocale.Text("audio.analysis.announcements.on", "Playback announcements on."));
            };
            mainChat.SpeechMuteChanged += value => AnnounceReaderStatus(value ? "ChatGPT speech silenced." : "ChatGPT speech resumed.");
            chatWindow = new Form {
                Text = String.Format(AppLocale.Text("reader.chat.window.title", "SpeakTab - Written {0} questions"), mainChat.WrittenServiceName),
                AccessibleName = "Written " + mainChat.WrittenServiceName + " questions",
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(800, 660),
                MinimumSize = new Size(480, 420),
                ShowInTaskbar = false,
                KeyPreview = true
            };
            chatWindow.Controls.Add(mainChat);
            mainChat.ConversationTabChanged += written => {
                string title = written
                    ? String.Format(AppLocale.Text("reader.chat.tab.written", "Written {0} questions"), mainChat.WrittenServiceName)
                    : AppLocale.Text("reader.chat.tab.teacher", "AI teacher");
                chatWindow.Text = String.Format(AppLocale.Text("reader.window.title", "SpeakTab - {0}"), title);
                chatWindow.AccessibleName = title;
                if (written && !mainChat.FocusingWrittenQuestion)
                    AnnounceActiveTeacherAfterChatNavigation();
            };
            chatWindow.FormClosing += delegate(object sender, FormClosingEventArgs args)
            {
                if (args.CloseReason != CloseReason.UserClosing) return;
                args.Cancel = true;
                mainChat.CloseChat();
                ReturnToReading();
            };
            chatWindow.KeyDown += async delegate(object sender, KeyEventArgs args)
            {
                if (await HandleChatShortcut(args.KeyData)) args.SuppressKeyPress = true;
            };
            Disposed += delegate { chatWindow.Dispose(); };

            MenuStrip menu = CreateMenu();
            MainMenuStrip = menu;
            var shell = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty, Padding = Padding.Empty };
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            shell.Controls.Add(menu, 0, 0);
            openWindowTabs = new TabControl {
                Dock = DockStyle.Top, Height = 29, Visible = false,
                AccessibleName = "Open SpeakTab windows",
                AccessibleDescription = "The Reader tab and the open Composer tab. Select Open Composer to return to the same composition. Alt+W also returns to it.",
                TabIndex = 0
            };
            openWindowTabs.TabPages.Add(new TabPage("Reader") { AccessibleName = "Reader tab" });
            openWindowTabs.SelectedIndexChanged += delegate {
                if (openWindowTabs.SelectedTab == composerTab && composerWindow != null && !composerWindow.IsDisposed)
                    BeginInvoke((MethodInvoker)delegate { ReturnToComposer(); });
            };
            Activated += delegate {
                if (openWindowTabs != null && openWindowTabs.TabPages.Count > 0 && openWindowTabs.SelectedIndex != 0)
                    openWindowTabs.SelectedIndex = 0;
            };
            shell.Controls.Add(openWindowTabs, 0, 1);
            shell.Controls.Add(layout, 0, 2);
            Controls.Add(shell);

            introLabel = NewLabel("Ctrl+O: Open music.\r\nAlt+F, then F: Find music.");
            introLabel.AutoSize = true;
            layout.Controls.Add(introLabel, 0, 1);
            layout.Controls.Add(NewLabel("Music source or score summary (Ctrl+1):"), 0, 2);

            sourceBox = new TextBox();
            sourceBox.Multiline = true;
            sourceBox.ScrollBars = ScrollBars.Both;
            sourceBox.WordWrap = false;
            sourceBox.AcceptsTab = false;
            sourceBox.MaxLength = 1000000;
            sourceBox.Dock = DockStyle.Fill;
            sourceBox.Margin = new Padding(10, 1, 10, 4);
            sourceBox.Font = new Font("Consolas", 10F);
            sourceBox.AccessibleName = "Music source or score summary";
            sourceBox.AccessibleRole = AccessibleRole.Text;
            sourceBox.AccessibleDescription = "Paste or type six-string plain text tablature, then press Control Enter to parse";
            sourceBox.TabIndex = 0;
            layout.Controls.Add(sourceBox, 0, 3);

            readerLayout=layout;
            SetUpMusicalPartSelector(layout);

            listLabel = NewLabel("Current beat (Ctrl+2; Left and Right Arrow continue across measures):");
            layout.Controls.Add(listLabel, 0, 5);
            eventList = new StableScoreList();
            eventList.Dock = DockStyle.Fill;
            eventList.Margin = new Padding(10, 1, 10, 4);
            eventList.IntegralHeight = false;
            eventList.HorizontalScrollbar = true;
            eventList.AccessibleName = "Notes and chords";
            eventList.AccessibleRole = AccessibleRole.List;
            eventList.AccessibleDescription = "In a score with multiple supplied staves, Up and Down move through every item at the current beat. Left and Right follow the selected item's staff to its previous or next new note. Without a staff choice, Left and Right move through score time. Control Left and Control Right jump by measure. Alt Left and Alt Right go to chord changes.";
            eventList.TabIndex = 7;
            eventList.SelectedIndexChanged += OnSelectionChanged;
            eventList.DoubleClick += delegate { PlayFromSelection(); };
            layout.Controls.Add(eventList, 0, 6);

            layout.Controls.Add(NewLabel("Beat attributes (Tab from the score):"), 0, 7);
            detailBox = new ReaderExplanationBox();
            detailBox.Multiline = true;
            detailBox.ReadOnly = true;
            detailBox.ScrollBars = ScrollBars.Vertical;
            detailBox.Dock = DockStyle.Fill;
            detailBox.Margin = new Padding(10, 1, 10, 4);
            detailBox.AccessibleName = "Full description of current beat";
            detailBox.AccessibleDescription = "Full details of the selected beat. F1 explains the reading styles.";
            detailBox.AccessibleRole = AccessibleRole.Text;
            detailBox.Enter += OnExplanationEntered;
            detailBox.AccessibleDescription += " Read with text navigation keys in NVDA, JAWS, or another screen reader.";
            detailBox.TabIndex = 8;
            layout.Controls.Add(detailBox, 0, 8);

            FlowLayoutPanel tuningRow = NewRow();
            Label tuningLabel = NewInlineLabel("Playback tuning (open Tuning with Ctrl+4):");
            tuningRow.Controls.Add(tuningLabel);
            tuningBox = new ComboBox();
            tuningBox.DropDownStyle = ComboBoxStyle.DropDownList;
            tuningBox.Width = 200;
            tuningBox.AccessibleName = "Playback tuning selector";
            tuningBox.AccessibleRole = AccessibleRole.ComboBox;
            tuningBox.AccessibleDescription = "Practice playback setting, separate from source-supplied tuning. Choose Standard, Drop D, half step down, or Custom.";
            tuningBox.Items.AddRange(new object[] { "Standard", "Drop D", "Half step down", "Custom" });
            tuningBox.SelectedIndex = 0;
            tuningBox.TabIndex = 9;
            tuningBox.SelectedIndexChanged += OnTuningChanged;
            tuningRow.Controls.Add(tuningBox);
            tuningRow.Controls.Add(NewInlineLabel("Custom, high to low:"));
            customTuningBox = new TextBox();
            customTuningBox.Width = 260;
            customTuningBox.Text = "E4 B3 G3 D3 A2 E2";
            customTuningBox.Enabled = false;
            customTuningBox.AccessibleName = "Custom open string notes, high to low";
            customTuningBox.AccessibleRole = AccessibleRole.Text;
            customTuningBox.AccessibleDescription = "Enter six notes such as E4 B3 G3 D3 A2 E2, then press Control Enter";
            customTuningBox.TabIndex = 10;
            tuningRow.Controls.Add(customTuningBox);
            layout.Controls.Add(tuningRow, 0, 9);tuningRow.Visible=false;layout.RowStyles[9].Height=0;

            layout.RowStyles[10].Height = 0;

            statusBox = new ReaderStatusBox();
            statusBox.ReadOnly = true;
            statusBox.Dock = DockStyle.Fill;
            statusBox.Margin = new Padding(10, 2, 10, 2);
            statusBox.BorderStyle = BorderStyle.None;
            statusBox.BackColor = SystemColors.Control;
            statusBox.AccessibleName = "Status";
            statusBox.AccessibleRole = AccessibleRole.Text;
            statusBox.AccessibleDescription = "Current app status";
            statusBox.Text = "Ctrl+O opens a file. Ctrl+V pastes a tab link or music.";
            statusBox.TabIndex = 12;statusBox.TabStop=false;
            layout.Controls.Add(statusBox, 0, 11);
            liveChordRegion = new LiveChordRegion();
            liveChordRegion.Location = new Point(ClientSize.Width - 2, ClientSize.Height - 2);
            liveChordRegion.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.Add(liveChordRegion);
            liveChordRegion.BringToFront();

            TableLayoutPanel savedFileRow = new TableLayoutPanel();
            savedFileRow.Dock = DockStyle.Fill;
            savedFileRow.ColumnCount = 2;
            savedFileRow.RowCount = 1;
            savedFileRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
            savedFileRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            savedFileRow.Controls.Add(NewInlineLabel("Saved text file path (Ctrl+5):"), 0, 0);
            savedFileBox = new TextBox();
            savedFileBox.ReadOnly = true;
            savedFileBox.Dock = DockStyle.Fill;
            savedFileBox.Margin = new Padding(2, 5, 10, 3);
            savedFileBox.AccessibleName = "Saved description text file path";
            savedFileBox.AccessibleRole = AccessibleRole.Text;
            savedFileBox.AccessibleDescription = "File > Save file (Ctrl+S) saves this reading in the folder you choose. Closing or switching asks before saving unsaved work. Press Control 2 to read the tab. Use Control A and Control C to copy this path.";
            savedFileBox.Text = AppLocale.Text("reader.no.saved.file",
                "No text file saved for this reading yet. Press Ctrl+S to save one.");
            savedFileBox.TabIndex = 13;
            savedFileRow.Controls.Add(savedFileBox, 1, 0);
            layout.Controls.Add(savedFileRow, 0, 12);savedFileRow.Visible=false;layout.RowStyles[12].Height=0;
            SetUpReaderBraillePanel(layout);


            Shown += delegate
            {
                if (beatChart != null || (document != null && document.Events.Count > 0)) FocusScore();
                else FocusMusicSource();
            };
            mainChat.StatusChanged+=text=>{if(!IsDisposed){AnnounceReaderStatus(text);}};
            FormClosing += OnFormClosing;
            LoadPracticePreferences();
            InitializeMidiFootPedalControl();
        }

        private static Label NewLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Margin = new Padding(10, 0, 10, 0);
            return label;
        }

        private static Label NewInlineLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Margin = new Padding(8, 8, 2, 0);
            return label;
        }

        private static FlowLayoutPanel NewRow()
        {
            FlowLayoutPanel row = new FlowLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.WrapContents = false;
            row.AutoScroll = true;
            row.Margin = new Padding(4, 0, 4, 0);
            return row;
        }

        ScoreComposerForm composerWindow;
        private ScoreComposerForm tabbedComposer;
        private TabControl openWindowTabs;
        private TabPage composerTab;
        private void TrackOpenComposer()
        {
            if (composerWindow == null || composerWindow.IsDisposed) return;
            if (!Object.ReferenceEquals(tabbedComposer, composerWindow))
            {
                if (tabbedComposer != null) tabbedComposer.FormClosed -= OnComposerFormClosed;
                tabbedComposer = composerWindow;
                tabbedComposer.FormClosed += OnComposerFormClosed;
            }
            if (openWindowTabs == null || IsDisposed) return;
            if (composerTab == null)
                composerTab = new TabPage("Open Composer") {
                    AccessibleName = "Open Composer tab",
                    AccessibleDescription = "Return to the existing composition. Alt+W opens the same window."
                };
            if (!openWindowTabs.TabPages.Contains(composerTab))
                openWindowTabs.TabPages.Add(composerTab);
            openWindowTabs.Visible = true;
        }

        private void OnComposerFormClosed(object sender, FormClosedEventArgs args)
        {
            var closed = sender as ScoreComposerForm;
            if (closed != tabbedComposer) return;
            closed.FormClosed -= OnComposerFormClosed;
            tabbedComposer = null;
            if (composerWindow == closed) composerWindow = null;
            if (openWindowTabs != null && !openWindowTabs.IsDisposed)
            {
                openWindowTabs.SelectedIndex = 0;
                if (composerTab != null) openWindowTabs.TabPages.Remove(composerTab);
                openWindowTabs.Visible = false;
            }
        }
        private void ShowScoreComposer()
        {
            if (voiceNavigation != null && !voiceNavigation.IsDisposed) voiceNavigation.Stop();
            if (mainChat != null) mainChat.StopConversation();
            if(composerWindow!=null&&!composerWindow.IsDisposed){composerWindow.Show();composerWindow.Activate();TrackOpenComposer();composerWindow.StartNewScore();return;}
            composerWindow=new ScoreComposerForm(mainChat.Connection,true);composerWindow.Show(this);TrackOpenComposer();
        }

        private void ReturnToComposer()
        {
            if (composerWindow != null && !composerWindow.IsDisposed)
            {
                composerWindow.Show();
                composerWindow.Activate();
            }
            else statusBox.Text = "No composition is open. Choose New score to create one.";
        }

        private bool importingComposition;
        private async Task EditReadingAsComposition()
        {
            if(importingComposition)return;
            string original=currentPath;
            importingComposition=true;
            try
            {
                var imported=await Task.Run(()=>MusicXmlLoader.ImportComposition(original));
                if(IsDisposed||!String.Equals(original,currentPath,StringComparison.OrdinalIgnoreCase))return;
                using(var review=new ComposerFields("Review editable music copy","Open editable copy"))
                {
                    var report=review.TextField("What the editable copy contains",imported.Review,true);
                    report.ReadOnly=true;report.Height=280;
                    review.Shown+=delegate{report.Focus();report.Select(0,0);};
                    if(review.ShowDialog(this)!=DialogResult.OK)return;
                }
                bool create=composerWindow==null||composerWindow.IsDisposed;
                if(create)composerWindow=new ScoreComposerForm(mainChat.Connection);
                if(!composerWindow.OpenCompositionCopy(imported.Score))return;
                composerWindow.Show(this);composerWindow.Activate();TrackOpenComposer();
            }
            catch(Exception error)
            {
                if(!IsDisposed)MessageBox.Show(this,error.GetBaseException().Message,"Edit as composition",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            finally{importingComposition=false;}
        }

        private MenuStrip CreateMenu()
        {
            MenuStrip menu = new ReaderMenuStrip();
            menu.Dock = DockStyle.Fill;
            ToolStripMenuItem file = new ToolStripMenuItem("&File");
            file.DropDownItems.Add(NewMenuItem("&Open music file...", Keys.Control | Keys.O, OnOpenClick));
            file.DropDownItems.Add(NewMenuItem("&Find song tabs and chord charts...", Keys.F2, OnFindTabsClick));
            file.DropDownItems.Add(NewMenuItem("Find notation (&Q)...", Keys.Control|Keys.Shift|Keys.F, delegate { ShowScoreLookup(); }));
            file.DropDownItems.Add(NewMenuItem("&Repair with AI...", Keys.None, delegate { ShowFileRemediation(); }));
            var repairAnother = NewMenuItem("Repair another file with AI in app...", Keys.None, delegate { ShowFileRemediation(true); });
            file.DropDownItems.Add(NewMenuItem("Continue saved PDF repair... (&1)", Keys.None, delegate { ShowSavedPdfRepair(); }));
            file.DropDownItems.Add(NewMenuItem("Open repaired &MusicXML...", Keys.None, delegate { OpenRepairedMusic(); }));
            file.DropDownItems.Add(NewMenuItem("Import PDF or sc&anned music...", Keys.Control | Keys.Shift | Keys.O, OnOpenClick));
            var choosePart = NewMenuItem("Choose musical part...", Keys.Control | Keys.T, OnChoosePartClick);
            file.DropDownItems.Add(NewMenuItem("Ask about or correct reading te&xt...", Keys.Control | Keys.R, OnReviewClick));
            file.DropDownItems.Add(NewMenuItem("Open practice &demo", Keys.Control | Keys.D, OnDreamsClick));
            file.DropDownItems.Add(NewMenuItem("&New tab for pasting", Keys.Control | Keys.N, OnNewTabClick));
            file.DropDownItems.Add(NewMenuItem("&Paste copied webpage tab", Keys.Control | Keys.Shift | Keys.V, OnPasteCopiedClick));
            file.DropDownItems.Add(NewMenuItem("Atta&ch copied chord chart to score", Keys.Control | Keys.Shift | Keys.A, OnAttachChordClick));
            file.DropDownItems.Add(NewMenuItem("Read ta&b text", Keys.Control | Keys.Enter, OnParseClick));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(NewMenuItem("&Save reading...", Keys.Control | Keys.S, OnExportClick));
            file.DropDownItems.Add(NewMenuItem("Open sa&ved reading", Keys.None, OnOpenSavedClick));
            var showSaved = NewMenuItem("Show saved reading in folder", Keys.None, OnShowSavedFolderClick);
            var copySaved = NewMenuItem("Copy saved reading path", Keys.None, OnCopySavedPathClick);
            file.DropDownItems.Add(NewMenuItem("Review repair notes (&K)...", Keys.None, delegate { ShowRepairNotesDialog(); }));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(NewMenuItem("Ex&it", Keys.Alt | Keys.F4, delegate { Close(); }));
            ToolStripMenuItem navigate = new ToolStripMenuItem("&Navigate");
            navigate.DropDownItems.Add(NewMenuItem("&Music source or score summary", Keys.Control | Keys.D1, delegate { FocusMusicSource(); }));
            navigate.DropDownItems.Add(NewMenuItem("&Beats and chords", Keys.Control | Keys.D2, delegate { ReturnToReading(); }));
            navigate.DropDownItems.Add(NewMenuItem("&Explanation", Keys.Control | Keys.D3, delegate { FocusCurrentExplanation(); }));
            navigate.DropDownItems.Add(NewMenuItem("&Tuning", Keys.Control | Keys.D4, delegate { FocusCurrentTuning(); }));
            navigate.DropDownItems.Add(NewMenuItem("Reader status",Keys.None,delegate{ShowReaderStatus();}));
            navigate.DropDownItems.Add(NewMenuItem("Saved text file path", Keys.Control | Keys.D5, delegate { FocusSavedFilePath(); }));
            var markings=new ToolStripMenuItem("Find musical markings");
            foreach(string kind in new[]{"Bends","Slides","Trills","Vibrato","Dynamics"}) {
                var section=new ToolStripMenuItem(kind);
                string selectedKind=kind;
                section.DropDownItems.Add(NewMenuItem("Next",kind=="Dynamics" ? Keys.Control | Keys.Shift | Keys.D : Keys.None,delegate{FindMusicalMark(selectedKind,1);}));
                section.DropDownItems.Add(NewMenuItem("Previous",kind=="Dynamics" ? Keys.Control | Keys.Alt | Keys.D : Keys.None,delegate{FindMusicalMark(selectedKind,-1);}));
                markings.DropDownItems.Add(section);
            }
            navigate.DropDownItems.Add(markings);
            navigate.DropDownItems.Add(NewMenuItem("&Jump to bar or measure", Keys.Control | Keys.G, delegate { ShowMeasureJump(); }));
            navigate.DropDownItems.Add(NewMenuItem("Previous measure", Keys.Control | Keys.PageUp, delegate { GoToAdjacentMeasure(-1); }));
            navigate.DropDownItems.Add(NewMenuItem("Next measure", Keys.Control | Keys.PageDown, delegate { GoToAdjacentMeasure(1); }));
            navigate.DropDownItems.Add(NewMenuItem("Previous position (Left Arrow in score)", Keys.Alt | Keys.Shift | Keys.PageUp, delegate { GoToAdjacentPosition(-1); }));
            navigate.DropDownItems.Add(NewMenuItem("Next position (Right Arrow in score)", Keys.Alt | Keys.Shift | Keys.PageDown, delegate { GoToAdjacentPosition(1); }));
            var scoreTime = new ToolStripMenuItem("&Score time");
            scoreTime.DropDownItems.Add(NewMenuItem("&Previous beat across all staves", Keys.None,
                delegate { MoveToAdjacentPosition(-1, true); }));
            scoreTime.DropDownItems.Add(NewMenuItem("&Next beat across all staves", Keys.None,
                delegate { MoveToAdjacentPosition(1, true); }));
            navigate.DropDownItems.Add(scoreTime);
            navigate.DropDownItems.Add(NewMenuItem("First note group (Ctrl+Home in score)", Keys.None, delegate { GoToGlobalPosition(NavigationStart(0), true); }));
            navigate.DropDownItems.Add(NewMenuItem("Last note group (Ctrl+End in score)", Keys.None, delegate { GoToGlobalPosition(NavigationStart(PositionCount() - 1), true); }));
            navigate.DropDownItems.Add(NewMenuItem("Previous chord change", Keys.Alt | Keys.Left, OnPreviousChordClick));
            navigate.DropDownItems.Add(NewMenuItem("Next chord change", Keys.Alt | Keys.Right, OnNextChordClick));
            navigate.DropDownItems.Add(NewMenuItem("Measure chords and l&yrics...", Keys.Control | Keys.Alt | Keys.Y,
                delegate { ShowMeasureChordsAndLyrics(); }));
            navigate.DropDownItems.Add(NewMenuItem("Next played note", Keys.None, delegate { statusBox.Text = NextPlayedNote(); }));
            navigate.DropDownItems.Add(NewMenuItem("Copy current explanation (Ctrl+C in score)", Keys.None, delegate { if (eventList.SelectedIndex >= 0 && detailBox.TextLength > 0) { Clipboard.SetText(detailBox.Text); statusBox.Text = "Current explanation copied."; } else statusBox.Text = "Open music and select a score position first."; }));
            braillePanelMenu=NewMenuItem("Braille music panel (&5)",Keys.Alt|Keys.Shift|Keys.B,delegate { OpenReaderBraillePanel(); });
            navigate.DropDownItems.Add(braillePanelMenu);
            ToolStripMenuItem playback = new ToolStripMenuItem("&Playback");
            playback.DropDownItems.Add(NewMenuItem("&Play from selection", Keys.Control | Keys.P, OnPlayClick));
            playback.DropDownItems.Add(NewMenuItem("&Stop", Keys.Control | Keys.Shift | Keys.P, OnStopClick));
            var follow = new ToolStripMenuItem("&Follow playback") { CheckOnClick = true };
            playback.DropDownOpening += delegate { follow.Checked = followPlayback; };
            follow.Click += delegate
            {
                followPlayback = follow.Checked;
                statusBox.Text = followPlayback ? "Follow playback on." : "Follow playback off.";
                SavePracticePreferences();
            };
            playback.DropDownItems.Add(follow);
            playback.DropDownItems.Add(new ToolStripSeparator());
            playback.DropDownItems.Add(NewMenuItem("Speed &down 10%", Keys.Control | Keys.Shift | Keys.PageDown, delegate { ChangePlaybackSpeed(playbackSpeed - 10); }));
            playback.DropDownItems.Add(NewMenuItem("Speed &up 10%", Keys.Control | Keys.Shift | Keys.PageUp, delegate { ChangePlaybackSpeed(playbackSpeed + 10); }));
            playback.DropDownItems.Add(NewMenuItem("&Normal speed (100%)", Keys.None, delegate { ChangePlaybackSpeed(100); }));
            playback.DropDownItems.Add(NewMenuItem("&Current playback speed", Keys.None, delegate { AnnounceReaderStatus("Playback speed " + playbackSpeed + " percent."); statusBox.Focus(); }));
            playback.DropDownItems.Add(new ToolStripSeparator());
            playback.DropDownItems.Add(NewMenuItem("Volume up 10%", Keys.None, delegate { ChangePlaybackVolume(10); }));
            playback.DropDownItems.Add(NewMenuItem("Volume down 10%", Keys.None, delegate { ChangePlaybackVolume(-10); }));
            playback.DropDownItems.Add(NewMenuItem("Mute or unmute playback", Keys.None, delegate { TogglePlaybackMute(); }));
            playback.DropDownItems.Add(NewMenuItem("Current playback volume", Keys.None, delegate { ReportPlaybackVolume(); }));
            playback.DropDownItems.Add(new ToolStripSeparator());
            ToolStripMenuItem help = new ToolStripMenuItem("&Help");
            help.DropDownItems.Add(NewMenuItem("&Guided tutorials...", Keys.None, delegate { ShowTutorials(); }));
            help.DropDownItems.Add(NewMenuItem("&User guide", Keys.None, delegate { ShowReleaseDocument("SpeakTab User Guide.txt", "User guide"); }));
            help.DropDownItems.Add(NewMenuItem("Braille music course (&8)...", Keys.None,
                delegate { ShowReaderBrailleLessons(); }));
            help.DropDownItems.Add(NewMenuItem("&Help for focused control", Keys.F1, OnHelpClick));
            help.DropDownItems.Add(NewMenuItem("&Complete keyboard reference", Keys.None, delegate { ShowReleaseDocument("Keyboard Shortcuts.txt", "Keyboard shortcuts"); }));
            help.DropDownItems.Add(NewMenuItem("Custo&mize keyboard shortcuts...", Keys.None, delegate { CustomizeKeyboardShortcuts(); }));
            help.DropDownItems.Add(NewMenuItem("&Find a command...", Keys.Control | Keys.Alt | Keys.P, delegate { ShowCommandPalette(); }));
            help.DropDownItems.Add(NewMenuItem("&Check for updates", Keys.None, delegate { SpeakTabUpdates.Show(this); }));
            help.DropDownItems.Add(NewMenuItem("Report a &bug / email the developer", Keys.Control | Keys.Shift | Keys.B, delegate { ShowProblemReport(); }));
            menu.Items.Add(file);
            AddPianoStaffMenu(navigate);menu.Items.Add(navigate);
            menu.Items.Add(playback);
            var practice = AddPracticeMenu(menu);
            var chat=new ToolStripMenuItem("&ChatGPT");
            chat.DropDownItems.Add(NewMenuItem("&Open or hide written ChatGPT questions",Keys.Control|Keys.Shift|Keys.C,async delegate{await HandleChatShortcut(Keys.Control|Keys.Shift|Keys.C);}));
            chat.DropDownItems.Add(NewMenuItem("Choose answer service (&J)",Keys.Control|Keys.Alt|Keys.J,async delegate{await HandleChatShortcut(Keys.Control|Keys.Alt|Keys.J);}));
            chat.DropDownItems.Add(NewMenuItem("&Connect ChatGPT",Keys.F4,async delegate{await HandleChatShortcut(Keys.F4);}));
            chat.DropDownItems.Add(NewMenuItem("&Refresh models",Keys.None,async delegate{ShowChatWindow();await mainChat.RefreshModelsAsync();}));
            chat.DropDownItems.Add(NewMenuItem("&Focus ChatGPT question",Keys.F5,async delegate{await HandleChatShortcut(Keys.F5);}));
            chat.DropDownItems.Add(NewMenuItem("R&ead full answer",Keys.F6,async delegate{await HandleChatShortcut(Keys.F6);}));
            chat.DropDownItems.Add(NewMenuItem("C&hoose model",Keys.Control|Keys.Alt|Keys.M,async delegate{await HandleChatShortcut(Keys.Control|Keys.Alt|Keys.M);}));
            chat.DropDownItems.Add(NewMenuItem("C&onnection status",Keys.Control|Keys.Alt|Keys.C,async delegate{await HandleChatShortcut(Keys.Control|Keys.Alt|Keys.C);}));
            var voiceMenu=new ToolStripMenuItem("&Voice");
            voiceMenu.DropDownItems.Add(NewMenuItem("&Start continuous AI teacher",Keys.F8,delegate{QueueChatShortcut(Keys.F8);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("S&top AI teacher and microphone",Keys.F9,delegate{QueueChatShortcut(Keys.F9);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("S&ilence or resume playback announcements",Keys.F12,delegate{QueueChatShortcut(Keys.F12);}));
            var silenceChatSpeech = NewMenuItem("Temporarily si&lence ChatGPT speech",Keys.None,
                delegate { mainChat.SetSpokenRepliesMuted(true); });
            silenceChatSpeech.AccessibleDescription =
                "Pause ChatGPT answer audio temporarily. The saved Speak ChatGPT answers choice remains available.";
            var resumeChatSpeech = NewMenuItem("&Resume ChatGPT speech",Keys.None,
                delegate { mainChat.SetSpokenRepliesMuted(false); });
            resumeChatSpeech.AccessibleDescription =
                "Resume ChatGPT answer audio when spoken answers are enabled.";
            voiceMenu.DropDownOpening += delegate {
                silenceChatSpeech.Enabled = !mainChat.RegularSpeechMuted;
                resumeChatSpeech.Enabled = mainChat.RegularSpeechMuted;
            };
            voiceMenu.DropDownItems.Add(silenceChatSpeech);
            voiceMenu.DropDownItems.Add(resumeChatSpeech);
            voiceMenu.DropDownItems.Add(NewMenuItem("R&eplay answer",Keys.F7,delegate{QueueChatShortcut(Keys.F7);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("&Voice settings",Keys.Control|Keys.Alt|Keys.O,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.O);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("&Choose AI voice",Keys.Control|Keys.Alt|Keys.V,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.V);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("Re&member AI teacher access key on/off",Keys.Control|Keys.Alt|Keys.R,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.R);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("S&ave voice setup",Keys.Control|Keys.Alt|Keys.K,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.K);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("A&dd alternate lesson reference file...",Keys.Control|Keys.Alt|Keys.F,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.F);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("AI teacher API access key",Keys.Control|Keys.Shift|Keys.K,delegate{QueueChatShortcut(Keys.Control|Keys.Shift|Keys.K);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("Explain conversation speech ro&uting",Keys.Control|Keys.Alt|Keys.W,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.W);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("S&peak ChatGPT answers on/off",Keys.Control|Keys.Alt|Keys.S,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.S);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("Read voice status",Keys.Control|Keys.Alt|Keys.I,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.I);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("Test voice",Keys.Control|Keys.Alt|Keys.T,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.T);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("Faster speec&h",Keys.Control|Keys.Alt|Keys.Up,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.Up);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("Slo&wer speech",Keys.Control|Keys.Alt|Keys.Down,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.Down);}));
            voiceMenu.DropDownItems.Add(NewMenuItem("Restart ChatGPT dictatio&n after replies",Keys.Control|Keys.Alt|Keys.H,delegate{QueueChatShortcut(Keys.Control|Keys.Alt|Keys.H);}));
            var freeMicrophone = NewMenuItem("Voice control on/off (&G)",Keys.Control|Keys.Alt|Keys.L,delegate{ToggleFreeReaderMicrophone();});
            freeMicrophone.CheckOnClick = true;
            voiceMenu.DropDownOpening += delegate { freeMicrophone.Checked = voiceNavigation != null && !voiceNavigation.IsDisposed && voiceNavigation.IsListening; };
            voiceMenu.DropDownItems.Add(freeMicrophone);
            voiceMenu.DropDownItems.Add(NewMenuItem("Voice control window",Keys.None,delegate{ShowVoiceCommands();}));
            voiceMenu.DropDownItems.Add(NewMenuItem("Voice control, AI teacher and speech help",Keys.None,delegate{ShowVoiceModeHelp();}));
            AddVoiceCommandMenus(menu, navigate, voiceMenu);
            voiceMenu.DropDownItems.Add(NewMenuItem("Teacher profile and spoken onboarding...", Keys.None, delegate { ShowTeacherProfile(); }));
            file.DropDownItems.Add(NewMenuItem("My readin&gs...", Keys.None, delegate { ShowMyReadings(); }));
            var exportCopy = NewMenuItem("Export reading copy as text, Markdown or HTML...", Keys.None, delegate { ExportDialog(); });
            var exportBraille = NewMenuItem("Export textual braille BRF...", Keys.None, delegate { ExportTextualBraille(); });
            file.DropDownItems.Add(NewMenuItem("Companion chord or &lyric sheet...", Keys.None, delegate { ShowCompanionHelp(); }));
            file.DropDownItems.Add(NewMenuItem("New score...", Keys.None, delegate { ShowScoreComposer(); }));
            file.DropDownItems.Add(NewMenuItem("Return to composer (&2)", Keys.Alt | Keys.W, delegate { ReturnToComposer(); }));
            navigate.DropDownItems.Add(NewMenuItem("&Go to Beat attributes", Keys.None, delegate { FocusFullBeatDescription(); }));
            var findMarking = NewMenuItem("Find a markin&g...", Keys.None,
                delegate { ShowFindMusicalMarkDialog(); });
            navigate.DropDownItems.Add(findMarking);
            navigate.DropDownItems.Add(NewMenuItem("Written picking and strumming",Keys.Control | Keys.Shift | Keys.W,delegate{ShowWrittenPatterns();}));
            playback.DropDownItems.Add(NewMenuItem("Playback settings",Keys.None,delegate{ShowPlaybackSettings(false);}));
            playback.DropDownItems.Add(NewMenuItem("Choose instrument sound...",Keys.None,delegate{ShowPlaybackSettings(true);}));
            playback.DropDownItems.Add(NewMenuItem("Play&back parts...",Keys.None,delegate{ChoosePlaybackParts();}));
            playback.DropDownItems.Add(NewMenuItem("Play checked parts (&M)",Keys.None,delegate{PlayCheckedParts(false);}));
            var midiFootPedal = NewMenuItem("&MIDI foot pedal control...", Keys.Control | Keys.Alt | Keys.F7,
                delegate { ShowMidiFootPedalSettings(); });
            playback.DropDownItems.Add(midiFootPedal);
            AddNavigationSoundOptions(playback);
            menu.Items.Add(chat);menu.Items.Add(voiceMenu);menu.Items.Add(help);
            var scoreInformationMenu = NewMenuItem("Score information", Keys.Control | Keys.Shift | Keys.I, delegate { ShowScoreInformation(); });
            navigate.DropDownItems.Add(scoreInformationMenu);
            AddReadingAreaNavigation(navigate);
            AddPracticeExchangeMenus(menu,file);
            file.DropDownItems.Add(NewMenuItem(NativeMidiExport.Command+" (&3)",Keys.None,delegate{ExportReadingMidi();}));
            file.DropDownItems.Add(NewMenuItem("Correct music in a copy (&4)...",Keys.None,delegate{CorrectMusicInCopy();}));
            file.DropDownItems.Add(NewMenuItem("Edit as composition (&E)...",Keys.Control | Keys.Alt | Keys.E,async delegate{await EditReadingAsComposition();}));
            file.DropDownItems.Add(NewMenuItem("Export Guitar Pro as MusicXML (&6)...", Keys.None, async delegate { await ExportOpenGuitarProAsMusicXml(); }));
            file.DropDown = InstallFileCommandsMenu(file, choosePart, showSaved, copySaved, exportCopy, exportBraille);
            KeepFileShortcut(repairAnother);
            KeepFileShortcut(showSaved);
            KeepFileShortcut(copySaved);
            KeepFileShortcut(exportCopy);
            KeepFileShortcut(exportBraille);
            navigate.DropDownItems.Add(choosePart);
            AssignDirectReaderShortcuts(menu);
            choosePart.Text = "Choose musical part... (&1)";
            readerShortcutActions.Single(a=>a.Id=="File > New score...").Item.Text="New score... (&J)";
            readerShortcutActions.Single(a=>a.Id=="File > Repair score in ChatGPT window...").Item.Text="Prepare repair on ChatGPT website... (&Z)";
            readerShortcutActions.Single(a=>a.Id=="File > Companion chord or lyric sheet...").Item.Text="Manage companion chord or &lyric sheet...";
            readerShortcutActions.Single(a=>a.Id=="Navigate > Beats and chords").Item.Text="&Beats and chords: return to score";
            readerShortcutActions.Single(a=>a.Id=="Navigate > Explanation").Item.Text="&Explanation of current beat";
            readerShortcutActions.Single(a=>a.Id=="Navigate > Tuning").Item.Text="&Tuning";
            readerShortcutActions.Single(a=>a.Id=="Navigate > Reader status").Item.Text="&Reader status: latest message";
            readerShortcutActions.Single(a=>a.Id=="Navigate > Saved text file path").Item.Text="&Saved reading path";
            readerShortcutActions.Single(a=>a.Id=="Navigate > Describe current music > Reader tuning").Item.Text="Report current tunin&g";
            readerShortcutActions.Single(a=>a.Id=="Navigate > Move through sections and strings > Last measure").Item.Text="Start of &last measure";
            navigate.DropDownItems.OfType<ToolStripMenuItem>().Single(a=>a.Text.Replace("&", "")=="Describe current music").Text="Read position and m&usical details";
            var importSummary = readerShortcutActions.Single(a=>a.Id=="Practice > Import summary and uncertainties").Item;
            importSummary.Text="Review import summar&y and uncertainties";
            // Preserve the existing access letters after storage IDs are collected.
            // Appended numeric mnemonics are display labels, not part of saved IDs.
            readerShortcutActions.Single(a=>a.Id=="Voice > Teacher profile and spoken onboarding...").Item.Text="Teacher profile and spoken onboarding... (&0)";
            readerShortcutActions.Single(a=>a.Id=="Playback > Play from selection").Item.Text="&Play or pause";
            readerShortcutActions.Single(a=>a.Id=="Playback > Play checked parts (M)").Item.Text="Pl&ay checked parts";
            ShortcutAccess.Menus(menu.Items,"");
            OrganizeFileMenu(file, navigate, repairAnother);
            AddReaderSettingsMenu(menu, navigate, playback, practice, voiceMenu, chat, help);
            readerShortcutActions.Single(a => Object.ReferenceEquals(a.Item, midiFootPedal)).Id =
                "Settings > Playback and practice > MIDI foot pedal control...";
            var referenceSettings = FindSettingCommand(
                FindSettingCommand(menu.Items.OfType<ToolStripMenuItem>().Single(item => item.Text.Replace("&", "") == "Settings"), "AI teacher"),
                "Add lesson reference file...");
            referenceSettings.Text = "A&dd reference file...";
            referenceSettings.AccessibleName = "Add reference file";
            referenceSettings.AccessibleDescription = "Open the same reference file picker as File > Manage reference file > Add reference file. Ctrl+Alt+F opens it directly.";
            SeparateConversationMenus(menu, playback, chat, voiceMenu, help);
            // Put the specialized voice reference beside the other references.
            // Updates and problem reporting stay together at the end of Help.
            var voicePhrases = FindSettingCommand(help, "Voice control phrases");
            help.DropDownItems.Remove(voicePhrases);
            help.DropDownItems.Insert(
                help.DropDownItems.IndexOf(FindSettingCommand(help, "Check for updates")),
                voicePhrases);
            help.DropDownItems.Insert(
                help.DropDownItems.IndexOf(FindSettingCommand(help, "Check for updates")),
                new ToolStripSeparator());
            // Keep Ctrl+5 while moving file-location controls out of score navigation.
            // File's earlier access keys already use F and P, so place both controls
            // in a dedicated Settings group without changing those File commands.
            var savedPathAction = readerShortcutActions.Single(a => a.Id == "Navigate > Saved text file path");
            navigate.DropDownItems.Remove(savedPathAction.Item);
            savedPathAction.Item.Text = "Saved reading &path";
            savedPathAction.Id = "Settings > Saved readings > Saved reading path";
            var settingsMenu = menu.Items.OfType<ToolStripMenuItem>().Single(
                item => item.Text.Replace("&", "") == "Settings");
            var keyboardSettings = new ToolStripMenuItem("&Keyboard");
            settingsMenu.DropDownItems.Insert(5, keyboardSettings);
            var savedReadingsMenu = new ToolStripMenuItem("&Saved readings");
            savedReadingsMenu.DropDownItems.Add(savedPathAction.Item);
            savedReadingsMenu.DropDownItems.Add(NewMenuItem(
                "Choose saved readings &folder...", Keys.None,
                delegate { ChooseSavedReadingsFolder(); }));
            settingsMenu.DropDownItems.Insert(6, savedReadingsMenu);
            var customizeKeys = FindSettingCommand(help, "Customize keyboard shortcuts...");
            var focusedHelp = FindSettingCommand(help, "Help for focused control");
            var keyboardReference = FindSettingCommand(help, "Complete keyboard reference");
            help.DropDownItems.Remove(customizeKeys);
            keyboardSettings.DropDownItems.Add(customizeKeys);
            help.DropDownItems.Remove(focusedHelp);
            keyboardReference.Text = "&Keyboard commands";
            keyboardReference.Name = "HelpKeyboardCommands";
            focusedHelp.AccessibleDescription = "F1 explains the control that has focus.";
            keyboardReference.AccessibleDescription =
                "Open the complete keyboard command reference by topic.";
            customizeKeys.AccessibleDescription =
                "Change optional key assignments and save them for later sessions. Basic Windows commands keep their assigned keys.";
            FindSettingCommand(help, "Find a command...").AccessibleDescription =
                "Search for a command by name or shortcut and run a menu action.";
            FindSettingCommand(help, "Braille music course...").AccessibleDescription =
                "Open the Braille music course directly. Its 23 checked exercises include a button for the 22 reading lessons. Guided tutorials also offers separate buttons for both.";
            FindSettingCommand(help, "User guide").AccessibleDescription =
                "Read the in-app guide by heading, or use its Open full Word manual button.";
            SimplifyNavigateMenu(navigate);
            scoreTime.Text = "Move by beat across all &staves";
            scoreTime.DropDownItems.OfType<ToolStripMenuItem>().First().Text = "&Previous beat";
            scoreTime.DropDownItems.OfType<ToolStripMenuItem>().Last().Text = "&Next beat";
            findMarking.Text = "Find a markin&g...";
            scoreInformationMenu.Text = "Score information (&K)";
            ShortcutAccess.Menus(menu.Items, "");
            ExplainReaderMenus(menu.Items, "");
            chat.Text = "&ChatGPT, Claude and Gemini";
            chat.AccessibleDescription = "Written questions and score repair with ChatGPT, Claude or Gemini. Alt+C opens this menu. Ctrl+Alt+J opens the question window and chooses the answer service. F5 focuses the question and F6 reads the answer.";
            readerShortcutActions.Single(a => Object.ReferenceEquals(a.Item, focusedHelp)).Id =
                "Help > Help for focused control";
            readerShortcutActions.Single(a => Object.ReferenceEquals(a.Item, keyboardReference)).Id =
                "Help > Keyboard commands";
            readerShortcutActions.Single(a => Object.ReferenceEquals(a.Item, customizeKeys)).Id =
                "Settings > Keyboard > Customize keyboard shortcuts...";
            readerShortcutActions.Single(a => a.Id == "Navigate > Skip Beat attributes").Id =
                "Settings > Reading > Skip Beat attributes now...";
            readerShortcutActions.Single(a => a.Item.Text.Replace("&", "").StartsWith("Return to open Composer", StringComparison.Ordinal)).Id =
                "Navigate > Return to open Composer";
            ApplyReaderShortcuts();
            OrganizeNavigateMenu(navigate);
            return menu;
        }

        private static void OrganizeNavigateMenu(ToolStripMenuItem navigate)
        {
            // Keep each existing item, mnemonic, shortcut and click handler. The
            // shortcuts have already been collected before these items move.
            string[][] groups = {
                new[] { "Choose musical part...", "Music source or score summary",
                    "Beats and chords: return to score", "Explanation of current beat",
                    "Reader status: latest message", "Tuning", "Score information",
                    "Read position and musical details" },
                new[] { "Jump to bar or measure", "Previous measure", "Next measure",
                    "Previous position (Left Arrow in score)",
                    "Next position (Right Arrow in score)", "Move by beat across all staves",
                    "First note group (Ctrl+Home in score)",
                    "Last note group (Ctrl+End in score)",
                    "Previous chord change", "Next chord change",
                    "Measure chords and lyrics...", "Piano staff", "Move through sections" },
                new[] { "Find a marking...", "Find musical markings",
                    "Written picking and strumming", "Braille music panel",
                    "Return to open Composer" }
            };
            var ordered = groups.SelectMany(group => group)
                .Select(name => FindSettingCommand(navigate, name)).ToArray();
            if (ordered.Length != navigate.DropDownItems.OfType<ToolStripMenuItem>().Count() ||
                ordered.Distinct().Count() != ordered.Length)
                throw new InvalidOperationException("Navigate menu order does not cover every command.");
            foreach (ToolStripItem item in navigate.DropDownItems.Cast<ToolStripItem>().ToArray())
            {
                navigate.DropDownItems.Remove(item);
                if (item is ToolStripSeparator) item.Dispose();
            }
            int at = 0;
            for (int group = 0; group < groups.Length; group++)
            {
                if (group > 0) navigate.DropDownItems.Add(new ToolStripSeparator());
                foreach (string name in groups[group]) navigate.DropDownItems.Add(ordered[at++]);
            }
        }

        private static readonly Dictionary<string, string> ReaderMenuPurposes =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
                { "File", "Open or find music, save the current reading to a file, export music, or repair a score." },
                { "File > My readings...", "Enter resumes a saved Text reading with its chosen part and practice state. Alt+1 opens the linked playable score when available; the window also shows or copies both file paths." },
                { "File > Edit as composition...", "Make an editable composition from the current reading when its notation can be converted." },
                { "Navigate > Return to open Composer", "Alt+W brings the same open composition to the front without starting a new score. The Open Composer tab appears while a composition is open." },
                { "File > Find music...", "Search tabs, chord charts and notation scores together by artist or title." },
                { "File > Find tabs or notation; import web music", "Search song tabs or notation separately, or import a tab from its web address. Open practice demo is a separate File action." },
                { "File > PDF and score repair", "Repair the current score, continue a saved PDF repair, or review repair notes." },
                { "File > Use tabs and chord charts from the clipboard", "Start a text reading, paste webpage music, or match copied chord changes to a timed Guitar Pro score." },
                { "File > Use tabs and chord charts from the clipboard > Match copied chords to score", "Ctrl+Shift+A matches copied opening chord changes to a timed six-string Guitar Pro score. Confirmed matches appear as suggestions in the reading." },
                { "File > Save file...", "Ctrl+S saves the current reading as reopenable Text or a separate Word, Braille, Markdown or HTML copy. It does not change the original score." },
                { "File > Manage reference file...", "Alt+F, then L opens Manage reference file. Choose Add reference file for a separate tab, score, chord sheet or lyric sheet that written ChatGPT and the live teacher can compare with the open music." },
                { "File > Export music files...", "Export MusicXML from a supported Guitar Pro score, playback MIDI or Braille music from MusicXML." },
                { "File > PDF and score repair > Review repair notes...", "Read repair notes for the current file. Escape closes the notes; this action does not dismiss them." },
                { "Navigate", "Move through the written score and inspect its source and current position." },
                { "Navigate > Music source or score summary", "Focus the original text or a read-only summary of the opened score." },
                { "Navigate > Beats and chords: return to score", "Return focus to the score at the selected musical position." },
                { "Navigate > Explanation of current beat", "Refresh and focus the current explanation text without moving the selected beat." },
                { "Navigate > Tuning", "Ctrl+4 reads source tuning or states that it is unknown. When unknown on a fretted reading, Tab reaches a user-provided tuning field; text-tab entries can change practice playback. Ctrl+S then Text saves the entry for reopening." },
                { "Navigate > Reader status: latest message", "Shift+F11 opens the latest reader status message as selectable text." },
                { "Navigate > Find musical markings", "Jump to supplied bends, slides, trills, vibrato and dynamic changes." },
                { "Navigate > Find a marking...", "Open a list of next or previous bends, slides, trills, vibrato and dynamics. Choose one and press Enter. SpeakTab searches the selected structured part, wrapping at its end. If none is found, your place stays the same." },
                { "Navigate > Move by beat across all staves", "Move one beat across every supplied staff, even while Left and Right follow one selected staff." },
                { "Navigate > Move by beat across all staves > Previous beat", "Ctrl+Shift+Up moves to the previous beat across all supplied staves. This keeps the selected staff for Left and Right." },
                { "Navigate > Move by beat across all staves > Next beat", "Ctrl+Shift+Down moves to the next beat across all supplied staves. This keeps the selected staff for Left and Right." },
                { "Navigate > Braille music panel", "Alt+Shift+B opens or refocuses the optional music Braille panel for a MusicXML score. Ctrl+Left and Ctrl+Right show its previous and next measures, including when a connected Braille display emulates those keys. In the Reader, the usual Ctrl+PageUp and Ctrl+PageDown measure commands still work through display keyboard emulation. Braille music reading lessons and checked exercises are available in Guided tutorials under Help." },
                { "Navigate > Piano staff", "Focus a supplied piano staff, move through its notes and rests, or read it through the current measure." },
                { "Navigate > Piano staff > Focus staff 1", "Ctrl+F1 focuses the upper piano staff when the score supplies it. The selected musical position stays in place when that staff has a note or written rest there; otherwise SpeakTab finds its nearest supplied event." },
                { "Navigate > Piano staff > Focus staff 2", "Ctrl+F2 focuses the lower piano staff when the score supplies it. The selected musical position stays in place when that staff has a note or written rest there; otherwise SpeakTab finds its nearest supplied event." },
                { "Navigate > Piano staff > Previous written note or rest on selected staff", "Ctrl+Alt+PageUp moves to the previous supplied note or written rest on the selected piano staff, leaving other staves out. At the beginning of that staff, your place does not change." },
                { "Navigate > Piano staff > Next written note or rest on selected staff", "Ctrl+Alt+PageDown moves to the next supplied note or written rest on the selected piano staff, leaving other staves out. At the end of that staff, your place does not change." },
                { "Navigate > Read position and musical details", "Read the current location or selected music details in Reader status. The next and previous measure or chord reports move before describing the new position." },
                { "Navigate > Move through sections", "Jump among section labels actually supplied by the score." },
                { "Navigate > Written picking and strumming", "Read patterns and strokes supplied by the score, including uncertain timing notices." },
                { "Navigate > Read position and musical details > Where am I", "Press F11 for the selected measure, beat and musical part without moving through the score. Alt+Shift+P remains available." },
                { "Navigate > Read position and musical details > Explain next measure", "Move to the next measure, then report it in the current reading style in Reader status. Ordinary Next measure keeps focus in the score." },
                { "Navigate > Read position and musical details > Explain previous measure", "Move to the previous measure, then report it in the current reading style in Reader status. Ordinary Previous measure keeps focus in the score." },
                { "Navigate > Read position and musical details > Explain next chord", "Move to the next chord change, then report it in the current reading style in Reader status. Ordinary Next chord change keeps focus in the score." },
                { "Navigate > Read position and musical details > Explain previous chord", "Move to the previous chord change, then report it in the current reading style in Reader status. Ordinary Previous chord change keeps focus in the score." },
                { "Navigate > Read position and musical details > Practice tempo", "Press Ctrl+F11 for the written or practice tempo at the selected position and the effective BPM after playback speed." },
                { "Playback", "Start, pause and stop music, or choose how it sounds." },
                { "Playback > Play or pause", "Play the reading part, or all channels in MIDI. While a checked-parts mix is playing, pause or resume it. Default shortcut: Ctrl+P." },
                { "Playback > Current playback speed", "Report the current music playback speed as a percentage. Default shortcut: Ctrl+Shift+F8; if customized, use the shortcut shown with this action." },
                { "Playback > Play checked parts", "Play the checked mix immediately. Choose parts first with Settings > Playback and practice > Playback parts (Alt+S, then P, then L), then confirm OK; if no mix has been chosen, the chooser opens first and Play checked parts confirms it. Default shortcut: Ctrl+Shift+M; if customized, use the shortcut shown with this action. Ctrl+P pauses or resumes an active mix." },
                { "Practice", "Loop passages, keep bookmarks and reminders, and review practice aids." },
                { "Practice > Loop current measure", "Choose the current measure and a steady speed or automatic speed increases before enabling repeat. Ctrl+Shift+L opens these settings directly." },
                { "Practice > Review import summary and uncertainties", "Report source coverage, missing music and uncertain details without changing the score. Alt+Shift+I opens it directly." },
                { "Practice > Save current practice position", "Remember the current musical place in the saved reading." },
                { "Practice > Automatic speed-increase status", "Report the current automatic loop speed and progression without changing it." },
                { "Practice > Stop automatic playback speed increases", "Stop future automatic speed increases while the current loop and playback keep running at the present speed. Default shortcut: Ctrl+Shift+8; if customized, use the shortcut shown with this action." },
                { "ChatGPT", "Open written questions with ChatGPT, Claude or Gemini, read answers and control their audio. Account and model settings are under Settings > ChatGPT, Claude and Gemini." },
                { "ChatGPT > Open or hide written ChatGPT questions", "Open the typed question and written answer tab. If that tab is already open, return to the score. Ctrl+Shift+C does the same." },
                { "ChatGPT > Focus written question", "Focus the typed question. Press Enter from that field to send it. F5 does the same." },
                { "ChatGPT > Read full written answer", "Focus the full written answer after it arrives. F6 does the same." },
                { "ChatGPT > Answer service status", "Read the current selected answer service status. Ctrl+Alt+C does the same." },
                { "ChatGPT > Temporarily silence ChatGPT speech", "Stop written ChatGPT answer audio temporarily without changing the saved read-aloud choice." },
                { "ChatGPT > Resume ChatGPT speech", "Allow written ChatGPT answer audio again when read-aloud is enabled." },
                { "ChatGPT > Replay written answer", "Replay the last written ChatGPT answer when one is available. F7 replays the answer in the selected conversation." },
                { "AI teacher", "Start or stop the separate live teacher and check its status. Setup is under Settings > AI teacher." },
                { "AI teacher > Start continuous AI teacher", "Start the live AI teacher and its microphone. F8 does the same; the teacher needs its own API key." },
                { "AI teacher > Stop AI teacher and microphone", "End the live AI teacher and stop its microphone. F9 does the same." },
                { "AI teacher > Read AI teacher status", "Focus the AI teacher status. Ctrl+Alt+I reads the status in the selected conversation." },
                { "AI teacher > Test AI teacher voice", "Play a short teacher-voice sample without starting its microphone. Ctrl+Alt+T tests the selected conversation voice." },
                { "Voice control", "Start or stop local spoken app commands, or open their microphone window. Local setup is under Settings > Voice control." },
                { "Voice control > Voice control on/off", "Start or stop the local spoken-command microphone. Ctrl+Alt+L does the same; no AI account is needed." },
                { "Voice control > Voice control window", "Open local spoken-command controls and microphone status without starting listening." },
                { "Playback > Silence or resume playback announcements", "Quiet or restore automatic music playback announcements without changing music, ChatGPT or the AI teacher. F12 does the same." },
                { "Settings", "Choose reading, playback, ChatGPT, AI teacher, local Voice control and keyboard settings in separate groups." },
                { "Settings > ChatGPT, Claude and Gemini", "Connect ChatGPT or choose Claude or Gemini in the question window, choose a written-answer model, and set written-answer speech or dictation preferences." },
                { "Settings > AI teacher", "Set the live teacher key, Remember choice, voice and microphone in one Save or Cancel dialog; manage its profile and lesson reference." },
                { "Settings > AI teacher > Add reference file...", "Ctrl+Alt+F opens the same Add reference file picker as File > Manage reference file. It accepts a separate tab, score, chord or lyric file for comparison." },
                { "Settings > Voice control", "Configure the local spoken-command microphone and wake phrase." },
                { "Settings > Keyboard", "Customize optional keyboard shortcut assignments. Basic Windows commands keep their assigned keys." },
                { "Settings > Keyboard > Customize keyboard shortcuts...", "Change optional key assignments and save them for later sessions. Basic Windows commands keep their assigned keys." },
                { "Settings > Saved readings", "Inspect the current saved file path or choose where new readings are stored." },
                { "Settings > Saved readings > Saved reading path", "Focus the path of the current saved reading when one is available. Ctrl+5 opens it directly." },
                { "Settings > Saved readings > Choose saved readings folder...", "Choose the default starting folder for new Text saves. When a reading is open, File > Save file (Ctrl+S) can use another folder; reopen a saved Text reading from wherever you saved it with Ctrl+O." },
                { "Help", "Open tutorials, keyboard references, the command finder, the Braille course, updates and bug reporting." },
                { "Help > Keyboard commands", "Open the complete keyboard command reference by topic." },
                { "Help > Voice control phrases", "List the supported local spoken app commands without starting listening. Ctrl+Shift+X does the same." },
                { "Help > Guided tutorials...", "Open written reading and composing lessons in one list. The same window has separate buttons for Braille music reading lessons, Braille music checked exercises, and general Checked practice exercises." },
                { "Help > Check for updates", "Check the current SpeakTab release and review an available update before installing." },
                { "Help > Report a bug / email the developer", "Prepare a problem report for review before sending it." }
            };

        private static void ExplainReaderMenus(ToolStripItemCollection items, string parent)
        {
            foreach (var item in items.OfType<ToolStripMenuItem>())
            {
                string caption = System.Text.RegularExpressions.Regex.Replace(item.Text.Replace("&", ""),
                    @" \([A-Z0-9]\)(?=\.{3}|$)", "");
                string path = parent.Length == 0 ? caption : parent + " > " + caption;
                string purpose;
                if (ReaderMenuPurposes.TryGetValue(path, out purpose) &&
                    !(item.AccessibleDescription ?? "").Contains(purpose))
                {
                    string existing = (item.AccessibleDescription ?? "").TrimEnd();
                    item.AccessibleDescription = existing.Length == 0 ? purpose :
                        existing + (existing.EndsWith(".", StringComparison.Ordinal) ? " " : ". ") + purpose;
                }
                ExplainReaderMenus(item.DropDownItems, path);
            }
        }

        internal void ShowTutorials(int initialTopic = 0, Form returnTarget = null)
        {
            if (tutorialsForm != null && !tutorialsForm.IsDisposed) { tutorialsForm.SetReturnTarget(returnTarget ?? this); tutorialsForm.Activate(); return; }
            var opened = new TutorialsForm(initialTopic: initialTopic, practice: ShowPracticeLessons);
            tutorialsForm = opened;
            opened.SetReturnTarget(returnTarget ?? this);
            opened.FormClosed += delegate { if (Object.ReferenceEquals(tutorialsForm, opened)) tutorialsForm = null; };
            opened.Show(this);
        }

        private void ShowReaderBrailleLessons()
        {
            BrailleMusicForm.ShowExercises(this);
        }

        private void ShowCommandPalette()
        {
            if (commandPalette != null && !commandPalette.IsDisposed) { commandPalette.Activate(); return; }
            var opened = new CommandPaletteForm(this, MainMenuStrip);
            commandPalette = opened;
            opened.FormClosed += delegate { if (Object.ReferenceEquals(commandPalette, opened)) commandPalette = null; };
            opened.Show(this);
        }

        private static ToolStripMenuItem NewMenuItem(string text, Keys shortcut, EventHandler click)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(text);
            item.ShortcutKeys = shortcut;
            item.ShowShortcutKeys = true;
            item.Click += click;
            return item;
        }

        private void QueueChatShortcut(Keys keys)
        {
            BeginInvoke((MethodInvoker)async delegate { await HandleChatShortcut(keys); });
        }
        private void SetSourceVisible(bool visible){
            sourceBox.Visible=visible;sourceBox.TabStop=visible;
            readerLayout.RowStyles[3].SizeType=visible?SizeType.Percent:SizeType.Absolute;readerLayout.RowStyles[3].Height=visible?35:0;
            readerLayout.GetControlFromPosition(0, 2).Visible = visible;
            readerLayout.RowStyles[2].Height = visible ? 24 : 0;
        }
        private void FocusScore(){SetSourceVisible(false);eventList.Focus();}
        private void ShowReaderStatus(){ShowWorkWindow(new HelpForm(statusBox.Text,"SpeakTab - Reader status","Reader status"));}
        private void RevealReaderRow(Control control,int row,float height){control.Parent.Visible=true;readerLayout.RowStyles[row].Height=height;}
        private void FocusSavedFilePath(){RevealReaderRow(savedFileBox,12,40);savedFileBox.Focus();}
        private void ReturnToReading()
        {
            tuningBox.Parent.Visible=false;readerLayout.RowStyles[9].Height=0;
            savedFileBox.Parent.Visible=false;readerLayout.RowStyles[12].Height=0;
            if (chatWindow.Visible)
            {
                chatWindow.Hide();
                Activate();
            }
            if(eventList.Items.Count>0)FocusScore();
            else FocusMusicSource();
        }
        private void ShowChatWindow()
        {
            if (!chatWindow.Visible) chatWindow.Show(this);
            chatWindow.Activate();
        }

        private void AnnounceActiveTeacherAfterChatNavigation()
        {
            if (mainChat.LiveTeacherActive)
                AnnounceReaderStatus("AI teacher is still active. Press F9 to stop the teacher and microphone.");
        }

        private async Task<bool> HandleChatShortcut(Keys keys)
        {
            if (keys == (Keys.Control | Keys.Alt | Keys.R) ||
                keys == (Keys.Control | Keys.Alt | Keys.W)) return false;
            if (keys == (Keys.Control | Keys.Alt | Keys.O) ||
                keys == (Keys.Control | Keys.Alt | Keys.V) ||
                keys == (Keys.Control | Keys.Alt | Keys.K) ||
                keys == (Keys.Control | Keys.Shift | Keys.K))
            {
                string focus = keys == (Keys.Control | Keys.Alt | Keys.V) ? "voice" :
                    keys == (Keys.Control | Keys.Alt | Keys.K) ? "save" : "key";
                if (mainChat.ShowTeacherSetupDialog(this, focus))
                    AnnounceReaderStatus("AI teacher setup saved. F8 starts the teacher; F9 stops it.");
                return true;
            }
            if (keys == (Keys.Control | Keys.Shift | Keys.C))
            {
                CaptureWrittenQuestionFocusHelp();
                bool writtenBefore = mainChat.WrittenChatSelected;
                if (chatWindow.Visible && writtenBefore) ReturnToReading();
                else
                {
                    ShowChatWindow();
                    mainChat.FocusQuestion();
                }
                AnnounceActiveTeacherAfterChatNavigation();
                return true;
            }

            if (keys == Keys.F5) CaptureWrittenQuestionFocusHelp();

            switch (keys)
            {
                case Keys.F4:
                case Keys.F5:
                case Keys.F6:
                case Keys.F7:
                case Keys.F8:
                case Keys.Control | Keys.Alt | Keys.M:
                case Keys.Control | Keys.Alt | Keys.J:
                case Keys.Control | Keys.Alt | Keys.C:
                case Keys.Control | Keys.Alt | Keys.I:
                case Keys.Control | Keys.Alt | Keys.T:
                case Keys.Control | Keys.Alt | Keys.H:
                case Keys.Control | Keys.Alt | Keys.F:
                    ShowChatWindow();
                    break;
                case Keys.F9:
                case Keys.F12:
                case Keys.Control | Keys.Alt | Keys.S:
                case Keys.Control | Keys.Alt | Keys.Up:
                case Keys.Control | Keys.Alt | Keys.Down:
                    break;
                default:
                    return false;
            }
            return await mainChat.HandleShortcutAsync(keys);
        }

        private async void OnReaderKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == (Keys.Control | Keys.Alt | Keys.L)) { ToggleFreeReaderMicrophone(); e.SuppressKeyPress = true; return; }
            if (e.KeyData == (Keys.Control | Keys.Alt | Keys.P)) { ShowCommandPalette(); e.SuppressKeyPress = true; return; }
            if(mainChat!=null && (e.KeyCode==Keys.F12 || e.KeyCode>=Keys.F4 && e.KeyCode<=Keys.F9 || e.Control && e.Alt || e.Control && e.Shift && (e.KeyCode==Keys.K || e.KeyCode==Keys.Q || e.KeyCode==Keys.C)))
            { if(await HandleChatShortcut(e.KeyData)){e.SuppressKeyPress=true;return;} }
            if (e.KeyCode == Keys.Escape)
            {
                if(chatWindow.Visible){mainChat.CloseChat();ReturnToReading();e.SuppressKeyPress=true;return;}
                OnStopClick(sender,e);
                e.SuppressKeyPress = true;
                return;
            }
            if (e.KeyData == (Keys.Control | Keys.Enter))
            {
                ReadTextAndSave();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyData == (Keys.Control | Keys.D)) { LoadDreams(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.N)) { StartNewTab(); e.SuppressKeyPress = true; }
            else if (TryPasteReading(e.KeyData)) { e.SuppressKeyPress = true; }
            else if (e.Control && e.Shift && e.KeyCode == Keys.A) { AttachCopiedChordChart(); e.SuppressKeyPress = true; }
            else if (e.Control && e.Shift && e.KeyCode == Keys.R) { PrepareWebsiteRepair(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.Shift | Keys.I)) { ShowScoreInformation(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.D1)) { FocusMusicSource(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.D2)) { ReturnToReading(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.D3)) { FocusCurrentExplanation(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.D4)) { FocusCurrentTuning(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.D5)) { FocusSavedFilePath(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.G) || e.KeyData == (Keys.Control | Keys.M)) { ShowMeasureJump(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.Left) && eventList.Focused) { GoToAdjacentMeasure(-1); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.Right) && eventList.Focused) { GoToAdjacentMeasure(1); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Alt | Keys.Left) && eventList.Focused) { GoToChordChange(-1); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Alt | Keys.Right) && eventList.Focused) { GoToChordChange(1); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.Home) && eventList.Focused) { GoToGlobalPosition(NavigationStart(0), eventList.Focused); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.End) && eventList.Focused) { GoToGlobalPosition(NavigationStart(PositionCount() - 1), eventList.Focused); e.SuppressKeyPress = true; }
            else if (e.Control && e.Shift && e.KeyCode == Keys.P) { OnStopClick(sender,e); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.P)) { ReaderPlayPause(null); e.SuppressKeyPress = true; }
            else if (e.Control && e.Shift && e.KeyCode == Keys.O) { QueueOpenDialog(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.O)) { e.SuppressKeyPress = true; QueueOpenDialog(); }
            else if (e.KeyData == (Keys.Control | Keys.T)) { ChooseGuitarPart(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.R)) { ShowReadingReview(); e.SuppressKeyPress = true; }
            else if (e.KeyData == (Keys.Control | Keys.S)) { SaveReadingWithFormat(); e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.F1) { ShowHelp(); e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.F2) { ShowFindTabs(); e.SuppressKeyPress = true; }
            else if (e.Control && e.KeyCode == Keys.C && eventList.Focused)
            {
                if (eventList.SelectedIndex >= 0) Clipboard.SetText(detailBox.Text);
                e.SuppressKeyPress = true;
            }
        }

        private static Control FindFocusedControl(Control parent)
        {
            if (parent.Focused) return parent;
            foreach (Control child in parent.Controls)
                if (child.ContainsFocus) return FindFocusedControl(child) ?? child;
            return null;
        }

        // Leave ordinary Paste available in every editable input, including the
        // API key and question boxes in the embedded conversation panel.
        private static bool ShouldImportTabOnPlainPaste(Control focused, bool conversationFocused)
        {
            if (conversationFocused) return false;
            TextBoxBase textInput = focused as TextBoxBase;
            if (textInput != null && !textInput.ReadOnly) return false;
            ComboBox combo = focused as ComboBox;
            if (combo != null && combo.DropDownStyle != ComboBoxStyle.DropDownList) return false;
            if (focused is UpDownBase) return false;
            return true;
        }

        private void OnOpenClick(object sender, EventArgs e) { QueueOpenDialog(); }
        private void OnChoosePartClick(object sender, EventArgs e) { ChooseGuitarPart(); }
        private void OnReviewClick(object sender, EventArgs e) { ShowReadingReview(); }
        private void OnDreamsClick(object sender, EventArgs e) { LoadDreams(); }
        private void OnNewTabClick(object sender, EventArgs e) { StartNewTab(); }
        private void OnPasteCopiedClick(object sender, EventArgs e) { PasteCopiedTab(); }
        private void OnAttachChordClick(object sender, EventArgs e) { AttachCopiedChordChart(); }
        private void OnParseClick(object sender, EventArgs e) { ReadTextAndSave(); }
        private void OnPlayClick(object sender, EventArgs e) { ReaderPlayPause(null); }
        private void OnStopClick(object sender, EventArgs e)
        {
            StopPlayback();
            StopPracticeDrums();
            if (IsLessonFile) lessonStopped = true;
            // Keep the ordinary Stop result in status for later review, but return
            // keyboard and screen-reader focus to the selected musical row.
            ReturnToReading();
        }

        private void ShowPlaybackError(string message)
        {
            statusBox.Text = message;
            try
            {
                MessageBox.Show(this, message, "SpeakTab playback error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && IsHandleCreated) ReturnToReading();
            }
        }
        private void OnExportClick(object sender, EventArgs e) { SaveReadingWithFormat(); }
        private void OnOpenSavedClick(object sender, EventArgs e) { OpenSavedReading(); }
        private void OnShowSavedFolderClick(object sender, EventArgs e) { ShowSavedReadingFolder(); }
        private void OnCopySavedPathClick(object sender, EventArgs e) { CopySavedReadingPath(); }
        private void OnHelpClick(object sender, EventArgs e) { ShowHelp(); }
        public void ActivateScoreReading(){Activate();ReturnToReading();}
        public void ShowWorkWindow(Form window){window.FormClosed+=delegate{window.Dispose();};window.Show(this);}
        private void ShowRepairWindow(RemediationForm repair){
            repair.OpenScoreRequested+=path=>{OpenPath(path);ActivateScoreReading();};
            repair.FormClosed+=delegate{repair.Dispose();};
            repair.Show(this);
        }
        private void ShowFileRemediation(bool chooseAnother = false, bool startAutomatically = false) {
            string path=currentPath;
            if(chooseAnother || String.IsNullOrWhiteSpace(path) || !File.Exists(path))using(var picker=new OpenFileDialog{Title="Choose the file to repair with AI",Filter="All files (*.*)|*.*"}){if(picker.ShowDialog(this)!=DialogResult.OK)return;path=picker.FileName;}
            string draft=null,notes=path==currentPath?lastImportProblem:null;
            if(path==currentPath){var context=WebsiteRepairContext.FromReading(currentPath,beatChart,activeWorkspace,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Saved Readings","AI Repairs"));if(!String.IsNullOrWhiteSpace(context.OriginalPath)&&File.Exists(context.OriginalPath)&&Path.GetExtension(context.OriginalPath).Equals(".pdf",StringComparison.OrdinalIgnoreCase)){path=context.OriginalPath;notes=context.Details;if(!String.IsNullOrEmpty(context.CurrentScorePath)&&new[]{".musicxml",".xml",".mxl"}.Contains(Path.GetExtension(context.CurrentScorePath).ToLowerInvariant()))draft=context.CurrentScorePath;}}
            ShowRepairWindow(new RemediationForm(path,notes,mainChat.Connection,startAutomatically,mainChat.SelectedModel,draft,notes));
        }
        private void ShowSavedPdfRepair(){
            try{string path=SavedPdfRepairs.Choose(this,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Saved Readings","AI Repairs"),currentPath);if(path==null)return;ShowRepairWindow(SavedPdfRepairs.OpenSaved(path,mainChat.Connection));}
            catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;statusBox.Text="Saved PDF repair could not be opened. "+ex.Message+" Nothing was sent; saved files are preserved.";statusBox.Focus();}
        }
        private void OnFindTabsClick(object sender, EventArgs e) { ShowFindTabs(); }
        private void OnPreviousChordClick(object sender, EventArgs e) { GoToChordChange(-1); }
        private void OnNextChordClick(object sender, EventArgs e) { GoToChordChange(1); }

        private int PositionCount()
        {
            return beatChart != null ? beatChart.Beats.Count :
                document != null ? document.Events.Count : 0;
        }

        private int MeasureAt(int globalIndex)
        {
            return beatChart != null ? beatChart.Beats[globalIndex].Bar :
                document.Events[globalIndex].Measure;
        }

        private int SelectedGlobalIndex()
        {
            int visible = eventList.SelectedIndex;
            return visible >= 0 && visible < visiblePositionIndexes.Count
                ? visiblePositionIndexes[visible] : -1;
        }

        private bool IsPickingPdfChart()
        {
            return beatChart != null &&
                !String.IsNullOrEmpty(beatChart.ImportNotice) &&
                beatChart.ImportNotice.IndexOf("Picking position means", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string Brief(string value, int limit)
        {
            string text = (value ?? String.Empty).Replace('\r', ' ').Replace('\n', ' ').Trim();
            while (text.IndexOf("  ", StringComparison.Ordinal) >= 0)
                text = text.Replace("  ", " ");
            if (text.Length <= limit) return text;
            int space = text.LastIndexOf(' ', limit);
            if (space < limit / 2) space = limit;
            return text.Substring(0, space).TrimEnd(' ', '.', ',') + "…";
        }

        private BeatChart lyricLabelChart;
        private int lyricLabelBeatCount = -1;
        private bool lyricLabelsNeeded;

        private string QuietSingleVerseLyrics(BeatStep step, string text)
        {
            if (step == null || !step.LyricIsVocal || beatChart == null || String.IsNullOrEmpty(text)) return text;
            if (!Object.ReferenceEquals(lyricLabelChart, beatChart) || lyricLabelBeatCount != beatChart.Beats.Count)
            {
                var verses = new HashSet<string>(StringComparer.Ordinal);
                foreach (BeatStep beat in beatChart.Beats)
                {
                    if (!beat.LyricIsVocal) continue;
                    foreach (LyricSyllable syllable in beat.LyricSyllables)
                        if (syllable != null && !String.IsNullOrWhiteSpace(syllable.Text))
                            verses.Add(String.IsNullOrWhiteSpace(syllable.Verse) ? "1" : syllable.Verse.Trim());
                    foreach (System.Text.RegularExpressions.Match label in System.Text.RegularExpressions.Regex.Matches(
                        beat.LyricText ?? String.Empty, @"(?m)^Verse ([^:\r\n]+): "))
                        verses.Add(label.Groups[1].Value.Trim());
                }
                lyricLabelsNeeded = verses.Count > 1;
                lyricLabelChart = beatChart;
                lyricLabelBeatCount = beatChart.Beats.Count;
            }
            return lyricLabelsNeeded ? text : System.Text.RegularExpressions.Regex.Replace(text,
                @"(?m)^Verse [^:\r\n]+: ", String.Empty);
        }

        private string NavigationLyric(BeatStep step, int index)
        {
            if(IsAudioChordGuide())return AudioChordAnalyzer.RoutineLyricsAt(beatChart,index);
            if(beatChart!=null&&beatChart.TimingIsInferred)return step.LyricCue??String.Empty;
            return QuietSingleVerseLyrics(step, String.IsNullOrWhiteSpace(step.LyricText)?step.LyricCue:step.LyricText);
        }
        private string ShortPositionForDisplay(int globalIndex)
        {
            string description=CurrentReaderPosition(globalIndex);
            if(AppLocale.Language=="it-IT")return CompactPairsActive?description.Replace("\r\n","; "):description;
            if(beatChart!=null&&!IsAudioChordGuide()&&!IsPrintedChordSheet()&&!String.IsNullOrWhiteSpace(beatChart.Beats[globalIndex].LyricText)){
                var step=beatChart.Beats[globalIndex];string lyric=step.LyricText;
                string navigation=NavigationLyric(step,globalIndex);
                description=description.Replace(lyric,navigation.Replace("\r\n"," / "));
                if(String.IsNullOrWhiteSpace(navigation))description=description.Replace("Lyrics: ","").Replace("Text beneath notes: ","");
            }
            return CompactPairsActive?description.Replace("\r\n","; "):description;
        }

        private void RebuildMeasureChoices(int preferredGlobalIndex)
        {
            RefreshMusicalPartSelector();
            lyricLabelChart = null;
            compactAvailabilityChart = null;
            RefreshCompactReadingMenu();
            InvalidateStaticScoreRows();
            changingMeasure = true;
            measureChoices.Clear();
            choiceIndexForPosition.Clear();
            selectedMeasureIndex = -1;
            MeasureChoice currentChoice = null;
            for (int i = 0; i < PositionCount(); i++)
            {
                int number = MeasureAt(i);
                if (currentChoice == null || currentChoice.Number != number)
                {
                    currentChoice = new MeasureChoice();
                    currentChoice.Number = number;
                    currentChoice.Ordinal = measureChoices.Count + 1;
                    currentChoice.TextTab = beatChart == null;
                    currentChoice.Summary = String.Empty;
                    measureChoices.Add(currentChoice);
                }
                currentChoice.Count++;
                currentChoice.PositionIndexes.Add(i);
                choiceIndexForPosition.Add(measureChoices.Count - 1);
                if (beatChart != null)
                {
                    BeatStep step = beatChart.Beats[i];
                    if (currentChoice.MeterNumerator == 0 && step.WrittenMeterNumerator > 0 && step.WrittenMeterDenominator > 0)
                    {
                        currentChoice.MeterNumerator = step.WrittenMeterNumerator;
                        currentChoice.MeterDenominator = step.WrittenMeterDenominator;
                    }
                    if (IsAudioChordGuide())
                    {
                        string change = AudioChangedHarmony(i);
                        if (change.Length > 0)
                            currentChoice.Summary += (currentChoice.Summary.Length == 0 ? "" : " / ") + change;
                    }
                    else if (!String.IsNullOrWhiteSpace(step.ChordName) &&
                        (!IsPrintedChordSheet() || i == 0 || step.IsChange) &&
                        (currentChoice.Summary.Length == 0 || step.IsChange))
                    {
                        string chord = "Chord " + Brief(step.ChordName, 30) + NashvilleForChord(i, step.ChordName);
                        if (currentChoice.Summary.Length == 0) currentChoice.Summary = chord;
                        else if (currentChoice.Summary.IndexOf(chord, StringComparison.OrdinalIgnoreCase) < 0)
                            currentChoice.Summary += " to " + Brief(step.ChordName, 30);
                    }
                    else if (!String.IsNullOrWhiteSpace(step.InferredChordName) &&
                        (currentChoice.Summary.Length == 0 || step.IsInferredChange))
                    {
                        string chord = "Possible " + Brief(step.InferredChordName, 30) +
                            " (from notes)";
                        if (currentChoice.Summary.Length == 0) currentChoice.Summary = chord;
                        else if (currentChoice.Summary.IndexOf(chord, StringComparison.OrdinalIgnoreCase) < 0)
                            currentChoice.Summary += " to " + chord;
                        currentChoice.InferredChord = step.InferredChordName;
                    }
                }
            }
            foreach (MeasureChoice choice in measureChoices)
            {
                if (choice.Summary.Length == 0 && !IsAudioChordGuide() &&
                    (beatChart == null || !beatChart.UsesScoreChordInference))
                {
                    var positions = new List<int[]>();
                    bool uncertainPitch = false;
                    foreach (int index in choice.PositionIndexes)
                    {
                        positions.Add(beatChart != null ? beatChart.Beats[index].Frets : document.Events[index].Frets);
                        string description = beatChart != null ? beatChart.Beats[index].SpokenText : document.Events[index].SpokenText;
                        if ((description ?? "").IndexOf("harmonic", StringComparison.OrdinalIgnoreCase) >= 0) uncertainPitch = true;
                    }
                    choice.InferredChord = uncertainPitch ? "" :
                        (beatChart == null ? MusicReadingHelp.InferTabChord(positions, openMidiNotes)
                                           : MusicReadingHelp.Infer(positions, openMidiNotes));
                    if (choice.InferredChord.Length > 0) choice.Summary = "Inferred chord: " + choice.InferredChord + " (note match, not a printed chord)";
                }
                choice.Total = measureChoices.Count;
            }
            changingMeasure = false;
            if (measureChoices.Count == 0)
            {
                visiblePositionIndexes.Clear();
                eventList.Items.Clear();
                detailBox.Text = "No readable positions. Open a compatible file or copy its chord chart. Press F2 for examples.";
                return;
            }
            BuildStaticScoreRows();
            ClassifyEmptyMeasures();
            if (IsChordGuideReading() && eventList.Items.Count == 0)
            {
                detailBox.Text = AppLocale.Language == "it-IT"
                    ? "Nessun cambio di accordo o testo da leggere in questa guida."
                    : "This guide has no chord changes or lyrics to read.";
                return;
            }
            int requestedPosition = preferredGlobalIndex < 0 ? 0 : preferredGlobalIndex;
            int openingPosition = NavigationStart(requestedPosition);
            GoToGlobalPosition(openingPosition, false);
            if (requestedPosition == 0 && openingPosition > 0) AnnounceSkippedMeasures(choiceIndexForPosition[openingPosition]);
        }

        private void PopulateMeasure(int choiceIndex, int preferredGlobalIndex, bool focusPositions)
        {
            PopulateTimeAndStrings(choiceIndex, preferredGlobalIndex, focusPositions);
        }

        private void GoToGlobalPosition(int globalIndex, bool focusPositions)
        {
            if (PositionCount() == 0) return;
            if (globalIndex < 0) globalIndex = 0;
            if (globalIndex >= PositionCount()) globalIndex = PositionCount() - 1;
            int previous = SelectedGlobalIndex();
            PopulateMeasure(choiceIndexForPosition[globalIndex], globalIndex, focusPositions);
            if (focusPositions)
            {
                RefreshReaderBraillePanel();
                PreviewMovedPosition(previous);
            }
        }

        private void GoToAdjacentMeasure(int direction)
        {
            MoveToAdjacentMeasure(direction,true);
        }

        private void MoveToAdjacentMeasure(int direction,bool focusPositions)
        {
            if (measureChoices.Count == 0) return;
            int selected = selectedMeasureIndex;
            int next = selected + direction;
            int skipped = 0;
            while((skipEmptyMeasures || IsChordGuideReading()) && next >= 0 && next < measureChoices.Count && emptyMeasureChoices.Contains(next)) { skipped++; next += direction; }
            if (next < 0 || next >= measureChoices.Count)
            {
                statusBox.Text = direction > 0 ? "Last measure." : "First measure.";
                return;
            }
            int previous = SelectedGlobalIndex();
            PopulateMeasure(next, -1, focusPositions);
            PreviewMovedPosition(previous);
            AnnounceSkippedMeasures(skipped);
        }

        private void GoToAdjacentPosition(int direction)
        {
            // Up/Down moves through the current beat's native rows. Once one
            // of those rows selects a source staff, Left/Right follows its
            // next or previous written note without a second status alert.
            int row=eventList.SelectedIndex;
            string rowStaff=row>=0&&row<visibleScoreStaffs.Count?visibleScoreStaffs[row]:null;
            if (!String.IsNullOrEmpty(rowStaff)||!String.IsNullOrEmpty(selectedPianoStaff))
            {
                var staffs = ScoreGridStaffs();
                if(!staffs.Contains(selectedPianoStaff)&&staffs.Contains(rowStaff))selectedPianoStaff=rowStaff;
                if (staffs.Contains(selectedPianoStaff))
                {
                    explicitPianoStaffSelection=false;
                    MoveScoreGridStaffBeat(direction);
                    return;
                }
            }
            MoveToAdjacentPosition(direction,true);
        }

        private void MoveToAdjacentPosition(int direction,bool focusPositions)
        {
            int current = SelectedGlobalIndex();
            if (current < 0) current = direction > 0 ? -1 : PositionCount();
            int next = current < 0 || current >= PositionCount() ? current + direction : direction > 0 ? TimeEnd(current) + 1 : TimeStart(current) - 1;
            int skipped = 0;
            while(next>=0&&next<PositionCount()){
                if((skipEmptyMeasures || IsChordGuideReading())&&emptyMeasureChoices.Contains(choiceIndexForPosition[next])){
                    var empty=measureChoices[choiceIndexForPosition[next]].PositionIndexes;skipped++;
                    next=direction>0?empty[empty.Count-1]+1:empty[0]-1;
                }else if(IsHiddenGuidePosition(next) || IsQuietTiePosition(next))next=direction>0?TimeEnd(next)+1:TimeStart(next)-1;
                else break;
            }
            if (next < 0 || next >= PositionCount())
            {
                statusBox.Text = direction > 0 ? "End of score." : "Beginning of score.";
                return;
            }
            GoToGlobalPosition(next, focusPositions);
            AnnounceSkippedMeasures(skipped);
        }

        private void OnSelectionChanged(object sender, EventArgs e)
        {
            if (changingMeasure || buildingStaticScoreRows) return;
            if(Object.ReferenceEquals(sender,eventList)&&!programmaticScoreSelection)
            {
                int selectedRow=eventList.SelectedIndex;
                if(selectedRow>=0&&selectedRow<visibleScoreStaffs.Count&&
                    !String.IsNullOrEmpty(visibleScoreStaffs[selectedRow]))
                    selectedPianoStaff=visibleScoreStaffs[selectedRow];
                explicitPianoStaffSelection=false;
            }
            RefreshReaderBraillePanel();
            int globalIndex = SelectedGlobalIndex();
            if (explicitFullBeatDetails && detailBox.Focused)
            {
                detailBox.Text = FullBeatDescription(globalIndex);
                return;
            }
            explicitFullBeatDetails=false;
            if (beatChart != null)
            {
                if (globalIndex < 0 || globalIndex >= beatChart.Beats.Count)
                {
                    detailBox.Text = String.Empty;
                    return;
                }
                detailBox.Text = CurrentReaderPosition(globalIndex);
                return;
            }
            if (document == null || globalIndex < 0 || globalIndex >= document.Events.Count)
            {
                detailBox.Text = String.Empty;
                return;
            }
            detailBox.Text = CurrentReaderPosition(globalIndex);
        }

        private static string BeatItemForDisplay(BeatStep step)
        {
            if (!step.LyricIsVocal)
            {
                string attached = String.IsNullOrWhiteSpace(step.LyricText) ? step.LyricCue : step.LyricText;
                return String.IsNullOrWhiteSpace(attached) ? step.SpokenText :
                    step.SpokenText + " Text attached beneath notes: " + attached + ".";
            }
            if (!String.IsNullOrWhiteSpace(step.LyricText)) return step.SpokenText + " Full printed lyric line(s): " + step.LyricText;
            if (String.IsNullOrWhiteSpace(step.LyricCue)) return step.SpokenText;
            return step.SpokenText + (String.IsNullOrWhiteSpace(step.ChordName)
                ? " Printed lyrics: "
                : " Printed lyrics for " + step.ChordName + ": ") + step.LyricCue + ".";
        }

        private static string BeatDetailForDisplay(BeatStep step)
        {
            if (!step.LyricIsVocal)
            {
                string attached = String.IsNullOrWhiteSpace(step.LyricText) ? step.LyricCue : step.LyricText;
                return String.IsNullOrWhiteSpace(attached) ? step.Detail :
                    step.Detail + " Text attached beneath notes: " + attached + ".";
            }
            if (!String.IsNullOrWhiteSpace(step.LyricText)) return step.Detail + " Full printed lyric line(s): " + step.LyricText + " Chord-position cue: " + step.LyricCue + ". Printed alignment does not establish exact sung timing.";
            if (String.IsNullOrWhiteSpace(step.LyricCue)) return step.Detail;
            return step.Detail + (String.IsNullOrWhiteSpace(step.ChordName)
                ? " Printed lyrics: "
                : " Printed lyrics under " + step.ChordName + ": ") +
                step.LyricCue + (String.IsNullOrWhiteSpace(step.ChordName)
                    ? ". Printed alignment does not establish exact sung timing."
                    : ". This cue locates the chord on the page; the page does not specify the exact sung beat.");
        }

        private void OnTuningChanged(object sender, EventArgs e)
        {
            if (customTuningBox == null) return;
            customTuningBox.Enabled = tuningBox.SelectedIndex == 3;
            int[] notes;
            string error;
            if (TryGetTuning(out notes, out error))
            {
                openMidiNotes = notes;
                RefreshEventNames();
            }
            if (tuningBox.SelectedIndex == 3) customTuningBox.Focus();
        }

        private void OnPlayTick(object sender, EventArgs e)
        {
            if(playbackPlan==null) { playTimer.Stop();return; }
            double elapsed=playbackClock.Elapsed.TotalSeconds;
            if (IsAudioSourceReading() && elapsed < playbackPlan.Duration)
                UpdateAudioPlaybackCue(playbackPlan.AudioStartSeconds + elapsed);
            while(nextPlayIndex<playbackPlan.Positions.Count && playbackPlan.Positions[nextPlayIndex].Seconds<=elapsed)
            {
                int playingPosition = playbackPlan.Positions[nextPlayIndex].Index;
                if (followPlayback && !quietPlaybackAnnouncements && !IsHiddenGuidePosition(playingPosition) &&
                    (braillePanelOpen || ((!skipEmptyMeasures || !emptyMeasureChoices.Contains(choiceIndexForPosition[playingPosition])) && !IsQuietTiePosition(playingPosition))))
                {
                    advancingPlaybackSelection = true;
                    try { GoToGlobalPosition(playingPosition, false); }
                    finally { advancingPlaybackSelection = false; }
                }
                nextPlayIndex++;
            }
            if (elapsed < playbackPlan.Duration) return;
            if (loopEnabled && loopStart >= 0 && loopEnd >= loopStart)
            {
                if (IsAudioSourceReading()) PlayAudioSource(true);
                else
                {
                    AdvanceGradualSpeed();
                    if (playingPartMix) PlayCheckedParts(true);
                    else PlayFromSelection();
                }
            }
            else StopPlayback();
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if(!ConfirmReadingBeforeLeave()){e.Cancel=true;return;}
            CancelPendingOpen();
            StopPracticeDrums();
            if (tutorialsForm != null && !tutorialsForm.IsDisposed) tutorialsForm.Close();
            if (practiceLessons != null && !practiceLessons.IsDisposed) practiceLessons.Close();
            SavePracticePosition();
            chatWindow.Dispose();
            StopPlayback();
            playTimer.Dispose();
            audio.Dispose();
        }

        private void QueueOpenDialog()
        {
            QueueFilePicker(Form.ActiveForm as ScoreComposerForm);
        }

        private bool localSheetReaderPending;
        private void QueueLocalSheetMusicReader(string path = null)
        {
            if (!SheetMusicRecognition.OfferedInRelease)
            {
                AnnounceReaderStatus(AppLocale.Language=="it-IT"
                    ? "Il riconoscimento locale degli spartiti stampati non è disponibile in questa versione. Apri uno spartito strutturato con Ctrl+O oppure scegli la riparazione IA facoltativa per il PDF o l'immagine originale."
                    : "Local printed-sheet recognition is unavailable in this release. Open a structured score with Ctrl+O, or choose optional AI repair for the original PDF or image.");
                return;
            }
            if (localSheetReaderPending) return;
            localSheetReaderPending = true;
            // Finish processing the accelerator before starting a modal reader.
            BeginInvoke((MethodInvoker)delegate
            {
                try { if (!IsDisposed) ShowLocalSheetMusicReader(path); }
                finally { localSheetReaderPending = false; }
            });
        }

        internal void QueueFilePicker(ScoreComposerForm composer, string initialDirectory = null)
        {
            if (openDialogPending) return;
            openDialogPending = true;
            // Let WinForms finish the accelerator or suppress its character before
            // the native file picker starts its own message loop.
            BeginInvoke((MethodInvoker)delegate
            {
                try
                {
                    using (var dialog = CreateMusicFilePicker(false))
                    {
                        if (initialDirectory != null) dialog.InitialDirectory = initialDirectory;
                        Form owner = composer != null && composer.Visible ? (Form)composer : this;
                        if (dialog.ShowDialog(owner) != DialogResult.OK) return;
                        if (IsComposerProject(dialog.FileName)) OpenComposerProject(dialog.FileName, composer);
                        else { Activate(); OpenPath(dialog.FileName); }
                    }
                }
                finally { openDialogPending = false; }
            });
        }

        private static bool IsComposerProject(string path)
        {
            return String.Equals(Path.GetExtension(path), ".speaktabscore", StringComparison.OrdinalIgnoreCase);
        }

        private void OpenComposerProject(string path, ScoreComposerForm origin)
        {
            var target = origin ?? composerWindow;
            bool create = target == null || target.IsDisposed;
            if (create) target = new ScoreComposerForm(mainChat.Connection);
            try
            {
                if (!target.TryOpenSavedProject(path)) return;
                if (origin == null) composerWindow = target;
                if (!target.Visible) target.Show(this);
                target.Activate();
                if (origin == null) TrackOpenComposer();
            }
            catch (Exception error)
            {
                if (RecoveryHandoff.IsFatal(error)) throw;
                MessageBox.Show(origin == null ? (Form)this : origin, error.GetBaseException().Message,
                    "Open score project", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally { if (create && !target.Visible) target.Dispose(); }
        }

        private static OpenFileDialog CreateMusicFilePicker(bool forParts)
        {
            const string scores = "Playable scores (MusicXML, Guitar Pro, MuseScore, MIDI)|*.musicxml;*.xml;*.mxl;*.gp3;*.gp4;*.gp5;*.gpx;*.gp;*.mscz;*.mscx;*.mid;*.midi";
            string musicFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "My Music");
            return new OpenFileDialog {
                Title = forParts ? "This reading has no selectable parts. Choose a playable score." : "Open",
                Filter = forParts ? scores : "All files (*.*)|*.*|" + scores +
                    "|PDF documents and scanned images|*.pdf;*.png;*.jpg;*.jpeg;*.tif;*.tiff" +
                    "|" + AppLocale.Text("audio.analysis.filter", "Audio files for chord analysis (WAV, MP3, FLAC, OGG, M4A, WMA)") + "|*.wav;*.wave;*.mp3;*.flac;*.ogg;*.oga;*.opus;*.m4a;*.aac;*.wma;*.aif;*.aiff;*.aifc;*.mp4;*.m4b" +
                    "|Saved readings and text tabs|*.txt;*.md;*.tab;*.asc;*.chord;*.chords;*.crd;*.cho;*.pro" +
                    "|SpeakTab score projects|*.speaktabscore",
                FilterIndex = 1, RestoreDirectory = true,
                InitialDirectory = Directory.Exists(musicFolder) ? musicFolder : AppDomain.CurrentDomain.BaseDirectory
            };
        }

        private void OpenRepairedMusic()
        {
            try { Directory.CreateDirectory(RepairedMusic.Folder); }
            catch (IOException) { statusBox.Text = "Could not open the Repaired Music folder."; return; }
            catch (UnauthorizedAccessException) { statusBox.Text = "Could not open the Repaired Music folder."; return; }
            QueueFilePicker(Form.ActiveForm as ScoreComposerForm, RepairedMusic.Folder);
        }

        private void ChooseGuitarPart()
        {
            if (beatChart != null && beatChart.IsMidiImport)
            {
                ChooseMidiPart();
                return;
            }
            if (beatChart != null && IsStructuredScorePartPath(currentPath, savedSourceExtension))
            {
                ChooseStructuredPart();
                return;
            }
            if (loadingFile)
            {
                statusBox.Text = "Please wait for the current file to finish loading before choosing a musical part.";
                return;
            }
            if (beatChart == null || String.IsNullOrEmpty(currentPath) ||
                (!IsGuitarProPath(currentPath) && !IsGuitarProPath("score" + savedSourceExtension)))
            {
                string score = ScoreForReading(savedOriginalScorePath) ?? ScoreForReading(currentPath);
                if (score != null) OpenPath(score);
                else using (var dialog = CreateMusicFilePicker(true))
                    if (dialog.ShowDialog(this) == DialogResult.OK) OpenPath(dialog.FileName);
                return;
            }
            string readerPath = currentPath;
            string path = !String.IsNullOrEmpty(savedOriginalScorePath) && File.Exists(savedOriginalScorePath) && IsGuitarProPath(savedOriginalScorePath) ? savedOriginalScorePath : OriginalScoreForParts(currentPath, savedSourceExtension);
            if (path == null)
            {
                using (var chooseOriginal = new OpenFileDialog { Title = "Choose the original Guitar Pro score to change parts; saved readings contain one selected part", Filter = "Guitar Pro scores|*.gp3;*.gp4;*.gp5;*.gpx;*.gp" })
                { if (chooseOriginal.ShowDialog(this) != DialogResult.OK) return; path = chooseOriginal.FileName; }
            }
            int generation = ++openGeneration;
            loadingFile = true;
            statusBox.Text = String.Format(AppLocale.Text("reader.finding.parts",
                "Finding musical parts in {0}. Please wait."), beatChart.Title);
            statusBox.Focus();
            Task<PartInspectionResult> inspection = Task.Factory.StartNew(delegate
            {
                GuitarProSongChoices choices;
                string error;
                bool ok = GuitarProImportWorker.TryInspect(path, out choices, out error);
                return new PartInspectionResult { Choices = ok ? choices : null, Error = error };
            });
            inspection.ContinueWith(delegate(Task<PartInspectionResult> completed)
            {
                if (IsDisposed) return;
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        if (generation != openGeneration || currentPath != readerPath) return;
                        loadingFile = false;
                        PartInspectionResult result = completed.IsFaulted
                            ? new PartInspectionResult { Error = completed.Exception.GetBaseException().Message }
                            : completed.Result;
                        if (result.Choices == null)
                        {
                            statusBox.Text = "Could not list musical parts. " + result.Error;
                            MessageBox.Show(this, statusBox.Text, "Choose musical part",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        int selectedPart;
                        using (TrackChoiceForm picker = new TrackChoiceForm(result.Choices,
                                                                           beatChart.SelectedPartName))
                        {
                            if (picker.ShowDialog(this) != DialogResult.OK)
                            {
                                statusBox.Text = "Musical part was not changed.";
                                FocusScore();
                                return;
                            }
                            selectedPart = picker.SelectedPartNumber;
                        }
                        ImportChosenGuitarPart(path, selectedPart);
                    });
                }
                catch (InvalidOperationException) { }
            });
        }

        private void ImportChosenGuitarPart(string path, int selectedPart)
        {
            string readerPath = currentPath;
            int generation = ++openGeneration;
            loadingFile = true;
            statusBox.Text = "Reading the chosen musical part. Please wait.";
            statusBox.Focus();
            Task<OpenResult> task = Task.Factory.StartNew(delegate
            {
                BeatChart chart;
                string error;
                bool ok = GuitarProImportWorker.TryImport(path, selectedPart,
                                                          out chart, out error);
                return new OpenResult { Chart = ok ? chart : null, Error = error };
            });
            task.ContinueWith(delegate(Task<OpenResult> completed)
            {
                if (IsDisposed) return;
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        if (generation != openGeneration || currentPath != readerPath) return;
                        loadingFile = false;
                        OpenResult result = completed.IsFaulted
                            ? new OpenResult { Error = completed.Exception.GetBaseException().Message }
                            : completed.Result;
                        if (result.Chart == null)
                        {
                            statusBox.Text = "Could not read that musical part. " + result.Error;
                            MessageBox.Show(this, statusBox.Text, "Choose musical part",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        ApplySavedCorrections(path, result.Chart);
                        ApplyStoredChordOverlay(path, result.Chart);
                        reopeningSavedReading = false; savedSourceExtension = null;
                        DisplayBeatChart(result.Chart, path, false);
                        SaveDescriptionAutomatically();
                    });
                }
                catch (InvalidOperationException) { }
            });
        }

        private static void ApplySavedCorrections(string path, BeatChart chart)
        {
            if (chart == null) return;
            string notice;
            ReadingCorrections.Apply(path, chart, out notice);
            if (!String.IsNullOrWhiteSpace(notice))
                chart.ImportNotice = (chart.ImportNotice + " " + notice).Trim();
        }

        private static void ApplyStoredChordOverlay(string path, BeatChart chart)
        {
            if (chart == null || String.IsNullOrWhiteSpace(path) ||
                !IsGuitarProPath(path)) return;
            try
            {
                ScoreChordOverlay overlay;
                if (ScoreChordOverlay.TryLoadForScore(path, chart, null, out overlay))
                    overlay.ApplyTo(chart);
            }
            catch (Exception ex)
            {
                chart.ImportNotice = (chart.ImportNotice +
                    " Saved copied chord match could not be restored: " + ex.Message).Trim();
            }
        }

        private string BuildMainChatPrompt(string question,bool suggestions)
        {
            if (SpeakTabAppGuide.IsWrittenAppQuestion(question))
                return "WRITTEN SPEAKTAB OPERATION ANSWER. Use current menu routes, assigned keys, focused-control help and relevant manual or tutorial excerpts. Explain steps the student can take. This written answer cannot execute app commands or run the live AI teacher. Do not claim a setting or file changed.\n"+
                    BuildAppHelp(question,true,priorWrittenQuestionFocusHelp);
            int selected=SelectedGlobalIndex();
            using(var context = beatChart != null || document == null
                ? new ReadingReviewForm(currentPath,beatChart,selected,lastImportProblem)
                : new ReadingReviewForm(currentPath,document,selected,lastImportProblem,"",""))
            {
                if (IsReadOnlyTextSource()) context.SourceTextForQuestions = sourceBox.Text;
                return context.BuildGuidePrompt(question,suggestions)+
                    "\n"+(lessonReference==null?"CURRENT COMPANION: No separate companion is attached. Earlier conversation about an attachment does not establish a current companion.":lessonReference.ReadWrittenChatContext())+
                    "\nWRITTEN ANSWER MODE: Explain the supplied music. You cannot control SpeakTab; never claim you moved, played, saved or changed anything.\n"+
                    "SpeakTab app help is available when the student asks about its controls or features.";
            }
        }
        private bool IsReadOnlyTextSource()
        {
            return beatChart == null && (document == null || document.Events.Count == 0) &&
                sourceBox.ReadOnly && !String.IsNullOrWhiteSpace(sourceBox.Text) &&
                String.Equals(Path.GetExtension(currentPath), ".txt", StringComparison.OrdinalIgnoreCase);
        }
        private void ShowReadingReview(bool openGuide = false)
        {
            if (voiceNavigation != null && !voiceNavigation.IsDisposed) voiceNavigation.Stop();
            int selected = SelectedGlobalIndex();
            ReadingReviewForm reviewForm = beatChart != null || document == null
                ? new ReadingReviewForm(currentPath, beatChart, selected, lastImportProblem)
                : new ReadingReviewForm(currentPath, document, selected, lastImportProblem,
                    selected >= 0 ? EventSummary(document.Events[selected]) : String.Empty,
                    selected >= 0 ? DescribeEvent(document.Events[selected]) : String.Empty);
            using (ReadingReviewForm review = reviewForm)
            {
                if (IsReadOnlyTextSource()) review.SourceTextForQuestions = sourceBox.Text;
                if(openGuide)review.Shown+=async delegate { await review.OpenVoiceGuideAsync(); };
                review.ShowDialog(this);
                if (review.SavedCorrection && selected >= 0)
                {
                    GoToGlobalPosition(selected, false);
                    SaveDescriptionAutomatically();
                }
                if (!String.IsNullOrEmpty(review.ReturnedScorePath)) OpenPath(review.ReturnedScorePath);
                else if (review.ChosenAction == ReadingReviewAction.ChooseGuitarPart)
                    ChooseGuitarPart();
                else if (review.ChosenAction == ReadingReviewAction.OpenAnotherFile)
                    QueueOpenDialog();
                else if (IsReadOnlyTextSource()) FocusMusicSource();
                else FocusScore();
            }
        }

        private string ChordHelpForPosition(int index)
        {
            if (index < 0 || index >= choiceIndexForPosition.Count) return "";
            MeasureChoice choice = measureChoices[choiceIndexForPosition[index]];
            string chord = beatChart == null ? "" : beatChart.Beats[index].ChordName;
            string candidate = beatChart != null && beatChart.UsesScoreChordInference
                ? beatChart.Beats[index].InferredChordName : choice.InferredChord;
            bool alreadySaid = beatChart != null && beatChart.UsesScoreChordInference &&
                beatChart.Beats[index].IsInferredChange;
            string inference = String.IsNullOrEmpty(chord) && !String.IsNullOrEmpty(candidate) && !alreadySaid
                ? (beatChart == null
                    ? (candidate.IndexOf(" or ", StringComparison.OrdinalIgnoreCase) >= 0
                        ? " Chord candidates from notes: " + candidate + ". The tab does not name one. "
                        : " Inferred chord: " + candidate + ". The tab does not print this name. ")
                    : " Possible chord " + candidate + " from the score notes, not printed. ") : "";
            string shape = beatChart==null||StaffNotation.DisplayInstrument(beatChart)=="Guitar" ? MusicReadingHelp.EasierShape(String.IsNullOrEmpty(chord) ? candidate : chord, openMidiNotes) : String.Empty;
            return inference + (shape.Length > 0 ? " " + shape : "");
        }

        private void ShowProblemReport()
        {
            if (voiceNavigation != null && !voiceNavigation.IsDisposed) voiceNavigation.Stop();
            using (var report = new ReadingProblemForm(currentPath, beatChart, document, SelectedGlobalIndex(), lastImportProblem)) report.ShowDialog(this);
        }

        private void ShowVoiceCommands()
        {
            if (voiceNavigation != null && !voiceNavigation.IsDisposed) { if (!voiceNavigation.Visible) voiceNavigation.Show(this); voiceNavigation.Activate(); return; }
            voiceNavigation = new VoiceNavigationForm(HandleVoiceCommand); voiceNavigation.ToggleMicrophone=ToggleFreeReaderMicrophone; voiceNavigation.AnnounceReply=AnnounceReaderStatus; voiceNavigation.SpeechMute=value=>mainChat.SetSpokenRepliesMuted(value); voiceNavigation.ReturnToReading=ReturnToReading; voiceNavigation.TeacherCommand=command=> { if(command=="start teacher")ShowChatWindow(); return mainChat.ReaderTeacherCommandAsync(command); }; voiceNavigation.LiveTeacherActive=()=>mainChat!=null&&mainChat.LiveTeacherActive; voiceNavigation.Show(this);
        }

        private void ToggleFreeReaderMicrophone()
        {
            if (voiceNavigation == null || voiceNavigation.IsDisposed) ShowVoiceCommands();
            if (voiceNavigation.IsListening)
            {
                voiceNavigation.Stop();
                AnnounceReaderStatus("Voice control off.");
            }
            else
            {
                voiceNavigation.StartListening();
                if (voiceNavigation.IsListening) voiceNavigation.ReturnToScore();
                AnnounceReaderStatus(voiceNavigation.IsListening
                    ? "Voice control on."
                    : "Voice control did not start. Read the message in Voice control.");
            }
        }

        private string HandleVoiceCommand(string command)
        {
            command=(command??"").ToLowerInvariant().Trim().Replace("next bar","next measure").Replace("previous bar","previous measure");
            if (!Enabled) return "Finish the open dialog before navigating the reader.";
            string offlineResult = HandleAdditionalOfflineCommand(command);
            if (offlineResult != null) return offlineResult;
            if(command=="stop" || command=="stop music") { OnStopClick(this,EventArgs.Empty);return "Playback stopped."; }
            if(command=="pause") return ReaderPlayPause(true);
            if(command=="talk to guide") { BeginInvoke((MethodInvoker)async delegate { await HandleChatShortcut(Keys.F5); });return "Ask ChatGPT is open. Type a question and press Enter."; }
            if(PositionCount()==0)return "Open a chart first.";
            if(command=="stop looping" || command=="clear loop"){StopPlayback();loopEnabled=false;loopStart=loopEnd=-1;return "Loop cleared.";}
            var loopMatch=System.Text.RegularExpressions.Regex.Match(command,@"^loop measures? (.+?) (?:through|to) (.+)$");
            if(loopMatch.Success)return SetMeasureLoop(VoiceNavigationForm.MeasureNumber(loopMatch.Groups[1].Value),VoiceNavigationForm.MeasureNumber(loopMatch.Groups[2].Value));
            int selected=Math.Max(0,SelectedGlobalIndex());
            if(command=="slower" || command=="faster" || command=="normal speed")
                return ChangePlaybackSpeed(command=="normal speed"?100:playbackSpeed+(command=="slower"?-10:10));
            if(command=="play" || command=="play music" || command=="resume") return ReaderPlayPause(false);
            if(command=="talk to guide") { BeginInvoke((MethodInvoker)async delegate { await HandleChatShortcut(Keys.F5); });return "Ask ChatGPT is open. Type a question and press Enter."; }
            if(command=="read measure")return ChartQuestions.Answer("What happens in measure "+(beatChart!=null?beatChart.Beats[selected].Bar:document.Events[selected].Measure)+"?",beatChart,document,selected)??"No measure description available.";
            if(command=="read notes")return detailBox.Text;
            if(command=="what chord" || command=="read chord suggestions")
            {
                if(beatChart==null)return TabChordExplanation(selected);
                if(IsAudioChordGuide())return AudioBeatHarmony(selected) + ".";
                string chord=beatChart.Beats[selected].ChordName;
                if(chord.Length>0)return "Written chord: "+chord+NashvilleForChord(selected,chord)+". "+ChordHelpForPosition(selected);
                string possible=beatChart!=null && beatChart.UsesScoreChordInference
                    ? beatChart.Beats[selected].InferredChordName : "";
                return possible.Length>0
                    ? "No printed chord here. Possible "+possible+" from notes; the harmony is unconfirmed. "+ChordHelpForPosition(selected)
                    : "No printed chord or reliable note-based chord suggestion at this position.";
            }
            if(command=="repeat" || command=="repeat that")return ShortPositionForDisplay(selected);
            if(command=="next string" || command=="previous string" || command=="first string" || command=="last string")
            {
                voiceStringIndex=command=="first string"?0:command=="last string"?5:Math.Max(0,Math.Min(5,voiceStringIndex+(command=="next string"?1:-1)));
                int[] frets=beatChart!=null?beatChart.Beats[selected].Frets:document.Events[selected].Frets;
                string result="String "+(voiceStringIndex+1)+": "+(frets[voiceStringIndex]<0?"no pitched note is supplied at this position.":MusicReadingHelp.Note(openMidiNotes[voiceStringIndex]+frets[voiceStringIndex])+", "+(frets[voiceStringIndex]==0?"open.":"fret "+frets[voiceStringIndex]+"."));detailBox.Text=result;return result;
            }
            int target=-1;
            if(command=="start over" || command=="first measure")target=NavigationStart(0);
            else if(command=="last measure")target=measureChoices[measureChoices.Count-1].PositionIndexes[0];
            else if(command=="next note" || command=="previous note") { StopPlayback(); GoToAdjacentPosition(command=="next note"?1:-1); return ShortPositionForDisplay(Math.Max(0,SelectedGlobalIndex())); }
            else if(command=="next measure" || command=="previous measure")
            { StopPlayback();GoToAdjacentMeasure(command=="next measure"?1:-1);voiceStringIndex=-1;return ShortPositionForDisplay(Math.Max(0,SelectedGlobalIndex())); }
            else if(command.StartsWith("go to measure ") || command.StartsWith("go to bar ") || command.StartsWith("measure ") || command.StartsWith("bar "))
            { int number=VoiceNavigationForm.MeasureNumber(command);foreach(var choice in measureChoices)if(choice.Number==number){target=choice.PositionIndexes[0];break;}if(target<0)return "Measure "+number+" is not present in this reading."; }
            else if(command=="next chord" || command=="previous chord")
            {
                int direction=command=="next chord"?1:-1;
                target=FindChordChange(selected,direction);
                if(target<0)return direction>0?"No later written or inferred chord change.":"No earlier written or inferred chord change.";
                StopPlayback();
                EnterChordChange(target,false);
                voiceStringIndex=-1;
                return Convert.ToString(eventList.SelectedItem);
            }
            else if(command=="next section" || command=="previous section")
            { if(beatChart==null)return "This tab has no named sections.";int direction=command=="next section"?1:-1;string current=beatChart.Beats[selected].Section;for(int i=selected+direction;i>=0&&i<beatChart.Beats.Count;i+=direction)if(beatChart.Beats[i].Section.Length>0&&beatChart.Beats[i].Section!=current){target=i;while(target>0&&beatChart.Beats[target-1].Section==beatChart.Beats[target].Section)target--;break;}if(target<0)return "No further named section in that direction."; }
            else if(command.StartsWith("go to "))
            { string section=command.Substring(6).Replace("the ","");if(beatChart!=null)for(int i=0;i<beatChart.Beats.Count;i++)if(beatChart.Beats[i].Section.IndexOf(section,StringComparison.OrdinalIgnoreCase)>=0){target=i;break;}if(target<0)return "This reading has no labelled "+section+" section."; }
            if(target<0)return "That command is not available. Open Voice commands for examples.";
            StopPlayback();GoToGlobalPosition(target,false);voiceStringIndex=-1;return ShortPositionForDisplay(Math.Max(0,SelectedGlobalIndex()));
        }

        private void LoadDreams()
        {
            if (!ConfirmDiscard()) return;
            CancelPendingOpen();
            try
            {
                string source;
                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("DreamsPdfText"))
                {
                    if (stream == null) throw new InvalidOperationException("The included practice chart text is missing.");
                    using (StreamReader reader = new StreamReader(stream, Encoding.UTF8, true))
                        source = reader.ReadToEnd();
                }
                BeatChart chart;
                string reason;
                if (!ChordFileLoader.TryParse(source, out chart, out reason))
                    throw new FormatException("The included practice chord sheet could not be read. " + reason);
                lessonReferenceGeneration++;lessonReference=null;StopPracticeDrums();
                DisplayBeatChart(chart, null, true);ReadingReadyForSave();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load the practice demo. " + ex.Message, "Practice demo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayBeatChart(BeatChart chart, string path, bool builtInDreams)
        {
            textRepairNotes=null;
            GuitarProLoader.NormalizeVocalChart(chart);
            BeatChart.RemoveLegacyChordHoldSpeech(chart);
            if(path==null){reopeningSavedReading=false;savedSourceExtension=null;}
            bool guitarPro = path != null && IsGuitarProPath(path);
            string extension = path == null ? String.Empty : Path.GetExtension(path).ToLowerInvariant();
            bool structuredScore = guitarPro || extension == ".mscz" || extension == ".mscx" ||
                                   extension == ".musicxml" || extension == ".xml" || extension == ".mxl" ||
                                   extension == ".pdf" || chart.IsMidiImport;
            string displayName = builtInDreams ? "Practice demo" :
                guitarPro && !String.IsNullOrWhiteSpace(chart.Title) &&
                !chart.Title.StartsWith("Untitled", StringComparison.OrdinalIgnoreCase)
                    ? chart.Title
                    : !String.IsNullOrWhiteSpace(path) ? Path.GetFileNameWithoutExtension(path) : chart.Title;
            const string inferredSuffix = " (inferred 4/4 practice guide)";
            if (String.IsNullOrWhiteSpace(displayName)) displayName = "Loaded song";
            if (displayName.EndsWith(inferredSuffix, StringComparison.OrdinalIgnoreCase))
                displayName = displayName.Substring(0, displayName.Length - inferredSuffix.Length);
            StopPlayback();
            ClearSavedReading();
            beatChart = chart;
            if (IsAudioChordGuide()) AudioChordAnalyzer.RefreshGuideSource(chart);
            lastAudioPlaybackChord = lastNamedAudioPlaybackChord = null;
            lastAudioPlaybackLyric = null;
            nashvilleChoice = 0;
            document = null;
            ResetUserTuning();
            lastImportProblem = null;
            currentPath = path;
            textCapo = 0;
            textTuningNotice = String.Empty;
            tuningBox.SelectedIndex = 0;
            openMidiNotes = chart.OpenMidiNotes != null && chart.OpenMidiNotes.Length > 0
                ? (int[])chart.OpenMidiNotes.Clone() : StandardTuning();
            tuningBox.Enabled = false;
            customTuningBox.Enabled = false;
            sourceBox.ReadOnly = true;
            sourceBox.AccessibleName = displayName +
                (AppLocale.Language == "it-IT"
                    ? structuredScore ? " riepilogo dello spartito, sola lettura" :
                        chart.SourceInstrumentName == "Harmonica" ? " tablatura per armonica, sola lettura" :
                            " tabella degli accordi, sola lettura"
                    : structuredScore ? " score summary, read only" :
                        chart.SourceInstrumentName == "Harmonica" ? " harmonica tab text, read only" : " chord chart text, read only");
            sourceBox.AccessibleDescription = AppLocale.Language == "it-IT"
                ? "Leggi il testo della fonte o il riepilogo con JAWS, NVDA o un display Braille. Ctrl+N prepara una nuova tablatura."
                : "Read this source text or score summary with a screen reader such as JAWS or NVDA, or a Braille display. Press Control N to paste another tab.";
            sourceBox.Text = NormalizeNewlines(InAppRemediation.ScoreSummaryWithoutRepairNotes(beatChart));
            sourceBox.Modified = false;
            RebuildMeasureChoices(0);
            Text = displayName + " - " + (AppLocale.Language == "it-IT" ? "Lettore SpeakTab" : ReaderTitle);
            if (!String.IsNullOrWhiteSpace(chart.SelectedPartName)) Text = displayName + " - " + chart.SelectedPartName + " - " +
                (AppLocale.Language == "it-IT" ? "Lettore SpeakTab" : ReaderTitle);
            introLabel.Text = builtInDreams
                ? "Practice demo is ready. Use Left and Right Arrow for beats across all measures; Ctrl+Right jumps to the next measure."
                : structuredScore
                  ? displayName + " loaded. Left and Right Arrow follow new notes on the selected item's staff when supplied; otherwise they move through score time. Ctrl+Right jumps to the next measure."
                  : displayName + " loaded. Left and Right Arrow move through beats across all measures; Ctrl+Right jumps to the next measure.";
            if (!String.IsNullOrWhiteSpace(chart.SelectedPartName)) introLabel.Text += " " + AppLocale.Text("reader.musical.part", "Musical part:") + " " + chart.SelectedPartName + ".";
            if (chart.AvailablePartNames != null && chart.AvailablePartNames.Count > 1)
                introLabel.Text += " This score has " + chart.AvailablePartNames.Count + " readable musical parts. Ctrl+T lists and chooses them.";
            else if (!String.IsNullOrWhiteSpace(chart.SelectedPartName))
                introLabel.Text += " Ctrl+T opens supported part choices when the original score contains them.";
            statusBox.Text = displayName + " is ready. " +
                (eventList.Items.Count > 0 ? eventList.Items[0].ToString() : "No positions found.") +
                " Ctrl+3 opens the explanation. Ctrl+PageDown: next measure; Ctrl+PageUp: previous; Ctrl+G: measure number." +
                (!String.IsNullOrWhiteSpace(InAppRemediation.WithoutReadingNotice(chart.ImportNotice)) ? " Press Ctrl+R to review import coverage." : String.Empty);
            if (AppLocale.Language == "it-IT")
            {
                introLabel.Text = displayName + " pronto. Freccia sinistra e destra scorrono la musica; Ctrl+Freccia destra passa alla battuta successiva." +
                    (String.IsNullOrWhiteSpace(chart.SelectedPartName) ? "" : " Parte musicale: " + chart.SelectedPartName + ".") +
                    (chart.AvailablePartNames != null && chart.AvailablePartNames.Count > 1
                        ? " Ctrl+T sceglie una delle " + chart.AvailablePartNames.Count + " parti leggibili." : "");
                statusBox.Text = displayName + " pronto. " +
                    (eventList.Items.Count > 0 ? eventList.Items[0].ToString() : "Nessuna posizione trovata.") +
                    " Ctrl+3 apre la spiegazione; Ctrl+PageDown passa alla battuta successiva, Ctrl+PageUp alla precedente; Ctrl+G sceglie una battuta." +
                    (!String.IsNullOrWhiteSpace(InAppRemediation.WithoutReadingNotice(chart.ImportNotice))
                        ? " Ctrl+R mostra la copertura dell'importazione." : String.Empty);
            }
            if (chart.SourceInstrumentName == "Harmonica" && chart.TimingIsInferred)
                statusBox.Text += AppLocale.Language == "it-IT"
                    ? " La scansione della tablatura è stimata: un movimento di prova per simbolo di foro."
                    : " Tab timing is inferred: one practice beat per hole symbol.";
            if (chart.SourceInstrumentName == "Harmonica" && chart.ImportNotice.IndexOf("Unsupported", StringComparison.OrdinalIgnoreCase) >= 0)
                statusBox.Text += AppLocale.Language == "it-IT"
                    ? " I simboli di tablatura non supportati non hanno un suono assegnato; Ctrl+R spiega."
                    : " Unsupported tab symbols have no assigned sound; Ctrl+R explains.";
            if (chart.AvailablePartNames.Count > 1)
                statusBox.Text += AppLocale.Language == "it-IT"
                    ? " Parte letta: " + chart.SelectedPartName + ". Ctrl+T sceglie un'altra parte."
                    : " Reading " + chart.SelectedPartName +
                        ". Press Ctrl+T to choose which part to read.";
            if(chart.PdfTotalPages>0 && chart.PdfReadPages<chart.PdfTotalPages){string coverage=AppLocale.Language=="it-IT"
                ?"IMPORTAZIONE PDF PARZIALE: lette "+chart.PdfReadPages+" di "+chart.PdfTotalPages+" pagine. Controlla il riepilogo della fonte con Ctrl+1. Ctrl+Shift+B segnala la musica mancante."
                :"PARTIAL PDF IMPORT: Read "+chart.PdfReadPages+" of "+chart.PdfTotalPages+" pages. Review the source summary with Ctrl+1. Ctrl+Shift+B reports missing music.";introLabel.Text=coverage;statusBox.Text=coverage;lastImportProblem=coverage;}
            if (guitarPro || IsGuitarProPath("score" + (savedSourceExtension ?? extension)))
            {
                string opening = LeadingRestNotice(chart);
                if (opening.Length > 0) { introLabel.Text += " " + opening; statusBox.Text += " " + opening; }
            }
            RestorePracticePosition();
            SetSourceVisible(false);if (Visible) FocusScore();
        }

        private bool StartNewTab()
        {
            if (!ConfirmDiscard()) return false;
            SavePracticePosition();gradualSpeed.Disable();gradualSpeedNotice="";loopEnabled=false;loopStart=loopEnd=-1;
            CancelPendingOpen();
            StopPlayback();
            if (usePlaybackDefaults) ApplyPracticePlaybackDefaults();
            beatChart = null;
            document = null;
            nashvilleChoice = 0;
            ResetUserTuning();
            RefreshMusicalPartSelector();
            currentPath = null;reopeningSavedReading=false;savedSourceExtension=null;
            textRepairNotes=null;
            lessonReferenceGeneration++;lessonReference=null;StopPracticeDrums();
            ClearSavedReading();
            sourceBox.ReadOnly = false;
            sourceBox.AccessibleName = "Plain-text tab or chord editor";
            sourceBox.AccessibleDescription = "Paste chord bars or six-string text tab here, then press Control Enter to read it.";
            sourceBox.Clear();
            sourceBox.Modified = false;
            tuningBox.Enabled = true;
            customTuningBox.Enabled = tuningBox.SelectedIndex == 3;
            eventList.AccessibleName = "Music beats and notes";
            eventList.AccessibleDescription = "The reading will appear here after you paste a compatible chart or tab and press Control Enter.";
            eventList.Items.Clear();
            visiblePositionIndexes.Clear();
            measureChoices.Clear();
            choiceIndexForPosition.Clear();
            selectedMeasureIndex = -1;
            listLabel.Text = "Beats (Ctrl+2):";
            detailBox.Clear();
            Text = ReaderTitle + " - New tab";
            introLabel.Text = "Paste a compatible chord-bar chart or six-string tab, then press Ctrl+Enter.";
            statusBox.Text = "Paste chord bars or six-string tab text, then press Ctrl+Enter. Press F2 for file examples.";
            FocusMusicSource();
            return true;
        }

        private bool TryPasteReading(Keys keys)
        {
            if (keys == (Keys.Control | Keys.Shift | Keys.V))
            {
                PasteCopiedTab();
                return true;
            }
            if (keys != (Keys.Control | Keys.V)) return false;
            bool inEditor = sourceBox.Focused && !sourceBox.ReadOnly;
            if (!inEditor && !ShouldImportTabOnPlainPaste(FindFocusedControl(this),
                mainChat != null && mainChat.ContainsFocus))
                return false;
            PasteCopiedTab(inEditor);
            return true;
        }

        private async void PasteCopiedTab(bool insertIntoEditor = false)
        {
            string pasted, reason;
            Uri address;
            if (!WebTabClipboard.TryGetMusic(out pasted, out address, out reason))
            {
                AnnounceReaderStatus(reason);
                return;
            }
            if (address != null)
            {
                await ImportWebTabAsync(address);
                return;
            }
            if (insertIntoEditor)
            {
                int remainingLength = sourceBox.TextLength - sourceBox.SelectionLength;
                if (remainingLength + pasted.Length > 1000000)
                {
                    AnnounceReaderStatus("The pasted tab is too large. Copy a shorter passage.");
                    return;
                }
                sourceBox.SelectedText = pasted;
                if (remainingLength > 0)
                {
                    AnnounceReaderStatus("Music pasted. Press Ctrl+Enter to read it.");
                    return;
                }
            }
            else
            {
                if (!StartNewTab()) return;
                sourceBox.Text = pasted;
                sourceBox.Modified = false;
            }
            ReadTextAndSave();
        }

        private void AttachCopiedChordChart()
        {
            if (beatChart == null || String.IsNullOrWhiteSpace(currentPath) ||
                !IsGuitarProPath(currentPath))
            {
                MessageBox.Show(this, "Open a Guitar Pro score first, then copy a matching chord chart from a webpage and press Ctrl+Shift+A.",
                    "Match copied chords", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string copied;
            try { copied = Clipboard.ContainsText() ? Clipboard.GetText() : String.Empty; }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not read copied text. " + ex.Message,
                    "Match copied chords", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ScoreChordOverlay overlay;
            string reason;
            if (!ScoreChordOverlay.TryCreate(beatChart, copied, out overlay, out reason))
            {
                MessageBox.Show(this, reason + "\r\n\r\nCopy a chord chart for this song and artist, including its opening chord row. Press F2 to find a chart page.",
                    "No chord match", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string storageNotice = String.Empty;
            try { overlay.SaveForScore(currentPath, beatChart, null); }
            catch (Exception ex) { storageNotice = " The match could not be remembered for next time: " + ex.Message; }
            int selected = Math.Max(0, SelectedGlobalIndex());
            StopPlayback();
            overlay.ApplyTo(beatChart);
            RebuildMeasureChoices(selected);
            SaveDescriptionAutomatically();
            statusBox.Text = reason + storageNotice;
            FocusScore();
            MessageBox.Show(this, reason + storageNotice +
                "\r\n\r\nThe score file was not changed. Press Ctrl+S for File > Save file to save or update this reading as Text.",
                "Copied chords matched", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AnalyzeAudioChords(string path)
        {
            if (!ConfirmDiscard()) return;
            CancelPendingOpen();
            SavePracticePosition();
            gradualSpeed.Disable(); gradualSpeedNotice = ""; loopEnabled = false; loopStart = -1; loopEnd = -1;
            StopPracticeDrums();
            StopPlayback();
            AudioChordAnalysisResult result;
            using (var dialog = new AudioChordAnalysisForm(path))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                if (dialog.Error != null)
                {
                    if (RecoveryHandoff.IsFatal(dialog.Error)) throw dialog.Error;
                    MessageBox.Show(this, String.Format(AppLocale.Text("audio.analysis.error",
                        "Could not analyze the audio file: {0}"), dialog.Error.GetBaseException().Message),
                        AppLocale.Text("audio.analysis.title", "Analyze audio for chords"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                result = dialog.Result;
                if (result == null) return;
            }
            result.Chart.Title = Path.GetFileNameWithoutExtension(path);
            DisplayBeatChart(result.Chart, path, false);
            ReadingReadyForSave();
            string message = String.Format(AppLocale.Text("audio.analysis.ready",
                "Audio analysis complete: {0} bars, key {1}, about {2:0} BPM. Chords are estimates; compare with the original recording."),
                result.Chart.Beats[result.Chart.Beats.Count - 1].Bar, result.KeyName, result.Bpm);
            statusBox.Text = message;
            AnnounceReaderStatus(message);
        }

        public void OpenPath(string path)
        {
            if (IsComposerProject(path)) { OpenComposerProject(path, null); return; }
            if (Visible)
            {
                string extension = Path.GetExtension(path).ToLowerInvariant();
                if (extension == ".pdf" && !directPdfReading) { ShowPdfWorkflow(path); return; }
                if (new[] { ".png", ".jpg", ".jpeg", ".tif", ".tiff" }.Contains(extension))
                {
                    ShowRepairWindow(new RemediationForm(path, null, mainChat.Connection, false, mainChat.SelectedModel));
                    return;
                }
                if (AudioFileDecoder.IsSupportedExtension(path))
                {
                    AnalyzeAudioChords(path);
                    return;
                }
                if (new[] { ".ape", ".wv", ".mka", ".mpc", ".ra", ".rm", ".dsf", ".dff" }.Contains(extension))
                {
                    MessageBox.Show(this, AppLocale.Text("audio.analysis.unsupported",
                        "This audio format is not supported. Use WAV, MP3, FLAC, OGG/Opus, M4A/AAC, WMA or AIFF."),
                        AppLocale.Text("audio.analysis.title", "Analyze audio for chords"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            if (!ConfirmDiscard()) return;
            CancelPendingOpen();
            SavePracticePosition();
            gradualSpeed.Disable();gradualSpeedNotice="";loopEnabled=false; loopStart=-1; loopEnd=-1;
            StopPracticeDrums();
            int generation = ++openGeneration;
            if (!Visible)
            {
                FinishOpenPath(path, ReadFile(path));
                return;
            }
            loadingFile = true;
            string startingText = sourceBox.Text;
            statusBox.Text = AppLocale.Language=="it-IT"
                ? "Caricamento di " + Path.GetFileName(path) + ". " +
                    (Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
                        ? "Se questo PDF è una scansione, il riconoscimento del testo potrebbe richiedere un minuto. La finestra di lettura resta utilizzabile."
                        : "Attendi.")
                : "Loading " + Path.GetFileName(path) + ". " +
                    (Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
                        ? "If this PDF is a scan, text recognition may take a minute. The reading window remains usable."
                        : "Please wait.");
            statusBox.Focus();
            Task<OpenResult> task = Task.Factory.StartNew(delegate { return ReadFile(path); });
            task.ContinueWith(delegate(Task<OpenResult> completed)
            {
                if (IsDisposed) return;
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        if (generation != openGeneration) return;
                        loadingFile = false;
                        if (sourceBox.Text != startingText)
                        {
                            statusBox.Text = "Import canceled because the source text changed while the file was loading.";
                            return;
                        }
                        FinishOpenPath(path, completed.IsFaulted
                            ? new OpenResult { Error = completed.Exception.GetBaseException().Message }
                            : completed.Result);
                    });
                }
                catch (InvalidOperationException) { }
            });
        }

        private static OpenResult ReadFile(string path)
        {
            return ReadFilePart(path,0);
        }

        private static OpenResult ReadFilePart(string path,int pdfPart)
        {
            try
            {
                FileInfo file = new FileInfo(path);
                if(file.Exists && file.Length<=32000000 && String.Equals(file.Extension,".txt",StringComparison.OrdinalIgnoreCase)){
                    string savedText=File.ReadAllText(path,Encoding.UTF8);
                    var saved=SavedReadingStore.Decode(savedText);
                    if(saved!=null){ChordFileLoader.RefreshLyricCues(saved.Chart);return new OpenResult{Saved=saved,Chart=saved.Chart,Text=saved.SourceText};}
                    if(savedText.Contains("The lines below are the reader's explanations")){
                        const string sourceHeading="## IMPORTED SOURCE TEXT OR SCORE SUMMARY";
                        int section=savedText.LastIndexOf(sourceHeading,StringComparison.Ordinal);
                        if(section>=0){string source=savedText.Substring(section+sourceHeading.Length).TrimStart('\r','\n');int first=source.IndexOf('\n');if(first>=0)source=source.Substring(first+1);if(TabParser.Parse(source).Events.Count>0)return new OpenResult{Saved=new SavedReadingData(),Text=source};}
                        string stem=System.Text.RegularExpressions.Regex.Replace(Path.GetFileNameWithoutExtension(path),@"-accessible-reading(?:-\d+)?$","",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                        foreach(string ext in new[]{".gp3",".gp4",".gp5",".gpx",".gp",".mxl",".musicxml",".mscz",".mscx",".pdf",".txt"}){string original=Path.Combine(file.DirectoryName,stem+ext);if(File.Exists(original)&&!String.Equals(original,path,StringComparison.OrdinalIgnoreCase)){var restored=ReadFilePart(original,pdfPart);restored.Saved=new SavedReadingData{SourceExtension=ext};return restored;}}
                        return new OpenResult{Error="This older reading is a text report without reopenable music. Keep it for reference and open the original score. New saved readings contain their music."};
                    }
                }
                if (!file.Exists) return new OpenResult { Error = "The file was not found." };
                string extension = Path.GetExtension(path).ToLowerInvariant();
                if (IsGuitarProPath(path))
                {
                    BeatChart chart;
                    string error;
                    if (!GuitarProImportWorker.TryImport(path, out chart, out error))
                        return new OpenResult { Error = error };
                    return new OpenResult { Chart = chart };
                }
                if (IsMidiPath(path))
                {
                    BeatChart midi;
                    string error;
                    return MidiScoreLoader.TryImport(path, out midi, out error)
                        ? new OpenResult { Chart = midi } : new OpenResult { Error = error };
                }
                if (extension == ".mscz" || extension == ".mscx")
                {
                    BeatChart chart;
                    string error;
                    if (!MuseScoreLoader.TryImport(path, out chart, out error))
                        return new OpenResult { Error = error };
                    return new OpenResult { Chart = chart };
                }
                if (extension == ".musicxml" || extension == ".xml" || extension == ".mxl")
                {
                    BeatChart chart;
                    string error;
                    if (!MusicXmlLoader.TryImport(path, out chart, out error))
                        return new OpenResult { Error = error };
                    return new OpenResult { Chart = chart };
                }
                if (extension == ".pdf")
                {
                    PdfPageInfo pages = PdfPageInfo.Inspect(path);
                    BeatChart pickingChart;
                    string pickingError;
                    PdfPickingImportStatus pickingStatus = PdfPickingLoader.TryImportPart(
                        path,pdfPart, out pickingChart, out pickingError);
                    string extracted = null, error = null;
                    bool extractedAvailable = false;
                    bool extractionAttempted = false;
                    if (pages.HasNashvilleNumberChart)
                    {
                        extractionAttempted = true;
                        extractedAvailable = PdfImportWorker.TryImport(path, out extracted, out error);
                        BeatChart numberChart;
                        if (extractedAvailable && TryNashvilleChartFromPdfText(extracted, out numberChart))
                            return new OpenResult { Chart = numberChart,
                                PdfAlternativeChart = pickingStatus == PdfPickingImportStatus.Imported ? pickingChart : null,
                                PdfTotalPages = pages.TotalPages,
                                PdfSelectableTextPages = pages.SelectableTextPages,
                                PdfOcrCandidatePages = pages.OcrCandidatePages };
                    }
                    if (pickingStatus == PdfPickingImportStatus.Imported)
                        return new OpenResult { Chart = pickingChart };
                    if (pickingStatus == PdfPickingImportStatus.UnreadablePicking)
                        return new OpenResult { Error = pickingError,
                            PdfTotalPages = pages.TotalPages,
                            PdfSelectableTextPages = pages.SelectableTextPages,
                            PdfOcrCandidatePages = pages.OcrCandidatePages };
                    if (!extractedAvailable && (extractionAttempted ||
                        !PdfImportWorker.TryImport(path, out extracted, out error)))
                        return new OpenResult { Error = error,
                            PdfTotalPages = pages.TotalPages,
                            PdfSelectableTextPages = pages.SelectableTextPages,
                            PdfOcrCandidatePages = pages.OcrCandidatePages };
                    return new OpenResult { Text = NormalizeNewlines(extracted),
                        PdfTotalPages = pages.TotalPages,
                        PdfSelectableTextPages = pages.SelectableTextPages,
                        PdfOcrCandidatePages = pages.OcrCandidatePages };
                }
                if (file.Length > 1000000)
                    return new OpenResult { Error = "This text file is too large. Split it into files smaller than 1 MB." };
                if (LooksLikeBinary(path))
                    return new OpenResult { Error = "This file is not a readable text tab. Open a PDF, Guitar Pro score, or plain-text chord or fret tab." };
                using (StreamReader reader = new StreamReader(path, Encoding.UTF8, true))
                {
                    string text = NormalizeNewlines(reader.ReadToEnd());
                    if (text.Length > 1000000)
                        return new OpenResult { Error = "This text file has more than one million characters." };
                    return new OpenResult { Text = text };
                }
            }
            catch (Exception ex)
            {
                if (ex is OutOfMemoryException || ex is StackOverflowException) throw;
                return new OpenResult { Error = ex.Message };
            }
        }

        private static bool TryNashvilleChartFromPdfText(string text, out BeatChart chart)
        {
            chart = null;
            if (String.IsNullOrWhiteSpace(text)) return false;
            string source = NormalizeNewlines(text);
            Match heading = Regex.Match(source,
                @"(?im)^[ \t]*Nashville[ \t]+(?:numbers?[ \t]+)?chart\b");
            if (!heading.Success) return false;
            Match nextEdition = Regex.Match(source.Substring(heading.Index + heading.Length),
                @"(?im)^[ \t]*(?:Guitar[ \t]+(?:version|chart)|Piano[ \t]+(?:performance[ \t]+sheet|chart)|Standard[ \t]+notation)\b");
            int end = nextEdition.Success
                ? heading.Index + heading.Length + nextEdition.Index : source.Length;
            string section = source.Substring(heading.Index, end - heading.Index).Trim();
            string reason;
            BeatChart parsed;
            if (!ChordFileLoader.TryParse(section, out parsed, out reason)) return false;
            var positions = parsed.Beats.Where(beat => beat.Beat == 1).ToArray();
            if (positions.Length < 2 || positions.Count(beat => !String.IsNullOrWhiteSpace(beat.LyricCue)) < 2 ||
                positions.Any(beat => !Regex.IsMatch(beat.ChordName ?? String.Empty, @"^[b#]?[1-7]")))
                return false;
            parsed.ImportNotice = (parsed.ImportNotice + " Nashville number chart and supplied lyrics were read from one PDF section. " +
                "Other editions in the PDF were kept separate. Each printed chord position has an inferred four-beat practice count; " +
                "exact printed barlines and sung timing were not verified. Compare the original PDF if alignment seems wrong.").Trim();
            chart = parsed;
            return true;
        }

        private static bool LooksLikeBinary(string path)
        {
            using (FileStream stream = File.OpenRead(path))
            {
                byte[] sample = new byte[8192];
                int count = stream.Read(sample, 0, sample.Length);
                if (count >= 2 && ((sample[0] == 0xff && sample[1] == 0xfe) ||
                                   (sample[0] == 0xfe && sample[1] == 0xff)))
                    return false;
                for (int i = 0; i < count; i++)
                {
                    byte value = sample[i];
                    if (value == 0 || (value < 32 && value != 9 && value != 10 &&
                                       value != 12 && value != 13))
                        return true;
                }
                return false;
            }
        }

        private static string PdfPageEvidence(OpenResult result)
        {
            if (AppLocale.Language == "it-IT")
            {
                if (result == null || result.PdfTotalPages <= 0)
                    return "Impossibile verificare il numero di pagine del PDF.";
                return "Il PDF ha " + result.PdfTotalPages + (result.PdfTotalPages == 1 ? " pagina" : " pagine") +
                    "; il testo selezionabile è stato trovato in " + result.PdfSelectableTextPages +
                    (result.PdfSelectableTextPages == 1 ? " pagina" : " pagine") + " e " +
                    result.PdfOcrCandidatePages +
                    (result.PdfOcrCandidatePages == 1 ? " pagina era candidata al riconoscimento del testo" :
                        " pagine erano candidate al riconoscimento del testo") +
                    ". Questi conteggi non verificano le note stampate.";
            }
            if (result == null || result.PdfTotalPages <= 0)
                return "PDF page count could not be verified.";
            return "PDF has " + result.PdfTotalPages + (result.PdfTotalPages == 1 ? " page" : " pages") +
                "; selectable text was found on " + result.PdfSelectableTextPages +
                (result.PdfSelectableTextPages == 1 ? " page" : " pages") + " and " +
                result.PdfOcrCandidatePages +
                (result.PdfOcrCandidatePages == 1 ? " page was an OCR candidate" :
                    " pages were OCR candidates") +
                ". These counts do not verify printed notes.";
        }

        private static string PdfNoMusicGuidance(OpenResult result)
        {
            if (AppLocale.Language == "it-IT")
                return PdfPageEvidence(result) +
                    " Non sono state importate posizioni affidabili di tablatura o accordi. Prova uno spartito strutturato corrispondente oppure la riparazione IA facoltativa di una copia separata. L'originale resta intatto. Se la musica suona o sembra errata, usa l'aiuto IA disponibile o chiedi a un musicista di aiutarti a correggerla.";
            return PdfPageEvidence(result) +
                " No reliable tab or chord positions were imported. Try a matching structured score or optional AI repair of a separate " +
                "copy may help. The original is preserved. If something sounds or seems wrong, try available AI help or work with a musician or someone who can help correct it.";
        }

        private static string PdfTextMusicGuidance(OpenResult result, bool inferredChords)
        {
            if (AppLocale.Language == "it-IT")
                return PdfPageEvidence(result) +
                    (inferredChords
                        ? " Questa è una guida agli accordi con quattro movimenti dedotti dal testo PDF, non note stampate verificate. Se è stato necessario il riconoscimento del testo, i nomi degli accordi e l'allineamento delle parole potrebbero essere errati."
                        : " I gruppi di note della tablatura testuale sono stati importati con indicazioni stimate dei movimenti, ma le pagine dello spartito grafico e la durata esatta delle note non sono verificate.") +
                    " Se la musica sembra errata, usa l'aiuto IA disponibile o chiedi a qualcuno di aiutarti a correggerla. Conserva il PDF originale per il confronto.";
            return PdfPageEvidence(result) +
                (inferredChords
                    ? " This is an inferred four-beat chord guide from PDF text, not verified printed notes. " +
                      "If OCR was needed, chord names and lyric alignment may be wrong."
                    : " Text tab note groups were imported with estimated beat labels, but graphic score pages and exact note timing are not verified.") +
                " If the music seems wrong, try available AI help or work with someone who can help correct it. Keep the original PDF for comparison.";
        }

        private static bool CanOfferLocalSheetReader(string path)
        {
            if (!SheetMusicRecognition.OfferedInRelease) return false;
            if (!String.Equals(Path.GetExtension(path), ".pdf", StringComparison.OrdinalIgnoreCase))
                return false;
            try { return new FileInfo(path).Length <= 50L * 1024L * 1024L; }
            catch (Exception) { return false; }
        }

        private void ShowLocalSheetMusicReader(string path)
        {
            if (!SheetMusicRecognition.OfferedInRelease)
            {
                AnnounceReaderStatus("Local printed-sheet recognition is unavailable in this release. Open a structured score with Ctrl+O, or choose optional AI repair for the original PDF or image.");
                return;
            }
            using (var sheet = new SheetMusicReaderForm())
            {
                if (!String.IsNullOrWhiteSpace(path))
                    sheet.Shown += async delegate { await sheet.LoadScoreAsync(path); };
                sheet.ShowDialog(this);
                if (!String.IsNullOrWhiteSpace(sheet.RemediationSourcePath)){
                    using(var repair=new RemediationForm(sheet.RemediationSourcePath,"Local recognition needs correction",mainChat.Connection,false,mainChat.SelectedModel,sheet.RemediationRecognizedPath,sheet.RemediationWarnings))
                        if(repair.ShowDialog(this)==DialogResult.OK&&!String.IsNullOrEmpty(repair.RepairedFilePath))OpenPath(repair.RepairedFilePath);
                }else if (!String.IsNullOrWhiteSpace(sheet.ReaderPdfPath)) OpenPath(sheet.ReaderPdfPath);
            }
        }

        private void OfferImportRecovery(string path, string problem, bool offerSheetMusic)
        {
            if (!Visible) return;
            using (var recovery = new ImportRecoveryForm(problem, offerSheetMusic))
            {
                if (recovery.ShowDialog(this) != DialogResult.OK) return;
                if (recovery.ChosenAction == "sheet") QueueLocalSheetMusicReader(path);
                else if (recovery.ChosenAction == "repair") ShowFileRemediation();
                else if (recovery.ChosenAction == "search")
                    ShowFindTabs(Path.GetFileNameWithoutExtension(path));
            }
        }

        private bool reopeningSavedReading;
        private string savedSourceExtension;
        private string savedOriginalScorePath;
        private void FinishOpenPath(string path, OpenResult result)
        {

            bool isPdf = String.Equals(Path.GetExtension(path), ".pdf", StringComparison.OrdinalIgnoreCase);
            if(result!=null && result.Error!=null && result.Error.StartsWith("MULTIPLE_PDF_GUITARS:"))
            {
                if(!Visible){lastImportProblem=AppLocale.Language=="it-IT"?"Questo PDF contiene due parti di chitarra. Aprilo per scegliere quale leggere.":result.Error;statusBox.Text=lastImportProblem;return;}
                DialogResult part=MessageBox.Show(this,
                    AppLocale.Language=="it-IT"
                        ? "Questo PDF contiene due parti di chitarra.\r\nSì: leggi la chitarra 1, sui pentagrammi di tablatura superiori.\r\nNo: leggi la chitarra 2, sui pentagrammi di tablatura inferiori.\r\nAnnulla: scegli un altro file.\r\nRiapri il PDF per cambiare parte."
                        : "This PDF has two guitar parts.\r\nYes: read guitar 1, upper tab staves.\r\nNo: read guitar 2, lower tab staves.\r\nCancel: choose another file.\r\nReopen the PDF to change parts.",
                    AppLocale.Language=="it-IT"?"Scegli una parte di chitarra del PDF":"Choose one PDF guitar part",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);
                if(part!=DialogResult.Cancel)FinishOpenPath(path,ReadFilePart(path,part==DialogResult.Yes?1:2));
                return;
            }
            if (result == null || !String.IsNullOrEmpty(result.Error))
            {
                string message = isPdf && AppLocale.Language=="it-IT"
                    ? "Impossibile leggere la musica dal PDF." : result == null ? "The file could not be read." : result.Error;
                if (isPdf) message += " " + PdfNoMusicGuidance(result);
                lastImportProblem = message;
                currentPath = path;
                statusBox.Text = String.Format(AppLocale.Text("reader.could.not.open",
                    "Could not open {0}. {1} Press Ctrl+R for explanations and choices."),
                    Path.GetFileName(path), message);
                OfferImportRecovery(path, statusBox.Text, isPdf && CanOfferLocalSheetReader(path));
                return;
            }
            if (isPdf && result.Chart != null && result.PdfAlternativeChart != null && Visible)
            {
                int numberPositions = result.Chart.Beats.Count(beat => beat.Beat == 1);
                BeatChart tab = result.PdfAlternativeChart;
                DialogResult choice = MessageBox.Show(this,
                    AppLocale.Language=="it-IT"
                        ? "Sono state trovate due letture diverse in questo PDF.\r\n\r\n" +
                          "Sì: leggi il prospetto numerico Nashville con le parole fornite (" + numberPositions +
                          " posizioni di accordi stampate). Ogni posizione usa un conteggio dedotto di quattro movimenti per l'esercitazione.\r\n\r\n" +
                          "No: leggi le posizioni selezionabili di corda e tasto (" + tab.Beats.Count + " su " +
                          tab.PdfReadPages + " di " + tab.PdfTotalPages +
                          " pagine PDF). La lettura potrebbe essere incompleta o errata; confrontala con il PDF.\r\n\r\n" +
                          "Annulla: mantieni la lettura precedente."
                        : "Two different readings were found in this PDF.\r\n\r\n" +
                          "Yes: Read the named Nashville number chart with supplied lyrics (" + numberPositions +
                          " printed chord positions). Each position uses an inferred four-beat practice count.\r\n\r\n" +
                          "No: Read selectable string/fret positions (" + tab.Beats.Count + " on " +
                          tab.PdfReadPages + " of " + tab.PdfTotalPages +
                          " PDF pages). This may be incomplete or mistaken; compare it with the PDF.\r\n\r\n" +
                          "Cancel: Keep the previous reading.",
                    AppLocale.Language=="it-IT"?"Scegli la lettura del PDF":"Choose PDF reading", MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (choice == DialogResult.Cancel)
                {
                    statusBox.Text = AppLocale.Language=="it-IT"
                        ? "Scelta della lettura PDF annullata. La lettura precedente non è cambiata."
                        : "PDF reading selection canceled. The previous reading is unchanged.";
                    return;
                }
                if (choice == DialogResult.No) result.Chart = tab;
            }
            lessonReferenceGeneration++;lessonReference=null;StopPracticeDrums();
            if (result.Chart != null)
            {
                ApplySavedCorrections(path, result.Chart);
                ApplyStoredChordOverlay(path, result.Chart);
                lastImportProblem = null;
                if (result.Saved == null && OfferPartChoiceAfterOpening(path, result.Chart))
                    return;
                reopeningSavedReading=result.Saved!=null;savedSourceExtension=result.Saved==null?null:result.Saved.SourceExtension;savedOriginalScorePath=result.Saved==null?path:!String.IsNullOrEmpty(result.Saved.SourcePath)?result.Saved.SourcePath:result.Saved.Workspace==null?null:result.Saved.Workspace.OriginalPath;
                DisplayBeatChart(result.Chart, path, false);
                if (result.Saved != null && result.Saved.NashvilleChoice > 0 &&
                    result.Saved.NashvilleChoice < NashvilleChoices().Length)
                {
                    nashvilleChoice = result.Saved.NashvilleChoice;
                    RebuildMeasureChoices(Math.Max(0, SelectedGlobalIndex()));
                }
                RestoreUserTuning(result.Saved);
                if(result.Saved!=null&&result.Saved.Workspace!=null)
                    RestoreWorkspace(result.Saved.Workspace,false);
                textRepairNotes=result.Saved==null?null:result.Saved.RepairNotes;
                SaveDescriptionAutomatically();
                ShowRepairNotesIfNeededOnOpen(path);
                return;
            }
            reopeningSavedReading=result.Saved!=null;savedSourceExtension=result.Saved==null?null:result.Saved.SourceExtension;savedOriginalScorePath=result.Saved==null?path:!String.IsNullOrEmpty(result.Saved.SourcePath)?result.Saved.SourcePath:result.Saved.Workspace==null?null:result.Saved.Workspace.OriginalPath;
            StopPlayback();
            beatChart = null;
            document = null;
            nashvilleChoice = 0;
            ResetUserTuning();
            RefreshMusicalPartSelector();
            visiblePositionIndexes.Clear();
            measureChoices.Clear();
            choiceIndexForPosition.Clear();
            selectedMeasureIndex = -1;
            ClearSavedReading();
            sourceBox.ReadOnly = false;
            sourceBox.AccessibleName = "Imported tab or chord chart text";
            sourceBox.AccessibleDescription = AppLocale.Language=="it-IT"
                ? "Testo estratto dal file, compresi i PDF. Premi Ctrl+Invio per rileggerlo."
                : "Text extracted from the file, including PDFs. Press Control Enter to read it again.";
            string embeddedRepairNotes;
            sourceBox.Text = InAppRemediation.SeparateTextRepairNotes(result.Text,out embeddedRepairNotes);
            sourceBox.Modified = false;
            tuningBox.Enabled = true;
            customTuningBox.Enabled = tuningBox.SelectedIndex == 3;
            eventList.AccessibleName = "Music beats and notes";
            eventList.AccessibleDescription = "Left and Right Arrow move through the tab. Up and Down Arrow inspect strings sounding together. Plain tab beat labels are estimates.";
            currentPath = path;
            Text = ReaderTitle + " - " + Path.GetFileName(path);
            introLabel.Text = "File loaded. Chord bars become a beat guide; six-string fret tab beat labels are estimated from spacing.";
            ParseText(true);
            textRepairNotes=String.IsNullOrWhiteSpace(embeddedRepairNotes) && result.Saved!=null
                ? result.Saved.RepairNotes : embeddedRepairNotes;
            if(result.Saved!=null && result.Saved.Tuning!=null && result.Saved.Tuning.Length==6){openMidiNotes=(int[])result.Saved.Tuning.Clone();RebuildMeasureChoices(0);}
            RestoreUserTuning(result.Saved);
            if(result.Saved!=null&&result.Saved.Workspace!=null)
                RestoreWorkspace(result.Saved.Workspace,false);
            string pdfNotice = null;
            if (isPdf)
            {
                if (PositionCount() == 0)
                {
                    string guidance = PdfNoMusicGuidance(result);
                    detailBox.Text = guidance;
                    statusBox.Text = guidance;
                    introLabel.Text = AppLocale.Language=="it-IT"
                        ? "Da questo PDF non sono state importate posizioni musicali verificate."
                        : "No verified music positions were imported from this PDF.";
                    lastImportProblem = guidance;
                    OfferImportRecovery(path, guidance, CanOfferLocalSheetReader(path));
                    return;
                }
                pdfNotice = PdfTextMusicGuidance(result,
                    beatChart != null && beatChart.TimingIsInferred);
                if (beatChart != null)
                    beatChart.ImportNotice = (beatChart.ImportNotice + " " + pdfNotice).Trim();
            }
            RestorePracticePosition();
            SaveDescriptionAutomatically();
            if (pdfNotice != null && !statusBox.Text.Contains(pdfNotice))
                statusBox.Text = (statusBox.Text + " " + pdfNotice).Trim();
            if (!String.IsNullOrWhiteSpace(textRepairNotes))
                statusBox.Text += AppLocale.Language=="it-IT"
                    ? " Lettura testuale riparata. Non ci sono parti selezionabili. Ctrl+T permette di scegliere uno spartito riproducibile."
                    : " Repaired text reading. No selectable parts. Ctrl+T lets you choose a playable score.";
            ShowRepairNotesIfNeededOnOpen(path);
        }

        private bool ConfirmDiscard()
        {
            return sourceBox==null || ConfirmReadingBeforeLeave();
        }

        private void CancelPendingOpen()
        {
            bool canceledTab = CancelWebTabImport();
            if (!loadingFile && !canceledTab) return;
            openGeneration++;
            loadingFile = false;
        }

        private static bool IsGuitarProPath(string path)
        {
            string extension = Path.GetExtension(path).ToLowerInvariant();
            return extension == ".gp3" || extension == ".gp4" ||
                   extension == ".gp5" || extension == ".gpx" ||
                   extension == ".gp";
        }

        private void ReadTextAndSave()
        {
            if (!PrepareHarmonicaTabFromTextIfNeeded()) return;
            bool alreadyShowingChart = beatChart != null;
            ParseText(true);

            if (!alreadyShowingChart) SaveDescriptionAutomatically();
        }

        private void ParseText(bool focusEvents)
        {
            if (loadingFile) CancelPendingOpen();
            if (beatChart != null)
            {
                if (focusEvents) FocusScore();
                statusBox.Text = "The chord guide is loaded. Use Up and Down Arrow to move by beat.";
                return;
            }
            StopPlayback();
            if (HarmonicaTabLoader.IsHarmonicaTab(sourceBox.Text))
            {
                BeatChart harmonica;
                string harmonicaReason;
                if (HarmonicaTabLoader.TryParse(sourceBox.Text, out harmonica, out harmonicaReason))
                {
                    lastImportProblem = null;
                    DisplayBeatChart(harmonica, currentPath, false);
                    return;
                }
                lastImportProblem = harmonicaReason;
                detailBox.Text = harmonicaReason;
                statusBox.Text = "Harmonica tab could not be played. " + harmonicaReason;
                if (Visible) MessageBox.Show(this, harmonicaReason, "Read harmonica tab", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FocusMusicSource();
                return;
            }
            // Chord labels often appear above six-string picking staves. Read
            // those staves first so a mixed page opens at its actual notes.
            TabDocument printedTab = null;
            bool pdfText = String.Equals(Path.GetExtension(currentPath), ".pdf", StringComparison.OrdinalIgnoreCase) ||
                           String.Equals(savedSourceExtension, ".pdf", StringComparison.OrdinalIgnoreCase);
            try { printedTab = pdfText ? TabParser.ParsePdfText(sourceBox.Text) : TabParser.Parse(sourceBox.Text); }
            catch (FormatException) { /* The normal tab error path reports this below. */ }
            bool hasPrintedTab = printedTab != null && printedTab.TabBlockCount > 0 &&
                                 printedTab.Events.Count > 0;
            BeatChart parsedChart = null;
            string chordReason = String.Empty;
            if (!hasPrintedTab && ChordFileLoader.TryParse(sourceBox.Text, out parsedChart, out chordReason))
            {
                ApplySavedCorrections(currentPath, parsedChart);
                lastImportProblem = null;
                DisplayBeatChart(parsedChart, currentPath, false);
                return;
            }
            int[] notes;
            string error;
            if (document == null) PreparePrintedTextTuning(sourceBox.Text);
            if (!TryGetTuning(out notes, out error))
            {
                if (Visible) MessageBox.Show(this, error, "Custom tuning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                customTuningBox.Focus();
                return;
            }
            openMidiNotes = notes;
            try
            {
                document = printedTab ?? (pdfText ? TabParser.ParsePdfText(sourceBox.Text) : TabParser.Parse(sourceBox.Text));
                string correctionNotice;
                ReadingCorrections.Apply(currentPath, document, out correctionNotice);
                RefreshEventNames();
                if (document.Events.Count == 0)
                {
                    if (String.Equals(Path.GetExtension(currentPath), ".txt", StringComparison.OrdinalIgnoreCase) &&
                        !String.IsNullOrWhiteSpace(sourceBox.Text))
                    {
                        lastImportProblem = null;
                        sourceBox.ReadOnly = true;
                        sourceBox.AccessibleName = "Text only, read only";
                        var numberLines = SuppliedTextChart.Read(sourceBox.Text);
                        if (numberLines.Count > 0)
                        {
                            sourceBox.AccessibleDescription = "Read the complete supplied chart with a screen reader or Braille display. Ctrl+1 returns to this text. Ctrl+Alt+Y reads the current source line's Nashville numbers and lyrics. No musical bar or beat timing was verified.";
                            introLabel.Text = "Supplied Nashville numbers and lyrics loaded as text. Ctrl+1 reads the chart; Ctrl+Alt+Y reads one source line.";
                            eventList.AccessibleDescription = "This text chart has printed number chords and lyrics, but no verified musical measures or beats.";
                            detailBox.Text = "Supplied Nashville numbers and lyrics are available by source line. No musical bar or beat timing was verified.";
                            statusBox.Text = String.Format(AppLocale.Text("reader.text.chart.loaded",
                "Text chart loaded with {0} number-and-lyric lines. Ctrl+1 reads the chart; Ctrl+Alt+Y reads the selected source line. No musical bar or beat timing was verified."), numberLines.Count);
                        }
                        else
                        {
                            sourceBox.AccessibleDescription = "Read the complete file with a screen reader or Braille display. Ctrl+1 returns to this text. No music positions were found.";
                            introLabel.Text = "Text file loaded for reading. Ctrl+1 returns to the complete text.";
                            eventList.AccessibleDescription = "This text file has no chord, fret, or measure positions.";
                            detailBox.Text = "Text loaded for reading. No chord, fret, or measure positions were found.";
                            statusBox.Text = "Text loaded for reading. No chord, fret, or measure positions were found. Ctrl+1 reads the complete text.";
                        }
                        FocusMusicSource();
                        return;
                    }
                    detailBox.Text = "No compatible chord-bar chart or six-string tab was found. " + chordReason + " " +
                                     "Use bars such as | F | G | or six lines such as e|--0--|, B|--1--|, G|--0--|, D|--2--|, A|--3--|, E|-----|.";
                    if(String.Equals(Path.GetExtension(currentPath),".pdf",StringComparison.OrdinalIgnoreCase))detailBox.Text=AppLocale.Language=="it-IT"
                        ?"Questo PDF potrebbe contenere tablatura o notazione, ma il lettore non è riuscito a recuperare posizioni affidabili di corda e tasto né un prospetto di accordi. Il solo testo estratto non costituisce un'importazione musicale riuscita. Usa Aiuto > Segnala un problema (Ctrl+Shift+B) oppure prova una versione Guitar Pro o MusicXML."
                        :"This PDF may contain real tablature or notation, but the reader could not recover reliable string/fret positions or a chord chart. Extracted text alone is not a successful music import. Use Help > Report a bug (Ctrl+Shift+B), or try a Guitar Pro/MusicXML version.";
                    lastImportProblem = detailBox.Text;
                    statusBox.Text = "No playable reading was imported. Ctrl+Shift+B reports the problem; F2 finds another version; Ctrl+1 reviews the extracted text.";
                    if (Visible && !String.Equals(Path.GetExtension(currentPath), ".pdf", StringComparison.OrdinalIgnoreCase))
                        MessageBox.Show(this, detailBox.Text, "No tablature found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FocusMusicSource();
                    return;
                }
                if (focusEvents)
                {
                    FocusScore();
                }
                string tabName = !String.IsNullOrWhiteSpace(currentPath)
                    ? Path.GetFileNameWithoutExtension(currentPath)
                    : document.Title == "Untitled tablature" ? "Pasted tab" : document.Title;
                Text = tabName + " - " + (AppLocale.Language == "it-IT" ? "Lettore SpeakTab" : ReaderTitle);
                lastImportProblem = null;
                statusBox.Text = AppLocale.Language == "it-IT"
                    ? tabName + " pronto. " + document.Events.Count + " gruppi di note in tablatura in " +
                        document.MeasureCount + " battute. Freccia sinistra e destra scorrono le battute. " +
                        "Le etichette dei movimenti sono stimate dalla spaziatura del testo, non dal ritmo scritto."
                    : tabName + " is ready. " + document.Events.Count + " tab note groups in " + document.MeasureCount + " measures. Use Left and Right Arrow to continue through all measures. Beat labels are estimated from text spacing, not written timing.";
                if (textTuningNotice.Length > 0) statusBox.Text += " " + textTuningNotice;
                if (!String.IsNullOrWhiteSpace(correctionNotice))
                    statusBox.Text += " " + correctionNotice;
            }
            catch (Exception ex)
            {
                lastImportProblem = "Could not read the tab text. " + ex.Message;
                statusBox.Text = lastImportProblem + " Press Ctrl+R for explanations and choices.";
                if (Visible && !String.Equals(Path.GetExtension(currentPath), ".pdf", StringComparison.OrdinalIgnoreCase))
                    MessageBox.Show(this, statusBox.Text, "Read tab", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshEventNames()
        {
            if (document == null) return;
            int selected = SelectedGlobalIndex();
            RebuildMeasureChoices(selected);
        }

        private string EventSummary(TabEvent tabEvent)
        {
            string corrected = ReadingCorrections.CorrectedTabSummary(tabEvent);
            if (!String.IsNullOrWhiteSpace(corrected)) return corrected;
            if (tabEvent.IsRest) return tabEvent.SpokenText;
            StringBuilder text = new StringBuilder();
            text.Append((tabEvent.SpokenText.Length > 0 ? tabEvent.SpokenText : tabEvent.Description).TrimEnd('.', ' '));
            text.Append(". Notes: ");
            bool hasNote = false;
            for (int i = 0; i < 6; i++)
            {
                if (tabEvent.Frets[i] < 0) continue;
                if (hasNote) text.Append(", ");
                int pitch = openMidiNotes[i] + tabEvent.Frets[i];
                text.Append(ReadingStringPitch(pitch));
                hasNote = true;
            }
            if (!hasNote) text.Append("muted or percussive sound");
            return text.ToString();
        }

        private string DescribeEvent(TabEvent tabEvent)
        {
            string corrected = ReadingCorrections.CorrectedTabDetail(tabEvent);
            if (!String.IsNullOrWhiteSpace(corrected)) return corrected;
            return EventSummary(tabEvent);
        }

        private void ShowFindMusicalMarkDialog()
        {
            if (beatChart == null || beatChart.Beats.Count == 0)
            {
                MessageBox.Show(this, "Open a structured score first.", "Find a marking",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string[] kinds = { "Bends", "Slides", "Trills", "Vibrato", "Dynamics" };
            int selected = -1;
            using (var dialog = new EscapeDialog {
                Text = "Find a marking", AccessibleName = "Find a marking",
                StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(380, 310),
                FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false,
                ShowInTaskbar = false
            })
            {
                var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12),
                    ColumnCount = 1, RowCount = 3 };
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.Controls.Add(NewInlineLabel("Marking and direction"), 0, 0);
                var choices = new ListBox { Dock = DockStyle.Fill, AccessibleName = "Marking and direction" };
                foreach (string kind in kinds)
                {
                    string singular = kind == "Dynamics" ? "dynamic" : kind == "Vibrato" ? "vibrato" :
                        kind.Substring(0, kind.Length - 1).ToLowerInvariant();
                    choices.Items.Add("Next " + singular);
                    choices.Items.Add("Previous " + singular);
                }
                choices.SelectedIndex = 0;
                layout.Controls.Add(choices, 0, 1);
                var buttons = new FlowLayoutPanel { AutoSize = true };
                var find = new Button { Text = "&Find", AutoSize = true, DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Cancel", AutoSize = true,
                    DialogResult = DialogResult.Cancel };
                buttons.Controls.Add(find);
                buttons.Controls.Add(cancel);
                layout.Controls.Add(buttons, 0, 2);
                dialog.Controls.Add(layout);
                dialog.AcceptButton = find;
                dialog.CancelButton = cancel;
                dialog.Shown += delegate { choices.Focus(); };
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                selected = choices.SelectedIndex;
            }
            if (selected >= 0) FindMusicalMark(kinds[selected / 2], selected % 2 == 0 ? 1 : -1);
        }

        private void FindMusicalMark(string kind,int direction)
        {
            if(beatChart==null || beatChart.Beats.Count==0){MessageBox.Show(this,"Open a structured score first.","Find musical markings");return;}
            string pattern=kind=="Bends"?@"\bbend(s)?\b":kind=="Slides"?@"\b(slide|glissando)\b":kind=="Trills"?@"\btrill\b":kind=="Vibrato"?@"\bvibrato\b":@"\b(dynamics?|crescendo|diminuendo|decrescendo|forte|piano dynamic)\b";
            int count=beatChart.Beats.Count, start=Math.Max(0,SelectedGlobalIndex());
            for(int j=1;j<=count;j++){
                int pos=(start+count+direction*j)%count;var b=beatChart.Beats[pos];
                string context=b.NotationContext??"";
                if(kind=="Dynamics")
                    context=String.Join("; ",context.Split(';').Where(item=>!item.TrimStart().StartsWith("last written dynamic ",StringComparison.OrdinalIgnoreCase)));
                string text=(b.Detail??"")+" "+(b.WrittenSourceNotes??"")+" "+context;int next=text.IndexOf(" Next change:",StringComparison.OrdinalIgnoreCase);if(next>=0)text=text.Substring(0,next);
                if(System.Text.RegularExpressions.Regex.IsMatch(text,pattern,System.Text.RegularExpressions.RegexOptions.IgnoreCase)){GoToGlobalPosition(pos,true);return;}
            }
            MessageBox.Show(this,"No "+kind.ToLowerInvariant()+" found in this part.","Find musical markings");
        }
        private void ShowMeasureJump()
        {
            if (!HasReading())
            {
                AnnounceReaderStatus("Open a reading before jumping to a measure.");
                return;
            }

            int target = -1;
            using (var dialog = new EscapeDialog {
                Text = "Go to measure", AccessibleName = "Go to measure",
                StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(360, 115),
                FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false,
                ShowInTaskbar = false
            })
            {
                var layout = new FlowLayoutPanel {
                    Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
                    Padding = new Padding(12)
                };
                layout.Controls.Add(NewInlineLabel("Measure number"));
                var number = new TextBox { Width = 100, AccessibleName = "Measure number" };
                layout.Controls.Add(number);
                var buttons = new FlowLayoutPanel { AutoSize = true };
                var go = new Button { Text = "Go", AutoSize = true };
                var cancel = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
                buttons.Controls.Add(go);
                buttons.Controls.Add(cancel);
                layout.Controls.Add(buttons);
                dialog.Controls.Add(layout);
                dialog.AcceptButton = go;
                dialog.CancelButton = cancel;
                dialog.Shown += delegate { number.Focus(); };
                go.Click += delegate
                {
                    int value;
                    if (Int32.TryParse(number.Text, out value) && value > 0)
                    {
                        var measure = measureChoices.FirstOrDefault(choice => choice.Number >= value);
                        if (measure != null)
                        {
                            target = measure.PositionIndexes[0];
                            dialog.DialogResult = DialogResult.OK;
                            return;
                        }
                    }
                    MessageBox.Show(dialog, "Enter a measure number from 1 to " + measureChoices.Max(choice => choice.Number) + ".",
                        dialog.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    number.Focus();
                    number.SelectAll();
                };
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
            }
            GoToGlobalPosition(target, true);
        }

        private int FindChordChange(int selected, int direction)
        {
            if (beatChart != null)
            {
                int start = selected < 0 ? (direction > 0 ? -1 : beatChart.Beats.Count) : selected;
                string currentChord = String.Empty;
                if (IsAudioChordGuide())
                {
                    // Alt+Left/Right follows named harmonic changes across uncertain passages.
                    for (int i = Math.Min(start, beatChart.Beats.Count - 1); i >= 0 && currentChord.Length == 0; i--)
                        currentChord = AudioChordAnalyzer.RoutineLabel(beatChart.Beats[i].ChordName);
                    for (int i = start + direction; i >= 0 && i < beatChart.Beats.Count; i += direction)
                    {
                        string change = AudioChordAnalyzer.RoutineChordAt(beatChart, i);
                        if (change.Length > 0 && !String.Equals(change, currentChord, StringComparison.OrdinalIgnoreCase))
                            return i;
                    }
                    return -1;
                }
                for (int i = Math.Min(start, beatChart.Beats.Count - 1); i >= 0; i--)
                {
                    BeatStep beat = beatChart.Beats[i];
                    currentChord = !String.IsNullOrWhiteSpace(beat.ChordName) ? beat.ChordName : beat.InferredChordName;
                    if (!String.IsNullOrWhiteSpace(currentChord)) break;
                }
                for (int i = start + direction; i >= 0 && i < beatChart.Beats.Count; i += direction)
                {
                    BeatStep beat = beatChart.Beats[i];
                    if (!beat.IsChange && !beat.IsInferredChange) continue;
                    string candidate = !String.IsNullOrWhiteSpace(beat.ChordName) ? beat.ChordName : beat.InferredChordName;
                    if (String.IsNullOrWhiteSpace(candidate)) continue;
                    if (String.Equals(candidate, currentChord, StringComparison.OrdinalIgnoreCase)) continue;
                    if (direction > 0) return i;
                    int beginning = i;
                    for (int prior = i - 1; prior >= 0; prior--)
                    {
                        BeatStep earlier = beatChart.Beats[prior];
                        string earlierChord = !String.IsNullOrWhiteSpace(earlier.ChordName)
                            ? earlier.ChordName : earlier.InferredChordName;
                        if (String.IsNullOrWhiteSpace(earlierChord)) continue;
                        if (!String.Equals(earlierChord, candidate, StringComparison.OrdinalIgnoreCase)) break;
                        beginning = prior;
                    }
                    return beginning;
                }
                return -1;
            }
            if (document == null || measureChoices.Count == 0) return -1;
            int choice = selected >= 0 && selected < choiceIndexForPosition.Count
                ? choiceIndexForPosition[selected] : (direction > 0 ? -1 : measureChoices.Count);
            string current = choice >= 0 && choice < measureChoices.Count ? measureChoices[choice].InferredChord : "";
            for (int i = choice + direction; i >= 0 && i < measureChoices.Count; i += direction)
            {
                string candidate = measureChoices[i].InferredChord;
                if (!String.IsNullOrWhiteSpace(candidate) &&
                    !String.Equals(candidate, current, StringComparison.OrdinalIgnoreCase))
                {
                    if (direction > 0) return measureChoices[i].PositionIndexes[0];
                    int beginning = i;
                    for (int prior = i - 1; prior >= 0; prior--)
                    {
                        string earlier = measureChoices[prior].InferredChord;
                        if (String.IsNullOrWhiteSpace(earlier)) continue;
                        if (!String.Equals(earlier, candidate, StringComparison.OrdinalIgnoreCase)) break;
                        beginning = prior;
                    }
                    return measureChoices[beginning].PositionIndexes[0];
                }
            }
            return -1;
        }

        private void EnterChordChange(int position, bool focusPositions)
        {
            enteringChordChange = true;
            try { GoToGlobalPosition(position, focusPositions); }
            finally { enteringChordChange = false; }
        }

        private void GoToChordChange(int direction)
        {
            int target = FindChordChange(SelectedGlobalIndex(), direction);
            if (target >= 0)
            {
                EnterChordChange(target,true);
                return;
            }
            FocusScore();
            string boundary = direction > 0 ? "No later written or inferred chord change." : "No earlier written or inferred chord change.";
            statusBox.Text = boundary;
            MessageBox.Show(this, boundary, "Chord changes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ApplyPlaybackVolume()
        {
            int effective = playbackMuted ? 0 : playbackVolume;
            lock (readerPlaybackGate)
            {
                if (readerPlaybackOutput != null) readerPlaybackOutput.SetOutputVolume(effective);
            }
        }

        private void ChangePlaybackVolume(int delta)
        {
            int next = Math.Max(0, Math.Min(100, playbackVolume + delta));
            playbackVolume = next;
            if (playbackMuted && delta > 0 && next > 0) playbackMuted = false;
            ApplyPlaybackVolume();
            if (playbackMuted)
                AnnounceLiveMessage(AppLocale.Text("playback.volume.muted", "Playback muted."));
            else
                AnnounceLiveMessage(String.Format(AppLocale.Text("playback.volume.changed", "Volume {0} percent."), playbackVolume));
        }

        private void TogglePlaybackMute()
        {
            playbackMuted = !playbackMuted;
            ApplyPlaybackVolume();
            if (playbackMuted)
                AnnounceLiveMessage(AppLocale.Text("playback.volume.muted", "Playback muted."));
            else
                AnnounceLiveMessage(String.Format(AppLocale.Text("playback.volume.unmuted", "Playback unmuted. Volume {0} percent."), playbackVolume));
        }

        private void ReportPlaybackVolume()
        {
            if (playbackMuted)
                AnnounceLiveMessage(AppLocale.Text("playback.volume.muted", "Playback muted."));
            else
                AnnounceLiveMessage(String.Format(AppLocale.Text("playback.volume.level", "Playback volume: {0} percent."), playbackVolume));
        }

        private string ChangePlaybackSpeed(int requestedPercent)
        {
            if (IsAudioSourceReading())
            {
                string notice = AppLocale.Text("audio.analysis.play.original.speed", "The recording plays at its original speed.");
                AnnounceReaderStatus(notice);
                return notice;
            }
            bool wasGradual=gradualSpeed.Enabled;gradualSpeed.Disable();gradualSpeedNotice="";
            int next = Math.Max(25, Math.Min(200, requestedPercent));
            bool changed = next != playbackSpeed;
            bool playing = playbackPlan != null || playbackPending != null;
            playbackSpeed = next;
            if (changed)
            {
                SavePracticePosition();
                if (playing)
                {
                    if (playingPartMix) PlayCheckedParts(true);
                    else PlayFromSelection();
                }
            }
            string message = "Playback speed " + playbackSpeed + " percent.";
            if (changed && playing) message += loopEnabled ? " Playback restarts at the loop start." : " Playback restarts from the beginning.";
            if (!changed && requestedPercent < 25) message += " Already at the slowest speed.";
            if (!changed && requestedPercent > 200) message += " Already at the fastest speed.";
            if(wasGradual)message+=" Automatic playback speed increases turned off by manual speed change.";
            AnnounceReaderStatus(message);
            return message;
        }

        private bool ShowPlaybackSettings(bool chooseSound)
        {
            using(var settings=new PlaybackSettingsForm(playbackSpeed,practiceBpm,practiceStrum,beatChart,CurrentPlaybackQuarter(),enhancedGuitarSound))
            {
                if(chooseSound)settings.Shown+=delegate{settings.FocusInstrumentSound();};
                if(settings.ShowDialog(this)!=DialogResult.OK)return false;
                StopPlayback();gradualSpeed.Disable();playbackSpeed=settings.Speed;practiceBpm=settings.Bpm;practiceStrum=settings.Strum;
                enhancedGuitarSound=settings.EnhancedSound;audio.EnhancedGuitarSound=enhancedGuitarSound;
                ApplyInstrumentSound(settings.InstrumentSound);
                return true;
            }
        }
        private void ApplyInstrumentSound(string choice)
        {
            if(beatChart==null)return;
            if(!String.IsNullOrEmpty(choice)&&Array.IndexOf(PlaybackSoundSettings.Choices,choice)<0)throw new ArgumentException("Choose an available instrument sound.");
            beatChart.PlaybackSound=choice??String.Empty;
            statusBox.Text="Playback sound: "+(String.IsNullOrEmpty(choice)?"Automatic (use the score instrument)":choice)+". Ctrl+S saves this choice with the reading.";
            FocusScore();
        }

        private bool IsAudioChordGuide()
        {
            return beatChart != null && (!String.IsNullOrWhiteSpace(beatChart.AudioSourcePath) ||
                (beatChart.AudioChordCues != null && beatChart.AudioChordCues.Count > 0));
        }

        // Existing saved guides called an unidentified span "No chord". Such a span
        // can contain speech or music, so do not describe it as a written rest.
        private string AudioHarmonyLabel(string chord, int beatIndex = -1)
        {
            string name = (chord ?? String.Empty).Trim();
            bool italian = AppLocale.Language == "it-IT";
            switch (name)
            {
                case "":
                case "N":
                case "X":
                case "No chord":
                case "Nessun accordo":
                case "No chord identified":
                case "Nessun accordo identificato":
                    return italian ? "Nessun accordo identificato" : "No chord identified";
                case "Chord unclear":
                case "Accordo non identificato":
                    return italian ? "Accordo non identificato" : "Chord unclear";
                default:
                    return beatIndex < 0 ? name : name + NashvilleForChord(beatIndex, name);
            }
        }

        private string AudioBeatHarmony(int index)
        {
            return AudioHarmonyLabel(beatChart.Beats[index].ChordName, index);
        }

        private string AudioChangedHarmony(int index)
        {
            string change = AudioChordAnalyzer.RoutineChordAt(beatChart, index);
            return String.IsNullOrEmpty(change) ? String.Empty : AudioHarmonyLabel(change, index);
        }

        private string AudioBeatDescription(int index)
        {
            BeatStep step = beatChart.Beats[index];
            bool italian = AppLocale.Language == "it-IT";
            string heading = italian ? "Battuta " + step.Bar + ", movimento " + step.Beat :
                "Measure " + step.Bar + ", beat " + step.Beat;
            string text = heading + ".";
            string change = AudioChangedHarmony(index);
            if (change.Length > 0) text += "\r\n" + change + ".";
            string lyric = AudioChordAnalyzer.RoutineLyricsAt(beatChart, index);
            if (!String.IsNullOrWhiteSpace(lyric))
                text += "\r\n" + (italian ? "Testo cantato: " : "Lyrics: ") + lyric;
            return text;
        }

        // Cues are sorted by their start time in the original recording.
        // End is exclusive, so adjacent lines change at their shared boundary.
        private static T ActiveAudioCue<T>(IList<T> cues, double seconds,
            Func<T, double> start, Func<T, double> end) where T : class
        {
            if (cues == null) return null;
            int low = 0, high = cues.Count;
            while (low < high)
            {
                int middle = low + (high - low) / 2;
                if (start(cues[middle]) <= seconds) low = middle + 1;
                else high = middle;
            }
            return low > 0 && seconds < end(cues[low - 1]) ? cues[low - 1] : null;
        }

        private void UpdateAudioPlaybackCue(double sourceSeconds)
        {
            if (quietPlaybackAnnouncements) return;
            AudioChordSegment chord = ActiveAudioCue(beatChart.AudioChordCues, sourceSeconds, c => c.Start, c => c.End);
            AudioLyricCue lyric = ActiveAudioCue(beatChart.AudioLyricCues, sourceSeconds, c => c.Start, c => c.End);
            string harmony = AudioChordAnalyzer.RoutineLabel(chord == null ? null : chord.Chord);
            bool lyricChanged = !Object.ReferenceEquals(lyric, lastAudioPlaybackLyric);
            bool spanChanged = !String.Equals(harmony, lastAudioPlaybackChord, StringComparison.OrdinalIgnoreCase);
            if (!spanChanged && !lyricChanged) return;
            bool announceChord = harmony.Length > 0 &&
                !String.Equals(harmony, lastNamedAudioPlaybackChord, StringComparison.OrdinalIgnoreCase);
            if (announceChord) lastNamedAudioPlaybackChord = harmony;
            lastAudioPlaybackChord = harmony;
            lastAudioPlaybackLyric = lyric;

            string text = announceChord ? harmony : String.Empty;
            if (lyricChanged && lyric != null && !String.IsNullOrWhiteSpace(lyric.Text))
                text += (text.Length == 0 ? "" : ". ") +
                    (AppLocale.Language == "it-IT" ? "Testo cantato: " : "Lyrics: ") + lyric.Text.Trim();
            if (text.Length == 0)
                text = AppLocale.Language == "it-IT" ? "Riproduzione in corso." : "Playback in progress.";
            ((ReaderStatusBox)statusBox).BeginLiveCues();
            statusBox.Text = text;
            statusBox.AccessibleName = text;
            // A focused native score row already speaks its changes when Follow
            // playback moves the selection. Other focus locations use the live cue.
            if (announceChord && !(followPlayback && eventList.ContainsFocus) && !statusBox.ContainsFocus &&
                liveChordRegion != null) liveChordRegion.Announce(harmony);
        }

        private bool IsAudioSourceReading()
        {
            return beatChart != null && !String.IsNullOrWhiteSpace(beatChart.AudioSourcePath) &&
                beatChart.AudioChordCues != null && beatChart.AudioChordCues.Count > 0;
        }

        // The reading cursor belongs to navigation and practice notes. Only an
        // enabled loop supplies a start and end for a new transport session.
        private void PlaybackRange(out int start, out int endExclusive)
        {
            start = loopEnabled ? loopStart : 0;
            endExclusive = loopEnabled ? loopEnd + 1 : -1;
        }

        private async void PlayAudioSource(bool continuingLoop = false)
        {
            StopPracticeDrums();
            if (loadingFile) return;
            string path = beatChart == null ? null : beatChart.AudioSourcePath;
            if (String.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                AnnounceReaderStatus(String.Format(AppLocale.Text("audio.analysis.source.missing",
                    "The original audio file could not be found: {0}"), path ?? ""));
                return;
            }
            var chart = beatChart;
            int selected, end;
            PlaybackRange(out selected, out end);
            // A repeating loop can reuse its decoded recording until the user stops.
            AudioPcmData pcm = Object.ReferenceEquals(activeAudioChart, chart) ? activeAudioPcm : null;
            StopPlaybackCore(false, false);
            var pending = new System.Threading.CancellationTokenSource();
            playbackPending = pending;
            try
            {
                if (pcm == null)
                {
                    statusBox.Text = AppLocale.Text("audio.analysis.preparing", "Preparing audio playback...");
                    pcm = await Task.Run(() => AudioFileDecoder.LoadPcm16(path, pending.Token), pending.Token);
                }
                pending.Token.ThrowIfCancellationRequested();
                GuitarPlaybackPlan plan = pcm.PlanReading(chart, selected, end);
                plan.Notice = AppLocale.Text("audio.analysis.playing.notice",
                    "Original audio playback with chord announcements. Ctrl+P pauses or resumes. Ctrl+Shift+P stops.");
                activeAudioChart = chart;
                activeAudioPcm = pcm;
                if (!continuingLoop)
                {
                    lastAudioPlaybackChord = lastNamedAudioPlaybackChord = null;
                    lastAudioPlaybackLyric = null;
                }
                await Task.Run(() => StreamReaderPlayback(plan, pending, "", (ushort)pcm.Channels,
                    pcm.Blocks(plan), (uint)pcm.SampleRate), pending.Token);
            }
            catch (OperationCanceledException) { }
            catch (Exception error)
            {
                if (!IsDisposed && Object.ReferenceEquals(playbackPending, pending))
                {
                    StopPlaybackCore(false, false);
                    ShowPlaybackError(String.Format(AppLocale.Text("audio.analysis.play.error",
                        "Could not play the audio: {0}"), error.GetBaseException().Message));
                }
            }
            finally
            {
                if (Object.ReferenceEquals(playbackPending, pending)) playbackPending = null;
                pending.Dispose();
            }
        }

        private async void PlayFromSelection()
        {
            if (IsAudioSourceReading()) { PlayAudioSource(); return; }
            StopPracticeDrums();
            if(PositionCount()==0) { statusBox.Text="Open a chart before playing.";return; }
            if (loadingFile) return;
            string speedNotice=gradualSpeedNotice;gradualSpeedNotice="";
            StopPlaybackCore(false);
            if(beatChart!=null&&beatChart.Beats.Count>0&&beatChart.Beats.TrueForAll(b=>b.PlaybackNotes.Count==0&&(b.Frets==null||Array.TrueForAll(b.Frets,f=>f<0))))
            {statusBox.Text="This part contains only rests or no playable pitches. Choose a part with notes using Ctrl+T.";FocusScore();return;}
            bool useMidiSound = readerSoundFontPath.Length > 0 || (beatChart != null && beatChart.IsMidiImport);
            bool pianoScore = !useMidiSound && beatChart != null && PlaybackSoundSettings.Instrument(beatChart) == "Piano/keyboard";
            bool guitarScore = !useMidiSound && (beatChart == null || PlaybackSoundSettings.Instrument(beatChart) == "Guitar");
            var pending=new System.Threading.CancellationTokenSource();playbackPending=pending;
            try
            {
                int selected, end;
                PlaybackRange(out selected, out end);
                int speed = playbackSpeed, bpm = practiceBpm;
                bool countIn = countInEnabled, strum = practiceStrum;
                var reading = beatChart;
                var tab = document;
                var tuning = openMidiNotes;
                string midiPath = reading != null && reading.IsMidiImport && reading.SelectedPartIndex != 0
                    ? PlaybackPartsSource() : null;
                statusBox.Text = pianoScore ? "Preparing piano playback. Escape cancels." :
                    guitarScore ? "Preparing acoustic guitar playback. Escape cancels." :
                    "Preparing music playback. Escape cancels.";
                bool useEnhancedGuitar = enhancedGuitarSound && guitarScore;
                var bank = await SelectedSoundFont();
                pending.Token.ThrowIfCancellationRequested();
                bool originalGuitar = originalAcousticGuitar;
                bool automaticNylon = readerSoundFontPreference.Length == 0 ||
                    readerSoundFontPreference == BuiltInSoundFontPreference;
                await Task.Run(() =>
                {
                    var chart = reading;
                    GuitarPlaybackPlan preparedPlan;
                    if (midiPath != null)
                    {
                        string error;
                        if (!MidiScoreLoader.TryImport(midiPath, out chart, out error))
                            throw new InvalidOperationException(error);
                        if (!chart.AvailablePartNames.SequenceEqual(reading.AvailablePartNames))
                            throw new InvalidOperationException("The MIDI file changed. Reopen it before playing.");
                        preparedPlan = ScorePartMix.PlanMidi(reading, chart, selected, end, speed / 100.0, bpm);
                    }
                    else
                    {
                        preparedPlan = GuitarPlayback.PlanReading(chart, tab, tuning, selected, speed / 100.0, bpm, strum, end);
                        if (chart != null && chart.IsMidiImport && chart.SelectedPartIndex == 0)
                            preparedPlan.Notice = "Playing all MIDI parts.";
                    }
                    if (countIn) AddCountIn(preparedPlan, bpm, speed);
                    if (chart != null && chart.IsMidiImport)
                    {
                        StreamReaderPlayback(preparedPlan, pending, speedNotice, 2,
                            MultiInstrumentPlayback.PcmBlocks(preparedPlan, chart, pending.Token, bank, true, true));
                        return;
                    }
                    var instrument = chart ?? new BeatChart { SourceInstrumentName = "Acoustic guitar" };
                    bool useOriginal = MultiInstrumentPlayback.UseOriginalGuitarSamples(chart, originalGuitar, bank != null);
                    bool useNylon = MultiInstrumentPlayback.UseRecordedNylonSamples(chart, automaticNylon);
                    if (!useOriginal && !useNylon && !useEnhancedGuitar)
                    {
                        StreamReaderPlayback(preparedPlan, pending, speedNotice, 2,
                            MultiInstrumentPlayback.PcmBlocks(preparedPlan, instrument, pending.Token, bank, true, true));
                        return;
                    }
                    byte[] wave = RenderReaderPlayback(preparedPlan, chart, bank, useEnhancedGuitar,
                        pending.Token, originalGuitar: originalGuitar, automaticNylon: automaticNylon);
                    ushort channels = BitConverter.ToUInt16(wave, 22);
                    StreamReaderPlayback(preparedPlan, pending, speedNotice, channels, WavePcmBlocks(wave, channels));
                }, pending.Token);
            }
            catch(OperationCanceledException) { }
            catch(Exception ex) { if(!IsDisposed && Object.ReferenceEquals(playbackPending,pending)) { StopPlaybackCore(false,false); ShowPlaybackError("Could not play: "+ex.Message); } }
            finally { if(Object.ReferenceEquals(playbackPending,pending))playbackPending=null;pending.Dispose(); }
        }

        private void StartReaderPlayback(GuitarPlaybackPlan plan, string speedNotice)
        {
            playbackPlan = plan;
            nextPlayIndex = 0;
            playbackClock.Restart();
            if (readerPlaybackPaused) playbackClock.Stop();
            else playTimer.Start();
            if (IsLessonFile) { lessonPlayed = true; lessonStopped = false; }
            if (readerPlaybackPaused) return;
            if (IsAudioSourceReading())
            {
                statusBox.Text = plan.Notice;
                if (speedNotice.Length > 0 && !quietPlaybackAnnouncements)
                    AnnounceReaderStatus(speedNotice + " " + plan.Notice);
                return;
            }
            statusBox.Text = "Playback speed " + playbackSpeed + " percent. " + plan.Notice +
                " Ctrl+P pauses or resumes. Ctrl+Shift+P stops.";
            if (speedNotice.Length > 0 && !quietPlaybackAnnouncements)
                AnnounceReaderStatus(speedNotice + " " + plan.Notice + " Ctrl+Shift+P stops playback.");
        }

        internal static IEnumerable<byte[]> WavePcmBlocks(byte[] wave, ushort channels)
        {
            int blockSize = GuitarPlayback.SampleRate / 10 * channels * 2;
            for (int offset = 44; offset < wave.Length; offset += blockSize)
            {
                var block = new byte[Math.Min(blockSize, wave.Length - offset)];
                Buffer.BlockCopy(wave, offset, block, 0, block.Length);
                yield return block;
            }
        }

        private void StreamReaderPlayback(GuitarPlaybackPlan plan, System.Threading.CancellationTokenSource pending,
            string speedNotice, ushort channels, IEnumerable<byte[]> blocks, uint sampleRate = GuitarPlayback.SampleRate)
        {
            var token = pending.Token;
            using (var output = new LiveVoiceAudio(sampleRate, channels))
            using (token.Register(output.Dispose))
            {
                lock (readerPlaybackGate)
                {
                    token.ThrowIfCancellationRequested();
                    output.SetOutputPaused(readerPlaybackPaused);
                    output.SetOutputVolume(playbackMuted ? 0 : playbackVolume);
                    readerPlaybackOutput = output;
                }
                try
                {
                    bool started = false;
                    foreach (var pcm in blocks)
                    {
                        while (output.SubmittedMilliseconds - output.PlayedMilliseconds >= 400)
                            if (token.WaitHandle.WaitOne(25)) token.ThrowIfCancellationRequested();
                        token.ThrowIfCancellationRequested();
                        output.Write(pcm);
                        if (started) continue;
                        started = true;
                        BeginInvoke((MethodInvoker)delegate
                        {
                            if (!IsDisposed && !pending.IsCancellationRequested && ReferenceEquals(playbackPending, pending))
                                StartReaderPlayback(plan, speedNotice);
                        });
                    }
                    while (output.Playing)
                        if (token.WaitHandle.WaitOne(25)) token.ThrowIfCancellationRequested();
                }
                finally
                {
                    lock (readerPlaybackGate)
                    {
                        if (ReferenceEquals(readerPlaybackOutput, output)) readerPlaybackOutput = null;
                    }
                }
            }
        }

        private string ReaderPlayPause(bool? pause)
        {
            if (playbackPending == null && playbackPlan == null)
            {
                if (pause == true) return "Nothing is playing.";
                PlayFromSelection();
                return statusBox.Text;
            }
            bool next = pause ?? !readerPlaybackPaused;
            if (readerPlaybackPaused == next) return next ? "Playback paused." : "Playback is already active.";
            try
            {
                lock (readerPlaybackGate)
                {
                    if (readerPlaybackOutput != null) readerPlaybackOutput.SetOutputPaused(next);
                    readerPlaybackPaused = next;
                }
                if (next) { playTimer.Stop(); playbackClock.Stop(); }
                else if (playbackPlan != null) { playbackClock.Start(); playTimer.Start(); }
                statusBox.Text = next ? "Playback paused. Press Ctrl+P to resume." : "Playback resumed. Press Ctrl+Shift+P to stop.";
            }
            catch (InvalidOperationException error)
            {
                StopPlaybackCore(true,false);
                ShowPlaybackError("Could not resume playback: " + error.Message);
            }
            return statusBox.Text;
        }

        private void StopPlayback(){StopPlaybackCore(true);}

        private void StopPlaybackCore(bool resetGradualProgress)
        {
            StopPlaybackCore(resetGradualProgress,true);
        }

        private void StopPlaybackCore(bool resetGradualProgress,bool reportStatus)
        {
            CancelNavigationPreview(false);
            playingPartMix=false;
            if(resetGradualProgress){gradualSpeed.ResetProgress();gradualSpeedNotice="";}
            if(playbackPending!=null){playbackPending.Cancel();playbackPending=null;}
            lock (readerPlaybackGate)
            {
                readerPlaybackOutput = null;
                readerPlaybackPaused = false;
            }
            activeAudioChart = null;
            activeAudioPcm = null;
            playTimer.Stop();playbackClock.Stop();playbackPlan=null;audio.Stop();
            ReaderStatusBox readerStatus = statusBox as ReaderStatusBox;
            if (readerStatus != null) readerStatus.EndLiveCues();
            if(reportStatus && statusBox!=null && !IsDisposed)statusBox.Text = loopEnabled ? "Playback stopped. Ctrl+P starts at the loop start." : "Playback stopped. Ctrl+P starts from the beginning.";
        }

        private SaveFileDialog CreateSaveReadingDialog()
        {
            string existing = activeWorkspace == null ? null : activeWorkspace.ReadingPath;
            string folder = !String.IsNullOrWhiteSpace(existing) ? Path.GetDirectoryName(existing) : WorkspaceRoot;
            var dialog = new SaveFileDialog {
                Title = "Save file",
                Filter = "Reopenable Text reading (*.txt)|*.txt|Word reading copy (*.docx)|*.docx|Markdown reading copy (*.md)|*.md|HTML reading copy (*.html)|*.html|Contracted textual Braille (*.brf)|*.brf|Uncontracted textual Braille (*.brf)|*.brf",
                FilterIndex = 1,
                AddExtension = true,
                CheckPathExists = true,
                OverwritePrompt = true,
                RestoreDirectory = true,
                FileName = !String.IsNullOrWhiteSpace(existing) ? Path.GetFileNameWithoutExtension(existing) : WorkspaceStore.Safe(CurrentWorkspaceTitle())
            };
            if (!String.IsNullOrWhiteSpace(folder) && Directory.Exists(folder)) dialog.InitialDirectory = folder;
            return dialog;
        }

        private static string SelectedReadingExtension(int filterIndex)
        {
            switch (filterIndex) {
                case 1: return ".txt";
                case 2: return ".docx";
                case 3: return ".md";
                case 4: return ".html";
                case 5:
                case 6: return ".brf";
                default: throw new ArgumentOutOfRangeException("filterIndex");
            }
        }

        private string SelectedReadingPath(SaveFileDialog dialog)
        {
            string extension = SelectedReadingExtension(dialog.FilterIndex);
            string path = dialog.FileName;
            if (String.Equals(Path.GetExtension(path), extension, StringComparison.OrdinalIgnoreCase)) return path;
            path = Path.ChangeExtension(path, extension);
            if (File.Exists(path) && MessageBox.Show(this, "Replace " + path + "?", "Save file",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return null;
            return path;
        }

        private async void SaveReadingWithFormat()
        {
            if (!HasReading())
            {
                AnnounceReaderStatus("Open a music file with Ctrl+O before saving a reading.");
                return;
            }
            using (var dialog = CreateSaveReadingDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                string path = SelectedReadingPath(dialog);
                if (path == null) return;
                switch (dialog.FilterIndex)
                {
                    case 1: SaveCurrentWorkspaceAtPath(path); break;
                    case 2: SaveReadingCopyToPath(path, "docx"); break;
                    case 3: SaveReadingCopyToPath(path, "md"); break;
                    case 4: SaveReadingCopyToPath(path, "html"); break;
                    case 5: await ExportTextualBrailleToPathAsync(path, true); break;
                    case 6: await ExportTextualBrailleToPathAsync(path, false); break;
                }
            }
        }

        private void ExportDialog(string format = null)
        {
            if (!HasReading())
            {
                MessageBox.Show(this, "Open a tab with Ctrl+O, or paste tab text and press Ctrl+Enter first.",
                                "Save file", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Save a separate reading copy";
                const string markdown = "Markdown with measure and beat headings (*.md)|*.md";
                const string html = "Accessible HTML with measure and beat headings (*.html)|*.html";
                switch (format)
                {
                    case "docx": dialog.Filter = "Word with measure and beat headings (*.docx)|*.docx"; break;
                    case "md": dialog.Filter = markdown; break;
                    case "html": dialog.Filter = html; break;
                    default: dialog.Filter = "Text with heading markers (*.txt)|*.txt|" + markdown + "|" + html; break;
                }
                dialog.DefaultExt = format ?? "txt";
                dialog.AddExtension = true;
                dialog.FileName = SafeReadingStem() + "-accessible-reading";
                string suggestedFolder = !String.IsNullOrEmpty(lastSavedPath)
                    ? Path.GetDirectoryName(lastSavedPath)
                    : !String.IsNullOrEmpty(currentPath) ? Path.GetDirectoryName(currentPath) : null;
                if (!String.IsNullOrEmpty(suggestedFolder) && Directory.Exists(suggestedFolder))
                    dialog.InitialDirectory = suggestedFolder;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                string extension = format ?? Path.GetExtension(dialog.FileName).TrimStart('.').ToLowerInvariant();
                string path = format != null && !Path.GetExtension(dialog.FileName).Equals("." + format, StringComparison.OrdinalIgnoreCase)
                    ? Path.ChangeExtension(dialog.FileName, format) : dialog.FileName;
                if (!String.Equals(path, dialog.FileName, StringComparison.OrdinalIgnoreCase) && File.Exists(path) &&
                    MessageBox.Show(this, "Replace " + path + "?", "Save file", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                SaveReadingCopyToPath(path, extension);
            }
        }

        private void SaveReadingCopyToPath(string path, string extension)
        {
            try
            {
                if (extension == "docx") WritePracticeWord(path);
                else File.WriteAllText(path, extension == "html" ? BuildPracticeHeadingHtml() :
                    extension == "md" ? BuildPracticeMarkdown() : BuildExportText(), new UTF8Encoding(true));
                // A readable copy does not replace the reopenable Text reading.
                MessageBox.Show(this, "Accessible reading saved at " + path,
                                "Save file", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not save the reading. " + ex.Message,
                                "Save file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool HasReading()
        {
            return (beatChart != null && beatChart.Beats.Count > 0) ||
                   (document != null && document.Events.Count > 0);
        }

        private string BuildDescriptionText(){return BuildReadingText(true);}
        private string BuildExportText(){return BuildReadingText(false);}
        private string BuildReadingText(bool reopenable)
        {
            if (!HasReading()) throw new InvalidOperationException("There is no reading to save.");
            StringBuilder result = new StringBuilder();
            if (beatChart != null)
            {
                result.AppendLine("# " + beatChart.Title);
                if (!String.IsNullOrWhiteSpace(beatChart.SelectedPartName))
                    result.AppendLine((AppLocale.Language == "it-IT" ? "Parte: " : "Part: ") + beatChart.SelectedPartName + ".");
                bool hasNamedChords = false;
                bool hasStringFrets = false;
                foreach (BeatStep step in beatChart.Beats)
                {
                    if (!String.IsNullOrWhiteSpace(step.ChordName)) hasNamedChords = true;
                    if (step.Frets != null)
                        foreach (int fret in step.Frets)
                            if (fret >= 0) { hasStringFrets = true; break; }
                }
                if (IsPrintedChordSheet())
                {
                    // The reopenable payload keeps the original sheet, including
                    // its spacing, annotations and complete, unaligned lyric lines.
                    for (int i = 0; i < beatChart.Beats.Count; i++)
                    {
                        string cue = PrintedChordSheetCue(i);
                        if (cue.Length == 0) continue;
                        var step = beatChart.Beats[i];
                        result.AppendLine().Append(AppLocale.Language == "it-IT" ? "Battuta " : "Measure ")
                            .Append(step.Bar).Append(AppLocale.Language == "it-IT" ? ", movimento di prova " : ", practice beat ")
                            .Append(step.Beat).Append(". ").AppendLine(cue);
                    }
                }
                else
                {
                    if (AppLocale.Language == "it-IT") result.AppendLine(ItalianOpeningScoreSignatures(false));
                    else AppendReadingOpening(result,false);
                    result.AppendLine();
                    AppendShortScoreReading(result);
                }
            }
            else
            {
                result.AppendLine("# " + document.Title);
                result.AppendLine(AppLocale.Language == "it-IT"
                    ? "Corde a vuoto, dalla più acuta alla più grave: " +
                        String.Join(", ", openMidiNotes.Select(ItalianMusicReadout.NoteName).ToArray())
                    : "Sounding open-string pitches, high to low: " + TuningText(openMidiNotes));
                if (textTuningNotice.Length > 0) result.AppendLine(textTuningNotice);
                result.AppendLine(AppLocale.Language == "it-IT"
                    ? document.Events.Count + " gruppi di note in tablatura, " + document.MeasureCount + " battute"
                    : document.Events.Count + " tab note groups, " + document.MeasureCount + " measures");
                result.AppendLine();
                int precedingMeasure = -1;
                foreach (TabEvent tabEvent in document.Events)
                {
                    string description=FormatPracticePosition(document.Events.IndexOf(tabEvent));
                    if(tabEvent.Measure!=precedingMeasure){
                        precedingMeasure=tabEvent.Measure;
                        result.AppendLine().AppendLine((AppLocale.Language == "it-IT" ? "## Battuta " : "## Measure ") + precedingMeasure);
                    }
                    description=System.Text.RegularExpressions.Regex.Replace(description,@"^Measure \d+, ","");
                    description=System.Text.RegularExpressions.Regex.Replace(description,@"^beat ([0-9.]+)\.","Beat $1");
                    result.AppendLine(PracticeExchangeDocument.InlineBeat(description));
                }
            }
            string importNotes=beatChart==null?null:InAppRemediation.WithoutReadingNotice(beatChart.ImportNotice);
            if(!String.IsNullOrWhiteSpace(importNotes)){result.AppendLine();result.AppendLine("## Reading notes");result.AppendLine(importNotes);}
            string personalNotes=PersonalNotesForExport();if(personalNotes.Length>0){result.AppendLine("## Personal practice notes");result.AppendLine(personalNotes);}
            string fullSource = beatChart != null ? beatChart.SourceText : sourceBox.Text;
            if (!String.IsNullOrWhiteSpace(fullSource) && beatChart==null)
            {
                result.AppendLine();
                result.AppendLine("## IMPORTED SOURCE TEXT OR SCORE SUMMARY");
                result.AppendLine("Imported text, including recovered lyrics, chord rows, headings and written instructions. Spacing is preserved.");
                result.AppendLine(fullSource);
            }
            if(!String.IsNullOrWhiteSpace(userProvidedTuning))
                result.AppendLine().AppendLine("User-provided tuning, not supplied by the source: "+userProvidedTuning+".");
            if(!reopenable)return result.ToString();
            return SavedReadingStore.Encode(result.ToString(),new SavedReadingData{Chart=beatChart,SourceText=fullSource,RepairNotes=textRepairNotes,Tuning=(int[])openMidiNotes.Clone(),UserProvidedTuning=userProvidedTuning,SourcePath=reopeningSavedReading?savedOriginalScorePath:currentPath,SourceExtension=savedSourceExtension??Path.GetExtension(currentPath??""),NashvilleChoice=nashvilleChoice});
        }

        private void ClearSavedReading()
        {
            activeWorkspace=null;savedWorkspaceContent=null;
            lastSavedPath = null;
            savedFileBox.Text = AppLocale.Text("reader.no.saved.file",
                "No text file saved for this reading yet. Press Ctrl+S to save one.");
        }

        private string SafeReadingStem()
        {
            string name = currentPath != null ? Path.GetFileNameWithoutExtension(currentPath) :
                beatChart != null ? beatChart.Title : "Pasted-Tab";
            if (String.IsNullOrWhiteSpace(name)) name = "Music-reading";
            StringBuilder safe = new StringBuilder();
            foreach (char letter in name)
                safe.Append(Array.IndexOf(Path.GetInvalidFileNameChars(), letter) >= 0 ? '_' : letter);
            string stem = safe.ToString().Trim(' ', '.');
            if (stem.Length == 0) stem = "Music-reading";
            return stem.Length > 80 ? stem.Substring(0, 80).TrimEnd(' ', '.') : stem;
        }

        private void SaveDescriptionAutomatically()
        {
            ReadingReadyForSave();
        }

        private static bool TrySaveNewDescription(string folder, string stem, string descriptions,
                                                   out string savedPath, out string error)
        {
            savedPath = null;
            error = null;
            try
            {
                Directory.CreateDirectory(folder);
                for (int number = 1; number <= 999; number++)
                {
                    string suffix = number == 1 ? String.Empty : "-" + number;
                    string candidate = Path.Combine(folder, stem + "-accessible-reading" + suffix + ".txt");
                    if (File.Exists(candidate)){if(String.Equals(File.ReadAllText(candidate,Encoding.UTF8),descriptions,StringComparison.Ordinal)){savedPath=candidate;return true;}continue;}
                    bool created = false;
                    try
                    {
                        using (FileStream file = new FileStream(candidate, FileMode.CreateNew,
                                                                 FileAccess.Write, FileShare.None))
                        {
                            created = true;
                            using (StreamWriter writer = new StreamWriter(file, new UTF8Encoding(true)))
                                writer.Write(descriptions);
                        }
                        savedPath = candidate;
                        return true;
                    }
                    catch (IOException ex)
                    {
                        if (created) { try { File.Delete(candidate); } catch { } }
                        if (!created && File.Exists(candidate)) continue;
                        error = ex.Message;
                        return false;
                    }
                    catch (Exception ex)
                    {
                        if (created) { try { File.Delete(candidate); } catch { } }
                        error = ex.Message;
                        return false;
                    }
                }
                error = "Too many reading files already exist in this folder.";
            }
            catch (Exception ex) { error = ex.Message; }
            return false;
        }

        private void RecordSavedReading(string path, bool automatic)
        {
            lastSavedPath = path;
            savedFileBox.Text = path;
            statusBox.Text = (automatic ? "Description text file created automatically: " :
                              "Description text file saved: ") + path +
                             ". Press Ctrl+2 to read beats. Ctrl+5 returns to this file path.";
            if (automatic && Visible) FocusScore();
        }

        private void ReportAutomaticSaveFailure(string reason)
        {
            lastSavedPath = null;
            savedFileBox.Text = "The description text file could not be created automatically.";
            statusBox.Text = "The tab was read, but its description text file could not be saved. " +
                             reason + " Press Ctrl+S to choose a folder.";
            if (Visible)
            {
                statusBox.Focus();
                MessageBox.Show(this, statusBox.Text, "Could not save description text",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool CheckSavedReadingPath()
        {
            if (!String.IsNullOrEmpty(lastSavedPath) && File.Exists(lastSavedPath)) return true;
            MessageBox.Show(this, "There is no saved description text file for this reading yet. " +
                            "Open a tab with Ctrl+O, or press Ctrl+S to save one.",
                            "Saved reading", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private void OpenSavedReading()
        {
            if (!CheckSavedReadingPath()) return;
            try
            {
                OpenPath(lastSavedPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not open the saved text file. " + ex.Message,
                                "Open saved reading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowSavedReadingFolder()
        {
            if (!CheckSavedReadingPath()) return;
            ShowReadingInFolder(this, lastSavedPath);
        }

        private static void ShowReadingInFolder(IWin32Window owner, string path)
        {
            try
            {
                if (!File.Exists(path)) throw new FileNotFoundException("The saved reading could not be found.");
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(
                    "explorer.exe", "/select,\"" + path + "\"") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, "Could not open the folder. " + ex.Message,
                                "Show saved reading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CopySavedReadingPath()
        {
            if (!CheckSavedReadingPath()) return;
            if (CopyReadingPath(this, lastSavedPath))
                statusBox.Text = "Saved reading path copied. Press Ctrl+5 to read it again.";
        }

        private static bool CopyReadingPath(IWin32Window owner, string path)
        {
            try
            {
                if (!File.Exists(path)) throw new FileNotFoundException("The saved reading could not be found.");
                Clipboard.SetText(path);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, "Could not copy the file path. " + ex.Message,
                                "Copy saved reading path", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ShowReleaseDocument(string fileName, string title)
        {
            string text;
            try { text = ReleaseHelp.Load(AppDomain.CurrentDomain.BaseDirectory, fileName); }
            catch (IOException) { text = AppLocale.Language == "it-IT"
                ? "Impossibile leggere questo documento di aiuto. Estrai il pacchetto completo e tieni i documenti di testo insieme a SpeakTab, poi riprova."
                : "This help document could not be read. Extract the complete current package, keeping its text documents with the app, and try again."; }
            catch (UnauthorizedAccessException) { text = AppLocale.Language == "it-IT"
                ? "Windows non ha consentito la lettura di questo documento di aiuto. Controlla le autorizzazioni della cartella estratta."
                : "Windows did not allow this help document to be read. Check the extracted package folder permissions."; }
            if (fileName == "SpeakTab User Guide.txt")
            {
                ShowWorkWindow(new UserGuideForm(text));
                return;
            }
            if (fileName == "Keyboard Shortcuts.txt")
            {
                ShowWorkWindow(new KeyboardReferenceForm(text));
                return;
            }
            ShowWorkWindow(new HelpForm(text, String.Format(AppLocale.Text("reader.window.title", "SpeakTab - {0}"), title), title + " text"));
        }

        private void ShowHelp()
        {
            ContextHelp.Show(this);
        }

        private void ShowScoreLookup(){var lookup=new ScoreLookupForm();lookup.FormClosed+=delegate{var downloaded=lookup.DownloadedFilePath;lookup.Dispose();if(!String.IsNullOrEmpty(downloaded)&&!IsDisposed)OpenPath(downloaded);};lookup.Show(this);}

        private void ShowFindTabs(string songTitle = null, bool allMusic = false)
        {
            using (TabSearchForm search = new TabSearchForm(mainChat.Connection,mainChat.SelectedModel,allMusic))
            {
                search.SetSongTitle(songTitle);
                search.ShowDialog(this);
                if (!String.IsNullOrEmpty(search.DownloadedFilePath)) OpenPath(search.DownloadedFilePath);
                else if (search.PasteRequested) PasteCopiedTab();
                else if (search.AiFileRecoveryRequested) ShowFileRemediation(true, false);
                else if (search.OpenFileRequested) QueueOpenDialog();
            }
        }

        private void ShowWrittenPatterns()
        {
            string original=sourceBox.Text;
            if(currentPath!=null && File.Exists(currentPath) && new FileInfo(currentPath).Length<=1000000 &&
                !IsGuitarProPath(currentPath) && Path.GetExtension(currentPath).Equals(".txt",StringComparison.OrdinalIgnoreCase))
                original=File.ReadAllText(currentPath);
            ShowWorkWindow(new WrittenPatternsForm(original,beatChart));
        }

        private void ShowFindFormats()
        {
            ShowWorkWindow(new HelpForm(FindTabsText,
                AppLocale.Language == "it-IT" ? "Come trovare musica leggibile da SpeakTab" : "How to find usable guitar tabs",
                AppLocale.Language == "it-IT" ? "Come trovare musica leggibile" : "How to find usable tabs"));
        }

        private void PreparePrintedTextTuning(string source)
        {
            textCapo = 0;
            textTuningNotice = String.Empty;
            TabDocument parsed = TabParser.Parse(source);
            tuningBox.SelectedIndex = 0;
            if (parsed.Events.Count == 0) return;
            var capo = System.Text.RegularExpressions.Regex.Match(source ?? "", @"\bcapo\s*:?\s*(?:on\s+)?(?:fret\s+)?(?<n>\d{1,2})", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            int capoNumber;
            if (capo.Success && Int32.TryParse(capo.Groups["n"].Value, out capoNumber) && capoNumber <= 12) textCapo = capoNumber;
            if (parsed.HasPrintedStringLabels)
            {
                int[] standard = StandardTuning();
                var values = new string[6];
                for (int i = 0; i < 6; i++)
                {
                    int pitch;
                    if (!TryParseNote(parsed.StringLabels[i] + "3", out pitch)) return;
                    int difference = ((pitch % 12 - standard[i] % 12 + 18) % 12) - 6;
                    int inferred = standard[i] + difference;
                    values[i] = parsed.StringLabels[i] + (inferred / 12 - 1);
                }
                customTuningBox.Text = String.Join(" ", values);
                tuningBox.SelectedIndex = 3;
                textTuningNotice = AppLocale.Language == "it-IT"
                    ? "L'accordatura segue le etichette stampate delle corde. Le ottave sono stimate vicino all'accordatura standard della chitarra; Ctrl+4 apre l'accordatura per la riproduzione."
                    : "Tuning follows the printed string labels. Octaves are inferred near standard guitar tuning; Ctrl+4 opens Tuning and offers a separate playback setting.";
            }
            else
            {
                int[] writtenTuning=null; string writtenNotice="";
                foreach(string line in (source??"").Replace("\r\n","\n").Split('\n'))
                    if(WrittenTabTuning.TryHeader(line,out writtenTuning,out writtenNotice))break;
                if(writtenTuning!=null)
                {
                    customTuningBox.Text=String.Join(" ",writtenTuning.Select(note=>NoteName(note).Replace(" sharp ","#").Replace(" ","")).ToArray());
                    tuningBox.SelectedIndex=3;
                    textTuningNotice=(AppLocale.Language=="it-IT"
                        ? writtenNotice.StartsWith("Written string pitch names were retained.",StringComparison.Ordinal)
                            ? "I nomi scritti delle corde sono stati conservati. Le ottave mancanti sono stimate vicino all'accordatura standard della chitarra a sei corde, dalla corda 1 alla 6; verifica il registro."
                            : "Le altezze scritte delle corde e le ottave esplicite sono state conservate, dalla corda 1 alla " + writtenTuning.Length + "."
                        : writtenNotice) +
                        (AppLocale.Language=="it-IT" ? " Ctrl+4 apre l'accordatura per la riproduzione."
                            : " Ctrl+4 opens Tuning and offers a separate playback setting.");
                }
                else if(parsed.HasPrintedStringNumbers)
                    textTuningNotice = AppLocale.Language == "it-IT"
                        ? "I numeri stampati identificano le corde, non la loro accordatura. L'anteprima usa l'accordatura standard; Ctrl+4 permette di inserire un'accordatura fornita dall'utente per la riproduzione."
                        : "Printed string numbers identify strings, not their tuning. Preview currently uses standard guitar tuning; Ctrl+4 opens Tuning so you can enter a user-provided tuning for playback.";
            }
            if (textCapo > 0) textTuningNotice += AppLocale.Language == "it-IT"
                ? " Capotasto stampato al tasto " + textCapo + ". I numeri dei tasti sono relativi al capotasto; le altezze dell'anteprima lo includono."
                : " Printed capo: fret " + textCapo + ". Fret numbers are read relative to the capo; preview pitches include it.";
        }

        private bool TryGetTuning(out int[] notes, out string error)
        {
            error = null;
            notes = StandardTuning();
            if (tuningBox.SelectedIndex == 1) notes[5] = 38;
            else if (tuningBox.SelectedIndex == 2)
            {
                for (int i = 0; i < 6; i++) notes[i]--;
            }
            else if (tuningBox.SelectedIndex == 3)
            {
                string[] parts = customTuningBox.Text.Split(new char[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 6)
                {
                    error = "Enter exactly six open-string notes from high to low, for example E4 B3 G3 D3 A2 E2.";
                    return false;
                }
                for (int i = 0; i < 6; i++)
                {
                    if (!TryParseNote(parts[i], out notes[i]))
                    {
                        error = "Could not read note " + parts[i] + ". Use a note name and octave, for example F#3 or Bb2.";
                        return false;
                    }
                }
            }
            for (int i = 0; i < notes.Length; i++) notes[i] += textCapo;
            return true;
        }

        private static int[] StandardTuning() { return new int[] { 64, 59, 55, 50, 45, 40 }; }

        private static bool TryParseNote(string text, out int midi)
        {
            midi = 0;
            if (String.IsNullOrEmpty(text) || text.Length < 2) return false;
            char letter = Char.ToUpperInvariant(text[0]);
            int semitone;
            switch (letter)
            {
                case 'C': semitone = 0; break;
                case 'D': semitone = 2; break;
                case 'E': semitone = 4; break;
                case 'F': semitone = 5; break;
                case 'G': semitone = 7; break;
                case 'A': semitone = 9; break;
                case 'B': semitone = 11; break;
                default: return false;
            }
            int index = 1;
            if (index < text.Length && (text[index] == '#' || text[index] == 'b' || text[index] == 'B'))
            {
                semitone += text[index] == '#' ? 1 : -1;
                index++;
            }
            int octave;
            if (!Int32.TryParse(text.Substring(index), out octave) || octave < -1 || octave > 9) return false;
            midi = (octave + 1) * 12 + semitone;
            return midi >= 0 && midi <= 127;
        }

        private static string NoteName(int midi)
        {
            string[] names = new string[] { "C", "C sharp", "D", "D sharp", "E", "F", "F sharp", "G", "G sharp", "A", "A sharp", "B" };
            if (midi < 0 || midi > 127) return "out of range";
            return names[midi % 12] + " " + (midi / 12 - 1);
        }

        private static string NormalizeNewlines(string input)
        {
            return input.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");
        }

        private static string TuningText(int[] notes)
        {
            StringBuilder text = new StringBuilder();
            for (int i = 0; i < notes.Length; i++)
            {
                if (i > 0) text.Append(", ");
                text.Append(NoteName(notes[i]));
            }
            return text.ToString();
        }
    }

    public static class ReleaseHelp
    {
        public static readonly string[] Documents = { "SpeakTab User Guide.txt", "Keyboard Shortcuts.txt", "Release Notes.txt", "Press Release.txt", "Feature Audit and Testing.txt", "JAWS 2026 Hands-on Check.txt", "Package Verification.txt", "Feature Walkthrough.txt" };
        public static string Load(string appFolder, string fileName)
        {
            if (Array.IndexOf(Documents, fileName) < 0) throw new ArgumentException("Unknown help document.");
            string relative = AppLocale.Language == "it-IT" ? Path.Combine("Italiano", fileName) : fileName;
            string path = Path.Combine(appFolder, relative);
            // Developer builds run from src; their release documents are one folder above.
            if (!File.Exists(path) && String.Equals(new DirectoryInfo(appFolder).Name, "src", StringComparison.OrdinalIgnoreCase))
                path = Path.Combine(new DirectoryInfo(appFolder).Parent.FullName, relative);
            if (!File.Exists(path)) return AppLocale.Language == "it-IT"
                ? "Manca il documento di aiuto in italiano: " + fileName + ". Estrai il pacchetto completo e tieni la cartella Italiano con SpeakTab.exe."
                : "This help document is missing: " + fileName + ". Extract the complete current package and keep its text documents with SpeakTab.exe.";
            return File.ReadAllText(path, Encoding.UTF8);
        }
    }

    internal sealed class HelpForm : EscapeDialog
    {
        public HelpForm(string helpText) : this(helpText, "SpeakTab - Keyboard help", "Keyboard help text")
        {
        }

        public HelpForm(string helpText, string title, string bodyName)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(760, 590);
            MinimumSize = new Size(500, 400);
            Font = new Font("Segoe UI", 10F);
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            TextBox body = new TextBox();
            body.Multiline = true;
            body.ReadOnly = true;
            body.ScrollBars = ScrollBars.Vertical;
            body.Dock = DockStyle.Fill;
            body.Text = helpText;
            body.AccessibleName = bodyName;
            body.AccessibleRole = AccessibleRole.Text;
            body.AccessibleDescription = "Read with a screen reader's text navigation or read-all command, or with Braille";
            layout.Controls.Add(body, 0, 0);
            Button close = new Button();
            close.Text = "&Close";
            close.AccessibleName = "Close help";
            close.AccessibleRole = AccessibleRole.PushButton;
            close.Anchor = AnchorStyles.Right;
            close.Width = 100;
            close.Click += delegate { Close(); };
            AcceptButton = close;
            CancelButton = close;
            layout.Controls.Add(close, 0, 1);
            Controls.Add(layout);
            Shown += delegate { body.Focus(); body.SelectionStart = 0; };
        }
    }
}










