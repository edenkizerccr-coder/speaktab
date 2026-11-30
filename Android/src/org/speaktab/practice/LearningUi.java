package org.speaktab.practice;

import android.app.AlertDialog;
import android.content.SharedPreferences;
import android.widget.Button;
import android.widget.TextView;

/** Small native lesson controls remain beside the real task controls. No automatic edits or audio. */
final class LearningUi {
 private final MainActivity app;private final SharedPreferences saved;private String active;
 private boolean addingPanel,focusNextStep;
 private TextView stepHeading,stepInstructions;
 private Button stepCheck;
 LearningUi(MainActivity app){this.app=app;saved=app.getSharedPreferences("guided-lessons",0);active=saved.getString("active","");if(GuidedLessons.find(active)==null)active="";}
 private void run(ComposerUi.Task task){try{task.run();}catch(Exception e){app.cxError("The lesson could not continue. Your existing work was kept. "+e.getMessage());}}
 private GuidedLessons.Lesson lesson(){return GuidedLessons.find(active);}
 private int position(GuidedLessons.Lesson lesson){return Math.max(0,Math.min(lesson.steps.size()-1,saved.getInt(lesson.id+".step",0)));}
 private String work(GuidedLessons.Lesson lesson){return saved.getString(lesson.id+".work","");}
 boolean hasResume(){return lesson()!=null;}
 String resumeLabel(){GuidedLessons.Lesson l=lesson();return l==null?"Learn by doing":"Resume lesson: "+l.title;}
 void hub(){
  if(!app.lxKeep())return;app.lxScreen("Learn by doing");app.cxText("Learn SpeakTab by doing",true);
  app.cxText("Choose a lesson with F3 and Enter. Each uses its own practice copy. On a lesson step, Control+H then Control+O opens its task, Control+H then Control+C checks or continues, and Control+H then Control+Q pauses. Release the first chord before pressing the second.",false);
  if(lesson()!=null)app.cxButton(resumeLabel(),()->run(this::resume));
  app.cxButton("Braille music course",()->run(app::cxBrailleCourse));
  for(GuidedLessons.Lesson l:GuidedLessons.ALL){String suffix=saved.getBoolean(l.id+".complete",false)?" — completed":saved.contains(l.id+".work")?" — continue":"";app.cxButton(l.title+suffix,()->choose(l));}
  app.cxButton("Piano wording lengths and separate rhythms",()->topic("Piano wording lengths and separate rhythms",ComposerHelpText.PHRASE_ALTERNATIVES + "\n\n" + ComposerHelpText.DURATIONS + "\n\n" + ComposerHelpText.STAVES_AND_VOICES));
  app.cxButton("Guitar strums harmonics hammer ons pull offs and slides",()->topic("Guitar strums harmonics hammer ons pull offs and slides",ComposerHelpText.STRUMS + "\n\n" + ComposerHelpText.HARMONICS + "\n\n" + ComposerHelpText.GUITAR_CONNECTIONS));
  app.cxButton("Dynamics directions vocal lyrics and other instruments",()->topic("Dynamics directions vocal lyrics and other instruments",ComposerHelpText.DYNAMICS + "\n\n" + ComposerHelpText.VOCAL_LYRICS + "\n\n" + ComposerHelpText.INSTRUMENT_EXAMPLES));
  app.cxButton("Read and answer composition questions",()->topic("Read and answer composition questions",ComposerHelpText.FOLLOW_UP_QUESTIONS));
  app.cxButton("Repairing a PDF or a damaged MusicXML score",()->topic("Repairing a PDF or a damaged MusicXML score","From Library or Reading, press Control+H then Control+I for PDF and score repair. Activate the button named Choose a PDF or MusicXML to repair with F3 and Enter and select a file up to 8 MB. You can also press Control+O and choose a PDF to open it in repair. Choosing the file keeps a local copy. It is sent when you start a connected request. If your source is a photograph, make it into a PDF or attach it on the website using the route described below.\n\nIn What ChatGPT should recover or repair, describe the music you need, including important parts or an unclear passage. Choose Repaired score format with F3 and Enter. Automatic normally keeps MusicXML for written notation. Choose Guitar Pro plus MusicXML if you also need a guitar companion, or Text for chord or lyric charts when the source really is a chart. A text tab alone cannot preserve every pitch and duration on a printed staff.\n\nChoose Connection and repair model with F3 and Enter. Select the plan or API connection and the intended model, then Return to PDF repair. Choose Start or continue ChatGPT repair to send the source. A PDF is processed one original page at a time and can take several minutes per page. Progress tells you which work has been received.\n\nUse Inspect an individual saved passage for a single original page, even before the entire score is ready. Read the coverage report as well as the music. Open recovered score in reader opens the assembled result, where you can choose a part. If more recent passages have arrived, use Rebuild saved reading locally to assemble them without another AI request. If the Previous assembled result dialog offers Rebuild first, use it to include new passages, or select Open previous result to read the older assembly. A provisional measure or missing page still needs checking against the original.\n\nFor a question, choose Read repair conversation or send a concern. Type the page, part, measure and detail in Message to ChatGPT repair and activate Send repair message with F3 and Enter. Enter in the text field starts a new line. A discussion reply leaves the score as it was. Refresh repair conversation reloads the saved discussion. To ask for an actual correction, describe the problem and choose Repair score using this conversation. The request includes the original and current draft.\n\nYou can use Return to score, keep repair available or Main library, keep repair available while a request runs. Cancel repair and retain received work or Cancel current repair request stops the outstanding request. Received pages and the saved conversation remain. In the repair hub, choose Open saved repair progress, select the original and use Start or continue ChatGPT repair. It resumes the saved work and skips completed pages. Choosing Return to current repair also brings you back if it is already open."));
  app.cxButton("Finding a particular kind of marking",()->topic("Finding a particular kind of marking","Control+Z then Control+L reads Supplied lyrics at this beat. If a Guitar Pro file splits one word over several notes, Full explanation may suggest a “Likely English word”. The syllables in the reading remain as supplied. If there is no lyric at your beat, try the following beat or choose the vocal part from the original score.\n\nPress Control+Z then Control+N to go to the next different chord name and Control+Z then Control+P for the previous one. Repeated copies of the same chord label are skipped. A score with several simultaneous notes may describe a chord without giving it a name. In that case, use the beat commands to read its pitches.\n\nPress Control+Z then Control+M for the next marking and Control+Z then Control+J for the previous one. For dynamics alone, Control+Z then Control+D searches forward and Control+Z then Control+F searches back. Control+Z then Control+S opens Find musical markings. Choose the direction and category, such as Bends, Slides, Trills, Vibrato, Palm mute, Let ring or All markings, with F3 and Enter. Searches operate in the selected part. If there is no match, your position stays put.\n\nPiano and forte mean soft and loud. A crescendo grows louder and a decrescendo grows softer. For a Guitar Pro part, listen for the opening dynamic and later changes. A bend may have a specified distance such as a whole step (two semitones) and a release back to the original pitch. A slide or trill may identify a second fret. When vibrato or palm muting runs through several notes, the reading identifies its beginning and end. For individual marks, including let ring, use Full explanation of this beat."));
  app.cxButton("Adding vibrato you can hear",()->topic("Adding vibrato you can hear",ComposerHelpText.VIBRATO));
  app.cxButton("Named percussion sounds and pitched timpani",()->topic("Named percussion sounds and pitched timpani",ComposerHelpText.PERCUSSION));
  app.cxButton("Expressions across a passage",()->topic("Expressions across a passage",ComposerHelpText.EXPRESSIONS));
  app.cxButton("Inserting copying and deleting measures",()->topic("Inserting copying and deleting measures",ComposerHelpText.MEASURE_TOOLS));
  app.cxButton("Exporting a real Guitar Pro companion",()->topic("Exporting a real Guitar Pro companion",ComposerHelpText.GUITAR_PRO_EXPORT));
  app.cxButton("MusicXML import and reading exchange",()->topic("MusicXML import and reading exchange","Press Control+O in Library, Reading, Composer projects or Compose music. Choose a MusicXML, compressed MXL, Guitar Pro or saved text reading in the Android file chooser. Choose a part with F3 and Enter if asked. Piano and other non-fretted parts open on the music. Supplied guitar tuning appears at the first beat. Control+T opens Reading information. Control+R returns to the same beat. Control+J and Control+L move by beat. Control+P and Control+M move by measure. For a readable copy, use Control+H then Control+E for Export readable reading. Choose Export original file to keep the playable source. From Composer, Control+S saves the editable project. Use F3 and Enter for Export Android composer project, Export applied music as MusicXML, Export applied music as Guitar Pro or Export applied music as readable text. Each export opens an Android save chooser or a format choice. To check playback and markings, reopen the MusicXML with Control+O. Delete exported copies through your Android file manager."));
  app.cxButton("Try short spoken commands",()->topic("Try short spoken commands","With a reading open, press Control+V and allow microphone access if Android asks. Wait for the ready message, say “SpeakTab start,” then say “next measure”. Read the new location. Try “go to measure four beat three”. For a fractional beat say each digit after “point,” as in “go to measure four beat three point two five”. Use the Control+G box for printed measure labels that are hard to say.\n\n“Play music” begins playback. “Stop music” stops it. “SpeakTab stop” pauses command handling while the microphone waits for “SpeakTab start”. To turn the microphone off, say “SpeakTab stop listening” or press Control+V. Leaving Reading, switching apps or opening keyboard help also stops listening. Appendix B, Spoken commands, gives the accepted phrases for movement, looping, reading and bookmarks.\n\nFor microphone choices, expand Voice and optional AI help with F3 and Enter, then choose Voice commands and Microphone. Built-in requires a confirmed built-in microphone. Automatic lets Android choose an input, including a headset. After changing it, use Start listening and return to reading. If a command is misheard, check Voice listening status in the same Reading group. Try the named button or shortcut to confirm the intended destination."));
  app.cxButton("Opening your own music",()->topic("Open your own music","Press Control+O to open a file from Library, Reading or Composer. Choose the file in Android’s file chooser. SpeakTab recognises supported Guitar Pro and MusicXML scores, saved readings, plain text and Markdown. A PDF opens in score repair. An exported Android composition opens in Composer. Music readings and PDFs can be up to 8 MB.\n\nIf SpeakTab finds several parts with readable music, choose the instrument or singer you need. On BrailleSense, move through the names with F3 and press Enter on your choice. Reading gives the title, instrument, measure and beat, followed by the music. If you expected a guitar and hear vocal pitches or lyrics, reopen the original with Control+O and choose the guitar part.\n\nA text reading with recognised measure and beat labels can have several positions. If it has no such labels, SpeakTab presents the entire text as one passage. A line of guitar tab or a chord name in a chart can still be read there. To play the music or practise it by measured beats, use the original Guitar Pro or MusicXML file when you have it."));
  app.cxButton("Return to reading or library",app::cxReturn);app.cxFinish();
 }
 private void topic(String title,String text){app.lxScreen("Learning help");app.cxText(title,true);app.cxReadable(text+"\n\nControl+H then Control+R returns to lessons. Control+H twice lists available buttons. F3 and Enter activate named controls.");app.cxButton("Return to lessons",this::hub);app.cxButton("Return to reading or library",app::cxReturn);app.cxFinish();}
 private void choose(GuidedLessons.Lesson l){
  if(saved.contains(l.id+".work"))new AlertDialog.Builder(app).setTitle(l.title).setMessage(saved.getBoolean(l.id+".complete",false)?"This lesson is complete. You can revisit its practice copy or start a fresh copy. Existing practice work is kept.":"Continue where you left off, or start with a fresh practice copy. Existing practice work is kept.")
   .setPositiveButton("Continue lesson",(d,w)->run(()->{if(!saved.edit().putString("active",l.id).commit())throw new java.io.IOException("Lesson progress could not be saved. Try again.");active=l.id;resume();}))
   .setNeutralButton("Start a fresh practice copy",(d,w)->start(l)).setNegativeButton("Cancel",null).show();
  else start(l);
 }
 private void start(GuidedLessons.Lesson l){app.lxBeforeLesson(()->run(()->{
  String id=l.kind.equals("reader")?app.lxCreateReading(l.title):app.lxCreateComposition(l.title,l.instrument);
  if(!saved.edit().putString(l.id+".work",id).putInt(l.id+".step",0).putInt(l.id+".events",0).putBoolean(l.id+".complete",false).putString("active",l.id).commit())throw new java.io.IOException("Lesson progress could not be saved. The new practice copy is still available.");
  active=l.id;resume();
 }));}
 void resume()throws Exception{GuidedLessons.Lesson l=lesson();if(l==null){hub();return;}app.lxBeforeLesson(()->run(()->{app.lxOpenWork(l.kind,work(l));focusNextStep=true;openStep();}));}
 private void openStep()throws Exception{GuidedLessons.Lesson l=lesson();if(l==null)return;app.lxLessonAction(l.steps.get(position(l)).action);}
 boolean keepLessonFocus(){GuidedLessons.Lesson l=lesson();return l!=null&&app.lxShowingWork(l.kind,work(l));}
 void panel(){
  GuidedLessons.Lesson l=lesson();if(l==null||addingPanel||!app.lxShowingWork(l.kind,work(l)))return;
  addingPanel=true;try{
   GuidedLessons.Step step=l.steps.get(position(l));
   stepHeading=app.cxText("",true);
   stepInstructions=app.cxReadable("");
   stepCheck=app.cxButton("Check this step and continue",()->run(this::next));
   refreshPanel();
   app.cxButton("Open this step's task",()->run(this::openStep));
   if(l.id.equals("phrase")&&step.action.equals("description"))app.cxButton("Put lesson example in description",()->run(()->app.lxPutDescription(GuidedLessons.PHRASE)));
   app.cxButton("Pause lesson",this::pause);
    app.cxText(l.kind.equals("reader")?"To delete this practice copy, return to Reading, then use F3 and Enter to expand Music details and files and choose Remove this saved reading.":"To delete this practice project, use F3 and Enter to open Composer projects and choose Delete composition followed by this project's title.",false);
  }finally{addingPanel=false;}
 }
 void refreshPanel(){
  GuidedLessons.Lesson l=lesson();
  if(l==null||stepHeading==null||!stepHeading.isAttachedToWindow()&&!addingPanel)return;
  int at=position(l);GuidedLessons.Step step=l.steps.get(at);
  stepHeading.setText("Lesson step "+(at+1)+" of "+l.steps.size()+": "+step.title);
  stepInstructions.setText(step.instruction+"\nExpected result. "+step.expected+"\nOutside fields, Control+H then Control+C checks or continues.");
  stepCheck.setText(at+1==l.steps.size()?"Check and finish lesson":step.check.equals("ack")?"Continue lesson":"Check this step and continue");
  if(focusNextStep){focusNextStep=false;app.cxFocus(stepInstructions);}
 }
 private void next()throws Exception{
  GuidedLessons.Lesson l=lesson();if(l==null)return;if(!app.lxKeep())return;int at=position(l);GuidedLessons.Step step=l.steps.get(at);
  GuidedLessons.Observation observation=app.lxObserve(l.kind,work(l));observation.events=saved.getInt(l.id+".events",0);
  if(!GuidedLessons.ready(step,observation)){app.cxMessage("This step is not complete yet. "+step.expected+" Press Control+H then Control+O to open the task. Your practice work is kept.");return;}
  if(at+1==l.steps.size()){
   if(!saved.edit().putBoolean(l.id+".complete",true).putString("active","").commit())throw new java.io.IOException("Lesson completion could not be saved. Try again.");active="";
   app.lxScreen("Lesson complete");app.cxText("Lesson complete",true);app.cxReadable(l.title+" is complete. Your original practice copy is saved on this device. You can revisit it or choose another lesson.");app.cxButton("Choose another lesson",this::hub);app.cxButton("Return to your practice work",()->run(()->app.lxOpenWork(l.kind,work(l))));app.cxButton("Return to library",app::lxLibrary);app.cxFinish();
  }else{
   if(!saved.edit().putInt(l.id+".step",at+1).putInt(l.id+".events",0).commit())throw new java.io.IOException("The next step could not be saved. Try again.");
   focusNextStep=true;openStep();
  }
 }
 private void pause(){if(lesson()==null||!app.lxKeep())return;String previous=active;if(!saved.edit().putString("active","").commit()){app.cxError("Lesson progress could not be saved. Try again.");return;}active="";app.lxRefresh();app.cxMessage("Lesson paused. Choose Learn by doing to continue "+GuidedLessons.find(previous).title+" later.");}
 void workRemoved(String id){
  for(GuidedLessons.Lesson l:GuidedLessons.ALL){
   if(!work(l).equals(id))continue;
   SharedPreferences.Editor editor=saved.edit().remove(l.id+".work").remove(l.id+".step").remove(l.id+".events").remove(l.id+".complete");
   if(l.id.equals(active)){active="";editor.remove("active");}
   editor.apply();
   return;
  }
 }
 void record(int event){GuidedLessons.Lesson l=lesson();if(l!=null&&app.lxShowingWork(l.kind,work(l)))saved.edit().putInt(l.id+".events",saved.getInt(l.id+".events",0)|event).apply();}
}
