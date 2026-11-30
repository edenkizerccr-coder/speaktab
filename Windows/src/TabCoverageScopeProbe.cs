using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using AccessibleGuitarTabReader;

class TabCoverageScopeProbe {
 static void Check(bool value,string message) {
  if(!value)throw new Exception(message);
  Console.WriteLine("PASS: "+message);
 }
 static string Response(string status,string missing,string warnings) {
  return new JavaScriptSerializer().Serialize(new {
   summary="Two supplied string/fret events recovered",
   coverage="All requested notes in the supplied two-event measure",
   coverage_status=status,missing_ranges=missing,page_kind="music",source_notation="tablature",
   warnings=warnings,reading_text="String 1 frets 10 then 11. Timing is unencoded; these are ordered positions, not exact beats.",
   format="txt",content="Title: Synthetic scope fixture\n1|--10--11--|\n2|----------|\n3|----------|\n4|----------|\n5|----------|\n6|----------|\n"
  });
 }
 static int Main() {try {
  AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs args) {
   using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(args.Name).Name+".dll")) {
    if(stream==null)return null;
    var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);
   }
  };
  const string warning="All requested string/fret positions recovered. Exact durations are not encoded; timing is approximate.";
  string complete=Response("complete","",warning);
  var full=InAppRemediation.Parse(complete);
  Check(full.CanApply&&full.CompleteRequestedScope&&TabParser.Parse(full.Content).Events.Count==2,
   "Complete requested note content remains applicable with a disclosed timing limitation");
  Check(full.Warnings==warning&&full.Reading.Contains("not exact beats"),
   "Accepting note coverage retains the exact timing warning and accessible caution");
  var missing=InAppRemediation.Parse(Response("partial","Bar 2 notes unreadable",warning));
  Check(missing.Importable&&!missing.CanApply&&missing.MissingRanges=="Bar 2 notes unreadable",
   "A timing warning never upgrades actual missing notes to complete coverage");
  var contradictory=InAppRemediation.Parse(Response("complete","Second requested part omitted",warning));
  Check(contradictory.Importable&&!contradictory.CanApply,
   "A complete label cannot authorize an output that declares a missing requested part");
  var declaredPartial=InAppRemediation.Parse(Response("partial","Exact rhythm not recovered",warning));
  Check(declaredPartial.Importable&&!declaredPartial.CanApply&&declaredPartial.CoverageStatus=="partial",
   "The parser does not rewrite a provider's partial declaration by interpreting its warning");
  string instructions=InAppRemediation.Instructions;
  Check(instructions.Contains("For ordinary tablature recovery")&&instructions.Contains("timing limitation alone")&&instructions.Contains("user explicitly requests exact written rhythm")&&instructions.Contains("Never use a timing warning to erase a genuine source gap"),
   "Shared repair instructions distinguish ordinary note coverage, explicit exact-rhythm requests and genuine missing source content");
  Check(instructions.Contains("use ~ only for explicitly visible vibrato")&&instructions.Contains("never encode a tie, sustain or duration with ~")&&instructions.Contains("A parenthesized tied continuation is not a new attack")&&instructions.Contains("retain its exact source location, string and fret in reading_text")&&instructions.Contains("omit a duplicated playable attack unless using an explicitly supported hold encoding"),
   "Repair instructions separate vibrato from sustained duration and require tied continuation identity without an invented extra attack");
  string tiedResponse=new JavaScriptSerializer().Serialize(new {
   summary="One source attack followed by a tied continuation",
   coverage="The supplied attack and its continuation are both accounted for",
   coverage_status="complete",missing_ranges="",page_kind="music",source_notation="tablature",
   warnings="Exact duration is not encoded in playable text; the tie is retained in the descriptive reading.",
   reading_text="Source page 1, bar 1: attack string 1 fret 2. Source page 1, bar 2: the same string 1 fret 2 is a parenthesized tied continuation, not a new attack; keep holding it. No vibrato is printed.",
   format="txt",content="Title: Synthetic tied note\n1|--2-------|\n2|----------|\n3|----------|\n4|----------|\n5|----------|\n6|----------|\n"
  });
  var tied=InAppRemediation.Parse(tiedResponse);
  var tiedDocument=TabParser.Parse(tied.Content);
  Check(tied.CanApply&&tiedDocument.Events.Count==1&&tiedDocument.Events[0].Frets[0]==2&&!(tiedDocument.Events[0].Description??"").ToLowerInvariant().Contains("vibrato")&&tied.Reading.Contains("bar 2")&&tied.Reading.Contains("string 1 fret 2")&&tied.Reading.Contains("not a new attack"),
   "A one-attack fixture with an explicit prose tie imports without an invented duplicate or vibrato; no new hold syntax is assumed");
  string folder=Path.GetFullPath("work/tab-coverage-scope-probe-"+Guid.NewGuid().ToString("N"));
  var pages=new[]{new RepairAttachment{Name="Synthetic page.pdf",Kind="document",MediaType="application/pdf",Data="synthetic"}};
  var merged=VisualPdfRepair.RunAsync(pages,"Recover all readable tablature notes",(attachment,question,token)=> {
   Check(question.Contains("For ordinary TAB recovery")&&question.Contains("that timing limitation alone does not make coverage partial")&&question.Contains("Never erase a genuine source gap"),
    "Bounded visual requests carry the same note-coverage and timing distinction");
   return Task.FromResult(complete);
  },null,Path.Combine(folder,"ordinary"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(merged.CanApply&&TabParser.Parse(merged.Content).Events.Count==2&&merged.Warnings.Contains(warning),
   "The full page-combination path retains both notes and timing caution without declaring missing notes");
  const string exactRequest="Recover this TAB with exact written rhythm and durations.";
  var exact=VisualPdfRepair.RunAsync(pages,exactRequest,(attachment,question,token)=> {
   Check(question.Contains(exactRequest)&&question.Contains("requested scope remains partial"),
    "An explicit exact-rhythm request remains part of the bounded source-page request");
   return Task.FromResult(Response("partial","Requested exact rhythm in bar 1 not recovered",warning));
  },null,Path.Combine(folder,"exact"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(exact.Importable&&!exact.CanApply&&exact.CoverageStatus=="partial"&&exact.MissingRanges.Contains("Requested exact rhythm in bar 1"),
   "Unfulfilled explicitly requested exact rhythm stays review-only through page combination");
  return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
