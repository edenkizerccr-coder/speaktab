using System;using System.IO;using System.Reflection;using System.Runtime.InteropServices;using System.Windows.Forms;using AccessibleGuitarTabReader;
class LoopFeedbackProbe {
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}
 static object Call(object o,string n,params object[] args){return o.GetType().GetMethod(n,F).Invoke(o,args);}
 static void Check(bool ok,string text){if(!ok)throw new Exception(text);Console.WriteLine("PASS: "+text);}
 [DllImport("user32.dll")]static extern bool GetKeyboardState(byte[] state);
 [DllImport("user32.dll")]static extern bool SetKeyboardState(byte[] state);
 static void Key(Control control,Keys code){
  var saved=new byte[256];GetKeyboardState(saved);var state=new byte[256];state[(int)Keys.ControlKey]=state[(int)Keys.ShiftKey]=128;
  try{Check(SetKeyboardState(state),"Synthetic modifier state set only on the test thread");Message m=Message.Create(control.Handle,0x100,new IntPtr((int)code),IntPtr.Zero);Check(control.PreProcessMessage(ref m),"Native score control consumes CtrlShift"+code);}
  finally{SetKeyboardState(saved);}
  Application.DoEvents();
 }
 static void RawZero(ReaderForm reader,bool down,Keys modifiers,int time){
  Call(reader,"ObserveLoopClearRawKey",Keys.D0,down,modifiers,time);
 }
 [StructLayout(LayoutKind.Sequential)]struct RawDevice {public ushort UsagePage,Usage;public uint Flags;public IntPtr Window;}
 [DllImport("user32.dll")]static extern uint GetRegisteredRawInputDevices([Out] RawDevice[] list,ref uint count,uint size);
 [STAThread]static int Main(){try{
  typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,Path.Combine(Path.GetTempPath(),"loop-shortcuts-"+Guid.NewGuid().ToString("N")+".json"));
  using(var r=ReaderProbeSetup.Create()){
   var chat=(MainChatPanel)Get(r,"mainChat");chat.GetType().GetField("loading",F).SetValue(chat,true);
   var chart=new BeatChart{Title="Loop feedback fixture",SourceText="Unchanged synthetic score"};for(int i=0;i<8;i++)chart.Beats.Add(new BeatStep{Bar=i/4+1,Beat=i%4+1,Detail="Original note "+i});
   Call(r,"DisplayBeatChart",chart,Path.GetFullPath("work/loop-feedback-fixture.txt"),false);r.ShowInTaskbar=false;r.Opacity=0;r.Show();Application.DoEvents();Call(r,"ReturnToReading");
   var score=(Control)Get(r,"eventList");var status=(TextBox)Get(r,"statusBox");Call(r,"GoToGlobalPosition",1,true);score.Focus();Key(score,Keys.D1);
   Check((int)Get(r,"loopStart")==1&&(int)Get(r,"loopEnd")==-1&&score.Focused,"Native CtrlShift1 sets loop start and preserves score focus");
   Check(status.AccessibleRole==AccessibleRole.Alert&&status.AccessibleName.Contains("Loop start set"),"Explicit loop start exposes an accessible confirmation");
   Call(r,"GoToGlobalPosition",5,true);Key(score,Keys.D2);
   Check((int)Get(r,"loopEnd")==5&&(bool)Get(r,"loopEnabled")&&score.Focused,"Native CtrlShift2 enables the selected range without moving focus");
   Check(status.AccessibleRole==AccessibleRole.Alert&&status.AccessibleName.Contains("Loop enabled"),"Explicit loop end exposes an accessible confirmation");
   Key(score,Keys.D0);Check(!(bool)Get(r,"loopEnabled")&&(int)Get(r,"loopStart")==-1,"Native CtrlShift0 clears the loop");
   Check(status.AccessibleRole==AccessibleRole.Alert&&status.AccessibleName.Contains("Loop cleared"),"Explicit loop clear exposes an accessible confirmation");
   var devices=new RawDevice[8];uint count=(uint)devices.Length;
   uint found=GetRegisteredRawInputDevices(devices,ref count,(uint)Marshal.SizeOf(typeof(RawDevice)));
   Check(found!=uint.MaxValue&&Array.Exists(devices,d=>d.UsagePage==1&&d.Usage==6&&d.Flags==0&&d.Window==r.Handle),"Windows registered the Reader for foreground keyboard input with ordinary key delivery intact");
   var clear=(ToolStripMenuItem)Get(r,"clearLoopMenu");int invocations=0;clear.Click+=delegate{invocations++;};
   Key(score,Keys.D1);Call(r,"GoToGlobalPosition",5,true);Key(score,Keys.D2);
   var mods=Keys.Control|Keys.Shift;
   RawZero(r,true,mods,100);RawZero(r,true,mods,101);
   Check((bool)Get(r,"loopEnabled"),"A raw make or repeat allows the ordinary command to run first");
   RawZero(r,false,Keys.None,105);
   Check(invocations==1&&!(bool)Get(r,"loopEnabled")&&score.Focused,"Raw top-row zero clears once when the ordinary key is swallowed, even if modifiers are released first");
   Key(score,Keys.D1);Key(score,Keys.D2);
   RawZero(r,true,mods,200);Key(score,Keys.D0);RawZero(r,false,mods,205);
   Check(invocations==2&&!(bool)Get(r,"loopEnabled"),"Raw release does not repeat the normal keyboard action");
   Key(score,Keys.D1);Key(score,Keys.D2);
   Key(score,Keys.D0);Call(r,"RecordLegacyLoopClear",300);RawZero(r,true,mods,300);RawZero(r,false,mods,305);
   Check(invocations==3,"Legacy-first ordering does not repeat the keyboard action");
   Key(score,Keys.D1);Key(score,Keys.D2);
   RawZero(r,true,Keys.Control,400);RawZero(r,false,Keys.Control,405);
   Call(r,"ObserveLoopClearRawKey",Keys.NumPad0,true,mods,410);
   Call(r,"ObserveLoopClearRawKey",Keys.NumPad0,false,mods,415);
   Check(invocations==3&&(bool)Get(r,"loopEnabled"),"Other modifiers and numeric keypad zero leave the loop alone");
   clear.ShortcutKeys=Keys.Control|Keys.Shift|Keys.F11;
   RawZero(r,true,mods,500);RawZero(r,false,mods,505);
   Check(invocations==3&&(bool)Get(r,"loopEnabled"),"The fallback respects a custom Clear loop shortcut");
   clear.ShortcutKeys=mods|Keys.D0;
   RawZero(r,true,mods,600);Call(r,"ResetRawLoopClear");RawZero(r,false,mods,605);
   Check(invocations==3&&(bool)Get(r,"loopEnabled"),"Losing Reader activation cancels a pending clear");
   clear.PerformClick();
   Check(invocations==4&&!(bool)Get(r,"loopEnabled"),"The Practice menu still clears the loop");
   Key(score,Keys.P);Check(score.Focused&&status.AccessibleRole!=AccessibleRole.Alert&&status.Text.Contains("Playback stopped"),"Explicit playback stop returns to the selected score row without a status alert");
   int changes=0;status.TextChanged+=delegate{changes++;};Call(r,"GoToGlobalPosition",6,true);Check(changes==0,"Ordinary score navigation emits no new operation status");r.Close();
  }return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}

