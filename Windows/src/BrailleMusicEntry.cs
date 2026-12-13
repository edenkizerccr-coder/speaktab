using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    internal static class BrailleMusicEntry
    {
        internal const string InputName = "Braille music cells or numbered dots";
        internal const string Directions = "Enter six-dot Unicode Braille or type one dot group per cell. In numbered entry, type / at a measure boundary. In Unicode Braille, use a blank between measures. Use one line for a single-staff part. For both hands on piano or harp, start the first line with 46 345 and press Enter for the second line, which starts with 456 345. Use an octave sign for the first note of each measure and enter the same number of measures on both lines. Use Learn Braille music for examples.";
        internal static readonly string[] Titles = { "Two measure piano melody", "Both piano hands", "Two hands with changing rhythms", "Octave changes", "Accidentals", "Sixteenth notes", "Ties across measures", "Chord intervals",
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
            "Shape a phrase with hairpins",
            "Read C4 notes and a quarter rest",
            "Count half notes and rests",
            "Read a single bass line"
        };
        internal static readonly string[] Lessons = {
            "Play four quarter notes per measure. C through B use 1456, 156, 1246, 12456, 1256, 246 and 2456. Dot 5 opens each measure in octave 4. Write C D E F, then G E D C.",
            "Begin the right hand with 46 345. Write C4, D4, E4 and F4 as quarter notes in measure 1, then G4, E4, D4 and C4 as quarters in measure 2. Press Enter for a new line. Begin the left hand with 456 345, then write C3 with a fifth above for measure 1 and C3 with a third above for measure 2. Each chord lasts four beats. Octave 3 is 456, C whole is 13456, the fifth is 35 and the third is 346.",
            "In the left hand, hold C3 with G3 through measure 1 and C3 with E3 through measure 2. In right-hand measure 1 write C4 dotted quarter, eighth rest and D4 half. In measure 2 write E4 and F4 eighths, G4 quarter, quarter rest and C4 quarter. Use dots 3 for the rhythm dot, 1346 for eighth rest, and 1236 for quarter rest.",
            "Begin with the longer-value sign, 45 126 2, to establish quarter notes in this short example. An octave sign can be omitted for a second or third. Write B quarter (dots 2456) in octave 4, then D in octave 5. The third crosses into octave 5 without a new octave sign.",
            "Begin with the longer-value sign, 45 126 2, to establish quarter notes. Dots 146 mark sharp. Dots 16 mark natural. Enter an accidental before the octave sign when both are needed. Write an F-sharp quarter (F quarter is dots 12456) in octave 4 followed by an F-natural quarter.",
            "Dots 6, 126, 2 select the shorter values. The C cell with dots 13456 can then mean a sixteenth. D sixteenth is dots 1356. Write C and D sixteenths in octave 4.",
            "Dots 4, 14 after a note tie it to the same pitch. C whole is dots 13456 in the default longer values. Write middle C as a whole note tied across a measure to another whole C. Use / between measures when typing numbered dots.",
            "Begin with the longer-value sign, 45 126 2, to establish the quarter-note duration. In the piano right hand, write the highest note, followed by intervals down to the lower notes. Dots 346 add the third below. Write a quarter-note chord with E4 (dots 1246) over middle C.",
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
            "Play C4, D4, E4 and F4 as quarters in the right hand. Start crescendo with 345 14 before C4 and close with 345 25 after D4. Start diminuendo with 345 145 before E4 and close with 345 256 after F4. Mark octave 4 at both starts. Put a dot 3 after the right-hand sign before the first hairpin. Hold C3 and G3 for the measure in the left hand. Listen for the rise and fall.",
            "Enter one 4/4 measure: C4 quarter, quarter rest, C4 quarter, C4 quarter. Use the three music signs taught in the explanation and worked example. In Braille music cells or numbered dots, separate numbered cells with spaces. Tab to Check exercise and press Space. Enter is only for starting a second hand on another line; this exercise has one line.",
            "Write C4 quarter, quarter rest and C4 half. Count one, silence, then hold for beats three and four.",
            "In the first measure hold C3 for four beats. In the second measure hold E3 for four beats. Use octave 3 at the start of each measure."
        };
        internal static readonly string[] Answers = {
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
            "46 345 3 345 14 5 1456 156 345 25 345 145 5 1246 12456 345 256\n456 345 456 13456 35",
            "5 1456 1236 1456 1456",
            "5 1456 1236 1345",
            "456 13456 / 456 12346"
        };
        internal static readonly int[] Notes = { 25, 17, 11, 27, 19, 10, 26 };
        internal static readonly int[] Octaves = { -1, 8, 24, 56, 16, 40, 48, 32 };
        internal static readonly int[] Rests = { 45, 39, 37, 13 };
        internal static readonly int[] Lengths = { 0, 32, 4, 36 };
        internal static readonly int[] Intervals = { -1, 12, 44, 60, 20, 52, 18, 36 };
        private static readonly string[] Types = { "eighth", "quarter", "half", "whole" };
        private const string BrailleAscii = " A1B'K2L@CIF/MSP\"E3H9O6R^DJG>NTQ,*5<-U8V.%[$+X!&;:4\\0Z7(_?W]#Y)=";
        private static readonly string[] DynamicCodes = MusicalMarks.Codes.OrderByDescending(code => code.Length).ToArray();

        internal static int AsciiMask(char character) { return BrailleAscii.IndexOf(character); }
        internal static char AsciiCell(int mask) { return BrailleAscii[mask]; }
        internal static readonly Dictionary<string, string> Articulations = new Dictionary<string, string> {
            { "8", "staccato" }, { ",8", "staccatissimo" }, { "_8", "tenuto" }, { ".8", "accent" }, { ";8", "strong-accent" }
        };
        internal const string PianoFingers = " ABL1K";

        internal static string DecodeAscii(string text)
        {
            return new String(text.Trim().ToUpperInvariant().Select(character => {
                if (character == '\r' || character == '\n') return character;
                if (Char.IsWhiteSpace(character)) return ' ';
                int cell = BrailleAscii.IndexOf(character);
                ScoreComposer.Require(cell >= 0, "Computer Braille entry received an unsupported character. Check your input mode or type numbered dots.");
                return (char)(0x2800 + cell);
            }).ToArray());
        }

        internal static string Reference()
        {
            var lines = new List<string>();
            if (AppLocale.Language == "it-IT")
            {
                string[] values = { "crome", "semiminime", "minime", "semibrevi" };
                for (int i = 0; i < Lengths.Length; i++)
                    lines.Add("Note di " + values[i] + ". " + String.Join(", ", Notes.Select((note, pitch) =>
                        "CDEFGAB"[pitch] + " punti " + DotNumbers(note | Lengths[i]))) +
                        ". Pausa: punti " + DotNumbers(Rests[i]) + ".");
                lines.Add("Ottave da 1 a 7. " + String.Join(", ", Octaves.Skip(1).Select((dots, index) =>
                    (index + 1) + " usa i punti " + DotNumbers(dots))) + ".");
                lines.Add("Diesis 146, bemolle 126, bequadro 16. Doppio diesis 146 146, doppio bemolle 126 126. Il punto 3 aggiunge metà della durata. Legatura di valore 4 14. Valori brevi 6 126 2. Valori lunghi 45 126 2.");
                lines.Add("Le dinamiche usano il segno di parola 345. Piano è 345 1234, mezzo forte 345 134 124 e forte 345 124. Prima di un segno che inizia con il punto 1, 2 o 3, aggiungi un punto 3 dopo la dinamica. Dai alla nota successiva un segno di ottava.");
                lines.Add("Il crescendo inizia con 345 14 e termina con 345 25. Il diminuendo inizia con 345 145 e termina con 345 256. Inserisci il segno di chiusura dopo l'ultima nota o accordo interessato. La prima nota dopo l'apertura o la chiusura della forcella richiede un segno di ottava.");
                lines.Add("Per arpeggiare un accordo pianistico su un pentagramma, metti 345 13 prima dell'accordo dal basso verso l'alto, oppure 345 13 13 dall'alto verso il basso.");
                lines.Add("Per la chitarra usa le altezze scritte, un'ottava sopra il suono. Gli intervalli dell'accordo si leggono verso il basso per chitarra e violino, verso l'alto per violoncello. Il dito 1 è 1, il dito 2 è 12, il dito 3 è 123 e il dito 4 è 2. Usa 13 per una corda a vuoto della chitarra o di uno strumento ad arco.");
                lines.Add("Intervalli di accordo da 2 a 8. " + String.Join(", ", Intervals.Skip(1).Select((dots, index) =>
                    (index + 2) + " usa i punti " + DotNumbers(dots))) +
                    ". Nella chiave di violino o nella mano destra gli intervalli scendono; nella chiave di basso o nella mano sinistra salgono.");
                return String.Join(Environment.NewLine + Environment.NewLine, lines);
            }
            for (int i = 0; i < Lengths.Length; i++)
                lines.Add(Types[i] + " notes. " + String.Join(", ", Notes.Select((note, pitch) => "CDEFGAB"[pitch] + " dots " + DotNumbers(note | Lengths[i]))) + ". Rest dots " + DotNumbers(Rests[i]) + ".");
            lines.Add("Octaves 1 through 7. " + String.Join(", ", Octaves.Skip(1).Select((dots, index) => (index + 1) + " uses dots " + DotNumbers(dots))) + ".");
            lines.Add("Sharp 146, flat 126, natural 16. Double sharp 146 146, double flat 126 126. Dot 3 adds half the length. Tie 4 14. Shorter values 6 126 2. Longer values 45 126 2.");
            lines.Add("Dynamics use word sign 345. Piano is 345 1234, mezzo forte is 345 134 124, and forte is 345 124. Before a sign with dot 1, 2 or 3, add a dot 3 after the dynamic. Give the next note an octave sign.");
            lines.Add("Crescendo opens with 345 14 and closes with 345 25. Diminuendo opens with 345 145 and closes with 345 256. Enter the closing sign after the last affected note or chord. Give the first note after an opening or closing hairpin an octave sign.");
            lines.Add("To roll a piano chord on one staff, put 345 13 before the chord for low to high, or 345 13 13 for high to low.");
            lines.Add("Use written pitches on guitar, one octave above the sound. Chord intervals read down for guitar and violin, and up for cello. Finger 1 is 1, finger 2 is 12, finger 3 is 123 and finger 4 is 2. Use 13 for an open string on guitar or a bowed instrument.");
            lines.Add("Chord intervals 2 through 8. " + String.Join(", ", Intervals.Skip(1).Select((dots, index) => (index + 2) + " uses dots " + DotNumbers(dots))) + ". In treble or a right hand, intervals descend. In bass or a left hand, they ascend.");
            return String.Join(Environment.NewLine + Environment.NewLine, lines);
        }

        internal static string Course()
        {
            using (var stream = typeof(BrailleMusicEntry).Assembly.GetManifestResourceStream("SpeakTabHelp.braille_music_course"))
            using (var reader = new System.IO.StreamReader(stream))
                return reader.ReadToEnd();
        }

        private static string DotNumbers(int cell)
        {
            return String.Concat(Enumerable.Range(1, 6).Where(dot => (cell & (1 << (dot - 1))) != 0));
        }

        private static int[] Cells(string text)
        {
            ScoreComposer.Require(!String.IsNullOrWhiteSpace(text) && text.Length <= 2000, "Enter between 1 and 2,000 characters of Braille music.");
            if (text.Any(c => c >= 0x2800 && c <= 0x283f))
            {
                text = Regex.Replace(text, @"^[\s\u2800]+|[\s\u2800]+$", "");
                text = Regex.Replace(text, @"[\s\u2800]*[/|][\s\u2800]*", "/");
                text = Regex.Replace(text, @"[\s\u2800]+", "/");
                return text.Select(c => {
                    ScoreComposer.Require(c == '/' || (c > 0x2800 && c <= 0x283f), "Use six-dot Unicode Braille or numbered dots in one entry.");
                    return c == '/' ? 0 : c - 0x2800;
                }).ToArray();
            }
            return Regex.Split(text.Trim().Replace("/", " / ").Replace("|", " / "), @"\s+").Select(group => {
                if (group == "/") return 0;
                ScoreComposer.Require(Regex.IsMatch(group, "^[1-6]{1,6}$") && group.Distinct().Count() == group.Length,
                    "Invalid dot group '" + group + "'. Enter each dot once, using digits 1 through 6.");
                return group.Sum(dot => 1 << (dot - '1'));
            }).ToArray();
        }

        internal static string EnteredCells(string text)
        {
            ScoreComposer.Require(!String.IsNullOrWhiteSpace(text) && text.Length <= 2000, "Enter Braille music first.");
            var lines = Regex.Split(text.Trim(), @"\r\n|\r|\n").Where(line => !String.IsNullOrWhiteSpace(line));
            return String.Join(Environment.NewLine, lines.Select(line => new String(Cells(line).Select(cell => (char)(0x2800 + cell)).ToArray())));
        }

        internal static string EnteredBrf(string text)
        {
            return new String(EnteredCells(text).Select(cell => cell < 0x2800 ? cell : BrailleAscii[cell - 0x2800]).ToArray()) + Environment.NewLine;
        }

        internal static ComposerProposal Build(ComposerDocument score, ComposerContext cursor, string text)
        {
            ScoreComposer.Require(!String.IsNullOrWhiteSpace(text) && text.Length <= 2000, "Enter between 1 and 2,000 characters of Braille music.");
            var lines = Regex.Split(text.Trim(), @"\r\n|\r|\n").Where(line => !String.IsNullOrWhiteSpace(line)).ToArray();
            var first = Cells(lines[0]);
            if (PianoHand(first) != 0)
            {
                // BANA 29.2 and 29.3, one complete right/left keyboard parallel.
                ScoreComposer.Require(lines.Length == 2 && PianoHand(first) == 1 && cursor.Beat == 1 &&
                    score.Parts.Any(part => part.Id == cursor.PartId && ComposerInstruments.GrandStaff(part)),
                    "Choose a Piano or Harp part at beat 1 and enter a right-hand line followed by a left-hand line.");
                var second = Cells(lines[1]);
                ScoreComposer.Require(PianoHand(second) == 2 && first.Count(cell => cell == 0) == second.Count(cell => cell == 0),
                    "Use the left-hand sign on the second line and enter the same number of measures in both hands.");
                var right = BuildLine(score, cursor, first, 1, true);
                var left = BuildLine(ScoreComposer.Apply(score, right), cursor, second, 2, true);
                right.Actions.AddRange(left.Actions);
                return right;
            }
            return BuildLine(score, cursor, Cells(text), cursor.Staff, false);
        }

        private static int PianoHand(int[] cells)
        {
            return cells.Length >= 2 && cells[1] == 28 ? cells[0] == 40 ? 1 : cells[0] == 56 ? 2 : 0 : 0;
        }

        private static ComposerProposal BuildLine(ComposerDocument score, ComposerContext cursor, int[] cells, int staff, bool pianoParallel)
        {
            var settings = ComposerJson.Clone(score.Settings);
            var proposal = new ComposerProposal { Explanation = "Music entered as Braille signs. Review the pitches, durations and positions." };
            var accidentalAt = new Dictionary<int, int>();
            int measure = cursor.Measure, previous = -1, octave = -1, alteration = 0;
            var initialBar = ScoreComposer.BarAt(score, measure);
            var part = score.Parts.SingleOrDefault(item => item.Id == cursor.PartId);
            decimal exactOffset = (cursor.Beat - 1) * ScoreComposer.Quarter * 4 / initialBar.Denominator;
            long offset = (long)Decimal.Round(exactOffset);
            long? sectionEnd = null;
            bool dividedMeasure = false;
            ScoreComposer.Require(measure >= 1 && measure <= 500 && Math.Abs(offset - exactOffset) < .001m && offset >= 0 &&
                offset < ScoreComposer.BarLength(initialBar), "Choose a valid starting measure and beat in Enter music.");
            int valueMode = BrailleMeasureRhythm.Context;
            bool hasAccidental = false;
            ComposerEvent last = null;
            var chordTies = new HashSet<ComposerEvent>();
            var measureEvents = new List<ComposerEvent>();
            var rhythm = new List<BrailleMeasureRhythm.Sign>();
            var previousVoices = new Dictionary<int, ComposerEvent>();
            var finishedVoices = new Dictionary<int, ComposerEvent>();
            int voice = cursor.Voice;
            bool pedalDown = false;
            int tupletNotes = 0, tupletSize = 1;
            string dynamic = "";
            string articulation = "";
            string arpeggio = "";
            string bow = "";
            string harpPedals = "";
            ComposerEvent pedalStart = null;
            var pedals = new List<KeyValuePair<ComposerEvent, ComposerEvent>>();
            var shortSlurs = new HashSet<ComposerEvent>();
            var convergingSlurs = new HashSet<ComposerEvent>();
            var brackets = new Dictionary<int, ComposerEvent>();
            var completedBrackets = new List<Tuple<ComposerEvent, ComposerEvent>>();
            bool bracketPending = false;
            string pendingHairpin = "";
            var openHairpins = new Dictionary<int, Tuple<string, ComposerEvent>>();
            var completedHairpins = new List<Tuple<string, ComposerEvent, ComposerEvent>>();
            ScoreComposer.Require(part != null && part.Kind != "Percussion" && !(ComposerInstruments.Fretted(part) && part.Tablature),
                "Choose a pitched staff part. Braille pitches do not supply tablature fingering.");
            int chordDirection = staff == 2 || part.Kind == "Cello" || part.Kind == "Bass" ? 1 : -1;
            int writtenOctaves = ComposerInstruments.OctaveStaff(part) ? 1 : 0;
            bool stringFingering = ComposerInstruments.Fretted(part) || ComposerInstruments.Bowed(part);
            int opening = pianoParallel ? 2 : 0;
            if (pianoParallel && opening < cells.Length && cells[opening] == 28) { chordDirection *= -1; opening++; }
            if (pianoParallel && opening < cells.Length && cells[opening] == 4) opening++;
            for (int i = opening; i < cells.Length; i++)
            {
                int cell = cells[i];
                var bar = ScoreComposer.BarAt(score, measure);
                if (cell == 0)
                {
                    ScoreComposer.Require(measureEvents.Count > 0 && !bracketPending && pendingHairpin.Length == 0 && tupletNotes == 0 && !hasAccidental && !pedalDown && dynamic.Length == 0 && articulation.Length == 0 && arpeggio.Length == 0 && bow.Length == 0 && harpPedals.Length == 0 && octave == -1 &&
                        i > 0 && i + 1 < cells.Length && measure < 500, "Use a measure break only after filling a measure and before another event.");
                    FinishSection(measureEvents, rhythm, bar, offset, sectionEnd, true);
                    finishedVoices[voice] = last;
                    if (pianoParallel || voice != cursor.Voice) previous = -1;
                    previousVoices = finishedVoices;
                    finishedVoices = new Dictionary<int, ComposerEvent>();
                    voice = cursor.Voice;
                    last = previousVoices[voice];
                    measureEvents.Clear(); rhythm.Clear();
                    measure++; offset = 0; sectionEnd = null; dividedMeasure = false; accidentalAt.Clear();
                    continue;
                }
                // BANA 11.1.2. Branches share their section's start and last for the same time.
                if (i + 1 < cells.Length &&
                    ((cell == 16 && cells[i + 1] == 2) || (cell == 40 && cells[i + 1] == 5)))
                {
                    bool anotherVoice = cell == 16;
                    ScoreComposer.Require(measureEvents.Count > 0 && !bracketPending && pendingHairpin.Length == 0 && !hasAccidental && !pedalDown && pedalStart == null &&
                        tupletNotes == 0 && octave == -1 && dynamic.Length == 0 && articulation.Length == 0 && arpeggio.Length == 0 && bow.Length == 0 && harpPedals.Length == 0 && i + 2 < cells.Length && cells[i + 2] != 0 &&
                        (voice == cursor.Voice || sectionEnd.HasValue), "Put the division or part-measure in-accord between complete passages.");
                    long end = FinishSection(measureEvents, rhythm, bar, offset, sectionEnd, false);
                    finishedVoices[voice] = last;
                    if (anotherVoice)
                    {
                        ScoreComposer.Require(voice < 8, "This in-accord exceeds the eight rhythm lines available on this staff.");
                        voice++;
                        sectionEnd = end;
                    }
                    else
                    {
                        ScoreComposer.Require(end < ScoreComposer.BarLength(bar), "A measure division needs room for a following section.");
                        offset = end;
                        voice = cursor.Voice;
                        sectionEnd = null;
                    }
                    if (!finishedVoices.TryGetValue(voice, out last))
                        previousVoices.TryGetValue(voice, out last);
                    dividedMeasure = true;
                    previous = -1;
                    accidentalAt.Clear();
                    measureEvents.Clear();
                    rhythm.Clear();
                    i++;
                    continue;
                }
                // BANA 11.1.1. Full-measure in-accord starts another voice at the same bar.
                if (cell == 35 && i + 1 < cells.Length && cells[i + 1] == 28)
                {
                    ScoreComposer.Require(!dividedMeasure && offset == 0 && ScoreComposer.BarLength(bar) == (long)bar.Numerator * ScoreComposer.Quarter * 4 / bar.Denominator &&
                        measureEvents.Count > 0 && !bracketPending && tupletNotes == 0 && !hasAccidental && !pedalDown && pedalStart == null && dynamic.Length == 0 && articulation.Length == 0 && arpeggio.Length == 0 && bow.Length == 0 && harpPedals.Length == 0 &&
                        octave == -1 && i + 2 < cells.Length && cells[i + 2] != 0,
                        "A full-measure in-accord needs music on both sides and starts at beat 1 of a complete measure.");
                    ScoreComposer.Require(voice < 8, "This in-accord exceeds the eight rhythm lines available on this staff.");
                    FinishSection(measureEvents, rhythm, bar, 0, null, true);
                    finishedVoices[voice++] = last;
                    previousVoices.TryGetValue(voice, out last);
                    previous = -1;
                    accidentalAt.Clear();
                    measureEvents.Clear();
                    rhythm.Clear();
                    i++;
                    continue;
                }
                // BANA 29.10.1(a,b). Down precedes its event; up follows the event at release.
                if ((cell == 35 || cell == 33) && i + 1 < cells.Length && cells[i + 1] == 9)
                {
                    ScoreComposer.Require(part.Kind == "Piano" && voice == cursor.Voice && !hasAccidental && octave == -1,
                        "Enter pedal markings in the principal piano voice at a note or rest.");
                    if (cell == 35)
                    {
                        ScoreComposer.Require(!pedalDown && pedalStart == null, "Finish the previous pedal range first.");
                        pedalDown = true;
                    }
                    else
                    {
                        ScoreComposer.Require(!pedalDown && pedalStart != null && last != pedalStart && measureEvents.Contains(last),
                            "Pedal up must follow a later note or rest in the same hand as pedal down.");
                        pedals.Add(new KeyValuePair<ComposerEvent, ComposerEvent>(pedalStart, last));
                        pedalStart = null;
                    }
                    i++;
                    continue;
                }
                if (cell == 35 && i + 1 < cells.Length && cells[i + 1] == 7)
                {
                    ScoreComposer.Require(measureEvents.Count > 0 && !last.Fermata && !hasAccidental && octave == -1 &&
                        dynamic.Length == 0 && articulation.Length == 0 && !pedalDown && !bracketPending && tupletNotes != tupletSize,
                        "Place a fermata after a complete note, chord or rest.");
                    last.Fermata = true;
                    i++;
                    continue;
                }
                if ((cell == 32 || cell == 24) && i + 2 < cells.Length && cells[i + 1] == 35 && cells[i + 2] == 2)
                {
                    valueMode = cell == 32 ? BrailleMeasureRhythm.Short : BrailleMeasureRhythm.Long;
                    i += 2;
                    continue;
                }
                if (ComposerInstruments.Bowed(part) && cell==35 && i+1<cells.Length && (cells[i+1]==3||cells[i+1]==4))
                {
                    ScoreComposer.Require(bow.Length==0&&octave==-1&&!hasAccidental,"Put the bow sign before its note or chord.");
                    bow=cells[++i]==3?"down":"up";
                    continue;
                }
                if (cell == 28)
                {
                    char following = i + 1 < cells.Length ? AsciiCell(cells[i + 1]) : ' ';
                    if (following == '-' && part.Kind == "Harp")
                    {
                        ScoreComposer.Require(harpPedals.Length==0 && !hasAccidental && octave==-1,
                            "Put one harp pedal diagram before its note or rest.");
                        harpPedals=ReadHarpPedals(cells,ref i);
                        previous=-1;
                        continue;
                    }
                    if (following == 'K')
                    {
                        ScoreComposer.Require(part.Kind == "Piano" && arpeggio.Length == 0 && !hasAccidental && octave == -1 && articulation.Length == 0,
                            "Put the arpeggio sign before the first note of a piano chord.");
                        i++;
                        bool downward = i + 1 < cells.Length && AsciiCell(cells[i + 1]) == 'K';
                        if (downward) i++;
                        arpeggio = downward ? "down" : "up";
                        continue;
                    }
                    if (following == 'C' || following == 'D')
                    {
                        ScoreComposer.Require(part.Kind == "Piano" && pendingHairpin.Length == 0 && !openHairpins.ContainsKey(voice) &&
                            !hasAccidental && octave == -1 && articulation.Length == 0,
                            "Put a hairpin opening before the note in a piano voice. Close any earlier hairpin first.");
                        pendingHairpin = following == 'C' ? "crescendo" : "diminuendo";
                        i++;
                        if (i + 1 < cells.Length && cells[i + 1] == 4) i++;
                        continue;
                    }
                    if (following == '3' || following == '4')
                    {
                        Tuple<string, ComposerEvent> earlierHairpin;
                        openHairpins.TryGetValue(voice, out earlierHairpin);
                        ScoreComposer.Require(earlierHairpin != null && earlierHairpin.Item1 == (following == '3' ? "crescendo" : "diminuendo") &&
                            measureEvents.Contains(last) && !last.Rest && !hasAccidental && octave == -1 &&
                            dynamic.Length == 0 && articulation.Length == 0 && !bracketPending,
                            "Close the matching hairpin after its last note or chord in the same voice.");
                        completedHairpins.Add(Tuple.Create(earlierHairpin.Item1, earlierHairpin.Item2, last));
                        openHairpins.Remove(voice);
                        previous = -1;
                        i++;
                        continue;
                    }
                    ScoreComposer.Require(dynamic.Length == 0 && !hasAccidental && octave == -1,
                        "Put the dynamic before the accidental and octave sign of its note.");
                    dynamic = ReadDynamic(cells, ref i);
                    continue;
                }
                string articulationCode = cell == 38 ? "8" :
                    i + 1 < cells.Length && cells[i + 1] == 38 ? AsciiCell(cell).ToString() + "8" : "";
                string mark;
                if (Articulations.TryGetValue(articulationCode, out mark))
                {
                    ScoreComposer.Require(articulation.Length == 0 && octave == -1 && !hasAccidental,
                        "Put one articulation before the note's accidental and octave sign.");
                    articulation = mark;
                    if (articulationCode.Length == 2) i++;
                    continue;
                }
                if (i + 1 < cells.Length && ((cell == 48 && cells[i + 1] == 3) || (cell == 24 && cells[i + 1] == 6)))
                {
                    ScoreComposer.Require(octave == -1 && !hasAccidental && articulation.Length == 0,
                        "Put a bracket slur outside the note's accidental and octave sign.");
                    if (cell == 48)
                    {
                        ScoreComposer.Require(!bracketPending && !brackets.ContainsKey(voice), "Close the current bracket slur before opening another.");
                        bracketPending = true;
                    }
                    else
                    {
                        ComposerEvent start;
                        brackets.TryGetValue(voice, out start);
                        ScoreComposer.Require(!bracketPending && start != null && measureEvents.Contains(last) && last != start && !last.Rest,
                            "Close a bracket slur after a later note in the same voice.");
                        brackets.Remove(voice);
                        completedBrackets.Add(Tuple.Create(start, last));
                    }
                    i++;
                    continue;
                }
                bool converging = cell==32 && i+1<cells.Length && cells[i+1]==9;
                if (cell == 9 || converging)
                {
                    ScoreComposer.Require(measureEvents.Count > 0 && last != null && !last.Rest &&
                        octave == -1 && !hasAccidental && dynamic.Length == 0 && articulation.Length == 0 && shortSlurs.Add(last),
                        "Place a short slur after a note or chord.");
                    if(converging)
                    {
                        convergingSlurs.Add(last);
                        i++;
                    }
                    continue;
                }
                int finger = PianoFingers.IndexOf(AsciiCell(cell));
                if (finger > 0)
                {
                    ScoreComposer.Require((part.Kind == "Piano" || stringFingering) && measureEvents.Count > 0 && !last.Rest && !hasAccidental &&
                        octave == -1 && !bracketPending && !pedalDown && tupletNotes != tupletSize &&
                        dynamic.Length == 0 && articulation.Length == 0 &&
                        !shortSlurs.Contains(last) && !chordTies.Contains(last) && !last.Pitches.Last().TieNext &&
                        last.Pitches.Last().Finger < 0, "Put a fingering sign immediately after its note or chord interval.");
                    last.Pitches.Last().Finger = stringFingering && finger==5 ? 0 : finger;
                    continue;
                }
                // BANA 8.4–8.5. A numbered group has dots 456, a lowered digit, and dot 3.
                bool numberedTuplet = cell == 56 && i + 2 < cells.Length && cells[i + 2] == 4 &&
                    Char.IsDigit(AsciiCell(cells[i + 1]));
                if (cell == 6 || numberedTuplet)
                {
                    ScoreComposer.Require(tupletNotes == 0 && octave == -1 && !hasAccidental,
                        "Start the tuplet before its first note or rest. Finish a previous group first.");
                    tupletSize = numberedTuplet ? AsciiCell(cells[i + 1]) - '0' : 3;
                    ScoreComposer.Require(tupletSize == 3 || tupletSize == 5 || tupletSize == 7 || tupletSize == 9, "Use a group of three, five, seven or nine notes.");
                    tupletNotes = tupletSize;
                    if (numberedTuplet) i += 2;
                    continue;
                }
                if ((cell == 8 || cell == 40) && i + 1 < cells.Length && cells[i + 1] == 9)
                {
                    ScoreComposer.Require(measureEvents.Count > 0 && !last.Rest && octave == -1 && !hasAccidental && dynamic.Length == 0 && articulation.Length == 0,
                        "Put a tie immediately after its note or interval.");
                    if (cell == 8)
                    {
                        ScoreComposer.Require(!last.Pitches.Last().TieNext && !chordTies.Contains(last), "This pitch already has a tie.");
                        last.Pitches.Last().TieNext = true;
                    }
                    else
                    {
                        ScoreComposer.Require(last.Pitches.Count >= 2 && !last.Pitches.Any(pitch => pitch.TieNext) && chordTies.Add(last),
                            "A chord tie follows the completed chord and ties at least two shared pitches.");
                    }
                    i++;
                    continue;
                }
                int interval = Array.IndexOf(Intervals, cell);
                if (interval > 0)
                {
                    ScoreComposer.Require(measureEvents.Count > 0 && last != null && !last.Rest && last.Measure == measure &&
                        !chordTies.Contains(last) && dynamic.Length == 0 && articulation.Length == 0,
                        "Put a chord interval directly after its note.");
                    int tone = previous + chordDirection * interval;
                    if (octave >= 0) tone = octave * 7 + (tone % 7 + 7) % 7;
                    string pitch = Pitch(tone, bar.KeyFifths.GetValueOrDefault(), accidentalAt, hasAccidental, alteration, null, writtenOctaves);
                    ScoreComposer.Require(!last.Pitches.Any(item => item.Name == pitch), "This interval repeats a pitch already in the chord.");
                    last.Pitches.Add(new ComposerPitch { Name = pitch, WrittenAccidental = hasAccidental });
                    octave = -1; hasAccidental = false;
                    continue;
                }
                int octaveSign = Array.IndexOf(Octaves, cell);
                if (octaveSign >= 1)
                {
                    ScoreComposer.Require(octave == -1, "Use one octave sign before the note.");
                    octave = octaveSign;
                    if ((octave == 1 || octave == 7) && i + 1 < cells.Length && cells[i + 1] == cell)
                    {
                        octave = octave == 1 ? 0 : 8;
                        i++;
                    }
                    continue;
                }
                if (cell == 41 || cell == 35 || cell == 33)
                {
                    ScoreComposer.Require(octave == -1 && !hasAccidental, "Put one sharp, flat or natural before the octave sign and note.");
                    alteration = cell == 41 ? 1 : cell == 35 ? -1 : 0;
                    if (alteration != 0 && i + 1 < cells.Length && cells[i + 1] == cell)
                    {
                        alteration *= 2;
                        i++;
                    }
                    hasAccidental = true;
                    continue;
                }
                int note = Array.IndexOf(Notes, cell & ~36), rest = Array.IndexOf(Rests, cell);
                ScoreComposer.Require(note >= 0 || rest >= 0, "Unsupported sign at cell " + (i + 1) + ", dots " + DotNumbers(cell) + ". Open Braille music signs for supported notation.");
                int length = rest >= 0 ? rest : Array.IndexOf(Lengths, cell & 36);
                int dots = 0;
                while (i + 1 < cells.Length && cells[i + 1] == 4) { dots++; i++; }
                ScoreComposer.Require(dots < ScoreComposer.DotPrefixes.Length, "Use at most three rhythm dots after a note or rest.");
                var entry = new ComposerEvent { PartId = cursor.PartId, Staff = staff, Voice = voice, Measure = measure, Rest = rest >= 0, Dynamic = dynamic, Articulation = articulation, Arpeggio = arpeggio, Bow = bow, HarpPedals = harpPedals };
                if (entry.Rest)
                {
                    ScoreComposer.Require(dynamic.Length == 0 && articulation.Length == 0 && pendingHairpin.Length == 0 && arpeggio.Length == 0, "Put dynamics, hairpins and articulations before a note or chord.");
                    ScoreComposer.Require((octave == -1 || octave == 4) && !hasAccidental, "Only dot 5, the supplied-rest sign, may precede a rest.");
                }
                else
                {
                    ScoreComposer.Require((dynamic.Length == 0 && pendingHairpin.Length == 0) || octave >= 0, "Give the note after the dynamic or hairpin an octave sign.");
                    ScoreComposer.Require(previous >= 0 || octave >= 0, "Enter an octave sign before the first note. Dot 5 sets octave 4.");
                    int degree = octave >= 0 ? octave * 7 + note : previous / 7 * 7 + note;
                    if (octave == -1)
                    {
                        if (degree - previous >= 5) degree -= 7;
                        if (previous - degree >= 5) degree += 7;
                    }
                    string tied = degree >= 0 && last != null && !last.Rest && last.Pitches[0].TieNext &&
                        last.Pitches[0].Name[0] == "CDEFGAB"[degree % 7] && last.Pitches[0].Name.Last() == (char)('0' + degree / 7 - writtenOctaves)
                        ? last.Pitches[0].Name : null;
                    entry.Pitches.Add(new ComposerPitch { Name = Pitch(degree, bar.KeyFifths.GetValueOrDefault(), accidentalAt, hasAccidental, alteration, tied, writtenOctaves),
                        WrittenAccidental = hasAccidental });
                    previous = degree;
                }
                last = entry; octave = -1; hasAccidental = false; dynamic = ""; articulation = ""; arpeggio = ""; bow = ""; harpPedals = "";
                if (bracketPending)
                {
                    ScoreComposer.Require(!entry.Rest, "Begin the bracket slur on a note or chord.");
                    brackets.Add(voice, entry);
                    bracketPending = false;
                }
                if (pedalDown) { pedalStart = entry; pedalDown = false; }
                if (pendingHairpin.Length > 0)
                {
                    openHairpins.Add(voice, Tuple.Create(pendingHairpin, entry));
                    pendingHairpin = "";
                }
                if (tupletNotes > 0)
                {
                    entry.TupletActual = tupletSize;
                    entry.TupletNormal = tupletSize == 3 ? 2 : tupletSize == 9 ? 8 : 4;
                    tupletNotes--;
                }
                rhythm.Add(new BrailleMeasureRhythm.Sign(length, dots, valueMode, entry.TupletActual, entry.TupletNormal));
                measureEvents.Add(entry);
                proposal.Actions.Add(new ComposerAction { Op = "add", Event = entry });
                settings.Measures = Math.Max(settings.Measures, measure);
            }
            ScoreComposer.Require(tupletNotes == 0, tupletSize == 3 ? "Complete the triplet with three notes or rests." :
                "Complete the tuplet with " + tupletSize + " notes or rests.");
            ScoreComposer.Require(measureEvents.Count > 0 && !hasAccidental && dynamic.Length == 0 && articulation.Length == 0 && arpeggio.Length == 0 && bow.Length == 0 && harpPedals.Length == 0 && octave == -1, "Complete the sign with a note or rest.");
            FinishSection(measureEvents, rhythm, ScoreComposer.BarAt(score, measure), offset, sectionEnd,
                pianoParallel || (voice != cursor.Voice && !sectionEnd.HasValue));
            var addedEvents = proposal.Actions.Select(action => action.Event).ToList();
            ScoreComposer.Require(pendingHairpin.Length == 0 && openHairpins.Count == 0, "Complete each hairpin with its matching closing sign.");
            foreach (var hairpin in completedHairpins)
            {
                var first = hairpin.Item2;
                var end = hairpin.Item3;
                int denominator = ScoreComposer.BarAt(score, end.Measure).Denominator;
                decimal length = ScoreComposer.Duration(end.Duration, end.TupletActual, end.TupletNormal) * denominator / (ScoreComposer.Quarter * 4m);
                bool crescendo = hairpin.Item1 == "crescendo";
                proposal.Actions.Add(new ComposerAction { Op = "span", Span = new ComposerSpan {
                    Kind = hairpin.Item1, PartId = cursor.PartId, Staff = staff, Voice = first.Voice,
                    StartMeasure = first.Measure, StartBeat = first.Beat, EndMeasure = end.Measure, EndBeat = end.Beat + length,
                    FromDynamic = crescendo ? "p" : "f", ToDynamic = crescendo ? "f" : "p", HairpinOnly = true
                } });
            }
            ScoreComposer.Require(!bracketPending && brackets.Count == 0, "Complete the bracket slur with its closing sign.");
            foreach (var bracket in completedBrackets)
                proposal.Actions.Add(new ComposerAction { Op = "span", Span = new ComposerSpan {
                    Kind = "slur", PartId = cursor.PartId, Staff = staff, Voice = bracket.Item1.Voice,
                    StartMeasure = bracket.Item1.Measure, StartBeat = bracket.Item1.Beat,
                    EndMeasure = bracket.Item2.Measure, EndBeat = bracket.Item2.Beat
                } });
            var lanes = addedEvents.GroupBy(entry => entry.Voice);
            foreach (var lane in lanes)
            {
                ComposerEvent prior = null;
                ComposerEvent phraseStart = null;
                int slurredConnections = 0;
                foreach (var current in lane.Concat(new ComposerEvent[] { null }))
                {
                    if (prior != null && chordTies.Contains(prior))
                    {
                        var shared = prior.Pitches.Where(pitch => current != null && current.Pitches.Any(
                            next => ScoreComposer.SameNote(next, pitch))).ToList();
                        ScoreComposer.Require(shared.Count >= 2, "A chord tie needs at least two of the same pitches in the next chord.");
                        foreach (var pitch in shared) pitch.TieNext = true;
                    }
                    if (prior != null && shortSlurs.Contains(prior))
                    {
                        ScoreComposer.Require(current != null && !current.Rest,
                            "A short slur needs a following note or chord in the same voice.");
                        long priorOffset = MeasureOffset(score, prior) + ScoreComposer.Duration(prior.Duration, prior.TupletActual, prior.TupletNormal);
                        bool follows = prior.Measure == current.Measure ? priorOffset == MeasureOffset(score, current) :
                            prior.Measure + 1 == current.Measure && current.Beat == 1 &&
                            priorOffset == ScoreComposer.BarLength(ScoreComposer.BarAt(score, prior.Measure));
                        ScoreComposer.Require(follows, "A short slur must connect consecutive notes.");
                        if (phraseStart == null) phraseStart = prior;
                        slurredConnections++;
                        ScoreComposer.Require(slurredConnections < 4, "A phrase of more than four notes needs a long slur sign.");
                        bool junction=convergingSlurs.Contains(prior);
                        ScoreComposer.Require(!junction||shortSlurs.Contains(current),"A converging slur needs a second phrase at the next note.");
                        if (junction || !shortSlurs.Contains(current))
                        {
                            proposal.Actions.Add(new ComposerAction { Op = "span", Span = new ComposerSpan {
                                Kind = "slur", PartId = cursor.PartId, Staff = staff, Voice = prior.Voice,
                                StartMeasure = phraseStart.Measure, StartBeat = phraseStart.Beat,
                                EndMeasure = current.Measure, EndBeat = current.Beat
                            } });
                            phraseStart = null;
                            slurredConnections = 0;
                        }
                    }
                    prior = current;
                }
            }
            ScoreComposer.Require(!pedalDown && pedalStart == null, "Complete the pedal range with pedal up after a later note or rest.");
            foreach (var pedal in pedals)
                proposal.Actions.Add(new ComposerAction { Op = "span", Span = new ComposerSpan {
                    Kind = "pedal", PartId = cursor.PartId, Staff = staff, Voice = cursor.Voice,
                    StartMeasure = pedal.Key.Measure, StartBeat = pedal.Key.Beat,
                    EndMeasure = pedal.Value.Measure, EndBeat = pedal.Value.Beat
                } });
            if (settings.Measures != score.Settings.Measures) proposal.Actions.Insert(0, new ComposerAction { Op = "settings", Settings = settings });
            return proposal;
        }

        private static long MeasureOffset(ComposerDocument score, ComposerEvent entry)
        {
            int denominator = ScoreComposer.BarAt(score, entry.Measure).Denominator;
            return (long)Math.Round((entry.Beat - 1) * ScoreComposer.Quarter * 4 / denominator);
        }

        // BANA 31.2.3, a complete Salzedo pedal diagram.
        private static string ReadHarpPedals(int[] cells, ref int at)
        {
            ScoreComposer.Require(at+10<cells.Length && cells[at+5]==7 && cells[at+10]==4,
                "A full harp diagram needs three pedal cells, dots 123, four more pedal cells and dot 3.");
            var positions=new List<string>();
            for(int i=0;i<7;i++)
            {
                int value=cells[at+2+i+(i>=3?1:0)];
                ScoreComposer.Require(value==3||value==2||value==6,"Harp pedals use dots 12 for flat, dot 2 for natural and dots 23 for sharp.");
                positions.Add("DCBEFGA"[i]+(value==3?"-1":value==6?"1":"0"));
            }
            at+=10;
            return String.Join(" ",positions);
        }

        // BANA 22.3 and 22.3.3. A letter dynamic may have more than one cell.
        private static string ReadDynamic(int[] cells, ref int at)
        {
            foreach (string code in DynamicCodes)
            {
                int end = at + 1 + code.Length;
                if (end >= cells.Length || cells[end] == 0) continue;
                bool matches = true;
                for (int i = 0; i < code.Length; i++)
                    if (BrailleAscii[cells[at + 1 + i]] != Char.ToUpperInvariant(code[i]))
                    {
                        matches = false;
                        break;
                    }
                if (!matches) continue;
                if (cells[end] == 4)
                {
                    if (end + 1 >= cells.Length || (cells[end + 1] & 7) == 0) continue;
                    end++;
                }
                else if ((cells[end] & 7) != 0) continue;
                at = end - 1;
                return code;
            }
            throw new System.IO.InvalidDataException("Use a supported letter dynamic and put dot 3 before a following sign with dot 1, 2 or 3.");
        }

        private static long FinishSection(List<ComposerEvent> events, List<BrailleMeasureRhythm.Sign> signs, ComposerBar bar,
            long offset, long? sectionEnd, bool complete)
        {
            long barEnd = ScoreComposer.BarLength(bar);
            ScoreComposer.Require(!complete || !sectionEnd.HasValue || sectionEnd.Value == barEnd,
                "The last section does not reach the end of measure " + bar.Number + ".");
            if (complete && offset == 0 && events.Count == 1 && events[0].Rest && events[0].TupletActual == 1 &&
                signs[0].Durations[0] == "whole" && bar.PickupTicks == 0 && barEnd != ScoreComposer.Quarter * 4)
                signs[0] = BrailleMeasureRhythm.Sign.WholeMeasureRest((int)barEnd);
            string[] durations = BrailleMeasureRhythm.Resolve(signs, (sectionEnd ?? barEnd) - offset, complete || sectionEnd.HasValue, bar.Number);
            for (int i = 0; i < events.Count; i++)
            {
                events[i].Beat = 1 + offset * (decimal)bar.Denominator / (4 * ScoreComposer.Quarter);
                events[i].Duration = durations[i];
                offset += ScoreComposer.Duration(durations[i], events[i].TupletActual, events[i].TupletNormal);
            }
            return offset;
        }

        private static string Pitch(int degree, int fifths, IDictionary<int, int> accidentals, bool explicitAccidental, int alteration, string tied, int writtenOctaves)
        {
            int octave = degree / 7;
            ScoreComposer.Require(degree >= 0 && octave <= 8, "Use pitches within the sub octave through the super octave.");
            char letter = "CDEFGAB"[degree % 7];
            if (explicitAccidental) accidentals[degree] = alteration;
            int active;
            if (!accidentals.TryGetValue(degree, out active))
            {
                string order = fifths >= 0 ? "FCGDAEB" : "BEADGCF";
                active = order.IndexOf(letter) < Math.Abs(fifths) ? Math.Sign(fifths) : 0;
                if (tied != null) active = tied.Count(c => c == '#') - tied.Count(c => c == 'b');
            }
            return letter + new String(active < 0 ? 'b' : '#', Math.Abs(active)) + (octave-writtenOctaves).ToString(CultureInfo.InvariantCulture);
        }

        internal static ComposerDocument Practice(string text)
        {
            var score = new ComposerDocument();
            return ScoreComposer.Apply(score, Build(score, new ComposerContext(), text));
        }

        internal static bool CheckLesson(int index, string text)
        {
            return LessonFeedback(index, text) == null;
        }

        internal static string LocalizeError(string message)
        {
            if (AppLocale.Language != "it-IT" || String.IsNullOrEmpty(message)) return message;
            Match dynamicError = Regex.Match(message, @"^Invalid dot group '([^']+)'\. Enter each dot once, using digits 1 through 6\.$");
            if (dynamicError.Success)
                return "Gruppo di punti non valido '" + dynamicError.Groups[1].Value +
                    "'. Inserisci ogni punto una sola volta, usando le cifre da 1 a 6.";
            dynamicError = Regex.Match(message, @"^Unsupported sign at cell (\d+), dots ([1-6]+)\. Open Braille music signs for supported notation\.$");
            if (dynamicError.Success)
                return "Segno non supportato nella cella " + dynamicError.Groups[1].Value +
                    ", punti " + dynamicError.Groups[2].Value +
                    ". Apri Segni della musica Braille per vedere la notazione supportata.";
            dynamicError = Regex.Match(message, @"^Complete the tuplet with (\d+) notes or rests\.$");
            if (dynamicError.Success)
                return "Completa il gruppo irregolare con " + dynamicError.Groups[1].Value + " note o pause.";
            dynamicError = Regex.Match(message, @"^The last section does not reach the end of measure (\d+)\.$");
            if (dynamicError.Success)
                return "L'ultima sezione non arriva alla fine della battuta " + dynamicError.Groups[1].Value + ".";
            try { return AppLocale.BrailleCourseText(message); }
            catch (System.IO.InvalidDataException)
            {
                return "La sequenza Braille non è valida. Controlla i segni, le battute e le ottave, poi riprova.";
            }
        }

        internal static string LessonFeedback(int index, string text)
        {
            var given = Practice(text);
            var expected = Practice(Answers[index]);
            bool italian = AppLocale.Language == "it-IT";
            Func<ComposerEvent, string> notes = entry => String.Join(",", entry.Pitches.Select(pitch => pitch.Name + ":" + pitch.TieNext + ":" + pitch.Finger).OrderBy(value => value));
            for (int i = 0; i < Math.Min(given.Events.Count, expected.Events.Count); i++)
            {
                var actual = given.Events[i];
                var target = expected.Events[i];
                if (actual.Staff != target.Staff || actual.Voice != target.Voice || actual.Measure != target.Measure ||
                    actual.Beat != target.Beat || actual.Duration != target.Duration || actual.TupletActual != target.TupletActual ||
                    actual.TupletNormal != target.TupletNormal || actual.Dynamic != target.Dynamic || actual.Articulation != target.Articulation ||
                    actual.Rest != target.Rest || actual.Fermata != target.Fermata || actual.Arpeggio != target.Arpeggio || notes(actual) != notes(target))
                    return italian
                        ? "Controlla questa posizione. Atteso: " + ScoreComposer.Describe(expected, target) +
                            ". Hai inserito: " + ScoreComposer.Describe(given, actual) + "."
                        : "Check this position. Expected " + ScoreComposer.Describe(expected, target) +
                            ". Your entry has " + ScoreComposer.Describe(given, actual) + ".";
            }
            if (given.Events.Count < expected.Events.Count)
                return italian ? "Manca l'evento successivo. Atteso: " +
                    ScoreComposer.Describe(expected, expected.Events[given.Events.Count]) + "." :
                    "The next event is missing. Expected " + ScoreComposer.Describe(expected, expected.Events[given.Events.Count]) + ".";
            if (given.Events.Count > expected.Events.Count)
                return italian ? "C'è un evento in più: " +
                    ScoreComposer.Describe(given, given.Events[expected.Events.Count]) + "." :
                    "There is an extra event. " + ScoreComposer.Describe(given, given.Events[expected.Events.Count]) + ".";
            var actualSpans = given.Spans.Select(span => ComposerExpression.Describe(given, span));
            var expectedSpans = expected.Spans.Select(span => ComposerExpression.Describe(expected, span));
            if (!actualSpans.SequenceEqual(expectedSpans))
                return italian
                    ? "Controlla i segni di espressione. " + (expected.Spans.Count == 0
                        ? "Questo esercizio non ha intervalli di espressione."
                        : String.Join(". ", expectedSpans) + ".")
                    : "Check the expression markings. " + (expected.Spans.Count == 0
                        ? "This exercise has no expression ranges."
                        : String.Join(". ", expectedSpans) + ".");
            return null;
        }
    }
}
