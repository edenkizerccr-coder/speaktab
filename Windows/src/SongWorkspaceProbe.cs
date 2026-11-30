using System;using System.IO;using System.Reflection;using System.Threading;using System.Threading.Tasks;using System.Windows.Forms;using System.Linq;using System.Web.Script.Serialization;using AccessibleGuitarTabReader;
class SongWorkspaceProbe {
 static BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object r,string n){return r.GetType().GetField(n,F).GetValue(r);}static void Set(object r,string n,object v){r.GetType().GetField(n,F).SetValue(r,v);}static object Call(object r,string n,params object[] args){return r.GetType().GetMethod(n,F).Invoke(r,args);}static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static string Tool(object r,string name,object args){return ((Task<string>)Call(r,"HandleLiveLessonActionAsync",name,new JavaScriptSerializer().Serialize(args),"",CancellationToken.None)).GetAwaiter().GetResult();}
 [STAThread]static int Main(){try{
  string dir=Path.GetFullPath(Path.Combine("work","workspace-probe-"+Guid.NewGuid().ToString("N")));Directory.CreateDirectory(dir);string root=Path.Combine(dir,"Songs"),profile=Path.Combine(dir,"teacher.json"),a=Path.Combine(dir,"song-a.txt"),b=Path.Combine(dir,"song-b.txt");
  string tab="\ne|--0--2--|--3--5--|\nB|--------|--------|\nG|--------|--------|\nD|--------|--------|\nA|--------|--------|\nE|--------|--------|";File.WriteAllText(a,"Original song A"+tab);File.WriteAllText(b,"Original song B"+tab);
  string savedA;
  using(var r=ReaderProbeSetup.Create()){
   Set(r,"workspaceRootOverride",root);Set(r,"teacherProfilePathOverride",profile);Set(r,"practiceStorageOverride",Path.Combine(dir,"state"));r.OpenPath(a);
   Check(Get(r,"lastSavedPath")==null&&!Directory.Exists(root),"Opening new music does not create a saved reading or duplicate beside source");
   var reference=LessonReference.LoadAsync(b,CancellationToken.None).GetAwaiter().GetResult();Set(r,"lessonReference",reference);
   Call(r,"GoToGlobalPosition",2,false);Check(Tool(r,"practice_library",new{action="save",summary="Worked on measure two. Practice slowly next time."}).StartsWith("Saved for next time"),"Teacher save tool records an actual lesson summary");
   savedA=(string)Get(r,"lastSavedPath");Check(File.Exists(savedA)&&Path.GetDirectoryName(savedA)==root,"Saved reading is a named file directly in the library");
   Tool(r,"practice_library",new{action="save"});Check(Directory.GetDirectories(root).Length==0&&Directory.GetFiles(root,"*.txt").Length==1&&Directory.GetFiles(dir,"*accessible-reading*.txt").Length==0,"Repeated saves update one reading without source-folder duplicates");
   string localSave=(string)Call(r,"HandleVoiceCommand","save reading");Check((string)Get(r,"lastSavedPath")==savedA&&Directory.GetDirectories(root).Length==0&&Directory.GetFiles(root,"*.txt").Length==1&&localSave.Contains(savedA),"Free microphone save reading updates the same workspace and reports its actual saved path");
   Set(r,"saveReadingPromptOverride",new Func<DialogResult>(()=>DialogResult.Cancel));((TextBox)Get(r,"sourceBox")).AppendText("\nA new practice instruction");r.OpenPath(b);
   Check((string)Get(r,"currentPath")==a,"Cancel before switching preserves current music and edits");
   Set(r,"saveReadingPromptOverride",new Func<DialogResult>(()=>DialogResult.No));r.OpenPath(b);Check((string)Get(r,"currentPath")==b,"Don't save permits switching without replacing stored reading");
   string pending=Tool(r,"practice_library",new{action="open",song="Original song A",restart=true});Check(pending.Contains("unsaved"),"Voice song switch asks for a save choice instead of opening a modal prompt");
   Check(Tool(r,"practice_library",new{action="open",song="Original song A",leave_choice="cancel"}).Contains("cancelled")&&(string)Get(r,"currentPath")==b,"Spoken cancel leaves the current song open");
   string opened=Tool(r,"practice_library",new{action="open",song="Original song A",restart=true,leave_choice="discard"});Check(opened.Contains("from the beginning")&&opened.Contains("measure two")&&(int)Call(r,"SelectedGlobalIndex")==0,"Review and start over uses saved summary and moves to the beginning");
   Check(Get(r,"lessonReference")!=null&&((LessonReference)Get(r,"lessonReference")).ReadContext().Contains("Original song B"),"Companion content survives saving and switching");
   Check(!((LessonReference)Get(r,"lessonReference")).ReadContext().Contains("A new practice instruction"),"Discarded source edits were not written into saved music");
   Call(r,"GoToGlobalPosition",2,false);Set(r,"loopEnabled",true);Set(r,"loopStart",1);Set(r,"loopEnd",3);Set(r,"playbackSpeed",70);Call(r,"SaveCurrentWorkspace",(object)null);
   Check(Tool(r,"teacher_profile",new{action="set",field="teacher_name",answer="Robin"}).Contains("Robin"),"Teacher name is persisted through the supported profile tool");
   Tool(r,"teacher_profile",new{action="set",field="guitar_preferences",answer="Strings and frets"});Tool(r,"teacher_profile",new{action="set",field="piano_preferences",answer="Pitch names"});
   string context=(string)Call(r,"BuildLiveLessonContext");Check(context.Contains("Robin")&&context.Contains("Strings and frets")&&context.Contains("Pitch names"),"One teacher context retains separate instrument preferences");
   Check(Tool(r,"teacher_profile",new{action="start"}).Contains("Next unanswered question: student_name"),"Onboarding continues with one unanswered question");
   Tool(r,"teacher_profile",new{action="stop"});Check(!TeacherProfile.Load(profile).OnboardingRequested,"Stop onboarding persists without ending music access");
  }
  File.Delete(a);File.Delete(b);
  string unnamed=Path.Combine(dir,"Filename song.txt");File.WriteAllText(unnamed,tab.TrimStart());
  using(var r=ReaderProbeSetup.Create()){Set(r,"workspaceRootOverride",root);r.OpenPath(unnamed);Tool(r,"practice_library",new{action="save"});string listed=Tool(r,"practice_library",new{action="list",song="Filename song"});Check(listed.Contains("Filename song")&&listed.Contains("Guitar")&&listed.Contains("Text tablature"),"Untitled tabs use a searchable filename and identify instrument and part in the library");}
  using(var r=ReaderProbeSetup.Create()) {Set(r,"workspaceRootOverride",root);Set(r,"practiceStorageOverride",Path.Combine(dir,"newstate"));r.OpenPath(savedA);Check((int)Call(r,"SelectedGlobalIndex")==2&&(int)Get(r,"playbackSpeed")==70&&(bool)Get(r,"loopEnabled"),"Saved position, tempo and loop resume even with originals removed");Check(((System.Windows.Forms.TextBox)Get(r,"statusBox")).Text.Contains("Saved practice loop is active") && ((System.Windows.Forms.TextBox)Get(r,"statusBox")).Text.Contains("Ctrl+Shift+0"),"Restored loop notice explains playback and the clear shortcut");Check(Get(r,"lessonReference")!=null,"Saved companion is self-contained when original reference is gone");}
  using(var r=ReaderProbeSetup.Create()) {
   Set(r,"workspaceRootOverride",root);Set(r,"practiceStorageOverride",Path.Combine(dir,"clearstate"));r.OpenPath(savedA);
   string before=File.ReadAllText(savedA);var original=SavedReadingStore.Decode(before);string summary=original.Workspace.Summary,reference=original.Workspace.Reference;
   ((TextBox)Get(r,"sourceBox")).AppendText("\nUNSAVED EDIT MUST NOT BE SAVED BY CLEAR LOOP");
   string cleared=(string)Call(r,"ClearPracticeLoop");var after=SavedReadingStore.Decode(File.ReadAllText(savedA));
   Check(cleared.Contains("No save is needed")&&!after.Workspace.LoopEnabled&&after.Workspace.LoopStart==-1&&after.Workspace.LoopEnd==-1,"Clear loop immediately persists without Save");
   Check(after.Workspace.Summary==summary&&after.Workspace.Reference==reference&&SavedReadingStore.SameContent(before,File.ReadAllText(savedA))&&!File.ReadAllText(savedA).Contains("UNSAVED EDIT"),"Clear loop preserves saved music and unrelated workspace fields without saving unsaved source edits");
   ((TextBox)Get(r,"sourceBox")).Modified=false;Set(r,"loopEnabled",true);Set(r,"loopStart",0);Set(r,"loopEnd",1);Call(r,"RememberWorkspacePosition");
   Check(!SavedReadingStore.Decode(File.ReadAllText(savedA)).Workspace.LoopEnabled,"New loop is not saved by automatic position history");
   Set(r,"loopEnabled",false);Set(r,"loopStart",-1);Set(r,"loopEnd",-1);
  }
  using(var r=ReaderProbeSetup.Create()){Set(r,"workspaceRootOverride",root);Set(r,"practiceStorageOverride",Path.Combine(dir,"reopen-clear"));r.OpenPath(savedA);Check(!(bool)Get(r,"loopEnabled"),"Cleared saved loop remains off after reopening");}
  using(var r=ReaderProbeSetup.Create()) {
   Set(r,"workspaceRootOverride",root);Set(r,"practiceStorageOverride",Path.Combine(dir,"explicit-loop-save"));r.OpenPath(savedA);
   Set(r,"loopEnabled",true);Set(r,"loopStart",0);Set(r,"loopEnd",1);Call(r,"SaveCurrentWorkspace",(object)null);
   Check(SavedReadingStore.Decode(File.ReadAllText(savedA)).Workspace.LoopEnabled,"Explicit Save retains a newly created loop");
   using(var locked=new FileStream(savedA,FileMode.Open,FileAccess.Read,FileShare.None)) {
    string message=(string)Call(r,"ClearPracticeLoop");Check(message.Contains("saved loop could not be cleared")&&!(bool)Get(r,"loopEnabled"),"Unavailable saved reading reports incomplete clearing while stopping the session loop");
   }
   Check(((string)Call(r,"ClearPracticeLoop")).Contains("No save is needed"),"Retry clears saved loop after file becomes available");
  }
  byte[] wav=PracticeDrums.Render("Rock 4/4",120,35);Check(System.Text.Encoding.ASCII.GetString(wav,0,4)=="RIFF"&&BitConverter.ToInt16(wav,22)==2&&BitConverter.ToInt32(wav,40)==352800&&wav.Skip(44).Any(sample=>sample!=0),"Rock drum loop has an actual two-second 120 BPM PCM bar");
  byte[] six=PracticeDrums.Render("Compound 6/8",60,35);Check(BitConverter.ToInt32(six,40)==352800,"6/8 uses two dotted-quarter pulses per bar");
  bool invalid=false;try{PracticeDrums.Render("Rock 4/4",0,35);}catch(ArgumentException){invalid=true;}Check(invalid,"Invalid drum timing is rejected");
  string config=new JavaScriptSerializer().Serialize(LiveGuitarTeacher.SessionConfiguration("marin","No song"));Check(config.Contains("practice_library")&&config.Contains("teacher_profile")&&config.Contains("practice_drums")&&config.Contains("short original exercises"),"Live teacher advertises library, profile and drums with exercise guidance");
  return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}}
}
