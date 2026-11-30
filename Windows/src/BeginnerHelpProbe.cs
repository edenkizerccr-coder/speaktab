using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Threading;using System.Threading.Tasks;using System.Windows.Forms;using AccessibleGuitarTabReader;
class BeginnerHelpProbe {
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static IEnumerable<Control> All(Control c){foreach(Control x in c.Controls){yield return x;foreach(var y in All(x))yield return y;}}
 static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}
 static bool Key(Form f,Keys key){Message m=Message.Create(f.Handle,0x100,new IntPtr((int)(key&Keys.KeyCode)),IntPtr.Zero);return (bool)f.GetType().GetMethod("ProcessCmdKey",F).Invoke(f,new object[]{m,key});}
 [STAThread]static int Main(){try{
 Application.EnableVisualStyles();
 Check(TutorialContent76.All.Length==41&&TutorialContent76.All.All(l=>l.Steps.Length>=3&&l.Steps.All(s=>s.Contains("What to do")&&s.Contains("What to expect")&&s.Contains("If something is wrong"))),"All 41 lessons provide actions, actual expected results and recovery at every step");
 using(var composer=new ScoreComposerForm()){composer.Show();Application.DoEvents();string before=ComposerJson.Write((ComposerDocument)Get(composer,"score"));
 var missingHelp=All(composer).OfType<Button>().Select(b=>ControlGuide.Normalize(b.Text))
  .Where(label=>ControlGuide.Find("Composer",label)==null).Distinct().ToArray();
 Check(missingHelp.Length==0,"Focused composer actions have explanatory help. Missing: "+String.Join(" | ",missingHelp));
 var voice=(ComboBox)Get(composer,"voice");voice.Focus();Application.DoEvents();string help=ContextHelp.TextFor(composer);Check(help.Contains("rhythm")&&help.Contains("same staff")&&!help.Contains("F8"),"Independent voice field explains musical streams instead of unrelated teacher microphone help");
 var duration=(ComboBox)Get(composer,"duration");duration.Focus();Application.DoEvents();Check(ContextHelp.TextFor(composer).Contains("duration")||ContextHelp.TextFor(composer).Contains("Duration"),"Duration field receives its own guide");
 foreach(string method in new[]{"Settings","Part","Event","Lyrics","Measures","Expression","Pattern"})Check(typeof(ScoreComposerForm).Assembly.GetType("AccessibleGuitarTabReader.ComposerDialogs").GetMethod(method)!=null,"Documented composing form exists: "+method);
 Check(ComposerJson.Write((ComposerDocument)Get(composer,"score"))==before&&Get(composer,"dictation")==null,
  "Inspecting control help leaves music and microphone state unchanged; connected models may load on Composer startup");
 composer.Close();}
 using(var r=ReaderProbeSetup.Create()){r.Show();Application.DoEvents();var actions=(List<ReaderShortcutAction>)Get(r,"readerShortcutActions");var create=actions.Single(x=>x.Id=="File > New score...");var next=actions.Single(x=>x.Id=="Navigate > Next played note");Check(create.Key==(Keys.Control|Keys.Shift|Keys.N)&&next.Key==Keys.None,"New score has Ctrl+Shift+N and Next played note remains an available menu action");
 Check(actions.Where(a=>a.Key!=Keys.None).GroupBy(a=>a.Key).All(g=>g.Count()==1),"Reader shortcut assignments remain unique");
 string source=((TextBox)Get(r,"sourceBox")).Text;bool appeared=false;Exception error=null;
 using(var timer=new System.Windows.Forms.Timer{Interval=25}){timer.Tick+=delegate{var c=Application.OpenForms.OfType<ScoreComposerForm>().FirstOrDefault();if(c==null)return;timer.Stop();try{appeared=true;c.Close();}catch(Exception e){error=e;}};timer.Start();Check(Key(r,Keys.Control|Keys.Shift|Keys.N),"Reader dispatches New score shortcut");var until=DateTime.UtcNow.AddSeconds(3);while(!appeared&&DateTime.UtcNow<until){Application.DoEvents();Thread.Sleep(20);}timer.Stop();}
 if(error!=null)throw error;Check(appeared&&((TextBox)Get(r,"sourceBox")).Text==source,
  "New score shortcut opens the composer and retains the reader source. Appeared="+appeared+
  ", source unchanged="+(((TextBox)Get(r,"sourceBox")).Text==source));
 var tokens=new List<CancellationToken>();Func<string,CancellationToken,Task> fake=(t,c)=>{tokens.Add(c);var wait=new TaskCompletionSource<bool>();c.Register(()=>wait.TrySetCanceled());return wait.Task;};
 using(var t=new TutorialsForm(fake,14)){t.Show(r);Application.DoEvents();var text=All(t).OfType<TextBox>().Single(x=>x.AccessibleName=="Tutorial steps");var nextStep=All(t).OfType<Button>().Single(x=>ControlGuide.Normalize(x.AccessibleName)=="Next step");var read=All(t).OfType<Button>().Single(x=>ControlGuide.Normalize(x.AccessibleName)=="Read displayed text");read.PerformClick();Application.DoEvents();nextStep.PerformClick();Application.DoEvents();Check(tokens.Count==1&&SpinWait.SpinUntil(()=>tokens[0].IsCancellationRequested,2000)&&text.Text.Contains("Choose where the first note belongs"),"Advancing one instruction cancels local lesson audio and reveals the next control task");t.Close();}
 Check(((TextBox)Get(r,"sourceBox")).Text==source,"Lesson navigation preserves reader music");r.Close();}
 Console.WriteLine("No model request, recording or physical audio used.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
