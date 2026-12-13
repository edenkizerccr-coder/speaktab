using System;using System.Linq;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class ContextHelpProbe {
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 [STAThread]static int Main(){try{
 using(var root=new Form()){var box=new TextBox{AccessibleName="ChatGPT answer model"};root.Controls.Add(box);root.Show();box.Focus();Application.DoEvents();Check(ContextHelp.TextFor(root).Contains("Enter sends"),"Model focus explains the current ChatGPT question controls");box.AccessibleName="Notes and chords";Check(ContextHelp.TextFor(root).Contains("simultaneous"),"Score focus explains vertical and horizontal navigation");box.AccessibleName="Current chord or tab note explanation";Check(ContextHelp.TextFor(root).Contains("READ THE DETAILS"),"Explanation focus gets detail help");box.AccessibleName="Saved description text file path";Check(ContextHelp.TextFor(root).Contains("SAVE AND REOPEN"),"Saved path focus explains reopening");box.AccessibleName="Source tab text editor";Check(ContextHelp.TextFor(root).Contains("SOURCE MUSIC"),"Source focus explains source versus positions");}
 using(var voice=new VoiceNavigationForm(s=>s)){string help=ContextHelp.TextFor(voice);Check(help.Contains("VOICE CONTROL")&&help.Contains("supported spoken app commands")&&help.Contains("needs no AI account")&&help.Contains("Ctrl+Alt+L"),"Voice control help explains its purpose, local access and actual toggle");}
 var select=typeof(PlaybackSettingsForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale",true)
  .GetMethod("Select",BindingFlags.Static|BindingFlags.NonPublic);
 select.Invoke(null,new object[]{"it-IT"});
 try{
  using(var playback=new PlaybackSettingsForm(100,90,false)){
   playback.Show();Application.DoEvents();
   var panel=playback.Controls.OfType<FlowLayoutPanel>().Single();
   var speed=panel.Controls.OfType<NumericUpDown>().Single(c=>c.AccessibleName=="Percentuale della velocità di riproduzione");
   speed.Focus();Application.DoEvents();
   Check(ContextHelp.TextFor(playback).Contains("Scales playback relative to the current score or practice tempo."),
    "Italian playback speed retains its specific F1 guidance");
  }
 }finally{select.Invoke(null,new object[]{"en-US"});}
 using(var dialog=new EscapeDialog()){dialog.Show();int helpWindows=0;using(var timer=new Timer{Interval=100}){timer.Tick+=delegate{var help=Application.OpenForms.Cast<Form>().FirstOrDefault(x=>x.GetType().Name=="HelpForm");if(help!=null){helpWindows++;help.Close();timer.Stop();}};timer.Start();object[] args={Message.Create(dialog.Handle,0,IntPtr.Zero,IntPtr.Zero),Keys.F1};bool handled=(bool)typeof(EscapeDialog).GetMethod("ProcessCmdKey",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(dialog,args);Check(handled&&helpWindows==1&&!dialog.IsDisposed,"Dialog F1 opens help and returns without closing the original window");}}
 Console.WriteLine("Context help checks passed. Actual screen-reader announcements remain hands-on checks.");return 0;
 }catch(Exception e){Console.WriteLine(e.GetBaseException());return 1;}}
}
