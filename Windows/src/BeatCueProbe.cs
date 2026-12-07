using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using AccessibleGuitarTabReader;

class BeatCueProbe
{
    private const BindingFlags Flags = BindingFlags.NonPublic | BindingFlags.Instance;
    private static object Field(object obj, string name) { return obj.GetType().GetField(name, Flags).GetValue(obj); }
    private static object Call(object obj, string name, params object[] args) { return obj.GetType().GetMethod(name, Flags).Invoke(obj, args); }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS " + message);
    }

    private static BeatStep Beat(int index, string stroke, string dynamic)
    {
        var beat = new BeatStep
        {
            Bar = 1, Beat = index + 1, PlaybackQuarter = index,
            Frets = new[] { 0, 1, 0, -1, -1, -1 }, WrittenStroke = stroke,
            SpokenText = "Bar 1, beat " + (index + 1) + ": string 1 open; string 2 fret 1; string 3 open"
        };
        if (stroke.Length > 0) beat.SpokenText += "; Written stroke: " + stroke;
        beat.SpokenText += ".";
        beat.Detail = beat.SpokenText;
        if (dynamic.Length > 0)
        {
            beat.WrittenSourceNotes = "Dynamics: " + dynamic + ".";
            beat.Detail += " " + beat.WrittenSourceNotes;
        }
        for (int i = 0; i < 3; i++)
            beat.PlaybackNotes.Add(new PlaybackNote { StringIndex = i, Fret = beat.Frets[i], Midi = 65-i*4, Duration = 1 });
        return beat;
    }

    [STAThread]
    static int Main()
    {
        try
        {
            var chart = new BeatChart { Title = "Beat cues", SourceInstrumentName = "Guitar", SourceStringCount = 6 };
            chart.Beats.Add(Beat(0, "Downstroke; Downward brush", "forte"));
            chart.Beats.Add(Beat(1, "Downward brush", ""));
            chart.Beats.Add(Beat(2, "Upstroke; Upward brush", "piano"));
            chart.Beats.Add(Beat(3, "", ""));
            var saved = SavedReadingStore.Decode(SavedReadingStore.Encode("Beat cues", new SavedReadingData { Chart = chart })).Chart;
            using (var reader = ReaderProbeSetup.Create())
            {
                Call(reader, "DisplayBeatChart", saved, "synthetic.gp5", false);
                var list = (StableScoreList)Field(reader, "eventList");
                var positions = (List<int>)Field(reader, "visiblePositionIndexes");
                string[] cues = { "Downstrum", "Downstrum", "Upstrum", "" };
                for (int i = 0; i < cues.Length; i++)
                {
                    if (i > 0) Call(reader, "GoToAdjacentPosition", 1);
                    int first = list.SelectedIndex;
                    string[] rows = list.Items.Cast<object>().Where((item, row) => positions[row] == i).Select(x => x.ToString()).ToArray();
                    string all = String.Join("\n", rows);
                    Check((int)Call(reader, "SelectedGlobalIndex") == i, "Beat navigation reaches position " + (i+1));
                    Check(!all.Contains("Written stroke") && Regex.Matches(all, @"\b(?:Downstrum|Upstrum)\b").Count == (cues[i].Length==0?0:1), "One direction per marked beat");
                    if (cues[i].Length > 0)
                    {
                        Check(list.SelectedItem.ToString().Contains(cues[i]), "Beat entry announces " + cues[i]);
                        Call(reader, "MoveStaticScoreVertical", 1);
                        Check(list.SelectedIndex == first+1 && !list.SelectedItem.ToString().Contains(cues[i]), "Next string omits the beat direction");
                    }
                    string dynamic = i==0?"Dynamic: forte (f)":i==2?"Dynamic: piano (p)":"";
                    Check(Regex.Matches(all, @"Dynamic: (?:forte \(f\)|piano \(p\))").Count == (dynamic.Length==0?0:1) &&
                          (dynamic.Length==0 || all.Contains(dynamic)), "Dynamic marking is clearly named once on its beat");
                    string detail = (string)Call(reader, "FullBeatDescription", i);
                    Check(!detail.Contains("Written stroke") && Regex.Matches(detail, @"\b(?:Downstrum|Upstrum)\b").Count == (cues[i].Length==0?0:1), "Full beat details give one direction");
                    Check(Regex.Matches(detail, "Dynamics:").Count == (dynamic.Length==0?0:1), "Full beat details give one dynamic");
                }
                string source = Environment.GetEnvironmentVariable("SPEAKTAB_BRUSH_FIXTURE");
                if (!String.IsNullOrEmpty(source))
                {
                    BeatChart imported;
                    string error;
                    Check(GuitarProLoader.TryParseChart(source, 0, out imported, out error), "Actual brush-marked Guitar Pro score opens");
                    Call(reader, "DisplayBeatChart", imported, source, false);
                    var labels = list.Items.Cast<object>().Select(x => x.ToString()).ToArray();
                    Check(labels.Any(x => x.Contains("Downstrum") || x.Contains("Upstrum")) && labels.All(x => !x.Contains("Written stroke")), "Actual score has concise brush announcements");
                }
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
