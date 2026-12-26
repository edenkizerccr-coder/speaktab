using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    // Port of lv-chordia's submission chord dictionary parser and XHMM Viterbi
    // decoder. It converts the six ensemble probability heads into chord
    // segments using the same labels and transition penalties as Studio Player.
    internal static class AudioChordDecoder
    {
        private static readonly string[] AbsoluteScale = { "C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B" };
        private static readonly int[] HeadDimensions = { 73, 13, 4, 4, 3, 3 };
        private const float DifferentChordPenalty = 30.0f;
        private static readonly object DictionaryLock = new object();
        private static List<ChordState> states;

        private sealed class ChordState
        {
            public int Triad;
            public int Bass;
            public int Seventh;
            public int Ninth;
            public int Eleventh;
            public int Thirteenth;
            public string Name;
        }

        private static List<ChordState> GetStates()
        {
            if (states != null) return states;
            lock (DictionaryLock)
            {
                if (states == null) states = BuildStates();
                return states;
            }
        }

        private static List<ChordState> BuildStates()
        {
            string text;
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("submission_chord_list.txt"))
            {
                if (stream == null) throw new InvalidOperationException("The chord dictionary resource is missing.");
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    text = reader.ReadToEnd();
            }
            string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            List<ChordState> pool = new List<ChordState>();
            HashSet<string> poolKeys = new HashSet<string>();
            for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
            {
                string chordName = lines[lineIndex].Trim();
                if (chordName.Length == 0) continue;
                if (chordName.IndexOf(':') < 0) continue;
                int colon = chordName.IndexOf(':');
                string rootToken = chordName.Substring(0, colon);
                string suffixToken = chordName.Substring(colon + 1);
                if (rootToken != "C") continue;
                int[] baseArray = ParseChord(chordName);
                if (baseArray == null) continue;
                bool hasUnknown = false;
                for (int i = 0; i < 6; i++) if (baseArray[i] == -2) hasUnknown = true;
                if (hasUnknown) continue;
                for (int shift = 0; shift < 12; shift++)
                {
                    int[] shifted = ShiftChord(baseArray, shift);
                    string key = ArrayKey(shifted);
                    if (poolKeys.Contains(key)) continue;
                    poolKeys.Add(key);
                    ChordState state = new ChordState();
                    state.Triad = shifted[0];
                    state.Bass = shifted[1];
                    state.Seventh = shifted[2];
                    state.Ninth = shifted[3];
                    state.Eleventh = shifted[4];
                    state.Thirteenth = shifted[5];
                    state.Name = AbsoluteScale[shift] + ":" + suffixToken;
                    pool.Add(state);
                }
            }
            List<ChordState> result = new List<ChordState>(pool.Count + 1);
            ChordState noChord = new ChordState();
            noChord.Triad = 0; noChord.Bass = -1; noChord.Seventh = -1; noChord.Ninth = -1;
            noChord.Eleventh = -1; noChord.Thirteenth = -1;
            noChord.Name = "N";
            result.Add(noChord);
            result.AddRange(pool);
            return result;
        }

        private static string ArrayKey(int[] values)
        {
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < values.Length; i++)
            {
                if (i > 0) builder.Append(',');
                builder.Append(values[i].ToString(CultureInfo.InvariantCulture));
            }
            return builder.ToString();
        }

        private static int[] ShiftChord(int[] source, int shift)
        {
            int[] result = (int[])source.Clone();
            if (result[0] > 0)
            {
                int bas = (result[0] - 1) / 12;
                int root = (((result[0] - 1 + shift) % 12) + 12) % 12;
                result[0] = bas * 12 + root + 1;
            }
            if (result[1] >= 0) result[1] = (((result[1] + shift) % 12) + 12) % 12;
            return result;
        }

        private static int[] ParseChord(string name)
        {
            if (name == "N") return new int[] { 0, -1, -1, -1, -1, -1 };
            if (name == "X") return new int[] { -2, -2, -2, -2, -2, -2 };
            int colon = name.IndexOf(':');
            if (colon < 0) throw new InvalidOperationException("Unknown chord name " + name);
            string rootToken = name.Substring(0, colon);
            string suffix = name.Substring(colon + 1);
            int root = RootValue(rootToken);
            int bass = root;
            int slash = suffix.IndexOf('/');
            if (slash >= 0)
            {
                string bassName = suffix.Substring(slash + 1);
                bass = (ScaleNameToValue(bassName) + root) % 12;
                suffix = suffix.Substring(0, slash);
            }
            int[] types = DecodeSuffix(suffix);
            int triad = types[0] <= 0 ? types[0] : (types[0] - 1) * 12 + 1 + root;
            return new int[] { triad, bass, types[1], types[2], types[3], types[4] };
        }

        private static int RootValue(string name)
        {
            int result = "C*D*EF*G*A*B".IndexOf(name[0]);
            if (name.Length > 1)
            {
                if (name[1] == 'b') { result--; if (result < 0) result += 12; }
                if (name[1] == '#') { result++; if (result >= 12) result -= 12; }
            }
            return result;
        }

        private static int ScaleNameToValue(string name)
        {
            int result = "1*2*34*5*6*78*9".IndexOf(name[name.Length - 1]);
            int flats = 0, sharps = 0;
            for (int i = 0; i < name.Length; i++)
            {
                if (name[i] == 'b') flats++;
                if (name[i] == '#') sharps++;
            }
            return (result - flats + sharps + 12) % 12;
        }

        private static readonly string[] BasicTypes = { ".", "maj", "min", "sus4", "sus2", "dim", "aug", "5", "1" };

        private static int[] ParseChordType(string value)
        {
            for (int i = 0; i < BasicTypes.Length; i++)
                if (BasicTypes[i] == value) return new int[] { i, 0, 0, 0, 0 };
            if (value == "maj6") return new int[] { 1, 0, 0, 0, 1 };
            if (value == "min6") return new int[] { 2, 0, 0, 0, 1 };
            if (value == "7") return new int[] { 1, 2, 0, 0, 0 };
            if (value == "maj7") return new int[] { 1, 1, 0, 0, 0 };
            if (value == "min7") return new int[] { 2, 2, 0, 0, 0 };
            if (value == "minmaj7") return new int[] { 2, 1, 0, 0, 0 };
            if (value == "dim7") return new int[] { 5, 3, 0, 0, 0 };
            if (value == "hdim7") return new int[] { 5, 2, 0, 0, 0 };
            if (value == "9") return new int[] { 1, 2, 1, 0, 0 };
            if (value == "maj9") return new int[] { 1, 1, 1, 0, 0 };
            if (value == "min9") return new int[] { 2, 2, 1, 0, 0 };
            if (value == "11") return new int[] { 1, 2, 1, 1, 0 };
            if (value == "min11") return new int[] { 2, 2, 1, 1, 0 };
            if (value == "13") return new int[] { 1, 2, 1, 1, 1 };
            if (value == "maj13") return new int[] { 1, 1, 1, 1, 1 };
            if (value == "min13") return new int[] { 2, 2, 1, 1, 1 };
            if (value == "") return new int[] { 8, 0, 0, 0, 0 };
            if (value == "N") return new int[] { 0, -2, -2, -2, -2 };
            if (value == "X") return new int[] { -2, -2, -2, -2, -2 };
            throw new InvalidOperationException("Unknown chord type " + value);
        }

        private static int[] DecodeSuffix(string value)
        {
            string chordType = value;
            List<string> addNotes = new List<string>();
            List<string> omitNotes = new List<string>();
            int parenthesis = value.IndexOf('(');
            if (parenthesis >= 0)
            {
                chordType = value.Substring(0, parenthesis);
                string inner = value.Substring(parenthesis + 1, value.Length - parenthesis - 2);
                string[] tokens = inner.Split(',');
                for (int i = 0; i < tokens.Length; i++)
                {
                    if (tokens[i].StartsWith("*", StringComparison.Ordinal)) omitNotes.Add(tokens[i].Substring(1));
                    else addNotes.Add(tokens[i]);
                }
            }
            int[] result = ParseChordType(chordType);
            if (omitNotes.Count > 0)
            {
                string[] valid = { "1", "b3", "3", "b5", "5", "b7", "7" };
                bool[] found = new bool[valid.Length];
                for (int i = 0; i < omitNotes.Count; i++)
                {
                    int index = Array.IndexOf(valid, omitNotes[i]);
                    if (index < 0) throw new InvalidOperationException("Invalid omit type " + omitNotes[i]);
                    found[index] = true;
                }
                if (result[0] == 1 && found[2]) { result[0] = 7; found[2] = false; }
                else if (result[0] == 2 && found[1]) { result[0] = 7; found[1] = false; }
                if (result[0] == 7 && found[4]) { result[0] = 8; found[4] = false; }
                if (found[0] || found[1] || found[2] || found[3] || found[4]) result[0] = -2;
                if (result[1] == 2 && found[5]) { result[1] = 0; found[5] = false; }
                else if (result[1] == 1 && found[6]) { result[1] = 0; found[6] = false; }
                if (found[5] || found[6]) result[1] = -2;
            }
            for (int i = 0; i < addNotes.Count; i++)
            {
                string note = addNotes[i];
                if (note == "1") continue;
                if (note == "5" && result[0] == 8) { result[0] = 7; continue; }
                int decClass, decType;
                if (note == "7") { decClass = 7; decType = 1; }
                else if (note == "b7") { decClass = 7; decType = 2; }
                else if (note == "bb7") { decClass = 7; decType = 3; }
                else if (note == "2" || note == "9") { decClass = 9; decType = 1; }
                else if (note == "#9") { decClass = 9; decType = 2; }
                else if (note == "b9") { decClass = 9; decType = 3; }
                else if (note == "4" || note == "11") { decClass = 11; decType = 1; }
                else if (note == "#11") { decClass = 11; decType = 2; }
                else if (note == "13" || note == "6") { decClass = 13; decType = 1; }
                else if (note == "b13" || note == "b6") { decClass = 13; decType = 2; }
                else if (note == "bb6") { decClass = 13; decType = 3; }
                else if (note == "#4" || note == "b5" || note == "5" || note == "#5" || note == "b3" || note == "b2" || note == "3")
                { decClass = 5; decType = -2; }
                else throw new InvalidOperationException("Unknown decoration " + note);
                int[] decIndex = { -1, -1, -1, 0, -1, 0, 4, 1, -1, 2, -1, 3, -1, 4 };
                int column = decIndex[decClass];
                if (result[column] > 0 || result[column] == -2) result[column] = -2;
                result[column] = decType;
            }
            return result;
        }

        private static double RoundTime(double value)
        {
            string formatted = value.ToString("0.00", CultureInfo.InvariantCulture);
            return Double.Parse(formatted, CultureInfo.InvariantCulture);
        }

        public static List<AudioChordSegment> Decode(float[][] probabilities, int frames, double sampleRate, CancellationToken token)
        {
            if (probabilities == null) throw new ArgumentNullException("probabilities");
            if (frames <= 0) throw new ArgumentOutOfRangeException("frames");
            List<ChordState> chordStates = GetStates();
            int stateCount = chordStates.Count;
            float[][] logHeads = new float[6][];
            for (int head = 0; head < 6; head++)
            {
                int classes = HeadDimensions[head];
                float[] source = probabilities[head];
                float[] logValues = new float[frames * classes];
                for (int i = 0; i < logValues.Length; i++)
                {
                    float p = source[i];
                    logValues[i] = p > 0f ? (float)Math.Log((double)p) : Single.NegativeInfinity;
                }
                logHeads[head] = logValues;
            }
            float[] previous = new float[stateCount];
            float[] current = new float[stateCount];
            float[] observation = new float[stateCount];
            int[] dpMaxAt = new int[frames];
            short[] back = new short[frames * stateCount];
            for (int frame = 0; frame < frames; frame++)
            {
                if ((frame & 31) == 0) token.ThrowIfCancellationRequested();
                int offsetTriad = frame * HeadDimensions[0];
                int offsetBass = frame * HeadDimensions[1];
                int offsetSeventh = frame * HeadDimensions[2];
                int offsetNinth = frame * HeadDimensions[3];
                int offsetEleventh = frame * HeadDimensions[4];
                int offsetThirteenth = frame * HeadDimensions[5];
                float[][] heads = logHeads;
                for (int s = 0; s < stateCount; s++)
                {
                    ChordState state = chordStates[s];
                    float value = heads[0][offsetTriad + state.Triad];
                    int bassIndex = state.Bass + 1;
                    if (bassIndex >= 0 && bassIndex < HeadDimensions[1]) value += heads[1][offsetBass + bassIndex];
                    if (state.Seventh >= 0 && state.Seventh < HeadDimensions[2]) value += heads[2][offsetSeventh + state.Seventh];
                    if (state.Ninth >= 0 && state.Ninth < HeadDimensions[3]) value += heads[3][offsetNinth + state.Ninth];
                    if (state.Eleventh >= 0 && state.Eleventh < HeadDimensions[4]) value += heads[4][offsetEleventh + state.Eleventh];
                    if (state.Thirteenth >= 0 && state.Thirteenth < HeadDimensions[5]) value += heads[5][offsetThirteenth + state.Thirteenth];
                    observation[s] = value;
                }
                if (frame == 0)
                {
                    for (int s = 0; s < stateCount; s++)
                        previous[s] = s == 0 ? observation[s] : Single.NegativeInfinity;
                    int best = 0;
                    for (int s = 1; s < stateCount; s++)
                        if (previous[s] > previous[best]) best = s;
                    dpMaxAt[0] = best;
                    for (int s = 0; s < stateCount; s++) back[s] = -1;
                    continue;
                }
                int previousBest = dpMaxAt[frame - 1];
                float globalBest = previous[previousBest];
                float different = globalBest - DifferentChordPenalty;
                int backOffset = frame * stateCount;
                int bestCurrent = 0;
                for (int s = 0; s < stateCount; s++)
                {
                    float same = previous[s];
                    bool useSame = same > different;
                    float baseValue = useSame ? same : different;
                    current[s] = baseValue + observation[s];
                    back[backOffset + s] = (short)(useSame ? s : previousBest);
                    if (s == 0 || current[s] > current[bestCurrent]) bestCurrent = s;
                }
                dpMaxAt[frame] = bestCurrent;
                float[] swap = previous;
                previous = current;
                current = swap;
            }
            int[] ids = new int[frames];
            ids[frames - 1] = dpMaxAt[frames - 1];
            for (int frame = frames - 2; frame >= 0; frame--)
                ids[frame] = back[(frame + 1) * stateCount + ids[frame + 1]];
            double deltaTime = 512.0 / sampleRate;
            List<AudioChordSegment> result = new List<AudioChordSegment>();
            int lastFrame = 0;
            for (int frame = 0; frame < frames; frame++)
            {
                if (frame + 1 == frames ||
                    !String.Equals(chordStates[ids[frame + 1]].Name, chordStates[ids[frame]].Name, StringComparison.Ordinal))
                {
                    AudioChordSegment segment = new AudioChordSegment();
                    segment.Start = RoundTime(lastFrame * deltaTime);
                    segment.End = RoundTime((frame + 1) * deltaTime);
                    segment.Chord = chordStates[ids[frame]].Name;
                    result.Add(segment);
                    lastFrame = frame + 1;
                }
            }
            return result;
        }

        // Exposes the dictionary state count and names for regression probes.
        public static int StateCount
        {
            get { return GetStates().Count; }
        }

        public static string StateName(int index)
        {
            return GetStates()[index].Name;
        }
    }
}
