using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using AccessibleGuitarTabReader;
class MainChatProbe {
 static object Field(object o,string n){return o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o);}
 static void Check(bool b,string name){if(!b)throw new Exception(name);Console.WriteLine("PASS: "+name);}
 [STAThread] static void Main(){
  AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs e){using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(e.Name).Name+".dll")){if(stream==null)return null;var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);}};
  Application.EnableVisualStyles();
  using(var reader=ReaderProbeSetup.Create()){
   var panel=(MainChatPanel)Field(reader,"mainChat");Check(panel!=null && panel.Parent is Form && Object.ReferenceEquals(panel.Parent,Field(reader,"chatWindow")),"ChatGPT panel lives in its own reader window");
   var guide=(PracticeGuideForm)Field(panel,"guide");Check(!guide.TopLevel,"Voice and conversation remain inside the ChatGPT window");
   reader.OpenPath(TestPaths.Fixture("continuation-tab.txt"));Check(((TabDocument)Field(reader,"document")).Events.Count>0,"Original selectable tab opens with its supplied positions");reader.Show();Application.DoEvents();reader.CreateControl();reader.PerformLayout();panel.PerformLayout();guide.PerformLayout();
   Check(!((Form)Field(reader,"chatWindow")).Visible,"Conversation pane starts hidden");Check(!guide.Visible,"Voice controls stay inside the closed conversation window");
   var menus=reader.MainMenuStrip.Items;Check(menus.Count==9,"File, Navigate, Playback, Practice, ChatGPT, AI teacher, Voice control, Settings and Help menus available");
   using(var bitmap=new Bitmap(reader.Width,reader.Height)){reader.DrawToBitmap(bitmap,new Rectangle(Point.Empty,reader.Size));bitmap.Save("work/main-menu-preview.png");}
   var partial=new BeatChart{Title="Partial test",PdfReadPages=9,PdfTotalPages=60,SourceText="Partial test"};partial.Beats.Add(new BeatStep{Bar=1,Beat=1,Detail="Test note"});typeof(ReaderForm).GetMethod("DisplayBeatChart",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(reader,new object[]{partial,"course.pdf",false});Check(((TextBox)Field(reader,"statusBox")).Text.StartsWith("PARTIAL PDF IMPORT: Read 9 of 60"),"Partial import is prominent in main reader status");
  }
  int count=0;string previous="";string full=new string('x',6000);
  using(var guide=new PracticeGuideForm("Test","",true,(q,s,h,t)=>{count++;previous=h;return Task.FromResult(full);})){
   ((CheckBox)Field(guide,"speak")).Checked=false;
   ((TextBox)Field(guide,"question")).Text="Give me full detail";
   guide.ShowInTaskbar=false;guide.Opacity=0;guide.Show();((TextBox)Field(guide,"question")).Focus();guide.HandleShortcutAsync(Keys.Enter).GetAwaiter().GetResult();
   Check(((TextBox)Field(guide,"answer")).Text.Length==6000,"Full answer retained without a brief limit");
   ((TextBox)Field(guide,"question")).Text="Explain further";
   guide.ShowInTaskbar=false;guide.Opacity=0;guide.Show();((TextBox)Field(guide,"question")).Focus();guide.HandleShortcutAsync(Keys.Enter).GetAwaiter().GetResult();
   Check(count==2 && previous.Contains(full),"Follow-up retains full previous answer");
   var speed=(ComboBox)Field(guide,"speechSpeed");int before=speed.SelectedIndex;
   guide.HandleShortcutAsync(Keys.Control|Keys.Alt|Keys.Up).GetAwaiter().GetResult();Check(speed.SelectedIndex==before+1,"Keyboard shortcut increases speech speed");
   guide.HandleShortcutAsync(Keys.Control|Keys.Alt|Keys.Down).GetAwaiter().GetResult();Check(speed.SelectedIndex==before,"Keyboard shortcut reduces speech speed");
   var local=(CheckBox)Field(guide,"windowsVoice");bool initial=local.Checked;
   bool retired=guide.HandleShortcutAsync(Keys.Control|Keys.Alt|Keys.W).GetAwaiter().GetResult();Check(!retired&&local.Checked==initial,"Retired routing key leaves written speech choice unchanged");
   guide.HandleShortcutAsync(Keys.F9).GetAwaiter().GetResult();Check(!(bool)Field(guide,"conversationWanted"),"F9 stops conversation");
   Check(((TextBox)Field(guide,"voiceKey")).UseSystemPasswordChar,"Voice API key remains masked");
  }
  Check((double)NaturalVoiceClient.SpeechRequest("test","marin",1.5)["speed"]==1.5,"AI voice request carries selected speed");
  string passage=new string('z',7000);Check(String.Join("",NaturalVoiceClient.SpeechChunks(passage).ToArray())==passage,"Long speech split without truncation");
  Console.WriteLine("Main screen and conversation checks passed. Live microphone and paid voice not tested.");
 }
}
