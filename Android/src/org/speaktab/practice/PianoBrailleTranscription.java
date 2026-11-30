package org.speaktab.practice;

import java.util.*;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/** Writes BANA keyboard parallels as six-dot BRF. */
final class PianoBrailleTranscription {
    private static final int WIDTH = 40;
    private static final String UPPER_DIGITS = "JABCDEFGHI";
    private static final String LETTERS = "CDEFGAB";
    private static final String[] DURATIONS = {"whole","half","quarter","eighth","16th","32nd","64th","128th"};
    private static final Pattern PITCH = Pattern.compile("([CDEFGAB])([#bx]*)(-?\\d+)");

    private PianoBrailleTranscription() {}

    static String fromMusicXml(byte[] data, String name) throws Exception {
        ComposerXmlImport imported = ComposerXmlImport.readForBraille(data, name);
        List<String> measures=transcribe(imported,false);
        return String.join("\n",measures).replace("\n","\r\n")+"\r\n";
    }

    static List<String> liveMeasures(byte[] data,String name,int partIndex) throws Exception {
        return transcribe(ComposerXmlImport.readBraillePart(data,name,partIndex),true);
    }

    private static List<String> transcribe(ComposerXmlImport imported,boolean live) {
        Set<String> missing = new TreeSet<>(imported.omittedDetails);
        missing.remove("printed clef and staff layout"); // The ordinary keyboard parallel uses hand signs.
        ComposerScore.require(missing.isEmpty(), "This score needs Braille signs for " + String.join(", ", missing) + ".");
        return transcribe(imported.score, imported.implicitRests, imported.repeatStarts, imported.repeatEnds,
            imported.writtenKeys,imported.writtenEndings,imported.writtenBarlines,live);
    }

    static int adjacentLineStart(String cells, int caret, int direction) {
        int position = Math.max(0, Math.min(caret, cells.length()));
        int lineStart = cells.lastIndexOf('\n', position - 1) + 1;
        int separator = direction < 0 ? lineStart - 1 : cells.indexOf('\n', position);
        if (separator < 0) return -1;
        return direction < 0 ? cells.lastIndexOf('\n', separator - 1) + 1 : separator + 1;
    }

    static String unicode(String brf) {
        StringBuilder result = new StringBuilder();
        for (char cell : brf.toCharArray())
            result.append(cell == '\r' || cell == '\n' ? cell : (char)(0x2800 + BrailleMusicEntry.asciiMask(cell)));
        return result.toString();
    }

    private static List<String> transcribe(ComposerScore score, Set<ComposerScore.Event> implicit, Set<Integer> repeatStarts, Set<Integer> repeatEnds,
                                     Map<Integer,Integer> writtenKeys,Map<Integer,String> endings,
                                     Map<Integer,String> barlines,boolean live) {
        score.validate(true);
        ComposerScore.require(score.parts.size()==1,"Choose a score with one instrument part.");
        ComposerScore.Part part=score.parts.get(0);
        String instrument=part.instrument;
        ComposerScore.require(!instrument.equals("Percussion"),
            "This score needs an instrument-specific layout outside the current transcription.");
        boolean parallel=part.grand();
        boolean downward=!instrument.equals("Cello")&&!instrument.equals("Bass");
        int writtenOctaves=part.writtenOctave()?1:0;
        Hairpins hairpins=new Hairpins(score);
        Map<Integer,List<ComposerScore.Event>> measures = new HashMap<>();
        for (ComposerScore.Event entry : score.events)
            if (!implicit.contains(entry)) measures.computeIfAbsent(entry.measure,k->new ArrayList<>()).add(entry);
        Set<ComposerScore.Event> down = new HashSet<>(), up = new HashSet<>();
        Set<ComposerScore.Event> slurred=new HashSet<>();
        Set<ComposerScore.Event> converging=new HashSet<>(),shortStarts=new HashSet<>();
        Map<ComposerScore.Event,ComposerScore.Event> shortEnds=new IdentityHashMap<>();
        Set<ComposerScore.Event> bracketStarts=new HashSet<>(),bracketEnds=new HashSet<>();
        for (ComposerExpression.Span span : score.spans) {
            if(span.kind.equals("crescendo")||span.kind.equals("diminuendo"))continue;
            ComposerScore.Event begin=expressionEvent(measures, span.startMeasure, span.staff, span.voice, span.startBeat);
            ComposerScore.Event end=expressionEvent(measures, span.endMeasure, span.staff, span.voice, span.endBeat);
            if(span.kind.equals("slur")){
                List<ComposerScore.Event> phrase=new ArrayList<>();
                long first=score.start(begin),last=score.start(end);
                for(ComposerScore.Event note:score.events)
                    if(note.staff==span.staff&&note.voice==span.voice&&score.start(note)>=first&&score.start(note)<=last)phrase.add(note);
                phrase.sort(Comparator.comparingLong(score::start));
                boolean shortPhrase=phrase.size()>=2&&phrase.size()<=4&&phrase.stream().noneMatch(ComposerScore.Event::rest);
                for(int i=1;i<phrase.size()&&shortPhrase;i++)
                    shortPhrase=score.end(phrase.get(i-1))==score.start(phrase.get(i));
                if(shortPhrase){
                    shortStarts.add(begin);
                    shortEnds.put(end,phrase.get(phrase.size()-2));
                    slurred.addAll(phrase.subList(0,phrase.size()-1));
                }
                else{bracketStarts.add(begin);bracketEnds.add(end);}
            }else{
                down.add(begin);
                up.add(end);
            }
        }
        shortEnds.forEach((end,previous)->{if(shortStarts.contains(end))converging.add(previous);});
        ComposerTies ties = new ComposerTies(score);
        Set<ComposerScore.Pitch> entering = Collections.newSetFromMap(new IdentityHashMap<>());
        Map<ComposerScore.Pitch,Integer> pitchMeasures = new IdentityHashMap<>();
        for (ComposerScore.Event entry : score.events)
            for (ComposerScore.Pitch pitch : entry.pitches) pitchMeasures.put(pitch,entry.measure);
        for (ComposerScore.Event entry : score.events) for (ComposerScore.Pitch pitch : entry.pitches) {
            ComposerScore.Pitch prior=ties.preceding(pitch);
            if(prior!=null&&pitchMeasures.get(prior)!=entry.measure) entering.add(pitch);
        }
        List<String> completeMeasures = new ArrayList<>(score.measures);
        ComposerScore.Meter oldMeter = null;
        int oldFifths=0;
        int numberWidth=number(score.measures-(score.pickupTicks>0?1:0)).length();
        for (int number=1; number<=score.measures; number++) {
            List<String> output = new ArrayList<>();
            ComposerScore.Meter meter = score.meterAt(number);
            StringBuilder heading = new StringBuilder();
            int fifths=writtenKeys.getOrDefault(number,oldFifths);
            if (number==1||fifths!=oldFifths) {
                int cancellations=Integer.signum(oldFifths)==Integer.signum(fifths)
                    ? Math.max(0,Math.abs(oldFifths)-Math.abs(fifths)):Math.abs(oldFifths);
                appendKeySigns(heading,cancellations,"*");
                appendKeySigns(heading,Math.abs(fifths),fifths<0?"<":"%");
            }
            if (oldMeter==null || oldMeter.numerator!=meter.numerator || oldMeter.denominator!=meter.denominator)
                heading.append('#').append(number(meter.numerator)).append(meter.denominator);
            if (heading.length()>0) output.add(live?heading.toString():" ".repeat((WIDTH-heading.length())/2)+heading);
            List<ComposerScore.Event> events = measures.getOrDefault(number, Collections.emptyList());
            String label=number(number-(score.pickupTicks>0?1:0));
            String prefix=" ".repeat(numberWidth-label.length())+label+" ";
            String closingBar=repeatEnds.contains(number)?"<2":
                "light-light".equals(barlines.get(number))?"<K'":
                barlines.containsKey(number)||number==score.measures?"<K":"";
            writeOpeningExpressions(output,events,1,prefix.length()+(parallel?2:1),number,live);
            String right = hand(score,number,events,1,fifths,entering,down,up,slurred,converging,bracketStarts,bracketEnds,hairpins,downward,writtenOctaves);
            if(!parallel){
                String line=repeatStarts.contains(number)?"<7"+right:right;
                if(endings.containsKey(number))line=volta(endings.get(number),line,number);
                line+=closingBar;
                String lead=" ".repeat(numberWidth-label.length())+"#"+label+" ";
                if(live)output.add(wholeLine(lead,"",line));
                else output.addAll(wrapHand(lead,"",line,number));
                completeMeasures.add(String.join("\n",output));
                oldMeter=meter;
                oldFifths=fifths;
                continue;
            }
            String left = hand(score,number,events,2,fifths,entering,down,up,slurred,converging,bracketStarts,bracketEnds,hairpins,false,0);
            if (repeatStarts.contains(number)) { right="<7"+right;left="<7"+left; }
            if(endings.containsKey(number)){right=volta(endings.get(number),right,number);left=volta(endings.get(number),left,number);}
            right+=closingBar;
            left+=closingBar;
            if(live){
                output.add(wholeLine(prefix,".>",right));
                writeOpeningExpressions(output,events,2,prefix.length()+2,number,true);
                output.add(wholeLine(" ".repeat(prefix.length()),"_>",left));
                completeMeasures.add(String.join("\n",output));
                oldMeter=meter;
                oldFifths=fifths;
                continue;
            }
            List<String> rightLines=wrapHand(prefix,".>",right,number);
            List<String> leftLines=wrapHand(" ".repeat(prefix.length()),"_>",left,number);
            if(rightLines.size()>1&&leftLines.size()>1){
                require(events.stream().noneMatch(entry->entry.staff==2&&ComposerScore.beatTicks(entry.beat)==0&&
                    expressions(entry).stream().anyMatch(PianoBrailleTranscription::longExpression)),number,"a left-hand expression above a divided parallel");
                divideParallel(output,prefix,right,left,events,meter,number);
            }else{
                output.addAll(rightLines);
                writeOpeningExpressions(output,events,2,prefix.length()+2,number,false);
                output.addAll(leftLines);
            }
            completeMeasures.add(String.join("\n",output));
            oldMeter=meter;
            oldFifths=fifths;
        }
        return completeMeasures;
    }

    private static void writeOpeningExpressions(List<String> output,List<ComposerScore.Event> events,int staff,int indent,int measure,boolean live){
        String padding=" ".repeat(indent);
        for(ComposerScore.Event entry:events){
            if(entry.staff!=staff||ComposerScore.beatTicks(entry.beat)!=0)continue;
            for(String expression:expressions(entry)){
                if(!longExpression(expression))continue;
                String normalized=expression.replaceAll("\\s+"," ");
                require(normalized.matches("[A-Za-z]+\\.?( [A-Za-z]+\\.?)+"),measure,
                    "an expression with punctuation or letters outside the supported text table");
                String expressionCells=">"+normalized.toUpperCase(Locale.ROOT).replace('.','\'')+">";
                if(live){output.add(padding+expressionCells);continue;}
                String line=padding;
                for(String word:expressionCells.split(" ")){
                    require(padding.length()+word.length()<=WIDTH,measure,"a word wider than a Braille line");
                    if(line.length()>padding.length()&&line.length()+1+word.length()>WIDTH){output.add(line);line=padding;}
                    if(line.length()>padding.length())line+=" ";
                    line+=word;
                }
                output.add(line);
            }
        }
    }

    private static List<String> expressions(ComposerScore.Event entry){
        List<String> expressions=new ArrayList<>();
        for(String text:entry.words.split("\n"))if(!text.trim().isEmpty())expressions.add(text.trim());
        return expressions;
    }

    private static boolean longExpression(String text){return text.chars().anyMatch(Character::isWhitespace);}

    private static String volta(String ending,String music,int measure){
        String label=ending.replace(" ","");
        require(label.matches("^[1-9][0-9]*(?:[-,][1-9][0-9]*)*$"),measure,"an alternate ending without numeric labels");
        return "#"+label.replace(",","#")+((BrailleMusicEntry.asciiMask(music.charAt(0))&7)!=0?"'":"")+music;
    }

    // BANA 28.1.1 and 29.3.1. Keep both hands at the same point without changing note lengths.
    private static void divideParallel(List<String> output,String prefix,String right,String left,List<ComposerScore.Event> events,
                                       ComposerScore.Meter meter,int measure){
        List<List<ComposerScore.Event>> hands=Arrays.asList(new ArrayList<>(),new ArrayList<>());
        for(ComposerScore.Event entry:events)hands.get(entry.staff-1).add(entry);
        String[][] cells={right.split("\u0001"),left.split("\u0001")};
        for(int i=0;i<2;i++){
            List<ComposerScore.Event> hand=hands.get(i);
            hand.sort(Comparator.comparingLong(entry->ComposerScore.beatTicks(entry.beat)));
            require(hand.stream().map(entry->entry.voice).distinct().count()==1&&hand.size()==cells[i].length,measure,
                "two dense hands with in-accords that need a divided parallel");
        }
        Map<Long,Integer> leftPositions=new HashMap<>();
        for(int i=0;i<hands.get(1).size();i++)leftPositions.put(ComposerScore.beatTicks(hands.get(1).get(i).beat),i);
        List<int[]> cuts=new ArrayList<>();
        cuts.add(new int[]{0,0});
        for(int i=1;i<hands.get(0).size();i++){
            Integer j=leftPositions.get(ComposerScore.beatTicks(hands.get(0).get(i).beat));
            if(!hands.get(0).get(i).rest()&&j!=null&&j>0&&!hands.get(1).get(j).rest()&&
                tupletBoundary(hands.get(0),i)&&tupletBoundary(hands.get(1),j))cuts.add(new int[]{i,j});
        }
        cuts.add(new int[]{cells[0].length,cells[1].length});
        int current=0;
        int beatTicks=ComposerScore.QUARTER*4/meter.denominator;
        while(current<cuts.size()-1){
            int[] from=cuts.get(current);
            String number=current==0?prefix:prefix.stripTrailing()+"'";
            String indent=" ".repeat(number.length());
            int best=current,bestBeat=current;
            for(int i=current+1;i<cuts.size();i++){
                int[] to=cuts.get(i);
                boolean more=i<cuts.size()-1;
                String upper=parallelSegment(number,".>",cells[0],from[0],to[0],more);
                String lower=parallelSegment(indent,"_>",cells[1],from[1],to[1],more);
                if(upper.length()>WIDTH||lower.length()>WIDTH)break;
                best=i;
                if(!more||ComposerScore.beatTicks(hands.get(0).get(to[0]).beat)%beatTicks==0)bestBeat=i;
            }
            require(best>current,measure,"two dense hands with no shared place to divide the parallel");
            if(best<cuts.size()-1&&bestBeat>current)best=bestBeat;
            int[] to=cuts.get(best);
            output.add(parallelSegment(number,".>",cells[0],from[0],to[0],best<cuts.size()-1));
            output.add(parallelSegment(indent,"_>",cells[1],from[1],to[1],best<cuts.size()-1));
            current=best;
        }
    }

    private static boolean tupletBoundary(List<ComposerScore.Event> hand,int next){
        int position=0;
        for(int i=0;i<next;i++)position=position==0?ComposerScore.duration(hand.get(i).duration).actual-1:position-1;
        return position==0;
    }

    private static String parallelSegment(String prefix,String sign,String[] groups,int from,int through,boolean more){
        String first=groups[from].replace("\u0002","").replace("\u0003","");
        String separator=(BrailleMusicEntry.asciiMask(first.charAt(0))&7)!=0?"'":"";
        StringBuilder result=new StringBuilder(prefix).append(sign).append(separator).append(first);
        for(int i=from+1;i<through;i++)result.append(withoutRunOverOctave(groups[i]));
        if(more)result.append('"');
        return result.toString();
    }

    private static final class Hairpins {
        final Map<ComposerScore.Event,String> opening=new IdentityHashMap<>(),closing=new IdentityHashMap<>();

        Hairpins(ComposerScore score){
            for(ComposerExpression.Span span:score.spans){
                boolean crescendo=span.kind.equals("crescendo");
                if(!crescendo&&!span.kind.equals("diminuendo"))continue;
                long begin=ComposerExpression.begin(score,span),end=ComposerExpression.end(score,span);
                List<Timed> affected=new ArrayList<>();
                for(ComposerScore.Event entry:score.events){
                    if(!entry.part.equals(span.part)||entry.staff!=span.staff||entry.voice!=span.voice||entry.rest())continue;
                    long tick=score.start(entry);
                    if(tick>=begin&&tick<end)affected.add(new Timed(score,entry));
                }
                require(!affected.isEmpty(),span.startMeasure,"a hairpin without any affected notes");
                affected.sort(Comparator.comparingLong(note->note.start));
                opening.merge(affected.get(0).entry,crescendo?">C":">D",String::concat);
                closing.merge(affected.get(affected.size()-1).entry,crescendo?">3":">4",String::concat);
            }
        }
    }

    private static void appendKeySigns(StringBuilder heading,int count,String sign) {
        heading.append(count<=3?sign.repeat(count):"#"+number(count)+sign);
    }

    private static String number(int value) {
        StringBuilder result = new StringBuilder();
        for (char digit : Integer.toString(value).toCharArray()) result.append(UPPER_DIGITS.charAt(digit-'0'));
        return result.toString();
    }

    private static String wholeLine(String prefix,String sign,String music){
        StringBuilder line=new StringBuilder(handLead(prefix,sign,music));
        for(String group:music.split("\u0001"))line.append(withoutRunOverOctave(group));
        return line.toString();
    }

    private static String handLead(String prefix,String sign,String music){
        return prefix+sign+(!sign.isEmpty()&&(BrailleMusicEntry.asciiMask(music.charAt(0))&7)!=0?"'":"");
    }

    private static List<String> wrapHand(String prefix,String sign,String music,int measure) {
        String lead=handLead(prefix,sign,music);
        List<String> lines=new ArrayList<>();
        StringBuilder line=new StringBuilder(lead);
        for(String encoded:music.split("\u0001")){
            if(encoded.isEmpty())continue;
            String group=withoutRunOverOctave(encoded);
            if(line.length()+group.length()>WIDTH){
                require(line.length()>lead.length(),measure,"a music sign group wider than the line");
                lines.add(line.toString());
                lead=" ".repeat(sign.isEmpty()?2:prefix.length()+3);
                line=new StringBuilder(lead);
                group=encoded.replace("\u0002","").replace("\u0003","");
            }
            require(line.length()+group.length()<=WIDTH,measure,"a music sign group wider than the line");
            line.append(group);
        }
        lines.add(line.toString());
        return lines;
    }

    private static String withoutRunOverOctave(String group){
        int optional=group.indexOf('\u0002');
        return optional<0?group:group.substring(0,optional)+group.substring(group.indexOf('\u0003',optional)+1);
    }

    private static ComposerScore.Event expressionEvent(Map<Integer,List<ComposerScore.Event>> measures,int measure,int staff,int voice,String beat) {
        long tick=ComposerScore.beatTicks(beat);
        return measures.getOrDefault(measure,Collections.emptyList()).stream()
            .filter(entry->entry.staff==staff && entry.voice==voice && ComposerScore.beatTicks(entry.beat)==tick).findFirst()
            .orElseThrow(()->new IllegalArgumentException("An expression needs notes or rests at both positions in its voice."));
    }

    private static String hand(ComposerScore score,int measure,List<ComposerScore.Event> entries,int staff,int fifths,Set<ComposerScore.Pitch> entering,
                               Set<ComposerScore.Event> down,Set<ComposerScore.Event> up,Set<ComposerScore.Event> slurred,Set<ComposerScore.Event> converging,
                               Set<ComposerScore.Event> bracketStarts,Set<ComposerScore.Event> bracketEnds,Hairpins hairpins,boolean downward,int writtenOctaves) {
        List<Timed> events = new ArrayList<>();
        for (ComposerScore.Event entry : entries) if(entry.staff==staff) events.add(new Timed(score,entry));
        long begin=score.measureStart(measure),end=score.measureStart(measure+1);
        boolean pickup=measure==1&&score.pickupTicks>0;
        if(events.isEmpty()){
            if(!pickup)return "M";
            Lane rest=new Lane(measure,fifths,entering,down,up,slurred,converging,bracketStarts,bracketEnds,hairpins,downward,writtenOctaves);
            rest.addRests(end-begin);
            return rest.output.toString();
        }
        TreeSet<Long> candidates = new TreeSet<>();
        for (Timed event : events) {
            require(event.end<=end,measure,"an event that crosses a bar line without a written tie");
            candidates.add(event.start);
            candidates.add(event.end);
        }
        List<Long> boundaries=new ArrayList<>();
        boundaries.add(begin);
        for(long tick:candidates){
            if(tick<=begin||tick>=end||events.stream().anyMatch(event->event.start<tick&&event.end>tick))continue;
            Set<Integer> ending=new HashSet<>(),starting=new HashSet<>();
            for(Timed event:events){
                if(event.end==tick)ending.add(event.entry.voice);
                if(event.start==tick)starting.add(event.entry.voice);
            }
            if(!ending.equals(starting))boundaries.add(tick);
        }
        boundaries.add(end);
        boolean divided=boundaries.size()>2;
        StringJoiner sections=new StringJoiner(".K");
        for(int i=0;i+1<boundaries.size();i++){
            long from=boundaries.get(i), through=boundaries.get(i+1);
            Map<Integer,List<Timed>> voices=new TreeMap<>();
            for(Timed event:events) if(event.start>=from&&event.start<through)
                voices.computeIfAbsent(event.entry.voice,k->new ArrayList<>()).add(event);
            require(!voices.isEmpty(),measure,"an unwritten gap in the hand");
            StringJoiner branches=new StringJoiner(divided||pickup?"\"1":"<>");
            for(List<Timed> voice:voices.values()) branches.add(new Lane(measure,fifths,entering,down,up,slurred,converging,bracketStarts,bracketEnds,hairpins,downward,writtenOctaves)
                .write(voice,from,through,voices.size()>1));
            sections.add(branches.toString());
        }
        return sections.toString();
    }

    private static final class Lane {
        private final StringBuilder output=new StringBuilder();
        private final Map<Integer,Integer> accidentals=new HashMap<>();
        private final int measure,fifths,writtenOctaves;
        private final boolean downward;
        private final Set<ComposerScore.Pitch> entering;
        private final Set<ComposerScore.Event> down,up,slurred,converging,bracketStarts,bracketEnds;
        private final Hairpins hairpins;
        private int tupletRemaining,activeTuplet=1,previous=-1;

        Lane(int measure,int fifths,Set<ComposerScore.Pitch> entering,Set<ComposerScore.Event> down,Set<ComposerScore.Event> up,
             Set<ComposerScore.Event> slurred,Set<ComposerScore.Event> converging,Set<ComposerScore.Event> bracketStarts,Set<ComposerScore.Event> bracketEnds,Hairpins hairpins,boolean downward,int writtenOctaves){
            this.measure=measure;this.fifths=fifths;this.entering=entering;this.down=down;this.up=up;this.slurred=slurred;
            this.bracketStarts=bracketStarts;this.bracketEnds=bracketEnds;
            this.converging=converging;
            this.hairpins=hairpins;this.downward=downward;this.writtenOctaves=writtenOctaves;
        }

        String write(List<Timed> voice,long from,long through,boolean multiple) {
            voice.sort(Comparator.comparingLong(event->event.start));
            long expected=from;
            for(Timed event:voice){
                if(output.length()>0)output.append('\u0001');
                if(multiple&&event.start>expected){addRests(event.start-expected);expected=event.start;}
                require(event.start==expected,measure,"unwritten gaps or overlapping events");
                writeEvent(event.entry);
                expected=event.end;
            }
            require(tupletRemaining==0,measure,"an incomplete tuplet");
            if(multiple&&through>expected){addRests(through-expected);expected=through;}
            require(expected==through,measure,"an incomplete section or an unequal in-accord");
            return output.toString();
        }

        private void writeEvent(ComposerScore.Event entry) {
            List<String> inlineExpressions=expressions(entry);
            boolean hasLongExpression=inlineExpressions.removeIf(PianoBrailleTranscription::longExpression);
            require(ComposerScore.beatTicks(entry.beat)==0||!hasLongExpression,measure,"a longer expression within a measure");
            require(entry.vibrato.isEmpty()&&entry.legato.isEmpty()&&
                entry.lyric.isEmpty(),measure,"words or other markings");
            ComposerScore.Duration duration=ComposerScore.duration(entry.duration);
            int actual=duration.actual,normal=duration.normal;
            require(actual==1&&normal==1||actual==3&&normal==2||(actual==5||actual==7)&&normal==4||actual==9&&normal==8,measure,"a tuplet outside the supported ratios");
            require(tupletRemaining==0||actual==activeTuplet,measure,"an incomplete tuplet");
            String tuplet="";
            if(actual>1){
                if(tupletRemaining==0){
                    tuplet=actual==3?"2":"_"+actual+"'";
                    tupletRemaining=activeTuplet=actual;
                }
                tupletRemaining--;
            }
            int index=Arrays.asList(DURATIONS).indexOf(duration.type);
            require(index>=0,measure,"a duration outside the note and rest table");
            if(down.contains(entry))output.append("<C");
            if(entry.harpPedals!=null){
                output.append(">-");
                for(int i=0;i<entry.harpPedals.length;i++){
                    if(i==3)output.append('L');
                    output.append(entry.harpPedals[i]<0?'B':entry.harpPedals[i]>0?'2':'1');
                }
                output.append('\'');
                previous=-1;
            }
            boolean opensBracket=bracketStarts.contains(entry);
            int length=3-index%4;
            if(entry.rest()){
                require(entry.dynamic.isEmpty()&&entry.articulation.isEmpty(),measure,"dynamics or articulations on rests");
                if(!entry.words.isEmpty()){
                    words(inlineExpressions,!tuplet.isEmpty()?tuplet.charAt(0):BrailleMusicEntry.asciiCell(BrailleMusicEntry.RESTS[length]));
                    previous=-1;
                }
                output.append(tuplet);
                output.append(BrailleMusicEntry.asciiCell(BrailleMusicEntry.RESTS[length])).append("'".repeat(duration.dots));
                if(entry.fermata)output.append("<L");
            }else{
                List<Tone> pitches=new ArrayList<>();
                int restated=0;
                for(ComposerScore.Pitch pitch:entry.pitches){
                    pitches.add(new Tone(pitch,writtenOctaves));
                    if(entering.contains(pitch))restated++;
                }
                if(restated>0)output.append(restated>1?".C":"@C");
                pitches.sort(Comparator.comparingInt(pitch->downward?-pitch.degree:pitch.degree));
                Tone anchor=pitches.get(0);
                String accidental=accidental(anchor);
                String articulation=entry.articulation.isEmpty()?"":BrailleMusicEntry.ARTICULATIONS.entrySet().stream()
                    .filter(mark->mark.getValue().equals(entry.articulation)).map(Map.Entry::getKey).findFirst().orElse(null);
                require(articulation!=null,measure,"an articulation outside the Braille sign table");
                String arpeggio=entry.arpeggio.equals("down")?">KK":entry.arpeggio.equals("up")?">K":"";
                String bow=entry.bow.equals("down")?"<B":entry.bow.equals("up")?"<'":"";
                char following=opensBracket?';':!bow.isEmpty()?'<':!arpeggio.isEmpty()?'>':!articulation.isEmpty()?articulation.charAt(0):!tuplet.isEmpty()?tuplet.charAt(0):
                    !accidental.isEmpty()?accidental.charAt(0):octaveCell(anchor.octave);
                String openHairpin=hairpins.opening.get(entry);
                if(!entry.words.isEmpty())words(inlineExpressions,entry.dynamic.isEmpty()&&openHairpin==null?following:'>');
                if(!entry.dynamic.isEmpty()){
                    output.append('>').append(entry.dynamic.toUpperCase(Locale.ROOT));
                    if(openHairpin==null&&(BrailleMusicEntry.asciiMask(following)&7)!=0)output.append('\'');
                }
                if(openHairpin!=null){
                    output.append(openHairpin);
                    if((BrailleMusicEntry.asciiMask(following)&7)!=0)output.append('\'');
                }
                if(opensBracket)output.append(";B");
                output.append(bow);
                output.append(arpeggio);
                output.append(articulation);
                output.append(tuplet);
                output.append(accidental);
                int distance=Math.abs(anchor.degree-previous);
                boolean needsOctave=previous<0||distance>4||(distance>=3&&previous/7!=anchor.octave)||openHairpin!=null||
                    !entry.dynamic.isEmpty()||!entry.words.isEmpty();
                if(!needsOctave)output.append('\u0002');
                octave(anchor.octave);
                if(!needsOctave)output.append('\u0003');
                output.append(BrailleMusicEntry.asciiCell(BrailleMusicEntry.NOTES[anchor.letter]|BrailleMusicEntry.LENGTHS[length]))
                    .append("'".repeat(duration.dots));
                if(anchor.finger>=0)output.append(BrailleMusicEntry.PIANO_FINGERS.charAt(anchor.finger==0?5:anchor.finger));
                boolean chordTie=pitches.size()>1&&pitches.stream().allMatch(pitch->pitch.tie);
                if(anchor.tie&&!chordTie)output.append("@C");
                for(int i=1;i<pitches.size();i++){
                    Tone pitch=pitches.get(i);
                    int distanceFromAnchor=Math.abs(pitch.degree-anchor.degree);
                    require(distanceFromAnchor>0,measure,"a written unison");
                    output.append(accidental(pitch));
                    if(i==1?distanceFromAnchor>7:Math.abs(pitch.degree-pitches.get(i-1).degree)>=7)octave(pitch.octave);
                    output.append(BrailleMusicEntry.asciiCell(BrailleMusicEntry.INTERVALS[(distanceFromAnchor-1)%7+1]));
                    if(pitch.finger>=0)output.append(BrailleMusicEntry.PIANO_FINGERS.charAt(pitch.finger==0?5:pitch.finger));
                    if(pitch.tie&&!chordTie)output.append("@C");
                }
                if(slurred.contains(entry))output.append(converging.contains(entry)?",C":"C");
                if(chordTie)output.append(".C");
                if(bracketEnds.contains(entry))output.append("^2");
                String closeHairpin=hairpins.closing.get(entry);
                if(closeHairpin!=null)output.append(closeHairpin);
                if(entry.fermata)output.append("<L");
                previous=closeHairpin==null?anchor.degree:-1;
            }
            if(up.contains(entry))output.append("*C");
        }

        private void words(List<String> expressions,char following){
            for(int i=0;i<expressions.size();i++)word(expressions.get(i),i+1==expressions.size()?following:'>');
        }

        private void word(String text,char following){
            require(text.matches("[A-Za-z]+[.]?"),measure,"a text expression that needs more than one uncontracted word");
            boolean period=text.endsWith(".");
            String code=(period?text.substring(0,text.length()-1):text).toUpperCase(Locale.ROOT);
            if(period&&Arrays.asList("CRESC","CRES","CRE","CR").contains(code))code="CR";
            if(period&&Arrays.asList("DECRESC","DECRES","DEC","DECR").contains(code))code="DECR";
            output.append('>').append(code);
            if(period||(following!='>'&&(BrailleMusicEntry.asciiMask(following)&7)!=0))output.append('\'');
        }

        private void addRests(long missing) {
            require(tupletRemaining==0,measure,"an unwritten gap inside a tuplet");
            for(int index=0;index<DURATIONS.length&&missing>0;index++){
                int ticks=ComposerScore.duration(DURATIONS[index]).ticks;
                while(missing>=ticks){
                    output.append('"').append(BrailleMusicEntry.asciiCell(BrailleMusicEntry.RESTS[3-index%4]));
                    missing-=ticks;
                }
            }
            require(missing==0,measure,"an independent voice gap that needs a tuplet rest");
        }

        private void octave(int number){
            char cell=octaveCell(number);
            output.append(cell);
            if(number==0||number==8)output.append(cell);
        }

        private char octaveCell(int number){
            return BrailleMusicEntry.asciiCell(BrailleMusicEntry.OCTAVES[Math.min(7,Math.max(1,number))]);
        }

        private String accidental(Tone tone){
            String order=fifths<0?"BEADGCF":"FCGDAEB";
            int keyValue=order.indexOf(LETTERS.charAt(tone.letter))<Math.abs(fifths)?Integer.signum(fifths):0;
            int prior=accidentals.getOrDefault(tone.degree,keyValue);
            accidentals.put(tone.degree,tone.alteration);
            if(prior==tone.alteration)return "";
            return (tone.alteration==0?"*":tone.alteration<0?"<":"%").repeat(Math.max(1,Math.abs(tone.alteration)));
        }
    }

    private static void require(boolean okay,int measure,String detail){
        ComposerScore.require(okay,"Measure "+measure+" contains "+detail+".");
    }

    private static final class Timed {
        final ComposerScore.Event entry;
        final long start,end;
        Timed(ComposerScore score,ComposerScore.Event entry){
            this.entry=entry;start=score.start(entry);end=score.end(entry);
        }
    }

    private static final class Tone {
        final int octave,letter,alteration,degree,finger;
        final boolean tie;
        Tone(ComposerScore.Pitch pitch,int writtenOctaves){
            Matcher parsed=PITCH.matcher(pitch.name);
            ComposerScore.require(parsed.matches(),"Choose a pitched piano score.");
            octave=Integer.parseInt(parsed.group(3))+writtenOctaves;
            ComposerScore.require(octave>=0&&octave<=8,"The score contains a pitch beyond the supported Braille octaves.");
            letter=LETTERS.indexOf(parsed.group(1));
            String sign=parsed.group(2);
            alteration=sign.equals("x")?2:sign.startsWith("b")?-sign.length():sign.length();
            degree=octave*7+letter;tie=pitch.tieNext;finger=pitch.finger;
        }
    }
}
