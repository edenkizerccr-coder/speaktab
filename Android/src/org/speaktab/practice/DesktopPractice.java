package org.speaktab.practice;

import java.math.BigDecimal;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Map;
import java.util.function.BiFunction;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import org.w3c.dom.Element;
import org.w3c.dom.Node;

final class DesktopPractice {
 private static final Pattern SPOKEN_BEAT=Pattern.compile("(?i)\\bbeat\\s+(\\d+(?:\\.\\d+)?)(?:\\s+(and|e|a))?\\b");
 private static final Pattern REPORT_APPENDIX=Pattern.compile("(?m)^## (?:Reading notes|Personal practice notes|IMPORTED SOURCE TEXT OR SCORE SUMMARY)\\s*$");

 static String musicalReport(String report){
  Matcher appendix=REPORT_APPENDIX.matcher(report);
  return appendix.find()?report.substring(0,appendix.start()).stripTrailing():report;
 }

 static void restore(Reading reading,Element chart,Element workspace)throws Exception{
  if(workspace==null)return;
  ArrayList<Element> beats=elements(ReadingImporter.child(chart,"Beats"));
  Map<String,Integer> targets=new HashMap<>();
  for(int i=0;i<reading.positions.size();i++){
   Reading.Position position=reading.positions.get(i);
   String key=coordinate(position.measure,position.beat);
   if(key!=null)targets.merge(key,i,(a,b)->-1);
  }
  apply(reading,workspace,(index,measure)->target(beats,targets,index,measure));
 }

 private static void apply(Reading reading,Element workspace,BiFunction<String,String,Integer> target)throws Exception{
  int current=target.apply(ReadingImporter.value(workspace,"Position"),"");
  if(current>=0)reading.current=current;

  String practice=ReadingImporter.value(workspace,"PracticeXml");
  if(!practice.isEmpty()){
   Element state=ReadingImporter.xml(practice.getBytes(StandardCharsets.UTF_8)).getDocumentElement();
   if(state.getNodeName().equals("practice")){
    StringBuilder unmatched=new StringBuilder();
    long order=0;
    java.util.Set<Integer> importedBookmarks=new java.util.HashSet<>();
    for(Element item:elements(state)){
     String measure=item.getAttribute("measure"),index=item.getAttribute("position");
     int match=target.apply(index,measure);
     if(item.getNodeName().equals("mark")){
      if(match>=0){
       Reading.Position position=reading.positions.get(match);
       if(!position.bookmark){position.bookmark=true;position.bookmarkOrder=++order;importedBookmarks.add(match);}
      }
     }else if(item.getNodeName().equals("note")&&!item.getTextContent().isBlank()){
      String note=item.getTextContent();
      if(match>=0){
       Reading.Position position=reading.positions.get(match);
       position.note=append(position.note,note);
      }else unmatched.append("Imported desktop note").append(measure.isEmpty()?"":" at measure "+measure)
       .append(" (desktop position ").append(index).append("):\n").append(note).append("\n\n");
     }
    }
    int recent=target.apply(state.getAttribute("bookmark"),"");
    if(recent>=0&&(!reading.positions.get(recent).bookmark||importedBookmarks.contains(recent))){
     Reading.Position position=reading.positions.get(recent);
     position.bookmark=true;position.bookmarkOrder=++order;
    }
    reading.generalNote=append(reading.generalNote,unmatched.toString().stripTrailing());
   }
  }
  if(ReadingImporter.value(workspace,"LoopEnabled").equals("true")){
   int first=target.apply(ReadingImporter.value(workspace,"LoopStart"),"");
   int last=target.apply(ReadingImporter.value(workspace,"LoopEnd"),"");
   if(first>=0&&last>=first)addPassage(reading,first,last);
  }
 }

 static void applyToScore(Reading reading,byte[] saved)throws Exception{
  String text=ReadingImporter.decode(saved).replace("\r\n","\n");
  int at=text.lastIndexOf(ReadingImporter.MARKER);
  if(!text.startsWith(ReadingImporter.HEADER+"\n")||at<0)
   throw new Exception("Choose the complete Windows saved text reading.");
  Element root=ReadingImporter.savedRoot(text,at);
  Element workspace=ReadingImporter.child(root,"Workspace");
  Element chart=ReadingImporter.child(root,"Chart");
  String hash=ReadingImporter.value(workspace,"SourceSha256");
  if(!hash.matches("[a-f0-9]{64}"))
   throw new Exception("Open the original score on Windows and save a fresh Text reading with Control+S, then copy it to Android.");
  String part=ReadingImporter.value(chart,"SelectedPartIndex");
  if(!reading.id.startsWith(hash+"-"))
   throw new Exception("This saved reading belongs to a different original score. Open the same MusicXML or Guitar Pro file used on Windows.");
  if(!part.matches("[0-9]{1,4}")||!reading.id.equals(hash+"-"+part))
   throw new Exception("This saved reading belongs to another musical part. Open that part and try again.");
  ArrayList<Element> beats=elements(ReadingImporter.child(chart,"Beats"));
  ArrayList<Element> measures=elements(ReadingImporter.child(chart,"PlaybackMeasures"));
  Map<String,Integer> targets=new HashMap<>();
  for(int i=0;i<reading.positions.size();i++){
   Reading.Position position=reading.positions.get(i);
   double beat=number(position.beat);
   if(Double.isFinite(beat))targets.merge(position.measureIndex+":"+Math.round((beat-1)*960),i,(a,b)->-1);
  }
  int[] matches=new int[beats.size()];
  java.util.Arrays.fill(matches,-1);
  for(int measure=0;measure<measures.size();measure++){
   Element item=measures.get(measure);
   int first=index(ReadingImporter.value(item,"FirstStep")),after=index(ReadingImporter.value(item,"AfterStep"));
   double start=number(ReadingImporter.value(item,"StartQuarter"));
   if(first<0||after<first||after>beats.size()||!Double.isFinite(start))continue;
   for(int i=first;i<after;i++){
    double onset=number(ReadingImporter.value(beats.get(i),"PlaybackQuarter"));
    if(Double.isFinite(onset)&&onset>=start)
     matches[i]=targets.getOrDefault(measure+":"+Math.round((onset-start)*960),-1);
   }
  }
  if(java.util.Arrays.stream(matches).noneMatch(i->i>=0))
   throw new Exception("The saved reading and this score have no matching beat positions.");
  apply(reading,workspace,(position,measure)->{
   int i=index(position);
   if(i<0||i>=beats.size())return -1;
   if(!measure.isEmpty()&&!measure.equals(ReadingImporter.value(beats.get(i),"Bar")))return -1;
   return matches[i];
  });
 }

 private static int index(String value){
  return value.matches("[0-9]{1,6}")?Integer.parseInt(value):-1;
 }

 private static double number(String value){
  try{return Double.parseDouble(value);}catch(NumberFormatException e){return Double.NaN;}
 }

 private static String append(String current,String extra){
  if(extra.isEmpty()||("\n\n"+current+"\n\n").contains("\n\n"+extra+"\n\n"))return current;
  return current.isEmpty()?extra:current+"\n\n"+extra;
 }

 private static void addPassage(Reading reading,int first,int last){
  if(reading.passages.size()>=100)return;
  String name="Windows practice loop";
  String candidate=name;
  for(int suffix=2;;suffix++){
   boolean used=false;
   for(Reading.Passage existing:reading.passages){
    if(existing.name.equalsIgnoreCase(candidate)){
     if(existing.first==first&&existing.last==last)return;
     used=true;
    }
   }
   if(!used){reading.passages.add(new Reading.Passage(candidate,first,last));return;}
   candidate=name+" "+suffix;
  }
 }

 private static ArrayList<Element> elements(Element parent){
  ArrayList<Element> result=new ArrayList<>();
  if(parent!=null)for(Node n=parent.getFirstChild();n!=null;n=n.getNextSibling())if(n instanceof Element)result.add((Element)n);
  return result;
 }

 private static int target(ArrayList<Element> beats,Map<String,Integer> targets,String index,String declaredMeasure){
  if(!index.matches("[0-9]{1,6}"))return -1;
  int at=Integer.parseInt(index);
  if(at>=beats.size())return -1;
  Element step=beats.get(at);
  String measure=ReadingImporter.value(step,"Bar");
  if(!declaredMeasure.isEmpty()&&!measure.equals(declaredMeasure))return -1;
  String beat=ReadingImporter.value(step,"Beat");
  Matcher found=SPOKEN_BEAT.matcher(ReadingImporter.value(step,"SpokenText"));
  if(found.find()){
   BigDecimal value=new BigDecimal(found.group(1));
   String subdivision=found.group(2);
   if(subdivision!=null){
    String offset=subdivision.equalsIgnoreCase("e")?"0.25":subdivision.equalsIgnoreCase("and")?"0.5":"0.75";
    value=value.add(new BigDecimal(offset));
   }
   beat=value.toPlainString();
  }
  return targets.getOrDefault(coordinate(measure,beat),-1);
 }

 private static String coordinate(String measure,String beat){
  if(!measure.matches("[0-9]+[A-Za-z]?")||!beat.matches("[0-9]+(?:\\.[0-9]+)?"))return null;
  return measure+":"+new BigDecimal(beat).stripTrailingZeros().toPlainString();
 }
}
