using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace AccessibleGuitarTabReader
{
    /// <summary>
    /// Reads selectable text from simple, single-byte PDF files without a
    /// separate PDF program. In particular, this handles the user's TextEdit
    /// Dreams chart, whose page streams use FlateDecode and MacRoman text.
    /// Unsupported PDFs fail with an explanation rather than guessed text.
    /// </summary>
    public static class PdfTextLoader
    {
        private const int MaxPdfBytes = 25 * 1024 * 1024;
        private const int MaxDecodedStreamBytes = 10 * 1024 * 1024;
        private static readonly Encoding Latin1 = Encoding.GetEncoding(28591);
        private static readonly Encoding MacRoman = Encoding.GetEncoding(10000);
        private static readonly Regex ObjectHeader = new Regex(
            @"(?m)^(?<id>\d+)\s+\d+\s+obj\b", RegexOptions.Compiled);
        private static readonly Regex PageMarker = new Regex(
            @"/Type\s*/Page\b(?!s)", RegexOptions.Compiled);
        private static readonly Regex ContentsReference = new Regex(
            @"/Contents\s+(?<id>\d+)\s+\d+\s+R\b", RegexOptions.Compiled);
        private static readonly Regex LengthNumber = new Regex(
            @"/Length\s+(?<length>\d+)\b", RegexOptions.Compiled);
        private static readonly Regex TextBlock = new Regex(
            @"\bBT\b(?<body>.*?)\bET\b", RegexOptions.Singleline | RegexOptions.Compiled);
        private static readonly Regex TextMatrix = new Regex(
            @"(?<x>-?\d+(?:\.\d+)?)\s+(?<y>-?\d+(?:\.\d+)?)\s+Tm\b",
            RegexOptions.Compiled);

        private sealed class PdfObject
        {
            public int Id;
            public int Offset;
            public string Source;
        }

        private sealed class TextFragment
        {
            public double Y;
            public string Text;
        }

        public static bool TryExtract(string path, out string text, out string error)
        {
            text = String.Empty;
            error = String.Empty;
            string libraryError;
            if (TryExtractWithPdfPig(path, out text, out libraryError)) return true;
            if (libraryError.StartsWith("Automatic OCR", StringComparison.Ordinal))
            {
                error = libraryError;
                return false;
            }
            try
            {
                if (String.IsNullOrWhiteSpace(path) || !File.Exists(path))
                {
                    error = Loc.T("The PDF file was not found.");
                    return false;
                }

                FileInfo info = new FileInfo(path);
                if (info.Length == 0 || info.Length > MaxPdfBytes)
                {
                    error = Loc.T("The PDF is empty or too large for the built-in reader.");
                    return false;
                }

                byte[] bytes = File.ReadAllBytes(path);
                if (bytes.Length < 8 || Latin1.GetString(bytes, 0, 8).IndexOf("%PDF-", StringComparison.Ordinal) != 0)
                {
                    error = Loc.T("The selected file is not a PDF.");
                    return false;
                }

                string source = Latin1.GetString(bytes);
                List<PdfObject> objects = ReadObjects(source);
                Dictionary<int, PdfObject> byId = new Dictionary<int, PdfObject>();
                foreach (PdfObject item in objects)
                    byId[item.Id] = item;

                List<int> pageIds = ReadPageOrder(objects);
                if (pageIds.Count == 0)
                {
                    error = Loc.T("The PDF has no readable pages.");
                    return false;
                }

                List<string> pages = new List<string>();
                foreach (int pageId in pageIds)
                {
                    PdfObject page;
                    if (!byId.TryGetValue(pageId, out page))
                        continue;
                    Match reference = ContentsReference.Match(page.Source);
                    if (!reference.Success)
                    {
                        error = Loc.T("A PDF page has no supported text stream.");
                        return false;
                    }
                    int contentId = Int32.Parse(reference.Groups["id"].Value,
                        CultureInfo.InvariantCulture);
                    PdfObject content;
                    if (!byId.TryGetValue(contentId, out content))
                    {
                        error = Loc.T("A PDF page's text stream is missing.");
                        return false;
                    }

                    string stream;
                    if (!TryReadStream(bytes, content, out stream, out error))
                        return false;
                    string pageText = ExtractPageText(stream);
                    if (pageText.Length > 0)
                        pages.Add(pageText);
                }

                if (pages.Count == 0)
                {
                    error = Loc.T("No selectable text was found in this PDF. A scanned image needs OCR.");
                    return false;
                }
                text = String.Join(Environment.NewLine, pages.ToArray());
                return true;
            }
            catch (IOException ex)
            {
                error = String.Format(Loc.T("Could not read the PDF: {0}"), ex.Message);
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                error = String.Format(Loc.T("Could not open the PDF: {0}"), ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                error = String.Format(Loc.T("This PDF's text format is not supported: {0}"), ex.Message + " " + libraryError);
                return false;
            }
        }

        private static bool TryExtractWithPdfPig(string path, out string text, out string error)
        {
            text = String.Empty;
            error = String.Empty;
            try
            {
                if (String.IsNullOrWhiteSpace(path) || !File.Exists(path))
                {
                    error = Loc.T("The PDF file was not found.");
                    return false;
                }
                FileInfo file = new FileInfo(path);
                if (file.Length == 0 || file.Length > MaxPdfBytes)
                {
                    error = Loc.T("The PDF is empty or larger than 25 MB.");
                    return false;
                }
                StringBuilder result = new StringBuilder();
                int pageCount = 0;
                bool requiresOcr = false;
                using (PdfDocument document = PdfDocument.Open(path))
                {
                    foreach (var page in document.GetPages())
                    {
                        pageCount++;
                        if (pageCount > 300)
                        {
                            error = Loc.T("This PDF has more than 300 pages. Split it into smaller files.");
                            return false;
                        }
                        string pageText = ContentOrderTextExtractor.GetText(page);
                        if (PdfOcrLoader.NeedsOcr(page, pageText))
                            requiresOcr = true;
                        if (result.Length + pageText.Length > 1000000)
                        {
                            error = Loc.T("The PDF contains too much text. Split it into smaller files.");
                            return false;
                        }
                        if (pageText.Trim().Length > 0) result.AppendLine(pageText);
                    }
                }
                if (requiresOcr)
                    return PdfOcrLoader.TryExtract(path, out text, out error);
                if (result.Length == 0)
                {
                    error = Loc.T("No selectable text was found. A scanned image PDF needs OCR.");
                    return false;
                }
                text = result.ToString();
                return true;
            }
            catch (Exception ex)
            {
                if (ex is OutOfMemoryException || ex is StackOverflowException) throw;
                error = String.Format(Loc.T("Could not extract PDF text: {0}"), ex.Message);
                return false;
            }
        }

        private static List<PdfObject> ReadObjects(string source)
        {
            MatchCollection headers = ObjectHeader.Matches(source);
            List<PdfObject> result = new List<PdfObject>();
            for (int i = 0; i < headers.Count; i++)
            {
                Match header = headers[i];
                int end = i + 1 < headers.Count ? headers[i + 1].Index : source.Length;
                result.Add(new PdfObject {
                    Id = Int32.Parse(header.Groups["id"].Value,
                        CultureInfo.InvariantCulture),
                    Offset = header.Index,
                    Source = source.Substring(header.Index, end - header.Index)
                });
            }
            return result;
        }

        private static List<int> ReadPageOrder(List<PdfObject> objects)
        {
            // The Pages/Kids array is the PDF's actual reading order. Fall back
            // to file order for a simple PDF whose page tree cannot be found.
            foreach (PdfObject item in objects)
            {
                if (!Regex.IsMatch(item.Source, @"/Type\s*/Pages\b"))
                    continue;
                Match kids = Regex.Match(item.Source, @"/Kids\s*\[(?<ids>[^\]]+)\]",
                    RegexOptions.Singleline);
                if (!kids.Success)
                    continue;
                List<int> ids = new List<int>();
                foreach (Match reference in Regex.Matches(kids.Groups["ids"].Value,
                    @"(?<id>\d+)\s+\d+\s+R"))
                    ids.Add(Int32.Parse(reference.Groups["id"].Value,
                        CultureInfo.InvariantCulture));
                if (ids.Count > 0)
                    return ids;
            }

            List<int> ordered = new List<int>();
            foreach (PdfObject item in objects)
                if (PageMarker.IsMatch(item.Source))
                    ordered.Add(item.Id);
            return ordered;
        }

        private static bool TryReadStream(byte[] file, PdfObject item,
            out string decoded, out string error)
        {
            decoded = String.Empty;
            error = String.Empty;
            Match streamMarker = Regex.Match(item.Source, @"\bstream\r?\n");
            if (!streamMarker.Success)
            {
                error = Loc.T("The PDF page has no stream to read.");
                return false;
            }
            string header = item.Source.Substring(0, streamMarker.Index);
            Match length = LengthNumber.Match(header);
            if (!length.Success)
            {
                error = Loc.T("This PDF uses an unsupported stream length.");
                return false;
            }
            int byteCount;
            if (!Int32.TryParse(length.Groups["length"].Value,
                NumberStyles.None, CultureInfo.InvariantCulture, out byteCount) ||
                byteCount < 0 || byteCount > MaxPdfBytes)
            {
                error = Loc.T("The PDF stream length is invalid.");
                return false;
            }
            int start = item.Offset + streamMarker.Index + streamMarker.Length;
            if (start < 0 || byteCount > file.Length - start)
            {
                error = Loc.T("The PDF stream is incomplete.");
                return false;
            }

            byte[] data = new byte[byteCount];
            Buffer.BlockCopy(file, start, data, 0, byteCount);
            if (header.IndexOf("/FlateDecode", StringComparison.Ordinal) >= 0)
            {
                if (data.Length < 6)
                {
                    error = Loc.T("The PDF's compressed text stream is damaged.");
                    return false;
                }
                // PDF FlateDecode is zlib: two header bytes, raw DEFLATE,
                // and a four-byte Adler checksum. .NET 4 DeflateStream reads
                // the raw DEFLATE portion.
                using (MemoryStream input = new MemoryStream(data, 2, data.Length - 6))
                using (DeflateStream inflater = new DeflateStream(input,
                    CompressionMode.Decompress))
                using (MemoryStream output = new MemoryStream())
                {
                    byte[] buffer = new byte[8192];
                    int read;
                    while ((read = inflater.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        if (output.Length + read > MaxDecodedStreamBytes)
                        {
                            error = Loc.T("The PDF text stream is too large.");
                            return false;
                        }
                        output.Write(buffer, 0, read);
                    }
                    decoded = Latin1.GetString(output.ToArray());
                }
            }
            else if (header.IndexOf("/Filter", StringComparison.Ordinal) >= 0)
            {
                error = Loc.T("This PDF uses a text compression method the built-in reader cannot open.");
                return false;
            }
            else
            {
                decoded = Latin1.GetString(data);
            }
            return true;
        }

        private static string ExtractPageText(string stream)
        {
            MatchCollection blocks = TextBlock.Matches(stream);
            List<TextFragment> fragments = new List<TextFragment>();
            foreach (Match block in blocks)
            {
                string body = block.Groups["body"].Value;
                MatchCollection matrices = TextMatrix.Matches(body);
                if (matrices.Count == 0)
                    continue;
                double y;
                if (!Double.TryParse(matrices[matrices.Count - 1].Groups["y"].Value,
                    NumberStyles.Float, CultureInfo.InvariantCulture, out y))
                    continue;
                string value = ReadTextStrings(body);
                if (value.Length > 0)
                    fragments.Add(new TextFragment { Y = y, Text = value });
            }

            StringBuilder result = new StringBuilder();
            double previousY = Double.NaN;
            foreach (TextFragment fragment in fragments)
            {
                if (!Double.IsNaN(previousY) &&
                    Math.Abs(fragment.Y - previousY) > 0.5)
                    result.Append('\n');
                result.Append(fragment.Text);
                previousY = fragment.Y;
            }
            return result.ToString().TrimEnd();
        }

        private static string ReadTextStrings(string body)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < body.Length; i++)
            {
                if (body[i] != '(')
                    continue;
                MemoryStream bytes = new MemoryStream();
                int depth = 1;
                i++;
                for (; i < body.Length && depth > 0; i++)
                {
                    char ch = body[i];
                    if (ch == '\\')
                    {
                        if (i + 1 >= body.Length)
                            break;
                        char next = body[++i];
                        switch (next)
                        {
                            case 'n': bytes.WriteByte(10); break;
                            case 'r': bytes.WriteByte(13); break;
                            case 't': bytes.WriteByte(9); break;
                            case 'b': bytes.WriteByte(8); break;
                            case 'f': bytes.WriteByte(12); break;
                            case '\r':
                                if (i + 1 < body.Length && body[i + 1] == '\n') i++;
                                break;
                            case '\n': break;
                            default:
                                if (next >= '0' && next <= '7')
                                {
                                    int octal = next - '0';
                                    int digits = 1;
                                    while (digits < 3 && i + 1 < body.Length &&
                                           body[i + 1] >= '0' && body[i + 1] <= '7')
                                    {
                                        octal = octal * 8 + body[++i] - '0';
                                        digits++;
                                    }
                                    bytes.WriteByte((byte)octal);
                                }
                                else bytes.WriteByte((byte)next);
                                break;
                        }
                    }
                    else if (ch == '(')
                    {
                        depth++;
                        bytes.WriteByte((byte)ch);
                    }
                    else if (ch == ')')
                    {
                        depth--;
                        if (depth > 0) bytes.WriteByte((byte)ch);
                    }
                    else bytes.WriteByte((byte)ch);
                }
                result.Append(MacRoman.GetString(bytes.ToArray()));
                i--;
            }
            return result.ToString();
        }
    }

    // This reports what the local PDF engine can inspect, separately from
    // musical interpretation. Text on a page is not proof that its score was
    // converted to notes, and OCR candidates require human review.
    internal sealed class PdfPageInfo
    {
        public int TotalPages;
        public int SelectableTextPages;
        public int OcrCandidatePages;
        public bool HasNashvilleNumberChart;

        public static PdfPageInfo Inspect(string path)
        {
            PdfPageInfo result = new PdfPageInfo();
            try
            {
                using (PdfDocument document = PdfDocument.Open(path))
                {
                    result.TotalPages = document.NumberOfPages;
                    foreach (var page in document.GetPages())
                    {
                        string extracted = ContentOrderTextExtractor.GetText(page);
                        if (!String.IsNullOrWhiteSpace(extracted)) result.SelectableTextPages++;
                        if (Regex.IsMatch(extracted, @"(?im)^[ \t]*Nashville[ \t]+(?:numbers?[ \t]+)?chart\b"))
                            result.HasNashvilleNumberChart = true;
                        if (PdfOcrLoader.NeedsOcr(page, extracted)) result.OcrCandidatePages++;
                    }
                }
            }
            catch (Exception exception)
            {
                if (exception is OutOfMemoryException || exception is StackOverflowException) throw;
                // The extraction path reports its own error. Unknown page
                // counts are kept as zero rather than invented.
            }
            return result;
        }
    }
}
