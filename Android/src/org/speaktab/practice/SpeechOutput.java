package org.speaktab.practice;

import android.content.Context;
import android.media.*;
import android.os.SystemClock;
import java.io.IOException;
import java.util.concurrent.*;

/** Bounded streamed AI speech. The playback head reports how much of an interrupted reply was heard. */
final class SpeechOutput {
 interface Complete {void done(Exception error);}
 private final Context context;private final ArrayBlockingQueue<byte[]> queue=new ArrayBlockingQueue<>(4096);private final ExecutorService worker=Executors.newSingleThreadExecutor();private volatile boolean stopped,focusLost;private volatile AudioTrack current;private int bytes;
 SpeechOutput(Context context){this.context=context;}
 synchronized void offer(byte[] audio)throws IOException{bytes+=audio.length;if(bytes>TeacherProtocol.MAX_REPLY_BYTES||!queue.offer(audio))throw new IOException("The spoken reply exceeded the audio buffer limit. The session stopped.");}
 void finish()throws IOException{if(!queue.offer(new byte[0]))throw new IOException("The spoken reply buffer is full.");}
 void start(Complete complete){worker.execute(()->{Exception error=null;AudioTrack local=null;AudioManager manager=context.getSystemService(AudioManager.class);AudioFocusRequest request=null;try{
   AudioAttributes attrs=new AudioAttributes.Builder().setUsage(AudioAttributes.USAGE_MEDIA).setContentType(AudioAttributes.CONTENT_TYPE_SPEECH).build();request=new AudioFocusRequest.Builder(AudioManager.AUDIOFOCUS_GAIN_TRANSIENT_MAY_DUCK).setAudioAttributes(attrs).setOnAudioFocusChangeListener(change->{if(change==AudioManager.AUDIOFOCUS_LOSS||change==AudioManager.AUDIOFOCUS_LOSS_TRANSIENT){focusLost=true;stop();}}).build();if(manager.requestAudioFocus(request)!=AudioManager.AUDIOFOCUS_REQUEST_GRANTED)throw new IOException("Android could not give the teacher speech audio focus.");
   int min=AudioTrack.getMinBufferSize(TeacherProtocol.RATE,AudioFormat.CHANNEL_OUT_MONO,AudioFormat.ENCODING_PCM_16BIT);if(min<=0)throw new IOException("Teacher speech output is unavailable.");local=new AudioTrack.Builder().setAudioAttributes(attrs).setAudioFormat(new AudioFormat.Builder().setSampleRate(TeacherProtocol.RATE).setEncoding(AudioFormat.ENCODING_PCM_16BIT).setChannelMask(AudioFormat.CHANNEL_OUT_MONO).build()).setBufferSizeInBytes(Math.max(min,9600)).setTransferMode(AudioTrack.MODE_STREAM).build();if(local.getState()!=AudioTrack.STATE_INITIALIZED)throw new IOException("Teacher speech output could not start.");current=local;if(stopped)return;local.play();long frames=0,deadline=SystemClock.elapsedRealtime()+90000;
   while(!stopped){byte[] pcm=queue.poll(1,TimeUnit.SECONDS);if(pcm==null){if(SystemClock.elapsedRealtime()>deadline)throw new IOException("The spoken reply timed out.");continue;}if(pcm.length==0)break;deadline=SystemClock.elapsedRealtime()+90000;int at=0;while(at<pcm.length&&!stopped){int n=local.write(pcm,at,pcm.length-at,AudioTrack.WRITE_NON_BLOCKING);if(n<0)throw new IOException("Teacher speech output stopped.");if(n==0)Thread.sleep(5);else at+=n;}frames+=pcm.length/2;}
   long drain=SystemClock.elapsedRealtime()+10000;while(!stopped&&(local.getPlaybackHeadPosition()&0xffffffffL)<frames){if(SystemClock.elapsedRealtime()>drain)throw new IOException("Teacher speech output did not finish.");Thread.sleep(10);}
  }catch(Exception e){error=e;}finally{if(local!=null){try{local.pause();local.flush();}catch(IllegalStateException ignored){}synchronized(this){current=null;local.release();}}if(request!=null)manager.abandonAudioFocusRequest(request);if(!stopped||focusLost)complete.done(focusLost?new IOException("Teacher speech was interrupted by other audio. Start a new session when ready."):error);worker.shutdown();}});}
 synchronized int interrupt(){
  stopped=true;queue.clear();queue.offer(new byte[0]);
  AudioTrack track=current;
  if(track==null)return 0;
  try{
   track.pause();
   long heard=track.getPlaybackHeadPosition()&0xffffffffL;
   track.flush();
   return (int)(heard*1000/TeacherProtocol.RATE);
  }catch(IllegalStateException ignored){return 0;}
 }
 void stop(){interrupt();}
}
