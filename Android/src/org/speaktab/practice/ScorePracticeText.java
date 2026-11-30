package org.speaktab.practice;

import java.util.*;
import alphaTab.model.*;

/** Quiet presentation alongside the retained detailed import, never a music edit. */
final class ScorePracticeText {
 static final int VERSION=14;
 IdentityHashMap<Note,Double> sourceLengths=new IdentityHashMap<>();
 final IdentityHashMap<Note,String> writtenNames=new IdentityHashMap<>();
 boolean guitarPro;private Map<String,String> boundaries;
 String boundaries(String key){if(boundaries==null)boundaries=ContinuingMarks.build(beats,sourceLengths);return boundaries.getOrDefault(key,"");}
 private final LinkedHashMap<String,ArrayList<Beat>> beats=new LinkedHashMap<>();
 private final TreeMap<Integer,String> meters=new TreeMap<>();
 private final TreeMap<Double,Double> tempoChanges=new TreeMap<>();
 private double openingTempo=120;
 void add(String key,Beat beat,MasterBar bar){beats.computeIfAbsent(key,k->new ArrayList<>()).add(beat);meters.put((int)bar.getIndex(),ReadingImporter.num(bar.getTimeSignatureNumerator())+"/"+ReadingImporter.num(bar.getTimeSignatureDenominator()));for(Automation change:bar.getTempoAutomations())tempoChanges.put(bar.getStart()+bar.calculateDuration(false)*change.getRatioPosition(),change.getValue());}
 static String length(double amount){return ReadingImporter.num(amount)+(Math.abs(amount-1)<1e-9?" beat":" beats");}
 static boolean vocal(Track track){if(track==null)return false;String name=track.getName()==null?"":track.getName();return name.matches("(?i).*\\b(?:voice|vocals?|singer|choir|chorus|singstimme)\\b.*")||(track.getPlaybackInfo()!=null&&track.getPlaybackInfo().getProgram()>=52&&track.getPlaybackInfo().getProgram()<=54)||(name.matches("(?i).*\\b(?:soprano|alto|tenor|baritone)\\b.*")&&!name.matches("(?i).*\\b(?:guitar|gtr|bass|ukulele|sax|saxophone|trombone|recorder|clarinet)\\b.*"));}
 static boolean fretted(Track track){String name=track.getName()==null?"":track.getName();if(vocal(track)||name.matches("(?i).*\\b(bass clarinet|double bass|contrabass|bassoon|bass flute|bass trombone|bass saxophone|bass drum)\\b.*"))return false;if(name.matches("(?i).*\\b(keyboards?|piano|organ|synth|voice|vocals?|singer|violin|viola|cello|flute|trumpet|trombone|clarinet|saxophone|drums?|percussion|harp)\\b.*"))return false;if(name.matches("(?i).*\\b(guitar|gtr|bass|ukulele|mandolin|banjo|lute|bouzouki)\\b.*"))return true;return track.getPlaybackInfo().getProgram()>=24&&track.getPlaybackInfo().getProgram()<=39;}
 static boolean fretted(Note note){return fretted(note.getBeat().getVoice().getBar().getStaff().getTrack());}
 static boolean vocal(Note note){return note!=null&&note.getBeat()!=null&&note.getBeat().getVoice()!=null&&note.getBeat().getVoice().getBar()!=null&&note.getBeat().getVoice().getBar().getStaff()!=null&&vocal(note.getBeat().getVoice().getBar().getStaff().getTrack());}
 static int stringNumber(Note note){int count=(int)note.getBeat().getVoice().getBar().getStaff().getTuning().getLength();int source=(int)note.getString();return count>0&&source>=1&&source<=count?count-source+1:source;}
 String introduction(Score score,Track track){
  openingTempo=score.getTempo();
  StringBuilder text=new StringBuilder();if(!score.getArtist().isEmpty())text.append("Artist: ").append(score.getArtist()).append('\n');
  if(!meters.isEmpty())text.append("Time signature ").append(meters.firstEntry().getValue()).append(".\n");
  text.append("Tempo: ").append(ReadingImporter.num(score.getTempo())).append(" beats per minute.\n");
  String tuning=openingFacts(track);if(!tuning.isEmpty())text.append(tuning).append('\n');
  if(!score.getNotices().isEmpty())text.append(score.getNotices()).append('\n');if(!score.getInstructions().isEmpty())text.append(score.getInstructions()).append('\n');
  return text.append("Lengths use quarter-note beats. Imported notation is not fully verified.").toString();
 }
 static String openingFacts(Track track){if(!fretted(track)&&!vocal(track))return "Instrument part: "+track.getName()+".";if(vocal(track))return "Vocal part.";
  LinkedHashSet<String> facts=new LinkedHashSet<>();for(Staff staff:track.getStaves()){
   if(staff.getTuning().getLength()>0){ArrayList<String> tuning=new ArrayList<>();for(int i=0;i<staff.getTuning().getLength();i++)tuning.add(ReadingImporter.pitch((int)staff.getTuning().get(i)));facts.add("Tuning before capo, strings 1 to "+tuning.size()+": "+String.join(", ",tuning)+".");facts.add(staff.getCapo()==0?"No capo.":"Capo at fret "+ReadingImporter.num(staff.getCapo())+".");}
   else if(staff.getCapo()!=0)facts.add("Capo at fret "+ReadingImporter.num(staff.getCapo())+".");
  }return String.join("\n",facts);
 }
 static int midi(Note n){if(n.isPercussion()){InstrumentArticulation a=PercussionMapper.getArticulation(n);if(a!=null)return (int)a.getOutputMidiNumber();}return (int)n.getRealValue();}
 static String percussionName(Note n){int key=midi(n);return "Percussion "+(key>=35&&key<=81?ComposerPercussion.name(key):ReadingImporter.num(key));}
 String pitchName(Note n){return writtenNames.getOrDefault(n,ReadingImporter.pitch((int)n.getRealValue()));}
 static String noteName(Note n){return noteName(n,Collections.emptyMap());}
 static String noteName(Note n,Map<Note,String> writtenNames){
  String text=n.isDead()?"Muted note":n.isPercussion()?percussionName(n):writtenNames.getOrDefault(n,ReadingImporter.pitch((int)n.getRealValue()));
  if(n.isStringed()&&fretted(n))text+=" (string "+stringNumber(n)+", "+(n.getFret()==0?"open":"fret "+ReadingImporter.num(n.getFret()))+")";
  return text;
 }
 static boolean linkedTieDestination(Note n){return n.isTieDestination()&&n.getTieOrigin()!=null;}
 static String noteCues(Note n){
  return GuitarReadingText.techniques(n,false);
 }
 String durationAndCues(Note n,Beat b){
  double duration=SourceNoteLengths.duration(n,sourceLengths);
  StringBuilder s=new StringBuilder(GuitarReadingText.dots(b)+length(duration));
  if(n.isTieOrigin())s.append(", tied");
  if(n.isTieDestination()&&!linkedTieDestination(n))s.append(", tie continuation");
  return s.append(noteCues(n)).toString();
 }
 String text(String key){return text(key,false);}
 Set<String> expressionCues(String key){
  LinkedHashSet<String> cues=new LinkedHashSet<>();
  for(Beat beat:beats.get(key)){
   GuitarReadingText.addStrokeCues(beat,cues);
   if(guitarPro){
    String dynamic=GuitarReadingText.dynamic(beat),gradual=GuitarReadingText.gradual(beat);
    if(!dynamic.isEmpty())cues.add("Dynamics: "+dynamic+".");
    if(!gradual.isEmpty())cues.add(gradual+".");
   }
  }
  return cues;
 }
 String pairs(String key){for(Beat b:beats.get(key))for(Note n:b.getNotes())if(n.isStringed()&&fretted(n)&&stringNumber(n)>0&&n.getFret()>=0)return text(key,true);return "";}
 String text(String key,boolean pairs){
  ArrayList<String> lines=new ArrayList<>();LinkedHashSet<String> directions=new LinkedHashSet<>();
  for(Beat b:beats.get(key)){
   // Each beat/voice/staff keeps its own line and grouping boundary. Equal
   // length and technique groups within it can share their duration once.
   LinkedHashMap<String,ArrayList<String>> groups=new LinkedHashMap<>();
   if(b.isRest())lines.add("Rest, "+GuitarReadingText.dots(b)+length(b.getDisplayDuration()/960)+".");
   for(Note n:b.getNotes()){
    String name=noteName(n,writtenNames);if(pairs&&n.isStringed()&&fretted(n)&&stringNumber(n)>0&&n.getFret()>=0)name=stringNumber(n)+"-"+(n.isDead()?"X":ReadingImporter.num(n.getFret()));
    if(linkedTieDestination(n)){
     String cue=noteCues(n);
     if(!cue.isEmpty())directions.add(cue.replaceFirst("^[, ]+", "")+"."); // Independent technique cue only; never repeat the tied note.
     continue;
    }
    groups.computeIfAbsent(durationAndCues(n,b),k->new ArrayList<>()).add(name);
   }
   ArrayList<String> phrases=new ArrayList<>();for(Map.Entry<String,ArrayList<String>> group:groups.entrySet())phrases.add(String.join(", ",group.getValue())+", "+group.getKey()+".");
   if(!phrases.isEmpty())lines.add(String.join(" ",phrases));
   if(b.getGraceType().getValue()!=0)directions.add("Grace notes.");if(b.getHasChord())directions.add("Chord: "+b.getChord().getName()+".");
   if(b.getText()!=null&&!b.getText().isEmpty()&&!b.getText().toLowerCase(Locale.ROOT).matches("(?s).*(do not play again|don.t play again|tied continuation|tie continuation|tied from previous|parenthesized tab).*"))directions.add(b.getText()+".");if(b.getLyrics()!=null)for(String lyric:b.getLyrics())if(lyric!=null&&!lyric.isEmpty())directions.add("Lyrics: "+lyric+".");
   MasterBar mb=b.getVoice().getBar().getMasterBar();int mi=(int)mb.getIndex();
   double onset=mb.getStart()+b.getDisplayStart();Map.Entry<Double,Double> tempo=tempoChanges.floorEntry(onset+0.000001);
   if(tempo!=null&&Math.abs(tempo.getKey()-onset)<0.000001){Map.Entry<Double,Double> before=tempoChanges.lowerEntry(tempo.getKey());double previous=before==null?openingTempo:before.getValue();if(Math.abs(previous-tempo.getValue())>0.000001)directions.add("Tempo changes to "+ReadingImporter.num(tempo.getValue())+" beats per minute.");}
   if(b.getIndex()==0){Map.Entry<Integer,String> previous=meters.lowerEntry(mi);String meter=meters.get(mi);if(previous==null)directions.add("Time "+meter+".");else if(!meter.equals(previous.getValue()))directions.add("Time changes to "+meter+".");
    if(mb.isRepeatStart())directions.add("Repeat starts.");if(mb.isRepeatEnd())directions.add("Repeat ends, total plays "+ReadingImporter.num(mb.getRepeatCount())+".");if(mb.getSection()!=null)directions.add("Section: "+mb.getSection().getText()+".");}
  }
  directions.addAll(expressionCues(key));
  String bound=boundaries(key);if(!bound.isEmpty())directions.add(bound);lines.addAll(directions);return String.join("\n",lines);
 }
 boolean quietTieOnly(String key){
  boolean linked=false;
  for(Beat b:beats.get(key))for(Note n:b.getNotes()){
   if(!linkedTieDestination(n))return false;
   linked=true;
  }
  return linked&&text(key).isEmpty();
 }
 static String quietDirection(String text){return text.replaceAll("(?im)^.*(?:do not play again|don.t play again|tied continuation|tie continuation|tied from previous|parenthesized TAB)[^\\r\\n]*(?:\\r?\\n|$)", "").trim();}
 static boolean supported(String name){return name.toLowerCase(Locale.ROOT).matches(".*\\.(gp[345]?|gpx|xml|musicxml|mxl)$");}
 static boolean apply(Reading existing,Reading fresh){
  if(!existing.id.equals(fresh.id)||existing.positions.size()!=fresh.positions.size()||fresh.presentationVersion<VERSION)return false;
  boolean refreshWrittenPitch=existing.presentationVersion<VERSION&&fresh.originalName.toLowerCase(Locale.ROOT).matches(".*\\.(xml|musicxml|mxl)$");
  boolean migratedFrets=false;for(int i=0;i<existing.positions.size();i++){Reading.Position a=existing.positions.get(i),b=fresh.positions.get(i);boolean same=a.text.equals(b.text),legacy=existing.presentationVersion<9&&(fresh.openingFacts.startsWith("Instrument part:")||fresh.openingFacts.startsWith("Vocal part."))&&a.text.replaceAll(", string \\d+(?:\\.\\d+)?, fret -?\\d+(?:\\.\\d+)?","").equals(b.text);if(a.measureIndex!=b.measureIndex||!a.measure.equals(b.measure)||!a.beat.equals(b.beat)||!same&&!legacy&&!refreshWrittenPitch)return false;if(!same)migratedFrets=true;}
  if(migratedFrets){for(int i=0;i<existing.positions.size();i++)existing.positions.get(i).text=fresh.positions.get(i).text;existing.fullText=fresh.fullText;existing.introduction=fresh.introduction;}
  for(int i=0;i<existing.positions.size();i++){existing.positions.get(i).readingText=fresh.positions.get(i).readingText;existing.positions.get(i).pairText=fresh.positions.get(i).pairText;existing.positions.get(i).quietTieOnly=fresh.positions.get(i).quietTieOnly;existing.positions.get(i).detailText=fresh.positions.get(i).detailText;existing.positions.get(i).lyricText=fresh.positions.get(i).lyricText;existing.positions.get(i).chordName=fresh.positions.get(i).chordName;existing.positions.get(i).writtenTonic=fresh.positions.get(i).writtenTonic;existing.positions.get(i).markingText=fresh.positions.get(i).markingText;existing.positions.get(i).likelyWord=fresh.positions.get(i).likelyWord;}
  existing.practiceFullText=fresh.practiceFullText;existing.detailedFullText=fresh.detailedFullText;existing.readingIntroduction=fresh.readingIntroduction;existing.openingFacts=fresh.openingFacts;existing.presentationVersion=fresh.presentationVersion;return true;
 }
}
