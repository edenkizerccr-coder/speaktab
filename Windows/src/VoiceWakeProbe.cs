using System;using System.IO;using System.Linq;using System.Reflection;using System.Threading.Tasks;using System.Windows.Forms;using AccessibleGuitarTabReader;
class VoiceWakeProbe {
 static BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;
 static void Check(bool b,string message){if(!b)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static object Get(object o,string n){return o.GetType().GetField(n,f).GetValue(o);}
 static string Say(VoiceNavigationForm form,string text){return ((Task<string>)typeof(VoiceNavigationForm).GetMethod("ProcessSpokenCommandAsync",f).Invoke(form,new object[]{text})).GetAwaiter().GetResult();}
 [STAThread]static int Main(){var storage=typeof(ReaderMicrophoneSettings).GetField("StoragePath",BindingFlags.NonPublic|BindingFlags.Static);string prior=(string)storage.GetValue(null);try{
  Application.EnableVisualStyles();string folder=Path.Combine(Path.GetTempPath(),"SpeakTabWake-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);storage.SetValue(null,Path.Combine(folder,"reader.json"));
  Check(!ReaderMicrophoneSettings.Load().RequireWakeWord,"Missing settings preserve ordinary commands by default");
  int moves=0,starts=0,stops=0;bool active=false;
  using(var form=new VoiceNavigationForm(command=>{moves++;return command;})){
   form.TeacherCommand=command=>{if(command=="start teacher"){starts++;active=true;}else{stops++;active=false;}return Task.FromResult(command);};form.LiveTeacherActive=()=>active;
   form.Show();Application.DoEvents();form.SetSpeakReplies(false);
   Check(!form.RequireWakeWord&&!form.IsListening,"Opening settings never turns microphone on");
   Check(Say(form,"next beat")=="next beat"&&moves==1,"Wake word off accepts existing plain command");
   form.RequireWakeWord=true;Check(ReaderMicrophoneSettings.Load().RequireWakeWord,"Wake-word choice persists independently of voice settings");
   Check(Say(form,"next beat")==null&&moves==1,"Wake word on rejects unprefixed command before dispatch");
   Check(Say(form,"SpeakTab next beat")=="next beat"&&moves==2,"Compound wake word dispatches exactly once");
   Check(Say(form,"speak tab go to next measure")=="next measure"&&moves==3,"Spoken two-word prefix retains alternatives");
   Check(VoiceNavigationForm.AcceptedCommand("SpeakTab go to measure eight",true)=="go to measure eight"&&VoiceNavigationForm.AcceptedCommand("SpeakTab loop measures one through four",true)=="loop measures one through four","Number and loop phrases retain their arguments");
   Check(Say(form,"start teacher")==null&&starts==0,"Wake-word requirement also protects teacher activation");
   Check(Say(form,"SpeakTab start teacher")=="start teacher"&&starts==1&&active,"Teacher activation awaits its dedicated result");
   Check(Say(form,"SpeakTab next beat")==null&&moves==3,"Local and live listeners cannot duplicate ordinary score actions");
   Check(Say(form,"SpeakTab end teacher lesson")=="stop teacher"&&stops==1&&!active,"Teacher stop keeps the free reader window available");
   Check(Say(form,"SpeakTab next beat")=="next beat"&&moves==4,"Ordinary free commands resume after the teacher ends");
   form.RequireWakeWord=false;Check(Say(form,"play")=="play"&&moves==5,"Turning wake-word toggle off restores plain commands immediately");
   var pending=new TaskCompletionSource<string>();form.TeacherCommand=command=>command=="start teacher"?pending.Task:Task.FromResult("stopped");
   var first=(Task<string>)typeof(VoiceNavigationForm).GetMethod("ProcessSpokenCommandAsync",f).Invoke(form,new object[]{"start teacher"});Check(!first.IsCompleted,"Activation does not pretend a pending connection succeeded");
   Check(Say(form,"stop teacher")=="stopped","Stop can supersede pending activation");pending.SetResult("connected");Check(first.Result==null,"Stale activation cannot overwrite a newer stop result");
  }
  using(var restored=new VoiceNavigationForm(c=>c)){Check(!restored.RequireWakeWord&&!restored.IsListening,"Saved off preference restores without starting capture");}
  File.WriteAllText((string)storage.GetValue(null),"not valid json");Check(!ReaderMicrophoneSettings.Load().RequireWakeWord,"Invalid settings safely use the existing default");
  Check(!VoiceNavigationForm.AlternativePhrases.ContainsKey("connect to teacher")&&!VoiceNavigationForm.ExactPhraseHelp.Contains("\r\nconnect to teacher\r\n"),"Removed teacher-start alternative is absent from grammar choices and accepted-phrase help");
  Check(typeof(VoiceNavigationForm).GetMethod("CommandGrammar").Invoke(null,new object[]{System.Globalization.CultureInfo.GetCultureInfo("en-US")})!=null,"Grammar builds for both prefix spellings and all prior phrases");
  using(var guide=new PracticeGuideForm("test","",true,(a,b,c,d)=>Task.FromResult("test"))){
   ((CheckBox)Get(guide,"liveLesson")).Checked=true;((CheckBox)Get(guide,"windowsVoice")).Checked=false;((TextBox)Get(guide,"voiceKey")).Text="";
   Check(guide.ReaderTeacherCommandAsync("start teacher").Result.Contains("key")&&!guide.LiveTeacherActive,"Missing voice key refuses connection without changing modes or requiring free-mic credentials");
   ((CheckBox)Get(guide,"windowsVoice")).Checked=true;Check(guide.ReaderTeacherCommandAsync("start teacher").Result.Contains("No mode changed"),"Activation preserves deliberately selected regular voice mode");
   var fake=new LiveGuitarTeacher(()=>Task.FromResult("test"));guide.GetType().GetField("teacher",f).SetValue(guide,fake);
   Check(guide.ReaderTeacherCommandAsync("start teacher").Result.Contains("already active"),"Repeated start is idempotent");
   var speaking=(CheckBox)Get(guide,"speak");speaking.Checked=true;speaking.Checked=false;
   Check(fake.SpeakReplies,"ChatGPT reply setting does not silence an active live teacher");
   speaking.Checked=true;Check(fake.SpeakReplies,"An active live teacher keeps spoken replies enabled");

   Check(guide.ReaderTeacherCommandAsync("stop teacher").Result.Contains("Voice control")&&!guide.LiveTeacherActive,"Stop clears actual teacher state and reports the separate local listener");
  }
  Console.WriteLine("Wake-word routing/settings and teacher bridge passed. Real microphones, singing, live API and screen readers remain hands-on tests.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}finally{storage.SetValue(null,prior);}}
}
