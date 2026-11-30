using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class AttackDescriptionsProbe {
 static BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Call(object r,string n,params object[] a){return r.GetType().GetMethod(n,F).Invoke(r,a);}
 static object Get(object r,string n){return r.GetType().GetField(n,F).GetValue(r);}
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS: "+label);}
 [STAThread]static int Main(){try{
  Check(StaffNotation.NumericBeatLabel("beat 1 e")=="beat 1.25"&&StaffNotation.NumericBeatLabel("beat 1 and")=="beat 1.5"&&StaffNotation.NumericBeatLabel("beat 1 a")=="beat 1.75","Beat word and exact decimal subdivisions retained");
  string dir=Path.GetFullPath("work/attack-descriptions-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
  foreach(string instrument in new[]{"Piano","Violin","Acoustic Guitar"}){
   bool guitar=instrument.Contains("Guitar");string technical=guitar?"<technical><string>1</string><fret>0</fret></technical>":"";
   string[] ties={"start","stop",""};string notes="";
   for(int i=0;i<3;i++)notes+="<note><pitch><step>E</step><octave>4</octave></pitch><duration>"+(i==0?1:i==1?3:2)+"</duration><voice>1</voice><staff>1</staff>"+(ties[i]==""?"":"<tie type='"+ties[i]+"'/>")+"<notations>"+technical+(ties[i]==""?"":"<tied type='"+ties[i]+"'/>")+"</notations></note>";
   string xml="<score-partwise><part-list><score-part id='P1'><part-name>"+instrument+"</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>4</divisions><time><beats>4</beats><beat-type>4</beat-type></time><clef><sign>G</sign><line>2</line></clef></attributes>"+notes+"</measure></part></score-partwise>";
   string file=Path.Combine(dir,instrument+".musicxml");File.WriteAllText(file,xml);
   using(var r=ReaderProbeSetup.Create()){
    r.OpenPath(file);Application.DoEvents();var chart=(BeatChart)Get(r,"beatChart");
    string first=(string)Call(r,"FormatPracticePosition",0),hold=(string)Call(r,"FormatPracticePosition",1),next=(string)Call(r,"FormatPracticePosition",2),export=(string)Call(r,"BuildExportText");
    File.WriteAllText(Path.Combine(dir,instrument+"-observed.txt"),first+"\r\n"+hold+"\r\n"+next);Check(first.Contains("1 beat")&&first.Contains("tied"),instrument+": complete tied sounding duration at attack");
    Check(!hold.Contains("beat 1.25"),instrument+": no beat announcement for tie-only continuation");
    Check(next.Contains("beat 2"),instrument+": same-pitch fresh attack has its new beat");
    Call(r,"GoToGlobalPosition",0,false);Call(r,"GoToAdjacentPosition",1);Check((int)Call(r,"SelectedGlobalIndex")==2,instrument+": forward movement skips unchanged tie continuation");
    Call(r,"GoToAdjacentPosition",-1);Check((int)Call(r,"SelectedGlobalIndex")==0,instrument+": reverse movement returns to actual attack");
    Check(!first.Contains("Treble staff")&&!first.Contains("Bass staff"),instrument+": routine staff labels stay short");
    Check(!export.Contains("B1.25")&&export.Contains("B2"),instrument+": export follows attack labels");
    var data=SavedReadingStore.Decode((string)Call(r,"BuildDescriptionText"));
    Check(chart.Beats.Count==data.Chart.Beats.Count&&chart.Beats.SelectMany(b=>b.PlaybackNotes).Sum(n=>n.Duration)==data.Chart.Beats.SelectMany(b=>b.PlaybackNotes).Sum(n=>n.Duration)&&data.Chart.Beats[1].PlaybackNotes[0].Tie,instrument+": written durations and ties remain intact in saved data");
   }
   Check(File.ReadAllText(file)==xml,instrument+": source unchanged");
  }return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}


