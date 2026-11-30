using System;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class HarmonicaTabProbe
{
    private static void Check(bool pass, string message)
    {
        if (!pass) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }
    private static BeatChart Parse(string text)
    {
        BeatChart chart; string reason;
        Check(HarmonicaTabLoader.TryParse(text, out chart, out reason), "harmonica tab parses: " + reason);
        return chart;
    }
    [STAThread]
    private static void Main()
    {
        string example = "Harmonica tab\nHarmonica key: C\nTitle: Hole reference\n+4 -4 4 -4 | +5 r -5 | -4' +8' -3''' +4' (123) 4*";
        BeatChart chart = Parse(example);
        Check(chart.SourceText == example && chart.SourceInstrumentName == "Harmonica" &&
            chart.SelectedPartName == "Harmonica" && chart.TimingIsInferred,
            "original source, part and inferred timing are explicit");
        Check(chart.Beats.Take(4).SelectMany(b => b.PlaybackNotes).Select(n => n.Midi).SequenceEqual(new[] { 72, 74, 72, 74 }),
            "C Richter hole 4 blow/draw pitches are C5 and D5");
        Check(chart.Beats.Skip(4).Take(3).SelectMany(b => b.PlaybackNotes).Select(n => n.Midi).SequenceEqual(new[] { 76, 77 }) &&
            chart.Beats[5].PlaybackRests.Count == 1, "written rest is silent between hole 5 blow/draw");
        Check(chart.Beats.Skip(7).Take(3).SelectMany(b => b.PlaybackNotes).Select(n => n.Midi).SequenceEqual(new[] { 73, 87, 68 }),
            "supported draw and blow bends have defined semitone pitches");
        Check(chart.Beats.Skip(10).All(b => b.PlaybackNotes.Count == 0) && chart.ImportNotice.Contains("Unsupported") &&
            chart.Beats.Skip(10).All(b => b.SpokenText.Contains("unsupported")),
            "impossible blow bend, chord and chromatic slide remain visible without guessed notes");
        Check(chart.PlaybackMeasures.Count == 3 && chart.PlaybackMeasures[0].AfterStep == 4 &&
            chart.PlaybackMeasures[1].AfterStep == 7 && chart.PlaybackEndQuarter == chart.Beats.Count,
            "barlines create measure boundaries and each symbol takes one inferred beat");
        Check(chart.Beats.Where(b => b.PlaybackNotes.Count > 0).All(b => b.PlaybackNotes[0].MidiProgram == 22 &&
            b.PlaybackNotes[0].SourceInstrumentName == "Harmonica"), "GM program 23 and source identity reach each playable note");
        BeatChart g = Parse("Harmonica tab\nHarmonica key: G\n+4 -4 +5 -5");
        Check(g.Beats.SelectMany(b => b.PlaybackNotes).Select(n => n.Midi).SequenceEqual(new[] { 79, 81, 83, 84 }),
            "selected G harmonica transposes hole pitches without changing blow/draw positions");
        BeatChart slash = Parse("Harmonica tab\nHarmonica key: C\n+4/-4/4/-4");
        Check(slash.Beats.SelectMany(b => b.PlaybackNotes).Select(n => n.Midi).SequenceEqual(new[] { 72, 74, 72, 74 }) &&
            slash.SourceText.Contains("+4/-4/4/-4"), "common slash-separated blow/draw sequence is read without changing source text");
        BeatChart rejected; string why;
        Check(!HarmonicaTabLoader.TryParse("Harmonica tab\n+4 -4", out rejected, out why) && why.Contains("key"),
            "missing harp key is reported rather than assumed");
        Check(!HarmonicaTabLoader.TryParse("Harmonica tab\nHarmonica key: C\nPaddy Richter tuning\n+4 -4", out rejected, out why) &&
            why.Contains("alternate"), "alternate tuning is rejected rather than given standard pitches");
        Check(!HarmonicaTabLoader.TryParse("Harmonica tab\nHarmonica key: C\nChromatic harmonica\n+4 -4", out rejected, out why) &&
            why.Contains("chromatic"), "chromatic instrument is rejected rather than given diatonic pitches");
        Check(!HarmonicaTabLoader.IsHarmonicaTab("Intro (w/harmonica): D A D A G A D G D A D"),
            "guitar chord cue alone is not harmonica tablature");
        Check(HarmonicaTabLoader.LooksLikeUnlabeledHoleTab("+4 -4 4 -4 | +5 r -5") &&
            HarmonicaTabLoader.LooksLikeUnlabeledHoleTab("4/-4/4/-4"),
            "clear unlabeled hole-number tab reaches the key chooser");
        Check(!HarmonicaTabLoader.LooksLikeUnlabeledHoleTab("| C | G | Am | F |") &&
            !HarmonicaTabLoader.LooksLikeUnlabeledHoleTab("e|--0--2--3--|\nB|-----------|\nG|-----------|\nD|-----------|\nA|-----------|\nE|-----------|") &&
            !HarmonicaTabLoader.LooksLikeUnlabeledHoleTab("1 4 5 | 1 4 5"),
            "ordinary chord charts, six-string guitar tab and unsigned scale numbers do not trigger the key chooser");
        Check(HarmonicaTabLoader.NeedsKeyChoice("Harmonica tab\n+4 -4 +5") &&
            !HarmonicaTabLoader.NeedsKeyChoice(example),
            "labeled harmonica tab asks for a key only when the key line is missing");
        string normalized, normalizeReason;
        Check(WebTabClipboard.TryNormalizeCopiedText("+4 -4 4 -4 | +5 r -5", null, out normalized, out normalizeReason) &&
            normalized == "+4 -4 4 -4 | +5 r -5" && HarmonicaTabLoader.LooksLikeUnlabeledHoleTab(normalized),
            "Ctrl+Shift+V clipboard normalization passes clear hole-number tab to the key chooser");
        Check(WebTabClipboard.TryNormalizeCopiedText("Harmonica tab\n+4 -4 +5", null, out normalized, out normalizeReason) &&
            HarmonicaTabLoader.NeedsKeyChoice(normalized),
            "Ctrl+Shift+V clipboard normalization passes labeled harmonica tab with unknown key to the chooser");
        Check(WebTabClipboard.TryNormalizeCopiedText("| C | G | Am | F |", null, out normalized, out normalizeReason) &&
            !HarmonicaTabLoader.LooksLikeUnlabeledHoleTab(normalized) &&
            WebTabClipboard.TryNormalizeCopiedText("e|--0--2--3--|\nB|-----------|\nG|-----------|\nD|-----------|\nA|-----------|\nE|-----------|", null, out normalized, out normalizeReason) &&
            !HarmonicaTabLoader.LooksLikeUnlabeledHoleTab(normalized),
            "ordinary copied chord charts and six-string guitar tab keep their existing paste route");
        string html = "<html><body><p>Here are the harmonica tabs in C for <em>Amazing Grace</em>:</p>" +
            "<div><p class=\"font-tab-format\">6 7 7 8 7 8 -8 7 -6 6</p>" +
            "<p class=\"font-tab-format\">6 7 7 8 7 8 -8 9 9</p></div>" +
            "<p>Level 2 begins here.</p><p class=\"font-tab-format\">+4 +5 +6 +7</p></body></html>";
        string web;
        Check(HarmonicaTabLoader.TryExtractWebTab(html, out web) && web.Contains("Amazing Grace") &&
            !web.Contains("+4 +5 +6 +7"), "web extraction keeps first arrangement and excludes alternate levels");
        var page = SongDownloads.InspectBytes(new Uri("https://www.harmonica.com/4-levels-of-amazing-grace/"),
            Encoding.UTF8.GetBytes(html), "text/html");
        Check(page.ChartText == web && page.Material.Contains("harmonica"), "web download routes to harmonica reading");
        BeatChart webChart = Parse(web);
        Check(webChart.Beats.Take(10).SelectMany(b => b.PlaybackNotes).Select(n => n.Midi).SequenceEqual(
            new[] { 79, 84, 84, 88, 84, 88, 86, 84, 81, 79 }), "authentic first line has correct C Richter pitches");
        Check(ComposerInstruments.Program(ComposerInstruments.Template(28)[0]) == 22 &&
            ComposerInstruments.Template(28)[0].Tuning.Length == 0 &&
            ComposerInstruments.Template(29).Select(p => p.Kind).SequenceEqual(new[] { "Guitar", "Harmonica" }),
            "Composer templates provide proper pitched harmonica without fabricated guitar strings");
        string soundName;
        Check(MultiInstrumentPlayback.TryGetSoundName(new BeatChart { SourceInstrumentName = "Mouth organ" }, out soundName) &&
            soundName.StartsWith("Harmonica"), "mouth organ alias uses Harmonica sound instead of Organ");
        using (var dialog = new HarmonicaTabImportForm("+4 -4 +5"))
        {
            var combo = dialog.Controls.Cast<Control>().SelectMany(Children).OfType<ComboBox>().First(c => c.AccessibleName.Contains("Key printed"));
            var text = dialog.Controls.Cast<Control>().SelectMany(Children).OfType<TextBox>().First(c => c.AccessibleName.Contains("hole-number"));
            Check(combo.TabIndex == 0 && combo.SelectedIndex == -1 && text.Text == "+4 -4 +5",
                "general tab reading pre-fills the hole-number text and asks for the printed harmonica key");
        }
        using (var reader = ReaderProbeSetup.Create())
        {
            var source = (TextBox)typeof(ReaderForm).GetField("sourceBox", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(reader);
            source.Text = example;
            typeof(ReaderForm).GetMethod("ParseText", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(reader, new object[] { false });
            var loaded = (BeatChart)typeof(ReaderForm).GetField("beatChart", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(reader);
            Check(loaded != null && loaded.SelectedPartName == "Harmonica" && loaded.Beats.Count == chart.Beats.Count,
                "Reader Ctrl+Enter path opens explicit harmonica tab as a playable part");
            var leaves = reader.MainMenuStrip.Items.Cast<ToolStripMenuItem>().First(i => i.Text.Contains("File"))
                .DropDownItems.OfType<ToolStripMenuItem>().SelectMany(i => i.DropDownItems.OfType<ToolStripMenuItem>())
                .Select(i => i.Text.ToLowerInvariant()).ToArray();
            Check(!leaves.Any(i => i.Contains("harmonica")),
                "File keeps one general tab-reading route rather than a separate harmonica menu leaf");
        }
    }
    private static System.Collections.Generic.IEnumerable<Control> Children(Control root)
    {
        foreach (Control child in root.Controls) { yield return child; foreach (Control nested in Children(child)) yield return nested; }
    }
}
