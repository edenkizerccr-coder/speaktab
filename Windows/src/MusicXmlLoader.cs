using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Linq;

namespace AccessibleGuitarTabReader
{
    // Reads MusicXML scores, including compressed MXL. Only explicit harmony
    // symbols become chord names; pitches are never guessed to be chords.
    public static partial class MusicXmlLoader
    {
        private const long MaxFileBytes = 25L * 1024L * 1024L;
        private const long MaxXmlBytes = 32L * 1024L * 1024L;
        private const int MaxParts = 64;
        private const int MaxMeasures = 5000;
        private const int MaxScoreItems = 100000;
        private const int MaxDisplayedPositions = 10000;

        private sealed class Position
        {
            public List<PlaybackNote> PlaybackNotes = new List<PlaybackNote>();
            public List<ScoreRest> PlaybackRests = new List<ScoreRest>();
            public double TempoBpm;
            public decimal Quarter;
            public string NamedChord = String.Empty;
            public string LyricCue = String.Empty;
            public List<string> Lyrics = new List<string>();
            public List<LyricSyllable> LyricSyllables = new List<LyricSyllable>();
            public bool IsRest;
            public decimal RestDuration;
            public int[] Frets = new int[] { -1, -1, -1, -1, -1, -1 };
            public List<string> Notes = new List<string>();
            public List<string> Instructions = new List<string>();
            public List<PedalCommand> Pedals = new List<PedalCommand>();
            public List<WedgeCommand> Wedges = new List<WedgeCommand>();
            public List<OctaveCommand> OctaveShifts = new List<OctaveCommand>();
            public string KeyChange = String.Empty;
            public string DynamicChange = String.Empty;
            public string TranspositionChange = String.Empty;
            public List<CorrectionNote> CorrectionNotes;
        }

        private sealed class PedalCommand
        {
            public string Staff, Number, Type;
        }

        private sealed class WedgeCommand
        {
            public string Number, Type;
        }

        private sealed class OctaveCommand
        {
            public string Staff, Number, Type, Size;
        }

        private sealed class Measure
        {
            public int Number;
            public bool MeterSupplied;
            public int Numerator;
            public int Denominator;
            public int Divisions;
            public bool IsPickup;
            public string Section = String.Empty;
            public string RepeatMark = String.Empty;
            public bool RepeatStart, RepeatEnd;
            public int RepeatCount = 2;
            public PlaybackFormMark Form;
            public decimal? FormExitAt;
            public List<int> EndingPasses = new List<int>();
            public decimal LastQuarter;
            public decimal EndQuarter;
            public SortedDictionary<decimal, Position> Positions =
                new SortedDictionary<decimal, Position>();

            public Position At(decimal quarter)
            {
                if (quarter < 0m) quarter = 0m;
                Position position;
                if (!Positions.TryGetValue(quarter, out position))
                {
                    position = new Position();
                    position.Quarter = quarter;
                    Positions.Add(quarter, position);
                }
                return position;
            }
        }

        private sealed class Part
        {
            public readonly TupletGroupTracker Tuplets = new TupletGroupTracker();
            public bool CaptureCorrectionNotes;
            public string OpeningKeySignature = String.Empty;
            public List<SourceStaffClef> StaffClefs = new List<SourceStaffClef>();
            public string Id = String.Empty;
            public string Name = String.Empty;
            public string InstrumentName = String.Empty;
            public bool IsGuitar;
            public bool IsVocal;
            public bool HasTabClef;
            public int StringCount;
            public int Capo;
            public int Divisions = 1;
            public double ElapsedQuarter;
            public bool MeterSupplied;
            public int Numerator = 4;
            public int Denominator = 4;
            public int[] Tuning = new int[] { 64, 59, 55, 50, 45, 40 };
            public bool HasPrintedTuning;
            public int TuningStringCount = 6;
            public bool RecoveredSourceTiming;
            public bool HasUnmappedPercussion;
            public int UnpitchedNoteCount;
            public bool HasPossibleRightLeftText;
            public HashSet<string> PercussionTuplets = new HashSet<string>();
            public HashSet<string> PercussionMarkings = new HashSet<string>();
            public string GenericHitReadingName = String.Empty;
            public int SuppliedTuningMask;
            public HashSet<int> SuppliedTuningLines = new HashSet<int>();
            public string CurrentSection = String.Empty;
            public int HarmonyCount;
            public int FretCount;
            public int NoteCount;
            public int TranspositionSemitones;
            public Dictionary<string, int> StaffTranspositions = new Dictionary<string, int>();
            public string CurrentInstrumentId = String.Empty;
            public List<string> ScoreInstrumentIds = new List<string>();
            public Dictionary<string, string> InstrumentNames = new Dictionary<string, string>();
            public Dictionary<string, int> UnpitchedMidi = new Dictionary<string, int>();
            public Dictionary<string, int> MidiPrograms = new Dictionary<string, int>();
            public List<int> ActiveEndingPasses = new List<int>();
            public List<Measure> Measures = new List<Measure>();
        }

        public static bool TryImport(string path, out BeatChart chart,
                                     out string error)
        {
            return TryImport(path, -1, out chart, out error);
        }

        // The index is in readable score-part order. -1 retains the existing
        // automatic choice for callers that do not show a part chooser.
        public static bool TryImport(string path, int selectedPartIndex,
                                     out BeatChart chart, out string error)
        {
            chart = null;
            error = String.Empty;
            if (String.IsNullOrWhiteSpace(path))
            {
                error = Loc.T("Choose a MusicXML score file first.");
                return false;
            }
            try
            {
                FileInfo file = new FileInfo(path);
                if (!file.Exists)
                {
                    error = Loc.T("The selected MusicXML file was not found.");
                    return false;
                }
                if (file.Length == 0)
                {
                    error = Loc.T("The selected MusicXML file is empty.");
                    return false;
                }
                if (file.Length > MaxFileBytes)
                {
                    error = Loc.T("This score exceeds the 25 MB MusicXML import limit.");
                    return false;
                }

                XmlDocument document = Path.GetExtension(path).Equals(".mxl",
                    StringComparison.OrdinalIgnoreCase)
                    ? ReadCompressed(path) : ReadPlain(path);
                XmlElement root = document.DocumentElement;
                if (root == null || (root.LocalName != "score-partwise" &&
                                     root.LocalName != "score-timewise"))
                {
                    error = Loc.T("This XML file is not a MusicXML score. Open a MusicXML .xml, .musicxml, or .mxl file.");
                    return false;
                }

                List<Part> parts = ReadParts(root);
                if (parts.Count == 0)
                {
                    error = Loc.T("The MusicXML score has no readable instrument parts.");
                    return false;
                }
                List<Part> readable = parts.FindAll(p => p.Measures.Count > 0);
                if (selectedPartIndex >= readable.Count)
                {
                    error = Loc.T("The selected MusicXML part is no longer available.");
                    return false;
                }
                Part selected = selectedPartIndex < 0 ? SelectPart(parts)
                    : readable[selectedPartIndex];
                if (selected == null || selected.Measures.Count == 0)
                {
                    error = Loc.T("The MusicXML score has no readable measures.");
                    return false;
                }
                string title = Short(FirstNonEmpty(
                    Inner(Child(Child(root, "work"), "work-title")),
                    Inner(Child(root, "movement-title")),
                    Path.GetFileNameWithoutExtension(path)), 160);
                bool loaded = MakeChart(title, selected, readable.IndexOf(selected), out chart, out error);
                if (loaded)
                {
                    chart.AvailablePartNames.AddRange(readable.ConvertAll(p => p.Name));
                    PdfSourceNotes.ReadEmbedded(root,selected.Id,chart);
                    bool uniqueCapo = selected.Capo > 0 && readable.Count(p => p.Capo == selected.Capo) == 1;
                    string capoFret = selected.Capo.ToString(CultureInfo.InvariantCulture);
                    bool inferredCapo = false;
                    foreach (XmlNode field in root.SelectNodes("identification/miscellaneous/miscellaneous-field"))
                        if (Attribute(field, "name") == InAppRemediation.ReadingNoticeField)
                        {
                            string notice = Short(Inner(field), 20000);
                            chart.ImportNotice = String.IsNullOrWhiteSpace(chart.ImportNotice) ? notice : chart.ImportNotice + "\r\n" + notice;
                            if (uniqueCapo && Regex.IsMatch(notice,
                                @"\binferred\s+capo(?:\s+(?:at\s+)?fret)?\s+" + capoFret + @"\b",
                                RegexOptions.IgnoreCase))
                                inferredCapo = true;
                        }
                    if (inferredCapo)
                    {
                        string capoLine = "Capo at fret " + capoFret + ".";
                        chart.SourceText = chart.SourceText.Replace(capoLine + Environment.NewLine,
                            capoLine + " Inferred by the repair." + Environment.NewLine);
                    }
                }
                return loaded;
            }
            catch (InvalidDataException exception)
            {
                error = String.Format(Loc.T("The MusicXML score could not be read: {0}"), exception.Message);
                return false;
            }
            catch (XmlException exception)
            {
                error = String.Format(Loc.T("The MusicXML contains invalid XML near line {0}: {1}"), exception.LineNumber, exception.Message);
                return false;
            }
            catch (Exception exception)
            {
                error = String.Format(Loc.T("Could not open this MusicXML score: {0}"), exception.Message);
                return false;
            }
        }

        internal static BeatChart[] ReadCompositionForMidi(ComposerDocument score)
        {
            var document = new XmlDocument { XmlResolver = null };
            document.LoadXml(ComposerMusicXml.Export(score));
            var parts = ReadParts(document.DocumentElement).FindAll(p => p.Measures.Count > 0);
            return parts.Select((part, index) =>
            {
                BeatChart chart;
                string error;
                if (!MakeChart(score.Settings.Title, part, index, out chart, out error))
                    throw new InvalidOperationException(error);
                return chart;
            }).ToArray();
        }

        public static bool TryInspect(string path, out string[] partNames,
                                      out string error)
        {
            partNames = new string[0];
            error = String.Empty;
            try
            {
                if (String.IsNullOrWhiteSpace(path))
                {
                    error = Loc.T("Choose a MusicXML score file first.");
                    return false;
                }
                FileInfo file = new FileInfo(path);
                if (!file.Exists || file.Length == 0 || file.Length > MaxFileBytes)
                {
                    error = !file.Exists ? Loc.T("The selected MusicXML file was not found.")
                        : file.Length == 0 ? Loc.T("The selected MusicXML file is empty.")
                        : Loc.T("This score exceeds the 25 MB MusicXML import limit.");
                    return false;
                }
                XmlDocument document = Path.GetExtension(path).Equals(".mxl",
                    StringComparison.OrdinalIgnoreCase) ? ReadCompressed(path) : ReadPlain(path);
                XmlElement root = document.DocumentElement;
                if (root == null || (root.LocalName != "score-partwise" &&
                                     root.LocalName != "score-timewise"))
                {
                    error = Loc.T("This XML file is not a MusicXML score.");
                    return false;
                }
                List<Part> readable = ReadParts(root).FindAll(p => p.Measures.Count > 0);
                if (readable.Count == 0)
                {
                    error = Loc.T("The MusicXML score has no readable instrument parts.");
                    return false;
                }
                partNames = readable.ConvertAll(p => p.Name).ToArray();
                return true;
            }
            catch (Exception exception)
            {
                error = String.Format(Loc.T("Could not inspect this MusicXML score: {0}"), exception.Message);
                return false;
            }
        }

        private static XmlDocument ReadPlain(string path)
        {
            using (FileStream stream = File.OpenRead(path))
                return ReadXml(stream);
        }

        private static XmlDocument ReadCompressed(string path)
        {
            using (FileStream stream = File.OpenRead(path))
            using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Read))
            {
                if (archive.Entries.Count > 2000)
                    throw new InvalidDataException(Loc.T("The MXL archive contains too many files."));
                ZipArchiveEntry selected = null;
                ZipArchiveEntry container = archive.GetEntry("META-INF/container.xml");
                if (container != null)
                {
                    if (container.Length > 1024L * 1024L)
                        throw new InvalidDataException(Loc.T("The MXL container record is too large."));
                    XmlDocument manifest;
                    using (Stream entryStream = container.Open())
                    using (MemoryStream bounded = CopyLimited(entryStream, 1024L * 1024L))
                        manifest = ReadXml(bounded);
                    XmlNode rootfile = FindDescendant(manifest.DocumentElement, "rootfile");
                    string entryName = Attribute(rootfile, "full-path");
                    if (entryName.Length > 0)
                        selected = archive.GetEntry(entryName.Replace('\\', '/'));
                    if (entryName.Length > 0 && selected == null)
                        throw new InvalidDataException(Loc.T("The MXL score named by its container record is missing."));
                }
                if (selected == null)
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string name = entry.FullName;
                        if ((name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) ||
                             name.EndsWith(".musicxml", StringComparison.OrdinalIgnoreCase)) &&
                            !name.StartsWith("META-INF/", StringComparison.OrdinalIgnoreCase))
                        {
                            selected = entry;
                            break;
                        }
                    }
                if (selected == null)
                    throw new InvalidDataException(Loc.T("The MXL archive does not contain a MusicXML score."));
                if (selected.Length > MaxXmlBytes)
                    throw new InvalidDataException(Loc.T("The MusicXML score inside the MXL exceeds 32 MB."));
                using (Stream entryStream = selected.Open())
                using (MemoryStream bounded = CopyLimited(entryStream, MaxXmlBytes))
                    return ReadXml(bounded);
            }
        }

        private static MemoryStream CopyLimited(Stream input, long limit)
        {
            MemoryStream output = new MemoryStream();
            byte[] buffer = new byte[16384];
            int count;
            long total = 0;
            while ((count = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                total += count;
                if (total > limit)
                {
                    output.Dispose();
                    throw new InvalidDataException(Loc.T("The score expands beyond the import size limit."));
                }
                output.Write(buffer, 0, count);
            }
            output.Position = 0;
            return output;
        }

        private static XmlDocument ReadXml(Stream stream)
        {
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.DtdProcessing = DtdProcessing.Ignore;
            settings.XmlResolver = null;
            settings.MaxCharactersInDocument = MaxXmlBytes;
            settings.MaxCharactersFromEntities = 0;
            XmlDocument document = new XmlDocument();
            document.XmlResolver = null;
            using (XmlReader reader = XmlReader.Create(stream, settings))
                document.Load(reader);
            return document;
        }

        private static List<Part> ReadParts(XmlElement root, bool captureCorrectionNotes = false)
        {
            List<Part> parts = new List<Part>();
            Dictionary<string, Part> byId = new Dictionary<string, Part>();
            XmlNode list = Child(root, "part-list");
            foreach (XmlNode entry in Children(list, "score-part"))
            {
                if (parts.Count >= MaxParts)
                    throw new InvalidDataException(Loc.T("The score has more than 64 instrument parts."));
                Part part = new Part();
                part.Id = Attribute(entry, "id");
                if (part.Id.Length == 0 || byId.ContainsKey(part.Id))
                    continue;
                part.Name = Short(FirstNonEmpty(
                    Inner(Child(entry, "part-name")),
                    Inner(Child(Child(entry, "score-instrument"), "instrument-name")),
                    "Part " + (parts.Count + 1)), 80);
                part.InstrumentName = InstrumentIdentity(Child(entry, "score-instrument"));
                part.IsVocal = IsVocalPart(part.Name, Child(entry, "score-instrument"));
                foreach (XmlNode scoreInstrument in Children(entry, "score-instrument"))
                {
                    string instrumentId = Attribute(scoreInstrument, "id");
                    if (instrumentId.Length > 0 && !part.ScoreInstrumentIds.Contains(instrumentId))
                        part.ScoreInstrumentIds.Add(instrumentId);
                    string instrumentName = InstrumentIdentity(scoreInstrument);
                    if (instrumentId.Length > 0 && instrumentName.Length > 0)
                        part.InstrumentNames[instrumentId] = instrumentName;
                }
                foreach (XmlNode midiInstrument in Children(entry, "midi-instrument"))
                {
                    string instrumentId = Attribute(midiInstrument, "id");
                    int unpitched = Number(Inner(Child(midiInstrument, "midi-unpitched")), -1);
                    if (instrumentId.Length > 0 && unpitched >= 1 && unpitched <= 128)
                        part.UnpitchedMidi[instrumentId] = unpitched - 1;
                    int program = Number(Inner(Child(midiInstrument, "midi-program")), -1);
                    if (instrumentId.Length > 0 && program >= 1 && program <= 128)
                        part.MidiPrograms[instrumentId] = program - 1;
                }
                string identity = part.Name + " " +
                    Inner(Child(Child(entry, "score-instrument"), "instrument-name"));
                part.IsGuitar = identity.IndexOf("guitar", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    identity.IndexOf("gtr", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    identity.IndexOf("[TAB]", StringComparison.OrdinalIgnoreCase) >= 0;
                parts.Add(part);
                byId.Add(part.Id, part);
            }

            if (root.LocalName == "score-partwise")
            {
                foreach (XmlNode partNode in Children(root, "part"))
                {
                    string id = Attribute(partNode, "id");
                    Part part;
                    if (!byId.TryGetValue(id, out part))
                    {
                        if (parts.Count >= MaxParts)
                            throw new InvalidDataException(Loc.T("The score has more than 64 instrument parts."));
                        part = new Part();
                        part.Id = id;
                        part.Name = "Part " + (parts.Count + 1);
                        parts.Add(part);
                        byId[id] = part;
                    }
                    part.CaptureCorrectionNotes = captureCorrectionNotes;
                    foreach (XmlNode measureNode in Children(partNode, "measure"))
                        ParseMeasure(part, measureNode);
                }
            }
            else
            {
                foreach (XmlNode outerMeasure in Children(root, "measure"))
                    foreach (XmlNode partNode in Children(outerMeasure, "part"))
                    {
                        string id = Attribute(partNode, "id");
                        Part part;
                        if (!byId.TryGetValue(id, out part))
                        {
                            if (parts.Count >= MaxParts)
                                throw new InvalidDataException(Loc.T("The score has more than 64 instrument parts."));
                            part = new Part();
                            part.Id = id;
                            part.Name = "Part " + (parts.Count + 1);
                            parts.Add(part);
                            byId[id] = part;
                        }
                        var timewiseMeasure=partNode.CloneNode(true);
                        foreach(XmlAttribute attribute in outerMeasure.Attributes) { var copied=partNode.OwnerDocument.CreateAttribute(attribute.Name);copied.Value=attribute.Value;timewiseMeasure.Attributes.SetNamedItem(copied); }
                        ParseMeasure(part, timewiseMeasure);
                    }
            }
            return parts;
        }

        private static void ParseMeasure(Part part, XmlNode node)
        {
            if (part.Measures.Count >= MaxMeasures)
                throw new InvalidDataException(Loc.T("A part has more than 5,000 measures."));
            Measure measure = new Measure();
            measure.Number = part.Measures.Count + 1;
            measure.MeterSupplied = part.MeterSupplied;
            measure.Numerator = part.Numerator;
            measure.Denominator = part.Denominator;
            measure.Divisions = part.Divisions;
            measure.IsPickup = Attribute(node, "implicit") == "yes";
            measure.Section = part.CurrentSection;
            measure.EndingPasses.AddRange(part.ActiveEndingPasses);
            decimal cursor = 0m;
            decimal priorNote = 0m;
            int scoreItems = 0;

            foreach (XmlNode item in node.ChildNodes)
            {
                if (item.NodeType != XmlNodeType.Element)
                    continue;
                if ((item.LocalName == "note" || item.LocalName == "direction") &&
                    !part.HasPossibleRightLeftText)
                    foreach (XmlNode field in item.SelectNodes(".//*[local-name()='fingering' or local-name()='other-technical' or local-name()='words' or local-name()='lyric']"))
                        if (Regex.IsMatch(Inner(field), @"\b(?:R|L|right|left)\b", RegexOptions.IgnoreCase))
                        {
                            part.HasPossibleRightLeftText = true;
                            break;
                        }
                if (item.LocalName == "attributes")
                {
                    int divisions = Number(Inner(Child(item, "divisions")), part.Divisions);
                    if (divisions < 1 || divisions > 1000000)
                        throw new InvalidDataException(Loc.T("A measure has invalid MusicXML divisions."));
                    part.Divisions = divisions;
                    measure.Divisions = divisions;
                    XmlNode key = Child(item, "key");
                    if (key != null)
                    {
                        string keyName = KeySignatureName(key);
                        if (part.Measures.Count == 0 && cursor == 0m)
                            part.OpeningKeySignature = keyName;
                        else
                        {
                            Position atKey = measure.At(cursor);
                            atKey.KeyChange = keyName;
                            atKey.Instructions.Add("Key signature changes to " + keyName);
                        }
                    }
                    XmlNode time = Child(item, "time");
                    if (time != null)
                    {
                        int parsedNumerator,parsedDenominator;
                        bool supplied=Int32.TryParse(Inner(Child(time,"beats")),out parsedNumerator)&&Int32.TryParse(Inner(Child(time,"beat-type")),out parsedDenominator);
                        part.MeterSupplied=measure.MeterSupplied=false;
                        int numerator = Number(Inner(Child(time, "beats")), part.Numerator);
                        int denominator = Number(Inner(Child(time, "beat-type")), part.Denominator);
                        if (supplied && numerator >= 1 && numerator <= 32 &&
                            denominator >= 1 && denominator <= 64)
                        {
                            part.MeterSupplied=measure.MeterSupplied=true;
                            part.Numerator = numerator;
                            part.Denominator = denominator;
                            measure.Numerator = numerator;
                            measure.Denominator = denominator;
                        }
                    }
                    foreach (XmlNode clef in Children(item, "clef")){
                        string staff = FirstNonEmpty(Attribute(clef,"number"),"1");
                        string sign = Inner(Child(clef,"sign"));
                        string line = Inner(Child(clef,"line"));
                        part.StaffClefs.Add(new SourceStaffClef{Staff=staff,Sign=sign,Line=line,
                            Measure=measure.Number,Quarter=part.ElapsedQuarter+(double)cursor});
                        if (sign == "TAB")part.HasTabClef = true;
                        if (part.Measures.Count > 0 || cursor > 0m)
                            measure.At(cursor).Instructions.Add("Staff " + staff + " clef changes to " +
                                ClefName(sign, line));
                    }
                    foreach (XmlNode transpose in Children(item, "transpose"))
                    {
                        int chromatic = Number(Inner(Child(transpose, "chromatic")), 0);
                        int octave = Number(Inner(Child(transpose, "octave-change")), 0);
                        if (chromatic >= -48 && chromatic <= 48 && octave >= -4 && octave <= 4)
                        {
                            int semitones = chromatic + octave * 12;
                            string transposeStaff = Attribute(transpose, "number");
                            if (transposeStaff.Length > 0)
                                part.StaffTranspositions[transposeStaff] = semitones;
                            else
                            {
                                part.StaffTranspositions.Clear();
                                part.TranspositionSemitones = semitones;
                            }
                            string description = semitones == 0 ?
                                "no sounding transposition" : "sounds " +
                                Math.Abs(semitones) + " semitones " +
                                (semitones < 0 ? "below" : "above") +
                                " the written pitch";
                            if (transposeStaff.Length > 0)
                                description = "staff " + transposeStaff + " " + description;
                            Position atTranspose = measure.At(cursor);
                            atTranspose.TranspositionChange = description;
                            atTranspose.Instructions.Add("Instrument transposition: " + description);
                        }
                    }
                    // An alternate TAB staff can carry the fretted setup for this part.
                    XmlNode staffDetails = Children(item, "staff-details")
                        .OrderByDescending(details => Child(details, "staff-tuning") != null)
                        .ThenByDescending(details => Child(details, "capo") != null)
                        .FirstOrDefault();
                    if (staffDetails != null)
                    {
                        int stringCount = Number(Inner(Child(staffDetails, "staff-lines")), 0);
                        var tuningLines=Children(staffDetails,"staff-tuning").Cast<XmlNode>().Select(n=>Number(Attribute(n,"line"),0)).OrderBy(n=>n).ToArray();
                        if(tuningLines.Length>0&&tuningLines.Length<=128&&tuningLines.SequenceEqual(Enumerable.Range(1,tuningLines.Length)))stringCount=tuningLines.Length;
                        if (stringCount > 0) part.StringCount = stringCount;
                        int[] tuning = (int[])part.Tuning.Clone();
                        bool gotTuning = false;
                        if (Children(staffDetails, "staff-tuning").GetEnumerator().MoveNext() &&
                            stringCount >= 1 && stringCount <= 128)
                            { part.TuningStringCount = stringCount; if(tuning.Length<stringCount) { int prior=tuning.Length; Array.Resize(ref tuning,stringCount); for(int n=prior;n<tuning.Length;n++)tuning[n]=-1; } }
                        foreach (XmlNode stringNode in Children(staffDetails, "staff-tuning"))
                        {
                            int line = Number(Attribute(stringNode, "line"), 0);
                            int midi = Pitch(
                                Inner(Child(stringNode, "tuning-step")),
                                Number(Inner(Child(stringNode, "tuning-alter")), 0),
                                Number(Inner(Child(stringNode, "tuning-octave")), -1));
                            if (line >= 1 && line <= part.TuningStringCount && midi >= 0)
                            {
                                tuning[part.TuningStringCount - line] = midi;
                                part.SuppliedTuningMask |= 1 << (part.TuningStringCount - line);
                                part.SuppliedTuningLines.Add(line);
                                gotTuning = true;
                            }
                        }
                        if (gotTuning)
                        {
                            part.Tuning = tuning;
                            part.HasPrintedTuning = true;
                        }
                        int capo = Number(Inner(Child(staffDetails, "capo")), part.Capo);
                        if (capo >= 0 && capo <= 24) part.Capo = capo;
                    }
                    continue;
                }
                if (item.LocalName == "sound" || item.LocalName == "direction")
                    CapturePlaybackForm(measure,item,cursor,part.Divisions);
                if (item.LocalName == "direction")
                {
                    var written=measure.At(cursor+(decimal)Number(Inner(Child(item,"offset")),0)/part.Divisions);
                    string directionStaff = FirstNonEmpty(Inner(Child(item, "staff")), "1");
                    foreach(XmlNode kind in Children(item,"direction-type"))
                    {
                        foreach(XmlNode words in Children(kind,"words"))
                            if(!String.IsNullOrWhiteSpace(Inner(words)))written.Instructions.Add(Inner(words));
                        foreach (XmlNode pedal in Children(kind, "pedal"))
                        {
                            string type = Attribute(pedal, "type").ToLowerInvariant();
                            string number = FirstNonEmpty(Attribute(pedal, "number"), "1");
                            written.Pedals.Add(new PedalCommand { Staff=directionStaff,
                                Number=number, Type=type });
                            if (type != "continue")
                                written.Instructions.Add(PedalTransition(type, directionStaff));
                        }
                        foreach (XmlNode wedge in Children(kind, "wedge"))
                        {
                            string type = Attribute(wedge, "type").ToLowerInvariant();
                            string number = FirstNonEmpty(Attribute(wedge, "number"), "1");
                            written.Wedges.Add(new WedgeCommand { Number=number, Type=type });
                            if (type != "continue")
                                written.Instructions.Add(WedgeTransition(type));
                        }
                        foreach (XmlNode dynamics in Children(kind, "dynamics"))
                            foreach (XmlNode mark in dynamics.ChildNodes)
                                if (mark.NodeType == XmlNodeType.Element)
                                {
                                    string label = DynamicName(mark);
                                    if (label.Length == 0) continue;
                                    written.DynamicChange = label;
                                    written.Instructions.Add("Dynamic marking " + label);
                                }
                        foreach (XmlNode metronome in Children(kind, "metronome"))
                        {
                            string unit = Inner(Child(metronome, "beat-unit"));
                            string perMinute = Inner(Child(metronome, "per-minute"));
                            if (unit.Length > 0 && perMinute.Length > 0)
                            {
                                written.Instructions.Add("Printed metronome: " + unit +
                                    " note" + (CountChildren(metronome, "beat-unit-dot") > 0 ?
                                    " with " + CountChildren(metronome, "beat-unit-dot") + " dot(s)" :
                                    String.Empty) + " = " + Short(perMinute, 20));
                                double printedBpm;
                                double factor = BeatUnitQuarterFactor(unit,
                                    CountChildren(metronome, "beat-unit-dot"));
                                if (factor > 0 && Double.TryParse(perMinute, NumberStyles.Float,
                                    CultureInfo.InvariantCulture, out printedBpm) &&
                                    printedBpm >= 10 && printedBpm <= 1000)
                                    written.TempoBpm = printedBpm * factor;
                            }
                        }
                        foreach(XmlNode sourceMark in kind.ChildNodes)
                            if(sourceMark.NodeType==XmlNodeType.Element && !KnownDirection(sourceMark.LocalName))
                                written.Instructions.Add(ReadableSourceMark(sourceMark));
                        foreach (XmlNode octaveShift in Children(kind, "octave-shift"))
                        {
                            string type = Attribute(octaveShift, "type");
                            string size = FirstNonEmpty(Attribute(octaveShift, "size"), "8");
                            written.OctaveShifts.Add(new OctaveCommand { Staff=directionStaff,
                                Number=FirstNonEmpty(Attribute(octaveShift, "number"), "1"),
                                Type=type, Size=size });
                            if (type != "continue")
                                written.Instructions.Add("Printed octave shift " + type +
                                    ", size " + size + " on staff " + directionStaff);
                        }
                    }
                    double bpm;
                    if (Double.TryParse(Attribute(Child(item,"sound"),"tempo"), NumberStyles.Float, CultureInfo.InvariantCulture, out bpm) && bpm>=10 && bpm<=1000)
                        measure.At(cursor + (decimal)Number(Inner(Child(item,"offset")),0)/part.Divisions).TempoBpm=bpm;
                    foreach (XmlNode kind in Children(item, "direction-type"))
                        foreach (XmlNode rehearsal in Children(kind, "rehearsal"))
                            if (Inner(rehearsal).Length > 0)
                            {
                                part.CurrentSection = Short(Inner(rehearsal), 60);
                                measure.Section = part.CurrentSection;
                                written.Instructions.Add("Section " + part.CurrentSection + " begins");
                            }
                    continue;
                }
                if (item.LocalName == "harmony")
                {
                    if (++scoreItems > MaxScoreItems)
                        throw new InvalidDataException(Loc.T("A measure contains too many score items."));
                    int offset = Number(Inner(Child(item, "offset")), 0);
                    decimal point = cursor + (decimal)offset / part.Divisions;
                    Position position = measure.At(point);
                    string chord = ChordName(item);
                    if (chord.Length > 0)
                    {
                        position.NamedChord = chord;
                        part.HarmonyCount++;
                    }
                    ReadFrame(item, ref position.Frets);
                    continue;
                }
                if (item.LocalName == "backup" || item.LocalName == "forward")
                {
                    int duration = Number(Inner(Child(item, "duration")), 0);
                    if (duration < 0)
                        throw new InvalidDataException(Loc.T("A measure contains a negative duration."));
                    decimal advance = (decimal)duration / part.Divisions;
                    cursor += item.LocalName == "backup" ? -advance : advance;
                    if (cursor < 0m) cursor = 0m;
                    if (cursor > measure.LastQuarter)
                        measure.LastQuarter = cursor;
                    continue;
                }
                if (item.LocalName == "barline")
                {
                    XmlNode repeat = Child(item, "repeat");
                    if (repeat != null)
                    {
                        string direction = Attribute(repeat, "direction");
                        if (direction == "forward")
                        {
                            measure.RepeatStart = true;
                            measure.RepeatMark = "Repeat begins.";
                        }
                        else if (direction == "backward")
                        {
                            measure.RepeatEnd = true;
                            measure.RepeatCount = Math.Max(1, Math.Min(16,
                                Number(Attribute(repeat, "times"), 2)));
                            measure.RepeatMark = "Repeat ends.";
                        }
                    }
                    XmlNode ending = Child(item, "ending");
                    if (ending != null)
                    {
                        string type = Attribute(ending, "type");
                        List<int> passes = ParseEndingNumbers(Attribute(ending, "number"));
                        if (type == "start")
                        {
                            part.ActiveEndingPasses = passes;
                            measure.EndingPasses = new List<int>(passes);
                        }
                        else if (type == "stop" || type == "discontinue")
                        {
                            if (measure.EndingPasses.Count == 0)
                                measure.EndingPasses = passes;
                            part.ActiveEndingPasses.Clear();
                        }
                    }
                    continue;
                }
                if (item.LocalName != "note")
                {
                    if(item.LocalName!="print" && item.LocalName!="sound")measure.At(cursor).Instructions.Add(ReadableSourceMark(item));
                    continue;
                }
                if (++scoreItems > MaxScoreItems)
                    throw new InvalidDataException(Loc.T("A measure contains too many score items."));
                bool isChord = Child(item, "chord") != null;
                bool isGrace = Child(item, "grace") != null;
                int noteDuration = Number(Inner(Child(item,"duration")),0);
                if (noteDuration < 0) throw new InvalidDataException(Loc.T("A note has a negative duration."));
                if (noteDuration == 0) noteDuration=Child(item,"rest")!=null&&Attribute(Child(item,"rest"),"measure")=="yes" ? part.Divisions*measure.Numerator*4/Math.Max(1,measure.Denominator) : DurationFromType(item,part.Divisions);
                XmlNode timeModification=Child(item,"time-modification");
                int tupletActual=Number(Inner(Child(timeModification,"actual-notes")),1);
                int tupletNormal=Number(Inner(Child(timeModification,"normal-notes")),1);
                string tupletLane=FirstNonEmpty(Inner(Child(item,"staff")),"1")+"|"+FirstNonEmpty(Inner(Child(item,"voice")),"1");
                bool tupletStart=item.SelectSingleNode("*[local-name()='notations']/*[local-name()='tuplet' and @type='start']")!=null;
                bool tupletStop=item.SelectSingleNode("*[local-name()='notations']/*[local-name()='tuplet' and @type='stop']")!=null;
                bool announceTuplet=part.Tuplets.Start(tupletLane,tupletActual,tupletNormal,isChord,tupletStart,tupletStop);
                string writtenDuration=WrittenItemDuration(item,(double)noteDuration/part.Divisions,Child(item,"rest")!=null,announceTuplet);
                decimal noteQuarter = isChord ? priorNote : cursor;
                if (noteQuarter < 0m) { part.RecoveredSourceTiming = true; noteQuarter = 0m; }
                if (!isGrace && Child(item, "duration") != null &&
                    Inner(Child(item, "duration")) == "0") part.RecoveredSourceTiming = true;
                Position at = measure.At(noteQuarter);
                if (part.CaptureCorrectionNotes && !isGrace && noteDuration > 0)
                {
                    if (at.CorrectionNotes == null) at.CorrectionNotes = new List<CorrectionNote>();
                    at.CorrectionNotes.Add(new CorrectionNote {
                        Element = (XmlElement)item, Duration = (decimal)noteDuration / part.Divisions
                    });
                }
                if (Child(item, "rest") != null)
                {
                    at.IsRest = true;
                    at.PlaybackRests.Add(new ScoreRest{Duration=(double)noteDuration/part.Divisions,WrittenDurationName=writtenDuration,TupletActual=tupletActual,TupletNormal=tupletNormal,SourceStaff=Inner(Child(item,"staff")),SourceVoice=Inner(Child(item,"voice"))});
                    at.RestDuration = Math.Max(at.RestDuration, (decimal)noteDuration / part.Divisions);
                }
                else
                {
                    XmlNode pitch = Child(item, "pitch");
                    string pitchName = PitchName(pitch);
                    XmlNode unpitched = Child(item, "unpitched");
                    string instrumentId = Attribute(Child(item, "instrument"), "id");
                    if (instrumentId.Length == 0 && part.ScoreInstrumentIds.Count == 1)
                        instrumentId = part.ScoreInstrumentIds[0];
                    string instrumentName;
                    if (!part.InstrumentNames.TryGetValue(instrumentId, out instrumentName))
                        instrumentName = part.InstrumentNames.Count == 1 ? part.InstrumentName : String.Empty;
                    if (unpitched != null)
                    {
                        part.UnpitchedNoteCount++;
                        if (String.Equals(instrumentName, "Hit", StringComparison.OrdinalIgnoreCase))
                            part.GenericHitReadingName = PercussionReadingName(part.Name, instrumentName);
                        instrumentName = PercussionReadingName(part.Name, instrumentName);
                        int actual = Number(Inner(Child(timeModification, "actual-notes")), 0);
                        int normal = Number(Inner(Child(timeModification, "normal-notes")), 0);
                        if (actual > 0 && normal > 0 && actual != normal)
                            part.PercussionTuplets.Add(actual + ":" + normal);
                        XmlNode marks = Child(item, "notations");
                        if (marks != null)
                            foreach (XmlNode mark in marks.SelectNodes(".//*[local-name()='accent' or local-name()='strong-accent' or local-name()='tenuto' or local-name()='tremolo']"))
                                part.PercussionMarkings.Add(mark.LocalName);
                    }
                    if (unpitched == null && instrumentId.Length > 0 &&
                        part.CurrentInstrumentId != instrumentId)
                    {
                        if (part.CurrentInstrumentId.Length > 0 && instrumentName.Length > 0)
                            at.Instructions.Add("Instrument changes to " + instrumentName);
                        part.CurrentInstrumentId = instrumentId;
                    }
                    XmlNode technical = Child(Child(item, "notations"), "technical");
                    int stringNumber = Number(Inner(Child(technical, "string")), 0);
                    int fret = Number(Inner(Child(technical, "fret")), -1);
                    int midi=Pitch(Inner(Child(pitch,"step")),Number(Inner(Child(pitch,"alter")),0),Number(Inner(Child(pitch,"octave")),-1));
                    int unpitchedMidi = -1;
                    bool mappedPercussion = unpitched != null &&
                        part.UnpitchedMidi.TryGetValue(instrumentId, out unpitchedMidi);
                    if (unpitched != null && !mappedPercussion) part.HasUnmappedPercussion = true;
                    bool tied=false,tieStart=false;foreach(XmlNode tie in item.SelectNodes("*[local-name()=\"tie\"]|*[local-name()=\"notations\"]/*[local-name()=\"tied\"]")){if(Attribute(tie,"type")=="stop")tied=true;if(Attribute(tie,"type")=="start")tieStart=true;}
                    string sourceStaff = FirstNonEmpty(Inner(Child(item,"staff")), "1");
                    int staffTranspose;
                    if (!part.StaffTranspositions.TryGetValue(sourceStaff, out staffTranspose))
                        staffTranspose = part.TranspositionSemitones;
                    int soundingMidi = unpitched != null ? (mappedPercussion ? unpitchedMidi : -1)
                        : midi < 0 ? -1 : midi + staffTranspose;
                    int midiProgram;
                    if (!part.MidiPrograms.TryGetValue(instrumentId, out midiProgram))
                        midiProgram = -1;
                    if(stringNumber>=1&&technical!=null&&Child(technical,"harmonic")!=null)midiProgram=31;
                    if(soundingMidi>=0 && soundingMidi<=127)
                        at.PlaybackNotes.Add(new PlaybackNote {
                            Midi=soundingMidi,WrittenMidi=unpitched==null?midi:-1,
                            WrittenPitchName=unpitched==null?pitchName:String.Empty,
                            StringIndex=unpitched==null&&stringNumber>=1&&stringNumber<=128?stringNumber-1:-1,
                            Vibrato=PitchVibrato.Written(technical),SustainedTechniques=PitchVibrato.Written(technical),Fret=fret, IsGrace=isGrace, Duration=Math.Max(.01,(double)noteDuration/part.Divisions),WrittenDurationName=writtenDuration,TupletActual=tupletActual,TupletNormal=tupletNormal,Tie=tied,TieStart=tieStart,
                            SourceVoice=Inner(Child(item,"voice")),SourceStaff=Inner(Child(item,"staff")),
                            SourceInstrumentName=instrumentName,IsPercussion=unpitched!=null,MidiProgram=midiProgram,
                            UnpitchedName=unpitched!=null?instrumentName:String.Empty });
                    string noteDescription;
                    if (unpitched != null)
                    {
                        string staffPosition = PitchNameFromUnpitched(unpitched);
                        noteDescription = instrumentName.Length > 0 ? instrumentName :
                            (staffPosition.Length > 0 ? "unpitched note at staff position " + staffPosition : "unpitched note");
                        if (!mappedPercussion) noteDescription += ", playback sound not mapped";
                    }
                    else if (stringNumber >= 1 && stringNumber <= 128 && fret >= 0)
                    {
                        if(at.Frets.Length<stringNumber){int prior=at.Frets.Length;Array.Resize(ref at.Frets,stringNumber);for(int n=prior;n<at.Frets.Length;n++)at.Frets[n]=-1;}
                        at.Frets[stringNumber - 1] = fret;
                        part.StringCount=Math.Max(part.StringCount,stringNumber);
                        part.FretCount++;
                        noteDescription = "string " + stringNumber +
                            (fret == 0 ? " open" : " fret " + fret);
                    }
                    else if (pitchName.Length > 0)
                        noteDescription = pitchName;
                    else
                        noteDescription = "unpitched note";
                    if (isGrace) { noteDescription = "grace " + noteDescription; at.Instructions.Add("Grace note: "+noteDescription); }
                    if(Child(item,"notehead")!=null)noteDescription+=", notehead "+Inner(Child(item,"notehead"));
                    if(Child(item,"accidental")!=null)noteDescription+=", written accidental "+Inner(Child(item,"accidental"));
                    if(!isGrace) noteDescription += ", " + writtenDuration;
                    XmlNode notations=Child(item,"notations");
                    if(notations!=null)foreach(XmlNode mark in notations.SelectNodes(".//*")) {
                        string label=OrnamentDescription(mark);
                        switch(mark.LocalName){case "hammer-on":label="hammer-on";break;case "pull-off":label="pull-off";break;case "slide":case "glissando":label="slide";break;case "harmonic":label=Child(mark,"natural")!=null?"natural harmonic":Child(mark,"artificial")!=null?"artificial harmonic":"harmonic";break;case "bend":label="bend";break;case "staccato":label="staccato";break;case "staccatissimo":label="staccatissimo";break;case "tenuto":label="tenuto";break;case "accent":label="accent";break;case "strong-accent":label="strong accent";break;case "detached-legato":label="detached legato";break;case "spiccato":label="spiccato";break;case "scoop":label="scoop";break;case "plop":label="plop";break;case "doit":label="doit";break;case "falloff":label="falloff";break;case "up-bow":label="up bow";break;case "down-bow":label="down bow";break;case "open-string":label="open string";break;case "stopped":label="stopped";break;case "fingering":label="written fingering "+Inner(mark);break;case "other-technical":label="written technique "+Inner(mark);break;case "fermata":label="fermata";break;case "breath-mark":label="breath mark";break;case "caesura":label="caesura";break;case "arpeggiate":label="arpeggiated chord";break;case "non-arpeggiate":label="do not arpeggiate";break;case "slur":label="slur "+Attribute(mark,"type");break;case "tuplet":label=tupletActual!=tupletNormal?null:TupletDescription(mark,item);break;}
                        if(label==null && IsUnmappedNotationLeaf(mark))label=ReadableSourceMark(mark);
                        if(label!=null){string type=Attribute(mark,"type");if(mark.LocalName=="slur"||mark.LocalName=="tuplet")type=String.Empty;noteDescription+=", "+label+(type.Length>0?" ("+type+")":"");}
                    }
                    if(tied)noteDescription="Hold "+noteDescription+", tied from previous note; do not play again";
                    if(tieStart)noteDescription+=", tied into the next note";
                    at.Notes.Add(noteDescription);
                    part.NoteCount++;
                    foreach (XmlNode lyric in Children(item, "lyric"))
                    {
                        string words = LyricWords(lyric);
                        string verse = FirstNonEmpty(Attribute(lyric, "name"),
                            Attribute(lyric, "number"));
                        if (words.Length == 0)
                        {
                            if (Child(lyric, "extend") != null)
                                at.Instructions.Add((part.IsVocal ? "Lyric melisma continues" :
                                    "Text attached beneath note continues") +
                                    (verse.Length > 0 ? (part.IsVocal ? " in verse " : " on line ") +
                                        Short(verse, 20) : String.Empty));
                            continue;
                        }
                        if (at.LyricCue.Length == 0) at.LyricCue = words;
                        string syllabic = Inner(Child(lyric, "syllabic"));
                        at.LyricSyllables.Add(new LyricSyllable {
                            Text = words, Syllabic = syllabic, Verse = verse,
                            Staff = Inner(Child(item, "staff")), Voice = Inner(Child(item, "voice")),
                            IsVocal = part.IsVocal });
                        string annotated = (verse.Length > 0 ? (part.IsVocal ? "Verse " : "Text line ") +
                            Short(verse, 20) + ": " : String.Empty) +
                            words + ((syllabic == "begin" || syllabic == "middle" || syllabic == "end") ?
                                (part.IsVocal ? " (" + syllabic + " syllable)" :
                                    " (text segment " + syllabic + ")") : String.Empty) +
                            (Child(lyric, "extend") != null ?
                                (part.IsVocal ? " (melisma begins)" : " (text extends)") : String.Empty);
                        if (!at.Lyrics.Contains(annotated)) at.Lyrics.Add(annotated);
                    }
                }
                priorNote = noteQuarter;
                if (!isChord && !isGrace)
                {
                    int duration = Number(Inner(Child(item, "duration")), 0);
                    if (duration < 0)
                        throw new InvalidDataException(Loc.T("A note has a negative duration."));
                    if (duration == 0)
                        duration = noteDuration;
                    cursor += (decimal)duration / part.Divisions;
                    if (cursor > measure.LastQuarter)
                        measure.LastQuarter = cursor;
                }
            }

            decimal expected = (decimal)measure.Numerator * 4m / measure.Denominator;
            decimal end = measure.IsPickup && measure.LastQuarter > 0m
                ? Math.Min(expected, measure.LastQuarter) : expected;
            if (end <= 0m) end = expected;
            measure.EndQuarter = end;
            if(measure.FormExitAt.HasValue&&measure.FormExitAt.Value!=end)measure.Form.Unresolved=true;
            if (measure.Positions.Count > MaxDisplayedPositions)
                throw new InvalidDataException(Loc.T("A measure has too many written positions."));
            part.Measures.Add(measure);
            part.ElapsedQuarter += (double)measure.EndQuarter;
        }

        private static void CapturePlaybackForm(Measure measure,XmlNode item,decimal cursor,int divisions)
        {
            XmlNode sound=item.LocalName=="sound"?item:Child(item,"sound");
            if(sound==null)return;
            string segno=Attribute(sound,"segno"),coda=Attribute(sound,"coda"),
                dacapo=Attribute(sound,"dacapo"),dalsegno=Attribute(sound,"dalsegno"),
                fine=Attribute(sound,"fine"),tocoda=Attribute(sound,"tocoda");
            if(segno.Length+coda.Length+dacapo.Length+dalsegno.Length+fine.Length+tocoda.Length==0)return;
            if(measure.Form==null)measure.Form=new PlaybackFormMark();
            PlaybackFormMark form=measure.Form;
            decimal offset=0;
            string raw=Inner(Child(sound,"offset")??(item==sound?null:Child(item,"offset")));
            if((raw.Length>0&&!Decimal.TryParse(raw,NumberStyles.Float,CultureInfo.InvariantCulture,out offset))||
                Attribute(sound,"time-only").Length>0)
            {
                form.Unresolved=true;
                return;
            }
            decimal at=cursor+offset/divisions;
            if(segno.Length+coda.Length>0)
            {
                if(at!=0||form.Segno!=null||form.Coda!=null)form.Unresolved=true;
                form.Segno=segno.Length>0?segno:null;
                form.Coda=coda.Length>0?coda:null;
            }
            int exits=new[]{dacapo,dalsegno,fine,tocoda}.Count(value=>value.Length>0);
            if(exits==0)return;
            if(exits>1||measure.FormExitAt.HasValue||
                (dacapo.Length>0&&dacapo!="yes")||(fine.Length>0&&fine!="yes"))form.Unresolved=true;
            measure.FormExitAt=at;
            form.DaCapo=dacapo=="yes";
            form.DalSegno=dalsegno.Length>0?dalsegno:null;
            form.Fine=fine=="yes";
            form.ToCoda=tocoda.Length>0?tocoda:null;
        }

        private static string OrnamentDescription(XmlNode mark)
        {
            if (mark.ParentNode == null || mark.ParentNode.LocalName != "ornaments") return null;
            switch (mark.LocalName)
            {
                case "trill-mark": return "trill";
                case "turn": return "turn";
                case "delayed-turn": return "delayed turn";
                case "inverted-turn": return "inverted turn";
                case "delayed-inverted-turn": return "delayed inverted turn";
                case "vertical-turn": return "vertical turn";
                case "inverted-vertical-turn": return "inverted vertical turn";
                case "mordent": return "mordent";
                case "inverted-mordent": return "inverted mordent";
                case "shake": return "shake";
                case "schleifer": return "schleifer";
                case "haydn": return "Haydn ornament";
                case "wavy-line": return "ornament wavy line";
                case "tremolo": return "tremolo" + (Inner(mark).Length > 0 ? ", " + Inner(mark) + (Inner(mark) == "1" ? " stroke" : " strokes") : "");
                case "accidental-mark": return "ornament accidental " + Inner(mark);
                case "other-ornament": return "written ornament " + Inner(mark);
                default: return null;
            }
        }

        private static int DurationFromType(XmlNode note, int divisions)
        {
            string type = Inner(Child(note, "type"));
            if (type == "whole") return divisions * 4;
            if (type == "half") return divisions * 2;
            if (type == "quarter") return divisions;
            if (type == "eighth") return Math.Max(1, divisions / 2);
            if (type == "16th") return Math.Max(1, divisions / 4);
            if (type == "32nd") return Math.Max(1, divisions / 8);
            return divisions;
        }

        private static string PercussionReadingName(string partName, string instrumentName)
        {
            if (!String.Equals(instrumentName, "Hit", StringComparison.OrdinalIgnoreCase))
                return instrumentName;
            if (Regex.IsMatch(partName ?? String.Empty, @"\bsnare\b", RegexOptions.IgnoreCase))
                return "Snare hit";
            return String.IsNullOrWhiteSpace(partName) ? "Percussion hit" :
                "Hit in " + partName;
        }

        private static string PercussionInventory(Part part, BeatChart chart)
        {
            var details = new List<string>();
            var allPlayed = chart.Beats.SelectMany(b => b.PlaybackNotes)
                .Where(n => n.IsPercussion && !String.IsNullOrWhiteSpace(n.UnpitchedName))
                .Select(n => n.UnpitchedName).Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            var played = allPlayed.Take(9).ToArray();
            if (played.Length > 0)
                details.Add("played labels " + String.Join(", ", played.Select(n =>
                    n == part.GenericHitReadingName ? n + " (source label Hit)" : n).ToArray()) +
                    (allPlayed.Length > played.Length ? ", and " + (allPlayed.Length - played.Length) + " more" : String.Empty));
            var ratios = part.PercussionTuplets.Select(r => r.Split(':'))
                .Where(r => r.Length == 2).OrderBy(r => Int32.Parse(r[0], CultureInfo.InvariantCulture))
                .ThenBy(r => Int32.Parse(r[1], CultureInfo.InvariantCulture))
                .Select(r => r[0] + " notes in the time of " + r[1]).ToArray();
            if (ratios.Length > 0) details.Add("tuplets " + String.Join(", ", ratios));
            var markings = new[] { "accent", "strong-accent", "tenuto", "tremolo" }
                .Where(part.PercussionMarkings.Contains)
                .Select(m => m == "strong-accent" ? "strong accents" :
                    m == "tenuto" ? "tenutos" : m == "tremolo" ? "tremolos" : "accents").ToArray();
            if (markings.Length > 0) details.Add("markings " + String.Join(", ", markings));
            if (part.Measures.Any(m => m.RepeatStart || m.RepeatEnd))
                details.Add("written repeat barlines");
            int[] endings = part.Measures.SelectMany(m => m.EndingPasses).Distinct().OrderBy(n => n).ToArray();
            if (endings.Length > 0)
                details.Add("alternate endings for pass" + (endings.Length == 1 ? " " : "es ") +
                    String.Join(", ", endings));
            return details.Count == 0 ? String.Empty :
                "Written percussion inventory: " + String.Join("; ", details.ToArray()) + ".";
        }

        private static Part SelectPart(List<Part> parts)
        {
            Part best = null;
            long bestScore = Int64.MinValue;
            foreach (Part part in parts)
            {
                if (part.Measures.Count == 0) continue;
                long score = 0;
                if(part.IsGuitar || part.StringCount==6 || part.HasTabClef)
                    score += GuitarProLoader.PreferredPart(part.Name)*100000000L;
                if (part.IsGuitar) score += 10000000;
                if (part.HasTabClef) score += 10000000;
                if (part.StringCount == 6) score += 1000000;
                if (part.Name.IndexOf("bass", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    part.StringCount != 6) score -= 10000000;
                score += Math.Min(part.HarmonyCount, 10000) * 100L;
                score += Math.Min(part.FretCount, 10000) * 10L;
                score += Math.Min(part.NoteCount, 10000);
                if (score > bestScore)
                {
                    best = part;
                    bestScore = score;
                }
            }
            return best;
        }

        private static bool MakeChart(string title, Part part, int selectedPartIndex,
                                      out BeatChart chart, out string error)
        {
            chart = null;
            error = String.Empty;
            BeatChart result = new BeatChart();
            result.OpeningKeySignature = part.OpeningKeySignature;
            result.Title = title;
            result.SelectedPartIndex = selectedPartIndex;
            result.SelectedPartName = part.Name;
            result.SourceInstrumentName = part.IsVocal ? "Voice" :
                part.UnpitchedNoteCount > 0 ? part.Name : part.InstrumentName;
            if (part.UnpitchedNoteCount > 0)
                result.PercussionSourceNotice = part.HasPossibleRightLeftText ?
                    "Possible right/left hand or sticking text was found in readable MusicXML fields; inspect the affected beats and source text." :
                    "No right/left sticking labels were found in readable MusicXML note or text fields.";
            result.SourceStaffClefs.AddRange(part.StaffClefs);
            result.TimingIsInferred = false;
            result.HasUnmappedPercussion = part.HasUnmappedPercussion;
            result.OpenMidiNotes = (int[])part.Tuning.Clone();
            result.TuningProvenanceRecorded = true;
            result.SourceStringCount = part.IsVocal ? 0 : part.HasPrintedTuning ? part.TuningStringCount : part.FretCount>0 ? part.StringCount : 0;
            result.TuningIsSupplied = part.HasPrintedTuning &&
                part.SuppliedTuningLines.Count == part.TuningStringCount;
            string instrumentIdentity = part.Name + " " + part.InstrumentName;
            bool frettedPart = !part.IsVocal && part.UnpitchedNoteCount == 0 &&
                !StaffNotation.IsNonFrettedInstrumentName(instrumentIdentity) &&
                (part.IsGuitar || part.HasTabClef || part.FretCount > 0 ||
                 StaffNotation.IsFrettedInstrumentName(instrumentIdentity));
            if (part.HasPrintedTuning && part.TuningStringCount < 6)
                for (int i = part.TuningStringCount; i < 6; i++) result.OpenMidiNotes[i] = -1;
            for (int i = 0; i < result.OpenMidiNotes.Length; i++)
                if (frettedPart && result.OpenMidiNotes[i] >= 0)
                    result.OpenMidiNotes[i] = Math.Min(127, result.OpenMidiNotes[i] + part.Capo);
            // Playback pitches already sound at this capo (the written pitch
            // plus staff transposition); record it so playback can shift by
            // the difference when the user overrides the capo.
            result.Capo = frettedPart ? Math.Max(0, Math.Min(12, part.Capo)) : 0;
            StringBuilder source = new StringBuilder();
            source.AppendLine(result.Title);
            source.AppendLine("Reading the score part named " + part.Name + ".");
            source.AppendLine("Imported MusicXML score. Beat positions come from the written notation.");
            source.AppendLine("Chord names appear only where the score explicitly marks them.");
            source.AppendLine("Each line marks a written note, rest, chord, direction, " +
                (part.IsVocal ? "lyric" : "text attached beneath a note") + ", or repeat cue.");
            source.AppendLine("Reading stays in written order. Playback follows supported barline repeats and endings.");
            if (part.HasPrintedTuning)
                source.AppendLine("Open-string tuning comes from the score, in string-number order. String 1 need not be the highest pitch on a re-entrant instrument.");
            if (part.RecoveredSourceTiming)
            {
                result.ImportNotice = "Source timing needs review: this part contains a negative note position or a zero-duration non-grace note. Reading uses bounded recovery; exact timing is not established at those positions.";
                source.AppendLine(result.ImportNotice);
            }
            if (frettedPart && part.Capo > 0)
                source.AppendLine("Capo at fret " + part.Capo + ".");
            if (!part.IsGuitar && !part.HasTabClef)
                source.AppendLine("Selected part " + part.Name + ": read its supplied score notes and chord symbols.");

            string currentChord = String.Empty;
            string currentKey = part.OpeningKeySignature;
            string currentDynamic = String.Empty;
            string currentTransposition = String.Empty;
            Dictionary<string, string> activePedals = new Dictionary<string, string>();
            Dictionary<string, string> activeWedges = new Dictionary<string, string>();
            Dictionary<string, string> activeOctaveShifts = new Dictionary<string, string>();
            bool pedalKnown = false;
            List<string> beatLabels = new List<string>();
            double playbackMeasureStart = 0;
            List<int> precedingEndingPasses = new List<int>();
            foreach (Measure measure in part.Measures)
            {
                bool enteringEnding = measure.EndingPasses.Count > 0 &&
                    !measure.EndingPasses.SequenceEqual(precedingEndingPasses);
                var playbackMeasure = new PlaybackMeasure {
                    FirstStep = result.Beats.Count,
                    StartQuarter = playbackMeasureStart,
                    RepeatStart = measure.RepeatStart,
                    RepeatEnd = measure.RepeatEnd,
                    RepeatCount = measure.RepeatCount,
                    Form = measure.Form
                };
                playbackMeasure.EndingPasses.AddRange(measure.EndingPasses);
                List<Position> displayed = new List<Position>();
                foreach (Position candidate in measure.Positions.Values)
                    if (HasWrittenEvent(candidate)) displayed.Add(candidate);
                if (displayed.Count == 0 && measure.RepeatMark.Length > 0)
                    displayed.Add(measure.At(0m));
                Position repeatPosition = measure.RepeatMark == "Repeat ends."
                    ? (displayed.Count > 0 ? displayed[displayed.Count - 1] : null)
                    : (displayed.Count > 0 ? displayed[0] : null);
                foreach (Position position in displayed)
                {
                    if (result.Beats.Count >= MaxDisplayedPositions)
                    {
                        error = Loc.T("This part exceeds the 10,000-position reading limit.");
                        return false;
                    }
                    decimal beat = 1m + position.Quarter * measure.Denominator / 4m;
                    int numberedBeat = (int)Math.Floor(beat);
                    BeatStep step = new BeatStep();
                    if (position.KeyChange.Length > 0) currentKey = position.KeyChange;
                    step.CurrentWrittenKeySignature = currentKey;
                    if (position.DynamicChange.Length > 0) currentDynamic = position.DynamicChange;
                    if (position.TranspositionChange.Length > 0)
                        currentTransposition = position.TranspositionChange;
                    List<string> pedalChanges = new List<string>();
                    foreach (PedalCommand pedal in position.Pedals)
                    {
                        result.PlaybackPedals.Add(new PlaybackPedalEvent {
                            Quarter=playbackMeasureStart+(double)position.Quarter,
                            SourceStaff=pedal.Staff, Number=pedal.Number, Type=pedal.Type });
                        pedalKnown = true;
                        string key = pedal.Staff + "|" + pedal.Number;
                        if (pedal.Type == "start" || pedal.Type == "resume" || pedal.Type == "sostenuto" ||
                            pedal.Type == "change" || (pedal.Type == "continue" && !activePedals.ContainsKey(key)))
                            activePedals[key] = (pedal.Type == "sostenuto" ? "sostenuto" : "sustain") +
                                " pedal held on staff " + pedal.Staff;
                        else if (pedal.Type == "stop" || pedal.Type == "discontinue")
                            activePedals.Remove(key);
                        if (pedal.Type != "continue")
                            pedalChanges.Add(PedalTransition(pedal.Type, pedal.Staff));
                    }
                    step.PedalChange = String.Join("; ", pedalChanges.ToArray());
                    if (pedalKnown)
                    {
                        List<string> activeDescriptions = new List<string>();
                        foreach (string value in activePedals.Values)
                            if (!activeDescriptions.Contains(value)) activeDescriptions.Add(value);
                        activeDescriptions.Sort(StringComparer.Ordinal);
                        step.PedalState = activeDescriptions.Count == 0 ? "pedal released" :
                            String.Join("; ", activeDescriptions.ToArray());
                    }
                    foreach (WedgeCommand wedge in position.Wedges)
                    {
                        if (wedge.Type == "crescendo" || wedge.Type == "diminuendo")
                            activeWedges[wedge.Number] = wedge.Type;
                        else if (wedge.Type == "stop")
                            activeWedges.Remove(wedge.Number);
                    }
                    foreach (OctaveCommand shift in position.OctaveShifts)
                    {
                        string key = shift.Staff + "|" + shift.Number;
                        if (shift.Type == "up" || shift.Type == "down")
                            activeOctaveShifts[key] = "printed octave shift " +
                                shift.Type + ", size " + shift.Size + " on staff " + shift.Staff;
                        else if (shift.Type == "stop")
                            activeOctaveShifts.Remove(key);
                    }
                    List<string> contexts = new List<string>();
                    if (currentKey.Length > 0) contexts.Add("key signature " + currentKey);
                    if (currentDynamic.Length > 0) contexts.Add("last written dynamic " + currentDynamic);
                    foreach (string wedge in activeWedges.Values)
                        contexts.Add(wedge + " hairpin in progress");
                    foreach (string octaveShift in activeOctaveShifts.Values)
                        contexts.Add(octaveShift + " in progress");
                    if (currentTransposition.Length > 0)
                        contexts.Add("instrument " + currentTransposition);
                    step.NotationContext = String.Join("; ", contexts.ToArray());
                    if(measure.MeterSupplied){step.WrittenMeterNumerator=measure.Numerator;step.WrittenMeterDenominator=measure.Denominator;}
                    step.PlaybackQuarter=playbackMeasureStart+(double)position.Quarter;
                    step.PlaybackNotes.AddRange(position.PlaybackNotes);
                    step.PlaybackRests.AddRange(position.PlaybackRests);
                    if(position.TempoBpm>0)result.PlaybackTempos.Add(new PlaybackTempo { Quarter=step.PlaybackQuarter,Bpm=position.TempoBpm });
                    step.Bar = measure.Number;
                    step.Beat = Math.Max(1, numberedBeat);
                    step.Section = measure.Section;
                    step.IsChange = position.NamedChord.Length > 0 &&
                        !String.Equals(currentChord, position.NamedChord,
                                       StringComparison.OrdinalIgnoreCase);
                    if (position.NamedChord.Length > 0)
                        currentChord = position.NamedChord == "N.C."
                            ? String.Empty : position.NamedChord;
                    step.ChordName = currentChord;
                    step.Frets = (int[])position.Frets.Clone();
                    step.LyricCue = position.LyricCue;
                    step.LyricIsVocal = part.IsVocal;
                    if (position.Lyrics.Count > 0)
                        step.LyricText = String.Join(Environment.NewLine, position.Lyrics.ToArray());
                    step.LyricSyllables.AddRange(position.LyricSyllables);

                    List<string> events = new List<string>();
                    if (enteringEnding && displayed.Count > 0 && position == displayed[0])
                        events.Add(measure.EndingPasses.Count == 1 && measure.EndingPasses[0] == 1 ?
                            "First ending" : measure.EndingPasses.Count == 1 && measure.EndingPasses[0] == 2 ?
                            "Second ending" : "Alternate ending for pass" +
                            (measure.EndingPasses.Count == 1 ? " " : "es ") +
                            String.Join(", ", measure.EndingPasses));
                    if (position.NamedChord == "N.C.")
                        events.Add("No chord marked now");
                    else if (position.NamedChord.Length > 0)
                        events.Add((step.IsChange ? "Change to " : "Printed chord ") + position.NamedChord);
                    if (position.Notes.Count > 0)
                        events.Add("Notes: " + String.Join("; ", position.Notes.ToArray()));
                    if (position.IsRest)
                        events.Add(position.RestDuration > 0
                            ? position.PlaybackRests.Count>0?StaffNotation.WrittenDuration(position.PlaybackRests[0]):StaffNotation.NumericDuration((double)position.RestDuration)
                            : "Rest");
                    if (position.Notes.Count == 0 && !position.IsRest && position.NamedChord.Length == 0 &&
                             HasWrittenFingering(position))
                        events.Add("Written fingering diagram");
                    if (position.TempoBpm > 0)
                        events.Add("Tempo " + position.TempoBpm.ToString("0.##", CultureInfo.InvariantCulture) + " beats per minute");
                    if (position.LyricCue.Length > 0 && position.Notes.Count == 0)
                        events.Add(part.IsVocal ? "Printed lyric cue" : "Text attached beneath notation");
                    if (position.Instructions.Count > 0)
                        events.Add("Written instruction: " + String.Join("; ", position.Instructions.ToArray()));
                    if (position == repeatPosition)
                        events.Add(measure.RepeatMark.TrimEnd('.'));
                    step.SpokenText = "Bar " + measure.Number + ", " + BeatLabel(beat) +
                        ": " + String.Join(". ", events.ToArray()) + ".";
                    step.Detail = step.SpokenText;
                    source.AppendLine(step.Detail);
                    foreach (string words in position.Lyrics)
                        source.AppendLine((part.IsVocal ? "Printed lyrics" : "Text attached beneath notes") +
                            " at bar " + measure.Number + ", " +
                            BeatLabel(beat) + ": " + words);
                    result.Beats.Add(step);
                    beatLabels.Add(BeatLabel(beat));
                }
                playbackMeasureStart+=(double)measure.EndQuarter;
                result.PlaybackEndQuarter=playbackMeasureStart;
                playbackMeasure.AfterStep = result.Beats.Count;
                playbackMeasure.EndQuarter = playbackMeasureStart;
                result.PlaybackMeasures.Add(playbackMeasure);
                precedingEndingPasses = measure.EndingPasses;
            }
            if (result.Beats.Count == 0)
            {
                error = Loc.T("The selected MusicXML part has no readable beats.");
                return false;
            }
            for (int i = 1; i < result.Beats.Count; i++)
            {
                BeatStep coming = result.Beats[i];
                if (!coming.IsChange || coming.ChordName.Length == 0) continue;
                BeatStep before = result.Beats[i - 1];
                string headsUp = " Next change: " + coming.ChordName + " at bar " +
                    coming.Bar + ", " + beatLabels[i] + ".";
                before.SpokenText += headsUp;
                before.Detail += headsUp;
            }
            string nextChord = String.Empty;
            for (int i = result.Beats.Count - 1; i >= 0; i--)
            {
                result.Beats[i].NextChordName = nextChord;
                if (result.Beats[i].IsChange)
                    nextChord = result.Beats[i].ChordName;
            }
            result.SourceText = source.ToString();
            if (part.UnpitchedNoteCount > 0)
                result.PercussionDetailSummary = PercussionInventory(part, result);
            LyricWordContextBuilder.Apply(result);
            chart = result;
            error = String.Format(Loc.T("Loaded {0} beat positions from {1}."), result.Beats.Count, part.Name);
            return true;
        }

        private static bool HasWrittenEvent(Position position)
        {
            return position.Notes.Count > 0 || position.IsRest ||
                position.NamedChord.Length > 0 || position.TempoBpm > 0 ||
                position.LyricCue.Length > 0 || position.Instructions.Count > 0 ||
                HasWrittenFingering(position);
        }

        private static bool HasWrittenFingering(Position position)
        {
            foreach (int fret in position.Frets)
                if (fret >= 0) return true;
            return false;
        }

        private static string WrittenItemDuration(XmlNode item,double duration,bool rest,bool announceTuplet)
        {
            string type=Inner(Child(item,"type"));
            int dots=item.SelectNodes("*[local-name()='dot']").Count;
            XmlNode time=Child(item,"time-modification");
            int actual=Number(Inner(Child(time,"actual-notes")),1);
            int normal=Number(Inner(Child(time,"normal-notes")),1);
            string name=StaffNotation.WrittenDurationName(type,dots,actual,normal,rest,announceTuplet);
            return name.Length>0?name:StaffNotation.NumericDuration(duration);
        }

        private static string BeatLabel(decimal value)
        {
            int whole = (int)Math.Floor(value);
            decimal fraction = value - whole;
            if (fraction == 0m) return "beat " + whole;
            if (fraction == 0.5m) return "beat " + whole + " and";
            if (fraction == 0.25m) return "beat " + whole + " e";
            if (fraction == 0.75m) return "beat " + whole + " a";
            return "beat " + Math.Round(value, 3).ToString("0.###", CultureInfo.InvariantCulture);
        }

        private static string ChordName(XmlNode harmony)
        {
            XmlNode kind = Child(harmony, "kind");
            string kindName = Inner(kind);
            string text = Attribute(kind, "text");
            if (kindName == "none") return "N.C.";
            XmlNode root = Child(harmony, "root");
            string letter = Inner(Child(root, "root-step"));
            if (letter.Length == 0) return String.Empty;
            string name = Short(letter, 3) +
                Accidental(Number(Inner(Child(root, "root-alter")), 0));
            if (text.Length > 0)
                name += Short(text, 20);
            else
                name += KindSuffix(kindName);
            XmlNode bass = Child(harmony, "bass");
            string bassLetter = Inner(Child(bass, "bass-step"));
            if (bassLetter.Length > 0)
                name += "/" + Short(bassLetter, 3) +
                    Accidental(Number(Inner(Child(bass, "bass-alter")), 0));
            return Short(name, 48);
        }

        private static string KindSuffix(string name)
        {
            switch (name)
            {
                case "major": return String.Empty;
                case "minor": return "m";
                case "dominant": return "7";
                case "major-seventh": return "maj7";
                case "minor-seventh": return "m7";
                case "diminished": return "dim";
                case "diminished-seventh": return "dim7";
                case "half-diminished": return "m7b5";
                case "augmented": return "aug";
                case "suspended-fourth": return "sus4";
                case "suspended-second": return "sus2";
                case "power": return "5";
                case "major-sixth": return "6";
                case "minor-sixth": return "m6";
                case "dominant-ninth": return "9";
                case "major-ninth": return "maj9";
                case "minor-ninth": return "m9";
                default: return name.Length == 0 ? String.Empty :
                    " " + Short(name.Replace('-', ' '), 24);
            }
        }

        private static void ReadFrame(XmlNode harmony, ref int[] frets)
        {
            XmlNode frame = Child(harmony, "frame");
            foreach (XmlNode frameNote in Children(frame, "frame-note"))
            {
                int stringNumber = Number(Inner(Child(frameNote, "string")), 0);
                int fret = Number(Inner(Child(frameNote, "fret")), -1);
                if (stringNumber >= 1 && stringNumber <= 128 && fret >= 0) {
                    if(frets.Length<stringNumber){int prior=frets.Length;Array.Resize(ref frets,stringNumber);for(int n=prior;n<frets.Length;n++)frets[n]=-1;}
                    frets[stringNumber - 1] = fret;
                }
            }
        }

        private static bool KnownDirection(string name)
        {
            return new[]{"words","pedal","wedge","dynamics","metronome","octave-shift","rehearsal"}.Contains(name);
        }
        private static bool IsUnmappedNotationLeaf(XmlNode node)
        {
            if(new[]{"technical","articulations","ornaments","dynamics","string","fret","tied","actual-notes","normal-notes","normal-type","normal-dot"}.Contains(node.LocalName))return false;
            foreach(XmlNode child in node.ChildNodes)if(child.NodeType==XmlNodeType.Element)return false;
            return true;
        }
        private static string ReadableSourceMark(XmlNode node)
        {
            var fields=new List<string>();
            if(node.Attributes!=null)foreach(XmlAttribute attr in node.Attributes)
                if(!new[]{"default-x","default-y","relative-x","relative-y","font-family","font-size","color","id"}.Contains(attr.LocalName))fields.Add(attr.LocalName.Replace('-',' ')+" "+attr.Value);
            string text=Inner(node);if(text.Length>0)fields.Add(text);
            return "Source notation "+node.LocalName.Replace('-',' ')+(fields.Count>0?": "+String.Join(", ",fields.ToArray()):String.Empty);
        }

        private static int Pitch(string step, int alter, int octave)
        {
            int semitone;
            switch (step.ToUpperInvariant())
            {
                case "C": semitone = 0; break;
                case "D": semitone = 2; break;
                case "E": semitone = 4; break;
                case "F": semitone = 5; break;
                case "G": semitone = 7; break;
                case "A": semitone = 9; break;
                case "B": semitone = 11; break;
                default: return -1;
            }
            int midi = (octave + 1) * 12 + semitone + alter;
            return midi >= 0 && midi <= 127 ? midi : -1;
        }

        private static string PitchName(XmlNode pitch)
        {
            string step = Inner(Child(pitch, "step"));
            if (step.Length == 0) return String.Empty;
            string accidental = Accidental(Number(Inner(Child(pitch, "alter")), 0));
            string octave = Inner(Child(pitch, "octave"));
            return Short(step + accidental + octave, 12);
        }

        private static string PitchNameFromUnpitched(XmlNode unpitched)
        {
            string step = Inner(Child(unpitched, "display-step"));
            string octave = Inner(Child(unpitched, "display-octave"));
            return step.Length == 0 ? String.Empty : Short(step + octave, 12);
        }

        private static string InstrumentIdentity(XmlNode scoreInstrument)
        {
            string name = Short(Inner(Child(scoreInstrument, "instrument-name")), 80);
            string sound = Inner(Child(scoreInstrument, "instrument-sound"));
            if (sound.StartsWith("voice.", StringComparison.OrdinalIgnoreCase) &&
                name.Length > 0 && name.IndexOf("voice", StringComparison.OrdinalIgnoreCase) < 0)
                return Short(name + " voice", 80);
            return name;
        }

        private static bool IsVocalPart(string partName, XmlNode scoreInstrument)
        {
            string sound = Inner(Child(scoreInstrument, "instrument-sound"));
            if (sound.StartsWith("voice.", StringComparison.OrdinalIgnoreCase)) return true;
            string name = FirstNonEmpty(Inner(Child(scoreInstrument, "instrument-name")),
                partName).Trim().ToLowerInvariant();
            return name == "voice" || name == "vocals" || name == "vocal" ||
                name == "choir" || name == "chorus" || name == "soprano" ||
                name == "mezzo-soprano" || name == "alto" || name == "tenor" ||
                name == "baritone" || name == "bass voice";
        }

        private static string LyricWords(XmlNode lyric)
        {
            StringBuilder result = new StringBuilder();
            foreach (XmlNode child in lyric.ChildNodes)
            {
                if (child.NodeType != XmlNodeType.Element) continue;
                if (child.LocalName == "text") result.Append(Inner(child));
                else if (child.LocalName == "elision")
                    result.Append(Inner(child).Length > 0 ? Inner(child) : " ");
            }
            return result.ToString().Trim();
        }

        private static int CountChildren(XmlNode parent, string name)
        {
            int count = 0;
            foreach (XmlNode ignored in Children(parent, name)) count++;
            return count;
        }

        private static double BeatUnitQuarterFactor(string unit, int dots)
        {
            double factor;
            switch (unit)
            {
                case "whole": factor = 4; break;
                case "half": factor = 2; break;
                case "quarter": factor = 1; break;
                case "eighth": factor = .5; break;
                case "16th": factor = .25; break;
                case "32nd": factor = .125; break;
                case "64th": factor = .0625; break;
                case "128th": factor = .03125; break;
                default: return 0;
            }
            double fraction = factor;
            for (int i = 0; i < Math.Min(4, dots); i++)
            {
                fraction /= 2;
                factor += fraction;
            }
            return factor;
        }

        private static string TupletDescription(XmlNode tuplet, XmlNode note)
        {
            string type = Attribute(tuplet, "type");
            if (type == "stop") return "tuplet ends";
            if (type != "start") return "written tuplet " + Short(type, 20);
            XmlNode time = Child(note, "time-modification");
            int actual = Number(Inner(Child(time, "actual-notes")), 0);
            int normal = Number(Inner(Child(time, "normal-notes")), 0);
            return actual > 0 && normal > 0 ?
                "tuplet begins, " + actual + " notes in the time of " + normal :
                "tuplet begins; ratio not supplied";
        }

        private static string KeySignatureName(XmlNode key)
        {
            int fifths;
            if (!Int32.TryParse(Inner(Child(key, "fifths")), out fifths) ||
                fifths < -7 || fifths > 7)
                return "custom key signature; details not interpreted";
            string mode = Inner(Child(key, "mode")).Trim().ToLowerInvariant();
            return mode == "major" || mode == "minor" ? MusicReadingHelp.MajorOrMinorKey(fifths, mode == "minor") :
                fifths == 0 ? "no sharps or flats" :
                Math.Abs(fifths) + (fifths < 0 ? " flats" : " sharps");
        }

        private static string ClefName(string sign, string line)
        {
            if (sign == "G" && line == "2") return "treble clef";
            if (sign == "F" && line == "4") return "bass clef";
            if (sign == "C" && line == "3") return "alto clef";
            if (sign == "C" && line == "4") return "tenor clef";
            if (sign == "percussion") return "percussion clef";
            if (sign == "TAB") return "tablature clef";
            return "clef " + Short(sign, 20) + ", line " + Short(line, 10);
        }

        private static string PedalTransition(string type, string staff)
        {
            string where = " on staff " + Short(staff, 12);
            switch (type)
            {
                case "start": case "resume": return "Sustain pedal down" + where;
                case "sostenuto": return "Sostenuto pedal down" + where;
                case "stop": case "discontinue": return "Sustain pedal released" + where;
                case "change": return "Sustain pedal change, release and press again" + where;
                case "continue": return "Sustain pedal continues" + where;
                default: return "Pedal symbol " + Short(type, 24) + where;
            }
        }

        private static string WedgeTransition(string type)
        {
            switch (type)
            {
                case "crescendo": return "Crescendo hairpin begins";
                case "diminuendo": return "Diminuendo hairpin begins";
                case "stop": return "Hairpin ends";
                default: return "Hairpin mark " + Short(type, 24);
            }
        }

        private static string DynamicName(XmlNode mark)
        {
            string name = mark.LocalName;
            if (name == "other-dynamics") return Short(Inner(mark), 40);
            switch (name)
            {
                case "p": case "pp": case "ppp": case "pppp": case "ppppp": case "pppppp":
                case "f": case "ff": case "fff": case "ffff": case "fffff": case "ffffff":
                case "mp": case "mf": case "sf": case "sfp": case "sfpp": case "sfz":
                case "sffz": case "fp": case "fz": case "rf": case "rfz": case "pf":
                case "n": return name;
                default: return "written dynamic " + Short(name, 24);
            }
        }

        private static string Accidental(int alteration)
        {
            if (alteration == -2) return "bb";
            if (alteration == -1) return "b";
            if (alteration == 1) return "#";
            if (alteration == 2) return "##";
            return String.Empty;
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

        private static XmlNode FindDescendant(XmlNode parent, string name)
        {
            if (parent == null) return null;
            foreach (XmlNode child in parent.ChildNodes)
            {
                if (child.NodeType != XmlNodeType.Element) continue;
                if (child.LocalName == name) return child;
                XmlNode found = FindDescendant(child, name);
                if (found != null) return found;
            }
            return null;
        }

        private static string Inner(XmlNode node)
        {
            return node == null ? String.Empty : (node.InnerText ?? String.Empty).Trim();
        }

        private static string Attribute(XmlNode node, string name)
        {
            if (node == null || node.Attributes == null) return String.Empty;
            XmlAttribute attribute = node.Attributes[name];
            return attribute == null ? String.Empty : attribute.Value.Trim();
        }

        private static List<int> ParseEndingNumbers(string value)
        {
            var result = new List<int>();
            foreach (string token in (value ?? String.Empty).Split(
                new char[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] range = token.Split('-');
                int first, last;
                if (!Int32.TryParse(range[0], NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out first)) continue;
                last = first;
                if (range.Length == 2 && !Int32.TryParse(range[1],
                    NumberStyles.Integer, CultureInfo.InvariantCulture, out last))
                    continue;
                if (first < 1 || last < first || last > 16) continue;
                for (int number = first; number <= last; number++)
                    if (!result.Contains(number)) result.Add(number);
            }
            return result;
        }

        private static int Number(string value, int fallback)
        {
            int number;
            return Int32.TryParse(value, NumberStyles.Integer,
                                  CultureInfo.InvariantCulture, out number)
                ? number : fallback;
        }

        private static string FirstNonEmpty(params string[] values)
        {
            foreach (string value in values)
                if (!String.IsNullOrWhiteSpace(value)) return value.Trim();
            return String.Empty;
        }

        private static string Short(string value, int maximum)
        {
            if (String.IsNullOrEmpty(value)) return String.Empty;
            value = value.Trim();
            return value.Length <= maximum ? value : value.Substring(0, maximum);
        }
    }
}

