using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class CompactExportProbe {
 static BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Call(object r,string n,params object[] a){return r.GetType().GetMethod(n,F).Invoke(r,a);}
 static void Check(bool ok,string s){if(!ok)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 [STAThread]static int Main(){try{
 Check(PracticeExchangeDocument.CompactBeat("Beat 2\r\nNote:\r\nString 3, fret 6\r\nSounding C sharp 4")=="Beat 2; Note: String 3, fret 6; Sounding C sharp 4","Label stays with note, string, fret and pitch on one line");
 foreach(string instrument in new[]{"Guitar","Piano","Violin","Harp","Drums"}){
 var c=new BeatChart{Title="Compact "+instrument,SelectedPartName=instrument,SourceInstrumentName=instrument};
 for(int i=0;i<2;i++){var b=new BeatStep{Bar=1,Beat=i+1,PlaybackQuarter=i,SpokenText="Bar 1, beat "+(i+1),LyricText="Complete lyric phrase "+i,LyricIsVocal=true};b.PlaybackNotes.Add(new PlaybackNote{Midi=61+i,Duration=1,SourceStaff="1",SourceVoice="1",IsPercussion=instrument=="Drums",UnpitchedName=instrument=="Drums"?"Snare drum":""});if(instrument=="Guitar"){b.Frets=new[]{-1,-1,6+i,-1,-1,-1};b.PlaybackNotes[0].StringIndex=2;}c.Beats.Add(b);}
 using(var r=ReaderProbeSetup.Create()){
 Call(r,"DisplayBeatChart",c,Path.GetFullPath("compact.musicxml"),false);r.Show();Application.DoEvents();
 string before=(string)Call(r,"FormatPracticePosition",0),saved=(string)Call(r,"BuildDescriptionText");
 string text=(string)Call(r,"BuildExportText");File.WriteAllText(Path.GetFullPath("work/compact-"+instrument+".txt"),text);
 var beats=text.Replace("\r","").Split('\n').Where(x=>x.StartsWith("Measure 1,")||x.StartsWith("Beat 2")).ToArray();
 Check(beats.Length==2&&beats[0].Contains("Complete lyric phrase 0")&&beats[1].Contains("Complete lyric phrase 1"),instrument+": exactly one line per beat with full lyrics");
 Check(before==(string)Call(r,"FormatPracticePosition",0)&&saved==(string)Call(r,"BuildDescriptionText"),instrument+": reader and saved reading remain byte identical after export");
 Check(before.Contains("\n"),instrument+": reader retains vertical layout");
 if(instrument=="Drums")Check(beats[0].Contains("Snare drum"),"Percussion name retained");
 }
 }
 var positions=new[]{new PracticeExchangePosition{Index=0,Measure=1,Beat="Beat 1",Text="Note:\nString 3, fret 6\nSounding C sharp 4",Note="My practice comment"}};
 string id=new string('A',64),md=PracticeExchangeDocument.Markdown(id,"Title",positions),html=PracticeExchangeDocument.Html("Title",positions);
 Check(md.Contains("Note: String 3, fret 6; Sounding C sharp 4")&&html.Contains("Note: String 3, fret 6; Sounding C sharp 4"),"Markdown and HTML compact note details");
 Check(PracticeExchangeDocument.ParseNotes(md,id,1)[0]=="My practice comment","Markdown practice notes still round trip");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
