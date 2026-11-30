using System;
using System.Reflection;
using AccessibleGuitarTabReader;

internal static class PdfTabGlyphProbe
{
    private static bool TryDecode(string font, string value, out int fret)
    {
        Type helper = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.PdfTabGlyphs", true);
        MethodInfo decode = helper.GetMethod("TryDecode", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
        object[] args = { font, value, -1 };
        bool result = (bool)decode.Invoke(null, args);
        fret = (int)args[2];
        return result;
    }

    private static void Require(bool pass, string message)
    {
        if (!pass) throw new InvalidOperationException(message);
    }

    public static void Main()
    {
        int fret;
        for (int n = 0; n <= 9; n++)
        {
            string encoded = ((char)('!' + n)).ToString();
            Require(TryDecode("Guitar Pro 5", encoded, out fret) && fret == n,
                "Legacy Guitar Pro 5 fret mapping failed: " + n);
            Require(TryDecode("ABCDEF+Guitar Pro 5", encoded, out fret) && fret == n,
                "Subset legacy Guitar Pro 5 fret mapping failed: " + n);
            Require(!TryDecode("Times New Roman", encoded, out fret),
                "Punctuation from normal text was treated as a fret: " + encoded);
            Require(TryDecode("Arial", n.ToString(), out fret) && fret == n,
                "Normal printed digit failed: " + n);
        }
        Require(!TryDecode("Guitar Pro 5", "2", out fret), "GP5 meter 2 became a fret.");
        Require(!TryDecode("Guitar Pro 5", "4", out fret), "GP5 meter 4 became a fret.");
        Require(!TryDecode("Unrelated Guitar Pro 5 Prose", "#", out fret), "Unrelated font matched.");
        Require(!TryDecode("Guitar Pro 6", "#", out fret), "Unverified font version matched.");
        Require(!TryDecode("Guitar Pro 5", "!#", out fret), "Compound glyph was silently split.");
        Require(!TryDecode(null, "#", out fret), "Unknown font punctuation matched.");
        Require(!TryDecode("Arial", "x", out fret), "Mute was silently converted to numeric fret.");
        Console.WriteLine("PdfTabGlyphProbe passed: known legacy font mapping, subset prefixes, normal digits and negative cases.");
    }
}
