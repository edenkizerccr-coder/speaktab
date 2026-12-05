using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public sealed class WrittenPattern {
  public string Name, CountGrid, Directions;
  public string[] Counts;
  public string Describe() {
   var result=new StringBuilder(Name+"\r\n");
   result.AppendLine("Written count grid: "+CountGrid);
   bool aligned=Counts.Length==Directions.Length;
   result.AppendLine(aligned ? "Each written stroke is matched in sequence to the printed count grid." : "The text does not establish every stroke's timing. Directions below are in printed order; missing strokes or rests are not invented.");
   for(int i=0;i<Directions.Length;i++)result.AppendLine((aligned ? "Count "+Counts[i] : "Stroke "+(i+1))+": "+(Directions[i]=='D'?"Down":"Up")+" strum.");
   result.AppendLine("This is a written source pattern, not a four-beat practice count. Follow the source's stated placement; SpeakTab does not assign it to an individual beat.");
   return result.ToString();
  }
 }
 public static class WrittenPatterns {
  internal static string ItalianPatternName(string value) {
   return Regex.Replace(value??String.Empty,@"^Written strumming pattern (\d+)$","Schema di pennate $1",RegexOptions.IgnoreCase);
  }
  internal static string DescribeItalian(WrittenPattern pattern) {
   var result=new StringBuilder(ItalianPatternName(pattern.Name)); // Preserve source headings; translate only the generated default.
   result.Append("\r\nGriglia dei conteggi scritta: ").Append(pattern.CountGrid);
   bool aligned=pattern.Counts.Length==pattern.Directions.Length;
   result.Append(aligned
    ?"\r\nOgni pennata scritta corrisponde, in ordine, alla griglia dei conteggi."
    :"\r\nIl testo non stabilisce il tempo di ogni pennata. L'ordine qui sotto è quello stampato; non si inventano pennate o pause mancanti.");
   for(int i=0;i<pattern.Directions.Length;i++)
    result.Append("\r\n").Append(aligned?"Conteggio "+(pattern.Counts[i]=="and"?"e":pattern.Counts[i]):"Pennata "+(i+1))
     .Append(": pennata verso ").Append(pattern.Directions[i]=='D'?"il basso":"l'alto").Append(".");
   result.Append("\r\nQuesto è uno schema scritto nella fonte, non un conteggio di pratica in quattro tempi. Segui la posizione indicata dalla fonte; SpeakTab non lo assegna a un singolo movimento.");
   return result.ToString();
  }
  internal static string DescribePickingItalian(string value) {
   string result=value;
   var terms=new[]{
    new[]{"Written bridge picking pattern","Schema di pizzicato vicino al ponticello scritto nella fonte"},
    new[]{"Written picking pattern","Schema di pizzicato scritto nella fonte"},
    new[]{"Source says 6/8. Printed order below; exact note lengths and right-hand fingers are not supplied by this instruction.","La fonte indica 6/8. Segue l'ordine stampato; questa istruzione non specifica la durata esatta delle note né le dita della mano destra."},
    new[]{"Step 1: Bass note. The bass string depends on the chord; this instruction does not name it.","Passo 1: nota di basso. La corda dipende dall'accordo; questa istruzione non la nomina."},
    new[]{"Use only where the source assigns this pattern. This does not add notes or exact playback timing to the chord chart.","Usa lo schema solo dove lo indica la fonte. Questo non aggiunge note né una scansione esatta alla tabella degli accordi."}
   };
   foreach(var term in terms)result=result.Replace(term[0],term[1]);
   return Regex.Replace(result,@"Step (\d+): String (\d+)\.","Passo $1: corda $2.",RegexOptions.IgnoreCase);
  }
  internal static string ChinesePatternName(string value) {
   return Regex.Replace(value??String.Empty,@"^Written strumming pattern (\d+)$","书面扫弦模式$1",RegexOptions.IgnoreCase);
  }
  internal static string DescribeChinese(WrittenPattern pattern) {
   var result=new StringBuilder(ChinesePatternName(pattern.Name)); // Preserve source headings; translate only the generated default.
   result.Append("\r\n书面数拍网格：").Append(pattern.CountGrid);
   bool aligned=pattern.Counts.Length==pattern.Directions.Length;
   result.Append(aligned
    ?"\r\n每个书面扫弦按顺序对应印出的数拍网格。"
    :"\r\n文本未确定每个扫弦的时值。下面按印出顺序排列；不补写缺失的扫弦或休止。");
   for(int i=0;i<pattern.Directions.Length;i++)
    result.Append("\r\n").Append(aligned?"数拍 "+(pattern.Counts[i]=="and"?"和":pattern.Counts[i]):"第"+(i+1)+"个扫弦")
     .Append("：").Append(pattern.Directions[i]=='D'?"下扫弦":"上扫弦").Append("。");
   result.Append("\r\n这是书面来源模式，不是四拍练习数拍。请按来源注明的放置方式演奏；SpeakTab 不会把它指定给某一拍。");
   return result.ToString();
  }
  internal static string DescribePickingChinese(string value) {
   string result=value;
   var terms=new[]{
    new[]{"Written bridge picking pattern","书面近琴桥拨弦模式"},
    new[]{"Written picking pattern","书面拨弦模式"},
    new[]{"Source says 6/8. Printed order below; exact note lengths and right-hand fingers are not supplied by this instruction.","来源注明 6/8。下面按印出顺序排列；此指引未提供准确音长与右手手指。"},
    new[]{"Step 1: Bass note. The bass string depends on the chord; this instruction does not name it.","第1步：低音。低音弦取决于和弦；此指引未注明是哪根弦。"},
    new[]{"Use only where the source assigns this pattern. This does not add notes or exact playback timing to the chord chart.","仅在来源指定之处使用此模式。这不会给和弦表增加音符或准确演奏时值。"}
   };
   foreach(var term in terms)result=result.Replace(term[0],term[1]);
   return Regex.Replace(result,@"Step (\d+): String (\d+)\.","第$1步：第$2弦。",RegexOptions.IgnoreCase);
  }
  internal static string ChineseStrokeCue(string cue) {
   if(cue=="Downstrum")return "下扫弦";
   if(cue=="Upstrum")return "上扫弦";
   return cue; // Unknown marks are source data.
  }
  internal static string ItalianStrokeCue(string cue) {
   if(cue=="Downstrum")return "pennata verso il basso";
   if(cue=="Upstrum")return "pennata verso l'alto";
   return cue; // Unknown marks are source data.
  }
  internal static IEnumerable<string> StrokeCues(string marks) {
   foreach(string mark in (marks??String.Empty).Split(';')) {
    switch(mark.Trim()) {
     case "Downstroke":
     case "Downward brush": yield return "Downstrum"; break;
     case "Upstroke":
     case "Upward brush": yield return "Upstrum"; break;
     case "": break;
     default: yield return mark.Trim(); break;
    }
   }
  }
  internal static string WithoutStrokeLabel(string description,string marks) {
   return String.IsNullOrWhiteSpace(marks) ? description : description.Replace("; Written stroke: "+marks,String.Empty);
  }
  public static List<string> ReadPicking(string source) {
   var found=new List<string>();
   string text=(source??"").Replace("\r\n","\n").Replace('\r','\n');
   foreach(Match m in Regex.Matches(text,@"\bbass(?:\s+note)?\s*(?:(?:,?\s*then|followed\s+(?:by|be))\s*)?(?:strings?\s*)?((?:[1-6][ \t]+){2,}[1-6])\b",RegexOptions.IgnoreCase)) {
    string prefix=text.Substring(Math.Max(0,m.Index-100),Math.Min(100,m.Index));
    bool bridge=Regex.IsMatch(prefix,@"\bbridge\b[^.]*$",RegexOptions.IgnoreCase);
    string[] strings=Regex.Split(m.Groups[1].Value.Trim(),@"\s+");
    var description=new StringBuilder(bridge?"Written bridge picking pattern":"Written picking pattern");
    description.AppendLine();
    if(Regex.IsMatch(text,@"\b6\s*/\s*8\b"))description.AppendLine("Source says 6/8. Printed order below; exact note lengths and right-hand fingers are not supplied by this instruction.");
    description.AppendLine("Step 1: Bass note. The bass string depends on the chord; this instruction does not name it.");
    for(int i=0;i<strings.Length;i++)description.AppendLine("Step "+(i+2)+": String "+strings[i]+".");
    description.AppendLine("Use only where the source assigns this pattern. This does not add notes or exact playback timing to the chord chart.");
    found.Add(description.ToString());
   }
   return found;
  }
  public static List<WrittenPattern> Read(string source) {
   var found=new List<WrittenPattern>();string[] lines=(source??"").Replace('\u00a0',' ').Replace("\r\n","\n").Replace('\r','\n').Split('\n');
   for(int i=0;i<lines.Length;i++) {
    string grid=lines[i].Trim();
    if(!Regex.IsMatch(grid,@"^1\s+(?:[eEaA+&1234]\s*)+$") || !Regex.IsMatch(grid,@"\b2\b") || !Regex.IsMatch(grid,@"\b3\b") || !Regex.IsMatch(grid,@"\b4\b"))continue;
    int next=i+1;while(next<lines.Length && String.IsNullOrWhiteSpace(lines[next]))next++;
    if(next>=lines.Length || !Regex.IsMatch(lines[next].Trim(),@"^[DUdu\s]+$"))continue;
    string strokes=Regex.Replace(lines[next],@"\s","").ToUpperInvariant();if(strokes.Length<3)continue;
    string heading="Written strumming pattern "+(found.Count+1);
    for(int j=i-1;j>=Math.Max(0,i-12);j--)if(Regex.IsMatch(lines[j],@"\bstrum(?:ming|min)?\b",RegexOptions.IgnoreCase) && !Regex.IsMatch(lines[j],@"\bchords\b",RegexOptions.IgnoreCase)){heading=lines[j].Trim();break;}
    found.Add(new WrittenPattern{Name=heading,CountGrid=grid,Counts=Regex.Matches(grid,@"[1-4eaEA+&]").Cast<Match>().Select(m=>m.Value=="+"||m.Value=="&"?"and":m.Value.ToLowerInvariant()).ToArray(),Directions=strokes});
   }
   return found;
  }
 }
 public sealed class WrittenPatternsForm:EscapeDialog {
  public WrittenPatternsForm(string source):this(source,null) {}
  public WrittenPatternsForm(string source,BeatChart chart) {
   bool italian=AppLocale.Language=="it-IT";
   bool chinese=Loc.IsChinese;
   Text=italian?"Schemi per chitarra scritti nella fonte":chinese?"书面吉他模式":"Written guitar patterns";AccessibleName=Text;Size=new Size(850,650);MinimumSize=new Size(600,400);StartPosition=FormStartPosition.CenterParent;Font=new Font("Segoe UI",11);
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(12),ColumnCount=1,RowCount=4};layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,140));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));Controls.Add(layout);
   layout.Controls.Add(new Label{Text=italian?"Scegli uno schema di pizzicato o pennate scritto nella fonte, oppure una posizione di tablatura. I nomi degli accordi da soli non indicano uno schema.":chinese?"选择书面拨弦或扫弦模式，或一个六线谱位置。仅凭和弦名不能确定模式。":"Choose a written picking or strumming pattern, or a fret-tab position. Chord names alone are not a pattern.",AutoSize=true},0,0);
   var list=new ListBox{Dock=DockStyle.Fill,AccessibleName=italian?"Schemi scritti e posizioni della tablatura":chinese?"书面模式与六线谱位置":"Written patterns and picked tab positions",HorizontalScrollbar=true};layout.Controls.Add(list,0,1);
   var detail=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,AccessibleName=italian?"Spiegazione dello schema scritto":chinese?"书面模式说明":"Written pattern explanation",AccessibleRole=AccessibleRole.Text};layout.Controls.Add(detail,0,2);
   var answers=new List<string>();
   if(chart!=null)foreach(var beat in chart.Beats) {
    if(String.IsNullOrWhiteSpace(beat.WrittenStroke))continue;
    var time=Regex.Match(beat.SpokenText??"",@"\bbeat\s+\d+(?:\.\d+)?(?:\s+(?:and|e|a))?\b",RegexOptions.IgnoreCase);
    string location=italian?"Battuta "+beat.Bar+", movimento "+(time.Success?StaffNotation.NumericBeatLabel(time.Value).Substring(5):beat.Beat.ToString()):chinese?"第"+beat.Bar+"小节第"+(time.Success?StaffNotation.NumericBeatLabel(time.Value).Substring(5):beat.Beat.ToString())+"拍":"Measure "+beat.Bar+", "+(time.Success?time.Value:"beat "+beat.Beat);
    string cue=String.Join(chinese?"；":"; ",(italian?WrittenPatterns.StrokeCues(beat.WrittenStroke).Select(WrittenPatterns.ItalianStrokeCue):chinese?WrittenPatterns.StrokeCues(beat.WrittenStroke).Select(WrittenPatterns.ChineseStrokeCue):WrittenPatterns.StrokeCues(beat.WrittenStroke)).Distinct());
    list.Items.Add(location+" — "+cue);
    answers.Add(location+"\r\n"+cue+(chinese?"。":"."));
   }
   foreach(var p in WrittenPatterns.Read(source)){list.Items.Add((italian?"Pennate: "+WrittenPatterns.ItalianPatternName(p.Name):chinese?"扫弦："+WrittenPatterns.ChinesePatternName(p.Name):"Strumming: "+p.Name));answers.Add(italian?WrittenPatterns.DescribeItalian(p):chinese?WrittenPatterns.DescribeChinese(p):p.Describe());}
   foreach(string picking in WrittenPatterns.ReadPicking(source)){string answer=italian?WrittenPatterns.DescribePickingItalian(picking):chinese?WrittenPatterns.DescribePickingChinese(picking):picking;list.Items.Add(answer.Split(new[]{'\r','\n'})[0]);answers.Add(answer);}
   TabDocument tab=TabParser.Parse(source);
   foreach(var e in tab.Events){
    if(chinese){list.Items.Add("拨弦六线谱，第"+e.Measure+"小节，第"+e.Number+"个位置");
     var chineseDescription=new StringBuilder("拨弦六线谱，第"+e.Measure+"小节，第"+e.Number+"个位置（估计节奏）。");
     if(e.IsRest)chineseDescription.Append("\r\n休止。");
     else if(e.Frets!=null)for(int s=0;s<e.Frets.Length;s++)if(e.Frets[s]>=0)chineseDescription.Append("\r\n").Append(s+1).Append("弦，").Append(e.Frets[s]==0?"空弦":e.Frets[s]+"品").Append("。");
     chineseDescription.Append("\r\n弦与品的顺序为印出的顺序。仅凭文本间距无法确定准确节奏或右手手指。");
     answers.Add(chineseDescription.ToString());continue;}
    if(!italian){list.Items.Add("Picking tab, measure "+e.Measure+", position "+e.Number);answers.Add(e.SpokenText+"\r\n"+e.Detail+"\r\nPrinted string/fret order. Text spacing alone does not establish exact rhythm or right-hand fingers.");continue;}
    string location="Tablatura, battuta "+e.Measure+", posizione "+e.Number;
    list.Items.Add(location);
    var description=new StringBuilder(location+" (ritmo stimato).");
    if(e.IsRest)description.Append("\r\nPausa.");
    else if(e.Frets!=null)for(int s=0;s<e.Frets.Length;s++)if(e.Frets[s]>=0)description.Append("\r\nCorda ").Append(s+1).Append(", tasto ").Append(e.Frets[s]).Append(".");
    description.Append("\r\nL'ordine di corde e tasti è quello stampato. La spaziatura del testo, da sola, non stabilisce il ritmo esatto né le dita della mano destra.");
    answers.Add(description.ToString());
   }
   list.SelectedIndexChanged+=delegate {if(list.SelectedIndex>=0)detail.Text=answers[list.SelectedIndex];};
   list.KeyDown+=delegate(object sender,KeyEventArgs e){if(e.KeyCode==Keys.Enter){detail.Focus();detail.Select(0,0);e.SuppressKeyPress=true;}};
   if(list.Items.Count>0)list.SelectedIndex=0;else{list.Enabled=false;detail.Text=italian?"La fonte non contiene istruzioni esplicite di pizzicato sulle corde, pennate scritte, uno schema di conteggi e pennate o una tablatura a sei righe. Una tabella di accordi non è uno schema. Per una pagina web copiata, salva anche lo schema della lezione. Questa vista testuale non legge schemi presenti solo in immagini o video.":chinese?"来源中没有找到明确的低音/弦拨弦指引、书面扫弦、数拍与扫弦模式或六行品格六线谱。和弦表不是模式。如果是复制的网页，请把课程的模式与和弦表一起保存/复制。图片或仅视频中的模式无法由此文本视图读取。":"No explicit bass/string picking instruction, written stroke, count-and-D/U pattern or six-line fret tab was found in this source. A chord chart is not a pattern. For a copied webpage, save/copy the lesson's pattern as well as its chord chart. Images and video-only patterns are not read by this text-pattern view.";}
   var close=new Button{Text=italian?"&Chiudi":chinese?"关闭":"&Close",AutoSize=true,DialogResult=DialogResult.Cancel,AccessibleName=italian?"Chiudi gli schemi scritti":chinese?"关闭书面模式":"Close written patterns"};layout.Controls.Add(close,0,3);CancelButton=close;Shown+=delegate{if(list.Enabled)list.Focus();else detail.Focus();};
  }
 }
}
