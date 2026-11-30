using System;using System.Collections.Generic;using System.Linq;using System.Reflection;using System.Threading.Tasks;using System.Windows.Forms;using AccessibleGuitarTabReader;
class QuietInterfaceProbe {
 static BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Get(object o,string n){return o.GetType().GetField(n,f).GetValue(o);}
 static void Set(object o,string n,object v){o.GetType().GetField(n,f).SetValue(o,v);}
 static object Call(object o,string n,params object[] a){return o.GetType().GetMethod(n,f).Invoke(o,a);}
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 [STAThread]static int Main(){try{using(var reader=ReaderProbeSetup.Create()){
  var chat=(MainChatPanel)Get(reader,"mainChat");Set(chat,"loading",true);
  var regular=(PracticeGuideForm)Get(chat,"guide");var teacher=(PracticeGuideForm)Get(chat,"teacherGuide");
  var reports=new List<string>();chat.StatusChanged+=s=>reports.Add(s);
  var status=(TextBox)Get(teacher,"status");
  foreach(string s in new[]{"Listening to you. F9 ends lesson.","Speech ended. Waiting for the service to receive your message. Microphone remains on.","Spoken message received. Preparing the teacher request.","Message received. Teacher is preparing a reply.","Teacher speaking. You can interrupt; F9 ends lesson.","Reply complete. Microphone remains on; speak when ready. F9 stops."})status.Text=s;
  Check(reports.Count==0&&status.AccessibleName=="Status"&&status.AccessibleRole!=AccessibleRole.Alert,"Normal conversation turns emit no forced alert or repeated conversation-status name");
  status.Text="Teacher listening. Speak naturally; F9 stops.";Check(reports.Count==1,"Actual teacher connection emits one important status event");
  status.Text="Could not start live lesson. Synthetic failure. Microphone off.";Check(reports.Count==2,"Teacher connection failure remains announced");
  var regStatus=(TextBox)Get(regular,"status");regular.StopConversation();Check(regStatus.Text=="Ready."&&reports.Count==2,"Leaving idle typed ChatGPT never claims a microphone was stopped");
  Check(Get(regular,"conversationRecognizer")==null&&Get(regular,"microphone")==null&&!chat.LiveTeacherActive,"Opening and closing idle conversations creates no microphone or teacher session");
  reader.ShowInTaskbar=false;reader.Opacity=0;reader.Show();Application.DoEvents();
  ((Task<bool>)Call(reader,"HandleChatShortcut",Keys.F5)).GetAwaiter().GetResult();
  var question=(TextBox)Get(regular,"question");question.Focus();teacher.SetConnectionStatus("Teacher status checked.");Check(question.Focused,"Updating connection status does not steal question focus");
  var split=(Form)Get(reader,"chatWindow");Call(reader,"ReturnToReading");
  var fake=new LiveGuitarTeacher(()=>Task.FromResult("test"));Set(teacher,"teacher",fake);
  var key=new KeyEventArgs(Keys.F12);Call(reader,"OnReaderKeyDown",reader,key);
  Check(key.SuppressKeyPress&&!teacher.SpeechMuted&&!regular.SpeechMuted&&fake.SpeakReplies&&(bool)Get(reader,"quietPlaybackAnnouncements")&&!split.Visible&&chat.LiveTeacherActive,"F12 quiets announcements while retaining teacher audio, score view and teacher session");
  Call(reader,"OnReaderKeyDown",reader,new KeyEventArgs(Keys.F12));Check(!teacher.SpeechMuted&&!(bool)Get(reader,"quietPlaybackAnnouncements")&&chat.LiveTeacherActive,"Second F12 resumes speech without changing the microphone session");
  Message message=Message.Create(question.Handle,0x100,new IntPtr((int)Keys.F12),IntPtr.Zero);object[] args={message,Keys.F12};
  Check((bool)typeof(MainChatPanel).GetMethod("ProcessCmdKey",f).Invoke(chat,args)&&!teacher.SpeechMuted&&fake.SpeakReplies&&(bool)Get(reader,"quietPlaybackAnnouncements"),"F12 from embedded chat controls also leaves teacher audio on");typeof(MainChatPanel).GetMethod("ProcessCmdKey",f).Invoke(chat,args);
  var tuning=(ComboBox)Get(reader,"tuningBox");var saved=(TextBox)Get(reader,"savedFileBox");Check(!tuning.Parent.Visible&&!saved.Parent.Visible,"Tuning and saved path are absent from the default reader controls");
  Call(reader,"FocusCurrentTuning");Check(tuning.Visible&&tuning.Focused,"Tuning remains reachable on demand");Call(reader,"FocusSavedFilePath");Check(saved.Visible&&saved.Focused,"Saved path remains reachable on demand");Call(reader,"ReturnToReading");Check(!tuning.Parent.Visible&&!saved.Parent.Visible,"Returning to the score restores the simpler reader");
  teacher.StopConversation();Check(status.Text=="Microphone stopped.","Stopping an active teacher clearly reports the microphone transition");
  reader.Close();
 }Console.WriteLine("No real microphone, network, paid AI, audio or screen-reader settings used.");return 0;}catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
