using System;using System.Linq;using System.Reflection;using System.Threading.Tasks;using System.Windows.Forms;using AccessibleGuitarTabReader;
class PlaybackSpeechProbe {
 static BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Get(object o,string n){return o.GetType().GetField(n,f).GetValue(o);}
 static void Set(object o,string n,object v){o.GetType().GetField(n,f).SetValue(o,v);}
 static object Call(object o,string n,params object[] a){return o.GetType().GetMethod(n,f).Invoke(o,a);}
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 [STAThread]static int Main(){try{using(var reader=ReaderProbeSetup.Create()){
  var chart=new BeatChart{Title="Original quiet playback check"};for(int i=0;i<2;i++)chart.Beats.Add(new BeatStep{Bar=i+1,Beat=1,PlaybackQuarter=i,SpokenText="Beat 1. String 1 fret "+i,Frets=new[]{i,-1,-1,-1,-1,-1}});Set(reader,"beatChart",chart);Call(reader,"RebuildMeasureChoices",0);Call(reader,"GoToGlobalPosition",0,false);
  var chat=(MainChatPanel)Get(reader,"mainChat");var teacher=(PracticeGuideForm)Get(chat,"teacherGuide");var regular=(PracticeGuideForm)Get(chat,"guide");var fake=new LiveGuitarTeacher(()=>Task.FromResult("test"));Set(teacher,"teacher",fake);
  var plan=new GuitarPlaybackPlan{Duration=60};plan.Positions.Add(new PlaybackCursor{Index=1,Seconds=0});Set(reader,"playbackPlan",plan);Set(reader,"nextPlayIndex",0);
  ((Task<bool>)Call(reader,"HandleChatShortcut",Keys.F12)).GetAwaiter().GetResult();
  Check((bool)Get(reader,"quietPlaybackAnnouncements")&&!teacher.SpeechMuted&&!regular.SpeechMuted&&fake.SpeakReplies,"F12 quiets playback announcements while teacher and ChatGPT speech settings remain unchanged");
  Check(chat.LiveTeacherActive&&Object.ReferenceEquals(Get(reader,"playbackPlan"),plan)&&!((Form)Get(reader,"chatWindow")).Visible,"Silencing keeps music plan, teacher connection and score view intact");
  Call(reader,"OnPlayTick",reader,EventArgs.Empty);Check((int)Call(reader,"SelectedGlobalIndex")==0&&(int)Get(reader,"nextPlayIndex")==1,"Quiet playback advances its timing without changing the native reading selection");
  Call(reader,"GoToGlobalPosition",1,true);Check((int)Call(reader,"SelectedGlobalIndex")==1,"Manual navigation still works while automatic announcements are quiet");
  Call(reader,"GoToGlobalPosition",0,false);Set(reader,"nextPlayIndex",0);((Task<bool>)Call(reader,"HandleChatShortcut",Keys.F12)).GetAwaiter().GetResult();Call(reader,"OnPlayTick",reader,EventArgs.Empty);
  Check(!(bool)Get(reader,"quietPlaybackAnnouncements")&&fake.SpeakReplies&&(int)Call(reader,"SelectedGlobalIndex")==1,"Second F12 restores automatic announcements while teacher voice remains enabled");
  Check(((CheckBox)Get(teacher,"speak")).Checked&&!((CheckBox)Get(regular,"speak")).Checked,"Mute and resume never enable regular ChatGPT speech or change the teacher preference");
  chat.SetSpokenRepliesMuted(true);((Task<bool>)Call(reader,"HandleChatShortcut",Keys.F12)).GetAwaiter().GetResult();Check(!teacher.SpeechMuted&&regular.SpeechMuted&&fake.SpeakReplies&&(bool)Get(reader,"quietPlaybackAnnouncements"),"ChatGPT silence and F12 both leave teacher audio on");chat.SetSpokenRepliesMuted(false);Check(fake.SpeakReplies&&(bool)Get(reader,"quietPlaybackAnnouncements"),"Resuming ChatGPT speech does not re-enable quiet playback announcements");
  using(var free=new VoiceNavigationForm(s=>s)){free.SpeechMute=value=>chat.SetSpokenRepliesMuted(value);free.LiveTeacherActive=()=>true;var process=free.GetType().GetMethod("ProcessSpokenCommandAsync",f);Check(((Task<string>)process.Invoke(free,new object[]{"silence speech"})).Result.StartsWith("ChatGPT speech silenced")&&fake.SpeakReplies&&regular.SpeechMuted&&(bool)Get(reader,"quietPlaybackAnnouncements"),"Free voice silence affects speech without changing playback announcements");Check(((Task<string>)process.Invoke(free,new object[]{"resume speech"})).Result.StartsWith("ChatGPT speech resumed")&&fake.SpeakReplies&&!regular.SpeechMuted&&(bool)Get(reader,"quietPlaybackAnnouncements"),"Free voice resume affects speech without changing playback announcements");}
  teacher.StopConversation();Set(reader,"playbackPlan",null);
 }Console.WriteLine("No audio playback, microphone recording, live AI or screen-reader settings changes used.");return 0;}catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
