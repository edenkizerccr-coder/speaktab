using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed class TeacherVoiceSetupDialog : EscapeDialog
    {
        private readonly TextBox key;
        private readonly CheckBox remember;
        private readonly ComboBox voice;
        private readonly ComboBox microphone;
        private readonly ComboBox speed;
        private readonly TextBox status;
        private readonly Button save;

        public string KeyText { get { return key.Text.Trim(); } }
        public bool RememberKey { get { return remember.Checked; } }
        public string VoiceName { get { return Convert.ToString(voice.SelectedItem); } }
        public string MicrophoneName { get { return Convert.ToString(microphone.SelectedItem); } }
        public int SpeedIndex { get { return speed.SelectedIndex; } }

        public TeacherVoiceSetupDialog(string currentKey, bool rememberKey,
            VoicePreferences preferences, string focusTarget = "key")
        {
            Text = AccessibleName = "AI teacher voice and key setup";
            AccessibleDescription = "Set the AI teacher API key, whether to remember it, voice, microphone and speech speed. Save applies the choices; Cancel keeps the earlier setup.";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(720, 460);
            MinimumSize = new Size(560, 390);
            Font = new Font("Segoe UI", 10F);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), ColumnCount = 1, RowCount = 9 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(layout);
            layout.Controls.Add(new Label { Text = "AI teacher API access key:", AutoSize = true });
            key = new TextBox { Text = currentKey ?? "", UseSystemPasswordChar = true,
                Dock = DockStyle.Top, AccessibleName = "AI teacher API access key" };
            layout.Controls.Add(key);
            remember = new CheckBox { Text = "Remember this AI teacher key securely on this Windows account",
                Checked = rememberKey, AutoSize = true, AccessibleName = "Remember AI teacher API access key" };
            layout.Controls.Add(remember);
            var choiceRow = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = true };
            choiceRow.Controls.Add(new Label { Text = "AI voice:", AutoSize = true });
            voice = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120,
                AccessibleName = "AI teacher voice", Tag = "LocNoTranslate" };
            voice.Items.AddRange(new object[] { "marin", "cedar", "coral", "sage", "nova", "ash" });
            voice.SelectedIndex = Math.Max(0, voice.Items.IndexOf(preferences == null ? "marin" : preferences.Voice));
            choiceRow.Controls.Add(voice);
            choiceRow.Controls.Add(new Label { Text = "Teacher microphone:", AutoSize = true });
            microphone = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220,
                AccessibleName = "AI teacher microphone", Tag = "LocNoTranslate" };
            microphone.Items.Add("Windows default microphone");
            try { foreach (string name in LiveVoiceAudio.Microphones()) microphone.Items.Add(name); }
            catch { }
            microphone.SelectedIndex = Math.Max(0, microphone.Items.IndexOf(
                preferences == null ? "Windows default microphone" : preferences.Microphone));
            choiceRow.Controls.Add(microphone);
            choiceRow.Controls.Add(new Label { Text = "Speech speed:", AutoSize = true });
            speed = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 95,
                AccessibleName = "AI teacher speech speed", Tag = "LocNoTranslate" };
            speed.Items.AddRange(new object[] { "1.0x", "1.25x", "1.5x", "1.75x", "2.0x" });
            speed.SelectedIndex = Math.Max(0, Math.Min(speed.Items.Count - 1,
                preferences == null ? 1 : preferences.Speed));
            choiceRow.Controls.Add(speed);
            layout.Controls.Add(choiceRow);
            layout.Controls.Add(new Label { Text = "The ChatGPT account sign-in for written questions is separate. Saving here does not start the teacher microphone.",
                AutoSize = true, MaximumSize = new Size(650, 0) });
            status = new TextBox { ReadOnly = true, BorderStyle = BorderStyle.None, Dock = DockStyle.Top,
                AccessibleName = "AI teacher setup status", Text = "Review the choices, then Save or Cancel." };
            layout.Controls.Add(status);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
            save = new Button { Text = "Save", AutoSize = true };
            save.Click += delegate {
                if (remember.Checked && KeyText.Length == 0) {
                    status.Text = Loc.T("Enter the AI teacher key, or uncheck Remember before saving.");
                    key.Focus(); return;
                }
                DialogResult = DialogResult.OK;
                Close();
            };
            buttons.Controls.Add(save);
            var cancel = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
            buttons.Controls.Add(cancel);
            layout.Controls.Add(buttons);
            AcceptButton = save;
            CancelButton = cancel;
            Shown += delegate {
                if (focusTarget == "voice") voice.Focus();
                else if (focusTarget == "save") save.Focus();
                else if (focusTarget == "microphone") microphone.Focus();
                else key.Focus();
            };
            // Voice/microphone/speed items are programmatic keys (see the
            // LocNoTranslate tags above); only labels and buttons translate.
            Loc.ApplyToForm(this);
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Alt | Keys.K)) { save.PerformClick(); return true; }
            return base.ProcessCmdKey(ref message, keyData);
        }
    }
}
