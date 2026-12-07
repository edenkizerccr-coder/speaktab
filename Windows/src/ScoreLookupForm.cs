using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader {
public sealed class ScoreLookupForm : EscapeDialog {
    readonly ComboBox source = new ComboBox(), instrument = new ComboBox(), files = new ComboBox();
    readonly TextBox composer = new TextBox(), title = new TextBox(), details = new TextBox(), status = new TextBox();
    readonly ListBox results = new ListBox();
    readonly Button search = new Button(), download = new Button(), cancel = new Button();
    readonly Button online = new Button(), original = new Button();
    CancellationTokenSource pending; int generation;
    public string DownloadedFilePath { get; private set; }
    public Action<string> BrowserOpenOverride;
    public Func<int,CancellationToken,Task<string>> CatalogueOverride;
    internal Func<string,CancellationToken,Task<SongDownloadPage>> FileDownloadForTest;
    internal Func<SongDownloadPage,string,string> SaveFileForTest;
    public ScoreLookupForm() {
        Text = "Find notation"; AccessibleName = Text; Font = new Font("Segoe UI",10); Size = new Size(1000,800); MinimumSize = new Size(820,650); StartPosition = FormStartPosition.CenterParent; KeyPreview = true;
        var root = new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, RowCount=8, Padding=new Padding(12) }; Controls.Add(root);
        foreach (float height in new[] { 0f,0f,0f,0f,30f,20f,0f,0f }) root.RowStyles.Add(height == 0 ? new RowStyle(SizeType.AutoSize) : new RowStyle(SizeType.Percent,height));
        root.Controls.Add(new Label { AutoSize=true, MaximumSize=new Size(900,0), Text="Find written scores by composer or title. Source chooses a collection or website; instrument keywords can narrow website results but do not verify the parts in a score. OpenScore lists downloadable MusicXML, MuseScore and PDF files here. Website searches open in your browser. Check the parts after opening a file in SpeakTab." });
        var fields = new TableLayoutPanel { Dock=DockStyle.Top, AutoSize=true, ColumnCount=2 }; fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); root.Controls.Add(fields);
        AddField(fields,0,0,"&Composer or artist, if known",composer,"Composer or artist"); AddField(fields,1,0,"Piece &title or catalogue number, if known",title,"Piece title or catalogue number");
        source.DropDownStyle=ComboBoxStyle.DropDownList; source.Items.AddRange(ScoreLookupCatalog.Sources); AddField(fields,0,2,"&Source",source,"Score lookup source");
        instrument.DropDownStyle=ComboBoxStyle.DropDown; instrument.Items.AddRange(ScoreLookupCatalog.Instruments); instrument.SelectedIndex=0; AddField(fields,1,2,"&Instrument keywords, for website searches",instrument,"Instrument keywords for website search");
        var actions = new FlowLayoutPanel { AutoSize=true,Dock=DockStyle.Top }; root.Controls.Add(actions); search.Text="&Search on website"; search.AccessibleName="Search selected score source"; search.AutoSize=true; search.Click+=async delegate { await SearchAsync(); }; actions.Controls.Add(search); AcceptButton=search;
        AddButton(actions,"Browse selected source",()=>Browse(ScoreLookupCatalog.BrowseUrl(source.SelectedIndex))); AddButton(actions,"Source guide",ShowGuide); AddButton(actions,"Open downloaded file",OpenLocal); AddButton(actions,"Try included practice samples",OpenSample);
        cancel.Text="Cancel lookup or download"; cancel.AutoSize=true; cancel.Enabled=false; cancel.Click+=delegate { Stop(); Loc.SetText(status,"Lookup stopped. Completed results remain available."); }; actions.Controls.Add(cancel);
        root.Controls.Add(new Label { AutoSize=true,Text="OpenScore results — arrows choose a piece; Enter downloads the chosen file:" });
        results.Dock=DockStyle.Fill; results.IntegralHeight=false; results.HorizontalScrollbar=true; results.AccessibleName="OpenScore pieces"; results.SelectedIndexChanged+=delegate { SelectResult(); }; results.DoubleClick+=async delegate { await DownloadAsync(); }; results.KeyDown+=async (s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;await DownloadAsync();}}; root.Controls.Add(results);
        details.Dock=DockStyle.Fill; details.Multiline=true; details.ReadOnly=true; details.ScrollBars=ScrollBars.Vertical; details.AccessibleName="Score result details and download guidance"; root.Controls.Add(details);
        var bottom=new FlowLayoutPanel {AutoSize=true,Dock=DockStyle.Top}; root.Controls.Add(bottom);
        bottom.Controls.Add(new Label {AutoSize=true,Text="File to download:"}); files.Width=330; files.DropDownStyle=ComboBoxStyle.DropDownList; files.AccessibleName="File to download"; bottom.Controls.Add(files);
        download.Text="&Download and open";download.AutoSize=true;download.AccessibleName="Download and open chosen score file";download.Enabled=false;download.Click+=async delegate {await DownloadAsync();};bottom.Controls.Add(download);
        online.Text="MuseScore page";online.AutoSize=true;online.Enabled=false;online.Click+=delegate {var r=results.SelectedItem as ScoreLookupResult;if(r!=null)Browse(r.MuseScorePage);};bottom.Controls.Add(online);
        original.Text="Original PDF edition on IMSLP";original.AutoSize=true;original.Enabled=false;original.Click+=delegate {var r=results.SelectedItem as ScoreLookupResult;if(r!=null)Browse(r.OriginalPage);};bottom.Controls.Add(original);
        AddButton(bottom,"Close",Close);
        status.Multiline=true;status.ReadOnly=true;status.Height=80;status.Dock=DockStyle.Fill;status.ScrollBars=ScrollBars.Vertical;status.AccessibleName="Score lookup status";root.Controls.Add(status);
        source.SelectedIndexChanged+=delegate {Stop();results.Items.Clear();files.Items.Clear();SelectResult();bool collection=source.SelectedIndex==1||source.SelectedIndex==2;instrument.Enabled=!collection&&source.SelectedIndex!=5;composer.Enabled=title.Enabled=source.SelectedIndex!=5;Loc.SetText(search,source.SelectedIndex==5?"Open example library":collection?"&Search collection":"&Search on website");details.Text=Loc.T(SourceSummary());Loc.SetText(status,source.SelectedIndex==5?"This opens the fixed MusicXML example library. Composer, title and instrument filters are not used; many scores are excerpts.":collection?"Enter the composer or title you know, then choose Search collection. Instrument keywords are not used for these collections.":"Search opens your composer, title and instrument query on the selected website. Nothing is downloaded automatically.");}; source.SelectedIndex=0;
        Shown+=delegate {composer.Focus();};FormClosed+=delegate {Stop();};
    }
    static void AddField(TableLayoutPanel p,int column,int row,string caption,Control control,string name){p.Controls.Add(new Label{AutoSize=true,Text=caption,Margin=new Padding(3,7,3,3)},column,row);control.Dock=DockStyle.Fill;control.AccessibleName=name;p.Controls.Add(control,column,row+1);}
    static void AddButton(Control parent,string text,Action action){var b=new Button{Text=text,AccessibleName=text,AutoSize=true};b.Click+=delegate{action();};parent.Controls.Add(b);}
    void ShowGuide(){using(var help=new HelpForm(ScoreLookupCatalog.Guide,"Find notation source guide","Find notation source guide"))help.ShowDialog(this);}
    string SourceSummary(){int s=source.SelectedIndex;return s==0?"MuseScore opens a website search. Check each edition for a permitted file download and its actual parts.":s==1||s==2?"OpenScore lists files for this collection. Choose a result, then its actual file to download. Check its parts after opening.":s==3||s==4?"This source opens a classical score website. Check the particular edition and downloadable format there.":s==6?"CPDL opens a choral score website. Check the actual edition, access and downloadable format there.":"The MusicXML example library has practice scores and possible excerpts. Open an individual supported file to inspect it.";}
    void Browse(string url){try{Uri u;if(!Uri.TryCreate(url,UriKind.Absolute,out u)||!SongDownloads.IsPublicWebAddress(u))throw new IOException("No public source page was supplied.");if(BrowserOpenOverride!=null)BrowserOpenOverride(url);else Process.Start(new ProcessStartInfo(url){UseShellExecute=true});Loc.SetText(status,"Opened a source website page in your browser. No score was opened or saved in SpeakTab. Choose a permitted MusicXML, MuseScore or PDF download there, return here, then Open downloaded file.");status.Focus();}catch(Exception e){status.Text=Loc.T("Could not open the website: ")+e.GetBaseException().Message;}}
    void Stop(){generation++;if(pending!=null){pending.Cancel();pending.Dispose();pending=null;}SetBusy(false);}
    void SetBusy(bool busy){search.Enabled=!busy;download.Enabled=!busy&&files.Items.Count>0;cancel.Enabled=busy;results.Enabled=!busy;files.Enabled=!busy;}
    async Task SearchAsync(){
        if(pending!=null)return;int s=source.SelectedIndex;if(s!=1&&s!=2){Browse(ScoreLookupCatalog.SearchUrl(s,composer.Text,title.Text,instrument.Text));return;}
        Stop();int run=generation;var cts=new CancellationTokenSource();pending=cts;SetBusy(true);results.Items.Clear();files.Items.Clear();SelectResult();Loc.SetText(status,"Reading the OpenScore catalogue.");status.Focus();
        try{string html=CatalogueOverride!=null?await CatalogueOverride(s,cts.Token):await ScoreLookupCatalog.FetchAsync(s,cts.Token);if(IsDisposed||run!=generation)return;var all=ScoreLookupCatalog.Parse(html,s).Where(r=>ScoreLookupCatalog.Matches(r,composer.Text,title.Text)).ToList();foreach(var r in all.Take(250))results.Items.Add(r);status.Text=all.Count==0?Loc.T("No matching catalogue entries. Try fewer title words or another composer. This collection is not a complete classical library."):all.Count+Loc.T(" catalogue matches; ")+results.Items.Count+Loc.T(" shown. Select a piece and file, then Download and open. These are source listings; the music has not yet been checked.");if(all.Count>250)status.Text+=Loc.T(" Narrow the search to show other matches.");if(results.Items.Count>0){results.SelectedIndex=0;results.Focus();}}
        catch(OperationCanceledException){if(!IsDisposed&&run==generation)Loc.SetText(status,"Lookup cancelled. No score downloaded.");}
        catch(Exception e){if(!IsDisposed&&run==generation)status.Text=Loc.T("Catalogue lookup could not finish: ")+e.GetBaseException().Message+Loc.T(" Use Browse selected source or try again.");}
        finally{if(!IsDisposed&&run==generation){pending=null;cts.Dispose();SetBusy(false);}}
    }
    void SelectResult(){files.Items.Clear();var r=results.SelectedItem as ScoreLookupResult;download.Enabled=false;online.Enabled=original.Enabled=false;if(r==null)return;files.Items.AddRange(r.Files.ToArray());if(files.Items.Count>0)files.SelectedIndex=0;download.Enabled=pending==null&&files.Items.Count>0;online.Enabled=!String.IsNullOrEmpty(r.MuseScorePage);original.Enabled=!String.IsNullOrEmpty(r.OriginalPage);details.Text=r+"\r\n"+r.Description+"\r\nMusicXML and MuseScore files contain supplied notes and parts; PDF may need recognition. Choose a full score or a named PDF part in File to download. Keep the original edition so you can supply it with a request for help. A successful download does not establish musical accuracy.";}
    async Task DownloadAsync(){
        if(pending!=null)return;var r=results.SelectedItem as ScoreLookupResult;var f=files.SelectedItem as ScoreLookupFile;if(r==null||f==null){Loc.SetText(status,"Search an OpenScore collection, choose a piece and a file first.");return;}Stop();int run=generation;var cts=new CancellationTokenSource();pending=cts;SetBusy(true);status.Text=Loc.T("Downloading ")+f.Name+Loc.T(" for ")+r+Loc.T(". Nothing opened yet.");status.Focus();
        try{if(!ScoreLookupCatalog.IsCollectionDownload(f.Url,source.SelectedIndex))throw new IOException(Loc.T("This is not a file in the selected OpenScore collection."));var page=await (FileDownloadForTest==null?SongDownloads.InspectAsync(f.Url,cts.Token):FileDownloadForTest(f.Url,cts.Token));cts.Token.ThrowIfCancellationRequested();if(IsDisposed||run!=generation)return;if(page.FileBytes==null)throw new IOException(Loc.T("The source returned a webpage rather than a supported score file. Open its source page instead."));string ext=(page.Extension??"").ToLowerInvariant();if(ext==".pdf")page.Material="PDF notation score";else if(ext==".mscz"||ext==".mscx")page.Material="MuseScore notation score";else if(ext==".musicxml"||ext==".mxl"||ext==".xml")page.Material="MusicXML notation score";else throw new IOException(Loc.T("The source returned an unsupported file type. Nothing was opened."));string saved=SaveFileForTest==null?SongDownloads.Save(page,r+" - "+f.Name,SongDownloads.LibraryFolder,false):SaveFileForTest(page,r+" - "+f.Name);DownloadedFilePath=saved;DialogResult=DialogResult.OK;Close();}
        catch(OperationCanceledException){if(!IsDisposed&&run==generation)Loc.SetText(status,"Download cancelled. Nothing opened.");}
        catch(Exception e){if(!IsDisposed&&run==generation)status.Text=Loc.T("The file could not be downloaded: ")+e.GetBaseException().Message+Loc.T(" Try its MuseScore page or original edition.");}
        finally{if(!IsDisposed&&run==generation){pending=null;cts.Dispose();SetBusy(false);}}
    }
    void OpenSample(){string folder=ScoreLookupCatalog.FindSamples(AppDomain.CurrentDomain.BaseDirectory);if(!Directory.Exists(folder)){Loc.SetText(status,"The Samples folder is missing. Extract the complete Windows package or get Samples.zip from the latest GitHub release. The repository also has a Samples folder.");status.Focus();return;}using(var d=new OpenFileDialog{Title=Loc.T("Try a free original sample score"),InitialDirectory=folder,Filter="Sample MusicXML scores|*.musicxml|Sample PDFs|*.pdf"})if(d.ShowDialog(this)==DialogResult.OK){Stop();DownloadedFilePath=d.FileName;DialogResult=DialogResult.OK;Close();}}
    void OpenLocal(){using(var d=new OpenFileDialog{Title=Loc.T("Open a downloaded score"),Filter="MusicXML, MuseScore or PDF|*.musicxml;*.xml;*.mxl;*.mscx;*.mscz;*.pdf|All files|*.*"})if(d.ShowDialog(this)==DialogResult.OK){Stop();DownloadedFilePath=d.FileName;DialogResult=DialogResult.OK;Close();}}
    protected override bool ProcessCmdKey(ref Message msg,Keys key){if(key==Keys.F1){ShowGuide();return true;}return base.ProcessCmdKey(ref msg,key);}
}
}
