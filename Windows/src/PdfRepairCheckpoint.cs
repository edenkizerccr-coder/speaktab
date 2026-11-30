using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace AccessibleGuitarTabReader {
 public sealed class PdfRepairPassage {
  public int Page, TotalPages, FirstMeasure, LastMeasure, PageMeasureCount;
 }
 public sealed class PdfRepairSavedPassage {
  public string File, SHA256;
 }
 public sealed class PdfRepairReviewPassage {public int Index;public string Range,Reason;}
 public sealed class PdfRepairSessionData {
  public int Version=2, Provider, PreferredStaffPositions;
  public bool DirectPlanningComplete;
  public string Source, SourceSHA256, Recognized, RecognizedSHA256, RecognitionWarnings, Request, Model, Effort, StopReason;
  public string ResultState, ResultReason, SavedReading, MusicXmlMaster;
  public List<PdfRepairPassage> Passages=new List<PdfRepairPassage>();
  public List<PdfRepairSavedPassage> Saved=new List<PdfRepairSavedPassage>();
 }
 public sealed class PdfRepairCheckpoint {
  public const string FileName="Continue PDF repair.speaktab-repair.json";
  public string PathName { get; private set; }
  public PdfRepairSessionData Data { get; private set; }
  public string Folder { get { return Path.GetDirectoryName(PathName); } }
  public bool CanContinue { get { return Data.Saved.Count<Data.Passages.Count; } }
  public string NextRange { get {
   if(!CanContinue)return "No unprocessed passages remain.";
   var p=Data.Passages[Data.Saved.Count];return PdfDirectPassages.RangeLabel(p.Page,p.FirstMeasure,p.LastMeasure,p.PageMeasureCount);
  } }
  public static string Hash(string file){using(var stream=File.OpenRead(file))using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");}
  public static string SourceName(string source){string name=Path.GetFileNameWithoutExtension(source??"");foreach(char c in Path.GetInvalidFileNameChars())name=name.Replace(c,'_');name=name.Trim().TrimEnd('.');if(name.Length>40)name=name.Substring(0,40).TrimEnd();return name.Length==0?"Music score":name;}
  string ResultName(int index){return SourceName(Data.Source)+" - passage "+(index+1).ToString("D3")+" result.json";}
  public static PdfRepairCheckpoint Create(string source,string recognized,string warnings,string request,int provider,string model,string effort,IList<RepairAttachment> passages,string folder){
   if(!File.Exists(source))throw new IOException("The original PDF could not be found. Nothing was sent.");
   Directory.CreateDirectory(folder);
   var checkpoint=new PdfRepairCheckpoint{PathName=Path.Combine(Path.GetFullPath(folder),FileName),Data=new PdfRepairSessionData{Source=Path.GetFullPath(source),SourceSHA256=Hash(source),Recognized=recognized,RecognitionWarnings=warnings,Request=request,Provider=provider,Model=model,Effort=effort,StopReason=""}};
   if(!String.IsNullOrEmpty(recognized))checkpoint.Data.RecognizedSHA256=Hash(recognized);
   checkpoint.SetPlan(passages);checkpoint.Save();return checkpoint;
  }
  public static PdfRepairCheckpoint Load(string path){
   var file=new FileInfo(path);if(!file.Exists||file.Length>1024*1024)throw new IOException("This is not a supported saved PDF repair.");
   var data=InAppRemediation.Json().Deserialize<PdfRepairSessionData>(File.ReadAllText(path,Encoding.UTF8));
   if(data==null||(data.Version!=1&&data.Version!=2)||data.Passages==null||data.Saved==null||data.Passages.Count<1||data.Passages.Count>PdfDirectPassages.MaximumPassages||data.Saved.Count>data.Passages.Count||data.Provider<0||data.Provider>2||String.IsNullOrWhiteSpace(data.Request))throw new IOException("The saved repair information is incomplete. Retained music is unchanged.");
   var checkpoint=new PdfRepairCheckpoint{PathName=Path.GetFullPath(path),Data=data};checkpoint.ValidateInputs(data.Source,data.Recognized,data.Request);checkpoint.CheckPlan();checkpoint.ReadResults(false);return checkpoint;
  }
  public void ValidateInputs(string source,string recognized,string request){
   if(!String.Equals(Path.GetFullPath(source),Data.Source,StringComparison.OrdinalIgnoreCase)||request!=Data.Request||!File.Exists(source)||Hash(source)!=Data.SourceSHA256)throw new IOException("The original PDF or repair request has changed. No saved passage was reused and nothing was sent. Load the matching original saved repair, or start a separate new repair.");
   if(!String.Equals(recognized??"",Data.Recognized??"",StringComparison.OrdinalIgnoreCase)||(!String.IsNullOrEmpty(Data.Recognized)&&(!File.Exists(Data.Recognized)||Hash(Data.Recognized)!=Data.RecognizedSHA256)))throw new IOException("The recognized score used by this repair has changed or is missing. Nothing was sent; retained music is unchanged.");
  }
  void CheckPlan(){CheckPlan(Data.Passages);}
  static void CheckPlan(IList<PdfRepairPassage> passages){
   if(passages==null||passages.Count<1||passages.Count>PdfDirectPassages.MaximumPassages)throw new IOException("Unsupported saved passage count. Nothing was sent.");
   int page=0,last=0,ordinalTotal=0;bool unbounded=false;
   foreach(var p in passages){
    if(p.Page<1||p.TotalPages<1||p.TotalPages>20||p.Page>p.TotalPages||p.Page<page||p.FirstMeasure<0||p.LastMeasure<p.FirstMeasure||(p.FirstMeasure==0&&p.LastMeasure!=0)||p.TotalPages!=passages[0].TotalPages)throw new IOException("The saved passage plan is invalid. Nothing was sent.");
    if(p.Page==page&&(unbounded||p.FirstMeasure==0||p.FirstMeasure<=last))throw new IOException("Saved passages overlap. Nothing was sent.");
    if(p.Page!=page&&ordinalTotal>0&&last!=ordinalTotal)throw new IOException("A page-position plan omits the end of a source page. Nothing was sent.");
    if(p.PageMeasureCount<0||p.PageMeasureCount>800||(p.PageMeasureCount>0&&(p.FirstMeasure<1||p.LastMeasure>p.PageMeasureCount||p.FirstMeasure!=(p.Page==page?last+1:1)||(p.Page==page&&p.PageMeasureCount!=ordinalTotal))))throw new IOException("The page-position plan has a gap or inconsistent measure count. Nothing was sent.");
    page=p.Page;last=p.LastMeasure;unbounded=p.FirstMeasure==0;ordinalTotal=p.PageMeasureCount;
   }
   if(ordinalTotal>0&&last!=ordinalTotal)throw new IOException("The page-position plan omits final measures. Nothing was sent.");
  }
  public List<RepairAttachment> RebuildPages(){
   ValidateInputs(Data.Source,Data.Recognized,Data.Request);CheckPlan();
   var originals=VisualPdfRepair.Pages(InAppRemediation.Load(Data.Source));
   if(originals.Count!=Data.Passages[0].TotalPages)throw new IOException("The original PDF page count does not match this repair. Nothing was sent.");
   return Data.Passages.Select(p=>new RepairAttachment{Name=originals[p.Page-1].Name,Kind="document",MediaType="application/pdf",Data=originals[p.Page-1].Data,SourcePage=p.Page,SourcePageCount=p.TotalPages,FirstMeasure=p.FirstMeasure,LastMeasure=p.LastMeasure,PageMeasureCount=p.PageMeasureCount}).ToList();
  }
  public void SetPlan(IList<RepairAttachment> passages){
   if(Data.Saved.Count>passages.Count)throw new IOException("The new passage plan omits retained music. Nothing was sent.");
   for(int i=0;i<Data.Saved.Count;i++){var old=Data.Passages[i];var p=passages[i];if(old.Page!=(p.SourcePage>0?p.SourcePage:i+1)||old.FirstMeasure!=p.FirstMeasure||old.LastMeasure!=p.LastMeasure||old.PageMeasureCount!=p.PageMeasureCount)throw new IOException("A completed passage changed its source range. Nothing was sent.");}
   var candidate=passages.Select((p,i)=>new PdfRepairPassage{Page=p.SourcePage>0?p.SourcePage:i+1,TotalPages=p.SourcePageCount>0?p.SourcePageCount:passages.Count,FirstMeasure=p.FirstMeasure,LastMeasure=p.LastMeasure,PageMeasureCount=p.PageMeasureCount}).ToList();CheckPlan(candidate);if(candidate.Any(p=>p.PageMeasureCount>0))Data.Version=2;Data.Passages=candidate;
  }
  public List<RepairResult> ReadResults(bool requireTablature){
   var results=new List<RepairResult>();long total=0;
   for(int i=0;i<Data.Saved.Count;i++){
    var saved=Data.Saved[i];string expected=ResultName(i),legacy="section-"+(i+1).ToString("D3")+"-result.json";
    if(saved==null||(saved.File!=expected&&saved.File!=legacy))throw new IOException("A saved passage has an unexpected file name. Nothing was sent.");
    string path=Path.Combine(Folder,saved.File);var file=new FileInfo(path);
    if(!file.Exists||file.Length>8*1024*1024||(total+=file.Length)>64*1024*1024||Hash(path)!=saved.SHA256)throw new IOException("A retained passage is missing or has changed. Nothing was sent; remaining files are preserved.");
    var result=InAppRemediation.Parse(File.ReadAllText(path,Encoding.UTF8));
    result=RecheckEarlierEncodingFlag(result,i);
    if(requireTablature&&result.PageKind!="non_music")InAppRemediation.RequireTablature(result);
    PdfRepairValidation.CheckResult(result,Scope(i));
    results.Add(result);
   }
   return results;
  }
  RepairAttachment Scope(int index){var p=Data.Passages[index];return new RepairAttachment{Name=Path.GetFileName(Data.Source),SourcePage=p.Page,SourcePageCount=p.TotalPages,FirstMeasure=p.FirstMeasure,LastMeasure=p.LastMeasure,PageMeasureCount=p.PageMeasureCount};}
  RepairResult RecheckEarlierEncodingFlag(RepairResult result,int index){
   var scope=Scope(index);string marker="Original page "+scope.SourcePage+(scope.FirstMeasure>0?", measures "+scope.FirstMeasure+" through "+scope.LastMeasure:"")+": returned measure encoding needs correction; missing source notes are not established by this check.";
   if(result.Format!="musicxml"||result.CoverageStatus!="partial"||(result.MissingRanges??"").Trim()!=marker||PdfRepairValidation.Check(result.Content,scope.FirstMeasure,scope.LastMeasure).Length!=0)return result;
   string stem="page-"+(index+1).ToString("D3");
   var candidates=new[]{"-detail-response.json","-octave-review-response.json","-assembly-correction-response.json","-encoding-correction-response.json","-response.json"}.Select(s=>Path.Combine(Folder,stem+s)).Where(File.Exists).OrderByDescending(File.GetLastWriteTimeUtc);
   foreach(string file in candidates){try{
    if(new FileInfo(file).Length>8*1024*1024)continue;
    var original=InAppRemediation.Parse(File.ReadAllText(file,Encoding.UTF8));
    if(original.Format==result.Format&&original.Content==result.Content&&original.CompleteRequestedScope&&original.Importable&&PdfRepairValidation.Check(original.Content,scope.FirstMeasure,scope.LastMeasure).Length==0)return original;
   }catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;if(!(ex is IOException||ex is ArgumentException||ex is InvalidOperationException))throw;}}
   return result;
  }
  public List<PdfRepairReviewPassage> ReviewPassages(){
   var results=ReadResults(InAppRemediation.WantsTablature(Data.Request));var review=new List<PdfRepairReviewPassage>();
    for(int i=0;i<results.Count;i++){var r=results[i];if(r.CompleteRequestedScope&&(r.Importable||r.PageKind=="non_music"||r.TextOnly&&r.SourceNotation=="lyrics"))continue;var p=Data.Passages[i];review.Add(new PdfRepairReviewPassage{Index=i,Range=PdfDirectPassages.RangeLabel(p.Page,p.FirstMeasure,p.LastMeasure,p.PageMeasureCount),Reason=String.IsNullOrWhiteSpace(r.MissingRanges)?r.Validation:r.MissingRanges});}
   return review;
  }
  public string ReviewReport(bool offerRetry=true){
   var text=new StringBuilder("PDF repair report\r\nFile: "+Path.GetFileName(Data.Source)+"\r\n"+Data.Saved.Count+" of "+Data.Passages.Count+" passages saved.\r\n");
   if(CanContinue)text.AppendLine("Paused: "+Explain(Data.StopReason)+"\r\nNext: "+NextRange+".\r\nChoose Continue unfinished repair.");
   var review=ReviewPassages();text.AppendLine(review.Count+" saved passages need review.");foreach(var item in review)text.AppendLine("\r\n"+item.Range+"\r\n"+item.Reason);
   if(!CanContinue)text.AppendLine(review.Count>0&&offerRetry?"\r\nRebuild saved reading rechecks and joins saved material. Repair flagged passages retries only the listed groups.":Data.ResultState=="text_only"?"\r\nRebuild saved reading joins the retained text locally.":"\r\nRebuild saved reading joins the retained music locally.");
   return text.ToString();
  }
  static string ResultJson(RepairResult result){return InAppRemediation.Json().Serialize(new{summary=result.Summary,coverage=result.Coverage,coverage_status=result.CoverageStatus,missing_ranges=result.MissingRanges,page_kind=result.PageKind,source_notation=result.SourceNotation,warnings=result.Warnings,reading_text=result.Reading,format=result.Format,content=result.Content});}
  string[] ReviewAttemptFolders(){
   string attempts=Path.Combine(Folder,"Review attempts");
   return Directory.Exists(attempts)?Directory.GetDirectories(attempts).OrderByDescending(Path.GetFileName,StringComparer.Ordinal).ToArray():new string[0];
  }
  static IEnumerable<RepairResult> FinishedRetries(IEnumerable<string> folders,int passage){
   string marker="-"+(passage+1).ToString("D3")+"-";
   return folders.Where(p=>Path.GetFileName(p).Contains(marker)).Select(ReadRetryResult).Where(r=>r!=null);
  }
  internal List<PdfRepairReviewPassage> PendingReviewPassages(){
   var folders=ReviewAttemptFolders();
   return ReviewPassages().Where(p=>!FinishedRetries(folders,p.Index).Any()).ToList();
  }
  internal List<RepairResult> LatestRetryResults(out bool checkedAgain){
   checkedAgain=false;
   if(CanContinue)return null;
   var folders=ReviewAttemptFolders();
   if(folders.Length==0)return null;
   bool tab=InAppRemediation.WantsTablature(Data.Request),revised=false;
   var results=ReadResults(tab);
   foreach(var item in ReviewPassages()){
    foreach(var reply in FinishedRetries(folders,item.Index)){
     checkedAgain=true;
     if(tab&&reply.PageKind!="non_music")InAppRemediation.RequireTablature(reply);
     if(PdfRepairValidation.CheckResult(reply,Scope(item.Index)).Length==0&&PdfRepairScoreMerge.HasRevisedMusic(results[item.Index],reply)){
      results[item.Index]=reply;
      revised=true;
      break;
     }
    }
   }
   return revised?results:null;
  }
  static RepairResult ReadRetryResult(string folder){
   try{
    string saved=Path.Combine(folder,"review-result.json");
    if(File.Exists(saved))return ReadRetryJson(saved);
    // Earlier versions saved the final page with its exact review notice and
    // the raw replies separately. Recover only the reply matching that page.
    string stem=Path.Combine(folder,"page-001");
    string music=stem+"-partial.musicxml",notice=music+".repair-notice.txt";
    if(!File.Exists(music)||!File.Exists(notice)||new FileInfo(music).Length>8*1024*1024||new FileInfo(notice).Length>1024*1024)return null;
    string expected=File.ReadAllText(music,Encoding.UTF8),notes=File.ReadAllText(notice,Encoding.UTF8);
    foreach(string suffix in new[]{"-detail-response.json","-octave-review-response.json","-assembly-correction-response.json","-response.json"}){
     string path=stem+suffix;
     if(!File.Exists(path))continue;
     var result=ReadRetryJson(path);
     if(result!=null&&result.Importable&&result.Format=="musicxml"&&InAppRemediation.AnnotateReading(result,notes)==expected)return result;
    }
   }catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;}
   return null;
  }
  static RepairResult ReadRetryJson(string path){
   return new FileInfo(path).Length<=8*1024*1024?InAppRemediation.Parse(File.ReadAllText(path,Encoding.UTF8)):null;
  }
  void ReplaceReviewedResult(int index,RepairResult result,string attemptFolder,bool improvedPartial=false){
   if(!result.CanApply&&!(improvedPartial&&result.Importable))throw new IOException("The retry still needs review; the earlier saved passage was kept.");
   var saved=Data.Saved[index];if(saved.File!=ResultName(index)&&saved.File!="section-"+(index+1).ToString("D3")+"-result.json")throw new IOException("The saved result name changed.");
   string path=Path.Combine(Folder,saved.File),oldHash=saved.SHA256;if(Hash(path)!=oldHash)throw new IOException("The saved result changed before replacement.");
   string temp=Path.Combine(attemptFolder,"accepted-result.tmp"),backup=Path.Combine(attemptFolder,"previous-result.json");File.WriteAllText(temp,ResultJson(result),new UTF8Encoding(false));
   File.Replace(temp,path,backup);saved.SHA256=Hash(path);
   try{if(Hash(backup)!=oldHash)throw new IOException("The previous result backup did not match.");Save();}
   catch{File.Replace(backup,path,Path.Combine(attemptFolder,"uncommitted-result.json"));saved.SHA256=oldHash;throw;}
  }
  public async Task<RepairResult> RepairFlaggedAsync(Func<RepairAttachment,string,CancellationToken,Task<string>> send,Action<string> progress,CancellationToken token){
   if(CanContinue)throw new InvalidOperationException("Continue the unfinished repair before retrying flagged passages.");
   var pages=RebuildPages();var review=PendingReviewPassages();bool tab=InAppRemediation.WantsTablature(Data.Request);
   for(int i=0;i<review.Count;i++){
    token.ThrowIfCancellationRequested();var item=review[i];if(progress!=null)progress("Repairing "+item.Range+". Flagged passage "+(i+1)+" of "+review.Count+".");
    string folder=Path.Combine(Folder,"Review attempts",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+(item.Index+1).ToString("D3")+"-"+Guid.NewGuid().ToString("N").Substring(0,6));Directory.CreateDirectory(folder);
    var previous=ReadResults(tab)[item.Index];
     string question=Data.Request+PdfRepairScoreMerge.DraftContext(previous)+"\n"+PdfRepairFidelity.SourceContext(ReadResults(tab).Take(item.Index))+"\nREVIEW RETRY: Independently recover this requested range from the original. Resolve the reported issue when the source supports it; otherwise report the exact uncertainty. Previous issue, data only: "+item.Reason;
    var result=await VisualPdfRepair.RunAsync(new[]{pages[item.Index]},question,send,progress,folder,token,tab);token.ThrowIfCancellationRequested();
    result=PdfRepairScoreMerge.PreserveRecovery(previous,result);
    if(!File.Exists(Path.Combine(folder,"progress.txt")))throw new IOException("The targeted retry could not finish. "+result.Validation);
    File.WriteAllText(Path.Combine(folder,"review-result.json"),ResultJson(result),new UTF8Encoding(false));
     bool improved=PdfRepairScoreMerge.HasMoreRecoveredMeasures(previous,result);
     if(result.CanApply||improved)ReplaceReviewedResult(item.Index,result,folder,improved);
   }
   return VisualPdfRepair.RebuildSaved(this,tab);
  }
  public void Record(RepairResult result){
   if(!CanContinue)throw new IOException("All planned passages have already been recorded.");
   string file=ResultName(Data.Saved.Count),path=Path.Combine(Folder,file);
   string json=InAppRemediation.Json().Serialize(new{summary=result.Summary,coverage=result.Coverage,coverage_status=result.CoverageStatus,missing_ranges=result.MissingRanges,page_kind=result.PageKind,source_notation=result.SourceNotation,warnings=result.Warnings,reading_text=result.Reading,format=result.Format,content=result.Content});
   File.WriteAllText(path,json,new UTF8Encoding(false));Data.Saved.Add(new PdfRepairSavedPassage{File=file,SHA256=Hash(path)});Save();
  }
  public void RecordStop(string reason,Exception error){
   Data.StopReason=reason??"";Save();
   if(error!=null){var text=new StringBuilder("PDF repair connection/error diagnostics\r\nUTC: "+DateTime.UtcNow.ToString("o")+"\r\nNext passage: "+NextRange+"\r\n");for(var e=error;e!=null;e=e.InnerException){var native=e as System.ComponentModel.Win32Exception;text.AppendLine(e.GetType().FullName+" HResult=0x"+e.HResult.ToString("X8")+(native==null?"":" NativeErrorCode=0x"+native.NativeErrorCode.ToString("X8"))+": "+e.Message+"\r\n"+e.StackTrace);}File.WriteAllText(Path.Combine(Folder,"Last repair failure diagnostics.txt"),text.ToString(),new UTF8Encoding(false));}
  }
  public void RecordOutcome(RepairResult result,string reading=null){
   Data.ResultState=result.CanApply?"ready":result.TextOnly?"text_only":result.Importable?"review":"assembly_failed";
   Data.ResultReason=result.Validation;Data.SavedReading=reading;Save();
  }
  public void Save(){
   string temp=Path.Combine(Folder,".repair-"+Guid.NewGuid().ToString("N").Substring(0,8)+".tmp");File.WriteAllText(temp,InAppRemediation.Json().Serialize(Data),new UTF8Encoding(false));
   if(File.Exists(PathName))File.Replace(temp,PathName,PathName+".previous");else File.Move(temp,PathName);
  }
  public string UnprocessedScope(){return String.Join("; ",Data.Passages.Skip(Data.Saved.Count).Select(p=>PdfDirectPassages.RangeLabel(p.Page,p.FirstMeasure,p.LastMeasure,p.PageMeasureCount)));}
  public string Status(bool hasReading=true,RepairResult result=null){
   string count=Data.Saved.Count+" of "+Data.Passages.Count+" passages received and saved. ";
   if(CanContinue)return "PDF repair paused. "+Explain(Data.StopReason)+"\r\n"+count+"Next: "+NextRange+". Choose Continue unfinished repair to send only unprocessed passages."+(hasReading?" Open provisional reading opens saved music.":" No combined readable score is available yet.")+" F6 opens details.";
   string state=result==null?Data.ResultState:result.CanApply?"ready":result.TextOnly?"text_only":result.Importable?"review":"assembly_failed";
   string reason=result==null?Data.ResultReason:result.Validation;
   string outcome=state=="ready"?"The combined reading is ready for musical review. Reading accuracy is not certified.":state=="text_only"?"The returned words are available as text only. No verified chords, notes, beats, or measures were recovered. Compare them with the original. ":state=="review"?"The combined reading still has missing or uncertain material. ":state=="assembly_failed"?"The combined score could not be opened. ":"The saved passages need a final combined-score check. ";
   try{var review=ReviewPassages();if(review.Count>0)outcome=review.Count+" passages need review: "+String.Join("; ",review.Select(p=>p.Range))+". Choose Repair flagged passages to retry them. ";else if(state!="ready"&&state!="text_only")outcome="Saved passages can be rechecked. ";}catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;outcome="Saved passages could not be checked: "+ex.Message+". ";}
   if(state=="assembly_failed"&&!String.IsNullOrWhiteSpace(reason))outcome="The combined score could not be opened. "+(reason.Length>220?reason.Substring(0,220)+"...":reason)+" "+outcome;
    return "All "+count+outcome+"No unprocessed passages remain. Rebuild saved reading rechecks and joins saved "+(state=="text_only"?"text":"music")+". Copy repair report copies the details. F6 opens details.";
  }
  public static string Explain(string reason){
   string value=reason??"";
    if(value.IndexOf("max_output_tokens",StringComparison.OrdinalIgnoreCase)>=0)return "The reply reached its size limit. Smaller measure groups are needed; waiting longer does not increase the reply size.";
   if(value.IndexOf("signature supplied for verification",StringComparison.OrdinalIgnoreCase)>=0)return "The secure connection failed its integrity check. The underlying cause is not established by this error; a new sign-in is not necessarily required.";
   if(value.IndexOf("ChatGptSignInRequiredException",StringComparison.OrdinalIgnoreCase)>=0)return "Your ChatGPT sign-in needs renewal. Choose Connect or reconnect ChatGPT, then explicitly continue.";
   if(value.IndexOf("HttpRequestException",StringComparison.OrdinalIgnoreCase)>=0||value.IndexOf("SocketException",StringComparison.OrdinalIgnoreCase)>=0||value.IndexOf("connection",StringComparison.OrdinalIgnoreCase)>=0)return "The connection or provider request failed.";
   if(value.IndexOf("cancel",StringComparison.OrdinalIgnoreCase)>=0||value.IndexOf("timed out",StringComparison.OrdinalIgnoreCase)>=0||value.IndexOf("Timeout",StringComparison.OrdinalIgnoreCase)>=0)return "The request was cancelled or timed out.";
   return String.IsNullOrWhiteSpace(value)?"The requested score is incomplete or needs review.":value.Length>400?value.Substring(0,400)+"; see F6 for details.":value;
  }
 }
}
