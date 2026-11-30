using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // Converts files that actually name their chords into a simple practice
    // guide. A fret-only six-line tab is intentionally left to TabParser.
    public static class ChordFileLoader
    {
        private const int MaxBars = 1000;

        private sealed class Shape
        {
            public string Name;
            public int[] Frets;

            public Shape(string name, int[] frets)
            {
                Name = name;
                Frets = frets;
            }
        }

        private sealed class NamedBar
        {
            public int PrintedNumber;
            public string Section;
            public Shape Chord;
            public string LyricCue;
            public string LyricText;
        }

        private static readonly Dictionary<string, Shape> Shapes = MakeShapes();
        private static readonly Regex BarPattern = new Regex(
            @"^\s*Bar\s+(?<number>\d+)\s*[,\:\-]\s*(?<chord>[A-G1-7b#][A-Za-z0-9#b+/\-()]*)\s*(?:\:\s*beat\s*1\b|\.\s*Frets\s*\:|\s*$)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex BarStartPattern = new Regex(
            @"^\s*Bar\s+\d+\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex ChordTokenPattern = new Regex(
            @"^[A-G][A-Za-z0-9#b+/\-]*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex SectionPattern = new Regex(
            @"^(?:Intro|Verse(?:\s+\d+)?|Pre[ -]?chorus(?:\s+\d+)?|Chorus(?:\s+\d+)?|Bridge(?:\s*\d+)?|Outro|Instrumental(?:\s+break)?|Solo|Interlude|Refrain|Hook)(?:\s+\d+)?$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex WebpageTitlePattern = new Regex(
            @"^(?<title>.+?)\s+(?:Chords?|Tabs?)\s+by\s+\S.+$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex ChartHeadingTitlePattern = new Regex(
            @"^(?<title>[^\r\n:]{2,85}?)\s+(?:(?:Guitar\s+)?Chords?(?:\s*&\s*Guitar\s+Lesson)?|Chord\s+Chart|Tabs?)(?:\s*:|\s*$)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex MeterPattern = new Regex(
            @"\b(?:time\s+signature|meter|time)\s*:\s*(?<meter>\d+\s*/\s*\d+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex CapoOrTuningPattern = new Regex(
            @"(?im)^\s*(?:capo|tuning)\b", RegexOptions.Compiled);
        private static readonly Regex ChordExtensionPattern = new Regex(
            @"^(?<root>[A-G](?:#|b)?)\((?<extension>[A-Za-z0-9#b+/\-]+)\)$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex OptionalChordCuePattern = new Regex(
            @"^\([A-G][A-Za-z0-9#b+/\-]*\)$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex RepeatPattern = new Regex(
            @"^X(?<count>\d+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex RepeatChorusPattern = new Regex(
            @"^Play\s+chorus\s+twice\s*,?\s*then\s*:?$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex InlineChordPattern = new Regex(
            @"\[(?<chord>[^\[\]\s]+)\]|<(?<chord>[A-G](?:#|b)?(?:m|maj|min|sus|dim|aug|add|\d|/|[A-G]|#|b)*)>", RegexOptions.Compiled);

        public static bool TryParse(string text, out BeatChart chart,
                                    out string reason)
        {
            chart = null;
            reason = String.Empty;
            if (String.IsNullOrWhiteSpace(text))
            {
                reason = "The file is empty.";
                return false;
            }

            Match meter = MeterPattern.Match(text);
            if (meter.Success &&
                meter.Groups["meter"].Value.Replace(" ", String.Empty) != "4/4")
            {
                reason = "The file states a meter other than 4/4; this guide supports four-beat bars only.";
                return false;
            }

            string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n')
                                 .Split(new char[] { '\n' });
            string title = FindTitle(lines);
            string section = String.Empty;
            int sectionStart = 0;
            List<NamedBar> numberedBars = new List<NamedBar>();
            List<NamedBar> chordBars = new List<NamedBar>();
            string numberedError = String.Empty;
            string chordError = String.Empty;
            var seenSections = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool repeatedSectionLabels = false;

            for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
            {
                string rawLine = lines[lineIndex];
                string line = rawLine.Trim();
                if (line.Length == 0)
                {
                    // A published intro often has only a chord row, then a
                    // blank line before the unlabelled first verse. Stop
                    // calling that lyric-backed verse "Intro".
                    if (section.Equals("Intro", StringComparison.OrdinalIgnoreCase) &&
                        chordBars.Count > sectionStart &&
                        NextNonblankIsChordLyricPair(lines, lineIndex + 1))
                        section = String.Empty;
                    continue;
                }

                // In the supplied PDF, this follows the printed final chorus.
                // "Twice" means that printed pass plus one more pass.
                if (RepeatChorusPattern.IsMatch(line) &&
                    section.StartsWith("Chorus", StringComparison.OrdinalIgnoreCase))
                {
                    int end = chordBars.Count;
                    if (end == sectionStart)
                        chordError = "The chorus repeat has no chord bars to repeat.";
                    for (int barIndex = sectionStart; barIndex < end; barIndex++)
                    {
                        if (chordBars.Count >= MaxBars)
                        {
                            chordError = "The file exceeds the 1,000-bar (4,000-beat) limit.";
                            break;
                        }
                        chordBars.Add(new NamedBar {
                            Section = "Chorus repeat",
                            Chord = chordBars[barIndex].Chord,
                            LyricText = chordBars[barIndex].LyricText,
                            LyricCue = chordBars[barIndex].LyricCue
                        });
                    }
                    section = "Outro";
                    sectionStart = chordBars.Count;
                    continue;
                }

                string inlineSection;
                string remaining;
                if (TryGetSection(line, out inlineSection, out remaining))
                {
                    string sectionKey = Regex.Replace(inlineSection, @"\s+", "");
                    if (!seenSections.Add(sectionKey) && remaining.Length == 0) repeatedSectionLabels = true;
                    section = inlineSection;
                    sectionStart = chordBars.Count;
                    line = remaining;
                    if (line.Length == 0)
                        continue;
                }

                Match bar = BarPattern.Match(line);
                if (bar.Success)
                {
                    Shape shape;
                    string token = bar.Groups["chord"].Value;
                    if (!TryGetShape(token, out shape))
                    {
                        numberedError = "Unrecognized chord name '" + token +
                                        "' on line " + (lineIndex + 1) + ".";
                        continue;
                    }
                    int printedNumber;
                    if (!Int32.TryParse(bar.Groups["number"].Value, out printedNumber) ||
                        printedNumber < 1)
                    {
                        numberedError = "Invalid bar number on line " +
                                        (lineIndex + 1) + ".";
                        continue;
                    }
                    if (numberedBars.Count >= MaxBars)
                    {
                        numberedError = "The file exceeds the 1,000-bar (4,000-beat) limit.";
                        continue;
                    }
                    numberedBars.Add(new NamedBar {
                        PrintedNumber = printedNumber,
                        Section = section,
                        Chord = shape
                    });
                    continue;
                }
                if (BarStartPattern.IsMatch(line))
                {
                    numberedError = "Could not read the chord and beat 1 in bar " +
                                    "line " + (lineIndex + 1) + ".";
                    continue;
                }

                List<string> tokens;
                List<string> inlineCues;
                if (TryGetInlineChords(line, out tokens, out inlineCues))
                {
                    AddBars(tokens, section, chordBars, lineIndex,
                            inlineCues, ref chordError, lines);
                    continue;
                }

                // Published sheets can mix plain chords and grouped pipe chords
                // on the same row, for example Em |C D| G. Retain every chord.
                string mixedRow = Regex.Replace(line, @"\s*\((?:repeat\s+\d+\s*x|strum\s+and\s+hold)\)\s*$", "", RegexOptions.IgnoreCase);
                if (mixedRow.IndexOf('|') >= 0 &&
                    TryGetChordTokens(mixedRow.Replace('|', ' '), out tokens))
                {
                    List<string> mixedLyrics = GetLyricCues(rawLine, lines, lineIndex, tokens);
                    if (section.Length > 0 || HasUsableLyricPair(lines, lineIndex, mixedLyrics, chordBars.Count > 0))
                    {
                        int repetitions = 1;
                        Match printedRepeat = Regex.Match(line, @"\(repeat\s+(\d+)\s*x\)", RegexOptions.IgnoreCase);
                        if (printedRepeat.Success && (!Int32.TryParse(printedRepeat.Groups[1].Value, out repetitions) || repetitions < 1 || repetitions > MaxBars))
                        { chordError = "The written chord repetition exceeds the reading limit."; break; }
                        for (int repeat = 0; repeat < repetitions && chordError.Length == 0; repeat++)
                            AddBars(tokens, section, chordBars, lineIndex, mixedLyrics, ref chordError, lines);
                        continue;
                    }
                }

                int repeatCount;
                if (TryGetPipeChords(line, out tokens, out repeatCount))
                {
                    for (int repetition = 0; repetition < repeatCount; repetition++)
                    {
                        AddBars(tokens, section, chordBars, lineIndex,
                                GetLyricCues(rawLine, lines, lineIndex, tokens),
                                ref chordError, lines);
                        if (chordError.Length > 0)
                            break;
                    }
                    continue;
                }

                // A parenthesized standalone chord, such as (F) above a lyric,
                // is an optional cue. It does not establish a separate bar.
                if (OptionalChordCuePattern.IsMatch(line))
                    continue;

                // Plain section progressions also use "C G Am x3" and
                // trailing instructions such as "Dm F G - hold on the G".
                // Keep the source intact; only recognize its explicit chords.
                if (section.Length > 0)
                {
                    string progression = Regex.Replace(line, @"\s+-\s+(?:hold|let ring|repeat)\b.*$", "", RegexOptions.IgnoreCase);
                    Match repeated = Regex.Match(progression, @"^(.*?)\s+[xX]\s*(\d+)\s*$");
                    if (repeated.Success && TryGetChordTokens(repeated.Groups[1].Value, out tokens))
                    {
                        int repetitions;
                        if (!Int32.TryParse(repeated.Groups[2].Value, out repetitions) || repetitions < 1 || repetitions > MaxBars)
                        { chordError = "The written chord repetition exceeds the reading limit."; break; }
                        for (int repetition = 0; repetition < repetitions && chordError.Length == 0; repetition++)
                            AddBars(tokens, section, chordBars, lineIndex, null, ref chordError, lines);
                        continue;
                    }
                    line = progression;
                }

                // Many published chord sheets have no "Verse" heading. A
                // chord-only row immediately above lyrics is still a chord
                // row. An opening single chord also belongs to the chart
                // when the next lyric-backed rows continue the same pattern;
                // a lone chord in page navigation is not enough evidence.
                if (TryGetChordTokens(line, out tokens))
                {
                    List<string> lyricCues = GetLyricCues(rawLine, lines,
                                                            lineIndex, tokens);
                    bool hasLyricPair = HasUsableLyricPair(
                        lines, lineIndex, lyricCues,
                        chordBars.Count > 0 || section.Length > 0);
                    if (section.Length > 0 ||
                        (hasLyricPair && (tokens.Count >= 2 ||
                                          chordBars.Count > 0 ||
                                          HasFollowingChordLyricEvidence(lines,
                                                                        lineIndex))))
                        AddBars(tokens, section, chordBars, lineIndex,
                                lyricCues, ref chordError, lines);
                }
            }

            List<NamedBar> selected;
            if (numberedBars.Count > 0 || numberedError.Length > 0)
            {
                if (numberedError.Length > 0)
                {
                    reason = numberedError;
                    return false;
                }
                for (int i = 0; i < numberedBars.Count; i++)
                {
                    if (numberedBars[i].PrintedNumber != i + 1)
                    {
                        reason = "Numbered bars must begin at 1 and continue in order.";
                        return false;
                    }
                }
                selected = numberedBars;
            }
            else
            {
                if (chordError.Length > 0)
                {
                    reason = chordError;
                    return false;
                }
                selected = chordBars;
            }

            // Older notation fonts expose noteheads as oe ligatures and
            // percussion heads as x/y, rather than modern music codepoints.
            bool legacyStaffGlyphs = Regex.Matches(text, @"[œŒ][œŒxyX≈∑]").Count >= 8;
            bool staffGlyphs = legacyStaffGlyphs || text.IndexOf('\uE050') >= 0 || text.IndexOf('\uE05C') >= 0 || text.IndexOf('\uE062') >= 0;
            if (staffGlyphs && selected.Count > 0)
            {
                bool hasWords = false, hasProgression = false;
                int lyricBackedBars = 0;
                int glyphCount = Regex.Matches(text, @"[œŒxyX≈∑]").Count;
                int visibleCount = text.Count(c => !Char.IsWhiteSpace(c));
                bool denseLegacyNotation = legacyStaffGlyphs && visibleCount > 0 &&
                    glyphCount * 5 >= visibleCount;
                foreach (NamedBar candidate in selected)
                {
                    string words = Regex.Replace(candidate.LyricText ?? String.Empty,
                        @"\b(?:cresc(?:endo)?|dim(?:inuendo)?|molto|poco|a|sempre|dolce|espressivo|rit(?:ardando)?|rall(?:entando)?|sostenuto|tenuto|cantabile|con|fuoco|sost|piu|meno|tempo)\b", "", RegexOptions.IgnoreCase);
                    if (legacyStaffGlyphs) words = Regex.Replace(words, @"[œŒxyX≈∑]+", "");
                    int readableWords = Regex.Matches(words, @"\b[A-Za-zÀ-ž]{3,}\b").Count;
                    if (readableWords > 0) hasWords = true;
                    if (readableWords >= 3) lyricBackedBars++;
                }
                foreach (string raw in lines)
                {
                    List<string> staffTokens;
                    if (TryGetChordTokens(raw.Trim(), out staffTokens) && staffTokens.Count >= 2)
                        hasProgression = true;
                }
                bool explicitChartHeading = lines.Any(line =>
                    ChartHeadingTitlePattern.IsMatch(line.Trim()) ||
                    Regex.IsMatch(line, @"^\s*(?:Nashville(?:\s+numbers?)?\s+chart|chord\s+chart|chords\s+and\s+lyrics)\s*:?(?:\s*$)",
                        RegexOptions.IgnoreCase));
                if ((!hasWords && !hasProgression || denseLegacyNotation && lyricBackedBars < 2) &&
                    !explicitChartHeading)
                {
                    reason = "Staff notation was found, but isolated rehearsal letters do not establish a chord chart. Use MusicXML or score recognition for the written notes.";
                    return false;
                }
            }
            if (selected.Count == 0)
            {
                reason = "No explicit chord bars found. A six-string fret tab does not specify dependable chord changes or beats.";
                return false;
            }

            List<ChordMeasure> measures = new List<ChordMeasure>();
            bool specialSetup = CapoOrTuningPattern.IsMatch(text);
            for (int i = 0; i < selected.Count; i++)
            {
                NamedBar named = selected[i];
                ChordMeasure measure = new ChordMeasure();
                measure.Section = named.Section;
                measure.ChordName = named.Chord.Name;
                measure.LyricCue = named.LyricCue;
                measure.LyricText = named.LyricText;
                measure.Frets = specialSetup
                    ? new int[] { -1, -1, -1, -1, -1, -1 }
                    : (int[])named.Chord.Frets.Clone();
                measures.Add(measure);
            }

            try
            {
                chart = BeatChart.FromMeasures(title, measures);
            }
            catch (ArgumentException exception)
            {
                reason = exception.Message;
                return false;
            }
            chart.SourceText = text;
            chart.ChordLyricCueVersion = 1;
            if (selected.Any(bar => NashvilleNumbers.IsNumberChordSymbol(bar.Chord.Name)))
                chart.ImportNotice = "Printed Nashville number chords are kept as written. The chord chart supplies no verified played pitches, fingering, or exact beat timing.";
            if (repeatedSectionLabels)
                chart.ImportNotice = "Section labels repeat in this chart. Section-return instructions are not unfolded. This reading contains the explicit chord progressions and written numeric repeats, not a verified full-song sequence.";
            if (chart.Title.IndexOf("inferred", StringComparison.OrdinalIgnoreCase) < 0)
                chart.Title += " (inferred 4/4 practice guide)";
            if (chart.Beats.Count > 0)
            {
                string notice = "Inferred practice timing: one chord per four-beat bar. " +
                    (specialSetup ? "The source mentions capo or tuning, so no fret fingering was inferred. " : String.Empty);
                // Put the chord first in the list item so it is immediately
                // visible on a short Braille display. The timing explanation
                // remains in the full description and document title.
                chart.Beats[0].Detail += " " + notice.Trim();
            }
            reason = "Loaded " + selected.Count +
                     " chord positions. The file does not specify exact beats; " +
                     "four-beat practice counts are inferred.";
            return true;
        }

        // Older saved chord guides retain their original source and serialized
        // cues. Refresh cue metadata in memory only when the complete chord
        // sequence still matches; never replace notes, timing or user state.
        public static bool RefreshLyricCues(BeatChart chart)
        {
            if (chart == null || !chart.TimingIsInferred ||
                chart.ChordLyricCueVersion >= 1 || String.IsNullOrWhiteSpace(chart.SourceText))
                return false;
            BeatChart parsed;
            string reason;
            if (!TryParse(chart.SourceText, out parsed, out reason) ||
                parsed.Beats.Count != chart.Beats.Count)
                return false;
            for (int i = 0; i < chart.Beats.Count; i++)
                if (chart.Beats[i].Bar != parsed.Beats[i].Bar ||
                    chart.Beats[i].Beat != parsed.Beats[i].Beat ||
                    !String.Equals(chart.Beats[i].ChordName, parsed.Beats[i].ChordName,
                                   StringComparison.Ordinal) ||
                    !String.Equals((chart.Beats[i].LyricText ?? String.Empty).Replace("\r\n", "\n"),
                                   (parsed.Beats[i].LyricText ?? String.Empty).Replace("\r\n", "\n"),
                                   StringComparison.Ordinal))
                    return false;
            for (int i = 0; i < chart.Beats.Count; i++)
                chart.Beats[i].LyricCue = parsed.Beats[i].LyricCue;
            chart.ChordLyricCueVersion = 1;
            return true;
        }

        private static bool TryGetShape(string printedName, out Shape shape)
        {
            shape = null;
            if (!IsLikelyChordName(printedName))
                return false;
            if (!Shapes.TryGetValue(printedName, out shape))
                shape = new Shape(printedName,
                                  new int[] { -1, -1, -1, -1, -1, -1 });
            return true;
        }

        // A chord may be named in a sheet even when this small fingering
        // dictionary does not contain it. Keep that printed chord and leave
        // fingering unknown. Reject ordinary bracketed words and prose.
        private static bool IsLikelyChordName(string name)
        {
            if (NashvilleNumbers.IsNumberChordSymbol(name)) return true;
            if (String.IsNullOrEmpty(name) || !ChordTokenPattern.IsMatch(name))
                return false;
            int suffixStart = 1;
            if (name.Length > 1 && (name[1] == '#' || name[1] == 'b'))
                suffixStart = 2;
            if (suffixStart == name.Length)
                return true;
            string suffix = name.Substring(suffixStart);
            int slash = suffix.LastIndexOf('/');
            if (slash >= 0)
            {
                if (!Regex.IsMatch(suffix.Substring(slash + 1),
                                   @"^[A-G](?:#|b)?$", RegexOptions.IgnoreCase))
                    return false;
                suffix = suffix.Substring(0, slash);
                if (suffix.Length == 0) return true;
            }
            if (Regex.IsMatch(suffix,
                @"^[0-9#b+\-]+(?:(?:sus|add|maj|min|dim|aug)[0-9#b+\-]*)?$",
                RegexOptions.IgnoreCase))
                return true;
            return Regex.IsMatch(suffix,
                @"^(?:maj|min|dim|aug|sus|add|m|M)[0-9#b+\-]*$",
                RegexOptions.IgnoreCase);
        }

        private static bool TryGetInlineChords(string line,
                                                out List<string> chords,
                                                out List<string> lyricCues)
        {
            chords = null;
            lyricCues = null;
            MatchCollection markers = InlineChordPattern.Matches(line);
            if (markers.Count == 0)
                return false;

            // A bracketed chord within actual lyrics is meaningful. A line
            // of bracketed labels or navigation notes is not enough.
            string plain = InlineChordPattern.Replace(line, String.Empty);
            int wordCount = Regex.Matches(plain, @"\b\p{L}+\b").Count;
            bool explicitProgression = markers.Count >= 2 &&
                System.Linq.Enumerable.All(markers.Cast<Match>(), m => IsLikelyChordName(NormalizeChordToken(m.Groups["chord"].Value)));
            bool rhythmOnly = plain.Trim().Length > 0 && Regex.IsMatch(plain, @"^[\s/|]+$");
            if (wordCount < 3 && !(explicitProgression && wordCount > 0) && !rhythmOnly)
                return false;

            List<string> found = new List<string>();
            List<int> positions = new List<int>();
            int removedMarkerLength = 0;
            for (int i = 0; i < markers.Count; i++)
            {
                string chord = NormalizeChordToken(markers[i].Groups["chord"].Value);
                int plainPosition = markers[i].Index - removedMarkerLength;
                removedMarkerLength += markers[i].Length;
                if (!IsLikelyChordName(chord))
                    continue;
                found.Add(chord);
                positions.Add(plainPosition);
            }
            if (found.Count == 0)
                return false;
            // PDF repair can place a chord marker inside a lyric word to
            // reflect its printed column. Read that word as a whole cue.
            MatchCollection words = Regex.Matches(plain, @"\S+");
            List<int> starts = new List<int>();
            foreach (int position in positions)
            {
                int word = 0;
                while (word < words.Count && words[word].Index + words[word].Length <= position)
                    word++;
                starts.Add(word);
            }
            List<string> cues = new List<string>();
            for (int i = 0; i < starts.Count; i++)
            {
                int end = i + 1 < starts.Count ? starts[i + 1] : words.Count;
                var cueWords = new List<string>();
                for (int word = starts[i]; word < end; word++)
                    cueWords.Add(words[word].Value);
                cues.Add(CompleteLyricSegment(String.Join(" ", cueWords.ToArray())));
            }
            chords = found;
            lyricCues = cues;
            return true;
        }

        private static string CompleteLyricSegment(string source)
        {
            return Regex.Replace(source, @"\s+", " ").Trim();
        }

        private static void AddBars(List<string> tokens, string section,
                                    List<NamedBar> destination, int lineIndex,
                                    List<string> lyricCues,
                                    ref string error, string[] sourceLines)
        {
            for (int i = 0; i < tokens.Count; i++)
            {
                if (destination.Count >= MaxBars)
                {
                    error = "The file exceeds the 1,000-bar (4,000-beat) limit.";
                    return;
                }
                Shape shape;
                if (!TryGetShape(tokens[i], out shape))
                {
                    error = "Unrecognized chord name '" + tokens[i] +
                            "' on line " + (lineIndex + 1) + ".";
                    return;
                }
                destination.Add(new NamedBar {
                    Section = section,
                    LyricText = CompleteLyricsForRow(sourceLines,lineIndex),
                    Chord = shape,
                    LyricCue = lyricCues != null && i < lyricCues.Count
                        ? lyricCues[i] : String.Empty
                });
            }
        }

        // Chord-over-lyric sheets put chord names on one line and lyrics on
        // the next. Take only words printed under the chord's column. Missing
        // or ambiguous layout yields no cue; this does not infer a beat.
        private static int NextLyricLine(string[] lines,int row) {
            int i=row+1;while(i<lines.Length && i<=row+4 && String.IsNullOrWhiteSpace(lines[i]))i++;return i;
        }
        private static string CompleteLyricsForRow(string[] lines,int row) {
            var full=new List<string>();string raw=lines[row];List<string> tokens,cues;
            if(TryGetInlineChords(raw.Trim(),out tokens,out cues))full.Add(InlineChordPattern.Replace(raw,"").Trim());
            int first=NextLyricLine(lines,row);
            for(int i=first;i<lines.Length;i++){
                string line=lines[i].Trim(),section,remaining;List<string> chords;
                if(line.Length==0)continue;
                if(TryGetSection(line,out section,out remaining)||TryGetChordTokens(line,out chords)||line.IndexOf('|')>=0||InlineChordPattern.IsMatch(line)||OptionalChordCuePattern.IsMatch(line))break;
                if(Regex.IsMatch(line,@"^(?:Walkdown|Picking|Bridge suggestion)\b",RegexOptions.IgnoreCase))break;
                if(Regex.IsMatch(line,@"^(?:Key|Capo|Tuning|Difficulty|Written by|Buy|Image|Chords|Tabs|Source|Material|Title|Select language|Related|Comments|Transpose|Strumming)\b|Chords Info$|https?://|ABCDEFGHIJKLMNOPQRSTUVWXYZ",RegexOptions.IgnoreCase))break;
                if(Regex.Matches(line,@"\p{L}+").Count<2)break;
                full.Add(line);
            }
            return String.Join("\r\n",full.ToArray());
        }
        private static List<string> GetLyricCues(string chordLine,
                                                  string[] lines,
                                                  int lineIndex,
                                                  List<string> chords)
        {
            if (lineIndex + 1 >= lines.Length)
                return null;
            int lyricIndex=NextLyricLine(lines,lineIndex);
            if(lyricIndex>=lines.Length)return null;
            string lyricLine = lines[lyricIndex].TrimEnd();
            if (lyricLine.Trim().Length == 0 ||
                lyricLine.IndexOf('|') >= 0 ||
                lyricLine.TrimStart().StartsWith("[", StringComparison.Ordinal))
                return null;

            string section, remainder;
            List<string> possibleChords;
            if (TryGetSection(lyricLine.Trim(), out section, out remainder) ||
                TryGetChordTokens(lyricLine.Trim(), out possibleChords) ||
                BarStartPattern.IsMatch(lyricLine))
                return null;

            MatchCollection rawTokens = Regex.Matches(ChordRowWithoutAnnotations(chordLine), @"[^\s|]+");
            List<int> columns = new List<int>();
            for (int i = 0; i < rawTokens.Count; i++)
            {
                string token = NormalizeChordToken(rawTokens[i].Value);
                if (IsLikelyChordName(token))
                    columns.Add(rawTokens[i].Index);
            }
            if (columns.Count != chords.Count)
                return null;

            MatchCollection lyricWords = Regex.Matches(lyricLine, @"\S+");
            // A chord over the latter half of a word still belongs to that
            // word. Words entirely before the first chord remain only in
            // the complete lyric line, not in that chord's position cue.
            List<int> starts = new List<int>();
            foreach (int column in columns)
            {
                int wordIndex = 0;
                while (wordIndex < lyricWords.Count &&
                       lyricWords[wordIndex].Index + lyricWords[wordIndex].Length <= column)
                    wordIndex++;
                starts.Add(wordIndex);
            }
            List<string> cues = new List<string>();
            for (int chordIndex = 0; chordIndex < starts.Count; chordIndex++)
            {
                int end = chordIndex + 1 < starts.Count
                    ? starts[chordIndex + 1] : lyricWords.Count;
                List<string> words = new List<string>();
                for (int wordIndex = starts[chordIndex]; wordIndex < end; wordIndex++)
                    words.Add(lyricWords[wordIndex].Value);
                cues.Add(String.Join(" ", words.ToArray()));
            }
            return cues;
        }

        private static bool HasUsableLyricPair(string[] lines, int lineIndex,
                                               List<string> cues,
                                               bool establishedChart = false)
        {
            if (cues == null || lineIndex + 1 >= lines.Length)
                return false;
            int lyricIndex=NextLyricLine(lines,lineIndex);if(lyricIndex>=lines.Length)return false;
            string next = lines[lyricIndex].Trim();
            if (next.Length < 12 || next.IndexOf('=') >= 0 ||
                next.StartsWith("Capo", StringComparison.OrdinalIgnoreCase) ||
                next.StartsWith("Tuning", StringComparison.OrdinalIgnoreCase))
                return false;
            // Underscores used to extend sung syllables are word characters
            // to regex boundaries, so count letter runs directly.
            int wordCount = Regex.Matches(next, @"\p{L}+").Count;
            // Some published lyric sheets stretch a two-word phrase with
            // underscores to show where each printed chord belongs. Those
            // are still useful cues; a two-word site label without that
            // notation remains too weak to establish a lyric pair.
            if (wordCount < (establishedChart ? 3 : 4) &&
                !(wordCount >= 2 && Regex.IsMatch(next, @"_{3,}")))
                return false;
            for (int i = 0; i < cues.Count; i++)
                if (!String.IsNullOrWhiteSpace(cues[i]))
                    return true;
            // A single printed chord can sit far to the right of a short
            // lyric line. Once a chart run is established, keep that chord
            // even when the columns cannot support a dependable lyric cue.
            return establishedChart && cues.Count == 1 && wordCount >= 3;
        }

        // A page may start with F over one lyric line, then Em over the next,
        // before its first two-chord row. A lyric can continue for one or two
        // lines before the next chord; require more chart evidence so a
        // standalone site-menu key is not mistaken for the song's opening.
        private static bool HasFollowingChordLyricEvidence(string[] lines,
                                                            int firstIndex)
        {
            int index = firstIndex + 2;
            int followingPairs = 0;
            int blankLines = 0;
            int continuationLines = 0;
            int limit = Math.Min(lines.Length, firstIndex + 13);
            while (index < limit && followingPairs < 3)
            {
                string candidate = lines[index].Trim();
                if (candidate.Length == 0)
                {
                    if (++blankLines > 1)
                        return false;
                    index++;
                    continue;
                }
                List<string> chords;
                if (!TryGetChordTokens(candidate, out chords))
                {
                    if (continuationLines >= 2 ||
                        !LooksLikeLyricContinuation(candidate))
                        return false;
                    continuationLines++;
                    index++;
                    continue;
                }
                List<string> cues = GetLyricCues(lines[index], lines,
                                                 index, chords);
                if (!HasUsableLyricPair(lines, index, cues, true))
                    return false;
                if (chords.Count >= 2)
                    return true;
                followingPairs++;
                if (followingPairs >= 2)
                    return true;
                index += 2;
                continuationLines = 0;
                blankLines = 0;
            }
            return false;
        }

        private static bool LooksLikeLyricContinuation(string line)
        {
            if (line.Length > 160 || line.IndexOf('=') >= 0 ||
                line.StartsWith("[", StringComparison.Ordinal) ||
                Regex.IsMatch(line,
                    @"^(?:Key|Capo|Tuning|Difficulty|Written by|Buy a|Get Your|Image|Chords|Tabs)\b",
                    RegexOptions.IgnoreCase))
                return false;
            string section, remaining;
            if (TryGetSection(line, out section, out remaining))
                return false;
            return Regex.Matches(line, @"\p{L}+").Count >= 3;
        }

        private static bool NextNonblankIsChordLyricPair(string[] lines,
                                                         int startIndex)
        {
            for (int index = startIndex; index < lines.Length; index++)
            {
                string line = lines[index].Trim();
                if (line.Length == 0) continue;
                List<string> chords;
                if (!TryGetChordTokens(line, out chords)) return false;
                List<string> cues = GetLyricCues(lines[index], lines, index,
                                                 chords);
                return HasUsableLyricPair(lines, index, cues);
            }
            return false;
        }

        private static bool TryGetPipeChords(string line, out List<string> tokens,
                                             out int repeatCount)
        {
            tokens = null;
            repeatCount = 1;
            if (!line.StartsWith("|", StringComparison.Ordinal) ||
                line.IndexOf('|', 1) < 0)
                return false;

            string[] parts = line.Split(new char[] { '|' });
            List<string> found = new List<string>();
            for (int i = 1; i < parts.Length; i++)
            {
                string token = parts[i].Trim();
                if (token.Length == 0)
                    continue;
                Match repetition = RepeatPattern.Match(token);
                if (repetition.Success && i == parts.Length - 1 && found.Count > 0)
                {
                    if (!Int32.TryParse(repetition.Groups["count"].Value,
                                        out repeatCount) || repeatCount < 1 ||
                        repeatCount > MaxBars)
                        repeatCount = MaxBars + 1;
                    continue;
                }
                // The first segment distinguishes a chord chart from an
                // unlabeled fret staff such as |---0---|. Once that is clear,
                // retain later tokens so an unsupported chord is reported.
                if (found.Count == 0 && !IsLikelyChordName(token))
                    return false;
                found.Add(token);
            }
            if (found.Count == 0)
                return false;
            tokens = found;
            return true;
        }

        private static string ChordRowWithoutAnnotations(string line)
        {
            return Regex.Replace(line,@"(?<=[A-Za-z0-9#])\s*\((?:1|mute|hold)\)",m=>new string(' ',m.Length),RegexOptions.IgnoreCase);
        }
        internal static bool TryGetChordTokens(string line, out List<string> tokens)
        {
            tokens = null;
            if (line.IndexOf('|') >= 0 || line.IndexOf(':') >= 0 ||
                line.IndexOf('.') >= 0)
                return false;
            line=ChordRowWithoutAnnotations(line);
            string[] parts = line.Split(new char[] { ' ', '\t', ',' },
                                        StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return false;
            List<string> found = new List<string>();
            for (int i = 0; i < parts.Length; i++)
            {
                string chord = NormalizeChordToken(parts[i]);
                if (!IsLikelyChordName(chord))
                    return false;
                found.Add(chord);
            }
            tokens = found;
            return true;
        }

        private static string NormalizeChordToken(string token)
        {
            Match extension = ChordExtensionPattern.Match(token);
            if (extension.Success)
                return extension.Groups["root"].Value +
                       extension.Groups["extension"].Value;
            return token;
        }

        private static bool TryGetSection(string line, out string section,
                                          out string remaining)
        {
            section = String.Empty;
            remaining = line;
            string candidate = line;
            if (candidate.StartsWith("[", StringComparison.Ordinal))
            {
                int closing = candidate.IndexOf(']');
                if (closing > 0)
                {
                    string heading = candidate.Substring(1, closing - 1).Trim();
                    if (SectionPattern.IsMatch(heading))
                    {
                        section = heading;
                        remaining = candidate.Substring(closing + 1).Trim();
                        return true;
                    }
                }
            }

            int colon = candidate.IndexOf(':');
            if (colon >= 0)
            {
                string heading = candidate.Substring(0, colon).Trim();
                string plainHeading = heading;
                int noteStart = heading.IndexOf('(');
                // Published tabs often label an intro by its instrument,
                // for example "Intro (w/harmonica):". The note is a heading
                // annotation, not a lyric or a new chord.
                if (noteStart > 0 && heading.EndsWith(")", StringComparison.Ordinal) &&
                    heading.Length - noteStart <= 42)
                    plainHeading = heading.Substring(0, noteStart).TrimEnd();
                if (SectionPattern.IsMatch(plainHeading))
                {
                    section = plainHeading;
                    remaining = candidate.Substring(colon + 1).Trim();
                    return true;
                }
            }
            candidate = candidate.TrimEnd(':').Trim();
            if (SectionPattern.IsMatch(candidate))
            {
                section = candidate;
                remaining = String.Empty;
                return true;
            }
            return false;
        }

        private static string FindTitle(string[] lines)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.StartsWith("Title:", StringComparison.OrdinalIgnoreCase) &&
                    line.Substring(6).Trim().Length > 0)
                    return line.Substring(6).Trim();
            }
            // A page-wide browser copy can begin with navigation before the
            // visible song heading. Prefer an explicit heading over "Tabs"
            // or the first lyric line.
            for (int i = 0; i < Math.Min(lines.Length, 40); i++)
            {
                string line = lines[i].Trim();
                Match webTitle = WebpageTitlePattern.Match(line);
                if (webTitle.Success && line.Length <= 120)
                    return webTitle.Groups["title"].Value.Trim();
            }
            // Some rendered pages join a course link and a Markdown chart
            // heading onto one line. Read only the heading after the final #.
            for (int i = 0; i < Math.Min(lines.Length, 120); i++)
            {
                string line = lines[i].Trim();
                MatchCollection markdown = Regex.Matches(line, @"(?:^|\s)#{1,6}\s+");
                if (markdown.Count > 0)
                {
                    Match marker = markdown[markdown.Count - 1];
                    line = line.Substring(marker.Index + marker.Length).Trim();
                }
                else if (line.IndexOf("Chord Chart",
                                      StringComparison.OrdinalIgnoreCase) < 0 &&
                         line.IndexOf("Chords & Guitar Lesson",
                                      StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                Match heading = ChartHeadingTitlePattern.Match(line);
                if (heading.Success)
                    return heading.Groups["title"].Value.Trim();
            }
            bool scoreStarted = false;
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.StartsWith("#", StringComparison.Ordinal))
                    line = line.TrimStart('#').Trim();
                string section, remaining;
                List<string> chordTokens;
                if (TryGetSection(line, out section, out remaining))
                {
                    scoreStarted = true;
                    continue;
                }
                if (line.Length == 0 || line.IndexOf('|') >= 0 ||
                    line.StartsWith("Bar ", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("Bars ", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("Chords:", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("Original ", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("This is ", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("Each fret ", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("Use the ", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("x means ", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("Frets are ", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (TryGetChordTokens(line, out chordTokens) &&
                    AllChordNamesValid(chordTokens))
                {
                    scoreStarted = true;
                    continue;
                }
                if (scoreStarted)
                    return "Loaded chord chart";
                if (line.Length <= 120 &&
                    !line.EndsWith(".", StringComparison.Ordinal) &&
                    !line.StartsWith("Buy a Guitar Course",
                                     StringComparison.OrdinalIgnoreCase))
                    return line;
            }
            return "Loaded chord chart";
        }

        private static bool AllChordNamesValid(List<string> chordTokens)
        {
            for (int i = 0; i < chordTokens.Count; i++)
                if (!IsLikelyChordName(chordTokens[i]))
                    return false;
            return true;
        }

        private static Dictionary<string, Shape> MakeShapes()
        {
            Dictionary<string, Shape> result =
                new Dictionary<string, Shape>(StringComparer.OrdinalIgnoreCase);
            Add(result, "F", 1, 1, 2, 3, 3, 1);
            Add(result, "G", 3, 0, 0, 0, 2, 3);
            Add(result, "Am", 0, 1, 2, 2, 0, -1);
            Add(result, "C", 0, 1, 0, 2, 3, -1);
            Add(result, "D", 2, 3, 2, 0, -1, -1);
            Add(result, "Em", 0, 0, 0, 2, 2, 0);
            Add(result, "E", 0, 0, 1, 2, 2, 0);
            Add(result, "A", 0, 2, 2, 2, 0, -1);
            Add(result, "Dm", 1, 3, 2, 0, -1, -1);
            Add(result, "G7", 1, 0, 0, 0, 2, 3);
            Add(result, "Fmaj7", 0, 1, 2, 3, -1, -1);
            Add(result, "Fmaj9", 8, 8, 9, 7, 8, -1);
            Add(result, "Cmaj7", 0, 0, 0, 2, 3, -1);
            Add(result, "Bm", 2, 3, 4, 4, 2, -1);
            Add(result, "B", 2, 4, 4, 4, 2, -1);
            Add(result, "F#m", 2, 2, 2, 4, 4, 2);
            Add(result, "C7", 0, 1, 3, 2, 3, -1);
            Add(result, "D7", 2, 1, 2, 0, -1, -1);
            Add(result, "A7", 0, 2, 0, 2, 0, -1);
            Add(result, "E7", 0, 0, 1, 0, 2, 0);
            Add(result, "B7", 2, 0, 2, 1, 2, -1);
            Add(result, "Bb", 1, 3, 3, 3, 1, -1);
            Add(result, "Eb", 3, 4, 3, 5, 6, -1);
            Add(result, "Gm", 3, 3, 3, 5, 5, 3);
            Add(result, "Cm", 3, 4, 5, 5, 3, -1);
            Add(result, "F7", 1, 1, 2, 1, 3, 1);
            Add(result, "G/B", 3, 0, 0, 0, 2, -1);
            Add(result, "D/F#", 2, 3, 2, 0, -1, 2);
            Add(result, "Dsus4", 3, 3, 2, 0, -1, -1);
            Add(result, "Asus4", 0, 3, 2, 2, 0, -1);
            Add(result, "Cadd9", 3, 3, 0, 2, 3, -1);
            Add(result, "Em7", 3, 3, 0, 0, 2, 0);
            Add(result, "Am7", 0, 1, 0, 2, 0, -1);
            return result;
        }

        private static void Add(Dictionary<string, Shape> destination,
                                string name, params int[] frets)
        {
            destination.Add(name, new Shape(name, frets));
        }
    }
}

