using System;
using System.Drawing;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    // Standard Windows controls expose the complete part names to JAWS and
    // refreshable Braille. The list can be used without a mouse.
    internal sealed class TrackChoiceForm : EscapeDialog
    {
        private sealed class PartItem
        {
            public GuitarProPartChoice Part;
            public bool IsCurrent;

            public override string ToString()
            {
                string start = Part.FirstSoundingBar > 0
                    ? "Sound begins in bar " + Part.FirstSoundingBar + ". "
                    : "No sounding notes. ";
                string chords = Part.NamedChordCount == 0
                    ? "No chord names in score."
                    : Part.NamedChordCount + " named chord markings.";
                return (IsCurrent ? "Current part. " : String.Empty) +
                    "Track " + Part.Number + ": " + Part.Name + ". " +
                    start + Part.SoundingPositions + " sounding positions. " +
                    chords;
            }
        }

        private readonly ListBox partList;
        private readonly TextBox helpBox;
        private readonly Button readButton;

        public int SelectedPartNumber
        {
            get
            {
                PartItem item = partList.SelectedItem as PartItem;
                return item == null ? 0 : item.Part.Number;
            }
        }

        public TrackChoiceForm(GuitarProSongChoices choices,
                               string currentPartName)
        {
            if (choices == null) throw new ArgumentNullException("choices");
            Text = AppLocale.Text("part.choice.title", "Choose musical part -") + " " + choices.Title;
            AccessibleName = "Choose musical part";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimizeBox = false;
            MinimumSize = new Size(640, 360);
            Size = new Size(760, 410);
            AutoScaleMode = AutoScaleMode.Font;
            Font = SystemFonts.MessageBoxFont;

            Label heading = new Label();
            heading.AutoSize = false;
            heading.Location = new Point(16, 15);
            heading.Size = new Size(710, 48);
            heading.Anchor = AnchorStyles.Top | AnchorStyles.Left |
                             AnchorStyles.Right;
            heading.Text = choices.Title + ". " + choices.Parts.Count +
                " instrument tracks in this Guitar Pro file. Choose the musical part you want to read.";
            Controls.Add(heading);

            partList = new ListBox();
            partList.Location = new Point(16, 70);
            partList.Size = new Size(710, 170);
            partList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                              AnchorStyles.Left | AnchorStyles.Right;
            partList.HorizontalScrollbar = true;
            partList.IntegralHeight = false;
            partList.AccessibleName = "Available musical parts";
            partList.AccessibleDescription =
                "Use Up and Down Arrow to choose a musical part, then press Enter. " +
                "Each item says when sound begins and whether the score has chord names.";
            partList.SelectedIndexChanged += delegate { UpdateHelp(); };
            partList.DoubleClick += delegate { AcceptPart(); };
            partList.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    AcceptPart();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };
            Controls.Add(partList);

            helpBox = new TextBox();
            helpBox.Location = new Point(16, 250);
            helpBox.Size = new Size(710, 78);
            helpBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left |
                             AnchorStyles.Right;
            helpBox.Multiline = true;
            helpBox.ReadOnly = true;
            helpBox.ScrollBars = ScrollBars.Vertical;
            helpBox.AccessibleName = "Explanation of selected musical part";
            Controls.Add(helpBox);

            readButton = new Button();
            readButton.Text = "&Read this part";
            readButton.Location = new Point(486, 337);
            readButton.Size = new Size(120, 28);
            readButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            readButton.Click += delegate { AcceptPart(); };
            Controls.Add(readButton);

            Button cancelButton = new Button();
            cancelButton.Text = "&Cancel";
            cancelButton.Location = new Point(616, 337);
            cancelButton.Size = new Size(110, 28);
            cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cancelButton.DialogResult = DialogResult.Cancel;
            Controls.Add(cancelButton);
            AcceptButton = readButton;
            CancelButton = cancelButton;

            int preferredIndex = -1;
            int index = 0;
            foreach (GuitarProPartChoice part in choices.Parts)
            {
                if (!part.IsReadablePart && (!part.IsSixStringGuitar || (part.SoundingPositions == 0 && part.NamedChordCount == 0))) continue;
                bool isCurrent = !String.IsNullOrEmpty(currentPartName) &&
                    String.Equals(part.Name, currentPartName,
                                  StringComparison.OrdinalIgnoreCase);
                partList.Items.Add(new PartItem {
                    Part = part, IsCurrent = isCurrent
                });
                if (isCurrent) preferredIndex = index;
                index++;
            }
            if (partList.Items.Count > 0)
                partList.SelectedIndex = preferredIndex >= 0 ? preferredIndex : 0;
            else
            {
                helpBox.Text = "This score has no supplied note, rest or marking events in its instrument parts.";
                readButton.Enabled = false;
            }
            Shown += delegate { partList.Focus(); };
            heading.Text = choices.Title + ". " + partList.Items.Count + " readable musical parts. Supplied staves, voices and rests remain in each reading.";
        }

        private void UpdateHelp()
        {
            PartItem item = partList.SelectedItem as PartItem;
            if (item == null) return;
            GuitarProPartChoice part = item.Part;
            helpBox.Text = part.NamedChordCount == 0
                ? "This part has no written chord names. The reader can describe " +
                  "its notes, rests, beats and supplied strings or frets, but cannot give dependable " +
                  "change-to-chord announcements from this score. For chord " +
                  "changes, open a chord sheet with named chords."
                : "This part has " + part.NamedChordCount + " written chord " +
                  "markings. The reader announces those chord changes at " +
                  "their scored beats, along with the supplied notation.";
        }

        private void AcceptPart()
        {
            if (SelectedPartNumber == 0) return;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
