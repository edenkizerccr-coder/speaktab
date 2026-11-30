using System;
using System.Collections.Generic;
using System.IO;

namespace AccessibleGuitarTabReader
{
    // BANA 2015, sections 2.1 and 2.4. Rhythm signs can give two values.
    internal static class BrailleMeasureRhythm
    {
        private static readonly string[] Larger = { "eighth", "quarter", "half", "whole" };
        private static readonly string[] Smaller = { "128th", "64th", "32nd", "16th" };
        internal const int Context = 0, Long = 1, Short = 2;

        internal sealed class Sign
        {
            internal readonly string[] Durations;
            internal readonly int[] Ticks;
            internal Sign(int value, int dots, int mode, int actual, int normal)
            {
                string prefix = ScoreComposer.DotPrefixes[dots];
                Durations = mode == Long ? new[] { prefix + Larger[value] } :
                    mode == Short ? new[] { prefix + Smaller[value] } : new[] { prefix + Larger[value], prefix + Smaller[value] };
                int larger = ExactTicks(3 - value, dots, actual, normal);
                int smaller = ExactTicks(7 - value, dots, actual, normal);
                Ticks = mode == Long ? new[] { larger } :
                    mode == Short ? new[] { smaller } : new[] { larger, smaller };
            }

            private static int ExactTicks(int type, int dots, int actual, int normal)
            {
                decimal ticks = ScoreComposer.WrittenTicks(type, dots, actual, normal);
                return ticks == Decimal.Truncate(ticks) ? (int)ticks : -1;
            }

            internal Sign(string duration, int ticks)
            {
                Durations = new[] { duration };
                Ticks = new[] { ticks };
            }

            internal static Sign WholeMeasureRest(int ticks)
            {
                foreach (string type in ScoreComposer.Durations)
                    foreach (string prefix in ScoreComposer.DotPrefixes)
                    {
                        try
                        {
                            string duration = prefix + type;
                            if (ScoreComposer.Duration(duration) == ticks) return new Sign(duration, ticks);
                        }
                        catch (InvalidDataException) { }
                    }
                throw new InvalidDataException("This whole-measure rest needs a duration outside the supported timing grid.");
            }
        }

        private sealed class Path
        {
            internal readonly Path Previous;
            internal readonly string Duration;
            internal Path(Path previous, string duration) { Previous = previous; Duration = duration; }
        }

        internal static string[] Resolve(IList<Sign> signs, long available, bool requireFull, int measure)
        {
            var choices = new Dictionary<long, Path> { { 0, new Path(null, "") } };
            foreach (var sign in signs)
            {
                var next = new Dictionary<long, Path>();
                foreach (var prior in choices)
                    for (int i = 0; i < sign.Durations.Length; i++)
                    {
                        long used = prior.Key + sign.Ticks[i];
                        if (used > available || sign.Ticks[i] <= 0) continue;
                        // A null path records two or more interpretations with the same total.
                        next[used] = next.ContainsKey(used) || prior.Value == null
                            ? null : new Path(prior.Value, sign.Durations[i]);
                    }
                choices = next;
            }
            Path path;
            if (requireFull)
            {
                if (!choices.TryGetValue(available, out path))
                    throw new InvalidDataException("The rhythm does not fill measure " + measure + ". Check its meter and Braille note values.");
            }
            else
            {
                if (choices.Count == 0)
                    throw new InvalidDataException("The rhythm goes past the end of measure " + measure + ".");
                if (!choices.TryGetValue(available, out path) && choices.Count == 1)
                    foreach (var value in choices.Values) path = value;
            }
            if (path == null)
                throw new InvalidDataException("More than one rhythm fits measure " + measure + ". Add a larger- or smaller-value sign to make the intended rhythm clear.");
            var result = new string[signs.Count];
            for (int i = result.Length - 1; i >= 0; i--, path = path.Previous) result[i] = path.Duration;
            return result;
        }
    }
}
