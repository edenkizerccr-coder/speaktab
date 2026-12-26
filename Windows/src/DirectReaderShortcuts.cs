using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader
{
    public static class VoiceControlNames {
        private static readonly Dictionary<string,string> Captions=new Dictionary<string,string>{{"Show or hide chat panel","Open or close ChatGPT window"},{"Silence speech","Temporarily silence ChatGPT speech"},{"Resume speech","Resume ChatGPT speech"},{"Speak answers on/off","Speak ChatGPT answers on/off"},{"Read sheet music PDF","Import PDF or scanned music"},{"Repair score in ChatGPT window","Prepare repair on ChatGPT website"},{"Find classical and instrument scores (Q)...","Find notation (Q)..."},{"Find classical and instrument scores","Find notation"},{"Report a bug / email Eden","Report a bug / email the developer"},{"Free reader microphone on/off","Voice control on/off"},{"Navigation voice commands","Voice control window"},{"Reader microphone settings","Voice control settings"},{"Exact microphone phrases","Voice control phrases"},{"Free reader replies: screen reader only","Voice control feedback: screen reader only"},{"Stop spoken reader reply; keep microphone on","Stop Voice control feedback; keep listening"},{"Open tab","Open music file"},{"Which tab files work?","Supported music files"},{"Remediate current file with AI","Repair current file with AI in app"},{"Remediate another file with AI","Repair another file with AI in app"},{"Ask or fix reading","Ask about or correct reading text"},{"Write or edit a note at this position...","Write or edit a practice reminder..."},{"Remember voice key on/off","Remember AI teacher access key on/off"},{"Voice API key","AI teacher API access key"},{"Use Windows or AI voice","Explain conversation speech routing"},{"Continue listening on/off","Restart ChatGPT dictation after replies"},{"Playback speed","Automatic speed-increase status"},{"Which voice mode? Start, stop and setup help","Voice control, AI teacher and speech help"},};
        private static readonly Dictionary<string,string> CurrentRoutes=new Dictionary<string,string>{
            {"File > Open tab...", "File > Open..."},
            {"File > Read sheet music PDF...", "File > Open... (alternate shortcut)"},
            {"File > Open repaired MusicXML...", "Open starting in the Repaired Music folder"},
            {"Navigate > Score time > Previous beat across all staves", "Navigate > Move by beat across all staves > Previous beat"},
            {"Navigate > Score time > Next beat across all staves", "Navigate > Move by beat across all staves > Next beat"},
            {"Help > Keyboard > Customize keyboard shortcuts...","Settings > Keyboard > Customize keyboard shortcuts..."},
            {"Help > Keyboard > Complete keyboard reference","Help > Keyboard commands"},
            {"Voice > Start continuous AI teacher","AI teacher > Start continuous AI teacher"},
            {"Voice > Stop AI teacher and microphone","AI teacher > Stop AI teacher and microphone"},
            {"Voice > Silence or resume speech","Playback > Silence or resume playback announcements"},
            {"Voice > Silence speech","ChatGPT > Temporarily silence ChatGPT speech"},
            {"Voice > Resume speech","ChatGPT > Resume ChatGPT speech"},
            {"Voice > Replay answer","ChatGPT > Replay written answer"},
            {"Voice > Voice settings","Settings > AI teacher > AI teacher voice and key setup"},
            {"Voice > Choose AI voice","Settings > AI teacher > AI teacher voice and key setup (voice)"},
            {"Voice > Save voice setup","Settings > AI teacher > AI teacher voice and key setup (Save)"},
            {"Voice > Add alternate lesson reference file...","Settings > AI teacher > Add reference file..."},
            {"Voice > Voice API key","Settings > AI teacher > AI teacher voice and key setup (key)"},
            {"Voice > Speak answers on/off","Settings > ChatGPT > Speak ChatGPT answers on/off"},
            {"Voice > Continue listening on/off","Settings > ChatGPT > Restart ChatGPT dictation after replies"},
            {"Voice > Reader microphone settings","Settings > Voice control > Local voice command settings"},
            {"Voice > Teacher profile and spoken onboarding...","Settings > AI teacher > Teacher profile and spoken onboarding..."},
            {"Voice > Read voice status","AI teacher > Read AI teacher status"},
            {"Voice > Test voice","AI teacher > Test AI teacher voice"},
            {"Voice > Faster speech","Settings > AI teacher > AI teacher voice and key setup (increase speech speed)"},
            {"Voice > Slower speech","Settings > AI teacher > AI teacher voice and key setup (decrease speech speed)"},
            {"Voice > Free reader microphone on/off","Voice control > Voice control on/off"},
            {"Voice > Navigation voice commands","Voice control > Voice control window"},
            {"Voice > Exact microphone phrases","Help > Voice control phrases"}
        };
        public static string Display(string text){
            string current;if(CurrentRoutes.TryGetValue(text,out current))return current;
            if(text=="ChatGPT > Show or hide chat panel")return "ChatGPT > Open or hide written ChatGPT questions";
            if(text=="ChatGPT > Connect ChatGPT")return "Settings > ChatGPT > Connect ChatGPT for questions and repair";
            if(text=="ChatGPT > Choose model")return "Settings > ChatGPT > Choose ChatGPT model";
            if(text=="ChatGPT > Focus ChatGPT question")return "ChatGPT > Focus written question";
            if(text=="ChatGPT > Read full answer")return "ChatGPT > Read full written answer";
            if(text=="ChatGPT > Connection status")return "ChatGPT > ChatGPT connection status";
            if(text=="Navigate > Describe current music > Read original source text")return "Saved older shortcut: focus music source (Ctrl+1 also works)";
            if(text=="Navigate > Describe current music > Read current notes and explanation")return "Saved older shortcut: focus current explanation (Ctrl+3 also works)";
            if(text=="Navigate > Describe current music > Repeat current position")return "Saved older shortcut: repeat current position";
            if(text=="Navigate > Move through sections and strings > First measure")return "Saved older shortcut: first measure";
            if(text=="Practice > Compact notation key...")return "Saved older shortcut: compact notation help";
            if(text=="Voice > AI teacher setup...")return "Saved older shortcut: AI teacher setup guide";
            if(text=="Practice > Import summary and uncertainties")return "Practice > Review import summary and uncertainties";
            text=text.Replace("Navigate > Describe current music", "Navigate > Read position and musical details")
                .Replace("Navigate > Beats and chords", "Navigate > Beats and chords: return to score")
                .Replace("Navigate > Explanation", "Navigate > Explanation of current beat")
                .Replace("Navigate > Tuning control", "Navigate > Tuning")
                .Replace("Navigate > Reader status", "Navigate > Reader status: latest message")
                .Replace("Navigate > Saved text file path", "Navigate > Saved reading path")
                .Replace("File > Companion chord or lyric sheet...", "File > Manage reference file...")
                .Replace("File > Attach copied chord chart to score", "File > Use tabs and chord charts from the clipboard > Match copied chords to score")
                .Replace(" > Reader tuning", " > Report current tuning")
                .Replace(" > Last measure", " > Start of last measure")
                .Replace("Move through sections and strings", "Move through sections");
            foreach(var pair in Captions)text=text.Replace(pair.Key,pair.Value);
            return text.Replace("Silence or resume speech","Silence or resume playback announcements");}
        public static string Legacy(string text){if(text.IndexOf('&')>=0)return text;if(text=="Open or hide written ChatGPT questions")return "Show or hide chat panel";string plain=System.Text.RegularExpressions.Regex.Replace(text,@" \([A-Z0-9]\)$","");if(Captions.Values.Contains(plain))text=plain;text=text.Replace("Silence or resume playback announcements","Silence or resume speech");foreach(var pair in Captions)text=text.Replace(pair.Value,pair.Key);return text;}
    }
    public sealed class ReaderShortcutAction
    {
        public string Id; public Keys BasicKey; public Keys DefaultKey; public Keys Key; public ToolStripMenuItem Item;
        public string DisplayId { get { var name=VoiceControlNames.Display(Id); if(Item!=null && Item.Text.StartsWith("Retired command;",StringComparison.Ordinal))return "Retired: "+name+" (use Settings or Help)"; return Item!=null && Item.Owner==null &&
            Id.StartsWith("Navigate >",System.StringComparison.Ordinal) ? "Keyboard shortcut only: "+name : name; } }
        public override string ToString() { return DisplayId + ". " + (BasicKey != Keys.None ? "Basic shortcut, unchanged: " : "Your shortcut: ") + KeyText(Key); }
        public static string KeyText(Keys key) { return key == Keys.None ? "Unassigned" : new KeysConverter().ConvertToString(key); }
        public ReaderShortcutAction Copy() { return new ReaderShortcutAction { Id=Id, BasicKey=BasicKey, DefaultKey=DefaultKey, Key=Key, Item=Item }; }
    }
    // Bare Alt selects File in ReaderForm.WndProc. Handle horizontal movement
    // from the selected heading because WinForms can start its first arrow at
    // the previously active menu instead of the visible File selection.
    internal sealed class ReaderMenuStrip : MenuStrip
    {
        private bool MoveAcrossHeadings(Keys keyData)
        {
            if (keyData != Keys.Right && keyData != Keys.Left) return false;
            if (Items.OfType<ToolStripMenuItem>().Any(item => item.DropDown.Visible)) return false;
            var headings = Items.OfType<ToolStripMenuItem>()
                .Where(item => item.Available && item.Enabled).ToArray();
            int current = Array.FindIndex(headings, item => item.Selected);
            if (current < 0) return false;
            int step = keyData == Keys.Right ? 1 : -1;
            headings[(current + step + headings.Length) % headings.Length].Select();
            return true;
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            return MoveAcrossHeadings(keyData) || base.ProcessCmdKey(ref message, keyData);
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            return MoveAcrossHeadings(keyData) || base.ProcessDialogKey(keyData);
        }
    }

    internal sealed class FileCommandDropDown : ToolStripDropDownMenu
    {
        private readonly IDictionary<char, ToolStripMenuItem> previousCommands;
        private Action compositionMidi;

        internal FileCommandDropDown(IDictionary<char, ToolStripMenuItem> previousCommands)
        {
            this.previousCommands = previousCommands;
        }

        internal FileCommandDropDown ForComposer(Action exportMidi)
        {
            return new FileCommandDropDown(previousCommands) { compositionMidi = exportMidi };
        }

        internal void KeepMnemonic(ToolStripMenuItem command)
        {
            int mark = command.Text.IndexOf('&');
            previousCommands.Add(Char.ToUpperInvariant(command.Text[mark + 1]), command);
        }

        protected override bool ProcessMnemonic(char charCode)
        {
            char key = Char.ToUpperInvariant(charCode);
            if (key == 'E')
            {
                var edit = Items.OfType<ToolStripMenuItem>().FirstOrDefault(item =>
                    item.Name == "FileEditComposition");
                if (edit != null)
                {
                    Close(ToolStripDropDownCloseReason.ItemClicked);
                    if (edit.Enabled) edit.PerformClick();
                    return true;
                }
            }
            if (key == '3' && compositionMidi != null)
            {
                Close(ToolStripDropDownCloseReason.ItemClicked);
                compositionMidi();
                return true;
            }
            ToolStripMenuItem command;
            if (!previousCommands.TryGetValue(key, out command))
                return base.ProcessMnemonic(charCode);
            Close(ToolStripDropDownCloseReason.ItemClicked);
            if (command.Enabled) command.PerformClick();
            return true;
        }
    }
    internal sealed class LegacyMenuDropDown : ToolStripDropDownMenu
    {
        private readonly Dictionary<char, ToolStripMenuItem> oldCommands = new Dictionary<char, ToolStripMenuItem>();

        internal static LegacyMenuDropDown Attach(ToolStripMenuItem parent)
        {
            var result = new LegacyMenuDropDown();
            var visible = parent.DropDownItems.Cast<ToolStripItem>().ToArray();
            parent.DropDownItems.Clear();
            result.Items.AddRange(visible);
            parent.DropDown = result;
            return result;
        }

        internal LegacyMenuDropDown CopyAliases()
        {
            var copy = new LegacyMenuDropDown();
            foreach (var pair in oldCommands) copy.Keep(pair.Key, pair.Value);
            return copy;
        }

        internal void Keep(char letter, ToolStripMenuItem command)
        {
            oldCommands.Add(Char.ToUpperInvariant(letter), command);
        }

        protected override bool ProcessMnemonic(char charCode)
        {
            ToolStripMenuItem command;
            if (!oldCommands.TryGetValue(Char.ToUpperInvariant(charCode), out command))
                return base.ProcessMnemonic(charCode);
            Close(ToolStripDropDownCloseReason.ItemClicked);
            if (command.Enabled) command.PerformClick();
            return true;
        }
    }
    public static class ReaderShortcutStore
    {
        public static Dictionary<string,int> Load(string path)
        {
            try { return new JavaScriptSerializer().Deserialize<Dictionary<string,int>>(File.ReadAllText(path)) ?? new Dictionary<string,int>(); }
            catch { return new Dictionary<string,int>(); }
        }
        public static void Save(string path, IEnumerable<ReaderShortcutAction> actions)
        {
            var values=actions.Where(a=>a.BasicKey==Keys.None && a.Key!=a.DefaultKey).ToDictionary(a=>a.Id,a=>(int)a.Key);
            Directory.CreateDirectory(Path.GetDirectoryName(path)); string temp=path+".tmp";
            File.WriteAllText(temp,new JavaScriptSerializer().Serialize(values));
            if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
        }
        public static string Validate(IList<ReaderShortcutAction> actions, ReaderShortcutAction action, Keys key)
        {
            if(action.Item!=null && action.Item.Text.StartsWith("Retired command;",StringComparison.Ordinal))
                return AppLocale.Text("shortcut.error.retired","This old command was retired. Use its current Settings or Help control instead.");
            if(action.BasicKey!=Keys.None)return AppLocale.Text("shortcut.error.basic","This basic shortcut stays assigned. Choose an action marked Unassigned or Your shortcut.");
            if(key==Keys.None)return null;
            Keys code=key&Keys.KeyCode;
            bool modified=(key&(Keys.Control|Keys.Alt))!=Keys.None;
            bool function=code>=Keys.F1&&code<=Keys.F12;
            if(!Enum.IsDefined(typeof(Keys),code) || code==Keys.F10 || (key&~(Keys.KeyCode|Keys.Modifiers))!=0 || (!modified&&!function) || code==Keys.None ||
                code==Keys.ControlKey||code==Keys.ShiftKey||code==Keys.Menu||code==Keys.LWin||code==Keys.RWin||
                code==Keys.Insert||code==Keys.CapsLock||code==Keys.Tab||code==Keys.Escape||code==Keys.Enter||
                (key&Keys.Alt)!=0&&(key&Keys.Control)==0&&(key&Keys.Shift)==0 ||
                (code==Keys.F4&&(key&Keys.Alt)!=0) || (code==Keys.Delete&&(key&(Keys.Control|Keys.Alt))==(Keys.Control|Keys.Alt)))
                return AppLocale.Text("shortcut.error.invalid","Choose Ctrl or Alt with another key, or a function key. Menu, dialog, Windows, Insert and Caps Lock keys stay available for Windows and screen readers.");
            Keys[] reserved={Keys.Control|Keys.C,Keys.Control|Keys.V,Keys.Control|Keys.X,Keys.Control|Keys.A,Keys.Control|Keys.Z,Keys.Control|Keys.Y,Keys.Control|Keys.F,Keys.Control|Keys.L,Keys.Control|Keys.D,Keys.Control|Keys.Enter,Keys.Control|Keys.Shift|Keys.V,Keys.Control|Keys.Shift|Keys.A,Keys.Control|Keys.Left,Keys.Control|Keys.Right,Keys.Control|Keys.Home,Keys.Control|Keys.End,Keys.Alt|Keys.Left,Keys.Alt|Keys.Right,Keys.Control|Keys.Shift|Keys.Left,Keys.Control|Keys.Shift|Keys.Right,Keys.Control|Keys.Shift|Keys.Home,Keys.Control|Keys.Shift|Keys.End,Keys.Shift|Keys.F10};
            if(reserved.Contains(key))return AppLocale.Text("shortcut.error.reserved","That key is reserved for existing reading or text-editing behavior. Choose another key.");
            var other=actions.FirstOrDefault(a=>!Object.ReferenceEquals(a,action)&&a.Key==key);
            return other==null?null:String.Format(AppLocale.Text("shortcut.error.assigned","Already assigned to {0}. Clear that optional assignment first, or choose another key."),other.DisplayId);
        }
    }
    public partial class ReaderForm
    {
        internal static string ShortcutSettingsPathOverride;
        private readonly Dictionary<Keys,ToolStripMenuItem> directReaderShortcuts=new Dictionary<Keys,ToolStripMenuItem>();
        private readonly Dictionary<string,Keys> optionalReaderDefaults=new Dictionary<string,Keys>{
            {"Previous section", Keys.Alt | Keys.Shift | Keys.Left},
            {"Next section", Keys.Alt | Keys.Shift | Keys.Right},
            {"Previous string at this beat", Keys.Alt | Keys.Shift | Keys.Up},
            {"Next string at this beat", Keys.Alt | Keys.Shift | Keys.Down},
            {"First string at this beat", Keys.Alt | Keys.Shift | Keys.Home},
            {"Last string at this beat", Keys.Alt | Keys.Shift | Keys.End},
            {"New score...", Keys.Control | Keys.Shift | Keys.N},
            {"Where am I", Keys.Alt | Keys.Shift | Keys.P},
            {"Find a marking...", Keys.Control | Keys.Shift | Keys.G},
            {"Reader status", Keys.Shift | Keys.F11},
            {"Previous beat across all staves", Keys.Control | Keys.Shift | Keys.Up},
            {"Next beat across all staves", Keys.Control | Keys.Shift | Keys.Down},
            {"Focus staff 1", Keys.Control | Keys.F1},
            {"Focus staff 2", Keys.Control | Keys.F2},
            {"Previous written note or rest on selected staff", Keys.Control | Keys.Alt | Keys.PageUp},
            {"Next written note or rest on selected staff", Keys.Control | Keys.Alt | Keys.PageDown},
            {"Strings played at this beat", Keys.Alt | Keys.Shift | Keys.S},
            {"Strings used in this measure", Keys.Alt | Keys.Shift | Keys.M},
            {"Printed lyrics at this beat", Keys.Alt | Keys.Shift | Keys.L},
            {"Current chord or suggestions", Keys.Alt | Keys.Shift | Keys.C},
            {"Current measure summary", Keys.Alt | Keys.Shift | Keys.R},
            {"Explain this beat", Keys.Alt | Keys.Shift | Keys.E},
            {"Loop current measure", Keys.Control | Keys.Shift | Keys.L},
            {"Loop a measure range...", Keys.Control | Keys.Shift | Keys.D9},
            {"Stop automatic playback speed increases", Keys.Control | Keys.Shift | Keys.D8},
            {"Set loop start at selected beat", Keys.Control | Keys.Shift | Keys.D1},
            {"Set loop end and enable repeat", Keys.Control | Keys.Shift | Keys.D2},
            {"Clear loop", ClearLoopKey},
            {"Bookmark this position", Keys.Control | Keys.B},
            {"Go to most recent bookmark", Keys.Control | Keys.Shift | Keys.J},
            {"Choose a saved bookmark...", Keys.Alt | Keys.Shift | Keys.K},
            {"Write or edit a note at this position...", Keys.Control | Keys.Shift | Keys.Y},
            {"Concise explanations", Keys.Alt | Keys.Shift | Keys.Q},
            {"Pitch-only reading (7)", Keys.Alt | Keys.Shift | Keys.N},
            {"Skip Beat attributes", Keys.F3},
            {"Compact string-fret pairs (2-0 = string 2 open)", Keys.Alt | Keys.Shift | Keys.F},
            {"Import summary and uncertainties", Keys.Alt | Keys.Shift | Keys.I},
            {"Guided tutorials...", Keys.Control | Keys.Shift | Keys.H},
            {"User guide", Keys.Control | Keys.Shift | Keys.U},
            {"Exact microphone phrases", Keys.Control | Keys.Shift | Keys.X},
            {"Open saved reading", Keys.Alt | Keys.Shift | Keys.O},
            {"Normal speed (100%)", Keys.Control | Keys.Alt | Keys.Shift | Keys.D5},
            {"Current playback speed", Keys.Control | Keys.Shift | Keys.F8},
            {"Volume up 10%", Keys.Control | Keys.Alt | Keys.Oemplus},
            {"Volume down 10%", Keys.Control | Keys.Alt | Keys.OemMinus},
            {"Mute or unmute playback", Keys.Control | Keys.Alt | Keys.Space},
            {"Current playback volume", Keys.Control | Keys.Alt | Keys.OemPeriod},
            {"Play checked parts (M)", Keys.Control | Keys.Shift | Keys.M},
            {"Copy current explanation (Ctrl+C in score)", Keys.Control | Keys.Shift | Keys.E},
        };
        private readonly List<ReaderShortcutAction> readerShortcutActions=new List<ReaderShortcutAction>();
        private string ShortcutSettingsPath { get { return ShortcutSettingsPathOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AccessibleGuitarTabReader","keyboard-shortcuts.json"); } }
        private static FileCommandDropDown InstallFileCommandsMenu(ToolStripMenuItem file,
            ToolStripMenuItem choosePart, ToolStripMenuItem showSaved,
            ToolStripMenuItem copySaved, ToolStripMenuItem exportCopy, ToolStripMenuItem exportBraille)
        {
            var result = new FileCommandDropDown(new Dictionary<char, ToolStripMenuItem> {
                { 'T', choosePart }, { 'H', showSaved }, { 'Y', copySaved },
                { 'W', exportCopy }, { 'U', exportBraille }
            });
            var items = file.DropDownItems.Cast<ToolStripItem>().ToArray();
            file.DropDownItems.Clear();
            result.Items.AddRange(items);
            return result;
        }
        private void AssignDirectReaderShortcuts(MenuStrip menu)
        {
            CollectReaderShortcuts(menu.Items,"");
            var saved=ReaderShortcutStore.Load(ShortcutSettingsPath);
            // Preserve user assignments saved under the former selected-staff labels.
            foreach (var rename in new[] {
                new { Old = "Navigate > Piano staff > Previous beat on selected staff", Current = "Navigate > Piano staff > Previous written note or rest on selected staff" },
                new { Old = "Navigate > Piano staff > Next beat on selected staff", Current = "Navigate > Piano staff > Next written note or rest on selected staff" }
            })
            {
                int key;
                if (!saved.ContainsKey(rename.Current) && saved.TryGetValue(rename.Old, out key))
                    saved[rename.Current] = key;
            }
            // Keep keys users assigned to menu entries retired in 1.0.65.
            // The aliases are not in the visible menu or command palette, but
            // remain editable in Keyboard shortcuts when a saved key exists.
            RegisterRetiredMenuShortcuts(saved);
            // Shortcut actions are collected before their visible menu moves.
            // Accept saved IDs from the current layout and earlier Help layouts.
            foreach (var route in new[] {
                new { Collected = "Help > Help for focused control", Saved = new[] { "Help > Keyboard > Help for focused control", "Keyboard > Help for focused control", "Help > Keyboard help" } },
                new { Collected = "Help > Complete keyboard reference", Saved = new[] { "Help > Keyboard commands", "Help > Keyboard > Complete keyboard reference", "Keyboard > Complete keyboard reference", "Help > Keyboard shortcuts" } },
                new { Collected = "Help > Customize keyboard shortcuts...", Saved = new[] { "Settings > Keyboard > Customize keyboard shortcuts...", "Help > Keyboard > Customize keyboard shortcuts...", "Keyboard > Customize keyboard shortcuts...", "Help > Customize keyboard shortcuts..." } }
            })
            {
                int key;
                foreach (string previous in route.Saved)
                    if (saved.TryGetValue(previous, out key))
                    {
                        saved[route.Collected] = key;
                        break;
                    }
            }
            int paletteKey;
            if (!saved.ContainsKey("Help > Find a command...") &&
                (saved.TryGetValue("Keyboard > Find a command...", out paletteKey) ||
                 saved.TryGetValue("Help > Command palette...", out paletteKey)))
                saved["Help > Find a command..."] = paletteKey;
            int beatDetailsKey;
            if (saved.TryGetValue("Settings > Reading > Skip Beat attributes now...", out beatDetailsKey))
                saved["Navigate > Skip Beat attributes"] = beatDetailsKey;
            int fullBeatKey;
            if (!saved.ContainsKey("Navigate > Go to Beat attributes") &&
                (saved.TryGetValue("Navigate > Full description of beat", out fullBeatKey) ||
                 saved.TryGetValue("Navigate > Full description of beat (G)", out fullBeatKey)))
                saved["Navigate > Go to Beat attributes"] = fullBeatKey;
            // JAWS uses Ctrl+Shift+F11 for System Tray Contents. Migrate the
            // former factory speed key while leaving other custom keys alone.
            int previousSpeedKey;
            if (saved.TryGetValue("Playback > Current playback speed", out previousSpeedKey) &&
                previousSpeedKey == (int)(Keys.Control | Keys.Shift | Keys.F11))
                saved["Playback > Current playback speed"] = (int)(Keys.Control | Keys.Shift | Keys.F8);
            const string repairId="File > Repair with AI...";
            int oldRepair;
            if(!saved.ContainsKey(repairId)&&saved.TryGetValue("File > Remediate current file with AI...",out oldRepair))
                saved[repairId]=oldRepair;
            string legacyNext="Navigate > Next played note",newScore="File > New score...";
            int priorNext;
            if(saved.TryGetValue(legacyNext,out priorNext)&&priorNext==(int)(Keys.Control|Keys.Shift|Keys.N)){
                saved.Remove(legacyNext);
                int priorNew;if(saved.TryGetValue(newScore,out priorNew)&&priorNew==0)saved.Remove(newScore);
            }
            foreach(var optional in readerShortcutActions.Where(a=>a.BasicKey==Keys.None))optional.Key=Keys.None;
            // Saved assignments take precedence over new optional defaults.
            foreach(var action in readerShortcutActions.Where(a=>a.BasicKey==Keys.None)
                .OrderByDescending(a=>saved.ContainsKey(a.Id)))
            { int value; Keys desired=saved.TryGetValue(action.Id,out value)?(Keys)value:action.DefaultKey; if(action.Id.StartsWith("Practice > ") && action.Id.IndexOf("loop",StringComparison.OrdinalIgnoreCase)>=0 && (desired&Keys.Modifiers)==(Keys.Control|Keys.Alt|Keys.Shift) && ((desired&Keys.KeyCode)==Keys.D0 || (desired&Keys.KeyCode)==Keys.D1 || (desired&Keys.KeyCode)==Keys.D2 || (desired&Keys.KeyCode)==Keys.D9))desired=action.DefaultKey; if(IsNumberedBookmarkKey(desired)&&ReaderShortcutStore.Validate(readerShortcutActions,action,desired)!=null)desired=action.DefaultKey; if(ReaderShortcutStore.Validate(readerShortcutActions,action,desired)==null)action.Key=desired; }
            var duplicate=readerShortcutActions.Where(a=>a.Key!=Keys.None).GroupBy(a=>a.Key).FirstOrDefault(g=>g.Count()>1);
            if(duplicate!=null)throw new InvalidOperationException("Duplicate reader shortcut: "+ReaderShortcutAction.KeyText(duplicate.Key));
            ApplyReaderShortcuts();
        }
        private void RegisterRetiredMenuShortcuts(IDictionary<string,int> saved)
        {
            var retired = new[] {
                new { Id="Navigate > Describe current music > Read original source text", Run=(Action)FocusMusicSource },
                new { Id="Navigate > Describe current music > Read current notes and explanation", Run=(Action)FocusCurrentExplanation },
                new { Id="Navigate > Describe current music > Repeat current position", Run=(Action)(() => RunOfflineMenuCommand("repeat",false)) },
                new { Id="Navigate > Move through sections and strings > First measure", Run=(Action)(() => RunOfflineMenuCommand("first measure",true)) },
                new { Id="Practice > Compact notation key...", Run=(Action)ShowCompactNotationHelp },
                new { Id="Voice > AI teacher setup...", Run=(Action)ShowTeacherSetup }
            };
            foreach (var old in retired)
            {
                int key;
                if (!saved.TryGetValue(old.Id,out key) || key == 0) continue;
                Action run=old.Run;
                var item=NewMenuItem(old.Id.Substring(old.Id.LastIndexOf(" > ",StringComparison.Ordinal)+3),Keys.None,
                    delegate { run(); });
                readerShortcutActions.Add(new ReaderShortcutAction { Id=old.Id, Item=item });
                Disposed += delegate { item.Dispose(); };
            }
        }
        private void KeepFileShortcut(ToolStripMenuItem item)
        {
            string id = "File > " + VoiceControlNames.Legacy(item.Text);
            readerShortcutActions.Add(new ReaderShortcutAction { Id = id, Item = item });
            Disposed += delegate { item.Dispose(); };
        }
        private void CollectReaderShortcuts(ToolStripItemCollection items,string parent)
        {
            foreach(var item in items.OfType<ToolStripMenuItem>())
            {
                string caption=VoiceControlNames.Legacy(item.Text.Replace("&",""));
                string id=(parent.Length==0?"":parent+" > ")+caption;
                if(item.DropDownItems.OfType<ToolStripMenuItem>().Any())CollectReaderShortcuts(item.DropDownItems,id);
                else { Keys optional; Keys initial=item.ShortcutKeys!=Keys.None?item.ShortcutKeys:optionalReaderDefaults.TryGetValue(caption,out optional)?optional:Keys.None; readerShortcutActions.Add(new ReaderShortcutAction{Id=id,BasicKey=item.ShortcutKeys,DefaultKey=initial,Key=initial,Item=item}); }
            }
        }
        private void ApplyReaderShortcuts()
        {
            directReaderShortcuts.Clear();
            foreach(var action in readerShortcutActions)
            {
                action.Item.ShortcutKeys=action.Key; action.Item.ShowShortcutKeys=true;
                if(action.Id=="Navigate > Reader status")
                    action.Item.ShortcutKeyDisplayString=action.Key==Keys.None?
                        "Alt+N, R":ReaderShortcutAction.KeyText(action.Key);
                else if(action.Id=="Navigate > Find a marking...")
                    action.Item.ShortcutKeyDisplayString=action.Key==Keys.None?
                        "Alt+N, A":ReaderShortcutAction.KeyText(action.Key);
                if(action.Key != Keys.None && (action.BasicKey == Keys.None ||
                    settingsCommands.Contains(action.Item) || action.Item.Owner == null))
                    directReaderShortcuts.Add(action.Key, action.Item);
            }
        }
        private void CustomizeKeyboardShortcuts()
        {
            if(commandPalette!=null&&!commandPalette.IsDisposed)commandPalette.Close();
            using(var dialog=new ReaderShortcutSettingsForm(readerShortcutActions,ShortcutSettingsPath))
            {
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                foreach(var action in readerShortcutActions)action.Key=dialog.Actions.Single(a=>a.Id==action.Id).Key;
                ApplyReaderShortcuts(); ShortcutAccess.Menus(MainMenuStrip.Items,"");
                statusBox.Text="Your keyboard shortcuts are saved. Basic keys are unchanged. Use Ctrl+2 to return to the score.";statusBox.Focus();
            }
        }
        protected override void WndProc(ref Message msg)
        {
            if (msg.Msg == RawInputMessage && msg.WParam == IntPtr.Zero)
            {
                if (CanUseRawLoopClear()) ReadLoopClearRawInput(msg.LParam);
                else ResetRawLoopClear();
            }
            // Windows sends SC_KEYMENU after a bare Alt release or F10. The
            // default MenuStrip behavior remembers the last heading, so choose
            // File explicitly from every Reader control. Modified Alt shortcuts
            // carry a nonzero character and keep their existing command paths.
            if(msg.Msg==0x0112 && (msg.WParam.ToInt64()&0xFFF0)==0xF100 && msg.LParam==IntPtr.Zero &&
               MainMenuStrip!=null && MainMenuStrip.Visible && MainMenuStrip.Enabled)
            {
                if(MainMenuStrip.ContainsFocus || MainMenuStrip.Items.OfType<ToolStripMenuItem>().Any(i=>i.DropDown.Visible))
                {
                    foreach(var heading in MainMenuStrip.Items.OfType<ToolStripMenuItem>())
                        if(heading.DropDown.Visible)heading.HideDropDown();
                    if(eventList!=null && eventList.CanFocus)eventList.Focus();
                    return;
                }
                MainMenuStrip.Focus();
                var first=MainMenuStrip.Items.OfType<ToolStripMenuItem>().FirstOrDefault(i=>i.Available && i.Enabled);
                if(first!=null)first.Select();
                return;
            }
            base.WndProc(ref msg);
        }
        protected override bool ProcessCmdKey(ref Message msg,Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.O) || keyData == (Keys.Control | Keys.Shift | Keys.O))
            {
                QueueOpenDialog();
                return true;
            }
            if (keyData == (Keys.Control | Keys.S))
            {
                // The menu omits Save file until there is a reading, but the
                // established one-step Ctrl+S route remains available.
                SaveReadingWithFormat();
                return true;
            }
            if (keyData == (Keys.Alt | Keys.K) && MainMenuStrip != null)
            {
                var help = MainMenuStrip.Items.OfType<ToolStripMenuItem>().FirstOrDefault(i =>
                    i.DropDownItems.OfType<ToolStripMenuItem>().Any(command =>
                        command.Name == "HelpKeyboardCommands"));
                var keyboard = help == null ? null : help.DropDownItems.OfType<ToolStripMenuItem>()
                    .FirstOrDefault(i => i.Name == "HelpKeyboardCommands");
                if (keyboard != null && keyboard.Enabled)
                {
                    keyboard.PerformClick();
                    return true;
                }
            }
            if(MainMenuStrip!=null && MainMenuStrip.Items.OfType<ToolStripMenuItem>().Any(i=>i.DropDown.Visible))return base.ProcessCmdKey(ref msg,keyData);
            if(keyData==(Keys.Alt|Keys.W)){ReturnToComposer();return true;}
            if(braillePanelMenu!=null&&braillePanelMenu.Enabled&&keyData==braillePanelMenu.ShortcutKeys)
            {
                if(braillePanel.ContainsFocus)ReturnToReading();
                else OpenReaderBraillePanel();
                return true;
            }
            if(HandleReaderBrailleKey(keyData))return true;
            if(keyData==Keys.Escape && CancelWebTabImport())return true;
            if(TryPasteReading(keyData))return true;
            if (TryUseMusicalPartSelector(keyData) || TryMoveReadingTab(keyData) || TryReadBeatAttribute(keyData)) return true;
            if(keyData==Keys.Escape && (playbackPending != null || playbackPlan != null)){OnStopClick(this,EventArgs.Empty);return true;}
            if(eventList!=null && eventList.Focused && staticScoreRowsReady && (keyData==Keys.Up || keyData==Keys.Down))
            {
                eventList.MarkVerticalCommandKey(keyData);
                MoveStaticScoreVertical(keyData==Keys.Up?-1:1);
                return true;
            }
            // Score arrows are commands, not native ListView cursor movement.
            // Consume them before dispatch so the native control and its screen-reader
            // key hooks cannot also process the same horizontal navigation key.
            if(eventList!=null && eventList.Focused && (keyData==Keys.Left || keyData==Keys.Right))
            {
                eventList.MarkHorizontalCommandKey(keyData);
                string prefix="Navigate > "+(keyData==Keys.Left?"Previous":"Next")+" position";
                var command=readerShortcutActions.FirstOrDefault(a=>a.Id.StartsWith(prefix,StringComparison.Ordinal));
                if(command!=null && command.Item.Enabled)command.Item.PerformClick();
                else GoToAdjacentPosition(keyData==Keys.Left?-1:1);
                return true;
            }
            if(keyData==Keys.Escape && detailBox.ContainsFocus){eventList.Focus();return true;}
            ToolStripMenuItem item;
            if(directReaderShortcuts.TryGetValue(keyData,out item)&&item.Enabled)
            {
                if (keyData == ClearLoopKey && item == clearLoopMenu)
                    RecordLegacyLoopClear(GetMessageTime());
                // Piano staff actions remain available by their assigned direct
                // keys when the optional staff-label menu is hidden.
                if (item == focusStaff1Menu) { AnnounceReaderStatus(SelectPianoStaff("1")); return true; }
                if (item == focusStaff2Menu) { AnnounceReaderStatus(SelectPianoStaff("2")); return true; }
                item.PerformClick();
                return true;
            }
            // Keep the previous Windows key for users without the JAWS global
            // binding; a customized assignment to it takes precedence above.
            if (keyData == (Keys.Control | Keys.Shift | Keys.F11))
            {
                AnnounceReaderStatus("Playback speed " + playbackSpeed + " percent.");
                statusBox.Focus();
                return true;
            }
            // New factory quick keys run after customized assignments. Someone
            // who already assigned either key keeps that chosen action.
            if(keyData==Keys.F11){RunOfflineMenuCommand("where am i",false);return true;}
            if(keyData==(Keys.Control|Keys.F11)){RunOfflineMenuCommand("read tempo",false);return true;}
            return base.ProcessCmdKey(ref msg,keyData);
        }
    }
    public sealed class ReaderShortcutCaptureBox : TextBox
    {
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Keys code=keyData&Keys.KeyCode;
            if(code==Keys.Tab || code==Keys.Escape)return base.ProcessCmdKey(ref msg,keyData);
            OnKeyDown(new KeyEventArgs(keyData));
            return true;
        }
    }
    public sealed class ReaderShortcutSettingsForm : EscapeDialog
    {
        public readonly List<ReaderShortcutAction> Actions;
        private readonly string path;
        private readonly TextBox search,newKey,status;
        private readonly ListBox actions;
        private readonly Button assign,clear;
        private Keys pending;
        public ReaderShortcutSettingsForm(IEnumerable<ReaderShortcutAction> source,string storagePath)
        {
            Actions=source.Select(a=>a.Copy()).ToList();path=storagePath;
            Text="SpeakTab keyboard shortcut settings";AccessibleName=Text;Font=new Font("Segoe UI",10);Size=new Size(920,660);MinimumSize=new Size(740,520);StartPosition=FormStartPosition.CenterParent;
            var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=6,Padding=new Padding(12)};
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,90));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));Controls.Add(layout);
            layout.Controls.Add(new Label{AutoSize=true,MaximumSize=new Size(680,0),Text="Basic shortcuts stay assigned. The added reader defaults can be changed or cleared. Find an action, choose it with arrows, Tab to New shortcut and press your key combination. Tab to Assign. Save and close keeps changes; Cancel discards them. SpeakTab checks its own keys, but cannot detect your JAWS, NVDA or Windows custom keys. If another program uses your key, choose a different one."},0,0);
            search=new TextBox{Dock=DockStyle.Fill,AccessibleName="Find an action to customize"};layout.Controls.Add(search,0,1);
            actions=new ListBox{Dock=DockStyle.Fill,IntegralHeight=false,HorizontalScrollbar=true,AccessibleName="Actions and assigned keyboard shortcuts"};layout.Controls.Add(actions,0,2);
            var input=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Fill,WrapContents=true};input.Controls.Add(new Label{Text="New shortcut:",AutoSize=true});
            newKey=new ReaderShortcutCaptureBox{ReadOnly=true,Width=230,AccessibleName="New shortcut"};input.Controls.Add(newKey);
            assign=new Button{Text="&Assign",AutoSize=true,AccessibleName="Assign shortcut, Alt A"};clear=new Button{Text="&Clear selected shortcut",AutoSize=true,AccessibleName="Clear selected optional shortcut, Alt C"};input.Controls.Add(assign);input.Controls.Add(clear);layout.Controls.Add(input,0,3);
            status=new TextBox{ReadOnly=true,Multiline=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,AccessibleName="Shortcut assignment result",AccessibleRole=AccessibleRole.Text};layout.Controls.Add(status,0,4);
            var buttons=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Fill};var reset=new Button{Text="&Restore optional defaults",AutoSize=true,AccessibleName="Restore optional default shortcuts, Alt R"};var save=new Button{Text="&Save and close",AutoSize=true,AccessibleName="Save shortcuts and close, Alt S"};var cancel=new Button{Text="Cancel",AutoSize=true,DialogResult=DialogResult.Cancel,AccessibleName="Cancel shortcut changes"};buttons.Controls.AddRange(new Control[]{reset,save,cancel});layout.Controls.Add(buttons,0,5);CancelButton=cancel;
            search.TextChanged+=delegate{RefreshActions(null);};actions.SelectedIndexChanged+=delegate{var a=actions.SelectedItem as ReaderShortcutAction;bool editable=a!=null&&a.BasicKey==Keys.None;newKey.Enabled=assign.Enabled=clear.Enabled=editable;pending=Keys.None;newKey.Text="";status.Text=a==null?AppLocale.Text("shortcut.no.match","No matching actions."):a.BasicKey!=Keys.None?String.Format(AppLocale.Text("shortcut.basic.remains","Basic shortcut remains {0}. Choose another action to add your own key."),ReaderShortcutAction.KeyText(a.Key)):String.Format(AppLocale.Text("shortcut.current","{0}. Current shortcut: {1}."),a.DisplayId,ReaderShortcutAction.KeyText(a.Key));};
            newKey.KeyDown+=delegate(object sender,KeyEventArgs e){if(e.KeyCode==Keys.Tab||e.KeyCode==Keys.Escape)return;e.SuppressKeyPress=true;if(e.KeyCode==Keys.ControlKey||e.KeyCode==Keys.ShiftKey||e.KeyCode==Keys.Menu)return;pending=e.KeyData;newKey.Text=ReaderShortcutAction.KeyText(pending);};
            assign.Click+=delegate{var a=actions.SelectedItem as ReaderShortcutAction;if(a==null)return;string error=pending==Keys.None?AppLocale.Text("shortcut.press.first","Press the desired combination in New shortcut first."):ReaderShortcutStore.Validate(Actions,a,pending);if(error!=null){status.Text=error;status.Focus();return;}a.Key=pending;RefreshActions(a.Id);status.Text=String.Format(AppLocale.Text("shortcut.assigned","Assigned {0} to {1}. Save and close to keep it."),ReaderShortcutAction.KeyText(a.Key),a.DisplayId);status.Focus();};
            clear.Click+=delegate{var a=actions.SelectedItem as ReaderShortcutAction;if(a==null||a.BasicKey!=Keys.None)return;a.Key=Keys.None;RefreshActions(a.Id);status.Text=AppLocale.Text("shortcut.cleared","Shortcut cleared. Save and close to keep this change.");status.Focus();};
            reset.Click+=delegate{foreach(var a in Actions.Where(a=>a.BasicKey==Keys.None))a.Key=a.DefaultKey;RefreshActions(null);status.Text=AppLocale.Text("shortcut.restored","Optional default shortcuts are restored. Basic keys remain. Save and close to keep this reset, or Cancel to discard it.");status.Focus();};
            save.Click+=delegate{try{ReaderShortcutStore.Save(path,Actions);DialogResult=DialogResult.OK;Close();}catch(Exception e){status.Text=String.Format(AppLocale.Text("shortcut.not.saved","Shortcuts were not saved. {0}"),e.Message);status.Focus();}};
            Shown+=delegate{search.Focus();};RefreshActions(null);
        }
        private void RefreshActions(string selected)
        {
            actions.BeginUpdate();actions.Items.Clear();foreach(var a in Actions.Where(a=>a.DisplayId.IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0)){int n=actions.Items.Add(a);if(a.Id==selected)actions.SelectedIndex=n;}if(actions.SelectedIndex<0&&actions.Items.Count>0)actions.SelectedIndex=0;actions.EndUpdate();
        }
    }
}



