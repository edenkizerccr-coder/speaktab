package org.speaktab.practice;

/** One editor and two explicit stages for a Braille keyboard's Go command. */
public final class GoEntry {
 public enum Phase { MEASURE, BEAT, CONFIRM }
 public enum Kind { STAGE, TARGET, ERROR, IGNORED }
 public static final class Result {
  public final Kind kind;public final String fieldText,message;public final int target;
  private Result(Kind kind,String fieldText,String message,int target){this.kind=kind;this.fieldText=fieldText;this.message=message;this.target=target;}
 }
 private final Reading reading;
 private Phase phase=Phase.MEASURE;
 private String measure="";
 private String proposedInput="",proposedBeat="";
 private int proposedTarget=-1;
 private long stageChangedAt=Long.MIN_VALUE;
 private boolean beatEnterReleased;
 public GoEntry(Reading reading){this.reading=reading;}
 public Phase phase(){return phase;}
 public String measure(){return measure;}
 private static Result stage(String text,String message){return new Result(Kind.STAGE,text,message,-1);}
 private static Result error(String text,String message){return new Result(Kind.ERROR,text,message,-1);}
 private static Result target(int index,String message){return new Result(Kind.TARGET,"",message,index);}
 public Result enter(String fieldText,long now,boolean fromEditor){return enter(fieldText,now,fromEditor,false);}
 public Result enter(String fieldText,long now,boolean fromEditor,boolean hardwareEvent){
  if(phase==Phase.CONFIRM){
   if(!Reading.normalizeGoText(fieldText).equals(proposedInput)){changeMeasure();return enter(fieldText,now,fromEditor,hardwareEvent);}
   if(fromEditor&&(hardwareEvent&&!beatEnterReleased||!hardwareEvent&&now>=stageChangedAt&&now-stageChangedAt<100))return new Result(Kind.IGNORED,fieldText,"",-1);
   return target(proposedTarget,"Confirmed measure "+measure+", beat "+proposedBeat+".");
  }
  if(phase==Phase.BEAT){
   // The same physical Enter can reach both Android editor and key listeners.
   if(fromEditor&&Reading.normalizeGoText(fieldText).isEmpty()&&(hardwareEvent&&!beatEnterReleased||!hardwareEvent&&now>=stageChangedAt&&now-stageChangedAt<100))return new Result(Kind.IGNORED,fieldText,"",-1);
   return resolveBeat(fieldText);
  }
  String typed=Reading.normalizeGoText(fieldText);
  if(typed.isEmpty())return error(fieldText,"Enter a measure number or label, or choose Use current measure.");
  java.util.ArrayList<Reading.GoInput> compact=reading.compactGoCandidates(typed);
  boolean separated=typed.indexOf(' ')>=0;
  if(separated&&reading.find(typed,"")>=0){
   String[] parts=typed.split(" ");
   if(parts.length==2&&parts[1].matches("[0-9]+(?:\\.[0-9]+)?")&&reading.find(parts[0],parts[1])>=0)
    return error(fieldText,"SpeakTab received "+describe(fieldText)+". This could name a whole measure or a measure and beat. Choose Go to measure start for the whole measure, or enter the measure first and the beat second.");
  }
  if(!separated&&(compact.size()>1||reading.find(typed,"")>=0&&!compact.isEmpty())){
   String example=compact.get(0).measure+" "+compact.get(0).beat;
   return error(fieldText,"SpeakTab received "+describe(fieldText)+". That could name more than one musical place. Type the measure and beat with a space, such as "+example+", or choose Go to measure start for a whole measure.");
  }
  Reading.GoInput parsed=reading.goInput(typed,"",false);
  if(parsed.combined){
   int first=reading.find(parsed.measure,"");
   if(first>=0){
    measure=reading.positions.get(first).measure;
    Result result=resolveBeat(parsed.beat);
    if(result.kind==Kind.TARGET){
     if(!separated){phase=Phase.CONFIRM;stageChangedAt=now;beatEnterReleased=false;proposedInput=typed;proposedBeat=parsed.beat;proposedTarget=result.target;
      return stage(fieldText,"SpeakTab received "+describe(fieldText)+". This may mean measure "+measure+", beat "+parsed.beat+". Press Enter again to confirm, or change the measure.");}
     return target(result.target,"Read "+describe(fieldText)+" as measure "+measure+", beat "+parsed.beat+".");
    }
    phase=Phase.BEAT;stageChangedAt=now;beatEnterReleased=false;
    return error(parsed.beat,result.message);
   }
  }
  int first=reading.find(typed,"");
  if(first<0)return error(fieldText,"SpeakTab received "+describe(fieldText)+" as a measure. No such measure was found. For measure and beat together, use a space, such as 4 3, or move directly to the adjacent Beat field.");
  measure=reading.positions.get(first).measure;phase=Phase.BEAT;stageChangedAt=now;beatEnterReleased=false;
  return stage("","Measure "+measure+" selected. Type a beat and press Enter, or press Enter now for the measure start.");
 }
 public Result useCurrentMeasure(long now){
  if(reading.positions.isEmpty())return error("","This reading has no positions.");
  String current=reading.positions.get(reading.current).measure;
  if(current.isEmpty())return error("","This reading has no measure labels.");
  measure=current;phase=Phase.BEAT;stageChangedAt=now;beatEnterReleased=false;
  return stage("","Measure "+measure+" selected. Type a beat and press Enter, or press Enter now for the measure start.");
 }
 public Result measureStart(String fieldText){
  if(phase==Phase.BEAT)return resolveBeat("");
  String typed=Reading.normalizeGoText(fieldText);
  if(typed.isEmpty()){
   if(reading.positions.isEmpty()||reading.positions.get(reading.current).measure.isEmpty())return error(fieldText,"Enter a measure number or label.");
   typed=reading.positions.get(reading.current).measure;
  }
  int first=reading.find(typed,"");
  if(first<0)return error(fieldText,"SpeakTab received "+describe(fieldText)+" as a measure. No such measure was found.");
  return target(first,"Measure "+reading.positions.get(first).measure+" start.");
 }
 public void enterReleased(){if(phase==Phase.BEAT||phase==Phase.CONFIRM)beatEnterReleased=true;}
 public Result changeMeasure(){phase=Phase.MEASURE;measure="";proposedInput="";proposedBeat="";proposedTarget=-1;stageChangedAt=Long.MIN_VALUE;beatEnterReleased=false;return stage("","Enter a measure number or label.");}
 private Result resolveBeat(String fieldText){
  String beat=Reading.normalizeGoText(fieldText);
  int at=reading.find(measure,beat);
  if(at>=0)return target(at,"Measure "+measure+(beat.isEmpty()?" start.":", beat "+beat+"."));
  String available=reading.beatsInMeasure(measure);
  return error(fieldText,"SpeakTab received beat "+describe(fieldText)+" in measure "+measure+". No separate reading position was found."+(available.isEmpty()?"":" Available beats: "+available+".")+" Try another beat or choose Go to measure start.");
 }
 private static String describe(String raw){
  if(raw==null||raw.isEmpty())return "nothing";
  StringBuilder out=new StringBuilder("\"");int count=0;
  for(int at=0;at<raw.length()&&count<60;){int cp=raw.codePointAt(at);at+=Character.charCount(cp);count++;
   if(cp==0x2800)out.append("[Braille blank]");else if(cp==0xa0)out.append("[nonbreaking space]");
   else if(Character.isWhitespace(cp)||Character.isSpaceChar(cp)||cp==0x200b)out.append("[space]");
   else if(Character.isISOControl(cp))out.append("[control]");else out.appendCodePoint(cp);
  }
  if(count==60&&raw.codePointCount(0,raw.length())>60)out.append("...");
  return out.append('"').toString();
 }
}
