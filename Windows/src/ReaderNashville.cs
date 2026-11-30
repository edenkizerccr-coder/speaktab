using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed partial class ReaderForm
    {
        // A choice belongs to one source file and selected part. Zero is off,
        // one follows written major keys, and later values name a fixed tonic.
        private int nashvilleChoice;

        private static string[] NashvilleChoices()
        {
            return new[] { "Off", "Use written major key" }
                .Concat(NashvilleNumbers.MajorTonics.Select(name => name + " major (chosen tonic)"))
                .ToArray();
        }

        private string NashvilleTonicAt(int position)
        {
            if (nashvilleChoice < 1 || beatChart == null || position < 0 ||
                position >= beatChart.Beats.Count) return String.Empty;
            if (nashvilleChoice > 1)
            {
                int index = nashvilleChoice - 2;
                return index >= 0 && index < NashvilleNumbers.MajorTonics.Length
                    ? NashvilleNumbers.MajorTonics[index] : String.Empty;
            }
            string written = beatChart.Beats[position].CurrentWrittenKeySignature;
            if (String.IsNullOrWhiteSpace(written)) written = beatChart.OpeningKeySignature;
            string tonic;
            return NashvilleNumbers.TryWrittenMajorTonic(written, out tonic) ? tonic : String.Empty;
        }

        private string NashvilleForChord(int position, string chord)
        {
            if (nashvilleChoice == 0 || String.IsNullOrWhiteSpace(chord)) return String.Empty;
            if (NashvilleNumbers.IsNumberChordSymbol(chord)) return String.Empty;
            string tonic = NashvilleTonicAt(position);
            if (tonic.Length == 0)
                return " (Nashville number unavailable: choose a major tonic)";
            string number;
            return NashvilleNumbers.TryNumberChord(chord, tonic, out number)
                ? " (Nashville " + number + ")"
                : " (Nashville number unavailable for this chord spelling)";
        }

        private void ShowNashvilleNumbers()
        {
            if (beatChart == null || beatChart.Beats.Count == 0)
            {
                AnnounceReaderStatus("Open a chord chart or score before choosing Nashville numbers for this reading.");
                return;
            }
            const string explanation =
                "Choose Off, Use written major key, or an explicit major tonic for this reading. " +
                "Written major key follows key changes in a score. If the key is missing, minor, or only a signature without a mode, choose the major tonic yourself. " +
                "SpeakTab keeps each printed chord name and adds its Nashville number. An unfamiliar chord spelling remains unchanged and is labelled unavailable. " +
                "This choice belongs to the current file and musical part. Tab to Apply and press Space; Escape cancels.";
            using (var dialog = new ReaderSettingDialog("Nashville numbers", explanation,
                choices: NashvilleChoices(), selectedIndex: Math.Max(0, Math.Min(nashvilleChoice, NashvilleChoices().Length - 1))))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                nashvilleChoice = dialog.SelectedIndex;
            }
            int position = Math.Max(0, SelectedGlobalIndex());
            SavePracticePosition();
            RebuildMeasureChoices(position);
            if (nashvilleChoice == 0)
                AnnounceReaderStatus("Nashville numbers off for this reading. Printed chord names remain unchanged.");
            else if (NashvilleTonicAt(position).Length == 0)
                AnnounceReaderStatus("Nashville numbers unavailable here: no written major key. Choose a major tonic in Settings, Reading, Nashville numbers. Printed chord names remain unchanged.");
            else
                AnnounceReaderStatus("Nashville numbers on for this reading in " + NashvilleTonicAt(position) +
                    " major. Printed chord names remain beside their numbers.");
        }

        private static string MeasureBeatLabel(BeatStep step)
        {
            Match written = Regex.Match(step.SpokenText ?? String.Empty,
                @"\bbeat\s+\d+(?:\.\d+)?(?:\s+(?:and|e|a))?\b", RegexOptions.IgnoreCase);
            return written.Success ? written.Value.ToLowerInvariant() : "beat " + step.Beat;
        }

        private string MeasureChordsAndLyricsText(int position)
        {
            if (beatChart == null || position < 0 || position >= beatChart.Beats.Count)
                return "Open a chord chart or score first.";
            int measure = beatChart.Beats[position].Bar;
            int first = position;
            while (first > 0 && beatChart.Beats[first - 1].Bar == measure) first--;
            int last = position;
            while (last + 1 < beatChart.Beats.Count && beatChart.Beats[last + 1].Bar == measure) last++;
            var text = new StringBuilder("Measure " + measure + ".\r\n");
            if (beatChart.TimingIsInferred)
                text.Append("Inferred practice measure; the source does not establish exact bar or lyric timing.\r\n");
            string writtenKey = beatChart.Beats[position].CurrentWrittenKeySignature;
            if (String.IsNullOrWhiteSpace(writtenKey)) writtenKey = beatChart.OpeningKeySignature;
            text.Append("Written key: ").Append(String.IsNullOrWhiteSpace(writtenKey) ? "not supplied" : writtenKey).Append(".\r\n");
            string tonic = NashvilleTonicAt(position);
            if (nashvilleChoice == 0) text.Append("Nashville numbers: off.\r\n");
            else if (tonic.Length == 0) text.Append("Nashville tonic: unavailable; choose a major tonic in Settings, Reading, Nashville numbers.\r\n");
            else text.Append("Nashville tonic: ").Append(tonic).Append(" major").Append(nashvilleChoice == 1 ? " from the written key" : " chosen for this reading").Append(".\r\n");
            bool hasChord = false, hasLyric = false;
            for (int at = first; at <= last;)
            {
                int end = at;
                while (end < last && SameTime(end, end + 1)) end++;
                var chords = new List<string>();
                var lyrics = new List<string>();
                for (int i = at; i <= end; i++)
                {
                    BeatStep step = beatChart.Beats[i];
                    // A chord sheet holds its printed chord through four inferred
                    // beats. Show that printed symbol once, at the start of the
                    // practice measure, rather than four apparent chord events.
                    if (!String.IsNullOrWhiteSpace(step.ChordName) &&
                        (!beatChart.TimingIsInferred || step.Beat == 1))
                    {
                        string chord = step.ChordName + NashvilleForChord(i, step.ChordName);
                        if (!chords.Contains(chord)) chords.Add(chord);
                    }
                    string lyric = NavigationLyric(step);
                    if (!String.IsNullOrWhiteSpace(lyric) && !lyrics.Contains(lyric)) lyrics.Add(lyric);
                }
                if (chords.Count > 0 || lyrics.Count > 0)
                {
                    text.Append(MeasureBeatLabel(beatChart.Beats[at])).Append(": ");
                    if (chords.Count > 0)
                    {
                        text.Append("Printed chord: ").Append(String.Join("; ", chords.ToArray()));
                        hasChord = true;
                    }
                    if (lyrics.Count > 0)
                    {
                        if (chords.Count > 0) text.Append(". ");
                        text.Append("Supplied lyrics: ").Append(String.Join(" / ", lyrics.ToArray()).Replace("\r\n", " / "));
                        hasLyric = true;
                    }
                    text.Append(".\r\n");
                }
                at = end + 1;
            }
            if (!hasChord)
            {
                text.Append("No printed chord names in this measure.\r\n");
                BeatStep previous = beatChart.Beats.Take(first).LastOrDefault(
                    step => !String.IsNullOrWhiteSpace(step.ChordName));
                if (previous != null)
                    text.Append("Most recent supplied chord before this measure: ")
                        .Append(previous.ChordName)
                        .Append(NashvilleForChord(beatChart.Beats.IndexOf(previous), previous.ChordName))
                        .Append(" in measure ").Append(previous.Bar)
                        .Append(". The source does not repeat it here.\r\n");
            }
            if (!hasLyric) text.Append("No supplied lyrics in this measure.\r\n");
            return text.ToString().TrimEnd();
        }

        private void ShowMeasureChordsAndLyrics()
        {
            int position = SelectedGlobalIndex();
            bool textLine = IsReadOnlyTextSource();
            string title = "Measure chords and lyrics";
            string accessible = "Printed chords and supplied lyrics for the selected measure";
            string content;
            if (textLine)
            {
                var lines = SuppliedTextChart.Read(sourceBox.Text);
                if (lines.Count == 0)
                {
                    AnnounceReaderStatus("No supplied Nashville number and lyric lines were identified. Ctrl+1 reads the complete text.");
                    return;
                }
                int sourceLine = sourceBox.GetLineFromCharIndex(sourceBox.SelectionStart) + 1;
                content = SuppliedTextChart.Describe(SuppliedTextChart.AtOrAfter(lines, sourceLine)) +
                    "\r\n\r\nTo inspect another source line, press Ctrl+1, move with Up or Down Arrow, then press Ctrl+Alt+Y again.";
                title = "Chart line chords and lyrics";
                accessible = "Printed Nashville numbers and supplied lyrics for the selected source line";
            }
            else if (position < 0 || beatChart == null)
            {
                AnnounceReaderStatus("Open a chord chart or score and select a measure first.");
                return;
            }
            else content = MeasureChordsAndLyricsText(position);
            using (var dialog = new EscapeDialog {
                Text = title, AccessibleName = title,
                StartPosition = FormStartPosition.CenterParent, Size = new Size(760, 520),
                MinimumSize = new Size(520, 320)
            })
            {
                var reading = new TextBox {
                    Text = content, AccessibleName = accessible,
                    ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Both,
                    Dock = DockStyle.Fill, WordWrap = true, TabIndex = 0
                };
                var close = new Button { Text = "&Close", DialogResult = DialogResult.OK,
                    Dock = DockStyle.Bottom, TabIndex = 1 };
                dialog.Controls.Add(reading);
                dialog.Controls.Add(close);
                dialog.AcceptButton = close;
                dialog.CancelButton = close;
                dialog.Shown += delegate { reading.Focus(); reading.Select(0, 0); };
                dialog.ShowDialog(this);
            }
            if (textLine) sourceBox.Focus(); else eventList.Focus();
        }
    }
}
