package org.speaktab.practice;

/** Modifier + ordinary letters, including letters entered on a Braille keyboard. */
public final class KeyboardCommands {
 private KeyboardCommands(){}
 public static String resolve(char letter,boolean control,boolean alt,boolean shift,boolean readingScreen,boolean libraryScreen,boolean saveAvailable,boolean editable,boolean selected){
  char c=Character.toLowerCase(letter);
  if(editable&&shift)return "";
  if(((c=='c'||c=='v')&&editable)||(c=='c'&&selected))return "";
  return resolve(letter,control,alt,shift,readingScreen,libraryScreen,saveAvailable);
 }
 public static boolean repeatable(String command){return command.equals("previousBeat")||command.equals("nextBeat")||command.equals("previousMeasure")||command.equals("nextMeasure");}
 public static String resolve(char letter,boolean control,boolean alt,boolean shift,boolean readingScreen,boolean libraryScreen,boolean saveAvailable){
  if(alt||!control)return "";
  char c=Character.toLowerCase(letter);
  if(shift)return "";
  if(control){
   if(c=='k')return "help";
   if(c=='s'&&saveAvailable)return "save";
   if((readingScreen||libraryScreen)&&c=='o')return "open";
   if((readingScreen||libraryScreen)&&c=='q')return "ask";
   if((readingScreen||libraryScreen)&&c=='c')return "composer";
   if((readingScreen||libraryScreen)&&c=='e')return "teacher";
   if(!readingScreen)return "";
   switch(c){case 'j':return "previousBeat";case 'l':return "nextBeat";case 'p':return "previousMeasure";case 'm':return "nextMeasure";case 'g':return "go";case 'n':return "note";case 'b':return "bookmark";case 'r':return "read";case 't':return "information";case 'i':return "pairs";case 'd':return "play";case 'u':return "loopSettings";case 'x':return "loop";case 'y':return "passages";case 'f':return "nextNote";case 'w':return "bookmarks";case 'v':return "voice";default:return "";}
  }
  return "";
 }
 public static String help(){return ShortcutHelp.fullText();}
}
