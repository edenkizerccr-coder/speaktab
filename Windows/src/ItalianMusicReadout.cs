using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader
{
    // Generate Italian music prose from typed score fields. Source titles,
    // chord symbols, lyrics, and directions remain exactly as supplied.
    internal static class ItalianMusicReadout
    {
        private static readonly string[] Solfege =
            { "Do", "Do diesis", "Re", "Mi bemolle", "Mi", "Fa", "Fa diesis", "Sol", "La bemolle", "La", "Si bemolle", "Si" };
        private static readonly string[] Letters =
            { "C", "C sharp", "D", "E flat", "E", "F", "F sharp", "G", "A flat", "A", "B flat", "B" };

        // Chinese names for the generated General MIDI percussion labels.
        // Source-supplied custom names that are not standard GM names pass
        // through unchanged.
        internal static string ChinesePercussionNames(string result)
        {
            var names = new[] {
                new[]{"Acoustic Bass Drum","原声底鼓"}, new[]{"Bass Drum 1","底鼓1"},
                new[]{"Side Stick","边击"}, new[]{"Acoustic Snare","原声小军鼓"},
                new[]{"Hand Clap","拍手"}, new[]{"Electric Snare","电子小军鼓"},
                new[]{"Low Floor Tom","低落地通鼓"}, new[]{"Closed Hi-Hat","闭合踩镲"},
                new[]{"High Floor Tom","高落地通鼓"}, new[]{"Pedal Hi-Hat","踩镲踏板"},
                new[]{"Low-Mid Tom","中低通鼓"}, new[]{"Hi-Mid Tom","中高通鼓"},
                new[]{"Low Tom","低通鼓"}, new[]{"Open Hi-Hat","开放踩镲"},
                new[]{"Crash Cymbal 1","吊镲1"}, new[]{"Crash Cymbal 2","吊镲2"},
                new[]{"Ride Cymbal 1","叮叮镲1"}, new[]{"Ride Cymbal 2","叮叮镲2"},
                new[]{"High Tom","高通鼓"}, new[]{"Chinese Cymbal","中国镲"},
                new[]{"Ride Bell","镲铃"}, new[]{"Tambourine","铃鼓"},
                new[]{"Splash Cymbal","水镲"}, new[]{"Cowbell","牛铃"},
                new[]{"Vibraslap","颤音器"}, new[]{"Hi Bongo","高邦戈鼓"},
                new[]{"Low Bongo","低邦戈鼓"}, new[]{"Mute Hi Conga","闷高康加鼓"},
                new[]{"Open Hi Conga","开高康加鼓"}, new[]{"Low Conga","低康加鼓"},
                new[]{"High Timbale","高天巴鼓"}, new[]{"Low Timbale","低天巴鼓"},
                new[]{"High Agogo","高阿哥哥铃"}, new[]{"Low Agogo","低阿哥哥铃"},
                new[]{"Cabasa","卡巴萨"}, new[]{"Maracas","沙锤"},
                new[]{"Short Whistle","短哨"}, new[]{"Long Whistle","长哨"},
                new[]{"Short Guiro","短刮瓜"}, new[]{"Long Guiro","长刮瓜"},
                new[]{"Claves","音棒"}, new[]{"Hi Wood Block","高木鱼"},
                new[]{"Low Wood Block","低木鱼"}, new[]{"Mute Cuica","闷库伊卡鼓"},
                new[]{"Open Cuica","开库伊卡鼓"}, new[]{"Mute Triangle","闷三角铁"},
                new[]{"Open Triangle","开三角铁"},
                new[]{"Snare drum","小军鼓"}, new[]{"Bass drum","底鼓"},
                new[]{"Kick drum","底鼓"}, new[]{"Snare hit","小军鼓击打"}
            };
            foreach (var pair in names)
                result = Regex.Replace(result, @"\b" + Regex.Escape(pair[0]) + @"\b", pair[1], RegexOptions.IgnoreCase);
            result = Regex.Replace(result, @"\bPercussion hit (\d+)\b", "打击乐击打$1", RegexOptions.IgnoreCase);
            result = Regex.Replace(result, @"\bPercussion hit\b", "打击乐击打", RegexOptions.IgnoreCase);
            result = Regex.Replace(result, @"\bHit in ", "击打（声部：", RegexOptions.IgnoreCase);
            return result;
        }

        internal static string NoteName(int midi)
        {
            if (midi < 0 || midi > 127) return AppLocale.Language == "it-IT" ? "altezza non disponibile" : "pitch unavailable";
            return (AppLocale.UseSolfege ? Solfege : Letters)[midi % 12] +
                (midi / 12 - 1).ToString(CultureInfo.InvariantCulture);
        }

        private static string WrittenName(string name)
        {
            if (!AppLocale.UseSolfege) return name;
            var match = Regex.Match((name ?? "").Trim(), @"^(?<step>[A-Ga-g])(?<acc>bb|##|x|b|#|♭|♯)?(?<oct>-?\d+)$");
            if (!match.Success) return name;
            string step = match.Groups["step"].Value.ToUpperInvariant();
            string baseName = new Dictionary<string, string> {
                { "C", "Do" }, { "D", "Re" }, { "E", "Mi" }, { "F", "Fa" },
                { "G", "Sol" }, { "A", "La" }, { "B", "Si" }
            }[step];
            string accidental = match.Groups["acc"].Value;
            string suffix = accidental == "b" || accidental == "♭" ? " bemolle" :
                accidental == "bb" ? " doppio bemolle" :
                accidental == "#" || accidental == "♯" ? " diesis" :
                accidental == "##" || accidental == "x" ? " doppio diesis" : "";
            return baseName + suffix + match.Groups["oct"].Value;
        }

        internal static string PitchName(string name)
        {
            return WrittenName(name);
        }

        // Pass only app-generated pitch labels here, never lyrics, titles, source
        // directions, or chord symbols. It preserves written enharmonic spelling.
        internal static string PitchLabel(string generatedLabel)
        {
            if (String.IsNullOrEmpty(generatedLabel)) return generatedLabel;
            string changed = AppLocale.UseSolfege ? Regex.Replace(generatedLabel,
                @"(?<![A-Za-z0-9])(?<pitch>[A-Ga-g](?:\s+(?:double\s+)?(?:sharp|flat)|[#bx♭♯]{1,2})?-?\d+)(?![A-Za-z0-9])",
                match => WrittenName(Regex.Replace(match.Groups["pitch"].Value,
                    @"\s+double\s+sharp(?=-?\d+$)", "##", RegexOptions.IgnoreCase)
                    .Replace(" sharp", "#").Replace(" flat", "b"))) : generatedLabel;
            if (AppLocale.Language == "it-IT")
                return Regex.Replace(changed, @"\bsounds\b", "suona", RegexOptions.IgnoreCase);
            if (Loc.IsChinese)
            {
                // Pitch labels keep letter+octave (C5); only the
                // generated English wrappers around them localize.
                changed = Regex.Replace(changed, @"(?<=[A-Ga-g]) double sharp(?=-?\d)", "##",
                    RegexOptions.IgnoreCase);
                changed = Regex.Replace(changed, @"(?<=[A-Ga-g]) double flat(?=-?\d)", "bb",
                    RegexOptions.IgnoreCase);
                changed = Regex.Replace(changed, @"(?<=[A-Ga-g]) sharp(?=-?\d)", "#",
                    RegexOptions.IgnoreCase);
                changed = Regex.Replace(changed, @"(?<=[A-Ga-g]) flat(?=-?\d)", "b",
                    RegexOptions.IgnoreCase);
                changed = Regex.Replace(changed, @"\(sounds ([^)]+)\)", "（实际音高$1）",
                    RegexOptions.IgnoreCase);
                changed = Regex.Replace(changed, @"\bpitch not supplied\b", "未提供音高",
                    RegexOptions.IgnoreCase);
                changed = Regex.Replace(changed, @"\bpitch unavailable\b", "音高不可用",
                    RegexOptions.IgnoreCase);
                changed = Regex.Replace(changed, @"\bUnpitched percussion\b", "无音高打击乐",
                    RegexOptions.IgnoreCase);
                changed = ChinesePercussionNames(changed);
            }
            return changed;
        }

        internal static string Pitch(PlaybackNote note)
        {
            if (note == null) return AppLocale.Language == "it-IT" ? "altezza non disponibile" : Loc.IsChinese ? "音高不可用" : "pitch unavailable";
            if (note.IsPercussion)
                return String.IsNullOrWhiteSpace(note.UnpitchedName)
                    ? (AppLocale.Language == "it-IT" ? "percussione senza altezza" : Loc.IsChinese ? "无音高打击乐" : "unpitched percussion")
                    : Loc.IsChinese ? ChinesePercussionNames(note.UnpitchedName.Trim()) : note.UnpitchedName.Trim();
            int writtenMidi = note.WrittenMidi >= 0 ? note.WrittenMidi : note.Midi;
            string written = String.IsNullOrWhiteSpace(note.WrittenPitchName)
                ? NoteName(writtenMidi) : WrittenName(note.WrittenPitchName);
            return note.WrittenMidi >= 0 && note.WrittenMidi != note.Midi
                ? written + (AppLocale.Language == "it-IT" ? " (suona " : Loc.IsChinese ? "（实际音高" : " (sounds ") + NoteName(note.Midi) + (Loc.IsChinese ? "）" : ")") : written;
        }

        internal static string KeySignature(string source)
        {
            string raw = (source ?? "").Trim();
            if (raw.Length == 0) return AppLocale.Language == "it-IT" ? "non specificata" : "not specified";
            if (String.Equals(raw, "no sharps or flats", StringComparison.OrdinalIgnoreCase))
                return AppLocale.Language == "it-IT" ? "nessun diesis o bemolle" : raw;
            var match = Regex.Match(raw,
                @"^(?<step>[A-Ga-g])(?<acc> flat| sharp|b|#|♭|♯)? (?<mode>major|minor)$",
                RegexOptions.IgnoreCase);
            if (!match.Success) return raw;
            string pitch = WrittenName(match.Groups["step"].Value.ToUpperInvariant() +
                (match.Groups["acc"].Value.Trim().ToLowerInvariant() == "flat" ? "b" :
                 match.Groups["acc"].Value.Trim().ToLowerInvariant() == "sharp" ? "#" :
                 match.Groups["acc"].Value.Trim()) + "4");
            pitch = Regex.Replace(pitch, @"4$", "");
            bool minor = match.Groups["mode"].Value.Equals("minor", StringComparison.OrdinalIgnoreCase);
            return pitch + (AppLocale.Language == "it-IT" ? (minor ? " minore" : " maggiore") : (minor ? " minor" : " major"));
        }

        private static string Length(string written, double quarterBeats, bool rest, bool exactTiming)
        {
            string original = (written ?? "").Trim();
            if (original.Length == 0 || original.StartsWith("measured length:", StringComparison.OrdinalIgnoreCase) ||
                original == "duration not supplied")
            {
                if (!exactTiming || quarterBeats <= 0)
                    return (rest ? "pausa, " : "") + "durata non specificata";
                return (rest ? "pausa, " : "") + "durata misurata: " +
                    quarterBeats.ToString("0.######", CultureInfo.InvariantCulture) +
                    " movimenti di semiminima";
            }
            string text = original.ToLowerInvariant().Replace("-", " ").Trim();
            int dots = 0;
            if (text.StartsWith("triple dotted ")) { dots = 3; text = text.Substring(14); }
            else if (text.StartsWith("double dotted ")) { dots = 2; text = text.Substring(14); }
            else if (text.StartsWith("dotted ")) { dots = 1; text = text.Substring(7); }
            text = Regex.Replace(text, @"\s+(?:note|rest)$", "").Trim();
            string value;
            switch (text)
            {
                case "quadruple whole": value = "massima"; break;
                case "double whole": case "breve": value = "breve"; break;
                case "whole": value = "semibreve"; break;
                case "half": value = "minima"; break;
                case "quarter": value = "semiminima"; break;
                case "eighth": value = "croma"; break;
                case "16th": case "sixteenth": value = "semicroma"; break;
                case "32nd": case "thirty second": value = "biscroma"; break;
                case "64th": case "sixty fourth": value = "semibiscroma"; break;
                case "128th": value = "fusa di centoventottesimo"; break;
                default: return (rest ? "pausa, " : "") + "durata scritta: " + original;
            }
            if (dots == 1) value += " con un punto";
            else if (dots == 2) value += " con due punti";
            else if (dots == 3) value += " con tre punti";
            return (rest ? "pausa di " : "") + value;
        }

        internal static string Duration(PlaybackNote note)
        {
            return Duration(note, false);
        }

        internal static string Duration(PlaybackNote note, bool exactTiming)
        {
            if (note == null) return "durata non disponibile";
            return note.IsGrace ? "nota di abbellimento" : Length(note.WrittenDurationName, note.Duration, false, exactTiming);
        }

        internal static string Duration(ScoreRest rest)
        {
            return Duration(rest, false);
        }

        internal static string Duration(ScoreRest rest, bool exactTiming)
        {
            if (rest == null) return "durata della pausa non disponibile";
            return Length(rest.WrittenDurationName, rest.Duration, true, exactTiming);
        }

        internal static string DurationCode(string code)
        {
            return Length(code, 0, false, false);
        }

        internal static string TabPhrase(string generatedPhrase)
        {
            string text = generatedPhrase ?? String.Empty;
            var terms = new[] {
                new[] { "written rest, duration not encoded", "pausa scritta, durata non codificata" },
                new[] { "harmonic at fret", "armonico al tasto" },
                new[] { "fret", "tasto" },
                new[] { "muted", "smorzata" },
                new[] { "vibrato", "vibrato" },
                new[] { "hammer on", "legatura ascendente" },
                new[] { "pull off", "legatura discendente" },
                new[] { "bend", "bending" },
                new[] { "release", "rilascio" },
                new[] { "slide up", "glissando ascendente" },
                new[] { "slide down", "glissando discendente" },
                new[] { "slide", "glissando" },
                new[] { "tap", "tapping" },
                new[] { "to", "verso" }
            };
            foreach (var term in terms)
                text = Regex.Replace(text, @"\b" + Regex.Escape(term[0]) + @"\b", term[1], RegexOptions.IgnoreCase);
            return text;
        }
    }

    internal static class ItalianComposerReadout
    {
        internal static string PartKind(string kind)
        {
            switch (kind)
            {
                case "Piano": return "pianoforte";
                case "Guitar": return "chitarra";
                case "Voice": return "voce";
                case "Violin": return "violino";
                case "Harp": return "arpa";
                case "Percussion": return "percussioni";
                default: return kind;
            }
        }

        internal static string DescribeSpan(ComposerDocument score, ComposerSpan span)
        {
            string kind = span.Kind == "pedal" ? "pedale" : span.Kind == "slur" ? "legatura" : span.Kind;
            string result = score.Parts.First(part => part.Id == span.PartId).Name + ", " + kind +
                ", dalla battuta " + span.StartMeasure + ", movimento " +
                span.StartBeat.ToString("0.########", CultureInfo.InvariantCulture) +
                " alla battuta " + span.EndMeasure + ", movimento " +
                span.EndBeat.ToString("0.########", CultureInfo.InvariantCulture);
            if (span.Kind == "crescendo" || span.Kind == "diminuendo")
                result += ", da " + span.FromDynamic + " a " + span.ToDynamic;
            return result + (span.Kind == "pedal" ? ", entrambi i pentagrammi del pianoforte" :
                ", pentagramma " + span.Staff + ", voce " + span.Voice);
        }

        internal static string DescribeBar(ComposerBar bar)
        {
            string inherited = "ereditata";
            string meter = (bar.Numerator == 0 ? inherited : bar.Numerator.ToString(CultureInfo.InvariantCulture)) +
                "/" + (bar.Denominator == 0 ? inherited : bar.Denominator.ToString(CultureInfo.InvariantCulture));
            string result = "indicazione di tempo " + meter + ", tempo " +
                (bar.Tempo == 0 ? inherited : bar.Tempo.ToString(CultureInfo.InvariantCulture)) +
                ", tonalità " + (bar.KeyFifths.HasValue
                    ? ItalianMusicReadout.KeySignature(ComposerDialogs.KeyNames()[bar.KeyFifths.Value + 7]) : inherited);
            if (bar.RepeatStart) result += ", inizio ripetizione";
            if (bar.RepeatEnd) result += ", fine ripetizione, " + bar.RepeatCount + " esecuzioni";
            if (!String.IsNullOrEmpty(bar.Words)) result += "; indicazione scritta: " + bar.Words;
            return result;
        }

        internal static string Difference(ComposerDocument before, ComposerDocument after, string explanation)
        {
            var text = new StringBuilder();
            if (!String.IsNullOrWhiteSpace(explanation)) text.AppendLine("Testo della proposta: " + explanation).AppendLine();
            if (ComposerJson.Write(before.Settings) != ComposerJson.Write(after.Settings))
            {
                ComposerSettings settings = after.Settings;
                text.AppendLine("IMPOSTAZIONI DELLO SPARTITO: " + settings.Title + ", " +
                    settings.Numerator + "/" + settings.Denominator + ", tonalità " +
                    ItalianMusicReadout.KeySignature(ComposerDialogs.KeyNames()[settings.KeyFifths + 7]) +
                    ", tonica maggiore Nashville " + (String.IsNullOrEmpty(settings.NashvilleTonic)
                        ? "non impostata" : settings.NashvilleTonic + " maggiore") +
                    ", " + settings.Tempo + " semiminime al minuto, " + settings.Measures + " battute, " +
                    (settings.PickupTicks == 0 ? "nessuna anacrusi" :
                        (settings.PickupTicks / (decimal)ScoreComposer.Quarter).ToString("0.########", CultureInfo.InvariantCulture) +
                        " semiminime nell'anacrusi") + ".");
            }
            foreach (ComposerPart part in after.Parts)
            {
                ComposerPart prior = before.Parts.FirstOrDefault(item => item.Id == part.Id);
                if (prior != null && ComposerJson.Write(part) == ComposerJson.Write(prior)) continue;
                text.AppendLine((prior == null ? "AGGIUNGI PARTE: " : "MODIFICA PARTE: ") + part.Name + " — " +
                    PartKind(part.Kind) + ", " + (part.Tablature ? "tablatura" : "notazione sul pentagramma") +
                    (ComposerInstruments.Fretted(part) ? ", capotasto " + part.Capo +
                        ", corde a vuoto " + String.Join(" ", part.Tuning.Select(ItalianMusicReadout.PitchName).ToArray()) : ""));
            }
            foreach (ComposerPart part in before.Parts.Where(item => !after.Parts.Any(next => next.Id == item.Id)))
                text.AppendLine("RIMUOVI PARTE: " + part.Name);
            foreach (ComposerBar bar in after.Bars)
            {
                ComposerBar prior = before.Bars.FirstOrDefault(item => item.Number == bar.Number);
                if (prior == null || ComposerJson.Write(prior) != ComposerJson.Write(bar))
                    text.AppendLine("BATTUTA " + bar.Number + ": " + DescribeBar(bar));
            }
            foreach (ComposerBar bar in before.Bars.Where(item => !after.Bars.Any(next => next.Number == item.Number)))
                text.AppendLine("RIMUOVI IMPOSTAZIONI DELLA BATTUTA: " + bar.Number);
            foreach (ComposerEvent ev in before.Events)
            {
                ComposerEvent next = after.Events.FirstOrDefault(item => item.Id == ev.Id);
                if (next == null) text.AppendLine("ELIMINA: " + Describe(before, ev));
                else if (ComposerJson.Write(next) != ComposerJson.Write(ev))
                    text.AppendLine("PRIMA: " + Describe(before, ev) + "\r\nDOPO: " + Describe(after, next));
            }
            foreach (ComposerEvent ev in after.Events.Where(item => !before.Events.Any(prior => prior.Id == item.Id)))
                text.AppendLine("AGGIUNGI: " + Describe(after, ev));
            foreach (ComposerSpan span in before.Spans)
            {
                ComposerSpan next = after.Spans.FirstOrDefault(item => item.Id == span.Id);
                if (next == null) text.AppendLine("RIMUOVI ESPRESSIONE: " + DescribeSpan(before, span));
                else if (ComposerJson.Write(next) != ComposerJson.Write(span))
                    text.AppendLine("ESPRESSIONE PRIMA: " + DescribeSpan(before, span) +
                        "\r\nESPRESSIONE DOPO: " + DescribeSpan(after, next));
            }
            foreach (ComposerSpan span in after.Spans.Where(item => !before.Spans.Any(prior => prior.Id == item.Id)))
                text.AppendLine("AGGIUNGI ESPRESSIONE: " + DescribeSpan(after, span));
            foreach (string warning in ScoreComposer.Validate(after)) text.AppendLine("Avviso: " + warning);
            return text.ToString();
        }

        private static string SyllableKind(string value)
        {
            switch (value)
            {
                case "begin": return "inizio";
                case "middle": return "centro";
                case "end": return "fine";
                case "single": return "sillaba unica";
                default: return value;
            }
        }

        private static string Articulation(string value)
        {
            switch (value)
            {
                case "accent": return "accento";
                case "strong-accent": return "accento marcato";
                case "staccato": case "staccatissimo": case "tenuto": return value;
                default: return value;
            }
        }

        private static string PlayingMark(string value)
        {
            switch (value)
            {
                case "hammer-on": return "legatura ascendente";
                case "pull-off": return "legatura discendente";
                case "slide": return "glissando";
                case "up": return "verso l'alto";
                case "down": return "verso il basso";
                case "slight vibrato": return "vibrato leggero";
                case "wide vibrato": return "vibrato ampio";
                case "bend": return "bending";
                case "bend release": return "bending con rilascio";
                case "pre-bend": return "bending preparato";
                case "pre-bend release": return "bending preparato con rilascio";
                default: return value;
            }
        }

        private static string Gesture(ComposerEvent ev)
        {
            if (String.IsNullOrWhiteSpace(ev.Gesture)) return String.Empty;
            string value = ev.Gesture;
            if (value.EndsWith(" pitch", StringComparison.Ordinal))
                return PlayingMark(value.Split(' ')[0]) + " verso " +
                    ItalianMusicReadout.PitchName(ScoreComposer.PitchName(ev.GestureValue));
            if (value.EndsWith(" fret", StringComparison.Ordinal))
                return PlayingMark(value.Split(' ')[0]) + " verso il tasto " + ev.GestureValue;
            if (value.Contains("bend"))
                return PlayingMark(value) + (ev.GestureValue == 1 ? " di un semitono" :
                    ev.GestureValue == 2 ? " di un tono" : "");
            return PlayingMark(value);
        }

        private static string Pitch(ComposerPitch note)
        {
            string name = note.PercussionKey >= 0
                ? ComposerPercussion.Name(note.PercussionKey)
                : ItalianMusicReadout.PitchName(note.Name);
            var text = new StringBuilder(name);
            if (note.String > 0)
                text.Append(" (corda ").Append(note.String).Append(", tasto ").Append(note.Fret).Append(')');
            if (!String.IsNullOrWhiteSpace(note.Harmonic))
                text.Append("; armonico ").Append(note.Harmonic == "natural" ? "naturale" :
                    note.Harmonic == "artificial" ? "artificiale" : note.Harmonic)
                    .Append(", tasto di sfioramento ").Append(note.HarmonicTouch);
            if (note.TieNext) text.Append(", legata alla nota successiva");
            if (note.Finger >= 0) text.Append(", dito ").Append(note.Finger);
            if (note.ViolinString > 0) text.Append(", corda del violino ").Append(note.ViolinString);
            return text.ToString();
        }

        internal static string Describe(ComposerDocument score, ComposerEvent ev)
        {
            ComposerPart part = score.Parts.First(p => p.Id == ev.PartId);
            var text = new StringBuilder(part.Name);
            text.Append(", battuta ").Append(ev.Measure)
                .Append(", movimento ").Append(ev.Beat.ToString("0.########", CultureInfo.InvariantCulture));
            if (ComposerInstruments.GrandStaff(part))
                text.Append(ev.Staff == 2 ? ", pentagramma inferiore" : ", pentagramma superiore");
            else text.Append(", pentagramma unico");
            text.Append(", voce ritmica ").Append(ev.Voice).Append(": ");
            text.Append(ev.Rest ? "pausa" : String.Join(" più ", ev.Pitches.Select(Pitch).ToArray()));
            text.Append(", ").Append(ItalianMusicReadout.DurationCode(ev.Duration));
            if (ev.TupletActual != ev.TupletNormal)
                text.Append(", gruppo irregolare ").Append(ev.TupletActual).Append(" in ").Append(ev.TupletNormal);
            foreach (ComposerLyric lyric in ev.Lyrics)
            {
                text.Append("; ");
                if (ev.Lyrics.Count > 1) text.Append("strofa ").Append(lyric.Verse).Append(": ");
                else text.Append("testo: ");
                text.Append(lyric.Text).Append(" (").Append(SyllableKind(lyric.Syllabic)).Append(')');
            }
            if (!String.IsNullOrWhiteSpace(ev.ChordSymbol)) text.Append("; sigla dell'accordo ").Append(ev.ChordSymbol);
            if (!String.IsNullOrWhiteSpace(ev.Dynamic)) text.Append("; dinamica ").Append(ev.Dynamic);
            if (!String.IsNullOrWhiteSpace(ev.Articulation)) text.Append("; ").Append(Articulation(ev.Articulation));
            if (!String.IsNullOrWhiteSpace(ev.Stroke))
                text.Append("; pennata ").Append(ev.Stroke == "down" ? "in giù" : ev.Stroke == "up" ? "in su" : ev.Stroke);
            if (ev.Muted) text.Append("; smorzato con il palmo");
            if (!String.IsNullOrWhiteSpace(ev.Legato))
                text.Append("; ").Append(PlayingMark(ev.Legato)).Append(" dalla nota precedente");
            if (!String.IsNullOrWhiteSpace(ev.Words)) text.Append("; indicazione scritta: ").Append(ev.Words);
            if (!String.IsNullOrWhiteSpace(ev.Bow)) text.Append("; arco ").Append(PlayingMark(ev.Bow));
            if (!String.IsNullOrWhiteSpace(ev.HarpPedals)) text.Append("; pedali dell'arpa ").Append(ev.HarpPedals);
            if (ev.Fermata) text.Append("; corona");
            if (!String.IsNullOrWhiteSpace(ev.Arpeggio)) text.Append("; arpeggio ").Append(PlayingMark(ev.Arpeggio));
            if (!String.IsNullOrWhiteSpace(ev.Gesture))
                text.Append("; gesto ").Append(Gesture(ev));
            return text.ToString();
        }
    }

    public sealed partial class ReaderForm
    {
        private string FormatItalianPracticePosition(int index)
        {
            if (index < 0 || index >= PositionCount()) return String.Empty;
            var lines = new List<string>();
            int measure = MeasureAtPosition(index);
            if (beatChart == null)
            {
                var item = document.Events[index];
                lines.Add("Battuta " + measure + ", posizione di tablatura " + item.Number +
                    " (ritmo stimato).");
                string correction = ReadingCorrections.CorrectedTabDetail(item);
                if (!String.IsNullOrWhiteSpace(correction))
                    lines.Add("Correzione della lettura: " + correction);
                else
                {
                    if (item.IsRest) lines.Add("Pausa; durata scritta non specificata.");
                    foreach (string reading in item.ReadingNotes)
                    {
                        var note = Regex.Match(reading, @"^String (?<string>\d+), (?<detail>.*)$", RegexOptions.IgnoreCase);
                        if (note.Success)
                            lines.Add("Corda " + note.Groups["string"].Value + ", " +
                                ItalianMusicReadout.TabPhrase(note.Groups["detail"].Value) + ".");
                    }
                    if (item.ReadingNotes.Count == 0 && item.Frets != null)
                        for (int stringIndex = 0; stringIndex < item.Frets.Length; stringIndex++)
                            if (item.Frets[stringIndex] >= 0)
                                lines.Add("Corda " + (stringIndex + 1) + ", tasto " + item.Frets[stringIndex] + ".");
                    if (!item.IsRest) lines.Add(ItalianChordHint(index));
                }
                lines.RemoveAll(String.IsNullOrWhiteSpace);
                return String.Join("\r\n", lines.ToArray());
            }

            BeatStep step = beatChart.Beats[index];
            string beat = step.Beat.ToString(CultureInfo.InvariantCulture);
            var writtenBeat = Regex.Match(step.SpokenText ?? "",
                @"\bbeat\s+\d+(?:\.\d+)?(?:\s+(?:and|e|a))?\b", RegexOptions.IgnoreCase);
            if (writtenBeat.Success)
                beat = StaffNotation.NumericBeatLabel(writtenBeat.Value).Substring(5);
            string position = beatChart.TimingIsInferred ? "movimento di prova " + beat :
                step.PlaybackQuarter < 0 ? "posizione " + beat : "movimento " + beat;
            lines.Add("Battuta " + measure + ", " + position + ".");
            bool chordGuide = beatChart.TimingIsInferred &&
                !String.IsNullOrWhiteSpace(step.ChordName) &&
                step.PlaybackNotes.All(note => String.IsNullOrWhiteSpace(note.WrittenDurationName));
            if (chordGuide)
            {
                if (step.IsChange || step.Beat == 1)
                    lines.Add("Accordo indicato per questa battuta: " + step.ChordName + ".");
                if ((step.IsChange || step.Beat == 1) && step.Frets != null)
                    for (int stringIndex = 0; stringIndex < step.Frets.Length; stringIndex++)
                        if (step.Frets[stringIndex] >= 0)
                            lines.Add("Corda " + (stringIndex + 1) + ", tasto " + step.Frets[stringIndex] + ".");
            }
            else
            {
                if (!String.IsNullOrWhiteSpace(step.ChordName))
                    lines.Add("Accordo scritto: " + step.ChordName +
                        (nashvilleChoice > 0 ? NashvilleForChord(index, step.ChordName) : "") + ".");
                foreach (PlaybackNote note in step.PlaybackNotes)
                {
                    if (note.Tie && HasTieOrigin(step, note)) continue;
                    string staff = showStaffAndVoiceLabels && !String.IsNullOrWhiteSpace(note.SourceStaff)
                        ? "Pentagramma " + note.SourceStaff +
                            (String.IsNullOrWhiteSpace(note.SourceVoice) ? "" : ", voce " + note.SourceVoice) + ", " : "";
                    string fretted = note.StringIndex >= 0
                        ? "corda " + (note.StringIndex + 1) +
                            (note.Fret >= 0 ? ", tasto " + note.Fret : "") + ", " : "";
                    string pitch = ItalianMusicReadout.PitchLabel(ReadingPitch(note));
                    string tuplet = note.TupletActual > 0 && note.TupletNormal > 0 && note.TupletActual != note.TupletNormal
                        ? ", gruppo irregolare " + note.TupletActual + " in " + note.TupletNormal : "";
                    lines.Add(staff + fretted + pitch + ", " +
                        ItalianMusicReadout.Duration(note, !beatChart.TimingIsInferred && step.PlaybackQuarter >= 0) +
                        tuplet +
                        (note.Tie ? ", legatura dalla nota precedente" : "") +
                        (note.TieStart || SoundingDuration(step, note) > note.Duration + 0.000001
                            ? ", legata alla nota successiva" : "") + ".");
                }
                foreach (ScoreRest rest in step.PlaybackRests)
                    lines.Add((showStaffAndVoiceLabels && !String.IsNullOrWhiteSpace(rest.SourceStaff)
                        ? "Pentagramma " + rest.SourceStaff +
                            (String.IsNullOrWhiteSpace(rest.SourceVoice) ? "" : ", voce " + rest.SourceVoice) + ", " : "") +
                        ItalianMusicReadout.Duration(rest, !beatChart.TimingIsInferred && step.PlaybackQuarter >= 0) +
                        (rest.TupletActual > 0 && rest.TupletNormal > 0 && rest.TupletActual != rest.TupletNormal
                            ? ", gruppo irregolare " + rest.TupletActual + " in " + rest.TupletNormal : "") + ".");
                if (step.PlaybackNotes.Count == 0 && step.PlaybackRests.Count == 0 && step.Frets != null)
                    for (int stringIndex = 0; stringIndex < step.Frets.Length; stringIndex++)
                        if (step.Frets[stringIndex] >= 0)
                            lines.Add("Corda " + (stringIndex + 1) + ", tasto " + step.Frets[stringIndex] + ".");
            }
            if (!String.IsNullOrWhiteSpace(step.LyricText))
                lines.Add((step.LyricIsVocal ? "Testo cantato: " : "Testo sotto le note: ") +
                    QuietSingleVerseLyrics(step, step.LyricText));
            else if (!String.IsNullOrWhiteSpace(step.LyricCue))
                lines.Add("Testo associato: " + step.LyricCue);
            foreach (string cue in WrittenPatterns.StrokeCues(step.WrittenStroke))
                lines.Add("Pennata scritta: " + WrittenPatterns.ItalianStrokeCue(cue) + ".");
            if (!String.IsNullOrWhiteSpace(step.Section) &&
                (index == 0 || step.Section != beatChart.Beats[index - 1].Section))
                lines.Add("Sezione: " + step.Section + ".");
            if (!String.IsNullOrWhiteSpace(step.NotationContext) &&
                (index == 0 || step.NotationContext != beatChart.Beats[index - 1].NotationContext))
                lines.Add("Notazione: " + ItalianNotationContext(ReaderNotation(step.NotationContext),
                    step.CurrentWrittenKeySignature) + ".");
            if (!String.IsNullOrWhiteSpace(step.PedalState) &&
                (index == 0 || step.PedalState != beatChart.Beats[index - 1].PedalState))
                lines.Add("Pedale: " + ItalianPedalState(step.PedalState) + ".");
            if (StaffNotation.HasSuppliedFrets(beatChart))
                for (int stringIndex = 0; stringIndex < (beatChart.SourceStringCount > 0
                    ? beatChart.SourceStringCount : step.Frets == null ? 0 : step.Frets.Length); stringIndex++)
                {
                    string technique = ItalianShortTechniqueCues(ShortStringTechniqueCues(index, stringIndex))
                        .Trim(' ', ',', ';', '.');
                    if (technique.Length > 0)
                        lines.Add("Tecnica scritta, corda " + (stringIndex + 1) + ": " + technique + ".");
                }
            var formMeasure = beatChart.PlaybackMeasures.FirstOrDefault(item => item.FirstStep <= index && index < item.AfterStep);
            if (formMeasure != null)
            {
                if (formMeasure.RepeatStart && formMeasure.FirstStep == index)
                    lines.Add("La ripetizione inizia qui.");
                if (formMeasure.RepeatEnd && formMeasure.AfterStep - 1 == index)
                    lines.Add("Fine ripetizione; la sezione viene eseguita " + formMeasure.RepeatCount + " volte.");
            }
            string sourceNotes = RawSourceInstructions(step);
            var dynamic = Regex.Match(sourceNotes, @"^Dynamics: (?<value>[^.\r\n]+)\.", RegexOptions.IgnoreCase);
            if (dynamic.Success)
            {
                lines.Add("Dinamica: " + dynamic.Groups["value"].Value + ".");
                sourceNotes = sourceNotes.Substring(dynamic.Length).TrimStart();
            }
            if (!String.IsNullOrWhiteSpace(sourceNotes)) lines.Add("Indicazione scritta: " + sourceNotes);
            if (!chordGuide && !(beatChart.TimingIsInferred && beatChart.ChordLyricCueVersion >= 1 &&
                step.Beat > 1 && !step.IsChange))
                lines.Add(ItalianChordHint(index));
            lines.RemoveAll(String.IsNullOrWhiteSpace);
            return String.Join("\r\n", lines.ToArray());
        }

        private string ItalianChordHint(int index)
        {
            if (index < 0 || index >= choiceIndexForPosition.Count) return String.Empty;
            MeasureChoice choice = measureChoices[choiceIndexForPosition[index]];
            string chord = beatChart == null ? "" : beatChart.Beats[index].ChordName;
            string candidate = beatChart != null && beatChart.UsesScoreChordInference
                ? beatChart.Beats[index].InferredChordName : choice.InferredChord;
            bool alreadySaid = beatChart != null && beatChart.UsesScoreChordInference &&
                beatChart.Beats[index].IsInferredChange;
            var lines = new List<string>();
            if (String.IsNullOrEmpty(chord) && !String.IsNullOrEmpty(candidate) && !alreadySaid)
                lines.Add((beatChart == null ? "Accordo ipotizzato dalle note, non indicato nella tablatura: " :
                    "Accordo possibile dalle note, non scritto nello spartito: ") + candidate + ".");
            if (beatChart == null || StaffNotation.DisplayInstrument(beatChart) == "Guitar")
            {
                string shape = MusicReadingHelp.EasierShapeItalian(String.IsNullOrEmpty(chord) ? candidate : chord, openMidiNotes);
                if (!String.IsNullOrEmpty(shape)) lines.Add(shape);
            }
            return String.Join(" ", lines.ToArray());
        }

        private string ItalianOpeningScoreSignatures(bool includeIdentity = true)
        {
            var lines = new List<string>();
            if (beatChart != null)
            {
                if (includeIdentity && !String.IsNullOrWhiteSpace(beatChart.Title)) lines.Add(beatChart.Title);
                if (includeIdentity && !String.IsNullOrWhiteSpace(beatChart.SelectedPartName))
                    lines.Add("Parte: " + beatChart.SelectedPartName);
                string key = beatChart.OpeningKeySignature;
                if (String.IsNullOrWhiteSpace(key) && beatChart.Beats.Count > 0)
                    key = beatChart.Beats[0].CurrentWrittenKeySignature;
                if (!String.IsNullOrWhiteSpace(key))
                    lines.Add("Tonalità scritta: " + ItalianMusicReadout.KeySignature(key));
                if (beatChart.Beats.Count > 0)
                {
                    BeatStep first = beatChart.Beats[0];
                    if (first.WrittenMeterNumerator > 0 && first.WrittenMeterDenominator > 0)
                        lines.Add("Indicazione di tempo: " + first.WrittenMeterNumerator + "/" + first.WrittenMeterDenominator);
                }
                if (beatChart.PlaybackTempos.Count > 0)
                    lines.Add("Tempo scritto: " + beatChart.PlaybackTempos[0].Bpm.ToString("0.###", CultureInfo.InvariantCulture) +
                        " semiminime al minuto");
                foreach (Match credit in Regex.Matches((beatChart.SourceText ?? String.Empty).Replace("\r", String.Empty),
                    @"(?im)^[ \t]*(?<label>Artist|Composer|Arranger|Lyricist|Copyright):(?<value>[^\n]+)$"))
                {
                    string label = credit.Groups["label"].Value.ToLowerInvariant();
                    lines.Add((label == "artist" ? "Artista" : label == "composer" ? "Compositore" :
                        label == "arranger" ? "Arrangiatore" : label == "lyricist" ? "Paroliere" : "Copyright") +
                        ": " + credit.Groups["value"].Value.Trim());
                }
                var suppliedWords = Regex.Match(beatChart.SourceText ?? String.Empty,
                    @"Words supplied with the score:\r?\n(?<words>.*?)\r?\nBeat positions and durations come from the score",
                    RegexOptions.Singleline);
                if (suppliedWords.Success) lines.Add("Parole fornite nello spartito: " + suppliedWords.Groups["words"].Value.Trim());
                if (!String.IsNullOrWhiteSpace(beatChart.PercussionSourceNotice))
                {
                    lines.Add("Nota sulla fonte delle percussioni: " +
                        LocalizedPercussionSourceNotice(beatChart.PercussionSourceNotice));
                    if (beatChart.PlaybackTempos.Count == 0)
                        lines.Add("Tempo scritto non trovato; la riproduzione usa il tempo di pratica impostato");
                }
            }
            else if (document != null)
            {
                if (includeIdentity && !String.IsNullOrWhiteSpace(document.Title)) lines.Add(document.Title);
                foreach (Match info in Regex.Matches((sourceBox.Text ?? String.Empty).Replace("\r", String.Empty),
                    @"(?im)^[ \t]*(?<label>Key|Time signature|Tempo)\s*[:=](?<value>[^\n]+)$"))
                {
                    string label = info.Groups["label"].Value.ToLowerInvariant();
                    string value = info.Groups["value"].Value.Trim();
                    lines.Add((label == "key" ? "Tonalità" : label == "tempo" ? "Tempo" : "Indicazione di tempo") +
                        ": " + (label == "key" ? ItalianMusicReadout.KeySignature(value) : value));
                }
                foreach (string capo in PositiveCapoLines(sourceBox.Text)) lines.Add(capo);
            }
            return String.Join(". ", lines.ToArray());
        }
    }
}
