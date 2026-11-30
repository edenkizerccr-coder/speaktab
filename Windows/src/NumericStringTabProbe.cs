using System;
using AccessibleGuitarTabReader;

class NumericStringTabProbe {
 static void Check(bool condition,string message){if(!condition)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static string Staff(string[] labels){
  string[] bodies={"--0--|--12--|","--1--|------|","-----|------|","-----|------|","-----|------|","-----|------|"};
  string text="Synthetic numbered-string exercise\n";
  for(int i=0;i<6;i++)text+=labels[i]+"|"+bodies[i]+"\n";
  return text;
 }
 static void Rejects(string text,string message){bool rejected=false;try{TabParser.Parse(text);}catch(FormatException){rejected=true;}Check(rejected,message);}
 static int Main(){try{
  var numbers=new[]{"1","2","3","4","5","6"};var pitches=new[]{"e","B","G","D","A","E"};
  var numeric=TabParser.Parse(Staff(numbers));var pitched=TabParser.Parse(Staff(pitches));
  Check(numeric.TabBlockCount==1&&numeric.MeasureCount==2&&numeric.Events.Count==2,"Numbered labels do not add phantom notes or an extra measure");
  Check(numeric.Events[0].Frets[0]==0&&numeric.Events[0].Frets[1]==1&&numeric.Events[1].Frets[0]==12,"Actual open, simultaneous and multi-digit fret positions retain their correct strings");
  Check(numeric.Events[0].Column==pitched.Events[0].Column&&numeric.Events[1].Column==pitched.Events[1].Column&&numeric.Events[0].Measure==1&&numeric.Events[1].Measure==2,"Numbered and pitched labels preserve the same body columns and measure alignment");
  Check(numeric.HasPrintedStringNumbers&&!numeric.HasPrintedStringLabels&&String.Join(",",numeric.StringLabels)=="1,2,3,4,5,6","Printed string numbers are retained separately from supplied tuning pitch labels");
  Check(numeric.Events[0].Description.Contains("string 1, fret 0")&&!numeric.Events[0].Description.Contains("high 1")&&!numeric.Events[0].Description.Contains("(1)"),"Numbered-string descriptions do not invent a pitch name from the label");
  Check(pitched.HasPrintedStringLabels&&!pitched.HasPrintedStringNumbers&&pitched.Events[0].Description.Contains("high E"),"Original pitch-labelled tablature keeps its pitch labels and tuning indicator");
  var alternate=TabParser.Parse(Staff(new[]{"F#","C#","A","E","B","F#"}));Check(alternate.HasPrintedStringLabels&&alternate.StringLabels[0]=="F#","Alternate pitch-labelled tuning remains unchanged");
  var spaced=TabParser.Parse(Staff(new[]{" 1 "," 2 "," 3 "," 4 "," 5 "," 6 "}));Check(spaced.Events.Count==2&&spaced.HasPrintedStringNumbers,"Whitespace around explicit numbered labels does not shift their note bodies");
  Rejects(Staff(new[]{"6","5","4","3","2","1"}),"Reversed numeric string order is rejected instead of transposed");
  Rejects(Staff(new[]{"1","2","3","3","5","6"}),"Duplicate numeric string labels cannot silently drop or replace a string");
  Rejects(Staff(new[]{"1","B","3","4","5","6"}),"Pitch and numeric labels mixed inside one system are rejected as ambiguous");
  Rejects(Staff(new[]{"1","2","","4","5","6"}),"Missing numeric labels cannot silently be inferred from other strings");
  Rejects(Staff(new[]{"1","2","3","4","5","7"}),"An out-of-range label inside an otherwise numbered staff cannot become an extra fret");
  Rejects(Staff(numbers)+"7|------------|\n","A seventh numbered string cannot be clipped into a valid six-string block");
  var unnamed=TabParser.Parse(Staff(new[]{"","","","","",""}));Check(unnamed.Events.Count==2&&!unnamed.HasPrintedStringLabels&&!unnamed.HasPrintedStringNumbers,"Ordinary unnamed pipe-led tablature remains supported");
  string bare="--0--|--12--|\n--1--|------|\n-----|------|\n-----|------|\n-----|------|\n-----|------|\n";
  var barless=TabParser.Parse(bare);Check(barless.Events.Count==2&&barless.MeasureCount==2,"Ordinary barless continuation tablature retains its notes and measures");
  string zeroPrefix="",tenPrefix="",sevenPrefix="";for(int row=0;row<6;row++){zeroPrefix+="0|--2--|\n";tenPrefix+="10|--2--|\n";sevenPrefix+="7|--2--|\n";}
  var legacyZero=TabParser.Parse(zeroPrefix);Check(legacyZero.Events.Count==2&&legacyZero.MeasureCount==2&&legacyZero.Events[0].Frets[0]==0&&legacyZero.Events[0].Frets[5]==0&&legacyZero.Events[1].Frets[0]==2&&!legacyZero.HasPrintedStringNumbers,"Legacy zero fret immediately before a bar remains a fret rather than a string label");
  var legacyTen=TabParser.Parse(tenPrefix);Check(legacyTen.Events.Count==2&&legacyTen.MeasureCount==2&&legacyTen.Events[0].Frets[0]==10&&legacyTen.Events[0].Frets[5]==10&&legacyTen.Events[1].Frets[0]==2&&!legacyTen.HasPrintedStringNumbers,"Legacy multi-digit fret before a bar is preserved without clipping its leading number");
  var legacySeven=TabParser.Parse(sevenPrefix);Check(legacySeven.Events.Count==2&&legacySeven.Events[0].Frets[0]==7&&legacySeven.Events[1].Frets[0]==2&&!legacySeven.HasPrintedStringNumbers,"Unambiguous fret seven before a bar remains supported in ordinary bare tab");
  var adjacent=TabParser.Parse(Staff(pitches)+Staff(numbers).Substring(Staff(numbers).IndexOf('\n')+1));Check(adjacent.TabBlockCount==2&&adjacent.Events.Count==4,"Separate complete pitch and numbered systems can follow without an extra blank line");
  Console.WriteLine("Explicit numeric string labels, body alignment and ambiguity rejection passed. Synthetic fixtures only; tuning and musical accuracy are not inferred.");return 0;
 }catch(Exception ex){Console.WriteLine("FAIL: "+ex.GetBaseException().Message);return 1;}}
}
