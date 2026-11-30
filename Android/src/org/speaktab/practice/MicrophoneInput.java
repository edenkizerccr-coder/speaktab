package org.speaktab.practice;

import android.content.Context;
import android.media.*;
import android.os.SystemClock;
import java.io.IOException;

/** Foreground mono PCM capture; no recording is written to storage. */
final class MicrophoneInput {
 interface Active {boolean get();}
 interface Sink {void accept(byte[] pcm)throws Exception;}
 private static final Object OWNER=new Object();
 private final Context context;private volatile AudioRecord current;
 MicrophoneInput(Context context){this.context=context.getApplicationContext();}
 void stop(){AudioRecord r=current;if(r!=null)try{r.stop();}catch(IllegalStateException ignored){}}
 void run(int targetRate,boolean builtIn,Active active,Sink sink)throws Exception{run(targetRate,builtIn,false,active,sink);}
 void run(int targetRate,boolean builtIn,boolean conversation,Active active,Sink sink)throws Exception{
  synchronized(OWNER){if(active.get())capture(targetRate,builtIn,conversation,active,sink);}
 }
 private void capture(int targetRate,boolean builtIn,boolean conversation,Active active,Sink sink)throws Exception{
  AudioRecord recorder=null;int captureRate=0;
  try{
   for(int rate:new int[]{targetRate,48000,44100}){
    int min=AudioRecord.getMinBufferSize(rate,AudioFormat.CHANNEL_IN_MONO,AudioFormat.ENCODING_PCM_16BIT);if(min<=0)continue;
    AudioRecord candidate;try{candidate=new AudioRecord.Builder().setAudioSource(conversation?MediaRecorder.AudioSource.VOICE_COMMUNICATION:MediaRecorder.AudioSource.VOICE_RECOGNITION).setAudioFormat(new AudioFormat.Builder().setSampleRate(rate).setChannelMask(AudioFormat.CHANNEL_IN_MONO).setEncoding(AudioFormat.ENCODING_PCM_16BIT).build()).setBufferSizeInBytes(Math.max(min,rate/5*2)).build();}catch(IllegalArgumentException|UnsupportedOperationException unsupported){continue;}
    if(candidate.getState()==AudioRecord.STATE_INITIALIZED){recorder=candidate;captureRate=rate;break;}candidate.release();
   }
   if(recorder==null)throw new IOException("Android could not initialize the microphone. Check microphone permission and other recording apps.");
   if(builtIn){AudioDeviceInfo chosen=null;AudioManager manager=context.getSystemService(AudioManager.class);if(manager!=null)for(AudioDeviceInfo device:manager.getDevices(AudioManager.GET_DEVICES_INPUTS))if(device.getType()==AudioDeviceInfo.TYPE_BUILTIN_MIC){chosen=device;break;}if(chosen==null||!recorder.setPreferredDevice(chosen))throw new IOException("Android could not request a built-in microphone. Choose Automatic microphone to try Android's selected input.");}
   if(!active.get())return;current=recorder;recorder.startRecording();if(recorder.getRecordingState()!=AudioRecord.RECORDSTATE_RECORDING)throw new IOException("The microphone did not start.");
   long deadline=SystemClock.elapsedRealtime()+1500;short[] input=new short[Math.max(160,captureRate/50)];PcmRateConverter convert=new PcmRateConverter(captureRate,targetRate);
   while(active.get()){
    int count=recorder.read(input,0,input.length,AudioRecord.READ_BLOCKING);if(!active.get())break;if(count<=0)throw new IOException("Microphone input stopped ("+count+").");
    AudioDeviceInfo routed=recorder.getRoutedDevice();if(builtIn&&(routed==null||routed.getType()!=AudioDeviceInfo.TYPE_BUILTIN_MIC)){if(SystemClock.elapsedRealtime()>=deadline)throw new IOException("The built-in microphone route could not be confirmed. Listening stopped. Choose Automatic microphone if you want to try Android's selected input.");continue;}
    byte[] bytes=convert.convert(input,count);if(bytes.length>0)sink.accept(bytes);
   }
  }finally{if(recorder!=null){if(current==recorder)current=null;try{recorder.stop();}catch(IllegalStateException ignored){}recorder.release();}}
 }
}
