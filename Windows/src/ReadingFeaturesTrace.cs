using System;using System.IO;using System.Linq;using System.Reflection;using System.Runtime.InteropServices;using System.Xml;using System.Windows.Forms;using AccessibleGuitarTabReader;
class ReadingFeaturesTrace {
 [DllImport("user32.dll")]static extern bool PostMessage(IntPtr handle,uint message,IntPtr wParam,IntPtr lParam);
 static BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object o,string n){return o.GetType().GetField(n,flags).GetValue(o);}
 static void Set(object o,string n,object v){o.GetType().GetField(n,flags).SetValue(o,v);}
 static object Call(object o,string n,params object[] a){return o.GetType().GetMethod(n,flags).Invoke(o,a);}
 static void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine("PASS: "+n);}
 [STAThread]static int Main(){try{
 string folder=Path.GetFullPath("work/reading-check-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
 string path=Path.Combine(folder,"four-measures.txt");File.WriteAllText(path,"Practice\nAuthor warning: possible tab error; let ring.\ne|--0h2--|--1--|--2--|--3--|\nB|--0---|--1--|--2--|--3--|\nG|------|-----|-----|-----|\nD|------|-----|-----|-----|\nA|------|-----|-----|-----|\nE|------|-----|-----|-----|\nWritten instruction: repeat softly <keep this>.");
 using(var r=ReaderProbeSetup.Create()){
 Set(r,"practiceStorageOverride",folder);Set(r,"conciseReading",false);Set(r,"compactReading",false);r.OpenPath(path);var tab=(TabDocument)Get(r,"document");Check(tab.MeasureCount==4,"Four-measure fixture retained");
 r.Show();var positions=(StableScoreList)Get(r,"eventList");positions.Focus();Application.DoEvents();Check(positions.Focused,"Native position list receives keyboard focus");
 int previous=(int)Call(r,"SelectedGlobalIndex"),crossed=0;string previousAnnouncement=positions.SelectedItem.ToString();
 for(int i=1;i<tab.Events.Count;i++){
  int measureBefore=(int)Get(r,"selectedMeasureIndex");
  PostMessage(positions.Handle,0x100,new IntPtr((int)Keys.Right),IntPtr.Zero);
  PostMessage(positions.Handle,0x101,new IntPtr((int)Keys.Right),IntPtr.Zero);
  Application.DoEvents();
  int next=(int)Call(r,"SelectedGlobalIndex");
  string announcement=positions.SelectedItem.ToString();
  Console.WriteLine("TRACE step="+i+" previous="+previous+" next="+next+" focused="+positions.Focused+" previousBar="+tab.Events[previous].Measure+" nextBar="+tab.Events[Math.Max(0,next)].Measure+" label="+announcement);Check(next==previous+1&&positions.Focused&&announcement!=previousAnnouncement&&(tab.Events[next].Measure==tab.Events[previous].Measure?announcement.StartsWith("Beat ",StringComparison.Ordinal):announcement.StartsWith("Measure "+tab.Events[next].Measure+", ",StringComparison.Ordinal)),"Right Arrow advances and announces the new score position at step "+i);
  if((int)Get(r,"selectedMeasureIndex")>measureBefore)crossed++;
  previous=next;previousAnnouncement=announcement;
 }
 Check(crossed==3&&(int)Get(r,"selectedMeasureIndex")==3&&previous==tab.Events.Count-1,"Right Arrow crosses all three measure boundaries without losing focus");
 PostMessage(positions.Handle,0x100,new IntPtr((int)Keys.Right),IntPtr.Zero);PostMessage(positions.Handle,0x101,new IntPtr((int)Keys.Right),IntPtr.Zero);Application.DoEvents();
 Check((int)Call(r,"SelectedGlobalIndex")==previous,"Right Arrow stops at the end of the score");
 Set(r,"compactReading",true);string compact=(string)Call(r,"FormatPracticePosition",0);Check(compact.Contains("1-0, hammer on to fret 2")&&compact.Contains("\r\n2-0"),"Compact string-fret notation stacks simultaneous notes and preserves hammer-on targets");
 Set(r,"compactReading",false);string detailed=(string)Call(r,"FormatPracticePosition",0);Check(detailed.Contains("Technique help:")&&detailed.Contains("without picking again"),"Detailed mode explains the written technique");
 string loop=(string)Call(r,"HandleVoiceCommand","loop measures one through four");Check(loop.StartsWith("Loop enabled")&&(int)Get(r,"loopStart")==0&&(int)Get(r,"loopEnd")==tab.Events.Count-1,"Voice-command handler loops measures one through four inclusively");
 Call(r,"HandleVoiceCommand","slower");Check((int)Get(r,"playbackSpeed")==90,"Slower command adjusts practice playback speed");
 Call(r,"HandleVoiceCommand","stop looping");Check(!(bool)Get(r,"loopEnabled"),"Stop-looping command clears repeat");
 Call(r,"SavePracticePosition");var state=(XmlDocument)Call(r,"ReadState");var note=state.CreateElement("note");note.SetAttribute("position","0");note.SetAttribute("measure","1");note.InnerText="My note: <practice slowly>";state.DocumentElement.AppendChild(note);Call(r,"WriteState",state,(string)Call(r,"StatePath"));
 string text=(string)Call(r,"BuildDescriptionText");Check(text.Contains("Measure 4, ")&&!text.Contains("## Measure 4")&&text.Contains("Author warning: possible tab error")&&text.Contains("Written instruction: repeat softly <keep this>")&&text.Contains("My note: <practice slowly>"),"Saved reading retains headings, author warnings, source instructions, and personal notes");
 string html=(string)Call(r,"BuildHeadingHtml");Check(html.Contains("<h2>Measure 4, ")&&!html.Contains("<h2>Measure 4</h2>")&&html.Contains("&lt;practice slowly&gt;")&&!html.Contains("<keep this>"),"HTML has real measure headings and safely preserves literal source text");File.WriteAllText(Path.Combine(folder,"reading.html"),html);
 var navigate=r.MainMenuStrip.Items.Cast<ToolStripMenuItem>().First(x=>x.Text=="&Navigate");Check(navigate.DropDownItems.OfType<ToolStripMenuItem>().Any(x=>x.ShortcutKeys==(Keys.Control|Keys.PageDown))&&navigate.DropDownItems.OfType<ToolStripMenuItem>().Any(x=>x.ShortcutKeys==(Keys.Control|Keys.PageUp)),"Previous and next measure have global keyboard shortcuts");
 Check(((TextBox)Get(r,"detailBox")).ReadOnly&&((TextBox)Get(r,"detailBox")).AccessibleRole==AccessibleRole.Text&&((TextBox)Get(r,"detailBox")).AccessibleName.Length>0,"Explanation uses a labelled native read-only text control for screen readers");
 }
 string xmlPath=Path.Combine(folder,"techniques.musicxml");File.WriteAllText(xmlPath,"<score-partwise version='4.0'><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions></attributes><direction><direction-type><words>Author caution: possible error; let notes ring.</words></direction-type></direction><note><pitch><step>E</step><octave>4</octave></pitch><duration>1</duration><notations><technical><string>1</string><fret>0</fret><hammer-on type='start'>H</hammer-on></technical></notations></note></measure></part></score-partwise>");
 BeatChart chart;string error;Check(MusicXmlLoader.TryImport(xmlPath,out chart,out error),"MusicXML technique fixture imports");Check(chart.Beats.Any(b=>b.Detail.Contains("hammer-on"))&&chart.SourceText.Contains("Author caution: possible error; let notes ring."),"MusicXML preserves technique marks and full written directions in reading and summary");
 var beat=new GuitarProBeat{Text="Author warning: "+new string('a',160)};beat.Notes.Add(new GuitarProNote{StringNumber=1,Fret=2,IsHammerPullOrigin=true});string gp=(string)typeof(GuitarProLoader).GetMethod("DescribeBeat",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{new GuitarProMeasure(),beat,"",false,false});Check(gp.Contains(beat.Text)&&gp.Contains("hammer-on/pull-off start"),"Guitar Pro descriptions include annotation text and hammer/pull marks");
 Console.WriteLine("Reading feature checks passed. Live NVDA and microphone recognition remain untested.");return 0;
 }catch(Exception ex){Console.WriteLine(ex.GetBaseException());return 1;}}
}


