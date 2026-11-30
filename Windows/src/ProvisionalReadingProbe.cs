using System;using System.IO;using System.Linq;using System.Reflection;using System.Text;using System.Threading;using System.Windows.Forms;using AccessibleGuitarTabReader;
class ProvisionalReadingProbe{
 static System.Collections.Generic.IEnumerable<Control> All(Control c){foreach(Control x in c.Controls){yield return x;foreach(Control y in All(x))yield return y;}}
 static BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}
 static object Call(object o,string n,params object[] a){return o.GetType().GetMethod(n,F).Invoke(o,a);}
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static void Wait(ReaderForm r){var end=DateTime.UtcNow.AddSeconds(20);while((bool)Get(r,"loadingFile")&&DateTime.UtcNow<end){Application.DoEvents();Thread.Sleep(5);}Check(!(bool)Get(r,"loadingFile"),"Local reading completes without a provider call");}
 static void Quiet(ReaderForm reader,string warning){
  Check(!All(reader).Any(c=>(c.AccessibleName??"").StartsWith("Repair notes",StringComparison.OrdinalIgnoreCase)),"Main reader has no repair notes panel");
  Check(!((TextBox)Get(reader,"sourceBox")).Text.Contains(warning),"Source pane omits the repair report");
  var rows=(StableScoreList)Get(reader,"eventList");
  Check(rows.Items.Cast<object>().All(r=>!r.ToString().Contains(warning)),"Native music rows omit the repair report");
  Check(!((string)Call(reader,"FullBeatDescription",0)).Contains(warning),"Expanded beat description omits the repair report");
  foreach(string method in new[]{"BuildExportText","BuildPracticeMarkdown","BuildPracticeHeadingHtml"})
   Check(!((string)Call(reader,method)).Contains(warning),method+" omits the repair report");
 }
 static string Xml(){return "<score-partwise version='4.0'><work><work-title>Original four-string study</work-title></work><part-list><score-part id='P1'><part-name>Ukulele</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time><clef><sign>TAB</sign></clef><staff-details><staff-lines>4</staff-lines><staff-tuning line='1'><tuning-step>G</tuning-step><tuning-octave>4</tuning-octave></staff-tuning><staff-tuning line='2'><tuning-step>C</tuning-step><tuning-octave>4</tuning-octave></staff-tuning><staff-tuning line='3'><tuning-step>E</tuning-step><tuning-octave>4</tuning-octave></staff-tuning><staff-tuning line='4'><tuning-step>A</tuning-step><tuning-octave>4</tuning-octave></staff-tuning></staff-details></attributes><note><pitch><step>C</step><octave>4</octave></pitch><duration>1</duration><notations><technical><string>3</string><fret>0</fret></technical></notations></note><note><rest/><duration>3</duration></note></measure></part></score-partwise>";}
 static RepairResult Partial(string content,string format,string notation){return InAppRemediation.Parse(InAppRemediation.Json().Serialize(new{summary="Readable opening, uncertain ending",coverage="Original page 1, measure 1 only",coverage_status="partial",missing_ranges="Original page 2, measures 2-5",page_kind="music",source_notation=notation,warnings="Check the ending against the original.",reading_text="The opening is retained for review.",format,content}));}
 [STAThread]static int Main(){try{using(var repair=new RemediationForm("fixture.pdf","")){var open=(Button)Get(repair,"open");Check(open.Parent!=null&&All(repair).Contains(open),"Provisional open action belongs to the visible remediation control tree");Check(All(repair).OfType<Button>().Any(b=>b.Text.Contains("ChatGPT website")),"Remediation offers separate ChatGPT recovery in the same window");}using(var staff=new SheetMusicReaderForm()){Check(All(staff).OfType<Button>().Any(b=>b.Text.Contains("Use ChatGPT website instead")),"Local recognition keeps alternative recovery behind Use ChatGPT website instead");Check(All(staff).OfType<Button>().Any(b=>b.Text.Contains("Fix reading with AI in SpeakTab")),"Local recognition offers AI repair with the original already selected");}
 string folder=Path.GetFullPath(Path.Combine("work","provisional-reading-"+Guid.NewGuid().ToString("N")));Directory.CreateDirectory(folder);string original=Path.Combine(folder,"original.musicxml");File.WriteAllText(original,Xml());string before=File.ReadAllText(original);var result=Partial(before,"musicxml","tablature");Check(result.Importable&&!result.CanApply,"Structurally readable four-string recovery remains explicitly incomplete");
 string candidate;
 using(var form=new RemediationForm(original,null)){typeof(RemediationForm).GetField("recoveryFolder",F).SetValue(form,Path.Combine(folder,"recovery"));Call(form,"AcceptRepairResult",result,original);candidate=(string)Get(form,"candidate");var button=(Button)Get(form,"open");Check(candidate!=null&&File.Exists(candidate)&&button.Enabled&&button.Text.Contains("provisional")&&form.RepairedFilePath==null,"Partial recovery offers an explicit provisional-open action without auto-applying");Check(((TextBox)Get(form,"status")).Text.Contains("Original page 2, measures 2-5"),"Visible provisional status retains the exact missing range");typeof(Button).GetMethod("OnClick",F).Invoke(button,new object[]{EventArgs.Empty});Check(Path.GetFileName(Path.GetDirectoryName(form.RepairedFilePath))=="Repaired Music"&&PdfRepairCheckpoint.Hash(form.RepairedFilePath)==PdfRepairCheckpoint.Hash(candidate),"Explicit provisional-open action selects the recovered MusicXML from the score-only folder");candidate=form.RepairedFilePath;}
 Check(File.ReadAllText(original)==before,"Provisional review never rewrites the original");BeatChart c;string error;Check(MusicXmlLoader.TryImport(candidate,out c,out error)&&c.SourceStringCount==4&&c.TuningIsSupplied&&c.OpenMidiNotes.Take(4).SequenceEqual(new[]{69,64,60,67}),"Annotated MusicXML retains the original four-string re-entrant layout");Check(c.ImportNotice.Contains("PROVISIONAL READING")&&c.ImportNotice.Contains("Original page 2, measures 2-5")&&c.Beats.Sum(b=>b.PlaybackNotes.Count)==1,"Uncertainty metadata loads without adding or losing notes");
 File.Delete(candidate+".repair-notice.txt");string savedPath=Path.Combine(folder,"saved-reading.txt");
 using(var r=ReaderProbeSetup.Create()){
  r.OpenPath(candidate);Wait(r);Quiet(r,"PROVISIONAL READING");
  Check(((BeatChart)Get(r,"beatChart")).ImportNotice.Contains("Original page 2, measures 2-5"),"Exact missing ranges remain in repair metadata");
  var oldChart=(BeatChart)Get(r,"beatChart");
  oldChart.SourceText+="\r\n"+oldChart.ImportNotice;
  File.WriteAllText(savedPath,SavedReadingStore.Encode("",new SavedReadingData{Chart=oldChart,SourcePath=candidate,SourceExtension=".musicxml"}));
 }
 File.Move(original,Path.Combine(folder,"original-retained.musicxml"));
 File.Move(candidate,Path.Combine(folder,"candidate-retained.musicxml"));
 using(var reopened=ReaderProbeSetup.Create()){
  reopened.OpenPath(savedPath);Wait(reopened);Quiet(reopened,"PROVISIONAL READING");
  Check(((BeatChart)Get(reopened,"beatChart")).ImportNotice.Contains("Original page 2, measures 2-5"),"Legacy saved reading retains repair metadata without showing it");
 }
 string tab="Original six-string excerpt\ne|--0--2--|\nB|--------|\nG|--------|\nD|--------|\nA|--------|\nE|--------|";
 var textResult=Partial(tab,"txt","tablature");string txt=Path.Combine(folder,"provisional-tab.txt");
 File.WriteAllText(txt,InAppRemediation.AnnotateReading(textResult,InAppRemediation.ReadingNotice(textResult)));
 using(var r=ReaderProbeSetup.Create()){
  r.OpenPath(txt);Wait(r);Quiet(r,"PROVISIONAL READING");
  Check(((TabDocument)Get(r,"document")).Events.Count==TabParser.Parse(tab).Events.Count,"Text repair leaves every original fret event intact");
  Check(SavedReadingStore.Decode((string)Call(r,"BuildDescriptionText")).RepairNotes.Contains("Original page 2, measures 2-5"),"Text repair report persists outside visible saved music");
 }
 string galaxy=Environment.GetEnvironmentVariable("SPEAKTAB_GALAXY_INPUT");
 if(!String.IsNullOrWhiteSpace(galaxy)){
  byte[] originalBytes=File.ReadAllBytes(galaxy);
  BeatChart piano;
  Check(MusicXmlLoader.TryImport(galaxy,2,out piano,out error)&&piano.SelectedPartName=="Piano","Actual Galaxy Express piano imports");
  using(var r=ReaderProbeSetup.Create()){
   Call(r,"DisplayBeatChart",piano,galaxy,false);
   Quiet(r,"Musical accuracy has not been independently verified");
   Check(piano.ImportNotice.Contains("Musical accuracy has not been independently verified"),"Galaxy Express report remains available in repair metadata");
   Check(piano.Beats.Sum(b=>b.PlaybackNotes.Count)>0&&piano.PlaybackMeasures.Count==62,"Galaxy Express retains its notes and 62 measures");
  }
  Check(originalBytes.SequenceEqual(File.ReadAllBytes(galaxy)),"Galaxy Express MusicXML stays byte-identical");
 }
 var invalid=Partial("not a readable tab","txt","tablature");Check(!invalid.Importable&&!invalid.CanApply,"Malformed score structure remains unimportable rather than a fabricated reading");
 Console.WriteLine("Provisional recovery, original preservation, embedded warnings, saved reopen and export checks passed. No provider or microphone used.");return 0;
 }catch(Exception e){Console.WriteLine("FAIL: "+e.GetBaseException());return 1;}}
}
