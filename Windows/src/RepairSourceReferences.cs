using System;using System.IO;using System.Xml;using System.Linq;using System.Collections.Generic;
namespace AccessibleGuitarTabReader {
 public static class RepairSourceReferences {
  public const string PageMap="SpeakTab source page locations",ReadingPrefix="SpeakTab AI page reading ",CompanionPrefix="SpeakTab companion page ";
  static XmlElement Misc(XmlDocument doc){var root=doc.DocumentElement;var id=root.SelectSingleNode("identification");if(id==null){id=doc.CreateElement("identification");var before=root.SelectSingleNode("part-list");root.InsertBefore(id,before);}var misc=id.SelectSingleNode("miscellaneous");if(misc==null){misc=doc.CreateElement("miscellaneous");id.AppendChild(misc);}return (XmlElement)misc;}
  static XmlDocument Read(string xml){var d=new XmlDocument{XmlResolver=null};using(var r=XmlReader.Create(new StringReader(xml),new XmlReaderSettings{XmlResolver=null,DtdProcessing=DtdProcessing.Prohibit,MaxCharactersInDocument=4*1024*1024}))d.Load(r);return d;}
  static void Field(XmlDocument d,XmlNode misc,string name,string text){var n=d.CreateElement("miscellaneous-field");n.SetAttribute("name",name);n.InnerText=text;misc.AppendChild(n);}
  public static string Preserve(string xml,IList<RepairAttachment> pages,IList<RepairResult> results){
   var doc=Read(xml);var misc=Misc(doc);var locations=new Dictionary<string,Dictionary<string,int>>();var offsets=new Dictionary<string,int>();
   for(int i=0;i<results.Count;i++){
    var result=results[i];int page=pages[i].SourcePage>0?pages[i].SourcePage:i+1;
    if(!String.IsNullOrWhiteSpace(result.Reading))Field(doc,misc,(result.PageKind=="non_music"?CompanionPrefix:ReadingPrefix)+page,result.Reading);
    if(!result.Importable||result.Format!="musicxml")continue;
    var section=Read(result.Content);foreach(XmlElement part in section.SelectNodes("/*[local-name()='score-partwise']/*[local-name()='part']")){
     string id=part.GetAttribute("id");Dictionary<string,int> map;if(!locations.TryGetValue(id,out map))locations[id]=map=new Dictionary<string,int>();int offset;offsets.TryGetValue(id,out offset);if(!map.ContainsKey(page.ToString()))map[page.ToString()]=offset;offsets[id]=offset+part.SelectNodes("measure").Count;
    }
   }
   Field(doc,misc,PageMap,InAppRemediation.Json().Serialize(locations));return doc.OuterXml;
  }
  public static string Annotate(RepairResult result,string notice,string original){string xml=InAppRemediation.AnnotateReading(result,notice);if(result.Format!="musicxml"||!String.Equals(Path.GetExtension(original),".pdf",StringComparison.OrdinalIgnoreCase))return xml;var doc=Read(xml);Misc(doc);PdfSourceNotes.Embed(doc,original);return doc.OuterXml;}
  public static int SourcePosition(XmlElement root,string part,int page){
   try{foreach(XmlNode n in root.SelectNodes("identification/miscellaneous/miscellaneous-field")){if(n.Attributes["name"]==null||n.Attributes["name"].Value!=PageMap)continue;var data=InAppRemediation.Json().DeserializeObject(n.InnerText) as IDictionary<string,object>;object raw;if(data==null||!data.TryGetValue(part,out raw))return -1;var map=raw as IDictionary<string,object>;if(map==null||!map.TryGetValue(page.ToString(),out raw))return -1;return Convert.ToInt32(raw);}}catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;}return -1;
  }
 }
}
