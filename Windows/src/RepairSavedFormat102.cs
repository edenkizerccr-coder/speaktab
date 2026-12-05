using System;using System.IO;using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public sealed partial class RemediationForm {
  readonly Button saveFormat=new Button{Text="Save in selected format (&Z)",AutoSize=true,Enabled=false};
  void SaveSelectedFormat(){
   if(operation!=null||discussionOperation!=null){status.Text=Loc.T("Wait for the current repair or conversation to finish before saving another format.");return;}
   if(String.IsNullOrEmpty(musicXmlMaster)||!File.Exists(musicXmlMaster)){status.Text=Loc.T("No recovered MusicXML master is ready yet. Finish the repair or rebuild the saved reading first.");return;}
   try{
    var result=RepairScoreFormats.Save(RepairedMusic.ConversionMaster(musicXmlMaster),(RepairScoreFormat)outputFormat.SelectedIndex);musicXmlMaster=result.MusicXmlPath;candidate=result.ReaderPath;
    repairedMusicCopy=RepairedMusic.PublishOrKeep(musicXmlMaster,file.Text,true);
    if(resumeCheckpoint!=null&&reportResult!=null){resumeCheckpoint.Data.MusicXmlMaster=musicXmlMaster;resumeCheckpoint.RecordOutcome(reportResult,candidate);}
    string notice=reportResult==null?"Recovered music still requires review against the original.":InAppRemediation.ReadingNotice(reportResult);
    File.WriteAllText(RepairedMusic.NoticePath(candidate),notice+"\r\n"+result.Report);
    answer.AppendText("\r\n\r\nSAVED OUTPUT FORMAT\r\n"+result.Report+Loc.T("\r\nMusicXML master: ")+musicXmlMaster+(result.GuitarProPath==null?"":Loc.T("\r\nGuitar Pro copy: ")+result.GuitarProPath));
    open.Enabled=true;status.Text=Loc.T("Saved format from the current recovered music. No AI request was sent.\r\n")+result.Report+Loc.T("\r\nMusicXML file: ")+repairedMusicCopy;ShowRepairDetails();FocusRepairStatus();
   }catch(Exception ex){if(RecoveryHandoff.IsFatal(ex))throw;status.Text=Loc.T("Could not save the selected format: ")+ex.Message+Loc.T(". The recovered MusicXML master is retained.");FocusRepairStatus();}
  }
 }
}
