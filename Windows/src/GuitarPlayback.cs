using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    public static class PlaybackLimits
    {
        public const double MaximumSeconds = 30 * 60;
        public const double RenderSeconds = MaximumSeconds + 5;
        public const string TooLong = "Playback from this position exceeds 30 minutes. Start later in the score or choose a shorter loop.";
        public static void CheckRender(GuitarPlaybackPlan plan)
        {
            if (plan == null) throw new ArgumentNullException("plan");
            if (Double.IsNaN(plan.Duration) || Double.IsInfinity(plan.Duration) ||
                plan.Duration <= 0 || plan.Duration > RenderSeconds)
                throw new InvalidOperationException(TooLong);
        }
    }
    public sealed class GuitarSound { public GuitarSound Copy(){return (GuitarSound)MemberwiseClone();} public string SourceLane="";public int LegatoTarget=-1; public double[] PitchCurve; public double EndGainRatio=1; public int Midi; public int StringIndex; public double Start; public double Duration; public double Gain = 1; public double ReleaseSeconds = .06; public string InstrumentName; public bool IsPercussion; public int MidiProgram = -1; public int MidiChannel = -1; public bool IsCountIn; }
    public sealed class PlaybackCursor { public int Index; public double Seconds; }
    public sealed class GuitarPlaybackPlan
    {
        public List<GuitarSound> Sounds = new List<GuitarSound>();
        public List<PlaybackCursor> Positions = new List<PlaybackCursor>();
        public double Duration;
        public string Notice;
    }
    public static class GuitarPlayback
    {
        public const int SampleRate = 44100;
        private static readonly Lazy<Dictionary<int, float[]>> samples = new Lazy<Dictionary<int, float[]>>(LoadSamples, true);
        // Capo already baked into a chart's pitches by its loader.
        private static int BakedCapo(BeatChart chart)
        {
            return chart == null ? 0 : Math.Max(0, Math.Min(12, chart.Capo));
        }

        // Capo playback should sound at: the override when given, else the
        // chart's baked capo, else the tab's detected capo. String-derived
        // sounds shift by effective minus baked; piano and percussion never
        // shift, and reading narration is untouched.
        private static int EffectiveCapo(BeatChart chart, TabDocument tab, int capoOverride)
        {
            if (capoOverride >= 0) return Math.Max(0, Math.Min(12, capoOverride));
            if (chart != null && chart.Capo > 0) return BakedCapo(chart);
            if (tab != null) return Math.Max(0, Math.Min(12, tab.Capo));
            return BakedCapo(chart);
        }

        private static int ShiftedMidi(PlaybackNote note, int capoShift)
        {
            return capoShift != 0 && note.StringIndex >= 0 && !note.IsPercussion
                ? note.Midi + capoShift : note.Midi;
        }

        private static int ShiftedLegatoTarget(PlaybackNote note, int capoShift)
        {
            return capoShift != 0 && note.LegatoTarget >= 0 && note.StringIndex >= 0 && !note.IsPercussion
                ? note.LegatoTarget + capoShift : note.LegatoTarget;
        }

        private static string CapoNotice(int effectiveCapo)
        {
            return effectiveCapo > 0
                ? String.Format(Loc.T("Capo {0}: playing at sounding pitch."), effectiveCapo)
                : String.Empty;
        }

        public static GuitarPlaybackPlan Plan(BeatChart chart, TabDocument tab, int[] tuning, int start, double speed, int practiceBpm, bool practiceStrum, int endExclusive = -1, bool allowSilence = false, double previewSeconds = 0, int capoOverride = -1)
        {
            var plan = new GuitarPlaybackPlan();
            speed = Math.Max(.25, Math.Min(2, speed)); practiceBpm = Math.Max(30, Math.Min(240, practiceBpm));
            int effectiveCapo = EffectiveCapo(chart, tab, capoOverride);
            int capoShift = effectiveCapo - BakedCapo(chart);
            bool timed = chart != null && chart.Beats.Count > 0 && chart.Beats.All(b => b.PlaybackQuarter >= 0);
            int count = chart != null ? chart.Beats.Count : tab == null ? 0 : tab.Events.Count;
            if (count == 0 || start < 0 || start >= count) throw new InvalidOperationException("Choose a position in an open reading.");
            int totalCount=count;
            if(endExclusive>=0) count=Math.Min(count,endExclusive);
            if(count<=start) throw new InvalidOperationException("Loop end must follow its start.");
            // A marked score has two orders: immutable printed order for the
            // reader, and performance order for audio/cursor following.
            // Practice loops use their explicitly selected range instead.
            bool hasForm=timed&&endExclusive<0&&chart.PlaybackMeasures.Any(m=>m.Form!=null);
            if (timed && endExclusive < 0 && (hasForm||chart.PlaybackMeasures.Any(m => m.RepeatEnd)))
            {
                GuitarPlaybackPlan repeated = PlanWrittenRepeats(chart, start, speed, practiceBpm, allowSilence, capoShift, effectiveCapo);
                if (repeated != null) return repeated;
            }
            var tempos = chart == null ? new List<PlaybackTempo>() : chart.PlaybackTempos.Where(t=>t.Bpm>0).OrderBy(t=>t.Quarter).ToList();
            double initial = timed ? chart.Beats[start].PlaybackQuarter : start;
            Func<double,double> time = q => timed ? TimeAt(q, tempos, practiceBpm) / speed : q * 60.0 / practiceBpm / speed;
            double origin = time(initial); var sustained = new Dictionary<string,GuitarSound>();
            for (int i=start;i<count;i++)
            {
                BeatStep step = chart == null ? null : chart.Beats[i];
                double quarter = timed ? step.PlaybackQuarter : i;
                double at = time(quarter)-origin;
                if (at > PlaybackLimits.MaximumSeconds) throw new InvalidOperationException(PlaybackLimits.TooLong);
                plan.Positions.Add(new PlaybackCursor{Index=i,Seconds=at});
                if (timed)
                {
                    foreach(var note in step.PlaybackNotes)
                    {
                        double duration = Math.Max(.025,time(quarter+Math.Max(.01,note.Duration))-time(quarter));
                        int midi = ShiftedMidi(note, capoShift);
                        string identity = (note.SourceStaff??"")+"|"+(note.SourceVoice??"")+"|"+(note.StringIndex >= 0 ? "s"+note.StringIndex : "p"+note.Midi);
                        GuitarSound prior;
                        if (note.Tie && sustained.TryGetValue(identity,out prior) && prior.Midi == midi && prior.Start+prior.Duration >= at-.04)
                        { prior.Duration = Math.Max(prior.Duration,at+duration-prior.Start); continue; }
                        double offset = WrittenStrokeOffset(step, note, duration, speed);
                        double attackAt = at + offset;
                        if (note.StringIndex >= 0 && sustained.TryGetValue(identity,out prior) && prior.Start+prior.Duration > attackAt)
                        {
                            // Release a retriggered string quickly. The usual 60 ms tail
                            // otherwise sounds over the next pick attack, especially
                            // when that attack starts a new measure.
                            prior.Duration = Math.Max(.005,attackAt-prior.Start);
                            prior.ReleaseSeconds = .012;
                        }
                        var sound = new GuitarSound{Midi=midi,StringIndex=note.StringIndex,Start=attackAt,Duration=duration-offset,InstrumentName=String.IsNullOrWhiteSpace(note.SourceInstrumentName)?chart.SourceInstrumentName:note.SourceInstrumentName,IsPercussion=note.IsPercussion,MidiProgram=note.MidiProgram,LegatoTarget=ShiftedLegatoTarget(note,capoShift),PitchCurve=note.PitchCurve,Gain=note.StartGain,EndGainRatio=note.EndGain/Math.Max(.01,note.StartGain)};
                        if(!sound.IsPercussion&&!String.IsNullOrEmpty(note.Vibrato))sound.PitchCurve=PitchVibrato.Curve(sound.PitchCurve,sound.Duration,note.Vibrato);
                        int channel;
                        if (chart.IsMidiImport && Int32.TryParse(note.SourceVoice, out channel) && channel >= 1 && channel <= 16)
                            sound.MidiChannel = channel - 1;
                        plan.Sounds.Add(sound); sustained[identity]=sound;
                    }
                }
                else
                {
                    int[] frets = step == null ? tab.Events[i].Frets : step.Frets;
                    bool chordGuide = chart != null && chart.TimingIsInferred;
                    if(chordGuide && !practiceStrum && step.Beat != 1 && i != start) continue;
                    double duration = (chordGuide && !practiceStrum ? 3.8 : .85) * 60.0/practiceBpm/speed;
                    int n=0;
                    // A small low-to-high spread makes practice chords sound like a strum.
                    if(frets==null)continue;
                    if(frets.Where((f,index)=>f>=0&&(index>=tuning.Length||tuning[index]<0)).Any())
                        throw new InvalidOperationException("This reading supplies string and fret positions but not every required open-string pitch. The written music remains readable; confirm the source tuning before playback.");
                    for(int s=Math.Min(frets.Length,tuning.Length)-1;s>=0;s--) if(frets[s]>=0)
                    {
                        var sound=new GuitarSound{Midi=tuning[s]+frets[s]+capoShift,StringIndex=s,Start=at+(chordGuide?n++*.012:0),Duration=duration,Gain=chordGuide && step.Beat!=1?.8:1};
                        plan.Sounds.Add(sound);
                    }
                }
            }
            double end = timed ? (count<totalCount ? chart.Beats[count].PlaybackQuarter : Math.Max(chart.PlaybackEndQuarter,chart.Beats.Last().PlaybackQuarter+.25)) : count;
            double boundary=time(end)-origin;
            if (previewSeconds > 0) boundary = Math.Min(boundary, previewSeconds);
            if (count < totalCount || previewSeconds > 0)
                foreach (var sound in plan.Sounds)
                    sound.Duration = Math.Max(0, Math.Min(sound.Duration, boundary - sound.Start));
            plan.Duration = Math.Max(boundary, plan.Sounds.Count == 0 ? 0 :
                plan.Sounds.Max(note => note.Start + note.Duration)) + (previewSeconds > 0 ? .07 : .12);
            if(plan.Duration > PlaybackLimits.RenderSeconds) throw new InvalidOperationException(PlaybackLimits.TooLong);
            plan.Notice = timed ? "Playing written note timing, rests and tempo at "+Math.Round(speed*100)+" percent. Repeats play once; expressive techniques are approximate."
                : "Practice rhythm at "+practiceBpm+" BPM, "+Math.Round(speed*100)+" percent speed. This file does not establish exact note timing.";
            if(!timed && chart!=null && chart.TimingIsInferred && practiceStrum) plan.Notice += " Steady down-strums are a practice suggestion.";
            if(plan.Sounds.Count==0 && !allowSilence && !(chart==null && tab.Events.Skip(start).Take(count-start).All(e=>e.IsRest))) throw new InvalidOperationException("This reading has no playable pitches or determined chord fingerings. Open a tab with notes or a chart with usable fingerings.");
            if(hasForm)plan.Notice="The encoded playback jump could not be resolved. Playing written order once.";
            string capoNotice = CapoNotice(effectiveCapo);
            if (capoNotice.Length > 0) plan.Notice += " " + capoNotice;
            return plan;
        }

        private sealed class RepeatSection
        {
            public int Start, End, Count;
        }

        private static GuitarPlaybackPlan PlanWrittenRepeats(BeatChart chart, int start,
            double speed, int practiceBpm, bool allowSilence, int capoShift, int effectiveCapo)
        {
            bool hasForm=chart.PlaybackMeasures.Any(m=>m.Form!=null);
            List<int> order = hasForm ? EncodedJumpOrder(chart.PlaybackMeasures) : WrittenMeasureOrder(chart.PlaybackMeasures);
            if (order == null) return null; // malformed marks: preserve linear playback
            int firstVisit = -1;
            for (int v = 0; v < order.Count; v++)
            {
                PlaybackMeasure m = chart.PlaybackMeasures[order[v]];
                if (m.FirstStep <= start && start < m.AfterStep) { firstVisit = v; break; }
            }
            if (firstVisit < 0) return null;
            var plan = new GuitarPlaybackPlan();
            var tempos = chart.PlaybackTempos.Where(t => t.Bpm > 0)
                .OrderBy(t => t.Quarter).ToList();
            Func<double,double> time = q => TimeAt(q, tempos, practiceBpm) / speed;
            var sustained = new Dictionary<string,GuitarSound>();
            double elapsed = 0;
            int previousMeasure = -1;
            for (int v = firstVisit; v < order.Count; v++)
            {
                int measureIndex = order[v];
                PlaybackMeasure measure = chart.PlaybackMeasures[measureIndex];
                if (measure.FirstStep < 0 || measure.AfterStep > chart.Beats.Count ||
                    measure.AfterStep < measure.FirstStep ||
                    measure.EndQuarter < measure.StartQuarter) return null;
                if (previousMeasure >= 0 && measureIndex != previousMeasure + 1)
                    sustained.Clear();
                int firstStep = v == firstVisit ? start : measure.FirstStep;
                double quarterStart = v == firstVisit
                    ? chart.Beats[start].PlaybackQuarter : measure.StartQuarter;
                if (quarterStart > measure.EndQuarter + .0001) return null;
                for (int i = firstStep; i < measure.AfterStep; i++)
                {
                    BeatStep step = chart.Beats[i];
                    double quarter = step.PlaybackQuarter;
                    double at = elapsed + Math.Max(0, time(quarter) - time(quarterStart));
                    if (at > PlaybackLimits.MaximumSeconds) throw new InvalidOperationException(PlaybackLimits.TooLong);
                    plan.Positions.Add(new PlaybackCursor { Index = i, Seconds = at });
                    foreach (PlaybackNote note in step.PlaybackNotes)
                    {
                        double duration = Math.Max(.025,
                            time(quarter + Math.Max(.01, note.Duration)) - time(quarter));
                        int midi = ShiftedMidi(note, capoShift);
                        string identity = (note.SourceStaff??"")+"|"+(note.SourceVoice??"")+"|"+(note.StringIndex >= 0 ? "s"+note.StringIndex : "p"+note.Midi);
                        GuitarSound prior;
                        if (note.Tie && sustained.TryGetValue(identity, out prior) &&
                            prior.Midi == midi && prior.Start + prior.Duration >= at - .04)
                        {
                            prior.Duration = Math.Max(prior.Duration,
                                at + duration - prior.Start);
                            continue;
                        }
                        double offset = WrittenStrokeOffset(step, note, duration, speed);
                        double attackAt = at + offset;
                        if (note.StringIndex >= 0 && sustained.TryGetValue(identity, out prior) &&
                            prior.Start + prior.Duration > attackAt)
                        {
                            prior.Duration = Math.Max(.005, attackAt - prior.Start);
                            prior.ReleaseSeconds = .012;
                        }
                        var sound = new GuitarSound { Midi = midi,
                            StringIndex = note.StringIndex, Start = attackAt, Duration = duration-offset,
                            InstrumentName = String.IsNullOrWhiteSpace(note.SourceInstrumentName) ? chart.SourceInstrumentName : note.SourceInstrumentName,
                            IsPercussion = note.IsPercussion, MidiProgram = note.MidiProgram, PitchCurve=note.PitchCurve,LegatoTarget=ShiftedLegatoTarget(note,capoShift),Gain=note.StartGain,EndGainRatio=note.EndGain/Math.Max(.01,note.StartGain) };
                        if(!sound.IsPercussion&&!String.IsNullOrEmpty(note.Vibrato))sound.PitchCurve=PitchVibrato.Curve(sound.PitchCurve,sound.Duration,note.Vibrato);
                        plan.Sounds.Add(sound);
                        sustained[identity] = sound;
                    }
                }
                double segment = Math.Max(0, time(measure.EndQuarter) - time(quarterStart));
                elapsed += segment;
                if (elapsed > PlaybackLimits.MaximumSeconds) throw new InvalidOperationException(PlaybackLimits.TooLong);
                // A jump cannot carry a sound into a different written measure.
                if (v + 1 < order.Count && order[v + 1] != measureIndex + 1)
                    foreach (GuitarSound sound in sustained.Values)
                        if (sound.Start + sound.Duration > elapsed)
                            sound.Duration = Math.Max(.005, elapsed - sound.Start);
                previousMeasure = measureIndex;
            }
            plan.Duration = Math.Max(elapsed, plan.Sounds.Count == 0 ? 0 :
                plan.Sounds.Max(n => n.Start + n.Duration)) + .12;
            if (plan.Duration > PlaybackLimits.RenderSeconds) throw new InvalidOperationException(PlaybackLimits.TooLong);
            plan.Notice = "Playing written note timing, rests, tempo and repeat marks at " +
                Math.Round(speed * 100) + (hasForm ? " percent, following the encoded score jump." :
                " percent. Expressive techniques are approximate.");
            string capoNotice = CapoNotice(effectiveCapo);
            if (capoNotice.Length > 0) plan.Notice += " " + capoNotice;
            if (plan.Sounds.Count == 0 && !allowSilence) throw new InvalidOperationException(
                "This reading has no playable pitches or determined chord fingerings. Open a tab with notes or a chart with usable fingerings.");
            return plan;
        }

        private static double WrittenStrokeOffset(BeatStep step, PlaybackNote note,
            double duration, double speed)
        {
            if (note.Tie || note.IsPercussion || note.StringIndex < 0 ||
                String.IsNullOrWhiteSpace(step.WrittenStroke)) return 0;
            string[] marks = step.WrittenStroke.Split(new[] { "; " }, StringSplitOptions.RemoveEmptyEntries);
            bool up = marks.Any(m => m == "Upstroke" || m == "Upward brush" || m == "Upward arpeggio");
            bool down = marks.Any(m => m == "Downstroke" || m == "Downward brush" || m == "Downward arpeggio");
            if (up == down) return 0; // absent or contradictory directions
            var strings = step.PlaybackNotes.Where(n => !n.Tie && !n.IsPercussion && n.StringIndex >= 0)
                .Select(n => n.StringIndex).Distinct().OrderBy(s => s).ToList();
            if (strings.Count < 2) return 0;
            int rank = up ? strings.IndexOf(note.StringIndex) : strings.Count - 1 - strings.IndexOf(note.StringIndex);
            // A restrained directional roll. Its width is a playback approximation,
            // never a new beat, and fits inside this attack's supplied duration.
            double shortest = step.PlaybackNotes.Where(n => !n.Tie && !n.IsPercussion && n.StringIndex >= 0)
                .Min(n => n.Duration);
            double ratio = Math.Min(1, shortest / Math.Max(.01, note.Duration));
            double span = Math.Min(.06 / speed, duration * ratio * .35);
            return span * rank / (strings.Count - 1);
        }

        private static List<int> EncodedJumpOrder(IList<PlaybackMeasure> measures)
        {
            // A first preview handles a single backward jump with one explicit exit.
            // Pass-specific actions and combinations with repeat bars remain ambiguous here.
            if(measures.Any(m=>m.RepeatStart||m.RepeatEnd||m.EndingPasses.Count>0||
                (m.Form!=null&&m.Form.Unresolved)))return null;
            var jumps=Enumerable.Range(0,measures.Count).Where(i=>measures[i].Form!=null&&
                (measures[i].Form.DaCapo||measures[i].Form.DalSegno!=null)).ToArray();
            if(jumps.Length!=1)return null;
            int jump=jumps[0],target=0;
            string segno=measures[jump].Form.DalSegno;
            if(segno!=null)
            {
                var markers=Enumerable.Range(0,measures.Count).Where(i=>
                    measures[i].Form!=null&&measures[i].Form.Segno==segno).ToArray();
                if(markers.Length!=1)return null;
                target=markers[0];
            }
            if(target>=jump)return null;
            var exits=Enumerable.Range(0,measures.Count).Where(i=>measures[i].Form!=null&&
                (measures[i].Form.Fine||measures[i].Form.ToCoda!=null)).ToArray();
            if(exits.Length>1||(exits.Length==1&&(exits[0]<target||exits[0]>=jump)))return null;
            var order=Enumerable.Range(0,jump+1).ToList();
            if(exits.Length==0)
            {
                order.AddRange(Enumerable.Range(target,measures.Count-target));
                return order;
            }
            int exit=exits[0];
            order.AddRange(Enumerable.Range(target,exit-target+1));
            string coda=measures[exit].Form.ToCoda;
            if(coda!=null)
            {
                var markers=Enumerable.Range(0,measures.Count).Where(i=>
                    measures[i].Form!=null&&measures[i].Form.Coda==coda).ToArray();
                if(markers.Length!=1||markers[0]<=jump)return null;
                order.AddRange(Enumerable.Range(markers[0],measures.Count-markers[0]));
            }
            return order;
        }

        internal static List<int> WrittenMeasureOrder(IList<PlaybackMeasure> measures)
        {
            var sections = new List<RepeatSection>();
            var starts = new Stack<int>();
            for (int i = 0; i < measures.Count; i++)
            {
                if (measures[i].RepeatStart) starts.Push(i);
                if (!measures[i].RepeatEnd) continue;
                int first = starts.Count > 0 ? starts.Pop() : 0;
                if (first > i) return null;
                sections.Add(new RepeatSection { Start = first, End = i,
                    Count = Math.Max(1, Math.Min(16, measures[i].RepeatCount)) });
            }
            if (sections.Count == 0) return null;
            foreach (RepeatSection a in sections)
                foreach (RepeatSection b in sections)
                    if (a != b && a.Start < b.Start && b.Start <= a.End && a.End < b.End)
                        return null; // crossing repeat marks cannot be expanded safely
            var order = new List<int>();
            return ExpandMeasureRange(measures, sections, 0, measures.Count - 1,
                null, 0, order, 0) ? order : null;
        }

        private static bool ExpandMeasureRange(IList<PlaybackMeasure> measures,
            IList<RepeatSection> sections, int first, int last,
            RepeatSection excluded, int activePass, List<int> output, int depth)
        {
            if (depth > 8) return false;
            int afterRepeatPass = 0;
            for (int i = first; i <= last; )
            {
                RepeatSection section = null;
                foreach (RepeatSection candidate in sections)
                    if (candidate != excluded && candidate.Start == i && candidate.End <= last &&
                        (section == null || candidate.End > section.End)) section = candidate;
                if (section != null)
                {
                    for (int pass = 1; pass <= section.Count; pass++)
                        if (!ExpandMeasureRange(measures, sections, i, section.End,
                            section, pass, output, depth + 1)) return false;
                    i = section.End + 1;
                    afterRepeatPass = section.Count;
                    continue;
                }
                PlaybackMeasure measure = measures[i];
                int passNumber = activePass > 0 ? activePass :
                    afterRepeatPass > 0 ? afterRepeatPass : 1;
                if (measure.EndingPasses.Count == 0 ||
                    measure.EndingPasses.Contains(passNumber))
                {
                    output.Add(i);
                    if (output.Count > 50000) return false;
                }
                if (measure.EndingPasses.Count == 0) afterRepeatPass = 0;
                i++;
            }
            return true;
        }
        public static double TimeAt(double quarter, IList<PlaybackTempo> tempos, double fallback)
        {
            double position=0,seconds=0,bpm=fallback;
            foreach(var tempo in tempos)
            {
                if(tempo.Quarter>quarter) break;
                double next=Math.Max(position,tempo.Quarter); seconds+=(next-position)*60/bpm;position=next;bpm=tempo.Bpm;
            }
            return seconds+Math.Max(0,quarter-position)*60/bpm;
        }
        public static byte[] Render(GuitarPlaybackPlan plan, CancellationToken token)
        {
            PlaybackLimits.CheckRender(plan);
            token.ThrowIfCancellationRequested();
            int length=checked((int)Math.Ceiling(plan.Duration*SampleRate));
            float[] mix=new float[length]; var library=samples.Value;
            foreach(var note in plan.Sounds)
            {
                token.ThrowIfCancellationRequested();
                int nearest=Math.Max(28,Math.Min(88,note.Midi));float[] sample=library[nearest];
                double ratio=Math.Pow(2,(note.Midi-nearest)/12.0);
                int offset=(int)Math.Round(note.Start*SampleRate);
                int gate=Math.Max(1,(int)(note.Duration*SampleRate));int release=Math.Max(1,(int)Math.Round(note.ReleaseSeconds*SampleRate));
                int frames=Math.Min(sample.Length-1,(int)Math.Ceiling((gate+release)*ratio));
                for(int j=0;j*ratio<frames && offset+j<length;j++)
                {
                    if((j&8191)==0) token.ThrowIfCancellationRequested();
                    double pos=j*ratio;int k=(int)pos;
                    if(k+1>=sample.Length)break;
                    double value=sample[k]+(sample[k+1]-sample[k])*(pos-k);
                    double envelope=j<gate?1:Math.Max(0,1-(j-gate)/(double)release);
                    mix[offset+j]+=(float)(value*envelope*note.Gain);
                }
            }
            // Gentle guitar-only tone shaping. Keep the sample attacks and written
            // timing, reduce low-frequency rumble and soften the brittle top end.
            // In-place processing also applies to older saved readings, without
            // loading another sound bank or changing the separate piano renderer.
            ShapeGuitarTone(mix,token);
            double peak=0;foreach(float v in mix)peak=Math.Max(peak,Math.Abs(v));double gain=peak>.88?.88/peak:1;
            using(var memory=new MemoryStream(44+length*2)) using(var writer=new BinaryWriter(memory))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));writer.Write(36+length*2);writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));writer.Write(16);writer.Write((short)1);writer.Write((short)1);writer.Write(SampleRate);writer.Write(SampleRate*2);writer.Write((short)2);writer.Write((short)16);writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));writer.Write(length*2);
                for(int i=0;i<length;i++){if((i&16383)==0)token.ThrowIfCancellationRequested();writer.Write((short)Math.Max(-32767,Math.Min(32767,Math.Round(mix[i]*gain*32767))));}
                return memory.ToArray();
            }
        }
        private static void ShapeGuitarTone(float[] mix,CancellationToken token)
        {
            double low=0,previous=0,highPass=0;
            double bass=Math.Exp(-2*Math.PI*35/SampleRate);
            double treble=1-Math.Exp(-2*Math.PI*4000/SampleRate);
            for(int i=0;i<mix.Length;i++)
            {
                if((i&8191)==0)token.ThrowIfCancellationRequested();
                double input=mix[i];
                highPass=bass*(highPass+input-previous);previous=input;
                low+=treble*(highPass-low);
                mix[i]=(float)(.65*highPass+.35*low);
            }
        }
        private static Dictionary<int,float[]> LoadSamples()
        {
            var result=new Dictionary<int,float[]>();
            using(var resource=Assembly.GetExecutingAssembly().GetManifestResourceStream("GuitarSamples"))
            using(var packed=new DeflateStream(resource,CompressionMode.Decompress))
            using(var reader=new BinaryReader(packed))
            {
                if(reader.ReadInt32()!=SampleRate)throw new InvalidDataException("Unexpected guitar sample rate.");
                int count=reader.ReadInt32();if(count!=61)throw new InvalidDataException("Incomplete guitar sound library.");
                for(int i=0;i<count;i++)
                {
                    int midi=reader.ReadInt32(),length=reader.ReadInt32();if(length<1||length>SampleRate*6)throw new InvalidDataException("Invalid guitar sample.");
                    float[] sample=new float[length];for(int j=0;j<length;j++)sample[j]=reader.ReadInt16()/32768f;
                    result[midi]=sample;
                }
            }
            return result;
        }
    }
}

namespace AccessibleGuitarTabReader { public static class PitchVibrato {
 public static string Written(System.Xml.XmlNode technical){if(technical==null)return "";foreach(System.Xml.XmlNode mark in technical.SelectNodes("*[local-name()='other-technical']")){string text=mark.InnerText.Trim().ToLowerInvariant();if(text=="wide vibrato"||text=="slight vibrato")return text;if(text=="vibrato")return "slight vibrato";}return "";}
 public static void ApplyXml(AlphaTab.Model.Score score,System.Xml.XmlDocument source){int pi=0;foreach(System.Xml.XmlNode part in source.DocumentElement.SelectNodes("*[local-name()='part']")){if(pi>=score.Tracks.Count)break;var track=score.Tracks[pi++];int bi=0;double divisions=1;foreach(System.Xml.XmlNode measure in part.SelectNodes("*[local-name()='measure']")){double at=0,attack=0;foreach(System.Xml.XmlNode e in measure.ChildNodes){Func<string,double,double> number=(key,fallback)=>{var n=e.SelectSingleNode(key);double result;return n!=null&&Double.TryParse(n.InnerText,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out result)?result:fallback;};if(e.Name=="attributes"){divisions=number("divisions",divisions);continue;}if(e.Name=="backup"){at-=number("duration",0)/divisions;continue;}if(e.Name=="forward"){at+=number("duration",0)/divisions;continue;}if(e.Name!="note")continue;bool chord=e.SelectSingleNode("chord")!=null;if(!chord)attack=at;if(!chord&&e.SelectSingleNode("grace")==null)at+=number("duration",0)/divisions;string kind=Written(e.SelectSingleNode("notations/technical"));if(kind.Length==0)continue;int staff=(int)number("staff",1)-1,voice=((int)number("voice",1)-1)%4;var pitch=e.SelectSingleNode("pitch");if(pitch==null)continue;string name=pitch["step"].InnerText;int alter=pitch["alter"]==null?0:Int32.Parse(pitch["alter"].InnerText);name+=(alter==1?"#":alter==-1?"b":"")+pitch["octave"].InnerText;int midi=ScoreComposer.Pitch(name);foreach(var st in track.Staves)if(st.Index==staff&&bi<st.Bars.Count)foreach(var v in st.Bars[bi].Voices)if(v.Index==voice)foreach(var beat in v.Beats)if(Math.Abs(beat.DisplayStart/960-attack)<.00001)foreach(var note in beat.Notes)if(Math.Round(note.DisplayValue)==midi)note.Vibrato=kind.StartsWith("wide")?AlphaTab.Model.VibratoType.Wide:AlphaTab.Model.VibratoType.Slight;}bi++;}}
 }

 public static double[] Curve(double[] prior,double seconds,string kind){
  if(String.IsNullOrEmpty(kind))return prior;
  int count=Math.Max(4,Math.Min(90000,(int)Math.Ceiling(seconds*50)));double[] curve=new double[(count+1)*2];double amount=kind.IndexOf("wide",StringComparison.OrdinalIgnoreCase)>=0?.45:.18;int cursor=0;
  for(int i=0;i<=count;i++){double f=(double)i/count,basePitch=0;if(prior!=null&&prior.Length>=2){while(cursor+2<prior.Length&&prior[cursor+2]<f)cursor+=2;if(cursor+3<prior.Length){double span=prior[cursor+2]-prior[cursor];basePitch=span<=0?prior[cursor+3]:prior[cursor+1]+(prior[cursor+3]-prior[cursor+1])*(f-prior[cursor])/span;}else basePitch=prior[cursor+1];}double age=f*seconds,fade=Math.Min(1,Math.Min(age/.08,(seconds-age)/.08));curve[2*i]=f;curve[2*i+1]=basePitch+amount*Math.Max(0,fade)*Math.Sin(age*2*Math.PI*5);}
  return curve;
 }
}}
