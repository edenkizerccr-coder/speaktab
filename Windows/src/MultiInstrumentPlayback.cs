using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using MeltySynth;

namespace AccessibleGuitarTabReader
{
    // Offline playback for score parts using built-in or selected instrument samples.
    // Score reading never depends on this sound bank being present.
    public static class MultiInstrumentPlayback
    {
        private const int SampleRate = 44100;
        private const int BlockFrames = 2048;
        private static readonly Lazy<SoundFont> soundFont = new Lazy<SoundFont>(LoadSoundFont, true);

        private sealed class SoundChoice
        {
            public int Program;
            public int Bank;
            public bool Drums;
            public int StringLane = -1;
            public string Label;
            public string Key { get { return (Drums ? "D" : "P") + Bank.ToString(CultureInfo.InvariantCulture) + ":" + Program.ToString(CultureInfo.InvariantCulture) + (StringLane < 0 ? "" : "/" + StringLane); } }
        }

        private sealed class MidiEvent
        {
            public int Sample;
            public int Order;
            public int Channel;
            public int Command;
            public int Data1;
            public int Data2;
        }

        public static bool TryGetSoundName(BeatChart chart, out string soundName)
        {
            soundName = String.Empty;
            if (chart == null) return false;
            string chosenSound=PlaybackSoundSettings.Override(chart);
            if(chosenSound.Length>0){SoundChoice assigned;if(!TryChoose(chosenSound,chosenSound=="Drum kit",-1,out assigned))return false;soundName=assigned.Label;return true;}
            var first = chart.Beats.SelectMany(b => b.PlaybackNotes).FirstOrDefault();
            string identity = first != null && !String.IsNullOrWhiteSpace(first.SourceInstrumentName)
                ? first.SourceInstrumentName : chart.SourceInstrumentName;
            if (String.IsNullOrWhiteSpace(identity)) identity = chart.SelectedPartName;
            SoundChoice choice;
            if (!TryChoose(identity, first != null && first.IsPercussion, first == null ? -1 : first.MidiProgram, out choice)) return false;
            soundName = choice.Label;
            return true;
        }

        public static byte[] Render(GuitarPlaybackPlan plan, BeatChart chart, CancellationToken token, SoundFont customBank = null, bool stereo = false)
        {
            return Render(plan, chart, token, customBank, stereo, false);
        }

        internal static byte[] Render(GuitarPlaybackPlan plan, BeatChart chart, CancellationToken token,
            SoundFont customBank, bool stereo, bool useDefaultProgram)
        {
            var blocks = PcmBlocks(plan, chart, token, customBank, stereo, useDefaultProgram);
            PlaybackLimits.CheckRender(plan);
            short channels = stereo ? (short)2 : (short)1;
            short blockAlign = (short)(channels * sizeof(short));
            int dataSize = checked((int)Math.Ceiling(plan.Duration * SampleRate) * blockAlign);
            byte[] wave = new byte[44 + dataSize];
            using (var memory = new MemoryStream(wave))
            using (var writer = new BinaryWriter(memory))
            {
                writer.Write(Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + dataSize);
                writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16); writer.Write((short)1); writer.Write(channels);
                writer.Write(SampleRate); writer.Write(SampleRate * blockAlign);
                writer.Write(blockAlign); writer.Write((short)16);
                writer.Write(Encoding.ASCII.GetBytes("data"));
                writer.Write(dataSize);
                foreach (var block in blocks) writer.Write(block);
            }
            return wave;
        }

        internal static IEnumerable<byte[]> PcmBlocks(GuitarPlaybackPlan plan, BeatChart chart, CancellationToken token,
            SoundFont customBank, bool stereo, bool useDefaultProgram)
        {
            if (plan == null) throw new ArgumentNullException("plan");
            if (chart == null) throw new ArgumentNullException("chart");
            token.ThrowIfCancellationRequested();
            PlaybackLimits.CheckRender(plan);
            int frameCount = checked((int)Math.Ceiling(plan.Duration * SampleRate));
            var choiceBySound = new Dictionary<GuitarSound, SoundChoice>();
            var sounds = JoinLegatoSlides(plan.Sounds);
            var curvedStrings = new HashSet<int>(sounds.Where(s => (s.PitchCurve != null && s.PitchCurve.Length >= 2) || Math.Abs(s.EndGainRatio-1)>.0001).Select(s => s.StringIndex));
            foreach (GuitarSound sound in sounds)
            {
                SoundChoice choice;
                string identity = String.IsNullOrWhiteSpace(sound.InstrumentName)
                    ? (String.IsNullOrWhiteSpace(chart.SourceInstrumentName) ? chart.SelectedPartName : chart.SourceInstrumentName)
                    : sound.InstrumentName;
                string assignedSound = sound.MidiProgram == 31 && sound.StringIndex >= 0 ? "" : PlaybackSoundSettings.Override(chart);
                if(assignedSound.Length>0&&!sound.IsCountIn)identity=assignedSound;
                bool drums = sound.IsCountIn || (assignedSound.Length > 0 ? assignedSound == "Drum kit" : sound.IsPercussion);
                int program = assignedSound.Length > 0 && !sound.IsCountIn ? -1 : sound.MidiProgram;
                if (!TryChoose(identity, drums, program, out choice) &&
                    !(sound.StringIndex >= 0 && TryChoose("Acoustic guitar", drums, program, out choice)) &&
                    !(useDefaultProgram && TryChoose("Piano", false, 0, out choice)))
                    throw new NotSupportedException("No instrument sound is assigned for " +
                        (String.IsNullOrWhiteSpace(identity) ? "this score part" : identity.Trim()) +
                        ". The written score remains readable.");
                if (!choice.Drums && sound.StringIndex >= 0 && curvedStrings.Contains(sound.StringIndex)) choice.StringLane = sound.StringIndex;
                else if(!choice.Drums && ((sound.PitchCurve!=null && sound.PitchCurve.Length>0)||Math.Abs(sound.EndGainRatio-1)>.0001)){int lane=6;while(choiceBySound.Any(pair=>pair.Value.StringLane==lane && pair.Key.Start<sound.Start+sound.Duration && sound.Start<pair.Key.Start+pair.Key.Duration))lane++;choice.StringLane=lane;}
                choiceBySound.Add(sound, choice);
            }
            token.ThrowIfCancellationRequested();
            var settings = new SynthesizerSettings(SampleRate);
            settings.MaximumPolyphony = 96;
            var synthesizer = new Synthesizer(customBank ?? soundFont.Value, settings);
            var channelByChoice = new Dictionary<string, int>(StringComparer.Ordinal);
            int nextChannel = 0;
            foreach (var entry in choiceBySound)
            {
                if (entry.Key.MidiChannel >= 0) continue;
                SoundChoice choice = entry.Value;
                if (channelByChoice.ContainsKey(choice.Key)) continue;
                if (choice.Drums) { channelByChoice.Add(choice.Key, 9); continue; }
                while (nextChannel == 9) nextChannel++;
                if (nextChannel >= 16) throw new NotSupportedException("This preview has more instrument sounds than the synthesizer can play together.");
                channelByChoice.Add(choice.Key, nextChannel);
                synthesizer.ProcessMidiMessage(nextChannel, 0xB0, 0, choice.Bank);
                synthesizer.ProcessMidiMessage(nextChannel, 0xC0, choice.Program, 0);
                if (choice.StringLane >= 0) {
                    synthesizer.ProcessMidiMessage(nextChannel,0xB0,101,0);
                    synthesizer.ProcessMidiMessage(nextChannel,0xB0,100,0);
                    synthesizer.ProcessMidiMessage(nextChannel,0xB0,6,24);
                    synthesizer.ProcessMidiMessage(nextChannel,0xB0,38,0);
                    synthesizer.ProcessMidiMessage(nextChannel,0xB0,101,127);
                    synthesizer.ProcessMidiMessage(nextChannel,0xB0,100,127);
                }
                nextChannel++;
            }
            var events = new List<MidiEvent>();
            foreach (GuitarSound sound in sounds)
            {
                if (sound.Midi < 0 || sound.Midi > 127 || sound.Gain<=0) continue;
                SoundChoice choice = choiceBySound[sound];
                int channel = sound.MidiChannel >= 0 ? (choice.Drums ? 9 : sound.MidiChannel) : channelByChoice[choice.Key];
                int pitch = sound.IsCountIn ? (sound.Midi == 88 ? 37 : 42) : sound.Midi;
                int on = Math.Max(0, Math.Min(frameCount - 1, (int)Math.Round(sound.Start * SampleRate)));
                int off = Math.Max(on + 1, Math.Min(frameCount - 1,
                    (int)Math.Round((sound.Start + Math.Max(.01, sound.Duration)) * SampleRate)));
                if (sound.MidiChannel >= 0 && !choice.Drums)
                {
                    events.Add(new MidiEvent { Sample = on, Order = 2, Channel = channel, Command = 0xB0, Data1 = 0, Data2 = choice.Bank });
                    events.Add(new MidiEvent { Sample = on, Order = 3, Channel = channel, Command = 0xC0, Data1 = choice.Program });
                }
                if (choice.StringLane >= 0) AddPitchEvents(events, sound.PitchCurve, channel, on, off);
                double peakRatio=Math.Max(1,sound.EndGainRatio);
                if(choice.StringLane>=0) {
                    int steps=Math.Abs(sound.EndGainRatio-1)<.0001?1:Math.Min(64,Math.Max(2,(off-on)/441));
                    for(int j=0;j<steps;j++) {
                        double fraction=steps==1?0:(double)j/(steps-1);
                        int level=(int)Math.Round(127*(1+(sound.EndGainRatio-1)*fraction)/peakRatio);
                        events.Add(new MidiEvent{Sample=on+(int)((off-on-1)*fraction),Order=2,Channel=channel,Command=0xB0,Data1=11,Data2=Math.Max(0,Math.Min(127,level))});
                    }
                }
                int velocity = Math.Max(1, Math.Min(127, (int)Math.Round(100 * sound.Gain * peakRatio)));
                events.Add(new MidiEvent { Sample = on, Order = 4, Channel = channel, Command = 0x90, Data1 = pitch, Data2 = velocity });
                events.Add(new MidiEvent { Sample = off, Order = 1, Channel = channel, Command = 0x80, Data1 = pitch });
            }
            AddPedalEvents(events, plan, chart, channelByChoice, frameCount);
            events.Sort((a, b) => a.Sample != b.Sample ? a.Sample.CompareTo(b.Sample) : a.Order.CompareTo(b.Order));

            int blockAlign = stereo ? 4 : 2;
            int outputFrames = SampleRate / 10;
            using (var memory = new MemoryStream(outputFrames * blockAlign))
            using (var writer = new BinaryWriter(memory))
            {
                int cursor = 0, eventIndex = 0;
                while (cursor < frameCount)
                {
                    token.ThrowIfCancellationRequested();
                    while (eventIndex < events.Count && events[eventIndex].Sample <= cursor)
                    {
                        MidiEvent e = events[eventIndex++];
                        synthesizer.ProcessMidiMessage(e.Channel, e.Command, e.Data1, e.Data2);
                    }
                    int untilEvent = eventIndex < events.Count ? events[eventIndex].Sample - cursor : frameCount - cursor;
                    int count = Math.Min(outputFrames - cursor % outputFrames,
                        Math.Min(BlockFrames, Math.Min(frameCount - cursor, untilEvent)));
                    if (count <= 0) continue;
                    var left = new float[count];
                    var right = new float[count];
                    NetFrameworkArrayRenderer.Render(synthesizer, left, right);
                    for (int i = 0; i < count; i++)
                    {
                        if (stereo)
                        {
                            writer.Write(ToPcm(left[i] * 2));
                            writer.Write(ToPcm(right[i] * 2));
                        }
                        else writer.Write(ToPcm((left[i] + right[i]) * 1.4));
                    }
                    cursor += count;
                    if (cursor % outputFrames == 0)
                    {
                        yield return memory.ToArray();
                        memory.SetLength(0);
                    }
                }
                if (memory.Length > 0) yield return memory.ToArray();
            }
        }

        private static short ToPcm(double value)
        {
            return (short)Math.Max(-32767, Math.Min(32767, Math.Round(value * 32767)));
        }

        private static List<GuitarSound> JoinLegatoSlides(List<GuitarSound> source)
        {
            if (!source.Any(n=>n.LegatoTarget>=0)) return source;
            var result=new List<GuitarSound>();
            var last=new Dictionary<string,GuitarSound>();
            foreach(var raw in source.OrderBy(n=>n.Start)) {
                var n=raw.Copy(); GuitarSound prev;
                if(n.StringIndex>=0 && last.TryGetValue(n.SourceLane+"/"+n.StringIndex,out prev) && prev.LegatoTarget==n.Midi && prev.MidiProgram==n.MidiProgram && Math.Abs(prev.Start+prev.Duration-n.Start)<.04 && prev.PitchCurve!=null) {
                    double before=n.Start-prev.Start,total=before+n.Duration;
                    if(before>0 && total>0) {
                        var curve=new List<double>();
                        for(int i=0;i+1<prev.PitchCurve.Length;i+=2){curve.Add(prev.PitchCurve[i]*before/total);curve.Add(prev.PitchCurve[i+1]);}
                        if(n.PitchCurve!=null)for(int i=0;i+1<n.PitchCurve.Length;i+=2){curve.Add((before+n.PitchCurve[i]*n.Duration)/total);curve.Add(n.Midi-prev.Midi+n.PitchCurve[i+1]);}
                        prev.PitchCurve=curve.ToArray();prev.Duration=total;prev.LegatoTarget=n.LegatoTarget;continue;
                    }
                }
                result.Add(n);if(n.StringIndex>=0)last[n.SourceLane+"/"+n.StringIndex]=n;
            }
            return result;
        }
        private static void AddPitchEvents(List<MidiEvent> events, double[] curve, int channel, int on, int off)
        {
            double previousPitch = curve != null && curve.Length >= 2 && curve[0] == 0 ? curve[1] : 0;
            int previousTime = on;
            AddPitchEvent(events, channel, on, previousPitch);
            if (curve == null) return;
            for (int i = 0; i+1 < curve.Length; i+=2) {
                int end = Math.Max(previousTime,Math.Min(off-1,on+(int)Math.Round((off-on)*curve[i])));
                double pitch = curve[i+1];
                if (pitch != previousPitch) {
                    int steps = Math.Max(1,Math.Min(96,(end-previousTime)/220));
                    for(int j=1;j<=steps;j++) AddPitchEvent(events,channel,previousTime+(end-previousTime)*j/steps,previousPitch+(pitch-previousPitch)*j/steps);
                }
                previousTime=end;previousPitch=pitch;
            }
        }
        private static void AddPitchEvent(List<MidiEvent> events,int channel,int sample,double semitones)
        {
            int value=Math.Max(0,Math.Min(16383,8192+(int)Math.Round(semitones*8192/24.0)));
            events.Add(new MidiEvent{Sample=sample, Order=2, Channel=channel, Command=0xE0, Data1=value&127, Data2=value>>7});
        }
        private static void AddPedalEvents(List<MidiEvent> events, GuitarPlaybackPlan plan,
            BeatChart chart, Dictionary<string, int> channels, int frameCount)
        {
            if (chart.PlaybackPedals == null || chart.PlaybackPedals.Count == 0) return;
            foreach (TimedPedalEvent pedal in PedalPlayback.Timeline(plan, chart))
            {
                int sample = Math.Max(0, Math.Min(frameCount - 1,
                    (int)Math.Round(pedal.Seconds * SampleRate)));
                string type = pedal.Type;
                int controller = pedal.Controller;
                foreach (int channel in channels.Values.Distinct().Where(c => c != 9))
                {
                    if (type == "start" || type == "resume" || type == "sostenuto")
                        events.Add(new MidiEvent { Sample = sample, Order = 0, Channel = channel, Command = 0xB0, Data1 = controller, Data2 = 127 });
                    else if (type == "stop" || type == "discontinue")
                        events.Add(new MidiEvent { Sample = sample, Order = 2, Channel = channel, Command = 0xB0, Data1 = controller, Data2 = 0 });
                    else if (type == "change")
                    {
                        events.Add(new MidiEvent { Sample = sample, Order = 0, Channel = channel, Command = 0xB0, Data1 = controller, Data2 = 0 });
                        events.Add(new MidiEvent { Sample = Math.Min(frameCount - 1, sample + 1), Order = 2, Channel = channel, Command = 0xB0, Data1 = controller, Data2 = 127 });
                    }
                }
            }
        }

        internal static SoundFont OpenSoundFont(string path)
        {
            using (var stream = File.OpenRead(path))
                return new SoundFont(stream);
        }

        private static SoundFont LoadSoundFont()
        {
            using (Stream resource = typeof(MultiInstrumentPlayback).Assembly.GetManifestResourceStream("GeneralUserGS"))
            {
                if (resource == null) throw new InvalidDataException("The offline instrument sound library is missing.");
                return new SoundFont(resource);
            }
        }

        internal static readonly string[] ElectricGuitars = { "Jazz electric guitar", "Clean electric guitar", "Muted electric guitar", "Overdriven electric guitar", "Distorted electric guitar" };
        internal static string ElectricGuitarName(int program)
        {
            return program >= 26 && program <= 30 ? ElectricGuitars[program - 26] : String.Empty;
        }

        internal static int MidiProgramFor(string instrument, int sourceProgram)
        {
            if (sourceProgram >= 0 && sourceProgram <= 127) return sourceProgram;
            SoundChoice choice;
            return TryChoose(instrument, false, -1, out choice) ? choice.Program : 0;
        }

        // The optional recorded guitar bank contains steel-string attacks. Keep
        // an imported nylon guitar on its supplied SoundFont program instead.
        internal static bool UseOriginalGuitarSamples(BeatChart chart, bool originalGuitar, bool customBank)
        {
            if (!originalGuitar || customBank) return false;
            if (chart == null) return true;
            if (chart.IsMidiImport || PlaybackSoundSettings.Instrument(chart) != "Guitar") return false;
            if (PlaybackSoundSettings.Override(chart) == "Guitar") return true;
            var notes = chart.Beats.SelectMany(beat => beat.PlaybackNotes).ToList();
            if (notes.Any(note => note.MidiProgram == 24)) return false;
            if (notes.Any(note => note.MidiProgram == 25)) return true;
            string name = notes.Select(note => note.SourceInstrumentName).FirstOrDefault(value => !String.IsNullOrWhiteSpace(value));
            if (String.IsNullOrWhiteSpace(name)) name = chart.SourceInstrumentName;
            if (String.IsNullOrWhiteSpace(name)) name = chart.SelectedPartName;
            name = (name ?? String.Empty).ToLowerInvariant();
            return !name.Contains("nylon") && !name.Contains("classical guitar");
        }

        internal static bool UseRecordedNylonSamples(BeatChart chart, bool automaticBank)
        {
            if (!automaticBank || chart == null || chart.IsMidiImport ||
                PlaybackSoundSettings.Override(chart).Length > 0) return false;
            var notes = chart.Beats.SelectMany(beat => beat.PlaybackNotes).ToList();
            if (notes.Count == 0 || notes.Any(note => note.IsPercussion || note.MidiProgram == 31 ||
                note.MidiProgram >= 0 && note.MidiProgram != 24 ||
                note.PitchCurve != null && note.PitchCurve.Length > 0)) return false;
            if (notes.Any(note => note.MidiProgram == 24)) return true;
            string name = notes.Select(note => note.SourceInstrumentName).FirstOrDefault(value => !String.IsNullOrWhiteSpace(value));
            if (String.IsNullOrWhiteSpace(name)) name = chart.SourceInstrumentName;
            if (String.IsNullOrWhiteSpace(name)) name = chart.SelectedPartName;
            name = (name ?? String.Empty).ToLowerInvariant();
            return name.Contains("guitar") && (name.Contains("nylon") || name.Contains("classical"));
        }

        private static bool TryChoose(string instrument, bool percussion, int sourceProgram, out SoundChoice choice)
        {
            string name = (instrument ?? String.Empty).Trim().ToLowerInvariant();
            bool voiceLabel = name.Contains("singstimme") || name.Contains("voice") || name.Contains("vocal") ||
                name.Contains("singer") || name.Contains("choir") || name == "soprano" || name == "alto" ||
                name == "tenor" || name == "baritone";
            bool tunedSteelDrums = name.Contains("steel drum");
            bool drums = percussion || (!tunedSteelDrums && (name.Contains("drum") || name.Contains("cymbal") ||
                name.Contains("hi-hat") || name.Contains("untuned percussion") || name.Contains("drumset")));
            int patch = sourceProgram >= 0 && sourceProgram <= 127 ? sourceProgram : -1;
            string label = String.Empty;
            int electric = Array.FindIndex(ElectricGuitars, s => String.Equals(s, instrument, StringComparison.OrdinalIgnoreCase));
            int bank = 0;
            if (drums) { patch = 0; label = "Drum kit"; }
            else if (name.Contains("ukulele") || name == "uke") { patch = 24; bank = 8; label = "Ukulele"; }
            else if (electric >= 0) { patch = 26 + electric; label = ElectricGuitars[electric]; }
            else if (ElectricGuitarName(patch).Length > 0) label = ElectricGuitarName(patch);
            else if (voiceLabel) { patch = 52; label = "Wordless ah choir"; }
            else if (patch >= 0) label = String.IsNullOrWhiteSpace(instrument) ? "Source MIDI program " + (patch + 1) : instrument.Trim();
            else if (name.Contains("bassoon")) { patch = 70; label = "Bassoon"; }
            else if (name.Contains("bass clarinet")) { patch = 71; label = "Bass clarinet"; }
            else if (name.Contains("clarinet")) { patch = 71; label = "Clarinet"; }
            else if (name.Contains("recorder")) { patch = 74; label = "Recorder"; }
            else if (name.Contains("piccolo")) { patch = 72; label = "Piccolo"; }
            else if (name.Contains("flute")) { patch = 73; label = "Flute"; }
            else if (name.Contains("oboe")) { patch = 68; label = "Oboe"; }
            else if (name.Contains("english horn")) { patch = 69; label = "English horn"; }
            else if (name.Contains("sax")) { patch = name.Contains("soprano") ? 64 : name.Contains("tenor") ? 66 : name.Contains("baritone") ? 67 : 65; label = "Saxophone"; }
            else if (name.Contains("violin")) { patch = 40; label = "Violin"; }
            else if (name.Contains("viola")) { patch = 41; label = "Viola"; }
            else if (name.Contains("cello") || name.Contains("violoncello")) { patch = 42; label = "Cello"; }
            else if (name.Contains("double bass") || name.Contains("contrabass") || name.Contains("string bass")) { patch = 43; label = "Double bass"; }
            else if (name.Contains("string ensemble") || name.Contains("orchestral string")) { patch = 48; label = "String ensemble"; }
            else if (name.Contains("timpani")) { patch = 47; label = "Timpani"; }
            else if (name.Contains("harp")) { patch = 46; label = "Harp"; }
            else if (name.Contains("trumpet")) { patch = 56; label = "Trumpet"; }
            else if (name.Contains("trombone")) { patch = 57; label = "Trombone"; }
            else if (name.Contains("french horn") || name.Contains("horn in") ||
                name.StartsWith("f horn") || name == "horn") { patch = 60; label = "French horn"; }
            else if (name.Contains("tuba")) { patch = 58; label = "Tuba"; }
            else if (name.Contains("harmonica") || name.Contains("mouth organ")) { patch = 22; label = "Harmonica"; }
            else if (name.Contains("organ")) { patch = 19; label = "Organ"; }
            else if (name.Contains("accordion")) { patch = 21; label = "Accordion"; }
            else if (name.Contains("banjo")) { patch = 105; label = "Banjo"; }
            
            else if (name.Contains("acoustic bass")) { patch = 32; label = "Acoustic bass"; }
            else if (name.Contains("electric bass") || name == "bass") { patch = 33; label = "Bass guitar"; }
            else if (name.Contains("marimba")) { patch = 12; label = "Marimba"; }
            else if (name.Contains("xylophone")) { patch = 13; label = "Xylophone"; }
            else if (name.Contains("glockenspiel")) { patch = 9; label = "Glockenspiel"; }
            else if (name.Contains("vibraphone")) { patch = 11; label = "Vibraphone"; }
            else if (name.Contains("tubular bell")) { patch = 14; label = "Tubular bells"; }
            else if (name.Contains("steel drum")) { patch = 114; label = "Steel drums"; }
            else if (name.Contains("piano") || name.Contains("keyboard")) { patch = 0; label = "Piano"; }
            else if (name.Contains("guitar") && (name.Contains("nylon") || name.Contains("classical"))) { patch = 24; label = "Nylon acoustic guitar"; }
            else if (name.Contains("guitar")) { patch = 25; label = "Acoustic guitar"; }
            if (patch < 0) { choice = null; return false; }
            choice = new SoundChoice { Program = patch, Bank = bank, Drums = drums, Label = label };
            return true;
        }
    }
}
