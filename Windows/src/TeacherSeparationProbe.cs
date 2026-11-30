using System;using System.IO;using System.Reflection;using System.Threading.Tasks;using System.Windows.Forms;using System.Linq;using AccessibleGuitarTabReader;
class TeacherSeparationProbe {
 static BindingFlags f=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object o,string n){return o.GetType().GetField(n,f).GetValue(o);}
 static void Set(object o,string n,object v){o.GetType().GetField(n,f).SetValue(o,v);}
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 [STAThread]static int Main(){var storage=typeof(VoicePreferences).GetField("StoragePath",BindingFlags.Static|BindingFlags.NonPublic);var old=storage.GetValue(null);try{
  string dir=Path.Combine(Path.GetTempPath(),"SpeakTabSeparate56-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);storage.SetValue(null,Path.Combine(dir,"voice.json"));new VoicePreferences{WindowsVoice=true,LiveLesson=false,Speak=true,TeacherSpeak=false}.Save();
  using(var panel=new MainChatPanel((q,s)=>"local")){
   var regular=(PracticeGuideForm)Get(panel,"guide");var teacher=(PracticeGuideForm)Get(panel,"teacherGuide");var tabs=(TabControl)Get(panel,"conversations");
   Check(!Object.ReferenceEquals(regular,teacher)&&tabs.TabPages.Count==2,"Regular ChatGPT and AI teacher have separate conversations and controls");
   Check(!((CheckBox)Get(regular,"speak")).Checked&&((CheckBox)Get(teacher,"speak")).Checked,"Teacher voice defaults on while ChatGPT speech defaults off");
   Check(panel.SelectedModel==null,"No regular ChatGPT model selected for route-isolation test");Check(regular.ModelRoutingDescription().Contains("Written replies.")&&!regular.ModelRoutingDescription().Contains("gpt-4o-mini-tts")&&!regular.ModelRoutingDescription().Contains("F8 records"),"Written ChatGPT route does not describe a voice model or reuse teacher start keys");
   var fake=new LiveGuitarTeacher(()=>Task.FromResult("test"));Set(teacher,"teacher",fake);int sends=0;Set(fake,"messageSendOverride",new Func<object,Task>(o=>{sends++;return Task.FromResult(0);}));
   panel.HandleShortcutAsync(Keys.F8).GetAwaiter().GetResult();Check(panel.LiveTeacherActive&&tabs.SelectedTab.Text=="AI teacher"&&sends==0,"F8 selects continuous teacher without a chat model or sending an audio turn");
   panel.HandleShortcutAsync(Keys.F8).GetAwaiter().GetResult();Check(panel.LiveTeacherActive&&sends==0,"Repeated F8 leaves teacher connected and never becomes a send button");
   panel.HandleShortcutAsync(Keys.F5).GetAwaiter().GetResult();Check(tabs.SelectedTab.Text=="Written ChatGPT questions"&&panel.LiveTeacherActive,"Written-question shortcut selects regular ChatGPT without ending teacher");
   ((CheckBox)Get(teacher,"speak")).Checked=false;((CheckBox)Get(teacher,"speak")).Checked=true;Check(((CheckBox)Get(teacher,"speak")).Checked&&fake.SpeakReplies&&!VoicePreferences.Load().RegularSpeak,"Teacher remains spoken despite an old saved text-only flag, without enabling ChatGPT speech");
   ((CheckBox)Get(regular,"speak")).Checked=true;((CheckBox)Get(teacher,"speak")).Checked=false;Check(VoicePreferences.Load().RegularSpeak&&((CheckBox)Get(teacher,"speak")).Checked&&fake.SpeakReplies,"ChatGPT may speak while a hidden old teacher checkbox cannot switch the live teacher to text");
   Check(!((CheckBox)Get(teacher,"speak")).Visible&&!((CheckBox)Get(teacher,"speak")).Enabled,"Teacher has no text-only speech toggle");panel.SetSpokenRepliesMuted(true);Check(regular.SpeechMuted&&!teacher.SpeechMuted&&fake.SpeakReplies,"ChatGPT silence leaves the active teacher spoken");teacher.HandleShortcutAsync(Keys.Control|Keys.Alt|Keys.S).GetAwaiter().GetResult();Check(fake.SpeakReplies,"Teacher shortcut cannot enable text-only output");panel.SetSpokenRepliesMuted(false);
   Set(regular,"conversationWanted",true);panel.HandleShortcutAsync(Keys.F9).GetAwaiter().GetResult();Check(!panel.LiveTeacherActive&&(bool)Get(regular,"conversationWanted"),"F9 stops teacher independently of regular ChatGPT controls");regular.StopConversation();
  }
  using(var regular=new PracticeGuideForm("","",false,null))using(var teacher=new PracticeGuideForm("","",false,null)){
   regular.ConfigureRoute(false);teacher.ConfigureRoute(true);Check(((CheckBox)Get(regular,"speak")).Checked&&((CheckBox)Get(teacher,"speak")).Checked&&!((CheckBox)Get(teacher,"speak")).Enabled,"ChatGPT preference survives reopening and the teacher remains spoken even after an old text-only preference");
  }
  using(var free=new VoiceNavigationForm(s=>s)){
   free.SetSpeakReplies(true);Check(!free.SpeakRepliesEnabled,"Free microphone cannot enable a second app voice");
   var result=((Task<string>)free.GetType().GetMethod("ProcessSpokenCommandAsync",f).Invoke(free,new object[]{"speak replies on"})).Result;Check(!free.SpeakRepliesEnabled&&result.Contains("screen reader"),"Old spoken-reply command explains screen-reader-only free responses");
  }
  Console.WriteLine("No real microphone, ChatGPT account, teacher connection or spoken output used.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e);return 1;}finally{storage.SetValue(null,old);}}
}
