using System;
using System.IO;
using System.Linq;
using AccessibleGuitarTabReader;

class SparseScoreProbe
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    [STAThread]
    static int Main()
    {
        string folder = Path.Combine(Path.GetTempPath(), "GuitarReader-SparseScores-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string xml = "<score-partwise version='4.0'><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part></part-list><part id='P1'>" +
                "<measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes>" +
                "<direction><direction-type><rehearsal>Verse</rehearsal><words>Brightly</words></direction-type><sound tempo='120'/></direction>" +
                "<harmony><root><root-step>C</root-step></root><kind>major</kind></harmony>" +
                "<note><pitch><step>E</step><octave>4</octave></pitch><duration>4</duration><type>whole</type><lyric><text>Words at the chord</text></lyric></note>" +
                "<barline><repeat direction='forward'/></barline></measure>" +
                "<measure number='2'><direction><direction-type><words>Softly</words></direction-type><sound tempo='90'/></direction></measure>" +
                "<measure number='3'><forward><duration>2</duration></forward>" +
                "<note><pitch><step>F</step><octave>4</octave></pitch><duration>1</duration><type>quarter</type><notations><technical><hammer-on type='start'>H</hammer-on></technical></notations></note>" +
                "<note><rest/><duration>1</duration><type>quarter</type></note>" +
                "<barline><repeat direction='backward'/></barline></measure>" +
                "<measure number='4'></measure></part></score-partwise>";
            string xmlPath = Path.Combine(folder, "sparse.musicxml"); File.WriteAllText(xmlPath, xml);
            BeatChart chart; string error;
            Check(MusicXmlLoader.TryImport(xmlPath, out chart, out error), "Sparse MusicXML imports: " + error);
            Check(chart.Beats.Count == 4 && chart.Beats.Select(b => b.Bar).SequenceEqual(new[] { 1, 2, 3, 3 }),
                "MusicXML navigation contains only note, direction, note, and explicit rest positions");
            Check(chart.Beats.Select(b => b.PlaybackQuarter).SequenceEqual(new[] { 0.0, 4.0, 10.0, 11.0 }) &&
                  chart.PlaybackEndQuarter == 16.0, "MusicXML retains written timing through empty measures");
            Check(chart.Beats[0].SpokenText.Contains("Section Verse begins") &&
                  chart.Beats[0].SpokenText.Contains("Repeat begins") &&
                  chart.Beats[3].SpokenText.Contains("Repeat ends"),
                "MusicXML preserves section and both repeat cues");
            Check(chart.PlaybackTempos.Count == 2 && chart.PlaybackTempos[0].Bpm == 120 &&
                  chart.PlaybackTempos[1].Bpm == 90 && chart.Beats[3].SpokenText.IndexOf("rest", StringComparison.OrdinalIgnoreCase) >= 0,
                "MusicXML retains tempo changes and the explicit rest");
            Check(chart.Beats[0].ChordName == "C" && chart.Beats[0].LyricCue == "Words at the chord" &&
                  chart.Beats[0].SpokenText.Contains("whole note") &&
                  chart.Beats[2].SpokenText.Contains("quarter note") &&
                  chart.Beats[2].SpokenText.Contains("hammer-on") &&
                  chart.Beats[3].SpokenText.Contains("quarter rest"),
                "MusicXML retains chord-aligned lyric, note and rest durations, and written hammer-on");
            Check(!chart.Beats.Any(b => b.SpokenText.Contains("No new note shown")) &&
                  !chart.SourceText.Contains("No new note shown"), "MusicXML omits non-event filler text");

            string mscx = "<museScore version='4.0'><Score><Division>480</Division>" +
                "<Part><Staff id='1'/><trackName>Guitar</trackName><Instrument><longName>Guitar</longName><instrumentId>guitar</instrumentId></Instrument></Part>" +
                "<Staff id='1'><Measure><voice><TimeSig><sigN>4</sigN><sigD>4</sigD></TimeSig>" +
                "<Tempo><tempo>2</tempo></Tempo><RehearsalMark><text>Verse</text></RehearsalMark>" +
                "<Harmony><text>C</text></Harmony><Chord><durationType>whole</durationType><Lyrics><text>Words at the chord</text></Lyrics><Note><pitch>64</pitch><tpc>18</tpc><string>0</string><fret>0</fret></Note></Chord>" +
                "</voice></Measure><Measure><voice></voice></Measure>" +
                "<Measure><voice><Tempo><tempo>1.5</tempo></Tempo><tick>4800</tick>" +
                "<Chord><durationType>quarter</durationType><Note><pitch>65</pitch><tpc>13</tpc><string>0</string><fret>1</fret></Note></Chord>" +
                "<Rest><durationType>quarter</durationType></Rest></voice></Measure>" +
                "<Measure><voice></voice></Measure></Staff></Score></museScore>";
            string mscxPath = Path.Combine(folder, "sparse.mscx"); File.WriteAllText(mscxPath, mscx);
            Check(MuseScoreLoader.TryImport(mscxPath, out chart, out error), "Sparse MuseScore imports: " + error);
            Check(chart.Beats.Count == 4 && chart.Beats.Select(b => b.Bar).SequenceEqual(new[] { 1, 3, 3, 3 }),
                "MuseScore skips empty bars and retains tempo, notes, and explicit rest");
            Check(chart.Beats.Select(b => b.PlaybackQuarter).SequenceEqual(new[] { 0.0, 8.0, 10.0, 11.0 }) &&
                  chart.PlaybackEndQuarter == 16.0, "MuseScore retains written timing through empty measures");
            Check(chart.PlaybackTempos.Count == 2 && chart.PlaybackTempos[0].Bpm == 120 &&
                  chart.PlaybackTempos[1].Bpm == 90 && chart.Beats[3].SpokenText.Contains("Rest"),
                "MuseScore retains both tempo changes and the explicit rest");
            Check(chart.Beats[0].ChordName == "C" && chart.Beats[0].LyricCue == "Words at the chord" &&
                  chart.Beats[0].SpokenText.Contains("Duration 4 beats") &&
                  chart.Beats[3].SpokenText.Contains("Duration 1 beat"),
                "MuseScore retains chord-aligned lyric and written note and rest durations");
            Check(chart.Beats[0].SpokenText.Contains("Section Verse begins") &&
                  !chart.Beats.Any(b => b.SpokenText.Contains("No note written")),
                "MuseScore retains section without announcing unwritten notes or rests");
            return 0;
        }
        catch (Exception e)
        {
            Console.WriteLine("FAIL: Sparse score navigation: " + e.GetBaseException().Message);
            return 1;
        }
        finally { Directory.Delete(folder, true); }
    }
}
