using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessibleGuitarTabReader
{
    internal sealed class TimedPedalEvent
    {
        public double Seconds;
        public string Type;
        public string Number;
        public string SourceStaff;
        public int Controller
        {
            get { return Type == "sostenuto" || Number == "2" ? 66 : 64; }
        }
        public bool IsDown
        {
            get { return Type == "start" || Type == "resume" || Type == "sostenuto" || Type == "change"; }
        }
        public bool IsUp
        {
            get { return Type == "stop" || Type == "discontinue" || Type == "change"; }
        }
    }

    internal static class PedalPlayback
    {
        public static List<TimedPedalEvent> Timeline(GuitarPlaybackPlan plan, BeatChart chart)
        {
            var result = new List<TimedPedalEvent>();
            if (plan == null || chart == null || chart.PlaybackPedals == null || plan.Positions.Count == 0)
                return result;
            double firstQuarter = chart.Beats[plan.Positions[0].Index].PlaybackQuarter;
            // A preview starting inside a held pedal begins with the last
            // written state, even when the down mark lies before the preview.
            foreach (var preceding in chart.PlaybackPedals.Where(p => p.Quarter < firstQuarter)
                .OrderBy(p => p.Quarter).GroupBy(p => p.Number ?? String.Empty))
            {
                PlaybackPedalEvent last = preceding.Last();
                string kind = (last.Type ?? String.Empty).ToLowerInvariant();
                if (kind == "start" || kind == "resume" || kind == "sostenuto" || kind == "change")
                    result.Add(new TimedPedalEvent { Seconds = 0, Type = kind, Number = last.Number, SourceStaff = last.SourceStaff });
            }
            foreach (PlaybackPedalEvent pedal in chart.PlaybackPedals)
            {
                string type = (pedal.Type ?? String.Empty).ToLowerInvariant();
                if (type == "continue") continue;
                var times = new HashSet<long>();
                for (int i = 0; i < plan.Positions.Count; i++)
                {
                    PlaybackCursor cursor = plan.Positions[i];
                    if (cursor.Index < 0 || cursor.Index >= chart.Beats.Count) continue;
                    double quarter = chart.Beats[cursor.Index].PlaybackQuarter;
                    if (Math.Abs(pedal.Quarter - quarter) < .00001)
                    {
                        times.Add((long)Math.Round(cursor.Seconds * GuitarPlayback.SampleRate));
                        continue;
                    }
                    if (i + 1 >= plan.Positions.Count) continue;
                    PlaybackCursor next = plan.Positions[i + 1];
                    if (next.Index < 0 || next.Index >= chart.Beats.Count) continue;
                    double nextQuarter = chart.Beats[next.Index].PlaybackQuarter;
                    if (quarter < pedal.Quarter && pedal.Quarter < nextQuarter && next.Seconds >= cursor.Seconds)
                    {
                        double fraction = (pedal.Quarter - quarter) / (nextQuarter - quarter);
                        times.Add((long)Math.Round((cursor.Seconds + fraction *
                            (next.Seconds - cursor.Seconds)) * GuitarPlayback.SampleRate));
                    }
                }
                foreach (long frame in times.OrderBy(n => n))
                    result.Add(new TimedPedalEvent { Seconds = frame / (double)GuitarPlayback.SampleRate,
                        Type = type, Number = pedal.Number, SourceStaff = pedal.SourceStaff });
            }
            return result.OrderBy(e => e.Seconds).ToList();
        }

        public static GuitarPlaybackPlan SustainPianoPlan(GuitarPlaybackPlan plan, BeatChart chart)
        {
            List<TimedPedalEvent> events = Timeline(plan, chart).Where(p => p.Controller == 64).ToList();
            if (events.Count == 0) return plan;
            var copy = new GuitarPlaybackPlan { Duration = plan.Duration, Notice = plan.Notice,
                Positions = plan.Positions };
            foreach (GuitarSound original in plan.Sounds)
            {
                var note = new GuitarSound { Midi = original.Midi, StringIndex = original.StringIndex,
                    Start = original.Start, Duration = original.Duration, Gain = original.Gain,
                    ReleaseSeconds = original.ReleaseSeconds, InstrumentName = original.InstrumentName,
                    IsPercussion = original.IsPercussion, MidiProgram = original.MidiProgram,
                    IsCountIn = original.IsCountIn };
                if (note.IsCountIn) { copy.Sounds.Add(note); continue; }
                double nominalOff = note.Start + note.Duration;
                bool down = false;
                foreach (TimedPedalEvent pedal in events)
                {
                    if (pedal.Seconds > nominalOff + .00001) break;
                    if (pedal.IsUp) down = false;
                    if (pedal.IsDown) down = true;
                }
                if (down)
                {
                    double release = Math.Max(nominalOff, plan.Duration - .12);
                    foreach (TimedPedalEvent pedal in events)
                        if (pedal.Seconds > nominalOff && pedal.IsUp)
                        { release = pedal.Seconds; break; }
                    note.Duration = Math.Max(note.Duration, release - note.Start);
                }
                copy.Sounds.Add(note);
            }
            return copy;
        }
    }
}
