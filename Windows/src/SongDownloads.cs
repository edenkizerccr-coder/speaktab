using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Web.Script.Serialization;

namespace AccessibleGuitarTabReader
{
    public sealed class SongDownloadLink
    {
        public string Title, Url;
        public override string ToString() { return Title + " — " + new Uri(Url).Host; }
    }
    public sealed class SongDownloadPage
    {
        public string Url, Extension, ChartText, Material;
        public byte[] FileBytes;
        public readonly List<SongDownloadLink> Links = new List<SongDownloadLink>();
    }

    public static class SongDownloads
    {
        static SongDownloads() { ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12; }
        private const int MaximumBytes = 25 * 1024 * 1024;
        private static readonly HttpClient Client = new HttpClient(new HttpClientHandler {
            AllowAutoRedirect = false, UseCookies = false,
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
        }) { Timeout = Timeout.InfiniteTimeSpan };

        public static bool IsPublicWebAddress(Uri uri)
        {
            if (uri == null || uri.Scheme != "https" || uri.Port != 443 || uri.UserInfo.Length > 0 || uri.IsLoopback || uri.Host.Length == 0) return false;
            string host = uri.DnsSafeHost.TrimEnd('.').ToLowerInvariant();
            if (!host.Contains(".") || host.EndsWith(".localhost") || host.EndsWith(".local") || host.EndsWith(".internal")) return false;
            IPAddress ip;
            return !IPAddress.TryParse(host.Trim('[', ']'), out ip) || IsPublicAddress(ip);
        }

        // Older catalogs still publish HTTP redirects and file links. Try their
        // HTTPS equivalent; never send a request over HTTP or relax host checks.
        public static Uri SecurePublicAddress(Uri address)
        {
            if (address != null && address.IsAbsoluteUri && address.Scheme == "http" && address.Port == 80)
                address = new UriBuilder(address) { Scheme = "https", Port = -1 }.Uri;
            return IsPublicWebAddress(address) ? address : null;
        }
        internal static Uri TabAddress(string text)
        {
            string address = (text ?? String.Empty).Trim();
            if (address.Length == 0 || address.Any(Char.IsWhiteSpace)) return null;
            if (address.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
                address = "https://" + address;
            Uri url;
            if (!Uri.TryCreate(address, UriKind.Absolute, out url)) return null;
            url = SecurePublicAddress(url);
            if (url == null || String.IsNullOrEmpty(url.Query) ||
                !(url.Host.Equals("www.guitartabs.cc", StringComparison.OrdinalIgnoreCase) ||
                  url.Host.Equals("guitartabs.cc", StringComparison.OrdinalIgnoreCase)) ||
                !url.AbsolutePath.StartsWith("/tabs/", StringComparison.OrdinalIgnoreCase))
                return url;
            var query = url.Query.Substring(1).Split('&')
                .Where(field => !field.StartsWith("utm_", StringComparison.OrdinalIgnoreCase));
            return new UriBuilder(url) { Query = String.Join("&", query) }.Uri;
        }

        private static bool IsPublicAddress(IPAddress ip)
        {
            if (IPAddress.IsLoopback(ip)) return false;
            if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
            byte[] bytes = ip.GetAddressBytes();
            if (bytes.Length == 16)
                return !ip.Equals(IPAddress.IPv6Any) && !ip.IsIPv6LinkLocal && !ip.IsIPv6SiteLocal && !ip.IsIPv6Multicast && (bytes[0] & 0xfe) != 0xfc;
            return bytes[0] != 0 && bytes[0] != 10 && bytes[0] != 127 && bytes[0] < 224 &&
                !(bytes[0] == 169 && bytes[1] == 254) && !(bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) &&
                !(bytes[0] == 192 && bytes[1] == 168) && !(bytes[0] == 100 && bytes[1] >= 64 && bytes[1] <= 127);
        }

        public static Task<SongDownloadPage> InspectAsync(string url, CancellationToken token)
        {
            return InspectAsync(url, token, false);
        }

        public static async Task<SongDownloadPage> InspectTabAddressAsync(string url, CancellationToken token)
        {
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                timeout.CancelAfter(TimeSpan.FromSeconds(25));
                try
                {
                    var deadline = timeout.Token;
                    var pending = Task.Run(() => InspectAsync(url, deadline, true));
                    return await WaitForTabPageAsync(pending, deadline).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    if (token.IsCancellationRequested) throw;
                    throw new IOException("The website did not finish responding. Paste the link again to retry.");
                }
            }
        }

        internal static async Task<SongDownloadPage> WaitForTabPageAsync(Task<SongDownloadPage> pending, CancellationToken token)
        {
            // DNS lookup and HTML parsing do not necessarily stop on cancellation.
            // Let the reader report the cancellation and observe any later fault.
            var stopped = new TaskCompletionSource<bool>();
            using (token.Register(() => stopped.TrySetResult(true)))
            {
                if (await Task.WhenAny(pending, stopped.Task).ConfigureAwait(false) == pending)
                    return await pending.ConfigureAwait(false);
            }
            pending.ContinueWith(task => GC.KeepAlive(task.Exception), CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            throw new OperationCanceledException(token);
        }

        private static async Task<SongDownloadPage> InspectAsync(string url, CancellationToken token, bool explicitTab)
        {
            Uri address;
            if (!Uri.TryCreate(url, UriKind.Absolute, out address) || !IsPublicWebAddress(address))
                throw new InvalidOperationException("Use a public HTTPS page or music-file address.");
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                timeout.CancelAfter(TimeSpan.FromSeconds(45));
                for (int hop = 0; hop < 6; hop++)
                {
                    if (!IsPublicWebAddress(address)) throw new InvalidOperationException("The download redirected to an unsupported address.");
                    IPAddress[] addresses = await Dns.GetHostAddressesAsync(address.DnsSafeHost).ConfigureAwait(false);
                    timeout.Token.ThrowIfCancellationRequested();
                    if (addresses.Length == 0) throw new IOException("The website address could not be resolved.");
                    foreach (IPAddress ip in addresses)
                        if (!IsPublicAddress(ip)) throw new InvalidOperationException("The link resolves to a local or private address, not a public music site.");
                    using (var request = new HttpRequestMessage(HttpMethod.Get, address))
                    {
                        request.Headers.UserAgent.ParseAdd("AccessibleGuitarTabReader/9.2");
                        using (var response = await Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false))
                        {
                            int code = (int)response.StatusCode;
                            if (code >= 300 && code < 400 && response.Headers.Location != null)
                            {
                                address = SecurePublicAddress(new Uri(address, response.Headers.Location));
                                if (address == null) throw new IOException("The site redirected to an unsupported address. Choose another result or open the source page.");
                                continue;
                            }
                            if (!response.IsSuccessStatusCode)
                                throw new IOException("The site returned HTTP " + code + ". Open its page or ask AI for another source.");
                            if (response.Content.Headers.ContentLength > MaximumBytes) throw new IOException("The file exceeds the reader's 25 MB download limit.");
                            using (Stream stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                            using (MemoryStream bytes = new MemoryStream())
                            {
                                byte[] buffer = new byte[32768];
                                int read;
                                while ((read = await stream.ReadAsync(buffer, 0, buffer.Length, timeout.Token).ConfigureAwait(false)) != 0)
                                {
                                    if (bytes.Length + read > MaximumBytes) throw new IOException("The file exceeds the reader's 25 MB download limit.");
                                    bytes.Write(buffer, 0, read);
                                }
                                string contentType = response.Content.Headers.ContentType == null ? "" : response.Content.Headers.ContentType.MediaType;
                                return InspectBytes(address, bytes.ToArray(), contentType, explicitTab);
                            }
                        }
                    }
                }
                throw new IOException("This download redirected too many times. Open the source page or choose another version.");
            }
        }

        public static SongDownloadPage InspectBytes(Uri url, byte[] bytes, string contentType)
        {
            return InspectBytes(url, bytes, contentType, false);
        }

        internal static SongDownloadPage InspectBytes(Uri url, byte[] bytes, string contentType, bool explicitTab)
        {
            if (!IsPublicWebAddress(url)) throw new InvalidOperationException("Unsupported download address.");
            if (bytes == null || bytes.Length == 0 || bytes.Length > MaximumBytes) throw new IOException("The site returned an empty or oversized file.");
            var page = new SongDownloadPage { Url = url.AbsoluteUri };
            string extension = explicitTab && bytes.Length >= 14 &&
                Encoding.ASCII.GetString(bytes, 0, 4) == "MThd" ? ".mid" : DetectFile(bytes);
            if (extension != null)
            {
                page.FileBytes = bytes; page.Extension = extension;
                page.Material = extension == ".mid" ? "MIDI" :
                    extension == ".pdf" ? "PDF - notation type unconfirmed" : "Guitar score - notation type unconfirmed";
                return page;
            }
            if (bytes.Length > 6000000) throw new IOException("The response is not a supported music file and is too large to inspect as a page.");
            string text = Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
            bool html = contentType.IndexOf("html", StringComparison.OrdinalIgnoreCase) >= 0 ||
                Regex.IsMatch(text, @"^\s*(?:<!doctype\s+html|<html\b|<head\b|<body\b)", RegexOptions.IgnoreCase);
            if (html)
            {
                string harmonicaTab;
                if (HarmonicaTabLoader.TryExtractWebTab(text, out harmonicaTab))
                {
                    page.ChartText = harmonicaTab;
                    page.Material = "10-hole Richter harmonica tab, first arrangement";
                    return page;
                }
                if (explicitTab && url.DnsSafeHost.Equals("tabs.ultimate-guitar.com", StringComparison.OrdinalIgnoreCase)
                    && url.AbsolutePath.StartsWith("/tab/", StringComparison.OrdinalIgnoreCase))
                {
                    if (Regex.IsMatch(url.AbsolutePath, @"-(?:official|pro)-\d+/?$", RegexOptions.IgnoreCase))
                        throw new InvalidDataException("This Ultimate Guitar link is for its interactive player. Copy a regular Tab or Chords link for the song.");
                    bool regularPage = Regex.IsMatch(url.AbsolutePath, @"-(?:tabs?|chords)-\d+/?$", RegexOptions.IgnoreCase);
                    string tab = ReadPublicUltimateGuitarTab(text, regularPage);
                    if (tab.Length == 0 && regularPage)
                        tab = ReadRenderedUltimateGuitarTab(text);
                    if (tab.Length != 0)
                    {
                        page.ChartText = tab;
                        page.Material = TextMaterial(tab);
                        return page;
                    }
                    return page;
                }
                foreach (SongDownloadLink link in ExtractLinks(url, text)) page.Links.Add(link);
                string extracted = WebTabClipboard.ExtractPageTextFromHtml(text);
                string checkedText, reason;
                if (WebTabClipboard.TryNormalizeCopiedText(extracted, explicitTab ? text : null, out checkedText, out reason))
                {
                    // Save the extracted notation, not an AI reconstruction of it.
                    page.ChartText = ExtractReadableChart(extracted, checkedText);
                    page.Material = TextMaterial(checkedText);
                    if (explicitTab && page.Material == "Tab text")
                    {
                        var title = Regex.Match(text, @"<title\b[^>]*>\s*(?<title>[^<]+)</title\s*>", RegexOptions.IgnoreCase);
                        if (title.Success)
                        {
                            string name = Regex.Replace(WebUtility.HtmlDecode(title.Groups["title"].Value), @"\s+", " ").Trim();
                            name = Regex.Replace(name, @"\s+Chords\s*&\s*Tabs$", "", RegexOptions.IgnoreCase).Trim();
                            if (name.Length > 0 && name.Length <= 160)
                                page.ChartText = "Title: " + name + "\r\n\r\n" + page.ChartText;
                        }
                    }
                }
                return page;
            }
            string normalized, failure;
            if (bytes.Length <= 1000000 && text.IndexOf('\0') < 0 &&
                WebTabClipboard.TryNormalizeCopiedText(text, null, out normalized, out failure))
            {
                page.Extension = ".txt"; page.FileBytes = bytes; page.Material = TextMaterial(text);
                return page;
            }
            if (Regex.IsMatch(text, @"\([xX0-9]{6}@\d+\)"))
                throw new IOException("This chart has damaged formatting: chord diagrams and lyrics have been joined together. Choose another version; no music file was saved.");
            throw new IOException("The response is not a recognized score, tab, or chord chart. No music file was saved.");
        }

        private static object PageField(object value, string name)
        {
            var properties = value as IDictionary<string, object>;
            object result;
            return properties != null && properties.TryGetValue(name, out result) ? result : null;
        }

        // Use only the plain tab/chords supplied in a publicly returned song
        // page. Interactive scores, sign-in challenges and paid material
        // continue to use the website's normal workflow.
        private static string ReadPublicUltimateGuitarTab(string html, bool regularPage)
        {
            foreach (Match element in Regex.Matches(html, @"<div\b[^>]{1,5999990}>", RegexOptions.IgnoreCase))
            {
                string attributes = element.Value;
                if (!Regex.IsMatch(attributes, @"\bclass\s*=\s*[""']([^""']*\s)?js-store(?=\s|[""'])",
                    RegexOptions.IgnoreCase))
                    continue;
                var encoded = Regex.Match(attributes,
                    @"\bdata-content\s*=\s*(?<quote>[""'])(?<json>.*?)\k<quote>",
                    RegexOptions.IgnoreCase | RegexOptions.Singleline);
                if (!encoded.Success) return String.Empty;

                object root;
                try
                {
                    var json = new JavaScriptSerializer { MaxJsonLength = 6000000, RecursionLimit = 96 };
                    root = json.DeserializeObject(WebUtility.HtmlDecode(encoded.Groups["json"].Value));
                }
                catch (ArgumentException) { return String.Empty; }
                catch (InvalidOperationException) { return String.Empty; }
                object data = PageField(PageField(root, "store"), "page");
                var details = PageField(data, "data");
                var tab = PageField(details, "tab");
                var view = PageField(details, "tab_view");
                string kind = (PageField(tab, "type") as string ?? String.Empty).Trim();
                if (Regex.IsMatch(kind, @"\b(?:Official|Pro)\b", RegexOptions.IgnoreCase))
                    throw new InvalidDataException("This Ultimate Guitar link is for its interactive player. Copy a regular Tab or Chords link for the song.");
                if (!regularPage && kind.Length > 0 &&
                    !Regex.IsMatch(kind, @"^(?:Tabs?|Chords)$", RegexOptions.IgnoreCase))
                    throw new InvalidDataException("Choose a regular Ultimate Guitar Tab or Chords page.");
                foreach (object flag in new[] { PageField(tab, "is_premium"), PageField(view, "is_premium"),
                    PageField(view, "is_blocked"), PageField(view, "is_locked") })
                    if (String.Equals(Convert.ToString(flag), "true", StringComparison.OrdinalIgnoreCase) ||
                        Convert.ToString(flag) == "1")
                        throw new InvalidDataException("Ultimate Guitar has restricted this version. Choose a public Tab or Chords page.");
                var raw = PageField(PageField(view, "wiki_tab"), "content") as string;
                if (String.IsNullOrWhiteSpace(raw)) return String.Empty;
                string plain = Regex.Replace(raw, @"\[/?(?:tab|ch)\]", String.Empty,
                    RegexOptions.IgnoreCase);
                plain = WebUtility.HtmlDecode(plain);
                string normalized = WebTabClipboard.NormalizeCopiedText(plain, null);
                if (normalized.Length == 0) return String.Empty;
                var title = PageField(tab, "song_name") as string;
                if (!String.IsNullOrWhiteSpace(title) && title.IndexOfAny(new[] { '\r', '\n' }) < 0)
                    normalized = "Title: " + title.Trim() + "\r\n\r\n" + normalized;
                return ExtractReadableChart(plain, normalized);
            }
            return String.Empty;
        }

        private static string ReadRenderedUltimateGuitarTab(string html)
        {
            string preformatted = WebTabClipboard.ExtractPreformattedMusic(html);
            string music = WebTabClipboard.NormalizeCopiedText(preformatted, null);
            if (music.Length == 0) return String.Empty;
            string reading = ExtractReadableChart(preformatted, music);
            var title = Regex.Match(html, @"<title\b[^>]*>\s*(?<title>[^<]+)</title\s*>", RegexOptions.IgnoreCase);
            if (!title.Success) return reading;
            string name = Regex.Replace(WebUtility.HtmlDecode(title.Groups["title"].Value), @"\s+", " ").Trim();
            name = Regex.Replace(name, @"^\(\d+\)\s*|\s+@\s+Ultimate-Guitar\.Com$", "", RegexOptions.IgnoreCase);
            return name.Length > 0 && name.Length <= 160 ? "Title: " + name + "\r\n\r\n" + reading : reading;
        }

        private static string TextMaterial(string text)
        {
            if (TabParser.Parse(text).Events.Count > 0) return "Tab text";
            if (WrittenPatterns.Read(text).Count > 0) return "Chord chart with written strumming pattern";
            return "Chord chart";
        }

        private static string ExtractReadableChart(string fullText, string normalized)
        {
            // The clipboard normalizer removes navigation. Preserve source tuning,
            // capo, and written pattern context that can precede its chosen staff.
            var result = new StringBuilder();
            string[] lines = fullText.Replace("\r\n", "\n").Split('\n');
            var keep = new SortedSet<int>();
            for (int i = 0; i < lines.Length; i++)
            {
                if (Regex.IsMatch(lines[i].Trim(), @"^(?:tuning|capo)\s*:", RegexOptions.IgnoreCase) && !normalized.Contains(lines[i].Trim())) keep.Add(i);
                if (Regex.IsMatch(lines[i].Trim(), @"^1\s+(?:[eEaA+&1234]\s*)+$"))
                {
                    int end = i + 1;
                    while (end < lines.Length && String.IsNullOrWhiteSpace(lines[end])) end++;
                    if (end < lines.Length && Regex.IsMatch(lines[end].Trim(), @"^[DUdu\s]+$") && !normalized.Contains(lines[end].Trim()))
                        for (int j = Math.Max(0, i - 3); j <= end; j++) keep.Add(j);
                }
            }
            foreach (int i in keep) result.AppendLine(lines[i]);
            result.Append(normalized);
            return Regex.Replace(result.ToString(), @"(?:\r?\n)[ \t]*(?:\r?\n)(?:[ \t]*\r?\n)+", "\r\n\r\n").Trim();
        }

        public static string DetectFile(byte[] bytes)
        {
            string head = Encoding.ASCII.GetString(bytes, 0, Math.Min(100, bytes.Length));
            if (head.StartsWith("%PDF-")) return ".pdf";
            if (head.IndexOf("FICHIER GUITAR PRO v3", StringComparison.Ordinal) >= 0) return ".gp3";
            if (head.IndexOf("FICHIER GUITAR PRO v4", StringComparison.Ordinal) >= 0) return ".gp4";
            if (head.IndexOf("FICHIER GUITAR PRO v5", StringComparison.Ordinal) >= 0) return ".gp5";
            if (head.StartsWith("BCFZ") || head.StartsWith("BCFS")) return ".gpx";
            if (head.StartsWith("PK"))
            {
                try
                {
                    using (var stream = new MemoryStream(bytes))
                    using (var zip = new ZipArchive(stream, ZipArchiveMode.Read))
                    {
                        if (zip.Entries.Count > 2000) return null;
                        long expanded = 0;
                        foreach (var entry in zip.Entries) { expanded += entry.Length; if (entry.Length > 30 * 1024 * 1024 || expanded > 100 * 1024 * 1024) return null; }
                        foreach (var entry in zip.Entries)
                        {
                            if (entry.FullName.EndsWith(".gpif", StringComparison.OrdinalIgnoreCase)) return ".gp";
                            if (entry.FullName.EndsWith(".mscx", StringComparison.OrdinalIgnoreCase)) return ".mscz";
                        }
                        if (zip.GetEntry("META-INF/container.xml") != null)
                            foreach (var entry in zip.Entries)
                                if (entry.FullName != "META-INF/container.xml" && (entry.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) || entry.FullName.EndsWith(".musicxml", StringComparison.OrdinalIgnoreCase)))
                                    using (var score = entry.Open())
                                    using (var xml = XmlReader.Create(score, new XmlReaderSettings { XmlResolver = null, DtdProcessing = DtdProcessing.Ignore, MaxCharactersInDocument = 10000000 }))
                                    {
                                        xml.MoveToContent();
                                        if (xml.LocalName == "score-partwise" || xml.LocalName == "score-timewise") return ".mxl";
                                    }
                    }
                }
                catch (InvalidDataException) { }
                catch (XmlException) { }
                return null;
            }
            if (bytes.Length > 10000000) return null;
            try
            {
                using (var stream = new MemoryStream(bytes))
                using (var xml = XmlReader.Create(stream, new XmlReaderSettings { XmlResolver = null, DtdProcessing = DtdProcessing.Ignore, MaxCharactersInDocument = 10000000 }))
                {
                    xml.MoveToContent();
                    if (xml.LocalName == "score-partwise" || xml.LocalName == "score-timewise") return ".musicxml";
                    if (xml.LocalName == "museScore") return ".mscx";
                }
            }
            catch (XmlException) { }
            return null;
        }

        public static List<SongDownloadLink> ExtractLinks(Uri page, string html)
        {
            var links = new List<SongDownloadLink>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var anchors = new Regex("<a\\b[^>]*href\\s*=\\s*[\"'](?<url>[^\"']+)[\"'][^>]*>(?<text>.*?)</a\\s*>", RegexOptions.IgnoreCase | RegexOptions.Singleline, TimeSpan.FromSeconds(2));
            foreach (Match match in anchors.Matches(html))
            {
                string raw = WebUtility.HtmlDecode(match.Groups["url"].Value);
                string title = WebUtility.HtmlDecode(Regex.Replace(match.Groups["text"].Value, "<[^>]+>", " ")).Trim();
                Uri address;
                if (!Uri.TryCreate(page, raw, out address) || (address = SecurePublicAddress(address)) == null) continue;
                if (Regex.IsMatch(address.AbsolutePath, @"\.(exe|msi|msix|appx|dmg|pkg|apk|bat|cmd|ps1|js|zip)$", RegexOptions.IgnoreCase)) continue;
                bool file = IsFileAddress(address.AbsoluteUri);
                bool download = address.Host == page.Host && Regex.IsMatch(title + " " + address.AbsolutePath, @"\b(download|descargar|baixar)\b", RegexOptions.IgnoreCase);
                if (!file && Regex.IsMatch(title, @"\b(?:download\s+(?:archive|guitar\s+pro|app|software)|site\s+archive)\b", RegexOptions.IgnoreCase)) continue;
                if ((!file && !download) || address.AbsoluteUri == page.AbsoluteUri || !seen.Add(address.AbsoluteUri)) continue;
                links.Add(new SongDownloadLink { Url = address.AbsoluteUri, Title = title.Length > 0 ? title.Substring(0, Math.Min(150, title.Length)) : "Linked music file" });
                if (links.Count == 30) break;
            }
            // Some creator sites place their document URL in JSON rather than an anchor.
            var files = new Regex(@"https://[^\s""'<>\\]+\.(?:pdf|gp[345x]?|musicxml|mxl|mscz|mscx|txt)(?:\?[^\s""'<>\\]*)?", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(2));
            foreach (Match match in files.Matches(html.Replace("\\/", "/")))
            {
                if(links.Count>=30)break;
                string url = WebUtility.HtmlDecode(match.Value);
                Uri address;
                if (Uri.TryCreate(url, UriKind.Absolute, out address) && IsPublicWebAddress(address) && seen.Add(address.AbsoluteUri))
                    links.Add(new SongDownloadLink { Url = address.AbsoluteUri, Title = "Linked " + Path.GetExtension(address.AbsolutePath).TrimStart('.') + " file" });
                if (links.Count == 30) break;
            }
            links.Sort(delegate(SongDownloadLink a, SongDownloadLink b) { return DownloadPriority(b).CompareTo(DownloadPriority(a)); });
            return links;
        }

        public static async Task<SongDownloadPage> PreferStructuredScoreAsync(SongDownloadPage page,CancellationToken token)
        {
            if(page.FileBytes!=null)return page;
            int tried=0;
            foreach(var link in page.Links)
            {
                if(MusicCandidatePriority(link.Url,link.Title)<40)continue;
                if(tried++>=2)break;
                try{
                    var candidate=await InspectAsync(link.Url,token).ConfigureAwait(false);
                    if(MusicFormatPriority(candidate.Extension)<4)continue;
                    string reason="";
                    if(await Task.Run(()=>SongImportCheck.CheckFile(candidate,out reason),token).ConfigureAwait(false))return candidate;
                }
                catch(OperationCanceledException){token.ThrowIfCancellationRequested();}
                catch(IOException){}
                catch(System.Net.Http.HttpRequestException){}
            }
            return page;
        }
        public static int MusicFormatPriority(string extension)
        {
            string ext=(extension??"").ToLowerInvariant();
            if(Regex.IsMatch(ext,@"^\.gp(?:[345x])?$"))return 5;
            if(ext==".musicxml"||ext==".xml"||ext==".mxl"||ext==".mscz"||ext==".mscx")return 4;
            if(ext==".pdf")return 2;
            if(ext==".txt")return 1;
            return 0;
        }
        public static string MusicFormatLabel(string extension)
        {
            int rank=MusicFormatPriority(extension);
            return rank==5?"Guitar Pro score":rank==4?"Structured score":rank==2?"PDF":rank==1?"Text tab or chord chart":"Format unconfirmed";
        }
        public static int MusicCandidatePriority(string url,string title)
        {
            Uri uri;string ext=Uri.TryCreate(url,UriKind.Absolute,out uri)?Path.GetExtension(uri.AbsolutePath):"";
            int rank=MusicFormatPriority(ext);
            if(rank>0)return rank*10;
            if(uri!=null&&(uri.Host=="gtptabs.com"||uri.Host.EndsWith(".gtptabs.com")||uri.Host=="guitarprotabs.org"||uri.Host.EndsWith(".guitarprotabs.org")))return 45;
            return Regex.IsMatch(title??"",@"\b(?:guitar\s*pro|gp[345x])\b",RegexOptions.IgnoreCase)?40:0;
        }
        private static int DownloadPriority(SongDownloadLink link)
        {
            int musicRank=MusicCandidatePriority(link.Url,link.Title); if(musicRank>0)return 10+musicRank;
            if (IsFileAddress(link.Url)) return 3;
            if (Regex.IsMatch(link.Title, @"\b(?:download\s+(?:file|tab|pdf)|(?:file|tab|pdf)\s+download)\b", RegexOptions.IgnoreCase)) return 2;
            return 1;
        }

        public static bool IsFileAddress(string url)
        {
            Uri uri;
            return Uri.TryCreate(url, UriKind.Absolute, out uri) && Regex.IsMatch(uri.AbsolutePath, @"\.(pdf|gp[345x]?|musicxml|mxl|mscz|mscx|txt)$", RegexOptions.IgnoreCase);
        }

        public static string LibraryFolder
        { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "My Music"); } }

        private static readonly HashSet<string> MusicFileExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".gp", ".gp3", ".gp4", ".gp5", ".gpx", ".musicxml", ".mxl", ".xml", ".mscz", ".mscx", ".mid", ".txt" };

        private static bool SameArtist(string first, string second)
        {
            string[] left=Regex.Matches(first??String.Empty,@"[\p{L}\p{N}]+")
                .Cast<Match>().Select(match=>match.Value.ToUpperInvariant()).OrderBy(word=>word,StringComparer.Ordinal).ToArray();
            string[] right=Regex.Matches(second??String.Empty,@"[\p{L}\p{N}]+")
                .Cast<Match>().Select(match=>match.Value.ToUpperInvariant()).OrderBy(word=>word,StringComparer.Ordinal).ToArray();
            return left.Length>0 && left.SequenceEqual(right);
        }

        private static string ArtistFromAddress(string address)
        {
            Uri url;
            if(!Uri.TryCreate(address,UriKind.Absolute,out url))return null;
            string host=url.DnsSafeHost.ToLowerInvariant();
            string[] parts=Uri.UnescapeDataString(url.AbsolutePath).Trim('/').Split('/');
            if((host=="gtptabs.com"||host.EndsWith(".gtptabs.com"))&&parts.Length>=4&&
                parts[0].Equals("tabs",StringComparison.OrdinalIgnoreCase)&&
                !parts[1].Equals("download",StringComparison.OrdinalIgnoreCase))return parts[2].Replace('-', ' ');
            if((host=="gotabs.com"||host.EndsWith(".gotabs.com")||
                host=="guitartabsexplorer.com"||host.EndsWith(".guitartabsexplorer.com"))&&parts.Length>=2)
                return parts[0].Replace('-', ' ');
            return null;
        }

        private static string WithoutArtist(string title, string artist)
        {
            if(String.IsNullOrWhiteSpace(artist))return title;
            int first=title.IndexOf(" - ",StringComparison.Ordinal);
            if(first>0&&SameArtist(title.Substring(0,first),artist))return title.Substring(first+3).Trim();
            int last=title.LastIndexOf(" - ",StringComparison.Ordinal);
            if(last>0&&SameArtist(title.Substring(last+3),artist))return title.Substring(0,last).Trim();
            int by=title.LastIndexOf(" by ",StringComparison.OrdinalIgnoreCase);
            if(by>0&&SameArtist(title.Substring(by+4),artist))return title.Substring(0,by).Trim();
            return title;
        }

        private static string MusicFileStem(string title, string address)
        {
            string name=Regex.Replace(WebUtility.HtmlDecode(title??String.Empty),@"\s+"," ").Trim();
            string artist=ArtistFromAddress(address);
            Uri url;
            bool structured=Uri.TryCreate(address,UriKind.Absolute,out url)&&
                Regex.IsMatch(url.DnsSafeHost,@"(?:^|\.)(?:gtptabs\.com|guitarprotabs\.org|tabfan\.com|raw\.githubusercontent\.com|musicnotes\.com)$",RegexOptions.IgnoreCase);
            if(structured)
            {
                Match credit=Regex.Match(name,@"^(?<artist>[^—–]+?)\s+[—–]\s+(?<song>.+)$");
                if(credit.Success&&!credit.Groups["artist"].Value.Contains(" - "))
                {
                    artist=credit.Groups["artist"].Value;
                    name=credit.Groups["song"].Value.Trim();
                }
            }
            name=WithoutArtist(name,artist);
            name=Regex.Replace(name,@"\s+-\s+(?:PDF|MusicXML|MuseScore)\s+[—–]\s+full score$",String.Empty,RegexOptions.IgnoreCase).Trim();
            string withoutFormat=Regex.Replace(name,@"(?:\s+-\s+|\s+)(?:Guitar Pro Tabs?|Guitar Tab|Tab text|Chord chart)$",String.Empty,RegexOptions.IgnoreCase).Trim();
            if(withoutFormat.Length>0)name=withoutFormat;
            name=Regex.Replace(name,@"[^\p{L}\p{N} _().-]"," ");
            name=Regex.Replace(name,@"\s+"," ").Trim(' ','.');
            if(name.Length>90)name=name.Substring(0,90).Trim(' ','.');
            if(name.Length==0)name="Song";
            if(Regex.IsMatch(name,@"^(?:CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])(?:\.|$)",RegexOptions.IgnoreCase))name="Song "+name;
            return name;
        }

        public static string Save(SongDownloadPage page, string title, string folder, bool pageText)
        {
            byte[] bytes = pageText ? new UTF8Encoding(false).GetBytes(page.ChartText ?? "") : page.FileBytes;
            string extension = pageText ? ".txt" : page.Extension;
            if (bytes == null || bytes.Length == 0 || extension == null) throw new IOException("No supported music was available to save.");
            if(!MusicFileExtensions.Contains(extension))throw new IOException("Unsupported music file extension.");
            Directory.CreateDirectory(folder);
            string name=MusicFileStem(title,page.Url);
            extension=extension.ToLowerInvariant();
            for (int index = 1; index < 10000; index++)
            {
                string path = Path.Combine(folder, name + (index == 1 ? "" : " (" + index + ")") + extension);
                if (File.Exists(path) || File.Exists(path + ".source.txt")) continue;
                bool created = false;
                try
                {
                    using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write)) { created = true; output.Write(bytes, 0, bytes.Length); }
                }
                catch { if (created && File.Exists(path)) File.Delete(path); throw; }
                try
                {
                    File.WriteAllText(path + ".source.txt", "Source: " + page.Url + "\r\nMaterial: " + page.Material +
                        (pageText ? "\r\nText extracted by the reader from the source page.\r\n" : "\r\nOriginal downloaded file bytes.\r\n") +
                        "The file's notation still needs to be checked by the reader.\r\n");
                }
                catch (IOException) { } // The music file was saved successfully even if the optional source note fails.
                catch (UnauthorizedAccessException) { }
                return path;
            }
            throw new IOException("Too many files with the same song name in this folder.");
        }
    }
}
