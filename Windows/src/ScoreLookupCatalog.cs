using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AccessibleGuitarTabReader {
public sealed class ScoreLookupFile {
    public string Name, Url;
    public override string ToString() { return Name; }
}
public sealed class ScoreLookupResult {
    public string Title, Composer, Description, MuseScorePage, OriginalPage, CollectionPage;
    public readonly List<ScoreLookupFile> Files = new List<ScoreLookupFile>();
    public override string ToString() { return Composer + " — " + Title; }
}
public static class ScoreLookupCatalog {
    public static string FindSamples(string appFolder) {
        string bundled=System.IO.Path.Combine(appFolder,"MusicRecognition","SpeakTab","Samples");
        if(System.IO.Directory.Exists(bundled))return bundled;
        string legacy=System.IO.Path.Combine(appFolder,"Samples");
        if(System.IO.Directory.Exists(legacy))return legacy;
        string source=System.IO.Path.GetFullPath(System.IO.Path.Combine(appFolder,"..","Samples"));
        if(System.IO.Directory.Exists(source))return source;
        string appDirectory=System.IO.Path.GetFullPath(appFolder).TrimEnd(System.IO.Path.DirectorySeparatorChar,System.IO.Path.AltDirectorySeparatorChar);
        string parent=System.IO.Path.GetDirectoryName(appDirectory);
        if(String.Equals(System.IO.Path.GetFileName(appDirectory),"src",StringComparison.OrdinalIgnoreCase)
            && String.Equals(System.IO.Path.GetFileName(parent),"Windows",StringComparison.OrdinalIgnoreCase)) {
            string repositorySamples=System.IO.Path.GetFullPath(System.IO.Path.Combine(appDirectory,"..","..","Samples"));
            if(System.IO.Directory.Exists(repositorySamples))return repositorySamples;
        }
        return legacy;
    }
    public static readonly string[] Sources = { "MuseScore — website search", "OpenScore songs — MusicXML and MuseScore files", "OpenScore string quartets — MusicXML, MuseScore and PDFs", "IMSLP — classical editions and parts (website search)", "Mutopia — classical PDFs (website search)", "MusicXML example library — browse sample scores", "CPDL ChoralWiki — choir and vocal PDFs (website search)" };
    public static readonly string[] Instruments = { "Any instrument", "Piano", "Violin", "Viola", "Cello", "Double bass", "Harp", "Voice", "Choir", "Flute", "Oboe", "Clarinet", "Bassoon", "Saxophone", "Trumpet", "Horn", "Trombone", "Tuba", "Organ", "Guitar", "Ukulele", "Mandolin", "Bass guitar", "Percussion", "String quartet", "Orchestra", "Chamber ensemble" };
    private const string EnglishGuide = "FIND NOTATION\r\n\r\nUse Ctrl+Shift+F in the Reader when you want to search written scores. Enter the composer, artist or title you know. Source chooses a collection or website. The instrument field narrows some website searches; it does not confirm which parts a score contains.\r\n\r\nOpenScore collections list downloadable MusicXML, MuseScore and sometimes PDF files in this window. Select an actual file and choose Download and open. Website sources open their searches in your browser. Check the edition and access there, download a supported file when offered, then choose Open downloaded file in SpeakTab or press Ctrl+O in the Reader. The MusicXML example library offers practice examples, which may be excerpts.\r\n\r\nSource choice: MuseScore searches community scores; OpenScore lists downloadable structured files; other sources open their score websites. A source name, listing or instrument keyword does not guarantee a particular part, complete score or downloadable format.\r\n\r\nAfter a score opens, press Ctrl+T to choose an available part. Ctrl+2 focuses its written positions, and Ctrl+Page Down or Ctrl+Page Up moves by measure. Compare uncertain notes or a converted PDF with the original. A successful import does not establish musical accuracy.\r\n\r\nTry included practice samples opens original music supplied with SpeakTab. If you have a score already, close this search with Escape and press Ctrl+O to open it from wherever you saved it.";
    public static string Guide { get { return AppLocale.ComposerReferenceText("score.lookup.guide", EnglishGuide); } }
    public static string CollectionUrl(int source) { return source == 1 ? "https://fourscoreandmore.org/openscore/lieder/" : source == 2 ? "https://fourscoreandmore.org/openscore/stringquartets/" : null; }
    static string Terms(string composer, string title, string instrument) { return String.Join(" ", new[] { composer, title, instrument == "Any instrument" ? "" : instrument }.Where(x => !String.IsNullOrWhiteSpace(x)).Select(x => x.Trim())); }
    public static string SearchUrl(int source, string composer, string title, string instrument) {
        string q = Uri.EscapeDataString(Terms(composer, title, instrument));
        if (source == 0) return "https://musescore.com/sheetmusic" + (q.Length == 0 ? "" : "?text=" + q);
        if (source == 3) return q.Length == 0 ? "https://imslp.org/wiki/Main_Page" : "https://imslp.org/index.php?title=Special%3ASearch&search=" + q + "&fulltext=1";
        if (source == 4) return q.Length == 0 ? "https://www.mutopiaproject.org/browse.html" : "https://www.mutopiaproject.org/cgibin/make-table.cgi?searchingfor=" + q;
        if (source == 5) return "https://www.musicxml.com/music-in-musicxml/example-set/";
        if (source == 6) return q.Length==0?"https://www.cpdl.org/wiki/index.php/Main_Page":"https://www.cpdl.org/wiki/index.php?title=Special%3ASearch&search="+q+"&fulltext=1";
        return CollectionUrl(source);
    }
    public static string BrowseUrl(int source) { return source == 0 ? "https://musescore.com/sheetmusic" : source == 3 ? "https://imslp.org/wiki/IMSLP:View_Genres" : source == 4 ? "https://www.mutopiaproject.org/browse.html" : source==5 ? SearchUrl(source,"","","") : source==6 ? "https://www.cpdl.org/wiki/index.php/Category:Voicing" : CollectionUrl(source); }
    static string Clean(string text) { return Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(text, "<[^>]*>", " ")), @"\s+", " ").Trim(); }
    static string Fold(string s) { var b = new StringBuilder(); foreach (char c in (s ?? "").Normalize(NormalizationForm.FormD)) if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) b.Append(Char.IsLetterOrDigit(c) ? Char.ToLowerInvariant(c) : ' '); return b.ToString(); }
    public static bool Matches(ScoreLookupResult score, string composer, string title) {
        string who = Fold(score.Composer), all = Fold(score.Title + " " + score.Description);
        return Fold(composer).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).All(who.Contains) && Fold(title).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).All(all.Contains);
    }
    public static bool IsCollectionDownload(string address, int source) {
        Uri uri; if (!Uri.TryCreate(address, UriKind.Absolute, out uri) || !SongDownloads.IsPublicWebAddress(uri) || uri.Host != "raw.githubusercontent.com") return false;
        string prefix = source == 1 ? "/OpenScore/Lieder/" : source == 2 ? "/OpenScore/StringQuartets/" : "invalid";
        return uri.AbsolutePath.StartsWith(prefix, StringComparison.Ordinal) && new[] { ".mxl", ".musicxml", ".xml", ".mscx", ".mscz", ".pdf" }.Any(ext => uri.AbsolutePath.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
    }
    public static List<ScoreLookupResult> Parse(string html, int source) {
        if (source != 1 && source != 2) throw new ArgumentException("Choose an OpenScore collection.");
        if (html == null || html.Length > 6000000) throw new InvalidOperationException("The catalogue is empty or too large.");
        var scores = new List<ScoreLookupResult>(); var seen = new HashSet<string>();
        foreach (Match row in Regex.Matches(html, @"<tr\b[^>]*>(.*?)</tr>", RegexOptions.IgnoreCase | RegexOptions.Singleline, TimeSpan.FromSeconds(3))) {
            var cells = Regex.Matches(row.Groups[1].Value, @"<td\b[^>]*>(.*?)</td>", RegexOptions.IgnoreCase | RegexOptions.Singleline).Cast<Match>().Select(x => x.Groups[1].Value).ToArray();
            if (cells.Length < (source == 1 ? 6 : 8)) continue;
            var result = new ScoreLookupResult { Composer = source == 1 ? Clean(cells[0]) : Clean(cells[0]) + ", " + Clean(cells[1]), Title = (source == 1 && Clean(cells[1]) != "—" ? Clean(cells[1]) + " — " : "") + Clean(cells[2]), Description = source == 1 ? Clean(cells[3]) + "; " + Clean(cells[4]) : "String quartet; " + Clean(cells[4]) + " movements", CollectionPage = CollectionUrl(source) };
            foreach (Match link in Regex.Matches(row.Value, "<a\\b[^>]*href=[\"']([^\"']+)[\"'][^>]*>(.*?)</a>", RegexOptions.IgnoreCase | RegexOptions.Singleline)) {
                string url = WebUtility.HtmlDecode(link.Groups[1].Value), name = Clean(link.Groups[2].Value); Uri uri;
                if (!Uri.TryCreate(url, UriKind.Absolute, out uri) || !SongDownloads.IsPublicWebAddress(uri)) continue;
                if (IsCollectionDownload(url, source)) result.Files.Add(new ScoreLookupFile { Name = name.Replace('_', ' ') + (name == "PDF" ? " — full score" : name == "MusicXML" || name == "MuseScore" ? " — full score" : " — PDF part"), Url = uri.AbsoluteUri });
                else if (uri.Host == "musescore.com") result.MuseScorePage = uri.AbsoluteUri;
                else if (uri.Host == "imslp.org") result.OriginalPage = uri.AbsoluteUri;
            }
            result.Files.Sort((a,b) => Rank(a).CompareTo(Rank(b)));
            if (result.Files.Count > 0 && seen.Add(result.Files[0].Url)) scores.Add(result);
        }
        if (scores.Count == 0) throw new InvalidOperationException("The catalogue did not contain usable score links. It may have changed. Choose Browse collection to use its website instead.");
        return scores;
    }
    static int Rank(ScoreLookupFile f) { return f.Name.StartsWith("MusicXML") ? 0 : f.Name.StartsWith("MuseScore") ? 1 : 2; }
    public static async Task<string> FetchAsync(int source, CancellationToken token) {
        string url = CollectionUrl(source); if (url == null) throw new ArgumentException("Choose an OpenScore collection.");
        using (var handler = new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false, AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate })
        using (var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(40) }) {
            client.DefaultRequestHeaders.UserAgent.ParseAdd("SpeakTab/10.14.80");
            using (var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false)) {
                response.EnsureSuccessStatusCode();
                if (response.Content.Headers.ContentLength > 6000000) throw new InvalidOperationException("The catalogue is too large.");
                using (var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                using (var bytes = new System.IO.MemoryStream()) { byte[] b = new byte[32768]; int n; while ((n = await stream.ReadAsync(b,0,b.Length,token).ConfigureAwait(false)) > 0) { if (bytes.Length + n > 6000000) throw new InvalidOperationException("The catalogue is too large."); bytes.Write(b,0,n); } return Encoding.UTF8.GetString(bytes.ToArray()); }
            }
        }
    }
}
}
