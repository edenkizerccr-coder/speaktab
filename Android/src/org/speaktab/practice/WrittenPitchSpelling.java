package org.speaktab.practice;

import java.util.*;
import org.w3c.dom.*;

/** Written MusicXML pitch names for decoded notes at the same onset, staff and MIDI value. */
final class WrittenPitchSpelling {
 private final ArrayList<Map<String,String>> parts=new ArrayList<>();

 static WrittenPitchSpelling load(byte[] bytes,String name)throws Exception{
  WrittenPitchSpelling result=new WrittenPitchSpelling();
  if(!name.toLowerCase(Locale.ROOT).matches(".*\\.(xml|musicxml|mxl)$"))return result;
  Document source=MusicXmlTools.source(bytes,name);
  for(Element part:MusicXmlTools.children(source.getDocumentElement(),"part")){
   Map<String,String> pitches=new HashMap<>();result.parts.add(pitches);
   double divisions=1;int measureIndex=0;
   for(Element measure:MusicXmlTools.children(part,"measure")){
    double at=0,attack=0;
    for(Element item:MusicXmlTools.children(measure,"")){
     String tag=item.getTagName();
     if(tag.equals("attributes")){divisions=MusicXmlTools.number(item,"divisions",divisions);continue;}
     if(tag.equals("backup")){at-=MusicXmlTools.number(item,"duration",0)/divisions;continue;}
     if(tag.equals("forward")){at+=MusicXmlTools.number(item,"duration",0)/divisions;continue;}
     if(!tag.equals("note"))continue;
     boolean chord=ReadingImporter.child(item,"chord")!=null;
     if(!chord)attack=at;
     if(!chord&&ReadingImporter.child(item,"grace")==null)
      at+=MusicXmlTools.number(item,"duration",0)/divisions;
     Element pitch=ReadingImporter.child(item,"pitch");
     if(pitch==null)continue;
     String step=MusicXmlTools.text(pitch,"step").trim().toUpperCase(Locale.ROOT);
     String octaveText=MusicXmlTools.text(pitch,"octave").trim();
     String alterText=MusicXmlTools.text(pitch,"alter").trim();
     if(!step.matches("[A-G]")||!octaveText.matches("-?[0-9]{1,2}"))continue;
     int octave=Integer.parseInt(octaveText),staff=1;
     String staffText=MusicXmlTools.text(item,"staff").trim();
     if(staffText.matches("[0-9]{1,2}"))staff=Integer.parseInt(staffText);
     double alter;
     try{alter=alterText.isEmpty()?0:Double.parseDouble(alterText);}catch(NumberFormatException e){continue;}
     if(!Double.isFinite(alter)||alter!=Math.rint(alter)||alter<-2||alter>2)continue;
     int pitchClass;
     switch(step.charAt(0)){
      case 'C':pitchClass=0;break;case 'D':pitchClass=2;break;case 'E':pitchClass=4;break;
      case 'F':pitchClass=5;break;case 'G':pitchClass=7;break;case 'A':pitchClass=9;break;
      default:pitchClass=11;
     }
     int midi=(octave+1)*12+pitchClass+(int)alter;
     if(midi<0||midi>127||staff<1)continue;
     String accidental=alter==-2?" double flat":alter==-1?" flat":alter==1?" sharp":alter==2?" double sharp":"";
     String spelling=step+accidental+octave;
     String key=key(measureIndex,attack,staff,midi);
     String earlier=pitches.get(key);
     if(earlier==null)pitches.put(key,spelling);
     else if(!earlier.equals(spelling))pitches.put(key,""); // Ambiguous enharmonic unison: keep the decoder fallback.
    }
    measureIndex++;
   }
  }
  return result;
 }

 String name(int part,int measure,double quarterBeat,int staff,int midi){
  if(part<0||part>=parts.size())return "";
  return parts.get(part).getOrDefault(key(measure,quarterBeat,staff,midi),"");
 }

 private static String key(int measure,double quarterBeat,int staff,int midi){
  return measure+":"+Math.round(quarterBeat*960)+":"+staff+":"+midi;
 }
}
