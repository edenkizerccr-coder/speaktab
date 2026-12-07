using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AccessibleGuitarTabReader
{
    public static class MusicReadingHelp
    {
        private static readonly string[] Names = { "C", "C sharp", "D", "E flat", "E", "F", "F sharp", "G", "A flat", "A", "B flat", "B" };
        private static readonly string[] MajorKeys = {
            "C flat", "G flat", "D flat", "A flat", "E flat", "B flat", "F", "C", "G", "D", "A", "E", "B", "F sharp", "C sharp"
        };
        private static readonly string[] MinorKeys = {
            "A flat", "E flat", "B flat", "F", "C", "G", "D", "A", "E", "B", "F sharp", "C sharp", "G sharp", "D sharp", "A sharp"
        };

        internal static string MajorOrMinorKey(int fifths, bool minor)
        {
            return (minor ? MinorKeys : MajorKeys)[fifths + 7] + (minor ? " minor" : " major");
        }

        public static string Note(int midi) { return Names[((midi % 12) + 12) % 12] + (midi / 12 - 1); }
        public static string Notes(int[] frets, int[] tuning)
        {
            if (frets == null || tuning == null || frets.Length != 6 || tuning.Length != 6) return "";
            var notes = new List<string>();
            for (int i = 0; i < 6; i++) if (frets[i] >= 0) notes.Add("string " + (i + 1) + ", " + Note(tuning[i] + frets[i]) + ", " + (frets[i] == 0 ? "open" : "fret " + frets[i]));
            return String.Join("; ", notes.ToArray());
        }
        public static string Infer(IEnumerable<int[]> positions, int[] tuning)
        {
            if (tuning == null || tuning.Length != 6) return "";
            var pitches = new HashSet<int>();
            foreach (int[] frets in positions) for (int i = 0; i < Math.Min(6, frets.Length); i++) if (frets[i] >= 0) pitches.Add((tuning[i] + frets[i]) % 12);
            return InferPitchClasses(pitches);
        }

        // A picking tab can repeat a chord's notes while adding a few passing
        // notes. Use the repeated pitch classes only when one chord dominates;
        // this never changes the source tab or the stricter score inference.
        public static string InferTabChord(IEnumerable<int[]> positions, int[] tuning)
        {
            if (positions == null || tuning == null || tuning.Length != 6) return "";
            int[] counts = new int[12];
            int groups = 0, total = 0;
            foreach (int[] frets in positions)
            {
                if (frets == null) continue;
                bool sounded = false;
                for (int i = 0; i < Math.Min(6, frets.Length); i++)
                    if (frets[i] >= 0)
                    {
                        int pitch = ((tuning[i] + frets[i]) % 12 + 12) % 12;
                        counts[pitch]++;
                        total++;
                        sounded = true;
                    }
                if (sounded) groups++;
            }
            var pitches = new HashSet<int>();
            for (int i = 0; i < 12; i++) if (counts[i] > 0) pitches.Add(i);
            string exact = InferPitchClasses(pitches);
            if (exact.Length > 0) return exact;
            if (groups < 8 || pitches.Count < 3 || pitches.Count > 7) return "";

            int[][] types = { new[] {0,4,7}, new[] {0,3,7}, new[] {0,4,7,10},
                new[] {0,4,7,11}, new[] {0,3,7,10}, new[] {0,2,7},
                new[] {0,5,7}, new[] {0,3,6}, new[] {0,4,5,7} };
            string[] suffixes = { "", "m", "7", "maj7", "m7", "sus2", "sus4", "dim", "add4" };
            string[] symbols = { "C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B" };
            string best = "";
            double bestScore = -1, secondScore = -1;
            for (int root = 0; root < 12; root++)
                for (int type = 0; type < types.Length; type++)
                {
                    int matched = 0;
                    bool complete = true;
                    foreach (int interval in types[type])
                    {
                        int count = counts[(root + interval) % 12];
                        if (count < (types[type].Length == 4 ? 2 : 1)) complete = false;
                        matched += count;
                    }
                    if (!complete) continue;
                    double coverage = (double)matched / total;
                    if (coverage < (types[type].Length == 4 ? 0.88 : 0.82)) continue;
                    // A passing tone can complete a related seventh chord.
                    // Prefer the repeatedly heard triad when its root is much
                    // stronger than the apparent seventh chord's root.
                    double score = coverage - (types[type].Length == 4 ? 0.10 : 0)
                        + 0.05 * counts[root] / total;
                    if (score > bestScore)
                    {
                        secondScore = bestScore;
                        bestScore = score;
                        best = symbols[root] + suffixes[type];
                    }
                    else if (score > secondScore) secondScore = score;
                }
            return bestScore - secondScore >= 0.03 ? best : "";
        }

        // Return a score chord candidate only when the played pitch classes
        // identify one exact chord spelling. A pair of notes or a mixed bar
        // cannot establish harmony and must remain unnamed.
        public static string InferUniqueScoreChord(IEnumerable<int> midiNotes)
        {
            if (midiNotes == null) return "";
            var pitches = new HashSet<int>();
            foreach (int midi in midiNotes)
                if (midi >= 0) pitches.Add(((midi % 12) + 12) % 12);
            string candidate = InferPitchClasses(pitches);
            return candidate.IndexOf(" or ", StringComparison.Ordinal) >= 0 ? "" : candidate;
        }

        private static string InferPitchClasses(HashSet<int> pitches)
        {
            if (pitches.Count < 3 || pitches.Count > 4) return "";
            int[][] types = { new[] {0,4,7}, new[] {0,3,7}, new[] {0,4,7,10}, new[] {0,4,7,11}, new[] {0,3,7,10}, new[] {0,2,7}, new[] {0,5,7}, new[] {0,3,6} };
            string[] suffixes = { "", "m", "7", "maj7", "m7", "sus2", "sus4", "dim" };
            string[] symbols = { "C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B" };
            var matches = new List<string>();
            for (int root = 0; root < 12; root++) for (int t = 0; t < types.Length; t++) if (pitches.SetEquals(types[t].Select(p => (root + p) % 12))) matches.Add(symbols[root] + suffixes[t]);
            return matches.Count == 0 ? "" : String.Join(" or ", matches.ToArray());
        }
        public static string EasierShape(string chord, int[] tuning)
        {
            if (tuning == null || !tuning.SequenceEqual(new[] {64,59,55,50,45,40})) return "";
            switch ((chord ?? "").Trim())
            {
                case "F": return "Suggested F without a barre: string 4 fret 3 (ring), string 3 fret 2 (middle), string 2 fret 1 (index). Play only strings 4, 3 and 2. This is a smaller F voicing.";
                case "F#": case "Gb": return "Suggested F sharp without a barre: string 4 fret 4 (ring), string 3 fret 3 (middle), string 2 fret 2 (index). Play only strings 4, 3 and 2; a smaller voicing.";
                case "Bm": return "Suggested B minor without a barre: string 4 fret 4 (little), string 3 fret 4 (ring), string 2 fret 3 (middle), string 1 fret 2 (index). Avoid strings 5 and 6; a smaller voicing.";
                case "Cm": return "Suggested C minor without a barre: string 4 fret 5 (little), string 3 fret 5 (ring), string 2 fret 4 (middle), string 1 fret 3 (index). Avoid strings 5 and 6; a smaller voicing.";
                case "Bb": case "A#": return "Suggested B flat without a full barre: string 4 fret 3 (index), string 3 fret 3 (middle), string 2 fret 3 (ring). Play only those three strings; a smaller voicing.";
                case "B": return "Suggested B without a full barre: string 4 fret 4 (index), string 3 fret 4 (middle), string 2 fret 4 (ring). Play only those three strings; a smaller voicing.";
                default: return "";
            }
        }
        public static string EasierShapeChinese(string chord, int[] tuning)
        {
            if (tuning == null || !tuning.SequenceEqual(new[] { 64, 59, 55, 50, 45, 40 })) return "";
            string symbol = (chord ?? "").Trim();
            switch (symbol)
            {
                case "F":
                    return "建议的 F 指法（无横按）：4弦3品（无名指），3弦2品（中指），2弦1品（食指）。只弹4、3、2弦。这是较小的 F 把位。";
                case "F#": case "Gb":
                    return "建议的 " + symbol + " 指法（无横按）：4弦4品（无名指），3弦3品（中指），2弦2品（食指）。只弹4、3、2弦；较小的把位。";
                case "Bm":
                    return "建议的 Bm 指法（无横按）：4弦4品（小指），3弦4品（无名指），2弦3品（中指），1弦2品（食指）。避开5、6弦；较小的把位。";
                case "Cm":
                    return "建议的 Cm 指法（无横按）：4弦5品（小指），3弦5品（无名指），2弦4品（中指），1弦3品（食指）。避开5、6弦；较小的把位。";
                case "Bb": case "A#":
                    return "建议的 " + symbol + " 指法（无完整横按）：4弦3品（食指），3弦3品（中指），2弦3品（无名指）。只弹这三根弦；较小的把位。";
                case "B":
                    return "建议的 B 指法（无完整横按）：4弦4品（食指），3弦4品（中指），2弦4品（无名指）。只弹这三根弦；较小的把位。";
                default: return "";
            }
        }
        public static string EasierShapeItalian(string chord, int[] tuning)
        {
            if (tuning == null || !tuning.SequenceEqual(new[] { 64, 59, 55, 50, 45, 40 })) return "";
            string symbol = (chord ?? "").Trim();
            switch (symbol)
            {
                case "F":
                    return "Diteggiatura suggerita per F senza barré: corda 4, tasto 3 (anulare); corda 3, tasto 2 (medio); corda 2, tasto 1 (indice). Suona solo le corde 4, 3 e 2. È una disposizione ridotta delle note di F.";
                case "F#": case "Gb":
                    return "Diteggiatura suggerita per " + symbol + " senza barré: corda 4, tasto 4 (anulare); corda 3, tasto 3 (medio); corda 2, tasto 2 (indice). Suona solo le corde 4, 3 e 2: è una disposizione ridotta delle note dell'accordo.";
                case "Bm":
                    return "Diteggiatura suggerita per Bm senza barré: corda 4, tasto 4 (mignolo); corda 3, tasto 4 (anulare); corda 2, tasto 3 (medio); corda 1, tasto 2 (indice). Evita le corde 5 e 6: è una disposizione ridotta delle note dell'accordo.";
                case "Cm":
                    return "Diteggiatura suggerita per Cm senza barré: corda 4, tasto 5 (mignolo); corda 3, tasto 5 (anulare); corda 2, tasto 4 (medio); corda 1, tasto 3 (indice). Evita le corde 5 e 6: è una disposizione ridotta delle note dell'accordo.";
                case "Bb": case "A#":
                    return "Diteggiatura suggerita per " + symbol + " senza barré completo: corda 4, tasto 3 (indice); corda 3, tasto 3 (medio); corda 2, tasto 3 (anulare). Suona solo queste tre corde: è una disposizione ridotta delle note dell'accordo.";
                case "B":
                    return "Diteggiatura suggerita per B senza barré completo: corda 4, tasto 4 (indice); corda 3, tasto 4 (medio); corda 2, tasto 4 (anulare). Suona solo queste tre corde: è una disposizione ridotta delle note dell'accordo.";
                default: return "";
            }
        }
    }
}
