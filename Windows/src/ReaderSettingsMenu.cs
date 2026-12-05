using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    internal sealed class SettingsGroupDropDown : ToolStripDropDownMenu
    {
        private readonly ToolStripMenuItem heading;

        internal SettingsGroupDropDown(ToolStripMenuItem heading)
        {
            this.heading = heading;
        }

        internal static void Attach(ToolStripMenuItem heading)
        {
            var items = heading.DropDownItems.Cast<ToolStripItem>().ToArray();
            heading.DropDownItems.Clear();
            var dropDown = new SettingsGroupDropDown(heading);
            dropDown.Items.AddRange(items);
            heading.DropDown = dropDown;
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (keyData == Keys.Right)
            {
                var menu = heading.Owner as MenuStrip;
                if (menu != null)
                {
                    var top = menu.Items.OfType<ToolStripMenuItem>().ToArray();
                    int index = Array.IndexOf(top, heading);
                    if (index >= 0)
                    {
                        var next = top[(index + 1) % top.Length];
                        heading.HideDropDown();
                        next.Select();
                        next.ShowDropDown();
                        return true;
                    }
                }
            }
            return base.ProcessCmdKey(ref message, keyData);
        }
    }

    public partial class ReaderForm
    {
        internal const string SettingsHelpEnglish =
            "Press Alt+S in the Reader to open Settings. Press R for Reading, P for Playback and practice, " +
            "C for ChatGPT, Claude and Gemini, A for AI teacher, V for Voice control, K for Keyboard, S for Saved readings, W for the welcome guide, or L for Interface language. " +
            "With any first-level Settings group highlighted, Enter opens that group; Reading then selects Pitch-only reading. Right Arrow opens Help, the next top-level menu. " +
            "For note names in any interface language, press Alt+S, then R, then M and choose Do, Re, Mi or C, D, E. " +
            "Inside an opened Settings group, Left and Right Arrow keep their usual submenu behavior. Help > Find a command is Alt+H, then F, or Ctrl+Alt+P. " +
            "After you open a setting dialog, its named control has focus. Press Tab to read what it does and Shift+Tab to return. " +
            "Tab to Apply or Save to confirm a change, or press Escape to cancel the dialog.";

        // Translated at read time, so a language switch updates F1 help too.
        internal static string SettingsHelp { get { return Loc.T(SettingsHelpEnglish); } }

        private readonly System.Collections.Generic.HashSet<ToolStripMenuItem> settingsCommands =
            new System.Collections.Generic.HashSet<ToolStripMenuItem>();
        private ToolStripMenuItem chatConnectSetting, chatModelSetting, chatRefreshSetting;

        private void AddReaderSettingsMenu(MenuStrip menu, ToolStripMenuItem navigate, ToolStripMenuItem playback,
            ToolStripMenuItem practice, ToolStripMenuItem voice, ToolStripMenuItem chat, ToolStripMenuItem help)
        {
            var settings = new ToolStripMenuItem("&Settings");
            settings.AccessibleDescription = "Enter opens a highlighted Settings group; Reading then selects Pitch-only reading. Right Arrow on the first-level Settings list opens Help, the next top-level menu. Help > Find a command is Alt+H, then F, or Ctrl+Alt+P.";
            var reading = new ToolStripMenuItem("&Reading");
            var sound = new ToolStripMenuItem("&Playback and practice");
            var writtenChat = new ToolStripMenuItem("&ChatGPT, Claude and Gemini");
            var teacher = new ToolStripMenuItem("&AI teacher");
            var speech = new ToolStripMenuItem("&Voice control");
            settings.DropDownItems.AddRange(new ToolStripItem[] { reading, sound, writtenChat, teacher, speech });

            AddSetting(reading, navigate, "Pitch-only reading", () => recallStyleNavigation);
            AddSetting(reading, navigate, "Show staff and voice labels", () => showStaffAndVoiceLabels);
            var pitchSource = FindSettingCommand(navigate, "Pitch labels");
            var pitchChoices = PitchLabels.Select(label => FindSettingCommand(pitchSource, label)).ToArray();
            AddSettingsAction(reading, "Pitch labels...", SettingNotes("Pitch labels"), () =>
            {
                using (var dialog = new ReaderSettingDialog("Pitch labels", SettingNotes("Pitch labels"),
                    choices: PitchLabels, selectedIndex: (int)pitchLabelMode))
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                        pitchChoices[dialog.SelectedIndex].PerformClick();
            }, inlineHelp: true);
            foreach (var command in pitchChoices) MoveToSettings(command);
            pitchSource.Owner.Items.Remove(pitchSource);
            Disposed += delegate { pitchSource.Dispose(); };
            AddSetting(reading, practice, "Concise explanations", () => conciseReading);
            AddSetting(reading, practice, "Compact string-fret pairs (2-0 = string 2 open)",
                () => CompactPairsActive, Loc.T("Compact string-fret pairs"));
            AddSetting(reading, practice, "Skip empty measures during navigation", () => skipEmptyMeasures);
            AddSettingsAction(reading, "&Nashville numbers...",
                "Choose Off, Use written major key, or an explicit major tonic for Nashville numbers in this reading. Printed chord names remain beside the numbers. Use a chosen tonic when the source has no written major key.",
                ShowNashvilleNumbers, inlineHelp: true);
            AddSetting(reading, navigate, "Skip Beat attributes", caption: "Skip &Beat attributes now");
            var noteNames = NewMenuItem(AppLocale.Language == "it-IT"
                ? "No&mi delle note... — Alt+S, poi R, poi M"
                : "Note na&mes... — Alt+S, then R, then M", Keys.None, delegate { ChooseNoteNames(); });
            noteNames.Name = "NoteNameStyle";
            noteNames.AccessibleDescription = AppLocale.Language == "it-IT"
                ? "Tasti del menu Alt+S, poi R, poi M. Scegli Do, Re, Mi o C, D, E per i nomi delle note nelle descrizioni. La scelta è indipendente dalla lingua dell'interfaccia."
                : "Menu keys Alt+S, then R, then M. Choose Do, Re, Mi or C, D, E for note names in descriptions. This is independent of interface language.";
            reading.DropDownItems.Add(noteNames);

            AddSetting(sound, playback, "Playback settings", caption: "Speed, tempo and instrument sound...");
            AddSettingsAction(sound, "Default speed, tempo and guitar options...",
                SettingNotes("Default speed, tempo and guitar options..."), ShowPracticePlaybackDefaults, inlineHelp: true);
            AddSettingsAction(sound, "Apply playback defaults to this reading",
                SettingNotes("Apply playback defaults to this reading"), delegate
            {
                StopPlayback();
                gradualSpeed.Disable();
                gradualSpeedNotice = "";
                ApplyPracticePlaybackDefaults();
                AnnounceReaderStatus(String.Format(Loc.T("Playback defaults applied to this reading. Speed {0} percent."), playbackSpeed));
            });
            AddSetting(sound, playback, "Follow playback", () => followPlayback);
            AddSetting(sound, playback, "Play notes as you move", () => previewNavigation);
            AddSetting(sound, practice, "Four-beat count-in before playback", () => countInEnabled);
            var banks = new ToolStripMenuItem("Reader SoundFont");
            sound.DropDownItems.Add(banks);
            AddSetting(banks, playback, "Use automatic SoundFont", () => readerSoundFontPreference.Length == 0, select: true);
            AddSetting(banks, playback, "Choose SoundFont file...");
            AddSetting(banks, playback, "Use built-in sounds", () => readerSoundFontPreference == BuiltInSoundFontPreference, select: true);
            var acoustic = new ToolStripMenuItem("Built-in acoustic guitar sound");
            sound.DropDownItems.Add(acoustic);
            var acousticSource = FindSettingCommand(playback, "Acoustic guitar sound");
            AddSetting(acoustic, acousticSource, "SoundFont acoustic guitar", () => !originalAcousticGuitar, select: true);
            AddSetting(acoustic, acousticSource, "Original acoustic guitar", () => originalAcousticGuitar, select: true);
            acousticSource.Owner.Items.Remove(acousticSource);
            Disposed += delegate { acousticSource.Dispose(); };
            AddSetting(sound, playback, "Playback parts...");
            var midiFootPedal = FindSettingCommand(playback, "MIDI foot pedal control...");
            MoveToSettings(midiFootPedal);
            midiFootPedal.AccessibleDescription = "Choose a MIDI input, select an action, then press Learn selected action and the pedal. Save to enable or disable pedal control. Ctrl+Alt+F7 opens this setting directly. Keyboard shortcuts stay available.";
            sound.DropDownItems.Add(midiFootPedal);
            MoveToSettings(FindSettingCommand(playback, "Choose instrument sound..."));

            var localSetting = AddSetting(speech, voice, "Voice control settings", caption: "Local voice command settings");
            var teacherSetting = AddSetting(teacher, voice, "Voice settings", caption: "AI teacher voice and key setup");
            var teacherVoice = FindSettingCommand(voice, "Choose AI voice");
            MoveToSettings(teacherVoice);
            var teacherProfile = AddSetting(teacher, voice, "Teacher profile and spoken onboarding...");
            AddSetting(teacher, voice, "Add alternate lesson reference file...", caption: "Add lesson reference file");
            var chatSpeech = AddSetting(writtenChat, voice, "Speak ChatGPT answers on/off", caption: "S&peak written answers on/off");
            var chatDictation = AddSetting(writtenChat, voice, "Restart ChatGPT dictation after replies", caption: "Restart written question dictati&on after replies");
            chatModelSetting = AddSetting(writtenChat, chat, "Choose model", caption: "C&hoose written answer model");
            chatConnectSetting = AddSetting(writtenChat, chat, "Connect ChatGPT", caption: "Con&nect ChatGPT for questions and repair");
            chatRefreshSetting = AddSetting(writtenChat, chat, "Refresh models", caption: "&Refresh selected answer models");
            var oldVoiceSettings = LegacyMenuDropDown.Attach(speech);
            oldVoiceSettings.Keep('L', localSetting);
            oldVoiceSettings.Keep('A', teacherSetting);
            oldVoiceSettings.Keep('C', teacherVoice);
            oldVoiceSettings.Keep('T', teacherProfile);
            oldVoiceSettings.Keep('S', chatSpeech);
            oldVoiceSettings.Keep('O', chatDictation);
            oldVoiceSettings.Keep('H', chatModelSetting);
            oldVoiceSettings.Keep('N', chatConnectSetting);
            AddSettingsAction(settings, "Set up &Braille for JAWS...", SettingNotes("Set up Braille for JAWS..."),
                () => JawsBrailleSupport.Install(this));

            var welcome = NewMenuItem("Show &welcome guide at startup...", Keys.None, delegate
            {
                string path = WelcomePreferences.DefaultPath;
                using (var dialog = new ReaderSettingDialog("Show welcome guide at startup",
                    SettingNotes("Show welcome guide at startup"), current: WelcomePreferences.ShowEveryTime(path),
                    offerWelcome: true))
                {
                    var result = dialog.ShowDialog(this);
                    if (dialog.OpenWelcomeNow) { ShowWelcome(false); return; }
                    if (result != DialogResult.OK) return;
                    bool show = dialog.IsChecked;
                    bool saved = WelcomePreferences.Save(path, show);
                    AnnounceReaderStatus(saved ? (show ? Loc.T("Welcome guide will open at startup.") :
                        Loc.T("Welcome guide at startup is off.")) : Loc.T("The welcome guide preference could not be saved."));
                }
            });
            welcome.AccessibleDescription = SettingNotes("Show welcome guide at startup");
            settings.DropDownOpening += delegate { welcome.Checked = WelcomePreferences.ShowEveryTime(WelcomePreferences.DefaultPath); };
            settings.DropDownItems.Add(welcome);

            var language = new ToolStripMenuItem("Language / 语言(&L)") { Name = "InterfaceLanguage" };
            language.AccessibleDescription = "Choose the display language. English, Italian, or Chinese (Simplified). Italian takes effect the next time SpeakTab opens.";
            var englishChoice = NewMenuItem("English (&E)", Keys.None, delegate { SelectInterfaceLanguage("en-US"); });
            var italianChoice = NewMenuItem("Italiano (&I)", Keys.None, delegate { SelectInterfaceLanguage("it-IT"); });
            var chineseChoice = NewMenuItem("中文（简体）(&Z)", Keys.None, delegate { SelectInterfaceLanguage("zh-CN"); });
            language.DropDownItems.Add(englishChoice);
            language.DropDownItems.Add(italianChoice);
            language.DropDownItems.Add(chineseChoice);
            language.DropDownOpening += delegate
            {
                englishChoice.Checked = AppLocale.Language == "en-US";
                italianChoice.Checked = AppLocale.Language == "it-IT";
                chineseChoice.Checked = AppLocale.Language == "zh-CN";
            };
            settings.DropDownItems.Add(language);

            SettingsGroupDropDown.Attach(settings);

            menu.Items.Insert(menu.Items.IndexOf(help), settings);
        }

        private static ToolStripMenuItem FindSettingCommand(ToolStripMenuItem source, string caption)
        {
            return source.DropDownItems.OfType<ToolStripMenuItem>().Single(item =>
                Regex.Replace(item.Text.Replace("&", ""), @" \([A-Z0-9]\)(?=\.{3}|$)", "") == caption);
        }

        private void MoveToSettings(ToolStripMenuItem original)
        {
            original.Owner.Items.Remove(original);
            settingsCommands.Add(original);
            Disposed += delegate { original.Dispose(); };
        }

        private ToolStripMenuItem AddSetting(ToolStripMenuItem parent, ToolStripMenuItem original, string name,
            Func<bool> isChecked = null, string caption = null, bool select = false)
        {
            var command = FindSettingCommand(original, name);
            MoveToSettings(command);
            string title = (caption ?? name).Replace("&", "").TrimEnd('.');
            string description = SettingNotes(name);
            var option = NewMenuItem((caption ?? name).TrimEnd('.') + "...", Keys.None, delegate
            {
                if (name == "Playback settings" || name == "Voice settings" || name == "Choose AI voice" || name == "Refresh models" || name == "Add alternate lesson reference file...") { command.PerformClick(); return; }
                bool? current = isChecked == null || select ? (bool?)null : isChecked();
                using (var dialog = new ReaderSettingDialog(title, description, current: current))
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    if (current.HasValue && current.Value == dialog.IsChecked) return;
                    if (command.CheckOnClick && current.HasValue) command.Checked = current.Value;
                    command.PerformClick();
                }
            });
            option.AccessibleDescription = description;
            option.ShortcutKeyDisplayString = command.ShortcutKeys == Keys.None ? "" :
                ReaderShortcutAction.KeyText(command.ShortcutKeys);
            parent.DropDownOpening += delegate
            {
                option.Enabled = command.Enabled;
                if (isChecked != null) option.Checked = isChecked();
                option.ShortcutKeyDisplayString = command.ShortcutKeys == Keys.None ? "" :
                    ReaderShortcutAction.KeyText(command.ShortcutKeys);
            };
            parent.DropDownItems.Add(option);
            return option;
        }

        private void AddSettingsAction(ToolStripMenuItem parent, string title, string explanation, Action action,
            bool inlineHelp = false)
        {
            var item = NewMenuItem(title, Keys.None, delegate
            {
                if (inlineHelp) { action(); return; }
                using (var dialog = new ReaderSettingDialog(title.Replace("&", "").TrimEnd('.'), explanation))
                    if (dialog.ShowDialog(this) == DialogResult.OK) action();
            });
            item.AccessibleDescription = explanation;
            parent.DropDownItems.Add(item);
        }

        private static string SettingNotes(string name)
        {
            switch (name)
            {
                case "Pitch-only reading": return "Put pitch first and use fewer words on each note. From the score, Tab still reads the full Beat attributes. SpeakTab remembers this preference.";
                case "Show staff and voice labels": return "Identify written hands, staves or separate musical lines. This is useful when reading two-hand piano or independent rhythms. It starts off and is remembered.";
                case "Pitch labels": return "Sounding pitch names the actual octave you hear, like the name of the same note played on a piano. A guitar's low open E sounds E2. Guitar staff octave names that same guitar note E3, one octave higher, as traditional guitar staff notation writes it. As supplied follows the file's pitch labels. This remembered choice changes spoken and Braille labels, not playback.";
                case "Concise explanations": return "Use a shorter explanation at Ctrl+3. From the score, Tab still opens Beat attributes. SpeakTab remembers this preference.";
                case "Compact string-fret pairs (2-0 = string 2 open)": return "Read supplied guitar strings and frets as pairs. The first number is the string, counted from the thinnest as string 1; the second is its fret. 1-0 means string 1 open, 2-3 means string 2 at fret 3, and x means muted. Several pairs at one position sound together. Use Ctrl+3 for the current explanation or Tab from the score for full Beat attributes. SpeakTab remembers this preference.";
                case "Skip empty measures during navigation": return "Skip bars with no notes during normal navigation. Ctrl+G can still jump to them. The score and its timing are preserved. SpeakTab remembers this preference.";
                case "Skip Beat attributes": return "Continue to jump past Beat attributes to Musical part when available; otherwise return to the score. This acts once. F3 does the same immediately. Ordinary Tab from the score still opens Beat attributes.";
                case "Playback settings": return "Adjust the current reading. Playback speed is a percentage. Practice tempo is used where there is no written tempo. Instrument sound changes what you hear. Apply uses the choices now. Ctrl+S can save them with a reopenable reading.";
                case "Default speed, tempo and guitar options...": return "Set the speed, fallback tempo, steady down-strums and enhanced guitar option for new readings. Tab to Save defaults. A previously saved reading uses its own settings.";
                case "Apply playback defaults to this reading": return "Copy your saved playback defaults into the score you have open. Use this when you want a saved reading to use those values. Ctrl+S can save the change with the reading.";
                case "Follow playback": return "Move the reading position as the music plays. Turn it off to hold your place while listening. SpeakTab remembers this preference.";
                case "Play notes as you move": return "Hear a short preview when you move to a note or chord. Turn it off to navigate quietly. Ctrl+P still starts continuous playback. SpeakTab remembers this preference.";
                case "Four-beat count-in before playback": return "Hear four beats before the music so you have time to get ready. SpeakTab remembers this preference.";
                case "Use automatic SoundFont": return "Use SpeakTab's included Airfont 380 Final sound bank when available, with built-in sounds as fallback. Instrument sound Automatic separately follows the score's instrument. Neither choice adds notes or parts. This choice is remembered.";
                case "Choose SoundFont file...": return "Continue to open a General MIDI SoundFont file with the .sf2 extension. SpeakTab remembers the file's location for next time.";
                case "Use built-in sounds": return "Use SpeakTab's included instrument sounds. For acoustic guitar, Built-in acoustic guitar sound chooses between the SoundFont guitar and SpeakTab's original recording. This changes how existing notes sound; it does not add notes or parts. This choice is remembered.";
                case "SoundFont acoustic guitar": return "Hear acoustic guitar from SpeakTab's built-in SoundFont. Choose Use built-in sounds first; otherwise this guitar choice will not affect playback. It changes sound only, not notes or parts. The choice is remembered.";
                case "Original acoustic guitar": return "Hear SpeakTab's original acoustic guitar recording. Choose Use built-in sounds first; otherwise this guitar choice will not affect playback. It changes sound only, not notes or parts. The choice is remembered.";
                case "Playback parts...": return "Choose the instruments for a checked-parts mix. Use Up or Down Arrow to highlight a part and Space to check it. Tab reaches All parts, Other parts, Solo highlighted part, Mute highlighted part, Clear all, OK and Cancel; press Space on a named button. At least one part must be checked for OK. OK saves the mix without playing. Ctrl+Shift+M plays it; Ctrl+P plays the reading part or pauses and resumes an active mix. Escape cancels the chooser in one step. Ctrl+T chooses the part you read.";
                case "Voice control settings": return "Choose the microphone and review the optional wake phrase for local spoken commands. Help > Voice control phrases lists accepted commands.";
                case "Voice settings": return "Open one AI teacher setup dialog for the masked API key, Remember checkbox, voice, microphone and speech speed. Save applies the setup; Cancel keeps the earlier setup. Ctrl+Shift+K opens this dialog at the key. F8 starts the teacher and F9 ends it.";
                case "Add alternate lesson reference file...": return "Choose an optional reference file for the current AI teacher lesson. Ctrl+Alt+F opens the same chooser. This does not start the teacher or its microphone.";
                case "Choose AI voice": return "Choose the speaking voice for the optional conversational AI teacher. This is separate from naming the teacher in Teacher profile. Ctrl+Shift+K opens the provider access key; F8 starts the teacher.";
                case "Teacher profile and spoken onboarding...": return "Tell the optional AI teacher about your instrument, experience and learning preferences. Complete the profile with the keyboard or spoken interview. AI teacher voice and key setup in this Settings group chooses the voice and microphone. F8 starts the teacher; F9 ends it.";
                case "Speak ChatGPT answers on/off": return "Choose whether SpeakTab reads written ChatGPT, Claude or Gemini replies aloud. F6 focuses the answer so you can read it with your screen reader or Braille display.";
                case "Restart ChatGPT dictation after replies": return "Decide whether to reopen the microphone after a reply when you were already dictating. Leave off to start dictation yourself each time.";
                case "Choose model": return "Choose an available model for the selected ChatGPT, Claude or Gemini written-question service. Ctrl+Alt+J in the question window changes service; Ctrl+Alt+M focuses its model list. The in-app repair window has its own model choice.";
                case "Connect ChatGPT": return "Sign in to your ChatGPT account for written questions and the default in-app score repair option. F4 opens the same connection. The live AI teacher uses a separate API key under Settings > AI teacher.";
                case "Refresh models": return "Reload models for the selected ChatGPT account, Claude API key or Gemini API key in the written-question window. This does not send a question or change the AI teacher.";
                case "Customize keyboard shortcuts...": return "Review the command list and change editable shortcuts. Save the assignments to use them again. Alt+S, then K, then M opens the shortcut editor.";
                case "Set up Braille for JAWS...": return "Install SpeakTab's music Braille script for JAWS 2026 or 2027. After setup, reopen SpeakTab. In a lesson, turn on Use computer Braille display if the cells do not display directly. NVDA users can choose their output table without running this JAWS setup.";
                case "Show welcome guide at startup": return "Uncheck Show welcome guide at startup to go directly to the Reader on future launches. To read the introduction later, press Alt+S, then W in the Reader; Tab to Open welcome guide now and press Space.";
                default: throw new ArgumentException("Missing setting explanation for " + name);
            }
        }
    }

    internal sealed class ReaderSettingDialog : EscapeDialog
    {
        private readonly CheckBox toggle;
        private readonly ComboBox choices;
        internal bool OpenWelcomeNow { get; private set; }

        internal bool IsChecked { get { return toggle.Checked; } }
        internal int SelectedIndex { get { return choices.SelectedIndex; } }

        internal ReaderSettingDialog(string title, string explanation, bool? current = null,
            string[] choices = null, int selectedIndex = 0, bool offerWelcome = false)
        {
            Text = AccessibleName = title;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(650, 325);
            MinimumSize = new Size(490, 250);
            var layout = new TableLayoutPanel { ColumnCount = 1, RowCount = 3, Dock = DockStyle.Fill, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var apply = new Button { Text = "&Apply", DialogResult = DialogResult.OK, AutoSize = true, TabIndex = 0 };
            Control setting;
            if (choices != null)
            {
                this.choices = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = title,
                    Dock = DockStyle.Top, TabIndex = 0 };
                this.choices.Items.AddRange(choices);
                this.choices.SelectedIndex = selectedIndex;
                setting = this.choices;
            }
            else if (current.HasValue)
            {
                toggle = new CheckBox { Text = title, AutoSize = true, Checked = current.Value, TabIndex = 0 };
                setting = toggle;
            }
            else
            {
                apply.Text = "&Continue";
                setting = apply;
            }

            var help = CreateExplanation(title, explanation);
            help.TabIndex = 1;
            var buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, TabIndex = 2 };
            if (!ReferenceEquals(setting, apply)) buttons.Controls.Add(apply);
            if (offerWelcome)
            {
                var openWelcome = new Button { Text = "Open welcome guide now", AutoSize = true, TabIndex = 1 };
                openWelcome.Click += delegate { OpenWelcomeNow = true; DialogResult = DialogResult.Cancel; Close(); };
                buttons.Controls.Add(openWelcome);
            }
            var cancel = new Button { Text = "&Cancel", DialogResult = DialogResult.Cancel, AutoSize = true, TabIndex = offerWelcome ? 2 : 1 };
            buttons.Controls.Add(cancel);
            layout.Controls.Add(setting, 0, 0);
            layout.Controls.Add(help, 0, 1);
            layout.Controls.Add(buttons, 0, 2);
            Controls.Add(layout);
            AcceptButton = apply;
            CancelButton = cancel;
            Shown += delegate { setting.Focus(); };
            // Translate title, toggle/choices and buttons now; the English
            // texts above are what Loc stores as restore originals.
            Loc.ApplyToForm(this);
        }

        internal static TextBox CreateExplanation(string title, string explanation)
        {
            return new TextBox { AccessibleName = title + " explanation", Text = explanation, Multiline = true,
                ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Height = 46 };
        }
    }
}
