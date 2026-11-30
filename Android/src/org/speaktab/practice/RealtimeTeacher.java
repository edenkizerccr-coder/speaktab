package org.speaktab.practice;

import android.content.Context;
import android.os.*;
import java.io.IOException;
import java.util.concurrent.*;
import okhttp3.*;
import org.json.*;

/** Continuous foreground conversation using the separately configured API key. */
final class RealtimeTeacher {
 interface Listener {void changed(String status,String transcript);}
 private final Context context;private final Handler ui=new Handler(Looper.getMainLooper());private final ExecutorService capture=Executors.newSingleThreadExecutor();private final MicrophoneInput microphone;private final OkHttpClient client=new OkHttpClient.Builder().retryOnConnectionFailure(false).followRedirects(false).followSslRedirects(false).connectTimeout(20,TimeUnit.SECONDS).readTimeout(0,TimeUnit.MILLISECONDS).pingInterval(20,TimeUnit.SECONDS).build();
 private volatile long generation,captureId;
 private volatile boolean recording;
 private WebSocket socket;
 private SpeechOutput speech;
 private boolean builtIn,ready,replyComplete;
 private int replyBytes,contentIndex;
 private String responseId="",interruptedResponse="",itemId="",transcript="",reply="";
 private Listener listener;
 RealtimeTeacher(Context context){this.context=context;microphone=new MicrophoneInput(context);}
 synchronized boolean connected(){return socket!=null;}
 private void notifyState(String value){Listener target=listener;String text=transcript;long expected=generation;if(target!=null)ui.post(()->{if(generation==expected)target.changed(value,text);});}
 private synchronized void send(JSONObject event)throws Exception{if(socket==null||socket.queueSize()>1024*1024||!socket.send(event.toString()))throw new IOException("The AI connection could not accept more audio. The session stopped.");}
 synchronized void connect(String key,String model,String voice,String contextText,boolean builtin,Listener listener)throws Exception{
  stop();TeacherProtocol.model(model);JSONObject config=TeacherProtocol.configure(voice),reference=TeacherProtocol.context(contextText);ComposerScore.require(key!=null&&!key.trim().isEmpty(),"Save an OpenAI API key in API key connection settings first. ChatGPT-plan sign-in does not provide this audio connection.");ComposerScore.require(key.length()<=2048&&key.chars().allMatch(c->c>32&&c<127),"The saved API key contains an invalid character. Re-enter it in API key connection settings.");this.listener=listener;this.builtIn=builtin;transcript="";notifyState("Connecting the voice conversation using your API account.");final long expected=generation;
  Request request=new Request.Builder().url("wss://api.openai.com/v1/realtime?model="+model).header("Authorization","Bearer "+key).build();
  socket=client.newWebSocket(request,new WebSocketListener(){
   @Override public void onOpen(WebSocket ws,Response response){synchronized(RealtimeTeacher.this){if(generation!=expected){ws.cancel();return;}try{send(config);}catch(Exception e){fail(expected,e.getMessage());}}}
   @Override public void onMessage(WebSocket ws,String text){synchronized(RealtimeTeacher.this){if(generation!=expected)return;try{
    ComposerScore.require(text.length()<=1000000,"The AI returned an oversized message.");JSONObject event=new JSONObject(text);String type=event.optString("type");
    if(type.equals("session.updated")){
     if(ready)return;
     TeacherProtocol.confirm(event);send(reference);ready=true;resumeListening();
    }else if(type.equals("input_audio_buffer.speech_started")){
     interruptReply();notifyState("Listening to you. Control+X ends the conversation.");
    }else if(type.equals("input_audio_buffer.speech_stopped")){
     notifyState("Waiting for the teacher. "+microphoneStatus());
    }else if(type.equals("response.created")){
     responseId=event.getJSONObject("response").getString("id");
     itemId="";reply="";replyBytes=0;replyComplete=false;
    }else if(type.equals("response.output_audio.delta")){
     if(!currentReply(event.optString("response_id")))return;
     byte[] audio=TeacherProtocol.audio(event);replyBytes+=audio.length;
     ComposerScore.require(replyBytes<=TeacherProtocol.MAX_REPLY_BYTES,"The spoken reply exceeded two minutes. The session stopped.");
     if(speech==null){
      itemId=event.getString("item_id");contentIndex=event.getInt("content_index");
      SpeechOutput output=new SpeechOutput(RealtimeTeacher.this.context);
      speech=output;output.start(error->replyDrained(expected,output,error));
      notifyState("Teacher speaking. "+(recording?"Speak to interrupt.":"Microphone is paused."));
     }
     speech.offer(audio);
    }else if(type.equals("response.output_audio_transcript.delta")||type.equals("response.output_audio_transcript.done")){
     if(!currentReply(event.optString("response_id")))return;
     if(type.endsWith(".delta"))reply+=event.optString("delta");
     else if(!event.optString("transcript").isEmpty())reply=event.optString("transcript");
     ComposerScore.require(reply.length()<=50000,"The spoken reply transcript exceeded the app limit.");
    }else if(type.equals("response.done")){
     JSONObject response=event.getJSONObject("response");
     if(!currentReply(response.optString("id")))return;
     ComposerScore.require(response.optString("status").equals("completed"),"The AI's reply did not complete. End this session and reconnect.");
     if(speech==null)throw new IOException("The AI completed without playable speech. End the session and try again.");
     replyComplete=true;speech.finish();
    }else if(type.equals("error"))throw new IOException(TeacherProtocol.safeError(event));
   }catch(Exception e){fail(expected,e.getMessage());}}}
   @Override public void onFailure(WebSocket ws,Throwable error,Response response){fail(expected,response==null?"The secure AI connection was interrupted. Check internet access and reconnect when ready.":"The voice conversation connection was refused (HTTP "+response.code()+"). Check your API key, audio model access and API billing.");}
   @Override public void onClosed(WebSocket ws,int code,String reason){fail(expected,"The AI connection ended. Start a new session when ready.");}
  });
  ui.postDelayed(()->{synchronized(RealtimeTeacher.this){if(generation==expected&&!ready)fail(expected,"The AI connection timed out. Check your internet and API access.");}},25000);
  ui.postDelayed(()->fail(expected,"The ten-minute spoken session ended. Start a new session to continue."),600000);
 }
 private boolean currentReply(String id)throws IOException{
  if(!id.isEmpty()&&id.equals(interruptedResponse))return false;
  if(id.isEmpty()||!id.equals(responseId))throw new IOException("The AI reply identity was not confirmed.");
  return true;
 }
 private String microphoneStatus(){return recording?"Microphone stays on.":"Microphone is paused.";}
 private void interruptReply()throws Exception{
  if(!responseId.isEmpty())interruptedResponse=responseId;
  if(speech!=null){
   int heard=speech.interrupt();
   speech=null;
   send(TeacherProtocol.truncate(itemId,contentIndex,heard));
  }
  responseId="";itemId="";reply="";replyComplete=false;
 }
 private synchronized void replyDrained(long expected,SpeechOutput output,Exception error){
  if(generation!=expected||speech!=output)return;
  if(error!=null){fail(expected,error.getMessage());return;}
  speech=null;
  if(replyComplete&&!reply.isEmpty()){
   transcript+=(transcript.isEmpty()?"":"\n\n")+"AI:\n"+reply;
   if(transcript.length()>100000){fail(expected,"The spoken conversation reached its transcript limit. Start a new session.");return;}
  }
  responseId="";itemId="";reply="";replyComplete=false;
  notifyState(recording?"Listening for your next question.":"Teacher finished. Microphone is paused.");
 }
 synchronized void resumeListening()throws Exception{
  ComposerScore.require(ready,"Connect AI Teacher first.");
  if(recording)return;
  recording=true;
  final long expected=generation,expectedCapture=++captureId;
  notifyState("AI connected. Listening continuously. Control+X ends the conversation.");
  capture.execute(()->{
   try{
    microphone.run(TeacherProtocol.RATE,builtIn,true,
     ()->generation==expected&&captureId==expectedCapture&&recording,pcm->{
      synchronized(RealtimeTeacher.this){
       if(generation==expected&&captureId==expectedCapture&&recording)send(TeacherProtocol.append(pcm));
      }
     });
   }catch(Exception e){
    synchronized(RealtimeTeacher.this){
     if(captureId==expectedCapture&&recording)fail(expected,"AI microphone stopped: "+e.getMessage());
    }
   }
  });
 }
 synchronized void pauseListening()throws Exception{
  ComposerScore.require(ready,"Connect AI Teacher first.");
  if(!recording)return;
  recording=false;captureId++;microphone.stop();
  send(TeacherProtocol.event("input_audio_buffer.clear"));
  notifyState("Microphone paused. Control+S resumes listening.");
 }
 private synchronized void fail(long expected,String message){if(generation!=expected)return;stop();notifyState(message==null?"The voice conversation stopped.":message);}
 synchronized void stop(){generation++;captureId++;recording=false;ready=false;responseId="";interruptedResponse="";itemId="";reply="";replyComplete=false;microphone.stop();SpeechOutput audio=speech;speech=null;if(audio!=null)audio.stop();WebSocket ws=socket;socket=null;if(ws!=null)ws.cancel();}
 synchronized void end(){stop();notifyState("Spoken session ended. Microphone is off. Transcript stays on this screen until another session starts.");}
 void close(){stop();capture.shutdown();client.dispatcher().executorService().shutdown();client.connectionPool().evictAll();}
}
