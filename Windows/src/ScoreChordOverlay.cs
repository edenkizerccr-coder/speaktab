using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // An optional, non-destructive match between a user's separate chord
    // chart and played notes in a timed six-string score. No copied lyric or
    // tab text is retained. A match is a suggestion, never a printed symbol.
    public sealed class ScoreChordOverlayAnchor
    {
        public int ScoreStepIndex { get; internal set; }
        public int Bar { get; internal set; }
        public int Beat { get; internal set; }
        public double PlaybackQuarter { get; internal set; }
        public string ChordName { get; internal set; }
        public string Reading { get; internal set; }
    }

    public sealed class ScoreChordOverlay
    {
        private const int MaxChartChars = 250000;
        private const int MaxChartChords = 3000;
        private const int MaxScoreAnchors = 5000;
        private const int MaxSearchAhead = 8;
        private const int MaxBarGap = 8;
        private static readonly Regex ExplicitTitle = new Regex(
            @"^\s*(?:Title|Song)\s*:\s*(?<value>[^\r\n]{2,100})\s*$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex ExplicitArtist = new Regex(
            @"^\s*(?:Artist|Band|Performer)\s*:\s*(?<value>[^\r\n]{2,100})\s*$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex SectionPrefix = new Regex(
            @"^\s*(?:\[\s*(?:Intro|Verse|Pre[ -]?Chorus|Chorus|Bridge|Outro|Interlude|Instrumental|Solo)[^\]]{0,25}\]\s*|(?:Intro|Verse|Pre[ -]?Chorus|Chorus|Bridge|Outro|Interlude|Instrumental|Solo)(?:\s+\d+)?\s*[:\-]\s*)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex BracketChord = new Regex(
            @"\[(?<name>[A-G](?:#|b)?(?:maj7|m7|sus2|sus4|add9|dim|aug|m|7|9|6)?(?:/[A-G](?:#|b)?)?)\]",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex ChordToken = new Regex(
            @"^[A-G](?:#|b)?(?:maj7|m7|sus2|sus4|add9|dim|aug|m|7|9|6)?(?:/[A-G](?:#|b)?)?$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex RepeatToken = new Regex(
            @"^(?:\(?\d+\s*x\)?|\(?x\s*\d+\)?)$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private sealed class ScoreCandidate
        {
            public int StepIndex;
            public string Chord;
        }

        private sealed class ChartInput
        {
            public string Title = String.Empty;
            public string Artist = String.Empty;
            public readonly List<string> Chords = new List<string>();
        }

        private readonly Dictionary<int, ScoreChordOverlayAnchor> anchorsByStep =
            new Dictionary<int, ScoreChordOverlayAnchor>();
        private readonly List<ScoreChordOverlayAnchor> anchors =
            new List<ScoreChordOverlayAnchor>();

        public string ScoreTitle { get; private set; }
        public string ScoreArtist { get; private set; }
        public string ChartTitle { get; private set; }
        public string ChartArtist { get; private set; }
        public string Summary { get; private set; }
        public IList<ScoreChordOverlayAnchor> Anchors { get { return anchors.AsReadOnly(); } }

        private ScoreChordOverlay() { }

        public bool TryGetAnchor(int scoreStepIndex, out ScoreChordOverlayAnchor anchor)
        {
            return anchorsByStep.TryGetValue(scoreStepIndex, out anchor);
        }

        public void ApplyTo(BeatChart score)
        {
            if (score == null || score.Beats == null) return;
            foreach (ScoreChordOverlayAnchor anchor in anchors)
            {
                if (anchor.ScoreStepIndex < 0 || anchor.ScoreStepIndex >= score.Beats.Count)
                    continue;
                BeatStep step = score.Beats[anchor.ScoreStepIndex];
                if (step.SpokenText.StartsWith("Matching copied chord chart agrees.",
                                               StringComparison.Ordinal)) continue;
                step.SpokenText = "Matching copied chord chart agrees. " + step.SpokenText;
                step.Detail = "Matching copied chord chart agrees. " + step.Detail;
            }
            if (score.ImportNotice.IndexOf("companion chord chart", StringComparison.OrdinalIgnoreCase) < 0 &&
                score.ImportNotice.IndexOf("matched copied chord chart", StringComparison.OrdinalIgnoreCase) < 0)
                score.ImportNotice = (score.ImportNotice + " Matched copied chord chart: " +
                    Summary).Trim();
        }

        // Save only the confirmed anchors. Never store copied lyrics or tab.
        public void SaveForScore(string scorePath, BeatChart score, string directory)
        {
            string path = StoragePath(scorePath, score, directory);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var lines = new List<string>();
            lines.Add("AGTR-CHORD-OVERLAY-1");
            lines.Add(HashFile(scorePath));
            lines.Add(score.SelectedPartName);
            lines.Add(ScoreTitle ?? String.Empty);
            lines.Add(ScoreArtist ?? String.Empty);
            lines.Add(ChartTitle ?? String.Empty);
            lines.Add(ChartArtist ?? String.Empty);
            foreach (ScoreChordOverlayAnchor anchor in anchors)
                lines.Add(anchor.ScoreStepIndex.ToString(CultureInfo.InvariantCulture) + "\t" + anchor.ChordName);
            File.WriteAllLines(path, lines.ToArray(), new UTF8Encoding(false));
        }

        public static bool TryLoadForScore(string scorePath, BeatChart score,
                                           string directory, out ScoreChordOverlay overlay)
        {
            overlay = null;
            string path = StoragePath(scorePath, score, directory);
            if (!File.Exists(path) || new FileInfo(path).Length > 300000) return false;
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length < 10 || lines.Length > MaxScoreAnchors + 7 ||
                lines[0] != "AGTR-CHORD-OVERLAY-1" ||
                !String.Equals(lines[1], HashFile(scorePath), StringComparison.OrdinalIgnoreCase) ||
                !String.Equals(lines[2], score.SelectedPartName, StringComparison.Ordinal) ||
                !SameIdentity(lines[3], score.Title) ||
                !SameIdentity(lines[4], ReadArtist(score.SourceText))) return false;
            var result = new ScoreChordOverlay();
            result.ScoreTitle = lines[3];
            result.ScoreArtist = lines[4];
            result.ChartTitle = lines[5];
            result.ChartArtist = lines[6];
            int previousIndex = -1;
            for (int i = 7; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('\t');
                int index;
                if (parts.Length != 2 || !Int32.TryParse(parts[0], NumberStyles.None,
                    CultureInfo.InvariantCulture, out index) || index <= previousIndex ||
                    index < 0 || index >= score.Beats.Count) return false;
                BeatStep step = score.Beats[index];
                var pitches = new List<int>();
                foreach (PlaybackNote note in step.PlaybackNotes) pitches.Add(note.Midi);
                if (!String.Equals(MusicReadingHelp.InferUniqueScoreChord(pitches),
                                   parts[1], StringComparison.OrdinalIgnoreCase)) return false;
                var anchor = new ScoreChordOverlayAnchor {
                    ScoreStepIndex = index, Bar = step.Bar, Beat = step.Beat,
                    PlaybackQuarter = step.PlaybackQuarter, ChordName = parts[1],
                    Reading = "Possible change to " + parts[1] +
                        " here. A saved copied chord match agreed with these notes."
                };
                result.anchors.Add(anchor);
                result.anchorsByStep.Add(index, anchor);
                previousIndex = index;
            }
            if (result.anchors.Count < 3) return false;
            result.Summary = "Restored " + result.anchors.Count +
                " note-confirmed changes from the saved copied chord match. " +
                "The original score has no printed chords; unmatched beats remain as written notes.";
            overlay = result;
            return true;
        }

        private static string StoragePath(string scorePath, BeatChart score, string directory)
        {
            if (String.IsNullOrWhiteSpace(directory))
                directory = Path.Combine(Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                    "AccessibleGuitarTabReader", "ChordOverlays");
            byte[] partBytes = Encoding.UTF8.GetBytes(score.SelectedPartName ?? String.Empty);
            string partHash = HashBytes(partBytes).Substring(0, 12);
            return Path.Combine(directory, HashFile(scorePath) + "-" + partHash + ".txt");
        }

        private static string HashFile(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (Stream input = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(input)).Replace("-", String.Empty);
        }

        private static string HashBytes(byte[] bytes)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", String.Empty);
        }

        public static bool TryCreate(BeatChart score, string plainChordChart,
                                     out ScoreChordOverlay overlay, out string reason)
        {
            overlay = null;
            reason = String.Empty;
            if (score == null || score.Beats == null || score.Beats.Count == 0 ||
                score.OpenMidiNotes == null || score.OpenMidiNotes.Length != 6 ||
                score.TimingIsInferred || String.IsNullOrWhiteSpace(score.SelectedPartName))
            {
                reason = "Open a timed six-string Guitar Pro score before matching copied chords.";
                return false;
            }
            foreach (BeatStep beat in score.Beats)
                if (!String.IsNullOrWhiteSpace(beat.ChordName))
                {
                    reason = "This score already contains printed chord names. No copied chord match was added.";
                    return false;
                }
            if (String.IsNullOrWhiteSpace(plainChordChart) ||
                plainChordChart.Length > MaxChartChars)
            {
                reason = "Paste a readable chord chart of at most 250,000 characters.";
                return false;
            }

            ChartInput input;
            if (!TryReadChart(plainChordChart, out input, out reason)) return false;
            string scoreArtist = ReadArtist(score.SourceText);
            if (input.Title.Length > 0 &&
                !SameIdentity(input.Title, score.Title))
            {
                reason = "The pasted chart title does not match the open score title.";
                return false;
            }
            if (input.Artist.Length > 0 && scoreArtist.Length > 0 &&
                !SameIdentity(input.Artist, scoreArtist))
            {
                reason = "The pasted chart artist does not match the open score artist.";
                return false;
            }

            List<ScoreCandidate> candidates = ReadScoreAnchors(score);
            if (candidates.Count < 3)
            {
                reason = "The selected score part has fewer than three complete note-based chord anchors. No copied chord match was added.";
                return false;
            }

            // Lock only to the opening of both documents. This intentionally
            // rejects a different arrangement that happens to share three
            // chords somewhere later in the song.
            List<ScoreCandidate> matches = new List<ScoreCandidate>();
            int scoreCursor = 0;
            int lastBar = 0;
            int required = input.Title.Length == 0 && input.Artist.Length == 0 ? 4 : 3;
            for (int chartIndex = 0; chartIndex < input.Chords.Count; chartIndex++)
            {
                int found = FindNext(candidates, scoreCursor, input.Chords[chartIndex],
                                     matches.Count == 0 ? 3 : MaxSearchAhead,
                                     lastBar == 0 ? 8 : lastBar + MaxBarGap,
                                     score);
                if (found < 0)
                {
                    // A missing opening chord invalidates identification;
                    // later missing chords end coverage rather than inviting
                    // a speculative jump across sections.
                    if (matches.Count < required)
                    {
                        reason = "The chart's opening chords do not match at least " +
                            required + " note-confirmed score changes in order.";
                        return false;
                    }
                    break;
                }
                matches.Add(candidates[found]);
                scoreCursor = found + 1;
                lastBar = score.Beats[candidates[found].StepIndex].Bar;
            }
            if (matches.Count < required ||
                DistinctChordCount(matches) < 3)
            {
                reason = "The chart needs at least three distinct opening chords that match the score notes in order.";
                return false;
            }

            ScoreChordOverlay result = new ScoreChordOverlay();
            result.ScoreTitle = score.Title ?? String.Empty;
            result.ScoreArtist = scoreArtist;
            result.ChartTitle = input.Title;
            result.ChartArtist = input.Artist;
            foreach (ScoreCandidate match in matches)
            {
                BeatStep step = score.Beats[match.StepIndex];
                ScoreChordOverlayAnchor anchor = new ScoreChordOverlayAnchor();
                anchor.ScoreStepIndex = match.StepIndex;
                anchor.Bar = step.Bar;
                anchor.Beat = step.Beat;
                anchor.PlaybackQuarter = step.PlaybackQuarter;
                anchor.ChordName = match.Chord;
                anchor.Reading = "Possible change to " + match.Chord +
                    " here. The pasted chart agrees with the played notes; " +
                    "the score does not print a chord name.";
                result.anchors.Add(anchor);
                result.anchorsByStep.Add(anchor.ScoreStepIndex, anchor);
            }
            result.Summary = "Matched " + result.anchors.Count +
                " chord changes to played score notes through bar " + lastBar +
                ". These are suggestions from a separate chart, not printed score symbols. " +
                "Other positions remain unchanged and may have no dependable chord name.";
            overlay = result;
            reason = result.Summary;
            return true;
        }

        private static int FindNext(List<ScoreCandidate> candidates, int start,
                                    string chord, int lookahead, int maxBar,
                                    BeatChart score)
        {
            int end = Math.Min(candidates.Count, start + lookahead);
            for (int i = start; i < end; i++)
            {
                if (score.Beats[candidates[i].StepIndex].Bar > maxBar) break;
                if (String.Equals(candidates[i].Chord, chord,
                                  StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }

        private static int DistinctChordCount(List<ScoreCandidate> matches)
        {
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (ScoreCandidate match in matches) names.Add(match.Chord);
            return names.Count;
        }

        private static List<ScoreCandidate> ReadScoreAnchors(BeatChart score)
        {
            List<ScoreCandidate> result = new List<ScoreCandidate>();
            string previous = String.Empty;
            for (int i = 0; i < score.Beats.Count && result.Count < MaxScoreAnchors; i++)
            {
                BeatStep step = score.Beats[i];
                if (step.PlaybackQuarter < 0 || step.PlaybackNotes == null ||
                    step.PlaybackNotes.Count < 3) continue;
                bool hasAttack = false;
                List<int> pitches = new List<int>();
                foreach (PlaybackNote note in step.PlaybackNotes)
                {
                    if (note.Midi < 0) continue;
                    if (!note.Tie) hasAttack = true;
                    pitches.Add(note.Midi);
                }
                if (!hasAttack) continue;
                string found = MusicReadingHelp.InferUniqueScoreChord(pitches);
                if (found.Length == 0 ||
                    String.Equals(found, previous, StringComparison.OrdinalIgnoreCase))
                    continue;
                result.Add(new ScoreCandidate { StepIndex = i, Chord = found });
                previous = found;
            }
            return result;
        }

        private static bool TryReadChart(string text, out ChartInput chart,
                                         out string reason)
        {
            chart = new ChartInput();
            reason = String.Empty;
            string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                Match title = ExplicitTitle.Match(line);
                Match artist = ExplicitArtist.Match(line);
                if (title.Success && chart.Title.Length == 0)
                    chart.Title = CleanTitle(title.Groups["value"].Value);
                if (artist.Success && chart.Artist.Length == 0)
                    chart.Artist = artist.Groups["value"].Value.Trim();
                if (line.StartsWith("# ", StringComparison.Ordinal) &&
                    chart.Title.Length == 0)
                    chart.Title = CleanTitle(line.Substring(2));
                if (line.StartsWith("## ", StringComparison.Ordinal) &&
                    chart.Artist.Length == 0)
                    chart.Artist = line.Substring(3).Trim();
                if (Regex.IsMatch(line, @"^Capo\s*:\s*(?:[1-9]\d*|[1-9]\d*(?:st|nd|rd|th)\s+fret)\b",
                                  RegexOptions.IgnoreCase))
                {
                    reason = "The pasted chart uses a capo; its sounding chords may not match this score. No copied chord match was added.";
                    return false;
                }
                Match tuning = Regex.Match(line, @"^Tuning\s*:\s*(?<value>.+)$",
                                           RegexOptions.IgnoreCase);
                if (tuning.Success && !Regex.IsMatch(tuning.Groups["value"].Value.Trim(),
                    @"^(?:Standard|E\s*A\s*D\s*G\s*B\s*E)\s*$",
                    RegexOptions.IgnoreCase))
                {
                    reason = "The pasted chart names a nonstandard tuning that this overlay cannot verify.";
                    return false;
                }

                List<string> row = ReadChordRow(line);
                foreach (string name in row)
                {
                    if (chart.Chords.Count == 0 ||
                        !String.Equals(chart.Chords[chart.Chords.Count - 1], name,
                                       StringComparison.OrdinalIgnoreCase))
                        chart.Chords.Add(name);
                    if (chart.Chords.Count > MaxChartChords)
                    {
                        reason = "The pasted chart contains too many chord changes.";
                        return false;
                    }
                }
            }
            if (chart.Chords.Count < 3)
            {
                reason = "The pasted text does not contain at least three readable chord names in chord rows.";
                return false;
            }
            return true;
        }

        private static List<string> ReadChordRow(string line)
        {
            List<string> result = new List<string>();
            foreach (Match match in BracketChord.Matches(line))
                result.Add(CanonicalChord(match.Groups["name"].Value));
            if (result.Count > 0) return result;

            string body = SectionPrefix.Replace(line, String.Empty, 1).Trim();
            if (body.Length == 0 || body.IndexOf('=') >= 0 ||
                Regex.IsMatch(body, @"^(?:https?://|www\.)", RegexOptions.IgnoreCase))
                return result;
            string[] pieces = Regex.Split(body.Replace('|', ' '), @"\s+");
            foreach (string piece in pieces)
            {
                string token = piece.Trim(' ', '\t', ',', ';', ':', '(', ')', '[', ']');
                if (token.Length == 0 || RepeatToken.IsMatch(piece)) continue;
                if (!ChordToken.IsMatch(token))
                {
                    result.Clear();
                    return result;
                }
                result.Add(CanonicalChord(token));
            }
            // A bare one-letter word from page navigation is not enough.
            if (result.Count < 2 && line.IndexOf('|') < 0 &&
                !SectionPrefix.IsMatch(line)) result.Clear();
            return result;
        }

        private static string CanonicalChord(string value)
        {
            string chord = value.Replace('\u266d', 'b').Replace('\u266f', '#').Trim();
            if (chord.Length == 0) return chord;
            return Char.ToUpperInvariant(chord[0]) + chord.Substring(1);
        }

        private static string CleanTitle(string value)
        {
            return Regex.Replace(value.Trim(), @"\s+(?:Guitar\s+)?(?:Chords?|Tabs?)\s*$",
                                 String.Empty, RegexOptions.IgnoreCase).Trim();
        }

        private static string ReadArtist(string source)
        {
            Match match = Regex.Match(source ?? String.Empty,
                @"(?im)^[ \t]*Artist[ \t]*:[ \t]*(?<value>[^\r\n]+)\r?$");
            return match.Success ? match.Groups["value"].Value.Trim() : String.Empty;
        }

        private static bool SameIdentity(string first, string second)
        {
            return IdentityKey(first) == IdentityKey(second);
        }

        private static string IdentityKey(string value)
        {
            string normalized = (value ?? String.Empty).Normalize(NormalizationForm.FormD);
            StringBuilder result = new StringBuilder();
            foreach (char letter in normalized)
                if (CharUnicodeInfo.GetUnicodeCategory(letter) != UnicodeCategory.NonSpacingMark &&
                    Char.IsLetterOrDigit(letter))
                    result.Append(Char.ToLowerInvariant(letter));
            return result.ToString();
        }
    }
}
