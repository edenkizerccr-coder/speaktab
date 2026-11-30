using System;using System.IO;using System.Reflection;using System.Threading;using System.Threading.Tasks;using System.Windows.Forms;using AccessibleGuitarTabReader;
class LocalRecognitionProgressProbe {
 static void Check(bool value,string text){if(!value)throw new Exception(text);Console.WriteLine("PASS: "+text);}
 static Control Find(Control root,string name){if(root.AccessibleName==name)return root;foreach(Control child in root.Controls){var found=Find(child,name);if(found!=null)return found;}return null;}
 static async Task Streaming(){
  string root=Path.Combine(Path.GetFullPath("work"),"lp87-"+Guid.NewGuid().ToString("N").Substring(0,8)),bin=Path.Combine(root,"runtime","bin");Directory.CreateDirectory(bin);
  string engine=Path.Combine(bin,"java.exe"),input=Path.Combine(root,"source.png"),output=Path.Combine(root,"output");File.WriteAllText(input,"Synthetic fixture");
  using(var provider=System.CodeDom.Compiler.CodeDomProvider.CreateProvider("CSharp")){
   var options=new System.CodeDom.Compiler.CompilerParameters{GenerateExecutable=true,OutputAssembly=engine};
   var compiled=provider.CompileAssemblyFromSource(options,"using System;using System.Threading;class Engine{static void Main(){Console.WriteLine(\"INFO [Fixture] Book 560 | 2 sheets in source.png\");Console.WriteLine(\"INFO [Fixture#1] StepMonitoring 98 | GRID\");Console.Out.Flush();Thread.Sleep(30000);}}");
   Check(!compiled.Errors.HasErrors,"A controlled recognition-process fixture compiled locally");
  }
  using(var cancel=new CancellationTokenSource()){
   var activity=new TaskCompletionSource<bool>();var work=SheetMusicRecognition.RecognizeAsync(input,root,output,cancel.Token,line=>{if(line.Contains("GRID"))activity.TrySetResult(true);});
   Check(await Task.WhenAny(activity.Task,Task.Delay(5000))==activity.Task&&!work.IsCompleted,"Progress arrives while the recognition process is still running");
   string log;using(var file=new FileStream(Path.Combine(output,"Recognition-log.txt"),FileMode.Open,FileAccess.Read,FileShare.ReadWrite))using(var reader=new StreamReader(file))log=reader.ReadToEnd();
   Check(log.Contains("GRID"),"The recognition log is flushed during the run rather than saved only after exit");
   cancel.Cancel();bool stopped=false;try{await work;}catch(OperationCanceledException){stopped=true;}Check(stopped,"Cancel stops the owned recognition process while retaining its streamed activity log");
  }
 }
 [STAThread]static int Main(){try{
  var state=new LocalRecognitionProgress();state.Accept("INFO [Score] Book 560 | 8 sheets in private-source.pdf");state.Accept("INFO [Score#3] StepMonitoring 98 | RHYTHMS");
  Check(state.Page==3&&state.Pages==8&&state.Description.Contains("page 3 of 8")&&state.Description.Contains("Checking recognized rhythm"),"Actual recognizer output supplies readable page count and stage");
  Check(!state.Description.Contains("private-source.pdf")&&!state.Description.Contains("98")&&!state.Description.Contains("percent"),"Progress excludes raw log paths and invented percentages");
  state.Accept("INFO [Score#3] StepMonitoring 98 | PAGE");Check(state.Stage.Contains("Assembling"),"Beginning the PAGE stage is activity, not a false completion claim");
  state.Accept("INFO [Score] ScoreExporter 164 | Score exported to private-output.mxl");Check(state.Stage.Contains("Saving"),"Export activity is reported distinctly from recognition stages");
  Streaming().GetAwaiter().GetResult();
  using(var form=new SheetMusicReaderForm()){
   var bar=Find(form,"Local recognition activity") as ProgressBar;var text=Find(form,"Local recognition progress") as TextBox;var elapsed=Find(form,"Local recognition elapsed time") as TextBox;
   Check(bar!=null&&text!=null&&elapsed!=null&&text.ReadOnly&&elapsed.ReadOnly&&text.TabStop&&elapsed.TabStop,"Local recognition has a visible activity bar and keyboard-accessible readonly progress and elapsed fields");
   form.Show();Application.DoEvents();typeof(SheetMusicReaderForm).GetMethod("StartRecognitionProgress",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(form,null);Application.DoEvents();
   Check(bar.Style==ProgressBarStyle.Marquee&&bar.Height>0&&text.Height>0&&elapsed.Height>0,"Starting recognition shows activity without claiming a fabricated completion percentage");
   using(var pending=new CancellationTokenSource()){
    typeof(SheetMusicReaderForm).GetField("pending",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(form,pending);
    var report=typeof(SheetMusicReaderForm).GetMethod("ReportRecognitionProgress",BindingFlags.NonPublic|BindingFlags.Instance);
    report.Invoke(form,new object[]{"INFO [Fixture] Book 560 | 8 sheets in source.png"});text.Focus();
    report.Invoke(form,new object[]{"INFO [Fixture#3] StepMonitoring 98 | RHYTHMS"});Application.DoEvents();
    Check(text.Text.Contains("page 3 of 8")&&text.Text.Contains("Checking recognized rhythm")&&text.Focused,"Live progress updates remain readable without moving keyboard focus");
    string images=Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT");if(String.IsNullOrEmpty(images))images=Path.GetFullPath("work");Directory.CreateDirectory(images);
    using(var bitmap=new System.Drawing.Bitmap(form.Width,form.Height)){form.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,form.Width,form.Height));bitmap.Save(Path.Combine(images,"LocalRecognitionProgress87.png"));}
    typeof(SheetMusicReaderForm).GetField("pending",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(form,null);
   }
   typeof(SheetMusicReaderForm).GetMethod("StopRecognitionProgress",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(form,null);Check(bar.MarqueeAnimationSpeed==0&&text.Text.Contains("no longer running"),"Stopping recognition ends the activity indicator and retains readable status");form.Close();
  }
  Console.WriteLine("All local recognition progress checks passed; physical screen-reader acceptance remains a hands-on check.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e);return 1;}}
}
