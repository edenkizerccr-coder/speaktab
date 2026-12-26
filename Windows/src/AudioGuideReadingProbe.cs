using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class AudioGuideReadingProbe
{
    private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;
    private static object Call(ReaderForm reader, string name, params object[] args)
    {
        return typeof(ReaderForm).GetMethod(name, Fields).Invoke(reader, args);
    }
    private static void Set(ReaderForm reader, string field, object value)
    {
        typeof(ReaderForm).GetField(field, Fields).SetValue(reader, value);
    }
    private static T Get<T>(ReaderForm reader, string field)
    {
        return (T)typeof(ReaderForm).GetField(field, Fields).GetValue(reader);
    }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        Console.WriteLine("PASS: " + message);
    }

    private const string Gap = "Chord unclear. Last clear chord was D minor";
    private static BeatChart LegacyGuide()
    {
        var chart = BeatChart.FromMeasures("Original audio guide check", new[] {
            new ChordMeasure { ChordName = "D minor" }, new ChordMeasure { ChordName = "D minor" },
            new ChordMeasure { ChordName = "G major" }
        });
        chart.AudioSourcePath = "original-check.wav";
        chart.AudioPlaybackEndSeconds = 6;
        chart.PlaybackTempos.Add(new PlaybackTempo { Quarter = 0, Bpm = 120 });
        chart.AudioChordCues.Add(new AudioChordSegment { Start = 0, End = 3, Chord = "D minor" });
        chart.AudioChordCues.Add(new AudioChordSegment { Start = 3, End = 3.5, Chord = Gap });
        chart.AudioChordCues.Add(new AudioChordSegment { Start = 3.5, End = 4, Chord = "D minor" });
        chart.AudioChordCues.Add(new AudioChordSegment { Start = 4, End = 6, Chord = "G major" });
        chart.AudioLyricCues.Add(new AudioLyricCue { Start = .75, End = 2.6, Text = "First test line" });
        chart.AudioLyricCues.Add(new AudioLyricCue { Start = 2.6, End = 4.75, Text = "Next test line" });
        chart.Beats[6].ChordName = Gap;
        chart.SourceText = chart.Title + "\r\nChord guide estimated from audio analysis.\r\nMeasure 1. D minor.\r\nMeasure 2. D minor.\r\nMeasure 3. G major.";
        for (int i = 0; i < chart.Beats.Count; i++)
        {
            var step = chart.Beats[i];
            step.SpokenText = "Measure " + step.Bar + ", beat " + step.Beat + ". " + step.ChordName + ".";
            step.Detail = step.SpokenText;
            step.LyricCue = step.LyricText = i >= 1 && i < 5 ? "First test line" : i >= 5 && i < 10 ? "Next test line" : "";
        }
        return chart;
    }

    private static int Count(string text, string phrase)
    {
        return text.Split(new[] { phrase }, StringSplitOptions.None).Length - 1;
    }

    private static void CheckReading(ReaderForm reader)
    {
        var positions = Get<List<int>>(reader, "visiblePositionIndexes");
        var score = Get<StableScoreList>(reader, "eventList");
        var allRows = String.Join("\n", score.Items.Cast<object>().Select(Convert.ToString));
        Check(positions.Distinct().SequenceEqual(new[]{0,1,5,8}) &&
            Get<BeatChart>(reader, "beatChart").Beats.Count == 12,
            "Four event positions are readable while the saved twelve-beat timeline remains intact");
        Check(Count(allRows, "D minor") == 1 && Count(allRows, "G major") == 1 &&
            !allRows.Contains("Chord unclear") && !allRows.Contains("No chord"),
            "The score names the first chord and its one real change, including across a silent uncertainty");
        Check(Count(allRows, "First test line") == 1 && Count(allRows, "Next test line") == 1,
            "Each timed lyric line appears once across beats and the bar line");
        var source = Get<TextBox>(reader, "sourceBox").Text;
        Check(Count(source,"D minor") == 1 && Count(source,"G major") == 1 && !source.Contains("Chord unclear"),
            "The source view regenerates the repeated measure names from the saved guide");
        foreach (bool concise in new[] { false, true })
        {
            Set(reader, "conciseReading", concise);
            string held = (string)Call(reader, "ShortPositionForDisplay", 4);
            string full = (string)Call(reader, "FullBeatDescription", 6);
            string nextLine = (string)Call(reader, "AudioBeatDescription", 5);
            Check(!held.Contains("D minor") && !held.Contains("First test line") &&
                !full.Contains("Chord unclear") && !full.Contains("D minor") &&
                !nextLine.Contains("D minor") && nextLine.Contains("Next test line"),
                "Held and unresolved beats preserve location without repeating harmony or words, concise " + concise);
        }
        string saved = (string)Call(reader, "BuildExportText");
        Check(Count(saved,"D minor") == 1 && Count(saved,"G major") == 1 && !saved.Contains("Chord unclear") &&
            Count(saved,"First test line") == 1 && Count(saved,"Next test line") == 1,
            "The readable export contains exactly the two chord and two lyric events");
        Check(((string)Call(reader,"BuildDescriptionText")).Contains(saved.TrimEnd()),
            "Reopenable text includes the same change-only human-readable report");
        string measure = (string)Call(reader,"MeasureChordsAndLyricsText",5);
        Check(!measure.Contains("D minor") && !measure.Contains("Chord unclear") && measure.Contains("Next test line"),
            "Reviewing a later measure keeps its new line without restating a held chord");
        Set(reader, "nashvilleChoice", 2);
        Call(reader, "GoToGlobalPosition", 5, false);
        Check((int)Call(reader,"SelectedGlobalIndex") == 5, "A lyric-only beat is a real selected position");
        Check(((string)Call(reader, "HandleVoiceCommand", "what chord")).Contains("D minor"),
            "An explicit chord query identifies the current held chord");
        Check((int)Call(reader,"FindChordChange",1,1) == 8,
            "Next chord change skips the held chord, uncertainty and same-chord return");
    }

    private static void Press(ReaderForm reader, Keys keys)
    {
        var score = Get<StableScoreList>(reader, "eventList");
        score.Focus();
        Check(score.ContainsFocus, "The native score receives " + keys);
        var message = Message.Create(score.Handle, 0x100, (IntPtr)(int)(keys & Keys.KeyCode), IntPtr.Zero);
        if ((bool)Call(reader, "ProcessCmdKey", message, keys)) return;
        var e = new KeyEventArgs(keys);
        Call(reader, "OnReaderKeyDown", score, e);
        Check(e.SuppressKeyPress, "The Reader handles " + keys);
    }

    private static void At(ReaderForm reader, int index)
    {
        Check((int)Call(reader, "SelectedGlobalIndex") == index, "Selected original position " + index);
    }

    private static void CheckSparseKeyboard(ReaderForm reader)
    {
        var chart = BeatChart.FromMeasures("Original sparse guide", Enumerable.Range(0,4)
            .Select(i => new ChordMeasure { ChordName="D minor" }).ToArray());
        chart.AudioSourcePath="original-sparse-check.wav";
        chart.AudioPlaybackEndSeconds=8;
        chart.PlaybackTempos.Add(new PlaybackTempo { Quarter=0, Bpm=120 });
        chart.AudioChordCues.Add(new AudioChordSegment { Start=0, End=5.5, Chord="D minor" });
        chart.AudioChordCues.Add(new AudioChordSegment { Start=5.5, End=6, Chord=Gap });
        chart.AudioChordCues.Add(new AudioChordSegment { Start=6, End=7, Chord="D minor" });
        chart.AudioChordCues.Add(new AudioChordSegment { Start=7, End=8, Chord="G major" });
        chart.Beats[11].ChordName=Gap;
        chart.Beats[14].ChordName=chart.Beats[15].ChordName="G major";
        var line=new AudioLyricCue { Start=5.1, End=5.95, Text="echo echo" };
        line.Words.Add(new AudioLyricWord { Start=5.1, End=5.45, Text="echo" });
        line.Words.Add(new AudioLyricWord { Start=5.6, End=5.9, Text="echo" });
        chart.AudioLyricCues.Add(line);
        Call(reader,"DisplayBeatChart",chart,chart.AudioSourcePath,false);
        reader.Show();
        try
        {
            var score=Get<StableScoreList>(reader,"eventList");
            var positions=Get<List<int>>(reader,"visiblePositionIndexes");
            Check(positions.Distinct().SequenceEqual(new[]{0,10,11,14}),
                "Only changed harmony or supplied lyric onsets have native rows, including two genuine word repetitions");
            Call(reader,"GoToGlobalPosition",0,true);
            Press(reader,Keys.Alt|Keys.Right); At(reader,14);
            Check(score.SelectedItem.ToString().Contains("G major"),"A chord-only arrival immediately identifies its new harmony");
            Press(reader,Keys.Alt|Keys.Left); At(reader,0);
            Check(score.SelectedItem.ToString().Contains("D minor"),"Previous change also identifies a standalone opening chord");
            Press(reader,Keys.Right); At(reader,10);
            Check(score.SelectedItem.ToString().StartsWith("Measure 3, beat 3.") && score.SelectedItem.ToString().Contains("echo"),
                "A measure beginning with two empty beats first presents its original beat 3");
            Press(reader,Keys.Alt|Keys.Shift|Keys.C);
            Check(Get<TextBox>(reader,"statusBox").Text.Contains("D minor"),"Current chord reports held harmony on the selected lyric-only beat");
            Press(reader,Keys.Right); At(reader,11);
            Check(score.SelectedItem.ToString().Contains("echo"),"The separately sung second word remains selectable");
            Press(reader,Keys.Alt|Keys.Shift|Keys.C);
            Check(Get<TextBox>(reader,"statusBox").Text.Contains(Gap),"Current chord reports uncertainty on the selected lyric-only beat");
            Press(reader,Keys.Right); At(reader,14);
            Check(score.SelectedItem.ToString().StartsWith("Measure 4, beat 3."),"Original beat and measure numbers follow the quiet stretch");
            Press(reader,Keys.Left); At(reader,11);
            Press(reader,Keys.Left); At(reader,10);
            Press(reader,Keys.Left); At(reader,0);
            Press(reader,Keys.Control|Keys.Shift|Keys.Down); At(reader,10);
            Press(reader,Keys.Control|Keys.Shift|Keys.Up); At(reader,0);
            Press(reader,Keys.Control|Keys.Right); At(reader,10);
            Press(reader,Keys.Control|Keys.Right); At(reader,14);
            Press(reader,Keys.Control|Keys.Left); At(reader,10);
            Press(reader,Keys.Control|Keys.Left); At(reader,0);
            string source=Get<TextBox>(reader,"sourceBox").Text;
            string report=(string)Call(reader,"BuildExportText");
            Check(!source.Contains("Measure 2.") && source.Contains("Measure 3. Beat 3.") && Count(source,"echo")==2,
                "Generated source omits the silent measure and keeps the real position and both lyric events");
            Check(!report.Contains("## M2") && !report.Contains("## Measure 2") && Count(report,"echo")==2 &&
                !System.Text.RegularExpressions.Regex.IsMatch(report,@"(?im)^\s*(?:B|Beat\s+)\d+[ .:]*$"),
                "The readable export has no empty beat or silent measure headings");
            string saved=(string)Call(reader,"BuildDescriptionText");
            var state=SavedReadingStore.Decode(saved);
            Check(state.Chart.Beats.Count==16 && state.Chart.AudioPlaybackEndSeconds==8,"Saving preserves the complete source timeline");
            string path=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"original-sparse-"+Guid.NewGuid()+".txt");
            System.IO.File.WriteAllText(path,saved);
            try
            {
                reader.OpenPath(path);
                Check(Get<List<int>>(reader,"visiblePositionIndexes").Distinct().SequenceEqual(new[]{0,10,11,14}) &&
                    (string)Call(reader,"BuildExportText")==report,"Reopening restores identical visible positions and readable text");
            }
            finally {System.IO.File.Delete(path);}
        }
        finally {reader.Hide();}
    }

    private static void CheckPlayback(ReaderForm reader)
    {
        var status = Get<TextBox>(reader, "statusBox");
        var live = Get<Label>(reader, "liveChordRegion");
        Set(reader, "followPlayback", false);
        Call(reader,"UpdateAudioPlaybackCue",.9);
        Check(status.Text.Contains("D minor") && status.Text.Contains("First test line") && live.Text=="D minor",
            "Deliberately starting within a line shows its chord and lyric with only the chord announced");
        Call(reader,"UpdateAudioPlaybackCue",2.7);
        Check(status.Text=="Lyrics: Next test line" && live.Text=="D minor",
            "A new line over the held chord updates only the lyrics");
        Call(reader,"UpdateAudioPlaybackCue",3.1);
        Call(reader,"UpdateAudioPlaybackCue",3.7);
        Check(!status.Text.Contains("D minor") && !status.Text.Contains("unclear") && !status.Text.Contains("test line"),
            "Uncertainty and returning to the previous harmony have no repeated chord or line");
        Call(reader,"UpdateAudioPlaybackCue",4.1);
        Check(status.Text=="G major" && live.Text=="G major", "A genuine chord change names the new chord without repeating the active line");
        Call(reader,"UpdateAudioPlaybackCue",5.1);
        Check(!status.Text.Contains("test line") && !status.Text.Contains("G major"), "Ending a lyric clears its words without restating the chord");
        Set(reader,"quietPlaybackAnnouncements",true);
        string quiet = status.Text;
        Call(reader,"UpdateAudioPlaybackCue",4.1);
        Check(status.Text==quiet, "Quiet playback suppresses automatic updates");
        Set(reader,"quietPlaybackAnnouncements",false);
        Call(reader,"UpdateAudioPlaybackCue",4.1);
        Check(!status.Text.Contains("G major"), "Re-enabling feedback does not announce an unchanged chord");
        reader.Show();
        var score = Get<StableScoreList>(reader,"eventList");
        Set(reader,"followPlayback",true);
        score.Focus();
        Check(score.ContainsFocus, "The private test desktop focuses the score");
        string before = live.Text;
        Call(reader,"UpdateAudioPlaybackCue",.9);
        Check(status.Text.Contains("D minor") && live.Text==before,
            "Focused native score follow and the live region do not both announce the same chord");
        reader.Hide();
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            BeatChart chart = LegacyGuide();
            string stale = SavedReadingStore.Encode("Obsolete saved text: D minor. D minor.",new SavedReadingData {
                Chart=chart,SourceText=chart.SourceText,SourcePath=chart.AudioSourcePath,SourceExtension=".wav"
            });
            string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "audio-reading-check-" + Guid.NewGuid() + ".txt");
            System.IO.File.WriteAllText(path,stale);
            try
            {
                using (ReaderForm reader = ReaderProbeSetup.Create())
                {
                    reader.OpenPath(path);
                    CheckReading(reader);
                    CheckPlayback(reader);
                    CheckSparseKeyboard(reader);
                }
            }
            finally { System.IO.File.Delete(path); }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
