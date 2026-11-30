using System;
using System.Text.RegularExpressions;

namespace AccessibleGuitarTabReader {
 public sealed class LocalRecognitionProgress {
  public int Page { get; private set; }
  public int Pages { get; private set; }
  public string Stage { get; private set; }
  public DateTime LastActivityUtc { get; private set; }
  public LocalRecognitionProgress(){Stage="Starting the local recognition engine";LastActivityUtc=DateTime.UtcNow;}
  public bool Accept(string line){
   LastActivityUtc=DateTime.UtcNow;string previous=Description;
   var count=Regex.Match(line??"",@"\b(\d{1,3}) sheets? in ");
   if(count.Success)Pages=Int32.Parse(count.Groups[1].Value);
   var page=Regex.Match(line??"",@"\[[^\]\r\n]*#(\d{1,3})\]");
   if(page.Success)Page=Int32.Parse(page.Groups[1].Value);
   var step=Regex.Match(line??"",@"StepMonitoring\s+\d+\s*\|\s*([A-Z_]+)\s*$");
   if(step.Success)Stage=StageName(step.Groups[1].Value);
   else if((line??"").Contains("ScoreExporter")&&(line??"").Contains("exported to"))Stage="Saving recognized music";
   return previous!=Description;
  }
  public string Description {get{return "Local recognition: "+(Page>0?"page "+Page+(Pages>0?Loc.T(" of ")+Pages:"")+". ":"")+Stage+". This is recognition activity, not confirmed musical accuracy.";}}
  static string StageName(string value){
   switch(value){
    case "LOAD":return "Loading the page image";
    case "BINARY":return "Separating the printed marks from the background";
    case "SCALE":return "Measuring staff spacing";
    case "GRID":return "Finding staves and systems";
    case "HEADERS":return "Reading clefs and signatures";
    case "STEM_SEEDS":case "STEMS":return "Finding note stems";
    case "BEAMS":case "CUE_BEAMS":return "Reading note beams";
    case "LEDGERS":return "Finding ledger lines";
    case "HEADS":return "Reading note heads";
    case "REDUCTION":return "Resolving overlapping musical symbols";
    case "TEXTS":return "Reading printed words and lyrics";
    case "MEASURES":return "Finding measures";
    case "CHORDS":return "Grouping simultaneous notes";
    case "CURVES":return "Reading ties and slurs";
    case "SYMBOLS":return "Reading musical symbols";
    case "LINKS":return "Connecting the recognized musical marks";
    case "RHYTHMS":return "Checking recognized rhythm";
    case "PAGE":return "Assembling the recognized page";
    default:return "Working on the current recognition stage";
   }
  }
 }
}
