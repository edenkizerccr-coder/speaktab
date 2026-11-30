using System;using System.Collections.Generic;using System.Reflection;using System.Threading;using System.Threading.Tasks;using System.Web.Script.Serialization;using System.Windows.Forms;using System.IO;using System.Linq;using AccessibleGuitarTabReader;
class LiveTeacherReliabilityProbe {
 static BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;
 static void Check(bool ok,string text){if(!ok)throw new Exception(text);Console.WriteLine("PASS: "+text);}
 static object Get(object o,string n){return o.GetType().GetField(n,f).GetValue(o);}
 static void Set(object o,string n,object v){o.GetType().GetField(n,f).SetValue(o,v);}
 static void Emit(LiveGuitarTeacher t,string json){((Task)t.GetType().GetMethod("HandleEventAsync",f).Invoke(t,new object[]{new JavaScriptSerializer().DeserializeObject(json)})).GetAwaiter().GetResult();}
 [STAThread]static int Main(){var storage=typeof(VoicePreferences).GetField("StoragePath",BindingFlags.Static|BindingFlags.NonPublic);object prior=storage.GetValue(null);try{
  string folder=Path.Combine(Path.GetTempPath(),"SpeakTabLive55-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);storage.SetValue(null,Path.Combine(folder,"voice.json"));
  var json=new JavaScriptSerializer();string config=json.Serialize(LiveGuitarTeacher.SessionConfiguration("marin","context",false));Check(config.Contains("\"output_modalities\":[\"text\"]")&&config.Contains("\"rate\":24000"),"Screen reader session requests text with microphone audio input retained");
  var sent=new List<string>();var statuses=new List<string>();string answer="",memory="";bool ended=false;
  using(var teacher=new LiveGuitarTeacher(()=>Task.FromResult("fresh context"))){
   Set(teacher,"messageSendOverride",new Func<object,Task>(o=>{sent.Add(json.Serialize(o));return Task.FromResult(0);}));teacher.Status+=s=>statuses.Add(s);teacher.Transcript+=(s,student)=>{if(!student)answer=s;};teacher.MemoryTranscript+=(s,student,key)=>{if(!student)memory=s;};teacher.Ended+=()=>ended=true;
   teacher.SpeakReplies=false;teacher.AskTextAsync("Test typed question").GetAwaiter().GetResult();
   Check(sent.Count==2&&sent[0].Contains("input_text")&&sent[0].Contains("Test typed question")&&sent[1].Contains("\"output_modalities\":[\"text\"]"),"Typed live question is actually sent once and requests text instead of audio");
   Check(statuses.Any(s=>s.StartsWith("Sending typed"))&&statuses.Any(s=>s.StartsWith("Message sent")),"Typed send exposes sending and successful sent states");
   Emit(teacher,"{\"type\":\"response.created\",\"response\":{\"id\":\"r1\"}}");
   Emit(teacher,"{\"type\":\"response.output_text.done\",\"response_id\":\"r1\",\"text\":\"Complete readable answer\"}");
   Emit(teacher,"{\"type\":\"response.done\",\"response\":{\"id\":\"r1\",\"status\":\"completed\"}}");
   Check(answer=="Complete readable answer"&&memory==answer&&statuses.Last().Contains("F6"),"Text reply reaches full answer, lesson memory and screen-reader-ready status");
   teacher.SendMicrophoneTurnAsync().GetAwaiter().GetResult();Check(sent.Last().Contains("input_audio_buffer.commit"),"Low-level explicit commit still works independently of the continuous teacher shortcut");
   Emit(teacher,"{\"type\":\"error\",\"error\":{\"code\":\"input_audio_buffer_commit_empty\"}}");Check(!ended&&statuses.Last().Contains("No unsent speech"),"An empty explicit send reports no speech without ending the microphone");
   sent.Clear();Emit(teacher,"{\"type\":\"input_audio_buffer.speech_started\",\"item_id\":\"spoken1\"}");Emit(teacher,"{\"type\":\"input_audio_buffer.committed\"}");Emit(teacher,"{\"type\":\"input_audio_buffer.committed\"}");Check(sent.Count(s=>s.Contains("response.create"))==1,"Automatic speech commit still makes exactly one response");
   teacher.SpeakReplies=true;teacher.AskTextAsync("Now speak").GetAwaiter().GetResult();Check(sent.Last().Contains("\"output_modalities\":[\"audio\"]"),"Voice can be restored for the next reply in the same connection");
  }
  using(var form=new PracticeGuideForm("test","",false,null)){
   var check=(CheckBox)Get(form,"speak");check.Checked=true;check.Checked=false;Check(!VoicePreferences.Load().Speak,"Unchecking spoken replies immediately saves screen-reader-only preference");
   var status=(TextBox)Get(form,"status");Check(status.AccessibleRole!=AccessibleRole.Alert&&status.Text.Contains("Screen reader only"),"Reply-mode feedback remains readable without forced conversation alerts");
  }
  using(var form=new PracticeGuideForm("test","",false,null))Check(!((CheckBox)Get(form,"speak")).Checked,"Screen reader preference survives reopening without another setup save");
  foreach(int rate in new[]{24000,48000,44100}){
   byte[] input=new byte[rate*2];for(int i=0;i<rate;i++){short value=(short)(Math.Sin(2*Math.PI*440*i/rate)*12000);input[i*2]=(byte)(value&255);input[i*2+1]=(byte)((value>>8)&255);}
   var whole=new LiveMicrophonePcmConverter(rate).Convert(input);var parts=new List<byte>();var c=new LiveMicrophonePcmConverter(rate);int start=0;while(start<input.Length){int count=Math.Min(146,input.Length-start);byte[] chunk=new byte[count];Array.Copy(input,start,chunk,0,count);parts.AddRange(c.Convert(chunk));start+=count;}
   Check(Math.Abs(whole.Length/2-24000)<=1&&parts.SequenceEqual(whole),rate+" Hz capture resamples to 24 kHz with chunk boundaries and duration preserved");
  }
  Console.WriteLine("No microphone recording, real AI connection, API key or physical screen reader used.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}finally{storage.SetValue(null,prior);}}
}
