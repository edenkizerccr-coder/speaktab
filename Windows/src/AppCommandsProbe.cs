using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Reflection;using System.Threading;using System.Web.Script.Serialization;using System.Windows.Forms;using AccessibleGuitarTabReader;
class AppCommandsProbe {
 static BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Call(object o,string n,params object[] args){if(n=="BuildAppHelp"&&args.Length==1)args=new object[]{args[0],false,null};return o.GetType().GetMethod(n,f).Invoke(o,args);}
 static void Check(bool b,string message){if(!b)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static string Act(ReaderForm r,string path,CancellationToken token=default(CancellationToken)){return (string)Call(r,"RunLiveReaderAction",new Dictionary<string,object>{{"action","run app command"},{"command",path}},token);}
 [STAThread]static int Main(){try{Application.EnableVisualStyles();using(var r=ReaderProbeSetup.Create()){
  r.Show();Application.DoEvents();int clicks=0;var menu=r.MainMenuStrip.Items.OfType<ToolStripMenuItem>().First();var synthetic=new ToolStripMenuItem("Original probe action");synthetic.Click+=delegate{clicks++;};menu.DropDownItems.Add(synthetic);
  string path=menu.Text.Replace("&","")+" > Original probe action";
  string help=(string)Call(r,"BuildAppHelp","Original probe action");Check(help.Contains("Executable command path: "+path)&&help.Contains("Enabled: True"),"Teacher receives exact paths and actual availability from current menu");
  Check(Act(r,"Original probe action").Contains("No unique")&&clicks==0,"No guessed names or arbitrary action execution");
  Check(Act(r,path).Contains("invocation only")&&clicks==1,"Exact current menu path invokes its native handler once without pretending completion");
  synthetic.Enabled=false;Check(Act(r,path).Contains("unavailable")&&clicks==1,"Disabled actions cannot be invoked");synthetic.Enabled=true;
  var duplicate=new ToolStripMenuItem("Original probe action");duplicate.Click+=delegate{clicks++;};menu.DropDownItems.Add(duplicate);Check(Act(r,path).Contains("No unique")&&clicks==1,"Ambiguous duplicate menu paths require a unique action");menu.DropDownItems.Remove(duplicate);duplicate.Dispose();
  bool cancelled=false;try{Act(r,path,new CancellationToken(true));}catch(TargetInvocationException e){cancelled=e.GetBaseException() is OperationCanceledException;}Check(cancelled&&clicks==1,"Cancelled action does not run");
  r.Enabled=false;Check(Act(r,path).Contains("open dialog")&&clicks==1,"Blocked reader does not run another menu action");r.Enabled=true;
  string original="App action original\ne|--0--2--|\nB|--------|\nG|--------|\nD|--------|\nA|--------|\nE|--------|";string file=Path.Combine(Path.GetTempPath(),"SpeakTabCommand-"+Guid.NewGuid().ToString("N")+".txt");File.WriteAllText(file,original);r.OpenPath(file);Application.DoEvents();
  var loadDeadline=DateTime.UtcNow.AddSeconds(10);while((bool)r.GetType().GetField("loadingFile",f).GetValue(r)&&DateTime.UtcNow<loadDeadline){Application.DoEvents();Thread.Sleep(10);}Check(!(bool)r.GetType().GetField("loadingFile",f).GetValue(r)&&(int)Call(r,"PositionCount")>0,"Actual fixture import finishes before invoking its practice action");
  bool sawLoopSettings=false;
  using(var acceptLoop=new System.Windows.Forms.Timer{Interval=50}){acceptLoop.Tick+=delegate{var dialog=Application.OpenForms.OfType<LoopSettingsForm>().FirstOrDefault();if(dialog==null)return;sawLoopSettings=true;acceptLoop.Stop();((Button)dialog.AcceptButton).PerformClick();};acceptLoop.Start();Act(r,"Practice > Loop current measure");acceptLoop.Stop();}
  Check(sawLoopSettings&&(bool)r.GetType().GetField("loopEnabled",f).GetValue(r),"Current-measure menu action opens speed options and enables the chosen loop");
  string result=Act(r,"Help > User guide");Application.DoEvents();var guide=Application.OpenForms.OfType<UserGuideForm>().FirstOrDefault();
  Check(guide!=null&&guide.Visible&&result.Contains("Invoked existing"),"Real guide window opens through the current Help command");
  guide.Close();
  Check(File.ReadAllText(file)==original,"Broad app commands preserve source music");
 }
 var config=new JavaScriptSerializer().Serialize(LiveGuitarTeacher.SessionConfiguration("marin","test"));
 Check(config.Contains("run app command")&&config.Contains("maxLength\":500")&&config.Contains("Braille music")&&config.Contains("Roman numerals")&&config.Contains("brailleauthority.org"),"Live tool schema and teaching cover actual app paths, theory and verified Braille resources");
 Check(SpeakTabAppGuide.MusicTeachingInstructions.Contains("not ordinary literary")&&SpeakTabAppGuide.MusicTeachingInstructions.Contains("Never guess")&&SpeakTabAppGuide.MusicTeachingInstructions.Contains("BRF import/export"),"Teaching distinguishes notation, uncertainty and unavailable transcription features");
 Console.WriteLine("Current-menu execution, boundaries, actual state, source preservation and teaching coverage passed. This does not prove model compliance or every dialog workflow.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
