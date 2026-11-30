package org.speaktab.practice;

import java.util.*;
import alphaTab.model.*;

/** Source-based descriptions. No fingering or playing technique is invented. */
final class GuitarReadingText {
 static String dynamic(Beat b){
  if(b.isRest()||b.getNotes().getLength()==0)return "";
  Beat previous=b.getPreviousBeat();
  while(previous!=null&&(previous.isRest()||previous.getNotes().getLength()==0))previous=previous.getPreviousBeat();
  if(previous!=null&&previous.getDynamics()==b.getDynamics())return "";
  return dynamicName(b.getDynamics());
 }
 static String dynamicName(DynamicValue value){switch(value.toString().toLowerCase(Locale.ROOT)){
  case "ppp":return "pianississimo";case "pp":return "pianissimo";case "p":return "piano";case "mp":return "mezzo piano";
  case "mf":return "mezzo forte";case "f":return "forte";case "ff":return "fortissimo";case "fff":return "fortississimo";default:return "";
 }}
 static String bendAmount(double value){double semitones=Math.abs(value)/2;
  if(Math.abs(semitones-.5)<.001)return "quarter step";if(Math.abs(semitones-1)<.001)return "half step";
  if(Math.abs(semitones-2)<.001)return "whole step";return ReadingImporter.num(semitones)+" semitones";
 }
 static String bend(Note n){
  ArrayList<Double> values=new ArrayList<>();if(n.getBendPoints()!=null)for(BendPoint p:n.getBendPoints())if(values.isEmpty()||Math.abs(values.get(values.size()-1)-p.getValue())>.001)values.add(p.getValue());
  ArrayList<String> parts=new ArrayList<>();if(!values.isEmpty()){
   if(values.get(0)>0)parts.add((n.isContinuedBend()?"hold bend ":"pre-bend ")+bendAmount(values.get(0)));
   for(int i=1;i<values.size();i++){double from=values.get(i-1),to=values.get(i);if(to>from)parts.add((from==0?"bend ":"bend further to ")+bendAmount(to));else parts.add(to==0?"release to original pitch":"release to "+bendAmount(to));}
  }
  if(!parts.isEmpty())return String.join(", then ",parts);
  switch(n.getBendType().toString().toLowerCase(Locale.ROOT)){
   case "release":return "bend release";case "bendrelease":return "bend and release";case "hold":return "held bend";case "prebend":return "pre-bend";case "prebendbend":return "pre-bend then bend";case "prebendrelease":return "pre-bend and release";case "custom":return "custom bend";default:return "bend";
  }
 }
 static String slide(Note n){
  ArrayList<String> parts=new ArrayList<>();String in=n.getSlideInType().toString(),out=n.getSlideOutType().toString();
  if(in.equals("IntoFromBelow"))parts.add("slide in from below");else if(in.equals("IntoFromAbove"))parts.add("slide in from above");
  String label="";switch(out){case "Shift":label="shift slide";break;case "Legato":label="legato slide";break;case "OutUp":label="slide out upward";break;case "OutDown":label="slide out downward";break;case "PickSlideUp":label="pick slide upward";break;case "PickSlideDown":label="pick slide downward";break;}
  Note target=n.getSlideTarget();if((out.equals("Shift")||out.equals("Legato"))&&target!=null&&target.isStringed()&&ScorePracticeText.fretted(target)&&!target.isDead()&&target.getFret()>=0)label+=" to fret "+ReadingImporter.num(target.getFret());
  if(!label.isEmpty())parts.add(label);return String.join(", ",parts);
 }
 static String techniques(Note n,boolean detailed){
  ArrayList<String> parts=new ArrayList<>();if(detailed&&n.isPalmMute())parts.add("palm mute");if(detailed&&n.isLetRing())parts.add("let ring");
  if(n.isHammerPullOrigin())parts.add("hammer-on or pull-off");if(n.isHammerPullDestination())parts.add("hammer-on or pull-off arrival");
  if(n.isHarmonic())parts.add("harmonic "+n.getHarmonicType());if(n.getHasBend())parts.add(bend(n));if(n.isStaccato())parts.add("staccato");
  if(n.isTrill())parts.add(n.isStringed()&&ScorePracticeText.fretted(n)&&n.getTrillFret()>=0?"trill to fret "+ReadingImporter.num(n.getTrillFret()):"trill");
  String slide=slide(n);if(!slide.isEmpty())parts.add(slide);
  if(detailed&&n.getVibrato().getValue()!=0)parts.add(n.getVibrato().toString().equals("Wide")?"wide vibrato":"slight vibrato");
  if(n.getOrnament().getValue()!=0)parts.add(n.getOrnament().toString());return parts.isEmpty()?"":", "+String.join(", ",parts);
 }
 static String dots(Beat b){int count=(int)b.getDots();return count==1?"dotted, ":count==2?"double-dotted, ":count>2?"triple-dotted, ":"";}
 static String lyrics(Beat b){ArrayList<String> words=new ArrayList<>();if(b.getLyrics()!=null)for(String word:b.getLyrics())if(word!=null&&!word.trim().isEmpty())words.add(word);return String.join(" / ",words);}
 static String gradual(Beat b){String value=b.getCrescendo().toString().toLowerCase(Locale.ROOT);if(value.equals("none"))return "";Beat previous=b.getPreviousBeat();return previous!=null&&previous.getCrescendo()==b.getCrescendo()?"":value;}
 static void addStrokeCues(Beat beat,Set<String> cues){
  if(beat.isRest())return;
  if(beat.getPickStroke()==PickStroke.Down)cues.add("Downstrum.");
  if(beat.getPickStroke()==PickStroke.Up)cues.add("Upstrum.");
  switch(beat.getBrushType()){
   case BrushDown:cues.add("Downstrum.");break;
   case BrushUp:cues.add("Upstrum.");break;
   case ArpeggioDown:cues.add("Downward arpeggio.");break;
   case ArpeggioUp:cues.add("Upward arpeggio.");break;
   default:break;
  }
 }
 static String fullBeat(Beat b,Map<Note,Double> lengths){return fullBeat(b,lengths,Collections.emptyMap());}
 static String fullBeat(Beat b,Map<Note,Double> lengths,Map<Note,String> writtenNames){
  ArrayList<String> notes=new ArrayList<>();for(Note n:b.getNotes()){
   String name=ScorePracticeText.noteName(n,writtenNames);if(n.isStringed()&&ScorePracticeText.fretted(n))name=name.substring(0,name.indexOf(" (string "))+", string "+ScorePracticeText.stringNumber(n)+", fret "+ReadingImporter.num(n.getFret());
   String text=name+", "+dots(b)+ReadingImporter.num(SourceNoteLengths.duration(n,lengths))+" quarter-note beats";
   if(n.isTieDestination())text+=", tie continuation";if(n.isTieOrigin())text+=", tied onward";
   notes.add(text+techniques(n,true)+".");
  }
  StringBuilder out=new StringBuilder("Staff "+((int)b.getVoice().getBar().getStaff().getIndex()+1)+", voice "+((int)b.getVoice().getIndex()+1)+": ");
  if(b.isRest())out.append("Rest, ").append(ScorePracticeText.length(b.getDisplayDuration()/960)).append(".");else out.append(String.join(" ",notes));
  if(b.getVibrato()!=VibratoType.None)out.append(b.getVibrato()==VibratoType.Wide?" Wide vibrato on this beat.":" Slight vibrato on this beat.");
  if(b.getHasChord())out.append(" Chord: ").append(b.getChord().getName()).append('.');
  if(b.getText()!=null&&!b.getText().isEmpty())out.append(' ').append(b.getText()).append('.');
  String lyric=lyrics(b);if(!lyric.isEmpty())out.append(" Lyrics: ").append(lyric).append('.');
  if(b.getGraceType().getValue()!=0)out.append(" Grace notes.");
  MasterBar mb=b.getVoice().getBar().getMasterBar();if(b.getIndex()==0){out.append(" Time ").append(ReadingImporter.num(mb.getTimeSignatureNumerator())).append('/').append(ReadingImporter.num(mb.getTimeSignatureDenominator())).append('.');if(mb.isRepeatStart())out.append(" Repeat starts.");if(mb.isRepeatEnd())out.append(" Repeat ends, total plays ").append(ReadingImporter.num(mb.getRepeatCount())).append('.');if(mb.getSection()!=null)out.append(" Section: ").append(mb.getSection().getText()).append('.');}
  return out.toString();
 }
}
