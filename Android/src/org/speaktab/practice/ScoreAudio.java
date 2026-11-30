package org.speaktab.practice;

import java.util.*;
import java.security.MessageDigest;
import java.nio.charset.StandardCharsets;
import org.w3c.dom.*;
import alphaTab.model.*;
import alphaTab.importer.ScoreLoader;
import alphaTab.midi.MidiPlaybackController;
import alphaTab.core.ecmaScript.Uint8Array;

/** A bounded written-order pitch/rhythm preview, independent of Android audio. */
final class ScoreAudio {
 static final int RATE=22050;
 static final double MAX_SECONDS=30*60;
 static final class Tone {
  String sourceId="";int bank;double[] curve;double gain=1,endGainRatio=1;final int midi,program;final double start,end,age;final boolean percussion,samplePercussion;
  Tone withExpression(Tone source){bank=source.bank;gain=source.gain;endGainRatio=source.endGainRatio;curve=source.curve;sourceId=source.sourceId;return this;}
  Tone withGain(double value){gain=value;return this;}
  Tone(int midi,double start,double end,double age,boolean percussion){this(midi,start,end,age,percussion,-1,percussion);}
  Tone(int midi,double start,double end,double age,boolean percussion,int program,boolean samplePercussion){this.midi=midi;this.start=start;this.end=end;this.age=age;this.percussion=percussion;this.program=program;this.samplePercussion=samplePercussion;}
 }
 static final class Plan {
  final ArrayList<Tone> tones=new ArrayList<>();double seconds,initialBpm=120;int instrumentProgram,instrumentBank;String notice="Written order once. Expressive techniques are approximate.";
  final NavigableMap<Double,Integer> positions=new TreeMap<>();
 }
 private static final class Written {
  String vibrato="";int midi,string,program=-1;double gain=1;double quarter,length;boolean tie,percussion;
  Written(int midi,int string,double q,double length,boolean tie,boolean percussion){this.midi=midi;this.string=string;quarter=q;this.length=length;this.tie=tie;this.percussion=percussion;}
 }
 static final class TempoMap {
  final TreeMap<Double,Double> changes=new TreeMap<>();
  TempoMap(double initial){changes.put(0.0,120.0);put(0,initial);}
  void put(double q,double bpm){if(Double.isFinite(q)&&q>=0&&Double.isFinite(bpm)&&bpm>=10&&bpm<=1000)changes.put(q,bpm);}
  double seconds(double quarter){double result=0,last=0,bpm=changes.firstEntry().getValue();for(Map.Entry<Double,Double> e:changes.entrySet()){if(e.getKey()>quarter)break;result+=(e.getKey()-last)*60/bpm;last=e.getKey();bpm=e.getValue();}return result+(quarter-last)*60/bpm;}
 }
 static Plan load(byte[] bytes,Reading reading,int first,int endExclusive,int speed)throws Exception {
  return load(bytes,reading,first,endExclusive,speed,false);
 }
 static Plan load(byte[] bytes,Reading reading,int first,int endExclusive,int speed,boolean followForm)throws Exception {
  if(first<0||endExclusive<=first||endExclusive>reading.positions.size())throw new Exception("Choose a valid playback passage.");
  if(speed<25||speed>200)throw new Exception("Playback speed must be 25 to 200 percent.");
  byte[] hash=MessageDigest.getInstance("SHA-256").digest(bytes);StringBuilder id=new StringBuilder();for(byte b:hash)id.append(String.format(Locale.ROOT,"%02x",b&255));
  if(!reading.id.startsWith(id+"-"))throw new Exception("The retained original does not match this reading. No audio was played.");
  if(ScorePracticeText.supported(reading.originalName))return score(bytes,reading,first,endExclusive,speed,followForm);
  String text=ReadingImporter.decode(bytes);
  if(text.startsWith(ReadingImporter.HEADER))return saved(text,reading,first,endExclusive,speed);
  throw new Exception("This text reading has no retained playable note data. Open its Guitar Pro or MusicXML original for audio.");
 }
 private static Plan score(byte[] bytes,Reading r,int first,int end,int speed,boolean followForm)throws Exception {
  byte[] decoder=HarmonicXml.decoderBytes(bytes);Uint8Array input=new Uint8Array(decoder.length);for(int i=0;i<decoder.length;i++)input.set(i,decoder[i]&255);
  Score score=ScoreLoader.loadScoreFromBytes(input,null);HarmonicXml.apply(bytes,score);int part=Integer.parseInt(r.id.substring(r.id.lastIndexOf('-')+1));
  Track track=null;int visible=0;for(Track candidate:score.getTracks()){
   boolean hasPositions=false;for(Staff staff:candidate.getStaves())for(Bar bar:staff.getBars())for(Voice voice:bar.getVoices())for(Beat beat:voice.getBeats())if(!beat.isEmpty())hasPositions=true;
   if(hasPositions){if(visible==part){track=candidate;break;}visible++;}
  }
  if(track==null)throw new Exception("The selected music part was not found.");
  TempoMap tempo=new TempoMap(score.getTempo()>0?score.getTempo():120);
  for(MasterBar bar:score.getMasterBars())for(Automation a:bar.getTempoAutomations())tempo.put((bar.getStart()+bar.calculateDuration(false)*a.getRatioPosition())/960,a.getValue());
  double from=quarter(score,r.positions.get(first)),to=end<r.positions.size()?quarter(score,r.positions.get(end)):0;
  if(end==r.positions.size()){MasterBar last=score.getMasterBars().get((int)score.getMasterBars().getLength()-1);to=(last.getStart()+last.calculateDuration(false))/960;}
  ArrayList<Written> notes=new ArrayList<>();IdentityHashMap<Note,Double> sourceLengths=SourceNoteLengths.load(bytes,r.originalName,track);
  for(Staff staff:track.getStaves())for(Bar bar:staff.getBars())for(Voice voice:bar.getVoices())for(Beat beat:voice.getBeats())for(Note note:beat.getNotes()){
   if(note.isTieDestination())continue;double length=0;Note at=note;HashSet<Note> seen=new HashSet<>();
   while(at!=null&&seen.add(at)&&seen.size()<10000){length+=sourceLengths.getOrDefault(at,at.getBeat().getPlaybackDuration()/960);at=at.getTieDestination();}
   if(note.isDead()||note.isPalmMute()||note.isStaccato())length=Math.min(length,.20);
   Written sound=new Written(ScorePracticeText.midi(note),(int)note.getString(),beat.getAbsolutePlaybackStart()/960,Math.max(.01,length),false,note.isPercussion()||note.isDead());sound.vibrato=note.getVibrato()==VibratoType.None?(beat.getVibrato()==VibratoType.None?"":beat.getVibrato()==VibratoType.Wide?"wide":"slight"):note.getVibrato()==VibratoType.Wide?"wide":"slight";sound.gain=MusicalMarks.gain(beat.getDynamics().toString().toLowerCase(Locale.ROOT));if(note.isHarmonic()&&note.getString()>0)sound.program=31;notes.add(sound);
  }
  NavigableMap<Double,Integer> positions=new TreeMap<>();
  int lastMeasure=-1;
  for(int i=0;i<r.positions.size();i++){
   Reading.Position position=r.positions.get(i);
   double at=quarter(score,position);
   if(lastMeasure!=position.measureIndex){
    double start=score.getMasterBars().get(position.measureIndex).getStart()/960;
    positions.putIfAbsent(start,i);
    lastMeasure=position.measureIndex;
   }
   positions.putIfAbsent(at,i);
  }
  Plan result=followForm&&end==r.positions.size()
   ? performance(score,notes,tempo,positions,r.positions.get(first).measureIndex,from,to,speed)
   : timedPlan(notes,tempo,positions,from,to,speed);
  result.instrumentProgram=(int)track.getPlaybackInfo().getProgram();result.instrumentBank=track.getName().toLowerCase(Locale.ROOT).contains("ukulele")&&result.instrumentProgram==24?8:0;
  for(int i=0;i<result.tones.size();i++){Tone n=result.tones.get(i);if(n.program<0)n.bank=result.instrumentBank;result.tones.set(i,new Tone(n.midi,n.start,n.end,n.age,n.percussion,n.program>=0?n.program:result.instrumentProgram,track.isPercussion()).withExpression(n));}return result;
 }
 static ArrayList<Integer> performanceOrder(Score score){
  MidiPlaybackController controller=new MidiPlaybackController(score);
  ArrayList<Integer> order=new ArrayList<>();
  int measures=(int)score.getMasterBars().getLength();
  for(int visits=0;!controller.getFinished();visits++){
   int index=(int)controller.getIndex();
   if(index<0||index>=measures||visits>=10000)return null;
   controller.processCurrent();
   if(controller.getShouldPlay())order.add(index);
   controller.moveNext();
  }
  return order;
 }
 private static Plan performance(Score score,ArrayList<Written> notes,TempoMap tempo,NavigableMap<Double,Integer> positions,int startMeasure,double from,double to,int speed)throws Exception{
  ArrayList<Integer> order=performanceOrder(score);
  if(order==null)return unresolvedForm(notes,tempo,positions,from,to,speed);
  int first=order.indexOf(startMeasure);
  if(first<0)return unresolvedForm(notes,tempo,positions,from,to,speed);
  int expected=startMeasure;
  boolean changed=false;
  for(int i=first;i<order.size();i++)if(order.get(i)!=expected++){changed=true;break;}
  if(!changed&&expected==score.getMasterBars().getLength())return timedPlan(notes,tempo,positions,from,to,speed);
  Plan output=new Plan();
  int ranges=0;
  for(int start=first;start<order.size();){
   int end=start;
   while(end+1<order.size()&&order.get(end+1)==order.get(end)+1)end++;
   if(++ranges>512)return unresolvedForm(notes,tempo,positions,from,to,speed);
   MasterBar left=score.getMasterBars().get(order.get(start)),right=score.getMasterBars().get(order.get(end));
   double rangeStart=start==first?from:left.getStart()/960;
   double rangeEnd=(right.getStart()+right.calculateDuration(false))/960;
   if(rangeEnd<=rangeStart)return unresolvedForm(notes,tempo,positions,from,to,speed);
   Plan section=timedPlan(notes,tempo,positions,rangeStart,rangeEnd,speed);
   if(start==first)output.initialBpm=section.initialBpm;
   for(Tone tone:section.tones){
    if(start!=first&&tone.age>0)continue;
    if(output.tones.size()>=100000)throw new Exception("The played form has too many notes. Choose a shorter practice range.");
    output.tones.add(new Tone(tone.midi,tone.start+output.seconds,tone.end+output.seconds,tone.age,
     tone.percussion,tone.program,tone.samplePercussion).withExpression(tone));
   }
   for(Map.Entry<Double,Integer> position:section.positions.entrySet())
    output.positions.put(output.seconds+position.getKey(),position.getValue());
   output.seconds+=section.seconds;
   if(output.seconds>MAX_SECONDS)throw new Exception("The played form exceeds 30 minutes. Choose a shorter practice range.");
   start=end+1;
  }
  output.notice="Following supplied playback repeats and jumps. Expressive techniques are approximate.";
  return output;
 }
 private static Plan unresolvedForm(ArrayList<Written> notes,TempoMap tempo,NavigableMap<Double,Integer> positions,double from,double to,int speed)throws Exception{
  Plan output=timedPlan(notes,tempo,positions,from,to,speed);
  output.notice="The marked playback route could not be resolved. Playing written order once.";
  return output;
 }
 private static double quarter(Score score,Reading.Position p)throws Exception {
  if(p.measureIndex<0||p.measureIndex>=score.getMasterBars().getLength())throw new Exception("The playback measure was not found.");
  double beat=Double.parseDouble(p.beat);return score.getMasterBars().get(p.measureIndex).getStart()/960+beat-1;
 }
 private static double value(Element e,String name,double fallback){try{double n=Double.parseDouble(ReadingImporter.value(e,name));return Double.isFinite(n)?n:fallback;}catch(Exception ex){return fallback;}}
 private static Plan saved(String text,Reading r,int first,int end,int speed)throws Exception {
  String normalized=text.replace("\r\n","\n");int split=normalized.lastIndexOf(ReadingImporter.MARKER);if(split<0)throw new Exception("The saved score data is missing.");
  Element root=ReadingImporter.xml(Base64.getMimeDecoder().decode(normalized.substring(split+ReadingImporter.MARKER.length()).trim())).getDocumentElement();Element chart=ReadingImporter.child(root,"Chart"),beats=ReadingImporter.child(chart,"Beats");
  if(beats==null)throw new Exception("This saved reading has no playable score data. Open its original score.");
  TempoMap tempo=new TempoMap(120);Element tempos=ReadingImporter.child(chart,"PlaybackTempos");if(tempos!=null)for(Node n=tempos.getFirstChild();n!=null;n=n.getNextSibling())if(n instanceof Element){Element t=(Element)n;tempo.put(value(t,"Quarter",0),value(t,"Bpm",120));}
  ArrayList<Element> writtenBeats=new ArrayList<>();for(Node n=beats.getFirstChild();n!=null;n=n.getNextSibling())if(n instanceof Element)writtenBeats.add((Element)n);
  double from=savedQuarter(r,first,writtenBeats),to=end<r.positions.size()?savedQuarter(r,end,writtenBeats):Double.NaN;
  ArrayList<Written> notes=new ArrayList<>();double lastEnd=0;
  for(Node n=beats.getFirstChild();n!=null;n=n.getNextSibling())if(n instanceof Element){Element b=(Element)n;double q=value(b,"PlaybackQuarter",-1);if(q<0)throw new Exception("This saved reading has no reliable note timing. Open its original score for audio.");
   Element sounds=ReadingImporter.child(b,"PlaybackNotes");if(sounds!=null)for(Node sn=sounds.getFirstChild();sn!=null;sn=sn.getNextSibling())if(sn instanceof Element){Element s=(Element)sn;int midi=(int)value(s,"Midi",-1);double length=value(s,"Duration",0);if(midi>=0&&length>0){Written note=new Written(midi,(int)value(s,"StringIndex",-1),q,length,ReadingImporter.value(s,"Tie").equals("true"),ReadingImporter.value(s,"IsPercussion").equals("true"));String vib=ReadingImporter.value(s,"Vibrato").toLowerCase(Locale.ROOT);note.vibrato=vib.contains("wide")?"wide":vib.contains("slight")||vib.equals("vibrato")?"slight":"";notes.add(note);lastEnd=Math.max(lastEnd,q+length);}}
  }
  if(Double.isNaN(from)||end<r.positions.size()&&Double.isNaN(to))throw new Exception("The saved timing does not match this passage. Open its original score for audio.");
  if(end==r.positions.size())to=Math.max(lastEnd,value(chart,"PlaybackEndQuarter",0));
  // Saved playback MIDI pitches already include capo and source transposition.
  notes.sort(Comparator.comparingDouble(n->n.quarter));HashMap<String,Written> prior=new HashMap<>();ArrayList<Written> tied=new ArrayList<>();
  for(Written note:notes){String key=note.string+":"+note.midi;Written previous=prior.get(key);if(note.tie&&previous!=null&&previous.quarter+previous.length>=note.quarter-.00001)previous.length=Math.max(previous.length,note.quarter+note.length-previous.quarter);else{tied.add(note);prior.put(key,note);}}
  NavigableMap<Double,Integer> positions=new TreeMap<>();
  Map<String,List<Integer>> byMeasure=new LinkedHashMap<>();
  for(int i=0;i<r.positions.size();i++)byMeasure.computeIfAbsent(r.positions.get(i).measure,key->new ArrayList<>()).add(i);
  Map<String,TreeSet<Double>> sourceByMeasure=new HashMap<>();
  for(Element beat:writtenBeats){
   double at=value(beat,"PlaybackQuarter",-1);
   if(at>=0)sourceByMeasure.computeIfAbsent(ReadingImporter.value(beat,"Bar"),key->new TreeSet<>()).add(at);
  }
  for(Map.Entry<String,List<Integer>> measure:byMeasure.entrySet()){
   TreeSet<Double> source=sourceByMeasure.get(measure.getKey());
   if(source==null)continue;
   List<Integer> indexes=measure.getValue();
   if(indexes.get(indexes.size()-1)<first||indexes.get(0)>=end)continue;
   ArrayList<Reading.Position> report=new ArrayList<>();
   for(int index:indexes)report.add(r.positions.get(index));
   double origin;
   try{origin=savedOrigin(report,source);}
   catch(Exception unavailable){continue;}
   for(int index:indexes){
    if(index<first||index>=end)continue;
    String label=r.positions.get(index).beat;
    double target=origin+Double.parseDouble(label)-1,margin=tolerance(label);
    NavigableSet<Double> matches=source.subSet(target-margin,true,target+margin,true);
    if(matches.size()==1)positions.putIfAbsent(matches.first(),index);
   }
  }
  Plan p=timedPlan(tied,tempo,positions,from,to,speed);if(ReadingImporter.value(chart,"TimingIsInferred").equals("true"))p.notice+=" Saved rhythm is marked as inferred.";return p;
 }
 private static double tolerance(String label){int dot=label.indexOf('.');return dot<0?.000001:Math.pow(10,-(label.length()-dot-1))*.50001;}
 private static double savedQuarter(Reading r,int index,ArrayList<Element> beats)throws Exception {
  Reading.Position chosen=r.positions.get(index);
  ArrayList<Reading.Position> report=new ArrayList<>();
  TreeSet<Double> source=new TreeSet<>();
  for(Reading.Position p:r.positions)if(p.measure.equals(chosen.measure))report.add(p);
  for(Element b:beats)if(ReadingImporter.value(b,"Bar").equals(chosen.measure)){double q=value(b,"PlaybackQuarter",-1);if(q>=0)source.add(q);}
  double origin=savedOrigin(report,source);
  double target=origin+Double.parseDouble(chosen.beat)-1,margin=tolerance(chosen.beat);
  NavigableSet<Double> matches=source.subSet(target-margin,true,target+margin,true);
  if(matches.size()!=1)throw new Exception("The saved beat timing is ambiguous. Open its original score for audio.");
  return matches.first();
 }
 private static double savedOrigin(List<Reading.Position> report,NavigableSet<Double> source)throws Exception{
  if(report.isEmpty()||source.isEmpty())throw new Exception("The saved timing does not match this measure. Open its original score for audio.");
  double firstBeat=Double.parseDouble(report.get(0).beat);
  double origin=Double.NaN;
  // Old desktop Beat is an integer even at fractional onsets. Match the retained
  // human beat labels to exact playback quarters across the entire measure.
  // Accept only one consistent origin; do not guess from a single rounded label.
  for(double q:source){
   double candidate=q-firstBeat+1;
   if(candidate<-.000001||candidate>source.first()+.000001)continue;
   boolean valid=true;
   for(Reading.Position p:report){
    double target=candidate+Double.parseDouble(p.beat)-1,margin=tolerance(p.beat);
    if(source.subSet(target-margin,true,target+margin,true).isEmpty()){valid=false;break;}
   }
   if(valid){
    if(Double.isFinite(origin))throw new Exception("The saved timing cannot be matched unambiguously. Open its original score for audio.");
    origin=candidate;
   }
  }
  if(!Double.isFinite(origin))throw new Exception("The saved timing cannot be matched unambiguously. Open its original score for audio.");
  return origin;
 }
 private static Plan timedPlan(ArrayList<Written> notes,TempoMap tempo,NavigableMap<Double,Integer> positions,double from,double to,int speed)throws Exception {
  Plan output=plan(notes,tempo,from,to,speed);
  double origin=tempo.seconds(from),scale=speed/100.0;
  for(Map.Entry<Double,Integer> position:positions.subMap(from,true,to,false).entrySet())
   output.positions.put((tempo.seconds(position.getKey())-origin)/scale,position.getValue());
  return output;
 }

 private static Plan plan(ArrayList<Written> notes,TempoMap tempo,double from,double to,int speed)throws Exception {
  Plan p=new Plan();double scale=speed/100.0,origin=tempo.seconds(from);p.seconds=(tempo.seconds(to)-origin)/scale;p.initialBpm=tempo.changes.floorEntry(from)==null?120*scale:tempo.changes.floorEntry(from).getValue()*scale;
  if(!Double.isFinite(p.seconds)||p.seconds<=0)throw new Exception("This passage has no positive playable length.");
  if(p.seconds>MAX_SECONDS)throw new Exception("Choose a passage up to 30 minutes or start later in the reading.");
  if(notes.size()>100000)throw new Exception("This score has too many notes for the basic player. Choose a smaller source file.");
  for(Written n:notes){if(n.midi<0||n.midi>127||!Double.isFinite(n.quarter)||!Double.isFinite(n.length)||n.length<=0)continue;double start=(tempo.seconds(n.quarter)-origin)/scale,last=(tempo.seconds(n.quarter+n.length)-origin)/scale;if(last<=0||start>=p.seconds)continue;Tone tone=new Tone(n.midi,Math.max(0,start),Math.min(p.seconds,last),Math.max(0,-start),n.percussion,n.program,n.percussion).withGain(n.gain);if(!n.percussion&&!n.vibrato.isEmpty())tone.curve=Vibrato.curve(null,tone.end-tone.start+tone.age,n.vibrato);p.tones.add(tone);}
  p.tones.sort(Comparator.comparingDouble(n->n.start));return p;
 }
 static short[] render(Plan plan,long firstFrame,int frames,int sound){
  double[] mix=new double[frames];double chunkStart=firstFrame/(double)RATE,chunkEnd=(firstFrame+frames)/(double)RATE;
  for(Tone note:plan.tones){if(note.start>=chunkEnd)break;if(note.end<=chunkStart)continue;int begin=Math.max(0,(int)Math.ceil(note.start*RATE-firstFrame)),end=Math.min(frames,(int)Math.ceil(note.end*RATE-firstFrame));double f=440*Math.pow(2,(note.midi-69)/12.0);
   for(int i=begin;i<end;i++){double time=(firstFrame+i)/(double)RATE-note.start,age=time+note.age;double release=Math.min(1,Math.max(0,(note.end-(firstFrame+i)/(double)RATE)/.012));double attack=Math.min(1,age/.005),wave;
    if(note.percussion){long random=(firstFrame+i)*1103515245L+note.midi*12345L;wave=(((random^(random>>>13))&65535)/32767.5-1)*Math.exp(-age*35);}
    else{double phase=ComposerLegato.phase(note,age);wave=Math.sin(phase);if(f*2<RATE*.45)wave+=(sound==0?.30:.16)*Math.sin(phase*2);if(f*3<RATE*.45)wave+=(sound==0?.13:.05)*Math.sin(phase*3);wave*=.25+.75*Math.exp(-age*(sound==0?2.8:1.3));}
    mix[i]+=wave*attack*release*.19*note.gain*(1+(note.endGainRatio-1)*Math.min(1,age/.15));
   }
  }
  short[] pcm=new short[frames];for(int i=0;i<frames;i++)pcm[i]=(short)(32760*mix[i]/(1+Math.abs(mix[i])));return pcm;
 }
}
