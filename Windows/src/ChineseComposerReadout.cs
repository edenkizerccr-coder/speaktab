using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // Display-time Simplified Chinese counterpart of
    // ItalianComposerReadout: composer event, span, bar and proposal
    // descriptions composed in Chinese when the interface language is
    // zh-CN. Stored documents and English originals are untouched.
    internal static class ChineseComposerReadout
    {
        internal static string PartKind(string kind)
        {
            switch (kind)
            {
                case "Piano": return "钢琴";
                case "Guitar": return "吉他";
                case "Voice": return "声乐";
                case "Violin": return "小提琴";
                case "Harp": return "竖琴";
                case "Percussion": return "打击乐";
                case "Bass": return "贝斯";
                case "Ukulele": return "尤克里里";
                default: return kind;
            }
        }

        internal static string DescribeSpan(ComposerDocument score, ComposerSpan span)
        {
            string kind = span.Kind == "pedal" ? "踏板" : span.Kind == "slur" ? "连音线" :
                span.Kind == "crescendo" ? "渐强" : span.Kind == "diminuendo" ? "渐弱" : span.Kind;
            string result = score.Parts.First(part => part.Id == span.PartId).Name + "，" + kind +
                "，第" + span.StartMeasure + "小节第" +
                span.StartBeat.ToString("0.########", CultureInfo.InvariantCulture) +
                "拍至第" + span.EndMeasure + "小节第" +
                span.EndBeat.ToString("0.########", CultureInfo.InvariantCulture) + "拍";
            if (span.Kind == "crescendo" || span.Kind == "diminuendo")
                result += "，由" + span.FromDynamic + "至" + span.ToDynamic;
            return result + (span.Kind == "pedal" ? "，钢琴两谱表" :
                "，第" + span.Staff + "谱表，第" + span.Voice + "声部");
        }

        internal static string DescribeBar(ComposerBar bar)
        {
            string inherited = "沿用";
            string meter = (bar.Numerator == 0 ? inherited : bar.Numerator.ToString(CultureInfo.InvariantCulture)) +
                "/" + (bar.Denominator == 0 ? inherited : bar.Denominator.ToString(CultureInfo.InvariantCulture));
            string result = "拍号" + meter + "，速度" +
                (bar.Tempo == 0 ? inherited : bar.Tempo.ToString(CultureInfo.InvariantCulture)) +
                "，调号" + (bar.KeyFifths.HasValue
                    ? ChineseKey(ComposerDialogs.KeyNames()[bar.KeyFifths.Value + 7]) : inherited);
            if (bar.RepeatStart) result += "，反复开始";
            if (bar.RepeatEnd) result += "，反复结束，共" + bar.RepeatCount + "遍";
            if (!String.IsNullOrEmpty(bar.Words)) result += "；书面指示：" + bar.Words;
            return result;
        }

        private static string ChineseKey(string englishKey)
        {
            return StaffNotation.ChineseKeySignatureText(englishKey);
        }

        internal static string ChineseExplanation(string explanation)
        {
            if (String.IsNullOrWhiteSpace(explanation)) return explanation;
            string whole = Loc.T(explanation);
            if (!String.Equals(whole, explanation, StringComparison.Ordinal)) return whole;
            var m = Regex.Match(explanation, @"^Add the explicitly chosen (natural|artificial) harmonic\. The touch and sounding pitch are retained; no change is applied until Apply\.$");
            if (m.Success) return "添加明确选择的" + (m.Groups[1].Value == "natural" ? "自然" : "人工") + "泛音。触弦位置与实际发声音高被保留；在应用前不应用任何更改。";
            m = Regex.Match(explanation, @"^Change the written (\w+) markings at the selected event\. Entered pitches and durations are unchanged\.$");
            if (m.Success) return "更改所选事件处书面的" + PartKind(m.Groups[1].Value) + "标记。输入的音高与时值不变。";
            m = Regex.Match(explanation, @"^Copy verse (\d+) from (.+) to (\d+) aligned vocal notes\. (\d+) destinations were skipped because timing did not match or existing words were protected\. This does not create notes or harmonize music\. Review each destination and any syllable held across later notes\.$");
            if (m.Success) return "将第" + m.Groups[1].Value + "段从" + m.Groups[2].Value + "复制到" + m.Groups[3].Value + "个对齐的声乐音符。" + m.Groups[4].Value + "个目标被跳过，因为时值不匹配或现有词受保护。这不创建音符或配和声。检查每个目标与任何跨后续音符保持的音节。";
            m = Regex.Match(explanation, @"^Repeat the specified guitar pattern once per measure\. Each symbol is one (.+)\. Hyphens are rests\. Review the actual notes and strum directions\.$");
            if (m.Success) return "每小节重复一次指定的吉他模式。每个符号是一个" + Loc.T(m.Groups[1].Value) + "。连字符是休止。检查实际音符与扫弦方向。";
            m = Regex.Match(explanation, @"^(Copy measures|Insert measures|Delete measures|Transpose passage|Set measure directions or signature)\. Review all affected events before applying\.$");
            if (m.Success) return Loc.T(m.Groups[1].Value) + Loc.T(". Review all affected events before applying.");
            if (explanation.StartsWith("Change the score's starting time signature and key signature. ", StringComparison.Ordinal))
            {
                string rest = explanation.Substring("Change the score's starting time signature and key signature. ".Length);
                string tail = " Existing notes keep their stated measures and beats; review the proposed score for any timing conflicts.";
                string scope = rest.EndsWith(tail, StringComparison.Ordinal) ? rest.Substring(0, rest.Length - tail.Length) : rest;
                return Loc.T("Change the score's starting time signature and key signature. ") + Loc.T(scope) + Loc.T(tail);
            }
            return explanation;
        }

        internal static string Difference(ComposerDocument before, ComposerDocument after, string explanation)
        {
            var text = new StringBuilder();
            if (!String.IsNullOrWhiteSpace(explanation)) text.AppendLine("提议说明：" + ChineseExplanation(explanation)).AppendLine();
            if (ComposerJson.Write(before.Settings) != ComposerJson.Write(after.Settings))
            {
                ComposerSettings settings = after.Settings;
                text.AppendLine("乐谱设置：" + settings.Title + "，" +
                    settings.Numerator + "/" + settings.Denominator + "，调号" +
                    ChineseKey(ComposerDialogs.KeyNames()[settings.KeyFifths + 7]) +
                    "，Nashville大调主音" + (String.IsNullOrEmpty(settings.NashvilleTonic)
                        ? "未设置" : settings.NashvilleTonic + "大调") +
                    "，每分钟" + settings.Tempo + "四分音符，共" + settings.Measures + "小节，" +
                    (settings.PickupTicks == 0 ? "无弱起" :
                        "弱起" + (settings.PickupTicks / (decimal)ScoreComposer.Quarter).ToString("0.########", CultureInfo.InvariantCulture) +
                        "个四分音符") + "。");
            }
            foreach (ComposerPart part in after.Parts)
            {
                ComposerPart prior = before.Parts.FirstOrDefault(item => item.Id == part.Id);
                if (prior != null && ComposerJson.Write(part) == ComposerJson.Write(prior)) continue;
                text.AppendLine((prior == null ? "添加声部：" : "修改声部：") + part.Name + " — " +
                    PartKind(part.Kind) + "，" + (part.Tablature ? "六线谱" : "五线谱记谱") +
                    (ComposerInstruments.Fretted(part) ? "，变调夹第" + part.Capo + "品" +
                        "，空弦" + String.Join(" ", part.Tuning.Select(t => ItalianMusicReadout.PitchLabel(t)).ToArray()) : ""));
            }
            foreach (ComposerPart part in before.Parts.Where(item => !after.Parts.Any(next => next.Id == item.Id)))
                text.AppendLine("删除声部：" + part.Name);
            foreach (ComposerBar bar in after.Bars)
            {
                ComposerBar prior = before.Bars.FirstOrDefault(item => item.Number == bar.Number);
                if (prior == null || ComposerJson.Write(prior) != ComposerJson.Write(bar))
                    text.AppendLine("第" + bar.Number + "小节：" + DescribeBar(bar));
            }
            foreach (ComposerBar bar in before.Bars.Where(item => !after.Bars.Any(next => next.Number == item.Number)))
                text.AppendLine("删除第" + bar.Number + "小节设置");
            foreach (ComposerEvent ev in before.Events)
            {
                ComposerEvent next = after.Events.FirstOrDefault(item => item.Id == ev.Id);
                if (next == null) text.AppendLine("删除：" + Describe(before, ev));
                else if (ComposerJson.Write(next) != ComposerJson.Write(ev))
                    text.AppendLine("修改前：" + Describe(before, ev) + "\r\n修改后：" + Describe(after, next));
            }
            foreach (ComposerEvent ev in after.Events.Where(item => !before.Events.Any(prior => prior.Id == item.Id)))
                text.AppendLine("添加：" + Describe(after, ev));
            foreach (ComposerSpan span in before.Spans)
            {
                ComposerSpan next = after.Spans.FirstOrDefault(item => item.Id == span.Id);
                if (next == null) text.AppendLine("删除表现记号：" + DescribeSpan(before, span));
                else if (ComposerJson.Write(next) != ComposerJson.Write(span))
                    text.AppendLine("表现记号修改前：" + DescribeSpan(before, span) +
                        "\r\n表现记号修改后：" + DescribeSpan(after, next));
            }
            foreach (ComposerSpan span in after.Spans.Where(item => !before.Spans.Any(prior => prior.Id == item.Id)))
                text.AppendLine("添加表现记号：" + DescribeSpan(after, span));
            foreach (string warning in ScoreComposer.Validate(after)) text.AppendLine("警告：" + warning);
            return text.ToString();
        }

        private static string SyllableKind(string value)
        {
            switch (value)
            {
                case "begin": return "词首音节";
                case "middle": return "词中音节";
                case "end": return "词末音节";
                case "single": return "单音节词";
                default: return value;
            }
        }

        private static string Articulation(string value)
        {
            switch (value)
            {
                case "accent": return "重音";
                case "strong-accent": return "强重音";
                case "staccato": return "断音";
                case "staccatissimo": return "特断音";
                case "tenuto": return "保持音";
                case "marcato": return "重音";
                default: return value;
            }
        }

        private static string PlayingMark(string value)
        {
            switch (value)
            {
                case "hammer-on": return "击弦";
                case "pull-off": return "勾弦";
                case "slide": return "滑音";
                case "up": return "向上";
                case "down": return "向下";
                case "slight vibrato": return "轻颤音";
                case "wide vibrato": return "宽颤音";
                case "bend": return "推弦";
                case "bend release": return "推弦回落";
                case "pre-bend": return "预推弦";
                case "pre-bend release": return "预推弦回落";
                default: return value;
            }
        }

        private static string Gesture(ComposerEvent ev)
        {
            if (String.IsNullOrWhiteSpace(ev.Gesture)) return String.Empty;
            string value = ev.Gesture;
            if (value.EndsWith(" pitch", StringComparison.Ordinal))
                return PlayingMark(value.Split(' ')[0]) + "至" +
                    ItalianMusicReadout.PitchLabel(ScoreComposer.PitchName(ev.GestureValue));
            if (value.EndsWith(" fret", StringComparison.Ordinal))
                return PlayingMark(value.Split(' ')[0]) + "至第" + ev.GestureValue + "品";
            if (value.Contains("bend"))
                return PlayingMark(value) + (ev.GestureValue == 1 ? "一个半音" :
                    ev.GestureValue == 2 ? "一个全音" : "");
            return PlayingMark(value);
        }

        private static string Pitch(ComposerPitch note)
        {
            string name = note.PercussionKey >= 0
                ? ItalianMusicReadout.ChinesePercussionNames(ComposerPercussion.Name(note.PercussionKey))
                : ItalianMusicReadout.PitchLabel(ScoreComposer.NoteName(note));
            var text = new StringBuilder(name);
            if (note.String > 0)
                text.Append("（").Append(note.String).Append("弦").Append(note.Fret).Append("品）");
            if (!String.IsNullOrWhiteSpace(note.Harmonic))
                text.Append("；").Append(note.Harmonic == "natural" ? "自然泛音" :
                    note.Harmonic == "artificial" ? "人工泛音" : note.Harmonic)
                    .Append("，轻触第").Append(note.HarmonicTouch).Append("品");
            if (note.TieNext) text.Append("，与下一音连音");
            if (note.Finger >= 0) text.Append("，指法").Append(note.Finger);
            if (note.ViolinString > 0) text.Append("，小提琴第").Append(note.ViolinString).Append("弦");
            return text.ToString();
        }

        internal static string Describe(ComposerDocument score, ComposerEvent ev)
        {
            ComposerPart part = score.Parts.First(p => p.Id == ev.PartId);
            var text = new StringBuilder(part.Name);
            text.Append("，第").Append(ev.Measure).Append("小节，第")
                .Append(ev.Beat.ToString("0.########", CultureInfo.InvariantCulture)).Append("拍");
            if (ComposerInstruments.GrandStaff(part))
                text.Append(ev.Staff == 2 ? "，低音谱表" : "，高音谱表");
            else text.Append("，单谱表");
            text.Append("，第").Append(ev.Voice).Append("节奏线：");
            text.Append(ev.Rest ? "休止" : String.Join("加", ev.Pitches.Select(Pitch).ToArray()));
            text.Append("，").Append(StaffNotation.ChineseDurationPhrase(ev.Duration));
            if (ev.TupletActual != ev.TupletNormal)
                text.Append("，连音组").Append(ev.TupletActual).Append("比").Append(ev.TupletNormal);
            foreach (ComposerLyric lyric in ev.Lyrics)
            {
                text.Append("；");
                if (ev.Lyrics.Count > 1) text.Append("第").Append(lyric.Verse).Append("段：");
                else text.Append("歌词：");
                text.Append(lyric.Text).Append("（").Append(SyllableKind(lyric.Syllabic)).Append('）');
            }
            if (!String.IsNullOrWhiteSpace(ev.ChordSymbol)) text.Append("；和弦标记").Append(ev.ChordSymbol);
            if (!String.IsNullOrWhiteSpace(ev.Dynamic)) text.Append("；力度").Append(ev.Dynamic);
            if (!String.IsNullOrWhiteSpace(ev.Articulation)) text.Append("；").Append(Articulation(ev.Articulation));
            if (!String.IsNullOrWhiteSpace(ev.Stroke))
                text.Append("；").Append(ev.Stroke == "down" ? "下扫" : ev.Stroke == "up" ? "上扫" : ev.Stroke).Append("弦");
            if (ev.Muted) text.Append("；手掌闷音");
            if (!String.IsNullOrWhiteSpace(ev.Legato))
                text.Append("；自前一音").Append(PlayingMark(ev.Legato));
            if (!String.IsNullOrWhiteSpace(ev.Words)) text.Append("；书面指示：").Append(ev.Words);
            if (!String.IsNullOrWhiteSpace(ev.Bow)) text.Append("；弓法").Append(PlayingMark(ev.Bow));
            if (!String.IsNullOrWhiteSpace(ev.HarpPedals)) text.Append("；竖琴踏板").Append(ev.HarpPedals);
            if (ev.Fermata) text.Append("；延长记号");
            if (!String.IsNullOrWhiteSpace(ev.Arpeggio)) text.Append("；琶音").Append(PlayingMark(ev.Arpeggio));
            if (!String.IsNullOrWhiteSpace(ev.Gesture))
                text.Append("；手势").Append(Gesture(ev));
            return text.ToString();
        }
    }
}
