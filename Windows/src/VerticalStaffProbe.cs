using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Windows.Forms;using AccessibleGuitarTabReader;
class VerticalStaffProbe {
 static BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object r,string n){return r.GetType().GetField(n,F).GetValue(r);}
 static object Call(object r,string n,params object[] a){return r.GetType().GetMethod(n,F).Invoke(r,a);}
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS: "+label);}
 static int[] CurrentGroup(object reader,StableScoreList list){var groups=(List<int>)Get(reader,"staticRowGroups");return Enumerable.Range(0,list.Items.Count).Where(i=>groups[i]==groups[list.SelectedIndex]).ToArray();}
 static PlaybackNote Note(int pitch,string staff){return new PlaybackNote{Midi=pitch,SourceStaff=staff,SourceVoice="1",Duration=1};}
 [STAThread]static int Main(){try{
  var chart=new BeatChart{Title="Vertical staff fixture",SelectedPartName="Piano",SourceInstrumentName="Piano"};
  var first=new BeatStep{Bar=1,Beat=1,PlaybackQuarter=0,SpokenText="Bar 1, beat 1"};first.PlaybackNotes.AddRange(new[]{Note(60,"1"),Note(64,"1"),Note(67,"1"),Note(48,"2"),Note(72,"1")});chart.Beats.Add(first);
  var next=new BeatStep{Bar=1,Beat=2,PlaybackQuarter=1,SpokenText="Bar 1, beat 2"};next.PlaybackNotes.Add(Note(74,"1"));chart.Beats.Add(next);
  var second=new BeatStep{Bar=2,Beat=1,PlaybackQuarter=2,SpokenText="Bar 2, beat 1"};second.PlaybackNotes.Add(Note(76,"1"));chart.Beats.Add(second);
  using(var r=ReaderProbeSetup.Create()){
   Call(r,"DisplayBeatChart",chart,Path.GetFullPath("vertical.musicxml"),false);r.Show();Application.DoEvents();
   var list=(StableScoreList)Get(r,"eventList");var rows=CurrentGroup(r,list).Select(i=>list.Items[i].ToString()).ToArray();
   Check(rows.All(x=>!x.Contains("Staff 1:")&&!x.Contains("Staff 2:")),"Vertical rows omit routine staff labels and retain separate pitches");
   Check(rows.Length==5&&rows[1].Contains("E4")&&rows[2].Contains("G4")&&!rows[1].Contains("Staff 1:")&&!rows[2].Contains("Staff 1:"),"Each pitch keeps its own row without repeated staff prefix");
   var identities=(List<string>)Get(r,"visibleScoreStaffs");Check(CurrentGroup(r,list).Select(i=>identities[i]).SequenceEqual(new[]{"1","1","1","2","1"}),"Every row retains its actual staff identity");
   for(int i=0;i<5;i++){list.SelectedIndex=i;Application.DoEvents();Check((int)Call(r,"SelectedGlobalIndex")==0,"Vertical note selection retains musical time at row "+i);}
   string text=(string)Call(r,"BuildExportText"),html=(string)Call(r,"BuildHeadingHtml");
   Check(text.Contains("Measure 1, beat 1")&&text.Contains("Measure 2, beat 1")&&!text.Contains("## Measure"),"Measure number shares the first beat line instead of a separate marker");
   Check(text.Contains("Beat 2; D5")&&!text.Contains("Beat 2; Staff 1"),"Export omits unchanged staff across consecutive attacks");
   Check(text.Contains("Measure 2, beat 1; E5")&&!text.Contains("Staff 1:"),"New measure retains location without routine staff numbers");
   Check(html.Contains("<h2>Measure 1, beat 1;")&&!html.Contains("<h2>Measure 1</h2>"),"HTML heading uses the same combined measure and beat line");
   Check(SavedReadingStore.Decode((string)Call(r,"BuildDescriptionText")).Chart.Beats[0].PlaybackNotes.Count==5,"Reopenable data retains every note");
  }return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}

