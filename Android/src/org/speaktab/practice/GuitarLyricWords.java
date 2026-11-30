package org.speaktab.practice;

import java.io.*;import java.util.*;import java.util.regex.*;import java.util.zip.GZIPInputStream;import java.nio.charset.StandardCharsets;

/** A cautious English hint, separate from the supplied lyric and reading text. */
public final class GuitarLyricWords {
 private static volatile Set<String> words=Collections.emptySet();
 public static synchronized void load(InputStream source)throws IOException{
  if(!words.isEmpty()){source.close();return;}HashSet<String> loaded=new HashSet<>();try(BufferedReader reader=new BufferedReader(new InputStreamReader(new GZIPInputStream(source),StandardCharsets.UTF_8))){for(String line;(line=reader.readLine())!=null;)loaded.add(line.toLowerCase(Locale.ROOT));}words=Collections.unmodifiableSet(loaded);
 }
 static String infer(List<Reading.Position> positions,int index){
  if(words.isEmpty()||positions.get(index).lyricText.isEmpty())return "";String best="";int longest=0;
  for(int start=Math.max(0,index-3);start<=index;start++){String joined="";boolean fragment=false;
   for(int j=start;j<positions.size()&&j<start+4;j++){
    String cue=positions.get(j).lyricText.trim();Matcher token=Pattern.compile("^([A-Za-z]+)([.,!?]?)$").matcher(cue);
    if(!token.matches()||j>start&&Character.isUpperCase(cue.charAt(0)))break;
    String part=token.group(1);joined+=part;fragment|=!words.contains(part.toLowerCase(Locale.ROOT));int length=j-start+1;
    if(j>=index&&length>=2&&fragment&&words.contains(joined.toLowerCase(Locale.ROOT))){if(length>longest){best=joined;longest=length;}else if(length==longest&&!best.equalsIgnoreCase(joined))best="";}
    if(!token.group(2).isEmpty())break;
   }
  }return best;
 }
}
