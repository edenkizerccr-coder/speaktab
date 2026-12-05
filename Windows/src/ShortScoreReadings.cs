using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader {
 public sealed partial class ReaderForm {
  // Read the cached group for this beat, including all its simultaneous rows.
  private string ShortScoreReadingPosition(int index) {
   if(AppLocale.Language=="it-IT")return FormatReadingOutputPosition(index);
   int first;
   if(!staticScoreRowsReady||!staticFirstRow.TryGetValue(index,out first))
    return FormatReadingOutputPosition(index);
   string heading=staticHeadings[index];
   string stroke;
   string firstHeading=staticStrokeCues.TryGetValue(index,out stroke)?HeadingWithStroke(heading,stroke):heading;
   var lines=new List<string>();
   var noteRows=new List<int>();var lengths=new List<double>();bool fretted=false;
   int group=staticRowGroups[first];
   for(int row=first;row<staticRowGroups.Count&&staticRowGroups[row]==group;row++) {
    string text=Convert.ToString(eventList.Items[row]);
    string rowHeading=row==first?firstHeading:heading;
    if(text.StartsWith(rowHeading+". ",StringComparison.Ordinal))text=text.Substring(rowHeading.Length+2);
    else if(text.StartsWith(rowHeading+"。",StringComparison.Ordinal))text=text.Substring(rowHeading.Length+1);
    if(!String.IsNullOrWhiteSpace(text)) {
     int sourceString=visibleStringIndexes[row];
     if(sourceString>=0&&sourceString<1000) {
      int lyric=text.IndexOf(" Lyrics:",StringComparison.Ordinal);
      if(lyric<0)lyric=text.IndexOf(" Text beneath notes:",StringComparison.Ordinal);
      if(lyric<0)lyric=text.IndexOf(" 歌词：",StringComparison.Ordinal);
      if(lyric<0)lyric=text.IndexOf(" 音符下方的文字：",StringComparison.Ordinal);
      string actualWords=lyric<0?String.Empty:text.Substring(lyric);
      if(lyric>=0)text=text.Substring(0,lyric);
      text=Regex.Replace(text,@"^String (\d+):\s*","S$1 ");
      text=Regex.Replace(text,@"\bfret (\d+)\b","F$1");
      text=Regex.Replace(text,@"(?<=^S\d )open\b","F0");
      text=Regex.Replace(text,@"^(\d+)弦：(\d+)品","S$1 F$2");
      text=Regex.Replace(text,@"^(\d+)弦：空弦","S$1 F0");
      text=Regex.Replace(text,@"^(\d+)弦(\d+)品","S$1 F$2");
      text=Regex.Replace(text,@"^(\d+)弦空弦","S$1 F0");
      text+=actualWords;
     }
     if(sourceString>=1000)text=Regex.Replace(text,@"^(?:Voice|voice) (\d+):","V$1:");
     if(sourceString>=0) {noteRows.Add(lines.Count);lengths.Add(ExportNoteLength(index,sourceString,visibleScoreStaffs[row]));fretted|=sourceString<1000;}
     lines.Add(text);
    }
   }
   heading=Regex.Replace(firstHeading,@"^Measure (\d+), beat ([0-9.]+)","M$1 B$2");
   heading=Regex.Replace(heading,@"^第(\d+)小节，第([0-9.]+)拍","M$1 B$2");
   heading=Regex.Replace(heading,@"^第(\d+)小节第([0-9.]+)拍","M$1 B$2");
   heading=Regex.Replace(heading,@"^Measure (\d+)","M$1");
   heading=Regex.Replace(heading,@"^第(\d+)小节","M$1");
   heading=Regex.Replace(heading,@"^Beat ([0-9.]+)","B$1");
   heading=Regex.Replace(heading,@"^第([0-9.]+)拍","B$1");
   GroupSharedNoteLength(lines,noteRows,lengths,fretted);
   return heading+".\r\n"+String.Join("\r\n",lines.ToArray());
  }
  private double ExportNoteLength(int position,int marker,string staff) {
   if(beatChart==null||beatChart.TimingIsInferred)return Double.NaN;
   var lengths=new List<double>();double onset=beatChart.Beats[position].PlaybackQuarter;
   for(int i=TimeStart(position);i<=TimeEnd(position);i++) {
    var step=beatChart.Beats[i];if(Math.Abs(step.PlaybackQuarter-onset)>0.000000001)return Double.NaN;
    foreach(var note in step.PlaybackNotes.Where(n=>marker<1000?n.StringIndex==marker:n.Midi==marker-1000&&n.SourceStaff==staff)) {
     if(note.Tie&&HasTieOrigin(step,note))continue;
     double length=note.Duration;if(length<=0)return Double.NaN;
     if(!lengths.Any(n=>Math.Abs(n-length)<0.000000001))lengths.Add(length);
    }
   }
   return lengths.Count==1?lengths[0]:Double.NaN;
  }
  private static void GroupSharedNoteLength(List<string> lines,List<int> rows,List<double> lengths,bool fretted) {
   int end=rows.Count;
   while(end>0) {
    int start=end-1;
    if(!Double.IsNaN(lengths[start]))while(start>0&&rows[start]==rows[start-1]+1&&!Double.IsNaN(lengths[start-1])&&Math.Abs(lengths[start]-lengths[start-1])<=0.000000001)start--;
    if(end-start>1)CombineSharedNoteLength(lines,rows.GetRange(start,end-start),lengths.GetRange(start,end-start),fretted);
    end=start;
   }
  }
  private static void CombineSharedNoteLength(List<string> lines,List<int> rows,List<double> lengths,bool fretted) {
   if(rows.Count<2||lengths.Any(Double.IsNaN)||lengths.Any(n=>Math.Abs(n-lengths[0])>0.000000001))return;
   if(rows[rows.Count-1]-rows[0]+1!=rows.Count)return;
   var notes=new List<string>();var lyrics=new List<string>();var tails=new List<string>();string sharedLength=null;
   foreach(int row in rows) {
    string text=lines[row];if(Regex.IsMatch(text,@"\bgrace\b",RegexOptions.IgnoreCase))return;
    int at=text.IndexOf(" Lyrics:",StringComparison.Ordinal);if(at<0)at=text.IndexOf(" Text beneath notes:",StringComparison.Ordinal);if(at<0)at=text.IndexOf(" 歌词：",StringComparison.Ordinal);if(at<0)at=text.IndexOf(" 音符下方的文字：",StringComparison.Ordinal);
    if(at>=0){string words=text.Substring(at).Trim();if(!lyrics.Contains(words))lyrics.Add(words);text=text.Substring(0,at);}
    var duration=Regex.Matches(text,@"(?:,\s*|\s*—\s*|，\s*)(?:(?:(?:(?:double|triple)-dotted|dotted)\s+)?(?:double whole|whole|half|quarter|eighth|16th|32nd|64th|128th|256th) note(?: in a \d+-to-\d+ tuplet)?|(?:measured length:\s*)?\d+(?:\.\d+)? (?:quarter-note )?beats?|(?:三重附点|二重附点|附点)?(?:四倍全|倍全|全|二分|四分|八分|十六分|三十二分|六十四分|一百二十八分|二百五十六分)音符|实测长度：\d+(?:\.\d+)?拍)\b");
    if(duration.Count!=1)return;
    var match=duration[0];string label=match.Value.TrimStart(' ', ',', '—');if(sharedLength!=null&&!String.Equals(sharedLength,label,StringComparison.Ordinal))return;sharedLength=label;
    tails.Add(text.Substring(match.Index+match.Length).Trim(' ','.',',',';'));notes.Add((text.Substring(0,match.Index)+text.Substring(match.Index+match.Length)).Trim(' ','.',',',';'));
   }
   bool sharedTie=tails.All(s=>String.Equals(s,"tied",StringComparison.OrdinalIgnoreCase));
   if(sharedTie)for(int i=0;i<notes.Count;i++)notes[i]=Regex.Replace(notes[i],@"[,. ]+tied$",String.Empty,RegexOptions.IgnoreCase);
   string combined=String.Join(fretted?"; ":", ",notes.ToArray())+" — "+sharedLength+(sharedTie?(Loc.IsChinese?"，连音。":", tied."):(Loc.IsChinese?"。":"."));
   lines.RemoveRange(rows[0],rows.Count);lines.Insert(rows[0],combined);
   for(int i=0;i<lyrics.Count;i++)lines.Insert(rows[0]+1+i,lyrics[i]);
  }
  private void AppendShortScoreReading(StringBuilder result) {
   int previousMeasure=-1;
   for(int index=0;index<PositionCount();index++) {
    if(TimeStart(index)!=index)continue;
    if(staticScoreRowsReady&&!staticFirstRow.ContainsKey(index))continue;
    if(IsQuietTiePosition(index))continue;
    int measure=MeasureAtPosition(index);
    string text=ShortScoreReadingPosition(index);
    if(measure!=previousMeasure)result.AppendLine().AppendLine("## M"+measure);
    text=Regex.Replace(text,@"^M\d+ (?=B\d)","");
    text=Regex.Replace(text,@"^Measure \d+, beat ","Beat ");
    text=Regex.Replace(text,@"^第\d+小节，(第[0-9.]+拍)","$1");
    text=Regex.Replace(text,@"^第\d+小节(第[0-9.]+拍)","$1");
    result.AppendLine(PracticeExchangeDocument.InlineBeat(text));previousMeasure=measure;
   }
  }
  private string RawSourceInstructions(BeatStep step) {
    if(!String.IsNullOrWhiteSpace(step.WrittenSourceNotes))return WithoutGeneratedTupletLabel(step,step.WrittenSourceNotes.Trim());
   string extension=(savedSourceExtension??System.IO.Path.GetExtension(currentPath??String.Empty)).ToLowerInvariant();
   if(!IsGuitarProPath("score"+extension))return String.Empty;
   // Older saved Guitar Pro readings predate the separate instruction field.
   var source=Regex.Match(step.SpokenText??String.Empty,@"\bWritten instruction:\s*(?<text>.*?)(?=;\s*(?:Written stroke:|repeat starts here|repeat ends, count)|\s+Next change:|$)",RegexOptions.IgnoreCase|RegexOptions.Singleline);
   return source.Success?source.Groups["text"].Value.Trim().TrimEnd('.'):String.Empty;
  }
   private static string WithoutGeneratedTupletLabel(BeatStep step,string text) {
    // Older Guitar Pro readings could append a ratio to generated notation
    // when the written note type was missing. Preserve identical author text.
    var ratios=step.PlaybackNotes.Where(n=>String.IsNullOrWhiteSpace(n.WrittenDurationName)&&n.TupletActual>0&&n.TupletNormal>0&&n.TupletActual!=n.TupletNormal)
     .Select(n=>n.TupletActual+":"+n.TupletNormal)
     .Concat(step.PlaybackRests.Where(r=>String.IsNullOrWhiteSpace(r.WrittenDurationName)&&r.TupletActual>0&&r.TupletNormal>0&&r.TupletActual!=r.TupletNormal)
      .Select(r=>r.TupletActual+":"+r.TupletNormal)).Distinct();
    foreach(string ratio in ratios){
     string label="Tuplet "+ratio;
     int inText=Regex.Matches(text,Regex.Escape(label),RegexOptions.IgnoreCase).Count;
     int inAuthorSpeech=Regex.Matches(step.SpokenText??String.Empty,Regex.Escape(label),RegexOptions.IgnoreCase).Count;
     if(inText<=inAuthorSpeech)continue;
     int at=text.LastIndexOf(label,StringComparison.OrdinalIgnoreCase),after=at+label.Length;
     if(after+2<=text.Length&&text.Substring(after,2)=="; ")after+=2;
     else if(at>=2&&text.Substring(at-2,2)=="; ")at-=2;
     else if(at>0&&text[at-1]==' ')at--;
     text=text.Remove(at,after-at).Trim();
    }
    return text;
   }
  private void AppendShortReadingMetadata(StringBuilder result,bool fullWords=false,bool reportTuningAvailability=false) {
   if(beatChart==null)return;
   string source=beatChart.SourceText??String.Empty;
   if(StaffNotation.HasSuppliedFrets(beatChart)||beatChart.SourceStringCount>0||
      (reportTuningAvailability&&StaffNotation.Instrument(beatChart)=="Guitar")) {
    bool supplied=beatChart.TuningIsSupplied||!beatChart.TuningProvenanceRecorded&&
     (source.Contains("Tuning, high to low MIDI notes:")||source.Contains("Guitar tuning comes from the score;"));
    int count=beatChart.SourceStringCount>=1&&beatChart.SourceStringCount<=128?beatChart.SourceStringCount:6;
    if(supplied&&beatChart.OpenMidiNotes!=null&&beatChart.OpenMidiNotes.Length>=count) {
     string extension=(savedSourceExtension??System.IO.Path.GetExtension(currentPath??String.Empty)).ToLowerInvariant();
     bool guitarPro=IsGuitarProPath("score"+extension)||extension==".musicxml"||extension==".xml"||extension==".mxl";
     var capo=Regex.Match(source,@"\bCapo at fret (?<n>\d+)\.");
     int shift=guitarPro&&capo.Success?Int32.Parse(capo.Groups["n"].Value,CultureInfo.InvariantCulture):0;
     string label=guitarPro?(shift>0?"Tuning before capo":"Open-string tuning"):"Stored open-string pitches";
     if(Loc.IsChinese){
      string zhLabel=guitarPro?(shift>0?"变调夹前调弦":"空弦调弦"):"已存空弦音高";
      result.AppendLine(zhLabel+(fullWords?"，第1至"+count+"弦：":"，S1至S"+count+"：")+String.Join("，",beatChart.OpenMidiNotes.Take(count).Select(n=>ItalianMusicReadout.PitchLabel(MusicReadingHelp.Note(n-shift))).ToArray())+"。");
     } else
     result.AppendLine(label+(fullWords?", strings 1 to ":", S1 to S")+count+": "+String.Join(", ",beatChart.OpenMidiNotes.Take(count).Select(n=>MusicReadingHelp.Note(n-shift)).ToArray())+".");
    }
    else {
     var suppliedText=Regex.Match(source.Replace("\r",String.Empty),@"(?im)^\s*Tuning\s*[:=][^\n]+$");
     if(suppliedText.Success)result.AppendLine(suppliedText.Value.Trim());
     else if(reportTuningAvailability) {
      result.AppendLine(Loc.IsChinese?"乐谱未提供弦调弦。":"The score does not supply string tuning.");
      result.AppendLine(Loc.IsChinese?"建议的弦与品据音高估计。":"Any suggested strings and frets are estimated from the note pitches.");
     }
     else result.AppendLine(Loc.IsChinese?"调弦：未提供。":"Tuning: not supplied.");
    }
   }
    if(IsFrettedPart())foreach(string capo in PositiveCapoLines(source))result.AppendLine(Loc.IsChinese?ChineseCapoLine(capo):capo);
  }
  private static string[] PositiveCapoLines(string source) {
   return Regex.Matches((source??String.Empty).Replace("\r",String.Empty),
     @"(?im)^[ \t]*Capo(?:[ \t]+at[ \t]+fret[ \t]+|[ \t]*:[ \t]*|[ \t]+)(?<fret>\d+)\b[^\n]*$")
    .Cast<Match>().Where(PositiveCapoMatch).Select(m=>m.Value.Trim())
    .Where(s=>s.Length<=300).Distinct().ToArray();
  }
  private static bool PositiveCapoMatch(Match match) {
   int fret;
   return Int32.TryParse(match.Groups["fret"].Value,out fret)&&fret>0&&fret<=36;
  }
  private string ShortStringLength(int position,int stringIndex,int fret=-1) {
   if(beatChart==null||beatChart.TimingIsInferred)return String.Empty;
   var lengths=new List<string>();
   for(int index=TimeStart(position);index<=TimeEnd(position);index++) {
    var step=beatChart.Beats[index];
    if(fret>=0&&(step.Frets==null||step.Frets.Length<=stringIndex||step.Frets[stringIndex]!=fret))continue;
    foreach(var note in step.PlaybackNotes.Where(n=>n.StringIndex==stringIndex)) {
     if(note.Tie&&HasTieOrigin(step,note))continue;
     string length=StaffNotation.WrittenDuration(note);
     if(note.Duration>0&&!lengths.Contains(length))lengths.Add(length);
    }
   }
   return lengths.Count==0?String.Empty:", "+String.Join(" / ",lengths.ToArray());
  }
  private string ShortStringTechniqueCues(int position,int stringIndex) {
   if(beatChart==null)return String.Empty;
   var cues=new List<string>();
   string number=(stringIndex+1).ToString(CultureInfo.InvariantCulture);
   for(int index=TimeStart(position);index<=TimeEnd(position);index++) {
    var step=beatChart.Beats[index];
    string spoken=step.SpokenText??String.Empty;
    int instruction=spoken.IndexOf("Written instruction:",StringComparison.OrdinalIgnoreCase);
    if(instruction>=0)spoken=spoken.Substring(0,instruction);
    var note=Regex.Match(spoken,@"\bstring\s+"+number+@"\b(?<clause>.*?)(?=;\s*(?:string\s+\d+\b|$)|$)",RegexOptions.IgnoreCase|RegexOptions.Singleline);
    if(note.Success)foreach(Match cue in Regex.Matches(note.Groups["clause"].Value,
     @"\b(?:hammer[- ]on/pull[- ]off(?:\s+(?:start|destination))?|hammer[- ]on(?:\s*\((?:start|stop)\)|\s+to fret \d+)?|pull[- ]off(?:\s*\((?:start|stop)\)|\s+to fret \d+)?|palm muted|harmonic|ghost note|staccato|accent|slide(?:\s+to fret \d+)?)(?=$|[\s,;:.])",RegexOptions.IgnoreCase))
      AddShortTechnique(cues,cue.Value);
    string detail=step.Detail??String.Empty;
    int extra=detail.IndexOf("Additional written techniques:",StringComparison.OrdinalIgnoreCase);
    if(extra<0)continue;
    int nextChange=detail.IndexOf(" Next change:",extra,StringComparison.OrdinalIgnoreCase);
    if(nextChange>=0)detail=detail.Substring(0,nextChange);
    var supplied=Regex.Match(detail.Substring(extra),@"\bstring\s+"+number+@":\s*(?<marks>.*?)(?=\.\s*(?:string\s+\d+:|$))",RegexOptions.IgnoreCase|RegexOptions.Singleline);
    if(supplied.Success)foreach(string mark in supplied.Groups["marks"].Value.Split(','))
     if(!String.Equals(mark.Trim(),"let ring",StringComparison.OrdinalIgnoreCase))AddShortTechnique(cues,mark.Trim());
   }
   cues.RemoveAll(c=>SuppressContinuingTechnique(c));
   return cues.Count==0?String.Empty:", "+String.Join(", ",cues.ToArray());
  }
  private static void AddShortTechnique(List<string> cues,string value) {
   if(!String.IsNullOrWhiteSpace(value)&&!cues.Contains(value,StringComparer.OrdinalIgnoreCase))cues.Add(value);
  }
  private bool ShortPositionHasCue(int position) {
   for(int index=TimeStart(position);index<=TimeEnd(position);index++) {
    var step=beatChart.Beats[index];
    if(step.IsChange||step.IsInferredChange||!String.IsNullOrWhiteSpace(ShortSourceInstructions(step))||
     !String.IsNullOrWhiteSpace(step.WrittenStroke)||!String.IsNullOrWhiteSpace(NavigationLyric(step))||
     (!String.IsNullOrWhiteSpace(step.NotationContext)&&(index==0||step.NotationContext!=beatChart.Beats[index-1].NotationContext)))return true;
    if(index==0||step.Section!=beatChart.Beats[index-1].Section||step.PedalState!=beatChart.Beats[index-1].PedalState||
     step.CurrentWrittenKeySignature!=beatChart.Beats[index-1].CurrentWrittenKeySignature)return true;
    if(Regex.IsMatch(step.SpokenText??String.Empty,@"\brepeat (?:starts here|ends, count \d+)\b",RegexOptions.IgnoreCase))return true;
   }
   for(int s=0;s<(beatChart==null?6:beatChart.SourceStringCount);s++)if(ShortStringTechniqueCues(position,s).Length>0)return true;
   return false;
  }
  // Display-time Chinese for generated "Label: value" source header
  // lines. Only the generated label is translated; source values stay.
  private static string ChineseDocumentInfoLine(string line) {
   var match=Regex.Match(line??String.Empty,@"^\s*(?<label>Key|Tuning|Time signature|Tempo|Artist|Composer|Arranger|Lyricist|Copyright)\s*[:=]\s*(?<value>.*)$",RegexOptions.IgnoreCase);
   if(!match.Success)return line;
   string value=match.Groups["value"].Value.Trim();
   switch(match.Groups["label"].Value.ToLowerInvariant()) {
    case "key": return "调："+ChineseKeySignature(value);
    case "tuning": return "调弦："+ItalianMusicReadout.PitchLabel(value);
    case "time signature": return "拍号："+value;
    case "tempo": return "速度："+value;
    case "artist": return "艺人："+value;
    case "composer": return "作曲："+value;
    case "arranger": return "编曲："+value;
    case "lyricist": return "作词："+value;
    case "copyright": return "版权："+value;
    default: return line;
   }
  }
  private void AppendReadingOpening(StringBuilder text,bool fullWords,bool includeTuning=true) {
   if(beatChart==null) {
    if(document!=null) {
      string labels=includeTuning?"Key|Tuning|Time signature|Tempo":"Key|Time signature|Tempo";
     var info=Regex.Matches((sourceBox.Text??String.Empty).Replace("\r",String.Empty),@"(?im)^[ \t]*(?:"+labels+@")\s*[:=][^\n]+$").Cast<Match>().Select(m=>m.Value.Trim()).Distinct().ToArray();
     if(includeTuning&&!info.Any(s=>s.StartsWith("Tuning",StringComparison.OrdinalIgnoreCase)))text.AppendLine(Loc.IsChinese?"读谱调弦（高到低）："+String.Join("，",openMidiNotes.Select(n=>ItalianMusicReadout.PitchLabel(MusicReadingHelp.Note(n))).ToArray())+"。":"Reader tuning, high to low: "+TuningText(openMidiNotes)+".");
     foreach(string line in info)text.AppendLine(Loc.IsChinese?ChineseDocumentInfoLine(line):line);
      foreach(string capo in PositiveCapoLines(sourceBox.Text))text.AppendLine(Loc.IsChinese?ChineseCapoLine(capo):capo);
    }
    return;
   }
   if(!String.IsNullOrWhiteSpace(beatChart.OpeningKeySignature))text.AppendLine(Loc.IsChinese?"调号："+ChineseKeySignature(beatChart.OpeningKeySignature)+"。":"Key signature: "+beatChart.OpeningKeySignature+".");
   else {var key=Regex.Match((beatChart.SourceText??String.Empty).Replace("\r",String.Empty),@"(?im)^\s*Key\s*[:=][^\n]+$");if(key.Success)text.AppendLine(Loc.IsChinese?ChineseDocumentInfoLine(key.Value.Trim()):key.Value.Trim());}
   if(beatChart.Beats.Count>0) {
    var first=beatChart.Beats[0];
    if(first.WrittenMeterNumerator>0&&first.WrittenMeterDenominator>0)text.AppendLine(Loc.IsChinese?"拍号："+first.WrittenMeterNumerator+"/"+first.WrittenMeterDenominator+"。":"Time signature "+first.WrittenMeterNumerator+"/"+first.WrittenMeterDenominator+".");
   }
   if(beatChart.PlaybackTempos.Count>0)text.AppendLine(Loc.IsChinese?"速度：每分钟 "+beatChart.PlaybackTempos[0].Bpm.ToString("0.###",CultureInfo.InvariantCulture)+" 拍。":"Tempo: "+beatChart.PlaybackTempos[0].Bpm.ToString("0.###",CultureInfo.InvariantCulture)+" beats per minute.");
   foreach(Match credit in Regex.Matches((beatChart.SourceText??String.Empty).Replace("\r",String.Empty),@"(?im)^[ \t]*(?:Artist|Composer|Arranger|Lyricist|Copyright):[^\n]+$"))text.AppendLine(Loc.IsChinese?ChineseDocumentInfoLine(credit.Value.Trim()):credit.Value.Trim());
   var words=Regex.Match(beatChart.SourceText??String.Empty,@"Words supplied with the score:\r?\n(?<words>.*?)\r?\nBeat positions and durations come from the score",RegexOptions.Singleline);
   if(words.Success)text.AppendLine((Loc.IsChinese?"歌词：":"Words: ")+words.Groups["words"].Value.Trim());
   if(includeTuning)AppendShortReadingMetadata(text,fullWords);
  }
  private string ShortExpandedReading(string text) {
   // This is generated metadata, not a rewrite of the author's directions.
   return Regex.Replace(text,@"Additional written techniques:\s*(?<items>(?:string \d+: [^.]+\.\s*)+)",match=>{
    var marks=new List<string>();var strings=new List<List<string>>();
    foreach(Match item in Regex.Matches(match.Groups["items"].Value,@"string (?<n>\d+): (?<marks>[^.]+)\."))
     foreach(string raw in item.Groups["marks"].Value.Split(',')) {
      string mark=raw.Trim();if(String.Equals(mark,"let ring",StringComparison.OrdinalIgnoreCase)&&!explicitFullBeatDetails)continue;
      int at=marks.FindIndex(s=>String.Equals(s,mark,StringComparison.OrdinalIgnoreCase));
      if(at<0){at=marks.Count;marks.Add(mark);strings.Add(new List<string>());}
      if(!strings[at].Contains(item.Groups["n"].Value))strings[at].Add(item.Groups["n"].Value);
     }
    return String.Join(" ",marks.Select((mark,index)=>Char.ToUpperInvariant(mark[0])+mark.Substring(1)+": "+(strings[index].Count==1?"string ":"strings ")+String.Join(", ",strings[index].ToArray())+".").ToArray())+" ";
   },RegexOptions.IgnoreCase);
  }
 }
}
