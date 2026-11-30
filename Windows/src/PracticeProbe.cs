using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using System.Threading;using AccessibleGuitarTabReader;
class PracticeProbe {
 static BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object o,string n){return o.GetType().GetField(n,flags).GetValue(o);}
 static void Set(object o,string n,object v){o.GetType().GetField(n,flags).SetValue(o,v);}
 static object Call(object o,string n,params object[] a){return o.GetType().GetMethod(n,flags).Invoke(o,a);}
 static void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine("PASS: "+n);}
 [STAThread]static int Main(){try{
 string folder=Path.GetFullPath("work/practice-check-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
 var retriggerChart=new BeatChart { PlaybackEndQuarter=2 };
 retriggerChart.PlaybackTempos.Add(new PlaybackTempo { Quarter=0,Bpm=120 });
 var firstPick=new BeatStep { PlaybackQuarter=0 };
 firstPick.PlaybackNotes.Add(new PlaybackNote { Midi=64,StringIndex=0,Duration=2 });
 var secondPick=new BeatStep { PlaybackQuarter=1 };
 secondPick.PlaybackNotes.Add(new PlaybackNote { Midi=64,StringIndex=0,Duration=1 });
 retriggerChart.Beats.Add(firstPick);retriggerChart.Beats.Add(secondPick);
 var retriggerPlan=GuitarPlayback.Plan(retriggerChart,null,new[]{64,59,55,50,45,40},0,1,120,true);
 Check(retriggerPlan.Sounds.Count==2&&Math.Abs(retriggerPlan.Sounds[0].Duration-.5)<.001&&Math.Abs(retriggerPlan.Sounds[0].ReleaseSeconds-.012)<.0001&&Math.Abs(retriggerPlan.Sounds[1].ReleaseSeconds-.06)<.0001,"Same-string retrigger fades the old note promptly without shortening the new note");
 string path=Path.Combine(folder,"song.txt");File.WriteAllText(path,"Practice\ne|--0--2--3--|\nB|-----------|\nG|-----------|\nD|-----------|\nA|-----------|\nE|-----------|");
 using(var r=ReaderProbeSetup.Create()){
 Set(r,"practiceStorageOverride",folder);r.OpenPath(path);var tab=(TabDocument)Get(r,"document");Check(tab.Events.Count==3,"Fixture opens with three distinct positions");
 var plan=GuitarPlayback.Plan(null,tab,new[]{64,59,55,50,45,40},1,1,90,true,2);
 Check(plan.Positions.Count==1&&plan.Positions[0].Index==1&&plan.Sounds.All(n=>n.Midi==66),"Loop range excludes notes before and after its inclusive end");
 double duration=plan.Duration;ReaderForm.AddCountIn(plan,90,100);Check(Math.Abs(plan.Duration-duration-4*60.0/90)<.001&&plan.Positions[0].Seconds>2.6&&plan.Sounds.Count==5,"Count-in shifts audio and navigation together by four beats");
 byte[] wave=GuitarPlayback.Render(plan,CancellationToken.None);Check(wave.Length>44,"Loop with audible count-in renders a WAV");
 Call(r,"GoToGlobalPosition",1,false);Set(r,"playbackSpeed",70);Call(r,"Bookmark",false);Call(r,"GoToGlobalPosition",2,false);Call(r,"SavePracticePosition");
 Call(r,"GoToGlobalPosition",0,false);Call(r,"Bookmark",true);Check((int)Call(r,"SelectedGlobalIndex")==1,"Bookmark returns to its saved position");
 Call(r,"GoToGlobalPosition",2,false);Call(r,"SavePracticePosition");
 Set(r,"conciseReading",true);Call(r,"OnSelectionChanged",r,EventArgs.Empty);string concise=((TextBox)Get(r,"detailBox")).Text;Check((concise.Contains("Measure 1, beat")||concise.StartsWith("Beat "))&&!concise.Contains("estimated")&&!concise.Contains("rhythm unverified"),"Concise reading gives the beat without repeating the opening estimate notice");
 for(int i=0;i<3;i++){Call(r,"GoToGlobalPosition",i,false);string row=Convert.ToString(((StableScoreList)Get(r,"eventList")).SelectedItem);Check((row.Contains("Measure 1, beat")||row.StartsWith("Beat "))&&!row.Contains("unverified")&&!row.Contains("spacing grid")&&!row.Contains(" of ")&&!row.Contains("position "),"Beat navigation gives a short accessible location without repeated context "+i);}
 string shortText=(string)Call(r,"ShortPositionForDisplay",2);string detail=((TextBox)Get(r,"detailBox")).Text;
 Check(shortText.IndexOf("beat",StringComparison.OrdinalIgnoreCase)>=0&&!shortText.Contains("estimated")&&!shortText.Contains("position 3")&&detail.Contains("Chord: not identified")&&!detail.Contains("Tab position")&&!detail.Contains("Source line"),"Plain tab explanation gives the beat and unavailable chord without repeating uncertainty or source coordinates");
 string[] subdivisions={"beat 2.25","beat 2.5","beat 2.75"};
 for(int i=0;i<3;i++){
  tab.Events[i].EstimatedBeat=2.25+i*.25;Call(r,"RebuildMeasureChoices",i);Call(r,"GoToGlobalPosition",i,false);
  string spoken=((TextBox)Get(r,"detailBox")).Text;
  string scoreRow=Convert.ToString(((StableScoreList)Get(r,"eventList")).SelectedItem);
  Check(spoken.IndexOf(subdivisions[i],StringComparison.OrdinalIgnoreCase)>=0&&!spoken.Contains("estimated")&&scoreRow.IndexOf(subdivisions[i],StringComparison.OrdinalIgnoreCase)>=0,"Estimated tab beats use quarter/eighth/sixteenth steps in explanation and score "+i);
 }
 Check(r.MainMenuStrip.Items.Cast<ToolStripItem>().Any(i=>i.Text=="P&ractice"),"Practice features are discoverable in the keyboard menu");
 }
 using(var r=ReaderProbeSetup.Create()){
 var top=r.MainMenuStrip.Items.Cast<ToolStripItem>().OfType<ToolStripMenuItem>().ToArray();
 string topNames=String.Join(",",top.Select(i=>i.Text.Replace("&","")).ToArray());
 Check(topNames=="File,Navigate,Playback,Practice,ChatGPT, Claude and Gemini,AI teacher,Voice control,Settings,Help","Practice is next to Playback and Settings precedes Help in the main menu order: "+topNames);
 var navigate=top.First(i=>i.Text.Replace("&","")=="Navigate");
 var navigationActions=navigate.DropDownItems.OfType<ToolStripMenuItem>().Select(i=>i.Text.Replace("&","")).ToArray();
 Check(new[]{"Previous position","Next position","First note group","Last note group"}.All(name=>navigationActions.Any(item=>item.StartsWith(name,StringComparison.Ordinal)))&&
       !navigationActions.Any(item=>item.StartsWith("Copy current explanation",StringComparison.Ordinal)),
       "Score movement remains in Navigate while explanation copy uses Ctrl+3, Ctrl+A, Ctrl+C");
 var practice=top.First(i=>i.Text.Replace("&","")=="Practice");
 Check(practice.AccessibleDescription.Contains("Alt R")&&practice.DropDownItems.OfType<ToolStripMenuItem>().Any(i=>i.Text.Replace("&","").StartsWith("Loop a measure range"))&&practice.DropDownItems.OfType<ToolStripMenuItem>().Any(i=>i.Text.Replace("&","").StartsWith("Set loop start"))&&practice.DropDownItems.OfType<ToolStripMenuItem>().Any(i=>i.Text.Replace("&","").StartsWith("Set loop end")),"Practice has Alt+R and both measure and beat loop routes");
 var voice=top.First(i=>i.Text.Replace("&","")=="Voice control");
 var assigned=(System.Collections.Generic.IEnumerable<ReaderShortcutAction>)Get(r,"readerShortcutActions");
 Check(new[]{Keys.Control|Keys.Alt|Keys.V,Keys.Control|Keys.Alt|Keys.R,Keys.Control|Keys.Alt|Keys.K}.All(key=>assigned.Any(i=>i.Key==key)),"AI voice, remember key and save setup shortcuts remain assigned after setup moves to Settings");
 var file=top.First(i=>i.Text.Replace("&","")=="File");
 var repair=file.DropDownItems.OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","").StartsWith("PDF and score repair"));
 Check(top.First(i=>i.Text.Replace("&","")=="ChatGPT, Claude and Gemini").DropDownItems.OfType<ToolStripMenuItem>().Any(i=>i.Text.Replace("&","")=="Refresh models")&&repair.DropDownItems.OfType<ToolStripMenuItem>().Any(i=>i.Text.Replace("&","").StartsWith("Review repair notes"))&&!file.DropDownItems.OfType<ToolStripMenuItem>().Any(i=>i.Text.Replace("&","").Contains("Acknowledge")),"Refresh models and repeatable repair-notes review have menu routes");
 r.Size=new System.Drawing.Size(1000,700);r.Show();Application.DoEvents();r.PerformLayout();r.MainMenuStrip.PerformLayout();
 var split=(Form)Get(r,"chatWindow");
 split.Width=500;split.Show(r);Application.DoEvents();r.PerformLayout();r.MainMenuStrip.PerformLayout();
 Check(r.MainMenuStrip.Width>=r.ClientSize.Width-20&&top.All(i=>i.Placement==ToolStripItemPlacement.Main),"All nine menus stay on the full-width bar with chat open at minimum window size");
 Call(r,"ShowTutorials");var tutorial=(TutorialsForm)Get(r,"tutorialsForm");
 Check(tutorial!=null&&tutorial.Visible&&r.Enabled&&r.MainMenuStrip.Enabled,"Tutorial stays open without blocking the main menus");
 Call(r,"ShowTutorials");Check(Object.ReferenceEquals(tutorial,Get(r,"tutorialsForm")),"Help reuses the open tutorial instead of stacking windows");tutorial.Close();
 var playback=r.MainMenuStrip.Items.Cast<ToolStripItem>().OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","")=="Playback");
 var actions=playback.DropDownItems.OfType<ToolStripMenuItem>().ToList();
 var faster=actions.First(i=>i.Text.Replace("&","").StartsWith("Speed up",StringComparison.Ordinal));
 var slower=actions.First(i=>i.Text.Replace("&","").StartsWith("Speed down",StringComparison.Ordinal));
 var normal=actions.First(i=>i.Text.Replace("&","").StartsWith("Normal speed",StringComparison.Ordinal));
 var current=actions.First(i=>i.Text.Replace("&","").StartsWith("Current playback speed",StringComparison.Ordinal));
 Check(faster.ShortcutKeys==(Keys.Control|Keys.Shift|Keys.PageUp)&&slower.ShortcutKeys==(Keys.Control|Keys.Shift|Keys.PageDown),"Playback speed up/down have direct keyboard shortcuts");
 faster.PerformClick();Check((int)Get(r,"playbackSpeed")==110,"Playback menu speeds up by ten percent");
 slower.PerformClick();Check((int)Get(r,"playbackSpeed")==100,"Playback menu slows down by ten percent");
 Set(r,"playbackSpeed",195);faster.PerformClick();faster.PerformClick();
 Check((int)Get(r,"playbackSpeed")==200,"Playback menu respects the maximum speed");
 normal.PerformClick();current.PerformClick();
 Check((int)Get(r,"playbackSpeed")==100&&((TextBox)Get(r,"statusBox")).Text.Contains("100 percent"),"Normal speed and current-speed announcement use the guitar playback setting");
 }
 string chordPath=Path.Combine(folder,"neutral-chord.txt");
 File.WriteAllText(chordPath,"Neutral exercise\ne|--0--|\nB|--0--|\nG|--0--|\nD|-----|\nA|-----|\nE|-----|");
 using(var r=ReaderProbeSetup.Create()){
 Set(r,"practiceStorageOverride",folder);r.OpenPath(chordPath);
 string detail=((TextBox)Get(r,"detailBox")).Text;
 string cue=Convert.ToString(((StableScoreList)Get(r,"eventList")).SelectedItem);
 string saved=(string)Call(r,"BuildDescriptionText");
 Check(detail.Contains("Inferred chord: Em")&&saved.Contains("Inferred chord: Em"),"A note-based chord candidate remains in the full explanation and saved reading");
 Check(cue.Contains("Inferred chord Em")&&detail.IndexOf("Source line",StringComparison.OrdinalIgnoreCase)<0&&detail.IndexOf("column",StringComparison.OrdinalIgnoreCase)<0&&saved.Contains("## IMPORTED SOURCE TEXT OR SCORE SUMMARY"),"Native score announces inferred chord; explanation omits source coordinates while export keeps the original tab");
 }
 int[] tuning={64,59,55,50,45,40};
 int[][] picked={new[]{0,-1,-1,-1,-1,-1},new[]{-1,1,-1,-1,-1,-1},new[]{-1,-1,0,-1,-1,-1},new[]{0,-1,-1,-1,-1,-1},new[]{-1,1,-1,-1,-1,-1},new[]{-1,-1,0,-1,-1,-1},new[]{0,-1,-1,-1,-1,-1},new[]{-1,1,-1,-1,-1,-1},new[]{-1,3,-1,-1,-1,-1}};
 Check(MusicReadingHelp.InferTabChord(picked,tuning)=="C","Repeated chord tones retain a C inference with one passing note");
 int[][] add4={new[]{-1,1,-1,-1,-1,-1},new[]{0,-1,-1,-1,-1,-1},new[]{-1,1,-1,-1,-1,-1},new[]{-1,-1,0,-1,-1,-1},new[]{-1,1,-1,-1,-1,-1},new[]{-1,6,-1,-1,-1,-1},new[]{0,-1,-1,-1,-1,-1},new[]{-1,-1,0,-1,-1,-1},new[]{-1,6,-1,-1,-1,-1}};
 Check(MusicReadingHelp.InferTabChord(add4,tuning)=="Cadd4","A sustained added fourth is retained in the inferred chord name");
 var weakRelative=new System.Collections.Generic.List<int[]>();
 Action<int,int,int> addNotes=(stringIndex,fret,count)=>{for(int i=0;i<count;i++){var frets=new[]{-1,-1,-1,-1,-1,-1};frets[stringIndex]=fret;weakRelative.Add(frets);}};
 addNotes(1,1,9);addNotes(0,0,2);addNotes(2,0,10);addNotes(2,2,2);addNotes(1,3,1);
 Check(MusicReadingHelp.InferTabChord(weakRelative,tuning)=="C","Two weak relative-minor root notes do not erase the repeated major triad");
 Check(MusicReadingHelp.InferTabChord(new[]{new[]{0,-1,-1,-1,-1,-1},new[]{-1,0,-1,-1,-1,-1}},tuning)=="","Two notes do not establish a chord");
 using(var r=ReaderProbeSetup.Create()){Set(r,"practiceStorageOverride",folder);r.OpenPath(path);Check((int)Call(r,"SelectedGlobalIndex")==2&&(int)Get(r,"playbackSpeed")==70,"New reader instance restores position and playback speed");}
 File.AppendAllText(path,"\nChanged source");using(var r=ReaderProbeSetup.Create()){Set(r,"practiceStorageOverride",folder);r.OpenPath(path);Check((int)Call(r,"SelectedGlobalIndex")==0,"Changed source does not reuse stale saved positions");}
 Console.WriteLine("Practice checks passed. Live NVDA, JAWS, and Braille hardware were not tested.");return 0;
 }catch(Exception e){Console.WriteLine(e.GetBaseException());return 1;}}
}


