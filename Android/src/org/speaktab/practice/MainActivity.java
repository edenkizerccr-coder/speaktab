package org.speaktab.practice;

import android.app.*;
import android.os.*;
import android.content.*;
import android.content.pm.ShortcutInfo;
import android.content.pm.ShortcutManager;
import android.graphics.drawable.Icon;
import android.database.Cursor;
import android.net.Uri;
import android.net.ConnectivityManager;
import android.net.NetworkCapabilities;
import android.provider.OpenableColumns;
import android.text.InputType;
import android.util.AtomicFile;
import android.view.*;
import android.view.accessibility.*;
import android.widget.*;
import java.io.*;
import java.nio.charset.StandardCharsets;
import java.util.*;
import java.util.concurrent.*;

/** Native widgets only: all reader content is exposed as Android text. */
public final class MainActivity extends Activity {
 private static final int IMPORT=10, EXPORT=11, COMPOSER_IMPORT=12, REPAIR_SOURCE=13, REPAIR_RETURNED=14, IMPORT_WINDOWS_PRACTICE=15, BRAILLE_SCORE=16;
 private final ExecutorService worker=Executors.newSingleThreadExecutor();
 private LinearLayout column;private TextView status,body,location;private Button saveButton;
 private Reading reading;private volatile Reading temporaryReading;private volatile byte[] temporarySource;private String page="home";private boolean busy;
 private boolean readingBraille;
 private int brailleRequest,shownBrailleMeasure=-1;
 private Reading brailleSource;
 private List<String> brailleMeasures;
 private Button brailleViewButton;
 private CheckBox followPlaybackControl;
 private LinearLayout braillePanel;
 private LinearLayout brailleMeasureControls;
 private TextView brailleMeasure;
 private Button previousReadingMeasure,nextReadingMeasure;
 private final ArrayList<View> focusOrder=new ArrayList<>();
 private List<GuideChapter> guideChapters;
 private int guideIndex;
 private final ArrayList<Reading> library=new ArrayList<>();
 private EditText editingNote;private Reading.Position editingPosition;
 private boolean generalEditor;
 private final DeviceOnline deviceOnline=new DeviceOnline(this);
 private final OpenAIClient online=new OpenAIClient(deviceOnline::open);
 private boolean requesting;
 private final ExecutorService presentationWorker=Executors.newSingleThreadExecutor();
 private final HashSet<String> presentationsPending=new HashSet<>();
 private final ChatGPTAuth chatGPTAuth=new ChatGPTAuth(deviceOnline::open);
 private final ChatGPTClient chatGPT=new ChatGPTClient(deviceOnline::open);
 private static SignInSession retainedSignIn;
 private static final QuestionConversation conversation=new QuestionConversation();
 private static String retainedQuestionDraft="";
 private static Reading signInTemporaryReading;private static byte[] signInTemporarySource;
 private SignInSession signIn;private static long handledSignIn;
 private final Handler signInHandler=new Handler(Looper.getMainLooper());private TextView signInStatus;
 private final Runnable signInPoll=()->refreshSignIn(false);
 private String connectionNotice="";
 private String questionDraft="";private EditText questionEditor;
 private String lastQuestion="",lastAnswer="";private Reading answerReading;private int answerPosition;
 private final HashSet<Integer> consumedShortcutKeys=new HashSet<>();
 private final ShortcutPresses shortcutPresses=new ShortcutPresses();
 private final GuitarCommands guitarCommands=new GuitarCommands();
 private final LessonKeys lessonKeys=new LessonKeys();
 private final ArrayList<Character> helpLessonKeys=new ArrayList<>();
 private boolean helpOpen,checkingConnection,screenHelpAdded;private ScrollView currentContent;private View helpReturnFocus;private long focusTransition;
 private String helpOrigin="",helpComposerView="",helpSaveLabel="";private boolean helpCanReturn,helpAll,helpDots,helpTyping;
 private String questionError="";
 private String deviceShortcutStatus="Not checked yet.";
 private GoTrace goTrace;
 private AlertDialog goToDialog;
 private boolean focusAfterResume;
 private long readingRefreshVersion;
 private ComposerUi composer;private VoiceUi voice;private LearningUi learning;private RepairUi repair;private boolean repairConnection;
 private final HashMap<String,Boolean> sectionChoices=new HashMap<>();private Runnable microphonePermission;private boolean microphonePermissionPending;private long composerRequest;
 private PracticeAudio music;private boolean audioPreparing;private long audioRequest;
 private final ExecutorService audioWorker=Executors.newSingleThreadExecutor();
 private static final class GoTrace {
  private final long start=SystemClock.uptimeMillis();private final ArrayDeque<String> events=new ArrayDeque<>();
  EditText destination;int enterCallbacks,enterSubmits,goClicks;boolean enterObserved;String outcome="No Go attempt yet.";
  void record(String event){if(event.contains("KEYCODE_ENTER")||event.contains("KEYCODE_NUMPAD_ENTER")||event.startsWith("Destination: editor action "))enterObserved=true;if(events.size()==48)events.removeFirst();events.addLast((SystemClock.uptimeMillis()-start)+" ms: "+event);}
  void enter(String source){enterCallbacks++;record("Enter reached SpeakTab through "+source);}
  void click(){goClicks++;record("Go button activated");}
  private static String value(EditText field){
   if(field==null)return "not created";CharSequence raw=field.getText();if(raw.length()==0)return "empty";
   StringBuilder shown=new StringBuilder();int count=0;
   for(int at=0;at<raw.length()&&count<40;){int cp=Character.codePointAt(raw,at);at+=Character.charCount(cp);count++;
    if(cp>=32&&cp<=126)shown.appendCodePoint(cp);else shown.append(" [U+").append(String.format(Locale.ROOT,"%04X",cp)).append(']');
   }
   if(Character.codePointCount(raw,0,raw.length())>40)shown.append(" ...");
   return "\""+shown+"\", "+raw.length()+" UTF-16 units";
  }
  String report(){return "Destination: "+value(destination)+".\nEnter reached SpeakTab: "+(enterObserved||enterCallbacks>0?"yes":"no")+".\nEnter submitted Go: "+(enterSubmits>0?"yes":"no")+".\nGo button used: "+(goClicks>0?"yes":"no")+".\nResult: "+outcome+"\nThis temporary check stays in memory and is not sent.";}
  String details(){return "Detailed Go input events\n"+(events.isEmpty()?"None reached SpeakTab.":String.join("\n",events));}
 }

 @Override public void onCreate(Bundle state){super.onCreate(state);music=new PracticeAudio(this);composer=new ComposerUi(this);voice=new VoiceUi(this);learning=new LearningUi(this);repair=new RepairUi(this);getOnBackInvokedDispatcher().registerOnBackInvokedCallback(android.window.OnBackInvokedDispatcher.PRIORITY_DEFAULT,this::navigateBack);setVolumeControlStream(android.media.AudioManager.STREAM_MUSIC);try{
  File[] files=getFilesDir().listFiles((d,n)->n.endsWith(".json"));if(files!=null)for(File f:files)try{library.add(Reading.fromJson(new String(new AtomicFile(f).readFully(),StandardCharsets.UTF_8)));}catch(Exception e){/* A damaged entry stays on disk for recovery and is reported below. */}
  library.sort(Comparator.comparing(r->r.title.toLowerCase(Locale.ROOT)));
  android.content.SharedPreferences practice=getSharedPreferences("practice",MODE_PRIVATE);
  Intent launch=getIntent();String action=launch==null?null:launch.getAction();
  boolean openFileShortcut=DeviceCommands.resolve(action).equals("open");
  String active=state!=null?state.getString("active",""):(practice.getBoolean("openLastReading",true)||openFileShortcut?practice.getString("lastReading",""):"");
  for(Reading r:library)if(r.id.equals(active))reading=r;
  if(reading!=null)reader();else home();
  publishDeviceShortcuts();
  if(state==null)handleDeviceShortcut(getIntent());
  if(files!=null&&files.length!=library.size())error("A stored reading could not be opened. Its files have been kept for recovery.");
  questionDraft=state==null?retainedQuestionDraft:state.getString("questionDraft",retainedQuestionDraft);
  signIn=signInSession();
  if(signInTemporaryReading!=null&&(signIn.status().running||state!=null&&state.getBoolean("questionScreen",false)||isSignInReturn(getIntent()))){temporaryReading=signInTemporaryReading;temporarySource=signInTemporarySource;reading=temporaryReading;}
  if(signIn.status().running){showSignIn();}
  else if(state!=null&&state.getBoolean("questionScreen",false)||isSignInReturn(getIntent())){ask();refreshSignIn(true);}
  else if(getSharedPreferences("chatgpt-device",0).getBoolean("signInPending",false)){getSharedPreferences("chatgpt-device",0).edit().putBoolean("signInPending",false).apply();questionError="Android stopped SpeakTab before browser sign-in finished. Your saved connection was kept. Open Connection and continue sign-in again.";ask();}
  if(state!=null&&state.getBoolean("composerScreen",false)&&!signIn.status().running&&!isSignInReturn(getIntent()))composer.restore();if(state!=null&&state.getBoolean("repairScreen",false)&&!signIn.status().running)repair.dashboard();
 }catch(Exception e){home();error("Could not load the library: "+e.getMessage());}}
 @Override protected void onResume(){super.onResume();refreshSignIn(false);if(page.equals("Ask ChatGPT")&&!helpOpen&&questionEditor!=null)focusAccessible(questionEditor);if(focusAfterResume&&page.equals("Reading")&&reading!=null){focusAfterResume=false;View expected=body;body.post(()->{if(page.equals("Reading")&&body==expected&&(goToDialog==null||!goToDialog.isShowing()))updatePosition(true);});}}
 @Override protected void onNewIntent(Intent intent){super.onNewIntent(intent);setIntent(intent);if(isSignInReturn(intent)){if(signIn!=null&&signIn.status().running)showSignIn();refreshSignIn(true);return;}handleDeviceShortcut(intent);}
 private void publishDeviceShortcuts(){
  try{
   ShortcutManager manager=getSystemService(ShortcutManager.class);
   if(manager==null){deviceShortcutStatus="Android shortcut service is unavailable.";return;}
   int maximum=manager.getMaxShortcutCountPerActivity();ArrayList<ShortcutInfo> shortcuts=new ArrayList<>();
   for(DeviceCommands.Definition d:DeviceCommands.ALL){
    if(shortcuts.size()>=maximum)break;
    Intent launch=new Intent(this,MainActivity.class).setAction(d.action()).addFlags(Intent.FLAG_ACTIVITY_NEW_TASK|Intent.FLAG_ACTIVITY_CLEAR_TOP|Intent.FLAG_ACTIVITY_SINGLE_TOP);
    shortcuts.add(new ShortcutInfo.Builder(this,d.id).setShortLabel(d.label).setLongLabel("SpeakTab: open file").setRank(shortcuts.size()).setIcon(Icon.createWithResource(this,android.R.drawable.ic_menu_view)).setIntent(launch).build());
   }
   if(!manager.setDynamicShortcuts(shortcuts)){deviceShortcutStatus="Android did not accept the shortcut update. Choose Refresh exposed commands and try again.";return;}
   ArrayList<String> labels=new ArrayList<>();for(ShortcutInfo shortcut:manager.getDynamicShortcuts())labels.add(shortcut.getShortLabel().toString());
   deviceShortcutStatus="Android reports "+labels.size()+" exposed command: "+String.join(", ",labels)+". Assign Open file in the BrailleSense Shortcuts Manager to launch the file chooser from outside SpeakTab. Inside Reading, use Control+O or the Open file button.";
   if(labels.size()<DeviceCommands.ALL.size())deviceShortcutStatus+=" The device did not show Open file; use the button in Library or Reading.";
  }catch(Exception e){deviceShortcutStatus="Could not expose device commands: "+e.getMessage();}
 }
 private void handleDeviceShortcut(Intent intent){
  String command=DeviceCommands.resolve(intent.getAction());if(command.isEmpty())return;
  // Consume the launch action so Activity restoration cannot reopen the chooser.
  setIntent(new Intent(this,MainActivity.class).setAction(Intent.ACTION_MAIN));
  if(!DeviceCommands.canActivate(page,busy)){error("Return to Reading or Library before opening a file. Your current screen and any entered text have been kept.");return;}
  if(goToDialog!=null&&goToDialog.isShowing()){error("Finish or cancel Go to measure before opening a file.");return;}
  if(command.equals("open"))pickImport();
 }
 private void deviceHotkeys(){
  screen("Device hotkeys");text("BrailleSense device hotkeys",true);
  readable(deviceShortcutStatus);
  readable("Open file is the one command offered for a BrailleSense launch shortcut. It opens the Android file chooser from outside SpeakTab, whether your last screen was Library or a score reading. Cancel returns to that screen. Inside SpeakTab, use Control+O or the Open file button.\n\nTo assign the outside shortcut, open SpeakTab once, then focus it in the BrailleSense Android Apps list and press Backspace+I, dots 2-4. Focus Open file, press F3 to Save, then Enter. Choose a modifier and enter the Braille letter you prefer in Keystroke. Control+Space+O is one possible assignment. The app cannot assign this global device key for you.\n\nEarlier outside beat and measure commands are no longer offered. Use the direct Control+J/L beat keys and Control+P/M measure keys while Reading is open; these need no Shortcuts Manager setup. If older outside assignments still appear on your device, you can remove them there. Opening a file leaves editors and active imports alone. Physical activation of the new assignment still needs a device check.");
  button("Refresh exposed commands",()->{publishDeviceShortcuts();deviceHotkeys();});
  button("Return to reading or library",()->{if(reading==null)home();else reader();});finishScreen();
 }
 private void keyboardCheck(){
  screen("Keyboard check");text("Keyboard check",true);
  TextView goSummary=readable(goTrace==null?"Last Go input check\nNo Go entry has been checked in this app session.":"Last Go input check\n"+goTrace.report());
  if(goTrace!=null)button("Detailed Go input events",this::goInputDetails);
  text("Use F3 to reach Keyboard test box, then Enter to edit. Try Control+G and Control+J there. Move to Keyboard check result with F3 to read what reached the app. This temporary check does not save or send anything. Use only test letters here.",false);
  TextView label=text("Keyboard test box",false);
  final TextView[] result=new TextView[1];final ArrayDeque<String> events=new ArrayDeque<>();
  KeyboardProbe probe=new KeyboardProbe(this,event->{if(events.isEmpty()||!events.peekLast().equals(event)){if(events.size()==8)events.removeFirst();events.addLast(event);}if(result[0]!=null)result[0].setText("Keyboard check result\n"+String.join("\n",events));});
  probe.setId(View.generateViewId());label.setLabelFor(probe.getId());column.addView(probe,new LinearLayout.LayoutParams(-1,dp(60)));focusOrder.add(probe);
  result[0]=readable("Keyboard check result\nWaiting for input in the test box. If a combination moves to another control without a result here, this field did not receive it.");
  button("Return to reading or library",()->{if(reading==null)home();else reader();});finishScreen();focusAccessible(goSummary);
 }
 private void goInputDetails(){screen("Detailed Go input events");text("Detailed Go input events",true);TextView details=readable(goTrace==null?"No Go entry has been checked in this app session.":goTrace.details());button("Return to Keyboard check",this::keyboardCheck);finishScreen();focusAccessible(details);}
 @Override protected void onSaveInstanceState(Bundle b){super.onSaveInstanceState(b);if(repair!=null)repair.keep();b.putBoolean("repairScreen",rxActive());if(reading!=null&&!isTemporary(reading))b.putString("active",reading.id);b.putString("questionDraft",questionEditor==null?questionDraft:questionEditor.getText().toString());b.putBoolean("questionScreen",page.equals("Ask ChatGPT")||page.equals("ChatGPT sign-in")||page.equals("AI connection"));b.putBoolean("composerScreen",page.startsWith("Composer"));}
 private int dp(int n){return (int)(n*getResources().getDisplayMetrics().density+.5f);}
 private void screen(String name){if(repair!=null)repair.keep();guitarCommands.cancel();lessonKeys.cancel();if(voice!=null)voice.screenChanged(name);focusTransition++;if(helpOpen)closeShortcutHelp(false);stopMusic(false);if(questionEditor!=null)questionDraft=questionEditor.getText().toString();questionEditor=null;readingRefreshVersion++;page=name;editingNote=null;editingPosition=null;saveButton=null;screenHelpAdded=false;focusOrder.clear();ScrollView scroll=new ScrollView(this);scroll.setFillViewport(true);column=new LinearLayout(this);column.setOrientation(LinearLayout.VERTICAL);column.setPadding(dp(14),dp(14),dp(14),dp(14));column.setAccessibilityPaneTitle(name);scroll.addView(column);currentContent=scroll;attachContent(scroll);}
 private void attachContent(ScrollView scroll){setContentView(scroll);scroll.setOnApplyWindowInsetsListener((v,insets)->{android.graphics.Insets i=insets.getInsets(WindowInsets.Type.systemBars()|WindowInsets.Type.displayCutout()|WindowInsets.Type.ime());v.setPadding(i.left,i.top,i.right,i.bottom);return insets;});scroll.requestApplyInsets();}
 private TextView text(String s,boolean heading){TextView t=new TextView(this);t.setId(View.generateViewId());t.setText(s);t.setTextSize(heading?24:20);t.setPadding(0,dp(8),0,dp(8));t.setAccessibilityHeading(heading);t.setScreenReaderFocusable(true);column.addView(t,new LinearLayout.LayoutParams(-1,-2));if(heading&&!screenHelpAdded){screenHelpAdded=true;button("Keyboard help",this::shortcutHelp);if(learning!=null)learning.panel();}return t;}
 private TextView readable(String s){TextView t=text(s,false);t.setTextIsSelectable(true);t.setFocusable(true);focusOrder.add(t);return t;}
 private Button button(String name,Runnable action){Button b=new Button(this);b.setId(View.generateViewId());b.setText(name);b.setTextSize(18);b.setAllCaps(false);b.setMinHeight(dp(52));column.addView(b,new LinearLayout.LayoutParams(-1,-2));focusOrder.add(b);if(name.startsWith("Save "))saveButton=b;b.setOnClickListener(v->{try{action.run();}catch(Exception e){error(e.getMessage());}});return b;}
 private EditText field(String label,String initial,boolean multiline){TextView l=text(label,false);EditText e=new EditText(this);e.setId(View.generateViewId());l.setLabelFor(e.getId());e.setText(initial);e.setTextSize(20);e.setMinHeight(dp(multiline?160:52));e.setInputType(InputType.TYPE_CLASS_TEXT|(multiline?InputType.TYPE_TEXT_FLAG_MULTI_LINE:0));e.setSingleLine(!multiline);e.setGravity(Gravity.TOP|Gravity.START);column.addView(e,new LinearLayout.LayoutParams(-1,-2));focusOrder.add(e);return e;}
 void cxHideField(EditText field){field.setVisibility(View.GONE);for(int i=0;i<column.getChildCount();i++){View child=column.getChildAt(i);if(child instanceof TextView&&child!=field&&child.getLabelFor()==field.getId()){child.setVisibility(View.GONE);break;}}}
 private void linkFocusOrder(){ArrayList<View> visible=new ArrayList<>();for(View v:focusOrder)if(v.isShown()&&v.isEnabled())visible.add(v);for(int i=0;i<visible.size();i++)visible.get(i).setNextFocusForwardId(i+1<visible.size()?visible.get(i+1).getId():View.NO_ID);}
 private View taskGroup(String title,boolean initiallyOpen,ComposerUi.Task build){
  LinearLayout parent=column,content=new LinearLayout(this);content.setOrientation(LinearLayout.VERTICAL);content.setPadding(dp(12),0,0,dp(8));String key=page+"/"+title;boolean expanded=sectionChoices.getOrDefault(key,initiallyOpen);
  Button toggle=button(title,()->{});content.setTag(toggle);toggle.setStateDescription(expanded?"Expanded":"Collapsed");content.setVisibility(expanded?View.VISIBLE:View.GONE);parent.addView(content,new LinearLayout.LayoutParams(-1,-2));
  toggle.setOnClickListener(v->{boolean open=content.getVisibility()!=View.VISIBLE;sectionChoices.put(key,open);content.setVisibility(open?View.VISIBLE:View.GONE);toggle.setStateDescription(open?"Expanded":"Collapsed");linkFocusOrder();});
  column=content;try{build.run();}catch(Exception e){throw new IllegalArgumentException(e.getMessage(),e);}finally{column=parent;}return content;
 }
 private void finishScreen(){if(page.equals("Library")||page.equals("Reading"))button("PDF and score repair",()->repair.hub());if(repairConnection&&QuestionNavigation.chatGPTScreen(page))button("Return to PDF repair",()->{repairConnection=false;repair.dashboard();});status=text("",false);status.setAccessibilityLiveRegion(View.ACCESSIBILITY_LIVE_REGION_POLITE);linkFocusOrder();}
 private void message(String m){if(status!=null)status.setText(m);}
 private void focusAccessible(View target){if(target==null)return;target.post(()->{if(isFinishing()||isDestroyed()||!target.isAttachedToWindow())return;target.requestFocus();target.performAccessibilityAction(AccessibilityNodeInfo.ACTION_ACCESSIBILITY_FOCUS,null);});}
 private void focusQuestion(){focusTransition++;if(page.equals("Ask ChatGPT")&&questionEditor!=null)focusAccessible(questionEditor);else ask();}
 private void shortcutHelp(){
  if(voice!=null)voice.stopAll();stopMusic(false);if(helpOpen){closeShortcutHelp(true);return;}
  helpLessonKeys.clear();for(LessonKeys.Action action:LessonKeys.ALL)if(hasLessonAction(action))helpLessonKeys.add(action.key);
  helpReturnFocus=getCurrentFocus();helpTyping=helpReturnFocus instanceof EditText;helpOrigin=page;helpComposerView=composer==null?"":composer.view();helpSaveLabel=saveButton==null?"":saveButton.getText().toString();helpCanReturn=reading!=null&&QuestionNavigation.readingReturnAvailable(page);helpAll=false;helpDots=false;helpOpen=true;renderShortcutHelp();
 }
 private TextView helpLine(LinearLayout layout,String value,boolean heading){
  TextView line=new TextView(this);line.setId(View.generateViewId());line.setText(value);line.setTextSize(heading?22:18);line.setPadding(0,dp(heading?14:7),0,dp(7));line.setAccessibilityHeading(heading);line.setScreenReaderFocusable(true);line.setTextIsSelectable(!heading);line.setFocusable(!heading);layout.addView(line,new LinearLayout.LayoutParams(-1,-2));return line;
 }
 private void renderShortcutHelp(){
  ScrollView scroll=new ScrollView(this);scroll.setAccessibilityPaneTitle("Keyboard help");scroll.setFillViewport(true);
  LinearLayout layout=new LinearLayout(this);layout.setOrientation(LinearLayout.VERTICAL);layout.setPadding(dp(14),dp(14),dp(14),dp(14));scroll.addView(layout);
  helpLine(layout,helpAll?"Keyboard help for all screens":"Keyboard help for "+ShortcutHelp.contextTitle(helpOrigin),true);
  TextView first=helpLine(layout,"Hold Control while pressing the letter. Do not add Space. Control+K closes this help.",false);
  ArrayList<View> order=new ArrayList<>();order.add(first);
  List<ShortcutHelp.Section> sections=new ArrayList<>(helpAll?ShortcutHelp.all():ShortcutHelp.forScreen(helpOrigin,helpComposerView,helpSaveLabel,helpCanReturn,helpTyping));
  if(!helpAll)sections.set(sections.size()-2,ShortcutHelp.lessonActions(helpLessonKeys));
  for(ShortcutHelp.Section section:sections){helpLine(layout,section.title,true);for(ShortcutHelp.Entry entry:section.entries)order.add(helpLine(layout,entry.text(helpDots),false));}
  Button scope=new Button(this);scope.setId(View.generateViewId());scope.setText(helpAll?"Show shortcuts for this screen":"Show shortcuts for all screens");scope.setAllCaps(false);scope.setMinHeight(dp(52));scope.setOnClickListener(v->{helpAll=!helpAll;renderShortcutHelp();});layout.addView(scope,new LinearLayout.LayoutParams(-1,-2));order.add(scope);
  Button dots=new Button(this);dots.setId(View.generateViewId());dots.setText(helpDots?"Hide Braille dot numbers":"Show Braille dot numbers");dots.setAllCaps(false);dots.setMinHeight(dp(52));dots.setOnClickListener(v->{helpDots=!helpDots;renderShortcutHelp();});layout.addView(dots,new LinearLayout.LayoutParams(-1,-2));order.add(dots);
  Button close=new Button(this);close.setId(View.generateViewId());close.setText("Close keyboard help");close.setAllCaps(false);close.setMinHeight(dp(52));close.setOnClickListener(v->closeShortcutHelp(true));layout.addView(close,new LinearLayout.LayoutParams(-1,-2));order.add(close);
  for(int i=0;i+1<order.size();i++)order.get(i).setNextFocusForwardId(order.get(i+1).getId());attachContent(scroll);focusAccessible(first);
 }
 private void closeShortcutHelp(boolean restore){
  if(!helpOpen)return;View previous=helpReturnFocus;helpReturnFocus=null;helpOpen=false;
  if(restore&&!isFinishing()&&!isDestroyed()){attachContent(currentContent);if(page.equals("Reading")&&reading!=null)updatePosition(true);else focusAccessible(previous);}
 }
 private void error(String m){new AlertDialog.Builder(this).setTitle("SpeakTab").setMessage(m==null?"The action could not be completed.":m).setPositiveButton("OK",null).show();}
 private void home(){if(isTemporary(reading)){new AlertDialog.Builder(this).setTitle("Leave temporary reading?").setMessage("This accessible reading and its session notes are not saved in Your readings. Save it before leaving if you want to keep it.").setPositiveButton("Leave without saving",(d,w)->{temporaryReading=null;temporarySource=null;homeNow();}).setNeutralButton("Save to Your readings",(d,w)->{if(saveTemporaryReading())homeNow();}).setNegativeButton("Keep reading",null).show();return;}homeNow();}
 private void homeNow(){
  reading=null;screen("Library");text("SpeakTab",true);text("Open a score, start a lesson, or write music.",false);
  button("Open file",this::pickImport);button("Learn by doing",()->learning.hub());if(learning.hasResume())button(learning.resumeLabel(),()->{try{learning.resume();}catch(Exception e){error(e.getMessage());}});button("Create new score",()->composer.create());button("Compose music",()->composer.open());
  text("Your readings",true);if(library.isEmpty())text("No saved readings yet. Learn by doing creates an original practice copy, or Open file lets you choose your own.",false);for(Reading r:library)button(r.title,()->{reading=r;reader();});
  taskGroup("Optional AI help",false,()->{text("These features use your chosen online connection. Reading, lessons and local composing do not need an AI account.",false);button("AI Teacher",()->voice.teacherScreen());button("Ask ChatGPT inside SpeakTab",this::ask);});
  taskGroup("Settings and device tools",false,()->{button("App settings",this::appSettings);button("Device hotkey setup",this::deviceHotkeys);button("Open the original practice example",this::demo);});
  button("Help and testing",this::help);finishScreen();
 }
 private void appSettings(){
  android.content.SharedPreferences practice=getSharedPreferences("practice",MODE_PRIVATE);
  screen("App settings");text("App settings",true);
  text("Choose how SpeakTab starts and whether a new import is added to Your readings. Changing these options does not remove existing readings, notes or bookmarks.",false);
  CheckBox resume=new CheckBox(this);resume.setText("Open last reading when SpeakTab starts");resume.setChecked(practice.getBoolean("openLastReading",true));resume.setMinHeight(dp(52));resume.setId(View.generateViewId());column.addView(resume);focusOrder.add(resume);
  resume.setOnCheckedChangeListener((view,checked)->{practice.edit().putBoolean("openLastReading",checked).apply();message(checked?"Next fresh start opens your last reading.":"Next fresh start opens Library. Your readings and notes remain saved.");});
  CheckBox autosave=new CheckBox(this);autosave.setText("Automatically save imports as accessible readings");autosave.setChecked(practice.getBoolean("autoSaveImports",true));autosave.setMinHeight(dp(52));autosave.setId(View.generateViewId());column.addView(autosave);focusOrder.add(autosave);
  autosave.setOnCheckedChangeListener((view,checked)->{practice.edit().putBoolean("autoSaveImports",checked).apply();message(checked?"New imports will be saved in Your readings automatically.":"New imports will open temporarily. Choose Save this reading to Your readings if you want to keep one.");});
  text("With automatic saving off, a new import can be read once but is lost when you leave it or the app closes. Save this reading to Your readings keeps its notes, bookmarks and position. The setting affects future imports only.",false);
  text("The assigned Open file device shortcut still opens the file chooser. Returning to an app screen already open keeps that screen.",false);
  button("Return to reading or library",this::returnToReadingOrLibrary);finishScreen();
 }
 private boolean isTemporary(Reading target){return target!=null&&target==temporaryReading;}
 private boolean saveTemporaryReading(){
  Reading target=reading;if(!isTemporary(target)||temporarySource==null)return false;
  File original=new File(getFilesDir(),target.id+".source"),saved=new File(getFilesDir(),target.id+".json");
  if(saved.exists()){error("A saved entry with this identity already exists but could not be opened. Nothing was replaced; this reading is still temporary.");return false;}
  boolean originalExisted=original.exists();
  try{
   write(original,temporarySource);write(saved,target.json().toString().getBytes(StandardCharsets.UTF_8));
  }catch(Exception e){if(!originalExisted)new AtomicFile(original).delete();new AtomicFile(saved).delete();error("This reading is still temporary and has not been added to Your readings. "+e.getMessage());return false;}
  library.add(target);temporaryReading=null;temporarySource=null;reader();message("Saved in Your readings with its notes, bookmarks and current position.");return true;
 }
 private void confirmRemoveReading(){
  Reading target=reading;if(target==null||isTemporary(target)||!library.contains(target))return;
  new AlertDialog.Builder(this).setTitle("Remove saved reading?").setMessage("Remove "+target.title+" from Your readings? Its app notes, bookmarks, passages and retained source copy will be removed. The original file outside SpeakTab stays unchanged. You cannot undo this in the app.")
   .setPositiveButton("Remove reading",(d,w)->removeSavedReading(target)).setNegativeButton("Keep reading",null).show();
 }
 private void removeSavedReading(Reading target){
  if(reading!=target||!library.contains(target))return;
  stopMusic(false);File saved=new File(getFilesDir(),target.id+".json"),original=new File(getFilesDir(),target.id+".source");
  new AtomicFile(saved).delete();if(saved.exists()){error("The saved reading could not be removed. It remains in Your readings.");return;}
  library.remove(target);if(answerReading==target)answerReading=null;
  android.content.SharedPreferences practice=getSharedPreferences("practice",MODE_PRIVATE);
  if(practice.getString("lastReading","").equals(target.id))practice.edit().remove("lastReading").apply();
  new AtomicFile(original).delete();boolean sourceLeft=original.exists();getSharedPreferences("practice-loops",0).edit().remove(target.id).apply();learning.workRemoved(target.id);homeNow();
  message(sourceLeft?"Reading removed from Your readings, but its private source copy could not be cleared.":"Reading removed from Your readings. The original file outside SpeakTab is unchanged.");
 }
 private void openChatGPT(){try{startActivity(new Intent(Intent.ACTION_VIEW,Uri.parse("https://chatgpt.com/")));}catch(ActivityNotFoundException e){error("No app can open the ChatGPT website. Open your installed ChatGPT app directly.");}}
 private void connection(){ConnectivityManager c=(ConnectivityManager)getSystemService(CONNECTIVITY_SERVICE);NetworkCapabilities n=c.getNetworkCapabilities(c.getActiveNetwork());message(n!=null&&n.hasCapability(NetworkCapabilities.NET_CAPABILITY_VALIDATED)?"Android reports a working internet connection.":"Android has not confirmed internet access. Check Wi-Fi or your device connection. Local readings and notes remain available.");}
 void pickImport(){
  if(busy || (cxActive() && !composer.keep()))return;
  if(isTemporary(reading)){
   new AlertDialog.Builder(this).setTitle("Open another file?").setMessage("This temporary reading and its session notes are not saved. Canceling the file chooser will keep it open.")
    .setPositiveButton("Open file",(d,w)->launchImport()).setNeutralButton("Save current first",(d,w)->{if(saveTemporaryReading())launchImport();})
    .setNegativeButton("Keep reading",null).show();return;
  }
  launchImport();
 }
 private void launchImport(){Intent i=new Intent(Intent.ACTION_OPEN_DOCUMENT);i.addCategory(Intent.CATEGORY_OPENABLE);i.setType("*/*");startActivityForResult(i,IMPORT);}
 private void reader(){
  readingBraille=false;
  brailleRequest++;
  shownBrailleMeasure=-1;
  brailleViewButton=null;
  braillePanel=null;
  brailleMeasureControls=null;
  brailleMeasure=null;
  if(brailleSource!=reading){brailleSource=null;brailleMeasures=null;}
  if(isTemporary(reading))getSharedPreferences("practice",MODE_PRIVATE).edit().remove("lastReading").apply();else getSharedPreferences("practice",MODE_PRIVATE).edit().putString("lastReading",reading.id).apply();
  screen("Reading");text(reading.title,true);location=text("",true);body=readable("");
  if(ComposerXmlImport.supports(reading.originalName)){
   braillePanel=new LinearLayout(this);
   braillePanel.setOrientation(LinearLayout.VERTICAL);
   braillePanel.setAccessibilityPaneTitle("Braille music");
   braillePanel.setVisibility(View.GONE);
   column.addView(braillePanel,new LinearLayout.LayoutParams(-1,-2));
   brailleMeasure=createBrailleMeasure();
   braillePanel.addView(brailleMeasure,new LinearLayout.LayoutParams(-1,-2));
   focusOrder.add(brailleMeasure);
  }
  followPlaybackControl=new CheckBox(this);
  followPlaybackControl.setId(View.generateViewId());
  followPlaybackControl.setText("Follow playback");
  followPlaybackControl.setTextSize(18);
  followPlaybackControl.setMinHeight(dp(52));
  followPlaybackControl.setChecked(followsPlayback());
  column.addView(followPlaybackControl,new LinearLayout.LayoutParams(-1,-2));
  focusOrder.add(followPlaybackControl);
  followPlaybackControl.setOnCheckedChangeListener((control,checked)->setFollowPlayback(checked));
  if(braillePanel!=null){
   LinearLayout readingControls=column;
   brailleMeasureControls=new LinearLayout(this);
   brailleMeasureControls.setOrientation(LinearLayout.VERTICAL);
   brailleMeasureControls.setVisibility(View.GONE);
   column.addView(brailleMeasureControls,new LinearLayout.LayoutParams(-1,-2));
   column=brailleMeasureControls;
   button("Next measure",()->executeReadingCommand("nextMeasure"));
   button("Previous measure",()->executeReadingCommand("previousMeasure"));
   column=readingControls;
   brailleViewButton=button("Show experimental Braille music",this::toggleReadingBraille);
   text("Braille music output is experimental for supported MusicXML. Compare it with the original score before relying on it.",false);
  }
  if(isTemporary(reading)){text("Temporary reading. Save it to Your readings to keep its notes and place after this session.",false);button("Save this reading to Your readings",()->saveTemporaryReading());}
  button("Previous beat",()->move(reading.nextReadable(-1)));button("Next beat",()->move(reading.nextReadable(1)));
  previousReadingMeasure=button("Previous measure",()->executeReadingCommand("previousMeasure"));
  nextReadingMeasure=button("Next measure",()->executeReadingCommand("nextMeasure"));
  button("Go to measure and beat",this::goTo);
  button("Play or stop music",this::togglePlay);button("Write or edit a practice note here",()->editNote(false));
  taskGroup("Practice tools",false,()->{button("Add or remove bookmark",this::toggleBookmark);button("Bookmarks and practice notes",this::bookmarks);button("Go to most recent bookmark",this::goRecentBookmark);button("General practice notes",()->editNote(true));button("Review all practice notes",this::reviewNotes);button("Saved practice passages",this::passages);if(ScorePracticeText.supported(reading.originalName))button("Import Windows practice into this score",this::chooseWindowsPractice);button("Previous bookmark",()->jumpSaved(-1,false));button("Next bookmark",()->jumpSaved(1,false));button("Previous practice note",()->jumpSaved(-1,true));button("Next practice note",()->jumpSaved(1,true));});
  taskGroup("Playback and looping",false,()->{button("Play this beat",()->playMusic(reading.current,reading.current+1));button("Play this measure",this::playMeasure);button("Stop music",()->stopMusic(true));button("Sound and playback speed",this::audioOptions);button("Loop measures",this::loopSettings);button("Start or stop saved loop",this::toggleLoop);button("Current playback status",()->message(music.status()));});
  taskGroup("Music details and files",false,()->{button("Go to beginning of music",()->executeReadingCommand("beginning"));button("Go to end of music",()->executeReadingCommand("end"));button("Show or hide string and fret numbers",this::togglePairs);button("Nashville numbers",this::nashvilleNumbers);button("Reading information",this::readingInformation);button("Full explanation of this beat",()->showText("Full explanation of this beat",reading.fullExplanation()));button("Supplied lyrics at this beat",()->showText("Supplied lyrics at this beat",reading.lyricsHere()));button("Previous chord change",()->jumpMusicCue(-1,true));button("Next chord change",()->jumpMusicCue(1,true));button("Find a musical marking",this::findMarkings);button("Previous dynamic",()->jumpMarking(-1,"Dynamics"));button("Next dynamic",()->jumpMarking(1,"Dynamics"));button("Previous marking",()->jumpMusicCue(-1,false));button("Next marking",()->jumpMusicCue(1,false));if(ComposerXmlImport.supports(reading.originalName))button("Edit as composition",this::editAsComposition);button("Open file",this::pickImport);button("Export readable reading",this::exportReading);button("Export practice notes",()->export(reading.notesReport().getBytes(StandardCharsets.UTF_8),safeName(reading.title)+" - practice notes.txt","text/plain"));button("Export original file",()->{try{export(readOriginal(),reading.originalName,"application/octet-stream");}catch(Exception e){error(e.getMessage());}});if(!isTemporary(reading))button("Remove this saved reading",this::confirmRemoveReading);});
  taskGroup("Voice and optional AI help",false,()->{button("Voice commands",()->voice.commandsScreen());button("Stop voice listening",()->voice.stopCommands());button("Voice listening status",()->voice.commandStatus());button("AI Teacher",()->voice.teacherScreen());button("Ask ChatGPT about this reading",this::ask);});
  taskGroup("Learning and settings",false,()->{button("Learn by doing",()->learning.hub());button("Create new score",()->composer.create());button("Compose music",()->composer.open());button("App settings",this::appSettings);button("Device hotkey setup",this::deviceHotkeys);button("Help and testing",this::help);});
  button("Back to library",this::home);finishScreen();if(ScorePracticeText.supported(reading.originalName)&&reading.presentationVersion<ScorePracticeText.VERSION){location.setText(reading.positions.get(reading.current).label());body.setText("Preparing this score reading. Your notes and position are kept.");}else updatePosition(false);prepareReadingPresentation(reading);
 }
 private void jumpMarking(int direction,String kind){int found=MarkingSearch.next(reading,direction,kind);if(found<0){message("No supplied "+kind.toLowerCase(java.util.Locale.ROOT)+" marking in this part.");return;}if(!page.equals("Reading")){selectSavedPosition(found);return;}if(found==reading.current){message("The matching "+kind.toLowerCase(java.util.Locale.ROOT)+" marking is at your current position.");return;}move(found);}
 private void findMarkings(){screen("Find musical markings");text("Choose a type with F3 and Enter. Searches wrap within the selected music part. Control+Z then Control+D finds the next dynamic; Control+Z then Control+F finds the previous dynamic in Reading. Control+R returns to your music.",false);for(String kind:MarkingSearch.KINDS){button("Next "+kind,()->jumpMarking(1,kind));button("Previous "+kind,()->jumpMarking(-1,kind));}button("Return to reading",this::returnToReadingOrLibrary);finishScreen();}
 private void jumpMusicCue(int direction,boolean chord){int at=reading.nextMusicCue(direction,chord);if(at<0){message("No "+(direction>0?"later ":"earlier ")+(chord?"supplied chord change.":"supplied marking."));return;}move(at);}
 private ArrayList<Reading> loadReading(byte[] bytes,String name)throws Exception{GuitarLyricWords.load(getAssets().open("music/LyricWords.gz"));return ReadingImporter.load(bytes,name);}
 private void togglePairs(){
  if(!reading.pairsAvailable()){message("Concise pairs need supplied string and fret information. This reading keeps its note names; no fingerings were guessed.");return;}
  reading.compactPairs=!reading.compactPairs;if(!save()){reading.compactPairs=!reading.compactPairs;return;}updatePosition(true);message(isTemporary(reading)?"Display choice kept for this temporary session. Save the reading to keep it later.":reading.compactPairs?"Concise pairs on. First number is string, second is fret; zero is open, X is muted. Lengths and techniques remain.":"Note names restored.");
 }
 private void nashvilleNumbers(){
  screen("Nashville numbers");text("Nashville numbers",true);
  String current=reading.nashvilleMode.equals("written")?"Written major key":reading.nashvilleMode.equals("tonic")?reading.nashvilleTonic+" major tonic":"Off";
  text("Current choice: "+current+". Nashville numbers describe supplied chord symbols, including recognized letter chords in a recovered text chart; they do not identify chords from notes. A printed number stays printed without conversion. The source chord name stays in the reading. In Written major key mode, supplied major-key changes are followed. A missing or minor written key needs a chosen major tonic. From Reading press F3 and Enter on Music details and files, then F3 and Enter on Nashville numbers.",false);
  button("Turn Nashville numbers off",()->setNashvilleNumbers("off",""));
  button("Use written major key",()->{if(reading.positions.stream().noneMatch(p->!p.writtenTonic.isEmpty())){message("No written major key is available in this reading. Choose a major tonic instead; the original chord names remain.");return;}setNashvilleNumbers("written","");});
  button("Choose major tonic",this::chooseNashvilleTonic);
  button("Return to reading",()->{reader();updatePosition(true);});finishScreen();
 }
 private void chooseNashvilleTonic(){
  screen("Choose Nashville major tonic");text("Choose Nashville major tonic",true);
  text("Choose the key center to call 1. You can choose the relative major for a minor-key song or the minor tonic if you want its minor chord to read 1m. This choice remains with this reading.",false);
  for(String tonic:NashvilleNumbers.MAJOR_TONICS)button(tonic+" major",()->setNashvilleNumbers("tonic",tonic));
  button("Return to Nashville numbers",this::nashvilleNumbers);finishScreen();
 }
 private void setNashvilleNumbers(String mode,String tonic){
  String oldMode=reading.nashvilleMode,oldTonic=reading.nashvilleTonic;reading.nashvilleMode=mode;reading.nashvilleTonic=tonic;
  if(!save()){reading.nashvilleMode=oldMode;reading.nashvilleTonic=oldTonic;return;}
  reader();updatePosition(true);
  message(mode.equals("off")?"Nashville numbers off. Supplied chord names remain.":mode.equals("written")?"Nashville numbers use each supplied major key. Missing or minor key passages keep the original chord names.":"Nashville numbers use "+tonic+" as 1. Supplied chord names remain.");
 }
 private void jumpSaved(int direction,boolean notes){int at=reading.nextSaved(direction,notes);if(at<0){message("No "+(direction>0?"later ":"earlier ")+(notes?"practice note.":"bookmark."));return;}move(at);}
 private void reviewNotes(){showText("All practice notes",reading.notesReport());}
 private void selectSavedPosition(int at){int before=reading.current;reading.current=at;if(!save()){reading.current=before;return;}reader();updatePosition(true);}
 private void passages(){
  screen("Saved practice passages");text("Saved practice passages",true);text("Save whole measure ranges with names, then return to their start or play just that passage.",false);
  button("Save a new practice passage",this::addPassage);
  if(reading.passages.isEmpty())text("No passages saved yet.",false);
  for(Reading.Passage p:reading.passages)button(p.name+", measure "+reading.positions.get(p.first).measure+" through "+reading.positions.get(p.last).measure,()->passageActions(p));
  button("Return to reading",()->{reader();updatePosition(true);});finishScreen();
 }
 private void addPassage(){
  screen("Save practice passage");text("Save practice passage",true);EditText name=field("Passage name","",false);String current=reading.positions.get(reading.current).measure;
  EditText first=field("First measure number or label",current,false),last=field("Last measure number or label",current,false);
  button("Save passage",()->{try{Reading.Passage p=reading.addPassage(name.getText().toString(),first.getText().toString(),last.getText().toString());if(!save()){reading.passages.remove(p);return;}boolean pending=isTemporary(reading);passages();message(pending?"Passage kept for this session. Save the reading to keep it later.":"Passage saved.");}catch(Exception e){error(e.getMessage());}});
  button("Cancel and return to passages",this::passages);finishScreen();name.requestFocus();
 }
 private void passageActions(Reading.Passage passage){
  screen("Practice passage");text(passage.name,true);text("Measure "+reading.positions.get(passage.first).measure+" through "+reading.positions.get(passage.last).measure+".",false);
  button("Jump to this passage",()->selectSavedPosition(passage.first));
  button("Play this passage",()->{selectSavedPosition(passage.first);if(page.equals("Reading"))playMusic(passage.first,passage.last+1);});
  button("Loop this passage",()->loopSettings(passage));
  button("Remove this saved passage",()->{int index=reading.passages.indexOf(passage);reading.passages.remove(passage);if(!save()){reading.passages.add(index,passage);return;}passages();message(isTemporary(reading)?"Passage removed from this temporary session.":"Saved passage removed. Music and notes kept.");});
  button("Return to passages",this::passages);finishScreen();
 }
 private void exportReading(){
  screen("Export readable reading");text("Export readable reading",true);text("Save a clean text copy in the selected note-name or concise-pair style, including any active Nashville number annotations. This copy is for reading; it does not contain the app library, bookmarks or playable score data.",false);
  CheckBox include=new CheckBox(this);include.setText("Include practice notes");include.setChecked(true);include.setMinHeight(dp(52));include.setId(View.generateViewId());column.addView(include);focusOrder.add(include);
  button("Save readable text copy",()->export(reading.readableReport(include.isChecked()).getBytes(StandardCharsets.UTF_8),safeName(reading.title)+" - readable music.txt","text/plain"));
  button("Return to reading",()->{reader();updatePosition(true);});finishScreen();
 }
 private void stopMusic(boolean announce){audioRequest++;audioPreparing=false;if(music!=null)music.stop();if(announce){if(learning!=null)learning.record(GuidedLessons.STOPPED);message("Music stopped.");}}
 private void togglePlay(){if(audioPreparing||music.isPlaying())stopMusic(true);else playMusic(reading.current,reading.positions.size(),true);}
 private void playMeasure(){int end=reading.current+1,measure=reading.positions.get(reading.current).measureIndex;while(end<reading.positions.size()&&reading.positions.get(end).measureIndex==measure)end++;playMusic(reading.current,end);}
 private void playMusic(int first,int end){playMusic(first,end,false);}
 private void playMusic(int first,int end,boolean followForm){
  stopMusic(false);final long request=audioRequest;final Reading target=reading;int speed=getSharedPreferences("options",0).getInt("playbackSpeed",100),sound=getSharedPreferences("options",0).getInt("playbackSound",2);audioPreparing=true;message("Preparing music at "+speed+" percent. Control D stops music.");
  audioWorker.execute(()->{try{byte[] original=sourceFor(target);ScoreAudio.Plan plan=ScoreAudio.load(original,target,first,end,speed,followForm);runOnUiThread(()->{if(request!=audioRequest||isFinishing()||isDestroyed()||reading!=target||!page.equals("Reading"))return;audioPreparing=false;try{
   java.util.function.IntConsumer follower=playbackFollower(target,request);
   music.play(plan,sound,status->{if(isActiveReadingPlayback(target,request))message(status);},follower);
   if(followsPlayback())updatePosition(true);
   if(learning!=null)learning.record(GuidedLessons.PLAYED);
   message("Playing at "+speed+" percent. "+plan.notice);
  }catch(Exception e){error(e.getMessage());}});}catch(Exception e){runOnUiThread(()->{if(request!=audioRequest||isFinishing()||isDestroyed())return;audioPreparing=false;error("Could not play this passage: "+e.getMessage());});}});
 }
 private boolean isActiveReadingPlayback(Reading target,long request){
  return request==audioRequest&&!isFinishing()&&!isDestroyed()&&reading==target&&page.equals("Reading");
 }
 private boolean followsPlayback(){return getSharedPreferences("options",0).getBoolean("followPlayback",false);}
 private void setFollowPlayback(boolean enabled){
  getSharedPreferences("options",0).edit().putBoolean("followPlayback",enabled).apply();
  message(enabled?"Follow playback on.":"Follow playback off.");
  focusAccessible(readingBraille?brailleMeasure:body);
 }
 private java.util.function.IntConsumer playbackFollower(Reading target,long request){
  return position->{
   if(!isActiveReadingPlayback(target,request)||!followsPlayback()||position<0||position>=target.positions.size()||position==target.current)return;
   target.current=position;
   View field=readingBraille?brailleMeasure:body;
   updatePosition(field!=null&&field.hasFocus());
  };
 }
 private void loopSettings(){loopSettings(null);}
 private void loopSettings(Reading.Passage passage){
  if(reading==null)return;LoopSettings saved=new LoopSettings();saved.startSpeed=getSharedPreferences("options",0).getInt("playbackSpeed",100);saved.targetSpeed=saved.startSpeed;
  saved.firstMeasure=reading.positions.get(reading.current).measure;saved.lastMeasure=saved.firstMeasure;
  try{String value=getSharedPreferences("practice-loops",0).getString(reading.id,"");if(!value.isEmpty())saved=LoopSettings.read(value);}catch(Exception ignored){}
  if(passage!=null){saved.firstMeasure=reading.positions.get(passage.first).measure;saved.lastMeasure=reading.positions.get(passage.last).measure;}
  screen("Loop measures");text("Loop measures",true);text("Repeat whole measures. Repetitions 0 continues until Stop. Equal starting and target speeds keep one speed. Count-in uses quarter-note clicks at the selected passage's opening tempo. Leaving Reading or the app stops music.",false);
  EditText first=field("First measure",saved.firstMeasure,false),last=field("Last measure",saved.lastMeasure,false),repeats=field("Repetitions, 0 for until Stop",String.valueOf(saved.repetitions),false);
  EditText start=field("Starting speed percent, 25 to 200",String.valueOf(saved.startSpeed),false),target=field("Target speed percent, at least starting speed",String.valueOf(saved.targetSpeed),false);
  EditText step=field("Increase speed by this percent",String.valueOf(saved.step),false),every=field("Repetitions before each speed increase",String.valueOf(saved.every),false),pause=field("Pause between repetitions in seconds, 0 to 60",String.valueOf(saved.pauseSeconds),false),count=field("Count-in quarter-note clicks each repetition, 0 to 16",String.valueOf(saved.countIn),false);
  Runnable store=()->{try{LoopSettings settings=new LoopSettings();settings.firstMeasure=first.getText().toString().trim();settings.lastMeasure=last.getText().toString().trim();settings.repetitions=Integer.parseInt(repeats.getText().toString().trim());settings.startSpeed=Integer.parseInt(start.getText().toString().trim());settings.targetSpeed=Integer.parseInt(target.getText().toString().trim());settings.step=Integer.parseInt(step.getText().toString().trim());settings.every=Integer.parseInt(every.getText().toString().trim());settings.pauseSeconds=Double.parseDouble(pause.getText().toString().trim());settings.countIn=Integer.parseInt(count.getText().toString().trim());settings.range(reading);if(!getSharedPreferences("practice-loops",0).edit().putString(reading.id,settings.json().toString()).commit())throw new IOException("Loop choices could not be saved. Your reading was kept.");}catch(NumberFormatException e){throw new IllegalArgumentException("Enter numbers in the repeat, speed, pause and count-in fields.");}catch(Exception e){throw new IllegalArgumentException(e.getMessage());}};
  button("Start loop",()->{store.run();reader();startSavedLoop();});button("Save loop settings and return",()->{store.run();reader();message("Loop settings saved. Control+X starts or stops the saved loop in Reading.");});if(getSharedPreferences("practice-loops",0).contains(reading.id))button("Clear saved loop",()->{
   if(!getSharedPreferences("practice-loops",0).edit().remove(reading.id).commit())throw new IllegalStateException("Could not clear the saved loop.");
   reader();message("Saved loop cleared.");
  });button("Return without changing loop settings",()->reader());finishScreen();first.requestFocus();
 }
 private void toggleLoop(){if(audioPreparing||music.isPlaying())stopMusic(true);else startSavedLoop();}
 private void startSavedLoop(){
  if(reading==null)return;final LoopSettings settings;final int[] range;
  try{String value=getSharedPreferences("practice-loops",0).getString(reading.id,"");if(value.isEmpty()){loopSettings();return;}settings=LoopSettings.read(value);range=settings.range(reading);}catch(Exception e){error(e.getMessage());return;}
  stopMusic(false);final long request=audioRequest;final Reading target=reading;final int sound=getSharedPreferences("options",0).getInt("playbackSound",2);audioPreparing=true;message("Preparing loop. Control D stops music.");
  audioWorker.execute(()->{try{ScoreAudio.Plan plan=ScoreAudio.load(sourceFor(target),target,range[0],range[1],settings.startSpeed);runOnUiThread(()->{if(!isActiveReadingPlayback(target,request))return;audioPreparing=false;try{
   java.util.function.IntConsumer follower=playbackFollower(target,request);
   music.loop(plan,sound,settings,finished->{if(isActiveReadingPlayback(target,request))message(finished);},follower);
   if(followsPlayback())updatePosition(true);
   if(learning!=null)learning.record(GuidedLessons.PLAYED|GuidedLessons.LOOP_STARTED);
   message("Looping measures "+settings.firstMeasure+" through "+settings.lastMeasure+", "+(settings.repetitions==0?"until Stop":settings.repetitions+" repetitions")+", starting at "+settings.startSpeed+" percent. Control D stops music.");
  }catch(Exception e){error(e.getMessage());}});}catch(Exception e){runOnUiThread(()->{if(request!=audioRequest||isFinishing()||isDestroyed())return;audioPreparing=false;error("Could not start the loop: "+e.getMessage());});}});
 }
 private void audioOptions(){
  screen("Sound and playback speed");text("Sound and playback speed",true);
  android.content.SharedPreferences options=getSharedPreferences("options",0);int chosenSound=options.getInt("playbackSound",2);final int[] sound={chosenSound};
  button("Sound: "+(chosenSound==0?"basic plucked tone":chosenSound==1?"basic soft tone":"instrument samples"),()->new AlertDialog.Builder(this).setTitle("Playback sound").setSingleChoiceItems(new String[]{"Basic plucked tone","Basic soft tone","Instrument samples"},sound[0],(d,which)->{sound[0]=which;options.edit().putInt("playbackSound",which).apply();d.dismiss();audioOptions();}).setNegativeButton("Cancel",null).show());
  String[] sampleNames={"From score","Piano","Acoustic guitar","Electric guitar","Acoustic bass","Violin","Viola","Cello","Harp","Choir voice","Flute"};int[] programs={-1,0,24,27,32,40,41,42,46,52,73};int currentProgram=options.getInt("sampleProgram",-1),selectedProgram=0;for(int index=0;index<programs.length;index++)if(programs[index]==currentProgram)selectedProgram=index;final int sampleChoice=selectedProgram;button("Sample instrument: "+sampleNames[sampleChoice],()->new AlertDialog.Builder(this).setTitle("Sample instrument").setSingleChoiceItems(sampleNames,sampleChoice,(d,index)->{options.edit().putInt("sampleProgram",programs[index]).apply();d.dismiss();audioOptions();}).setNegativeButton("Cancel",null).show());text("From score follows the instrument supplied in the file, separately for each composition part. If the file has no program, it uses piano. Imported drum parts use drum samples. Choose an instrument override if the file label is unsuitable. Samples improve timbre; expressive performance remains approximate. Basic sounds are available for a lighter playback option.",false);EditText speed=field("Playback speed percent, 25 to 200",String.valueOf(options.getInt("playbackSpeed",100)),false);speed.setInputType(InputType.TYPE_CLASS_NUMBER);
  button("Save speed and return",()->{try{int value=Integer.parseInt(speed.getText().toString().trim());if(value<25||value>200)throw new Exception();options.edit().putInt("playbackSpeed",value).apply();reader();updatePosition(true);}catch(Exception e){speed.setError("Enter a whole number from 25 to 200.");}});
  button("Return without changing speed",()->{reader();updatePosition(true);});finishScreen();
 }
 private void readingInformation(){
  stopMusic(false);
  if(reading==null)return;Reading expected=reading;
  String details=reading.musicIntroduction();
  if(!reading.openingFacts.isEmpty()&&!details.contains(reading.openingFacts))
   details+=(details.isEmpty()?"":"\n\n")+reading.openingFacts;
  AlertDialog dialog = new AlertDialog.Builder(this)
   .setTitle("Reading information")
   .setMessage(details)
   .setPositiveButton("Close", null).create();
  dialog.setOnKeyListener((d, key, event) -> {
   if (!isReadingReturnKey(event)) return false;
   if (event.getAction() == KeyEvent.ACTION_DOWN &&
       shortcutPresses.accept(key, event.getDownTime(), event.getEventTime(), event.getRepeatCount())) {
    consumedShortcutKeys.add(key);
    dialog.dismiss();
   }
   return true;
  });
  dialog.setOnDismissListener(d -> {
   if (reading == expected && page.equals("Reading") && !isDestroyed() && !isFinishing()) updatePosition(true);
  });
  dialog.show();
 }
 private void prepareReadingPresentation(Reading target){
  if(target.presentationVersion>=ScorePracticeText.VERSION||!(ScorePracticeText.supported(target.originalName)||target.originalName.toLowerCase(Locale.ROOT).endsWith(".txt"))||!presentationsPending.add(target.id))return;
  presentationWorker.execute(()->{try{
   byte[] original=sourceFor(target);Reading fresh=null;
   for(Reading candidate:loadReading(original,target.originalName))if(candidate.id.equals(target.id)){fresh=candidate;break;}
   final Reading formatted=fresh;
   runOnUiThread(()->{presentationsPending.remove(target.id);if(isDestroyed()||isFinishing()||!isTemporary(target)&&!library.contains(target))return;
    if(formatted==null){if(reading==target&&page.equals("Reading")){updatePosition(false);message("This saved score could not be refreshed. Its original reading and notes are kept.");}return;}
    int previousVersion=target.presentationVersion;
    if(ScorePracticeText.apply(target,formatted)){
     if(!isTemporary(target))try{write(new File(getFilesDir(),target.id+".json"),target.json().toString().getBytes(StandardCharsets.UTF_8));}
     catch(Exception e){target.presentationVersion=previousVersion;if(reading==target&&page.equals("Reading"))message("The cleaner reading is shown, but could not be saved yet. Open it again to retry.");}
     if(reading==target&&page.equals("Reading"))updatePosition(hasWindowFocus()&&(goToDialog==null||!goToDialog.isShowing())&&(learning==null||!learning.keepLessonFocus()));
    }else if(reading==target&&page.equals("Reading")){updatePosition(false);message("This saved score could not be refreshed. Its original reading and notes are kept.");}
   });
  }catch(Exception e){runOnUiThread(()->{presentationsPending.remove(target.id);if(!isDestroyed()&&!isFinishing()&&reading==target){if(page.equals("Reading"))updatePosition(false);message("This reading remains available. Its shorter display could not be prepared; the original, notes and bookmarks were kept.");}});}});
 }
 private void updatePosition(boolean focus){
  Reading.Position p=reading.positions.get(reading.current);
  location.setText(p.label()+(p.bookmark?". Bookmarked":""));
  if(readingBraille){
   if(brailleMeasures==null)return;
   if(p.measureIndex>=0&&p.measureIndex<brailleMeasures.size()){
    if(shownBrailleMeasure!=p.measureIndex){
     String cells=brailleMeasures.get(p.measureIndex);
     replaceBrailleMeasure(cells);
     shownBrailleMeasure=p.measureIndex;
     if(focus)refreshReadingFocus();
    }else if(focus&&getCurrentFocus()!=brailleMeasure)refreshReadingFocus();
    return;
   }
   reportBrailleFailure("This measure could not be located in the MusicXML.");
   return;
  }
  body.setText(reading.currentText());
  if(focus)refreshReadingFocus();
 }

 private TextView createBrailleMeasure(){
  TextView measure=new TextView(this);
  measure.setId(View.generateViewId());
  measure.setSingleLine(false);
  measure.setHorizontallyScrolling(true);
  measure.setTextIsSelectable(true);
  measure.setFocusable(true);
  measure.setScreenReaderFocusable(true);
  measure.setGravity(Gravity.TOP|Gravity.START);
  measure.setTextSize(20);
  measure.setTypeface(android.graphics.Typeface.MONOSPACE);
  measure.setPadding(0,dp(6),0,dp(6));
  return measure;
 }

 private void replaceBrailleMeasure(String cells){
  // A new accessibility node gives the display fresh cells at the start of each measure.
  TextView prior=brailleMeasure;
  TextView replacement=createBrailleMeasure();
  replacement.setText(cells,TextView.BufferType.SPANNABLE);
  prior.performAccessibilityAction(AccessibilityNodeInfo.ACTION_CLEAR_ACCESSIBILITY_FOCUS,null);
  brailleMeasure=replacement;
  braillePanel.removeView(prior);
  braillePanel.addView(replacement,0,new LinearLayout.LayoutParams(-1,-2));
  focusOrder.set(focusOrder.indexOf(prior),replacement);
  linkFocusOrder();
 }

 private void toggleReadingBraille(){
  if(readingBraille){showReadingText(true);return;}
  if(!ComposerXmlImport.supports(reading.originalName)){
   message("Experimental Braille music view needs a Reading opened from supported MusicXML.");
   return;
  }
  readingBraille=true;
  brailleViewButton.setText("Return to text reading");
  if(brailleSource==reading&&brailleMeasures!=null){showReadingBraille();return;}
   message("Preparing experimental Braille music for this part.");
  Reading expected=reading;
  TextView expectedBody=body;
  int request=++brailleRequest;
  presentationWorker.execute(()->{
   try{
    List<String> measures=PianoBrailleTranscription.liveMeasures(sourceFor(expected),expected.originalName,expected.sourceTrackIndex);
    runOnUiThread(()->{
     if(!currentBrailleRequest(expected,expectedBody,request))return;
     brailleSource=expected;
     brailleMeasures=measures;
     showReadingBraille();
    });
   }catch(Exception failure){
    runOnUiThread(()->{
     if(!currentBrailleRequest(expected,expectedBody,request))return;
     reportBrailleFailure(failure.getMessage());
    });
   }
  });
 }

 private boolean currentBrailleRequest(Reading expected,TextView expectedBody,int request){
  return !isDestroyed()&&!isFinishing()&&page.equals("Reading")&&reading==expected&&body==expectedBody
   &&readingBraille&&brailleRequest==request;
 }

 private void showReadingBraille(){
  shownBrailleMeasure=-1;
  body.setVisibility(View.GONE);
  braillePanel.setVisibility(View.VISIBLE);
  brailleMeasureControls.setVisibility(View.VISIBLE);
  previousReadingMeasure.setVisibility(View.GONE);
  nextReadingMeasure.setVisibility(View.GONE);
  message("");
  updatePosition(true);
 }

 private void reportBrailleFailure(String detail){
  showReadingText(false);
  AlertDialog dialog=new AlertDialog.Builder(this).setTitle("Braille music could not open")
   .setMessage(detail==null||detail.isEmpty()?"The Braille transcription could not be prepared for this part.":detail)
   .setPositiveButton("Return to reading",null).create();
  dialog.setOnDismissListener(ignored->{
   if(!isDestroyed()&&!isFinishing()&&page.equals("Reading"))updatePosition(true);
  });
  dialog.show();
 }

 private void showReadingText(boolean focus){
  readingBraille=false;
  brailleRequest++;
  shownBrailleMeasure=-1;
   if(brailleViewButton!=null)brailleViewButton.setText("Show experimental Braille music");
  if(brailleMeasureControls!=null)brailleMeasureControls.setVisibility(View.GONE);
  if(braillePanel!=null)braillePanel.setVisibility(View.GONE);
  previousReadingMeasure.setVisibility(View.VISIBLE);
  nextReadingMeasure.setVisibility(View.VISIBLE);
  body.setVisibility(View.VISIBLE);
  linkFocusOrder();
  message("");
  updatePosition(focus);
 }
 private void refreshReadingFocus(){
  if(helpOpen)return;
  if(readingBraille&&(brailleMeasure==null||!brailleMeasure.isShown()))return;
  final TextView target=readingBraille?brailleMeasure:body;
  final Reading expected=reading;final int at=reading.current;final long version=++readingRefreshVersion;
  // Requesting focus on an already focused node is a no-op. Clear and restore it
  // after layout so a Braille screen reader retrieves the newly changed text.
  target.performAccessibilityAction(AccessibilityNodeInfo.ACTION_CLEAR_ACCESSIBILITY_FOCUS,null);
  if(target.getText() instanceof android.text.Spannable)android.text.Selection.setSelection((android.text.Spannable)target.getText(),0);
  target.scrollTo(0,0);
  AccessibilityManager accessibility=getSystemService(AccessibilityManager.class);
  if(accessibility!=null&&accessibility.isEnabled()){
   AccessibilityEvent changed=new AccessibilityEvent(AccessibilityEvent.TYPE_WINDOW_CONTENT_CHANGED);
   changed.setContentChangeTypes(AccessibilityEvent.CONTENT_CHANGE_TYPE_TEXT);
   target.sendAccessibilityEventUnchecked(changed);
  }
  target.post(()->{
   if(readingRefreshVersion!=version||!page.equals("Reading")||!target.isShown()||reading!=expected||isFinishing()||isDestroyed()||(goToDialog!=null&&goToDialog.isShowing()))return;
   if(readingBraille?reading.positions.get(at).measureIndex!=shownBrailleMeasure:reading.current!=at)return;
   target.requestFocus();
   target.requestRectangleOnScreen(new android.graphics.Rect(0,0,target.getWidth(),Math.min(target.getHeight(),dp(72))),true);
   target.performAccessibilityAction(AccessibilityNodeInfo.ACTION_ACCESSIBILITY_FOCUS,null);
  });
 }
 private void moveToMusicBoundary(boolean end){int target=reading.musicBoundary(end);if(target==reading.current){stopMusic(false);updatePosition(true);}else move(target);}
 private void move(int index){stopMusic(false);if(index<0||index>=reading.positions.size()){message(index<0?"Beginning of reading.":"End of reading.");return;}if(index==reading.current){message("No further position in that direction.");return;}int previous=reading.current;reading.current=index;if(!save()){reading.current=previous;return;}updatePosition(true);}
 private void goTo(){
  stopMusic(false);
  GoTrace trace=new GoTrace();goTrace=trace;
  screen("Go to measure and beat");screenHelpAdded=true;text("Go to measure and beat",true);
  TextView label=text("Destination",false);
  GoInputProbe destination=new GoInputProbe(this,"Destination",trace::record);
  destination.setId(View.generateViewId());label.setLabelFor(destination.getId());
  destination.setHint("4 or 4 3 or 4 3.25");destination.setSingleLine(true);
  destination.setImeOptions(android.view.inputmethod.EditorInfo.IME_ACTION_GO|android.view.inputmethod.EditorInfo.IME_FLAG_NO_EXTRACT_UI);
  column.addView(destination,new LinearLayout.LayoutParams(-1,dp(52)));focusOrder.add(destination);trace.destination=destination;
  boolean[] completed={false},downSeen={false};ShortcutPresses enterPresses=new ShortcutPresses();long[] lastEnterAt={Long.MIN_VALUE},lastUp={Long.MIN_VALUE,Long.MIN_VALUE};
  Runnable go=()->goToTarget(destination,trace,completed);
  Button goButton=button("Go",()->{trace.click();go.run();});
  button("Return to reading",this::returnToReadingOrLibrary);
  finishScreen();
  destination.setNextFocusForwardId(goButton.getId());
  destination.setAccessibilityTraversalBefore(goButton.getId());goButton.setAccessibilityTraversalAfter(destination.getId());
  destination.setOnFocusChangeListener((v,focused)->trace.record("Destination input focus "+focused));
  destination.addTextChangedListener(new android.text.TextWatcher(){public void beforeTextChanged(CharSequence s,int start,int count,int after){}public void onTextChanged(CharSequence s,int start,int before,int count){}public void afterTextChanged(android.text.Editable s){trace.record("Destination text now "+GoTrace.value(destination));}});
  destination.setOnEditorActionListener((v,action,event)->{
   boolean enter=event!=null?event.getKeyCode()==KeyEvent.KEYCODE_ENTER||event.getKeyCode()==KeyEvent.KEYCODE_NUMPAD_ENTER:action==android.view.inputmethod.EditorInfo.IME_NULL||action==android.view.inputmethod.EditorInfo.IME_ACTION_GO||action==android.view.inputmethod.EditorInfo.IME_ACTION_DONE||action==android.view.inputmethod.EditorInfo.IME_ACTION_NEXT;
   if(!enter)return false;
   trace.enter("editor action "+action+(event==null?" without key event":" with "+KeyEvent.keyCodeToString(event.getKeyCode())));
   return submitGoEnter(destination,event,enterPresses,downSeen,lastEnterAt,lastUp,go,trace);
  });
  destination.setOnKeyListener((view,key,event)->{
   if(key!=KeyEvent.KEYCODE_ENTER&&key!=KeyEvent.KEYCODE_NUMPAD_ENTER)return false;
   trace.enter("key "+KeyEvent.keyCodeToString(key));
   return submitGoEnter(destination,event,enterPresses,downSeen,lastEnterAt,lastUp,go,trace);
  });
  focusAccessible(destination);
 }
 private boolean submitGoEnter(EditText destination,KeyEvent event,ShortcutPresses presses,boolean[] downSeen,long[] lastEnterAt,long[] lastUp,Runnable go,GoTrace trace){
  if(event!=null&&event.getAction()==KeyEvent.ACTION_UP){
   long now=SystemClock.uptimeMillis();if(lastUp[0]==event.getEventTime()&&lastUp[1]!=Long.MIN_VALUE&&now-lastUp[1]>=0&&now-lastUp[1]<100)return true;
   lastUp[0]=event.getEventTime();lastUp[1]=now;presses.released(event.getKeyCode());if(downSeen[0]){downSeen[0]=false;return true;}
  }
  if(Reading.normalizeGoText(destination.getText().toString()).isEmpty())return false;
  if(event!=null){
   if(event.isCtrlPressed()||event.isAltPressed()||event.isShiftPressed())return true;
   if(event.getAction()==KeyEvent.ACTION_DOWN){if(!presses.accept(event.getKeyCode(),event.getDownTime(),event.getEventTime(),event.getRepeatCount()))return true;downSeen[0]=true;}
   else if(event.getAction()!=KeyEvent.ACTION_UP)return true;
  }
  long now=SystemClock.uptimeMillis();
  if(lastEnterAt[0]!=Long.MIN_VALUE&&now-lastEnterAt[0]>=0&&now-lastEnterAt[0]<100)return true;
  lastEnterAt[0]=now;trace.enterSubmits++;go.run();return true;
 }
 private void goToTarget(EditText destination,GoTrace trace,boolean[] completed){
  if(completed[0]||!page.equals("Go to measure and beat")||reading==null)return;
  GoDestination.Result result=GoDestination.resolve(reading,destination.getText().toString());
  if(!result.found()){trace.outcome=result.message;trace.record("Go rejected: "+result.message);destination.setError(result.message);return;}
  int previous=reading.current;reading.current=result.target;
  if(!save()){reading.current=previous;trace.outcome="The reading position could not be saved.";return;}
  completed[0]=true;trace.outcome="Reached "+reading.positions.get(result.target).label()+".";
  trace.record("Go resolved position "+result.target);reader();refreshReadingFocus();
 }
 private void editNote(boolean general){generalEditor=general;editingPosition=reading.positions.get(reading.current);Reading.Position target=editingPosition;screen(general?"General practice notes":"Position practice note");editingPosition=target;text(general?"General practice notes":"Practice note for "+target.label(),true);editingNote=field("Write your practice note",general?reading.generalNote:target.note,true);text(isTemporary(reading)?"This note stays only in the temporary session until you choose Save this reading to Your readings. Export practice notes to make a separate copy.":"Save keeps this note on this device. Export practice notes to make a separate copy.",false);button("Save note and return",()->{if(saveEditor())reader();});finishScreen();editingNote.requestFocus();}
 private boolean saveEditor(){if(editingNote==null||reading==null)return true;String value=editingNote.getText().toString();if(generalEditor)reading.generalNote=value;else editingPosition.note=value;return save();}
 private boolean saveReading(Reading target){if(target==null||isTemporary(target))return true;if(!library.contains(target)){error("This reading is no longer in Your readings. Nothing was saved.");return false;}try{write(new File(getFilesDir(),target.id+".json"),target.json().toString().getBytes(StandardCharsets.UTF_8));return true;}catch(Exception e){error("Your change could not be saved. Keep this screen open and try again. "+e.getMessage());return false;}}
 private boolean save(){return saveReading(reading);}
 private boolean changeBookmark(int index,boolean marked){
  Reading.Position p=reading.positions.get(index);
  boolean wasMarked=p.bookmark;long order=p.bookmarkOrder;
  reading.setBookmark(index,marked);
  if(save())return true;
  p.bookmark=wasMarked;p.bookmarkOrder=order;return false;
 }
 private void toggleBookmark(){
  boolean marked=!reading.positions.get(reading.current).bookmark;
  if(!changeBookmark(reading.current,marked))return;
  updatePosition(false);
  message(!marked?"Bookmark removed.":isTemporary(reading)?"Bookmark kept for this session. Save the reading to keep it later.":"Bookmark saved.");
 }
 private void goRecentBookmark(){
  int index=reading.mostRecentBookmark();
  if(index<0){message("There are no saved bookmarks in this reading.");return;}
  if(!page.equals("Reading"))selectSavedPosition(index);
  else if(index==reading.current)updatePosition(true);
  else move(index);
 }
 private void bookmarks(){
  screen("Bookmarks and notes");text("Bookmarks and practice notes",true);
  if(reading.mostRecentBookmark()>=0)button("Go to most recent bookmark",this::goRecentBookmark);
  boolean any=false;
  for(int i=0;i<reading.positions.size();i++){
   Reading.Position p=reading.positions.get(i);
   if(!p.bookmark&&p.note.isEmpty())continue;
   any=true;final int at=i;
   button(p.label()+(p.bookmark?", bookmark":"")+(p.note.isEmpty()?"":", note"),()->selectSavedPosition(at));
   if(p.bookmark)button("Remove bookmark at "+p.label(),()->{
    if(!changeBookmark(at,false))return;
    bookmarks();message("Bookmark removed at "+p.label()+".");
   });
  }
  if(!any)text("No bookmarks or position notes yet.",false);
  button("Return to reading",this::returnToReadingOrLibrary);finishScreen();
 }
 private void showText(String title,String content){screen(title);text(title,true);readable(content);button("Return to reading",this::returnToReadingOrLibrary);finishScreen();}
 private void ask(){
  screen("Ask ChatGPT");text("Ask ChatGPT",true);
  conversation.bind(questionSessionKey());
  String route=selectedConnection();text(route.equals(QuestionEntry.API)?"Connection: API key.":"Connection: ChatGPT plan.",false);
  if(!questionError.isEmpty())readable(questionError);else if(!connectionNotice.isEmpty())readable(connectionNotice);
  if(requesting)text("A request is running. You can edit the next question; sending waits until it finishes or is cancelled.",false);
  if(reading!=null)text("Music included: whole open piece, selected part. Current place: "+reading.positions.get(reading.current).label()+".",false);
  text(conversation.size()==0?"New conversation. Every question includes the whole open piece.":"Follow-up conversation: "+conversation.size()+" completed exchange(s) included with the whole open piece.",false);
  questionEditor=field("Question",questionDraft,false);EditText q=questionEditor;q.setImeOptions(android.view.inputmethod.EditorInfo.IME_ACTION_SEND|android.view.inputmethod.EditorInfo.IME_FLAG_NO_EXTRACT_UI);
  q.setOnEditorActionListener((v,action,event)->{
   boolean enter=action==android.view.inputmethod.EditorInfo.IME_ACTION_SEND||action==android.view.inputmethod.EditorInfo.IME_ACTION_GO||action==android.view.inputmethod.EditorInfo.IME_ACTION_DONE||event!=null&&event.getKeyCode()==KeyEvent.KEYCODE_ENTER;
   boolean hasText=!q.getText().toString().trim().isEmpty();if(!enter||!hasText)return false;
   if(QuestionEntry.enter(hasText,event!=null,event==null||event.getAction()==KeyEvent.ACTION_DOWN,event==null?0:event.getRepeatCount(),event!=null&&(event.isCtrlPressed()||event.isAltPressed()||event.isShiftPressed()),true))sendDraft(q.getText().toString());return true;
  });
  button("Send",()->sendDraft(q.getText().toString()));button("Connection",this::chatGPTSettings);
  button("Start a new conversation",()->{if(requesting){message("Finish or cancel the current request first.");return;}conversation.clear();questionDraft="";q.setText("");questionError="";ask();});
  if(new File(getFilesDir(),"latest-answer.txt").exists())button("Last answer",this::recentAnswer);
  button(reading==null?"Return to library":"Return to reading",this::returnToReadingOrLibrary);finishScreen();focusAccessible(q);
  if(!questionError.isEmpty())message(questionError);
 }
 private String selectedConnection(){String selected=getSharedPreferences("options",0).getString("questionConnection",QuestionEntry.CHATGPT);return selected.equals(QuestionEntry.API)?QuestionEntry.API:QuestionEntry.CHATGPT;}
 private void sendDraft(String question){
  if(requesting||checkingConnection){message("Wait for the current request or connection check to finish.");return;}
  if(reading!=null&&ScorePracticeText.supported(reading.originalName)&&reading.presentationVersion<ScorePracticeText.VERSION){message("The complete score and string-fret details are still being prepared. Wait a moment, then Send again. Nothing was sent.");return;}
  try{QuestionEntry.Draft draft=QuestionEntry.prepare(selectedConnection(),reading,question,QuestionContext.WHOLE,"","");questionDraft=draft.question;questionError="";
   if(draft.route.equals(QuestionEntry.API)){if(!new DeviceKeyStore(this).hasKey()){questionError="Choose API key settings in Connection to add your key.";chatGPTSettings();return;}sendQuestion(conversation.prepare(questionSessionKey(),draft.question,draft.request));}
   else{ChatGPTAuth.Account a=accounts().active();if(a==null||!a.signedIn()||!a.permitted()){questionError="Continue with ChatGPT in Connection before sending through your plan.";chatGPTSettings();return;}sendChatGPTQuestion(conversation.prepare(questionSessionKey(),draft.question,draft.request));}
  }catch(Exception e){questionError=e.getMessage();if(questionEditor!=null){questionEditor.setError(questionError);focusAccessible(questionEditor);}else message(questionError);}
 }
 private void questionFailed(Exception failure,String question){
  requesting=false;questionError=failure instanceof ChatGPTClient.Failure?((ChatGPTClient.Failure)failure).details():failure.getMessage();if(questionError==null)questionError="The question did not finish. Your question was kept.";
  if(isDestroyed()||isFinishing())return;
  if(page.equals("Waiting for ChatGPT")||page.equals("Waiting for ChatGPT plan answer")){questionDraft=question;ask();}else message("Question failed. Control+Q opens the saved question and error.");
 }



 private void returnToReadingOrLibrary(){if(reading==null)home();else if(page.equals("Go to measure and beat")){reader();refreshReadingFocus();}else{reader();updatePosition(true);}}
 private ChatGPTAccounts accounts()throws Exception{return new ChatGPTAccounts(getApplicationContext());}
 private String questionSessionKey(){String identity="";if(selectedConnection().equals(QuestionEntry.CHATGPT))try{ChatGPTAuth.Account a=accounts().active();if(a!=null)identity=a.client;}catch(Exception ignored){}return (reading==null?"library":reading.id)+"/"+selectedConnection()+"/"+identity;}
 private void openUrl(String url){try{startActivity(new Intent(Intent.ACTION_VIEW,Uri.parse(url)));}catch(ActivityNotFoundException e){error("No app could open this page. Your reading and question have been kept.");}}
 private void returnFromChatGPTSettings(){ask();}
 private void chatGPTSettings(){
  if(requesting){message("Finish or cancel the current request before changing its connection.");return;}
  screen("AI connection");text("Connection",true);
  TextView connectionReport=questionError.isEmpty()?null:readable(questionError);
  RadioGroup choices=new RadioGroup(this);choices.setOrientation(RadioGroup.VERTICAL);RadioButton plan=new RadioButton(this),api=new RadioButton(this);plan.setId(View.generateViewId());api.setId(View.generateViewId());plan.setText("ChatGPT plan");api.setText("API key");plan.setMinHeight(dp(52));api.setMinHeight(dp(52));choices.addView(plan);choices.addView(api);column.addView(choices);focusOrder.add(plan);focusOrder.add(api);choices.check(selectedConnection().equals(QuestionEntry.API)?api.getId():plan.getId());
  choices.setOnCheckedChangeListener((group,id)->{getSharedPreferences("options",0).edit().putString("questionConnection",id==api.getId()?QuestionEntry.API:QuestionEntry.CHATGPT).apply();questionError="";chatGPTSettings();});
  if(selectedConnection().equals(QuestionEntry.API)){
   text(new DeviceKeyStore(this).hasKey()?"API key saved on this device. Model: "+getSharedPreferences("options",0).getString("model","gpt-6.1-sol"):"No API key saved.",false);text("This selected connection uses your API account and may incur API charges. It is never selected as a fallback.",false);button("API key settings",this::apiSettings);
  }else try{
   ChatGPTAuth.Account account=accounts().active();
   if(account==null||!account.signedIn()||!account.permitted()){text("Sign in and allow your eligible ChatGPT plan. A browser login alone does not confirm the connection.",false);button("Continue with ChatGPT",()->startChatGPTSignIn(account));}
   else{text("Using ChatGPT plan. "+(account.model.isEmpty()?"An available model will be selected when you first send.":"Model: "+getSharedPreferences("chatgpt-display",0).getString(account.client,account.model)),false);button("Choose model",this::loadChatGPTModels);button("Account options",this::accountOptions);}
   button("Manage ChatGPT usage",()->openUrl("https://chatgpt.com/settings/usage"));
  }catch(Exception e){text("The saved connection could not be read. Existing connection files were kept.",false);}
  button("Check connection",this::checkAIConnection);if(composerConnection)button("Return to composition",()->{composerConnection=false;composer.restore();});button("Return to question",this::ask);finishScreen();focusAccessible(connectionReport!=null?connectionReport:selectedConnection().equals(QuestionEntry.API)?api:plan);
 }
 private void accountOptions(){
  screen("ChatGPT account settings");text("Account options",true);button("Choose a saved account",this::chooseChatGPTAccount);button("Use a different account",()->startChatGPTSignIn(null));button("Sign out",this::signOutChatGPT);button("Return to connection",this::chatGPTSettings);finishScreen();
 }
 private void checkAIConnection(){
  if(requesting||checkingConnection)return;checkingConnection=true;message("Checking Android's connection to the sign-in and answer services. No question or credentials are sent.");
  final LinearLayout expected=column;worker.execute(()->{String report=deviceOnline.check();runOnUiThread(()->{checkingConnection=false;if(isDestroyed()||isFinishing())return;questionError=report;if(column==expected){chatGPTSettings();message("Connection check finished.");}});});
 }
 private void chooseChatGPTAccount(){try{
  ArrayList<ChatGPTAuth.Account> rows=accounts().all();if(rows.isEmpty()){message("No ChatGPT accounts saved yet. Choose Continue with ChatGPT.");return;}
  String[] names=new String[rows.size()];for(int i=0;i<rows.size();i++)names[i]=rows.get(i).label()+(rows.get(i).signedIn()?"":". Signed out");
  new AlertDialog.Builder(this).setTitle("Choose a ChatGPT account").setItems(names,(d,which)->{
   ChatGPTAuth.Account a=rows.get(which);if(!a.signedIn()){startChatGPTSignIn(a);return;}
   try{accounts().put(a,true);chatGPTSettings();if(a.permitted())loadChatGPTModels();}catch(Exception e){error("Could not select that saved account. The previous selection was kept.");}
  }).setNegativeButton("Cancel",null).show();
 }catch(Exception e){error("Could not read saved ChatGPT accounts.");}}
 private void startChatGPTSignIn(ChatGPTAuth.Account previous){
  if(requesting||busy){message("Finish the current request or import first.");return;}
  try{signIn=signInSession();ChatGPTAccounts saved=accounts();if(previous==null)previous=saved.pendingRegistration();
   retainedQuestionDraft=questionEditor==null?questionDraft:questionEditor.getText().toString();questionDraft=retainedQuestionDraft;
   signInTemporaryReading=isTemporary(reading)?reading:null;signInTemporarySource=signInTemporaryReading==null?null:temporarySource;
   String url=signIn.start(saved.host(),previous);requesting=true;showSignIn();startForegroundService(new Intent(this,ChatGPTSignInService.class));startActivity(new Intent(Intent.ACTION_VIEW,Uri.parse(url)));
  }catch(Exception e){if(signIn!=null)signIn.cancel();requesting=false;questionError="Could not open sign-in. Your question was kept. "+signInMessage(e);ask();}
 }
 private SignInSession signInSession(){synchronized(MainActivity.class){
  if(retainedSignIn==null){Context app=getApplicationContext();ChatGPTAuth auth=new ChatGPTAuth(new DeviceOnline(app)::open);
   retainedSignIn=new SignInSession(auth,new SignInSession.Store(){
    public void registered(String client)throws Exception{new ChatGPTAccounts(app).registered(client);}
    public void connected(ChatGPTAuth.Account account)throws Exception{new ChatGPTAccounts(app).put(account,true);app.getSharedPreferences("options",0).edit().putString("questionConnection",QuestionEntry.CHATGPT).commit();}
    public void pending(boolean value){app.getSharedPreferences("chatgpt-device",0).edit().putBoolean("signInPending",value).commit();}
   },Executors.newSingleThreadExecutor());
  }return retainedSignIn;
 }}
 static SignInSession currentSignInSession(){synchronized(MainActivity.class){return retainedSignIn;}}
 private static boolean isSignInReturn(Intent intent){Uri uri=intent==null?null:intent.getData();return uri!=null&&"speaktab-practice".equals(uri.getScheme())&&"signin-return".equals(uri.getHost());}
 private void showSignIn(){screen("ChatGPT sign-in");text("ChatGPT sign-in",true);signInStatus=readable(signIn.status().message);text("Complete sign-in and allow plan usage in the browser. On the SpeakTab return page, activate Return to SpeakTab. Returning does not itself prove a connection; this screen waits for verification. No question is sent by signing in.",false);button("Cancel sign-in and return",()->{signIn.cancel();refreshSignIn(true);});finishScreen();focusAccessible(signInStatus);refreshSignIn(false);}
 private void refreshSignIn(boolean returned){
  signInHandler.removeCallbacks(signInPoll);if(signIn==null||isDestroyed()||isFinishing())return;SignInSession.Status state=signIn.status();
  if(state.running){requesting=true;if(page.equals("ChatGPT sign-in")){if(signInStatus!=null&&!signInStatus.getText().toString().equals(state.message))signInStatus.setText(state.message);signInHandler.postDelayed(signInPoll,500);}return;}
  if(state.version>handledSignIn){handledSignIn=state.version;requesting=false;signInTemporaryReading=null;signInTemporarySource=null;connectionNotice=state.success?state.message:"";questionError=state.success?"":state.message;
   if(page.equals("ChatGPT sign-in")||returned){ask();message(state.message);}else message(state.message);
  }else if(returned){requesting=false;try{ChatGPTAuth.Account a=accounts().active();connectionNotice=a!=null&&a.signedIn()&&a.permitted()?"ChatGPT connected. Plan permission is enabled.":"";if(connectionNotice.isEmpty())questionError="The browser returned, but no verified ChatGPT connection is saved. Continue with ChatGPT in Connection and complete permission.";}catch(Exception e){questionError="The saved ChatGPT connection could not be read.";}ask();}
 }
 private String signInMessage(Exception e){if(e instanceof ChatGPTAuth.Failure||e instanceof java.io.IOException)return e.getMessage();return "ChatGPT sign-in could not be verified. Check your connection and the device date, then try again. Your existing account was kept.";}
 private ChatGPTAuth.Account usableChatGPTAccount()throws Exception{
  ChatGPTAuth.Account a=accounts().active();if(a==null||!a.signedIn()||!a.permitted())throw new IOException("Choose Continue with ChatGPT in Connection first. No API key is required.");
  if(a.expiresAt-System.currentTimeMillis()<60000){
   try{a=chatGPTAuth.refresh(a);accounts().put(a,true);}catch(ChatGPTAuth.Failure e){if(e.unusable()){a.clearTokens();accounts().put(a,true);}throw e;}
  }if(!a.permitted())throw new IOException("ChatGPT plan permission is no longer enabled. Choose Continue with ChatGPT in settings.");return a;
 }
 private void loadChatGPTModels(){
  if(requesting)return;requesting=true;chatGPTAuth.begin();chatGPT.begin();message("Loading models available to your ChatGPT account.");
  worker.execute(()->{try{
   ChatGPTAuth.Account a=usableChatGPTAccount();ArrayList<ChatGPTClient.Model> models=chatGPT.models(a.access);
   runOnUiThread(()->{requesting=false;if(isDestroyed()||isFinishing())return;if(models.isEmpty()){error("This account returned no available models. Its connection was kept. Check plan permission in Connection.");return;}
    String[] names=new String[models.size()];int initial=0;boolean existing=false;for(int i=0;i<models.size();i++){names[i]=models.get(i).name;if(models.get(i).slug.equals(a.model)){initial=i;existing=true;}}
    if(!existing&&!a.model.isEmpty()){try{a.model="";accounts().put(a,true);}catch(Exception e){error("Could not update the model choice.");return;}}
    final int[] chosen={initial};new AlertDialog.Builder(this).setTitle("Choose ChatGPT model").setSingleChoiceItems(names,initial,(d,which)->chosen[0]=which).setPositiveButton("Use selected model",(d,w)->{try{ChatGPTClient.Model model=models.get(chosen[0]);a.model=model.slug;accounts().put(a,true);getSharedPreferences("chatgpt-display",0).edit().putString(a.client,model.name).apply();chatGPTSettings();message("Model selected. Return to the question and press Send or Enter.");}catch(Exception e){error("Could not save this model selection.");}}).setNegativeButton("Cancel",null).show();
   });
  }catch(Exception e){runOnUiThread(()->{requesting=false;if(!isDestroyed()&&!isFinishing())error(e instanceof ChatGPTClient.Failure?((ChatGPTClient.Failure)e).details():signInMessage(e));});}});
 }
 private void signOutChatGPT(){
  if(requesting)return;try{ChatGPTAuth.Account a=accounts().active();if(a==null)return;requesting=true;chatGPTAuth.begin();message("Signing out of this ChatGPT connection.");
   worker.execute(()->{boolean revoked=true;try{chatGPTAuth.revoke(a);}catch(Exception ignored){revoked=false;}final boolean confirmed=revoked;
    runOnUiThread(()->{requesting=false;if(isDestroyed()||isFinishing())return;try{a.clearTokens();accounts().put(a,true);chatGPTSettings();message(confirmed?"Signed out. Readings, notes and saved account identity kept.":"Signed out on this device. Remote sign-out was not confirmed. You can disconnect SpeakTab in ChatGPT Settings, Security and login, Sign in with ChatGPT.");}catch(Exception e){error("Could not clear the local ChatGPT connection. Please try signing out again.");}});
   });
  }catch(Exception e){requesting=false;error("Could not read the ChatGPT connection.");}
 }
 private void sendChatGPTQuestion(QuestionConversation.Pending pending){String question=pending.question;
  if(requesting)return;final Reading target=reading;final int at=target==null?0:target.current;requesting=true;chatGPT.begin();chatGPTAuth.begin();screen("Waiting for ChatGPT plan answer");text("Using ChatGPT plan",true);
  TextView reply=readable("Sending question. The completed answer appears here.");button("Cancel",()->{chatGPT.cancel();chatGPTAuth.cancel();message("Cancellation requested.");});button("Return to reading or library",this::returnToReadingOrLibrary);finishScreen();
  worker.execute(()->{try{ChatGPTAuth.Account account=usableChatGPTAccount();if(account.model.isEmpty()){ArrayList<ChatGPTClient.Model> models=chatGPT.models(account.access);if(models.isEmpty())throw new IOException("Your ChatGPT account returned no available models. Check Connection.");account.model=models.get(0).slug;accounts().put(account,true);getSharedPreferences("chatgpt-display",0).edit().putString(account.client,models.get(0).name).apply();}
   final long[] last={0};String answer=chatGPT.ask(account.access,account.model,pending.input,partial->{long now=System.currentTimeMillis();if(now-last[0]<400)return;last[0]=now;runOnUiThread(()->{if(page.equals("Waiting for ChatGPT plan answer")&&!isDestroyed()&&!isFinishing())reply.setText(partial);});});
   conversation.complete(pending,answer);
   String report="Question:\n"+question+"\n\n"+(target==null?"":target.title+"\n"+target.positions.get(at).label()+"\n\n")+"Answer from ChatGPT:\n"+answer;write(new File(getFilesDir(),"latest-answer.txt"),report.getBytes(StandardCharsets.UTF_8));
   runOnUiThread(()->{requesting=false;if(questionEditor==null&&questionDraft.equals(question))questionDraft="";lastQuestion=question;lastAnswer=answer;answerReading=target;answerPosition=at;questionError="";if(isDestroyed()||isFinishing())return;if(page.equals("Waiting for ChatGPT plan answer")&&!helpOpen)answerScreen(report);else message("Answer ready. Open Ask ChatGPT, then Last answer.");});
  }catch(Exception e){runOnUiThread(()->questionFailed(e,question));}});
 }

 private void apiSettings(){screen("API key connection settings");text("API key connection settings",true);DeviceKeyStore keys=new DeviceKeyStore(this);text(keys.hasKey()?"An API key is saved privately on this device. Leave the field blank to keep it.":"Enter your API key here on the device. It is encrypted using Android KeyStore. Do not share it in a practice note.",false);EditText key=field("OpenAI API key","",false);key.setInputType(InputType.TYPE_CLASS_TEXT|InputType.TYPE_TEXT_VARIATION_PASSWORD);key.setSaveEnabled(false);key.setImportantForAutofill(View.IMPORTANT_FOR_AUTOFILL_NO);EditText model=field("Model ID",getSharedPreferences("options",0).getString("model","gpt-6.1-sol"),false);text("Questions use your OpenAI API account and may incur usage charges. Each request allows up to 4096 output tokens. No request is sent just by saving settings.",false);button("Save connection settings",()->{try{String value=key.getText().toString().trim();if(!value.isEmpty()){if(value.contains("\n")||value.contains(" "))throw new Exception("The key contains a space or line break. Check the pasted key.");keys.save(value);key.setText("");}String chosen=model.getText().toString().trim();if(chosen.isEmpty())throw new Exception("Enter or select a model ID.");getSharedPreferences("options",0).edit().putString("model",chosen).apply();message("Connection settings saved. The API key is hidden.");}catch(Exception e){error(e.getMessage());}});button("Load available models using the saved key",()->{if(requesting){message("A request is already running.");return;}requesting=true;online.begin();message("Loading your API model list.");worker.execute(()->{try{ArrayList<String> models=online.models(keys.read());runOnUiThread(()->{requesting=false;if(models.isEmpty()){error("No text model IDs were returned. You can enter a model ID manually.");return;}new AlertDialog.Builder(this).setTitle("Choose your API model").setItems(models.toArray(new String[0]),(d,which)->model.setText(models.get(which))).setNegativeButton("Cancel",null).show();});}catch(Exception e){runOnUiThread(()->{requesting=false;error(e.getMessage());});}});});button("Remove the saved API key",()->{try{keys.remove();key.setText("");message("Saved API key removed from this device.");}catch(Exception e){error(e.getMessage());}});button("Return to connection",this::chatGPTSettings);finishScreen();}
 private void sendQuestion(QuestionConversation.Pending pending){String question=pending.question;
  if(requesting)return;DeviceKeyStore keys=new DeviceKeyStore(this);if(!keys.hasKey()){questionError="Add your API key in Connection.";chatGPTSettings();return;}
  final Reading target=reading;final int at=target==null?0:target.current;String model=getSharedPreferences("options",0).getString("model","gpt-6.1-sol");requesting=true;online.begin();screen("Waiting for ChatGPT");text("Using API key",true);text("Sending question with "+model+".",false);
  button("Cancel",()->{online.cancel();message("Cancellation requested.");});button("Return to reading or library",this::returnToReadingOrLibrary);finishScreen();
  worker.execute(()->{try{String answer=online.ask(keys.read(),model,pending.input);conversation.complete(pending,answer);String report="Question:\n"+question+"\n\n"+(target==null?"":target.title+"\n"+target.positions.get(at).label()+"\n\n")+"Answer from OpenAI:\n"+answer;write(new File(getFilesDir(),"latest-answer.txt"),report.getBytes(StandardCharsets.UTF_8));
   runOnUiThread(()->{requesting=false;if(questionEditor==null&&questionDraft.equals(question))questionDraft="";lastQuestion=question;lastAnswer=answer;answerReading=target;answerPosition=at;questionError="";if(isDestroyed()||isFinishing())return;if(page.equals("Waiting for ChatGPT")&&!helpOpen)answerScreen(report);else message("Answer ready. Open Ask ChatGPT, then Last answer.");});
  }catch(Exception e){runOnUiThread(()->questionFailed(e,question));}});
 }
 private void answerScreen(String report){
  screen("ChatGPT answer");text("ChatGPT answer",true);readable(report);
  Reading target=answerReading;int at=answerPosition;
  if(target!=null&&!lastAnswer.isEmpty()&&(isTemporary(target)||library.contains(target))){
   button("Save answer as a practice note at its original position",()->{
    if(!isTemporary(target)&&!library.contains(target)){error("That reading has been removed. Export the answer instead.");return;}
    Reading.Position p=target.positions.get(at);String before=p.note;
    p.note+=(p.note.isEmpty()?"":"\n\n")+"Question: "+lastQuestion+"\nOpenAI answer: "+lastAnswer;
    if(saveReading(target))message(isTemporary(target)?"Answer note kept for this temporary session. Save the reading to keep it later.":"Answer saved at "+p.label()+".");else p.note=before;
   });
  }
  button("Export this answer",()->export(report.getBytes(StandardCharsets.UTF_8),"SpeakTab - OpenAI answer.txt","text/plain"));
  button("Ask a follow-up question",()->{questionDraft="";ask();});button("Return to reading or library",this::returnToReadingOrLibrary);finishScreen();
 }
 private void recentAnswer(){try{String report=new String(new AtomicFile(new File(getFilesDir(),"latest-answer.txt")).readFully(),StandardCharsets.UTF_8);answerScreen(report);}catch(Exception e){error("There is no saved answer on this device yet.");}}
 private String safeName(String s){String name=s.replaceAll("[\\\\/:*?\"<>|\\p{Cntrl}]","_");return name.substring(0,Math.min(80,name.length()));}
 void vxScreen(String name){screen("Voice — "+name);}
 boolean vxHasReading(){return reading!=null&&!reading.positions.isEmpty();}
 boolean vxReadingActive(){return page.equals("Reading")&&!helpOpen;}
 boolean vxTeacherActive(){return page.equals("Voice — AI Teacher")&&!helpOpen;}
 boolean vxPermissionPending(){return microphonePermissionPending;}
 void vxReading(){reader();}
 void vxApiSettings(){apiSettings();}
 void vxTeacherComposition(String context){voice.teacherForComposition(context);}
 String vxTeacherContext()throws Exception{return QuestionContext.build(reading,"Use this whole piece as reference for my spoken questions. Wait for me to speak.",QuestionContext.WHOLE,"","");}
 void vxPermission(Runnable granted){if(checkSelfPermission(android.Manifest.permission.RECORD_AUDIO)==android.content.pm.PackageManager.PERMISSION_GRANTED){granted.run();return;}microphonePermission=granted;microphonePermissionPending=true;requestPermissions(new String[]{android.Manifest.permission.RECORD_AUDIO},40);}
 @Override public void onRequestPermissionsResult(int request,String[] names,int[] results){super.onRequestPermissionsResult(request,names,results);if(request==40){Runnable action=microphonePermission;microphonePermission=null;microphonePermissionPending=false;if(results.length>0&&results[0]==android.content.pm.PackageManager.PERMISSION_GRANTED){if(action!=null&&!isFinishing()&&!isDestroyed())action.run();}else error("Microphone access was not granted. Reading, composing and playback remain available. Allow microphone permission in Android app settings to use voice.");}}
 void vxCommand(VoiceCommands.Command command){if(!vxReadingActive())return;switch(command.action){case "recentBookmark":goRecentBookmark();break;case "go":GoDestination.Result result=GoDestination.resolve(reading,command.destination);if(result.found()){if(result.target==reading.current)updatePosition(true);else move(result.target);}else message(result.message);break;case "startLoop":if(!audioPreparing&&!music.isPlaying())startSavedLoop();else message("Music is already playing. Stop music before starting the saved loop.");break;case "play":if(!audioPreparing&&!music.isPlaying())playMusic(reading.current,reading.positions.size());else message("Music is already playing.");break;case "stopListening":voice.stopAll();message("Voice commands stopped. Microphone is off.");break;case "voiceHelp":voice.commandsScreen();break;default:executeReadingCommand(command.action);break;}}
 void lxScreen(String name){screen(name);}
 void lxLibrary(){home();}
 boolean lxKeep(){return saveEditor()&&(composer==null||composer.keep());}
 void lxBeforeLesson(Runnable action){if(!lxKeep())return;if(isTemporary(reading)){new AlertDialog.Builder(this).setTitle("Save this temporary reading first?").setMessage("Save its notes and place before opening a lesson practice copy.").setPositiveButton("Save and continue",(d,w)->{if(saveTemporaryReading())action.run();}).setNegativeButton("Keep this reading open",null).show();}else action.run();}
 String lxCreateReading(String title)throws Exception{
  String xml=ComposerMusic.xml(GuidedLessons.practiceMusic()).replace("</score-partwise>","<!-- Original lesson practice copy "+UUID.randomUUID()+" --></score-partwise>");byte[] bytes=xml.getBytes(StandardCharsets.UTF_8);Reading next=ReadingImporter.load(bytes,"SpeakTab learning melody.musicxml").get(0);next.title="Learning practice: "+title;
  File source=new File(getFilesDir(),next.id+".source"),saved=new File(getFilesDir(),next.id+".json");if(source.exists()||saved.exists())throw new IOException("A practice-copy identity already exists. Try starting the lesson again.");try{write(source,bytes);write(saved,next.json().toString().getBytes(StandardCharsets.UTF_8));}catch(Exception e){new AtomicFile(source).delete();new AtomicFile(saved).delete();throw e;}library.add(next);return next.id;
 }
 String lxCreateComposition(String title,String instrument)throws Exception{return composer.createLesson(title,instrument);}
 void lxOpenWork(String kind,String id)throws Exception{if(kind.equals("composer")){composer.openLesson(id);return;}for(Reading item:library)if(item.id.equals(id)){reading=item;reader();return;}throw new IOException("This lesson's practice reading is no longer in Your readings. Choose Start a fresh practice copy from the lesson list.");}
 boolean lxShowingWork(String kind,String id){return !id.isEmpty()&&(kind.equals("composer")?page.startsWith("Composer")&&composer.projectId().equals(id):reading!=null&&reading.id.equals(id)&&!page.startsWith("Composer")&&!page.startsWith("Voice")&&!page.equals("Library")&&!page.startsWith("Learn")&&!page.equals("Lesson complete"));}
 GuidedLessons.Observation lxObserve(String kind,String id){GuidedLessons.Observation o=new GuidedLessons.Observation();o.practice=lxShowingWork(kind,id);if(kind.equals("composer"))o.score=composer.appliedScore();else{o.reading=reading;o.speed=getSharedPreferences("options",0).getInt("playbackSpeed",100);try{String value=getSharedPreferences("practice-loops",0).getString(id,"");if(!value.isEmpty())o.loop=LoopSettings.read(value);}catch(Exception ignored){}}return o;}
 void lxLessonAction(String action)throws Exception{switch(action){case "reading":if(!page.equals("Reading"))reader();else learning.refreshPanel();break;
  case "go":if(!page.equals("Go to measure and beat"))goTo();else learning.refreshPanel();break;
  case "sound":if(!page.equals("Sound and playback speed"))audioOptions();else learning.refreshPanel();break;
  case "loop":if(!page.equals("Loop measures"))loopSettings();else learning.refreshPanel();break;
  case "note":if(!page.equals("Position practice note"))editNote(false);else learning.refreshPanel();break;
  case "bookmarks":if(!page.equals("Bookmarks and notes"))bookmarks();else learning.refreshPanel();break;
  case "markings":if(!page.equals("Find musical markings"))findMarkings();else learning.refreshPanel();break;default:composer.lessonAction(action);break;}}
 void lxProjectRemoved(String id){learning.workRemoved(id);}
 void lxPutDescription(String value)throws Exception{composer.putLessonDescription(value);}
 void lxRecord(int event){if(learning!=null)learning.record(event);}
 void lxRefresh(){if(page.startsWith("Composer"))composer.refreshLessonScreen();else if(reading!=null)reader();else homeNow();}
 View cxGroup(String title,boolean expanded,ComposerUi.Task build){return taskGroup(title,expanded,build);}
 void cxLearn(){learning.hub();}
 void cxBrailleCourse()throws Exception{composer.brailleCourse();}
 boolean cxPractising(){return learning!=null&&learning.keepLessonFocus();}
 void cxAddChoice(CheckBox choice){choice.setId(View.generateViewId());choice.setMinHeight(dp(52));column.addView(choice,new LinearLayout.LayoutParams(-1,-2));focusOrder.add(choice);}
 void cxSetGroupVisible(View content,boolean visible){content.setVisibility(visible?View.VISIBLE:View.GONE);Object tag=content.getTag();if(tag instanceof Button){Button toggle=(Button)tag;toggle.setEnabled(visible);toggle.setStateDescription(visible?"Expanded":"Collapsed");}linkFocusOrder();}
 private void navigateBack(){
  if(repair!=null&&rxActive()){repair.keep();returnToReadingOrLibrary();return;}
  if(helpOpen){closeShortcutHelp(true);return;}if(voice!=null)voice.stopAll();if(page.startsWith("Composer")){composer.back();return;}if(!saveEditor())return;
  if(page.equals("Guide chapter")){guideContents();return;}
  if(page.equals("Guide contents")){help();return;}
  if(page.equals("Library")){moveTaskToBack(true);return;}
  if(page.equals("Reading")){if(readingBraille)showReadingText(true);else home();return;}
  returnToReadingOrLibrary();
 }
 @Override public void onBackPressed(){navigateBack();}
 void cxScreen(String name){screen("Composer — "+name);}
 private boolean composerConnection;
 void cxConnection(){composerConnection=true;chatGPTSettings();}
 boolean cxActive(){return page.startsWith("Composer");}
 boolean cxCanShow(){return cxActive()&&!helpOpen&&!isDestroyed()&&!isFinishing();}
 TextView cxText(String value,boolean heading){return text(value,heading);}
 TextView cxReadable(String value){return readable(value);}
 void cxFocus(View view){focusAccessible(view);}
 EditText cxField(String name,String value,boolean multiline){return field(name,value,multiline);}
 void cxAddControl(View control){column.addView(control);focusOrder.add(control);}
 void cxPlayBraille(ScoreAudio.Plan plan,String feedback)throws Exception{
  stopMusic(false);
  if(!plan.tones.isEmpty())music.play(plan,2,result->{});
  message(plan.tones.isEmpty()?"Rest. "+feedback:feedback);
 }
 Button cxButton(String name,Runnable action){return button(name,action);}
 void cxFinish(){finishScreen();}
 void cxMessage(String value){message(value);}
 void cxError(String value){error(value);}
 void cxReturn(){returnToReadingOrLibrary();}
 void cxExport(byte[] bytes,String name,String mime){export(bytes,name,mime);}
 void cxStop(){stopMusic(true);}
 void cxPlaybackStatus(){message(music.status());}
 void cxPlay(ScoreAudio.Plan plan,LoopSettings loop)throws Exception{stopMusic(false);int sound=getSharedPreferences("options",0).getInt("playbackSound",2);if(loop==null)music.play(plan,sound,result->{if(cxActive())message(result);});else music.loop(plan,sound,loop,result->{if(cxActive())message(result);});if(learning!=null)learning.record(GuidedLessons.PLAYED);message("Playing applied composition. Use Stop music or, outside text fields, Control+X. Leaving this screen stops playback.");}

 void cxChooseBrailleScore(){
  Intent picker=new Intent(Intent.ACTION_OPEN_DOCUMENT);
  picker.addCategory(Intent.CATEGORY_OPENABLE);
  picker.setType("*/*");
  startActivityForResult(picker,BRAILLE_SCORE);
 }

 void cxShowBraillePreview(String title,String brf,String filename,String saveLabel,String closeLabel){
  EditText cells=new EditText(this);
  cells.setId(View.generateViewId());
  cells.setSingleLine(false);
  cells.setHorizontallyScrolling(true);
  cells.setMinLines(4);
  cells.setMaxLines(12);
  cells.setGravity(Gravity.TOP|Gravity.START);
  cells.setKeyListener(null);
  cells.setTextIsSelectable(true);
  cells.setContentDescription(title);
  cells.setText(brf);
  LinearLayout content=new LinearLayout(this);
  content.setOrientation(LinearLayout.VERTICAL);
  content.addView(cells,new LinearLayout.LayoutParams(-1,-2));
  AlertDialog preview=new AlertDialog.Builder(this).setTitle(title).setView(content)
   .setPositiveButton(saveLabel,(d,b)->export(brf.getBytes(StandardCharsets.US_ASCII),filename,"application/octet-stream"))
   .setNegativeButton(closeLabel,null).create();
  preview.setOnShowListener(dialog->{
   Button save=preview.getButton(AlertDialog.BUTTON_POSITIVE),close=preview.getButton(AlertDialog.BUTTON_NEGATIVE);
   if(save.getId()==View.NO_ID)save.setId(View.generateViewId());
   if(close.getId()==View.NO_ID)close.setId(View.generateViewId());
   List<View> order=Arrays.asList(cells,save,close);
   for(int i=0;i<order.size();i++){
    int next=(i+1)%order.size();
    order.get(i).setNextFocusForwardId(order.get(next).getId());
   }
   preview.getWindow().setSoftInputMode(WindowManager.LayoutParams.SOFT_INPUT_STATE_ALWAYS_HIDDEN);
   cells.requestFocus();
   cells.setSelection(0);
  });
  preview.setOnKeyListener((dialog,key,event)->{
   if(key!=KeyEvent.KEYCODE_F3)return false;
   if(event.getAction()==KeyEvent.ACTION_DOWN){
    List<View> order=Arrays.asList(cells,preview.getButton(AlertDialog.BUTTON_POSITIVE),preview.getButton(AlertDialog.BUTTON_NEGATIVE));
    int at=order.indexOf(preview.getCurrentFocus());
    order.get((at+1)%order.size()).requestFocus();
   }
   return true;
  });
  preview.show();
 }

 private void translateBrailleScore(Uri uri){
  if(busy)return;
  busy=true;
  worker.execute(()->{
   try{
    String sourceName="";
    try(Cursor info=getContentResolver().query(uri,new String[]{OpenableColumns.DISPLAY_NAME},null,null,null)){
     if(info!=null&&info.moveToFirst())sourceName=info.getString(0);
    }
    byte[] bytes;
    try(InputStream input=getContentResolver().openInputStream(uri)){
     if(input==null)throw new IOException("The selected score could not be opened.");
     bytes=ReadingImporter.readBounded(input,ReadingImporter.MAX_FILE);
    }
    String brf=PianoBrailleTranscription.fromMusicXml(bytes,sourceName);
    String suggested=sourceName.replaceFirst("\\.[^.]+$","")+" - Braille music.brf";
    runOnUiThread(()->{
     busy=false;
     if(isFinishing()||isDestroyed())return;
     cxShowBraillePreview("Experimental Braille music translation",brf,suggested,"Save translated music as BRF","Close translated music");
    });
   }catch(Exception failure){runOnUiThread(()->{
    busy=false;
    if(!isFinishing()&&!isDestroyed())error(failure.getMessage());
   });}
  });
 }
 void cxCancelInterpret(){composerRequest++;requesting=false;online.cancel();chatGPT.cancel();chatGPTAuth.cancel();}
 void cxInterpret(String input,ComposerUi.Interpretation callback){
  if(requesting||checkingConnection){callback.finished(null,new IOException("Another connection request is running. Finish or cancel it first. Your description was kept."));return;}
  final String route=getSharedPreferences("options",0).getString("questionConnection",QuestionEntry.CHATGPT);if(!route.equals(QuestionEntry.API)&&!route.equals(QuestionEntry.CHATGPT)){callback.finished(null,new IOException("Choose ChatGPT plan or API key under Ask ChatGPT then Connection."));return;}
  final long request=++composerRequest;requesting=true;online.begin();chatGPT.begin();chatGPTAuth.begin();
  worker.execute(()->{String answer=null;Exception failure=null;try{
   if(route.equals(QuestionEntry.API)){DeviceKeyStore keys=new DeviceKeyStore(this);if(!keys.hasKey())throw new IOException("Add your API key under Ask ChatGPT then Connection, or explicitly choose ChatGPT plan. Your description was kept.");answer=online.askWithInstructions(keys.read(),getSharedPreferences("options",0).getString("model","gpt-6.1-sol"),input,ComposerLanguage.instructions());}
   else{ChatGPTAuth.Account account=usableChatGPTAccount();if(account.model.isEmpty()){ArrayList<ChatGPTClient.Model> models=chatGPT.models(account.access);if(models.isEmpty())throw new IOException("This ChatGPT account returned no text models. Your connection was kept.");account.model=models.get(0).slug;accounts().put(account,true);}answer=chatGPT.askWithInstructions(account.access,account.model,input,ComposerLanguage.instructions(),partial->{});}
  }catch(Exception e){failure=e instanceof ChatGPTClient.Failure?new IOException(((ChatGPTClient.Failure)e).details()):e;}
  final String result=answer;final Exception error=failure;runOnUiThread(()->{if(request!=composerRequest)return;requesting=false;if(!isDestroyed()&&!isFinishing())callback.finished(result,error);});});
 }
 
 boolean rxActive(){return page.startsWith("Repair — ");}
 void rxScreen(String name){screen("Repair — "+name);}
 void rxLibrary(){home();}
 void rxPick(boolean returned){Intent intent=new Intent(Intent.ACTION_OPEN_DOCUMENT);intent.addCategory(Intent.CATEGORY_OPENABLE);intent.setType("*/*");startActivityForResult(intent,returned?REPAIR_RETURNED:REPAIR_SOURCE);}
 void rxConnectionScreen(){repair.keep();repairConnection=true;composerConnection=false;chatGPTSettings();}
 javax.net.ssl.HttpsURLConnection rxOpenNetwork(java.net.URL url)throws java.io.IOException{return deviceOnline.open(url);}
 RepairClient.Connection rxCredentials()throws Exception{
  if(requesting||checkingConnection)throw new IOException("Another connection request is running. Finish or cancel it first; the repair source was kept.");
  String route=getSharedPreferences("options",0).getString("questionConnection",QuestionEntry.CHATGPT);
  if(route.equals(QuestionEntry.API)){DeviceKeyStore keys=new DeviceKeyStore(this);if(!keys.hasKey())throw new IOException("Add your API key in Connection, or explicitly choose ChatGPT plan.");return new RepairClient.Connection(keys.read(),getSharedPreferences("options",0).getString("model","gpt-6.1-sol"),"API");}
  if(!route.equals(QuestionEntry.CHATGPT))throw new IOException("Choose ChatGPT plan or API key explicitly in Connection.");
  chatGPTAuth.begin();ChatGPTAuth.Account account=usableChatGPTAccount();if(account.model.isEmpty())throw new IOException("Choose a ChatGPT repair model in Connection first. No source was sent.");return new RepairClient.Connection(account.access,account.model,"ChatGPT");
 }
 void rxAdopt(Reading value,byte[] source){adopt(value,source);}

 private void export(byte[] data,String name,String mime){try{write(new File(getFilesDir(),"pending-export.bin"),data);Intent i=new Intent(Intent.ACTION_CREATE_DOCUMENT);i.addCategory(Intent.CATEGORY_OPENABLE);i.setType(mime);i.putExtra(Intent.EXTRA_TITLE,name);startActivityForResult(i,EXPORT);}catch(Exception e){error("Could not prepare the export: "+e.getMessage());}}
 private byte[] sourceFor(Reading target)throws IOException{byte[] pending=temporarySource;if(isTemporary(target)&&pending!=null)return pending;return new AtomicFile(new File(getFilesDir(),target.id+".source")).readFully();}
 private byte[] readOriginal()throws Exception{return sourceFor(reading);}
 private void editAsComposition(){
  if(reading==null||busy)return;
  Reading source=reading;
  busy=true;
  worker.execute(()->{
   try{
    ComposerXmlImport imported=ComposerXmlImport.read(sourceFor(source),source.originalName);
    runOnUiThread(()->{
     busy=false;
     if(isFinishing()||isDestroyed()||reading!=source||!page.equals("Reading"))return;
     screen("Review editable music copy");text("Review editable music copy",true);readable(imported.review);
     button("Create editable copy",()->{try{composer.importReading(imported.score);}catch(Exception failure){error(failure.getMessage());}});
     button("Return to reading",this::reader);finishScreen();
    });
   }catch(Exception failure){runOnUiThread(()->{
    busy=false;
    if(!isFinishing()&&!isDestroyed()&&reading==source&&page.equals("Reading"))error(failure.getMessage());
   });}
  });
 }

 private static void write(File file,byte[] data)throws IOException{AtomicFile a=new AtomicFile(file);FileOutputStream stream=null;try{stream=a.startWrite();stream.write(data);a.finishWrite(stream);}catch(IOException e){if(stream!=null)a.failWrite(stream);throw e;}}
 @Override protected void onActivityResult(int request,int result,Intent intent){
  super.onActivityResult(request,result,intent);
  if(result!=RESULT_OK || intent==null || intent.getData()==null)return;
  Uri uri=intent.getData();
  if(request==BRAILLE_SCORE){translateBrailleScore(uri);return;}
  if(request==IMPORT_WINDOWS_PRACTICE){readWindowsPractice(uri);return;}
  if(request==REPAIR_SOURCE || request==REPAIR_RETURNED){repair.receiveUri(uri,request==REPAIR_RETURNED);return;}
  if(request==EXPORT){
   try(InputStream in=new AtomicFile(new File(getFilesDir(),"pending-export.bin")).openRead();OutputStream out=getContentResolver().openOutputStream(uri,"wt")){
    if(out==null)throw new IOException("Destination could not be opened.");
    byte[] block=new byte[16384];
    for(int n;(n=in.read(block))!=-1;)out.write(block,0,n);
    message("Export saved.");
   }catch(Exception e){error("Export failed: "+e.getMessage());}
   return;
  }
  if(request==IMPORT || request==COMPOSER_IMPORT)openSelectedFile(uri,request==COMPOSER_IMPORT);
 }

 private void openSelectedFile(Uri uri, boolean pendingProjectImport){
  if(busy)return;
  busy=true;
  message("Opening the file locally.");
  worker.execute(()->{
   try{
    String name=null;
    String pathName=uri.getLastPathSegment();
    if(pathName!=null && pathName.indexOf('.')>=0)name=pathName;
    try(Cursor c=getContentResolver().query(uri,new String[]{OpenableColumns.DISPLAY_NAME},null,null,null)){
     if(c!=null && c.moveToFirst() && !c.isNull(0) && !c.getString(0).trim().isEmpty())name=c.getString(0);
    }
    if(name==null || name.trim().isEmpty())name="reading.txt";
    final String filename=name;
    String lower=filename.toLowerCase(Locale.ROOT);
    boolean project=pendingProjectImport || lower.endsWith(".speaktab-android-score");
    byte[] bytes;
    try(InputStream in=getContentResolver().openInputStream(uri)){
     if(in==null)throw new IOException("The selected file could not be opened.");
     bytes=ReadingImporter.readBounded(in,project?32*1024*1024:ReadingImporter.MAX_FILE);
    }
    if(project){
     runOnUiThread(()->{
      busy=false;
      if(isDestroyed() || isFinishing())return;
      try{composer.importProject(bytes);}catch(Exception e){error("Could not open the composer project: "+e.getMessage());}
     });
     return;
    }
    if(lower.endsWith(".pdf") || (bytes.length>=4 && bytes[0]=='%' && bytes[1]=='P' && bytes[2]=='D' && bytes[3]=='F')){
     final String pdfName=lower.endsWith(".pdf")?filename:filename+".pdf";
     runOnUiThread(()->{busy=false;if(!isDestroyed() && !isFinishing())repair.original(bytes,pdfName);});
     return;
    }
    ArrayList<Reading> imported=ReadingImporter.load(bytes,filename);
    if(imported.isEmpty())throw new IOException("No readable music parts were found.");
    runOnUiThread(()->{
     busy=false;
     if(isDestroyed() || isFinishing())return;
     if(imported.size()==1){adopt(imported.get(0),bytes);return;}
     String[] titles=new String[imported.size()];
     for(int i=0;i<titles.length;i++)titles[i]=imported.get(i).title;
     new AlertDialog.Builder(this).setTitle("Choose the part to read").setItems(titles,(d,which)->adopt(imported.get(which),bytes)).setNegativeButton("Cancel",null).show();
    });
   }catch(Throwable e){
    runOnUiThread(()->{
     busy=false;
     if(isDestroyed() || isFinishing())return;
     message("The file did not open.");
     error("Could not open this file: "+(e.getMessage()==null?e.getClass().getSimpleName():e.getMessage()));
    });
   }
  });
 }
 private void chooseWindowsPractice(){
  Intent pick=new Intent(Intent.ACTION_OPEN_DOCUMENT);
  pick.addCategory(Intent.CATEGORY_OPENABLE);
  pick.setType("*/*");
  startActivityForResult(pick,IMPORT_WINDOWS_PRACTICE);
 }
 private void readWindowsPractice(Uri uri){
  Reading original=reading;
  if(busy||original==null||!ScorePracticeText.supported(original.originalName))return;
  final String snapshot;
  try{snapshot=original.json().toString();}catch(Exception e){error(e.getMessage());return;}
  busy=true;
  worker.execute(()->{
   try(InputStream in=getContentResolver().openInputStream(uri)){
    if(in==null)throw new IOException("The saved Windows reading could not be opened.");
    byte[] file=ReadingImporter.readBounded(in,ReadingImporter.MAX_FILE);
    Reading candidate=Reading.fromJson(snapshot);
    DesktopPractice.applyToScore(candidate,file);
    runOnUiThread(()->{
     busy=false;
     if(!isDestroyed()&&!isFinishing()&&reading==original)reviewWindowsPractice(original,candidate,snapshot);
    });
   }catch(Exception e){runOnUiThread(()->{busy=false;if(!isDestroyed()&&!isFinishing())error(e.getMessage());});}
  });
 }
 private void reviewWindowsPractice(Reading original,Reading candidate,String snapshot){
  int notes=0,bookmarks=0;
  for(int i=0;i<candidate.positions.size();i++){
   Reading.Position before=original.positions.get(i),after=candidate.positions.get(i);
   if(!after.note.equals(before.note))notes++;
   if(after.bookmark&&!before.bookmark)bookmarks++;
  }
  screen("Review Windows practice");
  text("Review Windows practice",true);
  readable("Matching score: "+candidate.title+"\nResume at "+candidate.positions.get(candidate.current).label()+
   ".\n"+notes+" updated position notes. "+bookmarks+" new bookmarks. "+
   (candidate.passages.size()-original.passages.size())+" new saved passages."+
   (candidate.generalNote.equals(original.generalNote)?"":"\nUnmatched notes will be added to General practice notes.")+
   "\nExisting Android notes are kept.");
  button("Apply practice to this score",()->{
   try{
    if(reading!=original||!snapshot.equals(original.json().toString()))
     throw new IOException("This reading changed. Import Windows practice again.");
    if(isTemporary(original))temporaryReading=candidate;
    else{
     int at=library.indexOf(original);
     if(at<0)throw new IOException("Open the saved score again before importing practice.");
     library.set(at,candidate);
     if(!saveReading(candidate)){library.set(at,original);return;}
    }
    stopMusic(false);reading=candidate;reader();
    message(isTemporary(candidate)?"Practice added. Control+S keeps this reading in Your readings.":"Practice added to this playable score.");
   }catch(Exception e){error(e.getMessage());}
  });
  button("Cancel and return to the score",this::reader);
  finishScreen();
 }
 private void adopt(Reading r,byte[] source){
  boolean automatic=getSharedPreferences("practice",MODE_PRIVATE).getBoolean("autoSaveImports",true);
  if(temporaryReading!=null&&temporaryReading.id.equals(r.id)){
   reading=temporaryReading;if(automatic)saveTemporaryReading();else{reader();message("This is the same temporary reading. Its session notes were kept.");}return;
  }
  for(Reading existing:library)if(existing.id.equals(r.id)){
   temporaryReading=null;temporarySource=null;reading=existing;reader();message("This file and part are already in Your readings. Existing notes kept.");return;
  }
  if(!automatic){temporaryReading=r;temporarySource=source;reading=r;reader();message("Opened temporarily. Choose Save this reading to Your readings to keep it.");return;}
  File original=new File(getFilesDir(),r.id+".source"),saved=new File(getFilesDir(),r.id+".json");
  if(saved.exists()){error("A saved entry with this identity exists but could not be opened. Nothing was replaced.");return;}
  boolean originalExisted=original.exists();
  try{write(original,source);write(saved,r.json().toString().getBytes(StandardCharsets.UTF_8));}
  catch(Exception e){if(!originalExisted)new AtomicFile(original).delete();new AtomicFile(saved).delete();error("Import could not be saved: "+e.getMessage());return;}
  library.add(r);temporaryReading=null;temporarySource=null;reading=r;reader();message("Imported and saved in Your readings on this device.");
 }
 private void demo(){try{String s="Original SpeakTab example\nStandard guitar tuning: E4, B3, G3, D3, A2, E2. No capo. Time 4/4.\nM1\nB1: E4, 1 beat.\nB2: F sharp4, 1 beat.\nB3: G4, 2 beats.\nM2\nB1: G4, 1 beat.\nB2: F sharp4, 1 beat.\nB3: E4, 2 beats.";byte[] bytes=s.getBytes(StandardCharsets.UTF_8);adopt(ReadingImporter.load(bytes,"Original practice example.txt").get(0),bytes);}catch(Exception e){error(e.getMessage());}}
 private void help(){
  screen("Help and testing");text("Help and testing",true);text("Open the user guide, practise with a lesson, or choose a question about using SpeakTab.",false);button("Learn by doing",()->learning.hub());
  button("Braille music course",()->{try{cxBrailleCourse();}catch(Exception failure){error(failure.getMessage());}});
  button("Complete Android guide",this::openGuide);
  helpTopic("How do I move through music?","On Reading, Next beat is Control+L, Previous beat is Control+J, Next measure is Control+M, Previous measure is Control+P, and Go to measure and beat is Control+G. F3 moves between buttons and Enter activates one; it does not advance the music. Control+T opens Reading information. For a fretted part, it includes supplied tuning and capo. Control+Z then Control+E opens Full explanation of this beat. Control+R returns to the music. Control+Z then Control+B goes to the beginning and Control+Z then Control+T goes to the end. Go accepts a measure, or a measure and beat separated by a space: 4, 4 3 or 4 3.25. Practice tools, Playback and looping and Music details and files expand to show related buttons. Choose the group again to collapse it. All existing Control shortcuts remain available while groups are collapsed.");
  helpTopic("Practice note or musical note?","Write or edit a practice note here, or Control+N on Reading, writes a reminder about your current place. It does not change the music. In Composer, Enter notes, chords or rests, or Control+E, enters musical notes. Review a proposal and choose Accept these changes before it becomes applied music.");
  helpTopic("How do I hear or repeat a passage?","Play or stop music starts at your selected place. Use the same button or Control+D to stop. Control+U opens Loop measures in Reading, and Control+X starts or stops the saved loop. From the text reading or experimental Braille music viewer, press F3 to Follow playback, then Enter. Focus returns to the same view. The text reading follows by beat and Braille follows by measure. Press F3 then Enter again to hold your place while the music continues. A loop with zero repetitions continues until you stop.");
  helpTopic("How do I keep my work?","Your readings keeps imported music and its practice reminders, bookmarks and place. A temporary reading must be saved explicitly with Save this reading to Your readings or Control+S on Reading. Control+C outside text fields opens Composer projects from Library or Reading. Composer Control+S saves editable music and unfinished entry separately. To back up a composition, use F3 to Export Android composer project on Compose music and Enter; it has no dedicated shortcut. Control+H then Control+E on Compose music exports applied MusicXML.");
  helpTopic("Voice commands or AI Teacher?","Voice commands in Reading work locally. Start listening deliberately with Control+V or Voice commands, then say SpeakTab start. Give short commands until you say SpeakTab stop. Say SpeakTab stop listening or press Control+V to turn off the microphone. AI Teacher, opened with Control+E from Library or Reading, is a separate optional spoken question feature with its own API-key connection and charges. Ask ChatGPT, Control+Q from Library or Reading, is the typed question feature. Opening help or a lesson does not start a microphone or an AI request.");
  helpTopic("A button or shortcut does not work","Check the screen heading first. A key can do different things in Reading and Composer, and ordinary text editing remains available inside fields. Try the named button for the same action. Keyboard check shows which keys reached the app. For sound, check media volume and the selected playback sound. Note the exact message before changing unrelated settings.");
  button("Keyboard check",this::keyboardCheck);button("Return to reading or library",this::returnToReadingOrLibrary);finishScreen();
 }
 private void helpTopic(String title,String answer){button(title,()->{screen("Quick help");text(title,true);readable(answer);button("More help topics",this::help);button("Return to reading or library",this::returnToReadingOrLibrary);finishScreen();});}

 private void openGuide(){
  if(guideChapters==null){
   try(InputStream input=getAssets().open("help/SpeakTab Android User Guide.txt")){
    String source=new String(ReadingImporter.readBounded(input,2*1024*1024),StandardCharsets.UTF_8);
    guideChapters=GuideChapter.parse(source);
   }catch(Exception e){error(e.getMessage());return;}
  }
  showGuideChapter(0);
 }

 private TextView guideHeading(String title){
  int position=focusOrder.size();
  TextView heading=text(title,true);
  heading.setFocusable(true);
  heading.setFocusableInTouchMode(true);
  focusOrder.add(position,heading);
  return heading;
 }

 private void showGuideChapter(int index){
  guideIndex=index;
  GuideChapter chapter=guideChapters.get(index);
  screen("Guide chapter");
  TextView title=guideHeading(chapter.title);
  button("Contents",this::guideContents);
  for(String paragraph:chapter.paragraphs){
   if(paragraph.startsWith("## ")){guideHeading(paragraph.substring(3));}
   else if(paragraph.startsWith("### ")){guideHeading(paragraph.substring(4));}
   else{readable(paragraph);}
  }
  if(index>0)button("Previous chapter",()->showGuideChapter(index-1));
  if(index+1<guideChapters.size())button("Next chapter",()->showGuideChapter(index+1));
  button("Return to reading or library",this::returnToReadingOrLibrary);
  finishScreen();
  focusAccessible(title);
 }

 private void guideContents(){
  screen("Guide contents");
  guideHeading("Contents");
  Button selected=null;
  for(int i=0;i<guideChapters.size();i++){
   final int index=i;
   Button link=button(guideChapters.get(i).title,()->showGuideChapter(index));
   if(i==guideIndex)selected=link;
  }
  button("Help and testing",this::help);
  button("Return to reading or library",this::returnToReadingOrLibrary);
  finishScreen();
  focusAccessible(selected);
 }
 private boolean executeReadingCommand(String command){
  if(!page.equals("Reading")||reading==null)return false;
  switch(command){
   case "musicPrefix":message("Music commands. Press Control plus B for beginning, T for end, E for this beat explanation, L for lyrics, N or P for chord changes, M or J for markings, D or F for dynamics, S to choose a marking type, or V to switch between text and experimental Braille music. Escape cancels.");break;
   case "brailleView":toggleReadingBraille();break;
   case "explanation":showText("Full explanation of this beat",reading.fullExplanation());break;
   case "lyrics":showText("Supplied lyrics at this beat",reading.lyricsHere());break;
   case "nextChord":jumpMusicCue(1,true);break;
   case "previousChord":jumpMusicCue(-1,true);break;
   case "nextDynamic":jumpMarking(1,"Dynamics");break;
   case "previousDynamic":jumpMarking(-1,"Dynamics");break;
   case "findMarkings":findMarkings();break;
   case "nextMarking":jumpMusicCue(1,false);break;
   case "previousMarking":jumpMusicCue(-1,false);break;
   case "previousBeat":move(reading.nextReadable(-1));break;
   case "nextBeat":move(reading.nextReadable(1));break;
   case "previousMeasure":move(reading.moveMeasure(-1));break;
   case "nextMeasure":move(reading.moveMeasure(1));break;
   case "beginning":moveToMusicBoundary(false);break;
   case "end":moveToMusicBoundary(true);break;
   case "go":goTo();break;
   case "note":editNote(false);break;
   case "bookmark":toggleBookmark();break;
   case "bookmarks":bookmarks();break;
   case "read":updatePosition(true);break;
   case "information":readingInformation();break;
   case "pairs":togglePairs();break;
   case "play":togglePlay();break;
   case "playBeat":playMusic(reading.current,reading.current+1);break;
   case "stop":stopMusic(true);break;
   case "nextBookmark":jumpSaved(1,false);break;
   case "previousBookmark":jumpSaved(-1,false);break;
   case "nextNote":jumpSaved(1,true);break;
   case "previousNote":jumpSaved(-1,true);break;
   case "passages":passages();break;
   case "playMeasure":playMeasure();break;
   case "voice":voice.toggleCommands();break;
   case "teacher":voice.teacherScreen();break;
   case "loopSettings":loopSettings();break;
   case "loop":toggleLoop();break;
   case "reviewNotes":reviewNotes();break;
   case "export":export(reading.notesReport().getBytes(StandardCharsets.UTF_8),safeName(reading.title)+" - practice notes.txt","text/plain");break;
   default:return false;
  }return true;
 }
 private static boolean isReadingReturnKey(KeyEvent event) {
  return event.getKeyCode() == KeyEvent.KEYCODE_R && event.isCtrlPressed() &&
   !event.isAltPressed() && !event.isShiftPressed() && !event.isMetaPressed();
 }
 private boolean hasLessonAction(LessonKeys.Action action){
  return (!busy&&(action.key=='y'||action.key=='n'&&composer!=null))||lessonButton(action)!=null;
 }
 private void openLibraryFromKeyboard(){
  if(page.equals("Library")){message("Library is already open.");return;}
  if(lxKeep())home();
 }
 private Button lessonButton(LessonKeys.Action action){
  for(View control:focusOrder)if(control instanceof Button&&control.isEnabled()&&control.isAttachedToWindow()){
   Button button=(Button)control;
   if(action.matches(button.getText().toString()))return button;
  }
  return null;
 }
 private void chooseKeyboardAction(){
  ArrayList<Button> buttons=new ArrayList<>();ArrayList<String> names=new ArrayList<>();
  for(View control:focusOrder)if(control instanceof Button&&control.isEnabled()&&control.isShown()){
   Button button=(Button)control;buttons.add(button);names.add(button.getText().toString());
  }
  if(names.isEmpty()){message("There are no actions on this screen.");return;}
  new AlertDialog.Builder(this).setTitle("Keyboard actions on this screen")
   .setItems(names.toArray(new String[0]),(dialog,index)->{
    Button action=buttons.get(index);if(action.isAttachedToWindow()&&action.isEnabled())action.performClick();
   }).setNegativeButton("Cancel",null).show();
 }
 private boolean routeLessonKeys(KeyEvent event){
  if(helpOpen||event.getAction()!=KeyEvent.ACTION_DOWN)return false;
  int key=event.getKeyCode();long now=event.getEventTime();boolean pending=lessonKeys.pending(now);
  if(key==KeyEvent.KEYCODE_ESCAPE&&pending){lessonKeys.cancel();message("Keyboard action canceled.");return true;}
  if(key==KeyEvent.KEYCODE_CTRL_LEFT||key==KeyEvent.KEYCODE_CTRL_RIGHT)return false;
  View focus=getCurrentFocus();
  if(!event.isCtrlPressed()||event.isAltPressed()||event.isShiftPressed()||event.isMetaPressed()||key<KeyEvent.KEYCODE_A||key>KeyEvent.KEYCODE_Z||focus instanceof EditText){
   lessonKeys.cancel();return false;
  }
  char letter=(char)('a'+key-KeyEvent.KEYCODE_A);
  if(!pending&&!lessonKeys.isPrefix(letter))return false;
  if(!shortcutPresses.accept(key,event.getDownTime(),now,event.getRepeatCount()))return true;
  guitarCommands.cancel();
  if(!pending){
   lessonKeys.start(now);
   StringBuilder available=new StringBuilder("Keyboard actions. Control+H again lists buttons. Escape cancels.");
   for(LessonKeys.Action action:LessonKeys.ALL)if(hasLessonAction(action))
    available.append(" Control+").append(Character.toUpperCase(action.key)).append(" for ").append(action.label).append('.');
   message(available.toString());return true;
  }
  lessonKeys.cancel();
  if(lessonKeys.isPrefix(letter)){chooseKeyboardAction();return true;}
  LessonKeys.Action action=LessonKeys.find(letter);
  Button target=action==null?null:lessonButton(action);
  if(target!=null)target.performClick();
  else if(letter=='n'&&composer!=null&&!busy)composer.create();
  else if(letter=='y'&&!busy)openLibraryFromKeyboard();
  else message("That keyboard action is unavailable on this screen. Use Control+H twice to list its buttons.");
  return true;
 }
 private boolean routeShortcut(KeyEvent event){
  if(routeLessonKeys(event))return true;
  if(event.getAction()==KeyEvent.ACTION_DOWN&&!event.isMetaPressed()){
   int code=event.getKeyCode();char letter=code>=KeyEvent.KEYCODE_A&&code<=KeyEvent.KEYCODE_Z?(char)('a'+code-KeyEvent.KEYCODE_A):0;
   View focus=getCurrentFocus();
   boolean editable=focus instanceof EditText;
   boolean selected=focus instanceof TextView&&((TextView)focus).getSelectionStart()>=0&&((TextView)focus).getSelectionStart()!=((TextView)focus).getSelectionEnd();
   if(code==KeyEvent.KEYCODE_ESCAPE&&guitarCommands.pending(event.getEventTime())){guitarCommands.cancel();message("Music commands canceled.");return true;}
   if(code>=KeyEvent.KEYCODE_A&&code<=KeyEvent.KEYCODE_Z){
    if(guitarCommands.claims(letter,event.isCtrlPressed(),event.isAltPressed(),event.isShiftPressed(),!helpOpen&&page.equals("Reading")&&reading!=null,editable,selected,event.getEventTime())){
     if(shortcutPresses.accept(code,event.getDownTime(),event.getEventTime(),event.getRepeatCount()))executeReadingCommand(guitarCommands.accept(letter,event.getEventTime()));return true;
    }guitarCommands.cancel();
   }else if(code!=KeyEvent.KEYCODE_CTRL_LEFT&&code!=KeyEvent.KEYCODE_CTRL_RIGHT)guitarCommands.cancel();
  }
  if(voice!=null&&vxTeacherActive()&&event.getAction()==KeyEvent.ACTION_DOWN&&!event.isMetaPressed()&&event.getKeyCode()>=KeyEvent.KEYCODE_A&&event.getKeyCode()<=KeyEvent.KEYCODE_Z){String command=VoiceCommands.teacherShortcut((char)('a'+event.getKeyCode()-KeyEvent.KEYCODE_A),event.isCtrlPressed(),event.isAltPressed(),event.isShiftPressed(),getCurrentFocus() instanceof EditText);if(!command.isEmpty()){if(shortcutPresses.accept(event.getKeyCode(),event.getDownTime(),event.getEventTime(),event.getRepeatCount()))voice.execute(command);return true;}}

  if(composer!=null&&!helpOpen&&page.startsWith("Composer")&&event.getAction()==KeyEvent.ACTION_DOWN&&!event.isMetaPressed()){
   int code=event.getKeyCode();char letter=code>=KeyEvent.KEYCODE_A&&code<=KeyEvent.KEYCODE_Z?(char)('a'+code-KeyEvent.KEYCODE_A):0;
   String command=ComposerCommands.resolve(letter,code==KeyEvent.KEYCODE_ENTER||code==KeyEvent.KEYCODE_NUMPAD_ENTER,event.isCtrlPressed(),event.isAltPressed(),event.isShiftPressed(),getCurrentFocus() instanceof EditText,composer.view());
   if(!command.isEmpty()){if(shortcutPresses.accept(code,event.getDownTime(),event.getEventTime(),event.getRepeatCount()))composer.execute(command);return true;}
  }
  int key=event.getKeyCode();if(event.getAction()!=KeyEvent.ACTION_DOWN||event.isMetaPressed()||key<KeyEvent.KEYCODE_A||key>KeyEvent.KEYCODE_Z)return false;
  if(helpOpen){
   if(event.isCtrlPressed()&&!event.isAltPressed()&&!event.isShiftPressed()){
    if(key==KeyEvent.KEYCODE_K){if(shortcutPresses.accept(key,event.getDownTime(),event.getEventTime(),event.getRepeatCount()))closeShortcutHelp(true);return true;}
    if(key==KeyEvent.KEYCODE_Q&&QuestionNavigation.shortcutAvailable(page)){if(shortcutPresses.accept(key,event.getDownTime(),event.getEventTime(),event.getRepeatCount())){closeShortcutHelp(page.equals("Ask ChatGPT"));focusQuestion();}return true;}
    if(key==KeyEvent.KEYCODE_R&&reading!=null&&QuestionNavigation.readingReturnAvailable(page)){if(shortcutPresses.accept(key,event.getDownTime(),event.getEventTime(),event.getRepeatCount())){closeShortcutHelp(page.equals("Reading"));if(!page.equals("Reading"))returnToReadingOrLibrary();}return true;}
   }return false;
  }
  if(isReadingReturnKey(event)&&reading!=null&&QuestionNavigation.readingReturnAvailable(page)){
   if(!shortcutPresses.accept(key,event.getDownTime(),event.getEventTime(),event.getRepeatCount()))return true;
   if(page.equals("Reading")){if(readingBraille)showReadingText(true);else updatePosition(true);}else returnToReadingOrLibrary();return true;
  }
  if(key==KeyEvent.KEYCODE_Q&&event.isCtrlPressed()&&!event.isAltPressed()&&!event.isShiftPressed()&&QuestionNavigation.shortcutAvailable(page)){
   if(!shortcutPresses.accept(key,event.getDownTime(),event.getEventTime(),event.getRepeatCount()))return true;
   focusQuestion();return true;
  }
  View focused=getCurrentFocus();boolean editable=focused instanceof EditText;boolean selected=focused instanceof TextView&&((TextView)focused).getSelectionStart()>=0&&((TextView)focused).getSelectionEnd()!=((TextView)focused).getSelectionStart();
  String command=KeyboardCommands.resolve((char)('a'+key-KeyEvent.KEYCODE_A),event.isCtrlPressed(),event.isAltPressed(),event.isShiftPressed(),page.equals("Reading")&&reading!=null,page.equals("Library"),saveButton!=null||page.equals("Reading")&&reading!=null,editable,selected);
  if(command.isEmpty())return false;
  if(!KeyboardCommands.repeatable(command)&&!shortcutPresses.accept(key,event.getDownTime(),event.getEventTime(),event.getRepeatCount()))return true;
  if(executeReadingCommand(command))return true;
  switch(command){
   case "help":shortcutHelp();break;
   case "save":if(saveButton!=null)saveButton.performClick();else if(save())message("Reading position and notes saved.");break;
   case "open":pickImport();break;
   case "composer":composer.open();break;
   case "teacher":voice.teacherScreen();break;
   case "ask":ask();break;
   default:return false;
  }return true;
 }
 private boolean moveBrailleLine(int direction){
  int target=PianoBrailleTranscription.adjacentLineStart(
   brailleMeasure.getText().toString(),brailleMeasure.getSelectionStart(),direction);
  if(target<0)return false;
  Bundle selection=new Bundle();
  selection.putInt(AccessibilityNodeInfo.ACTION_ARGUMENT_SELECTION_START_INT,target);
  selection.putInt(AccessibilityNodeInfo.ACTION_ARGUMENT_SELECTION_END_INT,target);
  if(!brailleMeasure.performAccessibilityAction(AccessibilityNodeInfo.ACTION_SET_SELECTION,selection))
   android.text.Selection.setSelection((android.text.Spannable)brailleMeasure.getText(),target);
  return true;
 }

 @Override public boolean dispatchKeyShortcutEvent(KeyEvent event){return routeShortcut(event)||super.dispatchKeyShortcutEvent(event);}
 @Override public boolean dispatchKeyEvent(KeyEvent event){
  if(event.getAction()==KeyEvent.ACTION_UP){shortcutPresses.released(event.getKeyCode());if(consumedShortcutKeys.remove(event.getKeyCode()))return true;}
  if(routeShortcut(event)){consumedShortcutKeys.add(event.getKeyCode());return true;}
  if(!helpOpen&&(page.equals("Guide chapter")||page.equals("Guide contents"))
      &&event.getAction()==KeyEvent.ACTION_DOWN&&event.getKeyCode()==KeyEvent.KEYCODE_F3
      &&(event.hasNoModifiers()||event.hasModifiers(KeyEvent.META_SHIFT_ON))){
   int at=focusOrder.indexOf(getCurrentFocus());
   int next=Math.floorMod(at+(event.isShiftPressed()?-1:1),focusOrder.size());
   focusAccessible(focusOrder.get(next));
   consumedShortcutKeys.add(KeyEvent.KEYCODE_F3);
   return true;
  }
  if(!helpOpen&&page.equals("Reading")&&reading!=null&&event.getAction()==KeyEvent.ACTION_DOWN&&event.hasModifiers(KeyEvent.META_CTRL_ON)){
   int key=event.getKeyCode();
   switch(key){
    case KeyEvent.KEYCODE_DPAD_RIGHT: executeReadingCommand("nextBeat");break;
    case KeyEvent.KEYCODE_DPAD_LEFT: executeReadingCommand("previousBeat");break;
    case KeyEvent.KEYCODE_DPAD_DOWN: executeReadingCommand("nextMeasure");break;
    case KeyEvent.KEYCODE_DPAD_UP: executeReadingCommand("previousMeasure");break;
    default: return super.dispatchKeyEvent(event);
   }
   consumedShortcutKeys.add(key);
   return true;
  }
  if(!helpOpen&&page.equals("Reading")&&event.getAction()==KeyEvent.ACTION_DOWN&&event.hasNoModifiers()){
   int key=event.getKeyCode();
   View focused=getCurrentFocus();
   TextView score=readingBraille?brailleMeasure:body;
   if(score!=null&&focused==score){
    if(key==KeyEvent.KEYCODE_F3||key==KeyEvent.KEYCODE_TAB){
     followPlaybackControl.requestFocus();
     followPlaybackControl.performAccessibilityAction(AccessibilityNodeInfo.ACTION_ACCESSIBILITY_FOCUS,null);
     consumedShortcutKeys.add(key);
     return true;
    }
    if(readingBraille&&(key==KeyEvent.KEYCODE_DPAD_UP||key==KeyEvent.KEYCODE_DPAD_DOWN)){
     moveBrailleLine(key==KeyEvent.KEYCODE_DPAD_UP?-1:1);
     consumedShortcutKeys.add(key);
     return true;
    }
   }
  }
  if(event.getAction()==KeyEvent.ACTION_DOWN&&event.getKeyCode()==KeyEvent.KEYCODE_ESCAPE&&event.hasNoModifiers()){if(event.getRepeatCount()==0)onBackPressed();consumedShortcutKeys.add(event.getKeyCode());return true;}
  return super.dispatchKeyEvent(event);
 }
 @Override protected void onStop(){guitarCommands.cancel();if(voice!=null)voice.stopAll();stopMusic(false);super.onStop();}
 @Override protected void onDestroy(){if(repair!=null)repair.close();if(voice!=null)voice.close();if(composer!=null)composer.close();signInHandler.removeCallbacks(signInPoll);focusTransition++;if(helpOpen)closeShortcutHelp(false);stopMusic(false);if(music!=null)music.close();audioWorker.shutdownNow();chatGPTAuth.cancel();chatGPT.cancel();presentationWorker.shutdown();worker.shutdown();super.onDestroy();}
}



