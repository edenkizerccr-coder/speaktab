using System;using System.IO;using System.Linq;using System.Reflection;using System.Threading;using System.Threading.Tasks;using System.Windows.Forms;using AccessibleGuitarTabReader;
class CurrentIssuesProbe {
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static object Field(object o,string n){return o.GetType().GetField(n,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(o);}
 static void Resolve(){AppDomain.CurrentDomain.AssemblyResolve+=delegate(object s,ResolveEventArgs e){using(var st=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(e.Name).Name+".dll")){if(st==null)return null;var b=new byte[st.Length];st.Read(b,0,b.Length);return Assembly.Load(b);}};}
 [STAThread]static int Main(string[] args){try{Resolve();if(args.Length>0){Live(args).GetAwaiter().GetResult();return 0;}Local();return 0;}catch(Exception ex){Console.WriteLine("FAIL: "+ex.GetBaseException().ToString());return 1;}}
 static void Local(){string path=TestPaths.Fixture("continuation-tab.txt");var doc=TabParser.Parse(File.ReadAllText(path));Console.WriteLine("Continuation exercise: "+doc.TabBlockCount+" six-string blocks, "+doc.MeasureCount+" measures, "+doc.Events.Count+" positions");Check(doc.TabBlockCount>20&&doc.MeasureCount>50&&doc.Events.Count>300,"Continuation exercise continuation staves are not dropped");Check(doc.Events.Last().LineNumber>150,"End-of-file tab blocks read");
 using(var r=ReaderProbeSetup.Create()){r.OpenPath(path);var opened=(TabDocument)Field(r,"document");Check(opened!=null&&opened.MeasureCount==doc.MeasureCount,"Actual reader retains all parsed Continuation exercise measures");var panel=(MainChatPanel)Field(r,"mainChat");using(var repair=new RemediationForm(path,"",panel.Connection)){Check(Object.ReferenceEquals(Field(repair,"plan"),panel.Connection),"Repair shares the main ChatGPT connection instance");}}
 var shortDoc=TabParser.Parse("Original\ne|--0--|\nB|--1--|\nG|--0--|\nD|--2--|\nA|--3--|\nE|-----|\n\n--2--|--3--|\n--3--|--0--|\n--2--|--0--|\n--0--|--0--|\n-----|--2--|\n-----|--3--|");Check(shortDoc.TabBlockCount==2&&shortDoc.MeasureCount==3,"Labelled opening plus bare continuation measures supported");Check(TabParser.Parse("A paragraph of ordinary prose\nSix lines should never become music\nWithout a valid numeric tab staff\nThese words remain plain text\nNo fret events are present here\nAll of these are ordinary sentences").Events.Count==0,"Prose does not become a tab staff");
  Check(SearchSourcePolicy.CanTryImport("https://www.tabfan.com/en/example-artist/example-title/"),"Supported chord-chart source can be checked");Check(!SearchSourcePolicy.CanTryImport("https://www.songsterr.com/a/wsa/example"),"Known unsupported provider is excluded before download");Check(!SearchSourcePolicy.CanTryImport("https://www.cifraclub.com/example-artist/example-title/"),"Publisher returning HTTP 403 on three tested pages is excluded from automatic AI import");Check(SearchSourcePolicy.CanTryImport("https://new-creator.example/original-tab.txt"),"New public publishers can be discovered and validated");
  CheckBeatEstimate();
  CheckSparseGuitarPro();
  CheckReloadedSession();
 }
 static void CheckBeatEstimate(){
  string tab="e|--0--5--|\nB|---------|\nG|---------|\nD|---------|\nA|---------|\nE|---------|";
  var parsed=TabParser.Parse(tab);
  Check(parsed.Events.Count==2&&parsed.Events[0].EstimatedBeat>=1&&parsed.Events[0].EstimatedBeat<parsed.Events[1].EstimatedBeat&&parsed.Events[1].EstimatedBeat<=4.5,"Text-tab horizontal spacing produces labeled beat estimates without asserting exact timing");
  using(var reader=ReaderProbeSetup.Create()){
   reader.OpenPath(TestPaths.Fixture("continuation-tab.txt"));
   var list=(StableScoreList)Field(reader,"eventList");
   Check(list.AccessibleName=="Notes and chords"&&Convert.ToString(list.SelectedItem).IndexOf("beat",StringComparison.OrdinalIgnoreCase)>=0&&!list.AccessibleName.Contains("estimated")&&!list.AccessibleName.Contains("practice")&&!list.AccessibleName.Contains("time position"),"Reader announces beat without repeating estimate context during navigation");
  }
 }
 static void CheckSparseGuitarPro(){
  string lyric=new string('L',120);
  var song=new GuitarProSong{Title="Synthetic sparse score",Format="GP",FullWords=lyric+"\nSecond complete line"};
  var track=new GuitarProTrack{Number=1,Name="Guitar",IsStringed=true,StringCount=6,Tuning=new[]{64,59,55,50,45,40}};
  var measure=new GuitarProMeasure{Number=1,Numerator=4,Denominator=4,StartTicks=0};
  measure.Beats.Add(new GuitarProBeat{Number=1,BeatPosition=1,DurationTicks=960,ChordName="G",LyricCue=lyric});
  measure.Beats.Add(new GuitarProBeat{Number=2,BeatPosition=2,StartTicks=960,DurationTicks=960});
  measure.Beats.Add(new GuitarProBeat{Number=3,BeatPosition=3,StartTicks=1920,DurationTicks=480,Text="ritardando"});
  measure.Beats.Add(new GuitarProBeat{Number=4,BeatPosition=4,StartTicks=2880,DurationTicks=960,IsRest=true});
  track.Measures.Add(measure);song.Tracks.Add(track);
  BeatChart chart;string reason;
  Check(GuitarProLoader.ConvertToChart(song,1,out chart,out reason),"Synthetic Guitar Pro score converts to an accessible reading");
  Check(chart.Beats.Count==3,"Guitar Pro skips an empty beat but keeps chord, instruction and written rest");
  Check(chart.Beats.All(b=>b.SpokenText.IndexOf("no note written",StringComparison.OrdinalIgnoreCase)<0),"Guitar Pro score has no filler non-events");
  Check(chart.Beats[0].SpokenText.Contains("1 beat;")&&chart.Beats[1].SpokenText.Contains("0.5 beats;")&&chart.Beats[2].SpokenText.Contains("1 beat;"),"Guitar Pro score retains each exact written length without a Duration label");
  Check(chart.Beats.Any(b=>b.SpokenText.Contains("ritardando"))&&chart.Beats.Any(b=>b.SpokenText.Contains("Rest")),"Guitar Pro keeps instruction and explicit rest");
  Check(chart.Beats[0].LyricCue==lyric&&chart.SourceText.Contains(lyric)&&chart.SourceText.Contains("Second complete line"),"Guitar Pro retains aligned lyrics and complete score words without an 80-character cut-off");
 }
 static void CheckReloadedSession(){
  string folder=Path.GetFullPath("work/auth-fixture-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);var flags=BindingFlags.NonPublic|BindingFlags.Instance;var writer=new ChatGptPlanClient();var reader=new ChatGptPlanClient();
  typeof(ChatGptPlanClient).GetField("storageFolder",flags).SetValue(writer,folder);typeof(ChatGptPlanClient).GetField("storageFolder",flags).SetValue(reader,folder);typeof(ChatGptPlanClient).GetField("credential",flags).SetValue(writer,null);typeof(ChatGptPlanClient).GetField("credential",flags).SetValue(reader,null);Check(!reader.IsConnected,"Existing client starts disconnected before a session is saved");
  var type=typeof(ChatGptPlanClient).GetNestedType("Credential",BindingFlags.NonPublic);var credential=Activator.CreateInstance(type,true);foreach(var pair in new[]{new[]{"ClientId","test-client"},new[]{"Subject","test-subject"},new[]{"Email","test@example.invalid"},new[]{"AccessToken","synthetic-access"},new[]{"RefreshToken","synthetic-refresh"},new[]{"IdToken",""},new[]{"Scope","chatgpt.tokens.use.direct"}})type.GetField(pair[0]).SetValue(credential,pair[1]);type.GetField("ExpiresAtUnix").SetValue(credential,DateTimeOffset.UtcNow.ToUnixTimeSeconds()+3600);typeof(ChatGptPlanClient).GetMethod("SaveCredential",flags).Invoke(writer,new[]{credential});Check(reader.IsConnected,"Already-open client notices a newly saved connection");
  type.GetField("AccessToken").SetValue(credential,"synthetic-rotated");typeof(ChatGptPlanClient).GetMethod("SaveCredential",flags).Invoke(writer,new[]{credential});var tokenTask=(Task<string>)typeof(ChatGptPlanClient).GetMethod("AccessTokenAsync",flags).Invoke(reader,new object[]{CancellationToken.None});Check(tokenTask.GetAwaiter().GetResult()=="synthetic-rotated","Existing client reloads refreshed credentials without re-sign-in");
  File.Delete(Path.Combine(folder,"session.dat"));Directory.Delete(folder);
 }
 static async Task Live(string[] addresses){
  foreach(string url in addresses){
   if(!SearchSourcePolicy.CanTryImport(url)){
    Console.WriteLine("Excluded unsupported address: "+url);
    continue;
   }
   using(var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(45))){
    try{
     var page=await SongDownloads.InspectAsync(url,cancel.Token);
     string reason;
     bool good=SongImportCheck.CheckFile(page,out reason);
     Console.WriteLine(url+" usable="+good+" material="+page.Material+" "+reason);
    }catch(Exception error){Console.WriteLine("Excluded: "+error.GetBaseException().Message);}
   }
  }
 }
}