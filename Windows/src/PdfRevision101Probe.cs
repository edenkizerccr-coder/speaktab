using System;using System.IO;using System.Linq;using System.Xml;using System.Threading;using System.Threading.Tasks;using AccessibleGuitarTabReader;
class PdfRevision101Probe {
 static int checks;static void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;Console.WriteLine("PASS "+why);}
 static string Xml(int first,int count,string part="P1"){return "<score-partwise><part-list><score-part id='"+part+"'><part-name>Guitar</part-name></score-part></part-list><part id='"+part+"'>"+String.Join("",Enumerable.Range(first,count).Select(n=>"<measure number='"+n+"'><attributes><divisions>1</divisions><time><beats>1</beats><beat-type>4</beat-type></time><clef><sign>G</sign><line>2</line></clef></attributes><direction><direction-type><words>Keep wording at "+n+"</words></direction-type></direction><note><pitch><step>C</step><octave>4</octave></pitch><duration>1</duration><type>quarter</type></note></measure>"))+"</part></score-partwise>";}
 static string Json(string content,bool complete=false){return InAppRemediation.Json().Serialize(new{summary="Fixture",coverage="Supplied range",coverage_status=complete?"complete":"partial",missing_ranges=complete?"":"Unresolved source detail",page_kind="music",source_notation="written",warnings="Source still needs review",reading_text="Retain original words",format="musicxml",content=content});}
 static string[] Labels(RepairResult r){var d=new XmlDocument();d.LoadXml(r.Content);return d.SelectNodes("//*[local-name()='part']/*[local-name()='measure']").Cast<XmlNode>().Select(n=>n.Attributes["number"].Value).ToArray();}
 static RepairResult Parse(string text){return InAppRemediation.Parse(text);}
 [STAThread]static int Main(){try{
  var first=Parse(Json(Xml(1,2)));var tail=Parse(Json(Xml(3,2)));var joined=PdfRepairScoreMerge.PreserveRecovery(first,tail);
  Check(Labels(joined).SequenceEqual(new[]{"1","2","3","4"}),"A disjoint continuation keeps earlier measures in source order");
  Check(joined.Importable&&!joined.CanApply&&joined.Content.Contains("Keep wording at 1")&&joined.Content.Contains("Keep wording at 4"),"Combined partial recovery preserves wording and cannot claim complete accuracy");
  Check(PdfRepairScoreMerge.HasMoreRecoveredMeasures(first,joined),"Additional retained measures count as provisional progress");
  Check(PdfRepairScoreMerge.PreserveRecovery(joined,Parse(Json(Xml(3,1)))).Content==joined.Content,"A shorter overlapping reply cannot replace the longer draft");
  Check(PdfRepairScoreMerge.PreserveRecovery(first,Parse(Json(Xml(3,2,"other")))).Content==first.Content,"Changed part identities cannot be silently joined");
  var complete=Parse(Json(Xml(1,4),true));Check(Object.ReferenceEquals(PdfRepairScoreMerge.PreserveRecovery(first,complete),complete),"A full-scope correction can replace its earlier partial draft");
  Check(PdfRepairScoreMerge.DraftContext(first).Contains(first.Content),"The current editable MusicXML is included in the follow-up request");
  string root=Environment.GetEnvironmentVariable("SPEAKTAB_REPAIR_AUDIT_ROOT");
  if(!String.IsNullOrEmpty(root)){
   string a=File.ReadAllText(Path.Combine(root,"page-001-response.json"));string b=File.ReadAllText(Path.Combine(root,"page-001-detail-response.json"));var earlier=Parse(a);var later=Parse(b);var page=PdfRepairScoreMerge.PreserveRecovery(earlier,later);
   Check(Labels(page).SequenceEqual(Enumerable.Range(1,65).Select(n=>n.ToString())),"Actual first-pass and detail replies retain all 65 page-one measure labels");
   string source=Environment.GetEnvironmentVariable("SPEAKTAB_REPAIR_ORIGINAL");int calls=0;
   if(!String.IsNullOrEmpty(source)){
    var attachment=VisualPdfRepair.Pages(InAppRemediation.Load(source))[0];string folder=Path.Combine(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT"),"real-first-pass-regression");
    var actual=VisualPdfRepair.RunAsync(new[]{attachment},"Recover all original source music",(part,q,t)=>{calls++;if(calls==1)return Task.FromResult(a);Check(q.Contains(earlier.Content),"Actual detail request carries the current draft instead of asking for a tail in isolation");return Task.FromResult(b);},null,folder,CancellationToken.None).GetAwaiter().GetResult();
    Check(calls==2&&Labels(actual).SequenceEqual(Enumerable.Range(1,65).Select(n=>n.ToString())),"The full PDF repair workflow keeps the real earlier measures across its detail pass");
   }
   var second=Parse(File.ReadAllText(Path.Combine(root,"Here You Come Again Dolly Parton Guitar - passage 002 result.json")));string all=PdfRepairScoreMerge.Join(new[]{page.Content,second.Content});var restored=Parse(Json(all));
   Check(Labels(restored).SequenceEqual(Enumerable.Range(1,76).Select(n=>n.ToString())),"All 76 recovered measure labels can be restored without inventing music");
   string output=Environment.GetEnvironmentVariable("SPEAKTAB_RESTORED_SCORE");if(!String.IsNullOrEmpty(output)){Directory.CreateDirectory(Path.GetDirectoryName(output));restored.Warnings=page.Warnings+"\nPage two: "+second.Warnings;restored.MissingRanges="Recovered measures 1–76 restored from saved replies; bend details and other reported source uncertainties still need review. This is not independent musical verification.";File.WriteAllText(output,InAppRemediation.AnnotateReading(restored,InAppRemediation.ReadingNotice(restored)));}
   Check(File.ReadAllText(Path.Combine(root,"page-001-response.json"))==a&&File.ReadAllText(Path.Combine(root,"page-001-detail-response.json"))==b,"Original repair responses remain unchanged");
  }
  Console.WriteLine(checks+" repair-revision checks passed");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
