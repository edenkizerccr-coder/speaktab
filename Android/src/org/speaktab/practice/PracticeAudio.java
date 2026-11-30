package org.speaktab.practice;

import android.content.*;
import android.media.*;
import android.os.*;
import java.util.ArrayDeque;
import java.util.Map;
import java.util.concurrent.*;
import java.util.function.IntConsumer;

/** Foreground, cancellable PCM output. Never changes system or speech volume. */
final class PracticeAudio {
 interface Listener {void finished(String status);}
 private final Context context;private final AudioManager manager;
 private final Handler ui=new Handler(Looper.getMainLooper());
 private final ExecutorService output=Executors.newSingleThreadExecutor();
 private volatile long generation;private volatile AudioTrack track;private volatile boolean playing,paused;
 private volatile LoopSequence looping;
 private AudioFocusRequest focus;
 private final BroadcastReceiver noisy=new BroadcastReceiver(){@Override public void onReceive(Context c,Intent i){stop();}};
 PracticeAudio(Context context){this.context=context.getApplicationContext();manager=this.context.getSystemService(AudioManager.class);this.context.registerReceiver(noisy,new IntentFilter(AudioManager.ACTION_AUDIO_BECOMING_NOISY),Context.RECEIVER_NOT_EXPORTED);}
 boolean isPlaying(){return playing;}
 String status(){LoopSequence current=looping;return !playing?"Music is stopped.":current==null?"Playing the selected music once.":current.status();}
 void stop(){generation++;playing=false;paused=false;looping=null;AudioTrack current=track;if(current!=null)try{current.pause();current.flush();}catch(IllegalStateException ignored){}if(focus!=null){manager.abandonAudioFocusRequest(focus);focus=null;}}
 void play(ScoreAudio.Plan plan,int sound,Listener listener)throws Exception {
  play(plan,sound,listener,null);
 }
 void play(ScoreAudio.Plan plan,int sound,Listener listener,IntConsumer position)throws Exception {
  start(plan,sound,null,listener,position);
 }
 void loop(ScoreAudio.Plan plan,int sound,LoopSettings settings,Listener listener)throws Exception {
  loop(plan,sound,settings,listener,null);
 }
 void loop(ScoreAudio.Plan plan,int sound,LoopSettings settings,Listener listener,IntConsumer position)throws Exception {
  start(plan,sound,new LoopSequence(plan,settings,sound),listener,position);
 }
 private static final class TimedPosition {
  final long frame;
  final int index;
  TimedPosition(long frame,int index){this.frame=frame;this.index=index;}
 }
 private void start(ScoreAudio.Plan plan,int sound,LoopSequence sequence,Listener listener,IntConsumer position)throws Exception {
  stop();final long expected=generation;AudioAttributes attributes=new AudioAttributes.Builder().setUsage(AudioAttributes.USAGE_MEDIA).setContentType(AudioAttributes.CONTENT_TYPE_MUSIC).build();
  AudioFocusRequest request=new AudioFocusRequest.Builder(AudioManager.AUDIOFOCUS_GAIN_TRANSIENT_MAY_DUCK).setAudioAttributes(attributes).setAcceptsDelayedFocusGain(false).setOnAudioFocusChangeListener(change->{
   if(generation!=expected)return;AudioTrack current=track;
   try{if(change==AudioManager.AUDIOFOCUS_GAIN){paused=false;if(current!=null){current.setVolume(1f);current.play();}}else if(change==AudioManager.AUDIOFOCUS_LOSS_TRANSIENT_CAN_DUCK){if(current!=null)current.setVolume(.2f);}else if(change==AudioManager.AUDIOFOCUS_LOSS_TRANSIENT){paused=true;if(current!=null)current.pause();}else stop();}catch(IllegalStateException ignored){}
  },ui).build();
  if(manager.requestAudioFocus(request)!=AudioManager.AUDIOFOCUS_REQUEST_GRANTED)throw new Exception("Android could not give music audio focus. Try Play again after other audio finishes.");
  focus=request;playing=true;looping=sequence;
  output.execute(()->{AudioTrack local=null;String result="Playback finished.";
   SampledAudio samples=null;try{
    if(sound==2){samples=new SampledAudio(()->{try(java.io.InputStream in=context.getAssets().open("music/GeneralUser-GS.sf2")){return ReadingImporter.readBounded(in,64*1024*1024);}},plan,context.getSharedPreferences("options",0).getInt("sampleProgram",-1));if(sequence!=null)sequence.setRenderer(samples::render);}
    if(generation!=expected)return;
    int minimum=AudioTrack.getMinBufferSize(ScoreAudio.RATE,AudioFormat.CHANNEL_OUT_MONO,AudioFormat.ENCODING_PCM_16BIT);if(minimum<=0)throw new Exception("This audio format is unavailable on the device.");
    local=new AudioTrack.Builder().setAudioAttributes(attributes).setAudioFormat(new AudioFormat.Builder().setEncoding(AudioFormat.ENCODING_PCM_16BIT).setSampleRate(ScoreAudio.RATE).setChannelMask(AudioFormat.CHANNEL_OUT_MONO).build()).setTransferMode(AudioTrack.MODE_STREAM).setBufferSizeInBytes(Math.max(minimum,8192)).build();
    if(local.getState()!=AudioTrack.STATE_INITIALIZED)throw new Exception("The music output could not be initialized.");
    if(generation!=expected)return;track=local;if(!paused)local.play();long frames=(long)Math.ceil(plan.seconds*ScoreAudio.RATE),frame=0;LoopSequence.FrameCounter head=new LoopSequence.FrameCounter();
    ArrayDeque<TimedPosition> pending=new ArrayDeque<>();
    LoopSequence.PositionSink sink=position==null?null:(at,index)->pending.addLast(new TimedPosition(at,index));
    if(sink!=null&&sequence==null)
     for(Map.Entry<Double,Integer> mark:plan.positions.entrySet())
      sink.add((long)Math.ceil(mark.getKey()*ScoreAudio.RATE),mark.getValue());
    while(generation==expected&&(sequence==null?frame<frames:!sequence.done())){int count=sequence==null?(int)Math.min(2048,frames-frame):2048;short[] pcm=sequence==null?(samples==null?ScoreAudio.render(plan,frame,count,sound):samples.render(plan,frame,count,sound)):sequence.next(count,sink);count=pcm.length;int offset=0;
     while(offset<count&&generation==expected){
      if(paused){Thread.sleep(10);continue;}
      int written=local.write(pcm,offset,count-offset,AudioTrack.WRITE_NON_BLOCKING);
      if(written<0)throw new Exception("The device music output stopped ("+written+").");
      if(written==0)Thread.sleep(5);else offset+=written;
      updatePlayedPosition(expected,position,pending,head.sample(local.getPlaybackHeadPosition()));
     }
     frame+=count;
    }
    long deadline=SystemClock.elapsedRealtime()+2000;
    while(generation==expected){
     long played=head.sample(local.getPlaybackHeadPosition());
     updatePlayedPosition(expected,position,pending,played);
     if(played>=frame||SystemClock.elapsedRealtime()>=deadline&&!paused)break;
     if(paused)deadline=SystemClock.elapsedRealtime()+2000;
     Thread.sleep(10);
    }
    if(sequence!=null&&generation==expected)result=sequence.status();
   }catch(Exception e){result="Playback stopped: "+e.getMessage();}
   finally{if(samples!=null)samples.close();if(local!=null){try{local.pause();local.flush();}catch(IllegalStateException ignored){}local.release();if(track==local)track=null;}if(generation==expected){playing=false;looping=null;manager.abandonAudioFocusRequest(request);if(focus==request)focus=null;final String message=result;ui.post(()->{if(generation==expected)listener.finished(message);});}}
  });
 }
 private void updatePlayedPosition(long expected,IntConsumer position,ArrayDeque<TimedPosition> pending,long frame){
  if(position==null||frame==0||paused||generation!=expected)return;
  TimedPosition latest=null;
  while(!pending.isEmpty()&&pending.peekFirst().frame<=frame)latest=pending.removeFirst();
  if(latest!=null){
   int index=latest.index;
   ui.post(()->{if(generation==expected)position.accept(index);});
  }
 }
 void close(){stop();context.unregisterReceiver(noisy);output.shutdown();}
}
