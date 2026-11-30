package org.speaktab.practice;

import java.util.*;

/** Original, offline lessons. Progress checks inspect practice work, not a user's playing. */
public final class GuidedLessons {
 public static final int PLAYED=1,STOPPED=2,LOOP_STARTED=4,PREVIEWED=8;
 public static final class Step {
  public final String title,instruction,expected,action,check;
  Step(String title,String instruction,String expected,String action,String check){this.title=title;this.instruction=instruction;this.expected=expected;this.action=action;this.check=check;}
 }
 public static final class Lesson {
  public final String id,title,kind,instrument;public final List<Step> steps;
  Lesson(String id,String title,String kind,String instrument,Step... steps){this.id=id;this.title=title;this.kind=kind;this.instrument=instrument;
   this.steps=Collections.unmodifiableList(Arrays.asList(steps));}
 }
 private static Step s(String title,String instruction,String expected,String action,String check){return new Step(title,instruction,expected,action,check);}
 static final String FRACTIONAL_PIANO="measure 1 beat 1 left hand C3 whole note\nmeasure 1 beat 1 right hand C4 plus E4 plus G4 for 1.5 beats\nbeat 2.5 E4 eighth note";
 static final String STRUMMED_GUITAR="measure 1 beat 1 G chord for 1.5 beats then upstrum repeat chord for 2.5 beats";
 static final String GUITAR_HARMONIC="measure 1 beat 1 string 1 fret 0 natural harmonic touch fret 12 for 1 beat";
 static final String GUITAR_LEGATO="measure 1 beat 1 string 1 fret 3 for 0.5 beats then hammer-on to fret 5 for 0.5 beats";
 static final String SUNG_WORD="measure 1 beat 1 C4 quarter mf lyric \"blue\"";
 static final String TIMPANI="measure 1 beat 1 D2 quarter then A2 quarter";
 public static final List<Lesson> ALL=Collections.unmodifiableList(Arrays.asList(
  new Lesson("read","Read your first score","reader","Violin",
   s("Meet the Reading screen", "From the lesson panel, press Control+H then Control+O to open the example. Find the current location immediately before the music text. Read its measure, beat and note.", "The two-measure melody starts on middle C (C4), a quarter note at measure 1, beat 1.", "reading", "ack"),
   s("Move one beat", "Press Control+L for Next beat. Compare the note and location with the ones you just read.", "You reach D4 at measure 1, beat 2. Control+J takes you back one beat if you overshoot.", "reading", "beat2"),
   s("Move one measure", "Press Control+M for Next measure. To move a measure in the opposite direction, use Control+P.", "You reach F4 at measure 2, beat 1.", "reading", "measure2"),
   s("Choose an exact place", "Press Control+G. In Destination enter 1 1 and press Enter. On BrailleSense you can also move to Go with F3 and press Enter.", "Reading returns to the opening C4 at measure 1, beat 1.", "go", "beginning"),
   s("Compare beat and measure movement", "Try the two ways to move through the melody. Control+J and Control+L move by beat. Control+P and Control+M move by measure. Press Control+T for Reading information or Control+Z then Control+E for a full explanation of the beat. Control+R returns to the music.", "After you return to the music, continue with the last two activities to find the end and the beginning of the part.", "reading", "ack"),
   s("Go to the last beat", "Outside a text field in Reading, press Control+Z, release the chord, then press Control+T within ten seconds. Escape cancels an unfinished sequence.", "You reach the last note, C4 at measure 2, beat 4.", "reading", "end"),
   s("Go back to the first beat", "Press Control+Z then Control+B to return to the beginning of the selected part.", "You are back on C4 at measure 1, beat 1. After you finish the lesson, open your own music with Open file (Control+O) in Library or Reading’s Music details and files.", "reading", "beginning")),
  new Lesson("markings055","Find written markings in MusicXML","reader","Violin",
   s("Find a dynamic", "In the lesson’s MusicXML reading, press Control+Z then Control+D to find the next dynamic, a written change of loudness. Control+Z then Control+E opens the details of the beat. Control+R takes you back.", "Measure 1, beat 2 carries mezzo forte, or moderately loud.", "reading", "beat2"),
   s("Choose a marking type", "Press Control+Z then Control+S for Find a musical marking. Use F3 to find Next Dynamics and press Enter.", "The search stays in this part and takes you to piano, or soft, at measure 2, beat 1.", "markings", "measure2"),
   s("Find the previous dynamic", "Press Control+Z then Control+F to find the preceding dynamic. Use Control+J or Control+L to read the beats around it.", "You return to the mezzo forte at measure 1, beat 2.", "reading", "beat2")),
  new Lesson("listen","Listen and change speed","reader","Violin",
   s("Start a practice preview", "From the lesson’s reading, press Control+D to play from your current place. Read the playback status as the melody starts.", "The status reports playback. With Follow playback off, the reading position stays where you left it. If the status changes but the device is silent, check the media volume.", "reading", "played"),
   s("Stop playback", "Press Control+H then Control+X for Stop music. This works even if the short melody has already ended.", "Playback stops. Control+D would start the melody again if it had already finished.", "reading", "stopped"),
   s("Choose a slower speed", "Press Control+H then Control+S for Sound and playback speed. Move to Playback speed percent, open the field, replace its value with 60 and press Control+S.", "You return to Reading with the playback speed set to 60 percent. The written note lengths stay the same.", "sound", "speed60"),
   s("Listen again", "Press Control+D to play the melody at the speed you just saved. Use the same command to stop it while it plays.", "The preview runs at 60 percent of the written tempo. Set the speed back to 100 when you want the original tempo.", "reading", "played")),
  new Lesson("loop","Repeat a practice passage","reader","Violin",
   s("Choose the passage", "Press Control+U in Reading. On Loop measures, enter 1 for both First measure and Last measure, 3 for Repetitions and 60 for both speed fields. Leave count-in and pause at zero. Press Control+S.", "The saved loop covers measure 1 for three passes at 60 percent. Saving takes you back to Reading.", "loop", "loopSaved"),
   s("Start the saved loop", "Press Control+X in Reading for Start or stop saved loop.", "The first measure plays three times in total.", "reading", "looped"),
   s("Stop whenever you need", "Press Control+H then Control+X for Stop music. Use it whenever you need to interrupt a loop.", "The sound stops. Starting the saved loop again uses the same measure range and speed.", "reading", "stopped"),
   s("Try other loop choices later", "Press Control+U in Reading to return to Loop measures. Count-in gives you time to get ready. A pause leaves silence between passes. To remove the saved loop, press Control+H then Control+D on this screen.", "To repeat that first measure later, keep the loop settings and reopen this practice reading from Your readings.", "reading", "ack")),
  new Lesson("notes","Keep a practice note and bookmark","reader","Violin",
   s("Write a reminder", "At the opening beat, press Control+N and type a reminder, such as Practise slowly. Control+S saves it and returns to the music.", "The reminder is attached to measure 1, beat 1 of the lesson reading.", "note", "note"),
   s("Bookmark the place", "Press Control+B at the same beat to add a bookmark.", "Reading marks that position. Pressing Control+B again at this beat would remove the bookmark.", "reading", "bookmark"),
   s("Move away", "Press Control+M to move ahead a measure.", "You are now in measure 2. Your reminder and bookmark belong to measure 1.", "reading", "measure2"),
   s("Return to the newest bookmark", "Press Control+H then Control+B for Go to most recent bookmark. Control+W is the alternative if you need to choose from a list.", "You return to measure 1, beat 1, where you can read the reminder.", "bookmarks", "savedPlace"),
   s("Remove the bookmark and keep the note", "Press Control+W. Use F3 and Enter on Remove bookmark at Measure 1 beat 1. Leave the practice note in place for the check.", "The bookmark disappears and the reminder remains. To remove the note later, open it with Control+N, select its text with Control+A, press Delete, then save with Control+S.", "bookmarks", "noteWithoutBookmark")),
  new Lesson("firstnote","Enter your first musical note","composer","Piano",
   s("Meet a composition", "Open the lesson’s Piano project and read the part, time signature and measure count. Its upper staff is staff 1. The score will stay empty until you accept your first note.", "The practice project opens with four empty measures in 4/4.", "composer", "ack"),
   s("Prepare one note", "In Composer press Control+E. Enter C4 in the note field, set Measure to 1, Beat to 1 and Duration to quarter. Leave the other choices as they are. Move outside the field, then press Control+H then Control+U to preview.", "Review composition changes shows one proposed middle C quarter note at measure 1, beat 1.", "entry", "previewed"),
   s("Accept the reviewed note", "In Review, check that the part is Piano, staff 1, voice 1, with C4 quarter at measure 1, beat 1. Press Control+Enter to accept. If the location or note is wrong, Control+H then Control+J keeps the entry for correction.", "The project now contains one accepted note.", "review", "oneNote"),
   s("Hear the note", "Press Control+P in Composer. On Playback and looping, leave Repetitions at 1 and press Control+H then Control+A. Control+X outside a field stops playback.", "Playback starts for your accepted middle C.", "composerPlayback", "played")),
  new Lesson("piano","Write a chord and a second staff","composer","Piano",
   s("Prepare an upper-staff chord", "Press Control+E in Composer. Enter C4 + E4 + G4 in the note field, with Measure 1, Beat 1 and Duration half. In More note options use staff 1 and voice 1. Outside the fields, press Control+H then Control+U. Check the pitches together in Review, then accept with Control+Enter.", "The upper staff contains a half-note C-major chord beginning on beat 1.", "entry", "chord"),
   s("Add the lower-staff note", "Press Control+H then Control+F for a fresh entry. Enter C3, Measure 1, Beat 1 and Duration whole. Open More note options and choose staff 2, voice 1. Preview with Control+H then Control+U outside the fields, then accept in Review with Control+Enter.", "The lower C starts with the chord but lasts four beats. Staff 2 puts it in the other hand.", "freshEntry", "twoStaves"),
   s("Hear both staves", "Press Control+P in Composer, then Control+H then Control+A on Playback and looping.", "The lower C and upper chord begin together. After two beats the lower C continues alone.", "composerPlayback", "played"),
   s("Remove the lower note", "Press Control+H then Control+V and choose C3 at measure 1, beat 1 on staff 2. Use F3 and Enter on Propose removing this event. Check that only C3 is named before pressing Control+Enter in Review.", "The upper chord remains. If you selected the chord instead, cancel the proposal and choose the lower C.", "composerEvents", "chord"),
   s("Restore the deleted note", "In Compose music, press Control+Z outside a text field to undo the removal.", "The lower C sounds with the chord again. Control+Y redoes an edit you just undid during this session.", "composer", "twoStaves")),
  new Lesson("phrase","Type a short violin phrase","composer","Violin",
   s("Enter the musical instruction", "Press Control+D for Describe music and type the following line, or select Put lesson example in description with F3 and Enter.\nmeasure 1 beat 1 D5 eighth then E5 eighth then F#5 quarter then rest half", "The line describes one 4/4 measure. The equivalent shorthand is “m1 b1 D5 en then E5 en then F#5 qn then rest hn”.", "description", "ack"),
   s("Preview locally", "Press Control+Enter in Describe music for a local preview.", "Review lists D5 at beat 1, E5 at 1.5, F-sharp 5 at 2 and a half rest at 3.", "description", "previewed"),
   s("Read and accept the phrase", "Check the three pitches, the final rest and their positions. Press Control+Enter in Review to accept. If you need to revise the entry first, press Control+H then Control+J.", "The accepted Violin part fills the first measure with three notes and a rest.", "review", "phrase"),
   s("Hear and keep the phrase", "Press Control+P, then Control+H then Control+A to hear the three violin notes followed by the rest. Back in Composer, Control+S saves the editable project.", "Playback begins. Export Android composer project keeps an editable backup. Export applied music as MusicXML makes a notation copy.", "composerPlayback", "played")),
  new Lesson("vibrato050","Write and hear vibrato","composer","Violin",
   s("Prepare a marked note", "Press Control+D in Composer. Type “measure 1 beat 1 C4 half wide vibrato”. Press Control+Enter to preview and check the pitch, length and vibrato. Press Control+Enter in Review to accept.", "The applied note is a half-note C4 marked wide vibrato.", "description", "vibrato050"),
   s("Hear the expression", "Press Control+P, then Control+H then Control+A to play your note. Control+X stops it.", "The preview varies the pitch around C4. Wide vibrato has a greater pitch variation than slight vibrato. Both preserve the note’s length.", "composerPlayback", "played"),
   s("Keep editable and exchange copies", "From Composer press Control+S to keep the project. Control+H then Control+E opens the MusicXML export. For Guitar Pro, find Export applied music as Guitar Pro with F3 and press Enter.", "The Guitar Pro screen offers Save Guitar Pro file, Save MusicXML master and Save Guitar Pro and MusicXML together. The project remains available to edit.", "composer", "ack")),
  new Lesson("passage055","Add and remove a passage expression","composer","Piano",
   s("Enter music to mark", "Press Control+D. Enter “measure 1 beat 1 C4 quarter then D4 quarter”. Press Control+Enter to preview and again in Review to accept.", "Measure 1 contains C4 on beat 1 and D4 on beat 2.", "description", "expressionNotes"),
   s("Add a crescendo", "In Describe music, opened with Control+D, type “crescendo from beat 1 to beat 2”. Press Control+Enter, check the displayed endpoints, then press Control+Enter in Review.", "The crescendo extends from beat 1 to beat 2 of measure 1, from p (soft) to f (loud).", "description", "crescendo"),
   s("Remove the crescendo", "From Composer press Control+H then Control+P. Use F3 and Enter on Propose removing expression for the crescendo you added. Read the range and press Control+Enter in Review.", "The two notes remain and the crescendo is removed.", "expressions", "expressionRemoved")),
  new Lesson("measures055","Insert and delete an empty measure","composer","Piano",
   s("Prepare a note", "Press Control+D. Enter “measure 2 beat 1 C4 quarter”, preview with Control+Enter and press Control+Enter in Review.", "C4 appears at measure 2, beat 1.", "description", "measureNote"),
   s("Insert a measure before the note", "In Composer press Control+H then Control+M. Set First source measure and Last source measure to 2. Use F3 and Enter on Preview insert empty measures, read the change and accept with Control+Enter.", "The new empty bar is measure 2. The note moves to measure 3, and the piece now has five measures.", "measures", "measureInserted"),
   s("Delete the empty measure", "Open Measure tools again with Control+H then Control+M. Enter 2 for both ends of the range. Choose Preview delete measures and their music. Confirm that the selected bar is empty, then press Control+Enter.", "The piece has four measures again and C4 returns to measure 2. Control+Z in Composer undoes an accepted edit.", "measures", "measureNote")),
  new Lesson("drums050","Write named percussion hits","composer","Percussion",
   s("Prepare a drum attack", "In the Percussion practice project, press Control+D. Enter “measure 1 beat 1 Bass Drum 1 plus Closed Hi-Hat quarter then Acoustic Snare quarter”. Press Control+Enter to preview, then accept in Review with Control+Enter.", "The bass drum and closed hi-hat share beat 1. The snare starts on beat 2.", "description", "drums050"),
   s("Hear the named sounds", "Press Control+P and then Control+H then Control+A to play the percussion part. Use Control+X to stop.", "The drum preview starts with two simultaneous hits, followed by the snare.", "composerPlayback", "played"),
   s("Inspect the hit choices", "Press Control+H then Control+V. Select the first event, then Edit this event. On the form, use F3 and Enter on Choose a percussion sound. If you change a sound, move outside the text fields, preview with Control+H then Control+U, and accept in Review with Control+Enter.", "The form offers drum sound names. Timpani has a separate pitched instrument part.", "composer", "ack")),
  new Lesson("fractions057","Write fractional rhythms over a held bass","composer","Piano",
   s("Write and review the example", "From Composer press Control+D. In Music description enter the following lines.\nmeasure 1 beat 1 left hand C3 whole note\nmeasure 1 beat 1 right hand C4 plus E4 plus G4 for 1.5 beats\nbeat 2.5 E4 eighth note\nPress Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.", "The left-hand C3 lasts four beats. In the right hand, E4 starts when the 1.5-beat chord ends.", "description", "fractionalPiano"),
   s("Play the applied example", "Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen for the lower C beneath the change in the upper staff.", "The preview plays the notes you accepted. Use Control+X to stop.", "composerPlayback", "played"),
   s("Inspect the applied music", "From Composer press Control+H then Control+T to open Read added music as normal text. Check that E4 starts at beat 2.5 on the upper staff while C3 is still sounding.", "Control+S in Composer saves the editable project with these events.", "composer", "ack")),
  new Lesson("strum057","Write and repeat a guitar strum","composer","Guitar",
   s("Write and review the example", "From Composer press Control+D. In Music description enter the following phrase.\nmeasure 1 beat 1 G chord for 1.5 beats then upstrum repeat chord for 2.5 beats\nPress Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.", "Two G chords use the same six-string shape. The second is an upstrum on beat 2.5.", "description", "guitarStrum"),
   s("Play the applied example", "Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen for two attacks of the same chord. The second one comes before beat 3.", "The preview plays the notes you accepted. Use Control+X to stop.", "composerPlayback", "played"),
   s("Inspect the applied music", "From Composer press Control+H then Control+T to open Read added music as normal text. Find the upstrum on the second attack and compare its frets with the first chord.", "Control+S in Composer saves the editable project with these events.", "composer", "ack")),
  new Lesson("harmonic057","Write a guitar natural harmonic","composer","Guitar",
   s("Write and review the example", "From Composer press Control+D. In Music description enter the following phrase.\nmeasure 1 beat 1 string 1 fret 0 natural harmonic touch fret 12 for 1 beat\nPress Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.", "On the open first string, touching fret 12 produces E5 for one beat.", "description", "guitarHarmonic"),
   s("Play the applied example", "Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen for the harmonic an octave above the open first string.", "The preview plays the notes you accepted. Use Control+X to stop.", "composerPlayback", "played"),
   s("Inspect the applied music", "From Composer press Control+H then Control+T to open Read added music as normal text. Check for a natural harmonic, base fret 0 and touching fret 12.", "Control+S in Composer saves the editable project with these events.", "composer", "ack")),
  new Lesson("legato057","Write a guitar hammer-on","composer","Guitar",
   s("Write and review the example", "From Composer press Control+D. In Music description enter the following phrase.\nmeasure 1 beat 1 string 1 fret 3 for 0.5 beats then hammer-on to fret 5 for 0.5 beats\nPress Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.", "On string 1 the two notes occupy half a beat each. The second note is joined to the first by a hammer-on.", "description", "guitarLegato"),
   s("Play the applied example", "Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen for the change from G4 to A4 on the same string.", "The preview plays the notes you accepted. Use Control+X to stop.", "composerPlayback", "played"),
   s("Inspect the applied music", "From Composer press Control+H then Control+T to open Read added music as normal text. Find fret 3 on the first note and fret 5 with the hammer-on marking on the second.", "Control+S in Composer saves the editable project with these events.", "composer", "ack")),
  new Lesson("lyrics057","Write a sung word and dynamic","composer","Voice",
   s("Write and review the example", "From Composer press Control+D. In Music description enter the following phrase.\nmeasure 1 beat 1 C4 quarter mf lyric \"blue\"\nPress Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.", "The C4 quarter note carries the word blue and the dynamic mf.", "description", "sungWord"),
   s("Play the applied example", "Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen to the pitch and loudness. The practice voice uses a wordless sound.", "The preview plays the notes you accepted. Use Control+X to stop.", "composerPlayback", "played"),
   s("Inspect the applied music", "From Composer press Control+H then Control+T to open Read added music as normal text. Read the word blue and the mezzo forte marking at measure 1, beat 1.", "Control+S in Composer saves the editable project with these events.", "composer", "ack")),
  new Lesson("bow057","Add a written bow marking","composer","Violin",
   s("Enter the note", "In the bowed-string practice project press Control+D and enter “measure 1 beat 1 A4 quarter”. Preview with Control+Enter and accept with Control+Enter in Review.", "There is one quarter-note A4 to mark.", "description", "bowNote"),
   s("Set the bow direction", "Press Control+H then Control+V, select the A4 with F3 and Enter, then press Control+H then Control+G for Instrument markings. Choose Bow direction, then Down bow. Activate Preview instrument markings, check the pitch and mark, and press Control+Enter.", "The down-bow mark belongs to the A4.", "composerEvents", "bowMarked"),
   s("Find the marking again", "Press Control+H then Control+T to find the down bow in the applied text. Keep the mark for the lesson check. To clear it afterwards, select the event with Control+H then Control+V, open its markings with Control+H then Control+G, choose No bow mark, preview and accept.", "The applied text identifies the written bow direction at the note.", "composer", "ack")),
  new Lesson("harp057","Write a harp pedal diagram","composer","Harp",
   s("Enter the note", "From the Harp project press Control+D. Type “measure 1 beat 1 C4 quarter”, preview with Control+Enter and accept with Control+Enter in Review.", "The first measure contains a quarter-note C4.", "description", "oneNote"),
   s("Write the pedal setting", "Press Control+H then Control+V, select C4, then press Control+H then Control+G. Turn on Write a seven-pedal harp diagram at this event. With F3 and Enter set B pedal to Flat and F pedal to Sharp. Leave D, C, E, G and A natural. Choose Preview instrument markings and accept in Review with Control+Enter.", "The diagram has B flat, F sharp and five naturals. It is attached to C4.", "composerEvents", "harpMarked"),
   s("Inspect the applied setting", "Press Control+H then Control+T to inspect the diagram in Read added music as normal text. To keep a notation copy, press Control+H then Control+E from Composer and choose a destination for the MusicXML file.", "Both the editable project and the exported notation retain the diagram.", "composer", "ack")),
  new Lesson("timpani057","Write pitched timpani","composer","Timpani",
   s("Write and review the example", "From Composer press Control+D. In Music description enter the following phrase.\nmeasure 1 beat 1 D2 quarter then A2 quarter\nPress Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.", "The Timpani part contains D2 on beat 1 and A2 on beat 2.", "description", "pitchedTimpani"),
   s("Play the applied example", "Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen for two different pitches on the timpani.", "The preview plays the notes you accepted. Use Control+X to stop.", "composerPlayback", "played"),
   s("Inspect the applied music", "From Composer press Control+H then Control+T to open Read added music as normal text. Read back D2 and A2, each lasting a quarter note in the Timpani part.", "Control+S in Composer saves the editable project with these events.", "composer", "ack"))
 ));
 public static Lesson find(String id){for(Lesson lesson:ALL)if(lesson.id.equals(id))return lesson;return null;}
 public static final String PHRASE="measure 1 beat 1 D5 eighth then E5 eighth then F#5 quarter then rest half";
 public static final class Observation {
  public Reading reading;public ComposerScore score;public boolean practice;public int events,speed=100;public LoopSettings loop;
 }
 public static boolean ready(Step step,Observation state){
  if(!state.practice)return false;Reading r=state.reading;Reading.Position p=r==null||r.positions.isEmpty()?null:r.positions.get(r.current);
  switch(step.check){
   case "ack":return true;
   case "beat2":return p!=null&&p.measure.equals("1")&&p.beat.equals("2");
   case "measure2":return p!=null&&p.measure.equals("2");
   case "beginning":return p!=null&&p.measure.equals("1")&&p.beat.equals("1");
   case "end":return p!=null&&r.current==r.positions.size()-1;
   case "note":return p!=null&&!p.note.trim().isEmpty();
   case "bookmark":return p!=null&&p.bookmark;
   case "noteWithoutBookmark":return p!=null&&p.measure.equals("1")&&p.beat.equals("1")&&!p.bookmark&&!p.note.trim().isEmpty();
   case "savedPlace":return p!=null&&p.measure.equals("1")&&p.beat.equals("1")&&p.bookmark&&!p.note.trim().isEmpty();
   case "played":return (state.events&PLAYED)!=0;
   case "stopped":return (state.events&STOPPED)!=0;
   case "looped":return (state.events&LOOP_STARTED)!=0;
   case "previewed":return (state.events&PREVIEWED)!=0;
   case "speed60":return state.speed==60;
   case "loopSaved":return state.loop!=null&&state.loop.firstMeasure.equals("1")&&state.loop.lastMeasure.equals("1")&&state.loop.repetitions==3&&state.loop.startSpeed==60&&state.loop.targetSpeed==60&&state.loop.countIn==0&&state.loop.pauseSeconds==0;
   case "oneNote":return state.score!=null&&state.score.events.size()==1&&event(state.score,1,"1","quarter",1,"C4");
   case "chord":return state.score!=null&&state.score.events.size()==1&&event(state.score,1,"1","half",1,"C4","E4","G4");
   case "twoStaves":return state.score!=null&&state.score.events.size()==2&&event(state.score,1,"1","half",1,"C4","E4","G4")&&event(state.score,1,"1","whole",2,"C3");
   case "fractionalPiano":
    return state.score!=null&&state.score.events.size()==3&&event(state.score,1,"1","whole",2,"C3")&&
     event(state.score,1,"1","1.5 beats",1,"C4","E4","G4")&&event(state.score,1,"2.5","eighth",1,"E4");
   case "guitarStrum":
    return state.score!=null&&state.score.events.size()==2&&guitarG(state.score.events.get(0))&&
     state.score.events.get(0).beat.equals("1")&&state.score.events.get(0).duration.equals("1.5 beats")&&
     guitarG(state.score.events.get(1))&&state.score.events.get(1).beat.equals("2.5")&&state.score.events.get(1).duration.equals("2.5 beats")&&state.score.events.get(1).stroke.equals("up");
   case "guitarHarmonic":
    if(state.score==null||state.score.events.size()!=1||!event(state.score,1,"1","1 beats",1,"E5"))return false;
    ComposerScore.Pitch harmonic=state.score.events.get(0).pitches.get(0);
    return harmonic.harmonic.equals("natural")&&harmonic.string==1&&harmonic.fret==0&&harmonic.harmonicTouch==12;
   case "guitarLegato":
    return state.score!=null&&state.score.events.size()==2&&state.score.events.get(1).legato.equals("hammer-on")&&
     stringFret(state.score.events.get(0),3)&&stringFret(state.score.events.get(1),5);
   case "sungWord":
    return state.score!=null&&state.score.events.size()==1&&event(state.score,1,"1","quarter",1,"C4")&&
     state.score.events.get(0).dynamic.equals("mf")&&state.score.events.get(0).lyric.equals("blue");
   case "bowNote":return state.score!=null&&state.score.events.size()==1&&event(state.score,1,"1","quarter",1,"A4");
   case "bowMarked":
    return state.score!=null&&state.score.events.size()==1&&event(state.score,1,"1","quarter",1,"A4")&&state.score.events.get(0).bow.equals("down");
   case "harpMarked":
    return state.score!=null&&state.score.events.size()==1&&event(state.score,1,"1","quarter",1,"C4")&&
     Arrays.equals(state.score.events.get(0).harpPedals,new int[]{0,0,-1,0,1,0,0});
   case "pitchedTimpani":
    return state.score!=null&&state.score.events.size()==2&&event(state.score,1,"1","quarter",1,"D2")&&event(state.score,1,"2","quarter",1,"A2");
   case "expressionNotes":return state.score!=null&&state.score.events.size()==2&&event(state.score,1,"1","quarter",1,"C4")&&event(state.score,1,"2","quarter",1,"D4");
   case "crescendo":return state.score!=null&&state.score.spans.size()==1&&state.score.spans.get(0).kind.equals("crescendo")&&state.score.spans.get(0).startMeasure==1&&state.score.spans.get(0).startBeat.equals("1")&&state.score.spans.get(0).endMeasure==1&&state.score.spans.get(0).endBeat.equals("2");
   case "expressionRemoved":return state.score!=null&&state.score.events.size()==2&&state.score.spans.isEmpty();
   case "measureNote":return state.score!=null&&state.score.measures==4&&event(state.score,2,"1","quarter",1,"C4");
   case "measureInserted":return state.score!=null&&state.score.measures==5&&event(state.score,3,"1","quarter",1,"C4");
   case "vibrato050":return state.score!=null&&state.score.events.size()==1&&event(state.score,1,"1","half",1,"C4")&&state.score.events.get(0).vibrato.equals("wide");
   case "drums050":return state.score!=null&&state.score.events.size()==2&&state.score.events.get(0).pitches.size()==2&&state.score.events.get(1).pitches.size()==1&&state.score.events.get(0).pitches.stream().anyMatch(n->n.percussionKey==36)&&state.score.events.get(0).pitches.stream().anyMatch(n->n.percussionKey==42)&&state.score.events.get(1).pitches.get(0).percussionKey==38;
   case "phrase":return state.score!=null&&state.score.events.size()==4&&event(state.score,1,"1","eighth",1,"D5")&&event(state.score,1,"1.5","eighth",1,"E5")&&event(state.score,1,"2","quarter",1,"F#5")&&event(state.score,1,"3","half",1);
   default:return false;
  }
 }
 private static boolean guitarG(ComposerScore.Event e){
  if(e.pitches.size()!=6)return false;
  int[] frets={0,3,3,0,0,2,3};
  for(ComposerScore.Pitch pitch:e.pitches)
   if(pitch.string<1||pitch.string>6||pitch.fret!=frets[pitch.string])return false;
  return true;
 }
 private static boolean stringFret(ComposerScore.Event e,int fret){
  return e.pitches.size()==1&&e.pitches.get(0).string==1&&e.pitches.get(0).fret==fret;
 }
 private static boolean event(ComposerScore score,int measure,String beat,String duration,int staff,String... names){
  for(ComposerScore.Event e:score.events){if(e.measure!=measure||!e.beat.equals(beat)||!e.duration.equals(duration)||e.staff!=staff||e.voice!=1||e.pitches.size()!=names.length)continue;HashSet<String> actual=new HashSet<>();for(ComposerScore.Pitch p:e.pitches)if(p.percussionKey<0)actual.add(ComposerScore.canonicalPitch(p.name));if(actual.equals(new HashSet<>(Arrays.asList(names))))return true;}return false;
 }
 public static ComposerScore practiceMusic()throws Exception{
  ComposerScore score=new ComposerScore();score.title="Original SpeakTab learning melody";score.measures=2;score.parts.clear();score.parts.add(new ComposerScore.Part("p1","Melody","Violin"));
  String[] pitches={"C4","D4","E4","G4","F4","E4","D4","C4"};for(int i=0;i<pitches.length;i++){ComposerScore.Event e=new ComposerScore.Event();e.part="p1";e.measure=i/4+1;e.beat=String.valueOf(i%4+1);e.duration="quarter";if(i==1)e.dynamic="mf";if(i==4)e.dynamic="p";e.pitches.add(new ComposerScore.Pitch(pitches[i]));score.events.add(e);}score.validate();return score;
 }
 private GuidedLessons(){}
}
