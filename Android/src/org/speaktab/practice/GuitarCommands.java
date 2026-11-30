package org.speaktab.practice;

/** Two Control chords, confined to non-editable Reading controls. */
public final class GuitarCommands {
 private long started=-1;
 public void cancel(){started=-1;}
 public boolean pending(long now){if(started>=0&&(now<started||now-started>10000))cancel();return started>=0;}
 public static String action(char letter){switch(Character.toLowerCase(letter)){
  case 'd':return "nextDynamic";case 'f':return "previousDynamic";case 's':return "findMarkings";case 'b':return "beginning";case 't':return "end";case 'e':return "explanation";case 'l':return "lyrics";case 'n':return "nextChord";case 'p':return "previousChord";case 'm':return "nextMarking";case 'j':return "previousMarking";case 'v':return "brailleView";default:return "";
 }}
 public boolean claims(char letter,boolean control,boolean alt,boolean shift,boolean reading,boolean editable,boolean selected,long now){
  if(!reading||editable||selected||!control||alt||shift){cancel();return false;}
  return Character.toLowerCase(letter)=='z'||pending(now)&&!action(letter).isEmpty();
 }
 public String accept(char letter,long now){if(Character.toLowerCase(letter)=='z'){started=now;return "musicPrefix";}if(!pending(now))return "";cancel();return action(letter);}
}
