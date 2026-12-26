using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Threading.Tasks;using System.Windows.Forms;using System.Web.Script.Serialization;using AccessibleGuitarTabReader;
class SpeechShortcutRetirementProbe {
static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}
static object Call(object o,string n,params object[] args){return o.GetType().GetMethod(n,F).Invoke(o,args);}
static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
[STAThread]static int Main(){var pathField=typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",BindingFlags.Static|BindingFlags.NonPublic);var prior=pathField.GetValue(null);try{
string folder=Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??Path.GetTempPath();string file=Path.Combine(folder,"retired-key-compatibility-"+Guid.NewGuid()+".json");
var saved=new Dictionary<string,int>{{"Practice > Bookmark this position",(int)(Keys.Control|Keys.Alt|Keys.Shift|Keys.F6)},{"Voice > Start AI teacher lesson",(int)(Keys.Control|Keys.Alt|Keys.Shift|Keys.F11)}};
File.WriteAllText(file,new JavaScriptSerializer().Serialize(saved));string before=File.ReadAllText(file);pathField.SetValue(null,file);
using(var r=ReaderProbeSetup.Create()){
var actions=(List<ReaderShortcutAction>)Get(r,"readerShortcutActions");
var retired=new[]{Keys.Control|Keys.Alt|Keys.Space,Keys.Control|Keys.Alt|Keys.Shift|Keys.Space,Keys.Control|Keys.Shift|Keys.Q};
Check(actions.Any(a=>a.Id.Contains("Continue saved PDF repair")),"Saved PDF continuation remains a menu action");
Check(actions.Where(a=>retired.Contains(a.Key)).Single().Id=="Playback > Mute or unmute playback","Only music playback mute reuses a retired speech key");
Check(actions.Single(a=>a.Id=="ChatGPT > Focus ChatGPT question").Key==Keys.F5,"F5 remains the question key"); Check(actions.Single(a=>a.Id=="ChatGPT > Show or hide chat panel").DisplayId.Contains("written ChatGPT questions"),"Written ChatGPT keeps the existing shortcut identity");
Check(actions.Single(a=>a.Id=="Voice > Start continuous AI teacher").Key==Keys.F8&&actions.Single(a=>a.Id=="Voice > Stop AI teacher and microphone").Key==Keys.F9,"F8 start and F9 stop retain their existing actions");
Check(actions.Single(a=>a.Id=="Voice > Silence or resume speech").Key==Keys.F12&&actions.Single(a=>a.Id=="Voice > Silence or resume speech").DisplayId.Contains("playback announcements"),"F12 has the explicit playback-announcement caption while its legacy storage ID is retained");
Check(actions.Single(a=>a.Id=="Practice > Bookmark this position").Key==(Keys.Control|Keys.Alt|Keys.Shift|Keys.F6),"A surviving saved custom key is restored under its unchanged ID");
Check(File.ReadAllText(file)==before,"Opening ignores the retired custom action without rewriting the saved settings file");
var chat=(MainChatPanel)Get(r,"mainChat");var regular=(PracticeGuideForm)Get(chat,"guide");var teacher=(PracticeGuideForm)Get(chat,"teacherGuide");var split=(Form)Get(r,"chatWindow");
Call(r,"ReturnToReading");bool muted=teacher.SpeechMuted;
foreach(var key in retired){Check(!((Task<bool>)Call(r,"HandleChatShortcut",key)).GetAwaiter().GetResult(),"Reader no longer handles retired key "+key);Check(!chat.HandleShortcutAsync(key).GetAwaiter().GetResult(),"Embedded conversation no longer handles retired key "+key);Check(!split.Visible&&teacher.SpeechMuted==muted&&regular.SpeechMuted==muted,"Retired key leaves panel and speech state unchanged");}
Check(Get(regular,"conversationRecognizer")==null&&Get(teacher,"teacher")==null,"Retired keys start no microphone or teacher");
var silence=actions.Single(a=>a.Id=="Voice > Silence speech");var resume=actions.Single(a=>a.Id=="Voice > Resume speech");
Check(silence.Key==Keys.None&&resume.Key==Keys.None,"Precise one-way speech menu actions have no default keys");
silence.Item.PerformClick();silence.Item.PerformClick();Check(!teacher.SpeechMuted&&regular.SpeechMuted&&!(bool)Get(r,"quietPlaybackAnnouncements"),"ChatGPT silence is idempotent and leaves teacher and playback announcements unchanged");
resume.Item.PerformClick();resume.Item.PerformClick();Check(!teacher.SpeechMuted&&!regular.SpeechMuted&&!(bool)Get(r,"quietPlaybackAnnouncements"),"Menu resume remains idempotent");
}
Console.WriteLine("No provider, microphone, physical audio or screen-reader settings changed.");return 0;
}catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}finally{pathField.SetValue(null,prior);}}
}
