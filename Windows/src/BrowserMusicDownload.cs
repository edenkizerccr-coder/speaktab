using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    // The normal browser owns authentication. Only a local file is handed back.
    public sealed class BrowserMusicDownload : EscapeDialog
    {
        private readonly string folder;
        private readonly Dictionary<string,string> baseline = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string,string> stable = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        private readonly ListBox files = new ListBox { Dock=DockStyle.Fill, AccessibleName="New downloaded Guitar Pro files" };
        private readonly TextBox status = new TextBox { Multiline=true, ReadOnly=true, Dock=DockStyle.Fill, AccessibleName="Browser download instructions and import status" };
        private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval=1500 };
        private readonly DateTime expires = DateTime.UtcNow.AddMinutes(10);
        private readonly Func<string,CancellationToken,Task<string>> import;
        private readonly CancellationTokenSource lifetime=new CancellationTokenSource();
        private bool importing;
        private bool finished;
        public string ImportedPath { get; private set; }
        public static bool Supported(string path) { return new[]{".gp",".gpx",".gp3",".gp4",".gp5"}.Contains(Path.GetExtension(path).ToLowerInvariant()); }
        private static string Stamp(string path) { var info=new FileInfo(path);return info.Length+":"+info.LastWriteTimeUtc.Ticks; }
        public BrowserMusicDownload(string address, Func<string,CancellationToken,Task<string>> importer, string downloadsFolder=null)
        {
            import=importer; folder=downloadsFolder??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads");
            Text="Ultimate Guitar: sign in, download and import";AccessibleName=Text;Size=new Size(820,520);StartPosition=FormStartPosition.CenterParent;
            var layout=new TableLayoutPanel { Dock=DockStyle.Fill,RowCount=3,ColumnCount=1,Padding=new Padding(12) };Controls.Add(layout);
            layout.RowStyles.Add(new RowStyle(SizeType.Percent,55));layout.RowStyles.Add(new RowStyle(SizeType.Percent,45));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(status);layout.Controls.Add(files);
            var buttons=new FlowLayoutPanel { AutoSize=true,Dock=DockStyle.Fill };layout.Controls.Add(buttons);
            var selected=new Button { Text="Import selected download",AutoSize=true };selected.Click+=async delegate { if(files.SelectedItem!=null)await ImportAsync(files.SelectedItem.ToString()); };buttons.Controls.Add(selected);
            var choose=new Button { Text="Choose downloaded file",AutoSize=true };choose.Click+=async delegate { using(var picker=new OpenFileDialog { InitialDirectory=folder,Filter="Guitar Pro|*.gp;*.gpx;*.gp3;*.gp4;*.gp5",Title="Choose your downloaded Guitar Pro file" })if(picker.ShowDialog(this)==DialogResult.OK)await ImportAsync(picker.FileName); };buttons.Controls.Add(choose);
            var close=new Button { Text="Stop waiting and return to music",AutoSize=true };close.Click+=delegate { Close(); };buttons.Controls.Add(close);
            if(Directory.Exists(folder))foreach(string file in Directory.EnumerateFiles(folder).Where(Supported))baseline[file]=Stamp(file);
            status.Text=String.Format(AppLocale.Text("browser.download.status","Use Alt+Tab to reach your normal browser. Sign in to Ultimate Guitar there, open a Guitar Pro arrangement, and use the site's Export/download control when available. Save the Guitar Pro file into {0}.\r\n\r\nFor ten minutes this window checks for new Guitar Pro downloads. One stable new file is imported automatically; if several arrive, select the intended file. Existing downloads are ignored; Choose downloaded file can open one already saved or saved elsewhere. Import checks structure, not musical accuracy. Sign-in and website export remain browser actions. Closing this window stops waiting.\r\n\r\nPage: {1}"),folder,address);
            timer.Tick+=async delegate { await CheckDownloadsAsync(); };
            Shown+=delegate { timer.Start(); };
            FormClosed+=delegate { lifetime.Cancel();timer.Stop();timer.Dispose(); };
        }
        public static void OpenBrowser(string address)
        {
            Uri uri;if(!Uri.TryCreate(address,UriKind.Absolute,out uri)||uri.Scheme!="https"||!(uri.DnsSafeHost.Equals("ultimate-guitar.com",StringComparison.OrdinalIgnoreCase)||uri.DnsSafeHost.EndsWith(".ultimate-guitar.com",StringComparison.OrdinalIgnoreCase)))throw new InvalidOperationException("Choose a secure Ultimate Guitar page.");
            Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute=true });
        }
        private async Task CheckDownloadsAsync()
        {
            if(importing||finished||IsDisposed)return;
            if(DateTime.UtcNow>expires){timer.Stop();status.AppendText("\r\nAutomatic waiting expired. Choose downloaded file to continue.");return;}
            try
            {
                if(!Directory.Exists(folder))return;
                var candidates=new List<string>();
                foreach(string file in Directory.EnumerateFiles(folder).Where(Supported))
                {
                    string stamp=Stamp(file),previous;
                    if(baseline.TryGetValue(file,out previous)&&previous==stamp)continue;
                    if(new FileInfo(file).Length==0)continue;
                    if(stable.TryGetValue(file,out previous)&&previous==stamp)candidates.Add(file);
                    stable[file]=stamp;
                }
                // Never choose among multiple new downloads implicitly, even if one settles first.
                var changed=stable.Keys.Where(File.Exists).Where(p=>!baseline.ContainsKey(p)||baseline[p]!=Stamp(p)).ToList();
                files.BeginUpdate();files.Items.Clear();foreach(string file in candidates)files.Items.Add(file);files.EndUpdate();
                if(changed.Count==1&&candidates.Count==1)await ImportAsync(candidates[0]);
            }
            catch(IOException) { } catch(UnauthorizedAccessException ex) { timer.Stop();status.AppendText("\r\nCould not inspect Downloads: "+ex.Message+" Choose downloaded file instead."); }
        }
        private async Task ImportAsync(string path)
        {
            if(importing||finished||IsDisposed)return;
            importing=true;bool readable=false;
            try
            {
                if(!Supported(path))throw new IOException("Choose a Guitar Pro file.");
                using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)) { if(stream.Length==0)throw new IOException("The download is empty."); }
                readable=true;
                string result=await import(path,lifetime.Token);
                if(IsDisposed)return;
                status.AppendText("\r\n"+result);
                if(result.StartsWith("Opened replacement reading:",StringComparison.Ordinal)||result.StartsWith("Validated downloaded reading:",StringComparison.Ordinal)) { ImportedPath=path;finished=true;timer.Stop();DialogResult=DialogResult.OK;Close(); }
                else { baseline[path]=Stamp(path);stable.Remove(path); }
            }
            catch(Exception ex) { if(ex is OutOfMemoryException||ex is StackOverflowException)throw;if(!readable && ex is IOException)return;
                if(!IsDisposed)status.AppendText("\r\nImport failed: "+ex.Message);if(File.Exists(path))baseline[path]=Stamp(path); }
            finally { importing=false; }
        }
    }
}
