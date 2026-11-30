using System;
using System.Text.RegularExpressions;
using UglyToad.PdfPig.Content;

namespace AccessibleGuitarTabReader
{
    /// <summary>
    /// Reads fret glyphs only. Guitar Pro 5's legacy symbol font places the
    /// drawn digits 0 through 9 at character codes 33 through 42; a PDF can
    /// therefore expose punctuation even though its printed TAB shows digits.
    /// The font's ordinary character codes '2' and '4' are meter symbols and
    /// must not be mistaken for frets. Other font families keep normal digits.
    /// </summary>
    internal static class PdfTabGlyphs
    {
        public static bool TryFret(Letter letter, out int fret)
        {
            fret = -1;
            return letter != null && TryDecode(letter.FontName, letter.Value, out fret);
        }

        public static bool TryDecode(string fontName, string value, out int fret)
        {
            fret = -1;
            if (String.IsNullOrEmpty(value) || value.Length != 1) return false;
            char code = value[0];
            if (IsLegacyGuitarPro5(fontName))
            {
                if (code < '!' || code > '*') return false;
                fret = code - '!';
                return true;
            }
            if (code < '0' || code > '9') return false;
            fret = code - '0';
            return true;
        }

        private static bool IsLegacyGuitarPro5(string fontName)
        {
            if (String.IsNullOrWhiteSpace(fontName)) return false;
            string family = fontName.Trim();
            // PDF subset prefixes are six uppercase letters followed by '+'.
            // Do not match unrelated names that merely contain Guitar Pro.
            family = Regex.Replace(family, "^[A-Z]{6}\\+", "");
            family = Regex.Replace(family, "\\s+", "");
            return String.Equals(family, "GuitarPro5", StringComparison.OrdinalIgnoreCase);
        }
    }
}
