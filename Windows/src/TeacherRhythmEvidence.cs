using System;using System.Linq;using System.Text;using System.Collections.Generic;using System.Globalization;
namespace AccessibleGuitarTabReader {
 public sealed partial class ReaderForm {
  static bool SameTieNote(PlaybackNote a,PlaybackNote b){return a.Midi==b.Midi&&a.StringIndex==b.StringIndex&&String.Equals(a.SourceStaff??"",b.SourceStaff??"",StringComparison.Ordinal)&&String.Equals(a.SourceVoice??"",b.SourceVoice??"",StringComparison.Ordinal);}
  public static string TeacherDurationName(double value){
   double[] values={.125,.25,.375,.5,.75,1,1.5,2,3,4};string[] names={"one thirty-second note","one sixteenth note","one dotted sixteenth note","one eighth note","one dotted eighth note","one quarter note","one dotted quarter note","one half note","one dotted half note","one whole note"};
   for(int i=0;i<values.Length;i++)if(Math.Abs(value-values[i])<.0000001)return names[i];
   return value.ToString("0.######",CultureInfo.InvariantCulture)+" quarter-note beats";
  }
  private string TieDurationEvidence(int index){
   if(beatChart==null||index<0||index>=beatChart.Beats.Count)return "";var result=new StringBuilder();
   foreach(var current in beatChart.Beats[index].PlaybackNotes){
    if(!current.Tie&&!current.TieStart)continue;
    int head=index;PlaybackNote first=current;bool complete=true;int guard=0;
    while(first.Tie&&guard++<10000){
     var candidates=new List<Tuple<int,PlaybackNote>>();
     for(int i=head-1;i>=0;i--){var step=beatChart.Beats[i];if(step.PlaybackQuarter<0)continue;foreach(var n in step.PlaybackNotes)if(n.TieStart&&SameTieNote(first,n)&&n.Duration>0&&Math.Abs(step.PlaybackQuarter+n.Duration-beatChart.Beats[head].PlaybackQuarter)<.0000001)candidates.Add(Tuple.Create(i,n));}
     if(candidates.Count!=1){complete=false;break;}head=candidates[0].Item1;first=candidates[0].Item2;
    }
    if(guard>=10000)complete=false;
    int at=head,count=1;PlaybackNote note=first;double total=note.Duration;var segments=new List<string>{TeacherDurationName(note.Duration)};guard=0;
    while(note.TieStart&&guard++<10000){
     double nextTime=beatChart.Beats[at].PlaybackQuarter+note.Duration;var candidates=new List<Tuple<int,PlaybackNote>>();
     for(int i=at+1;i<beatChart.Beats.Count;i++){var step=beatChart.Beats[i];if(step.PlaybackQuarter>nextTime+.0000001)break;if(Math.Abs(step.PlaybackQuarter-nextTime)>.0000001)continue;foreach(var n in step.PlaybackNotes)if(n.Tie&&SameTieNote(note,n)&&n.Duration>0)candidates.Add(Tuple.Create(i,n));}
     if(candidates.Count!=1){complete=false;break;}at=candidates[0].Item1;note=candidates[0].Item2;total+=note.Duration;count++;segments.Add(TeacherDurationName(note.Duration));
    }
    if(guard>=10000)complete=false;
    result.Append(" COMPUTED TIE EVIDENCE for ").Append(MusicReadingHelp.Note(current.Midi)).Append(": ");
    if(!complete||beatChart.Beats[head].PlaybackQuarter<0){result.Append("The complete tied chain cannot be established from the supplied events. Do not invent its start or total. ");continue;}
    result.Append(String.Join(" plus ",segments.ToArray())).Append(" = ").Append(total.ToString("0.######",CultureInfo.InvariantCulture)).Append(" quarter-note beats, the same total duration as ").Append(TeacherDurationName(total)).Append(". ").Append(count).Append(" written segments, ONE attack for this tie group at score timestamp ").Append(beatChart.Beats[head].PlaybackQuarter.ToString("0.######",CultureInfo.InvariantCulture)).Append(". Later segments continue without a fresh attack. This duration equivalence does not move the onset or rewrite the source notation. ");
   }
   return result.ToString();
  }
 }
}
