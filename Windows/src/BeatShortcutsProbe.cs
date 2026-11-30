using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Runtime.InteropServices;using System.Windows.Forms;using AccessibleGuitarTabReader;
class BeatShortcutsProbe
{
 [DllImport("user32.dll",EntryPoint="PostMessageW")]static extern bool NativePostMessage(IntPtr hwnd,uint message,IntPtr wParam,IntPtr lParam);
 static bool PostMessage(IntPtr hwnd,uint message,IntPtr wParam,IntPtr lParam){if(message==0x100)ReaderProbeSetup.NeutralPostedKeyModifiers();return NativePostMessage(hwnd,message,wParam,lParam);}
 // Posted unmodified arrows need a neutral calling-thread keyboard state.
 // This does not release physical keys or change another application's state.
 [DllImport("user32.dll")]static extern bool GetKeyboardState(byte[] state);
 [DllImport("user32.dll")]static extern bool SetKeyboardState(byte[] state);
 static void NeutralArrowModifiers(){var state=new byte[256];if(!GetKeyboardState(state))throw new Exception("Cannot read test-thread keyboard state");foreach(int key in new[]{16,17,18,160,161,162,163,164,165})state[key]=0;if(!SetKeyboardState(state))throw new Exception("Cannot establish neutral test-thread arrow modifiers");}
 static BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object reader,string name){return reader.GetType().GetField(name,F).GetValue(reader);}
 static object Call(object reader,string name,params object[] args){return reader.GetType().GetMethod(name,F).Invoke(reader,args);}
 static void Check(bool ok,string text){if(!ok){foreach(Form form in Application.OpenForms){var reader=form as ReaderForm;if(reader!=null){var list=(Control)Get(reader,"eventList");Console.WriteLine("FAILSTATE position="+Position(reader)+" listfocus="+list.Focused+" active="+(reader.ActiveControl==null?"null":reader.ActiveControl.GetType().Name)+" modifiers="+Control.ModifierKeys);}}throw new Exception(text);}Console.WriteLine("PASS: "+text);}
 static int Position(ReaderForm reader){return (int)Call(reader,"SelectedGlobalIndex");}
 static bool Command(ReaderForm reader,Keys keys){Message message=Message.Create(reader.Handle,0x100,new IntPtr((int)(keys&Keys.KeyCode)),IntPtr.Zero);return (bool)Call(reader,"ProcessCmdKey",message,keys);}
 static void Arrow(Control control,Keys key){NeutralArrowModifiers();PostMessage(control.Handle,0x100,new IntPtr((int)key),IntPtr.Zero);PostMessage(control.Handle,0x101,new IntPtr((int)key),IntPtr.Zero);Application.DoEvents();}
 [STAThread]static int Main(){try{
  string folder=Path.GetFullPath("work/beat-shortcuts-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);string score=Path.Combine(folder,"original.musicxml");
  string note="<note><pitch><step>E</step><octave>4</octave></pitch><duration>1</duration><staff>1</staff></note>";
  string music="<score-partwise><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes>"+String.Concat(Enumerable.Repeat(note,4))+"</measure><measure number='2'>"+String.Concat(Enumerable.Repeat(note,4))+"</measure></part></score-partwise>";File.WriteAllText(score,music);
  using(var reader=ReaderProbeSetup.Create()){
   reader.OpenPath(score);reader.Show();Application.DoEvents();var list=(StableScoreList)Get(reader,"eventList");list.Focus();Application.DoEvents();
   var actions=(List<ReaderShortcutAction>)Get(reader,"readerShortcutActions");
   var next=actions.Single(a=>a.Id.EndsWith(" > Next position (Right Arrow in score)"));
   var previous=actions.Single(a=>a.Id.EndsWith(" > Previous position (Left Arrow in score)"));
   Check(next.BasicKey==(Keys.Alt|Keys.Shift|Keys.PageDown)&&next.Item.ShortcutKeys==next.BasicKey,"Next beat has a fixed direct Alt Shift PageDown menu shortcut");
   Check(previous.BasicKey==(Keys.Alt|Keys.Shift|Keys.PageUp)&&previous.Item.ShortcutKeys==previous.BasicKey,"Previous beat has a fixed direct Alt Shift PageUp menu shortcut");
   Check(next.Item.AccessibleName.Contains("shortcut")&&previous.Item.AccessibleName.Contains("shortcut"),"Accessible menu labels expose both direct beat shortcuts");
   Check(actions.Single(a=>a.Id.EndsWith(" > Next measure")).BasicKey==(Keys.Control|Keys.PageDown)&&actions.Single(a=>a.Id.EndsWith(" > Previous measure")).BasicKey==(Keys.Control|Keys.PageUp),"Existing Ctrl PageDown and PageUp measure shortcuts stay fixed");
   Check(actions.Where(a=>a.BasicKey!=Keys.None).All(a=>a.Key==a.BasicKey),"Every established basic shortcut remains assigned to its original command");
   Check(actions.Where(a=>a.Key!=Keys.None).GroupBy(a=>a.Key).All(group=>group.Count()==1),"Direct beat keys do not collide with any existing menu shortcut");
   Check(Position(reader)==0,"Fixture begins at its first attack");
   Check(Command(reader,next.BasicKey),"Next beat direct key dispatches through the canonical menu shortcut");Application.DoEvents();Check(Position(reader)==1,"Direct next beat advances exactly one attack");
   Check(Command(reader,previous.BasicKey),"Previous beat direct key dispatches through the canonical menu shortcut");Application.DoEvents();Check(Position(reader)==0,"Direct previous beat moves back exactly one attack");
   Check(Command(reader,Keys.Control|Keys.PageDown),"Existing next-measure key is handled");Application.DoEvents();Check(Position(reader)==4,"Existing next-measure key reaches the next written measure");
   Check(Command(reader,Keys.Control|Keys.PageUp),"Existing previous-measure key is handled");Application.DoEvents();Check(Position(reader)==0,"Existing previous-measure key returns to the previous written measure");
   list.Focus();Application.DoEvents();Arrow(list,Keys.Right);Check(Position(reader)==1,"Ordinary Right Arrow still advances exactly one attack");Arrow(list,Keys.Left);Check(Position(reader)==0,"Ordinary Left Arrow still moves back exactly one attack");
   var source=(TextBox)Get(reader,"sourceBox");source.ReadOnly=false;source.Text="Editable source";Call(reader,"FocusMusicSource");source.SelectionStart=0;source.SelectionLength=0;Application.DoEvents();int before=Position(reader);Arrow(source,Keys.Right);
   Check(source.Focused&&source.SelectionStart==1&&Position(reader)==before,"Right Arrow in editable source moves its text caret without moving music");Arrow(source,Keys.Left);Check(source.SelectionStart==0&&Position(reader)==before,"Left Arrow in editable source keeps ordinary text editing");
  }
  Check(File.ReadAllText(score)==music,"Original music is unchanged by all direct navigation keys");Console.WriteLine("Direct beat and measure shortcut checks passed. Actual JAWS and NVDA speech remains a physical acceptance check.");return 0;
 }catch(Exception error){Console.Error.WriteLine(error.GetBaseException());return 1;}}
}
