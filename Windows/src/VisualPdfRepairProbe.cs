using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;
using System.Web.Script.Serialization;
using AccessibleGuitarTabReader;

class VisualPdfRepairProbe {
 static void Check(bool value,string description) {
  if(!value)throw new Exception(description);
  Console.WriteLine("PASS: "+description);
 }
 static string Json(string content,string format="txt",string coverage="All supplied measures on this page",string status="complete",string missing="",string pageKind="music",string reading="Supplied string and fret positions retained",string sourceNotation="") {
  return new JavaScriptSerializer().Serialize(new {
   summary="Synthetic printed notation recovered",coverage=coverage,
   coverage_status=status,missing_ranges=missing,page_kind=pageKind,source_notation=sourceNotation,
   warnings="Synthetic fixture; no musical performance claim",reading_text=reading,
   format=format,content=content
  });
 }
 static string LegacyJson(string content) {
  return new JavaScriptSerializer().Serialize(new {
   summary="Synthetic response without explicit coverage contract",
   coverage="All supplied measures on this page",warnings="Fixture",
   reading_text="Readable first event",format="txt",content=content
  });
 }
 static string Tab(int fret) {
  return "Synthetic tab\ne|--"+fret+"--|\nB|-----|\nG|-----|\nD|-----|\nA|-----|\nE|-----|\n";
 }
 static string TechniqueTab(string[] labels,string title) {
  var text=new StringBuilder("Title: "+title+"\n");
  for(int i=0;i<labels.Length;i++)
   text.Append(labels[i]).Append('|').Append(i==0?"--10--<12>--5h7p5--x--|":"----------------------|").Append('\n');
  return text.ToString();
 }
 static string Xml(int number) {
  return "<score-partwise version=\"3.1\"><part-list><score-part id=\"P1\"><part-name>Guitar</part-name></score-part></part-list><part id=\"P1\"><measure number=\""+number+"\"><attributes><divisions>1</divisions></attributes><note><pitch><step>E</step><octave>4</octave></pitch><duration>1</duration><type>quarter</type><notations><technical><string>1</string><fret>0</fret></technical></notations></note></measure></part></score-partwise>";
 }
 static bool SavedPageContent(string folder,int page,string expected) {
  return Directory.GetFiles(folder,"page-"+page.ToString("D3")+"*",SearchOption.TopDirectoryOnly).Any(path=>{
   string actual=File.ReadAllText(path);if(actual==expected)return true;
   if(expected.TrimStart().StartsWith("<",StringComparison.Ordinal)){
    if(Path.GetExtension(path)!=".musicxml")return false;
    try{
     var supplied=new System.Xml.XmlDocument{XmlResolver=null};var saved=new System.Xml.XmlDocument{XmlResolver=null};
     supplied.LoadXml(expected);saved.LoadXml(actual);
     var notice=saved.SelectSingleNode("/score-partwise/identification/miscellaneous/miscellaneous-field[@name='SpeakTab reading notice']");
     if(notice==null||!notice.InnerText.Contains("Original preserved"))return false;
     var miscellaneous=notice.ParentNode;miscellaneous.RemoveChild(notice);
     var identification=miscellaneous.ParentNode;if(!miscellaneous.HasChildNodes)identification.RemoveChild(miscellaneous);
     if(!identification.HasChildNodes)identification.ParentNode.RemoveChild(identification);
     return saved.OuterXml==supplied.OuterXml;
    }catch(System.Xml.XmlException){return false;}
   }
   if(!actual.EndsWith(expected,StringComparison.Ordinal))return false;
   string prefix=actual.Substring(0,actual.Length-expected.Length);
   return prefix.Contains("Original preserved")&&prefix.Split('\n').All(line=>String.IsNullOrWhiteSpace(line)||line.TrimStart().StartsWith("#",StringComparison.Ordinal));
  });
 }
 static int Main() {try {
  AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs args) {
   using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(args.Name).Name+".dll")) {
    if(stream==null)return null;
    var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);
   }
  };
  string folder=Path.GetFullPath("work/visual-pdf-probe-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
  var pages=new[] {
   new RepairAttachment{Name="Page 1.pdf",Kind="document",MediaType="application/pdf",Data="synthetic"},
   new RepairAttachment{Name="Page 2.pdf",Kind="document",MediaType="application/pdf",Data="synthetic"}
  };
  var onePage=new[]{pages[0]};int calls=0;
  var full=VisualPdfRepair.RunAsync(pages,"Recover this tab",(attachment,question,token)=> {
   calls++;
   Check(question.Contains("original page "+calls+" of 2")&&question.Contains("chord-only chart is not a replacement"),"Each request has explicit bounded source page and actual tablature requirement");
   return Task.FromResult(Json(Tab(calls),"txt","Original page "+calls+", every supplied measure"));
  },null,Path.Combine(folder,"full"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&full.CanApply&&TabParser.Parse(full.Content).Events.Count==2,"Two complete bounded page results combine into one applicable reading with both note events");
  Check(full.Coverage.Contains("Original page 1, every supplied measure")&&full.Coverage.Contains("Original page 2, every supplied measure"),"Combined reading retains the individual source-page coverage declarations");
  Check(File.Exists(Path.Combine(folder,"full/page-001.txt"))&&File.Exists(Path.Combine(folder,"full/page-002.txt")),"Completed page scores are checkpointed independently");
  var checkpoint=new JavaScriptSerializer().DeserializeObject(File.ReadAllText(Path.Combine(folder,"full/page-001-response.json"))) as IDictionary<string,object>;
  Check((string)checkpoint["coverage_status"]=="complete"&&(string)checkpoint["coverage"]=="Original page 1, every supplied measure"&&(string)checkpoint["missing_ranges"]=="","Saved page response retains its explicit coverage contract");

  calls=0;
  var interrupted=VisualPdfRepair.RunAsync(pages,"Recover tab",(attachment,question,token)=> {
   calls++;if(calls==2)throw new IncompleteModelResponseException("max_output_tokens","unfinished JSON");
   return Task.FromResult(Json(Tab(1)));
  },null,Path.Combine(folder,"interrupted"),CancellationToken.None).GetAwaiter().GetResult();
  Check(calls==2&&interrupted.Importable&&!interrupted.CanApply&&TabParser.Parse(interrupted.Content).Events.Count==1&&interrupted.MissingRanges.Contains("2")&&interrupted.Warnings.Contains("max_output_tokens"),"Late incomplete provider output preserves the earlier importable section without applying or silently filling the missing page");
  Check(File.Exists(Path.Combine(folder,"interrupted/page-001.txt"))&&File.ReadAllText(Path.Combine(folder,"interrupted/page-002-unfinished.txt"))=="unfinished JSON","Successful pages and unfinished provider output survive a later failure");

  string partialResponse=Json(Tab(3),"txt","Original page 1, measure 1 only","partial","Original page 1, measures 2-4");
  var parsedPartial=InAppRemediation.Parse(partialResponse);
  Check(parsedPartial.Importable&&!parsedPartial.CompleteRequestedScope&&!parsedPartial.CanApply,"A structurally valid partial first page is retained for review and cannot become a replacement");
  calls=0;
  var partial=VisualPdfRepair.RunAsync(pages,"Recover every measure",(attachment,question,token)=> {
   calls++;return Task.FromResult(calls==1?partialResponse:Json(Tab(6),"txt","Original page 2, every requested measure"));
  },null,Path.Combine(folder,"partial-coverage"),CancellationToken.None,true).GetAwaiter().GetResult();
  var partialDocument=TabParser.Parse(partial.Content);
  Check(calls==2&&partial.Importable&&!partial.CanApply&&partial.CoverageStatus=="partial"&&partialDocument.Events.Count==2&&partialDocument.Events[0].Frets[0]==3&&partialDocument.Events[1].Frets[0]==6,"A partial first page continues to the later complete page and retains both actual events as a review-only result");
  Check(partial.MissingRanges.Contains("Original page 1, measures 2-4")&&partial.Coverage.Contains("Original page 1, measure 1 only")&&partial.Coverage.Contains("Original page 2, every requested measure")&&!partial.CompleteRequestedScope,"A later complete page does not upgrade earlier partial coverage or claim its missing measures were filled");
  Check(SavedPageContent(Path.Combine(folder,"partial-coverage"),1,Tab(3))&&SavedPageContent(Path.Combine(folder,"partial-coverage"),2,Tab(6))&&File.ReadAllText(Path.Combine(folder,"partial-coverage/page-001-response.json"))==partialResponse,"Partial and later complete source-page output remain saved separately with the original partial declaration");
  string partialCheckpoint=File.ReadAllText(Path.Combine(folder,"partial-coverage/page-001-partial.txt"));
  Check(partialCheckpoint.Contains("Status: partial")&&partialCheckpoint.Contains("Original page 1, measures 2-4")&&partialCheckpoint.Contains("Original preserved"),"Standalone partial-page checkpoint embeds its original gap and review warning without changing musical content");

  calls=0;
  var bothPartial=VisualPdfRepair.RunAsync(pages,"Recover every measure",(attachment,question,token)=> {
   calls++;return Task.FromResult(Json(Tab(calls+9),"txt","Original page "+calls+", first readable position","partial","Original page "+calls+", remaining notation and clipped lyrics"));
  },null,Path.Combine(folder,"both-partial"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&bothPartial.Importable&&!bothPartial.CanApply&&TabParser.Parse(bothPartial.Content).Events.Count==2&&bothPartial.MissingRanges.Contains("Original page 1, remaining notation and clipped lyrics")&&bothPartial.MissingRanges.Contains("Original page 2, remaining notation and clipped lyrics"),"Every structurally valid partial page is retained without discarding later pages or erasing either missing range");
  Check(SavedPageContent(Path.Combine(folder,"both-partial"),1,Tab(10))&&SavedPageContent(Path.Combine(folder,"both-partial"),2,Tab(11)),"Each of two partial-page note recoveries has its own saved review section");

  var absent=InAppRemediation.Parse(LegacyJson(Tab(4)));
  Check(absent.Importable&&!absent.CompleteRequestedScope&&!absent.CanApply,"Valid-looking notation without the explicit coverage contract cannot be applied");
  calls=0;
  var unconfirmed=VisualPdfRepair.RunAsync(pages,"Recover every measure",(attachment,question,token)=> {
   calls++;return Task.FromResult(LegacyJson(Tab(4)));
  },null,Path.Combine(folder,"unconfirmed"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&unconfirmed.Importable&&!unconfirmed.CanApply&&!unconfirmed.CompleteRequestedScope&&TabParser.Parse(unconfirmed.Content).Events.Count==2&&SavedPageContent(Path.Combine(folder,"unconfirmed"),1,Tab(4))&&SavedPageContent(Path.Combine(folder,"unconfirmed"),2,Tab(4)),"Missing coverage fields keep both page recoveries available for review without authorizing application");
  var contradictory=InAppRemediation.Parse(Json(Tab(5),"txt","Claimed complete","complete","Measure 8 unreadable"));
  Check(contradictory.Importable&&!contradictory.CanApply,"A complete label with a nonempty missing range cannot authorize application");

  calls=0;
  string unreadableResponse=Json("not an importable score","txt","Original page 1, visible header only","unreadable","Original page 1, requested notes","music","Visible header retained; notation unreadable");
  var unreadable=VisualPdfRepair.RunAsync(pages,"Recover every measure",(attachment,question,token)=> {
   calls++;return Task.FromResult(calls==1?unreadableResponse:Json(Tab(9),"txt","Original page 2, all notation"));
  },null,Path.Combine(folder,"unreadable"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&unreadable.Importable&&!unreadable.CanApply&&TabParser.Parse(unreadable.Content).Events.Count==1&&TabParser.Parse(unreadable.Content).Events[0].Frets[0]==9&&unreadable.MissingRanges.Contains("Original page 1, requested notes"),"An unreadable first page does not prevent recovering the later page or fabricate notation for the gap");
  Check(unreadable.Reading.Contains("Visible header retained; notation unreadable")&&File.ReadAllText(Path.Combine(folder,"unreadable/page-001-response.json"))==unreadableResponse&&SavedPageContent(Path.Combine(folder,"unreadable"),2,Tab(9)),"Unreadable-page reading and raw diagnostics remain alongside the later recovered score");

  calls=0;string malformedResponse="Synthetic malformed JSON response";
  var malformed=VisualPdfRepair.RunAsync(pages,"Recover every measure",(attachment,question,token)=> {
   calls++;return Task.FromResult(calls==1?malformedResponse:Json(Tab(12),"txt","Original page 2, all notation"));
  },null,Path.Combine(folder,"malformed"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&malformed.Importable&&!malformed.CanApply&&TabParser.Parse(malformed.Content).Events.Count==1&&File.ReadAllText(Path.Combine(folder,"malformed/page-001-response.json"))==malformedResponse&&SavedPageContent(Path.Combine(folder,"malformed"),2,Tab(12)),"A malformed page response is retained as evidence while later pages are still recovered for review");

  calls=0;
  var cover=VisualPdfRepair.RunAsync(pages,"Recover actual tablature and retain readable companion text",(attachment,question,token)=> {
   calls++;
   return Task.FromResult(calls==1?
    Json("","txt","Cover and lyrics, all requested readable text","complete","","non_music","Synthetic collection cover and lyric companion"):
    Json("Title: Actual printed title\n"+Tab(7),"txt","Music page, all supplied measures"));
  },null,Path.Combine(folder,"cover"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&cover.CanApply&&TabParser.Parse(cover.Content).Title=="Actual printed title"&&TabParser.Parse(cover.Content).Events.Count==1,"A complete companion cover plus tab merges without replacing the actual song title");
  Check(cover.Reading.Contains("Synthetic collection cover and lyric companion")&&File.Exists(Path.Combine(folder,"cover/page-001-reading.txt"))&&cover.Content.Contains("# Source page 2"),"Non-music companion text is preserved with its source-page identity");

  string excerptRequest="Recover only the explicitly requested excerpt: original measures 7-8. Do not recover other measures.";
  var excerpt=VisualPdfRepair.RunAsync(onePage,excerptRequest,(attachment,question,token)=> {
   Check(question.Contains(excerptRequest),"An explicitly requested excerpt remains in the bounded page request");
   return Task.FromResult(Json(Tab(8),"txt","Requested original measures 7-8 only; both recovered"));
  },null,Path.Combine(folder,"excerpt"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(excerpt.CanApply&&excerpt.CompleteRequestedScope&&excerpt.Coverage.Contains("Requested original measures 7-8 only"),"Complete recovery of the exact requested excerpt is allowed with its explicit limited coverage");

  string[][] tunings={
   new[]{"e","B","G","D","A","E"},
   new[]{"e","B","G","D","A","D"},
   new[]{"D","A","G","D","A","D"},
   new[]{"Eb","Bb","Gb","Db","Ab","Eb"}
  };
  string[] names={"Standard tuning","Drop D tuning","DADGAD tuning","Flat string labels"};
  for(int i=0;i<tunings.Length;i++) {
   int caseIndex=i;string content=TechniqueTab(tunings[i],names[i]);
   var corpus=VisualPdfRepair.RunAsync(onePage,"Recover this six-string tab with its supplied tuning and techniques",(attachment,question,token)=>Task.FromResult(Json(content)),null,Path.Combine(folder,"corpus-"+i),CancellationToken.None,true).GetAwaiter().GetResult();
   var document=TabParser.Parse(corpus.Content);
   Check(corpus.CanApply&&document.Title==names[caseIndex]&&document.StringLabels.SequenceEqual(tunings[caseIndex])&&document.Events.Count==4,names[i]+" retains supplied six-string labels, actual title and four printed events");
   Check(document.Events[0].Frets[0]==10&&document.Events[1].Frets[0]==12&&document.Events[1].Description.Contains("harmonic")&&document.Events[2].Frets[0]==5&&document.Events[2].Description.Contains("hammer on to fret 7")&&document.Events[2].Description.Contains("pull off to fret 5")&&document.Events[3].Frets[0]==-1&&document.Events[3].Description.Contains("muted"),names[i]+" preserves multi-digit frets, harmonic, hammer-on/pull-off targets and muted-string identity");
  }

  var chords=VisualPdfRepair.RunAsync(pages,"Recover actual tablature",(attachment,question,token)=>Task.FromResult(Json("[Verse]\nG C D G\n")),null,Path.Combine(folder,"not-tab"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(!chords.CanApply&&chords.Warnings.Contains("replacement was rejected"),"Explicit tablature recovery rejects a chord-only substitute");
  string chordSubstitute=Json("[Verse]\nG C D G\n",sourceNotation:"tablature");
  var declaredTab=InAppRemediation.Parse(chordSubstitute);
  Check(declaredTab.SourceNotation=="tablature"&&!declaredTab.Importable&&!declaredTab.CanApply&&declaredTab.Validation.Contains("replacement was rejected"),"Original tablature declaration rejects chord-only output even without tablature words in the request");
  var neutralTab=VisualPdfRepair.RunAsync(onePage,"Recover this music accurately",(attachment,question,token)=>Task.FromResult(chordSubstitute),null,Path.Combine(folder,"neutral-tab-substitute"),CancellationToken.None).GetAwaiter().GetResult();
  Check(!neutralTab.CanApply,"A neutral visual-repair request cannot apply chords in place of a declared tablature source");
  string staffXml=Xml(1).Replace("Guitar","Piano").Replace("<notations><technical><string>1</string><fret>0</fret></technical></notations>","");
  var declaredStaff=InAppRemediation.Parse(Json(staffXml,"musicxml",sourceNotation:"staff"));
  Check(declaredStaff.SourceNotation=="staff"&&declaredStaff.CanApply&&!declaredStaff.Content.Contains("<technical>"),"A declared staff source may retain genuine pitch notation without fabricated guitar string and fret pairs");
  var neutralStaff=VisualPdfRepair.RunAsync(onePage,"Recover this music accurately",(attachment,question,token)=>Task.FromResult(Json(staffXml,"musicxml",sourceNotation:"staff")),null,Path.Combine(folder,"neutral-staff"),CancellationToken.None).GetAwaiter().GetResult();
  Check(neutralStaff.CanApply,"A neutral visual-repair request continues to accept complete staff MusicXML");
  using(var cancellation=new CancellationTokenSource()) {
   cancellation.Cancel();calls=0;
   var cancelled=VisualPdfRepair.RunAsync(pages,"Recover tab",(attachment,question,token)=> {calls++;return Task.FromResult(Json(Tab(0)));},null,Path.Combine(folder,"cancelled"),cancellation.Token).GetAwaiter().GetResult();
   Check(calls==0&&!cancelled.CanApply,"Cancellation prevents additional page uploads and full-score application");
  }
  using(var cancellation=new CancellationTokenSource()) {
   calls=0;
   var cancelledAfterPage=VisualPdfRepair.RunAsync(pages,"Recover tab",(attachment,question,token)=> {
    token.ThrowIfCancellationRequested();calls++;return Task.FromResult(Json(Tab(13),"txt","Original page 1, all notation"));
   },message=>{if(message.Contains("page 2 of 2"))cancellation.Cancel();},Path.Combine(folder,"cancelled-after-page"),cancellation.Token,true).GetAwaiter().GetResult();
   Check(calls==1&&cancelledAfterPage.Importable&&!cancelledAfterPage.CanApply&&TabParser.Parse(cancelledAfterPage.Content).Events.Count==1&&cancelledAfterPage.MissingRanges.Contains("2"),"Cancellation between page uploads preserves earlier recovered music without starting another upload or applying a full score");
   Check(SavedPageContent(Path.Combine(folder,"cancelled-after-page"),1,Tab(13)),"A completed page remains separately available after cancellation before the next upload");
  }
  var fourPages=new[]{pages[0],pages[1],new RepairAttachment{Name="Page 3.pdf",Kind="document",MediaType="application/pdf",Data="synthetic"},new RepairAttachment{Name="Page 4.pdf",Kind="document",MediaType="application/pdf",Data="synthetic"}};
  calls=0;
  var lateFailure=VisualPdfRepair.RunAsync(fourPages,"Recover every measure",(attachment,question,token)=> {
   calls++;
   if(calls==3)throw new IOException("Synthetic transport failure");
   return Task.FromResult(calls==1?Json(Tab(2),"txt","Original page 1, visible events","partial","Original page 1, clipped lyric and exact rhythm"):Json(Tab(4),"txt","Original page 2, all notation"));
  },null,Path.Combine(folder,"late-transport"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==3&&lateFailure.Importable&&!lateFailure.CanApply&&TabParser.Parse(lateFailure.Content).Events.Count==2&&lateFailure.MissingRanges.Contains("Original page 1, clipped lyric and exact rhythm")&&lateFailure.MissingRanges.Contains("3")&&lateFailure.Warnings.Contains("Synthetic transport failure"),"A later transport failure preserves earlier partial and complete sections with both the earlier missing range and failed page still disclosed");
  Check(SavedPageContent(Path.Combine(folder,"late-transport"),1,Tab(2))&&SavedPageContent(Path.Combine(folder,"late-transport"),2,Tab(4))&&!File.Exists(Path.Combine(folder,"late-transport/page-003-response.json"))&&!File.Exists(Path.Combine(folder,"late-transport/page-004-response.json")),"A failed later transport retains prior review checkpoints, stops subsequent uploads and never invents a page response");
  calls=0;
  var mixedFormats=VisualPdfRepair.RunAsync(pages,"Recover actual tablature",(attachment,question,token)=> {
   calls++;return Task.FromResult(calls==1?Json(Tab(5)):Json(Xml(2),"musicxml"));
  },null,Path.Combine(folder,"mixed-formats"),CancellationToken.None,true).GetAwaiter().GetResult();
  Check(calls==2&&!mixedFormats.CanApply&&SavedPageContent(Path.Combine(folder,"mixed-formats"),1,Tab(5))&&SavedPageContent(Path.Combine(folder,"mixed-formats"),2,Xml(2)),"Incompatible music formats remain as separate source-page recoveries without an unsafe combined replacement");
  calls=0;
  var xml=VisualPdfRepair.RunAsync(pages,"Recover staff notation",(attachment,question,token)=>Task.FromResult(Json(Xml(++calls),"musicxml")),null,Path.Combine(folder,"xml"),CancellationToken.None).GetAwaiter().GetResult();
  Check(xml.CanApply&&xml.Content.Contains("number=\"1\"")&&xml.Content.Contains("number=\"2\""),"Matching MusicXML parts retain both original numbered measures across complete pages");
  var reason=new Dictionary<string,object>{{"incomplete_details",new Dictionary<string,object>{{"reason","max_output_tokens"}}}};
  Check(VisualPdfRepair.FailureReason(reason)=="max_output_tokens","Provider incomplete reason is reported instead of an uninformative response.incomplete label");

  string input=Path.GetFullPath("fixtures/practice-tab.pdf");byte[] before=File.ReadAllBytes(input);
  var split=VisualPdfRepair.Pages(InAppRemediation.Load(input));
  Check(split.Count>0&&split.All(page=>Encoding.ASCII.GetString(Convert.FromBase64String(page.Data),0,4)=="%PDF"),"Actual PDF pages are split into valid visual PDF attachments");
  Check(before.SequenceEqual(File.ReadAllBytes(input)),"Visual splitting preserves the source PDF bytes");
  string configuration=new JavaScriptSerializer().Serialize(LiveGuitarTeacher.SessionConfiguration("marin","Fixture"));
  Check(configuration.Contains("inspect_music_file")&&configuration.Contains("repair_music_file")&&configuration.Contains("IMPORT RECOVERY")&&configuration.Contains("paid browser account"),"Teacher receives inspection/recovery tools with truthful research and paid-browser boundaries");
  Console.WriteLine("Visual PDF coverage, tuning/technique corpus, failure, checkpoint, cancellation, MusicXML and teacher recovery checks passed. No live file transmission or universal musical-accuracy acceptance claimed.");
  return 0;
 } catch(Exception error) {Console.WriteLine("FAIL: "+error.GetBaseException());return 1;}}
}
