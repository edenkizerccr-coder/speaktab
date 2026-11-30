package org.speaktab.practice;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.util.*;
import org.w3c.dom.Element;

/** Builds an independent composition from the written music, never from playback order. */
final class ComposerXmlImport {
    final ComposerScore score;
    final String review;
    final Set<String> omittedDetails;
    final Set<ComposerScore.Event> implicitRests;
    final Set<Integer> repeatStarts, repeatEnds;
    final Map<Integer,String> writtenEndings;
    final Map<Integer,String> writtenBarlines;
    final Map<Integer,Integer> writtenKeys;

    private ComposerXmlImport(ComposerScore score, String review, Set<String> omittedDetails, Set<ComposerScore.Event> implicitRests,
                              Set<Integer> repeatStarts, Set<Integer> repeatEnds,Map<Integer,Integer> writtenKeys,
                              Map<Integer,String> writtenEndings,Map<Integer,String> writtenBarlines) {
        this.score = score;
        this.review = review;
        this.omittedDetails = omittedDetails;
        this.implicitRests = implicitRests;
        this.repeatStarts = repeatStarts;
        this.writtenEndings=writtenEndings;
        this.writtenBarlines=writtenBarlines;
        this.repeatEnds = repeatEnds;
        this.writtenKeys = writtenKeys;
    }

    static boolean supports(String name) {
        String lower = name == null ? "" : name.toLowerCase(Locale.ROOT);
        return lower.endsWith(".xml") || lower.endsWith(".musicxml") || lower.endsWith(".mxl");
    }

    static ComposerXmlImport read(byte[] original, String name) throws Exception {
        return read(original,name,false);
    }

    static ComposerXmlImport readForBraille(byte[] original,String name) throws Exception {
        return read(original,name,true);
    }

    static ComposerXmlImport readBraillePart(byte[] original,String name,int partIndex) throws Exception {
        return read(original,name,true,partIndex);
    }

    private static ComposerXmlImport read(byte[] original, String name, boolean preserveWrittenRepeats) throws Exception {
        return read(original,name,preserveWrittenRepeats,-1);
    }

    private static ComposerXmlImport read(byte[] original, String name, boolean preserveWrittenRepeats,int partIndex) throws Exception {
        need(supports(name), "Open an original MusicXML score first.");
        Element root = MusicXmlTools.source(original, name).getDocumentElement();
        ComposerScore score = new ComposerScore();
        String title = value(child(root, "work"), "work-title");
        if (title.isEmpty()) title = value(root, "movement-title");
        score.title = title.isEmpty() ? name.replaceFirst("\\.[^.]+$", "") : title;
        score.parts.clear();
        List<Element> parts = children(root, "part");
        if (partIndex >= 0) {
            need(partIndex < parts.size(), "The current reading part could not be matched to its MusicXML part.");
            parts = Collections.singletonList(parts.get(partIndex));
        }
        need(!parts.isEmpty() && parts.size() <= 16, "An editable copy needs 1 to 16 parts.");
        List<Element> measures = children(parts.get(0), "measure");
        score.measures = measures.size();
        need(score.measures > 0 && score.measures <= 500, "An editable copy needs 1 to 500 measures.");
        Map<String, Element> definitions = new HashMap<>();
        for (Element part : children(child(root, "part-list"), "score-part"))
            definitions.put(part.getAttribute("id"), part);
        TreeSet<String> omissions = new TreeSet<>();
        Map<String, Integer> settings = new HashMap<>();
        Map<Integer,ComposerScore.Meter> writtenMeters=new HashMap<>();
        Set<ComposerScore.Pitch> tieStops=Collections.newSetFromMap(new IdentityHashMap<>());
        Set<ComposerScore.Event> implicitRests=Collections.newSetFromMap(new IdentityHashMap<>());
        List<PedalMark> pedals=new ArrayList<>();
        List<WedgeMark> wedges=new ArrayList<>();
        Set<ComposerScore.Event> tripletOpenings=new HashSet<>(),tripletClosings=new HashSet<>();
        List<SlurMark> slurs=new ArrayList<>();
        Set<Integer> repeatStarts=new HashSet<>(), repeatEnds=new HashSet<>();
        Map<Integer,String> writtenEndings=new HashMap<>();
        Map<Integer,String> writtenBarlines=new HashMap<>();
        Map<Integer,Integer> writtenKeys=new HashMap<>();
        int[] lengths=new int[score.measures];
        Map<Integer,List<Integer>> wholeRests=new HashMap<>();
        for (Element part : parts) {
            List<Element> partMeasures = children(part, "measure");
            need(partMeasures.size() == score.measures, "The parts have different measure counts.");
            ComposerScore.Part instrument = instrument(definitions.get(part.getAttribute("id")), score.parts.size() + 1,preserveWrittenRepeats);
            score.parts.add(instrument);
            Map<String, Integer> lanes = new HashMap<>();
            int divisions = 1;
            boolean frettedOctave=preserveWrittenRepeats&&instrument.writtenOctave();
            boolean tabStaff=false, octaveClef=false, octaveTranspose=false;
            for (int i = 0; i < score.measures; i++) {
                Element measure = partMeasures.get(i);
                need(measure.getAttribute("number").equals(measures.get(i).getAttribute("number")), "The parts have different measure numbers.");
                need(i==0 || (!measure.getAttribute("implicit").equals("yes") && !measure.getAttribute("number").equals("0")),
                    "Android Composer can copy an opening pickup. Later unnumbered measures need the original score.");
                int cursor = 0, furthest = 0;
                ComposerScore.Event previous = null;
                List<ComposerScore.Event> measureEvents=new ArrayList<>();
                List<Direction> directions=new ArrayList<>();
                List<HarpDiagram> harpDiagrams=new ArrayList<>();
                for (Element item : children(measure, "")) {
                    switch (item.getTagName()) {
                        case "attributes":
                            divisions = integer(item, "divisions", divisions);
                            need(divisions > 0, "Invalid MusicXML divisions.");
                            Element time = child(item,"time"), key = child(item,"key");
                            if (time != null) {
                                need(cursor == 0 && children(time,"beats").size() == 1 && children(time,"beat-type").size() == 1 && child(time,"interchangeable") == null,
                                    "This written time signature cannot be copied.");
                                int top=integer(time,"beats",0), unit=integer(time,"beat-type",0);
                                need(top>=1 && top<=32 && Arrays.asList(1,2,4,8,16).contains(unit),"Unsupported time signature.");
                                ComposerScore.Meter meter=new ComposerScore.Meter(top,unit);
                                ComposerScore.Meter prior=writtenMeters.putIfAbsent(i+1,meter);
                                need(prior==null || prior.numerator==top && prior.denominator==unit,"The parts disagree on the time signature.");
                                if(i==0){score.numerator=top;score.denominator=unit;}
                                else score.meters.put(i+1,meter);
                            }
                            if (key != null) {
                                need(cursor == 0 && child(key,"fifths") != null && child(key,"key-step") == null, "This key signature cannot be copied.");
                                int fifths=integer(key,"fifths",0);
                                need(fifths>=-7&&fifths<=7,"Unsupported MusicXML key signature.");
                                if(preserveWrittenRepeats){
                                    Integer old=writtenKeys.putIfAbsent(i+1,fifths);
                                    need(old==null||old==fifths,"The parts disagree on the key signature.");
                                    if(i==0)score.keyFifths=fifths;
                                }else score.keyFifths = setting(settings,"key",fifths,i,score.keyFifths);
                                if (!value(key,"mode").isEmpty()) {
                                    String mode = value(key,"mode");
                                    need(mode.equals("major") || mode.equals("minor"), "Android Composer supports major and minor key signatures.");
                                    if(!preserveWrittenRepeats) setting(settings,"key mode",mode.equals("minor")?1:0,i,score.mode.equals("minor")?1:0);
                                    if(i==0)score.mode=mode;
                                }
                            }
                            Element transpose=child(item,"transpose");
                            need(transpose==null||frettedOctave&&integer(transpose,"octave-change",0)==-1&&
                                integer(transpose,"chromatic",0)==0&&child(transpose,"double")==null,"The instrument transposition cannot be copied safely.");
                            if(transpose!=null)octaveTranspose=true;
                            for (Element clef : children(item,"clef")) {
                                String sign=value(clef,"sign");
                                int clefOctave=integer(clef,"clef-octave-change",0);
                                tabStaff=sign.equals("TAB");
                                octaveClef=clefOctave==-1;
                                need(!sign.equals("percussion")&&(!tabStaff||preserveWrittenRepeats&&instrument.tuning.length>0&&integer(item,"staves",1)==1)&&
                                    (clefOctave==0||frettedOctave&&octaveClef),
                                    "Use a supported pitched staff with an unambiguous clef.");
                                omissions.add("printed clef and staff layout");
                            }
                            break;
                        case "backup": case "forward":
                            cursor += (item.getTagName().equals("backup") ? -1 : 1) * ticks(item,divisions);
                            need(cursor >= 0 && cursor <= ComposerScore.QUARTER*128, "A voice moves outside the measure.");
                            furthest = Math.max(furthest,cursor);
                            previous = null;
                            break;
                        case "note":
                            need(child(item,"grace")==null && child(item,"cue")==null && child(item,"unpitched")==null,
                                "Measure "+(i+1)+" contains grace, cue or unpitched notes that cannot be copied.");
                            int staff = integer(item,"staff",1);
                            String writtenVoice=value(item,"voice");
                            String lane = staff+":"+(writtenVoice.isEmpty()?"1":writtenVoice);
                            int voice = lanes.computeIfAbsent(lane,k -> 1+(int)lanes.keySet().stream().filter(v->v.startsWith(staff+":")).count());
                            int duration = ticks(item,divisions);
                            Element rest = child(item,"rest");
                            boolean wholeRest = rest!=null && rest.getAttribute("measure").equals("yes");
                            boolean chord = child(item,"chord")!=null;
                            ComposerScore.Event event = new ComposerScore.Event();
                            event.part=instrument.id; event.measure=i+1; event.staff=staff; event.voice=voice;
                            event.beat=BigDecimal.valueOf(cursor).divide(BigDecimal.valueOf(ComposerScore.QUARTER),8,RoundingMode.HALF_UP).add(BigDecimal.ONE).stripTrailingZeros().toPlainString();
                            if (wholeRest) {
                                need(!chord && cursor==0,"A whole-measure rest has an inconsistent start.");
                                wholeRests.computeIfAbsent(i+1,k->new ArrayList<>()).add(duration);
                            }
                            else event.duration=length(item,duration,preserveWrittenRepeats);
                            if (chord) {
                                need(previous!=null && !previous.rest() && rest==null && previous.staff==staff && previous.voice==voice && previous.duration.equals(event.duration),
                                    "A chord has different written note lengths or crosses staffs.");
                                event=previous;
                            } else {
                                cursor+=duration;
                                furthest=Math.max(furthest,cursor);
                                previous=wholeRest?null:event;
                                if (!wholeRest) {
                                    score.events.add(event);measureEvents.add(event);
                                    if(rest!=null&&item.getAttribute("print-object").equals("no")) implicitRests.add(event);
                                }
                            }
                            ComposerScore.Pitch writtenTone=null;
                            if (rest==null) {
                                Element pitch=child(item,"pitch");
                                String step=value(pitch,"step"), octave=value(pitch,"octave");
                                int alter=integer(pitch,"alter",0);
                                need(step.matches("[A-G]") && octave.matches("-?\\d{1,2}") && Math.abs((long)alter)<=2,"An unsupported pitch or microtonal accidental was found.");
                                boolean writtenOctave=frettedOctave&&(octaveTranspose||!tabStaff&&!octaveClef);
                                ComposerScore.Pitch tone=new ComposerScore.Pitch(step+(alter==-2?"bb":alter==-1?"b":alter==1?"#":alter==2?"##":"")+
                                    (Integer.parseInt(octave)-(writtenOctave?1:0)));
                                List<Element> tieMarks=new ArrayList<>(children(item,"tie"));
                                for(Element notation:children(item,"notations")) tieMarks.addAll(children(notation,"tied"));
                                for(Element mark:tieMarks){
                                    String type=mark.getAttribute("type");
                                    need(type.equals("start")||type.equals("stop")||type.equals("continue"),"An unsupported tie style was found.");
                                    if(type.equals("start")||type.equals("continue"))tone.tieNext=true;
                                    if(type.equals("stop")||type.equals("continue"))tieStops.add(tone);
                                }
                                event.pitches.add(tone);
                                writtenTone=tone;
                            }
                            List<Element> lyrics=children(item,"lyric");
                            if (lyrics.size()==1 && event.lyric.isEmpty() && Arrays.asList("","single").contains(value(lyrics.get(0),"syllabic")) && child(lyrics.get(0),"extend")==null && children(lyrics.get(0),"text").size()==1)
                                event.lyric=value(lyrics.get(0),"text");
                            else if (!lyrics.isEmpty()) omissions.add("multiple verses, syllable joins or lyric extensions");
                            for (Element notation:children(item,"notations")) for(Element mark:children(notation,"")) {
                                String tag=mark.getTagName();
                                if(tag.equals("tied"))continue;
                                if(preserveWrittenRepeats&&tag.equals("tuplet")&&event.duration.endsWith(" triplet")&&
                                    Arrays.asList("start","stop").contains(mark.getAttribute("type"))&&
                                    Arrays.asList("","1").contains(mark.getAttribute("number"))&&children(mark,"").isEmpty()){
                                    (mark.getAttribute("type").equals("start")?tripletOpenings:tripletClosings).add(event);
                                    continue;
                                }
                                if(tag.equals("fermata")&&Arrays.asList("","normal").contains(mark.getTextContent().trim())){
                                    event.fermata=true;
                                    continue;
                                }
                                if(preserveWrittenRepeats&&tag.equals("arpeggiate")&&instrument.instrument.equals("Piano")&&writtenTone!=null){
                                    String direction=mark.getAttribute("direction");
                                    if(direction.isEmpty())direction="up";
                                    if((direction.equals("up")||direction.equals("down"))&&(event.arpeggio.isEmpty()||event.arpeggio.equals(direction))){
                                        event.arpeggio=direction;
                                        continue;
                                    }
                                }
                                String kind=mark.getAttribute("type");
                                if(tag.equals("slur")&&(kind.equals("start")||kind.equals("stop"))){
                                    slurs.add(new SlurMark(event,mark.getAttribute("number"),kind.equals("start")));
                                    continue;
                                }
                                List<Element> marks=children(mark,"");
                                if(preserveWrittenRepeats&&tag.equals("technical")&&instrument.tuning.length>0&&writtenTone!=null){
                                    marks.removeIf(detail->detail.getTagName().equals("string")||detail.getTagName().equals("fret"));
                                    if(marks.isEmpty())continue;
                                }
                                boolean stringFingering=preserveWrittenRepeats&&(instrument.tuning.length>0||ComposerScore.bowed(instrument));
                                if(preserveWrittenRepeats&&tag.equals("technical")&&ComposerScore.bowed(instrument)&&writtenTone!=null){
                                    Element bowMark=marks.stream().filter(note->note.getTagName().equals("up-bow")||note.getTagName().equals("down-bow")).findFirst().orElse(null);
                                    Element finger=child(mark,"fingering");
                                    if(bowMark!=null&&marks.stream().allMatch(note->note==bowMark||note==finger)&&
                                        (finger==null||finger.getTextContent().trim().matches("[0-4]")&&!finger.hasAttribute("alternate")&&!finger.hasAttribute("substitution"))){
                                        if(finger!=null)writtenTone.finger=Integer.parseInt(finger.getTextContent().trim());
                                        event.bow=bowMark.getTagName().equals("up-bow")?"up":"down";
                                        continue;
                                    }
                                }
                                if(tag.equals("technical")&&(instrument.instrument.equals("Piano")||stringFingering)&&writtenTone!=null&&marks.size()==1&&
                                    marks.get(0).getTagName().equals("fingering")){
                                    Element finger=marks.get(0);
                                    String value=finger.getTextContent().trim();
                                    if(value.matches(stringFingering?"[0-4]":"[1-5]")&&!finger.hasAttribute("alternate")&&!finger.hasAttribute("substitution")){
                                        writtenTone.finger=Integer.parseInt(value);
                                        continue;
                                    }
                                }
                                if(tag.equals("articulations")&&marks.size()==1){
                                    String articulation=marks.get(0).getTagName();
                                    if(BrailleMusicEntry.ARTICULATIONS.containsValue(articulation)&&
                                        (event.articulation.isEmpty()||event.articulation.equals(articulation))){
                                        event.articulation=articulation;
                                        continue;
                                    }
                                }
                                omissions.add(tag+" notation");
                            }
                            if(child(item,"notehead")!=null)omissions.add("printed notehead choices");
                            if(child(item,"accidental")!=null){
                                String accidental=value(item,"accidental");
                                if(writtenTone!=null&&Arrays.asList("sharp","flat","natural","double-sharp","sharp-sharp","flat-flat").contains(accidental))
                                    writtenTone.writtenAccidental=true;
                                else omissions.add("printed accidental choices");
                            }
                            break;
                        case "direction": case "sound":
                            Element sound = item.getTagName().equals("sound")?item:child(item,"sound");
                            if (sound!=null) {
                                for (String jump : new String[]{"dacapo","dalsegno","tocoda","fine","segno","coda"}) need(!sound.hasAttribute(jump),"A playback jump cannot be copied into Android Composer.");
                                if (sound.hasAttribute("tempo")) {
                                    if(preserveWrittenRepeats){
                                        if(i==0&&cursor==0&&child(item,"offset")==null){
                                            int initial=new BigDecimal(sound.getAttribute("tempo")).intValue();
                                            if(initial>=20&&initial<=300)score.tempo=initial;
                                        }
                                    }else{
                                        need(cursor==0 && child(item,"offset")==null,"This tempo is not at a measure start.");
                                        score.tempo=setting(settings,"tempo",new BigDecimal(sound.getAttribute("tempo")).intValueExact(),i,score.tempo);
                                    }
                                }
                            }
                            for (Element direction : children(item,"direction-type")) for (Element detail:children(direction,"")) {
                                String tag=detail.getTagName();
                                if(tag.equals("metronome")&&sound!=null&&sound.hasAttribute("tempo"))continue;
                                if(preserveWrittenRepeats&&tag.equals("harp-pedals")&&instrument.instrument.equals("Harp")){
                                    List<Element> tunings=children(detail,"pedal-tuning");
                                    Map<String,String> positions=new HashMap<>();
                                    for(Element pedal:tunings)positions.put(value(pedal,"pedal-step"),value(pedal,"pedal-alter"));
                                    if(tunings.size()==7&&Arrays.stream(ComposerScore.HARP_PEDALS)
                                        .allMatch(step->Arrays.asList("-1","0","1").contains(positions.get(step)))){
                                        int[] values=Arrays.stream(ComposerScore.HARP_PEDALS).mapToInt(step->Integer.parseInt(positions.get(step))).toArray();
                                        harpDiagrams.add(new HarpDiagram(cursor+directionOffset(item,divisions),integer(item,"staff",1),values));
                                        continue;
                                    }
                                }
                                String pedal=detail.getAttribute("type");
                                if(preserveWrittenRepeats&&tag.equals("wedge")&&instrument.instrument.equals("Piano")){
                                    String style=detail.getAttribute("line-type"),number=detail.getAttribute("number");
                                    if((pedal.equals("crescendo")||pedal.equals("diminuendo")||pedal.equals("stop")||pedal.equals("continue"))&&
                                        !detail.getAttribute("niente").equals("yes")&&(style.isEmpty()||style.equals("solid"))){
                                        wedges.add(new WedgeMark(instrument.id,i+1,integer(item,"staff",1),cursor+directionOffset(item,divisions),
                                            number.isEmpty()?"1":number,pedal));
                                        continue;
                                    }
                                }
                                if(tag.equals("pedal")&&instrument.instrument.equals("Piano")&&(pedal.equals("start")||pedal.equals("stop"))) {
                                    int at=cursor+directionOffset(item,divisions);
                                    pedals.add(new PedalMark(instrument.id,i+1,integer(item,"staff",2),at,pedal.equals("start")));
                                    continue;
                                }
                                boolean allowedPosition=child(item,"offset")==null||preserveWrittenRepeats;
                                if(preserveWrittenRepeats&&tag.equals("words")&&detail.getTextContent().trim().isEmpty())continue;
                                if(allowedPosition && tag.equals("words")) directions.add(new Direction(cursor+directionOffset(item,divisions),integer(item,"staff",1),detail.getTextContent().trim(),""));
                                else if(allowedPosition && tag.equals("dynamics") && children(detail,"").size()==1 && MusicalMarks.valid(children(detail,"").get(0).getTagName())) directions.add(new Direction(cursor+directionOffset(item,divisions),integer(item,"staff",1),"",children(detail,"").get(0).getTagName()));
                                else omissions.add(tag+" directions");
                            }
                            break;
                        case "barline":
                            Element repeat=child(item,"repeat");
                            Element ending=child(item,"ending");
                            need(preserveWrittenRepeats||(repeat==null&&ending==null),
                                "Written repeats or alternate endings need a supported reading destination.");
                            if(ending!=null){
                                String type=ending.getAttribute("type");
                                need(type.equals("start")||type.equals("stop")||type.equals("discontinue"),"An alternate ending has an unsupported type.");
                                if(type.equals("start")){
                                    int next=i+1+(item.getAttribute("location").equals("right")?1:0);
                                    String label=ending.getAttribute("number");
                                    need(next<=score.measures&&!label.trim().isEmpty(),"An alternate ending has no measure or number.");
                                    String previousEnding=writtenEndings.putIfAbsent(next,label);
                                    need(previousEnding==null||previousEnding.equals(label),"Alternate ending numbers disagree between parts.");
                                }
                            }
                            if(repeat!=null){
                                String type=repeat.getAttribute("direction"), count=repeat.getAttribute("times");
                                need((type.equals("forward")||type.equals("backward"))&&(count.isEmpty()||count.equals("2")),
                                    "The score has a repeat direction or play count outside the Braille export.");
                                (type.equals("forward")?repeatStarts:repeatEnds).add(i+1);
                            }else if(child(item,"bar-style")!=null) {
                                String style=value(item,"bar-style");
                                String location=item.getAttribute("location");
                                if(preserveWrittenRepeats&&(location.isEmpty()||location.equals("right"))&&
                                    (style.equals("light-light")||style.equals("light-heavy"))){
                                    String before=writtenBarlines.putIfAbsent(i+1,style);
                                    need(before==null||before.equals(style),"The parts disagree on a double barline.");
                                }else if(!preserveWrittenRepeats||!style.equals("regular"))
                                    omissions.add("custom barline styles");
                            }
                            break;
                        case "print": break;
                        default: omissions.add(item.getTagName()+" score details"); break;
                    }
                    need(score.events.size()<=ComposerScore.MAX_EVENTS,"The score exceeds the editable event limit.");
                }
                lengths[i]=Math.max(lengths[i],furthest);
                for(HarpDiagram mark:harpDiagrams){
                    ComposerScore.Event target=measureEvents.stream().filter(e->e.staff==mark.staff&&ComposerScore.beatTicks(e.beat)==mark.tick).findFirst().orElse(null);
                    if(target==null||target.harpPedals!=null)omissions.add("harp pedal directions between events");
                    else target.harpPedals=mark.positions;
                }
                for(Direction direction:directions){
                    java.util.stream.Stream<ComposerScore.Event> onsets=measureEvents.stream()
                        .filter(e->e.staff==direction.staff&&ComposerScore.beatTicks(e.beat)==direction.tick);
                    if(preserveWrittenRepeats)onsets=onsets.sorted(Comparator
                        .comparing((ComposerScore.Event e)->!direction.dynamic.isEmpty()&&e.rest()).thenComparing(implicitRests::contains));
                    ComposerScore.Event target=onsets.findFirst().orElse(null);
                    if(target==null){omissions.add("directions between notes");continue;}
                    if(!direction.words.isEmpty())target.words=(target.words+(preserveWrittenRepeats?"\n":" ")+direction.words).trim();
                    if(!direction.dynamic.isEmpty()){
                        if(target.dynamic.isEmpty())target.dynamic=direction.dynamic;
                        else if(!preserveWrittenRepeats||!target.dynamic.equals(direction.dynamic)) omissions.add("additional dynamics at the same position");
                    }
                }
            }
        }
        if(measures.get(0).getAttribute("implicit").equals("yes")||measures.get(0).getAttribute("number").equals("0")){
            if(lengths[0]>0&&lengths[0]<score.measureTicks(1))score.pickupTicks=lengths[0];
        }
        int beats=score.numerator,unit=score.denominator;
        Iterator<Map.Entry<Integer,ComposerScore.Meter>> changes=score.meters.entrySet().iterator();
        while(changes.hasNext()){
            ComposerScore.Meter meter=changes.next().getValue();
            if(meter.numerator==beats&&meter.denominator==unit)changes.remove();
            else {beats=meter.numerator;unit=meter.denominator;}
        }
        for(int i=0;i<lengths.length;i++){
            final long length=score.measureTicks(i+1);
            need(lengths[i]<=length,"Music in measure "+(i+1)+" exceeds its time signature.");
            need(wholeRests.getOrDefault(i+1,Collections.emptyList()).stream().allMatch(n->n==length),"A whole-measure rest has an inconsistent length.");
        }
        Map<String,PedalMark> pendingPedals=new HashMap<>();
        pedals.sort(Comparator.comparingInt((PedalMark mark)->mark.measure).thenComparingInt(mark->mark.tick));
        for(PedalMark mark:pedals){
            if(mark.down){
                if(pendingPedals.put(mark.part,mark)!=null) omissions.add("overlapping pedal starts");
                continue;
            }
            PedalMark down=pendingPedals.remove(mark.part);
            if(down==null||down.staff!=mark.staff||down.tick<0||mark.tick<0||
                down.tick>score.measureTicks(down.measure)||mark.tick>score.measureTicks(mark.measure)||
                score.measureStart(down.measure)+down.tick>=score.measureStart(mark.measure)+mark.tick) {
                omissions.add("unpaired pedal directions");
                continue;
            }
            ComposerExpression.Span span=new ComposerExpression.Span();
            span.kind="pedal";span.part=mark.part;span.staff=mark.staff;
            span.startMeasure=down.measure;span.startBeat=beatFromTicks(down.tick);
            span.endMeasure=mark.measure;span.endBeat=beatFromTicks(mark.tick);
            score.spans.add(span);
        }
        if(!pendingPedals.isEmpty()) omissions.add("unpaired pedal directions");
        Map<String,ComposerScore.Event> pendingSlurs=new HashMap<>();
        slurs.sort(Comparator.comparingLong((SlurMark mark)->score.start(mark.event)).thenComparing(mark->mark.start));
        for(SlurMark mark:slurs){
            ComposerScore.Event target=mark.event;
            String lane=target.part+"/"+target.staff+"/"+target.voice+"/"+mark.number;
            if(mark.start){
                if(pendingSlurs.put(lane,target)!=null) omissions.add("overlapping slur starts");
                continue;
            }
            ComposerScore.Event from=pendingSlurs.remove(lane);
            if(from==null||from==target||from.rest()||target.rest()){
                omissions.add("unpaired slurs");
                continue;
            }
            ComposerExpression.Span span=new ComposerExpression.Span();
            span.kind="slur";span.part=target.part;span.staff=target.staff;span.voice=target.voice;
            span.startMeasure=from.measure;span.startBeat=from.beat;
            span.endMeasure=target.measure;span.endBeat=target.beat;
            if(!preserveWrittenRepeats||score.spans.stream().noneMatch(existing->existing.kind.equals("slur")&&
                existing.part.equals(span.part)&&existing.staff==span.staff&&existing.voice==span.voice&&
                existing.startMeasure==span.startMeasure&&existing.startBeat.equals(span.startBeat)&&
                existing.endMeasure==span.endMeasure&&existing.endBeat.equals(span.endBeat)))score.spans.add(span);
        }
        if(!pendingSlurs.isEmpty()) omissions.add("unpaired slurs");
        if(!tripletOpenings.isEmpty()||!tripletClosings.isEmpty()){
            Map<String,Integer> tripletPositions=new HashMap<>();
            for(ComposerScore.Event event:score.ordered()){
                String lane=event.part+"/"+event.staff+"/"+event.voice+"/"+event.measure;
                int position=tripletPositions.getOrDefault(lane,0);
                if(event.duration.endsWith(" triplet")){
                    if(tripletOpenings.contains(event)&&position!=0||tripletClosings.contains(event)&&position!=2)
                        omissions.add("triplet brackets with a different grouping");
                    tripletPositions.put(lane,(position+1)%3);
                }else if(position!=0){
                    omissions.add("triplets with mixed timing");
                    tripletPositions.put(lane,0);
                }
            }
            if(tripletPositions.values().stream().anyMatch(position->position!=0))
                omissions.add("triplet brackets that cross a bar line or end early");
        }
        addWrittenWedges(score,wedges,omissions);
        score.validate(preserveWrittenRepeats);
        ComposerTies ties=new ComposerTies(score);
        for(ComposerScore.Pitch stop:tieStops)need(ties.preceding(stop)!=null,"A written tie ends without a matching start.");
        String summary="Create a separate editable composition from "+score.title+".\n\n"+score.parts.size()+" parts, "+score.measures+" measures, "+score.events.size()+" editable notes, chords and rests.\n\nYour original reading stays available. Page layout, credits and source measure labels are separate from this editable music copy.";
        if(!score.measureSettings().isEmpty())summary+="\n\n"+score.measureSettings();
        if (!omissions.isEmpty()) summary+="\n\nDetails left in the original: "+String.join(", ",omissions)+".";
        return new ComposerXmlImport(score,summary,omissions,implicitRests,repeatStarts,repeatEnds,
            writtenKeys,writtenEndings,writtenBarlines);
    }

    private static int directionOffset(Element item,int divisions){
        String offset=value(item,"offset");
        return offset.isEmpty()?0:new BigDecimal(offset).multiply(BigDecimal.valueOf(ComposerScore.QUARTER))
            .divide(BigDecimal.valueOf(divisions)).intValueExact();
    }

    private static void addWrittenWedges(ComposerScore score,List<WedgeMark> marks,Set<String> omissions){
        marks.sort(Comparator.comparingLong((WedgeMark mark)->score.measureStart(mark.measure)+mark.tick)
            .thenComparingInt(mark->mark.type.equals("stop")?0:mark.type.equals("continue")?2:1));
        Map<String,Deque<WedgeMark>> openings=new HashMap<>();
        Map<String,Map<Long,Long>> stopsAt=new HashMap<>();
        for(WedgeMark mark:marks)if(mark.type.equals("stop"))
            stopsAt.computeIfAbsent(mark.lane(),key->new HashMap<>()).merge(score.measureStart(mark.measure)+mark.tick,1L,Long::sum);
        for(WedgeMark mark:marks){
            Deque<WedgeMark> lane=openings.computeIfAbsent(mark.lane(),key->new ArrayDeque<>());
            if(mark.type.equals("continue")){
                if(lane.isEmpty()) omissions.add("unpaired hairpin directions");
                continue;
            }
            if(!mark.type.equals("stop")){
                lane.addLast(mark);
                continue;
            }
            long tick=score.measureStart(mark.measure)+mark.tick;
            if(lane.size()>1&&stopsAt.get(mark.lane()).getOrDefault(tick,0L)<lane.size())
                omissions.add("ambiguous overlapping hairpin directions");
            WedgeMark from=lane.pollFirst();
            if(from==null||from.tick<0||mark.tick<0||from.tick>score.measureTicks(from.measure)||mark.tick>score.measureTicks(mark.measure)||
                score.measureStart(from.measure)+from.tick>=score.measureStart(mark.measure)+mark.tick){
                omissions.add("unpaired hairpin directions");
                continue;
            }
            ComposerExpression.Span span=new ComposerExpression.Span();
            span.kind=from.type;span.part=mark.part;span.staff=mark.staff;
            long first=score.measureStart(from.measure)+from.tick;
            span.voice=score.events.stream().filter(entry->entry.part.equals(mark.part)&&entry.staff==mark.staff&&!entry.rest())
                .filter(entry->{long attack=score.start(entry);return attack>=first&&attack<tick;}).mapToInt(entry->entry.voice).min().orElse(1);
            span.startMeasure=from.measure;span.startBeat=beatFromTicks(from.tick);
            span.endMeasure=mark.measure;span.endBeat=beatFromTicks(mark.tick);
            boolean crescendo=span.kind.equals("crescendo");
            span.from=crescendo?"p":"f";span.to=crescendo?"f":"p";
            span.hairpinOnly=true;
            score.spans.add(span);
        }
        if(openings.values().stream().anyMatch(lane->!lane.isEmpty())) omissions.add("unpaired hairpin directions");
    }

    private static final class WedgeMark {
        final String part,number,type;
        final int measure,staff,tick;
        WedgeMark(String part,int measure,int staff,int tick,String number,String type){
            this.part=part;this.measure=measure;this.staff=staff;this.tick=tick;this.number=number;this.type=type;
        }
        String lane(){return part+"/"+staff+"/"+number;}
    }

    private static String beatFromTicks(int ticks) {
        return BigDecimal.valueOf(ticks).divide(BigDecimal.valueOf(ComposerScore.QUARTER),8,RoundingMode.HALF_UP)
            .add(BigDecimal.ONE).stripTrailingZeros().toPlainString();
    }

    private static final class PedalMark {
        final String part;
        final int measure,staff,tick;
        final boolean down;
        PedalMark(String part,int measure,int staff,int tick,boolean down){
            this.part=part;this.measure=measure;this.staff=staff;this.tick=tick;this.down=down;
        }
    }

    private static final class SlurMark {
        final ComposerScore.Event event;
        final String number;
        final boolean start;
        SlurMark(ComposerScore.Event event,String number,boolean start){this.event=event;this.number=number;this.start=start;}
    }

    private static final class Direction {
        final int tick,staff;
        final String words,dynamic;
        Direction(int tick,int staff,String words,String dynamic){this.tick=tick;this.staff=staff;this.words=words;this.dynamic=dynamic;}
    }

    private static final class HarpDiagram {
        final int tick,staff;
        final int[] positions;
        HarpDiagram(int tick,int staff,int[] positions){this.tick=tick;this.staff=staff;this.positions=positions;}
    }

    private static ComposerScore.Part instrument(Element definition, int index,boolean forBraille) {
        need(definition!=null,"A score part has no instrument definition.");
        String name=value(definition,"part-name");
        String label=(name+" "+value(child(definition,"score-instrument"),"instrument-name")).toLowerCase(Locale.ROOT);
        String kind=Arrays.stream(new String[]{"Piano","Voice","Violin","Viola","Cello","Harp","Timpani"}).filter(k->label.contains(k.toLowerCase(Locale.ROOT))).findFirst().orElse("");
        if(kind.isEmpty()&&forBraille){
            if(label.contains("bass guitar")||label.contains("electric bass"))kind="Bass";
            else if(label.contains("guitar"))kind="Guitar";
            else if(label.contains("ukulele"))kind="Ukulele";
        }
        if (kind.isEmpty()) {
            int program=integer(child(definition,"midi-instrument"),"midi-program",0)-1;
            if (program>=0 && program<=7) kind="Piano";
            else if(forBraille&&program>=24&&program<=30)kind="Guitar";
            else if(forBraille&&program>=32&&program<=39)kind="Bass";
            else if (program>=40 && program<=42) kind=new String[]{"Violin","Viola","Cello"}[program-40];
            else if (program==46 || program==47) kind=program==46?"Harp":"Timpani";
            else if (program>=52 && program<=54 || label.contains("vocal") || label.contains("choir")) kind="Voice";
        }
        need(!kind.isEmpty(),"The instrument for "+name+" has no editable standard-staff equivalent on Android.");
        ComposerScore.Part result=new ComposerScore.Part("p"+index,name.isEmpty()?kind:name,kind);
        result.standardStaff=forBraille&&result.tuning.length>0;
        return result;
    }

    private static String length(Element item,int ticks,boolean forBraille) {
        String type=value(item,"type");
        int dots=children(item,"dot").size();
        need(dots<=3,"A written duration has more than three dots.");
        Element ratio=child(item,"time-modification");
        int actual=integer(ratio,"actual-notes",1), normal=integer(ratio,"normal-notes",1);
        String suffix;
        if (actual==1 && normal==1) suffix="";
        else if(actual==3 && normal==2) suffix=" triplet";
        else if(actual==5 && normal==4) suffix=" quintuplet";
        else if(actual==7 && normal==4) suffix=" septuplet";
        else if(actual==9 && normal==8) suffix=" nonuplet";
        else throw new IllegalArgumentException("The written tuplet ratio cannot be copied.");
        if (type.isEmpty()) for (String choice : new String[]{"whole","half","quarter","eighth","16th","32nd","64th","128th"}) {
            String[] prefixes=forBraille&&child(item,"rest")!=null&&item.getAttribute("print-object").equals("no")
                ?new String[]{"","dotted ","double dotted ","triple dotted "}:new String[]{""};
            for(String prefix:prefixes){
                try {if(ComposerScore.duration(prefix+choice+suffix).ticks==ticks)return prefix+choice+suffix;}
                catch(IllegalArgumentException ignored){}
            }
        }
        String result=ComposerScore.rhythmDots(dots)+type+suffix;
        need(ComposerScore.duration(result).ticks==ticks,"The written note length does not match its performed duration.");
        return result;
    }

    private static int setting(Map<String,Integer> values,String name,int value,int measure,int defaultValue) {
        Integer previous=values.putIfAbsent(name,value);
        need(previous==null ? measure==0 || value==defaultValue : previous==value,"This score changes "+name+". Android Composer currently uses one setting for the whole score.");
        return value;
    }
    private static int ticks(Element item,int divisions) {
        BigDecimal duration=new BigDecimal(value(item,"duration"));
        need(duration.signum()>0 && duration.compareTo(BigDecimal.valueOf(divisions*128L))<=0,"A note duration is out of range.");
        return duration.multiply(BigDecimal.valueOf(ComposerScore.QUARTER)).divide(BigDecimal.valueOf(divisions),0,RoundingMode.UNNECESSARY).intValueExact();
    }
    private static int integer(Element item,String tag,int fallback) {
        String text=value(item,tag);
        return text.isEmpty()?fallback:Integer.parseInt(text);
    }
    private static String value(Element item,String tag) {
        Element element=child(item,tag);
        return element==null?"":element.getTextContent().trim();
    }
    private static Element child(Element item,String tag) {
        List<Element> matches=children(item,tag);
        return matches.isEmpty()?null:matches.get(0);
    }
    private static List<Element> children(Element item,String tag) {return MusicXmlTools.children(item,tag);}
    private static void need(boolean condition,String message) {ComposerScore.require(condition,message);}
}
