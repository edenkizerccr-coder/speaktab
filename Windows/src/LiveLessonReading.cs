using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace AccessibleGuitarTabReader
{
    public sealed partial class ReaderForm
    {
        private string LivePosition(int index)
        {
            if(index<0 || index>=PositionCount())return "Outside the supplied reading.";
            var text=new StringBuilder("Measure "+MeasureAt(index)+", "+
                (beatChart==null?TextTabBeatLabel(index):"beat "+beatChart.Beats[index].Beat)+". ");
            if(beatChart!=null)
            {
                var s=beatChart.Beats[index];text.Append("Section: ").Append(s.Section).Append(". Printed chord: ").Append(s.ChordName).Append(". Inferred chord (not printed): ").Append(s.InferredChordName).Append(". ");
                text.Append(s.WrittenMeterNumerator>0&&s.WrittenMeterDenominator>0?"Written time signature: "+s.WrittenMeterNumerator+"/"+s.WrittenMeterDenominator+". Preserve this meter; feel, accents, triplets and swing do not authorize changing it. ":"Written time signature is not established in this reading. Do not infer it from feel or event count. ");
                text.Append(s.PlaybackQuarter>=0?"Score timestamp (quarter notes from start): "+s.PlaybackQuarter+". ":"Exact rhythmic duration is not established. ");
                if(s.Frets!=null && s.Frets.Any(f=>f>=0))text.Append("Supplied frets high to low: ").Append(String.Join(",",s.Frets)).Append(". ");
                else text.Append("Staff notation: no guitar string or fret choices supplied. ");
                text.Append("NOTE EVENT EVIDENCE: each duration belongs to this written segment. NEW ATTACK means sound the note again even when its pitch repeats. A tie starts only at the event marked tie starts here; never move its start to an earlier event or measure. Chord Hold wording below describes harmony, not proof of a held note. ");
                foreach(var n in s.PlaybackNotes)text.Append((n.StringIndex<0?StaffNotation.Label(beatChart,MeasureAtPosition(index),n.SourceStaff,n.SourceVoice):"")+StaffNotation.WrittenPitch(n,true)+", "+StaffNotation.WrittenDuration(n)+(n.Tie?", TIED CONTINUATION: hold, no new attack":", NEW ATTACK: sound this note here")+(n.TieStart?", tie starts here":(n.Tie?", tie ends here":" , no written tie at this event"))+". ");
                text.Append(TieDurationEvidence(index));
                text.Append(StaffCoordination(index)).Append(" ");
                text.Append(s.Detail).Append(" ").Append(s.SpokenText);
            }
            else {var s=document.Events[index];text.Append("Strings sounding together are listed at this beat. Timing metadata: exact rhythmic duration is not established; the student has an opening notice, so do not repeat estimated beat during navigation or explanation. Frets high to low: ").Append(String.Join(",",s.Frets)).Append(". ").Append(s.Detail);}
            text.Append(TeacherPracticeNote(index));
            return text.ToString();
        }
        private string ReadLiveMeasures(int first,int last,int offset)
        {
            var body=new StringBuilder();int count=0;
            for(int i=0;i<PositionCount();i++)if(MeasureAt(i)>=first&&MeasureAt(i)<=last){body.AppendLine(LivePosition(i));count++;}
            if(count==0)return "No supplied positions for these measure numbers. The source may use phrase numbering instead of verified musical bars.";
            if(offset<0||offset>=body.Length)return "start_character is outside this measure data. Start at 0. Reading unchanged.";
            int length=LiveGuitarTeacher.BoundedLength(body.ToString(),offset,6000),next=offset+length;bool complete=next==body.Length;
            return "Requested supplied measure numbers "+first+" through "+last+". Total supplied positions: "+count+". Repeated measure labels retain source order.\n"+
                "Measure data characters "+offset+" through "+(next-1)+" of "+body.Length+". "+(complete?"COMPLETE: all remaining measure data supplied. No continuation question is needed.":"PAGE: additional measure data remains; retrieve it internally before completing the explanation. next_start_character: "+next+". Use the same measure range. Do not ask the student whether to continue.")+"\nBEGIN MEASURE DATA\n"+body.ToString(offset,length);
        }
        private string BuildLiveLessonContext()
        {
            if (PositionCount() == 0 && IsReadOnlyTextSource())
            {
                var context = new StringBuilder();
                context.AppendLine("Opened text source. Printed Nashville numbers are chord degrees when the chart identifies them as chord symbols; do not assume all numbers are beat counts or frets. Printed chord symbols and lyrics are source facts when present. No musical bars, beats, note pitches or voicings have been verified. Explain only the supplied material and do not invent timing.");
                context.AppendLine("The Reader offers Ctrl+1 for the complete text and Ctrl+Alt+Y for a recognized number-and-lyric source line. A source line is not a verified musical measure.");
                context.AppendLine("Recognized number-and-lyric source lines: " + SuppliedTextChart.Read(sourceBox.Text).Count + ".");
                context.AppendLine(WorkspaceContext());
                context.AppendLine(LocalStudyContext());
                int supplied = Math.Min(sourceBox.Text.Length, 10000);
                context.AppendLine(supplied == sourceBox.Text.Length ? "Complete opened source text:" :
                    "Beginning of opened source text only; later text remains in Ctrl+1 in the Reader:");
                context.Append(sourceBox.Text.Substring(0, supplied));
                return context.ToString();
            }
            if(PositionCount()==0)return "No song is loaded. General music questions and exercise or drum practice are welcome."+WorkspaceContext()+LocalStudyContext();
            int selected=Math.Max(0,SelectedGlobalIndex());
            var text=new StringBuilder();text.AppendLine("Loaded song: "+(beatChart==null?document.Title:beatChart.Title)+". "+measureChoices.Count+" measure entries; "+PositionCount()+" source positions.");
            text.AppendLine("Selected measure: "+MeasureAt(selected)+"; source position "+(selected+1)+". Use get_measures for complete notes and follow every continuation page.");
            text.AppendLine(InstrumentReadingContext());
            text.AppendLine(WorkspaceContext());text.AppendLine(LocalStudyContext());text.AppendLine(drumStatus);
            if(PianoStaffs().Count>0)text.AppendLine(PianoStaffState());
            if(ScoreGridStaffs().Count>1)text.AppendLine("In the score list, Up and Down Arrow move through every item at the current beat. Left and Right Arrow follow the selected item's staff to its previous or next new note, skipping beats without one. Navigate > Score time > Previous or Next beat across all staves moves in shared score time.");
            text.AppendLine(lessonReference==null?"No alternate reference attached.":"Separate alternate reference attached: "+lessonReference.Label+". Call get_reference_reading to compare; it may be a different arrangement.");
            if(!String.IsNullOrWhiteSpace(lastLessonRepair))text.AppendLine("Last conversational correction result: "+lastLessonRepair);
            if(lessonRepairBusy)text.AppendLine("A requested conversational correction is running. It has not been applied yet. Continue discussing the music; do not claim completion.");
            text.AppendLine("Screen selection is context, not proof of what the student last played. Trust the student's described location; use tools for other measures and chord occurrences. Ask one short clarification when ambiguous. Do not require the student to move the cursor before answering.");
            if(beatChart==null||StaffNotation.Instrument(beatChart)=="Guitar")text.AppendLine("Open string MIDI pitches high to low: "+String.Join(",",openMidiNotes)+". Capo setting: "+textCapo+". Verify ambiguous tuning/capo before suggesting shapes. Negative fret values mean no supplied pitched note, not a mute instruction.");
            text.AppendLine("Current screen selection: measure "+MeasureAt(selected)+", source position "+(selected+1)+". Detailed notes are available with get_measures; retrieve all pages before a full explanation.");
            if(beatChart!=null)text.AppendLine("Import limitations: "+beatChart.ImportNotice+(beatChart.TimingIsInferred?" Timing is inferred for practice.":""));
            else text.AppendLine("Plain text tab may use one barline for an entire phrase. A displayed measure or 25 positions does not prove a real musical bar has that many beats. Do not invent barlines or rhythm.");
            int measure=MeasureAt(selected);
            text.AppendLine("Use get_measures for measure "+measure+" or the student's requested range. Begin start_character at 0, then follow next_start_character until COMPLETE. Continue internally without asking permission. All source positions remain available, including later measures.");
            return LiveGuitarTeacher.BoundedText(text.ToString(),4000);
        }
        private string ReadLiveLessonTool(string name,string arguments)
        {
            if(name=="get_app_help") {
                var helpArgs=new JavaScriptSerializer().DeserializeObject(String.IsNullOrWhiteSpace(arguments)?"{}":arguments) as Dictionary<string,object>;
                return BuildAppHelp(InAppRemediation.Str(helpArgs,"query"));
            }
            if(name=="get_teaching_materials")return TeachingLibrary.Query(arguments);
            if(name=="get_app_manual")return SpeakTabAppGuide.ManualPage(arguments);
            if(name=="get_reference_reading")
            {
                if(lessonReference==null)return "No alternate reference is attached. Offer attach_reference_file for a local file or find_lesson_material for a public source; do not claim to have read a nonexistent reference.";
                var range=new JavaScriptSerializer().DeserializeObject(String.IsNullOrWhiteSpace(arguments)?"{}":arguments) as Dictionary<string,object>;
                if(range!=null && range.ContainsKey("start_measure") && range.ContainsKey("end_measure")){int first=Convert.ToInt32(range["start_measure"]),last=Convert.ToInt32(range["end_measure"]);if(first<1||last<first||(long)last-first>7)return "Request one to eight measures at a time.";return lessonReference.ReadContext(first,last,60000);}
                return lessonReference.ReadContext(60000);
            }
            if(name=="get_current_reading")return BuildLiveLessonContext();
            if(PositionCount()==0)return "No song loaded.";
            var args=new JavaScriptSerializer().DeserializeObject(arguments) as Dictionary<string,object>;
            if(args==null)return "Invalid query.";
            if(name=="get_measures")
            {
                int first=Convert.ToInt32(args["start_measure"]),last=Convert.ToInt32(args["end_measure"]);
                if(first<1 || last<first || (long)last-first>7)return "Request between one and eight measures at a time, with positive measure numbers.";
                int offset=0;object cursor;
                if(args.TryGetValue("start_character",out cursor)&&(cursor==null||cursor is bool||cursor is double||!Int32.TryParse(Convert.ToString(cursor),out offset)||offset<0))return "Use a nonnegative whole start_character. Reading unchanged.";
                return ReadLiveMeasures(first,last,offset);
            }

            if(name=="find_chord_occurrences")
            {
                string chord=Convert.ToString(args["chord"]).Trim();if(chord.Length==0 || chord.Length>40)return "Supply one chord name.";
                if(beatChart==null)return "This text tab has no indexed printed chord symbols. Use get_measures and infer harmony from the supplied notes only when justified; label it as inference. Do not invent a second named chord occurrence.";
                var text=new StringBuilder("Chord runs matching "+chord+" in supplied order. A run means an uninterrupted chord label, not every strum. Repeated strums within one run need clarification. No repeat-sign expansion is implied. Screen position "+(Math.Max(0,SelectedGlobalIndex())+1)+".\n");
                string previous="";int matches=0;
                for(int i=0;i<beatChart.Beats.Count;i++)
                {
                    var s=beatChart.Beats[i];string current=String.IsNullOrWhiteSpace(s.ChordName)?s.InferredChordName:s.ChordName;
                    string origin=String.IsNullOrWhiteSpace(s.ChordName)?"inferred":"printed";
                    if(String.Equals(current,chord,StringComparison.OrdinalIgnoreCase) && !String.Equals(previous,current,StringComparison.OrdinalIgnoreCase))
                    {
                        matches++;text.AppendLine("Occurrence "+matches+" ("+origin+"): "+LivePosition(i));
                        int next=i+1;while(next<beatChart.Beats.Count && String.Equals(String.IsNullOrWhiteSpace(beatChart.Beats[next].ChordName)?beatChart.Beats[next].InferredChordName:beatChart.Beats[next].ChordName,current,StringComparison.OrdinalIgnoreCase))next++;
                        text.AppendLine(next<PositionCount()?"Next chord run: "+LivePosition(next):"No later chord run in supplied order.");
                        if(text.Length>50000){text.AppendLine("Further matches omitted. Ask for measures around the relevant section.");break;}
                    }
                    previous=current;
                }
                if(matches==0)text.AppendLine("No matching indexed chord run. This does not prove the chord is not played; the reading may lack labels.");
                return text.ToString();
            }
            return "Unsupported read-only reading query.";
        }
    }
}


