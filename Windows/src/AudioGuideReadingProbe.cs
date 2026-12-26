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

    [STAThread]
    private static int Main()
    {
        try
        {
            using (ReaderForm reader = ReaderProbeSetup.Create())
            {
                BeatChart chart = BeatChart.FromMeasures("Original audio guide check", new[] {
                    new ChordMeasure { ChordName = "D minor" }, new ChordMeasure { ChordName = "D minor" }
                });
                chart.AudioSourcePath = "original-check.wav";
                chart.AudioChordCues.Add(new AudioChordSegment { Start = 0, End = 4, Chord = "D minor" });
                chart.AudioLyricCues.Add(new AudioLyricCue { Start = .25, End = 1.5, Text = "First test line" });
                chart.AudioLyricCues.Add(new AudioLyricCue { Start = 1.5, End = 2.25, Text = "Second test line" });
                chart.Beats[1].LyricCue = "First test line";
                chart.Beats[1].LyricText = "First test line";
                chart.Beats[6].ChordName = "No chord";
                chart.Beats[7].ChordName = "";
                Call(reader, "DisplayBeatChart", chart, null, false);
                var positions = Get<List<int>>(reader, "visiblePositionIndexes");
                var score = Get<StableScoreList>(reader, "eventList");
                for (int index = 0; index < chart.Beats.Count; index++)
                {
                    string expected = index < 6 ? "D minor" : "No chord identified";
                    int row = positions.IndexOf(index);
                    Check(row >= 0 && score.Items[row].ToString().Contains(expected) &&
                        ((string)Call(reader, "FullBeatDescription", index)).Contains(expected),
                        "Score row and full beat explanation contain harmony at position " + (index + 1));
                }
                foreach (bool concise in new[] { false, true })
                {
                    Set(reader, "conciseReading", concise);
                    string description = (string)Call(reader, "ShortPositionForDisplay", 1);
                    Check(description.Contains("D minor") && description.Contains("First test line"),
                        "Beat explanation includes harmony and lyrics with concise mode " + concise);
                }
                string saved = (string)Call(reader, "BuildExportText");
                Check(saved.Contains("First test line") && saved.Contains("No chord identified") &&
                    saved.Split(new[] { "D minor" }, StringSplitOptions.None).Length > 6,
                    "Saved human-readable text includes ongoing harmony and lyrics");
                string reopenable = (string)Call(reader, "BuildDescriptionText");
                Check(reopenable.Contains(saved.TrimEnd()), "Reopenable text keeps the human-readable harmony and lyrics");
                Console.WriteLine("Saved beat example: " + saved.Split(new[] { "\r\n", "\n" },
                    StringSplitOptions.RemoveEmptyEntries).First(line => line.Contains("First test line")));
                Check(((string)Call(reader, "MeasureChordsAndLyricsText", 1)).Contains("First test line"),
                    "Measure chord and lyric review includes timed words");
                var status = Get<TextBox>(reader, "statusBox");
                Call(reader, "UpdateAudioPlaybackCue", .9);
                Check(status.Text.Contains("D minor") && status.Text.Contains("First test line"), "Seeking into a lyric line shows the active chord and words");
                var live = Get<Label>(reader, "liveChordRegion");
                Check(live.Text == "D minor", "The live region announces harmony without speaking over the recorded words");
                Call(reader, "UpdateAudioPlaybackCue", 1.5);
                Check(status.Text.Contains("Second test line") && !status.Text.Contains("First test line"), "Lyrics advance at their boundary over an unchanged chord");
                Call(reader, "UpdateAudioPlaybackCue", 2.25);
                Check(status.Text == "D minor", "Ending a lyric removes the words while retaining the sounding harmony");
                Call(reader, "UpdateAudioPlaybackCue", .7);
                Check(status.Text.Contains("First test line"), "Returning to an earlier loop position restores its current words");
                Set(reader, "quietPlaybackAnnouncements", true);
                Call(reader, "UpdateAudioPlaybackCue", 1.6);
                Check(!status.Text.Contains("Second test line"), "Quiet playback suppresses follow announcements");
                var locale = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale");
                var language = locale.GetField("language", BindingFlags.Static | BindingFlags.NonPublic);
                object previous = language.GetValue(null);
                try
                {
                    foreach (string culture in new[] { "en-US", "it-IT" })
                    {
                        language.SetValue(null, culture);
                        Call(reader, "ClassifyEmptyMeasures");
                        Check(Get<HashSet<int>>(reader, "emptyMeasureChoices").Count == 0 &&
                            ((string)Call(reader, "AudioBeatDescription", 7)).Contains(
                                culture == "it-IT" ? "Nessun accordo identificato" : "No chord identified"),
                            "Skip empty measures keeps unclear audio beats in " + culture);
                    }
                }
                finally { language.SetValue(null, previous); }

                const string unclear = "Chord unclear. Last clear chord was D minor";
                chart.AudioChordCues[0].End = 3;
                chart.AudioChordCues.Add(new AudioChordSegment { Start = 3, End = 4, Chord = unclear });
                chart.Beats[6].ChordName = unclear;
                Set(reader, "nashvilleChoice", 2);
                Set(reader, "quietPlaybackAnnouncements", false);
                Call(reader, "RebuildMeasureChoices", 6);
                int unclearRow = positions.IndexOf(6);
                string rowText = score.Items[unclearRow].ToString();
                string beatText = (string)Call(reader, "FullBeatDescription", 6);
                Check(rowText.EndsWith(unclear + ".", StringComparison.Ordinal) &&
                    beatText.Contains(unclear + ".") && !beatText.Contains("Nashville"),
                    "Nashville mode preserves an unresolved cue and its previous chord in the score and full explanation");
                Call(reader, "GoToGlobalPosition", 6, false);
                Check((string)Call(reader, "HandleVoiceCommand", "what chord") == unclear + ".",
                    "The spoken chord query reports the unresolved current harmony");
                Call(reader, "UpdateAudioPlaybackCue", 3.25);
                Check(status.Text == unclear && live.Text == unclear,
                    "Playback preserves the exact unresolved cue without treating the previous chord as a current Nashville number");
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
