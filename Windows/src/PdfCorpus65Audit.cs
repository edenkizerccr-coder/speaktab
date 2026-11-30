using System;using System.IO;using System.Linq;using System.Reflection;using System.Threading;using System.Windows.Forms;using AccessibleGuitarTabReader;
class PdfCorpus65Audit {
static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
[STAThread]static int Main(){try{
AppDomain.CurrentDomain.AssemblyResolve+=delegate(object s,ResolveEventArgs e){using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(e.Name).Name+".dll")){if(stream==null)return null;var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);}};
string folder=Environment.GetEnvironmentVariable("CORPUS65");
int imported=0,rejected=0,other=0;
foreach(string file in Directory.GetFiles(folder,"*.pdf")){
BeatChart chart;string error;var result=PdfPickingLoader.TryImport(file,out chart,out error);Console.WriteLine(Path.GetFileName(file)+" | "+result+" | "+error);
string name=Path.GetFileName(file);
if(name=="Bad-Fish-Sublime.pdf"||name=="Badge-Cream.pdf") {if(result!=PdfPickingImportStatus.UnreadablePicking||chart!=null||String.IsNullOrWhiteSpace(error))throw new Exception("Unsupported tab must remain explicitly rejected: "+name);rejected++;continue;}
if(name=="Riptide.pdf") {if(result!=PdfPickingImportStatus.NotPicking||chart!=null)throw new Exception("Staff-only score must remain outside tab/chart route");other++;continue;}
if(chart==null||result!=PdfPickingImportStatus.Imported)throw new Exception("Expected supported chart/tab did not import: "+name);
imported++;
if(name=="If-Bread.pdf"&&(chart.Beats.Select(b=>b.Bar).Distinct().Count()!=8||chart.Beats.Count!=61||chart.Beats.Any(b=>!String.IsNullOrWhiteSpace(b.LyricCue)||!String.IsNullOrWhiteSpace(b.LyricText))))throw new Exception("Bread tab notes or lyric absence changed");
if(name=="Bad-Moon-Rising.pdf"&&(chart.PdfReadPages!=1||!chart.Beats.Any(b=>(b.LyricText??"").Contains("One eye"))))throw new Exception("Inline chord PDF page count or ending lyric lost");
if(name=="Fields-of-Gold.pdf"&&(!chart.Beats.Any(b=>(b.LyricText??"").Contains("Many years have passed"))||chart.PdfReadPages!=2))throw new Exception("Fields of Gold continuation lost");
if(name=="Babe-Im-Gonna-Leave-You.pdf"&&(!chart.SourceText.Contains("back")||!chart.SourceText.Contains("home")))throw new Exception("Final continuation text missing");
File.WriteAllText(Path.Combine(folder,Path.GetFileNameWithoutExtension(file)+"-source.txt"),chart.SourceText);
File.WriteAllText(Path.Combine(folder,Path.GetFileNameWithoutExtension(file)+"-lyrics.txt"),String.Join("\n",chart.Beats.Select(b=>b.LyricText??"")));
Console.WriteLine("POSITIONS "+chart.Beats.Count+" LYRIC_CUES "+chart.Beats.Count(b=>!String.IsNullOrWhiteSpace(b.LyricCue))+" PAGES "+chart.PdfReadPages+"/"+chart.PdfTotalPages);
using(var r=ReaderProbeSetup.Create()){
r.OpenPath(file);var until=DateTime.UtcNow.AddSeconds(40);while((bool)r.GetType().GetField("loadingFile",F).GetValue(r)&&DateTime.UtcNow<until){Application.DoEvents();Thread.Sleep(10);}
var loaded=(BeatChart)r.GetType().GetField("beatChart",F).GetValue(r);if(loaded==null)throw new Exception("Main reader did not open "+file);
var list=(StableScoreList)r.GetType().GetField("eventList",F).GetValue(r);if(chart.Beats.Any(b=>!String.IsNullOrWhiteSpace(b.LyricCue))&&!list.Items.Cast<object>().Any(x=>x.ToString().Contains("Lyrics:")))throw new Exception("Native lyrics absent: "+file);
Console.WriteLine("PASS: Main reader original PDF and native lyric rows "+Path.GetFileName(file));}
using(var sheet=new SheetMusicReaderForm()){
var task=sheet.LoadScoreAsync(file);var until=DateTime.UtcNow.AddSeconds(40);while(!task.IsCompleted&&DateTime.UtcNow<until){Application.DoEvents();Thread.Sleep(10);}if(!task.IsCompleted)throw new Exception("Sheet route timeout");task.GetAwaiter().GetResult();if(sheet.ReaderPdfPath!=file)throw new Exception("Sheet route did not transfer original "+file);Console.WriteLine("PASS: Sheet reader transfers original PDF without staff OCR "+Path.GetFileName(file));}
}
if(imported!=9||rejected!=2||other!=1)throw new Exception("Corpus size or expected result changed");
Console.WriteLine("CORPUS PASS: 12 real PDFs checked; 9 chart/tab imports, 2 explicit unsupported-tab rejections, 1 staff-only score left to recognition. Mixed staff/chord imports are chord excerpts, not full staff transcription.");
return 0;}catch(Exception e){Console.Error.WriteLine(e);return 1;}}
}
