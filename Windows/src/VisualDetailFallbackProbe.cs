using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;
using AccessibleGuitarTabReader;

class VisualDetailFallbackProbe {
 static void Check(bool value,string message){if(!value)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static RepairAttachment Fixture(bool rotated=false){
  var builder=new PdfDocumentBuilder();var font=builder.AddStandard14Font(Standard14Font.Helvetica);var page=builder.AddPage(300,400);
  page.AddText("Synthetic two-bar TAB source: string1 fret5, then fret7",8,new PdfPoint(20,350),font);
  for(int i=0;i<6;i++)page.DrawLine(new PdfPoint(20,250-i*8),new PdfPoint(280,250-i*8),.4);
  if(rotated)page.SetRotation(new PageRotationDegrees(90));
  return new RepairAttachment{Name="Original page3 of4.pdf",Kind="document",MediaType="application/pdf",Data=Convert.ToBase64String(builder.Build()),SourcePage=3,SourcePageCount=4};
 }
 static string Response(bool complete){
  string content=complete?"1|--5--|--7--|\n2|-----|-----|\n3|-----|-----|\n4|-----|-----|\n5|-----|-----|\n6|-----|-----|\n":"1|--5--|\n2|-----|\n3|-----|\n4|-----|\n5|-----|\n6|-----|\n";
  return new JavaScriptSerializer().Serialize(new{summary="Synthetic original page3 recovery",coverage=complete?"Original page3, both requested bars":"Original page3, first requested bar only",coverage_status=complete?"complete":"partial",missing_ranges=complete?"":"Original page3, bar2 crowded fret unreadable",page_kind="music",source_notation="tablature",warnings="Synthetic local test only. Exact durations unencoded.",reading_text=complete?"Original page3: string1 fret5, then fret7. Both original bars accounted for.":"Original page3 bar1: string1 fret5. Bar2 remains uncertain.",format="txt",content=content});
 }
 static int Main(){try{
  AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs args){
   using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(args.Name).Name+".dll")){
    if(stream==null)return null;var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);
   }
  };
  return Run();
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
 static int Run(){
  string folder=Path.GetFullPath("work/visual-detail-fallback-probe-"+Guid.NewGuid().ToString("N"));
  var original=Fixture();string originalData=original.Data;var pages=new[]{original};int calls=0;string partial=Response(false),complete=Response(true);
  string caseFolder=Path.Combine(folder,"recovered");
  var recovered=VisualPdfRepair.RunAsync(pages,"Recover both bars on original page3",(attachment,question,token)=>{
   calls++;
   if(calls==1)Check(Object.ReferenceEquals(attachment,original),"First fake send receives the untouched original single page");
   else{
    Check(!Object.ReferenceEquals(attachment,original)&&attachment.SourcePage==3&&attachment.SourcePageCount==4&&question.Contains("original page 3 of 4")&&question.Contains("FIVE VIEWS OF THE SAME ORIGINAL PAGE")&&question.Contains("never append or duplicate overlapping views"),
     "The detail request preserves source-page identity and expressly forbids treating overlap as extra music");
    using(var pdf=PdfDocument.Open(Convert.FromBase64String(attachment.Data)))Check(pdf.NumberOfPages==5,"The second fake send contains a real five-view PDF attachment");
   }
   return Task.FromResult(calls==1?partial:complete);
  },null,caseFolder,CancellationToken.None,true).GetAwaiter().GetResult();
  var tab=TabParser.Parse(recovered.Content);
  Check(calls==2&&recovered.CanApply&&tab.Events.Count==2&&tab.Events[0].Frets[0]==5&&tab.Events[1].Frets[0]==7,
   "A complete one-page detail result replaces its partial section with exactly two source attacks, without overlap duplicates");
  Check(original.Data==originalData&&File.ReadAllText(Path.Combine(caseFolder,"page-001-response.json"))==partial&&File.Exists(Path.Combine(caseFolder,"page-001-before-detail-response.json"))&&File.Exists(Path.Combine(caseFolder,"page-001-detail-views.pdf"))&&File.ReadAllText(Path.Combine(caseFolder,"page-001-detail-response.json"))==complete,
   "Original attachment and first partial response remain alongside the detail PDF and exact second response");

  calls=0;
  string clipped=complete.Replace("6|-----|-----|\\n","");
  var invalidResult=InAppRemediation.Parse(clipped);InAppRemediation.RequireTablature(invalidResult);
  Check(invalidResult.CompleteRequestedScope&&!invalidResult.Importable,
   "A provider-complete five-row response is rejected by the real six-string validator");
  var repairedLayout=VisualPdfRepair.RunAsync(pages,"Recover both bars",(attachment,question,token)=>{
   calls++;
   if(calls==2)Check(question.Contains("Reader validation:")&&question.Contains("five original music pages")&&question.Contains("six original strings"),
    "A rejected complete result reaches enlarged views with its actual string-count failure");
   return Task.FromResult(calls==1?clipped:complete);
  },null,Path.Combine(folder,"complete-but-rejected"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&repairedLayout.CanApply&&TabParser.Parse(repairedLayout.Content).Events.Count==2,
   "A complete label cannot skip the second visual method when its returned layout is unimportable");

  calls=0;
  var neutral=VisualPdfRepair.RunAsync(pages,"Recover an accurate accessible reading",(attachment,question,token)=>{
   calls++;return Task.FromResult(calls==1?"A malformed first response":complete);
  },null,Path.Combine(folder,"neutral-malformed"),CancellationToken.None).GetAwaiter().GetResult();
  Check(calls==2&&neutral.CanApply&&TabParser.Parse(neutral.Content).Events.Count==2,
   "The ordinary accessible-reading request also gets a second visual method after malformed output");
  Check(File.ReadAllText(Path.Combine(folder,"neutral-malformed/page-001-before-detail-response.json")).Contains("page 3"),
   "An unparseable response keeps its actual original page3 identity in the recovery handoff");

  calls=0;
  var stillPartial=VisualPdfRepair.RunAsync(pages,"Recover both bars",(attachment,question,token)=>{calls++;return Task.FromResult(partial);},null,Path.Combine(folder,"still-partial"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&stillPartial.Importable&&!stillPartial.CanApply&&stillPartial.CoverageStatus=="partial"&&stillPartial.MissingRanges.Contains("bar2")&&TabParser.Parse(stillPartial.Content).Events.Count==1,
   "An unresolved detail result stays partial after one inspection and cannot trigger another detail request or manufacture the missing bar");

  calls=0;
  var malformed=VisualPdfRepair.RunAsync(pages,"Recover both bars",(attachment,question,token)=>{calls++;return Task.FromResult(calls==1?partial:"Synthetic malformed detail JSON");},null,Path.Combine(folder,"malformed-detail"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&malformed.Importable&&!malformed.CanApply&&malformed.MissingRanges.Contains("bar2")&&TabParser.Parse(malformed.Content).Events.Count==1&&File.ReadAllText(Path.Combine(folder,"malformed-detail/page-001-detail-response.json"))=="Synthetic malformed detail JSON",
   "A malformed detail response preserves the original partial music and raw diagnostic without upgrading coverage");

  calls=0;
  var rotated=VisualPdfRepair.RunAsync(new[]{Fixture(true)},"Recover both bars",(attachment,question,token)=>{calls++;return Task.FromResult(partial);},null,Path.Combine(folder,"rotated"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==1&&rotated.Importable&&!rotated.CanApply&&rotated.Warnings.Contains("rotated")&&rotated.MissingRanges.Contains("bar2"),
   "Unsupported rotation prevents a detail send while preserving the original partial score and exact missing passage");
  calls=0;
  var invalid=Fixture();invalid.Data="invalid source base64";
  var badSource=VisualPdfRepair.RunAsync(new[]{invalid},"Recover both bars",(attachment,question,token)=>{calls++;return Task.FromResult(partial);},null,Path.Combine(folder,"invalid-source"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==1&&badSource.Importable&&!badSource.CanApply&&badSource.Warnings.Replace("-","").ToLowerInvariant().Contains("base64")&&badSource.MissingRanges.Contains("bar2"),
   "Invalid crop input is not resent or replaced with invented detail views; earlier partial music remains available");

  calls=0;var cancel=new CancellationTokenSource();
  var cancelled=VisualPdfRepair.RunAsync(pages,"Recover both bars",(attachment,question,token)=>{calls++;return Task.FromResult(partial);},message=>{if(message.Contains("Inspecting overlapping detail views"))cancel.Cancel();},Path.Combine(folder,"cancelled"),cancel.Token,true).GetAwaiter().GetResult();
  Check(calls==1&&cancelled.Importable&&!cancelled.CanApply&&TabParser.Parse(cancelled.Content).Events.Count==1&&cancelled.Reading.Contains("string1 fret5")&&cancelled.MissingRanges.Contains("cancelled")&&File.ReadAllText(Path.Combine(folder,"cancelled/page-001-response.json"))==partial&&File.Exists(Path.Combine(folder,"cancelled/page-001-before-detail-response.json"))&&!File.Exists(Path.Combine(folder,"cancelled/page-001-detail-response.json")),
   "Cancellation before the detail send preserves the usable first attack and accessible reading without applying an incomplete score");
  Check(File.Exists(Path.Combine(folder,"cancelled/page-001-partial.txt"))&&File.ReadAllText(Path.Combine(folder,"cancelled/page-001-reading.txt")).Contains("string1 fret5"),
   "The interrupted current page is saved as readable partial notation and prose, rather than only raw response JSON");
  return 0;
 }
}
