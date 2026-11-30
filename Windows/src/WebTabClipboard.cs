using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    // Browser copies can contain both UnicodeText and CF_HTML. The text is
    // preferred when its staff lines survived copying; HTML <pre> is used
    // when the browser flattened those lines or included site navigation.
    public static class WebTabClipboard
    {
        private const int MaxTextLength = 1000000;
        private const int MaxHtmlLength = 6000000;
        private static readonly Regex StaffPattern = new Regex(
            @"^\s*(?<label>[A-Ga-g](?:#|b)?|[0-9]{1,2})?\s*\|(?<body>.*)$",
            RegexOptions.Compiled);
        private static readonly Regex InlineChordPattern = new Regex(
            @"\[(?:[A-G](?:#|b)?)(?:m|maj|min|sus|dim|aug|add|\d|/|\+|\-)*\]",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex PipeChordPattern = new Regex(
            @"\|\s*[A-G](?:#|b)?(?:m|maj|min|sus|dim|aug|add|\d|/|\+|\-)*\s*(?=\||$)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex ChordRowPattern = new Regex(
            @"^(?:[A-G](?:#|b)?(?:m|maj|min|sus|dim|aug|add|\d|/|\+|\-)*\s+){2,}[A-G](?:#|b)?(?:m|maj|min|sus|dim|aug|add|\d|/|\+|\-)*$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex ChordOnlyPattern = new Regex(
            @"^(?:[A-G](?:#|b)?(?:m|maj|min|sus|dim|aug|add|M|\d|/|\+|\-|#|b)*\s+){0,8}[A-G](?:#|b)?(?:m|maj|min|sus|dim|aug|add|M|\d|/|\+|\-|#|b)*$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex SectionHeadingPattern = new Regex(
            @"^\s*(?:\[)?(?:intro|verse|chorus|pre[ -]?chorus|bridge|solo|outro|refrain|instrumental|hook)\b[^\r\n]{0,35}(?:\])?\s*:?\s*$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex SongTitlePattern = new Regex(
            @"^.{2,120}\s+(?:Chords|Tabs?|Guitar Tab)\s+by\s+.{2,80}$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex StackedSongTitlePattern = new Regex(
            @"^.{2,120}\s+(?:Chords|Tabs?|Guitar Tab)$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex PrePattern = new Regex(
            @"<pre\b[^>]*>(?<body>[\s\S]*?)</pre\s*>",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex WhiteSpaceBlockPattern = new Regex(
            @"<(?:div|span|code)\b(?=[^>]*white-space\s*:\s*pre)[^>]*>(?<body>[\s\S]*?)</(?:div|span|code)\s*>",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex FragmentNumberPattern = new Regex(
            @"(?m)^\s*(?<key>StartFragment|EndFragment):\s*(?<value>\d+)\s*$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static bool TryGetTabText(out string text, out string reason)
        {
            Uri unused;
            return TryReadClipboard(false, out text, out unused, out reason);
        }

        internal static bool TryGetMusic(out string text, out Uri address, out string reason)
        {
            return TryReadClipboard(true, out text, out address, out reason);
        }

        private static bool TryReadClipboard(bool acceptAddress, out string text, out Uri address, out string reason)
        {
            address = null;
            text = String.Empty;
            reason = String.Empty;
            string plain = String.Empty;
            string html = String.Empty;
            try
            {
                IDataObject data = Clipboard.GetDataObject();
                if (data == null)
                {
                    reason = "The clipboard is empty. Copy the page address or music first.";
                    return false;
                }
                if (data.GetDataPresent(DataFormats.UnicodeText))
                    plain = ReadClipboardValue(data.GetData(DataFormats.UnicodeText));
                else if (data.GetDataPresent(DataFormats.Text))
                    plain = ReadClipboardValue(data.GetData(DataFormats.Text));
                if (data.GetDataPresent(DataFormats.Html))
                    html = ReadClipboardValue(data.GetData(DataFormats.Html));
            }
            catch (ExternalException)
            {
                reason = "The clipboard is busy. Try pasting again.";
                return false;
            }
            catch (Exception ex)
            {
                reason = "Could not read the clipboard: " + ex.Message;
                return false;
            }
            if (acceptAddress)
            {
                address = SongDownloads.TabAddress(plain);
                if (address != null) return true;
            }
            return TryNormalizeCopiedText(plain, html, out text, out reason);
        }

        private static string ReadClipboardValue(object value)
        {
            if (value == null) return String.Empty;
            string text = value as string;
            if (text != null) return text.TrimEnd('\0');
            byte[] bytes = value as byte[];
            if (bytes == null)
            {
                MemoryStream stream = value as MemoryStream;
                if (stream != null) bytes = stream.ToArray();
            }
            if (bytes != null) return Encoding.UTF8.GetString(bytes).TrimEnd('\0');
            return Convert.ToString(value);
        }

        public static string NormalizeCopiedText(string plain, string html)
        {
            string text;
            string reason;
            return TryNormalizeCopiedText(plain, html, out text, out reason)
                ? text : String.Empty;
        }

        public static bool TryNormalizeCopiedText(string plain, string html,
                                                  out string text, out string reason)
        {
            text = String.Empty;
            reason = String.Empty;
            if (String.IsNullOrWhiteSpace(plain) && String.IsNullOrWhiteSpace(html))
            {
                reason = "The clipboard is empty. Select the tab on the webpage and copy it first.";
                return false;
            }
            if ((plain != null && plain.Length > MaxHtmlLength) ||
                (html != null && html.Length > MaxHtmlLength))
            {
                reason = "The copied page is too large. Select only the tab or chord sheet on the webpage and copy it.";
                return false;
            }

            string plainCandidate = NormalizeLines(plain);
            string htmlCandidate = ExtractTabTextFromHtml(html);
            int plainStaff = CountStaffGroups(plainCandidate);
            int htmlStaff = CountStaffGroups(htmlCandidate);

            // Keep real UnicodeText exactly when it contains a usable staff.
            // HTML wins only when it preserves more complete six-line groups.
            if (plainStaff > 0 || htmlStaff > 0)
            {
                string winner = htmlStaff > plainStaff ? htmlCandidate : plainCandidate;
                // A lesson can contain a short fret intro followed by a full
                // chord-and-lyric chart. Keep both instead of cutting off the
                // song at the last staff line. Fret-only copies still use the
                // original staff-preserving path.
                string[] mixedLines = winner.Split('\n');
                int lyricPairs = 0;
                for (int i = 0; i < mixedLines.Length; i++)
                    if (IsChordLyricPair(mixedLines,i)) lyricPairs++;
                text = lyricPairs >= 1
                    ? RemoveNavigation(winner, FindSongTitle(winner), true)
                    : TrimToTab(winner);
                if (text.Length > MaxTextLength)
                {
                    reason = "The selected tab is too long. Select a shorter part of the score and copy it.";
                    text = String.Empty;
                    return false;
                }
                return true;
            }

            // The general paste command also accepts a recognizable 10-hole
            // harmonica sequence; Read tab text will ask for its instrument key.
            string harmonicaCandidate = HarmonicaTabLoader.IsHarmonicaTab(plainCandidate) ||
                HarmonicaTabLoader.LooksLikeUnlabeledHoleTab(plainCandidate) ? plainCandidate :
                HarmonicaTabLoader.IsHarmonicaTab(htmlCandidate) ||
                HarmonicaTabLoader.LooksLikeUnlabeledHoleTab(htmlCandidate) ? htmlCandidate : String.Empty;
            if (harmonicaCandidate.Length > 0)
            {
                if (harmonicaCandidate.Length > MaxTextLength)
                {
                    reason = "The copied harmonica tab is too long. Copy a shorter passage.";
                    return false;
                }
                text = harmonicaCandidate;
                return true;
            }

            // Chord/lyric pages often have no six-string staff. Leave actual
            // chord names and lyric positions alone; just remove page controls.
            string title = FindSongTitle(plainCandidate);
            bool htmlHasPre = !String.IsNullOrEmpty(html) &&
                Regex.IsMatch(html, @"<pre\b", RegexOptions.IgnoreCase);
            int plainChordSignal = CountChordSignal(plainCandidate);
            int htmlChordSignal = CountChordSignal(htmlCandidate);
            string chordCandidate = htmlHasPre && htmlChordSignal >= 2 &&
                htmlChordSignal * 2 >= plainChordSignal
                ? htmlCandidate : (HasChordMarkers(plainCandidate)
                    ? plainCandidate : (HasChordMarkers(htmlCandidate) ? htmlCandidate : String.Empty));
            if (chordCandidate.Length > 0)
            {
                text = RemoveNavigation(chordCandidate, title);
                if (text.Length > MaxTextLength)
                {
                    reason = "The selected chord sheet is too long. Select a shorter part and copy it.";
                    text = String.Empty;
                    return false;
                }
                return true;
            }

            string supplied = plainCandidate.Length > 0 ? plainCandidate : htmlCandidate;
            if (Regex.IsMatch(supplied.Trim(), @"^(?:https?://|www\.)\S+$", RegexOptions.IgnoreCase))
                reason = "Only a webpage link was copied. Open that page, select the actual tab or chords, and copy the selected music.";
            else
                reason = "The copied selection has no readable six-string tab or chord chart. Select the tab lines or chord-and-lyric text on the webpage and copy them.";
            return false;
        }

        public static string ExtractTabTextFromHtml(string html)
        {
            return ExtractTabTextFromHtml(html, true);
        }

        internal static string ExtractPreformattedMusic(string html)
        {
            if (String.IsNullOrWhiteSpace(html) || html.Length > MaxHtmlLength) return String.Empty;
            string markup = Regex.Replace(html, @"<!--[\s\S]*?-->|<script\b[^>]*>[\s\S]*?</script\s*>",
                String.Empty, RegexOptions.IgnoreCase);
            return ExtractTabTextFromHtml(markup, false);
        }

        private static string ExtractTabTextFromHtml(string html, bool allowPageText)
        {
            if (String.IsNullOrWhiteSpace(html) || html.Length > MaxHtmlLength)
                return String.Empty;
            string fragment = ExtractCfHtmlFragment(html);
            List<string> preBlocks = new List<string>();
            foreach (Match match in PrePattern.Matches(fragment))
            {
                string block = NormalizeLines(HtmlToText(match.Groups["body"].Value, true));
                if (CountStaffGroups(block) > 0 || HasChordMarkers(block))
                    preBlocks.Add(block.Trim('\n'));
            }
            if (preBlocks.Count > 0)
                return String.Join("\n\n", preBlocks.ToArray());

            foreach (Match match in WhiteSpaceBlockPattern.Matches(fragment))
            {
                string block = NormalizeLines(HtmlToText(match.Groups["body"].Value, true));
                if (CountStaffGroups(block) > 0 || HasChordMarkers(block))
                    preBlocks.Add(block.Trim('\n'));
            }
            if (preBlocks.Count > 0)
                return String.Join("\n\n", preBlocks.ToArray());

            return allowPageText ? NormalizeLines(HtmlToText(fragment, false)) : String.Empty;
        }

        public static string ExtractPageTextFromHtml(string html)
        {
            if (String.IsNullOrWhiteSpace(html) || html.Length > MaxHtmlLength) return String.Empty;
            return NormalizeLines(HtmlToText(ExtractCfHtmlFragment(html), false));
        }

        private static string ExtractCfHtmlFragment(string html)
        {
            const string startMarker = "<!--StartFragment-->";
            const string endMarker = "<!--EndFragment-->";
            int markerStart = html.IndexOf(startMarker, StringComparison.OrdinalIgnoreCase);
            int markerEnd = html.IndexOf(endMarker, StringComparison.OrdinalIgnoreCase);
            if (markerStart >= 0 && markerEnd > markerStart)
                return html.Substring(markerStart + startMarker.Length,
                                      markerEnd - markerStart - startMarker.Length);

            int start = -1;
            int end = -1;
            foreach (Match match in FragmentNumberPattern.Matches(html.Substring(0, Math.Min(html.Length, 1024))))
            {
                int position;
                if (!Int32.TryParse(match.Groups["value"].Value, out position))
                    continue;
                if (match.Groups["key"].Value.Equals("StartFragment", StringComparison.OrdinalIgnoreCase))
                    start = position;
                else
                    end = position;
            }
            if (start >= 0 && end > start)
            {
                // CF_HTML offsets are UTF-8 byte offsets from the beginning of
                // the clipboard payload. A Unicode character before the tab
                // must not shift the extraction by .NET UTF-16 char count.
                byte[] utf8 = Encoding.UTF8.GetBytes(html);
                if (end <= utf8.Length)
                    return Encoding.UTF8.GetString(utf8, start, end - start);
            }
            return html;
        }

        private static string HtmlToText(string html, bool preservePre)
        {
            if (String.IsNullOrEmpty(html)) return String.Empty;
            string result = Regex.Replace(html,
                @"<(?:script|style|noscript|svg)\b[^>]*>[\s\S]*?</(?:script|style|noscript|svg)\s*>",
                String.Empty, RegexOptions.IgnoreCase);
            result = Regex.Replace(result, @"<br\b[^>]*>", "\n", RegexOptions.IgnoreCase);
            if (!preservePre)
                result = Regex.Replace(result,
                    @"</?(?:div|p|section|article|main|h[1-6]|li|tr|table|pre)\b[^>]*>",
                    "\n", RegexOptions.IgnoreCase);
            result = Regex.Replace(result, @"<[^>]*>", String.Empty);
            result = WebUtility.HtmlDecode(result);
            return result;
        }

        private static string NormalizeLines(string value)
        {
            if (String.IsNullOrEmpty(value)) return String.Empty;
            string normalized = value.Replace("\r\n", "\n").Replace('\r', '\n')
                .Replace('\u00a0', ' ').Replace('\u2007', ' ').Replace('\u202f', ' ')
                .Replace("\u2028", "\n").Replace("\u2029", "\n")
                .Replace("\u200b", String.Empty).Replace("\ufeff", String.Empty);
            string[] lines = normalized.Split('\n');
            StringBuilder result = new StringBuilder(normalized.Length);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = ExpandTabs(lines[i]);
                // Some copied page renderings prefix the first music row with
                // an image credit and a source line number. Keep the actual
                // chord row instead of starting at the following lyric pair.
                Match creditedRow = Regex.Match(line,
                    @"^\s*Image\S*\s+L\d+:(?<music>\s+.+)$",
                    RegexOptions.IgnoreCase);
                if (creditedRow.Success &&
                    ChordRowPattern.IsMatch(creditedRow.Groups["music"].Value.Trim()))
                    line = creditedRow.Groups["music"].Value;
                if (line.IndexOf('|') >= 0)
                    line = line.Replace('\u2010', '-').Replace('\u2011', '-')
                        .Replace('\u2012', '-').Replace('\u2013', '-')
                        .Replace('\u2014', '-').Replace('\u2212', '-');
                // Some browser copies flatten six preformatted rows into one.
                // Split only before an unmistakable new string-label row.
                line = Regex.Replace(line,
                    @"(?<=[\|0-9xX\-])\s+(?=[eBGDAE]\|[-0-9xX])", "\n");
                result.Append(line);
                if (i + 1 < lines.Length) result.Append('\n');
            }
            string[] normalizedLines = result.ToString().Trim('\n').Split('\n');
            TabParser.NormalizeLegacyStaves(normalizedLines);
            return String.Join("\n", normalizedLines);
        }

        private static string ExpandTabs(string line)
        {
            if (line.IndexOf('\t') < 0) return line;
            StringBuilder expanded = new StringBuilder(line.Length + 16);
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '\t')
                {
                    int count = 8 - (expanded.Length % 8);
                    expanded.Append(' ', count);
                }
                else
                    expanded.Append(line[i]);
            }
            return expanded.ToString();
        }

        private static bool IsStaffLine(string line, out bool named, out bool hasNote)
        {
            named = false;
            hasNote = false;
            Match match = StaffPattern.Match(line);
            string body = match.Groups["body"].Value;
            if (!match.Success || body.Length < 3 || !Regex.IsMatch(body, @"[-0-9xXR]"))
                return false;
            string label = match.Groups["label"].Value;
            if (label.Length > 0 && Char.IsDigit(label[0]) && !body.Contains("-"))
                return false;
            named = label.Length > 0;
            hasNote = Regex.IsMatch(body, @"[0-9xXR]");
            return true;
        }

        private static int CountStaffGroups(string text)
        {
            if (String.IsNullOrEmpty(text)) return 0;
            string[] lines = text.Split('\n');
            int groups = 0;
            for (int i = 0; i + 5 < lines.Length; i++)
            {
                int named = 0;
                bool allStaff = true;
                bool notes = false;
                for (int row = 0; row < 6; row++)
                {
                    bool isNamed, hasNote;
                    if (!IsStaffLine(lines[i + row], out isNamed, out hasNote))
                    {
                        allStaff = false;
                        break;
                    }
                    if (isNamed) named++;
                    notes |= hasNote;
                }
                if (allStaff && notes && (named >= 4 || named == 0))
                {
                    groups++;
                    i += 5;
                }
            }
            return groups;
        }

        private static bool HasChordMarkers(string text)
        {
            return CountChordSignal(text) >= 2;
        }

        private static int CountChordSignal(string text)
        {
            if (String.IsNullOrEmpty(text)) return 0;
            int signal = InlineChordPattern.Matches(text).Count +
                         PipeChordPattern.Matches(text).Count;
            string[] lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (ChordRowPattern.IsMatch(line) || IsSectionChordLine(line))
                    signal += 2;
                else if (IsChordLyricPair(lines, i))
                    signal++;
            }
            return signal;
        }

        private static bool IsChordLyricPair(string[] lines, int index)
        {
            if (index + 1 >= lines.Length ||
                !ChordOnlyPattern.IsMatch(lines[index].Trim())) return false;
            string next = lines[index + 1].Trim();
            return next.Length >= 8 && next.IndexOf(' ') >= 0 &&
                   !ChordOnlyPattern.IsMatch(next) &&
                   !IsNavigationLine(next) && !SectionHeadingPattern.IsMatch(next);
        }

        private static string TrimToTab(string source)
        {
            string[] lines = source.Split('\n');
            int first = -1;
            int last = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                bool named, hasNote;
                if (!IsStaffLine(lines[i], out named, out hasNote)) continue;
                if (first < 0) first = i;
                last = i;
            }
            if (first < 0) return RemoveNavigation(source, String.Empty);

            string title = String.Empty;
            for (int i = Math.Max(0, first - 12); i < first; i++)
            {
                string candidate = lines[i].Trim();
                if (candidate.Length > 0 && candidate.Length <= 100 &&
                    !IsNavigationLine(candidate) &&
                    !candidate.StartsWith("Tuning:", StringComparison.OrdinalIgnoreCase) &&
                    !candidate.StartsWith("Key:", StringComparison.OrdinalIgnoreCase) &&
                    !candidate.StartsWith("ASCII Tablature", StringComparison.OrdinalIgnoreCase) &&
                    !candidate.StartsWith("(/)", StringComparison.Ordinal))
                    title = candidate;
            }
            StringBuilder result = new StringBuilder();
            if (title.Length > 0) result.AppendLine(title);
            for (int i = first; i <= last; i++)
            {
                string line = lines[i];
                if (IsNavigationLine(line.Trim())) continue;
                result.AppendLine(line);
            }
            return result.ToString().TrimEnd('\r', '\n');
        }

        private static string FindSongTitle(string source)
        {
            if (String.IsNullOrEmpty(source)) return String.Empty;
            string[] lines = source.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (SongTitlePattern.IsMatch(line))
                    return StripSongHeading(line);
                if (StackedSongTitlePattern.IsMatch(line))
                    for (int next = i + 1; next < Math.Min(lines.Length, i + 5); next++)
                    {
                        string byline = lines[next].Trim();
                        if (byline.Length == 0) continue;
                        if (Regex.IsMatch(byline, @"^by\s+.{2,80}$",
                                          RegexOptions.IgnoreCase))
                            return StripSongHeading(line);
                        break;
                    }
            }
            // Whole-page browser copies often expose the visible song name as
            // an H1 heading. Preserve it before trimming page navigation, so
            // a nearby "Buy a Guitar Course" link cannot become the title.
            foreach (string raw in lines)
            {
                Match heading = Regex.Match(raw.Trim(), @"^#\s+(?!#)(?<name>.+)$");
                if (!heading.Success) continue;
                string title = StripSongHeading(heading.Groups["name"].Value);
                if (title.Length >= 2 && title.Length <= 100 &&
                    !SectionHeadingPattern.IsMatch(title) &&
                    !Regex.IsMatch(title,
                        @"^(?:home|songs|chords|tabs|chord chart|guitar lesson|guitar chords|about this tab)$",
                        RegexOptions.IgnoreCase))
                    return title;
            }
            // Some sites put a plain song/artist pair above the chart instead
            // of an H1 heading. Use the nearby byline or key label as evidence
            // so a later "Show chords" control cannot become the song title.
            for (int i = 2; i < Math.Min(lines.Length, 45); i++)
            {
                if (!Regex.IsMatch(lines[i].Trim(), @"^Written by\b",
                                   RegexOptions.IgnoreCase)) continue;
                string title = lines[i - 2].Trim();
                if (PlausibleSongTitle(title)) return title;
            }
            List<string> opening = new List<string>();
            for (int i = 0; i < Math.Min(lines.Length, 12) && opening.Count < 3; i++)
                if (!String.IsNullOrWhiteSpace(lines[i])) opening.Add(lines[i].Trim());
            if (opening.Count == 3 &&
                Regex.IsMatch(opening[2], @"^(?:Tom|Key|Tuning)\s*:",
                              RegexOptions.IgnoreCase) &&
                PlausibleSongTitle(opening[0]))
                return opening[0];
            if (opening.Count >= 2 &&
                Regex.IsMatch(opening[1], @"^By\s+.{2,80}$",
                              RegexOptions.IgnoreCase) &&
                PlausibleSongTitle(opening[0]))
                return opening[0];
            foreach (string raw in lines)
            {
                Match lesson = Regex.Match(raw.Trim(),
                    @"^How to play (?<title>.+?) by .{2,80}$",
                    RegexOptions.IgnoreCase);
                if (lesson.Success && PlausibleSongTitle(lesson.Groups["title"].Value))
                    return lesson.Groups["title"].Value.Trim();
            }
            return String.Empty;
        }

        private static bool PlausibleSongTitle(string title)
        {
            return title.Length >= 2 && title.Length <= 100 &&
                !IsNavigationLine(title) &&
                !SectionHeadingPattern.IsMatch(title) &&
                !Regex.IsMatch(title,
                    @"^(?:show chords|buy|sign up|advertising|home page|guitar chords|key|tuning)\b",
                    RegexOptions.IgnoreCase);
        }

        private static string StripSongHeading(string heading)
        {
            string title = Regex.Replace((heading ?? String.Empty).Trim(),
                @"^#+\s*", String.Empty);
            title = Regex.Replace(title,
                @"\s+(?:Chords?|Tabs?|Guitar Tab)(?:\s*(?:&|and)\s*Guitar Lesson)?(?:\s+by\s+.+)?\s*$",
                String.Empty, RegexOptions.IgnoreCase);
            title = Regex.Replace(title,
                @"\s+(?:Guitar Chords|Chord Chart|Chord Sheet|Guitar Lesson)\s*$",
                String.Empty, RegexOptions.IgnoreCase);
            return title.Trim(' ', '-', ':', '|');
        }

        private static bool IsChordLine(string line)
        {
            string trimmed = line.Trim();
            return InlineChordPattern.IsMatch(trimmed) ||
                   PipeChordPattern.Matches(trimmed).Count >= 2 ||
                   ChordRowPattern.IsMatch(trimmed) || IsSectionChordLine(trimmed);
        }

        private static bool IsSectionChordLine(string line)
        {
            // Real chord sheets can put an instrument cue between the section
            // name and its progression, such as "Intro (w/harmonica): D A G".
            // Recognize the written chord sequence before page navigation is
            // trimmed, or the entire first section is lost from the reading.
            Match section = Regex.Match(line,
                @"^(?:intro|verse|chorus|pre[ -]?chorus|bridge|solo|outro|refrain|instrumental|hook)\s*\d*\s*(?:\([^\r\n)]{1,60}\)\s*)?:\s*(.+)$",
                RegexOptions.IgnoreCase);
            if (!section.Success) return false;
            string progression = Regex.Replace(section.Groups[1].Value.Trim(), @"\s+(?:x\s*\d+|\d+\s*x)\s*$", "", RegexOptions.IgnoreCase);
            return ChordRowPattern.IsMatch(progression);
        }

        private static int FindFirstChartLine(string[] lines)
        {
            // Whole lesson pages often show strumming demonstrations before
            // the song chart. Start at an explicit chart heading so Down/Up
            // stroke letters and practice examples do not become song chords.
            for (int i=0;i<lines.Length;i++)
            {
                string heading=lines[i].Trim();
                if (heading.Length<100 &&
                    (!Regex.IsMatch(heading,@"^(?:chord chart|chord sheet)\s*:?$",RegexOptions.IgnoreCase) || heading.EndsWith(":")) &&
                    Regex.IsMatch(heading,@"\b(?:chord chart|chord sheet)\s*:?$",RegexOptions.IgnoreCase) &&
                    !Regex.IsMatch(heading,@"\b(?:strumming|lesson|buy|course|image|http)\b",RegexOptions.IgnoreCase))
                    return i;
            }
            // A whole-page copy often has a chord inventory near the title.
            // Find the first actual chord row, then include a nearby heading.
            int firstChord = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (!IsChordLine(lines[i]) && !IsChordLyricPair(lines, i))
                    continue;
                bool inventory = false;
                for (int previous = Math.Max(0, i - 2); previous < i; previous++)
                    if (lines[previous].Trim().Equals("CHORDS", StringComparison.OrdinalIgnoreCase))
                        inventory = true;
                // A labelled section is part of the chart even if a site puts
                // a CHORDS heading immediately above it. Only skip the bare
                // chord-name inventory beneath that heading.
                if (inventory && !IsSectionChordLine(lines[i])) continue;
                firstChord = i;
                break;
            }
            if (firstChord < 0) return 0;
            int start = firstChord;
            for (int i = Math.Max(0, firstChord - 12); i < firstChord; i++)
                if (SectionHeadingPattern.IsMatch(lines[i].Trim()))
                    start = Math.Min(start, i);
            // Some lessons put a short explanation before an actual, clearly
            // headed chord chart. Keep that heading but exclude the lesson's
            // navigation and prose when the chart itself is in a full-page copy.
            for (int i = Math.Max(0, firstChord - 16); i < firstChord; i++)
                if (Regex.IsMatch(lines[i].Trim(),
                    @"(?:^|\s)(?:chord chart|chord sheet)\s*:?\s*$",
                    RegexOptions.IgnoreCase))
                    start = i;
            return start;
        }

        private static string RemoveNavigation(string source, string pageTitle,
                                               bool preserveStaff = false)
        {
            string[] lines = source.Split('\n');
            StringBuilder result = new StringBuilder();
            int start = FindFirstChartLine(lines);
            if (preserveStaff)
                for (int i = 0; i < lines.Length; i++)
                {
                    bool named, hasNote;
                    if (!IsStaffLine(lines[i], out named, out hasNote)) continue;
                    start = Math.Min(start, Math.Max(0, i - 2));
                    break;
                }
            string title = pageTitle.Length > 0 ? pageTitle : FindSongTitle(source);
            if (title.Length > 0 && (start >= lines.Length ||
                !lines[start].Trim().Equals(title, StringComparison.OrdinalIgnoreCase)))
                result.AppendLine("Title: " + title);
            int blank = 0;
            for (int i = start; i < lines.Length; i++)
            {
                string line = lines[i];
                if (IsFooterLine(line.Trim())) break;
                if (IsNavigationLine(line.Trim())) continue;
                if (String.IsNullOrWhiteSpace(line))
                {
                    if (++blank > 2) continue;
                }
                else blank = 0;
                result.AppendLine(line);
            }
            return result.ToString().Trim();
        }

        private static bool IsFooterLine(string line)
        {
            if (Regex.IsMatch(line,@"^(?:we do not distribute|find this website helpful|get more tips|subscribe today|related artists)\b",RegexOptions.IgnoreCase)) return true;
            return Regex.IsMatch(line,
                @"^(?:other versions(?: & arrangements)?|about this tab|related (?:songs|tabs)|you may also like|improve this tab|comments(?: \(\d+\))?|more from .+|was this info helpful\??|return to (?:all )?songs\b.*|this (?:file|tab|chord chart) is the author.s own work\b.*|.*intended solely for private study\b.*)$",
                RegexOptions.IgnoreCase);
        }

        private static bool IsNavigationLine(string line)
        {
            if (line.Length == 0) return false;
            if (Regex.IsMatch(line, @"^(?:https?://|www\.)\S+$", RegexOptions.IgnoreCase)) return true;
            return Regex.IsMatch(line,
                @"^(?:home|search|login|log in|sign up!?|register|tabs|courses|songbooks|articles|forums|\+?\s*publish tab|pro\+|chords|strumming|add to songbook|transpose|font|share|print|privacy|terms|contact|rate for accuracy|other versions(?: & arrangements)?|last updated:.*|submitted by.*|copy|copied!|ascii view|alphatab view)$",
                RegexOptions.IgnoreCase);
        }
    }
}
