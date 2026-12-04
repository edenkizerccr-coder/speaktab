using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace AccessibleGuitarTabReader
{
    public sealed class SheetNote
    {
        public string Part, PartName, Staff, Measure, Description, Context;
        public decimal Quarter, Duration;
        public override string ToString() { return "Beat " + (Quarter + 1).ToString("0.###", CultureInfo.InvariantCulture) + ": " + Description; }
    }

    public sealed class SheetScore
    {
        public string Title;
        public readonly List<SheetNote> Notes = new List<SheetNote>();
        public readonly List<string> Warnings = new List<string>();
        public bool HasOctaveShiftedClef;
        public string RecognitionClefWarning { get { return HasOctaveShiftedClef
            ? "Recognition marked an octave-shifted clef; the pitches may be an octave wrong. If this seems wrong, available AI help or a musician can help check whether the original clef has an 8 above or below it."
            : String.Empty; } }
        private static XmlNode Child(XmlNode node, string name) { return node == null ? null : node.ChildNodes.Cast<XmlNode>().FirstOrDefault(n => n.LocalName == name); }
        private static string Text(XmlNode node, string name) { XmlNode c = Child(node, name); return c == null ? "" : c.InnerText; }
        private static decimal Num(string value, decimal fallback) { decimal n; return Decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out n) ? n : fallback; }
        private static string WrittenDuration(XmlNode note,decimal duration,bool rest,bool announceTuplet) {
            XmlNode time=Child(note,"time-modification");
            string name=StaffNotation.WrittenDurationName(Text(note,"type"),
                note.SelectNodes("*[local-name()='dot']").Count,
                (int)Num(Text(time,"actual-notes"),1),(int)Num(Text(time,"normal-notes"),1),rest,announceTuplet);
            return name.Length>0?name:StaffNotation.NumericDuration((double)duration);
        }
        private static string Attr(XmlNode n,string name) { return n.Attributes == null || n.Attributes[name] == null ? "" : n.Attributes[name].Value; }
        private static string WrittenLyrics(XmlNode note, bool labelVerses, out string detail)
        {
            var cues = new List<string>(); var explanations = new List<string>();
            foreach (XmlNode lyric in note.ChildNodes)
            {
                if (lyric.LocalName != "lyric") continue;
                var words = new List<string>();
                foreach (XmlNode item in lyric.ChildNodes)
                    if (item.LocalName == "text" && !String.IsNullOrWhiteSpace(item.InnerText)) words.Add(item.InnerText.Trim());
                if (words.Count == 0) continue;
                string wordsOnNote = String.Join(" ", words);
                string verse = Attr(lyric,"name"); if (verse.Length == 0) verse = Attr(lyric,"number");
                cues.Add(!labelVerses || verse.Length == 0 ? wordsOnNote : "verse " + verse + ": " + wordsOnNote);
                string syllabic = Text(lyric,"syllabic");
                explanations.Add((!labelVerses || verse.Length == 0 ? "Lyric" : "Verse " + verse) + ": " + wordsOnNote +
                    (syllabic.Length == 0 ? "" : " (printed syllable " + syllabic + ")"));
            }
            detail = String.Join("; ",explanations);
            return String.Join("; ",cues);
        }
        private static string PrintedMark(XmlNode mark)
        {
            string kind = mark.LocalName, value = mark.InnerText.Trim(), type = Attr(mark,"type");
            if (kind == "bend")
            {
                string amount = Text(mark,"bend-alter"), change = Child(mark,"release") != null ? " release" : "";
                if (Child(mark,"pre-bend") != null) change = " pre-bend" + change;
                return "bend" + (amount.Length == 0 ? "" : " " + amount + " semitones") + change;
            }
            if (new[]{"fingering","pluck","string","fret"}.Contains(kind)) return "printed " + kind + (value.Length == 0 ? "" : " " + value);
            if (new[]{"hammer-on","pull-off","slide","glissando","slur","tied","tuplet"}.Contains(kind))
                return kind + (type.Length == 0 ? "" : " " + type) + (value.Length == 0 ? "" : " " + value);
            if (new[]{"tap","up-bow","down-bow","open-string","stopped","snap-pizzicato","thumb-position","harmonic","heel","toe","arpeggiate","non-arpeggiate","fermata","trill-mark","turn","inverted-turn","mordent","inverted-mordent","tremolo","staccato","staccatissimo","tenuto","accent","strong-accent","detached-legato","breath-mark","caesura"}.Contains(kind))
                return kind + (type.Length == 0 ? "" : " " + type) + (value.Length == 0 ? "" : " " + value);
            return "";
        }
        private static string WrittenMarks(XmlNode note)
        {
            var marks = new List<string>();
            XmlNode notations = Child(note,"notations"); if (notations == null) return "";
            foreach (XmlNode group in notations.ChildNodes)
            {
                if (new[]{"technical","ornaments","articulations"}.Contains(group.LocalName))
                {
                    foreach (XmlNode mark in group.ChildNodes)
                    {
                        string printed = PrintedMark(mark);
                        if (printed.Length != 0) marks.Add(printed);
                    }
                }
                else
                {
                    string printed = group.LocalName=="tuplet"&&Child(note,"time-modification")!=null?"":PrintedMark(group);
                    if (printed.Length != 0) marks.Add(printed);
                }
            }
            return String.Join(", ",marks);
        }

        public static XmlDocument ReadDocument(string path)
        {
            if (new FileInfo(path).Length > 25 * 1024 * 1024) throw new IOException("This score exceeds the 25 MB limit.");
            XmlDocument document;
            using (var file = File.OpenRead(path))
            {
                if (Path.GetExtension(path).Equals(".mxl", StringComparison.OrdinalIgnoreCase))
                {
                    using (var zip = new ZipArchive(file, ZipArchiveMode.Read))
                    {
                        if (zip.Entries.Count > 2000) throw new IOException("Too many files in this score.");
                        ZipArchiveEntry score = null;
                        var manifest = zip.GetEntry("META-INF/container.xml");
                        if (manifest != null) using (var stream = manifest.Open())
                        {
                            var container = ReadXml(stream);
                            var root = container.SelectSingleNode("//*[local-name()='rootfile']");
                            if (root != null) score = zip.GetEntry(Attr(root, "full-path"));
                        }
                        if (score == null) score = zip.Entries.FirstOrDefault(e => !e.FullName.StartsWith("META-INF/") && (e.FullName.EndsWith(".xml") || e.FullName.EndsWith(".musicxml")));
                        if (score == null || score.Length > 32000000) throw new IOException("No readable MusicXML score was found.");
                        using (var stream = score.Open()) document = ReadXml(stream);
                    }
                }
                else document = ReadXml(file);
            }
            return document;
        }
        public static SheetScore Read(string path)
        {
            XmlDocument document=ReadDocument(path);
            XmlNode rootScore = document.DocumentElement;
            if (rootScore == null || rootScore.LocalName != "score-partwise") throw new IOException("Choose a partwise MusicXML score, or recognize a printed PDF first.");
            var result = new SheetScore { Title = Text(Child(rootScore, "work"), "work-title") };
            foreach(XmlNode notice in document.SelectNodes("//*[local-name()='miscellaneous-field' and @name='SpeakTab reading notice']"))if(!String.IsNullOrWhiteSpace(notice.InnerText))result.Warnings.Add(notice.InnerText.Substring(0,Math.Min(12000,notice.InnerText.Length)));
            if (String.IsNullOrWhiteSpace(result.Title)) result.Title = Path.GetFileNameWithoutExtension(path);
            var names = new Dictionary<string,string>();
            XmlNode partList = Child(rootScore,"part-list");
            if (partList == null) throw new IOException("The MusicXML score has no part list.");
            foreach (XmlNode item in partList.ChildNodes)
                if (item.LocalName == "score-part") names[Attr(item,"id")] = Text(item,"part-name");
            foreach (XmlNode part in rootScore.ChildNodes)
            {
                if (part.LocalName != "part") continue;
                var tupletGroups=new TupletGroupTracker();
                string id = Attr(part,"id"), name = names.ContainsKey(id) ? names[id] : id;
                bool labelVerses = part.SelectNodes(".//lyric").Cast<XmlNode>()
                    .Where(l => l.ChildNodes.Cast<XmlNode>().Any(n => n.LocalName=="text" && !String.IsNullOrWhiteSpace(n.InnerText)))
                    .Select(l => Attr(l,"name").Length>0 ? Attr(l,"name") : Attr(l,"number").Length>0 ? Attr(l,"number") : "1")
                    .Distinct(StringComparer.OrdinalIgnoreCase).Take(2).Count()>1;
                decimal divisions = 1, measureLength = 0; string time = "Time signature not supplied", key = "Key not supplied";
                var clefs = new Dictionary<string,string>();
                foreach (XmlNode measure in part.ChildNodes)
                {
                    if (measure.LocalName != "measure") continue;
                    string number = Attr(measure,"number"); decimal cursor = 0, prior = 0, lastEnd = 0;
                    int firstNote = result.Notes.Count;
                    foreach (XmlNode item in measure.ChildNodes)
                    {
                        if (item.LocalName == "attributes")
                        {
                            divisions = Num(Text(item,"divisions"),divisions); if (divisions <= 0) throw new IOException("Invalid note timing in score.");
                            XmlNode meter = Child(item,"time"); if (meter != null) {
                                time = Text(meter,"beats") + "/" + Text(meter,"beat-type");
                                decimal denominator = Num(Text(meter,"beat-type"),0);
                                measureLength = denominator > 0 ? Num(Text(meter,"beats"),0) * 4 / denominator : 0;
                            }
                            XmlNode signature = Child(item,"key"); if(signature != null) { int fifths = (int)Num(Text(signature,"fifths"),0); key = fifths == 0 ? "Key signature: no sharps or flats" : "Key signature: " + Math.Abs(fifths) + (fifths > 0 ? " sharps" : " flats"); }
                            foreach(XmlNode clef in item.ChildNodes) if(clef.LocalName=="clef") {
                                string staff=Attr(clef,"number");if(staff.Length==0)staff="1";
                                if(Num(Text(clef,"clef-octave-change"),0)!=0)result.HasOctaveShiftedClef=true;
                                clefs[staff] = "Clef " + Text(clef,"sign") + " on line " + Text(clef,"line") + (Text(clef,"clef-octave-change").Length>0 ? "; clef octave shift " + Text(clef,"clef-octave-change") : "");
                            }
                            continue;
                        }
                        if (item.LocalName == "backup" || item.LocalName == "forward") { cursor += Num(Text(item,"duration"),0) / divisions * (item.LocalName=="backup"?-1:1); if(cursor<0){if(cursor < -0.000001m)result.Warnings.Add(name+", measure "+number+": a voice backup passes before the start of the measure. Provisional timing recovered at the measure start; original notes retained, exact timing needs correction.");cursor=0;}continue; }
                        if (item.LocalName != "note") continue;
                        if(result.Notes.Count>=100000)throw new IOException("Score has too many notes.");
                        bool chord = Child(item,"chord")!=null, grace=Child(item,"grace")!=null;
                        decimal onset = chord ? prior : cursor, duration = Num(Text(item,"duration"),0) / divisions;
                        if(duration<0)throw new IOException("Negative note duration.");
                        string staffNumber=Text(item,"staff");if(staffNumber.Length==0)staffNumber="1";
                        XmlNode timeModification=Child(item,"time-modification");
                        bool announceTuplet=tupletGroups.Start(staffNumber+"|"+(Text(item,"voice").Length==0?"1":Text(item,"voice")),
                            (int)Num(Text(timeModification,"actual-notes"),1),(int)Num(Text(timeModification,"normal-notes"),1),chord,
                            item.SelectSingleNode("*[local-name()='notations']/*[local-name()='tuplet' and @type='start']")!=null,
                            item.SelectSingleNode("*[local-name()='notations']/*[local-name()='tuplet' and @type='stop']")!=null);
                        string description;
                        if(Child(item,"rest")!=null)description="Rest";
                        else {
                            XmlNode pitch=Child(item,"pitch"); if(pitch==null)description="Unpitched note";
                            else {
                                decimal alter=Num(Text(pitch,"alter"),0);
                                string accidental=alter==0?"":alter==1?" sharp":alter==-1?" flat":alter==2?" double sharp":alter==-2?" double flat":" altered by "+alter+" semitones";
                                description=Text(pitch,"step")+accidental+" "+Text(pitch,"octave");
                            }
                        }
                        if(grace)description+=", grace note";
                        else if(Child(item,"rest")!=null)description=WrittenDuration(item,duration,true,announceTuplet);
                        else description+=", "+WrittenDuration(item,duration,false,announceTuplet);
                        if(chord)description+=", simultaneous chord note";
                        string voice=Text(item,"voice");if(voice.Length>0)description+=", voice "+voice;
                        foreach(XmlNode tie in item.ChildNodes)if(tie.LocalName=="tie")description+=", tie "+Attr(tie,"type");
                        string marks=WrittenMarks(item);if(marks.Length>0)description+=", "+marks;
                        string lyricDetail,lyrics=WrittenLyrics(item,labelVerses,out lyricDetail);
                        if(lyrics.Length>0)description+=", lyric "+lyrics;
                        result.Notes.Add(new SheetNote { Part=id,PartName=name,Staff=staffNumber,Measure=number,Quarter=onset,Duration=duration,Description=description,
                            Context="Time "+time+". "+key+". "+(clefs.ContainsKey(staffNumber)?clefs[staffNumber]:"")+
                                (lyricDetail.Length==0?"":". Printed lyrics: "+lyricDetail)+
                                (marks.Length==0?"":". Written playing marks: "+marks) });
                        prior=onset;if(!chord&&!grace)cursor+=duration;
                        lastEnd=Math.Max(lastEnd,onset+duration);
                    }
                    bool interior=measure.PreviousSibling!=null&&measure.NextSibling!=null;
                    bool shortMeasure=interior&&lastEnd>0&&lastEnd<measureLength-0.000001m;
                    if(measureLength>0 && (lastEnd>measureLength||shortMeasure) && Attr(measure,"implicit")!="yes") {
                        string warning = name+", measure "+number+": recognized timing totals "+lastEnd.ToString("0.###",CultureInfo.InvariantCulture)+" quarter-note beats, "+(shortMeasure?"short of ":"exceeding ")+time+". Possible causes include missing notes, split measures, or fingering numbers mistaken for tuplets. Use Fix reading with AI in SpeakTab to carry this warning and the original into correction. No correction was invented.";
                        result.Warnings.Add(warning);
                        for(int i=firstNote;i<result.Notes.Count;i++)result.Notes[i].Context+=" REVIEW: "+warning;
                    }
                }
            }
            var writtenParts=rootScore.ChildNodes.Cast<XmlNode>().Where(n=>n.LocalName=="part").ToArray();
            var allMeasures=writtenParts.SelectMany(p=>p.ChildNodes.Cast<XmlNode>().Where(m=>m.LocalName=="measure").Select(m=>Attr(m,"number"))).Where(n=>n.Length>0).Distinct().ToArray();
            foreach(var writtenPart in writtenParts){var supplied=new HashSet<string>(writtenPart.ChildNodes.Cast<XmlNode>().Where(m=>m.LocalName=="measure").Select(m=>Attr(m,"number")));var absent=allMeasures.Where(n=>!supplied.Contains(n)).ToArray();if(absent.Length>0){string partId=Attr(writtenPart,"id");result.Warnings.Add((names.ContainsKey(partId)?names[partId]:partId)+": no explicit measure entries for "+String.Join(", ",absent)+" although another part contains them. This may be an omitted passage or a multimeasure-rest encoding; seek help if something seems wrong. No replacement notes or rests were invented.");}}
            if(result.Notes.Count==0)throw new IOException("The score contains no readable notes or rests.");
            return result;
        }

        private static XmlDocument ReadXml(Stream stream)
        {
            var document=new XmlDocument { XmlResolver=null };
            using(var reader=XmlReader.Create(stream,new XmlReaderSettings { XmlResolver=null,DtdProcessing=DtdProcessing.Ignore,MaxCharactersInDocument=32000000,MaxCharactersFromEntities=0 }))document.Load(reader);
            return document;
        }
    }

    public static class SheetMusicRecognition
    {
        private static string Quote(string value) { if(value.Contains("\""))throw new IOException("Unsupported quote in file path.");return "\""+value.TrimEnd('\\')+"\""; }
        public static Task<string[]> RecognizeAsync(string input,string engine,string output,CancellationToken token){return RecognizeAsync(input,engine,output,token,null);}
        public static async Task<string[]> RecognizeAsync(string input,string engine,string output,CancellationToken token,Action<string> progress)
        {
            string java=Path.Combine(engine,"runtime","bin","java.exe");
            if(!File.Exists(java))throw new IOException("The MusicRecognition folder is missing. Keep it beside SpeakTab.");
            if(!File.Exists(input)||new FileInfo(input).Length>50L*1024*1024)throw new IOException("Choose a PDF or image under 50 MB.");
            Directory.CreateDirectory(output);
            var info=new ProcessStartInfo(java) { UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true };
            info.EnvironmentVariables["APPDATA"]=Path.Combine(output,"recognition-settings");
            info.EnvironmentVariables["TESSDATA_PREFIX"]=Path.Combine(engine,"tessdata");
            info.Arguments="-Xmx2g --enable-native-access=ALL-UNNAMED --add-exports=java.desktop/sun.awt.image=ALL-UNNAMED "+Quote("-Dorg.bytedeco.javacpp.cachedir="+Path.Combine(output,"native-cache"))+" -cp "+Quote(Path.Combine(engine,"app","*"))+" Audiveris -batch -transcribe -export -output "+Quote(output)+" -- "+Quote(Path.GetFullPath(input));
            using(var process=Process.Start(info))
            using(token.Register(delegate { try { if(!process.HasExited)process.Kill(); }catch(InvalidOperationException){} }))
            {
                using(var log=new StreamWriter(Path.Combine(output,"Recognition-log.txt"),false,new UTF8Encoding(false))){
                 log.AutoFlush=true;object sync=new object();
                 Task stdout=Pump(process.StandardOutput,log,sync,progress),stderr=Pump(process.StandardError,log,sync,progress);
                 await Task.Run(delegate { process.WaitForExit(); });
                 await Task.WhenAll(stdout,stderr);
                }
                token.ThrowIfCancellationRequested();
                string[] scores=Directory.GetFiles(output,"*.mxl",SearchOption.AllDirectories);
                if(process.ExitCode!=0 || scores.Length==0)throw new IOException("Music recognition did not produce a readable score. Try a clearer scan. Details are in Recognition-log.txt.");
                return scores;
            }
        }
        private static async Task Pump(StreamReader source,StreamWriter log,object sync,Action<string> progress){string line;while((line=await source.ReadLineAsync().ConfigureAwait(false))!=null){lock(sync)log.WriteLine(line);if(progress!=null)progress(line);}}
    }

    public sealed class SheetMusicReaderForm : EscapeDialog
    {
        public string ReaderPdfPath { get; private set; }
        public string RemediationSourcePath { get; private set; }
        public string RemediationRecognizedPath { get; private set; }
        public string RemediationWarnings { get; private set; }
        private void PrepareConnectedCorrection(){RemediationSourcePath=sourcePath;RemediationRecognizedPath=scorePath;RemediationWarnings=score==null?recognitionIssue:String.Join("\r\n",score.Warnings);DialogResult=DialogResult.OK;Close();}
        private readonly ComboBox parts=new ComboBox(),staves=new ComboBox(),measures=new ComboBox();
        private readonly ListBox notes=new ListBox();
        private readonly TextBox details=new TextBox(),status=new TextBox();
        private readonly TextBox recognitionProgress=new TextBox(),recognitionElapsed=new TextBox();
        private readonly ProgressBar recognitionActivity=new ProgressBar();
        private LocalRecognitionProgress liveRecognition;private DateTime recognitionStarted;private System.Windows.Forms.Timer recognitionClock;
        private readonly Button open=new Button(),cancel=new Button(),export=new Button(),saveScore=new Button(),openScore=new Button();
        private string recognitionIssue = String.Empty;
        private SheetScore score; private CancellationTokenSource pending; private string sourcePath,scorePath;
        public SheetMusicReaderForm()
        {
            Text="Import PDF or scanned music";AccessibleName=Text;Size=new Size(960,740);MinimumSize=new Size(800,620);Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterParent;
            var layout=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=1,RowCount=8,Padding=new Padding(12) };Controls.Add(layout);
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,55));layout.RowStyles.Add(new RowStyle(SizeType.Percent,45));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,150));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(new Label { AutoSize=true,MaximumSize=new Size(880,0),Text="Choose a PDF, image or MusicXML file. Check the recovered notes before reading or playing them. For missing or incorrect music, choose Fix reading with AI in SpeakTab or Use ChatGPT website instead." });
            var actions=new FlowLayoutPanel { AutoSize=true,Dock=DockStyle.Fill };
            open.Text="Choose PDF, image or MusicXML";open.AutoSize=true;open.Click+=async delegate { using(var choose=new OpenFileDialog { Filter="Sheet music|*.pdf;*.png;*.jpg;*.jpeg;*.tif;*.tiff;*.mxl;*.musicxml;*.xml",Title=Loc.T("Choose printed sheet music") })if(choose.ShowDialog(this)==DialogResult.OK)await LoadScoreAsync(choose.FileName); };actions.Controls.Add(open);
            cancel.Text="Cancel recognition";cancel.AutoSize=true;cancel.Enabled=false;cancel.Click+=delegate { if(pending!=null)pending.Cancel(); };actions.Controls.Add(cancel);
            saveScore.Text="Save music as MusicXML (Ctrl+S)";saveScore.AutoSize=true;saveScore.Enabled=false;saveScore.Click+=delegate{SaveScoreDialog();};actions.Controls.Add(saveScore);
            openScore.Text="Read and play recovered music";openScore.AutoSize=true;openScore.Enabled=false;openScore.Click+=delegate{try{string folder=Path.Combine(SongDownloads.LibraryFolder,"Recognized sheets","Reading-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6));Directory.CreateDirectory(folder);string copy=Path.Combine(folder,"Recognized score.musicxml");SaveAllRecognizedParts(copy);ReaderPdfPath=copy;DialogResult=DialogResult.OK;Close();}catch(Exception ex){status.Text=Loc.T("Could not open recognized score: ")+ex.Message;}};actions.Controls.Add(openScore);
            export.Text="Export selected staff as text";export.AutoSize=true;export.Enabled=false;export.Click+=delegate { if(score==null)return;using(var save=new SaveFileDialog { Filter="Text reading|*.txt",FileName="Sheet music reading.txt" })if(save.ShowDialog(this)==DialogResult.OK){File.WriteAllText(save.FileName,StaffReading());status.Text=Loc.T("Text copy saved for the selected part and staff: ")+save.FileName+Loc.T(". This does not confirm that recognition is correct. The original and recognized music are kept separately. You can continue reviewing another part or staff.");} };actions.Controls.Add(export);
            var aiRepair=new Button{Text="Fix reading with AI in SpeakTab",AutoSize=true};aiRepair.Click+=delegate{if(pending!=null){Loc.SetText(status,"Cancel recognition first, then choose Fix reading with AI in SpeakTab.");return;}if(String.IsNullOrEmpty(sourcePath)){Loc.SetText(status,"Open the original file first so it can be selected for repair.");return;}PrepareConnectedCorrection();};actions.Controls.Add(aiRepair);
            var otherHelp=new Button{Text="Use ChatGPT website instead",AutoSize=true};otherHelp.Click+=delegate{OpenChatGptWindow();};actions.Controls.Add(otherHelp);layout.Controls.Add(actions);
            var activity=new TableLayoutPanel{AutoSize=true,Dock=DockStyle.Fill,ColumnCount=1};recognitionActivity.Dock=DockStyle.Top;recognitionActivity.Height=15;recognitionActivity.AccessibleName="Local recognition activity";recognitionActivity.Style=ProgressBarStyle.Blocks;recognitionActivity.MarqueeAnimationSpeed=0;activity.Controls.Add(recognitionActivity);
            recognitionProgress.ReadOnly=recognitionElapsed.ReadOnly=true;recognitionProgress.Dock=recognitionElapsed.Dock=DockStyle.Top;recognitionProgress.AccessibleName="Local recognition progress";recognitionElapsed.AccessibleName="Local recognition elapsed time";recognitionProgress.Text="Local recognition is idle.";recognitionElapsed.Text="Elapsed time: 00:00:00";activity.Controls.Add(recognitionProgress);activity.Controls.Add(recognitionElapsed);layout.Controls.Add(activity);
            KeyPreview=true;KeyDown+=delegate(object sender,KeyEventArgs e){if(e.Control&&!e.Shift&&e.KeyCode==Keys.S){e.SuppressKeyPress=true;SaveScoreDialog();}else if(e.Control&&e.Shift&&e.KeyCode==Keys.R){e.SuppressKeyPress=true;OpenChatGptWindow();}};
            var filters=new FlowLayoutPanel { AutoSize=true,Dock=DockStyle.Fill };
            AddFilter(filters,"Part",parts);AddFilter(filters,"Staff",staves);AddFilter(filters,"Measure",measures);layout.Controls.Add(filters);
            parts.Enabled=staves.Enabled=measures.Enabled=false;
            notes.Dock=DockStyle.Fill;notes.HorizontalScrollbar=true;notes.AccessibleName="Written notes and rests in selected measure";notes.SelectedIndexChanged+=delegate { var n=notes.SelectedItem as SheetNote;details.Text=n==null?"":n.PartName+", staff "+n.Staff+", measure "+n.Measure+".\r\n"+n+"\r\n"+n.Context+"\r\nBeat positions count quarter notes from the start of the printed measure. Repeats are not unfolded.\r\nSource: "+sourcePath; };layout.Controls.Add(notes);
            details.Multiline=status.Multiline=true;details.ReadOnly=status.ReadOnly=true;details.Dock=status.Dock=DockStyle.Fill;details.ScrollBars=status.ScrollBars=ScrollBars.Vertical;details.AccessibleName="Selected written note details";status.AccessibleName="Sheet music recognition status";layout.Controls.Add(details);layout.Controls.Add(status);
            var close=new Button { Text="Return to SpeakTab",AutoSize=true };close.Click+=delegate { Close(); };layout.Controls.Add(close);
            parts.SelectedIndexChanged+=delegate { FillStaves(); };staves.SelectedIndexChanged+=delegate { FillMeasures(); };measures.SelectedIndexChanged+=delegate { FillNotes(); };
            FormClosed+=delegate { if(pending!=null)pending.Cancel();if(recognitionClock!=null){recognitionClock.Stop();recognitionClock.Dispose();recognitionClock=null;} };
            status.Text=Loc.T("Choose PDF, image or MusicXML to begin.");
        }
        private void StartRecognitionProgress(){
            liveRecognition=new LocalRecognitionProgress();recognitionStarted=DateTime.UtcNow;
            Loc.SetText(recognitionProgress,"Checking the selected source before local recognition.");recognitionElapsed.Text="Elapsed time: 00:00:00";
            recognitionActivity.Style=ProgressBarStyle.Marquee;recognitionActivity.MarqueeAnimationSpeed=35;
            recognitionClock=new System.Windows.Forms.Timer{Interval=1000};recognitionClock.Tick+=delegate{UpdateRecognitionElapsed();};recognitionClock.Start();
        }
        private void UpdateRecognitionElapsed(){if(IsDisposed)return;var elapsed=DateTime.UtcNow-recognitionStarted;var quiet=liveRecognition==null?TimeSpan.Zero:DateTime.UtcNow-liveRecognition.LastActivityUtc;recognitionElapsed.Text="Elapsed time: "+elapsed.ToString(@"hh\:mm\:ss")+(quiet.TotalSeconds>=30?". No new recognition activity for "+((int)quiet.TotalSeconds)+" seconds; the engine may still be working.":"");}
        private void ReportRecognitionProgress(string line){
            if(IsDisposed||Disposing)return;Action update=delegate{if(IsDisposed||pending==null||liveRecognition==null)return;if(liveRecognition.Accept(line))recognitionProgress.Text=liveRecognition.Description;};
            try{if(!IsHandleCreated)return;if(InvokeRequired)BeginInvoke(update);else update();}catch(InvalidOperationException){if(!IsDisposed&&!Disposing)throw;}
        }
        private void StopRecognitionProgress(){
            if(recognitionClock!=null){recognitionClock.Stop();recognitionClock.Dispose();recognitionClock=null;}
            if(!IsDisposed){UpdateRecognitionElapsed();recognitionActivity.MarqueeAnimationSpeed=0;recognitionActivity.Style=ProgressBarStyle.Blocks;recognitionProgress.Text=score!=null?Loc.T("Local recognition finished. Recovered music needs review."):Loc.T("Recognition is no longer running. Read the status for the result or stop reason.");}
        }
        private static void AddFilter(Control host,string label,ComboBox box) {host.Controls.Add(new Label { Text=label,AutoSize=true,Margin=new Padding(3,7,3,3) });box.DropDownStyle=ComboBoxStyle.DropDownList;box.Width=180;Loc.SetAccessibleName(box,"Sheet music "+label,Loc.IsChinese?"乐谱"+Loc.T(label):"Sheet music "+label);host.Controls.Add(box);}
        public async Task LoadScoreAsync(string path)
        {
            if(pending!=null)return;
            ReaderPdfPath=null;scorePath=null;recognitionIssue=String.Empty;sourcePath=path;open.Enabled=false;cancel.Enabled=true;pending=new CancellationTokenSource(TimeSpan.FromMinutes(5));
            bool offerCorrection=false;StartRecognitionProgress();
            score=null;parts.Items.Clear();staves.Items.Clear();measures.Items.Clear();notes.Items.Clear();details.Clear();
            parts.Enabled=staves.Enabled=measures.Enabled=export.Enabled=saveScore.Enabled=openScore.Enabled=false;
            try {
                string extension=Path.GetExtension(path).ToLowerInvariant();string selected=path;
                if(extension==".pdf") {
                    Loc.SetText(status,"Checking selectable chords, lyrics and tablature before staff recognition.");
                    bool readable=await Task.Run(delegate { BeatChart chart;string error;return PdfPickingLoader.TryImport(path,out chart,out error)==PdfPickingImportStatus.Imported; });
                    if(IsDisposed)return;
                    pending.Token.ThrowIfCancellationRequested();
                    if(readable) { ReaderPdfPath=path;DialogResult=DialogResult.OK;Close();return; }
                }
                bool recognized=extension!=".mxl"&&extension!=".xml"&&extension!=".musicxml";
                if(recognized) {
                    Loc.SetText(status,"Recognizing printed music locally. This may take several minutes. Cancel recognition is available.");
                    string output=Path.Combine(SongDownloads.LibraryFolder,"Recognized sheets",Path.GetFileNameWithoutExtension(path)+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6));
                    string[] results=await SheetMusicRecognition.RecognizeAsync(path,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"MusicRecognition"),output,pending.Token,ReportRecognitionProgress);
                    if(IsDisposed)return;
                    if(results.Length>1) {
                        recognitionIssue="The original produced "+results.Length+" separate recognized score files. This reading contains only the selected score; other movements or parts remain in the other files. Fix reading with AI in SpeakTab can compare every original page. No complete-PDF coverage is claimed.";
                        using(var choose=new EscapeDialog { Text="Choose recognized score",Size=new Size(700,350),StartPosition=FormStartPosition.CenterParent }) {
                            var list=new ListBox { Dock=DockStyle.Fill,AccessibleName="Separate recognized scores" };list.Items.AddRange(results);list.SelectedIndex=0;choose.Controls.Add(list);
                            var ok=new Button { Text="Read selected score",Dock=DockStyle.Bottom,DialogResult=DialogResult.OK };choose.Controls.Add(ok);choose.AcceptButton=ok;
                            if(choose.ShowDialog(this)!=DialogResult.OK){status.Text=Loc.T("Local recognition finished and saved ")+results.Length+Loc.T(" separate score files. No reading was selected. The files remain in ")+output+Loc.T(". Fix reading with AI in SpeakTab can inspect the full original PDF without choosing one movement.");return;}selected=(string)list.SelectedItem;
                        }
                    }else selected=results[0];
                    string logPath=Path.Combine(output,"Recognition-log.txt");
                    if(File.Exists(logPath)){string issue=RecognitionIssue(File.ReadAllText(logPath));if(issue.Length>0)recognitionIssue+=(recognitionIssue.Length>0?" ":"")+issue;}
                }
                string retainedLog=Path.Combine(Path.GetDirectoryName(selected),"Recognition-log.txt");if(!recognized&&File.Exists(retainedLog)){recognized=true;recognitionIssue=RecognitionIssue(File.ReadAllText(retainedLog));}
                SheetScore loaded=await Task.Run(delegate { return SheetScore.Read(selected); });if(IsDisposed)return;
                if(recognized&&loaded.HasOctaveShiftedClef)
                    loaded.Warnings.Add(loaded.RecognitionClefWarning);
                score=loaded;scorePath=selected;
                parts.Enabled=staves.Enabled=measures.Enabled=export.Enabled=saveScore.Enabled=openScore.Enabled=true;
                foreach(var part in score.Notes.Select(n=>n.Part).Distinct())parts.Items.Add(part+" — "+score.Notes.First(n=>n.Part==part).PartName);
                parts.SelectedIndex=0;
                if(!String.IsNullOrEmpty(recognitionIssue))score.Warnings.Add(recognitionIssue);
                status.Text=ResultGuidance(score,recognized,scorePath);
                status.Focus();status.SelectionStart=0;status.SelectionLength=0;
                offerCorrection=recognized||score.Warnings.Count>0;
            }catch(OperationCanceledException){recognitionIssue="Local recognition stopped before a complete reading was available.";if(!IsDisposed)Loc.SetText(status,"Recognition stopped before a reading was opened. You do not need to save anything in this window. Your original is unchanged. Next: choose Fix reading with AI in SpeakTab to have the connected assistant inspect the original. You can also try local recognition again with a clearer scan. Partial files, if any, are not confirmed readings.");}
            catch(Exception ex){recognitionIssue="Local recognition could not open a reading: "+ex.Message;if(!IsDisposed)status.Text=Loc.T("No reading was opened. ")+ex.Message+Loc.T(" Your original is unchanged. You do not need to save here. Recommended next step: Fix reading with AI in SpeakTab. The connected assistant can inspect the original visually; the original is already selected. Nothing is sent until you choose Send file to AI for repair. Use ChatGPT website instead prepares a request for your separate browser session.");}
            finally {StopRecognitionProgress();pending.Dispose();pending=null;if(!IsDisposed){open.Enabled=true;cancel.Enabled=false;if(offerCorrection&&MessageBox.Show(this,CorrectionOffer(score),Loc.T("Recognition needs review"),MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button1)==DialogResult.Yes)PrepareConnectedCorrection();}}
        }
        private void SaveScoreDialog(){if(score==null){Loc.SetText(status,"Recognize or open a score first. No score is ready to save.");return;}using(var save=new SaveFileDialog{Filter="MusicXML score, all recognized parts|*.musicxml",DefaultExt="musicxml",InitialDirectory=SongDownloads.LibraryFolder,FileName=Path.GetFileNameWithoutExtension(sourcePath)+" - recognized.musicxml"})if(save.ShowDialog(this)==DialogResult.OK){try{SaveAllRecognizedParts(save.FileName);status.Text=Loc.T("Saved all recognized parts and measures to ")+save.FileName+Loc.T(". This is the full recognized score, not just the selected staff. Review warnings remain inside it. Recognition accuracy and original-page coverage still need checking.");}catch(Exception ex){status.Text=Loc.T("Could not save recognized score: ")+ex.Message;}}}
        public void SaveAllRecognizedParts(string destination){if(score==null||String.IsNullOrEmpty(scorePath))throw new IOException("No recognized score is loaded.");string full=Path.GetFullPath(destination);if(String.Equals(full,Path.GetFullPath(scorePath),StringComparison.OrdinalIgnoreCase)||String.Equals(full,Path.GetFullPath(sourcePath),StringComparison.OrdinalIgnoreCase))throw new IOException("Choose a separate saved copy; the original and recognition output are preserved.");var doc=SheetScore.ReadDocument(scorePath);var root=doc.DocumentElement;var identification=root.SelectSingleNode("identification");if(identification==null){identification=doc.CreateElement("identification");var before=root.SelectSingleNode("part-list");root.InsertBefore(identification,before);}var misc=identification.SelectSingleNode("miscellaneous");if(misc==null){misc=doc.CreateElement("miscellaneous");identification.AppendChild(misc);}var field=doc.CreateElement("miscellaneous-field");field.SetAttribute("name",InAppRemediation.ReadingNoticeField);field.InnerText="LOCAL RECOGNITION REVIEW REQUIRED. All recognized parts and measures are retained in this file; original-page coverage and note accuracy are not certified. If something seems wrong, try available AI help or ask someone who can help correct it.\r\n"+String.Join("\r\n",score.Warnings);misc.AppendChild(field);PdfSourceNotes.Embed(doc,sourcePath);File.WriteAllText(full,doc.OuterXml,new UTF8Encoding(false));}
        private void OpenChatGptWindow(){if(pending!=null){Loc.SetText(status,"Cancel recognition before opening ChatGPT website recovery.");return;}string converted=ChatGptConversionHandoff.Show(this,sourcePath,"",null,WebsiteRepairContext.FromFiles(sourcePath,score==null?null:scorePath,CorrectionRequest(score,scorePath)));if(!String.IsNullOrEmpty(converted)){ReaderPdfPath=converted;DialogResult=DialogResult.OK;Close();}}
        public static string CorrectionOffer(SheetScore reading){
            // fix4: Chinese version, gated on Loc.IsChinese. Fixed wording is
            // translated; the dynamic warning texts themselves are left as-is
            // (they are recognition output, not UI wording). English branch
            // below is byte-identical to the original.
            if(Loc.IsChinese)return "识别出的音乐已经保存。识别不能保证每个音符都正确，也不能保证覆盖了全部页面。\r\n\r\n"+(reading.Warnings.Count>0?"检测到警告："+reading.Warnings.Count+" 条。全部都会自动带入修正。\r\n"+String.Join("\r\n",reading.Warnings.Take(3).Select(w=>w.Length>300?w.Substring(0,300)+"...":w))+(reading.Warnings.Count>3?"\r\n其余警告会保留并一并带入；你不需要阅读或输入它们。":""):"没有发现具体的结构错误；音乐准确性仍未核对。")+"\r\n\r\n推荐做法：使用已选的 ChatGPT、Claude 或 Gemini 连接，在应用内用 AI 修复，用原始页面图片核对识别出的音符、节奏与歌词。现在就在 SpeakTab 中打开“用 AI 修复读谱”吗？SpeakTab 会在你选择“发送文件给 AI 修复”时自动带上原件、完整识别乐谱与这些警告。你不需要附加文件或描述修复内容。AI 必须调查这些警告，并对照全部来源页面检查其他错误。选择“否”可继续阅读；以后也可以在 SpeakTab 中打开“用 AI 修复读谱”进入此流程。";
            return "The recognized music is already saved. Recognition does not confirm every note or complete page coverage.\r\n\r\n"+(reading.Warnings.Count>0?"Detected warnings: "+reading.Warnings.Count+". All are included automatically for correction.\r\n"+String.Join("\r\n",reading.Warnings.Take(3).Select(w=>w.Length>300?w.Substring(0,300)+"...":w))+(reading.Warnings.Count>3?"\r\nAdditional warnings are retained and included; you do not need to read or type them.":""):"No specific structural errors were detected; musical accuracy is still unchecked.")+"\r\n\r\nRecommended route: in-app AI repair with a selected ChatGPT, Claude or Gemini connection, using the original page images to check the recognized notes, rhythm and lyrics. Open Fix reading with AI in SpeakTab now? SpeakTab includes the original, the full recognized score and these warnings automatically when you choose Send file to AI for repair. You do not need to attach files or describe the repairs. The agent must investigate the warnings and compare all source pages for other errors. Choose No to keep reading; Fix reading with AI in SpeakTab opens this workflow later.";}
        public static string CorrectionRequest(SheetScore reading,string recognizedPath){return "Correct the attached LOCAL RECOGNITION MusicXML/MXL against the attached original PDF. Use the recognized score as the starting file, preserve ALL its parts, staves and measures and all already-correct music. Do not replace it with an excerpt or invent guitar strings/frets for staff notation. Return one downloadable corrected full-score MusicXML and list exact changes and remaining unchecked ranges. Full-file coverage is not verified musical accuracy. Do not claim that undetected errors are absent.\r\nRecognized score to attach: "+recognizedPath+"\r\nDetected warnings: "+(reading==null?"No recognized reading available.":reading.Warnings.Count==0?"No specific structural warning; accuracy and page coverage remain unchecked.":String.Join("\r\n",reading.Warnings));}
        public static string RecognitionIssue(string log)
        {
            return !String.IsNullOrEmpty(log) && (log.Contains("Exception") || log.Contains(" ERROR "))
                ? "The local recognition engine reported an error even though it produced a score file. Some music or chord symbols may be missing. This is a provisional reading, not confirmed complete." : String.Empty;
        }
        public static string ResultGuidance(SheetScore reading,bool recognized,string savedPath)
        {
            string result=recognized ? "Local recognition produced a reading that needs review." : "Score opened.";
            result+=" "+reading.Notes.Count+" notes/rests across "+reading.Notes.Select(n=>n.Part).Distinct().Count()+" parts. ";
            if(reading.Warnings.Count>0)result+="Problems to check: "+String.Join(" ",reading.Warnings)+" ";
            result+="Next: choose Part, Staff and Measure to review the recovered music. Save music as MusicXML (Ctrl+S) saves ALL recognized parts and measures as MusicXML. Read and play recovered music opens the normal SpeakTab reader; Ctrl+S there saves the selected part as a reading. Export selected staff as text is optional: it saves only that staff's text copy, not the whole score, and does not approve or correct it. ";
            if(recognized)result+="The recognized music is already saved; closing this window does not delete it. To reopen it, choose Choose PDF, image or MusicXML and select the saved .mxl file. Full page, note and lyric coverage is not verified; notes, clefs and rhythm may be wrong or missing. ";
            result+="Recommended help for recognition errors: Fix reading with AI in SpeakTab. SpeakTab carries the original, recognized score and detected problems into connected correction, so you do not have to choose another method or copy a repair list. Use ChatGPT website instead prepares a request for your separate browser session (Ctrl+Shift+R) if you need it. Your original is unchanged. Score file: "+savedPath;
            return result;
        }
        private IEnumerable<SheetNote> PartNotes(){if(score==null||parts.SelectedIndex<0)return new SheetNote[0];string part=parts.SelectedItem.ToString().Split(new[]{" — "},StringSplitOptions.None)[0];return score.Notes.Where(n=>n.Part==part);}
        private IEnumerable<SheetNote> StaffNotes(){return PartNotes().Where(n=>n.Staff==(string)staves.SelectedItem);}
        private void FillStaves(){staves.Items.Clear();foreach(string s in PartNotes().Select(n=>n.Staff).Distinct())staves.Items.Add(s);if(staves.Items.Count>0)staves.SelectedIndex=0;}
        private void FillMeasures(){measures.Items.Clear();foreach(string m in StaffNotes().Select(n=>n.Measure).Distinct())measures.Items.Add(m);if(measures.Items.Count>0)measures.SelectedIndex=0;}
        private void FillNotes(){notes.Items.Clear();foreach(var n in StaffNotes().Where(n=>n.Measure==(string)measures.SelectedItem).OrderBy(n=>n.Quarter))notes.Items.Add(n);if(notes.Items.Count>0)notes.SelectedIndex=0;}
        private string StaffReading(){var text=new StringBuilder();text.AppendLine(score.Title);text.AppendLine("Source: "+sourcePath);foreach(string warning in score.Warnings)text.AppendLine("Warning: "+warning);text.AppendLine("Recognized score: "+scorePath);text.AppendLine("Review required for scanned recognition. Repeats are not unfolded. Quarter-note beat positions; no guitar fingering inferred.");foreach(var n in StaffNotes())text.AppendLine(n.PartName+", staff "+n.Staff+", measure "+n.Measure+", "+n+". "+n.Context);return text.ToString();}
    }
}
