using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class LyricsOnlyPdfProbe {
 static void Check(bool value,string description){if(!value)throw new Exception(description);Console.WriteLine("PASS: "+description);}
 static string Reply(string words,bool complete){return InAppRemediation.Json().Serialize(new{
  summary="Synthetic source words",coverage="Requested source page words",coverage_status=complete?"complete":"partial",
  missing_ranges=complete?"":"Last source word unreadable",page_kind="music",source_notation="lyrics",
  warnings="Synthetic fixture; compare against original",reading_text="Source words retained",format="txt",content=words
 });}
 [STAThread]static int Main(){try{
  AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs args){
   using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(args.Name).Name+".dll")){
    if(stream==null)return null;var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);
   }
  };
  string folder=Path.Combine(Path.GetTempPath(),"SpeakTabLyricsPdf-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
  try{
   var pages=new[]{
    new RepairAttachment{Name="Lyrics.pdf",Kind="document",MediaType="application/pdf",Data="synthetic",SourcePage=1,SourcePageCount=2},
    new RepairAttachment{Name="Lyrics.pdf",Kind="document",MediaType="application/pdf",Data="synthetic",SourcePage=2,SourcePageCount=2}
   };
   string first="First supplied lyric line.",second="Second supplied lyric line.";int calls=0;
   var result=VisualPdfRepair.RunAsync(pages,"Read supplied words",(part,question,token)=>{
    calls++;return Task.FromResult(Reply(calls==1?first:second,true));
   },null,Path.Combine(folder,"complete"),CancellationToken.None).GetAwaiter().GetResult();
   Check(calls==2&&result.TextOnly&&!result.Importable&&!result.CanApply&&result.CompleteRequestedScope,
    "Both lyrics-only pages return a complete text review without a playable score");
   Check(result.Content==first+"\r\n\r\n"+second&&File.Exists(Path.Combine(folder,"complete","page-001.txt"))&&
    File.Exists(Path.Combine(folder,"complete","page-002.txt")),
    "Page-order words and independent complete page files are retained");
   Check(!result.Validation.Contains("measure encoding")&&!result.Warnings.Contains("Text-tab navigation"),
    "Lyrics-only recovery has no invented measure or TAB warning");
   calls=0;
   var partial=VisualPdfRepair.RunAsync(pages,"Read supplied words",(part,question,token)=>{
    calls++;return Task.FromResult(Reply(calls==1?first:second,false));
   },null,Path.Combine(folder,"partial"),CancellationToken.None).GetAwaiter().GetResult();
   Check(calls==2&&partial.TextOnly&&!partial.CompleteRequestedScope&&partial.MissingRanges.Contains("Last source word unreadable"),
    "Uncertain lyric words stay explicit in a provisional text review");
   string opened=Path.Combine(folder,"Returned lyrics.txt");File.WriteAllText(opened,result.Content);
   using(var reader=ReaderProbeSetup.Create()){
    reader.OpenPath(opened);var field=BindingFlags.NonPublic|BindingFlags.Instance;
    var text=(TextBox)typeof(ReaderForm).GetField("sourceBox",field).GetValue(reader);
    Check(text.ReadOnly&&text.Text==result.Content&&typeof(ReaderForm).GetField("beatChart",field).GetValue(reader)==null,
     "Combined lyrics open read-only in Reader with no invented chord chart");
   }
  }finally{
   string target=Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar);
   string temporaryRoot=Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar)+Path.DirectorySeparatorChar;
   if(!target.StartsWith(temporaryRoot,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Probe cleanup must stay inside the temporary root.");
   Directory.Delete(target,true);
  }
  return 0;
 }catch(Exception error){Console.WriteLine("FAIL: "+error.GetBaseException());return 1;}}
}
