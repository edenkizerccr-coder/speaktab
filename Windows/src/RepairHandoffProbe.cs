using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class RepairHandoffProbe {
 static object Field(object o,string n){return o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o);}
 static void Check(bool value,string message){if(!value)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static void ReviewNotes(ReaderForm reader,string expected) {
  bool shown=false;Exception failure=null;
  using(var timer=new System.Windows.Forms.Timer{Interval=40}) {
   timer.Tick+=delegate {
    var dialog=Application.OpenForms.Cast<Form>().LastOrDefault(f=>f.Modal&&f.Text=="Review repair notes");
    if(dialog==null)return;
    shown=true;
    try {
     var notes=dialog.Controls.OfType<TextBox>().Single();
     Check(notes.ReadOnly&&notes.Text.Contains(expected),"Repair notes open as read-only text with the original caution");
     dialog.CancelButton.PerformClick();
    } catch(Exception ex) {failure=ex;dialog.DialogResult=DialogResult.Cancel;}
    timer.Stop();
   };
   timer.Start();
   typeof(ReaderForm).GetMethod("ShowRepairNotesDialog",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(reader,null);
   timer.Stop();
  }
  if(failure!=null)throw failure;
  Check(shown,"Repair notes can be reviewed and closed without acknowledgment");
 }
 [STAThread]static int Main(){try{
  Directory.CreateDirectory("work/handoff-fixtures");string original=Path.GetFullPath("work/handoff-fixtures/Original exercise.txt");string text="Original exercise\r\n[Verse]\r\n| Am | C | G | D |";File.WriteAllText(original,text);
  var result=InAppRemediation.Parse("{\"summary\":\"Repaired exercise\",\"coverage\":\"Only the requested four bars\",\"coverage_status\":\"complete\",\"missing_ranges\":\"\",\"page_kind\":\"music\",\"warnings\":\"Unique test caution about unresolved notation\",\"reading_text\":\"Repaired exercise\",\"format\":\"txt\",\"content\":\"Repaired exercise\\r\\n[Verse]\\r\\n| G | D | C | Am |\"}");Check(result.CanApply,"Returned repair validates complete requested scope before replacing reading");string repaired;
  using(var f=new RemediationForm(original,"")){
   typeof(RemediationForm).GetMethod("AcceptRepairResult",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(f,new object[]{result,original});
   var open=(Button)Field(f,"open");
   Check(f.DialogResult!=DialogResult.OK&&f.RepairedFilePath==null&&open.Enabled&&open.Text.Contains("Open repaired text reading"),"Complete text repair offers its named Open control before replacing the reading");
   string offered=Field(f,"candidate") as string;
   Check(offered!=null&&File.Exists(offered),"Complete text repair saves a reviewable reading");
   // This form is not displayed in the probe, so invoke the handler used by Open.
   typeof(RemediationForm).GetMethod("OpenRepairReading",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(f,new object[]{offered});
   Check(f.DialogResult==DialogResult.OK,"Open handler completes the text repair handoff");
   repaired=f.RepairedFilePath;
   Check(File.Exists(repaired),"Chosen repair returns its saved reading");
  }
  Check(File.ReadAllText(original)==text,"Original source remains recoverable");
  using(var reader=ReaderProbeSetup.Create()){
   reader.OpenPath(original);reader.OpenPath(repaired);
   var chart=(BeatChart)Field(reader,"beatChart");
   Check(chart!=null&&chart.Beats[0].ChordName=="G","Returned repair replaces the current reading");
   string sidecar=repaired+".repair-notice.txt";
   Check(File.ReadAllText(sidecar).Contains("Unique test caution"),"Repair handoff retains its caution in a separate notes file");
   ReviewNotes(reader,"Unique test caution");
   ReviewNotes(reader,"Unique test caution");
   Check(File.ReadAllText(sidecar).Contains("Unique test caution")&&!File.Exists(sidecar+".ack"),"Close leaves repair notes available without creating acknowledgment state");
   reader.OpenPath(repaired);
   ReviewNotes(reader,"Unique test caution");
  }
  using(var reader=ReaderProbeSetup.Create()){
   reader.OpenPath(repaired);
   ReviewNotes(reader,"Unique test caution");
  }
  var partial=InAppRemediation.Parse("{\"summary\":\"First recovered bar only\",\"coverage\":\"Requested four bars: first bar recovered\",\"coverage_status\":\"partial\",\"missing_ranges\":\"Requested bars 2 through 4\",\"page_kind\":\"music\",\"warnings\":\"Three requested bars remain unreadable\",\"reading_text\":\"First recovered bar\",\"format\":\"txt\",\"content\":\"First bar only\\r\\n[Verse]\\r\\n| F |\"}");
  Check(partial.Importable&&!partial.CanApply,"A partial handoff fixture passes structural import but lacks complete requested coverage");
  string repairRoot=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Saved Readings","AI Repairs");
  string[] previousReviewFiles=Directory.GetFiles(repairRoot,"Partial recovery - review required.txt",SearchOption.AllDirectories);
  string namedProvisional=null;
  using(var reader=ReaderProbeSetup.Create()){
   reader.OpenPath(original);var originalChart=(BeatChart)Field(reader,"beatChart");
   using(var f=new RemediationForm(original,"")){
    typeof(RemediationForm).GetMethod("AcceptRepairResult",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(f,new object[]{partial,original});
    string provisional=Field(f,"candidate") as string;
    namedProvisional=provisional;
    Check(f.DialogResult!=DialogResult.OK&&f.RepairedFilePath==null&&provisional!=null&&File.Exists(provisional)&&File.ReadAllText(provisional).Contains("PROVISIONAL READING")&&((Button)Field(f,"open")).Enabled,"Partial importable output offers labelled provisional review without automatically replacing the reading");
    Check(((TextBox)Field(f,"status")).Text.Contains("No complete repaired score was applied")&&((TextBox)Field(f,"answer")).Text.Contains("Requested four bars: first bar recovered"),"Provisional handoff discloses limited coverage and does not claim complete application");
   }
   Check((string)Field(reader,"currentPath")==original&&Object.ReferenceEquals(Field(reader,"beatChart"),originalChart)&&originalChart.Beats[0].ChordName=="Am"&&File.ReadAllText(original)==text,"Partial handoff preserves the open original reading and original source bytes");
  }
  string[] newReviewFiles=Directory.GetFiles(repairRoot,"Partial recovery - review required.txt",SearchOption.AllDirectories).Except(previousReviewFiles,StringComparer.OrdinalIgnoreCase).ToArray();
  Check(newReviewFiles.Length==0&&namedProvisional!=null&&Path.GetFileName(namedProvisional)=="Original exercise - provisional reading.txt"&&File.ReadAllText(namedProvisional).Contains(partial.Content)&&!File.Exists(Path.Combine(Path.GetDirectoryName(namedProvisional),"AI repair reading.txt")),"The dialog keeps one source-named provisional music file without an unnamed duplicate; details stay inside Repair progress");
  using(var f=new RemediationForm(original,"")){var invalid=new RepairResult{Summary="Unable to recover",Content="",Reading="Need a clearer source",Validation="No usable score"};typeof(RemediationForm).GetMethod("AcceptRepairResult",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(f,new object[]{invalid,original});Check(f.DialogResult!=DialogResult.OK&&f.RepairedFilePath==null,"Unusable output does not replace the reading");}
  Console.WriteLine("Automatic repair handoff and repeatable repair-notes checks passed.");return 0;
 }catch(Exception ex){Console.WriteLine("FAIL: "+ex.GetBaseException().Message);return 1;}}
}
