using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public sealed partial class TabSearchForm {
  private CheckBox includeUnverified;
  private readonly SemaphoreSlim verifyGate=new SemaphoreSlim(3,3);
  private readonly Dictionary<string,SongDownloadPage> checkedPages=new Dictionary<string,SongDownloadPage>(StringComparer.OrdinalIgnoreCase);
  private bool UsefulByDefault(TabLink link){return SearchSourcePolicy.CanTryImport(link.Url) && !IsKnownIncompleteSource(link.Url) && !HasFailedDownload(link.Url) && link.AccessType!="Paid" && link.AccessType!="Account required" && link.ContentType!="Lesson" && link.ContentType!="Standard notation";}
  private async Task<bool> VerifyCandidateAsync(TabLink link,CancellationToken token){

   if(!UsefulByDefault(link))return false;
   bool notation=link.ContentType=="Notation score";
   SongDownloadPage prior;
   if(checkedPages.TryGetValue(link.Url,out prior)){
    if(IsKnownIncompleteSource(prior.Url)||IsKnownIncompleteSongContent(link.Title,link.Url,prior))return false;
    link.CheckedExtension=prior.Extension??".txt";link.ImportVerified=true;return true;
   }
   bool entered=false;
   try{
    await verifyGate.WaitAsync(token);entered=true;
    using(var limit=CancellationTokenSource.CreateLinkedTokenSource(token)){
     limit.CancelAfter(TimeSpan.FromSeconds(18));
     SongDownloadPage page=await (InspectPageForTest==null
       ?SongDownloads.InspectAsync(link.Url,limit.Token)
       :InspectPageForTest(link.Url,limit.Token));
     if(formatBox.SelectedIndex!=2)page=await SongDownloads.PreferStructuredScoreAsync(page,limit.Token);
     if(IsKnownIncompleteSource(page.Url))throw new IOException("This source is marked as an excerpt or preview, not a complete song.");
     for(int hop=0;hop<2 && page.FileBytes==null && String.IsNullOrWhiteSpace(page.ChartText) && page.Links.Count>0;hop++){
      string next=page.Links[0].Url;
      if(IsKnownIncompleteSource(next))throw new IOException("This source leads to an excerpt or preview, not a complete song.");
      page=await SongDownloads.InspectAsync(next,limit.Token);
      if(IsKnownIncompleteSource(page.Url))throw new IOException("This source leads to an excerpt or preview, not a complete song.");
     }
     if(IsKnownIncompleteSongContent(link.Title,link.Url,page))throw new IOException("This source is marked as an excerpt or preview, not a complete song.");
     if(page.FileBytes!=null){string reason="";if(!await Task.Run(()=>SongImportCheck.CheckFile(page,out reason),limit.Token))throw new IOException(reason);link.ContentType=notation?"Notation score":page.Extension==".pdf" && page.Material.Contains("chord chart")?"Chord chart":"Tab";}
     else if(!String.IsNullOrWhiteSpace(page.ChartText)){string textReason="";if(!SongImportCheck.CheckFile(page,out textReason))throw new IOException(textReason);link.ContentType=page.Material.IndexOf("tab",StringComparison.OrdinalIgnoreCase)>=0?"Tab":"Chord chart";}
     else throw new IOException("No importable file or selectable tab/chord text was found. Use the source-page paste route if its browser view has readable text.");
     limit.Token.ThrowIfCancellationRequested();
     checkedPages[link.Url]=page;link.CheckedExtension=page.Extension??".txt";link.ImportVerified=true;link.TypeFromListing=false;link.AccessType="Free";link.Kind="Music content checked";link.Reading=notation
       ?"The reader checked this notation file for importable music. Select a part after opening when the score supplies several. Review PDF recognition and musical coverage against the original."
       :"The reader checked the downloaded content for an importable tab or chord chart. Full-song coverage has not been verified; seek help if sections seem missing or wrong. PDF rhythm and technique limitations still apply.";return true;
    }
   }catch(OperationCanceledException){return false;}
   catch(Exception ex){if(!token.IsCancellationRequested){failedDownloads[DownloadKey(link.Url)]=ex.Message;link.DownloadFailure=ex.Message;if(ex.Message.Contains("could not import a playable"))SearchFailureCache.Remember(DownloadKey(link.Url),ex.Message);}return false;}
   finally{if(entered)verifyGate.Release();}
  }
  private async Task<List<TabLink>> CheckCandidatesAsync(IEnumerable<TabLink> candidates,CancellationToken token){
   var list=candidates.Where(l=>!HasFailedDownload(l.Url) && UsefulByDefault(l)).OrderByDescending(l=>SongDownloads.MusicCandidatePriority(l.Url,l.Title)).Take(24).ToList();
   var checks=list.Select(async link=>new KeyValuePair<TabLink,bool>(link,await VerifyCandidateAsync(link,token))).ToArray();
   var checkedResults=await Task.WhenAll(checks);return checkedResults.Where(p=>p.Value).Select(p=>p.Key).ToList();
  }
  private void PastePageText(){
   if(downloadPending!=null)return;
   var selected=linksBox.SelectedItem as TabLink;
   if(selected!=null && IsKnownIncompleteSource(selected.Url)){statusBox.Text=Loc.T("That page is marked as an excerpt or preview. Open a complete score before pasting it as a full reading.");statusBox.Focus();return;}
   using(var paste=new PasteSongTextForm()){
    if(paste.ShowDialog(this)!=DialogResult.OK)return;
    try{
     var page=new SongDownloadPage{Url=selected==null?"Text pasted by user":selected.Url,ChartText=paste.NormalizedText,Material="User-pasted tab or chord chart"};
     DownloadedFilePath=SongDownloads.Save(page,selected==null?CurrentQuery():selected.Title,SongDownloads.LibraryFolder,true);DialogResult=DialogResult.OK;Close();
    }catch(Exception ex){statusBox.Text=Loc.T("Could not save pasted text: ")+ex.Message;}
   }
  }
 }
}
