using System;using System.IO;using System.Linq;using System.Text;using System.Collections.Generic;using System.Drawing;using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public sealed class SavedPdfRepairChoice {
  public string PathName,Source,Title,Progress,Next;public DateTime Updated;
  public override string ToString(){return Title+" — "+Progress;}
 }
 public static class SavedPdfRepairs {
  public static List<SavedPdfRepairChoice> Find(string root){
   var found=new List<SavedPdfRepairChoice>();if(!Directory.Exists(root))return found;
   foreach(string folder in Directory.GetDirectories(root).OrderByDescending(Directory.GetLastWriteTimeUtc).Take(500)){
    if((File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0)continue;
    foreach(string file in new[]{Path.Combine(folder,"Repair progress",PdfRepairCheckpoint.FileName),Path.Combine(folder,PdfRepairCheckpoint.FileName)}){
     if(!File.Exists(file))continue;
     try{var info=new FileInfo(file);if(info.Length>1024*1024)continue;var data=InAppRemediation.Json().Deserialize<PdfRepairSessionData>(File.ReadAllText(file,Encoding.UTF8));
      if(data==null||(data.Version!=1&&data.Version!=2)||data.Passages==null||data.Saved==null||data.Passages.Count<1||data.Passages.Count>PdfDirectPassages.MaximumPassages||data.Saved.Count>data.Passages.Count||String.IsNullOrWhiteSpace(data.Source))continue;
      var next=data.Saved.Count<data.Passages.Count?data.Passages[data.Saved.Count]:null;if(next!=null&&next.Page<1)continue;
      found.Add(new SavedPdfRepairChoice{PathName=file,Source=data.Source,Title=Path.GetFileName(data.Source),Progress=data.Saved.Count+" of "+data.Passages.Count+" passages saved",Next=next==null?"All passages received. Choose Rebuild saved reading.":"Next: "+PdfDirectPassages.RangeLabel(next.Page,next.FirstMeasure,next.LastMeasure,next.PageMeasureCount)+".",Updated=info.LastWriteTime});
     }catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;if(!(ex is IOException||ex is UnauthorizedAccessException||ex is ArgumentException||ex is InvalidOperationException))throw;}
    }
   }return found.OrderByDescending(x=>x.Updated).ToList();
  }
  public static SavedPdfRepairChoice MatchCurrent(IList<SavedPdfRepairChoice> choices,string current){
   if(String.IsNullOrWhiteSpace(current))return null;string path=RepairedMusic.RepairOrigin(Path.GetFullPath(current));var matches=choices.Where(x=>String.Equals(Path.GetFullPath(x.Source),path,StringComparison.OrdinalIgnoreCase)||String.Equals(Path.GetDirectoryName(path),AttemptFolder(x.PathName),StringComparison.OrdinalIgnoreCase)).ToArray();return matches.Length==1?matches[0]:null;
  }
  static string AttemptFolder(string path){string folder=Path.GetDirectoryName(path);return Path.GetFileName(folder)=="Repair progress"?Path.GetDirectoryName(folder):folder;}
  public static RemediationForm OpenSaved(string path,ChatGptPlanClient connection=null){var form=new RemediationForm(null,null,connection,false);try{form.LoadSavedPdfRepair(path);return form;}catch{form.Dispose();throw;}}
  public static string Choose(Form owner,string root,string current){var choices=Find(root);if(choices.Count==0){MessageBox.Show(owner,Loc.T("There are no saved PDF repairs here. A repair appears after its progress is saved."),Loc.T("Continue saved PDF repair"),MessageBoxButtons.OK,MessageBoxIcon.Information);return null;}var matching=MatchCurrent(choices,current);if(matching!=null)return matching.PathName;if(choices.Count==1)return choices[0].PathName;using(var picker=new SavedPdfRepairPickerForm(choices)){return picker.ShowDialog(owner)==DialogResult.OK?picker.SelectedPath:null;}}
 }
 public sealed class SavedPdfRepairPickerForm:EscapeDialog {
  public string SelectedPath{get;private set;}
  public SavedPdfRepairPickerForm(IList<SavedPdfRepairChoice> choices){
   Text=Loc.T("Continue saved PDF repair");AccessibleName=Text;Size=new Size(820,480);MinimumSize=new Size(640,380);Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterParent;
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=4,Padding=new Padding(12)};layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,65));layout.RowStyles.Add(new RowStyle(SizeType.Percent,35));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));Controls.Add(layout);
   layout.Controls.Add(new Label{Text="Choose the music you want to continue or rebuild.",AutoSize=true,MaximumSize=new Size(760,0)});
   var list=new ListBox{Dock=DockStyle.Fill,HorizontalScrollbar=true,AccessibleName="Saved PDF repairs by music filename"};foreach(var choice in choices)list.Items.Add(choice);layout.Controls.Add(list);
   var details=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,AccessibleName="Saved repair progress and next passage"};layout.Controls.Add(details);
   var buttons=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Fill};var open=new Button{Text="Open saved repair",AutoSize=true};var close=new Button{Text="Cancel",AutoSize=true,DialogResult=DialogResult.Cancel};buttons.Controls.Add(open);buttons.Controls.Add(close);layout.Controls.Add(buttons);AcceptButton=open;CancelButton=close;
   Action select=()=>{var item=list.SelectedItem as SavedPdfRepairChoice;if(item!=null){SelectedPath=item.PathName;DialogResult=DialogResult.OK;Close();}};open.Click+=delegate{select();};list.DoubleClick+=delegate{select();};list.SelectedIndexChanged+=delegate{var item=list.SelectedItem as SavedPdfRepairChoice;details.Text=item==null?"":item.Title+"\r\n"+item.Progress+". "+item.Next+"\r\nLast saved: "+item.Updated.ToString("g")+"";};if(list.Items.Count>0)list.SelectedIndex=0;Shown+=delegate{list.Focus();};
  }
 }
}
