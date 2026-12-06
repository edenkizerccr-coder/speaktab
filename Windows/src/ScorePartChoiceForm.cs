using System;
using System.Drawing;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    // Native controls keep every supplied part name available to a screen
    // reader or Braille display. Indices match the importer's readable parts.
    internal sealed class ScorePartChoiceForm : EscapeDialog
    {
        private readonly ListBox partList;

        public int SelectedPartIndex { get { return partList.SelectedIndex; } }

        public ScorePartChoiceForm(string title, string[] parts, string currentPartName, int currentPartIndex,
            bool openingChoice = false)
        {
            if (parts == null) throw new ArgumentNullException("parts");
            Text = (openingChoice
                ? AppLocale.Text("part.choice.opened.title", "Choose a part for the opened score -")
                : AppLocale.Text("part.choice.title", "Choose musical part -")) + " " + title;
            AccessibleName = AppLocale.Text("part.choice.accessible", "Choose musical part");
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimizeBox = false;
            MinimumSize = new Size(520, 290);
            Size = new Size(660, 350);
            AutoScaleMode = AutoScaleMode.Font;
            Font = SystemFonts.MessageBoxFont;

            var heading = new Label();
            heading.Location = new Point(16, 15);
            heading.Size = new Size(610, 48);
            heading.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            heading.Text = parts.Length == 1
                ? AppLocale.Text("part.choice.one", "This score has one readable musical part.")
                : openingChoice
                  ? String.Format(AppLocale.Text("part.choice.opened.many",
                      "This score has {0} readable musical parts. Choose a part with Up or Down Arrow and press Enter. Escape cancels opening."), parts.Length)
                  : String.Format(AppLocale.Text("part.choice.many",
                      "This score has {0} readable musical parts. Choose one to read."), parts.Length);
            Controls.Add(heading);

            partList = new ListBox();
            partList.Location = new Point(16, 69);
            partList.Size = new Size(610, 185);
            partList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            partList.IntegralHeight = false;
            partList.HorizontalScrollbar = true;
            partList.AccessibleName = AppLocale.Text("part.choice.parts.accessible", "Musical parts in the score");
            partList.AccessibleDescription = openingChoice
                ? AppLocale.Text("part.choice.opened.desc", "Use Up and Down Arrow to choose a part. Press Enter to read it, or Escape to cancel opening.")
                : AppLocale.Text("part.choice.desc", "Use Up and Down Arrow to choose a part. Press Enter to read it or Escape to return to the current part.");
            int currentIndex = currentPartIndex >= 0 && currentPartIndex < parts.Length ? currentPartIndex : 0;
            for (int i = 0; i < parts.Length; i++)
            {
                bool current = currentPartIndex >= 0
                    ? i == currentPartIndex
                    : String.Equals(parts[i], currentPartName, StringComparison.OrdinalIgnoreCase);
                partList.Items.Add((current && !openingChoice
                        ? AppLocale.Text("part.choice.current", "Current part.") + " " : String.Empty) +
                    String.Format(AppLocale.Text("part.choice.item", "Part {0}:"), i + 1) + " " + parts[i]);
                if (current) currentIndex = i;
            }
            if (parts.Length > 0) partList.SelectedIndex = currentIndex;
            partList.DoubleClick += delegate { AcceptPart(); };
            partList.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode != Keys.Enter) return;
                AcceptPart();
                e.Handled = true;
                e.SuppressKeyPress = true;
            };
            Controls.Add(partList);

            var readButton = new Button();
            readButton.Text = AppLocale.Text("part.choice.read", "&Read this part");
            readButton.Location = new Point(386, 267);
            readButton.Size = new Size(120, 28);
            readButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            readButton.Enabled = parts.Length > 0;
            readButton.Click += delegate { AcceptPart(); };
            Controls.Add(readButton);

            var cancelButton = new Button();
            cancelButton.Text = "&Cancel";
            cancelButton.Location = new Point(516, 267);
            cancelButton.Size = new Size(110, 28);
            cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cancelButton.DialogResult = DialogResult.Cancel;
            Controls.Add(cancelButton);
            AcceptButton = readButton;
            CancelButton = cancelButton;
            Shown += delegate { partList.Focus(); };
        }

        private void AcceptPart()
        {
            if (SelectedPartIndex < 0) return;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
