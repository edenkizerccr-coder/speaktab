using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml;

namespace AccessibleGuitarTabReader
{
    // Reads the notation and chord symbols in MuseScore's native score XML.
    // MSCZ is a ZIP container with one MSCX score; both forms use this parser.
    public static class MuseScoreLoader
    {
        private const long MaxFileBytes = 25L * 1024 * 1024;
        private const long MaxXmlBytes = 20L * 1024 * 1024;
        private const int MaxZipEntries = 256;
        private const int MaxMeasures = 5000;
        private const int MaxSteps = 10000;

        private sealed class PartInfo
        {
            public string Name = "Score staff";
            public string TrackName = String.Empty;
            public string InstrumentName = String.Empty;
            public string InstrumentId = String.Empty;
            public bool IsVocal;
            public bool IsGuitar;
            public bool IsUnpitchedPercussion;
            public bool HasChromaticTransposition;
            public int ChromaticTransposition;
            public int[] Tuning = new int[0];
            public List<string> StaffIds = new List<string>();
            public List<SourceStaffClef> Clefs = new List<SourceStaffClef>();
            public Dictionary<int, string> DrumNames = new Dictionary<int, string>();
        }

        private sealed class Position
        {
            public List<PlaybackNote> PlaybackNotes = new List<PlaybackNote>();
            public List<ScoreRest> PlaybackRests = new List<ScoreRest>();
            public List<string> WrittenNotes = new List<string>();
            public int GraceNoteCount;
            public List<string> PercussionNames = new List<string>();
            public Dictionary<PlaybackNote, int> WrittenTpcs =
                new Dictionary<PlaybackNote, int>();
            public List<string> NotationCues = new List<string>();
            public List<PedalEvent> PedalEvents = new List<PedalEvent>();
            public List<HairpinEvent> HairpinEvents = new List<HairpinEvent>();
            public List<TrillEvent> TrillEvents = new List<TrillEvent>();
            public List<DynamicEvent> DynamicEvents = new List<DynamicEvent>();
            public string KeySignatureChange = String.Empty;
            public int Tick;
            public int Duration;
            public bool IsRest;
            public bool HasSound;
            public string Chord = String.Empty;
            public string Section = String.Empty;
            public string SectionCue = String.Empty;
            public string Lyric = String.Empty;
            public List<string> Lyrics = new List<string>();
            public List<LyricSyllable> LyricSyllables = new List<LyricSyllable>();
            public string Meter = String.Empty;
            public double TempoBpm;
            public int[] Frets = new int[] { -1, -1, -1, -1, -1, -1 };
            public List<int> Pitches = new List<int>();
        }

        private sealed class PedalEvent
        {
            public string Staff;
            public bool Down;
        }

        private sealed class HairpinEvent
        {
            public string Staff;
            public bool Begins;
            public string Name;
        }

        private sealed class DynamicEvent
        {
            public string Staff;
            public string Mark;
        }

        private sealed class TrillEvent
        {
            public string Staff;
            public bool Begins;
        }

        public static bool TryImport(string path, out BeatChart chart, out string error)
        {
            return TryImport(path, -1, out chart, out error);
        }

        // The zero-based index is the order returned by TryInspect.  A negative
        // index keeps the established automatic guitar choice for old readings.
        public static bool TryImport(string path, int selectedPartIndex,
                                     out BeatChart chart, out string error)
        {
            chart = null;
            XmlDocument document;
            if (!TryOpen(path, out document, out error)) return false;
            return ParseDocument(document, Path.GetFileNameWithoutExtension(path),
                                 selectedPartIndex, out chart, out error);
        }

        public static bool TryInspect(string path, out string[] partNames,
                                      out string error)
        {
            partNames = new string[0];
            XmlDocument document;
            if (!TryOpen(path, out document, out error)) return false;
            XmlNode root = document.DocumentElement;
            XmlNode score = root == null ? null : Child(root, "Score");
            if (root == null || root.LocalName != "museScore" || score == null)
            {
                error = Loc.T("This file does not contain a MuseScore score.");
                return false;
            }
            List<PartInfo> parts = ReadParts(score);
            List<PartInfo> readable = ReadableParts(score, parts);
            if (readable.Count == 0)
            {
                error = Loc.T("The MuseScore score has no readable instrument part.");
                return false;
            }
            partNames = new string[readable.Count];
            for (int i = 0; i < readable.Count; i++)
                partNames[i] = PartChoiceName(readable[i]);
            error = String.Empty;
            return true;
        }

        private static bool TryOpen(string path, out XmlDocument document,
                                    out string error)
        {
            document = null;
            error = String.Empty;
            if (String.IsNullOrWhiteSpace(path))
            {
                error = Loc.T("Choose a MuseScore .mscz or .mscx file.");
                return false;
            }
            string extension = Path.GetExtension(path).ToLowerInvariant();
            if (extension != ".mscz" && extension != ".mscx")
            {
                error = Loc.T("This is not a MuseScore .mscz or .mscx file.");
                return false;
            }
            try
            {
                FileInfo file = new FileInfo(path);
                if (!file.Exists)
                {
                    error = Loc.T("The MuseScore file was not found.");
                    return false;
                }
                if (file.Length == 0)
                {
                    error = Loc.T("The MuseScore file is empty.");
                    return false;
                }
                if (file.Length > MaxFileBytes)
                {
                    error = Loc.T("This MuseScore file exceeds the 25 MB import limit.");
                    return false;
                }

                byte[] xml = extension == ".mscz" ? ReadMscz(path) : ReadBounded(path);
                document = ReadSafeXml(xml);
                return true;
            }
            catch (InvalidDataException exception)
            {
                error = String.Format(Loc.T("Could not read the MuseScore file: {0}"), exception.Message);
                return false;
            }
            catch (XmlException exception)
            {
                error = exception.Message.IndexOf("DTD", StringComparison.OrdinalIgnoreCase) >= 0
                    ? Loc.T("This MuseScore file contains a prohibited XML document type.")
                    : String.Format(Loc.T("The MuseScore score XML is damaged or unsupported: {0}"), exception.Message);
                return false;
            }
            catch (Exception exception)
            {
                error = String.Format(Loc.T("Could not open the MuseScore file: {0}"), exception.Message);
                return false;
            }
        }

        private static byte[] ReadBounded(string path)
        {
            using (FileStream stream = File.OpenRead(path))
                return CopyBounded(stream, MaxXmlBytes);
        }

        private static byte[] ReadMscz(string path)
        {
            using (FileStream stream = File.OpenRead(path))
            using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Read, false))
            {
                if (archive.Entries.Count > MaxZipEntries)
                    throw new InvalidDataException(Loc.T("The archive contains too many files."));
                ZipArchiveEntry index = null;
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (String.Equals(entry.FullName, "META-INF/container.xml",
                                      StringComparison.OrdinalIgnoreCase))
                    {
                        index = entry;
                        break;
                    }
                }
                ZipArchiveEntry chosen = null;
                if (index != null)
                {
                    if (index.Length > 128 * 1024)
                        throw new InvalidDataException(Loc.T("The archive index is too large."));
                    XmlDocument container;
                    using (Stream containerStream = index.Open())
                        container = ReadSafeXml(CopyBounded(containerStream, 128 * 1024));
                    XmlNode rootfiles = Child(container.DocumentElement, "rootfiles");
                    foreach (XmlNode rootfile in Children(rootfiles, "rootfile"))
                    {
                        string name = Attribute(rootfile, "full-path");
                        if (!name.EndsWith(".mscx", StringComparison.OrdinalIgnoreCase))
                            continue;
                        foreach (ZipArchiveEntry entry in archive.Entries)
                            if (String.Equals(entry.FullName, name,
                                              StringComparison.OrdinalIgnoreCase))
                            {
                                chosen = entry;
                                break;
                            }
                        if (chosen != null) break;
                    }
                    if (chosen == null)
                        throw new InvalidDataException(
                            Loc.T("The archive index does not point to a readable .mscx score."));
                }
                else
                {
                    // Older archives can omit META-INF/container.xml. Take the
                    // one score at archive root; excerpts are not the main score.
                    foreach (ZipArchiveEntry entry in archive.Entries)
                        if (entry.FullName.IndexOf('/') < 0 &&
                            entry.FullName.EndsWith(".mscx",
                                                     StringComparison.OrdinalIgnoreCase))
                        {
                            if (chosen != null)
                                throw new InvalidDataException(
                                    Loc.T("The archive has multiple scores and no index to choose one."));
                            chosen = entry;
                        }
                }
                if (chosen == null)
                    throw new InvalidDataException(Loc.T("No .mscx score is inside the .mscz archive."));
                if (chosen.Length > MaxXmlBytes)
                    throw new InvalidDataException(Loc.T("The score XML exceeds the 20 MB import limit."));
                using (Stream xml = chosen.Open())
                    return CopyBounded(xml, MaxXmlBytes);
            }
        }

        private static byte[] CopyBounded(Stream source, long limit)
        {
            using (MemoryStream output = new MemoryStream())
            {
                byte[] buffer = new byte[8192];
                int read;
                while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
                {
                    if (output.Length + read > limit)
                        throw new InvalidDataException(Loc.T("An XML file inside the archive exceeds its safe size limit."));
                    output.Write(buffer, 0, read);
                }
                return output.ToArray();
            }
        }

        private static XmlDocument ReadSafeXml(byte[] xml)
        {
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.DtdProcessing = DtdProcessing.Prohibit;
            settings.XmlResolver = null;
            settings.MaxCharactersInDocument = MaxXmlBytes;
            using (MemoryStream stream = new MemoryStream(xml, false))
            using (XmlReader reader = XmlReader.Create(stream, settings))
            {
                XmlDocument document = new XmlDocument();
                document.XmlResolver = null;
                document.Load(reader);
                return document;
            }
        }

        private static bool ParseDocument(XmlDocument document, string fileTitle,
                                          int selectedPartIndex,
                                          out BeatChart chart, out string error)
        {
            chart = null;
            error = String.Empty;
            XmlNode root = document.DocumentElement;
            if (root == null || root.LocalName != "museScore")
            {
                error = Loc.T("This file does not contain a MuseScore score.");
                return false;
            }
            XmlNode score = Child(root, "Score");
            if (score == null)
            {
                error = Loc.T("The MuseScore file has no score.");
                return false;
            }

            int division = Number(Text(Child(score, "Division")), 480);
            if (division < 1 || division > 10000) division = 480;
            List<PartInfo> readableParts = ReadableParts(score, ReadParts(score));
            if (readableParts.Count == 0)
            {
                error = Loc.T("The MuseScore score has no readable instrument part.");
                return false;
            }
            PartInfo selectedPart = null;
            if (selectedPartIndex >= 0)
            {
                if (selectedPartIndex >= readableParts.Count)
                {
                    error = Loc.T("That instrument part is not in this MuseScore score.");
                    return false;
                }
                selectedPart = readableParts[selectedPartIndex];
            }
            else
            {
                // Retain existing guitar-first behavior for old guitar scores.
                // Otherwise read the first real part instead of rejecting it.
                selectedPart = readableParts[0];
                foreach (PartInfo candidate in readableParts)
                    if (candidate.IsGuitar || candidate.Tuning.Length == 6)
                    {
                        selectedPart = candidate;
                        break;
                    }
            }
            List<XmlNode> selectedStaves = StavesForPart(score, selectedPart);
            Dictionary<string, List<XmlNode>> staffMeasures = new Dictionary<string, List<XmlNode>>();
            int measureCount = 0;
            foreach (XmlNode staff in selectedStaves)
            {
                string id = Attribute(staff, "id");
                List<XmlNode> measures = new List<XmlNode>(Children(staff, "Measure"));
                staffMeasures[id] = measures;
                measureCount = Math.Max(measureCount, measures.Count);
            }
            if (measureCount > MaxMeasures)
            {
                error = Loc.T("The selected part exceeds the 5,000-bar import limit.");
                return false;
            }

            BeatChart result = new BeatChart();
            result.TimingIsInferred = false;
            result.Title = FindTitle(score, fileTitle);
            result.SelectedPartName = selectedPart.Name;
            result.SelectedPartIndex = readableParts.IndexOf(selectedPart);
            result.SourceInstrumentName = selectedPart.IsVocal ? "Voice" : selectedPart.InstrumentName;
            result.SourceStaffClefs.AddRange(selectedPart.Clefs);
            foreach (PartInfo part in readableParts)
                result.AvailablePartNames.Add(PartChoiceName(part));
            if (selectedPart.TrackName.Length > 0 &&
                !String.Equals(selectedPart.TrackName, selectedPart.Name,
                               StringComparison.OrdinalIgnoreCase))
                result.ImportNotice = "MuseScore part label: " + selectedPart.Name +
                    "; source track name: " + selectedPart.TrackName +
                    "; instrument identifier: " + selectedPart.InstrumentId +
                    ". Playback instrument should be checked against the written part.";
            if (selectedPart.HasChromaticTransposition &&
                selectedPart.ChromaticTransposition != 0)
                result.ImportNotice += (result.ImportNotice.Length > 0 ? " " : String.Empty) +
                    "Source instrument sounds " +
                    Math.Abs(selectedPart.ChromaticTransposition).ToString(CultureInfo.InvariantCulture) +
                    " semitones " + (selectedPart.ChromaticTransposition > 0 ?
                    "above" : "below") +
                    " written pitch. Written note spelling uses supplied tonal pitch class where available.";
            if (selectedPart.Tuning.Length >= 1 && selectedPart.Tuning.Length <= 6)
            {
                result.SourceStringCount = selectedPart.Tuning.Length;
                result.OpenMidiNotes = new int[] { -1, -1, -1, -1, -1, -1 };
                Array.Copy(selectedPart.Tuning, result.OpenMidiNotes, selectedPart.Tuning.Length);
            }
            result.TuningProvenanceRecorded = true;
            result.TuningIsSupplied = selectedPart.Tuning.Length >= 1 && selectedPart.Tuning.Length <= 6;
            StringBuilder summary = new StringBuilder();
            summary.AppendLine(result.Title);
            if (!String.IsNullOrWhiteSpace(selectedPart.Name))
                summary.AppendLine("Reading the score part named " + selectedPart.Name + ".");
            if (result.ImportNotice.Length > 0) summary.AppendLine(result.ImportNotice);
            summary.AppendLine("Selected part contains " + selectedStaves.Count +
                               (selectedStaves.Count == 1 ? " staff." : " staves."));
            summary.AppendLine("Imported from a MuseScore score. Reading positions mark written musical events.");
            summary.AppendLine("Chord names are reported only when the score contains chord symbols. Repeats are not expanded.");
            summary.AppendLine(selectedPart.IsVocal ?
                "Imported lyrics are included in the accessible reading and saved text." :
                "Text attached beneath notes is included in the accessible reading and saved text.");

            string currentChord = String.Empty;
            List<string> beatLabels = new List<string>();
            string section = String.Empty;
            int numerator = 4;
            int denominator = 4;
            int measureStartTick = 0;
            string previousSpokenMeter = "";
            string currentWrittenKey = String.Empty;
            HashSet<string> pedalDown = new HashSet<string>();
            bool pedalKnown = false;
            Dictionary<string, string> activeHairpins = new Dictionary<string, string>();
            Dictionary<string, string> activeDynamics = new Dictionary<string, string>();
            HashSet<string> activeTrills = new HashSet<string>();
            int bar = 0;
            for (int barIndex = 0; barIndex < measureCount; barIndex++)
            {
                bar = barIndex + 1;
                int firstPlaybackStep = result.Beats.Count;
                List<XmlNode> barStaves = new List<XmlNode>();
                List<string> barStaffIds = new List<string>();
                foreach (XmlNode staff in selectedStaves)
                {
                    List<XmlNode> measures = staffMeasures[Attribute(staff, "id")];
                    if (barIndex < measures.Count)
                    {
                        barStaves.Add(measures[barIndex]);
                        barStaffIds.Add(Attribute(staff, "id"));
                    }
                }
                int previousNumerator = numerator;
                int previousDenominator = denominator;
                foreach (XmlNode measure in barStaves)
                    foreach (XmlNode voice in EventContainers(measure))
                        foreach (XmlNode item in ElementChildren(voice))
                            if (item.Name == "TimeSig")
                            {
                                numerator = Number(Text(Child(item, "sigN")), numerator);
                                denominator = Number(Text(Child(item, "sigD")), denominator);
                                break;
                            }
                if (numerator < 1 || numerator > 64) numerator = 4;
                if (denominator < 1 || denominator > 64) denominator = 4;
                int writtenBeatTicks = Math.Max(1, division * 4 / denominator);
                int nominalMeasureTicks = Math.Max(1, numerator * writtenBeatTicks);
                int measureTicks = nominalMeasureTicks;
                string writtenMeasureLength = String.Empty;
                foreach (XmlNode measure in barStaves)
                {
                    string length = Attribute(measure, "len");
                    if (length.Length == 0) continue;
                    int specifiedTicks = FractionTicks(length, division);
                    if (specifiedTicks <= 0 ||
                        (writtenMeasureLength.Length > 0 && measureTicks != specifiedTicks))
                    {
                        error = String.Format(Loc.T("Conflicting or unsupported written measure length at bar {0}."), bar.ToString(CultureInfo.InvariantCulture));
                        return false;
                    }
                    writtenMeasureLength = length;
                    measureTicks = specifiedTicks;
                }
                SortedDictionary<int, Position> positions = new SortedDictionary<int, Position>();
                for (int staffIndex = 0; staffIndex < barStaves.Count; staffIndex++)
                {
                    string staffId = barStaffIds[staffIndex];
                    int voiceIndex = 0;
                    foreach (XmlNode voice in EventContainers(barStaves[staffIndex]))
                    {
                        string voiceId = (++voiceIndex).ToString(CultureInfo.InvariantCulture);
                        int cursor = 0;
                        foreach (XmlNode item in ElementChildren(voice))
                        {
                            if (item.Name == "tick")
                            {
                                int tick = Number(Text(item), cursor);
                                int relative = tick >= measureStartTick ? tick - measureStartTick : tick;
                                if (relative >= 0 && relative <= measureTicks * 2) cursor = relative;
                            }
                            else if (item.Name == "Harmony")
                            {
                                string chordName = ReadHarmony(item);
                                if (chordName.Length > 0)
                                {
                                    Position chordPosition = At(positions, cursor);
                                    chordPosition.Chord = chordName;
                                    chordPosition.Section = section;
                                }
                            }
                            else if (item.Name == "Tempo")
                            {
                                double quartersPerSecond;
                                if (Double.TryParse(Text(Child(item, "tempo")),
                                                    NumberStyles.Float,
                                                    CultureInfo.InvariantCulture,
                                                    out quartersPerSecond) &&
                                    quartersPerSecond >= 0.1 && quartersPerSecond <= 20)
                                {
                                    Position tempoPosition = At(positions, cursor);
                                    tempoPosition.TempoBpm = quartersPerSecond * 60;
                                    tempoPosition.Section = section;
                                }
                            }
                            else if (item.Name == "RehearsalMark" ||
                                     item.Name == "SystemText")
                            {
                                string label = Short(Text(Child(item, "text")), 60);
                                if (label.Length > 0)
                                {
                                    section = label;
                                    Position sectionPosition = At(positions, cursor);
                                    sectionPosition.Section = section;
                                    sectionPosition.SectionCue = label;
                                }
                            }
                            else if (item.Name == "KeySig")
                            {
                                // MuseScore stores concertKey and, for
                                // transposing parts, the printed actualKey.
                                string writtenKey = Text(Child(item, "actualKey"));
                                if (writtenKey.Length == 0)
                                    writtenKey = Text(Child(item, "concertKey"));
                                int fifths = Number(writtenKey, 100);
                                if (fifths >= -7 && fifths <= 7)
                                {
                                    string signature = KeySignature(fifths);
                                    if (result.OpeningKeySignature.Length == 0)
                                        result.OpeningKeySignature = signature;
                                    Position keyPosition = At(positions, cursor);
                                    keyPosition.KeySignatureChange = signature;
                                    AddCue(keyPosition, "Written key signature: " + signature);
                                }
                            }
                            else if (item.Name == "Clef")
                            {
                                string clef = Short(Text(Child(item, "concertClefType")), 24);
                                if (clef.Length == 0) clef = Short(Text(Child(item, "subtype")), 24);
                                if (clef.Length > 0)
                                {
                                    SourceStaffClef decoded = DecodeClef(clef, staffId, bar,
                                        (double)(measureStartTick + cursor) / division);
                                    Position clefPosition = At(positions, cursor);
                                    AddCue(clefPosition, "Staff " + staffId + " clef: " +
                                        decoded.Sign + (decoded.Line.Length == 0 ? String.Empty :
                                        ", line " + decoded.Line));
                                    bool recorded = false;
                                    foreach (SourceStaffClef prior in result.SourceStaffClefs)
                                        if (prior.Staff == decoded.Staff && prior.Measure == decoded.Measure &&
                                            prior.Sign == decoded.Sign && prior.Line == decoded.Line)
                                            recorded = true;
                                    if (!recorded) result.SourceStaffClefs.Add(decoded);
                                }
                            }
                            else if (item.Name == "Dynamic")
                            {
                                string dynamicMark = Short(Text(Child(item, "subtype")), 30);
                                if (dynamicMark.Length > 0)
                                    At(positions, cursor).DynamicEvents.Add(new DynamicEvent {
                                        Staff = staffId, Mark = dynamicMark });
                            }
                            else if (item.Name == "Spanner" &&
                                     Attribute(item, "type") == "HairPin")
                            {
                                XmlNode hairpin = Child(item, "HairPin");
                                if (hairpin != null)
                                {
                                    string kind = HairpinName(Text(Child(hairpin, "subtype")));
                                    At(positions, cursor).HairpinEvents.Add(new HairpinEvent {
                                        Staff = staffId, Begins = true, Name = kind });
                                }
                                else if (Child(item, "prev") != null)
                                    At(positions, cursor).HairpinEvents.Add(new HairpinEvent {
                                        Staff = staffId, Begins = false });
                            }
                            else if (item.Name == "Spanner" &&
                                     Attribute(item, "type") == "Pedal")
                            {
                                Position pedalPosition = At(positions, cursor);
                                if (Child(item, "Pedal") != null)
                                {
                                    pedalPosition.PedalEvents.Add(new PedalEvent {
                                        Staff = staffId, Down = true });
                                    AddCue(pedalPosition, "Staff " + staffId + ": pedal down");
                                }
                                else if (Child(item, "prev") != null)
                                {
                                    pedalPosition.PedalEvents.Add(new PedalEvent {
                                        Staff = staffId, Down = false });
                                    AddCue(pedalPosition, "Staff " + staffId + ": pedal release");
                                }
                            }
                            else if (item.Name == "Spanner" &&
                                     Attribute(item, "type") == "Trill")
                            {
                                if (Child(item, "Trill") != null)
                                    At(positions, cursor).TrillEvents.Add(new TrillEvent {
                                        Staff = staffId, Begins = true });
                                else if (Child(item, "prev") != null)
                                    At(positions, cursor).TrillEvents.Add(new TrillEvent {
                                        Staff = staffId, Begins = false });
                            }
                            else if (item.Name == "Chord" || item.Name == "Rest")
                            {
                                Position position = At(positions, cursor);
                                position.Section = section;
                                int duration = DurationTicks(item, division, measureTicks);
                                if (item.Name == "Chord" && IsGraceChord(item))
                                {
                                    duration = 0;
                                    AddCue(position, "Written grace note; its performed timing is not supplied");
                                }
                                if (duration > position.Duration) position.Duration = duration;
                                if (item.Name == "Rest")
                                {
                                    position.IsRest = true;
                                    position.PlaybackRests.Add(new ScoreRest {
                                        Duration = (double)duration / division,
                                        SourceStaff = staffId, SourceVoice = voiceId });
                                }
                                else ReadNotes(item, position, (double)duration / division,
                                               staffId, voiceId, selectedPart);
                                cursor += duration;
                            }
                        }
                    }
                }
                // A measure with no Chord or Rest does not contain a written
                // rest. Preserve a changed meter as a single meaningful cue.
                if (writtenMeasureLength.Length > 0 &&
                    measureTicks != nominalMeasureTicks)
                    AddCue(At(positions, 0),
                        (bar == 1 && measureTicks < nominalMeasureTicks ?
                         "Pickup measure" : "Irregular measure") +
                        "; encoded length " + writtenMeasureLength);
                bool startRepeat = false;
                int endRepeatCount = 0;
                foreach (XmlNode measure in barStaves)
                {
                    if (Child(measure, "startRepeat") != null) startRepeat = true;
                    XmlNode endRepeat = Child(measure, "endRepeat");
                    if (endRepeat != null)
                        endRepeatCount = Math.Max(endRepeatCount,
                            Number(Text(endRepeat), 2));
                }
                if (startRepeat)
                    AddCue(At(positions, 0), "Written repeat starts");
                if (endRepeatCount > 0)
                {
                    int lastTick = 0;
                    foreach (int tick in positions.Keys) lastTick = tick;
                    AddCue(At(positions, lastTick), "Written repeat ends; " +
                        endRepeatCount.ToString(CultureInfo.InvariantCulture) +
                        " total plays marked");
                }
                if (positions.Count == 0 &&
                    (bar == 1 || numerator != previousNumerator ||
                     denominator != previousDenominator))
                    At(positions, 0).Section = section;
                if (bar == 1 || numerator != previousNumerator ||
                    denominator != previousDenominator)
                {
                    foreach (KeyValuePair<int, Position> first in positions)
                    {
                        first.Value.Meter = numerator + "/" + denominator;
                        break;
                    }
                }
                foreach (KeyValuePair<int, Position> pair in positions)
                {
                    Position position = pair.Value;
                    if (!HasWrittenEvent(position)) continue;
                    if (result.Beats.Count >= MaxSteps)
                    {
                        error = Loc.T("The selected staff exceeds the 10,000-position beat-list limit.");
                        return false;
                    }
                    BeatStep step = new BeatStep();
                    step.WrittenMeterNumerator = numerator;
                    step.WrittenMeterDenominator = denominator;
                    step.PlaybackQuarter = (double)(measureStartTick + position.Tick) / division;
                    step.PlaybackNotes.AddRange(position.PlaybackNotes);
                    step.PlaybackRests.AddRange(position.PlaybackRests);
                    foreach (PlaybackNote note in step.PlaybackNotes)
                    {
                        int octaveShift = ClefOctaveShift(result.SourceStaffClefs,
                            note.SourceStaff, step.PlaybackQuarter);
                        int written = note.Midi - selectedPart.ChromaticTransposition - octaveShift;
                        if (written >= 0 && written <= 127)
                        {
                            note.WrittenMidi = written;
                            int tpc;
                            note.WrittenPitchName = position.WrittenTpcs.TryGetValue(note, out tpc)
                                ? SpelledPitch(written, tpc) : NoteName(written);
                        }
                    }
                    if (position.KeySignatureChange.Length > 0)
                        currentWrittenKey = position.KeySignatureChange;
                    step.CurrentWrittenKeySignature = currentWrittenKey;
                    List<string> notationChanges = new List<string>(position.NotationCues);
                    foreach (DynamicEvent dynamicEvent in position.DynamicEvents)
                    {
                        activeDynamics[dynamicEvent.Staff] = dynamicEvent.Mark;
                        notationChanges.Add("Staff " + dynamicEvent.Staff +
                            " dynamic: " + dynamicEvent.Mark);
                    }
                    foreach (HairpinEvent hairpinEvent in position.HairpinEvents)
                    {
                        if (hairpinEvent.Begins)
                        {
                            activeHairpins[hairpinEvent.Staff] = hairpinEvent.Name;
                            notationChanges.Add("Staff " + hairpinEvent.Staff +
                                ": " + hairpinEvent.Name + " begins");
                        }
                        else
                        {
                            string previous;
                            if (!activeHairpins.TryGetValue(hairpinEvent.Staff, out previous))
                                previous = "dynamic hairpin or line";
                            notationChanges.Add("Staff " + hairpinEvent.Staff +
                                ": " + previous + " ends");
                            activeHairpins.Remove(hairpinEvent.Staff);
                        }
                    }
                    foreach (TrillEvent trillEvent in position.TrillEvents)
                    {
                        if (trillEvent.Begins)
                        {
                            activeTrills.Add(trillEvent.Staff);
                            notationChanges.Add("Staff " + trillEvent.Staff +
                                ": trill begins; ornament notes are not synthesized");
                        }
                        else
                        {
                            activeTrills.Remove(trillEvent.Staff);
                            notationChanges.Add("Staff " + trillEvent.Staff +
                                ": trill ends");
                        }
                    }
                    List<string> fullNotation = new List<string>(notationChanges);
                    List<string> dynamicStaves = new List<string>(activeDynamics.Keys);
                    dynamicStaves.Sort(StringComparer.Ordinal);
                    foreach (string staff in dynamicStaves)
                        if (!position.DynamicEvents.Exists(d => d.Staff == staff))
                            fullNotation.Add("Continuing dynamic on staff " + staff +
                                ": " + activeDynamics[staff]);
                    List<string> hairpinStaves = new List<string>(activeHairpins.Keys);
                    hairpinStaves.Sort(StringComparer.Ordinal);
                    foreach (string staff in hairpinStaves)
                        if (!position.HairpinEvents.Exists(h => h.Staff == staff && h.Begins))
                            fullNotation.Add("Continuing " + activeHairpins[staff] +
                                " on staff " + staff);
                    List<string> trillStaves = new List<string>(activeTrills);
                    trillStaves.Sort(StringComparer.Ordinal);
                    foreach (string staff in trillStaves)
                        if (!position.TrillEvents.Exists(t => t.Staff == staff && t.Begins))
                            fullNotation.Add("Continuing trill on staff " + staff);
                    step.NotationContext = String.Join("; ", fullNotation.ToArray());
                    List<string> pedalChanges = new List<string>();
                    foreach (PedalEvent pedalEvent in position.PedalEvents)
                    {
                        pedalKnown = true;
                        result.PlaybackPedals.Add(new PlaybackPedalEvent {
                            Quarter = step.PlaybackQuarter,
                            SourceStaff = pedalEvent.Staff,
                            Number = "1",
                            Type = pedalEvent.Down ? "start" : "stop" });
                        if (pedalEvent.Down)
                        {
                            pedalDown.Add(pedalEvent.Staff);
                            pedalChanges.Add("Staff " + pedalEvent.Staff + " pedal down");
                        }
                        else
                        {
                            pedalDown.Remove(pedalEvent.Staff);
                            pedalChanges.Add("Staff " + pedalEvent.Staff + " pedal release");
                        }
                    }
                    step.PedalChange = String.Join("; ", pedalChanges.ToArray());
                    if (pedalKnown)
                    {
                        List<string> pedalStaves = new List<string>(pedalDown);
                        pedalStaves.Sort(StringComparer.Ordinal);
                        step.PedalState = pedalStaves.Count == 0 ? "pedal released" :
                            "Pedal continuing on staff " +
                            String.Join(", ", pedalStaves.ToArray());
                    }
                    if (position.TempoBpm > 0) result.PlaybackTempos.Add(new PlaybackTempo { Quarter=step.PlaybackQuarter, Bpm=position.TempoBpm });
                    step.Bar = bar;
                    double beatNumber = 1.0 + (double)position.Tick / writtenBeatTicks;
                    step.Beat = Math.Max(1, (int)Math.Floor(beatNumber + 0.00001));
                    step.Section = position.Section;
                    step.IsChange = position.Chord.Length > 0 &&
                        !String.Equals(currentChord, position.Chord,
                                       StringComparison.OrdinalIgnoreCase);
                    if (position.Chord.Length > 0) currentChord = position.Chord;
                    step.ChordName = currentChord;
                    step.LyricCue = position.Lyric;
                    step.LyricIsVocal = selectedPart.IsVocal;
                    if (position.Lyrics.Count > 0)
                        step.LyricText = String.Join(Environment.NewLine, position.Lyrics.ToArray());
                    step.LyricSyllables.AddRange(position.LyricSyllables);
                    step.Frets = (int[])position.Frets.Clone();
                    List<string> events = new List<string>();
                    if (position.Chord.Length > 0)
                        events.Add((step.IsChange ? "Change to " : "Printed chord ") + currentChord);
                    if (position.HasSound)
                        events.Add(DescribeSound(position).TrimEnd('.'));
                    else if (position.IsRest)
                        events.Add("Rest");
                    if (position.Duration > 0 && (position.HasSound || position.IsRest))
                    {
                        double writtenBeats = (double)position.Duration / writtenBeatTicks;
                        events.Add("Duration " + writtenBeats.ToString("0.##", CultureInfo.InvariantCulture) +
                            (Math.Abs(writtenBeats - 1) < 0.001 ? " beat" : " beats"));
                    }
                    if (position.TempoBpm > 0)
                        events.Add("Tempo " + position.TempoBpm.ToString("0.#", CultureInfo.InvariantCulture) + " beats per minute");
                    if (position.SectionCue.Length > 0)
                        events.Add("Section " + position.SectionCue + " begins");
                    events.AddRange(notationChanges);
                    if (position.Lyric.Length > 0 && !position.HasSound)
                        events.Add(selectedPart.IsVocal ? "Printed lyric cue" :
                            "Text attached beneath notation");
                    if (position.Meter.Length > 0 && position.Meter != previousSpokenMeter)
                    {
                        events.Add("Time signature: " + position.Meter);
                        previousSpokenMeter = position.Meter;
                    }
                    step.SpokenText = "Bar " + bar + ", beat " +
                        beatNumber.ToString("0.##", CultureInfo.InvariantCulture) +
                        ": " + String.Join(". ", events.ToArray()) + ".";
                    step.Detail = step.SpokenText;
                    foreach (string grace in position.NotationCues)
                        if (grace.StartsWith("Written grace note ", StringComparison.Ordinal))
                            summary.Append("At bar ").Append(bar).Append(", beat ")
                                .Append(beatNumber.ToString("0.##", CultureInfo.InvariantCulture))
                                .Append(": ").AppendLine(grace);
                    foreach (string words in position.Lyrics)
                        summary.Append(selectedPart.IsVocal ?
                            "Printed lyrics at bar " : "Text attached beneath notes at bar ")
                            .Append(bar).Append(", beat ")
                            .Append(beatNumber.ToString("0.##", CultureInfo.InvariantCulture))
                            .Append(": ").AppendLine(words);
                    result.Beats.Add(step);
                    beatLabels.Add("beat " + beatNumber.ToString("0.##", CultureInfo.InvariantCulture));
                }
                result.PlaybackMeasures.Add(new PlaybackMeasure {
                    FirstStep = firstPlaybackStep, AfterStep = result.Beats.Count,
                    StartQuarter = (double)measureStartTick / division,
                    EndQuarter = (double)(measureStartTick + measureTicks) / division
                });
                measureStartTick += measureTicks;
                result.PlaybackEndQuarter = (double)measureStartTick / division;
            }
            if (result.Beats.Count == 0)
            {
                error = Loc.T("The selected MuseScore staff contains no readable beats.");
                return false;
            }
            for (int index = 1; index < result.Beats.Count; index++)
            {
                BeatStep coming = result.Beats[index];
                if (!coming.IsChange || coming.ChordName.Length == 0) continue;
                BeatStep before = result.Beats[index - 1];
                string headsUp = " Next change: " + coming.ChordName + " at bar " +
                    coming.Bar + ", " + beatLabels[index] + ".";
                before.SpokenText += headsUp;
                before.Detail += headsUp;
            }
            string nextChord = String.Empty;
            for (int index = result.Beats.Count - 1; index >= 0; index--)
            {
                result.Beats[index].NextChordName = nextChord;
                if (result.Beats[index].IsChange)
                    nextChord = result.Beats[index].ChordName;
            }
            result.SourceText = summary.ToString();
            LyricWordContextBuilder.Apply(result);
            chart = result;
            error = String.Format(Loc.T("Loaded {0} written positions from {1} bars of a MuseScore score."), result.Beats.Count, bar);
            return true;
        }

        private static List<PartInfo> ReadParts(XmlNode score)
        {
            List<PartInfo> parts = new List<PartInfo>();
            int sequentialStaffNumber = 0;
            foreach (XmlNode part in Children(score, "Part"))
            {
                PartInfo info = new PartInfo();
                XmlNode instrument = Child(part, "Instrument");
                info.TrackName = Short(Text(Child(part, "trackName")), 80);
                string longName = Short(Text(Child(instrument, "longName")), 80);
                info.InstrumentId = Short(Text(Child(instrument, "instrumentId")), 120);
                string chromatic = Text(Child(instrument, "transposeChromatic"));
                int transposition;
                if (Int32.TryParse(chromatic, NumberStyles.Integer,
                                   CultureInfo.InvariantCulture, out transposition) &&
                    transposition >= -36 && transposition <= 36)
                {
                    info.HasChromaticTransposition = true;
                    info.ChromaticTransposition = transposition;
                }
                info.Name = longName.Length > 0 ? longName :
                    info.TrackName.Length > 0 ? info.TrackName : info.Name;
                info.InstrumentName = info.Name;
                info.IsVocal = IsVocalPart(info.Name, info.InstrumentId);
                if (longName.Length == 0 &&
                    info.InstrumentId.StartsWith("voice.", StringComparison.OrdinalIgnoreCase))
                    info.InstrumentName += " voice";
                info.IsGuitar = info.Name.IndexOf("guitar", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    info.InstrumentId.IndexOf("guitar", StringComparison.OrdinalIgnoreCase) >= 0;
                foreach (XmlNode drum in Children(instrument, "Drum"))
                {
                    int drumKey = Number(Attribute(drum, "pitch"), -1);
                    string drumName = Short(Text(Child(drum, "name")), 80);
                    if (drumKey >= 0 && drumKey <= 127 && drumName.Length > 0)
                        info.DrumNames[drumKey] = drumName;
                }
                XmlNode strings = Child(instrument, "StringData");
                List<int> lowToHigh = new List<int>();
                foreach (XmlNode stringNode in Children(strings, "string"))
                {
                    int midi = Number(Text(stringNode), -1);
                    if (midi >= 0 && midi <= 127) lowToHigh.Add(midi);
                }
                if (lowToHigh.Count >= 1 && lowToHigh.Count <= 6)
                {
                    info.Tuning = new int[lowToHigh.Count];
                    for (int i = 0; i < lowToHigh.Count; i++) info.Tuning[i] = lowToHigh[lowToHigh.Count - 1 - i];
                }
                foreach (XmlNode staff in Children(part, "Staff"))
                {
                    XmlNode staffType = Child(staff, "StaffType");
                    if (String.Equals(Attribute(staffType, "group"), "percussion",
                                      StringComparison.OrdinalIgnoreCase))
                        info.IsUnpitchedPercussion = true;
                    sequentialStaffNumber++;
                    string id = Attribute(staff, "id");
                    if (id.Length == 0)
                        id = sequentialStaffNumber.ToString(CultureInfo.InvariantCulture);
                    info.StaffIds.Add(id);
                    string clef = Text(Child(staff, "defaultClef"));
                    if (clef.Length == 0) clef = Text(Child(instrument, "clef"));
                    if (clef.Length == 0) clef = "G";
                    info.Clefs.Add(DecodeClef(clef, id, 1, 0));
                }
                if (info.StaffIds.Count > 0) parts.Add(info);
            }
            return parts;
        }

        private static List<XmlNode> StavesForPart(XmlNode score, PartInfo part)
        {
            List<XmlNode> staves = new List<XmlNode>();
            foreach (XmlNode staff in Children(score, "Staff"))
                if (part.StaffIds.Contains(Attribute(staff, "id"))) staves.Add(staff);
            return staves;
        }

        private static string PartChoiceName(PartInfo part)
        {
            return part.Name + (part.StaffIds.Count > 1 ?
                " (" + part.StaffIds.Count + " staves)" : String.Empty);
        }

        private static bool IsVocalPart(string name, string instrumentId)
        {
            if (instrumentId.StartsWith("voice.", StringComparison.OrdinalIgnoreCase))
                return true;
            // Prefer the human-visible label when source metadata conflicts, as
            // in a Singstimme part encoded with a recorder instrument ID.
            string label = name.Trim().ToLowerInvariant();
            return label == "singstimme" || label == "voice" ||
                label == "vocal" || label == "vocals" || label == "choir" ||
                label == "chorus" || label == "soprano" ||
                label == "mezzo-soprano" || label == "alto" ||
                label == "tenor" || label == "baritone" ||
                label == "bass voice";
        }

        private static SourceStaffClef DecodeClef(string raw, string staff, int measure,
                                                  double quarter)
        {
            string sign = raw;
            string line = String.Empty;
            if (raw.Length >= 2 && (raw[0] == 'G' || raw[0] == 'F' || raw[0] == 'C') &&
                raw[1] >= '1' && raw[1] <= '5')
            {
                sign = raw.Substring(0, 1);
                line = raw.Substring(1, 1);
            }
            else if (raw.StartsWith("G", StringComparison.OrdinalIgnoreCase)) line = "2";
            else if (raw.StartsWith("F", StringComparison.OrdinalIgnoreCase)) line = "4";
            else if (raw.StartsWith("C", StringComparison.OrdinalIgnoreCase)) line = "3";
            return new SourceStaffClef {
                Staff = staff, Sign = sign, Line = line,
                Measure = measure, Quarter = quarter };
        }

        private static List<PartInfo> ReadableParts(XmlNode score, List<PartInfo> parts)
        {
            List<PartInfo> readable = new List<PartInfo>();
            foreach (PartInfo part in parts)
            {
                bool hasEvent = false;
                foreach (XmlNode staff in StavesForPart(score, part))
                    foreach (XmlNode measure in Children(staff, "Measure"))
                        foreach (XmlNode voice in EventContainers(measure))
                            foreach (XmlNode item in ElementChildren(voice))
                                if (item.Name == "Chord" || item.Name == "Rest" ||
                                    item.Name == "Harmony" || item.Name == "Tempo")
                                    hasEvent = true;
                if (hasEvent) readable.Add(part);
            }
            return readable;
        }

        private static string FindTitle(XmlNode score, string fallback)
        {
            // A named movement is often the piece the player actually opened;
            // the work title can be only an opus number (as in Schubert Op.3).
            string[] names = new string[] { "movementTitle", "title", "workTitle" };
            foreach (string name in names)
                foreach (XmlNode tag in Children(score, "metaTag"))
                    if (String.Equals(Attribute(tag, "name"), name,
                                      StringComparison.OrdinalIgnoreCase) &&
                        !String.IsNullOrWhiteSpace(Text(tag)) &&
                        !Text(tag).StartsWith("Untitled", StringComparison.OrdinalIgnoreCase))
                        return Short(Text(tag), 160);
            return Short(fallback, 160);
        }

        private static Position At(SortedDictionary<int, Position> positions, int tick)
        {
            tick = Math.Max(0, tick);
            Position position;
            if (!positions.TryGetValue(tick, out position))
            {
                position = new Position();
                position.Tick = tick;
                positions[tick] = position;
            }
            return position;
        }

        private static bool HasWrittenEvent(Position position)
        {
            return position.HasSound || position.IsRest ||
                position.Chord.Length > 0 || position.TempoBpm > 0 ||
                position.SectionCue.Length > 0 || position.Lyric.Length > 0 ||
                position.Meter.Length > 0 || position.NotationCues.Count > 0 ||
                position.DynamicEvents.Count > 0 || position.HairpinEvents.Count > 0 ||
                position.TrillEvents.Count > 0;
        }

        private static bool IsGraceChord(XmlNode chord)
        {
            foreach (XmlNode child in ElementChildren(chord))
                if (child.LocalName.StartsWith("grace", StringComparison.OrdinalIgnoreCase) ||
                    child.LocalName == "acciaccatura" || child.LocalName == "appoggiatura")
                    return true;
            return false;
        }

        private static void AddCue(Position position, string cue)
        {
            if (cue.Length > 0 && !position.NotationCues.Contains(cue))
                position.NotationCues.Add(cue);
        }

        private static string KeySignature(int fifths)
        {
            if (fifths == 0) return "no sharps or flats (mode not supplied)";
            return Math.Abs(fifths).ToString(CultureInfo.InvariantCulture) +
                (fifths > 0 ? " sharp" : " flat") +
                (Math.Abs(fifths) == 1 ? String.Empty : "s") +
                " (mode not supplied)";
        }

        private static int FractionTicks(string fraction, int division)
        {
            string[] pieces = fraction.Split('/');
            int numerator, denominator;
            if (pieces.Length != 2 ||
                !Int32.TryParse(pieces[0], NumberStyles.Integer,
                                CultureInfo.InvariantCulture, out numerator) ||
                !Int32.TryParse(pieces[1], NumberStyles.Integer,
                                CultureInfo.InvariantCulture, out denominator) ||
                numerator < 1 || numerator > 128 ||
                denominator < 1 || denominator > 128)
                return -1;
            double ticks = (double)division * 4 * numerator / denominator;
            return ticks < 1 || ticks > division * 128 ? -1 :
                Math.Max(1, (int)Math.Round(ticks));
        }

        private static string HairpinName(string subtype)
        {
            // MuseScore's HairpinType enum is 0 crescendo wedge, 1 diminuendo
            // wedge, 2 crescendo line, 3 diminuendo line.
            switch (subtype)
            {
                case "0": return "crescendo hairpin";
                case "1": return "diminuendo hairpin";
                case "2": return "crescendo line";
                case "3": return "diminuendo line";
                default: return "dynamic hairpin or line (source type " +
                                Short(subtype, 20) + ")";
            }
        }

        private static string ReadHarmony(XmlNode harmony)
        {
            string explicitText = Short(Text(Child(harmony, "text")), 40);
            if (explicitText.Length > 0) return explicitText;
            XmlNode harmonicData = Child(harmony, "harmonyInfo") ?? harmony;
            int root = Number(Text(Child(harmonicData, "root")), Int32.MinValue);
            string rootName = TpcName(root);
            if (rootName.Length == 0) return String.Empty;
            string suffix = Short(Text(Child(harmonicData, "name")), 20);
            string bass = TpcName(Number(Text(Child(harmonicData, "base")), Int32.MinValue));
            return rootName + suffix + (bass.Length > 0 ? "/" + bass : String.Empty);
        }

        private static string TpcName(int tpc)
        {
            // MuseScore's tonal pitch class: C=14, G=15, D=16, etc.
            string[] names = new string[] {
                "Fb", "Cb", "Gb", "Db", "Ab", "Eb", "Bb", "F", "C", "G", "D",
                "A", "E", "B", "F#", "C#", "G#", "D#", "A#", "E#", "B#"
            };
            int index = tpc - 6;
            return index >= 0 && index < names.Length ? names[index] : String.Empty;
        }

        private static int ClefOctaveShift(List<SourceStaffClef> clefs,
                                           string staff, double quarter)
        {
            SourceStaffClef latest = null;
            foreach (SourceStaffClef clef in clefs)
                if (clef.Staff == staff && clef.Quarter >= 0 &&
                    clef.Quarter <= quarter + 0.000001 &&
                    (latest == null || clef.Quarter >= latest.Quarter))
                    latest = clef;
            if (latest == null || String.IsNullOrWhiteSpace(latest.Sign)) return 0;
            string sign = latest.Sign.ToLowerInvariant();
            if (sign.Contains("8va")) return 12;
            if (sign.Contains("8vb") || sign.Contains("8ba")) return -12;
            return 0;
        }

        private static string SpelledPitch(int writtenMidi, int tpc)
        {
            string spelling = TpcName(tpc);
            if (spelling.Length == 0) return NoteName(writtenMidi);
            int baseSemitone;
            switch (spelling[0])
            {
                case 'C': baseSemitone = 0; break;
                case 'D': baseSemitone = 2; break;
                case 'E': baseSemitone = 4; break;
                case 'F': baseSemitone = 5; break;
                case 'G': baseSemitone = 7; break;
                case 'A': baseSemitone = 9; break;
                case 'B': baseSemitone = 11; break;
                default: return NoteName(writtenMidi);
            }
            int alteration = spelling.IndexOf('#') >= 0 ? 1 :
                             spelling.IndexOf('b') >= 0 ? -1 : 0;
            int octaves = writtenMidi - baseSemitone - alteration;
            if (octaves % 12 != 0) return NoteName(writtenMidi);
            return spelling + (octaves / 12 - 1).ToString(CultureInfo.InvariantCulture);
        }

        private static void ReadNotes(XmlNode chord, Position position, double duration,
                                      string sourceStaff, string sourceVoice,
                                      PartInfo part)
        {
            position.HasSound = true;
            foreach (XmlNode articulation in Children(chord, "Articulation"))
            {
                string subtype = Text(Child(articulation, "subtype"));
                string meaning = ArticulationName(subtype);
                if (meaning.Length > 0)
                    AddCue(position, "Staff " + sourceStaff + ": " + meaning);
            }
            foreach (XmlNode spanner in Children(chord, "Spanner"))
                if (Attribute(spanner, "type") == "Slur")
                {
                    if (Child(spanner, "Slur") != null)
                        AddCue(position, "Staff " + sourceStaff + ": slur begins");
                    if (Child(spanner, "prev") != null)
                        AddCue(position, "Staff " + sourceStaff + ": slur ends");
                }
            foreach (XmlNode note in Children(chord, "Note"))
            {
                int pitch = Number(Text(Child(note, "pitch")), -1);
                if (duration > 0 && !part.IsUnpitchedPercussion && pitch >= 0 && pitch <= 127 &&
                    !position.Pitches.Contains(pitch))
                    position.Pitches.Add(pitch);
                int stringNumber = part.IsGuitar || part.Tuning.Length >= 1 && part.Tuning.Length <= 6
                    ? Number(Text(Child(note, "string")), -1) : -1;
                int fret = Number(Text(Child(note, "fret")), -1);
                if (pitch >= 0 && pitch <= 127)
                {
                    string drumName = String.Empty;
                    if (part.IsUnpitchedPercussion)
                    {
                        if (!part.DrumNames.TryGetValue(pitch, out drumName))
                            drumName = "unnamed percussion sound, MIDI key " +
                                pitch.ToString(CultureInfo.InvariantCulture);
                        if (!position.PercussionNames.Contains(drumName))
                            position.PercussionNames.Add(drumName);
                    }
                    PlaybackNote played = new PlaybackNote {
                        Midi = pitch, StringIndex = stringNumber,
                        Duration = Math.Max(.01, duration),
                        SourceStaff = sourceStaff, SourceVoice = sourceVoice,
                        SourceInstrumentName = part.InstrumentName,
                        IsPercussion = part.IsUnpitchedPercussion,
                        UnpitchedName = drumName };
                    foreach (XmlNode spanner in Children(note, "Spanner"))
                        if (Attribute(spanner, "type") == "Tie")
                        {
                            if (Child(spanner, "Tie") != null) played.TieStart = true;
                            if (Child(spanner, "prev") != null) played.Tie = true;
                        }
                    if (duration > 0) position.PlaybackNotes.Add(played);
                    int tpc = Number(Text(Child(note, "tpc2")), Int32.MinValue);
                    if (tpc == Int32.MinValue)
                        tpc = Number(Text(Child(note, "tpc")), Int32.MinValue);
                    if (tpc != Int32.MinValue)
                        position.WrittenTpcs[played] = tpc;
                    string writtenNote = (duration > 0 ? "" : "Written grace note " + (++position.GraceNoteCount) + ", ") + "Staff " + sourceStaff +
                        ", voice " + sourceVoice + ": " +
                        (part.IsUnpitchedPercussion ? drumName : NoteName(pitch)) +
                        (duration <= 0 && stringNumber >= 0 && fret >= 0 ? ", string " + (stringNumber + 1) + ", fret " + fret : "");
                    position.WrittenNotes.Add(writtenNote);
                    if (duration <= 0) AddCue(position, writtenNote + "; performed timing not supplied");
                }
                if (duration > 0 && stringNumber >= 0 && stringNumber < 6 && fret >= 0 && fret <= 36 &&
                    position.Frets[stringNumber] < 0)
                    position.Frets[stringNumber] = fret;
                foreach (XmlNode lyric in Children(note, Loc.T("Lyrics")))
                {
                    AddLyric(position, lyric, part.IsVocal, sourceStaff, sourceVoice);
                }
            }
            foreach (XmlNode lyric in Children(chord, Loc.T("Lyrics")))
            {
                AddLyric(position, lyric, part.IsVocal, sourceStaff, sourceVoice);
            }
        }

        private static string ArticulationName(string subtype)
        {
            if (subtype.IndexOf("staccatissimo", StringComparison.OrdinalIgnoreCase) >= 0)
                return "staccatissimo";
            if (subtype.IndexOf("staccato", StringComparison.OrdinalIgnoreCase) >= 0)
                return "staccato";
            if (subtype.IndexOf("accent", StringComparison.OrdinalIgnoreCase) >= 0)
                return "accent";
            if (subtype.IndexOf("tenuto", StringComparison.OrdinalIgnoreCase) >= 0)
                return "tenuto";
            if (subtype.IndexOf("marcato", StringComparison.OrdinalIgnoreCase) >= 0)
                return "marcato";
            return subtype.Length == 0 ? String.Empty : "articulation " + Short(subtype, 40);
        }

        private static void AddLyric(Position position, XmlNode lyric, bool isVocal,
                                     string sourceStaff, string sourceVoice)
        {
            string words = Text(Child(lyric, "text"));
            if (words.Length == 0) return;
            if (position.Lyric.Length == 0) position.Lyric = words;
            int verse = Number(Text(Child(lyric, "no")), -1);
            position.LyricSyllables.Add(new LyricSyllable {
                Text = words, Syllabic = Text(Child(lyric, "syllabic")),
                Verse = verse >= 0 && verse < 99 ?
                    (verse + 1).ToString(CultureInfo.InvariantCulture) : String.Empty,
                Staff = sourceStaff, Voice = sourceVoice, IsVocal = isVocal });
            if (verse >= 0 && verse < 99 &&
                !words.StartsWith((verse + 1).ToString(CultureInfo.InvariantCulture) + ".",
                                  StringComparison.Ordinal))
                words = (isVocal ? "Verse " : "Text line ") +
                        (verse + 1).ToString(CultureInfo.InvariantCulture) +
                        ": " + words;
            if (!position.Lyrics.Contains(words)) position.Lyrics.Add(words);
        }

        private static string DescribeSound(Position position)
        {
            if (position.PercussionNames.Count > 0)
                return "Play " + String.Join(", ", position.PercussionNames.ToArray()) + ".";
            string[] strings = new string[] { "high e", "B", "G", "D", "A", "low E" };
            StringBuilder description = new StringBuilder();
            for (int i = 0; i < 6; i++)
            {
                if (position.Frets[i] < 0) continue;
                if (description.Length > 0) description.Append(", ");
                description.Append(strings[i]).Append(' ');
                description.Append(position.Frets[i] == 0 ? "open" :
                                   "fret " + position.Frets[i]);
            }
            if (description.Length > 0) return "Play " + description + ".";
            if (position.PlaybackNotes.Count > 0)
            {
                description.Append("Play notes ");
                List<string> writtenNames = new List<string>();
                foreach (PlaybackNote note in position.PlaybackNotes)
                {
                    string name = !String.IsNullOrWhiteSpace(note.WrittenPitchName) ?
                        note.WrittenPitchName : NoteName(note.Midi);
                    if (!writtenNames.Contains(name)) writtenNames.Add(name);
                }
                for (int i = 0; i < writtenNames.Count && i < 8; i++)
                {
                    if (i > 0) description.Append(", ");
                    description.Append(writtenNames[i]);
                }
                if (writtenNames.Count > 8) description.Append(", and more");
                description.Append('.');
                return description.ToString();
            }
            return "Play the written chord; notes are not encoded in this score.";
        }

        private static string NoteName(int midi)
        {
            string[] names = new string[] { "C", "C sharp", "D", "E flat", "E", "F",
                "F sharp", "G", "A flat", "A", "B flat", "B" };
            return names[midi % 12] + (midi / 12 - 1);
        }

        private static int DurationTicks(XmlNode item, int division, int measureTicks)
        {
            string type = Text(Child(item, "durationType")).ToLowerInvariant();
            double quarters;
            switch (type)
            {
                case "measure": return measureTicks;
                case "long": quarters = 16; break;
                case "breve": quarters = 8; break;
                case "whole": quarters = 4; break;
                case "half": quarters = 2; break;
                case "quarter": quarters = 1; break;
                case "eighth": quarters = 0.5; break;
                case "16th": quarters = 0.25; break;
                case "32nd": quarters = 0.125; break;
                case "64th": quarters = 0.0625; break;
                case "128th": quarters = 0.03125; break;
                default:
                    string fraction = Text(Child(item, "duration"));
                    string[] pieces = fraction.Split('/');
                    int upper, lower;
                    if (pieces.Length == 2 && Int32.TryParse(pieces[0], out upper) &&
                        Int32.TryParse(pieces[1], out lower) && lower > 0)
                        quarters = 4.0 * upper / lower;
                    else quarters = 1;
                    break;
            }
            int dots = Number(Text(Child(item, "dots")), 0);
            if (dots < 0) dots = 0;
            if (dots > 3) dots = 3;
            double multiplier = 1;
            double addition = 0.5;
            for (int i = 0; i < dots; i++)
            {
                multiplier += addition;
                addition /= 2;
            }
            return Math.Max(1, (int)Math.Round(division * quarters * multiplier));
        }

        private static XmlNode Child(XmlNode parent, string name)
        {
            if (parent == null) return null;
            foreach (XmlNode child in parent.ChildNodes)
                if (child.NodeType == XmlNodeType.Element && child.LocalName == name)
                    return child;
            return null;
        }

        private static IEnumerable<XmlNode> Children(XmlNode parent, string name)
        {
            if (parent == null) yield break;
            foreach (XmlNode child in parent.ChildNodes)
                if (child.NodeType == XmlNodeType.Element && child.LocalName == name)
                    yield return child;
        }

        private static IEnumerable<XmlNode> ElementChildren(XmlNode parent)
        {
            if (parent == null) yield break;
            foreach (XmlNode child in parent.ChildNodes)
                if (child.NodeType == XmlNodeType.Element) yield return child;
        }

        private static IEnumerable<XmlNode> EventContainers(XmlNode measure)
        {
            bool hasVoice = false;
            foreach (XmlNode voice in Children(measure, "voice"))
            {
                hasVoice = true;
                yield return voice;
            }
            // MuseScore 2 sometimes stores events directly in a Measure.
            if (!hasVoice) yield return measure;
        }

        private static string Attribute(XmlNode node, string name)
        {
            if (node == null || node.Attributes == null) return String.Empty;
            XmlAttribute value = node.Attributes[name];
            return value == null ? String.Empty : value.Value;
        }

        private static string Text(XmlNode node)
        {
            return node == null ? String.Empty : node.InnerText.Trim();
        }

        private static string Short(string value, int length)
        {
            if (String.IsNullOrWhiteSpace(value)) return String.Empty;
            value = value.Trim().Replace('\r', ' ').Replace('\n', ' ');
            while (value.Contains("  ")) value = value.Replace("  ", " ");
            return value.Length <= length ? value : value.Substring(0, length);
        }

        private static int Number(string value, int fallback)
        {
            int number;
            return Int32.TryParse(value, NumberStyles.Integer,
                                  CultureInfo.InvariantCulture, out number)
                ? number : fallback;
        }
    }
}
