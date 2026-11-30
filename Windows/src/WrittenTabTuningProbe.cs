using System;
using System.Linq;
using AccessibleGuitarTabReader;

internal static class WrittenTabTuningProbe
{
    private static void Require(bool pass,string message){if(!pass)throw new Exception(message);}
    public static int Main()
    {
        try
        {
            int[] notes;string notice;
            Require(WrittenTabTuning.TryLabels(new string[]{"D","A","G","D","A","D"},out notes,out notice)&&notes.SequenceEqual(new int[]{62,57,55,50,45,38}),"DADGAD high-to-low labels did not set sounding pitches.");
            Require(notice.Contains("inferred")&&notice.Contains("octave"),"Inferred register was not disclosed.");
            Require(WrittenTabTuning.TryLabels(new string[]{"D","A","F#","D","A","D"},out notes,out notice)&&notes.SequenceEqual(new int[]{62,57,54,50,45,38}),"Open-D sharp pitch labels failed.");
            Require(WrittenTabTuning.TryLabels(new string[]{"D","A","D","F sharp","A","D"},out notes,out notice)&&notes.SequenceEqual(new int[]{62,57,50,54,45,38}),"Literal ordered D A D F-sharp A D labels were rearranged or ignored.");
            Require(WrittenTabTuning.TryLabels(new string[]{"D4","A3","G3","D3","A2","D2"},out notes,out notice)&&notes.SequenceEqual(new int[]{62,57,55,50,45,38}),"Explicit DADGAD octaves failed.");
            Require(!notice.Contains("inferred"),"Explicit octaves were called inferred.");
            Require(WrittenTabTuning.TryLabels(new string[]{"F sharp4","B flat3","G3","D3","A2","E2"},out notes,out notice)&&notes[0]==66&&notes[1]==58,"Spoken accidental labels failed.");
            Require(WrittenTabTuning.TryLabels(new string[]{"F♯4","B♭3","G3","D3","A2","E2"},out notes,out notice)&&notes[0]==66&&notes[1]==58,"Unicode accidental labels failed.");
            Require(WrittenTabTuning.TryLabels(new string[]{"B#3","Cb4","G3","D3","A2","E2"},out notes,out notice)&&notes[0]==60&&notes[1]==59,"Explicit enharmonic octave carry was lost.");
            Require(WrittenTabTuning.TryLabels(new string[]{"E4","B","G3","D","A2","E"},out notes,out notice)&&notes.SequenceEqual(new int[]{64,59,55,50,45,40})&&notice.Contains("inferred"),"Mixed explicit/inferred octaves failed.");
            Require(!WrittenTabTuning.TryLabels(new string[]{"1","2","3","4","5","6"},out notes,out notice)&&notes==null,"Numbered strings became tuning pitches.");
            Require(!WrittenTabTuning.TryLabels(new string[]{"E","B","?","D","A","E"},out notes,out notice)&&notes==null,"Unknown tuning label was guessed.");
            Require(!WrittenTabTuning.TryLabels(new string[]{"E9","B3","G3","D3","A2","E2"},out notes,out notice),"Out-of-contract octave was accepted.");
            Require(!WrittenTabTuning.TryLabels(new string[]{"E-1","B3","G3","D3","A2","E2"},out notes,out notice),"Negative octave outside the written contract was accepted.");
            Require(!WrittenTabTuning.TryLabels(new string[]{"E","B","G","D","A"},out notes,out notice),"Missing sixth string was accepted.");
            Require(!WrittenTabTuning.TryLabels(null,out notes,out notice),"Null labels were accepted.");
            Require(WrittenTabTuning.TryHeader("Tuning (strings 1 to 6): D A G D A D",out notes,out notice)&&notes.SequenceEqual(new int[]{62,57,55,50,45,38}),"Explicit numbered-direction tuning header failed.");
            Require(WrittenTabTuning.TryHeader("Tuning (high to low): D4 A3 F#3 D3 A2 D2",out notes,out notice)&&notes.SequenceEqual(new int[]{62,57,54,50,45,38}),"Explicit high-to-low header with octaves failed.");
            Require(WrittenTabTuning.TryHeader("Tuning (high to low): D, A, F sharp, D, A, D",out notes,out notice)&&notes.SequenceEqual(new int[]{62,57,54,50,45,38}),"Spoken accidental header tokenization failed.");
            Require(!WrittenTabTuning.TryHeader("Tuning: DADGAD",out notes,out notice)&&notes==null,"Ambiguous compact tuning header was assigned a direction.");
            Require(!WrittenTabTuning.TryHeader("Tuning: D A G D A D",out notes,out notice),"Generic tuning header was assigned a direction.");
            Require(!WrittenTabTuning.TryHeader("Tuning (low to high): D A D G A D",out notes,out notice),"Unsupported header direction was silently reversed.");
            Require(!WrittenTabTuning.TryHeader("Tuning (high to low): DADGAD",out notes,out notice),"Compact letters were silently split without explicit tokens.");
            Require(!WrittenTabTuning.TryHeader("Tuning (high to low): 1 2 3 4 5 6",out notes,out notice),"Numeric labels became tuning pitches in a header.");
            Require(!WrittenTabTuning.TryHeader("Tuning (high to low): D A F# D A D extra",out notes,out notice),"Extra header prose was ignored to guess tuning.");
            Console.WriteLine("WrittenTabTuningProbe passed: written labels, explicit octaves, disclosed register inference, accidental pitches and unambiguous direction only.");
            return 0;
        }
        catch(Exception e){Console.WriteLine("FAIL: "+e.GetBaseException().Message);return 1;}
    }
}
