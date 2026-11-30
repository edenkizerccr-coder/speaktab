using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // Context/geometry checks for text recovery. This helper never edits note
    // bodies or changes the general native community-tab parser by itself.
    public static class TabTextLayout
    {
        private static readonly Regex ExplicitRow = new Regex(@"^\s*(?<label>[A-Ga-g](?:#|b)?|[1-6])\s*\|(?<body>.*)$");
        private static readonly Regex RangeHeading = new Regex(@"^\s*(?<first>[1-9]\d*)\s*[-–]\s*(?<last>[1-9]\d*)\s*$");
        private static readonly Regex ListHeading = new Regex(@"^\s*[1-9]\d*(?:\s*\|\s*[1-9]\d*)+\s*\|?\s*$");
        private static readonly Regex SingleHeading = new Regex(@"^\s*[1-9]\d*\s*$");
        private static readonly Regex BodyCharacters = new Regex(@"^[\s\-0-9xX|:hHpPbBrRsStTlLvV~/\\().<>^=+*]+$");

        public static bool IsMeasureHeading(IList<string> lines, int index)
        {
            if(lines==null || index<0 || index+6>=lines.Count)return false;
            string heading=lines[index]??String.Empty;
            // A printed meter annotation is heading metadata, not an extra
            // unlabelled string row (for example 122 (5/4)).
            heading=Regex.Replace(heading,@"\s+\(\s*[1-9]\d*\s*/\s*[1-9]\d*\s*\)\s*$",String.Empty);
            Match range=RangeHeading.Match(heading);
            bool numericHeading=ListHeading.IsMatch(heading)||SingleHeading.IsMatch(heading);
            if(range.Success)
            {
                long first,last;
                numericHeading=Int64.TryParse(range.Groups["first"].Value,out first) &&
                    Int64.TryParse(range.Groups["last"].Value,out last) && last>=first;
            }
            if(!numericHeading)return false;
            bool numbered=true,pitched=true;
            for(int row=0;row<6;row++)
            {
                Match match=ExplicitRow.Match(lines[index+row+1]??String.Empty);
                if(!match.Success || !LooksLikeBody(match.Groups["body"].Value))return false;
                string label=match.Groups["label"].Value;
                numbered &= label==(row+1).ToString();
                pitched &= Regex.IsMatch(label,@"^[A-Ga-g](?:#|b)?$");
            }
            return numbered || pitched;
        }

        // Empty string means no unequal bar layout was found. Presence of six
        // strings, source accuracy and supported note syntax are checked by
        // the caller's separate tablature contract.
        public static string ValidateBars(string content)
        {
            string[] lines=(content??String.Empty).Replace("\r\n","\n").Replace('\r','\n').Split('\n');
            int system=0;
            for(int index=0;index<lines.Length;index++)
            {
                if(IsMeasureHeading(lines,index))continue;
                string[] bodies=new string[6];
                bool complete=index+5<lines.Length;
                if(complete)
                    for(int row=0;row<6;row++)
                        if(!TryReadBody(lines[index+row],out bodies[row])){complete=false;break;}
                if(!complete)continue;
                system++;
                var inner=new List<int>[6];
                int[] finalEnds=new int[6];
                for(int row=0;row<6;row++)
                {
                    string body=bodies[row].TrimEnd();
                    inner[row]=new List<int>();
                    for(int column=0;column<body.Length;column++)
                        if(body[column]=='|')inner[row].Add(column);
                    bool closing=body.EndsWith("|",StringComparison.Ordinal);
                    finalEnds[row]=closing ? body.Length-1 : body.Length;
                    if(closing)inner[row].RemoveAt(inner[row].Count-1);
                }
                for(int row=1;row<6;row++)
                    if(!inner[0].SequenceEqual(inner[row]))
                        return "Text-tab system "+system+" (line "+(index+1)+") has unequal internal bar lines across its six strings. Bar columns must align before the repaired tab can be imported; the original is preserved.";
                // Different ending padding is harmless only after all musical
                // symbols. A short top row must not put another string's late
                // fret/rest/technique after that row's final bar.
                int earliestEnd=finalEnds.Min();
                for(int row=0;row<6;row++)
                {
                    if(finalEnds[row]<=earliestEnd)continue;
                    string extra=bodies[row].Substring(earliestEnd,finalEnds[row]-earliestEnd);
                    if(!Regex.IsMatch(extra,@"^[\s-]*$"))
                        return "Text-tab system "+system+" (line "+(index+1)+") has musical symbols beyond another string's closing bar. Align its final bar lines; only extra trailing dash padding is safe. The original is preserved.";
                }
                index+=5;
            }
            return String.Empty;
        }

        private static bool LooksLikeBody(string body)
        {
            return !String.IsNullOrEmpty(body) && BodyCharacters.IsMatch(body) && Regex.IsMatch(body,@"[-0-9xXRr]");
        }

        private static bool TryReadBody(string line,out string body)
        {
            body=String.Empty;
            string value=(line??String.Empty).TrimStart();
            Match match=ExplicitRow.Match(value);
            if(match.Success)body=match.Groups["body"].Value;
            else if(value.StartsWith("|",StringComparison.Ordinal))body=value.Substring(1);
            else if(Regex.IsMatch(value,@"^[-0-9xX]"))body=value;
            else return false;
            return LooksLikeBody(body);
        }
    }
}
