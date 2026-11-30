using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AccessibleGuitarTabReader;

internal static class RepeatPlaybackProbe
{
    private static void Check(bool good, string name)
    {
        if (!good) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }

    private static BeatChart Chart(int count)
    {
        var chart = new BeatChart();
        chart.TimingIsInferred = false;
        chart.PlaybackTempos.Add(new PlaybackTempo { Quarter = 0, Bpm = 60 });
        for (int i = 0; i < count; i++)
        {
            var step = new BeatStep { Bar = i + 1, Beat = 1,
                PlaybackQuarter = i, SpokenText = "Bar " + (i + 1) };
            step.PlaybackNotes.Add(new PlaybackNote { Midi = 60 + i,
                StringIndex = 0, Duration = 1 });
            chart.Beats.Add(step);
            chart.PlaybackMeasures.Add(new PlaybackMeasure { FirstStep = i,
                AfterStep = i + 1, StartQuarter = i, EndQuarter = i + 1 });
        }
        chart.PlaybackEndQuarter = count;
        return chart;
    }

    private static int[] Order(GuitarPlaybackPlan plan)
    {
        return plan.Positions.Select(p => p.Index).ToArray();
    }

    private static void Equal(int[] actual, int[] expected, string name)
    {
        Check(actual.SequenceEqual(expected), name + ": " +
            String.Join(",", actual.Select(i => i.ToString()).ToArray()));
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            var chart = Chart(4);
            chart.PlaybackMeasures[0].RepeatStart = true;
            chart.PlaybackMeasures[1].RepeatEnd = true;
            chart.PlaybackMeasures[1].EndingPasses.Add(1);
            chart.PlaybackMeasures[2].EndingPasses.Add(2);
            var plan = GuitarPlayback.Plan(chart, null, chart.OpenMidiNotes,
                0, 1, 60, false);
            Equal(Order(plan), new[] { 0, 1, 0, 2, 3 },
                "first and second endings follow performance order");
            Check(plan.Sounds.Count == 5 &&
                Math.Abs(plan.Positions[4].Seconds - 4) < .001 &&
                chart.Beats.Count == 4,
                "repeat audio and cursor expand without rewriting reading");
            Equal(Order(GuitarPlayback.Plan(chart, null, chart.OpenMidiNotes,
                0, 1, 60, false, 2)), new[] { 0, 1 },
                "explicit practice loop does not expand written repeat");

            chart = Chart(3);
            chart.PlaybackMeasures[0].RepeatStart = true;
            chart.PlaybackMeasures[1].RepeatEnd = true;
            chart.PlaybackMeasures[1].RepeatCount = 3;
            Equal(Order(GuitarPlayback.Plan(chart, null, chart.OpenMidiNotes,
                0, 1, 60, false)), new[] { 0, 1, 0, 1, 0, 1, 2 },
                "written total play count is bounded");
            Equal(Order(GuitarPlayback.Plan(chart, null, chart.OpenMidiNotes,
                1, 1, 60, false)), new[] { 1, 0, 1, 0, 1, 2 },
                "starting inside repeat uses remaining performance order");

            chart = Chart(4);
            chart.PlaybackMeasures[0].RepeatStart = true;
            chart.PlaybackMeasures[1].RepeatStart = true;
            chart.PlaybackMeasures[2].RepeatEnd = true;
            chart.PlaybackMeasures[3].RepeatEnd = true;
            Equal(Order(GuitarPlayback.Plan(chart, null, chart.OpenMidiNotes,
                0, 1, 60, false)),
                new[] { 0, 1, 2, 1, 2, 3, 0, 1, 2, 1, 2, 3 },
                "nested repeats have bounded performance order");

            chart = Chart(4);
            chart.PlaybackMeasures[0].RepeatStart = true;
            chart.PlaybackMeasures[1].RepeatStart = true;
            chart.PlaybackMeasures[2].RepeatEnd = true;
            chart.PlaybackMeasures[3].RepeatEnd = true;
            // These marks are actually nested and therefore supported.  A
            // crossing pair needs distinct starts and ends, tested directly
            // through the malformed quarter boundaries below.
            chart.PlaybackMeasures[3].EndQuarter = 2;
            Equal(Order(GuitarPlayback.Plan(chart, null, chart.OpenMidiNotes,
                0, 1, 60, false)), new[] { 0, 1, 2, 3 },
                "invalid measure timing falls back to printed playback order");

            string path = Path.Combine(Path.GetTempPath(),
                "speaktab-repeat-" + Guid.NewGuid().ToString("N") + ".musicxml");
            try
            {
                File.WriteAllText(path, "<score-partwise><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part></part-list><part id='P1'>" +
                    "<measure number='1'><attributes><divisions>1</divisions><time><beats>1</beats><beat-type>4</beat-type></time></attributes><barline location='left'><repeat direction='forward'/></barline>" + Note("C") + "</measure>" +
                    "<measure number='2'><barline location='left'><ending number='1' type='start'/></barline>" + Note("D") + "<barline location='right'><ending number='1' type='stop'/><repeat direction='backward' times='2'/></barline></measure>" +
                    "<measure number='3'><barline location='left'><ending number='2' type='start'/></barline>" + Note("E") + "<barline location='right'><ending number='2' type='stop'/></barline></measure>" +
                    "</part></score-partwise>");
                BeatChart imported; string error;
                Check(MusicXmlLoader.TryImport(path, out imported, out error),
                    "MusicXML ending fixture imports: " + error);
                Check(imported.PlaybackMeasures.Count == 3 &&
                    imported.PlaybackMeasures[0].RepeatStart &&
                    imported.PlaybackMeasures[1].RepeatEnd &&
                    imported.PlaybackMeasures[1].EndingPasses.Contains(1) &&
                    imported.PlaybackMeasures[2].EndingPasses.Contains(2),
                    "MusicXML repeat and ending metadata retained separately");
                Equal(Order(GuitarPlayback.Plan(imported, null,
                    imported.OpenMidiNotes, 0, 1, 60, false)),
                    new[] { 0, 1, 0, 2 },
                    "imported MusicXML endings play in written order");
            }
            finally { if (File.Exists(path)) File.Delete(path); }
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine("FAIL " + ex); return 1; }
    }

    private static string Note(string step)
    {
        return "<note><pitch><step>" + step +
            "</step><octave>4</octave></pitch><duration>1</duration></note>";
    }
}
