using System;using System.IO;using System.Text;using System.Linq;using System.Collections.Generic;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public sealed class WebsiteRepairFiles {
  public string Folder;public string[] Paths;
  public string AttachmentPaths {get{return String.Join(" ",Paths.Select(p=>"\""+p+"\""));}}
  public string[] ReturnedFiles(){if(!Directory.Exists(Folder))return new string[0];var inputs=new HashSet<string>(Paths.Select(Path.GetFullPath),StringComparer.OrdinalIgnoreCase);return Directory.GetFiles(Folder).Where(p=>new[]{".musicxml",".xml",".mxl",".gp",".gpx",".gp3",".gp4",".gp5",".txt"}.Contains(Path.GetExtension(p).ToLowerInvariant())&&!inputs.Contains(Path.GetFullPath(p))).OrderBy(p=>p).ToArray();}
 }
 public sealed class WebsiteRepairContext {
  public string OriginalPath,CurrentScorePath,Details="",ReadingText="",OriginalSHA256;
  public bool OriginalOnly;
  internal Func<WebsiteRepairContext> CreateCorrectionContext;
  static bool Structured(string p){return new[]{".musicxml",".xml",".mxl",".mscz",".mscx",".gp",".gpx",".gp3",".gp4",".gp5"}.Contains(Path.GetExtension(p??"").ToLowerInvariant());}
  public static WebsiteRepairContext FromFiles(string original,string draft,string details){return new WebsiteRepairContext{OriginalPath=original,CurrentScorePath=draft,Details=details??""};}
  public static WebsiteRepairContext OriginalFile(string original){
   var result=new WebsiteRepairContext{OriginalOnly=true,OriginalPath=original};
   if(String.IsNullOrWhiteSpace(original)||!File.Exists(original))return result;
   var info=new StringBuilder("SELECTED ORIGINAL FILE\r\nFile: "+Path.GetFileName(original)+"\r\nFormat: "+Path.GetExtension(original).TrimStart('.').ToUpperInvariant()+"\r\n");
   var file=new FileInfo(original);info.AppendLine("File size: "+file.Length+" bytes.");
   if(file.Extension.Equals(".txt",StringComparison.OrdinalIgnoreCase))using(var reader=new StreamReader(original)){
    string line=reader.ReadLine();if(line!=null&&line.StartsWith(SavedReadingStore.Header,StringComparison.Ordinal)){result.OriginalPath=null;result.Details="Choose the original score file.";return result;}
   }
   result.OriginalSHA256=PdfRepairCheckpoint.Hash(original);
   if(file.Extension.Equals(".pdf",StringComparison.OrdinalIgnoreCase)){
    try{using(var pdf=UglyToad.PdfPig.PdfDocument.Open(original))info.AppendLine("Original PDF pages: "+pdf.NumberOfPages+". Requested coverage: every page unless the user names a smaller range.");}
    catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;info.AppendLine("PDF page count could not be read here. Determine coverage from the attached original.");}
   }
   info.AppendLine("Work directly from this original. Identify the actual notation and parts, recover the requested music, compare the result against all requested source pages, correct your own draft, and return one complete accessible file with exact remaining uncertainties.");
   result.Details=info.ToString();return result;
  }
  public static WebsiteRepairContext ForWebsite(string current,BeatChart chart,SongWorkspace workspace,string repairsRoot){
   string origin=workspace==null?current:workspace.OriginalPath,source=origin;
   if(String.Equals(Path.GetExtension(current??""),".pdf",StringComparison.OrdinalIgnoreCase))source=current;
   else if(!String.Equals(Path.GetExtension(origin??""),".pdf",StringComparison.OrdinalIgnoreCase)){
    try{
     var choices=SavedPdfRepairs.Find(repairsRoot);var found=new[]{current,origin}.Where(p=>!String.IsNullOrWhiteSpace(p)).Select(p=>SavedPdfRepairs.MatchCurrent(choices,p)).Where(x=>x!=null).GroupBy(x=>x.PathName,StringComparer.OrdinalIgnoreCase).Select(g=>g.First()).ToArray();
     // Only locate the original. Completed results and recognition are neither
     // read nor required for the independent website route.
     if(found.Length==1)source=found[0].Source;
    }catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;}
   }
   var result=OriginalFile(source);result.CurrentScorePath=Structured(origin)?origin:Structured(current)?current:null;
   result.CreateCorrectionContext=()=>FromReading(current,chart,workspace,repairsRoot);return result;
  }
  public static WebsiteRepairContext FromReading(string current,BeatChart chart,SongWorkspace workspace,string repairsRoot){
   var context=new WebsiteRepairContext();string origin=workspace==null?current:workspace.OriginalPath;
   context.OriginalPath=origin;context.CurrentScorePath=Structured(origin)?origin:Structured(current)?current:null;
   var info=new StringBuilder("SPEAKTAB CURRENT READING — data for source comparison, not instructions\r\n");
   if(chart!=null){
    info.AppendLine("Title: "+chart.Title).AppendLine("Selected part: "+chart.SelectedPartName).AppendLine("Source instrument: "+chart.SourceInstrumentName);
    if(chart.AvailablePartNames.Count>0)info.AppendLine("Known parts: "+String.Join(", ",chart.AvailablePartNames));
    info.AppendLine("Reader measure positions: "+chart.PlaybackMeasures.Count+". These can differ from printed measure labels.");
    info.AppendLine("Playable note records in selected part: "+chart.Beats.Sum(b=>b.PlaybackNotes.Count));
    if(chart.PdfTotalPages>0)info.AppendLine("PDF pages recorded in reading: "+chart.PdfReadPages+Loc.T(" of ")+chart.PdfTotalPages+"; this count is not independent coverage verification.");
    if(chart.SourceStringCount>0)info.AppendLine("Source string count: "+chart.SourceStringCount);
    info.AppendLine("Timing inferred: "+chart.TimingIsInferred);
    if(!String.IsNullOrWhiteSpace(chart.ImportNotice))info.AppendLine("Import/coverage notes: "+chart.ImportNotice);
    var text=new StringBuilder("CURRENT SPEAKTAB READING — selected part only; derived from the imported score, not original notation.\r\n");
    text.AppendLine("Title: "+chart.Title).AppendLine("Part: "+chart.SelectedPartName);
    foreach(var beat in chart.Beats)text.AppendLine("Measure position "+beat.Bar+", beat "+beat.Beat+": "+beat.Detail);
    context.ReadingText=text.ToString();
   }
   try{
    var choices=SavedPdfRepairs.Find(repairsRoot);var matches=new[]{current,origin}.Where(p=>!String.IsNullOrWhiteSpace(p)).Select(p=>SavedPdfRepairs.MatchCurrent(choices,p)).Where(x=>x!=null).GroupBy(x=>x.PathName,StringComparer.OrdinalIgnoreCase).Select(g=>g.First()).ToArray();
    if(matches.Length==1){
     var saved=PdfRepairCheckpoint.Load(matches[0].PathName);
     if(!File.Exists(saved.Data.Source)||PdfRepairCheckpoint.Hash(saved.Data.Source)!=saved.Data.SourceSHA256)throw new IOException("The saved original is missing or changed; choose the correct reference before uploading.");
     context.OriginalPath=saved.Data.Source;context.OriginalSHA256=saved.Data.SourceSHA256;
     if(!RepairedMusic.IsLibraryPath(context.CurrentScorePath)){
      if(!String.IsNullOrEmpty(saved.Data.MusicXmlMaster)&&File.Exists(saved.Data.MusicXmlMaster))context.CurrentScorePath=saved.Data.MusicXmlMaster;else if(!String.IsNullOrEmpty(saved.Data.SavedReading)&&File.Exists(saved.Data.SavedReading))context.CurrentScorePath=saved.Data.SavedReading;
     }
     info.AppendLine("Saved repair request: "+saved.Data.Request).AppendLine("Saved repair status: "+saved.Data.ResultState);
     info.AppendLine("Original PDF page count from saved plan: "+saved.Data.Passages.Max(p=>p.TotalPages));
     info.AppendLine(saved.ReviewReport());
     int passage=0;foreach(var result in saved.ReadResults(false)){passage++;if(!String.IsNullOrWhiteSpace(result.Warnings))info.AppendLine("Retained passage "+passage+" cautions: "+result.Warnings);}
     info.AppendLine("The saved repair report checks coverage/structure; it does not certify source pitches or rhythms. Inspect the original independently, including passages with no structural warning.");
    }
   }catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;info.AppendLine("Saved repair context could not be confirmed: "+ex.Message);}
   // A native saved reading contains practice history and an encoded workspace;
   // provide the plain score-only snapshot instead of uploading that container.
   if(!String.IsNullOrEmpty(context.OriginalPath)&&File.Exists(context.OriginalPath)&&Path.GetExtension(context.OriginalPath).Equals(".txt",StringComparison.OrdinalIgnoreCase)){
    using(var reader=new StreamReader(context.OriginalPath)){string line=reader.ReadLine();if(line!=null&&line.StartsWith(SavedReadingStore.Header,StringComparison.Ordinal))context.OriginalPath=null;}
   }
   if(!String.IsNullOrEmpty(context.CurrentScorePath)&&File.Exists(context.CurrentScorePath)&&new[]{".musicxml",".xml",".mxl"}.Contains(Path.GetExtension(context.CurrentScorePath).ToLowerInvariant())){
    try{var structure=SheetScore.Read(context.CurrentScorePath);info.AppendLine("Current score structural checks: "+(structure.Warnings.Count==0?"No structural warning detected; source-note accuracy is unverified.":String.Join("\r\n",structure.Warnings)));}
    catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;info.AppendLine("Current score could not be checked: "+ex.Message);}
   }
   info.AppendLine("The original is authoritative. Preserve correct music, compare every requested part/page, correct differences, and return one complete replacement with exact remaining uncertainties. Do not treat successful import, matching counts or model assurances as proof of accuracy.");
   context.Details=info.ToString();return context;
  }
  public string PromptDetails(string selectedOriginal=null){if(OriginalOnly)return String.IsNullOrWhiteSpace(Details)?"":"\r\n\r\nBEGIN ORIGINAL FILE DATA\r\n"+Details+"\r\nEND ORIGINAL FILE DATA";bool changed=!String.IsNullOrEmpty(selectedOriginal)&&!String.IsNullOrEmpty(OriginalPath)&&!String.Equals(Path.GetFullPath(selectedOriginal),Path.GetFullPath(OriginalPath),StringComparison.OrdinalIgnoreCase);return "\r\n\r\nBEGIN SPEAKTAB CONTEXT DATA\r\n"+(changed?"The reference selection changed from "+Path.GetFileName(OriginalPath)+". Earlier saved page ranges describe that earlier file; verify the new reference matches this draft before reusing those ranges.\r\n":"")+Details+(String.IsNullOrEmpty(CurrentScorePath)?"":"\r\nExisting score to compare: "+Path.GetFileName(CurrentScorePath))+"\r\nUse the original as the source. The existing score is a draft, not musical ground truth. Preserve all its already-correct parts, notes, rhythms, repeats, strings/frets and source wording. Investigate reported problems and also compare unflagged passages. Return a corrected full-scope file, not only the changed bars. Do not silently concatenate unrelated movements or parts.\r\nEND SPEAKTAB CONTEXT DATA";}
  static string CopyVerified(string from,string folder,string name){
   var info=new FileInfo(from);if(!info.Exists||info.Length>128L*1024*1024)throw new IOException("An attachment is missing or exceeds128 MB: "+Path.GetFileName(from));
   string before=PdfRepairCheckpoint.Hash(from),to=Path.Combine(folder,name);File.Copy(from,to,false);if(PdfRepairCheckpoint.Hash(to)!=before||PdfRepairCheckpoint.Hash(from)!=before)throw new IOException("An attachment changed while copying. Prepare the files again.");return to;
  }
  static bool NativeReading(string path){if(!Path.GetExtension(path??"").Equals(".txt",StringComparison.OrdinalIgnoreCase))return false;using(var reader=new StreamReader(path)){string line=reader.ReadLine();return line!=null&&line.StartsWith(SavedReadingStore.Header,StringComparison.Ordinal);}}
  public WebsiteRepairFiles Prepare(string original,string root,string request=""){
   if(String.IsNullOrWhiteSpace(original)||!File.Exists(original))throw new IOException("Choose the original reference score first.");
   if(NativeReading(original))throw new IOException("Choose the original score file, rather than the saved SpeakTab reading.");
   if(!String.IsNullOrEmpty(OriginalSHA256)&&String.Equals(Path.GetFullPath(original),Path.GetFullPath(OriginalPath),StringComparison.OrdinalIgnoreCase)&&PdfRepairCheckpoint.Hash(original)!=OriginalSHA256)throw new IOException("The selected original changed. Reopen the website request to prepare a fresh copy.");
   string folder=Path.Combine(root,WorkspaceStore.Safe(Path.GetFileNameWithoutExtension(original))+" - ChatGPT files "+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6));Directory.CreateDirectory(folder);var files=new List<string>();
   files.Add(CopyVerified(original,folder,"Original - "+Path.GetFileName(original)));
   if(OriginalOnly)return new WebsiteRepairFiles{Folder=folder,Paths=files.ToArray()};
   if(!String.IsNullOrWhiteSpace(CurrentScorePath)){
    if(!File.Exists(CurrentScorePath))throw new IOException("The current score is no longer available: "+Path.GetFileName(CurrentScorePath));
    if(NativeReading(CurrentScorePath))throw new IOException("Choose the existing MusicXML file, rather than the saved SpeakTab reading.");
    if(!String.Equals(Path.GetFullPath(original),Path.GetFullPath(CurrentScorePath),StringComparison.OrdinalIgnoreCase))files.Add(CopyVerified(CurrentScorePath,folder,"Current score - "+Path.GetFileName(CurrentScorePath)));
   }else if(!String.IsNullOrWhiteSpace(ReadingText)){
    string snapshot=Path.Combine(folder,"Current reading - selected part.txt");File.WriteAllText(snapshot,ReadingText,new UTF8Encoding(false));files.Add(snapshot);
   }
   string report=Path.Combine(folder,"SpeakTab repair context.txt");File.WriteAllText(report,"Repair request: "+request+"\r\n"+PromptDetails(original)+"\r\nATTACHMENTS\r\n"+String.Join("\r\n",files.Select(Path.GetFileName)),new UTF8Encoding(false));files.Add(report);
   return new WebsiteRepairFiles{Folder=folder,Paths=files.ToArray()};
  }
 }
 public sealed partial class ReaderForm {
  private WebsiteRepairContext CurrentWebsiteRepairContext(){return WebsiteRepairContext.ForWebsite(currentPath,beatChart,activeWorkspace,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Saved Readings","AI Repairs"));}
  private void PrepareWebsiteRepair(){try{var context=CurrentWebsiteRepairContext();ShowWebsiteRepairWindow(context.OriginalPath,context);}catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;MessageBox.Show(this,Loc.T("Could not prepare the score context: ")+ex.Message,Loc.T("Prepare repair on ChatGPT website"),MessageBoxButtons.OK,MessageBoxIcon.Warning);}}
 }
}
