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
            if (Loc.IsChinese)
                return new[] { "关闭", "使用书面大调" }
                    .Concat(NashvilleNumbers.MajorTonics.Select(name => ChineseKeySignature(name + " major") + "（所选主音）"))
                    .ToArray();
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
                return Loc.IsChinese ? "（Nashville数字不可用：请选择大调主音）"
                    : AppLocale.Text("music.nashville.number.unavailable.tonic", " (Nashville number unavailable: choose a major tonic)");
            string number;
            if (NashvilleNumbers.TryNumberChord(chord, tonic, out number))
                return Loc.IsChinese ? "（Nashville数字 " + number + "）"
                    : String.Format(AppLocale.Text("music.nashville.number", " (Nashville {0})"), number);
            return Loc.IsChinese ? "（此和弦拼写无Nashville数字）"
                : AppLocale.Text("music.nashville.number.unavailable.spelling", " (Nashville number unavailable for this chord spelling)");
        }

        private void ShowNashvilleNumbers()
        {
            if (beatChart == null || beatChart.Beats.Count == 0)
            {
                AnnounceReaderStatus(Loc.T("Open a chord chart or score before choosing Nashville numbers for this reading."));
                return;
            }
            string explanation =
                Loc.T("Choose Off, Use written major key, or an explicit major tonic for this reading. ") +
                Loc.T("Written major key follows key changes in a score. If the key is missing, minor, or only a signature without a mode, choose the major tonic yourself. ") +
                Loc.T("SpeakTab keeps each printed chord name and adds its Nashville number. An unfamiliar chord spelling remains unchanged and is labelled unavailable. ") +
                Loc.T("This choice belongs to the current file and musical part. Tab to Apply and press Space; Escape cancels.");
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
                AnnounceReaderStatus(Loc.T("Nashville numbers off for this reading. Printed chord names remain unchanged."));
            else if (NashvilleTonicAt(position).Length == 0)
                AnnounceReaderStatus(Loc.T("Nashville numbers unavailable here: no written major key. Choose a major tonic in Settings, Reading, Nashville numbers. Printed chord names remain unchanged."));
            else
                AnnounceReaderStatus(String.Format(Loc.T("Nashville numbers on for this reading in {0} major. Printed chord names remain beside their numbers."), NashvilleTonicAt(position)));
        }

        private static string MeasureBeatLabel(BeatStep step)
        {
            Match written = Regex.Match(step.SpokenText ?? String.Empty,
                @"\bbeat\s+\d+(?:\.\d+)?(?:\s+(?:and|e|a))?\b", RegexOptions.IgnoreCase);
            string english = written.Success ? written.Value.ToLowerInvariant() : "beat " + step.Beat;
            if (Loc.IsChinese) return ChineseNarrationText.BeatLabel(english);
            return AppLocale.Language == "it-IT"
                ? AppLocale.Text("music.nashville.beat", "beat") + StaffNotation.NumericBeatLabel(english).Substring(4)
                : english;
        }

        private string MeasureChordsAndLyricsText(int position)
        {
            if (Loc.IsChinese) return ChineseMeasureChordsAndLyricsText(position);
            if (beatChart == null || position < 0 || position >= beatChart.Beats.Count)
                return AppLocale.Text("music.nashville.open.first", "Open a chord chart or score first.");
            int measure = beatChart.Beats[position].Bar;
            int first = position;
            while (first > 0 && beatChart.Beats[first - 1].Bar == measure) first--;
            int last = position;
            while (last + 1 < beatChart.Beats.Count && beatChart.Beats[last + 1].Bar == measure) last++;
            var text = new StringBuilder(AppLocale.Text("music.nashville.measure", "Measure ") + measure + ".\r\n");
            if (beatChart.TimingIsInferred)
                text.Append(AppLocale.Text("music.nashville.inferred", "Inferred practice measure; the source does not establish exact bar or lyric timing.\r\n"));
            string writtenKey = beatChart.Beats[position].CurrentWrittenKeySignature;
            if (String.IsNullOrWhiteSpace(writtenKey)) writtenKey = beatChart.OpeningKeySignature;
            text.Append(AppLocale.Text("music.nashville.written.key", "Written key: ")).Append(String.IsNullOrWhiteSpace(writtenKey) ? AppLocale.Text("music.nashville.not.supplied", "not supplied") : ItalianMusicReadout.KeySignature(writtenKey)).Append(".\r\n");
            string tonic = NashvilleTonicAt(position);
            if (nashvilleChoice == 0) text.Append(AppLocale.Text("music.nashville.off", "Nashville numbers: off.\r\n"));
            else if (tonic.Length == 0) text.Append(AppLocale.Text("music.nashville.tonic.unavailable", "Nashville tonic: unavailable; choose a major tonic in Settings, Reading, Nashville numbers.\r\n"));
            else text.Append(AppLocale.Text("music.nashville.tonic", "Nashville tonic: ")).Append(ItalianMusicReadout.KeySignature(tonic + " major")).Append(nashvilleChoice == 1 ? AppLocale.Text("music.nashville.from.key", " from the written key") : AppLocale.Text("music.nashville.chosen", " chosen for this reading")).Append(".\r\n");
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
                        text.Append(AppLocale.Text("music.nashville.printed.chord", "Printed chord: ")).Append(String.Join("; ", chords.ToArray()));
                        hasChord = true;
                    }
                    if (lyrics.Count > 0)
                    {
                        if (chords.Count > 0) text.Append(". ");
                        text.Append(AppLocale.Text("music.nashville.supplied.lyrics", "Supplied lyrics: ")).Append(String.Join(" / ", lyrics.ToArray()).Replace("\r\n", " / "));
                        hasLyric = true;
                    }
                    text.Append(".\r\n");
                }
                at = end + 1;
            }
            if (!hasChord)
            {
                text.Append(AppLocale.Text("music.nashville.no.chords", "No printed chord names in this measure.\r\n"));
                BeatStep previous = beatChart.Beats.Take(first).LastOrDefault(
                    step => !String.IsNullOrWhiteSpace(step.ChordName));
                if (previous != null)
                    text.Append(AppLocale.Text("music.nashville.previous.chord", "Most recent supplied chord before this measure: "))
                        .Append(previous.ChordName)
                        .Append(NashvilleForChord(beatChart.Beats.IndexOf(previous), previous.ChordName))
                        .Append(AppLocale.Text("music.nashville.in.measure", " in measure ")).Append(previous.Bar)
                        .Append(AppLocale.Text("music.nashville.not.repeated", ". The source does not repeat it here.\r\n"));
            }
            if (!hasLyric) text.Append(AppLocale.Text("music.nashville.no.lyrics", "No supplied lyrics in this measure.\r\n"));
            return text.ToString().TrimEnd();
        }

        private string ChineseMeasureChordsAndLyricsText(int position)
        {
            if (beatChart == null || position < 0 || position >= beatChart.Beats.Count)
                return "请先打开和弦表或乐谱。";
            int measure = beatChart.Beats[position].Bar;
            int first = position;
            while (first > 0 && beatChart.Beats[first - 1].Bar == measure) first--;
            int last = position;
            while (last + 1 < beatChart.Beats.Count && beatChart.Beats[last + 1].Bar == measure) last++;
            var text = new StringBuilder("第" + measure + "小节。\r\n");
            if (beatChart.TimingIsInferred)
                text.Append("推断练习小节；来源未确定准确小节与歌词时值。\r\n");
            string writtenKey = beatChart.Beats[position].CurrentWrittenKeySignature;
            if (String.IsNullOrWhiteSpace(writtenKey)) writtenKey = beatChart.OpeningKeySignature;
            text.Append("书面调：").Append(String.IsNullOrWhiteSpace(writtenKey) ? "未提供" : ChineseKeySignature(writtenKey)).Append("。\r\n");
            string tonic = NashvilleTonicAt(position);
            if (nashvilleChoice == 0) text.Append("Nashville数字：关。\r\n");
            else if (tonic.Length == 0) text.Append("Nashville主音：不可用；请在“设置 > 阅读 > Nashville数字”中选择大调主音。\r\n");
            else text.Append("Nashville主音：").Append(ChineseKeySignature(tonic + " major")).Append(nashvilleChoice == 1 ? "（据书面调）" : "（为本读谱所选）").Append("。\r\n");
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
                    text.Append(MeasureBeatLabel(beatChart.Beats[at])).Append("：");
                    if (chords.Count > 0)
                    {
                        text.Append("书面和弦：").Append(String.Join("；", chords.ToArray()));
                        hasChord = true;
                    }
                    if (lyrics.Count > 0)
                    {
                        if (chords.Count > 0) text.Append("。");
                        text.Append("提供的歌词：").Append(String.Join(" / ", lyrics.ToArray()).Replace("\r\n", " / "));
                        hasLyric = true;
                    }
                    text.Append("。\r\n");
                }
                at = end + 1;
            }
            if (!hasChord)
            {
                text.Append("本小节无书面和弦名。\r\n");
                BeatStep previous = beatChart.Beats.Take(first).LastOrDefault(
                    step => !String.IsNullOrWhiteSpace(step.ChordName));
                if (previous != null)
                    text.Append("本小节之前的最近书面和弦：")
                        .Append(previous.ChordName)
                        .Append(NashvilleForChord(beatChart.Beats.IndexOf(previous), previous.ChordName))
                        .Append("（第").Append(previous.Bar).Append("小节）。来源未在此重复。\r\n");
            }
            if (!hasLyric) text.Append("本小节无歌词。\r\n");
            return text.ToString().TrimEnd();
        }

        private static string ChineseSourceLineDescription(SuppliedTextChart.Line line)
        {
            if (line == null) return "未找到提供的 Nashville 数字与歌词行。";
            return "来源文本行 " + line.SourceLine +
                "。印出的 Nashville 数字：" +
                String.Join("，", line.Chords) +
                "。提供的歌词：" + line.Lyrics +
                "。此来源行不是经核实的小节；未提供小节或拍时值。";
        }

        private static string ItalianSourceLineDescription(SuppliedTextChart.Line line)
        {
            if (line == null) return AppLocale.Text("music.nashville.no.source.line", "No supplied Nashville number and lyric line was found.");
            return AppLocale.Text("music.nashville.source.line", "Source text line ") + line.SourceLine +
                AppLocale.Text("music.nashville.printed.numbers", ". Printed Nashville numbers: ") +
                String.Join(", ", line.Chords) +
                AppLocale.Text("music.nashville.line.lyrics", ". Supplied lyrics: ") + line.Lyrics +
                AppLocale.Text("music.nashville.line.timing", ". This source line is not a verified musical measure; no bar or beat timing was supplied.");
        }

        private void ShowMeasureChordsAndLyrics()
        {
            int position = SelectedGlobalIndex();
            bool textLine = IsReadOnlyTextSource();
            string title = Loc.IsChinese ? "本小节和弦与歌词"
                : AppLocale.Text("music.nashville.dialog.measure.title", "Measure chords and lyrics");
            string accessible = Loc.IsChinese ? "所选小节的书面和弦与歌词"
                : AppLocale.Text("music.nashville.dialog.measure.accessible", "Printed chords and supplied lyrics for the selected measure");
            string content;
            if (textLine)
            {
                var lines = SuppliedTextChart.Read(sourceBox.Text);
                if (lines.Count == 0)
                {
                    AnnounceReaderStatus(AppLocale.Text("music.nashville.no.lines", Loc.T("No supplied Nashville number and lyric lines were identified. Ctrl+1 reads the complete text.")));
                    return;
                }
                int sourceLine = sourceBox.GetLineFromCharIndex(sourceBox.SelectionStart) + 1;
                var line = SuppliedTextChart.AtOrAfter(lines, sourceLine);
                content = (AppLocale.Language == "it-IT" ? ItalianSourceLineDescription(line) : Loc.IsChinese ? ChineseSourceLineDescription(line) : SuppliedTextChart.Describe(line)) +
                    AppLocale.Text("music.nashville.another.source.line", "\r\n\r\n" + Loc.T("To inspect another source line, press Ctrl+1, move with Up or Down Arrow, then press Ctrl+Alt+Y again."));
                title = AppLocale.Text("music.nashville.dialog.line.title", Loc.T("Chart line chords and lyrics"));
                accessible = AppLocale.Text("music.nashville.dialog.line.accessible", Loc.T("Printed Nashville numbers and supplied lyrics for the selected source line"));
            }
            else if (position < 0 || beatChart == null)
            {
                AnnounceReaderStatus(AppLocale.Text("music.nashville.select.measure", Loc.T("Open a chord chart or score and select a measure first.")));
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
                Loc.SetAccessibleDescription(reading, "Read the chord and lyric lines with text navigation.");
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
