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
   Text="Written guitar patterns";AccessibleName=Text;Size=new Size(850,650);MinimumSize=new Size(600,400);StartPosition=FormStartPosition.CenterParent;Font=new Font("Segoe UI",11);
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(12),ColumnCount=1,RowCount=4};layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,140));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));Controls.Add(layout);
   layout.Controls.Add(new Label{Text="Choose a written picking or strumming pattern, or a fret-tab position. Chord names alone are not a pattern.",AutoSize=true},0,0);
   var list=new ListBox{Dock=DockStyle.Fill,AccessibleName="Written patterns and picked tab positions",HorizontalScrollbar=true};layout.Controls.Add(list,0,1);
   var detail=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,AccessibleName="Written pattern explanation",AccessibleRole=AccessibleRole.Text};layout.Controls.Add(detail,0,2);
   var answers=new List<string>();
   if(chart!=null)foreach(var beat in chart.Beats) {
    if(String.IsNullOrWhiteSpace(beat.WrittenStroke))continue;
    var time=Regex.Match(beat.SpokenText??"",@"\bbeat\s+\d+(?:\.\d+)?(?:\s+(?:and|e|a))?\b",RegexOptions.IgnoreCase);
    string location="Measure "+beat.Bar+", "+(time.Success?time.Value:"beat "+beat.Beat);
    string cue=String.Join("; ",WrittenPatterns.StrokeCues(beat.WrittenStroke).Distinct());
    list.Items.Add(location+" — "+cue);
    answers.Add(location+"\r\n"+cue+".");
   }
   foreach(var p in WrittenPatterns.Read(source)){list.Items.Add("Strumming: "+p.Name);answers.Add(p.Describe());}
   foreach(string picking in WrittenPatterns.ReadPicking(source)){list.Items.Add(picking.Split(new[]{'\r','\n'})[0]);answers.Add(picking);}
   TabDocument tab=TabParser.Parse(source);
   foreach(var e in tab.Events){list.Items.Add("Picking tab, measure "+e.Measure+", position "+e.Number);answers.Add(e.SpokenText+"\r\n"+e.Detail+"\r\nPrinted string/fret order. Text spacing alone does not establish exact rhythm or right-hand fingers.");}
   list.SelectedIndexChanged+=delegate {if(list.SelectedIndex>=0)detail.Text=answers[list.SelectedIndex];};
   list.KeyDown+=delegate(object sender,KeyEventArgs e){if(e.KeyCode==Keys.Enter){detail.Focus();detail.Select(0,0);e.SuppressKeyPress=true;}};
   if(list.Items.Count>0)list.SelectedIndex=0;else{list.Enabled=false;detail.Text="No explicit bass/string picking instruction, written stroke, count-and-D/U pattern or six-line fret tab was found in this source. A chord chart is not a pattern. For a copied webpage, save/copy the lesson's pattern as well as its chord chart. Images and video-only patterns are not read by this text-pattern view.";}
   var close=new Button{Text="&Close",AutoSize=true,DialogResult=DialogResult.Cancel,AccessibleName="Close written patterns"};layout.Controls.Add(close,0,3);CancelButton=close;Shown+=delegate{if(list.Enabled)list.Focus();else detail.Focus();};
  }
 }
}
