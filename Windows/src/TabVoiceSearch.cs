using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AccessibleGuitarTabReader
{
    public sealed class VoiceSongOption
    {
        public string Title, Url, Material;
        public string Coverage;
        public bool IsFullSong;
        public SongDownloadPage CheckedPage;
    }

    public sealed partial class TabSearchForm
    {
        // A spoken option is offered only after the same downloaded music passes
        // the reader's import check. No tab-site account or browser session is read.
        internal static async Task<List<VoiceSongOption>> FindVoiceOptionsAsync(
            string artist, string song, CancellationToken token)
        {
            return await FindVoiceOptionsForMaterialAsync(artist,song,"score",token).ConfigureAwait(false);
        }
        internal static async Task<List<VoiceSongOption>> FindVoiceOptionsForMaterialAsync(string artist,string song,string material,CancellationToken token)
        {
            bool preferChords=String.Equals(material,"chords",StringComparison.OrdinalIgnoreCase);
            artist = (artist ?? String.Empty).Trim();
            song = (song ?? String.Empty).Trim();
            SplitNaturalSearch(ref artist, ref song);
            if (artist.Length + song.Length == 0 || artist.Length + song.Length > 240)
                return new List<VoiceSongOption>();

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<VoiceSongOption> options = new List<VoiceSongOption>();
            // Always attempt structured-score discovery before accepting text fallbacks.
            // A valid chord sheet is useful alongside a score, not proof that no score exists.
            if(!preferChords)
            {
                using(var scoreDeadline=CancellationTokenSource.CreateLinkedTokenSource(token))
                {
                    scoreDeadline.CancelAfter(TimeSpan.FromSeconds(18));
                    CancellationToken scoreToken=scoreDeadline.Token;
                    var scoreJobs=new List<Task<SearchBatch>>();
                    TabSource gtp=Sources.First(s=>s.Domain=="gtptabs.com");
                    scoreJobs.Add(Task.Run(()=>FindCatalogPages(gtp,artist,song,scoreToken),scoreToken));
                    
                    
                    var scoreLinks=new List<TabLink>();
                    foreach(var job in scoreJobs)
                    {
                        try{foreach(TabLink link in (await job.ConfigureAwait(false)).Links)
                            if(SearchSourcePolicy.CanTryImport(link.Url)&&!IsKnownIncompleteSource(link.Url)&&MatchesRequestedSong(link.Title,link.Url,artist,song)&&seen.Add(link.Url))scoreLinks.Add(link);}
                        catch(OperationCanceledException){token.ThrowIfCancellationRequested();}
                        catch(Exception){}
                    }
                    foreach(var item in await CheckVoiceOptionsAsync(scoreLinks,token).ConfigureAwait(false))options.Add(item);
                }
            }
            if(!preferChords && options.Any(o=>SongDownloads.MusicFormatPriority(o.CheckedPage==null?null:o.CheckedPage.Extension)>=4))return RankVoiceOptions(options,preferChords);
            if(preferChords && options.Any(IsChordCompanion))return RankVoiceOptions(options,true);

            // The live teacher must share direct discovery with the F2 search;
            // an engine challenge is not evidence that a song is unavailable.
            var directJobs = new List<Task<SearchBatch>>();
            foreach (TabSource source in Sources) if (SupportsImport(source) && SupportsDirectLookup(source) && artist.Length > 0 && song.Length > 0)
            { TabSource current = source; directJobs.Add(Task.Run(() => FindDirectPages(current, artist, song, token), token)); }
            var directLinks = new List<TabLink>();
            foreach (Task<SearchBatch> job in directJobs)
            {
                try { foreach (TabLink link in (await job.ConfigureAwait(false)).Links)
                    if (MatchesRequestedSong(link.Title, link.Url, artist, song) && seen.Add(link.Url)) directLinks.Add(link); }
                catch (OperationCanceledException) { token.ThrowIfCancellationRequested(); }
                catch (Exception) { }
            }
            foreach (VoiceSongOption item in await CheckVoiceOptionsAsync(directLinks, token,preferChords).ConfigureAwait(false)) options.Add(item);
            if (options.Count > 0 && (!preferChords || options.Any(IsChordCompanion))) return RankVoiceOptions(options,preferChords);

            // Exhaust the named working catalogs; do not substitute an unreliable web-wide scrape.
            var catalogJobs=new List<Task<SearchBatch>>();
            var catalogLinks = new List<TabLink>();
            foreach(TabSource catalog in Sources)if(SupportsImport(catalog)&&IsCatalog(catalog)&&catalog.Domain!="gtptabs.com") { TabSource current=catalog;catalogJobs.Add(Task.Run(()=>FindCatalogPages(current,artist,song,token),token)); }
            foreach(TabSource teacher in TeacherSources){TabSource current=teacher;catalogJobs.Add(Task.Run(()=>FindTeacherPages(current,artist,song,token),token));}
            foreach(var lookup in catalogJobs){try{foreach(TabLink link in (await lookup.ConfigureAwait(false)).Links)if(MatchesRequestedSong(link.Title,link.Url,artist,song)&&seen.Add(link.Url))catalogLinks.Add(link);}catch(OperationCanceledException){token.ThrowIfCancellationRequested();}catch(Exception){}}
            var more = catalogLinks.Take(12).ToList();
            foreach (VoiceSongOption item in await CheckVoiceOptionsAsync(more, token,preferChords).ConfigureAwait(false))
                if (!options.Any(existing => String.Equals(existing.Url, item.Url, StringComparison.OrdinalIgnoreCase)))
                    options.Add(item);
            return RankVoiceOptions(options,preferChords);
        }

        private static bool IsChordCompanion(VoiceSongOption option)
        {
            return option.CheckedPage!=null && (option.CheckedPage.Material??"").IndexOf("chord",StringComparison.OrdinalIgnoreCase)>=0;
        }
        private static List<VoiceSongOption> RankVoiceOptions(IEnumerable<VoiceSongOption> options,bool preferChords)
        {
            return options.OrderByDescending(o=>preferChords && IsChordCompanion(o)?10:SongDownloads.MusicFormatPriority(o.CheckedPage==null?null:o.CheckedPage.Extension)).Take(5).ToList();
        }
        private static async Task<List<VoiceSongOption>> CheckVoiceOptionsAsync(
            IEnumerable<TabLink> candidates, CancellationToken token,bool preferChords=false)
        {
            Task<VoiceSongOption>[] checks = candidates.OrderByDescending(link=>preferChords && link.ContentType=="Chord chart"?100:SongDownloads.MusicCandidatePriority(link.Url,link.Title)).Take(12)
                .Select(link => InspectVoiceOptionAsync(link, token,preferChords)).ToArray();
            VoiceSongOption[] checkedOptions = await Task.WhenAll(checks).ConfigureAwait(false);
            return RankVoiceOptions(checkedOptions.Where(option => option != null),preferChords);
        }

        private static async Task<VoiceSongOption> InspectVoiceOptionAsync(TabLink link, CancellationToken token,bool preferChords=false)
        {
            if (IsKnownIncompleteSource(link.Url)) return null;
            try
            {
                using (var deadline = CancellationTokenSource.CreateLinkedTokenSource(token))
                {
                    deadline.CancelAfter(TimeSpan.FromSeconds(18));
                    SongDownloadPage page = await SongDownloads.InspectAsync(link.Url, deadline.Token).ConfigureAwait(false);
                    if(!preferChords)page=await SongDownloads.PreferStructuredScoreAsync(page,deadline.Token).ConfigureAwait(false);
                    if (IsKnownIncompleteSource(page.Url)) return null;
                    for (int hop = 0; hop < 2 && page.FileBytes == null &&
                         String.IsNullOrWhiteSpace(page.ChartText) && page.Links.Count > 0; hop++)
                    {
                        string next = page.Links[0].Url;
                        if (!SearchSourcePolicy.CanTryImport(next) || IsKnownIncompleteSource(next)) return null;
                        page = await SongDownloads.InspectAsync(next, deadline.Token).ConfigureAwait(false);
                        if (IsKnownIncompleteSource(page.Url)) return null;
                    }
                    if (IsKnownIncompleteSongContent(link.Title, link.Url, page)) return null;
                    string reason = null;
                    bool importable = await Task.Run(() => SongImportCheck.CheckFile(page, out reason),
                        deadline.Token).ConfigureAwait(false);
                    if (!importable) return null;
                    deadline.Token.ThrowIfCancellationRequested();
                    string title = Regex.Replace(link.Title ?? "Music arrangement", @"\s+", " ").Trim();
                    if (title.Length == 0) title = "Music arrangement";
                    return new VoiceSongOption {
                        Title = title.Substring(0, Math.Min(140, title.Length)),
                        Url = link.Url,
                        Material = SongDownloads.MusicFormatLabel(page.Extension??".txt")+"; "+(page.Material ?? link.ContentType),
                        Coverage = "This public page passed import, but full-song coverage has not been verified against the original.",
                        IsFullSong = false,
                        CheckedPage = page
                    };
                }
            }
            catch (OperationCanceledException) { token.ThrowIfCancellationRequested(); return null; }
            catch (IOException) { return null; }
            catch (Exception) { return null; }
        }
    }
}
