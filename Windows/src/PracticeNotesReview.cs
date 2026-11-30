using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public static class PracticeCostGuidance { public const string Text=" PRACTICE WITHOUT UNNECESSARY AI USE: Do not claim that a connected but truly silent gpt-realtime-1.5 session is billed per minute. Realtime responses, detected audio and accumulated response input can consume credits; accidental background speech or music may trigger responses. At a natural practice break, briefly suggest saving useful advice as a passage practice note or factual lesson summary, then F9 or Voice > Stop AI teacher and microphone to end AI while practising with free keyboard reading, screen reader/Braille, local playback or Windows reader commands. Do not repeatedly interrupt lessons with cost warnings, shorten requested musical explanations or switch models. Save notes only on the student's request and report actual save success. Practice > Review saved practice notes opens existing notes locally; Read notes with Windows voice (stops AI) ends the AI conversation before local speech. Stop audio or Escape stops that local reminder. F9 in this window stops both. With the AI stopped and the Voice control on, read practice note, next practice note and previous practice note read and navigate saved reminders locally. Stop speaking interrupts that local reply. Keep next note as musical navigation. This is on-demand review, not timed reminders. A pause/playback command does not stop the teacher; Ctrl+2 returns to music and can leave it connected. Build checks using local fixtures and simulated API responses do not use AI credits; actual live AI tests may. "; }
 public sealed partial class ReaderForm {
  int practiceNoteCursor=-1;
  string practiceNoteCursorSource="";
  private string ReadPracticeNoteCommand(string command) {
   if(StatePath()==null||PositionCount()==0)return "Open a saved music file before reading practice notes.";
   try {
    var root=ReadState().DocumentElement;string identity=StatePath()+"|"+Fingerprint();
    if(root.GetAttribute("source")!=Fingerprint())return "No saved practice notes for this reading.";
    var items=new System.Collections.Generic.List<System.Xml.XmlElement>();
    foreach(System.Xml.XmlElement item in root.GetElementsByTagName("note")){int index;if(Int32.TryParse(item.GetAttribute("position"),out index)&&index>=0&&index<PositionCount()&&!String.IsNullOrWhiteSpace(item.InnerText))items.Add(item);}
    items.Sort((a,b)=>Int32.Parse(a.GetAttribute("position")).CompareTo(Int32.Parse(b.GetAttribute("position"))));
    if(items.Count==0)return "No saved practice notes for this reading. Ask the teacher to save a practice note, or use Practice > Write or edit a practice reminder.";
    if(practiceNoteCursorSource!=identity){practiceNoteCursorSource=identity;practiceNoteCursor=-1;}
    bool initial=practiceNoteCursor<0;practiceNoteCursor=Math.Min(practiceNoteCursor,items.Count-1);
    if(initial){int selected=Math.Max(0,SelectedGlobalIndex());practiceNoteCursor=0;for(int i=0;i<items.Count;i++)if(Int32.Parse(items[i].GetAttribute("position"))<=selected)practiceNoteCursor=i;}
    string boundary="";
    if(!initial&&command=="next practice note"){if(practiceNoteCursor<items.Count-1)practiceNoteCursor++;else boundary="Last saved practice note. ";}
    if(!initial&&command=="previous practice note"){if(practiceNoteCursor>0)practiceNoteCursor--;else boundary="First saved practice note. ";}
    var chosen=items[practiceNoteCursor];int position=Int32.Parse(chosen.GetAttribute("position"));
    return "Saved practice note "+(practiceNoteCursor+1)+" of "+items.Count+". "+boundary+PracticeLocationLabel(position)+". "+chosen.InnerText;
   }catch(Exception){return "Saved practice notes could not be read. Your notes and score were not changed.";}
  }
  private string PracticeNotesForReview() {
   string notes=PersonalNotesForExport();
   return String.IsNullOrWhiteSpace(notes)?"No saved practice notes for this reading. Use Practice > Write or edit a practice reminder, or ask the AI teacher to save a practice note before ending the lesson.":notes;
  }
  private void ShowPracticeNotesReview() {
   string notes=PracticeNotesForReview();
   using(var dialog=new PracticeNotesReviewForm(notes,delegate{if(mainChat!=null)mainChat.StopConversation();}))dialog.ShowDialog(this);
  }
 }
 public sealed class PracticeNotesReviewForm : EscapeDialog {
  readonly TextBox status;
  readonly Func<string,CancellationToken,Task> speak;
  readonly Action stopTeacher;
  readonly string notes;
  CancellationTokenSource playback;
  public PracticeNotesReviewForm(string text,Action endTeacher,Func<string,CancellationToken,Task> audio=null) {
   notes=text??"";stopTeacher=endTeacher??delegate{};speak=audio??((words,token)=>WindowsReaderVoice.SpeakAsync(words,token,0));
   Text="Saved practice notes";StartPosition=FormStartPosition.CenterParent;Size=new Size(760,560);MinimumSize=new Size(540,400);Font=new Font("Segoe UI",10);
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=4,Padding=new Padding(12)};
   layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,54));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));Controls.Add(layout);
   layout.Controls.Add(new Label{AutoSize=true,Dock=DockStyle.Fill,Text="Read notes uses Windows voice and stops the AI conversation. Stop audio ends reading aloud; F9 stops both. Escape closes this window."},0,0);
   var body=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,Text=notes,AccessibleName="Saved practice notes with passage locations"};layout.Controls.Add(body,0,1);
   status=new TextBox{ReadOnly=true,Multiline=true,Dock=DockStyle.Fill,AccessibleName="Practice note audio status",Text=Loc.T("Ready.")};layout.Controls.Add(status,0,2);
   var buttons=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Fill};layout.Controls.Add(buttons,0,3);
   var read=new Button{Text="&Read notes with Windows voice (stops AI)",AutoSize=true};read.Click+=async delegate{await ReadAsync();};buttons.Controls.Add(read);
   var stop=new Button{Text="&Stop audio",AutoSize=true};stop.Click+=delegate{StopAudio();Loc.SetText(status,"Reading stopped.");};buttons.Controls.Add(stop);
   var close=new Button{Text="&Close",AutoSize=true,DialogResult=DialogResult.Cancel};buttons.Controls.Add(close);CancelButton=close;
  }
  private void StopAudio(){if(playback!=null)playback.Cancel();}
  private async Task ReadAsync(){
   StopAudio();stopTeacher();var current=new CancellationTokenSource();playback=current;Loc.SetText(status,"AI conversation stopped. Reading saved notes.");
   try{await speak(notes,current.Token);if(!IsDisposed&&!current.IsCancellationRequested)Loc.SetText(status,"Finished reading saved notes. AI remains off. Start the teacher again when needed.");}
   catch(OperationCanceledException){}
   catch(Exception ex){if(!IsDisposed)status.Text=Loc.T("Windows speech could not read the notes: ")+ex.Message+Loc.T(". The full saved text remains available above.");}
   finally{if(Object.ReferenceEquals(playback,current))playback=null;current.Dispose();}
  }
  protected override bool ProcessCmdKey(ref Message message,Keys keys){if(keys==Keys.F9){stopTeacher();StopAudio();Loc.SetText(status,"AI conversation and reading stopped.");return true;}return base.ProcessCmdKey(ref message,keys);}
  protected override void Dispose(bool disposing){if(disposing)StopAudio();base.Dispose(disposing);}
 }
}
