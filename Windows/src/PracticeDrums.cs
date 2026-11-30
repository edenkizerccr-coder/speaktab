using System;using System.IO;using System.Media;using System.Windows.Forms;using System.Drawing;using System.Threading;
namespace AccessibleGuitarTabReader {
 // Practice patterns played with the built-in percussion sounds.
 public static class PracticeDrums {
  public static readonly string[] Styles={"Rock 4/4","Light 4/4","Waltz 3/4","Compound 6/8"};
  public static byte[] Render(string style,int bpm,int volume) {
   if(Array.IndexOf(Styles,style)<0||bpm<30||bpm>240||volume<0||volume>100)throw new ArgumentException("Choose a listed rhythm, 30 to 240 BPM and volume 0 to 100.");
   int beats = style == "Waltz 3/4" ? 3 : style == "Compound 6/8" ? 6 : 4;
   int subdivisions = style == "Compound 6/8" ? 1 : 2;
   double step = 60.0 / bpm / (style == "Compound 6/8" ? 3 : subdivisions);
   int steps = beats * subdivisions;
   var plan = new GuitarPlaybackPlan { Duration = steps * step };
   double level = volume / 100.0;
   for (int tick = 0; tick < steps; tick++)
   {
       double start = tick * step;
       bool kick = tick == 0 || (beats == 4 && tick == 4);
       bool snare = beats == 4 ? (tick == 2 || tick == 6) : style == "Compound 6/8" ? tick == 3 : tick == 2 || tick == 4;
       plan.Sounds.Add(DrumHit(42, start, .48 * level));
       if (kick) plan.Sounds.Add(DrumHit(36, start, level));
       if (snare) plan.Sounds.Add(DrumHit(38, start, (style == "Light 4/4" ? .55 : .9) * level));
   }
   return MultiInstrumentPlayback.Render(plan, new BeatChart { SourceInstrumentName = "Drum kit" },
       CancellationToken.None, stereo: true);
  }

  private static GuitarSound DrumHit(int note, double start, double gain)
  {
      return new GuitarSound { Midi = note, Start = start, Duration = .14,
          Gain = gain, IsPercussion = true, StringIndex = -1 };
  }
 }
 public sealed partial class ReaderForm {
  private SoundPlayer drumPlayer;private MemoryStream drumStream;
  private string drumStatus="Practice drums stopped.";
  private void StopPracticeDrums(){if(drumPlayer!=null){drumPlayer.Stop();drumPlayer.Dispose();drumPlayer=null;}if(drumStream!=null){drumStream.Dispose();drumStream=null;}drumStatus="Practice drums stopped.";}
  private string StartPracticeDrums(string style,int bpm,int volume) {
   byte[] wav=PracticeDrums.Render(style,bpm,volume);StopPlayback();StopPracticeDrums();
   try {drumStream=new MemoryStream(wav,false);drumPlayer=new SoundPlayer(drumStream);drumPlayer.Load();drumPlayer.PlayLooping();return drumStatus="Practice drums: "+style+", "+bpm+" BPM"+(style=="Compound 6/8"?" (dotted-quarter pulse)":" (quarter-note pulse)")+", volume "+volume+" percent. Independent practice beat; not synchronized to a song. Stop from Practice drums or say stop practice drums to the live teacher.";}
   catch {StopPracticeDrums();throw;}
  }
  private void ShowPracticeDrums() {
   using(var f=new EscapeDialog{Text="Practice drums",Size=new Size(600,440),MinimumSize=new Size(580,400),StartPosition=FormStartPosition.CenterParent}) {
    var p=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,AutoScroll=true,Padding=new Padding(12)};f.Controls.Add(p);
    p.Controls.Add(new Label{Text="Quarter-note BPM except 6/8, which uses dotted quarters.",AutoSize=true,MaximumSize=new Size(540,0)});
    var style=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=260,AccessibleName="Drum rhythm"};style.Items.AddRange(PracticeDrums.Styles);style.SelectedIndex=0;p.Controls.Add(style);
    p.Controls.Add(new Label{Text="Tempo, BPM",AutoSize=true});var tempo=new NumericUpDown{Minimum=30,Maximum=240,Value=80,AccessibleName="Drum tempo in BPM"};p.Controls.Add(tempo);
    p.Controls.Add(new Label{Text="Volume, percent",AutoSize=true});var volume=new NumericUpDown{Minimum=0,Maximum=100,Value=35,AccessibleName="Drum volume percent"};p.Controls.Add(volume);
    var row=new FlowLayoutPanel{AutoSize=true};p.Controls.Add(row);var start=new Button{Text="&Start / apply",AutoSize=true};var stop=new Button{Text="S&top",AutoSize=true};var close=new Button{Text="&Close and stop",AutoSize=true,DialogResult=DialogResult.Cancel};row.Controls.AddRange(new Control[]{start,stop,close});f.CancelButton=close;f.AcceptButton=start;
    var status=new TextBox{ReadOnly=true,Multiline=true,Width=530,Height=52,AccessibleName="Drum playback status",Text=drumStatus};p.Controls.Add(status);
    start.Click+=delegate{try{status.Text=StartPracticeDrums((string)style.SelectedItem,(int)tempo.Value,(int)volume.Value);}catch(Exception ex){status.Text=Loc.T("Drums could not start: ")+ex.Message;}};stop.Click+=delegate{StopPracticeDrums();status.Text=drumStatus;};f.FormClosed+=delegate{StopPracticeDrums();};f.ShowDialog(this);
   }
  }
 }
}
