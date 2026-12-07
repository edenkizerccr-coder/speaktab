using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed partial class ReaderForm
    {
        private readonly List<int> visibleStringIndexes=new List<int>();
        private string currentScoreHeading="";
        private string currentStrokeCue="";
        private bool staticScoreRowsReady,buildingStaticScoreRows,staticMultiStaffRows;
        private enum ScoreRowNavigationIntent { Default, PreviousNote, ChordChange }
        private ScoreRowNavigationIntent scoreRowNavigationIntent;
        private readonly Dictionary<int,int> staticFirstRow=new Dictionary<int,int>();
        private readonly Dictionary<int,int> staticEntryFirstRow=new Dictionary<int,int>();
        private readonly Dictionary<int,int> staticStaffFirstRow=new Dictionary<int,int>();
        private readonly Dictionary<int,string> staticHeadings=new Dictionary<int,string>();
        private readonly Dictionary<int,string> staticStrokeCues=new Dictionary<int,string>();
        private readonly Dictionary<int,string> staticEntryHeadings=new Dictionary<int,string>();
        private readonly Dictionary<int,string> staticStaffHeadings=new Dictionary<int,string>();
        private readonly List<int> staticRowGroups=new List<int>();
        private string staticScoreInstrument;
        private Dictionary<string,List<string>> staticScoreVoices;
        private Dictionary<BeatStep,int> staticStepIndex;
        private string ScoreVoicePrefix(string staff,string voice)
        {
            if(!buildingStaticScoreRows)
            {
                string supplied=StaffNotation.VoicePrefix(beatChart,staff,voice);
                return AppLocale.Language=="it-IT"
                    ?System.Text.RegularExpressions.Regex.Replace(supplied,@"\bVoice\b","Voce")
                    :Loc.IsChinese
                    ?System.Text.RegularExpressions.Regex.Replace(supplied,@"Voice (\d+): ","第$1声部：")
                    :supplied;
            }
            if(String.IsNullOrWhiteSpace(voice))return String.Empty;
            if(staticScoreInstrument!="Piano/keyboard")
                return (AppLocale.Language=="it-IT"?"Voce ":Loc.IsChinese?"第":"Voice ")+voice+(Loc.IsChinese?"声部：":": ");
            List<string> voices;
            if(staticScoreVoices==null||!staticScoreVoices.TryGetValue(staff??String.Empty,out voices)||voices.Count<=1)return String.Empty;
            return (AppLocale.Language=="it-IT"?"Voce ":Loc.IsChinese?"第":"Voice ")+
                (voices.IndexOf(voice)+1).ToString(CultureInfo.InvariantCulture)+(Loc.IsChinese?"声部：":": ");
        }
        private void PrepareStaticScoreVoices()
        {
            staticScoreInstrument=StaffNotation.DisplayInstrument(beatChart);
            staticScoreVoices=new Dictionary<string,List<string>>(StringComparer.Ordinal);
            staticStepIndex=new Dictionary<BeatStep,int>();
            if(beatChart!=null)for(int index=0;index<beatChart.Beats.Count;index++)staticStepIndex[beatChart.Beats[index]]=index;
            if(beatChart==null)return;
            var found=new Dictionary<string,HashSet<string>>(StringComparer.Ordinal);
            foreach(var step in beatChart.Beats)
            {
                foreach(var note in step.PlaybackNotes)
                {
                    if(String.IsNullOrWhiteSpace(note.SourceVoice))continue;
                    HashSet<string> set;
                    string staff=note.SourceStaff??String.Empty;
                    if(!found.TryGetValue(staff,out set)){set=new HashSet<string>(StringComparer.Ordinal);found[staff]=set;}
                    set.Add(note.SourceVoice);
                }
                foreach(var rest in step.PlaybackRests)
                {
                    if(String.IsNullOrWhiteSpace(rest.SourceVoice))continue;
                    HashSet<string> set;
                    string staff=rest.SourceStaff??String.Empty;
                    if(!found.TryGetValue(staff,out set)){set=new HashSet<string>(StringComparer.Ordinal);found[staff]=set;}
                    set.Add(rest.SourceVoice);
                }
            }
            foreach(var pair in found)
                staticScoreVoices[pair.Key]=pair.Value.OrderBy(v=>{int number;return Int32.TryParse(v,out number)?number:Int32.MaxValue;}).ThenBy(v=>v,StringComparer.Ordinal).ToList();
        }
        private void InvalidateStaticScoreRows()
        {
            staticScoreRowsReady=false;
            pianoHeldIndexChart=null;
            staticFirstRow.Clear();staticEntryFirstRow.Clear();staticStaffFirstRow.Clear();
            staticHeadings.Clear();staticEntryHeadings.Clear();staticStaffHeadings.Clear();staticRowGroups.Clear();
            staticStrokeCues.Clear();
        }
        private void PrepareStaticReaderPosition(int index)
        {
            object reading=beatChart!=null?(object)beatChart:document;
            int measure=MeasureAtPosition(index);
            bool same=Object.ReferenceEquals(reading,readerContextDocument)&&measure==readerContextMeasure&&index==readerContextPosition;
            if(same)return;
            readerMeasureEntry=!Object.ReferenceEquals(reading,readerContextDocument)||measure!=readerContextMeasure;
            if(readerMeasureEntry){readerSeenStaffs=null;readerSeenVoices=null;}
            readerBeforeStaffs=readerSeenStaffs;readerBeforeVoices=readerSeenVoices;
            readerContextDocument=reading;readerContextMeasure=measure;readerContextPosition=index;
            readerPositionDescription=null;
        }
        // Render into a detached native list, then expose every score row once.
        // Later navigation changes selection only; no focused item's name changes.
        private void BuildStaticScoreRows()
        {
            if(PositionCount()==0)return;
            var live=eventList;
            var staged=new StableScoreList();
            var labels=new List<string>();
            var positions=new List<int>();
            var strings=new List<int>();
            var staffs=new List<string>();
            var groups=new List<int>();
            staticMultiStaffRows=ScoreGridStaffs().Count>1;
            PrepareStaticScoreVoices();
            buildingStaticScoreRows=true;
            try
            {
                eventList=staged;
                for(int position=0;position<PositionCount();position++)
                {
                    if(TimeStart(position)!=position)continue;
                    if(IsQuietTiePosition(position))continue;
                    int choice=choiceIndexForPosition[position];
                    PopulateTimeAndStrings(choice,position,false);
                    if(staged.Items.Count==0)continue;
                    staticFirstRow[position]=labels.Count;
                    staticHeadings[position]=currentScoreHeading;
                    if(currentStrokeCue.Length>0)staticStrokeCues[position]=currentStrokeCue;
                    int plainGroup=position;
                    int first=labels.Count;
                    for(int row=0;row<staged.Items.Count;row++)
                    {
                        string text=Convert.ToString(staged.Items[row]);
                        string prefix=HeadingWithStroke(currentScoreHeading,currentStrokeCue)+HeadingSeparator();
                        if(text.StartsWith(prefix,StringComparison.Ordinal))
                            text=text.Substring(prefix.Length);
                        labels.Add(text);
                        positions.Add(position);
                        strings.Add(visibleStringIndexes[row]);
                        staffs.Add(visibleScoreStaffs[row]);
                        groups.Add(plainGroup);
                    }
                    // Every navigation route selects the same native row for this musical item.
                    for(int row=first;row<labels.Count;row++)
                    {
                        if (recallStyleNavigation && strings[row] >= 0) continue;

                        string heading=row==first?HeadingWithStroke(currentScoreHeading,currentStrokeCue):currentScoreHeading;
                        labels[row]=heading+HeadingSeparator()+labels[row];
                    }
                }
            }
            finally
            {
                if (!showStaffAndVoiceLabels)
                    for (int row = 0; row < labels.Count; row++)
                        labels[row] = QuietStaffLabels(labels[row]);
                eventList=live;
                staged.Dispose();
                buildingStaticScoreRows=false;
                staticMultiStaffRows=false;
                staticScoreVoices=null;staticScoreInstrument=null;staticStepIndex=null;
            }
            readerContextDocument=null;readerContextMeasure=-1;readerContextPosition=-1;
            readerPositionDescription=null;readerSeenStaffs=null;readerSeenVoices=null;
            readerBeforeStaffs=null;readerBeforeVoices=null;
            eventList.BeginUpdate();eventList.Items.Clear();
            visiblePositionIndexes.Clear();visibleStringIndexes.Clear();visibleScoreStaffs.Clear();
            staticRowGroups.Clear();
            for(int row=0;row<labels.Count;row++)
            {
                eventList.Items.Add(labels[row]);
                visiblePositionIndexes.Add(positions[row]);
                visibleStringIndexes.Add(strings[row]);
                visibleScoreStaffs.Add(staffs[row]);
                staticRowGroups.Add(groups[row]);
            }
            eventList.SelectedIndex=labels.Count==0?-1:staticFirstRow[positions[0]];
            eventList.EndUpdate();
            staticScoreRowsReady=true;
            if(AppLocale.Language=="it-IT"){eventList.AccessibleName="Note e accordi";eventList.AccessibleDescription="Freccia su e gi\u00f9 scorrono tutte le righe del movimento corrente. Freccia sinistra e destra seguono il pentagramma selezionato oppure scorrono tutti i movimenti. Ctrl+freccia sinistra e destra spostano di battuta. Tab legge la spiegazione completa.";listLabel.Text="Note della partitura per movimento. Su/Gi\u00f9: ogni riga del movimento. Sinistra/Destra: nuove note del pentagramma selezionato, quando disponibili.";}
            else{Loc.SetAccessibleName(eventList,"Notes and chords");Loc.SetAccessibleDescription(eventList,"Up and Down move through every row at the current beat. Left and Right follow the selected staff when one is selected; otherwise they move through all beats. Ctrl Left and Right jump by measure. Tab reads the full explanation.");Loc.SetText(listLabel,"Score notes by beat. Up and Down: every row at this beat. Left and Right: new notes on the selected staff when available.");}
        }
        private void SelectStaticScoreRows(int choiceIndex,int requestedPosition,bool focusPositions)
        {
            var choice=measureChoices[choiceIndex];
            int position=requestedPosition>=0&&choice.PositionIndexes.Contains(requestedPosition)?requestedPosition:choice.PositionIndexes[0];
            position=TimeStart(position);
            if(!staticFirstRow.ContainsKey(position) && IsQuietTiePosition(position))
            {
                int next = position;
                while(next < PositionCount() && !staticFirstRow.ContainsKey(next)) next = TimeEnd(next) + 1;
                if(next >= PositionCount())
                {
                    next = position - 1;
                    while(next >= 0 && !staticFirstRow.ContainsKey(next)) next--;
                }
                if(next < 0)return;
                position=next;choiceIndex=choiceIndexForPosition[position];choice=measureChoices[choiceIndex];
            }
            int selected=eventList.SelectedIndex;
            int selectedString=selected>=0&&selected<visibleStringIndexes.Count?visibleStringIndexes[selected]:-1;
            string selectedStaff=selected>=0&&selected<visibleScoreStaffs.Count?visibleScoreStaffs[selected]:null;
            PrepareReaderPosition(position);
            
            int first;
            if(!staticFirstRow.TryGetValue(position,out first))return;
            int last=first;
            while(last<visiblePositionIndexes.Count&&staticRowGroups[last]==staticRowGroups[first])last++;
            int target=first;
            for(int row=first;row<last;row++)
                if(visibleStringIndexes[row]!=-2&&visibleStringIndexes[row]==selectedString&&visibleScoreStaffs[row]==selectedStaff){target=row;break;}
            if(target==first&&selectedStaff!=null)
                for(int row=first;row<last;row++)if(visibleStringIndexes[row]!=-2&&visibleScoreStaffs[row]==selectedStaff){target=row;break;}
            if(target==first&&selectedString>=0)
                for(int row=first;row<last;row++)if(visibleStringIndexes[row]==selectedString){target=row;break;}
            // Enter a marked beat on its cue row. The other note rows carry
            // their ordinary location only, so moving through strings is quiet.
            if(staticStrokeCues.ContainsKey(position) && (selected<0||visiblePositionIndexes[selected]!=position))
                target=first;
            // Chord cues are separate from the written note rows. Ordinary
            // backward movement reads the note; explicit chord navigation
            // selects the cue, even after starting from a note row.
            if (scoreRowNavigationIntent != ScoreRowNavigationIntent.Default)
            {
                bool chordCue=beatChart==null
                    ?position==choice.PositionIndexes[0]&&!String.IsNullOrWhiteSpace(choice.InferredChord)
                    :Enumerable.Range(position,TimeEnd(position)-position+1).Any(i=>
                        beatChart.Beats[i].IsInferredChange&&
                            !String.IsNullOrWhiteSpace(beatChart.Beats[i].InferredChordName)||
                        beatChart.Beats[i].IsChange&&
                            !String.IsNullOrWhiteSpace(beatChart.Beats[i].ChordName)||
                        beatChart.TimingIsInferred&&beatChart.ChordLyricCueVersion>=1&&
                            beatChart.Beats[i].Beat==1&&
                            !String.IsNullOrWhiteSpace(beatChart.Beats[i].ChordName));
                if(chordCue && scoreRowNavigationIntent==ScoreRowNavigationIntent.ChordChange)
                    target=first;
                else if(chordCue && scoreRowNavigationIntent==ScoreRowNavigationIntent.PreviousNote &&
                    visibleStringIndexes[target]<0)
                    for(int row=first;row<last;row++)
                    {
                        if(visibleStringIndexes[row]<0)continue;
                        target=row;
                        break;
                    }
            }
            if (recallStyleNavigation && scoreRowNavigationIntent!=ScoreRowNavigationIntent.ChordChange &&
                visibleStringIndexes[target] < 0)
            {
                for (int row = first; row < last; row++)
                {
                    if (visibleStringIndexes[row] < 0) continue;
                    target = row;
                    break;
                }
            }
            currentScoreHeading=staticHeadings[position];
            selectedMeasureIndex=choiceIndex;
            int previousSelection=eventList.SelectedIndex;
            bool priorProgrammatic=programmaticScoreSelection;
            programmaticScoreSelection=true;
            try
            {
                eventList.SelectedIndex=target;
                if(previousSelection==target)OnSelectionChanged(eventList,EventArgs.Empty);
            }
            finally{programmaticScoreSelection=priorProgrammatic;}
            if(focusPositions&&!eventList.Focused)eventList.Focus();
        }
        private void MoveStaticScoreVertical(int direction)
        {
            int selected=eventList.SelectedIndex;
            if(selected<0||selected>=staticRowGroups.Count)return;
            int first=selected;
            while(first>0&&staticRowGroups[first-1]==staticRowGroups[selected])first--;
            int last=selected;
            while(last+1<staticRowGroups.Count&&staticRowGroups[last+1]==staticRowGroups[selected])last++;
            int next=selected+direction;
            if(next<first||next>last)return;
            int position=visiblePositionIndexes[selected];
            string priorStaff=visibleScoreStaffs[selected],nextStaff=visibleScoreStaffs[next];
            bool staffChanged=nextStaff!=null&&nextStaff!=priorStaff;
            int targetFirst=staticFirstRow[position];
            currentScoreHeading=staticHeadings[position];
            if(nextStaff!=null)selectedPianoStaff=nextStaff;
            explicitPianoStaffSelection=false;
            eventList.SelectedIndex=targetFirst+(next-first);
        }
        // Group only explicit score timestamps. Plain text tab remains ordered columns;
        // its horizontal spacing is not a verified rhythmic duration.
        private bool SameTime(int a,int b)
        {
            if(beatChart==null || a<0 || b<0 || a>=PositionCount() || b>=PositionCount())return a==b;
            var x=beatChart.Beats[a];var y=beatChart.Beats[b];
            return x.Bar==y.Bar && x.PlaybackQuarter>=0 && y.PlaybackQuarter>=0 && Math.Abs(x.PlaybackQuarter-y.PlaybackQuarter)<0.000001;
        }
        private int TimeStart(int position){while(position>0 && SameTime(position-1,position))position--;return position;}
        private int TimeEnd(int position){while(position+1<PositionCount() && SameTime(position,position+1))position++;return position;}
        // A fretted string row keeps its source staff as hidden navigation data.
        // Ambiguous strings retain the shared timeline rather than guessing.
        private string StringStaffAtTime(int position,int stringIndex)
        {
            if(beatChart==null || (buildingStaticScoreRows?!staticMultiStaffRows:ScoreGridStaffs().Count<2))return null;
            string staff=null;
            for(int i=TimeStart(position);i<=TimeEnd(position);i++)
                foreach(var note in beatChart.Beats[i].PlaybackNotes)
                {
                    if(note.StringIndex!=stringIndex||String.IsNullOrWhiteSpace(note.SourceStaff)||
                        note.Tie&&HasTieOrigin(beatChart.Beats[i],note))continue;
                    if(staff!=null&&staff!=note.SourceStaff)return null;
                    staff=note.SourceStaff;
                }
            return staff;
        }
        private static string BeatNumberFromTiming(string timing)
        {
            var m=System.Text.RegularExpressions.Regex.Match(timing??"",@"beat\s+(\d+(?:\.\d+)?)",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return m.Success?m.Groups[1].Value:"1";
        }
        private string StringAtTime(int position,int stringIndex,bool compactNavigation,out bool hasDuration)
        {
            var frets=new SortedSet<int>();
            var unpitched=new List<string>();
            var mutedDurations=new List<string>();
            for(int i=TimeStart(position);i<=TimeEnd(position);i++)
            {
                if(beatChart!=null){var written=beatChart.Beats[i].PlaybackNotes.Where(n=>n.StringIndex==stringIndex).ToList();if(written.Count>0&&written.All(n=>n.Tie&&HasTieOrigin(beatChart.Beats[i],n)))continue;}
                int[] values=beatChart==null?document.Events[i].Frets:beatChart.Beats[i].Frets;
                var writtenFrets = beatChart==null ? new List<int>() : beatChart.Beats[i].PlaybackNotes.Where(n=>n.StringIndex==stringIndex && n.Fret>=0).Select(n=>n.Fret).ToList();
                foreach(int fret in writtenFrets)frets.Add(fret);
                if(writtenFrets.Count==0 && values!=null && values.Length>stringIndex && values[stringIndex]>=0)frets.Add(values[stringIndex]);
                if(beatChart==null)
                {
                    string notePrefix="String "+(stringIndex+1)+", ";
                    foreach(string note in document.Events[i].ReadingNotes)if(note.StartsWith(notePrefix,StringComparison.OrdinalIgnoreCase) && (values==null || values.Length<=stringIndex || values[stringIndex]<0))unpitched.Add(note.Substring(notePrefix.Length));
                }
                else if(System.Text.RegularExpressions.Regex.IsMatch(beatChart.Beats[i].SpokenText??"",@"\bstring\s+"+(stringIndex+1)+@"\s*[:,]?\s*(?:is\s+)?(?:muted|dead(?:\s+note)?)\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                {
                    unpitched.Add("muted");
                    if (!beatChart.TimingIsInferred)
                    {
                        var written=beatChart.Beats[i].PlaybackNotes.Where(n=>n.StringIndex==stringIndex).ToList();
                        if(written.Count>0)foreach(var note in written)
                        {
                            string duration=AppLocale.Language=="it-IT"
                                ?ItalianMusicReadout.Duration(note,beatChart.Beats[i].PlaybackQuarter>=0)
                                :StaffNotation.WrittenDuration(note);
                            if(Loc.IsChinese)duration=StaffNotation.ChineseDuration(duration);
                            if(!mutedDurations.Contains(duration))mutedDurations.Add(duration);
                        }
                        else if(AppLocale.Language!="it-IT")
                        {
                            string duration=WrittenBeatLength(beatChart.Beats[i].SpokenText);
                            if(Loc.IsChinese)duration=StaffNotation.ChineseDuration(duration);
                            if(duration.Length>0&&!mutedDurations.Contains(duration))mutedDurations.Add(duration);
                        }
                    }
                }
            }
            string prefix=AppLocale.Language=="it-IT"?"Corda "+(stringIndex+1)+": ":Loc.IsChinese?(stringIndex+1)+"弦：":"String "+(stringIndex+1)+": ";
            string mutedLength = mutedDurations.Count == 0 ? String.Empty : ", " + String.Join(" / ", mutedDurations);
            hasDuration = frets.Count > 0 ? ShortStringLength(position, stringIndex).Length > 0 : mutedLength.Length > 0;
            if (compactNavigation && recallStyleNavigation)
            {
                if (frets.Count > 0)
                    return String.Join("; ", frets.Select(fret => StringPitchAtTime(position, stringIndex, fret))) + (Loc.IsChinese?"。":".");
                return unpitched.Count == 0 ? null : prefix + String.Join("; ", unpitched.Distinct().Select(u=>Loc.IsChinese?ChineseUnpitched(u):u)) + (Loc.IsChinese?"。":".");
            }

            string tieNotice="";if(beatChart!=null){bool starts=Enumerable.Range(TimeStart(position),TimeEnd(position)-TimeStart(position)+1).Any(i=>beatChart.Beats[i].PlaybackNotes.Any(n=>n.StringIndex==stringIndex&&(!n.Tie||!HasTieOrigin(beatChart.Beats[i],n))&&(n.TieStart||SoundingDuration(beatChart.Beats[i],n)>n.Duration+0.000001)));if(starts)tieNotice=" Tied.";}
            if(AppLocale.Language=="it-IT")
            {
                string length=ItalianShortStringLength(position,stringIndex);
                string cues=ItalianShortTechniqueCues(ShortStringTechniqueCues(position,stringIndex));
                string tied=tieNotice.Length>0?", legata":"";
                if(compactNavigation&&CompactPairsActive)
                {
                    string pair=(stringIndex+1).ToString(CultureInfo.InvariantCulture)+"-";
                    if(frets.Count>0)return String.Join("; ",frets.Select(f=>pair+f.ToString(CultureInfo.InvariantCulture)+
                        ItalianShortStringLength(position,stringIndex,f)).ToArray())+tied+cues+".";
                    return unpitched.Count>0?pair+"x"+mutedLength+cues+".":null;
                }
                if(frets.Count==0)return unpitched.Count==0?null:
                    prefix+"smorzata"+mutedLength+cues+".";
                return prefix+String.Join("; ",frets.Select(f=>
                    (f==0?"a vuoto":"tasto "+f)+", "+StringPitchAtTime(position,stringIndex,f)+
                    ItalianShortStringLength(position,stringIndex,f)).ToArray())+cues+tied+
                    (frets.Count>1?". Più note su questa corda; leggere la spiegazione completa.":".");
            }
            if(Loc.IsChinese)
            {
                string cues=ChineseShortTechniqueCues(ShortStringTechniqueCues(position,stringIndex));
                string tied=tieNotice.Length>0?"，连音":"";
                string zhPrefix=(stringIndex+1)+"弦：";
                if(compactNavigation&&CompactPairsActive)
                {
                    string pair=(stringIndex+1).ToString(CultureInfo.InvariantCulture)+"-";
                    if(frets.Count>0)return String.Join("; ",frets.Select(f=>pair+f.ToString(CultureInfo.InvariantCulture)+
                        ChineseShortStringLength(position,stringIndex,f)).ToArray())+tied+cues+"。";
                    return unpitched.Count>0?pair+"x"+mutedLength+cues+"。":null;
                }
                if(frets.Count==0)return unpitched.Count==0?null:
                    zhPrefix+String.Join("; ",unpitched.Distinct().Select(u=>ChineseUnpitched(u)).ToArray())+mutedLength+cues+"。";
                return zhPrefix+String.Join("; ",frets.Select(f=>
                    (f==0?"空弦":f+"品")+"，"+StringPitchAtTime(position,stringIndex,f)+
                    ChineseShortStringLength(position,stringIndex,f)).ToArray())+cues+tied+
                    (frets.Count>1?"。此弦有多个音；请读完整说明。":"。");
            }
            if(compactNavigation&&CompactPairsActive)
            {
                string pairPrefix=(stringIndex+1).ToString(CultureInfo.InvariantCulture)+"-";
                string cues=ShortStringTechniqueCues(position,stringIndex);
                if(frets.Count>0)return String.Join("; ",frets.Select(f=>pairPrefix+f.ToString(CultureInfo.InvariantCulture)+ShortStringLength(position,stringIndex,f)).ToArray())+(tieNotice.Length>0?", tied":"")+cues+".";
                if(unpitched.Count>0)return pairPrefix+"x"+mutedLength+cues+".";
                return null;
            }
            if(frets.Count==0)return unpitched.Count==0?null:prefix+String.Join("; ",unpitched.Distinct().ToArray())+mutedLength+ShortStringTechniqueCues(position,stringIndex)+".";
            return prefix+String.Join("; ",frets.Select(f=>(f==0?"open":"fret "+f)+", "+StringPitchAtTime(position,stringIndex,f)+ShortStringLength(position,stringIndex,f)).ToArray())+ShortStringTechniqueCues(position,stringIndex)+(frets.Count>1?". Multiple notes on this string; check full explanation.":".")+tieNotice;
        }
        private string ItalianShortStringLength(int position,int stringIndex,int fret=-1)
        {
            if(beatChart==null||beatChart.TimingIsInferred)return String.Empty;
            var lengths=new List<string>();
            for(int index=TimeStart(position);index<=TimeEnd(position);index++)
            {
                var step=beatChart.Beats[index];
                if(fret>=0&&(step.Frets==null||step.Frets.Length<=stringIndex||
                    step.Frets[stringIndex]!=fret))continue;
                foreach(var note in step.PlaybackNotes.Where(n=>n.StringIndex==stringIndex))
                {
                    if(note.Tie&&HasTieOrigin(step,note))continue;
                    string length=ItalianMusicReadout.Duration(note,step.PlaybackQuarter>=0);
                    if(note.Duration>0&&!lengths.Contains(length))lengths.Add(length);
                }
            }
            return lengths.Count==0?String.Empty:", "+String.Join(" / ",lengths.ToArray());
        }
        private string ChineseShortStringLength(int position,int stringIndex,int fret=-1)
        {
            if(beatChart==null||beatChart.TimingIsInferred)return String.Empty;
            var lengths=new List<string>();
            for(int index=TimeStart(position);index<=TimeEnd(position);index++)
            {
                var step=beatChart.Beats[index];
                if(fret>=0&&(step.Frets==null||step.Frets.Length<=stringIndex||
                    step.Frets[stringIndex]!=fret))continue;
                foreach(var note in step.PlaybackNotes.Where(n=>n.StringIndex==stringIndex))
                {
                    if(note.Tie&&HasTieOrigin(step,note))continue;
                    string length=StaffNotation.ChineseDuration(StaffNotation.WrittenDuration(note));
                    if(note.Duration>0&&!lengths.Contains(length))lengths.Add(length);
                }
            }
            return lengths.Count==0?String.Empty:", "+String.Join(" / ",lengths.ToArray());
        }
        private static string ChineseUnpitched(string value)
        {
            if(String.Equals(value,"muted",StringComparison.OrdinalIgnoreCase))return "闷音";
            var harmonic=System.Text.RegularExpressions.Regex.Match(value??"", @"^harmonic at fret (\d+)$",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if(harmonic.Success)return harmonic.Groups[1].Value+"品泛音";
            return value;
        }
        private static string ChineseShortTechniqueCues(string source)
        {
            if(String.IsNullOrEmpty(source))return String.Empty;
            var terms=new[]{
                new[]{"hammer-on/pull-off","击弦/勾弦"},
                new[]{"hammer-on","击弦"},
                new[]{"pull-off","勾弦"},
                new[]{"natural harmonic","自然泛音"},
                new[]{"artificial harmonic","人工泛音"},
                new[]{"ghost note","幽灵音"},
                new[]{"palm muted","手掌闷音"},
                new[]{"palm mute","手掌闷音"},
                new[]{"strong accent","强重音"},
                new[]{"detached legato","断连音"},
                new[]{"arpeggiated chord","琶音和弦"},
                new[]{"breath mark","呼吸记号"},
                new[]{"open string","空弦"},
                new[]{"slide up","上滑音"},
                new[]{"slide down","下滑音"},
                new[]{"up bow","上弓"},
                new[]{"down bow","下弓"},
                new[]{"staccatissimo","特断音"},
                new[]{"staccato","断音"},
                new[]{"spiccato","跳弓"},
                new[]{"tenuto","保持音"},
                new[]{"fermata","延长记号"},
                new[]{"caesura","停顿记号"},
                new[]{"harmonic","泛音"},
                new[]{"accent","重音"},
                new[]{"slide","滑音"},
                new[]{"bend","推弦"},
                new[]{"release","释放"},
                new[]{"vibrato","颤音"},
                new[]{"scoop","上滑入音"},
                new[]{"plop","下滑入音"},
                new[]{"doit","上滑出音"},
                new[]{"falloff","下滑出音"},
                new[]{"stopped","按弦"},
                new[]{"slur","连音线"},
                new[]{"tap","点弦"},
                new[]{"let ring","延音"}
            };
            string result=source;
            foreach(var term in terms)
                result=System.Text.RegularExpressions.Regex.Replace(result,
                    System.Text.RegularExpressions.Regex.Escape(term[0]),term[1],
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"to fret (\d+)","到$1品",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"written fingering (\d+)","书面指法$1",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"written accidental (\S+)","书面变音记号$1",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"notehead diamond","菱形符头",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"notehead x\b","叉形符头",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"notehead triangle","三角形符头",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"notehead slash","斜线符头",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"notehead square","方形符头",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"notehead (\S+)","符头$1",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"\(start\)","（开始）",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"\(stop\)","（结束）",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"\bstart\b","开始",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            result=System.Text.RegularExpressions.Regex.Replace(result,@"\bdestination\b","目标",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return result;
        }
        private static string ItalianShortTechniqueCues(string source)
        {
            if(String.IsNullOrEmpty(source))return String.Empty;
            var terms=new[]{
                new[]{"hammer-on/pull-off","legatura ascendente o discendente"},
                new[]{"hammer-on","legatura ascendente"},
                new[]{"pull-off","legatura discendente"},
                new[]{"ghost note","nota fantasma"},
                new[]{"palm muted","smorzata con il palmo"},
                new[]{"harmonic","armonico"},
                new[]{"accent","accento"},
                new[]{"slide","glissando"},
                new[]{"bend","bending"},
                new[]{"release","rilascio"}
            };
            string result=source;
            foreach(var term in terms)
                result=System.Text.RegularExpressions.Regex.Replace(result,
                    System.Text.RegularExpressions.Regex.Escape(term[0]),term[1],
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return result;
        }
        private string StringPitchAtTime(int position,int stringIndex,int fret)
        {
            if(beatChart!=null) {
                var notes=beatChart.Beats.Skip(TimeStart(position)).Take(TimeEnd(position)-TimeStart(position)+1)
                    .SelectMany(b=>b.PlaybackNotes).Where(n=>n.StringIndex==stringIndex&&(n.Fret<0||n.Fret==fret)).Select(n=>ReadingStringPitch(n.Midi, n)).Distinct().ToArray();
                if(notes.Length>0)return String.Join(" / ",notes);
            }
            return stringIndex<openMidiNotes.Length&&openMidiNotes[stringIndex]>=0?ReadingStringPitch(openMidiNotes[stringIndex]+fret):Loc.IsChinese?"未提供音高":"pitch not supplied";
        }
        private static string WrittenBeatLength(string speech)
        {
            var duration = System.Text.RegularExpressions.Regex.Match(speech ?? String.Empty,
                @"\b(?<amount>\d+(?:\.\d+)?)\s+beats?\b",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            double beats;
            if (!duration.Success || !Double.TryParse(duration.Groups["amount"].Value, NumberStyles.Float,
                CultureInfo.InvariantCulture, out beats)) return String.Empty;
            return StaffNotation.NumericDuration(beats);
        }

        private static readonly System.Text.RegularExpressions.Regex PitchOnlyRhythmDots =
            new System.Text.RegularExpressions.Regex(
                @"(?<![\w-])(?:(?:(?:double|triple)[ -])?dotted|\d+ dots)(?=\s*(?:;|(?:\s+Grace note\.)?\s*$))\s*;?\s*",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        private void PopulateTimeAndStrings(int choiceIndex,int preferredGlobalIndex,bool focusPositions)
        {
            if(choiceIndex<0 || choiceIndex>=measureChoices.Count)return;
            if(staticScoreRowsReady&&!buildingStaticScoreRows)
            {
                SelectStaticScoreRows(choiceIndex,preferredGlobalIndex,focusPositions);
                return;
            }
            var choice=measureChoices[choiceIndex];
            int position=preferredGlobalIndex>=0 && choice.PositionIndexes.Contains(preferredGlobalIndex)?preferredGlobalIndex:choice.PositionIndexes[0];
            position=TimeStart(position);
            int selectedRow=eventList.SelectedIndex;
            int priorPosition=selectedRow>=0&&selectedRow<visiblePositionIndexes.Count?visiblePositionIndexes[selectedRow]:-1;
            int selectedString=selectedRow>=0 && selectedRow<visibleStringIndexes.Count?visibleStringIndexes[selectedRow]:-1;
            int ordinal=0,total=0;
            foreach(int index in choice.PositionIndexes)if(TimeStart(index)==index){total++;if(index<=position)ordinal=total;}
            string timing,timingDuration=String.Empty;
            string extension=(savedSourceExtension??System.IO.Path.GetExtension(currentPath??String.Empty)).ToLowerInvariant();
            bool writtenTiming=beatChart!=null && (IsGuitarProPath("score"+extension) ||
                extension==".mscz" || extension==".mscx" || extension==".musicxml" ||
                extension==".xml" || extension==".mxl" || beatChart.IsMidiImport);
            if(writtenTiming)
            {
                var step=beatChart.Beats[position];
                var found=System.Text.RegularExpressions.Regex.Match(step.SpokenText??String.Empty,
                    @"\bbeat\s+\d+(?:\.\d+)?(?:\s+(?:and|e|a))?\b",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                timing=(found.Success?found.Value:"beat "+step.Beat);
                timingDuration=WrittenBeatLength(step.SpokenText);
            }
            else if(beatChart!=null && !IsPickingPdfChart() && extension!=".pdf")
                timing="beat "+beatChart.Beats[position].Beat+"";
            else
            {
                double estimate=beatChart==null?document.Events[position].EstimatedBeat:0;
                if(estimate<=0)estimate=Math.Min(4.75,Math.Max(1.0,
                    Math.Round((1.0+4.0*(ordinal-1)/Math.Max(1,total))*4.0)/4.0));
                timing=EstimatedBeatLabel(estimate);
            }
            timing=StaffNotation.NumericBeatLabel(timing);
            if(buildingStaticScoreRows)PrepareStaticReaderPosition(position);
            else PrepareReaderPosition(position);
            string heading;
            if(AppLocale.Language=="it-IT")
            {
                string positionBeat=beatChart!=null
                    ?beatChart.Beats[position].Beat.ToString("0.###",CultureInfo.InvariantCulture)
                    :timing.Replace("estimated beat ","").Replace("beat ","");
                heading=readerMeasureEntry
                    ?"Battuta "+choice.Number+(PositionHasNewAttack(position)?", movimento "+positionBeat:"")
                    :"Movimento "+positionBeat;
            }
            else if(Loc.IsChinese)
            {
                string beatNumber=BeatNumberFromTiming(timing);
                heading=readerMeasureEntry
                    ?(PositionHasNewAttack(position)
                        ?ChineseNarrationText.MeasureBeatHeading(choice.Number,beatNumber)
                        :ChineseNarrationText.MeasureHeading(choice.Number))
                    :ChineseNarrationText.BeatHeading(beatNumber);
            }
            else
                heading=readerMeasureEntry?"Measure "+choice.Number+
                    (PositionHasNewAttack(position)?", "+timing:""):
                    Char.ToUpperInvariant(timing[0])+timing.Substring(1);

            changingMeasure=true;
            if(!buildingStaticScoreRows)selectedMeasureIndex=choiceIndex;
            eventList.BeginUpdate();eventList.Items.Clear();visiblePositionIndexes.Clear();visibleStringIndexes.Clear();visibleScoreStaffs.Clear();
            bool stringRows=false,allStringLengths=true;
            for(int s=0;s<(beatChart==null?6:Math.Max(beatChart.SourceStringCount,beatChart.Beats.Skip(TimeStart(position)).Take(TimeEnd(position)-TimeStart(position)+1).Select(b=>b.Frets==null?0:b.Frets.Length).DefaultIfEmpty(0).Max()));s++)
            {
                bool hasDuration;
                string row=StringAtTime(position,s,true,out hasDuration);if(row==null)continue;
                stringRows=true;if(!hasDuration)allStringLengths=false;
                eventList.Items.Add(row);visiblePositionIndexes.Add(position);visibleStringIndexes.Add(s);
                visibleScoreStaffs.Add(StringStaffAtTime(position,s));
            }
            bool pitchRows=false;
            if(beatChart!=null){
                for(int i=TimeStart(position);i<=TimeEnd(position);i++)foreach(var note in beatChart.Beats[i].PlaybackNotes){
                    if(note.Tie && HasTieOrigin(beatChart.Beats[i],note))continue;
                    bool hasFret=note.StringIndex>=0 && note.StringIndex<1000 && beatChart.Beats[i].Frets!=null && beatChart.Beats[i].Frets.Length>note.StringIndex && beatChart.Beats[i].Frets[note.StringIndex]>=0;
                    if(hasFret)continue;
                    string pitch=ItalianMusicReadout.PitchLabel(ReadingPitch(note));
                    string row = pitch;
                    if (!recallStyleNavigation)
                    {
                        double sounding=SoundingDuration(beatChart.Beats[i],note);
                        if(AppLocale.Language=="it-IT")
                        {
                            row=(note.Tie?"Tenuta ":"")+pitch+", "+
                                ItalianMusicReadout.Duration(note,!beatChart.TimingIsInferred&&
                                    beatChart.Beats[i].PlaybackQuarter>=0);
                            if(note.Tie)row+=", tenuta da legatura";
                            if(sounding>note.Duration+0.000001)row+=", legata";
                            if(note.StringIndex>=0 && note.StringIndex<1000)row+=", corda "+(note.StringIndex+1);
                        }
                        else if(Loc.IsChinese)
                        {
                            row=(note.Tie?"保持 ":"")+pitch+"，"+StaffNotation.ChineseDuration(StaffNotation.WrittenDuration(note));
                            if(note.Tie)row+="，连音保持";
                            if(sounding>note.Duration+0.000001)row+="，连音";
                            if(note.StringIndex>=0 && note.StringIndex<1000)row+="，"+(note.StringIndex+1)+"弦";
                        }
                        else
                        {
                            row=(note.Tie?"Hold ":"")+pitch+", "+(note.IsGrace?"grace note":StaffNotation.WrittenDuration(note));
                            if(note.Tie)row+=", tied hold";
                            if(sounding>note.Duration+0.000001)row+=", tied";
                            if(note.StringIndex>=0 && note.StringIndex<1000)row+=", string "+(note.StringIndex+1);
                        }
                    }

                    if (showStaffAndVoiceLabels && !beatChart.IsMidiImport)
                    {
                        string staffHead;
                        if(Loc.IsChinese)staffHead="第"+note.SourceStaff+"谱表：";
                        else if(AppLocale.Language=="it-IT")staffHead="Pentagramma "+note.SourceStaff+": ";
                        else staffHead="Staff "+note.SourceStaff+": ";
                        row = String.IsNullOrWhiteSpace(note.SourceStaff) ? ScoreVoicePrefix(note.SourceStaff, note.SourceVoice) + row :
                            staffHead + ScoreVoicePrefix(note.SourceStaff, note.SourceVoice) + row;
                    }
                    eventList.Items.Add(row+(Loc.IsChinese?"。":"."));visiblePositionIndexes.Add(position);visibleStringIndexes.Add(1000+note.Midi);visibleScoreStaffs.Add(note.SourceStaff);pitchRows=true;
                }
                var restRows=new HashSet<string>();
                for(int i=TimeStart(position);i<=TimeEnd(position);i++)foreach(var rest in beatChart.Beats[i].PlaybackRests){
                    string row=AppLocale.Language=="it-IT"
                        ?(showStaffAndVoiceLabels&&!String.IsNullOrWhiteSpace(rest.SourceStaff)
                            ?"Pentagramma "+rest.SourceStaff+", "+
                                ScoreVoicePrefix(rest.SourceStaff,rest.SourceVoice):String.Empty)+
                            ItalianMusicReadout.Duration(rest,!beatChart.TimingIsInferred&&
                                beatChart.Beats[i].PlaybackQuarter>=0)+"."
                        :Loc.IsChinese
                        ?(showStaffAndVoiceLabels?StaffNotation.ChineseLabel(StaffNotation.Label(beatChart,beatChart.Beats[i].Bar,
                            rest.SourceStaff,rest.SourceVoice)):String.Empty)+StaffNotation.ChineseDuration(StaffNotation.WrittenDuration(rest))+"。"
                        :(showStaffAndVoiceLabels?StaffNotation.Label(beatChart,beatChart.Beats[i].Bar,
                            rest.SourceStaff,rest.SourceVoice):String.Empty)+StaffNotation.WrittenDuration(rest)+".";
                    if(!restRows.Add(row))continue;
                    eventList.Items.Add(row);visiblePositionIndexes.Add(position);visibleStringIndexes.Add(-1);visibleScoreStaffs.Add(rest.SourceStaff);
                }
            }
            bool restPresent=beatChart!=null&&Enumerable.Range(TimeStart(position),TimeEnd(position)-TimeStart(position)+1).Any(i=>beatChart.Beats[i].PlaybackRests.Count>0);
            if(AppLocale.Language!="it-IT"&&!pitchRows&&!restPresent&&timingDuration.Length>0&&
                (!stringRows||!allStringLengths))heading+=Loc.IsChinese?"；"+StaffNotation.ChineseDuration(timingDuration):"; "+timingDuration;
            var markings=new List<string>();
            var positionLyrics=new List<string>();
            var positionStrokes=new List<string>();
            var instructions=new List<string>();
            bool chordChangeAtTime=false;
            if(beatChart==null && position==choice.PositionIndexes[0] &&
                !String.IsNullOrWhiteSpace(choice.InferredChord))
            {
                bool several=choice.InferredChord.IndexOf(" or ",StringComparison.OrdinalIgnoreCase)>=0;
                string inferredMark;
                if(AppLocale.Language=="it-IT")
                    inferredMark=several
                        ?"Possibili accordi dedotti dalle note: "+choice.InferredChord+" (non scritti)"
                        :"Accordo dedotto "+choice.InferredChord+" (non scritto)";
                else if(Loc.IsChinese)
                    inferredMark=several
                        ?String.Format(Loc.T("Chord candidates from notes: {0} (not printed)"),choice.InferredChord)
                        :String.Format(Loc.T("Inferred chord {0} (not printed)"),choice.InferredChord);
                else
                    inferredMark=several
                        ?"Chord candidates from notes: "+choice.InferredChord+" (not printed)"
                        :"Inferred chord "+choice.InferredChord+" (not printed)";
                markings.Add(inferredMark);
                chordChangeAtTime=true;
            }
            int markStart=beatChart==null?position:TimeStart(position);
            int markEnd=beatChart==null?position:TimeEnd(position);
            for(int i=markStart;i<=markEnd;i++)
            {
                string speech=beatChart==null?document.Events[i].SpokenText:beatChart.Beats[i].SpokenText;
                if(beatChart!=null)
                {
                    var step=beatChart.Beats[i];
                    if(!PositionHasNewAttack(position)&&!String.IsNullOrWhiteSpace(step.NotationContext)&&
                        (i==0||step.NotationContext!=beatChart.Beats[i-1].NotationContext))
                    {
                        string notation=ReaderNotation(step.NotationContext);
                        markings.Add(AppLocale.Language=="it-IT"
                            ?ItalianNotationContext(notation,step.CurrentWrittenKeySignature)
                            :Loc.IsChinese?ChineseNotationContext(notation,step.CurrentWrittenKeySignature):notation);
                    }
                    if(!String.IsNullOrWhiteSpace(step.Section)&&(i==0||step.Section!=beatChart.Beats[i-1].Section))
                        markings.Add((AppLocale.Language=="it-IT"?"Sezione: ":Loc.IsChinese?"段落：":"Section: ")+ReaderNotation(step.Section));
                    positionStrokes.AddRange(AppLocale.Language=="it-IT"
                        ?WrittenPatterns.StrokeCues(step.WrittenStroke).Select(WrittenPatterns.ItalianStrokeCue)
                        :Loc.IsChinese?WrittenPatterns.StrokeCues(step.WrittenStroke).Select(WrittenPatterns.ChineseStrokeCue)
                        :WrittenPatterns.StrokeCues(step.WrittenStroke));
                    string instruction=ShortSourceInstructions(step);
                    var dynamic=NavigationDynamic.Match(instruction);
                    if(dynamic.Success)
                    {
                        markings.Add(NamedDynamicCue(dynamic.Groups["mark"].Value));
                        instruction=instruction.Substring(dynamic.Length).TrimStart();
                    }
                    if (recallStyleNavigation)
                        instruction = PitchOnlyRhythmDots.Replace(instruction, String.Empty).Trim().TrimEnd(';').TrimEnd();
                    if(!String.IsNullOrWhiteSpace(instruction))instructions.Add(instruction);
                    foreach(var cue in StructuredDynamics(step,extension))markings.Add(cue);
                    if(beatChart.TimingIsInferred && beatChart.ChordLyricCueVersion>=1 &&
                        step.Beat==1 && !String.IsNullOrWhiteSpace(step.ChordName))
                    {
                        markings.Add((AppLocale.Language=="it-IT"?"Accordo scritto ":Loc.IsChinese?String.Format(Loc.T("Printed chord {0}"),step.ChordName):"Printed chord ")+
                            (Loc.IsChinese?String.Empty:step.ChordName)+NashvilleForChord(i,step.ChordName));
                        chordChangeAtTime=true;
                    }
                    else if(step.IsChange && !String.IsNullOrWhiteSpace(step.ChordName))
                    {
                        markings.Add((AppLocale.Language=="it-IT"?"Cambio di accordo a ":Loc.IsChinese?String.Format(Loc.T("Chord change to {0}"),step.ChordName):"Chord change to ")+
                            (Loc.IsChinese?String.Empty:step.ChordName)+NashvilleForChord(i,step.ChordName));
                        chordChangeAtTime=true;
                    }
                    if(step.IsInferredChange && !String.IsNullOrWhiteSpace(step.InferredChordName))
                    {
                        markings.Add(AppLocale.Language=="it-IT"
                            ?"Possibile cambio a "+step.InferredChordName+" (dedotto dalle note)"
                            :Loc.IsChinese?String.Format(Loc.T("Possible change to {0} (inferred from notes)"),step.InferredChordName)
                            :"Possible change to "+step.InferredChordName+" (inferred from notes)");
                        chordChangeAtTime=true;
                    }
                    string lyric=NavigationLyric(step);
                    if(!String.IsNullOrWhiteSpace(lyric))
                    {
                        string label=(AppLocale.Language=="it-IT"
                            ?step.LyricIsVocal?"Testo cantato: ":"Testo sotto le note: "
                            :Loc.IsChinese?(step.LyricIsVocal?"歌词：":"音符下方的文字：")
                            :step.LyricIsVocal?"Lyrics: ":"Text beneath notes: ")+
                            lyric.Replace("\r\n"," / ");
                        if(!positionLyrics.Contains(label))positionLyrics.Add(label);
                    }
                }
                foreach(System.Text.RegularExpressions.Match repeat in System.Text.RegularExpressions.Regex.Matches(
                    speech??String.Empty,@"\brepeat (?:starts here|ends, count \d+)\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    markings.Add(AppLocale.Language=="it-IT"
                        ?repeat.Value.StartsWith("repeat starts",StringComparison.OrdinalIgnoreCase)
                            ?"La ripetizione inizia qui"
                            :"Fine ripetizione, "+System.Text.RegularExpressions.Regex.Match(repeat.Value,@"\d+").Value+" esecuzioni"
                        :Loc.IsChinese
                        ?repeat.Value.StartsWith("repeat starts",StringComparison.OrdinalIgnoreCase)
                            ?"反复从这里开始"
                            :"反复结束，共"+System.Text.RegularExpressions.Regex.Match(repeat.Value,@"\d+").Value+"遍"
                        :repeat.Value);
                if(beatChart==null||!System.Text.RegularExpressions.Regex.IsMatch(speech??String.Empty,@"\bstring\s+\d+\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                foreach(System.Text.RegularExpressions.Match mark in System.Text.RegularExpressions.Regex.Matches(
                    speech??String.Empty,
                    @"(?i)\b(?:hammer-on/pull-off(?: start| destination)?|hammer-on|pull-off|slide|bend|vibrato|harmonic|palm muted|ghost note|staccato|accent)\b"))
                    markings.Add(AppLocale.Language=="it-IT"
                        ?ItalianShortTechniqueCues(mark.Value):Loc.IsChinese?ChineseShortTechniqueCues(mark.Value):mark.Value);
            }
            if(markings.Count>0)
            {
                string cue=String.Join("; ",markings.Distinct(StringComparer.OrdinalIgnoreCase).ToArray())+".";
                if(chordChangeAtTime)
                {
                    eventList.Items.Insert(0,cue);visiblePositionIndexes.Insert(0,position);visibleStringIndexes.Insert(0,-1);visibleScoreStaffs.Insert(0,null);
                }
                else
                {
                    eventList.Items.Add(cue);visiblePositionIndexes.Add(position);visibleStringIndexes.Add(-1);visibleScoreStaffs.Add(null);
                }
            }
            if(instructions.Count>0) {
                eventList.Items.Add(String.Join(" ",instructions.Distinct()));
                visiblePositionIndexes.Add(position);visibleStringIndexes.Add(-1);visibleScoreStaffs.Add(null);
            }
            currentStrokeCue=String.Join("; ",positionStrokes.Distinct());
            // A linked tie with a genuine instruction gets that instruction only.
            // Never manufacture an extra musical event to fill an empty list.
            if(eventList.Items.Count==0 && beatChart!=null && !PositionHasNewAttack(position))
            {
                if(positionLyrics.Count>0){eventList.Items.Add(String.Join("; ",positionLyrics.ToArray())+".");positionLyrics.Clear();}
                else if(currentStrokeCue.Length>0){eventList.Items.Add(String.Empty);}
                else {eventList.EndUpdate();changingMeasure=false;currentScoreHeading=heading;return;}
                visiblePositionIndexes.Add(position);visibleStringIndexes.Add(-1);visibleScoreStaffs.Add(null);
            }
            if(eventList.Items.Count==0)
            {
                string summary=beatChart==null?document.Events[position].SpokenText:beatChart.Beats[position].SpokenText;
                if(String.IsNullOrWhiteSpace(summary))summary=beatChart==null?document.Events[position].Detail:beatChart.Beats[position].Detail;
                if (beatChart != null)
                    summary = ReaderNotation(WrittenPatterns.WithoutStrokeLabel(summary ?? String.Empty, beatChart.Beats[position].WrittenStroke));
                if(System.Text.RegularExpressions.Regex.IsMatch(summary??"",@"\brest\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    summary=AppLocale.Language=="it-IT"?"Pausa.":Loc.IsChinese?"休止。":"Rest.";
                if(String.IsNullOrWhiteSpace(summary))
                    summary=beatChart!=null && !String.IsNullOrWhiteSpace(beatChart.Beats[position].ChordName)
                        ?beatChart.Beats[position].ChordName+NashvilleForChord(position,beatChart.Beats[position].ChordName)+
                            (AppLocale.Language=="it-IT"?" accordo.":Loc.IsChinese?"和弦。":" chord.")
                        :AppLocale.Language=="it-IT"
                            ?"Posizione senza altezza indicata. Leggere la spiegazione completa."
                            :Loc.IsChinese?"无音高位置。请读完整说明。"
                            :"Unpitched position. Read the full explanation.";
                eventList.Items.Add(Brief(Loc.IsChinese?TranslateBeatChartDisplay(summary):summary,240));visiblePositionIndexes.Add(position);visibleStringIndexes.Add(-1);visibleScoreStaffs.Add(null);
            }
            int nextRow=chordChangeAtTime?0:selectedString>=0?visibleStringIndexes.IndexOf(selectedString):-1;
            if(nextRow<0)nextRow=0;
            if(currentStrokeCue.Length>0 && (buildingStaticScoreRows||priorPosition!=position))nextRow=0;
            // JAWS and Braille receive the new location in the selected native list
            // item, even when the same string and fret repeat at the next beat.
            int lyricRow=buildingStaticScoreRows?0:nextRow;
            if (positionLyrics.Count > 0)
            {
                string lyrics = String.Join("; ", positionLyrics) + ".";
                if (recallStyleNavigation && visibleStringIndexes[lyricRow] >= 0)
                {
                    eventList.Items.Add(lyrics);
                    visiblePositionIndexes.Add(position);
                    visibleStringIndexes.Add(-1);
                    visibleScoreStaffs.Add(null);
                }
                else
                    eventList.Items[lyricRow] = Convert.ToString(eventList.Items[lyricRow]) + " " + lyrics;
            }
            int headingRow=currentStrokeCue.Length>0?0:nextRow;
            if (!recallStyleNavigation || visibleStringIndexes[headingRow] < 0)
                eventList.Items[headingRow]=HeadingWithStroke(heading,currentStrokeCue)+HeadingSeparator()+eventList.Items[headingRow];
            eventList.SelectedIndex=nextRow;
            eventList.EndUpdate();
            currentScoreHeading=heading;
            if(buildingStaticScoreRows){changingMeasure=false;return;}
            string caption;
            if(AppLocale.Language=="it-IT"){
            string listName="Note e accordi";
            if(eventList.AccessibleName!=listName)eventList.AccessibleName=listName;
            eventList.AccessibleDescription=(pitchRows?"Freccia su e gi\u00f9 leggono le note simultanee. ":"Freccia su e gi\u00f9 leggono le corde dello stesso momento. ")+
                    "Freccia sinistra e destra seguono il pentagramma selezionato alla nota successiva o precedente, quando disponibile; altrimenti scorrono la musica. Ctrl+freccia sinistra e destra spostano di battuta. Tab legge la spiegazione completa.";
            caption=pitchRows?"Note del movimento. Su/Gi\u00f9: note; Sinistra/Destra: pentagramma selezionato quando disponibile."
                    :"Corde del movimento. Su/Gi\u00f9: corde; Sinistra/Destra: pentagramma selezionato quando disponibile.";
            }
            else{
            if(Loc.AccessibleNameOriginal(eventList)!="Notes and chords")Loc.SetAccessibleName(eventList,"Notes and chords");
            Loc.SetAccessibleDescription(eventList,(pitchRows?"Up and Down read simultaneous score notes at this time. ":"Up and Down read strings at this same time. ")+"Left and Right follow the selected staff to its next or previous new note when available; otherwise they move through score time. Ctrl Left and Right jump by measure. Tab reads the full explanation.");
            caption=pitchRows?Loc.T("Notes at this beat. Up/Down: notes; Left/Right: selected staff when available.")
                    :Loc.T("Strings at this beat. Up/Down: strings; Left/Right: selected staff when available.");
            }
            if(listLabel.Text!=caption)listLabel.Text=caption;
            changingMeasure=false;
            bool priorProgrammatic=programmaticScoreSelection;
            programmaticScoreSelection=true;
            try{OnSelectionChanged(eventList,EventArgs.Empty);}
            finally{programmaticScoreSelection=priorProgrammatic;}
            if(focusPositions&&!eventList.Focused)eventList.Focus();
        }
        private string SelectedStringStatus()
        {
            string selected=Convert.ToString(eventList.SelectedItem);
            return selected.StartsWith(currentScoreHeading+". ",StringComparison.Ordinal)
                || selected.StartsWith(currentScoreHeading+"。",StringComparison.Ordinal)
                || selected.StartsWith(currentScoreHeading+"; ",StringComparison.Ordinal)
                || selected.StartsWith(currentScoreHeading+"；",StringComparison.Ordinal)
                ? selected : currentScoreHeading+HeadingSeparator()+selected;
        }
        private static string HeadingWithStroke(string heading,string cue)
        {
            return cue.Length==0?heading:heading+(Loc.IsChinese?"；":"; ")+cue;
        }
        // Separator between a composed heading and the row text that
        // follows it in the same list item.
        private static string HeadingSeparator()
        {
            return Loc.IsChinese?"。":". ";
        }
    }
}



