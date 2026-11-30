package org.speaktab.practice;

import java.io.IOException;
import java.util.*;
import alphaTab.synth.soundfont.Hydra;
import alphaTab.synth.synthesis.*;
import alphaTab.core.ecmaScript.Float32Array;
import alphaTab.core.ecmaScript.Uint8Array;
import alphaTab.io.ByteBuffer;

/** General MIDI samples using the pinned alphaTab synthesizer already shipped in the app. */
public final class SampledAudio {
 public interface BankSource {byte[] read()throws Exception;}
 private static Hydra bank;private static final double[] FILTER=filter();private final double[] history=new double[31];private int historyAt;
 private static double[] filter(){double[] f=new double[31];double sum=0;for(int i=0;i<f.length;i++){int x=i-15;f[i]=(x==0?.44:Math.sin(2*Math.PI*.22*x)/(Math.PI*x))*(.54-.46*Math.cos(2*Math.PI*i/30));sum+=f[i];}for(int i=0;i<f.length;i++)f[i]/=sum;return f;}
 private double filterSample(double value){ComposerScore.require(Double.isFinite(value),"The instrument renderer returned invalid audio.");history[historyAt]=value;double result=0;for(int k=0;k<FILTER.length;k++)result+=FILTER[k]*history[(historyAt-k+history.length)%history.length];historyAt=(historyAt+1)%history.length;return result;}
 private final TinySoundFont synth;private final int override;
 private final HashMap<String,Integer> channels=new HashMap<>();
 private final HashMap<String,Integer> held=new HashMap<>();
 private final ArrayList<Cue> cues=new ArrayList<>();private int cueIndex;private long frame;private ScoreAudio.Plan active;
 private static final class Cue {long at;int channel,midi;double gain=1,pitch;boolean volume;Cue withVolume(double value){volume=true;pitch=value;return this;}boolean bend;Cue withBend(double value){bend=true;pitch=value;return this;}boolean on;Cue withGain(double value){gain=value;return this;}Cue(long at,int channel,int midi,boolean on){this.at=at;this.channel=channel;this.midi=midi;this.on=on;}}
 private static synchronized Hydra bank(BankSource source)throws Exception{
  if(bank!=null)return bank;byte[] bytes=source.read();if(bytes.length<12||bytes.length>64*1024*1024||!new String(bytes,0,4,java.nio.charset.StandardCharsets.US_ASCII).equals("RIFF")||!new String(bytes,8,4,java.nio.charset.StandardCharsets.US_ASCII).equals("sfbk"))throw new IOException("The instrument sample bank is missing or invalid. Choose a basic sound in Sound and playback speed.");
  Uint8Array data=new Uint8Array(bytes.length);for(int i=0;i<bytes.length;i++)data.set(i,bytes[i]&255);Hydra loaded=new Hydra();loaded.load(ByteBuffer.fromBuffer(data));bank=loaded;return loaded;
 }
 public SampledAudio(BankSource source,ScoreAudio.Plan plan,int override)throws Exception{
  if(override<-1||override>127)throw new IOException("Choose a valid sample instrument.");this.override=override;
  alphaTab.core.ecmaScript.Set<Double> programs=new alphaTab.core.ecmaScript.Set<>(),drums=new alphaTab.core.ecmaScript.Set<>();for(ScoreAudio.Tone n:plan.tones)if(n.samplePercussion)drums.add((double)n.midi);else programs.add((double)program(plan,n));if(programs.getSize()==0)programs.add(0.0);
  synth=new TinySoundFont(ScoreAudio.RATE*2);synth.setOutput(OutputMode.StereoInterleaved,ScoreAudio.RATE*2,-8);synth.loadPresets(bank(source),programs,drums,false);synth.setMasterVolume(.75);
  // The pinned loader crops each decoded sample to its start offset. Some SF2
  // zones then retain loop points outside that cropped buffer. Such a zone can
  // play as a one-shot, but cannot safely loop outside the available samples.
  for(Preset preset:synth.getPresets())for(Region region:preset.getRegions())if(region.getSamples().getLength()>0&&
   (region.getLoopStart()<region.getOffset()||region.getLoopEnd()>=region.getSamples().getLength()||region.getLoopEnd()<=region.getLoopStart()))region.setLoopMode(LoopMode.None);
  for(Double p:programs)if(!synth.hasSamplesForProgram(p))throw new IOException("The sample bank has no sound for instrument "+p.intValue()+". Choose a basic sound or another instrument.");
  prepare(plan);
 }
 private int program(ScoreAudio.Plan p,ScoreAudio.Tone n){return n.program==31?31:override>=0?override:n.program>=0&&n.program<=127?n.program:p.instrumentProgram>=0&&p.instrumentProgram<=127?p.instrumentProgram:0;}
 private void prepare(ScoreAudio.Plan plan){
  synth.reset();synth.synthesize(new Float32Array(8820),0,4410);ComposerScore.require(synth.getActiveVoiceCount()==0,"The instrument renderer could not reset its voices.");Arrays.fill(history,0);historyAt=0;held.clear();frame=0;cueIndex=0;
  if(active==plan){for(Map.Entry<String,Integer> entry:channels.entrySet()){String key=entry.getKey();if(key.equals("drums"))synth.channelSetPresetNumber(entry.getValue(),0,true);else synth.channelSetBankPreset(entry.getValue(),Integer.parseInt(key.split("/")[1]),Integer.parseInt(key.split("/")[0]));if(key.contains("/curve/"))synth.channelSetPitchRange(entry.getValue(),24);}return;}
  active=plan;channels.clear();cues.clear();int next=0;HashMap<String,Double> curveEnds=new HashMap<>();
  for(ScoreAudio.Tone n:plan.tones){String instrument=n.samplePercussion?"drums":program(plan,n)+"/"+(override<0?n.bank:0);if(n.curve!=null||Math.abs(n.endGainRatio-1)>.00001){String prefix=instrument+"/curve/",free=null;for(Map.Entry<String,Double> candidate:curveEnds.entrySet())if(candidate.getKey().startsWith(prefix)&&candidate.getValue()+.08<=n.start){free=candidate.getKey();break;}instrument=free==null?prefix+curveEnds.size():free;curveEnds.put(instrument,n.end);}Integer channel=channels.get(instrument);
   if(channel==null){if(n.samplePercussion)channel=9;else{if(next==9)next++;ComposerScore.require(next<16,"Too many simultaneous sample instruments. Choose fewer parts or a basic sound.");channel=next++;}channels.put(instrument,channel);if(n.curve!=null)synth.channelSetPitchRange(channel,24);ComposerScore.require((n.samplePercussion?synth.channelSetPresetNumber(channel,0,true):synth.channelSetBankPreset(channel,override<0?n.bank:0,program(plan,n))),"The selected sample instrument could not be loaded.");}
   long start=(long)Math.ceil(n.start*ScoreAudio.RATE),end=(long)Math.ceil(n.end*ScoreAudio.RATE);if(end<=start)continue;cues.add(new Cue(start,channel,n.midi,true).withGain(n.gain));if(Math.abs(n.endGainRatio-1)>.00001){for(int i=0;i<=15;i++){long at=start+(long)(ScoreAudio.RATE*.01*i);if(at>=end)break;cues.add(new Cue(at,channel,n.midi,false).withVolume(1+(n.endGainRatio-1)*i/15.0));}}else if(instrument.contains("/curve/"))cues.add(new Cue(start,channel,n.midi,false).withVolume(1));cues.add(new Cue(end,channel,n.midi,false));if(n.curve!=null){long step=Math.max(1,ScoreAudio.RATE/100);for(long at=start;at<end;at+=step){ComposerScore.require(cues.size()<500000,"Choose a shorter passage for pitch techniques.");double age=(at-start)/(double)ScoreAudio.RATE+n.age;double wheel=8192+ComposerLegato.offset(n,age)*8192/24;cues.add(new Cue(at,channel,n.midi,false).withBend(Math.max(0,Math.min(16383,wheel))));}}
  }
  cues.sort(Comparator.comparingLong((Cue c)->c.at).thenComparing(c->c.on));
 }
 public short[] render(ScoreAudio.Plan plan,long first,int count,int ignoredSound){
  ComposerScore.require(count>=0&&count<=8192,"Invalid sample block size.");if(first==0||active!=plan)prepare(plan);ComposerScore.require(first==frame,"Instrument audio must be streamed in order.");short[] result=new short[count];int offset=0;
  while(offset<count){
   while(cueIndex<cues.size()&&cues.get(cueIndex).at<=frame){Cue c=cues.get(cueIndex++);if(c.volume){synth.channelSetMixVolume(c.channel,c.pitch);continue;}if(c.bend){synth.channelSetPerNotePitchWheel(c.channel,c.midi,c.pitch);continue;}String key=c.channel+"/"+c.midi;int heldCount=held.getOrDefault(key,0);if(c.on){ComposerScore.require(synth.getActiveVoiceCount()<512,"This passage has too many simultaneous sample voices. Choose fewer parts or a basic sound.");held.put(key,heldCount+1);if(c.gain>0)synth.channelNoteOn(c.channel,c.midi,Math.min(1,.72*c.gain));}else if(heldCount<=1){held.remove(key);synth.channelNoteOff(c.channel,c.midi);}else held.put(key,heldCount-1);}
   long next=cueIndex<cues.size()?cues.get(cueIndex).at:Long.MAX_VALUE;int size=(int)Math.min(count-offset,Math.max(1,next-frame));Float32Array floats=new Float32Array(size*4);synth.synthesize(floats,0,size*2);
   for(int i=0;i<size;i++){filterSample((floats.get(i*4)+floats.get(i*4+1))*.5);double value=filterSample((floats.get(i*4+2)+floats.get(i*4+3))*.5);ComposerScore.require(Double.isFinite(value),"The instrument renderer returned invalid audio.");double time=(frame+i)/(double)ScoreAudio.RATE;double fade=Math.min(1,Math.min(time/.005,Math.max(0,(plan.seconds-time)/.012)));value*=fade;result[offset+i]=(short)Math.round(32760*Math.max(-1,Math.min(1,value)));}frame+=size;offset+=size;
  }return result;
 }
 public void close(){synth.noteOffAll(true);held.clear();}
}
