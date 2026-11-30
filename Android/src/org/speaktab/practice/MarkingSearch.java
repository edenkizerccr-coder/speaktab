package org.speaktab.practice;
import java.util.*;
final class MarkingSearch {
 static final String[] KINDS={"Dynamics","Bends","Slides","Trills","Vibrato","Palm mute","Let ring","All markings"};
 static boolean matches(Reading.Position p,String kind){String t=p.markingText.toLowerCase(Locale.ROOT);switch(kind){case "Dynamics":return t.contains("dynamics:")||t.contains("dynamics ")||t.contains("crescendo")||t.contains("diminuendo")||t.contains("decrescendo")||t.contains("dynamic ");case "Bends":return t.contains("bend");case "Slides":return t.contains("slide");case "Trills":return t.contains("trill");case "Vibrato":return t.contains("vibrato");case "Palm mute":return t.contains("palm mute");case "Let ring":return t.contains("let ring");default:return !t.isEmpty();}}
 static int next(Reading r,int direction,String kind){int size=r.positions.size();for(int step=1;step<=size;step++){int i=Math.floorMod(r.current+direction*step,size);if(matches(r.positions.get(i),kind))return i;}return -1;}
}
