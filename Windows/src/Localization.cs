using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    // Simplified-Chinese localization for SpeakTab 1.0.77 (self-use only).
    // Design notes (do not "improve" without re-checking these):
    // - The app has no .resx / no localization infrastructure at all. All UI
    //   strings are English literals baked in at construction time.
    // - CreateMenu runs ShortcutAccess.Menus twice, which rewrites every menu
    //   item's access key from its text. Translating literals at creation would
    //   be overwritten or would break mnemonic assignment, and several builders
    //   (FindSettingCommand, AssignDirectReaderShortcuts, ExplainReaderMenus)
    //   match menu items by their ENGLISH text. So translation is a POST pass:
    //   Loc.ApplyToMenu runs once at the end of CreateMenu, after every
    //   reorganization step, and Loc.ApplyToForm runs at the end of each
    //   in-scope form's constructor. English is always the stored original;
    //   switching back restores it byte-for-byte, so saved keyboard shortcuts
    //   (keyed by English menu paths) keep working.
    // - Menu mnemonics: a translated value usually carries no '&'. ApplyToMenu
    //   reuses the item's ORIGINAL English mnemonic letter (unique per menu by
    //   construction), so Alt+letter routes stay the same in both languages.
    //   Values that do carry an explicit (&X) are honoured when free.
    // - ComboBox items are translated only when the item text is a dictionary
    //   key. ComboBoxes whose items are programmatic keys (instrument sound
    //   names, AI voice ids, microphone names) must set Tag="LocNoTranslate".
    // - AccessibleName / AccessibleDescription have their own per-control
    //   original tables (round 2): many names differ from Text, and menu
    //   descriptions carry a "Menu keys ..." route plus explanation
    //   sentences. A language switch always translates from the stored
    //   English original, never from the current text, so a Chinese
    //   description can never be mistaken for its own original.
    // - Menu descriptions are translated sentence by sentence: the whole
    //   rest first, then each ". "-separated sentence. A sentence with no
    //   entry stays English, never blank.
    // - EscapeDialog.OnShown calls Loc.ApplyToForm, so every dialog gets
    //   the post pass when it is first shown (after construction, so
    //   derived-class controls exist). ShortcutAccess.Buttons still runs
    //   after it and assigns Alt+keys from the translated text.
    // - Controls whose text is (re)assigned at runtime from a fresh static
    //   English string use Loc.SetText, which records the new English as
    //   the restore original. Anything else runtime-assigned is left alone
    //   by the M-1 guard (current text must still equal the stored
    //   original or its translation).
    internal static class Loc
    {
        private static bool initialized;

        // "en" or "zh-CN", derived from the single AppLocale choice.
        // Never null after Initialize().
        internal static string CurrentLanguage { get; private set; }

        internal static bool IsChinese { get { Initialize(); return CurrentLanguage == "zh-CN"; } }

        internal static void Initialize()
        {
            if (initialized) return;
            initialized = true;
            // One saved language choice covers English, Italian, and
            // Chinese. On the first run under the single choice,
            // AppLocale migrates the pre-unification effective language
            // (an explicit legacy Chinese choice, or the Chinese
            // Windows UI culture those builds defaulted from) and saves
            // it; after that the saved choice governs.
            AppLocale.LoadPreference();
            CurrentLanguage = AppLocale.Language == "zh-CN" ? "zh-CN" : "en";
        }

        internal static string Normalize(string language)
        {
            if (String.IsNullOrWhiteSpace(language)) return "en";
            string value = language.Trim();
            if (value.StartsWith("zh", StringComparison.OrdinalIgnoreCase)) return "zh-CN";
            return "en";
        }

        internal static void SetLanguage(string language)
        {
            Initialize();
            string next = Normalize(language);
            // English and Chinese switch instantly through the same
            // saved choice. Italian wording is applied at startup, so
            // the menu saves an Italian change (in either direction)
            // and asks for a restart instead of calling this.
            AppLocale.Select(next == "zh-CN" ? "zh-CN" : "en-US");
            AppLocale.SavePreference(AppLocale.Language);
            if (next == CurrentLanguage) return;
            CurrentLanguage = next;
            ApplyToOpenForms();
            // Composed reading text (static score rows, cached headings,
            // pattern summaries) is built in the language active at
            // build time; subscribers rebuild it so a switch takes
            // effect immediately, without a restart.
            var handler = LanguageChanged;
            if (handler != null) handler();
        }

        internal static event Action LanguageChanged;

        internal static string StripAmpersand(string text)
        {
            return String.IsNullOrEmpty(text) ? text : text.Replace("&", "");
        }

        // Dictionary value for an English text, regardless of the current
        // language (T() returns English unchanged when not zh-CN, which is
        // useless for "is this text the translation?" checks). Returns the
        // English text itself when there is no dictionary entry.
        internal static string ChineseFor(string english)
        {
            if (String.IsNullOrEmpty(english)) return english;
            string value;
            if (Zh.Words.TryGetValue(StripAmpersand(english), out value)) return value;
            return english;
        }

        // A dictionary value may end in an explicit access-key marker
        // "(&X)" (top-level menus / dialog buttons only). The marker is
        // not part of the displayed text: strip it before placing the
        // key. A spaced " (M)" / " (1)" suffix is NOT a marker and is
        // left alone.
        internal static string StripKeyMarker(string text)
        {
            if (String.IsNullOrEmpty(text) || text.Length < 4) return text;
            if (text[text.Length - 1] != ')') return text;
            if (text[text.Length - 3] != '&' || text[text.Length - 4] != '(') return text;
            string stripped = text.Substring(0, text.Length - 4);
            if (stripped.Length > 0 && stripped[stripped.Length - 1] == ' ')
                stripped = stripped.Substring(0, stripped.Length - 1);
            return stripped;
        }

        // English in, Chinese out when zh-CN is active and the dictionary has
        // the (ampersand-stripped) English text. Otherwise English unchanged.
        internal static string T(string english)
        {
            Initialize();
            if (String.IsNullOrEmpty(english) || CurrentLanguage != "zh-CN") return english;
            string value;
            if (Zh.Words.TryGetValue(StripAmpersand(english), out value)) return value;
            return english;
        }

        // Current-language plain text for an English string: the dictionary
        // value with any explicit "(&X)" access-key marker removed. For
        // titles and other text that never goes through
        // ShortcutAccess.Buttons (which would otherwise normalise the
        // marker into a mnemonic).
        internal static string Plain(string english)
        {
            if (String.IsNullOrEmpty(english)) return english;
            return StripAmpersand(StripKeyMarker(T(english)));
        }

        // ---- menu translation (post pass; see header notes) ----

        private static readonly ConditionalWeakTable<ToolStripItem, string> menuOriginals =
            new ConditionalWeakTable<ToolStripItem, string>();
        private static readonly ConditionalWeakTable<ToolStripItem, string> menuNameOriginals =
            new ConditionalWeakTable<ToolStripItem, string>();
        private static readonly ConditionalWeakTable<ToolStripItem, string> menuDescOriginals =
            new ConditionalWeakTable<ToolStripItem, string>();

        private static string MenuOriginal(ToolStripMenuItem item)
        {
            string original;
            if (menuOriginals.TryGetValue(item, out original)) return original;
            original = item.Text ?? String.Empty;
            menuOriginals.Add(item, original);
            return original;
        }

        private static string MenuNameOriginal(ToolStripMenuItem item)
        {
            string original;
            if (menuNameOriginals.TryGetValue(item, out original)) return original;
            original = item.AccessibleName ?? String.Empty;
            menuNameOriginals.Add(item, original);
            return original;
        }

        private static string MenuDescOriginal(ToolStripMenuItem item)
        {
            string original;
            if (menuDescOriginals.TryGetValue(item, out original)) return original;
            original = item.AccessibleDescription ?? String.Empty;
            menuDescOriginals.Add(item, original);
            return original;
        }

        internal static string MenuOriginalText(ToolStripMenuItem item)
        {
            if (item == null) return String.Empty;
            string original;
            if (menuOriginals.TryGetValue(item, out original)) return original;
            return item.Text ?? String.Empty;
        }

        // Copying a menu item into another menu (composer menu, dialog menu)
        // must carry the English originals with it: a copy created while
        // Chinese is active would otherwise store its Chinese text as its
        // "original" and never switch back to English.
        internal static void SeedMenuItem(ToolStripMenuItem copy, ToolStripMenuItem source)
        {
            if (copy == null || source == null) return;
            string value;
            string existing;
            if (menuOriginals.TryGetValue(source, out value) &&
                !menuOriginals.TryGetValue(copy, out existing))
                menuOriginals.Add(copy, value);
            if (menuNameOriginals.TryGetValue(source, out value) &&
                !menuNameOriginals.TryGetValue(copy, out existing))
                menuNameOriginals.Add(copy, value);
            if (menuDescOriginals.TryGetValue(source, out value) &&
                !menuDescOriginals.TryGetValue(copy, out existing))
                menuDescOriginals.Add(copy, value);
        }

        // Seed the English original for a menu item built from a literal
        // (e.g. the "Return to score" item ScoreWindowNavigation adds):
        // the item is created already translated, so its English text must
        // be recorded explicitly or it could never switch back.
        internal static void SeedMenuOriginal(ToolStripMenuItem item, string englishOriginal)
        {
            if (item == null || String.IsNullOrEmpty(englishOriginal)) return;
            string existing;
            if (!menuOriginals.TryGetValue(item, out existing))
                menuOriginals.Add(item, englishOriginal);
        }

        internal static void ApplyToMenu(MenuStrip menu)
        {
            Initialize();
            if (menu == null || menu.IsDisposed) return;
            try { ApplyToMenuItems(menu.Items, String.Empty); }
            catch { }
        }

        private static void ApplyToMenuItems(ToolStripItemCollection items, string parentRoute)
        {
            var entries = new List<ToolStripMenuItem>();
            foreach (ToolStripItem raw in items)
            {
                var item = raw as ToolStripMenuItem;
                if (item != null) entries.Add(item);
            }
            if (entries.Count == 0) return;

            // First pass: decide the translated plain text and the desired
            // mnemonic for every item, without writing anything yet.
            var planned = new List<MenuPlan>();
            foreach (var item in entries)
            {
                string original = MenuOriginal(item);
                string key = StripAmpersand(original);
                string translated = null;
                if (CurrentLanguage == "zh-CN") Zh.Words.TryGetValue(key, out translated);
                // M-3: drop a trailing "(&X)" marker before computing the
                // plain text. Without this, "ChatGPT(&C)" became plain
                // "ChatGPT(C)" and PlaceMnemonic put '&' before the first
                // 'C', displaying "&ChatGPT(C)".
                string plain = translated == null ? key : StripAmpersand(StripKeyMarker(translated));
                char explicitKey = '\0';
                if (translated != null)
                {
                    int mark = translated.IndexOf('&');
                    if (mark >= 0 && mark + 1 < translated.Length)
                        explicitKey = Char.ToUpperInvariant(translated[mark + 1]);
                }
                char originalKey = OriginalMnemonic(original);
                planned.Add(new MenuPlan
                {
                    Item = item,
                    Original = original,
                    Key = key,
                    Translated = translated,
                    Plain = plain,
                    ExplicitKey = explicitKey,
                    OriginalKey = originalKey
                });
            }

            // Mnemonics of items that keep English text are fixed; reserve them
            // first so a translated sibling can never steal one.
            var used = new HashSet<char>();
            foreach (var plan in planned)
                if (plan.Translated == null && plan.OriginalKey != '\0') used.Add(plan.OriginalKey);

            foreach (var plan in planned)
            {
                if (plan.Translated == null)
                {
                    // Untranslated: keep the current text exactly (English).
                    // On the way back to English, restore the stored original.
                    if (CurrentLanguage != "zh-CN" && plan.Item.Text != plan.Original)
                        plan.Item.Text = plan.Original;
                    plan.FinalKey = plan.OriginalKey;
                    plan.FinalPlain = StripAmpersand(plan.Item.Text);
                    continue;
                }
                char chosen = '\0';
                if (plan.ExplicitKey != '\0' && used.Add(plan.ExplicitKey))
                    chosen = plan.ExplicitKey;
                else if (plan.OriginalKey != '\0' && used.Add(plan.OriginalKey))
                    chosen = plan.OriginalKey;
                else
                    chosen = PickFreeKey(plan.Key, used);
                plan.FinalKey = chosen;
                plan.FinalPlain = plan.Plain;
                // Explicit keys keep the old no-space "(&X)" tail
                // ("文件(&F)"); auto-picked keys use " (&X)" as before.
                plan.Item.Text = PlaceMnemonic(plan.Plain, chosen,
                    plan.ExplicitKey != '\0' && chosen == plan.ExplicitKey);
                if (chosen != '\0') used.Add(chosen);
            }

            // Accessible names/descriptions follow the new text and route.
            // Both are always computed from the STORED English originals:
            // the current text may already be Chinese, and re-splitting it
            // would lose the explanation sentences on the way back.
            foreach (var plan in planned)
            {
                string oldPlain = StripAmpersand(plan.Original);
                string origName = MenuNameOriginal(plan.Item);
                if (!String.IsNullOrEmpty(origName))
                {
                    string wantedName;
                    if (origName.StartsWith(oldPlain, StringComparison.Ordinal))
                        wantedName = plan.FinalPlain +
                            TranslateShortcutSuffix(origName.Substring(oldPlain.Length));
                    else
                        wantedName = TranslateMenuName(origName);
                    if (!String.Equals(plan.Item.AccessibleName, wantedName, StringComparison.Ordinal))
                        plan.Item.AccessibleName = wantedName;
                }
                string origDesc = MenuDescOriginal(plan.Item);
                if (!String.IsNullOrEmpty(origDesc))
                {
                    string wantedDesc = null;
                    string prefix = null;
                    string rest = String.Empty;
                    if (origDesc.StartsWith("Menu keys ", StringComparison.Ordinal) ||
                        origDesc.StartsWith("菜单键 ", StringComparison.Ordinal))
                    {
                        prefix = CurrentLanguage == "zh-CN" ? "菜单键 " : "Menu keys ";
                        rest = AfterFirstSentence(origDesc);
                    }
                    if (prefix != null && plan.FinalKey != '\0')
                    {
                        string route = parentRoute.Length == 0
                            ? "Alt " + plan.FinalKey
                            : parentRoute + (CurrentLanguage == "zh-CN" ? "，然后 " : ", then ") + plan.FinalKey;
                        string translatedRest = CurrentLanguage == "zh-CN"
                            ? TranslateDescriptionRest(rest) : rest;
                        // Round 2 rereview Rm-14: a route-only description
                        // ("Menu keys Alt F, then 8") needs its closing
                        // period in both languages; the stored original has
                        // none and the old code appended nothing.
                        wantedDesc = prefix + route +
                            (translatedRest.Length == 0
                                ? (CurrentLanguage == "zh-CN" ? "。" : ".")
                                : (CurrentLanguage == "zh-CN" ? "。" : ". ") + translatedRest);
                    }
                    else if (prefix != null)
                    {
                        // No access key: keep the stored description as-is.
                        wantedDesc = origDesc;
                    }
                    else
                    {
                        wantedDesc = CurrentLanguage == "zh-CN"
                            ? TranslateDescriptionRest(origDesc) : origDesc;
                    }
                    if (wantedDesc != null &&
                        !String.Equals(plan.Item.AccessibleDescription, wantedDesc, StringComparison.Ordinal))
                        plan.Item.AccessibleDescription = wantedDesc;
                }
                plan.Route = parentRoute.Length == 0 || plan.FinalKey == '\0'
                    ? parentRoute
                    : (parentRoute.Length == 0 ? "Alt " + plan.FinalKey :
                        parentRoute + (CurrentLanguage == "zh-CN" ? "，然后 " : ", then ") + plan.FinalKey);
            }

            foreach (var plan in planned)
            {
                if (plan.Item.DropDownItems.Count > 0)
                    ApplyToMenuItems(plan.Item.DropDownItems,
                        plan.FinalKey == '\0' ? parentRoute :
                        (parentRoute.Length == 0 ? "Alt " + plan.FinalKey :
                        parentRoute + (CurrentLanguage == "zh-CN" ? "，然后 " : ", then ") + plan.FinalKey));
            }
        }

        private sealed class MenuPlan
        {
            public ToolStripMenuItem Item;
            public string Original;
            public string Key;
            public string Translated;
            public string Plain;
            public char ExplicitKey;
            public char OriginalKey;
            public char FinalKey;
            public string FinalPlain;
            public string Route;
        }

        private static char OriginalMnemonic(string text)
        {
            if (String.IsNullOrEmpty(text)) return '\0';
            int mark = text.IndexOf('&');
            if (mark >= 0 && mark + 1 < text.Length)
            {
                char key = Char.ToUpperInvariant(text[mark + 1]);
                if (Char.IsLetterOrDigit(key)) return key;
            }
            return '\0';
        }

        private static char PickFreeKey(string englishKey, HashSet<char> used)
        {
            foreach (char raw in (englishKey ?? String.Empty) + "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789")
            {
                char key = Char.ToUpperInvariant(raw);
                if (Char.IsLetterOrDigit(key) && used.Add(key)) return key;
            }
            return '\0';
        }

        private static string PlaceMnemonic(string plain, char key)
        {
            return PlaceMnemonic(plain, key, false);
        }

        private static string PlaceMnemonic(string plain, char key, bool explicitKey)
        {
            if (key == '\0' || String.IsNullOrEmpty(plain)) return plain;
            string text = plain;
            // M-3 (defensive): a directly-attached trailing "(<key>)"
            // leftover from an explicit "(&X)" value must not survive
            // into the display. Only strip it when attached directly
            // (the char before '(' is not a space): a spaced " (M)" /
            // " (1)" suffix is real menu text and stays.
            string suffix = "(" + key + ")";
            if (text.EndsWith(suffix, StringComparison.Ordinal) &&
                text.Length > suffix.Length &&
                text[text.Length - suffix.Length - 1] != ' ')
                text = text.Substring(0, text.Length - suffix.Length);
            int index = text.ToUpperInvariant().IndexOf(key);
            if (index >= 0) return text.Insert(index, "&");
            return explicitKey ? text + "(&" + key + ")" : text + " (&" + key + ")";
        }

        private static string AfterFirstSentence(string details)
        {
            int cut = details.IndexOf(". ", StringComparison.Ordinal);
            if (cut < 0) return String.Empty;
            return details.Substring(cut + 2);
        }

        // Dictionary value for an English text as plain display text: strip
        // a trailing explicit access-key marker "(&X)" and any '&'.
        private static string PlainChinese(string english)
        {
            if (String.IsNullOrEmpty(english)) return english;
            return StripAmpersand(StripKeyMarker(ChineseFor(english)));
        }

        // ", shortcut Ctrl+O" at the end of a menu AccessibleName becomes
        // ", 快捷键 Ctrl+O" in Chinese; anything else is left alone.
        private static string TranslateShortcutSuffix(string suffix)
        {
            if (String.IsNullOrEmpty(suffix)) return suffix;
            if (suffix.StartsWith(", shortcut ", StringComparison.Ordinal))
                return (CurrentLanguage == "zh-CN" ? ", 快捷键 " : ", shortcut ") +
                    suffix.Substring(", shortcut ".Length);
            return suffix;
        }

        private static string TranslateMenuName(string origName)
        {
            if (String.IsNullOrEmpty(origName)) return origName;
            string baseName = origName;
            string suffix = String.Empty;
            int cut = origName.IndexOf(", shortcut ", StringComparison.Ordinal);
            if (cut >= 0)
            {
                baseName = origName.Substring(0, cut);
                suffix = origName.Substring(cut);
            }
            string translated = CurrentLanguage == "zh-CN"
                ? PlainChinese(baseName) : StripAmpersand(baseName);
            return translated + TranslateShortcutSuffix(suffix);
        }

        // Translate a menu explanation: the whole rest first, then each
        // ". "-separated sentence. A sentence with no dictionary entry
        // stays English, never blank. Translated sentences end in "。" (the
        // dictionary values are written that way); a translated value that
        // somehow ends in no closing punctuation gets one, so joined
        // sentences never run together.
        private static string TranslateDescriptionRest(string rest)
        {
            if (String.IsNullOrEmpty(rest)) return rest;
            string whole;
            if (Zh.Words.TryGetValue(rest, out whole))
                return StripAmpersand(StripKeyMarker(whole));
            string trimmed = rest.EndsWith(".", StringComparison.Ordinal)
                ? rest.Substring(0, rest.Length - 1) : rest;
            if (Zh.Words.TryGetValue(trimmed, out whole))
                return StripAmpersand(StripKeyMarker(whole));
            var pieces = new List<string>();
            int start = 0;
            while (true)
            {
                int cut = rest.IndexOf(". ", start, StringComparison.Ordinal);
                if (cut < 0) { pieces.Add(rest.Substring(start)); break; }
                pieces.Add(rest.Substring(start, cut - start + 1));
                start = cut + 2;
            }
            var result = new System.Text.StringBuilder();
            foreach (string piece in pieces)
            {
                string value;
                if (Zh.Words.TryGetValue(piece, out value) ||
                    Zh.Words.TryGetValue(piece.TrimEnd('.'), out value))
                {
                    string translated = StripAmpersand(StripKeyMarker(value));
                    result.Append(translated);
                    if (translated.Length > 0)
                    {
                        char last = translated[translated.Length - 1];
                        if ("。！？；：）」』”’….".IndexOf(last) < 0 && last != '.')
                            result.Append("。");
                    }
                }
                else
                {
                    result.Append(piece);
                }
            }
            return result.ToString();
        }

        // ---- form/control translation (post pass at end of constructor) ----

        private static readonly ConditionalWeakTable<Control, string> controlOriginals =
            new ConditionalWeakTable<Control, string>();
        private static readonly ConditionalWeakTable<Control, string> accNameOriginals =
            new ConditionalWeakTable<Control, string>();
        private static readonly ConditionalWeakTable<Control, string> accDescOriginals =
            new ConditionalWeakTable<Control, string>();
        private static readonly ConditionalWeakTable<ComboBox, Dictionary<int, string>> comboOriginals =
            new ConditionalWeakTable<ComboBox, Dictionary<int, string>>();

        // The English original of a control's AccessibleName / Text, for
        // lookups keyed by English (F1 context help matches control names).
        // Returns the live value when no original was ever stored.
        internal static string OriginalAccessibleName(Control control)
        {
            if (control == null) return null;
            string original;
            if (accNameOriginals.TryGetValue(control, out original)) return original;
            return control.AccessibleName;
        }

        internal static string OriginalText(Control control)
        {
            if (control == null) return null;
            string original;
            if (controlOriginals.TryGetValue(control, out original)) return original;
            return control.Text;
        }

        // Re-assign a control's text from a fresh static English string and
        // keep it translatable: records the new English as the restore
        // original and shows the current-language text. Use only for static
        // strings, never for runtime data (paths, scores, error text).
        internal static void SetText(Control control, string english)
        {
            if (control == null || control.IsDisposed) return;
            string value = english ?? String.Empty;
            controlOriginals.Remove(control);
            controlOriginals.Add(control, value);
            control.Text = T(value);
        }

        // Composed construction-time text (a sentence with a runtime
        // value inside, so no single dictionary key matches): record
        // the English composition as the restore original and the
        // Chinese composition as its display form, so a language
        // switch swaps between the two instead of capturing the
        // Chinese text as the original.
        private static readonly ConditionalWeakTable<Control, string> composedChinese =
            new ConditionalWeakTable<Control, string>();

        internal static void SetComposedText(Control control, string englishComposed, string chineseComposed)
        {
            if (control == null || control.IsDisposed) return;
            string english = englishComposed ?? String.Empty;
            controlOriginals.Remove(control);
            controlOriginals.Add(control, english);
            composedChinese.Remove(control);
            composedChinese.Add(control, chineseComposed ?? english);
            control.Text = CurrentLanguage == "zh-CN" ? (chineseComposed ?? english) : english;
        }

        // Same idea for a name/description assigned outside construction
        // (a state-dependent description): record the new English as the
        // restore original so a later language switch still translates it.
        internal static void SetAccessibleName(Control control, string english)
        {
            if (control == null || control.IsDisposed) return;
            string value = english ?? String.Empty;
            accNameOriginals.Remove(control);
            accNameOriginals.Add(control, value);
            control.AccessibleName = CurrentLanguage == "zh-CN" ? PlainChinese(value) : StripAmpersand(value);
        }

        internal static void SetAccessibleDescription(Control control, string english)
        {
            if (control == null || control.IsDisposed) return;
            string value = english ?? String.Empty;
            accDescOriginals.Remove(control);
            accDescOriginals.Add(control, value);
            control.AccessibleDescription = T(value);
        }

        // For a name/description whose displayed text is not the Chinese
        // dictionary form of the English (the Italian wording): store
        // the English original for later language switches and show
        // displayText now. A translated value must never be stored as
        // the English original.
        internal static void SetAccessibleName(Control control, string english, string displayText)
        {
            if (control == null || control.IsDisposed) return;
            string value = english ?? String.Empty;
            accNameOriginals.Remove(control);
            accNameOriginals.Add(control, value);
            control.AccessibleName = displayText ?? String.Empty;
        }

        internal static void SetAccessibleDescription(Control control, string english, string displayText)
        {
            if (control == null || control.IsDisposed) return;
            string value = english ?? String.Empty;
            accDescOriginals.Remove(control);
            accDescOriginals.Add(control, value);
            control.AccessibleDescription = displayText ?? String.Empty;
        }

        internal static string AccessibleNameOriginal(Control control)
        {
            if (control == null) return null;
            string original;
            if (accNameOriginals.TryGetValue(control, out original)) return original;
            return control.AccessibleName;
        }

        internal static void ApplyToForm(Form form)
        {
            Initialize();
            if (form == null || form.IsDisposed) return;
            try
            {
                TranslateControlText(form);
                ApplyToFormControls(form.Controls);
            }
            catch { }
        }

        private static void ApplyToFormControls(Control.ControlCollection controls)
        {
            if (controls == null) return;
            foreach (Control control in controls)
            {
                if (control is MenuStrip || control is ToolStrip) continue;
                TranslateControlText(control);
                var combo = control as ComboBox;
                if (combo != null) TranslateComboItems(combo);
                if (control.Controls.Count > 0) ApplyToFormControls(control.Controls);
            }
        }

        private static void TranslateControlText(Control control)
        {
            string original;
            if (!controlOriginals.TryGetValue(control, out original))
            {
                original = control.Text ?? String.Empty;
                controlOriginals.Add(control, original);
            }
            // Text: only when the control had construction-time text. An
            // empty Text must NOT skip the name/description below: many
            // input controls (text boxes, lists) have empty Text and all
            // their readable wording in AccessibleName.
            if (!String.IsNullOrEmpty(original))
            {
                // M-1: only rewrite text that is still the construction-time
                // original (or its translation). Anything else is runtime
                // data and must be left alone: a status message (statusBox
                // is assigned at runtime all over the app), a real saved path
                // (savedFileBox would show "尚未保存" over a real path),
                // a score summary (introLabel), or text the user typed
                // (customTuningBox input would be lost). Overwriting any
                // of those shows a wrong fact or destroys user input.
                string current = control.Text ?? String.Empty;
                string chinese = ChineseFor(original);
                string composed;
                if (composedChinese.TryGetValue(control, out composed)) chinese = composed;
                // Round 2 rereview RM-04: a TabPage title never takes an
                // access-key marker (its "&" would show literally), so
                // TabPages use the plain translation; accept that plain
                // form as a still-static current text on the way back.
                string plainChinese = PlainChinese(original);
                bool isStatic =
                    String.Equals(current, original, StringComparison.Ordinal) ||
                    String.Equals(current, StripAmpersand(original), StringComparison.Ordinal) ||
                    String.Equals(current, chinese, StringComparison.Ordinal) ||
                    String.Equals(current, StripAmpersand(chinese), StringComparison.Ordinal) ||
                    String.Equals(current, plainChinese, StringComparison.Ordinal);
                if (isStatic)
                {
                    string wanted = CurrentLanguage == "zh-CN"
                        ? (control is TabPage ? plainChinese : T(original))
                        : original;
                    if (!String.Equals(control.Text, wanted, StringComparison.Ordinal))
                        control.Text = wanted;
                }
            }
            // AccessibleName: independent original table (round 2). Many
            // names differ from Text, so the Text original cannot stand in
            // for them. Same M-1 guard as Text: only rewrite a name that is
            // still its construction-time original (or its translation).
            string nameOriginal;
            if (!accNameOriginals.TryGetValue(control, out nameOriginal))
            {
                nameOriginal = control.AccessibleName ?? String.Empty;
                accNameOriginals.Add(control, nameOriginal);
            }
            if (!String.IsNullOrEmpty(nameOriginal))
                TranslateAccessibleName(control, nameOriginal);
            // AccessibleDescription: independent original table, same guard.
            // Descriptions assigned at runtime (state-dependent text) no
            // longer match the stored original and are left alone.
            string descOriginal;
            if (!accDescOriginals.TryGetValue(control, out descOriginal))
            {
                descOriginal = control.AccessibleDescription ?? String.Empty;
                accDescOriginals.Add(control, descOriginal);
            }
            if (!String.IsNullOrEmpty(descOriginal))
                TranslateAccessibleDescription(control, descOriginal);
        }

        private static void SplitAltSuffix(string text, out string baseText, out string suffix)
        {
            baseText = text ?? String.Empty;
            suffix = String.Empty;
            if (String.IsNullOrEmpty(baseText)) return;
            var match = System.Text.RegularExpressions.Regex.Match(
                baseText, @", Alt [A-Za-z0-9]$");
            if (match.Success)
            {
                suffix = match.Value;
                baseText = baseText.Substring(0, match.Index);
            }
        }

        private static void TranslateAccessibleName(Control control, string original)
        {
            string current = control.AccessibleName ?? String.Empty;
            if (String.IsNullOrEmpty(current)) return;
            string curBase, curSuffix;
            SplitAltSuffix(current, out curBase, out curSuffix);
            string origBase, origSuffix;
            SplitAltSuffix(original, out origBase, out origSuffix);
            string origPlain = StripAmpersand(origBase);
            string origChinese = PlainChinese(origBase);
            bool matches =
                String.Equals(curBase, origPlain, StringComparison.Ordinal) ||
                String.Equals(curBase, StripAmpersand(origChinese), StringComparison.Ordinal);
            if (!matches) return;
            string wantedBase = CurrentLanguage == "zh-CN"
                ? StripAmpersand(origChinese) : origPlain;
            string wanted = wantedBase + curSuffix;
            if (!String.Equals(current, wanted, StringComparison.Ordinal))
                control.AccessibleName = wanted;
        }

        private static void TranslateAccessibleDescription(Control control, string original)
        {
            string current = control.AccessibleDescription ?? String.Empty;
            if (String.IsNullOrEmpty(current)) return;
            string origChinese = ChineseFor(original);
            bool matches =
                String.Equals(current, original, StringComparison.Ordinal) ||
                String.Equals(current, origChinese, StringComparison.Ordinal);
            if (!matches) return;
            string wanted = CurrentLanguage == "zh-CN" ? T(original) : original;
            if (!String.Equals(current, wanted, StringComparison.Ordinal))
                control.AccessibleDescription = wanted;
        }

        private static void TranslateComboItems(ComboBox combo)
        {
            if (combo == null || combo.IsDisposed) return;
            if (combo.Tag as string == "LocNoTranslate") return;
            Dictionary<int, string> originals;
            if (!comboOriginals.TryGetValue(combo, out originals))
            {
                originals = new Dictionary<int, string>();
                comboOriginals.Add(combo, originals);
            }
            for (int i = 0; i < combo.Items.Count; i++)
            {
                string current = combo.Items[i] as string;
                if (current == null) continue;
                string baseText;
                string stored;
                if (originals.TryGetValue(i, out stored))
                {
                    // M-2: Items may have been rebuilt since the original
                    // was stored (musicalPartSelector does Items.Clear()
                    // + AddRange on every score change). Only reuse the
                    // stored original when the current text still is
                    // that original or its translation; otherwise the
                    // current text is a new original (a new part name),
                    // and translating the stale one would overwrite it.
                    string storedChinese = ChineseFor(stored);
                    bool matchesStored =
                        String.Equals(current, stored, StringComparison.Ordinal) ||
                        String.Equals(current, StripAmpersand(stored), StringComparison.Ordinal) ||
                        String.Equals(current, storedChinese, StringComparison.Ordinal) ||
                        String.Equals(current, StripAmpersand(storedChinese), StringComparison.Ordinal);
                    baseText = matchesStored ? stored : current;
                }
                else baseText = current;
                string wanted = CurrentLanguage == "zh-CN" ? T(baseText) : baseText;
                if (!String.Equals(current, wanted, StringComparison.Ordinal))
                    combo.Items[i] = wanted;
                if (!String.Equals(wanted, baseText, StringComparison.Ordinal))
                    originals[i] = baseText;
                else
                    originals.Remove(i);
            }
            // Drop stored originals for indices that no longer exist.
            var stale = new List<int>();
            foreach (int key in originals.Keys)
                if (key < 0 || key >= combo.Items.Count) stale.Add(key);
            foreach (int key in stale) originals.Remove(key);
        }

        internal static void ApplyToOpenForms()
        {
            try
            {
                var open = new List<Form>();
                foreach (Form form in Application.OpenForms) open.Add(form);
                foreach (Form form in open)
                {
                    if (form == null || form.IsDisposed) continue;
                    try { if (form.MainMenuStrip != null) ApplyToMenu(form.MainMenuStrip); }
                    catch { }
                    try { ApplyToForm(form); }
                    catch { }
                }
            }
            catch { }
        }
    }
}
