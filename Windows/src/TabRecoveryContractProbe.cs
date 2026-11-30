using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using AccessibleGuitarTabReader;

class TabRecoveryContractProbe {
 static void Check(bool value,string message){if(!value)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static RepairResult Result(string content,string format="txt"){
  return new RepairResult{Summary="Synthetic recovery fixture",Coverage="Complete requested fixture",CoverageStatus="complete",MissingRanges="",PageKind="music",Warnings="Synthetic input; no musical accuracy claim",Reading="Fixture reading",Content=content,Format=format,Importable=true};
 }
 static string Tab(int strings,int fret=12){
  var names=new[]{"e","B","G","D","A","E","B","F#"};var text="Synthetic original title\n";
  for(int i=0;i<strings;i++)text+=names[i]+"|--"+(i==0?fret.ToString():"--")+"--|\n";
  return text;
 }
 static string Note(string technical,string staff=""){
  return "<note><pitch><step>E</step><octave>4</octave></pitch><duration>1</duration>"+(staff.Length==0?"":"<staff>"+staff+"</staff>")+(technical.Length==0?"":"<notations><technical>"+technical+"</technical></notations>")+"</note>";
 }
 static string Pair(int number=1,int fret=0){return "<string>"+number+"</string><fret>"+fret+"</fret>";}
 static string Xml(string notes,string attributes="",string extraPart=""){
  return "<score-partwise version='3.1'><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part><score-part id='P2'><part-name>Voice</part-name></score-part></part-list><part id='P1'><measure number='20'><attributes><divisions>1</divisions>"+attributes+"</attributes>"+notes+"</measure></part>"+extraPart+"</score-partwise>";
 }
 static bool Accepts(string text,string format="txt"){return InAppRemediation.RequireTablature(Result(text,format)).Importable;}
 static int Main(){try{
  var real=(Dictionary<string,object>)new JavaScriptSerializer().DeserializeObject("{\"require_tablature\":true}");
  Check(InAppRemediation.Bool(real,"require_tablature"),"Real JSON boolean enables requested tablature enforcement");
  Check(InAppRemediation.Bool(new Dictionary<string,object>{{"flag"," TrUe "}},"flag")&&!InAppRemediation.Bool(new Dictionary<string,object>{{"flag",false}},"flag")&&!InAppRemediation.Bool(new Dictionary<string,object>{{"flag","false"}},"flag")&&!InAppRemediation.Bool(null,"flag"),"Boolean helper retains legacy strings and safely handles false/missing values");
  Check(InAppRemediation.WantsTablature("Recover tablature")&&InAppRemediation.WantsTablature("Repair these tabs")&&InAppRemediation.WantsTablature("Preserve string/fret positions")&&InAppRemediation.WantsTablature("Preserve separate parts, tuning and frets.")&&!InAppRemediation.WantsTablature("Recover the requested chord chart and lyrics"),"Tab, string/fret and default fret-preservation requests use the tab contract");
  Check(Accepts(Tab(6)),"Complete six-string system preserves multi-digit frets");
  Check(Accepts(Tab(6)+"\n"+Tab(6,0)),"Separated original six-string systems remain valid");
  Check(!Accepts(Tab(4))&&!Accepts(Tab(7))&&!Accepts(Tab(8))&&!Accepts(Tab(6)+"\n"+Tab(7)),"Four, seven and eight string systems cannot be clipped into six-string success");
  Check(!Accepts(Tab(6,37))&&!Accepts("[Verse]\n| G | C | D | G |"),"Unsupported frets and chord-only substitutes are rejected");
  Check(Accepts(Xml(Note(Pair())),"musicxml"),"Actual paired MusicXML string and fret are accepted");
  Check(!Accepts(Xml(Note("<string>1</string>")+Note("<fret>3</fret>")),"musicxml"),"MusicXML cannot pair a string from one note with a fret from another");
  Check(!Accepts(Xml(Note(Pair())+Note("")),"musicxml"),"One paired note cannot hide a pitch-only replacement for the rest of a tab part");
  Check(!Accepts(Xml(Note(Pair(7))),"musicxml")&&!Accepts(Xml(Note(Pair(1,37))),"musicxml")&&!Accepts(Xml(Note("<string>one</string><fret>0</fret>")),"musicxml"),"MusicXML tab pairs require supported numeric string and fret ranges");
  Check(!Accepts(Xml(Note(Pair()),"<clef><sign>TAB</sign></clef><staff-details><staff-lines>7</staff-lines></staff-details>"),"musicxml"),"Explicit seven-string MusicXML cannot be silently accepted as six strings");
  string ornaments="<note><grace/><pitch><step>D</step><octave>4</octave></pitch></note><note><rest/><duration>1</duration></note>";
  Check(Accepts(Xml(ornaments+Note(Pair())),"musicxml"),"Rest and unassigned grace ornaments do not falsely require fret pairs");
  string restOnly="<note><rest/><duration>4</duration></note>";
  Check(Accepts(Xml(restOnly,"<clef><sign>TAB</sign></clef><staff-details><staff-lines>6</staff-lines></staff-details>"),"musicxml"),"Rest-only source page preserves explicit rests on its declared six-string TAB staff without invented attacks");
  Check(!Accepts(Xml(restOnly),"musicxml")&&Accepts(Xml(restOnly,"<clef><sign>TAB</sign></clef><staff-details><staff-lines>4</staff-lines></staff-details>"),"musicxml"),"Rest-only four-string MusicXML retains its declared layout; absent layout is not invented");
  Check(Accepts(Xml(Note(Pair(4)),"<clef><sign>TAB</sign></clef><staff-details><staff-lines>4</staff-lines></staff-details>"),"musicxml")&&!Accepts(Xml(Note(Pair(5)),"<clef><sign>TAB</sign></clef><staff-details><staff-lines>4</staff-lines></staff-details>"),"musicxml"),"Four-string MusicXML preserves real pairs and rejects invented fifth strings");
  Check(Accepts(Xml(Note("","1")+Note(Pair(),"2"),"<staves>2</staves><clef number='1'><sign>G</sign></clef><clef number='2'><sign>TAB</sign></clef><staff-details number='2'><staff-lines>6</staff-lines></staff-details>"),"musicxml"),"Standard-notation sibling staff can accompany a complete tab staff");
  string voice="<part id='P2'><measure number='20'>"+Note("")+"</measure></part>";
  Check(Accepts(Xml(Note(Pair()),"",voice),"musicxml"),"Separate vocal notation is retained without invented guitar frets");
  var invalid=Result(Tab(6));invalid.Importable=false;Check(!InAppRemediation.RequireTablature(invalid).Importable,"Tab contract never upgrades a structurally rejected result");
  Console.WriteLine("Shared tablature, JSON boolean and source-layout contract checks passed. No live model or music upload used.");return 0;
 }catch(Exception ex){Console.WriteLine("FAIL: "+ex.GetBaseException().Message);return 1;}}
}
