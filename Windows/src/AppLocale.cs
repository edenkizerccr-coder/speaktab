using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace AccessibleGuitarTabReader
{
    // Translation is explicit. Changing Windows culture must never silently change
    // music notation, beat numbers, file formats, or keyboard commands.
    internal static class AppLocale
    {
        private const string ItalianResource = "SpeakTab.Locale.it-IT";
        private static readonly Lazy<Dictionary<string, string>> Italian =
            new Lazy<Dictionary<string, string>>(LoadItalian);
        private static string language = "en-US";
        // Null follows the language default; an explicit choice is independent of it.
        private static bool? pitchSolfege;

        internal static string Language { get { return language; } }
        internal static bool UseSolfege { get { return pitchSolfege ?? language == "it-IT"; } }
        internal static string PreferencePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SpeakTab", "interface-language.txt"); }
        }
        internal static string PitchPreferencePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SpeakTab", "note-names.txt"); }
        }

        internal static void LoadPreference()
        {
            LoadPreference(PreferencePath);
            LoadPitchPreference(PitchPreferencePath);
        }

        internal static void LoadPitchPreference(string path)
        {
            pitchSolfege = null;
            try
            {
                if (!File.Exists(path)) return;
                string saved = File.ReadAllText(path, Encoding.UTF8).Trim();
                if (String.Equals(saved, "solfege", StringComparison.OrdinalIgnoreCase)) pitchSolfege = true;
                else if (String.Equals(saved, "letters", StringComparison.OrdinalIgnoreCase)) pitchSolfege = false;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        internal static bool SavePitchPreference(bool useSolfege)
        {
            return SavePitchPreference(useSolfege, PitchPreferencePath);
        }

        internal static bool SavePitchPreference(bool useSolfege, string path)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, useSolfege ? "solfege" : "letters", new UTF8Encoding(false));
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        internal static void LoadPreference(string path)
        {
            string saved = "en-US";
            try
            {
                if (File.Exists(path)) saved = File.ReadAllText(path, Encoding.UTF8).Trim();
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            Select(String.Equals(saved, "it-IT", StringComparison.OrdinalIgnoreCase) ? "it-IT" : "en-US");
        }

        internal static bool SavePreference(string value)
        {
            return SavePreference(value, PreferencePath);
        }

        internal static bool SavePreference(string value, string path)
        {
            if (!String.Equals(value, "en-US", StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(value, "it-IT", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Unsupported SpeakTab language: " + value, "value");
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, value, new UTF8Encoding(false));
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        internal static void Select(string value)
        {
            if (String.Equals(value, "en-US", StringComparison.OrdinalIgnoreCase))
            {
                language = "en-US";
                return;
            }
            if (String.Equals(value, "it-IT", StringComparison.OrdinalIgnoreCase))
            {
                // Force catalog validation before enabling Italian in a future build.
                var catalog = Italian.Value;
                language = "it-IT";
                return;
            }
            throw new ArgumentException("Unsupported SpeakTab language: " + value, "value");
        }

        internal static string Text(string key, string english)
        {
            if (String.IsNullOrWhiteSpace(key)) throw new ArgumentException("A translation key is required.", "key");
            if (english == null) throw new ArgumentNullException("english");
            if (language == "en-US") return english;
            string value;
            if (!Italian.Value.TryGetValue(key, out value))
                throw new InvalidOperationException("Missing Italian SpeakTab text: " + key);
            return value;
        }

        // Apply this after the English menu has assigned its access letters.
        // The existing Alt route remains valid even when Italian uses other letters.
        internal static string MenuText(string key, string english)
        {
            if (language == "en-US") return Text(key, english);
            string translated = Text(key, english);
            if (translated.IndexOf('&') >= 0)
                throw new InvalidDataException("Italian menu text must not set a new access letter: " + key);
            int marker = english.IndexOf('&');
            if (marker < 0 || marker + 1 >= english.Length) return translated;
            char access = Char.ToUpperInvariant(english[marker + 1]);
            int at = translated.IndexOf(access.ToString(), StringComparison.OrdinalIgnoreCase);
            return at >= 0 ? translated.Insert(at, "&") : translated + " (&" + access + ")";
        }

        internal static IList<string> MissingKeys(IEnumerable<string> required)
        {
            var missing = new List<string>();
            foreach (string key in required)
                if (!Italian.Value.ContainsKey(key)) missing.Add(key);
            return missing;
        }

        private static Dictionary<string, string> LoadItalian()
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ItalianResource))
            {
                if (stream == null) throw new FileNotFoundException("Embedded Italian catalog is missing.", ItalianResource);
                using (var reader = new StreamReader(stream, new UTF8Encoding(false, true), true))
                {
                    string line;
                    int number = 0;
                    while ((line = reader.ReadLine()) != null)
                    {
                        number++;
                        if (line.Length == 0 || line[0] == '#') continue;
                        int tab = line.IndexOf('\t');
                        if (tab < 1 || tab == line.Length - 1 || line.IndexOf('\t', tab + 1) >= 0)
                            throw new InvalidDataException("Invalid Italian catalog row " + number + ".");
                        string key = line.Substring(0, tab);
                        string text = line.Substring(tab + 1).Replace("\\r", "\r").Replace("\\n", "\n");
                        if (String.IsNullOrWhiteSpace(key) || String.IsNullOrWhiteSpace(text) || result.ContainsKey(key))
                            throw new InvalidDataException("Invalid or repeated Italian catalog key at row " + number + ".");
                        result.Add(key, text);
                    }
                }
            }
            return result;
        }
    }
}
