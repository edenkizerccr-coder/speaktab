using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    public sealed class TabDocument
    {
        public string Title;
        public List<TabEvent> Events;
        public string[] RawLines;
        public int TabBlockCount;
        public int MeasureCount;
        public string[] StringLabels;
        public bool HasPrintedStringLabels;
        public bool HasPrintedStringNumbers;
        // Capo fret stated in the tab header (0 = none). Playback sounds
        // this many semitones above the written fingering; reading stays
        // written.
        public int Capo;

        public TabDocument()
        {
            Title = "Untitled tablature";
            Events = new List<TabEvent>();
            RawLines = new string[0];
            StringLabels = new string[] { "e", "B", "G", "D", "A", "E" };
        }
    }

    public sealed class TabEvent
    {
        // Number, LineNumber, and Column are one-based. Column is measured from
        // the first character after the opening | on each staff line.
        public int Number;
        public int LineNumber;
        public int Column;
        public int Measure;
        // An explicitly approximate beat on a four-beat grid, inferred only
        // from the printed horizontal spacing within this text-tab measure.
        public double EstimatedBeat;
        public bool IsRest;
        public string Description;
        public string Detail;
        public string SpokenText;

        // High string to low string, in the order displayed in the tab. A
        // muted or unplayed string has -1. A harmonic uses its printed fret.
        public int[] Frets;
        public List<string> ReadingNotes = new List<string>();

        public TabEvent()
        {
            Description = String.Empty;
            Detail = String.Empty;
            SpokenText = String.Empty;
            Frets = new int[] { -1, -1, -1, -1, -1, -1 };
        }
    }

    public static class TabParser
    {
        private sealed class StaffLine
        {
            public string Label;
            public string Body;
            public bool NumericListRow;
        }

        private sealed class NoteItem
        {
            public int StringIndex;
            public int Fret;
            public bool Muted;
            public bool Rest;
            public string Phrase;
        }

        private static readonly Regex LabelPattern =
            new Regex(@"^[A-Ga-g](?:#|b)?$", RegexOptions.Compiled);

        private static readonly Regex CapoEnglishPattern = new Regex(
            @"\bcapo\s*:?\s*(?:on\s+)?(?:at\s+)?(?:fret\s+)?(\d{1,2})\b",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex CapoChinesePattern = new Regex(
            @"变调夹\s*[:：]?\s*(\d{1,2})\s*品|夹\s*(\d{1,2})\s*品",
            RegexOptions.Compiled);

        // A capo stated in the header (before the first staff block, within
        // the first fifteen lines), so a capo mentioned later in lyrics or
        // notes cannot retune playback. The first statement wins; the
        // result is clamped to 0-12 and 0 means no capo.
        internal static int DetectCapo(string[] lines)
        {
            if (lines == null) return 0;
            int limit = Math.Min(lines.Length, 15);
            for (int i = 0; i < limit; i++)
            {
                string line = lines[i] ?? String.Empty;
                StaffLine staff;
                if (TryReadStaffLine(line, out staff)) break;
                Match match = CapoEnglishPattern.Match(line);
                if (!match.Success) match = CapoChinesePattern.Match(line);
                if (!match.Success) continue;
                for (int group = 1; group < match.Groups.Count; group++)
                {
                    if (!match.Groups[group].Success || match.Groups[group].Length == 0) continue;
                    int capo;
                    if (Int32.TryParse(match.Groups[group].Value, out capo))
                        return Math.Max(0, Math.Min(12, capo));
                }
            }
            return 0;
        }

        private static readonly Regex ColonStaffPattern = new Regex(
            @"^\s*(?<label>[A-Ga-g](?:#|b)?)?\s*:(?<body>[-0-9xX\s:hHpPbBrRsStTlLvV~/\\().<>^=+*]+)$");
        private static readonly Regex BareNamedStaffPattern = new Regex(
            @"^\s*(?<label>[A-Ga-g](?:#|b)?)\s*(?<body>-[\s\-0-9xX|hHpPbBrRsStTlLvV~/\\().<>^=+*]+?)(?:[ \t]{2,}[A-Za-z]{2,}\b.*)?\s*$");
        private static readonly Regex BareDashedStaffPattern = new Regex(
            @"^(?<body>\s*--[\s\-0-9xX|hHpPbBrRsStTlLvV~/\\().<>^=+*]*)$");
        private static readonly Regex TabGlyphs = new Regex(@"[\u2502\u2503\u2551\u2010-\u2014\u2212\u2500]");
        private static readonly Regex GlyphStaffStart = new Regex(@"^\s*(?:[A-Ga-g](?:#|b)?|[1-6])?\s*[-|:]");

        // Convert only complete six-string systems. A colon in a heading or a
        // pitch letter at the start of ordinary prose is never a string row.
        internal static void NormalizeLegacyStaves(string[] lines)
        {
            // Replace display glyphs one for one to keep the fret columns.
            for (int index = 0; index < lines.Length; index++)
            {
                string line = lines[index];
                if (line.Length > 10000 || !TabGlyphs.IsMatch(line)) continue;
                string plain = TabGlyphs.Replace(line, glyph =>
                    "\u2502\u2503\u2551".IndexOf(glyph.Value[0]) >= 0 ? "|" : "-");
                if (GlyphStaffStart.IsMatch(plain) && plain.IndexOf('-') >= 0)
                    lines[index] = plain;
            }

            var rows = new Match[6];
            var patterns = new[] { ColonStaffPattern, BareNamedStaffPattern, BareDashedStaffPattern };
            for (int index = 0; index + 5 < lines.Length; index++)
            {
                if (lines[index].Length > 10000) continue;
                Regex pattern = null;
                foreach (Regex candidate in patterns)
                {
                    rows[0] = candidate.Match(lines[index]);
                    if (!rows[0].Success) continue;
                    pattern = candidate;
                    break;
                }
                if (pattern == null) continue;
                int row = 0;
                bool hasNote = false;
                for (; row < rows.Length; row++)
                {
                    if (lines[index + row].Length > 10000) break;
                    if (row > 0) rows[row] = pattern.Match(lines[index + row]);
                    if (!rows[row].Success) break;
                    string body = rows[row].Groups["body"].Value;
                    if (!body.Contains("-")) break;
                    hasNote |= Regex.IsMatch(body, @"[0-9xX]");
                }
                if (row != rows.Length || !hasNote) continue;
                for (row = 0; row < rows.Length; row++)
                {
                    string body = rows[row].Groups["body"].Value.TrimEnd();
                    lines[index + row] = rows[row].Groups["label"].Value + "|" + body.Replace(':', '|');
                }
                index += rows.Length - 1;
            }
        }

        public static TabDocument Parse(string text)
        {
            return ParseCore(text, false);
        }

        public static TabDocument ParsePdfText(string text)
        {
            return ParseCore(text, true);
        }

        private static TabDocument ParseCore(string text, bool rejectNumericLists)
        {
            TabDocument document = new TabDocument();
            if (text == null)
                text = String.Empty;
            if (text.Length > 1000000)
                throw new FormatException(Loc.T("Tab text is too large. Split it into files smaller than one million characters."));

            document.RawLines = text.Replace("\r\n", "\n").Replace('\r', '\n')
                                    .Split(new char[] { '\n' });
            document.Capo = DetectCapo(document.RawLines);
            foreach (string rawLine in document.RawLines)
                if (rawLine.Length > 10000)
                    throw new FormatException(Loc.T("A tab line is over 10,000 characters. Split this tab into shorter sections."));
            NormalizeLegacyStaves(document.RawLines);
            ValidateNumberedStringStaves(document.RawLines);
            bool titleFound = false;

            for (int lineIndex = 0; lineIndex < document.RawLines.Length; lineIndex++)
            {
                if (TabTextLayout.IsMeasureHeading(document.RawLines, lineIndex)) continue;
                StaffLine[] staff = new StaffLine[6];
                bool block = lineIndex + 5 < document.RawLines.Length;
                if (block)
                {
                    for (int row = 0; row < 6; row++)
                    {
                        if (!TryReadStaffLine(document.RawLines[lineIndex + row], out staff[row]))
                        {
                            block = false;
                            break;
                        }
                    }
                    if (block && !LooksLikeSixStringStaff(staff, rejectNumericLists))
                        block = false;
                }

                if (block)
                {
                    if (document.TabBlockCount == 0)
                    {
                        document.HasPrintedStringLabels = true;
                        document.HasPrintedStringNumbers = true;
                        for (int row = 0; row < 6; row++)
                        {
                            if (staff[row].Label.Length > 0)
                                document.StringLabels[row] = staff[row].Label;
                            if (!LabelPattern.IsMatch(staff[row].Label))
                                document.HasPrintedStringLabels = false;
                            if (!IsNumberedStringLabel(staff[row].Label))
                                document.HasPrintedStringNumbers = false;
                        }
                    }
                    document.TabBlockCount++;
                    int measureBase = document.MeasureCount;
                    document.MeasureCount += CountMeasures(staff[0].Body);
                    ReadEvents(document, staff, lineIndex, measureBase);
                    lineIndex += 5;
                    continue;
                }

                if (!titleFound)
                {
                    string candidate = document.RawLines[lineIndex].Trim();
                    StaffLine ignored;
                    if (candidate.Length > 0 &&
                        !candidate.StartsWith("#", StringComparison.Ordinal) &&
                        !TryReadStaffLine(candidate, out ignored) &&
                        !candidate.StartsWith("Artist:", StringComparison.OrdinalIgnoreCase) &&
                        !candidate.StartsWith("Tuning:", StringComparison.OrdinalIgnoreCase) &&
                        !candidate.StartsWith("Capo:", StringComparison.OrdinalIgnoreCase))
                    {
                        if (candidate.StartsWith("Title:", StringComparison.OrdinalIgnoreCase))
                            candidate = candidate.Substring(6).Trim();
                        if (candidate.Length > 0)
                        {
                            document.Title = candidate;
                            titleFound = true;
                        }
                    }
                }
            }

            return document;
        }

        internal static bool HasUnconsumedLowercaseR(string body)
        {
            for(int column=0;column<(body??String.Empty).Length;)
            {
                NoteItem item;int next;
                if(TryReadNote(body,column,0,out item,out next)){column=next;continue;}
                if(body[column]=='r')return true;
                column++;
            }
            return false;
        }

        private static bool TryReadStaffLine(string line, out StaffLine staff)
        {
            staff = null;
            if (line == null)
                return false;

            string label = String.Empty, body;
            // Only 1 through 6 can explicitly label strings. A prefix such as
            // 0| or 10| remains a fret followed by a bar in legacy bare tab.
            Match labelled=Regex.Match(line,@"^\s*(?<label>[A-Ga-g](?:#|b)?|[1-6])\s*\|");
            if(labelled.Success){label=labelled.Groups["label"].Value;body=line.Substring(labelled.Length);}
            else {
                string trimmed=line.TrimStart();
                if(trimmed.StartsWith("|",StringComparison.Ordinal))body=trimmed.Substring(1);
                else if(Regex.IsMatch(trimmed,@"^[-0-9xX]") && Regex.IsMatch(trimmed,@"^[\s\-0-9xX|:hHpPbBrRsStTlLvV~/\\().<>^=+*]+$"))body=line;
                else return false;
            }
            bool hasTabCharacter = false;
            for (int i = 0; i < body.Length; i++)
            {
                char c = body[i];
                if (c == '-' || c == 'x' || c == 'X' || c == 'R' || Char.IsDigit(c))
                {
                    hasTabCharacter = true;
                    break;
                }
            }
            if (!hasTabCharacter)
                return false;

            staff = new StaffLine();
            staff.Label = label;
            staff.Body = body;
            staff.NumericListRow = Regex.IsMatch(line, @"^\s*\d+(?:\s+\d+)*\s*$");
            return true;
        }

        private static bool LooksLikeSixStringStaff(StaffLine[] staff, bool rejectNumericLists)
        {
            bool numbered = false;
            for (int row = 0; row < 6; row++)
                numbered |= IsNumberedStringLabel(staff[row].Label);
            if (numbered)
            {
                for (int row = 0; row < 6; row++)
                    if (staff[row].Label != (row + 1).ToString()) return false;
                return true;
            }
            int named = 0;
            int unnamed = 0;
            for (int row = 0; row < 6; row++)
            {
                if (staff[row].Label.Length == 0)
                    unnamed++;
                else
                    named++;
            }
            // Normal six-line staves may omit all names. A mixed staff is
            // accepted for hand-written tabs, but fewer than four names is
            // otherwise too easy to confuse with prose or a legend.
            if (unnamed != 6 && named < 4)
                return false;
            // PDF text order can put six page/measure labels on adjacent
            // lines. Numbers alone establish neither six strings nor frets.
            // Explicit string labels, bars and dashed tab lines retain their
            // existing import behavior.
            if (rejectNumericLists && unnamed == 6)
            {
                bool numericList = true;
                for (int row = 0; row < 6; row++)
                    numericList &= staff[row].NumericListRow;
                if (numericList) return false;
            }
            return true;
        }

        private static bool IsNumberedStringLabel(string label)
        {
            return Regex.IsMatch(label ?? String.Empty, @"^[1-6]$");
        }

        private static void ValidateNumberedStringStaves(string[] lines)
        {
            var run = new List<StaffLine>();
            for (int i = 0; i <= lines.Length; i++)
            {
                StaffLine staff;
                if (i < lines.Length && !TabTextLayout.IsMeasureHeading(lines, i) && TryReadStaffLine(lines[i], out staff))
                {
                    run.Add(staff);
                    continue;
                }
                bool numbered = false;
                foreach (StaffLine row in run) numbered |= IsNumberedStringLabel(row.Label);
                if (numbered)
                {
                    if (run.Count % 6 != 0)
                        throw new FormatException(Loc.T("Numbered tablature must preserve six complete string lines labelled 1 through 6, from top to bottom. No string lines were removed or added."));
                    for (int block = 0; block < run.Count; block += 6)
                    {
                        bool blockNumbered = false;
                        for (int row = 0; row < 6; row++)
                            blockNumbered |= IsNumberedStringLabel(run[block + row].Label);
                        if (!blockNumbered) continue;
                        for (int row = 0; row < 6; row++)
                            if (run[block + row].Label != (row + 1).ToString())
                                throw new FormatException(Loc.T("Numbered tab string labels must be 1, 2, 3, 4, 5, 6 from top to bottom. Reversed, duplicate, missing or mixed pitch/number labels are ambiguous; no partial staff was imported."));
                    }
                }
                run.Clear();
            }
        }

        private static void ReadEvents(TabDocument document, StaffLine[] staff,
                                       int lineIndex, int measureBase)
        {
            SortedDictionary<int, List<NoteItem>> byColumn =
                new SortedDictionary<int, List<NoteItem>>();

            for (int row = 0; row < 6; row++)
            {
                string body = staff[row].Body;
                for (int column = 0; column < body.Length; )
                {
                    NoteItem item;
                    int nextColumn;
                    if (TryReadNote(body, column, row, out item, out nextColumn))
                    {
                        List<NoteItem> atColumn;
                        if (!byColumn.TryGetValue(column, out atColumn))
                        {
                            atColumn = new List<NoteItem>();
                            byColumn.Add(column, atColumn);
                        }
                        atColumn.Add(item);
                        column = nextColumn;
                    }
                    else
                        column++;
                }
            }

            int measure = 1;
            int scanColumn = 0;
            int segmentStart = 0;
            string topBody = staff[0].Body;
            foreach (KeyValuePair<int, List<NoteItem>> pair in byColumn)
            {
                if (document.Events.Count >= 10000)
                    throw new FormatException(Loc.T("This tab has more than 10,000 notes or chords. Split it into smaller files."));
                while (scanColumn < pair.Key && scanColumn < topBody.Length)
                {
                    if (topBody[scanColumn] == '|')
                    {
                        if (HasSegmentContent(topBody, segmentStart, scanColumn))
                            measure++;
                        segmentStart = scanColumn + 1;
                    }
                    scanColumn++;
                }
                TabEvent tabEvent = new TabEvent();
                tabEvent.Number = document.Events.Count + 1;
                tabEvent.LineNumber = lineIndex + 1;
                tabEvent.Column = pair.Key + 1;
                tabEvent.Measure = measureBase + measure;
                int segmentEnd = topBody.IndexOf('|', Math.Min(pair.Key, topBody.Length));
                if (segmentEnd < 0) segmentEnd = topBody.Length;
                int segmentWidth = Math.Max(1, segmentEnd - segmentStart);
                double fraction = Math.Max(0.0, Math.Min(0.999,
                    (double)(pair.Key - segmentStart) / segmentWidth));
                // Text spacing gives only an approximate location. Keep the
                // displayed guess on quarter/eighth/sixteenth subdivisions.
                tabEvent.EstimatedBeat = Math.Min(4.75,
                    Math.Max(1.0, Math.Round((1.0 + 4.0 * fraction) * 4.0) / 4.0));

                List<string> phrases = new List<string>();
                int soundingCount = 0;
                tabEvent.IsRest = pair.Value.TrueForAll(item => item.Rest);
                for (int n = 0; n < pair.Value.Count; n++)
                {
                    NoteItem item = pair.Value[n];
                    if (item.Rest)
                    {
                        phrases.Add(tabEvent.IsRest ? "written rest, duration not encoded" : "string "+(item.StringIndex+1)+" rest, duration not encoded");
                        tabEvent.ReadingNotes.Add("Written rest; duration not encoded");
                        continue;
                    }
                    string label = staff[item.StringIndex].Label;
                    if (label.Length == 0)
                        label = document.StringLabels[item.StringIndex];
                    string stringName = GetStringName(item.StringIndex, label);
                    phrases.Add(stringName + ", " + item.Phrase);
                    tabEvent.ReadingNotes.Add("String "+(item.StringIndex+1)+", "+item.Phrase);
                    if (!item.Muted)
                    {
                        tabEvent.Frets[item.StringIndex] = item.Fret;
                        soundingCount++;
                    }
                }

                string notes = String.Join("; ", phrases.ToArray());
                if (pair.Value.Count > 1)
                    tabEvent.Description = "Measure " + tabEvent.Measure + ", " +
                        (soundingCount > 1 ? "chord: " : "together: ") + notes;
                else
                    tabEvent.Description = "Measure " + tabEvent.Measure + ", " + notes;

                tabEvent.SpokenText = tabEvent.Description + ".";
                tabEvent.Detail = tabEvent.SpokenText;
                document.Events.Add(tabEvent);
            }
        }

        private static int CountMeasures(string body)
        {
            int count = 0;
            int segmentStart = 0;
            for (int i = 0; i < body.Length; i++)
            {
                if (body[i] == '|')
                {
                    if (HasSegmentContent(body, segmentStart, i))
                        count++;
                    segmentStart = i + 1;
                }
            }
            if (HasSegmentContent(body, segmentStart, body.Length))
                count++;
            return Math.Max(1, count);
        }

        private static bool HasSegmentContent(string body, int from, int to)
        {
            for (int i = from; i < to; i++)
                if (!Char.IsWhiteSpace(body[i]))
                    return true;
            return false;
        }

        private static string GetStringName(int index, string label)
        {
            // A printed string number does not establish its tuning or pitch.
            if (IsNumberedStringLabel(label))
                return "string " + (index + 1);
            string name = label.ToUpperInvariant();
            if (index == 0)
                name = "high " + name;
            else if (index == 5)
                name = "low " + name;
            return "string " + (index + 1) + " (" + name + ")";
        }

        private static bool TryReadNote(string body, int start, int stringIndex,
                                        out NoteItem item, out int nextColumn)
        {
            item = null;
            nextColumn = start + 1;
            if (start >= body.Length)
                return false;

            int pos = start;
            // Uppercase R standing alone is the explicit text-tab rest marker.
            // The technique loop still consumes 5R7 as a release to fret 7.
            if (body[pos] == 'R')
            {
                item = new NoteItem { StringIndex = stringIndex, Fret = -1, Rest = true, Phrase = "written rest, duration not encoded" };
                nextColumn = pos + 1;
                return true;
            }
            int fret = -1;
            bool muted = false;
            bool harmonic = false;

            if (body[pos] == '<')
            {
                int end;
                int value;
                if (!TryReadFret(body, pos + 1, out value, out end) ||
                    end >= body.Length || body[end] != '>')
                    return false;
                fret = value;
                harmonic = true;
                pos = end + 1;
            }
            else if (body[pos] == 'x' || body[pos] == 'X')
            {
                muted = true;
                pos++;
            }
            else if (Char.IsDigit(body[pos]))
            {
                if (!TryReadFret(body, pos, out fret, out pos))
                    return false;
            }
            else
                return false;

            StringBuilder phrase = new StringBuilder();
            if (muted)
                phrase.Append("muted");
            else if (harmonic)
                phrase.Append("harmonic at fret ").Append(fret);
            else
                phrase.Append("fret ").Append(fret);

            while (pos < body.Length)
            {
                char technique = body[pos];
                if (technique == '~')
                {
                    while (pos < body.Length && body[pos] == '~')
                        pos++;
                    phrase.Append(", vibrato");
                    continue;
                }

                string action = TechniqueName(technique);
                if (action == null)
                    break;

                int target;
                int afterTarget;
                int targetStart = pos + 1;
                bool parenthesized = targetStart < body.Length &&
                                     body[targetStart] == '(';
                if (parenthesized)
                    targetStart++;
                if (TryReadFret(body, targetStart, out target, out afterTarget))
                {
                    if (parenthesized && afterTarget < body.Length &&
                        body[afterTarget] == ')')
                        afterTarget++;
                    phrase.Append(", ").Append(action).Append(" to fret ")
                          .Append(target);
                    pos = afterTarget;
                }
                else if (technique == '/' || technique == '\\' ||
                         technique == 'b' || technique == 'B' ||
                         technique == 'r' || technique == 'R')
                {
                    phrase.Append(", ").Append(action);
                    pos++;
                }
                else
                    break;
            }

            item = new NoteItem();
            item.StringIndex = stringIndex;
            item.Fret = fret;
            item.Muted = muted;
            item.Phrase = phrase.ToString();
            nextColumn = pos;
            return true;
        }

        private static bool TryReadFret(string text, int start, out int fret,
                                        out int end)
        {
            fret = -1;
            end = start;
            if (start >= text.Length || !Char.IsDigit(text[start]))
                return false;
            int value = 0;
            while (end < text.Length && Char.IsDigit(text[end]))
            {
                int digit = text[end] - '0';
                if (value > (Int32.MaxValue - digit) / 10)
                    return false;
                value = value * 10 + digit;
                end++;
            }
            fret = value;
            return true;
        }

        private static string TechniqueName(char c)
        {
            switch (c)
            {
                case 'h': case 'H': return "hammer on";
                case 'p': case 'P': return "pull off";
                case 'b': case 'B': return "bend";
                case 'r': case 'R': return "release";
                case '/': return "slide up";
                case '\\': return "slide down";
                case 's': case 'S': return "slide";
                case 't': case 'T': return "tap";
                default: return null;
            }
        }
    }
}
