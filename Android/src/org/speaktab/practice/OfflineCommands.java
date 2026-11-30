package org.speaktab.practice;

import android.content.Context;
import android.os.*;
import android.util.AtomicFile;
import java.io.*;
import java.util.concurrent.*;
import org.json.JSONObject;
import org.vosk.*;

/** Owns Vosk only on its worker; cancellation cannot race native recognizer destruction. */
final class OfflineCommands {
 interface Listener {void command(VoiceCommands.Command command,String recognized);void status(String value);}
 private final Context context;private final ExecutorService worker=Executors.newSingleThreadExecutor();private final Handler ui=new Handler(Looper.getMainLooper());private final MicrophoneInput microphone;private Model model;private volatile long generation;private volatile boolean listening;
 OfflineCommands(Context context){this.context=context.getApplicationContext();microphone=new MicrophoneInput(context);}
 boolean listening(){return listening;}
 void stop(){generation++;listening=false;microphone.stop();}
 void start(boolean builtIn,Listener listener){stop();final long expected=generation;listening=true;listener.status("Preparing the local command microphone.");worker.execute(()->{
  try{
   if(model==null){LibVosk.setLogLevel(LogLevel.WARNINGS);File root=new File(context.getNoBackupFilesDir(),"voice-model-english-0.15");copy("voice/english-small-0.15",root);if(generation!=expected)return;model=new Model(root.getAbsolutePath());}
   if(generation!=expected)return;
   try(Recognizer recognizer=new Recognizer(model,16000,VoiceCommands.grammar(false))){
    boolean[] announced={false};
    microphone.run(16000,builtIn,()->generation==expected,pcm->{
     if(!announced[0]){announced[0]=true;ui.post(()->{if(generation==expected)listener.status("Voice microphone is on. Say SpeakTab start to enable commands.");});}
     if(recognizer.acceptWaveForm(pcm,pcm.length)){String recognized=new JSONObject(recognizer.getResult()).optString("text");VoiceCommands.Command command=VoiceCommands.parse(recognized,false);if(command!=null)ui.post(()->{if(generation==expected)listener.command(command,recognized);});}});
   }
  }catch(Exception|LinkageError e){ui.post(()->{if(generation==expected){stop();listener.status("Voice commands stopped: "+(e.getMessage()==null?e.getClass().getSimpleName():e.getMessage()));}});}finally{if(generation==expected)listening=false;}
 });}
 private void copy(String asset,File destination)throws IOException{
  String[] children=context.getAssets().list(asset);if(children!=null&&children.length>0){if(!destination.isDirectory()&&!destination.mkdirs())throw new IOException("Could not prepare the offline voice model.");for(String child:children)copy(asset+"/"+child,new File(destination,child));}
  else{try(InputStream in=context.getAssets().open(asset)){long size=in.available();if(destination.isFile()&&destination.length()==size)return;AtomicFile file=new AtomicFile(destination);FileOutputStream out=null;try{out=file.startWrite();byte[] block=new byte[32768];for(int n;(n=in.read(block))!=-1;)out.write(block,0,n);file.finishWrite(out);}catch(IOException e){if(out!=null)file.failWrite(out);throw e;}}}
 }
 void close(){stop();worker.execute(()->{if(model!=null){model.close();model=null;}});worker.shutdown();}
}
