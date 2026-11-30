package org.speaktab.practice;
import java.io.*;import java.util.*;import java.util.regex.*;import javax.xml.parsers.*;import org.w3c.dom.*;import alphaTab.model.*;
/** Restore explicit sounding harmonic metadata that the general MusicXML decoder omits. */
public final class HarmonicXml {
 private static Element child(Element e,String name){for(org.w3c.dom.Node n=e.getFirstChild();n!=null;n=n.getNextSibling())if(n instanceof Element&&n.getNodeName().equals(name))return (Element)n;return null;}
 private static String text(Element e,String name){Element n=child(e,name);return n==null?"":n.getTextContent().trim();}
 private static double number(Element e,String name,double fallback){try{return Double.parseDouble(text(e,name));}catch(Exception ex){return fallback;}}
 /** Give alphaTab enough tuning slots for a six-string five-line staff, without rewriting the source or printed clef. */
 public static byte[] decoderBytes(byte[] bytes){String xml=new String(bytes,java.nio.charset.StandardCharsets.UTF_8);if(!xml.contains("<software>SpeakTab score composer</software>"))return bytes;Matcher details=Pattern.compile("<staff-details>[\\s\\S]*?</staff-details>").matcher(xml);StringBuffer out=new StringBuffer();while(details.find()){String value=details.group();Matcher line=Pattern.compile("<staff-tuning line=\"(\\d+)\"").matcher(value);int count=0;while(line.find())count=Math.max(count,Integer.parseInt(line.group(1)));Matcher staff=Pattern.compile("<staff-lines>(\\d+)</staff-lines>").matcher(value);if(staff.find()&&count>Integer.parseInt(staff.group(1)))value=staff.replaceFirst("<staff-lines>"+count+"</staff-lines>");details.appendReplacement(out,Matcher.quoteReplacement(value));}details.appendTail(out);return out.toString().getBytes(java.nio.charset.StandardCharsets.UTF_8);}
 private static final class Mark {int part,bar,string,base,touch,midi;double at;String kind;}
 public static void apply(byte[] bytes,Score score)throws Exception{Vibrato.applyXml(bytes,score);
  int start=0;while(start<bytes.length&&bytes[start]<=32)start++;if(start>=bytes.length||bytes[start]!='<'||!new String(bytes,java.nio.charset.StandardCharsets.UTF_8).contains(" harmonic; base fret "))return;
  DocumentBuilderFactory factory=DocumentBuilderFactory.newInstance();factory.setFeature("http://apache.org/xml/features/disallow-doctype-decl",true);factory.setFeature("http://xml.org/sax/features/external-general-entities",false);factory.setFeature("http://xml.org/sax/features/external-parameter-entities",false);factory.setXIncludeAware(false);factory.setExpandEntityReferences(false);Document doc=factory.newDocumentBuilder().parse(new ByteArrayInputStream(bytes));ArrayList<Mark> marks=new ArrayList<>();int partIndex=0;
  for(org.w3c.dom.Node pn=doc.getDocumentElement().getFirstChild();pn!=null;pn=pn.getNextSibling())if(pn instanceof Element&&pn.getNodeName().equals("part")){
   Element part=(Element)pn;int bar=0;double divisions=1;int transpose=0;
   for(org.w3c.dom.Node mn=part.getFirstChild();mn!=null;mn=mn.getNextSibling())if(mn instanceof Element&&mn.getNodeName().equals("measure")){
    Element measure=(Element)mn;double at=0,previous=0;
    for(org.w3c.dom.Node nn=measure.getFirstChild();nn!=null;nn=nn.getNextSibling())if(nn instanceof Element){Element e=(Element)nn;String tag=e.getTagName();if(tag.equals("attributes")){divisions=number(e,"divisions",divisions);Element trans=child(e,"transpose");if(trans!=null)transpose=(int)number(trans,"chromatic",0)+12*(int)number(trans,"octave-change",0);continue;}if(tag.equals("backup")){at-=number(e,"duration",0)/divisions;continue;}if(tag.equals("forward")){at+=number(e,"duration",0)/divisions;continue;}if(!tag.equals("note"))continue;boolean chord=child(e,"chord")!=null;double onset=chord?previous:at;if(!chord){previous=at;if(child(e,"grace")==null)at+=number(e,"duration",0)/divisions;}
     Element notations=child(e,"notations"),technical=notations==null?null:child(notations,"technical"),harmonic=technical==null?null:child(technical,"harmonic");if(harmonic==null||child(harmonic,"sounding-pitch")==null)continue;
     Matcher metadata=Pattern.compile("^(natural|artificial) harmonic; base fret (\\d+); touch fret (\\d+); sounding ([A-G](?:#|b)?-?\\d+)$").matcher(text(technical,"other-technical"));if(!metadata.matches())continue;
     Mark mark=new Mark();mark.part=partIndex;mark.bar=bar;mark.at=onset;mark.string=(int)number(technical,"string",0);mark.kind=metadata.group(1);mark.base=Integer.parseInt(metadata.group(2));mark.touch=Integer.parseInt(metadata.group(3));mark.midi=ComposerScore.pitchValue(metadata.group(4));Element pitch=child(e,"pitch");if(pitch==null)continue;String spelled=text(pitch,"step")+(((int)number(pitch,"alter",0))==0?"":((int)number(pitch,"alter",0))==1?"#":((int)number(pitch,"alter",0))==-1?"b":"?")+text(pitch,"octave");ComposerScore.require(ComposerScore.pitchValue(spelled)+transpose==mark.midi,"The MusicXML harmonic's sounding pitch disagrees with its explicit metadata.");marks.add(mark);
    }bar++;
   }partIndex++;
  }
  for(Mark mark:marks){ComposerScore.require(mark.part<score.getTracks().getLength(),"The harmonic part was not found.");Track track=score.getTracks().get(mark.part);int matches=0;
   for(Staff staff:track.getStaves())if(mark.bar<staff.getBars().getLength())for(Voice voice:staff.getBars().get(mark.bar).getVoices())for(Beat beat:voice.getBeats())if(Math.abs(beat.getDisplayStart()/960-mark.at)<.00001)for(Note note:beat.getNotes())if(ScorePracticeText.stringNumber(note)==mark.string){
    double oldFret=note.getFret(),oldValue=note.getHarmonicValue();HarmonicType oldType=note.getHarmonicType();note.setFret(mark.base);note.setHarmonicType(mark.kind.equals("natural")?HarmonicType.Natural:HarmonicType.Artificial);note.setHarmonicValue(mark.touch-mark.base);
    if(Math.round(note.getRealValue())!=mark.midi){note.setFret(oldFret);note.setHarmonicType(oldType);note.setHarmonicValue(oldValue);throw new IllegalArgumentException("The harmonic's base, touching fret and decoded tuning do not match its sounding pitch.");}matches++;
   }ComposerScore.require(matches==1,"The explicit harmonic could not be matched to exactly one source note.");
  }
 }
}
