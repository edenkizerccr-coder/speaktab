using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AccessibleGuitarTabReader
{
    public sealed partial class ReaderForm
    {
        private sealed class VoiceChordTone
        {
            internal int Midi;
            internal string Pitch;
            internal string Staff;
            internal string Voice;
            internal int StringIndex;
            internal bool Held;
            internal string Display;
        }

        private object voiceChordSource;
        private int voiceChordTimeStart = -1;
        private int voiceChordToneIndex = -1;

        private string HandleVoiceChordCommand(string command)
        {
            if (command != "read all notes here" && command != "next note in chord" &&
                command != "previous note in chord") return null;
            bool italian = AppLocale.Language == "it-IT";
            if (PositionCount() == 0) return italian ? "Apri prima uno spartito o una tabella di accordi." : "Open a chart first.";

            int position = Math.Max(0, SelectedGlobalIndex());
            int timeStart = TimeStart(position);
            object source = beatChart != null ? (object)beatChart : document;
            if (!Object.ReferenceEquals(source, voiceChordSource) || timeStart != voiceChordTimeStart)
            {
                voiceChordSource = source;
                voiceChordTimeStart = timeStart;
                voiceChordToneIndex = -1;
            }

            List<VoiceChordTone> tones = VoiceChordTones(position);
            if (tones.Count == 0)
                return italian ? "Non ci sono note con altezza indicata in questa posizione. La posizione non cambia." :
                    "No supplied pitched notes at this position. Your place is unchanged.";

            if (command == "read all notes here")
            {
                string all = (italian
                    ? tones.Count == 1 ? "Una nota con altezza indicata" :
                        tones.Count.ToString(CultureInfo.InvariantCulture) + " note simultanee con altezza indicata"
                    : tones.Count == 1 ? "One pitched note" :
                        tones.Count.ToString(CultureInfo.InvariantCulture) + " simultaneous pitched notes") +
                    (italian ? " in questa posizione, dal grave all'acuto: " : " at this position, low to high: ") +
                    String.Join(", ", tones.Select(t => t.Display).ToArray()) + ".";
                detailBox.Text = all;
                return all;
            }

            int direction = command == "next note in chord" ? 1 : -1;
            int next = voiceChordToneIndex < 0 ?
                (direction > 0 ? 0 : tones.Count - 1) : voiceChordToneIndex + direction;
            if (next < 0 || next >= tones.Count)
                return italian ? "Non c'è una nota " + (direction > 0 ? "successiva" : "precedente") +
                    " in questo accordo. La posizione non cambia." :
                    "No " + (direction > 0 ? "next" : "previous") +
                    " note in this chord. Your place is unchanged.";
            voiceChordToneIndex = next;
            string result = (italian ? "Nota " : "Note ") + (next + 1).ToString(CultureInfo.InvariantCulture) +
                (italian ? " di " : " of ") + tones.Count.ToString(CultureInfo.InvariantCulture) +
                (italian ? " in questa posizione: " : " at this position: ") + tones[next].Display + ".";
            detailBox.Text = result;
            return result;
        }

        private List<VoiceChordTone> VoiceChordTones(int position)
        {
            bool italian = AppLocale.Language == "it-IT";
            var tones = new List<VoiceChordTone>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            if (beatChart == null)
            {
                int[] frets = document.Events[position].Frets;
                if (frets != null && openMidiNotes != null)
                    for (int s = 0; s < Math.Min(frets.Length, openMidiNotes.Length); s++)
                    {
                        if (frets[s] < 0) continue;
                        int midi = openMidiNotes[s] + frets[s];
                        if (midi < 0 || midi > 127) continue;
                        tones.Add(new VoiceChordTone {
                            Midi = midi, Pitch = italian || AppLocale.UseSolfege
                                ? ItalianMusicReadout.PitchLabel(ReadingStringPitch(midi)) : ReadingStringPitch(midi),
                            StringIndex = s, Staff = "", Voice = "", Held = false
                        });
                    }
            }
            else
            {
                int start = TimeStart(position), end = TimeEnd(position);
                Action<PlaybackNote, bool> add = (note, held) =>
                {
                    if (note == null || note.IsPercussion || note.Midi < 0 || note.Midi > 127) return;
                    string key = note.Midi.ToString(CultureInfo.InvariantCulture) + "|" +
                        (note.SourceStaff ?? "") + "|" + (note.SourceVoice ?? "") + "|" +
                        note.StringIndex.ToString(CultureInfo.InvariantCulture);
                    if (!seen.Add(key)) return;
                    tones.Add(new VoiceChordTone {
                        Midi = note.Midi, Pitch = italian || AppLocale.UseSolfege
                            ? ItalianMusicReadout.PitchLabel(ReadingPitch(note, true)) : ReadingPitch(note, true),
                        Staff = note.SourceStaff ?? "", Voice = note.SourceVoice ?? "",
                        StringIndex = note.StringIndex, Held = held
                    });
                };
                for (int i = start; i <= end; i++)
                {
                    BeatStep step = beatChart.Beats[i];
                    foreach (PlaybackNote note in step.PlaybackNotes)
                        add(note, note.Tie && HasTieOrigin(step, note));
                }

                double now = beatChart.Beats[start].PlaybackQuarter;
                if (!beatChart.TimingIsInferred && now >= 0)
                    foreach (BeatStep earlier in beatChart.Beats)
                    {
                        if (earlier.PlaybackQuarter < 0 || earlier.PlaybackQuarter >= now - 0.000001)
                            continue;
                        foreach (PlaybackNote note in earlier.PlaybackNotes)
                        {
                            if (note.IsPercussion || note.Tie && HasTieOrigin(earlier, note) ||
                                note.Duration <= 0 ||
                                earlier.PlaybackQuarter + SoundingDuration(earlier, note) <= now + 0.000001)
                                continue;
                            bool replaced = beatChart.Beats.Any(b =>
                                b.PlaybackQuarter > earlier.PlaybackQuarter + 0.000001 &&
                                b.PlaybackQuarter <= now + 0.000001 &&
                                b.PlaybackNotes.Any(n => !n.Tie && SameContextNote(n, note)));
                            if (!replaced) add(note, true);
                        }
                    }
            }

            tones = tones.OrderBy(t => t.Midi).ThenBy(t => t.Staff, StringComparer.Ordinal)
                .ThenBy(t => t.Voice, StringComparer.Ordinal).ThenBy(t => t.StringIndex).ToList();
            var repeated = new HashSet<string>(tones.GroupBy(t => t.Pitch, StringComparer.Ordinal)
                .Where(g => g.Count() > 1).Select(g => g.Key), StringComparer.Ordinal);
            foreach (VoiceChordTone tone in tones)
            {
                string context = tone.StringIndex >= 0 ? (italian ? "corda " : "string ") +
                    (tone.StringIndex + 1).ToString(CultureInfo.InvariantCulture) :
                    !String.IsNullOrWhiteSpace(tone.Staff) ? (italian ? "pentagramma " : "staff ") + tone.Staff :
                    !String.IsNullOrWhiteSpace(tone.Voice) ? (italian ? "voce " : "voice ") + tone.Voice : "";
                tone.Display = tone.Pitch +
                    (repeated.Contains(tone.Pitch) && context.Length > 0 ? " (" + context + ")" : "") +
                    (tone.Held ? (italian ? " (tenuta)" : " (held)") : "");
            }
            return tones;
        }
    }
}
