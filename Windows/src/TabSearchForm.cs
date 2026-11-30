using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace AccessibleGuitarTabReader
{
    /// <summary>
    /// Search-result titles and source links stay separate from imported music.
    /// This window never asks for, receives, or saves a tab-site password.
    /// </summary>
    public sealed partial class TabSearchForm : EscapeDialog
    {
        private sealed class TabSource
        {
            public readonly string Name;
            public readonly string Domain;
            public readonly string BrowseUrl;
            public readonly string SignInUrl;
            public readonly string SearchExplanation;
            public readonly string ReadingExplanation;
            public readonly bool DirectSearch;

            public TabSource(string name, string domain, string browseUrl, string signInUrl,
                             string searchExplanation, string readingExplanation, bool directSearch)
            {
                Name = name;
                Domain = domain;
                BrowseUrl = browseUrl;
                SignInUrl = signInUrl;
                SearchExplanation = searchExplanation;
                ReadingExplanation = readingExplanation;
                DirectSearch = directSearch;
            }

            public override string ToString()
            {
                if (Domain == "ultimate-guitar.com") return Name + Loc.T(" — website search; tab and chord pages");
                if (Domain == "guitar-pro.com") return Name + Loc.T(" — website catalog; protected scores");
                if (Domain == "musicnotes.com") return Name + Loc.T(" — paid arrangements; check PDF access");
                if (TabSearchForm.IsBrowserOnly(this)) return Name + Loc.T(" — website or member library");
                if (Domain == "gtptabs.com" || Domain == "guitarprotabs.org") return Name + Loc.T(" — Guitar Pro files");
                if (Domain == "tabfan.com" || Domain == "chordlines.com") return Name + Loc.T(" — chord charts");
                if (Domain == "guitaralliance.net" || Domain == "classicalguitarshed.com" || Domain == "sixstringfingerpicking.com") return Name + Loc.T(" — PDF tabs");
                return Name + Loc.T(" — text tabs or chords");
            }
        }

        private sealed class TabLink
        {
            public TabSource Source;
            public string Title;
            public string Url;
            public string Kind;
            public string Access;
            public string Reading;
            public string ContentType = "Type unconfirmed";
            public bool TypeFromListing, ImportVerified;
            public string CheckedExtension;
            // Browser navigation rows are separate from playable music.
            public bool BrowserOnly;
            public string AccessType = "Access unconfirmed";
            public string DownloadFailure;

            public override string ToString()
            {
                if (BrowserOnly) return Loc.T("Website page, no imported score — ") + Title + " — " + Source.Name + Loc.T(". Enter opens browser.");
                return (ImportVerified?Loc.T("Checked music - ")+Loc.T(SongDownloads.MusicFormatLabel(CheckedExtension))+" - ":"") + (String.IsNullOrEmpty(DownloadFailure) ? "" : Loc.T("Download failed — ")) + Loc.T(ContentType) + (TypeFromListing && ContentType != "Type unconfirmed" ? Loc.T(" (source listing)") : "") + ": " + Title + " — " + Loc.T(AccessType) + " — " + Source.Name +
                    (SongDownloads.IsFileAddress(Url) ? Loc.T(" — file link") : Loc.T(" — page; check download or text"));
            }
        }

        private static readonly TabSource[] Sources = new TabSource[]
        {
            new TabSource("TabFan", "tabfan.com", "https://www.tabfan.com/", null, "Public selectable chord charts.", "Checked pages supply chord positions, not picking tab. Practice counts may be inferred.", false),
            new TabSource("GuitarTabs.cc", "guitartabs.cc", "https://www.guitartabs.cc/", null, "Selectable tab text imported through this reader.", "Read text from page imports actual text. Check each imported chart for complete positions and sections.", false),
            new TabSource("GoTabs", "gotabs.com", "https://www.gotabs.com/", null,
                "Public selectable tab text. Each page is checked by this reader before it appears as a result.",
                "Read the available coverage; if sections seem missing or wrong, try available AI help or ask someone who can help correct them.", false),
            new TabSource("KhmerChords", "khmerchords.com", "https://www.khmerchords.com/", null,
                "Public tab and chord pages. Each candidate is checked for importable music before it appears.",
                "If strings or sections seem wrong, try available AI help or work with a musician. Timing and full-song coverage may be uncertain.", false),
            new TabSource("GuitarAlliance", "guitaralliance.net", "https://guitaralliance.net/", null,
                "A PDF download was checked; inspect each offered file separately.",
                "A PDF may offer a part choice; rhythm and technique details can remain limited. One import does not certify a site.", false),
            new TabSource("Musicnoteslib", "musicnoteslib.com", "https://musicnoteslib.com/", null,
                "Public text notation; separate from the paid Musicnotes publisher.",
                "Text tabs can supply fret positions, but spacing does not establish exact rhythm.", false),
            new TabSource("Musicnotes", "musicnotes.com", "https://www.musicnotes.com/", "https://www.musicnotes.com/",
                "Paid arrangements include guitar TAB and chord charts. A personal purchase does not necessarily include a PDF.",
                "For this reader, check that your selected arrangement includes a PDF download or PDF add-on. Purchase and download on Musicnotes, then choose Open downloaded file here.", false),
            new TabSource("Blue Morris", "bluemorris.com", "https://www.bluemorris.com/", null,
                "Creator lessons include fingerstyle arrangements and, on some pages, free PDF tabs.",
                "Download and open checks the page for a linked PDF. The app verifies the response before saving it.", false),
            new TabSource("GuitarTabsExplorer", "guitartabsexplorer.com",
                "https://www.guitartabsexplorer.com/", null,
                "Public text tabs and chord charts. Some artist names are indexed surname first.",
                "Open the song page and copy its chart. A tab shows string and fret positions; a chord chart may have no picking or strumming pattern.", false),
            new TabSource("GuitarProTabs", "guitarprotabs.org",
                "https://guitarprotabs.org/", null,
                "Song pages list downloadable Guitar Pro arrangements.",
                "Use the song page's Download link, then Open downloaded file. Choose a single acoustic or lead guitar part in the reader.", false),
            new TabSource("Cifra Club", "cifraclub.com",
                "https://www.cifraclub.com/", null,
                "Song pages include chord charts, text tabs, and lessons. Check the actual notation on the selected page.",
                "Copy selectable chart text. Chord names alone do not establish a picking or strumming pattern.", false),
            new TabSource("E-Chords", "e-chords.com",
                "https://www.e-chords.com/", null,
                "Search chord charts and text guitar tabs on E-Chords.",
                "Copy the chart or tab from the page. Confirm whether it contains fret rows or only chord names.", false),
            new TabSource("YouTube lessons", "youtube.com",
                "https://www.youtube.com/", null,
                "Look in the creator's video description for linked tabs or chord sheets.",
                "A lesson video is not itself an imported tab. Open any creator-provided chart or download link and check its format and access.", false),
            new TabSource("Ultimate Guitar", "ultimate-guitar.com",
                "https://www.ultimate-guitar.com/", "https://www.ultimate-guitar.com/",
                "The search link opens web results limited to Ultimate Guitar. Sign in from Ultimate Guitar's own website if needed.",
                "Community chord and plain tab pages may be selectable text. Pro and Official scores may need a subscription, and importing those interactive scores has not been verified.", false),
            new TabSource("Songsterr", "songsterr.com",
                "https://www.songsterr.com/", "https://www.songsterr.com/signin",
                "This source opens a song and artist search on Songsterr.",
                "Interactive score pages can be viewed there. Copying or downloading a score for this reader depends on what that page offers; do not assume that viewing it gives a file.", true),
            new TabSource("JustinGuitar", "justinguitar.com",
                "https://www.justinguitar.com/songs", "https://www.justinguitar.com/songs",
                "Open JustinGuitar song lessons in your browser. Its own library has song filters and account access.",
                "Public lessons may contain chords or a tab excerpt. Some full tabs or practice tools may require an account or subscription. Copy selectable text or open a file you are allowed to download.", false),
            new TabSource("Lauren Bateman", "laurenbateman.com",
                "https://www.laurenbateman.com/songs/", "https://www.laurenbateman.com/login",
                "Open Lauren Bateman song lessons and chord charts in your browser.",
                "Public lessons can teach chord changes and picking. Some charts are images; Lauren's FAQ says her site does not distribute PDF copies of its song chord charts. A visible lesson is not automatically an importable file.", false),
            new TabSource("ChordLines", "chordlines.com",
                "https://www.chordlines.com/", null,
                "The search link uses a web search limited to ChordLines pages.",
                "Many public chord pages show selectable chord names above lyrics. With no printed beat timing, this reader supplies a practice count and labels it as inferred.", false),
            new TabSource("GTPtabs downloads", "gtptabs.com",
                "https://gtptabs.com/", null,
                "The search link opens web results limited to GTPtabs. A song page can offer a downloadable Guitar Pro file.",
                "GTPtabs lists free downloadable Guitar Pro files, including GP3 and GPX examples. Download one from its song page, then choose Open downloaded file here. A listing alone does not prove that this reader interpreted that particular score correctly.", false),
            new TabSource("Guitar Pro mySongBook", "guitar-pro.com",
                "https://www.guitar-pro.com/tabs", "https://www.guitar-pro.com/login",
                "The search link opens web results limited to Guitar Pro's site. Its mySongBook catalog has an artist or song search box.",
                "The separate free tabs pack may include downloadable Guitar Pro files. The mySongBook subscription catalog itself says its protected scores cannot be exported or saved for this reader; its Free Tab of the Day is for use in Guitar Pro.", false)
        };

        private static readonly TabSource[] TeacherSources = {
            new TabSource("Classical Guitar Shed - free PDF tabs", "classicalguitarshed.com", "https://classicalguitarshed.com/free-guitar-sheet-music/",null,"Search the teacher's actual free score library.","Free lesson PDFs are offered only after their current file passes import. Classical repertoire; no promise of pop-song coverage.",false),
            new TabSource("Six String Fingerpicking - free PDF tabs", "sixstringfingerpicking.com", "https://sixstringfingerpicking.com/fingerpicking-songs/",null,"Search actual lesson pages, then check for a free downloadable PDF.","Some lessons sell their tabs elsewhere. Only a free file that passes import is listed; a free video alone is not a free tab.",false)
        };

        private static readonly TabSource[] BrowserDownloadSources = {
            new TabSource("GuitarLessons365 - lessons and selected free PDFs", "guitarlessons365.com", "https://guitarlessons365.com/song-lessons/",null,"Song lessons and classical tab scores; most copyrighted song lessons have no downloadable tab.","Look above the lesson videos for an actual PDF link. Technique lessons and classical pieces may supply free PDFs.",false),
            new TabSource("TrueFire - member downloads", "truefire.com", "https://truefire.com/dashboard", "https://truefire.com/dashboard","Open your own course library in the browser; account contents are not searched by SpeakTab.","Course asset availability depends on the lesson and your access.",false),
            new TabSource("Guitareo / Musora - member resources", "musora.com", "https://www.musora.com/login", "https://www.musora.com/login","Open your membership in the browser; account contents are not searched by SpeakTab.","Downloadable lesson resources are separate from licensed on-screen-only songs.",false),
            new TabSource("Guitar Alliance - PDF download library", "guitaralliance.com", "https://guitaralliance.com/instant-song-library-download-center/",null,"Open the provider's PDF download library and check the current file. Some lesson links may be unavailable.","An offered PDF may import or need recovery. A file link does not certify musical accuracy.",false)
        };

        private readonly TextBox artistBox;
        private readonly TextBox songBox;
        private readonly ComboBox sourceBox;
        private readonly ComboBox formatBox;
        private readonly ListBox linksBox;
        private readonly TextBox detailsBox;
        private readonly TextBox statusBox;
        private readonly Button signInButton;
        private readonly Button downloadButton, aiSelectedButton, cancelDownloadButton;
        private readonly bool allMusicMode;
        private bool searchOnShow;
        private CancellationTokenSource downloadPending;
        private readonly Dictionary<string, string> failedDownloads = new Dictionary<string, string>(StringComparer.Ordinal);
        private int searchGeneration;
        private int searchesRemaining;
        private int foundCount;
        private int savedCount;
        private int failedCount;
        private int hiddenCount;
        private readonly HashSet<string> resultUrls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private sealed class SearchBatch
        {
            public readonly List<TabLink> Links = new List<TabLink>();
            public string Failure; public string Note;
        }

        private static readonly TabSource WebSource = new TabSource("Web search", "", "https://www.google.com/", null,
            "Search the wider web with the selected engine, without limiting results to this app's source list.",
            "Open a song page to check whether it contains tablature, chord names, a lesson, or a downloadable score.", false);

        public bool PasteRequested { get; private set; }
        public bool OpenFileRequested { get; private set; }
        public bool AiFileRecoveryRequested { get; private set; }
        public string DownloadedFilePath { get; private set; }
        internal Func<string, CancellationToken, Task<SongDownloadPage>> InspectPageForTest;
        internal Func<SongDownloadPage, string, bool, string> SavePageForTest;
        internal Func<int, CancellationToken, Task<string>> OpenScoreCatalogueForTest;

        public TabSearchForm(ChatGptPlanClient connection = null, string preferredModel = null, bool allMusic = false)
        {
            connectedPlan=connection??new ChatGptPlanClient();preferredSearchModel=preferredModel;
            allMusicMode=allMusic;
            Text = Loc.T(allMusic ? "Find music" : "Find song tabs and chord charts");
            AccessibleName = Text;
            AccessibleDescription = Loc.T(allMusic
                ? "Search tabs, chord charts and notation scores by artist or title. Checked music opens in SpeakTab; labeled website results open in your browser."
                : "Find guitar tabs and chord charts. Checked files and selectable chart text open in SpeakTab; website-only results open in your browser.");
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(880, 680);
            Size = new Size(1020, 850);
            Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Dpi;
            KeyPreview = true;
            KeyDown += OnWindowKeyDown;

            TableLayoutPanel outer = new TableLayoutPanel();
            outer.Dock = DockStyle.Fill;
            outer.Padding = new Padding(14);
            outer.ColumnCount = 1;
            outer.RowCount = 8;
            outer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            outer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            outer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            outer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            outer.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            outer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            outer.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            outer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(outer);

            Label intro = new Label();
            intro.AutoSize = true;
            intro.MaximumSize = new Size(900, 0);
            intro.Text = Loc.T(allMusic
                ? "Enter an artist or composer, a title, or both, then choose Search now. Source filter can narrow the search. Checked music can open in SpeakTab; a Website page opens only in your browser and has not been downloaded."
                : "Enter a song title or artist, choose a Source when useful, then choose Search now. This search focuses on tabs and chord charts. Checked music can open in SpeakTab; a Website page opens only in your browser. Copy selectable tab or chord text and use Paste page text (Ctrl+Shift+V) if no file is offered.");
            outer.Controls.Add(intro, 0, 0);

            TableLayoutPanel fields = new TableLayoutPanel();
            fields.AutoSize = true;
            fields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            fields.Dock = DockStyle.Top;
            fields.ColumnCount = 2;
            fields.RowCount = 5;
            for (int row = 0; row < 5; row++) fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fields.RowStyles[4] = new RowStyle(SizeType.Absolute, 84F);
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            outer.Controls.Add(fields, 0, 1);

            fields.Controls.Add(FieldLabel(allMusic ? "&Artist or composer, optional:" : "&Artist, optional:"), 0, 0);
            fields.Controls.Add(FieldLabel(allMusic ? "Piece or song &title, optional:" : "&Song title, optional:"), 1, 0);
            artistBox = SearchBox(allMusic ? "Artist or composer to search for" : "Artist to search for");
            songBox = SearchBox(allMusic ? "Piece or song title to search for" : "Song title to search for");
            fields.Controls.Add(artistBox, 0, 1);
            fields.Controls.Add(songBox, 1, 1);
            fields.Controls.Add(FieldLabel("&Source filter:"), 0, 2);
            sourceBox = new ComboBox();
            sourceBox.Dock = DockStyle.Fill;
            sourceBox.DropDownStyle = ComboBoxStyle.DropDownList;
            sourceBox.AccessibleName = Loc.T("Source filter");
            sourceBox.AccessibleDescription = Loc.T(allMusic
                ? "All music sources is selected. Search now checks tab sources and OpenScore notation collections together. Choose a named source later to narrow a search."
                : "Choose a source. Each name says whether it offers Guitar Pro files, PDF tabs, text charts, or website pages. GTPtabs is the default for Guitar Pro files.");
            if(allMusic)sourceBox.Items.Add("All music sources");
            sourceBox.Items.Add(Source("GTPtabs downloads"));
            foreach (TabSource source in Sources) if (source.Domain!="gtptabs.com" && (SupportsImport(source) || IsBrowserOnly(source))) sourceBox.Items.Add(source);
            foreach (TabSource source in TeacherSources) sourceBox.Items.Add(source);
            foreach (TabSource source in BrowserDownloadSources) sourceBox.Items.Add(source);
            sourceBox.SelectedIndex = 0;
            fields.Controls.Add(sourceBox, 0, 3);
            fields.Controls.Add(FieldLabel("&Material:"), 1, 2);
            formatBox = new ComboBox();
            formatBox.Dock = DockStyle.Fill;
            formatBox.DropDownStyle = ComboBoxStyle.DropDownList;
            formatBox.AccessibleName = Loc.T("Material to find");
            formatBox.AccessibleDescription = Loc.T("All music includes tabs, chord charts and notation scores. Other choices narrow the material after the first search.");
            formatBox.Items.AddRange(new object[] { Loc.T("Tabs and chord charts"), Loc.T("Tabs only"), Loc.T("Chord charts only"), Loc.T("All music, including notation scores") });
            formatBox.SelectedIndex = allMusic ? 3 : 0;
            fields.Controls.Add(formatBox, 1, 3);
            includeUnverified=new CheckBox{Text="Only checked importable music",Checked=false,Enabled=false,Visible=false};

            FlowLayoutPanel searchActions = new FlowLayoutPanel();
            searchActions.AutoSize = true;
            searchActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            searchActions.Dock = DockStyle.Top;
            searchActions.WrapContents = true;
            Button search = ActionButton("&Search now", allMusic ? "Search tabs, chord charts and notation scores" : "Search selected tab sources and list public results", OnSearchClick);
            Button browseSource = ActionButton("&Browse selected website", "Browse selected website", OnBrowseSourceClick);
            searchActions.Controls.Add(includeUnverified);
            searchActions.Controls.Add(search);
            searchActions.Controls.Add(ActionButton("&Ultimate Guitar in browser", "Ultimate Guitar in browser", delegate {
                string artist = artistBox.Text.Trim(), song = songBox.Text.Trim(); SplitNaturalSearch(ref artist, ref song);
                string query = (artist + " " + song).Trim();
                if (query.Length == 0) { Loc.SetText(statusBox,"Enter an artist or song first."); artistBox.Focus(); return; }
                OpenUltimateGuitarDownload(UltimateGuitarSearchUrl(query));
            }));
            searchActions.Controls.Add(browseSource);
            searchActions.Controls.Add(ActionButton("AI search the web", "Explicit AI web discovery with actual song and import checks; normal search does not use general engines",delegate { SearchWithAi(false,true); }));
            if(!allMusic)searchActions.Controls.Add(ActionButton("AI search selected &site", "Search only the selected source with AI, then check actual free music files", delegate { SearchWithAi(false); }));
            fields.Controls.Add(searchActions, 0, 4);
            fields.SetColumnSpan(searchActions, 2);
            AcceptButton = search;

            Label linksLabel = FieldLabel("Results — Enter opens checked music in SpeakTab or a labeled website page in your browser:");
            outer.Controls.Add(linksLabel, 0, 3);
            linksBox = new ListBox();
            linksBox.Dock = DockStyle.Fill;
            linksBox.IntegralHeight = false;
            linksBox.HorizontalScrollbar = true;
            linksBox.AccessibleName = Loc.T(allMusic ? "Music results with material type and file or page access" : "Song results with material type and file or page access");
            linksBox.AccessibleDescription = Loc.T("Each row names its material and access. Enter downloads and opens checked music in SpeakTab. A row marked Website page opens only in your browser and saves no score.");
            linksBox.SelectedIndexChanged += OnLinkSelected;
            linksBox.DoubleClick += async delegate { await DownloadSelectedAsync(); };
            linksBox.KeyDown += OnResultsKeyDown;
            outer.Controls.Add(linksBox, 0, 4);

            outer.Controls.Add(FieldLabel("Selected page details, including access and import guidance:"), 0, 5);
            detailsBox = new TextBox();
            detailsBox.Dock = DockStyle.Fill;
            detailsBox.Multiline = true;
            detailsBox.ReadOnly = true;
            detailsBox.ScrollBars = ScrollBars.Vertical;
            detailsBox.AccessibleName = Loc.T("Selected page details");
            outer.Controls.Add(detailsBox, 0, 6);

            TableLayoutPanel bottom = new TableLayoutPanel();
            bottom.Dock = DockStyle.Fill;
            bottom.AutoSize = true;
            bottom.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            bottom.ColumnCount = 1;
            bottom.RowCount = 2;
            bottom.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            FlowLayoutPanel bottomActions = new FlowLayoutPanel();
            bottomActions.Dock = DockStyle.Fill;
            bottomActions.AutoSize = true;
            bottomActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            bottomActions.WrapContents = true;
            downloadButton = ActionButton("&Download and open", "Download the selected music file or save selectable chart text, then open it", async delegate { await DownloadSelectedAsync(); });
            bottomActions.Controls.Add(downloadButton);
            bottomActions.Controls.Add(ActionButton("Read text from page", "Extract actual selectable tab or chord text from this page and open it", async delegate { await DownloadSelectedAsync(true); }));
            aiSelectedButton = ActionButton("AI: find this &file", "Ask AI to find a downloadable or copyable version of the selected song", delegate { SearchWithAi(true); });
            bottomActions.Controls.Add(aiSelectedButton);
            bottomActions.Controls.Add(ActionButton("Paste page &address", "Paste a web address you found and add it to the results list", delegate { AddPageAddress(); }));
            bottomActions.Controls.Add(ActionButton("Search and import guide", "Read the steps for free files, paid charts, and website text", delegate { ShowImportGuide(); }));
            bottomActions.Controls.Add(ActionButton("Open Songs &folder", "Open the folder containing downloaded individual music files", delegate {
                try { Directory.CreateDirectory(SongDownloads.LibraryFolder); Process.Start(new ProcessStartInfo(SongDownloads.LibraryFolder) { UseShellExecute = true }); statusBox.Text = "Songs folder: " + SongDownloads.LibraryFolder; }
                catch (Exception ex) { statusBox.Text = Loc.T("Could not open Songs folder: ") + ex.Message; statusBox.Focus(); }
            }));
            cancelDownloadButton = ActionButton("Cancel download", "Cancel the current download", delegate { if (downloadPending != null) downloadPending.Cancel(); });
            cancelDownloadButton.Enabled = false; bottomActions.Controls.Add(cancelDownloadButton);
            bottomActions.Controls.Add(ActionButton("&Open selected page", "Open the selected tab page in the system browser", OnOpenLinkClick));
            signInButton = ActionButton("Sign in on &site", "Open the provider's official sign-in page or homepage in the system browser", OnSignInClick);
            bottomActions.Controls.Add(signInButton);
            bottomActions.Controls.Add(ActionButton("Paste page &text", "Import selectable tab or chord text only; pictures and interactive players need a file instead, Control Shift V", delegate{PastePageText();}));
            bottomActions.Controls.Add(ActionButton("Read PDF or image with AI", "Recover a saved webpage PDF or image with AI; choose the file and review before sending", delegate { AiFileRecoveryRequested=true; DialogResult=DialogResult.OK; Close(); }));
            bottomActions.Controls.Add(ActionButton("Open downloaded &file", "Choose a downloaded PDF, Guitar Pro, MuseScore, MusicXML, or text file", OnOpenFileClick));
            bottomActions.Controls.Add(ActionButton("Read downloaded &sheet music", "Read a purchased piano or classical PDF, scanned sheet, or MusicXML score", delegate { using (var sheet = new SheetMusicReaderForm()) sheet.ShowDialog(this); }));
            Button close = ActionButton("&Close", "Close tab search", delegate { Close(); });
            bottomActions.Controls.Add(close);
            bottom.Controls.Add(bottomActions, 0, 0);
            statusBox = new TextBox();
            statusBox.ReadOnly = true;
            statusBox.Multiline = true;
            statusBox.ScrollBars = ScrollBars.Vertical;
            statusBox.Height = 70;
            statusBox.Dock = DockStyle.Fill;
            statusBox.AccessibleName = Loc.T(allMusic ? "Music search status" : "Tab search status");
            bottom.Controls.Add(statusBox, 0, 1);
            outer.Controls.Add(bottom, 0, 7);

            sourceBox.SelectedIndexChanged += OnSourceFilterChanged;
            foreach(var failure in SearchFailureCache.Load())failedDownloads[failure.Key]=failure.Value;
            OnLinkSelected(this,System.EventArgs.Empty);
            statusBox.Text=Loc.T(allMusic
                ? "Enter an artist or composer, a title, or both, then Search now. The first search checks tabs, chord charts and notation scores. Ctrl+L moves to results."
                : "GTPtabs Guitar Pro files selected. Enter the song and artist, then Search now. Choose another source for PDF tabs, text charts, or website pages. Ctrl+Shift+V opens Paste page text.");
            Shown += delegate {
                artistBox.Focus();
                if (searchOnShow)
                {
                    searchOnShow = false;
                    BeginInvoke((MethodInvoker)delegate { if (!IsDisposed) StartSiteSearch(null); });
                }
            };
            FormClosed += delegate { if (downloadPending != null) downloadPending.Cancel(); StopSiteSearch(); };
        }

        public void SetSongTitle(string title)
        {
            if(!String.IsNullOrWhiteSpace(title))songBox.Text=title.Replace('_',' ').Replace('-',' ').Trim();
        }

        public void SetSearchTerms(string artist, string song, bool startOnShow)
        {
            artistBox.Text = (artist ?? String.Empty).Trim();
            songBox.Text = (song ?? String.Empty).Trim();
            searchOnShow = startOnShow && (artistBox.TextLength > 0 || songBox.TextLength > 0);
        }

        private static bool IsBrowserOnly(TabSource source)
        {
            return source != null && (source.Domain == "ultimate-guitar.com" ||
                source.Domain == "guitar-pro.com" || source.Domain=="bluemorris.com" || source.Domain=="truefire.com" || source.Domain=="musora.com" || source.Domain=="guitaralliance.com" || source.Domain=="justinguitar.com" || source.Domain=="laurenbateman.com" || source.Domain=="guitarlessons365.com");
        }

        private void OnSourceFilterChanged(object sender, EventArgs e)
        {
            // Old rows belong to the old filter. In particular, a selected
            // Ultimate Guitar row must not hijack Guitar Pro's sign-in button.
            StopSiteSearch();
            searchGeneration++;
            searchesRemaining = foundCount = savedCount = failedCount = hiddenCount = 0;
            searchNotes.Clear(); resultUrls.Clear(); linksBox.Items.Clear();
            OnLinkSelected(this, EventArgs.Empty);
            TabSource selected = sourceBox.SelectedItem as TabSource;
            if (selected == null) Loc.SetText(statusBox, Loc.T("All music sources selected. Enter an artist or composer, a title, or both, then press Search now."));
            else if (selected.Domain == "guitar-pro.com") Loc.SetText(statusBox, "Guitar Pro mySongBook website selected. Search now opens its song catalog in your browser. Protected catalog scores are not imported directly.");
            else statusBox.Text = Loc.T("Source selected: ") + selected + Loc.T(". ") + Loc.T(selected.SearchExplanation) + Loc.T(" Enter a song or artist and press Search now.");
        }

        private static Label FieldLabel(string value)
        {
            Label label = new Label();
            label.Text = Loc.T(value);
            label.AutoSize = true;
            label.Margin = new Padding(3, 7, 3, 4);
            return label;
        }

        private static TextBox SearchBox(string accessibleName)
        {
            TextBox box = new TextBox();
            box.Dock = DockStyle.Fill;
            box.AccessibleName = Loc.T(accessibleName);
            box.Margin = new Padding(3, 0, 8, 6);
            return box;
        }

        private static Button ActionButton(string text, string accessibleName, EventHandler click)
        {
            Button button = new Button();
            button.Text = Loc.T(text);
            button.AutoSize = true;
            button.MinimumSize = new Size(135, 34);
            button.AccessibleName = Loc.T(accessibleName);
            button.Click += click;
            return button;
        }

        private static TabSource Source(string name)
        {
            foreach (TabSource source in Sources)
                if (source.Name == name) return source;
            throw new ArgumentException("Unknown tab source: " + name);
        }

        private void OnBrowseSourceClick(object sender, EventArgs e)
        {
            TabSource source = sourceBox.SelectedItem as TabSource;
            if (source == null)
            {
                Loc.SetText(statusBox, Loc.T("Choose a website in Source filter, then choose Browse selected website."));
                sourceBox.Focus();
                return;
            }
            OpenBrowser(source.BrowseUrl, source.Name);
        }

        private void OnSearchClick(object sender, EventArgs e)
        { StartSiteSearch(null); }
        private bool AddResult(TabLink link)
        {
            if(!link.ImportVerified)return false;
            if (IsKnownIncompleteSource(link.Url)) return false;
            if (!resultUrls.Add(link.Url.TrimEnd('/'))) return false;
            string failure;
            if (failedDownloads.TryGetValue(DownloadKey(link.Url), out failure)) link.DownloadFailure = failure;
            int insert=linksBox.Items.Count;
            if(formatBox.SelectedIndex!=2)
                for(int i=0;i<linksBox.Items.Count;i++){
                    var prior=linksBox.Items[i] as TabLink;
                    if(prior!=null && (prior.BrowserOnly || SongDownloads.MusicFormatPriority(link.CheckedExtension)>SongDownloads.MusicFormatPriority(prior.CheckedExtension))){insert=i;break;}
                }
            linksBox.Items.Insert(insert,link);
            return true;
        }

        private static string DownloadKey(string url)
        {
            Uri address;
            return Uri.TryCreate(url, UriKind.Absolute, out address) ? new UriBuilder(address) { Fragment = "" }.Uri.AbsoluteUri.TrimEnd('/') : url;
        }

        private bool HasFailedDownload(string url) { return failedDownloads.ContainsKey(DownloadKey(url)); }

        private int NextDownloadResult()
        {
            for (int step = 1; step < linksBox.Items.Count; step++)
            {
                int index = (linksBox.SelectedIndex + step) % linksBox.Items.Count;
                if (!HasFailedDownload(((TabLink)linksBox.Items[index]).Url)) return index;
            }
            return -1;
        }

        private static bool MatchesQuery(string text, string query)
        {
            text = Regex.Replace(text.ToLowerInvariant(), "[^\\p{L}\\p{N}]+", " ");
            int approximate = 0, exact = 0;
            foreach (Match word in Regex.Matches(query.ToLowerInvariant(), "[\\p{L}\\p{N}]+"))
                if (Regex.IsMatch(text, "\\b" + Regex.Escape(word.Value) + "\\b")) exact++;
                else
                {
                    bool close = false;
                    if (word.Length >= 8) foreach (string actual in text.Split(' '))
                        if (actual.Length >= 8 && Math.Abs(actual.Length - word.Length) <= 2 && WordDistance(actual, word.Value) <= 2) { close = true; break; }
                    if (!close || ++approximate > 1) return false;
                }
            if (approximate > 0 && exact == 0) return false;
            return true;
        }

        private static bool MatchesFormat(string type, int format)
        {
            return (format == 0 && (type=="Tab" || type=="Chord chart" || type=="Tab and chords" || type=="Type unconfirmed")) || (format == 1 && (type == "Tab" || type == "Tab and chords")) ||
                (format == 2 && (type == "Chord chart" || type == "Tab and chords")) ||
                (format == 3 && type != "Lesson" && type != "Search page");
        }

        private static string ClassifyListing(string title, string url)
        {
            Uri uri;
            string path = Uri.TryCreate(url, UriKind.Absolute, out uri) ? uri.AbsolutePath : "";
            if (uri != null && uri.Host.EndsWith("gtptabs.com") && Regex.IsMatch(path, @"^/tabs/\d+/[^/]+/[^/]+\.html$")) return "Tab";
            if (Regex.IsMatch(path, @"(?:/|-)(?:chords?|acordes)(?:[-/]|$)", RegexOptions.IgnoreCase)) return "Chord chart";
            if (Regex.IsMatch(path, @"-tabs?(?:-\d+)?/?$", RegexOptions.IgnoreCase)) return "Tab";
            bool chords = Regex.IsMatch(title, @"\bchords?\b", RegexOptions.IgnoreCase);
            bool tab = Regex.IsMatch(title, @"\b(?:tabs?|tablature|gp[345x]|guitar pro)\b", RegexOptions.IgnoreCase);
            if (chords && !tab) return "Chord chart";
            if (tab && !chords) return "Tab";
            return "Type unconfirmed";
        }

        private static string MusicSearchTerms(string query, int format)
        {
            return query + (format == 1 ? " guitar tab" : format == 2 ? " guitar chords" : " guitar (tab OR chords)");
        }

        private static string EngineUrl(string engine, string query)
        {
            string prefix = engine == "DuckDuckGo" ? "https://duckduckgo.com/?q=" :
                "https://www.google.com/search?q=";
            return prefix + Uri.EscapeDataString(query);
        }

        private void UpdateSearchStatus()
        {
            if (searchPending != null && searchPending.IsCancellationRequested && !searchDeadlineNoted)
            {
                searchDeadlineNoted = true;
                searchNotes.Add(Loc.T("Public lookup stopped after ")+(allMusicMode?"45":"30")+Loc.T(" seconds. Browser search and any already found results remain available."));
            }
            int browserRows = 0;
            foreach (object row in linksBox.Items)
            {
                TabLink link = row as TabLink;
                if (link != null && link.BrowserOnly) browserRows++;
            }
            statusBox.Text = SearchStatus(savedCount, foundCount, failedCount, searchesRemaining,
                hiddenCount, browserRows) + "\r\n" + String.Join("\r\n", searchNotes.ToArray());
        }

        private string SearchStatus(int saved, int live, int failed, int remaining, int hidden,
            int browserRows)
        {
            int total = saved + live;
            string text = String.Format(Loc.T(total == 1 ? "{0} import-checked music result." : "{0} import-checked music results."), total);
            if (browserRows > 0) text += " " + String.Format(Loc.T(browserRows == 1 ? "{0} browser search option ready now." : "{0} browser search options ready now."), browserRows);
            if (remaining > 0) text += " " + String.Format(Loc.T(remaining == 1 ? "Still checking {0} search source." : "Still checking {0} search sources."), remaining);
            if (failed > 0) text += " " + String.Format(Loc.T("{0} lookups were incomplete or unavailable; details follow."), failed);
            if (remaining == 0 && total == 0)
                text += " " + Loc.T(allMusicMode
                    ? "No importable music was confirmed. Nothing was downloaded and no website was opened. Check the spelling or choose a labeled Website page result. A failed lookup does not mean the music is unavailable; details follow."
                    : "No importable music was confirmed. Nothing was downloaded and no website was opened. Check the artist and title spelling, try Guided search with AI, or explicitly choose Ultimate Guitar in browser. A failed lookup does not mean the song is unavailable; details follow.");
            if (hidden > 0) text += " " + String.Format(Loc.T("{0} candidate pages were excluded by the song match, material, access, incomplete coverage or import checks."), hidden);
            text += " " + Loc.T("Guided search with AI is available by button. General web search is available only through AI search the web. Verified music counts are arrangements, including alternate versions.");
            return text;
        }

        private static string SearchUrl(TabSource source, string query, int format)
        {
            if (source.Domain == "ultimate-guitar.com")
                return UltimateGuitarSearchUrl(query);
            if (IsBrowserOnly(source)) return source.BrowseUrl;
            if (source.DirectSearch)
                return "https://www.songsterr.com/?inst=guitar&pattern=" + Uri.EscapeDataString(query);
            if (source.Domain == "youtube.com")
                return "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(MusicSearchTerms(query, format) + " lesson");
            return source.BrowseUrl;
        }

        internal static string UltimateGuitarSearchUrl(string query)
        {
            return "https://www.ultimate-guitar.com/search.php?search_type=title&value=" +
                Uri.EscapeDataString((query ?? String.Empty).Trim());
        }

        private static bool InDomain(string host, string domain)
        {
            return host.Equals(domain, StringComparison.OrdinalIgnoreCase) ||
                host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase);
        }

        private void OnLinkSelected(object sender, EventArgs e)
        {
            TabLink link = linksBox.SelectedItem as TabLink;
            if (link == null)
            {
                TabSource selectedSource = sourceBox.SelectedItem as TabSource;
                if (selectedSource==null) Loc.SetText(detailsBox, "All music sources. Search now checks tabs, chord charts and OpenScore notation files. Other notation websites appear as labeled website rows.");
                else detailsBox.Text = Loc.T(selectedSource.SearchExplanation)+"\r\n\r\n"+SourceDownloadHelp(selectedSource);
                signInButton.Enabled = selectedSource != null && !String.IsNullOrEmpty(selectedSource.SignInUrl);
                downloadButton.Enabled = aiSelectedButton.Enabled = false;
                return;
            }
            if (link.BrowserOnly)
            {
                detailsBox.Text = link.Title + "\r\n" + Loc.T(link.Reading) + "\r\n" +
                    Loc.T("Address: ") + link.Url + Loc.T("\r\nPress Enter or Alt+D to open this website page in your browser. No score or tab is opened or saved in SpeakTab.");
                signInButton.Enabled = !String.IsNullOrEmpty(link.Source.SignInUrl);
                downloadButton.Enabled = true;
                Loc.SetText(downloadButton, "Open source in browser (&D)");
                aiSelectedButton.Enabled = true;
                return;
            }
            detailsBox.Text = (String.IsNullOrEmpty(link.DownloadFailure) ? "" : Loc.T("Last download failed: ") + Loc.T(link.DownloadFailure) + Loc.T("\r\nChoose another result or AI: find this file for different links.\r\n\r\n")) + link.Title + "\r\n" +
                Loc.T("Source: ") + link.Source.Name + ".\r\n" +
                Loc.T("Link type: ") + Loc.T(link.Kind) + ".\r\n" +
                Loc.T("Material: ") + Loc.T(link.ContentType) + (link.TypeFromListing ? Loc.T(". Based on the site's title or address; page contents have not been verified.") : Loc.T(".")) + "\r\n" +
                Loc.T("Access: ") + Loc.T(link.Access) + "\r\n" +
                Loc.T("Access label: ") + Loc.T(link.AccessType) + Loc.T(". For AI and live listings, verify current terms on the source page.\r\n") +
                Loc.T("Reading: ") + Loc.T(link.Reading) + "\r\n" +
                Loc.T("Source guidance: ") + Loc.T(link.Source.SearchExplanation) + "\r\n" + SourceDownloadHelp(link.Source)+"\r\n" +
                Loc.T("Address: ") + link.Url + "\r\n" +
                Loc.T("Download and open checks the file or looks for download links and selectable notation on the page. AI: find this file can find alternatives. ") +
                Loc.T("Files are saved individually in: ") + SongDownloads.LibraryFolder;
            signInButton.Enabled = !String.IsNullOrEmpty(link.Source.SignInUrl);
            downloadButton.Enabled = downloadPending == null;
            Loc.SetText(downloadButton, link.AccessType == "Paid" || link.AccessType == "Account required" ? "View access or purchase page (&D)" : String.IsNullOrEmpty(link.DownloadFailure) ? "&Download and open" : "Retry this &download");
            aiSelectedButton.Enabled = downloadPending == null;
        }

        private string CurrentQuery()
        { return (artistBox.Text.Trim() + " " + songBox.Text.Trim()).Trim(); }

        private async void SearchWithAi(bool selectedPage, bool widerWeb=false)
        {
            if (downloadPending != null) return;
            TabLink selected = selectedPage ? linksBox.SelectedItem as TabLink : null;
            string query = selected == null ? CurrentQuery() : selected.Title;
            if (query.Length == 0) { Loc.SetText(statusBox, Loc.T("Enter an artist or song, or select a page first.")); artistBox.Focus(); return; }
            // Old feed callbacks must not overwrite the AI's results or status.
            StopSiteSearch(); searchGeneration++; searchesRemaining = 0;
            int verificationGeneration=searchGeneration;
            var chosenSource = widerWeb ? null : sourceBox.SelectedItem as TabSource;
            using (var ai = new AiSongSearchForm(query, formatBox.Text, selected == null ? null : selected.Url,
                selectedPage || chosenSource == null ? null : chosenSource.Domain, failedDownloads.Keys))
            {
                if (ai.ShowDialog(this) != DialogResult.OK || ai.Results == null) return;
                linksBox.Items.Clear(); resultUrls.Clear();
                savedCount = foundCount = failedCount = hiddenCount = 0;
                if (selected != null) { if (!HasFailedDownload(selected.Url) && AddResult(selected)) savedCount++; }
                // AI results are freshly checked below; historical saved examples are not promoted here.
                int added = 0, filtered = 0, rejectedAccess = 0, rejectedMaterial = 0, rejectedSong = 0;
                var candidates=new List<TabLink>();
                foreach (var hit in ai.Results)
                {
                    if (!SearchSourcePolicy.CanTryImport(hit.Url) || IsKnownIncompleteSource(hit.Url) || HasFailedDownload(hit.Url)) { filtered++; rejectedAccess++; continue; }
                    if (!MatchesFormat(hit.Material, formatBox.SelectedIndex)) { filtered++; rejectedMaterial++; continue; }
                    if (selected == null && !MatchesRequestedSong(hit.Title, hit.Url, artistBox.Text.Trim(), songBox.Text.Trim())) { filtered++; rejectedSong++; continue; }
                    string host = new Uri(hit.Url).Host;
                    if(chosenSource!=null && !InDomain(host,chosenSource.Domain)){filtered++;continue;}
                    var source = new TabSource(host, host, hit.Url, null, "Cited source from AI web search.", "Check this file or page using Download and open.", false);
                    var link = new TabLink { Source = source, Url = hit.Url, Title = String.IsNullOrWhiteSpace(hit.Title) ? host : hit.Title,
                        Kind = "AI web search source", ContentType = hit.Material, TypeFromListing = true,
                        AccessType = hit.AccessType ?? "Access unconfirmed",
                        Access = Loc.T("AI description, not a completed download: ") + hit.Access,
                        Reading = Loc.T("Download and open checks the response before saving. A tab listing does not establish a complete picking arrangement or exact strumming rhythm.") };
                    candidates.Add(link);
                }
                Loc.SetText(statusBox,"Checking actual files and chart text. Unusable, paid and blocked results are hidden by default.");
                searchPending=new CancellationTokenSource();
                foreach(var item in await CheckCandidatesAsync(candidates,searchPending.Token)){if(IsDisposed || verificationGeneration!=searchGeneration)return;if(AddResult(item)){foundCount++;added++;}}
                filtered+=candidates.Count-added;
                if(IsDisposed || verificationGeneration!=searchGeneration)return;
                statusBox.Text = Loc.T("AI returned ") + ai.Results.Count + Loc.T(" sourced pages; ") + added + Loc.T(" passed the current usability filter and were added. ") +
                    (filtered > 0 ? filtered + Loc.T(" were excluded because they already failed, did not match the material filter, or came from an unavailable import source. ") : "") +
                    Loc.T("Rejected before import: ") + rejectedAccess + Loc.T(" access/source or prior failures, ") + rejectedMaterial + Loc.T(" material filter, ") + rejectedSong + Loc.T(" artist/title mismatch. ") +
                    (candidates.Count - added) + Loc.T(" candidate pages failed actual import checks. ") +
                    (added==0?Loc.T("No usable result passed these checks; that is not proof the song is unavailable. Try Search now for direct public-source checks, review spelling, or paste readable page text with Ctrl+Shift+V."):Loc.T("Select checked music and press Enter or Alt+D to download and open."))+Loc.T(" No music has been saved yet.");
                if (added > 0) linksBox.SelectedIndex = linksBox.Items.Count - added;
                linksBox.Focus();
            }
        }

        private async void AddPageAddress()
        {
            if (downloadPending != null) return;
            using (var dialog = new EscapeDialog { Text = "Add a page or file address", AccessibleName = "Add a music page or file address", Size = new Size(800, 230), StartPosition = FormStartPosition.CenterParent, Font = Font })
            {
                var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) }; dialog.Controls.Add(panel);
                panel.Controls.Add(new Label { Text = "Paste the HTTPS address you found. It will become a selectable row; Download and open checks it for a file or chart text.", AutoSize = true, MaximumSize = new Size(740, 0) });
                var box = new TextBox { Dock = DockStyle.Fill, AccessibleName = "Music page or file HTTPS address" }; panel.Controls.Add(box);
                var add = new Button { Text = "Add to results", AutoSize = true, DialogResult = DialogResult.OK }; panel.Controls.Add(add); dialog.AcceptButton = add;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                string url = SongSearchAi.NormalizeUrl(box.Text.Trim());
                if (url == null) { Loc.SetText(statusBox, Loc.T("Enter a public HTTPS music-page or file address.")); statusBox.Focus(); return; }
                if (IsKnownIncompleteSource(url)) { Loc.SetText(statusBox, Loc.T("That page is marked as an excerpt or preview. Nothing was downloaded. Open its source in your browser if you want to inspect it.")); statusBox.Focus(); return; }
                string title = CurrentQuery(); if (title.Length == 0) title = new Uri(url).Host + new Uri(url).AbsolutePath;
                var supplied=new TabLink { Source=WebSource,Title=title,Url=url,Kind="Page address supplied",ContentType="Type unconfirmed",Access=Loc.T("Checking source"),Reading=Loc.T("Paste page text is available if the browser has a readable chart.") };
                using(var check=new CancellationTokenSource(TimeSpan.FromSeconds(30))){Loc.SetText(statusBox,"Checking the supplied address for usable music.");if(!await VerifyCandidateAsync(supplied,check.Token)){Loc.SetText(statusBox,"This address did not provide importable music. Open its source page and use Paste page text (Ctrl+Shift+V) if it has selectable notation.");return;}}
                if(IsDisposed)return;if(AddResult(supplied))foundCount++;
                for (int index = 0; index < linksBox.Items.Count; index++) if (((TabLink)linksBox.Items[index]).Url == url) { linksBox.SelectedIndex = index; break; }
                Loc.SetText(statusBox, Loc.T("Address added. Choose Download and open to check it.")); linksBox.Focus();
            }
        }

        private async Task DownloadSelectedAsync(bool pageTextOnly = false)
        {
            TabLink link = linksBox.SelectedItem as TabLink;
            if (link == null || downloadPending != null) return;
            if (link.BrowserOnly)
            {
                if (OpenBrowser(link.Url, link.Source.Name))
                    statusBox.Text += link.Source.Domain == "ultimate-guitar.com"
                        ? Loc.T(" Sign in on Ultimate Guitar with your membership if needed. No score was saved.")
                        : Loc.T(" This is a site-restricted browser search. No score was saved.");
                return;
            }
            if (IsKnownIncompleteSource(link.Url)) { Loc.SetText(statusBox, Loc.T("This source is marked as an excerpt or preview. Nothing was saved. Search for a complete score or open a local structured score instead.")); statusBox.Focus(); return; }
            if (link.AccessType == "Paid" || link.AccessType == "Account required")
            {
                OpenBrowser(link.Url, Loc.T("access or purchase page"));
                Loc.SetText(statusBox, Loc.T("If the browser shows selectable tab or chord text, copy it and use Paste page text (Ctrl+Shift+V). Complete any purchase or sign-in on the source site. Check that it provides a PDF, Guitar Pro, or MusicXML file. Back in this window, Tab to Open downloaded file and press Space to choose the file. To use File, Open (Ctrl+O) in the Reader, close search with Escape."));
                statusBox.Focus(); return;
            }
            StopSiteSearch(); searchGeneration++; searchesRemaining = 0;
            downloadPending = new CancellationTokenSource();
            downloadPending.CancelAfter(TimeSpan.FromMinutes(3));
            linksBox.Enabled = false;
            downloadButton.Enabled = aiSelectedButton.Enabled = false; cancelDownloadButton.Enabled = true;
            string failureReason = null;
            var visited = new HashSet<string>(StringComparer.Ordinal);
            try
            {
                string url = link.Url;
                SongDownloadPage chartFallback = null;
                for (int step = 0; step < 4; step++)
                {
                    if (IsKnownIncompleteSource(url)) throw new IOException("The selected link leads to an excerpt or preview. Nothing was saved.");
                    if (!visited.Add(url)) throw new IOException("The site's download link returned to a page already checked.");
                    statusBox.Text = Loc.T("Checking the selected page or file. ") + url; statusBox.Focus();
                    SongDownloadPage page;
                    try { if(pageTextOnly || !checkedPages.TryGetValue(url,out page))page = await (InspectPageForTest == null ? SongDownloads.InspectAsync(url, downloadPending.Token) : InspectPageForTest(url, downloadPending.Token)); }
                    catch (Exception ex)
                    {
                        if (ex is OperationCanceledException || chartFallback == null) throw;
                        // A broken linked download must not hide the readable chart
                        // already obtained from its source page.
                        page = chartFallback; page.Links.Clear();
                        Loc.SetText(statusBox, Loc.T("The linked file could not be read. The source page has chart text you can save instead."));
                    }
                    if (IsKnownIncompleteSource(page.Url)) throw new IOException("The selected page is an excerpt or preview. Nothing was saved.");
                    if (!String.IsNullOrWhiteSpace(page.ChartText)) chartFallback = page;
                    if (IsDisposed) return;
                    bool saveText = false;
                    if(pageTextOnly && (page.FileBytes!=null || String.IsNullOrWhiteSpace(page.ChartText)))throw new IOException("This address did not expose selectable tab or chord text. Open source page, copy the visible music, and choose Paste page text. For a PDF or image use File > Open (Ctrl+O or Alt+F, then O) in the main reader.");
                    if (page.FileBytes == null)
                    {
                        if (page.Links.Count == 0 && String.IsNullOrEmpty(page.ChartText))
                            throw new IOException("This page did not provide a supported file or selectable chart text. It may need browser access or a different source.");
                        if((pageTextOnly || page.Links.Count == 0) && !String.IsNullOrWhiteSpace(page.ChartText)){saveText=true;}
                        else using (var choice = new SongDownloadChoiceForm(page))
                        {
                            if (choice.ShowDialog(this) != DialogResult.OK) { Loc.SetText(statusBox, Loc.T("Download cancelled. No file was saved.")); return; }
                            saveText = choice.SavePageText;
                            if (!saveText) { url = choice.SelectedLink.Url; if (IsKnownIncompleteSource(url)) throw new IOException("The linked page is an excerpt or preview. Nothing was saved."); continue; }
                        }
                    }
                    downloadPending.Token.ThrowIfCancellationRequested();
                    if (IsKnownIncompleteSource(page.Url)) throw new IOException("The selected page is an excerpt or preview. Nothing was saved.");
                    string importReason="";if(!await Task.Run(()=>SongImportCheck.CheckFile(page,out importReason),downloadPending.Token))throw new IOException(importReason);
                    if (IsKnownIncompleteSongContent(link.Title, link.Url, page)) throw new IOException("This source is marked as an excerpt or preview. Nothing was saved.");
                    string path = SavePageForTest == null ? SongDownloads.Save(page, link.Title, SongDownloads.LibraryFolder, saveText) : SavePageForTest(page, link.Title, saveText);
                    failedDownloads.Remove(DownloadKey(link.Url)); link.DownloadFailure = null;
                    DownloadedFilePath = path;
                    statusBox.Text = Loc.T("Saved ") + page.Material + ": " + path;
                    DialogResult = DialogResult.OK; Close(); return;
                }
                throw new IOException("The selected source led through too many pages without a music file.");
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed)
                {
                    Loc.SetText(statusBox, Loc.T("Download cancelled or timed out. No completed music file was saved. You can select another result."));
                    if (!downloadPending.IsCancellationRequested) failureReason = "The site did not finish responding within 45 seconds. Try another result or open its page.";
                }
            }
            catch (Exception ex) { if (!IsDisposed) { bool incomplete = ex.Message.Contains("excerpt or preview"); failureReason = incomplete ? null : ex.Message; statusBox.Text = incomplete ? Loc.T(ex.Message) : Loc.T("Could not save this selection. ") + Loc.T(failureReason); statusBox.Focus(); } }
            finally
            {
                if (failureReason != null)
                {
                    failedDownloads[DownloadKey(link.Url)] = failureReason; link.DownloadFailure = failureReason;
                    foreach (string failedUrl in visited) failedDownloads[DownloadKey(failedUrl)] = failureReason;
                }
                downloadPending.Dispose(); downloadPending = null;
                if (!IsDisposed) { linksBox.Enabled = true; cancelDownloadButton.Enabled = false; int selectedIndex = linksBox.SelectedIndex; if (selectedIndex >= 0) linksBox.Items[selectedIndex] = link; OnLinkSelected(this, EventArgs.Empty); }
            }
            if (failureReason != null && !IsDisposed)
            {
                using (var recovery = new SongDownloadRecoveryForm(link.Title, failureReason, NextDownloadResult() >= 0))
                {
                    recovery.ShowDialog(this);
                    if (recovery.SelectedAction == "ai") SearchWithAi(true);
                    else if (recovery.SelectedAction == "browser") OpenSelectedLink();
                    else if (recovery.SelectedAction == "paste") PastePageText();
                    else if (recovery.SelectedAction == "next")
                    {
                        int next = NextDownloadResult(); if (next >= 0) linksBox.SelectedIndex = next;
                        Loc.SetText(statusBox, Loc.T("Another result is selected. Check its details, then choose Download and open."));
                    }
                }
                linksBox.Focus();
            }
        }

        private void ShowImportGuide()
        {
            using (var guide = new EscapeDialog { Text = "Guided search and import", AccessibleName = "Guided search and import", Size = new Size(830, 620), StartPosition = FormStartPosition.CenterParent, Font = Font })
            {
                var text = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, AccessibleName = "Search and import steps" };
                text.Text = Loc.T("Have a music file already? Close search with Escape. In the Reader press Ctrl+O and open it from wherever you saved it.\r\n\r\n") +
                    Loc.T("To search, enter an artist or composer, a title, or both, then choose Search now. Ctrl+L focuses the results. Read Selected page details when a result's material or access is unclear.\r\n\r\n") +
                    Loc.T("Checked music passed an import check. Select it and press Enter, or choose Download and open. A Website page result opens only in your browser; it does not save or open a score in SpeakTab. If that site offers a supported file, download it there and choose Open downloaded file here. Check the selected part and first measures against the source.\r\n\r\n") +
                    Loc.T("If a website shows selectable tab or chord text, press Ctrl+A then Ctrl+C when the page contains only the music; on a mixed page, select just the music text and press Ctrl+C. In the Reader, press Ctrl+2 to focus Notes and chords, then Ctrl+V to import the copied text. Chord names alone do not supply a melody or a picking pattern, and text spacing may not give exact rhythm.\r\n\r\n") +
                    Loc.T("Ultimate Guitar's community text may be selectable. Its Pro or Official interactive scores may require access and may not offer an exportable file. Sign in and check download options on the source website. SpeakTab does not purchase music or search your private account library.\r\n\r\n") +
                    Loc.T("Downloaded music folder: ") + SongDownloads.LibraryFolder;
                var close = new Button { Text = "Return to search", Dock = DockStyle.Bottom, Height = 35, DialogResult = DialogResult.OK };
                guide.Controls.Add(text); guide.Controls.Add(close); guide.CancelButton = close; guide.ShowDialog(this);
            }
        }

        private async void OnResultsKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                await DownloadSelectedAsync();
            }
        }

        private void OnOpenLinkClick(object sender, EventArgs e)
        {
            OpenSelectedLink();
        }

        private void OpenSelectedLink()
        {
            TabLink link = linksBox.SelectedItem as TabLink;
            if (link == null) { Loc.SetText(statusBox, Loc.T("Select a result or example page first.")); return; }
            OpenBrowser(link.Url, link.Source.Name);
        }

        private void OnSignInClick(object sender, EventArgs e)
        {
            TabLink link = linksBox.SelectedItem as TabLink;
            TabSource source = sourceBox.SelectedItem as TabSource;
            if (source == null && link != null) source = link.Source;
            if (source == null || String.IsNullOrEmpty(source.SignInUrl))
            {
                Loc.SetText(statusBox, Loc.T("Choose a source with a sign-in page first."));
                return;
            }
            OpenBrowser(source.SignInUrl, source.Name + " sign-in");
        }

        private void OpenUltimateGuitarDownload(string address)
        {
            if(!OpenBrowser(address,Loc.T("Ultimate Guitar sign-in and download")))return;
            using(var handoff=new BrowserMusicDownload(address,async (path,downloadToken)=> {
                string reason="";
                bool valid=await Task.Run(()=> {
                    if(new FileInfo(path).Length>25*1024*1024){reason=Loc.T("Guitar Pro file exceeds the 25 MB limit.");return false;}
                    return SongImportCheck.CheckFile(new SongDownloadPage { FileBytes=File.ReadAllBytes(path),Extension=Path.GetExtension(path).ToLowerInvariant() },out reason);
                },downloadToken);
                downloadToken.ThrowIfCancellationRequested();
                return valid?Loc.T("Validated downloaded reading: ")+path:Loc.T("Import failed; reading preserved. ")+Loc.T(reason);
            }))
            {
                handoff.ShowDialog(this);
                if(!String.IsNullOrEmpty(handoff.ImportedPath)){DownloadedFilePath=handoff.ImportedPath;DialogResult=DialogResult.OK;Close();}
            }
        }

        private bool OpenBrowser(string url, string label)
        {
            try
            {
                Uri destination = new Uri(url);
                if (destination.Scheme != Uri.UriSchemeHttps)
                    throw new InvalidOperationException("Only secure web addresses are opened.");
                if (BrowserLauncherForTest != null)
                {
                    if (!BrowserLauncherForTest(destination.AbsoluteUri, label))
                        throw new InvalidOperationException("Browser launch failed.");
                }
                else Process.Start(new ProcessStartInfo(destination.AbsoluteUri) { UseShellExecute = true });
                statusBox.Text = Loc.T("Opened ") + label + Loc.T(" as a website page in your browser. No tab or score was opened in SpeakTab. Use Alt+Tab to switch to the browser. ") +
                    Loc.T("The address is available here to copy if the browser did not open: ") + destination.AbsoluteUri;
                return true;
            }
            catch (Exception error)
            {
                statusBox.Text = Loc.T("Could not open browser: ") + error.Message;
                MessageBox.Show(this, statusBox.Text + Loc.T("\r\nThe address is in the selected page details."),
                    Loc.T("Open music file source"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }

        // An isolated UI probe captures browser requests without opening a
        // desktop browser or modifying the user's music library.
        internal Func<string, string, bool> BrowserLauncherForTest;

        private void OnPasteClick(object sender, EventArgs e)
        {
            PasteRequested = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void OnOpenFileClick(object sender, EventArgs e)
        {
            OpenFileRequested = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void OnWindowKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { Close(); e.SuppressKeyPress = true; }
            else if(e.Control && e.Shift && e.KeyCode==Keys.V){PastePageText();e.SuppressKeyPress=true;}
            else if (e.Control && e.KeyCode == Keys.L) { linksBox.Focus(); e.SuppressKeyPress = true; }
            else if (e.Control && e.KeyCode == Keys.F) { artistBox.Focus(); e.SuppressKeyPress = true; }
        }
    }
}
