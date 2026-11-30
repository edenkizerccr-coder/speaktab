package org.speaktab.practice;

import java.util.LinkedHashSet;

/** Resolve a complete Go destination without guessing where merged digits split. */
public final class GoDestination {
 public static final class Result {
  public final int target;
  public final String message;
  private Result(int target,String message){this.target=target;this.message=message;}
  public boolean found(){return target>=0;}
 }

 private static Result found(int target){return new Result(target,"");}
 private static Result error(String message){return new Result(-1,message);}

 public static Result resolve(Reading reading,String raw){
  String entry=Reading.normalizeGoText(raw);
  if(entry.isEmpty())return error("Enter a measure, such as 4, or a measure and beat separated by a space, such as 4 3.");
  boolean wholeOnly=entry.regionMatches(true,0,"measure ",0,8),beatOnly=!wholeOnly&&entry.regionMatches(true,0,"beat ",0,5);
  if(wholeOnly)entry=entry.substring(8);else if(beatOnly)entry=entry.substring(5);
  if(entry.isEmpty())return error("Enter a destination after measure or beat.");
  int wholeMeasure=beatOnly?-1:reading.find(entry,"");
  if(wholeOnly)return wholeMeasure>=0?found(wholeMeasure):error("No measure matches "+entry+".");
  LinkedHashSet<Integer> beatTargets=new LinkedHashSet<>();
  String knownMeasure="",missingBeat="";
  for(int split=entry.indexOf(' ');split>=0;split=entry.indexOf(' ',split+1)){
   String measure=entry.substring(0,split),beat=entry.substring(split+1);
   if(measure.isEmpty()||beat.isEmpty()||reading.find(measure,"")<0)continue;
   int target=reading.find(measure,beat);
   if(target>=0)beatTargets.add(target);
   else if(knownMeasure.isEmpty()){knownMeasure=measure;missingBeat=beat;}
  }
  if(beatTargets.size()>1)return error("That entry could name more than one beat. Use a bookmark or navigate from a nearby measure.");
  if(wholeMeasure>=0&&!beatTargets.isEmpty())return error("That text names both a whole measure and a beat. Type measure "+entry+" for the whole measure, or beat "+entry+" for the beat.");
  if(!beatTargets.isEmpty())return found(beatTargets.iterator().next());
  if(wholeMeasure>=0)return found(wholeMeasure);
  if(!knownMeasure.isEmpty())return error("No separate position at beat "+missingBeat+" in measure "+knownMeasure+". Available beats: "+reading.beatsInMeasure(knownMeasure)+".");
  return error("No measure matches "+entry+". For a beat, put a space between measure and beat, such as 4 3.");
 }
}
