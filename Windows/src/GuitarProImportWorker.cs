using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace AccessibleGuitarTabReader
{
    // Small, bounded preview returned by the isolated importer before the
    // reader offers a choice of instrument part.
    public sealed class GuitarProSongChoices
    {
        public string Title = String.Empty;
        public string Artist = String.Empty;
        public string Format = String.Empty;
        public int MeasureCount;
        public List<GuitarProPartChoice> Parts = new List<GuitarProPartChoice>();
    }

    public sealed class GuitarProPartChoice
    {
        public int Number;
        public string Name = String.Empty;
        public bool IsSixStringGuitar;
        public bool IsReadablePart;
        public int EventCount;
        public int StringCount;
        public int StaffCount;
        public int FirstSoundingBar;
        public int SoundingPositions;
        public int NamedChordCount;
    }

    // A Guitar Pro importer runs in another copy of this EXE. A damaged score
    // cannot block the reading window indefinitely, and the parent can stop it.
    internal static class GuitarProImportWorker
    {
        private const string Signature = "AccessibleGuitarReaderGP9";
        private const string InspectionSignature = "AccessibleGuitarReaderGPInspect2";
        private const int MaxBeats = 10000;
        private const int MaxResultBytes = 32 * 1024 * 1024;
        private const int MaxInspectionBytes = 256 * 1024;
        private const int WorkerTimeoutMilliseconds = 20000;

        public static bool IsWorkerCommand(string[] args)
        {
            return args != null && (args.Length == 3 || args.Length == 4) &&
                   args[0] == "--guitar-pro-import";
        }

        public static bool IsInspectionCommand(string[] args)
        {
            return args != null && args.Length == 3 &&
                   args[0] == "--guitar-pro-inspect";
        }

        public static void Run(string scorePath, string outputPath)
        {
            Run(scorePath, outputPath, 0);
        }

        public static void Run(string scorePath, string outputPath, int trackNumber)
        {
            BeatChart chart = null;
            string error;
            try
            {
                if (!GuitarProLoader.TryParseChart(scorePath, trackNumber,
                                                   out chart, out error))
                    chart = null;
            }
            catch (Exception exception)
            {
                error = String.Format(Loc.T("Could not import this Guitar Pro score: {0}"), exception.Message);
            }
            WriteResult(outputPath, chart, error);
        }

        public static void RunInspection(string scorePath, string outputPath)
        {
            GuitarProSongChoices choices = null;
            string error = String.Empty;
            try
            {
                GuitarProSong song;
                if (GuitarProLoader.TryParse(scorePath, out song, out error))
                    choices = Summarize(song);
            }
            catch (Exception exception)
            {
                error = String.Format(Loc.T("Could not inspect the Guitar Pro score: {0}"), exception.Message);
            }
            WriteInspection(outputPath, choices, error);
        }

        public static bool TryImport(string scorePath, out BeatChart chart,
                                     out string error)
        {
            return TryImport(scorePath, 0, out chart, out error);
        }

        public static bool TryImport(string scorePath, int trackNumber,
                                     out BeatChart chart, out string error)
        {
            chart = null;
            error = String.Empty;
            if (trackNumber < 0 || trackNumber > 64)
            {
                error = Loc.T("Choose a guitar part from this score.");
                return false;
            }
            string output = Path.GetTempFileName();
            try
            {
                string arguments = "--guitar-pro-import \"" + scorePath +
                    "\" \"" + output + "\" " + trackNumber;
                if (!RunChild(arguments, out error)) return false;
                return TryReadResult(output, out chart, out error);
            }
            catch (Exception exception)
            {
                error = String.Format(Loc.T("Could not start the Guitar Pro importer: {0}"), exception.Message);
                return false;
            }
            finally
            {
                try { File.Delete(output); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }

        public static bool TryInspect(string scorePath,
                                      out GuitarProSongChoices choices,
                                      out string error)
        {
            choices = null;
            error = String.Empty;
            string output = Path.GetTempFileName();
            try
            {
                string arguments = "--guitar-pro-inspect \"" + scorePath +
                    "\" \"" + output + "\"";
                if (!RunChild(arguments, out error)) return false;
                return TryReadInspection(output, out choices, out error);
            }
            catch (Exception exception)
            {
error = String.Format(Loc.T("Could not inspect the Guitar Pro score: {0}"), exception.Message);
                return false;
            }
            finally
            {
                try { File.Delete(output); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }

        private static bool RunChild(string arguments, out string error)
        {
            error = String.Empty;
            ProcessStartInfo start = new ProcessStartInfo();
            start.FileName = System.Windows.Forms.Application.ExecutablePath;
            start.Arguments = arguments;
            start.UseShellExecute = false;
            start.CreateNoWindow = true;
            start.WindowStyle = ProcessWindowStyle.Hidden;
            using (Process process = Process.Start(start))
            {
                if (process == null)
                {
                    error = Loc.T("The Guitar Pro importer could not start.");
                    return false;
                }
                if (!process.WaitForExit(WorkerTimeoutMilliseconds))
                {
                    try { process.Kill(); }
                    catch (InvalidOperationException) { }
                    error = Loc.T("This Guitar Pro file took more than 20 seconds to read. The import was stopped; the app is still ready.");
                    return false;
                }
                if (process.ExitCode != 0)
                {
                    error = Loc.T("The Guitar Pro importer stopped unexpectedly. Try another file or a different Guitar Pro version.");
                    return false;
                }
            }
            return true;
        }

        private static GuitarProSongChoices Summarize(GuitarProSong song)
        {
            GuitarProSongChoices result = new GuitarProSongChoices();
            result.Title = song.Title;
            result.Artist = song.Artist;
            result.Format = song.Format;
            result.MeasureCount = song.MeasureCount;
            foreach (GuitarProTrack track in song.Tracks)
            {
                GuitarProPartChoice part = new GuitarProPartChoice();
                part.Number = track.Number;
                part.Name = track.Name;
                part.IsReadablePart = track.Measures.Any(m => m.Beats.Count > 0);
                part.EventCount = track.Measures.Sum(m => m.Beats.Count);
                part.StringCount = track.IsStringed && !track.IsPercussion ? track.StringCount : 0;
                part.StaffCount = track.StaffCount;
                part.IsSixStringGuitar = track.IsStringed &&
                    !track.IsPercussion && track.StringCount == 6;
                foreach (GuitarProMeasure measure in track.Measures)
                    foreach (GuitarProBeat beat in measure.Beats)
                    {
                        if (beat.ChordName.Length > 0)
                            part.NamedChordCount++;
                        if (beat.Notes.Count > 0)
                        {
                            part.SoundingPositions++;
                            if (part.FirstSoundingBar == 0)
                                part.FirstSoundingBar = measure.Number;
                        }
                    }
                result.Parts.Add(part);
            }
            return result;
        }

        private static void WriteInspection(string path,
                                            GuitarProSongChoices choices,
                                            string error)
        {
            using (BinaryWriter writer = new BinaryWriter(File.Create(path),
                                                           Encoding.UTF8))
            {
                writer.Write(InspectionSignature);
                writer.Write(choices != null);
                if (choices == null)
                {
                    writer.Write(error ?? "The score could not be inspected.");
                    return;
                }
                writer.Write(choices.Title ?? String.Empty);
                writer.Write(choices.Artist ?? String.Empty);
                writer.Write(choices.Format ?? String.Empty);
                writer.Write(choices.MeasureCount);
                writer.Write(choices.Parts.Count);
                foreach (GuitarProPartChoice part in choices.Parts)
                {
                    writer.Write(part.Number);
                    writer.Write(part.Name ?? String.Empty);
                    writer.Write(part.IsSixStringGuitar);
                    writer.Write(part.IsReadablePart);
                    writer.Write(part.EventCount);
                    writer.Write(part.StringCount);
                    writer.Write(part.StaffCount);
                    writer.Write(part.FirstSoundingBar);
                    writer.Write(part.SoundingPositions);
                    writer.Write(part.NamedChordCount);
                }
            }
        }

        private static bool TryReadInspection(string path,
                                               out GuitarProSongChoices choices,
                                               out string error)
        {
            choices = null;
            error = String.Empty;
            try
            {
                FileInfo info = new FileInfo(path);
                if (!info.Exists || info.Length == 0 ||
                    info.Length > MaxInspectionBytes)
                    throw new InvalidDataException(Loc.T("The importer did not return a readable part list."));
                using (BinaryReader reader = new BinaryReader(File.OpenRead(path),
                                                               Encoding.UTF8))
                {
                    if (reader.ReadString() != InspectionSignature)
                        throw new InvalidDataException(Loc.T("The importer returned an invalid part list."));
                    if (!reader.ReadBoolean())
                    {
                        error = reader.ReadString();
                        return false;
                    }
                    GuitarProSongChoices result = new GuitarProSongChoices();
                    result.Title = reader.ReadString();
                    result.Artist = reader.ReadString();
                    result.Format = reader.ReadString();
                    result.MeasureCount = reader.ReadInt32();
                    int count = reader.ReadInt32();
                    if (count < 1 || count > 64)
                        throw new InvalidDataException(Loc.T("The score has an invalid part count."));
                    for (int i = 0; i < count; i++)
                    {
                        GuitarProPartChoice part = new GuitarProPartChoice();
                        part.Number = reader.ReadInt32();
                        part.Name = reader.ReadString();
                        part.IsSixStringGuitar = reader.ReadBoolean();
                        part.IsReadablePart = reader.ReadBoolean();
                        part.EventCount = reader.ReadInt32();
                        part.StringCount = reader.ReadInt32();
                        part.StaffCount = reader.ReadInt32();
                        part.FirstSoundingBar = reader.ReadInt32();
                        part.SoundingPositions = reader.ReadInt32();
                        part.NamedChordCount = reader.ReadInt32();
                        result.Parts.Add(part);
                    }
                    choices = result;
                    return true;
                }
            }
            catch (Exception exception)
            {
error = String.Format(Loc.T("Could not read the Guitar Pro part list: {0}"), exception.Message);
                return false;
            }
        }

        private static void WriteResult(string path, BeatChart chart, string error)
        {
            using (BinaryWriter writer = new BinaryWriter(File.Create(path), Encoding.UTF8))
            {
                writer.Write(Signature);
                writer.Write(chart != null);
                if (chart == null)
                {
                    writer.Write(error ?? "The score could not be read.");
                    return;
                }
                if (chart.Beats.Count > MaxBeats)
                    throw new InvalidDataException(Loc.T("The score has more than 10,000 beat positions."));
                using (var text = new StringWriter())
                {
                    new XmlSerializer(typeof(BeatChart)).Serialize(text, chart);
                    byte[] bytes = Encoding.UTF8.GetBytes(text.ToString());
                    if (bytes.Length > MaxResultBytes) throw new InvalidDataException(Loc.T("The imported reading exceeds transfer capacity; no partial reading was returned."));
                    writer.Write(bytes.Length);
                    writer.Write(bytes);
                }
            }
        }

        private static bool TryReadResult(string path, out BeatChart chart,
                                          out string error)
        {
            chart = null;
            error = String.Empty;
            try
            {
                FileInfo info = new FileInfo(path);
                if (!info.Exists || info.Length == 0 || info.Length > MaxResultBytes)
                {
                    error = Loc.T("The Guitar Pro importer did not return a readable result.");
                    return false;
                }
                using (BinaryReader reader = new BinaryReader(File.OpenRead(path), Encoding.UTF8))
                {
                    if (reader.ReadString() != Signature)
                        throw new InvalidDataException(Loc.T("The Guitar Pro importer returned an invalid result."));
                    if (!reader.ReadBoolean())
                    {
                        error = reader.ReadString();
                        return false;
                    }
                    int length = reader.ReadInt32();
                    if (length < 1 || length > MaxResultBytes || length > reader.BaseStream.Length - reader.BaseStream.Position)
                        throw new InvalidDataException(Loc.T("The score transfer has an invalid length."));
                    BeatChart result;
                    using (var input = new StringReader(Encoding.UTF8.GetString(reader.ReadBytes(length))))
                    using (var xml = XmlReader.Create(input, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = MaxResultBytes }))
                        result = (BeatChart)new XmlSerializer(typeof(BeatChart)).Deserialize(xml);
                    if (result == null || result.Beats == null || result.Beats.Count < 1 || result.Beats.Count > MaxBeats)
                        throw new InvalidDataException(Loc.T("The score transfer has an invalid event count."));
                    chart = result;
                    return true;
                }
            }
            catch (Exception exception)
            {
                error = String.Format(Loc.T("Could not read the Guitar Pro import: {0}"), exception.Message);
                return false;
            }
        }
    }
}
