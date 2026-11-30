package org.speaktab.practice;

import java.util.*;

/** Resolves written ties in a single part, staff and voice. */
final class ComposerTies {
    private final Map<ComposerScore.Pitch, ComposerScore.Pitch> next = new IdentityHashMap<>();
    private final Map<ComposerScore.Pitch, ComposerScore.Pitch> previous = new IdentityHashMap<>();
    private final Map<ComposerScore.Pitch, Long> ends = new IdentityHashMap<>();

    ComposerTies(ComposerScore score) {
        if (score.events.stream().noneMatch(e->e.pitches.stream().anyMatch(p->p.tieNext))) return;
        Map<String, Map<Long, ComposerScore.Event>> lanes = new HashMap<>();
        for (ComposerScore.Event event : score.events)
            lanes.computeIfAbsent(lane(event), k->new HashMap<>()).put(score.start(event), event);
        for (ComposerScore.Event event : score.events) {
            if (event.pitches.stream().noneMatch(p->p.tieNext)) continue;
            long end = score.end(event);
            ComposerScore.Event following = lanes.get(lane(event)).get(end);
            for (ComposerScore.Pitch pitch : event.pitches) {
                if (!pitch.tieNext) continue;
                ComposerScore.Pitch match = following==null ? null : following.pitches.stream().filter(p->same(pitch,p)).findFirst().orElse(null);
                ComposerScore.require(pitch.percussionKey<0 && match!=null && !previous.containsKey(match),
                    "A tie from "+pitch.name+" in measure "+event.measure+" needs the next matching note in the same staff and voice. Remove the tie before moving or replacing a tied note.");
                next.put(pitch,match);
                previous.put(match,pitch);
                ends.put(match,score.end(following));
            }
        }
    }

    private static String lane(ComposerScore.Event event) {return event.part+"/"+event.staff+"/"+event.voice;}
    private static boolean same(ComposerScore.Pitch a,ComposerScore.Pitch b) {
        return a.percussionKey==b.percussionKey && a.name.equals(b.name) && a.string==b.string;
    }
    ComposerScore.Pitch preceding(ComposerScore.Pitch pitch) {return previous.get(pitch);}
    long soundingEnd(ComposerScore.Pitch pitch,long writtenEnd) {
        while (next.containsKey(pitch)) pitch=next.get(pitch);
        return ends.getOrDefault(pitch,writtenEnd);
    }
}
