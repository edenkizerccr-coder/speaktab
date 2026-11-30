using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // Call this with the printed header above the first tablature staff.
    // A title or chord name alone never establishes the open-string pitches.
    public static class NumberedPdfTuning
    {
        private static readonly Regex Definition=new Regex(@"(?<![\p{L}\p{N}])(?:string\s*)?(?<s>\d+)\s*=\s*",RegexOptions.IgnoreCase);
        private static readonly Regex AdjacentDefinition=new Regex(@"\G(?:string\s*)?(?<s>\d+)\s*=\s*",RegexOptions.IgnoreCase);
        private static readonly Regex Pitch=new Regex(@"\G(?<pitch>[A-G](?:[#♯b♭]|[ \t]+(?:sharp|flat))?(?:[ \t]*(?<octave>[0-8])(?![ \t]*=))?)",RegexOptions.IgnoreCase);

        public static bool TryRead(string text,int[] fallback,out int[] notes,out string notice)
        {
            notes=null;
            notice="No explicit numbered string pitches were found in the PDF header.";
            if(fallback==null||fallback.Length!=6){notice="Six current preview string pitches are required before applying a partial numbered tuning header.";return false;}
            foreach(int midi in fallback)if(midi<0||midi>127){notice="A current preview string pitch lies outside MIDI 0 through 127; the tuning was not changed.";return false;}
            text=text??String.Empty;
            var written=new Dictionary<int,int>();var labels=new Dictionary<int,string>();var explicitOctaves=new HashSet<int>();
            Match definition=Definition.Match(text);
            while(definition.Success){
                int number;
                if(!Int32.TryParse(definition.Groups["s"].Value,NumberStyles.None,CultureInfo.InvariantCulture,out number)||number<1||number>6)return Invalid(out notes,out notice);
                int afterEquals=definition.Index+definition.Length;
                Match pitch=Pitch.Match(text,afterEquals);
                if(!pitch.Success||pitch.Index!=afterEquals)return Invalid(out notes,out notice);
                int end=pitch.Index+pitch.Length;
                Match adjacent=AdjacentDefinition.Match(text,end);
                bool immediate=adjacent.Success&&adjacent.Index==end;
                if(end<text.Length&&!immediate){
                    char next=text[end];
                    if(!Char.IsWhiteSpace(next)&&",;/|().[]".IndexOf(next)<0)return Invalid(out notes,out notice);
                    if(next=='.'&&end+1<text.Length&&Char.IsDigit(text[end+1]))return Invalid(out notes,out notice);
                }
                // The existing decoder resolves an unqualified pitch in its
                // numbered standard-guitar register. Only the explicitly
                // printed string is copied from this temporary six-label set;
                // unspecified strings retain the caller's actual fallback.
                string[] six={"E4","B3","G3","D3","A2","E2"};
                string label=pitch.Groups["pitch"].Value.Trim();six[number-1]=label;
                int[] decoded;string reason;
                if(!WrittenTabTuning.TryLabels(six,out decoded,out reason))return Invalid(out notes,out notice);
                int previous;
                if(written.TryGetValue(number,out previous)&&previous!=decoded[number-1])return Invalid(out notes,out notice);
                written[number]=decoded[number-1];
                if(pitch.Groups["octave"].Success){explicitOctaves.Add(number);labels[number]=label;}
                else if(!explicitOctaves.Contains(number))labels[number]=label;
                // PDF text can omit the visual gap between columns, producing
                // 2=D5=D. The next digit followed by '=' is a string number,
                // not an octave on the preceding pitch.
                definition=immediate?adjacent:Definition.Match(text,end);
            }
            if(written.Count==0)return false;
            notes=(int[])fallback.Clone();var supplied=new List<string>();var unchanged=new List<string>();bool inferred=false;
            for(int i=0;i<6;i++){
                int midi;if(written.TryGetValue(i+1,out midi)){notes[i]=midi;supplied.Add((i+1)+" = "+labels[i+1]);if(!explicitOctaves.Contains(i+1))inferred=true;}
                else unchanged.Add((i+1)+" ("+MidiLabel(fallback[i])+")");
            }
            notice="Printed numbered string pitches retained: "+String.Join(", ",supplied.ToArray())+".";
            if(inferred)notice+=" Missing octaves were inferred nearest standard six-string guitar registers; confirm the intended register.";
            if(unchanged.Count>0)notice+=" The header does not specify string"+(unchanged.Count==1?" ":"s ")+String.Join(", ",unchanged.ToArray())+"; the current preview pitch"+(unchanged.Count==1?" was":"es were")+" retained and "+(unchanged.Count==1?"is":"are")+" not confirmed by this header.";
            return true;
        }

        private static bool Invalid(out int[] notes,out string notice)
        {
            notes=null;notice="Printed numbered string pitches are malformed or conflicting; no tuning changes were applied.";return false;
        }
        private static string MidiLabel(int midi)
        {
            string[] names={"C","C#","D","D#","E","F","F#","G","G#","A","A#","B"};
            return names[midi%12]+(midi/12-1).ToString(CultureInfo.InvariantCulture);
        }
    }
}
