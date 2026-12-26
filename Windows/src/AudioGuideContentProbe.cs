using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using AccessibleGuitarTabReader;

// Synthetic fixtures only. Exercise the same chart and saved-reading objects as the reader.
internal static class AudioGuideContentProbe
{
    private const int Rate = 22050;
    private static readonly Assembly App = typeof(AudioChordAnalyzer).Assembly;

    [STAThread]
    private static int Main()
    {
        try
        {
            InternalMethod("AppLocale", "Select").Invoke(null, new object[] { "en-US" });
            CheckPracticeChart();
            CheckChangeOnlyText();
            CheckTimedLyrics();
            CheckGapReview();
            Console.WriteLine("Audio practice chart, lyrics, and gap review passed.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("FAIL: " + error.GetBaseException().Message);
            return 1;
        }
    }

    private static MethodInfo InternalMethod(string type, string name)
    {
        Type owner = App.GetType("AccessibleGuitarTabReader." + type, true);
        MethodInfo method = owner.GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static);
        if (method == null) throw new MissingMethodException(owner.FullName, name);
        return method;
    }

    private static void Check(bool condition, string description)
    {
        if (!condition) throw new InvalidOperationException(description);
    }

    private static bool Near(double value, double expected)
    {
        return Math.Abs(value - expected) < 0.00001;
    }

    private static AudioChordSegment Span(double start, double end, string chord)
    {
        return new AudioChordSegment { Start = start, End = end, Chord = chord };
    }

    private static List<AudioChordSegment> Fixture()
    {
        return new List<AudioChordSegment> {
            Span(0, 2, "No chord"), Span(2, 3, "A major"), Span(3, 4, "D minor"),
            Span(4, 5, "No chord"), Span(5, 6.5, "E major"), Span(6.5, 12, "No chord")
        };
    }

    private static BeatChart Build(List<AudioLyricCue> lyrics, bool explicitTiming, List<AudioChordSegment> spans = null)
    {
        return (BeatChart)InternalMethod("AudioChordAnalyzer", "BuildPracticeChart").Invoke(null,
            new object[] { spans ?? Fixture(), lyrics, explicitTiming, 12.0, 0.0, 120.0, "A major", "Synthetic guide" });
    }

    private static string BeatText(BeatStep step)
    {
        return step.ChordName + " " + step.SpokenText + " " + step.Detail;
    }

    private static bool MarkedBreak(BeatStep step)
    {
        string text = BeatText(step).ToLowerInvariant();
        return new[] { "no chord", "unclear", "unresolved", "uncertain", "rest", "unaccompanied", "not identified", "unidentified" }
            .Any(text.Contains);
    }

    private static void CheckPracticeChart()
    {
        var line = new AudioLyricCue { Start = 2.05, End = 2.90, Text = "copper silver glimmers" };
        line.Words.Add(new AudioLyricWord { Start = 2.05, End = 2.17, Text = "copper" });
        line.Words.Add(new AudioLyricWord { Start = 2.17, End = 2.42, Text = "silver" });
        line.Words.Add(new AudioLyricWord { Start = 2.55, End = 2.85, Text = "glimmers" });
        var raw = Fixture();
        var chart = Build(new List<AudioLyricCue> { line }, false, raw);
        Check(Near(chart.AudioPlaybackStartSeconds, 2) && Near(chart.AudioPlaybackEndSeconds, 6.5),
            "Leading and trailing unknown passages must be outside the practice playback range.");
        Check(chart.Beats.Count == 9 && chart.Beats[0].Bar == 1 && chart.Beats[0].Beat == 1 &&
            chart.Beats[0].ChordName == "A major", "The first playable chord must appear at the first position.");
        Check(chart.Beats[8].Bar == 3 && chart.Beats[8].Beat == 1 && chart.Beats[8].ChordName == "E major",
            "A partial final measure must end at its last playable beat.");
        var change = chart.Beats.Single(s => s.Bar == 1 && s.Beat == 3);
        Check(change.ChordName == "D minor" && change.IsChange,
            "A change half way through a measure must appear at its actual beat.");
        string context = "Chord unclear. Last clear chord was D minor";
        var gap = chart.Beats.Single(s => s.Bar == 2 && s.Beat == 1);
        Check(gap.ChordName == context && !gap.IsChange && String.IsNullOrEmpty(chart.Beats[3].NextChordName) &&
            chart.AudioChordCues.Single(s => Near(s.Start, 4)).Chord == context && raw[3].Chord == "No chord",
            "An interior gap must describe the last clear chord for both reading and playback without changing the raw result.");
        Check(chart.Beats.All(s => !String.IsNullOrWhiteSpace(s.ChordName) || MarkedBreak(s) ||
            !String.IsNullOrWhiteSpace(s.LyricCue)), "Every navigable beat must identify its content.");

        var saved = SavedReadingStore.Decode(SavedReadingStore.Encode("Synthetic guide",
            new SavedReadingData { Chart = chart })).Chart;
        Check(Near(saved.AudioPlaybackStartSeconds, 2) && Near(saved.AudioPlaybackEndSeconds, 6.5),
            "Reopening must retain the recording playback bounds.");
        Check(saved.Beats.Count == chart.Beats.Count && saved.Beats.Select(s => s.ChordName)
            .SequenceEqual(chart.Beats.Select(s => s.ChordName)), "Reopening must retain the beatwise chord chart.");
        Check(saved.AudioChordCues.Single(s => Near(s.Start, 4)).Chord == context && !saved.Beats[4].IsChange,
            "Reopening must preserve gap context without inventing a chord change.");
        var cue = saved.AudioLyricCues.Single();
        Check(Near(cue.Start, line.Start) && Near(cue.End, line.End) && cue.Text == line.Text &&
            cue.Words.Count == 3 && Near(cue.Words[1].Start, 2.17) && Near(cue.Words[1].End, 2.42),
            "Saved readings must preserve absolute lyric and word times.");
        var first = saved.Beats[0];
        Check(first.LyricText.Contains(line.Text) && first.LyricCue.Contains("copper silver") &&
            !first.LyricCue.Contains("glimmers") && saved.Beats[1].LyricCue.Contains("glimmers"),
            "Two words within one beat and a word on the next beat must stay at their own positions.");
    }

    private static void CheckChangeOnlyText()
    {
        var cue = new AudioLyricCue { Start=2.05, End=4.8, Text="silver turn turn" };
        cue.Words.Add(new AudioLyricWord { Start=2.05, End=3.15, Text="silver" });
        cue.Words.Add(new AudioLyricWord { Start=3.2, End=3.4, Text="turn" });
        cue.Words.Add(new AudioLyricWord { Start=3.7, End=4.2, Text="turn" });
        var line = new AudioLyricCue { Start=5, End=6.9, Text="the lantern glows" };
        var spans = new List<AudioChordSegment> { Span(0,2,"No chord"), Span(2,3.5,"A major"),
            Span(3.5,4.5,"No chord"), Span(4.5,6.5,"A major"), Span(6.5,8,"E major") };
        var chart = Build(new List<AudioLyricCue> {cue,line},false,spans);
        var content = chart.SourceText.Substring(chart.SourceText.IndexOf("Measure 1.",StringComparison.Ordinal));
        Check(content.Split(new[]{"A major"},StringSplitOptions.None).Length-1==1 &&
            content.Split(new[]{"E major"},StringSplitOptions.None).Length-1==1 &&
            content.IndexOf("unclear",StringComparison.OrdinalIgnoreCase)<0,
            "Source view names only actual changes across bar lines and unresolved spans.");
        Check(content.Split(new[]{"silver"},StringSplitOptions.None).Length-1==1 &&
            content.Split(new[]{"turn"},StringSplitOptions.None).Length-1==2 &&
            content.Split(new[]{"the lantern glows"},StringSplitOptions.None).Length-1==1,
            "Source view retains two true word attacks but never repeats a held word or an untimed line.");
        Check(!System.Text.RegularExpressions.Regex.IsMatch(content,
            @"(?i)\bBeat\s+\d+\.\s*(?=(?:Beat|Measure)\s+\d+\.|$)"),
            "Every generated beat heading has a real chord or lyric before the next position");
        Check(chart.Beats[4].SpokenText.IndexOf("A major",StringComparison.Ordinal)<0 &&
            !chart.Beats[4].SpokenText.Contains("unclear") &&
            chart.Beats.Where(b=>b.SpokenText.Contains("A major")).Count()==1,
            "Saved spoken beat descriptions omit carried chords and uncertainty labels.");
        var sparse = Build(new List<AudioLyricCue>(),false,new List<AudioChordSegment> {
            Span(0,7,"A major"), Span(7,10,"G major")
        });
        string sparseSource = sparse.SourceText;
        Check(sparse.Beats.Count==20 && !sparseSource.Contains("Measure 2.") &&
            !sparseSource.Contains("Measure 3.") && !sparseSource.Contains("Measure 5.") &&
            sparseSource.Contains("Measure 4. Beat 3. G major"),
            "A held chord keeps its timed beats but generates no blank source measures before or after its change");
        string source = chart.SourceText;
        InternalMethod("AudioChordAnalyzer","RefreshGuideSource").Invoke(null,new object[]{chart});
        Check(source==chart.SourceText,"Reopening the generated guide preserves its change-only source.");
    }



    private static void CheckTimedLyrics()
    {
        string text = "[offset:+250]\n[00:01.25][00:04.25]Lanterns\n[00:05.25]settle\n[00:05.75]\n";
        var lyrics = (List<AudioLyricCue>)InternalMethod("AudioGuideLyrics", "ParseLrc").Invoke(null,
            new object[] { text, 12.0 });
        Check(lyrics.Count == 3 && lyrics[0].Text == "Lanterns" && lyrics[1].Text == "Lanterns" &&
            Near(lyrics[0].Start, 1) && Near(lyrics[1].Start, 4) && Near(lyrics[2].Start, 5) &&
            Near(lyrics[2].End, 5.5), "LRC offsets, repeated timestamps, and an empty end marker must survive parsing.");
        BeatChart chart = Build(lyrics, true);
        string pickup = "Chord unclear. First clear chord is A major";
        Check(Near(chart.AudioPlaybackStartSeconds, 1) && chart.Beats[0].LyricText.Contains("Lanterns") &&
            chart.Beats[0].ChordName == pickup && chart.AudioChordCues[0].Chord == pickup && !chart.Beats[0].IsChange,
            "A timed unaccompanied pickup must name the upcoming chord without reporting it as sounding now.");
        var voiceOnly = Build(lyrics, true, new List<AudioChordSegment>());
        Check(voiceOnly.Beats.Count > 0 && voiceOnly.Beats.All(s => s.ChordName == "Chord unclear" && !s.IsChange) &&
            voiceOnly.Beats[0].LyricText.Contains("Lanterns"),
            "A lyric-only guide must display timed words without inventing a previous or upcoming chord.");
    }

    private static float[] Synth(params double[] fundamentals)
    {
        var samples = new float[Rate * 8];
        for (int i = Rate; i < Rate * 7; i++)
        {
            double time = (double)i / Rate;
            foreach (double frequency in fundamentals)
                for (int harmonic = 1; harmonic <= 8; harmonic++)
                    samples[i] += (float)(0.08 * Math.Sin(2 * Math.PI * frequency * harmonic * time) / harmonic);
        }
        return samples;
    }

    private static List<AudioChordSegment> Review(float[] samples, List<AudioChordSegment> spans)
    {
        return (List<AudioChordSegment>)InternalMethod("AudioChordGapReview", "Review").Invoke(null,
            new object[] { spans, samples, Rate, CancellationToken.None });
    }

    private static List<AudioChordSegment> Review(float[] samples)
    {
        return Review(samples, new List<AudioChordSegment> { Span(0, 8, "N") });
    }

    private static void CheckTones(float[] samples, params string[] labels)
    {
        List<AudioChordSegment> reviewed = Review(samples);
        Check(reviewed.Select(s => s.Chord).SequenceEqual(labels), "Unexpected gap labels; expected " + String.Join(", ", labels));
        Check(Near(reviewed[0].Start, 0) && Near(reviewed[reviewed.Count - 1].End, 8),
            "Review must preserve complete coverage of the source interval.");
        for (int i = 1; i < reviewed.Count; i++)
            Check(Near(reviewed[i].Start, reviewed[i - 1].End), "Gap review introduced a discontinuity.");
        if (labels.Length > 1)
            Check(Near(reviewed[0].End, 1) && Near(reviewed[reviewed.Count - 1].Start, 7),
                "Pure silence before and after the generated chord must stay unidentified.");
    }

    private static void CheckGapReview()
    {
        CheckTones(Synth(), "N");
        CheckTones(Synth(49), "N");
        CheckTones(Synth(98), "N");
        CheckTones(Synth(82.41, 110), "N", "A:5", "N");
        CheckTones(Synth(130.81, 196), "N", "C:5", "N");
        float[] major = Synth(130.81, 164.81, 196);
        float[] minor = Synth(130.81, 155.56, 196);
        CheckTones(major, "N", "C:maj", "N");
        CheckTones(minor, "N", "C:min", "N");
        Array.Copy(minor, 4 * Rate, major, 4 * Rate, 4 * Rate);
        CheckTones(major, "N", "C:maj", "C:min", "N");
        var noise = new float[Rate * 8];
        var voice = new float[noise.Length];
        var random = new Random(13);
        double phase = 0;
        for (int i = 0; i < noise.Length; i++)
        {
            noise[i] = (float)(0.05 * (random.NextDouble() - 0.5));
            phase += 2 * Math.PI * (115 + 12 * Math.Sin(7.0 * i / Rate)) / Rate;
            for (int h = 1; h <= 12; h++) voice[i] += (float)(0.10 / h * Math.Sin(h * phase));
        }
        CheckTones(noise, "N");
        CheckTones(voice, "N");
        var existing = Span(0, 8, "Db:min7");
        var preserved = Review(noise, new List<AudioChordSegment> { existing }).Single();
        Check(preserved.Chord == existing.Chord && Near(preserved.Start, 0) && Near(preserved.End, 8),
            "A previously identified chord must retain its identity and boundaries.");
    }
}

