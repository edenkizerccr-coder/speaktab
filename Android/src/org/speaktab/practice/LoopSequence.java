package org.speaktab.practice;

import java.util.Arrays;
import java.util.Map;

/** Bounded streaming blocks, including exact iteration boundaries, pauses and count-ins. */
public final class LoopSequence {
 private final ScoreAudio.Plan original;private final LoopSettings settings;private final int sound;
 public interface Renderer {short[] render(ScoreAudio.Plan plan,long firstFrame,int frames,int sound);}
 private Renderer renderer=ScoreAudio::render;
 private ScoreAudio.Plan current;private volatile long repetition;private long offset,renderedFrames;private volatile int phase;private int currentSpeed;
 interface PositionSink {void add(long frame,int index);}
 private static final int COUNT=0,MUSIC=1,PAUSE=2,DONE=3;
 public LoopSequence(ScoreAudio.Plan plan,LoopSettings choices,int sound)throws Exception{
  choices.validate();LoopSettings.require(Double.isFinite(plan.seconds)&&plan.seconds>0&&plan.seconds<=ScoreAudio.MAX_SECONDS,"Choose a playable passage up to 30 minutes.");
  LoopSettings.require(Double.isFinite(plan.initialBpm)&&plan.initialBpm>0,"The selected passage has no valid count-in tempo.");
  this.original=plan;settings=LoopSettings.read(choices.json().toString());this.sound=sound;
  current=scaled(0);phase=settings.countIn>0?COUNT:MUSIC;
 }
 private ScoreAudio.Plan scaled(long iteration){
  int speed=settings.speedFor(iteration);double ratio=settings.startSpeed/(double)speed;
  if(speed==settings.startSpeed)return original;if(current!=null&&currentSpeed==speed)return current;currentSpeed=speed;
  ScoreAudio.Plan p=new ScoreAudio.Plan();p.seconds=original.seconds*ratio;p.initialBpm=original.initialBpm/ratio;p.notice=original.notice;p.instrumentProgram=original.instrumentProgram;
  for(ScoreAudio.Tone n:original.tones)p.tones.add(new ScoreAudio.Tone(n.midi,n.start*ratio,n.end*ratio,n.age*ratio,n.percussion,n.program,n.samplePercussion).withExpression(n));
  for(Map.Entry<Double,Integer> position:original.positions.entrySet())
   p.positions.put(position.getKey()*ratio,position.getValue());
  return p;
 }
 void setRenderer(Renderer renderer){LoopSettings.require(repetition==0&&offset==0,"Audio renderer can only be selected before a loop starts.");this.renderer=renderer;}
 private long frames(){return phase==MUSIC?(long)Math.ceil(current.seconds*ScoreAudio.RATE):phase==COUNT?(long)Math.ceil(settings.countIn*60.0/current.initialBpm*ScoreAudio.RATE):phase==PAUSE?Math.round(settings.pauseSeconds*ScoreAudio.RATE):0;}
 private void advance(){
  offset=0;
  if(phase==COUNT){phase=MUSIC;return;}
  if(phase==PAUSE){phase=settings.countIn>0?COUNT:MUSIC;return;}
  if(phase==MUSIC){repetition++;if(!settings.hasNext(repetition)){phase=DONE;return;}current=scaled(repetition);phase=settings.pauseSeconds>0?PAUSE:settings.countIn>0?COUNT:MUSIC;}
 }
 public boolean done(){return phase==DONE;}
 public long completed(){return repetition;}
 public int speed(){return settings.speedFor(repetition);}
 public String status(){return done()?"Loop finished after "+repetition+" repetitions.":(phase==COUNT?"Count-in before ":phase==PAUSE?"Pause before ":"")+"Repetition "+(repetition+1)+(settings.repetitions==0?", until Stop":" of "+settings.repetitions)+", "+speed()+" percent.";}
 public short[] next(int maximum){return next(maximum,null);}
 short[] next(int maximum,PositionSink positions){
  LoopSettings.require(maximum>0&&maximum<=8192,"Invalid audio block size.");if(done())return new short[0];
  short[] result=new short[maximum];int at=0;
  while(at<maximum&&!done()){
   long left=frames()-offset;if(left<=0){advance();continue;}
   int count=(int)Math.min(maximum-at,left);
   short[] part=phase==MUSIC?renderer.render(current,offset,count,sound):phase==COUNT?clicks(offset,count,current.initialBpm):new short[count];
   if(phase==MUSIC&&positions!=null){
    double first=offset/(double)ScoreAudio.RATE,end=(offset+count)/(double)ScoreAudio.RATE;
    for(Map.Entry<Double,Integer> position:current.positions.subMap(first,true,end,false).entrySet()){
     long marker=(long)Math.ceil(position.getKey()*ScoreAudio.RATE);
     positions.add(renderedFrames+at+marker-offset,position.getValue());
    }
   }
   System.arraycopy(part,0,result,at,count);offset+=count;at+=count;
   if(offset==frames())advance();
  }
  renderedFrames+=at;
  return at==result.length?result:Arrays.copyOf(result,at);
 }
 private static short[] clicks(long offset,int count,double bpm){
  short[] p=new short[count];double beatFrames=ScoreAudio.RATE*60.0/bpm;
  for(int i=0;i<count;i++){double position=offset+i;long beat=(long)Math.floor(position/beatFrames);double age=(position-beat*beatFrames)/ScoreAudio.RATE;if(age<.045){double envelope=Math.sin(Math.PI*age/.045);p[i]=(short)(4500*envelope*Math.sin(2*Math.PI*(beat==0?1500:1000)*age));}}
  return p;
 }
 /** AudioTrack's unsigned 32-bit playback head may wrap during a long continuous loop. */
 public static final class FrameCounter {
  private long previous,wraps;
  public long sample(int raw){long value=Integer.toUnsignedLong(raw);if(value<previous)wraps++;previous=value;return (wraps<<32)+value;}
 }
}
