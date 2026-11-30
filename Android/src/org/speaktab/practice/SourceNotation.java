package org.speaktab.practice;
import java.util.*;import org.w3c.dom.*;
/** Retains original XML words, definitions and exact written note data alongside decoding. */
final class SourceNotation {
 final ArrayList<Map<String,String>> words=new ArrayList<>(),quietWords=new ArrayList<>(),notes=new ArrayList<>();String introduction="";
 static SourceNotation load(byte[] data,String name)throws Exception{
  SourceNotation out=new SourceNotation();if(!name.toLowerCase(Locale.ROOT).matches(".*\\.(xml|musicxml|mxl)$"))return out;Document d=MusicXmlTools.source(data,name);Element root=d.getDocumentElement();ArrayList<String> facts=new ArrayList<>();
  for(String tag:new String[]{"work-title","movement-title","creator","rights","credit-words","miscellaneous-field"}){NodeList list=root.getElementsByTagName(tag);for(int i=0;i<list.getLength();i++){Element e=(Element)list.item(i);String t=e.getTextContent().trim();if(!t.isEmpty())facts.add(tag+(e.hasAttribute("name")?" "+e.getAttribute("name"):e.hasAttribute("type")?" "+e.getAttribute("type"):"")+": "+t);}}
  out.introduction=String.join("\n",facts);int partIndex=0;for(Element part:MusicXmlTools.children(root,"part")){Map<String,String> directions=new LinkedHashMap<>(),readable=new LinkedHashMap<>(),rawNotes=new LinkedHashMap<>();out.words.add(directions);out.quietWords.add(readable);out.notes.add(rawNotes);double divisions=1;int mi=0;
   for(Element measure:MusicXmlTools.children(part,"measure")){double at=0,attack=0;for(Element e:MusicXmlTools.children(measure,"")){String tag=e.getTagName();if(tag.equals("attributes")){divisions=MusicXmlTools.number(e,"divisions",divisions);continue;}if(tag.equals("backup")){at-=MusicXmlTools.number(e,"duration",0)/divisions;continue;}if(tag.equals("forward")){at+=MusicXmlTools.number(e,"duration",0)/divisions;continue;}
    if(tag.equals("note")){boolean chord=ReadingImporter.child(e,"chord")!=null;if(!chord)attack=at;double length=MusicXmlTools.number(e,"duration",0)/divisions;if(!chord&&ReadingImporter.child(e,"grace")==null)at+=length;String key=key(mi,attack);Element pitch=ReadingImporter.child(e,"pitch"),unpitched=ReadingImporter.child(e,"unpitched");String text=pitch!=null?MusicXmlTools.text(pitch,"step")+" alter "+MusicXmlTools.number(pitch,"alter",0)+" octave "+MusicXmlTools.text(pitch,"octave"):unpitched!=null?"unpitched "+unpitched.getTextContent():"rest";String staff=MusicXmlTools.text(e,"staff"),voice=MusicXmlTools.text(e,"voice");StringBuilder details=new StringBuilder("Source note: "+text+", "+ReadingImporter.num(length)+" quarter-note beats, staff "+(staff.isEmpty()?"1":staff)+", voice "+(voice.isEmpty()?"1":voice));int dots=MusicXmlTools.children(e,"dot").size();if(dots>0)details.append(dots==1?", dotted":dots==2?", double-dotted":", triple-dotted");for(String nt:new String[]{"notations","lyric","accidental","time-modification"})for(Element n:MusicXmlTools.children(e,nt))details.append("; ").append(describe(n));append(rawNotes,key,details+".");continue;}
    if(tag.equals("direction")){double offset=MusicXmlTools.number(e,"offset",0)/divisions;String position=key(mi,at+offset),words=ordinaryDirection(e);append(directions,position,words);append(readable,position,words);}
    else if(tag.equals("harmony")){String position=key(mi,at),line="Source harmony: "+describe(e)+".";append(directions,position,line);append(readable,position,line);}
   }mi++;}partIndex++;
  }return out;
 }
 static String key(int measure,double q){return measure+":"+Math.round(q*960);}
 static void append(Map<String,String> map,String key,String line){map.put(key,map.getOrDefault(key,"")+(map.containsKey(key)?"\n":"")+line);}
 static String describe(Element e){ArrayList<String> result=new ArrayList<>();NamedNodeMap attrs=e.getAttributes();for(int i=0;i<attrs.getLength();i++){Node a=attrs.item(i);if(!a.getNodeName().matches("default-[xy]|relative-[xy]|font-.*|color"))result.add(a.getNodeName()+" "+a.getNodeValue());}for(Node n=e.getFirstChild();n!=null;n=n.getNextSibling()){if(n instanceof Element)result.add(describe((Element)n));else if(n.getNodeType()==Node.TEXT_NODE&&!n.getTextContent().trim().isEmpty())result.add(n.getTextContent().trim());}return e.getTagName()+(result.isEmpty()?"":" "+String.join(", ",result));}
 static String ordinaryDirection(Element direction){
  LinkedHashSet<String> lines=new LinkedHashSet<>();boolean metronome=false;
  for(Element type:MusicXmlTools.children(direction,"direction-type"))for(Element element:MusicXmlTools.children(type,"")){
   String tag=element.getTagName();
   if(tag.equals("metronome")){
    String unit=MusicXmlTools.text(element,"beat-unit"),per=MusicXmlTools.text(element,"per-minute");
    if(!per.isEmpty())lines.add(unit.equals("quarter")&&ReadingImporter.child(element,"beat-unit-dot")==null
      ?"Tempo: "+per+" beats per minute.":"Metronome: "+unit+" note equals "+per+".");
    else lines.add("Source direction: "+describe(element)+".");
    metronome=true;
   }else if(tag.equals("words")||tag.equals("rehearsal")){
    String value=element.getTextContent().trim();if(!value.isEmpty())lines.add(value+(value.matches(".*[.!?]")?"":"."));
   }else lines.add("Source direction: "+describe(element)+".");
  }
  Element sound=ReadingImporter.child(direction,"sound");
  if(!metronome&&sound!=null&&!sound.getAttribute("tempo").isEmpty())lines.add("Tempo: "+sound.getAttribute("tempo")+" beats per minute.");
  if(lines.isEmpty())lines.add("Source direction: "+describe(direction)+".");
  return String.join("\n",lines);
 }
 void apply(int part,Reading r){if(part>=words.size())return;r.readingIntroduction+=(introduction.isEmpty()?"":"\nOriginal source information:\n"+introduction);r.introduction+=(introduction.isEmpty()?"":"\nOriginal source information:\n"+introduction);Map<String,String> dirs=words.get(part),readable=quietWords.get(part),raw=notes.get(part);Set<String> used=new HashSet<>();for(Reading.Position p:r.positions){String key=key(p.measureIndex,Double.parseDouble(p.beat)-1),direction=String.join("\n",new LinkedHashSet<>(Arrays.asList(dirs.getOrDefault(key,"").split("\n"))));if(!direction.isEmpty()){String ordinary=ScorePracticeText.quietDirection(readable.getOrDefault(key,""));if(!ordinary.isEmpty()&&!r.readingIntroduction.contains(ordinary)&&!p.readingText.contains(ordinary)){p.readingText+="\n"+ordinary;if(!p.pairText.isEmpty())p.pairText+="\n"+ordinary;p.quietTieOnly=false;}p.markingText+="\n"+direction;p.detailText+="\n"+direction;used.add(key);}String exact=raw.get(key);if(exact!=null)p.detailText+="\n"+exact;}
  ArrayList<String> unplaced=new ArrayList<>();for(Map.Entry<String,String> e:dirs.entrySet())if(!used.contains(e.getKey())){String[] k=e.getKey().split(":");int measure=Integer.parseInt(k[0]);String label=String.valueOf(measure+1);for(Reading.Position p:r.positions)if(p.measureIndex==measure){label=p.measure;break;}String ordinary=ScorePracticeText.quietDirection(readable.getOrDefault(e.getKey(),""));if(!ordinary.isEmpty()&&!r.readingIntroduction.contains(ordinary))unplaced.add("Measure "+label+", beat "+ReadingImporter.num(1+Double.parseDouble(k[1])/960)+": "+ordinary);}if(!unplaced.isEmpty())r.readingIntroduction+="\nSource directions between decoded note positions:\n"+String.join("\n",unplaced);
  StringBuilder quiet=new StringBuilder(r.title+"\n"+r.readingIntroduction+"\n"),detail=new StringBuilder(r.title+"\n"+r.introduction+"\n");for(Reading.Position p:r.positions){if(!p.quietTieOnly)quiet.append(p.label()).append(": ").append(p.readingText).append('\n');detail.append(p.label()).append(": ").append(p.detailText).append('\n');}r.practiceFullText=quiet.toString();r.detailedFullText=detail.toString();
 }
}
