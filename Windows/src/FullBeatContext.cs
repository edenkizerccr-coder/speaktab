using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Globalization;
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
   detailBox.AccessibleName=explicitFullBeatDetails?"Beat attributes":full?"Full description of current beat":CompactPairsActive?"Compact string-fret explanation":"Concise explanation of current notes";
   if(full){string text=FullBeatDescription(SelectedGlobalIndex());if(detailBox.Text!=text)detailBox.Text=text;}
  }
  private string FullBeatDescription(int index) {
   if(index<0||index>=PositionCount())return String.Empty;
   bool concise=conciseReading,compact=compactReading;
   var lines=new List<string>();
   try {
    conciseReading=false;compactReading=false;
    for(int i=TimeStart(index);i<=TimeEnd(index);i++){
     foreach(string line in FormatPracticePosition(i).Split(new[]{"\r\n","\n"},StringSplitOptions.RemoveEmptyEntries))
      if(!lines.Contains(line))lines.Add(line);
     if(beatChart!=null && String.IsNullOrEmpty(beatChart.Beats[i].LyricWordContext) &&
        (IsGuitarProPath(currentPath??"") || IsGuitarProPath("score"+savedSourceExtension))){
      string word=GuitarProLyricWords.Infer(beatChart,i);
      if(word!=null && !lines.Contains("Likely word: "+word+"."))lines.Add("Likely word: "+word+".");
     }
     if(beatChart!=null&&!String.IsNullOrWhiteSpace(beatChart.Beats[i].LyricWordContext))
      foreach(string line in beatChart.Beats[i].LyricWordContext.Split(new[]{"\r\n","\n"},StringSplitOptions.RemoveEmptyEntries))
       if(!lines.Contains(line))lines.Add(line);
    }
   } finally {conciseReading=concise;compactReading=compact;}
   var text=new StringBuilder();
   if(TimeStart(index)==0) {
    string opening=OpeningScoreSignatures();
    if(opening.Length>0)text.Append(opening).Append(".\r\n");
   }
   text.Append(ReaderBeatText(String.Join("\r\n", lines)));
   if(beatChart==null){AppendOpeningSourcePatterns(text,index);return text.ToString();}
   var current=beatChart.Beats[index];double now=current.PlaybackQuarter;
   var through=beatChart.Beats.Take(TimeEnd(index)+1).ToList();
   var pedal=through.LastOrDefault(b=>!String.IsNullOrWhiteSpace(b.PedalState));
   if(pedal!=null)text.Append("\r\nCurrent pedal: ").Append(ReaderNotation(pedal.PedalState)).Append(".");
   var notation=beatChart.Beats.Skip(TimeStart(index)).Take(TimeEnd(index)-TimeStart(index)+1)
    .Select(b => ReaderNotation(b.NotationContext))
    .Where(s=>!String.IsNullOrWhiteSpace(s)).Distinct().ToArray();
   if(notation.Length>0)text.Append("\r\nWritten context: ").Append(String.Join("; ",notation)).Append(".");
   var tuplets=beatChart.Beats.Skip(TimeStart(index)).Take(TimeEnd(index)-TimeStart(index)+1)
    .SelectMany(b=>b.PlaybackNotes.Where(n=>n.TupletActual>0&&n.TupletNormal>0&&n.TupletActual!=n.TupletNormal)
     .Select(n=>n.TupletActual+":"+n.TupletNormal)
     .Concat(b.PlaybackRests.Where(r=>r.TupletActual>0&&r.TupletNormal>0&&r.TupletActual!=r.TupletNormal)
      .Select(r=>r.TupletActual+":"+r.TupletNormal)))
    .Distinct().ToArray();
   foreach(string ratio in tuplets)
    if(!lines.Any(line=>line.IndexOf("tuplet "+ratio,StringComparison.OrdinalIgnoreCase)>=0))
     text.Append("\r\nTuplet context: ").Append(ratio).Append(".");
   if(beatChart.TimingIsInferred||now<0) {
    text.Append("\r\nTiming is unverified; continuing notes and rests are not inferred.");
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
     string label=note.StringIndex>=0?"String "+(note.StringIndex+1)+": ":StaffNotation.Label(beatChart,current.Bar,note.SourceStaff,note.SourceVoice);
     string fingering="";
     if(note.StringIndex>=0&&earlier.Frets!=null&&note.StringIndex<earlier.Frets.Length&&earlier.Frets[note.StringIndex]>=0)
      fingering=earlier.Frets[note.StringIndex]==0?", open":", fret "+earlier.Frets[note.StringIndex];
     bool writtenTie=beatChart.Beats.Skip(TimeStart(index)).Take(TimeEnd(index)-TimeStart(index)+1).Any(b=>b.PlaybackNotes.Any(n=>n.Tie&&SameContextNote(n,note)));
     continuing.Add(label+ReadingPitch(note,true)+fingering+", held from measure "+earlier.Bar+", "+duration.ToString("0.###",CultureInfo.InvariantCulture)+" beats total"+(writtenTie?", tied":"")+".");
    }
    foreach(var rest in earlier.PlaybackRests) {
     if(rest.Duration<=0||earlier.PlaybackQuarter+rest.Duration<=now+0.000001)continue;
     string key="rest|"+rest.SourceStaff+"|"+rest.SourceVoice;
     if(seen.Add(key))continuing.Add(StaffNotation.Label(beatChart,current.Bar,rest.SourceStaff,rest.SourceVoice)+"written rest continuing from measure "+earlier.Bar+"; total "+rest.Duration.ToString("0.###",CultureInfo.InvariantCulture)+" quarter-note beats.");
    }
   }
   if(continuing.Count>0) {
    string heldText=String.Join("\r\n",continuing.ToArray());
    text.Append("\r\nStill in progress at this position:\r\n")
     .Append(ReaderBeatText(heldText));
   }
   bool currentChord=beatChart.Beats.Skip(TimeStart(index)).Take(TimeEnd(index)-TimeStart(index)+1).Any(b=>!String.IsNullOrWhiteSpace(b.ChordName));
   if(!currentChord) {
    var chord=beatChart.Beats.Take(TimeStart(index)).LastOrDefault(b=>!String.IsNullOrWhiteSpace(b.ChordName));
    if(chord!=null)text.Append("\r\nLast written chord: ").Append(chord.ChordName)
     .Append(NashvilleForChord(beatChart.Beats.IndexOf(chord),chord.ChordName))
     .Append(" (measure ").Append(chord.Bar).Append(").");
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
    foreach(var pattern in WrittenPatterns.Read(source))patterns.Add(pattern.Describe().Trim());
    foreach(var picking in WrittenPatterns.ReadPicking(source))patterns.Add(picking.Trim());
    sourcePatternSummary=String.Join("\r\n\r\n",patterns.Distinct(StringComparer.OrdinalIgnoreCase));
   }
   if(!String.IsNullOrWhiteSpace(sourcePatternSummary))
    text.Append("\r\nWritten source pattern, shown at the opening position: The source has not assigned this guidance to the selected beat or part.\r\n")
     .Append(sourcePatternSummary);
  }
  private void AppendBeatPerformance(StringBuilder text,int index) {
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
  private static bool SameContextNote(PlaybackNote a,PlaybackNote b) {
   return a.Midi==b.Midi&&a.SourceStaff==b.SourceStaff&&a.SourceVoice==b.SourceVoice&&a.StringIndex==b.StringIndex;
  }
 }
}
