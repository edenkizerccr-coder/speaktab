using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using AccessibleGuitarTabReader;
using AlphaTab;
using AlphaTab.Model;
using AlphaTab.Exporter;

class StructuredPartsProbe
{
 static int Checks;
 static string Output;
 static void Check(bool okay,string name){if(!okay)throw new Exception(name);Checks++;Console.WriteLine("PASS "+name);}
 static object Call(object target,string method,params object[] args){return target.GetType().GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(target,args);}
 static object Worker(string method,params object[] args){return typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.GuitarProImportWorker").GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static).Single(m=>m.Name==method&&m.GetParameters().Length==args.Length).Invoke(null,args);}
 static BeatChart LoadGp(string path,int part){BeatChart chart;string error;Check(GuitarProLoader.TryParseChart(path,part,out chart,out error),"GP direct import part "+part+": "+error);return chart;}
 static BeatChart LoadXml(string path,int part){BeatChart chart;string error;Check(MusicXmlLoader.TryImport(path,part,out chart,out error),"MusicXML import part "+part+": "+error);return chart;}
 static string BuildGp()
 {
  var score=new Score{Title="All instrument parts"};
  score.AddMasterBar(new MasterBar{TimeSignatureNumerator=4,TimeSignatureDenominator=4,IsRepeatStart=true});
  score.AddMasterBar(new MasterBar{TimeSignatureNumerator=4,TimeSignatureDenominator=4,RepeatCount=2});
  string[] names={"Bass four","Bass five","Bass six","Ukulele","Guitar seven","Keyboard","Singer","Percussion","Written rests"};
  int[] counts={4,5,6,4,7,0,0,0,0};
  int[] programs={33,34,35,24,25,0,52,0,73};
  for(int t=0;t<names.Length;t++){
   var track=new Track{Name=names[t]};track.PlaybackInfo.Program=programs[t];score.AddTrack(track);
   int staves=t==5?2:1;
   for(int s=0;s<staves;s++){
    var staff=new Staff();staff.StringTuning.Tunings=counts[t]>0?Enumerable.Range(0,counts[t]).Select(i=>(double)(64-i*5)).ToList():new List<double>();staff.IsPercussion=t==7;track.AddStaff(staff);
    for(int b=0;b<2;b++){
     var bar=new Bar{Clef=s==1?Clef.F4:Clef.G2};staff.AddBar(bar);
     int voices=t==5?2:1;
     for(int v=0;v<voices;v++){
      var voice=new Voice();bar.AddVoice(voice);
      var beat=new Beat{Duration=Duration.Whole,Text="Supplied wording "+t+" "+s+" "+v};
      voice.AddBeat(beat);
      if(t!=8){var note=counts[t]>0?new Note{String=counts[t],Fret=b+2}:t==7?new Note{PercussionArticulation=38}:new Note{Octave=s==1?3:4,Tone=v*4};beat.AddNote(note);}
     }
    }
   }
  }
  score.Finish(new Settings());
  string path=Path.Combine(Output,"all-parts.gp");var exported=new Gp7Exporter().Export(score,new Settings());var bytes=new byte[(int)exported.Length];for(int i=0;i<bytes.Length;i++)bytes[i]=(byte)exported[i];File.WriteAllBytes(path,bytes);return path;
 }
 static string BuildXml(bool timewise)
 {
  var parts=new StringBuilder();var list=new StringBuilder();
  string[] names={"Ukulele","Five-string bass","Seven-string guitar","Piano","Voice","Drum kit","Flute","Rest-only part","Dense harp"};
  int[] counts={4,5,7,0,0,0,0,0,0};
  for(int p=0;p<names.Length;p++){
   list.Append("<score-part id='P"+p+"'><part-name>"+names[p]+"</part-name><score-instrument id='I"+p+"'><instrument-name>"+names[p]+"</instrument-name></score-instrument><midi-instrument id='I"+p+"'><midi-program>"+(p==0?25:p==1?34:p==5?1:1)+"</midi-program>"+(p==5?"<midi-unpitched>39</midi-unpitched>":"")+"</midi-instrument></score-part>");
   string tuning=counts[p]>0?"<staff-details><staff-lines>"+counts[p]+"</staff-lines>"+String.Join("",Enumerable.Range(1,counts[p]).Select(n=>"<staff-tuning line='"+n+"'><tuning-step>"+(n%2==0?"E":"G")+"</tuning-step><tuning-octave>"+(p==1?1:4)+"</tuning-octave></staff-tuning>"))+"</staff-details>":"";
   var music=new StringBuilder("<attributes><divisions>12</divisions><time><beats>4</beats><beat-type>4</beat-type></time>"+tuning+"</attributes><direction><direction-type><words>Keep all supplied wording</words><other-direction>Special source direction</other-direction></direction-type></direction>");
   if(p==7)music.Append("<note><rest measure='yes'/><duration>48</duration><voice>1</voice></note>");
   else if(p==8){for(int n=0;n<32;n++)music.Append("<note>"+(n>0?"<chord/>":"")+"<pitch><step>C</step><octave>"+(n%6+1)+"</octave></pitch><duration>48</duration></note>");}
   else if(p==5)music.Append("<note><unpitched><display-step>C</display-step><display-octave>5</display-octave></unpitched><duration>48</duration><instrument id='I5'/></note>");
   else{
    music.Append("<note><pitch><step>C</step><octave>4</octave></pitch><duration>48</duration><voice>1</voice><staff>1</staff>"+(counts[p]>0?"<notations><technical><string>"+counts[p]+"</string><fret>3</fret><other-technical>Special written technique</other-technical></technical></notations>":"")+"</note>");
    if(p==3)music.Append("<backup><duration>48</duration></backup><note><pitch><step>E</step><octave>2</octave></pitch><duration>24</duration><voice>2</voice><staff>2</staff></note><note><rest/><duration>24</duration><voice>2</voice><staff>2</staff></note>");
   }
   parts.Append("<part id='P"+p+"'>"+(timewise?"":"<measure number='1'>")+music+(timewise?"":"</measure>")+"</part>");
  }
  string root=timewise?"score-timewise":"score-partwise";
  string path=Path.Combine(Output,timewise?"all-parts-timewise.musicxml":"all-parts.musicxml");
  File.WriteAllText(path,"<"+root+" version='4.0'><part-list>"+list+"</part-list>"+(timewise?"<measure number='1'>":"")+parts+(timewise?"</measure>":"")+"</"+root+">");return path;
 }
 static byte[] Render(BeatChart chart){var plan=GuitarPlayback.Plan(chart,null,chart.OpenMidiNotes,0,1,90,false);return MultiInstrumentPlayback.Render(plan,chart,CancellationToken.None);}
 static void CheckAlternateTabSetup()
 {
  const string standardTab = "<staff-details number='2'><staff-type>alternate</staff-type><staff-lines>6</staff-lines>";
  string[] steps = { "E", "A", "D", "G", "B", "E" };
  int[] octaves = { 2, 2, 3, 3, 3, 4 };
  string tuning = String.Concat(steps.Select((step, i) =>
      "<staff-tuning line='" + (i + 1) + "'><tuning-step>" + step + "</tuning-step><tuning-octave>" +
      octaves[i] + "</tuning-octave></staff-tuning>"));
  foreach (bool hasTuning in new[] { true, false })
  {
   string path = Path.Combine(Output, hasTuning ? "alternate-tab-setup.musicxml" : "alternate-tab-capo-only.musicxml");
   File.WriteAllText(path, "<score-partwise version='4.0'><identification><miscellaneous>" +
       "<miscellaneous-field name='SpeakTab reading notice'>The source prints capo 3.</miscellaneous-field>" +
       "</miscellaneous></identification><part-list><score-part id='P1'><part-name>Guitar</part-name>" +
       "</score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions>" +
       "<staves>2</staves><clef number='1'><sign>G</sign><line>2</line></clef>" +
       "<clef number='2'><sign>TAB</sign><line>5</line></clef>" +
       "<staff-details number='1'><staff-lines>5</staff-lines></staff-details>" + standardTab +
       (hasTuning ? tuning : "") + "<capo>3</capo></staff-details></attributes>" +
       "<note><pitch><step>G</step><octave>4</octave></pitch><duration>1</duration><staff>1</staff>" +
       "<notations><technical><string>1</string><fret>0</fret></technical></notations></note>" +
       "</measure></part></score-partwise>");
   var chart = LoadXml(path, 0);
   Check(chart.TuningIsSupplied == hasTuning && chart.SourceStringCount == 6,
       "Alternate TAB staff supplies its string count and only its written tuning");
   if (hasTuning)
    Check(chart.OpenMidiNotes.Take(6).SequenceEqual(new[] { 67, 62, 58, 53, 48, 43 }),
        "Alternate TAB staff tuning includes the capo in sounding open pitches");
   Check(chart.Beats.SelectMany(b => b.PlaybackNotes).Single().Midi == 67,
       "Capo leaves the supplied sounding note intact");
   CheckTuningReport(chart, path, "Capo at fret 3.", false);
  }
  string church = System.Environment.GetEnvironmentVariable("SPEAKTAB_CHURCH_INPUT");
  if (!String.IsNullOrEmpty(church))
  {
   var chart = LoadXml(church, 0);
   Check(chart.PlaybackMeasures.Count == 163 && chart.SourceStringCount == 6 && chart.TuningIsSupplied,
       "Church Street Blues opens all 163 measures with six supplied strings");
   CheckTuningReport(chart, church, "Capo at fret 3. Inferred by the repair.", true);
  }
 }
 static void CheckTuningReport(BeatChart chart, string path, string capo, bool inferred)
 {
  using (var reader = ReaderProbeSetup.Create())
  {
   Call(reader, "DisplayBeatChart", chart, path, false);
   string tuning = (string)Call(reader, "ImportedTuningDescription");
   Check(tuning.Contains(capo) && tuning.Contains("Inferred by the repair.") == inferred,
       "Tuning reports the encoded capo and preserves its provenance");
   if (chart.TuningIsSupplied)
    Check(tuning.Contains("Tuning before capo, strings 1 to 6: E4, B3, G3, D3, A2, E2."),
        "Tuning reads the six supplied open pitches before the capo");
   else
    Check(tuning.Contains("The score does not supply string tuning.") &&
        !tuning.Contains("Tuning before capo"), "A capo by itself does not establish tuning");
   string info = (string)Call(reader, "ScoreInformationDescription");
   Check(info.Split(new[] { capo }, StringSplitOptions.None).Length == 2,
       "Score information reports the capo once");
  }
 }
 static void CheckReader(BeatChart chart,string path,int minimum,string expected)
 {
  using(var reader=ReaderProbeSetup.Create()){
   Call(reader,"DisplayBeatChart",chart,path,false);
   string export=(string)Call(reader,"BuildExportText");
   Check(export.Contains(expected),"Readable export retains "+expected);
   var list=(StableScoreList)typeof(ReaderForm).GetField("eventList",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(reader);
   Check(list.Items.Count>=minimum,"Native reader has all required rows for "+Path.GetFileName(path));
   if(chart.SourceStringCount>0){string tuning=(string)Call(reader,"ImportedTuningDescription");Check(tuning.Contains("S")&&tuning.Contains(chart.SourceStringCount.ToString()),"Tuning describes actual source string count");}
  }
 }
 [STAThread]static int Main()
 {
  try{
   AppDomain.CurrentDomain.AssemblyResolve+=(sender,args)=>{var a=typeof(ReaderForm).Assembly;using(var stream=a.GetManifestResourceStream("Embedded."+new AssemblyName(args.Name).Name+".dll")){if(stream==null)return null;var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);}};
   Output=Path.Combine(System.Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??Path.GetTempPath(),"StructuredParts98");Directory.CreateDirectory(Output);
   CheckAlternateTabSetup();
   string gp=BuildGp();GuitarProSong song;string error;
   Check(GuitarProLoader.TryParse(gp,out song,out error)&&song.Tracks.Count==9,"Real GP file decodes all nine instrument parts");
   for(int p=1;p<=9;p++){
    var chart=LoadGp(gp,p);Check(chart.SelectedPartName==song.Tracks[p-1].Name,"Explicit GP part identity "+p);
    Check(chart.PlaybackMeasures.Count==2&&chart.Beats.Max(b=>b.Bar)==2,"Complete GP measures for part "+p);
    Check(chart.Beats.Sum(b=>b.PlaybackNotes.Count)==song.Tracks[p-1].Measures.Sum(m=>m.Beats.Sum(b=>b.Notes.Count)),"No decoded GP notes lost for part "+p);
    object[] workerArgs={gp,p,null,null};Check((bool)Worker("TryImport",workerArgs),"Isolated GP worker accepts part "+p);
    var roundtrip=(BeatChart)workerArgs[2];
    Check(roundtrip.SourceStringCount==chart.SourceStringCount&&roundtrip.PlaybackMeasures.Count==chart.PlaybackMeasures.Count&&roundtrip.SourceStaffClefs.Count==chart.SourceStaffClefs.Count&&roundtrip.AvailablePartNames.Count==9,"Worker preserves complete score metadata for part "+p);
    Check(roundtrip.Beats.SelectMany(b=>b.PlaybackNotes).Select(n=>n.SourceStaff+"/"+n.SourceVoice+"/"+n.Midi).SequenceEqual(chart.Beats.SelectMany(b=>b.PlaybackNotes).Select(n=>n.SourceStaff+"/"+n.SourceVoice+"/"+n.Midi)),"Worker preserves note, staff and voice identity for part "+p);
    if(p==6){Check(chart.Beats.SelectMany(b=>b.PlaybackNotes).Select(n=>n.SourceStaff).Distinct().Count()==2,"GP keyboard keeps both staves");Check(chart.Beats.SelectMany(b=>b.PlaybackNotes).Select(n=>n.SourceVoice).Distinct().Count()==2,"GP keyboard keeps both voices");}
    if(p==8)Check(chart.Beats.SelectMany(b=>b.PlaybackNotes).All(n=>n.IsPercussion&&n.UnpitchedName.Length>0),"GP percussion keeps hit identity");
    if(p==9)Check(chart.Beats.Any(b=>b.PlaybackRests.Count>0),"GP rest-only part remains readable");
    CheckReader(roundtrip,gp,1,"M1");
   }
   object[] inspectArgs={gp,null,null};Check((bool)Worker("TryInspect",inspectArgs),"GP part list is available");
   object choices=inspectArgs[1];using(var picker=(Form)Activator.CreateInstance(typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.TrackChoiceForm"),BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,new object[]{choices,""},null)){
    var list=(ListBox)picker.GetType().GetField("partList",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(picker);Check(list.Items.Count==9,"Ctrl+T offers every GP instrument, including rests");}
   foreach(bool timewise in new[]{false,true}){
    string xml=BuildXml(timewise);string[] names;Check(MusicXmlLoader.TryInspect(xml,out names,out error)&&names.Length==9,"MusicXML lists all nine parts "+timewise);
    for(int p=0;p<9;p++){
     var chart=LoadXml(xml,p);Check(chart.SelectedPartName==names[p],"MusicXML explicit part identity "+p);
     Check(chart.Beats.Any(b=>b.Detail.Contains("Special source direction")),"Unmapped source direction stays readable");
     if(p<3){Check(chart.SourceStringCount==new[]{4,5,7}[p],"MusicXML actual string count "+p);Check(chart.Beats.Any(b=>b.Frets.Length>=chart.SourceStringCount&&b.Frets[chart.SourceStringCount-1]==3),"Highest numbered supplied string is retained");}
     if(p==3)Check(chart.Beats.SelectMany(b=>b.PlaybackNotes).Select(n=>n.SourceStaff).Distinct().Count()==2&&chart.Beats.Any(b=>b.PlaybackRests.Any(r=>r.SourceStaff=="2")),"MusicXML staff voices and independent rests retained");
     if(p==8)Check(chart.Beats.Sum(b=>b.PlaybackNotes.Count)==32&&chart.Beats[0].Detail.Split(new[]{"measured length:"},StringSplitOptions.None).Length==33,"Dense 32-note chord is fully readable without a display cap");
     CheckReader(chart,xml,1,"M1");
    }
   }
   var uke=LoadXml(BuildXml(false),0);uke.Beats[0].PlaybackNotes[0].Midi=69;uke.Beats[0].PlaybackNotes[0].Duration=.25;uke.PlaybackEndQuarter=.25;
   Check(PlaybackSoundSettings.Instrument(uke)=="Ukulele","Automatic fretted reading routes to ukulele rather than acoustic-guitar recordings");
   string sound;Check(MultiInstrumentPlayback.TryGetSoundName(uke,out sound)&&sound.StartsWith("Ukulele")&&!sound.Contains("approximation"),"Ukulele uses dedicated named preset");
   var ukeWave=Render(uke);Check(ukeWave.Skip(44).Any(b=>b!=0),"Dedicated ukulele renders non-silent audio");File.WriteAllBytes(Path.Combine(Output,"Ukulele.wav"),ukeWave);
   uke.SourceInstrumentName="Nylon guitar";foreach(var n in uke.Beats.SelectMany(b=>b.PlaybackNotes))n.SourceInstrumentName="Nylon guitar";
   var guitarWave=Render(uke);Check(!ukeWave.SequenceEqual(guitarWave),"Dedicated ukulele audio differs from nylon guitar approximation");
   string actual=System.Environment.GetEnvironmentVariable("SPEAKTAB_BASS_FIXTURE");if(!String.IsNullOrEmpty(actual)){
    var original=LoadGp(actual,1);Check(original.PlaybackMeasures.Count==70&&original.Beats.Max(b=>b.Bar)==70,"Original Moonlight Sonata reaches all 70 measures");
    Check(original.Beats.Sum(b=>b.PlaybackNotes.Count)==1568,"Original Moonlight Sonata retains all 1568 supplied note entries");
    Check(original.SourceStringCount==4&&original.OpenMidiNotes.SequenceEqual(new[]{43,38,33,28}),"Original bass tuning stays G2 D2 A1 E1");
    object[] actualArgs={actual,1,null,null};Check((bool)Worker("TryImport",actualArgs),"Original bass file passes actual isolated import");
    CheckReader((BeatChart)actualArgs[2],actual,70,"M70");
    File.WriteAllText(Path.Combine(Output,"Original-summary.txt"),"70 measures; "+original.Beats.Count+" events; "+original.Beats.Sum(b=>b.PlaybackNotes.Count)+" note entries; all retained.");
   }
   Console.WriteLine("COMPLETED "+Checks+" assertions. Physical speakers and assistive hardware were not tested.");return 0;
  }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}
 }
}
