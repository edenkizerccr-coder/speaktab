using System;using System.Linq;using System.Text;using System.Globalization;
namespace AccessibleGuitarTabReader{
public sealed class SourceStaffClef{public string Staff,Sign,Line;public int Measure;public double Quarter=-1;}
public sealed class ScoreRest{public double Duration;public string SourceStaff,SourceVoice,WrittenDurationName;public int TupletActual,TupletNormal;
 [System.Xml.Serialization.XmlIgnore] public bool LegacyTupletSerialization;
 public bool ShouldSerializeTupletActual(){return !LegacyTupletSerialization||TupletActual!=0;}
 public bool ShouldSerializeTupletNormal(){return !LegacyTupletSerialization||TupletNormal!=0;}
}
public sealed class TupletGroupTracker{
 private sealed class Group{public int Actual,Normal,Remaining;}
 private readonly System.Collections.Generic.Dictionary<string,Group> groups=new System.Collections.Generic.Dictionary<string,Group>();
 public bool Start(string lane,int actual,int normal,bool chord=false,bool explicitStart=false,bool explicitStop=false){
  lane=lane??String.Empty;
  if(actual<=0||normal<=0||actual==normal){if(!chord)groups.Remove(lane);return false;}
  Group group;bool known=groups.TryGetValue(lane,out group);
  bool first=explicitStart||!known||group.Actual!=actual||group.Normal!=normal||group.Remaining<=0;
  if(first)group=new Group{Actual=actual,Normal=normal,Remaining=actual};
  if(!chord)group.Remaining--;
  if(explicitStop)group.Remaining=0;
  groups[lane]=group;
  return first&&!chord;
 }
}
public static class StaffNotation{
// Older saved readings and MIDI data can lack a trustworthy written value.
// Keep their numeric length instead of guessing a note type from playback time.
public static string NumericDuration(double quarterNotes){
 return "measured length: "+quarterNotes.ToString("0.######",CultureInfo.InvariantCulture)+
  (Math.Abs(quarterNotes-1)<.000001?" quarter-note beat":" quarter-note beats");
}
public static string WrittenDurationName(string sourceType,int dots,int actual,int normal,bool rest=false,bool announceTuplet=true){
 string type=(sourceType??"").Trim().ToLowerInvariant().Replace("-","").Replace(" ","");
 string value;
 switch(type){
  case "quadruplewhole":case "long":value="quadruple whole";break;
  case "doublewhole":case "breve":value="double whole";break;
  case "whole":value="whole";break;
  case "half":value="half";break;
  case "quarter":value="quarter";break;
  case "eighth":value="eighth";break;
  case "sixteenth":case "16th":value="16th";break;
  case "thirtysecond":case "32nd":value="32nd";break;
  case "sixtyfourth":case "64th":value="64th";break;
  case "onehundredtwentyeighth":case "128th":value="128th";break;
  case "twohundredfiftysixth":case "256th":value="256th";break;
  default:return String.Empty;
 }
 string prefix=dots==1?"dotted ":dots==2?"double-dotted ":dots==3?"triple-dotted ":"";
 string result=prefix+value+(rest?" rest":" note");
 if(dots>3)result+=" with "+dots+" dots";
  // Routine reading names the written value. The ratio remains in the
  // structured event and is reported by full Beat attributes.
 return result;
}
public static string WrittenDuration(PlaybackNote note){
 return note==null?"duration not supplied":note.IsGrace?"grace note":!String.IsNullOrWhiteSpace(note.WrittenDurationName)?note.WrittenDurationName:NumericDuration(note.Duration);
}
public static string WrittenDuration(ScoreRest rest){
 if(rest==null)return "duration not supplied";
 string name=!String.IsNullOrWhiteSpace(rest.WrittenDurationName)?rest.WrittenDurationName:NumericDuration(rest.Duration);
 return name.StartsWith("measured length:",StringComparison.OrdinalIgnoreCase)?"rest, "+name:name;
}
// Display-layer Chinese for written durations. The stored English value is
// never changed: loaders, saved readings and the Italian readout all parse
// the English form, so translate only the string handed to the reader.
public static string ChineseDuration(string english){
 if(String.IsNullOrWhiteSpace(english))return english;
 string text=english.Trim();
 if(String.Equals(text,"grace note",StringComparison.OrdinalIgnoreCase))return "装饰音";
 if(String.Equals(text,"duration not supplied",StringComparison.OrdinalIgnoreCase))return "未提供时值";
 var measured=System.Text.RegularExpressions.Regex.Match(text,@"^(?:rest, )?measured length:\s*(?<n>\d+(?:\.\d+)?)\s*quarter-note beats?$",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 if(measured.Success)return (text.StartsWith("rest,",StringComparison.OrdinalIgnoreCase)?"休止，":"")+"实测长度："+measured.Groups["n"].Value+"拍";
 return ChineseDurationPhrase(text);
}
public static string ChineseKeySignatureText(string source){
 string raw=(source??"").Trim();
 if(raw.Length==0)return "未注明";
 if(String.Equals(raw,"no sharps or flats",StringComparison.OrdinalIgnoreCase))return "无升降号";
 var match=System.Text.RegularExpressions.Regex.Match(raw,@"^(?<step>[A-Ga-g])(?<acc> flat| sharp|b|#|♭|♯)? (?<mode>major|minor)$",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 if(!match.Success)return raw;
 string pitch=match.Groups["step"].Value.ToUpperInvariant();
 string acc=match.Groups["acc"].Value.Trim().ToLowerInvariant();
 if(acc=="flat"||acc=="b"||acc=="♭")pitch+="b";
 else if(acc=="sharp"||acc=="#"||acc=="♯")pitch+="#";
 bool minor=match.Groups["mode"].Value.Equals("minor",StringComparison.OrdinalIgnoreCase);
 return pitch+(minor?"小调":"大调");
}
public static string ChineseDurationPhrase(string text){
 if(String.IsNullOrWhiteSpace(text))return text;
 string result=text;
 result=System.Text.RegularExpressions.Regex.Replace(result,@"measured length:\s*(?<n>\d+(?:\.\d+)?)\s*quarter-note beats?",m=>"实测长度："+m.Groups["n"].Value+"拍",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 result=System.Text.RegularExpressions.Regex.Replace(result,@"(?<n>\d+(?:\.\d+)?)\s*quarter-note beats?",m=>m.Groups["n"].Value+"拍",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 result=System.Text.RegularExpressions.Regex.Replace(result,@"\bgrace note\b","装饰音",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 result=System.Text.RegularExpressions.Regex.Replace(result,@"\bwith (?<n>\d+) dots?\b",m=>"带"+m.Groups["n"].Value+"个附点",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 result=System.Text.RegularExpressions.Regex.Replace(result,@"\btuplet (?<a>\d+):(?<b>\d+)",m=>"连音组"+m.Groups["a"].Value+":"+m.Groups["b"].Value,System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 result=System.Text.RegularExpressions.Regex.Replace(result,@"in a (?<a>\d+)-to-(?<b>\d+) tuplet",m=>m.Groups["a"].Value+"比"+m.Groups["b"].Value+"连音组",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 result=System.Text.RegularExpressions.Regex.Replace(result,
  @"\b(?:(?<d>triple[ -]dotted|double[ -]dotted|dotted)\s+)?(?<v>quadruple whole|double whole|breve|whole|half|quarter|eighth|sixteenth|16th|thirtysecond|thirty second|32nd|sixtyfourth|sixty fourth|64th|128th|256th)(?:\s+(?<k>note|rest))?",
  m=>{
   string v=m.Groups["v"].Value.ToLowerInvariant().Replace(" ","").Replace("-","");
   string name;
   switch(v){
    case "quadruplewhole":name="四倍全";break;
    case "doublewhole":case "breve":name="倍全";break;
    case "whole":name="全";break;
    case "half":name="二分";break;
    case "quarter":name="四分";break;
    case "eighth":name="八分";break;
    case "sixteenth":case "16th":name="十六分";break;
    case "thirtysecond":case "32nd":name="三十二分";break;
    case "sixtyfourth":case "64th":name="六十四分";break;
    case "128th":name="一百二十八分";break;
    case "256th":name="二百五十六分";break;
    default:return m.Value;
   }
   string dots=m.Groups["d"].Value.ToLowerInvariant();
   string dotText=dots.StartsWith("triple")?"三重附点":dots.StartsWith("double")?"二重附点":dots.Length>0?"附点":"";
   return dotText+name+(m.Groups["k"].Value.Equals("rest",StringComparison.OrdinalIgnoreCase)?"休止符":"音符");
  },System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 return result;
}
// Display-layer Chinese for generated staff/voice labels ("Staff 1, voice 2: ",
// "Staff 1: ", "Voice 2: ", "Treble staff 1", "Bass staff 1 (clef G, line 2)").
// The stored English label is never changed; translate only the displayed copy.
public static string ChineseLabel(string englishLabel){
 if(String.IsNullOrWhiteSpace(englishLabel))return englishLabel;
 string text=englishLabel;
 var clef=System.Text.RegularExpressions.Regex.Match(text,@"^(?<head>(?:Treble|Bass) staff|Staff) (?<s>\d+)(?:, voice (?<v>\d+))?(?<c> \(clef (?<sign>[A-G]), line (?<line>\d+)\))?(?<colon>: )?");
 if(clef.Success){
  string staff=clef.Groups["head"].Value=="Treble staff"?"高音谱表"+clef.Groups["s"].Value:clef.Groups["head"].Value=="Bass staff"?"低音谱表"+clef.Groups["s"].Value:"第"+clef.Groups["s"].Value+"谱表";
  if(!String.IsNullOrEmpty(clef.Groups["v"].Value))staff+="，第"+clef.Groups["v"].Value+"声部";
  if(clef.Groups["c"].Success)staff+="（谱号"+clef.Groups["sign"].Value+"，第"+clef.Groups["line"].Value+"线）";
  return staff+(clef.Groups["colon"].Success?"：":String.Empty)+text.Substring(clef.Length);
 }
 var voice=System.Text.RegularExpressions.Regex.Match(text,@"^Voice (?<v>\d+): ");
 if(voice.Success)return "第"+voice.Groups["v"].Value+"声部："+text.Substring(voice.Length);
 if(text=="Staff")return "谱表";
 if(text.StartsWith("Staff: ",StringComparison.Ordinal))return "谱表："+text.Substring(7);
 return text;
}
private static string ReadableWrittenPitch(string name){
 if(String.IsNullOrWhiteSpace(name))return name;
 var match=System.Text.RegularExpressions.Regex.Match(name.Trim(),@"^([A-Ga-g])(bb|##|b|#)?(-?\d+)$");
 if(!match.Success)return name;
 string accidental=match.Groups[2].Value;
 string spoken=accidental=="bb"?" double flat":accidental=="##"?" double sharp":accidental=="b"?" flat":accidental=="#"?" sharp":"";
 return match.Groups[1].Value.ToUpperInvariant()+spoken+match.Groups[3].Value;
}
public static string WrittenPitch(PlaybackNote note,bool includeSounding=false){
 if(note==null)return "pitch not supplied";
 // GM percussion keys identify instruments, not pitched staff notes.
 if(note.IsPercussion)return String.IsNullOrWhiteSpace(note.UnpitchedName)?"Unpitched percussion":note.UnpitchedName.Trim();
 string written=!String.IsNullOrWhiteSpace(note.WrittenPitchName)?ReadableWrittenPitch(note.WrittenPitchName):
  MusicReadingHelp.Note(note.WrittenMidi>=0?note.WrittenMidi:note.Midi);
 return includeSounding&&note.WrittenMidi>=0&&note.WrittenMidi!=note.Midi
  ?written+" (sounds "+MusicReadingHelp.Note(note.Midi)+")":written;
}
// Per-reading classification; staff count and file extension never imply piano.
public static string Instrument(BeatChart chart){
 if(chart==null)return "Guitar tablature";
 if(GuitarProLoader.IsVocalChart(chart))return "Voice";
 if(chart.Beats.Any(b=>b.Frets!=null&&b.Frets.Any(f=>f>=0))||chart.Beats.Any(b=>b.PlaybackNotes.Any(n=>n.StringIndex>=0)))return "Guitar";
 string supplied=String.IsNullOrWhiteSpace(chart.SourceInstrumentName)?chart.SelectedPartName:chart.SourceInstrumentName;
 string identity=(supplied??"").ToLowerInvariant();
 if(identity.Contains("guitar")||identity.Contains("gtr")||identity.Contains("[tab]"))return "Guitar";
 if(identity.Contains("piano")||identity.Contains("keyboard"))return "Piano/keyboard";
 if(identity.Contains("voice")||identity.Contains("vocal")||identity.Contains("singstimme")||identity.Contains("singer"))return "Voice";
 if(String.IsNullOrWhiteSpace(supplied)||System.Text.RegularExpressions.Regex.IsMatch(supplied.Trim(),@"^(?:part|staff|instrument)\s*\d+$",System.Text.RegularExpressions.RegexOptions.IgnoreCase))return "Instrument unspecified";
 return supplied.Trim();
}
public static bool HasSuppliedFrets(BeatChart chart){return chart!=null&&!GuitarProLoader.IsVocalChart(chart)&&chart.Beats.Any(b=>(b.Frets!=null&&b.Frets.Any(f=>f>=0))||b.PlaybackNotes.Any(n=>n.StringIndex>=0));}
public static string DisplayInstrument(BeatChart chart){
 if(chart==null)return "Text tablature";
 string supplied=String.IsNullOrWhiteSpace(chart.SourceInstrumentName)?chart.SelectedPartName:chart.SourceInstrumentName;
 string identity=(supplied??"").ToLowerInvariant();
 if(identity.Contains("ukulele")||identity.Contains("mandolin")||identity.Contains("banjo")||identity.Contains("bass"))return supplied.Trim();
 if(chart.SourceStringCount>0&&chart.SourceStringCount!=6&&Instrument(chart)=="Guitar")return !String.IsNullOrWhiteSpace(supplied)?supplied.Trim():"Fretted instrument";
 return Instrument(chart);
}
 public static bool IsNonFrettedInstrumentName(string name){
  return System.Text.RegularExpressions.Regex.IsMatch(name??String.Empty,
   @"\b(?:piano|keyboards?|organ|synth|voice|vocals?|singer|choir|violin|viola|cello|double bass|contrabass|bass clarinet|bass flute|bass trombone|bass saxophone|bassoon|flute|trumpet|trombone|clarinet|saxophone|drums?|percussion|timpani|harp)\b",
   System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 }
 public static bool IsFrettedInstrumentName(string name){
  return !IsNonFrettedInstrumentName(name) &&
   System.Text.RegularExpressions.Regex.IsMatch(name??String.Empty,
    @"\b(?:guitar|gtr|bass|ukulele|mandolin|banjo|lute|bouzouki|fretted)\b",
    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 }
public static string NumericBeatLabel(string label){
 return System.Text.RegularExpressions.Regex.Replace(label??"",@"\bbeat\s+(?<n>\d+(?:\.\d+)?)(?:\s+(?<part>and|e|a))?\b",m=>{
  double value=Double.Parse(m.Groups["n"].Value,CultureInfo.InvariantCulture);
  string part=m.Groups["part"].Value.ToLowerInvariant();
  value+=part=="e"?0.25:part=="and"?0.5:part=="a"?0.75:0;
  return "beat "+value.ToString("0.###",CultureInfo.InvariantCulture);
 },System.Text.RegularExpressions.RegexOptions.IgnoreCase);
}
// Display-layer Chinese beat label ("第1.5拍") for an English timing
// label; the stored English label is never changed.
public static string ChineseBeatLabel(string label){
 return ChineseNarrationText.BeatLabel(label);
}
public static string Label(string staff,string voice){
 if(String.IsNullOrWhiteSpace(staff))return String.IsNullOrWhiteSpace(voice)?"":"Voice "+voice+": ";
 return "Staff "+staff+(String.IsNullOrWhiteSpace(voice)?"":", voice "+voice)+": ";
}
// Display labels use the clef at this measure; source identities remain unchanged.
public static string StaffName(BeatChart chart,int measure,string staff){
 return StaffName(chart,measure,staff,Double.PositiveInfinity);
}
public static string StaffName(BeatChart chart,int measure,string staff,double quarter){
 if(String.IsNullOrWhiteSpace(staff))return "Staff";
 string name="Staff "+staff;
 if(chart==null||Instrument(chart)!="Piano/keyboard")return name;
 var clef=chart.SourceStaffClefs.Where(c=>c.Staff==staff&&c.Measure<=measure&&
  (c.Measure<measure||c.Quarter<0||c.Quarter<=quarter+0.000001))
  .OrderBy(c=>c.Measure).ThenBy(c=>c.Quarter).LastOrDefault();
 if(clef==null)return name;
 if(clef.Sign=="G"&&clef.Line=="2")return "Treble staff "+staff;
 if(clef.Sign=="F"&&clef.Line=="4")return "Bass staff "+staff;
 return name+" (clef "+clef.Sign+", line "+clef.Line+")";
}
public static string VoicePrefix(BeatChart chart,string staff,string voice){
 if(String.IsNullOrWhiteSpace(voice))return "";
 if(chart==null||Instrument(chart)!="Piano/keyboard")return "Voice "+voice+": ";
 var voices=chart.Beats.SelectMany(b=>b.PlaybackNotes.Where(n=>n.SourceStaff==staff).Select(n=>n.SourceVoice).Concat(b.PlaybackRests.Where(r=>r.SourceStaff==staff).Select(r=>r.SourceVoice))).Where(v=>!String.IsNullOrWhiteSpace(v)).Distinct(StringComparer.Ordinal).OrderBy(v=>{int n;return Int32.TryParse(v,out n)?n:Int32.MaxValue;}).ThenBy(v=>v,StringComparer.Ordinal).ToList();
 // One line needs no voice announcement. Multiple lines get stable local numbers.
 if(voices.Count<=1)return "";
 return "Voice "+(voices.IndexOf(voice)+1).ToString(CultureInfo.InvariantCulture)+": ";
}
public static string Label(BeatChart chart,int measure,string staff,string voice){
 if(chart==null||Instrument(chart)!="Piano/keyboard"){
  // In a single-staff MusicXML part, <staff> may be omitted. Do not announce
  // that normal source notation as missing, or repeat its sole voice number.
  if(chart!=null&&String.IsNullOrWhiteSpace(staff)&&!String.IsNullOrWhiteSpace(voice)){
   bool anotherVoice=chart.Beats.Any(b=>b.PlaybackNotes.Any(n=>String.IsNullOrWhiteSpace(n.SourceStaff)&&
    !String.IsNullOrWhiteSpace(n.SourceVoice)&&n.SourceVoice!=voice)||
    b.PlaybackRests.Any(r=>String.IsNullOrWhiteSpace(r.SourceStaff)&&
    !String.IsNullOrWhiteSpace(r.SourceVoice)&&r.SourceVoice!=voice));
   if(!anotherVoice)return "";
  }
  return Label(staff,voice);
 }
 string prefix=VoicePrefix(chart,staff,voice);
 if(String.IsNullOrWhiteSpace(staff))return prefix;
 return "Staff "+staff+(prefix.Length==0?": ":", "+Char.ToLowerInvariant(prefix[0])+prefix.Substring(1));
}

}
public partial class ReaderForm{
private string InstrumentReadingContext(){
 if(beatChart==null)return document==null?"No selected instrument part. General music questions are welcome.":"The current reading is guitar text tablature. Use supplied strings and frets; do not invent piano hand assignments.";
 string name=beatChart.SelectedPartName??"";string instrument=StaffNotation.DisplayInstrument(beatChart);
 string clefs=String.Join("; ",beatChart.SourceStaffClefs.Select(c=>"Staff "+c.Staff+", clef "+c.Sign+", line "+c.Line+", measure "+c.Measure).ToArray());
 if(clefs.Length==0)clefs="not retained in this reading; reopen original MusicXML for supplied clefs and staff-specific rests";
 if(instrument=="Piano/keyboard")return "Source-selected part: "+name+". Supplied clef changes: "+clefs+". Piano/keyboard notation: use the supplied current treble/bass clef labels. Routine voice numbers are local to each staff, omitted for a single voice; source identifiers are not a voice count or hand assignment. Explain staff/voice, pitch/octave, written rhythm and coordination. Staff numbers alone do not establish hands. Use supplied hand labels or mark conventional hand allocation as a suggestion. Do not give guitar strings/frets unless the student requests a guitar realization.";
 if(instrument=="Guitar")return "Source-selected part: "+name+". Guitar part or supplied guitar fingering: preserve strings/frets, tuning and capo. Do not reinterpret it as piano hands unless requested.";
 return "Source-selected part: "+name+". Instrument is not established by the file extension. Explain the supplied notation; if the intended instrument is unclear ask once and follow the student's choice. Missing staff/hand provenance must be stated, not guessed.";
}
private string StaffCoordination(int index){
 if(beatChart==null||index<0||index>=beatChart.Beats.Count||StaffNotation.Instrument(beatChart)!="Piano/keyboard")return "";
 var step=beatChart.Beats[index];if(step.PlaybackNotes.Any(n=>n.StringIndex>=0))return "";
 var text=new StringBuilder();
 if(step.PlaybackNotes.Count>1)text.AppendLine(!beatChart.TimingIsInferred&&step.PlaybackQuarter>=0?"Together.":"Grouped source notes; timing uncertain.");
 foreach(var rest in step.PlaybackRests)text.AppendLine(StaffNotation.Label(beatChart,MeasureAtPosition(index),rest.SourceStaff,rest.SourceVoice)+"written "+StaffNotation.WrittenDuration(rest)+".");
 if(!beatChart.TimingIsInferred&&step.PlaybackQuarter>=0){
  var seen=new System.Collections.Generic.HashSet<string>();
  foreach(var earlier in beatChart.Beats){if(earlier.PlaybackQuarter<0||earlier.PlaybackQuarter>=step.PlaybackQuarter)continue;
   foreach(var note in earlier.PlaybackNotes){if(note.StringIndex>=0||earlier.PlaybackQuarter+note.Duration<=step.PlaybackQuarter+0.000001)continue;
    string key=note.Midi+"|"+note.SourceStaff+"|"+note.SourceVoice;
    if(step.PlaybackNotes.Any(n=>n.Midi==note.Midi&&n.SourceStaff==note.SourceStaff&&n.SourceVoice==note.SourceVoice)||!seen.Add(key))continue;
    text.AppendLine(StaffNotation.Label(beatChart,MeasureAtPosition(index),note.SourceStaff,note.SourceVoice)+"Hold "+StaffNotation.WrittenPitch(note,true)+"; "+(earlier.PlaybackQuarter+note.Duration-step.PlaybackQuarter).ToString("0.###",CultureInfo.InvariantCulture)+" beats remaining.");
   }
  }
 }
 return System.Text.RegularExpressions.Regex.Replace(text.ToString().TrimEnd(),@"(?<![\d.])1 beats\b","1 beat");
}
}}

