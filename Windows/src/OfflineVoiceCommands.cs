using System;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader
{
    public partial class ReaderForm
    {
        public static string OriginalScoreForParts(string path, string sourceExtension)
        {
            if (String.IsNullOrEmpty(path)) return null;
            if (IsGuitarProPath(path)) return path;
            if (!IsGuitarProPath("score" + sourceExtension)) return null;
            string stem = System.Text.RegularExpressions.Regex.Replace(System.IO.Path.GetFileNameWithoutExtension(path), @"-accessible-reading(?:-\d+)?$", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            string original = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(path), stem + sourceExtension);
            return System.IO.File.Exists(original) ? original : null;
        }
        private bool skipEmptyMeasures = true;
        private readonly System.Collections.Generic.HashSet<int> emptyMeasureChoices = new System.Collections.Generic.HashSet<int>();
        private void ClassifyEmptyMeasures()
        {
            emptyMeasureChoices.Clear();
            for (int choice = 0; choice < measureChoices.Count; choice++)
            {
                if (IsChordGuideReading())
                {
                    if (!measureChoices[choice].PositionIndexes.Exists(staticFirstRow.ContainsKey))
                        emptyMeasureChoices.Add(choice);
                    continue;
                }
                bool content = false;
                foreach (int i in measureChoices[choice].PositionIndexes)
                {
                    int[] frets = beatChart == null ? document.Events[i].Frets : beatChart.Beats[i].Frets;
                    if (frets != null && Array.Exists(frets, f => f >= 0)) { content = true; break; }
                    if (beatChart != null)
                    {
                        var b = beatChart.Beats[i];
                        if (b.PlaybackNotes.Count > 0 || (b.IsChange && !String.IsNullOrWhiteSpace(b.ChordName)) || (beatChart.TimingIsInferred && !String.IsNullOrWhiteSpace(b.ChordName)) || !String.IsNullOrWhiteSpace(b.LyricText) || !String.IsNullOrWhiteSpace(b.LyricCue) || System.Text.RegularExpressions.Regex.IsMatch(b.SpokenText ?? "", @"\b(?:muted|dead note)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase)) { content = true; break; }
                    }
                    else if (document.Events[i].ReadingNotes.Count > 0) { content = true; break; }
                }
                if (!content) emptyMeasureChoices.Add(choice);
            }
        }
        private int NavigationStart(int position)
        {
            if (!skipEmptyMeasures || position < 0 || position >= choiceIndexForPosition.Count || !emptyMeasureChoices.Contains(choiceIndexForPosition[position])) return position;
            for (int i = choiceIndexForPosition[position] + 1; i < measureChoices.Count; i++) if (!emptyMeasureChoices.Contains(i)) return measureChoices[i].PositionIndexes[0];
            for (int i = choiceIndexForPosition[position] - 1; i >= 0; i--) if (!emptyMeasureChoices.Contains(i)) return measureChoices[i].PositionIndexes[0];
            return position;
        }
        private void AnnounceSkippedMeasures(int count)
        {
            if (count < 4 || eventList.SelectedIndex < 0 || IsChordGuideReading()) return;
            string notice = " Skipped " + count + " empty measures. Original measure numbers and timing are preserved.";
            eventList.Items[eventList.SelectedIndex] = Convert.ToString(eventList.SelectedItem) + notice;
            statusBox.Text = SelectedStringStatus();
        }
        public static string LeadingRestNotice(BeatChart chart)
        {
            if (chart == null) return "";
            int first = chart.Beats.FindIndex(b => b.PlaybackNotes.Count > 0 || (b.Frets != null && Array.Exists(b.Frets, f => f >= 0)));
            if (first <= 0) return "";
            var earlier = new System.Collections.Generic.HashSet<int>(); for (int i=0;i<first;i++) earlier.Add(chart.Beats[i].Bar);
            return "This part's first supplied pitched notes are in measure " + chart.Beats[first].Bar + "; " + earlier.Count + " earlier measures have no pitched notes. Ctrl+G jumps to a measure. Say next played note in Voice control to skip positions without supplied pitches.";
        }
        private string NextPlayedNote()
        {
            if (PositionCount() == 0) return "Open a chart first.";
            for (int i = Math.Max(-1, SelectedGlobalIndex()) + 1; i < PositionCount(); i++)
            {
                int[] frets = beatChart == null ? document.Events[i].Frets : beatChart.Beats[i].Frets;
                if (!IsQuietTiePosition(i)&&((frets != null && Array.Exists(frets, f => f >= 0)) || (beatChart != null && beatChart.Beats[i].PlaybackNotes.Count > 0)))
                { StopPlayback(); GoToGlobalPosition(i, true); voiceStringIndex = -1; return SelectedStringStatus(); }
            }
            return "No later supplied pitched note in this part. Your position is unchanged.";
        }
        private string QueueOfflineDialog(Action action, string message)
        {
            BeginInvoke((MethodInvoker)delegate { if (!IsDisposed && Enabled) action(); });
            return message;
        }
        private string HandleAdditionalOfflineCommand(string command)
        {
            if(command=="read practice note"||command=="next practice note"||command=="previous practice note")return ReadPracticeNoteCommand(command);
            string staffResult=HandlePianoStaffCommand(command);if(staffResult!=null)return staffResult;
            if(command=="loop settings")return QueueOfflineDialog(ShowMeasureLoop,"Opening loop range and optional speed increases. Escape cancels without changes.");
            if (command == "next played note") return NextPlayedNote();
            if (command == "voice help" || command == "list commands")
                return VoiceNavigationForm.ExactPhraseHelp;
            if (command == "open file") return QueueOfflineDialog(QueueOpenDialog, "Opening the file chooser. Choose a file or press Escape to cancel.");
            if (command == "keyboard help") return QueueOfflineDialog(ShowHelp, "Opening keyboard help. Press Escape to return.");
            if (command == "user guide") return QueueOfflineDialog(delegate { ShowReleaseDocument("SpeakTab User Guide.txt", "User guide"); }, "Opening the user guide. Press Escape to return.");
            if (command == "current playback speed") return "Playback speed " + playbackSpeed + " percent.";
            string chordResult = HandleVoiceChordCommand(command);
            if (chordResult != null) return chordResult;
            if (PositionCount() == 0)
            {
                foreach (string phrase in new[] { "save reading", "where am i", "read details", "read source", "read lyrics", "read tempo", "read tuning", "read strings", "which strings are played this beat", "read measure strings", "explain this", "bookmark here", "go to bookmark", "count in on", "count in off", "loop this measure", "next beat", "previous beat" })
                    if (command == phrase) return "Open a chart first.";
                if (command.StartsWith("explain ", StringComparison.Ordinal)) return "Open a chart first.";
                return null;
            }
            int selected = Math.Max(0, SelectedGlobalIndex());
            if (command == "save reading") { SaveCurrentWorkspace(null); return statusBox.Text; }
            if (command == "where am i")
            {
                // A location command must stay short. The separate Explain this
                // beat command reads the notes and markings at this position.
                // Keep the reader's context in sync as the former report did, so
                // the next movement does not repeat the score-opening preface.
                CurrentReaderPosition(selected);
                string location = PracticeLocationLabel(selected);
                if (beatChart != null && !String.IsNullOrWhiteSpace(beatChart.SelectedPartName))
                    location += ". Part: " + beatChart.SelectedPartName;
                return location.TrimEnd('.') + ".";
            }
            if (command == "read details" || command == "explain this" || command == "explain current beat") return CurrentReaderPosition(selected);
            if (command == "read strings" || command == "which strings are played this beat")
            {
                var strings = new System.Collections.Generic.List<string>();
                for (int s = 0; s < 6; s++) { bool hasDuration; string row = StringAtTime(selected, s, false, out hasDuration); if (row != null) strings.Add(row); }
                return strings.Count == 0 ? "No guitar string or fret is supplied at this position." : String.Join(" ", strings.ToArray());
            }
            if (command == "read measure strings")
            {
                int measure = MeasureAtPosition(selected);
                var used = new System.Collections.Generic.SortedSet<int>[6];
                for (int s = 0; s < 6; s++) used[s] = new System.Collections.Generic.SortedSet<int>();
                for (int i = 0; i < PositionCount(); i++)
                {
                    if (MeasureAtPosition(i) != measure) continue;
                    int[] frets = beatChart == null ? document.Events[i].Frets : beatChart.Beats[i].Frets;
                    if (frets == null) continue;
                    for (int s = 0; s < Math.Min(6, frets.Length); s++) if (frets[s] >= 0) used[s].Add(frets[s]);
                }
                var lines = new System.Collections.Generic.List<string>();
                for (int s = 0; s < 6; s++) if (used[s].Count > 0)
                {
                    var frets = new System.Collections.Generic.List<string>();
                    foreach (int fret in used[s]) frets.Add(fret == 0 ? "open" : "fret " + fret);
                    lines.Add("string " + (s + 1) + ": " + String.Join(", ", frets.ToArray()));
                }
                return lines.Count == 0 ? "Measure " + measure + " has no supplied guitar strings or frets." :
                    "Strings used in measure " + measure + ": " + String.Join("; ", lines.ToArray()) + ".";
            }
            if (command.StartsWith("explain ", StringComparison.Ordinal))
            {
                string route = command.Substring("explain ".Length);
                if (route == "next beat" || route == "previous beat" || route == "next measure" || route == "previous measure" || route == "next chord" || route == "previous chord")
                {
                    int before = SelectedGlobalIndex();
                    string navigation = HandleVoiceCommand(route);
                    int after = SelectedGlobalIndex();
                    return after == before ? navigation : CurrentReaderPosition(after);
                }
            }
            if (command == "read source") return sourceBox.Text;
            if (command == "read lyrics")
            {
                if (beatChart == null) return "No separate printed lyric field is supplied at this position. Read source for the original text.";
                var beat = beatChart.Beats[selected];
                string lyrics = !String.IsNullOrWhiteSpace(beat.LyricText) ? beat.LyricText : beat.LyricCue;
                return String.IsNullOrWhiteSpace(lyrics) ?
                    (beat.LyricIsVocal ? "No printed lyrics are supplied at this position." : "No text beneath notes is supplied at this position.") :
                    (beat.LyricIsVocal ? "Printed lyrics: " : "Text beneath notes: ") + lyrics;
            }
            if (command == "read tempo") return PlaybackTempoDescription.Describe(beatChart,playbackSpeed,practiceBpm,CurrentPlaybackQuarter());
            if (command == "read tuning")
                return beatChart != null ? ImportedTuningDescription() : TextTabTuningDescription();
            if (command == "bookmark here" || command == "go to bookmark") { Bookmark(command == "go to bookmark"); return statusBox.Text; }
            if (command == "count in on" || command == "count in off") { StopPlayback(); countInEnabled = command == "count in on"; SavePracticePreferences(); return countInEnabled ? "Four-beat practice count-in on." : "Practice count-in off."; }
            if (command == "loop this measure") { int measure = beatChart != null ? beatChart.Beats[selected].Bar : document.Events[selected].Measure; return SetMeasureLoop(measure, measure); }
            if (command == "next beat" || command == "previous beat") { StopPlayback(); GoToAdjacentPosition(command == "next beat" ? 1 : -1); voiceStringIndex = -1; return ShortPositionForDisplay(Math.Max(0, SelectedGlobalIndex())); }
            return null;
        }
    }
}

