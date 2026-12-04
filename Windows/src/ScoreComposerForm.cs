using System.Speech.Recognition;using System;using System.Collections.Generic;using System.Drawing;using System.Globalization;using System.IO;using System.Linq;using System.Text;using System.Threading;using System.Threading.Tasks;using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
internal sealed class ComposerStatusBox : TextBox {
    public void Announce(string message){
        Text=message;AccessibleName=(Loc.IsChinese?"作曲器状态。":"Composer status. ")+message;AccessibleRole=AccessibleRole.Alert;
        AccessibilityNotifyClients(AccessibleEvents.NameChange,-1);
        AccessibilityNotifyClients(AccessibleEvents.ValueChange,-1);
        AccessibilityNotifyClients(AccessibleEvents.SystemAlert,-1);
    }
    protected override void OnTextChanged(EventArgs e){AccessibleName=Loc.IsChinese?"作曲器状态":"Composer status";AccessibleRole=AccessibleRole.Text;base.OnTextChanged(e);}
}
internal sealed class ComposerAppliedScoreList : ListBox {
    readonly List<ComposerEvent> rows=new List<ComposerEvent>();
    ComposerDocument score;
    int readingMeasure=1;
    decimal readingBeat=1;
    bool chosenStaff,reloading;string chosenPartId="";int chosenStaffNumber;
    public Action<string> Announce;
    public int ReadingMeasure { get { return readingMeasure; } }
    public ComposerEvent ReadingEvent { get { return SelectedIndex>=0&&SelectedIndex<rows.Count?rows[SelectedIndex]:null; } }
    static string AppliedText(string key,string english){return Loc.IsChinese?Loc.T(english):AppLocale.Text(key,english);}
    public ComposerAppliedScoreList(){AccessibleName=AppliedText("composer.applied.name","Applied score reading");AccessibleDescription=AppliedText("composer.applied.description","Music already added. Left and Right Arrow move between written positions. Up and Down Arrow move between simultaneous notes or staves. Ctrl+Page Down and Ctrl+Page Up move by measure. Ctrl+P plays the applied score.");HorizontalScrollbar=true;IntegralHeight=false;}
    public void LoadScore(ComposerDocument next,IEnumerable<ComposerEvent> ordered=null){
        string selectedId=ReadingEvent!=null?ReadingEvent.Id:null;
        int previousMeasure=readingMeasure;
        score=next;
        rows.Clear();rows.AddRange(ordered??next.Events.OrderBy(e=>e.Measure).ThenBy(e=>e.Beat).ThenBy(e=>next.Parts.FindIndex(p=>p.Id==e.PartId)).ThenBy(e=>e.Staff).ThenBy(e=>e.Voice));
        reloading=true;BeginUpdate();Items.Clear();foreach(var item in rows)Items.Add(ScoreComposer.Describe(next,item));
        int index=selectedId==null?-1:rows.FindIndex(item=>item.Id==selectedId);
        if(index<0&&rows.Count>0)index=0;
        SelectedIndex=index;EndUpdate();reloading=false;
        if(ReadingEvent!=null){readingMeasure=ReadingEvent.Measure;readingBeat=ReadingEvent.Beat;}
        else {readingMeasure=Math.Max(1,Math.Min(next.Settings.Measures,previousMeasure));readingBeat=1;}
        if(rows.Count==0)AccessibleName=AppliedText("composer.applied.empty","Applied score reading. No notes added yet.");
        else AccessibleName=AppliedText("composer.applied.name","Applied score reading");
    }
    protected override void OnSelectedIndexChanged(EventArgs e){
        if(!reloading&&ReadingEvent!=null){readingMeasure=ReadingEvent.Measure;readingBeat=ReadingEvent.Beat;AccessibleName=AppliedText("composer.applied.name","Applied score reading");if(chosenStaff&&(ReadingEvent.PartId!=chosenPartId||ReadingEvent.Staff!=chosenStaffNumber))chosenStaff=false;}
        base.OnSelectedIndexChanged(e);
    }
    protected override void OnEnter(EventArgs e){base.OnEnter(e);if(rows.Count==0)Report(AppliedText("composer.applied.no.notes","No notes have been added to the score yet."));}
    void Report(string message){AccessibleName=AppliedText("composer.applied.name","Applied score reading")+(Loc.IsChinese?"。":". ")+message;AccessibilityNotifyClients(AccessibleEvents.NameChange,-1);AccessibilityNotifyClients(AccessibleEvents.SystemAlert,-1);if(Announce!=null)Announce(message);}
    static int CompareTime(ComposerEvent e,int measure,decimal beat){int byMeasure=e.Measure.CompareTo(measure);return byMeasure!=0?byMeasure:e.Beat.CompareTo(beat);}
    void MovePosition(int direction){
        if(rows.Count==0){Report(AppliedText("composer.applied.no.notes","No notes have been added to the score yet."));return;}
        var selected=ReadingEvent;
        var candidates=Enumerable.Range(0,rows.Count).Where(i=>direction*CompareTime(rows[i],readingMeasure,readingBeat)>0&&(!chosenStaff||rows[i].PartId==chosenPartId&&rows[i].Staff==chosenStaffNumber)).ToList();
        if(candidates.Count==0){Report(direction>0?AppliedText("composer.applied.no.later","No later written note on this staff."):AppliedText("composer.applied.no.earlier","No earlier written note on this staff."));return;}
        int index=direction>0?candidates.First():candidates.Last();
        if(!chosenStaff&&selected!=null){int same=rows.FindIndex(index,item=>item.Measure==rows[index].Measure&&item.Beat==rows[index].Beat&&item.PartId==selected.PartId&&item.Staff==selected.Staff);if(same>=0)index=same;}
        SelectedIndex=index;
    }
    void MoveStaff(int direction){
        var selected=ReadingEvent;
        if(selected==null){Report(AppliedText("composer.applied.no.at.position","This measure has no applied note at the current position."));return;}
        int index=SelectedIndex+direction;
        if(index<0||index>=rows.Count||rows[index].Measure!=selected.Measure||rows[index].Beat!=selected.Beat){Report(String.Format(CultureInfo.InvariantCulture,AppliedText("composer.applied.no.other.staff","No other note or staff at measure {0}, beat {1}."),selected.Measure,selected.Beat.ToString("0.########",CultureInfo.InvariantCulture)));return;}
        chosenStaff=true;chosenPartId=rows[index].PartId;chosenStaffNumber=rows[index].Staff;SelectedIndex=index;
    }
    public void GoToMeasure(int measure){
        if(score==null)return;
        if(measure<1||measure>score.Settings.Measures){Report(measure<1?AppliedText("composer.applied.first.measure","Already at the first measure."):AppliedText("composer.applied.last.measure","Already at the last measure."));return;}
        int index=rows.FindIndex(item=>item.Measure==measure);
        readingMeasure=measure;readingBeat=1;
        if(index>=0){if(chosenStaff){int same=rows.FindIndex(item=>item.Measure==measure&&item.PartId==chosenPartId&&item.Staff==chosenStaffNumber);if(same>=0)index=same;}SelectedIndex=index;}
        else {SelectedIndex=-1;Report(String.Format(CultureInfo.InvariantCulture,AppliedText("composer.applied.empty.measure","Measure {0} has no applied notes. Left or Right Arrow finds the nearest written position; Ctrl+Page Up or Ctrl+Page Down moves by measure."),measure));}
    }
    public bool Navigate(Keys key){
        if(key==Keys.Left){MovePosition(-1);return true;}
        if(key==Keys.Right){MovePosition(1);return true;}
        if(key==Keys.Up){MoveStaff(-1);return true;}
        if(key==Keys.Down){MoveStaff(1);return true;}
        if(key==(Keys.Control|Keys.PageUp)){GoToMeasure(readingMeasure-1);return true;}
        if(key==(Keys.Control|Keys.PageDown)){GoToMeasure(readingMeasure+1);return true;}
        return false;
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys keyData){if(Navigate(keyData))return true;return base.ProcessCmdKey(ref msg,keyData);}
    protected override void OnKeyDown(KeyEventArgs e){if(Navigate(e.KeyData)){e.Handled=true;e.SuppressKeyPress=true;return;}base.OnKeyDown(e);}
}
public sealed partial class ScoreComposerForm : EscapeDialog {
    TutorialsForm composerTutorials;ComposerDocument score=new ComposerDocument(),candidate;readonly Stack<ComposerDocument> undo=new Stack<ComposerDocument>(),redo=new Stack<ComposerDocument>();
    ReaderForm scorePreview;
    string previewMusicXml;
    readonly Label entryExample=new Label{AutoSize=true,Dock=DockStyle.Fill};
    Button scoreHarmonic, frettedPattern, stringMarkings, lyricAtSelected, copyLyrics;
    readonly TextBox writtenMusic=new TextBox();readonly ComposerAppliedScoreList events=new ComposerAppliedScoreList(),entryApplied=new ComposerAppliedScoreList();readonly TextBox request=new TextBox(),review=new TextBox();readonly ComposerStatusBox status=new ComposerStatusBox();readonly CheckBox showEntryOptions=new CheckBox(),showScoreTools=new CheckBox();
    readonly ComboBox part=new ComboBox(),duration=new ComboBox(),model=new ComboBox(),playPart=new ComboBox(),staff=new ComboBox(),voice=new ComboBox();readonly NumericUpDown measure=new NumericUpDown(),playFrom=new NumericUpDown(),playTo=new NumericUpDown();readonly TextBox beat=new TextBox();
    readonly Button apply=new Button(),discard=new Button(),local=new Button(),ai=new Button();readonly TabControl tabs=new TabControl();readonly TabPage composerConversationPage=new TabPage("ChatGPT conversation"){Name="ChatGPT conversation"};readonly AudioPlayer audio=new AudioPlayer();readonly ChatGptPlanClient connection;
    SpeechRecognitionEngine dictation;readonly Button dictate=new Button();CancellationTokenSource pending;string path="",proposalBase="",clarificationContext="";bool dirty,refreshing,playing,closing,entryReaderRequested;int immediateEntryCount;readonly List<ComposerEvent> shown=new List<ComposerEvent>();
    public Func<string,string,CancellationToken,Task<string>> InterpretationOverride;
    internal ComposerEntryDraft EntryDraft; bool candidateUsesEntry,candidateUsesDescription,candidateUsesBraille;
    string brailleDraft = "";
    bool brailleAscii;
    internal void KeepEntryDraft(ComposerEntryDraft value){if(EntryDraft==null&&value.Notes.Count==0&&value.PianoCursors.Count==0&&!value.PianoManualPosition&&String.IsNullOrEmpty(value.PitchText)&&String.IsNullOrEmpty(value.ChordText)&&String.IsNullOrEmpty(value.WordsText)&&value.PitchLetter=="C"&&value.Accidental=="natural"&&value.Octave==4&&value.GuitarString==1&&value.GuitarFret==0&&value.Advance&&!value.Advanced&&!value.GuitarFingering&&value.Current.PartId==SelectedPart().Id&&String.IsNullOrEmpty(value.Current.Legato)&&String.IsNullOrEmpty(value.Current.Dynamic)&&String.IsNullOrEmpty(value.Current.Articulation)&&String.IsNullOrEmpty(value.Current.Stroke)&&!value.Current.Muted&&!value.Current.Rest&&value.Current.TupletActual==1&&value.Current.TupletNormal==1&&value.Current.Measure==(int)measure.Value&&value.BeatText==beat.Text&&value.Current.Staff==staff.SelectedIndex+1&&value.Current.Voice==voice.SelectedIndex+1&&value.Current.Duration==duration.Text&&String.IsNullOrEmpty(value.LyricText)&&value.PercussionSound=="Acoustic Snare")return;if(ComposerJson.Write(EntryDraft)!=ComposerJson.Write(value)){EntryDraft=value;dirty=true;}}
    ComposerWorkspace Workspace(){ComposerContext context;try{context=Context();}catch{context=new ComposerContext{PartId=SelectedPart().Id,Measure=(int)measure.Value,Beat=1,Staff=staff.SelectedIndex+1,Voice=voice.SelectedIndex+1,Duration=duration.Text};}return new ComposerWorkspace{Description=request.Text,BrailleDraft=brailleDraft,BrailleAscii=brailleAscii,ReviewUsesBraille=candidateUsesBraille,EntryBeatText=beat.Text,Clarification=clarificationContext,ChatQuestion=composerQuestion,ChatReply=composerReply.Text,ChatConversation=composerConversation.Text,Context=context,Entry=EntryDraft,Review=candidate,ReviewUsesEntry=candidateUsesEntry,ReviewUsesDescription=candidateUsesDescription};}
    internal bool SaveEntryDraft(ComposerEntryDraft value,IWin32Window owner){KeepEntryDraft(value);if(String.IsNullOrEmpty(path)){using(var d=new SaveFileDialog{Title=Loc.T("Save editable project and unfinished entry"),Filter="SpeakTab score project|*.speaktabscore",DefaultExt="speaktabscore",FileName=SafeName(score.Settings.Title)+".speaktabscore",OverwritePrompt=true}){if(d.ShowDialog(owner??this)!=DialogResult.OK)return false;path=d.FileName;}}ComposerWorkspaceStore.Save(path,score,Workspace());dirty=false;RefreshScore();return true;}

    public ScoreComposerForm(ChatGptPlanClient client=null,bool chooseTemplate=false){
        connection=client??new ChatGptPlanClient();Text="New score — SpeakTab composer";AccessibleName="SpeakTab score composer";Size=new Size(1100,820);MinimumSize=new Size(860,650);StartPosition=FormStartPosition.CenterParent;Font=new Font("Segoe UI",10);KeyPreview=true;
        var shell=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Padding=new Padding(10)};shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));shell.RowStyles.Add(new RowStyle(SizeType.Percent,100));shell.RowStyles.Add(new RowStyle(SizeType.Absolute,74));Controls.Add(shell);
        var toolbar=Flow();shell.Controls.Add(toolbar,0,0);Button(toolbar,"New score (Ctrl+Shift+N)",NewScore);Button(toolbar,"Open... (Ctrl+O)",OpenFile);Button(toolbar,"Save project (Ctrl+S)",Save);var readToolbar=Button(toolbar,"Read score in SpeakTab (Ctrl+Alt+Enter)",ReadScore);readToolbar.AccessibleDescription="Opens the applied score for normal reading and playback.";Button(toolbar,"Return to Reader (Ctrl+2)",()=>ScoreWindowNavigation.Return(this));Button(toolbar,"Composer commands (Ctrl+K)",ShowComposerCommands);
        tabs.Dock=DockStyle.Fill;shell.Controls.Add(tabs,0,1);var music=Page("Score");var entry=Page("Enter music");var proposal=Page("Review changes");BuildComposerConversation(composerConversationPage);
        music.AccessibleDescription="Applied score reading is first in the Tab order. Left and Right Arrow move between written positions; Up and Down Arrow choose simultaneous notes or staves; Ctrl+Page Up and Ctrl+Page Down move by measure. Ctrl+Alt+G focuses the music. Ctrl+Shift+T opens Time and key signature.";
        entry.AccessibleDescription="Ctrl+E opens note selection. Ctrl+D focuses local music description. Starting position and options opens the entry defaults. Alt+I invokes optional ChatGPT help.";
        proposal.AccessibleDescription="Read the proposed change. Ctrl+Shift+Enter applies it; Discard proposal leaves the score unchanged.";
        composerConversationPage.AccessibleDescription="Optional ChatGPT conversation, shown only after Alt+I or another deliberate question.";
        var musicLayout=Column(music);var timeAndKey=Button(musicLayout,"Time and key signature (Ctrl+Shift+T)",OpenTimeAndKey);timeAndKey.Tag=ShortcutAccess.NoAutomaticMnemonicTag;showScoreTools.Text="Score tools";showScoreTools.AccessibleName=showScoreTools.Text;showScoreTools.AccessibleDescription="Open settings, parts, measures and expression controls. From Applied score reading, press Tab twice, then Space; Tab reaches Score settings first.";showScoreTools.AutoSize=true;musicLayout.Controls.Add(showScoreTools);var tools=Flow();musicLayout.Controls.Add(tools);Button(tools,"Score settings",()=>Preview(ComposerDialogs.Settings(this,score)));Button(tools,"Add part",()=>Preview(ComposerDialogs.Part(this,score,null)));Button(tools,"Part settings",()=>Preview(ComposerDialogs.Part(this,score,SelectedPart())));Button(tools,"Remove part",RemovePart);Button(tools,"Measure tools",()=>Preview(ComposerDialogs.Measures(this,score,Context())));Button(tools,"Expression over passage",()=>Preview(ComposerDialogs.Expression(this,score,Context())));scoreHarmonic=Button(tools,"Add guitar harmonic",()=>Preview(ComposerHarmonics.Entry(this,score,Context())));frettedPattern=Button(tools,"Guitar or ukulele pattern",()=>Preview(ComposerDialogs.Pattern(this,score,Context())));stringMarkings=Button(tools,"String or harp markings",()=>Preview(ComposerDialogs.InstrumentTools(this,score,Selected())));showScoreTools.CheckedChanged+=delegate{tools.Visible=showScoreTools.Checked;};tools.Visible=false;
        musicLayout.Controls.Add(Label("Applied score reading"));events.Dock=DockStyle.Fill;events.Announce=message=>status.Announce(message);events.SelectedIndexChanged+=delegate{if(!refreshing)RefreshScoreActions();};events.DoubleClick+=delegate{EditSelected();};musicLayout.Controls.Add(events);
        var editing=Flow();musicLayout.Controls.Add(editing);Button(editing,"Add notes or rest (Ctrl+E)",ChooseNotes);Button(editing,"Edit selected event (Enter in list)",EditSelected);Button(editing,"Delete selected event",DeleteSelected);lyricAtSelected=Button(editing,"Lyrics at selected note",()=>Preview(ComposerDialogs.Lyrics(this,score,Selected())));copyLyrics=Button(editing,"Copy lyrics to aligned voices",()=>Preview(ComposerDialogs.AlignedLyrics(this,score,Context())));
        var playback=Flow();musicLayout.Controls.Add(playback);playPart.DropDownStyle=ComboBoxStyle.DropDownList;playPart.Width=150;playPart.AccessibleName="Playback part";playback.Controls.Add(playPart);playback.Controls.Add(Label("Play measures"));SetupNumber(playFrom,1,500,1,"First playback measure");playback.Controls.Add(playFrom);playback.Controls.Add(Label("through"));SetupNumber(playTo,1,500,4,"Last playback measure");playback.Controls.Add(playTo);Button(playback,"Play score (Ctrl+P)",async()=>await PlayAsync(false));Button(playback,"Stop",Stop);
        events.TabIndex=0;timeAndKey.TabIndex=1;showScoreTools.TabIndex=2;tools.TabIndex=3;editing.TabIndex=4;playback.TabIndex=5;
        musicLayout.RowStyles.Clear();musicLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));musicLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));musicLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));musicLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));musicLayout.RowStyles.Add(new RowStyle(SizeType.Percent,100));musicLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));musicLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var entryLayout=Column(entry);var entryHeader=Flow();entryLayout.Controls.Add(entryHeader);entryHeader.Controls.Add(Label("Part"));part.DropDownStyle=ComboBoxStyle.DropDownList;part.Width=160;part.AccessibleName="Entry part";entryHeader.Controls.Add(part);showEntryOptions.Text="Starting position and options";showEntryOptions.AccessibleName=showEntryOptions.Text;showEntryOptions.AccessibleDescription="Open to change the local description's starting measure, beat, staff, rhythm line or default duration. From Describe music, press Shift+Tab, then Space. Tab reaches Entry measure first.";showEntryOptions.AutoSize=true;entryHeader.Controls.Add(showEntryOptions);var defaults=Flow();entryLayout.Controls.Add(defaults);defaults.Controls.Add(Label("Measure"));SetupNumber(measure,1,500,1,"Entry measure");defaults.Controls.Add(measure);defaults.Controls.Add(Label("Beat"));beat.Text="1";beat.Width=85;beat.AccessibleName="Entry beat";defaults.Controls.Add(beat);defaults.Controls.Add(Label("Staff"));staff.DropDownStyle=ComboBoxStyle.DropDownList;staff.AccessibleName="Entry staff";staff.Width=235;staff.Items.AddRange(new[]{"Upper piano staff (staff 1)","Lower piano staff (staff 2)"});staff.SelectedIndex=0;defaults.Controls.Add(staff);defaults.Controls.Add(Label("Rhythm line"));voice.DropDownStyle=ComboBoxStyle.DropDownList;voice.AccessibleName="Rhythm line — normally 1";voice.Width=180;voice.Items.AddRange(Enumerable.Range(1,8).Select(n=>n==1?"1 — normal entry":n+" — another rhythm on this staff").ToArray());voice.SelectedIndex=0;defaults.Controls.Add(voice);defaults.Controls.Add(Label("Duration"));duration.DropDownStyle=ComboBoxStyle.DropDownList;duration.Width=150;duration.AccessibleName="Default note duration";duration.Items.AddRange(ComposerDialogs.DurationNames());duration.SelectedItem="quarter";defaults.Controls.Add(duration);showEntryOptions.CheckedChanged+=delegate{defaults.Visible=showEntryOptions.Checked;};defaults.Visible=false;
        entryLayout.Controls.Add(new Label{Text="Choose notes and rhythm (Ctrl+E) for direct note entry, or describe music here and press Ctrl+Enter to preview the wording.",AutoSize=true,Dock=DockStyle.Fill});
        request.Multiline=true;request.AcceptsReturn=true;request.ScrollBars=ScrollBars.Vertical;request.Dock=DockStyle.Fill;request.MaxLength=20000;request.AccessibleName="Describe music to add or change";request.TextChanged+=delegate{if(!refreshing){dirty=true;if(candidate!=null)ClearProposal("The description changed. Preview it again before applying.");}};entryLayout.Controls.Add(request);
        entryLayout.Controls.Add(Label("Applied score reading — Tab here from Describe music"));entryApplied.Dock=DockStyle.Fill;entryApplied.Announce=message=>status.Announce(message);entryLayout.Controls.Add(entryApplied);
        var interpretation=Flow();entryLayout.Controls.Add(interpretation);Button(interpretation,"Choose notes and rhythm (Ctrl+E)",ChooseNotes);local.Text="Preview described music (Ctrl+Enter)";local.AutoSize=true;local.Click+=delegate{Try(PreviewDirect);};interpretation.Controls.Add(local);dictate.Text="Start dictation";dictate.AutoSize=true;dictate.AccessibleName="Start or stop local dictation";dictate.Click+=delegate{Try(ToggleDictation);};interpretation.Controls.Add(dictate);ai.Text="&Interpret with ChatGPT (optional, Alt+I)";ai.AutoSize=true;ai.Click+=async delegate{EnsureComposerConversationVisible();await InterpretAsync();};interpretation.Controls.Add(ai);
        entryLayout.Controls.Add(entryExample);entryLayout.RowStyles.Clear();entryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));entryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));entryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));entryLayout.RowStyles.Add(new RowStyle(SizeType.Percent,55));entryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));entryLayout.RowStyles.Add(new RowStyle(SizeType.Percent,45));entryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));entryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var reviewLayout=Column(proposal);review.Multiline=true;review.ReadOnly=true;review.ScrollBars=ScrollBars.Both;review.WordWrap=true;review.Dock=DockStyle.Fill;review.AccessibleName="Exact proposed score changes";reviewLayout.Controls.Add(review);var confirm=Flow();reviewLayout.Controls.Add(confirm);apply.Text="Apply reviewed changes (Ctrl+Shift+Enter)";apply.AutoSize=true;apply.Enabled=false;apply.Click+=delegate{Try(ApplyProposal);};confirm.Controls.Add(apply);discard.Text="Discard proposal";discard.AutoSize=true;discard.Enabled=false;discard.Click+=delegate{ClearProposal("Proposed changes discarded. Your score is unchanged.");};confirm.Controls.Add(discard);Button(confirm,"Hear proposed score",async()=>await PlayAsync(true));reviewLayout.RowStyles.Clear();reviewLayout.RowStyles.Add(new RowStyle(SizeType.Percent,100));reviewLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        status.ReadOnly=true;status.Multiline=true;status.ScrollBars=ScrollBars.Vertical;status.Dock=DockStyle.Fill;status.AccessibleName="Composer status";shell.Controls.Add(status,0,2);
        var writtenTab=new TabPage("Written music text"){Name="Written music text"};writtenTab.AccessibleDescription="Read-only applied music. Ctrl+Alt+G returns to the note list; Ctrl+Alt+Enter opens Reader.";tabs.TabPages.Add(writtenTab);writtenMusic.Multiline=true;writtenMusic.ReadOnly=true;writtenMusic.ScrollBars=ScrollBars.Both;writtenMusic.WordWrap=true;writtenMusic.Dock=DockStyle.Fill;writtenMusic.AccessibleName="Notes already added, normal text view, Ctrl+Alt+R";writtenTab.Controls.Add(writtenMusic);
        tabs.SelectedIndexChanged+=delegate{if(tabs.SelectedIndex!=1)StopDictation();};FormClosing+=Closing;FormClosed+=delegate{closing=true;Loc.LanguageChanged-=RefreshScoreAfterLanguageChange;Stop();audio.Dispose();if(composerTutorials!=null&&!composerTutorials.IsDisposed)composerTutorials.Close();};Loc.LanguageChanged+=RefreshScoreAfterLanguageChange;part.SelectedIndexChanged+=delegate{if(!refreshing){RefreshEntryStaff();RefreshScoreActions();}};Shown+=delegate{InstallMenus();if(!String.IsNullOrEmpty(path)){if(candidate!=null)review.Focus();else request.Focus();}else if(openedImport){tabs.SelectedIndex=0;events.Focus();}else{tabs.SelectedIndex=1;request.Focus();if(chooseTemplate)Try(NewScore);}};RefreshScore();status.Text=Loc.T("New piano score: 4/4, no sharps or flats, 88 quarter notes per minute, four measures. Use New score to choose parts, time signature and key signature. Ctrl+Shift+T changes time and key in an existing score. Composer commands (Ctrl+K) explains other actions.");
    }
    void RefreshScoreActions(){
        if(lyricAtSelected==null)return;
        bool voice=part.SelectedIndex>=0&&SelectedPart().Kind=="Voice";
        bool hasLyrics=Selected()!=null&&Selected().Lyrics.Count>0;
        lyricAtSelected.Visible=voice||hasLyrics;
        copyLyrics.Visible=voice&&score.Parts.Count(p=>p.Kind=="Voice")>1;
    }
    void OpenTimeAndKey(){Preview(ComposerDialogs.TimeAndKey(this,score));}
    void FocusDescription(){tabs.SelectedIndex=1;request.Focus();status.Text=Loc.T("Describe music to add or change. Ctrl+Enter previews it; Ctrl+Shift+Enter applies the reviewed change.");}
    void FocusScoreEvents(){tabs.SelectedIndex=0;events.Focus();status.Text=Loc.T("Applied score reading. Left and Right Arrow move through written positions; Up and Down Arrow choose simultaneous notes or staves; Ctrl+Page Up and Ctrl+Page Down move by measure. Enter edits the selected event; Ctrl+P plays.");}
    void GoToScoreMeasure(){
        using(var dialog=new ComposerFields("Go to measure","Go to measure")){
            var chosen=dialog.Number("Measure",(int)measure.Value,1,score.Settings.Measures);
            dialog.Shown+=delegate{chosen.Focus();};
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            measure.Value=chosen.Value;
            beat.Text="1";
            tabs.SelectedIndex=0;
            events.GoToMeasure((int)chosen.Value);
            events.Focus();
            if(events.ReadingEvent!=null)status.Text=Loc.T("Measure ")+chosen.Value+Loc.T(" selected for reading; the next entry measure is also ")+chosen.Value+Loc.T(". Left and Right Arrow move through written positions. Ctrl+E opens note entry.");
        }    }
    void RefreshEntryStaff()
    {
        if(part.SelectedIndex<0)return;
        ComposerPart selected=SelectedPart();
        int previous=staff.SelectedIndex;
        staff.Items.Clear();staff.Items.AddRange(ComposerInstruments.StaffNames(selected));
        staff.SelectedIndex=ComposerInstruments.GrandStaff(selected)?Math.Max(0,Math.Min(1,previous)):0;
        bool fretted=ComposerInstruments.Fretted(selected);
        scoreHarmonic.Visible=fretted;
        frettedPattern.Visible=ComposerInstruments.Patterns(selected);
        stringMarkings.Visible=ComposerInstruments.Bowed(selected)||selected.Kind=="Harp";
        entryExample.Text=score.Settings.Title.StartsWith("Practice - ",StringComparison.Ordinal)
            ?"Use your exercise’s notes. Full words or shorthand work. Ctrl+Enter previews."
            :selected.Kind=="Percussion"
                ?"Example: measure 1 beat 1 Acoustic Snare quarter. Ctrl+Enter previews."
                :fretted
                    ?"Example: m1 b1 1-0 qn then 1-2 qn. Ctrl+Enter previews."
                    :"Example: m1 b1 C4 qn then E4 qn. Ctrl+Enter previews.";
        if(AppLocale.Language=="it-IT"&&italianControlsShown)
        {
            LocalizeComposerChoiceLabels();
        }
    }
    static Label Label(string text){return new Label{Text=text,AutoSize=true,Margin=new Padding(4,7,3,3)};}
    static FlowLayoutPanel Flow(){return new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Top,WrapContents=true};}
    static void SetupNumber(NumericUpDown n,int min,int max,int value,string accessible){n.Minimum=min;n.Maximum=max;n.Value=value;n.Width=70;n.AccessibleName=accessible;}
    static TableLayoutPanel Column(Control host){var panel=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=0,Padding=new Padding(5)};panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));host.Controls.Add(panel);return panel;}
    TabPage Page(string name){var p=new TabPage(name){Name=name};tabs.TabPages.Add(p);return p;}
    Button Button(Control host,string text,Action action){var b=new Button{Text=text,AutoSize=true,AccessibleName=text,Margin=new Padding(3)};b.Click+=delegate{StopDictation();Try(action);};host.Controls.Add(b);return b;}
    void Try(Action action){try{action();}catch(Exception e){status.Text=e.GetBaseException().Message;status.Focus();status.Select(0,0);}}
    ComposerPart SelectedPart(){return score.Parts[Math.Max(0,part.SelectedIndex)];}
    ComposerEvent Selected(){return events.SelectedIndex>=0&&events.SelectedIndex<shown.Count?shown[events.SelectedIndex]:null;}
    void EditFromEntryReading(){var selected=entryApplied.ReadingEvent;ScoreComposer.Require(selected!=null,"Select an applied note to edit. Left or Right Arrow moves between written positions.");int index=shown.FindIndex(item=>item.Id==selected.Id);ScoreComposer.Require(index>=0,"This note is no longer in the score. Read the refreshed list and choose it again.");events.SelectedIndex=index;EditSelected();}
    ComposerContext Context(){decimal at;ScoreComposer.Require(Decimal.TryParse(beat.Text,NumberStyles.Number,CultureInfo.InvariantCulture,out at),"Enter a numeric beat such as 1, 2.5 or 1.33333333.");return new ComposerContext{PartId=SelectedPart().Id,Measure=(int)measure.Value,Beat=at,Staff=staff.SelectedIndex+1,Voice=voice.SelectedIndex+1,Duration=duration.Text,SelectedId=Selected()==null?"":Selected().Id};}
    void RefreshScoreAfterLanguageChange(){if(!closing&&!IsDisposed)RefreshScore();}
    void RefreshScore(){RefreshWrittenText();refreshing=true;string selectedPart=part.SelectedIndex>=0&&part.SelectedIndex<score.Parts.Count?score.Parts[part.SelectedIndex].Id:score.Parts[0].Id;part.Items.Clear();part.Items.AddRange(score.Parts.Select(p=>p.Name).ToArray());part.SelectedIndex=Math.Max(0,score.Parts.FindIndex(p=>p.Id==selectedPart));shown.Clear();shown.AddRange(score.Events.OrderBy(e=>e.Measure).ThenBy(e=>e.Beat).ThenBy(e=>score.Parts.FindIndex(p=>p.Id==e.PartId)).ThenBy(e=>e.Staff).ThenBy(e=>e.Voice));events.LoadScore(score,shown);entryApplied.LoadScore(score,shown);measure.Maximum=500;measure.Value=Math.Min(measure.Value,measure.Maximum);playFrom.Maximum=score.Settings.Measures;playTo.Maximum=score.Settings.Measures;playTo.Value=Math.Min(playTo.Value,score.Settings.Measures);int previousPlay=playPart.SelectedIndex;playPart.Items.Clear();playPart.Items.Add("All parts");playPart.Items.AddRange(score.Parts.Select(p=>p.Name).ToArray());playPart.SelectedIndex=Math.Max(0,Math.Min(previousPlay,score.Parts.Count));Text=score.Settings.Title+(dirty?" *":"")+" — SpeakTab composer";RefreshEntryStaff();refreshing=false;RefreshScoreActions();}
    void ChooseNotes(){
        if(candidate!=null){tabs.SelectedIndex=2;review.Focus();status.Text=Loc.T("Apply or discard the current proposal before adding more notes.");return;}
        int directBefore=immediateEntryCount;entryReaderRequested=false;
        var proposal=ComposerDialogs.Event(this,score,Context(),null);
        if(proposal!=null){Preview(proposal);candidateUsesEntry=true;}
        else if(entryReaderRequested){entryReaderRequested=false;}
        else if(immediateEntryCount>directBefore){tabs.SelectedIndex=1;entryApplied.Focus();status.Text=(immediateEntryCount-directBefore)+Loc.T(" note entries added to the score. Applied score reading is focused. Left and Right Arrow move through notes; Ctrl+Page Up and Ctrl+Page Down move by measure. Ctrl+P plays.");}
        else status.Text=EntryDraft==null?Loc.T("No new notes entered. Ctrl+E opens note entry."):Loc.T("Unfinished note entry kept. Ctrl+E resumes it. Ctrl+S saves it with the project.");
    }
    internal ComposerDocument ApplyEnteredNotesDirectly(ComposerProposal proposal)
    {
        ScoreComposer.Require(candidate==null,Loc.T("Apply or discard the current proposal before entering notes directly."));
        var next=ScoreComposer.Apply(score,proposal);ComposerMusicXml.Export(next);
        undo.Push(ComposerJson.Clone(score));if(undo.Count>50){var keep=undo.Take(50).Reverse().ToArray();undo.Clear();foreach(var item in keep)undo.Push(item);}redo.Clear();
        score=next;dirty=true;immediateEntryCount++;RefreshScore();
        status.Text=Loc.T("Note added to the score. Ctrl+S saves it. Tab from Describe music reaches Applied score reading; Ctrl+P plays.");
        return score;
    }
    internal ComposerDocument UndoEnteredNote(){Undo();immediateEntryCount=Math.Max(0,immediateEntryCount-1);return score;}
    internal void ReadScoreFromEntry(){entryReaderRequested=true;ReadScore();}    void OpenBrailleMusic()
    {
        Stop();
        using (var dialog = new BrailleMusicForm(score, Context(), brailleDraft, brailleAscii, (value, ascii) => {
            if (brailleDraft == value && brailleAscii == ascii) return;
            brailleAscii = ascii;
            brailleDraft = value;
            dirty = true;
            if (candidateUsesBraille) ClearProposal(Loc.T("Preview the changed Braille entry again."));
        }))
        {
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            Preview(dialog.Proposal);
            candidateUsesBraille = candidate != null;
        }
    }
    void PreviewDirect(){StopDictation();Preview(ComposerLanguage.Local(score,Context(),request.Text));if(candidate!=null)candidateUsesDescription=true;}
    public void Preview(ComposerProposal proposal){if(proposal==null)return;StopDictation();ClearProposal("");if(!String.IsNullOrWhiteSpace(proposal.Clarification)){ShowComposerQuestion(proposal.Clarification);return;}candidate=ScoreComposer.Apply(score,proposal);ComposerMusicXml.Export(candidate);proposalBase=ComposerJson.Write(score);review.Text=Difference(score,candidate,proposal.Explanation);apply.Enabled=discard.Enabled=true;tabs.SelectedIndex=2;review.Focus();review.Select(0,0);Loc.SetText(status,"These changes are proposed, not applied. Review them or hear the proposal, then choose Apply or Discard.");}
    public static string Difference(ComposerDocument before,ComposerDocument after,string explanation){if(AppLocale.Language=="zh-CN")return ChineseComposerReadout.Difference(before,after,explanation);if(AppLocale.Language=="it-IT")return ItalianComposerReadout.Difference(before,after,explanation);var text=new StringBuilder();if(!String.IsNullOrWhiteSpace(explanation))text.AppendLine(explanation).AppendLine();if(ComposerJson.Write(before.Settings)!=ComposerJson.Write(after.Settings))text.AppendLine("SCORE SETTINGS: "+after.Settings.Title+", "+after.Settings.Numerator+"/"+after.Settings.Denominator+", key signature "+ComposerDialogs.KeyNames()[after.Settings.KeyFifths+7]+", Nashville major tonic "+(String.IsNullOrEmpty(after.Settings.NashvilleTonic)?"not set":after.Settings.NashvilleTonic+" major")+", "+after.Settings.Tempo+" quarter notes per minute, "+after.Settings.Measures+" measures, "+(after.Settings.PickupTicks==0?"no pickup":(after.Settings.PickupTicks/(decimal)ScoreComposer.Quarter).ToString("0.########",CultureInfo.InvariantCulture)+" quarter notes in the pickup")+".");foreach(var p in after.Parts){var old=before.Parts.FirstOrDefault(x=>x.Id==p.Id);if(old==null||ComposerJson.Write(p)!=ComposerJson.Write(old))text.AppendLine((old==null?"ADD PART: ":"CHANGE PART: ")+p.Name+" — "+p.Kind+", "+(p.Tablature?"TAB":"staff notation")+(ComposerInstruments.Fretted(p)?", capo "+p.Capo+", open strings "+String.Join(" ",p.Tuning):""));}foreach(var p in before.Parts.Where(p=>!after.Parts.Any(x=>x.Id==p.Id)))text.AppendLine("REMOVE PART: "+p.Name);foreach(var bar in after.Bars){var old=before.Bars.FirstOrDefault(b=>b.Number==bar.Number);if(old==null||ComposerJson.Write(old)!=ComposerJson.Write(bar))text.AppendLine("MEASURE "+bar.Number+": "+DescribeBar(bar));}foreach(var bar in before.Bars.Where(b=>!after.Bars.Any(a=>a.Number==b.Number)))text.AppendLine("REMOVE MEASURE SETTINGS: "+bar.Number);foreach(var e in before.Events){var next=after.Events.FirstOrDefault(n=>n.Id==e.Id);if(next==null)text.AppendLine("DELETE: "+ScoreComposer.Describe(before,e));else if(ComposerJson.Write(next)!=ComposerJson.Write(e))text.AppendLine("BEFORE: "+ScoreComposer.Describe(before,e)+"\r\nAFTER: "+ScoreComposer.Describe(after,next));}foreach(var e in after.Events.Where(e=>!before.Events.Any(n=>n.Id==e.Id)))text.AppendLine("ADD: "+ScoreComposer.Describe(after,e));foreach(var span in before.Spans){var next=after.Spans.FirstOrDefault(x=>x.Id==span.Id);if(next==null)text.AppendLine("REMOVE EXPRESSION: "+ComposerExpression.Describe(before,span));else if(ComposerJson.Write(span)!=ComposerJson.Write(next))text.AppendLine("EXPRESSION BEFORE: "+ComposerExpression.Describe(before,span)+"\r\nAFTER: "+ComposerExpression.Describe(after,next));}foreach(var span in after.Spans.Where(x=>!before.Spans.Any(y=>y.Id==x.Id)))text.AppendLine("ADD EXPRESSION: "+ComposerExpression.Describe(after,span));foreach(string warning in ScoreComposer.Validate(after))text.AppendLine(warning);return text.ToString();}
    static string DescribeBar(ComposerBar b){if(AppLocale.Language=="zh-CN")return ChineseComposerReadout.DescribeBar(b);if(AppLocale.Language=="it-IT")return ItalianComposerReadout.DescribeBar(b);return "meter "+(b.Numerator==0?"inherited":b.Numerator.ToString())+"/"+(b.Denominator==0?"inherited":b.Denominator.ToString())+", tempo "+(b.Tempo==0?"inherited":b.Tempo.ToString())+", key signature "+(b.KeyFifths.HasValue?ComposerDialogs.KeyNames()[b.KeyFifths.Value+7]:"inherited")+(b.RepeatStart?", start repeat":"")+(b.RepeatEnd?", end repeat, "+b.RepeatCount+" plays":"")+(String.IsNullOrEmpty(b.Words)?"":"; "+b.Words);}
    static ComposerEvent AfterLastAdded(ComposerDocument before,ComposerDocument after){var last=after.Events.LastOrDefault(e=>!before.Events.Any(old=>old.Id==e.Id));if(last==null)return null;var next=ComposerJson.Clone(last);long end=ScoreComposer.Start(after,last,ScoreComposer.Starts(after))+ScoreComposer.Duration(last.Duration,last.TupletActual,last.TupletNormal);if(end==ScoreComposer.Starts(after).Last()){next.Measure=after.Settings.Measures+1;next.Beat=1;}else{int m;decimal b;ScoreComposer.Locate(after,end,out m,out b);next.Measure=m;next.Beat=b;}return next;}
    void RebasePianoEntryDraft(){
        if(EntryDraft==null)return;
        var starts=ScoreComposer.Starts(score);
        var cursors=new List<ComposerEntryCursor>();
        foreach(var lane in score.Events.Where(e=>score.Parts.Any(p=>p.Id==e.PartId&&p.Kind=="Piano")).GroupBy(e=>e.PartId+"|"+e.Staff+"|"+e.Voice)){
            var latest=lane.OrderByDescending(e=>ScoreComposer.Start(score,e,starts)+ScoreComposer.Duration(e.Duration,e.TupletActual,e.TupletNormal)).First();
            long end=ScoreComposer.Start(score,latest,starts)+ScoreComposer.Duration(latest.Duration,latest.TupletActual,latest.TupletNormal);
            int measureNumber;decimal beatNumber;
            if(end==starts.Last()){measureNumber=score.Settings.Measures+1;beatNumber=1;}
            else ScoreComposer.Locate(score,end,out measureNumber,out beatNumber);
            if(measureNumber<=500)cursors.Add(new ComposerEntryCursor{PartId=latest.PartId,Staff=latest.Staff,Voice=latest.Voice,Measure=measureNumber,Beat=beatNumber});
        }
        EntryDraft.PianoCursors=cursors;
    }
    void ApplyProposal(){Stop();ScoreComposer.Require(candidate!=null&&proposalBase==ComposerJson.Write(score),"The score changed after preview. Create a fresh preview.");undo.Push(ComposerJson.Clone(score));if(undo.Count>50){var keep=undo.Take(50).Reverse().ToArray();undo.Clear();foreach(var item in keep)undo.Push(item);}redo.Clear();var continueAt=candidateUsesEntry&&EntryDraft!=null?EntryDraft.Current:(candidateUsesDescription||candidateUsesBraille)?AfterLastAdded(score,candidate):null;bool fromBraille=candidateUsesBraille;if(fromBraille)brailleDraft="";if(candidateUsesDescription){refreshing=true;request.Clear();refreshing=false;}score=candidate;if(candidateUsesEntry&&EntryDraft!=null)EntryDraft.Notes.Clear();RebasePianoEntryDraft();candidate=null;dirty=true;clarificationContext="";composerQuestion="";composerReply.Clear();ClearProposal("Changes applied. Undo remains available.");RefreshScore();tabs.SelectedIndex=0;events.Focus();if(events.Items.Count>0)events.SelectedIndex=events.Items.Count-1;if(continueAt!=null){part.SelectedIndex=score.Parts.FindIndex(p=>p.Id==continueAt.PartId);measure.Value=Math.Max(1,Math.Min(500,continueAt.Measure));beat.Text=continueAt.Beat.ToString(CultureInfo.InvariantCulture);staff.SelectedIndex=Math.Min(staff.Items.Count-1,continueAt.Staff-1);voice.SelectedIndex=continueAt.Voice-1;duration.SelectedItem=continueAt.Duration;status.Text="Notes applied. Next note: "+ComposerEntrySession.Position(score,Context())+(fromBraille?". Ctrl+K, type Braille, then Down Arrow and Enter to continue.":". Ctrl+E continues entry.");}}    void ClearProposal(string message){candidateUsesEntry=candidateUsesDescription=candidateUsesBraille=false;candidate=null;proposalBase="";apply.Enabled=discard.Enabled=false;if(message.Length>0)status.Text=message;}
    void EditSelected(){ScoreComposer.Require(Selected()!=null,"Select an event to edit.");Preview(ComposerDialogs.Event(this,score,Context(),Selected()));}
    void DeleteSelected(){ScoreComposer.Require(Selected()!=null,"Select an event to delete.");Preview(new ComposerProposal{Explanation="Delete the selected event. The unfilled time becomes a rest.",Actions=new List<ComposerAction>{new ComposerAction{Op="delete",Id=Selected().Id}}});}
    void RemovePart(){Preview(new ComposerProposal{Explanation="Remove this part and all of its musical events.",Actions=new List<ComposerAction>{new ComposerAction{Op="remove_part",PartId=SelectedPart().Id}}});}
    void Undo(){ScoreComposer.Require(undo.Count>0,"No applied change to undo.");redo.Push(ComposerJson.Clone(score));score=undo.Pop();RebasePianoEntryDraft();dirty=true;ClearProposal(Loc.T("Undid the last applied change."));RefreshScore();}
    void Redo(){ScoreComposer.Require(redo.Count>0,"No change to redo.");undo.Push(ComposerJson.Clone(score));if(undo.Count>50){var keep=undo.Take(50).Reverse().ToArray();undo.Clear();foreach(var item in keep)undo.Push(item);}score=redo.Pop();RebasePianoEntryDraft();dirty=true;ClearProposal(Loc.T("Redid the last change."));RefreshScore();}    public void StartNewScore(){Try(NewScore);}
    bool openedImport;
    public bool OpenCompositionCopy(ComposerDocument imported)
    {
        if(!CanLeave())return false;
        Stop();openedImport=true;score=imported;path="";EntryDraft=null;brailleDraft="";brailleAscii=false;ResetComposerConversation();
        dirty=true;undo.Clear();redo.Clear();request.Clear();
        ClearProposal(Loc.T("Editable copy open. Ctrl+S saves a separate score project. Ctrl+2 returns to the original reading."));
        RefreshScore();part.SelectedIndex=0;measure.Value=1;staff.SelectedIndex=voice.SelectedIndex=0;beat.Text="1";
        tabs.SelectedIndex=0;events.Focus();
        return true;
    }
    void NewScore(){if(!CanLeave())return;using(var choose=new ComposerFields("Create a new score","Create score")){var title=choose.TextField("Title","Untitled score");var template=choose.Choice("Parts",ComposerInstruments.Templates,"Piano");var beats=choose.Number("Time signature: beats per measure",4,1,32);beats.AccessibleDescription="Top number of the time signature. For 4/4, choose 4.";var unit=choose.Choice("Time signature: beat unit",new[]{"1","2","4","8","16","32"},"4");unit.AccessibleDescription="Bottom number of the time signature. Choose 4 for quarter-note beats, as in 4/4; choose 8 for eighth-note beats, as in 6/8.";var key=choose.Choice("Key signature",ComposerDialogs.KeyNames(),ComposerDialogs.KeyNames()[7]);key.AccessibleDescription="Choose the written sharps or flats. No sharps or flats means C major or A minor.";choose.Shown+=delegate{template.Focus();};choose.Accept=delegate{return !String.IsNullOrWhiteSpace(title.Text);};if(choose.ShowDialog(this)!=DialogResult.OK)return;score=new ComposerDocument();score.Settings.Title=title.Text.Trim();score.Settings.Numerator=(int)beats.Value;score.Settings.Denominator=Int32.Parse(unit.Text,CultureInfo.InvariantCulture);score.Settings.KeyFifths=key.SelectedIndex-7;score.Parts.Clear();score.Parts=ComposerInstruments.Template(template.SelectedIndex);path="";EntryDraft=null;brailleDraft="";brailleAscii=false;ResetComposerConversation();dirty=true;undo.Clear();redo.Clear();ClearProposal(Loc.T("New score created: ")+score.Settings.Numerator+"/"+score.Settings.Denominator+", "+ComposerDialogs.KeyNames()[score.Settings.KeyFifths+7]+Loc.T(". Ctrl+Shift+T changes time and key later; Score settings holds tempo and length."));RefreshScore();playTo.Value=score.Settings.Measures;part.SelectedIndex=0;measure.Value=1;staff.SelectedIndex=voice.SelectedIndex=0;beat.Text="1";tabs.SelectedIndex=1;request.Clear();request.Focus();}}
    bool CanLeave(){if(!dirty)return true;var result=MessageBox.Show(this,Loc.T("Save your score project before leaving?"), Loc.T("Unsaved score"),MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);if(result==DialogResult.Cancel)return false;if(result==DialogResult.Yes){Save();return !dirty;}return true;}    void OpenFile()
    {
        var reader=ScoreWindowNavigation.Reader(this);
        if(reader==null)reader=Application.OpenForms.OfType<ReaderForm>().FirstOrDefault();
        if(reader==null){reader=new ReaderForm();reader.Show();Owner=reader;}
        reader.QueueFilePicker(this);
    }
    internal bool TryOpenSavedProject(string file)
    {
        if(!CanLeave())return false;
        LoadSavedProject(file);
        return true;
    }
    internal void LoadSavedProject(string file){
        ComposerWorkspace restored;var loaded=ComposerWorkspaceStore.Read(file,out restored);score=loaded;EntryDraft=null;brailleDraft=restored==null?"":restored.BrailleDraft??"";brailleAscii=restored!=null&&restored.BrailleAscii;
        path=Path.GetExtension(file).Equals(".speaktabscore",StringComparison.OrdinalIgnoreCase)?file:"";
        undo.Clear();redo.Clear();ClearProposal("");RefreshScore();refreshing=true;request.Text=restored==null?"":restored.Description;clarificationContext=restored==null?"":restored.Clarification??"";
        if(restored!=null){EntryDraft=restored.Entry;var c=restored.Context;if(c!=null&&score.Parts.Any(p=>p.Id==c.PartId)){
            part.SelectedIndex=score.Parts.FindIndex(p=>p.Id==c.PartId);RefreshEntryStaff();measure.Value=Math.Max(1,Math.Min(500,c.Measure));
            staff.SelectedIndex=Math.Max(0,Math.Min(staff.Items.Count-1,c.Staff-1));voice.SelectedIndex=Math.Max(0,Math.Min(7,c.Voice-1));
            beat.Text=String.IsNullOrEmpty(restored.EntryBeatText)?c.Beat.ToString(CultureInfo.InvariantCulture):restored.EntryBeatText;duration.SelectedItem=c.Duration;
        }
        candidate=restored.Review;candidateUsesEntry=restored.ReviewUsesEntry;candidateUsesDescription=restored.ReviewUsesDescription;candidateUsesBraille=restored.ReviewUsesBraille;
        if(candidate!=null){proposalBase=ComposerJson.Write(score);review.Text=Difference(score,candidate,"Restored changes waiting for review.");apply.Enabled=discard.Enabled=true;}}
        RestoreComposerConversation(restored);refreshing=false;dirty=false;tabs.SelectedIndex=candidate!=null?2:1;
        status.Text=EntryDraft!=null?Loc.T("Project and unfinished notes reopened. Ctrl+E continues your note entry."):request.Text.Length>0?Loc.T("Project reopened with your unfinished description. Continue on Enter music."):Loc.T("Project reopened. Choose Enter music or Ctrl+E to continue.");if(composerQuestion.Length>0){Loc.SetText(status,"ChatGPT question and unfinished reply restored. F6 reads the question; F5 answers it. Enter sends your reply.");}
    }

    void Save(){if(String.IsNullOrEmpty(path)){SaveAs();return;}ComposerWorkspaceStore.Save(path,score,Workspace());dirty=false;RefreshScore();status.Text=Loc.T("Saved project, description and unfinished entry: ")+path;}
    internal SaveFileDialog ComposerSaveAsDialog(){return new SaveFileDialog{Title=Loc.T("Save score as"),Filter="Editable SpeakTab project (*.speaktabscore)|*.speaktabscore|MusicXML score (*.musicxml)|*.musicxml|Guitar Pro score (*.gp)|*.gp|MIDI playback (*.mid)|*.mid",FilterIndex=1,FileName=SafeName(score.Settings.Title),AddExtension=true,OverwritePrompt=true};}
    static string SaveAsPath(SaveFileDialog d)
    {
        string[] extensions={".speaktabscore",".musicxml",".gp",".mid"};
        ScoreComposer.Require(d.FilterIndex>=1&&d.FilterIndex<=extensions.Length,"Choose a supported Save as type.");
        string expected=extensions[d.FilterIndex-1],selected=d.FileName;
        return selected.EndsWith(expected,StringComparison.OrdinalIgnoreCase)?selected:Path.ChangeExtension(selected,expected);
    }
    void SaveAs()
    {
        using(var d=ComposerSaveAsDialog())
        {
            if(d.ShowDialog(this)!=DialogResult.OK)return;
            string destination=SaveAsPath(d);
            if(!String.Equals(destination,d.FileName,StringComparison.OrdinalIgnoreCase)&&File.Exists(destination)&&
                MessageBox.Show(this,Loc.T("Replace the existing file?")+"\r\n"+destination,Loc.T("Save as"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            switch(d.FilterIndex)
            {
                case 1:ComposerWorkspaceStore.Save(destination,score,Workspace());path=destination;dirty=false;RefreshScore();status.Text=Loc.T("Saved editable project, description and unfinished entry: ")+path;break;
                case 2:if(!ConfirmAppliedExport("Save as MusicXML"))return;ExportMusicXmlTo(destination);break;
                case 3:if(!ConfirmAppliedExport("Save as Guitar Pro"))return;ExportGuitarProTo(destination);break;
                case 4:ExportCompositionMidiTo(destination);break;
            }
        }
    }
    bool ConfirmAppliedExport(string title){bool waiting=candidate!=null||!String.IsNullOrWhiteSpace(request.Text)||EntryDraft!=null&&(EntryDraft.Notes.Count>0||!String.IsNullOrWhiteSpace(EntryDraft.PitchText));return !waiting||MessageBox.Show(this,Loc.T("Some entry is still waiting for review or Apply. Export the already-applied score only? Choose No to return and finish those notes first."),title,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;}
    void ExportMusicXmlTo(string destination){string xml=ComposerMusicXml.Export(score);ComposerMusicXml.AtomicWrite(destination,xml);status.Text=Loc.T("Exported applied music to ")+destination+Loc.T(". The editable project and unfinished entry remain separate.");}
    void Export(){if(!ConfirmAppliedExport(Loc.T("Export MusicXML")))return;using(var d=new SaveFileDialog{Title=Loc.T("Export all parts as MusicXML"),Filter="MusicXML score|*.musicxml",DefaultExt="musicxml",FileName=SafeName(score.Settings.Title)+".musicxml",OverwritePrompt=true}){if(d.ShowDialog(this)!=DialogResult.OK)return;ExportMusicXmlTo(d.FileName);}}    static string SafeName(string name){foreach(char c in Path.GetInvalidFileNameChars())name=name.Replace(c,'_');return name.Trim().Length==0?"New score":name.Trim();}
    void RefreshWrittenText(){
        var text=new StringBuilder();text.AppendLine(score.Settings.Title);text.AppendLine(AppLocale.Language=="it-IT"
            ?"Musica inserita. Le modifiche proposte restano separate finché non scegli Applica."
            :"Added music. Proposed changes appear separately until you choose Apply.");
        foreach(var part in score.Parts){text.AppendLine("\r\n"+(AppLocale.Language=="zh-CN"?"声部：":AppLocale.Language=="it-IT"?"Parte: ":"Part: ")+part.Name+" — "+(AppLocale.Language=="zh-CN"?ChineseComposerReadout.PartKind(part.Kind):AppLocale.Language=="it-IT"?ItalianComposerReadout.PartKind(part.Kind):part.Kind));foreach(var ev in score.Events.Where(x=>x.PartId==part.Id).OrderBy(x=>x.Measure).ThenBy(x=>x.Beat))text.AppendLine(ScoreComposer.Describe(score,ev));}
        foreach(var bar in score.Bars.OrderBy(b=>b.Number))text.AppendLine((AppLocale.Language=="it-IT"?"Battuta ":"Measure ")+bar.Number+": "+DescribeBar(bar));
        foreach(var span in score.Spans)text.AppendLine(ComposerExpression.Describe(score,span));
        if(score.Events.Count==0)text.AppendLine(AppLocale.Language=="it-IT"
            ?"Non sono state ancora aggiunte note o pause.":"No notes or rests have been added yet.");
        int position=writtenMusic.SelectionStart;writtenMusic.Text=text.ToString();writtenMusic.Select(Math.Min(position,writtenMusic.TextLength),0);
    }
    private bool practiceReaderOpened;

    internal void BeginPracticeScore(string lesson, int template)
    {
        practiceReaderOpened = false;
        score.Settings.Title = "Practice - " + lesson;
        score.Parts = ComposerInstruments.Template(template);
        RefreshScore();
    }

    internal void OpenPracticeTask(string task)
    {
        if (task == "compose")
        {
            tabs.SelectedIndex = 1;
            request.Focus();
        }
        else if (task == "expression")
            Try(() => Preview(ComposerDialogs.Expression(this, score, Context())));
        else if (task == "score")
        {
            tabs.SelectedIndex = 0;
            if (events.SelectedIndex < 0 && events.Items.Count == 1) events.SelectedIndex = 0;
            events.Focus();
        }
        else if (task == "reader")
        {
            ScoreComposer.Require(score.Events.Count > 0, "Apply the practice notes before opening the Reader preview.");
            ReadScore();
        }
    }
    internal string PracticeCheckFeedback()
    {
        if(candidate!=null)return "Your changes are waiting in Review changes. Tab to Apply reviewed changes and press Space or Enter. Ctrl+Shift+Enter also applies.";
        if(score.Events.Count==0)return "The practice score has no applied notes yet.";
        var events=score.Events.OrderBy(item=>item.Measure).ThenBy(item=>item.Beat).Take(4)
            .Select(item=>ScoreComposer.Describe(score,item));
        return "Applied in this practice score: "+String.Join(" ",events)+(score.Events.Count>4?" There are more events.":"");
    }

    internal bool CheckPracticeTask(string check)
    {
        var marked = check == "markedNotes" || check == "deletedNote" ? PracticeNote(1, "quarter", "C4") : null;
        switch (check)
        {
            case "markedNotes":
                return score.Events.Count == 2 && marked != null && marked.Dynamic == "p" &&
                    PracticeNote(2, "quarter", "D4") != null;
            case "crescendo":
                return score.Spans.Any(s => s.Kind == "crescendo" && s.StartMeasure == 1 && s.EndMeasure == 1 &&
                    s.StartBeat == 1 && s.EndBeat == 2 && s.FromDynamic == "p" && s.ToDynamic == "f");
            case "deletedNote":
                return score.Events.Count == 1 && marked != null && marked.Dynamic == "p";
            case "reader": return practiceReaderOpened;
            case "pianoNote":
            case "harpNote": return score.Events.Count == 1 && PracticeNote(1, "quarter", "C4") != null;
            case "empty": return score.Events.Count == 0 && candidate == null;
            case "fractionalPiano": return CheckFractionalPiano();
            case "guitarStrum":
                var down = score.Events.SingleOrDefault(e => e.Measure == 1 && e.Beat == 1 && e.Stroke == "down");
                var up = score.Events.SingleOrDefault(e => e.Measure == 1 && e.Beat == 3.5m && e.Stroke == "up");
                return score.Events.All(PracticeGChord) && down != null && up != null &&
                    score.Events.Sum(e => ScoreComposer.Duration(e.Duration)) == 4 * ScoreComposer.Quarter;
            case "harmonic":
                var harmonic = PracticeNote(1, "quarter", "E5");
                return score.Events.Count == 1 && harmonic != null && harmonic.Pitches.Any(p =>
                    p.String == 1 && p.Fret == 0 && p.Harmonic == "natural" && p.HarmonicTouch == 12);
            case "hammerOn":
                var first = PracticeNote(1, "eighth", "G4");
                var second = PracticeNote(1.5m, "eighth", "A4");
                return score.Events.Count == 2 && first != null && second != null && second.Legato == "hammer-on" &&
                    first.Pitches[0].String == 1 && first.Pitches[0].Fret == 3 &&
                    second.Pitches[0].String == 1 && second.Pitches[0].Fret == 5;
            case "sungWord":
                var sung = PracticeNote(1, "quarter", "C4");
                return score.Events.Count == 1 && sung != null && sung.Dynamic == "mf" && sung.Lyrics.Any(l => l.Text == "blue");
            case "vibrato":
                var vibrato = PracticeNote(1, "half", "C4");
                return score.Events.Count == 1 && vibrato != null && vibrato.Gesture == "wide vibrato";
            case "bowNote": return score.Events.Count == 1 && PracticeNote(1, "quarter", "A4") != null;
            case "bowMarked":
                var bowed = PracticeNote(1, "quarter", "A4");
                return score.Events.Count == 1 && bowed != null && bowed.Bow == "down";
            case "harpMarked":
                var harp = PracticeNote(1, "quarter", "C4");
                return score.Events.Count == 1 && harp != null && harp.HarpPedals == "D0 C0 B-1 E0 F1 G0 A0";
            case "drumHits":
                return score.Events.Count == 2 && score.Events.Any(e => PracticeDrums(e, 1, 36, 42)) &&
                    score.Events.Any(e => PracticeDrums(e, 2, 38));
            case "timpani":
                return score.Events.Count == 2 && PracticeNote(1, "quarter", "D2") != null &&
                    PracticeNote(2, "quarter", "A2") != null;
            default: return false;
        }
    }
    private ComposerEvent PracticeNote(decimal beat, string length, string pitch)
    {
        return score.Events.FirstOrDefault(e => e.Measure == 1 && e.Beat == beat && e.Staff == 1 && e.Voice == 1 &&
            ScoreComposer.Duration(e.Duration, e.TupletActual, e.TupletNormal) == ScoreComposer.Duration(length) &&
            e.Pitches.Count == 1 && e.Pitches[0].PercussionKey < 0 && ScoreComposer.SamePitch(e.Pitches[0].Name, pitch));
    }

    private bool CheckFractionalPiano()
    {
        var bass = score.Events.Where(e => e.Staff == 2).ToArray();
        var chord = score.Events.Where(e => e.Staff == 1 && e.Beat < 2.5m).ToArray();
        var last = PracticeNote(2.5m, "eighth", "E4");
        return score.Events.All(e => e.Measure == 1 && e.Voice == 1) && last != null &&
            score.Events.Count == bass.Length + chord.Length + 1 && bass.Length == 1 &&
            bass[0].Beat == 1 && bass[0].Duration == "whole" && bass[0].Pitches.Count == 1 && ScoreComposer.SamePitch(bass[0].Pitches[0].Name, "C3") &&
            chord.Any(e => e.Beat == 1) &&
            chord.All(e => e.Pitches.Count == 3 && new[] {"C4", "E4", "G4"}.All(name =>
                e.Pitches.Any(p => ScoreComposer.SamePitch(p.Name, name)))) &&
            chord.Sum(e => ScoreComposer.Duration(e.Duration, e.TupletActual, e.TupletNormal)) == 3 * ScoreComposer.Quarter / 2;
    }

    private static bool PracticeGChord(ComposerEvent e)
    {
        int[] frets = {3, 3, 0, 0, 2, 3};
        return e.Measure == 1 && e.Staff == 1 && e.Voice == 1 &&
            e.Pitches.OrderBy(p => p.String).Select(p => p.Fret).SequenceEqual(frets);
    }

    private static bool PracticeDrums(ComposerEvent e, decimal beat, params int[] keys)
    {
        return e.Measure == 1 && e.Beat == beat && e.Duration == "quarter" && e.Staff == 1 && e.Voice == 1 &&
            e.Pitches.Select(p => p.PercussionKey).OrderBy(n => n).SequenceEqual(keys);
    }

    internal void DiscardPracticeCopy()
    {
        dirty = false;
        Close();
    }
    void ReadAddedText(){tabs.SelectedTab=writtenMusic.Parent as TabPage;writtenMusic.Focus();}
    void ReadScore()
    {
        string musicXml=ComposerMusicXml.Export(score);
        if(scorePreview!=null)
        {
            if(previewMusicXml!=musicXml)
            {
                scorePreview.Close();
                if(scorePreview!=null){status.Text="The earlier Reader view is still open and does not include the newly added notes. Finish or save its changes, close it, then choose Read score in SpeakTab again.";status.Focus();return;}
            }
            else {scorePreview.ActivateScoreReading();return;}
        }
        string folder=Path.Combine(Path.GetTempPath(),"SpeakTabComposer",Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        string xml=Path.Combine(folder,"Authored score.musicxml");
        File.WriteAllText(xml,musicXml,new UTF8Encoding(false));
        var reader=new ReaderForm{ShowInTaskbar=true};
        if(!reader.OpenComposerPreview(xml))
        {
            reader.Dispose();
            throw new InvalidOperationException("The Reader could not open this composition.");
        }
        scorePreview=reader;
        previewMusicXml=musicXml;
        reader.Text=(Loc.IsChinese?"读谱器中的作曲 — ":"Composition in Reader — ")+reader.Text;
        reader.Shown+=delegate{practiceReaderOpened=true;reader.ActivateScoreReading();};
        reader.FormClosed+=delegate
        {
            scorePreview=null;
            previewMusicXml=null;
            if(IsDisposed||closing)return;
            status.Text=Loc.T("Returned from the Reader. Your composing project remains open.");
            Activate();
        };
        reader.Show();
    }

    void ShowComposerCommands()
    {
        var commands=new Dictionary<string,Action>
        {
            {"Choose notes and rhythm (Ctrl+E) — note, chord, rest, tie, dynamic, articulation",ChooseNotes},
            {"Braille music — compose or learn",OpenBrailleMusic},
            {"Score settings — meter, key, tempo and length",()=>Preview(ComposerDialogs.Settings(this,score))},
            {"Add part — instrument or singer",()=>Preview(ComposerDialogs.Part(this,score,null))},
            {"Part settings — selected instrument or singer",()=>Preview(ComposerDialogs.Part(this,score,SelectedPart()))},
            {"Remove part — selected instrument or singer",RemovePart},
            {"Measure tools — insert, delete, copy or set directions",()=>Preview(ComposerDialogs.Measures(this,score,Context()))},
            {"Add guitar harmonic",()=>Preview(ComposerHarmonics.Entry(this,score,Context()))},
            {"Guitar or ukulele pattern",()=>Preview(ComposerDialogs.Pattern(this,score,Context()))},
            {"String or harp markings",()=>Preview(ComposerDialogs.InstrumentTools(this,score,Selected()))},
            {"Describe music to add or change (Ctrl+D) — type notes or markings",()=>OpenPracticeTask("compose")},
            {"Add crescendo — get louder",()=>Preview(ComposerDialogs.Expression(this,score,Context(),"crescendo"))},
            {"Add diminuendo — decrescendo, get softer",()=>Preview(ComposerDialogs.Expression(this,score,Context(),"diminuendo"))},
            {"Expression over passage — slur, pedal, edit or remove expression",()=>Preview(ComposerDialogs.Expression(this,score,Context()))},
            {"Edit selected event (Ctrl+Alt+E) — tie, dynamic, articulation, pitch, length",EditSelected},
            {"Lyrics at selected note (Ctrl+L)",()=>Preview(ComposerDialogs.Lyrics(this,score,Selected()))},
            {"Undo last applied score change (Ctrl+Z)",Undo},
            {"Redo last undone score change (Ctrl+Y)",Redo},
            {"Read score in SpeakTab (Ctrl+Alt+Enter) — navigate and play in Reader",ReadScore},
            {"How to compose — accepted words, shorthand and controls",FullHelp},
            {"Guided tutorials (Ctrl+Shift+H) — reading, composing and checked practice",ShowComposerTutorials}
        };
        Action selected=null;
        using(var palette=new ComposerFields("Composer commands","Open command"))
        {
            var search=palette.TextField("Search commands","");
            palette.Add("Keyboard help",new Label{Text="Type any words you remember. Press Down Arrow or Tab to reach the results. Use Up or Down to choose and Enter to open. Escape closes the list.",AutoSize=true,MaximumSize=new Size(450,0)});
            var results=palette.Add("Matching Composer commands",new ListBox{Height=245,HorizontalScrollbar=true});
            Action refresh=delegate
            {
                var words=search.Text.Split((char[])null,StringSplitOptions.RemoveEmptyEntries);
                results.BeginUpdate();
                results.Items.Clear();
                foreach(string name in commands.Keys.Where(name=>words.All(word=>name.IndexOf(word,StringComparison.OrdinalIgnoreCase)>=0)))
                    results.Items.Add(name);
                if(results.Items.Count==0)results.Items.Add("No matching commands");
                results.SelectedIndex=0;
                results.EndUpdate();
            };
            search.TextChanged+=delegate{refresh();};
            search.KeyDown+=(sender,args)=>{if(args.KeyCode==Keys.Down){results.Focus();args.SuppressKeyPress=true;}};
            palette.Accept=delegate{return commands.TryGetValue((string)results.SelectedItem,out selected);};
            palette.Shown+=delegate{search.Focus();};
            refresh();
            if(palette.ShowDialog(this)!=DialogResult.OK)return;
        }
        selected();
    }
    void InstallMenus()
    {
        var main=Owner as ReaderForm;if(main==null||main.MainMenuStrip==null||MainMenuStrip!=null)return;
        var menu=new MenuStrip();foreach(ToolStripItem source in main.MainMenuStrip.Items){var item=source as ToolStripMenuItem;if(item!=null)menu.Items.Add(CopyMenu(item));}
        var file=menu.Items.OfType<ToolStripMenuItem>().FirstOrDefault(item=>Loc.MenuOriginalText((ToolStripMenuItem)item.Tag).Replace("&","")=="File");
        if(file!=null)
        {
            var save=file.DropDownItems.OfType<ToolStripMenuItem>().FirstOrDefault(item=>Loc.MenuOriginalText((ToolStripMenuItem)item.Tag).Replace("&","").StartsWith("Save file",StringComparison.Ordinal));
            if(save!=null)
            {
                save.Text=Loc.T("&Save project...");
                Loc.SeedMenuOriginal(save,"&Save project...");
                save.AccessibleName="Save project, shortcut Ctrl+S";
                save.AccessibleDescription="Menu keys Alt F, then S. Save the editable composition and unfinished entry. Ctrl+S opens the same command.";
                save.ShortcutKeyDisplayString="Ctrl+S";
                var saveAs=new ToolStripMenuItem("Save as... (&X)"){
                    Name="ComposerSaveAs", ShortcutKeyDisplayString="Ctrl+Shift+S",
                    AccessibleName="Save as, shortcut Ctrl+Shift+S",
                    AccessibleDescription="Menu keys Alt F, then X. Choose editable project, MusicXML, Guitar Pro or MIDI in Save as type. Ctrl+Shift+S opens this command."
                };
                saveAs.Click+=delegate{Try(SaveAs);};Loc.SeedMenuOriginal(saveAs,"Save as... (&X)");file.DropDownItems.Insert(file.DropDownItems.IndexOf(save)+1,saveAs);
            }
        }
        MainMenuStrip=menu;Controls.Add(menu);menu.Dock=DockStyle.Top;Controls.SetChildIndex(menu,Controls.Count-1);
    }
    ToolStripMenuItem CopyMenu(ToolStripMenuItem source)
    {
        var item=new ToolStripMenuItem(source.Text){AccessibleName=source.AccessibleName,AccessibleDescription=source.AccessibleDescription,Name=source.Name,Tag=source,Enabled=source.Enabled,Checked=source.Checked};
        string direct=source.ShortcutKeys==Keys.None?source.ShortcutKeyDisplayString:new KeysConverter().ConvertToString(source.ShortcutKeys);
        if(source.ShortcutKeys!=Keys.None && !SameComposerShortcut(source))
        {
            // The menu action can still open a Reader tool, but its Reader key
            // does not run that action while focus is inside Composer.
            item.ShortcutKeyDisplayString="Reader: "+direct;
            item.AccessibleName=source.Text.Replace("&","")+", Reader shortcut "+direct;
        }
        else item.ShortcutKeyDisplayString=direct;
        var fileCommands=source.DropDown as FileCommandDropDown;if(fileCommands!=null)item.DropDown=fileCommands.ForComposer(ExportCompositionMidi);
        var legacy=source.DropDown as LegacyMenuDropDown;if(legacy!=null)item.DropDown=legacy.CopyAliases();
        if(source.DropDown is SettingsGroupDropDown)item.DropDown=new SettingsGroupDropDown(item);
        bool fileMenu=source.Text.Replace("&","")=="File";
        bool navigateMenu=source.Text.Replace("&","")=="Navigate";
        foreach(ToolStripItem child in source.DropDownItems)
        {
            var nested=child as ToolStripMenuItem;
            if(nested!=null)
            {
                string name=nested.Text.Replace("&","");
                // These Reader actions have no useful Composer action. In particular,
                // Ctrl+Alt+E edits the selected Composer event in this window.
                if(fileMenu && name.StartsWith("Edit as composition",StringComparison.Ordinal))continue;
                if(navigateMenu && name.StartsWith("Return to open Composer",StringComparison.Ordinal))continue;
                item.DropDownItems.Add(CopyMenu(nested));
            }
            else if(child is ToolStripSeparator)item.DropDownItems.Add(new ToolStripSeparator());
        }
        if(item.DropDownItems.Count==0)item.Click+=delegate
        {
            var key=source.ShortcutKeys;
            if(source.Text.Replace("&","")=="Guided tutorials...")ShowComposerTutorials();
            else if(source.Text.Replace("&","").StartsWith("Braille music course",StringComparison.Ordinal))BrailleMusicForm.ShowExercises(this);
            else if(key==(Keys.Control|Keys.O))OpenFile();
            else if(source.Name=="FileExport")ChooseCompositionExport();
            else if(key==(Keys.Control|Keys.P)){var play=PlayAsync(false);}
            else if(key==(Keys.Control|Keys.S))Try(Save);
            else if(key==Keys.F5)AnswerComposerQuestion();
            else if(key==Keys.F6)ReadComposerReply();
            else if(key==Keys.F4){FocusComposerChatOptions();var load=ConnectModelsAsync();}
            else if(key==(Keys.Control|Keys.Alt|Keys.M))FocusComposerChatOptions();
            else if(source.Text.Replace("&","").StartsWith("New score"))Try(NewScore);
            else if(source.Text.Replace("&","").StartsWith(NativeMidiExport.Command,StringComparison.Ordinal))ExportCompositionMidi();
            else if(source.Text.Replace("&","")=="Exit")Close();
            else source.PerformClick();
        };
        item.DropDownOpening+=delegate{foreach(var target in item.DropDownItems.OfType<ToolStripMenuItem>()){var original=target.Tag as ToolStripMenuItem;if(original!=null){target.Enabled=original.Enabled;target.Checked=original.Checked;}}};
        return item;
    }
    static bool SameComposerShortcut(ToolStripMenuItem source)
    {
        string name=source.Text.Replace("&","");
        Keys key=source.ShortcutKeys;
        return key==(Keys.Control|Keys.O)&&name.StartsWith("Open file",StringComparison.Ordinal)
            || key==(Keys.Control|Keys.S)&&(name.StartsWith("Save reading",StringComparison.Ordinal)||name.StartsWith("Save file",StringComparison.Ordinal))
            || key==(Keys.Control|Keys.Shift|Keys.N)&&name.StartsWith("New score",StringComparison.Ordinal)
            || key==(Keys.Control|Keys.P)&&name.StartsWith("Play or pause",StringComparison.Ordinal)
            || key==(Keys.Control|Keys.Shift|Keys.H)&&name.StartsWith("Guided tutorials",StringComparison.Ordinal)
            || key==(Keys.Control|Keys.D2)&&name.StartsWith("Beats and chords",StringComparison.Ordinal)
            || key==Keys.F1&&name.StartsWith("Help for focused control",StringComparison.Ordinal)
            || key==Keys.F4||key==Keys.F5||key==Keys.F6
            || key==(Keys.Control|Keys.Alt|Keys.M)
            || key==(Keys.Alt|Keys.F4)&&name=="Exit";
    }
    void MainMenu(){if(MainMenuStrip!=null){MainMenuStrip.Focus();if(MainMenuStrip.Items.Count>0)MainMenuStrip.Items[0].Select();return;}var main=Owner as ReaderForm;if(main==null){status.Text=Loc.T("The Composer menu is available when this window is opened from SpeakTab.");return;}main.Activate();if(main.MainMenuStrip!=null){main.MainMenuStrip.Focus();if(main.MainMenuStrip.Items.Count>0)main.MainMenuStrip.Items[0].Select();}}
    async Task ConnectModelsAsync(){if(pending!=null)return;if(!connection.IsConnected){pending=new CancellationTokenSource(TimeSpan.FromMinutes(5));status.Text=Loc.T("Complete ChatGPT sign-in in your browser, then return here. Your composition is kept.");try{await connection.SignInAsync(pending.Token);}catch(Exception e){if(!closing)status.Text=e.GetBaseException().Message;return;}finally{pending.Dispose();pending=null;}}if(!closing){await ModelsAsync();if(model.Items.Count>0)model.Focus();else status.Focus();}}
    async Task ModelsAsync(){if(pending!=null)return;pending=new CancellationTokenSource(TimeSpan.FromMinutes(1));Loc.SetText(status,"Loading models available on the saved ChatGPT connection.");try{var models=await connection.ListModelsAsync(pending.Token);if(closing)return;model.Items.Clear();foreach(var m in models)model.Items.Add(m);if(model.Items.Count>0){model.SelectedIndex=0;Loc.SetText(status,"Models loaded. Choose a model with Ctrl+Alt+M, then Interpret with ChatGPT. No music has been sent.");}else Loc.SetText(status,"Your connection returned no models. Press F4 to try again, or reconnect ChatGPT from the SpeakTab menu (F10). Your composition is kept.");}catch(Exception e){if(!closing)status.Text=e.GetBaseException().Message+Loc.T(" Press F4 here to connect or load models. Your composition is kept.");}finally{pending.Dispose();pending=null;}}    async Task InterpretAsync(){await InterpretComposerAsync(composerQuestion.Length>0);}

    public static byte[] Render(ComposerDocument document,int from,int to,CancellationToken token){return Render(document,from,to,token,"");}
    public static byte[] Render(ComposerDocument document,int from,int to,CancellationToken token,string partId){token.ThrowIfCancellationRequested();var plan=ComposerPlayback.Plan(document,from,to,partId);ScoreComposer.Require(plan.Sounds.Count>0,"This selection contains only rests.");return MultiInstrumentPlayback.Render(plan,new BeatChart(),token,stereo:true);}
    async Task PlayAsync(bool proposed){StopDictation();audio.Stop();playing=false;if(pending!=null){Loc.SetText(status,"Stop the current interpretation or playback preparation first.");return;}try{ScoreComposer.Require(!proposed||candidate!=null,"Preview a valid proposal first.");var toPlay=ComposerJson.Clone(proposed?candidate:score);int from=(int)playFrom.Value,to=Math.Min((int)playTo.Value,toPlay.Settings.Measures);pending=new CancellationTokenSource();status.Text=proposed?Loc.T("Preparing the proposed score; changes are still not applied."):Loc.T("Preparing the selected score measures.");string selectedPart=playPart.SelectedIndex>0&&playPart.SelectedIndex<=score.Parts.Count?score.Parts[playPart.SelectedIndex-1].Id:"";byte[] wave=await Task.Run(()=>Render(toPlay,from,to,pending.Token,selectedPart));if(closing)return;pending.Token.ThrowIfCancellationRequested();audio.PlayWave(wave);playing=true;status.Text=proposed?Loc.T("Playing the proposal. Apply is still a separate action."):Loc.T("Playing the selected measures. Stop or Escape ends playback. Vocal sound is wordless; written lyrics remain in the score.");}catch(OperationCanceledException){if(!closing)Loc.SetText(status,"Playback preparation stopped.");}catch(Exception e){if(!closing)status.Text=e.GetBaseException().Message;}finally{if(pending!=null){pending.Dispose();pending=null;}}}
    void ToggleDictation(){
        if(dictation!=null){StopDictation();Loc.SetText(status,"Dictation stopped. Review the transcript, then preview or interpret it.");return;}
        ScoreComposer.Require(pending==null,"Finish or stop the current operation before dictating.");audio.Stop();playing=false;
        var info=SpeechRecognitionEngine.InstalledRecognizers().FirstOrDefault(r=>r.Culture.TwoLetterISOLanguageName=="en");ScoreComposer.Require(info!=null,"Local Windows English speech recognition is not installed. You can type, or use Windows+H in the entry box if Windows dictation is available.");
        var engine=new SpeechRecognitionEngine(info);dictation=engine;
        try{engine.LoadGrammar(new DictationGrammar());engine.EndSilenceTimeout=TimeSpan.FromMilliseconds(800);engine.EndSilenceTimeoutAmbiguous=TimeSpan.FromMilliseconds(1200);
            engine.SpeechRecognized+=delegate(object sender,SpeechRecognizedEventArgs e){string text=e.Result.Text;if(closing||!IsHandleCreated)return;try{BeginInvoke((MethodInvoker)delegate{if(dictation!=engine||closing)return;request.AppendText((request.Text.Length==0?"":" ")+text);status.Text=Loc.T("Listening. Check pitches, octaves and durations in the transcript.");});}catch(InvalidOperationException){}};
            engine.RecognizeCompleted+=delegate(object sender,RecognizeCompletedEventArgs e){if(closing||!IsHandleCreated)return;try{BeginInvoke((MethodInvoker)delegate{if(dictation!=engine)return;StopDictation();status.Text=e.Error==null?Loc.T("Dictation ended; transcript retained."):Loc.T("Dictation stopped: ")+e.Error.Message+Loc.T(". Transcript retained.");});}catch(InvalidOperationException){}};
            engine.SetInputToDefaultAudioDevice();engine.RecognizeAsync(RecognizeMode.Multiple);Loc.SetText(dictate,"Stop dictation");Loc.SetText(status,"Listening. Pause between phrases. Choose Stop dictation, review the words, then Preview or Interpret.");request.Focus();
        }catch{StopDictation();throw;}
    }
    void StopDictation(){var engine=dictation;dictation=null;Loc.SetText(dictate,"Start dictation");if(engine!=null){try{engine.RecognizeAsyncCancel();}catch(InvalidOperationException){}finally{engine.Dispose();}}}
    void Stop(){StopDictation();if(pending!=null)pending.Cancel();audio.Stop();playing=false;if(!closing)Loc.SetText(status,"Playback and dictation stopped; any pending interpretation is cancelling.");}
    void Closing(object sender,FormClosingEventArgs e){StopDictation();try{if(!CanLeave()){e.Cancel=true;return;}closing=true;if(pending!=null)pending.Cancel();}catch(Exception ex){e.Cancel=true;status.Text=ex.GetBaseException().Message;}}
    void ReportCurrentPage(){
        // page = display text (translated when zh-CN); key = English TabPage.Name,
        // which Loc.ApplyToForm never rewrites, so the branch below still matches
        // after the tab title is translated (fix4: "Score" -> "乐谱").
        string page=tabs.SelectedTab==null?"Composer":tabs.SelectedTab.Text;
        string key=tabs.SelectedTab==null?"":(tabs.SelectedTab.Name??"");
        if(key.Length==0)key=page;
        string guidance=key=="Score"?Loc.T("Applied score reading is first in the Tab order. Ctrl+Alt+G focuses it. Left and Right Arrow move through written positions; Up and Down Arrow choose simultaneous notes or staves; Ctrl+Page Up and Ctrl+Page Down move by measure. Enter edits the selected event. Ctrl+G chooses a measure. Ctrl+Shift+T opens Time and key signature. Tab twice from Applied score reading reaches Score tools. Ctrl+E opens note entry."):
            key=="Enter music"?Loc.T("Ctrl+E opens note selection. Ctrl+D focuses local music description; Tab once from Describe reaches Applied score reading on this page. Left and Right Arrow move through written positions; Ctrl+Page Up and Ctrl+Page Down move by measure. Ctrl+Alt+G opens the editable Score-page list. Ctrl+Enter previews the description and Ctrl+Shift+Enter applies it. From Describe, Shift+Tab reaches Starting position and options; Space opens the measure, beat, staff, rhythm line and default duration controls. Optional ChatGPT starts only with Alt+I."):
            key=="Review changes"?Loc.T("Read the proposed change. Ctrl+Shift+Enter applies it. Tab to Discard proposal and press Space to cancel."):
            key=="Written music text"?Loc.T("Read the applied score here, or press Ctrl+Alt+Enter for Reader. Ctrl+Alt+G returns to applied notes."):
            Loc.T("Optional ChatGPT conversation. F6 reads its latest question or reply; F5 focuses your reply. Ctrl+D returns to local music description.");
        status.Focus();status.SelectAll();status.Announce(page+Loc.T(" page. ")+guidance+Loc.T(" Ctrl+S saves the project. F11 repeats this help."));
    }
    void ReturnFromPageReport(){
        // Compare TabPage.Name (English, never translated), not Text: after the
        // fix4 tab-title translation Text is Chinese and the old comparison
        // would have missed every branch and always fallen through to request.
        string key=tabs.SelectedTab==null?"":(tabs.SelectedTab.Name??"");
        if(key.Length==0&&tabs.SelectedTab!=null)key=tabs.SelectedTab.Text;
        if(key=="Score")events.Focus();
        else if(key=="Review changes")review.Focus();
        else if(key=="Written music text")writtenMusic.Focus();
        else if(key=="ChatGPT conversation"&&composerReply.Visible)composerReply.Focus();
        else request.Focus();
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys key){
        if(key==Keys.F11){ReportCurrentPage();return true;}
        if(key==Keys.Enter&&status.Focused){ReturnFromPageReport();return true;}
        if(key==(Keys.Control|Keys.Shift|Keys.H)){ShowComposerTutorials();return true;}
        if(key==(Keys.Control|Keys.O)||key==(Keys.Control|Keys.Shift|Keys.O)){OpenFile();return true;}
        if(key==(Keys.Control|Keys.K)){Try(ShowComposerCommands);return true;}
        if(key==(Keys.Control|Keys.Shift|Keys.T)){Try(OpenTimeAndKey);return true;}
        if(key==(Keys.Control|Keys.Tab)||key==(Keys.Control|Keys.Shift|Keys.Tab))
        {
            int direction=(key&Keys.Shift)==Keys.Shift?-1:1;
            tabs.SelectedIndex=(tabs.SelectedIndex+direction+tabs.TabCount)%tabs.TabCount;
            tabs.Focus();
            return true;
        }
        if(key==(Keys.Control|Keys.Alt|Keys.Enter)){Try(ReadScore);return true;}
        if(key==(Keys.Control|Keys.D)){FocusDescription();return true;}
        if(key==(Keys.Alt|Keys.I)){EnsureComposerConversationVisible();var interpretation=InterpretAsync();return true;}
        if(key==(Keys.Control|Keys.Alt|Keys.G)){FocusScoreEvents();return true;}
        if(key==(Keys.Control|Keys.G)||key==(Keys.Control|Keys.M)){Try(GoToScoreMeasure);return true;}
        if(key==(Keys.Control|Keys.Alt|Keys.E)){Try(entryApplied.Focused?new Action(EditFromEntryReading):new Action(EditSelected));return true;}
        if(key==Keys.Enter&&events.Focused){Try(EditSelected);return true;}
        if(key==Keys.Enter&&entryApplied.Focused){Try(EditFromEntryReading);return true;}
        if(key==Keys.Delete&&events.Focused){Try(DeleteSelected);return true;}
        if(key==(Keys.Control|Keys.Shift|Keys.S)){Try(SaveAs);return true;}
        if(key==(Keys.Control|Keys.Alt|Keys.R)){ReadAddedText();return true;}if(key==(Keys.Control|Keys.D2)&&ScoreWindowNavigation.Return(this))return true;if(key==Keys.F5){AnswerComposerQuestion();return true;}if(key==Keys.F6){ReadComposerReply();return true;}if(key==Keys.Enter&&composerReply.ContainsFocus){var send=InterpretComposerAsync(true);return true;}if(key==Keys.F10){MainMenu();return true;}if(key==Keys.F4){FocusComposerChatOptions();var load=ConnectModelsAsync();return true;}if(key==(Keys.Control|Keys.Alt|Keys.M)){FocusComposerChatOptions();return true;}if(key==(Keys.Control|Keys.L)){try{Preview(ComposerDialogs.Lyrics(this,score,Selected()));}catch(Exception e){MessageBox.Show(this,e.GetBaseException().Message,Loc.T("Lyrics"),MessageBoxButtons.OK,MessageBoxIcon.Information);}return true;}if(key==Keys.F1){Help();return true;}if(key==(Keys.Control|Keys.Shift|Keys.N)){Try(NewScore);return true;}if(key==(Keys.Control|Keys.E)){Try(ChooseNotes);return true;}if(key==(Keys.Control|Keys.S)){Try(Save);return true;}if(key==(Keys.Control|Keys.Enter)){Try(PreviewDirect);return true;}if(key==(Keys.Control|Keys.Shift|Keys.Enter)){Try(ApplyProposal);return true;}if(key==(Keys.Control|Keys.P)){var unused=PlayAsync(false);return true;}if(key==Keys.Escape&&(playing||pending!=null||dictation!=null)){Stop();return true;}if(!(ActiveControl is TextBoxBase)&&key==(Keys.Control|Keys.Z)){Try(Undo);return true;}if(!(ActiveControl is TextBoxBase)&&key==(Keys.Control|Keys.Y)){Try(Redo);return true;}return base.ProcessCmdKey(ref msg,key);}    void ShowComposerTutorials(){var reader=Owner as ReaderForm;if(reader!=null){reader.ShowTutorials(FeatureTutorials.ComposerStart,this);return;}if(composerTutorials!=null&&!composerTutorials.IsDisposed){composerTutorials.Activate();return;}composerTutorials=new TutorialsForm(null,FeatureTutorials.ComposerStart,null);composerTutorials.Show(this);}
    void Help(){ContextHelp.Show(this); }
    public static readonly string HelpText="Composing reference — note entry\r\n\r\n"+ComposerLanguageReference.Text+"\r\n\r\n"+String.Join("\r\n\r\n",TutorialContent76.Lessons.Skip(14))+"\r\n\r\n"+String.Join("\r\n\r\n",ControlGuide.Entries.Where(e=>e.Screen=="Composer"||e.Screen=="Fields").Select(e=>e.Text()));
    string EntryHelp()
    {
        if (Loc.IsChinese)
        {
            var lessons = TutorialContent76.Current;
            int pianoIndex = Array.FindIndex(TutorialContent76.All, lesson => lesson.Title == "Write piano music on upper and lower staves");
            if (SelectedPart().Kind != "Piano")
                return Loc.T("Composing reference — note entry") + "\r\n\r\n" + ChineseComposerReference.Text +
                    "\r\n\r\n" + String.Join("\r\n\r\n", lessons.Skip(14).Select(lesson => lesson.FullText).ToArray()) +
                    "\r\n\r\n" + String.Join("\r\n\r\n", ControlGuide.Entries.Where(e=>e.Screen=="Composer"||e.Screen=="Fields").Select(e=>ControlGuide.LocalizedText(e)).ToArray());
            return Loc.T("Composing reference — Piano") + "\r\n\r\n" + ChineseComposerReference.PianoText +
                "\r\n\r\n" + lessons[pianoIndex].FullText;
        }
        if (SelectedPart().Kind != "Piano") return HelpText;
        return "Composing reference — Piano\r\n\r\n" + ComposerLanguageReference.PianoText +
            "\r\n\r\n" + TutorialContent76.All.Single(lesson => lesson.Title == "Write piano music on upper and lower staves").FullText;
    }

    void FullHelp(){using(var help=new HelpForm(EntryHelp(),"SpeakTab - Composing reference","Composing reference"))help.ShowDialog(this);}

}
}

