using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader {
internal static partial class ComposerDialogs {
    public static ComposerProposal Event(IWin32Window owner, ComposerDocument score, ComposerContext cursor, ComposerEvent selected) {
        if (selected != null) return EditEvent(owner, score, cursor, selected);
        var composer = owner as ScoreComposerForm;
        using (var form = new ComposerEntryWindow(score, cursor, composer == null ? null : composer.EntryDraft,
            draft => composer != null && composer.SaveEntryDraft(draft, Form.ActiveForm),
            composer == null ? null : new Func<ComposerProposal,ComposerDocument>(composer.ApplyEnteredNotesDirectly),
            composer == null ? null : new Func<ComposerDocument>(composer.UndoEnteredNote))) {
            var result = form.ShowDialog(owner);
            if (composer != null) composer.KeepEntryDraft(form.Capture());
            if(composer!=null&&form.OpenReaderRequested)composer.ReadScoreFromEntry();
            return result == DialogResult.OK ? form.Proposal : null;
        }
    }
}
internal sealed class ComposerPositionBox : TextBox {
    public void Announce(string message){
        AccessibleName="Next note position. "+message;
        AccessibleRole=AccessibleRole.Alert;
        AccessibilityNotifyClients(AccessibleEvents.NameChange,-1);
        AccessibilityNotifyClients(AccessibleEvents.ValueChange,-1);
        AccessibilityNotifyClients(AccessibleEvents.SystemAlert,-1);
    }
    protected override void OnTextChanged(EventArgs e){AccessibleName="Next note position";AccessibleRole=AccessibleRole.Text;base.OnTextChanged(e);}
}
internal sealed class ComposerEntryWindow : ComposerFields {
    ComposerDocument source;
    ComposerEntrySession session;
    readonly Func<ComposerEntryDraft,bool> save;
    readonly Func<ComposerProposal,ComposerDocument> applyDirect;
    readonly Func<ComposerDocument> undoDirect;
    readonly ComboBox part, beat, staff, rhythm, duration, mode, letter, accidental, dynamic, articulation, vibrato, stroke, percussion, link;
    readonly NumericUpDown measure, actual, normal, octave, guitarString, fret;
    readonly ComposerPositionBox position; readonly TextBox pitches, chord, words, lyric; readonly NumericUpDown lyricVerse; readonly ComboBox lyricSyllabic; readonly CheckBox lyricExtend;
    readonly CheckBox rest, muted, advanced, tuplet, advance, reviewBeforeAdding;
    int pianoStaffMode, lastPianoStaff, pianoInputStaff, pianoStartMeasure, pianoWorkingMeasure;
    decimal pianoStartBeat;
    string pianoStartDuration;
    bool pianoManualPosition;
    bool pianoSelectorPreferred;
    bool pianoMeasurePinned;
    readonly List<string> pianoChordTones=new List<string>();
    readonly Dictionary<string,ComposerContext> pianoCursors=new Dictionary<string,ComposerContext>();
    readonly ListBox entered;
    readonly ComposerAppliedScoreList appliedScore;
    readonly Button addNote;
    readonly List<ComposerEvent> appliedThisWindow=new List<ComposerEvent>();
    readonly Stack<int> appliedGroupSizes=new Stack<int>();
    bool loading,chordReady;
    public ComposerProposal Proposal;
    public bool OpenReaderRequested;

    private static string[] StaffChoices(ComposerPart part)
    {
        if (AppLocale.Language != "it-IT") return ComposerInstruments.StaffNames(part);
        return ComposerInstruments.GrandStaff(part)
            ? new[] { "Pentagramma superiore (pentagramma 1)", "Pentagramma inferiore (pentagramma 2)" }
            : new[] { "Pentagramma unico (pentagramma 1)" };
    }

    internal static string DurationLabel(string value)
    {
        if (AppLocale.Language != "it-IT") return value;
        string prefix = value.StartsWith("double dotted ", StringComparison.Ordinal) ? " con due punti" :
            value.StartsWith("dotted ", StringComparison.Ordinal) ? " con punto" : "";
        string baseName = value.StartsWith("double dotted ", StringComparison.Ordinal) ? value.Substring(14) :
            value.StartsWith("dotted ", StringComparison.Ordinal) ? value.Substring(7) : value;
        string[] english = ScoreComposer.Durations;
        string[] italian = { "semibreve", "minima", "semiminima", "croma", "semicroma", "biscroma", "semibiscroma", "fusa" };
        int index = Array.IndexOf(english, baseName);
        return index < 0 ? value : italian[index] + prefix;
    }

    private string DurationValue()
    {
        string[] values = ComposerDialogs.DurationNames();
        return duration.SelectedIndex >= 0 && duration.SelectedIndex < values.Length
            ? values[duration.SelectedIndex] : duration.Text;
    }

    private void SelectDuration(string value)
    {
        string[] values = ComposerDialogs.DurationNames();
        int index = Array.IndexOf(values, value);
        if (index >= 0) duration.SelectedIndex = index;
    }

    public ComposerEntryWindow(ComposerDocument score, ComposerContext context, ComposerEntryDraft draft, Func<ComposerEntryDraft,bool> saveDraft)
        : this(score,context,draft,saveDraft,null,null) {}
    public ComposerEntryWindow(ComposerDocument score, ComposerContext context, ComposerEntryDraft draft, Func<ComposerEntryDraft,bool> saveDraft,
        Func<ComposerProposal,ComposerDocument> applyNow,Func<ComposerDocument> undoNow)
        : base("Add notes or a rest") {
        source = score; save = saveDraft; applyDirect=applyNow;undoDirect=undoNow;
        var current = draft == null ? new ComposerEvent { PartId=context.PartId, Measure=context.Measure, Beat=context.Beat,
            Staff=context.Staff, Voice=context.Voice, Duration=context.Duration } : draft.Current;
        lastPianoStaff=Math.Max(1,Math.Min(2,current.Staff));
        // Older drafts did not store an automatic-staff mode. Migrate them to
        // pitch-based placement so a typed C3 cannot inherit an upper-staff override.
        pianoStaffMode=draft==null?0:draft.PianoStaffMode>=0?Math.Max(0,Math.Min(2,draft.PianoStaffMode)):0;
        pianoInputStaff=draft!=null&&draft.PianoActiveStaff>=1&&draft.PianoActiveStaff<=2?draft.PianoActiveStaff:lastPianoStaff;
        pianoStartMeasure=draft!=null&&draft.PianoStartMeasure>=1?draft.PianoStartMeasure:current.Measure;
        pianoStartBeat=draft!=null&&draft.PianoStartBeat>=1?draft.PianoStartBeat:current.Beat;
        pianoStartDuration=draft!=null&&!String.IsNullOrWhiteSpace(draft.PianoStartDuration)?draft.PianoStartDuration:current.Duration;
        pianoWorkingMeasure=draft!=null&&draft.PianoWorkingMeasure>=1?draft.PianoWorkingMeasure:current.Measure;
        pianoMeasurePinned=draft!=null&&draft.PianoMeasurePinned;
        pianoSelectorPreferred=draft==null||draft.PianoSelectorPreferred;
        if(draft!=null&&draft.PianoChordTones!=null)pianoChordTones.AddRange(draft.PianoChordTones);
        if(draft!=null&&!String.IsNullOrWhiteSpace(draft.PitchText)&&pianoChordTones.Count==0)pianoSelectorPreferred=false;
        pianoManualPosition=draft!=null&&draft.PianoManualPosition;
        if(draft!=null&&draft.PianoCursors!=null)foreach(var saved in draft.PianoCursors)
            pianoCursors[PianoKey(saved.PartId,saved.Staff,saved.Voice)]=new ComposerContext{PartId=saved.PartId,Staff=saved.Staff,Voice=saved.Voice,Measure=saved.Measure,Beat=saved.Beat,Duration=String.IsNullOrWhiteSpace(saved.Duration)?pianoStartDuration:saved.Duration};
        session = new ComposerEntrySession(score, draft == null ? null : draft.Notes);
        Text = "Enter notes — SpeakTab composer"; AccessibleName="Add notes or a rest";
        Height=800;
        Add("How to enter notes", new TextBox { Multiline=true, ReadOnly=true, TabStop=false, Height=104, ScrollBars=ScrollBars.Vertical,
            Text="Choose the measure, beat, pitch and duration for each note. Piano notes use the upper staff from C4 upward and the lower staff below C4. Each staff keeps its own next position. Type C3 whole for a left-hand whole note, or choose Duration separately; Show additional note options lets you override the staff. Enter adds an ordinary note or complete chord to the score immediately. Ctrl+Alt+G focuses Applied score reading so you can check everything already added without closing entry. Ctrl+Alt+Z removes the last entered note or chord from anywhere in Enter notes. Ctrl+Z also does that from a selector; in a text box Ctrl+Z edits its text. Ctrl+S saves. Escape closes entry and keeps unfinished work. Review before adding is optional. If a tied or grouped entry needs another note, it waits here until the group is complete. Ctrl+Alt+Enter opens the applied score in Reader." });
        string currentPart = score.Parts.Any(p=>p.Id==current.PartId) ? current.PartId : score.Parts[0].Id;
        part=Choice("Part",score.Parts.Select(p=>p.Name).ToArray(),score.Parts.First(p=>p.Id==currentPart).Name);
        measure=Number("Measure where the next note begins",current.Measure,1,500);
        beat=Add("Beat where the next note begins",new ComboBox{DropDownStyle=ComboBoxStyle.DropDown,Text=draft!=null&&!String.IsNullOrEmpty(draft.BeatText)?draft.BeatText:current.Beat.ToString(CultureInfo.InvariantCulture)});
        string[] pianoStaffChoices=AppLocale.Language=="it-IT"
            ? new[]{"Automatico in base all'altezza","Pentagramma superiore (pentagramma 1)","Pentagramma inferiore (pentagramma 2)"}
            : new[]{"Automatic from pitch","Upper piano staff (staff 1)","Lower piano staff (staff 2)"};
        var firstPart=score.Parts.First(p=>p.Id==currentPart);
        var initialStaffChoices=firstPart.Kind=="Piano"?pianoStaffChoices:StaffChoices(firstPart);
        staff=Choice("Staff",initialStaffChoices,firstPart.Kind=="Piano"?pianoStaffChoices[pianoStaffMode]:initialStaffChoices[Math.Max(0,Math.Min(initialStaffChoices.Length-1,current.Staff-1))]);
        duration=Choice("Duration",ComposerDialogs.DurationNames().Select(DurationLabel).ToArray(),DurationLabel(current.Duration));
        advance=Flag("Advance after entering each note or chord",draft==null||draft.Advance);
        reviewBeforeAdding=Flag("Review before adding to score",applyDirect==null||draft!=null&&draft.Notes.Count>0);
        mode=Choice("Choose notes by",new[]{"Pitch letter and octave","Guitar string and fret"},draft!=null&&draft.GuitarFingering?"Guitar string and fret":"Pitch letter and octave");
        position=Add("Next note position",new ComposerPositionBox{ReadOnly=true,Multiline=true,Height=78,ScrollBars=ScrollBars.Vertical,TabStop=false});
        var pitchPanel=new FlowLayoutPanel{AutoSize=true,WrapContents=true};
        letter=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=55,AccessibleName="Pitch letter"};letter.Items.AddRange(new[]{"C","D","E","F","G","A","B"});letter.SelectedItem=draft==null?"C":draft.PitchLetter;
        accidental=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=110,AccessibleName="Pitch accidental"};accidental.Items.AddRange(new[]{"natural","sharp","flat","double sharp","double flat"});accidental.SelectedItem=draft==null?"natural":draft.Accidental;
        octave=new NumericUpDown{Minimum=-1,Maximum=9,Value=draft==null?4:Math.Max(-1,Math.Min(9,draft.Octave)),Width=65,AccessibleName="Pitch octave"};
        var addPitch=new Button{Text="Add this pitch to chord",AccessibleName="Add this pitch to chord",AutoSize=true};
        addPitch.Click+=delegate{if(SelectedPart.Kind=="Piano")AppendPianoPitch();else Append(Pitch());};
        pitchPanel.Controls.Add(letter);pitchPanel.Controls.Add(accidental);pitchPanel.Controls.Add(octave);pitchPanel.Controls.Add(addPitch);Add("Choose a pitch",pitchPanel);
        appliedScore=Add("Applied score reading",new ComposerAppliedScoreList{Height=105});appliedScore.Announce=message=>position.Announce(message);
        percussion=Choice("Percussion sound",ComposerPercussion.Names,draft==null?"Acoustic Snare":draft.PercussionSound);
        var addDrum=AddAction("Add this percussion sound to simultaneous hits",()=>Append(percussion.Text));
        percussion.SelectedIndexChanged+=delegate{if(rest!=null)rest.Checked=false;};
        var guitarPanel=new FlowLayoutPanel{AutoSize=true,WrapContents=true};
        guitarString=new NumericUpDown{Minimum=1,Maximum=6,Value=draft==null?1:Math.Max(1,Math.Min(6,draft.GuitarString)),Width=60,AccessibleName="Chosen guitar string"};
        fret=new NumericUpDown{Minimum=0,Maximum=36,Value=draft==null?0:Math.Max(0,Math.Min(36,draft.GuitarFret)),Width=60,AccessibleName="Chosen guitar fret"};
        var addFret=new Button{Text="Add chosen string and fret",AccessibleName="Add chosen guitar string and fret to notes sounding together",AutoSize=true};addFret.Click+=delegate{Append(Fingering());};
        guitarPanel.Controls.Add(guitarString);guitarPanel.Controls.Add(fret);guitarPanel.Controls.Add(addFret);Add("Choose a guitar string and fret",guitarPanel);
        pitches=TextField("Chord notes — optional; all play together",String.Join("\r\n",current.Pitches.Select(p=>ScoreComposer.NoteName(p)+(p.String>0?" string "+p.String+" fret "+p.Fret:"")+ComposerHarmonics.Suffix(p)+(p.TieNext?" tie":""))),true);
        if(draft!=null)pitches.Text=draft.PitchText??"";
        rest=Flag("This is a rest",current.Rest);
        letter.SelectedIndexChanged+=delegate{rest.Checked=false;SwitchPianoCursorForSelector();};accidental.SelectedIndexChanged+=delegate{rest.Checked=false;SwitchPianoCursorForSelector();};octave.ValueChanged+=delegate{rest.Checked=false;SwitchPianoCursorForSelector();};guitarString.ValueChanged+=delegate{rest.Checked=false;};fret.ValueChanged+=delegate{rest.Checked=false;};
        letter.Enter+=delegate{if(SelectedPart.Kind=="Piano"){pianoSelectorPreferred=true;SwitchPianoCursorForSelector();}};
        octave.Enter+=delegate{if(SelectedPart.Kind=="Piano"){pianoSelectorPreferred=true;SwitchPianoCursorForSelector();}};
        accidental.Enter+=delegate{if(SelectedPart.Kind=="Piano"){pianoSelectorPreferred=true;SwitchPianoCursorForSelector();}};
        pitches.Enter+=delegate{if(SelectedPart.Kind=="Piano"){pianoSelectorPreferred=false;SwitchPianoCursorForPitch();}};
        string pitchedNoteHelp="For one note, choose its letter, accidental and octave, then press Enter. You do not need Add this pitch to chord. For a chord, use Add this pitch to chord for each note that should sound together, then Enter once for the complete chord.";
        string pianoNoteHelp="Choose Pitch letter and Pitch octave, then Duration; Enter adds that note. For a chord, choose each pitch and use Add selected pitch to chord (Ctrl+Alt+A); Enter adds them together. Ctrl+Alt+Z removes the last score entry from either route. Or press Ctrl+E to type C4 quarter or C4+G3 whole in Piano note or chord. F11 reports where you are and what Enter will do. Ctrl+M focuses Measure, Ctrl+Alt+B focuses Beat, Ctrl+Alt+U focuses Duration, Ctrl+Alt+D focuses Dynamic, Ctrl+Alt+W focuses Written direction, and Ctrl+Alt+G focuses music already added.";
        string frettedNoteHelp=pitchedNoteHelp+" For a fretted instrument choose its string-and-fret option in Choose notes by. Ukulele has four strings; its high-G or low-G tuning is set in Part settings.";
        var noteHelp=Add("One note or a chord",new Label{AutoSize=true,MaximumSize=new Size(450,0),Text=pitchedNoteHelp});
        chord=TextField("Chord symbol — optional, such as C or Am",current.ChordSymbol);
        if(draft!=null)chord.Text=draft.ChordText??"";
        Add("What a chord symbol does",new Label{AutoSize=true,MaximumSize=new Size(450,0),Text="The symbol writes a chord name above this position. Choose the played notes or strings separately if you want to hear the chord."});
        lyric=TextField("Lyric word or syllable — optional",draft==null?"":draft.LyricText);
        lyricVerse=Number("Lyric verse — normally 1",draft==null?1:draft.LyricVerse,1,20);
        lyricSyllabic=Choice("Word or syllable type",new[]{"single — complete word","begin — first syllable","middle — interior syllable","end — last syllable"},"single — complete word");
        if(draft!=null)lyricSyllabic.SelectedIndex=Array.IndexOf(new[]{"single","begin","middle","end"},draft.LyricSyllabic);
        lyricExtend=Flag("This lyric continues over following notes",draft!=null&&draft.LyricExtend);
        Add("How lyrics attach",new Label{AutoSize=true,MaximumSize=new Size(450,0),Text="Type the word sung on this note, then Enter records the note and its lyric together. Leave blank for an instrumental note or a later note carrying the same held syllable. A chord receives one lyric, not a copy on each pitch. Normally keep verse 1 and complete word. For an optional two-note example, Hel is first syllable and lo is last syllable. Lyrics are written into MusicXML; playback is wordless. After applying music, Ctrl+L edits any verse on a selected note."});
        entered=Add("Notes entered in this window",new ListBox{Height=95,HorizontalScrollbar=true});
        bool optionalDraft=draft!=null&&(draft.Advanced||draft.Notes.Count>0||firstPart.Kind!="Piano"&&!String.IsNullOrWhiteSpace(draft.PitchText)||!String.IsNullOrWhiteSpace(draft.ChordText)||firstPart.Kind!="Voice"&&!String.IsNullOrWhiteSpace(draft.LyricText)||draft.LyricVerse!=1||draft.LyricSyllabic!="single"||draft.LyricExtend||!String.IsNullOrWhiteSpace(draft.WordsText));
        advanced=Flag("Show additional note options",optionalDraft||firstPart.Kind=="Piano"&&pianoStaffMode>0||current.Voice!=1||current.TupletActual!=1||current.TupletNormal!=1||!String.IsNullOrWhiteSpace(current.ChordSymbol)||current.Lyrics.Count>0||!String.IsNullOrWhiteSpace(current.Dynamic)||!String.IsNullOrWhiteSpace(current.Articulation)||!String.IsNullOrWhiteSpace(current.Gesture)||!String.IsNullOrWhiteSpace(current.Legato)||!String.IsNullOrWhiteSpace(current.Stroke)||current.Muted||!String.IsNullOrWhiteSpace(current.Words));
        rhythm=Choice("Rhythm line — normally 1",Enumerable.Range(1,8).Select(n=>n==1?"1 — normal entry":n+" — another rhythm on this staff").ToArray(),current.Voice==1?"1 — normal entry":current.Voice+" — another rhythm on this staff");
        var rhythmHelp=Add("When another rhythm line is needed",new Label{AutoSize=true,MaximumSize=new Size(450,0),Text="Leave 1 for an ordinary melody or chord, including 1 on each piano staff. Another line is only needed when notes on the SAME staff overlap with different lengths. Optional example: hold a whole-note C on line 1 while four quarter notes move above it on line 2. It is not a different instrument or speaking voice."});
        tuplet=Flag("Use a tuplet, such as a triplet",current.TupletActual!=current.TupletNormal);
        actual=Number("Tuplet actual notes",current.TupletActual,1,9);normal=Number("Tuplet normal notes",current.TupletNormal,1,8);
        vibrato=Choice("Vibrato",new[]{"","slight vibrato","wide vibrato"},(current.Gesture??"").EndsWith("vibrato")?(current.Gesture=="vibrato"?"slight vibrato":current.Gesture):"");
        dynamic=Choice("Dynamic",new[]{""}.Concat(MusicalMarks.Codes).ToArray(),current.Dynamic);
        link=Choice("Connection from preceding guitar note",new[]{"","hammer-on","pull-off","slide"},current.Legato);articulation=Choice("Articulation",new[]{"","staccato","tenuto","accent","strong-accent","staccatissimo"},current.Articulation);
        stroke=Choice("Guitar stroke",new[]{"","down","up"},current.Stroke);muted=Flag("Guitar palm mute",current.Muted);words=TextField("Written direction or note",current.Words,true);
        if(draft!=null)words.Text=draft.WordsText??"";
        Action advancedChanged=()=>{
            foreach(Control c in new Control[]{rhythm,rhythmHelp,tuplet,dynamic,vibrato,link,articulation,stroke,muted,words,chord,lyricVerse,lyricSyllabic,lyricExtend,advance})ShowField(c,advanced.Checked);
            ShowField(pitches,SelectedPart.Kind=="Piano"||advanced.Checked||!String.IsNullOrWhiteSpace(pitches.Text));
            ShowField(lyric,advanced.Checked||SelectedPart.Kind=="Voice"||!String.IsNullOrWhiteSpace(lyric.Text));
            ShowField(reviewBeforeAdding,advanced.Checked||reviewBeforeAdding.Checked);
            ShowField(staff,SelectedPart.Kind=="Piano"?advanced.Checked:ComposerInstruments.GrandStaff(SelectedPart));
            ShowField(entered,advanced.Checked||entered.Items.Count>0);
            ShowReviewAction(reviewBeforeAdding.Checked);
            ShowField(actual,advanced.Checked&&tuplet.Checked);ShowField(normal,advanced.Checked&&tuplet.Checked);
            accidental.Visible=SelectedPart.Kind!="Piano"||advanced.Checked;
        };
        tuplet.CheckedChanged+=delegate{if(tuplet.Checked&&actual.Value==1&&normal.Value==1){actual.Value=3;normal.Value=2;}advancedChanged();};
        advanced.CheckedChanged+=delegate{advancedChanged();};pitches.TextChanged+=delegate{if(SelectedPart.Kind=="Piano"&&!String.IsNullOrWhiteSpace(pitches.Text)){rest.Checked=false;if(!pianoSelectorPreferred)SwitchPianoCursorForPitch();}advancedChanged();RefreshPosition("");};advancedChanged();
        Action partChanged=()=>{
            int previous=staff.SelectedIndex;bool piano=SelectedPart.Kind=="Piano";
            loading=true;staff.Items.Clear();staff.Items.AddRange(piano?pianoStaffChoices:StaffChoices(SelectedPart));staff.SelectedIndex=piano?pianoStaffMode:ComposerInstruments.GrandStaff(SelectedPart)?Math.Max(0,Math.Min(1,previous)):0;loading=false;
            bool guitar=ComposerInstruments.Fretted(SelectedPart);guitarString.Maximum=ComposerInstruments.StringCount(SelectedPart);string label=SelectedPart.Kind.ToLowerInvariant();guitarString.AccessibleName="Chosen "+label+" string";fret.AccessibleName="Chosen "+label+" fret";addFret.AccessibleName="Add chosen "+label+" string and fret to notes sounding together";RenameField(guitarPanel,"Choose a "+label+" string and fret");if(mode.Items.Count>1)mode.Items[1]=SelectedPart.Kind+" string and fret";guitarPanel.Enabled=guitar;ShowField(guitarPanel,guitar);bool drums=SelectedPart.Kind=="Percussion";mode.Items[0]=drums?"Percussion sound":"Pitch letter and octave";ShowField(mode,guitar);ShowField(pitchPanel,!drums);ShowField(percussion,drums);addDrum.Visible=drums;addPitch.Text=addPitch.AccessibleName=piano?"Add selected pitch to chord":"Add this pitch to chord";pitches.AcceptsReturn=!piano;pitches.Height=piano?30:95;RenameField(pitches,piano?"Piano note or chord":"Chord notes — optional; all play together");noteHelp.Text=drums?"Choose a named Percussion sound and a Duration, then Enter records one hit. To play several sounds together, use Add this percussion sound to simultaneous hits for each sound, then Enter once. The Chord notes box lists their sound names. These are unpitched sounds, so no pitch letter or octave is required.":piano?pianoNoteHelp:guitar?frettedNoteHelp:pitchedNoteHelp;
            advancedChanged();if(piano&&!pianoManualPosition)SetPianoPosition(WorkingPianoCursor(pianoInputStaff));RefreshPosition("");
        };
        part.SelectedIndexChanged+=delegate{partChanged();};partChanged();
        Action beatsChanged=()=>{RefreshBeatChoices();RefreshPosition("");};
        measure.ValueChanged+=delegate{if(!loading){if(SelectedPart.Kind=="Piano"){pianoManualPosition=true;pianoWorkingMeasure=(int)measure.Value;pianoMeasurePinned=true;}beatsChanged();}};beat.TextChanged+=delegate{if(!loading){if(SelectedPart.Kind=="Piano")pianoManualPosition=true;RefreshPosition("");}};staff.SelectedIndexChanged+=delegate{if(!loading){if(SelectedPart.Kind=="Piano"){pianoStaffMode=staff.SelectedIndex;if(pianoSelectorPreferred)SwitchPianoCursorForSelector();else SwitchPianoCursorForPitch();}RefreshPosition("");}};duration.SelectedIndexChanged+=delegate{if(!loading){if(SelectedPart.Kind=="Piano")PianoCursor(pianoInputStaff).Duration=DurationValue();RefreshPosition("");}};rhythm.SelectedIndexChanged+=delegate{if(!loading){if(SelectedPart.Kind=="Piano"&&!pianoManualPosition)SetPianoPosition(WorkingPianoCursor(pianoInputStaff));RefreshPosition("");}};loading=true;beatsChanged();loading=false;
        Accept=delegate{
            if(!reviewBeforeAdding.Checked&&session.Notes.Count==0){position.Text="No notes are waiting for preview. Your entered notes are already on the score. Use Read and play applied score in SpeakTab, or check Review before adding to score before entering the next note.";position.Focus();return false;}
            if(session.Notes.Count==0||!String.IsNullOrWhiteSpace(pitches.Text))AddCurrent(false,true);
            Proposal=session.Proposal();return true;
        };
        addNote=AddAction(reviewBeforeAdding.Checked?"Add note and continue (Enter)":"Add note to score (Enter)",()=>AddCurrent(true,false),true);
        reviewBeforeAdding.CheckedChanged+=delegate{
            if(!reviewBeforeAdding.Checked&&session.Notes.Count>0){reviewBeforeAdding.Checked=true;position.Text="Notes are waiting for review. Preview and apply them, or remove the waiting notes before switching to direct entry.";position.Focus();return;}
            addNote.Text=addNote.AccessibleName=reviewBeforeAdding.Checked?"Add note and continue (Enter)":"Add note to score (Enter)";advancedChanged();
        };
        reviewBeforeAdding.Enabled=applyDirect!=null;
        AddAction("Remove last entered note or chord (Ctrl+Alt+Z)",RemoveLast);
        var readApplied=AddAction("Read and play applied score in SpeakTab",ReadAppliedScore);
        readApplied.AccessibleDescription="Ctrl+Alt+Enter opens the applied score for normal reading and playback.";
        AddAction("Save project including unfinished entry (Ctrl+S)",SaveDraft);
        RenameCancel("Close entry — keep unfinished notes (Escape)");
        Shown+=delegate{RefreshList();chordReady=!String.IsNullOrWhiteSpace(pitches.Text);RefreshPosition("Choose the first note, or continue your saved entry.");if(SelectedPart.Kind=="Piano"){if(pianoSelectorPreferred)letter.Focus();else pitches.Focus();}else{position.Focus();position.Select(0,0);}};
    }
    ComposerPart SelectedPart {get{return source.Parts[part.SelectedIndex];}}
    string Pitch(){string[] signs={"","#","b","##","bb"};return letter.Text+signs[accidental.SelectedIndex]+octave.Value.ToString(CultureInfo.InvariantCulture);}
    string Fingering(){return "string "+guitarString.Value+" fret "+fret.Value;}
    static string PianoKey(string partId,int staff,int voice){return partId+"|"+staff+"|"+voice;}
    ComposerContext PianoCursor(int staff){
        int voice=rhythm.SelectedIndex+1;string key=PianoKey(SelectedPart.Id,staff,voice);ComposerContext next;
        if(!pianoCursors.TryGetValue(key,out next)){
            next=new ComposerContext{PartId=SelectedPart.Id,Staff=staff,Voice=voice,Measure=pianoStartMeasure,Beat=pianoStartBeat,Duration=pianoStartDuration};
            pianoCursors[key]=next;
        }
        return next;
    }
    ComposerContext WorkingPianoCursor(int staff){
        var next=PianoCursor(staff);
        if(pianoMeasurePinned&&next.Measure!=pianoWorkingMeasure)
            return new ComposerContext{PartId=next.PartId,Staff=next.Staff,Voice=next.Voice,Measure=pianoWorkingMeasure,Beat=1,Duration=next.Duration};
        return next.Measure<pianoWorkingMeasure?
            new ComposerContext{PartId=next.PartId,Staff=next.Staff,Voice=next.Voice,Measure=pianoWorkingMeasure,Beat=1,Duration=next.Duration}:next;
    }
    void RefreshBeatChoices(){
        string value=beat.Text;
        beat.Items.Clear();
        beat.Items.AddRange(Enumerable.Range(1,ScoreComposer.BarAt(source,(int)measure.Value).Numerator).Select(n=>n.ToString(CultureInfo.InvariantCulture)).ToArray());
        beat.Text=value;
    }
    void SetPianoPosition(ComposerContext next){
        bool wasLoading=loading;loading=true;
        measure.Value=Math.Max(measure.Minimum,Math.Min(measure.Maximum,next.Measure));
        beat.Text=next.Beat.ToString("0.########",CultureInfo.InvariantCulture);
        SelectDuration(next.Duration);
        RefreshBeatChoices();
        loading=wasLoading;
    }
    void SwitchPianoCursorForPitch(){
        if(loading||SelectedPart.Kind!="Piano")return;
        int target=staff.SelectedIndex>0?staff.SelectedIndex:0;
        if(target==0){
            var match=Regex.Match(pitches.Text,@"(?<![A-Za-z0-9])[A-Ga-g](?:##|bb|#|b|x|♯|♭)?-?\d(?!\d)");
            if(!match.Success)return;
            string name=Char.ToUpperInvariant(match.Value[0])+match.Value.Substring(1);
            target=ScoreComposer.Pitch(name)>=60?1:2;
        }
        if(target!=pianoInputStaff){
            pianoInputStaff=target;
            if(!pianoManualPosition)SetPianoPosition(WorkingPianoCursor(target));
        }
        RefreshPosition("");
    }
    void SwitchPianoCursorForSelector(){
        if(loading||SelectedPart.Kind!="Piano"||!pianoSelectorPreferred)return;
        int target=staff.SelectedIndex>0?staff.SelectedIndex:ScoreComposer.Pitch(Pitch())>=60?1:2;
        bool switched=target!=pianoInputStaff;
        if(switched){
            pianoInputStaff=target;
            if(!pianoManualPosition&&pianoChordTones.Count==0)SetPianoPosition(WorkingPianoCursor(target));
        }
        RefreshPosition("");
        if(switched)position.Announce((target==2?"Lower":"Upper")+" hand ready: measure "+measure.Value+", beat "+beat.Text+".");
    }
    static bool PianoDurationSuffix(string text,out string notes,out string length){
        notes=(text??"").Trim();length="";
        string withoutNote=notes.EndsWith(" note",StringComparison.OrdinalIgnoreCase)?notes.Substring(0,notes.Length-5).TrimEnd():notes;
        foreach(string candidate in ComposerDialogs.DurationNames().OrderByDescending(value=>value.Length)){
            string suffix=" "+candidate;
            if(withoutNote.Length>suffix.Length&&withoutNote.EndsWith(suffix,StringComparison.OrdinalIgnoreCase)){
                notes=withoutNote.Substring(0,withoutNote.Length-suffix.Length).TrimEnd();length=candidate;return true;
            }
        }
        return false;
    }
    void AppendPianoPitch(){
        pianoChordTones.Add(Pitch());pianoSelectorPreferred=true;
        pitches.Text=String.Join("+",pianoChordTones);
        rest.Checked=false;chordReady=true;
        position.Text="Chord selected: "+String.Join(" plus ",pianoChordTones)+". Choose the next pitch and use Add selected pitch to chord, or press Enter once after every tone is selected. The position has not moved.";
        letter.Focus();
    }
    void Append(string text){pitches.Text=(String.IsNullOrWhiteSpace(pitches.Text)?"":pitches.Text.TrimEnd()+"\r\n")+text;rest.Checked=false;chordReady=true;position.Text="Chord notes: "+String.Join(" plus ",pitches.Lines)+". At "+ComposerEntrySession.Position(source,Context())+". Choose another pitch and use Add this pitch to chord, or press Enter once to add the complete chord.";if(SelectedPart.Kind=="Percussion")percussion.Focus();else if(mode.SelectedIndex==1)guitarString.Focus();else letter.Focus();}
    static string PianoPitchLines(string text){return Regex.Replace(text.Trim().Replace("+"," "),@"\s+(?=[A-Ga-g](?:##|bb|#|b|x|♯|♭)?-?\d(?:\s|[,;\r\n]|$))","\r\n");}
    int StaffFor(IList<ComposerPitch> notePitches,bool isRest,bool validate){
        if(SelectedPart.Kind!="Piano")return staff.SelectedIndex+1;
        if(staff.SelectedIndex>0)return staff.SelectedIndex;
        if(isRest||notePitches.Count==0)return pianoInputStaff;
        bool upper=notePitches.Any(p=>ScoreComposer.Pitch(p.Name)>=60);
        bool lower=notePitches.Any(p=>ScoreComposer.Pitch(p.Name)<60);
        return upper?1:2;
    }
    ComposerEvent Current(bool validate=true){
        decimal at;bool validBeat=Decimal.TryParse(beat.Text,NumberStyles.Number,CultureInfo.InvariantCulture,out at);if(validate)ScoreComposer.Require(validBeat,"Choose or type the beat where this note begins.");if(!validBeat)at=1;
        string pianoNotes=SelectedPart.Kind=="Piano"&&pianoSelectorPreferred?(pianoChordTones.Count>0?String.Join(" ",pianoChordTones):Pitch()):pitches.Text,pianoLength="";
        if(SelectedPart.Kind=="Piano")PianoDurationSuffix(pianoNotes,out pianoNotes,out pianoLength);
        if(validate&&!rest.Checked&&SelectedPart.Kind=="Piano")ScoreComposer.Require(!String.IsNullOrWhiteSpace(pianoNotes),"Choose Pitch letter and Pitch octave, or type a piano note such as C4 quarter.");
        string pitchInput=SelectedPart.Kind=="Piano"?PianoPitchLines(pianoNotes):String.IsNullOrWhiteSpace(pitches.Text)?(SelectedPart.Kind=="Percussion"?percussion.Text:mode.SelectedIndex==1?Fingering():Pitch()):pitches.Text;
        var notePitches=rest.Checked||!validate?new List<ComposerPitch>():ComposerDialogs.ParsePitches(pitchInput,SelectedPart);
        return new ComposerEvent{PartId=SelectedPart.Id,Measure=(int)measure.Value,Beat=at,Staff=StaffFor(notePitches,rest.Checked,validate),Voice=rhythm.SelectedIndex+1,
            Duration=pianoLength.Length>0?pianoLength:DurationValue(),TupletActual=tuplet.Checked?(int)actual.Value:1,TupletNormal=tuplet.Checked?(int)normal.Value:1,Rest=rest.Checked,
            Pitches=notePitches,
            Lyrics=String.IsNullOrWhiteSpace(lyric.Text)?new List<ComposerLyric>():new List<ComposerLyric>{new ComposerLyric{Verse=(int)lyricVerse.Value,Text=lyric.Text,Syllabic=new[]{"single","begin","middle","end"}[Math.Max(0,lyricSyllabic.SelectedIndex)],Extend=lyricExtend.Checked}},ChordSymbol=chord.Text.Trim(),Gesture=vibrato.Text,Dynamic=dynamic.Text,Articulation=articulation.Text,Legato=rest.Checked?"":link.Text,Stroke=rest.Checked?"":stroke.Text,Muted=!rest.Checked&&muted.Checked,Words=words.Text};
    }
    List<ComposerEvent> EventsForCurrent(ComposerEvent note){
        if(SelectedPart.Kind!="Piano"||staff.SelectedIndex>0||note.Rest||note.Pitches.Count<2)return new List<ComposerEvent>{note};
        var upper=note.Pitches.Where(pitch=>ScoreComposer.Pitch(pitch.Name)>=60).ToList();
        var lower=note.Pitches.Where(pitch=>ScoreComposer.Pitch(pitch.Name)<60).ToList();
        if(upper.Count==0||lower.Count==0)return new List<ComposerEvent>{note};
        var high=ComposerJson.Clone(note);high.Staff=1;high.Pitches=upper;
        var low=ComposerJson.Clone(note);low.Staff=2;low.Pitches=lower;
        low.ChordSymbol="";low.Lyrics.Clear();low.Words="";low.Dynamic="";
        return new List<ComposerEvent>{high,low};
    }
    ComposerContext Context(){decimal at;Decimal.TryParse(beat.Text,NumberStyles.Number,CultureInfo.InvariantCulture,out at);return new ComposerContext{PartId=SelectedPart.Id,Measure=(int)measure.Value,Beat=at,Staff=SelectedPart.Kind=="Piano"?pianoInputStaff:StaffFor(new List<ComposerPitch>(),true,false),Voice=rhythm.SelectedIndex+1,Duration=DurationValue()};}
    static bool NeedsOtherNotes(IEnumerable<ComposerEvent> notes){return notes.Any(n=>n.TupletActual!=n.TupletNormal||n.Pitches.Any(p=>p.TieNext)||n.Lyrics.Any(l=>l.Syllabic=="begin"||l.Syllabic=="middle"));}
    void AddCurrent(bool alert,bool forceReview=false){
        if(SelectedPart.Kind=="Piano"){
            if(pianoSelectorPreferred)SwitchPianoCursorForSelector();else SwitchPianoCursorForPitch();
        }
        bool selectorEntry=SelectedPart.Kind=="Piano"&&pianoSelectorPreferred;
        string typedNotes,typedLength;bool oneEventDuration=SelectedPart.Kind=="Piano"&&!selectorEntry&&PianoDurationSuffix(pitches.Text,out typedNotes,out typedLength);
        var note=Current();var events=EventsForCurrent(note);
        int before=session.Notes.Count;var nextByStaff=new Dictionary<int,ComposerContext>();
        try{foreach(var current in events)nextByStaff[current.Staff]=session.Add(current);}
        catch{session.Notes.RemoveRange(before,session.Notes.Count-before);throw;}
        ComposerContext next=nextByStaff.ContainsKey(pianoInputStaff)?nextByStaff[pianoInputStaff]:nextByStaff[events[0].Staff];bool applied=false;string waiting="";
        if(!forceReview&&!reviewBeforeAdding.Checked&&applyDirect!=null){
            ComposerProposal ready=null;
            try{ready=session.Proposal();}
            catch(Exception error){if(NeedsOtherNotes(session.Notes))waiting="This linked note is waiting for its group: "+error.GetBaseException().Message+" Continue entering, or save the unfinished entry with Ctrl+S.";else{session.Notes.RemoveRange(before,session.Notes.Count-before);throw;}}
            if(ready!=null){
                try{
                    var added=session.Notes.Select(ComposerJson.Clone).ToList();
                    var updated=applyDirect(ready);
                    source=updated;appliedThisWindow.AddRange(added);appliedGroupSizes.Push(added.Count);
                    session=new ComposerEntrySession(source);applied=true;
                }catch{session.Notes.RemoveRange(before,session.Notes.Count-before);throw;}
            }
        }
        int previousStaff=lastPianoStaff;lastPianoStaff=note.Staff;
        if(!advance.Checked)foreach(var current in events)nextByStaff[current.Staff]=new ComposerContext{PartId=current.PartId,Measure=current.Measure,Beat=current.Beat,Staff=current.Staff,Voice=current.Voice,Duration=current.Duration};
        if(oneEventDuration)foreach(var cursor in nextByStaff.Values)cursor.Duration=DurationValue();
        next=nextByStaff.ContainsKey(pianoInputStaff)?nextByStaff[pianoInputStaff]:nextByStaff[events[0].Staff];loading=true;
        if(SelectedPart.Kind=="Piano"){
            foreach(var current in events)pianoCursors[PianoKey(current.PartId,current.Staff,current.Voice)]=nextByStaff[current.Staff];
            if(pianoMeasurePinned&&note.Measure!=pianoWorkingMeasure)pianoMeasurePinned=false;
            pianoWorkingMeasure=note.Measure;
            pianoInputStaff=next.Staff;
            pianoManualPosition=false;
        }
        measure.Value=Math.Min(500,next.Measure);beat.Text=next.Measure>500?"end of score":next.Beat.ToString("0.########",CultureInfo.InvariantCulture);RefreshBeatChoices();
        pitches.Clear();pianoChordTones.Clear();chordReady=false;chord.Clear();words.Clear();lyric.Clear();lyricExtend.Checked=false;dynamic.SelectedIndex=0;articulation.SelectedIndex=0;loading=false;RefreshList();
        RefreshPosition(applied?"Added to score. ":waiting.Length>0?waiting+" Not yet in the score. ":"Waiting for review; not yet in the score. ");
        string announcement="";
        if(alert){
            string played=String.Join(" plus ",note.Pitches.Select(p=>p.Name));
            string kind=note.Pitches.Count>1?"chord":"note";
            string where=SelectedPart.Kind=="Piano"&&note.Staff!=previousStaff?" on "+(note.Staff==2?"lower":"upper")+" staff":"";
            string result=applied?"Added ":waiting.Length>0?"Waiting for the linked group; not yet in the score: ":"Waiting for review; not yet in the score: ";
            string nextPlace=next.Measure>500?"end of score":"measure "+measure.Value+", beat "+beat.Text;
            announcement=result+(note.Rest?note.Duration+" rest":played+" "+note.Duration+" "+kind)+where+". Next: "+nextPlace+"."
                +(applied?"":waiting.Length>0?" Enter the remaining notes in this group; it will be added when complete.":" Activate Preview change, then Ctrl+Shift+Enter in Composer to apply.");
        }
        if(alert){if(SelectedPart.Kind=="Piano"){if(selectorEntry)letter.Focus();else pitches.Focus();}else{position.Focus();position.Select(0,0);}}
        if(alert)position.Announce(announcement);
    }
    void RefreshPosition(string prefix){
        if(position==null||part.SelectedIndex<0||rhythm==null)return;
        string notes="",typedLength="";bool hasTypedLength=SelectedPart.Kind=="Piano"&&!pianoSelectorPreferred&&PianoDurationSuffix(pitches.Text,out notes,out typedLength);
        string selectedLength=hasTypedLength?typedLength:DurationValue();
        string picked;
        if(rest.Checked)picked="a rest";
        else if(SelectedPart.Kind=="Piano"&&!pianoSelectorPreferred)picked=String.IsNullOrWhiteSpace(notes)?"no typed note yet":notes.Replace("+"," plus ").Trim();
        else if(SelectedPart.Kind=="Piano"&&pianoChordTones.Count>0)picked=String.Join(" plus ",pianoChordTones);
        else if(SelectedPart.Kind=="Percussion")picked=percussion.Text;
        else if(ComposerInstruments.Fretted(SelectedPart)&&mode.SelectedIndex==1)picked="string "+guitarString.Value+" fret "+fret.Value;
        else if(!String.IsNullOrWhiteSpace(pitches.Text))picked=pitches.Text.Trim().Replace("\r\n"," plus ");
        else picked=Pitch();
        bool chord=SelectedPart.Kind=="Piano"?(pianoSelectorPreferred?pianoChordTones.Count>1:Regex.Matches(notes,@"(?<![A-Za-z0-9])[A-Ga-g](?:##|bb|#|b|x|♯|♭)?-?\d(?!\d)").Count>1):!String.IsNullOrWhiteSpace(pitches.Text)&&pitches.Lines.Length>1;
        bool bothStaves=false;
        if(SelectedPart.Kind=="Piano"&&chord&&staff.SelectedIndex==0){
            var names=pianoSelectorPreferred?pianoChordTones:Regex.Matches(notes,@"(?<![A-Za-z0-9])[A-Ga-g](?:##|bb|#|b|x|♯|♭)?-?\d(?!\d)").Cast<Match>().Select(match=>match.Value).ToList();
            try{bothStaves=names.Any(name=>ScoreComposer.Pitch(name)>=60)&&names.Any(name=>ScoreComposer.Pitch(name)<60);}catch(Exception){}
        }
        string where=SelectedPart.Kind=="Piano"?(bothStaves?"both Piano staves":(pianoInputStaff==2?"lower":"upper")+" Piano staff"+(staff.SelectedIndex>0?" override":"")):staff.Items.Count>1?"staff "+(staff.SelectedIndex+1):SelectedPart.Name;
        string chosen=selectedLength+(rest.Checked?" rest":chord?" chord":" note");
        string action=SelectedPart.Kind=="Piano"&&!pianoSelectorPreferred&&String.IsNullOrWhiteSpace(notes)?"Type a note before pressing Enter.":reviewBeforeAdding.Checked?"Enter holds "+picked+" as "+chosen+" for review; it is not yet in the score. Activate Preview change, then Ctrl+Shift+Enter in Composer to apply.":"Enter adds "+picked+" as "+chosen+".";
        string movement=advance.Checked?"Advance is on; the next position follows the written value.":"Advance is off; the next entry stays at this position.";
        position.Text=prefix+"You are at measure "+measure.Value+", beat "+beat.Text+", "+where+". "+action+" "+movement+" F11 repeats this report. Ctrl+M Measure; Ctrl+Alt+B Beat; Ctrl+Alt+U Duration.";
        position.AccessibleDescription=position.Text+" Press Enter to return to the note selector.";
        letter.AccessibleDescription=position.Text;
        octave.AccessibleDescription=position.Text;
        pitches.AccessibleDescription=position.Text;
    }
    void RefreshList(){appliedScore.LoadScore(source);entered.Items.Clear();foreach(var note in appliedThisWindow)entered.Items.Add("In score: "+ScoreComposer.Describe(source,note));ComposerDocument working;try{working=session.Working(false);}catch{working=source;}foreach(var note in session.Notes)entered.Items.Add("Waiting: "+ScoreComposer.Describe(working,note));ShowField(entered,advanced.Checked||entered.Items.Count>0);}
    void RemoveLast(){
        List<ComposerEvent> removed;
        if(session.Notes.Count>0){removed=new List<ComposerEvent>{session.Notes.Last()};session.Notes.RemoveAt(session.Notes.Count-1);}
        else{
            ScoreComposer.Require(appliedGroupSizes.Count>0&&undoDirect!=null,"There are no entered notes to remove.");
            int count=appliedGroupSizes.Peek();removed=appliedThisWindow.GetRange(appliedThisWindow.Count-count,count);
            source=undoDirect();appliedGroupSizes.Pop();appliedThisWindow.RemoveRange(appliedThisWindow.Count-count,count);session=new ComposerEntrySession(source);
        }
        var last=removed.OrderBy(note=>note.Measure).ThenBy(note=>note.Beat).First();
        foreach(var lane in removed.GroupBy(note=>PianoKey(note.PartId,note.Staff,note.Voice))){
            var first=lane.OrderBy(note=>note.Measure).ThenBy(note=>note.Beat).First();
            if(source.Parts.Any(selected=>selected.Id==first.PartId&&selected.Kind=="Piano"))
                pianoCursors[lane.Key]=new ComposerContext{PartId=first.PartId,Staff=first.Staff,Voice=first.Voice,Measure=first.Measure,Beat=first.Beat,Duration=first.Duration};
        }
        lastPianoStaff=last.Staff;loading=true;part.SelectedIndex=source.Parts.FindIndex(p=>p.Id==last.PartId);measure.Value=last.Measure;beat.Text=last.Beat.ToString(CultureInfo.InvariantCulture);RefreshBeatChoices();staff.SelectedIndex=SelectedPart.Kind=="Piano"?pianoStaffMode:last.Staff-1;rhythm.SelectedIndex=last.Voice-1;SelectDuration(last.Duration);loading=false;if(SelectedPart.Kind=="Piano"){pianoInputStaff=last.Staff;pianoWorkingMeasure=last.Measure;pianoManualPosition=false;}RefreshList();RefreshPosition("Last entered note or group removed. ");if(SelectedPart.Kind=="Piano"){if(pianoSelectorPreferred)letter.Focus();else pitches.Focus();}else position.Focus();
    }
    public ComposerEntryDraft Capture(){
        ComposerEvent current=Current(false);
        return new ComposerEntryDraft{Notes=session.Notes.Select(ComposerJson.Clone).ToList(),Current=current,PitchLetter=letter.Text,Accidental=accidental.Text,Octave=(int)octave.Value,GuitarString=(int)guitarString.Value,GuitarFret=(int)fret.Value,GuitarFingering=mode.SelectedIndex==1,Advanced=advanced.Checked,PitchText=pitches.Text,ChordText=chord.Text,WordsText=words.Text,PercussionSound=percussion.Text,LyricText=lyric.Text,LyricVerse=(int)lyricVerse.Value,LyricSyllabic=new[]{"single","begin","middle","end"}[Math.Max(0,lyricSyllabic.SelectedIndex)],LyricExtend=lyricExtend.Checked,BeatText=beat.Text,Advance=advance.Checked,PianoStaffMode=pianoStaffMode,PianoCursors=pianoCursors.Values.Where(next=>next.Measure!=pianoStartMeasure||next.Beat!=pianoStartBeat||next.Duration!=pianoStartDuration).Select(next=>new ComposerEntryCursor{PartId=next.PartId,Staff=next.Staff,Voice=next.Voice,Measure=next.Measure,Beat=next.Beat,Duration=next.Duration}).ToList(),PianoActiveStaff=pianoInputStaff,PianoStartMeasure=pianoStartMeasure,PianoStartBeat=pianoStartBeat,PianoStartDuration=pianoStartDuration,PianoWorkingMeasure=pianoWorkingMeasure,PianoMeasurePinned=pianoMeasurePinned,PianoSelectorPreferred=pianoSelectorPreferred,PianoChordTones=pianoChordTones.ToList(),PianoManualPosition=pianoManualPosition};
    }
    void SaveDraft(){bool saved=save(Capture());RefreshPosition(saved?"Project and unfinished entry saved. ":"Save cancelled; unfinished entry remains open. ");if(SelectedPart.Kind=="Piano"){if(pianoSelectorPreferred)letter.Focus();else pitches.Focus();}else position.Focus();}
    void ReadAppliedScore(){
        if(session.Notes.Count>0&&MessageBox.Show(this,session.Notes.Count+" notes are still waiting and will not appear in the Reader. Read only the already-added score?","Read applied score",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        OpenReaderRequested=true;DialogResult=DialogResult.Cancel;Close();
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys key){
        if(key==Keys.F11){if(appliedScore.Focused){position.Announce("Applied score reading. Left and Right Arrow move between written positions; Up and Down Arrow choose simultaneous notes or staves; Ctrl+Page Up and Ctrl+Page Down move by measure. Ctrl+E returns to note selection. Enter here does not add a note.");return true;}RefreshPosition("");position.Announce(position.Text);return true;}
        if(key==(Keys.Control|Keys.S)){try{SaveDraft();}catch(Exception e){MessageBox.Show(this,e.GetBaseException().Message,"Save project",MessageBoxButtons.OK,MessageBoxIcon.Information);}return true;}
        if(key==(Keys.Control|Keys.Alt|Keys.Z)||key==(Keys.Control|Keys.Z)&&!new Control[]{beat,measure,pitches,chord,words,lyric,position}.Any(control=>control.ContainsFocus)){
            try{RemoveLast();}catch(Exception e){MessageBox.Show(this,e.GetBaseException().Message,"Remove last entered note",MessageBoxButtons.OK,MessageBoxIcon.Information);}return true;
        }
        if(key==(Keys.Control|Keys.Alt|Keys.Enter)){ReadAppliedScore();return true;}
        if(key==(Keys.Control|Keys.Alt|Keys.G)){appliedScore.Focus();position.Announce("Applied score reading focused. Left and Right Arrow move between written positions; Ctrl+Page Up and Ctrl+Page Down move by measure. Ctrl+E returns to note selection.");return true;}
        if(key==(Keys.Control|Keys.M)){measure.Focus();measure.Select(0,measure.Text.Length);return true;}
        if(key==(Keys.Control|Keys.Alt|Keys.B)){beat.Focus();beat.Select(0,beat.Text.Length);return true;}
        if(key==(Keys.Control|Keys.E)){if(SelectedPart.Kind=="Piano")pitches.Focus();else if(SelectedPart.Kind=="Percussion")percussion.Focus();else if(mode.SelectedIndex==1)guitarString.Focus();else letter.Focus();return true;}
        if(key==(Keys.Control|Keys.Alt|Keys.A)){try{if(SelectedPart.Kind=="Piano")AppendPianoPitch();else if(SelectedPart.Kind=="Percussion")Append(percussion.Text);else Append(mode.SelectedIndex==1?Fingering():Pitch());}catch(Exception e){MessageBox.Show(this,e.GetBaseException().Message,"Add to chord",MessageBoxButtons.OK,MessageBoxIcon.Information);}return true;}
        if(key==(Keys.Control|Keys.Alt|Keys.U)){duration.Focus();return true;}
        if(key==(Keys.Control|Keys.Alt|Keys.D)){advanced.Checked=true;dynamic.Focus();return true;}
        if(key==(Keys.Control|Keys.Alt|Keys.W)){advanced.Checked=true;words.Focus();return true;}
        if(key==Keys.Enter&&(measure.ContainsFocus||beat.ContainsFocus)){
            if(SelectedPart.Kind=="Piano"){if(pianoSelectorPreferred)letter.Focus();else pitches.Focus();}
            else if(SelectedPart.Kind=="Percussion")percussion.Focus();
            else if(mode.SelectedIndex==1)guitarString.Focus();else letter.Focus();
            RefreshPosition("Position chosen. ");return true;
        }
        if(key==Keys.Enter&&position.Focused){if(SelectedPart.Kind=="Piano"){if(pianoSelectorPreferred)letter.Focus();else pitches.Focus();}else if(SelectedPart.Kind=="Percussion")percussion.Focus();else if(mode.SelectedIndex==1)guitarString.Focus();else letter.Focus();return true;}
        if(key==Keys.Enter&&appliedScore.Focused){position.Announce(appliedScore.ReadingEvent==null?"No applied note at this position. Ctrl+E returns to note selection.":ScoreComposer.Describe(source,appliedScore.ReadingEvent)+". Ctrl+E returns to note selection; Enter here does not add a note.");return true;}
        if(key==Keys.Enter&&(letter.ContainsFocus||accidental.ContainsFocus||octave.ContainsFocus||duration.ContainsFocus
            ||percussion.ContainsFocus||guitarString.ContainsFocus||fret.ContainsFocus
            ||SelectedPart.Kind=="Piano"&&pitches.ContainsFocus)){
            // An open list needs Enter to choose its highlighted item first.
            if(letter.DroppedDown||accidental.DroppedDown||duration.DroppedDown||percussion.DroppedDown)return base.ProcessCmdKey(ref msg,key);
            addNote.PerformClick();return true;
        }
        return base.ProcessCmdKey(ref msg,key);
    }
}
}
