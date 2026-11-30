package org.speaktab.practice;

import org.json.JSONObject;

/** Validated practice-loop choices. Zero repetitions means continue until Stop. */
public final class LoopSettings {
 public String firstMeasure="",lastMeasure="";
 public int repetitions=0,startSpeed=100,targetSpeed=100,step=5,every=2,countIn=0;
 public double pauseSeconds=0;
 public void validate(){
  require(repetitions>=0&&repetitions<=10000,"Repetitions must be 0 for until Stop, or 1 to 10000.");
  require(startSpeed>=25&&startSpeed<=200&&targetSpeed>=startSpeed&&targetSpeed<=200,"Choose starting and target speeds from 25 to 200 percent, with target at least the starting speed.");
  require(step>=1&&step<=100&&every>=1&&every<=1000,"Choose a speed increase from 1 to 100 percent and 1 to 1000 repetitions per increase.");
  require(countIn>=0&&countIn<=16,"Count-in must be 0 to 16 quarter-note clicks.");
  require(Double.isFinite(pauseSeconds)&&pauseSeconds>=0&&pauseSeconds<=60,"Pause between repetitions must be 0 to 60 seconds.");
 }
 public int speedFor(long zeroBasedRepetition){
  validate();require(zeroBasedRepetition>=0,"Invalid repetition number.");
  long groups=Math.min((targetSpeed-startSpeed+step-1)/step,zeroBasedRepetition/every);
  return (int)Math.min(targetSpeed,startSpeed+groups*step);
 }
 public boolean hasNext(long completed){return repetitions==0||completed<repetitions;}
 public int[] range(Reading reading){
  validate();int first=reading.find(firstMeasure,""),last=reading.find(lastMeasure,"");
  require(first>=0&&last>=first,"Choose existing first and last measures in reading order.");
  int measure=reading.positions.get(last).measureIndex;
  while(last+1<reading.positions.size()&&reading.positions.get(last+1).measureIndex==measure)last++;
  return new int[]{first,last+1};
 }
 public JSONObject json()throws org.json.JSONException{validate();return new JSONObject().put("firstMeasure",firstMeasure).put("lastMeasure",lastMeasure).put("repetitions",repetitions).put("startSpeed",startSpeed).put("targetSpeed",targetSpeed).put("step",step).put("every",every).put("countIn",countIn).put("pauseSeconds",pauseSeconds);}
 public static LoopSettings read(String text)throws org.json.JSONException{JSONObject o=new JSONObject(text);LoopSettings s=new LoopSettings();s.firstMeasure=o.getString("firstMeasure");s.lastMeasure=o.getString("lastMeasure");s.repetitions=o.getInt("repetitions");s.startSpeed=o.getInt("startSpeed");s.targetSpeed=o.getInt("targetSpeed");s.step=o.getInt("step");s.every=o.getInt("every");s.countIn=o.getInt("countIn");s.pauseSeconds=o.getDouble("pauseSeconds");s.validate();return s;}
 static void require(boolean condition,String message){if(!condition)throw new IllegalArgumentException(message);}
}
