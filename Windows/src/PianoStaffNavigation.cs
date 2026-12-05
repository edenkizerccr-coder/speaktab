using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader
{
    public partial class ReaderForm
    {
        private ToolStripMenuItem pianoStaffMenu;
        private ToolStripMenuItem focusStaff1Menu,focusStaff2Menu,chooseStaffMenu;
        private BeatChart pianoNavigationChart;
        private BeatChart pianoHeldIndexChart;
        private readonly Dictionary<string,List<TimedPianoNote>> pianoTimedNotes=new Dictionary<string,List<TimedPianoNote>>(StringComparer.Ordinal);
        private readonly Dictionary<string,double> pianoMaximumDurations=new Dictionary<string,double>(StringComparer.Ordinal);
        private sealed class TimedPianoNote
        {
            internal double Start,End;
            internal int Order;
            internal PlaybackNote Note;
        }
        private void EnsurePianoHeldIndex()
        {
            if(Object.ReferenceEquals(pianoHeldIndexChart,beatChart))return;
            pianoHeldIndexChart=beatChart;
            pianoTimedNotes.Clear();pianoMaximumDurations.Clear();
            if(beatChart==null)return;
            int order=0;
            foreach(var step in beatChart.Beats)
                foreach(var note in step.PlaybackNotes)
                {
                    string staff=note.SourceStaff;
                    if(String.IsNullOrWhiteSpace(staff)||step.PlaybackQuarter<0||note.Duration<=0){order++;continue;}
                    List<TimedPianoNote> found;
                    if(!pianoTimedNotes.TryGetValue(staff,out found)){found=new List<TimedPianoNote>();pianoTimedNotes[staff]=found;}
                    found.Add(new TimedPianoNote{Start=step.PlaybackQuarter,End=step.PlaybackQuarter+note.Duration,Order=order++,Note=note});
                    double maximum;
                    if(!pianoMaximumDurations.TryGetValue(staff,out maximum)||note.Duration>maximum)pianoMaximumDurations[staff]=note.Duration;
                }
            foreach(var found in pianoTimedNotes.Values)
                found.Sort((a,b)=>{int time=a.Start.CompareTo(b.Start);return time==0?a.Order.CompareTo(b.Order):time;});
        }
        private string selectedPianoStaff;
        private bool explicitPianoStaffSelection;
        private bool programmaticScoreSelection;
        private readonly List<string> visibleScoreStaffs=new List<string>();
        private List<string> SuppliedScoreStaffs()
        {
            if(!Object.ReferenceEquals(pianoNavigationChart,beatChart))
            {
                pianoNavigationChart=beatChart;
                selectedPianoStaff=null;
                explicitPianoStaffSelection=false;
            }
            if(beatChart==null)return new List<string>();
            return beatChart.Beats.SelectMany(b=>b.PlaybackNotes.Select(n=>n.SourceStaff).Concat(b.PlaybackRests.Select(r=>r.SourceStaff))).Where(s=>!String.IsNullOrWhiteSpace(s)).Distinct(StringComparer.Ordinal).OrderBy(s=>{int n;return Int32.TryParse(s,out n)?n:Int32.MaxValue;}).ThenBy(s=>s,StringComparer.Ordinal).ToList();
        }
        private List<string> ScoreGridStaffs()
        {
            var staffs=SuppliedScoreStaffs();
            return staffs.Count>1?staffs:new List<string>();
        }
        private List<string> PianoStaffs()
        {
            return beatChart!=null&&StaffNotation.Instrument(beatChart)=="Piano/keyboard"
                ?SuppliedScoreStaffs():new List<string>();
        }
        private static string ScoreStaffName(string staff,List<string> staffs)
        {
            return AppLocale.Language=="it-IT"?"Pentagramma "+staff:Loc.IsChinese?ChineseNarrationText.StaffNameText(staff):"Staff "+staff;
        }
        private string ScoreStaffNoteText(PlaybackNote note)
        {
            string pitch=ItalianMusicReadout.PitchLabel(ReadingPitch(note));
            if(note.StringIndex<0||note.Fret<0)return pitch;
            if(AppLocale.Language=="it-IT")
                return "corda "+(note.StringIndex+1)+", "+
                    (note.Fret==0?"a vuoto":"tasto "+note.Fret)+", "+pitch;
            if(Loc.IsChinese)
                return ChineseNarrationText.StaffNoteText(note.StringIndex,note.Fret,pitch);
            return "string "+(note.StringIndex+1)+", "+
                (note.Fret==0?"open":"fret "+note.Fret)+", "+pitch;
        }
        private static string EnglishStaffRest(ScoreRest rest)
        {
            if(Loc.IsChinese)
                return ChineseNarrationText.StaffRestText(
                    StaffNotation.ChineseDuration(StaffNotation.WrittenDuration(rest)));
            string length=StaffNotation.WrittenDuration(rest);
            if(length.EndsWith(" rest",StringComparison.OrdinalIgnoreCase))
                length=length.Substring(0,length.Length-5);
            else if(length.StartsWith("rest, ",StringComparison.OrdinalIgnoreCase))
                length=length.Substring(6);
            return "written rest, "+length;
        }
        private List<string> ScoreStaffHeldNotes(int index,string staff)
        {
            var result=new List<string>();
            if(beatChart==null||beatChart.TimingIsInferred||index<0||index>=PositionCount())return result;
            var current=beatChart.Beats[index];
            if(current.PlaybackQuarter<0)return result;
            EnsurePianoHeldIndex();
            List<TimedPianoNote> timed;
            double maximum;
            if(!pianoTimedNotes.TryGetValue(staff,out timed)||
                !pianoMaximumDurations.TryGetValue(staff,out maximum))return result;
            double cutoff=current.PlaybackQuarter-maximum;
            int low=0,high=timed.Count;
            while(low<high){int middle=low+(high-low)/2;if(timed[middle].Start<cutoff)low=middle+1;else high=middle;}
            for(int i=low;i<timed.Count&&timed[i].Start<current.PlaybackQuarter;i++)
                if(timed[i].End>current.PlaybackQuarter+0.000001)
                {
                    string note=ScoreStaffNoteText(timed[i].Note);
                    if(!result.Contains(note))result.Add(note);
                }
            return result;
        }
        // A stable row for each source staff makes Up/Down a staff choice even
        // when a beat has only fretted string rows, a held note, or silence.
        private string ScoreStaffRowDescription(int index,string staff,List<string> staffs)
        {
            var lines=new List<string>();
            for(int i=TimeStart(index);i<=TimeEnd(index);i++)
            {
                var beat=beatChart.Beats[i];
                foreach(var note in beat.PlaybackNotes.Where(n=>n.SourceStaff==staff))
                {
                    if(note.Tie&&HasTieOrigin(beat,note))continue;
                    double duration=SoundingDuration(beat,note);
                    if(AppLocale.Language=="it-IT")
                        lines.Add(ScoreStaffNoteText(note)+", "+
                            ItalianMusicReadout.Duration(note,!beatChart.TimingIsInferred&&beat.PlaybackQuarter>=0)+
                            (duration>note.Duration+0.000001?", legata oltre la durata scritta":""));
                    else if(Loc.IsChinese)
                        lines.Add(ScoreStaffNoteText(note)+"，"+StaffNotation.ChineseDuration(StaffNotation.WrittenDuration(note))+
                            (duration>note.Duration+0.000001?"，连音超出书面时值":""));
                    else
                        lines.Add(ScoreStaffNoteText(note)+", "+StaffNotation.WrittenDuration(note)+
                            (duration>note.Duration+0.000001?", tied beyond the written length":""));
                }
                foreach(var rest in beat.PlaybackRests.Where(r=>r.SourceStaff==staff))
                    lines.Add(AppLocale.Language=="it-IT"
                        ?ItalianMusicReadout.Duration(rest,!beatChart.TimingIsInferred&&beat.PlaybackQuarter>=0)
                        :EnglishStaffRest(rest));
            }
            if(lines.Count==0)
            {
                var held=ScoreStaffHeldNotes(index,staff);
                if(AppLocale.Language=="it-IT")
                    lines.Add(held.Count==0?"nessuna nuova nota o pausa scritta in questo movimento":
                        "ancora in corso: "+String.Join("; ",held.ToArray())+
                        " da un movimento precedente; nessuna nuova nota o pausa scritta");
                else if(Loc.IsChinese)
                    lines.Add(ChineseNarrationText.NoNoteAtBeatText(held));
                else
                    lines.Add(held.Count==0?"no note or written rest at this beat":
                        "holding "+String.Join("; ",held.ToArray())+" from an earlier beat; no new note or written rest");
            }
            if(Loc.IsChinese)return ScoreStaffName(staff,staffs)+"："+String.Join("；",lines.ToArray())+"。";
            return ScoreStaffName(staff,staffs)+": "+String.Join("; ",lines.ToArray())+".";
        }
        private string ScoreStaffStatus(int index,string staff,List<string> staffs)
        {
            string heading;
            if(AppLocale.Language=="it-IT")
                heading="Battuta "+MeasureAtPosition(index)+", movimento "+
                    beatChart.Beats[index].Beat.ToString("0.###",CultureInfo.InvariantCulture);
            else if(Loc.IsChinese)
                heading=PositionHasNewAttack(index)
                    ?ChineseNarrationText.MeasureBeatHeading(MeasureAtPosition(index),beatChart.Beats[index].Beat.ToString("0.###",CultureInfo.InvariantCulture))
                    :ChineseNarrationText.BeatHeading(beatChart.Beats[index].Beat.ToString("0.###",CultureInfo.InvariantCulture));
            else if(!staticHeadings.TryGetValue(TimeStart(index),out heading))
                heading="Measure "+MeasureAtPosition(index)+", beat "+
                    beatChart.Beats[index].Beat.ToString("0.###",CultureInfo.InvariantCulture);
            string description=ScoreStaffRowDescription(index,staff,staffs);
            if(AppLocale.Language=="it-IT"&&!showStaffAndVoiceLabels)
                description=description.Replace("Pentagramma "+staff+": ","");
            else if(Loc.IsChinese&&!showStaffAndVoiceLabels)
                description=description.Replace(ChineseNarrationText.StaffNameText(staff)+"：","");
            return heading+(Loc.IsChinese?"。":". ")+(showStaffAndVoiceLabels?description:
                AppLocale.Language=="it-IT"?description:QuietStaffLabels(description));
        }
        private string CurrentPianoStaff(List<string> staffs)
        {
            if(staffs.Contains(selectedPianoStaff))return selectedPianoStaff;
            int row=eventList.SelectedIndex;
            if(row>=0&&row<visibleScoreStaffs.Count&&staffs.Contains(visibleScoreStaffs[row]))return visibleScoreStaffs[row];
            return staffs.Count==0?null:staffs[0];
        }
        private string StaffNotSupplied(string staff){return AppLocale.Language=="it-IT"
            ?"Il pentagramma "+staff+" non è presente. Posizione e selezione invariate."
            :Loc.IsChinese
            ?"没有第"+staff+"谱表。位置和谱表选择不变。"
            :"Staff "+staff+" is not supplied. Position and staff selection unchanged.";}
        private string PianoStaffUnavailable(){return AppLocale.Language=="it-IT"
            ?"I comandi dei pentagrammi richiedono una lettura per pianoforte o tastiera con pentagrammi identificati. Posizione invariata."
            :Loc.IsChinese
            ?"钢琴谱表命令需要带谱表标识的钢琴/键盘读谱。位置不变。"
            :"Piano staff commands need a piano/keyboard reading with supplied staff labels. Position unchanged.";}
        private string PianoStaffState()
        {
            var staffs=PianoStaffs();if(staffs.Count==0)return PianoStaffUnavailable();
            string staff=CurrentPianoStaff(staffs);int measure=MeasureAtPosition(Math.Max(0,SelectedGlobalIndex()));
            var clef=beatChart.SourceStaffClefs.Where(c=>c.Staff==staff&&c.Measure<=measure).OrderBy(c=>c.Measure).LastOrDefault();
            if(AppLocale.Language=="it-IT")
                return "Pentagramma selezionato "+staff+" tra i pentagrammi presenti "+
                    String.Join(", ",staffs.ToArray())+"."+
                    (clef==null?"":" Chiave "+clef.Sign+", riga "+clef.Line+".");
            if(Loc.IsChinese)
                return ChineseNarrationText.SelectedStaffText(staff,staffs,
                    clef==null?null:clef.Sign,clef==null?null:clef.Line);
            return "Selected staff "+staff+" of supplied staves "+String.Join(", ",staffs.ToArray())+"."+(clef==null?"":" Clef "+clef.Sign+", line "+clef.Line+".");
        }
        private string DescribePianoStaffPosition(int index,string staff)
        {
            return DescribePianoStaffPositionCore(index,staff,true);
        }
        private string DescribePianoStaffPositionCore(int index,string staff,bool includeTies)
        {
            if(beatChart==null||index<0||index>=PositionCount())return "";
            var lines=new List<string>();var notes=new List<PlaybackNote>();
            for(int i=TimeStart(index);i<=TimeEnd(index);i++){
                foreach(var n in beatChart.Beats[i].PlaybackNotes.Where(n=>n.SourceStaff==staff)){
                    if(!includeTies && n.Tie && HasTieOrigin(beatChart.Beats[i],n))continue;
                    notes.Add(n);
                    if(AppLocale.Language=="it-IT")
                    {
                        string voice=Regex.Replace(ScoreVoicePrefix(staff,n.SourceVoice),@"\bVoice\b","Voce");
                        lines.Add(voice+(n.Tie?"tenuta ":"")+
                            ItalianMusicReadout.PitchLabel(StaffNotation.WrittenPitch(n,true))+", "+
                            ItalianMusicReadout.Duration(n,!beatChart.TimingIsInferred&&beatChart.Beats[i].PlaybackQuarter>=0)+
                            (n.Tie?", tenuta da legatura":"")+
                            (n.TieStart?", legata in avanti":""));
                    }
                    else if(Loc.IsChinese)
                        lines.Add(ScoreVoicePrefix(staff,n.SourceVoice)+(n.Tie?"保持 ":"")+
                            ItalianMusicReadout.PitchLabel(StaffNotation.WrittenPitch(n,true))+"，"+
                            StaffNotation.ChineseDuration(StaffNotation.WrittenDuration(n))+
                            (n.Tie?"，连音保持":"")+(n.TieStart?"，连音向前":""));
                    else
                        lines.Add(ScoreVoicePrefix(staff,n.SourceVoice)+(n.Tie?"hold ":"")+
                            ItalianMusicReadout.PitchLabel(StaffNotation.WrittenPitch(n,true))+", "+
                            StaffNotation.WrittenDuration(n)+
                            (n.Tie?", tied hold":"")+(n.TieStart?", tie forward":""));
                }
                foreach(var rest in beatChart.Beats[i].PlaybackRests.Where(r=>r.SourceStaff==staff))
                    lines.Add(AppLocale.Language=="it-IT"
                        ?Regex.Replace(ScoreVoicePrefix(staff,rest.SourceVoice),@"\bVoice\b","Voce")+
                            ItalianMusicReadout.Duration(rest,!beatChart.TimingIsInferred&&beatChart.Beats[i].PlaybackQuarter>=0)
                        :ScoreVoicePrefix(staff,rest.SourceVoice)+EnglishStaffRest(rest));
            }
            var current=beatChart.Beats[index];bool ongoing=false;
            if(!beatChart.TimingIsInferred&&current.PlaybackQuarter>=0){
                var seen=new HashSet<string>();
                EnsurePianoHeldIndex();
                List<TimedPianoNote> timed;
                double maximum;
                if(pianoTimedNotes.TryGetValue(staff,out timed)&&pianoMaximumDurations.TryGetValue(staff,out maximum)){
                    double cutoff=current.PlaybackQuarter-maximum;
                    int low=0,high=timed.Count;
                    while(low<high){int middle=low+(high-low)/2;if(timed[middle].Start<cutoff)low=middle+1;else high=middle;}
                    var active=new List<TimedPianoNote>();
                    for(int j=low;j<timed.Count&&timed[j].Start<current.PlaybackQuarter;j++)
                        if(timed[j].End>current.PlaybackQuarter+0.000001)active.Add(timed[j]);
                    foreach(var earlier in active.OrderBy(item=>item.Order)){
                        var n=earlier.Note;
                        string key=n.Midi+"|"+n.SourceVoice;
                        if(notes.Any(now=>now.Midi==n.Midi&&now.SourceVoice==n.SourceVoice)||!seen.Add(key))continue;
                        ongoing=true;
                    }
                }
            }
            // A duration was already given at its attack. Do not restate an
            // untied pitch merely because another staff has reached a new note.
            if(lines.Count==0 && ongoing)return (AppLocale.Language=="it-IT"?"Pentagramma ":Loc.IsChinese?"第":"Staff ")+staff+(Loc.IsChinese?"谱表。":".");
            if(lines.Count==0)return "";
            if(AppLocale.Language=="it-IT")
                return "Battuta "+MeasureAtPosition(index)+
                    (PositionHasNewAttack(index)?", movimento "+
                        current.Beat.ToString("0.###",CultureInfo.InvariantCulture):"")+
                    ". Pentagramma "+staff+": "+String.Join("; ",lines.ToArray())+".";
            if(Loc.IsChinese)
                return (PositionHasNewAttack(index)
                    ?ChineseNarrationText.MeasureBeatHeading(MeasureAtPosition(index),
                        current.Beat.ToString("0.###",CultureInfo.InvariantCulture))
                    :ChineseNarrationText.MeasureHeading(MeasureAtPosition(index)))+
                    "。"+ChineseNarrationText.StaffNameText(staff)+"："+String.Join("；",lines.ToArray())+"。";
            return StaffNotation.NumericBeatLabel("Measure "+MeasureAtPosition(index)+(PositionHasNewAttack(index)?", "+(Regex.Match(current.SpokenText??"",@"\bbeat\s+\d+(?:\.\d+)?(?:\s+(?:and|e|a))?\b",RegexOptions.IgnoreCase).Success?Regex.Match(current.SpokenText??"",@"\bbeat\s+\d+(?:\.\d+)?(?:\s+(?:and|e|a))?\b",RegexOptions.IgnoreCase).Value:"beat "+current.Beat):"")+". "+"Staff "+staff+": "+String.Join("; ",lines.ToArray())+".");
        }
        private string FocusPianoStaffAt(int index,string staff,bool stopPlayback=true)
        {
            if(stopPlayback)StopPlayback();else StopPlaybackCore(true,false);
            GoToGlobalPosition(TimeStart(index),false);selectedPianoStaff=staff;
            int position=TimeStart(index);
            int row=-1;
            int selected=eventList.SelectedIndex;
            int group=staticScoreRowsReady && selected>=0 && selected<staticRowGroups.Count?staticRowGroups[selected]:-1;
            if(selected>=0&&selected<visibleScoreStaffs.Count&&
                visiblePositionIndexes[selected]==position&&visibleScoreStaffs[selected]==staff)
                row=selected;
            if(row<0)
                for(int i=0;i<visibleScoreStaffs.Count;i++)
                    if(visiblePositionIndexes[i]==position && visibleScoreStaffs[i]==staff &&
                        (!staticScoreRowsReady || staticRowGroups[i]==group)){row=i;break;}
            string description=DescribePianoStaffPosition(index,staff);
            if(row<0 && !staticScoreRowsReady && showStaffAndVoiceLabels){eventList.Items.Add(description);visiblePositionIndexes.Add(position);visibleStringIndexes.Add(-1);visibleScoreStaffs.Add(staff);row=eventList.Items.Count-1;}
            if (row < 0) row = eventList.SelectedIndex;
            bool priorProgrammatic=programmaticScoreSelection;
            programmaticScoreSelection=true;
            try{eventList.SelectedIndex=row;}
            finally{programmaticScoreSelection=priorProgrammatic;}
            return description;
        }
        private string SelectPianoStaff(string staff)
        {
            var staffs=PianoStaffs();if(staffs.Count==0)return PianoStaffUnavailable();
            if(!staffs.Contains(staff))return StaffNotSupplied(staff);
            int current=Math.Max(0,SelectedGlobalIndex());
            if(DescribePianoStaffPosition(current,staff).Length>0)return FocusExplicitPianoStaffAt(current,staff);
            for(int i=current+1;i<PositionCount();i++)if(beatChart.Beats[i].PlaybackNotes.Any(n=>n.SourceStaff==staff)||beatChart.Beats[i].PlaybackRests.Any(r=>r.SourceStaff==staff))return FocusExplicitPianoStaffAt(i,staff);
            for(int i=current-1;i>=0;i--)if(beatChart.Beats[i].PlaybackNotes.Any(n=>n.SourceStaff==staff)||beatChart.Beats[i].PlaybackRests.Any(r=>r.SourceStaff==staff))return FocusExplicitPianoStaffAt(i,staff);
            return AppLocale.Language=="it-IT"
                ?"Nessun evento presente nel pentagramma "+staff+". Posizione invariata."
                :Loc.IsChinese
                ?"第"+staff+"谱表没有事件。位置不变。"
                :"No supplied event for staff "+staff+". Position unchanged.";
        }
        private string FocusExplicitPianoStaffAt(int index,string staff)
        {
            string description=FocusPianoStaffAt(index,staff);
            explicitPianoStaffSelection=true;
            return description;
        }
        private string MovePianoStaffNote(int direction,string staff)
        {
            var staffs=PianoStaffs();if(staffs.Count==0)return PianoStaffUnavailable();
            if(String.IsNullOrEmpty(staff))staff=CurrentPianoStaff(staffs);
            if(!staffs.Contains(staff))return StaffNotSupplied(staff);
            int current=Math.Max(0,SelectedGlobalIndex()),start=direction>0?TimeEnd(current)+1:TimeStart(current)-1;
            for(int i=start;i>=0&&i<PositionCount();i+=direction)if(beatChart.Beats[i].PlaybackNotes.Any(n=>n.SourceStaff==staff&&(!n.Tie||!HasTieOrigin(beatChart.Beats[i],n))))return FocusPianoStaffAt(i,staff);
            return AppLocale.Language=="it-IT"
                ?"Nessuna nota presente "+(direction>0?"successiva":"precedente")+
                    " nel pentagramma "+staff+". Posizione invariata."
                :Loc.IsChinese
                ?"第"+staff+"谱表没有"+(direction>0?"后面的":"前面的")+"音符。位置不变。"
                :"No "+(direction>0?"later":"earlier")+" supplied note on staff "+staff+". Position unchanged.";
        }
        private string MovePianoStaffBeat(int direction)
        {
            var staffs=PianoStaffs();if(staffs.Count==0)return PianoStaffUnavailable();
            return MoveSelectedScoreStaffBeat(direction,staffs,false);
        }
        private string MoveScoreGridStaffBeat(int direction)
        {
            var staffs=ScoreGridStaffs();if(staffs.Count==0)return AppLocale.Language=="it-IT"
                ?"La partitura non contiene due pentagrammi distinti. Posizione invariata."
                :Loc.IsChinese
                ?"此乐谱没有两个不同的谱表。位置不变。"
                :"This score does not supply two distinct staves. Position unchanged.";
            return MoveSelectedScoreStaffBeat(direction,staffs,true);
        }
        private string MoveSelectedScoreStaffBeat(int direction,List<string> staffs,bool grid)
        {
            string staff=CurrentPianoStaff(staffs);
            int current=Math.Max(0,SelectedGlobalIndex()),start=direction>0?TimeEnd(current)+1:TimeStart(current)-1;
            for(int i=start;i>=0&&i<PositionCount();i+=direction)
            {
                var beat=beatChart.Beats[i];
                bool newNote=beat.PlaybackNotes.Any(n=>n.SourceStaff==staff&&
                    (!n.Tie||!HasTieOrigin(beat,n)));
                bool rest=beat.PlaybackRests.Any(r=>r.SourceStaff==staff);
                if(newNote||(!grid&&rest))
                {
                    string reported=FocusPianoStaffAt(i,staff,!grid);
                    return grid?ScoreStaffStatus(i,staff,staffs):reported;
                }
            }
            return AppLocale.Language=="it-IT"
                ?"Nessuna nota o pausa scritta "+(direction>0?"successiva":"precedente")+
                    " nel pentagramma "+staff+". Posizione invariata."
                :Loc.IsChinese
                ?"第"+staff+"谱表没有"+(direction>0?"后面的":"前面的")+"音符或书面休止。位置不变。"
                :"No "+(direction>0?"later":"earlier")+
                    " supplied note or written rest on staff "+staff+". Position unchanged.";
        }
        private string ReadPianoStaffMeasure(string staff)
        {
            var staffs=PianoStaffs();if(staffs.Count==0)return PianoStaffUnavailable();
            if(String.IsNullOrEmpty(staff))staff=CurrentPianoStaff(staffs);
            if(!staffs.Contains(staff))return StaffNotSupplied(staff);
            int measure=MeasureAtPosition(Math.Max(0,SelectedGlobalIndex()));var text=new StringBuilder();
            string staffOnlyLine=ScoreStaffName(staff,staffs)+(Loc.IsChinese?"。":".");
            for(int i=0;i<PositionCount();i++)if(MeasureAtPosition(i)==measure&&TimeStart(i)==i){string line=DescribePianoStaffPosition(i,staff);if(line.Length>0&&line!=staffOnlyLine)text.AppendLine(line);}
            return text.Length==0
                ?AppLocale.Language=="it-IT"
                    ?"Nessun evento o tenuta con ritmo affidabile nel pentagramma "+staff+" della battuta "+measure+"."
                    :Loc.IsChinese
                    ?"第"+measure+"小节第"+staff+"谱表没有事件，也没有时值可靠的保持音。"
                    :"No supplied staff "+staff+" events or reliably timed holds in measure "+measure+"."
                :text.ToString();
        }
        private string HandlePianoStaffCommand(string command)
        {
            if(command=="which staff")return PianoStaffState();
            if(command=="read staff")return ReadPianoStaffMeasure(null);
            if(command=="next note on staff"||command=="previous note on staff")return MovePianoStaffNote(command.StartsWith("next")?1:-1,null);
            if(command=="next staff"||command=="previous staff"||command=="first staff"||command=="last staff"){
                var staffs=PianoStaffs();if(staffs.Count==0)return PianoStaffUnavailable();int at=staffs.IndexOf(CurrentPianoStaff(staffs));int next=command=="first staff"?0:command=="last staff"?staffs.Count-1:at+(command=="next staff"?1:-1);
                return next<0||next>=staffs.Count
                    ?AppLocale.Language=="it-IT"
                        ?"Nessun pentagramma "+(next<0?"precedente":"successivo")+
                            " presente. Posizione e selezione invariate."
                        :Loc.IsChinese
                        ?"没有"+(next<0?"上一个":"下一个")+"谱表。位置和谱表选择不变。"
                        :"No "+(next<0?"earlier":"later")+
                            " supplied staff. Position and staff selection unchanged."
                    :SelectPianoStaff(staffs[next]);
            }
            var match=Regex.Match(command,@"^(go to staff|staff|next note on staff|previous note on staff|read staff) (.+)$");
            if(!match.Success)return null;
            int number=VoiceNavigationForm.MeasureNumber(match.Groups[2].Value);
            if(number<1)return AppLocale.Language=="it-IT"
                ?"Indica un numero di pentagramma presente. Posizione invariata."
                :Loc.IsChinese
                ?"请说出现有的谱表编号。位置不变。"
                :"Say a supplied staff number. Position unchanged.";
            string staff=number.ToString(CultureInfo.InvariantCulture),action=match.Groups[1].Value;
            return action=="read staff"?ReadPianoStaffMeasure(staff):action=="next note on staff"?MovePianoStaffNote(1,staff):action=="previous note on staff"?MovePianoStaffNote(-1,staff):SelectPianoStaff(staff);
        }
        private void ShowPianoStaffPicker()
        {
            var staffs=PianoStaffs();if(staffs.Count==0){AnnounceReaderStatus(PianoStaffUnavailable());return;}
            int selected=Math.Max(0,SelectedGlobalIndex());
            double selectedQuarter=beatChart!=null&&selected<beatChart.Beats.Count?beatChart.Beats[selected].PlaybackQuarter:Double.PositiveInfinity;
            bool italian=AppLocale.Language=="it-IT";
            using(var dialog=new EscapeDialog{Text=italian?"Scegli il pentagramma del pianoforte":"Choose piano staff",Width=570,Height=350,StartPosition=FormStartPosition.CenterParent}){
                var list=new ListBox{Dock=DockStyle.Fill,AccessibleName=italian?"Pentagrammi del pianoforte presenti":"Supplied piano staves"};foreach(string staff in staffs)list.Items.Add(italian?ScoreStaffName(staff,staffs):Loc.IsChinese?StaffNotation.ChineseLabel(StaffNotation.StaffName(beatChart,MeasureAtPosition(selected),staff,selectedQuarter)):StaffNotation.StaffName(beatChart,MeasureAtPosition(selected),staff,selectedQuarter));list.SelectedIndex=Math.Max(0,staffs.IndexOf(CurrentPianoStaff(staffs)));dialog.Controls.Add(list);
                var choose=new Button{Text=italian?"Scegli pentagramma":"Choose staff",Dock=DockStyle.Bottom,DialogResult=DialogResult.OK};var cancel=new Button{Text=italian?"Annulla":"Cancel",Dock=DockStyle.Bottom,DialogResult=DialogResult.Cancel};dialog.Controls.Add(choose);dialog.Controls.Add(cancel);dialog.AcceptButton=choose;dialog.CancelButton=cancel;
                if(dialog.ShowDialog(this)==DialogResult.OK&&list.SelectedIndex>=0)AnnounceReaderStatus(SelectPianoStaff(staffs[list.SelectedIndex]));
            }
        }
        private void AddPianoStaffMenu(ToolStripMenuItem navigate)
        {
            var menu = pianoStaffMenu = new ToolStripMenuItem("Piano staff");
            focusStaff1Menu=NewMenuItem("Focus staff &1",Keys.None,delegate{
                AnnounceReaderStatus(SelectPianoStaff("1"));});
            focusStaff2Menu=NewMenuItem("Focus staff &2",Keys.None,delegate{
                AnnounceReaderStatus(SelectPianoStaff("2"));});
            chooseStaffMenu=NewMenuItem("Choose staff...",Keys.None,delegate{ShowPianoStaffPicker();});
            menu.DropDownItems.Add(focusStaff1Menu);
            menu.DropDownItems.Add(focusStaff2Menu);
            menu.DropDownItems.Add(chooseStaffMenu);
            menu.DropDownItems.Add(NewMenuItem("N&ext written note or rest on selected staff",Keys.None,delegate{
                AnnounceReaderStatus(MovePianoStaffBeat(1));}));
            menu.DropDownItems.Add(NewMenuItem("P&revious written note or rest on selected staff",Keys.None,delegate{
                AnnounceReaderStatus(MovePianoStaffBeat(-1));}));
            foreach(var pair in new[]{new[]{"Next staff","next staff"},new[]{"Previous staff","previous staff"},new[]{"Next note on selected staff","next note on staff"},new[]{"Previous note on selected staff","previous note on staff"},new[]{"Read selected staff in this measure","read staff"},new[]{"Current selected staff","which staff"}}){string phrase=pair[1];menu.DropDownItems.Add(NewMenuItem(pair[0],Keys.None,delegate{AnnounceReaderStatus(HandlePianoStaffCommand(phrase));}));}
            navigate.DropDownItems.Add(menu);
            menu.DropDownOpening+=delegate{RefreshPianoStaffMenu();};
            RefreshPianoStaffMenu();
        }

        private void RefreshPianoStaffMenu()
        {
            if (pianoStaffMenu != null) pianoStaffMenu.Available = showStaffAndVoiceLabels;
            if (focusStaff1Menu == null) return;
            var staffs=PianoStaffs();
            focusStaff1Menu.Available=staffs.Contains("1");
            focusStaff2Menu.Available=staffs.Contains("2");
            chooseStaffMenu.Available=staffs.Count==0||staffs.Count>2||
                staffs.Any(s=>s!="1"&&s!="2");
        }
    }
}

