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
   string italianSpeed=ContextHelp.TextFor(playback);
   Check(italianSpeed.Contains("velocità") && italianSpeed.Contains("Escape") &&
    !italianSpeed.Contains("Scales playback relative"),
    "Italian playback speed has Italian F1 guidance without an English paragraph");
  }
  using(var score=new Form()){
   var notes=new TextBox{AccessibleName="Notes and chords"};score.Controls.Add(notes);
   score.Show();notes.Focus();Application.DoEvents();
   string italianScore=ContextHelp.TextFor(score);
   Check(italianScore.StartsWith("SPOSTARSI NELLA MUSICA") &&
    italianScore.Contains("Ctrl+Page Down") && italianScore.Contains("Ctrl+Page Up") &&
    !italianScore.Contains("MOVE THROUGH MUSIC"),
    "Italian score F1 explains measure movement and uses the Italian topic");
  }
  using(var sheet=new Form()){
   sheet.Name="SheetMusicReader";
   var control=new TextBox{AccessibleName="SheetMusicReader"};sheet.Controls.Add(control);
   sheet.Show();control.Focus();Application.DoEvents();
   string italianSheet=ContextHelp.TextFor(sheet);
   Check(italianSheet.StartsWith("LETTURA DI SPARTITI STAMPATI") &&
    italianSheet.Contains("non è disponibile") && italianSheet.Contains("F2") &&
    !italianSheet.Contains("Local printed-sheet recognition"),
    "Italian printed-sheet F1 reports recognition unavailable in this release");
  }
 }finally{select.Invoke(null,new object[]{"en-US"});}
 using(var score=new Form()){
  var notes=new TextBox{AccessibleName="Notes and chords"};score.Controls.Add(notes);
  score.Show();notes.Focus();Application.DoEvents();
  string englishScore=ContextHelp.TextFor(score);
  Check(englishScore.StartsWith("MOVE THROUGH MUSIC") && englishScore.Contains("Ctrl+PageDown"),
   "Returning to English restores English F1 text and original measure keys");
 }
 using(var dialog=new EscapeDialog()){dialog.Show();int helpWindows=0;using(var timer=new Timer{Interval=100}){timer.Tick+=delegate{var help=Application.OpenForms.Cast<Form>().FirstOrDefault(x=>x.GetType().Name=="HelpForm");if(help!=null){helpWindows++;help.Close();timer.Stop();}};timer.Start();object[] args={Message.Create(dialog.Handle,0,IntPtr.Zero,IntPtr.Zero),Keys.F1};bool handled=(bool)typeof(EscapeDialog).GetMethod("ProcessCmdKey",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(dialog,args);Check(handled&&helpWindows==1&&!dialog.IsDisposed,"Dialog F1 opens help and returns without closing the original window");}}
 Console.WriteLine("Context help checks passed. Actual screen-reader announcements remain hands-on checks.");return 0;
 }catch(Exception e){Console.WriteLine(e.GetBaseException());return 1;}}
}
