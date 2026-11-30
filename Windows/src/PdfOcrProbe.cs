using System;
using System.IO;
using AccessibleGuitarTabReader;

// Original generated fixture: a JPEG-only image embedded in a PDF.
// This catches a PdfPig PNG conversion failure without using private music.
class PdfOcrProbe
{
    static int Main()
    {
        try
        {
            string path = TestPaths.Fixture("original-jpeg-image-only.pdf");
            if (!File.Exists(path)) throw new Exception("JPEG PDF fixture is missing.");
            string text, error;
            if (!PdfTextLoader.TryExtract(path, out text, out error))
                throw new Exception("Image-only PDF OCR failed: " + error);
            if (!text.Contains("Follow the light") || !text.Contains("Play each chord"))
                throw new Exception("OCR omitted a complete printed lyric line.");
            BeatChart chart;
            if (!ChordFileLoader.TryParse(text, out chart, out error) || chart.Beats.Count < 4)
                throw new Exception("OCR output did not produce the printed chord positions: " + error);
            Console.WriteLine("PASS: JPEG-only image PDF recovers printed lyrics and chord positions with local OCR.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.WriteLine("FAIL: JPEG image PDF OCR: " + exception.GetBaseException().Message);
            return 1;
        }
    }
}
