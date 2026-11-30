using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using AlphaTab;
using AlphaTab.Core.EcmaScript;
using AlphaTab.Importer;
using AlphaTab.Exporter;
namespace AccessibleGuitarTabReader {
 public enum RepairScoreFormat { Automatic, MusicXml, GuitarProAndMusicXml, TextChart }
 public sealed class RepairFormatResult {
  public string ReaderPath, MusicXmlPath, GuitarProPath, Report;
  public bool MusicalDataMatches;
 }
 public static class RepairScoreFormats {
  static string D(double value){return Math.Round(value,6).ToString("0.######",CultureInfo.InvariantCulture);}
  // AlphaTab treats staff-lines as the size of its string-tuning array. A
  // normal five-line pitched staff may also carry a complete six-string tuning.
  // Adapt only the converter's copy; the authoritative XML stays byte-for-byte.
  public static byte[] ConverterXml(XmlDocument source,out bool adapted){
   var doc=(XmlDocument)source.CloneNode(true);adapted=false;
   foreach(XmlElement staff in doc.SelectNodes("//*[local-name()='staff-details']")){
    var tuning=staff.SelectNodes("*[local-name()='staff-tuning']").Cast<XmlElement>().ToArray();
    if(tuning.Length==0)continue;
    var lines=new List<int>();bool complete=true;
    foreach(var item in tuning){int line;if(!Int32.TryParse(item.GetAttribute("line"),out line)||line<1||item.SelectSingleNode("tuning-step")==null||item.SelectSingleNode("tuning-octave")==null){complete=false;break;}lines.Add(line);}
    if(!complete||!lines.OrderBy(n=>n).SequenceEqual(Enumerable.Range(1,tuning.Length)))throw new IOException("The supplied string tuning is incomplete or has duplicate line numbers. Keep MusicXML and review the tuning before Guitar Pro conversion.");
    var count=staff.SelectSingleNode("staff-lines");int declared=5;
    if(count!=null&&!Int32.TryParse(count.InnerText,out declared))throw new IOException("The supplied staff-line count is invalid. The MusicXML master is retained.");
    if(declared==tuning.Length)continue;
    if(count==null){count=doc.CreateElement("staff-lines");staff.PrependChild(count);}
    count.InnerText=tuning.Length.ToString(CultureInfo.InvariantCulture);adapted=true;
   }
   foreach(XmlElement part in doc.SelectNodes("/*[local-name()='score-partwise']/*[local-name()='part']")){
    var known=new Dictionary<string,XmlElement>();
    foreach(XmlElement measure in part.SelectNodes("measure")){
     var attributes=measure.SelectSingleNode("attributes") as XmlElement;
     if(attributes!=null)foreach(XmlElement staff in attributes.SelectNodes("staff-details[staff-tuning]"))known[staff.HasAttribute("number")?staff.GetAttribute("number"):"1"]=staff;
     foreach(string lane in measure.SelectNodes("note[notations/technical/string]").Cast<XmlElement>().Select(n=>n.SelectSingleNode("staff")==null?"1":n.SelectSingleNode("staff").InnerText).Distinct().ToArray()){
      if(known.ContainsKey(lane))continue;
      // An unplayed TAB staff alongside pitched staff notes describes one
      // performance. Share only its unambiguous explicit tuning, never notes.
      var donors=known.Where(k=>part.SelectSingleNode("measure/attributes/clef[@number='"+k.Key+"'][sign='TAB']")!=null&&part.SelectSingleNode("measure/note[staff='"+k.Key+"'][pitch]")==null).ToArray();
      if(donors.Length!=1)continue;
      int count=donors[0].Value.SelectNodes("staff-tuning").Count;
      if(measure.SelectNodes("note[notations/technical/string]").Cast<XmlElement>().Any(n=>(n.SelectSingleNode("staff")==null?"1":n.SelectSingleNode("staff").InnerText)==lane&&(Number(n.SelectSingleNode("notations/technical"),"string")<1||Number(n.SelectSingleNode("notations/technical"),"string")>count)))continue;
      if(attributes==null){attributes=doc.CreateElement("attributes");measure.PrependChild(attributes);}
      var copy=(XmlElement)donors[0].Value.CloneNode(true);copy.SetAttribute("number",lane);attributes.AppendChild(copy);known[lane]=copy;adapted=true;
     }
    }
   }
   return Encoding.UTF8.GetBytes(doc.OuterXml);
  }
  static IEnumerable<string> Notes(BeatChart c){return c.Beats.SelectMany(b=>b.PlaybackNotes.Select(n=>b.Bar+"|"+D(b.PlaybackQuarter)+"|"+D(n.Duration)+"|"+n.Midi+"|"+n.StringIndex+"|"+n.Fret+"|"+n.IsGrace+"|"+n.Tie+"|"+n.TieStart+"|"+D(n.StartGain)+"|"+D(n.EndGain))).OrderBy(n=>n,StringComparer.Ordinal);}
  static IEnumerable<string> Rests(BeatChart c){return c.Beats.Where(b=>b.PlaybackRests.Count>0).Select(b=>b.Bar+"|"+D(b.PlaybackQuarter)+"|"+String.Join(",",b.PlaybackRests.Select(r=>D(r.Duration)).OrderBy(x=>x))).OrderBy(n=>n,StringComparer.Ordinal);}
  static IEnumerable<string> CoreNotes(BeatChart c){return c.Beats.SelectMany(b=>b.PlaybackNotes.Select(n=>b.Bar+"|"+D(b.PlaybackQuarter)+"|"+D(n.Duration)+"|"+n.Midi+"|"+n.StringIndex+"|"+n.Fret+"|"+n.IsGrace+"|"+n.Tie+"|"+n.TieStart)).OrderBy(n=>n,StringComparer.Ordinal);}
  static bool Same(IEnumerable<string> a,IEnumerable<string> b){return a.SequenceEqual(b);}
  static bool GuitarSource(string path){
   var d=new XmlDocument{XmlResolver=null};using(var r=XmlReader.Create(path,new XmlReaderSettings{DtdProcessing=DtdProcessing.Ignore,XmlResolver=null}))d.Load(r);
   if(d.SelectNodes("//*[local-name()='technical']/*[local-name()='string']").Count==0)return false;
   string names=String.Join(" ",d.SelectNodes("//*[local-name()='score-part']/*[local-name()='part-name'] | //*[local-name()='score-instrument']/*[local-name()='instrument-name']").Cast<XmlNode>().Select(n=>n.InnerText));
   return System.Text.RegularExpressions.Regex.IsMatch(names,@"\bguitars?\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase)&&!System.Text.RegularExpressions.Regex.IsMatch(names,@"\b(piano|keyboard|orchestra|choir)\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
  }
  static double Number(XmlNode node,string child,double fallback=0){double n;return Double.TryParse(node.SelectSingleNode(child)==null?"":node.SelectSingleNode(child).InnerText,NumberStyles.Number,CultureInfo.InvariantCulture,out n)?n:fallback;}
  static void PreserveWords(AlphaTab.Model.Score score,XmlDocument source){
   var parts=source.SelectNodes("/*[local-name()='score-partwise']/*[local-name()='part']");
   for(int p=0;p<Math.Min(parts.Count,score.Tracks.Count);p++){
    var measures=parts[p].SelectNodes("measure");double divisions=1;
    for(int m=0;m<measures.Count;m++){
     var measure=measures[m];if(score.Tracks[p].Staves.Count==0||m>=score.Tracks[p].Staves[0].Bars.Count)continue;
     var beats=score.Tracks[p].Staves[0].Bars[m].Voices.SelectMany(v=>v.Beats).OrderBy(b=>b.PlaybackStart).ToArray();if(beats.Length==0)continue;
     double cursor=0;
     foreach(XmlNode node in measure.ChildNodes){
      if(node.LocalName=="attributes")divisions=Number(node,"divisions",divisions);
      else if(node.LocalName=="backup")cursor-=Number(node,"duration")/divisions;
      else if(node.LocalName=="forward")cursor+=Number(node,"duration")/divisions;
      else if(node.LocalName=="note"&&node.SelectSingleNode("chord|grace")==null)cursor+=Number(node,"duration")/divisions;
      else if(node.LocalName=="direction"){
       double at=cursor+Number(node,"offset")/divisions;var destination=beats.OrderBy(b=>Math.Abs(b.PlaybackStart-at*960)).First();
       foreach(XmlNode word in node.SelectNodes("direction-type/words")){
        string text=word.InnerText;if(String.IsNullOrWhiteSpace(text))continue;
        string location="Original measure "+measure.Attributes["number"].Value+", beat "+D(at+1)+": ";
        if((destination.Text??"").IndexOf(text,StringComparison.Ordinal)<0)destination.Text=(String.IsNullOrWhiteSpace(destination.Text)?"":destination.Text+"\n")+location+text;
       }
      }
     }
    }
   }
  }
  public static RepairFormatResult Save(string xmlPath,RepairScoreFormat choice){return SaveInternal(xmlPath,choice,null);}
  public static RepairFormatResult SaveComposition(string gpPath,string xml){
   string master=Path.ChangeExtension(gpPath,"musicxml");int n=2;while(File.Exists(master)&&File.ReadAllText(master)!=xml){master=Path.Combine(Path.GetDirectoryName(gpPath),Path.GetFileNameWithoutExtension(gpPath)+" - MusicXML master "+n+".musicxml");n++;}
   ComposerMusicXml.AtomicWrite(master,xml);return SaveInternal(master,RepairScoreFormat.GuitarProAndMusicXml,gpPath);
  }
  static RepairFormatResult SaveInternal(string xmlPath,RepairScoreFormat choice,string requestedGpPath){
   var result=new RepairFormatResult{ReaderPath=xmlPath,MusicXmlPath=xmlPath,Report="MusicXML master saved. Written source instructions remain available in this file."};
   if(choice==RepairScoreFormat.MusicXml||choice==RepairScoreFormat.TextChart||(choice==RepairScoreFormat.Automatic&&!GuitarSource(xmlPath))){result.Report=choice==RepairScoreFormat.Automatic?"Automatic chose MusicXML to retain the complete recovered score for its supplied instruments and notation. Guitar Pro plus MusicXML remains available as an explicit choice.":choice==RepairScoreFormat.TextChart?"The recovered source contains structured music, so its MusicXML master was retained. Text output is for genuine chord/lyric charts, not a downgrade of written notes or timing.":result.Report;return result;}
   string gpPath=requestedGpPath??Path.ChangeExtension(xmlPath,"gp");
   try{
    var sourceXml=new XmlDocument{XmlResolver=null};using(var reader=XmlReader.Create(xmlPath,new XmlReaderSettings{DtdProcessing=DtdProcessing.Ignore,XmlResolver=null}))sourceXml.Load(reader);
    bool adapted;var score=ScoreLoader.LoadScoreFromBytes(new Uint8Array(ConverterXml(sourceXml,out adapted)),new Settings());
    PitchVibrato.ApplyXml(score,sourceXml);PreserveWords(score,sourceXml);
    var references=sourceXml.SelectNodes("/*[local-name()='score-partwise']/*[local-name()='identification']/*[local-name()='miscellaneous']/*[local-name()='miscellaneous-field']").Cast<XmlNode>().Where(n=>n.Attributes["name"]!=null&&(n.Attributes["name"].Value.StartsWith(PdfSourceNotes.FieldPrefix,StringComparison.Ordinal)||n.Attributes["name"].Value.StartsWith(RepairSourceReferences.CompanionPrefix,StringComparison.Ordinal)));
    score.Notices=(score.Notices??"")+String.Join("\r\n\r\n",references.Select(n=>n.Attributes["name"].Value+"\r\n"+n.InnerText));
    var output=new Gp7Exporter().Export(score,new Settings());var bytes=new byte[(int)output.Length];for(int i=0;i<bytes.Length;i++)bytes[i]=(byte)output[i];
    if(requestedGpPath==null&&File.Exists(gpPath)&&!File.ReadAllBytes(gpPath).SequenceEqual(bytes)){int copy=2;string baseName=Path.Combine(Path.GetDirectoryName(xmlPath),Path.GetFileNameWithoutExtension(xmlPath));do{gpPath=baseName+" - Guitar Pro copy "+copy+".gp";copy++;}while(File.Exists(gpPath));}
    string temporary=gpPath+"."+Guid.NewGuid().ToString("N")+".tmp";File.WriteAllBytes(temporary,bytes);
    try{
     GuitarProSong song;string why;if(!GuitarProLoader.TryParse(temporary,out song,out why))throw new IOException("The Guitar Pro copy could not be reopened: "+why);
     string[] names;if(!MusicXmlLoader.TryInspect(xmlPath,out names,out why))throw new IOException(why);
     var differences=new List<string>();if(names.Length!=song.Tracks.Count)differences.Add("part count differs");
     var sourceParts=sourceXml.SelectNodes("/*[local-name()='score-partwise']/*[local-name()='part']");
     string[] specialized={"wedge","dashes","bracket","octave-shift","pedal","scordatura","harp-pedals","other-direction","other-notation","other-technical"};
     foreach(string mark in specialized)if(sourceXml.SelectNodes("//*[local-name()='"+mark+"']").Count>0)differences.Add("the source has "+mark+" markings retained in MusicXML; Guitar Pro notation coverage is not established");
     for(int i=0;i<Math.Min(names.Length,song.Tracks.Count);i++){
      BeatChart original,copy;if(!MusicXmlLoader.TryImport(xmlPath,i,out original,out why)||!GuitarProLoader.ConvertToChart(song,i+1,out copy,out why)){differences.Add("part "+(i+1)+" could not be compared: "+why);continue;}
      string label="part "+(i+1);
      if(!Same(CoreNotes(original),CoreNotes(copy)))differences.Add(label+": note pitches, frets, attacks, durations or ties differ");
      else if(!Same(Notes(original),Notes(copy)))differences.Add(label+": playback dynamics differ; checked pitches, frets, attacks, durations and ties match");
      if(!Same(Rests(original),Rests(copy)))differences.Add(label+": written rest positions differ");
      if(original.SourceStringCount!=copy.SourceStringCount||original.TuningIsSupplied!=copy.TuningIsSupplied||(original.TuningIsSupplied&&!(original.OpenMidiNotes??new int[0]).SequenceEqual(copy.OpenMidiNotes??new int[0])))differences.Add(label+": string-count or tuning metadata differs");
      if(original.PlaybackMeasures.Count!=copy.PlaybackMeasures.Count||Math.Abs(original.PlaybackEndQuarter-copy.PlaybackEndQuarter)>.00001)differences.Add(label+": measure or total timing differs");
      if(!Same(original.PlaybackTempos.Select(t=>D(t.Quarter)+"|"+D(t.Bpm)).Distinct(),copy.PlaybackTempos.Select(t=>D(t.Quarter)+"|"+D(t.Bpm)).Distinct()))differences.Add(label+": tempo changes differ");
      if(!Same(original.PlaybackMeasures.Select(m=>m.RepeatStart+"|"+m.RepeatEnd+"|"+m.RepeatCount+"|"+String.Join(",",m.EndingPasses)),copy.PlaybackMeasures.Select(m=>m.RepeatStart+"|"+m.RepeatEnd+"|"+m.RepeatCount+"|"+String.Join(",",m.EndingPasses))))differences.Add(label+": repeat or ending structure differs");
      if(!Same(original.Beats.Select(b=>b.LyricText??"").Where(x=>x.Length>0),copy.Beats.Select(b=>b.LyricText??"").Where(x=>x.Length>0)))differences.Add(label+": lyric placement or text differs");
      if(i<sourceParts.Count)foreach(XmlNode measure in sourceParts[i].SelectNodes("*[local-name()='measure']")){
       int number;if(!Int32.TryParse(measure.Attributes["number"].Value,out number)){differences.Add(label+": printed measure labels need the MusicXML master");break;}
       var copiedMeasure=song.Tracks[i].Measures.FirstOrDefault(m=>m.Number==number);string words=copiedMeasure==null?"":copiedMeasure.Section+"\n"+String.Join("\n",copiedMeasure.Beats.Select(b=>b.Text+" "+b.Notation));
       foreach(XmlNode word in measure.SelectNodes(".//*[local-name()='direction-type']/*[local-name()='words']"))if(word.InnerText.Trim().Length>0&&words.IndexOf(word.InnerText.Trim(),StringComparison.Ordinal)<0){differences.Add(label+", measure "+number+": a written instruction needs the MusicXML master");break;}
      }
     }
     result.MusicalDataMatches=differences.Count==0;
     // Keep the source XML even for matching musical data: GP has different
     // notation and direction vocabularies, so do not claim universal fidelity.
     if(choice==RepairScoreFormat.GuitarProAndMusicXml||result.MusicalDataMatches){File.Copy(temporary,gpPath,true);result.GuitarProPath=gpPath;}
     if(result.MusicalDataMatches&&result.GuitarProPath!=null)result.ReaderPath=gpPath;
     else if(choice==RepairScoreFormat.GuitarProAndMusicXml&&result.GuitarProPath!=null)result.ReaderPath=gpPath;
     result.Report=(result.GuitarProPath==null?"Automatic kept MusicXML because Guitar Pro conversion differs.":"Guitar Pro copy saved alongside its MusicXML master.")+" "+(result.MusicalDataMatches?"The reopened copy matches checked note pitches, string/fret data, timing, ties, rests, measure count, tuning and tempo changes. This does not verify every notation or instruction.":String.Join("; ",differences)+". Use the MusicXML master for the complete recovered notation.")+(adapted?" The converter used the supplied complete string tuning independently of the printed staff-line count; the MusicXML master was not changed.":"")+" All recovered written instructions and source metadata remain in the MusicXML master. Conversion does not independently verify the PDF transcription.";
    }finally{if(File.Exists(temporary))File.Delete(temporary);}
   }catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;result.Report="MusicXML master saved. A Guitar Pro copy could not be created: "+ex.GetBaseException().Message+". The recovered MusicXML remains available.";}
   File.WriteAllText(Path.ChangeExtension(xmlPath,"format-report.txt"),result.Report,new UTF8Encoding(false));return result;
  }
 }
}
