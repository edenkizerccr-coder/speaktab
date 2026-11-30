using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed partial class ReaderForm
    {
        private TableLayoutPanel braillePanelLayout;
        private Panel braillePanel;
        private BrailleMeasureControl braillePanelCells;
        private CheckBox braillePanelComputer;
        private ToolStripMenuItem braillePanelMenu;
        private int braillePanelRow;
        private int braillePanelGeneration = -1;
        private int braillePanelPart = -1;
        private int braillePanelMeasure = -1;
        private BeatChart braillePanelChart;
        private Dictionary<int,PianoBrailleTranscription.MeasureCells> braillePanelMeasures;
        private PianoBrailleTranscription.MeasureCells braillePanelCurrent;
        private bool braillePanelMoving;
        private readonly Dictionary<int,string> braillePanelErrors=new Dictionary<int,string>();
        private readonly HashSet<int> braillePanelPending=new HashSet<int>();
        private bool braillePanelOpen;
        private int braillePanelRequest;
        private string braillePanelSource;

        private void SetUpReaderBraillePanel(TableLayoutPanel layout)
        {
            braillePanelLayout=layout;
            braillePanelRow=layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,0));
            braillePanel=new Panel { Dock=DockStyle.Fill, Visible=false, TabIndex=14 };
            braillePanelCells=new BrailleMeasureControl { Dock=DockStyle.Fill, TabIndex=0 };
            braillePanelCells.PositionChanged=FollowBrailleCaret;
            braillePanelComputer=new CheckBox { Dock=DockStyle.Bottom, Text="Use computer Braille display",
                AccessibleName="Use computer Braille display", Checked=true, TabIndex=1 };
            braillePanelComputer.CheckedChanged+=delegate { ShowReaderBrailleCells(braillePanelCells.SelectionStart); };
            braillePanel.Controls.Add(braillePanelCells);
            braillePanel.Controls.Add(braillePanelComputer);
            layout.Controls.Add(braillePanel,0,braillePanelRow);
        }

        private sealed class BrailleMeasureControl : FlowLayoutPanel
        {
            private readonly List<LiveBrailleLine> lines=new List<LiveBrailleLine>();
            private LiveBrailleLine active;
            private string measureText;

            internal Action PositionChanged;
            internal bool ReadingLineFocused { get { return active!=null&&active.Focused; } }
            internal int SelectionStart { get { return active==null?0:active.Start+active.SelectionStart; } }

            internal BrailleMeasureControl()
            {
                FlowDirection=FlowDirection.TopDown;
                WrapContents=false;
                AutoScroll=true;
                TabStop=false;
            }

            internal void LoadLines(string text,bool computer,int position)
            {
                bool keepFocus=ContainsFocus;
                bool changed=text!=measureText;
                measureText=text;
                string[] values=text.Split(new[]{"\r\n"},StringSplitOptions.None);
                SuspendLayout();
                try
                {
                    for(int index=0,start=0;index<values.Length;index++)
                    {
                        if(index==lines.Count)AddLine();
                        var line=lines[index];
                        line.Start=start;
                        line.AccessibleName=computer?"Braille music display line":"Braille music panel";
                        line.AccessibleDescription=values.Length>1?"Line "+(index+1)+" of "+values.Length:"";
                        if(line.Text!=values[index])line.Text=values[index];
                        line.Visible=true;
                        start+=values[index].Length+2;
                    }
                    foreach(var line in lines.Skip(values.Length))
                    {
                        line.TabStop=false;
                        line.Start=-1;
                    }
                    MoveToCell(position,keepFocus);
                    foreach(var line in lines.Skip(values.Length))line.Visible=false;
                    if(changed&&active!=null)active.NotifyCells();
                }
                finally { ResumeLayout(); }
            }

            private void AddLine()
            {
                var line=new LiveBrailleLine { ReadOnly=true, TabStop=false, BackColor=SystemColors.Window,
                    Margin=new Padding(0,0,0,2), Font=new Font("Consolas",13) };
                line.Width=Math.Max(1,ClientSize.Width-SystemInformation.VerticalScrollBarWidth);
                line.Enter+=delegate { SetActive(line); };
                line.PositionChanged=delegate { PositionChanged(); };
                lines.Add(line);
                Controls.Add(line);
            }

            protected override void OnSizeChanged(EventArgs e)
            {
                base.OnSizeChanged(e);
                foreach(var line in lines)line.Width=Math.Max(1,ClientSize.Width-SystemInformation.VerticalScrollBarWidth);
            }

            private void SetActive(LiveBrailleLine line)
            {
                if(active!=null)active.TabStop=false;
                active=line;
                active.TabStop=true;
            }

            internal void FocusLine()
            {
                if(active!=null)active.Focus();
            }

            internal void MoveToCell(int position,bool focus)
            {
                var line=lines.LastOrDefault(item=>item.Start>=0&&item.Start<=position&&position<=item.Start+item.TextLength);
                if(line==null)return;
                MoveToLine(line,position-line.Start,focus);
            }

            internal void MoveBetweenLines(int direction)
            {
                int target=lines.IndexOf(active)+direction;
                if(target<0||target>=lines.Count||!lines[target].Visible)return;
                // Start the chosen line at its first cell so its signature or hand sign is easy to find.
                MoveToLine(lines[target],0,true);
                PositionChanged();
            }

            private void MoveToLine(LiveBrailleLine line,int column,bool focus)
            {
                SetActive(line);
                line.Select(Math.Min(column,line.TextLength),0);
                if(focus)line.Focus();
                line.ScrollToCaret();
                line.NotifyCells();
            }

            internal int GetLineFromCharIndex(int position)
            {
                return lines.FindIndex(line=>line.Start>=0&&line.Start<=position&&position<=line.Start+line.TextLength);
            }
        }

        private sealed class LiveBrailleLine : TextBox
        {
            internal int Start;
            internal Action PositionChanged;
            internal void NotifyCells() { AccessibilityNotifyClients(AccessibleEvents.ValueChange,-1); }
            protected override void OnKeyUp(KeyEventArgs e)
            {
                base.OnKeyUp(e);
                if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Right||e.KeyCode==Keys.Home||e.KeyCode==Keys.End)
                {
                    PositionChanged();
                    NotifyCells();
                }
            }

            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);
                PositionChanged();
            }
        }

        private void FollowBrailleCaret()
        {
            if(braillePanelCurrent==null||braillePanelMeasure<0||braillePanelMoving)return;
            var measure=beatChart.PlaybackMeasures[braillePanelMeasure];
            var caret=braillePanelCells.SelectionStart;
            var positions=braillePanelCurrent.Positions;
            var line=braillePanelCells.GetLineFromCharIndex(caret);
            long offset;
            if(!positions.TryGetValue(caret,out offset))
            {
                var onLine=positions.Where(pair=>braillePanelCells.GetLineFromCharIndex(pair.Key)==line).ToList();
                if(onLine.Count==0)return;
                offset=onLine.Where(pair=>pair.Key<=caret).DefaultIfEmpty(onLine[0]).Last().Value;
            }
            double quarter=measure.StartQuarter+(double)offset/ScoreComposer.Quarter;
            int index=beatChart.Beats.FindIndex(measure.FirstStep,measure.AfterStep-measure.FirstStep,
                step=>Math.Abs(step.PlaybackQuarter-quarter)<.00001);
            if(index<0||index==SelectedGlobalIndex())return;
            braillePanelMoving=true;
            try { GoToGlobalPosition(index,false); }
            finally { braillePanelMoving=false; }
        }

        private bool HandleReaderBrailleKey(Keys keys)
        {
            if(!braillePanelOpen||!braillePanel.ContainsFocus)return false;
            if(keys==Keys.Escape)
            {
                CloseReaderBraillePanel();
                return true;
            }
            if(braillePanelCells.ReadingLineFocused&&(keys==(Keys.Control|Keys.Up)||keys==(Keys.Control|Keys.Down)))
            {
                MoveToAdjacentPosition(keys==(Keys.Control|Keys.Up)?-1:1,false);
                RefreshReaderBraillePanel(true);
                return true;
            }
            if(braillePanelCells.ReadingLineFocused&&(keys==Keys.Up||keys==Keys.Down))
            {
                braillePanelCells.MoveBetweenLines(keys==Keys.Up?-1:1);
                return true;
            }
            bool previous=keys==(Keys.Control|Keys.PageUp)||keys==(Keys.Control|Keys.Left);
            bool next=keys==(Keys.Control|Keys.PageDown)||keys==(Keys.Control|Keys.Right);
            if(!previous&&!next)return false;
            MoveToAdjacentMeasure(previous?-1:1,false);
            RefreshReaderBraillePanel();
            braillePanelCells.FocusLine();
            return true;
        }

        private void OpenReaderBraillePanel()
        {
            braillePanelOpen=true;
            braillePanelMenu.Checked=true;
            braillePanelLayout.RowStyles[braillePanelRow].Height=128;
            braillePanel.Visible=true;
            RefreshReaderBraillePanel(true);
            braillePanelCells.FocusLine();
        }

        private void CloseReaderBraillePanel()
        {
            braillePanelOpen=false;
            braillePanelMenu.Checked=false;
            braillePanelLayout.RowStyles[braillePanelRow].Height=0;
            braillePanel.Visible=false;
            ReturnToReading();
        }

        private void RefreshReaderBraillePanel(bool followScore=false)
        {
            if(!braillePanelOpen||braillePanelCells==null||IsDisposed||braillePanelMoving)return;
            int selected=SelectedGlobalIndex();
            int choice=selectedMeasureIndex;
            if(selected<0 && choice>=0 && choice<measureChoices.Count)
                selected=measureChoices[choice].PositionIndexes[0];
            if(beatChart==null||selected<0)
            {
                SetReaderBrailleMessage("Open a MusicXML score to read its Braille music.");
                return;
            }
            string path=reopeningSavedReading?savedOriginalScorePath:currentPath;
            if(!MusicXmlLoader.CanImportComposition(path)||!File.Exists(path))
            {
                SetReaderBrailleMessage("This reading needs its original MusicXML score for Braille music.");
                return;
            }
            int part=Math.Max(0,beatChart.SelectedPartIndex);
            if(braillePanelChart!=beatChart||braillePanelGeneration!=openGeneration||braillePanelPart!=part||braillePanelSource!=path)
            {
                braillePanelSource=path;
                braillePanelChart=beatChart;
                braillePanelGeneration=openGeneration;
                braillePanelPart=part;
                braillePanelMeasure=-1;
                braillePanelMeasures=null;
                braillePanelErrors.Clear();
                braillePanelPending.Clear();
                int request=++braillePanelRequest;
                SetReaderBrailleMessage("Preparing Braille music for this score.");
                LoadReaderBraille(()=>PianoBrailleTranscription.ReadMeasures(path,part),task=>
                {
                    if(request!=braillePanelRequest)return;
                    // A score-wide failure can come from a single measure. Read the selected bar on demand.
                    braillePanelMeasures=task.IsFaulted
                        ? new Dictionary<int,PianoBrailleTranscription.MeasureCells>()
                        : task.Result;
                    RefreshReaderBraillePanel();
                });
                return;
            }
            if(braillePanelMeasures==null)return;
            int measure=beatChart.PlaybackMeasures.FindIndex(item=>item.FirstStep<=selected&&selected<item.AfterStep);
            if(measure<0)
            {
                SetReaderBrailleMessage("Braille music is unavailable for this measure.");
                return;
            }
            PianoBrailleTranscription.MeasureCells cells;
            if(!braillePanelMeasures.TryGetValue(measure,out cells))
            {
                string message;
                if(braillePanelErrors.TryGetValue(measure,out message))
                {
                    SetReaderBrailleMessage(message);
                    return;
                }
                SetReaderBrailleMessage("Preparing Braille music for the selected measure.");
                if(!braillePanelPending.Add(measure))return;
                int request=braillePanelRequest;
                LoadReaderBraille(()=>PianoBrailleTranscription.ReadMeasure(path,part,measure),task=>
                {
                    if(request!=braillePanelRequest)return;
                    if(task.IsFaulted)
                    {
                        string detail=task.Exception.GetBaseException().Message;
                        detail=System.Text.RegularExpressions.Regex.Replace(detail,@"\bmeasure 1\b",
                            match=>match.Value.Substring(0,match.Length-1)+(measure+1),System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                        braillePanelErrors[measure]="Braille music is unavailable for the selected measure. "+detail;
                    }
                    else braillePanelMeasures[measure]=task.Result;
                    braillePanelPending.Remove(measure);
                    RefreshReaderBraillePanel();
                });
                return;
            }
            bool changed=measure!=braillePanelMeasure||braillePanelCurrent==null;
            braillePanelMeasure=measure;
            braillePanelCurrent=cells;
            braillePanelComputer.Enabled=true;
            long offset=(long)Math.Round((beatChart.Beats[selected].PlaybackQuarter-beatChart.PlaybackMeasures[measure].StartQuarter)*ScoreComposer.Quarter);
            if(changed)
            {
                if(!String.IsNullOrEmpty(cells.ReadingNotice))statusBox.Text=cells.ReadingNotice;
                ShowReaderBrailleCells(BrailleCellAt(cells,offset,-1));
            }
            else if(!advancingPlaybackSelection&&(followScore||!braillePanel.ContainsFocus))
            {
                int currentLine=braillePanelCells.GetLineFromCharIndex(braillePanelCells.SelectionStart);
                int caret=BrailleCellAt(cells,offset,currentLine);
                if(caret!=braillePanelCells.SelectionStart)braillePanelCells.MoveToCell(caret,braillePanelCells.ReadingLineFocused);
            }
        }

        private int BrailleCellAt(PianoBrailleTranscription.MeasureCells cells,long offset,int currentLine)
        {
            if(cells.Positions.Count==0)return 0;
            var ordered=cells.Positions.Where(pair=>pair.Value<=offset).OrderByDescending(pair=>pair.Value)
                .ThenBy(pair=>currentLine<0||braillePanelCells.GetLineFromCharIndex(pair.Key)!=currentLine);
            foreach(var pair in ordered)return pair.Key;
            return cells.Positions.Keys[0];
        }

        private void LoadReaderBraille<T>(Func<T> translate,Action<Task<T>> finished)
        {
            if(!IsHandleCreated)return;
            Task.Run(translate).ContinueWith(task=>
            {
                if(task.IsFaulted)task.Exception.Handle(error=>true);
                if(IsDisposed||!IsHandleCreated)return;
                try { BeginInvoke((Action)(()=> { if(!IsDisposed)finished(task); })); }
                catch(InvalidOperationException) { if(!IsDisposed&&IsHandleCreated)throw; }
            },TaskScheduler.Default);
        }

        private void SetReaderBrailleMessage(string message)
        {
            braillePanelCurrent=null;
            braillePanelComputer.Enabled=false;
            braillePanelCells.LoadLines(message,false,0);
        }

        private void ShowReaderBrailleCells(int position)
        {
            if(braillePanelCurrent==null)return;
            bool computer=braillePanelComputer.Checked;
            string text=braillePanelCurrent.Text;
            if(!computer)text=new String(text.Select(cell=>cell=='\r'||cell=='\n'
                ?cell:(char)(0x2800+BrailleMusicEntry.AsciiMask(cell))).ToArray());
            braillePanelCells.LoadLines(text,computer,position);
        }
    }
}
