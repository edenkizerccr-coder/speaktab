using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Windows.Forms;using AccessibleGuitarTabReader;
class QuietTie102Probe {
 static int checks;static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;static object Get(object r,string n){return r.GetType().GetField(n,F).GetValue(r);}static object Call(object r,string n,params object[] a){return r.GetType().GetMethod(n,F).Invoke(r,a);}static void Check(bool ok,string text){if(!ok)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
 static void Inspect(BeatChart chart,string path,bool synthetic){string before=SavedReadingStore.Encode("",new SavedReadingData{Chart=chart});
  using(var r=ReaderProbeSetup.Create()){
   Call(r,"DisplayBeatChart",chart,path,false);var rows=(StableScoreList)Get(r,"eventList");var visible=(List<int>)Get(r,"visiblePositionIndexes");
   Check(rows.Items.Cast<object>().All(x=>!x.ToString().ToLowerInvariant().Contains("do not play again")&&!x.ToString().ToLowerInvariant().Contains("hold string")),"Main native rows never fall back to verbose hold instructions");
   var tied=Enumerable.Range(0,chart.Beats.Count).Where(i=>!(bool)Call(r,"PositionHasNewAttack",i)).ToArray();Check(tied.Length>0,"Fixture contains actual linked tied continuations");
   int quiet=0;foreach(int i in tied){if((bool)Call(r,"IsQuietTiePosition",i)){Check(!visible.Contains(i),"No main-reading entry for tied-only position "+i);quiet++;}}
   Check(quiet>0,"At least one tied-only continuation is omitted from ordinary navigation");
   string exported=(string)Call(r,"BuildExportText");Check(!exported.ToLowerInvariant().Contains("do not play again")&&!exported.ToLowerInvariant().Contains("hold string"),"Normal exported reading keeps tied continuations quiet");
   int full=tied.First(i=>(bool)Call(r,"IsQuietTiePosition",i));Check(((string)Call(r,"FullBeatDescription",full)).ToLowerInvariant().Contains("tied"),"Explicit full details retain tie evidence without adding main-reading entries");
   if(synthetic){Check(rows.Items.Cast<object>().Any(x=>x.ToString().Contains("measured length: 1 quarter-note beat")&&x.ToString().Contains("Tied")),"Original attack keeps its written quarter value and tied marking");Check(visible.Contains(2),"A new note simultaneous with a tied note remains in the main reading");}
   Check(before==SavedReadingStore.Encode("",new SavedReadingData{Chart=chart}),"Presentation leaves all notes, ties, timing and source wording unchanged");
  }
 }
 [STAThread]static int Main(){try{
  var c=new BeatChart{SourceStringCount=6};for(int i=0;i<3;i++){var b=new BeatStep{Bar=1,Beat=i+1,PlaybackQuarter=i,Frets=new[]{0,-1,-1,-1,-1,-1},NotationContext="key signature C; last written dynamic mf",SpokenText=i==0?"Bar 1, beat 1: string 1 fret 0":"Bar 1, beat "+(i+1)+": Hold string 1 fret 0, tied from previous note; do not play again.",Detail="Tied continuation evidence",WrittenSourceNotes=i>0?"Page 1: parenthesized TAB is a tied continuation; do not play again.":""};b.PlaybackNotes.Add(new PlaybackNote{Midi=64,StringIndex=0,Fret=0,SourceStaff="1",SourceVoice="1",Duration=1,Tie=i>0,TieStart=i<2});if(i==2){b.Frets[1]=3;b.PlaybackNotes.Add(new PlaybackNote{Midi=62,StringIndex=1,Fret=3,SourceStaff="1",SourceVoice="1",Duration=1});}c.Beats.Add(b);}Inspect(c,"synthetic.musicxml",true);
  string path=Environment.GetEnvironmentVariable("SPEAKTAB_CURRENT_TIE_INPUT");if(!String.IsNullOrEmpty(path)){byte[] before=File.ReadAllBytes(path);BeatChart actual;string why;Check(MusicXmlLoader.TryImport(path,out actual,out why),"Current Here You Come Again repaired file imports");Inspect(actual,path,false);Check(before.SequenceEqual(File.ReadAllBytes(path)),"Original current reading remains byte-identical");}
  Console.WriteLine(checks+" quiet-tie regression checks passed");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
