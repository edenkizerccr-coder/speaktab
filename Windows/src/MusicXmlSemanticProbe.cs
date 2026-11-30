using System;
using System.IO;
using System.Linq;
using AccessibleGuitarTabReader;

class MusicXmlSemanticProbe
{
    static void Check(bool result, string message)
    {
        if (!result) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    static int Main()
    {
        string folder = Path.Combine(Path.GetTempPath(), "SpeakTab-MusicXmlSemantic-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string path = Path.Combine(folder, "source.musicxml");
            string xml =
                "<score-partwise version='4.0'><part-list>" +
                "<score-part id='P1'><part-name>Piano</part-name><score-instrument id='Pi'><instrument-name>Piano</instrument-name></score-instrument></score-part>" +
                "<score-part id='P2'><part-name>B flat Clarinet</part-name><score-instrument id='Cl'><instrument-name>Clarinet</instrument-name></score-instrument>" +
                "<midi-instrument id='Cl'><midi-program>72</midi-program></midi-instrument></score-part>" +
                "<score-part id='P3'><part-name>Drum kit</part-name><score-instrument id='K'><instrument-name>Bass drum</instrument-name></score-instrument>" +
                "<score-instrument id='S'><instrument-name>Snare drum</instrument-name></score-instrument>" +
                "<midi-instrument id='K'><midi-unpitched>37</midi-unpitched></midi-instrument>" +
                "<midi-instrument id='S'><midi-unpitched>39</midi-unpitched></midi-instrument></score-part>" +
                "</part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><key><fifths>0</fifths><mode>major</mode></key>" +
                "<time><beats>4</beats><beat-type>4</beat-type></time><clef><sign>G</sign><line>2</line></clef></attributes>" +
                "<direction><direction-type><pedal type='start'/><dynamics><p/></dynamics><wedge type='crescendo'/></direction-type><staff>2</staff></direction>" +
                "<note><pitch><step>C</step><octave>4</octave></pitch><duration>1</duration><notations><slur type='start'/>" +
                "<articulations><tenuto/></articulations><technical><up-bow/><fingering>2</fingering></technical></notations>" +
                "<lyric number='1'><syllabic>begin</syllabic><text>Ro</text><extend/></lyric></note>" +
                "<direction><direction-type><pedal type='change'/></direction-type><staff>2</staff></direction>" +
                "<note><pitch><step>D</step><octave>4</octave></pitch><duration>1</duration><lyric number='1'><extend/></lyric></note>" +
                "<direction><direction-type><wedge type='stop'/></direction-type></direction>" +
                "<note><pitch><step>E</step><octave>4</octave></pitch><duration>1</duration><notations><slur type='stop'/></notations></note>" +
                "<direction><direction-type><pedal type='stop'/></direction-type><staff>2</staff></direction>" +
                "<note><pitch><step>F</step><octave>4</octave></pitch><duration>1</duration></note></measure>" +
                "<measure number='2'><attributes><key><fifths>2</fifths><mode>major</mode></key>" +
                "<clef><sign>F</sign><line>4</line></clef></attributes>" +
                "<direction><direction-type><dynamics><f/></dynamics></direction-type></direction>" +
                "<note><pitch><step>G</step><octave>3</octave></pitch><duration>1</duration></note>" +
                "<note><rest/><duration>3</duration></note></measure></part>" +
                "<part id='P2'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time>" +
                "<transpose><diatonic>-1</diatonic><chromatic>-2</chromatic></transpose></attributes>" +
                "<note><pitch><step>C</step><octave>4</octave></pitch><duration>4</duration></note></measure></part>" +
                "<part id='P3'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time>" +
                "<clef><sign>percussion</sign></clef></attributes>" +
                "<note><unpitched><display-step>F</display-step><display-octave>4</display-octave></unpitched><duration>1</duration><instrument id='K'/></note>" +
                "<note><unpitched><display-step>C</display-step><display-octave>5</display-octave></unpitched><duration>1</duration><instrument id='S'/></note>" +
                "<note><rest/><duration>2</duration></note></measure></part></score-partwise>";
            File.WriteAllText(path, xml);
            string[] choices;
            string error;
            Check(MusicXmlLoader.TryInspect(path, out choices, out error) && choices.SequenceEqual(new[] { "Piano", "B flat Clarinet", "Drum kit" }),
                "three actual score parts are individually selectable");
            BeatChart piano;
            Check(MusicXmlLoader.TryImport(path, 0, out piano, out error), "piano part imports: " + error);
            Check(piano.SelectedPartIndex == 0 && piano.Beats.Count == 6, "piano part identity and written positions remain intact");
            Check(piano.PlaybackPedals.Count == 3 && piano.PlaybackPedals[0].Quarter == 0 &&
                piano.PlaybackPedals[1].Quarter == 1 && piano.PlaybackPedals[2].Quarter == 3,
                "pedal down, change, and release retain exact score positions");
            Check(piano.Beats[0].PedalState.Contains("held") && piano.Beats[1].PedalChange.Contains("release and press") &&
                piano.Beats[3].PedalState.Contains("released") && !piano.Beats[4].PedalState.Contains("held"),
                "full pedal state changes and does not revert to the prior held state");
            Check(piano.Beats[0].NotationContext.Contains("crescendo") && piano.Beats[1].NotationContext.Contains("crescendo") &&
                !piano.Beats[2].NotationContext.Contains("crescendo") && piano.Beats[4].NotationContext.Contains("D major") &&
                piano.Beats[0].CurrentWrittenKeySignature == "C major" && piano.Beats[4].CurrentWrittenKeySignature == "D major",
                "hairpin and later key state follow their written boundaries");
            Check(piano.Beats[0].SpokenText.Contains("Dynamic marking p") &&
                !piano.Beats[1].SpokenText.Contains("Dynamic marking p") && piano.Beats[4].SpokenText.Contains("Dynamic marking f"),
                "ordinary movement announces dynamic changes once");
            Check(piano.Beats[0].SpokenText.Contains("up bow") && piano.Beats[0].SpokenText.Contains("tenuto") &&
                piano.Beats[0].SpokenText.Contains("slur start") && piano.Beats[2].SpokenText.Contains("slur stop"),
                "bowing, articulation, fingering, and slur endpoints survive");
            Check(piano.Beats[0].LyricCue == "Ro" && !piano.Beats[0].LyricIsVocal &&
                piano.Beats[0].LyricText.Contains("Text line 1") &&
                piano.Beats[1].SpokenText.Contains("Text attached beneath note continues") &&
                piano.SourceText.Contains("Text attached beneath notes at bar"),
                "instrumental text in MusicXML lyric elements stays note-aligned without being called sung words");
            BeatChart clarinet;
            Check(MusicXmlLoader.TryImport(path, 1, out clarinet, out error), "clarinet part imports: " + error);
            Check(clarinet.SelectedPartIndex == 1 && clarinet.Beats[0].PlaybackNotes[0].Midi == 58 &&
                clarinet.Beats[0].PlaybackNotes[0].WrittenMidi == 60 &&
                clarinet.Beats[0].PlaybackNotes[0].WrittenPitchName == "C4" &&
                clarinet.Beats[0].PlaybackNotes[0].MidiProgram == 71 &&
                clarinet.Beats[0].SpokenText.Contains("C4") && clarinet.Beats[0].NotationContext.Contains("2 semitones below"),
                "written C4 remains readable, B flat clarinet sounds B flat3, and sole-part program survives omitted note instrument ID");
            BeatChart drums;
            Check(MusicXmlLoader.TryImport(path, 2, out drums, out error), "drum part imports: " + error);
            Check(drums.Beats[0].SpokenText.Contains("Bass drum") && drums.Beats[1].SpokenText.Contains("Snare drum") &&
                drums.Beats[0].PlaybackNotes[0].IsPercussion && drums.Beats[0].PlaybackNotes[0].Midi == 36 &&
                drums.Beats[1].PlaybackNotes[0].Midi == 38,
                "unpitched source IDs map to named GM percussion sounds without guitar labels");
            string tuplePath = Path.Combine(folder, "tuplet.musicxml");
            string triplet = "<score-partwise><part-list><score-part id='T'><part-name>Flute</part-name></score-part></part-list>" +
                "<part id='T'><measure number='1'><attributes><divisions>3</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes>" +
                "<direction><direction-type><metronome><beat-unit>eighth</beat-unit><per-minute>132</per-minute></metronome></direction-type></direction>" +
                "<note><pitch><step>C</step><octave>5</octave></pitch><duration>1</duration><time-modification><actual-notes>3</actual-notes><normal-notes>2</normal-notes></time-modification><notations><tuplet type='start'/></notations></note>" +
                "<note><pitch><step>D</step><octave>5</octave></pitch><duration>1</duration><time-modification><actual-notes>3</actual-notes><normal-notes>2</normal-notes></time-modification></note>" +
                "<note><pitch><step>E</step><octave>5</octave></pitch><duration>1</duration><time-modification><actual-notes>3</actual-notes><normal-notes>2</normal-notes></time-modification><notations><tuplet type='stop'/></notations></note>" +
                "<note><rest/><duration>9</duration></note></measure></part></score-partwise>";
            File.WriteAllText(tuplePath, triplet);
            BeatChart flute;
            Check(MusicXmlLoader.TryImport(tuplePath, out flute, out error), "flute tuplet imports: " + error);
            Check(flute.Beats.Take(3).All(b => b.PlaybackNotes[0].TupletActual == 3 && b.PlaybackNotes[0].TupletNormal == 2) &&
                flute.Beats[0].SpokenText.Contains("Source notation tuplet: type start") &&
                flute.Beats[2].SpokenText.Contains("Source notation tuplet: type stop") &&
                flute.Beats[0].SpokenText.Contains("Printed metronome: eighth note = 132") &&
                flute.PlaybackTempos.Count == 1 && Math.Abs(flute.PlaybackTempos[0].Bpm - 66) < .001 &&
                Math.Abs(flute.Beats[1].PlaybackNotes[0].Duration - 1.0 / 3.0) < .001,
                "printed tuplet ratio and eighth-note tempo are read without changing exact note duration");
            Check(File.ReadAllText(path) == xml, "source score bytes remain unchanged");
            Check(File.ReadAllText(tuplePath) == triplet, "tuplet source bytes remain unchanged");
            string vocalPath = Path.Combine(folder, "vocal-and-piano.musicxml");
            string vocal = "<score-partwise><part-list><score-part id='P'><part-name>Piano</part-name></score-part>" +
                "<score-part id='V'><part-name>Voice</part-name></score-part></part-list>" +
                "<part id='P'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes>" +
                "<note><pitch><step>C</step><octave>4</octave></pitch><duration>4</duration></note></measure></part>" +
                "<part id='V'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes>" +
                "<note><pitch><step>E</step><octave>4</octave></pitch><duration>4</duration><lyric><text>sung only</text></lyric></note></measure></part></score-partwise>";
            File.WriteAllText(vocalPath, vocal);
            BeatChart accompaniment = null, singer = null;
            Check(MusicXmlLoader.TryImport(vocalPath, 0, out accompaniment, out error) &&
                MusicXmlLoader.TryImport(vocalPath, 1, out singer, out error),
                "accompaniment and singer parts import separately");
            Check(accompaniment.Beats.All(b => b.LyricCue.Length == 0) &&
                !accompaniment.SourceText.Contains("sung only") &&
                singer.Beats[0].LyricCue == "sung only" && singer.Beats[0].LyricIsVocal &&
                singer.SourceText.Contains("Printed lyrics at bar") && singer.SourceText.Contains("sung only"),
                "vocal lyrics remain on sung notes and are not attributed to piano accompaniment");
            Check(File.ReadAllText(vocalPath) == vocal, "vocal score bytes remain unchanged");
            string clefPath = Path.Combine(folder, "midmeasure-clef.musicxml");
            string clef = "<score-partwise><part-list><score-part id='P'><part-name>Piano</part-name></score-part></part-list>" +
                "<part id='P'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time>" +
                "<clef number='1'><sign>G</sign><line>2</line></clef></attributes>" +
                "<note><pitch><step>C</step><octave>4</octave></pitch><duration>2</duration><staff>1</staff></note>" +
                "<attributes><clef number='1'><sign>F</sign><line>4</line></clef></attributes>" +
                "<note><pitch><step>E</step><octave>3</octave></pitch><duration>2</duration><staff>1</staff></note></measure></part></score-partwise>";
            File.WriteAllText(clefPath, clef);
            BeatChart clefChart;
            Check(MusicXmlLoader.TryImport(clefPath, out clefChart, out error), "midmeasure clef score imports: " + error);
            Check(clefChart.SourceStaffClefs.Count == 2 && clefChart.SourceStaffClefs[0].Quarter == 0 &&
                clefChart.SourceStaffClefs[1].Quarter == 2 &&
                StaffNotation.StaffName(clefChart, 1, "1", 0).Contains("Treble") &&
                StaffNotation.StaffName(clefChart, 1, "1", 1).Contains("Treble") &&
                StaffNotation.StaffName(clefChart, 1, "1", 2).Contains("Bass"),
                "clef change takes effect at its printed beat, not earlier in the measure");
            Check(File.ReadAllText(clefPath) == clef, "clef score bytes remain unchanged");
            Console.WriteLine("MusicXML semantic checks passed; physical listening and instrument coverage remain separate tests.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine("FAIL: " + exception);
            return 1;
        }
        finally
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }
}
