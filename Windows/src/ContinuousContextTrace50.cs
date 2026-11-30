using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class ContinuousContextTrace50 {
 static BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Call(object r,string n,params object[] a){return r.GetType().GetMethod(n,F).Invoke(r,a);}
 static object Get(object r,string n){return r.GetType().GetField(n,F).GetValue(r);}
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS: "+label);}
 static BeatChart Chart(){var c=new BeatChart{Title="Continuous context fixture",SelectedPartName="Piano",SourceInstrumentName="Piano"};for(int i=0;i<4;i++){var b=new BeatStep{Bar=i==3?2:1,Beat=i==3?1:i+1,PlaybackQuarter=i,SpokenText="Bar "+(i==3?2:1)+", beat "+(i==3?1:i+1)};b.PlaybackNotes.Add(new PlaybackNote{Midi=60+i,Duration=1,SourceStaff="1",SourceVoice="1"});if(i==0)b.PlaybackNotes.Add(new PlaybackNote{Midi=48,Duration=3,SourceStaff="2",SourceVoice="5"});c.Beats.Add(b);}return c;}
 [STAThread]static int Main(){try{using(var r=ReaderProbeSetup.Create()){
  var chart=Chart();Call(r,"DisplayBeatChart",chart,Path.GetFullPath("continuous.musicxml"),false);r.Show();Application.DoEvents();
  var list=(StableScoreList)Get(r,"eventList");string first=list.Items[0].ToString();Check(first.StartsWith("Measure 1, beat 1")&&list.Items.Cast<object>().Any(x=>x.ToString().Contains("Staff 2:")),"Entering measure introduces its number and both supplied staves");
  string two=(string)Call(r,"HandleVoiceCommand","next beat");
  Check(two.StartsWith("Beat 2.")&&!two.Contains("Measure 1")&&!two.Contains("Staff 1")&&two.Contains("C sharp4"),"Spoken next beat uses only beat and new note, without repeated measure or staff");
  Check(Convert.ToString(list.SelectedItem).StartsWith("Beat 2.")&&!Convert.ToString(list.SelectedItem).Contains("Staff 1"),"Native selected note and speech use the same continuing context");
  Console.WriteLine("VOICE="+two.Replace("\r\n"," | "));Console.WriteLine("DETAIL="+((TextBox)Get(r,"detailBox")).Text.Replace("\r\n"," | "));Console.WriteLine("READ="+((string)Call(r,"HandleVoiceCommand","read details")).Replace("\r\n"," | "));Check(((TextBox)Get(r,"detailBox")).Text==two&&(string)Call(r,"HandleVoiceCommand","read details")==two,"Details and free spoken reading use the same concise current text");
  string three=(string)Call(r,"HandleVoiceCommand","next beat");Check(three.StartsWith("Beat 3.")&&!three.Contains("Measure 1")&&!three.Contains("Staff 1")&&three.Contains("D4"),"Continuing same staff remains quiet at third beat");
  string next=(string)Call(r,"HandleVoiceCommand","next beat");Check(next.StartsWith("Measure 2, beat 1.")&&next.Contains("Staff 1:"),"Crossing measure boundary restores measure and staff context");
  string back=(string)Call(r,"HandleVoiceCommand","previous beat");Check(back.StartsWith("Measure 1, beat 3.")&&back.Contains("Staff 1:"),"Entering a measure backwards also restores its context");
  string location=(string)Call(r,"HandleVoiceCommand","where am i");Check(location.StartsWith("Measure 1"),"Explicit where-am-I still identifies the full location");
  Call(r,"DisplayBeatChart",Chart(),Path.GetFullPath("other.musicxml"),false);Check(list.Items[0].ToString().StartsWith("Measure 1, beat 1")&&list.Items[0].ToString().Contains("Staff 1:"),"Opening another reading resets context even at same measure number");
  Check(chart.Beats.Count==4&&chart.Beats[0].PlaybackNotes.Count==2&&chart.Beats[0].PlaybackNotes[1].Duration==3,"Reading context leaves supplied notes and held duration intact");
 }return 0;}catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}

