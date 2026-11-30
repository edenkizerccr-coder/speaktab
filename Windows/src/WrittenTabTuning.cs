using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // Interprets written string pitches in a known high-to-low row order.
    // Unqualified tuning prose never supplies a guessed string direction.
    public static class WrittenTabTuning
    {
        private static readonly int[] Standard = {64,59,55,50,45,40};
        private static readonly Regex Pitch = new Regex(@"^\s*(?<name>[A-G])(?:(?<symbol>[#♯b♭])|\s+(?<word>sharp|flat))?\s*(?<octave>[0-8])?\s*$",RegexOptions.IgnoreCase);
        private static readonly Regex Header = new Regex(@"^\s*Tuning\s*\(\s*(?:strings\s+1\s+to\s+6|high\s+to\s+low)\s*\)\s*:\s*(?<pitches>.+?)\s*$",RegexOptions.IgnoreCase);
        private static readonly Regex HeaderPitch = new Regex(@"\G\s*(?<pitch>[A-G](?:[#♯b♭]|\s+(?:sharp|flat))?(?:\s*[0-8])?)(?=\s|,|$)\s*(?:,\s*)?",RegexOptions.IgnoreCase);

        public static bool TryLabels(IList<string> labels,out int[] pitches,out string notice)
        {
            pitches=null;
            notice="Six written pitch labels in string 1 through 6 order are required to determine this tuning.";
            if(labels==null || labels.Count<1 || labels.Count>128)return false;
            int[] result=new int[labels.Count];
            bool inferred=false;
            for(int index=0;index<labels.Count;index++)
            {
                Match match=Pitch.Match(labels[index]??String.Empty);
                if(!match.Success)return false;
                int pitchClass;
                switch(Char.ToUpperInvariant(match.Groups["name"].Value[0]))
                {
                    case 'C':pitchClass=0;break;
                    case 'D':pitchClass=2;break;
                    case 'E':pitchClass=4;break;
                    case 'F':pitchClass=5;break;
                    case 'G':pitchClass=7;break;
                    case 'A':pitchClass=9;break;
                    default:pitchClass=11;break;
                }
                string symbol=match.Groups["symbol"].Value;
                string word=match.Groups["word"].Value;
                if(symbol=="#" || symbol=="♯" || word.Equals("sharp",StringComparison.OrdinalIgnoreCase))pitchClass++;
                else if(symbol=="b" || symbol=="♭" || word.Equals("flat",StringComparison.OrdinalIgnoreCase))pitchClass--;
                int midi;
                if(match.Groups["octave"].Success)
                {
                    int octave=Int32.Parse(match.Groups["octave"].Value);
                    // Keep octave carry for B# and Cb rather than silently
                    // normalizing them into the wrong explicit octave.
                    midi=(octave+1)*12+pitchClass;
                }
                else
                {
                    if(labels.Count!=6){notice="Written pitch names were read, but their octaves are not supplied. String count alone does not establish bass, ukulele or another register; no tuning was invented.";return false;}
                    inferred=true;
                    pitchClass=(pitchClass+12)%12;
                    int difference=((pitchClass-Standard[index]%12+18)%12)-6;
                    midi=Standard[index]+difference;
                }
                if(midi<0 || midi>127)
                {
                    notice="A written string pitch lies outside MIDI 0 through 127; the tuning was not applied.";
                    return false;
                }
                result[index]=midi;
            }
            pitches=result;
            notice=inferred
                ? "Written string pitch names were retained. Missing octaves were inferred nearest standard six-string guitar pitches in string 1 through 6 order; confirm the intended register."
                : "The written string pitches and their explicit octaves were retained in string 1 through "+labels.Count+" order.";
            return true;
        }

        public static bool TryHeader(string text,out int[] notes,out string notice)
        {
            notes=null;
            notice="No unambiguous written high-to-low tuning header was found; string direction was not guessed.";
            Match header=Header.Match(text??String.Empty);
            if(!header.Success)return false;
            string payload=header.Groups["pitches"].Value;
            var labels=new List<string>();
            int position=0;
            while(position<payload.Length)
            {
                Match pitch=HeaderPitch.Match(payload,position);
                if(!pitch.Success || pitch.Index!=position || pitch.Length==0)return false;
                labels.Add(pitch.Groups["pitch"].Value.Trim());
                if(labels.Count>6)return false;
                position+=pitch.Length;
            }
            return TryLabels(labels,out notes,out notice);
        }
    }
}
