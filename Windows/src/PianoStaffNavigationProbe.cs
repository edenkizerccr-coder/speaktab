using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using System.Collections.Generic;using System.Threading;using AccessibleGuitarTabReader;
class PianoStaffNavigationProbe
{
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}static void Set(object o,string n,object v){o.GetType().GetField(n,F).SetValue(o,v);}static object Call(object o,string n,params object[] args){return o.GetType().GetMethod(n,F).Invoke(o,args);}static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static int Position(ReaderForm r){return (int)Call(r,"SelectedGlobalIndex");}static string Voice(ReaderForm r,string phrase){return (string)Call(r,"HandleVoiceCommand",phrase);}static string Live(ReaderForm r,string action,string staff){return (string)Call(r,"RunLiveReaderAction",new Dictionary<string,object>{{"action",action},{"staff",staff}},CancellationToken.None);}
 static void Open(ReaderForm reader,string file){reader.OpenPath(file);var watch=System.Diagnostics.Stopwatch.StartNew();while((bool)Get(reader,"loadingFile")){if(watch.ElapsedMilliseconds>10000)throw new Exception("Fixture import did not finish");Application.DoEvents();Thread.Sleep(5);}}
 static string Note(string pitch,int octave,int duration,string staff,string voice){return "<note><pitch><step>"+pitch+"</step><octave>"+octave+"</octave></pitch><duration>"+duration+"</duration><voice>"+voice+"</voice><staff>"+staff+"</staff></note>";}
 [STAThread]static int Main(){try{Application.EnableVisualStyles();string folder=Path.GetFullPath("work/piano-staff-navigation-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);string path=Path.Combine(folder,"original.musicxml");string xml="<score-partwise><part-list><score-part id='P1'><part-name>Keyboard part</part-name><score-instrument id='I1'><instrument-name>Piano</instrument-name></score-instrument></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time><staves>2</staves><clef number='1'><sign>G</sign><line>2</line></clef><clef number='2'><sign>F</sign><line>4</line></clef></attributes>"+Note("C",5,2,"1","1")+Note("E",5,2,"1","1")+"<backup><duration>4</duration></backup><forward><duration>1</duration></forward>"+Note("C",3,1,"2","5")+"<note><rest/><duration>1</duration><voice>5</voice><staff>2</staff></note>"+Note("G",2,1,"2","5")+"</measure><measure number='2'>"+Note("C",4,1,"1","1")+"<backup><duration>1</duration></backup>"+Note("C",4,1,"2","5")+"</measure></part></score-partwise>";File.WriteAllText(path,xml);
 using(var r=ReaderProbeSetup.Create()){Set(r,"practiceStorageOverride",folder);Open(r,path);r.Show();Application.DoEvents();var score=(StableScoreList)Get(r,"eventList");
 var staffMenu=(ToolStripMenuItem)Get(r,"pianoStaffMenu");
 Check(!staffMenu.Available&&score.Items.Cast<object>().All(row=>!row.ToString().Contains("Staff ")),
     "Piano staff tools and label-only rows are hidden by default");
 var settings=r.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(item=>item.Text=="&Settings");
 var reading=settings.DropDownItems.OfType<ToolStripMenuItem>().Single(item=>item.Text=="&Reading");
 Check(reading.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.Text.Replace("&","").StartsWith("Show staff and voice labels")),
     "Staff-label preference is reachable through Settings > Reading");
 var moved=(HashSet<ToolStripMenuItem>)Get(r,"settingsCommands");
 var showLabels=moved.Single(item=>item.Text.Replace("&","").StartsWith("Show staff and voice labels"));
 showLabels.PerformClick();
 Check(staffMenu.Available&&score.Items.Cast<object>().Any(row=>row.ToString().Contains("Staff 1: ")),
     "Opting in shows piano staff tools and labelled note rows");
 showLabels.PerformClick();
 Check(!staffMenu.Available&&score.Items.Cast<object>().All(row=>!row.ToString().Contains("Staff ")),
     "Opting out hides staff tools and removes staff labels again");
 Check(Voice(r,"which staff").Contains("Selected staff 1"),"Piano staff defaults to the supplied current staff");Check(Voice(r,"go to staff two").Contains("Staff 2")&&Position(r)==1,"Selecting the asynchronous second staff reaches its next supplied event");
 Check(Voice(r,"next note on staff").Contains("G2")&&Position(r)==3,"Next staff note skips other staff events and this staff's rest");
 Check(Voice(r,"previous note on staff").Contains("C3")&&Position(r)==1,"Previous staff note follows that staff backward across independent timing");
 int before=Position(r);string read=Voice(r,"read staff one");Check(read.Contains("C5")&&read.Contains("E5")&&!read.Contains("C3")&&Position(r)==before,"Read staff isolates requested staff in current measure without moving");
 Check(Voice(r,"go to staff one")=="Staff 1."&&Position(r)==1,"Choosing an ongoing untied staff gives only staff identity without pitch, duration or attack commentary and keeps time");
 Check(Voice(r,"next note on staff").Contains("E5")&&Position(r)==2,"Selected staff continues to its next written note");
 Check(Voice(r,"go to staff two").Contains("written rest")&&Position(r)==2,"Selecting a resting staff retains source voice-specific rest at current time");
 Check(Voice(r,"next note on staff two").Contains("G2")&&Position(r)==3,"Explicit numbered staff note command uses supplied staff identity");
 Check(Voice(r,"next note on staff two").Contains("C4")&&Position(r)==4,"Staff note navigation crosses measure boundaries");
 Check(((List<string>)Get(r,"visibleScoreStaffs"))[score.SelectedIndex]=="2"&&!score.SelectedItem.ToString().Contains("Staff 2"),"Unison notes on different staves select the correct native row");
 before=Position(r);Check(Voice(r,"next note on staff").Contains("No later")&&Position(r)==before,"End of staff does not wrap or claim advancement");
 Check(Voice(r,"go to staff nine").Contains("not supplied")&&Position(r)==before&&Voice(r,"which staff").Contains("Selected staff 2"),"Missing staff preserves position and staff choice");
 Call(r,"GoToGlobalPosition",0,false);Check(Voice(r,"previous note on staff one").Contains("No earlier")&&Position(r)==0,"Beginning boundary is truthful");
 Voice(r,"go to staff two");Check(Voice(r,"previous staff").Contains("Staff 1")&&Position(r)==1,"Previous staff can choose a held upper-staff note at the same timeline position");
 var split=(Form)Get(r,"chatWindow");split.Show(r);var guide=Get(Get(r,"mainChat"),"guide");var question=(TextBox)Get(guide,"question");question.Focus();
 Check(question.Focused,"Existing conversation owns focus before staff action");
 Check(Live(r,"select staff","2").Contains("Staff 2")&&question.Focused,"Live teacher action supports explicit staff choice and preserves conversation focus");Check(Live(r,"next staff note","2").Contains("G2")&&question.Focused,"Live teacher uses the same asynchronous staff-note route without leaving chat");
 before=Position(r);Check(Live(r,"read staff","1").Contains("C5")&&Position(r)==before,"Live staff query remains read-only");
 string context=(string)Call(r,"BuildLiveLessonContext");Check(context.Contains("Selected staff 2")&&!context.Contains("Open string MIDI pitches"),"Teacher sees selected piano staff without unrelated guitar tuning context");
 Check(VoiceNavigationForm.ExactPhraseHelp.Contains("next note on staff")&&VoiceNavigationForm.ExactPhraseHelp.Contains("go to staff two"),"Exact phrases document fixed staff commands and numeric grammar");Check(VoiceNavigationForm.CanonicalCommand("next staff note")=="next note on staff","Short staff-note alternative maps to the real command");
 Check(File.ReadAllText(path)==xml,"Staff navigation leaves original score unchanged");
 string guitar=Path.Combine(folder,"guitar.txt");string tab="Original guitar\ne|--0--2--|\nB|--0--2--|\nG|--------|\nD|--------|\nA|--------|\nE|--------|";File.WriteAllText(guitar,tab);Open(r,guitar);before=Position(r);Check(Voice(r,"next staff").Contains("need a piano")&&Position(r)==before,"Piano commands cannot reinterpret or move a guitar reading");Check(Voice(r,"read strings").Contains("String 1"),"Existing guitar string commands are preserved");
 Open(r,path);Call(r,"GoToGlobalPosition",0,false);Check(Voice(r,"which staff").Contains("Selected staff 1")&&Get(r,"selectedPianoStaff")==null,"Reopening derives staff from its current supplied row instead of a stale session selection");}
 using(var r=ReaderProbeSetup.Create()){
  Set(r,"practiceStorageOverride",folder);Open(r,path);r.Show();Application.DoEvents();
  Call(r,"GoToGlobalPosition",0,false);
  Set(r,"showStaffAndVoiceLabels",true);
  Call(r,"RefreshPianoStaffMenu");
  var staffMenu=(ToolStripMenuItem)Get(r,"pianoStaffMenu");
  var visible=staffMenu.DropDownItems.OfType<ToolStripMenuItem>().Where(item=>item.Available).ToArray();
  Check(visible.Any(item=>item.Text.Replace("&","")=="Focus staff 1")&&
    visible.Any(item=>item.Text.Replace("&","")=="Focus staff 2")&&
    !visible.Any(item=>item.Text.Replace("&","").StartsWith("Next staff"))&&
    !visible.Any(item=>item.Text.Replace("&","").StartsWith("Previous staff")),
    "Two-staff piano menu offers direct staff 1 and 2 focus without cycling entries");
  visible.Single(item=>item.Text.Replace("&","")=="Focus staff 2").PerformClick();
  Check(Position(r)==1,"Focus staff 2 reaches its first supplied event");
  visible.Single(item=>item.Text.Replace("&","")=="Next written note or rest on selected staff").PerformClick();
  Check(Position(r)==2&&((TextBox)Get(r,"statusBox")).Text.Contains("written rest"),
    "Next written note or rest on selected staff includes a rest");
  visible.Single(item=>item.Text.Replace("&","")=="Next written note or rest on selected staff").PerformClick();
  Check(Position(r)==3,"Next selected-staff action continues to the later note");
  visible.Single(item=>item.Text.Replace("&","")=="Previous written note or rest on selected staff").PerformClick();
  Check(Position(r)==2&&((TextBox)Get(r,"statusBox")).Text.Contains("written rest"),
    "Previous written note or rest on selected staff returns to the rest");
 }
 var locale=typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale",true);
 var staticFlags=BindingFlags.Static|BindingFlags.NonPublic;
 locale.GetMethod("LoadPitchPreference",staticFlags).Invoke(null,new object[]{Path.Combine(folder,"unset-note-names.txt")});
 locale.GetMethod("Select",staticFlags).Invoke(null,new object[]{"it-IT"});
 try{
  using(var r=ReaderProbeSetup.Create()){
   Set(r,"practiceStorageOverride",folder);Open(r,path);r.Show();Application.DoEvents();
   var supplied=new List<string>{"1","2"};
   string row=(string)Call(r,"ScoreStaffRowDescription",0,"1",supplied);
   Check(row.Contains("Pentagramma 1")&&row.Contains("Do5")&&!row.Contains("written rest"),
       "Italian staff rows use Do pitch names and Italian score labels");
   string state=(string)Call(r,"PianoStaffState");
   Check(state.Contains("Pentagramma selezionato"),"Italian staff selection is announced in Italian");
   string read=(string)Call(r,"ReadPianoStaffMeasure","2");
   Check(read.Contains("Pentagramma 2")&&read.Contains("Do3")&&read.Contains("pausa"),
       "Italian staff measure reading retains the lower-staff note and written rest");
   string italianTab=Path.Combine(folder,"italian-tab.txt");
   File.WriteAllText(italianTab,"Original tab\ne|--0--2--|\nB|--0--2--|\nG|--------|\nD|--------|\nA|--------|\nE|--------|");
   Open(r,italianTab);
   object[] stringArgs={0,0,false,false};
   string stringRow=(string)r.GetType().GetMethod("StringAtTime",F).Invoke(r,stringArgs);
   Check(stringRow.Contains("Corda 1")&&stringRow.Contains("a vuoto")&&
       !stringRow.Contains("String 1")&&((bool)stringArgs[3])==false,
       "Italian guitar row describes its string and open fret without inventing duration");
  }
 }finally{locale.GetMethod("Select",staticFlags).Invoke(null,new object[]{"en-US"});}
 Console.WriteLine("Piano staff navigation checks passed. Real microphone/JAWS/live API remain separate.");return 0;}catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}



