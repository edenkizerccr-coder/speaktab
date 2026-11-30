using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Threading.Tasks;using System.Web.Script.Serialization;using System.Windows.Forms;using AccessibleGuitarTabReader;
class VoiceControlClarityProbe {
static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;static BindingFlags S=BindingFlags.Static|BindingFlags.NonPublic;
static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}
static IEnumerable<Control> All(Control c){yield return c;foreach(Control child in c.Controls)foreach(var n in All(child))yield return n;}
static string Mark(ToolStripMenuItem i){int a=i.Text.IndexOf('&');return a<0?"?":i.Text.Substring(a+1,1).ToUpperInvariant();}
[STAThread]static int Main(){string root=Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??Path.GetTempPath();var path=Path.Combine(root,"VoiceControlLegacy79.json");var field=typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",S);var prior=field.GetValue(null);try{
field.SetValue(null,Path.Combine(root,"clarity-shortcuts-"+Guid.NewGuid()+".json"));
using(var r=ReaderProbeSetup.Create()){
var actions=(List<ReaderShortcutAction>)Get(r,"readerShortcutActions");
var snapshot=new Dictionary<string,object>{{"Commands",VoiceNavigationForm.Commands},{"Aliases",VoiceNavigationForm.AlternativePhrases},{"Actions",actions.Select(a=>new{a.Id,Key=(int)a.Key,Basic=(int)a.BasicKey,Default=(int)a.DefaultKey,MenuKey=Mark(a.Item),DisplayCaption=a.Item.Text,DisplayText=a.ToString()}).ToArray()}};
if(Environment.GetEnvironmentVariable("VOICE_BASELINE_CAPTURE")!="1")File.WriteAllText(Path.Combine(root,"ActualGuidance81.json"),new JavaScriptSerializer().Serialize(new{Menus=snapshot,Controls=ControlGuide.Entries.ToArray()}));
if(Environment.GetEnvironmentVariable("VOICE_BASELINE_CAPTURE")=="1"){File.WriteAllText(path,new JavaScriptSerializer().Serialize(snapshot));Console.WriteLine("Baseline79 vocabulary,190 storage IDs/default keys/access keys captured without activating any action.");return 0;}
if(!File.Exists(path))path=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"../fixtures/VoiceControlLegacy79.json"));
var expected=new JavaScriptSerializer().DeserializeObject(File.ReadAllText(path)) as Dictionary<string,object>;
var historicCommands=((object[])expected["Commands"]).Cast<string>().ToArray();
var chordCommands=new[]{"read all notes here","next note in chord","previous note in chord"};
Check(historicCommands.All(c=>VoiceNavigationForm.Commands.Contains(c)) &&
    VoiceNavigationForm.Commands.Length==historicCommands.Length+chordCommands.Length &&
    chordCommands.All(c=>VoiceNavigationForm.Commands.Contains(c)),
    "Historical voice commands remain accepted alongside the three chord phrases");
var aliases=(Dictionary<string,object>)expected["Aliases"];Check(aliases.Count==VoiceNavigationForm.AlternativePhrases.Count&&aliases.All(p=>VoiceNavigationForm.AlternativePhrases[p.Key]==(string)p.Value),"Every accepted alternative and its target remains identical to79");
var baseline=((object[])expected["Actions"]).Cast<Dictionary<string,object>>().ToArray();
var removed=new[]{"ChatGPT > Type a question","Voice > Start AI teacher lesson","Voice > Free reader replies: screen reader only","Voice > Stop spoken reader reply; keep microphone on","Voice > AI teacher setup..."};
var added=actions.Where(a=>a.Id.StartsWith("File > Continue saved PDF repair",StringComparison.Ordinal)).ToArray();
Check(baseline.Length==190&&added.Length==1&&added[0].Key==Keys.None&&added[0].BasicKey==Keys.None&&added[0].DefaultKey==Keys.None,"The saved-PDF action retains no direct key in the revised menu");
Check(removed.All(id=>baseline.Any(x=>(string)x["Id"]==id)&&!actions.Any(x=>x.Id==id)),"Five retired actions are absent while their historical IDs remain recorded in the baseline");
var old=baseline.Where(x=>((string)x["Id"]).StartsWith("Voice > ",StringComparison.Ordinal)&&!removed.Contains((string)x["Id"])).ToArray();
var surviving=actions.Where(a=>a.Id.StartsWith("Voice > ",StringComparison.Ordinal)).ToArray();Check(surviving.Length==old.Length,
    "Historical Voice actions remain present after the File menu audit. Old "+old.Length+", now "+surviving.Length+
    "; missing "+String.Join(" | ",old.Select(x=>(string)x["Id"]).Except(surviving.Select(x=>x.Id)).ToArray())+
    "; added "+String.Join(" | ",surviving.Select(x=>x.Id).Except(old.Select(x=>(string)x["Id"])).ToArray()));
for(int i=0;i<surviving.Length;i++){var a=surviving[i];bool retired=a.Id=="Voice > Silence speech"||a.Id=="Voice > Resume speech"||a.Id=="Voice > Remember voice key on/off"||a.Id=="Voice > Use Windows or AI voice";Check(a.Id==(string)old[i]["Id"]&&(int)a.Key==(retired?0:(int)old[i]["Key"])&&(int)a.BasicKey==(retired?0:(int)old[i]["Basic"])&&(int)a.DefaultKey==(retired?0:(int)old[i]["Default"]),"Voice command storage ID and surviving direct keys preserved after menu move: "+a.Id);}
var phrases=actions.Single(a=>a.Id=="Voice > Exact microphone phrases");Check(phrases.ToString().Contains("Voice control phrases")&&!phrases.ToString().Contains("Exact microphone"),"Shortcut chooser displays current caption while keeping its old storage ID");
phrases.Key=Keys.Control|Keys.Alt|Keys.Shift|Keys.F11;ReaderShortcutStore.Save((string)field.GetValue(null),actions);
}
using(var r=ReaderProbeSetup.Create()){var actions=(List<ReaderShortcutAction>)Get(r,"readerShortcutActions");Check(actions.Single(a=>a.Id=="Voice > Exact microphone phrases").Key==(Keys.Control|Keys.Alt|Keys.Shift|Keys.F11),"A custom key saved under the old ID reopens on Voice control phrases");}
using(var f=new VoiceNavigationForm(c=>c)){
Check(f.Text=="Voice control"&&!f.IsListening,"Opening the clearly named window keeps its microphone off");
string intro=String.Join(" ",All(f).OfType<Label>().Select(c=>c.Text));foreach(string text in new[]{"speaking supported commands","hands are on your instrument","Start listening","Stop listening","F8","F9","F12"})Check(intro.Contains(text),"Window introduces purpose, useful situation and distinct controls: "+text);
var status=(TextBox)Get(f,"status");Check(status.Text.StartsWith("Voice control off.")&&status.AccessibleName.StartsWith("Voice control status"),"Initial status names the feature and actual off state");f.Show();f.ShowExactPhrases();Application.DoEvents();Check(!f.IsListening&&status.Focused,"Reading the full phrase reference does not activate listening");f.Close();}
foreach(bool teacher in new[]{false,true})using(var f=new PracticeGuideForm("","",false,(a,b,c,d)=>Task.FromResult("unused"))){f.ConfigureRoute(teacher);Check(((Label)Get(f,"modeIntro")).Text.Contains(teacher?"conversational music guidance":"sends recognized questions after a pause"),"Conversation introduces its purpose and input behavior: "+teacher);if(!teacher)Check(((Button)Get(f,"converse")).Text=="Start microphone questions (sends on pause)","Question microphone names automatic sending before it starts");bool output=((CheckBox)Get(f,"windowsVoice")).Checked;bool repeat=((CheckBox)Get(f,"handsFree")).Checked;string priorStatus=((TextBox)Get(f,"status")).Text;bool routingHandled=f.HandleShortcutAsync(Keys.Control|Keys.Alt|Keys.W).GetAwaiter().GetResult();Check(!routingHandled&&((CheckBox)Get(f,"windowsVoice")).Checked==output&&((TextBox)Get(f,"status")).Text==priorStatus,"Retired routing command makes no change: "+teacher);f.HandleShortcutAsync(Keys.Control|Keys.Alt|Keys.H).GetAwaiter().GetResult();Check(((CheckBox)Get(f,"handsFree")).Checked==(teacher?repeat:!repeat),"Dictation-restart preference changes only on ChatGPT route: "+teacher);Check(Get(f,"teacher")==null&&Get(f,"conversationRecognizer")==null,"Inspecting routing and preference starts no teacher or dictation");}
foreach(var pair in new[]{new{Route="Voice > Voice control on/off",Topic=7},new{Route="Voice > Voice control phrases",Topic=7},new{Route="File > Open file...",Topic=0},new{Route="Ask or correct reading text (Ctrl+R)",Topic=10},new{Route="File > Find song tabs and chord charts",Topic=4},new{Route="File > Find notation",Topic=29},new{Route="Practice > Write or edit a practice reminder",Topic=23},new{Route="Practice > Automatic speed-increase status",Topic=6}})Check(FeatureTutorials.TopicForCommand(pair.Route)==pair.Topic,"Current command opens its actual related lesson: "+pair.Route);
string manual=File.ReadAllText("docs/SpeakTab User Manual.txt");foreach(string text in new[]{"Voice control on/off","Start continuous AI teacher","ChatGPT read-aloud","Write or edit a practice reminder","Automatic speed-increase status","AI teacher voice and key setup"})Check(manual.Contains(text),"Private manual explains the current named control: "+text);
Console.WriteLine("No microphone, provider or physical audio calls made.");return 0;
}catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}finally{field.SetValue(null,prior);}}
}
