using System;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class ItalianPdfComposerLocaleProbe
{
    static readonly BindingFlags Hidden = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    static void Check(bool okay, string message) { if (!okay) throw new Exception(message); Console.WriteLine("PASS: " + message); }
    static object Call(Type type, string method, object target, params object[] arguments)
    {
        try { return type.GetMethod(method, Hidden).Invoke(target, arguments); }
        catch (TargetInvocationException error) { throw error.InnerException; }
    }
    static object Field(Type type, string name, object target) { return type.GetField(name, Hidden).GetValue(target); }

    [STAThread]
    static int Main()
    {
        try
        {
            var assembly = typeof(ReaderForm).Assembly;
            var locale = assembly.GetType("AccessibleGuitarTabReader.AppLocale", true);
            var reader = typeof(ReaderForm);
            var resultType = reader.GetNestedType("OpenResult", BindingFlags.NonPublic);
            var entryType = assembly.GetType("AccessibleGuitarTabReader.ComposerEntryWindow", true);
            var repairType = typeof(RemediationForm);
            Call(locale, "Select", null, "it-IT");

            var result = Activator.CreateInstance(resultType, true);
            resultType.GetField("PdfTotalPages").SetValue(result, 3);
            resultType.GetField("PdfSelectableTextPages").SetValue(result, 1);
            resultType.GetField("PdfOcrCandidatePages").SetValue(result, 2);
            string pages = (string)Call(reader, "PdfPageEvidence", null, result);
            string guidance = (string)Call(reader, "PdfNoMusicGuidance", null, result);
            Check(pages.Contains("3 pagine") && pages.Contains("2 pagine erano candidate") &&
                !pages.Contains("OCR candidate") && guidance.Contains("spartito strutturato"),
                "Italian PDF evidence and recovery guidance use Italian prose");

            var score = new ComposerDocument();
            var context = new ComposerContext { PartId = score.Parts[0].Id, Measure = 1, Beat = 1,
                Staff = 1, Voice = 1, Duration = "quarter" };
            using (var entry = (Form)Activator.CreateInstance(entryType, Hidden, null,
                new object[] { score, context, null, null }, null))
            {
                var staff = (ComboBox)Field(entryType, "staff", entry);
                var duration = (ComboBox)Field(entryType, "duration", entry);
                Check(staff.Items[0].ToString() == "Automatico in base all'altezza" &&
                    staff.Items[1].ToString().StartsWith("Pentagramma superiore") &&
                    duration.Items[0].ToString() == "semibreve" &&
                    duration.Items[2].ToString() == "semiminima",
                    "Italian Composer Staff and Duration selectors show Italian values");
                duration.SelectedIndex = 8 + 2; // dotted quarter follows eight plain note lengths.
                Check(duration.Text == "semiminima con punto" &&
                    (string)Call(entryType, "DurationValue", entry) == "dotted quarter",
                    "Italian duration display retains the exact English score value");
            }

            using (var repair = new RemediationForm("example.pdf", ""))
            {
                var status = (TextBox)Field(repairType, "status", repair);
                var request = (TextBox)Field(repairType, "request", repair);
                var provider = (ComboBox)Field(repairType, "provider", repair);
                var output = (ComboBox)Field(repairType, "outputFormat", repair);
                var model = (ComboBox)Field(repairType, "model", repair);
                var effort = (ComboBox)Field(repairType, "effort", repair);
                var elapsed = (TextBox)Field(repairType, "elapsed", repair);
                Console.WriteLine("Repair initial status: " + status.Text);
                Check(status.Text.StartsWith("Pronto.") && !status.Text.Contains("Choose a file"),
                    "Italian repair window starts with Italian status");
                Check(request.Text.StartsWith("Recupera una lettura") && !request.Text.Contains("Recover an accurate") &&
                    provider.Items[0].ToString() == "Connessione ChatGPT salvata" &&
                    output.Items[0].ToString() == "Automatico" &&
                    output.Items[3].ToString().StartsWith("Testo per prospetti") &&
                    elapsed.Text.StartsWith("Tempo trascorso:"),
                    "Repair request, provider, format and elapsed time use Italian display text");
                model.Text = "gpt-6.1-sol";
                effort.SelectedIndex = 3;
                Check(effort.Text == "Alto" && (string)Call(repairType, "SelectedRepairEffort", repair) == "high",
                    "Italian effort display retains the canonical provider value");
                Call(repairType, "SetRepairOpenLabel", repair, "Open returned text in reader");
                var open = (Button)Field(repairType, "open", repair);
                Check(open.Text.Replace("&", "").Contains("Apri il testo restituito") &&
                    open.AccessibleName.Contains("Alt O") && !open.AccessibleName.Contains("Open returned"),
                    "Dynamic repair action stays Italian and preserves Alt+O");
                status.Text = "Sending excerpt.pdf to ChatGPT. Repair will appear here. Cancel repair stops waiting.";
                Check(status.Text.StartsWith("Invio di excerpt.pdf a ChatGPT.") &&
                    !status.Text.Contains("Repair will appear"),
                    "Dynamic repair progress stays Italian while preserving the source filename");
                status.Text = "Reading PDF page 2 of 5. Passage 4 of 9; completed passages: 3. Cancel preserves completed work.";
                Check(status.Text.Contains("pagina PDF 2 di 5") && status.Text.Contains("Passaggio 4 di 9") &&
                    !status.Text.Contains("Reading PDF page"),
                    "PDF passage progress preserves counts in Italian");
                status.Text = "Could not load models: network connection failed";
                Check(status.Text.StartsWith("Impossibile caricare i modelli") && !status.Text.Contains("network connection failed"),
                    "Provider error text does not switch the repair status to English");
                Check(((string)Call(repairType, "ItalianRangeLabel", null, "positions 2 through 4 on page 3 of 7")) ==
                    "posizioni 2–4 sulla pagina 3 di 7", "Saved passage range is described in Italian");
                Check(repair.RepairReportText().Contains("Assistente: Connessione ChatGPT salvata") &&
                    repair.RepairReportText().Contains("Impegno: Alto") && !repair.RepairReportText().Contains("Assistant:"),
                    "Copied repair report headings use the chosen Italian labels");
            }

            using (var lookup = new ScoreLookupForm())
            {
                bool sampleButton = false;
                foreach (Control child in lookup.Controls)
                    sampleButton |= ContainsNamedButton(child, "Prova gli esempi di esercitazione inclusi");
                var lookupStatus = (TextBox)Field(typeof(ScoreLookupForm), "status", lookup);
                Check(sampleButton && lookupStatus.Text.StartsWith("La ricerca apre"),
                    "Notation search sample action and initial status use Italian");
                lookupStatus.Text = "Search an OpenScore collection, choose a piece and a file first.";
                Check(lookupStatus.Text.StartsWith("Cerca prima una raccolta"),
                    "Notation search missing-selection status stays Italian");
                lookupStatus.Text = "The Samples folder is missing. Extract the complete Windows package or get Samples.zip from the latest GitHub release. The repository also has a Samples folder.";
                Check(lookupStatus.Text.StartsWith("La cartella Samples manca"),
                    "Notation search missing-samples status stays Italian");
            }

            using (var main = ReaderProbeSetup.Create())
            using (var composer = new ScoreComposerForm())
            {
                composer.Owner = main;
                Call(typeof(ScoreComposerForm), "InstallMenus", composer);
                var file = composer.MainMenuStrip.Items[0] as ToolStripMenuItem;
                bool save = false, saveAs = false;
                foreach (ToolStripItem item in file.DropDownItems)
                {
                    var menu = item as ToolStripMenuItem;
                    if (menu == null) continue;
                    save |= menu.Text.Replace("&", "") == "Salva progetto...";
                    saveAs |= menu.Text.Replace("&", "") == "Salva come... (X)" &&
                        menu.ShortcutKeyDisplayString == "Ctrl+Shift+S";
                }
                Check(save && saveAs, "Composer File menu displays Italian save actions and preserves shortcuts");
            }

            Call(locale, "Select", null, "en-US");
            Check((string)Call(reader, "PdfPageEvidence", null, result) ==
                "PDF has 3 pages; selectable text was found on 1 page and 2 pages were OCR candidates. These counts do not verify printed notes." &&
                (string)Call(entryType, "DurationLabel", null, "whole") == "whole",
                "Returning to English restores the original PDF and duration wording");
            using (var repair = new RemediationForm("example.pdf", ""))
            {
                var provider = (ComboBox)Field(repairType, "provider", repair);
                var output = (ComboBox)Field(repairType, "outputFormat", repair);
                var request = (TextBox)Field(repairType, "request", repair);
                Check(provider.Items[0].ToString() == "ChatGPT saved connection" &&
                    output.Items[0].ToString() == "Automatic" && request.Text.StartsWith("Recover an accurate"),
                    "English repair selectors and request retain their original text");
            }
            return 0;
        }
        catch (Exception error) { Console.WriteLine(error.GetBaseException()); return 1; }
    }

    static bool ContainsNamedButton(Control root, string name)
    {
        var button = root as Button;
        if (button != null && button.AccessibleName == name) return true;
        foreach (Control child in root.Controls)
            if (ContainsNamedButton(child, name)) return true;
        return false;
    }
}
