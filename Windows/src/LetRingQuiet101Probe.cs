using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class LetRingQuiet101Probe {
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Call(object r,string n,params object[] a){return r.GetType().GetMethod(n,F).Invoke(r,a);}
 static object Get(object r,string n){return r.GetType().GetField(n,F).GetValue(r);}
 static void Check(bool ok,string why){if(!ok)throw new Exception(why);Console.WriteLine("PASS: "+why);}
 static string Data(BeatChart c){return SavedReadingStore.Encode("",new SavedReadingData{Chart=c});}
 static void Inspect(BeatChart chart,string path){
  string before=Data(chart);int flags=chart.Beats.SelectMany(b=>b.PlaybackNotes).Count(n=>(n.SustainedTechniques??"").Contains("let ring"));
  using(var r=ReaderProbeSetup.Create()){
   Call(r,"DisplayBeatChart",chart,path,false);r.Show();Application.DoEvents();
   Check(chart.Beats.All(b=>!((string)Call(r,"ShortSourceInstructions",b)).ToLowerInvariant().Contains("let ring")),"All ordinary beat instructions omit generated let-ring announcements");
   var rows=(StableScoreList)Get(r,"eventList");
   for(int i=0;i<chart.Beats.Count;i++){
    Call(r,"GoToGlobalPosition",i,false);
    CheckQuiet(rows);
   }
   string text=(string)Call(r,"BuildExportText");Check(!text.ToLowerInvariant().Contains("let ring"),"Normal exported reading omits per-note let-ring flags");
   int marked=chart.Beats.FindIndex(b=>b.PlaybackNotes.Any(n=>(n.SustainedTechniques??"").Contains("let ring")));
   if(marked>=0){Call(r,"GoToGlobalPosition",marked,false);Call(r,"FocusFullBeatDescription");Check(((TextBox)Get(r,"detailBox")).Text.ToLowerInvariant().Contains("let ring"),"F3 retains the actual let-ring detail");Call(r,"GoToGlobalPosition",Math.Min(marked+1,chart.Beats.Count-1),false);CheckQuiet(rows);}
   var restored=SavedReadingStore.Decode((string)Call(r,"BuildDescriptionText"));
   Check(restored.Chart.Beats.SelectMany(b=>b.PlaybackNotes).Count(n=>(n.SustainedTechniques??"").Contains("let ring"))==flags,"Saved and reopened reading preserves every let-ring flag");
   Check(Data(chart)==before,"Reading and export leave all notes, timing, playback and source data unchanged");
  }
 }
 static void CheckQuiet(StableScoreList rows){if(rows.Items.Cast<object>().Any(x=>Convert.ToString(x).ToLowerInvariant().Contains("let ring")))throw new Exception("Generated let ring remains in ordinary native rows");}
 [STAThread]static int Main(){try{
  string path=Environment.GetEnvironmentVariable("SPEAKTAB_DONNA_FIXTURE");
  if(!String.IsNullOrEmpty(path)){byte[] original=File.ReadAllBytes(path);GuitarProSong song;string why;Check(GuitarProLoader.TryParse(path,out song,out why),"Donna Donna original imports");foreach(var t in song.Tracks){BeatChart c;Check(GuitarProLoader.ConvertToChart(song,t.Number,out c,out why),"Part imports: "+t.Name);Inspect(c,path);}Check(File.ReadAllBytes(path).SequenceEqual(original),"Original score remains byte-identical");}
  var chart=new BeatChart();for(int i=0;i<8;i++){var b=new BeatStep{Bar=i/4+1,Beat=i%4+1,PlaybackQuarter=i,Frets=new[]{-1,-1,-1,-1,-1,-1}};b.PlaybackNotes.Add(new PlaybackNote{StringIndex=i%6,Duration=.5,SustainedTechniques=i==4?"":"let ring",SourceVoice="1",SourceStaff="1"});chart.Beats.Add(b);}foreach(var b in chart.Beats){var n=b.PlaybackNotes[0];b.Frets[n.StringIndex]=0;b.SpokenText="string "+(n.StringIndex+1)+" open";b.Detail=String.IsNullOrEmpty(n.SustainedTechniques)?"":"Additional written techniques: string "+(n.StringIndex+1)+": let ring.";}Inspect(chart,"synthetic.gp");
  chart=new BeatChart();chart.Beats.Add(new BeatStep{Bar=1,Beat=1,WrittenSourceNotes="Author instruction: let ring gently."});
  using(var r=ReaderProbeSetup.Create()){Call(r,"DisplayBeatChart",chart,"written.gp",false);Check(((string)Call(r,"ShortSourceInstructions",chart.Beats[0])).Contains("let ring gently"),"Explicit author-written words remain verbatim");}
  Console.WriteLine("Let-ring regression checks passed");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
