using System;using System.IO;using System.Linq;using System.Reflection;using System.Threading;using System.Threading.Tasks;using System.Windows.Forms;using AccessibleGuitarTabReader;
class PracticeNotesReviewProbe {
 static readonly BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Call(object o,string n,params object[] a){return o.GetType().GetMethod(n,F).Invoke(o,a);}
 static void Set(object o,string n,object v){o.GetType().GetField(n,F).SetValue(o,v);}
 static void Check(bool ok,string text){if(!ok)throw new Exception(text);Console.WriteLine("PASS: "+text);}
 [STAThread]static int Main(){try{
 string dir=Path.GetFullPath("work/note-review-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);string path=Path.Combine(dir,"original.txt");File.WriteAllText(path,"Original exercise\ne|--0--1--|\nB|--1--1--|\nG|--0--2--|\nD|--2--2--|\nA|--3--0--|\nE|-------|\n");string original=File.ReadAllText(path),notes="";int position;
 using(var reader=ReaderProbeSetup.Create()){
  Set(reader,"practiceStorageOverride",dir);reader.OpenPath(path);position=(int)Call(reader,"SelectedGlobalIndex");
  Check(((string)Call(reader,"PracticeNotesForReview")).Contains("No saved practice notes"),"Empty review does not invent advice");
  Check(((string)Call(reader,"SaveRequestedPositionNote","Count slowly and release together.",CancellationToken.None)).Contains("Personal note saved"),"Explicit advice saves through the actual practice-note path");
  notes=(string)Call(reader,"PracticeNotesForReview");Check(notes.Contains("Count slowly and release together.")&&notes.Contains("Measure"),"Review supplies saved advice and passage location");
  Check((int)Call(reader,"SelectedGlobalIndex")==position&&File.ReadAllText(path)==original,"Review leaves score position and original file unchanged");
  Check(reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().SelectMany(m=>m.DropDownItems.OfType<ToolStripMenuItem>()).Any(m=>m.Text.Replace("&","")=="Review saved practice notes..."),"Review is discoverable in native menus");
  Call(reader,"GoToGlobalPosition",1,true);Call(reader,"SaveRequestedPositionNote","Keep the second transition even.",CancellationToken.None);Call(reader,"GoToGlobalPosition",0,true);
  string first=(string)Call(reader,"HandleAdditionalOfflineCommand","read practice note"),next=(string)Call(reader,"HandleAdditionalOfflineCommand","next practice note"),last=(string)Call(reader,"HandleAdditionalOfflineCommand","next practice note"),previous=(string)Call(reader,"HandleAdditionalOfflineCommand","previous practice note");
  Check(first.Contains("Count slowly")&&next.Contains("second transition")&&last.Contains("Last saved practice note")&&previous.Contains("Count slowly"),"Free reader commands move between saved reminders with honest boundaries");
  Check((int)Call(reader,"SelectedGlobalIndex")==0,"Reminder navigation does not move musical score position");
  Check(VoiceNavigationForm.Commands.Contains("read practice note")&&VoiceNavigationForm.Commands.Contains("next practice note")&&VoiceNavigationForm.ExactPhraseHelp.Contains("previous practice note"),"Distinct practice-note commands appear in the actual free voice grammar and help");
 }
 using(var reopened=ReaderProbeSetup.Create()){Set(reopened,"practiceStorageOverride",dir);reopened.OpenPath(path);Check(((string)Call(reopened,"PracticeNotesForReview")).Contains("Count slowly and release together."),"Notes remain available after reopening the same reading");}
 bool ended=false,spoken=false,cancelled=false;string longNotes=notes+new string('x',3500);var completion=new TaskCompletionSource<bool>();
 using(var form=new PracticeNotesReviewForm(longNotes,()=>ended=true,(text,token)=>{Check(ended,"AI stops before local read-aloud starts");Check(text==longNotes,"Full notes reach local speech without a hard truncation");spoken=true;token.Register(()=>{cancelled=true;completion.TrySetCanceled();});return completion.Task;})){
  form.Show();Application.DoEvents();Check(!ended&&!spoken,"Opening review neither starts speech nor changes AI state");
  var task=(Task)Call(form,"ReadAsync");Application.DoEvents();Check(spoken,"Read request uses the supplied local speech path");
  form.Close();Application.DoEvents();Check(cancelled&&task.IsCompleted,"Closing review cancels local reading");
 }
 Check(PracticeCostGuidance.Text.Contains("truly silent")&&PracticeCostGuidance.Text.Contains("Do not repeatedly interrupt")&&PracticeCostGuidance.Text.Contains("Build checks"),"Teacher guidance distinguishes silence, paid live tests and free practice without reducing teaching");
 return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
