using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace AccessibleGuitarTabReader {
public sealed class ComposerEntryCursor {
    public string PartId = "P1";
    public int Staff = 1, Voice = 1, Measure = 1;
    public decimal Beat = 1;
    public string Duration = "quarter";
}
public sealed class ComposerEntryDraft {
    public List<ComposerEvent> Notes = new List<ComposerEvent>();
    public ComposerEvent Current = new ComposerEvent();
    public string PitchLetter = "C", Accidental = "natural";
    public int Octave = 4, GuitarString = 1, GuitarFret;
    public string PercussionSound="Acoustic Snare";
    public bool GuitarFingering, Advanced;
    public int PianoStaffMode = -1; // -1 is an older draft, 0 automatic, 1 upper, 2 lower.
    public List<ComposerEntryCursor> PianoCursors = new List<ComposerEntryCursor>();
    public int PianoActiveStaff, PianoStartMeasure, PianoWorkingMeasure;
    public decimal PianoStartBeat;
    public string PianoStartDuration = "quarter";
    public bool PianoMeasurePinned;
    public bool PianoSelectorPreferred = true;
    public List<string> PianoChordTones = new List<string>();
    public bool PianoManualPosition;
    public int LyricVerse=1; public string LyricText="",LyricSyllabic="single"; public bool LyricExtend;
    public bool Advance = true;
    public string PitchText = "", ChordText = "", WordsText = "", BeatText = "";
}
public sealed class ComposerWorkspace {
    public string Description = "";
    public string BrailleDraft = "";
    public bool BrailleAscii;
    public string EntryBeatText = "";
    public string Clarification = "";
    public string ChatQuestion = "", ChatReply = "", ChatConversation = "";
    public ComposerContext Context = new ComposerContext();
    public ComposerEntryDraft Entry;
    public ComposerDocument Review;
    public bool ReviewUsesEntry;
    public bool ReviewUsesDescription;
    public bool ReviewUsesBraille;
}
public sealed class ComposerProjectFile {
    public string Format = "SpeakTab composition and unfinished entry";
    public int Version = 2;
    public ComposerDocument Score;
    public ComposerWorkspace Workspace;
}
public static class ComposerWorkspaceStore {
    public static void Save(string path, ComposerDocument score, ComposerWorkspace workspace) {
        ScoreComposer.Validate(score);
        Check(workspace);
        ComposerMusicXml.AtomicWrite(path, ComposerJson.Write(new ComposerProjectFile { Score=score, Workspace=workspace }));
    }
    public static ComposerDocument Read(string path, out ComposerWorkspace workspace) {
        workspace = null;
        var info = new FileInfo(path);
        ScoreComposer.Require(info.Exists && info.Length <= 64000000, "Project file is missing or larger than 64 MB.");
        string text = File.ReadAllText(path);
        if (!text.TrimStart().StartsWith("<")) {
            var data = ComposerJson.Serializer().DeserializeObject(text) as Dictionary<string,object>;
            if (data != null && data.ContainsKey("Format")) {
                var file = ComposerJson.Read<ComposerProjectFile>(text);
                ScoreComposer.Require(file.Format == "SpeakTab composition and unfinished entry" && file.Version == 2,
                    "This project uses an unsupported file format.");
                ScoreComposer.Validate(file.Score);
                Check(file.Workspace);
                workspace = file.Workspace;
                return file.Score;
            }
        }
        return ComposerMusicXml.ReadProject(path);
    }
    static void Check(ComposerWorkspace workspace) {
        if (workspace == null) return;
        ScoreComposer.Require(workspace.Description != null && workspace.Description.Length <= 20000,
            "The saved description is too long.");
        ScoreComposer.Require((workspace.BrailleDraft??"").Length <= 2000, "The saved Braille music entry is too long.");
        ScoreComposer.Require((workspace.EntryBeatText??"").Length<=100,"The saved beat field is too long.");
        ScoreComposer.Require((workspace.Clarification??"").Length<=50000,"The saved clarification is too long.");
        ScoreComposer.Require((workspace.ChatQuestion??"").Length<=20000&&(workspace.ChatReply??"").Length<=20000&&(workspace.ChatConversation??"").Length<=50000,"The saved composer conversation is too long.");
        if (workspace.Review != null) ScoreComposer.Validate(workspace.Review);
        if (workspace.Entry != null) {
            ScoreComposer.Require(workspace.Entry.Notes != null && workspace.Entry.Notes.Count <= 1000 && workspace.Entry.Current != null,
                "The saved note-entry draft is invalid.");
            ScoreComposer.Require(ComposerJson.Write(workspace.Entry).Length <= 8000000, "The saved note-entry draft is too large.");
            ScoreComposer.Require((workspace.Entry.PitchText??"").Length<=20000&&(workspace.Entry.ChordText??"").Length<=4000&&
                (workspace.Entry.WordsText??"").Length<=20000&&(workspace.Entry.BeatText??"").Length<=100&&(workspace.Entry.LyricText??"").Length<=500&&workspace.Entry.LyricVerse>=1&&workspace.Entry.LyricVerse<=20&&new[]{"single","begin","middle","end"}.Contains(workspace.Entry.LyricSyllabic),
                "One saved entry field is too long.");
            ScoreComposer.Require(workspace.Entry.PianoCursors!=null&&workspace.Entry.PianoCursors.Count<=200&&
                workspace.Entry.PianoCursors.All(cursor=>cursor!=null&&cursor.PartId!=null&&cursor.PartId.Length<=100&&cursor.Staff>=1&&cursor.Staff<=2&&cursor.Voice>=1&&cursor.Voice<=8&&cursor.Measure>=1&&cursor.Measure<=500&&cursor.Beat>=1&&cursor.Beat<=32&&cursor.Duration!=null&&cursor.Duration.Length<=40)&&
                workspace.Entry.PianoActiveStaff>=0&&workspace.Entry.PianoActiveStaff<=2&&workspace.Entry.PianoStartMeasure>=0&&workspace.Entry.PianoStartMeasure<=500&&workspace.Entry.PianoWorkingMeasure>=0&&workspace.Entry.PianoWorkingMeasure<=500&&
                workspace.Entry.PianoStartBeat>=0&&workspace.Entry.PianoStartBeat<=32&&workspace.Entry.PianoStartDuration!=null&&workspace.Entry.PianoStartDuration.Length<=40,
                "The saved piano note positions are invalid.");
            ScoreComposer.Require(workspace.Entry.PianoChordTones!=null&&workspace.Entry.PianoChordTones.Count<=20&&workspace.Entry.PianoChordTones.All(pitch=>pitch!=null&&pitch.Length<=20),
                "The saved piano chord is invalid.");
        }
    }
}
public sealed class ComposerEntrySession {
    readonly ComposerDocument original;
    public readonly List<ComposerEvent> Notes = new List<ComposerEvent>();
    public ComposerEntrySession(ComposerDocument score, IEnumerable<ComposerEvent> notes = null) {
        original = ComposerJson.Clone(score);
        if (notes != null) Notes.AddRange(notes.Select(ComposerJson.Clone));
    }
    public ComposerDocument Working(bool requireCompletedTies) {
        return Build(Notes, requireCompletedTies);
    }
    ComposerDocument Build(IEnumerable<ComposerEvent> notes, bool requireCompletedTies) {
        var result = ComposerJson.Clone(original);
        foreach (var note in notes) {
            ScoreComposer.Require(note != null && note.Measure >= 1 && note.Measure <= 500, "Choose a measure from 1 through 500.");
            result.Settings.Measures = Math.Max(result.Settings.Measures, note.Measure);
            var copy = ComposerJson.Clone(note);
            if (String.IsNullOrEmpty(copy.Id)) copy.Id = ScoreComposer.Id();
            result.Events.Add(copy);
            long end = ScoreComposer.Start(result, copy, ScoreComposer.Starts(result)) +
                ScoreComposer.Duration(copy.Duration, copy.TupletActual, copy.TupletNormal);
            while (end > ScoreComposer.Starts(result).Last() && result.Settings.Measures < 500) result.Settings.Measures++;
        }
        var validation = ComposerJson.Clone(result);
        if (!requireCompletedTies)
            foreach (var pitch in validation.Events.SelectMany(n => n.Pitches)) pitch.TieNext = false;
        ScoreComposer.Validate(validation);
        return result;
    }
    public ComposerContext Add(ComposerEvent note) {
        ScoreComposer.Require(Notes.Count < 1000, "Review and apply these notes before entering another group.");
        var copy = ComposerJson.Clone(note);
        copy.Id = ScoreComposer.Id();
        var prospective = Notes.Concat(new[] { copy }).ToList();
        var working = Build(prospective, false);
        long end = ScoreComposer.Start(working, copy, ScoreComposer.Starts(working)) +
            ScoreComposer.Duration(copy.Duration, copy.TupletActual, copy.TupletNormal);
        int nextMeasure; decimal nextBeat;
        if (end == ScoreComposer.Starts(working).Last()) { nextMeasure=working.Settings.Measures+1; nextBeat=1; }
        else ScoreComposer.Locate(working, end, out nextMeasure, out nextBeat);
        Notes.Add(copy);
        return new ComposerContext { PartId=copy.PartId, Measure=nextMeasure, Beat=nextBeat,
            Staff=copy.Staff, Voice=copy.Voice, Duration=copy.Duration };
    }
    public ComposerProposal Proposal() {
        var working = Working(true);
        ScoreComposer.Require(Notes.Count > 0, "Enter at least one note, chord or rest first.");
        var result = new ComposerProposal { Explanation="Add the notes, chords and rests entered in this window." };
        if (working.Settings.Measures != original.Settings.Measures)
            result.Actions.Add(new ComposerAction { Op="settings", Settings=ComposerJson.Clone(working.Settings) });
        foreach (var note in Notes) result.Actions.Add(new ComposerAction { Op="add", Event=ComposerJson.Clone(note) });
        ScoreComposer.Apply(original, result);
        return result;
    }
    public static string PositionEnglish(ComposerDocument score, ComposerContext context) {
        var part = score.Parts.First(p => p.Id == context.PartId);
        string staffName = ComposerInstruments.StaffNames(part)[Math.Min(context.Staff-1,ComposerInstruments.StaffNames(part).Length-1)];
        return part.Name + ", measure " + context.Measure + ", beat " +
            context.Beat.ToString("0.########", CultureInfo.InvariantCulture) + ", " +
            staffName + ", rhythm line " + context.Voice;
    }

    public static string Position(ComposerDocument score, ComposerContext context) {
        var part = score.Parts.First(p => p.Id == context.PartId);
        if (AppLocale.Language == "zh-CN") {
            string staffName = !ComposerInstruments.GrandStaff(part)
                ? "单谱表（第1谱表）"
                : part.Kind == "Harp"
                    ? (context.Staff == 2 ? "竖琴低音谱表（第2谱表）" : "竖琴高音谱表（第1谱表）")
                    : (context.Staff == 2 ? "钢琴低音谱表（第2谱表）" : "钢琴高音谱表（第1谱表）");
            return part.Name + "，第" + context.Measure + "小节，第" +
                context.Beat.ToString("0.########", CultureInfo.InvariantCulture) + "拍，" +
                staffName + "，第" + context.Voice + "节奏线";
        }
        if (AppLocale.Language == "it-IT") {
            string staffName = !ComposerInstruments.GrandStaff(part)
                ? AppLocale.Text("composer.staff.single.choice", "Single staff (staff 1)")
                : part.Kind == "Harp"
                    ? AppLocale.Text(context.Staff == 2 ? "composer.staff.lower.harp" : "composer.staff.upper.harp",
                        context.Staff == 2 ? "Lower harp staff (staff 2)" : "Upper harp staff (staff 1)")
                    : AppLocale.Text(context.Staff == 2 ? "composer.staff.lower.piano" : "composer.staff.upper.piano",
                        context.Staff == 2 ? "Lower piano staff (staff 2)" : "Upper piano staff (staff 1)");
            return String.Format(CultureInfo.InvariantCulture,
                AppLocale.Text("composer.entry.position", "{0}, measure {1}, beat {2}, {3}, rhythm line {4}"),
                part.Name, context.Measure, context.Beat.ToString("0.########", CultureInfo.InvariantCulture), staffName, context.Voice);
        }
        return part.Name + ", measure " + context.Measure + ", beat " + context.Beat.ToString("0.########", CultureInfo.InvariantCulture) +
            ", " + ComposerInstruments.StaffNames(part)[Math.Min(context.Staff-1,ComposerInstruments.StaffNames(part).Length-1)] +
            ", rhythm line " + context.Voice;
    }
}
}
