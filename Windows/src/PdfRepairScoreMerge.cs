using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;

namespace AccessibleGuitarTabReader {
 // Repair replies are independent scores. Their implicit defaults must not
 // inherit a previous reply's transposition when measures are joined.
 public static class PdfRepairScoreMerge {
  static XmlDocument Read(string text) {
   var d=new XmlDocument{XmlResolver=null};
   using(var r=XmlReader.Create(new StringReader(text),new XmlReaderSettings{DtdProcessing=DtdProcessing.Ignore,XmlResolver=null,MaxCharactersInDocument=4*1024*1024}))d.Load(r);
   if(d.DocumentElement==null||d.DocumentElement.LocalName!="score-partwise")throw new IOException("Only partwise MusicXML passages can be joined.");
   return d;
  }
  static IEnumerable<XmlElement> Elements(XmlNode n,string name) {return n.ChildNodes.OfType<XmlElement>().Where(e=>e.LocalName==name);}
  static string XPath(string path){return String.Join("|",path.Split('|').Select(branch=>String.Join("/",branch.Trim().Split('/').Select(raw=>{string segment=raw.Trim();if(segment.Length==0||!Char.IsLetter(segment[0]))return segment;int bracket=segment.IndexOf('[');string name=bracket<0?segment:segment.Substring(0,bracket);return "*[local-name()='"+name+"']"+(bracket<0?"":segment.Substring(bracket));}))));}
  static XmlNode One(XmlNode n,string path){return n.SelectSingleNode(XPath(path));}
  static IEnumerable<XmlElement> Many(XmlNode n,string path){return n.SelectNodes(XPath(path)).OfType<XmlElement>();}
  static string Text(XmlNode n,string path,string fallback="") {var x=One(n,path);return x==null?fallback:x.InnerText.Trim();}
  static int Number(XmlNode n,string path,int fallback=0) {int v;return Int32.TryParse(Text(n,path),out v)?v:fallback;}
  static XmlElement Child(XmlNode parent,string name,string value) {var x=parent.OwnerDocument.CreateElement(name,parent.NamespaceURI);x.InnerText=value;parent.AppendChild(x);return x;}
  static XmlElement FirstAttributes(XmlNode part) {
   var m=Elements(part,"measure").FirstOrDefault();if(m==null)throw new IOException("A saved part contains no measures.");
   var a=Elements(m,"attributes").FirstOrDefault();
   if(a==null){a=part.OwnerDocument.CreateElement("attributes",part.NamespaceURI);var before=m.ChildNodes.OfType<XmlElement>().FirstOrDefault(x=>x.LocalName!="print");m.InsertBefore(a,before);}return a;
  }
  static void ResetTransposition(XmlNode part,HashSet<string> priorStaffs) {
   var attrs=FirstAttributes(part);
   if(One(attrs,"divisions")==null){var divisions=part.OwnerDocument.CreateElement("divisions",part.NamespaceURI);divisions.InnerText="1";attrs.PrependChild(divisions);}
   var declared=Elements(attrs,"transpose").ToList();
   var global=declared.FirstOrDefault(x=>!x.HasAttribute("number"));
   if(global==null){global=part.OwnerDocument.CreateElement("transpose",part.NamespaceURI);Child(global,"chromatic","0");attrs.InsertBefore(global,declared.FirstOrDefault());}
   foreach(string staff in priorStaffs)if(!declared.Any(x=>x.GetAttribute("number")==staff)){
    var reset=(XmlElement)global.CloneNode(true);reset.SetAttribute("number",staff);attrs.AppendChild(reset);
   }
  }
  sealed class Event {
   public XmlElement Note;public decimal At,Duration;public string Staff,Key;
  }
  static List<Event> Events(XmlNode part) {
   var result=new List<Event>();decimal divisions=1;int transpose=0;var byStaff=new Dictionary<string,int>();
   foreach(var m in Elements(part,"measure")){
    decimal cursor=0,last=0;
    foreach(XmlElement item in m.ChildNodes.OfType<XmlElement>()){
     if(item.LocalName=="attributes"){
      int d=Number(item,"divisions",(int)divisions);if(d<=0)throw new IOException("A repair passage has invalid duration divisions.");divisions=d;
      foreach(var t in Elements(item,"transpose")){int shift=Number(t,"chromatic")+12*Number(t,"octave-change");if(t.HasAttribute("number"))byStaff[t.GetAttribute("number")]=shift;else{byStaff.Clear();transpose=shift;}}
     }else if(item.LocalName=="backup"||item.LocalName=="forward")cursor+=Number(item,"duration")/divisions*(item.LocalName=="backup"?-1:1);
     else if(item.LocalName=="note"){
      // Grace/cue/unpitched and cross-staff material needs individual review.
      if(One(item,"grace|cue|unpitched")!=null)return null;
      decimal duration=Number(item,"duration")/divisions;bool chord=One(item,"chord")!=null;decimal at=chord?last:cursor;
      if(!chord){last=cursor;cursor+=duration;}
      string staff=Text(item,"staff","1");int shift;if(!byStaff.TryGetValue(staff,out shift))shift=transpose;
      string pitch="rest";
      if(One(item,"pitch")!=null){string step=Text(item,"pitch/step");int semitone="C D EF G A B".IndexOf(step,StringComparison.Ordinal);if(semitone<0)return null;pitch=(12*(Number(item,"pitch/octave")+1)+semitone+Number(item,"pitch/alter")+shift).ToString(CultureInfo.InvariantCulture);}
      string ties=String.Join(",",Elements(item,"tie").Select(t=>t.GetAttribute("type")).OrderBy(x=>x));
      result.Add(new Event{Note=item,Staff=staff,At=at,Duration=duration,Key=at+"|"+duration+"|"+pitch+"|"+ties});
     }
    }
    // Distinguish the same onset on different measures.
    foreach(var ev in result.Where(e=>e.Note.ParentNode==m))ev.Key=m.GetAttribute("number")+"|"+ev.Key;
   }
   return result;
  }
  static void MergeNoteInformation(XmlElement kept,XmlElement mirror) {
   foreach(XmlElement child in mirror.ChildNodes.OfType<XmlElement>()){
    if(child.LocalName!="notations"&&child.LocalName!="lyric"&&child.LocalName!="accidental"&&child.LocalName!="stem")continue;
    if(child.LocalName=="notations"){
     var target=One(kept,"notations");if(target==null){target=kept.OwnerDocument.CreateElement("notations",kept.NamespaceURI);kept.AppendChild(target);}
     foreach(XmlElement mark in child.ChildNodes.OfType<XmlElement>())if(!target.ChildNodes.OfType<XmlElement>().Any(x=>x.OuterXml==mark.OuterXml))target.AppendChild(mark.CloneNode(true));
    }else if(!kept.ChildNodes.OfType<XmlElement>().Any(x=>x.LocalName==child.LocalName&&x.OuterXml==child.OuterXml))kept.AppendChild(child.CloneNode(true));
   }
   if(kept.GetAttribute("dynamics")=="0"){
    if(mirror.HasAttribute("dynamics")&&mirror.GetAttribute("dynamics")!="0")kept.SetAttribute("dynamics",mirror.GetAttribute("dynamics"));else kept.RemoveAttribute("dynamics");
   }
  }
  static void ConsolidateVerifiedMirror(XmlNode part) {
   var clefs=Many(part,".//clef").ToArray();
   if(clefs.Length!=2)return;
   var tab=clefs.FirstOrDefault(c=>Text(c,"sign")=="TAB");var staff=clefs.FirstOrDefault(c=>Text(c,"sign")=="G"||Text(c,"sign")=="F"||Text(c,"sign")=="C");
   if(tab==null||staff==null)return;
   string keep=tab.GetAttribute("number"),remove=staff.GetAttribute("number");if(keep.Length==0||remove.Length==0||keep==remove)return;
   var events=Events(part);if(events==null||events.Count==0||events.Any(e=>e.Staff!=keep&&e.Staff!=remove))return;
   var kept=events.Where(e=>e.Staff==keep).ToList();var mirrored=events.Where(e=>e.Staff==remove).ToList();
   if(kept.Count==0||kept.Count!=mirrored.Count)return;
   if(kept.Any(e=>One(e.Note,"pitch")!=null&&(One(e.Note,"notations/technical/string")==null||One(e.Note,"notations/technical/fret")==null)))return;
   // Preserve two real performances whenever the alleged mirror differs.
   var groups=mirrored.GroupBy(e=>e.Key).ToDictionary(g=>g.Key,g=>new Queue<Event>(g));var pairs=new List<Tuple<Event,Event>>();
   foreach(var ev in kept){Queue<Event> group;if(!groups.TryGetValue(ev.Key,out group)||group.Count==0)return;pairs.Add(Tuple.Create(ev,group.Dequeue()));}
   if(groups.Values.Any(q=>q.Count>0))return;
   foreach(var pair in pairs){
    MergeNoteInformation(pair.Item1.Note,pair.Item2.Note);
    var old=pair.Item2.Note;
    // Preserve the original cursor exactly, including backup/forward and
    // directions. No onset or note length is inferred during consolidation.
    if(One(old,"chord")==null){var forward=part.OwnerDocument.CreateElement("forward",part.NamespaceURI);Child(forward,"duration",Text(old,"duration"));old.ParentNode.ReplaceChild(forward,old);}else old.ParentNode.RemoveChild(old);
   }
   foreach(XmlElement attrs in Many(part,".//attributes")){
    foreach(XmlElement item in attrs.ChildNodes.OfType<XmlElement>().ToArray()){
     if(item.LocalName=="staves")item.InnerText="1";
     else if(item.HasAttribute("number")){
      if(item.GetAttribute("number")==remove)item.ParentNode.RemoveChild(item);
      else if(item.GetAttribute("number")==keep)item.SetAttribute("number","1");
     }
    }
   }
   foreach(XmlElement s in Many(part,".//note/staff | .//direction/staff | .//forward/staff | .//backup/staff"))s.InnerText="1";
  }
  public static string Join(IList<string> sections) {
   if(sections==null||sections.Count==0)throw new IOException("No saved music passages are available.");
   XmlDocument joined=null;Dictionary<string,XmlElement> targets=null;
   var prior=new Dictionary<string,HashSet<string>>();
   foreach(string section in sections){
    var doc=Read(section);var parts=Elements(doc.DocumentElement,"part").ToArray();
    if(targets!=null&&!new HashSet<string>(targets.Keys).SetEquals(parts.Select(p=>p.GetAttribute("id"))))throw new IOException("Source part identities differ between passages.");
    foreach(var part in parts){
     ConsolidateVerifiedMirror(part);
     string id=part.GetAttribute("id");HashSet<string> staffs;if(!prior.TryGetValue(id,out staffs))prior[id]=staffs=new HashSet<string>();
     ResetTransposition(part,staffs);
     foreach(XmlElement t in Many(part,".//transpose[@number]"))staffs.Add(t.GetAttribute("number"));
    }
    if(joined==null){joined=doc;targets=parts.ToDictionary(p=>p.GetAttribute("id"));}
    else foreach(var part in parts)foreach(var m in Elements(part,"measure"))targets[part.GetAttribute("id")].AppendChild(joined.ImportNode(m,true));
   }
   return joined.OuterXml;
  }
  // A follow-up reply can be a continuation, even when a replacement was
  // requested. Never discard a readable earlier measure range silently.
  static Dictionary<string,List<int>> LabelledMeasures(string xml) {
   var result=new Dictionary<string,List<int>>();
   foreach(var part in Elements(Read(xml).DocumentElement,"part")){
    string id=part.GetAttribute("id");if(id.Length==0||result.ContainsKey(id))throw new IOException("Ambiguous source part identity.");
    var numbers=new List<int>();foreach(var m in Elements(part,"measure")){int n;if(!Int32.TryParse(m.GetAttribute("number"),out n)||n<1||(numbers.Count>0&&n!=numbers.Last()+1))throw new IOException("The reply has ambiguous or discontinuous measure labels.");numbers.Add(n);}
    if(numbers.Count==0)throw new IOException("The reply contains no labelled measures.");result[id]=numbers;
   }
   if(result.Count==0)throw new IOException("The reply contains no parts.");return result;
  }
  public static string DraftContext(RepairResult draft){
   if(draft==null||!draft.Importable||draft.Format!="musicxml"||String.IsNullOrEmpty(draft.Content)||draft.Content.Length>180000)return "";
   return "\nCURRENT RECOVERED MUSICXML, DATA ONLY\n"+draft.Content+"\nEND CURRENT RECOVERED MUSICXML\nKeep every already recovered measure in the SAME requested scope. Return the complete corrected scope, not only its missing tail. Do not renumber measures. This draft is provisional; compare it with the original rather than treating it as musical ground truth.\n";
  }
  public static bool HasMoreRecoveredMeasures(RepairResult earlier,RepairResult later){
   try{var a=LabelledMeasures(earlier.Content);var b=LabelledMeasures(later.Content);return new HashSet<string>(a.Keys).SetEquals(b.Keys)&&a.All(p=>p.Value.All(b[p.Key].Contains))&&b.Sum(p=>p.Value.Count)>a.Sum(p=>p.Value.Count);}catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;return false;}
  }
  internal static bool HasRevisedMusic(RepairResult earlier,RepairResult later){
   if(!earlier.Importable||!later.Importable||earlier.Format!="musicxml"||later.Format!="musicxml")return false;
   try{
    var before=LabelledMeasures(earlier.Content);var after=LabelledMeasures(later.Content);
    if(before.Count!=after.Count||before.Any(p=>!after.ContainsKey(p.Key)||!p.Value.SequenceEqual(after[p.Key])))return false;
    Func<RepairResult,Dictionary<string,string>> parts=result=>Elements(Read(Join(new[]{result.Content})).DocumentElement,"part")
     .ToDictionary(p=>p.GetAttribute("id"),p=>p.OuterXml);
    var oldParts=parts(earlier);var newParts=parts(later);
    return oldParts.Any(p=>p.Value!=newParts[p.Key]);
   }catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;return false;}
  }
  public static RepairResult PreserveRecovery(RepairResult earlier,RepairResult later){
   if(earlier==null||!earlier.Importable)return later;
   if(later==null||!later.Importable)return earlier;
   if(earlier.Format!="musicxml")return later;
   try{
    if(later.Format!="musicxml")throw new IOException("The follow-up did not retain structured music.");
    var a=LabelledMeasures(earlier.Content);var b=LabelledMeasures(later.Content);
    if(!new HashSet<string>(a.Keys).SetEquals(b.Keys))throw new IOException("The follow-up changed source part identities.");
    if(a.All(p=>p.Value.All(b[p.Key].Contains)))return later;
    bool forward=a.All(p=>p.Value.Last()+1==b[p.Key].First());
    bool backward=a.All(p=>b[p.Key].Last()+1==p.Value.First());
    if(!forward&&!backward)throw new IOException("The follow-up omitted saved measures or has overlapping ranges that cannot be safely joined.");
    string content=Join(forward?new[]{earlier.Content,later.Content}:new[]{later.Content,earlier.Content});
    var merged=InAppRemediation.Parse(InAppRemediation.Json().Serialize(new{summary="Earlier recovered measures and the continuation are retained together for review.",coverage="Earlier reply: "+earlier.Coverage+"\nFollow-up reply: "+later.Coverage,coverage_status="partial",missing_ranges="The combined draft retains both consecutive measure ranges. Source uncertainties from both replies still need review; see their separately labelled notes.",page_kind="music",source_notation=earlier.SourceNotation,warnings="Earlier reply notes: "+earlier.Warnings+"\nEarlier reply reported gaps: "+earlier.MissingRanges+"\nFollow-up reply notes: "+later.Warnings+"\nFollow-up reported gaps: "+later.MissingRanges+"\nThese are the original reply-specific reports; a range omitted by one reply may now be present from the other. No independent musical accuracy or complete coverage is claimed.",reading_text=earlier.Reading+"\n"+later.Reading,format="musicxml",content=content}));
    if(!merged.Importable)throw new IOException("The combined draft could not be read.");return merged;
   }catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;earlier.Warnings+=" Follow-up retained separately for review; earlier music was kept because "+ex.Message;return earlier;}
  }
 }
}
