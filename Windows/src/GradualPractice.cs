using System;
using System.Drawing;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader
{
    public sealed class GradualSpeedPlan
    {
        public bool Enabled {get;private set;}
        public int Start {get;private set;}
        public int Target {get;private set;}
        public int Step {get;private set;}
        public int Repetitions {get;private set;}
        public int Completed {get;private set;}
        public GradualSpeedPlan(){Start=60;Target=100;Step=5;Repetitions=3;}
        public void Configure(int start,int target,int step,int repetitions)
        {
            if(start<25||target>200||target<start||step<1||step>50||repetitions<1||repetitions>100)throw new ArgumentException("Use start and target speeds from 25 to 200 percent, target at least start, increase 1 to 50 percentage points, and 1 to 100 repetitions.");
            Start=start;Target=target;Step=step;Repetitions=repetitions;Completed=0;Enabled=true;
        }
        public void Disable(){Enabled=false;Completed=0;}
        public void ResetProgress(){Completed=0;}
        public int CompleteLoop(int current)
        {
            if(!Enabled||current>=Target)return current;
            Completed++;
            if(Completed<Repetitions)return current;
            Completed=0;return Math.Min(Target,current+Step);
        }
        public string Describe(int speed)
        {
            if(Loc.IsChinese)return "自动播放加速已"+(Enabled?"开":"关")+"。当前速度 "+speed+"%。起始 "+Start+"%，目标 "+Target+"%；每完成 "+Repetitions+" 遍循环增加 "+Step+" 个百分点。本档已完成 "+Completed+" 遍。达目标后以目标速度继续循环。停止重置计数并保持当前速度。手动改速关闭自动加速。打开其他读谱或换声部关闭自动加速。本会话设置重启不恢复。";
            return "Automatic playback speed increases "+(Enabled?"on":"off")+". Current speed "+speed+" percent. Start "+Start+", target "+Target+" percent; increase "+Step+" percentage points after every "+Repetitions+" complete loop repetitions. Completed at this step: "+Completed+". At target the loop keeps repeating at target speed. Stop resets the repetition counter and keeps the current speed. Manual speed changes turn gradual increases off. Opening another reading or changing part turns gradual increases off. These session settings are not restored on restart.";
        }
    }
    public sealed class LoopSettingsForm : EscapeDialog
    {
        readonly NumericUpDown first,last,loopSpeed,start,target,step,repetitions;
        readonly CheckBox keepRange,gradual;
        public int FirstMeasure{get{return (int)first.Value;}}
        public int LastMeasure{get{return (int)last.Value;}}
        public bool KeepRange{get{return keepRange.Checked;}}
        public bool UseGradualSpeed{get{return gradual.Checked;}}
        public int LoopSpeedPercent{get{return (int)loopSpeed.Value;}}
        public int StartPercent{get{return (int)start.Value;}}
        public int TargetPercent{get{return (int)target.Value;}}
        public int StepPercent{get{return (int)step.Value;}}
        public int Repetitions{get{return (int)repetitions.Value;}}
        public LoopSettingsForm(int maximum,int firstMeasure,int lastMeasure,bool hasRange,string loopState,GradualSpeedPlan plan,int current,bool speedFocus)
        {
            Text="Loop measures";AccessibleName="Loop measures and automatic speed increases";Size=new Size(740,720);MinimumSize=new Size(600,500);StartPosition=FormStartPosition.CenterParent;Font=new Font("Segoe UI",11);
            var panel=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(14)};Controls.Add(panel);
            var state=new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,Width=650,Height=95,AccessibleName="Current loop state and endpoints",Text=loopState};panel.Controls.Add(state);
            panel.Controls.Add(new Label{Text="Choose one measure or a range, set a steady loop speed, or turn on automatic speed increases. Cancel keeps the existing loop and speed.",AutoSize=true,MaximumSize=new Size(640,0)});
            keepRange=new CheckBox{Text="&Keep exact current loop endpoints",Checked=hasRange,Enabled=hasRange,AutoSize=true,AccessibleName="Keep exact current loop endpoints, including partial beats"};panel.Controls.Add(keepRange);
            first=Number(panel,"First measure included in loop",1,maximum,firstMeasure);last=Number(panel,"Last measure included in loop",1,maximum,lastMeasure);
            first.ValueChanged+=delegate{keepRange.Checked=false;};last.ValueChanged+=delegate{keepRange.Checked=false;};
            loopSpeed=Number(panel,"Steady loop playback speed percent",25,200,current);
            gradual=new CheckBox{Text="&Increase playback speed automatically after complete loop repetitions",AutoSize=true,Checked=plan.Enabled,AccessibleName="Increase playback speed automatically after complete loop repetitions"};panel.Controls.Add(gradual);
            start=Number(panel,"Starting playback speed percent",25,200,plan.Start);target=Number(panel,"Target playback speed percent",25,200,plan.Target);step=Number(panel,"Increase in percentage points",1,50,plan.Step);repetitions=Number(panel,"Complete loop repetitions before each increase",1,100,plan.Repetitions);
            EventHandler enabled=delegate{loopSpeed.Enabled=!gradual.Checked;start.Enabled=target.Enabled=step.Enabled=repetitions.Enabled=gradual.Checked;};gradual.CheckedChanged+=enabled;enabled(this,EventArgs.Empty);
            var speedLabel=new Label{AutoSize=true,MaximumSize=new Size(640,0)};
            Loc.SetComposedText(speedLabel,
                "Current playback speed: "+current+" percent. For a steady loop, set Steady loop playback speed. For increases, check the box and set Starting speed, target, step and repetitions. At target the loop keeps repeating.",
                Loc.T("Current playback speed: ")+current+Loc.T(" percent. For a steady loop, set Steady loop playback speed. For increases, check the box and set Starting speed, target, step and repetitions. At target the loop keeps repeating."));
            panel.Controls.Add(speedLabel);
            var row=new FlowLayoutPanel{AutoSize=true};var apply=new Button{Text="&Enable loop",AutoSize=true};apply.Click+=delegate{if(UseGradualSpeed&&TargetPercent<StartPercent){MessageBox.Show(this,Loc.T("Target speed must be at least starting speed."),Text);target.Focus();return;}DialogResult=DialogResult.OK;};row.Controls.Add(apply);var cancel=new Button{Text="&Cancel",AutoSize=true,DialogResult=DialogResult.Cancel};row.Controls.Add(cancel);panel.Controls.Add(row);AcceptButton=apply;CancelButton=cancel;Shown+=delegate{if(speedFocus)gradual.Focus();else {state.Focus();state.SelectionStart=0;}};
        }
        static NumericUpDown Number(FlowLayoutPanel panel,string label,int min,int max,int value){var row=new FlowLayoutPanel{AutoSize=true};row.Controls.Add(new Label{Text=label+":",AutoSize=true,MaximumSize=new Size(440,0)});var number=new NumericUpDown{Minimum=min,Maximum=max,Value=Math.Max(min,Math.Min(max,value)),AccessibleName=label,Width=130};row.Controls.Add(number);panel.Controls.Add(row);return number;}
    }

    public partial class ReaderForm
    {
        private readonly GradualSpeedPlan gradualSpeed=new GradualSpeedPlan();
        private string gradualSpeedNotice="";
        private string ConfigureGradualSpeed(int start,int target,int step,int repetitions)
        {
            if(PositionCount()==0||!loopEnabled||loopStart<0||loopEnd<loopStart)return Loc.T("Set a valid practice loop before enabling gradual speed. No settings changed.");
            // Validate before stopping playback or changing existing settings.
            var validated=new GradualSpeedPlan();validated.Configure(start,target,step,repetitions);
            StopPlayback();gradualSpeed.Configure(start,target,step,repetitions);playbackSpeed=start;SavePracticePosition();string message=gradualSpeed.Describe(playbackSpeed)+(Loc.IsChinese?" 按 Ctrl+P 播放。":" Press Ctrl+P to play.");AnnounceReaderStatus(message);return message;
        }
        private string DisableGradualSpeed(){gradualSpeed.Disable();gradualSpeedNotice="";string message=String.Format(Loc.T("Automatic playback speed increases off. Current playback speed remains {0} percent."),playbackSpeed);AnnounceReaderStatus(message);return message;}
        private void ShowGradualSpeed(){ShowLoopSettings(true);}
        private void AdvanceGradualSpeed()
        {
            int next=gradualSpeed.CompleteLoop(playbackSpeed);if(next==playbackSpeed)return;playbackSpeed=next;SavePracticePosition();gradualSpeedNotice=Loc.IsChinese?"自动加速已提升至 "+next+"%。"+(next==gradualSpeed.Target?"已达目标；以此速度继续。":""):"Automatic playback speed increases increased to "+next+" percent."+(next==gradualSpeed.Target?" Target reached; continuing at this speed.":"");
        }
    }
}

