using System;
using System.IO;
using System.Linq;
using AccessibleGuitarTabReader;

// Exercises a different, authored drum-kit score and a temporary copy with
// explicit hand markings. The transformed copy is never added to the package.
internal static class DrumGeneralization168Probe
{
    private static void Check(bool result, string description)
    {
        if (!result) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }

    private static BeatChart Import(string path)
    {
        BeatChart chart;
        string error;
        if (!MusicXmlLoader.TryImport(path, out chart, out error))
            throw new Exception("Could not import drum fixture: " + error);
        return chart;
    }

    private static string WithoutAuthoredMetadata(string xml)
    {
        int miscellaneous = xml.IndexOf("<miscellaneous>", StringComparison.Ordinal);
        if (miscellaneous >= 0)
        {
            int end = xml.IndexOf("</miscellaneous>", miscellaneous,
                StringComparison.Ordinal);
            if (end < 0) throw new Exception("Unclosed sample metadata");
            xml = xml.Remove(miscellaneous,
                end + "</miscellaneous>".Length - miscellaneous);
        }
        return xml;
    }

    private static string WithWrittenSticking(string source)
    {
        string xml = WithoutAuthoredMetadata(File.ReadAllText(source));
        int firstNote = xml.IndexOf("<note>", StringComparison.Ordinal);
        if (firstNote < 0) throw new Exception("Sample has no note");
        xml = xml.Insert(firstNote,
            "<direction><direction-type><words>R L R L</words></direction-type></direction>\n");
        int noteEnd = xml.IndexOf("</note>", firstNote, StringComparison.Ordinal);
        if (noteEnd < 0) throw new Exception("Sample has an unclosed first note");
        xml = xml.Insert(noteEnd,
            "<notations><technical><fingering>R</fingering></technical></notations>");
        return xml;
    }

    private static string WithGenericSnareHit(string source)
    {
        string xml = WithoutAuthoredMetadata(File.ReadAllText(source));
        xml = xml.Replace("<part-name>Drum kit</part-name>",
            "<part-name>Snare exercises</part-name>");
        xml = xml.Replace("<score-instrument id=\"P1_D36\">",
            "<score-instrument id=\"P1_UNUSED\"><instrument-name>Metronome</instrument-name></score-instrument>" +
            "<score-instrument id=\"P1_D36\">");
        xml = xml.Replace("<instrument-name>Acoustic Snare</instrument-name>",
            "<instrument-name>Hit</instrument-name>");
        xml = xml.Replace("<instrument-name>Open Hi-Hat</instrument-name>",
            "<instrument-name>Rim click</instrument-name>");
        int hit = xml.IndexOf("<instrument id=\"P1_D38\" />", StringComparison.Ordinal);
        if (hit < 0) throw new Exception("Sample has no played snare ID");
        int noteEnd = xml.IndexOf("</note>", hit, StringComparison.Ordinal);
        if (noteEnd < 0) throw new Exception("Sample has an unclosed played snare note");
        xml = xml.Insert(noteEnd,
            "<notations><articulations><accent /></articulations>" +
            "<ornaments><tremolo type=\"single\">1</tremolo></ornaments></notations>");
        return xml;
    }

    private static int Main()
    {
        string temporary = Path.Combine(Path.GetTempPath(),
            "SpeakTab-kit-sticking-" + Guid.NewGuid().ToString("N") + ".musicxml");
        try
        {
            string source = Path.Combine("Samples", "15-Drum-kit.musicxml");
            Check(File.Exists(source), "Distinct authored drum-kit sample is available");
            var kit = Import(source);
            Check(kit.SelectedPartName == "Drum kit" &&
                !(kit.SourceInstrumentName ?? "").Contains("Metronome"),
                "Drum-kit source keeps its selected part identity");
            Check(kit.PlaybackTempos.Any(t => Math.Abs(t.Bpm - 80.0) < 0.001),
                "Supplied 80 BPM tempo remains available");
            Check(kit.Beats.Any(b => b.PlaybackNotes.Any(n =>
                (n.UnpitchedName ?? "").IndexOf("snare", StringComparison.OrdinalIgnoreCase) >= 0)) &&
                kit.Beats.Any(b => b.PlaybackNotes.Any(n =>
                (n.UnpitchedName ?? "").IndexOf("hi-hat", StringComparison.OrdinalIgnoreCase) >= 0)),
                "Distinct drum-kit score retains snare and hi-hat names");

            File.WriteAllText(temporary, WithWrittenSticking(source));
            var marked = Import(temporary);
            Check(marked.PlaybackTempos.Any(t => Math.Abs(t.Bpm - 80.0) < 0.001),
                "Explicit tempo survives in score with hand markings");
            Check(marked.Beats.Any(b => (b.SpokenText ?? "").Contains("written fingering R")) &&
                marked.Beats.Any(b => (b.SpokenText ?? "").Contains("R L R L")),
                "Written R/L fingering and direction remain readable at their source positions");
            Check((marked.PercussionSourceNotice ?? "").Contains(
                "Possible right/left hand or sticking text was found") &&
                !(marked.PercussionSourceNotice ?? "").Contains("no supplied R/L"),
                "Supplied hand text suppresses the missing-sticking notice without inventing a pattern");

            File.WriteAllText(temporary, WithGenericSnareHit(source));
            var generic = Import(temporary);
            Check(generic.SelectedPartName == "Snare exercises" &&
                !(generic.SourceInstrumentName ?? "").Contains("Metronome"),
                "Unused first-listed Metronome cannot replace the selected snare part identity");
            Check(generic.Beats.Any(b => b.PlaybackNotes.Any(n =>
                n.UnpitchedName == "Snare hit")) &&
                generic.Beats.Any(b => b.PlaybackNotes.Any(n =>
                n.UnpitchedName == "Rim click")),
                "Generic played Hit is named by snare context while a specific rim label survives");
            Check(generic.Beats.Any(b => (b.SpokenText ?? "").Contains("accent") &&
                (b.SpokenText ?? "").Contains("tremolo")),
                "Specific source accent and single-stroke tremolo stay with a named hit");
            Console.WriteLine("Distinct drum-kit and temporary marked fixture passed; no private score copied.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetBaseException());
            return 1;
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch { }
        }
    }
}
