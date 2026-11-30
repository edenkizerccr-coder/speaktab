package org.speaktab.practice;

import java.util.Locale;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/** Converts a supplied chord symbol to or from degrees of an explicitly chosen major tonic. */
public final class NashvilleNumbers {
 public static final String[] MAJOR_TONICS={"Cb","Gb","Db","Ab","Eb","Bb","F","C","G","D","A","E","B","F#","C#"};
 private static final String LETTERS="CDEFGAB";
 private static final int[] NATURAL={0,2,4,5,7,9,11};
 private static final int[] MAJOR_SCALE={0,2,4,5,7,9,11};
 private static final Pattern CHORD=Pattern.compile("^([A-Ga-g])([#b]?)([A-Za-z0-9#b+°øΔ()\\-]*)(?:/([A-Ga-g])([#b]?))?$");
 private static final Pattern NUMBER=Pattern.compile("^([b#]?)([1-7])([A-Za-z0-9#b+°øΔ()\\-]*)(?:/([b#]?)([1-7]))?$",Pattern.CASE_INSENSITIVE);
 private NashvilleNumbers(){}

 public static String tonicForFifths(int fifths){return fifths>=-7&&fifths<=7?MAJOR_TONICS[fifths+7]:"";}
 public static boolean supportedTonic(String tonic){for(String candidate:MAJOR_TONICS)if(candidate.equals(tonic))return true;return false;}
 private static String plain(String value){return value==null?"":value.trim().replace('♯','#').replace('♭','b');}
 private static int letter(String note){return LETTERS.indexOf(Character.toUpperCase(note.charAt(0)));}
 private static int pitch(String note){int at=letter(note);if(at<0)return -1;int value=NATURAL[at];for(int i=1;i<note.length();i++)value+=note.charAt(i)=='#'?1:note.charAt(i)=='b'?-1:100;return Math.floorMod(value,12);}
 private static String degree(String note,String tonic){
  int root=letter(note),key=letter(tonic);if(root<0||key<0)return "";
  int index=Math.floorMod(root-key,7),expected=Math.floorMod(pitch(tonic)+MAJOR_SCALE[index],12);
  int change=Math.floorMod(pitch(note)-expected+6,12)-6;
  if(change<-2||change>2)return "";
  return (change<0?"bb".substring(0,-change):change>0?"##".substring(0,change):"")+(index+1);
 }
 private static String note(String accidental,int degree,String tonic){
  int index=degree-1,key=letter(tonic),target=Math.floorMod(pitch(tonic)+MAJOR_SCALE[index]+(accidental.equals("b")?-1:accidental.equals("#")?1:0),12);
  int written=(key+index)%7,change=Math.floorMod(target-NATURAL[written]+6,12)-6;
  if(change<-1||change>1)return "";
  return ""+LETTERS.charAt(written)+(change<0?"b":change>0?"#":"");
 }
 /** Empty means the label is unknown and must be kept verbatim. */
 public static String toNumber(String supplied,String tonic){
  if(!supportedTonic(tonic))return "";Matcher match=CHORD.matcher(plain(supplied));if(!match.matches())return "";
  String root=degree(match.group(1).toUpperCase(Locale.ROOT)+match.group(2),tonic);
  if(root.isEmpty())return "";
  String bass="";if(match.group(4)!=null){bass=degree(match.group(4).toUpperCase(Locale.ROOT)+match.group(5),tonic);if(bass.isEmpty())return "";}
  return root+match.group(3)+(bass.isEmpty()?"":"/"+bass);
 }
 /** Empty means the entered number cannot be expressed by the supported chord spelling. */
 public static String toChord(String supplied,String tonic){
  if(!supportedTonic(tonic))return "";Matcher match=NUMBER.matcher(plain(supplied));if(!match.matches())return "";
  String root=note(match.group(1).toLowerCase(Locale.ROOT),Integer.parseInt(match.group(2)),tonic);
  if(root.isEmpty())return "";
  String bass="";if(match.group(5)!=null){bass=note(match.group(4).toLowerCase(Locale.ROOT),Integer.parseInt(match.group(5)),tonic);if(bass.isEmpty())return "";}
  return root+match.group(3)+(bass.isEmpty()?"":"/"+bass);
 }
}
