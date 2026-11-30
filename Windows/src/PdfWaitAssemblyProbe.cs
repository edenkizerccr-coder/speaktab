using System;using System.IO;using System.Linq;using System.Reflection;using System.Threading;using System.Threading.Tasks;using System.Collections.Generic;using AccessibleGuitarTabReader;
class PdfWaitAssemblyProbe {
 static void Check(bool value,string text){if(!value)throw new Exception(text);Console.WriteLine("PASS: "+text);}
 static string Score(int number,string note=null,string attributes=null){return "<score-partwise><part-list><score-part id='P1'><part-name>Violin</part-name></score-part></part-list><part id='P1'><measure number='"+number+"'><attributes><divisions>1</divisions><time><beats>1</beats><beat-type>4</beat-type></time>"+attributes+"</attributes>"+(note??"<note><pitch><step>C</step><octave>4</octave></pitch><duration>1</duration><type>quarter</type></note>")+"</measure></part></score-partwise>";}
 static string Json(string xml){return InAppRemediation.Json().Serialize(new{summary="Synthetic test",coverage="Requested original measure",coverage_status="complete",missing_ranges="",page_kind="music",source_notation="staff",warnings="Synthetic; no live model",reading_text="Source reading",format="musicxml",content=xml});}
 static async Task WaitChecks(){
  Check(PdfRepairConnection.PassageTimeout==TimeSpan.FromMinutes(30)&&PdfRepairConnection.StreamQuietTimeout==TimeSpan.FromMinutes(10),"PDF repair has longer per-passage and quiet-stream waits, independent of whole-score duration");
  var delayed=new TaskCompletionSource<string>();Task delayedSender=Task.Run(async()=>{await Task.Delay(70);delayed.SetResult("reply");});
  string line=await PdfRepairConnection.ReadLineAsync(()=>delayed.Task,CancellationToken.None,TimeSpan.FromMilliseconds(350));
  await delayedSender;
  Check(line=="reply","A quiet but continuing reply is awaited rather than declared a failed connection");
  bool timedOut=false;try{await PdfRepairConnection.ReadLineAsync(()=>new TaskCompletionSource<string>().Task,CancellationToken.None,TimeSpan.FromMilliseconds(30));}catch(TimeoutException){timedOut=true;}
  Check(timedOut,"A truly silent stream still ends after its configured waiting limit");
  bool cancelled=false;using(var stop=new CancellationTokenSource(30)){try{await PdfRepairConnection.ReadLineAsync(()=>new TaskCompletionSource<string>().Task,stop.Token,TimeSpan.FromMinutes(10));}catch(OperationCanceledException){cancelled=true;}}
  Check(cancelled,"Cancel remains responsive while waiting for a silent stream");
  int calls=0;string result=await PdfRepairConnection.SendAsync(async token=>{calls++;string next=calls==1?null:"finished";await Task.Yield();return PdfRepairConnection.RequireCompletedStream(next,false);},CancellationToken.None,null);
  Check(calls==2&&result=="finished","A prematurely closed response stream automatically retries only that unfinished passage");
  Check(PdfRepairConnection.RequireCompletedStream(null,true)==null,"A genuinely completed stream is not mistaken for an interrupted request");
 }
 static async Task AssemblyChecks(string root){
  Check(PdfRepairValidation.Check(Score(1),1,1)=="","A correctly numbered and timed passage passes the assembly check");
  Check(PdfRepairValidation.Check(Score(2),1,1).Contains("measure label"),"A provider's complete label cannot hide a wrong original measure number");
  Check(PdfRepairValidation.Check(Score(1),1,2).Contains("requires 2"),"An omitted measure is detected before a passage is joined");
  string shortNote="<note><pitch><step>C</step><octave>4</octave></pitch><duration>1</duration></note>";
  Check(PdfRepairValidation.Check(Score(1,shortNote).Replace("<divisions>1","<divisions>2"),1,1).Contains("written meter"),"Short or scrambled duration totals are rejected instead of being padded with invented rests");
  Check(PdfRepairValidation.Check(Score(1,shortNote).Replace("<duration>1","<duration>2"),1,1).Contains("written meter"),"Overfilled measures are rejected before final assembly");
  string chord=shortNote+"<note><chord/><pitch><step>E</step><octave>4</octave></pitch><duration>1</duration></note>";
  Check(PdfRepairValidation.Check(Score(1,chord),1,1)=="","Simultaneous chord tones count once toward measure duration");
  Check(PdfRepairValidation.Check(Score(1,shortNote+"<backup><duration>1</duration></backup>"+shortNote),1,1)=="","Independent voices with backup retain their simultaneous timing");
  string pickup=Score(1,shortNote).Replace("<divisions>1","<divisions>2").Replace("<measure number='1'>","<measure number='1' implicit='yes'>");
  Check(PdfRepairValidation.Check(pickup,1,1)=="","An explicitly notated pickup remains short without invented padding");
  Check(PdfRepairValidation.Check(Score(1).Substring(0,100),1,1).Length>0,"Truncated XML cannot be marked as a complete passage");
  string first=Score(1);string part=first.Substring(first.IndexOf("<part id='P1'>"),first.IndexOf("</score-partwise>")-first.IndexOf("<part id='P1'>"));
  string multi=first.Replace("</part-list>","<score-part id='P2'><part-name>Bass</part-name></score-part></part-list>").Replace("</score-partwise>",part.Replace("id='P1'","id='P2'")+"</score-partwise>");
  Check(PdfRepairValidation.Check(multi,1,1)=="","Separate named parts retain their own complete requested measure ranges");
  string empty=multi.Replace(part.Replace("id='P1'","id='P2'"),"<part id='P2'></part>");
  Check(PdfRepairValidation.Check(empty,1,1).Contains("Part P2"),"A missing measure in another part cannot be hidden by a complete first part");
  var scopes=new List<RepairAttachment>{new RepairAttachment{Name="Synthetic.pdf",SourcePage=1,SourcePageCount=2,FirstMeasure=1,LastMeasure=1},new RepairAttachment{Name="Synthetic.pdf",SourcePage=2,SourcePageCount=2,FirstMeasure=2,LastMeasure=2}};
  int calls=0;var requests=new List<string>();
  var repaired=await VisualPdfRepair.RunAsync(scopes,"Recover all original measures and exact written rhythm",(scope,request,token)=>{calls++;requests.Add(request);return Task.FromResult(Json(Score(calls==1?9:scope.FirstMeasure)));},null,Path.Combine(root,"automatic-correction"),CancellationToken.None);
  Check(repaired.CanApply&&calls==3,"A wrong measure is automatically corrected once, then the next passage and final assembly continue without user intervention");
  Check(requests[1].Contains("ONE BOUNDED MEASURE AND TIMING CORRECTION")&&requests[1].Contains("measure label 9")&&requests[2].Contains("Earlier part identities"),"The correction uses the actual failure and subsequent requests retain part identities");
  Check(File.Exists(Path.Combine(root,"automatic-correction","page-001-assembly-rejected-response.json"))&&File.Exists(Path.Combine(root,"automatic-correction","page-001-assembly-correction-response.json")),"The first reply and automatic correction are both retained for review");
  string source=Path.Combine(root,"Synthetic.pdf");File.WriteAllText(source,"Synthetic source identity only; no provider calls.");
  var saved=PdfRepairCheckpoint.Create(source,null,"","Recover complete source",0,"mock","high",scopes,Path.Combine(root,"completed","Repair progress"));
  saved.Record(InAppRemediation.Parse(Json(Score(1))));saved.Record(InAppRemediation.Parse(Json(Score(2))));saved.Data.StopReason="Historical connection closed";saved.Save();
  var hashes=saved.Data.Saved.Select(s=>s.SHA256).ToArray();int sends=0;
  var final=await VisualPdfRepair.RunAsync(scopes,saved.Data.Request,(scope,request,token)=>{sends++;throw new Exception("No completed passage may be resent");},null,saved.Folder,CancellationToken.None,false,saved);
  Check(final.CanApply&&sends==0&&hashes.SequenceEqual(saved.Data.Saved.Select(s=>s.SHA256)),"All-received saved passages are automatically collated despite a stale stop reason, with no model requests or altered replies");
 }
 [STAThread]static int Main(){try{
  AppDomain.CurrentDomain.AssemblyResolve+=delegate(object s,ResolveEventArgs a){using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(a.Name).Name+".dll")){if(stream==null)return null;var b=new byte[stream.Length];stream.Read(b,0,b.Length);return Assembly.Load(b);}};
  string root=Path.Combine(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??Path.GetTempPath(),"pdf-wait-assembly-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
  WaitChecks().GetAwaiter().GetResult();AssemblyChecks(root).GetAwaiter().GetResult();
  Console.WriteLine("All generic PDF wait and automatic assembly checks passed.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e);return 1;}}
}
