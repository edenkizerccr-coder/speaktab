package org.speaktab.practice;

/** Control shortcuts preserve text editing; every action also has a native button. */
public final class ComposerCommands {
 private ComposerCommands(){}
 public static String resolve(char letter,boolean enter,boolean control,boolean alt,boolean shift,boolean editing,String screen){
  if(!control||alt||shift)return "";
  if(enter){if(screen.equals("Review composition changes"))return "apply";return screen.equals("Describe music")?"local":"";}
  char c=Character.toLowerCase(letter);
  switch(c){case 's':return "save";case 'o':return "open";case 'p':return "play";default:break;}
  if(editing)return "";
  switch(c){case 'n':return "new";case 'z':return "undo";case 'y':return "redo";case 'x':return "stop";case 'd':return "describe";case 'e':return "entry";case 'r':return "review";default:return "";}
 }
}
