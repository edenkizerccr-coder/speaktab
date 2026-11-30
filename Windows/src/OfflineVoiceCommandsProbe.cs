using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class OfflineVoiceCommandsProbe {
 static BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Get(object o,string n){return o.GetType().GetField(n,f).GetValue(o);}
 static void Set(object o,string n,object v){o.GetType().GetField(n,f).SetValue(o,v);}
 static string Command(ReaderForm r,string c){return (string)r.GetType().GetMethod("HandleVoiceCommand",f).Invoke(r,new object[]{c});}
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 [STAThread]static int Main(){try{
 string folder=Path.Combine(Path.GetTempPath(),"SpeakTabOfflineVoice-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
 using(var r=ReaderProbeSetup.Create()){
 Set(r,"practiceStorageOverride",folder);
 string voiceHelp=Command(r,"voice help");
 Check(voiceHelp==VoiceNavigationForm.ExactPhraseHelp && voiceHelp.Contains("next measure\r\n") && voiceHelp.Contains("previous beat\r\n"),"Exact voice phrase help works before music is loaded");
 Check(Command(r,"list commands")==voiceHelp,"Both spoken help phrases return the same complete list");
 Check(VoiceNavigationForm.Commands.All(phrase=>voiceHelp.Contains("\r\n"+phrase+"\r\n")),"Exact phrase help lists every fixed grammar phrase");
 Check(VoiceNavigationForm.AlternativePhrases.All(phrase=>VoiceNavigationForm.Commands.Contains(phrase.Value)&&voiceHelp.Contains("\r\n"+phrase.Key+"\r\n")),"Exact phrase help lists every valid alternative phrase");
 Check(VoiceNavigationForm.CanonicalCommand("go to next measure")=="next measure" && VoiceNavigationForm.CanonicalCommand("what chord is this")=="what chord" && VoiceNavigationForm.CanonicalCommand("play from here")=="play","Natural voice alternatives map to existing actions");
 Check(typeof(VoiceNavigationForm).GetMethod("CommandGrammar").Invoke(null,new object[]{System.Globalization.CultureInfo.GetCultureInfo("en-US")})!=null,"Windows grammar builds with fixed, alternative and number phrases");
 Check(Command(r,"save reading")=="Open a chart first.","Saving an empty reading is refused");
 Check(Command(r,"read lyrics")=="Open a chart first.","Empty lyric reading does not invent content");
 string path=Path.Combine(folder,"original.txt");string original="Original audit fixture\ne|--0--2--|--3--5--|\nB|--------|--------|\nG|--------|--------|\nD|--------|--------|\nA|--------|--------|\nE|--------|--------|";File.WriteAllText(path,original);r.OpenPath(path);
 int first=(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null);
 Command(r,"next beat");int next=(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null);Check(next==first+1,"Next beat moves exactly one source position");Command(r,"previous beat");Check((int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==first,"Previous beat restores source position");
 Command(r,"next measure");Check((int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==2,"Next measure moves to the next source measure");
 Command(r,"previous measure");Check((int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==first,"Previous measure returns to the prior source measure");
 Check(Command(r,"where am I").StartsWith("Measure "),"Location command reports current source position");
 Check(Command(r,"read source").Contains("Original audit fixture"),"Source reading retains original text");
 var silence = new BeatChart();silence.Beats.Add(new BeatStep{Bar=1,Frets=new[]{-1,-1,-1,-1,-1,-1},SpokenText="Rest"});silence.Beats.Add(new BeatStep{Bar=2,Frets=new[]{-1,-1,-1,-1,-1,-1},SpokenText="Rest"});silence.Beats.Add(new BeatStep{Bar=3,Frets=new[]{0,-1,-1,-1,-1,-1}});Check(ReaderForm.LeadingRestNotice(silence).Contains("measure 3; 2 earlier"),"Opening notice locates source notes after leading silence");
 Check(Command(r,"read details").Length>0,"Detail reading returns selected-position explanation");
 Check(Command(r,"which strings are played this beat").Contains("String 1:"),"Free voice identifies the string played at the selected beat");
 Check(Command(r,"read measure strings").Contains("Strings used in measure 1: string 1"),"Free voice lists supplied strings in the current measure");
 string explainedNext=Command(r,"explain next beat");Check(explainedNext.StartsWith("Beat ")&&!explainedNext.Contains("Measure 1")&&!explainedNext.Contains("estimated")&&(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==first+1,"Free voice moves and explains the next beat");
 string explainedPrevious=Command(r,"explain previous beat");Check(explainedPrevious.Contains("Beat 2.")&&!explainedPrevious.Contains("estimated")&&(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==first,"Free voice moves back and explains the previous beat");
 Check(Command(r,"read lyrics").Contains("No separate printed lyric"),"Tab without lyric metadata gets an honest response");
 Check(Command(r,"read tempo").Contains("Effective tempo"),"Tempo response distinguishes practice tempo and playback speed");
 Check(Command(r,"read tuning").Contains("Printed source string labels")&&Command(r,"read tuning").Contains("Current playback tuning setting"),"Voice tuning distinguishes printed source labels from playback setting");
 Command(r,"count in on");Check((bool)Get(r,"countInEnabled"),"Voice enables practice count-in");Command(r,"count in off");Check(!(bool)Get(r,"countInEnabled"),"Voice disables practice count-in");
 Command(r,"bookmark here");Command(r,"next beat");Command(r,"go to bookmark");Check((int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==first,"Voice bookmark returns to saved position");
 Check(Command(r,"loop this measure").StartsWith("Loop enabled")&&(bool)Get(r,"loopEnabled"),"Current-measure loop includes the selected measure");Command(r,"clear loop");
 Check(File.ReadAllText(path)==original,"All offline commands preserve the source file");
 var display = r.GetType().GetMethod("DisplayBeatChart",f); Set(r,"skipEmptyMeasures",false);display.Invoke(r,new object[]{silence,null,false});Command(r,"next played note");Check((int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==2,"Next played note skips source rests without removing them");Check(Command(r,"next played note").Contains("No later")&&(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==2,"Next played note stops safely at the end");
 foreach(string phrase in new[]{"voice help","open file","save reading","keyboard help","user guide","read lyrics","play","pause","read tempo","read tuning","bookmark here","count in on","loop this measure","next measure","previous beat","which strings are played this beat","read measure strings","explain next beat","explain next chord","current playback speed","stop speaking"})Check(VoiceNavigationForm.Commands.Contains(phrase),"Windows grammar includes "+phrase);
 }
 string chordPath=Path.Combine(folder,"voice-chords.txt");File.WriteAllText(chordPath,"Voice chord practice\ne|--0--|--0--|\nB|--0--|--1--|\nG|--0--|--0--|\nD|-----|-----|\nA|-----|-----|\nE|-----|-----|");
 using(var r=ReaderProbeSetup.Create()){
  Set(r,"practiceStorageOverride",folder);r.OpenPath(chordPath);
  Check(Command(r,"what chord").Contains("Em"),"Free voice reads the current inferred text-tab chord");
  string next=Command(r,"explain next chord");Check(next.Contains("Inferred chord: C")&&(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==1,"Free voice moves to and explains the next inferred text-tab chord");
  Check(Command(r,"previous chord").Contains("Measure 1")&&(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==0,"Free voice can move back to the prior inferred chord");
  var menu=r.MainMenuStrip.Items.Cast<ToolStripItem>().OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","")=="Voice control");
  var toggle=menu.DropDownItems.OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","").StartsWith("Voice control on/off"));
  Check(toggle.ShortcutKeys==(Keys.Control|Keys.Alt|Keys.L),"Free reader microphone has a direct keyboard toggle");
  var navigate=r.MainMenuStrip.Items.Cast<ToolStripItem>().OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","")=="Navigate");
  var describe=navigate.DropDownItems.OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","")=="Read position and musical details");
  var sections=navigate.DropDownItems.OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","")=="Move through sections");
  Check(new[]{"Where am I","Strings used in this measure","Printed lyrics at this beat","Current measure summary","Current chord or suggestions","Practice tempo"}.All(label=>describe.DropDownItems.OfType<ToolStripMenuItem>().Any(i=>i.Text.Replace("&","")==label))&&
    !describe.DropDownItems.OfType<ToolStripMenuItem>().Any(i=>i.Text.Replace("&","")=="Report current tuning"),"Useful position reports remain in Navigate with one dedicated Tuning action");
  Check(new[]{"Previous section","Next section","Go to chorus"}.All(label=>sections.DropDownItems.OfType<ToolStripMenuItem>().Any(i=>i.Text.Replace("&","")==label))&&
    !sections.DropDownItems.OfType<ToolStripMenuItem>().Any(i=>i.Text.Replace("&","").Contains("string at this beat")),"Section menu keeps section movement without string-by-string entries");
  var practice=r.MainMenuStrip.Items.Cast<ToolStripItem>().OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","")=="Practice");
  var loopCurrent=practice.DropDownItems.OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","")=="Loop current measure");
  loopCurrent.PerformClick();Check((bool)Get(r,"loopEnabled"),"Practice menu loops the current measure in one step");
  r.Show();Application.DoEvents();
  describe.DropDownItems.OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","")=="Where am I").PerformClick();
  Check(((TextBox)Get(r,"statusBox")).Text.StartsWith("Measure "),"Location menu action announces the current measure");
  describe.DropDownItems.OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","")=="Current chord or suggestions").PerformClick();
  Check(((TextBox)Get(r,"statusBox")).Text.Contains("Em"),"Chord menu action uses the same inferred chord as free voice");
  Command(r,"last measure");
  Check((int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==1,"Existing last-measure voice command remains available");
  var help=r.MainMenuStrip.Items.Cast<ToolStripItem>().OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","")=="Help");
  var exact=help.DropDownItems.OfType<ToolStripMenuItem>().First(i=>i.Text.Replace("&","").StartsWith("Voice control phrases"));
  exact.PerformClick();Application.DoEvents();var voiceWindow=(VoiceNavigationForm)Get(r,"voiceNavigation");
  var voiceStatus=(TextBox)typeof(VoiceNavigationForm).GetField("status",f).GetValue(voiceWindow);
  Check(voiceWindow.Visible&&!voiceWindow.IsListening&&voiceStatus.Text==VoiceNavigationForm.ExactPhraseHelp,"Exact phrase menu opens the full list with microphone off");
  Check(!menu.DropDownItems.OfType<ToolStripMenuItem>().Any(i=>i.Text.Replace("&","").StartsWith("Voice control feedback")||i.Text.Replace("&","").StartsWith("Stop Voice control feedback")),"Obsolete feedback menu actions are absent");
  Check(!voiceWindow.SpeakRepliesEnabled,"Voice control remains screen-reader text only");
  voiceWindow.SetSpeakReplies(true);Check(!voiceWindow.SpeakRepliesEnabled,"Compatibility API cannot add a duplicate app voice");
  voiceWindow.StopSpokenReply();Check(!voiceWindow.IsListening&&voiceStatus.Text.Contains("Voice control remains off"),"Compatibility stop leaves the microphone state unchanged");
  voiceWindow.Close();
 }
 using(var guide=new PracticeGuideForm("Offline","",false,(q,s,h,t)=>System.Threading.Tasks.Task.FromResult("local"))){guide.AnswerModelDescription=()=>"Sol selected for answers";SetCheck(guide,"windowsVoice",false);SetCheck(guide,"liveLesson",true);Check(guide.ModelRoutingDescription().Contains(LiveGuitarTeacher.Model)&&guide.ModelRoutingDescription().Contains("does not change"),"Live voice truthfully identifies its separate model");SetCheck(guide,"liveLesson",false);Check(guide.ModelRoutingDescription().Contains("Sol selected")&&guide.ModelRoutingDescription().Contains("gpt-4o-mini-tts"),"Regular conversation identifies selected answer model and speech model");SetCheck(guide,"windowsVoice",true);Check(guide.ModelRoutingDescription().Contains("no voice API charge"),"Windows mode labels free local speech");}
 Console.WriteLine("Offline command and model-routing checks passed. No cloud request or microphone was used.");return 0;
 }catch(Exception e){Console.WriteLine(e.GetBaseException());return 1;}}
 static void SetCheck(object o,string n,bool b){((CheckBox)Get(o,n)).Checked=b;}
}
