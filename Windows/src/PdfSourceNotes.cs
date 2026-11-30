using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace AccessibleGuitarTabReader {
// Source prose is reference material, never a note, lyric cue or playback event.
public static class PdfSourceNotes {
    public const string FieldPrefix = "SpeakTab source page ";
    public sealed class TextRow { public double Y; public string Text; }
    public static List<TextRow> Rows(Page page) {
        var result=new List<TextRow>();
        var groups=new List<List<Word>>();
        foreach(var word in page.GetWords().OrderByDescending(w=>w.BoundingBox.Bottom).ThenBy(w=>w.BoundingBox.Left)) {
            var last=groups.LastOrDefault();
            if(last==null||Math.Abs(last[0].BoundingBox.Bottom-word.BoundingBox.Bottom)>2.5){last=new List<Word>();groups.Add(last);}
            last.Add(word);
        }
        foreach(var row in groups)result.Add(new TextRow{Y=row[0].BoundingBox.Bottom,Text=String.Join(" ",row.OrderBy(w=>w.BoundingBox.Left).Select(w=>w.Text))});
        return result;
    }
    public static string ReferenceText(IEnumerable<TextRow> rows) {
        // Keep ordinary wording without a dictionary of permitted teacher phrases.
        // Raw selectable text, including anything filtered here, remains in SourceText.
        return String.Join("\r\n",rows.Select(r=>r.Text).Where(t=>Regex.IsMatch(Regex.Replace(t,@"[\uE000-\uF8FFœŒ]",""),@"\p{L}{2}")));
    }
    public static void Attach(BeatChart chart,int index,string label,string text) {
        if(chart==null||chart.Beats.Count==0||String.IsNullOrWhiteSpace(text))return;
        index=Math.Max(0,Math.Min(index,chart.Beats.Count-1));
        // Keep a completely tied continuation quiet. Place reference text at the
        // next actual attack or rest, retaining its original page label.
        int at=index;
        while(at<chart.Beats.Count && chart.Beats[at].PlaybackNotes.Count>0 && chart.Beats[at].PlaybackNotes.All(n=>n.Tie) && chart.Beats[at].PlaybackRests.Count==0)at++;
        if(at==chart.Beats.Count){at=index;while(at>0 && chart.Beats[at].PlaybackNotes.Count>0 && chart.Beats[at].PlaybackNotes.All(n=>n.Tie))at--;}
        var beat=chart.Beats[at];
        beat.WrittenSourceNotes+=(String.IsNullOrEmpty(beat.WrittenSourceNotes)?"":"\r\n\r\n")+label+"\r\n"+text;
    }
    public static string FullText(PdfDocument pdf) {
        var text=new StringBuilder();
        foreach(Page page in pdf.GetPages())text.AppendLine("Original PDF page "+page.Number+" — selectable source text").AppendLine(String.Join("\r\n",Rows(page).Select(r=>r.Text))).AppendLine();
        return text.ToString();
    }
    public static void Embed(XmlDocument doc,string pdfPath) {
        if(!String.Equals(Path.GetExtension(pdfPath),".pdf",StringComparison.OrdinalIgnoreCase)||!File.Exists(pdfPath))return;
        var root=doc.DocumentElement;var misc=root.SelectSingleNode("identification/miscellaneous");
        if(misc==null)throw new IOException("Source-note metadata container is missing.");
        foreach(XmlNode old in misc.SelectNodes("miscellaneous-field").Cast<XmlNode>().Where(n=>(n.Attributes["name"]==null?"":n.Attributes["name"].Value).StartsWith(FieldPrefix,StringComparison.Ordinal)).ToList())misc.RemoveChild(old);
        using(var pdf=PdfDocument.Open(pdfPath))foreach(Page page in pdf.GetPages()) {
            var field=doc.CreateElement("miscellaneous-field");field.SetAttribute("name",FieldPrefix+page.Number);
            field.InnerText=String.Join("\r\n",Rows(page).Select(r=>r.Text));misc.AppendChild(field);
        }
    }
    public static void ReadEmbedded(XmlElement root,string partId,BeatChart chart) {
        var fields=root.SelectNodes("identification/miscellaneous/miscellaneous-field").Cast<XmlNode>().Where(n=>n.Attributes["name"]!=null&&n.Attributes["name"].Value.StartsWith(FieldPrefix,StringComparison.Ordinal)||n.Attributes["name"]!=null&&(n.Attributes["name"].Value.StartsWith(RepairSourceReferences.CompanionPrefix,StringComparison.Ordinal)||n.Attributes["name"].Value.StartsWith(RepairSourceReferences.ReadingPrefix,StringComparison.Ordinal))).ToList();
        if(fields.Count==0)return;
        var part=root.SelectNodes("part").Cast<XmlNode>().FirstOrDefault(n=>n.Attributes["id"]!=null&&n.Attributes["id"].Value==partId);
        var starts=new List<int>{0};
        if(part!=null){int i=0;foreach(XmlNode m in part.SelectNodes("measure")){if(i>0&&m.SelectSingleNode("print[@new-page='yes']")!=null)starts.Add(i);i++;}}
        bool mapped=starts.Count==fields.Count;
        foreach(var field in fields) {
            string name=field.Attributes["name"].Value;bool recovered=name.StartsWith(RepairSourceReferences.ReadingPrefix,StringComparison.Ordinal),companion=name.StartsWith(RepairSourceReferences.CompanionPrefix,StringComparison.Ordinal);string prefix=recovered?RepairSourceReferences.ReadingPrefix:companion?RepairSourceReferences.CompanionPrefix:FieldPrefix;int page;if(!Int32.TryParse(name.Substring(prefix.Length),out page)||page<1)continue;
            string label="Original PDF page "+page+(recovered?" AI descriptive reading":companion?" recovered companion wording":" source text");
            int at=0;
            int location=RepairSourceReferences.SourcePosition(root,partId,page);if(location>=0&&location<chart.PlaybackMeasures.Count)at=chart.PlaybackMeasures[location].FirstStep;else if(mapped&&page<=starts.Count&&starts[page-1]<chart.PlaybackMeasures.Count)at=chart.PlaybackMeasures[starts[page-1]].FirstStep;
            else label+=" (page-to-measure placement unconfirmed)";
            chart.SourceText+="\r\n\r\n"+label+"\r\n"+field.InnerText;
            string reference=ReferenceText(field.InnerText.Replace("\r\n","\n").Split('\n').Select(t=>new TextRow{Text=t}));
            if(!recovered)Attach(chart,at,label,reference);
        }
    }
}
}
