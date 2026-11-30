using System;
using System.Linq;
using AccessibleGuitarTabReader;

class NumberedPdfTuningProbe
{
    static void Check(bool okay,string message){if(!okay)throw new Exception(message);Console.WriteLine("PASS: "+message);}
    static int[] Standard(){return new[]{64,59,55,50,45,40};}
    static void Expect(string text,int[] fallback,int[] expected,string message)
    {
        int[] before=(int[])fallback.Clone();int[] notes;string notice;
        Check(NumberedPdfTuning.TryRead(text,fallback,out notes,out notice)&&notes.SequenceEqual(expected),message);
        Check(fallback.SequenceEqual(before)&&!Object.ReferenceEquals(fallback,notes),"Caller tuning is preserved and result is a separate array");
        Console.WriteLine("NOTICE: "+notice);
    }
    static void Reject(string text,string message)
    {
        int[] notes;string notice;var fallback=Standard();
        Check(!NumberedPdfTuning.TryRead(text,fallback,out notes,out notice)&&notes==null&&fallback.SequenceEqual(Standard()),message);
    }
    static int Main()
    {
        try{
            string publicHeader="lap steel open G6\nMartin Tallstrom\nG6\n2 = D 5 = D\n3 = B 6 = G\n4 = G\n= 95";
            Expect(publicHeader,Standard(),new[]{64,62,59,55,50,43},"Actual five numbered changes in the public G6 header are retained");
            int[] notes;string notice;
            Check(NumberedPdfTuning.TryRead(publicHeader,Standard(),out notes,out notice)&&notice.Contains("does not specify string 1 (E4)")&&notice.Contains("not confirmed")&&notice.Contains("inferred nearest standard"),"Unprinted first string and inferred octaves remain explicit in the opening notice");
            Expect("Tuning: 2=D5=D3=B6=G4=G",Standard(),new[]{64,62,59,55,50,43},"Column gaps missing between complete definitions do not turn the next string number into an octave");
            Expect("Tuning: 2=D4 3=B3 4=G3 5=D3 6=G2",Standard(),new[]{64,62,59,55,50,43},"Explicit written octaves are applied to their numbered strings");
            Expect("String 1=E4; string 2 = B3; String 3 = G3; string 4=D3; string 5 = A2; string 6 = E2",Standard(),Standard(),"All six explicit numbered string pitches are recognized without a title-based assumption");
            Check(NumberedPdfTuning.TryRead("1=E4 2=B3 3=G3 4=D3 5=A2 6=E2",Standard(),out notes,out notice)&&!notice.Contains("inferred")&&!notice.Contains("does not specify"),"Fully explicit six-string header has no invented missing-pitch or register notice");
            Expect("6 = D2",new[]{63,58,54,49,44,39},new[]{63,58,54,49,44,38},"A partial drop-D definition retains every unspecified half-step preview pitch");
            Expect("3 = F sharp 4 = E flat",Standard(),new[]{64,59,54,51,45,40},"Spelled sharp and flat names use the existing numbered-register decoder");
            Expect("3=F#3 4=E♭3",Standard(),new[]{64,59,54,51,45,40},"Symbolic accidental names and explicit octaves are retained");
            Expect("1=Cb4 2=B#3",Standard(),new[]{59,60,55,50,45,40},"Explicit C-flat and B-sharp carry across octave boundaries correctly");
            Expect("2=D 2=D4 3=B",Standard(),new[]{64,62,59,50,45,40},"Consistent repeated declarations are accepted");
            Expect("6=D2",new[]{0,127,55,50,45,40},new[]{0,127,55,50,45,38},"Unspecified valid MIDI fallback pitches are not reparsed or changed");
            foreach(string unrelated in new[]{"Open G6","lap steel open G6\nG6\n= 95","Tempo = 95","Chord G6 = Em","D A F sharp D A D","Tuning: D A F# D A D","Version2=D"})Reject(unrelated,"Unnumbered title/chord/tempo prose does not supply tuning: "+unrelated.Replace('\n',' '));
            foreach(string invalid in new[]{"2=D 2=E","2=D 2=D3","2=H 3=B","2=D 3=","2=D## 3=B","2=Dflat 3=B","2=D9","2=D4.5","0=E 2=D","7=B1 6=D2","2 = D 4 = potato","2 = D 3 = B#b"})Reject(invalid,"Malformed or conflicting explicit definitions are atomic: "+invalid);
            Check(!NumberedPdfTuning.TryRead("6=D2",null,out notes,out notice)&&notes==null,"A partial tuning needs an actual six-string fallback");
            Check(!NumberedPdfTuning.TryRead("6=D2",new[]{64,59,55,50,45,-1},out notes,out notice)&&notes==null,"Invalid fallback pitches do not produce a partial result");
            Console.WriteLine("Numbered PDF tuning checks passed. Header position and actual PDF integration are checked separately.");return 0;
        }catch(Exception error){Console.Error.WriteLine(error);return 1;}
    }
}
