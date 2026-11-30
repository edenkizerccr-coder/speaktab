using System;using System.IO;using System.Linq;using System.Reflection;using System.Threading;using System.Windows.Forms;using AccessibleGuitarTabReader;
class FullBeatContextProbe {
 static BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object r,string n){return r.GetType().GetField(n,F).GetValue(r);}
 static void Set(object r,string n,object v){r.GetType().GetField(n,F).SetValue(r,v);}
 static object Call(object r,string n,params object[] a){return r.GetType().GetMethod(n,F).Invoke(r,a);}
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static string Note(string p,int o,int d,string staff,string tie,string marks){return "<note><pitch><step>"+p+"</step><octave>"+o+"</octave></pitch><duration>"+d+"</duration><voice>"+staff+"</voice><staff>"+staff+"</staff>"+(tie.Length==0?"":"<tie type='"+tie+"'/>")+marks+"</note>";}
 [STAThread]static int Main(){try {
  string dir=Path.GetFullPath("work/full-beat-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);string path=Path.Combine(dir,"original.musicxml");
  string xml="<score-partwise><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time><staves>3</staves></attributes>"+Note("C",5,2,"1","start","")+Note("C",5,2,"1","stop","")+"<backup><duration>4</duration></backup><forward><duration>1</duration></forward>"+Note("G",2,1,"2","","<notations><ornaments><turn/></ornaments></notations><lyric><text>Supplied lyric</text></lyric>")+"<note><rest/><duration>1</duration><voice>2</voice><staff>2</staff></note>"+Note("A",2,1,"2","","")+"<backup><duration>4</duration></backup><note><rest/><duration>4</duration><voice>3</voice><staff>3</staff></note></measure><measure number='2'>"+Note("C",5,1,"1","","")+"</measure></part></score-partwise>";
  File.WriteAllText(path,xml);
  using(var r=ReaderProbeSetup.Create()) {
   Set(r,"practiceStorageOverride",dir);Set(r,"showStaffAndVoiceLabels",false);r.OpenPath(path);var clock=System.Diagnostics.Stopwatch.StartNew();while((bool)Get(r,"loadingFile")){if(clock.ElapsedMilliseconds>15000)throw new Exception("Import timeout");Application.DoEvents();Thread.Sleep(5);}
   var chart=(BeatChart)Get(r,"beatChart");var list=(StableScoreList)Get(r,"eventList");chart.Beats[0].ChordName="C";chart.Beats[1].ChordName="";
   Call(r,"GoToGlobalPosition",1,false);string quiet=(string)Call(r,"CurrentReaderPosition",1);Check(!quiet.Contains("C5")&&!list.SelectedItem.ToString().Contains("C5"),"Ordinary navigation stays quiet about previously held pitch");
   string full=(string)Call(r,"FullBeatDescription",1);Check(full.Contains("G2")&&full.Contains("C5")&&full.Contains("Still in progress")&&full.Contains("4 beats total"),"Full view includes new attack and complete continuing tied hold at the same position");
   Check(!full.Contains("Staff 3")&&full.Contains("written rest continuing"),"Full view retains continuing rests with staff labels hidden by default");
   Set(r,"showStaffAndVoiceLabels",true);
   Check(((string)Call(r,"FullBeatDescription",1)).Contains("Staff 3: written rest continuing"),"Opted-in full view identifies the staff of the continuing rest");
   Set(r,"showStaffAndVoiceLabels",false);
   Check(full.Contains("Supplied lyric")&&full.Contains("turn"),"Full view preserves supplied lyrics and ornament marks");
   Check(full.Contains("Last written chord: C")&&!full.Contains("beats remaining"),"Full view reminds of last supplied chord without countdown wording or inferred harmony");
   Set(r,"conciseReading",true);Set(r,"compactReading",false);Call(r,"FocusCurrentExplanation");Check(!((TextBox)Get(r,"detailBox")).Text.Contains("C5"),"Concise current details omit ongoing context");
   Call(r,"FocusFullBeatDescription");Check(((TextBox)Get(r,"detailBox")).Text.Contains("C5")&&(bool)Get(r,"conciseReading"),"F3 supplies full context without changing the chosen concise mode");
   Set(r,"conciseReading",false);Call(r,"FocusCurrentExplanation");Check(((TextBox)Get(r,"detailBox")).Text.Contains("C5"),"Ctrl3 in full mode collects the whole current-position context");
   Call(r,"GoToGlobalPosition",1,false);Call(r,"OnExplanationEntered",r,EventArgs.Empty);Check(((TextBox)Get(r,"detailBox")).Text.Contains("C5"),"Entering details by Tab also gives full current-position context in full mode");
   string tie=(string)Call(r,"FullBeatDescription",2);Check(tie.Contains(", tied."),"Full view identifies a written tied continuation separately from a new attack");
   chart.TimingIsInferred=true;string uncertain=(string)Call(r,"FullBeatDescription",1);Check(!uncertain.Contains("C5")&&uncertain.Contains("Timing is unverified"),"Uncertain timing never invents ongoing note durations");chart.TimingIsInferred=false;
   string later=(string)Call(r,"FullBeatDescription",4);Check(!later.Contains("Still in progress")&&later.Contains("C5"),"Later true reattack is not described as an expired hold");
   Check(chart.Beats[0].PlaybackNotes[0].Duration==2&&chart.Beats[2].PlaybackNotes.Any(n=>n.Tie)&&File.ReadAllText(path)==xml,"Full context does not modify source durations, ties or original XML");
  }
  return 0;
 }catch(Exception e){Console.WriteLine("FAIL: "+e.GetBaseException().Message);return 1;}}
}


