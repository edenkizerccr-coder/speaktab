using System;using System.Collections.Generic;using System.Net;using System.Text.RegularExpressions;using System.Threading;
namespace AccessibleGuitarTabReader {
 public sealed partial class TabSearchForm {
  private static bool IsTeacherSource(TabSource source){return source!=null&&(source.Domain=="classicalguitarshed.com"||source.Domain=="sixstringfingerpicking.com");}
  private static SearchBatch FindTeacherPages(TabSource source,string artist,string song,CancellationToken token){
   var batch=new SearchBatch();var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);int checkedPages=0;
   try{
    string html=FetchListing(source.BrowseUrl,token);
    foreach(PageLink link in TeacherCatalogEntries(source,html)){
     token.ThrowIfCancellationRequested();Uri address=new Uri(link.Url);
     if(!InDomain(address.Host,source.Domain)||!seen.Add(link.Url))continue;
     if(source.Domain=="classicalguitarshed.com"?!address.AbsolutePath.StartsWith("/sm-"):!address.AbsolutePath.StartsWith("/songs/"))continue;
     string wanted=SearchWords(String.IsNullOrWhiteSpace(song)?artist:song);
     if(!ContainsWords(SearchWords(link.Title+" "+Uri.UnescapeDataString(address.AbsolutePath)),wanted))continue;
     if(checkedPages++>=8){batch.Note="Teacher catalog has more matches; narrow the title.";break;}
     string body;
     try{body=FetchListing(link.Url,token);}catch(WebException){token.ThrowIfCancellationRequested();continue;}
     Match titleMatch=Regex.Match(body,@"<title\b[^>]*>(.*?)</title>",RegexOptions.IgnoreCase|RegexOptions.Singleline);
     string title=titleMatch.Success?Plain(titleMatch.Groups[1].Value):link.Title;
     if(!MatchesRequestedSong(title,link.Url,artist,song))continue;
     // Lesson access and free file access are separate. Exclude product links,
     // navigation, images and mailing-list offers before checking the actual PDF.
     foreach(SongDownloadLink download in SongDownloads.ExtractLinks(address,body)){
      Uri file=new Uri(download.Url);
      if(!SearchSourcePolicy.CanTryImport(download.Url)||!file.AbsolutePath.EndsWith(".pdf",StringComparison.OrdinalIgnoreCase))continue;
      if(!InDomain(file.Host,source.Domain))continue;
      batch.Links.Add(new TabLink{Source=source,Title=title,Url=download.Url,Kind="Free teacher PDF linked from "+link.Url,ContentType="Type unconfirmed",AccessType="Free file listing",Reading="Teacher lesson: "+link.Url+". The linked PDF must pass the reader import check. Accuracy and complete musical coverage require comparison with the source."});
     }
    }
    batch.Note=source.Name+": "+batch.Links.Count+" free PDF candidates from "+checkedPages+" matching lesson pages; actual import checks follow. "+batch.Note;
   }catch(WebException ex){token.ThrowIfCancellationRequested();batch.Failure=source.Name+": catalog unavailable ("+ex.Status+").";}
   catch(System.IO.IOException ex){batch.Failure=source.Name+": "+ex.Message;}
   return batch;
  }
  private static List<PageLink> TeacherCatalogEntries(TabSource source,string html){
   var links=HtmlLinks(html,source.BrowseUrl);var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var link in links)seen.Add(link.Url);
   // This teacher uses empty overlay anchors beside the card image/title.
   // The URL is discovery only: fetch the lesson and verify its actual title.
   if(source.Domain=="sixstringfingerpicking.com")foreach(Match match in Regex.Matches(html,@"<a\b[^>]*\bhref=[""'](?<url>[^""']+)[""'][^>]*>",RegexOptions.IgnoreCase)){
    Uri uri;if(!System.Uri.TryCreate(new Uri(source.BrowseUrl),WebUtility.HtmlDecode(match.Groups["url"].Value),out uri)||!InDomain(uri.Host,source.Domain)||!uri.AbsolutePath.StartsWith("/songs/")||!seen.Add(uri.AbsoluteUri))continue;
    links.Add(new PageLink{Url=uri.AbsoluteUri,Title=Uri.UnescapeDataString(uri.AbsolutePath).Replace('-',' '),Html=match.Value});
   }
   return links;
  }
 }
}
