using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace AccessibleGuitarTabReader {
 public static class ChartQuestions {
  public static string Answer(string question, BeatChart chart, TabDocument tab, int selected) {
   if(Loc.IsChinese)return ChineseAnswer(question,chart,tab,selected);
   string q=(question??"").Trim();
   if(chart!=null && Regex.IsMatch(q,@"^(?:read |show |give me )?(?:all |the |complete )*(?:lyrics|source text|original text)[.!?]*$",RegexOptions.IgnoreCase))return chart.SourceText;
   Match measure=Regex.Match(q,@"\b(?:measure|bar)\s+(\d+|[a-z]+(?:[- ](?:one|two|three|four|five|six|seven|eight|nine))?)\b",RegexOptions.IgnoreCase);
   if(measure.Success) {
    int number=Number(measure.Groups[1].Value); if(number<1)return "Please give a measure number, for example measure eight.";
    var lines=new List<string>();
    if(chart!=null)foreach(var b in chart.Beats.Where(b=>b.Bar==number))lines.Add(b.Detail + (!String.IsNullOrWhiteSpace(b.LyricText) ? (b.LyricIsVocal ? " Full printed lyric line(s): " : " Text beneath notes: ") + b.LyricText : String.IsNullOrWhiteSpace(b.LyricCue) ? "" : (b.LyricIsVocal ? " Printed lyrics: " : " Text beneath note: ") + b.LyricCue));
    else if(tab!=null)foreach(var b in tab.Events.Where(b=>b.Measure==number))lines.Add(b.Detail);
    return lines.Count==0 ? "Measure "+number+" is not present in the loaded reading." : Notice(chart)+"Measure "+number+":\r\n"+String.Join("\r\n",lines.ToArray());
   }
   Match section=Regex.Match(q,@"\b(pre[- ]?chorus|chorus|verse|bridge|intro|outro|refrain)\b",RegexOptions.IgnoreCase);
   if(section.Success && !Regex.IsMatch(q,@"\b(word|lyric|chord)\b",RegexOptions.IgnoreCase)) {
    if(chart==null)return "This text tab has no imported section labels.";
    string wanted=section.Value.Replace("-","").Replace(" ","");
    var matches=chart.Beats.Where(b=>Regex.IsMatch((b.Section??"").Replace("-","").Replace(" ",""),@"\b"+Regex.Escape(wanted)+@"\b",RegexOptions.IgnoreCase)).ToList();
    if(matches.Count==0)return "The loaded chart has no labelled "+section.Value+". I cannot determine the section from the notes alone.";
    var text=new StringBuilder(Notice(chart)+section.Value+":\r\n");
    foreach(var group in matches.GroupBy(b=>b.Bar)) {text.Append("Measure ").Append(group.Key).Append(": ");var chords=group.Select(b=>b.ChordName).Where(c=>!String.IsNullOrWhiteSpace(c)).Distinct().ToArray();text.AppendLine(chords.Length>0 ? String.Join(" then ",chords) : String.Join(" ",group.Select(b=>b.SpokenText).ToArray()));}
    return text.ToString();
   }
   if(!Regex.IsMatch(q,@"\b(word|lyric|lyrics|syllable|mama|where.*come|where.*start)\b",RegexOptions.IgnoreCase))return null;
   if(chart==null)return "This tab has no chord-to-lyric alignment. Open a chord-and-lyric chart for word cues.";
   // Match the printed symbol itself. Number chords such as 5/7 are not fret
   // addresses here: they are compared only with names in the loaded chart.
   string target="";
   foreach(Match match in Regex.Matches(q,@"(?<symbol>[^\s,?!.]+)\s+chord\b",RegexOptions.IgnoreCase))
    if(HasPrintedChord(chart,match.Groups["symbol"].Value))target=match.Groups["symbol"].Value;
   if(target.Length==0){var match=Regex.Match(q,@"\b(?:start|play|to|does|with)\s+(?:the\s+)?(?:Nashville\s+)?(?<symbol>[^\s,?!.]+)",RegexOptions.IgnoreCase);
    if(match.Success&&HasPrintedChord(chart,match.Groups["symbol"].Value))target=match.Groups["symbol"].Value;}
   if(target.Length==0)return "Which printed chord? For example: What word does the 5/7 chord start on?";
   string anchor="";var quoted=Regex.Match(q,"[\"'‘“]([^\"'’”]+)[\"'’”]");if(quoted.Success)anchor=quoted.Groups[1].Value;
   if(anchor.Length==0) {var m=Regex.Match(q,@"\b(?:with|on)\s+([\p{L}]+)(?=\s+but|[,?.]|$)",RegexOptions.IgnoreCase);if(m.Success)anchor=m.Groups[1].Value;}
   int start=0;
   if(anchor.Length>0) {
    var found=chart.Beats.Select((b,i)=>new{b,i}).Where(x=>Regex.IsMatch(x.b.LyricCue??"",@"\b"+Regex.Escape(anchor)+@"\b",RegexOptions.IgnoreCase)).ToList();
    var upcoming=found.FirstOrDefault(x=>x.i>=Math.Max(0,selected));var chosen=upcoming??found.FirstOrDefault();
    if(chosen==null)return "I cannot find the word cue '"+anchor+"' in this loaded chart.";
    start=chosen.i+1;
   }
   var candidates=chart.Beats.Select((b,i)=>new{b,i}).Where(x=>x.i>=start && String.Equals(x.b.ChordName,target,StringComparison.OrdinalIgnoreCase) &&
    (x.i==0 || x.b.IsChange || !String.Equals(chart.Beats[x.i-1].ChordName,x.b.ChordName,StringComparison.OrdinalIgnoreCase))).ToList();
   if(section.Success)candidates=candidates.Where(x=>(x.b.Section??"").IndexOf(section.Value,StringComparison.OrdinalIgnoreCase)>=0).ToList();
   if(candidates.Count==0)return "No "+target+" chord change was found"+(anchor.Length>0 ? " after '"+anchor+"'" : "")+" in the loaded chart.";
   var output=new StringBuilder("From the printed chord-and-lyric alignment, not verified sung timing:\r\n");
   foreach(var x in candidates.Take(anchor.Length>0?1:8)) {string cue=(x.b.LyricCue??"").Trim();var word=Regex.Match(cue,@"\S+").Value;output.Append("Measure ").Append(x.b.Bar).Append(", ").Append(target).Append(": ");output.AppendLine(word.Length>0 ? "starts near '"+word+"'. Cue: "+cue : "the chart provides no reliable word cue at this change.");}
   if(anchor.Length==0 && candidates.Count>8)output.AppendLine("More matches follow. Name a section or an earlier word to narrow it down.");
   return Notice(chart)+output.ToString();
  }
  // Chinese counterpart of Answer: same matching logic, Chinese frames,
  // and per-beat lines composed from the typed fields (the stored Detail
  // text stays in its canonical English form).
  static string ChineseAnswer(string question, BeatChart chart, TabDocument tab, int selected) {
   string q=(question??"").Trim();
   if(chart!=null && Regex.IsMatch(q,@"^(?:read |show |give me )?(?:all |the |complete )*(?:lyrics|source text|original text)[.!?]*$",RegexOptions.IgnoreCase))return chart.SourceText;
   Match measure=Regex.Match(q,@"\b(?:measure|bar)\s+(\d+|[a-z]+(?:[- ](?:one|two|three|four|five|six|seven|eight|nine))?)\b",RegexOptions.IgnoreCase);
   if(measure.Success) {
    int number=Number(measure.Groups[1].Value); if(number<1)return "请给出小节号，例如 measure eight。";
    var lines=new List<string>();
    if(chart!=null)foreach(var b in chart.Beats.Where(b=>b.Bar==number))lines.Add(ChineseBeatLine(b));
    else if(tab!=null)foreach(var b in tab.Events.Where(b=>b.Measure==number))lines.Add(ChineseTabLine(b));
    return lines.Count==0 ? "已加载的读谱中没有第 "+number+" 小节。" : ChineseNotice(chart)+"第 "+number+" 小节：\r\n"+String.Join("\r\n",lines.ToArray());
   }
   Match section=Regex.Match(q,@"\b(pre[- ]?chorus|chorus|verse|bridge|intro|outro|refrain)\b",RegexOptions.IgnoreCase);
   if(section.Success && !Regex.IsMatch(q,@"\b(word|lyric|chord)\b",RegexOptions.IgnoreCase)) {
    if(chart==null)return "此文本六线谱没有导入的段落标签。";
    string wanted=section.Value.Replace("-","").Replace(" ","");
    var matches=chart.Beats.Where(b=>Regex.IsMatch((b.Section??"").Replace("-","").Replace(" ",""),@"\b"+Regex.Escape(wanted)+@"\b",RegexOptions.IgnoreCase)).ToList();
    if(matches.Count==0)return "已加载的谱中没有标为 "+section.Value+" 的段落。仅凭音符无法确定段落。";
    var text=new StringBuilder(ChineseNotice(chart)+section.Value+"：\r\n");
    foreach(var group in matches.GroupBy(b=>b.Bar)) {text.Append("第 ").Append(group.Key).Append(" 小节：");var chords=group.Select(b=>b.ChordName).Where(c=>!String.IsNullOrWhiteSpace(c)).Distinct().ToArray();text.AppendLine(chords.Length>0 ? String.Join(" 然后 ",chords) : String.Join(" ",group.Select(b=>ChineseBeatLine(b)).ToArray()));}
    return text.ToString();
   }
   if(!Regex.IsMatch(q,@"\b(word|lyric|lyrics|syllable|mama|where.*come|where.*start)\b",RegexOptions.IgnoreCase))return null;
   if(chart==null)return "此六线谱没有和弦与歌词的对齐。请打开和弦歌词谱以使用词语提示。";
   string target="";
   foreach(Match match in Regex.Matches(q,@"(?<symbol>[^\s,?!.]+)\s+chord\b",RegexOptions.IgnoreCase))
    if(HasPrintedChord(chart,match.Groups["symbol"].Value))target=match.Groups["symbol"].Value;
   if(target.Length==0){var match=Regex.Match(q,@"\b(?:start|play|to|does|with)\s+(?:the\s+)?(?:Nashville\s+)?(?<symbol>[^\s,?!.]+)",RegexOptions.IgnoreCase);
    if(match.Success&&HasPrintedChord(chart,match.Groups["symbol"].Value))target=match.Groups["symbol"].Value;}
   if(target.Length==0)return "哪个印出的和弦？例如：What word does the 5/7 chord start on?";
   string anchor="";var quoted=Regex.Match(q,"[\"'‘“]([^\"'’”]+)[\"'’”]");if(quoted.Success)anchor=quoted.Groups[1].Value;
   if(anchor.Length==0) {var m=Regex.Match(q,@"\b(?:with|on)\s+([\p{L}]+)(?=\s+but|[,?.]|$)",RegexOptions.IgnoreCase);if(m.Success)anchor=m.Groups[1].Value;}
   int start=0;
   if(anchor.Length>0) {
    var found=chart.Beats.Select((b,i)=>new{b,i}).Where(x=>Regex.IsMatch(x.b.LyricCue??"",@"\b"+Regex.Escape(anchor)+@"\b",RegexOptions.IgnoreCase)).ToList();
    var upcoming=found.FirstOrDefault(x=>x.i>=Math.Max(0,selected));var chosen=upcoming??found.FirstOrDefault();
    if(chosen==null)return "在已加载的谱中找不到词语提示“"+anchor+"”。";
    start=chosen.i+1;
   }
   var candidates=chart.Beats.Select((b,i)=>new{b,i}).Where(x=>x.i>=start && String.Equals(x.b.ChordName,target,StringComparison.OrdinalIgnoreCase) &&
    (x.i==0 || x.b.IsChange || !String.Equals(chart.Beats[x.i-1].ChordName,x.b.ChordName,StringComparison.OrdinalIgnoreCase))).ToList();
   if(section.Success)candidates=candidates.Where(x=>(x.b.Section??"").IndexOf(section.Value,StringComparison.OrdinalIgnoreCase)>=0).ToList();
   if(candidates.Count==0)return "未找到 "+target+" 和弦变化"+(anchor.Length>0 ? "（在“"+anchor+"”之后）" : "")+"。";
   var output=new StringBuilder("据印出的和弦与歌词对齐，非经核实的演唱时值：\r\n");
   foreach(var x in candidates.Take(anchor.Length>0?1:8)) {string cue=(x.b.LyricCue??"").Trim();var word=Regex.Match(cue,@"\S+").Value;output.Append("第 ").Append(x.b.Bar).Append(" 小节，").Append(target).Append("：");output.AppendLine(word.Length>0 ? "始于“"+word+"”附近。提示："+cue : "谱在此变化处未提供可靠词语提示。");}
   if(anchor.Length==0 && candidates.Count>8)output.AppendLine("后面还有更多匹配。说出段落或更早的词语可缩小范围。");
   return ChineseNotice(chart)+output.ToString();
  }
  static string ChineseNotice(BeatChart chart){return chart!=null && chart.TimingIsInferred ? "小节号为读谱推断的练习小节，非录音时值。\r\n" : "";}
  internal static string ChineseBeatLine(BeatStep b) {
   var parts=new List<string>();
   if(b.Beat==1&&!String.IsNullOrWhiteSpace(b.Section))parts.Add(ChineseNarrationText.LocalizeSectionLabel(b.Section.Trim()));
   Match beat=Regex.Match(b.SpokenText??String.Empty,@"\bbeat\s+\d+(?:\.\d+)?(?:\s+(?:and|e|a))?\b",RegexOptions.IgnoreCase);
   parts.Add(ChineseNarrationText.BeatLabel(beat.Success?beat.Value.ToLowerInvariant():"beat "+b.Beat));
   if(!String.IsNullOrWhiteSpace(b.ChordName))parts.Add("和弦："+b.ChordName);
   foreach(var note in b.PlaybackNotes) {
    string pitch=ItalianMusicReadout.PitchLabel(StaffNotation.WrittenPitch(note));
    string duration=StaffNotation.ChineseDurationPhrase(StaffNotation.WrittenDuration(note));
    if(note.StringIndex>=0)parts.Add((note.StringIndex+1)+"弦："+(note.Fret==0?"空弦":note.Fret+"品")+"，"+pitch+(duration.Length>0?"，"+duration:""));
    else parts.Add(pitch+(duration.Length>0?"，"+duration:""));
   }
   foreach(var rest in b.PlaybackRests)parts.Add("书面"+StaffNotation.ChineseDurationPhrase(StaffNotation.WrittenDuration(rest)));
   if(parts.Count<=1+(String.IsNullOrWhiteSpace(b.ChordName)?0:1))parts.Add("休止");
   string line=String.Join("；",parts.ToArray())+"。";
   if(!String.IsNullOrWhiteSpace(b.LyricText))line+=(b.LyricIsVocal?" 完整印出歌词行：":" 音符下方的文字：")+b.LyricText;
   else if(!String.IsNullOrWhiteSpace(b.LyricCue))line+=(b.LyricIsVocal?" 印出的歌词：":" 音符下方的文字：")+b.LyricCue;
   return line;
  }
  static string ChineseTabLine(TabEvent b) {
   var parts=new List<string>();
   parts.Add(ChineseNarrationText.BeatLabel("beat "+(b.EstimatedBeat>0?b.EstimatedBeat:1).ToString("0.##",System.Globalization.CultureInfo.InvariantCulture)));
   if(b.Frets!=null)for(int s=0;s<b.Frets.Length;s++)if(b.Frets[s]>=0)parts.Add((s+1)+"弦："+(b.Frets[s]==0?"空弦":b.Frets[s]+"品"));
   if(parts.Count==1)parts.Add("休止");
   return String.Join("；",parts.ToArray())+"。";
  }
  static string Notice(BeatChart chart){return chart!=null && chart.TimingIsInferred ? "Measure numbers use the reader's inferred practice bars, not recording timing.\r\n" : "";}
  static bool HasPrintedChord(BeatChart chart,string symbol){return chart!=null&&chart.Beats.Any(b=>String.Equals(b.ChordName,symbol,StringComparison.OrdinalIgnoreCase));}
  static int Number(string value){int n;if(Int32.TryParse(value,out n))return n;string[] units={"zero","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"};var words=value.ToLowerInvariant().Split(new[]{' ','-'},StringSplitOptions.RemoveEmptyEntries);n=0;foreach(var w in words){int i=Array.IndexOf(units,w);if(i>=0)n+=i;else if(w=="twenty")n+=20;else if(w=="thirty")n+=30;else if(w=="forty")n+=40;else if(w=="fifty")n+=50;else if(w=="sixty")n+=60;else if(w=="seventy")n+=70;else if(w=="eighty")n+=80;else if(w=="ninety")n+=90;else return -1;}return n;}
 }
}
