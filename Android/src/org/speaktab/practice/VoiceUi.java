package org.speaktab.practice;

import android.app.AlertDialog;
import android.content.*;
import android.os.*;
import android.widget.*;

/** Native controls for local commands and spoken teacher, with one microphone owner. */
final class VoiceUi {
 private final MainActivity app;private final OfflineCommands commands;private final RealtimeTeacher teacher;private boolean shortCommands;private TextView teacherStatus,teacherTranscript;private String teacherContext="",lastStatus="Disconnected.",lastTranscript="",lastCommand="No voice command accepted yet.";
 private final BroadcastReceiver noisy=new BroadcastReceiver(){public void onReceive(Context c,Intent i){stopAll();app.cxMessage("Voice stopped because the audio connection changed.");}};
 VoiceUi(MainActivity app){this.app=app;commands=new OfflineCommands(app);teacher=new RealtimeTeacher(app);app.registerReceiver(noisy,new IntentFilter(android.media.AudioManager.ACTION_AUDIO_BECOMING_NOISY),Context.RECEIVER_NOT_EXPORTED);}
 boolean listening(){return commands.listening();}
 void execute(String command){switch(command){case "connect":connectTeacher();break;case "speak":app.vxPermission(()->{try{teacher.resumeListening();}catch(Exception e){app.cxError(e.getMessage());}});break;case "finish":try{teacher.pauseListening();}catch(Exception e){app.cxError(e.getMessage());}break;case "end":teacher.end();break;default:break;}}
 void commandStatus(){app.cxMessage((commands.listening()?(shortCommands?"Short voice commands are active. ":"Say SpeakTab start to enable commands. "):"The command microphone is off. ")+lastCommand);}
 void stopCommands(){shortCommands=false;commands.stop();app.cxMessage("Voice commands stopped. Microphone is off.");}
 private boolean builtIn(){return app.getSharedPreferences("voice",0).getBoolean("builtIn",true);}
 private void microphoneChoice(Runnable rebuild){boolean current=builtIn();app.cxButton("Microphone: "+(current?"built-in":"automatic"),()->new AlertDialog.Builder(app).setTitle("Microphone input").setSingleChoiceItems(new String[]{"Built-in microphone, require confirmed route","Automatic, Android chooses the input"},current?0:1,(dialog,index)->{stopAll();app.getSharedPreferences("voice",0).edit().putBoolean("builtIn",index==0).apply();dialog.dismiss();rebuild.run();}).setNegativeButton("Cancel",null).show());}
 void commandsScreen(){stopAll();app.vxScreen("Voice commands");app.cxText("Voice commands",true);app.cxReadable(VoiceCommands.help());microphoneChoice(this::commandsScreen);app.cxButton("Start listening and return to reading",this::requestCommands);app.cxButton("Return to reading or library",app::cxReturn);app.cxFinish();}
 void toggleCommands(){if(commands.listening()){commands.stop();app.cxMessage("Voice commands stopped. Microphone is off.");}else requestCommands();}
 private void requestCommands(){
  if(!app.vxHasReading()){app.cxError("Open a reading before starting voice commands.");return;}
  teacher.end();shortCommands=false;
  app.vxPermission(()->{
   app.vxReading();
   commands.start(builtIn(),new OfflineCommands.Listener(){
    public void status(String text){app.cxMessage(text);}
    public void command(VoiceCommands.Command command,String recognized){
     if(!app.vxReadingActive())return;
     switch(command.action){
      case "enableShortCommands":
       shortCommands=true;app.cxMessage("Short commands are active. Say a command, such as next measure.");return;
      case "pauseShortCommands":
       shortCommands=false;app.cxMessage("Commands paused. Say SpeakTab start to resume.");return;
      case "stopMicrophone":
       stopCommands();return;
      default:
       if(!shortCommands)return;
       lastCommand="Last accepted command: "+recognized+".";app.vxCommand(command);
     }
    }
   });
  });
 }
 void teacherScreen(){try{commands.stop();teacher.end();teacherContext=app.vxTeacherContext();showTeacher();}catch(Exception e){app.cxError(e.getMessage());}}
 void teacherForComposition(String context){commands.stop();teacher.end();teacherContext=context;showTeacher();}
 private void showTeacher(){
  app.vxScreen("AI Teacher");app.cxText("AI Teacher",true);app.cxText("Ask questions aloud about your open music. Press Control+O for Connect AI Teacher. Once connected, speak normally. The teacher answers when you finish speaking, and you can speak to interrupt a reply. Control+F pauses the microphone and Control+S resumes it. Control+X ends the conversation. Use Ask ChatGPT for typed questions. AI Teacher can explain music but cannot change it or operate the app.",false);
  app.cxText("This optional voice connection uses your separately saved OpenAI API key and API usage charges. It does not use your ChatGPT-plan connection. Opening this screen sends nothing. Connecting sends the whole supplied music and current place. While connected, the microphone stays on through replies unless you pause it. Ending or leaving the conversation turns it off. The voice is AI generated. Headphones help keep speech out of the microphone. No microphone recording is saved by SpeakTab.",false);
  teacherStatus=app.cxText(lastStatus,false);teacherStatus.setAccessibilityLiveRegion(android.view.View.ACCESSIBILITY_LIVE_REGION_POLITE);teacherTranscript=app.cxReadable(lastTranscript.isEmpty()?"No spoken reply yet.":lastTranscript);microphoneChoice(this::showTeacher);
  String model=app.getSharedPreferences("voice",0).getString("model","gpt-realtime-2.1");app.cxButton("Audio model: "+model,()->{EditText input=new EditText(app);input.setText(model);input.setSingleLine(true);new AlertDialog.Builder(app).setTitle("Realtime audio model ID").setView(input).setPositiveButton("Save model",(d,w)->{try{String value=TeacherProtocol.model(input.getText().toString());teacher.end();app.getSharedPreferences("voice",0).edit().putString("model",value).apply();showTeacher();}catch(Exception e){app.cxError(e.getMessage());}}).setNegativeButton("Cancel",null).show();});
  String voice=app.getSharedPreferences("voice",0).getString("voice","marin");app.cxButton("AI voice: "+voice,()->new AlertDialog.Builder(app).setTitle("AI voice").setItems(new String[]{"Marin","Cedar"},(d,index)->{teacher.end();app.getSharedPreferences("voice",0).edit().putString("voice",index==0?"marin":"cedar").apply();showTeacher();}).setNegativeButton("Cancel",null).show());
  app.cxButton("API key connection settings",()->{teacher.end();app.vxApiSettings();});app.cxButton("Connect AI Teacher",this::connectTeacher);app.cxButton("Resume microphone",()->app.vxPermission(()->{try{teacher.resumeListening();}catch(Exception e){app.cxError(e.getMessage());}}));app.cxButton("Pause microphone",()->{try{teacher.pauseListening();}catch(Exception e){app.cxError(e.getMessage());}});app.cxButton("End conversation",teacher::end);app.cxButton("Return to reading or library",()->{stopAll();app.cxReturn();});app.cxFinish();
 }
 private void connectTeacher(){app.vxPermission(()->{if(app.vxTeacherActive())startTeacher();});}
 private void startTeacher(){try{commands.stop();app.cxStop();String key=new DeviceKeyStore(app).read();teacher.connect(key,app.getSharedPreferences("voice",0).getString("model","gpt-realtime-2.1"),app.getSharedPreferences("voice",0).getString("voice","marin"),teacherContext,builtIn(),(status,transcript)->{lastStatus=status;lastTranscript=transcript;if(app.vxTeacherActive()){if(teacherStatus!=null)teacherStatus.setText(status);if(teacherTranscript!=null)teacherTranscript.setText(transcript.isEmpty()?"No spoken reply yet.":transcript);}});}catch(Exception e){app.cxError(e.getMessage());}}
 void screenChanged(String name){if(!name.equals("Reading"))commands.stop();if(!name.equals("Voice — AI Teacher"))teacher.end();}
 void paused(){if(app.vxPermissionPending()){commands.stop();return;}stopAll();}
 void stopAll(){commands.stop();teacher.end();}
 void close(){commands.close();teacher.close();app.unregisterReceiver(noisy);}
}
