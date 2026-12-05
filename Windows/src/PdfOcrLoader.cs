using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Tesseract;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace AccessibleGuitarTabReader
{
    /// <summary>
    /// Reads image-only PDF pages with a bundled, offline English OCR engine.
    /// Called only when at least one page has no selectable text. The caller
    /// runs in a separate process so an unusual document cannot freeze the UI.
    /// </summary>
    internal static class PdfOcrLoader
    {
        private const int MaxPages = 30;
        private const int MaxImagesPerPage = 8;
        private const int MaxImageBytes = 30 * 1024 * 1024;
        private const long MaxImagePixels = 25L * 1000 * 1000;
        private const int MaxChars = 1000000;

        public static bool TryExtract(string pdfPath, out string text, out string error)
        {
            text = String.Empty;
            error = String.Empty;
            if (String.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath))
            {
                error = Loc.T("Automatic OCR could not find the PDF file.");
                return false;
            }

            TesseractEngine engine = null;
            try
            {
                StringBuilder result = new StringBuilder();
                using (PdfDocument document = PdfDocument.Open(pdfPath))
                {
                    int pageNumber = 0;
                    foreach (var pdfPage in document.GetPages())
                    {
                        pageNumber++;
                        if (pageNumber > MaxPages)
                        {
                            error = Loc.T("Automatic OCR supports up to 30 pages per PDF. Split this file into smaller PDFs.");
                            return false;
                        }

                        string pageText = ContentOrderTextExtractor.GetText(pdfPage);
                        if (NeedsOcr(pdfPage, pageText))
                        {
                            if (engine == null)
                            {
                                string runtimePath;
                                if (!PrepareRuntime(out runtimePath, out error)) return false;
                                TesseractEnviornment.CustomSearchPath = runtimePath;
                                engine = new TesseractEngine(
                                    Path.Combine(runtimePath, "tessdata"), "eng", EngineMode.Default);
                                engine.SetVariable("preserve_interword_spaces", "1");
                            }
                            string scannedText;
                            if (!TryReadImages(pdfPage, pageNumber, engine, out scannedText, out error))
                                return false;
                            pageText = String.IsNullOrWhiteSpace(pageText)
                                ? scannedText : pageText.Trim() + Environment.NewLine + scannedText;
                        }

                        if (result.Length + pageText.Length > MaxChars)
                        {
                            error = Loc.T("Automatic OCR found more than one million characters. Split this PDF into smaller files.");
                            return false;
                        }
                        if (result.Length > 0) result.AppendLine();
                        result.Append(pageText.Trim());
                    }
                }

                if (result.Length == 0)
                {
                    error = Loc.T("Automatic OCR found no readable text in this PDF.");
                    return false;
                }
                text = result.ToString();
                return true;
            }
            catch (Exception exception)
            {
                if (exception is OutOfMemoryException || exception is StackOverflowException) throw;
                error = String.Format(Loc.T("Automatic OCR could not read this PDF: {0}"), exception.Message);
                return false;
            }
            finally
            {
                if (engine != null) engine.Dispose();
            }
        }

        internal static bool NeedsOcr(UglyToad.PdfPig.Content.Page page, string selectableText)
        {
            if (!String.IsNullOrWhiteSpace(selectableText) &&
                selectableText.Trim().Length >= 40) return false;
            foreach (IPdfImage image in page.GetImages())
                if ((image.WidthInSamples >= 700 && image.HeightInSamples >= 700) ||
                    (image.WidthInSamples >= 700 && image.HeightInSamples >= 100 && page.NumberOfImages >= 2))
                    return true;
            return false;
        }

        private static bool TryReadImages(UglyToad.PdfPig.Content.Page pdfPage, int pageNumber,
            TesseractEngine engine, out string text, out string error)
        {
            text = String.Empty;
            error = String.Empty;
            StringBuilder pageText = new StringBuilder();
            int imageCount = 0;
            foreach (IPdfImage image in pdfPage.GetImages())
            {
                imageCount++;
                if (imageCount > MaxImagesPerPage)
                {
                    error = String.Format(Loc.T("Automatic OCR found more than eight images on page {0}."), pageNumber);
                    return false;
                }
                long pixelCount = (long)image.WidthInSamples * image.HeightInSamples;
                if (pixelCount <= 0 || pixelCount > MaxImagePixels)
                {
                    error = String.Format(Loc.T("The scanned image on page {0} is too large for automatic OCR."), pageNumber);
                    return false;
                }
                // Tiny logos and icons are not pages of music. OCR only images
                // large enough to contain readable notation or lyrics.
                if (image.WidthInSamples < 250 || (image.HeightInSamples < 250 && !(image.WidthInSamples >= 700 && image.HeightInSamples >= 100)))
                    continue;

                byte[] raster;
                if (!TryGetOcrImage(image, out raster))
                {
                    error = String.Format(Loc.T("Automatic OCR could not decode the image on page {0}."), pageNumber);
                    return false;
                }
                if (raster.Length > MaxImageBytes)
                {
                    error = String.Format(Loc.T("The scanned image on page {0} is too large for automatic OCR."), pageNumber);
                    return false;
                }
                using (Pix pix = Pix.LoadFromMemory(raster))
                using (Tesseract.Page ocrPage = engine.Process(pix, PageSegMode.SingleBlock))
                {
                    string recognized = NormalizeJoinedChords(ocrPage.GetText());
                    if (!String.IsNullOrWhiteSpace(recognized))
                    {
                        if (pageText.Length > 0) pageText.AppendLine();
                        pageText.Append(recognized.Trim());
                    }
                }
            }
            if (pageText.Length == 0)
            {
                error = String.Format(Loc.T("Automatic OCR found no readable words on page {0}. Try a clearer scan at 200 to 300 dots per inch."), pageNumber);
                return false;
            }
            text = pageText.ToString();
            return true;
        }

        private static bool TryGetOcrImage(IPdfImage image, out byte[] raster)
        {
            raster = null;
            // PdfPig cannot always render a PDF DCTDecode (JPEG) stream as PNG.
            // Leptonica can read that original JPEG directly, so use the
            // compressed stream when its signature confirms the format.
            if (image.TryGetPng(out raster) && raster != null && raster.Length > 0)
                return true;
            ReadOnlyMemory<byte> raw = image.RawMemory;
            if (raw.Length < 3 || raw.Length > MaxImageBytes)
                return false;
            byte[] bytes = raw.ToArray();
            if (bytes[0] != 0xff || bytes[1] != 0xd8 || bytes[2] != 0xff)
                return false;
            raster = bytes;
            return true;
        }

        // OCR can join two adjacent, single-letter chord symbols into one
        // token. Restore the separation only on lines made up of chord names,
        // bars, and spaces; leave lyric sentences untouched.
        private static string NormalizeJoinedChords(string recognized)
        {
            if (String.IsNullOrEmpty(recognized)) return String.Empty;
            string[] lines = recognized.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (!Regex.IsMatch(line, @"^[\s|/()0-9A-GIOmajxX]+$")) continue;
                line = Regex.Replace(line, @"\b([A-G])[O0]([A-G])\b", "$1 $2");
                line = Regex.Replace(line, @"\b([A-G])([A-G])\b", "$1 $2");
                line = Regex.Replace(line, @"\bFI(?=\s*\|)", "F");
                line = Regex.Replace(line, @"(?<=[A-G])/(?=\s*\|)", String.Empty);
                lines[i] = line;
            }
            return String.Join("\n", lines);
        }

        private static bool PrepareRuntime(out string path, out string error)
        {
            path = Path.Combine(Path.GetTempPath(), "AccessibleGuitarReader-OCR-5.2.0");
            error = String.Empty;
            try
            {
                string architecture = Environment.Is64BitProcess ? "x64" : "x86";
                string nativeDirectory = Path.Combine(path, architecture);
                string dataDirectory = Path.Combine(path, "tessdata");
                Directory.CreateDirectory(nativeDirectory);
                Directory.CreateDirectory(dataDirectory);
                if (!ExtractResource("Ocr." + architecture + ".leptonica-1.82.0.dll",
                    Path.Combine(nativeDirectory, "leptonica-1.82.0.dll")) ||
                    !ExtractResource("Ocr." + architecture + ".tesseract50.dll",
                    Path.Combine(nativeDirectory, "tesseract50.dll")) ||
                    !ExtractResource("Ocr.eng.traineddata",
                    Path.Combine(dataDirectory, "eng.traineddata")))
                {
                    error = Loc.T("Automatic OCR files are missing from this EXE.");
                    return false;
                }
                return true;
            }
            catch (Exception exception)
            {
                if (exception is OutOfMemoryException || exception is StackOverflowException) throw;
                error = String.Format(Loc.T("Automatic OCR could not prepare its offline files: {0}"), exception.Message);
                return false;
            }
        }

        private static bool ExtractResource(string resourceName, string destination)
        {
            using (Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (resource == null) return false;
                FileInfo existing = new FileInfo(destination);
                if (existing.Exists && existing.Length == resource.Length)
                {
                    using (SHA256 sha = SHA256.Create())
                    using (FileStream file = File.OpenRead(destination))
                    {
                        byte[] currentHash = sha.ComputeHash(file);
                        resource.Position = 0;
                        byte[] expectedHash = sha.ComputeHash(resource);
                        resource.Position = 0;
                        if (EqualBytes(currentHash, expectedHash)) return true;
                    }
                }
                string pending = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
                using (FileStream target = new FileStream(pending, FileMode.CreateNew, FileAccess.Write))
                    resource.CopyTo(target);
                try
                {
                    if (File.Exists(destination)) File.Delete(destination);
                    File.Move(pending, destination);
                }
                finally
                {
                    if (File.Exists(pending)) File.Delete(pending);
                }
                return true;
            }
        }

        private static bool EqualBytes(byte[] first, byte[] second)
        {
            if (first.Length != second.Length) return false;
            int different = 0;
            for (int index = 0; index < first.Length; index++)
                different |= first[index] ^ second[index];
            return different == 0;
        }
    }
}
