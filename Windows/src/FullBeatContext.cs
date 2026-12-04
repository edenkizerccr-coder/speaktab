using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
namespace AccessibleGuitarTabReader {
 public sealed partial class ReaderForm {
  private bool explicitFullBeatDetails;
  private bool selectedStyleExplanationFocus;
  private BeatChart sourcePatternChart;
  private string sourcePatternText;
  private string sourcePatternSummary;
  private void OnExplanationEntered(object sender,EventArgs e) {
   // Keyboard Tab into the next control requests full Beat attributes. Ctrl+3
   // deliberately enters this same control with the person's chosen style.
   if(!selectedStyleExplanationFocus)explicitFullBeatDetails=true;
   bool full=explicitFullBeatDetails||(!conciseReading&&!CompactPairsActive);
   string beatNameEnglish=explicitFullBeatDetails?"Beat attributes":full?"Full description of current beat":CompactPairsActive?"Compact string-fret explanation":"Concise explanation of current notes";
   string beatNameItalian=explicitFullBeatDetails?"Dettagli del movimento":full?"Descrizione completa del movimento corrente":CompactPairsActive?"Spiegazione compatta di corde e tasti":"Spiegazione concisa delle note correnti";
   Loc.SetAccessibleName(detailBox,beatNameEnglish,AppLocale.Language=="it-IT"?beatNameItalian:Loc.Plain(beatNameEnglish));
   if(full){string text=FullBeatDescription(SelectedGlobalIndex());if(detailBox.Text!=text)detailBox.Text=text;}
  }
  private string FullBeatDescription(int index) {
   if(index<0||index>=PositionCount())return String.Empty;
   bool italian=AppLocale.Language=="it-IT";
   bool chinese=Loc.IsChinese;
   bool concise=conciseReading,compact=compactReading;
   var lines=new List<string>();
   try {
    conciseReading=false;compactReading=false;
    for(int i=TimeStart(index);i<=TimeEnd(index);i++){
     foreach(string line in (italian?FormatItalianPracticePosition(i):FormatPracticePosition(i)).Split(new[]{"\r\n","\n"},StringSplitOptions.RemoveEmptyEntries))
      if(!lines.Contains(line))lines.Add(line);
     if(beatChart!=null && String.IsNullOrEmpty(beatChart.Beats[i].LyricWordContext) &&
        (IsGuitarProPath(currentPath??"") || IsGuitarProPath("score"+savedSourceExtension))){
      string word=GuitarProLyricWords.Infer(beatChart,i);
      string probable=(italian?"Parola probabile: ":chinese?"可能词语：":"Likely word: ")+word+(chinese?"。":".");
      if(word!=null && !lines.Contains(probable))lines.Add(probable);
     }
     if(beatChart!=null&&!String.IsNullOrWhiteSpace(beatChart.Beats[i].LyricWordContext))
      foreach(string line in beatChart.Beats[i].LyricWordContext.Split(new[]{"\r\n","\n"},StringSplitOptions.RemoveEmptyEntries))
       if(!lines.Contains(italian?ItalianLyricContext(line):chinese?ChineseLyricContext(line):line))lines.Add(italian?ItalianLyricContext(line):chinese?ChineseLyricContext(line):line);
    }
   } finally {conciseReading=concise;compactReading=compact;}
   var text=new StringBuilder();
   if(italian&&TimeStart(index)==0) {
    string opening=ItalianOpeningScoreSignatures();
    if(opening.Length>0)text.Append(opening).Append(".\r\n");
   }
   else if(chinese&&TimeStart(index)==0) {
    string opening=ChineseOpeningScoreSignatures();
    if(opening.Length>0)text.Append(opening).Append("。\r\n");
   }
   else if(TimeStart(index)==0) {
    string opening=OpeningScoreSignatures();
    if(opening.Length>0)text.Append(opening).Append(".\r\n");
   }
   text.Append(italian?String.Join("\r\n",lines):ReaderBeatText(String.Join("\r\n", lines)));
   if(beatChart==null){AppendOpeningSourcePatterns(text,index);return text.ToString();}
   var current=beatChart.Beats[index];double now=current.PlaybackQuarter;
   var through=beatChart.Beats.Take(TimeEnd(index)+1).ToList();
   var pedal=through.LastOrDefault(b=>!String.IsNullOrWhiteSpace(b.PedalState));
   if(pedal!=null)text.Append(italian?"\r\nPedale corrente: ":chinese?"\r\n当前延音踏板：":"\r\nCurrent pedal: ").Append(italian?ItalianPedalState(ReaderNotation(pedal.PedalState)):chinese?ChinesePedalState(ReaderNotation(pedal.PedalState)):ReaderNotation(pedal.PedalState)).Append(chinese?"。":".");
   var notation=beatChart.Beats.Skip(TimeStart(index)).Take(TimeEnd(index)-TimeStart(index)+1)
    .Select(b => italian?ItalianNotationContext(ReaderNotation(b.NotationContext),b.CurrentWrittenKeySignature):chinese?ChineseNotationContext(ReaderNotation(b.NotationContext),b.CurrentWrittenKeySignature):ReaderNotation(b.NotationContext))
    .Where(s=>!String.IsNullOrWhiteSpace(s)).Distinct().ToArray();
   if(notation.Length>0)text.Append(italian?"\r\nContesto scritto: ":chinese?"\r\n书面上下文：":"\r\nWritten context: ").Append(String.Join(chinese?"；":"; ",notation)).Append(chinese?"。":".");
   var tuplets=beatChart.Beats.Skip(TimeStart(index)).Take(TimeEnd(index)-TimeStart(index)+1)
    .SelectMany(b=>b.PlaybackNotes.Where(n=>n.TupletActual>0&&n.TupletNormal>0&&n.TupletActual!=n.TupletNormal)
     .Select(n=>n.TupletActual+":"+n.TupletNormal)
     .Concat(b.PlaybackRests.Where(r=>r.TupletActual>0&&r.TupletNormal>0&&r.TupletActual!=r.TupletNormal)
      .Select(r=>r.TupletActual+":"+r.TupletNormal)))
    .Distinct().ToArray();
   foreach(string ratio in tuplets)
    if(!lines.Any(line=>line.IndexOf(italian?"gruppo irregolare "+ratio:chinese?"连音组："+ratio:"tuplet "+ratio,StringComparison.OrdinalIgnoreCase)>=0))
     text.Append(italian?"\r\nGruppo irregolare: ":chinese?"\r\n连音组：":"\r\nTuplet context: ").Append(ratio).Append(chinese?"。":".");
   if(beatChart.TimingIsInferred||now<0) {
    text.Append(italian?"\r\nLa scansione ritmica non è verificata; non si deducono note o pause prolungate.":chinese?"\r\n节奏时值未核实；持续音与休止不作推断。":"\r\nTiming is unverified; continuing notes and rests are not inferred.");
    AppendBeatPerformance(text,index);
    AppendOpeningSourcePatterns(text,index);
    return text.ToString();
   }
   var continuing=new List<string>();var seen=new HashSet<string>();
   foreach(var earlier in beatChart.Beats) {
    if(earlier.PlaybackQuarter<0||earlier.PlaybackQuarter>=now-0.000001)continue;
    foreach(var note in earlier.PlaybackNotes) {
     if(note.Tie&&HasTieOrigin(earlier,note))continue;
     double duration=SoundingDuration(earlier,note);
     if(note.Duration<=0||earlier.PlaybackQuarter+duration<=now+0.000001)continue;
     // A later fresh attack replaces this earlier event on the same voice/string.
     if(beatChart.Beats.Any(b=>b.PlaybackQuarter>earlier.PlaybackQuarter+0.000001&&b.PlaybackQuarter<=now+0.000001&&b.PlaybackNotes.Any(n=>!n.Tie&&SameContextNote(n,note))))continue;
     string key=note.Midi+"|"+note.SourceStaff+"|"+note.SourceVoice+"|"+note.StringIndex;
     if(!seen.Add(key))continue;
     string label=note.StringIndex>=0?(italian?"Corda "+(note.StringIndex+1)+": ":chinese?(note.StringIndex+1)+"弦：":"String "+(note.StringIndex+1)+": "):italian?ItalianContextStaffLabel(note.SourceStaff,note.SourceVoice):chinese?StaffNotation.ChineseLabel(StaffNotation.Label(beatChart,current.Bar,note.SourceStaff,note.SourceVoice)):StaffNotation.Label(beatChart,current.Bar,note.SourceStaff,note.SourceVoice);
     string fingering="";
     if(note.StringIndex>=0&&earlier.Frets!=null&&note.StringIndex<earlier.Frets.Length&&earlier.Frets[note.StringIndex]>=0)
      fingering=earlier.Frets[note.StringIndex]==0
       ?(italian?", a vuoto":chinese?"，空弦":", open")
       :(italian?", tasto "+earlier.Frets[note.StringIndex]:chinese?"，"+earlier.Frets[note.StringIndex]+"品":", fret "+earlier.Frets[note.StringIndex]);
     bool writtenTie=beatChart.Beats.Skip(TimeStart(index)).Take(TimeEnd(index)-TimeStart(index)+1).Any(b=>b.PlaybackNotes.Any(n=>n.Tie&&SameContextNote(n,note)));
     continuing.Add(italian
      ?label+ItalianMusicReadout.PitchLabel(ReadingPitch(note))+", "+ItalianMusicReadout.Duration(note)+fingering+", tenuta dalla battuta "+earlier.Bar+", durata sonora totale "+ItalianQuarterUnits(duration)+(writtenTie?", con legatura di valore":"")+"."
      :chinese
      ?label+ReadingPitch(note,true)+fingering+"，自第"+earlier.Bar+"小节保持，共"+duration.ToString("0.###",CultureInfo.InvariantCulture)+"拍"+(writtenTie?"，连音":"")+"。"
      :label+ReadingPitch(note,true)+fingering+", held from measure "+earlier.Bar+", "+duration.ToString("0.###",CultureInfo.InvariantCulture)+" beats total"+(writtenTie?", tied":"")+".");
    }
    foreach(var rest in earlier.PlaybackRests) {
     if(rest.Duration<=0||earlier.PlaybackQuarter+rest.Duration<=now+0.000001)continue;
     string key="rest|"+rest.SourceStaff+"|"+rest.SourceVoice;
     if(seen.Add(key))continuing.Add(italian
      ?ItalianContextStaffLabel(rest.SourceStaff,rest.SourceVoice)+ItalianMusicReadout.Duration(rest)+" che continua dalla battuta "+earlier.Bar+"; durata totale "+ItalianQuarterUnits(rest.Duration)+"."
      :chinese
      ?StaffNotation.ChineseLabel(StaffNotation.Label(beatChart,current.Bar,rest.SourceStaff,rest.SourceVoice))+"书面休止自第"+earlier.Bar+"小节继续；共"+rest.Duration.ToString("0.###",CultureInfo.InvariantCulture)+"拍。"
      :StaffNotation.Label(beatChart,current.Bar,rest.SourceStaff,rest.SourceVoice)+"written rest continuing from measure "+earlier.Bar+"; total "+rest.Duration.ToString("0.###",CultureInfo.InvariantCulture)+" quarter-note beats.");
    }
   }
   if(continuing.Count>0) {
    string heldText=String.Join("\r\n",continuing.ToArray());
    text.Append(italian?"\r\nAncora in corso in questa posizione:\r\n":chinese?"\r\n在此位置仍在继续：\r\n":"\r\nStill in progress at this position:\r\n")
     .Append(italian?heldText:ReaderBeatText(heldText));
   }
   bool currentChord=beatChart.Beats.Skip(TimeStart(index)).Take(TimeEnd(index)-TimeStart(index)+1).Any(b=>!String.IsNullOrWhiteSpace(b.ChordName));
   if(!currentChord) {
    var chord=beatChart.Beats.Take(TimeStart(index)).LastOrDefault(b=>!String.IsNullOrWhiteSpace(b.ChordName));
    if(chord!=null)text.Append(italian?"\r\nUltimo accordo scritto: ":chinese?"\r\n上一个书面和弦：":"\r\nLast written chord: ").Append(chord.ChordName)
     .Append(NashvilleForChord(beatChart.Beats.IndexOf(chord),chord.ChordName))
     .Append(chinese?"（第":italian?" (battuta ":" (measure ").Append(chord.Bar).Append(chinese?"小节）。":").");
   }
   AppendBeatPerformance(text,index);
   AppendOpeningSourcePatterns(text,index);
   return text.ToString();
  }
  private void AppendOpeningSourcePatterns(StringBuilder text,int index) {
   if(index!=0)return;
   // Structured strokes already belong to their exact beats. Text pattern
   // instructions have no reliable position, so show them once at the start.
   if(beatChart!=null && beatChart.Beats.Any(b=>!String.IsNullOrWhiteSpace(b.WrittenStroke)))return;
   string source=beatChart!=null && !String.IsNullOrWhiteSpace(beatChart.SourceText)
    ?beatChart.SourceText:sourceBox.Text;
   if(String.IsNullOrWhiteSpace(source))return;
   if(sourcePatternChart!=beatChart || !String.Equals(sourcePatternText,source,StringComparison.Ordinal)) {
    sourcePatternChart=beatChart;sourcePatternText=source;
    var patterns=new List<string>();
    foreach(var pattern in WrittenPatterns.Read(source))patterns.Add(AppLocale.Language=="it-IT"?WrittenPatterns.DescribeItalian(pattern):Loc.IsChinese?WrittenPatterns.DescribeChinese(pattern):pattern.Describe().Trim());
    foreach(var picking in WrittenPatterns.ReadPicking(source))patterns.Add(AppLocale.Language=="it-IT"?WrittenPatterns.DescribePickingItalian(picking.Trim()):Loc.IsChinese?WrittenPatterns.DescribePickingChinese(picking.Trim()):picking.Trim());
    sourcePatternSummary=String.Join("\r\n\r\n",patterns.Distinct(StringComparer.OrdinalIgnoreCase));
   }
   if(!String.IsNullOrWhiteSpace(sourcePatternSummary))
    text.Append(AppLocale.Language=="it-IT"
      ?"\r\nSchema scritto nella fonte, mostrato all'inizio: la fonte non assegna questa indicazione al battito o alla parte selezionati.\r\n"
      :Loc.IsChinese
      ?"\r\n书面来源模式，显示在开头位置：来源未将此指引指定给所选拍或声部。\r\n"
      :"\r\nWritten source pattern, shown at the opening position: The source has not assigned this guidance to the selected beat or part.\r\n")
     .Append(sourcePatternSummary);
  }
  private void AppendBeatPerformance(StringBuilder text,int index) {
   if(AppLocale.Language=="it-IT"){AppendItalianBeatPerformance(text,index);return;}
   if(Loc.IsChinese){AppendChineseBeatPerformance(text,index);return;}
   var step=beatChart.Beats[index];
   var performance=new List<string>();
   string existing=text.ToString();
   if(!String.IsNullOrWhiteSpace(step.CurrentWrittenKeySignature) &&
      existing.IndexOf("key signature "+step.CurrentWrittenKeySignature,StringComparison.OrdinalIgnoreCase)<0)
    performance.Add("Key signature: "+step.CurrentWrittenKeySignature+".");
   if(step.WrittenMeterNumerator>0 && step.WrittenMeterDenominator>0) {
    string meter=step.WrittenMeterNumerator+"/"+step.WrittenMeterDenominator;
    if(existing.IndexOf("time signature "+meter,StringComparison.OrdinalIgnoreCase)<0)
     performance.Add("Time signature: "+meter+".");
   }
   if(!beatChart.TimingIsInferred && step.PlaybackQuarter>=0) {
    var tempo=beatChart.PlaybackTempos.Where(t=>t.Bpm>0 && t.Quarter>=0 && t.Quarter<=step.PlaybackQuarter+0.000001)
     .OrderBy(t=>t.Quarter).LastOrDefault();
    if(tempo!=null) {
     string bpm=tempo.Bpm.ToString("0.##",CultureInfo.InvariantCulture);
     if(existing.IndexOf("tempo "+bpm+" beats per minute",StringComparison.OrdinalIgnoreCase)<0)
      performance.Add("Score tempo at this position: "+bpm+" BPM.");
    }
   }
   var measure=beatChart.PlaybackMeasures.FirstOrDefault(m=>m.FirstStep<=index && index<m.AfterStep);
   if(measure!=null) {
    if(measure.RepeatStart &&
       existing.IndexOf("repeat starts here",StringComparison.OrdinalIgnoreCase)<0 &&
       existing.IndexOf("repeat begins",StringComparison.OrdinalIgnoreCase)<0)
     performance.Add("Repeat starts at this measure.");
    if(measure.RepeatEnd &&
       existing.IndexOf("repeat ends, count",StringComparison.OrdinalIgnoreCase)<0) {
     string count="Play the repeated section "+measure.RepeatCount+" times.";
     if(existing.IndexOf("repeat ends",StringComparison.OrdinalIgnoreCase)<0)
      performance.Add("Repeat ends after this measure. "+count);
     else
      performance.Add(count);
    }
    if(measure.EndingPasses.Count>0)
     performance.Add("Alternate ending for pass"+(measure.EndingPasses.Count==1?" ":"es ")+
      String.Join(", ",measure.EndingPasses)+".");
    var form=measure.Form;
    if(form!=null) {
     if(form.Segno!=null)performance.Add("Segno sign in this measure.");
     if(form.Coda!=null)performance.Add("Coda sign in this measure.");
    if(form.DaCapo)performance.Add("Da Capo in this measure.");
    if(form.DalSegno!=null)performance.Add("Dal Segno in this measure.");
    if(form.ToCoda!=null)performance.Add("To Coda in this measure.");
    if(form.Fine)performance.Add("Fine in this measure.");
     if(form.Unresolved)performance.Add("The written jump needs manual interpretation.");
    }
   }
   if(performance.Count>0)
    text.Append("\r\nPerformance information:\r\n").Append(String.Join("\r\n",performance));
  }
  private string ItalianContextStaffLabel(string staff,string voice) {
   if(!showStaffAndVoiceLabels)return String.Empty;
   if(String.IsNullOrWhiteSpace(staff))return String.IsNullOrWhiteSpace(voice)?String.Empty:"Voce "+voice+": ";
   return "Pentagramma "+staff+(String.IsNullOrWhiteSpace(voice)?": ":", voce "+voice+": ");
  }
  private static string ItalianQuarterUnits(double value) {
   return value.ToString("0.###",CultureInfo.InvariantCulture)+(Math.Abs(value-1)<0.000001?" semiminima":" semiminime");
  }
  private static string ItalianLyricContext(string line) {
   string result=Regex.Replace(line,@"^Verse ([^:]+): ","Strofa $1: ",RegexOptions.IgnoreCase);
   result=Regex.Replace(result,@"^Text line ([^:]+): ","Riga di testo $1: ",RegexOptions.IgnoreCase);
   result=Regex.Replace(result,@"Complete word: ","Parola completa: ",RegexOptions.IgnoreCase);
   return Regex.Replace(result,@"\(printed syllable here: (.*?)\)","(sillaba stampata qui: $1)",RegexOptions.IgnoreCase);
  }
  private static string ChineseLyricContext(string line) {
   string result=Regex.Replace(line,@"^Verse ([^:]+): ","第$1段：",RegexOptions.IgnoreCase);
   result=Regex.Replace(result,@"^Text line ([^:]+): ","歌词行$1：",RegexOptions.IgnoreCase);
   result=Regex.Replace(result,@"Complete word: ","完整词语：",RegexOptions.IgnoreCase);
   return Regex.Replace(result,@"\(printed syllable here: (.*?)\)","（此处印出的音节：$1）",RegexOptions.IgnoreCase);
  }
  private string ChineseOpeningScoreSignatures(bool includeIdentity=true) {
   var lines=new List<string>();
   if(beatChart!=null) {
    if(includeIdentity&&!String.IsNullOrWhiteSpace(beatChart.Title))lines.Add(ChineseNarrationText.LocalizeTitle(beatChart.Title));
    if(includeIdentity&&!String.IsNullOrWhiteSpace(beatChart.SelectedPartName))
     lines.Add("声部："+ChineseNarrationText.LocalizePartName(beatChart.SelectedPartName));
    string key=beatChart.OpeningKeySignature;
    if(String.IsNullOrWhiteSpace(key)&&beatChart.Beats.Count>0)
     key=beatChart.Beats[0].CurrentWrittenKeySignature;
    if(!String.IsNullOrWhiteSpace(key))
     lines.Add("调号："+ChineseKeySignature(key));
    if(beatChart.Beats.Count>0) {
     var first=beatChart.Beats[0];
     if(first.WrittenMeterNumerator>0&&first.WrittenMeterDenominator>0)
      lines.Add("拍号："+first.WrittenMeterNumerator+"/"+first.WrittenMeterDenominator);
    }
    if(beatChart.PlaybackTempos.Count>0)
     lines.Add("书面速度："+beatChart.PlaybackTempos[0].Bpm.ToString("0.###",CultureInfo.InvariantCulture)+" BPM");
    foreach(Match credit in Regex.Matches((beatChart.SourceText??String.Empty).Replace("\r",String.Empty),
     @"(?im)^[ \t]*(?<label>Artist|Composer|Arranger|Lyricist|Copyright):(?<value>[^\n]+)$")) {
     string label=credit.Groups["label"].Value.ToLowerInvariant();
     lines.Add((label=="artist"?"艺人":label=="composer"?"作曲":label=="arranger"?"编曲":label=="lyricist"?"作词":"版权")+
      "："+credit.Groups["value"].Value.Trim());
    }
    var suppliedWords=Regex.Match(beatChart.SourceText??String.Empty,
     @"Words supplied with the score:\r?\n(?<words>.*?)\r?\nBeat positions and durations come from the score",
     RegexOptions.Singleline);
    if(suppliedWords.Success)lines.Add("乐谱附带歌词："+suppliedWords.Groups["words"].Value.Trim());
    if(!String.IsNullOrWhiteSpace(beatChart.PercussionSourceNotice)) {
     lines.Add("打击乐来源说明："+ChinesePercussionSourceNotice(beatChart.PercussionSourceNotice));
     if(beatChart.PlaybackTempos.Count==0)
      lines.Add("未找到书面速度；播放使用练习速度设置");
    }
   }
   else if(document!=null) {
    if(includeIdentity&&!String.IsNullOrWhiteSpace(document.Title))lines.Add(document.Title);
    foreach(Match info in Regex.Matches((sourceBox.Text??String.Empty).Replace("\r",String.Empty),
     @"(?im)^[ \t]*(?<label>Key|Time signature|Tempo)\s*[:=](?<value>[^\n]+)$")) {
     string label=info.Groups["label"].Value.ToLowerInvariant();
     string value=info.Groups["value"].Value.Trim();
     lines.Add((label=="key"?"调":label=="tempo"?"速度":"拍号")+
      "："+(label=="key"?ChineseKeySignature(value):value));
    }
    foreach(string capo in PositiveCapoLines(sourceBox.Text))lines.Add(ChineseCapoLine(capo));
   }
   return String.Join("。",lines.ToArray());
  }
  private static string ChinesePercussionSourceNotice(string notice) {
   if(notice=="Possible right/left hand or sticking text was found in readable MusicXML fields; inspect the affected beats and source text.")
    return "在可读的 MusicXML 字段中发现可能的左右手或击法文字；请检查受影响的拍与来源文本。";
   if(notice=="No right/left sticking labels were found in readable MusicXML note or text fields.")
    return "在可读的 MusicXML 音符或文本字段中未找到左右手击法标记。";
   return notice;
  }
  private static string ChineseCapoLine(string capo) {
   var match=Regex.Match(capo??String.Empty,@"Capo at fret (\d+)",RegexOptions.IgnoreCase);
   return match.Success?"变调夹在第"+match.Groups[1].Value+"品。":capo;
  }
  private static string ItalianPedalState(string value) {
   if(String.Equals(value,"pedal released",StringComparison.OrdinalIgnoreCase))return "rilasciato";
   if(String.Equals(value,"sustain pedal held",StringComparison.OrdinalIgnoreCase))return "pedale di risonanza abbassato";
   if(String.Equals(value,"Pedal continuing",StringComparison.OrdinalIgnoreCase))return "pedale ancora abbassato";
   var match=Regex.Match(value??String.Empty,@"^Pedal continuing on staff (.+)$",RegexOptions.IgnoreCase);
   return match.Success?"pedale ancora abbassato sul rigo "+match.Groups[1].Value:ItalianNotationContext(value);
  }
  private static string ItalianNotationContext(string value,string keySignature=null) {
   if(String.IsNullOrWhiteSpace(value))return value;
   string result=value;
   var terms=new[]{
    new[]{@"\bContinuing dynamic on staff (\d+)","Dinamica ancora in corso sul rigo $1"},
    new[]{@"\bContinuing trill on staff (\d+)","Trillo ancora in corso sul rigo $1"},
    new[]{@"\bContinuing (crescendo|diminuendo) on staff (\d+)","$1 ancora in corso sul rigo $2"},
    new[]{@"\bkey signature\b","armatura di chiave"},
    new[]{@"\blast written dynamic\b","ultima dinamica scritta"},
    new[]{@"\bprinted octave shift up, size (\d+) on staff (\d+)","spostamento d'ottava scritto verso l'alto, ampiezza $1 sul rigo $2"},
    new[]{@"\bprinted octave shift down, size (\d+) on staff (\d+)","spostamento d'ottava scritto verso il basso, ampiezza $1 sul rigo $2"},
    new[]{@"\bhairpin in progress\b","forcella in corso"},
    new[]{@"\bStaff (\d+)\b","Rigo $1"},
    new[]{@"\bstaff (\d+)\b","rigo $1"},
    new[]{@"\bvoice (\d+)\b","voce $1"},
    new[]{@"\bdynamic\b","dinamica"},
    new[]{@"\btrill begins\b","inizio del trillo"},
    new[]{@"\btrill ends\b","fine del trillo"},
    new[]{@"\bornament notes are not synthesized\b","le note dell'ornamento non vengono sintetizzate"},
    new[]{@"\bin progress\b","in corso"},
    new[]{@"\bbegins\b","inizia"},
    new[]{@"\bends\b","termina"},
    new[]{@"\binstrument transposition\b","trasposizione dello strumento"},
    new[]{@"\binstrument\b","strumento"}
   };
   foreach(var term in terms)result=Regex.Replace(result,term[0],term[1],RegexOptions.IgnoreCase);
   if(!String.IsNullOrWhiteSpace(keySignature))result=result.Replace(keySignature,ItalianMusicReadout.KeySignature(keySignature));
   return result;
  }
  private static string ChinesePedalState(string value) {
   if(String.Equals(value,"pedal released",StringComparison.OrdinalIgnoreCase))return "踏板已松开";
   if(String.Equals(value,"sustain pedal held",StringComparison.OrdinalIgnoreCase))return "延音踏板踩下";
   if(String.Equals(value,"Pedal continuing",StringComparison.OrdinalIgnoreCase))return "踏板继续踩下";
   var match=Regex.Match(value??String.Empty,@"^Pedal continuing on staff (.+)$",RegexOptions.IgnoreCase);
   return match.Success?"踏板在第"+match.Groups[1].Value+"谱表上继续踩下":ChineseNotationContext(value);
  }
  private static string ChineseKeySignature(string source) { return StaffNotation.ChineseKeySignatureText(source); }
  private static string ChineseNotationContext(string value,string keySignature=null) {
   if(String.IsNullOrWhiteSpace(value))return value;
   string result=value;
   var terms=new[]{
    new[]{@"\bContinuing crescendo on staff (\d+)","第$1谱表上的渐强继续"},
    new[]{@"\bContinuing diminuendo on staff (\d+)","第$1谱表上的渐弱继续"},
    new[]{@"\bContinuing dynamic on staff (\d+)","第$1谱表上的力度继续"},
    new[]{@"\bContinuing trill on staff (\d+)","第$1谱表上的颤音继续"},
    new[]{@"\bkey signature\b","调号"},
    new[]{@"\blast written dynamic\b","上一个书面力度"},
    new[]{@"\bprinted octave shift up, size (\d+) on staff (\d+)","书面八度上移，幅度$1，第$2谱表"},
    new[]{@"\bprinted octave shift down, size (\d+) on staff (\d+)","书面八度下移，幅度$1，第$2谱表"},
    new[]{@"\bhairpin in progress\b","渐强渐弱记号进行中"},
    new[]{@"\bcrescendo\b","渐强"},
    new[]{@"\bdiminuendo\b","渐弱"},
    new[]{@"\bStaff (\d+)\b","第$1谱表"},
    new[]{@"\bstaff (\d+)\b","第$1谱表"},
    new[]{@"\bvoice (\d+)\b","第$1声部"},
    new[]{@"\bdynamic\b","力度"},
    new[]{@"\btrill begins\b","颤音开始"},
    new[]{@"\btrill ends\b","颤音结束"},
    new[]{@"\bornament notes are not synthesized\b","装饰音符不合成发声"},
    new[]{@"\bin progress\b","进行中"},
    new[]{@"\bbegins\b","开始"},
    new[]{@"\bends\b","结束"},
    new[]{@"\binstrument transposition\b","乐器移调"},
    new[]{@"\binstrument\b","乐器"}
   };
   foreach(var term in terms)result=Regex.Replace(result,term[0],term[1],RegexOptions.IgnoreCase);
   if(!String.IsNullOrWhiteSpace(keySignature))result=result.Replace(keySignature,ChineseKeySignature(keySignature));
   return result;
  }
  private void AppendChineseBeatPerformance(StringBuilder text,int index) {
   var step=beatChart.Beats[index];var performance=new List<string>();string existing=text.ToString();
   if(!String.IsNullOrWhiteSpace(step.CurrentWrittenKeySignature)&&existing.IndexOf("调号",StringComparison.OrdinalIgnoreCase)<0)
    performance.Add("调号："+ChineseKeySignature(step.CurrentWrittenKeySignature)+"。");
   if(step.WrittenMeterNumerator>0&&step.WrittenMeterDenominator>0) {
    string meter=step.WrittenMeterNumerator+"/"+step.WrittenMeterDenominator;
    if(existing.IndexOf("拍号："+meter,StringComparison.OrdinalIgnoreCase)<0)
     performance.Add("拍号："+meter+"。");
   }
   if(!beatChart.TimingIsInferred&&step.PlaybackQuarter>=0) {
    var tempo=beatChart.PlaybackTempos.Where(t=>t.Bpm>0&&t.Quarter>=0&&t.Quarter<=step.PlaybackQuarter+0.000001)
     .OrderBy(t=>t.Quarter).LastOrDefault();
    if(tempo!=null)performance.Add("本位置乐谱速度："+tempo.Bpm.ToString("0.##",CultureInfo.InvariantCulture)+" BPM。");
   }
   var measure=beatChart.PlaybackMeasures.FirstOrDefault(m=>m.FirstStep<=index&&index<m.AfterStep);
   if(measure!=null) {
    if(measure.RepeatStart)performance.Add("反复从本小节开始。");
    if(measure.RepeatEnd)performance.Add("反复在本小节后结束。反复段落演奏"+measure.RepeatCount+"遍。");
    if(measure.EndingPasses.Count>0)performance.Add("替代结尾，适用于第"+String.Join("、",measure.EndingPasses)+"遍。");
    var form=measure.Form;
    if(form!=null) {
     if(form.Segno!=null)performance.Add("本小节有Segno记号。");
     if(form.Coda!=null)performance.Add("本小节有Coda记号。");
     if(form.DaCapo)performance.Add("本小节有Da Capo。");
     if(form.DalSegno!=null)performance.Add("本小节有Dal Segno。");
     if(form.ToCoda!=null)performance.Add("本小节有To Coda。");
     if(form.Fine)performance.Add("本小节有Fine。");
     if(form.Unresolved)performance.Add("书面跳跃需人工判断。");
    }
   }
   if(performance.Count>0)text.Append("\r\n演奏信息：\r\n").Append(String.Join("\r\n",performance));
  }
  private void AppendItalianBeatPerformance(StringBuilder text,int index) {
   var step=beatChart.Beats[index];var performance=new List<string>();string existing=text.ToString();
   if(!String.IsNullOrWhiteSpace(step.CurrentWrittenKeySignature)&&existing.IndexOf("armatura di chiave",StringComparison.OrdinalIgnoreCase)<0&&existing.IndexOf("Tonalità scritta",StringComparison.OrdinalIgnoreCase)<0)
    performance.Add("Armatura di chiave: "+ItalianMusicReadout.KeySignature(step.CurrentWrittenKeySignature)+".");
   if(step.WrittenMeterNumerator>0&&step.WrittenMeterDenominator>0) {
    string meter=step.WrittenMeterNumerator+"/"+step.WrittenMeterDenominator;
    if(existing.IndexOf("indicazione di tempo: "+meter,StringComparison.OrdinalIgnoreCase)<0)
     performance.Add("Indicazione di tempo: "+meter+".");
   }
   if(!beatChart.TimingIsInferred&&step.PlaybackQuarter>=0) {
    var tempo=beatChart.PlaybackTempos.Where(t=>t.Bpm>0&&t.Quarter>=0&&t.Quarter<=step.PlaybackQuarter+0.000001)
     .OrderBy(t=>t.Quarter).LastOrDefault();
    if(tempo!=null)performance.Add("Tempo della partitura qui: "+tempo.Bpm.ToString("0.##",CultureInfo.InvariantCulture)+" BPM.");
   }
   var measure=beatChart.PlaybackMeasures.FirstOrDefault(m=>m.FirstStep<=index&&index<m.AfterStep);
   if(measure!=null) {
    if(measure.RepeatStart)performance.Add("La ripetizione inizia in questa battuta.");
    if(measure.RepeatEnd)performance.Add("La ripetizione termina dopo questa battuta. Suona la sezione ripetuta "+measure.RepeatCount+" volte.");
    if(measure.EndingPasses.Count>0)performance.Add("Finale alternativo per il passaggio "+String.Join(", ",measure.EndingPasses)+".");
    var form=measure.Form;
    if(form!=null) {
     if(form.Segno!=null)performance.Add("Segno in questa battuta.");
     if(form.Coda!=null)performance.Add("Coda in questa battuta.");
     if(form.DaCapo)performance.Add("Da Capo in questa battuta.");
     if(form.DalSegno!=null)performance.Add("Dal Segno in questa battuta.");
     if(form.ToCoda!=null)performance.Add("Al Coda in questa battuta.");
     if(form.Fine)performance.Add("Fine in questa battuta.");
     if(form.Unresolved)performance.Add("Il salto scritto richiede un'interpretazione manuale.");
    }
   }
   if(performance.Count>0)text.Append("\r\nInformazioni sull'esecuzione:\r\n").Append(String.Join("\r\n",performance));
  }
  private static bool SameContextNote(PlaybackNote a,PlaybackNote b) {
   return a.Midi==b.Midi&&a.SourceStaff==b.SourceStaff&&a.SourceVoice==b.SourceVoice&&a.StringIndex==b.StringIndex;
  }
 }
}
