using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace AccessibleGuitarTabReader
{
    public static partial class MusicXmlLoader
    {
        private sealed class CorrectionNote
        {
            public XmlElement Element;
            public decimal Duration, Onset, Beat;
            public int Measure, MeasureIndex;
            public string Staff { get { return FirstNonEmpty(Inner(Child(Element,"staff")), "1"); } }
            public string Voice { get { return FirstNonEmpty(Inner(Child(Element,"voice")), "1"); } }
            public XmlNode Technical { get { return Child(Child(Element,"notations"),"technical"); } }
            public string StringNumber { get { return Inner(Child(Technical,"string")); } }
            public string Describe(bool includeMeasure = true)
            {
                if (Loc.IsChinese)
                {
                    string zhSound = Child(Element,"rest") != null ? "休止" :
                        FirstNonEmpty(PitchName(Child(Element,"pitch")), "无音高音符");
                    string zhFingering = StringNumber.Length == 0 ? "" :
                        "，" + StringNumber + "弦，" + Inner(Child(Technical,"fret")) + "品";
                    string zhTies = HasTie(Element,"start") ? "，连音向前" : "";
                    if (HasTie(Element,"stop")) zhTies += "，自前一音连音";
                    string zhLocation = (includeMeasure ? "第" + Measure + "小节，第" : "第") +
                        Beat.ToString("0.########",CultureInfo.InvariantCulture) + "拍";
                    return zhLocation + "。" + zhSound + zhFingering + "，" +
                        Duration.ToString("0.########",CultureInfo.InvariantCulture) + "拍" + zhTies +
                        "，第" + Staff + "谱表，第" + Voice + "声部。";
                }
                string sound = Child(Element,"rest") != null ? "Rest" :
                    FirstNonEmpty(PitchName(Child(Element,"pitch")), "Unpitched note");
                string fingering = StringNumber.Length == 0 ? "" :
                    ", string " + StringNumber + ", fret " + Inner(Child(Technical,"fret"));
                string ties = HasTie(Element,"start") ? ", ties forward" : "";
                if (HasTie(Element,"stop")) ties += ", tied from previous";
                string location = (includeMeasure ? "Measure " + Measure + ", beat " : "Beat ") +
                    Beat.ToString("0.########",CultureInfo.InvariantCulture);
                return location + ". " + sound + fingering + ", " +
                    Duration.ToString("0.########",CultureInfo.InvariantCulture) +
                    (Duration==1 ? " quarter-note beat" : " quarter-note beats") + ties +
                    ", staff " + Staff + ", voice " + Voice + ".";
            }
        }

        internal enum CorrectionKind { Pitch, Fret, Rest, Tie }

        internal sealed class CorrectionPreview
        {
            internal readonly XmlDocument Score;
            public readonly string Summary;
            internal CorrectionPreview(XmlDocument score,string summary) { Score=score; Summary=summary; }

            public void Save(string path)
            {
                string destination=Path.GetFullPath(path);
                string stage=destination+".writing-"+Guid.NewGuid().ToString("N");
                try
                {
                    using (var stream=new FileStream(stage,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                        Score.Save(stream);
                    File.Move(stage,destination);
                }
                finally { if (File.Exists(stage)) File.Delete(stage); }
            }
        }

        internal sealed class CorrectionSession
        {
            private readonly XmlDocument original;
            private readonly int partIndex, measureIndex;
            public readonly string PartName;
            public readonly string[] Choices;
            public readonly int InitialChoice;

            public CorrectionSession(string path,int partIndex,int measureIndex,double selectedQuarter)
            {
                string extension=Path.GetExtension(path).ToLowerInvariant();
                ScoreComposer.Require(extension==".musicxml"||extension==".xml",
                    "Open an uncompressed MusicXML score with Ctrl+O. Then choose Correct music in a copy.");
                var file=new FileInfo(path);
                ScoreComposer.Require(file.Exists&&file.Length<=MaxFileBytes,"Open an available MusicXML file up to 25 MB.");
                original=ReadPlain(path);
                ScoreComposer.Require(original.DocumentElement!=null&&original.DocumentElement.LocalName=="score-partwise",
                    "This correction needs a partwise MusicXML score.");
                this.partIndex=partIndex;
                this.measureIndex=measureIndex;
                var part=ReadPart(original,partIndex,true);
                PartName=part.Name;
                var notes=MeasureNotes(part,measureIndex).ToArray();
                ScoreComposer.Require(notes.Length>0,"This measure has no timed note or rest to correct.");
                Choices=notes.Select(n=>n.Describe(false)).ToArray();
                InitialChoice=Math.Max(0,Array.FindIndex(notes,n=>Math.Abs((double)n.Onset-selectedQuarter)<.000001));
            }

            public CorrectionPreview Preview(int choice,CorrectionKind operation,string value)
            {
                var copy=(XmlDocument)original.CloneNode(true);
                var part=ReadPart(copy,partIndex,true);
                var note=MeasureNotes(part,measureIndex).ElementAt(choice);
                string before=note.Describe();
                string nextBefore=null, nextAfter=null;
                switch(operation)
                {
                    case CorrectionKind.Pitch:
                        ScoreComposer.Require(note.StringNumber.Length==0,"For a fretted note, choose Change fret and pitch.");
                        SetPitch(note,value);
                        break;
                    case CorrectionKind.Fret:
                        var fret=Child(note.Technical,"fret");
                        var pitch=Child(note.Element,"pitch");
                        int previous=Number(Inner(fret),-1), replacement;
                        ScoreComposer.Require(fret!=null&&note.StringNumber.Length>0&&previous>=0&&pitch!=null,
                            "Choose a pitched note with a supplied string and fret.");
                        ScoreComposer.Require(Child(note.Technical,"harmonic")==null&&Child(note.Technical,"bend")==null,
                            "Choose an ordinary fretted note for this correction.");
                        if (!Int32.TryParse(value,NumberStyles.None,CultureInfo.InvariantCulture,out replacement)||replacement<0||replacement>36)
                            throw new InvalidOperationException("Enter a fret number from 0 through 36.");
                        int newPitch=ScoreComposer.Pitch(PitchName(pitch))+replacement-previous;
                        ScoreComposer.Require(newPitch>=0&&newPitch<=127,"That fret would put this note outside the supported pitch range.");
                        SetPitch(note,ScoreComposer.PitchName(newPitch));
                        fret.InnerText=replacement.ToString(CultureInfo.InvariantCulture);
                        break;
                    case CorrectionKind.Rest:
                        MakeRest(note);
                        break;
                    case CorrectionKind.Tie:
                        var target=FindTieTarget(part,note);
                        nextBefore=target.Describe();
                        InsertTie(note.Element,"start");
                        InsertTie(target.Element,"stop");
                        nextAfter=target.Describe();
                        break;
                }
                string after=note.Describe();
                ScoreComposer.Require(before!=after,"This choice leaves the note as it is.");
                var checkedPart=ReadPart(copy,partIndex,false);
                BeatChart verified;
                string error;
                ScoreComposer.Require(MakeChart(PartName,checkedPart,partIndex,out verified,out error),
                    "The corrected copy could not be read. "+error);
                string report=PartName+"\r\n\r\nBefore\r\n"+before+"\r\n\r\nAfter\r\n"+after;
                if (nextBefore!=null) report+="\r\n\r\nFollowing note before\r\n"+nextBefore+"\r\n\r\nFollowing note after\r\n"+nextAfter;
                return new CorrectionPreview(copy,report);
            }
        }

        private static Part ReadPart(XmlDocument document,int index,bool capture)
        {
            var parts=ReadParts(document.DocumentElement,capture).Where(p=>p.Measures.Count>0).ToArray();
            ScoreComposer.Require(index>=0&&index<parts.Length,"Reopen the score and select its musical part first.");
            return parts[index];
        }

        private static IEnumerable<CorrectionNote> MeasureNotes(Part part,int index)
        {
            ScoreComposer.Require(index>=0&&index<part.Measures.Count,"Choose a measure in the open score.");
            var measure=part.Measures[index];
            decimal offset=part.Measures.Take(index).Sum(m=>m.EndQuarter);
            foreach (var position in measure.Positions.Values.Where(p=>p.CorrectionNotes!=null))
                foreach (var note in position.CorrectionNotes)
                {
                    note.Measure=measure.Number;
                    note.MeasureIndex=index;
                    note.Beat=1+position.Quarter*measure.Denominator/4;
                    note.Onset=offset+position.Quarter;
                    yield return note;
                }
        }

        private static bool HasTie(XmlNode note,string type)
        {
            return Children(note,"tie").Concat(Children(Child(note,"notations"),"tied"))
                .Any(t=>Attribute(t,"type")==type||Attribute(t,"type")=="continue");
        }

        private static XmlElement Element(XmlNode parent,string name,string text="")
        {
            var element=parent.OwnerDocument.CreateElement(parent.Prefix,name,parent.NamespaceURI);
            element.InnerText=text;
            return element;
        }

        private static void SetPitch(CorrectionNote note,string name)
        {
            ScoreComposer.Require(!HasTie(note.Element,"start")&&!HasTie(note.Element,"stop"),
                "This note belongs to a tie. Change the tied passage together in a score editor.");
            var existing=Child(note.Element,"pitch")??Child(note.Element,"rest");
            ScoreComposer.Require(existing!=null&&Attribute(existing,"measure")!="yes",
                "Choose a pitched note or a rest with an individual duration.");
            int alter,octave;
            string step;
            ScoreComposer.Pitch(name.Trim(),out step,out alter,out octave);
            var pitch=Element(note.Element,"pitch");
            pitch.AppendChild(Element(pitch,"step",step));
            if (alter!=0) pitch.AppendChild(Element(pitch,"alter",alter.ToString(CultureInfo.InvariantCulture)));
            pitch.AppendChild(Element(pitch,"octave",octave.ToString(CultureInfo.InvariantCulture)));
            note.Element.ReplaceChild(pitch,existing);
            var accidental=Child(note.Element,"accidental");
            if (accidental!=null) note.Element.RemoveChild(accidental);
        }

        private static void MakeRest(CorrectionNote note)
        {
            var element=note.Element;
            var pitch=Child(element,"pitch");
            XmlNode following=element.NextSibling;
            while (following!=null&&following.NodeType!=XmlNodeType.Element) following=following.NextSibling;
            bool chord=Child(element,"chord")!=null||(following!=null&&following.LocalName=="note"&&Child(following,"chord")!=null);
            ScoreComposer.Require(pitch!=null&&!chord&&!HasTie(element,"start")&&!HasTie(element,"stop")&&
                Child(element,"notations")==null&&Child(element,"lyric")==null,
                "Choose a single untied note without lyrics or attached techniques to replace with a rest.");
            element.ReplaceChild(Element(element,"rest"),pitch);
            var accidental=Child(element,"accidental");
            if (accidental!=null) element.RemoveChild(accidental);
            foreach (var stem in Children(element,"stem").ToArray()) element.RemoveChild(stem);
        }

        private static CorrectionNote FindTieTarget(Part part,CorrectionNote note)
        {
            string pitch=PitchName(Child(note.Element,"pitch"));
            ScoreComposer.Require(pitch.Length>0&&!HasTie(note.Element,"start"),"Choose a pitched note without an existing tie forward.");
            int measure=note.MeasureIndex;
            var notes=MeasureNotes(part,measure);
            if (measure+1<part.Measures.Count) notes=notes.Concat(MeasureNotes(part,measure+1));
            var possible=notes.Where(n=>n.Onset==note.Onset+note.Duration&&n.Staff==note.Staff&&n.Voice==note.Voice&&
                n.StringNumber==note.StringNumber&&Inner(Child(n.Technical,"fret"))==Inner(Child(note.Technical,"fret"))&&
                PitchName(Child(n.Element,"pitch"))==pitch&&
                PitchAlteration(n.Element)==PitchAlteration(note.Element)&&!HasTie(n.Element,"stop")).ToArray();
            ScoreComposer.Require(possible.Length==1,"A tie needs one matching pitch directly after this note on the same staff, rhythm line and string.");
            return possible[0];
        }

        private static decimal PitchAlteration(XmlNode note)
        {
            var value=Inner(Child(Child(note,"pitch"),"alter"));
            return value.Length==0 ? 0 : Decimal.Parse(value,NumberStyles.Number,CultureInfo.InvariantCulture);
        }

        private static void InsertTie(XmlElement note,string type)
        {
            var tie=Element(note,"tie");
            tie.SetAttribute("type",type);
            var duration=Child(note,"duration");
            ScoreComposer.Require(duration!=null,"A tie needs notes with explicit MusicXML durations.");
            if (type=="stop") note.InsertAfter(tie,duration);
            else note.InsertAfter(tie,Children(note,"tie").LastOrDefault()??duration);
            var notation=Child(note,"notations");
            if (notation==null)
            {
                notation=Element(note,"notations");
                var lyricOrPlay=Child(note,"lyric")??Child(note,"play")??Child(note,"listen");
                if (lyricOrPlay==null) note.AppendChild(notation);
                else note.InsertBefore(notation,lyricOrPlay);
            }
            var tied=Element(notation,"tied");
            tied.SetAttribute("type",type);
            notation.PrependChild(tied);
        }
    }

    public sealed partial class ReaderForm
    {
        private void CorrectMusicInCopy()
        {
            try
            {
                int position=SelectedGlobalIndex();
                ScoreComposer.Require(beatChart!=null&&position>=0&&position<beatChart.Beats.Count&&!String.IsNullOrEmpty(currentPath),
                    "Open the MusicXML score and move to the measure you want to correct.");
                int measure=beatChart.PlaybackMeasures.FindIndex(m=>m.FirstStep<=position&&position<m.AfterStep);
                var session=new MusicXmlLoader.CorrectionSession(currentPath,beatChart.SelectedPartIndex,measure,beatChart.Beats[position].PlaybackQuarter);
                string heading="Correct music in a copy. "+session.PartName+", measure "+beatChart.Beats[position].Bar;
                using (var dialog=new ComposerFields(heading,"Review correction"))
                {
                    var note=dialog.Choice("Note or rest to correct",session.Choices,session.Choices[session.InitialChoice]);
                    note.SelectedIndex=session.InitialChoice;
                    var operation=dialog.Choice("Correction",new[]{"Change pitch","Change fret and pitch","Replace with a rest","Tie to the next matching note"},"Change pitch");
                    var value=dialog.TextField("New pitch or fret","");
                    operation.SelectedIndexChanged+=delegate { dialog.ShowField(value,operation.SelectedIndex<2); };
                    dialog.Shown+=delegate { note.Focus(); };
                    dialog.Accept=delegate
                    {
                        var proposal=session.Preview(note.SelectedIndex,(MusicXmlLoader.CorrectionKind)operation.SelectedIndex,value.Text.Trim());
                        using (var review=new ComposerFields("Review score correction","Choose file for corrected copy"))
                        {
                            var report=review.TextField("Before and after",proposal.Summary,true);
                            report.ReadOnly=true;
                            report.Height=265;
                            review.Shown+=delegate { report.Focus(); report.Select(0,0); };
                            if (review.ShowDialog(dialog)!=DialogResult.OK) return false;
                        }
                        using (var save=new SaveFileDialog { Title=Loc.T("Save corrected MusicXML copy"),
                            Filter="MusicXML score (*.musicxml)|*.musicxml",DefaultExt="musicxml",AddExtension=true,
                            FileName=Path.GetFileNameWithoutExtension(currentPath)+" - corrected.musicxml",OverwritePrompt=false })
                        {
                            if (save.ShowDialog(dialog)!=DialogResult.OK) return false;
                            if (File.Exists(save.FileName))
                                throw new InvalidOperationException(Loc.T("Choose a new filename for the corrected copy."));
                            proposal.Save(save.FileName);
                            AnnounceReaderStatus(Loc.T("Saved ")+Path.GetFileName(save.FileName)+Loc.T(". Ctrl+O opens the corrected copy."));
                        }
                        return true;
                    };
                    dialog.ShowDialog(this);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(this,e.GetBaseException().Message,Loc.T("Correct music in a copy"),MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }
    }
}
