using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;

namespace AccessibleGuitarTabReader {
 // These checks detect encoding and assembly errors. They do not certify that
 // an AI has read the printed source correctly, and never invent source notes.
 public static class PdfRepairValidation {
  // Repeated tuplet fractions can leave decimal rounding just below zero.
  // This is far smaller than one tick at the reader's maximum divisions.
  const decimal CursorRoundingTolerance=0.000000000000000001m;
  static IEnumerable<XmlElement> Children(XmlNode n,string name){return n.ChildNodes.OfType<XmlElement>().Where(e=>e.LocalName==name);}
  static XmlElement One(XmlNode n,string name){return Children(n,name).FirstOrDefault();}
  static string Text(XmlNode n,string name,string fallback=""){var e=One(n,name);return e==null?fallback:e.InnerText.Trim();}
  static decimal Value(XmlNode n,string name,decimal fallback=0){decimal v;return Decimal.TryParse(Text(n,name),NumberStyles.Number,CultureInfo.InvariantCulture,out v)?v:fallback;}
  static XmlDocument Read(string xml){
   var d=new XmlDocument{XmlResolver=null};
   using(var r=XmlReader.Create(new StringReader(xml),new XmlReaderSettings{XmlResolver=null,DtdProcessing=DtdProcessing.Prohibit,MaxCharactersInDocument=4*1024*1024}))d.Load(r);
   if(d.DocumentElement==null||d.DocumentElement.LocalName!="score-partwise")throw new IOException("The passage must use score-partwise MusicXML.");return d;
  }
  public static string PartContext(string xml){
   try{var p=One(Read(xml).DocumentElement,"part-list");return p==null||p.OuterXml.Length>4000?"":p.OuterXml;}catch(XmlException){return "";}catch(IOException){return "";}
  }
  public static bool HasOctaveClef(string xml){try{return Read(xml).SelectNodes("//*[local-name()='clef-octave-change']").Cast<XmlNode>().Any(n=>n.InnerText.Trim()!="0");}catch(XmlException){return false;}catch(IOException){return false;}}
  public static string PitchContext(string xml){
   try{var root=Read(xml).DocumentElement;var rows=new List<string>();foreach(var part in Children(root,"part")){
    var clefs=part.SelectNodes(".//*[local-name()='clef']").Cast<XmlElement>().Select(c=>"staff "+(c.GetAttribute("number").Length==0?"1":c.GetAttribute("number"))+" clef "+Text(c,"sign")+" line "+Text(c,"line")+" octave "+Text(c,"clef-octave-change","0")).Distinct().OrderBy(x=>x).ToArray();
    var trans=part.SelectNodes(".//*[local-name()='transpose']").Cast<XmlElement>().Select(c=>"staff "+(c.GetAttribute("number").Length==0?"all":c.GetAttribute("number"))+" instrument semitones "+(Value(c,"chromatic")+12*Value(c,"octave-change")).ToString(CultureInfo.InvariantCulture)).Distinct().OrderBy(x=>x).ToArray();
    rows.Add("Part "+part.GetAttribute("id")+": "+String.Join("; ",clefs)+"; "+(trans.Length==0?"staff all instrument semitones 0":String.Join("; ",trans)));
   }string value=String.Join(" | ",rows);return value.Length>4000?value.Substring(0,4000):value;}catch(XmlException){return "";}catch(IOException){return "";}
  }
  public static string PitchExampleContext(string xml){
   string metadata=PitchContext(xml);try{var doc=Read(xml);var examples=new List<string>();foreach(var part in Children(doc.DocumentElement,"part")){var pitch=part.SelectSingleNode(".//*[local-name()='note']/*[local-name()='pitch']");if(pitch!=null)examples.Add("part "+part.GetAttribute("id")+" prior encoded pitch "+Text(pitch,"step")+Text(pitch,"alter")+Text(pitch,"octave"));}return metadata+"; example encodings only, never copy these notes into a new source range: "+String.Join("; ",examples);}catch(XmlException){return metadata;}catch(IOException){return metadata;}
  }
  static decimal? Meter(XmlNode time){
   if(One(time,"senza-misura")!=null)return null;
   var beats=Children(time,"beats").ToArray();var units=Children(time,"beat-type").ToArray();
   if(beats.Length==0||beats.Length!=units.Length)return null;
   decimal result=0;
   for(int i=0;i<beats.Length;i++){
    decimal sum=0,unit;
    foreach(string group in beats[i].InnerText.Split('+')){decimal v;if(!Decimal.TryParse(group.Trim(),NumberStyles.Number,CultureInfo.InvariantCulture,out v)||v<=0)return null;sum+=v;}
    if(!Decimal.TryParse(units[i].InnerText,NumberStyles.Number,CultureInfo.InvariantCulture,out unit)||unit<=0)return null;
    result+=sum*4/unit;
   }return result;
  }
  public static string Check(string xml,int firstMeasure=0,int lastMeasure=0){
   try{
    var doc=Read(xml);var parts=Children(doc.DocumentElement,"part").ToArray();
    if(parts.Length==0)return "The returned score contains no musical parts.";
    foreach(var part in parts){
     string id=part.GetAttribute("id");var measures=Children(part,"measure").ToArray();
     if(firstMeasure>0){
      int expected=lastMeasure-firstMeasure+1;
      if(measures.Length!=expected)return "Part "+id+" contains "+measures.Length+" measures; the requested range "+firstMeasure+" through "+lastMeasure+" requires "+expected+".";
      for(int i=0;i<measures.Length;i++){int number;if(!Int32.TryParse(measures[i].GetAttribute("number"),out number)||number!=firstMeasure+i)return "Part "+id+" has measure label "+measures[i].GetAttribute("number")+" where original measure "+(firstMeasure+i)+" was requested. Keep the original source labels; do not renumber or invent music.";}
     }
     decimal divisions=1;decimal? meter=null;bool multipleMeters=false,hasDivisions=false;
     foreach(var m in measures){
      decimal cursor=0,last=0,maximum=0;bool previousNote=false,hasTimedMusic=false;
      foreach(XmlElement e in m.ChildNodes.OfType<XmlElement>()){
       if(e.LocalName=="attributes"){
        if(One(e,"divisions")!=null){divisions=Value(e,"divisions");hasDivisions=true;if(divisions<=0)return "Measure "+m.GetAttribute("number")+" has invalid duration divisions.";}
        var times=Children(e,"time").ToArray();if(times.Length>0){multipleMeters=times.Length>1;meter=Meter(times[0]);}
       }else if(e.LocalName=="backup"||e.LocalName=="forward"){
        decimal duration=Value(e,"duration",-1);if(duration<0)return "Measure "+m.GetAttribute("number")+" has an invalid time movement.";
        cursor+=duration/divisions*(e.LocalName=="backup"?-1:1);previousNote=false;
        if(cursor < -CursorRoundingTolerance)return "Measure "+m.GetAttribute("number")+" moves before its own beginning.";
        maximum=Math.Max(maximum,cursor);
       }else if(e.LocalName=="note"){
        if(One(e,"grace")!=null)continue;
        if(!hasDivisions)return "Part "+id+" has no explicit duration divisions for its standalone passage. Preserve the known source duration units; do not guess.";
        decimal duration=Value(e,"duration",-1);if(duration<=0)return "Measure "+m.GetAttribute("number")+" has a note or rest without a positive written duration.";
        bool chord=One(e,"chord")!=null;
        if(chord&&!previousNote)return "Measure "+m.GetAttribute("number")+" begins a chord without its first note.";
        decimal at=chord?last:cursor;
        if(!chord){last=cursor;cursor+=duration/divisions;}previousNote=true;hasTimedMusic=true;
        maximum=Math.Max(maximum,at+duration/divisions);
       }
      }
      if(hasTimedMusic&&meter.HasValue&&!multipleMeters&&m.GetAttribute("implicit")!="yes"&&m.GetAttribute("non-controlling")!="yes"&&Math.Abs(maximum-meter.Value)>0.000001m)
       return "Measure "+m.GetAttribute("number")+" covers "+maximum.ToString(CultureInfo.InvariantCulture)+" quarter-note beats but its written meter requires "+meter.Value.ToString(CultureInfo.InvariantCulture)+". Recheck rests, chord grouping, voices and durations against the original.";
     }
    }return "";
   }catch(XmlException ex){return "The returned MusicXML is not complete readable XML: "+ex.Message;}
   catch(IOException ex){return ex.Message;}
  }
  public static string CheckResult(RepairResult result,RepairAttachment scope){
    if(result==null||String.IsNullOrWhiteSpace(result.Content)||result.PageKind=="non_music"||result.TextOnly)return "";
   bool textChart=result.Format=="txt"&&result.SourceNotation=="chords"&&!result.NotationLabelConflict&&TabParser.Parse(result.Content).TabBlockCount==0;
   string problem=result.Format=="musicxml"?Check(result.Content,scope.FirstMeasure,scope.LastMeasure):textChart?"":"This PDF music repair needs MusicXML to preserve written timing, source measure labels and notation. The text-only result remains a provisional reading; recover its missing structure from the original.";
   if(problem.Length>0){
    if(result.Format=="musicxml")result.Importable=false;result.CoverageStatus="partial";
    string range="Original page "+scope.SourcePage+(scope.FirstMeasure>0?", measures "+scope.FirstMeasure+" through "+scope.LastMeasure:"");
    if((result.MissingRanges??"").IndexOf(range+": returned measure encoding needs correction",StringComparison.Ordinal)<0)
     result.MissingRanges=(String.IsNullOrWhiteSpace(result.MissingRanges)?"":result.MissingRanges+"; ")+range+": returned measure encoding needs correction; missing source notes are not established by this check.";
    result.Validation="Passage assembly check failed: "+problem;
   }return problem;
  }
 }
}
