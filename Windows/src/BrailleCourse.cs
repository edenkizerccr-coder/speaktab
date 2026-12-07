using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessibleGuitarTabReader
{
    internal sealed class BrailleTeachingSign
    {
        internal readonly string Name, Dots, Meaning;
        internal BrailleTeachingSign(string name, string dots, string meaning)
        {
            Name = name;
            Dots = dots;
            Meaning = meaning;
        }
        public override string ToString() { return Name; }
    }

    internal sealed class BrailleCourseLesson
    {
        internal readonly int Exercise;
        internal readonly string Explanation, Example, ExampleDots;
        internal readonly BrailleTeachingSign[] Signs;

        internal BrailleCourseLesson(int exercise, string explanation, string example, string exampleDots,
            params BrailleTeachingSign[] signs)
        {
            Exercise = exercise;
            Explanation = explanation;
            Example = example;
            ExampleDots = exampleDots;
            Signs = signs;
        }
    }

    internal static class BrailleCourse
    {
        private static BrailleTeachingSign Sign(string name, string dots, string meaning)
        {
            return new BrailleTeachingSign(name, dots, meaning);
        }

        private static readonly BrailleTeachingSign Octave4 = Sign("Octave 4", "5", "Place this before the first note to put it in the octave that starts at middle C.");
        private static readonly BrailleTeachingSign Octave3 = Sign("Octave 3", "456", "Place this before the first bass note. This octave starts at the C below middle C.");
        private static readonly BrailleTeachingSign RightHand = Sign("Right-hand line", "46 345", "These two cells identify the right-hand line. The note that follows still needs its own octave sign.");
        private static readonly BrailleTeachingSign LeftHand = Sign("Left-hand line", "456 345", "These two cells identify the left-hand line. Start it on a new line, then give the first note an octave.");
        private static readonly BrailleTeachingSign Third = Sign("Third", "346", "Read this after the anchor note. Count three letter names including the anchor. In the right hand count down; in the left hand count up.");
        private static readonly BrailleTeachingSign Fifth = Sign("Fifth", "35", "Read this after the anchor note. Count five letter names including the anchor. In the left hand, a fifth above C gives G.");
        private static readonly BrailleTeachingSign WholeC = Sign("Whole C", "13456", "Hold C for four quarter-note beats in these examples. The same dots can represent a sixteenth in the shorter-value group.");
        private static readonly BrailleTeachingSign Long = Sign("Longer values", "45 126 2", "Read the following cells as their longer rhythmic values. For example, C with dots 13456 is a whole note.");
        private static readonly BrailleTeachingSign Short = Sign("Shorter values", "6 126 2", "Read the following cells as their shorter values. For example, C with dots 13456 is a sixteenth.");
        private static readonly BrailleTeachingSign Dot = Sign("Rhythm dot", "3", "After a note or rest, add half its original length. A dotted quarter lasts one and a half beats.");
        private static readonly BrailleTeachingSign Tie = Sign("Note tie", "4 14", "Put these cells after the first note to hold through the next note of the same pitch.");
        private static readonly BrailleTeachingSign HalfRest = Sign("Half rest", "136", "Be silent for two quarter-note beats.");
        private static readonly BrailleTeachingSign QuarterRest = Sign("Quarter rest", "1236", "Be silent for one quarter-note beat.");
        private static readonly BrailleTeachingSign EighthRest = Sign("Eighth rest", "1346", "Be silent for half a quarter-note beat.");
        private static readonly BrailleTeachingSign Piano = Sign("Piano, soft", "345 1234", "Play softly from this point. Give the next note an octave sign.");
        private static readonly BrailleTeachingSign Forte = Sign("Forte, loud", "345 124", "Play loudly from this point. Give the next note an octave sign.");
        private static readonly BrailleTeachingSign PedalDown = Sign("Sustain pedal down", "126 14", "Place before the note at which the pedal goes down.");
        private static readonly BrailleTeachingSign PedalUp = Sign("Sustain pedal up", "16 14", "Place after the note at whose attack the pedal is released.");
        private static readonly BrailleTeachingSign Separator = Sign("Dot 3 after a sign", "3", "A dot here separates the preceding sign from a cell starting with a left-column dot. It belongs to the sign boundary. A dot following a note or rest can instead extend its duration.");

        private static BrailleTeachingSign Note(string letter, string duration, string dots, string beats)
        {
            return Sign(letter + " " + duration, dots, "Play " + letter + " for " + beats + ".");
        }

        private static readonly BrailleTeachingSign[] Quarters = {
            Note("C", "quarter", "1456", "one beat"), Note("D", "quarter", "156", "one beat"),
            Note("E", "quarter", "1246", "one beat"), Note("F", "quarter", "12456", "one beat"),
            Note("G", "quarter", "1256", "one beat"), Note("A", "quarter", "246", "one beat"),
            Note("B", "quarter", "2456", "one beat")
        };

        internal static readonly BrailleCourseLesson[] LessonsEn = {
            new BrailleCourseLesson(20,
                "Start with three music signs: octave 4 is dot 5, C quarter is dots 1456, and quarter rest is dots 1236. In numbered entry, put a space between cells. This lesson uses one 4/4 measure, with each note or rest taking one quarter-note beat. Read the worked example, then enter the different order requested below.",
                "5 1456 1456 1236 1456 reads C4 quarter, C4 quarter, quarter rest, C4 quarter. The octave sign takes no musical time. Use the same three signs in a different order for the exercise.",
                "5 1456 1456 1236 1456", Octave4, Quarters[0], QuarterRest),
            new BrailleCourseLesson(0,
                "A note cell gives the letter and duration together. These quarter notes all include dot 6. Octave 4 starts at middle C. Use a blank between bars in Braille, or a slash in numbered-dot entry.",
                "This example reads C4, E4, G4 and E4 as quarter notes in one measure.",
                "5 1456 1246 1256 1246", new[] { Octave4 }.Concat(Quarters).ToArray()),
            new BrailleCourseLesson(21,
                "Adding dot 3 to a basic eighth-note shape makes a half note. A separate dot 3 after the note is a rhythm dot. This example stays on a single staff.",
                "Count C for two beats, silence for one beat, and D for one beat.",
                "5 1345 1236 156", Octave4, Note("C", "half", "1345", "two beats"),
                Quarters[0], Quarters[1], QuarterRest, HalfRest),
            new BrailleCourseLesson(3,
                "If the next note lies a second or third away, its letter tells you the new octave. For a fourth or fifth, mark a change of octave. A sixth or larger interval needs an octave sign.",
                "The example rises from B4 to C5. The first sign selects octave 4; the second note crosses middle-register B without a new octave sign.",
                "45 126 2 5 2456 1456", Long, Octave4,
                Sign("Octave 5", "46", "Put it before a note when octave 5 must be stated. Here the rise from B to C already identifies it.")),
            new BrailleCourseLesson(4,
                "An accidental goes before the note. If the note also needs an octave, the octave mark sits between the accidental and the note.",
                "Read E-flat. The flat comes first, then octave 4 and the E quarter cell.",
                "45 126 2 126 5 1246",
                Sign("Sharp", "146", "Raises a note by a semitone."), Sign("Flat", "126", "Lowers a note by a semitone."),
                Sign("Natural", "16", "Restores the note to its unaltered form."), Octave4, Quarters[3]),
            new BrailleCourseLesson(5,
                "A note cell can have two rhythmic values. A complete measure can make the value clear. A short fragment can use a value sign to tell the reader.",
                "G with dots 12356 is a whole note after the longer sign or a sixteenth after the shorter sign. This example explicitly makes it a sixteenth.",
                "6 126 2 5 12356", Long, Short, Octave4,
                Sign("C whole or sixteenth", "13456", "Use the meter or value sign to choose four quarter beats or one quarter of a beat."),
                Sign("D whole or sixteenth", "1356", "The D has the same choice of lengths as C, with a different pitch cell.")),
            new BrailleCourseLesson(6,
                "A tie sustains the pitch through the second note. Keep counting the measure boundary. For a tie over the barline, the repeated pitch is known from the first note.",
                "This example holds G4 through two whole notes. Read the two tie cells before the measure boundary.",
                "5 12356 4 14 / 12356", WholeC, Tie,
                Note("G", "whole", "12356", "four beats in this measure")),
            new BrailleCourseLesson(8,
                "The extreme ends of the piano have doubled octave signs. Each repeated dot is a separate cell. Use the longer-value sign to establish these quarter notes.",
                "This example moves from the lowest A on the piano to the highest C.",
                "45 126 2 4 4 246 6 6 1456", Long, Quarters[5], Quarters[0], HalfRest,
                Sign("Octave 0", "4 4", "Two separate dot 4 cells mark the small octave at the bottom of the piano."),
                Sign("Octave 8", "6 6", "Two separate dot 6 cells mark the top C on the piano.")),
            new BrailleCourseLesson(7,
                "A chord starts with one pitch cell. A following interval adds another pitch with the anchor's duration. For a right-hand chord, start at the highest pitch and read downward.",
                "Read G4 plus E4. G is the anchor. Count G, F, E for the descending third.",
                "45 126 2 5 1256 346", Long, Octave4, Third),
            new BrailleCourseLesson(22,
                "Practise the low notes on their own before adding the other hand. In this exercise the bare single line gives a bass melody. In a two-hand arrangement the left-hand line begins with its hand sign.",
                "In this one-line example, hold G3 for four beats. Read octave 3 before G.",
                "456 12356", LeftHand, Octave3, WholeC,
                Note("G", "whole", "12356", "four beats in this measure"), Note("E", "whole", "12346", "four beats in this measure")),
            new BrailleCourseLesson(1,
                "Use the right-hand sign on line one and the left-hand sign on line two. Practise each line alone and count the same four beats in both lines. In the left-hand chords, count intervals upward.",
                "This example pairs a sustained G4 with C3 and G3. The fifth above C makes G in the left hand.",
                "46 345 5 12356\n456 345 456 13456 35", RightHand, LeftHand, Octave4, Octave3, WholeC, Fifth, Third),
            new BrailleCourseLesson(2,
                "A separate rhythm dot extends the preceding note. Eighth notes take half a beat each. Practise counting both hands so that a rest in one hand can happen while the other sounds.",
                "The upper line holds C for one and a half beats, rests for half a beat, then holds C for two beats. The bass sounds for all four beats.",
                "46 345 5 1456 3 1346 1345\n456 345 456 13456 35", Dot, EighthRest, QuarterRest,
                Note("D", "half", "135", "two beats"), Note("E", "eighth", "124", "half a beat"), Note("F", "eighth", "1245", "half a beat")),
            new BrailleCourseLesson(9,
                "A tie can hold one chord tone while the other is played again. Put the note tie after the tone that continues. A chord tie is a different sign.",
                "Play G and E together twice, holding only E. The tie immediately follows the descending third in the first chord.",
                "5 1256 346 4 14 1256 346 136", Third, Tie, HalfRest,
                Sign("Chord tie", "46 14", "After the chord, tie all of its pitches into the next matching chord.")),
            new BrailleCourseLesson(14,
                "A triplet fits three equal notes in the time of two of that size. Three eighth-note triplets fit one quarter-note beat. Put the triplet prefix before the group.",
                "Count the G, E and C group evenly during beat one. The three quarter notes that follow start on beats two, three and four.",
                "46 345 3 23 5 125 124 145 1456 156 1246\n456 345 456 13456 35",
                Sign("Triplet", "23", "This sign before the first note makes the next three eighths occupy one beat."), Separator,
                Note("C", "eighth", "145", "half a beat"),
                Note("D", "eighth", "15", "half a beat"),
                Note("E", "eighth", "124", "half a beat")),
            new BrailleCourseLesson(11,
                "A dynamic sets the loudness from that point. Piano means soft; forte means loud. Start the next note with an octave sign.",
                "The example starts with a soft G and repeats G loudly on beat three.",
                "345 1234 5 1256 1256 345 124 5 1256 1256", Piano, Forte, Octave4),
            new BrailleCourseLesson(12,
                "Pedal marks follow the musical timing across both hands. Use pedal down before the attack and pedal up after the attack cell where the release belongs.",
                "The bass C lasts two beats under pedal. Release at the attack of G. The right hand has four quarter notes.",
                "46 345 5 1456 156 1246 12456\n456 345 3 126 14 456 1345 1256 16 14 1246", PedalDown, PedalUp, Separator, Dot,
                Note("G", "eighth", "125", "half a beat"),
                Note("E", "half", "1234", "two beats")),
            new BrailleCourseLesson(10,
                "A full in-accord divides one staff's measure into two voices. Finish the first voice's rhythm, insert the divider, and count the second voice again from beat one. Octave 2 is dots 45 before the first low C.",
                "The right hand plays four G quarters while a lower C holds for the whole measure. The separate bass staff still begins at beat one.",
                "46 345 5 1256 1256 1256 1256 126 345 456 13456\n456 345 456 13456 35",
                Sign("Full-measure in-accord", "126 345", "Start a second voice at the beginning of the same measure and staff."),
                Sign("Octave 2", "45", "Put this before the first note in octave 2, including C2 in the bass line.")),
            new BrailleCourseLesson(15,
                "A partial in-accord starts an independent voice during a measure. The measure division marks where the shared opening ends. The partial in-accord divides the voices that begin at that point.",
                "Two C quarters are shared. Beginning on beat three, the top voice plays two D quarters while G holds for two beats.",
                "46 345 45 126 2 5 1456 1456 46 13 5 156 156 5 2 456 1235\n456 345 456 13456 35",
                Sign("Measure division", "46 13", "Mark the point before the independent voices begin."),
                Sign("Partial in-accord", "5 2", "Return to the start of the divided section to read its other voice."), Long,
                Note("G", "half", "1235", "two beats")),
            new BrailleCourseLesson(16,
                "A bracket slur connects a phrase across several notes, including across a measure boundary. Place its opening before the first note and its close after the final note in the phrase.",
                "Connect the first three notes, C, D and E. The final F follows after the closing sign.",
                "56 12 5 1456 156 1246 45 23 12456",
                Sign("Open bracket slur", "56 12", "Begin the connected phrase at the next note."),
                Sign("Close bracket slur", "45 23", "End the phrase after the preceding note.")),
            new BrailleCourseLesson(17,
                "Articulation signs come before the notes they affect. They shape attacks or release while you keep counting the written rhythm.",
                "Read four C quarters. Play the first short, accent the second, hold the third to its full length, and make the fourth especially short.",
                "236 5 1456 46 236 1456 456 236 1456 6 236 1456",
                Sign("Staccato", "236", "Play the note short."), Sign("Accent", "46 236", "Emphasize the attack."),
                Sign("Tenuto", "456 236", "Give the note its full length."), Sign("Staccatissimo", "6 236", "Play even shorter than ordinary staccato."), Piano, Separator),
            new BrailleCourseLesson(18,
                "Fingering follows the note or interval it belongs to. Give the anchor's finger before its interval, then give the added pitch's finger after the interval.",
                "In this example, finger 5 plays G and finger 1 plays the third below, E. The last cells fill the bar with rests.",
                "5 1256 13 346 1 136 1236",
                Sign("Piano finger 5", "13", "Use the little finger for the preceding pitch."),
                Sign("Piano finger 1", "1", "Use the thumb for the preceding pitch."), Third, HalfRest, QuarterRest),
            new BrailleCourseLesson(19,
                "Hairpins mark gradual loudness changes. Enter the opening before the first affected note and the closing after the last. An opening is followed by a new octave sign for the next note.",
                "The four C quarters grow through beat two and soften through beat four. Follow the four hairpin signs in the cells.",
                "345 14 5 1456 1456 345 25 345 145 5 1456 1456 345 256",
                Sign("Begin crescendo", "345 14", "Start getting louder."), Sign("End crescendo", "345 25", "Finish the increase after this note."),
                Sign("Begin diminuendo", "345 145", "Start getting softer."), Sign("End diminuendo", "345 256", "Finish the decrease after this note."), Separator),
            new BrailleCourseLesson(13,
                "This four-bar piece combines both hands, a change of dynamics, a held chord, pedal and an independent inner voice. Learn each hand first. Count each measure aloud and line up the hands at beat one.",
                "This one-bar review keeps a whole bass chord below the upper notes. Repeat the E and C chord under a chord tie, then play G and rest.",
                "46 345 5 1246 346 46 14 1246 346 1256 1236\n456 345 456 13456 35",
                Sign("Chord tie", "46 14", "Tie all tones of the chord through the next chord."), RightHand, LeftHand, Piano, Forte, PedalDown, PedalUp,
                Sign("Full-measure in-accord", "126 345", "Begin the lower voice on the same staff at beat one."), Dot, EighthRest, QuarterRest)
        };
        internal static BrailleCourseLesson[] Lessons{get{return Loc.IsChinese?LessonsZh:LessonsEn;}}
        static BrailleCourseLesson[] lessonsZh;
        private static BrailleCourseLesson[] LessonsZh{get{if(lessonsZh==null)LoadZh();return lessonsZh;}}
        static void LoadZh()
        {
            var zh=new BrailleCourseLesson[LessonsEn.Length];
            string text=SpeakTabAppGuide.EmbeddedResourceText("SpeakTabHelp.braille_course_zh-CN");
            var parsed=new List<BrailleCourseLesson>();
            if(text!=null)ParseZhCourse(text,parsed);
            for(int i=0;i<LessonsEn.Length;i++)
            {
                if(i<parsed.Count&&parsed[i]!=null&&parsed[i].Exercise==LessonsEn[i].Exercise&&parsed[i].Signs.Length==LessonsEn[i].Signs.Length)
                {
                    bool dotsOk=true;
                    for(int j=0;j<LessonsEn[i].Signs.Length;j++)if(parsed[i].Signs[j].Dots!=LessonsEn[i].Signs[j].Dots){dotsOk=false;break;}
                    zh[i]=dotsOk?parsed[i]:LessonsEn[i];
                }
                else zh[i]=LessonsEn[i];
            }
            lessonsZh=zh;
        }
        static void ParseZhCourse(string text,List<BrailleCourseLesson> lessons)
        {
            int exercise=-1;string explanation=null,example=null,exampleDots=null;var signs=new List<BrailleTeachingSign>();int section=0;
            foreach(string raw in text.Replace("\r","").Split('\n'))
            {
                if(raw.StartsWith("@@LESSON ",StringComparison.Ordinal))
                {
                    if(exercise>=0)lessons.Add(new BrailleCourseLesson(exercise,explanation??"",example??"",exampleDots??"",signs.ToArray()));
                    int.TryParse(raw.Substring(9),out exercise);explanation=example=exampleDots=null;signs=new List<BrailleTeachingSign>();section=0;continue;
                }
                if(raw=="@@EXPLANATION"){section=1;continue;}
                if(raw=="@@EXAMPLE"){section=2;continue;}
                if(raw=="@@DOTS"){section=3;continue;}
                if(raw=="@@SIGNS"){section=4;continue;}
                if(section==1)explanation=explanation==null?raw:explanation+"\n"+raw;
                else if(section==2)example=example==null?raw:example+"\n"+raw;
                else if(section==3)exampleDots=exampleDots==null?raw:exampleDots+"\n"+raw;
                else if(section==4){var parts=raw.Split('|');if(parts.Length==3)signs.Add(new BrailleTeachingSign(parts[0],parts[1],parts[2]));}
            }
            if(exercise>=0)lessons.Add(new BrailleCourseLesson(exercise,explanation??"",example??"",exampleDots??"",signs.ToArray()));
        }
    }
}

