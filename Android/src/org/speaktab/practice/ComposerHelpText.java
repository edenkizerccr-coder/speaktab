package org.speaktab.practice;

/** Android instructions shared by Composer help and the lesson reference screens. */
final class ComposerHelpText {
    private ComposerHelpText() {}

    static final String PHRASE_ALTERNATIVES =
            "You can write the same music more than one way. Each example below adds C4 at beat 1 and E4 at beat 2 of measure 1. Try one example in an empty measure.\n\n" +
            "In full words\n\n" +
            "measure 1 beat 1 C4 quarter note then E4 quarter note\n\n" +
            "In shorthand\n\n" +
            "m1 b1 C4 qn then E4 qn\n\n" +
            "With a starting position on each line\n\n" +
            "measure 1 beat 1 C4 quarter note\nmeasure 1 beat 2 E4 quarter note\n\n" +
            "Here m1 means measure 1, b1 means beat 1 and qn means quarter note. Then starts the next note when the preceding one ends. When rhythms overlap, give each one its own line and starting position. The rest of this reference lists the local words and forms for notes, chords, rests, markings and the other supported actions.";

    static final String VIBRATO =
            "In Composer, Control+E opens Enter music. Use F3 to More note options and Enter, then F3 to Vibrato optional slight or wide. Type slight or wide; blank means no vibrato. F3 to Preview this entry and Enter, read Review composition changes, then Control+Enter accepts. To change or remove it, open Read or edit applied events with F3 and Enter, select the event, choose Edit this event, and change the same field. These fields have no dedicated shortcut.\n\n" +
            "For local typed entry, Control+D in Composer outside a field opens Describe music. Type C4 half slight vibrato or C4 half wide vibrato. Plain vibrato means slight. Control+Enter previews; read the review and Control+Enter there accepts. Vibrato needs a pitched note, not a rest or unpitched hit. Quoted direction \"vibrato\" is only written text; use the actual vibrato choice when you want the audio effect.\n\n" +
            "Playback gives approximately five pitch cycles per second; wide moves farther than slight. Both basic and sampled sounds emulate it. Save the project with Control+S to retain the editable choice. MusicXML and Guitar Pro exports retain explicit vibrato metadata. This is a preview, not a reproduction of every performer’s vibrato.";

    static final String PERCUSSION =
            "Choose Percussion for drum-kit and other unpitched sounds. In note entry (Control+E), use F3 and Enter on Choose a percussion sound. Choose the named sound, start position and duration. To strike two instruments together, join their names with plus. In Describe music (Control+D), “Bass Drum 1 plus Closed Hi-Hat quarter then Acoustic Snare quarter” gives a kick and closed hi-hat on the first beat, then snare on the next. The complete list is under Percussion sounds in Appendix E.\n\n" +
            "Choose Timpani for pitched drum notes. Enter “C3 half note mf then G3 half note f” in Describe music. The second note is higher and louder. To hear the part’s assigned sound, choose Instrument samples and From score in Sound and playback speed. For the pitches, rhythms, fingering or written direction to check in each instrument, use the worked passages in Appendix E.\n\n" +
            "Acoustic Bass Drum, Bass Drum 1, Side Stick, Acoustic Snare, Hand Clap, Electric Snare.\n\n" +
            "Low Floor Tom, Closed Hi-Hat, High Floor Tom, Pedal Hi-Hat, Low Tom, Open Hi-Hat.\n\n" +
            "Low-Mid Tom, Hi-Mid Tom, Crash Cymbal 1, High Tom, Ride Cymbal 1, Chinese Cymbal.\n\n" +
            "Ride Bell, Tambourine, Splash Cymbal, Cowbell, Crash Cymbal 2, Vibraslap.\n\n" +
            "Ride Cymbal 2, Hi Bongo, Low Bongo, Mute Hi Conga, Open Hi Conga, Low Conga.\n\n" +
            "High Timbale, Low Timbale, High Agogo, Low Agogo, Cabasa, Maracas.\n\n" +
            "Short Whistle, Long Whistle, Short Guiro, Long Guiro, Claves, Hi Wood Block.\n\n" +
            "Low Wood Block, Mute Cuica, Open Cuica, Mute Triangle, Open Triangle.";

    static final String EXPRESSIONS =
            "For a gradual change in volume, choose the intended part, then press Control+H then Control+P for Expression over a passage. In the Expression kind field, type crescendo to grow louder or diminuendo to grow softer. Enter both endpoints, the staff and voice and the starting and ending dynamics. Choose Preview new expression with F3 and Enter. Read where the change begins and ends, then press Control+Enter to accept.\n\n" +
            "Piano pedal and slur are other expression choices. Piano pedal applies across the piano staves. A slur needs existing note beginnings on the same staff and voice. If a range is refused, check its endpoints and look for another expression of the same kind overlapping it. For a local phrase, Control+D opens Describe music. “Crescendo from beat 1 to beat 2” proposes a change from p to f for the current part and location. The review shows the actual range.";

    static final String MEASURE_TOOLS =
            "For insertion, copying or deletion, open Measure tools and set First source measure and Last source measure. Inserting puts that many empty measures before the source range. For copying, enter a separate empty destination range of sufficient length. Deleting removes the range and moves later music back. Each affects every part. These operations need a single meter and a full opening measure. A note held across a boundary, an expression spanning it, or an occupied destination may need attention first. Read the affected measures and events on Review before accepting.";

    static final String GUITAR_PRO_EXPORT =
            "Choose Export applied music as Guitar Pro with F3 and Enter for a Guitar Pro companion. The format report compares supported content after reopening the copy. Save Guitar Pro file keeps the GP file, Save MusicXML master keeps the notation master, and Save Guitar Pro and MusicXML together keeps both and the report in a ZIP. Compare the result if precise notation matters.";

    static final String STAVES_AND_VOICES =
            "In Composer, press Control+D outside a text field for Describe music. Type the phrase, then press Control+Enter for a preview. Read the pitch, start and duration before using Control+Enter on Review to accept.\n\n" +
            "Composer counts locations in quarter-note units. In 4/4, quarter notes start at 1, 2, 3 and 4. In 6/8, the six eighths start at 1, 1.5, 2, 2.5, 3 and 3.5. A dotted quarter lasts 1.5 of those units. These entry coordinates let you specify an offbeat even when you count the music in larger pulses.\n\n" +
            "To put two rhythms together, give each its own staff or voice. For example, enter a whole C5 in measure 4 at beat 1 on Piano staff 1, voice 1. Add a whole C3 at the same beat on staff 2, voice 1. The high and low notes begin together. Use a second voice when rhythms move independently on the same staff. A chord shares one duration. Use separate events for notes with different lengths.\n\n" +
            "Piano and harp allow two staves. Pitched parts use up to four voices per staff. A note can extend across a barline if the score has enough time left. It is written as tied pieces and sounds once. If the review reports an overlap, compare part, staff, voice, start and length with the notes already there before changing your entry.\n\n" +
            "measure 1 beat 1 left hand C3 whole note\n\n" +
            "measure 1 beat 1 right hand C4 plus E4 plus G4 for 1.5 beats\n\n" +
            "beat 2.5 E4 eighth note\n\n" +
            "beat 3 D4 16th note\n\n" +
            "beat 3.25 E4 16th note\n\n" +
            "beat 3.5 F4 quarter note\n\n" +
            "beat 4.5 C4 eighth note\n\n" +
            "In a 4/4 score these lines create seven events. C3 stays on the lower staff for four beats. The upper C4 E4 G4 chord lasts one and a half beats. E4 starts at beat 2.5; D4 at 3; E4 at 3.25; F4 at 3.5; C4 at 4.5. The last two lengths are stated as a quarter and an eighth; these are explicit choices for the example, not lengths guessed from incomplete wording.\n\n" +
            "C3 whole note plus C4 E4 G4 1.5 beats gives two lengths to one phrase. Use the separate left-hand and right-hand lines above. If both rhythms belong on the upper staff, replace left hand with staff 1 voice 2 and right hand with staff 1 voice 1. Adding voice 2 does not change the pitch or instrument.";

    static final String DURATIONS =
            "In Composer, press Control+D outside a text field for Describe music. Type the phrase, then press Control+Enter for a preview. Read the pitch, start and duration before using Control+Enter on Review to accept.\n\n" +
            "In 4/4, C4 for 1.5 beats, C4 1.5 beats, C4 for one and a half beats, and C4 dotted quarter note describe the same length. C4 for 0.5 beats, C4 for half a beat, and C4 eighth note describe half a beat. C4 for 2.5 beats gives two and a half beats. A beat number such as beat 2.5 is a starting place; a length such as for 1.5 beats is elapsed time.\n\n" +
            "Whole, half, quarter, eighth, sixteenth (16th), 32nd, 64th and 128th last 4, 2, 1, 0.5, 0.25, 0.125, 0.0625 and 0.03125 quarter-note beats respectively. Each dot adds half as much time as the previous addition. A dotted half lasts 3 beats, a double dotted quarter lasts 1.75, and a triple dotted quarter lasts 1.875. In Describe music, use triplet, quintuplet or septuplet after a duration when it fits the timing grid. The separate Duration field in Enter music also accepts nonuplet, for nine notes in the time of eight.\n\n" +
            "British names also work: semibreve means whole, minim half, crotchet quarter, quaver eighth, semiquaver 16th, demisemiquaver 32nd and hemidemisemiquaver 64th. Singular and plural forms are accepted. Example: C4 quaver then D4 quaver. Use the full note-value spelling when an abbreviation is unclear.\n\n" +
            "SpeakTab uses quarter-note coordinates: the six eighth positions in 6/8 are 1, 1.5, 2, 2.5, 3 and 3.5. The examples in this chapter use 4/4.\n\n" +
            "A tied duration has one attack held across its written pieces. A repeated chord has a new attack. Android keeps its numeric length and writes ties as needed on MusicXML export. Do not read each tied piece as a separate strum.";

    static final String HARMONICS =
            "In Composer, press Control+D outside a text field for Describe music. Type the phrase, then press Control+Enter for a preview. Read the pitch, start and duration before using Control+Enter on Review to accept.\n\n" +
            "A harmonic needs the base string and fret, the harmonic type and the touching fret. Natural harmonics use an open base string. Artificial harmonics use a fretted base note and a lighter touch above it. The app calculates the sounding pitch; base fret and touching fret are not interchangeable. Fret numbers are relative to the capo.\n\n" +
            "Natural example: measure 1 beat 1 string 1 fret 0 natural harmonic touch fret 12 for 1.5 beats. On a standard guitar this sounds E5. The open string is E4; the touch is at fret 12. You may say touching fret 12, touch at fret 12 or node fret 12. A harmonic request without the type or touching position asks for that missing information.\n\n" +
            "Artificial example: measure 1 beat 1 string 1 fret 3 artificial harmonic touch fret 15 for 1.5 beats. The fretted base is G4 and the sounding harmonic is G5. The touch is twelve frets above the base, not fret 12 on the instrument. Review shows base, touch and sounding note.\n\n" +
            "Supported touch distances above the base are 12 for an octave; 7 or 19 for an octave plus a fifth; and 5 or 24 for two octaves. For an open first string these sound E5, B5 and E6 respectively. Other nodes, pinch and semi harmonics are not guessed by the composer. Imported source descriptions can retain additional harmonic types. The practice sound is a harmonic sample approximation, not a recording of each physical technique.\n\n" +
            "From Composer, F3 to Add guitar harmonic and Enter; F3 through Harmonic type: natural or artificial, Harmonic string, Harmonic base fret, Harmonic touching fret and Harmonic duration; F3 to Preview harmonic and Enter, then Review and Accept these changes.\n\n" +
            "Both types remain in the editable project and MusicXML export with explicit type and sounding pitch. Preview uses the calculated sounding pitch and a harmonic instrument sound. Changing a tuning, capo or harmonic fingering must still agree with its sounding pitch. Choose new harmonic base and touch explicitly before transposing a harmonic passage.";

    static final String GUITAR_CONNECTIONS =
            "In Composer, press Control+D outside a text field for Describe music. Type the phrase, then press Control+Enter for a preview. Read the pitch, start and duration before using Control+Enter on Review to accept.\n\n" +
            "Enter two explicit, adjacent notes on one string. Give the first note a length, then name the connection on the second. A hammer-on moves to a higher fret; a pull-off moves to a lower fret. Hammer off is accepted as an alternative for pull-off. Slide up must go higher and slide down lower. The connection starts from the immediately preceding note on the same part, staff, voice and string.\n\n" +
            "Hammer-on example: string 1 fret 3 for 0.5 beats then hammer on to fret 5 for 0.5 beats. Hammer-on and hammeron also work. The first note is G4 and the second A4 on a standard guitar.\n\n" +
            "Pull-off example: string 1 fret 5 for 0.5 beats then pull off to fret 3 for 0.5 beats. Pull-off, hammer off and hammer-off are accepted. Slide example: string 1 fret 3 for 0.5 beats then slide up to fret 5 for 0.5 beats. For the reverse, begin at fret 5 and slide down to fret 3.\n\n" +
            "The score keeps both timed notes. Playback joins their sound and changes pitch; slide moves gradually, while hammer-on and pull-off change at the second onset. This is a practice approximation. A linked interval cannot exceed two octaves; reattack an intermediate note for a wider passage. Use ordinary notes for the connection, not harmonics or a chord of several strings.\n\n" +
            "Control+E in Composer outside text fields opens Enter music; F3 to More note options and Enter, then F3 to Connection from preceding fretted note optional. Enter hammer-on, pull-off or slide. Preview, review and accept.";

    static final String DYNAMICS =
            "In Composer, press Control+D outside a text field for Describe music. Type the phrase, then press Control+Enter for a preview. Read the pitch, start and duration before using Control+Enter on Review to accept.\n\n" +
            "Dynamics apply to Piano, Guitar and the other pitched composing parts, including Voice. They are not restricted to markings found in your own files. Type the symbol after the note, for example C4 quarter mf, or label it explicitly: C4 quarter dynamic mf. Dynamic and dynamics or marked may precede the symbol. One event takes one dynamic marking.\n\n" +
            "The complete standard-symbol list is p, pp, ppp, pppp, ppppp, pppppp, f, ff, fff, ffff, fffff, ffffff, mp, mf, sf, sfp, sfpp, fp, rf, rfz, sfz, sffz, fz, n, pf, sfzp. The p series becomes softer as more letters are added; the f series louder. mp is moderately soft and mf moderately loud. n means niente, or silence in the preview. The marked change continues to following events on that staff until another marking changes it.\n\n" +
            "Accepted words include pianississimo (ppp), pianissimo (pp), mezzo piano (mp), mezzo forte (mf), forte (f), fortissimo (ff), fortississimo (fff), soft or softly (p), loud or loudly (f), sforzando or sforzato (sfz), rinforzando or rinforzato (rfz), fortepiano (fp), sforzando piano (sfp), sforzato piano (sfzp), and niente (n). Write dynamic piano for p: bare Piano can be the instrument part name.\n\n" +
            "sf, sfz and fz indicate a forceful attack; rf and rfz a reinforced one; sffz a stronger attack. sfp and sfzp settle to p, sfpp to pp, fp changes from f towards p, and pf from p towards f. Playback uses an approximation of these levels and transitions. The written symbol is preserved exactly even when two markings have similar preview sounds.\n\n" +
            "Staccato, staccatissimo, tenuto, accent, accented, strong accent, strong-accent and marcato are local words. Accented means accent; marcato and strong accent mean strong-accent. Example: C4 quarter staccato mf. Choose one articulation per event. In playback staccato and staccatissimo shorten a note, tenuto holds it nearly to its full length, and accents strengthen its attack.\n\n" +
            "Control+E outside Composer fields opens note entry; F3 to More note options and Enter, then F3 to Dynamic marking optional or Articulation optional. Type a listed symbol or accepted name. Preview and review before Apply.\n\n" +
            "A quoted direction retains any other musical instruction: C4 half direction \"dolce e cantabile\". Words, direction, instruction and marking introduce the quoted text. It stays written text in the score and MusicXML. Words such as ritardando, fermata, rubato, con espressione, pizzicato, tremolo, let ring, palm mute or a breathing instruction do not automatically create a corresponding performed effect merely because they are written in quotes.\n\n" +
            "Press Control+H then Control+P for Expression over a passage. Set kind, endpoints, staff, voice and dynamics, choose Preview new expression, read Review and Control+Enter there accepts. Control+H then Control+P also opens Expression over a passage.";

    static final String VOCAL_LYRICS =
            "In Composer, press Control+D outside a text field for Describe music. Type the phrase, then press Control+Enter for a preview. Read the pitch, start and duration before using Control+Enter on Review to accept.\n\n" +
            "Choose a Voice part, or a clearly named singer using the Voice instrument type. Enter sounding note names and octaves, not guitar string-fret pairs. A singer and the guitar accompaniment must be separate parts. In imported vocal music the reader presents notes and octaves without guitar string labels; lyrics appear only when supplied by the source.\n\n" +
            "Use this 4/4 example in an empty Voice part. Each lyric belongs to one note. Start with a soft complete word, increase the level, then give a stronger final attack:\n\n" +
            "measure 1 beat 1 C4 quarter dynamic piano direction \"breathe before the phrase\" lyric \"Sing\"\n\n" +
            "beat 2 D4 quarter mp lyric \"a\"\n\n" +
            "beat 3 E4 quarter mf lyric \"new\"\n\n" +
            "beat 4 G4 quarter sfz lyric \"song\"\n\n" +
            "Alternative vocal markings use the same complete symbol list taught under Dynamics and articulation, including pppppp, ffffff, sfpp, rfz, fp, pf and n. For example A4 half pp lyric \"Stay\", or A4 half fortissimo lyric \"Stay\". Use a new event for a new syllable or new attack; do not give several different lengths to a single chord event.\n\n" +
            "Playback uses a wordless vocal sound. It does not sing the lyric words, choose a breathing point or certify a singer's range. Android retains one lyric item per event. For a gradual vocal crescendo, choose the Voice part, then F3 to Expression over a passage and Enter. Set crescendo and its dynamic endpoints, preview, review and Control+Enter there accepts.";

    static final String FOLLOW_UP_QUESTIONS =
            "In Composer, F3 to Connection and ChatGPT models and Enter opens the connection. Select a model deliberately and use Return to composition. Local preview needs no model. Interpret with ChatGPT sends only when you choose it; it does not apply music.\n\n" +
            "F3 to Read ChatGPT composition replies and Enter opens ChatGPT composition conversation. Use ordinary screen-reader or Braille reading commands on the selectable reply text. This button has no dedicated action shortcut. The original description, previous replies and questions remain together.\n\n" +
            "When a question is waiting, F3 to Your reply to ChatGPT. Type the answer, then F3 to Send reply to ChatGPT and Enter. Enter in the multiline answer inserts a line break; the Send button sends it. The answer is sent with the original request and earlier turns. A connection error or cancellation keeps the answer. Saved Android projects retain unfinished conversation fields.\n\n" +
            "Review and Accept these changes are still required for proposed music; explanation-only replies remain readable. F3 to Start a new composition request and Enter clears the conversation while keeping the score and original description. Edit that description before interpreting a new request. F3 to Return to composer and Enter returns without applying music.";

    static final String STRUMS =
            "From Composer use Control+D outside fields to open Describe music. F3 moves between named controls and Enter activates them. Control+Enter previews; read Review before Control+Enter accepts. Use an empty measure for each alternative. \n\n" +
            "The exact six-string G voicing requested in this lesson is 6-3, 5-2, 4-0, 3-0, 2-3, 1-3. Write the pairs with commas or plus: 6-3 + 5-2 + 4-0 + 3-0 + 2-3 + 1-3 for 1.5 beats. You can also spell each pair as string 6 fret 3. These are string and fret numbers, not left-hand finger numbers.\n\n" +
            "Downstrum, down strum, downstroke and strum down mean an attack from the lower-pitched guitar strings towards the higher-pitched strings. Upstrum, up strum, upstroke and strum up reverse it. The parser also accepts the common downsturm and upsturm spelling. Playback approximates separate string attacks; it does not reproduce the full physical motion of a guitarist.\n\n" +
            "Repeat chord and same chord reattack the preceding chord in the same description and part. Again also repeats the supplied preceding pitches. Then starts a new attack; a semicolon or new line can separate it too. Give its beat explicitly when you want a particular position. Repeat chord does not refer to an unrelated chord elsewhere in an open score.\n\n" +
            "Two measures with G strums a harmonic and C\n\n" +
            "measure 1 beat 1 G chord downstrum for 1.5 beats\n\n" +
            "beat 2.5 upstrum repeat chord for 1 beat\n\n" +
            "beat 3.5 upstrum repeat chord for 0.5 beats\n\n" +
            "beat 4 downstrum repeat chord for 0.5 beats\n\n" +
            "beat 4.5 upstrum repeat chord for 0.5 beats\n\n" +
            "measure 2 beat 1 string 1 fret 0 natural harmonic touch fret 12 for 1.5 beats\n\n" +
            "beat 2.5 C chord for 2.5 beats\n\n" +
            "The first measure has attacks at 1, 2.5, 3.5, 4 and 4.5. Its last three attacks are half a beat each. Beat 4 uses a downstrum in this worked example. Measure 2 starts with an open-first-string natural harmonic touched at fret 12, sounding E5 for 1.5 beats. The C shape then lasts 2.5 beats. This example teaches the specified choices; you can replace every pitch, shape, direction or duration.\n\n" +
            "Alternative single-line entry: measure 1 beat 1 downstroke 6-3, 5-2, 4-0, 3-0, 2-3, 1-3 for two and a half beats then upstroke repeat chord for one and a half beats. It fills a 4/4 bar with two attacks. It is a different rhythm from the five-attack example above.";

    static final String INSTRUMENT_EXAMPLES =
            "In Composer, press Control+D outside a text field for Describe music. Type the phrase, then press Control+Enter for a preview. Read the pitch, start and duration before using Control+Enter on Review to accept.\n\n" +
            "Choose the indicated instrument in a new score with Control+N, or add it under Parts and instruments. Read back the sounding pitches before accepting the example.\n\n" +
            "Bass\n\n" +
            "measure 1 beat 1 string 4 fret 0 half mf then string 3 fret 2 half\n\n" +
            "On standard four-string Bass tuning G2 D2 A1 E1, string 4 fret 0 sounds E1; string 3 fret 2 sounds B1. Set tuning and capo before the notes. Five- or six-string bass is not an authoring type.\n\n" +
            "Ukulele\n\n" +
            "measure 1 beat 1 4-0, 3-0, 2-0, 1-3 for 2 beats then upstrum repeat chord for 2 beats\n\n" +
            "In high-G tuning A4 E4 C4 G4, string 4 is G4, not the lowest sounding string. The supplied pairs form a C chord. Low-G tuning changes string 4 to G3; check Part settings before entering the same fingering.\n\n" +
            "Violin\n\n" +
            "measure 1 beat 1 A4 half mp direction \"arco\"; beat 3 B4 quarter staccato; beat 4 C5 quarter tenuto\n\n" +
            "This writes a bowed instruction and two articulations. SpeakTab uses Instrument markings on an applied event for its supported written bow and string/finger choices. Arco in quotes is a written direction; it does not switch samples automatically.\n\n" +
            "Viola\n\n" +
            "measure 1 beat 1 C3 half p direction \"dolce\"; beat 3 G3 half mf\n\n" +
            "Viola uses sounding octaves. The written dolce instruction means a gentle style; playback retains the explicit p and mf levels.\n\n" +
            "Cello\n\n" +
            "measure 1 beat 1 C2 half pp; beat 3 G2 half mp direction \"espressivo\"\n\n" +
            "The two notes fill a 4/4 measure. Use a different staff or voice only when the instrument actually needs a separate rhythm. The written expression is retained alongside the actual pitches and dynamic changes.\n\n" +
            "Harp\n\n" +
            "measure 1 beat 1 staff 2 C3 whole note; measure 1 beat 1 staff 1 C4 plus E4 plus G4 whole note mf direction \"let ring\"\n\n" +
            "The lower bass and upper chord start together. Set all intended pitches explicitly. Harp pedal diagrams are written markings and do not retune entered notes; use the named instrument-marking controls for the seven D C B E F G A pedal choices. A quoted let ring instruction does not calculate damping or pedal feasibility.\n\n" +
            "Timpani\n\n" +
            "On a Timpani part, use C3 half note mf then G3 half note f in Describe music (Control+D in Composer). Control+Enter previews; read Review and Control+Enter there accepts. Timpani is pitched and uses a bass clef and dedicated sound.\n\n" +
            "Unpitched percussion\n\n" +
            "On a Percussion part, use Bass Drum 1 plus Closed Hi-Hat quarter note then Acoustic Snare quarter note in Describe music (Control+D in Composer). Control+Enter previews; read Review and Control+Enter there accepts. Named sounds create unpitched percussion. See Named percussion sounds and pitched timpani for the field route and complete list of sounds in this help topic.";

}
