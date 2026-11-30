using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed partial class TabSearchForm
    {
        private CancellationTokenSource searchPending;
        private readonly List<string> searchNotes = new List<string>();
        private bool searchDeadlineNoted;
        private static readonly Regex IncompletePageLabel = new Regex(
            @"(?<!\p{L})(?:excerpt|preview)(?!\p{L})", RegexOptions.IgnoreCase);

        // These sources have produced files or selectable charts through this reader.
        // A successful sample does not certify every arrangement on that site.
        private static bool SupportsImport(TabSource source)
        {
            return source!=null && ";gtptabs.com;guitartabsexplorer.com;musicnoteslib.com;gotabs.com;chordlines.com;tabfan.com;classicalguitarshed.com;sixstringfingerpicking.com;".Contains(";"+source.Domain+";");
        }

        private static bool IsCatalog(TabSource source)
        { return source.Domain == "gtptabs.com" || source.Domain == "guitartabsexplorer.com" || source.Domain == "musicnoteslib.com" || source.Domain == "musicnotes.com"; }

        private void StopSiteSearch()
        {
            if (searchPending != null) { searchPending.Cancel(); searchPending.Dispose(); searchPending = null; }
        }

        private void StartSiteSearch(string engine)
        {
            if (downloadPending != null) { Loc.SetText(statusBox, Loc.T("Finish or cancel the current download before searching again.")); return; }
            string artist = artistBox.Text.Trim(), song = songBox.Text.Trim();
            SplitNaturalSearch(ref artist, ref song);
            string query = (artist + " " + song).Trim();
            if (query.Length == 0) { Loc.SetText(statusBox, Loc.T("Enter an artist, a song title, or both.")); artistBox.Focus(); return; }
            StopSiteSearch();
            TabSource oneSource = sourceBox.SelectedItem as TabSource;
            if(oneSource==null && !allMusicMode){Loc.SetText(statusBox,Loc.T("Choose a named source first."));return;}
            if (IsBrowserOnly(oneSource))
            {
                searchGeneration++;
                searchesRemaining = foundCount = savedCount = failedCount = hiddenCount = 0;
                searchNotes.Clear(); resultUrls.Clear(); linksBox.Items.Clear();
                OnLinkSelected(this, EventArgs.Empty);
                string address=SearchUrl(oneSource,query,formatBox.SelectedIndex);
                if(oneSource.Domain=="ultimate-guitar.com")OpenUltimateGuitarDownload(address);
                else if(OpenBrowser(address,oneSource.Name+Loc.T(" download route")))statusBox.Text+="\r\n"+SourceDownloadHelp(oneSource);
                statusBox.Focus();
                return;
            }
            searchPending = new CancellationTokenSource();
            // A public catalog can span many pages. End this search promptly
            // so keyboard users are not left waiting on a silent source.
            searchPending.CancelAfter(TimeSpan.FromSeconds(allMusicMode && oneSource==null ? 45 : 30));
            CancellationToken token = searchPending.Token;
            int generation = ++searchGeneration, format = formatBox.SelectedIndex;
            searchesRemaining = foundCount = savedCount = failedCount = hiddenCount = 0;
            searchDeadlineNoted = false;
            searchNotes.Clear(); resultUrls.Clear(); linksBox.Items.Clear(); OnLinkSelected(this, EventArgs.Empty);
            AddImmediateNavigationResults(artist, song, oneSource);
            if(allMusicMode && oneSource==null)AddNotationWebsiteResults(artist,song);
            var jobs = new List<Func<SearchBatch>>();
            foreach (TabSource direct in Sources)
                if (SupportsDirectLookup(direct) && (oneSource == null || oneSource == direct) && artist.Length > 0 && song.Length > 0)
                {
                    TabSource current = direct;
                    jobs.Add(delegate { return FindDirectPages(current, artist, song, token); });
                }
            
            foreach (TabSource source in Sources)
                if (IsCatalog(source) && (oneSource == null ? SupportsImport(source) : oneSource == source))
                {
                    TabSource current = source;
                    jobs.Add(delegate {
                        SearchBatch catalog = FindCatalogPages(current, artist, song, token);
                        return catalog;
                    });
                }
            if(IsTeacherSource(oneSource))jobs.Add(delegate{return FindTeacherPages(oneSource,artist,song,token);});
            if(allMusicMode && oneSource==null && format==3)
                foreach(int collection in new[]{1,2}){
                    int current=collection;
                    jobs.Add(delegate{return FindOpenScorePages(current,artist,song,token);});
                }
            searchesRemaining = jobs.Count;
            UpdateSearchStatus();
            if (linksBox.Items.Count > 0) linksBox.SelectedIndex = 0;
            if(allMusicMode && oneSource==null)statusBox.Focus();
            else linksBox.Focus();
            foreach (Func<SearchBatch> work in jobs)
            {
                Func<SearchBatch> current = work;
                Task<SearchBatch>.Factory.StartNew(current, token).ContinueWith(delegate(Task<SearchBatch> completed)
                {
                    if (IsDisposed || !IsHandleCreated) return;
                    try { BeginInvoke((MethodInvoker)(async delegate
                    {
                        if (IsDisposed || generation != searchGeneration) return;
                        if (completed.Status == TaskStatus.RanToCompletion)
                        {
                            SearchBatch batch = completed.Result;
                            if (!String.IsNullOrEmpty(batch.Failure)) { failedCount++; searchNotes.Add(Loc.T(batch.Failure)); }
                            if (!String.IsNullOrEmpty(batch.Note)) searchNotes.Add(Loc.T(batch.Note));
                            var relevant = new List<TabLink>();
                            foreach (TabLink link in batch.Links)
                                if (!IsKnownIncompleteSource(link.Url) &&
                                    (link.ContentType=="Notation score" || MatchesRequestedSong(link.Title, link.Url, artist, song))) relevant.Add(link);
                            List<TabLink> checkedLinks;
                            try { checkedLinks = await CheckCandidatesAsync(relevant, token); }
                            catch (OperationCanceledException) { checkedLinks = new List<TabLink>(); }
                            catch (Exception) { checkedLinks = new List<TabLink>(); failedCount++; searchNotes.Add(Loc.T("Candidate check could not complete; try another source.")); }
                            if(IsDisposed || generation!=searchGeneration)return;hiddenCount+=batch.Links.Count-checkedLinks.Count;
                            foreach (TabLink link in checkedLinks)
                            {
                                if (!MatchesFormat(link.ContentType, format)) { hiddenCount++; continue; }
                                if (AddResult(link)){
                                    foundCount++;
                                    if(foundCount==1 && linksBox.SelectedItem is TabLink && ((TabLink)linksBox.SelectedItem).BrowserOnly)
                                        linksBox.SelectedItem=link;
                                }
                            }
                        }
                        else if (completed.IsCanceled && !searchDeadlineNoted)
                        {
                            searchDeadlineNoted = true;
                            searchNotes.Add(Loc.T("Public lookup stopped after ")+(allMusicMode?"45":"30")+Loc.T(" seconds. Browser search and any already found results remain available."));
                        }
                        else if (!completed.IsCanceled) { failedCount++; searchNotes.Add(Loc.T("A lookup could not complete. Try another search button.")); }
                        searchesRemaining--;
                        if (linksBox.SelectedIndex < 0 && linksBox.Items.Count > 0) linksBox.SelectedIndex = 0;
                        UpdateSearchStatus();
                        // Guided search with AI is an explicit button. A silent
                        // three-minute AI fallback made an empty search appear stuck.
                    })); } catch (InvalidOperationException) { }
                });
            }
        }

        private void AddNotationWebsiteResults(string artist,string title)
        {
            string label=(artist+" "+title).Trim();
            foreach(int index in new[]{0,3,6}){
                string name=index==0?"MuseScore":index==3?"IMSLP":"CPDL ChoralWiki";
                string address=ScoreLookupCatalog.SearchUrl(index,artist,title,"Any instrument");
                linksBox.Items.Add(new TabLink{
                    Source=new TabSource(name,new Uri(address).Host,address,null,
                        "Search this notation website for its current scores and parts.",
                        "Choose a permitted MusicXML, MuseScore or PDF download on the website, then open the saved file in SpeakTab.",false),
                    Title=label+" on "+name,Url=address,Kind="Notation website search",
                    ContentType="Search page",AccessType="Browser only",BrowserOnly=true,
                    Reading="This is a website search for notation, not a checked music file. Enter opens the website; no score is saved."
                });
            }
        }

        private SearchBatch FindOpenScorePages(int collection,string artist,string title,CancellationToken token)
        {
            var batch=new SearchBatch();
            string name=collection==1?"OpenScore songs":"OpenScore string quartets";
            try{
                string html=(OpenScoreCatalogueForTest==null
                    ?ScoreLookupCatalog.FetchAsync(collection,token)
                    :OpenScoreCatalogueForTest(collection,token)).GetAwaiter().GetResult();
                var matches=ScoreLookupCatalog.Parse(html,collection)
                    .Where(score=>ScoreLookupCatalog.Matches(score,artist,title)).Take(8).ToArray();
                var source=new TabSource(name,"raw.githubusercontent.com",
                    ScoreLookupCatalog.CollectionUrl(collection),null,
                    "OpenScore supplies downloadable notation files for this collection.",
                    "The selected file is checked before it appears as Checked music.",false);
                foreach(var score in matches){
                    var file=score.Files.FirstOrDefault();
                    if(file==null)continue;
                    batch.Links.Add(new TabLink{
                        Source=source,Title=score.Composer+" — "+score.Title,Url=file.Url,
                        Kind="OpenScore notation file",ContentType="Notation score",
                        AccessType="Public catalogue file",Access="Public file listing",
                        Reading=Loc.T("The catalogue lists ")+file.Name+Loc.T(". SpeakTab checks the file before offering it as music.")
                    });
                }
                batch.Note=matches.Length==0
                    ? "No matching "+name+" entries. This collection is not a complete notation library."
                    : name+": "+matches.Length+" matching catalogue entries found; checking their files.";
            }catch(OperationCanceledException){throw;}
            catch(Exception e){batch.Failure=name+" lookup could not finish: "+e.GetBaseException().Message;}
            return batch;
        }

        private void AddImmediateNavigationResults(string artist, string song, TabSource selected)
        {
            // Public searches must never manufacture a selected browser result.
            // Browser navigation is available only through an explicit choice.
            if (!IsBrowserOnly(selected)) return;
            string query = (artist + " " + song).Trim();
            TabSource source = selected ?? Source("Ultimate Guitar");
            string requested = song.Length > 0 ? song + (artist.Length > 0 ? " by " + artist : "") : artist;
            bool directUltimate = selected == null;
            linksBox.Items.Add(new TabLink {
                Source = source,
                Title = directUltimate
                    ? requested + " on Ultimate Guitar"
                    : "Google site search for " + requested + " on " + source.Name,
                Url = SearchUrl(source, query, formatBox.SelectedIndex),
                Kind = "Browser search", ContentType = "Search page",
                AccessType = "Browser only", BrowserOnly = true,
                Reading = directUltimate
                    ? Loc.T("Search Ultimate Guitar with your own membership. This row is a browser search, not a downloadable score. If the site offers a supported file, download it there and use Open downloaded file.")
                    : Loc.T("This opens a Google search restricted to ") + source.Name + Loc.T(". It is a route to inspect that site's pages, not a verified music file. Import-checked results appear separately when available.")
            });
        }

        private static bool SupportsDirectLookup(TabSource source)
        { return source.Domain == "guitartabsexplorer.com" || source.Domain == "chordlines.com" || source.Domain == "gotabs.com" || source.Domain == "tabfan.com"; }

        private static IEnumerable<string> DirectSongAddresses(TabSource source, string artist, string song)
        {
            string name = SearchWords(artist).Replace(' ', '-'), title = SearchWords(song).Replace(' ', '-');
            if (name.Length == 0 || title.Length == 0) yield break;
            var names = new List<string> { name };
            string[] words = SearchWords(artist).Split(' ');
            if (source.Domain == "guitartabsexplorer.com" && words.Length > 1)
            {
                string reversed = words[words.Length - 1] + "-" + String.Join("-", words, 0, words.Length - 1);
                if (reversed != name) names.Add(reversed);
            }
            foreach (string part in names)
            {
                string root = "https://www." + source.Domain + "/" + part + "/" + title;
                if (source.Domain == "chordlines.com") yield return root;
                else { yield return root + "-chords"; yield return root + "-tab"; }
            }
        }

        private static SearchBatch FindDirectPages(TabSource source, string artist, string song, CancellationToken token)
        {
            var batch = new SearchBatch();
            if (source.Domain == "tabfan.com")
            {
                string catalog = "https://www.tabfan.com/en/" + SearchWords(artist).Replace(' ', '-');
                try
                {
                    string html = FetchListing(catalog, token);
                    var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (PageLink link in HtmlLinks(html, catalog))
                        if (InDomain(new Uri(link.Url).Host, source.Domain) &&
                            MatchesRequestedSong(link.Title, link.Url, artist, song) && seen.Add(link.Url))
                            batch.Links.Add(new TabLink { Source = source, Title = artist + " — " + song,
                                Url = link.Url, Kind = "Direct artist catalog", ContentType = "Type unconfirmed",
                                AccessType = "Public chart page", Access = "Actual music is checked before listing.", Reading = source.ReadingExplanation });
                }
                catch (WebException) { token.ThrowIfCancellationRequested(); }
                catch (IOException) { token.ThrowIfCancellationRequested(); }
                batch.Note = source.Name + ": direct artist catalog returned " + batch.Links.Count + " matching pages; import checks follow.";
                return batch;
            }
            foreach (string url in DirectSongAddresses(source, artist, song))
            {
                token.ThrowIfCancellationRequested();
                try
                {
                    string html = FetchListing(url, token);
                    Match heading = Regex.Match(html, @"<title\b[^>]*>(.*?)</title>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
                    string actualTitle = heading.Success ? Plain(heading.Groups[1].Value) : "";
                    // A guessed address is only discovery. The returned title must
                    // identify the request, then actual music must pass import.
                    if (!ContainsWords(SearchWords(actualTitle), SearchWords(song)) || !MatchesQuery(actualTitle, artist)) continue;
                    batch.Links.Add(new TabLink { Source = source, Title = actualTitle, Url = url,
                        Kind = "Direct source lookup", ContentType = ClassifyListing(actualTitle, url), TypeFromListing = true,
                        AccessType = "Public chart page", Access = "Actual music is checked before listing.", Reading = source.ReadingExplanation });
                }
                catch (WebException) { token.ThrowIfCancellationRequested(); }
                catch (IOException) { token.ThrowIfCancellationRequested(); }
            }
            batch.Note = source.Name + ": direct song lookup returned " + batch.Links.Count + " candidate pages; import checks follow.";
            return batch;
        }

        private sealed class PageLink
        {
            public string Url, Title, Html;
        }

        // A page explicitly marked as an excerpt or preview is not offered as
        // a complete import. Other pages still need the normal content check.
        internal static bool IsKnownIncompleteSource(string url)
        {
            Uri address;
            if (!Uri.TryCreate(url, UriKind.Absolute, out address)) return false;
            return IncompletePageLabel.IsMatch(Uri.UnescapeDataString(address.AbsolutePath));
        }

        // A short measure count alone cannot prove that an arrangement is
        // incomplete because repeated sections can cover a full song.
        internal static bool IsKnownIncompleteSongContent(string title, string url, SongDownloadPage page)
        {
            return page != null &&
                (IsKnownIncompleteSource(url) || IsKnownIncompleteSource(page.Url) ||
                 IncompletePageLabel.IsMatch(title ?? String.Empty) ||
                 IncompletePageLabel.IsMatch(page.Material ?? String.Empty));
        }

        // Keep the artist and song in their own URL/title roles so a result
        // containing both words in an unrelated title is not promoted.
        internal static bool MatchesRequestedSong(string title, string url, string artist, string song)
        {
            SplitNaturalSearch(ref artist, ref song);
            string wantedArtist = SearchWords(artist), wantedSong = SearchWords(song);
            if (wantedArtist.Length == 0 && wantedSong.Length == 0) return false;
            Uri address;
            if (Uri.TryCreate(url, UriKind.Absolute, out address))
            {
                string[] path = Uri.UnescapeDataString(address.AbsolutePath)
                    .Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
                string routeArtist = null, routeSong = null;
                if ((InDomain(address.Host, "guitartabsexplorer.com") ||
                     InDomain(address.Host, "gotabs.com") ||
                     InDomain(address.Host, "cifraclub.com") ||
                     InDomain(address.Host, "chordlines.com")) && path.Length >= 2)
                { routeArtist = path[0]; routeSong = path[1]; }
                else if (InDomain(address.Host, "tabfan.com") && path.Length >= 3)
                { routeArtist = path[1]; routeSong = path[2]; }
                else if ((InDomain(address.Host, "guitartabs.cc") ||
                          InDomain(address.Host, "gtptabs.com") ||
                          InDomain(address.Host, "911tabs.com")) && path.Length >= 4)
                { routeArtist = path[2]; routeSong = path[3]; }
                else if (InDomain(address.Host, "musicnoteslib.com") && path.Length >= 2)
                {
                    // This catalog combines artist, title and a numeric ID in
                    // the final slug, for example Artist-Title-123456.html.
                    string stem = SearchWords(Regex.Replace(path[path.Length - 1], @"-\d+\.[^.]+$", ""));
                    if (wantedArtist.Length == 0)
                        return StartsWithWords(SearchWords(title), wantedSong);
                    if (!StartsWithWords(stem, wantedArtist)) return false;
                    return wantedSong.Length == 0 ||
                        SongNameMatches(stem.Substring(wantedArtist.Length).Trim(), wantedSong);
                }
                if (routeArtist != null)
                    return (wantedArtist.Length == 0 || ArtistNameMatches(routeArtist, wantedArtist)) &&
                        (wantedSong.Length == 0 || SongNameMatches(routeSong, wantedSong));
            }
            string words = SearchWords(title);
            if(address!=null && (InDomain(address.Host,"classicalguitarshed.com")||InDomain(address.Host,"sixstringfingerpicking.com")))
                return (wantedArtist.Length==0||ContainsWords(words,wantedArtist)) && (wantedSong.Length==0||ContainsWords(words,wantedSong));
            if (wantedArtist.Length == 0) return ContainsWords(words, wantedSong);
            if (wantedSong.Length == 0) return ContainsWords(words, wantedArtist);
            if (StartsWithWords(words, wantedArtist + " " + wantedSong)) return true;
            if (Regex.IsMatch(words, "^" + Regex.Escape(wantedSong) +
                @" (?:guitar )?(?:tab|tabs|chords|chord chart) (?:by )?" +
                Regex.Escape(wantedArtist) + @"(?: |$)")) return true;
            if (StartsWithWords(words, wantedSong + " by " + wantedArtist)) return true;
            foreach (string part in Regex.Split(title ?? "", @"\s*[-–—|:]\s*"))
            {
                string piece = SearchWords(part);
                if (piece == wantedArtist && ContainsWords(words, wantedSong)) return true;
                if (SongNameMatches(piece, wantedSong) && ContainsWords(words, wantedArtist)) return true;
            }
            return false;
        }

        private static void SplitNaturalSearch(ref string artist, ref string song)
        {
            if (!String.IsNullOrWhiteSpace(artist) && !String.IsNullOrWhiteSpace(song)) return;
            string entered = String.IsNullOrWhiteSpace(artist) ? song : artist;
            Match natural = Regex.Match(entered ?? "", @"^\s*(?<song>.+?)\s+by\s+(?<artist>.+?)\s*$",
                RegexOptions.IgnoreCase);
            if (!natural.Success) return;
            song = natural.Groups["song"].Value.Trim();
            artist = natural.Groups["artist"].Value.Trim();
        }

        private static string SearchWords(string value)
        {
            var folded=new StringBuilder();
            foreach(char c in (value??"").Normalize(NormalizationForm.FormD))if(System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)!=System.Globalization.UnicodeCategory.NonSpacingMark)folded.Append(c);
            return Regex.Replace(folded.ToString().ToLowerInvariant(), @"[^\p{L}\p{N}]+", " ").Trim();
        }

        private static bool StartsWithWords(string value, string prefix)
        {
            return value == prefix || value.StartsWith(prefix + " ", StringComparison.Ordinal);
        }

        private static bool ArtistNameMatches(string candidate, string requested)
        {
            string[] actual = SearchWords(candidate).Split(' '), wanted = SearchWords(requested).Split(' ');
            if (actual.Length != wanted.Length) return false;
            Array.Sort(actual, StringComparer.Ordinal); Array.Sort(wanted, StringComparer.Ordinal);
            int approximate = 0;
            for (int i = 0; i < wanted.Length; i++)
                if (actual[i] != wanted[i])
                {
                    // One long artist word may have a small typing error, but
                    // another artist word must match exactly. Song matching is exact.
                    if (wanted.Length < 2 || wanted[i].Length < 8 || actual[i].Length < 8 ||
                        WordDistance(actual[i], wanted[i]) > 2 || ++approximate > 1) return false;
                }
            return true;
        }

        private static int WordDistance(string a, string b)
        {
            int[] row = new int[b.Length + 1]; for (int j = 0; j <= b.Length; j++) row[j] = j;
            for (int i = 1; i <= a.Length; i++)
            {
                int diagonal = row[0]; row[0] = i;
                for (int j = 1; j <= b.Length; j++)
                { int old = row[j]; row[j] = Math.Min(Math.Min(row[j] + 1, row[j - 1] + 1), diagonal + (a[i - 1] == b[j - 1] ? 0 : 1)); diagonal = old; }
            }
            return row[b.Length];
        }

        private static bool ContainsWords(string value, string phrase)
        {
            return phrase.Length > 0 && (value == phrase ||
                value.StartsWith(phrase + " ", StringComparison.Ordinal) ||
                value.EndsWith(" " + phrase, StringComparison.Ordinal) ||
                value.Contains(" " + phrase + " "));
        }

        private static bool SongNameMatches(string candidate, string wanted)
        {
            if (wanted.Length == 0) return true;
            string name = SearchWords(Regex.Replace(candidate ?? "", @"\.[^.]+$", ""));
            name = Regex.Replace(name, @"(?: (?:tab|tabs|chords|chord|crd|guitar|version|ver|v\d+|\d+))+$", "");
            if (name == wanted) return true;
            foreach (string arrangement in new string[] { "acoustic", "live", "fingerstyle", "intro", "solo" })
                if (name == wanted + " " + arrangement) return true;
            return false;
        }

        private static string Plain(string html)
        { return Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]*>", " ")), @"\s+", " ").Trim(); }

        private static List<PageLink> HtmlLinks(string html, string baseUrl)
        {
            var links = new List<PageLink>();
            foreach (Match a in Regex.Matches(html, @"<a\b[^>]*\bhref\s*=\s*[""'](?<url>[^""']+)[""'][^>]*>(?<body>.*?)</a>", RegexOptions.IgnoreCase | RegexOptions.Singleline))
            {
                Uri uri;
                if (!Uri.TryCreate(new Uri(baseUrl), WebUtility.HtmlDecode(a.Groups["url"].Value), out uri) || uri.Scheme != "https" || !String.IsNullOrEmpty(uri.UserInfo)) continue;
                string title = Plain(a.Groups["body"].Value);
                if (title.Length == 0) { var alt=Regex.Match(a.Groups["body"].Value,@"\balt=[""''](?<text>[^""'']+)[""'']",RegexOptions.IgnoreCase);if(alt.Success)title=WebUtility.HtmlDecode(alt.Groups["text"].Value); }
                if (title.Length == 0) continue;
                links.Add(new PageLink { Url = uri.AbsoluteUri, Title = title, Html = a.Value });
            }
            return links;
        }

        private static string FetchListing(string url, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Timeout = request.ReadWriteTimeout = 12000;
            request.MaximumAutomaticRedirections = 5;
            request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AccessibleGuitarTabReader/9.3.0";
            using (token.Register(delegate { request.Abort(); }))
            using (WebResponse response = request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8, true))
            {
                char[] buffer = new char[8192]; var text = new StringBuilder(); int count;
                while ((count = reader.Read(buffer, 0, buffer.Length)) > 0)
                { token.ThrowIfCancellationRequested(); text.Append(buffer, 0, count); if (text.Length > 2000000) throw new IOException("The listing was too large."); }
                return text.ToString();
            }
        }

        private static SearchBatch FindCatalogPages(TabSource source, string artist, string song, CancellationToken token)
        {
            if (source.Domain == "musicnoteslib.com" || source.Domain == "musicnotes.com")
                return FindNotationCatalog(source, (artist + " " + song).Trim(), token);
            var batch = new SearchBatch();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string query = (artist + " " + song).Trim();
            string lookup = artist.Length > 0 ? artist : song;
            string initial = source.Domain == "gtptabs.com" ?
                "https://gtptabs.com/search/go.html?SearchForm%5BsearchString%5D=" + Uri.EscapeDataString(lookup) + "&SearchForm%5BsearchIn%5D=artist" :
                "https://www.guitartabsexplorer.com/search?search=" + Uri.EscapeDataString(lookup);
            var queue = new Queue<string>(); queue.Enqueue(initial);
            int read = 0;
            try
            {
                while (queue.Count > 0 && read < 24)
                {
                    string url = queue.Dequeue(); if (!seen.Add(url)) continue;
                    token.ThrowIfCancellationRequested();
                    string html = FetchListing(url, token); read++;
                    if (Regex.IsMatch(html, @"anomaly-modal|cf-chl-|verify you are human", RegexOptions.IgnoreCase)) throw new IOException("The site requires a browser check.");
                    AddCatalogLinks(batch, source, html, url, query);
                    foreach (PageLink link in HtmlLinks(html, url))
                    {
                        Uri uri = new Uri(link.Url); if (!InDomain(uri.Host, source.Domain)) continue;
                        bool artistLink = source.Domain == "gtptabs.com" ? Regex.IsMatch(uri.AbsolutePath, @"^/tabs/\d+/[^/]+\.html$") :
                            Regex.IsMatch(uri.AbsolutePath, @"^/[^/]{2,}/1/$");
                        bool paging = source.Domain == "guitartabsexplorer.com" &&
                            Regex.IsMatch(new Uri(url).AbsolutePath, @"^/[^/]+/\d+/$") &&
                            Regex.IsMatch(uri.AbsolutePath, "^/" + Regex.Escape(new Uri(url).AbsolutePath.Split('/')[1]) + @"/\d+/$");
                        bool gtpPaging = source.Domain == "gtptabs.com" && uri.AbsolutePath == new Uri(url).AbsolutePath &&
                            Regex.IsMatch(uri.Query, @"(?:page|_page)=\d+", RegexOptions.IgnoreCase);
                        if ((artistLink && MatchesQuery(link.Title + " " + Uri.UnescapeDataString(uri.AbsolutePath), lookup)) || paging || gtpPaging)
                            if (!seen.Contains(link.Url) && !queue.Contains(link.Url)) queue.Enqueue(link.Url);
                    }
                    // A song-only query needs the site's tab search as well as artist matches.
                    if (url == initial && source.Domain == "gtptabs.com")
                    {
                        if (artist.Length == 0) queue.Enqueue(initial.Replace("searchIn%5D=artist", "searchIn%5D=tab"));
                        else if (queue.Count == 0)
                        {
                            string[] words = Regex.Split(artist.Trim(), @"\s+");
                            if (words.Length > 1) queue.Enqueue("https://gtptabs.com/search/go.html?SearchForm%5BsearchString%5D=" + Uri.EscapeDataString(words[words.Length - 1]) + "&SearchForm%5BsearchIn%5D=artist");
                        }
                    }
                    if (url == initial && source.Domain == "guitartabsexplorer.com" && artist.IndexOf(' ') > 0 && queue.Count == 0)
                        queue.Enqueue("https://www.guitartabsexplorer.com/search?search=" + Uri.EscapeDataString(artist.Split(' ')[0]));
                }
                if (queue.Count > 0) batch.Failure = source.Name + ": large catalog only partly searched; add a song title to narrow it.";
                batch.Note = source.Name + ": " + batch.Links.Count + " matching arrangements from " + read + " catalog/search pages.";
            }
            catch (WebException ex) { token.ThrowIfCancellationRequested(); batch.Failure = source.Name + ": catalog unavailable (" + ex.Status + ")."; }
            catch (IOException ex) { batch.Failure = source.Name + ": " + ex.Message; }
            return batch;
        }

        private static SearchBatch FindNotationCatalog(TabSource source, string query, CancellationToken token)
        {
            bool paid = source.Domain == "musicnotes.com";
            string initial = paid ? "https://www.musicnotes.com/search/go?w=" + Uri.EscapeDataString(query) :
                "https://musicnoteslib.com/search.html?text=" + Uri.EscapeDataString(query);
            var batch = new SearchBatch(); var queue = new Queue<string>(); queue.Enqueue(initial);
            var visited = new HashSet<string>(); var results = new HashSet<string>(); int read = 0;
            try
            {
                while (queue.Count > 0 && read < 24)
                {
                    string url = queue.Dequeue(); if (!visited.Add(url)) continue;
                    string html = FetchListing(url, token); read++;
                    // Preserve the type from its own row, not the site's generic "tabs" heading.
                    foreach (Match row in Regex.Matches(html, paid ? @"<a\b[^>]*href=[""'][^""']*/sheetmusic/[^""']*MN\d+[^""']*[""'][^>]*>.*?</a>" : @"<tr\b[^>]*>.*?</tr>", RegexOptions.Singleline | RegexOptions.IgnoreCase))
                    {
                        foreach (PageLink link in HtmlLinks(row.Value, url))
                        {
                            Uri uri = new Uri(link.Url);
                            if (!InDomain(uri.Host, source.Domain) || !MatchesQuery(link.Title + " " + Uri.UnescapeDataString(link.Url), query)) continue;
                            if (paid ? !Regex.IsMatch(uri.AbsolutePath, @"/MN\d+$") : !Regex.IsMatch(uri.AbsolutePath, @"^/(?:artist|tabs)/[^/]+-\d+\.html$")) continue;
                            if (!paid && Regex.IsMatch(Plain(row.Value), @"\b(?:bass|drum|power tabs)\b", RegexOptions.IgnoreCase)) continue;
                            // Musicnoteslib's /artist/ aliases point to the same arrangement as /tabs/.
                            string canonical = paid ? link.Url : link.Url.Replace("/artist/", "/tabs/");
                            if (!results.Add(canonical)) continue;
                            string rowText = Plain(row.Value);
                            string type = Regex.IsMatch(rowText, @"\b(?:TAB|tablature|guitar tabs)\b", RegexOptions.IgnoreCase) ? "Tab" :
                                Regex.IsMatch(rowText, @"\b(?:chord|chords|lyrics)\b", RegexOptions.IgnoreCase) ? "Chord chart" : "Standard notation";
                            if (paid && Regex.IsMatch(rowText, @"Piano|Vocal", RegexOptions.IgnoreCase) && type != "Tab") type = "Standard notation";
                            Match productTitle = Regex.Match(row.Value, @"<p[^>]*class=[""']browse-card-title[""'][^>]*>(.*?)</p>", RegexOptions.Singleline);
                            Match productArtist = Regex.Match(row.Value, @"<p[^>]*class=[""']browse-card-artist[""'][^>]*>(.*?)</p>", RegexOptions.Singleline);
                            string title = productTitle.Success ? Plain(productArtist.Groups[1].Value) + " — " + Plain(productTitle.Groups[1].Value) : link.Title;
                            batch.Links.Add(new TabLink { Source = source, Url = canonical, Title = title, ContentType = type, TypeFromListing = true,
                                Kind = paid ? "Live paid arrangement listing" : "Live song catalog", AccessType = paid ? "Paid" : "Public chart page",
                                Access = paid ? "Purchase on Musicnotes. Verify this arrangement offers a downloadable PDF, including any PDF add-on, before paying. After purchase, use Open downloaded file. Standard notation needs music recognition; it is not guitar tab." : "Site listing; Download and open checks the actual notation before saving.",
                                Reading = (paid ? Loc.T("Arrangement listed by Musicnotes: ") + rowText + Loc.T(". ") : "") + source.ReadingExplanation });
                        }
                    }
                    foreach (PageLink link in HtmlLinks(html, url))
                    {
                        Uri uri = new Uri(link.Url); if (!InDomain(uri.Host, source.Domain)) continue;
                        bool follow = !paid && Regex.IsMatch(uri.AbsolutePath, @"^/song/[^/]+-\d+\.html$") && MatchesQuery(Uri.UnescapeDataString(link.Url), query);
                        bool paging = (uri.AbsolutePath == new Uri(initial).AbsolutePath || (paid && uri.AbsolutePath == "/search")) &&
                            Regex.IsMatch(uri.Query, @"(?:p|page)=\d+", RegexOptions.IgnoreCase) && MatchesQuery(Uri.UnescapeDataString(uri.Query), query);
                        // Product pages link to /search, but the public catalog endpoint
                        // that also serves subsequent pages is /search/go.
                        string next = paid && paging ? "https://www.musicnotes.com/search/go" + uri.Query : link.Url;
                        if ((follow || paging) && !visited.Contains(next) && !queue.Contains(next)) queue.Enqueue(next);
                    }
                }
                batch.Note = source.Name + ": " + batch.Links.Count + " arrangement listings from " + read + " pages.";
                if (queue.Count > 0) batch.Failure = source.Name + ": more catalog pages remain; add a song title to narrow the search.";
                if (paid && batch.Links.Count == 0) batch.Note += " No matching products were returned. Try another title or Guided search with AI.";
            }
            catch (WebException ex) { token.ThrowIfCancellationRequested(); batch.Failure = source.Name + ": catalog unavailable (" + ex.Status + ")."; }
            catch (IOException ex) { batch.Failure = source.Name + ": " + ex.Message; }
            return batch;
        }

        private static void AddCatalogLinks(SearchBatch batch, TabSource source, string html, string url, string query)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (TabLink old in batch.Links) seen.Add(old.Url);
            foreach (PageLink link in HtmlLinks(html, url))
            {
                Uri uri = new Uri(link.Url); if (!InDomain(uri.Host, source.Domain)) continue;
                string path = Uri.UnescapeDataString(uri.AbsolutePath);
                bool gtp = source.Domain == "gtptabs.com";
                if (gtp ? !Regex.IsMatch(path, @"^/tabs/\d+/[^/]+/[^/]+\.html$") :
                    !Regex.IsMatch(path, @"^/[^/]+/[^/]+-(?:tab|chords|crd|intro|solo)$", RegexOptions.IgnoreCase)) continue;
                if (!MatchesQuery(link.Title + " " + path, query) || !seen.Add(link.Url)) continue;
                Match name = Regex.Match(link.Html, @"<span\b[^>]*class=[""']song-name[""'][^>]*>(.*?)</span>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
                string title = name.Success ? Plain(name.Groups[1].Value) : link.Title;
                string artistName = path.Split('/')[gtp ? 3 : 1].Replace('-', ' ');
                title = artistName + " — " + title;
                string type = gtp || Regex.IsMatch(path, @"-(?:tab|intro|solo)$") ? "Tab" : "Chord chart";
                if (Regex.IsMatch(path, @"-(?:intro|solo)$")) title += " (" + (path.EndsWith("-intro") ? "intro excerpt" : "solo excerpt") + ")";
                batch.Links.Add(new TabLink { Source = source, Url = link.Url, Title = title, ContentType = type,
                    TypeFromListing = true, Kind = "Live artist catalog", AccessType = gtp ? "Free file listing" : "Public chart page",
                    Access = gtp ? "The site lists a Guitar Pro download. Download and open checks the actual file." : "The site lists a selectable chart. Download and open checks and saves its notation.",
                    Reading = source.ReadingExplanation });
            }
        }

        private static SearchBatch FindEnginePages(string engine, TabSource selected, string query, int format, CancellationToken token)
        {
            SearchBatch batch = TryEngine(engine, selected, query, format, token);
            if (batch.Links.Count == 0 && engine != "DuckDuckGo")
            {
                SearchBatch fallback = TryEngine("DuckDuckGo", selected, query, format, token);
                fallback.Note = engine + " returned no usable matching links. Tried DuckDuckGo automatically. " + fallback.Note;
                return fallback;
            }
            return batch;
        }

        private static SearchBatch TryEngine(string engine, TabSource selected, string query, int format, CancellationToken token)
        {
            var batch = new SearchBatch();
            // Site-restricted queries need the actual name, not extra Boolean terms
            // that some public search pages ignore or over-constrain.
            string terms = (selected == null ? "" : "site:" + selected.Domain + " ") + query +
                (selected == null ? (format == 3 ? " guitar pro gp5" : format == 2 ? " guitar chords" : " guitar tabs") : "");
            string url = engine == "DuckDuckGo" ? "https://html.duckduckgo.com/html/?q=" + Uri.EscapeDataString(terms) :
                EngineUrl(engine, terms) + "&num=30&gbv=1";
            try
            {
                string html = FetchListing(url, token);
                batch = ParseEnginePage(engine, selected, query, html, url);
                if (batch.Links.Count == 0) batch.Failure = engine + ": no usable matching links returned; the engine may require a browser or may have ignored the query. This is not a complete search.";
                else batch.Note = engine + ": " + batch.Links.Count + " matching links listed inside the app.";
            }
            catch (WebException ex) { token.ThrowIfCancellationRequested(); batch.Failure = engine + ": lookup unavailable (" + ex.Status + ")."; }
            catch (IOException ex) { batch.Failure = engine + ": " + ex.Message; }
            return batch;
        }

        private static SearchBatch ParseEnginePage(string engine, TabSource selected, string query, string html, string baseUrl)
        {
            var batch = new SearchBatch(); var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (PageLink link in HtmlLinks(html, baseUrl))
            {
                string target = UnwrapEngineUrl(link.Url); Uri uri;
                if (!Uri.TryCreate(target, UriKind.Absolute, out uri) || uri.Scheme != "https" || !String.IsNullOrEmpty(uri.UserInfo)) continue;
                TabSource source = null;
                foreach (TabSource possible in Sources)
                    if (InDomain(uri.Host, possible.Domain) && (selected == null ? SupportsImport(possible) : possible == selected)) { source = possible; break; }
                if(source==null && selected==null && SearchSourcePolicy.CanTryImport(target) && !InDomain(uri.Host,"google.com") && !InDomain(uri.Host,"duckduckgo.com"))source=new TabSource(uri.Host,uri.Host,target,null,"Public web discovery; requires actual import check.","This page is listed only after its current music passes the importer.",false);
                if (source == null || !MatchesQuery(link.Title + " " + Uri.UnescapeDataString(target), query) || !seen.Add(target)) continue;
                // Catalog and search landing pages are expanded by the direct catalog jobs, never counted as songs.
                if (source.Domain == "gtptabs.com" && !Regex.IsMatch(uri.AbsolutePath, @"^/tabs/\d+/[^/]+/[^/]+\.html$")) continue;
                if (source.Domain == "guitartabsexplorer.com" && !Regex.IsMatch(uri.AbsolutePath, @"^/[^/]+/[^/]+-(?:tab|chords|crd|intro|solo)$")) continue;
                bool paid = source.Domain == "musicnotes.com";
                batch.Links.Add(new TabLink { Source = source, Url = target, Title = link.Title,
                    Kind = engine + Loc.T(" result"), ContentType = ClassifyListing(link.Title, target), TypeFromListing = true,
                    AccessType = paid ? "Paid" : "Access unconfirmed",
                    Access = paid ? "Check that the arrangement includes a PDF download before buying." : "Search listing. Download and open checks whether this page has a usable file or chart.",
                    Reading = source.ReadingExplanation });
            }
            return batch;
        }

        private static string UnwrapEngineUrl(string url)
        {
            Uri uri = new Uri(url);
            foreach (string field in uri.Query.TrimStart('?').Split('&'))
            {
                int split = field.IndexOf('='); if (split < 0) continue;
                string key = field.Substring(0, split), value = Uri.UnescapeDataString(field.Substring(split + 1));
                if (InDomain(uri.Host, "duckduckgo.com") && key == "uddg") return value;
                if (InDomain(uri.Host, "google.com") && uri.AbsolutePath == "/url" && (key == "q" || key == "url")) return value;

            }
            return url;
        }
    }
}
