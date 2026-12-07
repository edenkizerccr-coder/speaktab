using System;using System.IO;using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public sealed partial class ScoreComposerForm {
  void ExportGuitarPro(){
   if(candidate!=null||!String.IsNullOrWhiteSpace(request.Text)||EntryDraft!=null&&(EntryDraft.Notes.Count>0||!String.IsNullOrWhiteSpace(EntryDraft.PitchText))){if(MessageBox.Show(this,Loc.T("Some entry is still waiting for review or Apply. Export the already-applied score only? Choose No to finish those notes first."),Loc.T("Export Guitar Pro"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;}
   using(var save=new SaveFileDialog{Title=Loc.T("Export composition as Guitar Pro with a MusicXML master"),Filter="Guitar Pro score|*.gp",DefaultExt="gp",FileName=SafeName(score.Settings.Title)+".gp",OverwritePrompt=true}){
    if(save.ShowDialog(this)!=DialogResult.OK)return;
    ExportGuitarProTo(save.FileName);
   }
  }
  void ExportGuitarProTo(string destination){string xml=ComposerMusicXml.Export(score);var result=RepairScoreFormats.SaveComposition(destination,xml);status.Text=result.Report+Loc.T("\r\nMusicXML master: ")+result.MusicXmlPath+(result.GuitarProPath==null?"":Loc.T("\r\nGuitar Pro copy: ")+result.GuitarProPath)+Loc.T("\r\nThe editable project and unfinished entry remain separate.");status.Focus();}
 }
}
