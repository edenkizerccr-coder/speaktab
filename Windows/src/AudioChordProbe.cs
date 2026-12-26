using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using AccessibleGuitarTabReader;

// Synthetic regression check for the local audio chord analyzer.
internal static class AudioChordProbe
{
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures", false);
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures.2", false);
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures.3", false);
            CheckTransport();
            if (Array.IndexOf(args, "--transport-only") >= 0) return 0;
            int rate = 22050;
            double bpm = 120.0;
            double beat = 60.0 / bpm;
            double bar = 4.0 * beat;
            string[] expected = { "C major", "G major", "A minor", "F major" };
            int[][] midi =
            {
                new[] { 48, 60, 64, 67 },
                new[] { 55, 59, 62, 67 },
                new[] { 57, 60, 64, 69 },
                new[] { 53, 57, 60, 65 }
            };
            int samplesPerBar = (int)Math.Round(bar * rate);
            float[] samples = new float[samplesPerBar * expected.Length];
            for (int b = 0; b < expected.Length; b++)
            {
                for (int n = 0; n < midi[b].Length; n++)
                {
                    double frequency = 440.0 * Math.Pow(2.0, (midi[b][n] - 69) / 12.0);
                    for (int i = 0; i < samplesPerBar; i++)
                    {
                        double t = (double)i / rate;
                        double edge = Math.Min(1.0, Math.Min(i, samplesPerBar - 1 - i) / (0.02 * rate));
                        double value = Math.Sin(2 * Math.PI * frequency * t)
                            + 0.35 * Math.Sin(4 * Math.PI * frequency * t)
                            + 0.15 * Math.Sin(6 * Math.PI * frequency * t);
                        samples[b * samplesPerBar + i] += (float)(0.12 * edge * value);
                    }
                }
            }
            AudioChordAnalysisResult result = AudioChordAnalyzer.AnalyzeSamples(samples, rate, null, CancellationToken.None);
            Console.WriteLine(String.Format(CultureInfo.InvariantCulture, "BPM={0:0.0} Key={1} Measures={2} Segments={3}",
                result.Bpm, result.KeyName, result.Chart.Beats.Count / 4, result.Segments.Count));
            foreach (AudioChordSegment segment in result.Segments)
                Console.WriteLine(String.Format(CultureInfo.InvariantCulture, "  {0:0.00}-{1:0.00} {2}", segment.Start, segment.End, segment.Chord));
            var detected = new List<string>();
            for (int i = 0; i < result.Chart.Beats.Count; i += 4)
                detected.Add(result.Chart.Beats[i].ChordName);
            Console.WriteLine("Detected: " + String.Join(", ", detected.ToArray()));
            Check(Math.Abs(result.Bpm - bpm) <= 8.0, "tempo estimate is close to 120 BPM: " + result.Bpm.ToString("0.0", CultureInfo.InvariantCulture));
            Check(result.KeyRoot == 0 && !result.KeyMinor, "key estimate is C major: " + result.KeyName);
            Check(detected.Count >= 4, "four bars were produced");
            for (int i = 0; i < Math.Min(4, detected.Count); i++)
                Check(detected[i] == expected[i], "bar " + (i + 1) + " is " + expected[i] + ": " + detected[i]);

            // Also verify the WAV reader through a temporary file.
            string path = Path.Combine(Path.GetTempPath(), "speaktab-audio-chord-" + Guid.NewGuid().ToString("N") + ".wav");
            try
            {
                WriteWav(path, samples, rate);
                AudioChordAnalysisResult fromFile = AudioChordAnalyzer.Analyze(path, null, CancellationToken.None);
                Check(fromFile.Segments.Count >= 4, "WAV file analysis finds chord segments");
                Check(String.IsNullOrEmpty(fromFile.Chart.SourceText) == false, "analysis produces source text");
                using (var reader = ReaderProbeSetup.Create())
                {
                    reader.Show();
                    System.Windows.Forms.Application.DoEvents();
                    reader.OpenPath(path);
                    System.Windows.Forms.Application.DoEvents();
                    BeatChart opened = (BeatChart)typeof(ReaderForm)
                        .GetField("beatChart", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                        .GetValue(reader);
                    Check(opened != null && opened.Beats.Count == 16, "Audio file opens as a four-bar chord guide");
                    Check(opened.Beats[0].ChordName == "C major" && opened.Beats[4].ChordName == "G major" &&
                        opened.Beats[8].ChordName == "A minor" && opened.Beats[12].ChordName == "F major",
                        "Opened audio guide keeps the detected chord order");
                    Check(opened.AudioSourcePath == path, "Opened audio guide stores its source path");
                    Check(opened.AudioChordCues != null && opened.AudioChordCues.Count >= 4,
                        "Opened audio guide stores timed chord cues for playback announcements");
                    bool audioReading = (bool)typeof(ReaderForm)
                        .GetMethod("IsAudioSourceReading", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                        .Invoke(reader, null);
                    Check(audioReading, "Reader recognizes the audio-backed chord guide");
                    reader.Close();
                }
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
            var locale = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale", true);
            var select = locale.GetMethod("Select", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            select.Invoke(null, new object[] { "it-IT" });
            try
            {
                AudioChordAnalysisResult italian = AudioChordAnalyzer.AnalyzeSamples(samples, rate, null, CancellationToken.None);
                Check(italian.KeyName == "Do maggiore", "Italian key name: " + italian.KeyName);
                Check(italian.Segments.Exists(delegate(AudioChordSegment segment) { return segment.Chord == "Fa maggiore"; }),
                    "Italian chord names are readable and localized");
                Check(italian.Segments.Exists(delegate(AudioChordSegment segment) { return segment.Chord == "Nessun accordo"; }),
                    "Italian no-chord name is localized");
                Check(AudioChordNames.Display("Bb:maj/5") == "Si bemolle maggiore con il basso in Fa",
                    "Italian slash chord name: " + AudioChordNames.Display("Bb:maj/5"));
                Check(AudioChordNames.Display("C:min/b7") == "Do minore con il basso in Si bemolle",
                    "Italian flat bass chord name: " + AudioChordNames.Display("C:min/b7"));
                Check(AudioChordNames.Display("C:sus4(b7)") == "Do settima sus4",
                    "Italian suspended seventh chord name: " + AudioChordNames.Display("C:sus4(b7)"));
                Check(italian.Chart.SourceText.Contains("Guida agli accordi stimata dall'analisi audio"), "Italian source text");
                Check(italian.Chart.ImportNotice.Contains("Stima dall'analisi audio"), "Italian import notice");
            }
            finally { select.Invoke(null, new object[] { "en-US" }); }
            Check(AudioChordNames.Display("F:maj") == "F major" && AudioChordNames.Display("A:min") == "A minor" &&
                AudioChordNames.Display("Bb:maj/5") == "B flat major with F in the bass" &&
                AudioChordNames.Display("N") == "No chord",
                "English chord names are readable");
            var cueType = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.ReaderStatusBox", true);
            var cue = (System.Windows.Forms.TextBox)Activator.CreateInstance(cueType);
            cue.AccessibleDescription = "Current app status";
            cueType.GetMethod("BeginLiveCues", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public).Invoke(cue, null);
            cueType.GetMethod("Announce", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public).Invoke(cue, new object[] { "C" });
            Check(cue.Text == "C" && cue.AccessibleName == "C" &&
                String.IsNullOrEmpty(cue.AccessibleDescription) &&
                cue.AccessibleRole == System.Windows.Forms.AccessibleRole.Alert,
                "Normal status announcements keep the alert role while live cues hide the status description");
            cueType.GetMethod("EndLiveCues", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public).Invoke(cue, null);
            Check(cue.AccessibleDescription == "Current app status",
                "Stopping playback restores the status description");
            var improvements = typeof(System.Windows.Forms.Form).Assembly.GetType("System.AccessibilityImprovements", true);
            bool level3 = (bool)improvements.GetProperty("Level3",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
                .GetValue(null, null);
            Check(level3, "WinForms .NET 4.8 accessibility live regions are enabled");
            var liveType = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.LiveChordRegion", true);
            var live = (System.Windows.Forms.Label)Activator.CreateInstance(liveType);
            liveType.GetMethod("Announce", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public).Invoke(live, new object[] { "Fa maggiore" });
            Check(live.Text == "Fa maggiore" && live.AccessibleName == "Fa maggiore" &&
                live.AccessibleRole == System.Windows.Forms.AccessibleRole.StaticText &&
                ((System.Windows.Forms.Automation.IAutomationLiveRegion)live).LiveSetting ==
                    System.Windows.Forms.Automation.AutomationLiveSetting.Assertive,
                "Live chord cues use a dedicated assertive live region without an alert role word");
            Console.WriteLine("Audio chord analysis passed.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("FAIL: " + error.GetBaseException().Message);
            return 1;
        }
    }

    private static void CheckTransport()
    {
        var spans = new List<AudioChordSegment> {
            new AudioChordSegment { Start = 0, End = 1200, Chord = "C major" }
        };
        var build = typeof(AudioChordAnalyzer).GetMethod("BuildMeasures", BindingFlags.Static | BindingFlags.NonPublic);
        var measures = (List<ChordMeasure>)build.Invoke(null, new object[] { spans, 1200.0, 0.25, 2.0 });
        Check(measures.Count == 600, "A 20-minute recording at 120 BPM includes all 600 bars");

        string path = Path.Combine(Path.GetTempPath(), "speaktab-transport-" + Guid.NewGuid().ToString("N") + ".wav");
        try
        {
            const int rate = 8000;
            // A deterministic ramp marks frame locations; these samples are never sent to an output device.
            float[] samples = new float[8 * rate];
            for (int i = 0; i < samples.Length; i++) samples[i] = (i % 257) / 512.0f;
            WriteWav(path, samples, rate);
            BeatChart chart = BeatChart.FromMeasures("Recording", measures.GetRange(0, 4));
            chart.AudioFirstDownbeatSeconds = 0.25;
            chart.PlaybackTempos.Add(new PlaybackTempo { Quarter = 0, Bpm = 120 });
            chart.AudioSourcePath = path;
            chart.AudioChordCues.Add(new AudioChordSegment { Start = 0, End = 8, Chord = "C major" });
            chart = SavedReadingStore.Decode(SavedReadingStore.Encode("", new SavedReadingData { Chart = chart })).Chart;
            Check(chart.AudioFirstDownbeatSeconds == 0.25 && chart.AudioChordCues.Count == 1 &&
                chart.AudioSourcePath == path, "Saved readings retain the recording, cues and downbeat offset");

            var decoder = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AudioFileDecoder", true);
            var load = decoder.GetMethod("LoadPcm16");
            object data = load.Invoke(null, new object[] { path, CancellationToken.None });
            var range = data.GetType().GetMethod("PlanRange");
            var blocks = data.GetType().GetMethod("Blocks");
            var loop = (GuitarPlaybackPlan)range.Invoke(data, new object[] { chart, 4, 8 });
            Check(loop.AudioStartSeconds == 2.25 && loop.Duration == 2 && loop.Positions.Count == 4 &&
                loop.Positions[0].Index == 4 && loop.Positions[3].Index == 7 && loop.Positions[3].Seconds == 1.5,
                "A measure loop uses the selected beats, detected downbeat and original tempo");
            var clip = ((IEnumerable<byte[]>)blocks.Invoke(data, new object[] { loop })).SelectMany(block => block).ToArray();
            var source = (byte[])data.GetType().GetField("Pcm16").GetValue(data);
            int first = (int)(loop.AudioStartSeconds * rate) * 2;
            Check(clip.Length == 2 * rate * 2 && clip.SequenceEqual(source.Skip(first).Take(clip.Length)),
                "The loop contains exactly the selected original PCM frames");
            chart.AudioFirstDownbeatSeconds = 0;
            var legacy = SavedReadingStore.Decode(SavedReadingStore.Encode("", new SavedReadingData { Chart = chart })).Chart;
            var legacyPlan = (GuitarPlaybackPlan)range.Invoke(data, new object[] { legacy, 4, -1 });
            Check(legacyPlan.AudioStartSeconds == 2, "An older guide without downbeat metadata uses its saved tempo and zero offset");
            chart.AudioFirstDownbeatSeconds = 0.25;
            var intro = (GuitarPlaybackPlan)range.Invoke(data, new object[] { chart, 0, -1 });
            Check(intro.AudioStartSeconds == 0 && intro.Duration == 8 && intro.Positions[1].Seconds == 0.75,
                "Starting at the first beat preserves the lead-in and follows the detected beat grid");
            var tail = (GuitarPlaybackPlan)range.Invoke(data, new object[] { chart, 15, -1 });
            Check(tail.AudioStartSeconds == 7.75 && tail.Duration == 0.25, "The last selected beat plays through the actual end");
            CheckMusicalPlaybackRange(chart, data);
            using (var canceled = new CancellationTokenSource())
            {
                canceled.Cancel();
                try { load.Invoke(null, new object[] { path, canceled.Token }); throw new Exception("Canceled decode ran"); }
                catch (TargetInvocationException ex)
                {
                    Check(ex.InnerException is OperationCanceledException, "Canceled playback preparation skips decoding");
                }
            }
            // One frame per second gives a small WAV whose header exceeds the duration limit.
            WriteWav(path, new float[1801], 1);
            try { load.Invoke(null, new object[] { path, CancellationToken.None }); throw new Exception("Oversized WAV accepted"); }
            catch (TargetInvocationException ex)
            {
                Check(ex.InnerException is IOException && ex.InnerException.Message.Contains("30-minute"),
                    "Oversized PCM WAV is rejected from its header before starting another decoder");
            }
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    private static void CheckMusicalPlaybackRange(BeatChart chart, object pcm)
    {
        Check(!chart.ShouldSerializeAudioPlaybackStartSeconds() && !chart.ShouldSerializeAudioPlaybackEndSeconds(),
            "A chart without explicit bounds keeps its existing saved format");
        // In this fixture the music occupies [2.25, 5.00) in an eight-second WAV.
        chart.AudioPlaybackStartSeconds = 2.25;
        chart.AudioFirstDownbeatSeconds = 2.25;
        chart.AudioPlaybackEndSeconds = 5;
        chart.AudioChordCues = new List<AudioChordSegment> {
            new AudioChordSegment { Start = 2.25, End = 3.125, Chord = "A major" },
            new AudioChordSegment { Start = 3.125, End = 5, Chord = "D major" }
        };
        var saved = SavedReadingStore.Decode(SavedReadingStore.Encode("", new SavedReadingData { Chart = chart })).Chart;
        Check(saved.AudioPlaybackStartSeconds == 2.25 && saved.AudioPlaybackEndSeconds == 5 &&
            saved.AudioChordCues[1].Start == 3.125, "Saved music bounds and interior cues retain absolute recording time");

        var type = pcm.GetType();
        var range = type.GetMethod("PlanRange");
        var whole = (GuitarPlaybackPlan)range.Invoke(pcm, new object[] { saved, 0, -1 });
        Check(whole.AudioStartSeconds == 2.25 && whole.Duration == 2.75 &&
            whole.Positions.Count == 6 && whole.Positions[0].Seconds == 0 && whole.Positions[5].Seconds == 2.5,
            "First-beat play starts at the music and places no cursor in the trailing speech");
        var actual = ((IEnumerable<byte[]>)type.GetMethod("Blocks").Invoke(pcm, new object[] { whole }))
            .SelectMany(block => block).ToArray();
        var source = (byte[])type.GetField("Pcm16").GetValue(pcm);
        int bytesPerSecond = (int)type.GetField("SampleRate").GetValue(pcm) * (int)type.GetField("Channels").GetValue(pcm) * 2;
        Check(actual.SequenceEqual(source.Skip((int)(2.25 * bytesPerSecond)).Take((int)(2.75 * bytesPerSecond))),
            "Original PCM starts and stops at the saved sample boundaries");

        var firstBar = (GuitarPlaybackPlan)range.Invoke(pcm, new object[] { saved, 0, 4 });
        var transport = type.GetMethod("PlanReading");
        var fromFileStart = (GuitarPlaybackPlan)transport.Invoke(pcm,new object[]{saved,0,-1});
        Check(fromFileStart.AudioStartSeconds==0 && fromFileStart.Duration==5 &&
            fromFileStart.Positions[0].Seconds==2.25 && saved.AudioChordCues[1].Start==3.125,
            "Fresh original playback includes the file lead-in and keeps absolute chord and cursor timing");
        var firstBeatLoop = (GuitarPlaybackPlan)transport.Invoke(pcm,new object[]{saved,0,4});
        Check(firstBeatLoop.AudioStartSeconds==firstBar.AudioStartSeconds && firstBeatLoop.Duration==firstBar.Duration,
            "A loop on the first guide beat uses its musical start rather than replaying the file lead-in");
        var lastBar = (GuitarPlaybackPlan)range.Invoke(pcm, new object[] { saved, 4, 8 });
        Check(firstBar.AudioStartSeconds == 2.25 && firstBar.Duration == 2 &&
            lastBar.AudioStartSeconds == 4.25 && lastBar.Duration == 0.75 && lastBar.Positions.Count == 2,
            "Measure loops seek in source time and stop at the musical end");
        try
        {
            range.Invoke(pcm, new object[] { saved, 6, -1 });
            throw new Exception("A beat after the saved musical end opened for playback");
        }
        catch (TargetInvocationException error)
        {
            Check(error.InnerException is InvalidOperationException, "A beat beyond the saved ending is rejected");
        }
        saved.AudioFirstDownbeatSeconds = 0;
        saved.AudioPlaybackEndSeconds = 0;
        var startOnly = (GuitarPlaybackPlan)range.Invoke(pcm, new object[] { saved, 1, -1 });
        Check(startOnly.AudioStartSeconds == 2.75 && startOnly.Duration == 5.25,
            "A saved start alone anchors the beat grid and leaves the recording end intact");
        saved.AudioPlaybackStartSeconds = 0;
        saved.AudioPlaybackEndSeconds = 12;
        var longEnd = (GuitarPlaybackPlan)range.Invoke(pcm, new object[] { saved, 0, -1 });
        Check(longEnd.AudioStartSeconds == 0 && longEnd.Duration == 8,
            "An end beyond the available audio is capped at the file boundary");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void WriteWav(string path, float[] samples, int rate)
    {
        using (var stream = File.Create(path))
        using (var writer = new BinaryWriter(stream))
        {
            int dataLength = samples.Length * 2;
            writer.Write(Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + dataLength);
            writer.Write(Encoding.ASCII.GetBytes("WAVE"));
            writer.Write(Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(rate);
            writer.Write(rate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(Encoding.ASCII.GetBytes("data"));
            writer.Write(dataLength);
            foreach (float sample in samples)
            {
                double clamped = Math.Max(-1.0, Math.Min(1.0, sample));
                writer.Write((short)Math.Round(clamped * 32767.0));
            }
        }
    }
}
