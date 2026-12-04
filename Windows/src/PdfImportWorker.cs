using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace AccessibleGuitarTabReader
{
    // PDF extraction runs outside the reading window so a difficult PDF
    // cannot leave the Windows controls unresponsive.
    internal static class PdfImportWorker
    {
        private const string Signature = "AccessibleGuitarReaderPDF1";

        public static bool IsWorkerCommand(string[] args)
        {
            return args != null && args.Length == 3 && args[0] == "--pdf-import";
        }

        public static void Run(string pdfPath, string outputPath)
        {
            string content, error;
            bool success;
            try { success = PdfTextLoader.TryExtract(pdfPath, out content, out error); }
            catch (Exception exception)
            {
                success = false;
                content = String.Empty;
                error = String.Format(Loc.T("Could not read this PDF: {0}"), exception.Message);
            }
            using (BinaryWriter writer = new BinaryWriter(File.Create(outputPath), Encoding.UTF8))
            {
                writer.Write(Signature);
                writer.Write(success);
                writer.Write(success ? content : error);
            }
        }

        public static bool TryImport(string pdfPath, out string content, out string error)
        {
            content = String.Empty;
            error = String.Empty;
            string output = Path.GetTempFileName();
            try
            {
                ProcessStartInfo start = new ProcessStartInfo();
                start.FileName = System.Windows.Forms.Application.ExecutablePath;
                start.Arguments = "--pdf-import \"" + pdfPath + "\" \"" + output + "\"";
                start.UseShellExecute = false;
                start.CreateNoWindow = true;
                start.WindowStyle = ProcessWindowStyle.Hidden;
                using (Process process = Process.Start(start))
                {
                    if (process == null)
                    {
                        error = Loc.T("The PDF reader could not start.");
                        return false;
                    }
                    if (!process.WaitForExit(90000))
                    {
                        try { process.Kill(); }
                        catch (InvalidOperationException) { }
                        error = Loc.T("This PDF took more than 90 seconds to read. The import was stopped; the app is still ready.");
                        return false;
                    }
                    if (process.ExitCode != 0)
                    {
                        error = Loc.T("The PDF reader stopped unexpectedly. Try a different PDF or extract its text first.");
                        return false;
                    }
                }
                FileInfo result = new FileInfo(output);
                if (!result.Exists || result.Length == 0 || result.Length > 4 * 1024 * 1024)
                {
                    error = Loc.T("The PDF reader did not return readable text.");
                    return false;
                }
                using (BinaryReader reader = new BinaryReader(File.OpenRead(output), Encoding.UTF8))
                {
                    if (reader.ReadString() != Signature)
                    {
                        error = Loc.T("The PDF reader returned an invalid result.");
                        return false;
                    }
                    bool success = reader.ReadBoolean();
                    string message = reader.ReadString();
                    if (!success)
                    {
                        error = message;
                        return false;
                    }
                    if (message.Length > 1000000)
                    {
                        error = Loc.T("This PDF contains more than one million text characters.");
                        return false;
                    }
                    content = message;
                    return true;
                }
            }
            catch (Exception exception)
            {
                error = String.Format(Loc.T("Could not start the PDF reader: {0}"), exception.Message);
                return false;
            }
            finally
            {
                try { File.Delete(output); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
