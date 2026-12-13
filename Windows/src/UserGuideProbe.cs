using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class UserGuideProbe
{
    static void Check(bool result, string message) { if (!result) throw new Exception(message); }
    [STAThread] static int Main()
    {
        try
        {
            string guide = File.ReadAllText("SpeakTab User Guide.txt");
            var sections = UserGuideDocument.Sections(guide);
            string[] topics = { "Introduction", "Installing and starting SpeakTab", "Important terms", "Opening music files", "Moving through the music", "Reading guitar tabs and chord charts", "Reading your instrument or voice", "Finding music to read", "Playing and practising a passage", "Other reading options", "Saving and exporting readings", "Using voice commands and asking questions", "Working from printed music", "Creating and editing a score", "Getting help and changing keyboard shortcuts", "Troubleshooting and support", "Appendix A. Windows menus", "Appendix B. Windows keyboard shortcuts", "Appendix C. Guided tutorials and checked practice", "Appendix D. Braille music lessons and exercises", "Appendix E. Composition lessons and phrase reference" };
            foreach (string topic in topics) Check(sections.Any(s => s.Heading == topic && s.Text.Length > 100), "Missing usable instructions: " + topic);
            Check(sections.Select(section => section.Heading).SequenceEqual(topics), "Chapters and appendices appear once in reading order");
            Check(!guide.Contains("Root Build.ps1") && !guide.Contains("PUBLICATION APPROVED") && !guide.Contains("Earlier version sections"), "Release logs leaked into user instructions");
            Check(guide.Contains("https://speaktab.pages.dev/"), "Guide needs the official complete-app download location");
            string html = UserGuideDocument.ToHtml(guide);
            Check(Regex.Matches(html, "<h1>").Count == 1, "One document title");
            Check(Regex.Matches(html, "<h2 id=").Count == sections.Count, "Every section has a real heading");
            Check(html.Contains("<ul>") && html.Contains("<main id=\"guide\">") && html.Contains("<nav aria-label=\"Guide contents\">"), "Semantic instructions and landmarks");
            Check(!html.Contains("<script") && !html.Contains("<iframe"), "Guide is local static content");
            for (int i = 0; i < sections.Count; i++) Check(html.Contains("href=\"#section-" + i + "\"") && html.Contains("id=\"section-" + i + "\""), "Broken contents target");
            string lists = UserGuideDocument.ToHtml("# Guide\n\n## Task\n\n1. First action\n2. Second action\n\n- Check the result\n\n### More detail\n\nRead it here");
            Check(lists.Contains("<ol>")&&lists.Contains("<ul>")&&lists.Contains("<h3>More detail</h3>"),"Numbered actions, bullet checks and subsection headings retain semantic structure");
            string encoded = UserGuideDocument.ToHtml("# Guide\n\n## <script>\n\n<img src=x> & text");
            Check(!encoded.Contains("<script>") && !encoded.Contains("<img src=x>"), "Guide text must not become HTML markup");
            using (var form = new UserGuideForm(guide))
            {
                form.Show(); Application.DoEvents();
                var layout = form.Controls.OfType<TableLayoutPanel>().Single();
                var headings = layout.Controls.OfType<ListBox>().Single();
                var body = layout.Controls.OfType<TextBox>().Single(c => c.AccessibleName == "Guide section");
                Check(headings.Focused && headings.Items.Count == sections.Count, "Guide opens on accessible contents");
                Check(!layout.Controls.OfType<Label>().Any() &&
                    !layout.Controls.OfType<TextBox>().Any(c => c.AccessibleName == "Guide status" && c.Visible),
                    "Guide opens without a basic keyboard primer or redundant status");
                headings.SelectedIndex = sections.FindIndex(s => s.Heading == "Other reading options"); Application.DoEvents();
                Check(body.Text.Contains("Ctrl+Alt+Page Down") && body.Text.Contains("Ctrl+Alt+Page Up") && !body.Text.Contains("Get an update"), "Selected heading shows current staff navigation instructions");
                Check(body.ReadOnly && form.CancelButton != null, "Read-only text and Escape return");
                form.Size = form.MinimumSize; form.PerformLayout(); Application.DoEvents();
                foreach (Control control in layout.Controls.Cast<Control>().Where(c => c.Visible))
                    Check(control.Right <= layout.ClientSize.Width - layout.Padding.Right && control.Left >= layout.Padding.Left,
                        "Guide control clipped at minimum width: " + control.AccessibleName);
                form.GetType().GetMethod("ProcessCmdKey", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, new object[] { new Message(), Keys.Escape });
                Application.DoEvents(); Check(!form.Visible, "Escape closes guide");
            }
            using (var form = new UserGuideForm("Missing document explanation"))
            {
                form.Show(); Application.DoEvents();
                var list = form.Controls.OfType<TableLayoutPanel>().Single().Controls.OfType<ListBox>().Single();
                Check(list.Items.Count == 1, "Missing/legacy plain text remains readable"); form.Close();
            }
            var locale = typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale", true);
            var select = locale.GetMethod("Select", BindingFlags.Static | BindingFlags.NonPublic);
            select.Invoke(null, new object[] { "it-IT" });
            try
            {
                string italian = File.ReadAllText(Path.Combine("Italiano", "SpeakTab User Guide.txt"));
                var italianSections = UserGuideDocument.Sections(italian);
                string italianHtml = UserGuideDocument.ToHtml(italian);
                Check(italianSections.Count >= 20 && italianSections[0].Heading == "Introduzione",
                    "Italian guide headings remain navigable and start with the introduction");
                Check(italianHtml.Contains("<html lang=\"it\">") && italianHtml.Contains("Vai alla guida") &&
                    italianHtml.Contains("Indice della guida") && !italianHtml.Contains("Guide contents"),
                    "Browser guide uses Italian language metadata, skip link and contents landmark");
                Check(italianHtml.Contains("href=\"#section-0\"") && italianHtml.Contains("id=\"section-0\""),
                    "Italian browser contents links reach the matching sections");
                var italianKeyboard = KeyboardReferenceDocument.Topics(File.ReadAllText(Path.Combine("Italiano", "Keyboard Shortcuts.txt")));
                Check(italianKeyboard.Count >= 10 && italianKeyboard[0].Heading != "About SpeakTab",
                    "Italian keyboard reference does not show an English fallback heading");
            }
            finally { select.Invoke(null, new object[] { "en-US" }); }
            Console.WriteLine("User guide: current task coverage, direct download, native heading selection, semantic HTML/contents/steps, text escaping, fallback and Escape passed.");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
