using System;using System.IO;using System.Linq;using System.Reflection;using System.Threading;using System.Threading.Tasks;using AccessibleGuitarTabReader;using UglyToad.PdfPig.Writer;using System.Windows.Forms;
class RepairReviewProbe {
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static string Score(bool triplet){string notes=triplet?String.Concat(Enumerable.Range(0,12).Select(i=>"<note><pitch><step>C</step><octave>4</octave></pitch><duration>1</duration><voice>1</voice></note>"))+"<backup><duration>12</duration></backup><note><pitch><step>E</step><octave>3</octave></pitch><duration>12</duration><voice>2</voice></note>":"<note><rest/><duration>4</duration></note>";return "<score-partwise><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>"+(triplet?3:1)+"</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes>"+notes+"</measure></part></score-partwise>";}
 static string Reply(bool triplet,bool partial=false){return InAppRemediation.Json().Serialize(new{summary="Synthetic new file",coverage="Requested position",coverage_status=partial?"partial":"complete",missing_ranges=partial?"Position 1: the bass rhythm is uncertain.":"",page_kind="music",source_notation="staff",warnings="",reading_text="Synthetic reading",format="musicxml",content=Score(triplet)});}
 static PdfRepairCheckpoint Fixture(string root,string name){var builder=new PdfDocumentBuilder();builder.AddPage(600,800);builder.AddPage(600,800);string source=Path.Combine(root,name+".pdf");File.WriteAllBytes(source,builder.Build());var pages=VisualPdfRepair.Pages(InAppRemediation.Load(source)).Select(p=>PdfDirectPassages.Copy(p,1,1,1)).ToList();var cp=PdfRepairCheckpoint.Create(source,null,"","Recover every original part",0,"gpt-6.1-sol",null,pages,Path.Combine(root,name,"Repair progress"));var first=InAppRemediation.Parse(Reply(true));first.CoverageStatus="partial";first.MissingRanges="Original page 1, measures 1 through 1: returned measure encoding needs correction; missing source notes are not established by this check.";first.Importable=false;File.WriteAllText(Path.Combine(cp.Folder,"page-001-response.json"),Reply(true));cp.Record(first);cp.Record(InAppRemediation.Parse(Reply(false,true)));return cp;}
 [STAThread]static int Main(){try{WindowsFormsSynchronizationContext.AutoInstall=false;AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs e){using(var s=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(e.Name).Name+".dll")){if(s==null)return null;var b=new byte[s.Length];s.Read(b,0,b.Length);return Assembly.Load(b);}};Run().GetAwaiter().GetResult();return 0;}catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
 static async Task Run(){string root=Path.Combine(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??Path.GetTempPath(),"Review-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);var cp=Fixture(root,"Different exercise");var hashes=cp.Data.Saved.Select(s=>s.SHA256).ToArray();
  var read=cp.ReadResults(false);Check(read[0].CanApply&&!read[1].CompleteRequestedScope,"Rechecking clears only a disproved machine flag backed by an identical complete provider reply; genuine uncertainty remains");
  Check(cp.ReviewPassages().Count==1&&cp.ReviewPassages()[0].Index==1,"The recovery list identifies only the unresolved saved group in a new file");
  File.WriteAllText(Path.Combine(cp.Folder,"Last repair failure diagnostics.txt"),"Old cancellation from an earlier run");Check(!cp.ReviewReport().Contains("Old cancellation")&&cp.ReviewReport().Contains("bass rhythm"),"Current report uses the current unresolved issue rather than stale historical diagnostics");
  using(var form=new RemediationForm(cp.Data.Source,null)){form.LoadSavedPdfRepair(cp.PathName);string status=((TextBox)typeof(RemediationForm).GetField("status",F).GetValue(form)).Text;string captured=null;typeof(RemediationForm).GetField("reportCopyOverride",F).SetValue(form,new Action<string>(s=>captured=s));((TextBox)typeof(RemediationForm).GetField("key",F).GetValue(form)).Text="sk-private-fixture-secret";var button=(Button)typeof(RemediationForm).GetField("copyReport",F).GetValue(form);typeof(Button).GetMethod("OnClick",F).Invoke(button,new object[]{EventArgs.Empty});Check(captured!=null&&captured.Contains("bass rhythm")&&!captured.Contains("<score-partwise")&&!captured.Contains("sk-private-fixture-secret"),"The copy control supplies useful report text without score XML or the provider key");Check(((TextBox)typeof(RemediationForm).GetField("status",F).GetValue(form)).Text==status,"Copying preserves the displayed problem");Check(((Button)typeof(RemediationForm).GetField("retryReview",F).GetValue(form)).Enabled,"A finished partial repair offers its targeted repair action");}
  int sends=0;var full=await cp.RepairFlaggedAsync((a,q,t)=>{sends++;Check(a.SourcePage==2&&q.Contains("bass rhythm"),"A retry sends only the flagged original group with its specific issue");return Task.FromResult(Reply(false));},null,CancellationToken.None);
  Check(full.CanApply&&sends==1&&cp.ReviewPassages().Count==0,"One successful targeted reply resolves the remaining group and automatically rebuilds the whole reading");
  Check(cp.Data.Saved[0].SHA256==hashes[0]&&cp.Data.Saved[1].SHA256!=hashes[1],"The accepted retry replaces only the flagged result while preserving the earlier saved bytes");Check(Directory.GetFiles(Path.Combine(cp.Folder,"Review attempts"),"previous-result.json",SearchOption.AllDirectories).Length==1,"The previous flagged result is retained as a verified recovery copy");
  var unclear=Fixture(root,"Another new exercise");string oldHash=unclear.Data.Saved[1].SHA256;var partial=await unclear.RepairFlaggedAsync((a,q,t)=>Task.FromResult(Reply(false,true)),null,CancellationToken.None);Check(!partial.CanApply&&unclear.Data.Saved[1].SHA256==oldHash,"An inconclusive retry retains the earlier music and its unresolved flag");
  bool checkedAgain;Check(Latest(unclear,out checkedAgain)==null&&checkedAgain,"Identical playable music does not become a different draft just because the reply was rebuilt");
  var revised=Fixture(root,"New notes in the same measure");string unchanged=revised.Data.Saved[1].SHA256;
  string earlier=Path.Combine(root,"earlier.musicxml");File.WriteAllText(earlier,Score(false));
  revised.Data.SavedReading=earlier;revised.Data.MusicXmlMaster=earlier;revised.Save();
  await revised.RepairFlaggedAsync((a,q,t)=>Task.FromResult(Reply(true,true)),null,CancellationToken.None);
  revised=PdfRepairCheckpoint.Load(revised.PathName);var choices=Latest(revised,out checkedAgain);
  Check(checkedAgain&&choices!=null&&choices[1].Content.Contains("<pitch>")&&revised.Data.Saved[1].SHA256==unchanged,"Reopening recovers a changed playable retry with the same measure count without replacing the earlier passage");
  int extraSends=0;
  await revised.RepairFlaggedAsync((a,q,t)=>{extraSends++;return Task.FromResult(Reply(true,true));},null,CancellationToken.None);
  Check(extraSends==0,"A finished targeted retry stays stopped after reloading saved progress");
  var interrupted=Fixture(root,"Interrupted retry");
  string interruptedHash=interrupted.Data.Saved[1].SHA256;
  using(var cancel=new CancellationTokenSource()){bool stopped=false;try{await interrupted.RepairFlaggedAsync((a,q,t)=>{cancel.Cancel();throw new OperationCanceledException(t);},null,cancel.Token);}catch(OperationCanceledException){stopped=true;}Check(stopped&&interrupted.Data.Saved[1].SHA256==interruptedHash,"Explicit cancellation preserves retained results and stops the retry");}
  int completed=0;
  await interrupted.RepairFlaggedAsync((a,q,t)=>{completed++;return Task.FromResult(Reply(false));},null,CancellationToken.None);
  Check(completed==1,"A cancelled retry is still available because it never completed");
  CheckLatestButton(revised,earlier,"bass rhythm");
  CheckFreightTrain(root);
  CheckTextRepairStatus(root);
  CheckRepairedMusicFolder();
  Console.WriteLine("Generic repair-report and targeted-recovery checks passed with synthetic files and no live provider requests.");
 }
 static System.Collections.Generic.List<RepairResult> Latest(PdfRepairCheckpoint checkpoint,out bool checkedAgain){
  object[] args={false};var result=typeof(PdfRepairCheckpoint).GetMethod("LatestRetryResults",F).Invoke(checkpoint,args);
  checkedAgain=(bool)args[0];return (System.Collections.Generic.List<RepairResult>)result;
 }
 static void CheckLatestButton(PdfRepairCheckpoint checkpoint,string earlier,string uncertainty){
  string before=PdfRepairCheckpoint.Hash(earlier);
  using(var form=new RemediationForm(checkpoint.Data.Source,null)){
   form.LoadSavedPdfRepair(checkpoint.PathName);
   var button=(Button)typeof(RemediationForm).GetField("useLatest",F).GetValue(form);
   var prior=(Button)typeof(RemediationForm).GetField("open",F).GetValue(form);
   Check(button.Text=="&Use latest reading"&&button.Enabled&&!prior.Enabled,"Alt+U offers one revised reading to open");
   Check(!((Button)typeof(RemediationForm).GetField("retryReview",F).GetValue(form)).Enabled,"A finished targeted retry disables the resend control");
   string report=form.RepairReportText();
   Check(report.Contains(uncertainty)&&!report.Contains("Choose Repair flagged passages"),"F6 keeps the latest uncertainty and points to a choice instead of another retry");
   typeof(Button).GetMethod("OnClick",F).Invoke(button,new object[]{EventArgs.Empty});
   Check(File.Exists(form.RepairedFilePath)&&form.RepairedFilePath!=earlier&&PdfRepairCheckpoint.Hash(earlier)==before,"Using the latest reading writes a separate playable copy and leaves the earlier score intact");
   Check(Path.GetFileName(Path.GetDirectoryName(form.RepairedFilePath))=="Repaired Music","Use latest reading opens its MusicXML from the score-only folder");
  }
 }
 static void CheckFreightTrain(string root){
  string original=Environment.GetEnvironmentVariable("SPEAKTAB_RETRY_FIXTURE");
  if(String.IsNullOrWhiteSpace(original))return;
  string copy=Path.Combine(root,"Freight Train","Repair progress");
  Directory.CreateDirectory(copy);
  foreach(string file in Directory.GetFiles(original,"*",SearchOption.AllDirectories)){
   string dest=Path.Combine(copy,file.Substring(original.Length+1));Directory.CreateDirectory(Path.GetDirectoryName(dest));File.Copy(file,dest);
  }
  var checkpoint=PdfRepairCheckpoint.Load(Path.Combine(copy,PdfRepairCheckpoint.FileName));
  string earlier=Path.Combine(root,"Freight Train","Earlier reading.musicxml");
  File.Copy(checkpoint.Data.SavedReading,earlier);
  checkpoint.Data.SavedReading=earlier;checkpoint.Data.MusicXmlMaster=earlier;checkpoint.Save();
  bool checkedAgain;var results=Latest(checkpoint,out checkedAgain);
  Check(checkedAgain&&results!=null&&results[0].MissingRanges.Contains("P.M. extensions"),"The previously saved Freight Train retry is recovered locally from the exact archived page");
  CheckLatestButton(checkpoint,earlier,"P.M. extensions");
 }
 static void CheckTextRepairStatus(string root){
  string source=Path.Combine(root,"Chords only.txt");
  File.WriteAllText(source,"[C]A practice line\r\n[G]Another practice line");
  var result=new RepairResult{Summary="Chord chart",Coverage="Both lines",CoverageStatus="complete",
   MissingRanges="",Format="txt",Content=File.ReadAllText(source),Importable=true};
  using(var form=new RemediationForm(source,null)){
   typeof(RemediationForm).GetField("recoveryFolder",F).SetValue(form,Path.Combine(root,"Text repair"));
   typeof(RemediationForm).GetMethod("AcceptRepairResult",F).Invoke(form,new object[]{result,source});
   var button=(Button)typeof(RemediationForm).GetField("open",F).GetValue(form);
   var status=((TextBox)typeof(RemediationForm).GetField("status",F).GetValue(form)).Text;
   Check(button.Enabled&&button.Text=="&Open repaired text reading"&&button.AccessibleName.StartsWith("Open repaired text reading")&&
    form.RepairedFilePath==null&&status.Contains("text reading (.txt)")&&status.Contains("no MusicXML or selectable parts"),
    "Completed text repair identifies its file type and offers an explicit text action before opening");
  }
 }
 static void CheckRepairedMusicFolder(){
  var helper=typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.RepairedMusic");
  const BindingFlags stat=BindingFlags.Static|BindingFlags.NonPublic;
  string saved=(string)helper.GetField("SavedReadingsRoot",stat).GetValue(null);
  string archive=Path.Combine(saved,"AI Repairs");
  Directory.CreateDirectory(archive);
  var checkpoint=Fixture(archive,"Repair folder fixture");
  string master=Path.Combine(Path.GetDirectoryName(checkpoint.Folder),"Repaired song.musicxml");
  File.WriteAllText(master,Score(true));
  var publish=helper.GetMethod("Publish",stat);
  string path=(string)publish.Invoke(null,new object[]{master,checkpoint.Data.Source,true});
  var find=helper.GetMethod("FindForSource",stat);
  Check((string)find.Invoke(null,new object[]{checkpoint.Data.Source})==path&&
    find.Invoke(null,new object[]{Path.Combine(saved,Path.GetFileName(checkpoint.Data.Source))})==null,
    "Only a repair linked to the exact original path is offered as its score");
  Check(path==(string)publish.Invoke(null,new object[]{master,checkpoint.Data.Source,true})&&PdfRepairCheckpoint.Hash(path)==PdfRepairCheckpoint.Hash(master),"A MusicXML repair is copied exactly and saved only once for identical output");
  var choice=SavedPdfRepairs.MatchCurrent(SavedPdfRepairs.Find(archive),path);
  Check(choice!=null&&choice.PathName==checkpoint.PathName,"Opening the clean copy can still find the original saved repair");
  string notice=(string)helper.GetMethod("NoticePath",stat).Invoke(null,new object[]{path});
  File.WriteAllText(notice+".ack","Acknowledged");
  string old=PdfRepairCheckpoint.Hash(path);
  File.WriteAllText(master,Score(false));
  string draft=(string)publish.Invoke(null,new object[]{master,checkpoint.Data.Source,false});
  Check(draft==master&&PdfRepairCheckpoint.Hash(path)==old,"A provisional update keeps the current score until the user opens the draft");
  string latest=(string)publish.Invoke(null,new object[]{master,checkpoint.Data.Source,true});
  Check(path==latest&&PdfRepairCheckpoint.Hash(path)==PdfRepairCheckpoint.Hash(master),"Choosing the revised reading updates the same score file");
  File.WriteAllText(master,Score(true));
  Check(path==(string)publish.Invoke(null,new object[]{master,path,true})&&PdfRepairCheckpoint.Hash(path)==PdfRepairCheckpoint.Hash(master),"Repairing a score opened from Repaired Music still updates its one file");
  Check(Directory.GetFileSystemEntries(Path.GetDirectoryName(path)).All(p=>File.Exists(p)&&Path.GetExtension(p)==".musicxml"),"Repair notes, acknowledgment and index files stay out of the music folder");
  using(var reader=ReaderProbeSetup.Create()){
   var file=reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(m=>m.Text=="&File");
   var repair=file.DropDownItems.OfType<ToolStripMenuItem>().Single(m=>m.Text.Replace("&", "").StartsWith("PDF and score repair"));
   var legacy=(System.Collections.Generic.IDictionary<char,ToolStripMenuItem>)file.DropDown.GetType().GetField("previousCommands",F).GetValue(file.DropDown);
   var nested=(System.Collections.Generic.IDictionary<char,ToolStripMenuItem>)repair.DropDown.GetType().GetField("oldCommands",F).GetValue(repair.DropDown);
   Check(!repair.DropDownItems.OfType<ToolStripMenuItem>().Any(m=>m.Text.StartsWith("Open repaired")) && legacy.ContainsKey('M') && nested['M']==legacy['M'],
       "File M and File 9 M retain access to Repaired Music without a second visible Open command");
  }
 }
}
