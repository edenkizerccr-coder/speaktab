using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

// Original one-page PDF fixture generated here: selectable prose but no
// reliable guitar positions. This exercises the normal Ctrl+O PDF dispatch
// and its headless, accessible recovery status without private music.
internal static class PdfFallbackProbe
{
    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }

    private static string MakePlainPdf()
    {
        string path = Path.Combine(Path.GetTempPath(),
            "GuitarReaderPdfFallback-" + Guid.NewGuid().ToString("N") + ".pdf");
        using (FileStream file = File.Create(path))
        {
            List<long> offsets = new List<long>();
            Action<string> write = delegate(string text) {
                byte[] bytes = Encoding.ASCII.GetBytes(text);
                file.Write(bytes, 0, bytes.Length);
            };
            Action<int, string> obj = delegate(int number, string body) {
                offsets.Add(file.Position);
                write(number + " 0 obj\n" + body + "\nendobj\n");
            };
            write("%PDF-1.4\n");
            obj(1, "<< /Type /Catalog /Pages 2 0 R >>");
            obj(2, "<< /Type /Pages /Kids [3 0 R] /Count 1 >>");
            obj(3, "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] " +
                "/Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>");
            obj(4, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");
            string stream = "BT /F1 12 Tf 50 700 Td (Original plain prose without tab or chords.) Tj ET\n";
            obj(5, "<< /Length " + Encoding.ASCII.GetByteCount(stream) +
                " >>\nstream\n" + stream + "endstream");
            long xref = file.Position;
            write("xref\n0 6\n0000000000 65535 f \n");
            foreach (long offset in offsets)
                write(offset.ToString("D10") + " 00000 n \n");
            write("trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n" + xref + "\n%%EOF\n");
        }
        return path;
    }

    private static bool HasSheetButton(Control root)
    {
        foreach (Control child in root.Controls)
        {
            Button button = child as Button;
            if (button != null && button.Text.Contains("printed sheet")) return true;
            if (HasSheetButton(child)) return true;
        }
        return false;
    }

    public static int Main()
    {
        Check(!SheetMusicRecognition.OfferedInRelease, "Local printed-staff recognition is paused in this release.");
        string pdf = MakePlainPdf();
        try
        {
            Type reader = typeof(ReaderForm);
            MethodInfo read = reader.GetMethod("ReadFile", BindingFlags.Static | BindingFlags.NonPublic);
            object result = read.Invoke(null, new object[] { pdf });
            Type type = result.GetType();
            Check((string)type.GetField("Error").GetValue(result) == null,
                "Original plain PDF failed text extraction.");
            Check((string)type.GetField("Text").GetValue(result) != null,
                "Original plain PDF did not return text.");
            Check((int)type.GetField("PdfTotalPages").GetValue(result) == 1,
                "PDF page total is not reported.");
            Check((int)type.GetField("PdfSelectableTextPages").GetValue(result) == 1,
                "Selectable text page is not reported.");

            using (ReaderForm form = ReaderProbeSetup.Create())
            {
                Check(!form.Visible, "Headless probe unexpectedly showed the reader.");
                MethodInfo finish = reader.GetMethod("FinishOpenPath", BindingFlags.Instance | BindingFlags.NonPublic);
                finish.Invoke(form, new object[] { pdf, result });
                TextBox status = (TextBox)reader.GetField("statusBox", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form);
                string message = status.Text;
                Check(message.Contains("1 page") && message.Contains("No reliable tab or chord positions"),
                    "PDF fallback did not report coverage and zero music positions.");
                Check(message.Contains("matching structured score") && message.Contains("optional AI repair") &&
                    message.Contains("original is preserved"),
                    "PDF fallback did not give the structured-score and optional-AI route.");
            }

            using (ImportRecoveryForm choice = new ImportRecoveryForm("Original audit", false))
            {
                Button first = choice.AcceptButton as Button;
                Check(first != null && first.Text.Contains("AI"),
                    "Optional AI repair is the default recovery choice when local recognition is paused.");
                Check(!HasSheetButton(choice),
                    "Paused local sheet recognition is not offered in recovery.");
            }

            object ocrResult = Activator.CreateInstance(type, true);
            type.GetField("PdfTotalPages").SetValue(ocrResult, 2);
            type.GetField("PdfOcrCandidatePages").SetValue(ocrResult, 2);
            MethodInfo guidance = reader.GetMethod("PdfTextMusicGuidance", BindingFlags.Static | BindingFlags.NonPublic);
            string warning = (string)guidance.Invoke(null, new object[] { ocrResult, true });
            Check(warning.Contains("inferred four-beat chord guide") &&
                warning.Contains("not verified printed notes") && warning.Contains("OCR"),
                "OCR-derived chord guide could be mistaken for verified printed notes.");

            Console.WriteLine("PASS: plain PDF offers structured-score guidance and optional AI; headless path shows no modal; page and OCR uncertainty and optional AI are explicit.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.WriteLine("FAIL: PDF fallback: " + exception.GetBaseException().Message);
            return 1;
        }
        finally
        {
            try { File.Delete(pdf); } catch (IOException) { }
        }
    }
}
