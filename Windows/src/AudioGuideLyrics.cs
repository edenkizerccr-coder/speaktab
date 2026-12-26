using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;

namespace AccessibleGuitarTabReader
{
    public sealed class AudioLyricWord
    {
        public double Start, End;
        public string Text;
    }

    public sealed class AudioLyricCue
    {
        public double Start, End;
        public string Text;
        public List<AudioLyricWord> Words = new List<AudioLyricWord>();
        public bool ShouldSerializeWords() { return Words != null && Words.Count > 0; }
    }

    internal static class AudioGuideLyrics
    {
        private static readonly Regex Stamp = new Regex(@"\[(\d{1,3}):([0-5]?\d(?:[.,]\d+)?)\]");
        private static readonly Regex WordStamp = new Regex(@"<\d{1,3}:[0-5]?\d(?:[.,]\d+)?>");
        private static readonly Regex Offset = new Regex(@"\[offset:\s*([+-]?\d+)\s*\]", RegexOptions.IgnoreCase);
        private const int MaxTextBytes = 8 * 1024 * 1024;

        private sealed class AnalysisFile
        {
            public string source_audio {get;set;}
            public double duration {get;set;}
            public List<AudioLyricCue> lyric_lines {get;set;}
        }

        private static bool Readable(string path)
        {
            var info = new FileInfo(path);
            return info.Exists && info.Length > 0 && info.Length <= MaxTextBytes;
        }

        internal static List<AudioLyricCue> ParseLrc(string text, double duration)
        {
            var result = new List<AudioLyricCue>();
            var offsetMatch = Offset.Match(text);
            int milliseconds;
            double offset = offsetMatch.Success && Int32.TryParse(offsetMatch.Groups[1].Value, out milliseconds)
                ? milliseconds / 1000.0 : 0;
            foreach (string line in text.Split('\n'))
            {
                var stamps = Stamp.Matches(line);
                if (stamps.Count == 0) continue;
                var last = stamps[stamps.Count - 1];
                string lyric = WordStamp.Replace(line.Substring(last.Index + last.Length), "").Trim();
                foreach (Match match in stamps)
                {
                    double seconds;
                    if (!Double.TryParse(match.Groups[2].Value.Replace(',','.'), NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture, out seconds) || seconds >= 60) continue;
                    double at = Int32.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) * 60 + seconds - offset;
                    if (at < duration) result.Add(new AudioLyricCue { Start = Math.Max(0,at), Text = lyric });
                }
            }
            result = result.GroupBy(x => x.Start).OrderBy(g => g.Key).Select(g => new AudioLyricCue {
                Start = g.Key, Text = String.Join(" / ", g.Select(x => x.Text).Where(t => t.Length > 0).Distinct())
            }).ToList();
            for (int i=0; i<result.Count; i++)
                result[i].End = i+1 < result.Count ? result[i+1].Start : duration;
            return Normalize(result, duration);
        }

        internal static List<AudioLyricCue> Normalize(IEnumerable<AudioLyricCue> cues, double duration)
        {
            var result = (cues ?? Enumerable.Empty<AudioLyricCue>()).Where(x => x != null &&
                !String.IsNullOrWhiteSpace(x.Text) && x.Start >= 0 && x.Start < duration && x.End > x.Start)
                .OrderBy(x => x.Start).ToList();
            for (int i=0; i<result.Count; i++)
            {
                var line = result[i];
                line.End = Math.Min(line.End, i+1 < result.Count ? result[i+1].Start : duration);
                line.Text = line.Text.Trim();
                line.Words = (line.Words ?? new List<AudioLyricWord>()).Where(w => w != null &&
                    !String.IsNullOrWhiteSpace(w.Text) && w.Start < line.End && w.End > line.Start && w.End > w.Start)
                    .OrderBy(w => w.Start).ToList();
            }
            return result.Where(l => l.End > l.Start).ToList();
        }

        private static List<AudioLyricCue> MatchingAnalysis(string file, string recording, double duration)
        {
            if (!Readable(file)) return null;
            var data = new JavaScriptSerializer { MaxJsonLength = MaxTextBytes }.Deserialize<AnalysisFile>(File.ReadAllText(file));
            if (data == null || String.IsNullOrWhiteSpace(data.source_audio) ||
                !String.Equals(Path.GetFullPath(data.source_audio), recording, StringComparison.OrdinalIgnoreCase) ||
                Math.Abs(data.duration - duration) > 1) return null;
            return Normalize(data.lyric_lines, duration);
        }

        private static string[] ExistingAnalyses(string recording)
        {
            var paths = new List<string>();
            paths.Add(Path.Combine(Path.GetDirectoryName(recording), "Timed analysis.json"));
            string root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "SpeakTab Audio Chords Results");
            if (Directory.Exists(root))
                foreach (string folder in Directory.GetDirectories(root))
                    paths.Add(Path.Combine(folder, "Timed analysis.json"));
            return paths.ToArray();
        }

        internal static List<AudioLyricCue> Load(string path, double duration, CancellationToken token, out bool explicitTiming)
        {
            explicitTiming = false;
            string recording = Path.GetFullPath(path);
            string sidecar = Path.ChangeExtension(recording, ".lrc");
            if (!String.Equals(sidecar, recording, StringComparison.OrdinalIgnoreCase))
            {
                try {
                    if (Readable(sidecar)) {
                        var lyrics = ParseLrc(File.ReadAllText(sidecar), duration);
                        if (lyrics.Count > 0) { explicitTiming = true; return lyrics; }
                    }
                } catch (IOException) {} catch (UnauthorizedAccessException) {}
            }
            try {
                foreach (var candidate in ExistingAnalyses(recording)) {
                    token.ThrowIfCancellationRequested();
                    try {
                        var lyrics = MatchingAnalysis(candidate, recording, duration);
                        if (lyrics != null && lyrics.Count > 0) return lyrics;
                    } catch (ArgumentException) {} catch (InvalidOperationException) {} catch (IOException) {} catch (UnauthorizedAccessException) {} catch (NotSupportedException) {} catch (FormatException) {}
                }
            } catch (IOException) {} catch (UnauthorizedAccessException) {}
            return Normalize(AudioLocalLyricRecognition.TryRecognize(recording, token), duration);
        }

        internal static void AttachToBeat(BeatStep beat, List<AudioLyricCue> lines, ref int cursor, double start, double end)
        {
            while (cursor < lines.Count && lines[cursor].End <= start) cursor++;
            var active = new List<string>();
            var words = new List<string>();
            for (int i=cursor; i<lines.Count && lines[i].Start < end; i++)
            {
                var line = lines[i];
                active.Add(line.Text);
                if (line.Words == null || line.Words.Count == 0) words.Add(line.Text);
                else {
                    foreach (var word in line.Words)
                        if (word.Start < end && word.End > start) words.Add(word.Text.Trim());
                }
            }
            beat.LyricText = String.Join(" / ", active);
            beat.LyricCue = words.Count > 0 ? String.Join(" ", words) : beat.LyricText;
        }
    }
}
