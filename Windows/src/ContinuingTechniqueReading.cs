using System;using System.Collections.Generic;using System.Linq;using System.Text.RegularExpressions;
namespace AccessibleGuitarTabReader {
 public sealed partial class ReaderForm {
  private BeatChart continuingChart;private string[] continuingRows;private bool continuingData;
  private sealed class MarkSpan {public string Lane,Mark;public int StringIndex;public double Start,End;public int First,Last;}
  private void PrepareContinuingTechniques(){
   if(ReferenceEquals(continuingChart,beatChart)&&continuingRows!=null&&continuingRows.Length==beatChart.Beats.Count)return;
   continuingChart=beatChart;continuingData=false;if(beatChart==null){continuingRows=null;return;}continuingRows=new string[beatChart.Beats.Count];var spans=new List<MarkSpan>();
   for(int i=0;i<beatChart.Beats.Count;i++){var b=beatChart.Beats[i];foreach(var n in b.PlaybackNotes)foreach(string mark in (n.SustainedTechniques??"").Split(',').Where(x=>x.Length>0)){
    continuingData=true;
    // Let ring has no written damping endpoint and stays out of ordinary
    // reading. Palm mute is handled below as an attack flag, not a span
    // derived from note duration. Full details retain both source marks.
    if(String.Equals(mark.Trim(),"let ring",StringComparison.OrdinalIgnoreCase)||
       String.Equals(mark.Trim(),"palm mute",StringComparison.OrdinalIgnoreCase)){
     continue;
    }
    string lane="staff "+(String.IsNullOrWhiteSpace(n.SourceStaff)?"1":n.SourceStaff)+", voice "+(n.SourceVoice??"1")+(n.StringIndex>=0?", string "+(n.StringIndex+1):"");spans.Add(new MarkSpan{Lane=lane,Mark=mark,StringIndex=n.StringIndex,Start=b.PlaybackQuarter,End=b.PlaybackQuarter+n.Duration,First=i,Last=i});}}
   foreach(var group in spans.GroupBy(x=>x.Lane+"|"+x.Mark)){MarkSpan run=null;foreach(var item in group.OrderBy(x=>x.Start)){if(run!=null&&item.Start<=run.End+.000001){run.End=Math.Max(run.End,item.End);run.Last=item.Last;}else{if(run!=null)AddContinuingRun(run);run=item;}}if(run!=null)AddContinuingRun(run);}
   // Guitar Pro supplies palm mute as a flag on each note. Its duration is
   // not a written stop point. Report changes only at an attacked note on
   // the same staff, voice and string, never at a rest or another beat.
   var palmState=new Dictionary<string,bool>();
   for(int i=0;i<beatChart.Beats.Count;i++){
    foreach(var group in beatChart.Beats[i].PlaybackNotes.Where(n=>n.StringIndex>=0&&!n.Tie)
     .GroupBy(n=>"staff "+(String.IsNullOrWhiteSpace(n.SourceStaff)?"1":n.SourceStaff)+", voice "+(n.SourceVoice??"1")+", string "+(n.StringIndex+1))){
     bool marked=group.Any(n=>(n.SustainedTechniques??"").Split(',').Any(mark=>String.Equals(mark.Trim(),"palm mute",StringComparison.OrdinalIgnoreCase)));
     bool wasMarked;
     if(!palmState.TryGetValue(group.Key,out wasMarked))wasMarked=false;
     if(marked!=wasMarked){
      int stringIndex=group.First().StringIndex;
      AddContinuingRow(i,marked?"Palm muted (string "+(stringIndex+1)+").":"Palm mute off (string "+(stringIndex+1)+").");
     }
     palmState[group.Key]=marked;
    }
   }
  }
  private void AddContinuingRow(int index,string value){continuingRows[index]+=(continuingRows[index]==null?"":" ")+value;}
  private void AddContinuingRun(MarkSpan span){
   string name=Char.ToUpperInvariant(span.Mark[0])+span.Mark.Substring(1);
   string scope=span.StringIndex>=0?" (string "+(span.StringIndex+1)+")":String.Empty;
   continuingRows[span.First]+=(continuingRows[span.First]==null?"":" ")+name+" starts"+scope+".";
   int end=span.Last+1;while(end<beatChart.Beats.Count&&beatChart.Beats[end].PlaybackQuarter<span.End-.000001)end++;
   if(end<beatChart.Beats.Count)continuingRows[end]+=(continuingRows[end]==null?"":" ")+name+" ends"+scope+" before this position.";
   else continuingRows[span.Last]+=" "+name+" ends"+scope+" after this note's written duration.";
  }
  private string ShortSourceInstructions(BeatStep step){
   string raw=RawSourceInstructions(step);if(explicitFullBeatDetails||beatChart==null)return raw;
   // Abbreviate generated dynamic labels only; the author's prose and full
   // explanation retain their exact words and the playback values are untouched.
   raw=Regex.Replace(raw,@"\bDynamics:\s*(fortississimo|fortissimo|forte|mezzo forte|mezzo piano|pianississimo|pianissimo|piano)\.",m=>{
    string name=m.Groups[1].Value.ToLowerInvariant();
    string symbol=name=="fortississimo"?"fff":name=="fortissimo"?"ff":name=="forte"?"f":name=="mezzo forte"?"mf":name=="mezzo piano"?"mp":name=="pianississimo"?"ppp":name=="pianissimo"?"pp":"p";
    return symbol+".";
   },RegexOptions.IgnoreCase);
   if(Regex.IsMatch(raw,@"\b(?:do not play again|don.t play again|tied continuation|tie continuation|tied from previous|parenthesized TAB)\b",RegexOptions.IgnoreCase))raw=String.Empty;
   PrepareContinuingTechniques();if(!continuingData)return raw;
   raw=Regex.Replace(raw,@"\bBeat vibrato (?:Slight|Wide)\.?\s*","",RegexOptions.IgnoreCase).Trim();int index=beatChart.Beats.IndexOf(step);string combined=(raw+" "+(index<0?"":continuingRows[index])).Trim();return Loc.IsChinese?ChineseContinuingText(combined):combined;
  }
  // Display-time Chinese for the generated continuing-technique
  // sentences above. Author prose in the same string is untouched:
  // only the exact generated sentence shapes are rewritten.
  private static string ChineseContinuingText(string text){
   string result=text;
   result=Regex.Replace(result,@"Palm muted \(string (\d+)\)\.","手掌闷音（第$1弦）。",RegexOptions.IgnoreCase);
   result=Regex.Replace(result,@"Palm mute off \(string (\d+)\)\.","手掌闷音结束（第$1弦）。",RegexOptions.IgnoreCase);
   result=Regex.Replace(result,@"(?<mark>[A-Za-z][A-Za-z \-]*) starts \(string (?<n>\d+)\)\.",m=>ChineseMarkName(m.Groups["mark"].Value)+"开始（第"+m.Groups["n"].Value+"弦）。",RegexOptions.IgnoreCase);
   result=Regex.Replace(result,@"(?<mark>[A-Za-z][A-Za-z \-]*) ends \(string (?<n>\d+)\) before this position\.",m=>ChineseMarkName(m.Groups["mark"].Value)+"在此位置前结束（第"+m.Groups["n"].Value+"弦）。",RegexOptions.IgnoreCase);
   result=Regex.Replace(result,@"(?<mark>[A-Za-z][A-Za-z \-]*) ends \(string (?<n>\d+)\) after this note's written duration\.",m=>ChineseMarkName(m.Groups["mark"].Value)+"在该音书面时值后结束（第"+m.Groups["n"].Value+"弦）。",RegexOptions.IgnoreCase);
   result=Regex.Replace(result,@"(?<mark>[A-Za-z][A-Za-z \-]*) starts\.",m=>ChineseMarkName(m.Groups["mark"].Value)+"开始。",RegexOptions.IgnoreCase);
   result=Regex.Replace(result,@"(?<mark>[A-Za-z][A-Za-z \-]*) ends before this position\.",m=>ChineseMarkName(m.Groups["mark"].Value)+"在此位置前结束。",RegexOptions.IgnoreCase);
   result=Regex.Replace(result,@"(?<mark>[A-Za-z][A-Za-z \-]*) ends after this note's written duration\.",m=>ChineseMarkName(m.Groups["mark"].Value)+"在该音书面时值后结束。",RegexOptions.IgnoreCase);
   return result;
  }
  private static string ChineseMarkName(string mark){
   string name=(mark??"").Trim().ToLowerInvariant();
   if(name=="vibrato")return "颤音";
   if(name=="slight vibrato")return "轻颤音";
   if(name=="wide vibrato")return "宽颤音";
   if(name=="palm mute"||name=="palm muted")return "手掌闷音";
   if(name=="let ring")return "延音";
   if(name=="slide")return "滑音";
   if(name=="bend")return "推弦";
   if(name=="harmonic")return "泛音";
   if(name=="tap")return "点弦";
   if(name=="staccato")return "断音";
   if(name=="accent")return "重音";
   if(name=="hammer-on")return "击弦";
   if(name=="pull-off")return "勾弦";
   return mark.Trim();
  }
  private bool SuppressContinuingTechnique(string value){PrepareContinuingTechniques();return !explicitFullBeatDetails&&continuingData&&Regex.IsMatch(value.Trim(),@"^(?:(?:slight|wide) vibrato|palm mute(?:d)?|let ring)$",RegexOptions.IgnoreCase);}
  private static readonly Regex NavigationDynamic=new Regex(@"^(?<mark>p{1,3}|f{1,3}|mp|mf)\.(?:\s+|$)");
  private static string NamedDynamicCue(string symbol){
   string name;
   switch(symbol.ToLowerInvariant()){
    case "ppp":name="pianississimo";break;
    case "pp":name="pianissimo";break;
    case "p":name="piano";break;
    case "mp":name="mezzo piano";break;
    case "mf":name="mezzo forte";break;
    case "f":name="forte";break;
    case "ff":name="fortissimo";break;
    case "fff":name="fortississimo";break;
    default:name=symbol;break;
   }
   if(Loc.IsChinese){
    string zhName;
    switch(symbol.ToLowerInvariant()){
     case "ppp":zhName="极弱弱";break;
     case "pp":zhName="很弱";break;
     case "p":zhName="弱";break;
     case "mp":zhName="中弱";break;
     case "mf":zhName="中强";break;
     case "f":zhName="强";break;
     case "ff":zhName="很强";break;
     case "fff":zhName="极强强";break;
     default:zhName=name;break;
    }
    return "力度："+zhName+(String.Equals(zhName,symbol,StringComparison.OrdinalIgnoreCase)?"":" ("+symbol+")");
   }
   string label=AppLocale.Language=="it-IT"?"Dinamica: ":"Dynamic: ";
   return label+name+(String.Equals(name,symbol,StringComparison.OrdinalIgnoreCase)?"":" ("+symbol+")");
  }
  private static IEnumerable<string> StructuredDynamics(BeatStep step,string extension){
   string pattern;
   if(extension==".mscz"||extension==".mscx")pattern=@"\bStaff \d+ dynamic: (?<mark>[^.;\r\n]+)";
   else if(extension==".xml"||extension==".musicxml"||extension==".mxl")pattern=@"\bDynamic marking (?<mark>[^.;\r\n]+)";
   else yield break;
   foreach(Match match in Regex.Matches(step.SpokenText??String.Empty,pattern,RegexOptions.IgnoreCase))
    yield return NamedDynamicCue(match.Groups["mark"].Value);
  }
 }
}
