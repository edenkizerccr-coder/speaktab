using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using AlphaTab.Model;using AccessibleGuitarTabReader;
class StrummingProbe {
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}
 static object Call(object o,string n,params object[] a){return o.GetType().GetMethod(n,F).Invoke(o,a);}
 static void Set(object o,string n,object v){o.GetType().GetField(n,F).SetValue(o,v);}
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static GuitarProBeat Convert(Beat b){return new GuitarProBeat{WrittenStroke=(string)typeof(GuitarProLoader).GetMethod("WrittenStrokeDescription",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{b})};}
 static Beat Mark(PickStroke p,BrushType brush){var b=new Beat{PickStroke=p,BrushType=brush};b.Notes.Add(new Note{String=6,Fret=0});return b;}
 static System.Collections.Generic.IEnumerable<Control> Controls(Control c){foreach(Control k in c.Controls){yield return k;foreach(var n in Controls(k))yield return n;}}
 [STAThread]static int Main(){try {
  Check(Convert(Mark(PickStroke.Down,BrushType.None)).WrittenStroke=="Downstroke","Explicit downstroke imported");
  Check(Convert(Mark(PickStroke.Up,BrushType.None)).WrittenStroke=="Upstroke","Explicit upstroke imported");
  foreach(var pair in new[]{Tuple.Create(BrushType.BrushDown,"Downward brush"),Tuple.Create(BrushType.BrushUp,"Upward brush"),Tuple.Create(BrushType.ArpeggioDown,"Downward arpeggio"),Tuple.Create(BrushType.ArpeggioUp,"Upward arpeggio")})Check(Convert(Mark(PickStroke.None,pair.Item1)).WrittenStroke==pair.Item2,"Explicit "+pair.Item2+" imported");
  Check(Convert(Mark(PickStroke.None,BrushType.None)).WrittenStroke=="","Unmarked beat gets no inferred stroke");
  Check(Convert(new Beat{PickStroke=PickStroke.Down}).WrittenStroke=="","Empty/rest beat gets no played strum");
  string configured=Environment.GetEnvironmentVariable("SPEAKTAB_STRUMMING_FIXTURE_DIR");
  if(String.IsNullOrWhiteSpace(configured)){Console.WriteLine("In-memory written-stroke checks complete; optional external lesson corpus was not requested.");return 0;}
  string root=Path.GetFullPath(configured);BeatChart first=null;string firstPath=null;int marks=0;
  foreach(string path in Directory.GetFiles(root,"*.gp")){
   GuitarProSong song;BeatChart chart;string reason;
   Check(GuitarProLoader.TryParse(path,out song,out reason)&&GuitarProLoader.TryParseChart(path,0,out chart,out reason),"Original lesson imports: "+Path.GetFileName(path));
   // C# definite assignment cannot follow the assertion above.
   GuitarProLoader.TryParseChart(path,0,out chart,out reason);
   int count=chart.Beats.Count(b=>b.WrittenStroke.Length>0);marks+=count;Check(count>0&&chart.Beats.Any(b=>b.WrittenStroke.Length==0),"Real file retains marked and unmarked positions");
   Check(chart.Beats.Where(b=>b.WrittenStroke.Length>0).All(b=>b.Detail.Contains(b.WrittenStroke)&&b.SpokenText.Contains(b.WrittenStroke)),"Directions reach source and detail");
   var reopened=SavedReadingStore.Decode(SavedReadingStore.Encode("Demo",new SavedReadingData{Chart=chart,SourceText=chart.SourceText})).Chart;
   Check(reopened.Beats.Select(b=>b.WrittenStroke).SequenceEqual(chart.Beats.Select(b=>b.WrittenStroke)),"Save/reopen preserves exact stroke positions");
   if(first==null){first=chart;firstPath=path;}
  }
  Check(marks>8,"Real lesson marks tested beyond synthetic fixtures");
  using(var reader=ReaderProbeSetup.Create()){
   Set(Get(reader,"mainChat"),"loading",true);reader.ShowInTaskbar=false;reader.Opacity=0;reader.Show();Application.DoEvents();Call(reader,"DisplayBeatChart",first,firstPath,false);
   int marked=first.Beats.FindIndex(b=>b.WrittenStroke.Length>0),plain=first.Beats.FindIndex(b=>b.WrittenStroke.Length==0);Check(marked>=0&&plain>=0,"Real marked position and unmarked rest available");
   foreach(bool compact in new[]{false,true})foreach(bool concise in new[]{false,true}){
    Set(reader,"compactReading",compact);Set(reader,"conciseReading",concise);Call(reader,"InvalidateStaticScoreRows");Call(reader,"GoToGlobalPosition",marked,true);Application.DoEvents();var list=(StableScoreList)Get(reader,"eventList");
    Check(list.SelectedItem.ToString().Contains(first.Beats[marked].WrittenStroke),"Selected native row includes stroke: compact="+compact+", concise="+concise);
    Check(((string)Call(reader,"FullBeatDescription",marked)).Contains(first.Beats[marked].WrittenStroke),"F3 includes supplied stroke");
    Call(reader,"GoToGlobalPosition",plain,true);Check(!list.SelectedItem.ToString().Contains("Written stroke"),"Unmarked position does not inherit direction");
   }reader.Close();
  }
  using(var form=new WrittenPatternsForm(first.SourceText,first)){var list=Controls(form).OfType<ListBox>().Single();Check(list.Items.Cast<object>().Any(x=>x.ToString().Contains("Written stroke:")),"Written patterns view exposes structured strokes");}
  Check(WrittenPatterns.Read("C G Am F").Count==0,"Chord names alone remain no pattern");Console.WriteLine("Strumming checks passed; no network, microphone or private score used.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}

