using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // A deliberately narrow 10-hole Richter reader.  A mention of a harmonica
    // in guitar chords is never enough to manufacture a harmonica melody.
    public static class HarmonicaTabLoader
    {
        private static readonly string[] Keys = { "C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B" };
        private static readonly int[] Blow = { 60, 64, 67, 72, 76, 79, 84, 88, 91, 96 };
        private static readonly int[] Draw = { 62, 67, 71, 74, 77, 81, 83, 86, 89, 93 };
        private static readonly Regex Note = new Regex(@"^(?<breath>[+\-]?)(?<hole>10|[1-9])(?<bend>['’]{0,3}|b{0,3})$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex KeyLine = new Regex(@"^\s*Harmonica\s+key\s*:\s*(?<key>[A-G](?:#|b)?)\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex Header = new Regex(@"^\s*(?:10[- ]hole\s+diatonic\s+)?Harmonica\s+tab\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static string[] AvailableKeys { get { return (string[])Keys.Clone(); } }

        public static bool IsHarmonicaTab(string text)
        {
            if (String.IsNullOrWhiteSpace(text)) return false;
            foreach (string line in text.Replace("\r", "").Split('\n').Take(12))
                if (Header.IsMatch(line)) return true;
            return false;
        }

        // A pasted hole-number sequence can use the ordinary Read tab text
        // command. Require an explicit blow/draw sign so Nashville numbers or
        // other numeric music notes do not silently become harmonica pitches.
        public static bool LooksLikeUnlabeledHoleTab(string text)
        {
            if (String.IsNullOrWhiteSpace(text) || IsHarmonicaTab(text) || text.Length > 10000) return false;
            int holes = 0, signed = 0, other = 0;
            foreach (string line in text.Replace("\r", "").Split('\n').Take(32))
            {
                if (Regex.IsMatch(line, @"^\s*Title\s*:", RegexOptions.IgnoreCase)) continue;
                foreach (string token in Regex.Replace(line, @"\|", " | ")
                    .Split((char[])null, StringSplitOptions.RemoveEmptyEntries).SelectMany(ExpandSlashSequence))
                {
                    if (token == "|" || IsRest(token)) continue;
                    if (IsNote(token))
                    {
                        holes++;
                        if (token.StartsWith("+") || token.StartsWith("-")) signed++;
                    }
                    else other++;
                }
            }
            return holes >= 3 && signed >= 1 && holes >= other * 2;
        }

        public static bool NeedsKeyChoice(string text)
        {
            return IsHarmonicaTab(text) && !text.Replace("\r", "").Split('\n').Any(line => KeyLine.IsMatch(line));
        }

        public static string WithKey(string rawTab, string key)
        {
            var body = (rawTab ?? String.Empty).Replace("\r", "").Split('\n')
                .Where(line => !Header.IsMatch(line) && !KeyLine.IsMatch(line));
            return "Harmonica tab\r\nHarmonica key: " + key + "\r\n" + String.Join("\r\n", body).Trim();
        }

        public static bool TryParse(string text, out BeatChart chart, out string reason)
        {
            chart = null; reason = String.Empty;
            if (!IsHarmonicaTab(text)) { reason = Loc.T("This is not identified as harmonica tablature."); return false; }
            string[] lines = text.Replace("\r", "").Split('\n');
            Match[] keyMatches = lines.Select(line => KeyLine.Match(line)).Where(match => match.Success).ToArray();
            if (keyMatches.Length == 0)
            {
                reason = Loc.T("In Key printed on the harmonica, choose the letter on your 10-hole diatonic harmonica. Tab to Import and read and press Space. You can also add a line such as 'Harmonica key: C' to the source.");
                return false;
            }
            string key = NormalizeKey(keyMatches[0].Groups["key"].Value);
            if (keyMatches.Any(match => NormalizeKey(match.Groups["key"].Value) != key))
            {
                reason = Loc.T("This tab names more than one harmonica key. Keep one Harmonica key line matching the instrument you will use.");
                return false;
            }
            int semitones = Array.IndexOf(Keys, key);
            if (semitones < 0) { reason = Loc.T("Unsupported harmonica key. Choose C, C#, D, Eb, E, F, F#, G, Ab, A, Bb or B."); return false; }
            if (Regex.IsMatch(text, @"\b(?:chromatic\s+harmonica|Paddy\s+Richter|alternate\s+tuning|minor\s+tuning|tremolo\s+harmonica)\b", RegexOptions.IgnoreCase))
            {
                reason = Loc.T("This tab names a chromatic or alternate-tuned harmonica. Its hole pitches are not the standard 10-hole Richter mapping. The original text is preserved; no notes were guessed.");
                return false;
            }
            string title = lines.Select(line => Regex.Match(line, @"^\s*Title\s*:\s*(?<title>.+?)\s*$", RegexOptions.IgnoreCase))
                .Where(match => match.Success).Select(match => match.Groups["title"].Value).FirstOrDefault() ?? "Harmonica tab";
            var groups = new List<List<string>>();
            var current = new List<string>();
            bool explicitBars = false;
            int supported = 0;
            foreach (string line in lines)
            {
                if (Header.IsMatch(line) || KeyLine.IsMatch(line) || Regex.IsMatch(line, @"^\s*Title\s*:", RegexOptions.IgnoreCase)) continue;
                string[] words = Regex.Replace(line, @"\|", " | ").Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
                    .SelectMany(ExpandSlashSequence).ToArray();
                if (words.Length == 0) continue;
                int notation = words.Count(word => word == "|" || IsNote(word) || IsRest(word) || LooksLikeTabSymbol(word));
                if (notation < 2 || notation * 2 < words.Length) continue; // lyrics and prose stay in SourceText only
                foreach (string word in words)
                {
                    if (word == "|")
                    {
                        explicitBars = true;
                        if (current.Count > 0) { groups.Add(current); current = new List<string>(); }
                    }
                    else if (IsNote(word) || IsRest(word) || LooksLikeTabSymbol(word))
                    {
                        current.Add(word);
                        if (IsNote(word)) supported++;
                        if (current.Count + groups.Sum(group => group.Count) > 2000)
                        { reason = Loc.T("This harmonica tab has more than 2,000 positions. Open a shorter passage."); return false; }
                    }
                }
            }
            if (current.Count > 0) groups.Add(current);
            if (supported == 0) { reason = Loc.T("No supported blow or draw hole numbers were found. The original text remains available in the source editor."); return false; }
            if (!explicitBars)
            {
                var tokens = groups.SelectMany(group => group).ToList();
                groups.Clear();
                for (int index = 0; index < tokens.Count; index += 4)
                    groups.Add(tokens.Skip(index).Take(4).ToList());
            }

            var result = new BeatChart {
                Title = title, SelectedPartName = "Harmonica", SourceInstrumentName = "Harmonica", SourceText = text,
                TimingIsInferred = true,
                ImportNotice = "Standard 10-hole Richter harmonica in " + key + ". Each hole symbol is one inferred practice beat; the tab does not supply exact rhythm."
            };
            result.AvailablePartNames.Add("Harmonica");
            var warnings = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            double quarter = 0;
            for (int bar = 0; bar < groups.Count; bar++)
            {
                int first = result.Beats.Count;
                double start = quarter;
                for (int beat = 0; beat < groups[bar].Count; beat++)
                {
                    string symbol = groups[bar][beat];
                    string description;
                    int pitch;
                    bool rest = IsRest(symbol);
                    bool playable = TryPitch(symbol, semitones, out pitch, out description);
                    var step = new BeatStep { Bar = bar + 1, Beat = beat + 1, PlaybackQuarter = quarter,
                        Section = "Harmonica tab", SpokenText = String.Format(Loc.T("Measure {0}, beat {1}: "), bar + 1, beat + 1) + description,
                        Detail = "Original symbol: " + symbol + ". " + description + " One inferred practice beat; original timing was not supplied.",
                        WrittenSourceNotes = "Harmonica tab symbol: " + symbol + "." };
                    if (playable)
                        step.PlaybackNotes.Add(new PlaybackNote { Midi = pitch, WrittenMidi = pitch, Duration = 1,
                            MidiProgram = 22, SourceInstrumentName = "Harmonica" });
                    else if (rest) step.PlaybackRests.Add(new ScoreRest { Duration = 1 });
                    else warnings.Add(symbol);
                    result.Beats.Add(step);
                    quarter += 1;
                }
                result.PlaybackMeasures.Add(new PlaybackMeasure { FirstStep = first, AfterStep = result.Beats.Count,
                    StartQuarter = start, EndQuarter = quarter });
            }
            result.PlaybackEndQuarter = quarter;
            if (!result.Beats.Any(step => step.PlaybackNotes.Count > 0))
            {
                reason = Loc.T("No playable Richter hole pitches were found. Unsupported symbols remain in the original source; no notes were guessed.");
                return false;
            }
            if (warnings.Count > 0)
                result.ImportNotice += " Unsupported symbols have no assigned sound: " + String.Join(", ", warnings.Take(12).ToArray()) +
                    (warnings.Count > 12 ? ", and more" : String.Empty) + ". Review the unchanged source text with Ctrl+1.";
            chart = result;
            return true;
        }

        public static bool TryExtractWebTab(string html, out string tab)
        {
            tab = String.Empty;
            if (String.IsNullOrWhiteSpace(html)) return false;
            Match intro = Regex.Match(html, @"Here\s+are\s+the\s+harmonica\s+tabs\s+in\s+(?<key>[A-G](?:#|b)?)\b[^<]*", RegexOptions.IgnoreCase);
            if (!intro.Success) return false;
            string key = NormalizeKey(intro.Groups["key"].Value);
            if (Array.IndexOf(Keys, key) < 0) return false;
            string after = html.Substring(intro.Index + intro.Length);
            var rows = new List<string>();
            foreach (Match paragraph in Regex.Matches(after, @"<p\b[^>]*>(?<body>.*?)</p\s*>", RegexOptions.IgnoreCase | RegexOptions.Singleline))
            {
                string body = WebUtility.HtmlDecode(Regex.Replace(paragraph.Groups["body"].Value, "<[^>]*>", " "));
                body = Regex.Replace(body.Replace('\u00a0', ' '), @"\s+", " ").Trim();
                bool tabRow = Regex.IsMatch(paragraph.Value, @"class\s*=\s*[""'][^""']*font-tab-format", RegexOptions.IgnoreCase) &&
                    Regex.IsMatch(body, @"^(?:[+\-]?(?:10|[1-9])(?:['’b]{0,3})?\s*){4,}$", RegexOptions.IgnoreCase);
                if (tabRow) rows.Add(body);
                else if (rows.Count > 0) break; // only the first contiguous arrangement
                if (rows.Count >= 16) break;
            }
            if (rows.Count == 0) return false;
            Match named = Regex.Match(html.Substring(intro.Index), @"\bfor\s*<em\b[^>]*>(?<name>[^<]{1,120})</em>", RegexOptions.IgnoreCase);
            string title = named.Success ? WebUtility.HtmlDecode(named.Groups["name"].Value).Trim() : "Harmonica web tab";
            tab = WithKey("Title: " + title + " (first tab arrangement)\r\n" + String.Join("\r\n", rows.ToArray()), key);
            return true;
        }

        private static bool IsNote(string symbol) { return Note.IsMatch(symbol); }
        private static IEnumerable<string> ExpandSlashSequence(string word)
        {
            string[] parts = word.Split('/');
            if (parts.Length >= 2 && parts.All(IsNote) &&
                (parts.Length >= 3 || parts.Skip(1).Any(part => part.StartsWith("+") || part.StartsWith("-"))))
                return parts;
            return new[] { word };
        }
        private static bool IsRest(string symbol) { return symbol.Equals("r", StringComparison.OrdinalIgnoreCase) || symbol.Equals("rest", StringComparison.OrdinalIgnoreCase); }
        private static bool LooksLikeTabSymbol(string symbol) { return Regex.IsMatch(symbol, @"^[+\-<*()0-9'’b:/]+$", RegexOptions.IgnoreCase) && Regex.IsMatch(symbol, @"\d"); }
        private static string NormalizeKey(string key)
        {
            key = key.Trim().ToUpperInvariant();
            if (key == "DB") return "C#"; if (key == "D#") return "Eb";
            if (key == "GB") return "F#"; if (key == "G#") return "Ab";
            if (key == "A#") return "Bb"; if (key == "CB") return "B";
            if (key == "B#") return "C"; if (key == "E#") return "F";
            if (key == "FB") return "E";
            return key.Length == 2 && key[1] == 'B' ? key[0] + "b" : key;
        }
        private static bool TryPitch(string symbol, int transpose, out int midi, out string description)
        {
            midi = -1;
            if (IsRest(symbol)) { description = "written rest; no note played."; return false; }
            Match match = Note.Match(symbol);
            if (!match.Success) { description = "unsupported harmonica tab symbol " + symbol + "; no pitch was guessed or played."; return false; }
            int hole = Int32.Parse(match.Groups["hole"].Value);
            bool draw = match.Groups["breath"].Value == "-";
            int depth = match.Groups["bend"].Length;
            int maximum = draw ? (hole == 1 || hole == 4 || hole == 6 ? 1 : hole == 2 ? 2 : hole == 3 ? 3 : 0)
                               : (hole == 8 || hole == 9 ? 1 : hole == 10 ? 2 : 0);
            if (depth > maximum)
            {
                description = "unsupported " + (draw ? "draw" : "blow") + " bend at hole " + hole + "; no pitch was guessed or played.";
                return false;
            }
            midi = (draw ? Draw[hole - 1] : Blow[hole - 1]) + transpose - depth;
            description = "hole " + hole + " " + (draw ? "draw" : "blow") + (depth > 0 ? ", " + depth + "-semitone bend" : String.Empty) +
                ", sounding " + MidiName(midi) + ".";
            return true;
        }
        private static string MidiName(int midi)
        {
            string[] names = { "C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B" };
            return names[midi % 12] + (midi / 12 - 1);
        }
    }
}
