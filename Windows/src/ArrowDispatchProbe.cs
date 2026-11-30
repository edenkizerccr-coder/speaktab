using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Reflection;using System.Runtime.InteropServices;using System.Windows.Forms;using AccessibleGuitarTabReader;
class ArrowDispatchProbe
{
 // Posted unmodified arrows need a neutral calling-thread keyboard state.
 // This does not release physical keys or change another application's state.
 [DllImport("user32.dll")]static extern bool GetKeyboardState(byte[] state);
 [DllImport("user32.dll")]static extern bool SetKeyboardState(byte[] state);
 static void NeutralArrowModifiers(){var state=new byte[256];if(!GetKeyboardState(state))throw new Exception("Cannot read test-thread keyboard state");foreach(int key in new[]{16,17,18,160,161,162,163,164,165})state[key]=0;if(!SetKeyboardState(state))throw new Exception("Cannot establish neutral test-thread arrow modifiers");}
 static BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object r,string name){return r.GetType().GetField(name,F).GetValue(r);}
 static object Call(object r,string name,params object[] args){return r.GetType().GetMethod(name,F).Invoke(r,args);}
 static void Check(bool ok,string text){if(!ok){foreach(Form form in Application.OpenForms){var r=form as ReaderForm;if(r!=null)Console.WriteLine("FAILSTATE position="+Call(r,"SelectedGlobalIndex")+" listfocus="+((Control)Get(r,"eventList")).Focused+" modifiers="+Control.ModifierKeys+" active="+(r.ActiveControl==null?"null":r.ActiveControl.GetType().Name));}throw new Exception(text);}Console.WriteLine("PASS: "+text);}
 [DllImport("user32.dll",EntryPoint="PostMessageW")]static extern bool NativePostMessage(IntPtr hwnd,uint msg,IntPtr w,IntPtr l);
 static bool PostMessage(IntPtr hwnd,uint msg,IntPtr w,IntPtr l){if(msg==0x100)ReaderProbeSetup.NeutralPostedKeyModifiers();return NativePostMessage(hwnd,msg,w,l);}
 sealed class DispatchObserver:NativeWindow,IDisposable
 {
  public int HorizontalKeyDowns,HorizontalKeyUps,VerticalKeyDowns;
  public DispatchObserver(IntPtr hwnd){AssignHandle(hwnd);}
  protected override void WndProc(ref Message msg){if(msg.Msg==0x100||msg.Msg==0x101){int key=msg.WParam.ToInt32();if(key==(int)Keys.Right||key==(int)Keys.Left){if(msg.Msg==0x100)HorizontalKeyDowns++;else HorizontalKeyUps++;}if(msg.Msg==0x100&&(key==(int)Keys.Up||key==(int)Keys.Down))VerticalKeyDowns++;}base.WndProc(ref msg);}
  public void Dispose(){ReleaseHandle();}
 }
 static System.Collections.IList MessageFilters()
 {
  var context=typeof(Application).GetNestedType("ThreadContext",BindingFlags.NonPublic);object current=context.GetMethod("FromCurrent",BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public).Invoke(null,null);return (System.Collections.IList)context.GetField("messageFilters",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(current);
 }
 static void Key(Control list,Keys key){NeutralArrowModifiers();PostMessage(list.Handle,0x100,new IntPtr((int)key),IntPtr.Zero);PostMessage(list.Handle,0x101,new IntPtr((int)key),IntPtr.Zero);Application.DoEvents();}
 [STAThread]static int Main(){try{
  string dir=Path.GetFullPath("work/arrow-dispatch-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);string path=Path.Combine(dir,"two-staff.musicxml");string notes="";for(int i=0;i<4;i++)notes+="<note><pitch><step>F</step><alter>1</alter><octave>4</octave></pitch><duration>1</duration><voice>1</voice><staff>1</staff></note><note><chord/><pitch><step>D</step><octave>3</octave></pitch><duration>1</duration><voice>2</voice><staff>2</staff></note>";string xml="<score-partwise><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><staves>2</staves></attributes>"+notes+"</measure><measure number='2'>"+notes+"</measure></part></score-partwise>";File.WriteAllText(path,xml);
  using(var reader=ReaderProbeSetup.Create()){
   reader.OpenPath(path);reader.Show();Application.DoEvents();var list=(StableScoreList)Get(reader,"eventList");list.Focus();Application.DoEvents();
   Check(list.Items.Count>2 && ((List<int>)Get(reader,"visiblePositionIndexes"))[0]==0 && ((List<int>)Get(reader,"visiblePositionIndexes"))[1]==0,"Both simultaneous staff rows remain available in initial beat group");
   var primaryFilter=Get(list,"arrowKeyFilter");Check(MessageFilters().Contains(primaryFilter),"The score owns a registered application message filter");
   using(var extra=new StableScoreList()){var extraFilter=Get(extra,"arrowKeyFilter");Check(MessageFilters().Contains(extraFilter),"A separate score registers its own filter");extra.Dispose();Check(!MessageFilters().Contains(extraFilter)&&MessageFilters().Contains(primaryFilter),"Disposing a score unregisters only its own filter");}
   var sourceForScope=(TextBox)Get(reader,"sourceBox");IntPtr otherHandle=sourceForScope.Handle;Call(list,"MarkHorizontalCommandKey",Keys.Right);var otherUp=Message.Create(otherHandle,0x101,new IntPtr((int)Keys.Right),IntPtr.Zero);Check(!Application.FilterMessage(ref otherUp),"A pending score arrow never consumes another control's key-up");var ownUp=Message.Create(list.Handle,0x101,new IntPtr((int)Keys.Right),IntPtr.Zero);Check(Application.FilterMessage(ref ownUp)&&!Application.FilterMessage(ref ownUp),"Only one matching marked key-up is consumed");
   var unmatchedUp=Message.Create(list.Handle,0x101,new IntPtr((int)Keys.Left),IntPtr.Zero);Check(!Application.FilterMessage(ref unmatchedUp),"Unmarked horizontal key-ups retain normal processing");
   var commands=(IEnumerable<ReaderShortcutAction>)Get(reader,"readerShortcutActions");int nextClicks=0,previousClicks=0;commands.First(a=>a.Id.StartsWith("Navigate > Next position",StringComparison.Ordinal)).Item.Click+=(sender,e)=>nextClicks++;commands.First(a=>a.Id.StartsWith("Navigate > Previous position",StringComparison.Ordinal)).Item.Click+=(sender,e)=>previousClicks++;
   using(var observer=new DispatchObserver(list.Handle)){
    Key(list,Keys.Right);Check((int)Call(reader,"SelectedGlobalIndex")==1&&list.Focused,"One Right moves exactly one attack and retains score focus");
    Key(list,Keys.Left);Check((int)Call(reader,"SelectedGlobalIndex")==0&&list.Focused,"One Left returns exactly one attack and retains score focus");
    Check(observer.HorizontalKeyDowns==0,"Horizontal score commands are consumed before native list key processing");
    Check(nextClicks==1&&previousClicks==1,"Each horizontal arrow invokes its canonical Navigate menu command exactly once");
    Console.WriteLine("DISPATCH horizontalDown="+observer.HorizontalKeyDowns+" horizontalUp="+observer.HorizontalKeyUps);
    Check(observer.HorizontalKeyUps==0,"Matching horizontal key-ups are consumed before native list key processing");
    Key(list,Keys.Down);Console.WriteLine("DOWN_DIAGNOSTIC index="+list.SelectedIndex+" staff="+((List<string>)Get(reader,"visibleScoreStaffs"))[list.SelectedIndex]+" item="+list.SelectedItem+" nativeDown="+observer.VerticalKeyDowns);Check(observer.VerticalKeyDowns==0&&(int)Call(reader,"SelectedGlobalIndex")==0&&((List<string>)Get(reader,"visibleScoreStaffs"))[list.SelectedIndex]=="2"&&list.SelectedItem.ToString().Contains("Staff 2:"),"Down selects one immutable staff-2 row without moving time or losing its staff name");
    Key(list,Keys.Up);Check(observer.VerticalKeyDowns==0&&(int)Call(reader,"SelectedGlobalIndex")==0&&((List<string>)Get(reader,"visibleScoreStaffs"))[list.SelectedIndex]=="1"&&list.SelectedItem.ToString().Contains("Staff 1:"),"Up returns to staff 1 with one selected row and its staff name");
   }
   Check(((BeatChart)Get(reader,"beatChart")).Beats.Count==8,"Genuine repeated pitches remain eight separate attacks across two measures");
   var msg=Message.Create(list.Handle,0x100,new IntPtr((int)Keys.Right),IntPtr.Zero);var args=new object[]{msg,Keys.Control|Keys.Right};bool consumed=(bool)reader.GetType().GetMethod("ProcessCmdKey",F).Invoke(reader,args);Check(!consumed,"Ctrl+Right remains outside the plain-arrow command route");
   reader.GetType().GetMethod("OnReaderKeyDown",F).Invoke(reader,new object[]{reader,new KeyEventArgs(Keys.Control|Keys.Right)});Check((int)Call(reader,"SelectedGlobalIndex")==4,"Existing Ctrl+Right still reaches the next measure");
   var source=(TextBox)Get(reader,"sourceBox");source.ReadOnly=false;source.Text="abcd";Call(reader,"FocusMusicSource");source.SelectionStart=2;Application.DoEvents();int scoreBefore=(int)Call(reader,"SelectedGlobalIndex");using(var editObserver=new DispatchObserver(source.Handle)){Key(source,Keys.Right);Check(source.SelectionStart==3&&editObserver.HorizontalKeyDowns==1,"Right Arrow retains native caret movement in editable text");}Check((int)Call(reader,"SelectedGlobalIndex")==scoreBefore,"Editing arrows do not move the music score");
  }Check(File.ReadAllText(path)==xml,"Original two-staff source is unchanged");return 0;
 }catch(Exception e){Console.Error.WriteLine(e);return 1;}}
}

