using System;

namespace AccessibleGuitarTabReader
{
    // Converts lv-chordia labels such as "F:maj" or "Bb:maj/5" into the
    // localized chord names read aloud and shown by the app, matching Studio
    // Player: Italian "Fa maggiore", "Si bemolle maggiore con il basso in Fa",
    // or English "F major", "B flat major with F in the bass".
    public static class AudioChordNames
    {
        private static readonly string[] SolfegeSharp =
            { "Do", "Do diesis", "Re", "Re diesis", "Mi", "Fa", "Fa diesis", "Sol", "Sol diesis", "La", "La diesis", "Si" };
        private static readonly string[] SolfegeFlat =
            { "Do", "Re bemolle", "Re", "Mi bemolle", "Mi", "Fa", "Sol bemolle", "Sol", "La bemolle", "La", "Si bemolle", "Si" };
        private static readonly string[] LetterSharp =
            { "C", "C sharp", "D", "D sharp", "E", "F", "F sharp", "G", "G sharp", "A", "A sharp", "B" };
        private static readonly string[] LetterFlat =
            { "C", "D flat", "D", "E flat", "E", "F", "G flat", "G", "A flat", "A", "B flat", "B" };

        public static string Display(string label)
        {
            if (String.IsNullOrWhiteSpace(label)) return label ?? String.Empty;
            string value = label.Trim();
            bool italian = AppLocale.Language == "it-IT";
            if (value == "N" || value == "X")
                return italian ? "Nessun accordo" : "No chord";
            int colon = value.IndexOf(':');
            if (colon < 0) return value;
            string rootToken = value.Substring(0, colon);
            string suffix = value.Substring(colon + 1);
            string bassToken = null;
            int slash = suffix.IndexOf('/');
            if (slash >= 0)
            {
                bassToken = suffix.Substring(slash + 1);
                suffix = suffix.Substring(0, slash);
            }
            string quality = QualityName(suffix, italian);
            if (quality == null) return value;
            int rootPitch = RootPitch(rootToken);
            bool preferFlat = rootToken.IndexOf('b') >= 0;
            bool solfege = AppLocale.UseSolfege;
            string name = NoteName(rootPitch, preferFlat, solfege) + " " + quality;
            if (bassToken != null)
            {
                int offset = DegreeOffset(bassToken);
                int bassPitch = ((rootPitch + offset) % 12 + 12) % 12;
                bool bassFlat = bassToken.IndexOf('b') >= 0 || (preferFlat && bassToken.IndexOf('#') < 0);
                string bassName = NoteName(bassPitch, bassFlat, solfege);
                name += italian ? " con il basso in " + bassName : " with " + bassName + " in the bass";
            }
            return name;
        }

        private static string QualityName(string suffix, bool italian)
        {
            switch (suffix)
            {
                case "": return italian ? "nota singola" : "single note";
                case "5": return italian ? "quinta (bicordo)" : "power chord";
                case "maj": return italian ? "maggiore" : "major";
                case "min": return italian ? "minore" : "minor";
                case "dim": return italian ? "diminuito" : "diminished";
                case "aug": return italian ? "eccedente" : "augmented";
                case "sus4": return "sus4";
                case "sus2": return "sus2";
                case "6":
                case "maj6": return italian ? "sesta" : "sixth";
                case "min6": return italian ? "minore sesta" : "minor sixth";
                case "7": return italian ? "settima" : "seventh";
                case "maj7": return italian ? "settima maggiore" : "major seventh";
                case "min7": return italian ? "minore settima" : "minor seventh";
                case "minmaj7": return italian ? "minore settima maggiore" : "minor major seventh";
                case "dim7": return italian ? "settima diminuita" : "diminished seventh";
                case "hdim7": return italian ? "semidiminuito" : "half-diminished";
                case "9": return italian ? "nona" : "ninth";
                case "maj9": return italian ? "nona maggiore" : "major ninth";
                case "min9": return italian ? "minore nona" : "minor ninth";
                case "11": return italian ? "undicesima" : "eleventh";
                case "min11": return italian ? "minore undicesima" : "minor eleventh";
                case "13": return italian ? "tredicesima" : "thirteenth";
                case "maj13": return italian ? "tredicesima maggiore" : "major thirteenth";
                case "min13": return italian ? "minore tredicesima" : "minor thirteenth";
                case "sus4(b7)": return italian ? "settima sus4" : "seventh sus4";
                default: return null;
            }
        }

        private static string NoteName(int pitchClass, bool flat, bool solfege)
        {
            int pc = ((pitchClass % 12) + 12) % 12;
            if (solfege) return (flat ? SolfegeFlat : SolfegeSharp)[pc];
            return (flat ? LetterFlat : LetterSharp)[pc];
        }

        private static int RootPitch(string token)
        {
            int result = "C*D*EF*G*A*B".IndexOf(token[0]);
            if (result < 0) result = 0;
            for (int i = 1; i < token.Length; i++)
            {
                if (token[i] == 'b') result--;
                else if (token[i] == '#') result++;
            }
            return ((result % 12) + 12) % 12;
        }

        private static int DegreeOffset(string token)
        {
            int last = token.Length - 1;
            int result = "1*2*34*5*6*78*9".IndexOf(last >= 0 ? token[last] : '1');
            if (result < 0) result = 0;
            for (int i = 0; i < token.Length - 1; i++)
            {
                if (token[i] == 'b') result--;
                else if (token[i] == '#') result++;
            }
            return result;
        }
    }
}
