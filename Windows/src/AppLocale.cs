using System;
using System.Collections.Generic;
using System.Globalization;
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

        private static bool preferenceLoaded;

        internal static string LegacyLanguagePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AccessibleGuitarTabReader", "language.json"); }
        }

        internal static void LoadPreference()
        {
            if (preferenceLoaded) return;
            preferenceLoaded = true;
            LoadInitialPreference(PreferencePath, LegacyLanguagePath,
                CultureInfo.CurrentUICulture.Name);
            LoadPitchPreference(PitchPreferencePath);
        }

        // First run under the single language choice. When the unified
        // preference file is absent, preserve the effective language of
        // the pre-unification Chinese builds: those builds showed
        // Chinese when language.json recorded an explicit Chinese
        // choice OR when the Windows UI culture was Chinese (the
        // culture default wrote no file, so a Chinese-Windows user who
        // never toggled has no language.json). The migrated choice is
        // saved to the unified file, so from then on the explicit saved
        // choice governs and the culture has no further influence.
        internal static void LoadInitialPreference(string preferencePath, string legacyPath, string uiCultureName)
        {
            if (File.Exists(preferencePath))
            {
                LoadPreference(preferencePath);
                return;
            }
            string migrated = LegacyChineseSelected(legacyPath) ||
                (uiCultureName ?? String.Empty).StartsWith("zh", StringComparison.OrdinalIgnoreCase)
                ? "zh-CN" : "en-US";
            Select(migrated);
            SavePreference(migrated, preferencePath);
        }

        internal static bool LegacyChineseSelected()
        {
            return LegacyChineseSelected(LegacyLanguagePath);
        }

        internal static bool LegacyChineseSelected(string path)
        {
            try
            {
                if (!File.Exists(path)) return false;
                string text = File.ReadAllText(path, Encoding.UTF8);
                return text.IndexOf("zh-CN", StringComparison.Ordinal) >= 0 ||
                    text.IndexOf("zh_CN", StringComparison.Ordinal) >= 0 ||
                    text.IndexOf("zh-Hans", StringComparison.OrdinalIgnoreCase) >= 0;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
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
            if (String.Equals(saved, "it-IT", StringComparison.OrdinalIgnoreCase)) Select("it-IT");
            else if (String.Equals(saved, "zh-CN", StringComparison.OrdinalIgnoreCase)) Select("zh-CN");
            else Select("en-US");
        }

        internal static bool SavePreference(string value)
        {
            return SavePreference(value, PreferencePath);
        }

        internal static bool SavePreference(string value, string path)
        {
            if (!String.Equals(value, "en-US", StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(value, "it-IT", StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(value, "zh-CN", StringComparison.OrdinalIgnoreCase))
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
            if (String.Equals(value, "zh-CN", StringComparison.OrdinalIgnoreCase))
            {
                // Chinese display text comes from the Loc layer; AppLocale
                // stays the single saved choice for all three languages.
                language = "zh-CN";
                return;
            }
            throw new ArgumentException("Unsupported SpeakTab language: " + value, "value");
        }

        internal static string Text(string key, string english)
        {
            if (String.IsNullOrWhiteSpace(key)) throw new ArgumentException("A translation key is required.", "key");
            if (english == null) throw new ArgumentNullException("english");
            if (language != "it-IT") return english;
            string value;
            if (!Italian.Value.TryGetValue(key, out value))
                throw new InvalidOperationException("Missing Italian SpeakTab text: " + key);
            return value;
        }

        // Apply this after the English menu has assigned its access letters.
        // The existing Alt route remains valid even when Italian uses other letters.
        internal static string MenuText(string key, string english)
        {
            if (language != "it-IT") return Text(key, english);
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
