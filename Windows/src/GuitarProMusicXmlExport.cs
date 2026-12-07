using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace AccessibleGuitarTabReader
{
    internal static class GuitarProMusicXmlExport
    {
        internal static string FindMuseScore()
        {
            var folders = new[] {
                Environment.GetEnvironmentVariable("ProgramW6432"),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs")
            };
            return folders.Where(p => !String.IsNullOrEmpty(p))
                .Select(p => Path.Combine(p, @"MuseScore 4\bin\MuseScore4.exe"))
                .FirstOrDefault(File.Exists);
        }

        internal static void Export(string converter, string source, string destination)
        {
            var directory = Path.Combine(Path.GetTempPath(), "SpeakTab-MusicXML-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string temporary = destination + ".writing-" + Guid.NewGuid().ToString("N");
            try
            {
                string staged = Path.Combine(directory, "export.musicxml");
                using (var process = Process.Start(new ProcessStartInfo {
                    FileName = converter, Arguments = "-o \"" + staged + "\" \"" + source + "\"",
                    WorkingDirectory = directory, UseShellExecute = false, CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                }))
                {
                    if (process == null) throw new IOException("MuseScore Studio could not start.");
                    if (!process.WaitForExit(90000))
                    {
                        try { process.Kill(); }
                        catch (InvalidOperationException) { }
                        throw new IOException("The MusicXML conversion took too long.");
                    }
                    if (process.ExitCode != 0 || !File.Exists(staged))
                        throw new IOException("MuseScore Studio could not convert this Guitar Pro file.");
                }
                BeatChart chart;
                string error;
                if (!MusicXmlLoader.TryImport(staged, out chart, out error))
                    throw new IOException("SpeakTab could not reopen the converted MusicXML. " + error);
                var document = new XmlDocument { XmlResolver = null };
                using (var reader = XmlReader.Create(staged, new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore, XmlResolver = null }))
                    document.Load(reader);
                if (document.SelectSingleNode("//note/pitch | //note/unpitched | //note/rest") == null)
                    throw new IOException("The converted score did not contain readable music.");
                if (document.SelectSingleNode("//clef/sign[normalize-space(.)='TAB']") != null)
                    throw new IOException("This score still uses a tablature staff after conversion. Switch that track to standard notation in the source and try again.");
                File.Copy(staged, temporary);
                if (File.Exists(destination)) File.Replace(temporary, destination, null);
                else File.Move(temporary, destination);
            }
            finally
            {
                if (File.Exists(temporary)) File.Delete(temporary);
                try { Directory.Delete(directory, true); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }

    public partial class ReaderForm
    {
        private bool guitarProExportRunning;

        private async Task ExportOpenGuitarProAsMusicXml()
        {
            if (guitarProExportRunning) { AnnounceReaderStatus(Loc.T("Guitar Pro export is already running.")); return; }
            string source = new[] { currentPath, savedOriginalScorePath, OriginalScoreForParts(currentPath, savedSourceExtension) }
                .FirstOrDefault(path => !String.IsNullOrEmpty(path) && IsGuitarProPath(path) && File.Exists(path));
            if (source == null)
            {
                using (var choose = new OpenFileDialog {
                    Title = Loc.T("Choose a Guitar Pro score to export as MusicXML"),
                    Filter = "Guitar Pro scores|*.gp;*.gpx;*.gp5;*.gp4;*.gp3",
                    CheckFileExists = true, RestoreDirectory = true
                })
                {
                    if (choose.ShowDialog(this) != DialogResult.OK) return;
                    source = choose.FileName;
                }
            }
            string converter = GuitarProMusicXmlExport.FindMuseScore();
            if (converter == null)
            {
                using (var locate = new OpenFileDialog {
                    Title = Loc.T("Locate MuseScore Studio 4 for MusicXML export"), FileName = "MuseScore4.exe",
                    Filter = "MuseScore Studio 4|MuseScore4.exe", CheckFileExists = true, RestoreDirectory = true
                })
                {
                    if (locate.ShowDialog(this) != DialogResult.OK) return;
                    if (!Path.GetFileName(locate.FileName).Equals("MuseScore4.exe", StringComparison.OrdinalIgnoreCase)) return;
                    converter = locate.FileName;
                }
            }
            string output;
            using (var save = new SaveFileDialog {
                Title = Loc.T("Export Guitar Pro as MusicXML"), Filter = "MusicXML score|*.musicxml",
                DefaultExt = "musicxml", AddExtension = true, RestoreDirectory = true,
                FileName = Path.GetFileNameWithoutExtension(source) + ".musicxml",
                InitialDirectory = Path.GetDirectoryName(source)
            })
            {
                if (save.ShowDialog(this) != DialogResult.OK) return;
                output = save.FileName;
            }
            if (!Path.GetExtension(output).Equals(".musicxml", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, Loc.T("Use a .musicxml filename for the exported score."), Loc.T("Export Guitar Pro as MusicXML"));
                return;
            }
            guitarProExportRunning = true;
            try
            {
                AnnounceReaderStatus(Loc.T("Exporting the Guitar Pro score as MusicXML."));
                await Task.Run(() => GuitarProMusicXmlExport.Export(converter, source, output));
                if (IsDisposed || Disposing) return;
                AnnounceReaderStatus(Loc.T("MusicXML saved to ") + output);
                if (MessageBox.Show(this, Loc.T("MusicXML saved. Open the exported score in SpeakTab?"),
                    Loc.T("Export Guitar Pro as MusicXML"), MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    OpenPath(output);
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, ex.Message, Loc.T("Export Guitar Pro as MusicXML"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { guitarProExportRunning = false; }
        }
    }
}
