using System;using System.IO;using System.Linq;using System.Text;using System.Collections.Generic;using System.Globalization;using System.Security.Cryptography;using System.Text.RegularExpressions;using System.Windows.Forms;using System.Xml;
namespace AccessibleGuitarTabReader {
 public sealed class PracticeExchangePosition { public int Index,Measure;public string Beat,Text,Note; }
 public static class PracticeExchangeDocument {
  // Compact offline layout; the live reader keeps its full-word note rows.
  public static string InlineBeat(string text){
   text=text??"";int split=text.IndexOfAny(new[]{'\r','\n'});
   if(split<0)return CompactBeat(text);
   return text.Substring(0,split).Trim().TrimEnd('.')+": "+CompactBeat(text.Substring(split));
  }
  public static string CompactBeat(string text){
   var result=new StringBuilder();
   foreach(string raw in (text??"").Replace("\r","").Split('\n')){
    string line=raw.Trim();if(line.Length==0)continue;
    if(result.Length>0)result.Append(result[result.Length-1]==':'||result[result.Length-1]=='.'||result[result.Length-1]==';'?" ":"; ");
    result.Append(line);
   }
   return result.ToString();
  }
  public static string Digest(string s){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(s??""))).Replace("-","");}
  public static string Markdown(string identity,string title,IEnumerable<PracticeExchangePosition> positions,string introduction="",string source=""){
   var b=new StringBuilder();b.AppendLine("# "+(title??"SpeakTab reading").Replace("\r"," ").Replace("\n"," "));b.AppendLine();b.AppendLine("<!-- speaktab-reading: "+identity+" -->");
   if(!String.IsNullOrWhiteSpace(introduction)){b.AppendLine();foreach(string line in introduction.Replace("\r","").Split('\n'))b.AppendLine("    "+line);}
   int previous=Int32.MinValue;
   foreach(var p in positions){if(previous!=p.Measure){b.AppendLine("## M"+p.Measure);previous=p.Measure;}b.AppendLine("### "+p.Beat+": "+CompactBeat(p.Text));b.AppendLine("<!-- speaktab-position: "+p.Index+" -->");b.AppendLine("<!-- speaktab-note:start -->");if(!String.IsNullOrEmpty(p.Note))b.AppendLine(p.Note);b.AppendLine("<!-- speaktab-note:end -->");}if(!String.IsNullOrWhiteSpace(source)){b.AppendLine("\n## Imported source text\n");foreach(string line in source.Replace("\r","").Split('\n'))b.AppendLine("    "+line);}return b.ToString();
  }
  public static string Html(string title,IEnumerable<PracticeExchangePosition> positions,string introduction="",string source=""){Func<string,string> e=System.Net.WebUtility.HtmlEncode;var b=new StringBuilder("<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\"><title>"+e(title)+"</title><style>h2,h3{margin:0}</style></head><body><h1>"+e(title)+"</h1>");int previous=Int32.MinValue;if(!String.IsNullOrWhiteSpace(introduction))b.Append("<pre>"+e(introduction)+"</pre>");
   foreach(var p in positions){if(previous!=p.Measure){b.Append("<h2>Measure "+p.Measure+"</h2>");previous=p.Measure;}b.Append("<h3>"+e(p.Beat)+": "+e(CompactBeat(p.Text))+"</h3>");if(!String.IsNullOrWhiteSpace(p.Note))b.Append("<p><strong>Practice note</strong></p><pre>"+e(p.Note)+"</pre>");}if(!String.IsNullOrWhiteSpace(source))b.Append("<h2>Imported source text</h2><pre>"+e(source)+"</pre>");return b.Append("</body></html>").ToString();
  }
  public static Dictionary<int,string> ParseNotes(string markdown,string identity,int count){
   if(markdown==null||markdown.Length>32*1024*1024)throw new InvalidOperationException("Markdown exceeds the supported reading size.");
   var ids=Regex.Matches(markdown,@"(?m)^<!-- speaktab-reading: ([A-F0-9]{64}) -->\r?$");if(ids.Count!=1||ids[0].Groups[1].Value!=identity)throw new InvalidOperationException("This Markdown belongs to a different reading, part or score version. Open the original matching reading.");
   var result=new Dictionary<int,string>();var positions=new HashSet<int>();var blocks=new HashSet<int>();int position=-1,total=0;bool inside=false;var note=new StringBuilder();
   foreach(string line in markdown.Replace("\r","").Split('\n')){
    var at=Regex.Match(line,@"^<!-- speaktab-position: (\d+) -->$");
    if(at.Success){if(inside||!Int32.TryParse(at.Groups[1].Value,out position)||position<0||position>=count||!positions.Add(position))throw new InvalidOperationException("A position marker is invalid, repeated or inside an unfinished note.");continue;}
    if(line=="<!-- speaktab-note:start -->"){if(inside||position<0||!blocks.Add(position))throw new InvalidOperationException("A practice-note block is repeated or has no position.");inside=true;note.Clear();continue;}
    if(line=="<!-- speaktab-note:end -->"){if(!inside)throw new InvalidOperationException("A practice-note end has no beginning.");inside=false;string value=note.ToString().Trim();if(value.Length>20000||(total+=value.Length)>1000000)throw new InvalidOperationException("Practice notes exceed the supported size.");if(value.Length>0)result.Add(position,value);continue;}
    if(inside)note.AppendLine(line);
   }
   if(inside||positions.Count==0||blocks.Count!=positions.Count)throw new InvalidOperationException("Keep a complete practice-note block under each position marker.");return result;
  }
 }
 public sealed partial class ReaderForm {
  private static bool IsNumberedBookmarkKey(Keys keys){var mods=keys&Keys.Modifiers;var digit=keys&Keys.KeyCode;return mods==(Keys.Alt|Keys.Shift)&&digit>=Keys.D0&&digit<=Keys.D9;}
  private void AddPracticeExchangeMenus(MenuStrip menu,ToolStripMenuItem file){
   var practice=menu.Items.OfType<ToolStripMenuItem>().Single(i=>i.Text.Replace("&","")=="Practice");var bookmarks=new ToolStripMenuItem("Jump to numbered bookmark (&Q)");var notes=new ToolStripMenuItem("Jump to numbered practice note (&Z)");
   for(int i=1;i<=10;i++){int number=i;Keys digit=(Keys)((int)Keys.D0+(i%10));bookmarks.DropDownItems.Add(NewMenuItem("Go to bookmark "+number,Keys.Alt|Keys.Shift|digit,delegate{JumpNumberedPracticeItem(number,false);}));notes.DropDownItems.Add(NewMenuItem("Go to practice note "+number,Keys.Control|Keys.Alt|digit,delegate{JumpNumberedPracticeItem(number,true);}));}
   practice.DropDownItems.Add(bookmarks);practice.DropDownItems.Add(notes);practice.DropDownItems.Add(NewMenuItem("Import practice notes from Markdown... (&0)",Keys.None,delegate{ImportPracticeMarkdownDialog();}));file.DropDownItems.Add(NewMenuItem("Prepare repair on ChatGPT website...",Keys.Control|Keys.Shift|Keys.R,delegate{PrepareWebsiteRepair();}));
  }
  private List<XmlElement> NumberedPracticeItems(bool notes){
   if(StatePath()==null||PositionCount()==0)return new List<XmlElement>();var root=ReadState().DocumentElement;if(root.GetAttribute("source")!=Fingerprint())return new List<XmlElement>();
   var list=root.GetElementsByTagName(notes?"note":"mark").Cast<XmlElement>().Where(e=>{int p;return Int32.TryParse(e.GetAttribute("position"),out p)&&p>=0&&p<PositionCount()&&(!notes||!String.IsNullOrWhiteSpace(e.InnerText));}).ToList();
   // Bookmarks retain their saved chooser order; notes follow their score positions.
   if(notes)list.Sort((a,b)=>Int32.Parse(a.GetAttribute("position")).CompareTo(Int32.Parse(b.GetAttribute("position"))));return list;
  }
  private void JumpNumberedPracticeItem(int number,bool notes){try{var list=NumberedPracticeItems(notes);if(number<1||number>list.Count){AnnounceReaderStatus(Loc.T("No saved ")+(notes?Loc.T("practice note "):Loc.T("bookmark "))+number+Loc.T(" in this reading."));return;}int index=Int32.Parse(list[number-1].GetAttribute("position"));StopPlayback();GoToGlobalPosition(index,true);AnnounceReaderStatus((notes?Loc.T("Practice note "):Loc.T("Bookmark "))+number+". "+PracticeLocationLabel(index)+(notes?". "+list[number-1].InnerText:"."));}catch(Exception ex){AnnounceReaderStatus(String.Format(Loc.T("Could not go to the saved position: {0}"), ex.Message));}}
  private string PracticeExchangeIdentity(){
   if(StatePath()==null||!HasReading())throw new InvalidOperationException(Loc.T("Open and save the source reading before exchanging practice notes."));
   string source=Fingerprint();if(!source.StartsWith("saved:",StringComparison.Ordinal)){using(var sha=SHA256.Create())using(var stream=File.OpenRead(currentPath))source+="|"+BitConverter.ToString(sha.ComputeHash(stream));}return PracticeExchangeDocument.Digest(source);
  }
  private List<PracticeExchangePosition> PracticeExchangePositions(){
   var notes=NumberedPracticeItems(true).ToDictionary(e=>Int32.Parse(e.GetAttribute("position")),e=>e.InnerText);var result=new List<PracticeExchangePosition>();
   for(int i=0;i<PositionCount();i++){
    string note;notes.TryGetValue(i,out note);if(IsQuietTiePosition(i)&&String.IsNullOrWhiteSpace(note))continue;
    if(beatChart!=null&&TimeStart(i)!=i&&String.IsNullOrWhiteSpace(note))continue;
    bool inferred=beatChart==null||beatChart.TimingIsInferred;
    string text=beatChart==null?FormatReadingOutputPosition(i):ShortScoreReadingPosition(i);
    int split=text.IndexOfAny(new[]{'\r','\n'});string heading=split<0?text:text.Substring(0,split);
    if(split>=0)text=text.Substring(split).Trim();
    var at=Regex.Match(heading,@"\b(?:B|[Bb]eat\s+)(?<n>\d+(?:\.\d+)?)");
    string beat=at.Success?"B"+at.Groups["n"].Value:"B"+(beatChart==null?"?":beatChart.Beats[i].Beat.ToString(CultureInfo.InvariantCulture));
    if(inferred)beat+=" (practice estimate)";
    if(beatChart!=null&&beatChart.TimingIsInferred&&beatChart.ChordLyricCueVersion>=1)text=beatChart.Beats[i].IsChange?"Chord "+beatChart.Beats[i].ChordName:String.Empty;
    result.Add(new PracticeExchangePosition{Index=i,Measure=MeasureAtPosition(i),Beat=beat,Text=IsQuietTiePosition(i)?"Written continuation; practice comment follows.":text,Note=note??""});
   }return result;
  }
  private string ExchangeIntroduction(){var text=new StringBuilder();if(beatChart!=null&&!String.IsNullOrWhiteSpace(beatChart.SelectedPartName))text.AppendLine(Loc.IsChinese?"声部："+ChineseNarrationText.LocalizePartName(beatChart.SelectedPartName)+"。":"Part: "+beatChart.SelectedPartName+".");AppendReadingOpening(text,false);return text.ToString().Trim();}
  private string ExchangeSource(){return beatChart==null||beatChart.TimingIsInferred&&beatChart.ChordLyricCueVersion>=1?sourceBox.Text:String.Empty;}
  private string BuildPracticeMarkdown(){return PracticeExchangeDocument.Markdown(PracticeExchangeIdentity(),beatChart==null?document.Title:ChineseNarrationText.LocalizeTitle(beatChart.Title),PracticeExchangePositions(),ExchangeIntroduction(),ExchangeSource());}
  private string BuildPracticeHeadingHtml(){return PracticeExchangeDocument.Html(beatChart==null?document.Title:ChineseNarrationText.LocalizeTitle(beatChart.Title),PracticeExchangePositions(),ExchangeIntroduction(),ExchangeSource());}
  private int ApplyPracticeMarkdown(string markdown){
   string identity=PracticeExchangeIdentity();var notes=PracticeExchangeDocument.ParseNotes(markdown,identity,PositionCount());var xml=ReadState();var root=xml.DocumentElement;string fingerprint=Fingerprint();if(root.HasAttribute("source")&&root.GetAttribute("source")!=fingerprint)throw new InvalidOperationException(Loc.T("Saved practice state belongs to a different score version."));root.SetAttribute("source",fingerprint);int added=0;
   foreach(var item in notes){var existing=root.GetElementsByTagName("note").Cast<XmlElement>().FirstOrDefault(e=>e.GetAttribute("position")==item.Key.ToString());string value=item.Value.Replace("\r","");string digest=PracticeExchangeDocument.Digest(value);if(existing!=null&&(existing.InnerText.Replace("\r","").Trim()==value||existing.GetAttribute("markdownImports").Split(';').Contains(digest)))continue;
    if(existing==null){existing=xml.CreateElement("note");root.AppendChild(existing);existing.SetAttribute("position",item.Key.ToString());existing.SetAttribute("measure",MeasureAtPosition(item.Key).ToString());}
    string old=existing.InnerText.Trim();string extra=value;if(old.Length>0&&value.StartsWith(old.Replace("\r",""),StringComparison.Ordinal))extra=value.Substring(old.Replace("\r","").Length).Trim();if(extra.Length==0)continue;existing.InnerText=old.Length==0?extra:old+"\r\n\r\n"+extra;existing.SetAttribute("markdownImports",existing.GetAttribute("markdownImports")+digest+";");added++;
   }
   if(PracticeExchangeIdentity()!=identity)throw new InvalidOperationException(Loc.T("The reading changed while preparing the import. No notes saved."));if(added>0)WriteState(xml,StatePath());return added;
  }
  private void ImportPracticeMarkdownDialog(){try{
   using(var pick=new OpenFileDialog{Filter="SpeakTab Markdown reading (*.md)|*.md",Title=Loc.T("Import edited practice notes from Markdown")}){if(pick.ShowDialog(this)!=DialogResult.OK)return;if(new FileInfo(pick.FileName).Length>32*1024*1024)throw new InvalidOperationException(Loc.T("Markdown exceeds 32 MB."));string text=File.ReadAllText(pick.FileName);string identity=PracticeExchangeIdentity();var notes=PracticeExchangeDocument.ParseNotes(text,identity,PositionCount());
    using(var review=new EscapeDialog{Text="Review Markdown practice notes",Width=760,Height=550,StartPosition=FormStartPosition.CenterParent}){var box=new TextBox{Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,AccessibleName="Practice notes to import",Text=String.Join("\r\n\r\n",notes.Select(n=>PracticeLocationLabel(n.Key)+"\r\n"+n.Value))};Loc.SetComposedText(box,"The matching original score and part must be open. Markdown brings practice notes to that score; it does not replace the score file. Import adds comments only. Existing notes, music and bookmarks are kept.\r\n\r\n"+box.Text,Loc.T("The matching original score and part must be open. Markdown brings practice notes to that score; it does not replace the score file. Import adds comments only. Existing notes, music and bookmarks are kept.\r\n\r\n")+box.Text);var save=new Button{Text="Import practice notes",Dock=DockStyle.Bottom,DialogResult=DialogResult.OK};var cancel=new Button{Text="Cancel",Dock=DockStyle.Bottom,DialogResult=DialogResult.Cancel};review.Controls.Add(box);review.Controls.Add(save);review.Controls.Add(cancel);review.AcceptButton=save;review.CancelButton=cancel;review.Shown+=delegate{box.Focus();};if(review.ShowDialog(this)!=DialogResult.OK)return;if(identity!=PracticeExchangeIdentity())throw new InvalidOperationException("The reading changed; import cancelled.");int added=ApplyPracticeMarkdown(text);AnnounceReaderStatus(added+Loc.T(" practice-note positions imported. Music unchanged."));}
   }
  }catch(Exception ex){AnnounceReaderStatus(String.Format(Loc.T("Practice-note import stopped: {0}"), ex.Message));}}
 }
}

