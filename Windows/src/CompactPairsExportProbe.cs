using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class CompactPairsExportProbe{
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;static object Call(object r,string n,params object[] a){return r.GetType().GetMethod(n,F).Invoke(r,a);}static object Get(object r,string n){return r.GetType().GetField(n,F).GetValue(r);}static void Check(bool ok,string s){if(!ok)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 [STAThread]static int Main(){try{
 foreach(string instrument in new[]{"Guitar","Bass","Mandolin","Ukulele"})using(var r=ReaderProbeSetup.Create()){
 var c=new BeatChart{Title=instrument+" supplied frets",SelectedPartName=instrument,SourceInstrumentName=instrument};int last=instrument=="Guitar"?4:3;
 for(int i=0;i<2;i++){var b=new BeatStep{Bar=1,Beat=i+1,PlaybackQuarter=i,SpokenText="Bar 1, beat "+(i+1)};b.Frets[0]=i+2;b.Frets[last]=0;b.PlaybackNotes.Add(new PlaybackNote{Midi=66+i,Duration=1,StringIndex=0});b.PlaybackNotes.Add(new PlaybackNote{Midi=45,Duration=1,StringIndex=last});c.Beats.Add(b);}
 Call(r,"DisplayBeatChart",c,Path.GetFullPath(instrument+".musicxml"),false);r.Show();Application.DoEvents();string normal=(string)Call(r,"FormatPracticePosition",0);
 var practice=r.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(x=>x.Text.Replace("&","")=="Practice");var toggle=practice.DropDownItems.OfType<ToolStripMenuItem>().Single(x=>x.Text.Replace("&","").StartsWith("Compact string-fret pairs"));toggle.PerformClick();Application.DoEvents();
 Check((bool)Get(r,"compactReading"),instrument+": real menu enables compact pairs");
 string pair=(last+1)+"-0",text=(string)Call(r,"BuildExportText");string[] lines=text.Replace("\r","").Split('\n');Check(text.Contains("## M1")&&text.IndexOf("B1",StringComparison.Ordinal)<text.IndexOf(pair,StringComparison.Ordinal)&&text.IndexOf(pair,StringComparison.Ordinal)<text.IndexOf("B2",StringComparison.Ordinal)&&text.IndexOf("1-3",StringComparison.Ordinal)>text.IndexOf("B2",StringComparison.Ordinal),instrument+": simultaneous pairs stay on their beat lines");
 var list=(StableScoreList)Get(r,"eventList");Check(list.Items.Cast<object>().Any(x=>x.ToString().Contains(pair)),instrument+": native reader supports compact pair");
 string saved=(string)Call(r,"BuildDescriptionText");Check(saved.Contains(pair)&&SavedReadingStore.Decode(saved).Chart.Beats[0].Frets[last]==0,instrument+": saved concise description retains supplied frets");
 var positions=new[]{new PracticeExchangePosition{Index=0,Measure=1,Beat="Beat 1",Text=(string)Call(r,"FormatPracticePosition",0)}};Check(PracticeExchangeDocument.Markdown(new string('A',64),instrument,positions).Contains(pair)&&PracticeExchangeDocument.Html(instrument,positions).Contains(pair),instrument+": Markdown and HTML retain pairs");
 toggle.PerformClick();Application.DoEvents();Check(!(bool)Get(r,"compactReading")&&normal==(string)Call(r,"FormatPracticePosition",0),instrument+": disabling pairs restores original reader exactly");
 }
 using(var r=ReaderProbeSetup.Create()){var c=new BeatChart{Title="Staff only",SourceInstrumentName="Violin",SelectedPartName="Violin"};var b=new BeatStep{Bar=1,Beat=1,SpokenText="Bar 1, beat 1"};b.PlaybackNotes.Add(new PlaybackNote{Midi=61,Duration=1});c.Beats.Add(b);Call(r,"DisplayBeatChart",c,Path.GetFullPath("violin.musicxml"),false);string before=(string)Call(r,"BuildExportText");Call(r,"SetReadingStyle",false,true);Check(before==(string)Call(r,"BuildExportText"),"Staff-only violin retains pitch names and one-line export in compact mode");}
 return 0;}catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}


