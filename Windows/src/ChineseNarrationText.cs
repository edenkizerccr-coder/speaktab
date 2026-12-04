using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // Display-time Simplified Chinese composition for beat-by-beat reading
    // narration. These helpers only format values that are already
    // localized (pitch labels keep letter+octave, durations arrive as
    // Chinese duration text from StaffNotation.ChineseDuration). Stored
    // English originals (BeatStep.SpokenText, saved readings, accessible
    // name originals) are never changed; the Chinese form is composed
    // when the reading is displayed, mirroring the it-IT branches.
    internal static class ChineseNarrationText
    {
        internal static string MeasureBeatHeading(int measure, string beat)
        {
            return "第" + measure.ToString(CultureInfo.InvariantCulture) +
                "小节，第" + beat + "拍";
        }

        internal static string MeasureHeading(int measure)
        {
            return "第" + measure.ToString(CultureInfo.InvariantCulture) + "小节";
        }

        internal static string BeatHeading(string beat)
        {
            return "第" + beat + "拍";
        }

        // Numeric beat value from an English timing label such as
        // "beat 1", "beat 1 and" or "practice beat 2.5". Subdivisions
        // keep the same decimal values as StaffNotation.NumericBeatLabel.
        internal static string BeatNumberText(string englishTiming)
        {
            var match = Regex.Match(englishTiming ?? String.Empty,
                @"beat\s+(?<n>\d+(?:\.\d+)?)(?:\s+(?<part>and|e|a))?\b",
                RegexOptions.IgnoreCase);
            if (!match.Success) return "1";
            double value = Double.Parse(match.Groups["n"].Value, CultureInfo.InvariantCulture);
            string part = match.Groups["part"].Value.ToLowerInvariant();
            value += part == "e" ? 0.25 : part == "and" ? 0.5 : part == "a" ? 0.75 : 0;
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }

        internal static string BeatLabel(string englishTiming)
        {
            return BeatHeading(BeatNumberText(englishTiming));
        }

        internal static string StaffNameText(string staff)
        {
            return "第" + staff + "谱表";
        }

        // "1弦：8品，C5" / "1弦：空弦，C5". Pitch labels keep the
        // letter+octave form (C5) used by the English and Italian
        // readouts.
        internal static string StaffNoteText(int stringIndex, int fret, string pitch)
        {
            return (stringIndex + 1).ToString(CultureInfo.InvariantCulture) + "弦：" +
                (fret == 0 ? "空弦" : fret.ToString(CultureInfo.InvariantCulture) + "品") +
                "，" + pitch;
        }

        // chineseDuration is StaffNotation.ChineseDuration output for a
        // rest, e.g. "四分休止符" or "休止，实测长度：1拍".
        internal static string StaffRestText(string chineseDuration)
        {
            return "书面" + chineseDuration;
        }

        internal static string NoNoteAtBeatText(IList<string> heldNotes)
        {
            if (heldNotes == null || heldNotes.Count == 0)
                return "本拍没有音符或书面休止";
            return "保持" + String.Join("；", new List<string>(heldNotes).ToArray()) +
                "，自前一拍起；没有新音符或书面休止";
        }

        internal static string ClefText(string sign, string line)
        {
            return "谱号" + sign + "，第" + line + "线";
        }

        internal static string SelectedStaffText(string staff, IList<string> staffs,
            string clefSign, string clefLine)
        {
            string text = "已选第" + staff + "谱表，现有谱表：" +
                String.Join("、", new List<string>(staffs).ToArray()) + "。";
            if (!String.IsNullOrEmpty(clefSign))
                text += ClefText(clefSign, clefLine) + "。";
            return text;
        }

        // ---- Display-time Chinese for stored app-generated text ----
        // Stored text (BeatChart.ImportNotice, BeatStep.Detail/SpokenText,
        // chart Title, SourceText summaries) stays canonical English:
        // ScoreChordOverlay matches ImportNotice by English substring and
        // upstream probes assert English substrings on stored text. These
        // helpers rewrite only known app-generated sentences at display or
        // speech time. Source content (song titles, lyrics, chord names,
        // author directions) passes through unchanged. Every helper returns
        // its input unchanged unless zh-CN is active, so English output is
        // byte-identical to the stored text.

        internal static bool ChineseActive
        {
            get { return AppLocale.Language == "zh-CN"; }
        }

        private static string Sentence(string english)
        {
            string value;
            return Zh.Words.TryGetValue(english, out value) ? value : english;
        }

        // Whole-label section names from chord charts. Only an exact label
        // match is translated; a longer source label stays as written.
        internal static string LocalizeSectionLabel(string label)
        {
            if (!ChineseActive || String.IsNullOrEmpty(label)) return label;
            switch (label.Trim())
            {
                case "Verse": return "主歌";
                case "Chorus": return "副歌";
                case "Pre-Chorus": return "预副歌";
                case "Pre Chorus": return "预副歌";
                case "Bridge": return "桥段";
                case "Intro": return "前奏";
                case "Outro": return "尾奏";
                case "Interlude": return "间奏";
                case "Refrain": return "副歌";
                default: return label;
            }
        }

        // App-generated part names (score part names from the source file
        // stay as written).
        internal static string LocalizePartName(string name)
        {
            if (!ChineseActive || String.IsNullOrEmpty(name)) return name;
            if (name == "Guitar I - upper/lead") return "吉他 I（上/主音）";
            if (name == "Guitar II - lower/accompaniment") return "吉他 II（下/伴奏）";
            if (name == "Voice") return "人声";
            var pdf = Regex.Match(name, @"^PDF guitar (\d+)$");
            if (pdf.Success) return "PDF 吉他" + pdf.Groups[1].Value;
            return name;
        }

        // Chart title for display: the app-generated default title and the
        // inferred-guide suffix are translated; the song title itself is
        // source content and stays as written.
        internal static string LocalizeTitle(string title)
        {
            if (!ChineseActive || String.IsNullOrEmpty(title)) return title;
            string result = title;
            if (result == "Untitled chord chart") return Sentence(result);
            result = result.Replace(" (inferred 4/4 practice guide)",
                Sentence("(inferred 4/4 practice guide)"));
            return result;
        }

        // Rewrite known app-generated English sentences inside stored text
        // (beat Detail/SpokenText, ImportNotice, SourceText summaries) for
        // display or speech. Exact sentences come from the zh catalog;
        // parameterized sentences are recomposed in Chinese.
        internal static string LocalizeStoredText(string text)
        {
            if (!ChineseActive || String.IsNullOrEmpty(text)) return text;
            string result = text;

            // Parameterized sentences first (they contain exact-sentence
            // fragments that must not be rewritten piecemeal).
            result = Regex.Replace(result,
                @" Next change: ([^.;]+?) at bar (\d+), (beat [0-9.]+(?: (?:and|e|a))?)\.",
                m => " 下一和弦变化：第" + m.Groups[2].Value + "小节第" +
                    BeatNumberText(m.Groups[3].Value) + "拍，" + m.Groups[1].Value + "。");
            result = Regex.Replace(result,
                @" Next possible chord: ([^.;]+?) at bar (\d+), (beat [0-9.]+(?: (?:and|e|a))?); inferred from score notes\.",
                m => " 下一可能和弦：第" + m.Groups[2].Value + "小节第" +
                    BeatNumberText(m.Groups[3].Value) + "拍，" + m.Groups[1].Value + "（据乐谱音符推断）。");
            result = Regex.Replace(result,
                @" Next possible chord for bar (\d+) is ([^.;]+?); its start beat is unconfirmed\.",
                " 第$1小节的下一可能和弦是$2；其起始拍未确认。");
            result = Regex.Replace(result,
                @"Reading only (Guitar I - upper/lead|Guitar II - lower/accompaniment)\. Measure numbers follow the printed upper staff; bars without written frets are omitted, retaining the later numbers\.",
                m => "仅读取" + LocalizePartName(m.Groups[1].Value) +
                    "。小节号按印出的上谱表；无书面品格的小节省略，后续编号保留。");
            result = Regex.Replace(result,
                @"Duet pages: reading only guitar (\d) \((upper|lower) tab staves\)\.",
                m => "二重奏页：仅读取吉他" + m.Groups[1].Value +
                    (m.Groups[2].Value == "upper" ? "（上六线谱表）。" : "（下六线谱表）。"));
            result = Regex.Replace(result,
                @"Read (\d+) tablature staves and (\d+) bars with picking positions\.",
                "已读 $1 个六线谱表、$2 个带拨弦位置的小节。");
            result = Regex.Replace(result,
                @"Original PDF page (\d+) \(no playable positions recovered on this page\) — source text",
                "原 PDF 第 $1 页（本页未恢复可演奏位置）— 来源文本");
            result = Regex.Replace(result,
                @"Original PDF page (\d+) — selectable source text",
                "原 PDF 第 $1 页 — 可选来源文本");
            result = Regex.Replace(result,
                @"Original PDF page (\d+) — source text",
                "原 PDF 第 $1 页 — 来源文本");
            result = Regex.Replace(result,
                @"Original PDF page (\d+) AI descriptive reading",
                "原 PDF 第 $1 页 AI 描述读谱");
            result = Regex.Replace(result,
                @"Original PDF page (\d+) recovered companion wording",
                "原 PDF 第 $1 页恢复的配套文字");
            result = result.Replace(" (page-to-measure placement unconfirmed)",
                "（页与小节的对应位置未确认）");
            result = Regex.Replace(result,
                @"Printed numbered string pitches retained: ([^.]+)\.",
                "已保留印出的编号弦音高：$1。");
            result = Regex.Replace(result,
                @"The header does not specify strings? ([^;]+); the current preview pitches? (?:was|were) retained and (?:is|are) not confirmed by this header\.",
                "页眉未指定弦 $1；已保留当前预览音高，此页眉未确认该音高。");
            result = Regex.Replace(result,
                @"The written string pitches and their explicit octaves were retained in string 1 through (\d+) order\.",
                "已按第 1 至 $1 弦顺序保留书面弦音高及其明确八度。");
            result = Regex.Replace(result,
                @"Reading the score part named ([^.]+)\.",
                "正在读取名为“$1”的乐谱声部。");
            result = Regex.Replace(result, @"Capo at fret (\d+)\.", "变调夹夹$1品。");
            result = Regex.Replace(result,
                @"Selected part ([^:]+): read its supplied score notes and chord symbols\.",
                "所选声部 $1：读取其提供的乐谱音符与和弦符号。");
            result = Regex.Replace(result,
                @"Each line marks a written note, rest, chord, direction, (lyric|text attached beneath a note), or repeat cue\.",
                m => "每行标记一个书面音符、休止符、和弦、指示、" +
                    (m.Groups[1].Value == "lyric" ? "歌词" : "音符下方的文字") + "或反复提示。");
            result = Regex.Replace(result,
                @"Selected part contains (\d+) staves?\.", "所选声部含 $1 个谱表。");
            result = Regex.Replace(result,
                @"Vocal part: ([^.]+)\. Notes are shown as pitches, without guitar string or fret labels\.",
                "声部：$1。音符以音高显示，无吉他弦或品标签。");
            result = Regex.Replace(result,
                @"Imported from ([^.]+)\.", "从 $1 导入。");
            result = Regex.Replace(result,
                @"Tuning, high to low MIDI notes: ([^.]+)\.", "调弦（高到低 MIDI 音高）：$1。");
            result = Regex.Replace(result, @"(?m)^Artist: ", "艺人：");
            result = Regex.Replace(result,
                @"Matched copied chord chart: ", "已匹配复制的和弦表：");
            result = Regex.Replace(result,
                @"(?m)^Bar (\d+): ([^.]+)\. Frets: ([^.]+)\.",
                "第$1小节：$2。品格：$3。");
            result = Regex.Replace(result,
                @" Text attached beneath notes: ", " 音符下方的文字：");
            result = Regex.Replace(result,
                @" Full printed lyric line\(s\): ", " 完整印出歌词行：");
            result = Regex.Replace(result,
                @" Printed lyrics for ([^:]+): ", " $1 的印出歌词：");
            result = Regex.Replace(result,
                @" Printed lyrics under ([^:]+): ", " $1 下方的印出歌词：");
            result = Regex.Replace(result, @" Printed lyrics: ", " 印出的歌词：");
            result = Regex.Replace(result, @" Chord-position cue: ", " 和弦位置提示：");
            result = Regex.Replace(result, @"Source note, original chord row: ",
                "来源备注，原和弦行：");

            // Section labels: whole-label sentence at a line start, or
            // directly before the generated bar/chord wording.
            result = Regex.Replace(result,
                @"(?m)^(Verse|Chorus|Pre-Chorus|Pre Chorus|Bridge|Intro|Outro|Interlude|Refrain)\. ",
                m => LocalizeSectionLabel(m.Groups[1].Value) + "。");
            result = Regex.Replace(result,
                @"\b(Verse|Chorus|Pre-Chorus|Pre Chorus|Bridge|Intro|Outro|Interlude|Refrain)\. (?=Bar \d|Printed chord|书面和弦)",
                m => LocalizeSectionLabel(m.Groups[1].Value) + "。");
            result = Regex.Replace(result,
                @"(?m)^(Verse|Chorus|Pre-Chorus|Pre Chorus|Bridge|Intro|Outro|Interlude|Refrain):$",
                m => LocalizeSectionLabel(m.Groups[1].Value) + "：");
            // Bar/beat headings that follow a section label or sentence
            // end (the line-start forms are handled by callers).
            result = Regex.Replace(result,
                @"(?<=(?:。|\. ))(?:Bar|Measure) (\d+), beat ([0-9.]+)",
                "第$1小节，第$2拍");

            // Exact app-generated sentences (catalog).
            string[] sentences =
            {
                "Inferred practice timing: one chord per four-beat bar.",
                "The source mentions capo or tuning, so no fret fingering was inferred.",
                "Selectable source wording is retained in Ctrl+1; nearby source-text rows and Tab keep teacher comments separate from playable notes.",
                "Image-only wording still needs visual reading or OCR.",
                "Parenthesized frets are identified but may be held or optional notes.",
                "Clear printed chord names are reported when present; slash chords or missing chord names are not inferred.",
                "The source specifies all guitars tuned down one half step; preview uses that tuning.",
                "Source timing needs review: this part contains a negative note position or a zero-duration non-grace note. Reading uses bounded recovery; exact timing is not established at those positions.",
                "Printed Nashville number chords are kept as written. The chord chart supplies no verified played pitches, fingering, or exact beat timing.",
                "Section labels repeat in this chart. Section-return instructions are not unfolded. This reading contains the explicit chord progressions and written numeric repeats, not a verified full-song sequence.",
                "Selectable chord-and-lyric text recovered using PDF coordinates.",
                "Embedded diagram/image content was not transcribed as note-by-note tablature. Written picking prose is retained; exact picking playback and sung rhythm are not established. Review any source annotations in Ctrl+1.",
                "Printed alignment does not establish exact sung timing.",
                "This cue locates the chord on the page; the page does not specify the exact sung beat.",
                "Chord guide: 4 beats per bar, one chord per bar.",
                "Frets are high e, B, G, D, A, low E. x means do not play.",
                "Imported MusicXML score. Beat positions come from the written notation.",
                "Chord names appear only where the score explicitly marks them.",
                "Reading stays in written order. Playback follows supported barline repeats and endings.",
                "Open-string tuning comes from the score, in string-number order. String 1 need not be the highest pitch on a re-entrant instrument.",
                "Imported from a MuseScore score. Reading positions mark written musical events.",
                "Chord names are reported only when the score contains chord symbols. Repeats are not expanded.",
                "Imported lyrics are included in the accessible reading and saved text.",
                "Text attached beneath notes is included in the accessible reading and saved text.",
                "Beat positions and durations come from the score. Chord names are shown only when named in the file.",
                "Reading stays in written order. Playback follows supported barline repeats and alternate endings.",
                "Press Control 2 to read every score position by beat.",
                "Words supplied with the score:",
                "Supplied lyric syllables are retained at their source positions.",
                "No lyric syllables were supplied for this part in the decoded score. Vocal notes remain readable.",
                "Source instructions and reference wording",
                "Six written pitch labels in string 1 through 6 order are required to determine this tuning.",
                "Written pitch names were read, but their octaves are not supplied. String count alone does not establish bass, ukulele or another register; no tuning was invented.",
                "A written string pitch lies outside MIDI 0 through 127; the tuning was not applied.",
                "Written string pitch names were retained. Missing octaves were inferred nearest standard six-string guitar pitches in string 1 through 6 order; confirm the intended register.",
                "No unambiguous written high-to-low tuning header was found; string direction was not guessed.",
                "No explicit numbered string pitches were found in the PDF header.",
                "Six current preview string pitches are required before applying a partial numbered tuning header.",
                "A current preview string pitch lies outside MIDI 0 through 127; the tuning was not changed.",
                "Printed numbered string pitches are malformed or conflicting; no tuning changes were applied.",
                "Missing octaves were inferred nearest standard six-string guitar registers; confirm the intended register."
            };
            foreach (string sentence in sentences)
                result = result.Replace(sentence, Sentence(sentence));
            return result;
        }

        // SourceText summary shown in the Ctrl+1 source box: the title
        // line gets the title treatment, the rest the stored-text one.
        internal static string LocalizeSourceSummary(string text)
        {
            if (!ChineseActive || String.IsNullOrEmpty(text)) return text;
            int cut = text.IndexOf('\n');
            if (cut < 0) return LocalizeTitle(text);
            string first = text.Substring(0, cut).TrimEnd('\r');
            return LocalizeTitle(first) + LocalizeStoredText(text.Substring(cut));
        }
    }
}
