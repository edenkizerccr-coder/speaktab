namespace AccessibleGuitarTabReader {
 public sealed partial class TabSearchForm {
  private static string SourceDownloadHelp(TabSource source){
   const string fileRoute=" When the site offers a supported file, save it and choose Open downloaded file here, or press Ctrl+O in the Reader. Check the imported music against its source.";
   switch(source.Domain){
    case "gtptabs.com":return "Choose an import-checked result here, or inspect the source page for an offered Guitar Pro download. A listing does not establish complete or accurate music."+fileRoute;
    case "guitartabsexplorer.com":case "gotabs.com":case "musicnoteslib.com":case "chordlines.com":case "tabfan.com":return "For selectable tab or chord text, copy the music and use Paste page text (Ctrl+Shift+V). Chord names do not supply a melody or picking pattern, and text spacing may not give exact rhythm.";
    case "classicalguitarshed.com":case "sixstringfingerpicking.com":return "Check the lesson page for an actual PDF download. A free lesson or video does not guarantee a free score."+fileRoute;
    case "ultimate-guitar.com":return "Open the provider in your browser and sign in there if needed. Community tab or chord text may be selectable; Pro or Official interactive viewing may not include an exportable file. Use a supported download only where offered."+fileRoute;
    case "guitar-pro.com":return "Check whether the selected page offers a downloadable Guitar Pro file. Access to a protected mySongBook score does not guarantee export into SpeakTab."+fileRoute;
    case "bluemorris.com":return "Open the lesson page and check whether it offers a downloadable PDF. Some resources may require separate access."+fileRoute;
    case "guitaralliance.com":return "Use the provider's PDF download library and check the actual file. Some lesson links may be unavailable."+fileRoute;
    case "truefire.com":return "Open your own course in the provider's browser or app. SpeakTab does not search private course contents. Check whether this lesson offers a PDF or Guitar Pro file; a video alone is not an importable score."+fileRoute;
    case "musora.com":return "Open your own lesson in the provider's browser or app. Check its offered resources; a membership does not guarantee a downloadable score for every lesson."+fileRoute;
    case "justinguitar.com":case "laurenbateman.com":case "guitarlessons365.com":return "Open the lesson and check for an actual selectable chart or supported file. A visible lesson or video alone does not supply an importable score."+fileRoute;
    default:return "Check the source page for an actual supported file or selectable music text. A search result is not an imported score."+fileRoute;
   }
  }
 }
}
