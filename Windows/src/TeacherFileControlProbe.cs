using System;using System.IO;using System.Reflection;using System.Threading;using System.Threading.Tasks;using System.Windows.Forms;using System.Web.Script.Serialization;using AccessibleGuitarTabReader;
class TeacherFileControlProbe {
static object Field(object r,string n){return r.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(r);}
static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
static string Act(ReaderForm r,string name,object args,CancellationToken token){var t=(Task<string>)typeof(ReaderForm).GetMethod("HandleLiveLessonActionAsync",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(r,new object[]{name,new JavaScriptSerializer().Serialize(args),"",token});var end=DateTime.UtcNow.AddSeconds(30);while(!t.IsCompleted&&DateTime.UtcNow<end){Application.DoEvents();Thread.Sleep(10);}if(!t.IsCompleted)throw new Exception("Timed out");return t.GetAwaiter().GetResult();}
[STAThread]static int Main(){try{
string folder=Path.GetFullPath("work/teacher-file-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);string first=Path.Combine(folder,"first.txt"),second=Path.Combine(folder,"second.txt"),bad=Path.Combine(folder,"bad.txt");string music="Fixture\ne|--0--|\nB|--1--|\nG|-----|\nD|-----|\nA|-----|\nE|-----|\n";File.WriteAllText(first,music);File.WriteAllText(second,music.Replace("--1--","--3--"));File.WriteAllText(bad,"This is prose, not playable music.");
using(var r=ReaderProbeSetup.Create()){r.OpenPath(first);
Check(Act(r,"list_music_files",new{folder=folder},CancellationToken.None).Contains(second),"Teacher discovers local music paths without a picker");
Check(Act(r,"open_music_file",new{path=second},CancellationToken.None).StartsWith("Opened replacement reading")&&(string)Field(r,"currentPath")==second,"Teacher imports a local replacement as the active reading");
Check(File.ReadAllText(first)==music,"Original music stays unchanged");
Check(Act(r,"open_music_file",new{path=bad},CancellationToken.None).Contains("preserved")&&(string)Field(r,"currentPath")==second,"Unplayable replacement preserves active reading");
var text=(TextBox)Field(r,"sourceBox");text.Modified=true;
Check(Act(r,"open_music_file",new{path=first},CancellationToken.None).Contains("Save or finish")&&(string)Field(r,"currentPath")==second,"Unsaved edits prevent replacement");text.Modified=false;
Check(Act(r,"download_music_url",new{url="file:///C:/example.txt"},CancellationToken.None).Contains("supported public"),"Non-web URL rejected before download");
typeof(ReaderForm).GetField("lessonDownloadOverride",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(r,new Func<string,CancellationToken,Task<SongDownloadPage>>((url,t)=>Task.FromResult(new SongDownloadPage{Url=url,ChartText=music,Extension=".txt"})));
Check(Act(r,"download_music_url",new{url="https://example.com/teacher-fixture.txt"},CancellationToken.None).StartsWith("Opened replacement reading")&&File.Exists((string)Field(r,"currentPath")),"Downloaded chart passes validation, is saved, and becomes active reading");
Act(r,"open_music_file",new{path=second},CancellationToken.None);
using(var c=new CancellationTokenSource()){c.Cancel();bool stopped=false;try{Act(r,"open_music_file",new{path=first},c.Token);}catch(OperationCanceledException){stopped=true;}Check(stopped&&(string)Field(r,"currentPath")==second,"Cancelled lesson cannot import music");}
}
string config=new JavaScriptSerializer().Serialize(LiveGuitarTeacher.SessionConfiguration("marin","Fixture"));Check(config.Contains("open_music_file")&&config.Contains("download_music_url")&&config.Contains("list_music_files")&&config.Contains("delegates choosing a replacement"),"Live teacher exposes direct file tools and delegated replacement policy");
return 0;}catch(Exception e){Console.WriteLine("FAIL: "+e.GetBaseException());return 1;}}
}
