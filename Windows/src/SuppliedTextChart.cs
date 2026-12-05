using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // Text-only charts can supply chord numbers and a lyric line without
    // supplying bars or beat timing. Keep those source lines outside BeatChart.
    internal static class SuppliedTextChart
    {
        internal sealed class Line
        {
            internal int SourceLine;
            internal string[] Chords;
            internal string Lyrics;
        }

        private static readonly Regex NumberAndLyrics = new Regex(
            @"^\s*(?<chords>.+?)\s+\((?<lyrics>[^()\r\n]+)\)\s*$",
            RegexOptions.Compiled);

        internal static List<Line> Read(string source)
        {
            var result = new List<Line>();
            if (String.IsNullOrWhiteSpace(source)) return result;
            string[] lines = source.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (int index = 0; index < lines.Length; index++)
            {
                Match match = NumberAndLyrics.Match(lines[index]);
                if (!match.Success) continue;
                string[] chords = Regex.Split(match.Groups["chords"].Value.Trim(), @"\s+");
                string lyrics = match.Groups["lyrics"].Value.Trim();
                if (chords.Length < 2 || !Regex.IsMatch(lyrics, @"\p{L}") ||
                    !chords.All(NashvilleNumbers.IsNumberChordSymbol)) continue;
                result.Add(new Line { SourceLine = index + 1, Chords = chords, Lyrics = lyrics });
            }
            return result;
        }

        internal static Line AtOrAfter(List<Line> lines, int sourceLine)
        {
            if (lines == null || lines.Count == 0) return null;
            return lines.FirstOrDefault(line => line.SourceLine >= sourceLine) ?? lines[lines.Count - 1];
        }

        internal static string Describe(Line line)
        {
            if (line == null) return Loc.T("No supplied Nashville number and lyric line was found.");
            return Loc.T("Source text line ") + line.SourceLine + Loc.T(". Printed Nashville numbers: ") +
                String.Join(", ", line.Chords) + Loc.T(". Supplied lyrics: ") + line.Lyrics +
                Loc.T(". This source line is not a verified musical measure; no bar or beat timing was supplied.");
        }
    }
}
