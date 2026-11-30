using System;using System.IO;using System.Linq;using System.Threading;using System.Threading.Tasks;using System.Xml;using AccessibleGuitarTabReader;
class CurrentPdfCoverage99Probe {
 static int assertions;static void Check(bool ok,string label){if(!ok)throw new Exception(label);assertions++;Console.WriteLine("PASS "+label);}
 static string Xml(int bar){return "<score-partwise><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list><part id='P1'><measure number='"+bar+"'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes><note><pitch><step>C</step><octave>4</octave></pitch><duration>4</duration><type>whole</type></note></measure></part></score-partwise>";}
 static string Reply(int bar,bool complete=true){return InAppRemediation.Json().Serialize(new {summary="Synthetic",coverage="Page "+bar+", printed measure "+bar,coverage_status=complete?"complete":"partial",missing_ranges=complete?"":"Page "+bar+" remaining source notation",page_kind="music",source_notation="staff",warnings="Synthetic",reading_text="Retained source instruction page "+bar,format="musicxml",content=Xml(bar)});}
 static int Notes(RepairResult r){var d=new XmlDocument();d.LoadXml(r.Content);return d.SelectNodes("//note").Count;}
 static int Main(){try{
  string root=Path.Combine(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??Path.GetTempPath(),"Coverage99");Directory.CreateDirectory(root);
  var pages=new[]{new RepairAttachment{Name="Page1.pdf",Kind="document",MediaType="application/pdf",Data="fixture",SourcePage=1,SourcePageCount=2},new RepairAttachment{Name="Page2.pdf",Kind="document",MediaType="application/pdf",Data="fixture",SourcePage=2,SourcePageCount=2}};int calls=0;
  var full=VisualPdfRepair.RunAsync(pages,"Recover all original notation",(a,q,t)=>Task.FromResult(Reply(++calls)),null,Path.Combine(root,"full"),CancellationToken.None).GetAwaiter().GetResult();
  Check(calls==2&&full.CanApply&&Notes(full)==2,"Complete MusicXML pages retain both original measures and events");
  Check(full.Coverage.Contains("Page 1")&&full.Coverage.Contains("Page 2"),"Combined coverage retains both original page declarations");
  Check(full.Content.Contains("Retained source instruction page 1")&&full.Content.Contains("Retained source instruction page 2"),"AI descriptive page text stays in the structured score metadata");
  Check(File.Exists(Path.Combine(root,"full/page-001.musicxml"))&&File.Exists(Path.Combine(root,"full/page-002.musicxml")),"Every completed XML passage is saved independently");
  calls=0;var partial=VisualPdfRepair.RunAsync(pages,"Recover original notation",(a,q,t)=>Task.FromResult(Reply(++calls,calls!=1)),null,Path.Combine(root,"partial"),CancellationToken.None).GetAwaiter().GetResult();
  Check(calls==2&&partial.Importable&&!partial.CanApply&&Notes(partial)==2,"Partial first page preserves both pages as a provisional reading");
  Check(partial.MissingRanges.Contains("Page 1 remaining")&&!partial.CompleteRequestedScope,"A later complete page cannot erase the first page gap");
  calls=0;var failure=VisualPdfRepair.RunAsync(pages,"Recover all notation",(a,q,t)=>{if(++calls==2)throw new IOException("Synthetic stopped connection");return Task.FromResult(Reply(1));},null,Path.Combine(root,"failure"),CancellationToken.None).GetAwaiter().GetResult();
  Check(calls==2&&failure.Importable&&!failure.CanApply&&Notes(failure)==1,"Connection failure retains earlier music without fabricating the missing page");
  Check(failure.Warnings.Contains("Synthetic stopped connection")&&File.Exists(Path.Combine(root,"failure/page-001.musicxml")),"Actual connection cause and received passage remain available");
  using(var cancel=new CancellationTokenSource()){cancel.Cancel();calls=0;var stopped=VisualPdfRepair.RunAsync(pages,"Recover all notation",(a,q,t)=>{calls++;return Task.FromResult(Reply(1));},null,Path.Combine(root,"cancel"),cancel.Token).GetAwaiter().GetResult();Check(calls==0&&!stopped.CanApply,"Cancelled work sends no next passage");}
  calls=0;var malformed=VisualPdfRepair.RunAsync(pages,"Recover all notation",(a,q,t)=>Task.FromResult(++calls==1?"Invalid synthetic response":Reply(2)),null,Path.Combine(root,"malformed"),CancellationToken.None).GetAwaiter().GetResult();
  Check(calls==2&&malformed.Importable&&!malformed.CanApply&&Notes(malformed)==1,"Malformed first page retains later recovered music provisionally");
  Check(File.ReadAllText(Path.Combine(root,"malformed/page-001-response.json"))=="Invalid synthetic response","Raw malformed response is retained for recovery");
  Console.WriteLine("COMPLETED "+assertions+" current structured PDF coverage assertions");return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}}
}
