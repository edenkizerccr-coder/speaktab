using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace AccessibleGuitarTabReader {
 public static class ChartQuestions {
  public static string Answer(string question, BeatChart chart, TabDocument tab, int selected) {
   string q=(question??"").Trim();
   if(chart!=null && Regex.IsMatch(q,@"^(?:read |show |give me )?(?:all |the |complete )*(?:lyrics|source text|original text)[.!?]*$",RegexOptions.IgnoreCase))return chart.SourceText;
   Match measure=Regex.Match(q,@"\b(?:measure|bar)\s+(\d+|[a-z]+(?:[- ](?:one|two|three|four|five|six|seven|eight|nine))?)\b",RegexOptions.IgnoreCase);
   if(measure.Success) {
    int number=Number(measure.Groups[1].Value); if(number<1)return "Please give a measure number, for example measure eight.";
    var lines=new List<string>();
    bool audioGuide=chart!=null&&(!String.IsNullOrWhiteSpace(chart.AudioSourcePath)||(chart.AudioChordCues!=null&&chart.AudioChordCues.Count>0));
    if(audioGuide){
     for(int i=0;i<chart.Beats.Count;i++)if(chart.Beats[i].Bar==number){
      var b=chart.Beats[i];string chord=AudioChordAnalyzer.RoutineChordAt(chart,i),lyric=AudioChordAnalyzer.RoutineLyricsAt(chart,i);
      if(chord.Length==0 && String.IsNullOrWhiteSpace(lyric))continue;
      bool italian=AppLocale.Language=="it-IT";
      lines.Add((italian?"Movimento ":"Beat ")+b.Beat+"."+(chord.Length>0?" "+chord+".":"")+
       (lyric.Length>0?(italian?" Testo cantato: ":" Lyrics: ")+lyric:""));
     }
     if(lines.Count==0 && chart.Beats.Any(b=>b.Bar==number))
      return AppLocale.Language=="it-IT"?"Nessun cambio di accordo o testo in questa battuta.":"No chord changes or new lyrics in this measure.";
    }else if(chart!=null && chart.TimingIsInferred && chart.ChordLyricCueVersion>=1){
     bool italian=AppLocale.Language=="it-IT";
     for(int i=0;i<chart.Beats.Count;i++){
      var b=chart.Beats[i];
      if(b.Bar!=number)continue;
      var cues=new List<string>();
      if(!String.IsNullOrWhiteSpace(b.Section)&&(i==0||b.Section!=chart.Beats[i-1].Section))cues.Add(b.Section);
      if((i==0||b.IsChange)&&!String.IsNullOrWhiteSpace(b.ChordName))cues.Add(b.ChordName);
      if(!String.IsNullOrWhiteSpace(b.LyricCue))cues.Add(b.LyricCue);
      if(cues.Count>0)lines.Add((italian?"Movimento ":"Beat ")+b.Beat+". "+String.Join(". ",cues.ToArray()));
     }
     if(lines.Count==0 && chart.Beats.Any(b=>b.Bar==number))
      return italian?"Nessun cambio di accordo o testo in questa battuta.":"No chord changes or new lyrics in this measure.";
    }else if(chart!=null)foreach(var b in chart.Beats.Where(b=>b.Bar==number))lines.Add(b.Detail + (!String.IsNullOrWhiteSpace(b.LyricText) ? (b.LyricIsVocal ? " Full printed lyric line(s): " : " Text beneath notes: ") + b.LyricText : String.IsNullOrWhiteSpace(b.LyricCue) ? "" : (b.LyricIsVocal ? " Printed lyrics: " : " Text beneath note: ") + b.LyricCue));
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
  static string Notice(BeatChart chart){return chart!=null && chart.TimingIsInferred ? "Measure numbers use the reader's inferred practice bars, not recording timing.\r\n" : "";}
  static bool HasPrintedChord(BeatChart chart,string symbol){return chart!=null&&chart.Beats.Any(b=>String.Equals(b.ChordName,symbol,StringComparison.OrdinalIgnoreCase));}
  static int Number(string value){int n;if(Int32.TryParse(value,out n))return n;string[] units={"zero","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"};var words=value.ToLowerInvariant().Split(new[]{' ','-'},StringSplitOptions.RemoveEmptyEntries);n=0;foreach(var w in words){int i=Array.IndexOf(units,w);if(i>=0)n+=i;else if(w=="twenty")n+=20;else if(w=="thirty")n+=30;else if(w=="forty")n+=40;else if(w=="fifty")n+=50;else if(w=="sixty")n+=60;else if(w=="seventy")n+=70;else if(w=="eighty")n+=80;else if(w=="ninety")n+=90;else return -1;}return n;}
 }
}
