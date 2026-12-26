using System;using System.IO;using System.Linq;using System.Reflection;using System.Text.RegularExpressions;using System.Windows.Forms;using AccessibleGuitarTabReader;
class ShortScoreReadingsProbe {
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Get(object r,string n){return r.GetType().GetField(n,F).GetValue(r);}
 static object Call(object r,string n,params object[] a){return r.GetType().GetMethod(n,F).Invoke(r,a);}
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS: "+name);}
 static string ChartData(BeatChart c){string saved=SavedReadingStore.Encode("",new SavedReadingData{Chart=c});string payload=saved.Substring(saved.IndexOf("## REOPENABLE READING DATA\n",StringComparison.Ordinal)+"## REOPENABLE READING DATA\n".Length).Trim();var xml=new System.Xml.XmlDocument();xml.LoadXml(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(payload)));return xml.DocumentElement.OuterXml.Replace("\r\n","\n");}
 [System.Runtime.InteropServices.DllImport("user32.dll",EntryPoint="PostMessageW")]
 static extern bool PostKey(IntPtr handle,uint message,IntPtr key,IntPtr data);
 static void ReaderKey(ReaderForm reader, StableScoreList list, Keys key)
 {
  if((key&Keys.Modifiers)==Keys.None)
  {
   ReaderProbeSetup.NeutralPostedKeyModifiers();
   Check(PostKey(list.Handle,0x100,(IntPtr)(int)key,IntPtr.Zero) &&
     PostKey(list.Handle,0x101,(IntPtr)(int)key,IntPtr.Zero),"Post "+key+" to the focused score");
   Application.DoEvents();
   return;
  }
  var message=Message.Create(list.Handle,0x100,new IntPtr((int)(key&Keys.KeyCode)),IntPtr.Zero);
  var args=new object[]{message,key};
  Check((bool)reader.GetType().GetMethod("ProcessCmdKey",F).Invoke(reader,args),"Reader handles "+key);
  Application.DoEvents();
 }

 static string FocusedReading(ReaderForm reader,StableScoreList list,int expectedPosition)
 {
  Check(list.Focused && list.FocusedItem!=null && list.FocusedItem.Text==Convert.ToString(list.SelectedItem) &&
    (int)Call(reader,"SelectedGlobalIndex")==expectedPosition,"Native focused item belongs to position "+expectedPosition);
  return list.FocusedItem.Text;
 }

 static void FirstNoteAtChordChange(string folder)
 {
  const string start="<score-partwise><part-list><score-part id='P'><part-name>Piano</part-name></score-part></part-list><part id='P'><measure number='1'><attributes><divisions>1</divisions></attributes>";
  const string harmony="<harmony><root><root-step>{0}</root-step></root><kind>major</kind></harmony>";
  const string note="<note><pitch><step>{0}</step><octave>4</octave></pitch><duration>1</duration><voice>1</voice><type>quarter</type><staff>1</staff></note>";
  string path=Path.Combine(folder,"note-before-harmony.musicxml");
  File.WriteAllText(path,start+String.Format(harmony,"C")+String.Format(note,"D")+
    String.Format(harmony,"G")+String.Format(note,"F")+String.Format(note,"A")+
    String.Format(harmony,"F")+"<note><rest/><duration>1</duration><type>quarter</type></note></measure></part></score-partwise>");
  foreach(bool recall in new[]{false,true})
  using(var reader=ReaderProbeSetup.Create())
  {
   reader.OpenPath(path);
   reader.GetType().GetField("recallStyleNavigation",F).SetValue(reader,recall);
   Call(reader,"RebuildMeasureChoices",0);
   reader.Show();reader.Activate();
   var list=(StableScoreList)Get(reader,"eventList");
   list.Focus();Application.DoEvents();
   Check(FocusedReading(reader,list,0).Contains("D4"),"Opening a mixed beat first presents its written note, Recall "+recall);
   ReaderKey(reader,list,Keys.Alt|Keys.Right);
   string arrival=FocusedReading(reader,list,1);
   Check(arrival.Contains("F4")&&!arrival.Contains("Chord change"),"Forward chord jump names the written note on first arrival");
   ReaderKey(reader,list,Keys.Down);
   string harmonyRow=FocusedReading(reader,list,1);
   Check(harmonyRow.Contains("Chord change to G")&&!harmonyRow.Contains("F4"),"Plain Down reaches the separate written G chord");
   ReaderKey(reader,list,Keys.Up);
   Check(FocusedReading(reader,list,1)==arrival,"Plain Up returns to the same note");
   ReaderKey(reader,list,Keys.Down);
   ReaderKey(reader,list,Keys.Right);
   Check(FocusedReading(reader,list,2).Contains("A4"),"Right from the chord resumes ordinary note movement");
   ReaderKey(reader,list,Keys.Left);
   Check(FocusedReading(reader,list,1)==arrival,"Returning and first arrival give the same note");
   ReaderKey(reader,list,Keys.Alt|Keys.Left);
   Check(FocusedReading(reader,list,0).Contains("D4"),"Backward chord jump first names the written note");
   ReaderKey(reader,list,Keys.Down);
   Check(FocusedReading(reader,list,0).Contains("Chord change to C"),"Opening chord is available below its note");
   ReaderKey(reader,list,Keys.Alt|Keys.Right);
   Check(FocusedReading(reader,list,1)==arrival,"A jump from another chord row selects the note at its destination");
   ReaderKey(reader,list,Keys.Right);
   ReaderKey(reader,list,Keys.Right);
   Check(FocusedReading(reader,list,3).IndexOf("rest",StringComparison.OrdinalIgnoreCase)>=0,"Written rest remains the primary row");
   ReaderKey(reader,list,Keys.Down);
   Check(FocusedReading(reader,list,3).Contains("Chord change to F"),"Chord is accessible below a written rest");
   reader.Hide();
  }
 }
 static void ChordSheetChanges(string folder)
 {
  string source="Original practice\r\nVerse:\r\n[C]copper wick [C]bright bright [G]paper kite\r\n";
  string path=Path.Combine(folder,"printed-fixture.cho");
  File.WriteAllText(path,source);
  string xml=Path.Combine(folder,"written-fixture.musicxml");
  File.WriteAllText(xml,"<score-partwise version='3.1'><part-list><score-part id='P1'><part-name>Voice</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions></attributes>"+
   "<harmony><root><root-step>C</root-step></root><kind>major</kind></harmony><note><pitch><step>D</step><octave>4</octave></pitch><duration>1</duration><lyric><text>bright</text></lyric></note>"+
   "<harmony><root><root-step>G</root-step></root><kind>major</kind></harmony><note><pitch><step>F</step><octave>4</octave></pitch><duration>1</duration><notations><articulations><staccato/></articulations></notations><lyric><text>bright</text></lyric></note>"+
   "<note><rest/><duration>1</duration><type>quarter</type></note></measure></part></score-partwise>");
  Type locale=typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale");
  var select=locale.GetMethod("Select",BindingFlags.Static|BindingFlags.NonPublic);
  string previous=(string)locale.GetProperty("Language",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null,null);
  try
  {
   foreach(string language in new[]{"en-US","it-IT"})
   using(var r=ReaderProbeSetup.Create())
   {
    select.Invoke(null,new object[]{language});
    r.OpenPath(path);
    string chordLabel=language=="it-IT"?"Accordo scritto ":"Printed chord ";
    string exported=(string)Call(r,"BuildExportText");
    Check(Regex.Matches(exported,Regex.Escape(chordLabel+"C.")).Count==1 &&
      Regex.Matches(exported,Regex.Escape(chordLabel+"G.")).Count==1 &&
      Regex.Matches(exported,"copper wick|bright bright|paper kite").Count==3,
      language+" readable sheet retains new words and first/change-only harmony");
    string saved=(string)Call(r,"BuildDescriptionText");
    Check(SavedReadingStore.Decode(saved).SourceText.Replace("\r","")==source.Replace("\r",""),
      language+" saved Text preserves authored chord markers and words");
    string savedPath=Path.Combine(folder,"saved-"+language+".txt");File.WriteAllText(savedPath,saved);
    r.OpenPath(savedPath);
    Call(r,"GoToGlobalPosition",4,false);
    var rows=(StableScoreList)Get(r,"eventList");
    var sheetPositions=(System.Collections.Generic.List<int>)Get(r,"visiblePositionIndexes");
    Check(sheetPositions.Distinct().SequenceEqual(new[]{0,4,8}),
      language+" reopened sheet omits all nine empty counts and retains the lyric-only position");
    string reviewed=(string)Call(r,"MeasureChordsAndLyricsText",4);
    Check(reviewed.Contains("bright bright") && !reviewed.Contains("copper wick") &&
      !reviewed.Contains("Printed chord: C") && !reviewed.Contains("Accordo scritto: C"),
      language+" reviewing a repeated written symbol shows its new words");
    Check(((TextBox)Get(r,"sourceBox")).Text.Replace("\r","").TrimEnd()==source.Replace("\r","").TrimEnd(),
      language+" the original sheet retains every printed symbol and word");
    string repeated=Convert.ToString(rows.SelectedItem);
    Check(repeated.Contains("bright bright")&&!repeated.Contains(chordLabel) &&
      !((string)Call(r,"FormatPracticePosition",5)).Contains("bright"),
      language+" saved sheet speaks the lyric at its repeated symbol once across measures");
    Call(r,"GoToChordChange",1);
    Check(Convert.ToString(rows.SelectedItem).Contains(chordLabel+"G") && Convert.ToString(rows.SelectedItem).Contains("paper kite"),
      language+" a chord sheet with suggested fingerings keeps its chord and new lyric on arrival");
    Check(((string)Call(r,"FullBeatDescription",5)).Contains("copper wick bright bright paper kite"),
      language+" explicit full details still return the entire supplied lyric line");
    BeatChart written;string reason;
    Check(MusicXmlLoader.TryImport(xml,out written,out reason),language+" written MusicXML control imports");
    Call(r,"DisplayBeatChart",written,xml,false);
    string score=(string)Call(r,"BuildExportText");
    var writtenPositions=(System.Collections.Generic.List<int>)Get(r,"visiblePositionIndexes");
    Check(writtenPositions.Distinct().SequenceEqual(new[]{0,1,2}) && written.Beats[2].PlaybackRests.Count==1 &&
      rows.Items.Cast<object>().Any(o=>o.ToString().IndexOf("staccato",StringComparison.OrdinalIgnoreCase)>=0),
      language+" native rows retain the written articulation and a real rest");
    Call(r,"GoToGlobalPosition",2,false);
    Check(rows.SelectedItem.ToString().IndexOf(language=="it-IT"?"pausa":"rest",StringComparison.OrdinalIgnoreCase)>=0,
      language+" the original written rest is selectable");
    Check(written.Beats.Count==3 && written.Beats[0].ChordName=="C" && written.Beats[1].ChordName=="G" &&
      written.Beats.Take(2).All(b=>b.LyricCue=="bright" && b.PlaybackNotes.Count==1) &&
      Regex.Matches(score,"bright").Count==2,
      language+" written harmonies, pitches and separately sung repeated words survive");
   }
  }
  finally {select.Invoke(null,new object[]{previous});}
 }
 [STAThread]static int Main(){try{
 AppDomain.CurrentDomain.AssemblyResolve+=delegate(object s,ResolveEventArgs e){using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(e.Name).Name+".dll")){if(stream==null)return null;var b=new byte[stream.Length];stream.Read(b,0,b.Length);return Assembly.Load(b);}};
 string output=Path.GetFullPath(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??"work/short-readings-test");Directory.CreateDirectory(output);
 ChordSheetChanges(output);
 FirstNoteAtChordChange(output);
 string original=Environment.GetEnvironmentVariable("SPEAKTAB_GP_READING_FIXTURE");
 if(!String.IsNullOrEmpty(original)){
 byte[] source=File.ReadAllBytes(original);GuitarProSong song;BeatChart chart=null;string reason;
 Check(GuitarProLoader.TryParse(original,out song,out reason)&&GuitarProLoader.ConvertToChart(song,1,out chart,out reason),"Actual Guitar Pro fixture imports without a provider request");
 using(var r=ReaderProbeSetup.Create()){
  Call(r,"DisplayBeatChart",chart,original,false);string before=ChartData(chart);string exported=(string)Call(r,"BuildExportText"),native=(string)Call(r,"BuildDescriptionText"),report=SavedReadingStore.Report(native);
  File.WriteAllText(Path.Combine(output,"Actual Guitar Pro - short reading.txt"),exported);
  Check(exported.Contains("## M1")&&exported.Contains("B1")&&exported.Contains("S6 F3")&&exported.Contains("F0")&&(exported.Contains("32nd note")||exported.Contains("measured length: 0.125 quarter-note beats")),"Offline text has measure headings, compact beat/string/fret labels and the supplied written length or an explicit numeric fallback");
  var originalTrack=song.Tracks[0];string sourceCapo=originalTrack.Capo>0?"Capo at fret "+originalTrack.Capo+".":"";string sourceTuning=String.Join(", ",originalTrack.Tuning.Select(n=>MusicReadingHelp.Note(n-originalTrack.Capo)).ToArray());
  string tuningLabel=originalTrack.Capo>0?"Tuning before capo":"Open-string tuning";
  Check(exported.Contains(tuningLabel+", S1 to S6: "+sourceTuning)&&(originalTrack.Capo>0?exported.Contains(sourceCapo):!Regex.IsMatch(exported,@"(?im)^Capo\b")),"Guitar Pro export states physical tuning and only a positive supplied capo");
  Check(!Regex.IsMatch(exported,@"\bDuration\b",RegexOptions.IgnoreCase)&&!exported.Contains("Technique help:")&&!exported.Contains("Additional written techniques:")&&!exported.Contains("IMPORTED SOURCE TEXT")&&!exported.Contains("REOPENABLE READING DATA"),"Plain text contains no repeated labels, technique dictionary, duplicated score summary or encoded data");
  Check(!exported.ToLowerInvariant().Contains("let ring")&&!exported.Contains("Hold G"),"Unchanged chord reminders and per-note let-ring commentary are absent from normal text");
  Check(Regex.IsMatch(exported,@"\b(?:hammer-on|pull-off) to F\d+\b")&&
   !exported.Contains("hammer-on/pull-off destination"),"Guitar Pro legato is described once at its origin in the short text");
  var list=(StableScoreList)Get(r,"eventList");Check(list.Items.Cast<object>().Select(Convert.ToString).Any(t=>t.Contains("Measure 1, beat 1"))&&list.Items.Cast<object>().Select(Convert.ToString).Any(t=>t.Contains("String 6: fret 3")),"Native reader rows retain full words for speech");
  var reopened=SavedReadingStore.Decode(native);File.WriteAllText(Path.Combine(output,"chart-before.txt"),before);File.WriteAllText(Path.Combine(output,"chart-after.txt"),ChartData(chart));File.WriteAllText(Path.Combine(output,"chart-reopened.txt"),ChartData(reopened.Chart));Check(ChartData(reopened.Chart)==before&&ChartData(chart)==before,"Saving and exporting preserve every structured note, length, tie, technique, source detail and playback property");
  Check(reopened.Chart.Beats.Any(b=>(b.Detail??"").Contains("let ring")),"Explicit let-ring markings remain available in full details and reopened data");
  string full=(string)Call(r,"FullBeatDescription",3);File.WriteAllText(Path.Combine(output,"Actual Guitar Pro - full explanation.txt"),full);Check(!full.Contains("Technique help:")&&!full.Contains("without picking again")&&!full.Contains("Additional written techniques:")&&!Regex.IsMatch(full,@"\bDuration\b",RegexOptions.IgnoreCase),"Full explanation removes dictionary definitions and generated filler labels");
  int selected=(int)Call(r,"SelectedGlobalIndex");Call(r,"BuildExportText");Check((int)Call(r,"SelectedGlobalIndex")==selected,"Export leaves the selected score position unchanged");
  Check(exported.Contains("B4.125"),"New Guitar Pro reading retains the exact eighth-of-a-beat position rather than rounding to 4.13");
  using(var again=ReaderProbeSetup.Create()){string file=Path.Combine(output,"reopenable.txt");File.WriteAllText(file,native);again.OpenPath(file);Check(((StableScoreList)Get(again,"eventList")).Items.Cast<object>().Select(Convert.ToString).Any(t=>t.Contains("String 6: fret 3")),"Opening the short-labelled saved text in SpeakTab restores full-word reader rows");}
 }
 Check(File.ReadAllBytes(original).SequenceEqual(source),"Actual original Guitar Pro file remains byte identical");
 }
 string xml="<score-partwise><part-list><score-part id='P'><part-name>Guitar</part-name></score-part></part-list><part id='P'><measure number='1'><attributes><divisions>4</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes><note><pitch><step>B</step><alter>-1</alter><octave>3</octave></pitch><duration>4</duration><voice>1</voice><tie type='start'/><notations><technical><string>3</string><fret>3</fret></technical><tied type='start'/></notations></note><note><pitch><step>B</step><alter>-1</alter><octave>3</octave></pitch><duration>8</duration><voice>1</voice><tie type='stop'/><notations><technical><string>3</string><fret>3</fret></technical><tied type='stop'/></notations></note><backup><duration>12</duration></backup><note><pitch><step>E</step><octave>4</octave></pitch><duration>2</duration><voice>2</voice><notations><technical><string>1</string><fret>0</fret><hammer-on type='start' number='1'/></technical></notations></note><note><pitch><step>F</step><alter>1</alter><octave>4</octave></pitch><duration>2</duration><voice>2</voice><notations><technical><string>1</string><fret>2</fret><hammer-on type='stop' number='1'/></technical></notations></note><forward><duration>8</duration></forward></measure></part></score-partwise>";
 string path=Path.Combine(output,"overlap.musicxml");File.WriteAllText(path,xml);
 using(var r=ReaderProbeSetup.Create()){
  r.OpenPath(path);string shortText=(string)Call(r,"BuildExportText");File.WriteAllText(Path.Combine(output,"overlap-short.txt"),shortText);
  Check(shortText.Contains("measured length: 1 quarter-note beat")&&shortText.Contains("measured length: 0.5 quarter-note beats")&&shortText.ToLowerInvariant().Contains("tied"),"Notes without a written type use measured lengths, and the tie remains identified");
  Check(Regex.Matches(shortText,@"\bS3 F3").Count==1&&shortText.Contains("B flat3"),"Tied B-flat is announced at the attack once, not at its later tie segment");
  Check(shortText.Contains("hammer-on"),"MusicXML hammer-on source marks remain in the primary reading");
  var chart=(BeatChart)Get(r,"beatChart");string data=ChartData(chart);SavedReadingStore.Decode((string)Call(r,"BuildDescriptionText"));Check(ChartData(chart)==data,"Overlap text formatting does not change playback or note lengths");
 }
 var track=new GuitarProTrack{Number=1,Name="Guitar",StringCount=6,IsStringed=true,Tuning=new[]{64,59,55,50,45,40}};var measure=new GuitarProMeasure{Number=1,Numerator=4,Denominator=4};var beat=new GuitarProBeat{Number=1,VoiceNumber=1,BeatPosition=1,DurationTicks=960,Frets=new[]{-1,2,-1,-1,-1,-1},Text="Keep this written instruction; duration 2 beats is the author's wording."};beat.Notes.Add(new GuitarProNote{StringNumber=1,IsDead=true});beat.Notes.Add(new GuitarProNote{StringNumber=2,Fret=2,MidiPitch=61,IsPalmMute=true,IsHammerPullOrigin=true,IsLetRing=true,Bend="bend and release"});measure.Beats.Add(beat);measure.Beats.Add(new GuitarProBeat{Number=2,VoiceNumber=1,BeatPosition=2,StartTicks=960,DurationTicks=960,IsRest=true});var after=new GuitarProBeat{Number=3,VoiceNumber=1,BeatPosition=3,StartTicks=1920,DurationTicks=960,Frets=new[]{-1,3,-1,-1,-1,-1}};after.Notes.Add(new GuitarProNote{StringNumber=2,Fret=3,MidiPitch=62});measure.Beats.Add(after);track.Measures.Add(measure);var synthetic=new GuitarProSong{Title="Mute and technique fixture"};synthetic.Tracks.Add(track);BeatChart c;string why;Check(GuitarProLoader.ConvertToChart(synthetic,1,out c,out why),"Mute fixture converts");using(var r=ReaderProbeSetup.Create()){Call(r,"DisplayBeatChart",c,Path.Combine(output,"fixture.gp"),false);string text=(string)Call(r,"BuildExportText");File.WriteAllText(Path.Combine(output,"mutes-short.txt"),text);Check(text.Contains("Open-string tuning")&&text.IndexOf("capo",StringComparison.OrdinalIgnoreCase)<0,"No-capo Guitar Pro export uses a neutral tuning label");Check(text.Contains("muted")&&text.Contains("Palm muted")&&text.Contains("hammer-on/pull-off")&&!text.Contains("hammer-on/pull-off start")&&text.Contains("bend and release"),"Dead notes, palm mute, legato and bend information remain in Ctrl+2-derived text");Check(((string)Call(r,"ShortSourceInstructions",c.Beats[0])).Contains("Palm muted")&&!((string)Call(r,"ShortSourceInstructions",c.Beats[1])).Contains("Palm mute")&&((string)Call(r,"ShortSourceInstructions",c.Beats[2])).Contains("Palm mute off"),"Palm mute changes at played notes, not at a rest or an invented duration endpoint");Check(!text.Contains("ends before this position"),"Ordinary reading does not claim a written palm-mute end");Check(text.Contains(beat.Text),"Actual author instructions are preserved verbatim, including words that would be filler in a generated label");Check(!text.ToLowerInvariant().Contains("let ring"),"Let ring is acknowledged without inventing a duration-based endpoint");}
 var positive=(string[])typeof(ReaderForm).GetMethod("PositiveCapoLines",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{"Capo: none\nCapo: 0\nDa capo\nTuning before capo, strings 1 to 6\nCapo at fret 3.\nCapo: 4"});
 Check(positive.SequenceEqual(new[]{"Capo at fret 3.","Capo: 4"}),"Capo extraction ignores no-capo, zero, tuning labels and Da capo");
 Console.WriteLine("Short reading checks passed. No user file changed and no external request made.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}


