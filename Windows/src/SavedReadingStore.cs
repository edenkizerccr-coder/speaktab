using System;using System.IO;using System.Text;using System.Xml;using System.Xml.Serialization;
namespace AccessibleGuitarTabReader {
 using System.Collections.Generic;
 using System.Globalization;
 using System.Text.RegularExpressions;
 public sealed class SavedReadingData { public int Version=1;public BeatChart Chart;public string SourceText;public string RepairNotes;public int[] Tuning;public string UserProvidedTuning;public string SourceExtension;public string SourcePath;public SongWorkspace Workspace;public int NashvilleChoice; }
 public static class SavedReadingStore {
  public const string Header="# SPEAKTAB SAVED READING 1";
  const string Marker="\n## REOPENABLE READING DATA\n";
  public static string Encode(string report,SavedReadingData data){var xml=new XmlSerializer(typeof(SavedReadingData));using(var text=new StringWriter()){xml.Serialize(text,data);return Header+"\r\n"+report+"\r\n"+Marker+Convert.ToBase64String(Encoding.UTF8.GetBytes(text.ToString()))+"\r\n";}}
  public static string Report(string text){string normalized=text.Replace("\r\n","\n");int at=normalized.LastIndexOf(Marker,StringComparison.Ordinal);if(!normalized.StartsWith(Header+"\n",StringComparison.Ordinal)||at<0)throw new InvalidDataException("Missing saved reading data");return normalized.Substring(Header.Length+1,at-Header.Length-1).TrimEnd();}
  public static string WithWorkspace(string text,SongWorkspace workspace){var data=Decode(text);if(data==null)throw new InvalidDataException("Not a reopenable reading");data.Workspace=workspace;return Encode(Report(text),data);}
  public static string MusicFingerprint(string text){var data=Decode(text);if(data==null)return null;return data.Chart!=null&&!String.IsNullOrEmpty(data.Chart.LegacyMusicFingerprint)?data.Chart.LegacyMusicFingerprint:RawMusicFingerprint(data);}
  public static bool SameContent(string a,string b){return Comparable(a)==Comparable(b);}
  private static string Comparable(string text){if(text==null)return "";var data=Decode(text);if(data==null)return (text??"").Replace("\r\n","\n").TrimEnd();data.Workspace=null;return Encode(Report(text),data).Replace("\r\n","\n").TrimEnd();}
  public static SavedReadingData Decode(string text){if(!text.StartsWith(Header,StringComparison.Ordinal))return null;string normalized=text.Replace("\r\n","\n");int at=normalized.LastIndexOf(Marker,StringComparison.Ordinal);if(at<0)throw new InvalidDataException("Saved reading data is missing. Open the original music file; this text copy has been changed or truncated.");byte[] bytes=Convert.FromBase64String(normalized.Substring(at+Marker.Length).Trim());string xmlText=Encoding.UTF8.GetString(bytes);using(var input=new StringReader(xmlText))using(var reader=XmlReader.Create(input,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=32000000})){var data=(SavedReadingData)new XmlSerializer(typeof(SavedReadingData)).Deserialize(reader);if(data.Version!=1)throw new InvalidDataException("This saved reading version is unsupported.");if(data.Chart!=null&&(data.Chart.Beats==null||data.Chart.Beats.Count==0))throw new InvalidDataException("Saved reading contains no music.");if(data.Chart!=null){bool oldSchema=xmlText.IndexOf("<TupletActual>",StringComparison.Ordinal)<0&&xmlText.IndexOf("<TupletNormal>",StringComparison.Ordinal)<0&&data.Chart.Beats.Exists(b=>b.PlaybackNotes.Count>0||b.PlaybackRests.Count>0);if((oldSchema||HasOldTuplets(data.Chart))&&String.IsNullOrEmpty(data.Chart.LegacyMusicFingerprint))data.Chart.LegacyMusicFingerprint=RawMusicFingerprint(data,oldSchema);NormalizeLegacyTuplets(data.Chart);}if(data.Chart!=null && data.Chart.AudioGuideReadoutVersion==0 &&
      (!String.IsNullOrWhiteSpace(data.Chart.AudioSourcePath) || (data.Chart.AudioChordCues!=null && data.Chart.AudioChordCues.Count>0)) &&
      String.IsNullOrEmpty(data.Chart.LegacyMusicFingerprint))data.Chart.LegacyMusicFingerprint=RawMusicFingerprint(data);
    return data;}}
  private static string RawMusicFingerprint(SavedReadingData data,bool legacySchema=false){
   SongWorkspace workspace=data.Workspace;string tuning=data.UserProvidedTuning;int nashville=data.NashvilleChoice;
   string sound=data.Chart==null?null:data.Chart.PlaybackSound;
   try{
    data.Workspace=null;data.UserProvidedTuning=null;data.NashvilleChoice=0;
    if(data.Chart!=null)data.Chart.PlaybackSound=String.Empty;
    if(legacySchema&&data.Chart!=null)foreach(BeatStep step in data.Chart.Beats){
     foreach(PlaybackNote note in step.PlaybackNotes)note.LegacyTupletSerialization=true;
     foreach(ScoreRest rest in step.PlaybackRests)rest.LegacyTupletSerialization=true;
    }
    using(var sha=System.Security.Cryptography.SHA256.Create())
     return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(Encode("",data)))).Replace("-","");
   }finally{
    data.Workspace=workspace;data.UserProvidedTuning=tuning;data.NashvilleChoice=nashville;
    if(data.Chart!=null)data.Chart.PlaybackSound=sound;
    if(legacySchema&&data.Chart!=null)foreach(BeatStep step in data.Chart.Beats){
     foreach(PlaybackNote note in step.PlaybackNotes)note.LegacyTupletSerialization=false;
     foreach(ScoreRest rest in step.PlaybackRests)rest.LegacyTupletSerialization=false;
    }
   }
  }
  private static bool HasOldTuplets(BeatChart chart){
   foreach(BeatStep step in chart.Beats){
    string name;int actual,normal;
    foreach(PlaybackNote note in step.PlaybackNotes)
     if(TryOldTuplet(note.WrittenDurationName,out name,out actual,out normal))return true;
    foreach(ScoreRest rest in step.PlaybackRests)
     if(TryOldTuplet(rest.WrittenDurationName,out name,out actual,out normal))return true;
   }
   return false;
  }
  private sealed class DurationChange { public string Old, New; public int Actual, Normal; }
  private static readonly Regex OldTupletName=new Regex(@"^(?<name>.+?\b(?:note|rest)(?: with \d+ dots)?) in a (?<actual>\d+)-to-(?<normal>\d+) tuplet$",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
  private static readonly Regex ShortTupletName=new Regex(@"^(?<name>.+) tuplet (?<actual>\d+):(?<normal>\d+)$",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
  private static readonly Regex OldTupletPhrase=new Regex(@"\b(?:(?:(?:double|triple)-dotted |dotted )?(?:quadruple whole|double whole|whole|half|quarter|eighth|16th|32nd|64th|128th|256th) (?:note|rest)(?: with \d+ dots)?|measured length: \d+(?:\.\d+)? quarter-note beats?) (?:in a \d+-to-\d+ tuplet|tuplet \d+:\d+)\b",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
  private static bool TryOldTuplet(string value,out string name,out int actual,out int normal){
    name=String.Empty;actual=normal=0;Match match=OldTupletName.Match(value??String.Empty);if(!match.Success)match=ShortTupletName.Match(value??String.Empty);if(!match.Success)return false;
   if(!Int32.TryParse(match.Groups["actual"].Value,NumberStyles.None,CultureInfo.InvariantCulture,out actual)||
      !Int32.TryParse(match.Groups["normal"].Value,NumberStyles.None,CultureInfo.InvariantCulture,out normal)||
      actual<2||actual>32||normal<1||normal>32||actual==normal)return false;
   name=match.Groups["name"].Value;return true;
  }
  private static void NormalizeLegacyTuplets(BeatChart chart){
   foreach(BeatStep step in chart.Beats){
     var changes=new List<DurationChange>();
    foreach(PlaybackNote note in step.PlaybackNotes){
     string baseName;int actual,normal;bool old=TryOldTuplet(note.WrittenDurationName,out baseName,out actual,out normal);
     if(!old)continue;
     string prior=note.WrittenDurationName;
     note.TupletActual=actual;note.TupletNormal=normal;
      note.WrittenDurationName=baseName;
     changes.Add(new DurationChange{Old=prior,New=note.WrittenDurationName,Actual=actual,Normal=normal});
    }
    foreach(ScoreRest rest in step.PlaybackRests){
     string baseName;int actual,normal;bool old=TryOldTuplet(rest.WrittenDurationName,out baseName,out actual,out normal);
     if(!old)continue;
     string prior=rest.WrittenDurationName;
     rest.TupletActual=actual;rest.TupletNormal=normal;
      rest.WrittenDurationName=baseName;
     changes.Add(new DurationChange{Old=prior,New=rest.WrittenDurationName,Actual=actual,Normal=normal});
    }
    if(changes.Count==0)continue;
    step.SpokenText=NormalizeGeneratedText(step.SpokenText,changes);
    step.Detail=NormalizeGeneratedText(step.Detail,changes);
    var ratios=new HashSet<string>();
    foreach(DurationChange change in changes){
     string ratio=change.Actual+":"+change.Normal;if(!ratios.Add(ratio))continue;
     string oldNotation="Tuplet "+change.Actual+" in the time of "+change.Normal;
     step.Detail=RemoveLastGeneratedNotation(step.Detail,step.SpokenText,oldNotation);
     step.WrittenSourceNotes=RemoveLastGeneratedNotation(step.WrittenSourceNotes,null,oldNotation);
    }
   }
  }
  private static string NormalizeGeneratedText(string text,List<DurationChange> changes){
   if(String.IsNullOrEmpty(text))return text;
   int instruction=text.IndexOf("Written instruction:",StringComparison.OrdinalIgnoreCase);
   string generated=instruction<0?text:text.Substring(0,instruction);
   string suffix=instruction<0?String.Empty:text.Substring(instruction);
   var remaining=new List<DurationChange>(changes);
   generated=OldTupletPhrase.Replace(generated,match=>{
    int index=remaining.FindIndex(c=>String.Equals(c.Old,match.Value,StringComparison.OrdinalIgnoreCase));
    if(index<0)return match.Value;
    string replacement=remaining[index].New;remaining.RemoveAt(index);return replacement;
   });
   generated=Regex.Replace(generated,@",\s*tuplet begins,?\s*\d+ notes in the time of \d+",String.Empty,RegexOptions.IgnoreCase);
   generated=Regex.Replace(generated,@",\s*tuplet ends\b",String.Empty,RegexOptions.IgnoreCase);
   return generated+suffix;
  }
  private static string RemoveLastGeneratedNotation(string text,string spoken,string notation){
   if(String.IsNullOrEmpty(text))return text;
   int start=spoken==null?0:Math.Min(spoken.Length,text.Length);
   int at=text.LastIndexOf(notation,StringComparison.OrdinalIgnoreCase);
   if(at<start)return text;
   int after=at+notation.Length;
   if(after+2<=text.Length&&text.Substring(after,2)=="; ")after+=2;
   else if(at>=2&&text.Substring(at-2,2)=="; ")at-=2;
   else if(at>0&&text[at-1]==' ')at--;
   return text.Remove(at,after-at).TrimEnd();
  }
 }
}
