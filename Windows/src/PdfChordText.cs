using System;using System.Collections.Generic;using System.Linq;using System.Text;using System.Text.RegularExpressions;using UglyToad.PdfPig;using UglyToad.PdfPig.Content;
namespace AccessibleGuitarTabReader {
// Uses the shared PDF coordinates for chords and lyric words, rather than
// independently estimated space widths in two text lines.
internal static class PdfChordText {
sealed class Row { public double Y,Bottom,Top; public List<Word> Words=new List<Word>(); }
internal static bool TryRead(PdfDocument pdf,out BeatChart chart) {
 chart=null;var text=new StringBuilder();int pairs=0,pages=0;var pageNotes=new List<Tuple<int,int,string>>();int pageAnchor=0;
 foreach(Page page in pdf.GetPages()) {
  var rows=new List<Row>();
  foreach(Word word in page.GetWords().OrderByDescending(w=>w.BoundingBox.Bottom).ThenBy(w=>w.BoundingBox.Left)) {
   Row row=rows.LastOrDefault();
   double overlap=row==null?0:Math.Min(row.Top,word.BoundingBox.Top)-Math.Max(row.Bottom,word.BoundingBox.Bottom);
   bool raisedOnSameLine=row!=null&&overlap>=.5*Math.Min(row.Top-row.Bottom,word.BoundingBox.Height);
   if(row==null||(Math.Abs(row.Y-word.BoundingBox.Bottom)>2.5&&!raisedOnSameLine)){row=new Row{Y=word.BoundingBox.Bottom,Bottom=word.BoundingBox.Bottom,Top=word.BoundingBox.Top};rows.Add(row);}
   row.Bottom=Math.Min(row.Bottom,word.BoundingBox.Bottom);row.Top=Math.Max(row.Top,word.BoundingBox.Top);row.Words.Add(word);
  }
  foreach(Row row in rows)row.Words=row.Words.OrderBy(w=>w.BoundingBox.Left).ToList();
  int pageStart=text.Length; bool readPage=false;
  for(int i=0;i<rows.Count;i++) {
   string line=String.Join(" ",rows[i].Words.Select(w=>w.Text));List<string> chords,nextChords;
   if(i+1<rows.Count&&ChordFileLoader.TryGetChordTokens(line,out chords)&&!ChordFileLoader.TryGetChordTokens(String.Join(" ",rows[i+1].Words.Select(w=>w.Text)),out nextChords)&&Regex.Matches(String.Join(" ",rows[i+1].Words.Select(w=>w.Text)),@"\p{L}+").Count>=3) {
    var chordWords=rows[i].Words.Where(w=>!Regex.IsMatch(w.Text,@"^\((?:1|mute|hold)\)$",RegexOptions.IgnoreCase)).ToList();
    if(chordWords.Count!=chords.Count){text.AppendLine(line);continue;}
    var lyric=rows[i+1].Words;var placements=new List<int>();
    for(int c=0;c<chords.Count;c++){int at=0;while(at<lyric.Count&&lyric[at].BoundingBox.Right<chordWords[c].BoundingBox.Left)at++;placements.Add(at);}
    var output=new StringBuilder();
    for(int w=0;w<=lyric.Count;w++) {
     for(int c=0;c<chords.Count;c++)if(placements[c]==w)output.Append('[').Append(chords[c]).Append(']');
     if(w<lyric.Count)output.Append(lyric[w].Text).Append(' ');
    }
    text.AppendLine(output.ToString().TrimEnd());
    if(Regex.IsMatch(line,@"\((?:1|mute|hold)\)",RegexOptions.IgnoreCase))text.AppendLine("Source note, original chord row: "+line);
    pairs++;readPage=true;i++;
   } else text.AppendLine(line);
  }
  if(!readPage) { BeatChart inlineChart; string inlineReason; string pageSource=text.ToString(pageStart,text.Length-pageStart); if(Regex.IsMatch(pageSource,@"\[[A-G][^\]\r\n]*\]")&&ChordFileLoader.TryParse(pageSource,out inlineChart,out inlineReason))readPage=true; }
  if(readPage)pages++;
  pageNotes.Add(Tuple.Create(page.Number,pageAnchor,PdfSourceNotes.ReferenceText(PdfSourceNotes.Rows(page))));
  BeatChart prefix;string prefixReason;if(ChordFileLoader.TryParse(text.ToString(),out prefix,out prefixReason))pageAnchor=prefix.Beats.Count;
  text.AppendLine();
 }
 string reason;int inlineChords=Regex.Matches(text.ToString(),@"\[[A-G](?:#|b)?(?:m|maj|min|sus|dim|aug|add|\d|/|[A-G]|#|b)*\]").Count;
 if((pairs<2&&inlineChords<2)||!ChordFileLoader.TryParse(text.ToString(),out chart,out reason)){chart=null;return false;}
 chart.PdfTotalPages=pdf.NumberOfPages;chart.PdfReadPages=pages;
 foreach(var note in pageNotes)PdfSourceNotes.Attach(chart,note.Item2,"Original PDF page "+note.Item1+" — source text",note.Item3);

 chart.ImportNotice="Selectable chord-and-lyric text recovered using PDF coordinates. "+chart.ImportNotice+" Embedded diagram/image content was not transcribed as note-by-note tablature. Written picking prose is retained; exact picking playback and sung rhythm are not established. Review any source annotations in Ctrl+1.";
 return true;
}
}
}

