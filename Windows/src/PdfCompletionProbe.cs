using System;using System.IO;using System.Linq;using System.Reflection;using System.Threading;using System.Threading.Tasks;using System.Net.Http;using System.Xml;using System.Windows.Forms;using AccessibleGuitarTabReader;
class PdfCompletionProbe {
 static void Check(bool v,string s){if(!v)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static string Score(int m,string attrs,string notes){return "<score-partwise><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part></part-list><part id='P1'><measure number='"+m+"'><attributes><divisions>1</divisions><time><beats>1</beats><beat-type>4</beat-type></time>"+attrs+"</attributes>"+notes+"</measure></part></score-partwise>";}
 static string Note(string staff,bool pair,int octave=4,string duration="1",string letter="E"){return "<note><pitch><step>"+letter+"</step><octave>"+octave+"</octave></pitch><duration>"+duration+"</duration><type>quarter</type><staff>"+staff+"</staff>"+(pair?"<notations><technical><string>1</string><fret>0</fret></technical></notations>":"")+"</note>";}
 static string Json(string xml){return InAppRemediation.Json().Serialize(new{summary="Fixture",coverage="Requested measure",coverage_status="complete",missing_ranges="",page_kind="music",source_notation="mixed",warnings="Synthetic",reading_text="Fixture reading",format="musicxml",content=xml});}
 static BeatChart Chart(string xml,string path){File.WriteAllText(path,xml);BeatChart c;string e;if(!MusicXmlLoader.TryImport(path,out c,out e))throw new Exception(e);return c;}
 static void RetryChecks(){
  int calls=0,records=0;string answer=PdfRepairConnection.SendAsync(t=>{calls++;if(calls<3)throw new HttpRequestException("Connection closed");return Task.FromResult("recovered");},CancellationToken.None,null,(e,a,elapsed)=>{records++;Check(elapsed>=TimeSpan.Zero,"Retry records the elapsed time of the individual request");}).GetAwaiter().GetResult();
  Check(answer=="recovered"&&calls==3&&records==2,"Two bounded connection restarts recover the same unfinished request");
  calls=0;try{PdfRepairConnection.SendAsync(t=>{calls++;throw new TimeoutException("No data");},CancellationToken.None,null).GetAwaiter().GetResult();throw new Exception("Expected timeout");}catch(TimeoutException){}
  Check(calls==3,"Persistent timeouts stop after two retries instead of looping indefinitely");
  foreach(Exception fail in new Exception[]{new ChatGptSignInRequiredException(),new IncompleteModelResponseException("max_output_tokens","partial"),new IOException("Invalid saved file"),new InvalidOperationException("HTTP 400")}){
   calls=0;try{PdfRepairConnection.SendAsync(t=>{calls++;throw fail;},CancellationToken.None,null).GetAwaiter().GetResult();}catch(Exception got){Check(Object.ReferenceEquals(got,fail),"Non-transport failures retain the actual cause");}Check(calls==1,"Sign-in, output-budget, file and provider errors are not automatically resent");
  }
  calls=0;using(var cancel=new CancellationTokenSource()){try{PdfRepairConnection.SendAsync(t=>{calls++;cancel.Cancel();throw new OperationCanceledException(t);},cancel.Token,null).GetAwaiter().GetResult();}catch(OperationCanceledException){}Check(calls==1,"Explicit cancellation never restarts the request");}
 }
 [STAThread]static int Main(){try{
  AppDomain.CurrentDomain.AssemblyResolve+=delegate(object s,ResolveEventArgs a){using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(a.Name).Name+".dll")){if(stream==null)return null;var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);}};
  string folder=Path.Combine(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??Path.GetTempPath(),"pdf-completion-fixture-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
  string tab="<clef><sign>TAB</sign><line>5</line></clef><staff-details><staff-lines>6</staff-lines></staff-details>";
  string written="<clef><sign>G</sign><line>2</line></clef><transpose><chromatic>0</chromatic><octave-change>-1</octave-change></transpose>";
  string one=Score(1,tab,Note("1",true)),two=Score(2,written,Note("1",true,5)),three=Score(3,tab,Note("1",true));
  string joined=PdfRepairScoreMerge.Join(new[]{one,two,three});var c=Chart(joined,Path.Combine(folder,"joined.musicxml"));
  Check(c.Beats.SelectMany(b=>b.PlaybackNotes).All(n=>n.Midi==64),"A later standalone TAB passage does not inherit the previous passage's octave transposition");
  string twoStaff="<staves>2</staves><clef number='1'><sign>G</sign><line>2</line></clef><clef number='2'><sign>TAB</sign><line>5</line></clef><staff-details number='2'><staff-lines>6</staff-lines></staff-details>";
  string mirror=Score(4,twoStaff,Note("1",false)+"<backup><duration>1</duration></backup>"+Note("2",true));
  string rawJoin=one.Replace("</part></score-partwise>",new XmlDocument().OuterXml+mirror.Substring(mirror.IndexOf("<measure"),mirror.IndexOf("</part>")-mirror.IndexOf("<measure"))+"</part></score-partwise>");
  Check(InAppRemediation.Parse(Json(rawJoin)).CanApply,"TAB staff identity is checked at each measure, without applying an earlier TAB clef to a later ordinary staff");
  joined=PdfRepairScoreMerge.Join(new[]{one,mirror});c=Chart(joined,Path.Combine(folder,"mirror.musicxml"));
  var doc=new XmlDocument();doc.LoadXml(joined);
  Check(c.Beats.SelectMany(b=>b.PlaybackNotes).Count()==2&&doc.SelectNodes("//note[pitch]").Count==2&&doc.SelectNodes("//note[staff='2']").Count==0,"An independently verified staff/TAB mirror is consolidated without doubled playback");
  Check(InAppRemediation.Parse(Json(joined)).CanApply,"Consolidated music retains valid supplied string/fret data");
  string namespaced=mirror.Replace("<score-partwise>","<score-partwise xmlns='urn:synthetic:musicxml'>");
  var nsChart=Chart(PdfRepairScoreMerge.Join(new[]{namespaced}),Path.Combine(folder,"namespace.musicxml"));Check(nsChart.Beats.SelectMany(b=>b.PlaybackNotes).Count()==1,"Namespace-qualified MusicXML retains the same verified mirror handling");
  string twelve=one.Replace("<divisions>1</divisions>","<divisions>12</divisions>").Replace("<duration>1</duration>","<duration>12</duration>");
  var divisionChart=Chart(PdfRepairScoreMerge.Join(new[]{twelve,three.Replace("<divisions>1</divisions>","")}),Path.Combine(folder,"divisions.musicxml"));Check(divisionChart.Beats.SelectMany(b=>b.PlaybackNotes).All(n=>Math.Abs(n.Duration-1)<0.000001),"A standalone passage's default duration divisions do not inherit an earlier passage's scale");
  string different=mirror.Replace("<octave>4</octave></pitch><duration>1</duration><type>quarter</type><staff>1</staff>","<octave>5</octave></pitch><duration>1</duration><type>quarter</type><staff>1</staff>");
  doc.LoadXml(PdfRepairScoreMerge.Join(new[]{different}));Check(doc.SelectNodes("//note[pitch]").Count==2,"Different simultaneous musical performances are never silently collapsed as a mirror");
  Check(!InAppRemediation.Parse(Json(Score(1,tab,Note("1",false)))).Importable,"A genuinely missing TAB string/fret pair remains rejected");
  string numbered=Score(1,"<transpose number='1'><chromatic>0</chromatic><octave-change>-1</octave-change></transpose>",Note("1",false,5));
  joined=PdfRepairScoreMerge.Join(new[]{numbered,Score(2,"",Note("1",false))});c=Chart(joined,Path.Combine(folder,"numbered.musicxml"));Check(c.Beats.SelectMany(b=>b.PlaybackNotes).All(n=>n.Midi==64),"Staff-specific transposition is reset at a standalone passage boundary and every declared transpose is read");
  string original=Path.Combine(folder,"Original.pdf");File.WriteAllText(original,"Synthetic hash-checked source; local rebuild never parses or sends it");
  var pages=new[]{new RepairAttachment{Name="Original.pdf",SourcePage=1,SourcePageCount=1,FirstMeasure=1,LastMeasure=1},new RepairAttachment{Name="Original.pdf",SourcePage=1,SourcePageCount=1,FirstMeasure=2,LastMeasure=2}};
  string progress=Path.Combine(folder,"Saved Readings","AI Repairs","Original - repair","Repair progress");var checkpoint=PdfRepairCheckpoint.Create(original,null,"","Recover TAB",0,"fixture","high",pages,progress);checkpoint.Record(InAppRemediation.Parse(Json(one)));checkpoint.Record(InAppRemediation.Parse(Json(two)));
  string[] before=checkpoint.Data.Saved.Select(s=>s.SHA256).ToArray();var rebuilt=VisualPdfRepair.RebuildSaved(checkpoint,true);
  Check(rebuilt.CanApply&&checkpoint.Data.Saved.Select(s=>s.SHA256).SequenceEqual(before),"All received passages can be rebuilt locally without changing or resending saved replies");
  Check(SavedPdfRepairs.Find(Path.Combine(folder,"Saved Readings","AI Repairs")).Count==1,"A fully received repair remains discoverable from the ordinary saved-repair route");
  using(var f=SavedPdfRepairs.OpenSaved(checkpoint.PathName)){var button=(Button)typeof(RemediationForm).GetField("continueSaved",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(f);Check(button.Enabled&&button.Text=="Rebuild saved reading","A fully received repair offers the no-send rebuild action");}
  var failure=new RepairResult{Importable=false,Validation="A concrete combination failure",CoverageStatus="complete",MissingRanges=""};string status=checkpoint.Status(false,failure);Check(status.StartsWith("All 2 of 2 passages received and saved.")&&status.Contains("concrete combination failure")&&!status.Contains("repair stopped"),"The short result gives all-received count and actual final check reason instead of a generic stop");
  File.AppendAllText(original,"changed");bool rejected=false;try{VisualPdfRepair.RebuildSaved(checkpoint,true);}catch(IOException){rejected=true;}Check(rejected,"Changed original input still prevents reuse of saved passages");
  using(var reader=ReaderProbeSetup.Create()){var layout=reader.Controls.Cast<Control>().SelectMany(x=>Descendants(x)).OfType<TableLayoutPanel>().FirstOrDefault(x=>x.AccessibleName=="Music reader");Check(layout!=null&&layout.AccessibleRole==AccessibleRole.Grouping&&!layout.TabStop,"The reader layout has a meaningful accessible label and does not add a tab stop");}
  RetryChecks();Console.WriteLine("All focused completion and connection checks passed.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e);return 1;}}
 static System.Collections.Generic.IEnumerable<Control> Descendants(Control root){yield return root;foreach(Control c in root.Controls)foreach(var child in Descendants(c))yield return child;}
}
