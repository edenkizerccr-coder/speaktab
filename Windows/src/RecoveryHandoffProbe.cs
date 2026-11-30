using System;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class RecoveryHandoffProbe
{
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    static void Check(bool okay,string message){if(!okay)throw new Exception(message);Console.WriteLine("PASS: "+message);}
    static object Get(object target,string name){return target.GetType().GetField(name,Flags).GetValue(target);}
    static void Set(object target,string name,object value){target.GetType().GetField(name,Flags).SetValue(target,value);}
    static object Call(object target,string name,params object[] args){return target.GetType().GetMethod(name,Flags).Invoke(target,args);}
    static string Wait(Task<string> task){var until=DateTime.UtcNow.AddSeconds(15);while(!task.IsCompleted&&DateTime.UtcNow<until){Application.DoEvents();Thread.Sleep(10);}if(!task.IsCompleted)throw new Exception("Local recovery handoff timed out");return task.GetAwaiter().GetResult();}
    [STAThread] static int Main()
    {
        try{
            string folder=Path.GetFullPath("work/recovery-handoff-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
            string original=Path.Combine(folder,"original.txt");string music="Source fixture\ne|--0--|\nB|--1--|\nG|-----|\nD|-----|\nA|-----|\nE|-----|\n";File.WriteAllText(original,music);
            string checkpoint=Path.Combine(folder,"page-checkpoints");Directory.CreateDirectory(checkpoint);
            File.WriteAllText(Path.Combine(checkpoint,"page-003-reading.txt"),"The readable beginning of original page 3.");File.WriteAllText(Path.Combine(checkpoint,"page-003-response.json"),"{}");File.WriteAllText(Path.Combine(checkpoint,"progress.txt"),"Original pages 1 and 2 retained; page 3 remains partial.");File.WriteAllBytes(Path.Combine(checkpoint,"page-003-detail-views.pdf"),new byte[]{37,80,68,70});
            string raw=new JavaScriptSerializer().Serialize(new{summary="Only the opening is confirmed",coverage="Original page 3, opening measures 9–10",coverage_status="partial",missing_ranges="Original page 3, measures 11–12",page_kind="music",source_notation="tablature",warnings="The ending's fret numbers remain uncertain.",reading_text="The source's first two measures are retained for review.",format="txt",content=music});
            var partial=InAppRemediation.Parse(raw);Check(partial.Importable&&!partial.CanApply,"Actual parser accepts the partial structure without authorizing replacement");
            string resultFolder=Path.Combine(folder,"review");string report=RecoveryHandoff.Save(partial,original,resultFolder,checkpoint,"Overlapping detail inspection finished",null);
            Check(!partial.CanApply&&File.ReadAllText(original)==music,"Handoff neither promotes a partial result nor changes the original");
            Check(report.Contains("Original page 3, measures 11–12")&&report.Contains(original)&&report.Contains(checkpoint)&&report.Contains(resultFolder),"Report retains the exact source range and concrete original/review/checkpoint paths");
            Check(report.Contains("No complete repaired score was applied")&&report.Contains("overlapping enlarged detail views were prepared; no detail response was saved")&&report.Contains("source-page responses saved: 1"),"Report distinguishes actual saved automatic-method evidence from a completed repair");
            Check(report.Contains("select another configured file-capable model")&&report.Contains("press F5")&&report.Contains("File > Find song tabs and chord charts (F2)")&&report.Contains("original creator and title"),"Standalone Send to AI result has concrete next steps without requiring the teacher");
            Check(File.ReadAllText(Path.Combine(resultFolder,"Recovery next steps.txt"))==report&&File.ReadAllText(Path.Combine(checkpoint,"Recovery next steps.txt"))==report,"The visible handoff is saved alongside both review and page checkpoints");
            string transport=RecoveryHandoff.Save(null,original,Path.Combine(folder,"transport"),checkpoint,"Reading original page 4",new HttpRequestException("TLS connection failed while receiving the response"));
            Check(transport.Contains("The connection or provider request failed")&&transport.Contains("does not establish that the source image is unreadable")&&transport.Contains("Reading original page 4")&&transport.Contains("HttpRequestException"),"Transport failure remains an interrupted request with actual stage and cause, not a recognition verdict");
            Check(transport.Contains("named unfinished pages")&&transport.Contains("do not automatically resend the entire file"),"Interrupted recovery preserves progress and plans a focused continuation");
            var invalid=new RepairResult{Content=music,Importable=false,CoverageStatus="complete",MissingRanges="",Validation="Five rows cannot form six-string tablature",SourceNotation="tablature"};
            string invalidReport=RecoveryHandoff.Describe(invalid,original,resultFolder,checkpoint,"Checking playable output",null);
            Check(invalidReport.Contains("rejected the returned playable score structure")&&!invalid.CanApply&&invalidReport.Contains("Five rows"),"Complete coverage claim cannot hide an actual structural rejection");
            Check(RecoveryHandoff.IsFatal(new OutOfMemoryException())&&RecoveryHandoff.IsFatal(new AccessViolationException())&&!RecoveryHandoff.IsFatal(new IOException("fixture")),"Fatal exceptions remain distinct from recoverable workflow failures");
#if !HELPER_STANDALONE
            using(var form=new RemediationForm(original,null)){
                string uiFolder=Path.Combine(folder,"standalone-ui");Set(form,"recoveryFolder",uiFolder);Set(form,"recoveryCheckpoint",checkpoint);Set(form,"recoveryStage","Shared original-page and detail-view recovery");
                Call(form,"AcceptRepairResult",partial,original);
                string shown=((TextBox)Get(form,"answer")).Text,status=((TextBox)Get(form,"status")).Text;
                string provisionalPath=Get(form,"candidate") as string;
                Check(form.RepairedFilePath==null&&provisionalPath!=null&&File.Exists(provisionalPath)&&File.ReadAllText(provisionalPath).Contains("PROVISIONAL READING")&&((Button)Get(form,"open")).Enabled&&((Button)Get(form,"open")).Text.Contains("provisional")&&File.ReadAllText(original)==music,"Partial result offers an explicitly labelled provisional review without silently applying it or changing the source");
                Check(shown.Contains("RECOVERY NEXT STEPS")&&shown.Contains("Original page 3, measures 11–12")&&shown.Contains("press F5")&&shown.Contains(uiFolder)&&shown.Contains(checkpoint)&&status.Contains("PROVISIONAL READING.")&&status.Contains("F6")&&status.Length<1000,"Short provisional status leads to full details containing exact gaps, retained paths and next action");
                Set(form,"recoveryFolder",Path.Combine(folder,"standalone-ui-failure"));Set(form,"recoveryStage","Preparing original PDF pages");Call(form,"ShowRecoveryFailure",original,new IOException("The PDF page structure could not be decoded"));
                Check(((TextBox)Get(form,"answer")).Text.Contains("PDF page structure could not be decoded")&&((TextBox)Get(form,"answer")).Text.Contains("Next method:")&&((TextBox)Get(form,"status")).Text.StartsWith("Repair stopped.")&&((TextBox)Get(form,"status")).Text.Contains("F6")&&form.RepairedFilePath==null,"Short failure status exposes the actual source failure and directs to a usable next method in full details");
            }
            using(var reader=ReaderProbeSetup.Create()){
                Set(reader,"practiceStorageOverride",folder);Set(reader,"lessonOutputFolderOverride",Path.Combine(folder,"teacher"));reader.OpenPath(original);
                string before=((TextBox)Get(reader,"sourceBox")).Text;
                Set(reader,"lessonRepairOverride",new Func<RepairAttachment,string,CancellationToken,Task<RepairResult>>((a,q,t)=>{throw new HttpRequestException("TLS connection failed in local fixture");}));
                string outcome=Wait((Task<string>)Call(reader,"HandleLiveLessonActionAsync","request_reading_correction",new JavaScriptSerializer().Serialize(new{issue="Recover the unreadable ending of this original arrangement."}),"",CancellationToken.None));
                Check(outcome.Contains("RECOVERY NEXT STEPS")&&outcome.Contains("connection or provider request failed")&&outcome==(string)Get(reader,"lastLessonRepair")&&!outcome.StartsWith("Lookup failed:"),"Actual teacher correction failure returns and retains the specific recovery handoff");
                Check((string)Get(reader,"currentPath")==original&&((TextBox)Get(reader,"sourceBox")).Text==before&&File.ReadAllText(original)==music&&!(bool)Get(reader,"lessonRepairBusy"),"Teacher failure preserves active reading, source bytes and cleared repair state");
            }
            string config=new JavaScriptSerializer().Serialize(LiveGuitarTeacher.SessionConfiguration("marin","Fixture"));
            Check(config.Contains("RECOVERY FOLLOW-THROUGH")&&config.Contains("original creator and title")&&config.Contains("find_lesson_material")&&config.Contains("preserving completed pages")&&config.Contains("not an integrated or completed conversion")&&config.Contains("already delegated"),"Live teacher policy is actually wired to continue research, preserve ranges and honor delegated arrangement choice");
#endif
            Console.WriteLine("Recovery handoff checks passed. Evidence: "+folder+". No network request was made.");return 0;
        }catch(Exception error){Console.Error.WriteLine(error.GetBaseException());return 1;}
    }
}
