package org.speaktab.practice;

import java.io.IOException;
import java.util.ArrayList;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/** Conservative recognition of chord symbols actually printed in a text chart. */
final class ChartText {
 private static final String LETTER="[A-G](?:#|b)?(?:m(?:aj)?|M|maj|major|dim|aug|sus|add|no|dom|Δ|°|ø)?[0-9#b()+-]*(?:/[A-G](?:#|b)?)?";
 private static final String NUMBER="[b#]?[1-7](?:m(?:aj)?|M|maj|dim|aug|sus|add|no|dom|Δ|°|ø)?[0-9#b()+-]*(?:/[b#]?[1-7])?";
 private static final Pattern LETTER_SYMBOL=Pattern.compile("^"+LETTER+"$");
 private static final Pattern NUMBER_SYMBOL=Pattern.compile("^"+NUMBER+"$");
 private static final Pattern BRACKET=Pattern.compile("\\[([^]\\r\\n]{1,32})\\]");
 private static final Pattern NAMED=Pattern.compile("(?i)^\\s*(?:chord|chords)\\s*[:= -]\\s*(\\S+)");
 private static final Pattern SUFFIX=Pattern.compile("(?i)^\\s*(\\S+)\\s+chord(?:\\b|$)");
 private ChartText(){}

 static boolean number(String raw){return NUMBER_SYMBOL.matcher(raw).matches()&&!NashvilleNumbers.toChord(raw,"C").isEmpty();}
 static boolean letter(String raw){return LETTER_SYMBOL.matcher(raw).matches()&&!NashvilleNumbers.toNumber(raw,"C").isEmpty();}
 static boolean symbol(String raw){return letter(raw)||number(raw);}
 private static String bare(String raw){return raw.trim().replace('♯','#').replace('♭','b');}
 private static String explicit(String line){
  Matcher named=NAMED.matcher(line),suffix=SUFFIX.matcher(line);
  if(named.find()){String value=bare(named.group(1));return symbol(value)?value:"";}
  if(suffix.find()){String value=bare(suffix.group(1));return symbol(value)?value:"";}
  return "";
 }
 static void annotate(Reading.Position position){
  if(!position.chordName.isEmpty())return;
  for(String line:position.text.split("\\R")){
   String chord=explicit(line);
   if(!chord.isEmpty()){position.chordName=chord;return;}
   Matcher bracket=BRACKET.matcher(line);
   while(bracket.find()){chord=bare(bracket.group(1));if(symbol(chord)){position.chordName=chord;return;}}
  }
 }
 static ArrayList<Reading.Position> positions(String original)throws IOException{
  ArrayList<Reading.Position> chart=new ArrayList<>();
  String[] lines=original.replace("\r","").split("\n",-1);
  boolean found=false;
  for(String line:lines)if(isChordRow(line)||!explicit(line).isEmpty()||hasBracketChord(line)){found=true;break;}
  if(!found)return chart;
  int lineNumber=0;
  for(String line:lines){
   lineNumber++;
   String trimmed=line.trim();if(trimmed.isEmpty())continue;
   ArrayList<String> chords=chordRow(line);
   if(chords.isEmpty())chords=bracketChords(line);
   if(chords.isEmpty()){String chord=explicit(line);if(!chord.isEmpty())chords.add(chord);}
   if(chords.isEmpty())add(chart,lineNumber,line,"");
   else for(int i=0;i<chords.size();i++)add(chart,lineNumber,(chords.size()==1?line:"Supplied chord "+(i+1)+" of "+chords.size()+": "+chords.get(i)+". Original chart line: "+line),chords.get(i));
  }
  return chart;
 }
 private static void add(ArrayList<Reading.Position> chart,int line,String text,String chord)throws IOException{
  if(chart.size()>=100000)throw new IOException("The text chart has too many positions. Keep a shorter source chart and reopen it.");
  Reading.Position p=new Reading.Position(line-1,"","",text);p.chartLine=line;p.chordName=chord;chart.add(p);
 }
 private static boolean hasBracketChord(String line){return !bracketChords(line).isEmpty();}
 private static ArrayList<String> bracketChords(String line){
  ArrayList<String> out=new ArrayList<>();Matcher m=BRACKET.matcher(line);
  while(m.find()){String value=bare(m.group(1));if(symbol(value))out.add(value);}
  return out;
 }
 private static boolean isChordRow(String line){return !chordRow(line).isEmpty();}
 private static boolean comment(String line){return line.matches("^#{1,6}\\s+.*");}
 private static ArrayList<String> chordRow(String line){
  ArrayList<String> out=new ArrayList<>();String candidate=line.trim();
  if(comment(candidate)||candidate.isEmpty())return out;
  // Publisher charts sometimes put a whole lyric line in parentheses after
  // the supplied Nashville changes. Keep the original line in each position.
  candidate=candidate.replaceFirst("\\s+\\([^\\r\\n]+\\)\\s*$","");
  boolean named=candidate.matches("(?i)^chords?\\s*[:=-].*");
  if(named)candidate=candidate.replaceFirst("(?i)^chords?\\s*[:=-]\\s*","");
  candidate=candidate.replace('|',' ');
  for(String token:candidate.split("\\s+")){
   String value=bare(token);
   if(!symbol(value)){out.clear();return out;}
   out.add(value);
  }
  if(out.size()<2&&!named)out.clear();
  return out;
 }
}
