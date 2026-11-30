using System;using System.IO;using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public sealed partial class ScoreComposerForm {
  void ExportGuitarPro(){
   if(candidate!=null||!String.IsNullOrWhiteSpace(request.Text)||EntryDraft!=null&&(EntryDraft.Notes.Count>0||!String.IsNullOrWhiteSpace(EntryDraft.PitchText))){if(MessageBox.Show(this,"Some entry is still waiting for review or Apply. Export the already-applied score only? Choose No to finish those notes first.","Export Guitar Pro",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;}
   using(var save=new SaveFileDialog{Title="Export composition as Guitar Pro with a MusicXML master",Filter="Guitar Pro score|*.gp",DefaultExt="gp",FileName=SafeName(score.Settings.Title)+".gp",OverwritePrompt=true}){
    if(save.ShowDialog(this)!=DialogResult.OK)return;
    ExportGuitarProTo(save.FileName);
   }
  }
  void ExportGuitarProTo(string destination){string xml=ComposerMusicXml.Export(score);var result=RepairScoreFormats.SaveComposition(destination,xml);status.Text=result.Report+"\r\nMusicXML master: "+result.MusicXmlPath+(result.GuitarProPath==null?"":"\r\nGuitar Pro copy: "+result.GuitarProPath)+"\r\nThe editable project and unfinished entry remain separate.";status.Focus();}
 }
}
