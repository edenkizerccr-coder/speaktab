package org.speaktab.practice;

import java.util.*;
import org.w3c.dom.*;

/** Describes the source's written key signature without guessing its major or minor tonic. */
final class WrittenKeySignature {
 private static final String[] SHARPS={"F-sharp","C-sharp","G-sharp","D-sharp","A-sharp","E-sharp","B-sharp"};
 private static final String[] FLATS={"B-flat","E-flat","A-flat","D-flat","G-flat","C-flat","F-flat"};
 private static final String[] COUNTS={"zero","one","two","three","four","five","six","seven"};
 private WrittenKeySignature(){}

 static void apply(byte[] source,String name,int partIndex,Reading reading)throws Exception{
  if(!name.toLowerCase(Locale.ROOT).matches(".*\\.(xml|musicxml|mxl)$"))return;
  Document document=MusicXmlTools.source(source,name);
  ArrayList<Element> parts=new ArrayList<>(MusicXmlTools.children(document.getDocumentElement(),"part"));
  if(partIndex<0||partIndex>=parts.size())return;
  Map<Integer,Integer> last=new HashMap<>();
  int measureIndex=0;
  for(Element measure:MusicXmlTools.children(parts.get(partIndex),"measure")){
   for(Element attributes:MusicXmlTools.children(measure,"attributes"))
    for(Element key:MusicXmlTools.children(attributes,"key")){
     int fifths;try{fifths=Integer.parseInt(ReadingImporter.value(key,"fifths").trim());}
     catch(NumberFormatException invalid){continue;}
     int staff=0;try{staff=Integer.parseInt(key.getAttribute("number"));}
     catch(NumberFormatException ignored){}
     if(staff<0||staff>128)staff=0;
     if(Objects.equals(last.get(staff),fifths))continue;
     last.put(staff,fifths);
     String scope=staff>0?"Staff "+staff+" key signature":"Key signature";
     String description=scope+(measureIndex==0?": ":" changes to ")+describe(fifths)+".";
     if(measureIndex==0){
      reading.openingFacts+=(reading.openingFacts.isEmpty()?"":"\n")+description;
      reading.readingIntroduction=description+"\n"+reading.readingIntroduction;
      reading.introduction=description+"\n"+reading.introduction;
     }else{
      Reading.Position first=null;
      for(Reading.Position position:reading.positions)
       if(position.measureIndex==measureIndex){first=position;break;}
      if(first==null){reading.readingIntroduction+="\nMeasure "+(measureIndex+1)+": "+description;continue;}
      first.readingText+=(first.readingText.isEmpty()?"":"\n")+description;
      if(!first.pairText.isEmpty())first.pairText+="\n"+description;
      first.markingText+=(first.markingText.isEmpty()?"":"\n")+description;
      first.detailText+=(first.detailText.isEmpty()?"":"\n")+description;
     }
    }
   measureIndex++;
  }
 }

 static String describe(int fifths){
  if(fifths==0)return "no sharps or flats";
  int count=Math.abs(fifths);
  String[] names=fifths>0?SHARPS:FLATS;
  if(count>names.length)return count+(fifths>0?" sharps":" flats");
  StringJoiner list=new StringJoiner(", ");
  for(int index=0;index<count;index++)list.add(names[index]);
  return COUNTS[count]+" "+(fifths>0?(count==1?"sharp":"sharps"):(count==1?"flat":"flats"))+", "+list.toString();
 }
}
