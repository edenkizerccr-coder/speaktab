using System;
using System.Reflection;
using AlphaTab.Model;
using AccessibleGuitarTabReader;

class GuitarProAddedTechniquesProbe
{
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception(name);
        Console.WriteLine("PASS: " + name);
    }

    private static string Map(string method, object value)
    {
        MethodInfo mapping = typeof(GuitarProLoader).GetMethod(method,
            BindingFlags.NonPublic | BindingFlags.Static);
        return (string)mapping.Invoke(null, new object[] { value });
    }

    static int Main()
    {
        try
        {
            Check(Map("BendDescription", BendType.BendRelease) == "bend and release" &&
                  Map("BendDescription", BendType.None) == String.Empty &&
                  Map("SlideOutDescription", SlideOutType.Legato) == "legato slide" &&
                  Map("SlideInDescription", SlideInType.IntoFromBelow) == "slide in from below" &&
                  Map("VibratoDescription", VibratoType.Wide) == "wide vibrato",
                  "AlphaTab guitar-effect values receive readable names");

            var beat = new GuitarProBeat {
                Number = 1, VoiceNumber = 1, StartTicks = 0, DurationTicks = 960,
                BeatPosition = 1, Frets = new[] { 2, -1, -1, -1, -1, -1 }
            };
            beat.Notes.Add(new GuitarProNote {
                StringNumber = 1, Fret = 2, MidiPitch = 66,
                Bend = "bend and release", SlideIn = "slide in from below",
                SlideOut = "legato slide", Vibrato = "wide vibrato",
                IsLetRing = true, IsLeftHandTapped = true, IsStaccato = true
            });
            var measure = new GuitarProMeasure {
                Number = 1, Numerator = 4, Denominator = 4, StartTicks = 0,
                IsRepeatStart = true, IsRepeatEnd = true, RepeatCount = 2,
                AlternateEndings = 3
            };
            measure.Beats.Add(beat);
            var track = new GuitarProTrack {
                Number = 1, Name = "Guitar", IsStringed = true,
                StringCount = 6, Tuning = new[] { 64, 59, 55, 50, 45, 40 }
            };
            track.Measures.Add(measure);
            var song = new GuitarProSong { Title = "Technique fixture", Format = "Guitar Pro" };
            song.Tracks.Add(track);
            BeatChart chart;
            string reason;
            Check(GuitarProLoader.ConvertToChart(song, 1, out chart, out reason),
                  "Guitar Pro technique fixture converts to a reading: " + reason);
            Check(chart.PlaybackMeasures.Count == 1 &&
                  chart.PlaybackMeasures[0].FirstStep == 0 &&
                  chart.PlaybackMeasures[0].AfterStep == 1 &&
                  chart.PlaybackMeasures[0].RepeatStart &&
                  chart.PlaybackMeasures[0].RepeatEnd &&
                  chart.PlaybackMeasures[0].RepeatCount == 2 &&
                  chart.PlaybackMeasures[0].EndingPasses.Count == 2 &&
                  chart.PlaybackMeasures[0].EndingPasses[0] == 1 &&
                  chart.PlaybackMeasures[0].EndingPasses[1] == 2,
                  "Guitar Pro repeat markers remain separate playback metadata");
            string arrow = chart.Beats[0].SpokenText;
            string detail = chart.Beats[0].Detail;
            Check(arrow.Contains("string 1 fret 2") &&
                  !arrow.Contains("bend") && !arrow.Contains("slide") &&
                  !arrow.Contains("vibrato") && !arrow.Contains("left-hand tapping"),
                  "ordinary score announcement remains concise and unchanged");
            Check(detail.Contains("string 1: bend and release, slide in from below, " +
                                  "legato slide, wide vibrato, let ring, left-hand tapping, staccato") &&
                  chart.SourceText.Contains("Additional written techniques:"),
                  "full explanation and source retain each explicit guitar marking");
            beat.ChordName = "C";
            var following = new GuitarProBeat {
                Number = 2, VoiceNumber = 1, StartTicks = 960, DurationTicks = 960,
                BeatPosition = 2, Frets = new[] { 3, -1, -1, -1, -1, -1 }
            };
            following.Notes.Add(new GuitarProNote { StringNumber = 1, Fret = 3, MidiPitch = 67 });
            measure.Beats.Add(following);
            Check(GuitarProLoader.ConvertToChart(song, 1, out chart, out reason) &&
                  chart.Beats.Count == 2 && chart.Beats[0].SpokenText.Contains("Change to C") &&
                  chart.Beats[1].ChordName == "C" &&
                  chart.Beats[1].SpokenText.Contains("string 1 fret 3") &&
                  !chart.Beats[1].SpokenText.Contains("Hold C"),
                  "inherited Guitar Pro chord remains available without an invented hold announcement");
            var quiet = new GuitarProBeat { Number = 3, VoiceNumber = 1, BeatPosition = 3 };
            var describe = typeof(GuitarProLoader).GetMethod("DescribeBeat",
                BindingFlags.NonPublic | BindingFlags.Static);
            string quietSpeech = (string)describe.Invoke(null,
                new object[] { measure, quiet, "C", false, false });
            quiet.WrittenStroke = "downstroke";
            string strokeSpeech = (string)describe.Invoke(null,
                new object[] { measure, quiet, "C", false, false });
            Check(quietSpeech == "Bar 1, beat 3." &&
                  strokeSpeech == "Bar 1, beat 3: Written stroke: downstroke.",
                  "quiet Guitar Pro beat keeps its position and a real stroke has clean punctuation");
            Console.WriteLine("Guitar Pro additional-technique checks passed.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.GetBaseException());
            return 1;
        }
    }
}
