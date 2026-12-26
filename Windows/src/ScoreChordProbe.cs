using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

// Product-owned note fixtures exercise score chord suggestions and copied-chart
// matching without depending on a particular artist's score or arrangement.
internal static class ScoreChordProbe
{
    private static int failures;

    [STAThread]
    private static int Main()
    {
        string fixturePath = Path.Combine(Path.GetTempPath(),
            "speaktab-score-chords-" + Guid.NewGuid().ToString("N") + ".fixture");
        string storage = Path.Combine(Path.GetTempPath(),
            "speaktab-chord-overlay-" + Guid.NewGuid().ToString("N"));
        try
        {
            Type programType = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.Program", true);
            MethodInfo resolver = programType.GetMethod("ResolveEmbeddedAssembly",
                BindingFlags.Static | BindingFlags.NonPublic);
            AppDomain.CurrentDomain.AssemblyResolve +=
                (ResolveEventHandler)Delegate.CreateDelegate(typeof(ResolveEventHandler), resolver);

            GuitarProSong score = MakeScore();
            BeatChart chart = Convert(score);
            if (chart == null) return 1;
            Check(chart.UsesScoreChordInference, "note-based chord suggestions are enabled");
            CheckNoPrintedChords(chart);
            Check(chart.Beats.Count == 4 && chart.Beats.Select(b => b.Bar).Distinct().Count() == 3,
                "synthetic score keeps four positions in three measures");
            Check(First(chart, 1, 1).InferredChordName == "C" &&
                  First(chart, 1, 1).IsInferredChange,
                "opening C is suggested from supplied notes");
            Check(First(chart, 1, 2).InferredChordName == "B7" &&
                  First(chart, 1, 2).IsInferredChange,
                "later B7 change stays within the first measure");
            Check(First(chart, 2, 1).InferredChordName == "Em7" &&
                  First(chart, 2, 1).IsInferredChange,
                "Em7 is suggested in the next measure");
            Check(First(chart, 3, 1).InferredChordName == "C" &&
                  First(chart, 3, 1).IsInferredChange,
                "a returning C is a new possible change");

            const string matchingChart =
                "Title: Three-chord practice\nArtist: SpeakTab Samples\nIntro: C B7 Em7 C\n";
            ScoreChordOverlay overlay;
            string reason;
            Check(ScoreChordOverlay.TryCreate(chart, matchingChart,
                out overlay, out reason) && overlay.Anchors.Count == 4,
                "matching copied chart aligns four note-confirmed changes: " + reason);
            if (overlay != null)
            {
                File.WriteAllText(fixturePath, "SpeakTab synthetic score identity\n");
                overlay.SaveForScore(fixturePath, chart, storage);
                BeatChart reopened = Convert(score);
                ScoreChordOverlay restored;
                Check(ScoreChordOverlay.TryLoadForScore(fixturePath, reopened,
                    storage, out restored) && restored.Anchors.Count == overlay.Anchors.Count,
                    "companion matches persist for the same score and part");
                if (restored != null)
                {
                    restored.ApplyTo(reopened);
                    Check(reopened.Beats[0].SpokenText.Contains("Matching copied chord chart agrees"),
                        "restored agreement appears in accessible reading");
                }
                File.AppendAllText(fixturePath, "changed source bytes\n");
                ScoreChordOverlay stale;
                Check(!ScoreChordOverlay.TryLoadForScore(fixturePath, reopened, storage, out stale),
                    "a changed score does not reuse saved chord matches");
            }

            ScoreChordOverlay wrongArtist;
            string wrongReason;
            Check(!ScoreChordOverlay.TryCreate(chart,
                "Title: Three-chord practice\nArtist: Different Sample Group\nIntro: C B7 Em7 C\n",
                out wrongArtist, out wrongReason),
                "same-title chart from another artist is rejected");
            ScoreChordOverlay pageCopy;
            string pageReason;
            Check(ScoreChordOverlay.TryCreate(chart,
                "Three-chord practice\nSpeakTab Samples\nGuitar chords\n[INTRO: ]C B7 Em7 C (2x)\n" +
                "C B7 Em7 C\n",
                out pageCopy, out pageReason) && pageCopy.Anchors.Count == 4,
                "plain copied webpage-style chord rows align: " + pageReason);
            if (chart.Beats.Count(b => b.IsInferredChange) >= 2)
                CheckReaderNavigation(chart);
            else
                Check(false, "reader navigation requires two inferred changes");
            CheckPrintedChordNavigation(Convert(MakeScore()));
            Console.WriteLine(failures == 0 ? "PASS: synthetic score chord regression" :
                "FAIL: " + failures + " score chord regression checks");
            return failures == 0 ? 0 : 1;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
        finally
        {
            if (File.Exists(fixturePath)) File.Delete(fixturePath);
            if (Directory.Exists(storage))
            {
                foreach (string path in Directory.GetFiles(storage)) File.Delete(path);
                Directory.Delete(storage);
            }
        }
    }

    private static GuitarProSong MakeScore()
    {
        var song = new GuitarProSong { Title = "Three-chord practice",
            Artist = "SpeakTab Samples", Format = "Synthetic Guitar Pro model" };
        var guitar = new GuitarProTrack { Number = 1, Name = "Guitar",
            IsStringed = true, StringCount = 6,
            Tuning = new[] { 64, 59, 55, 50, 45, 40 } };
        AddMeasure(guitar, 1,
            new[] { new[] { 1, 0 }, new[] { 2, 1 }, new[] { 3, 0 } },
            new[] { new[] { 1, 2 }, new[] { 2, 0 }, new[] { 3, 2 }, new[] { 4, 1 } });
        AddMeasure(guitar, 2,
            new[] { new[] { 1, 0 }, new[] { 2, 3 }, new[] { 3, 0 }, new[] { 5, 2 } });
        AddMeasure(guitar, 3,
            new[] { new[] { 1, 0 }, new[] { 2, 1 }, new[] { 3, 0 } });
        song.Tracks.Add(guitar);
        return song;
    }

    private static void AddMeasure(GuitarProTrack track, int number, params int[][][] beats)
    {
        var measure = new GuitarProMeasure { Number = number,
            Numerator = 4, Denominator = 4, StartTicks = (number - 1) * 3840 };
        for (int i = 0; i < beats.Length; i++)
        {
            var beat = new GuitarProBeat { Number = i + 1, VoiceNumber = 1,
                StartTicks = i * 960,
                DurationTicks = 960, BeatPosition = i + 1 };
            foreach (int[] note in beats[i])
                beat.Notes.Add(new GuitarProNote { StringNumber = note[0], Fret = note[1],
                    MidiPitch = track.Tuning[note[0] - 1] + note[1] });
            measure.Beats.Add(beat);
        }
        track.Measures.Add(measure);
    }

    private static BeatChart Convert(GuitarProSong song)
    {
        BeatChart chart;
        string reason;
        if (!GuitarProLoader.ConvertToChart(song, 1, out chart, out reason))
        {
            Check(false, "synthetic score conversion: " + reason);
            return null;
        }
        return chart;
    }

    private static BeatStep First(BeatChart chart, int bar, int beat)
    {
        BeatStep result = chart.Beats.FirstOrDefault(b => b.Bar == bar && b.Beat == beat);
        Check(result != null, "measure " + bar + " beat " + beat + " exists");
        return result ?? new BeatStep();
    }

    private static void CheckNoPrintedChords(BeatChart chart)
    {
        Check(chart.Beats.All(b => String.IsNullOrEmpty(b.ChordName) && !b.IsChange),
            "suggestions do not become printed chord symbols");
    }

    private static void CheckReaderNavigation(BeatChart chart)
    {
        using (ReaderForm form = new ReaderForm())
        {
            BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(ReaderForm).GetField("recallStyleNavigation", flags).SetValue(form, false);
            typeof(ReaderForm).GetMethod("DisplayBeatChart", flags)
                .Invoke(form, new object[] { chart, null, false });
            StableScoreList positions = (StableScoreList)typeof(ReaderForm)
                .GetField("eventList", flags).GetValue(form);
            var stringIndexes = (System.Collections.Generic.List<int>)typeof(ReaderForm)
                .GetField("visibleStringIndexes", flags).GetValue(form);
            var measures = (System.Collections.IList)typeof(ReaderForm)
                .GetField("measureChoices", flags).GetValue(form);
            Check(measures.Count == 3, "three accessible measure choices are shown");
            Check(measures[0].ToString().Contains("Possible C") &&
                  measures[0].ToString().Contains("B7"),
                "first measure summary includes both suggested chords");
            CheckNoteAndChordBelow(form,"Possible change to C");
            Check(positions.AccessibleRole == AccessibleRole.List,
                "score positions expose a Windows list accessibility role");
            typeof(ReaderForm).GetMethod("GoToChordChange", flags)
                .Invoke(form, new object[] { 1 });
            int index = (int)typeof(ReaderForm).GetMethod("SelectedGlobalIndex", flags)
                .Invoke(form, null);
            Check(index >= 0 && chart.Beats[index].InferredChordName == "B7" &&
                  chart.Beats[index].IsInferredChange,
                "Alt+Right Arrow reaches the next possible B7 change");
            CheckNoteAndChordBelow(form,"Possible change to B7");
            typeof(ReaderForm).GetMethod("MoveToAdjacentPosition", flags)
                .Invoke(form, new object[] { -1, true });
            index = (int)typeof(ReaderForm).GetMethod("SelectedGlobalIndex", flags)
                .Invoke(form, null);
            Check(index == 0 && positions.SelectedIndex >= 0 &&
                  stringIndexes[positions.SelectedIndex] >= 0 &&
                  !positions.SelectedItem.ToString().Contains("Possible change to C"),
                "Left Arrow returns to the previous note instead of its inferred chord cue");
            typeof(ReaderForm).GetMethod("GoToChordChange", flags)
                .Invoke(form, new object[] { 1 });
            index = (int)typeof(ReaderForm).GetMethod("SelectedGlobalIndex", flags)
                .Invoke(form, null);
            Check(index >= 0 && chart.Beats[index].InferredChordName == "B7",
                "explicit chord-change navigation remains available after a backward note move");
            CheckNoteAndChordBelow(form,"Possible change to B7");
            typeof(ReaderForm).GetMethod("GoToChordChange", flags)
                .Invoke(form, new object[] { -1 });
            CheckNoteAndChordBelow(form,"Possible change to C");
            string description = (string)typeof(ReaderForm)
                .GetMethod("BuildDescriptionText", flags).Invoke(form, null);
            Check(description.Contains("Possible change to C") &&
                  description.Contains("Possible change to B7"),
                "description export labels both suggestions");
        }
    }

    private static void CheckPrintedChordNavigation(BeatChart chart)
    {
        if(chart == null) return;
        foreach(BeatStep step in chart.Beats)
        {
            step.IsInferredChange = false;
            step.InferredChordName = String.Empty;
        }
        chart.Beats[0].ChordName = "C";
        chart.Beats[0].IsChange = true;
        chart.Beats[1].ChordName = "G";
        chart.Beats[1].IsChange = true;
        using(ReaderForm form = new ReaderForm())
        {
            BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(ReaderForm).GetField("recallStyleNavigation", flags).SetValue(form, false);
            typeof(ReaderForm).GetMethod("DisplayBeatChart", flags)
                .Invoke(form, new object[] { chart, null, false });
            StableScoreList positions = (StableScoreList)typeof(ReaderForm)
                .GetField("eventList", flags).GetValue(form);
            var stringIndexes = (System.Collections.Generic.List<int>)typeof(ReaderForm)
                .GetField("visibleStringIndexes", flags).GetValue(form);
            typeof(ReaderForm).GetMethod("GoToChordChange", flags)
                .Invoke(form, new object[] { 1 });
            CheckNoteAndChordBelow(form,"Chord change to G");
            typeof(ReaderForm).GetMethod("MoveToAdjacentPosition", flags)
                .Invoke(form, new object[] { -1, true });
            Check(positions.SelectedIndex >= 0 &&
                  stringIndexes[positions.SelectedIndex] >= 0 &&
                  !positions.SelectedItem.ToString().Contains("Chord change to C"),
                "Left Arrow reads a note when returning to a printed chord change");
            typeof(ReaderForm).GetMethod("GoToChordChange", flags)
                .Invoke(form, new object[] { 1 });
            CheckNoteAndChordBelow(form,"Chord change to G");
            typeof(ReaderForm).GetMethod("GoToChordChange", flags)
                .Invoke(form, new object[] { -1 });
            CheckNoteAndChordBelow(form,"Chord change to C");
        }
    }

    private static void CheckNoteAndChordBelow(ReaderForm form, string harmony)
    {
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var type = typeof(ReaderForm);
        var list = (StableScoreList)type.GetField("eventList",flags).GetValue(form);
        var markers = (System.Collections.Generic.List<int>)type.GetField("visibleStringIndexes",flags).GetValue(form);
        var positions = (System.Collections.Generic.List<int>)type.GetField("visiblePositionIndexes",flags).GetValue(form);
        int start = list.SelectedIndex;
        Check(start >= 0 && markers[start] >= 0,"Chord-change arrival selects a written note");
        if (start < 0) return;
        int position = positions[start];
        int chordRow = Enumerable.Range(0,positions.Count).FirstOrDefault(i=>positions[i]==position && list.Items[i].ToString().Contains(harmony));
        var notes = Enumerable.Range(0,positions.Count).Where(i=>positions[i]==position && markers[i]>=0).ToList();
        Check(notes.Count>0 && notes.All(i=>i<chordRow) && list.Items[chordRow].ToString().Contains(harmony),
            harmony+" follows all simultaneous string rows");
        var vertical = type.GetMethod("MoveStaticScoreVertical",flags);
        for (int i=start; i<chordRow; i++) vertical.Invoke(form,new object[]{1});
        Check(list.SelectedIndex==chordRow && list.SelectedItem.ToString().Contains(harmony),
            "Down through the strings reaches "+harmony);
    }

    private static void Check(bool condition, string name)
    {
        Console.WriteLine((condition ? "PASS " : "FAIL ") + name);
        if (!condition) failures++;
    }
}
