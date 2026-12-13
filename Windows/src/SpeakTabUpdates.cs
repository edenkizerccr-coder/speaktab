using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader {
 public sealed class SpeakTabUpdate {
  public Version Version; public string Url, Sha256; public long Size;
 }
 public static class SpeakTabUpdates {
  public const string ReleasesUrl="https://github.com/edenkizerccr-coder/speaktab/releases";
  public const string ApiUrl="https://api.github.com/repos/edenkizerccr-coder/speaktab/releases/latest";
  public const string ManualUpdateHelp="Manual update from 1.0.67 or earlier: older installed update checks do not recognize public 1.x release tags. Choose Open official downloads, download the latest complete SpeakTab-Windows.zip, extract EVERYTHING into a new folder, and run SpeakTab.exe there. Keep your previous folder as a recovery copy. Its Saved Readings and My Music folders remain there; choose that Saved Readings folder in Settings or copy your private folders after checking the new app. Do not replace only the executable. From 1.0.68 onward, Help > Check for updates recognizes later public 1.x releases.";
  public const string AssetName="SpeakTab-Windows.zip";
  public static SpeakTabUpdate Parse(string json,Version current) {
   var data=new JavaScriptSerializer{MaxJsonLength=2000000}.Deserialize<Dictionary<string,object>>(json);
   if(data==null || !data.ContainsKey("tag_name") || (data.ContainsKey("draft") && Convert.ToBoolean(data["draft"])) || (data.ContainsKey("prerelease") && Convert.ToBoolean(data["prerelease"])))return null;
   Version tagVersion; if(!Version.TryParse(Convert.ToString(data["tag_name"]).TrimStart('v','V'),out tagVersion))return null;
   Version version;
   if(tagVersion.Major==1 && tagVersion.Minor<=Int32.MaxValue-14 && tagVersion.Build<=Int32.MaxValue-88)
    version=new Version(10,tagVersion.Minor+14,Math.Max(0,tagVersion.Build)+88,Math.Max(0,tagVersion.Revision));
   else version=new Version(tagVersion.Major,tagVersion.Minor,Math.Max(0,tagVersion.Build),Math.Max(0,tagVersion.Revision));
   if(version<=current)return null;
   object assets; if(!data.TryGetValue("assets",out assets))return null;
   foreach(object item in (IEnumerable)assets) {
    var asset=item as Dictionary<string,object>;if(asset==null||Convert.ToString(asset["name"])!=AssetName)continue;
    string url=Convert.ToString(asset["browser_download_url"]);object digest; if(!asset.TryGetValue("digest",out digest))return null;
    string hash=Convert.ToString(digest); if(!hash.StartsWith("sha256:",StringComparison.OrdinalIgnoreCase))return null;hash=hash.Substring(7);
    Uri uri; if(!Uri.TryCreate(url,UriKind.Absolute,out uri)||uri.Scheme!="https"||uri.Host!="github.com"||!uri.AbsolutePath.StartsWith("/edenkizerccr-coder/speaktab/releases/download/",StringComparison.Ordinal)||hash.Length!=64)return null;
    foreach(char c in hash)if(!Uri.IsHexDigit(c))return null;
    long size=Convert.ToInt64(asset["size"]);if(size<=0||size>500L*1024*1024)return null;
    return new SpeakTabUpdate{Version=version,Url=url,Sha256=hash,Size=size};
   }return null;
  }
  static HttpClient Client(TimeSpan timeout){ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;var c=new HttpClient();c.Timeout=timeout;c.DefaultRequestHeaders.UserAgent.ParseAdd("SpeakTab/"+typeof(SpeakTabUpdates).Assembly.GetName().Version);return c;}
  public static async Task<SpeakTabUpdate> Check(CancellationToken token) {
   using(var c=Client(TimeSpan.FromSeconds(30)))using(var response=await c.GetAsync(ApiUrl,token)) {
    if(response.StatusCode==HttpStatusCode.NotFound)return null;response.EnsureSuccessStatusCode();
    string text=await response.Content.ReadAsStringAsync();if(text.Length>2000000)throw new IOException("Release information exceeds the allowed size.");
    return Parse(text,typeof(SpeakTabUpdates).Assembly.GetName().Version);
   }
  }
  public static async void Startup(Form owner){try{var update=await Check(CancellationToken.None);if(update!=null&&!owner.IsDisposed&&owner.Visible){if(MessageBox.Show(owner,"SpeakTab "+SpeakTabVersion.Display(update.Version)+" is available. Open the updater?","SpeakTab update",MessageBoxButtons.YesNo,MessageBoxIcon.Information)==DialogResult.Yes)Show(owner);}}catch{/* Startup lookup failures never interrupt reading. */}}
  public static void Show(Form owner){using(var form=new UpdateForm())form.ShowDialog(owner);}
  public static bool Allowed(string name){
   if(String.IsNullOrEmpty(name)||name.Contains("\\")||name.StartsWith("/")||name.Contains(":")||name.Contains("\0"))return false;
   foreach(string part in name.Split('/'))if(part==".."||part==".")return false;
   if(name.EndsWith("/"))return name.StartsWith("MusicRecognition/")||name.StartsWith("fixtures/")||name.StartsWith("licenses/")||name=="Italiano/";
   if(name.StartsWith("MusicRecognition/"))return true;
   if(name.StartsWith("Italiano/"))return name.Split('/').Length==2 && (Array.IndexOf(ReleaseHelp.Documents,name.Substring(9))>=0 || name=="Italiano/SpeakTab Braille Music Lessons.txt");
   if(name.StartsWith("fixtures/")||name.StartsWith("licenses/"))return name.Split('/').Length==2;
   return name=="SpeakTab.exe" || name=="FOR TESTERS - Read this.txt" || Array.IndexOf(ReleaseHelp.Documents,name)>=0;
  }
  public static string Extract(string zipPath,string stage,Version expected){
   Directory.CreateDirectory(stage);string prefix=Path.GetFullPath(stage).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
   var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);long total=0;int count=0;
   using(var zip=ZipFile.OpenRead(zipPath))foreach(var entry in zip.Entries){
    if(++count>10000||!Allowed(entry.FullName)||!seen.Add(entry.FullName))throw new IOException("The update contains an unexpected or duplicate file.");
    total+=entry.Length;if(total>1500L*1024*1024)throw new IOException("The extracted update is too large.");
    string path=Path.GetFullPath(Path.Combine(stage,entry.FullName.Replace('/',Path.DirectorySeparatorChar)));if(!path.StartsWith(prefix,StringComparison.OrdinalIgnoreCase))throw new IOException("Unsafe update path.");
    if(entry.FullName.EndsWith("/")){Directory.CreateDirectory(path);continue;}
    Directory.CreateDirectory(Path.GetDirectoryName(path));entry.ExtractToFile(path);
   }
   string exe=Path.Combine(stage,"SpeakTab.exe");if(!File.Exists(exe)||AssemblyName.GetAssemblyName(exe).Version!=expected)throw new IOException("The downloaded application version does not match its release.");
   if(!File.Exists(Path.Combine(stage,"licenses","AUDIO-ATTRIBUTION.txt"))||!Directory.Exists(Path.Combine(stage,"MusicRecognition")))throw new IOException("The complete update runtime or licenses are missing.");
   return exe;
  }
  public static async Task<string> Download(SpeakTabUpdate update,CancellationToken token){
   string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AccessibleGuitarTabReader","Updates",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
   string zip=Path.Combine(folder,"update.zip");
   using(var client=Client(TimeSpan.FromMinutes(15)))using(var response=await client.GetAsync(update.Url,HttpCompletionOption.ResponseHeadersRead,token)){
    response.EnsureSuccessStatusCode();long total=0;using(var input=await response.Content.ReadAsStreamAsync())using(var output=File.Create(zip)){var buffer=new byte[65536];int n;while((n=await input.ReadAsync(buffer,0,buffer.Length,token))>0){total+=n;if(total>update.Size)throw new IOException("Update size exceeds the published size.");await output.WriteAsync(buffer,0,n,token);}}
    if(total!=update.Size)throw new IOException("Update download is incomplete.");
   }
   using(var sha=SHA256.Create())using(var input=File.OpenRead(zip)){string hash=BitConverter.ToString(sha.ComputeHash(input)).Replace("-","");if(!hash.Equals(update.Sha256,StringComparison.OrdinalIgnoreCase))throw new IOException("Update checksum verification failed. Nothing was installed.");}
   token.ThrowIfCancellationRequested();return await Task.Run(delegate{return Extract(zip,Path.Combine(folder,"staged"),update.Version);},token);
  }
  static string Quote(string value){if(value.Contains("\"")||value.EndsWith("\\"))throw new IOException("Unsupported update path.");return "\""+value+"\"";}
  public static void Launch(string stagedExe){string destination=Path.GetDirectoryName(Application.ExecutablePath);if(Path.GetFileName(Application.ExecutablePath)!="SpeakTab.exe")throw new IOException("Run the installed SpeakTab.exe to install updates.");Process.Start(new ProcessStartInfo(stagedExe,"--install-speaktab-update "+Quote(destination)+" "+Process.GetCurrentProcess().Id){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(stagedExe)});Application.Exit();}
  public static void ApplyFiles(string stage,string destination,string backup){
   var completed=new List<string>();var originals=new HashSet<string>(StringComparer.OrdinalIgnoreCase);Directory.CreateDirectory(backup);
   try { foreach(string file in Directory.GetFiles(stage,"*",SearchOption.AllDirectories)){
    string relative=file.Substring(stage.Length+1);if(!Allowed(relative.Replace('\\','/')))throw new IOException("Unexpected staged file.");string target=Path.Combine(destination,relative);string saved=Path.Combine(backup,relative);
    if(File.Exists(target)){Directory.CreateDirectory(Path.GetDirectoryName(saved));File.Copy(target,saved,true);originals.Add(relative);}
    Directory.CreateDirectory(Path.GetDirectoryName(target));completed.Add(relative);File.Copy(file,target,true);
   }}catch{foreach(string relative in completed){try{string target=Path.Combine(destination,relative);if(originals.Contains(relative))File.Copy(Path.Combine(backup,relative),target,true);else File.Delete(target);}catch{}}throw;}
  }
  public static int Install(string[] args){
   string backup=null;var completed=new List<string>();var originals=new HashSet<string>(StringComparer.OrdinalIgnoreCase);string destination=null;
   try{
    if(args.Length!=3)throw new IOException("Invalid update arguments.");destination=Path.GetFullPath(args[1]);int pid;if(!Int32.TryParse(args[2],out pid))throw new IOException("Invalid running application.");
    try{using(var prior=Process.GetProcessById(pid)){if(!prior.WaitForExit(120000))throw new IOException("SpeakTab is still open. Save your work and close it before retrying.");}}catch(ArgumentException){}
    string stage=Path.GetDirectoryName(Application.ExecutablePath);if(destination.Equals(stage,StringComparison.OrdinalIgnoreCase)||!File.Exists(Path.Combine(destination,"SpeakTab.exe")))throw new IOException("SpeakTab installation was not found.");
    backup=Path.Combine(Directory.GetParent(stage).FullName,"previous-version");Directory.CreateDirectory(backup);
    ApplyFiles(stage,destination,backup);
    Process.Start(Path.Combine(destination,"SpeakTab.exe"));return 0;
   }catch(Exception ex){
    foreach(string relative in completed){try{string target=Path.Combine(destination,relative);if(originals.Contains(relative))File.Copy(Path.Combine(backup,relative),target,true);else File.Delete(target);}catch{}}
    MessageBox.Show("The update could not be installed. Previous files were restored where possible. Recovery copy: "+(backup??"not created")+"\r\n\r\n"+ex.Message,"SpeakTab update",MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;
   }
  }
 }
 public sealed class UpdateForm:EscapeDialog {
  readonly TextBox status=new TextBox{Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,AccessibleName="Update status"};readonly Button install=new Button{Text="Download and &install",AutoSize=true,Enabled=false};readonly CancellationTokenSource cancellation=new CancellationTokenSource();SpeakTabUpdate update;bool busy;
  public UpdateForm(){Text="SpeakTab updates";AccessibleName=Text;Width=680;Height=350;StartPosition=FormStartPosition.CenterParent;var buttons=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true};var check=new Button{Text="&Check again",AutoSize=true};var close=new Button{Text="&Close",AutoSize=true};var downloads=new Button{Text="Open official &downloads",AutoSize=true,AccessibleName="Open official SpeakTab downloads for a manual update"};downloads.Click+=delegate{try{Process.Start(new ProcessStartInfo(SpeakTabUpdates.ReleasesUrl){UseShellExecute=true});status.Text=SpeakTabUpdates.ManualUpdateHelp;}catch(Exception ex){status.Text="Could not open the downloads page. Visit "+SpeakTabUpdates.ReleasesUrl+" in your browser. "+ex.Message+"\r\n"+SpeakTabUpdates.ManualUpdateHelp;}status.Focus();};buttons.Controls.Add(check);buttons.Controls.Add(install);buttons.Controls.Add(downloads);buttons.Controls.Add(close);Controls.Add(status);Controls.Add(buttons);check.Click+=async delegate{if(!busy)await Check();};close.Click+=delegate{Close();};install.Click+=async delegate{await Install();};Shown+=async delegate{status.Focus();await Check();};FormClosing+=delegate{cancellation.Cancel();};}
  async Task Check(){busy=true;install.Enabled=false;status.Text="Checking official SpeakTab releases...";try{update=await SpeakTabUpdates.Check(cancellation.Token);if(IsDisposed)return;status.Text=update==null?"No newer published SpeakTab update is available. Current version: "+SpeakTabVersion.Display(typeof(SpeakTabUpdates).Assembly.GetName().Version)+".\r\nUpdates appear after Eden publishes a newer stable GitHub release with the complete tester ZIP and its SHA256 digest.":"SpeakTab "+SpeakTabVersion.Display(update.Version)+" is available. Download size: "+(update.Size/1048576.0).ToString("F1")+" MB.\r\nSave any music edits before installing. The download is verified against GitHub's published SHA256 digest. Installation restarts SpeakTab and keeps a recovery copy. Your music and saved preferences are retained.";install.Enabled=update!=null;}catch(OperationCanceledException){}catch(Exception ex){if(!IsDisposed)status.Text="Could not check for updates. Your installed app is unchanged.\r\n"+ex.Message;}finally{busy=false;}}
  async Task Install(){if(busy||update==null)return;if(MessageBox.Show(this,"Save any music edits first. Download the verified update and restart SpeakTab to install it?","Install SpeakTab update",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;busy=true;install.Enabled=false;status.Text="Downloading and verifying the complete update. Close this dialog to cancel before installation.";try{string exe=await SpeakTabUpdates.Download(update,cancellation.Token);if(!IsDisposed&&!cancellation.IsCancellationRequested)SpeakTabUpdates.Launch(exe);}catch(OperationCanceledException){}catch(Exception ex){if(!IsDisposed)status.Text="Update was not installed. Your current app has not been replaced.\r\n"+ex.Message+"\r\n\r\n"+SpeakTabUpdates.ManualUpdateHelp;}finally{busy=false;if(!IsDisposed)install.Enabled=update!=null;}}
 }
}
