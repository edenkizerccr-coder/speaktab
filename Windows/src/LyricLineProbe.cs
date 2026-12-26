using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class LyricLineProbe{
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static void StructuredLyrics(){
  string lyric=String.Join(" ",Enumerable.Range(1,25).Select(n=>"word"+n));
  string folder=Path.Combine(Path.GetTempPath(),"GuitarReader-StructuredLyrics-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
  try{
   string musicXml="<score-partwise version='4.0'><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes><note><pitch><step>E</step><octave>4</octave></pitch><duration>1</duration><type>quarter</type><lyric><text>"+lyric+"</text></lyric></note></measure></part></score-partwise>";
   string xmlPath=Path.Combine(folder,"original-long-lyric.musicxml");File.WriteAllText(xmlPath,musicXml);
   BeatChart chart;string error;Check(MusicXmlLoader.TryImport(xmlPath,out chart,out error),"Long MusicXML lyric fixture imports: "+error);
   Check(chart.Beats.Any(b=>b.LyricCue==lyric),"MusicXML preserves every word beyond 80 characters");
   Check(chart.SourceText.Contains(lyric),"MusicXML saved source preserves the complete long lyric");
   SheetScore ordinary=SheetScore.Read(xmlPath);Check(!ordinary.HasOctaveShiftedClef&&ordinary.RecognitionClefWarning.Length==0,"Ordinary treble score receives no octave warning");
   string shiftedPath=Path.Combine(folder,"explicit-octave-clef.musicxml");File.WriteAllText(shiftedPath,musicXml.Replace("</time>","</time><clef><sign>G</sign><line>2</line><clef-octave-change>1</clef-octave-change></clef>"));
   SheetScore shifted=SheetScore.Read(shiftedPath);Check(shifted.HasOctaveShiftedClef&&shifted.RecognitionClefWarning.Contains("may be an octave wrong"),"Recognized octave clef can be called out for pitch review");
   Check(shifted.Notes[0].Description==ordinary.Notes[0].Description,"Clef review does not rewrite a legitimate score's pitch");
   string printedScore=musicXml.Replace("<lyric><text>"+lyric+"</text></lyric>",
    "<notations><technical><hammer-on type='start'>H</hammer-on><pull-off type='stop'>P</pull-off><bend><bend-alter>1</bend-alter></bend></technical><slide type='start'/><articulations><staccato/></articulations></notations>"+
    "<lyric number='1'><syllabic>begin</syllabic><text>first line</text></lyric><lyric number='2'><text>second line</text></lyric>");
   string printedPath=Path.Combine(folder,"printed-lyrics-and-marks.musicxml");File.WriteAllText(printedPath,printedScore);
   SheetScore printed=SheetScore.Read(printedPath);string printedRow=printed.Notes[0].ToString(), printedDetail=printed.Notes[0].Context;
   Check(printedRow.Contains("quarter note")&&printedRow.Contains("hammer-on start H")&&printedRow.Contains("pull-off stop P")&&printedRow.Contains("bend 1 semitones")&&printedRow.Contains("slide start")&&printedRow.Contains("staccato"),"Printed-score row exposes written duration and actual playing marks");
   Check(printedRow.Contains("first line")&&printedRow.Contains("second line")&&printedDetail.Contains("Verse 1: first line")&&printedDetail.Contains("Verse 2: second line"),"Printed-score row and details preserve every written lyric verse");
   string noLyricPath=Path.Combine(folder,"printed-without-lyrics.musicxml");File.WriteAllText(noLyricPath,musicXml.Replace("<lyric><text>"+lyric+"</text></lyric>",""));
   SheetScore noLyric=SheetScore.Read(noLyricPath);Check(!noLyric.Notes[0].Description.Contains("lyric")&&!noLyric.Notes[0].Context.Contains("Printed lyrics:"),"Printed-score reader does not invent missing lyrics");
   string begin="<museScore version='4.0'><Score><Division>480</Division><Part><Staff id='1'/><trackName>Guitar</trackName><Instrument><longName>Guitar</longName><instrumentId>guitar</instrumentId></Instrument></Part><Staff id='1'><Measure><voice><Chord><durationType>quarter</durationType>";
   string end="<Note><pitch>64</pitch><tpc>18</tpc><string>0</string><fret>0</fret></Note></Chord></voice></Measure></Staff></Score></museScore>";
   foreach(bool noteLevel in new[]{false,true}){
    string lyrics="<Lyrics><text>"+lyric+"</text></Lyrics>";
    string score=noteLevel ? begin+end.Replace("<Note>","<Note>"+lyrics) : begin+lyrics+end;
    string path=Path.Combine(folder,noteLevel?"original-note-lyric.mscx":"original-chord-lyric.mscx");File.WriteAllText(path,score);
    Check(MuseScoreLoader.TryImport(path,out chart,out error),"Long MuseScore "+(noteLevel?"note":"chord")+" lyric fixture imports: "+error);
    Check(chart.Beats.Any(b=>b.LyricCue==lyric),"MuseScore "+(noteLevel?"note":"chord")+" lyric preserves every word beyond 80 characters");
    Check(chart.SourceText.Contains(lyric),"MuseScore saved source preserves the complete long lyric");
    if(!noteLevel)using(var reader=ReaderProbeSetup.Create()){
     reader.OpenPath(path);var flags=BindingFlags.NonPublic|BindingFlags.Instance;
     string description=(string)typeof(ReaderForm).GetMethod("BuildDescriptionText",flags).Invoke(reader,null);
     Check(description.Contains(lyric),"MuseScore full lyric reaches the reading export");
    }
   }
   string lyricNotes="<note><pitch><step>E</step><octave>4</octave></pitch><duration>1</duration><lyric><text>Sing</text></lyric></note>"+
    "<harmony><root><root-step>G</root-step></root><kind>major</kind></harmony>"+
    "<note><pitch><step>F</step><octave>4</octave></pitch><duration>1</duration><lyric><text>these</text></lyric><lyric><text>Second verse</text></lyric></note>"+
    "<note><pitch><step>G</step><octave>4</octave></pitch><duration>2</duration><lyric><text>words</text></lyric></note>";
   string lyricScore="<score-partwise version='4.0'><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes><harmony><root><root-step>C</root-step></root><kind>major</kind></harmony>"+lyricNotes+"</measure></part></score-partwise>";
   string alignedXml=Path.Combine(folder,"aligned-lyrics.musicxml");File.WriteAllText(alignedXml,lyricScore);
   Check(MusicXmlLoader.TryImport(alignedXml,out chart,out error),"Multi-syllable MusicXML fixture imports: "+error);
   Check(chart.Beats.Count==3&&chart.Beats[0].LyricCue=="Sing"&&chart.Beats[1].ChordName=="G"&&chart.Beats[1].LyricCue=="these"&&chart.Beats[2].LyricCue=="words","MusicXML keeps consecutive syllables aligned with their written chord changes");
   Check(chart.Beats[1].LyricText.Contains("Second verse")&&chart.SourceText.Contains("Sing")&&chart.SourceText.Contains("these")&&chart.SourceText.Contains("Second verse")&&chart.SourceText.Contains("words"),"MusicXML keeps every supplied verse in saved source text");
   Check(chart.Beats[2].ChordName=="G"&&chart.Beats[2].SpokenText.Contains("G4")&&
    !chart.Beats[2].SpokenText.Contains("Hold G"),
    "MusicXML retains inherited harmony without an invented chord hold");
   using(var reader=ReaderProbeSetup.Create()){reader.OpenPath(alignedXml);var flags=BindingFlags.NonPublic|BindingFlags.Instance;string row=(string)typeof(ReaderForm).GetMethod("ShortPositionForDisplay",flags).Invoke(reader,new object[]{1});string saved=(string)typeof(ReaderForm).GetMethod("BuildDescriptionText",flags).Invoke(reader,null);Check(row.Contains("these")&&row.Contains("Second verse")&&saved.Contains("Second verse"),"MusicXML chord-change row and saved reading expose complete aligned lyrics");}
   string mscxAligned="<museScore version='4.0'><Score><Division>480</Division><Part><Staff id='1'/><trackName>Guitar</trackName><Instrument><longName>Guitar</longName><instrumentId>guitar</instrumentId></Instrument></Part><Staff id='1'><Measure><voice>"+
    "<Harmony><text>C</text></Harmony><Chord><durationType>quarter</durationType><Lyrics><text>Sing</text></Lyrics><Note><pitch>64</pitch></Note></Chord>"+
    "<Harmony><text>G</text></Harmony><Chord><durationType>quarter</durationType><Lyrics><text>these</text></Lyrics><Lyrics><text>Second verse</text></Lyrics><Note><pitch>65</pitch></Note></Chord>"+
    "<Chord><durationType>half</durationType><Lyrics><text>words</text></Lyrics><Note><pitch>67</pitch></Note></Chord>"+
    "</voice></Measure></Staff></Score></museScore>";
   string alignedMscx=Path.Combine(folder,"aligned-lyrics.mscx");File.WriteAllText(alignedMscx,mscxAligned);
   Check(MuseScoreLoader.TryImport(alignedMscx,out chart,out error),"Multi-syllable MuseScore fixture imports: "+error);
   Check(chart.Beats.Count==3&&chart.Beats[0].LyricCue=="Sing"&&chart.Beats[1].ChordName=="G"&&chart.Beats[1].LyricCue=="these"&&chart.Beats[2].LyricCue=="words","MuseScore keeps consecutive syllables aligned with written chord changes");
   Check(chart.Beats[1].LyricText.Contains("Second verse")&&chart.SourceText.Contains("Sing")&&chart.SourceText.Contains("these")&&chart.SourceText.Contains("Second verse")&&chart.SourceText.Contains("words"),"MuseScore keeps every supplied verse in saved source text");
   Check(chart.Beats[2].ChordName=="G"&&chart.Beats[2].SpokenText.Contains("G4")&&
    !chart.Beats[2].SpokenText.Contains("Hold G"),
    "MuseScore retains inherited harmony without an invented chord hold");
  }finally{Directory.Delete(folder,true);}
 }
 [STAThread]static int Main(){try{AppDomain.CurrentDomain.AssemblyResolve+=delegate(object s,ResolveEventArgs e){using(var st=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(e.Name).Name+".dll")){if(st==null)return null;var b=new byte[st.Length];st.Read(b,0,b.Length);return Assembly.Load(b);}};
 string root=TestPaths.Fixtures+Path.DirectorySeparatorChar;
 foreach(string name in new[]{"lyrics-aligned.txt","lyrics-blank-gaps.txt"}){
  string path=root+name,text=File.ReadAllText(path);BeatChart chart;string reason;Check(ChordFileLoader.TryParse(text,out chart,out reason),"Real local song parses: "+name);
  var longLines=text.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(x=>x.Trim()).Where(x=>x.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries).Length>=6&&!x.Contains("Chords Info")&&!x.StartsWith("Title:")&&!x.StartsWith("ABCDEFGHIJKLMNOPQRSTUVWXYZ")&&!x.Contains("http")&&!x.StartsWith("Help us")).ToArray();
  foreach(string line in longLines)Check(chart.Beats.Any(b=>(b.LyricText??"").Contains(line)),"Complete source lyric line retained: " + line);
  Check(chart.SourceText==text,"Complete original text preserved");
   using(var review=new ReadingReviewForm(path,chart,0,"")){string prompt=review.BuildGuidePrompt("Read the lyrics without abbreviating",false);Check(prompt.Contains(chart.SourceText),"AI receives complete imported lyrics");Check(!prompt.Contains("lyrics were not supplied"),"AI is not falsely told lyrics are absent");Check(prompt.Contains(PdfRepairFidelity.SourceNotationInstructions),"Written ChatGPT questions retain the shared source-notation instructions");}
  Check(chart.Beats.Where(b=>b.Beat==2).Any(b=>!String.IsNullOrWhiteSpace(b.LyricText)),"Hold positions retain full lyric context");var flags=BindingFlags.NonPublic|BindingFlags.Instance;
  using(var r=ReaderProbeSetup.Create()){r.OpenPath(path);var actual=(BeatChart)typeof(ReaderForm).GetField("beatChart",flags).GetValue(r);var display=typeof(ReaderForm).GetMethod("ShortPositionForDisplay",flags);var detail=typeof(ReaderForm).GetMethod("BeatDetailForDisplay",BindingFlags.NonPublic|BindingFlags.Static);string saved=(string)typeof(ReaderForm).GetMethod("BuildDescriptionText",flags).Invoke(r,null);
   string report=SavedReadingStore.Report(saved);
   SavedReadingData reopened=SavedReadingStore.Decode(saved);
   Check(reopened.SourceText.Replace("\r","")==actual.SourceText.Replace("\r","") &&
       reopened.Chart.SourceText.Replace("\r","")==actual.SourceText.Replace("\r",""),
       "Every authored source line survives saving and reopening");
   var shown=(System.Collections.Generic.List<int>)typeof(ReaderForm).GetField("visiblePositionIndexes",flags).GetValue(r);
   Check(!shown.Any(i=>actual.Beats[i].Beat>1 && String.IsNullOrWhiteSpace(actual.Beats[i].LyricCue)),
       "Inferred counting beats without printed words or changes do not become native rows");
   var cueLines=report.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)
       .Where(line=>line.Contains("Lyrics: ")).Select(line=>line.Substring(line.IndexOf("Lyrics: ")+8));
   Check(cueLines.SequenceEqual(actual.Beats.Where(b=>!String.IsNullOrWhiteSpace(b.LyricCue))
       .Select(b=>b.LyricCue.Trim())), "The readable report gives every supplied position cue once and in order");
   foreach(var pair in actual.Beats.Select((b,i)=>new{b,i}).Where(x=>!String.IsNullOrWhiteSpace(x.b.LyricText))){
    string row=(string)display.Invoke(r,new object[]{pair.i});
    if(!String.IsNullOrWhiteSpace(pair.b.LyricCue))
     Check(row.Contains(pair.b.LyricCue.Replace("\r\n"," / ")),"The words at this printed chord position reach the navigation row");
    else Check(!row.Contains(pair.b.LyricText),"An inferred hold does not repeat the full source line");
    Check(((string)detail.Invoke(null,new object[]{pair.b})).Contains(pair.b.LyricText),"Explicit details keep every original lyric line");
   }
  }
 }
 string sample="Test\r\n[Verse]\r\nC              G\r\n\r\nHere are complete words beyond the chord column\r\nAnd this line continues without another chord row\r\n";BeatChart c;string error;Check(ChordFileLoader.TryParse(sample,out c,out error),"Blank-gap chord chart parsed");Check(c.Beats.Any(b=>(b.LyricText??"").Contains("continues without another chord row")),"Unchorded lyric continuation retained");Check(c.Beats.Any(b=>!String.IsNullOrWhiteSpace(b.LyricCue)),"Blank line does not suppress chord-word cue");
 sample="Original mixed practice\ne|--0--1--|\nB|--1--1--|\nG|--0--2--|\nD|--2--3--|\nA|--3-----|\nE|--------|\nVerse:\nC               G\nKeep every word of this original practice sentence\n";string normalized;Check(WebTabClipboard.TryNormalizeCopiedText(sample,null,out normalized,out error)&&normalized.Contains("Keep every word of this original practice sentence"),"Mixed tab and one lyric row keeps complete lyric text");
 using(var review=new ReadingReviewForm(null,(BeatChart)null,-1,null)){
  review.SourceTextForQuestions="First supplied line.\r\nSecond supplied line.";
  string prompt=review.BuildGuidePrompt("Suggest chords for these lyrics",true);
  Check(prompt.Contains(review.SourceTextForQuestions)&&prompt.Contains("not verified musical bars, beat timing")&&prompt.Contains("suggested chords")&&!prompt.Contains("no verified chords, notes, beats, or measures"),"Text-only ChatGPT question receives the exact supplied lyrics with separate chord suggestions");
  review.SourceTextForQuestions="1 4 5 (A complete lyric line supplied with number chords)";
  prompt=review.BuildGuidePrompt("Read the supplied numbers and words",false);
  Check(prompt.Contains(review.SourceTextForQuestions)&&prompt.Contains("printed Nashville number chords")&&prompt.Contains("printed chord degrees")&&prompt.Contains("do not invent a musical measure"),"Text-only number chart preserves printed chords and lyrics without inventing timing");
  review.SourceTextForQuestions=new string('A',20000)+"PRIVATE TAIL";
  prompt=review.BuildGuidePrompt("Read all words",false);
  Check(!prompt.Contains("PRIVATE TAIL")&&prompt.Contains("cut off for this question"),"Text-only question context is capped and reports truncation");
 }
 StructuredLyrics();
 Console.WriteLine("All full-line lyric checks passed.");return 0;
 }catch(Exception e){Console.WriteLine("FAIL: "+e.GetBaseException().Message);return 1;}}
}
