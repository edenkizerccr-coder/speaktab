using System;using System.IO;using System.Linq;using System.Web.Script.Serialization;using AccessibleGuitarTabReader;
class FlatReadingProbe {
 static void Check(bool ok,string text){if(!ok)throw new Exception(text);Console.WriteLine("PASS: "+text);}
 static string Reading(){var c=new BeatChart{Title="Shared title",SelectedPartName="Piano"};var b=new BeatStep{Bar=1,Beat=1,PlaybackQuarter=0};b.PlaybackNotes.Add(new PlaybackNote{Midi=60,Duration=1,SourceStaff="1",SourceVoice="1"});c.Beats.Add(b);return SavedReadingStore.Encode("Measure 1, beat 1\nC4",new SavedReadingData{Chart=c,SourceExtension=".musicxml"});}
 [STAThread]static int Main(){try{
  string parent=Path.GetFullPath("work/flat-readings-"+Guid.NewGuid().ToString("N")),root=Path.Combine(parent,"Saved Readings");Directory.CreateDirectory(root);
  for(int i=1;i<=2;i++){string dir=Path.Combine(root,"Songs","Old "+i);Directory.CreateDirectory(dir);var w=new SongWorkspace{Title="Shared title",Identity="source-"+i,OriginalPath="original-"+i,ReadingPath=Path.Combine(dir,"reading.txt"),Summary="Keep lesson "+i,Position=i,Speed=70,LoopEnabled=true,LoopStart=0,LoopEnd=0,PracticeXml="<practice><note position='0'>Keep this advice</note></practice>",Reference="Saved companion",SavedUtc="2026-10-23T12:00:00Z"};File.WriteAllText(w.ReadingPath,Reading());File.WriteAllText(Path.Combine(dir,"workspace.json"),new JavaScriptSerializer().Serialize(w));}
  var works=WorkspaceStore.List(root);Check(works.Count==2&&works.All(w=>Path.GetDirectoryName(w.ReadingPath)==root),"Legacy folders become named files directly in Saved Readings");
  Check(File.Exists(Path.Combine(root,"Shared title.txt"))&&File.Exists(Path.Combine(root,"Shared title (2).txt")),"Same-title arrangements receive readable numbered names without overwriting");
  Check(!Directory.Exists(Path.Combine(root,"Songs"))&&Directory.GetDirectories(root).Length==0,"No per-reading folders or Songs level remain in library");
  Check(Directory.GetFiles(Path.Combine(parent,"Backups"),"workspace.json",SearchOption.AllDirectories).Length==2,"Original legacy folders are retained outside active library for recovery");
  Check(works.All(w=>w.Summary.StartsWith("Keep lesson")&&w.Speed==70&&w.LoopEnabled&&w.PracticeXml.Contains("Keep this advice")&&w.Reference=="Saved companion"&&w.SavedUtc=="2026-10-23T12:00:00Z"),"Migration retains lesson summary, speed, loop, passage notes, companion and saved time");
  Check(WorkspaceStore.List(root).Count==2&&Directory.GetFiles(root,"*.txt").Length==2,"Repeated discovery does not duplicate migrated readings");
  var first=works[0];string before=File.ReadAllText(first.ReadingPath);first.Position=0;WorkspaceStore.Update(first);string after=File.ReadAllText(first.ReadingPath);Check(SavedReadingStore.MusicFingerprint(before)==SavedReadingStore.MusicFingerprint(after),"Resume metadata does not invalidate the music fingerprint or practice notes");Check(SavedReadingStore.SameContent(before,after),"Resume metadata changes do not mark unchanged score content as edited");
  WorkspaceStore.Save(root,first,after);Check(Directory.GetFiles(root,"*.txt").Length==2,"Repeated saves update the same flat file");
  string renamed=Path.Combine(root,"My own name.txt");File.Move(first.ReadingPath,renamed);var listed=WorkspaceStore.List(root).Single(w=>w.Identity==first.Identity);Check(listed.Title=="My own name"&&listed.ReadingPath==renamed,"Renaming the file preserves its identity and updates library name");
  string deleted=works[1].ReadingPath;File.Delete(deleted);Check(WorkspaceStore.List(root).Count==1&&!File.Exists(deleted),"Deleting a named file removes it from library without restoring a backup");
  string raw=File.ReadAllText(renamed);var data=SavedReadingStore.Decode(raw);Check(data.Chart.Beats[0].PlaybackNotes[0].Midi==60&&data.Workspace.Summary.StartsWith("Keep lesson"),"One file contains music and lesson metadata together");
  return 0;
 }catch(Exception e){Console.Error.WriteLine(e);return 1;}}
}
