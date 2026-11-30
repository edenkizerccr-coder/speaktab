using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace AccessibleGuitarTabReader
{
    internal static class PianoBrailleTranscription
    {
        private const int LineWidth = 40;
        private const string UpperDigits = "JABCDEFGHI";
        private const string LowerDigits = "0123456789";

        internal static string FromMusicXml(string path)
        {
            var imported = MusicXmlLoader.ImportComposition(path,true);
            ScoreComposer.Require(imported.UncopiedDetails.Length == 0,
                "This score needs Braille signs for " + String.Join(", ", imported.UncopiedDetails) + ".");
            return TranscribeScore(imported.Score,null,barlines:imported.BrailleBarlines);
        }

        internal static string Transcribe(ComposerDocument score)
        {
            return TranscribeScore(score, null);
        }

        internal sealed class MeasureCells
        {
            internal readonly string Text;
            internal readonly SortedList<int,long> Positions;
            internal readonly string ReadingNotice;
            internal MeasureCells(string text,SortedList<int,long> positions,string readingNotice=null)
            {Text=text;Positions=positions;ReadingNotice=readingNotice;}
        }

        private static string PrepareReaderNotation(CompositionImport imported)
        {
            string[] availableInText={"bracket directions","harmony score details","rehearsal directions"};
            var unsupported=imported.UncopiedDetails.Except(availableInText).ToArray();
            ScoreComposer.Require(unsupported.Length==0,
                "Braille music needs support for "+String.Join(", ",unsupported)+".");
            bool textOnly=imported.UncopiedDetails.Length>0;
            foreach(var entry in imported.Score.Events.Where(e=>!String.IsNullOrEmpty(e.Words)))
            {
                var directions=Expressions(entry).ToArray();
                var encodable=directions.Where(direction=>ReaderCanBrailleDirection(entry,direction)).ToArray();
                if(directions.Length==encodable.Length)continue;
                textOnly=true;
                entry.Words=String.Join("\n",encodable);
            }
            return textOnly
                ? "Press Ctrl+3 in the text reading for chord symbols and written directions that are separate from the Braille notes."
                : null;
        }

        private static bool ReaderCanBrailleDirection(ComposerEvent entry,string direction)
        {
            if(!IsLongExpression(direction))
                return System.Text.RegularExpressions.Regex.IsMatch(direction,@"^[A-Za-z]+[.]?$");
            string normalized=System.Text.RegularExpressions.Regex.Replace(direction,@"\s+"," ");
            return entry.Beat==1 && OpeningExpressionIsBraille(normalized) &&
                normalized.Split(' ').All(word=>word.Length<=LineWidth-10);
        }

        internal static Dictionary<int,MeasureCells> ReadMeasures(string path, int partIndex)
        {
            var imported=MusicXmlLoader.ImportComposition(path,true,partIndex);
            string notice=PrepareReaderNotation(imported);
            var result=new Dictionary<int,MeasureCells>();
            TranscribeScore(imported.Score,result,readingNotice:notice,barlines:imported.BrailleBarlines);
            return result;
        }

        internal static MeasureCells ReadMeasure(string path,int partIndex,int measureIndex)
        {
            int count;
            bool earlierPickup;
            var imported=MusicXmlLoader.ImportBrailleMeasure(path,partIndex,measureIndex,out count,out earlierPickup);
            string notice=PrepareReaderNotation(imported);
            var result=new Dictionary<int,MeasureCells>();
            TranscribeScore(imported.Score,result,measureIndex,count,earlierPickup,notice,imported.BrailleBarlines);
            return result[0];
        }

        private static string TranscribeScore(ComposerDocument score, Dictionary<int,MeasureCells> measures,
            int sourceOffset=0,int sourceCount=0,bool earlierPickup=false,string readingNotice=null,
            Dictionary<int,string> barlines=null)
        {
            ScoreComposer.Validate(score,true);
            ScoreComposer.Require(score.Parts.Count == 1, "Choose a score with one instrument part.");
            var part = score.Parts[0];
            ScoreComposer.Require(part.Kind!="Percussion" && !part.Tablature,
                "This score needs an instrument-specific layout outside the current transcription.");
            bool parallel = ComposerInstruments.GrandStaff(part);
            bool downward = part.Kind != "Cello" && part.Kind != "Bass";
            int writtenOctaves = ComposerInstruments.OctaveStaff(part) ? 1 : 0;
            var output = new List<string>();
            var starts = ScoreComposer.Starts(score);
            var byMeasure = score.Events.ToLookup(entry => entry.Measure);
            var hairpins = HairpinSigns(score, starts);
            var pedalStarts = new HashSet<ComposerEvent>();
            var pedalEnds = new HashSet<ComposerEvent>();
            var slursHere = new HashSet<ComposerEvent>();
            var convergingSlurs = new HashSet<ComposerEvent>();
            var shortStarts = new HashSet<ComposerEvent>();
            var shortEnds = new Dictionary<ComposerEvent,ComposerEvent>();
            var bracketStarts = new HashSet<ComposerEvent>();
            var bracketEnds = new HashSet<ComposerEvent>();
            foreach (var span in score.Spans)
            {
                if (span.Kind == "crescendo" || span.Kind == "diminuendo") continue;
                var down = PedalEvent(byMeasure[span.StartMeasure], span.Staff, span.Voice, span.StartBeat);
                var up = PedalEvent(byMeasure[span.EndMeasure], span.Staff, span.Voice, span.EndBeat);
                ScoreComposer.Require(down != null && up != null, "An expression needs notes or rests at both positions in its voice.");
                if (span.Kind == "slur")
                {
                    long first = ScoreComposer.Start(score, down, starts), last = ScoreComposer.Start(score, up, starts);
                    var phrase = score.Events.Where(entry => entry.Staff == span.Staff && entry.Voice == span.Voice)
                        .Select(entry => new TimedEvent(entry, ScoreComposer.Start(score, entry, starts)))
                        .Where(note => note.Start >= first && note.Start <= last).OrderBy(note => note.Start).ToList();
                    if (phrase.Count >= 2 && phrase.Count <= 4 && phrase.All(note => !note.Event.Rest) &&
                        phrase.Zip(phrase.Skip(1), (a, b) => a.End == b.Start).All(adjacent => adjacent))
                    {
                        shortStarts.Add(down);
                        shortEnds.Add(up,phrase[phrase.Count-2].Event);
                        foreach (var note in phrase.Take(phrase.Count - 1)) slursHere.Add(note.Event);
                    }
                    else
                    {
                        bracketStarts.Add(down);
                        bracketEnds.Add(up);
                    }
                    continue;
                }
                pedalStarts.Add(down);
                pedalEnds.Add(up);
            }
            foreach(var ending in shortEnds.Where(ending=>shortStarts.Contains(ending.Key)))convergingSlurs.Add(ending.Value);
            var incomingTies = new HashSet<ComposerPitch>();
            foreach (var lane in score.Events.GroupBy(entry => Tuple.Create(entry.Staff, entry.Voice)))
            {
                ComposerEvent priorEntry = null;
                foreach (var entry in lane.OrderBy(item => item.Measure).ThenBy(item => item.Beat))
                {
                    if (priorEntry != null && priorEntry.Measure != entry.Measure)
                        foreach (var pitch in entry.Pitches)
                            if (priorEntry.Pitches.Any(prior => prior.TieNext && ScoreComposer.SameNote(prior, pitch)))
                                incomingTies.Add(pitch);
                    priorEntry = entry;
                }
            }
            ComposerBar previous = null;
            if(sourceCount==0)sourceCount=score.Settings.Measures;
            int pickup=earlierPickup||score.Settings.PickupTicks>0?1:0;
            int numberWidth=Number(sourceCount-pickup,UpperDigits).Length;
            for (int number = 1; number <= score.Settings.Measures; number++)
            {
                int firstLine=output.Count;
                var bar = ScoreComposer.BarAt(score, number);
                string style=null;
                if(barlines!=null)barlines.TryGetValue(number,out style);
                string closingBar=bar.RepeatEnd?"<2":style=="light-light"?"<K'":
                    style=="light-heavy"||number+sourceOffset==sourceCount?"<K":"";
                ScoreComposer.Require((!bar.RepeatEnd || bar.RepeatCount == 2) && bar.EndTempo == 0 && String.IsNullOrEmpty(bar.Words),
                    "Measure " + number + " needs a repeat count, tempo range or text direction outside the Braille export.");
                var heading = new StringBuilder();
                int fifths = bar.KeyFifths.GetValueOrDefault();
                if (previous == null || bar.KeyFifths != previous.KeyFifths)
                {
                    int oldFifths = previous == null ? 0 : previous.KeyFifths.GetValueOrDefault();
                    int cancellations = Math.Sign(oldFifths) == Math.Sign(fifths)
                        ? Math.Max(0, Math.Abs(oldFifths) - Math.Abs(fifths)) : Math.Abs(oldFifths);
                    AppendKeySigns(heading, cancellations, '*');
                    AppendKeySigns(heading, Math.Abs(fifths), fifths < 0 ? '<' : '%');
                }
                if (previous == null || bar.Numerator != previous.Numerator || bar.Denominator != previous.Denominator)
                    heading.Append('#').Append(Number(bar.Numerator, UpperDigits)).Append(Number(bar.Denominator, LowerDigits));
                if (heading.Length > 0) output.Add(heading.ToString().PadLeft((LineWidth + heading.Length) / 2));
                string prefix = Number(number+sourceOffset-pickup,UpperDigits).PadLeft(numberWidth) + " ";
                WriteOpeningExpressions(output, byMeasure[number], 1, prefix.Length + (parallel ? 2 : 1), number);
                string right = Hand(score, byMeasure[number], bar, starts, 1, incomingTies, pedalStarts, pedalEnds, slursHere, convergingSlurs, bracketStarts, bracketEnds, hairpins, downward, writtenOctaves, measures!=null);
                if (!parallel)
                {
                    string line = bar.RepeatStart ? "<7" + right : right;
                    if (!String.IsNullOrEmpty(bar.Volta)) line = Volta(bar.Volta, line, number);
                    line+=closingBar;
                    string singlePrefix=prefix.Insert(prefix.Length-prefix.TrimStart().Length,"#");
                    if(measures==null)output.AddRange(WrapHand(singlePrefix, "", line, number));
                    else
                    {
                        output.Add(HandLead(singlePrefix,"",line)+UnwrapHand(line));
                        measures.Add(number-1,ReadMeasureCells(output,firstLine,readingNotice));
                    }
                    previous = bar;
                    continue;
                }
                string left = Hand(score, byMeasure[number], bar, starts, 2, incomingTies, pedalStarts, pedalEnds, slursHere, convergingSlurs, bracketStarts, bracketEnds, hairpins, false, 0, measures!=null);
                if (bar.RepeatStart) { right = "<7" + right; left = "<7" + left; }
                if (!String.IsNullOrEmpty(bar.Volta)) { right = Volta(bar.Volta, right, number); left = Volta(bar.Volta, left, number); }
                right+=closingBar;
                left+=closingBar;
                if(measures!=null)
                {
                    output.Add(HandLead(prefix,".>",right)+UnwrapHand(right));
                    WriteOpeningExpressions(output, byMeasure[number], 2, prefix.Length + 2, number);
                    output.Add(HandLead(new String(' ',prefix.Length),"_>",left)+UnwrapHand(left));
                    measures.Add(number-1,ReadMeasureCells(output,firstLine,readingNotice));
                    previous=bar;
                    continue;
                }
                var rightLines = WrapHand(prefix, ".>", right, number);
                var leftLines = WrapHand(new String(' ', prefix.Length), "_>", left, number);
                if (rightLines.Count > 1 && leftLines.Count > 1)
                {
                    Require(!byMeasure[number].Any(entry=>entry.Staff==2 && entry.Beat==1 && Expressions(entry).Any(IsLongExpression)),
                        number, "a left-hand expression above a divided parallel");
                    DivideParallel(output, prefix, right, left, byMeasure[number], number);
                }
                else
                {
                    output.AddRange(rightLines);
                    WriteOpeningExpressions(output, byMeasure[number], 2, prefix.Length + 2, number);
                    output.AddRange(leftLines);
                }
                previous = bar;
            }
            return String.Join("\r\n", output) + "\r\n";
        }

        private static MeasureCells ReadMeasureCells(List<string> lines,int first,string readingNotice)
        {
            var text=new StringBuilder();
            var positions=new SortedList<int,long>();
            for(int line=first;line<lines.Count;line++)
            {
                if(line>first)text.Append("\r\n");
                for(int i=0;i<lines[line].Length;i++)
                {
                    char cell=lines[line][i];
                    if(cell>=0xE000)
                    {
                        positions[text.Length]=(cell-0xE000)*2048+lines[line][++i]-0xE000;
                    }
                    else text.Append(cell);
                }
            }
            return new MeasureCells(text.ToString(),positions,readingNotice);
        }

        private static int CellCount(string text)
        {
            return text.Count(cell=>cell<0xE000);
        }

        private static void WriteOpeningExpressions(List<string> output, IEnumerable<ComposerEvent> entries, int staff, int indent, int measure)
        {
            foreach(var entry in entries.Where(entry=>entry.Staff==staff && entry.Beat==1 && !entry.SuppliedRest))
                foreach(string expression in Expressions(entry).Where(IsLongExpression))
                {
                    string normalized=System.Text.RegularExpressions.Regex.Replace(expression.Trim(),@"\s+"," ");
                    Require(OpeningExpressionIsBraille(normalized),
                        measure,"an expression with punctuation or letters outside the supported text table");
                    string padding=new String(' ',indent);
                    string line=padding;
                    foreach(string word in (">"+normalized.ToUpperInvariant().Replace('.','\'')+">").Split(' '))
                    {
                        Require(padding.Length+word.Length<=LineWidth,measure,"a word wider than a Braille line");
                        if(line.Length>padding.Length && line.Length+1+word.Length>LineWidth) {output.Add(line);line=padding;}
                        if(line.Length>padding.Length) line+=" ";
                        line+=word;
                    }
                    output.Add(line);
                }
        }

        private static bool OpeningExpressionIsBraille(string text)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(text,@"^[A-Za-z]+\.?([ ]+[A-Za-z]+\.?)+$");
        }

        private static IEnumerable<string> Expressions(ComposerEvent entry)
        {
            return (entry.Words??"").Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries).Select(expression=>expression.Trim());
        }

        private static bool IsLongExpression(string expression)
        {
            return expression.Any(Char.IsWhiteSpace);
        }

        private static string Volta(string ending, string music, int measure)
        {
            string label = ending.Replace(" ", "");
            Require(System.Text.RegularExpressions.Regex.IsMatch(label, @"^[1-9][0-9]*(?:[-,][1-9][0-9]*)*$"),
                measure, "an alternate ending without numeric labels");
            return "#" + label.Replace(",", "#") + ((BrailleMusicEntry.AsciiMask(music.First(cell=>cell<0xE000)) & 7) != 0 ? "'" : "") + music;
        }

        // BANA 28.1.1 and 29.3.1. Divide both hands at the same musical position without changing any note lengths.
        private static void DivideParallel(List<string> output, string prefix, string right, string left,
            IEnumerable<ComposerEvent> entries, int measure)
        {
            var hands = Enumerable.Range(1, 2).Select(staff => entries.Where(entry => entry.Staff == staff && !entry.SuppliedRest)
                .OrderBy(entry => entry.Beat).ToList()).ToArray();
            var cells = new[] { right.Split('\u0001'), left.Split('\u0001') };
            Require(hands.Select((hand, index) => hand.Select(entry => entry.Voice).Distinct().Count() == 1 &&
                hand.Count == cells[index].Length).All(simple => simple), measure, "two dense hands with in-accords that need a divided parallel");
            var leftPositions = hands[1].Select((entry, index) => new { entry.Beat, Index = index })
                .ToDictionary(position => position.Beat, position => position.Index);
            var cuts = new List<Tuple<int, int>> { Tuple.Create(0, 0) };
            for (int i = 1; i < hands[0].Count; i++)
            {
                int j;
                if (!hands[0][i].Rest && leftPositions.TryGetValue(hands[0][i].Beat, out j) && j > 0 &&
                    !hands[1][j].Rest && IsTupletBoundary(hands[0], i) && IsTupletBoundary(hands[1], j))
                    cuts.Add(Tuple.Create(i, j));
            }
            cuts.Add(Tuple.Create(cells[0].Length, cells[1].Length));
            int current = 0;
            while (current < cuts.Count - 1)
            {
                var from = cuts[current];
                string number = current == 0 ? prefix : prefix.TrimEnd() + "'";
                int best = current, bestBeat = current;
                for (int i = current + 1; i < cuts.Count; i++)
                {
                    var to = cuts[i];
                    bool more = i < cuts.Count - 1;
                    string upper = ParallelSegment(number, ".>", cells[0], from.Item1, to.Item1, more);
                    string lower = ParallelSegment(new String(' ', number.Length), "_>", cells[1], from.Item2, to.Item2, more);
                    if (CellCount(upper) > LineWidth || CellCount(lower) > LineWidth) break;
                    best = i;
                    if (!more || Decimal.Truncate(hands[0][to.Item1].Beat) == hands[0][to.Item1].Beat) bestBeat = i;
                }
                Require(best > current, measure, "two dense hands with no shared place to divide the parallel");
                if (best < cuts.Count - 1 && bestBeat > current) best = bestBeat;
                var end = cuts[best];
                output.Add(ParallelSegment(number, ".>", cells[0], from.Item1, end.Item1, best < cuts.Count - 1));
                output.Add(ParallelSegment(new String(' ', number.Length), "_>", cells[1], from.Item2, end.Item2, best < cuts.Count - 1));
                current = best;
            }
        }

        private static bool IsTupletBoundary(List<ComposerEvent> hand, int next)
        {
            int position = 0;
            for (int i = 0; i < next; i++) position = position == 0 ? hand[i].TupletActual - 1 : position - 1;
            return position == 0;
        }

        private static string ParallelSegment(string prefix, string sign, string[] groups, int from, int through, bool more)
        {
            string first = groups[from].Replace("\u0002", "").Replace("\u0003", "");
            string separator = (BrailleMusicEntry.AsciiMask(first.First(cell=>cell<0xE000)) & 7) != 0 ? "'" : "";
            return prefix + sign + separator + first + String.Concat(groups.Skip(from + 1).Take(through - from - 1).Select(WithoutRunOverOctave))
                + (more ? "\"" : "");
        }

        private static Hairpins HairpinSigns(ComposerDocument score, long[] starts)
        {
            var signs = new Hairpins();
            foreach (var span in score.Spans.Where(mark => mark.Kind == "crescendo" || mark.Kind == "diminuendo"))
            {
                long begin = ComposerExpression.Begin(score, span), end = ComposerExpression.End(score, span);
                var affected = score.Events.Where(entry => entry.PartId == span.PartId && entry.Staff == span.Staff && entry.Voice == span.Voice && !entry.Rest)
                    .Select(entry => new TimedEvent(entry, ScoreComposer.Start(score, entry, starts)))
                    .Where(note => note.Start >= begin && note.Start < end).OrderBy(note => note.Start).ToList();
                Require(affected.Count > 0, span.StartMeasure, "a hairpin without any affected notes");
                bool crescendo = span.Kind == "crescendo";
                AppendSign(signs.Opening,affected[0].Event,crescendo?">C":">D");
                AppendSign(signs.Closing,affected[affected.Count-1].Event,crescendo?">3":">4");
            }
            return signs;
        }

        private static void AppendSign(Dictionary<ComposerEvent,string> signs,ComposerEvent entry,string sign)
        {
            string previous;
            signs.TryGetValue(entry,out previous);
            signs[entry]=(previous??"")+sign;
        }

        private sealed class Hairpins
        {
            public readonly Dictionary<ComposerEvent, string> Opening = new Dictionary<ComposerEvent, string>();
            public readonly Dictionary<ComposerEvent, string> Closing = new Dictionary<ComposerEvent, string>();
        }

        private static string HandLead(string prefix,string sign,string music)
        {
            return prefix + sign + (sign.Length > 0 && (BrailleMusicEntry.AsciiMask(music.First(cell=>cell<0xE000)) & 7) != 0 ? "'" : "");
        }

        private static string UnwrapHand(string music)
        {
            return String.Concat(music.Split('\u0001').Select(WithoutRunOverOctave));
        }

        private static List<string> WrapHand(string prefix, string sign, string music, int measure)
        {
            string lead = HandLead(prefix,sign,music);
            string[] groups = music.Split('\u0001');
            var lines = new List<string>();
            var line = new StringBuilder(lead);
            foreach (string encoded in groups.Where(group => group.Length > 0))
            {
                string group = WithoutRunOverOctave(encoded);
                if (CellCount(line.ToString()) + CellCount(group) > LineWidth)
                {
                    ScoreComposer.Require(line.Length > lead.Length, "Measure " + measure + " has a music sign group wider than the line.");
                    lines.Add(line.ToString());
                    lead = new String(' ', sign.Length == 0 ? 2 : prefix.Length + 3);
                    line = new StringBuilder(lead);
                    group = encoded.Replace("\u0002", "").Replace("\u0003", "");
                }
                ScoreComposer.Require(CellCount(line.ToString()) + CellCount(group) <= LineWidth, "Measure " + measure + " has a music sign group wider than the line.");
                line.Append(group);
            }
            lines.Add(line.ToString());
            return lines;
        }

        private static string WithoutRunOverOctave(string group)
        {
            int optional = group.IndexOf('\u0002');
            return optional < 0 ? group : group.Remove(optional, group.IndexOf('\u0003', optional) - optional + 1);
        }

        private static ComposerEvent PedalEvent(IEnumerable<ComposerEvent> entries, int staff, int voice, decimal beat)
        {
            return entries.SingleOrDefault(entry => entry.Staff == staff && entry.Voice == voice && entry.Beat == beat);
        }

        private static string Number(int value, string digits)
        {
            return new String(value.ToString(CultureInfo.InvariantCulture).Select(digit => digits[digit - '0']).ToArray());
        }

        private static void AppendKeySigns(StringBuilder heading, int count, char sign)
        {
            if (count <= 3) heading.Append(sign, count);
            else heading.Append('#').Append(Number(count, UpperDigits)).Append(sign);
        }

        private static string Hand(ComposerDocument score, IEnumerable<ComposerEvent> entries, ComposerBar bar, long[] starts, int staff,
            HashSet<ComposerPitch> incomingTies, HashSet<ComposerEvent> pedalStarts, HashSet<ComposerEvent> pedalEnds,
            HashSet<ComposerEvent> slursHere, HashSet<ComposerEvent> convergingSlurs, HashSet<ComposerEvent> bracketStarts, HashSet<ComposerEvent> bracketEnds, Hairpins hairpins,
            bool downward, int writtenOctaves, bool includePositions)
        {
            var hand = entries.Where(entry => entry.Staff == staff)
                .Where(entry => !entry.SuppliedRest)
                .Select(entry => new TimedEvent(entry, ScoreComposer.Start(score, entry, starts))).ToList();
            long begin = starts[bar.Number - 1], end = starts[bar.Number];
            if (hand.Count == 0)
            {
                string position=includePositions?"\uE000\uE000":"";
                if (bar.PickupTicks == 0) return position+"M";
                var rests = new StringBuilder(position);
                AddRests(rests, end - begin, bar.Number);
                return rests.ToString();
            }
            Require(hand.All(note => note.End <= end), bar.Number, "an event that crosses a bar line without a written tie");
            var divisions = new List<long> { begin };
            bool pickup = bar.PickupTicks > 0;
            foreach (long boundary in hand.Select(note => note.Start).Concat(hand.Select(note => note.End)).Distinct().OrderBy(tick => tick))
            {
                if (boundary <= begin || boundary >= end || hand.Any(note => note.Start < boundary && note.End > boundary)) continue;
                var ending = new HashSet<int>(hand.Where(note => note.End == boundary).Select(note => note.Event.Voice));
                var starting = hand.Where(note => note.Start == boundary).Select(note => note.Event.Voice);
                if (!ending.SetEquals(starting)) divisions.Add(boundary);
            }
            divisions.Add(end);
            var sections = new List<string>();
            for (int i = 0; i + 1 < divisions.Count; i++)
            {
                long from = divisions[i], through = divisions[i + 1];
                var voices = hand.Where(note => note.Start >= from && note.Start < through)
                    .GroupBy(note => note.Event.Voice).OrderBy(voice => voice.Key).ToList();
                Require(voices.Count > 0, bar.Number, "an unwritten gap in the hand");
                string separator = divisions.Count == 2 && !pickup ? "<>" : "\"1";
                sections.Add(String.Join(separator, voices.Select(voice => Lane(voice, bar, incomingTies, from, through,
                    voices.Count > 1, pedalStarts, pedalEnds, slursHere, convergingSlurs, bracketStarts, bracketEnds, hairpins, downward, writtenOctaves, includePositions))));
            }
            return String.Join(".K", sections);
        }

        private static string Lane(IEnumerable<TimedEvent> lane, ComposerBar bar, HashSet<ComposerPitch> incomingTies,
            long from, long through, bool multipleVoices,
            HashSet<ComposerEvent> pedalStarts, HashSet<ComposerEvent> pedalEnds, HashSet<ComposerEvent> slursHere, HashSet<ComposerEvent> convergingSlurs,
            HashSet<ComposerEvent> bracketStarts, HashSet<ComposerEvent> bracketEnds, Hairpins hairpins, bool downward, int writtenOctaves, bool includePositions)
        {
            var output = new StringBuilder();
            var active = new Dictionary<int, int>();
            long expected = from;
            int previousDegree = -1;
            int tupletRemaining = 0, activeTuplet = 1;
            foreach (var note in lane.OrderBy(note => note.Start))
            {
                if (output.Length > 0) output.Append('\u0001');
                var entry = note.Event;
                Require(entry.Beat==1 || !Expressions(entry).Any(IsLongExpression),bar.Number,"a longer expression within a measure");
                var inlineExpressions=Expressions(entry).Where(expression=>!IsLongExpression(expression)).ToList();
                if (multipleVoices && note.Start > expected)
                {
                    Require(tupletRemaining == 0, bar.Number, "an unwritten gap inside a tuplet");
                    AddRests(output, note.Start - expected, bar.Number);
                    expected = note.Start;
                }
                Require(note.Start == expected, bar.Number, "unwritten gaps or overlapping events");
                if(includePositions)
                {
                    long barOffset=(long)Decimal.Round((entry.Beat-1)*ScoreComposer.Quarter*4/bar.Denominator);
                    // Keep the onset alongside its cell group through wrapping, then strip these markers.
                    output.Append((char)(0xE000+barOffset/2048)).Append((char)(0xE000+barOffset%2048));
                }
                Require(String.IsNullOrEmpty(entry.Gesture) && String.IsNullOrEmpty(entry.Legato) &&
                    entry.Lyrics.Count == 0, bar.Number, "words or other markings");
                int actual = entry.TupletActual, normal = entry.TupletNormal;
                Require((actual == 1 && normal == 1) || (actual == 3 && normal == 2) || ((actual == 5 || actual == 7) && normal == 4) ||
                    (actual == 9 && normal == 8),
                    bar.Number, "a tuplet outside the supported ratios");
                Require(tupletRemaining == 0 || actual == activeTuplet, bar.Number, "an incomplete tuplet");
                string tuplet = "";
                if (actual > 1)
                {
                    if (tupletRemaining == 0)
                    {
                        tuplet = actual == 3 ? "2" : "_" + actual.ToString(CultureInfo.InvariantCulture) + "'";
                        tupletRemaining = activeTuplet = actual;
                    }
                    tupletRemaining--;
                }
                expected = note.End;
                string type = entry.Duration;
                int dots = ScoreComposer.SplitDurationDots(ref type);
                int index = Array.IndexOf(ScoreComposer.Durations, type);
                Require(index >= 0, bar.Number, "a duration outside the note and rest table");
                if (pedalStarts.Contains(entry)) output.Append("<C");
                if (!String.IsNullOrEmpty(entry.HarpPedals))
                {
                    var positions=entry.HarpPedals.Split(' ').Select(mark=>mark.EndsWith("-1")?'B':mark.EndsWith("0")?'1':'2').ToArray();
                    output.Append(">-").Append(positions,0,3).Append('L').Append(positions,3,4).Append('\'');
                    previousDegree=-1;
                }
                int length = 3 - index % 4;
                bool opensBracket = bracketStarts.Contains(entry);
                if (entry.Rest)
                {
                    Require(String.IsNullOrEmpty(entry.Dynamic) && String.IsNullOrEmpty(entry.Articulation), bar.Number, "dynamics or articulations on rests");
                    if (!String.IsNullOrEmpty(entry.Words))
                    {
                        char afterWord = tuplet.Length > 0 ? tuplet[0] : BrailleMusicEntry.AsciiCell(BrailleMusicEntry.Rests[length]);
                        AppendWords(output, inlineExpressions, afterWord, bar.Number);
                        previousDegree = -1;
                    }
                    output.Append(tuplet);
                    output.Append(BrailleMusicEntry.AsciiCell(BrailleMusicEntry.Rests[length])).Append('\'', dots);
                    if (entry.Fermata) output.Append("<L");
                    if (pedalEnds.Contains(entry)) output.Append("*C");
                    continue;
                }
                int restated = entry.Pitches.Count(incomingTies.Contains);
                if (restated > 0) output.Append(restated > 1 ? ".C" : "@C");
                var pitches = entry.Pitches.Select(pitch => Pitch(pitch, writtenOctaves)).OrderBy(pitch => downward ? -pitch.Degree : pitch.Degree).ToList();
                var anchor = pitches[0];
                string prefix = Accidental(anchor, bar.KeyFifths.GetValueOrDefault(), active);
                string articulation = "";
                if (!String.IsNullOrEmpty(entry.Articulation))
                {
                    articulation = BrailleMusicEntry.Articulations.FirstOrDefault(pair => pair.Value == entry.Articulation).Key;
                    Require(articulation != null, bar.Number, "an articulation outside the Braille sign table");
                }
                string arpeggio = entry.Arpeggio == "down" ? ">KK" : entry.Arpeggio == "up" ? ">K" : "";
                string bow = entry.Bow == "down" ? "<B" : entry.Bow == "up" ? "<'" : "";
                char following = opensBracket ? ';' : bow.Length > 0 ? '<' : arpeggio.Length > 0 ? '>' : articulation.Length > 0 ? articulation[0] : tuplet.Length > 0 ? tuplet[0] :
                    prefix.Length > 0 ? prefix[0] : BrailleMusicEntry.AsciiCell(BrailleMusicEntry.Octaves[Math.Min(7, Math.Max(1, anchor.Octave))]);
                string openHairpin, closeHairpin;
                bool opensHairpin = hairpins.Opening.TryGetValue(entry, out openHairpin);
                if (!String.IsNullOrEmpty(entry.Words))
                    AppendWords(output, inlineExpressions, String.IsNullOrEmpty(entry.Dynamic) && !opensHairpin ? following : '>', bar.Number);
                if (!String.IsNullOrEmpty(entry.Dynamic))
                {
                    output.Append('>').Append(entry.Dynamic.ToUpperInvariant());
                    if (!opensHairpin && (BrailleMusicEntry.AsciiMask(following) & 7) != 0) output.Append('\'');
                }
                if (opensHairpin)
                {
                    output.Append(openHairpin);
                    if ((BrailleMusicEntry.AsciiMask(following) & 7) != 0) output.Append('\'');
                }
                if (opensBracket) output.Append(";B");
                output.Append(bow);
                output.Append(arpeggio);
                output.Append(articulation);
                output.Append(tuplet);
                output.Append(prefix);
                int distance = Math.Abs(anchor.Degree - previousDegree);
                bool needsOctave = previousDegree < 0 || distance > 4 || (distance >= 3 && previousDegree / 7 != anchor.Octave) ||
                    opensHairpin || !String.IsNullOrEmpty(entry.Dynamic) || !String.IsNullOrEmpty(entry.Words);
                if (!needsOctave) output.Append('\u0002');
                Octave(output, anchor.Octave);
                if (!needsOctave) output.Append('\u0003');
                output.Append(BrailleMusicEntry.AsciiCell(BrailleMusicEntry.Notes[anchor.Letter] | BrailleMusicEntry.Lengths[length])).Append('\'', dots);
                if (anchor.Finger >= 0) output.Append(BrailleMusicEntry.PianoFingers[anchor.Finger==0?5:anchor.Finger]);
                bool chordTie = pitches.Count > 1 && pitches.All(pitch => pitch.Tie);
                if (anchor.Tie && !chordTie) output.Append("@C");
                for (int i = 1; i < pitches.Count; i++)
                {
                    var pitch = pitches[i];
                    int interval = Math.Abs(pitch.Degree - anchor.Degree);
                    Require(interval > 0, bar.Number, "a written unison");
                    output.Append(Accidental(pitch, bar.KeyFifths.GetValueOrDefault(), active));
                    if (i == 1 ? interval > 7 : Math.Abs(pitch.Degree - pitches[i - 1].Degree) >= 7) Octave(output, pitch.Octave);
                    output.Append(BrailleMusicEntry.AsciiCell(BrailleMusicEntry.Intervals[(interval - 1) % 7 + 1]));
                    if (pitch.Finger >= 0) output.Append(BrailleMusicEntry.PianoFingers[pitch.Finger==0?5:pitch.Finger]);
                    if (pitch.Tie && !chordTie) output.Append("@C");
                }
                if (slursHere.Contains(entry)) output.Append(convergingSlurs.Contains(entry)?",C":"C");
                if (chordTie) output.Append(".C");
                if (bracketEnds.Contains(entry)) output.Append("^2");
                bool closesHairpin = hairpins.Closing.TryGetValue(entry, out closeHairpin);
                if (closesHairpin) output.Append(closeHairpin);
                if (entry.Fermata) output.Append("<L");
                if (pedalEnds.Contains(entry)) output.Append("*C");
                previousDegree = closesHairpin ? -1 : anchor.Degree;
            }
            Require(tupletRemaining == 0, bar.Number, "an incomplete tuplet");
            if (multipleVoices && through > expected)
            {
                AddRests(output, through - expected, bar.Number);
                expected = through;
            }
            Require(expected == through, bar.Number, "an incomplete section or an unequal in-accord");
            return output.ToString();
        }

        private static void AppendWords(StringBuilder output,IList<string> words,char following,int measure)
        {
            for(int i=0;i<words.Count;i++) AppendWord(output,words[i],i+1==words.Count?following:'>',measure);
        }

        private static void AppendWord(StringBuilder output,string word,char following,int measure)
        {
            Require(System.Text.RegularExpressions.Regex.IsMatch(word, "^[A-Za-z]+[.]?$"),
                measure,"a text expression that needs more than one uncontracted word");
            string code=word.TrimEnd('.').ToUpperInvariant();
            if(word.EndsWith(".")&&new[]{"CRESC","CRES","CRE","CR"}.Contains(code)) code="CR";
            if(word.EndsWith(".")&&new[]{"DECRESC","DECRES","DEC","DECR"}.Contains(code)) code="DECR";
            output.Append('>').Append(code);
            if (word.EndsWith(".") || (following != '>' && (BrailleMusicEntry.AsciiMask(following) & 7) != 0)) output.Append('\'');
        }

        private static void AddRests(StringBuilder output, long missing, int measure)
        {
            // BANA 5.2 and 11.1.1. Dot 5 marks rests supplied to complete an independent voice.
            for (int index = 0; index < ScoreComposer.Durations.Length && missing > 0; index++)
            {
                long ticks = ScoreComposer.Duration(ScoreComposer.Durations[index]);
                while (missing >= ticks)
                {
                    output.Append('"').Append(BrailleMusicEntry.AsciiCell(BrailleMusicEntry.Rests[3 - index % 4]));
                    missing -= ticks;
                }
            }
            Require(missing == 0, measure, "an independent voice gap that needs a tuplet rest");
        }

        private sealed class TimedEvent
        {
            internal readonly ComposerEvent Event;
            internal readonly long Start, End;

            internal TimedEvent(ComposerEvent entry, long start)
            {
                Event = entry;
                Start = start;
                End = start + ScoreComposer.Duration(entry.Duration, entry.TupletActual, entry.TupletNormal);
            }
        }

        private static string Accidental(Tone pitch, int fifths, Dictionary<int, int> active)
        {
            int prior;
            string order = fifths < 0 ? "BEADGCF" : "FCGDAEB";
            if (!active.TryGetValue(pitch.Degree, out prior))
                prior = order.IndexOf("CDEFGAB"[pitch.Letter]) < Math.Abs(fifths) ? Math.Sign(fifths) : 0;
            active[pitch.Degree] = pitch.Alteration;
            return prior == pitch.Alteration && !pitch.Explicit ? "" : new String(pitch.Alteration == 0 ? '*' : pitch.Alteration < 0 ? '<' : '%',
                Math.Max(1, Math.Abs(pitch.Alteration)));
        }

        private static void Octave(StringBuilder output, int octave)
        {
            output.Append(BrailleMusicEntry.AsciiCell(BrailleMusicEntry.Octaves[Math.Min(7, Math.Max(1, octave))]),
                octave == 0 || octave == 8 ? 2 : 1);
        }

        private static Tone Pitch(ComposerPitch pitch, int writtenOctaves)
        {
            string step;
            int alteration, octave;
            ScoreComposer.Pitch(pitch.Name, out step, out alteration, out octave);
            octave += writtenOctaves;
            ScoreComposer.Require(octave >= 0 && octave <= 8, "The score contains a pitch beyond the supported Braille octaves.");
            return new Tone { Letter = "CDEFGAB".IndexOf(step[0]), Alteration = alteration, Octave = octave, Tie = pitch.TieNext,
                Finger = pitch.Finger, Explicit = pitch.WrittenAccidental };
        }

        private static void Require(bool okay, int number, string detail)
        {
            if (!okay) throw new InvalidDataException("Measure " + number + " contains " + detail + ".");
        }

        private sealed class Tone
        {
            internal int Letter, Alteration, Octave, Finger;
            internal bool Tie, Explicit;
            internal int Degree { get { return Octave * 7 + Letter; } }
        }
    }
}
