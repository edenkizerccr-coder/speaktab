using System;using System.IO;using System.IO.Compression;using System.Text;using System.Reflection;using System.Diagnostics;using System.Security.Cryptography;using System.Threading.Tasks;using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public static class TextualBraille {
  public static string Prose(string report) {
   int at=report.IndexOf("## IMPORTED SOURCE TEXT OR SCORE SUMMARY",StringComparison.Ordinal);if(at>=0)report=report.Substring(0,at);
   at=report.IndexOf("## REOPENABLE READING DATA",StringComparison.Ordinal);if(at>=0)report=report.Substring(0,at);
   return "SpeakTab textual reading. This is prose describing music, not braille music notation. Original tab diagrams and machine data are omitted.\n\n"+report.Replace(SavedReadingStore.Header,"").Replace("## ","").Replace("# ","");
  }
  private static string Runtime() {
   string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AccessibleGuitarTabReader","Liblouis-3.39.0");Directory.CreateDirectory(root);
   using(var resource=Assembly.GetExecutingAssembly().GetManifestResourceStream("LiblouisRuntime"))
   using(var zip=new ZipArchive(resource,ZipArchiveMode.Read))foreach(var entry in zip.Entries) {
    string target=Path.GetFullPath(Path.Combine(root,entry.FullName.Replace('/',Path.DirectorySeparatorChar)));if(!target.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Invalid braille runtime path.");if(entry.Name.Length==0)continue;
    bool same=false;if(File.Exists(target))using(var old=File.OpenRead(target))using(var supplied=entry.Open())using(var sha=SHA256.Create()){string a=Convert.ToBase64String(sha.ComputeHash(old)),b=Convert.ToBase64String(sha.ComputeHash(supplied));same=a==b;}
    if(!same){Directory.CreateDirectory(Path.GetDirectoryName(target));using(var input=entry.Open())using(var output=File.Create(target))input.CopyTo(output);}
   }
   return root;
  }
  public static string Translate(string prose,bool contracted=true) {
   if(prose.Length>2000000)throw new InvalidOperationException("Choose a smaller reading for textual braille export.");string root=Runtime();
   var start=new ProcessStartInfo(Path.Combine(root,"bin","lou_translate.exe"),"-d en-us-brf.dis "+(contracted?"en-ueb-g2.ctb":"en-ueb-g1.ctb")){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=new UTF8Encoding(false),StandardErrorEncoding=new UTF8Encoding(false)};
   start.EnvironmentVariables["LOUIS_TABLEPATH"]=Path.Combine(root,"share","liblouis","tables");
   using(var process=Process.Start(start)) {
    Task<string> output=process.StandardOutput.ReadToEndAsync(),error=process.StandardError.ReadToEndAsync();
    // Write UTF-8 directly; the default Windows redirected-input encoding loses lyrics.
    byte[] bytes=new UTF8Encoding(false).GetBytes(prose);var writing=process.StandardInput.BaseStream.WriteAsync(bytes,0,bytes.Length).ContinueWith(t=>{if(t.IsFaulted)throw t.Exception;process.StandardInput.Close();});
    if(!process.WaitForExit(20000)){process.Kill();throw new TimeoutException("Braille translation did not finish; no export saved.");}
    writing.GetAwaiter().GetResult();string translated=output.GetAwaiter().GetResult(),diagnostic=error.GetAwaiter().GetResult();if(process.ExitCode!=0)throw new InvalidOperationException("Braille translator failed: "+diagnostic);
    foreach(char c in translated)if(c!='\r'&&c!='\n'&&(c<32||c>95))throw new InvalidDataException("Translator returned non-BRF characters. No export saved.");
    return Paginate(translated,40,25);
   }
  }
  public static string Paginate(string text,int width,int linesPerPage) {
   var result=new StringBuilder();int lines=0;foreach(string original in text.Replace("\r","").Split('\n')) {string line=original;do{int length=Math.Min(width,line.Length);if(line.Length>width){int space=line.LastIndexOf(' ',width-1,width);if(space>0)length=space;}if(lines==linesPerPage){result.Append('\f');lines=0;}result.Append(line.Substring(0,length)).Append("\r\n");lines++;line=line.Substring(length).TrimStart(' ');}while(line.Length>0);}return result.ToString();
  }
 }
 public sealed partial class ReaderForm {
  private async void ExportTextualBraille() {
   if(!HasReading()){statusBox.Text=Loc.T("Open a reading before exporting textual braille.");return;}
   using(var save=new SaveFileDialog{Title=Loc.T("Export textual braille — contracted by default"),Filter="Contracted English textual braille, UEB grade 2 (*.brf)|*.brf|Uncontracted English textual braille, UEB grade 1 (*.brf)|*.brf",DefaultExt="brf",AddExtension=true,FileName=SafeReadingStem()+"-textual-reading.brf"}) {
    if(save.ShowDialog(this)!=DialogResult.OK)return;
    await ExportTextualBrailleToPathAsync(save.FileName,save.FilterIndex==1);
   }
  }
  private async Task ExportTextualBrailleToPathAsync(string path,bool contracted) {
   try {string prose=TextualBraille.Prose(BuildExportText());statusBox.Text=Loc.T("Translating the prose reading to ")+(contracted?Loc.T("contracted"):Loc.T("uncontracted"))+Loc.T(" English braille locally.");string brf=await Task.Run(()=>TextualBraille.Translate(prose,contracted));File.WriteAllText(path,brf,Encoding.ASCII);statusBox.Text=Loc.T("Textual BRF exported: ")+path+Loc.T(". UEB ")+(contracted?Loc.T("contracted"):Loc.T("uncontracted"))+Loc.T("; 40 cells, 25 lines per page. Prose descriptions, not braille music or aligned tab. Review on your braille device; disable a second literary translation.");}
   catch(Exception ex){statusBox.Text=Loc.T("Textual braille export failed: ")+ex.Message;}
  }
 }
}
