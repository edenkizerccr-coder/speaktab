using System;
using System.Collections.Generic;
using System.Text;

namespace AccessibleGuitarTabReader
{
    public sealed class PlaybackNote
    {
        public string Vibrato="",SustainedTechniques="";
        public double[] PitchCurve; public int LegatoTarget = -1;
        public double StartGain=1, EndGain=1;
        public int Midi;
        public int StringIndex = -1;
        public int Fret = -1;
        public bool IsGrace;
        public double Duration = 1;
        // Serialized with saved readings; older readings leave this empty.
        public string WrittenDurationName;
        public int TupletActual, TupletNormal;
        [System.Xml.Serialization.XmlIgnore] public bool LegacyTupletSerialization;
        public bool ShouldSerializeTupletActual(){return !LegacyTupletSerialization||TupletActual!=0;}
        public bool ShouldSerializeTupletNormal(){return !LegacyTupletSerialization||TupletNormal!=0;}
        public bool Tie;
        public bool TieStart;
        public string SourceVoice, SourceStaff;
        public string SourceInstrumentName;
        public bool IsPercussion;
        public string UnpitchedName;
        public int MidiProgram = -1;
        // For transposing scores, Midi is the sounding playback pitch while
        // these optional fields retain the pitch printed for the player.
        public int WrittenMidi = -1;
        public string WrittenPitchName;
    }
    public sealed class PlaybackTempo
    {
        public double Quarter;
        public double Bpm;
    }
    public sealed class PlaybackPedalEvent
    {
        public double Quarter;
        public string SourceStaff;
        public string Number;
        public string Type;
    }
    // Playback-only structure.  The reader's Beats stay in printed order, so
    // JAWS navigation never jumps backwards when a repeat is played.
    public sealed class PlaybackFormMark
    {
        public string Segno, Coda, DalSegno, ToCoda;
        public bool DaCapo, Fine, Unresolved;
    }
    public sealed class PlaybackMeasure
    {
        public int FirstStep;
        public int AfterStep;
        public double StartQuarter;
        public double EndQuarter;
        public bool RepeatStart;
        public bool RepeatEnd;
        // MusicXML "times" and Guitar Pro repeat counts are total plays.
        public int RepeatCount = 2;
        public List<int> EndingPasses = new List<int>();
        public PlaybackFormMark Form;
    }
    // A four-beat chord measure. Frets are high e, B, G, D, A, low E;
    // -1 means that the string is not played.
    public sealed class ChordMeasure
    {
        public string Section;
        public string ChordName;
        public int[] Frets;
        public string SourceNote;
        // Complete printed lyric segment beneath this chord.
        // Retain all words in the display and accessible text export.
        public string LyricCue;
        public string LyricText = String.Empty;
        public ChordMeasure()
        {
            Section = String.Empty;
            ChordName = String.Empty;
            Frets = new int[] { -1, -1, -1, -1, -1, -1 };
            SourceNote = String.Empty;
            LyricCue = String.Empty;
        }
    }

    public sealed class BeatStep
    {
        public int WrittenMeterNumerator, WrittenMeterDenominator;
        public string CurrentWrittenKeySignature = String.Empty;
        public double PlaybackQuarter = -1;
        public List<PlaybackNote> PlaybackNotes = new List<PlaybackNote>();
        public List<ScoreRest> PlaybackRests = new List<ScoreRest>();
        public int Bar;
        public int Beat;
        public string Section;
        public string ChordName;
        public string NextChordName;
        public bool IsChange;
        // A tentative note match, kept separate from a printed chord symbol.
        public string InferredChordName;
        public bool IsInferredChange;
        public int[] Frets;
        public string SpokenText;
        public string Detail;
        public string LyricCue;
        public string LyricText = String.Empty;
        // Resolved from explicit begin/middle/end markers in the source score.
        // Saved with the reading so F3 can identify a syllable's whole word.
        public string LyricWordContext = String.Empty;
        internal List<LyricSyllable> LyricSyllables = new List<LyricSyllable>();
        // MusicXML may use lyric elements for instrumental editorial text.
        // True preserves the established wording for older saved readings.
        public bool LyricIsVocal = true;
        // Written state is separate from a change spoken at this position.
        // Full details can describe continuing marks without repeating them
        // in the ordinary score rows.
        public string PedalState = String.Empty;
        public string PedalChange = String.Empty;
        public string NotationContext = String.Empty;
        // Explicit source pick/brush directions at this position only.
        // XmlSerializer preserves this with a saved reading; old readings
        // default to empty and must not acquire invented directions.
        public string WrittenStroke = String.Empty;
        public string WrittenSourceNotes = String.Empty;

        public BeatStep()
        {
            Section = String.Empty;
            ChordName = String.Empty;
            NextChordName = String.Empty;
            InferredChordName = String.Empty;
            Frets = new int[] { -1, -1, -1, -1, -1, -1 };
            SpokenText = String.Empty;
            Detail = String.Empty;
            LyricCue = String.Empty;
        }
    }

    internal sealed class LyricSyllable
    {
        internal string Text, Syllabic, Verse, Staff, Voice;
        internal bool IsVocal;
    }

    // Complete words are supplied only when the score explicitly pairs a
    // beginning with its ending in the same verse, staff and voice.
    internal static class LyricWordContextBuilder
    {
        private sealed class Occurrence
        {
            internal BeatStep Step;
            internal LyricSyllable Syllable;
        }

        internal static void Apply(BeatChart chart)
        {
            if (chart == null || chart.Beats == null) return;
            var pending = new Dictionary<string, List<Occurrence>>(StringComparer.Ordinal);
            var resolved = new Dictionary<BeatStep, List<string>>();
            var staffs = new HashSet<string>(StringComparer.Ordinal);
            var voices = new HashSet<string>(StringComparer.Ordinal);
            foreach (BeatStep step in chart.Beats)
                foreach (PlaybackNote note in step.PlaybackNotes)
                {
                    if (!String.IsNullOrWhiteSpace(note.SourceStaff)) staffs.Add(note.SourceStaff);
                    if (!String.IsNullOrWhiteSpace(note.SourceVoice)) voices.Add(note.SourceVoice);
                }
            foreach (BeatStep step in chart.Beats)
                foreach (LyricSyllable syllable in step.LyricSyllables)
                {
                    if (syllable == null || String.IsNullOrWhiteSpace(syllable.Text)) continue;
                    // A missing source identity is safe only when the selected
                    // part has no evidence of multiple staves or voices.
                    if ((String.IsNullOrWhiteSpace(syllable.Staff) && staffs.Count > 1) ||
                        (String.IsNullOrWhiteSpace(syllable.Voice) && voices.Count > 1)) continue;
                    string key = (syllable.Staff ?? String.Empty) + "\u001f" +
                        (syllable.Voice ?? String.Empty) + "\u001f" + (syllable.Verse ?? String.Empty);
                    string kind = (syllable.Syllabic ?? String.Empty).Trim().ToLowerInvariant();
                    if (kind == "begin")
                    {
                        pending[key] = new List<Occurrence> { new Occurrence { Step = step, Syllable = syllable } };
                        continue;
                    }
                    List<Occurrence> group;
                    if (!pending.TryGetValue(key, out group)) continue;
                    if (kind != "middle" && kind != "end") { pending.Remove(key); continue; }
                    if (group.Count >= 20) { pending.Remove(key); continue; }
                    group.Add(new Occurrence { Step = step, Syllable = syllable });
                    if (kind != "end") continue;
                    pending.Remove(key);
                    var word = new StringBuilder();
                    foreach (Occurrence occurrence in group) word.Append(occurrence.Syllable.Text);
                    string whole = word.ToString();
                    if (whole.Length == 0 || whole.Length > 80) continue;
                    bool containsSpace = false;
                    foreach (char character in whole) if (Char.IsWhiteSpace(character)) containsSpace = true;
                    if (containsSpace) continue;
                    foreach (Occurrence occurrence in group)
                    {
                        string verse = occurrence.Syllable.Verse;
                        string line = (String.IsNullOrWhiteSpace(verse) ? String.Empty :
                            (occurrence.Syllable.IsVocal ? "Verse " : "Text line ") + verse + ": ") +
                            "Complete word: " + whole + " (printed syllable here: " +
                            occurrence.Syllable.Text + ").";
                        List<string> lines;
                        if (!resolved.TryGetValue(occurrence.Step, out lines))
                        {
                            lines = new List<string>();
                            resolved.Add(occurrence.Step, lines);
                        }
                        if (!lines.Contains(line)) lines.Add(line);
                    }
                }
            foreach (KeyValuePair<BeatStep, List<string>> pair in resolved)
                pair.Key.LyricWordContext = String.Join(Environment.NewLine, pair.Value.ToArray());
        }
    }

    public sealed class BeatChart
    {
        // Keeps old practice notes and position associated with a saved
        // reading whose spoken tuplet metadata was upgraded after reopening.
        public string LegacyMusicFingerprint;
        public bool ShouldSerializeLegacyMusicFingerprint(){return !String.IsNullOrEmpty(LegacyMusicFingerprint);}
        public string OpeningKeySignature = String.Empty;
        public List<SourceStaffClef> SourceStaffClefs = new List<SourceStaffClef>();
        public double PlaybackEndQuarter;
        public List<PlaybackTempo> PlaybackTempos = new List<PlaybackTempo>();
        public List<PlaybackPedalEvent> PlaybackPedals = new List<PlaybackPedalEvent>();
        public List<PlaybackMeasure> PlaybackMeasures = new List<PlaybackMeasure>();
        public string Title;
        // Name of the particular score part being read. Display this once in
        // a heading; repeating it on every beat makes Braille reading noisy.
        public string SelectedPartName;
        // Zero-based index within readable score parts. -1 means not recorded.
        public int SelectedPartIndex = -1;
        public List<string> AvailablePartNames = new List<string>();
        public string SourceInstrumentName;
        // A per-reading sound choice only; source identity and written music stay intact.
        public string PlaybackSound = String.Empty;
        public bool ShouldSerializePlaybackSound(){return !String.IsNullOrEmpty(PlaybackSound);}
        // One-time import limitation or coverage note. Keep it out of each
        // beat so the reading remains concise for JAWS and Braille.
        public string ImportNotice;
        // Local audio-source playback keeps the original recording and its
        // estimated chord timing beside the generated practice chart.
        public double AudioFirstDownbeatSeconds;
        public bool ShouldSerializeAudioFirstDownbeatSeconds() { return AudioFirstDownbeatSeconds > 0; }
        // Absolute times within the source file. Zero keeps the corresponding
        // file boundary; the end is exclusive. Chord cues use the same clock.
        public double AudioPlaybackStartSeconds;
        public double AudioPlaybackEndSeconds;
        public bool ShouldSerializeAudioPlaybackStartSeconds() { return AudioPlaybackStartSeconds > 0; }
        public bool ShouldSerializeAudioPlaybackEndSeconds() { return AudioPlaybackEndSeconds > 0; }
        public int AudioGuideReadoutVersion;
        public bool ShouldSerializeAudioGuideReadoutVersion() { return AudioGuideReadoutVersion > 0; }
        public string AudioSourcePath = String.Empty;
        public List<AudioChordSegment> AudioChordCues = new List<AudioChordSegment>();
        public List<AudioLyricCue> AudioLyricCues = new List<AudioLyricCue>();
        public bool ShouldSerializeAudioLyricCues() { return AudioLyricCues != null && AudioLyricCues.Count > 0; }
        public bool ShouldSerializeAudioSourcePath() { return !String.IsNullOrEmpty(AudioSourcePath); }
        public bool ShouldSerializeAudioChordCues() { return AudioChordCues != null && AudioChordCues.Count > 0; }
        public int PdfTotalPages, PdfReadPages;
        public string SourceText;
        public bool TimingIsInferred;
        public bool IsMidiImport;
        public bool ShouldSerializeIsMidiImport() { return IsMidiImport; }
        public bool HasUnmappedPercussion;
        // One-time MusicXML percussion source facts, retained in saved readings.
        // These are shown at opening and in Score information, never per hit.
        public string PercussionSourceNotice = String.Empty;
        public string PercussionDetailSummary = String.Empty;
        public bool ShouldSerializePercussionSourceNotice() { return !String.IsNullOrEmpty(PercussionSourceNotice); }
        public bool ShouldSerializePercussionDetailSummary() { return !String.IsNullOrEmpty(PercussionDetailSummary); }
        // Version 1 cues begin at the printed chord, with lead-in words kept
        // separately in the complete lyric text. Old saved guides default to 0.
        public int ChordLyricCueVersion;
        public bool UsesScoreChordInference;
        public int[] OpenMidiNotes;
        public bool TuningIsSupplied;
        // Zero retains historical readings. A supplied fretted part can have
        // fewer than six strings; unused internal fret slots are not strings.
        public int SourceStringCount;
        public bool TuningProvenanceRecorded;
        public List<BeatStep> Beats;

        public BeatChart()
        {
            Title = "Untitled chord chart";
            SelectedPartName = String.Empty;
            ImportNotice = String.Empty;
            SourceText = String.Empty;
            OpenMidiNotes = new int[] { 64, 59, 55, 50, 45, 40 };
            Beats = new List<BeatStep>();
        }

        // Each measure is one chord in 4/4. This model does not infer strumming,
        // lyrics, or exact rhythm from a chord name.
        public static BeatChart FromMeasures(string title, IList<ChordMeasure> measures)
        {
            if (measures == null)
                throw new ArgumentNullException("measures");

            BeatChart chart = new BeatChart();
            chart.TimingIsInferred = true;
            if (!String.IsNullOrEmpty(title) && title.Trim().Length > 0)
                chart.Title = title.Trim();

            StringBuilder source = new StringBuilder();
            source.AppendLine(chart.Title);
            source.AppendLine("Chord guide: 4 beats per bar, one chord per bar.");
            source.AppendLine("Frets are high e, B, G, D, A, low E. x means do not play.");

            string previousChord = String.Empty;
            string previousSection = String.Empty;
            for (int index = 0; index < measures.Count; index++)
            {
                ChordMeasure measure = measures[index];
                if (measure == null)
                    throw new ArgumentException("A measure is null at position " + (index + 1) + ".", "measures");

                string chord = Clean(measure.ChordName);
                if (chord.Length == 0)
                    throw new ArgumentException("A chord name is missing in bar " + (index + 1) + ".", "measures");

                string section = Clean(measure.Section);
                int[] frets = CopyFrets(measure.Frets, index + 1);
                string nextChord = index + 1 < measures.Count && measures[index + 1] != null
                    ? Clean(measures[index + 1].ChordName) : String.Empty;

                if (section.Length > 0 && section != previousSection)
                    source.AppendLine(section + ":");
                source.Append("Bar ").Append(index + 1).Append(": ").Append(chord);
                source.Append(". Frets: ").Append(FretText(frets)).AppendLine(".");
                previousSection = section;

                for (int beat = 1; beat <= 4; beat++)
                {
                    BeatStep step = new BeatStep();
                    step.Bar = index + 1;
                    step.Beat = beat;
                    step.Section = section;
                    step.ChordName = chord;
                    step.NextChordName = nextChord;
                    step.Frets = (int[])frets.Clone();
                    step.LyricCue = beat == 1 ? Clean(measure.LyricCue) : String.Empty;
                    step.LyricText = measure.LyricText ?? String.Empty;
                    step.IsChange = beat == 1 && (index == 0 || !String.Equals(previousChord, chord, StringComparison.OrdinalIgnoreCase));

                    // The four beats are a navigation count, not a written
                    // instruction to sustain or replay the chord. The printed
                    // symbol belongs to this position once, at beat one.
                    string action = beat == 1 ? "Printed chord " + chord : String.Empty;
                    string prefix = beat == 1 && section.Length > 0 ? section + ". " : String.Empty;
                    step.SpokenText = prefix + "Bar " + step.Bar + ", beat " + beat +
                        (action.Length > 0 ? ": " + action : String.Empty) + ".";
                    if (beat == 4 && nextChord.Length == 0)
                        step.SpokenText += " End of chart.";

                    StringBuilder detail = new StringBuilder();
                    detail.Append(step.SpokenText);
                    bool hasFingering = false;
                    for (int stringIndex = 0; stringIndex < frets.Length; stringIndex++)
                        if (frets[stringIndex] >= 0) hasFingering = true;
                    if (hasFingering)
                        detail.Append(" Suggested standard-tuning fingering: ").Append(FretDetail(frets)).Append(".");
                    else
                        detail.Append(" Fingering not determined from this file.");
                    if (!String.IsNullOrEmpty(measure.SourceNote))
                        detail.Append(" ").Append(measure.SourceNote.Trim());
                    step.Detail = detail.ToString();
                    chart.Beats.Add(step);
                }
                previousChord = chord;
            }

            chart.SourceText = source.ToString();
            return chart;
        }

        // Older saved chord-chart readings contain synthetic Hold/Keep speech.
        // Rewrite only the exact text generated by FromMeasures; source words,
        // written instructions, chord identity and timing are untouched.
        internal static void RemoveLegacyChordHoldSpeech(BeatChart chart)
        {
            if (chart == null || !chart.TimingIsInferred || chart.ChordLyricCueVersion < 1 ||
                chart.Beats == null) return;
            foreach (BeatStep step in chart.Beats)
            {
                if (step == null || String.IsNullOrWhiteSpace(step.ChordName) ||
                    step.Beat < 1 || step.Beat > 4) continue;
                string location = "Bar " + step.Bar + ", beat " + step.Beat;
                string[] actions = step.Beat == 1
                    ? new[] { "Change to " + step.ChordName, "Keep " + step.ChordName }
                    : new[] { "Hold " + step.ChordName };
                foreach (string action in actions)
                {
                    string previous = location + ": " + action + ".";
                    if ((step.SpokenText ?? String.Empty).IndexOf(previous, StringComparison.Ordinal) < 0)
                        continue;
                    string revised = location + (step.Beat == 1
                        ? ": Printed chord " + step.ChordName : String.Empty) + ".";
                    step.SpokenText = step.SpokenText.Replace(previous, revised);
                    step.Detail = (step.Detail ?? String.Empty).Replace(previous, revised);
                    if (step.Beat == 4 && !String.IsNullOrWhiteSpace(step.NextChordName))
                    {
                        string next = " On next bar, beat 1, " +
                            (String.Equals(step.NextChordName, step.ChordName,
                                StringComparison.OrdinalIgnoreCase) ? "keep " : "change to ") +
                            step.NextChordName + ".";
                        step.SpokenText = step.SpokenText.Replace(next, String.Empty);
                        step.Detail = step.Detail.Replace(next, String.Empty);
                    }
                    break;
                }
            }
        }

        private static string Clean(string value)
        {
            return value == null ? String.Empty : value.Trim();
        }

        private static int[] CopyFrets(int[] frets, int bar)
        {
            if (frets == null || frets.Length != 6)
                throw new ArgumentException("Bar " + bar + " needs six fret values, high e to low E.", "measures");
            int[] copy = (int[])frets.Clone();
            for (int index = 0; index < copy.Length; index++)
                if (copy[index] < -1)
                    throw new ArgumentException("Bar " + bar + " has an invalid fret number.", "measures");
            return copy;
        }

        private static string FretText(int[] frets)
        {
            StringBuilder text = new StringBuilder();
            for (int index = 0; index < frets.Length; index++)
            {
                if (index > 0)
                    text.Append(", ");
                text.Append(frets[index] < 0 ? "x" : frets[index].ToString());
            }
            return text.ToString();
        }

        private static string FretDetail(int[] frets)
        {
            string[] labels = new string[] { "high e", "B", "G", "D", "A", "low E" };
            StringBuilder text = new StringBuilder();
            for (int index = 0; index < labels.Length; index++)
            {
                if (index > 0)
                    text.Append("; ");
                text.Append(labels[index]).Append(' ');
                if (frets[index] < 0)
                    text.Append("do not play");
                else if (frets[index] == 0)
                    text.Append("open");
                else
                    text.Append("fret ").Append(frets[index]);
            }
            return text.ToString();
        }
    }
}

