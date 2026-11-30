using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    internal sealed class BrailleScoreViewer : EscapeDialog
    {
        private readonly TextBox music = new TextBox {
            Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, TabIndex = 0,
            ScrollBars = ScrollBars.Both, WordWrap = false, Font = new Font("Consolas", 13)
        };
        private readonly CheckBox display = new CheckBox {
            Text = "Use computer Braille display", AccessibleName = "Use computer Braille display", AutoSize = true
        };
        private string brailleText = "";
        private string unicode = "";
        private string readingName = Loc.T("Braille music");

        internal BrailleScoreViewer(string contents, string label, string saveLabel, string closeLabel, Action<IWin32Window> save)
        {
            Text = label;
            StartPosition = FormStartPosition.CenterParent;
            Width = 740;
            Height = 520;
            var saveButton = new Button { Text = saveLabel, AutoSize = true };
            saveButton.Click += delegate {
                try { save(this); }
                catch (Exception error) { MessageBox.Show(this, error.GetBaseException().Message, Loc.T("Save Braille music")); }
            };
            var close = new Button { Text = closeLabel, AutoSize = true, DialogResult = DialogResult.Cancel };
            SetUp(saveButton, close);
            LoadCells(contents, label);
            Shown += delegate { FocusMusic(0); };
        }

        private void SetUp(Button action, Button close)
        {
            var controls = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, TabIndex = 1 };
            display.CheckedChanged += delegate { ShowCells(music.SelectionStart); };
            controls.Controls.Add(display);
            controls.Controls.Add(action);
            controls.Controls.Add(close);
            Controls.Add(music);
            Controls.Add(controls);
            CancelButton = close;
        }

        internal static string NormalizeBrf(string contents)
        {
            string value = contents.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\f", "\n\n").ToUpperInvariant();
            if (String.IsNullOrWhiteSpace(value) || value.Any(cell => cell != '\n' && BrailleMusicEntry.AsciiMask(cell) < 0))
                throw new InvalidDataException("The file needs six-dot Braille Ready Format cells.");
            return value.Replace("\n", "\r\n");
        }

        private void LoadCells(string contents, string label)
        {
            string prepared = NormalizeBrf(contents);
            unicode = new String(prepared.Select(cell => cell == '\r' || cell == '\n'
                ? cell : (char)(0x2800 + BrailleMusicEntry.AsciiMask(cell))).ToArray());
            brailleText = prepared;
            readingName = label;
            display.Enabled = true;
            ShowCells(0);
        }

        private void ShowCells(int position)
        {
            music.AccessibleName = display.Checked ? Loc.T("Braille music display line") : readingName;
            music.Text = display.Checked ? brailleText : unicode;
            FocusMusic(position);
        }

        private void FocusMusic(int position)
        {
            music.Focus();
            music.Select(Math.Min(position, music.TextLength), 0);
        }

    }
}
