package org.speaktab.practice;

import java.util.Locale;

/** Extra Control chords for on-screen actions. Existing direct shortcuts take their ordinary routes. */
final class LessonKeys {
 static final class Action {
  final char key;
  final String label;
  final String help;
  private final String[] names;
  Action(char key,String label,String help,String... names){this.key=key;this.label=label;this.help=help;this.names=names;}
  boolean matches(String name){
   for(String value:names)if(value.endsWith("*")?name.startsWith(value.substring(0,value.length()-1)):name.equals(value))return true;
   return false;
  }
 }
 static final Action[] ALL={
  new Action('l',"Learn by doing","Open Learn by doing from Library, Reading, Help and testing, Composer projects, Compose music or How to compose. Select a lesson to begin or reopen its practice copy.","Learn by doing"),
  new Action('o',"Open this step's task","On the panel of an active guided lesson, open the real task screen for the current step. This leaves the step uncompleted.","Open this step's task"),
  new Action('c',"Check or continue the lesson","On an active lesson panel, continue an introductory step or check your practice work. A successful check advances the lesson or completes its final step. An unmet condition leaves the current step open with feedback.","Check this step and continue","Check and finish lesson","Continue lesson"),
  new Action('q',"Pause lesson","On an active lesson panel, pause the instructions and keep your place and practice work. Resume from Learn by doing.","Pause lesson"),
  new Action('n',"Create new score","Open Instrument for the first part to create a score. This works outside text fields while SpeakTab is ready for another action, including in Library, Reading or Composer. Cancel leaves the current project in place.","Create new score","Create a new composition"),
  new Action('b',"Go to most recent bookmark","From Reading’s Practice tools or Bookmarks and notes, move to the most recently added bookmark in this reading. The bookmark choice in the list appears once a bookmark exists.","Go to most recent bookmark"),
  new Action('x',"Stop music","In Reading’s Playback and looping group, on Compose music or on Composition playback and looping, stop audio that is preparing or playing. The current score and saved loop settings are retained.","Stop music"),
  new Action('s',"Sound and playback speed","From Reading, open Sound and playback speed to change the sound source, sample instrument or practice speed for playback.","Sound and playback speed"),
  new Action('d',"Clear saved loop","On Loop measures, remove this reading’s saved loop settings. Clear saved loop appears only after settings have been saved for this reading.","Clear saved loop"),
  new Action('f',"Start a fresh music entry","On Compose music, open a fresh note-entry form. If entry work would be replaced, review the Replace unfinished entry and Keep unfinished entry choices before continuing.","Start a fresh music entry"),
  new Action('u',"Preview this entry","In Enter notes, chords or rests, leave the field you were editing and preview the entered event. A valid entry opens its review. Invalid input remains available to correct.","Preview this entry"),
  new Action('j',"Cancel proposal and keep entry","On Review composition changes, cancel the pending proposal while retaining the entry that produced it. The applied score is unchanged.","Cancel proposal and keep entry"),
  new Action('a',"Play applied composition","On Composition playback and looping, play the applied score over the selected measure range using the displayed playback settings.","Play applied composition"),
  new Action('e',"Export MusicXML or readable reading","From Reading, open Export readable reading to write a text copy. On Compose music, export applied music as MusicXML. If unfinished work is present, review the applied-only export choice.","Export applied music as MusicXML","Export readable reading"),
  new Action('m',"Measure tools","On Compose music, open Measure tools. Choose the source range and operation, then preview an insertion, copy or deletion before it changes the score.","Measure tools"),
  new Action('p',"Expression over a passage","On Compose music, open Expression over a passage. Enter the kind and endpoints, then preview the written change.","Expression over a passage"),
  new Action('v',"Read or edit applied events","On Compose music, open Applied composition events. Select an applied event to read it, edit it or propose its removal.","Read or edit applied events"),
  new Action('t',"Read added music as normal text","On Compose music, open Added music as normal text. Read the applied score, including its notes and expression boundaries.","Read added music as normal text"),
  new Action('g',"Instrument markings","On Selected composition event, open Instrument markings for an applied Violin, Viola, Cello or Harp event. The fields depend on the part. Preview the markings before accepting them.","Instrument markings"),
  new Action('i',"PDF and score repair","From Library or Reading, open PDF and score repair. Choose a PDF or MusicXML original, continue saved work or prepare a website request.","PDF and score repair"),
  new Action('r',"Return to lessons","From an information topic opened in Learn by doing, return to the lesson list and choose another topic or lesson.","Return to lessons"),
  new Action('w',"Remove this saved reading","From Reading’s Music details and files, request removal of this saved reading. Review Remove reading or Keep reading. A temporary reading has no saved library entry to remove.","Remove this saved reading"),
  new Action('y',"Open Library","Outside a text field while SpeakTab is ready for another action, return to Library. If the active reading is temporary, respond to the save prompt. If Library is already open, SpeakTab reports that you are there.")
 };
 private long prefix=-1;
 void cancel(){prefix=-1;}
 boolean pending(long now){if(prefix>=0&&(now<prefix||now-prefix>10000))cancel();return prefix>=0;}
 boolean isPrefix(char key){return Character.toLowerCase(key)=='h';}
 void start(long time){prefix=time;}
 static Action find(char key){for(Action action:ALL)if(action.key==Character.toLowerCase(key))return action;return null;}
 static String chord(char key){return "Control+H then Control+"+String.valueOf(key).toUpperCase(Locale.ROOT);}
}

