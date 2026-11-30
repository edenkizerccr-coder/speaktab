package org.speaktab.practice;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.HashSet;
import java.util.Set;
import java.util.StringJoiner;

/** Translates supported Music Braille Code signs into Composer notes. */
final class BrailleMusicEntry {
    static final String INPUT = "Braille music cells or numbered dots";
    static final String DIRECTIONS = "Enter six-dot Unicode Braille or type one dot group per cell. In numbered entry, type / at a measure boundary. In Unicode Braille, use a blank between measures. Use one line for a single-staff part. For both hands on piano or harp, start the first line with 46 345 and press Enter for the second line, which starts with 456 345. For two-hand entry in SpeakTab, give the first note of each measure an octave sign on each line. Enter the same number of measures for both hands. Use Learn Braille music for examples.";
    static final String[] TITLES = { "Two measure piano melody", "Both piano hands", "Two hands with changing rhythms", "Octave changes", "Accidentals", "Sixteenth notes", "Ties across measures", "Chord intervals",
        "Work across the whole piano keyboard",
        "Tie selected chord tones",
        "Write two rhythms in one hand",
        "Shape a phrase with dynamics",
        "Use the sustain pedal with both hands",
        "Compose a four measure piano piece",
        "Play a triplet with a left-hand chord",
        "Add a voice halfway through a measure",
        "Connect a phrase across a bar line",
        "Articulate four quarter notes",
        "Finger each note of a chord",
        "Shape a phrase with hairpins"
    };
    static final String[] LESSONS = {
        "Play four quarter notes per measure. C through B use 1456, 156, 1246, 12456, 1256, 246 and 2456. Dot 5 opens each measure in octave 4. Write C D E F, then G E D C.",
        "Use two lines. Begin the right hand with 46 345 and write C4 D4 E4 F4, then G4 E4 D4 C4, as quarters. Begin the left-hand line with 456 345. Hold a C3–G3 fifth throughout measure 1 and a C3–E3 third throughout measure 2. Octave 3 is 456, whole-note C is 13456, a fifth is 35 and a third is 346.",
        "Write two 4/4 measures for both hands. The bass holds C3 with G3 in the first bar and C3 with E3 in the second. Above the first chord, write C4 dotted quarter, an eighth rest and D4 half. Above the second, write E4 and F4 eighths, G4 quarter, a quarter rest and C4 quarter. The rhythm dot is 3, the eighth rest 1346 and the quarter rest 1236.",
        "Begin with 45 126 2, the larger-value sign. It tells SpeakTab to read the notes in this short exercise as quarter notes. Write B4 and D5 as quarter notes. The rising third takes you into octave 5 without another octave sign. Quarter-note B uses 2456.",
        "Begin with 45 126 2, the larger-value sign. It tells SpeakTab to read the notes in this short exercise as quarter notes. Write F-sharp 4, then F-natural 4, both quarter notes. Use 146 for sharp, 16 for natural and 12456 for the F quarter note. Put the accidental before the octave sign when both are needed.",
        "Dots 6, 126, 2 select the shorter values. The C cell with dots 13456 can then mean a sixteenth. D sixteenth is dots 1356. Write C and D sixteenths in octave 4.",
        "Dots 4, 14 after a note tie it to the same pitch. C whole is dots 13456 in the default longer values. Write middle C as a whole note tied across a measure to another whole C. Use / between measures when typing numbered dots.",
        "Begin with 45 126 2, the larger-value sign. It tells SpeakTab to read the notes in this short exercise as quarter notes. Write a quarter-note chord of E4 above middle C for the right hand. Begin with the highest note, E4 (1246), and add the descending third (346).",
        "Use two dot 4 cells for the sub octave and two dot 6 cells for the super octave. In 4/4 write A0 and C8 as quarters with a longer-value sign, then rest for a half. A quarter is 246, C quarter is 1456, and the half rest is 136.",
        "In 4/4 write two identical E4 and C4 quarter-note chords, then a half rest. In the first chord, place 4 14 after its C4 interval to hold only C4 and play E4 again on beat 2.",
        "Write both hands for two measures of 4/4. In the right hand write C4 D4 E4 F4 quarters above a held G3 in measure 1. In measure 2 write G4 E4 D4 C4 quarters above two halves, A3 then B3. In each measure put 126 345 between the voices. In the bass, hold C2 with G2 in measure 1 and C2 with E2 in measure 2.",
        "Write C4 D4 E4 F4 as quarters in 4/4. Start piano with 345 1234, then change to forte with 345 124 before E4. Put dot 5 after each dynamic to identify octave 4. Listen for the louder third and fourth attacks.",
        "In 4/4 play C4 D4 E4 F4 quarters in the right hand. In the left hand play C3 dotted quarter, G3 eighth, and E3 half. Put pedal down, 126 14, before C3. Put pedal up, 16 14, after G3. Listen for the right-hand C to sustain until the release.",
        "In measures 1 and 2, use the melody and chords from Both piano hands. Start the right hand piano, then mark forte at the start of measure 2. In measure 3 tie the E4 and C4 quarter chord across beats 1 and 2, then play G4 quarter and take a quarter rest. In the left hand use C3 dotted quarter under pedal, release at G3 eighth, and play E3 half. In measure 4 write C4 dotted quarter, eighth rest and D4 half above a held G3 in the right hand. Hold C3 and G3 in the left hand. The Word course gives the worked example.",
        "In 4/4 start the right hand with C4, D4 and E4 as eighth-note triplets. Use dots 23 before the first note of the group. Follow with quarter notes F4, G4 and C4. Hold C3 and G3 together for the whole measure in the left hand.",
        "Play right-hand C4, D4, E4 and F4 as quarters. Add a half-note G3 under E4 and F4 only. After D4, divide the measure with 46 13. Use 5 2 between the two branches of the second half. Begin with a larger-value sign, 45 126 2, to make the first half clear. Hold C3 and G3 in the left hand.",
        "Write two bars of quarters. Use C4, D4, E4 and F4 followed by G4, E4, D4 and C4. Open the bracket slur with 56 12 before the first C4. Close it with 45 23 after G4, the first note of measure 2. Listen for where the connected five-note phrase ends.",
        "In the right hand, play C4 staccato, D4 accented, E4 tenuto, and F4 staccatissimo. Start C4 piano. The marks go before the note. Use 236, 46 236, 456 236 and 6 236 in that order. Hold a C3 and G3 chord in the left hand.",
        "Play the right-hand quarter-note chord E4 and C4. Write E4 first and its finger 5 sign, dots 13. Add the descending third, dots 346, and then finger 1, dot 1, for C4. Fill the bar with a half rest and a quarter rest.",
        "Play C4, D4, E4 and F4 as quarters in the right hand. Start crescendo with 345 14 before C4 and close with 345 25 after D4. Start diminuendo with 345 145 before E4 and close with 345 256 after F4. Mark octave 4 at both starts. Put a dot 3 after the right-hand sign before the first hairpin. Hold C3 and G3 for the measure in the left hand. Listen for the rise and fall."
    };
    static final String[] ANSWERS = {
        "5 1456 156 1246 12456 / 5 1256 1246 156 1456",
        "46 345 5 1456 156 1246 12456 / 5 1256 1246 156 1456\n456 345 456 13456 35 / 456 13456 346",
        "46 345 5 1456 3 1346 135 / 5 124 1245 1256 1236 1456\n456 345 456 13456 35 / 456 13456 346",
        "45 126 2 5 2456 156", "45 126 2 146 5 12456 16 12456", "6 126 2 5 13456 1356", "5 13456 4 14 / 13456", "45 126 2 5 1246 346",
        "45 126 2 4 4 246 6 6 1456 136",
        "5 1246 346 4 14 1246 346 136",
        "46 345 5 1456 156 1246 12456 126 345 456 12356 / 5 1256 1246 156 1456 126 345 456 234 2345\n456 345 45 13456 35 / 45 13456 346",
        "345 1234 5 1456 156 345 124 5 1246 12456",
        "46 345 5 1456 156 1246 12456\n456 345 3 126 14 456 1456 3 125 16 14 1234",
        "46 345 3 345 1234 5 1456 156 1246 12456 / 345 124 5 1256 1246 156 1456 / 5 1246 346 46 14 1246 346 1256 1236 / 5 1456 3 1346 135 126 345 456 12356\n456 345 456 13456 35 / 456 13456 346 / 126 14 456 1456 3 125 16 14 1234 / 456 13456 35",
        "46 345 3 23 5 145 15 124 12456 1256 1456\n456 345 456 13456 35",
        "46 345 45 126 2 5 1456 156 46 13 5 1246 12456 5 2 456 1235\n456 345 456 13456 35",
        "56 12 5 1456 156 1246 12456 / 5 1256 45 23 1246 156 1456",
        "46 345 3 345 1234 3 236 5 1456 46 236 156 456 236 1246 6 236 12456\n456 345 456 13456 35",
        "5 1246 13 346 1 136 1236",
        "46 345 3 345 14 5 1456 156 345 25 345 145 5 1246 12456 345 256\n456 345 456 13456 35"
    };
    static final int[] NOTES = { 25, 17, 11, 27, 19, 10, 26 };
    static final int[] OCTAVES = { -1, 8, 24, 56, 16, 40, 48, 32 };
    static final int[] RESTS = { 45, 39, 37, 13 };
    static final int[] LENGTHS = { 0, 32, 4, 36 };
    static final int[] INTERVALS = { -1, 12, 44, 60, 20, 52, 18, 36 };
    private static final String[] TYPES = { "eighth", "quarter", "half", "whole" };
    private static final String LETTERS = "CDEFGAB";
    private static final String BRAILLE_ASCII = " A1B'K2L@CIF/MSP\"E3H9O6R^DJG>NTQ,*5<-U8V.%[$+X!&;:4\\0Z7(_?W]#Y)=";

    static int asciiMask(char character) { return BRAILLE_ASCII.indexOf(character); }
    static char asciiCell(int mask) { return BRAILLE_ASCII.charAt(mask); }
    static final Map<String,String> ARTICULATIONS = Map.of("8","staccato",",8","staccatissimo","_8","tenuto",".8","accent",";8","strong-accent");
    static final String PIANO_FINGERS = " ABL1K";
    private static final String[] DYNAMIC_CODES = Arrays.stream(MusicalMarks.CODES)
        .sorted(Comparator.comparingInt(String::length).reversed()).toArray(String[]::new);

    static String decodeAscii(String input) {
        StringBuilder result = new StringBuilder();
        for (char ch : input.trim().toCharArray()) {
            if (ch == '\r' || ch == '\n') result.append(ch);
            else if (Character.isWhitespace(ch)) result.append(' ');
            else {
                int cell = BRAILLE_ASCII.indexOf(Character.toUpperCase(ch));
                ComposerScore.require(cell >= 0, "Computer Braille entry received an unsupported character. Check your input mode or type numbered dots.");
                result.append((char)(0x2800 + cell));
            }
        }
        return result.toString();
    }

    private BrailleMusicEntry() {}

    static String reference() {
        List<String> lines = new ArrayList<>();
        for (int i = 0; i < LENGTHS.length; i++) {
            StringJoiner pitches = new StringJoiner(", ");
            for (int pitch = 0; pitch < NOTES.length; pitch++)
                pitches.add(LETTERS.charAt(pitch) + " dots " + dotNumbers(NOTES[pitch] | LENGTHS[i]));
            lines.add(TYPES[i] + " notes. " + pitches + ". Rest dots " + dotNumbers(RESTS[i]) + ".");
        }
        StringJoiner octaves = new StringJoiner(", ");
        for (int i = 1; i < OCTAVES.length; i++) octaves.add(i + " uses dots " + dotNumbers(OCTAVES[i]));
        lines.add("Octaves 1 through 7. " + octaves + ".");
        lines.add("Sharp 146, flat 126, natural 16. Double sharp 146 146, double flat 126 126. Dot 3 adds half the length. Tie 4 14. Shorter values 6 126 2. Longer values 45 126 2.");
        lines.add("Dynamics use word sign 345. Piano is 345 1234, mezzo forte is 345 134 124, and forte is 345 124. Before a sign with dot 1, 2 or 3, add a dot 3 after the dynamic. Give the next note an octave sign.");
        lines.add("Crescendo opens with 345 14 and closes with 345 25. Diminuendo opens with 345 145 and closes with 345 256. Enter the closing sign after the last affected note or chord. Give the first note after an opening or closing hairpin an octave sign.");
        lines.add("To roll a piano chord on one staff, put 345 13 before the chord for low to high, or 345 13 13 for high to low.");
        lines.add("Use written pitches on guitar, one octave above the sound. Chord intervals read down for guitar and violin, and up for cello. Finger 1 is 1, finger 2 is 12, finger 3 is 123 and finger 4 is 2. Use 13 for an open string on guitar or a bowed instrument.");
        StringJoiner intervals = new StringJoiner(", ");
        for (int i = 1; i < INTERVALS.length; i++) intervals.add((i + 1) + " uses dots " + dotNumbers(INTERVALS[i]));
        lines.add("Chord intervals 2 through 8. " + intervals + ". In treble or a right hand, intervals descend. In bass or a left hand, they ascend.");
        return String.join("\n\n", lines);
    }

    private static int indexOf(int[] values, int value) {
        for (int i = 0; i < values.length; i++) if (values[i] == value) return i;
        return -1;
    }

    private static String dotNumbers(int cell) {
        StringBuilder dots = new StringBuilder();
        for (int dot = 1; dot <= 6; dot++) if ((cell & (1 << (dot - 1))) != 0) dots.append(dot);
        return dots.toString();
    }

    private static int[] cells(String text) {
        ComposerScore.require(text != null && !text.trim().isEmpty() && text.length() <= 2000, "Enter between 1 and 2,000 characters of Braille music.");
        if (text.chars().anyMatch(c -> c >= 0x2800 && c <= 0x283f)) {
            String unicode = text.replaceAll("^[\\s\\u2800]+|[\\s\\u2800]+$", "")
                .replaceAll("[\\s\\u2800]*[/|][\\s\\u2800]*", "/").replaceAll("[\\s\\u2800]+", "/");
            return unicode.chars().map(c -> {
                ComposerScore.require(c == '/' || c > 0x2800 && c <= 0x283f, "Use six-dot Unicode Braille or numbered dots in one entry.");
                return c == '/' ? 0 : c - 0x2800;
            }).toArray();
        }
        String[] groups = text.trim().replace("/", " / ").replace("|", " / ").split("\\s+");
        int[] result = new int[groups.length];
        for (int i = 0; i < groups.length; i++) {
            String group = groups[i];
            if (group.equals("/")) continue;
            ComposerScore.require(group.matches("[1-6]{1,6}") && group.chars().distinct().count() == group.length(),
                "Invalid dot group '" + group + "'. Enter each dot once, using digits 1 through 6.");
            result[i] = group.chars().map(dot -> 1 << (dot - '1')).sum();
        }
        return result;
    }

    static String enteredCells(String text) {
        ComposerScore.require(text != null && !text.trim().isEmpty() && text.length() <= 2000, "Enter Braille music first.");
        StringJoiner lines = new StringJoiner("\n");
        for (String line : text.trim().split("\\R\\s*(?=\\S)")) {
            StringBuilder result = new StringBuilder();
            for (int cell : cells(line)) result.append((char)(0x2800 + cell));
            lines.add(result);
        }
        return lines.toString();
    }

    static String enteredBrf(String text) {
        StringBuilder result = new StringBuilder();
        for (char cell : enteredCells(text).toCharArray()) {
            if (cell == '\n') result.append("\r\n");
            else result.append(BRAILLE_ASCII.charAt(cell - 0x2800));
        }
        return result.append("\r\n").toString();
    }

    static ComposerLanguage.Change build(ComposerScore score, ComposerLanguage.Cursor start, String text) throws Exception {
        ComposerScore.require(text != null && !text.trim().isEmpty() && text.length() <= 2000, "Enter between 1 and 2,000 characters of Braille music.");
        String[] lines = text.trim().split("\\R\\s*(?=\\S)");
        int[] first = cells(lines[0]);
        if (pianoHand(first) != 0) {
            // BANA 29.2 and 29.3, one complete right/left keyboard parallel.
            ComposerScore.require(lines.length == 2 && pianoHand(first) == 1 && ComposerScore.beatTicks(start.beat) == 0 &&
                score.part(start.part).grand(), "Choose a Piano or Harp part at beat 1 and enter a right-hand line followed by a left-hand line.");
            int[] second = cells(lines[1]);
            ComposerScore.require(pianoHand(second) == 2 &&
                Arrays.stream(first).filter(cell -> cell == 0).count() == Arrays.stream(second).filter(cell -> cell == 0).count(),
                "Use the left-hand sign on the second line and enter the same number of measures in both hands.");
            ComposerLanguage.Change right = buildLine(score, start, first, 1, true);
            return buildLine(right.score, start, second, 2, true);
        }
        return buildLine(score, start, cells(text), start.staff, false);
    }

    private static int pianoHand(int[] cells) {
        return cells.length >= 2 && cells[1] == 28 ? cells[0] == 40 ? 1 : cells[0] == 56 ? 2 : 0 : 0;
    }

    private static ComposerLanguage.Change buildLine(ComposerScore score, ComposerLanguage.Cursor start, int[] cells, int staff,
                                                     boolean pianoParallel) throws Exception {
        ComposerScore next = score.copy();
        ComposerLanguage.Cursor cursor = start.copy();
        Map<Integer, Integer> accidentalAt = new HashMap<>();
        int measure = cursor.measure, previous = -1, octave = -1, alteration = 0;
        long offset = ComposerScore.beatTicks(cursor.beat);
        Long sectionEnd = null;
        boolean dividedMeasure = false;
        ComposerScore.require(measure >= 1 && measure <= 500 && offset >= 0 && offset < score.measureTicks(measure),
            "Choose a valid starting measure and beat in Composer.");
        ComposerScore.Part selectedPart=score.part(cursor.part);
        String instrument = selectedPart.instrument;
        ComposerScore.require(!instrument.equals("Percussion"), "Choose a pitched part.");
        ComposerScore.require(selectedPart.tuning.length==0||selectedPart.standardStaff,
            "In the fretted part settings, choose Write as standard staff notation before entering Braille music.");
        int writtenOctaves=selectedPart.writtenOctave()?1:0;
        boolean stringFingering=selectedPart.tuning.length>0||ComposerScore.bowed(selectedPart);
        int chordDirection = staff == 2 || instrument.equals("Bass") || instrument.equals("Cello") ? 1 : -1;
        int valueMode = BrailleMeasureRhythm.CONTEXT;
        boolean hasAccidental = false;
        ComposerScore.Event last = null;
        Set<ComposerScore.Event> chordTies = new HashSet<>();
        List<ComposerScore.Event> measureEvents = new ArrayList<>();
        List<BrailleMeasureRhythm.Sign> rhythm = new ArrayList<>();
        Map<Integer, ComposerScore.Event> previousVoices = new HashMap<>();
        Map<Integer, ComposerScore.Event> finishedVoices = new HashMap<>();
        int voice = cursor.voice;
        boolean pedalDown = false;
        String pendingHairpin="";
        Map<Integer,String> hairpinKinds=new HashMap<>();
        Map<Integer,ComposerScore.Event> hairpinStarts=new HashMap<>();
        List<ComposerScore.Event[]> hairpinNotes=new ArrayList<>();
        List<String> completedHairpinKinds=new ArrayList<>();
        int tupletNotes = 0, tupletSize = 1;
        String dynamic = "";
        String articulation = "";
        String arpeggio = "";
        String bow = "";
        int[] harpPedals=null;
        ComposerScore.Event pedalStart = null;
        List<ComposerScore.Event[]> pedals = new ArrayList<>();
        Set<ComposerScore.Event> shortSlurs=new HashSet<>();
        Set<ComposerScore.Event> convergingSlurs=new HashSet<>();
        Map<Integer,ComposerScore.Event> brackets=new HashMap<>();
        List<ComposerScore.Event[]> completedBrackets=new ArrayList<>();
        boolean bracketPending=false;
        int opening = pianoParallel ? 2 : 0;
        if (pianoParallel && opening < cells.length && cells[opening] == 28) { chordDirection *= -1; opening++; }
        if (pianoParallel && opening < cells.length && cells[opening] == 4) opening++;
        for (int i = opening; i < cells.length; i++) {
            int cell = cells[i];
            if (cell == 0) {
                ComposerScore.require(!measureEvents.isEmpty() && !bracketPending && pendingHairpin.isEmpty() && tupletNotes == 0 && !hasAccidental && !pedalDown && dynamic.isEmpty() && articulation.isEmpty() && arpeggio.isEmpty() && bow.isEmpty() && harpPedals==null && octave == -1 &&
                    i > 0 && i + 1 < cells.length && measure < 500, "Use a measure break only after filling a measure and before another event.");
                finishSection(next, measureEvents, rhythm, measure, offset, sectionEnd, true);
                finishedVoices.put(voice, last);
                if (pianoParallel || voice != cursor.voice) previous = -1;
                previousVoices = finishedVoices;
                finishedVoices = new HashMap<>();
                voice = cursor.voice;
                last = previousVoices.get(voice);
                measureEvents.clear();
                rhythm.clear();
                measure++;
                offset = 0;
                sectionEnd = null;
                dividedMeasure = false;
                accidentalAt.clear();
                continue;
            }
            // BANA 11.1.2. Branches share their section's start and last for the same time.
            if (i + 1 < cells.length &&
                ((cell == 16 && cells[i + 1] == 2) || (cell == 40 && cells[i + 1] == 5))) {
                boolean anotherVoice = cell == 16;
                ComposerScore.require(!measureEvents.isEmpty() && !bracketPending && pendingHairpin.isEmpty() && !hasAccidental && !pedalDown && pedalStart == null &&
                    tupletNotes == 0 && octave == -1 && dynamic.isEmpty() && articulation.isEmpty() && arpeggio.isEmpty() && bow.isEmpty() && harpPedals==null && i + 2 < cells.length && cells[i + 2] != 0 &&
                    (voice == cursor.voice || sectionEnd != null), "Put the division or part-measure in-accord between complete passages.");
                long end = finishSection(next, measureEvents, rhythm, measure, offset, sectionEnd, false);
                finishedVoices.put(voice, last);
                if (anotherVoice) {
                    ComposerScore.require(voice < 4, "This in-accord exceeds the four rhythm lines available on this staff.");
                    voice++;
                    sectionEnd = end;
                } else {
                    ComposerScore.require(end < next.measureTicks(measure), "A measure division needs room for a following section.");
                    offset = end;
                    voice = cursor.voice;
                    sectionEnd = null;
                }
                last = finishedVoices.getOrDefault(voice, previousVoices.get(voice));
                dividedMeasure = true;
                previous = -1;
                accidentalAt.clear();
                measureEvents.clear();
                rhythm.clear();
                i++;
                continue;
            }
            // BANA 11.1.1. Full-measure in-accord starts another voice at the same bar.
            if (cell == 35 && i + 1 < cells.length && cells[i + 1] == 28) {
                ComposerScore.require(!dividedMeasure && offset == 0 && (measure != 1 || score.pickupTicks == 0) &&
                    !measureEvents.isEmpty() && !bracketPending && pendingHairpin.isEmpty() && tupletNotes == 0 && !hasAccidental && !pedalDown && pedalStart == null && dynamic.isEmpty() && articulation.isEmpty() && arpeggio.isEmpty() && bow.isEmpty() && harpPedals==null &&
                    octave == -1 && i + 2 < cells.length && cells[i + 2] != 0,
                    "A full-measure in-accord needs music on both sides and starts at beat 1 of a complete measure.");
                ComposerScore.require(voice < 4, "This in-accord exceeds the four rhythm lines available on this staff.");
                finishSection(next, measureEvents, rhythm, measure, 0, null, true);
                finishedVoices.put(voice++, last);
                last = previousVoices.get(voice);
                previous = -1;
                accidentalAt.clear();
                measureEvents.clear();
                rhythm.clear();
                i++;
                continue;
            }
            // BANA 29.10.1(a,b). Down precedes its event; up follows the event at release.
            if ((cell == 35 || cell == 33) && i + 1 < cells.length && cells[i + 1] == 9) {
                ComposerScore.require(instrument.equals("Piano") && voice == cursor.voice && !hasAccidental && octave == -1,
                    "Enter pedal markings in the principal piano voice at a note or rest.");
                if (cell == 35) {
                    ComposerScore.require(!pedalDown && pedalStart == null, "Finish the previous pedal range first.");
                    pedalDown = true;
                } else {
                    ComposerScore.require(!pedalDown && pedalStart != null && last != pedalStart && measureEvents.contains(last),
                        "Pedal up must follow a later note or rest in the same hand as pedal down.");
                    pedals.add(new ComposerScore.Event[]{pedalStart, last});
                    pedalStart = null;
                }
                i++;
                continue;
            }
            if(cell==35&&i+1<cells.length&&cells[i+1]==7){
                ComposerScore.require(!measureEvents.isEmpty()&&!last.fermata&&!hasAccidental&&octave==-1&&
                    dynamic.isEmpty()&&articulation.isEmpty()&&!pedalDown&&!bracketPending&&tupletNotes!=tupletSize,
                    "Place a fermata after a complete note, chord or rest.");
                last.fermata=true;
                i++;
                continue;
            }
            if ((cell == 32 || cell == 24) && i + 2 < cells.length && cells[i + 1] == 35 && cells[i + 2] == 2) {
                valueMode = cell == 32 ? BrailleMeasureRhythm.SHORT : BrailleMeasureRhythm.LONG;
                i += 2;
                continue;
            }
            if(ComposerScore.bowed(selectedPart)&&cell==35&&i+1<cells.length&&(cells[i+1]==3||cells[i+1]==4)){
                ComposerScore.require(bow.isEmpty()&&octave==-1&&!hasAccidental,"Put the bow sign before its note or chord.");
                bow=cells[++i]==3?"down":"up";
                continue;
            }
            if (cell == 28) {
                char following=i+1<cells.length?asciiCell(cells[i+1]):' ';
                if(following=='-'&&instrument.equals("Harp")){
                    ComposerScore.require(harpPedals==null&&!hasAccidental&&octave==-1,"Put one harp pedal diagram before its note or rest.");
                    harpPedals=readHarpPedals(cells,i);
                    i+=10;
                    previous=-1;
                    continue;
                }
                if(following=='K'){
                    ComposerScore.require(instrument.equals("Piano")&&arpeggio.isEmpty()&&!hasAccidental&&octave==-1&&articulation.isEmpty(),
                        "Put the arpeggio sign before the first note of a piano chord.");
                    i++;
                    boolean downward=i+1<cells.length&&asciiCell(cells[i+1])=='K';
                    if(downward)i++;
                    arpeggio=downward?"down":"up";
                    continue;
                }
                if(following=='C'||following=='D'){
                    ComposerScore.require(next.part(cursor.part).instrument.equals("Piano")&&pendingHairpin.isEmpty()&&
                        !hairpinStarts.containsKey(voice)&&!hasAccidental&&octave==-1&&articulation.isEmpty(),
                        "Put a hairpin opening before the note in a piano voice. Close any earlier hairpin first.");
                    pendingHairpin=following=='C'?"crescendo":"diminuendo";
                    i++;
                    if(i+1<cells.length&&cells[i+1]==4)i++;
                    continue;
                }
                if(following=='3'||following=='4'){
                    String kind=hairpinKinds.get(voice);
                    ComposerScore.require((following=='3'?"crescendo":"diminuendo").equals(kind)&&
                        measureEvents.contains(last)&&!last.rest()&&!hasAccidental&&octave==-1&&dynamic.isEmpty()&&
                        articulation.isEmpty()&&!bracketPending,"Close the matching hairpin after its last note or chord in the same voice.");
                    hairpinNotes.add(new ComposerScore.Event[]{hairpinStarts.remove(voice),last});
                    completedHairpinKinds.add(hairpinKinds.remove(voice));
                    previous=-1;
                    i++;
                    continue;
                }
                ComposerScore.require(dynamic.isEmpty() && !hasAccidental && octave == -1,
                    "Put the dynamic before the accidental and octave sign of its note.");
                dynamic = readDynamic(cells, i);
                i += dynamic.length();
                if (cells[i + 1] == 4) i++;
                continue;
            }
            String articulationCode=cell==38?"8":i+1<cells.length&&cells[i+1]==38?asciiCell(cell)+"8":"";
            if(ARTICULATIONS.containsKey(articulationCode)){
                ComposerScore.require(articulation.isEmpty()&&octave==-1&&!hasAccidental,"Put one articulation before the note's accidental and octave sign.");
                articulation=ARTICULATIONS.get(articulationCode);
                if(articulationCode.length()==2)i++;
                continue;
            }
            if(i+1<cells.length&&((cell==48&&cells[i+1]==3)||(cell==24&&cells[i+1]==6))){
                ComposerScore.require(octave==-1&&!hasAccidental&&articulation.isEmpty(),
                    "Put a bracket slur outside the note's accidental and octave sign.");
                if(cell==48){
                    ComposerScore.require(!bracketPending&&!brackets.containsKey(voice),"Close the current bracket slur before opening another.");
                    bracketPending=true;
                }else{
                    ComposerScore.Event from=brackets.get(voice);
                    ComposerScore.require(!bracketPending&&from!=null&&measureEvents.contains(last)&&last!=from&&!last.rest(),
                        "Close a bracket slur after a later note in the same voice.");
                    brackets.remove(voice);
                    completedBrackets.add(new ComposerScore.Event[]{from,last});
                }
                i++;
                continue;
            }
            boolean converging=cell==32&&i+1<cells.length&&cells[i+1]==9;
            if(cell==9||converging){
                ComposerScore.require(!measureEvents.isEmpty()&&last!=null&&!last.rest()&&
                    octave==-1&&!hasAccidental&&dynamic.isEmpty()&&articulation.isEmpty()&&shortSlurs.add(last),
                    "Place a short slur after a note or chord.");
                if(converging){convergingSlurs.add(last);i++;}
                continue;
            }
            int finger=PIANO_FINGERS.indexOf(asciiCell(cell));
            if(finger>0){
                ComposerScore.Pitch pitch=last==null||last.rest()?null:last.pitches.get(last.pitches.size()-1);
                ComposerScore.require((instrument.equals("Piano")||stringFingering)&&!measureEvents.isEmpty()&&pitch!=null&&!hasAccidental&&
                    octave==-1&&!bracketPending&&!pedalDown&&tupletNotes!=tupletSize&&dynamic.isEmpty()&&articulation.isEmpty()&&
                    !shortSlurs.contains(last)&&!chordTies.contains(last)&&!pitch.tieNext&&pitch.finger<0,
                    "Put a fingering sign immediately after its note or chord interval.");
                pitch.finger=stringFingering&&finger==5?0:finger;
                continue;
            }
            // BANA 8.4–8.5. A numbered group has dots 456, a lowered digit, and dot 3.
            boolean numberedTuplet=cell==56&&i+2<cells.length&&cells[i+2]==4&&Character.isDigit(asciiCell(cells[i+1]));
            if (cell == 6 || numberedTuplet) {
                ComposerScore.require(tupletNotes == 0 && octave == -1 && !hasAccidental,
                    "Start the tuplet before its first note or rest. Finish a previous group first.");
                tupletSize=numberedTuplet?asciiCell(cells[i+1])-'0':3;
                ComposerScore.require(tupletSize==3||tupletSize==5||tupletSize==7||tupletSize==9,"Use a group of three, five, seven or nine notes.");
                tupletNotes=tupletSize;
                if(numberedTuplet)i+=2;
                continue;
            }
            if ((cell == 8 || cell == 40) && i + 1 < cells.length && cells[i + 1] == 9) {
                ComposerScore.require(!measureEvents.isEmpty() && !last.rest() && octave == -1 && !hasAccidental && dynamic.isEmpty() && articulation.isEmpty(),
                    "Put a tie immediately after its note or interval.");
                if (cell == 8) {
                    ComposerScore.Pitch target = last.pitches.get(last.pitches.size() - 1);
                    ComposerScore.require(!target.tieNext && !chordTies.contains(last), "This pitch already has a tie.");
                    target.tieNext = true;
                } else {
                    ComposerScore.require(last.pitches.size() >= 2 && last.pitches.stream().noneMatch(pitch -> pitch.tieNext) && chordTies.add(last),
                        "A chord tie follows the completed chord and ties at least two shared pitches.");
                }
                i++;
                continue;
            }
            int interval = indexOf(INTERVALS, cell);
            if (interval > 0) {
                ComposerScore.require(!measureEvents.isEmpty() && last != null && !last.rest() && last.measure == measure &&
                    !chordTies.contains(last) && dynamic.isEmpty() && articulation.isEmpty(),
                    "Put a chord interval directly after its note.");
                int tone = previous + chordDirection * interval;
                if (octave >= 0) tone = octave * 7 + Math.floorMod(tone, 7);
                String pitch = pitch(tone, score.keyFifths, accidentalAt, hasAccidental, alteration, null,writtenOctaves);
                ComposerScore.require(last.pitches.stream().noneMatch(item -> item.name.equals(pitch)), "This interval repeats a pitch already in the chord.");
                ComposerScore.Pitch written=new ComposerScore.Pitch(pitch);
                written.writtenAccidental=hasAccidental;
                last.pitches.add(written);
                octave = -1;
                hasAccidental = false;
                continue;
            }
            int octaveSign = indexOf(OCTAVES, cell);
            if (octaveSign >= 1) {
                ComposerScore.require(octave == -1, "Use one octave sign before the note.");
                octave = octaveSign;
                if ((octave == 1 || octave == 7) && i + 1 < cells.length && cells[i + 1] == cell) {
                    octave = octave == 1 ? 0 : 8;
                    i++;
                }
                continue;
            }
            if (cell == 41 || cell == 35 || cell == 33) {
                ComposerScore.require(octave == -1 && !hasAccidental, "Put one sharp, flat or natural before the octave sign and note.");
                alteration = cell == 41 ? 1 : cell == 35 ? -1 : 0;
                if (alteration != 0 && i + 1 < cells.length && cells[i + 1] == cell) {
                    alteration *= 2;
                    i++;
                }
                hasAccidental = true;
                continue;
            }
            int note = indexOf(NOTES, cell & ~36), rest = indexOf(RESTS, cell);
            ComposerScore.require(note >= 0 || rest >= 0, "Unsupported sign at cell " + (i + 1) + ", dots " + dotNumbers(cell) + ". Open Braille music signs for supported notation.");
            int length = rest >= 0 ? rest : indexOf(LENGTHS, cell & 36);
            int dots = 0;
            while (i + 1 < cells.length && cells[i + 1] == 4) { dots++; i++; }
            ComposerScore.require(dots <= 3, "Use at most three rhythm dots after a note or rest.");
            ComposerScore.Event entry = new ComposerScore.Event();
            entry.part = cursor.part;
            entry.staff = staff;
            entry.voice = voice;
            entry.measure = measure;
            entry.dynamic = dynamic;
            entry.articulation = articulation;
            next.measures = Math.max(next.measures, measure);
            if (rest >= 0) {
                ComposerScore.require(dynamic.isEmpty()&&articulation.isEmpty(), "Put dynamics and articulations before a note or chord.");
                ComposerScore.require((octave == -1 || octave == 4) && !hasAccidental, "Only dot 5, the supplied-rest sign, may precede a rest.");
            } else {
                ComposerScore.require(dynamic.isEmpty() || octave >= 0, "Give the note after the dynamic an octave sign.");
                ComposerScore.require(previous >= 0 || octave >= 0, "Enter an octave sign before the first note. Dot 5 sets octave 4.");
                int degree = octave >= 0 ? octave * 7 + note : previous / 7 * 7 + note;
                if (octave == -1) {
                    if (degree - previous >= 5) degree -= 7;
                    if (previous - degree >= 5) degree += 7;
                }
                String prior = last == null || last.rest() || !last.pitches.get(0).tieNext ? "" : last.pitches.get(0).name;
                String tied = degree >= 0 && !prior.isEmpty() && prior.charAt(0) == LETTERS.charAt(degree % 7) &&
                    prior.charAt(prior.length() - 1) == '0' + degree / 7 - writtenOctaves ? prior : null;
                ComposerScore.Pitch written=new ComposerScore.Pitch(pitch(degree, score.keyFifths, accidentalAt, hasAccidental, alteration, tied,writtenOctaves));
                written.writtenAccidental=hasAccidental;
                entry.pitches.add(written);
                previous = degree;
            }
            last = entry;
            entry.arpeggio=arpeggio;
            arpeggio="";
            entry.bow=bow;
            bow="";
            entry.harpPedals=harpPedals;
            harpPedals=null;
            if(bracketPending){
                ComposerScore.require(!entry.rest(),"Begin the bracket slur on a note or chord.");
                brackets.put(voice,entry);
                bracketPending=false;
            }
            if (pedalDown) { pedalStart = entry; pedalDown = false; }
            if(!pendingHairpin.isEmpty()){
                ComposerScore.require(!entry.rest()&&octave>=0,"Give the note after the hairpin an octave sign.");
                hairpinStarts.put(voice,entry);
                hairpinKinds.put(voice,pendingHairpin);
                pendingHairpin="";
            }
            octave = -1;
            hasAccidental = false;
            dynamic = "";
            articulation = "";
            int actual=tupletNotes>0?tupletSize:1;
            if (tupletNotes>0) tupletNotes--;
            rhythm.add(new BrailleMeasureRhythm.Sign(length, dots, valueMode, actual));
            measureEvents.add(entry);
            next.events.add(entry);
        }
        ComposerScore.require(tupletNotes == 0, tupletSize==3?"Complete the triplet with three notes or rests.":
            "Complete the tuplet with "+tupletSize+" notes or rests.");
        ComposerScore.require(!measureEvents.isEmpty() && !hasAccidental && dynamic.isEmpty() && articulation.isEmpty() && arpeggio.isEmpty() && bow.isEmpty() && harpPedals==null && octave == -1, "Complete the sign with a note or rest.");
        finishSection(next, measureEvents, rhythm, measure, offset, sectionEnd,
            pianoParallel || (voice != cursor.voice && sectionEnd == null));
        ComposerScore.require(pendingHairpin.isEmpty()&&hairpinStarts.isEmpty(),"Complete each hairpin with its matching closing sign.");
        for(int i=0;i<hairpinNotes.size();i++){
            ComposerScore.Event first=hairpinNotes.get(i)[0],lastNote=hairpinNotes.get(i)[1];
            ComposerExpression.Span span=new ComposerExpression.Span();
            span.kind=completedHairpinKinds.get(i);span.part=cursor.part;span.staff=staff;span.voice=first.voice;
            span.startMeasure=first.measure;span.startBeat=first.beat;span.endMeasure=lastNote.measure;
            span.endBeat=java.math.BigDecimal.valueOf(ComposerScore.beatTicks(lastNote.beat)+ComposerScore.duration(lastNote.duration).ticks)
                .divide(java.math.BigDecimal.valueOf(ComposerScore.QUARTER),8,java.math.RoundingMode.HALF_UP)
                .add(java.math.BigDecimal.ONE).stripTrailingZeros().toPlainString();
            boolean crescendo=span.kind.equals("crescendo");
            span.from=crescendo?"p":"f";span.to=crescendo?"f":"p";
            span.hairpinOnly=true;
            next.spans.add(span);
        }
        ComposerScore.require(!bracketPending&&brackets.isEmpty(),"Complete the bracket slur with its closing sign.");
        for(ComposerScore.Event[] bracket:completedBrackets){
            ComposerExpression.Span span=new ComposerExpression.Span();
            span.kind="slur";span.part=cursor.part;span.staff=staff;span.voice=bracket[0].voice;
            span.startMeasure=bracket[0].measure;span.startBeat=bracket[0].beat;
            span.endMeasure=bracket[1].measure;span.endBeat=bracket[1].beat;
            next.spans.add(span);
        }
        List<ComposerScore.Event> addedEvents = next.events.subList(score.events.size(), next.events.size());
        Map<Integer, ComposerScore.Event> pendingChords = new HashMap<>();
        Map<Integer, ComposerScore.Event> pendingSlurs = new HashMap<>();
        Map<Integer, ComposerScore.Event> slurStarts = new HashMap<>();
        Map<Integer, Integer> slurConnections = new HashMap<>();
        for (ComposerScore.Event current : addedEvents) {
            ComposerScore.Event prior = pendingChords.remove(current.voice);
            if (prior != null) {
                int count = 0;
                for (ComposerScore.Pitch pitch : prior.pitches) {
                    if (current.pitches.stream().anyMatch(note -> note.name.equals(pitch.name))) {
                        pitch.tieNext = true;
                        count++;
                    }
                }
                ComposerScore.require(count >= 2, "A chord tie needs at least two of the same pitches in the next chord.");
            }
            if (chordTies.contains(current)) pendingChords.put(current.voice, current);
            ComposerScore.Event slurred=pendingSlurs.remove(current.voice);
            if(slurred!=null){
                ComposerScore.require(!current.rest()&&next.end(slurred)==next.start(current),
                    "A short slur must connect consecutive notes in the same voice.");
                slurStarts.putIfAbsent(current.voice,slurred);
                ComposerScore.require(slurConnections.merge(current.voice,1,Integer::sum)<4,
                    "A phrase of more than four notes needs a long slur sign.");
                boolean junction=convergingSlurs.contains(slurred);
                ComposerScore.require(!junction||shortSlurs.contains(current),"A converging slur needs a second phrase at the next note.");
                if(junction||!shortSlurs.contains(current)){
                    ComposerScore.Event first=slurStarts.remove(current.voice);
                    slurConnections.remove(current.voice);
                    ComposerExpression.Span span=new ComposerExpression.Span();
                    span.kind="slur";span.part=cursor.part;span.staff=staff;span.voice=slurred.voice;
                    span.startMeasure=first.measure;span.startBeat=first.beat;
                    span.endMeasure=current.measure;span.endBeat=current.beat;
                    next.spans.add(span);
                }
            }
            if(shortSlurs.contains(current)) pendingSlurs.put(current.voice,current);
        }
        ComposerScore.require(pendingChords.isEmpty(), "A chord tie needs a following chord in the same voice.");
        ComposerScore.require(pendingSlurs.isEmpty(), "A short slur needs a following note or chord in the same voice.");
        ComposerScore.require(!pedalDown && pedalStart == null, "Complete the pedal range with pedal up after a later note or rest.");
        for (ComposerScore.Event[] pedal : pedals) {
            ComposerExpression.Span span = new ComposerExpression.Span();
            span.kind = "pedal";
            span.part = cursor.part;
            span.staff = staff;
            span.voice = cursor.voice;
            span.startMeasure = pedal[0].measure;
            span.startBeat = pedal[0].beat;
            span.endMeasure = pedal[1].measure;
            span.endBeat = pedal[1].beat;
            next.spans.add(span);
        }
        long end = next.end(last);
        cursor.measure = next.measureAt(end);
        cursor.beat = next.beatAt(end);
        cursor.selected = last.id;
        cursor.duration = last.duration;
        next.validate();
        return new ComposerLanguage.Change(next, cursor, "Music entered as Braille signs. Review the pitches, durations and positions.", false, "braille");
    }

    // BANA 22.3 and 22.3.3. A letter dynamic may have more than one cell.
    private static int[] readHarpPedals(int[] cells,int at){
        ComposerScore.require(at+10<cells.length&&cells[at+5]==7&&cells[at+10]==4,
            "A full harp diagram needs three pedal cells, dots 123, four more pedal cells and dot 3.");
        int[] positions=new int[7];
        for(int i=0;i<positions.length;i++){
            int cell=cells[at+2+i+(i>=3?1:0)];
            ComposerScore.require(cell==3||cell==2||cell==6,"Harp pedals use dots 12 for flat, dot 2 for natural and dots 23 for sharp.");
            positions[i]=cell==3?-1:cell==6?1:0;
        }
        return positions;
    }

    private static String readDynamic(int[] cells, int at) {
        for (String code : DYNAMIC_CODES) {
            int end = at + 1 + code.length();
            if (end >= cells.length || cells[end] == 0) continue;
            boolean matches = true;
            for (int i = 0; i < code.length(); i++)
                if (BRAILLE_ASCII.charAt(cells[at + 1 + i]) != Character.toUpperCase(code.charAt(i))) {
                    matches = false;
                    break;
                }
            if (!matches) continue;
            if (cells[end] == 4) {
                if (end + 1 >= cells.length || (cells[end + 1] & 7) == 0) continue;
            } else if ((cells[end] & 7) != 0) continue;
            return code;
        }
        throw new IllegalArgumentException("Use a supported letter dynamic and put dot 3 before a following sign with dot 1, 2 or 3.");
    }

    private static long finishSection(ComposerScore score, List<ComposerScore.Event> events, List<BrailleMeasureRhythm.Sign> signs,
                                      int measure, long offset, Long sectionEnd, boolean complete) {
        long barEnd = score.measureTicks(measure);
        ComposerScore.require(!complete || sectionEnd == null || sectionEnd == barEnd,
            "The last section does not reach the end of measure " + measure + ".");
        if(complete&&offset==0&&events.size()==1&&events.get(0).rest()&&signs.get(0).durations[0].equals("whole")&&
            (measure!=1||score.pickupTicks==0)&&barEnd!=4L*ComposerScore.QUARTER)
            signs.set(0,BrailleMeasureRhythm.Sign.wholeMeasureRest(barEnd));
        String[] durations = BrailleMeasureRhythm.resolve(signs, (sectionEnd == null ? barEnd : sectionEnd) - offset,
            complete || sectionEnd != null, measure);
        for (int i = 0; i < events.size(); i++) {
            ComposerScore.Event event = events.get(i);
            event.beat = score.beatAt(score.measureStart(measure) + offset);
            event.duration = durations[i];
            offset += ComposerScore.duration(durations[i]).ticks;
        }
        return offset;
    }

    private static String pitch(int degree, int fifths, Map<Integer, Integer> accidentals, boolean explicit, int alteration, String tied,int writtenOctaves) {
        int octave = degree / 7;
        ComposerScore.require(degree >= 0 && octave <= 8, "Use pitches within the sub octave through the super octave.");
        char letter = LETTERS.charAt(degree % 7);
        if (explicit) accidentals.put(degree, alteration);
        String order = fifths >= 0 ? "FCGDAEB" : "BEADGCF";
        int active = order.indexOf(letter) < Math.abs(fifths) ? Integer.signum(fifths) : 0;
        if (tied != null) active = (int)(tied.chars().filter(c -> c == '#').count() - tied.chars().filter(c -> c == 'b').count());
        active = accidentals.getOrDefault(degree, active);
        String[] accidental = { "bb", "b", "", "#", "##" };
        return letter + accidental[active + 2] + (octave-writtenOctaves);
    }

    static ComposerScore practice(String text) throws Exception {
        return build(new ComposerScore(), new ComposerLanguage.Cursor(), text).score;
    }

    static boolean check(int index, String text) throws Exception {
        return lessonFeedback(index, text) == null;
    }

    static String lessonFeedback(int index, String text) throws Exception {
        ComposerScore given = practice(text);
        ComposerScore expected = practice(ANSWERS[index]);
        int shared = Math.min(given.events.size(), expected.events.size());
        for (int i = 0; i < shared; i++) {
            ComposerScore.Event actual = given.events.get(i), target = expected.events.get(i);
            if (actual.staff != target.staff || actual.voice != target.voice || actual.measure != target.measure ||
                !actual.beat.equals(target.beat) || !actual.duration.equals(target.duration) ||
                !actual.dynamic.equals(target.dynamic) || !actual.articulation.equals(target.articulation) ||
                actual.fermata!=target.fermata || !actual.arpeggio.equals(target.arpeggio) || !notes(actual).equals(notes(target)))
                return "Check this position. Expected " + expected.describe(target) + " Your entry has " + given.describe(actual);
        }
        if (given.events.size() < expected.events.size())
            return "The next event is missing. Expected " + expected.describe(expected.events.get(shared));
        if (given.events.size() > expected.events.size())
            return "There is an extra event. " + given.describe(given.events.get(shared));
        if (given.spans.size() != expected.spans.size())
            return "Check the number of expression markings. Expected " + expected.spans.size() + ".";
        for (int i = 0; i < expected.spans.size(); i++) {
            ComposerExpression.Span actual = given.spans.get(i), target = expected.spans.get(i);
            if (!actual.kind.equals(target.kind) || actual.staff != target.staff || actual.voice != target.voice ||
                actual.startMeasure != target.startMeasure || actual.endMeasure != target.endMeasure ||
                !actual.startBeat.equals(target.startBeat) || !actual.endBeat.equals(target.endBeat) ||
                !actual.from.equals(target.from) || !actual.to.equals(target.to))
                return "Check the " + target.kind + " marking. It should begin in measure " + target.startMeasure + " beat " +
                    target.startBeat + " and end in measure " + target.endMeasure + " beat " + target.endBeat + ".";
        }
        return null;
    }

    private static Set<String> notes(ComposerScore.Event event) {
        Set<String> result = new HashSet<>();
        for (ComposerScore.Pitch note : event.pitches) result.add(note.name + ":" + note.tieNext + ":" + note.finger);
        return result;
    }
}
