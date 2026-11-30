using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
namespace AccessibleGuitarTabReader {
 public sealed partial class TabSearchForm {
  private readonly ChatGptPlanClient connectedPlan;
  private readonly string preferredSearchModel;
  private int automaticAiGeneration=-1;
  private async Task SearchAutomaticallyWithAiAsync(int generation,string query,int format,CancellationToken token){
   if(IsDisposed||generation!=searchGeneration||automaticAiGeneration==generation||linksBox.Items.Count>0||!connectedPlan.IsConnected)return;
   automaticAiGeneration=generation;
   statusBox.Text=Loc.T("Normal search found no usable result. Searching with your connected AI automatically, then checking the actual music…");
   try{
    using(var timeout=CancellationTokenSource.CreateLinkedTokenSource(token)){
     timeout.CancelAfter(TimeSpan.FromMinutes(3));
     var models=await connectedPlan.ListModelsAsync(timeout.Token);if(models.Count==0)throw new InvalidOperationException("No models are available for the saved connection.");
     string chosen=models[0].Slug;foreach(var item in models)if(item.Slug==preferredSearchModel)chosen=item.Slug;
     var sourceFilter=sourceBox.SelectedItem as TabSource;
     string prompt="Find playable guitar music for: "+query+". Requested material: "+formatBox.Text+". Find public score files or selectable notation, including other publishers when needed. "+(sourceFilter==null?"":"Only return sources on "+sourceFilter.Domain+". ");
     string response=await connectedPlan.SearchSongsAsync(chosen,prompt,timeout.Token);if(IsDisposed||generation!=searchGeneration)return;
     var candidates=new List<TabLink>();foreach(var hit in SongSearchAi.Parse(response)){
      if(!SearchSourcePolicy.CanTryImport(hit.Url)||IsKnownIncompleteSource(hit.Url)||HasFailedDownload(hit.Url)||!MatchesFormat(hit.Material,format)||
         !MatchesRequestedSong(hit.Title,hit.Url,artistBox.Text.Trim(),songBox.Text.Trim()))continue;
      string host=new Uri(hit.Url).Host;if(sourceFilter!=null&&!InDomain(host,sourceFilter.Domain))continue;
      candidates.Add(new TabLink{Source=new TabSource(host,host,hit.Url,null,"Automatic AI source discovery.","Actual source content must pass the reader importer.",false),Title=String.IsNullOrWhiteSpace(hit.Title)?host:hit.Title,Url=hit.Url,Kind="Automatic AI search",ContentType=hit.Material,AccessType=hit.AccessType??"Access unconfirmed",Access=hit.Access,TypeFromListing=true});
     }
     statusBox.Text=Loc.T("AI found ")+candidates.Count+Loc.T(" candidate pages. Checking actual music before listing them…");
     var passed=await CheckCandidatesAsync(candidates,timeout.Token);if(IsDisposed||generation!=searchGeneration)return;
     foreach(var link in passed)if(MatchesFormat(link.ContentType,format)&&AddResult(link))foundCount++;
     hiddenCount+=candidates.Count-passed.Count;if(linksBox.Items.Count>0)linksBox.SelectedIndex=0;
     searchNotes.Add("Automatic AI fallback completed: "+passed.Count+" candidates passed import checks.");UpdateSearchStatus();
    }
   }catch(OperationCanceledException){if(!IsDisposed&&generation==searchGeneration){statusBox.Text=Loc.T("Search ended before an importable result was confirmed. No music was saved; this does not mean the song is unavailable.");}}
   catch(Exception ex){if(!IsDisposed&&generation==searchGeneration)statusBox.Text=Loc.T("Normal search found no usable result and automatic AI search could not complete: ")+ex.Message+Loc.T(" No music was saved. Try another query or reconnect ChatGPT if needed.");}
  }
 }
}
