using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using AccessibleGuitarTabReader;

class VisualEncodingRetryProbe {
 static void Check(bool value,string message) {
  if(!value)throw new Exception(message);
  Console.WriteLine("PASS: "+message);
 }
 static string Response(string content,string status="complete",string missing="",string notation="tablature") {
  return new JavaScriptSerializer().Serialize(new {
   summary="Synthetic page response",coverage="Requested synthetic source page",coverage_status=status,
   missing_ranges=missing,page_kind="music",source_notation=notation,warnings="Synthetic local encoding check; no provider called.",
   reading_text="Two source attacks on string 1, each fret 9 with a printed hammer-on to10.",format="txt",content=content
  });
 }
 static string Staff(string top) {
  string blank=new string('-',top.Length-1)+"|";
  return "Title: Synthetic encoding fixture\n1|"+top+"\n2|"+blank+"\n3|"+blank+"\n4|"+blank+"\n5|"+blank+"\n6|"+blank+"\n";
 }
 static string TwoBars(bool aligned) {
  return "1|--9--|--10--|\n2|"+(aligned?"-----|------|":"---|--------|")+"\n3|-----|------|\n4|-----|------|\n5|-----|------|\n6|-----|------|\n";
 }
 static void SavedBoth(string folder,string first,string second) {
  Check(File.ReadAllText(Path.Combine(folder,"page-001-response.json"))==first&&
        File.ReadAllText(Path.Combine(folder,"page-001-encoding-rejected-response.json"))==first&&
        File.ReadAllText(Path.Combine(folder,"page-001-encoding-correction-response.json"))==second,
        "Both the original rejected page response and the single correction remain saved exactly");
 }
 static int Main() {try {
  AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs args) {
   using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(args.Name).Name+".dll")) {
    if(stream==null)return null;
    var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);
   }
  };
  string folder=Path.GetFullPath("work/visual-encoding-retry-probe-"+Guid.NewGuid().ToString("N"));
  var original=new RepairAttachment{Name="Original synthetic page.pdf",Kind="document",MediaType="application/pdf",Data="unchanged original page payload"};
  var pages=new[]{original};int calls=0;
  string invalid=Response(Staff("--9h109h10--|"));
  string corrected=Response(Staff("--9h10--9h10--|"));
  var rejected=InAppRemediation.Parse(invalid);
  Check(!rejected.Importable&&rejected.Validation.Contains("fret lies outside"),
   "The real tablature validator rejects a concatenated hammer-on target that becomes fret109");
  string caseFolder=Path.Combine(folder,"concatenated");
  var fixedResult=VisualPdfRepair.RunAsync(pages,"Recover all supplied TAB notes",(attachment,question,token)=> {
   calls++;
   Check(Object.ReferenceEquals(attachment,original)&&attachment.Data=="unchanged original page payload",
    "Each encoding attempt receives the same unchanged original page attachment");
   if(calls==2)Check(question.Contains("ONE BOUNDED ENCODING CORRECTION")&&question.Contains("fret lies outside")&&question.Contains("same character column")&&question.Contains("9h109h10"),
    "The one correction request includes the real validator reason and safe alignment/attack-separation instructions");
   return Task.FromResult(calls==1?invalid:corrected);
  },null,caseFolder,CancellationToken.None,true).GetAwaiter().GetResult();
  var fixedTab=TabParser.Parse(fixedResult.Content);
  Check(calls==2&&fixedResult.CanApply&&fixedTab.Events.Count==2&&fixedTab.Events.All(e=>e.Frets[0]==9&&e.Description.Contains("hammer on to fret 10")),
   "One formatting correction preserves two distinct source9-to10 hammer-on attacks and then stops");
  SavedBoth(caseFolder,invalid,corrected);

  calls=0;string badBars=Response(TwoBars(false));string goodBars=Response(TwoBars(true));
  Check(!InAppRemediation.Parse(badBars).Importable&&InAppRemediation.Parse(badBars).Validation.Contains("unequal internal bar lines"),
   "The real validator rejects unequal internal bar columns before a correction is requested");
  caseFolder=Path.Combine(folder,"bar-alignment");
  var aligned=VisualPdfRepair.RunAsync(pages,"Recover TAB",(attachment,question,token)=> {
   calls++;Check(Object.ReferenceEquals(attachment,original),"Bar correction reuses the same original page");
   return Task.FromResult(calls==1?badBars:goodBars);
  },null,caseFolder,CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&aligned.CanApply&&TabParser.Parse(aligned.Content).Events.Count==2,
   "One corrected six-row bar layout imports both source attacks");
  SavedBoth(caseFolder,badBars,goodBars);

  calls=0;
  string lateNote=Response("1|--9--|\n2|-------10--|\n3|-----------|\n4|-----------|\n5|-----------|\n6|-----------|\n");
  string paddedEnding=Response("1|--9--------|\n2|-------10--|\n3|-----------|\n4|-----------|\n5|-----------|\n6|-----------|\n");
  Check(!InAppRemediation.Parse(lateNote).Importable&&InAppRemediation.Parse(lateNote).Validation.Contains("musical symbols beyond another string"),
   "The real validator rejects a late note beyond another string's closing bar");
  caseFolder=Path.Combine(folder,"closing-bar");
  var ending=VisualPdfRepair.RunAsync(pages,"Recover TAB",(attachment,question,token)=> {
   calls++;return Task.FromResult(calls==1?lateNote:paddedEnding);
  },null,caseFolder,CancellationToken.None,true).GetAwaiter().GetResult();
  var endingTab=TabParser.Parse(ending.Content);
  Check(calls==2&&ending.CanApply&&endingTab.Events.Count==2&&endingTab.Events[0].Frets[0]==9&&endingTab.Events[1].Frets[1]==10,
   "One padded closing-bar correction preserves the earlier and later notes without clipping the late string");
  SavedBoth(caseFolder,lateNote,paddedEnding);

  calls=0;
  string ignoredRest=Response(Staff("--9--r--10--|"));
  string explicitRest=Response(Staff("--9--R--10--|"));
  Check(!InAppRemediation.Parse(ignoredRest).Importable&&InAppRemediation.Parse(ignoredRest).Validation.Contains("unconsumed lowercase r"),
   "The real validator rejects a standalone lowercase r that would otherwise silently lose the source rest");
  caseFolder=Path.Combine(folder,"standalone-rest");
  var restFixed=VisualPdfRepair.RunAsync(pages,"Recover both notes and the explicit source rest",(attachment,question,token)=> {
   calls++;Check(Object.ReferenceEquals(attachment,original)&&attachment.Data=="unchanged original page payload",
    "Rest correction receives the same unchanged original source page");
   if(calls==2)Check(question.Contains("ONE BOUNDED ENCODING CORRECTION")&&question.Contains("unconsumed lowercase r")&&question.Contains("uppercase R"),
    "Rest correction is one bounded formatting request explaining the real ignored-marker reason");
   return Task.FromResult(calls==1?ignoredRest:explicitRest);
  },null,caseFolder,CancellationToken.None,true).GetAwaiter().GetResult();
  var restTab=TabParser.Parse(restFixed.Content);
  Check(calls==2&&restFixed.CanApply&&restTab.Events.Count==3&&restTab.Events[0].Frets[0]==9&&
   restTab.Events[1].IsRest&&restTab.Events[2].Frets[0]==10,
   "One lowercase-to-uppercase rest correction preserves both notes and the intervening silent position");
  SavedBoth(caseFolder,ignoredRest,explicitRest);

  calls=0;caseFolder=Path.Combine(folder,"still-invalid");
  var stillInvalid=VisualPdfRepair.RunAsync(pages,"Recover TAB",(attachment,question,token)=> {
   calls++;return Task.FromResult(invalid);
  },null,caseFolder,CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&!stillInvalid.CanApply&&!stillInvalid.Importable,
   "A second invalid response remains unapplied and cannot trigger a third request");
  SavedBoth(caseFolder,invalid,invalid);

  calls=0;
  var transport=VisualPdfRepair.RunAsync(pages,"Recover TAB",(attachment,question,token)=> {
   calls++;throw new IOException("Synthetic connection closed before response");
  },null,Path.Combine(folder,"transport"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==1&&!transport.CanApply&&transport.MissingRanges.Contains("connection closed"),
   "A transport failure is not retried as a formatting correction");

  calls=0;string seven="1|--9--|\n2|-----|\n3|-----|\n4|-----|\n5|-----|\n6|-----|\n7|-----|\n";
  var unsupported=VisualPdfRepair.RunAsync(pages,"Preserve all seven source strings",(attachment,question,token)=> {
   calls++;return Task.FromResult(Response(seven,"partial","Seven-string playable layout unsupported","unsupported"));
  },null,Path.Combine(folder,"seven-string"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==1&&!unsupported.CanApply,
   "An unsupported seven-string source is not resent or converted into six strings by an encoding retry");

  calls=0;
  var partial=VisualPdfRepair.RunAsync(pages,"Recover all source TAB notes",(attachment,question,token)=> {
   calls++;return Task.FromResult(Response(Staff("--9h10--9h10--|"),"partial","Requested source bar2 notes unreadable"));
  },null,Path.Combine(folder,"semantic-partial"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==1&&partial.Importable&&!partial.CanApply&&partial.MissingRanges.Contains("bar2 notes unreadable"),
   "Semantically missing notes stay partial without a formatting retry or silent upgrade");

  calls=0;var alreadyCancelled=new CancellationTokenSource();alreadyCancelled.Cancel();
  var cancelledBefore=VisualPdfRepair.RunAsync(pages,"Recover TAB",(attachment,question,token)=> {
   calls++;return Task.FromResult(corrected);
  },null,Path.Combine(folder,"cancel-before"),alreadyCancelled.Token,true).GetAwaiter().GetResult();
  Check(calls==0&&!cancelledBefore.CanApply,"Cancellation before the first attempt prevents every request");
  calls=0;var cancelAfterResponse=new CancellationTokenSource();
  var cancelled=VisualPdfRepair.RunAsync(pages,"Recover TAB",(attachment,question,token)=> {
   calls++;cancelAfterResponse.Cancel();return Task.FromResult(invalid);
  },null,Path.Combine(folder,"cancel-before-correction"),cancelAfterResponse.Token,true).GetAwaiter().GetResult();
  Check(calls==1&&!cancelled.CanApply&&cancelled.MissingRanges.Contains("cancelled"),
   "Cancellation after an invalid first response prevents the encoding correction from being sent");
  return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
