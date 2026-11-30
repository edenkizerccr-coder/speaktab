using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Graphics;

namespace AccessibleGuitarTabReader
{
    public enum PdfPickingImportStatus
    {
        NotPicking,
        Imported,
        UnreadablePicking
    }

    // Reads *positioned, selectable* string tablature from PDF drawings.
    // Images and ordinary OCR text cannot safely establish which fret belongs
    // to which string. This class never turns a chord label into a picked note.
    public static class PdfPickingLoader
    {
        private const long MaxPdfBytes = 25L * 1024L * 1024L;
        private const int MaxPages = 300;
        private const int MaxPositions = 5000;
        private static readonly Regex ChordWord = new Regex(
            @"^[A-G](?:#|b)?(?:(?:m|maj|min|sus|dim|aug|add)\d*|\d+|[#b]\d+)*$",
            RegexOptions.Compiled);
        private static readonly Regex CapoWord = new Regex(
            @"Capo\s+(?:on\s+)?(?:fret\s+)?(\d+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly string[] StringNames =
            { "high E", "B", "G", "D", "A", "low E" };
        private static readonly int[] StandardOpenMidi = { 64, 59, 55, 50, 45, 40 };
        private static readonly string[] PitchNames =
            { "C", "C sharp", "D", "E flat", "E", "F", "F sharp", "G", "A flat", "A", "B flat", "B" };

        private sealed class Horizontal
        {
            public double Y, Left, Right;
        }

        private sealed class TabSystem
        {
            // Bottom (sixth) to top (first) string in PDF coordinates.
            public double[] StringYs;
            public double Left, Right;
            public List<double> BarEnds;
            public string[] Labels;
        }

        private sealed class FretToken
        {
            public int StringNumber;
            public int Fret;
            public double X;
            public double StartX;
            public double EndX;
            public double Y;
            public bool Parenthesized;
        }

        private sealed class Position
        {
            public double X;
            public List<FretToken> Tokens = new List<FretToken>();
        }

        public static PdfPickingImportStatus TryImport(string path,
            out BeatChart chart, out string error)
        {
            return TryImportPart(path,0,out chart,out error);
        }

        public static PdfPickingImportStatus TryImportPart(string path, int selectedPart,
            out BeatChart chart, out string error)
        {
            chart = null;
            error = String.Empty;
            if (String.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                error = "The PDF file was not found.";
                return PdfPickingImportStatus.UnreadablePicking;
            }
            if (!String.Equals(Path.GetExtension(path), ".pdf", StringComparison.OrdinalIgnoreCase))
                return PdfPickingImportStatus.NotPicking;
            FileInfo file = new FileInfo(path);
            if (file.Length == 0 || file.Length > MaxPdfBytes)
            {
                error = "This PDF is empty or larger than 25 MB.";
                return PdfPickingImportStatus.UnreadablePicking;
            }

            try
            {
                using (PdfDocument document = PdfDocument.Open(path))
                {
                    if (document.NumberOfPages == 0 || document.NumberOfPages > MaxPages)
                    {
                        error = "This PDF has no pages or more than 300 pages.";
                        return PdfPickingImportStatus.UnreadablePicking;
                    }
                    var namedPdfParts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach(Page namedPage in document.GetPages())
                        foreach(Match part in Regex.Matches(namedPage.Text??String.Empty,@"Gtr\.?\s*([IVX]+|\d+)"))
                            namedPdfParts.Add(part.Groups[1].Value);
                    bool numberedParts = namedPdfParts.SetEquals(new[] { "I", "II" });
                    if (numberedParts && selectedPart == 0)
                    {
                        error="MULTIPLE_PDF_GUITARS: Choose guitar 1 (upper numbered staves, including the lead) or guitar 2 (lower accompanying staves).";
                        return PdfPickingImportStatus.UnreadablePicking;
                    }
                    if(namedPdfParts.Count>1 && !numberedParts)
                    {
                        error="This PDF identifies multiple guitar parts in a layout that cannot be separated reliably. Use a single-guitar PDF or Guitar Pro and choose its guitar part. Find another version to avoid mixing the parts.";
                        return PdfPickingImportStatus.UnreadablePicking;
                    }
                    BeatChart result = new BeatChart();
                    string metadataTitle = document.Information == null ? String.Empty : document.Information.Title;
                    result.Title = String.IsNullOrWhiteSpace(metadataTitle)
                        ? Path.GetFileNameWithoutExtension(path) : metadataTitle.Trim();
                    result.TimingIsInferred = false;
                    result.OpenMidiNotes = (int[])StandardOpenMidi.Clone();
                    bool halfStepDown = document.GetPages().Any(p => Regex.IsMatch(p.Text ?? String.Empty,
                        @"tuned\s*down\s*(?:one|a)\s*half\s*step", RegexOptions.IgnoreCase));
                    if (halfStepDown) for (int i = 0; i < result.OpenMidiNotes.Length; i++) result.OpenMidiNotes[i]--;
                    int pagesRead = 0;
                    int systemsRead = 0;
                    int measuresRead = 0;
                    int parenthesizedCount = 0;
                    int ambiguousCount = 0;
                    int emptySystems = 0;
                    int alternativeSystems = 0;
                    string currentSection = String.Empty;
                    int skippedPages = 0;
                    int globalBar = 0;
                    bool sawImageScoreHint = false;
                    bool sawExplicitImageTabHint = false;
                    string previousChord = String.Empty;
                    bool standardTuning = false;
                    bool hasLabelTuning = false;
                    string labelTuningNotice = "";
                    int capo = 0;
                    bool ambiguousCapo = false;
                    bool duetMode = false;
                    bool sawDuet = false;
                    List<int> readablePages = new List<int>();

                    foreach (Page page in document.GetPages())
                    {
                        double scale=PageScale(page);
                        string pageText = page.Text ?? String.Empty;
                        if (page.NumberOfImages > 0 &&
                            (pageText.IndexOf("fingerpicking", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             pageText.IndexOf("tablature", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             pageText.IndexOf("pattern", StringComparison.OrdinalIgnoreCase) >= 0))
                            sawImageScoreHint = true;
                        if(page.NumberOfImages>0&&Regex.IsMatch(pageText,@"\b(?:fingerpicking|tablature|TAB)\b",RegexOptions.IgnoreCase))sawExplicitImageTabHint=true;
                        List<TabSystem> systems = FindTabSystems(page);
                        if (systems.Count == 0)
                        {
                            skippedPages++;
                            continue;
                        }
                        if(page.Number==1)
                        {
                            double firstTabTop=systems.Max(s=>s.StringYs.Last());
                            string header=String.Join(" ",page.GetWords().Where(w=>w.BoundingBox.Bottom>firstTabTop+3*scale)
                                .OrderByDescending(w=>w.BoundingBox.Bottom).ThenBy(w=>w.BoundingBox.Left).Select(w=>w.Text).ToArray());
                            int[] declared; string declaration;
                            if(NumberedPdfTuning.TryRead(header,result.OpenMidiNotes,out declared,out declaration))
                            {
                                result.OpenMidiNotes=declared;hasLabelTuning=true;labelTuningNotice=declaration;
                            }
                            else if(declaration.IndexOf("malformed or conflicting",StringComparison.OrdinalIgnoreCase)>=0)
                            {
                                error=declaration+" Confirm the source tuning before import.";
                                return PdfPickingImportStatus.UnreadablePicking;
                            }
                        }
                        int positionsBeforePage = result.Beats.Count;
                        systemsRead += systems.Count;

                        // A fresh tuning label starts a new piece. A continuing
                        // page inherits it. Multiple tunings/capos on a duet page
                        // cannot safely be assigned to one staff, so omit notes.
                        int standardLabels = Regex.Matches(pageText, "Standard tuning",
                            RegexOptions.IgnoreCase).Count;
                        if (standardLabels > 0)
                        {
                            standardTuning = true;
                            capo = 0;
                            ambiguousCapo = standardLabels > 1;
                            duetMode = standardLabels > 1;
                        }
                        if (pageText.IndexOf("Duet", StringComparison.OrdinalIgnoreCase) >= 0)
                            duetMode = true;
                        if (duetMode) sawDuet = true;
                        if(duetMode && selectedPart==0)
                        {
                            error="MULTIPLE_PDF_GUITARS: Choose guitar 1 (upper tab staff) or guitar 2 (lower tab staff). The reader will keep the parts separate.";
                            return PdfPickingImportStatus.UnreadablePicking;
                        }
                        Match capoMatch = CapoWord.Match(pageText);
                        if (capoMatch.Success)
                        {
                            int parsed;
                            if (Int32.TryParse(capoMatch.Groups[1].Value,
                                NumberStyles.None, CultureInfo.InvariantCulture, out parsed) &&
                                parsed >= 0 && parsed <= 12)
                                capo = parsed;
                            else
                                ambiguousCapo = true;
                            if (standardLabels > 1) ambiguousCapo = true;
                        }

                        var sourceRows=PdfSourceNotes.Rows(page);
                        int systemNumber = 0;
                        int precedingNumberedStart = 0;
                        List<int> previousSystemBarNumbers = null;
                        foreach (TabSystem system in systems)
                        {
                            systemNumber++;
                            int numberedStart = 0;
                            if (numberedParts)
                            {
                                numberedStart = FindSystemStartBar(page, system);
                                if (numberedStart > 0) precedingNumberedStart = numberedStart;
                                else if (precedingNumberedStart == 0)
                                {
                                    error = "Multiple guitars were found, but a staff could not be assigned to its numbered part. Use a Guitar Pro score or a single-part PDF.";
                                    return PdfPickingImportStatus.UnreadablePicking;
                                }
                                int assignedPart = numberedStart > 0 ? 1 : 2;
                                if (assignedPart != selectedPart) continue;
                                if (numberedStart == 0) numberedStart = precedingNumberedStart;
                            }
                            if(duetMode && (systemNumber%2==1 ? 1 : 2)!=selectedPart)continue;
                            result.SourceStringCount=system.StringYs.Length;
                            if(result.OpenMidiNotes.Length!=system.StringYs.Length) {
                                result.OpenMidiNotes=Enumerable.Repeat(-1,system.StringYs.Length).ToArray();
                                result.TuningProvenanceRecorded=true;
                                result.TuningIsSupplied=false;
                                standardTuning=false;
                            }
                            int[] labelledTuning; string tuningExplanation;
                            if (system.Labels != null && WrittenTabTuning.TryLabels(system.Labels, out labelledTuning, out tuningExplanation))
                            {
                                if (hasLabelTuning && !result.OpenMidiNotes.SequenceEqual(labelledTuning))
                                {
                                    error="This PDF changes its printed string tuning between systems. Split the pieces or parts before import so preview does not use the wrong tuning.";
                                    return PdfPickingImportStatus.UnreadablePicking;
                                }
                                result.OpenMidiNotes=labelledTuning;
                                result.TuningIsSupplied=true;result.TuningProvenanceRecorded=true;
                                hasLabelTuning=true; labelTuningNotice=tuningExplanation;
                            }
                            int firstSystemPosition=result.Beats.Count;
                            List<int> thisSystemBarNumbers = new List<int>();
                            List<FretToken> tokens = ReadFretTokens(page, system);
                            if (tokens.Count == 0)
                            {
                                emptySystems++;systemsRead--;
                                continue;
                            }
                            List<Position> positions = GroupPositions(tokens, scale);
                            bool alternative = IsAlternativeExample(page, system);
                            if (alternative) alternativeSystems++;
                            List<Word> chordWords = FindPrintedChords(page, system);
                            int chordIndex = 0;
                            for (int localBar = 0; localBar < system.BarEnds.Count - 1; localBar++)
                            {
                                double barLeft = system.BarEnds[localBar];
                                double barRight = system.BarEnds[localBar + 1];
                                List<Position> inBar = positions.Where(p =>
                                    p.X >= barLeft - scale && p.X < barRight - 0.4*scale).ToList();
                                if (inBar.Count == 0) continue;
                                globalBar++;
                                measuresRead++;
                                int printedBar = FindPrintedBarNumber(page, system,
                                    barLeft, barRight);
                                if (printedBar == 0 && duetMode && systemNumber % 2 == 0 &&
                                    previousSystemBarNumbers != null &&
                                    localBar < previousSystemBarNumbers.Count)
                                    printedBar = previousSystemBarNumbers[localBar];
                                if (numberedParts) printedBar = numberedStart + localBar;
                                else if (printedBar == 0) printedBar = globalBar;
                                if(!numberedParts && !duetMode)printedBar=globalBar;
                                if (alternative)
                                {
                                    int sourceStart = FindSystemStartBar(page, system);
                                    if (sourceStart > 0) printedBar = sourceStart + localBar;
                                }
                                thisSystemBarNumbers.Add(printedBar);
                                string printedChord = String.Empty;
                                while (chordIndex < chordWords.Count &&
                                    chordWords[chordIndex].BoundingBox.Left < barRight - 0.4*scale)
                                {
                                    if (chordWords[chordIndex].BoundingBox.Left >= barLeft - scale)
                                        printedChord = chordWords[chordIndex].Text.Trim();
                                    chordIndex++;
                                }
                                bool chordChanges = printedChord.Length > 0 &&
                                    !String.Equals(printedChord, previousChord,
                                        StringComparison.OrdinalIgnoreCase);
                                if (printedChord.Length > 0) previousChord = printedChord;

                                for (int pi = 0; pi < inBar.Count; pi++)
                                {
                                    Position pos = inBar[pi];
                                    BeatStep step = new BeatStep();
                                    step.Bar = numberedParts ? printedBar : globalBar;
                                    // This is an ordinal picking position, not
                                    // a rhythmic beat. SpokenText says so.
                                    step.Beat = pi + 1;
                                    Word heading = page.GetWords().Where(w =>
                                        Regex.IsMatch(w.Text, @"^(Intro|Verse|Chorus|Bridge|Outro|Refrain)$", RegexOptions.IgnoreCase) &&
                                        w.BoundingBox.Bottom > system.StringYs.Last() &&
                                        w.BoundingBox.Bottom < system.StringYs.Last()+95*scale &&
                                        w.BoundingBox.Left <= pos.X+5*scale)
                                        .OrderByDescending(w=>w.BoundingBox.Left).FirstOrDefault();
                                    if (heading != null) currentSection = heading.Text;
                                    step.Section = (alternative ? "Alternative fingering example; " : "") + (currentSection.Length>0 ? currentSection+"; " : "") + "PDF page " + page.Number + ", staff " + systemNumber;
                                    step.ChordName = previousChord;
                                    step.IsChange = pi == 0 && chordChanges;
                                    step.Frets = Enumerable.Repeat(-1,system.StringYs.Length).ToArray();
                                    StringBuilder spoken = new StringBuilder();
                                    if (alternative) spoken.Append("Alternative fingering example, separate from the main score. ");
                                    spoken.Append("Page ").Append(page.Number)
                                        .Append(", staff ").Append(systemNumber)
                                        .Append(", bar ").Append(printedBar)
                                        .Append(", picking position ").Append(pi + 1)
                                        .Append(": ");
                                    if (pi == 0 && printedChord.Length > 0)
                                        spoken.Append(chordChanges ? "Change to " : "Keep ")
                                            .Append(printedChord).Append(". ");
                                    List<FretToken> ordered = pos.Tokens
                                        .OrderByDescending(t => t.StringNumber).ToList();
                                    bool allParenthesized = ordered.All(t => t.Parenthesized);
                                    spoken.Append(allParenthesized ? "Written held position: " : "Written notes: ");
                                    for (int ti = 0; ti < ordered.Count; ti++)
                                    {
                                        FretToken token = ordered[ti];
                                        if (ti > 0) spoken.Append(ti == ordered.Count - 1 ? " and " : ", ");
                                        spoken.Append(system.Labels == null ? "string " + token.StringNumber : system.Labels[token.StringNumber-1] + " string " + token.StringNumber)
                                            .Append(" ")
                                            .Append(token.Fret == 0 ? "open" : "fret " + token.Fret);
                                        if (token.Parenthesized)
                                        {
                                            spoken.Append(" (parenthesized)");
                                            parenthesizedCount++;
                                        }
                                        int idx = token.StringNumber - 1;
                                        if (step.Frets[idx] >= 0 && step.Frets[idx] != token.Fret)
                                            ambiguousCount++;
                                        else
                                            step.Frets[idx] = token.Fret;
                                    }
                                    spoken.Append('.');
                                    step.SpokenText = spoken.ToString();
                                    if ((standardTuning || hasLabelTuning) && !ambiguousCapo)
                                    {
                                        StringBuilder detail = new StringBuilder(step.SpokenText);
                                        detail.Append(" Sounding notes: ");
                                        for (int ti = 0; ti < ordered.Count; ti++)
                                        {
                                            if (ti > 0) detail.Append(", ");
                                            FretToken token = ordered[ti];
                                            detail.Append(Pitch(result.OpenMidiNotes[token.StringNumber - 1] +
                                                token.Fret + capo));
                                        }
                                        detail.Append('.');
                                        step.Detail = detail.ToString();
                                    }
                                    else
                                        step.Detail = step.SpokenText;
                                    result.Beats.Add(step);
                                    if (result.Beats.Count > MaxPositions)
                                    {
                                        error = "This PDF contains more than 5,000 picking positions. Split it into smaller files.";
                                        return PdfPickingImportStatus.UnreadablePicking;
                                    }
                                }
                            }
                            if(result.Beats.Count>firstSystemPosition) {
                                var nearby=sourceRows.Where(row=>systems.OrderBy(s=>row.Y>s.StringYs.Last()?row.Y-s.StringYs.Last():row.Y<s.StringYs[0]?s.StringYs[0]-row.Y:0).First()==system);
                                PdfSourceNotes.Attach(result,firstSystemPosition,"Original PDF page "+page.Number+", near staff "+systemNumber+" — source text",PdfSourceNotes.ReferenceText(nearby));
                            }
                            previousSystemBarNumbers = thisSystemBarNumbers;
                        }
                        if (result.Beats.Count > positionsBeforePage)
                        {
                            readablePages.Add(page.Number);
                            pagesRead++;
                        }
                        else skippedPages++;
                    }

                    if (pagesRead == 0 && systemsRead == 0 && emptySystems == 0)
                    {
                        // A diagram image plus the word pattern does not prove
                        // unreadable TAB. Preserve a verified selectable lyric chart.
                        BeatChart lyricChart;
                        if(!sawExplicitImageTabHint&&PdfChordText.TryRead(document,out lyricChart))
                        {
                            chart=lyricChart;
                            return PdfPickingImportStatus.Imported;
                        }
                        if (sawImageScoreHint)
                        {
                            error = "This PDF has fingerpicking exercises as pictures. OCR can read headings, but cannot reliably identify each string and fret. Use a PDF with selectable tab, MusicXML, or Guitar Pro for precise picking steps.";
                            return PdfPickingImportStatus.UnreadablePicking;
                        }
                        return PdfPickingImportStatus.NotPicking;
                    }
                    if (result.Beats.Count == 0)
                    {
                        // Some chord sheets draw horizontal lyric or bracket rules
                        // that resemble tablature, but contain no readable frets.
                        // Recover only independently verified chord/lyric pairs.
                        BeatChart lyricChart;
                        if (!sawExplicitImageTabHint &&
                            PdfChordText.TryRead(document, out lyricChart))
                        {
                            chart = lyricChart;
                            return PdfPickingImportStatus.Imported;
                        }
                        error = "Tablature rules were found, but no reliable fret positions could be read.";
                        return PdfPickingImportStatus.UnreadablePicking;
                    }
                    if (ambiguousCount > 0)
                    {
                        error = "This PDF contains ambiguous fret positions. The reader stopped instead of guessing.";
                        return PdfPickingImportStatus.UnreadablePicking;
                    }

                    StringBuilder notice = new StringBuilder();
                    notice.Append("Read selectable string tablature on ")
                        .Append(pagesRead).Append(Loc.T(" of ")).Append(document.NumberOfPages)
                        .Append(" PDF pages: ").Append(PageRanges(readablePages)).Append(". ");
                    if (skippedPages > 0)
                        notice.Append(skippedPages).Append(" pages yielded no selectable string/fret positions and were skipped; they may contain covers, notation-only music or unreadable tab. ");
                    if (emptySystems > 0) notice.Append(emptySystems).Append(" non-tab or empty line groups were skipped. ");
                    if (alternativeSystems > 0) notice.Append(alternativeSystems).Append(" explicitly labelled alternative fingering staves are separate examples, retained after the main music and announced as alternatives. Navigation bar numbers follow this accessible sequence. ");
                    notice.Append("Picking position means left-to-right order within a bar; it is not a beat count. Exact note rhythm and technique marks are not interpreted. ");
                    if (halfStepDown) notice.Append("The source specifies all guitars tuned down one half step; preview uses that tuning. ");
                    if (hasLabelTuning) notice.Append(labelTuningNotice).Append(' ');
                    if (parenthesizedCount > 0)
                        notice.Append("Parenthesized frets are identified but may be held or optional notes. ");
                    if (sawDuet)
                    {
                        result.SelectedPartName="PDF guitar "+selectedPart;
                        notice.Append("Duet pages: reading only guitar ").Append(selectedPart).Append(selectedPart==1?" (upper tab staves). ":" (lower tab staves). ");
                    }
                    if (numberedParts)
                    {
                        result.SelectedPartName = "Guitar " + (selectedPart == 1 ? "I - upper/lead" : "II - lower/accompaniment");
                        notice.Append("Reading only ").Append(result.SelectedPartName).Append(". Measure numbers follow the printed upper staff; bars without written frets are omitted, retaining the later numbers. ");
                    }
                    notice.Append("Clear printed chord names are reported when present; slash chords or missing chord names are not inferred.");
                    result.PdfTotalPages=document.NumberOfPages;result.PdfReadPages=pagesRead;
                    foreach(Page textPage in document.GetPages().Where(p=>!readablePages.Contains(p.Number))) {
                        int nextPage=readablePages.FirstOrDefault(n=>n>textPage.Number);
                        int anchor=nextPage==0?result.Beats.Count-1:result.Beats.FindIndex(b=>b.Section.Contains("PDF page "+nextPage+", "));
                        PdfSourceNotes.Attach(result,anchor,"Original PDF page "+textPage.Number+" (no playable positions recovered on this page) — source text",PdfSourceNotes.ReferenceText(PdfSourceNotes.Rows(textPage)));
                    }
                    result.ImportNotice = notice.ToString();
                    result.SourceText = result.Title + Environment.NewLine +
                        result.ImportNotice + Environment.NewLine +
                        "Read " + systemsRead + " tablature staves and " + measuresRead +
                        " bars with picking positions." + Environment.NewLine + PdfSourceNotes.FullText(document);
                    result.ImportNotice += " Selectable source wording is retained in Ctrl+1; nearby source-text rows and Tab keep teacher comments separate from playable notes. Image-only wording still needs visual reading or OCR.";
                    chart = result;
                    return PdfPickingImportStatus.Imported;
                }
            }
            catch (Exception ex)
            {
                if (ex is OutOfMemoryException || ex is StackOverflowException) throw;
                error = "Could not inspect this PDF's tablature: " + ex.Message;
                return PdfPickingImportStatus.UnreadablePicking;
            }
        }

        private static double PageScale(Page page){return Math.Max(.1,page.Width/595.2);}
        private static List<TabSystem> FindTabSystems(Page page)
        {
            double scale=PageScale(page);
            List<Horizontal> horizontal = new List<Horizontal>();
            List<PdfRectangle> verticalRects = new List<PdfRectangle>();
            foreach (PdfPath path in page.ExperimentalAccess.Paths)
            {
                foreach (PdfSubpath sub in path)
                {
                    if (sub.IsDrawnAsRectangle)
                    {
                        PdfRectangle? rect = sub.GetDrawnRectangle();
                        if (rect.HasValue && rect.Value.Width < 2*scale && rect.Value.Height > 15*scale)
                            verticalRects.Add(rect.Value);
                    }
                    foreach (PdfSubpath.IPathCommand command in sub.Commands)
                    {
                        PdfSubpath.Line line = command as PdfSubpath.Line;
                        if (line == null) continue;
                        if (Math.Abs(line.From.X - line.To.X) < 0.3*scale && Math.Abs(line.From.Y - line.To.Y) > 15*scale)
                            verticalRects.Add(new PdfRectangle(Math.Min(line.From.X,line.To.X), Math.Min(line.From.Y,line.To.Y), Math.Max(line.From.X,line.To.X)+0.1*scale, Math.Max(line.From.Y,line.To.Y)));
                        if (Math.Abs(line.From.Y - line.To.Y) > 0.15*scale) continue;
                        double left = Math.Min(line.From.X, line.To.X);
                        double right = Math.Max(line.From.X, line.To.X);
                        // Frets interrupt drawn staff rules. Dense exports can
                        // leave many individually short pieces whose combined
                        // row is still a full tab line.
                        if (right - left < scale || left < 3*scale || right > page.Width - 3*scale)
                            continue;
                        double y = (line.From.Y + line.To.Y) / 2;
                        // Music may legitimately reach the bottom margin or
                        // begin close to the top on a continuation page.
                        if (y < 3*scale || y > page.Height - 3*scale) continue;
                        horizontal.Add(new Horizontal { Y = Math.Round(y/scale, 1)*scale, Left = left, Right = right });
                    }
                }
            }
            Dictionary<double, List<Horizontal>> rows = new Dictionary<double, List<Horizontal>>();
            foreach (Horizontal h in horizontal)
            {
                List<Horizontal> row;
                if (!rows.TryGetValue(h.Y, out row))
                {
                    row = new List<Horizontal>();
                    rows.Add(h.Y, row);
                }
                row.Add(h);
            }
            // A final single-measure system may be much shorter than a page.
            // Six evenly spaced, horizontally overlapping rules distinguish it
            // from five-line notation and small chord diagrams.
            double[] ys = rows.Keys.Where(y => rows[y].Sum(h => h.Right - h.Left) > 180*scale)
                .OrderBy(y => y).ToArray();
            List<TabSystem> result = new List<TabSystem>();
            foreach (double bottom in ys)
            {
                foreach (double gap in ys.Where(y => y > bottom + 4*scale && y < bottom + 12*scale)
                    .Select(y => y - bottom).ToArray())
                {
                    // Read a complete contiguous rule group. Do not clip an extended-range
                    // instrument to a six-line window or turn five-line pitch notation into TAB.
                    if(ys.Any(y=>Math.Abs(y-(bottom-gap))<0.45*scale))continue;
                    var stringRows=new List<double>{bottom};
                    for(int i=1;i<128;i++) {
                        double target=bottom+i*gap;
                        double best=ys.OrderBy(y=>Math.Abs(y-target)).FirstOrDefault();
                        if(Math.Abs(best-target)>0.45*scale)break;
                        stringRows.Add(best);
                    }
                    double[] staff=stringRows.ToArray();
                    if(staff.Length<2)continue;
                    if(staff.Length==5 && !page.Letters.Any(l=>
                        (l.Value=="TAB" || l.Value=="T" || l.Value=="\uE06D") &&
                        l.GlyphRectangle.Left<staff.Max(y=>rows[y].Min(h=>h.Left))+40*scale &&
                        l.GlyphRectangle.Bottom<staff.Last()+gap && l.GlyphRectangle.Top>staff[0]-gap))continue;
                    double sharedLeft = staff.Max(y => rows[y].Min(h => h.Left));
                    double sharedRight = staff.Min(y => rows[y].Max(h => h.Right));
                    if (sharedRight - sharedLeft < 150*scale) continue;
                    // Five-line notation can have many short ledger marks at
                    // a sixth evenly spaced height. Added/overlapping lengths
                    // are not proof of a sixth staff rule. The two outside
                    // rules must each genuinely cover most of the shared span;
                    // frets may still interrupt the inner rules heavily.
                    if (CoveredHorizontalLength(rows[staff[0]], sharedLeft, sharedRight) < (sharedRight-sharedLeft)*.65 ||
                        CoveredHorizontalLength(rows[staff.Last()], sharedLeft, sharedRight) < (sharedRight-sharedLeft)*.65) continue;
                    // Dense ledger lines can mimic six rules. An actual
                    // pitched clef occupying this same system identifies
                    // staff notation; its bar numbers are not fret numbers.
                    double systemLeft = staff.Min(y => rows[y].Min(h => h.Left));
                    if (page.Letters.Any(l =>
                        (l.Value == "\uE050" || l.Value == "\uE05C" || l.Value == "\uE062" ||
                         l.Value == "\uD834\uDD1E" || l.Value == "\uD834\uDD22") &&
                        l.GlyphRectangle.Left >= systemLeft - 10*scale &&
                        l.GlyphRectangle.Left < systemLeft + 45*scale &&
                        l.GlyphRectangle.Bottom < staff.Last() - gap &&
                        l.GlyphRectangle.Top > staff[0] + gap)) continue;
                    if (result.Any(s => Math.Abs(s.StringYs[0] - bottom) < 2*scale)) break;
                    TabSystem system = new TabSystem();
                    system.StringYs = staff;
                    system.Left = staff.Min(y => rows[y].Min(h => h.Left));
                    system.Right = staff.Max(y => rows[y].Max(h => h.Right));
                    system.BarEnds = new List<double> { system.Left };
                    foreach (PdfRectangle rect in verticalRects)
                    {
                        double x = (rect.Left + rect.Right) / 2;
                        if (x <= system.Left + 2*scale || x >= system.Right - scale) continue;
                        if (rect.Bottom <= staff[0] + 1.2*scale && rect.Top >= staff.Last() - 1.2*scale &&
                            rect.Bottom >= staff[0] - 70*scale && rect.Top <= staff.Last() + 100*scale &&
                            !system.BarEnds.Any(b => Math.Abs(b - x) < 4*scale))
                            system.BarEnds.Add(x);
                    }
                    system.BarEnds.Add(system.Right + 0.5*scale);
                    system.BarEnds.Sort();
                    result.Add(system);
                    break;
                }
            }
            if (result.Count == 0) result.AddRange(FindLabelledSystems(page));
            return result.OrderByDescending(s => s.StringYs.Last()).ToList();
        }

        private static double CoveredHorizontalLength(List<Horizontal> segments, double left, double right)
        {
            double total = 0, end = left;
            foreach (Horizontal segment in segments.OrderBy(h => h.Left))
            {
                double start = Math.Max(left, segment.Left);
                double finish = Math.Min(right, segment.Right);
                if (finish <= start || finish <= end) continue;
                total += finish - Math.Max(start, end);
                end = finish;
            }
            return total;
        }

        private static List<TabSystem> FindLabelledSystems(Page page)
        {
            double scale=PageScale(page);
            // Some downloadable tabs are typeset as six labelled text rows,
            // with no drawn staff rules. Read the row coordinates directly.
            List<TabSystem> result = new List<TabSystem>();
            var labels = page.Letters.Where(l => Regex.IsMatch(l.Value,@"^[A-Ga-g]$") && l.GlyphRectangle.Left < page.Width*.2 &&
                !page.Letters.Any(other => (other.Value=="[" || other.Value=="]" || other.Value=="<" || other.Value==">") &&
                    other.GlyphRectangle.Left>l.GlyphRectangle.Left-8*scale &&
                    other.GlyphRectangle.Left<l.GlyphRectangle.Right+12*scale &&
                    Math.Abs((other.GlyphRectangle.Top+other.GlyphRectangle.Bottom-l.GlyphRectangle.Top-l.GlyphRectangle.Bottom)/2)<3*scale))
                .OrderByDescending(l => (l.GlyphRectangle.Top+l.GlyphRectangle.Bottom)/2).ToList();
            foreach (var first in labels)
            {
                double top=(first.GlyphRectangle.Top+first.GlyphRectangle.Bottom)/2;
                if(result.Any(s=> Math.Abs(s.StringYs.Last()-top)<2*scale))continue;
                var column=labels.Where(l=>Math.Abs(l.GlyphRectangle.Left-first.GlyphRectangle.Left)<1.2*scale &&
                    (l.GlyphRectangle.Top+l.GlyphRectangle.Bottom)/2<=top+.2*scale).ToList();
                if(column.Count<2)continue;
                double rowGap=(column[0].GlyphRectangle.Top+column[0].GlyphRectangle.Bottom-column[1].GlyphRectangle.Top-column[1].GlyphRectangle.Bottom)/2;
                int contiguous=1;while(contiguous<column.Count&&Math.Abs((column[0].GlyphRectangle.Top+column[0].GlyphRectangle.Bottom-column[contiguous].GlyphRectangle.Top-column[contiguous].GlyphRectangle.Bottom)/2-contiguous*rowGap)<scale)contiguous++;
                column=column.Take(contiguous).ToList();if(column.Count<2)continue;
                double[] y=column.Select(l=>(l.GlyphRectangle.Top+l.GlyphRectangle.Bottom)/2).ToArray();
                double gap=y[0]-y[1]; if(gap<5*scale || gap>20*scale)continue;
                if(Enumerable.Range(1,column.Count-1).Any(i=>Math.Abs(y[0]-i*gap-y[i])>scale))continue;
                double left=column.Min(l=>l.GlyphRectangle.Left);
                int notes=page.Letters.Count(l=>Regex.IsMatch(l.Value,@"^\d$") && l.GlyphRectangle.Left>left+7*scale &&
                    y.Any(row=>Math.Abs((l.GlyphRectangle.Top+l.GlyphRectangle.Bottom)/2-row)<2.3*scale));
                if(notes<4)continue;
                var barStarts = page.Letters.Where(l => l.Value=="1" && l.GlyphRectangle.Left>left+6*scale &&
                    (l.GlyphRectangle.Top+l.GlyphRectangle.Bottom)/2>top+gap*.6 &&
                    (l.GlyphRectangle.Top+l.GlyphRectangle.Bottom)/2<top+gap*2.2)
                    .Select(l=>l.GlyphRectangle.Left-scale).OrderBy(x=>x).ToList();
                var ends=new List<double>{left};
                foreach(double x in barStarts.Skip(1))if(x>ends.Last()+8*scale)ends.Add(x);
                ends.Add(page.Width-19.5*scale);
                Array.Reverse(y);
                result.Add(new TabSystem{StringYs=y,Left=left,Right=page.Width-20*scale,
                    Labels=column.Select(l=>ReadStringLabel(page,l,scale)).ToArray(),BarEnds=ends});
            }
            return result;
        }

        private static bool IsAlternativeExample(Page page, TabSystem system)
        {
            double scale = PageScale(page);
            var words = page.GetWords().ToList();
            return words.Any(w => Regex.IsMatch(w.Text.Normalize(NormalizationForm.FormKC), @"^alternat(?:e|ive)(?:\s*fingerings?[:.]?)?$", RegexOptions.IgnoreCase) &&
                w.BoundingBox.Bottom > system.StringYs.Last() && w.BoundingBox.Bottom < system.StringYs.Last()+150*scale &&
                w.BoundingBox.Left >= system.Left-10*scale && w.BoundingBox.Right <= system.Right+10*scale &&
                (Regex.IsMatch(w.Text.Normalize(NormalizationForm.FormKC),@"^alternat(?:e|ive)\s*fingerings?[:.]?$",RegexOptions.IgnoreCase) ||
                words.Any(next => Regex.IsMatch(next.Text.Normalize(NormalizationForm.FormKC), @"^fingerings?[:.]?$", RegexOptions.IgnoreCase) &&
                    next.BoundingBox.Left >= w.BoundingBox.Right && next.BoundingBox.Left < w.BoundingBox.Right+15*scale &&
                    Math.Abs(next.BoundingBox.Bottom-w.BoundingBox.Bottom)<3*scale)));
        }

        private static string ReadStringLabel(Page page, Letter label, double scale)
        {
            Letter accidental = page.Letters.Where(l => (l.Value == "#" || l.Value == "b" || l.Value == "♯" || l.Value == "♭") &&
                l.GlyphRectangle.Left >= label.GlyphRectangle.Right - .2*scale &&
                l.GlyphRectangle.Left <= label.GlyphRectangle.Right + 2.5*scale &&
                Math.Abs((l.GlyphRectangle.Top+l.GlyphRectangle.Bottom-label.GlyphRectangle.Top-label.GlyphRectangle.Bottom)/2) < 3*scale)
                .OrderBy(l=>l.GlyphRectangle.Left).FirstOrDefault();
            return label.Value.ToUpperInvariant() + (accidental == null ? "" :
                (accidental.Value == "#" || accidental.Value == "♯" ? " sharp" : " flat"));
        }

        private static List<FretToken> ReadFretTokens(Page page, TabSystem system)
        {
            double scale=PageScale(page);
            List<FretToken> chars = new List<FretToken>();
            var digitHeights=page.Letters.Where(l=> { int value; return PdfTabGlyphs.TryFret(l,out value); }).Select(l=>l.GlyphRectangle.Height).OrderBy(h=>h).ToArray();
            double fretHeight=digitHeights.Length>0?digitHeights[digitHeights.Length/2]:0;
            foreach (Letter letter in page.Letters)
            {
                int fret;
                if (!PdfTabGlyphs.TryFret(letter, out fret)) continue;
                if(letter.GlyphRectangle.Height<fretHeight*.8)continue;
                double x = (letter.GlyphRectangle.Left + letter.GlyphRectangle.Right) / 2;
                double y = (letter.GlyphRectangle.Bottom + letter.GlyphRectangle.Top) / 2;
                if (x < system.Left + 3*scale || x > system.Right - 2*scale) continue;
                int nearest = 0;
                for (int i = 1; i < system.StringYs.Length; i++)
                    if (Math.Abs(system.StringYs[i] - y) < Math.Abs(system.StringYs[nearest] - y))
                        nearest = i;
                if (Math.Abs(system.StringYs[nearest] - y) > 2.3*scale) continue;
                // Time signatures are stacked at the left of the TAB staff.
                // They are not fret numbers, even when their glyph centres
                // happen to fall on a string.
                if (x < system.Left + 30*scale && page.Letters.Any(other =>
                    other.Value == letter.Value && other != letter &&
                    Math.Abs((other.GlyphRectangle.Left + other.GlyphRectangle.Right)/2-x)<0.6*scale &&
                    Math.Abs((other.GlyphRectangle.Top + other.GlyphRectangle.Bottom)/2-y)>6*scale &&
                    Math.Abs((other.GlyphRectangle.Top + other.GlyphRectangle.Bottom)/2-y)<20*scale &&
                    other.GlyphRectangle.Height > (system.StringYs[1]-system.StringYs[0])*1.1)) continue;
                if (chars.Any(t => t.StringNumber == system.StringYs.Length-nearest && Math.Abs(t.X-x)<0.5*scale && t.Fret==fret)) continue;
                chars.Add(new FretToken {
                    StringNumber = system.StringYs.Length - nearest,
                    Fret = fret,
                    StartX = letter.GlyphRectangle.Left,
                    EndX = letter.GlyphRectangle.Right,
                    X = x, Y = y
                });
            }
            List<FretToken> tokens = new List<FretToken>();
            foreach (IGrouping<int, FretToken> stringChars in chars.GroupBy(c => c.StringNumber))
            {
                List<FretToken> ordered = stringChars.OrderBy(c => c.StartX).ToList();
                for (int i = 0; i < ordered.Count; i++)
                {
                    FretToken token = ordered[i];
                    while (i + 1 < ordered.Count &&
                        ordered[i + 1].StartX - token.EndX < 3.8*scale &&
                        ordered[i + 1].StartX > token.StartX &&
                        token.Fret >= 1 && token.Fret <= 3 &&
                        token.Fret * 10 + ordered[i + 1].Fret <= 36)
                    {
                        FretToken next = ordered[++i];
                        token.Fret = token.Fret * 10 + next.Fret;
                        token.EndX = next.EndX;
                        token.X = (token.StartX + token.EndX) / 2;
                    }
                    token.Parenthesized = IsParenthesized(page, token);
                    tokens.Add(token);
                }
            }
            return tokens.OrderBy(t => t.X).ToList();
        }

        private static bool IsParenthesized(Page page, FretToken token)
        {
            double scale=PageScale(page);
            bool left = false, right = false;
            foreach (Letter letter in page.Letters)
            {
                if (Math.Abs((letter.GlyphRectangle.Top + letter.GlyphRectangle.Bottom) / 2 - token.Y) > 3*scale)
                    continue;
                if (letter.Value == "(" && token.StartX - letter.GlyphRectangle.Right < 2.5*scale &&
                    token.StartX - letter.GlyphRectangle.Right > -0.5*scale) left = true;
                if (letter.Value == ")" && letter.GlyphRectangle.Left - token.EndX < 2.5*scale &&
                    letter.GlyphRectangle.Left - token.EndX > -0.5*scale) right = true;
            }
            return left && right;
        }

        private static List<Position> GroupPositions(List<FretToken> tokens, double scale)
        {
            List<Position> result = new List<Position>();
            foreach (FretToken token in tokens)
            {
                Position closest = result.OrderBy(p => Math.Abs(p.X - token.X)).FirstOrDefault();
                if (closest != null && Math.Abs(closest.X - token.X) < 2.5*scale &&
                    !closest.Tokens.Any(t => t.StringNumber == token.StringNumber))
                {
                    closest.Tokens.Add(token);
                    closest.X = closest.Tokens.Average(t => t.X);
                }
                else
                    result.Add(new Position { X = token.X, Tokens = new List<FretToken> { token } });
            }
            return result.OrderBy(p => p.X).ToList();
        }

        private static List<Word> FindPrintedChords(Page page, TabSystem system)
        {
            double scale=PageScale(page);
            // Chord labels lie above the five-line notation staff, which itself
            // lies roughly 30-45 PDF points above the top TAB line. Ignore bar
            // numbers immediately next to the notation staff.
            double tabTop = system.StringYs.Last();
            return page.GetWords().Where(word =>
                word.BoundingBox.Left >= system.Left + 5*scale &&
                word.BoundingBox.Left < system.Right - 3*scale &&
                word.BoundingBox.Bottom > tabTop + 37*scale &&
                word.BoundingBox.Bottom < tabTop + 85*scale &&
                ChordWord.IsMatch(word.Text.Trim()))
                .OrderBy(word => word.BoundingBox.Left).ToList();
        }

        private static int FindSystemStartBar(Page page, TabSystem system)
        {
            double scale=PageScale(page);
            Word number = page.GetWords().Where(w =>
                w.BoundingBox.Left >= system.Left - 20*scale && w.BoundingBox.Left <= system.Left + 3*scale && w.BoundingBox.Right <= system.Left + 20*scale &&
                w.BoundingBox.Bottom > system.StringYs.Last() + 35*scale && w.BoundingBox.Bottom < system.StringYs.Last() + 75*scale &&
                Regex.IsMatch(w.Text, @"^\d{1,3}$"))
                .OrderBy(w => Math.Abs(w.BoundingBox.Left - system.Left)).FirstOrDefault();
            int value;
            return number != null && Int32.TryParse(number.Text, out value) ? value : 0;
        }

        private static int FindPrintedBarNumber(Page page, TabSystem system,
            double barLeft, double barRight)
        {
            double scale=PageScale(page);
            // The score's small bar number sits just above the five-line staff.
            // Keep the internal bar ordinal separate; duets can show the same
            // printed bar number once for each guitar part.
            double tabTop = system.StringYs.Last();
            Word candidate = page.GetWords().Where(word =>
                word.BoundingBox.Left >= barLeft - 8*scale &&
                word.BoundingBox.Left < Math.Min(barRight, barLeft + 45*scale) &&
                word.BoundingBox.Bottom > tabTop + 30*scale &&
                word.BoundingBox.Bottom < tabTop + (scale>1.5?100:43)*scale &&
                (scale<=1.5 || word.BoundingBox.Height<8*scale) && Regex.IsMatch(word.Text, @"^\d{1,3}$"))
                .OrderBy(word => Math.Abs(word.BoundingBox.Left - barLeft))
                .FirstOrDefault();
            int printed;
            return candidate != null && Int32.TryParse(candidate.Text, out printed)
                && printed > 0 ? printed : 0;
        }

        private static string Pitch(int midi)
        {
            return PitchNames[((midi % 12) + 12) % 12] + " " + (midi / 12 - 1);
        }

        private static string PageRanges(List<int> pages)
        {
            if (pages.Count == 0) return "none";
            List<string> pieces = new List<string>();
            int first = pages[0], last = first;
            for (int i = 1; i <= pages.Count; i++)
            {
                if (i < pages.Count && pages[i] == last + 1)
                {
                    last = pages[i];
                    continue;
                }
                pieces.Add(first == last ? first.ToString() : first + " through " + last);
                if (i < pages.Count) first = last = pages[i];
            }
            return String.Join(", ", pieces.ToArray());
        }
    }
}
