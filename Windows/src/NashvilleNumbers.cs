using System;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // Number chords are a view of source harmony, not a replacement for it.
    // The major tonic must be explicit, or supplied as a written major key.
    internal static class NashvilleNumbers
    {
        internal static readonly string[] MajorTonics = {
            "C flat", "G flat", "D flat", "A flat", "E flat", "B flat", "F",
            "C", "G", "D", "A", "E", "B", "F sharp", "C sharp"
        };

        private const string Note = @"[A-G](?:bb|##|x|b|#|♭|♯)?";
        private static readonly Regex Chord = new Regex(
            @"^(?<root>" + Note + @")(?<quality>[^/]*)?(?:/(?<bass>" + Note + @"))?$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
        private static readonly Regex Number = new Regex(
            @"^(?<root>(?:bb|##|b|#|♭|♯)?[1-7])(?<quality>[^/]*)?(?:/(?<bass>(?:bb|##|b|#|♭|♯)?[1-7]))?$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
        private static readonly Regex Quality = new Regex(
            @"^(?:(?:m(?:in(?:or)?)?|M(?:aj(?:or)?)?|dim|aug|sus[24]?|add\d{1,2}|ø|°|o))?(?:\d{1,2})?(?:[b#]\d{1,2})*(?:\((?:add|no|sus)?[b#]?\d{1,2}\))?$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
        private const string Letters = "CDEFGAB";
        private static readonly int[] Naturals = { 0, 2, 4, 5, 7, 9, 11 };
        private static readonly int[] Major = { 0, 2, 4, 5, 7, 9, 11 };

        internal static bool TryWrittenMajorTonic(string writtenKey, out string tonic)
        {
            tonic = String.Empty;
            string key = (writtenKey ?? String.Empty).Trim();
            if (!key.EndsWith(" major", StringComparison.OrdinalIgnoreCase)) return false;
            key = key.Substring(0, key.Length - " major".Length);
            foreach (string candidate in MajorTonics)
                if (String.Equals(candidate, key, StringComparison.OrdinalIgnoreCase))
                {
                    tonic = candidate;
                    return true;
                }
            return false;
        }

        internal static bool ValidTonic(string tonic)
        {
            foreach (string candidate in MajorTonics)
                if (String.Equals(candidate, tonic, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        internal static bool IsNumberChordSymbol(string symbol)
        {
            string ignored;
            return TryExpandChord(symbol, "C", out ignored);
        }

        internal static bool TryNumberChord(string chord, string majorTonic, out string number)
        {
            number = String.Empty;
            if (!ValidTonic(majorTonic)) return false;
            Match match = Chord.Match((chord ?? String.Empty).Trim());
            if (!match.Success || !ValidQuality(match.Groups["quality"].Value.Trim())) return false;
            string root;
            if (!TryNumberNote(match.Groups["root"].Value, majorTonic, out root)) return false;
            string quality = match.Groups["quality"].Value.Trim();
            number = root + (quality.Length > 0 && Char.IsDigit(quality[0]) ?
                "(" + quality + ")" : quality);
            if (match.Groups["bass"].Success)
            {
                string bass;
                if (!TryNumberNote(match.Groups["bass"].Value, majorTonic, out bass)) return false;
                number += "/" + bass;
            }
            return true;
        }

        internal static bool TryExpandChord(string number, string majorTonic, out string chord)
        {
            chord = String.Empty;
            if (!ValidTonic(majorTonic)) return false;
            Match match = Number.Match((number ?? String.Empty).Trim());
            if (!match.Success || !ValidQuality(match.Groups["quality"].Value.Trim())) return false;
            string root;
            if (!TryExpandNote(match.Groups["root"].Value, majorTonic, out root)) return false;
            string quality = match.Groups["quality"].Value.Trim();
            if (quality.Length > 2 && quality[0] == '(' && quality[quality.Length - 1] == ')' &&
                Char.IsDigit(quality[1]))
                quality = quality.Substring(1, quality.Length - 2);
            chord = root + quality;
            if (match.Groups["bass"].Success)
            {
                string bass;
                if (!TryExpandNote(match.Groups["bass"].Value, majorTonic, out bass)) return false;
                chord += "/" + bass;
            }
            return true;
        }

        private static bool ValidQuality(string quality)
        {
            if (Quality.IsMatch(quality)) return true;
            return quality.Length > 2 && quality[0] == '(' &&
                quality[quality.Length - 1] == ')' && Char.IsDigit(quality[1]) &&
                Quality.IsMatch(quality.Substring(1, quality.Length - 2));
        }

        internal static string ResolveComposerSymbol(string input, string majorTonic)
        {
            string symbol = (input ?? String.Empty).Trim();
            symbol = Regex.Replace(symbol, @"^Nashville\s+", String.Empty, RegexOptions.IgnoreCase);
            if (!Regex.IsMatch(symbol, @"^(?:bb|##|b|#|♭|♯)?[1-7]")) return symbol;
            ScoreComposer.Require(ValidTonic(majorTonic),
                "Choose Nashville major tonic in Score settings before entering a number chord.");
            string chord;
            ScoreComposer.Require(TryExpandChord(symbol, majorTonic, out chord),
                "Use a supported Nashville chord number, such as 1, 6m, 5/7 or b7, with a supported quality.");
            return chord;
        }

        internal static string ExpandComposerRequest(ComposerDocument score, ComposerContext context,
            string request)
        {
            if (String.IsNullOrWhiteSpace(request)) return request;
            ComposerPart part = score.Parts.Find(p => p.Id == context.PartId);
            if (part == null) return request;
            // Quoted lyrics are data. Only number + chord phrases are entry commands.
            string[] pieces = Regex.Split(request, "(\"[^\"]*\")");
            var phrase = new Regex(
                @"(?<![\p{L}\p{N}_])(?:Nashville\s+)?(?<number>(?:bb|##|b|#|♭|♯)?[1-7][A-Za-z0-9#b()°ø+-]*(?:/(?:bb|##|b|#|♭|♯)?[1-7])?)\s+chord(?<shape>\s+shape)?(?:\s+octave\s+(?<octave>[0-9]))?\b",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            for (int i = 0; i < pieces.Length; i += 2)
            {
                string original = pieces[i];
                pieces[i] = phrase.Replace(original, match =>
                {
                    // C4 7 chord names a conventional C4 chord quality, not a Nashville 7 chord.
                    string before = original.Substring(0, match.Index);
                    if (Regex.IsMatch(before, @"\b[A-G](?:##|bb|#|b|x|♯|♭)?-?[0-9]\s+$", RegexOptions.IgnoreCase))
                        return match.Value;
                    if (match.Value[0] == 'B' && !match.Value.StartsWith("Nashville", StringComparison.OrdinalIgnoreCase))
                        return match.Value;
                    string tonic = score.Settings.NashvilleTonic;
                    ScoreComposer.Require(ValidTonic(tonic),
                        "Choose Nashville major tonic in Score settings before entering a number chord.");
                    string chord;
                    ScoreComposer.Require(TryExpandChord(match.Groups["number"].Value, tonic, out chord),
                        "Use a supported Nashville chord number, such as 1, 6m, 5/7 or b7.");
                    if (part.Kind == "Guitar")
                    {
                        ScoreComposer.Require(!match.Groups["octave"].Success,
                            "Guitar named shapes use strings and frets; omit octave from this number chord.");
                        return chord + " chord" + match.Groups["shape"].Value +
                            " chord symbol " + chord;
                    }
                    ScoreComposer.Require(part.Kind == "Piano",
                        "Choose a Guitar or Piano part for a playable Nashville chord, or put a number in an event's Chord symbol field.");
                    ScoreComposer.Require(match.Groups["octave"].Success,
                        "For Piano, give an octave: Nashville 1 chord octave 4 quarter.");
                    Match named = Chord.Match(chord);
                    string quality = named.Groups["quality"].Value;
                    if (quality.Length == 0) quality = "major";
                    else if (String.Equals(quality, "m", StringComparison.OrdinalIgnoreCase)) quality = "minor";
                    string bass = named.Groups["bass"].Success ? "/" + named.Groups["bass"].Value : String.Empty;
                    return named.Groups["root"].Value + match.Groups["octave"].Value +
                        " " + quality + bass + " chord chord symbol " + chord;
                });
            }
            return String.Join(String.Empty, pieces);
        }

        private static bool TryNumberNote(string note, string tonic, out string number)
        {
            number = String.Empty;
            int tonicLetter, tonicAlter, noteLetter, noteAlter;
            if (!TryNote(TonicSymbol(tonic), out tonicLetter, out tonicAlter) ||
                !TryNote(note, out noteLetter, out noteAlter)) return false;
            int degree = (noteLetter - tonicLetter + 7) % 7;
            int tonicPitch = Naturals[tonicLetter] + tonicAlter;
            int expected = tonicPitch + Major[degree];
            int actual = Naturals[noteLetter] + noteAlter + (noteLetter < tonicLetter ? 12 : 0);
            int difference = actual - expected;
            while (difference > 6) difference -= 12;
            while (difference < -6) difference += 12;
            if (difference < -2 || difference > 2) return false;
            number = (difference < 0 ? new String('b', -difference) : new String('#', difference)) + (degree + 1);
            return true;
        }

        private static bool TryExpandNote(string number, string tonic, out string note)
        {
            note = String.Empty;
            Match match = Regex.Match(number ?? String.Empty, @"^(?<alter>bb|##|b|#|♭|♯)?(?<degree>[1-7])$");
            if (!match.Success) return false;
            int tonicLetter, tonicAlter;
            if (!TryNote(TonicSymbol(tonic), out tonicLetter, out tonicAlter)) return false;
            int degree = Int32.Parse(match.Groups["degree"].Value) - 1;
            int letter = (tonicLetter + degree) % 7;
            int tonicPitch = Naturals[tonicLetter] + tonicAlter;
            int expected = tonicPitch + Major[degree];
            int natural = Naturals[letter] + (letter < tonicLetter ? 12 : 0);
            int accidental = expected - natural + Accidental(match.Groups["alter"].Value);
            if (accidental < -2 || accidental > 2) return false;
            note = Letters[letter] + (accidental < 0 ? new String('b', -accidental) : new String('#', accidental));
            return true;
        }

        private static string TonicSymbol(string tonic)
        {
            return (tonic ?? String.Empty).Replace(" flat", "b").Replace(" sharp", "#");
        }

        private static bool TryNote(string value, out int letter, out int accidental)
        {
            letter = -1;
            accidental = 0;
            Match match = Regex.Match(value ?? String.Empty,
                @"^(?<letter>[A-G])(?<alter>bb|##|x|b|#|♭|♯)?$",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            if (!match.Success) return false;
            letter = Letters.IndexOf(Char.ToUpperInvariant(match.Groups["letter"].Value[0]));
            accidental = Accidental(match.Groups["alter"].Value);
            return letter >= 0;
        }

        private static int Accidental(string value)
        {
            switch (value)
            {
                case "bb": return -2;
                case "b": case "♭": return -1;
                case "##": case "x": return 2;
                case "#": case "♯": return 1;
                default: return 0;
            }
        }
    }
}
