package org.speaktab.practice;

import android.app.AlertDialog;
import android.os.*;
import android.text.*;
import android.view.KeyEvent;
import android.widget.*;
import java.nio.charset.StandardCharsets;
import java.util.*;
import org.json.*;

/** Same-Activity native composer. All music changes pass through Review and Apply. */
final class ComposerUi {
 interface Task {void run()throws Exception;}
 interface Interpretation {void finished(String answer,Exception error);}
 private final MainActivity app;private final ComposerFiles files;
 private final Handler handler=new Handler(Looper.getMainLooper());
 private ComposerSession session;private EditText description;private String view="",lastSaveError="";private int eventOffset;
 private long interpretation;private boolean waiting;
 private final Runnable delayedSave=()->keep();
 ComposerUi(MainActivity app){this.app=app;files=new ComposerFiles(app);}
 boolean active(){return app.cxActive();}
 private void run(Task task){try{task.run();}catch(Exception e){app.cxError(e.getMessage());}}
 private void button(String name,Task task){app.cxButton(name,()->run(task));}
 private void begin(String title){description=null;view=title;app.cxScreen(title);app.cxText(title,true);}
 private void finish(){button("Return to reading or library",()->{if(keep())app.cxReturn();});if(session!=null&&session.formDraft.has("conversation")&&!view.equals("ChatGPT composition conversation"))button("Read ChatGPT composition replies",this::conversation);button("Connection and ChatGPT models",()->{if(keep())app.cxConnection();});app.cxFinish();}
 private void later(){handler.removeCallbacks(delayedSave);handler.postDelayed(delayedSave,500);}
 private void watch(EditText field,Runnable update){field.addTextChangedListener(new TextWatcher(){public void beforeTextChanged(CharSequence s,int st,int c,int a){}public void onTextChanged(CharSequence s,int st,int before,int count){update.run();if(session!=null)session.discard();later();}public void afterTextChanged(Editable e){}});}
 private JSONObject form(String kind)throws Exception{session.formDraft.put("kind",kind);JSONObject saved=session.formDraft.optJSONObject(kind);if(saved==null){saved=new JSONObject();session.formDraft.put(kind,saved);}return saved;}
 private EditText formField(String key,String label,String initial,boolean multi)throws Exception{JSONObject saved=session.formDraft.getJSONObject(session.formDraft.getString("kind"));EditText e=app.cxField(label,saved.optString(key,initial),multi);e.setFilters(new InputFilter[]{new InputFilter.LengthFilter(multi?50000:10000)});watch(e,()->{try{saved.put(key,e.getText().toString());}catch(Exception ex){app.cxError(ex.getMessage());}});return e;}
 boolean keep(){handler.removeCallbacks(delayedSave);if(session==null)return true;try{files.save(session);app.getSharedPreferences("composer",0).edit().putString("last",session.projectId).apply();lastSaveError="";return true;}catch(Exception e){String message="Your composition remains open but could not be saved. Keep this screen open, try Save again, or export a project copy. "+e.getMessage();if(!message.equals(lastSaveError)){app.cxError(message);lastSaveError=message;}return false;}}
 void pause(){keep();}
 void close(){handler.removeCallbacks(delayedSave);interpretation++;waiting=false;}
 private ComposerSession.Commit commit(){return workspace->files.save(session.projectId,workspace);}
 void open(){if(!keep())return;projects();}
 void importReading(ComposerScore imported)throws Exception{
  if(!keep())return;
  ComposerSession next=new ComposerSession();
  next.score=imported;next.repairCursor();files.save(next);
  app.cxStop();session=next;eventOffset=0;dashboard();
  app.cxMessage("Editable copy saved. Choose Read or edit applied events to review the music.");
 }

 void create(){if(!keep())return;projects();newProject();}
 void restore(){run(()->{String last=app.getSharedPreferences("composer",0).getString("last","");if(last.isEmpty()){projects();return;}session=files.load(last);String kind=session.formDraft.optString("kind");if(kind.equals("entry"))entry(false,false);else if(kind.equals("settings"))settings();else if(kind.equals("part"))part(session.formDraft.optJSONObject("part")==null?"":session.formDraft.getJSONObject("part").optString("partId"));else if(kind.equals("markings"))instrumentMarkings(session.formDraft.getJSONObject("markings").getString("eventId"));else if(kind.equals("harmonic"))harmonic();else if(kind.equals("braille"))brailleMusic(-1);else if(kind.equals("conversation"))conversation();else if(!session.draft.isEmpty())describe();else dashboard();});}
 String createLesson(String title,String instrument)throws Exception{if(!keep())throw new java.io.IOException("The current composition could not be saved.");ComposerSession next=new ComposerSession();next.score.title="Learning practice: "+title;next.score.parts.clear();next.score.parts.add(new ComposerScore.Part("p1",instrument,instrument));files.save(next);return next.projectId;}
 void openLesson(String id)throws Exception{if(!keep())return;ComposerSession next=files.load(id);session=next;eventOffset=0;dashboard();}
 String projectId(){return session==null?"":session.projectId;}
 ComposerScore appliedScore(){return session==null?null:session.score;}
 void lessonAction(String action)throws Exception{if(!keep())return;switch(action){case "entry":entry(false,false);break;case "freshEntry":entry(false,true);break;case "description":describe();break;case "review":if(session.hasPending())review();else{if(session.formDraft.optString("kind").equals("entry"))entry(false,false);else describe();app.cxMessage("Preview the retained entry again, then read and accept its proposal. An unaccepted review is not restored automatically.");}break;case "composerPlayback":playback();break;case "composerEvents":events();break;case "expressions":expressions();break;case "measures":measureTools();break;default:dashboard();break;}}
 void putLessonDescription(String value)throws Exception{if(!keep())return;session.draft=value;session.discard();keep();describe();}
 void refreshLessonScreen(){if(!keep())return;String kind=session==null?"":session.formDraft.optString("kind");run(()->{if(kind.equals("entry"))entry(false,false);else if(kind.equals("description"))describe();else dashboard();});}
 private void projects(){
  if(!keep())return;cancel(false);begin("Composer projects");app.cxText("Create and edit pitched music, hear it, and export MusicXML. Composer projects are stored separately from imported readings. Descriptions and unfinished entry forms are kept locally; proposed changes still require Review and Apply.",false);
  button("Learn by doing",app::cxLearn);if(session!=null)button("Resume "+session.score.title,this::dashboard);button("Create a new composition",this::newProject);button("Open file",app::pickImport);
  int damaged=0;ArrayList<ComposerSession> projects=new ArrayList<>();for(String id:files.identities())try{projects.add(files.load(id));}catch(Exception e){damaged++;}
  projects.sort(Comparator.comparing(s->s.score.title.toLowerCase(Locale.ROOT)));
  for(ComposerSession row:projects){
   button("Open composition "+row.score.title,()->{if(!keep())return;session=files.load(row.projectId);eventOffset=0;dashboard();});
   button("Delete composition "+row.score.title,()->confirmDeleteProject(row));
  }
  if(projects.isEmpty())app.cxText("No compositions saved yet.",false);if(damaged>0)app.cxText(damaged+" project files could not be opened. They have been kept for recovery.",false);
  finish();
 }
 private void confirmDeleteProject(ComposerSession row){
  new AlertDialog.Builder(app).setTitle("Delete composition?")
   .setMessage("Delete "+row.score.title+" and its unfinished entries from SpeakTab? This cannot be undone. Exported copies stay in their saved folders.")
   .setPositiveButton("Delete composition",(d,w)->run(()->{
    boolean open=session!=null&&session.projectId.equals(row.projectId);
    if(open)close();
    files.delete(row.projectId);
    if(open){session=null;description=null;}
    android.content.SharedPreferences prefs=app.getSharedPreferences("composer",0);
    if(prefs.getString("last","").equals(row.projectId))prefs.edit().remove("last").apply();
    app.lxProjectRemoved(row.projectId);
    projects();app.cxMessage("Composition deleted.");
   })).setNegativeButton("Keep composition",null).show();
 }
 private void newProject(){if(!keep())return;new AlertDialog.Builder(app).setTitle("Instrument for the first part").setItems(ComposerScore.INSTRUMENTS,(d,index)->run(()->{ComposerSession next=new ComposerSession();next.score.parts.clear();next.score.parts.add(new ComposerScore.Part("p1",ComposerScore.INSTRUMENTS[index],ComposerScore.INSTRUMENTS[index]));files.save(next);session=next;eventOffset=0;dashboard();app.cxMessage("New composition saved locally: four measures in 4/4 at 88 quarter notes per minute. Score settings changes the title, length, time, key and tempo.");})).setNegativeButton("Cancel",null).show();}
 private void dashboard(){
  if(!keep())return;if(session==null){projects();return;}session.repairCursor();begin("Compose music");app.cxText(session.score.title,true);ComposerLanguage.Cursor c=session.cursor;
  app.cxReadable(session.score.numerator+"/"+session.score.denominator+", "+session.score.tempo+" quarter notes per minute, "+session.score.measures+" measures.\nCurrent entry: "+session.score.part(c.part).name+", measure "+c.measure+", beat "+c.beat+", staff "+c.staff+", voice "+c.voice+", "+c.duration+".\nBeats use quarter-note units; 1 is the beginning of a measure.");
  if(session.score.part(session.cursor.part).tuning.length>0)button("Add guitar harmonic",this::harmonic);button("Describe music",this::describe);button("Braille music",()->brailleMusic(-1));button(session.formDraft.has("entry")?"Resume unfinished note entry":"Enter notes, chords or rests",()->entry(false,false));if(session.hasPending())button("Review proposed changes",this::review);
  if(session.formDraft.has("markings")){button("Resume unfinished instrument markings",()->instrumentMarkings(session.formDraft.getJSONObject("markings").getString("eventId")));button("Discard unfinished marking choices",()->new AlertDialog.Builder(app).setTitle("Discard unfinished marking choices?").setMessage("Only the unaccepted marking draft is removed. Applied music and markings are kept.").setPositiveButton("Discard draft",(d,w)->run(()->{session.formDraft.remove("markings");dashboard();})).setNegativeButton("Keep draft",null).show());}button("Start a fresh music entry",()->entry(false,true));button("Read added music as normal text",this::readAddedMusic);button("Read or edit applied events",this::events);button("Choose current part",this::choosePart);button("Score settings",this::settings);button("Nashville major tonic",this::nashvilleTonic);button("Expression over a passage",this::expressions);button("Measure tools",this::measureTools);button("Parts and instruments",this::parts);
  button("AI Teacher about this composition",()->app.vxTeacherComposition("Current composer entry: "+session.score.part(session.cursor.part).name+", measure "+session.cursor.measure+", beat "+session.cursor.beat+", staff "+session.cursor.staff+", voice "+session.cursor.voice+".\n\n"+session.score.report()));button("Playback and looping",this::playback);button("Stop music",app::cxStop);button("Undo applied change",this::undo);button("Redo applied change",this::redo);
  button("Open file",app::pickImport);button("Save project on this device",()->{if(keep())app.cxMessage("Composition and unfinished description or entry saved on this device.");});button("Export Android composer project",this::exportProject);button("Export applied music as MusicXML",this::exportXml);button("Export applied music as Guitar Pro",this::exportGuitarPro);button("Export applied music as readable text",()->app.cxExport(session.score.report().getBytes(StandardCharsets.UTF_8),filename()+" - composition.txt","text/plain"));
  button("Learn by doing",app::cxLearn);button("How to compose",this::help);button("Composer projects",this::projects);finish();
 }
 private String filename(){return session.score.title.replaceAll("[\\\\/:*?\"<>|]","_").trim();}
 private void choosePart(){String[] names=new String[session.score.parts.size()];for(int i=0;i<names.length;i++)names[i]=session.score.parts.get(i).name;new AlertDialog.Builder(app).setTitle("Current composing part").setItems(names,(d,index)->{session.cursor.part=session.score.parts.get(index).id;session.cursor.staff=1;session.cursor.selected="";dashboard();}).setNegativeButton("Cancel",null).show();}
 private void nashvilleTonic()throws Exception{
  if(!keep())return;begin("Nashville major tonic");app.cxText("Current Nashville major tonic: "+(session.score.nashvilleTonic.isEmpty()?"not chosen":session.score.nashvilleTonic)+". Choose the key center to call 1 before entering a number chord. This setting guides number-chord entry and does not change the score key signature or existing notes. Use F3 and Enter on a tonic; review then Accept these changes.",false);
  for(String tonic:NashvilleNumbers.MAJOR_TONICS)button(tonic+" major",()->{ComposerScore next=session.score.copy();next.nashvilleTonic=tonic;stage(next,session.cursor,"Nashville major tonic set to "+tonic+". Existing notes and the written key signature are unchanged.","nashville");});
  button("Clear Nashville major tonic",()->{ComposerScore next=session.score.copy();next.nashvilleTonic="";stage(next,session.cursor,"Nashville major tonic cleared. Existing notes are unchanged.","nashville");});
  button("Return to Composer",this::dashboard);finish();
 }
 private void brailleMusic(int lesson)throws Exception {
  if(!keep())return;
  boolean composing=lesson<0;
  JSONObject saved=composing?form("braille"):null;
  begin(composing?"Braille music":"Learn Braille music");
  app.cxText(composing
   ? "Enter music in "+session.score.part(session.cursor.part).name+", measure "+session.cursor.measure+", beat "+session.cursor.beat+"."
   : BrailleMusicEntry.TITLES[lesson]+". "+BrailleMusicEntry.LESSONS[lesson],false);
  app.cxText(BrailleMusicEntry.DIRECTIONS+" To reach each named control on BrailleSense, press F3 and then Enter. Select Use computer Braille input if your device sends six-dot computer Braille characters when you chord. Use a blank at the barline in that mode.",false);
  app.cxText("Braille music entry and MusicXML translation are experimental. Use the preview and compare the result with your original music before relying on it.",false);
  EditText cells=app.cxField(BrailleMusicEntry.INPUT,composing?saved.optString("cells",""):"",true);
  cells.setInputType(InputType.TYPE_CLASS_TEXT|InputType.TYPE_TEXT_FLAG_MULTI_LINE|InputType.TYPE_TEXT_FLAG_NO_SUGGESTIONS);
  cells.setFilters(new InputFilter[]{new InputFilter.LengthFilter(2000)});
  CheckBox hear=new CheckBox(app);
  hear.setText("Play the last complete note as you type");
  hear.setChecked(true);
  app.cxAddControl(hear);
  CheckBox ascii=new CheckBox(app);
  ascii.setText("Use computer Braille input");
  ascii.setChecked(composing&&saved.optBoolean("ascii"));
  app.cxAddControl(ascii);
  ascii.setOnCheckedChangeListener((view,checked)->{
   if(composing)run(()->{saved.put("ascii",checked);session.discard();later();});
  });
  Runnable lastNote=()->{
   if(!app.cxCanShow() || !cells.isAttachedToWindow() || !hear.isChecked())return;
   try{
    String input=brailleInput(cells,ascii);
    ComposerScore entered=composing?BrailleMusicEntry.build(session.score,session.cursor,input).score
     :BrailleMusicEntry.practice(input);
    ComposerScore.Event event=entered.events.get(entered.events.size()-1);
    app.cxPlayBraille(brailleLastNote(event),entered.describe(event));
   }catch(IllegalArgumentException incomplete){ /* A multi-cell sign can be incomplete while typing. */ }
   catch(Exception error){app.cxError(error.getMessage());}
  };
  cells.addTextChangedListener(new TextWatcher(){
   public void beforeTextChanged(CharSequence value,int start,int count,int after){}
   public void onTextChanged(CharSequence value,int start,int before,int count){
    if(composing)run(()->{saved.put("cells",value.toString());if(session.hasPending())session.discard();later();});
    handler.removeCallbacks(lastNote);
    if(hear.isChecked())handler.postDelayed(lastNote,420);
   }
   public void afterTextChanged(Editable value){}
  });
  if(composing)button("Preview Braille passage",()->{
   handler.removeCallbacks(lastNote);
   session.stage(BrailleMusicEntry.build(session.score,session.cursor,brailleInput(cells,ascii)));
   review();
  });
  else{
   button("Check exercise",()->{
    String feedback=BrailleMusicEntry.lessonFeedback(lesson,brailleInput(cells,ascii));
    if(feedback==null)app.cxMessage("Correct. Choose another Braille music exercise or Hear passage to listen again.");
    else new AlertDialog.Builder(app).setTitle("Check exercise").setMessage(feedback).setPositiveButton("Close",null).show();
   });
   button("Show example answer",()->brailleReference("Example in numbered dots. "+BrailleMusicEntry.ANSWERS[lesson],lesson));
  }
  button("Hear passage",()->{
   handler.removeCallbacks(lastNote);
   String input=brailleInput(cells,ascii);
   ComposerScore entered=composing?BrailleMusicEntry.build(session.score,session.cursor,input).score
    :BrailleMusicEntry.practice(input);
   List<ComposerScore.Event> passage=entered.events.subList(composing?session.score.events.size():0,entered.events.size());
   int first=passage.stream().mapToInt(event->event.measure).min().getAsInt();
   int last=passage.stream().mapToInt(event->event.measure).max().getAsInt();
   int through=first;
   while(through<last&&(entered.measureStart(through+2)-entered.measureStart(first))*60.0/(ComposerScore.QUARTER*entered.tempo)<=30)through++;
   ScoreAudio.Plan plan=ComposerMusic.audio(entered,composing?session.cursor.part:"",first,through,100);
   plan.seconds=Math.min(plan.seconds,30);
   plan.tones.removeIf(tone->tone.start>=plan.seconds);
   app.cxPlayBraille(plan,"Playing up to the first 30 seconds of this Braille passage.");
  });
  button("Stop passage audio",()->{handler.removeCallbacks(lastNote);app.cxStop();});
  button("Show entered Braille cells",()->app.cxShowBraillePreview("Entered Braille music cells",
   BrailleMusicEntry.enteredBrf(brailleInput(cells,ascii)),filename()+" - Braille music.brf","Save entered music as BRF","Close entered Braille music"));
  button("Save entered music as BRF",()->app.cxExport(BrailleMusicEntry.enteredBrf(brailleInput(cells,ascii)).getBytes(StandardCharsets.US_ASCII),filename()+" - Braille music.brf","application/octet-stream"));
  if(composing)button("Translate MusicXML to Braille music",app::cxChooseBrailleScore);
  button("Braille music signs",()->brailleReference(BrailleMusicEntry.reference(),lesson));
  button("Braille music course",this::brailleCourse);
  button(composing?"Learn Braille music":"Choose another Braille music exercise",this::brailleLessons);
  button(composing?"Return to Composer":"Return to Braille music",composing?this::dashboard:()->brailleMusic(-1));
  finish();
  cells.requestFocus();
 }
 private static String brailleInput(EditText field,CheckBox ascii){
  String input=field.getText().toString();
  return ascii.isChecked()?BrailleMusicEntry.decodeAscii(input):input;
 }
 private void brailleLessons(){
  begin("Braille music exercises");
  for(int i=0;i<BrailleMusicEntry.TITLES.length;i++){
   final int lesson=i;
   button(BrailleMusicEntry.TITLES[i],()->brailleMusic(lesson));
  }
  button("Braille music course",this::brailleCourse);
  button("Return to Braille music",()->brailleMusic(-1));
  finish();
 }
 void brailleCourse()throws Exception{
  String content;
  try(java.io.InputStream stream=app.getAssets().open("help/Braille Music Lessons.txt")){
   content=new String(ReadingImporter.readBounded(stream,100000),StandardCharsets.UTF_8);
  }
  new AlertDialog.Builder(app).setTitle("Braille music course").setMessage(content)
   .setPositiveButton("Close",null).show();
 }
 private void brailleReference(String content,int lesson){
  AlertDialog window=new AlertDialog.Builder(app).setTitle(lesson<0?"Braille music signs":"Braille music reference")
   .setMessage(content).setPositiveButton("Close",null).create();
  window.show();
 }
 private static ScoreAudio.Plan brailleLastNote(ComposerScore.Event event){
  ScoreAudio.Plan plan=new ScoreAudio.Plan();
  for(ComposerScore.Pitch pitch:event.pitches)
   plan.tones.add(new ScoreAudio.Tone(ComposerScore.pitchValue(pitch.name),0,.28,0,false,0,false));
  plan.seconds=.36;
  return plan;
 }
 private void describe(){
  if(!keep())return;run(()->session.formDraft.put("kind","description"));begin("Describe music");ComposerScore.Part current= session.score.part(session.cursor.part);
  String example=app.cxPractising()?"Use your lesson’s notes. Full words or shorthand work.":current.instrument.equals("Percussion")?"Example: m1 b1 Acoustic Snare qn.":current.tuning.length>0?"Example: m1 b1 1-0 qn then 1-2 qn.":"Example: m1 b1 C4 qn then E4 qn.";
  app.cxText(example+" Control+Enter previews. For number chords, first choose Nashville major tonic in Composer, then type Nashville 6m chord quarter on Guitar or Nashville 6m chord octave 4 quarter on Piano. How to compose lists more ways to write it.",false);
  description=app.cxField("Music description",session.draft,true);description.setFilters(new InputFilter[]{new InputFilter.LengthFilter(100000)});watch(description,()->session.draft=description.getText().toString());
  button("Preview musical instructions",this::local);button("Interpret with the selected ChatGPT connection",this::interpret);if(session.hasPending())button("Review proposed changes",this::review);
  button("Save description and return",this::dashboard);button("How to compose",this::help);finish();description.requestFocus();
 }
 private void harmonic()throws Exception{
  if(!keep())return;ComposerScore.Part part=session.score.part(session.cursor.part);ComposerScore.require(part.tuning.length>0,"Choose a Guitar, Bass or Ukulele part first.");JSONObject f=form("harmonic");begin("Add guitar harmonic");app.cxText("Use F3 to each named field. Natural harmonics use base fret 0; artificial harmonics need a fretted base note. Touch 12, 7, 19, 5 or 24 frets above that base. Frets are relative to the capo. Sounding pitch is calculated; playback uses a harmonic sample approximation. Preview harmonic has no dedicated shortcut: F3 to it and Enter, review, then Accept these changes.",false);
  EditText kind=formField("type","Harmonic type: natural or artificial","natural",false),str=formField("string","Harmonic string","1",false),base=formField("base","Harmonic base fret","0",false),touch=formField("touch","Harmonic touching fret","12",false),length=formField("duration","Harmonic duration",session.cursor.duration,false);
  button("Preview harmonic",()->{ComposerScore next=session.score.copy();ComposerScore.Event event=new ComposerScore.Event();event.part=part.id;event.measure=session.cursor.measure;event.beat=session.cursor.beat;event.staff=session.cursor.staff;event.voice=session.cursor.voice;event.duration=length.getText().toString();event.pitches.add(ComposerHarmonics.make(part,Integer.parseInt(str.getText().toString()),Integer.parseInt(base.getText().toString()),kind.getText().toString().trim().toLowerCase(Locale.ROOT),Integer.parseInt(touch.getText().toString())));next.events.add(event);stage(next,session.cursor,"Add explicitly chosen harmonic. Review before Apply.","harmonic");});button("Keep harmonic choices and return",this::dashboard);finish();
 }
 private void local()throws Exception{if(!keep())return;session.stage(ComposerLanguage.local(session.score,session.cursor,session.draft));app.lxRecord(GuidedLessons.PREVIEWED);review();}
 private void conversation()throws Exception{
  if(!keep())return;JSONObject state=ComposerConversation.state(session);session.formDraft.put("kind","conversation");begin("ChatGPT composition conversation");app.cxText("Read ChatGPT replies below. Use F3 to Your reply to ChatGPT to answer a question, then F3 to Send reply to ChatGPT and Enter. Ordinary Enter in the answer box starts a new line. Applied music still requires Review and Accept these changes.",false);app.cxReadable(state.optString("history","No composer replies yet."));
  if(!state.optString("question").isEmpty()){app.cxText("Question waiting: "+state.optString("question"),true);EditText reply=app.cxField("Your reply to ChatGPT",state.optString("reply"),true);reply.setFilters(new InputFilter[]{new InputFilter.LengthFilter(20000)});watch(reply,()->{try{state.put("reply",reply.getText().toString());}catch(Exception e){app.cxError(e.getMessage());}});button("Send reply to ChatGPT",()->interpret(true));}
  button("Start a new composition request",()->{session.formDraft.remove("conversation");describe();});if(session.hasPending())button("Review proposed changes",this::review);button("Save reply and return to composer",this::dashboard);finish();
 }
 private void interpret()throws Exception{if(session.formDraft.has("conversation")&&!ComposerConversation.state(session).optString("question").isEmpty()){conversation();return;}interpret(false);}
 private void interpret(boolean answering)throws Exception{
  if(!keep()||waiting)return;String input=ComposerConversation.prompt(session,answering);String base=session.score.json().toString(),project=session.projectId,draft=session.draft,history=ComposerConversation.state(session).toString();String sent=answering?ComposerConversation.state(session).optString("reply"):draft;ComposerLanguage.Cursor cursor=session.cursor.copy();long request=++interpretation;waiting=true;begin("Waiting for composition interpretation");app.cxText("The composition and request are sent through your selected connection. A reply includes the original request and earlier questions and answers. Nothing is applied automatically. Cancel keeps your unsent answer.",false);button("Cancel interpretation and keep reply",()->{cancel(true);if(answering)conversation();else describe();});finish();
  app.cxInterpret(input,(answer,error)->{if(request!=interpretation||session==null||!session.projectId.equals(project))return;waiting=false;
   run(()->{if(error!=null){if(app.cxCanShow()){if(answering)conversation();else describe();}throw error;}ComposerScore.require(base.equals(session.score.json().toString())&&draft.equals(session.draft)&&history.equals(ComposerConversation.state(session).toString()),"The score, description or reply changed while interpreting. Your draft was kept; send it again.");boolean proposed=ComposerConversation.accept(session,cursor,answer,sent,answering);keep();if(app.cxCanShow()&&view.equals("Waiting for composition interpretation")){if(proposed)review();else conversation();}else app.cxMessage("ChatGPT composition reply ready. Open Composer and Read ChatGPT composition replies.");});
  });
 }
 private void cancel(boolean network){if(waiting){interpretation++;waiting=false;if(network)app.cxCancelInterpret();}}
 private void stage(ComposerScore score,ComposerLanguage.Cursor cursor,String explanation,String form)throws Exception{session.stage(new ComposerLanguage.Change(score,cursor,explanation,false,form));app.lxRecord(GuidedLessons.PREVIEWED);review();}
 private void review()throws Exception{
  if(!keep())return;begin("Review composition changes");app.cxReadable(session.review());button("Accept these changes",this::apply);button("Cancel proposal and keep entry",()->{session.discard();dashboard();});button("Return to composer without applying",this::dashboard);finish();
 }
 private void apply()throws Exception{session.apply(commit());dashboard();app.cxMessage("Reviewed changes applied and saved. Undo remains available.");}
 private void undo()throws Exception{session.undo(commit());dashboard();app.cxMessage("Undid the last applied change and saved the result.");}
 private void redo()throws Exception{session.redo(commit());dashboard();app.cxMessage("Redid the change and saved the result.");}
 private void entry(boolean replace,boolean reset)throws Exception{
  if(!keep())return;if(reset&&session.formDraft.has("entry")){new AlertDialog.Builder(app).setTitle("Replace unfinished music entry?").setMessage("The existing unfinished entry will be replaced. Applied music and other drafts are kept. Export an Android composer project first if you want to retain this draft.").setPositiveButton("Replace unfinished entry",(d,w)->run(()->{session.formDraft.remove("entry");entry(replace,false);})).setNegativeButton("Keep unfinished entry",null).show();return;}JSONObject f=form("entry");ComposerScore.Event selected=replace?session.score.event(session.cursor.selected):null;
  if(selected!=null){f.put("partId",selected.part);f.put("replaceId",selected.id);StringJoiner notes=new StringJoiner(" + ");for(ComposerScore.Pitch n:selected.pitches)notes.add(n.percussionKey>=0?ComposerPercussion.name(n.percussionKey):n.string>0?n.string+"-"+n.fret:n.name);f.put("notes",selected.rest()?"rest":notes.toString()).put("measure",String.valueOf(selected.measure)).put("beat",selected.beat).put("staff",String.valueOf(selected.staff)).put("voice",String.valueOf(selected.voice)).put("duration",selected.duration).put("lyric",selected.lyric).put("words",selected.words).put("dynamic",selected.dynamic).put("articulation",selected.articulation).put("vibrato",selected.vibrato).put("legato",selected.legato);}
  String entryPart=f.optString("partId",session.cursor.part);f.put("partId",entryPart);ComposerScore.require(session.score.parts.stream().anyMatch(p->p.id.equals(entryPart)),"The part for this unfinished entry was removed. Its text is kept in the project. Use Start a fresh music entry to enter music in the current part.");String replaceId=f.optString("replaceId");begin(replaceId.isEmpty()?"Enter music":"Edit applied event");ComposerScore.Part instrument=session.score.part(entryPart);
  boolean fretted=instrument.tuning.length>0;
  boolean percussion=instrument.instrument.equals("Percussion");
  String noteLabel=percussion?"Percussion sounds or rest":fretted?"Notes, string-fret pairs or rest":"Notes or rest";
  app.cxText("Part: "+instrument.name+". "+(percussion?"Use named sounds.":fretted?"Example: 1-0 + 2-1.":"Example: C4 + E4 + G4."),false);
  EditText notes=formField("notes",noteLabel,"",false),measure=formField("measure","Measure",String.valueOf(session.cursor.measure),false),beat=formField("beat","Beat in quarter-note units",session.cursor.beat,false),duration=formField("duration","Duration such as quarter dotted half or eighth triplet",session.cursor.duration,false);
  
  if(session.score.part(entryPart).instrument.equals("Percussion"))button("Choose a percussion sound",()->new AlertDialog.Builder(app).setTitle("Add simultaneous percussion sound").setItems(ComposerPercussion.NAMES,(d,i)->{String current=notes.getText().toString().trim();notes.setText((current.isEmpty()||current.equalsIgnoreCase("rest")?"":current+" + ")+ComposerPercussion.NAMES[i]);}).setNegativeButton("Cancel",null).show());
  final EditText[] extra=new EditText[8];boolean show=f.optInt("staff",session.cursor.staff)!=1||f.optInt("voice",session.cursor.voice)!=1||!f.optString("lyric").isEmpty()||!f.optString("words").isEmpty()||!f.optString("dynamic").isEmpty()||!f.optString("articulation").isEmpty()||!f.optString("legato").isEmpty()||!f.optString("vibrato").isEmpty();
  app.cxGroup("More note options",show,()->{app.cxText("For ordinary single-line entry keep Staff 1 and Voice 1. Piano and harp use Staff 2 for the lower staff. A voice number separates independent rhythms on the same staff; it is not a different singer or playback voice.",false);extra[0]=formField("staff","Staff 1 or 2 for piano and harp",String.valueOf(session.cursor.staff),false);extra[1]=formField("voice","Voice 1 to 4",String.valueOf(session.cursor.voice),false);extra[2]=formField("lyric","Lyric for this note or chord optional","",false);extra[3]=formField("words","Written direction optional","",false);extra[4]=formField("dynamic","Dynamic marking optional","",false);extra[5]=formField("articulation","Articulation optional","",false);extra[7]=formField("vibrato","Vibrato optional slight or wide","",false);extra[6]=formField("legato","Connection from preceding fretted note optional","",false);if(!fretted)app.cxHideField(extra[6]);});
  EditText staff=extra[0],voice=extra[1],lyric=extra[2],words=extra[3];
  button("Preview this entry",()->{
   if(!keep())return;ComposerScore next=session.score.copy();ComposerScore.Event event=new ComposerScore.Event();event.part=entryPart;event.measure=Integer.parseInt(measure.getText().toString().trim());event.beat=beat.getText().toString().trim();event.duration=duration.getText().toString().trim();event.staff=Integer.parseInt(staff.getText().toString().trim());event.voice=Integer.parseInt(voice.getText().toString().trim());event.vibrato=extra[7].getText().toString().trim().toLowerCase(Locale.ROOT);event.legato=extra[6].getText().toString().trim().toLowerCase(Locale.ROOT);event.lyric=lyric.getText().toString();event.words=words.getText().toString();String dynamic=extra[4].getText().toString().trim();if(dynamic.equalsIgnoreCase("piano"))dynamic="p";if(!dynamic.isEmpty()){String[] mark=MusicalMarks.take(dynamic);ComposerScore.require(mark[0].trim().isEmpty()&&!mark[1].isEmpty(),"Choose a standard dynamic symbol such as p, mf or sfz, or a supported name such as mezzo forte.");event.dynamic=mark[1];}String articulation=extra[5].getText().toString().trim();if(!articulation.isEmpty()){String[] mark=MusicalMarks.take(articulation);ComposerScore.require(mark[0].trim().isEmpty()&&!mark[2].isEmpty(),"Choose staccato, staccatissimo, tenuto, accent or marcato. Put other instructions in Written direction.");event.articulation=mark[2];}String values=notes.getText().toString().trim();ComposerScore.require(!values.isEmpty(),"Enter notes, string-fret pairs or rest.");ComposerScore.Part part=next.part(event.part);
   if(!values.equalsIgnoreCase("rest")&&part.instrument.equals("Percussion"))event.pitches.addAll(ComposerPercussion.parse(values));else if(!values.equalsIgnoreCase("rest"))for(String token:values.split("[+ ,]+")){if(token.matches("\\d{1,2}-\\d{1,2}")){String[] pair=token.split("-");int string=Integer.parseInt(pair[0]),fret=Integer.parseInt(pair[1]);ComposerScore.require(string>=1&&string<=part.tuning.length&&fret>=0&&fret<=36,"Choose an existing string and fret 0 to 36.");ComposerScore.Pitch pitch=new ComposerScore.Pitch(ComposerScore.pitchName(ComposerScore.pitchValue(part.tuning[string-1])+part.capo+fret));pitch.string=string;pitch.fret=fret;event.pitches.add(pitch);}else event.pitches.add(new ComposerScore.Pitch(token));}
   if(!replaceId.isEmpty()){ComposerScore.Event before=next.event(replaceId);ComposerScore.retainMarkings(before,event);for(ComposerScore.Pitch n:event.pitches)for(ComposerScore.Pitch old:before.pitches)if(!old.harmonic.isEmpty()&&n.string==old.string&&n.fret==old.fret){n.name=old.name;n.harmonic=old.harmonic;n.harmonicTouch=old.harmonicTouch;}next.events.remove(before);event.id=replaceId;}next.events.add(event);next.validate();ComposerLanguage.Cursor cursor=session.cursor.copy();long end=next.end(event);cursor.measure=next.measureAt(end);cursor.beat=next.beatAt(end);cursor.staff=event.staff;cursor.voice=event.voice;cursor.duration=event.duration;cursor.selected=event.id;
   stage(next,cursor,replaceId.isEmpty()?"Proposed note chord or rest entry.":"Proposed replacement of the selected event.","entry");
  });button("Save unfinished entry and return",this::dashboard);finish();notes.requestFocus();
 }
 private void expressions()throws Exception{
  if(!keep())return;form("expression");begin("Expression over a passage");app.cxText("Expressions retain start and end positions: crescendo grows louder, diminuendo quieter, piano pedal sustains notes, and slur joins a phrase. Choose the current part before opening this screen. Positions use quarter-note beats. Slur endpoints need existing note onsets. Use F3 to select each named control and Enter to activate it. Every change is reviewed before Apply.",false);
  EditText kind=formField("kind","Expression kind crescendo diminuendo pedal or slur","crescendo",false),first=formField("first","Start measure",String.valueOf(session.cursor.measure),false),at=formField("at","Start beat",session.cursor.beat,false),last=formField("last","End measure",String.valueOf(Math.min(session.score.measures,session.cursor.measure+1)),false),end=formField("end","End beat","1",false),staff=formField("staff","Staff",String.valueOf(session.cursor.staff),false),voice=formField("voice","Voice",String.valueOf(session.cursor.voice),false),quiet=formField("from","Starting dynamic for crescendo or diminuendo","p",false),loud=formField("to","Ending dynamic for crescendo or diminuendo","f",false);
  button("Preview new expression",()->{ComposerScore next=session.score.copy();ComposerExpression.Span x=new ComposerExpression.Span();x.part=session.cursor.part;x.kind=kind.getText().toString().trim().toLowerCase(Locale.ROOT);x.startMeasure=Integer.parseInt(first.getText().toString().trim());x.startBeat=at.getText().toString().trim();x.endMeasure=Integer.parseInt(last.getText().toString().trim());x.endBeat=end.getText().toString().trim();x.staff=Integer.parseInt(staff.getText().toString().trim());x.voice=Integer.parseInt(voice.getText().toString().trim());x.from=quiet.getText().toString().trim();x.to=loud.getText().toString().trim();next.spans.add(x);next.validate();stage(next,session.cursor.copy(),"Proposed expression: "+ComposerExpression.describe(next,x),"expression");});
  for(ComposerExpression.Span x:session.score.spans)button("Propose removing expression "+ComposerExpression.describe(session.score,x),()->{ComposerScore next=session.score.copy();next.spans.removeIf(v->v.id.equals(x.id));stage(next,session.cursor.copy(),"Proposed removal of the selected expression.","");});button("Keep expression choices and return",this::dashboard);finish();
 }
 private void measureTools()throws Exception{
  if(!keep())return;form("measures");begin("Measure tools");app.cxText("These actions affect every part. Insert creates empty measures before the first chosen measure; the range length controls how many. Delete removes the range and its events. Copy places music in an existing empty destination and preserves the source. Crossing held notes or expressions require an explicit adjustment. Preview and review show the resulting score before Apply; Undo restores an accepted change. Use F3 to select each control and Enter to activate it.",false);
  EditText first=formField("first","First source measure",String.valueOf(session.cursor.measure),false),last=formField("last","Last source measure",String.valueOf(session.cursor.measure),false),destination=formField("destination","Destination first measure for copy","1",false);for(String action:new String[]{"Insert empty measures","Delete measures and their music","Copy measures to another place"})button("Preview "+action.toLowerCase(Locale.ROOT),()->{ComposerScore next=ComposerMeasures.apply(session.score,action,Integer.parseInt(first.getText().toString().trim()),Integer.parseInt(last.getText().toString().trim()),Integer.parseInt(destination.getText().toString().trim()));ComposerLanguage.Cursor c=session.cursor.copy();c.measure=Math.min(c.measure,next.measures);c.selected="";stage(next,c,"Proposed whole-score measure action: "+action,"measures");});button("Time signature at a measure",this::measureTime);button("Keep measure choices and return",this::dashboard);finish();
 }
 private void measureTime()throws Exception{
  if(!keep())return;
  form("measureTime");begin("Time signature at a measure");
  app.cxText("A time signature lasts until the next written change. Use Score settings for the opening time. Use F3 and Enter to preview and review a change in measure 2 or later.",false);
  EditText measure=formField("measure","Measure for the time signature",String.valueOf(Math.max(2,Math.min(session.score.measures,session.cursor.measure))),false);
  EditText meter=formField("meter","Time signature such as 2/4", "",false);
  button("Preview time signature",()->{
   ComposerScore next=session.score.copy();int number=Integer.parseInt(measure.getText().toString().trim());
   ComposerScore.require(number>=2&&number<=next.measures,"Choose an existing measure 2 or later.");
   String text=meter.getText().toString().trim();
   if(text.isEmpty())next.meters.remove(number);
   else{String[] fields=text.split("/");ComposerScore.require(fields.length==2,"Enter a time signature such as 2/4, or leave it empty to clear the change.");next.meters.put(number,new ComposerScore.Meter(Integer.parseInt(fields[0]),Integer.parseInt(fields[1])));}
   stage(next,session.cursor.copy(),"Proposed time signature change in measure "+number+".","measureTime");
  });
  button("Return to measure tools",this::measureTools);finish();
 }
 private void settings()throws Exception{
  if(!keep())return;form("settings");begin("Score settings");ComposerScore s=session.score;app.cxText("Changes are proposed for review. Reducing the measure count or changing the time signature cannot silently remove or overlap existing music.",false);
  EditText title=formField("title","Score title",s.title,false),time=formField("time","Time signature such as 4/4",s.numerator+"/"+s.denominator,false),tempo=formField("tempo","Tempo in quarter notes per minute",String.valueOf(s.tempo),false),measures=formField("measures","Number of measures 1 to 500",String.valueOf(s.measures),false),key=formField("key","Key such as C major or A minor",keyName(s),false);
  EditText pickup=formField("pickup","Pickup length in quarter notes, 0 for none",java.math.BigDecimal.valueOf(s.pickupTicks).divide(java.math.BigDecimal.valueOf(ComposerScore.QUARTER),8,java.math.RoundingMode.HALF_UP).stripTrailingZeros().toPlainString(),false);
  button("Preview score settings",()->{ComposerScore next=ComposerLanguage.local(session.score,session.cursor,"key "+key.getText().toString().trim()).score;next.title=title.getText().toString().trim();String[] meter=time.getText().toString().trim().split("/");ComposerScore.require(meter.length==2,"Enter a time signature such as 4/4.");next.numerator=Integer.parseInt(meter[0]);next.denominator=Integer.parseInt(meter[1]);next.tempo=Integer.parseInt(tempo.getText().toString().trim());next.measures=Integer.parseInt(measures.getText().toString().trim());next.pickupTicks=Math.toIntExact(ComposerScore.beatTicks(new java.math.BigDecimal(pickup.getText().toString().trim()).add(java.math.BigDecimal.ONE).toPlainString()));next.validate();stage(next,session.cursor.copy(),"Proposed score settings.","settings");});button("Return without applying settings",this::dashboard);finish();
 }
 private static String keyName(ComposerScore s){String[] minor={"A flat","E flat","B flat","F","C","G","D","A","E","B","F sharp","C sharp","G sharp","D sharp","A sharp"};return (s.mode.equals("minor")?minor[s.keyFifths+7]:ComposerScore.KEYS[s.keyFifths+7])+" "+s.mode;}
 private void parts(){if(!keep())return;begin("Parts and instruments");for(ComposerScore.Part p:session.score.parts)button(p.name+", "+p.instrument,()->part(p.id));button("Add a pitched part",()->part(""));button("Return to composer",this::dashboard);finish();}
 private void part(String id)throws Exception{
  if(!keep())return;JSONObject f=form("part");if(f.has("partId")&&!f.optString("partId").equals(id)){new AlertDialog.Builder(app).setTitle("Replace unfinished part settings?").setMessage("Another part has unfinished settings. Applied parts are kept. You can export a project copy before replacing the draft.").setPositiveButton("Replace unfinished part settings",(d,w)->run(()->{session.formDraft.remove("part");part(id);})).setNegativeButton("Keep unfinished settings",null).show();return;}f.put("partId",id);final JSONObject fields=f;ComposerScore.Part original=id.isEmpty()?new ComposerScore.Part("unused","Piano","Piano"):session.score.part(id);String[] instrument={f.optString("instrument",original.instrument)};begin(id.isEmpty()?"Add part":"Edit part");
  EditText name=formField("name","Part name",original.name,false);Button choice=app.cxButton("Instrument: "+instrument[0],()->{});boolean fretted=ComposerScore.defaultTuning(instrument[0]).length>0;
  EditText tuning=fretted?formField("tuning","Tuning with string 1 first separated by spaces",String.join(" ",original.tuning),false):null;
  EditText capo=fretted?formField("capo","Capo 0 to 12",String.valueOf(original.capo),false):null;
  CheckBox staffNotation=fretted?new CheckBox(app):null;
  if(staffNotation!=null){
   staffNotation.setText("Write as standard staff notation");
   staffNotation.setChecked(fields.optBoolean("standardStaff",original.standardStaff));
   staffNotation.setOnCheckedChangeListener((b,checked)->run(()->fields.put("standardStaff",checked)));
   app.cxAddControl(staffNotation);
  }
  choice.setOnClickListener(v->new AlertDialog.Builder(app).setTitle("Instrument").setItems(ComposerScore.INSTRUMENTS,(d,index)->run(()->{instrument[0]=ComposerScore.INSTRUMENTS[index];fields.put("instrument",instrument[0]);fields.put("tuning",String.join(" ",ComposerScore.defaultTuning(instrument[0])));fields.put("capo","0");session.discard();part(id);})).setNegativeButton("Cancel",null).show());
  if(fretted)app.cxText("Tuning and capo apply to this fretted part. Changes must agree with existing string and fret pairs.",false);
  button("Preview part settings",()->{ComposerScore next=session.score.copy();ComposerScore.Part p=id.isEmpty()?new ComposerScore.Part(ComposerScore.id("p"),name.getText().toString().trim(),instrument[0]):next.part(id);p.name=name.getText().toString().trim();p.instrument=instrument[0];p.standardStaff=staffNotation!=null&&staffNotation.isChecked();p.capo=fretted?Integer.parseInt(capo.getText().toString().trim()):0;String t=fretted?tuning.getText().toString().trim():"";p.tuning=t.isEmpty()?new String[0]:t.split("\\s+");if(id.isEmpty())next.parts.add(p);next.validate();ComposerLanguage.Cursor cursor=session.cursor.copy();cursor.part=p.id;cursor.staff=1;cursor.selected="";stage(next,cursor,id.isEmpty()?"Proposed new instrument part.":"Proposed part settings.","part");});
  if(!id.isEmpty())button("Propose removing this part and its notes",()->{ComposerScore next=session.score.copy();next.parts.remove(next.part(id));next.events.removeIf(e->e.part.equals(id));next.spans.removeIf(x->x.part.equals(id));next.validate();ComposerLanguage.Cursor cursor=session.cursor.copy();if(cursor.part.equals(id))cursor.part=next.parts.get(0).id;cursor.staff=1;cursor.selected="";stage(next,cursor,"Proposed removal of the part and all its notes. Review before Apply; Undo remains available.","part");});
  button("Return to parts without applying",this::parts);finish();
 }
 private void events(){
  if(!keep())return;begin("Applied composition events");ArrayList<ComposerScore.Event> events=session.score.ordered();eventOffset=Math.max(0,Math.min(eventOffset,Math.max(0,events.size()-1)));int end=Math.min(events.size(),eventOffset+40);app.cxText(events.size()+" applied events. Showing "+(events.isEmpty()?0:eventOffset+1)+" through "+end+".",false);
  for(int i=eventOffset;i<end;i++){ComposerScore.Event event=events.get(i);button(session.score.describe(event),()->{session.cursor.part=event.part;session.cursor.measure=event.measure;session.cursor.beat=event.beat;session.cursor.staff=event.staff;session.cursor.voice=event.voice;session.cursor.duration=event.duration;session.cursor.selected=event.id;selected();});}
  if(eventOffset>0)button("Previous event page",()->{eventOffset=Math.max(0,eventOffset-40);events();});if(end<events.size())button("Next event page",()->{eventOffset=end;events();});button("Read complete applied score",()->{begin("Complete applied composition");app.cxReadable(session.score.report());button("Return to composer",this::dashboard);finish();});button("Return to composer",this::dashboard);finish();
 }
 private void selected()throws Exception{if(!keep())return;ComposerScore.Event e=session.score.event(session.cursor.selected);begin("Selected composition event");app.cxReadable(session.score.describe(e));button("Edit this event",()->entry(true,true));if(!e.rest()&&!session.score.part(e.part).instrument.equals("Percussion"))button("Edit note ties",()->noteTies(e.id));if(ComposerScore.bowed(session.score.part(e.part))||session.score.part(e.part).instrument.equals("Harp"))button("Instrument markings",()->instrumentMarkings(e.id));button("Propose removing this event",()->{ComposerScore next=session.score.copy();next.events.remove(next.event(e.id));ComposerLanguage.Cursor cursor=session.cursor.copy();cursor.selected="";stage(next,cursor,"Proposed removal of one selected event.","");});button("Play this measure",()->app.cxPlay(ComposerMusic.audio(session.score,e.part,e.measure,e.measure,100),null));button("Return to applied events",this::events);finish();}
 private void noteTies(String id)throws Exception{
  if(!keep())return;
  ComposerScore.Event event=session.score.event(id);
  ComposerTies existing=new ComposerTies(session.score);
  begin("Edit note ties");app.cxReadable(session.score.describe(event));
  app.cxText("A tie holds a pitch through the next matching note in this staff and voice. Use F3 and Enter on the pitch and action. Review the change before accepting it.",false);
  for(int i=0;i<event.pitches.size();i++){
   final int index=i;
   ComposerScore.Pitch pitch=event.pitches.get(i);
   String label=pitch.name+(pitch.string>0?", string "+pitch.string:"");
   button((pitch.tieNext?"Remove tie forward from ":"Tie forward from ")+label,()->{
    ComposerScore next=session.score.copy();ComposerScore.Pitch changed=next.event(id).pitches.get(index);
    changed.tieNext=!changed.tieNext;
    stage(next,session.cursor.copy(),changed.tieNext?"Propose holding this pitch through the next matching note.":"Propose removing this pitch's outgoing tie.","");
   });
   if(existing.preceding(pitch)!=null)button("Remove incoming tie to "+label,()->{
    ComposerScore next=session.score.copy();ComposerScore.Pitch changed=next.event(id).pitches.get(index);
    new ComposerTies(next).preceding(changed).tieNext=false;
    stage(next,session.cursor.copy(),"Propose removing the tie from the preceding note.","");
   });
  }
  button("Return to selected event",this::selected);finish();
 }
 private void instrumentMarkings(String id)throws Exception{
  if(!keep())return;ComposerScore.Event event=session.score.event(id);ComposerScore.Part part=session.score.part(event.part);ComposerScore.require(ComposerScore.bowed(part)||part.instrument.equals("Harp"),"Choose a Violin, Viola, Cello or Harp event for these written markings.");
  JSONObject draft=form("markings");String fingerprint=session.score.describe(event);
  if(draft.has("eventId")&&(!draft.getString("eventId").equals(id)||!draft.optString("base").equals(fingerprint))){new AlertDialog.Builder(app).setTitle("Use current event for markings?").setMessage("The unfinished choices belong to another event or an earlier version of it. Keep that draft, or start new choices for the currently selected event. Applied markings are kept until you accept a new proposal.").setPositiveButton("Start new choices",(d,w)->run(()->{session.formDraft.remove("markings");instrumentMarkings(id);})).setNegativeButton("Keep unfinished choices",null).show();return;}
  draft.put("eventId",id).put("base",fingerprint);begin("Instrument markings");app.cxReadable(fingerprint);app.cxText("These are written performer instructions. They do not retune pitches, choose a playing position, check playability or change the instrument sample. Preview shows the exact changes before you accept them.",false);
  EditText words=formField("words","Written direction for this event",event.words,false);String[] bow={draft.optString("bow",event.bow)};final EditText[] fingers=new EditText[event.pitches.size()],strings=new EditText[event.pitches.size()];
  if(ComposerScore.bowed(part)){
   app.cxText("Up bow and down bow are event-wide marks. Finger and string choices belong to individual chord pitches. Finger 0 means open; 1 to 4 are fingers; blank means unspecified. Strings are numbered from highest to lowest: "+String.join(" ",ComposerScore.bowedStrings(part))+". Written direction can retain arco, pizzicato or another instruction as words.",false);
   if(!event.rest()){Button choice=app.cxButton("Bow direction: "+(bow[0].isEmpty()?"no mark":bow[0]+" bow"),()->{});choice.setOnClickListener(v->new AlertDialog.Builder(app).setTitle("Written bow direction").setItems(new String[]{"No bow mark","Up bow","Down bow"},(d,index)->run(()->{bow[0]=index==0?"":index==1?"up":"down";draft.put("bow",bow[0]);choice.setText("Bow direction: "+(bow[0].isEmpty()?"no mark":bow[0]+" bow"));session.discard();later();})).setNegativeButton("Cancel",null).show());}
   for(int i=0;i<event.pitches.size();i++){ComposerScore.Pitch pitch=event.pitches.get(i);fingers[i]=formField("finger"+i,pitch.name+" finger 0 to 4 or blank",pitch.finger<0?"":String.valueOf(pitch.finger),false);strings[i]=formField("string"+i,pitch.name+" written string 1 to 4 or blank",pitch.bowedString==0?"":String.valueOf(pitch.bowedString),false);}
  }
  final CheckBox diagram=new CheckBox(app);final int[] pedals=event.harpPedals==null?new int[7]:event.harpPedals.clone();
  if(part.instrument.equals("Harp")){
   app.cxText("For lever harp, put the intended lever-change instruction in Written direction and enter its actual sounding pitches separately. The pedal diagram below is optional pedal-harp notation. Seven pedals correspond to the note letters D C B E F G A; choose each pedal's flat, natural or sharp setting. The diagram does not change entered notes or simulate pedal movement.",false);
   diagram.setText("Write a seven-pedal harp diagram at this event");diagram.setChecked(draft.optBoolean("diagram",event.harpPedals!=null));app.cxAddChoice(diagram);
   for(int i=0;i<7;i++)pedals[i]=draft.optInt("pedal"+i,pedals[i]);
   android.view.View pedalFields=app.cxGroup("Pedal diagram settings",diagram.isChecked(),()->{for(int i=0;i<7;i++){final int at=i;Button choice=app.cxButton(ComposerScore.HARP_PEDALS[i]+" pedal: "+pedalName(pedals[i]),()->{});choice.setOnClickListener(v->new AlertDialog.Builder(app).setTitle(ComposerScore.HARP_PEDALS[at]+" pedal").setItems(new String[]{"Flat","Natural","Sharp"},(d,index)->run(()->{pedals[at]=index-1;draft.put("pedal"+at,pedals[at]);choice.setText(ComposerScore.HARP_PEDALS[at]+" pedal: "+pedalName(pedals[at]));session.discard();later();})).setNegativeButton("Cancel",null).show());}});
   diagram.setOnCheckedChangeListener((v,checked)->run(()->{draft.put("diagram",checked);session.discard();later();app.cxSetGroupVisible(pedalFields,checked);}));
   app.cxSetGroupVisible(pedalFields,diagram.isChecked());
  }
  button("Preview instrument markings",()->{if(!keep())return;ComposerScore next=session.score.copy();ComposerScore.Event changed=next.event(id);changed.words=words.getText().toString();changed.bow=bow[0];if(ComposerScore.bowed(part))for(int i=0;i<changed.pitches.size();i++){String f=fingers[i].getText().toString().trim(),s=strings[i].getText().toString().trim();changed.pitches.get(i).finger=f.isEmpty()?-1:Integer.parseInt(f);changed.pitches.get(i).bowedString=s.isEmpty()?0:Integer.parseInt(s);}if(part.instrument.equals("Harp"))changed.harpPedals=diagram.isChecked()?pedals.clone():null;next.validate();stage(next,session.cursor.copy(),"Proposed written instrument markings. Sounding pitches and durations are unchanged.","markings");});
  button("Save unfinished markings and return",this::dashboard);finish();
 }
 private static String pedalName(int value){return value<0?"flat":value>0?"sharp":"natural";}
 private void playback()throws Exception{
  if(!keep())return;form("playback");begin("Composition playback and looping");app.cxText("Hear the applied score with all parts together. Proposals and unfinished entry are not played. Repetitions 1 plays once; 0 continues until Stop. Leaving this screen or the app stops playback. Sounds approximate instruments and do not certify musical accuracy.",false);
  EditText first=formField("first","First measure","1",false),last=formField("last","Last measure",String.valueOf(session.score.measures),false),speed=formField("speed","Starting speed percent 25 to 200","100",false),repeats=formField("repeats","Repetitions 0 for until Stop","1",false),target=formField("target","Target speed percent at least starting speed","100",false),step=formField("step","Increase speed by this percent","5",false),every=formField("every","Repetitions before each speed increase","2",false),pause=formField("pause","Pause between repetitions in seconds","0",false),count=formField("count","Count-in quarter-note clicks each repetition","0",false);
  button("Play applied composition",()->{LoopSettings l=new LoopSettings();l.repetitions=Integer.parseInt(repeats.getText().toString().trim());l.startSpeed=Integer.parseInt(speed.getText().toString().trim());l.targetSpeed=Integer.parseInt(target.getText().toString().trim());l.step=Integer.parseInt(step.getText().toString().trim());l.every=Integer.parseInt(every.getText().toString().trim());l.pauseSeconds=Double.parseDouble(pause.getText().toString().trim());l.countIn=Integer.parseInt(count.getText().toString().trim());l.validate();ScoreAudio.Plan plan=ComposerMusic.audio(session.score,"",Integer.parseInt(first.getText().toString().trim()),Integer.parseInt(last.getText().toString().trim()),l.startSpeed);if(keep())app.cxPlay(plan,l);});button("Stop music",app::cxStop);button("Current playback status",()->app.cxPlaybackStatus());button("Return to composer",this::dashboard);finish();
 }
 
 private void readAddedMusic()throws Exception{if(!keep())return;begin("Added music as normal text");app.cxText("This is the music already applied to your composition. Proposed changes and unfinished entry remain separate. This selectable text refreshes when you reopen it after an applied edit. Use ordinary text-reading commands or Braille. On Compose music, press Control+H then Control+T to open Read added music as normal text.",false);app.cxReadable(session.score.report());button("Return to composer",this::dashboard);finish();}
 private void exportGuitarPro()throws Exception{if(!keep())return;if(session.hasPending()||!session.draft.isEmpty()||session.formDraft.has("entry")||session.formDraft.has("settings")||session.formDraft.has("part")||session.formDraft.has("markings")){new AlertDialog.Builder(app).setTitle("Export applied music only?").setMessage("Guitar Pro and its MusicXML master include already-applied music. Your editable project and unfinished work remain saved separately.").setPositiveButton("Export applied music",(d,w)->run(this::writeGuitarPro)).setNegativeButton("Return to finish composing",null).show();}else writeGuitarPro();}
 private void writeGuitarPro()throws Exception{ScoreFormats.Result result=ScoreFormats.convert(ComposerMusic.xml(session.score).getBytes(StandardCharsets.UTF_8),2);java.io.File folder=new java.io.File(app.getFilesDir(),"composer-score-exports/"+session.projectId);MusicXmlTools.write(new java.io.File(folder,"MusicXML master.musicxml"),result.xml);if(result.gp!=null)MusicXmlTools.write(new java.io.File(folder,"Guitar Pro copy.gp"),result.gp);MusicXmlTools.write(new java.io.File(folder,"Format report.txt"),MusicXmlTools.utf8(result.report));begin("Guitar Pro export result");app.cxReadable(result.report+"\n\nThe MusicXML master is retained on this device. Export MusicXML below to save a portable copy. The editable project and unfinished work remain separate.");if(result.gp!=null)button("Save Guitar Pro file",()->app.cxExport(result.gp,filename()+".gp","application/octet-stream"));button("Save MusicXML master",()->app.cxExport(result.xml,filename()+".musicxml","application/vnd.recordare.musicxml+xml"));button("Save Guitar Pro and MusicXML together",()->app.cxExport(ScoreFormats.bundle(result,filename()),filename()+" - scores.zip","application/zip"));button("Return to composer",this::dashboard);finish();}

 private void exportProject()throws Exception{keep();app.cxExport(session.json().toString(2).getBytes(StandardCharsets.UTF_8),filename()+".speaktab-android-score","application/json");}
 private void exportXml()throws Exception{if(!keep())return;if(session.hasPending()||!session.draft.isEmpty()||session.formDraft.has("entry")||session.formDraft.has("settings")||session.formDraft.has("part")||session.formDraft.has("markings")){new AlertDialog.Builder(app).setTitle("Export applied music only?").setMessage("Proposed changes and unfinished entry are not included in MusicXML. Save an Android composer project to keep those drafts.").setPositiveButton("Export applied MusicXML",(d,w)->run(this::writeXml)).setNegativeButton("Return to finish composing",null).show();}else writeXml();}
 private void writeXml()throws Exception{app.cxExport(ComposerMusic.xml(session.score).getBytes(StandardCharsets.UTF_8),filename()+".musicxml","application/vnd.recordare.musicxml+xml");}
 void importProject(byte[] bytes)throws Exception{if(!keep())return;ComposerSession imported=ComposerSession.read(new String(bytes,StandardCharsets.UTF_8));imported.projectId=ComposerScore.id("project");files.save(imported);session=imported;eventOffset=0;dashboard();app.cxMessage("Imported as a separate Android composer project. Existing projects and original files were kept.");}
 private void help(){
  if(!keep())return;boolean piano=session.score.part(session.cursor.part).instrument.equals("Piano");begin("How to compose");app.cxText("Learn in short steps, or choose one question about the task you are doing.",false);button("Learn by doing",app::cxLearn);button("Braille music",()->brailleMusic(-1));
  composerTopic("Different ways to write the same music", ComposerHelpText.PHRASE_ALTERNATIVES);
  composerTopic("Enter a passage in quick form","In Composer outside a text field, press Control+D for Describe music. Press Control+Enter to preview and read Review composition changes. Press Control+Enter again on Review to accept.\n\nQuick entry uses a pitch with an octave followed by its length. Use w for whole, h for half, q for quarter, e for eighth and s for sixteenth. Put r before a length for a rest. Join chord tones with plus signs and give the chord one length, as in C4+E4+G4q. A dot after the length adds a dot to the note value.\n\nIn an empty 4/4 measure, try quick m1 b1 C4q E4e re G4h. This enters C4 at beat 1, E4 at beat 2, an eighth rest at beat 2.5 and G4 at beat 3. Separate events with spaces. Give each event its length. The phrase advances from the chosen entry position when you leave out m1 and b1.\n\nIn a fretted part, try quick 1-3q 2-1e re. The first number is the string and the second is the fret. Read the preview to check the selected part, pitch, fret and rhythm.");
  composerTopic("Extended and slash chords","In Composer outside a field, press Control+D for Describe music. Press Control+Enter to preview. Read Review composition changes and press Control+Enter on Review to accept.\n\nThe local catalog has 45 guitar shapes and 26 piano chord qualities. On Guitar, try Am(add9) chord quarter or Cmaj9/E chord quarter. On Piano, try C4 maj9/E3 chord quarter. The note after the slash is the lowest pitch. Cmaj9/E chord quarter uses C4 for the root and E3 for the bass on Piano. Read the preview to check your pitches or strings and frets. Use exact pitches or string-fret pairs when you want a different voicing.");
  composerTopic("Nashville number chords","In Composer, press F3 to Nashville major tonic and Enter. Choose a major tonic with F3 and Enter, review it, then press Control+Enter on Accept these changes. The tonic is the key center called 1; it does not change the score's written key signature. Outside a text field press Control+D for Describe music. On a standard-tuned Guitar, type Nashville 6m chord quarter or Nashville 5/7 chord quarter. On Piano, specify the root octave: Nashville 6m chord octave 4 quarter. Control+Enter previews the actual pitches or guitar string-fret shape. Review, then Control+Enter on Accept these changes.\n\nNumbers 1 through 7 may have b or # before them, a quality such as m, 7 or maj7 after them, and a slash bass such as 5/7. A guitar shape must exist in the local catalog; if it does not, supply exact strings and frets. For another part, check the preview's pitches and octave. An unsupported number, missing tonic or missing octave leaves the composition unchanged. The accepted result is actual notes; MusicXML exports those notes and the original number phrase is not a separate printed chord symbol.");
  composerTopic("Adding vibrato you can hear", ComposerHelpText.VIBRATO);
  if(!piano)composerTopic("Named percussion sounds and pitched timpani", ComposerHelpText.PERCUSSION);
  composerTopic("Expressions across a passage", ComposerHelpText.EXPRESSIONS);
  composerTopic("Inserting copying and deleting measures", ComposerHelpText.MEASURE_TOOLS);
  composerTopic("Exporting a real Guitar Pro companion", ComposerHelpText.GUITAR_PRO_EXPORT);
  composerTopic("Starting positions and separate rhythms", ComposerHelpText.STAVES_AND_VOICES);
  composerTopic("Writing note lengths in different ways", ComposerHelpText.DURATIONS);
  composerTopic("Choosing exact pitches or a named chord",piano?"Control+D in Composer outside fields opens Describe music; Control+Enter previews. Review then Control+Enter accepts. Fields and other buttons use F3 and Enter. For an exact piano voicing, use C4 plus E4 plus G4 half note, C4 + E4 + G4 half note, or C4 together E4 together G4 half note. On Android the word chord also groups supplied tones, as in chord C4 E4 G4 half. All listed tones share the event duration. To choose an inversion, list its actual pitches, for example E4 plus G4 plus C5 quarter.\n\nFor a root-position piano chord, supply the root octave and quality: C4 major chord quarter, C4 minor chord quarter, or F3 major seventh chord half. The app constructs the written chord above that root. Include the octave to choose the chord’s register.\n\nThe complete piano quality list is major, minor, diminished, augmented, sus2, sus4, 7, major seventh, minor seventh, diminished seventh, half diminished, 6, minor sixth, add9, minor add9, add11, 9, major ninth, minor ninth, 11, 13, 7b5, 7#5, 7b9, 7#9 and 7#11. Accepted short alternatives include maj, min or m, dim, aug, maj7 or major7, min7 or m7 or minor7, dim7, m7b5, dominant seventh or dominant7, sixth, m6, suspended second, suspended fourth, maj9, m9 and m(add9). Try C4 maj7 chord quarter. For a specific spacing or a different voicing, list the pitches explicitly.":"Control+D in Composer outside fields opens Describe music; Control+Enter previews. Review then Control+Enter accepts. Fields and other buttons use F3 and Enter. For an exact piano voicing, use C4 plus E4 plus G4 half note, C4 + E4 + G4 half note, or C4 together E4 together G4 half note. On Android the word chord also groups supplied tones, as in chord C4 E4 G4 half. All listed tones share the event duration. To choose an inversion, list its actual pitches, for example E4 plus G4 plus C5 quarter.\n\nFor piano chords, supply the root with its octave, the quality and the length. Try C4 major chord quarter, C4 minor chord quarter or F3 major seventh chord half. A named extension or slash bass can use octave 4 for a root without an octave. For a basic chord like C major, give the root octave.\n\nThe complete piano quality list is major, minor, diminished, augmented, sus2, sus4, 7, major seventh, minor seventh, diminished seventh, half diminished, 6, minor sixth, add9, minor add9, add11, 9, major ninth, minor ninth, 11, 13, 7b5, 7#5, 7b9, 7#9 and 7#11. Accepted short alternatives include maj, min or m, dim, aug, maj7 or major7, min7 or m7 or minor7, dim7, m7b5, dominant seventh or dominant7, sixth, m6, suspended second, suspended fourth, maj9, m9 and m(add9). Try C4 maj7 chord quarter. For a specific spacing or a different voicing, list the pitches explicitly.\n\nOn a standard-tuned six-string Guitar part, G chord for 1.5 beats and C chord half note choose a documented shape from the local catalog below. These words work without ChatGPT. A Chord symbol field is different: it labels harmony on an existing event and does not itself add notes.\n\nNamed guitar shapes require tuning E4 B3 G3 D3 A2 E2, string 1 first. With a capo say chord shape explicitly, for example G chord shape quarter, to request that physical shape relative to the capo. Its sounding key is then higher. With another tuning, or for a different voicing, supply exact string-fret pairs.\n\nComplete named guitar shape catalog\n\nG chord: 6-3, 5-2, 4-0, 3-0, 2-3, 1-3.\n\nC chord: 5-3, 4-2, 3-0, 2-1, 1-0.\n\nD chord: 4-0, 3-2, 2-3, 1-2.\n\nA chord: 5-0, 4-2, 3-2, 2-2, 1-0.\n\nE chord: 6-0, 5-2, 4-2, 3-1, 2-0, 1-0.\n\nAm chord: 5-0, 4-2, 3-2, 2-1, 1-0.\n\nDm chord: 4-0, 3-2, 2-3, 1-1.\n\nEm chord: 6-0, 5-2, 4-2, 3-0, 2-0, 1-0.\n\nF chord: 6-1, 5-3, 4-3, 3-2, 2-1, 1-1.\n\nBm chord: 5-2, 4-4, 3-4, 2-3, 1-2.\n\nG7 chord: 6-3, 5-2, 4-0, 3-0, 2-0, 1-1.\n\nC7 chord: 5-3, 4-2, 3-3, 2-1, 1-0.\n\nD7 chord: 4-0, 3-2, 2-1, 1-2.\n\nA7 chord: 5-0, 4-2, 3-0, 2-2, 1-0.\n\nE7 chord: 6-0, 5-2, 4-0, 3-1, 2-0, 1-0.\n\nB7 chord: 5-2, 4-1, 3-2, 2-0, 1-2.\n\nCmaj7 chord: 5-3, 4-2, 3-0, 2-0, 1-0.\n\nAm7 chord: 5-0, 4-2, 3-0, 2-1, 1-0.\n\nEm7 chord: 6-0, 5-2, 4-2, 3-0, 2-3, 1-0.\n\nDsus2 chord: 4-0, 3-2, 2-3, 1-0.\n\nDsus4 chord: 4-0, 3-2, 2-3, 1-3.\n\nAsus2 chord: 5-0, 4-2, 3-2, 2-0, 1-0.\n\nAsus4 chord: 5-0, 4-2, 3-2, 2-3, 1-0.\n\nCadd9 chord: 5-3, 4-2, 3-0, 2-3, 1-3.\n\nGadd9 chord: 6-3, 5-2, 4-0, 3-2, 2-0, 1-3.\n\nDadd9 chord: 5-5, 4-4, 3-2, 2-3, 1-0.\n\nAadd9 chord: 5-0, 4-2, 3-4, 2-2, 1-0.\n\nEadd9 chord: 6-0, 5-2, 4-4, 3-1, 2-0, 1-0.\n\nAm(add9) chord: 5-0, 4-2, 3-4, 2-1, 1-0.\n\nDm(add9) chord: 5-5, 4-3, 3-2, 2-5, 1-5.\n\nEm(add9) chord: 6-0, 5-2, 4-4, 3-0, 2-0, 1-0.\n\nCmaj9 chord: 5-3, 4-2, 3-4, 2-3, 1-3.\n\nCmaj9/E chord: 6-0, 5-3, 4-5, 3-4, 2-3, 1-0.\n\nEm9 chord: 6-0, 5-2, 4-0, 3-0, 2-0, 1-2.\n\nD9 chord: 5-5, 4-4, 3-5, 2-5, 1-5.\n\nGmaj7 chord: 6-3, 5-2, 4-0, 3-0, 2-0, 1-2.\n\nDmaj7 chord: 4-0, 3-2, 2-2, 1-2.\n\nDm7 chord: 4-0, 3-2, 2-1, 1-1.\n\nAmaj7 chord: 5-0, 4-2, 3-1, 2-2, 1-0.\n\nEmaj7 chord: 6-0, 5-2, 4-1, 3-1, 2-0, 1-0.\n\nC/E chord: 6-0, 5-3, 4-2, 3-0, 2-1, 1-0.\n\nG/B chord: 5-2, 4-0, 3-0, 2-0, 1-3.\n\nD/F# chord: 6-2, 4-0, 3-2, 2-3, 1-2.\n\nFmaj7 chord: 4-3, 3-2, 2-1, 1-0.\n\nE7#9 chord: 6-0, 5-7, 4-6, 3-7, 2-8.\n\nEach pair means string number followed by fret. The highest guitar string is 1, the lowest is 6, and fret 0 is open. A shape such as G uses six supplied pairs. Omitted strings are not played. Bass and ukulele have their own four-string tuning; named six-string guitar shapes are not substituted onto them.");
  if(!piano)composerTopic("Natural and artificial harmonics", ComposerHelpText.HARMONICS);
  if(!piano)composerTopic("Hammer ons pull offs and slides", ComposerHelpText.GUITAR_CONNECTIONS);
  composerTopic("Dynamics and articulation on every pitched part", ComposerHelpText.DYNAMICS);
  if(!piano)composerTopic("A vocal line with lyrics and changing dynamics", ComposerHelpText.VOCAL_LYRICS);
  composerTopic("Read and answer composition questions", ComposerHelpText.FOLLOW_UP_QUESTIONS);
  if(!piano)composerTopic("String pairs repeated chords and strums", ComposerHelpText.STRUMS);
  if(!piano)composerTopic("Worked examples for the other instruments", ComposerHelpText.INSTRUMENT_EXAMPLES);
  composerTopic("Enter a note chord or rest","The entry form is useful when you know the notes and want to set their position exactly. In Composer, press Control+E outside a field for Enter notes, chords or rests. In the example project, enter C4 + E4 + G4 in the notes field, 3 in Measure, 1 in Beat and half in Duration. Move between the fields with F3. The plus signs put these pitches in one chord.\n\nExpand More note options with F3 and Enter. For this chord, check that the Staff and Voice fields both contain 1. If either number differs, enter 1. A lyric belongs to its pitched note or chord. A written direction such as “gently” supplies words for the performer. Dynamic marking, Articulation and Vibrato have their own fields when you want the corresponding musical marking. For vibrato, enter slight or wide, or leave the field blank. In a typed phrase you can enter “C4 half slight vibrato”.\n\nUse F3 to reach Preview this entry and press Enter, or press Control+H then Control+U from outside a text field. Check the three pitches, the half-note duration and measure 3, beat 1. Press Control+Enter in Review to accept the chord and return to Composer. Press Control+E to enter the rest. Type rest in Notes or rest, 3 in Measure, 3 in Beat and half in Duration. Preview this entry and accept it with Control+Enter. Back in Composer, press Control+H then Control+T to read the result. Measure 3 should contain the chord on beat 1 and a half rest on beat 3.\n\nAn existing draft reopens when you return to its form. To put it aside, choose the form’s save-and-return control with F3 and Enter. To replace it, press Control+H then Control+F in Composer for Start a fresh music entry and read the confirmation. Save or export the project first if you want to retain that draft as well.");
  composerTopic("What do part staff and voice mean?","A part belongs to an instrument. Choose current part directs your next entry. Piano and Harp each have two staves; use Staff 1 for upper and Staff 2 for lower. Other parts use one staff. Voice 1 is ordinary entry. Use another voice only for independent overlapping rhythms on the same staff. Voice numbers do not choose a singer or sound.");
  composerTopic("Describe a musical phrase","Choose Describe music (Control+D in Composer outside text fields). A local example is measure 1 beat 1 C4 quarter then D4 quarter then rest half. Choose Preview musical instructions (Control+Enter in Describe music) to check supported phrases on the device. For broader wording, Interpret with the selected ChatGPT connection is an optional online request. Neither route applies music until you accept a reviewed proposal.");
  composerTopic("Preview accept cancel or Undo?","Preview prepares a proposed change. An accepted change belongs to the score. On the entry form, Control+H then Control+U previews. In Describe music, press Control+Enter to preview a phrase. Review the part, pitches, rhythm and location, then press Control+Enter in Review composition changes to accept. Control+H then Control+J cancels the proposal and keeps your entry. In Composer outside a field, Control+Z undoes an accepted change and Control+Y redoes it. Inside a text field, Undo applies to the text.");
  if(!piano)composerTopic("Add written instrument markings","Violin, Viola and Cello use sounding pitches. To add a bow direction after accepting a note or chord, select the event under Read or edit applied events (Control+H then Control+V), then press Control+H then Control+G for Instrument markings. Choose No bow mark, Up bow or Down bow for the whole event. Each pitch can also carry a finger from 0 to 4 and a written string from 1 to 4. Finger 0 means an open string. Leave a blank for an unspecified choice.\n\nString 1 is the highest. The violin strings are E, A, D, G, and viola and cello use A, D, G, C in their respective octaves. Check that a chosen pitch can be produced by the string and finger you entered. A word such as arco or pizzicato belongs in Written direction. Choose Preview instrument markings with F3 and Enter, read the event and accept. Save unfinished markings and return keeps a draft for Resume unfinished instrument markings. Discard unfinished marking choices lets you remove that draft.\n\nFor a harp lever change, first enter and accept the notes. Open Read or edit applied events with Control+H then Control+V, select the Harp event, and press Control+H then Control+G for Instrument markings. Put the lever instruction in Written direction and leave the seven-pedal diagram unchecked. Give the notes their intended sounding pitches separately.\n\nFor a pedal harp, select Write a seven-pedal harp diagram at this event. Review all seven settings in order, D, C, B for the left foot and E, F, G, A for the right. For example, use Natural for six pedals and Sharp for F when that is the intended setting. Choose Preview instrument markings and accept the reviewed change. Clearing the diagram checkbox and applying the change removes it. The diagram records a written setting and does not change the sounding pitches you entered.");
  composerTopic("Save export or reopen a composition","Save project on this device keeps editable music and unfinished entry. Composer projects reopens it. To back up the project, choose Export Android composer project with F3 and Enter. Reopen the exported file with Control+O. SpeakTab keeps a separate editable copy in Composer projects. Export applied music as MusicXML shares applied notation with music software; drafts are not included. Export applied music as readable text makes a report. Keep the Android project when you want to continue editing later.");
  button("Return to composer",this::dashboard);finish();
 }
 private void composerTopic(String title,String answer){button(title,()->{if(!keep())return;begin("Composer quick help");app.cxText(title,true);app.cxReadable(answer);button("More composition help",this::help);button("Return to composer",this::dashboard);finish();});}
 void back(){if(!keep())return;cancel(true);if(view.equals("Composer projects"))app.cxReturn();else if(view.equals("Compose music"))projects();else dashboard();}
 void execute(String command){run(()->{if(session==null&&!command.equals("new")&&!command.equals("open")){app.cxMessage("Create or open a composition first.");return;}switch(command){case "save":if(keep())app.cxMessage("Composition and unfinished entry saved.");break;case "local":local();break;case "apply":apply();break;case "review":review();break;case "entry":entry(false,false);break;case "describe":describe();break;case "undo":undo();break;case "redo":redo();break;case "play":playback();break;case "stop":app.cxStop();break;case "open":app.pickImport();break;case "new":newProject();break;default:break;}});}
 String view(){return view;}
}
