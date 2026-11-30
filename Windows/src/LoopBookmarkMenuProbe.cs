using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Threading.Tasks;using System.Windows.Forms;using AccessibleGuitarTabReader;
class LoopBookmarkMenuProbe {
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}
 static object Call(object o,string n,params object[] a){return o.GetType().GetMethod(n,F).Invoke(o,a);}
 static void Set(object o,string n,object v){o.GetType().GetField(n,F).SetValue(o,v);}
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static bool Key(object r,Control target,Keys key){Message m=Message.Create(target.Handle,0x100,new IntPtr((int)(key&Keys.KeyCode)),IntPtr.Zero);return (bool)Call(r,"ProcessCmdKey",m,key);}
 static void Chat(ReaderForm r,Keys k){((Task<bool>)Call(r,"HandleChatShortcut",k)).GetAwaiter().GetResult();for(int i=0;i<10;i++){Application.DoEvents();System.Threading.Thread.Sleep(10);}}
 [STAThread]static int Main(){int result=1;using(var host=new Form{ShowInTaskbar=false,Opacity=0,Width=1,Height=1}){host.Shown+=delegate{host.BeginInvoke((MethodInvoker)delegate{result=Run();host.Close();});};Application.Run(host);}return result;} static int Run(){try{
  string folder=Path.GetFullPath("work/loop-menu60-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);string keys=Path.Combine(folder,"keys.json");
  typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,keys);
  using(var r=ReaderProbeSetup.Create()){
   var chat=(MainChatPanel)Get(r,"mainChat");Set(chat,"loading",true);r.ShowInTaskbar=false;r.Opacity=0;r.Show();Application.DoEvents();
   var tabs=(TabControl)Get(chat,"conversations");var regular=(PracticeGuideForm)Get(chat,"guide");var teacher=(PracticeGuideForm)Get(chat,"teacherGuide");
   Chat(r,Keys.F5);Chat(r,Keys.Control|Keys.Alt|Keys.O);
   Console.WriteLine("FOCUSSTATE regular settings="+((Control)Get(regular,"voiceSettings")).Visible+" speak="+((CheckBox)Get(regular,"speak")).Focused+" readerfocus="+r.ContainsFocus+" tab="+tabs.SelectedIndex+" split="+!((Form)Get(r,"chatWindow")).Visible+" modifiers="+Control.ModifierKeys);
   Check(((Control)Get(regular,"voiceSettings")).Visible&&((CheckBox)Get(regular,"speak")).Focused,"Voice settings opens a visible selectable control from ChatGPT");
   Chat(r,Keys.Control|Keys.Alt|Keys.V);
   Check(tabs.SelectedIndex==1&&((ComboBox)Get(teacher,"voice")).Focused&&!chat.LiveTeacherActive,"Choose AI voice enters teacher settings without a microphone");
   Chat(r,Keys.Control|Keys.Alt|Keys.O);Check(((TextBox)Get(teacher,"voiceKey")).Focused,"Teacher settings focuses its visible key control");
   Chat(r,Keys.Control|Keys.Alt|Keys.C);Check(tabs.SelectedIndex==0&&((TextBox)Get(regular,"status")).Focused,"ChatGPT connection menu focuses readable status");
   foreach(var guide in new[]{regular,teacher}){
    tabs.SelectedIndex=guide==regular?0:1;guide.FocusQuestion();
    foreach(var top in r.MainMenuStrip.Items.OfType<ToolStripMenuItem>()){
     int amp=top.Text.IndexOf('&');Keys k=Keys.Alt|(Keys)Char.ToUpperInvariant(top.Text[amp+1]);
     Check(Key(guide,(Control)Get(guide,"question"),k)&&top.DropDown.Visible,"Main menu opens from embedded "+guide.Text+": "+top.Text.Replace("&",""));top.HideDropDown();
    }
   }
   string scoreFile=Path.Combine(folder,"original.txt");File.WriteAllText(scoreFile,"Untouched original source");var chart=new BeatChart{Title="Loop key test",SourceText="Untouched original source"};for(int i=0;i<12;i++)chart.Beats.Add(new BeatStep{Bar=i+1,Beat=1,Detail="Original note "+i});Call(r,"DisplayBeatChart",chart,scoreFile,false);Call(r,"ReturnToReading");
   for(int i=0;i<10;i++){Call(r,"GoToGlobalPosition",i,false);Call(r,"Bookmark",false);}
   var actions=(List<ReaderShortcutAction>)Get(r,"readerShortcutActions");Check(actions.Where(a=>a.Key!=Keys.None).GroupBy(a=>a.Key).All(g=>g.Count()==1),"Every assigned action has a unique key");
   var list=(Control)Get(r,"eventList");list.Focus();
   for(int n=1;n<=10;n++){Keys k=Keys.Alt|Keys.Shift|(Keys)((int)Keys.D0+n%10);Check(Key(r,list,k)&&(int)Call(r,"SelectedGlobalIndex")==n-1,"Actual AltShift bookmark dispatch reaches bookmark "+n);}
   Call(r,"GoToGlobalPosition",2,false);Check(Key(r,list,Keys.Control|Keys.Shift|Keys.D1)&&(int)Get(r,"loopStart")==2,"CtrlShift1 sets loop start instead of jumping to a bookmark");
   Call(r,"GoToGlobalPosition",5,false);Check(Key(r,list,Keys.Control|Keys.Shift|Keys.D2)&&(int)Get(r,"loopEnd")==5&&(bool)Get(r,"loopEnabled"),"CtrlShift2 enables the intended loop end");
   Check(Key(r,list,Keys.Control|Keys.Shift|Keys.D0)&&!(bool)Get(r,"loopEnabled")&&(int)Get(r,"loopStart")==-1,"CtrlShift0 clears loop instead of jumping to bookmark10");
   var range=actions.Single(a=>a.Id=="Practice > Loop a measure range...");Check(range.Key==(Keys.Control|Keys.Shift|Keys.D9),"CtrlShift9 is the measure-range menu command");
   var bookmark=actions.Single(a=>a.Id.EndsWith(" > Go to bookmark 1"));var loop=actions.Single(a=>a.Id=="Practice > Set loop start at selected beat");Check(ReaderShortcutStore.Validate(actions,loop,bookmark.Key)!=null,"Custom assignment rejects duplicate bookmark key");
   File.WriteAllText(keys,"{\"Practice > Set loop start at selected beat\":"+(int)(Keys.Control|Keys.Alt|Keys.Shift|Keys.D1)+"}");
   r.Close();
  }
  using(var r=ReaderProbeSetup.Create()){var actions=(List<ReaderShortcutAction>)Get(r,"readerShortcutActions");Check(actions.Single(a=>a.Id=="Practice > Set loop start at selected beat").Key==(Keys.Control|Keys.Shift|Keys.D1),"Saved old four-modifier loop default migrates without editing private settings");}
  Console.WriteLine("No network, microphone, paid service or personal settings used.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
