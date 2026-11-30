package org.speaktab.practice;

import java.util.*;

/** A closed local command language. Recognized words never become AI prompts. */
public final class VoiceCommands {
 public static String teacherShortcut(char letter,boolean control,boolean alt,boolean shift,boolean editing){if(!control||alt||shift||editing)return "";switch(Character.toLowerCase(letter)){case 'o':return "connect";case 's':return "speak";case 'f':return "finish";case 'x':return "end";default:return "";}}
 public static String grammar()throws Exception{return grammar(true);}
 public static String grammar(boolean requireName)throws Exception{
  org.json.JSONArray phrases=new org.json.JSONArray();ArrayList<String> simple=new ArrayList<>(SIMPLE.keySet());Collections.sort(simple);for(String command:simple)phrases.put("speak tab "+command);
  String[] numbers={"zero","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety","hundred","thousand"};
  for(String measure:numbers){phrases.put("speak tab go to measure "+measure);phrases.put("speak tab go to bar "+measure);for(String beat:numbers)phrases.put("speak tab go to measure "+measure+" beat "+beat);}
  phrases.put("and").put("point").put("[unk]").put("speak tab start");
  if(!requireName){
   int size=phrases.length();
   for(int i=0;i<size;i++){
    String phrase=phrases.getString(i);
    if(phrase.startsWith("speak tab ")&&!phrase.equals("speak tab start"))phrases.put(phrase.substring(10));
   }
  }
  return phrases.toString();
 }
 public static final class Command {
  public final String action,destination;
  Command(String action,String destination){this.action=action;this.destination=destination;}
 }
 private static final Map<String,String> SIMPLE=new HashMap<>();
 static {
  for(String[] pair:new String[][]{{"go to beginning","beginning"},{"go to the beginning","beginning"},{"go to beginning of music","beginning"},{"go to the beginning of the music","beginning"},{"go to end","end"},{"go to the end","end"},{"go to end of music","end"},{"go to the end of the music","end"},{"next beat","nextBeat"},{"previous beat","previousBeat"},{"next measure","nextMeasure"},{"previous measure","previousMeasure"},{"play","play"},{"play music","play"},{"play this beat","playBeat"},{"play this measure","playMeasure"},{"stop","stop"},{"stop music","stop"},{"start loop","startLoop"},{"stop loop","stop"},{"loop settings","loopSettings"},{"read music","read"},{"read current music","read"},{"go to most recent bookmark","recentBookmark"},{"next bookmark","nextBookmark"},{"previous bookmark","previousBookmark"},{"stop listening","stopListening"},{"voice commands help","voiceHelp"}})SIMPLE.put(pair[0],pair[1]);
 }
 public static Command parse(String recognized){return parse(recognized,true);}
 public static Command parse(String recognized,boolean requireName){
  if(recognized==null||recognized.length()>500)return null;
  String text=recognized.toLowerCase(Locale.ROOT).trim().replaceAll("[,.!?]$","").replaceAll("\\s+"," ");
  if(text.equals("speak tab start")||text.equals("speaktab start"))return new Command("enableShortCommands","");
  if(text.equals("speak tab stop")||text.equals("speaktab stop"))return new Command("pauseShortCommands","");
  if(text.equals("speak tab stop listening")||text.equals("speaktab stop listening"))return new Command("stopMicrophone","");
  if(text.startsWith("speak tab "))text=text.substring(10);else if(text.startsWith("speaktab "))text=text.substring(9);else if(requireName)return null;
  if(SIMPLE.containsKey(text))return new Command(SIMPLE.get(text),"");
  String prefix=text.startsWith("go to measure ")?"go to measure ":text.startsWith("go to bar ")?"go to bar ":"";
  if(prefix.isEmpty())return null;text=text.substring(prefix.length());String[] parts=text.split("(?: and)? beat ",-1);if(parts.length>2)return null;
  Integer measure=whole(parts[0]);if(measure==null||measure<1||measure>99999)return null;
  if(parts.length==1)return new Command("go",String.valueOf(measure));
  String[] decimal=parts[1].split(" point ",-1);if(decimal.length>2)return null;Integer beat=whole(decimal[0]);if(beat==null||beat<1||beat>999)return null;
  String fraction="";if(decimal.length==2){String raw=decimal[1].trim();if(raw.matches("[0-9]{1,4}"))fraction=raw;else {for(String word:raw.split(" ")){int digit=Arrays.asList(DIGITS).indexOf(word);if(digit<0)return null;fraction+=digit;}if(fraction.isEmpty()||fraction.length()>4)return null;}}
  return new Command("go",measure+" "+beat+(fraction.isEmpty()?"":"."+fraction));
 }
 private static final String[] DIGITS={"zero","one","two","three","four","five","six","seven","eight","nine"};
 static Integer whole(String raw){
  String text=raw.trim().replace('-',' ');if(text.matches("[0-9]{1,5}"))return Integer.valueOf(text);if(text.isEmpty())return null;
  String[] small={"zero","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"};String[] tens={"twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"};
  int total=0,group=0,last=0;boolean usedHundred=false,usedThousand=false;
  for(String word:text.split(" ")){
   if(word.equals("and")){if(group==0&&total==0)return null;continue;}
   int n=Arrays.asList(small).indexOf(word),ten=Arrays.asList(tens).indexOf(word);
   if(n>=0){if(last==1||last==3||last==2&&(n<1||n>9))return null;group+=n;last=1;}
   else if(ten>=0){if(last!=0&&last!=4)return null;group+=(ten+2)*10;last=2;}
   else if(word.equals("hundred")){if(usedHundred||group<1||group>9||last!=1)return null;group*=100;usedHundred=true;last=4;}
   else if(word.equals("thousand")){if(usedThousand||group<1||group>99)return null;total=group*1000;group=0;last=0;usedHundred=false;usedThousand=true;}
   else return null;
  }
  return total+group;
 }
 public static String help(){return "In Reading, Control+V turns the command microphone on or off. Or use F3 and Enter on Start listening and return to reading. When ready, say SpeakTab start. Say the short command by itself, then pause. Commands run locally.\n\nGo to beginning. Go to end.\nGo to measure four. Go to measure four beat three. Go to measure four beat three point two five.\nNext beat. Previous beat. Next measure. Previous measure.\nPlay music. Play this beat. Play this measure. Stop music.\nStart loop. Stop loop. Loop settings.\nRead music. Go to most recent bookmark. Next bookmark. Previous bookmark.\n\nSay SpeakTab stop to pause commands. The microphone stays on to hear SpeakTab start again. Control+V or SpeakTab stop listening turns the microphone off completely. Leaving Reading or starting AI Teacher also stops the microphone. While commands are active, the older Speak tab prefix still works. Use Stop music for playback. Voice Go accepts numeric measure labels. Use the Go box for other labels.";}
}
