using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Threading;using System.Threading.Tasks;using AccessibleGuitarTabReader;using UglyToad.PdfPig.Writer;
class PdfLargerPassagesProbe {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static string Plan(){return InAppRemediation.Json().Serialize(new{reading_text=InAppRemediation.Json().Serialize(new{pages=new[]{new{page=1,kind="music",notation="staff",confirmed=true,measure_count=18},new{page=2,kind="music",notation="staff",confirmed=true,measure_count=18}}})});}
 static string Reply(RepairAttachment a){string xml="<score-partwise><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list><part id='P1'>";for(int n=a.FirstMeasure;n<=a.LastMeasure;n++)xml+="<measure number='"+n+"'><attributes><divisions>1</divisions><time><beats>1</beats><beat-type>4</beat-type></time></attributes><note><pitch><step>C</step><octave>4</octave></pitch><duration>1</duration><voice>1</voice></note><backup><duration>1</duration></backup><note><pitch><step>E</step><octave>3</octave></pitch><duration>1</duration><voice>2</voice></note></measure>";xml+="</part></score-partwise>";return InAppRemediation.Json().Serialize(new{summary="Synthetic two-voice source",coverage="Requested positions",coverage_status="complete",missing_ranges="",page_kind="music",source_notation="staff",warnings="",reading_text="Synthetic",format="musicxml",content=xml});}
 [STAThread]static int Main(){try{AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs e){using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(e.Name).Name+".dll")){if(stream==null)return null;var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);}};Run().GetAwaiter().GetResult();return 0;}catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
 static async Task Run(){
  Check(InAppRemediation.RepairOutputTokens("gpt-6.1-sol")==64000&&PdfDirectPassages.PreferredPositions("gpt-6.1-sol")==8,"Sol receives the larger reply budget and passage target");
  Check(InAppRemediation.RepairOutputTokens("other-model")==16000&&PdfDirectPassages.PreferredPositions("other-model")==4,"Other model budgets retain their existing fallback");
  string root=Path.Combine(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??Path.GetTempPath(),"LargerPassages-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
  var builder=new PdfDocumentBuilder();builder.AddPage(600,800);builder.AddPage(600,800);string source=Path.Combine(root,"Synthetic.pdf");File.WriteAllBytes(source,builder.Build());string hash=PdfRepairCheckpoint.Hash(source);
  var originals=VisualPdfRepair.Pages(InAppRemediation.Load(source));
  var larger=PdfDirectPassages.Parse(Plan(),originals,false,8);Check(larger[1].Select(a=>a.LastMeasure-a.FirstMeasure+1).SequenceEqual(new[]{8,8,2})&&larger[2].Count==3,"Fresh larger planning retains page boundaries and all eighteen positions on each page");
  var old=PdfDirectPassages.Parse(Plan(),originals).OrderBy(p=>p.Key).SelectMany(p=>p.Value).ToList();
  string folder=Path.Combine(root,"Repair progress");var cp=PdfRepairCheckpoint.Create(source,null,"","Recover source",0,"gpt-6.1-sol",null,old,folder);cp.Data.DirectPlanningComplete=true;cp.Data.PreferredStaffPositions=4;cp.Record(InAppRemediation.Parse(Reply(old[0])));cp.Record(InAppRemediation.Parse(Reply(old[1])));
  var bodies=cp.Data.Saved.Select(s=>File.ReadAllBytes(Path.Combine(folder,s.File))).ToArray();var savedHashes=cp.Data.Saved.Select(s=>s.SHA256).ToArray();
  var data=InAppRemediation.Json().DeserializeObject(File.ReadAllText(cp.PathName)) as Dictionary<string,object>;data.Remove("PreferredStaffPositions");File.WriteAllText(cp.PathName,InAppRemediation.Json().Serialize(data));cp=PdfRepairCheckpoint.Load(cp.PathName);
  Check(cp.Data.PreferredStaffPositions==0&&cp.Data.Saved.Count==2,"An older version2 progress file loads with its saved results intact");
  var calls=new List<string>();bool overflow=true;
  var partial=await VisualPdfRepair.RunAsync(cp.RebuildPages(),cp.Data.Request,(a,q,t)=>{
   Check(a.SourcePage>0&&!(a.SourcePage==1&&a.FirstMeasure<=8),"Continuation sends neither a new layout request nor completed music");calls.Add(a.SourcePage+":"+a.FirstMeasure+"-"+a.LastMeasure);
   if(overflow){overflow=false;Check(a.FirstMeasure==9&&a.LastMeasure==16,"Only the unfinished range is enlarged after saved positions1 through8");throw new IncompleteModelResponseException("max_output_tokens","Synthetic bounded overflow");}
   if(a.SourcePage==1&&a.FirstMeasure==13)throw new OperationCanceledException();return Task.FromResult(Reply(a));
  },null,folder,CancellationToken.None,false,cp,true,8);
  Check(!partial.CanApply&&calls.SequenceEqual(new[]{"1:9-16","1:9-12","1:13-16"})&&cp.Data.Saved.Count==3,"An oversized enlarged group splits only its unfinished range; later cancellation retains the completed half");
  cp=PdfRepairCheckpoint.Load(cp.PathName);Check(cp.Data.PreferredStaffPositions==8,"The chosen group size survives cancellation and reload");calls.Clear();
  var full=await VisualPdfRepair.RunAsync(cp.RebuildPages(),cp.Data.Request,(a,q,t)=>{calls.Add(a.SourcePage+":"+a.FirstMeasure+"-"+a.LastMeasure);return Task.FromResult(Reply(a));},null,folder,CancellationToken.None,false,cp,true,8);
  Check(full.CanApply&&calls.SequenceEqual(new[]{"1:13-16","1:17-18","2:1-8","2:9-16","2:17-18"}),"Reload keeps the prior overflow split instead of repeatedly enlarging a range that already overflowed");
  for(int i=0;i<2;i++)Check(File.ReadAllBytes(Path.Combine(folder,cp.Data.Saved[i].File)).SequenceEqual(bodies[i])&&cp.Data.Saved[i].SHA256==savedHashes[i],"An earlier saved reply and its hash remain byte identical");
  var xml=new System.Xml.XmlDocument();xml.LoadXml(full.Content);Check(xml.SelectNodes("//part/measure").Count==36&&xml.SelectNodes("//note").Count==72,"Larger continuation preserves all thirty-six positions and both voices exactly once");
  Check(PdfRepairCheckpoint.Hash(source)==hash,"Planning continuation and splitting preserve the original PDF");
  Console.WriteLine("Larger-passage continuation checks passed with simulated replies; no live provider request.");
 }
}
