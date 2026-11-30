using System;using System.IO;using System.Collections.Generic;using System.Reflection;using System.Text;using System.Threading;using System.Threading.Tasks;using System.Windows.Forms;using AccessibleGuitarTabReader;
class InAppRepairProbe {
 static void Check(bool b,string name){if(!b)throw new Exception(name);Console.WriteLine("PASS: "+name);}
 static object Field(object o,string n){return o.GetType().GetField(n,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(o);}
 static bool Find(Control c,string name){if(c is Button&&c.Text==name)return true;foreach(Control x in c.Controls)if(Find(x,name))return true;return false;}
 static void Resolve(){AppDomain.CurrentDomain.AssemblyResolve+=delegate(object s,ResolveEventArgs e){using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(e.Name).Name+".dll")){if(stream==null)return null;var b=new byte[stream.Length];stream.Read(b,0,b.Length);return Assembly.Load(b);}};}
 [STAThread]static int Main(string[] args){try{Resolve();if(args.Length>0){Live(args[0]).GetAwaiter().GetResult();return 0;}Local();return 0;}catch(Exception ex){Console.WriteLine("FAIL: "+ex.GetBaseException().Message);return 1;}}
 static void Local(){
  Directory.CreateDirectory("work/repair-fixtures");string source="work/repair-fixtures/original.txt";string original="Original exercise\r\n[Verse]\r\n| Am | C | G | D |";File.WriteAllText(source,original);
  var text=InAppRemediation.Load(source);Check(text.Text.Contains("| Am |"),"Original text is included without changing source");
  var pdf=InAppRemediation.Load(TestPaths.Fixture("practice-tab.pdf"));Check(pdf.Kind=="document"&&Convert.FromBase64String(pdf.Data)[0]==37,"PDF is attached as actual bytes, not OCR text");
  string payload=InAppRemediation.Json().Serialize(InAppRemediation.OpenAiContent(pdf,"Fix unreadable picking"));Check(payload.Contains("input_file")&&payload.Contains("application/pdf;base64")&&payload.Contains("Fix unreadable picking"),"OpenAI request includes PDF and user request");
  payload=InAppRemediation.Json().Serialize(InAppRemediation.ClaudeRequest("chosen-model",pdf,"Fix unreadable picking"));Check(payload.Contains("document")&&payload.Contains("base64")&&payload.Contains("Fix unreadable picking"),"Claude request includes PDF and user request");
  var score=InAppRemediation.Load(TestPaths.Fixture("practice.musicxml"));Check(score.Kind=="text"&&score.Text.Contains("score-partwise"),"Structured score supplied intact to repair");
  var good=new Dictionary<string,object>{{"summary","Recovered exercise"},{"coverage","All four source bars"},{"coverage_status","complete"},{"missing_ranges",""},{"page_kind","music"},{"warnings","Practice count inferred"},{"reading_text","Four chord changes"},{"format","txt"},{"content",original}};var result=InAppRemediation.Parse(InAppRemediation.Json().Serialize(good));Check(result.CanApply,"Returned complete chord chart passes actual importer");
  good["content"]="Welcome. Please visit a website.";result=InAppRemediation.Parse(InAppRemediation.Json().Serialize(good));Check(!result.Importable&&!result.TextOnly,"Prose is not offered as repaired playable music or a source reading");
  string suppliedLyrics="First supplied lyric line.\r\nSecond supplied lyric line.\r\n";good["source_notation"]="lyrics";good["content"]=suppliedLyrics;
  result=InAppRemediation.Parse(InAppRemediation.Json().Serialize(good));Check(result.TextOnly&&!result.Importable&&!result.CanApply&&result.Validation.Contains("no verified chords"),"Lyrics-only source words are accepted only as text, without score status");
  Check(InAppRemediation.InstructionsFor("Recover supplied words").Contains("source_notation to lyrics")&&InAppRemediation.InstructionsFor("Recover supplied words").Contains("no invented chords, notes, beats or measures"),"AI repair instructions request actual lyrics as text without invented music positions");
  good["content"]="| C | G |\r\nAI suggested these chords.\r\n";
  string chartReason;Check(SongImportCheck.CheckFile(new SongDownloadPage{Extension=".txt",FileBytes=Encoding.UTF8.GetBytes((string)good["content"])},out chartReason),"Safety fixture would parse as a chord chart without its source label");
  var mislabelled=InAppRemediation.Parse(InAppRemediation.Json().Serialize(good));Check(mislabelled.TextOnly&&!mislabelled.Importable&&!mislabelled.CanApply,"Lyrics-only source label prevents AI chord suggestions becoming source measures");
  good["content"]=suppliedLyrics;
  string returnedText;
  using(var f=new RemediationForm(source,"")){
   typeof(RemediationForm).GetMethod("AcceptRepairResult",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(f,new object[]{result,source});
   returnedText=Field(f,"candidate") as string;
   Check(returnedText!=null&&File.ReadAllText(returnedText)==suppliedLyrics&&((Button)Field(f,"open")).Text.Contains("Open returned text in reader"),"Text-only handoff saves exactly the returned words and offers a named reading action");
   Check(((TextBox)Field(f,"status")).Text.Contains("No verified chord, note, beat, or measure positions")&&f.RepairedFilePath==null,"Text-only status discloses no score and does not replace the original");
   typeof(RemediationForm).GetMethod("OpenRepairReading",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(f,new object[]{returnedText});
   Check(f.RepairedFilePath==returnedText&&File.ReadAllText(source)==original,"Opening text-only review keeps its private file and the original source unchanged");
  }
  using(var reader=ReaderProbeSetup.Create()){
   reader.OpenPath(returnedText);
   var sourceBox=(TextBox)Field(reader,"sourceBox");
   Check(sourceBox.ReadOnly&&sourceBox.Text==suppliedLyrics&&Field(reader,"beatChart")==null,"Returned words open read-only in Reader with no invented chart");
  }
  good.Remove("source_notation");good["content"]="";result=InAppRemediation.Parse(InAppRemediation.Json().Serialize(good));Check(!result.Importable&&result.Reading.Length>0,"Unrecoverable score keeps explanation visible");
  good["format"]="exe";good["content"]="fake";Check(!InAppRemediation.Parse(InAppRemediation.Json().Serialize(good)).Importable,"Unexpected output format cannot be opened");
  using(var f=new RemediationForm(source,"")){Check(Find(f,"Send file to AI for &repair (F5)"),"Repair action sends directly from app");Check(Find(f,"&Open repaired score in reader"),"Review action is present for explicitly opening a valid provisional result");Check(!((Button)Field(f,"open")).Enabled,"Open action disabled until a valid repair exists");Check(((TextBox)Field(f,"key")).UseSystemPasswordChar,"Provider key is masked");}
  string staff="<score-partwise><part-list><score-part id='P1'><part-name>Voice</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions></attributes><note><pitch><step>C</step><octave>4</octave></pitch><duration>1</duration></note></measure></part></score-partwise>";
  string declared="<!DOCTYPE score-partwise SYSTEM 'https://invalid.example/no-network.dtd'>"+staff;
  good["format"]="musicxml";good["content"]=declared;good["source_notation"]="staff";good["warnings"]="The source contains no tablature.";result=InAppRemediation.Parse(InAppRemediation.Json().Serialize(good));Check(result.Importable,"Standard MusicXML document declaration is ignored without external resolution");
  good["source_notation"]="mixed";result=InAppRemediation.Parse(InAppRemediation.Json().Serialize(good));Check(result.Importable&&!result.CanApply&&result.NotationLabelConflict,"Contradictory mixed label retains readable staff data only as provisional");InAppRemediation.RequireTablature(result);Check(!result.Importable,"An explicit tablature requirement still rejects a pitch-only result");
  good["source_notation"]="staff";good["content"]="<!DOCTYPE score-partwise [<!ENTITY hidden SYSTEM 'file:///not-readable'>]>"+staff.Replace("<part-name>Voice</part-name>","<part-name>&hidden;</part-name>");result=InAppRemediation.Parse(InAppRemediation.Json().Serialize(good));Check(!result.Importable,"External entity content remains blocked");
  Check(File.ReadAllText(source)==original,"Original source preserved");Console.WriteLine("Local in-app repair checks passed.");
 }
 static async Task Live(string mode){
  var plan=new ChatGptPlanClient();if(!plan.IsConnected)throw new Exception("No saved ChatGPT connection available for live verification.");
  using(var timeout=new CancellationTokenSource(TimeSpan.FromMinutes(3))){var models=await plan.ListModelsAsync(timeout.Token);if(models.Count==0)throw new Exception("No models available.");string model=models[0].Slug;Console.WriteLine("Testing saved connection, model "+model);
   var a=mode=="--pdf"?InAppRemediation.Load(TestPaths.Fixture("practice-tab.pdf")):InAppRemediation.Load("work/repair-fixtures/original.txt");
   string response=await plan.RemediateAsync(model,a,mode=="--pdf"?"Remediate only the first six-string tab system on page 1 into standard ASCII tab. Label this as a partial repair. Preserve visible string/fret values; mark uncertainty. Do not reproduce lyrics.":"Return this complete four-bar practice exercise as an accessible chord chart, retaining its chord order. Explain that rhythm is unspecified.",timeout.Token);
   Directory.CreateDirectory("work/repair-live");File.WriteAllText("work/repair-live/"+(mode=="--pdf"?"pdf":"text")+"-response.json",response);var result=InAppRemediation.Parse(response);Console.WriteLine("Coverage: "+result.Coverage);Console.WriteLine("Validation: "+result.Validation);Check(result.Importable,"Live AI result passes the reader importer");Console.WriteLine("Live repair round trip completed without browser or clipboard.");
  }
 }
}
