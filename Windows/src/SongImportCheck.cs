using System;
using System.IO;
namespace AccessibleGuitarTabReader {
 public static class SongImportCheck {
  public static bool CheckFile(SongDownloadPage page,out string reason){
   if(page.Extension==".pdf")return CheckPdf(page,out reason);
   reason="";if(page.FileBytes==null){ if(String.IsNullOrWhiteSpace(page.ChartText)){reason=Loc.T("No chart text was recovered.");return false;} BeatChart textChart;if(ChordFileLoader.TryParse(page.ChartText,out textChart,out reason) && textChart.Beats.Count>0)return true;var textTab=TabParser.Parse(page.ChartText);bool valid=textTab.TabBlockCount>0 && textTab.Events.Count>0;if(!valid)reason=Loc.T("Page text did not produce playable tab or chords.");return valid; }
   BeatChart chart;
   if(page.Extension==".gp" || page.Extension==".gpx" || page.Extension==".gp3" || page.Extension==".gp4" || page.Extension==".gp5"){
    bool okay=GuitarProLoader.TryParse(page.FileBytes,out chart,out reason);if(okay)page.Material="Guitar Pro TAB - import checked";return okay;
   }
   string path=Path.Combine(Path.GetTempPath(),"guitar-check-"+Guid.NewGuid().ToString("N")+page.Extension);
   try{File.WriteAllBytes(path,page.FileBytes);
    if(page.Extension==".mscz" || page.Extension==".mscx")return MuseScoreLoader.TryImport(path,out chart,out reason);
    if(page.Extension==".musicxml" || page.Extension==".mxl" || page.Extension==".xml")return MusicXmlLoader.TryImport(path,out chart,out reason);
    string text=System.Text.Encoding.UTF8.GetString(page.FileBytes);if(ChordFileLoader.TryParse(text,out chart,out reason))return true;var tab=TabParser.Parse(text);return tab.TabBlockCount>0 && tab.Events.Count>0;
   }finally{try{if(File.Exists(path))File.Delete(path);}catch(IOException){}}
  }
  public static bool CheckPdf(SongDownloadPage page,out string reason){
   reason="";if(page.FileBytes==null || page.Extension!=".pdf")return true;
   string path=Path.Combine(Path.GetTempPath(),"guitar-check-"+Guid.NewGuid().ToString("N")+".pdf");
   try{
    File.WriteAllBytes(path,page.FileBytes);BeatChart chart;string error;
    var result=PdfPickingLoader.TryImportPart(path,0,out chart,out error);
    if(result==PdfPickingImportStatus.Imported){page.Material="PDF TAB - import checked; "+chart.Beats.Count+" picking positions";reason=Loc.IsChinese?ReaderForm.ChineseImportNotice(chart.ImportNotice):chart.ImportNotice;return true;}
    if(error!=null && error.StartsWith("MULTIPLE_PDF_GUITARS")){page.Material="PDF TAB - choose guitar part when opening";return true;}
    string text;
    if(PdfTextLoader.TryExtract(path,out text,out error)){
     if(ChordFileLoader.TryParse(text,out chart,out error)){page.Material="PDF chord chart - import checked; inferred practice count";return true;}
     var tab=TabParser.Parse(text);if(tab.TabBlockCount>0 && tab.Events.Count>0){page.Material="PDF text TAB - import checked";return true;}
    }
    reason=Loc.T("The PDF downloaded, but SpeakTab could not import a playable tab or chord chart. Its notation may be embedded images or standard staff notation. It has not been added as a usable song. Open a source page with selectable tab/chord text and use Paste page text, or find a different version.");return false;
   }finally{try{if(File.Exists(path))File.Delete(path);}catch(IOException){}}
  }
 }
}
