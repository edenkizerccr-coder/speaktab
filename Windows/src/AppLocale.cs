using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // Translation is explicit. Changing Windows culture must never silently change
    // music notation, beat numbers, file formats, or keyboard commands.
    internal static class AppLocale
    {
        private const string ItalianResource = "SpeakTab.Locale.it-IT";
        // The UI catalog is keyed by the English text that the app displays.
        // It lets a translator cover menus, dialogs and descriptions without
        // touching C# code. The semantic catalog above remains for text that
        // contains runtime values.
        private const string ItalianUiResource = "SpeakTab.Locale.it-IT.ui";
        private const string ItalianExplainResource = "SpeakTab.Locale.it-IT.explain";
        private const string ItalianWelcomeResource = "SpeakTab.Locale.it-IT.welcome";
        private const string ItalianContextResource = "SpeakTab.Locale.it-IT.context";
        private const string ItalianControlGuideResource = "SpeakTab.Locale.it-IT.control-guide";
        private const string ItalianTutorialResource = "SpeakTab.Locale.it-IT.tutorials";
        private const string ItalianComposerReferenceResource = "SpeakTab.Locale.it-IT.composer-reference";
        private const string ItalianBrailleCourseResource = "SpeakTab.Locale.it-IT.braille-course";
        private const string ItalianPracticeResource = "SpeakTab.Locale.it-IT.practice";
        private static readonly Lazy<Dictionary<string, string>> Italian =
            new Lazy<Dictionary<string, string>>(LoadItalian);
        private static readonly Lazy<Dictionary<string, string>> ItalianUi =
            new Lazy<Dictionary<string, string>>(LoadItalianUi);
        private static readonly Lazy<Dictionary<string, string>> ItalianExplain =
            new Lazy<Dictionary<string, string>>(LoadItalianExplain);
        private static readonly Lazy<Dictionary<string, string>> ItalianWelcome =
            new Lazy<Dictionary<string, string>>(LoadItalianWelcome);
        private static readonly Lazy<Dictionary<string, string>> ItalianContext =
            new Lazy<Dictionary<string, string>>(LoadItalianContext);
        private static readonly Lazy<Dictionary<string, string>> ItalianControlGuide =
            new Lazy<Dictionary<string, string>>(LoadItalianControlGuide);
        private static readonly Lazy<Dictionary<string, string>> ItalianTutorials =
            new Lazy<Dictionary<string, string>>(LoadItalianTutorials);
        private static readonly Lazy<Dictionary<string, string>> ItalianComposerReference =
            new Lazy<Dictionary<string, string>>(LoadItalianComposerReference);
        private static readonly Lazy<Dictionary<string, string>> ItalianBrailleCourse =
            new Lazy<Dictionary<string, string>>(LoadItalianBrailleCourse);
        private static readonly Lazy<Dictionary<string, string>> ItalianPractice =
            new Lazy<Dictionary<string, string>>(LoadItalianPractice);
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
                var uiCatalog = ItalianUi.Value;
                var explanationCatalog = ItalianExplain.Value;
                var welcomeCatalog = ItalianWelcome.Value;
                var contextCatalog = ItalianContext.Value;
                var controlGuideCatalog = ItalianControlGuide.Value;
                var tutorialCatalog = ItalianTutorials.Value;
                var composerReferenceCatalog = ItalianComposerReference.Value;
                var brailleCourseCatalog = ItalianBrailleCourse.Value;
                var practiceCatalog = ItalianPractice.Value;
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
            return AddAccessLetter(english, translated, key);
        }

        private static string AddAccessLetter(string english, string translated, string key)
        {
            if (translated.IndexOf('&') >= 0)
                throw new InvalidDataException("Italian menu text must not set a new access letter: " + key);
            int marker = english.IndexOf('&');
            if (marker < 0 || marker + 1 >= english.Length) return translated;
            char access = Char.ToUpperInvariant(english[marker + 1]);
            int at = translated.IndexOf(access.ToString(), StringComparison.OrdinalIgnoreCase);
            return at >= 0 ? translated.Insert(at, "&") : translated + " (&" + access + ")";
        }

        // English UI text that has no semantic key can still be translated
        // through the UI catalog. Returns null when there is no entry.
        internal static string UiText(string english)
        {
            if (language == "en-US" || String.IsNullOrEmpty(english)) return null;
            string key = UiKey(english);
            string value;
            if (ItalianUi.Value.TryGetValue(key, out value)) return value;
            // Dialogs often show a menu caption without its final ellipsis.
            if (ItalianUi.Value.TryGetValue(key + "...", out value)) return value;
            if (key.EndsWith("...", StringComparison.Ordinal) &&
                ItalianUi.Value.TryGetValue(key.Substring(0, key.Length - 3).TrimEnd(), out value)) return value;
            return null;
        }

        // Status messages often append a file name or error after a known
        // label. Translate the exact text first, then a leading label or
        // first sentence, leaving the dynamic remainder untouched.
        internal static string UiTextLoose(string english)
        {
            if (language == "en-US" || String.IsNullOrEmpty(english)) return english;
            string exact = UiText(english);
            if (exact != null) return exact;
            int colon = english.IndexOf(": ", StringComparison.Ordinal);
            if (colon > 0)
            {
                string head = UiText(english.Substring(0, colon + 1));
                if (head != null) return head + english.Substring(colon + 1);
            }
            int dot = english.IndexOf(". ", StringComparison.Ordinal);
            if (dot > 0)
            {
                string first = UiText(english.Substring(0, dot + 1));
                if (first != null) return first + english.Substring(dot + 1);
            }
            return english;
        }

        // Menu labels need their English access letter preserved.
        internal static string UiMenuText(string english)
        {
            string translated = UiText(english);
            if (translated == null) return english;
            return AddAccessLetter(english, translated, "UI:" + english);
        }

        // Read-only setting explanations use their own catalog because a
        // dialog title and its explanation can be the same English words.
        internal static string ExplanationText(string english)
        {
            if (language == "en-US" || String.IsNullOrEmpty(english)) return english;
            string value;
            return ItalianExplain.Value.TryGetValue(english.Trim(), out value) ? value : english;
        }

        // Long welcome pages are kept out of the line-based UI catalog because
        // they contain many paragraphs and their English source is huge.
        internal static string WelcomePage(int index, string english)
        {
            if (language == "en-US" || String.IsNullOrEmpty(english)) return english;
            string value;
            return ItalianWelcome.Value.TryGetValue("welcome.page." + index, out value) ? value : english;
        }

        // The same trim used when a menu caption is matched: ampersands and
        // an automatically appended single-letter access suffix are ignored.
        internal static string UiKey(string value)
        {
            string plain = (value ?? "").Replace("&", "");
            return Regex.Replace(plain, @"\s+\([A-Z0-9]\)$", "").Trim();
        }

        internal static IList<string> MissingKeys(IEnumerable<string> required)
        {
            var missing = new List<string>();
            foreach (string key in required)
                if (!Italian.Value.ContainsKey(key)) missing.Add(key);
            return missing;
        }

        internal static string ContextText(string key)
        {
            if (language != "it-IT") throw new InvalidOperationException("Italian context help was requested in English mode.");
            string value;
            if (!ItalianContext.Value.TryGetValue(key, out value))
                throw new InvalidDataException("Missing Italian context help topic: " + key);
            return value;
        }

        internal static string ControlGuideText(string key)
        {
            if (language != "it-IT") throw new InvalidOperationException("Italian control help was requested in English mode.");
            string value;
            if (!ItalianControlGuide.Value.TryGetValue(key, out value))
                throw new InvalidDataException("Missing Italian control help: " + key);
            return value;
        }

        internal static string TutorialText(string key, string english)
        {
            if (String.IsNullOrWhiteSpace(key)) throw new ArgumentException("A tutorial key is required.", "key");
            if (english == null) throw new ArgumentNullException("english");
            if (language != "it-IT") return english;
            string value;
            if (!ItalianTutorials.Value.TryGetValue(key, out value))
                throw new InvalidDataException("Missing Italian tutorial text: " + key);
            return value;
        }

        internal static string ComposerReferenceText(string key, string english)
        {
            if (String.IsNullOrWhiteSpace(key)) throw new ArgumentException("A reference key is required.", "key");
            if (english == null) throw new ArgumentNullException("english");
            if (language != "it-IT") return english;
            string value;
            if (!ItalianComposerReference.Value.TryGetValue(key, out value))
                throw new InvalidDataException("Missing Italian composing reference: " + key);
            return value;
        }

        internal static string BrailleCourseText(string english)
        {
            if (english == null) throw new ArgumentNullException("english");
            if (language != "it-IT" || english.Length == 0) return english;
            string value;
            if (!ItalianBrailleCourse.Value.TryGetValue(english, out value))
                throw new InvalidDataException("Missing Italian Braille music course text: " + english);
            return value;
        }

        internal static string PracticeText(string key, string english)
        {
            if (String.IsNullOrWhiteSpace(key)) throw new ArgumentException("A practice key is required.", "key");
            if (english == null) throw new ArgumentNullException("english");
            if (language != "it-IT") return english;
            string value;
            if (!ItalianPractice.Value.TryGetValue(key, out value))
                throw new InvalidDataException("Missing Italian checked practice text: " + key);
            return value;
        }

        private static Dictionary<string, string> LoadItalian()
        {
            return LoadCatalog(ItalianResource);
        }

        private static Dictionary<string, string> LoadItalianUi()
        {
            return LoadCatalog(ItalianUiResource);
        }

        private static Dictionary<string, string> LoadItalianExplain()
        {
            return LoadCatalog(ItalianExplainResource);
        }

        private static Dictionary<string, string> LoadItalianWelcome()
        {
            return LoadCatalog(ItalianWelcomeResource);
        }

        private static Dictionary<string, string> LoadItalianContext()
        {
            return LoadCatalog(ItalianContextResource);
        }

        private static Dictionary<string, string> LoadItalianControlGuide()
        {
            return LoadCatalog(ItalianControlGuideResource);
        }

        private static Dictionary<string, string> LoadItalianTutorials()
        {
            return LoadCatalog(ItalianTutorialResource);
        }

        private static Dictionary<string, string> LoadItalianComposerReference()
        {
            return LoadCatalog(ItalianComposerReferenceResource);
        }

        private static Dictionary<string, string> LoadItalianBrailleCourse()
        {
            return LoadCatalog(ItalianBrailleCourseResource);
        }

        private static Dictionary<string, string> LoadItalianPractice()
        {
            return LoadCatalog(ItalianPracticeResource);
        }

        private static Dictionary<string, string> LoadCatalog(string resourceName)
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (stream == null) throw new FileNotFoundException("Embedded Italian catalog is missing.", resourceName);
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
                            throw new InvalidDataException("Invalid Italian catalog row " + number + " in " + resourceName + ".");
                        string key = line.Substring(0, tab);
                        string text = line.Substring(tab + 1).Replace("\\r", "\r").Replace("\\n", "\n");
                        if (String.IsNullOrWhiteSpace(key) || String.IsNullOrWhiteSpace(text) || result.ContainsKey(key))
                            throw new InvalidDataException("Invalid or repeated Italian catalog key at row " + number + " in " + resourceName + ".");
                        result.Add(key, text);
                    }
                }
            }
            return result;
        }
    }
}
