using System;
using System.Drawing;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed class HarmonicaTabImportForm : Form
    {
        private readonly ComboBox key = new ComboBox();
        private readonly TextBox explanation = new TextBox();
        private readonly TextBox tab = new TextBox();
        private readonly Button import = new Button();
        private readonly Button cancel = new Button();

        public string ImportText { get { return HarmonicaTabLoader.WithKey(tab.Text, key.Text); } }

        public HarmonicaTabImportForm() : this(null) { }

        public HarmonicaTabImportForm(string initialText)
        {
            Text = String.IsNullOrWhiteSpace(initialText) ? "Read harmonica tab" : "Read tab text — choose harmonica key";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(720, 520);
            MinimumSize = new Size(560, 420);
            AutoScaleMode = AutoScaleMode.Font;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4 };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            key.DropDownStyle = ComboBoxStyle.DropDownList;
            key.Items.AddRange(HarmonicaTabLoader.AvailableKeys);
            key.AccessibleName = "Key printed on the harmonica";
            key.AccessibleDescription = "Choose the letter printed on your standard 10-hole Richter diatonic harmonica. This is the instrument key, not necessarily the song key.";
            key.TabIndex = 0;
            key.Width = 120;
            var keyLine = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
            keyLine.Controls.Add(new Label { Text = "Key printed on harmonica:", AutoSize = true, Margin = new Padding(0, 7, 10, 0) });
            keyLine.Controls.Add(key);
            layout.Controls.Add(keyLine, 0, 0);
            explanation.Multiline = true; explanation.ReadOnly = true; explanation.TabStop = true;
            explanation.BorderStyle = BorderStyle.None; explanation.Dock = DockStyle.Fill;
            explanation.Text = "Standard 10-hole Richter tuning. +4 or 4 means hole 4 blow; -4 means hole 4 draw. Use spaces between symbols, | for a barline and r for a rest. A supported bend uses apostrophe or b, such as -4'. Each symbol gets one inferred practice beat because plain tab does not specify exact rhythm. Unsupported symbols remain in the source and are announced without guessed notes.";
            explanation.AccessibleName = "Harmonica tab instructions"; explanation.TabIndex = 1;
            layout.Controls.Add(explanation, 0, 1);
            tab.Multiline = true; tab.ScrollBars = ScrollBars.Both; tab.WordWrap = false; tab.Dock = DockStyle.Fill;
            tab.AcceptsReturn = true; tab.AcceptsTab = false; tab.TabIndex = 2;
            tab.AccessibleName = "Paste harmonica hole-number tablature";
            tab.AccessibleDescription = "Enter a line such as +4 -4 4 -4 | +5 r -5. The original text is preserved in the reading.";
            tab.Text = initialText ?? String.Empty;
            layout.Controls.Add(tab, 0, 2);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
            import.Text = "Import and read"; import.TabIndex = 3; import.AutoSize = true;
            cancel.Text = "Cancel"; cancel.TabIndex = 4; cancel.AutoSize = true; cancel.DialogResult = DialogResult.Cancel;
            import.Click += delegate
            {
                if (key.SelectedIndex < 0)
                {
                    MessageBox.Show(this, Loc.T("Choose the key printed on the harmonica before importing."), Loc.T("Harmonica key"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    key.Focus(); return;
                }
                BeatChart parsed; string reason;
                if (!HarmonicaTabLoader.TryParse(ImportText, out parsed, out reason))
                {
                    MessageBox.Show(this, reason, Loc.T("Read harmonica tab"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tab.Focus(); return;
                }
                DialogResult = DialogResult.OK;
                Close();
            };
            buttons.Controls.Add(import); buttons.Controls.Add(cancel);
            layout.Controls.Add(buttons, 0, 3);
            Controls.Add(layout);
            CancelButton = cancel;
            Shown += delegate { key.Focus(); };
            // Plain Form (not EscapeDialog): no OnShown translation hook.
            Loc.ApplyToForm(this);
        }
    }

    public sealed partial class ReaderForm
    {
        // Both Read tab text and Paste copied webpage tab call ReadTextAndSave.
        // Ask for the instrument key only when hole-number notation has no key.
        private bool PrepareHarmonicaTabFromTextIfNeeded()
        {
            string text = sourceBox.Text;
            if (!HarmonicaTabLoader.NeedsKeyChoice(text) && !HarmonicaTabLoader.LooksLikeUnlabeledHoleTab(text)) return true;
            using (var dialog = new HarmonicaTabImportForm(text))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return false;
                sourceBox.Text = NormalizeNewlines(dialog.ImportText);
                sourceBox.Modified = false;
                return true;
            }
        }

        private void ShowHarmonicaTabImport()
        {
            using (var dialog = new HarmonicaTabImportForm())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                string source = dialog.ImportText;
                if (!StartNewTab()) return;
                sourceBox.Text = NormalizeNewlines(source);
                sourceBox.Modified = false;
                ReadTextAndSave();
            }
        }
    }
}
