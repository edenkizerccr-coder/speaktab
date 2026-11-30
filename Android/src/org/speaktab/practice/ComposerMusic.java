package org.speaktab.practice;

import java.util.*;

/** Preview and MusicXML output from the same validated applied composition. */
public final class ComposerMusic {
 private ComposerMusic(){}
 public static ScoreAudio.Plan audio(ComposerScore score,String partId,int first,int last,int speed){
  score.validate();ComposerScore.require(first>=1&&last>=first&&last<=score.measures,"Choose an existing first and last measure.");ComposerScore.require(speed>=25&&speed<=200,"Choose speed 25 to 200 percent.");if(!partId.isEmpty())score.part(partId);
  double secondsPerTick=60.0/score.tempo/ComposerScore.QUARTER*100/speed;
  long from=score.measureStart(first),to=score.measureStart(last+1);ScoreAudio.Plan plan=new ScoreAudio.Plan();plan.seconds=(to-from)*secondsPerTick;plan.initialBpm=score.tempo*speed/100.0;plan.notice="Applied composition, basic instrument sound. Unfilled time is rest.";
  ComposerScore.require(plan.seconds>0&&plan.seconds<=ScoreAudio.MAX_SECONDS,"Choose up to 30 minutes of music for one preview.");
  ArrayList<ComposerScore.Event> ordered=score.ordered();
  ComposerTies ties=new ComposerTies(score);
  for(ComposerScore.Event e:ordered)if(partId.isEmpty()||e.part.equals(partId)){
   long start=score.start(e),end=score.end(e);if(start>=to)continue;
   double gain=1;ComposerScore.Event lastDynamic=null;for(ComposerScore.Event candidate:ordered)if(candidate.part.equals(e.part)&&candidate.staff==e.staff&&score.start(candidate)<=start&&!candidate.dynamic.isEmpty())lastDynamic=candidate;if(lastDynamic!=null)gain=lastDynamic==e?MusicalMarks.gain(lastDynamic.dynamic):MusicalMarks.following(lastDynamic.dynamic);if(e.articulation.equals("accent"))gain*=1.18;if(e.articulation.equals("strong-accent"))gain*=1.35;List<ComposerScore.Pitch> played=new ArrayList<>(e.pitches);
   if(!e.arpeggio.isEmpty())played.sort(Comparator.comparingInt(pitch->(e.arpeggio.equals("down")?-1:1)*ComposerScore.pitchValue(pitch.name)));
   for(int i=0;i<played.size();i++){
    ComposerScore.Pitch n=played.get(i);
    if(ties.preceding(n)!=null)continue;
    long soundingEnd=ties.soundingEnd(n,end);
    if(soundingEnd<=from)continue;
    double endAt=(Math.min(to,soundingEnd)-from)*secondsPerTick;
    double beginAt=Math.max(0,start-from)*secondsPerTick;
    if(!e.arpeggio.isEmpty()&&start>=from)beginAt+=Math.min(.025,(endAt-beginAt)/(played.size()*3))*i;
    if(!n.tieNext&&e.articulation.equals("staccato"))endAt=beginAt+(endAt-beginAt)*.5;
    if(!n.tieNext&&e.articulation.equals("staccatissimo"))endAt=beginAt+(endAt-beginAt)*.25;
    ComposerScore.require(plan.tones.size()<100000,"Choose a smaller measure range for this preview.");
    ScoreAudio.Tone tone=new ScoreAudio.Tone(n.percussionKey>=0?n.percussionKey:ComposerScore.pitchValue(n.name),Math.min((Math.min(to,soundingEnd)-from)*secondsPerTick-0.001,beginAt+(e.stroke.isEmpty()?0:(e.stroke.equals("down")?score.part(e.part).tuning.length-n.string:n.string-1)*0.012)),endAt,Math.max(0,from-start)*secondsPerTick,n.percussionKey>=0,n.harmonic.isEmpty()?score.part(e.part).program():31,n.percussionKey>=0);tone.bank=score.part(e.part).instrument.equals("Ukulele")&&n.harmonic.isEmpty()?8:0;tone.gain=gain;if(!e.dynamic.isEmpty())tone.endGainRatio=MusicalMarks.following(e.dynamic)/Math.max(.01,MusicalMarks.gain(e.dynamic));tone.curve=Vibrato.curve(tone.curve,tone.end-tone.start+tone.age,e.vibrato);tone.sourceId=e.id;plan.tones.add(tone);}
  }
  ComposerExpression.audio(score,plan,first,speed);ComposerLegato.audio(score,plan);return plan;
 }
 static String escape(String text){
  StringBuilder s=new StringBuilder();for(int at=0;at<text.length();){int cp=text.codePointAt(at);at+=Character.charCount(cp);ComposerScore.require(cp==9||cp==10||cp==13||cp>=32&&cp<=0xd7ff||cp>=0xe000&&cp<=0xfffd||cp>=0x10000&&cp<=0x10ffff,"Text contains a character that cannot be written as MusicXML.");if(cp=='&')s.append("&amp;");else if(cp=='<')s.append("&lt;");else if(cp=='>')s.append("&gt;");else if(cp=='\"')s.append("&quot;");else if(cp=='\'')s.append("&apos;");else s.appendCodePoint(cp);}return s.toString();
 }
 private static String element(String name,Object value){return "<"+name+">"+escape(String.valueOf(value))+"</"+name+">";}
 private static final class Piece {
  int ticks,dots,actual,normal;String type;
  Piece(int ticks,String type,int dots,int actual,int normal){this.ticks=ticks;this.type=type;this.dots=dots;this.actual=actual;this.normal=normal;}
 }
 private static ArrayList<Piece> pieces(long length,ComposerScore.Duration preferred){
  ArrayList<Piece> options=new ArrayList<>(),result=new ArrayList<>();String[] types={"whole","half","quarter","eighth","16th","32nd","64th","128th"};
  int[][] ratios=preferred==null?new int[][]{{1,1},{3,2},{5,4},{7,4},{9,8}}:new int[][]{{preferred.actual,preferred.normal},{1,1}};
  for(int[] ratio:ratios)for(int i=0;i<types.length;i++)for(int dots=0;dots<=3;dots++){
   int ticks=ComposerScore.writtenDurationTicks(i,dots,ratio[0],ratio[1]);if(ticks>0)options.add(new Piece(ticks,types[i],dots,ratio[0],ratio[1]));
  }
  options.sort(Comparator.comparingInt((Piece p)->p.ticks).reversed().thenComparingInt(p->p.actual));
  while(length>0){Piece chosen=null;for(Piece p:options)if(p.ticks<=length){chosen=p;break;}if(chosen==null){chosen=new Piece((int)length,"",0,1,1);}result.add(chosen);length-=chosen.ticks;}
  return result;
 }
 private static void note(StringBuilder xml,ComposerScore currentScoreForXml,ComposerScore.Part part,ComposerScore.Event event,ComposerScore.Pitch pitch,Piece piece,boolean chord,boolean stop,boolean start,boolean first,boolean last){
  if(first&&!chord&&!event.dynamic.isEmpty()){
   xml.append("<direction><direction-type><dynamics><").append(event.dynamic).append("/></dynamics></direction-type>");
   if(part.grand())xml.append(element("staff",event.staff));
   xml.append("<sound dynamics=\"").append(Math.round(MusicalMarks.gain(event.dynamic)*90)).append("\"/></direction>");
  }
  xml.append(pitch==null&&currentScoreForXml==null?"<note print-object=\"no\">":"<note>");if(chord)xml.append("<chord/>");
  if(pitch==null)xml.append("<rest/>");else if(pitch.percussionKey>=0){String display=ComposerPercussion.display(pitch.percussionKey);xml.append("<unpitched>").append(element("display-step",display.substring(0,1))).append(element("display-octave",display.substring(1))).append("</unpitched>").append("<instrument id=\"").append(part.id).append("_D").append(pitch.percussionKey).append("\"/>");}else{
   String n=ComposerScore.canonicalPitch(pitch.name);int at=1,alter=0;while(at<n.length()&&!Character.isDigit(n.charAt(at))&&n.charAt(at)!='-'){char c=n.charAt(at++);alter+=c=='b'?-1:c=='x'?2:1;}
   xml.append("<pitch>").append(element("step",n.substring(0,1)));if(alter!=0)xml.append(element("alter",alter));xml.append(element("octave",Integer.parseInt(n.substring(at))+(part.writtenOctave()?1:0))).append("</pitch>");
  }
  xml.append(element("duration",piece.ticks));if(pitch!=null&&stop)xml.append("<tie type=\"stop\"/>");if(pitch!=null&&start)xml.append("<tie type=\"start\"/>");
  xml.append(element("voice",(event.staff-1)*4+event.voice));if(!piece.type.isEmpty()){xml.append(element("type",piece.type));for(int dot=0;dot<piece.dots;dot++)xml.append("<dot/>");}
  if(piece.actual!=piece.normal)xml.append("<time-modification>").append(element("actual-notes",piece.actual)).append(element("normal-notes",piece.normal)).append("</time-modification>");
  if(pitch!=null&&pitch.writtenAccidental&&!stop){
   String name=pitch.name, sign=name.substring(1).replaceAll("-?\\d+$","");
   String accidental=sign.equals("bb")?"flat-flat":sign.equals("b")?"flat":sign.equals("#")?"sharp":sign.equals("##")||sign.equals("x")?"double-sharp":"natural";
   xml.append(element("accidental",accidental));
  }
  if(pitch!=null&&pitch.percussionKey>=0&&ComposerPercussion.cross(pitch.percussionKey))xml.append("<notehead>x</notehead>");if(part.grand())xml.append(element("staff",event.staff));
  boolean fermata=event.fermata&&!chord&&last;
  boolean arpeggiated=pitch!=null&&!event.arpeggio.isEmpty()&&!stop;
  if(fermata||arpeggiated||pitch!=null&&(stop||start||!stop&&!event.vibrato.isEmpty()||pitch.string>0||!stop&&(pitch.finger>=0||pitch.bowedString>0)||first&&(!event.vibrato.isEmpty()||!event.bow.isEmpty()||!event.stroke.isEmpty()||!event.articulation.isEmpty()))){
   xml.append("<notations>");if(first)xml.append(ComposerLegato.xml(currentScoreForXml,event));if(first&&!event.articulation.isEmpty())xml.append("<articulations><").append(event.articulation).append("/></articulations>");if(first&&!chord&&!event.stroke.isEmpty())xml.append("<arpeggiate direction=\""+(event.stroke.equals("down")?"up":"down")+"\"/>");if(stop)xml.append("<tied type=\"stop\"/>");if(start)xml.append("<tied type=\"start\"/>");
   if(fermata)xml.append("<fermata/>");
   if(arpeggiated)xml.append("<arpeggiate direction=\"" + event.arpeggio + "\"/>");
   if(pitch!=null&&(pitch.string>0||!stop&&(!event.vibrato.isEmpty()||pitch.finger>=0||pitch.bowedString>0)||first&&!event.bow.isEmpty())){
    xml.append("<technical>");if(!stop)xml.append(Vibrato.xml(event.vibrato));if(first&&!event.bow.isEmpty())xml.append(event.bow.equals("up")?"<up-bow/>":"<down-bow/>");if(!stop&&pitch.finger>=0)xml.append(element("fingering",pitch.finger));if(!stop&&pitch.bowedString>0)xml.append(element("string",pitch.bowedString));if(pitch.string>0)xml.append(element("string",pitch.string)).append(element("fret",pitch.fret));if(!pitch.harmonic.isEmpty())xml.append(ComposerHarmonics.xml(pitch));xml.append("</technical>");
   }xml.append("</notations>");
  }
  if(pitch!=null&&first&&!event.lyric.isEmpty())xml.append("<lyric number=\"1\"><syllabic>single</syllabic>").append(element("text",event.lyric)).append("</lyric>");xml.append("</note>");
 }
 private static void rest(StringBuilder xml,ComposerScore.Part part,int staff,int voice,long length){ComposerScore.Event e=new ComposerScore.Event();e.staff=staff;e.voice=voice;for(Piece p:pieces(length,null))note(xml,null,part,e,null,p,false,false,false,false,false);}
 public static String xml(ComposerScore score)throws Exception {
  score.validate();StringBuilder xml=new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<score-partwise version=\"4.0\"><work>");xml.append(element("work-title",score.title)).append("</work><identification><encoding><software>SpeakTab for Android composer</software></encoding></identification><part-list>");
  for(ComposerScore.Part p:score.parts){xml.append("<score-part id=\"").append(p.id).append("\">").append(element("part-name",p.name));if(p.instrument.equals("Percussion")){for(int key=35;key<=81;key++){String id=p.id+"_D"+key;xml.append("<score-instrument id=\"").append(id).append("\">").append(element("instrument-name",ComposerPercussion.name(key))).append("</score-instrument><midi-instrument id=\"").append(id).append("\">").append(element("midi-channel",10)).append(element("midi-unpitched",key+1)).append("</midi-instrument>");}}else xml.append("<score-instrument id=\"").append(p.id).append("_I\">").append(element("instrument-name",p.instrument)).append("</score-instrument><midi-instrument id=\"").append(p.id).append("_I\">").append(element("midi-program",p.program()+1)).append("</midi-instrument>");xml.append("</score-part>");}
  xml.append("</part-list>");ArrayList<ComposerScore.Event> ordered=score.ordered();ComposerTies ties=new ComposerTies(score);
  for(ComposerScore.Part part:score.parts){xml.append("<part id=\"").append(part.id).append("\">");
   for(int number=1;number<=score.measures;number++){
    long begin=score.measureStart(number),barLength=score.measureTicks(number),end=begin+barLength;ComposerScore.Meter meter=score.meterAt(number);xml.append("<measure number=\"").append(number).append("\"");if(number==1&&score.pickupTicks>0)xml.append(" implicit=\"yes\"");xml.append("><attributes>").append(element("divisions",ComposerScore.QUARTER)).append("<key>").append(element("fifths",score.keyFifths)).append(element("mode",score.mode)).append("</key><time>").append(element("beats",meter.numerator)).append(element("beat-type",meter.denominator)).append("</time>");
    if(number==1){if(part.grand())xml.append("<staves>2</staves>");for(int staff=1;staff<=(part.grand()?2:1);staff++){
     String clef=part.instrument.equals("Percussion")?"percussion":part.tuning.length>0&&!part.standardStaff?"TAB":staff==2||part.instrument.equals("Bass")&&!part.writtenOctave()||part.instrument.equals("Cello")||part.instrument.equals("Timpani")?"F":part.instrument.equals("Viola")?"C":"G";
     xml.append("<clef number=\"").append(staff).append("\">").append(element("sign",clef)).append(element("line",clef.equals("TAB")?5:clef.equals("F")?4:clef.equals("C")?3:2)).append("</clef>");
    }
    if(part.tuning.length>0&&!part.standardStaff){xml.append("<staff-details>").append(element("staff-lines",part.tuning.length));for(int line=1;line<=part.tuning.length;line++){
     String n=ComposerScore.canonicalPitch(part.tuning[part.tuning.length-line]);int at=1,alter=0;while(at<n.length()&&!Character.isDigit(n.charAt(at))&&n.charAt(at)!='-'){char c=n.charAt(at++);alter+=c=='b'?-1:c=='x'?2:1;}
     xml.append("<staff-tuning line=\"").append(line).append("\">").append(element("tuning-step",n.substring(0,1)));if(alter!=0)xml.append(element("tuning-alter",alter));xml.append(element("tuning-octave",Integer.parseInt(n.substring(at)))).append("</staff-tuning>");
    }if(part.capo>0)xml.append(element("capo",part.capo));xml.append("</staff-details>");}
    if(part.writtenOctave())xml.append("<transpose><diatonic>0</diatonic><chromatic>0</chromatic><octave-change>-1</octave-change></transpose>");
    }
    xml.append("</attributes>");if(number==1)xml.append("<direction><direction-type><metronome><beat-unit>quarter</beat-unit>").append(element("per-minute",score.tempo)).append("</metronome></direction-type><sound tempo=\"").append(score.tempo).append("\"/></direction>");
    boolean firstLane=true;
    for(int staff=1;staff<=(part.grand()?2:1);staff++){
     TreeSet<Integer> voices=new TreeSet<>();for(ComposerScore.Event e:ordered)if(e.part.equals(part.id)&&e.staff==staff)voices.add(e.voice);if(voices.isEmpty())voices.add(1);
     for(int voice:voices){if(!firstLane)xml.append("<backup>").append(element("duration",barLength)).append("</backup>");firstLane=false;long cursor=begin;
      for(ComposerScore.Event e:ordered){if(!e.part.equals(part.id)||e.staff!=staff||e.voice!=voice||score.end(e)<=begin||score.start(e)>=end)continue;
       long start=Math.max(begin,score.start(e)),last=Math.min(end,score.end(e));if(start>cursor)rest(xml,part,staff,voice,start-cursor);
       if(start==score.start(e)&&!e.words.isEmpty()){xml.append("<direction><direction-type>").append(element("words",e.words)).append("</direction-type>");if(part.grand())xml.append(element("staff",e.staff));xml.append("</direction>");}
       if(start==score.start(e)&&e.harpPedals!=null){xml.append("<direction><direction-type><harp-pedals>");for(int pedal=0;pedal<7;pedal++)xml.append("<pedal-tuning>").append(element("pedal-step",ComposerScore.HARP_PEDALS[pedal])).append(element("pedal-alter",e.harpPedals[pedal])).append("</pedal-tuning>");xml.append("</harp-pedals></direction-type>");if(part.grand())xml.append(element("staff",e.staff));xml.append("</direction>");}
       long at=start;for(Piece p:pieces(last-start,ComposerScore.duration(e.duration))){boolean stop=at>score.start(e),tieStart=at+p.ticks<score.end(e),first=at==score.start(e);if(e.rest())note(xml,score,part,e,null,p,false,false,false,false,!tieStart);else for(int i=0;i<e.pitches.size();i++){ComposerScore.Pitch pitch=e.pitches.get(i);note(xml,score,part,e,pitch,p,i>0,stop||ties.preceding(pitch)!=null,tieStart||pitch.tieNext,first&&i==0,!tieStart);}at+=p.ticks;}cursor=last;
      }
      if(cursor<end)rest(xml,part,staff,voice,end-cursor);
     }
    }xml.append("</measure>");
   }xml.append("</part>");
  }return ComposerExpression.xml(score,xml.append("</score-partwise>\n").toString());
 }
}
