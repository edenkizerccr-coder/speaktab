package org.speaktab.practice;
import java.util.HashMap;

/** One action per physical press, including shortcuts delivered without key-up. */
public final class ShortcutPresses {
 private final HashMap<Integer,long[]> presses=new HashMap<>();
 public boolean accept(int key,long downTime){return accept(key,downTime,downTime,0);}
 public boolean accept(int key,long downTime,long eventTime,int repeats){
  if(downTime==0&&eventTime==0&&repeats==0){presses.put(key,new long[]{0,0});return true;}
  long[] previous=presses.get(key);
  if(previous!=null&&previous[0]==downTime&&(repeats>0||previous[1]==eventTime))return false;
  presses.put(key,new long[]{downTime,eventTime});return true;
 }
 public void released(int key){presses.remove(key);}
}
