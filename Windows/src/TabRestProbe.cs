using System;
using System.Linq;
using AccessibleGuitarTabReader;
class TabRestProbe {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static string Tab(string top){return "Title: Original rest fixture\n1|"+top+"\n2|---------------------|\n3|---------------------|\n4|---------------------|\n5|---------------------|\n6|---------------------|\n";}
 static int Main(){try{
  var parsed=TabParser.Parse(Tab("--R--5R3--x--R--|"));
  Check(parsed.Events.Count==4&&parsed.Events[0].IsRest&&parsed.Events[3].IsRest,"Standalone written rests remain navigable instead of disappearing");
  Check(parsed.Events[1].Frets[0]==5&&!parsed.Events[1].IsRest&&parsed.Events[1].Description.Contains("release to fret 3"),"Existing release technique R after a fret keeps its meaning");
  Check(!parsed.Events[2].IsRest&&parsed.Events[2].Description.Contains("muted"),"Muted attacks remain distinct from silence");
  Check(parsed.Events[0].Description.Contains("duration not encoded")&&!parsed.Events[0].Description.Contains("string 1"),"A rest convention placed on row one does not become a fretted string or exact duration");
  var plan=GuitarPlayback.Plan(null,parsed,new[]{64,59,55,50,45,40},0,1,60,false);
  Check(plan.Positions.Count==4&&plan.Sounds.Count==1&&Math.Abs(plan.Sounds[0].Start-1)<.001,"A rest occupies a silent practice position and never produces a pitched note");
  var silence=TabParser.Parse(Tab("--R--|--R--|"));
  var silentPlan=GuitarPlayback.Plan(null,silence,new[]{64,59,55,50,45,40},0,1,60,false);
  Check(silence.Events.Count==2&&silence.MeasureCount==2&&silentPlan.Sounds.Count==0&&silentPlan.Duration>2,"An explicitly written all-rest excerpt retains both measures and can preview silence");
  string releaseText="Part: Original guitar\n\n"+Tab("--5r3--5br3--|");
  string releaseJson=new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new {
   summary="Synthetic release",coverage="All two source notes",coverage_status="complete",missing_ranges="",
   page_kind="music",source_notation="tablature",warnings="Synthetic local check",reading_text="Two notes with releases, not rests.",
   format="txt",content=releaseText
  });
  var releaseResult=InAppRemediation.Parse(releaseJson);
  var releaseTab=TabParser.Parse(releaseText);
  Check(releaseResult.CanApply&&releaseTab.Events.Count==2&&releaseTab.Events.All(e=>!e.IsRest&&e.Frets[0]==5&&e.Description.Contains("release to fret 3")),
   "Blank space after a part heading does not reject or lose valid5r3 and5br3 releases while guarding standalone lowercase rests");
  return 0;
 }catch(Exception e){Console.WriteLine("FAIL: "+e.GetBaseException().Message);return 1;}}
}
