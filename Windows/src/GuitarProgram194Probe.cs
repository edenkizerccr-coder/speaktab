using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using AccessibleGuitarTabReader;
using MeltySynth;

internal static class GuitarProgram194Probe
{
    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        Console.WriteLine("PASS " + description);
    }

    private static BeatChart ImportedGuitar(int program, string name)
    {
        var song = new GuitarProSong { Title = "Synthetic guitar dynamics", Format = "Guitar Pro" };
        var track = new GuitarProTrack {
            Number = 1, Name = name, InstrumentName = name, PlaybackProgram = program,
            IsStringed = true, StringCount = 6, Tuning = new[] { 64, 59, 55, 50, 45, 40 }
        };
        var measure = new GuitarProMeasure { Number = 1, Numerator = 4, Denominator = 4 };
        for (int i = 0; i < 2; i++)
        {
            var beat = new GuitarProBeat {
                Number = i + 1, VoiceNumber = 1, SourceStaff = "1", StartTicks = 960 * i,
                DurationTicks = 960, BeatPosition = i + 1, StartGain = i == 0 ? .55 : .95,
                EndGain = i == 0 ? .55 : .95, Frets = new[] { 0, -1, -1, -1, -1, -1 }
            };
            beat.Notes.Add(new GuitarProNote { StringNumber = 1, Fret = 0, MidiPitch = 64 });
            measure.Beats.Add(beat);
        }
        track.Measures.Add(measure);
        song.Tracks.Add(track);
        BeatChart chart;
        string reason;
        Check(GuitarProLoader.ConvertToChart(song, 1, out chart, out reason),
            "Synthetic Guitar Pro instrument imports: " + reason);
        return chart;
    }

    private static byte[] ReaderWave(GuitarPlaybackPlan plan, BeatChart chart, SoundFont bank,
        bool original, bool automaticNylon)
    {
        var method = typeof(ReaderForm).GetMethod("RenderReaderPlayback",
            BindingFlags.NonPublic | BindingFlags.Static);
        return (byte[])method.Invoke(null, new object[] {
            plan, chart, bank, false, CancellationToken.None, true, original, automaticNylon
        });
    }

    private static GuitarPlaybackPlan OneNote(double gain)
    {
        var plan = new GuitarPlaybackPlan { Duration = .75 };
        plan.Sounds.Add(new GuitarSound {
            Midi = 64, StringIndex = 0, Start = .03, Duration = .45,
            Gain = gain, MidiProgram = 24, InstrumentName = "Nylon Guitar"
        });
        return plan;
    }

    private static double Rms(byte[] wave, out int peak)
    {
        int channels = BitConverter.ToInt16(wave, 22);
        int from = (int)(.08 * 44100), until = (int)(.30 * 44100);
        double sum = 0;
        peak = 0;
        for (int frame = from; frame < until; frame++)
        {
            int value = BitConverter.ToInt16(wave, 44 + frame * channels * 2);
            peak = Math.Max(peak, Math.Abs(value));
            sum += (double)value * value;
        }
        return Math.Sqrt(sum / (until - from)) / 32768;
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs args) {
                using (var stream = typeof(ReaderForm).Assembly.GetManifestResourceStream(
                    "Embedded." + new AssemblyName(args.Name).Name + ".dll"))
                {
                    if (stream == null) return null;
                    var data = new byte[stream.Length];
                    stream.Read(data, 0, data.Length);
                    return Assembly.Load(data);
                }
            };
            var nylon = ImportedGuitar(24, "Nylon Guitar");
            var steel = ImportedGuitar(25, "Steel Guitar");
            var nylonPlan = GuitarPlayback.Plan(nylon, null, nylon.OpenMidiNotes, 0, 1, 88, false);
            var steelPlan = GuitarPlayback.Plan(steel, null, steel.OpenMidiNotes, 0, 1, 88, false);
            Check(nylonPlan.Sounds.All(sound => sound.MidiProgram == 24) &&
                  steelPlan.Sounds.All(sound => sound.MidiProgram == 25),
                  "Guitar Pro nylon and steel programs remain distinct");
            Check(Math.Abs(nylonPlan.Sounds[0].Gain - .55) < .0001 &&
                  Math.Abs(nylonPlan.Sounds[1].Gain - .95) < .0001,
                  "Guitar Pro soft and strong attacks retain their gain");
            byte[] recorded = ReaderWave(OneNote(.85), nylon, null, false, true);
            Check(BitConverter.ToInt16(recorded, 22) == 1 &&
                  recorded.SequenceEqual(NylonGuitarPlayback.Render(OneNote(.85), CancellationToken.None)),
                  "Automatic nylon uses the recorded classical bank in mono");
            using (var file = File.OpenRead(Path.Combine("assets", "GeneralUser-GS.sf2")))
            {
                var custom = new SoundFont(file);
                byte[] customNylon = ReaderWave(OneNote(.85), nylon, custom, false, false);
                byte[] automaticNylon = ReaderWave(OneNote(.85), nylon, custom, false, true);
                Check(BitConverter.ToInt16(customNylon, 22) == 2 &&
                      !customNylon.SequenceEqual(recorded) && automaticNylon.SequenceEqual(recorded),
                      "Explicit SoundFont remains stereo while automatic bank uses recordings");
                Check(BitConverter.ToInt16(ReaderWave(steelPlan, steel, custom, false, true), 22) == 2,
                      "Automatic steel guitar stays on its supplied SoundFont program");
            }
            byte[] quiet = NylonGuitarPlayback.Render(OneNote(.55), CancellationToken.None);
            byte[] strong = NylonGuitarPlayback.Render(OneNote(.95), CancellationToken.None);
            int quietPeak, strongPeak;
            double quietRms = Rms(quiet, out quietPeak), strongRms = Rms(strong, out strongPeak);
            Check(quietRms > .0005 && strongRms > quietRms * 1.3 &&
                  strongRms < quietRms * 2.3 && strongPeak < 32767,
                  "Recorded nylon has audible, unclipped soft and strong dynamics");
            Console.WriteLine("Nylon RMS soft=" + quietRms.ToString("F5") +
                " strong=" + strongRms.ToString("F5") + " ratio=" +
                (strongRms / quietRms).ToString("F2") + " peak=" + strongPeak);
            string preview = Environment.GetEnvironmentVariable("GUITAR_194_PREVIEW_DIR");
            if (!String.IsNullOrWhiteSpace(preview))
            {
                Directory.CreateDirectory(preview);
                File.WriteAllBytes(Path.Combine(preview, "synthetic-nylon-recorded.wav"),
                    NylonGuitarPlayback.Render(OneNote(.85), CancellationToken.None));
                File.WriteAllBytes(Path.Combine(preview, "synthetic-nylon-soundfont.wav"),
                    MultiInstrumentPlayback.Render(OneNote(.85), nylon, CancellationToken.None,
                        stereo: true));
            }
            var countIn = new GuitarPlaybackPlan { Duration = .5 };
            countIn.Sounds.Add(new GuitarSound { IsCountIn = true, Midi = 88, Start = .1, Duration = .1 });
            int countPeak;
            Check(Rms(NylonGuitarPlayback.Render(countIn, CancellationToken.None), out countPeak) > .0001,
                  "Count-in remains audible with recorded nylon");
            Console.WriteLine("Guitar program and sample checks passed.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
