using System;
using System.Collections.Generic;

using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader {
 internal static class GuitarProLyricWords {
  private static readonly Lazy<HashSet<string>> Words=new Lazy<HashSet<string>>(ReadWords);
  private static HashSet<string> ReadWords() {
   var words=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
   using(var stream=typeof(GuitarProLyricWords).Assembly.GetManifestResourceStream("LyricWords.gz"))
   using(var gzip=new System.IO.Compression.GZipStream(stream,System.IO.Compression.CompressionMode.Decompress))
   using(var reader=new System.IO.StreamReader(gzip)){
    string line;while((line=reader.ReadLine())!=null)words.Add(line);
   }
   return words;
  }
  // GP5 uses spaces for both syllable and word breaks. Only suggest a join
  // if it forms one recognized word containing an otherwise unknown fragment.
  public static string Infer(BeatChart chart,int index) {
   if(String.IsNullOrWhiteSpace(chart.Beats[index].LyricCue))return null;
    string best=null;int longest=0;
    for(int start=Math.Max(0,index-3);start<=index;start++){
     string joined="";bool hasFragment=false;
     for(int j=start;j<chart.Beats.Count && j<start+4;j++){
      string cue=(chart.Beats[j].LyricCue??"").Trim();
      Match token=Regex.Match(cue,@"^([A-Za-z]+)([.,!?]?)$");
      if(!token.Success || (j>start && Char.IsUpper(cue[0])))break;
      string part=token.Groups[1].Value;joined+=part;
      hasFragment|=!Words.Value.Contains(part);
      int length=j-start+1;
      if(j>=index && length>=2 && hasFragment && Words.Value.Contains(joined)){
       if(length>longest){best=joined;longest=length;}
       else if(length==longest && !String.Equals(best,joined,StringComparison.OrdinalIgnoreCase))best=null;
      }
      if(token.Groups[2].Length>0)break;
     }
    }
    return best;
  }
 }
}
