namespace AccessibleGuitarTabReader {
 public sealed partial class TabSearchForm {
  private static string SourceDownloadHelp(TabSource source){
   const string fileRoute=" When the site offers a supported file, save it and choose Open downloaded file here, or press Ctrl+O in the Reader. Check the imported music against its source.";
   switch(source.Domain){
    case "gtptabs.com":return Loc.T("Choose an import-checked result here, or inspect the source page for an offered Guitar Pro download. A listing does not establish complete or accurate music.")+Loc.T(fileRoute);
    case "guitartabsexplorer.com":case "gotabs.com":case "musicnoteslib.com":case "chordlines.com":case "tabfan.com":return Loc.T("For selectable tab or chord text, copy the music and use Paste page text (Ctrl+Shift+V). Chord names do not supply a melody or picking pattern, and text spacing may not give exact rhythm.");
    case "classicalguitarshed.com":case "sixstringfingerpicking.com":return Loc.T("Check the lesson page for an actual PDF download. A free lesson or video does not guarantee a free score.")+Loc.T(fileRoute);
    case "ultimate-guitar.com":return Loc.T("Open the provider in your browser and sign in there if needed. Community tab or chord text may be selectable; Pro or Official interactive viewing may not include an exportable file. Use a supported download only where offered.")+Loc.T(fileRoute);
    case "guitar-pro.com":return Loc.T("Check whether the selected page offers a downloadable Guitar Pro file. Access to a protected mySongBook score does not guarantee export into SpeakTab.")+Loc.T(fileRoute);
    case "bluemorris.com":return Loc.T("Open the lesson page and check whether it offers a downloadable PDF. Some resources may require separate access.")+Loc.T(fileRoute);
    case "guitaralliance.com":return Loc.T("Use the provider's PDF download library and check the actual file. Some lesson links may be unavailable.")+Loc.T(fileRoute);
    case "truefire.com":return Loc.T("Open your own course in the provider's browser or app. SpeakTab does not search private course contents. Check whether this lesson offers a PDF or Guitar Pro file; a video alone is not an importable score.")+Loc.T(fileRoute);
    case "musora.com":return Loc.T("Open your own lesson in the provider's browser or app. Check its offered resources; a membership does not guarantee a downloadable score for every lesson.")+Loc.T(fileRoute);
    case "justinguitar.com":case "laurenbateman.com":case "guitarlessons365.com":return Loc.T("Open the lesson and check for an actual selectable chart or supported file. A visible lesson or video alone does not supply an importable score.")+Loc.T(fileRoute);
    default:return Loc.T("Check the source page for an actual supported file or selectable music text. A search result is not an imported score.")+Loc.T(fileRoute);
   }
  }
 }
}
