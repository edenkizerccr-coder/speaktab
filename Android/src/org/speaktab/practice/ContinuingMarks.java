package org.speaktab.practice;
import java.util.*;import alphaTab.model.*;
/** Main-reading boundaries for actual adjoining marked notes in each source lane. */
final class ContinuingMarks {
 static final class Span {String kind,startKey,endKey,lane;double start,end;Span(String k,String key,String l,double a,double z){kind=k;startKey=endKey=key;lane=l;start=a;end=z;}}
 static Map<String,String> build(Map<String,ArrayList<Beat>> groups,Map<Note,Double> lengths){
  ArrayList<Span> source=new ArrayList<>();
  for(Map.Entry<String,ArrayList<Beat>> group:groups.entrySet())for(Beat b:group.getValue())for(Note n:b.getNotes()){
   String lane="staff "+((int)b.getVoice().getBar().getStaff().getIndex()+1)+", voice "+((int)b.getVoice().getIndex()+1)+(n.isStringed()&&ScorePracticeText.fretted(n)?", string "+ScorePracticeText.stringNumber(n):"");
   double at=b.getAbsolutePlaybackStart(),end=at+SourceNoteLengths.duration(n,lengths)*960;
   VibratoType v=n.getVibrato()==VibratoType.None?b.getVibrato():n.getVibrato();
   if(v!=VibratoType.None)source.add(new Span(v==VibratoType.Wide?"wide vibrato":"slight vibrato",group.getKey(),lane,at,end));
   if(n.isPalmMute())source.add(new Span("palm mute",group.getKey(),lane,at,end));// Per-note let ring stays in full details; its damping endpoint is not the note duration.
  }
  source.sort(Comparator.comparingDouble(s->s.start));HashMap<String,Span> active=new HashMap<>();ArrayList<Span> merged=new ArrayList<>();
  for(Span s:source){String id=s.lane+"/"+s.kind;Span prior=active.get(id);if(prior!=null&&s.start<=prior.end+.001){if(s.end>prior.end){prior.end=s.end;prior.endKey=s.endKey;}}else{active.put(id,s);merged.add(s);}}
  LinkedHashMap<String,LinkedHashSet<String>> lines=new LinkedHashMap<>();for(Span s:merged){lines.computeIfAbsent(s.startKey,k->new LinkedHashSet<>()).add(s.kind+" starts ("+s.lane+").");lines.computeIfAbsent(s.endKey,k->new LinkedHashSet<>()).add(s.kind+" ends after this marked note ("+s.lane+").");}
  Map<String,String> result=new HashMap<>();for(Map.Entry<String,LinkedHashSet<String>> e:lines.entrySet())result.put(e.getKey(),String.join(" ",e.getValue()));return result;
 }
}
