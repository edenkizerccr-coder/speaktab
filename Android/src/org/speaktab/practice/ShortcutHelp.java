package org.speaktab.practice;

import java.util.*;

/** Short, screen-specific command descriptions shared by the app and documents. */
public final class ShortcutHelp {
 private ShortcutHelp(){}
 public static final class Entry {
  public final String key,action;
  Entry(String key,String action){this.key=key;this.action=action;}
  public String text(boolean dots){
   String hint="";
   if(dots){String[] chords=key.split(" then ");StringBuilder out=new StringBuilder();
    for(String chord:chords){String letter=chord.startsWith("Control+")?chord.substring(8):"";String braille=DOTS.get(letter);if(braille==null){out.setLength(0);break;}if(out.length()>0)out.append(" then ");out.append("Control with dots ").append(braille);}
    if(out.length()>0)hint=chords.length==1?" Braille dots "+DOTS.get(key.substring(8))+".":" Braille: "+out+".";
   }
   return key+": "+action+hint;
  }
 }
 public static final class Section {
  public final String title;public final List<Entry> entries;
  Section(String title,Entry... entries){this.title=title;this.entries=Collections.unmodifiableList(Arrays.asList(entries));}
 }
 private static Entry e(String key,String action){return new Entry(key,action);}
 private static Section s(String title,Entry... entries){return new Section(title,entries);}
 private static final Map<String,String> DOTS=new LinkedHashMap<>();
 static {String[] dots={"1","1-2","1-4","1-4-5","1-5","1-2-4","1-2-4-5","1-2-5","2-4","2-4-5","1-3","1-2-3","1-3-4","1-3-4-5","1-3-5","1-2-3-4","1-2-3-4-5","1-2-3-5","2-3-4","2-3-4-5","1-3-6","1-2-3-6","2-4-5-6","1-3-4-6","1-3-4-5-6","1-3-5-6"};for(int i=0;i<dots.length;i++)DOTS.put(String.valueOf((char)('A'+i)),dots[i]);}
 private static final Section FILES=s("Library and Reading screens",
  e("Control+O","Open file. Select a score, a reading, a PDF or an exported Android composition."),
  e("Control+Q","Open the screen for typing a question to ChatGPT."),
  e("Control+C","Open Composer when no text is selected."),
  e("Control+E","Open AI Teacher to ask questions aloud."));
 private static final Section MOVE=s("Reading music",
  e("Control+J","Move to the previous beat."),e("Control+L","Move to the next beat."),
  e("Control+P","Move to the previous measure."),e("Control+M","Move to the next measure."),
  e("Control+Left Arrow","Move to the previous beat."),e("Control+Right Arrow","Move to the next beat."),
  e("Control+Up Arrow","Move to the previous measure."),e("Control+Down Arrow","Move to the next measure."),
  e("Control+G","Open Go to measure and beat."),
  e("Control+R","Return to the music text at your current place."),
  e("Control+I","Switch between regular note descriptions and compact string-fret pairs when the score supplies fingering."),
  e("F3 then Enter on Music details and files, then F3 then Enter on Nashville numbers","Choose off, the supplied major key, or an explicit major tonic for reading supplied chord symbols as Nashville numbers."),
  e("Control+T","Open Reading information. For fretted parts, it includes any supplied tuning and capo."),
  e("Control+S","Save changes to a reading in Your readings."));
 private static final Section MUSIC=s("Two step music commands in Reading",
  e("Control+Z then Control+B","Go to the beginning of this music part."),
  e("Control+Z then Control+T","Go to the end of this music part."),
  e("Control+Z then Control+E","Open Full explanation of this beat."),
  e("Control+Z then Control+L","Read supplied lyrics at this beat."),
  e("Control+Z then Control+N","Move to the next supplied chord change."),
  e("Control+Z then Control+P","Move to the previous supplied chord change."),
  e("Control+Z then Control+M","Move to the next supplied marking."),
  e("Control+Z then Control+D","Move to the next supplied dynamic; wrap within this part."),
  e("Control+Z then Control+F","Move to the previous supplied dynamic; wrap within this part."),
  e("Control+Z then Control+S","Open Find musical markings and choose a type."),
  e("Control+Z then Control+J","Move to the previous supplied marking."),
  e("Control+Z then Control+V","Switch text and experimental Braille music for supported MusicXML, one measure at a time."),
  e("Escape","Cancel the pending sequence. Finish both chords within ten seconds, outside editable fields."));
 private static final Section NOTES=s("Practice notes and bookmarks in Reading",
  e("Control+N","Write a practice note at your current place, or edit it."),
  e("Control+B","Bookmark your current place. Press again here to remove it."),
  e("Control+F","Move to the next place with a practice note."),
  e("Control+W","Open the list of bookmarks and places with practice notes."));
 private static final Section PLAY=s("Playing and repeating music in Reading",
  e("Control+D","Play music from your current place. Press again to stop."),
  e("F3 then Enter from the score","Toggle Follow playback in the written score or Braille viewer."),
  e("Control+U","Open settings for repeating a range of measures."),
  e("Control+X","Start the saved loop, or stop music that is playing."),
  e("Control+Y","Open your saved, named ranges of measures."));
 private static final Section VOICE=s("Voice commands in Reading",
  e("Control+V","Start listening for spoken commands. Press again to stop listening."));
 private static final Section TEACHER=s("AI Teacher screen",
  e("Control+O","Connect AI Teacher and begin continuous listening."),
  e("Control+S","Resume microphone after a pause."),
  e("Control+F","Pause microphone without ending the conversation."),
  e("Control+X","End the conversation and turn off the microphone."));
 private static final Section COMPOSER=s("Composer when you are not typing",
  e("Control+N","Create a new composition."),
  e("Control+E","Enter musical notes, chords or rests."),
  e("Control+D","Open Describe music to write a musical instruction."),
  e("F3 then Enter on Nashville major tonic","Choose the key center for entering number chords. Review and accept the choice before Describe music."),
  e("Control+R","Review the changes you have prepared."),
  e("Control+P","Open playback and repeat settings for your composition."),
  e("Control+X","Stop music playback."),
  e("Control+Z","Undo the last change to your music."),
  e("Control+Y","Redo the change you just undid."));
 private static final Section COMPOSER_FILES=s("Saving and opening Composer projects",
  e("Control+S","Save the composition and your unfinished work."),
  e("Control+O","Open file. Select a score, a reading, a PDF or an exported Android composition."));
 private static final Section DESCRIBE=s("Describe music screen",
  e("Control+Enter","Preview your musical instruction without changing the music."));
 private static final Section REVIEW=s("Review composition changes screen",
  e("Control+Enter","Accept the changes shown here and save the updated music."));
 private static final Section QUESTION=s("ChatGPT question field",
  e("Enter","Send the question you have typed."));
 private static final Section EDIT=s("When typing text",
  e("Control+A","Select all text in the field."),
  e("Control+C","Copy the selected text."),
  e("Control+V","Paste text from the clipboard."));
 private static final Section NOTE_SAVE=s("Practice note editing screen",
  e("Control+S","Save the practice note and return to reading music."));
 private static final Section NAV=s("Selecting buttons and text fields",
  e("F3","Move to the next control."),e("Space+F3","Move to the previous control."),
  e("Enter","Activate the selected button, or open a text field for editing."),
  e("F4 or Space+E","Go back to the previous screen."));
 private static final Section ACTIONS=lessonActions(null);
 static Section lessonActions(java.util.Collection<Character> available){
  ArrayList<Entry> entries=new ArrayList<>();
  entries.add(e("Control+H then Control+H","Outside a text field, list the visible, enabled buttons on this screen. Use F3 to select a button and Enter to activate it. Press Escape to cancel a pending sequence."));
  for(LessonKeys.Action action:LessonKeys.ALL)if(available==null||available.contains(action.key))entries.add(e(LessonKeys.chord(action.key),action.label+". "+action.help));
  return new Section("Two step actions outside text fields",entries.toArray(new Entry[0]));
 }
 private static final Section HELP=s("Opening and closing keyboard help",
  e("Control+K","Open keyboard help. Press again to close it."));
 private static final Section GUIDE=s("Complete Android guide",
  e("F3 and Enter","In Library, choose Help and testing, then Complete Android guide. In the guide, choose Contents and open a chapter by name."),
  e("F4 or Space+E","From a chapter, go back to its entry in Contents. From Contents, go back to Help and testing."));
 public static List<Section> all(){return Collections.unmodifiableList(Arrays.asList(FILES,MOVE,MUSIC,NOTES,PLAY,VOICE,TEACHER,COMPOSER,COMPOSER_FILES,DESCRIBE,REVIEW,QUESTION,NOTE_SAVE,EDIT,NAV,GUIDE,ACTIONS,HELP));}
 public static String contextTitle(String page){if(page.equals("Reading"))return "Reading";if(page.equals("Library"))return "Library";if(page.startsWith("Composer"))return "Composer";if(page.equals("Voice — AI Teacher"))return "AI Teacher";if(page.equals("Position practice note")||page.equals("General practice notes"))return "Practice note editing";if(page.equals("Ask ChatGPT"))return "ChatGPT questions";return page;}
 public static List<Section> forScreen(String page,String composerView,String saveLabel,boolean returnToReading){
  return forScreen(page,composerView,saveLabel,returnToReading,false);
 }
 public static List<Section> forScreen(String page,String composerView,String saveLabel,boolean returnToReading,boolean editing){
  ArrayList<Section> result=new ArrayList<>();
  if(page.equals("Reading"))Collections.addAll(result,MOVE,MUSIC,NOTES,PLAY,VOICE,FILES);
  else if(page.equals("Library"))result.add(FILES);
  else if(page.equals("Guide chapter")||page.equals("Guide contents")||page.equals("Help and testing"))result.add(GUIDE);
  else if(page.startsWith("Composer")){Collections.addAll(result,COMPOSER,COMPOSER_FILES);if(composerView.equals("Describe music"))result.add(DESCRIBE);if(composerView.equals("Review composition changes"))result.add(REVIEW);result.add(EDIT);}
  else if(page.equals("Voice — AI Teacher"))result.add(TEACHER);
  else if(page.equals("Position practice note")||page.equals("General practice notes")){Collections.addAll(result,NOTE_SAVE,EDIT);}
  else {if(page.equals("Ask ChatGPT"))result.add(QUESTION);if(!saveLabel.isEmpty())result.add(s("Saving this screen",e("Control+S","Use the "+saveLabel+" button.")));if(editing||page.equals("Ask ChatGPT")||!saveLabel.isEmpty())result.add(EDIT);}
  if(returnToReading&&!page.equals("Reading"))result.add(s("Returning to your music",e("Control+R","Return to the open music reading.")));
  Collections.addAll(result,NAV,lessonActions(Collections.emptyList()),HELP);return Collections.unmodifiableList(result);
 }
 public static String text(List<Section> sections,boolean dots){StringBuilder out=new StringBuilder();for(Section section:sections){if(out.length()>0)out.append('\n');out.append(section.title).append('\n');for(Entry entry:section.entries)out.append(entry.text(dots)).append('\n');}return out.toString().trim();}
 public static String fullText(){return "SpeakTab Android keyboard shortcuts\nHold Control while entering the letter. For a two step command, release the first letter and enter the second Control chord within ten seconds. Do not add Space.\n\n"+text(all(),false);}
 public static String brailleLetters(){StringBuilder out=new StringBuilder("Braille letter dots\n");for(Map.Entry<String,String> row:DOTS.entrySet())out.append(row.getKey()).append(": dots ").append(row.getValue()).append(".\n");return out.toString().trim();}
}
