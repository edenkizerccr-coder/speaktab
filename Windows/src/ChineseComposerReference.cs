using System;
using System.Collections.Generic;

namespace AccessibleGuitarTabReader
{
    // Simplified-Chinese composer language reference, mirroring
    // ComposerLanguageReference section by section (same paragraph
    // order, so the piano variant keeps the same paragraphs). Typed
    // example phrases stay in English because the composer accepts
    // English musical words. Falls back to the English reference if
    // the embedded Chinese text is unavailable.
    internal static class ChineseComposerReference
    {
        private static Dictionary<string, string> sections;

        private static string Section(string key)
        {
            if (sections == null)
            {
                sections = new Dictionary<string, string>(StringComparer.Ordinal);
                string text = SpeakTabAppGuide.EmbeddedResourceText("SpeakTabHelp.composer_reference_zh-CN");
                if (text != null)
                {
                    string current = null;
                    var body = new List<string>();
                    foreach (string raw in text.Replace("\r", "").Split('\n'))
                    {
                        if (raw.StartsWith("@@", StringComparison.Ordinal))
                        {
                            if (current != null) sections[current] = String.Join("\r\n", body.ToArray()).Trim();
                            current = raw.Substring(2).Trim();
                            body.Clear();
                        }
                        else if (current != null) body.Add(raw);
                    }
                    if (current != null) sections[current] = String.Join("\r\n", body.ToArray()).Trim();
                }
            }
            string value;
            return sections.TryGetValue(key, out value) ? value : null;
        }

        internal static string Text
        {
            get
            {
                string intro = Section("INTRO");
                if (intro == null) return ComposerLanguageReference.Text;
                return intro + "\r\n\r\n" + Section("ENTRYROUTE") + "\r\n\r\n" + Section("PITCHES") +
                    "\r\n\r\n" + Section("LENGTHS") + "\r\n\r\n" + Section("FRETTED") + "\r\n\r\n" +
                    Section("EVENTEDITING") + "\r\n\r\n" + Section("DYNAMICS") + "\r\n\r\n" +
                    Section("VOCAL") + "\r\n\r\n" + Section("CORRECTION") + "\r\n\r\n" + Section("EXCHANGE");
            }
        }

        internal static string PianoText
        {
            get
            {
                string header = Section("PIANOHEADER");
                if (header == null) return ComposerLanguageReference.PianoText;
                return header + "\r\n\r\n" + PianoParagraphs(Section("ENTRYROUTE")) + "\r\n\r\n" +
                    PianoParagraphs(Section("PITCHES")) + "\r\n\r\n" + PianoParagraphs(Section("LENGTHS")) +
                    "\r\n\r\n" + Section("PIANOEXACT") + "\r\n\r\n" + Section("PIANOTIES") + "\r\n\r\n" +
                    PianoParagraphs(Section("DYNAMICS")) + "\r\n\r\n" + PianoParagraphs(Section("CORRECTION"));
            }
        }

        // Same paragraph selection as ComposerLanguageReference
        // .PianoParagraphs: drop the sounding-pitch paragraph and use
        // the piano wording of the number-words and half-beat
        // sentences.
        private static string PianoParagraphs(string section)
        {
            if (section == null) return String.Empty;
            var result = new List<string>();
            foreach (string paragraph in section.Split(new[] { "\r\n\r\n" }, StringSplitOptions.None))
            {
                if (paragraph.StartsWith("所有有音高的声部都使用实际发声音高。", StringComparison.Ordinal)) continue;
                result.Add(paragraph
                    .Replace("对于位置、谱表、节奏线、弦与品，在其完整标签之后可接受 zero 到 nine 的英文数字词，如 measure two 或 fret three。",
                        "对于位置、谱表与节奏线，在其完整标签之后可接受 zero 到 nine 的英文数字词，如 measure two。")
                    .Replace("数字与口语的半拍长度适用于钢琴与吉他：", "数字与口语的半拍长度适用："));
            }
            return String.Join("\r\n\r\n", result.ToArray());
        }
    }
}
