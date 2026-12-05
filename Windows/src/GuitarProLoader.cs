using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.IO;
using System.Text;
using AlphaTab.Core.EcmaScript;
using AlphaTab.Importer;
using AlphaTab.Model;

namespace AccessibleGuitarTabReader
{
    public sealed class GuitarProSong
    {
        public string Title = "Untitled Guitar Pro score";
        public string Artist = String.Empty;
        public string Format = String.Empty;
        public string FullWords = String.Empty;
        public string SourceInstructions = String.Empty;
        public int MeasureCount;
        public List<GuitarProTrack> Tracks = new List<GuitarProTrack>();
        public List<PlaybackTempo> PlaybackTempos = new List<PlaybackTempo>();
    }

    public sealed class GuitarProTrack
    {
        public int Number;
        public string Name = String.Empty;
        public bool IsStringed;
        public bool IsPercussion;
        public int StringCount;
        public int PlaybackProgram = -1;
        public int Capo;
        public string InstrumentName = String.Empty;
        public int StaffCount;
        public List<SourceStaffClef> StaffClefs = new List<SourceStaffClef>();
        public List<PlaybackPedalEvent> Pedals = new List<PlaybackPedalEvent>();
        // MIDI pitches, in displayed high-string to low-string order.
        public int[] Tuning = new int[0];
        public List<GuitarProMeasure> Measures = new List<GuitarProMeasure>();
    }

    public sealed class GuitarProMeasure
    {
        public int Number;
        public int Numerator;
        public int Denominator;
        public int StartTicks;
        public string KeySignature = String.Empty;
        public string Section = String.Empty;
        public bool IsRepeatStart;
        public bool IsRepeatEnd;
        public int RepeatCount;
        // alphaTab uses one bit per ending pass (bit zero is the first pass).
        public int AlternateEndings;
        public List<GuitarProBeat> Beats = new List<GuitarProBeat>();
    }

    public sealed class GuitarProBeat
    {
        public string Vibrato="";
        public int Number;
        public int VoiceNumber;
        public string SourceStaff = String.Empty;
        public string Notation = String.Empty;
        public bool IsGrace;
        public int StartTicks;
        public int DurationTicks;
        public string WrittenDurationName = String.Empty;
        public int TupletActual, TupletNormal;
        public double BeatPosition;
        public bool IsRest;
        public string ChordName = String.Empty;
        public string Text = String.Empty;
        public string LyricCue = String.Empty;
        public string SpokenText = String.Empty;
        public string WrittenStroke = String.Empty;
        public string Dynamic = String.Empty;
        public string GradualDynamic = String.Empty, PlaybackRamp = String.Empty;
        public double StartGain = 1, EndGain = 1;
        public int[] Frets = new int[0];
        public List<GuitarProNote> Notes = new List<GuitarProNote>();
    }

    public sealed class GuitarProNote
    {
        // One is the highest displayed string. Zero denotes an unstringed note.
        public int StringNumber;
        public int Fret = -1;
        public int MidiPitch = -1;
        public bool IsDead;
        public bool IsTieDestination;
        public bool IsTieOrigin;
        public bool IsPercussion;
        public string UnpitchedName = String.Empty;
        public int WrittenMidi = -1;
        public bool IsHammerPullOrigin;
        public bool IsHammerPullDestination;
        public int HammerPullTargetFret = -1;
        public bool IsPalmMute;
        public bool IsHarmonic;public string HarmonicKind="";
        public bool IsGhost;
        // These markings belong in the requested full explanation.  The
        // selected score row keeps its short, stable JAWS announcement.
        public double[] PitchCurve; public int LegatoTarget = -1;
        public string Bend = String.Empty;
        public string Fingering = String.Empty;
        public string Trill = String.Empty;
        public string SlideIn = String.Empty;
        public string SlideOut = String.Empty;
        public string Vibrato = String.Empty;
        public bool IsLetRing;
        public bool IsLeftHandTapped;
        public bool IsStaccato;
    }

    // Imports structured Guitar Pro scores with alphaTab's .NET Standard
    // core. Supported file types are GP3/4/5, GPX (6), and GP (7/8).
    // Repeats are reported as measure markings, not expanded into new bars.
    public static class GuitarProLoader
    {
        private const int MaxFileBytes = 25 * 1024 * 1024;
        private const int MaxTracks = 64;
        private const int MaxMeasures = 5000;
        private const int MaxBeats = 100000;
        private const int MaxDisplayedBeats = 10000;
        private const int TicksPerQuarter = 960;

        public static bool TryParse(string path, out GuitarProSong song,
                                    out string reason)
        {
            song = null;
            reason = String.Empty;
            if (String.IsNullOrEmpty(path))
            {
                reason = Loc.T("No Guitar Pro file path was provided.");
                return false;
            }
            try
            {
                FileInfo info = new FileInfo(path);
                if (!info.Exists)
                {
                    reason = Loc.T("The Guitar Pro file does not exist.");
                    return false;
                }
                if (info.Length > MaxFileBytes)
                {
                    reason = Loc.T("The Guitar Pro file exceeds the 25 MB import limit.");
                    return false;
                }
                if (!TryParse(File.ReadAllBytes(path), out song, out reason))
                    return false;
                if (song.Title == "Untitled Guitar Pro score")
                    song.Title = Path.GetFileNameWithoutExtension(path);
                return true;
            }
            catch (Exception exception)
            {
                reason = String.Format(Loc.T("Could not open the Guitar Pro file: {0}"), exception.Message);
                return false;
            }
        }

        public static bool TryParse(byte[] data, out GuitarProSong song,
                                    out string reason)
        {
            song = null;
            reason = String.Empty;
            if (data == null || data.Length == 0)
            {
                reason = Loc.T("The Guitar Pro file is empty.");
                return false;
            }
            if (data.Length > MaxFileBytes)
            {
                reason = Loc.T("The Guitar Pro file exceeds the 25 MB import limit.");
                return false;
            }

            try
            {
                Score score = ScoreLoader.LoadScoreFromBytes(new Uint8Array(data), null);
                if (score == null || score.Tracks == null || score.Tracks.Count == 0)
                {
                    reason = Loc.T("The file contains no instrument tracks.");
                    return false;
                }
                if (score.Tracks.Count > MaxTracks || score.MasterBars.Count > MaxMeasures)
                {
                    reason = Loc.T("The score exceeds the 64-track or 5,000-measure import limit.");
                    return false;
                }

                GuitarProSong result = new GuitarProSong();
                if (!String.IsNullOrWhiteSpace(score.Title))
                    result.Title = ShortText(score.Title, 160);
                result.Artist = ShortText(score.Artist, 160);
                result.FullWords = score.Words ?? String.Empty;
                result.SourceInstructions=String.Join("\r\n",new[]{score.Instructions,score.Notices}.Where(x=>!String.IsNullOrWhiteSpace(x)));
                result.Format = DetectFormat(data);
                result.MeasureCount = score.MasterBars.Count;
                result.PlaybackTempos.Add(new PlaybackTempo { Quarter = 0, Bpm = score.Tempo > 0 ? score.Tempo : 120 });
                foreach (MasterBar master in score.MasterBars)
                    foreach (Automation tempo in master.TempoAutomations)
                        if (tempo.Value >= 10 && tempo.Value <= 1000)
                            result.PlaybackTempos.Add(new PlaybackTempo { Quarter = master.Start / 960.0 + tempo.RatioPosition * master.TimeSignatureNumerator * 4.0 / master.TimeSignatureDenominator, Bpm = tempo.Value });

                int totalBeats = 0;
                for (int trackIndex = 0; trackIndex < score.Tracks.Count; trackIndex++)
                {
                    Track sourceTrack = score.Tracks[trackIndex];
                    Staff staff = ChooseStaff(sourceTrack);
                    if (staff == null)
                        continue;

                    GuitarProTrack track = new GuitarProTrack();
                    track.Number = trackIndex + 1;
                    if (sourceTrack.PlaybackInfo != null)
                        track.PlaybackProgram = RoundToInt(sourceTrack.PlaybackInfo.Program);
                    track.Name = String.IsNullOrWhiteSpace(sourceTrack.Name)
                        ? "Track " + track.Number : ShortText(sourceTrack.Name, 80);
                    track.StaffCount = sourceTrack.Staves.Count;
                    track.InstrumentName = sourceTrack.IsPercussion ? "Percussion" :
                        IsVocalPart(track.Name) ? "Voice" :
                        track.Name.IndexOf("ukulele", StringComparison.OrdinalIgnoreCase) >= 0 ? "Ukulele" :
                        SourceProgramName(track.PlaybackProgram, track.Name);
                    track.IsStringed = staff.IsStringed && UsesFretReading(track.Name,track.PlaybackProgram);
                    track.IsPercussion = sourceTrack.IsPercussion;
                    track.Capo = RoundToInt(staff.Capo);
                    track.StringCount = !track.IsStringed || staff.Tuning == null ? 0 : staff.Tuning.Count;
                    track.Tuning = new int[track.StringCount];
                    for (int tuningIndex = 0; tuningIndex < track.StringCount; tuningIndex++)
                        track.Tuning[tuningIndex] = RoundToInt(staff.Tuning[tuningIndex]) + RoundToInt(staff.Capo);

                    string currentSection = String.Empty;
                    var previousDynamics = new Dictionary<string, string>();
                    var previousGradual = new Dictionary<string, string>();
                    var tupletGroups = new TupletGroupTracker();
                    for (int barIndex = 0; barIndex < score.MasterBars.Count; barIndex++)
                    {
                        MasterBar master = score.MasterBars[barIndex];
                        if (master.Section != null &&
                            !String.IsNullOrWhiteSpace(master.Section.Text))
                            currentSection = ShortText(master.Section.Text, 80);

                        GuitarProMeasure measure = new GuitarProMeasure();
                        measure.Number = barIndex + 1;
                        measure.Numerator = RoundToInt(master.TimeSignatureNumerator);
                        measure.Denominator = RoundToInt(master.TimeSignatureDenominator);
                        measure.StartTicks = RoundToInt(master.Start);
                    measure.KeySignature = ImportedKeyName((int)master.KeySignature,master.KeySignatureType.ToString());
                        measure.Section = currentSection;
                        measure.IsRepeatStart = master.IsRepeatStart;
                        measure.IsRepeatEnd = master.IsRepeatEnd;
                        measure.RepeatCount = RoundToInt(master.RepeatCount);
                        measure.AlternateEndings = RoundToInt(master.AlternateEndings);

                        foreach (Staff sourceStaff in sourceTrack.Staves)
                        {
                            if (sourceStaff == null || barIndex >= sourceStaff.Bars.Count) continue;
                            Bar bar = sourceStaff.Bars[barIndex];
                            string staffNumber = track.StaffCount > 1 ? (RoundToInt(sourceStaff.Index) + 1).ToString(CultureInfo.InvariantCulture) : String.Empty;
                            string clefSign = bar.Clef == Clef.F4 ? "F" : bar.Clef == Clef.C3 || bar.Clef == Clef.C4 ? "C" : "G";
                            string clefLine = bar.Clef == Clef.F4 || bar.Clef == Clef.C4 ? "4" : bar.Clef == Clef.C3 ? "3" : "2";
                            var priorClef = track.StaffClefs.LastOrDefault(c => c.Staff == (staffNumber.Length > 0 ? staffNumber : "1"));
                            if (priorClef == null || priorClef.Sign != clefSign || priorClef.Line != clefLine)
                                track.StaffClefs.Add(new SourceStaffClef { Staff = staffNumber.Length > 0 ? staffNumber : "1", Sign = clefSign, Line = clefLine, Measure = measure.Number, Quarter = master.Start / 960.0 });
                            foreach(var pedal in bar.SustainPedals) {
                                double quarter=master.Start/960.0+pedal.RatioPosition*measure.Numerator*4.0/Math.Max(1,measure.Denominator);
                                string type=pedal.PedalType.ToString()=="Up"?"stop":pedal.PedalType.ToString()=="Down"?"start":"continue";
                                track.Pedals.Add(new PlaybackPedalEvent{Quarter=quarter,SourceStaff=staffNumber,Number="1",Type=type});
                                measure.Beats.Add(new GuitarProBeat{StartTicks=RoundToInt((quarter-master.Start/960.0)*960),BeatPosition=1+(quarter-master.Start/960.0)*Math.Max(1,measure.Denominator)/4,SourceStaff=staffNumber,VoiceNumber=1,Frets=new int[0],Notation="Sustain pedal "+(type=="stop"?"released":type=="start"?"pressed":"held")});
                            }
                            for (int voiceIndex = 0; voiceIndex < bar.Voices.Count; voiceIndex++)
                            {
                                Voice voice = bar.Voices[voiceIndex];
                                // Empty auxiliary voices are importer placeholders, not written rests.
                                if (voice == null || voice.Beats == null || (voiceIndex > 0 && voice.IsEmpty)) continue;
                                foreach (Beat sourceBeat in voice.Beats)
                                {
                                    if (++totalBeats > MaxBeats)
                                        throw new InvalidDataException("The score exceeds the 100,000-event import capacity; no truncated reading was applied.");
                                    bool announceTuplet=tupletGroups.Start(staffNumber+"|"+(voiceIndex+1),
                                        sourceBeat.HasTuplet?(int)sourceBeat.TupletNumerator:1,
                                        sourceBeat.HasTuplet?(int)sourceBeat.TupletDenominator:1);
                                    var converted = ConvertBeat(sourceBeat, voiceIndex + 1,
                                        sourceStaff.Tuning == null ? 0 : (track.IsStringed ? sourceStaff.Tuning.Count : 0), measure.Denominator,announceTuplet);
                                    converted.SourceStaff = staffNumber;
                                    if (bar.SimileMark.ToString() != "None") converted.Notation += " Repeated-measure sign: " + bar.SimileMark + ".";
                                    measure.Beats.Add(converted);
                                }
                            }
                        }
                        measure.Beats.Sort(CompareBeats);
                        for (int beatIndex = 0; beatIndex < measure.Beats.Count; beatIndex++)
                        {
                            var current = measure.Beats[beatIndex];
                            string lane = current.SourceStaff + "|" + current.VoiceNumber;
                            string previous;
                            if (current.IsRest || current.Notes.Count == 0) current.Dynamic = String.Empty;
                            else if (previousDynamics.TryGetValue(lane, out previous) && previous == current.Dynamic) current.Dynamic = String.Empty;
                            else previousDynamics[lane] = current.Dynamic;
                            string gradual = current.GradualDynamic; current.PlaybackRamp = gradual;
                            if (previousGradual.TryGetValue(lane, out previous) && gradual == previous) current.GradualDynamic = String.Empty;
                            previousGradual[lane] = gradual;
                            current.Number = beatIndex + 1;
                            current.SpokenText = DescribeBeat(measure, current, current.ChordName, false, beatIndex == 0);
                        }
                        track.Measures.Add(measure);
                    }
                    ApplyGradualDynamics(track);
                    result.Tracks.Add(track);
                }

                if (result.Tracks.Count == 0)
                {
                    reason = Loc.T("The file contains no readable instrument staves.");
                    return false;
                }
                song = result;
                reason = String.Format(Loc.T("Loaded {0} tracks and {1} measures from {2}."), result.Tracks.Count, result.MeasureCount, result.Format);
                return true;
            }
            catch (Exception exception)
            {
                reason = String.Format(Loc.T("Could not read the Guitar Pro score: {0}"), exception.Message);
                return false;
            }
        }

        // Convenience API for the app's existing beat list. Each item is one
        // actual Guitar Pro beat event; half notes and rests are not expanded
        // into invented quarter-note steps.
        public static bool TryParse(string path, out BeatChart chart,
                                    out string reason)
        {
            return TryParseChart(path, 0, out chart, out reason);
        }

        public static bool TryParse(byte[] data, out BeatChart chart,
                                    out string reason)
        {
            chart = null;
            GuitarProSong song;
            if (!TryParse(data, out song, out reason))
                return false;
            return ConvertToChart(song, 0, out chart, out reason);
        }

        // trackNumber is one-based. Zero chooses the most useful playable
        // instrument part, including in scores with a sparse introduction or
        // a vocal line stored on a six-string staff.
        public static bool TryParseChart(string path, int trackNumber,
                                         out BeatChart chart, out string reason)
        {
            chart = null;
            GuitarProSong song;
            if (!TryParse(path, out song, out reason))
                return false;
            return ConvertToChart(song, trackNumber, out chart, out reason);
        }

        public static bool ConvertToChart(GuitarProSong song, int trackNumber,
                                          out BeatChart chart, out string reason)
        {
            chart = null;
            reason = String.Empty;
            if (song == null)
            {
                reason = Loc.T("No parsed Guitar Pro score was provided.");
                return false;
            }

            GuitarProTrack track = null;
            if (trackNumber == 0)
            {
                double bestScore = Double.NegativeInfinity;
                int bestFirstSoundingBar = Int32.MaxValue;
                for (int i = 0; i < song.Tracks.Count; i++)
                    if (song.Tracks[i].Measures.Any(m => m.Beats.Count > 0))
                    {
                        int namedChords = 0;
                        int notes = 0;
                        int firstSoundingBar = Int32.MaxValue;
                        foreach (GuitarProMeasure measure in song.Tracks[i].Measures)
                            foreach (GuitarProBeat beat in measure.Beats)
                            {
                                if (beat.ChordName.Length > 0) namedChords++;
                                notes += beat.Notes.Count;
                                if ((beat.Notes.Count > 0 || beat.ChordName.Length > 0) &&
                                    measure.Number < firstSoundingBar)
                                    firstSoundingBar = measure.Number;
                            }
                        // Written rest-only parts remain selectable.
                        if (notes==0 && namedChords==0) notes = 1;
                        int preference=PreferredPart(song.Tracks[i].Name);
                        double instrumentWeight = preference == 2 ? 1.25 :
                            preference == 1 ? 1.10 : preference < 0 ? 0.05 : 1.0;
                        double score = instrumentWeight *
                            (notes + namedChords * 4.0) /
                            Math.Sqrt(Math.Max(1, firstSoundingBar));
                        if (score > bestScore || (score == bestScore &&
                            firstSoundingBar < bestFirstSoundingBar))
                        {
                            track = song.Tracks[i];
                            bestScore = score;
                            bestFirstSoundingBar = firstSoundingBar;
                        }
                    }
            }
            else
            {
                for (int i = 0; i < song.Tracks.Count; i++)
                    if (song.Tracks[i].Number == trackNumber)
                    {
                        track = song.Tracks[i];
                        break;
                    }
            }
            if (track == null || !track.Measures.Any(m => m.Beats.Count > 0))
            {
                reason = Loc.T("The selected instrument part has no supplied score events.");
                return false;
            }

            BeatChart result = new BeatChart();
            result.Title = song.Title;
            result.SelectedPartName = track.Name;
            result.SelectedPartIndex = song.Tracks.IndexOf(track);
            result.AvailablePartNames.AddRange(song.Tracks.Select(t => t.Name));
            result.SourceInstrumentName = track.InstrumentName;
            result.SourceStringCount = track.IsStringed && !track.IsPercussion ? track.StringCount : 0;
            result.SourceStaffClefs.AddRange(track.StaffClefs);
            result.PlaybackPedals.AddRange(track.Pedals);
            result.OpenMidiNotes = (int[])track.Tuning.Clone();
            // Track tuning and note pitches already include the capo
            // (AlphaTab RealValue); record it for playback overrides.
            result.Capo = track.IsStringed && !track.IsPercussion ? Math.Max(0, Math.Min(12, track.Capo)) : 0;
            result.TuningProvenanceRecorded = true;
            result.TuningIsSupplied = track.IsStringed && !track.IsPercussion && track.Tuning.Length > 0;
            result.OpeningKeySignature=track.Measures.Count==0?String.Empty:track.Measures[0].KeySignature;
            result.PlaybackTempos.AddRange(song.PlaybackTempos);
            StringBuilder source = new StringBuilder();
            source.AppendLine(result.Title);
            if (song.Artist.Length > 0)
                source.AppendLine("Artist: " + song.Artist);
            source.AppendLine("Imported from " + song.Format + ".");
            if (track.IsStringed && !track.IsPercussion && track.Capo > 0)
                source.AppendLine("Capo at fret " + track.Capo + ".");
            source.AppendLine("Reading the score part named " + track.Name + ".");
            if (!String.IsNullOrWhiteSpace(song.FullWords))
            {
                source.AppendLine("Words supplied with the score:");
                source.AppendLine(song.FullWords);
            }
            source.AppendLine("Beat positions and durations come from the score. " +
                              "Chord names are shown only when named in the file.");
            source.AppendLine("Reading stays in written order. Playback follows supported barline repeats and alternate endings.");
            source.AppendLine("Press Control 2 to read every score position by beat.");
            if (result.TuningIsSupplied) source.AppendLine("Tuning, high to low MIDI notes: " +
                              String.Join(", ", Array.ConvertAll(track.Tuning,
                                                    delegate(int value) {
                                                        return value.ToString();
                                                    })) + ".");

            string previousNamedChord = String.Empty;
            string previousSection = String.Empty;
            List<string> beatLabels = new List<string>();
            for (int barIndex = 0; barIndex < track.Measures.Count; barIndex++)
            {
                GuitarProMeasure measure = track.Measures[barIndex];
                var playbackMeasure = new PlaybackMeasure {
                    FirstStep = result.Beats.Count,
                    StartQuarter = measure.StartTicks / 960.0,
                    EndQuarter = measure.StartTicks / 960.0 +
                        measure.Numerator * 4.0 / Math.Max(1, measure.Denominator),
                    RepeatStart = measure.IsRepeatStart,
                    RepeatEnd = measure.IsRepeatEnd,
                    RepeatCount = measure.RepeatCount > 0 ? measure.RepeatCount : 2
                };
                for (int pass = 1; pass <= 16; pass++)
                    if ((measure.AlternateEndings & (1 << (pass - 1))) != 0)
                        playbackMeasure.EndingPasses.Add(pass);
                result.PlaybackEndQuarter = Math.Max(result.PlaybackEndQuarter, measure.StartTicks / 960.0 + measure.Numerator * 4.0 / Math.Max(1, measure.Denominator));
                source.Append("Bar ").Append(measure.Number);
                if (barIndex == 0 || measure.Numerator != track.Measures[barIndex - 1].Numerator || measure.Denominator != track.Measures[barIndex - 1].Denominator)
                    source.Append(", time signature ").Append(measure.Numerator).Append('/').Append(measure.Denominator);
                if (measure.Section.Length > 0)
                    source.Append(", ").Append(measure.Section);
                source.AppendLine(":");

                for (int beatIndex = 0; beatIndex < measure.Beats.Count; beatIndex++)
                {
                    GuitarProBeat gpBeat = measure.Beats[beatIndex];
                    if (!gpBeat.IsRest && gpBeat.Notes.Count == 0 &&
                        String.IsNullOrWhiteSpace(gpBeat.ChordName) &&
                        String.IsNullOrWhiteSpace(gpBeat.Text) && gpBeat.Notation.Length==0) continue;
                    if (result.Beats.Count >= MaxDisplayedBeats)
                    {
                        reason = Loc.T("The selected track exceeds the 10,000-item beat-list limit.");
                        return false;
                    }
                    BeatStep step = new BeatStep();
                    step.WrittenMeterNumerator=measure.Numerator;step.WrittenMeterDenominator=measure.Denominator;
                    step.CurrentWrittenKeySignature=measure.KeySignature;
                    step.PlaybackQuarter = (measure.StartTicks + gpBeat.StartTicks) / 960.0;
                    foreach (GuitarProNote note in gpBeat.Notes)
                        if (!note.IsDead && note.MidiPitch >= 0)
                            step.PlaybackNotes.Add(new PlaybackNote { StartGain=gpBeat.StartGain, EndGain=gpBeat.EndGain, LegatoTarget=note.LegatoTarget, PitchCurve = note.PitchCurve, MidiProgram = note.IsHarmonic&&note.StringNumber>0?31:track.PlaybackProgram, Midi = note.MidiPitch, WrittenMidi = note.WrittenMidi, StringIndex = note.StringNumber - 1, Fret = note.Fret, Vibrato=String.IsNullOrEmpty(note.Vibrato)?gpBeat.Vibrato:note.Vibrato,SustainedTechniques=String.Join(",",new[]{String.IsNullOrEmpty(note.Vibrato)?gpBeat.Vibrato:note.Vibrato,note.IsPalmMute?"palm mute":"",note.IsLetRing?"let ring":""}.Where(x=>!String.IsNullOrEmpty(x)).ToArray()),SourceStaff = gpBeat.SourceStaff, SourceVoice = gpBeat.VoiceNumber.ToString(CultureInfo.InvariantCulture), SourceInstrumentName = track.InstrumentName, IsPercussion = track.IsPercussion || note.IsPercussion, UnpitchedName = note.UnpitchedName, IsGrace = gpBeat.IsGrace, Duration = Math.Max(.01, gpBeat.DurationTicks / 960.0), WrittenDurationName = gpBeat.WrittenDurationName, TupletActual=gpBeat.TupletActual,TupletNormal=gpBeat.TupletNormal, Tie = note.IsTieDestination, TieStart = note.IsTieOrigin });
 
                    if (gpBeat.IsRest) step.PlaybackRests.Add(new ScoreRest { Duration = gpBeat.DurationTicks / 960.0, WrittenDurationName = gpBeat.WrittenDurationName.Replace(" note"," rest"), TupletActual=gpBeat.TupletActual,TupletNormal=gpBeat.TupletNormal, SourceStaff = gpBeat.SourceStaff, SourceVoice = gpBeat.VoiceNumber.ToString(CultureInfo.InvariantCulture) });
                    step.Bar = measure.Number;
                    step.Beat = Math.Max(1, (int)Math.Floor(gpBeat.BeatPosition + 0.0001));
                    step.Section = measure.Section;
                    step.ChordName = gpBeat.ChordName.Length > 0
                        ? gpBeat.ChordName : previousNamedChord;
                    step.IsChange = gpBeat.ChordName.Length > 0 &&
                        !String.Equals(previousNamedChord, gpBeat.ChordName,
                                       StringComparison.OrdinalIgnoreCase);
                    if (gpBeat.ChordName.Length > 0)
                        previousNamedChord = gpBeat.ChordName;
                    step.Frets = (int[])gpBeat.Frets.Clone();
                    step.LyricCue = gpBeat.LyricCue;
                    step.LyricIsVocal = IsVocalPart(track.Name) || track.InstrumentName == "Voice";
                    step.WrittenStroke = gpBeat.WrittenStroke;
                    step.WrittenSourceNotes = (gpBeat.Dynamic.Length == 0 ? String.Empty : "Dynamics: " + gpBeat.Dynamic + ". ") + (gpBeat.GradualDynamic.Length == 0 ? String.Empty : gpBeat.GradualDynamic + ". ") + gpBeat.Text;
                    int ticksPerWrittenBeat = measure.Denominator > 0
                        ? TicksPerQuarter * 4 / measure.Denominator
                        : TicksPerQuarter;
                    double writtenBeats = ticksPerWrittenBeat > 0
                        ? (double)gpBeat.DurationTicks / ticksPerWrittenBeat : 0;
                    step.SpokenText = DescribeBeat(measure, gpBeat,
                        step.ChordName, step.IsChange,
                        beatIndex == 0 && !String.Equals(previousSection,
                            measure.Section, StringComparison.OrdinalIgnoreCase));
                    if (writtenBeats > 0 && String.IsNullOrWhiteSpace(gpBeat.WrittenDurationName))
                    {
                        string duration =
                            writtenBeats.ToString("0.###", CultureInfo.InvariantCulture) +
                            (Math.Abs(writtenBeats - 1.0) < 0.001 ? " beat; " : " beats; ");
                        int colon = step.SpokenText.IndexOf(": ", StringComparison.Ordinal);
                        if (colon >= 0)
                            step.SpokenText = step.SpokenText.Insert(colon + 2, duration);
                    }
                    step.Detail = step.SpokenText;
                    if (gpBeat.Dynamic.Length > 0) step.Detail += " Dynamics: " + gpBeat.Dynamic + ".";
                    // The origin note already names its linked target in SpokenText.
                    // Keep the source flags for playback without repeating that cue.
                    if (gpBeat.GradualDynamic.Length > 0) step.Detail += " " + gpBeat.GradualDynamic + ".";
                    foreach (var marked in gpBeat.Notes)
                        if (marked.Fingering.Length > 0) step.Detail += " String " + marked.StringNumber + " fingering: " + marked.Fingering + ".";
                    step.Detail += DescribeAdditionalTechniques(gpBeat);
                    if (gpBeat.Notation.Length > 0) { step.Detail += " " + gpBeat.Notation; step.WrittenSourceNotes += " " + gpBeat.Notation; }
                    if (gpBeat.IsGrace) step.WrittenSourceNotes += " Grace note.";
                    var pedalState=track.Pedals.Where(p=>p.Quarter<=step.PlaybackQuarter+.000001).OrderBy(p=>p.Quarter).LastOrDefault();
                    if(pedalState!=null)step.PedalState=pedalState.Type=="stop"?"pedal released":"sustain pedal held";
                    source.AppendLine(step.Detail +
                        (String.IsNullOrWhiteSpace(step.LyricCue) ? String.Empty :
                         " Printed lyric: " + step.LyricCue));
                    result.Beats.Add(step);
                    beatLabels.Add(BeatPositionText(gpBeat.BeatPosition));
                }
                playbackMeasure.AfterStep = result.Beats.Count;
                result.PlaybackMeasures.Add(playbackMeasure);
                previousSection = measure.Section;
            }

            for (int index = 1; index < result.Beats.Count; index++)
            {
                BeatStep coming = result.Beats[index];
                if (!coming.IsChange) continue;
                BeatStep before = result.Beats[index - 1];
                string headsUp = " Next change: " + coming.ChordName + " at bar " +
                    coming.Bar + ", " + beatLabels[index] + ".";
                before.SpokenText += headsUp;
                before.Detail += headsUp;
            }

            AddScoreChordSuggestions(result, beatLabels);

            string nextNamedChord = String.Empty;
            for (int index = result.Beats.Count - 1; index >= 0; index--)
            {
                result.Beats[index].NextChordName = nextNamedChord;
                if (result.Beats[index].IsChange)
                    nextNamedChord = result.Beats[index].ChordName;
            }
            if(!String.IsNullOrWhiteSpace(song.SourceInstructions)){source.AppendLine("Source instructions and reference wording:");source.AppendLine(song.SourceInstructions);PdfSourceNotes.Attach(result,0,"Source instructions and reference wording",song.SourceInstructions);}
            result.SourceText = source.ToString();
            if (result.Beats.Count == 0)
            {
                reason = Loc.T("The selected instrument part has no score events.");
                return false;
            }
            NormalizeVocalChart(result);
            chart = result;
            reason = String.Format(Loc.T("Loaded {0} score beats from {1}."), result.Beats.Count, track.Name);
            return true;
        }

        public static bool IsVocalPart(string name){string value=name??"";return System.Text.RegularExpressions.Regex.IsMatch(value,@"\b(?:voice|vocals?|singer|choir|chorus|singstimme)\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase)||(System.Text.RegularExpressions.Regex.IsMatch(value,@"\b(?:soprano|alto|tenor|baritone)\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase)&&!System.Text.RegularExpressions.Regex.IsMatch(value,@"\b(?:guitar|gtr|bass|ukulele|sax|saxophone|trombone|recorder|clarinet)\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase));}
        public static bool IsVocalChart(BeatChart chart){return chart!=null&&(IsVocalPart(chart.SelectedPartName)||IsVocalPart(chart.SourceInstrumentName)||chart.Beats.Any(b=>b.PlaybackNotes.Any(n=>IsVocalPart(n.SourceInstrumentName))));}
        public static void NormalizeVocalChart(BeatChart chart){
            if(chart==null||!IsVocalChart(chart)||!chart.Beats.Any(b=>b.PlaybackNotes.Count>0)||!chart.Beats.Any(b=>b.Frets!=null&&b.Frets.Any(f=>f>=0)||b.PlaybackNotes.Any(n=>n.StringIndex>=0)))return;
            chart.SourceInstrumentName="Voice";chart.SourceStringCount=0;chart.TuningIsSupplied=false;
            var summary=new StringBuilder(chart.Title+"\r\nVocal part: "+chart.SelectedPartName+". Notes are shown as pitches, without guitar string or fret labels.\r\n");
            bool lyrics=chart.Beats.Any(b=>!String.IsNullOrWhiteSpace(b.LyricCue));
            summary.AppendLine(lyrics?"Supplied lyric syllables are retained at their source positions.":"No lyric syllables were supplied for this part in the decoded score. Vocal notes remain readable.");
            foreach(var beat in chart.Beats){beat.Frets=new[]{-1,-1,-1,-1,-1,-1};beat.LyricIsVocal=true;foreach(var note in beat.PlaybackNotes){note.StringIndex=-1;note.SourceInstrumentName="Voice";}
                double vocalBeat=beat.Beat;if(beat.Bar>=1&&beat.Bar<=chart.PlaybackMeasures.Count)vocalBeat=1+(beat.PlaybackQuarter-chart.PlaybackMeasures[beat.Bar-1].StartQuarter)*Math.Max(1,beat.WrittenMeterDenominator)/4.0;beat.SpokenText="Measure "+beat.Bar+", beat "+vocalBeat.ToString("0.###",CultureInfo.InvariantCulture)+": "+(beat.PlaybackNotes.Count==0?"Rest.":String.Join(" plus ",beat.PlaybackNotes.Select(n=>MusicReadingHelp.Note(n.Midi)+", "+StaffNotation.WrittenDuration(n)))+".");
                beat.Detail=beat.SpokenText+(String.IsNullOrWhiteSpace(beat.LyricCue)?"":" Lyrics: "+beat.LyricCue)+" "+beat.WrittenSourceNotes;summary.AppendLine(beat.Detail);
            }chart.SourceText=summary.ToString();
        }

        private static void AddScoreChordSuggestions(BeatChart chart, List<string> beatLabels)
        {
            // A written chord always takes precedence. A score without chord
            // symbols can still contain exact, recognizable played voicings.
            foreach (BeatStep beat in chart.Beats)
                if (!String.IsNullOrWhiteSpace(beat.ChordName)) return;
            chart.UsesScoreChordInference = true;
            int candidateBars = 0;
            int unexplainedBars = 0;
            var wholeBarCandidates = new HashSet<int>();
            string previousBarChord = String.Empty;
            for (int first = 0; first < chart.Beats.Count; )
            {
                int after = first + 1;
                int bar = chart.Beats[first].Bar;
                while (after < chart.Beats.Count && chart.Beats[after].Bar == bar) after++;
                var candidates = new Dictionary<int, string>();
                bool entireBarEvidence = false;
                for (int i = first; i < after; i++)
                {
                    BeatStep step = chart.Beats[i];
                    if (step.SpokenText.IndexOf("harmonic", StringComparison.OrdinalIgnoreCase) >= 0)
                        continue;
                    var pitches = new List<int>();
                    foreach (PlaybackNote note in step.PlaybackNotes) pitches.Add(note.Midi);
                    string chord = MusicReadingHelp.InferUniqueScoreChord(pitches);
                    if (chord.Length > 0) candidates[i] = chord;
                }
                if (candidates.Count == 0)
                {
                    var pitches = new List<int>();
                    bool hasHarmonic = false;
                    for (int i = first; i < after; i++)
                    {
                        BeatStep step = chart.Beats[i];
                        if (step.SpokenText.IndexOf("harmonic", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            hasHarmonic = true;
                            break;
                        }
                        foreach (PlaybackNote note in step.PlaybackNotes) pitches.Add(note.Midi);
                    }
                    string chord = hasHarmonic ? String.Empty :
                        MusicReadingHelp.InferUniqueScoreChord(pitches);
                    if (chord.Length > 0)
                    {
                        candidates[first] = chord;
                        entireBarEvidence = true;
                        wholeBarCandidates.Add(first);
                    }
                }
                if (candidates.Count == 0)
                {
                    unexplainedBars++;
                    previousBarChord = String.Empty;
                }
                else
                {
                    candidateBars++;
                    string active = String.Empty;
                    for (int i = first; i < after; i++)
                    {
                        string found;
                        if (candidates.TryGetValue(i, out found))
                        {
                            bool changed = !String.Equals(
                                active.Length > 0 ? active : previousBarChord,
                                found, StringComparison.OrdinalIgnoreCase);
                            active = found;
                            chart.Beats[i].IsInferredChange = changed;
                            if (changed)
                            {
                                string cue = entireBarEvidence
                                    ? "Possible " + found + " chord for this measure, inferred from notes across the measure; its exact start beat is unknown. "
                                    : "Possible change to " + found + " here, inferred from notes at this beat; no chord is printed. ";
                                chart.Beats[i].SpokenText = cue + chart.Beats[i].SpokenText;
                                chart.Beats[i].Detail = cue + chart.Beats[i].Detail;
                            }
                        }
                        chart.Beats[i].InferredChordName = active;
                    }
                    previousBarChord = active;
                }
                first = after;
            }
            for (int i = 1; i < chart.Beats.Count; i++)
            {
                if (!chart.Beats[i].IsInferredChange) continue;
                BeatStep next = chart.Beats[i];
                string notice = wholeBarCandidates.Contains(i)
                    ? " Next possible chord for bar " + next.Bar + " is " +
                      next.InferredChordName + "; its start beat is unconfirmed."
                    : " Next possible chord: " + next.InferredChordName +
                      " at bar " + next.Bar + ", " + beatLabels[i] +
                      "; inferred from score notes.";
                chart.Beats[i - 1].SpokenText += notice;
                chart.Beats[i - 1].Detail += notice;
            }
            chart.ImportNotice = "This score has no printed chord names. The reader found possible chords in " +
                candidateBars + " measures by matching played notes; " + unexplainedBars +
                " measures remain unnamed. A matching note set does not prove the harmony. " +
                "Alt Right Arrow and Alt Left Arrow move between possible changes.";
        }

        private static Staff ChooseStaff(Track track)
        {
            if (track == null || track.Staves == null || track.Staves.Count == 0)
                return null;
            for (int i = 0; i < track.Staves.Count; i++)
                if (track.Staves[i] != null && track.Staves[i].IsStringed)
                    return track.Staves[i];
            return track.Staves[0];
        }

        private static bool HasSoundingVoice(Bar bar)
        {
            for (int i = 0; i < bar.Voices.Count; i++)
            {
                Voice voice = bar.Voices[i];
                if (voice != null && !voice.IsEmpty && !voice.IsRestOnly)
                    return true;
            }
            return false;
        }

        private static GuitarProBeat ConvertBeat(Beat source, int voiceNumber,
                                                  int stringCount, int denominator,bool announceTuplet)
        {
            GuitarProBeat beat = new GuitarProBeat();
            beat.VoiceNumber = voiceNumber;
            beat.StartTicks = RoundToInt(source.DisplayStart);
            beat.DurationTicks = RoundToInt(source.DisplayDuration);
            beat.WrittenDurationName = StaffNotation.WrittenDurationName(source.Duration.ToString(),(int)source.Dots,
                source.HasTuplet?(int)source.TupletNumerator:1,source.HasTuplet?(int)source.TupletDenominator:1,false,announceTuplet);
            beat.TupletActual=source.HasTuplet?(int)source.TupletNumerator:1;
            beat.TupletNormal=source.HasTuplet?(int)source.TupletDenominator:1;
            int ticksPerBeat = denominator > 0
                ? TicksPerQuarter * 4 / denominator : TicksPerQuarter;
            if (ticksPerBeat <= 0)
                ticksPerBeat = TicksPerQuarter;
            beat.BeatPosition = 1.0 +
                                (double)beat.StartTicks / ticksPerBeat;
            beat.IsRest = source.IsRest;
            beat.IsGrace = source.GraceType != GraceType.None;
            beat.Vibrato = VibratoDescription(source.Vibrato);
            beat.Notation = DescribeBeatNotation(source,announceTuplet,beat.WrittenDurationName.Length==0);
            beat.WrittenStroke = WrittenStrokeDescription(source);
            beat.Dynamic = DynamicDescription(source.Dynamics);
            beat.StartGain = beat.EndGain = ComposerExpression.Gain(source.Dynamics.ToString().ToLowerInvariant());
            if (source.Crescendo != CrescendoType.None)
                beat.GradualDynamic = source.Crescendo.ToString().ToLowerInvariant();
            if (source.Chord != null && !String.IsNullOrWhiteSpace(source.Chord.Name))
                beat.ChordName = ShortText(source.Chord.Name, 40);
            beat.Text = source.Text ?? String.Empty;
            if (source.Lyrics != null)
            {
                List<string> printedLyrics = new List<string>();
                foreach (string lyric in source.Lyrics)
                    if (!String.IsNullOrWhiteSpace(lyric))
                        printedLyrics.Add(lyric.Trim());
                beat.LyricCue = String.Join(" / ", printedLyrics.ToArray());
            }
            beat.Frets = new int[stringCount];
            for (int i = 0; i < beat.Frets.Length; i++)
                beat.Frets[i] = -1;

            for (int noteIndex = 0; noteIndex < source.Notes.Count; noteIndex++)
            {
                Note note = source.Notes[noteIndex];
                GuitarProNote value = new GuitarProNote();
                int sourceString = RoundToInt(note.String);
                if (note.IsStringed && sourceString >= 1 &&
                    sourceString <= stringCount)
                {
                    // alphaTab/Guitar Pro number the low E as 1 and high e
                    // as 6. The rest of this app uses high-to-low order.
                    value.StringNumber = stringCount - sourceString + 1;
                    value.Fret = note.IsDead ? -1 : RoundToInt(note.Fret);
                    if (!note.IsDead && value.Fret >= 0)
                        beat.Frets[value.StringNumber - 1] = value.Fret;
                }
                double pitch = note.RealValue;
                if (!Double.IsNaN(pitch) && !Double.IsInfinity(pitch) &&
                    pitch >= 0 && pitch <= 127)
                    value.MidiPitch = RoundToInt(pitch);
                value.IsDead = note.IsDead;
                value.IsTieDestination = note.IsTieDestination;
                value.IsTieOrigin = note.IsTieOrigin;
                value.IsPercussion = note.IsPercussion;
                value.WrittenMidi = RoundToInt(note.DisplayValue);
                if (note.IsPercussion) ReadPercussionIdentity(note, value);
                value.IsHammerPullOrigin = note.IsHammerPullOrigin;
                value.IsHammerPullDestination = note.IsHammerPullDestination;
                if (note.IsHammerPullOrigin && note.HammerPullDestination != null &&
                    note.HammerPullDestination.IsStringed && !note.HammerPullDestination.IsDead &&
                    note.HammerPullDestination.String == note.String)
                    value.HammerPullTargetFret = RoundToInt(note.HammerPullDestination.Fret);
                value.IsPalmMute = note.IsPalmMute;
                value.IsHarmonic = note.IsHarmonic;value.HarmonicKind=note.IsHarmonic?note.HarmonicType.ToString().ToLowerInvariant():"";
                value.IsGhost = note.IsGhost;
                value.Bend = BendCurveDescription(note);
                if (note.BendPoints != null && note.BendPoints.Count > 0 && note.BendPoints.Count <= 128) {
                    var curve = new List<double>();
                    foreach(var point in note.BendPoints) { curve.Add(Math.Max(0,Math.Min(1,point.Offset/60.0))); curve.Add(point.Value/2.0); }
                    value.PitchCurve = curve.ToArray();
                } else if (note.SlideTarget != null && (note.SlideOutType == SlideOutType.Legato || note.SlideOutType == SlideOutType.Shift)) {
                    value.PitchCurve = new double[]{0,0,.45,0,1,note.SlideTarget.RealValue-note.RealValue};
                    if(note.SlideOutType == SlideOutType.Legato) value.LegatoTarget=RoundToInt(note.SlideTarget.RealValue);
                }
                if(value.PitchCurve==null&&note.IsHammerPullOrigin&&note.HammerPullDestination!=null&&Math.Abs(note.HammerPullDestination.RealValue-note.RealValue)<=24){value.LegatoTarget=RoundToInt(note.HammerPullDestination.RealValue);value.PitchCurve=new double[]{0,0,.9999,0,1,note.HammerPullDestination.RealValue-note.RealValue};}
                var fingers = new List<string>();
                AddWrittenFinger(fingers, "left hand", note.LeftHandFinger);
                AddWrittenFinger(fingers, "right hand", note.RightHandFinger);
                value.Fingering = String.Join(", ", fingers.ToArray());
                if (note.IsTrill && note.IsStringed && note.TrillFret >= 0)
                    value.Trill = "trill to fret " + RoundToInt(note.TrillFret);
                value.SlideIn = SlideInDescription(note.SlideInType);
                value.SlideOut = SlideTargetDescription(note);
                value.Vibrato = VibratoDescription(note.Vibrato);
                value.IsLetRing = note.IsLetRing;
                value.IsLeftHandTapped = note.IsLeftHandTapped;
                value.IsStaccato = note.IsStaccato;
                beat.Notes.Add(value);
            }
            beat.Notes.Sort(CompareNotes);
            return beat;
        }

        internal static string SourceProgramName(int program,string fallback)
        {
            var type=typeof(Note).Assembly.GetType("AlphaTab.Midi.GeneralMidi");
            var method=type==null?null:type.GetMethod("GetName",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public);
            return method==null?fallback:(string)method.Invoke(null,new object[]{(double)program});
        }
        private static void ReadPercussionIdentity(Note source,GuitarProNote target)
        {
            var type=typeof(Note).Assembly.GetType("AlphaTab.Model.PercussionMapper");
            if(type!=null) {
                var name=type.GetMethod("GetArticulationName",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public);
                if(name!=null)target.UnpitchedName=(string)name.Invoke(null,new object[]{source})??String.Empty;
                var map=type.GetMethod("GetArticulation",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public);
                object articulation=map==null?null:map.Invoke(null,new object[]{source});
                if(articulation!=null) {
                    var pitch=articulation.GetType().GetProperty("OutputMidiNumber");
                    if(pitch!=null)target.MidiPitch=RoundToInt(Convert.ToDouble(pitch.GetValue(articulation,null)));
                }
            }
            if(target.UnpitchedName.Length==0)target.UnpitchedName=target.MidiPitch>=35&&target.MidiPitch<=81?ComposerPercussion.Name(target.MidiPitch):"Percussion hit "+target.MidiPitch;
            target.StringNumber=0;target.Fret=-1;target.WrittenMidi=-1;
        }

        private static string DescribeBeatNotation(Beat beat,bool announceTuplet,bool durationNameMissing)
        {
            var marks = new List<string>();
            if (beat.Dots > 0 && durationNameMissing) marks.Add(beat.Dots==1?"dotted":beat.Dots==2?"double-dotted":beat.Dots==3?"triple-dotted":beat.Dots+" dots");
            if (beat.Fermata != null) marks.Add("Fermata " + beat.Fermata.Type);
            if (beat.Tap) marks.Add("Tapping");
            if (beat.Slap) marks.Add("Slap");
            if (beat.Pop) marks.Add("Pop");
            if (beat.HasRasgueado) marks.Add("Rasgueado " + beat.Rasgueado);
            if (beat.IsTremolo) marks.Add("Tremolo picking");
            if (beat.Vibrato != VibratoType.None) marks.Add("Beat vibrato " + beat.Vibrato);
            if (beat.HasWhammyBar) marks.Add("Whammy bar " + beat.WhammyBarType);
            if (beat.Fade.ToString() != "None") marks.Add("Fade " + beat.Fade);
            if (beat.Ottava.ToString() != "Regular") marks.Add("Written octave marking " + beat.Ottava);
            if (beat.IsLegatoOrigin) marks.Add("Legato begins");
            if (beat.IsLegatoDestination) marks.Add("Legato continuation");
            foreach (Note note in beat.Notes)
            {
                if (note.Accentuated.ToString() != "None") marks.Add("Accent " + note.Accentuated);
                if (note.Ornament.ToString() != "None") marks.Add("Ornament " + note.Ornament);
                if (note.IsSlurOrigin) marks.Add("Slur begins");
                if (note.IsSlurDestination) marks.Add("Slur continuation");
            }
            return String.Join("; ", marks.Distinct().ToArray());
        }

        private static string WrittenStrokeDescription(Beat source)
        {
            // Direction belongs only to this written beat. Never carry it
            // forward or infer alternating strokes on unmarked attacks.
            var strokes = new List<string>();
            if (!source.IsRest)
            {
                if (source.PickStroke == PickStroke.Down) strokes.Add("Downstroke");
                else if (source.PickStroke == PickStroke.Up) strokes.Add("Upstroke");
                switch (source.BrushType)
                {
                    case BrushType.BrushDown: strokes.Add("Downward brush"); break;
                    case BrushType.BrushUp: strokes.Add("Upward brush"); break;
                    case BrushType.ArpeggioDown: strokes.Add("Downward arpeggio"); break;
                    case BrushType.ArpeggioUp: strokes.Add("Upward arpeggio"); break;
                }
            }
            return String.Join("; ", strokes.ToArray());
        }

        private static void ApplyGradualDynamics(GuitarProTrack track)
        {
            foreach (var voice in track.Measures.SelectMany(m=>m.Beats).GroupBy(b=>b.SourceStaff+"|"+b.VoiceNumber)) {
                var beats=voice.ToList();
                for(int i=0;i<beats.Count;i++) {
                    string mark=beats[i].PlaybackRamp;
                    if (mark.Length==0) continue;
                    int end=i+1;
                    while(end<beats.Count && beats[end].PlaybackRamp==mark && beats[end].Dynamic.Length==0) end++;
                    double initial=beats[i].StartGain;
                    double target=end<beats.Count?beats[end].StartGain:initial;
                    bool louder=mark=="crescendo";
                    if(louder ? target<=initial : target>=initial) target=louder?Math.Min(1.35,initial*1.35):initial*.65;
                    double ticks=0; for(int j=i;j<end;j++) ticks+=Math.Max(1,beats[j].DurationTicks);
                    double elapsed=0;
                    for(int j=i;j<end;j++) {
                        beats[j].StartGain=initial+(target-initial)*elapsed/ticks;
                        elapsed+=Math.Max(1,beats[j].DurationTicks);
                        beats[j].EndGain=initial+(target-initial)*elapsed/ticks;
                    }
                    i=end-1;
                }
            }
        }
        private static void AddWrittenFinger(List<string> result, string hand, Fingers finger)
        {
            string name;
            switch (finger) {
                case Fingers.Thumb: name = "thumb"; break;
                case Fingers.IndexFinger: name = "index"; break;
                case Fingers.MiddleFinger: name = "middle"; break;
                case Fingers.AnnularFinger: name = "ring"; break;
                case Fingers.LittleFinger: name = "little finger"; break;
                default: return;
            }
            result.Add(hand + " " + name);
        }
        private static string DynamicDescription(DynamicValue value)
        {
            switch (value.ToString().ToLowerInvariant()) {
                case "ppp": return "pianississimo"; case "pp": return "pianissimo";
                case "p": return "piano"; case "mp": return "mezzo piano";
                case "mf": return "mezzo forte"; case "f": return "forte";
                case "ff": return "fortissimo"; case "fff": return "fortississimo";
                default: return String.Empty;
            }
        }
        private static string BendAmount(double value)
        {
            double semitones = Math.Abs(value) / 2.0;
            if (Math.Abs(semitones - .5) < .001) return "quarter step";
            if (Math.Abs(semitones - 1) < .001) return "half step";
            if (Math.Abs(semitones - 2) < .001) return "whole step";
            return semitones.ToString("0.###", CultureInfo.InvariantCulture) + " semitones";
        }
        private static string BendCurveDescription(Note note)
        {
            if (note.BendPoints == null || note.BendPoints.Count == 0) return BendDescription(note.BendType);
            var values = new List<double>();
            foreach (var point in note.BendPoints)
                if (values.Count == 0 || Math.Abs(values[values.Count - 1] - point.Value) > .001) values.Add(point.Value);
            var parts = new List<string>();
            if (values[0] > 0) parts.Add((note.IsContinuedBend ? "hold bend " : "pre-bend ") + BendAmount(values[0]));
            for (int i = 1; i < values.Count; i++) {
                double from = values[i-1], to = values[i];
                if (to > from) parts.Add((from == 0 ? "bend " : "bend further to ") + BendAmount(to));
                else parts.Add(to == 0 ? "release to original pitch" : "release to " + BendAmount(to));
            }
            return parts.Count == 0 ? BendDescription(note.BendType) : String.Join(", then ", parts.ToArray());
        }
        private static string SlideTargetDescription(Note note)
        {
            string label = SlideOutDescription(note.SlideOutType);
            if ((note.SlideOutType == SlideOutType.Shift || note.SlideOutType == SlideOutType.Legato) && note.SlideTarget != null && note.SlideTarget.IsStringed && !note.SlideTarget.IsDead && note.SlideTarget.Fret >= 0)
                label += " to fret " + RoundToInt(note.SlideTarget.Fret).ToString(CultureInfo.InvariantCulture);
            return label;
        }

        private static string BendDescription(BendType bend)
        {
            switch (bend)
            {
                case BendType.Bend: return "bend";
                case BendType.Release: return "bend release";
                case BendType.BendRelease: return "bend and release";
                case BendType.Hold: return "held bend";
                case BendType.Prebend: return "pre-bend";
                case BendType.PrebendBend: return "pre-bend then bend";
                case BendType.PrebendRelease: return "pre-bend and release";
                case BendType.Custom: return "custom bend";
                default: return String.Empty;
            }
        }

        private static string SlideInDescription(SlideInType slide)
        {
            switch (slide)
            {
                case SlideInType.IntoFromBelow: return "slide in from below";
                case SlideInType.IntoFromAbove: return "slide in from above";
                default: return String.Empty;
            }
        }

        private static string SlideOutDescription(SlideOutType slide)
        {
            switch (slide)
            {
                case SlideOutType.Shift: return "shift slide";
                case SlideOutType.Legato: return "legato slide";
                case SlideOutType.OutUp: return "slide out upward";
                case SlideOutType.OutDown: return "slide out downward";
                case SlideOutType.PickSlideUp: return "pick slide upward";
                case SlideOutType.PickSlideDown: return "pick slide downward";
                default: return String.Empty;
            }
        }

        private static string VibratoDescription(VibratoType vibrato)
        {
            switch (vibrato)
            {
                case VibratoType.Slight: return "slight vibrato";
                case VibratoType.Wide: return "wide vibrato";
                default: return String.Empty;
            }
        }

        private static string DescribeAdditionalTechniques(GuitarProBeat beat)
        {
            var descriptions = new List<string>();
            foreach (GuitarProNote note in beat.Notes)
            {
                var marks = new List<string>();
                if (note.Bend.Length > 0) marks.Add(note.Bend);
                if (note.Trill.Length > 0) marks.Add(note.Trill);
                if (note.SlideIn.Length > 0) marks.Add(note.SlideIn);
                if (note.SlideOut.Length > 0) marks.Add(note.SlideOut);
                if (note.Vibrato.Length > 0) marks.Add(note.Vibrato);
                if (note.IsLetRing) marks.Add("let ring");
                if (note.IsLeftHandTapped) marks.Add("left-hand tapping");
                if (note.IsStaccato) marks.Add("staccato");
                if (marks.Count == 0) continue;
                string location = note.StringNumber > 0 ? "string " + note.StringNumber :
                    note.MidiPitch >= 0 ? MusicReadingHelp.Note(note.MidiPitch) : "unpitched note";
                descriptions.Add(location + ": " + String.Join(", ", marks.ToArray()) + ".");
            }
            return descriptions.Count == 0 ? String.Empty :
                " Additional written techniques: " + String.Join(" ", descriptions.ToArray());
        }

        private static int CompareBeats(GuitarProBeat left, GuitarProBeat right)
        {
            int start = left.StartTicks.CompareTo(right.StartTicks);
            return start != 0 ? start :
                   left.VoiceNumber.CompareTo(right.VoiceNumber);
        }

        public static bool UsesFretReading(string name,int program) {
            string value=(name??"").ToLowerInvariant();
            if(System.Text.RegularExpressions.Regex.IsMatch(value,@"\b(guitar|gtr|bass|ukulele|mandolin|banjo|lute|bouzouki)\d*\b"))return true;
            if(System.Text.RegularExpressions.Regex.IsMatch(value,@"\b(keyboards?|piano|organ|synth|voice|vocals?|singer|violin|viola|cello|flute|trumpet|trombone|clarinet|saxophone|drums?|percussion|harp)\d*\b"))return false;
            return program>=24&&program<=39;
        }
        public static int PreferredPart(string name)
        {
            name=(name??String.Empty).ToLowerInvariant();
            if(name.Contains("vocal") || name.Contains("voice") ||
               name.Contains("piano") || name.Contains("organ") ||
               name.Contains("synth") || name.Contains("cello") ||
               name.Contains("violin") || name.Contains("violon") ||
               name.Contains("percussion") || name.Contains("aahs") ||
               name.Contains("oohs") || name.Contains("strings chord"))return -1;
            if(name.Contains("acoustic") || name.Contains("nylon") || name.Contains("steel string"))return 2;
            if(name.Contains("guitar") || name.Contains("gtr") ||
               name.Contains("arpeggio") || name.Contains("pick"))return 1;
            return 0;
        }

        private static int CompareNotes(GuitarProNote left, GuitarProNote right)
        {
            if (left.StringNumber == 0 || right.StringNumber == 0)
                return left.MidiPitch.CompareTo(right.MidiPitch);
            return left.StringNumber.CompareTo(right.StringNumber);
        }

        private static string HammerPullCue(GuitarProNote note)
        {
            if (!note.IsHammerPullOrigin) return String.Empty;
            if (note.Fret >= 0 && note.HammerPullTargetFret >= 0)
            {
                if (note.HammerPullTargetFret > note.Fret)
                    return "hammer-on to fret " + note.HammerPullTargetFret;
                if (note.HammerPullTargetFret < note.Fret)
                    return "pull-off to fret " + note.HammerPullTargetFret;
            }
            return "hammer-on/pull-off";
        }

        private static string DescribeBeat(GuitarProMeasure measure,
                                           GuitarProBeat beat,
                                           string activeChord,
                                           bool isChange,
                                           bool sectionStart)
        {
            StringBuilder text = new StringBuilder();
            string section = measure.Section.Trim(' ', '.', ':', '-');
            if (section.Length > 0 && sectionStart)
                text.Append(section).Append(". ");
            if(beat.SourceStaff.Length>0)text.Append("Staff ").Append(beat.SourceStaff).Append(", voice ").Append(beat.VoiceNumber).Append(". ");
            text.Append("Bar ").Append(measure.Number)
                .Append(", ").Append(BeatPositionText(beat.BeatPosition))
                .Append(": ");

            if (beat.IsRest)
                text.Append("Rest");
            else
            {
                if (beat.ChordName.Length > 0)
                    text.Append(isChange ? "Change to " : "Printed chord ")
                        .Append(beat.ChordName);
                if (beat.Notes.Count > 0)
                {
                    if (beat.ChordName.Length > 0) text.Append("; ");
                    text.Append("play ");
                    for (int i = 0; i < beat.Notes.Count; i++)
                    {
                        if (i > 0)
                            text.Append("; ");
                        GuitarProNote note = beat.Notes[i];
                        if (note.StringNumber > 0)
                        {
                            text.Append("string ").Append(note.StringNumber).Append(' ');
                            if (note.IsDead)
                                text.Append("muted");
                            else if (note.Fret == 0)
                                text.Append("open");
                            else
                                text.Append("fret ").Append(note.Fret);
                            if (!note.IsDead && note.MidiPitch >= 0) text.Append(", note ").Append(MusicReadingHelp.Note(note.MidiPitch));
                        }
                        else if (note.MidiPitch >= 0)
                            text.Append(note.IsPercussion ? note.UnpitchedName : MusicReadingHelp.Note(note.WrittenMidi >= 0 ? note.WrittenMidi : note.MidiPitch));
                        else
                            text.Append("unpitched note");
                        if (note.IsTieDestination)
                            text.Append(", tied");
                        if (note.IsHarmonic)
                            text.Append(", ").Append(String.IsNullOrEmpty(note.HarmonicKind)?"harmonic":note.HarmonicKind+" harmonic");
                        if (note.IsPalmMute)
                            text.Append(", palm muted");
                        if(note.IsHammerPullOrigin)text.Append(", ").Append(HammerPullCue(note));
                        if(note.IsGhost)text.Append(", ghost note");
                    }
                }
            }
            bool hasEvent = beat.IsRest || beat.ChordName.Length > 0 || beat.Notes.Count > 0;
            if (beat.Text.Length > 0)
            {
                if (hasEvent) text.Append("; ");
                text.Append("Written instruction: ").Append(beat.Text);
                hasEvent = true;
            }
            if (!String.IsNullOrWhiteSpace(beat.WrittenStroke))
            {
                if (hasEvent) text.Append("; ");
                text.Append("Written stroke: ").Append(beat.WrittenStroke);
                hasEvent = true;
            }
            if (measure.IsRepeatStart && beat.Number == 1)
            {
                if (hasEvent) text.Append("; ");
                text.Append("repeat starts here");
                hasEvent = true;
            }
            if (measure.IsRepeatEnd &&
                beat.Number == measure.Beats.Count && measure.RepeatCount > 0)
            {
                if (hasEvent) text.Append("; ");
                text.Append("repeat ends, count ").Append(measure.RepeatCount);
                hasEvent = true;
            }
            if (!hasEvent) text.Length -= 2;
            text.Append('.');
            return text.ToString();
        }

        private static string ImportedKeyName(int fifths,string mode)
        {
            if(fifths < -7 || fifths > 7)return String.Empty;
            string[] major={"C flat","G flat","D flat","A flat","E flat","B flat","F","C","G","D","A","E","B","F sharp","C sharp"};
            string[] minor={"A flat","E flat","B flat","F","C","G","D","A","E","B","F sharp","C sharp","G sharp","D sharp","A sharp"};
            bool isMinor=String.Equals(mode,"Minor",StringComparison.OrdinalIgnoreCase);
            return (isMinor?minor:major)[fifths+7]+(isMinor?" minor":" major");
        }
        private static string BeatPositionText(double position)
        {
            int whole = (int)Math.Floor(position + 0.0001);
            double fraction = position - whole;
            if (Math.Abs(fraction) < 0.001)
                return "beat " + whole;
            if (Math.Abs(fraction - 0.25) < 0.001)
                return "beat " + whole + " e";
            if (Math.Abs(fraction - 0.5) < 0.001)
                return "beat " + whole + " and";
            if (Math.Abs(fraction - 0.75) < 0.001)
                return "beat " + whole + " a";
            return "beat " + position.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private static string ShortText(string value, int maximum)
        {
            if (String.IsNullOrWhiteSpace(value)) return String.Empty;
            string cleaned = value.Replace('\r', ' ').Replace('\n', ' ').Trim();
            return cleaned.Length <= maximum ? cleaned : cleaned.Substring(0, maximum) + "...";
        }

        private static int RoundToInt(double value)
        {
            if (Double.IsNaN(value) || Double.IsInfinity(value))
                return 0;
            if (value > Int32.MaxValue)
                return Int32.MaxValue;
            if (value < Int32.MinValue)
                return Int32.MinValue;
            return (int)Math.Round(value);
        }

        private static string DetectFormat(byte[] data)
        {
            if (data.Length >= 4)
            {
                string firstFour = Encoding.ASCII.GetString(data, 0, 4);
                if (firstFour == "BCFZ" || firstFour == "BCFS")
                    return "Guitar Pro 6 GPX";
                if (data[0] == (byte)'P' && data[1] == (byte)'K')
                    return "Guitar Pro 7/8 GP";
            }
            if (data.Length >= 31)
            {
                string header = Encoding.ASCII.GetString(data, 1, 30);
                if (header.IndexOf("GUITAR PRO", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (header.IndexOf("v5", StringComparison.OrdinalIgnoreCase) >= 0)
                        return "Guitar Pro 5 GP5";
                    if (header.IndexOf("v4", StringComparison.OrdinalIgnoreCase) >= 0)
                        return "Guitar Pro 4 GP4";
                    if (header.IndexOf("v3", StringComparison.OrdinalIgnoreCase) >= 0)
                        return "Guitar Pro 3 GP3";
                }
            }
            return "Guitar Pro score";
        }
    }
}
