using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccessibleGuitarTabReader;
class BrowserMusicDownloadProbe
{
 static readonly BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static void Check(bool b,string m){if(!b)throw new Exception(m);Console.WriteLine("PASS: "+m);}
 static void Scan(BrowserMusicDownload form){((Task)form.GetType().GetMethod("CheckDownloadsAsync",F).Invoke(form,null)).GetAwaiter().GetResult();}
 [STAThread]static int Main(){try{
 string root=Path.Combine(Path.GetTempPath(),"SpeakTabBrowserFixture-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
 Check(BrowserMusicDownload.Supported("score.GP5")&&!BrowserMusicDownload.Supported("score.gp5.crdownload")&&!BrowserMusicDownload.Supported("page.html"),"Only complete Guitar Pro extensions enter automatic handoff");
 string old=Path.Combine(root,"existing.gp5");File.WriteAllText(old,"existing fixture");int imports=0;
 using(var form=new BrowserMusicDownload("https://www.ultimate-guitar.com/",(p,t)=>{imports++;return Task.FromResult("Opened replacement reading: "+p);},root)){
 string locked=Path.Combine(root,"locked.gp5");
 using(var writer=new FileStream(locked,FileMode.Create,FileAccess.Write,FileShare.None)){writer.WriteByte(1);writer.Flush();Scan(form);Scan(form);Check(imports==0,"A locked download cannot be imported while the browser is writing");}
 Scan(form);Scan(form);Check(imports==1&&form.ImportedPath==locked,"The same finished download imports after its write lock is released");}
 imports=0;
 using(var form=new BrowserMusicDownload("https://www.ultimate-guitar.com/",(p,t)=>{imports++;return Task.FromResult("Opened replacement reading: "+p);},root)){
 Scan(form);Scan(form);Check(imports==0,"Existing downloads do not replace the score");
 string path=Path.Combine(root,"new.gp5");File.WriteAllText(path,"first chunk");Scan(form);Check(imports==0,"A new download waits for stability");
 File.AppendAllText(path,"second chunk");Scan(form);Check(imports==0,"A changing download is not imported");
 Scan(form);Check(imports==1&&form.ImportedPath==path,"One stable new download reaches the importer once");}
 imports=0;
 using(var form=new BrowserMusicDownload("https://www.ultimate-guitar.com/",(p,t)=>{imports++;return Task.FromResult("Opened replacement reading: "+p);},root)){
 File.WriteAllText(Path.Combine(root,"a.gp"),"fixture A");File.WriteAllText(Path.Combine(root,"b.gpx"),"fixture B");Scan(form);Scan(form);
 Check(imports==0&&((ListBox)form.GetType().GetField("files",F).GetValue(form)).Items.Count==2,"Multiple new downloads require an explicit selection");}
 imports=0;
 using(var form=new BrowserMusicDownload("https://www.ultimate-guitar.com/",(p,t)=>{imports++;return Task.FromResult("Import failed; reading preserved.");},root)){
 string path=Path.Combine(root,"invalid.gp5");File.WriteAllText(path,"not music");Scan(form);Scan(form);Scan(form);Check(imports==1&&form.ImportedPath==null,"Failed import is retained for review without repeated automatic attempts");}
 using(var form=new BrowserMusicDownload("https://www.ultimate-guitar.com/",(p,t)=>Task.FromResult("unused"),root)){
 form.Show();Application.DoEvents();form.Close();Check(((CancellationTokenSource)form.GetType().GetField("lifetime",F).GetValue(form)).IsCancellationRequested,"Closing the handoff cancels pending import work");}
 Console.WriteLine("No browser, credentials, network or real music was used. Actual signed-in website export remains a hands-on test.");return 0;
 }catch(Exception ex){Console.WriteLine(ex.GetBaseException());return 1;}}
}
