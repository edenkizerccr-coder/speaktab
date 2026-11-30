using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using AccessibleGuitarTabReader;

class ReadingFolderChoiceProbe {
 static readonly BindingFlags Flags=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object target,string name){return target.GetType().GetField(name,Flags).GetValue(target);}
 static void Set(object target,string name,object value){target.GetType().GetField(name,Flags).SetValue(target,value);}
 static object Call(object target,string name,params object[] args){return target.GetType().GetMethod(name,Flags).Invoke(target,args);}
 static string Root(ReaderForm reader){return (string)reader.GetType().GetProperty("WorkspaceRoot",Flags).GetValue(reader,null);}
 static List<SongWorkspace> Readings(ReaderForm reader){return (List<SongWorkspace>)Call(reader,"AllWorkspaceReadings");}
 static void Check(bool ok,string description){if(!ok)throw new Exception(description);Console.WriteLine("PASS: "+description);}
 static string Reading(){
  var chart=new BeatChart{Title="Old song",SelectedPartName="Guitar"};
  chart.Beats.Add(new BeatStep{Bar=1,Beat=1,PlaybackQuarter=0,SpokenText="C4 quarter note"});
  return SavedReadingStore.Encode("Measure 1, beat 1. C4 quarter note",new SavedReadingData{Chart=chart,SourceExtension=".musicxml"});
 }
 [STAThread]static int Main(){try{
  string parent=Path.GetFullPath(Path.Combine("work","reading-folder-choice-"+Guid.NewGuid().ToString("N")));
  string originalRoot=Path.Combine(parent,"Original Saved Readings"),chosenRoot=Path.Combine(parent,"Chosen Saved Readings"),laterRoot=Path.Combine(parent,"Later Saved Readings"),settings=Path.Combine(parent,"Practice settings");
  Directory.CreateDirectory(originalRoot);Directory.CreateDirectory(chosenRoot);Directory.CreateDirectory(laterRoot);Directory.CreateDirectory(settings);
  var old=new SongWorkspace{Title="Old song",Identity="old-score|Guitar",OriginalPath="old-score.musicxml",Part="Guitar",Instrument="Guitar"};
  string oldPath=WorkspaceStore.Save(originalRoot,old,Reading()),oldBytes=File.ReadAllText(oldPath);
  string legacyFolder=Path.Combine(originalRoot,"Songs","legacy"),legacyPath=Path.Combine(legacyFolder,"reading.txt");
  Directory.CreateDirectory(legacyFolder);
  File.WriteAllText(Path.Combine(legacyFolder,"workspace.json"),new JavaScriptSerializer().Serialize(new SongWorkspace{Title="Legacy song",Identity="legacy-score|Guitar",OriginalPath="legacy-score.musicxml",Part="Guitar",Instrument="Guitar"}));
  File.WriteAllText(legacyPath,Reading());
  string source=Path.Combine(parent,"New song tab.txt"),sourceText="New song tab\ne|--0--2--|\nB|--------|\nG|--------|\nD|--------|\nA|--------|\nE|--------|";
  File.WriteAllText(source,sourceText);
  string newPath;
  using(var reader=ReaderProbeSetup.Create()){
   Set(reader,"defaultWorkspaceRootOverride",originalRoot);Set(reader,"practiceStorageOverride",settings);Set(reader,"workspaceRootOverride",null);
   Check(Root(reader)==originalRoot,"Default My readings root is used before a choice");
   Check((bool)Call(reader,"SetSavedReadingsFolder",chosenRoot),"Choosing a writable My readings folder succeeds");
   Check(Root(reader)==chosenRoot&&File.Exists(Path.Combine(settings,"reading-library-folders.json")),"Chosen folder is active and persisted");
   Check(Readings(reader).Any(w=>w.ReadingPath==oldPath),"Existing reading in the original folder remains listed");
   Check(Readings(reader).Any(w=>w.ReadingPath==legacyPath),"Older nested reading remains listed in place");
   reader.OpenPath(source);
   Check((bool)Call(reader,"SaveCurrentWorkspace",(object)null),"Ctrl+S canonical save action succeeds with chosen folder");
   newPath=(string)Get(reader,"lastSavedPath");
   Check(Path.GetDirectoryName(newPath)==chosenRoot&&File.Exists(newPath),"New canonical reading is saved in the chosen folder");
   Check(Readings(reader).Count==3,"My readings contains new, old, and legacy readings together");
   Check(File.ReadAllText(oldPath)==oldBytes&&File.Exists(legacyPath)&&File.Exists(Path.Combine(legacyFolder,"workspace.json"))&&File.ReadAllText(source)==sourceText,"Folder choice neither moves nor edits previous readings or source music");
   Check((bool)Call(reader,"SetSavedReadingsFolder",laterRoot),"Changing the chosen folder again succeeds");
   Check(Readings(reader).Any(w=>w.ReadingPath==oldPath)&&Readings(reader).Any(w=>w.ReadingPath==newPath),"Both previous library folders remain discoverable");
   Check(!(bool)Call(reader,"SetSavedReadingsFolder","relative-folder")&&Root(reader)==laterRoot,"Invalid folder choice leaves the active folder unchanged");
  }
  using(var reader=ReaderProbeSetup.Create()){
   Set(reader,"defaultWorkspaceRootOverride",originalRoot);Set(reader,"practiceStorageOverride",settings);Set(reader,"workspaceRootOverride",null);
   Check(Root(reader)==laterRoot,"Chosen folder survives a fresh Reader session");
   Check(Readings(reader).Any(w=>w.ReadingPath==oldPath)&&Readings(reader).Any(w=>w.ReadingPath==newPath),"Original and previous chosen readings survive a fresh Reader session");
   string isolated=Path.Combine(parent,"Test override");Directory.CreateDirectory(isolated);
   Set(reader,"workspaceRootOverride",isolated);
   Check(Root(reader)==isolated&&Readings(reader).Count==0,"Existing test override takes precedence and does not mix in user folders");
  }
  return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex.GetBaseException());return 1;}}
}
