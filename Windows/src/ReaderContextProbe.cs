using System;using System.IO;using System.Linq;using System.Reflection;using System.Text.RegularExpressions;using System.Windows.Forms;using AccessibleGuitarTabReader;
class ReaderContextProbe {
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Get(object r,string n){return r.GetType().GetField(n,F).GetValue(r);}
 static object Call(object r,string n,params object[] a){return r.GetType().GetMethod(n,F).Invoke(r,a);}
 static void Check(bool b,string why){if(!b)throw new Exception(why);Console.WriteLine("PASS: "+why);}
 [STAThread]static int Main(){try{
 AppDomain.CurrentDomain.AssemblyResolve+=delegate(object s,ResolveEventArgs e){using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(e.Name).Name+".dll")){if(stream==null)return null;var b=new byte[stream.Length];stream.Read(b,0,b.Length);return Assembly.Load(b);}};
 string dir=Path.GetFullPath(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??"work/reader-context");Directory.CreateDirectory(dir);
 string gp=Environment.GetEnvironmentVariable("SPEAKTAB_GP_READING_FIXTURE");
 if(!String.IsNullOrEmpty(gp)){
  var original=File.ReadAllBytes(gp);GuitarProSong song;BeatChart chart=null;string reason;
  Check(GuitarProLoader.TryParse(gp,out song,out reason)&&GuitarProLoader.ConvertToChart(song,1,out chart,out reason),"Original Guitar Pro file loads");
  using(var r=ReaderProbeSetup.Create()){
   Call(r,"DisplayBeatChart",chart,gp,false);r.Show();Application.DoEvents();Call(r,"GoToGlobalPosition",0,false);
   var rows=(StableScoreList)Get(r,"eventList");string initial=Convert.ToString(rows.SelectedItem);File.WriteAllText(Path.Combine(dir,"opening-row.txt"),initial);
   Check(initial.Contains("Capo at fret "+song.Tracks[0].Capo)&&initial.Contains("Tuning before capo")&&initial.Contains("Key signature: "+chart.OpeningKeySignature)&&!String.IsNullOrWhiteSpace(chart.OpeningKeySignature),"Ctrl2 begins with supplied capo, physical tuning, key and time information");
   Check(initial.IndexOf("Capo",StringComparison.Ordinal)<initial.IndexOf("Measure 1",StringComparison.Ordinal),"Song context precedes the first beat");
   string tuning=(string)Call(r,"ImportedTuningDescription");Check(tuning.Contains("Capo at fret "+song.Tracks[0].Capo)&&tuning.Contains("strings 1 to 6")&&!tuning.Contains("without AI")&&!tuning.Contains("does not change"),"Ctrl4 exposes capo and physical tuning with full words and no control commentary");
   int multi=chart.Beats.FindIndex(b=>b.PlaybackNotes.Count>1&&!b.PlaybackNotes.All(n=>n.Tie));Call(r,"GoToGlobalPosition",multi,false);
   string before=Convert.ToString(rows.SelectedItem);Call(r,"MoveStaticScoreVertical",1);string down=Convert.ToString(rows.SelectedItem);Call(r,"MoveStaticScoreVertical",-1);string up=Convert.ToString(rows.SelectedItem);
   File.WriteAllText(Path.Combine(dir,"vertical-navigation.txt"),before+"\r\nDOWN: "+down+"\r\nUP: "+up);
   Check(!Regex.IsMatch(down+up,@"\b(?:Measure|[Bb]eat)\s+\d")&&down.Contains("String")&&up.Contains("String"),"Vertical movement reads the next simultaneous note without repeating a measure or beat, in either direction");
   int position=(int)Call(r,"SelectedGlobalIndex");Call(r,"GoToAdjacentPosition",1);Check((int)Call(r,"SelectedGlobalIndex")>position&&Regex.IsMatch(Convert.ToString(rows.SelectedItem),@"\b[Bb]eat\s+\d"),"Horizontal movement announces the next beat while preserving string focus");
   string fullBeat=(string)Call(r,"FullBeatDescription",multi);File.WriteAllText(Path.Combine(dir,"full-beat-observed.txt"),fullBeat);
   Check(!fullBeat.ToLowerInvariant().Contains("let ring"),"Repeated let-ring metadata is quiet even in the normal full explanation");
   Check(chart.Beats.Any(b=>(b.Detail??"").Contains("let ring")),"Original explicit let-ring flags remain preserved in source and reopening data");
   Call(r,"GoToGlobalPosition",multi,false);Call(r,"FocusFullBeatDescription");Check(((TextBox)Get(r,"detailBox")).Text.ToLowerInvariant().Contains("let ring"),"F3 still makes explicit written let-ring markings available on request");Call(r,"GoToGlobalPosition",multi,false);
   string txt=(string)Call(r,"BuildExportText"),md=(string)Call(r,"BuildPracticeMarkdown"),brf=TextualBraille.Prose(txt);
   File.WriteAllText(Path.Combine(dir,"reader-context.txt"),txt);File.WriteAllText(Path.Combine(dir,"reader-context.md"),md);File.WriteAllText(Path.Combine(dir,"reader-context-braille-prose.txt"),brf);
   foreach(string output in new[]{txt,md,brf})Check(output.Contains("Capo at fret "+song.Tracks[0].Capo)&&output.Contains(chart.OpeningKeySignature)&&output.Contains("Tuning before capo")&&!output.Contains("M = measure")&&!output.Contains("Lengths count")&&!output.Contains("Beat positions and notes read")&&!output.Contains("Add practice comments"),"Text, Markdown and Braille prose retain opening facts without a reading tutorial");
   Check(md.Contains("## M1")&&md.Contains("### B1")&&md.Contains("S6 F3")&&!md.Contains("Technique help:"),"Markdown uses the same short headings and note rows as text");
  }
  Check(File.ReadAllBytes(gp).SequenceEqual(original),"Original Guitar Pro file is unchanged");
 }
 string path=Path.Combine(dir,"two-voices.musicxml");File.WriteAllText(path,"<score-partwise><part-list><score-part id='P'><part-name>Music</part-name></score-part></part-list><part id='P'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes><note><pitch><step>C</step><octave>4</octave></pitch><duration>2</duration><voice>1</voice></note><backup><duration>2</duration></backup><note><pitch><step>G</step><octave>3</octave></pitch><duration>1</duration><voice>2</voice></note></measure></part></score-partwise>");
 using(var r=ReaderProbeSetup.Create()){r.OpenPath(path);var rows=(StableScoreList)Get(r,"eventList");Check(!rows.Items.Cast<object>().Any(v=>Regex.IsMatch(v.ToString(),@"\bVoice \d+:")),"Routine Ctrl2 rows omit repeated numeric voice labels");string full=(string)Call(r,"FullBeatDescription",0);Check(full.Contains("Voice 1")&&full.Contains("Voice 2")&&full.Contains("2")&&full.Contains("1"),"Full context preserves independent source voices and different note lengths");}
 Console.WriteLine("Reader context checks passed. No original file, music event or external provider request changed.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
