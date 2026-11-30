package org.speaktab.practice;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** BANA 2015, sections 2.1 and 2.4. Rhythm signs can give two values. */
final class BrailleMeasureRhythm {
    private static final String[] LARGER = { "eighth", "quarter", "half", "whole" };
    private static final String[] SMALLER = { "128th", "64th", "32nd", "16th" };
    static final int CONTEXT = 0, LONG = 1, SHORT = 2;

    private BrailleMeasureRhythm() {}

    static final class Sign {
        final String[] durations;
        final int[] ticks;
        Sign(int value, int dots, int mode, int actual) {
            String prefix = ComposerScore.rhythmDots(dots);
            String suffix = actual==3?" triplet":actual==5?" quintuplet":actual==7?" septuplet":actual==9?" nonuplet":"";
            durations = mode == LONG ? new String[]{prefix + LARGER[value] + suffix} :
                mode == SHORT ? new String[]{prefix + SMALLER[value] + suffix} :
                new String[]{prefix + LARGER[value] + suffix, prefix + SMALLER[value] + suffix};
            int units = (ComposerScore.QUARTER / 2 << value) * (16 - (8 >> dots));
            int normal=actual==3?2:actual==9?8:actual==1?1:4;
            int larger=exactUnits(units,actual,normal),smaller=exactUnits(units,actual*16,normal);
            ticks = mode == LONG ? new int[]{larger} : mode == SHORT ? new int[]{smaller} : new int[]{larger,smaller};
        }

        private static int exactUnits(int units,int actual,int normal){return units*normal%actual==0?units*normal/actual:-1;}

        private Sign(String duration,int length){
            durations=new String[]{duration};
            ticks=new int[]{8*length};
        }

        static Sign wholeMeasureRest(long ticks){
            for(String type:new String[]{"whole","half","quarter","eighth","16th","32nd","64th","128th"})
                for(String prefix:new String[]{"","dotted ","double dotted ","triple dotted "})
                    try{
                        String duration=prefix+type;
                        if(ComposerScore.duration(duration).ticks==ticks)return new Sign(duration,(int)ticks);
                    }catch(IllegalArgumentException ignored){}
            throw new IllegalArgumentException("This whole-measure rest needs a duration outside the supported timing grid.");
        }
    }

    private static final class Path {
        final Path previous;
        final String duration;
        Path(Path previous, String duration) { this.previous = previous; this.duration = duration; }
    }

    static String[] resolve(List<Sign> signs, long available, boolean requireFull, int measure) {
        available *= 8;
        Map<Long, Path> choices = new HashMap<>();
        choices.put(0L, new Path(null, ""));
        for (Sign sign : signs) {
            Map<Long, Path> next = new HashMap<>();
            for (Map.Entry<Long, Path> prior : choices.entrySet())
                for (int i = 0; i < sign.durations.length; i++) {
                    long used = prior.getKey() + sign.ticks[i];
                    if (used > available || sign.ticks[i] <= 0 || sign.ticks[i] % 8 != 0) continue;
                    // A null path records two or more interpretations with the same total.
                    next.put(used, next.containsKey(used) || prior.getValue() == null ? null : new Path(prior.getValue(), sign.durations[i]));
                }
            choices = next;
        }
        Path path = null;
        if (requireFull) {
            ComposerScore.require(choices.containsKey(available), "The rhythm does not fill measure " + measure + ". Check its meter and Braille note values.");
            path = choices.get(available);
        } else {
            ComposerScore.require(!choices.isEmpty(), "The rhythm goes past the end of measure " + measure + ".");
            if (choices.containsKey(available)) path = choices.get(available);
            else if (choices.size() == 1) path = choices.values().iterator().next();
        }
        ComposerScore.require(path != null, "More than one rhythm fits measure " + measure + ". Add a larger- or smaller-value sign to make the intended rhythm clear.");
        String[] result = new String[signs.size()];
        for (int i = result.length - 1; i >= 0; i--, path = path.previous) result[i] = path.duration;
        return result;
    }
}
