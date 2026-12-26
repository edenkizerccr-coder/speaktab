using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using AccessibleGuitarTabReader;

// Synthetic regression check for the local audio chord analyzer.
internal static class AudioChordProbe
{
    [STAThread]
    private static int Main()
    {
        try
        {
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures", false);
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures.2", false);
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures.3", false);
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
