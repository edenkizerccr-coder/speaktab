using System;using System.IO;using System.Linq;using System.Reflection;using System.Runtime.InteropServices;using System.Windows.Forms;using AccessibleGuitarTabReader;
class OpenScoreMenusProbe {
 static BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}
 static object Call(object o,string n,params object[] a){return o.GetType().GetMethod(n,F).Invoke(o,a);}
 static void Check(bool ok,string s){if(!ok)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 [DllImport("user32.dll",EntryPoint="PostMessageW")]static extern bool NativePostMessage(IntPtr h,uint m,IntPtr w,IntPtr l);
 static bool PostMessage(IntPtr h,uint m,IntPtr w,IntPtr l){if(m==0x100)ReaderProbeSetup.NeutralPostedKeyModifiers();return NativePostMessage(h,m,w,l);}
 static void Key(Control c,Keys key){PostMessage(c.Handle,0x100,new IntPtr((int)key),IntPtr.Zero);PostMessage(c.Handle,0x101,new IntPtr((int)key),IntPtr.Zero);for(int i=0;i<10;i++){Application.DoEvents();System.Threading.Thread.Sleep(10);}}
 static void CloseMenus(ReaderForm r){foreach(ToolStripMenuItem top in r.MainMenuStrip.Items)top.HideDropDown();Application.DoEvents();}
 [STAThread]static int Main(){int result=1;using(var host=new Form{ShowInTaskbar=false,Opacity=0,Width=1,Height=1}){host.Shown+=delegate{host.BeginInvoke((MethodInvoker)delegate{result=Run();host.Close();});};Application.Run(host);}return result;}
 static int Run(){try{
  string folder=Path.GetFullPath("work/open-score-menu-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);string path=Path.Combine(folder,"original.txt");string original="Original test\ne|--0--2--3--|\nB|-----------|\nG|-----------|\nD|-----------|\nA|-----------|\nE|-----------|";File.WriteAllText(path,original);
  using(var r=ReaderProbeSetup.Create()){
   var chat=(MainChatPanel)Get(r,"mainChat");chat.GetType().GetField("loading",F).SetValue(chat,true);r.OpenPath(path);r.ShowInTaskbar=false;r.Opacity=0;r.Show();Application.DoEvents();Call(r,"ReturnToReading");var list=(Control)Get(r,"eventList");list.Focus();Application.DoEvents();
   Check(!((Form)Get(r,"chatWindow")).Visible&&list.Focused,"Score is open and focused with ChatGPT closed");
   int selected=(int)Call(r,"SelectedGlobalIndex");
   Message scoreRight=Message.Create(list.Handle,0x100,new IntPtr((int)Keys.Right),IntPtr.Zero);Call(r,"ProcessCmdKey",scoreRight,Keys.Right);
   Check((int)Call(r,"SelectedGlobalIndex")!=selected,"Right Arrow in score moves to the next score position");
   Message scoreLeft=Message.Create(list.Handle,0x100,new IntPtr((int)Keys.Left),IntPtr.Zero);Call(r,"ProcessCmdKey",scoreLeft,Keys.Left);
   Check((int)Call(r,"SelectedGlobalIndex")==selected,"Left Arrow returns to the original score position");
   PostMessage(list.Handle,0x104,new IntPtr((int)Keys.Menu),new IntPtr(0x20380001));PostMessage(list.Handle,0x105,new IntPtr((int)Keys.Menu),new IntPtr(unchecked((int)0xC0380001)));Application.DoEvents();
   Check(r.MainMenuStrip.ContainsFocus && r.MainMenuStrip.Items[0].Selected,"Alt from the score focuses the first main menu");
   Key(r.MainMenuStrip,Keys.Escape);
   Check(list.Focused,"Escape from the menu bar restores score focus");
   PostMessage(list.Handle,0x104,new IntPtr((int)Keys.Menu),new IntPtr(0x20380001));PostMessage(list.Handle,0x105,new IntPtr((int)Keys.Menu),new IntPtr(unchecked((int)0xC0380001)));Application.DoEvents();
   Key(r.MainMenuStrip,Keys.Down);
   Check(((ToolStripMenuItem)r.MainMenuStrip.Items[0]).DropDown.Visible,"Down after Alt opens the selected main menu");
   var firstMenu=(ToolStripMenuItem)r.MainMenuStrip.Items[0];Key(firstMenu.DropDown,Keys.Right);
   Check(r.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Skip(1).Any(i=>i.DropDown.Visible) && (int)Call(r,"SelectedGlobalIndex")==selected,"Right after Alt and Down opens the next menu and preserves the score position");
   CloseMenus(r);list.Focus();Application.DoEvents();var practice=r.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(m=>m.Text.Replace("&","")=="Practice");practice.ShowDropDown();Application.DoEvents();
   Message message=Message.Create(list.Handle,0x100,new IntPtr((int)Keys.Right),IntPtr.Zero);Call(r,"ProcessCmdKey",message,Keys.Right);Application.DoEvents();
   Check((int)Call(r,"SelectedGlobalIndex")==selected,"Menu Right Arrow does not get stolen by score navigation");CloseMenus(r);
   practice.ShowDropDown();var toggle=practice.DropDownItems.OfType<ToolStripMenuItem>().Single(i=>i.Text.Replace("&","")=="Skip empty measures during navigation");bool before=toggle.Checked;toggle.Select();Key(practice.DropDown,Keys.Enter);
   Check(toggle.Checked!=before,"Enter activates the selected Practice menu command with a score open");CloseMenus(r);toggle.PerformClick();
   practice.ShowDropDown();var numbered=practice.DropDownItems.OfType<ToolStripMenuItem>().Single(i=>i.Text.Replace("&","").StartsWith("Jump to numbered bookmark"));numbered.Select();Key(practice.DropDown,Keys.Right);
   Check(numbered.DropDown.Visible,"Right Arrow enters the numbered-bookmark submenu with a score open");CloseMenus(r);
   Check((int)Call(r,"SelectedGlobalIndex")==selected&&File.ReadAllText(path)==original,"Menu navigation preserves the selected score position and original file");r.Close();
  }
  Console.WriteLine("No microphone, external service, private score or saved settings used.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}



