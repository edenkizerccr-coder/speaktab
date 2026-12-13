using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed class GuideSection
    {
        public string Heading;
        public string Text;
        public override string ToString() { return Heading; }
    }

    public static class UserGuideDocument
    {
        public static List<GuideSection> Sections(string text)
        {
            var result = new List<GuideSection>();
            var section = new GuideSection { Heading = AppLocale.Language == "it-IT" ? "Informazioni su SpeakTab" : "About SpeakTab", Text = "" };
            var body = new StringBuilder();
            foreach (string raw in (text ?? "").Replace("\r", "").Split('\n'))
            {
                if (raw.StartsWith("# ", StringComparison.Ordinal)) continue;
                if (raw.StartsWith("## ", StringComparison.Ordinal))
                {
                    section.Text = body.ToString().Trim();
                    if (section.Text.Length > 0) result.Add(section);
                    section = new GuideSection { Heading = raw.Substring(3).Trim() };
                    body.Clear();
                }
                else body.AppendLine(raw);
            }
            section.Text = body.ToString().Trim();
            if (section.Text.Length > 0) result.Add(section);
            return result;
        }

        private static string Encode(string text)
        {
            return Regex.Replace(WebUtility.HtmlEncode(text), @"https://[^\s<>]+", delegate(Match m)
            { return "<a href=\"" + m.Value + "\">" + m.Value + "</a>"; });
        }

        private static string BodyHtml(string text)
        {
            var output = new StringBuilder();
            var block = new StringBuilder();
            string list = null;
            bool item = false;
            Action flush = delegate
            {
                if (block.Length == 0) return;
                output.Append(item ? "<li>" : "<p>").Append(Encode(block.ToString()))
                    .AppendLine(item ? "</li>" : "</p>");
                block.Clear();
            };
            Action closeList = delegate
            {
                if (list != null) { output.AppendLine("</" + list + ">"); list = null; }
            };
            foreach (string raw in text.Replace("\r", "").Split('\n'))
            {
                string line = raw.Trim();
                if (line.Length == 0) { flush(); item = false; continue; }
                Match heading = Regex.Match(line, @"^(#{3,6})\s+(.+)$");
                if(heading.Success){flush();item=false;closeList();int level=heading.Groups[1].Length;output.Append("<h"+level+">").Append(Encode(heading.Groups[2].Value)).AppendLine("</h"+level+">");continue;}
                Match number = Regex.Match(line, @"^\d+\.\s+(.*)$");
                bool bullet = line.StartsWith("- ", StringComparison.Ordinal);
                if (number.Success || bullet)
                {
                    flush();
                    string kind = number.Success ? "ol" : "ul";
                    if (list != kind) { closeList(); output.AppendLine("<" + kind + ">"); list = kind; }
                    item = true; block.Append(number.Success ? number.Groups[1].Value : line.Substring(2));
                }
                else
                {
                    if (!item || !raw.StartsWith("  ", StringComparison.Ordinal))
                    {
                        if (item) { flush(); item = false; }
                        closeList();
                    }
                    if (block.Length > 0) block.Append(' ');
                    block.Append(line);
                }
            }
            flush(); closeList(); return output.ToString();
        }

        public static string ToHtml(string text)
        {
            var sections = Sections(text);
            bool italian = AppLocale.Language == "it-IT";
            var html = new StringBuilder("<!doctype html>\n<html lang=\"" + (italian ? "it" : "en") + "\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><title>" + (italian ? "Manuale utente di SpeakTab" : "SpeakTab user guide") + "</title>\n");
            html.AppendLine("<style>:root{color-scheme:light dark}body{font:1.1rem/1.6 system-ui,sans-serif;max-width:52rem;margin:2rem auto;padding:0 1.2rem}h1,h2{line-height:1.25}h2{margin-top:2.4rem}li{margin:.4rem 0}a:focus{outline:3px solid currentColor;outline-offset:3px}a{overflow-wrap:anywhere}@media print{nav,.skip{display:none}h2{break-after:avoid}}</style></head><body>");
            html.AppendLine(italian
                ? "<a class=\"skip\" href=\"#guide\">Vai alla guida</a><header><h1>Manuale utente di SpeakTab</h1></header><nav aria-label=\"Indice della guida\"><ul>"
                : "<a class=\"skip\" href=\"#guide\">Skip to guide</a><header><h1>SpeakTab user guide</h1></header><nav aria-label=\"Guide contents\"><ul>");
            for (int i = 0; i < sections.Count; i++)
                html.Append("<li><a href=\"#section-").Append(i).Append("\">").Append(WebUtility.HtmlEncode(sections[i].Heading)).AppendLine("</a></li>");
            html.AppendLine("</ul></nav><main id=\"guide\">");
            for (int i = 0; i < sections.Count; i++)
                html.Append("<section aria-labelledby=\"heading-").Append(i).Append("\" id=\"section-").Append(i).Append("\"><h2 id=\"heading-").Append(i).Append("\">")
                    .Append(WebUtility.HtmlEncode(sections[i].Heading)).AppendLine("</h2>")
                    .Append(BodyHtml(sections[i].Text)).AppendLine("</section>");
            return html.AppendLine("</main></body></html>").ToString();
        }
    }

    public sealed class UserGuideForm : EscapeDialog
    {
        public UserGuideForm(string guide)
        {
            Text = "SpeakTab - User guide";
            AccessibleName = Text;
            Font = new Font("Segoe UI", 10F);
            Size = new Size(900, 700); MinimumSize = new Size(640, 500);
            StartPosition = FormStartPosition.CenterParent;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var headings = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false, HorizontalScrollbar = true, AccessibleName = "Guide headings", TabIndex = 0 };
            var body = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, AccessibleName = "Guide section", AccessibleRole = AccessibleRole.Text, TabIndex = 1 };
            var status = new TextBox { Dock = DockStyle.Fill, ReadOnly = true, AccessibleName = "Guide status", Visible = false, TabIndex = 2 };
            foreach (var section in UserGuideDocument.Sections(guide)) headings.Items.Add(section);
            headings.SelectedIndexChanged += delegate
            {
                var section = headings.SelectedItem as GuideSection;
                body.Text = section == null ? "" : section.Heading + "\r\n\r\n" + Regex.Replace(section.Text,@"(?m)^#{3,6}\s+",String.Empty);
                body.SelectionStart = 0;
            };
            layout.Controls.Add(headings, 0, 0); layout.Controls.Add(body, 0, 1); layout.Controls.Add(status, 0, 2);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, TabIndex = 3 };
            var browser = new Button { Text = "&Open guide with headings in browser", AutoSize = true, AccessibleName = "Open guide with headings in browser", TabIndex = 0 };
            browser.Click += delegate
            {
                try
                {
                    string folder = Path.Combine(Path.GetTempPath(), "SpeakTabHelp");
                    Directory.CreateDirectory(folder);
                    string path = Path.Combine(folder, "UserGuide-" + Guid.NewGuid().ToString("N") + ".html");
                    File.WriteAllText(path, UserGuideDocument.ToHtml(guide), new UTF8Encoding(false));
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                    status.Text = AppLocale.Language == "it-IT" ? "Guida aperta nel browser." : "Guide opened in your browser.";
                    status.Visible = true;
                }
                catch (Exception ex) { status.Text = (AppLocale.Language == "it-IT" ? "Impossibile aprire la guida nel browser. " : "Could not open the browser guide. ") + ex.Message; status.Visible = true; status.Focus(); }
            };
            var word = new Button { Text = "Open full &Word manual", AutoSize = true,
                AccessibleName = "Open full Word manual", TabIndex = 1 };
            word.Click += delegate
            {
                try
                {
                    string folder = AppDomain.CurrentDomain.BaseDirectory;
                    string relative = AppLocale.Language == "it-IT"
                        ? Path.Combine("Italiano", "SpeakTab User Manual.docx")
                        : "SpeakTab User Manual.docx";
                    string[] paths = {
                        Path.Combine(folder, "MusicRecognition", "SpeakTab", "Guides", relative),
                        Path.Combine(folder, "Guides", relative),
                        Path.Combine(folder, "docs", relative),
                        Path.Combine(folder, "..", "docs", relative)
                    };
                    string path = paths.FirstOrDefault(File.Exists);
                    if (path == null)
                    {
                        status.Text = AppLocale.Language == "it-IT"
                            ? "Manca il manuale Word in italiano. Tieni la cartella Guides\\Italiano con SpeakTab.exe."
                            : "The Word manual is missing. Keep its Guides folder with SpeakTab.exe.";
                        status.Visible = true;
                        status.Focus();
                        return;
                    }
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                    status.Text = AppLocale.Language == "it-IT" ? "Manuale Word aperto." : "Word manual opened.";
                    status.Visible = true;
                }
                catch (Exception ex)
                {
                    status.Text = (AppLocale.Language == "it-IT" ? "Impossibile aprire il manuale Word. " : "Could not open the Word manual. ") + ex.Message;
                    status.Visible = true;
                    status.Focus();
                }
            };
            var close = new Button { Text = "&Close", AutoSize = true, AccessibleName = "Close user guide", DialogResult = DialogResult.Cancel, TabIndex = 2 };
            close.Click += delegate { Close(); };
            buttons.Controls.Add(browser); buttons.Controls.Add(word); buttons.Controls.Add(close); layout.Controls.Add(buttons, 0, 3);
            Controls.Add(layout); CancelButton = close;
            Shown += delegate { if (headings.Items.Count > 0) headings.SelectedIndex = 0; headings.Focus(); };
        }
    }

    public static class KeyboardReferenceDocument
    {
        public static List<GuideSection> Topics(string text)
        {
            var sections = UserGuideDocument.Sections(text);
            // The keyboard file starts with a version and a printed contents list.
            // Its real topics begin at the first ## heading.
            if (sections.Count > 1 && (sections[0].Heading == "About SpeakTab" || sections[0].Heading == "Informazioni su SpeakTab"))
                sections.RemoveAt(0);
            if (sections.Count == 1 && (sections[0].Heading == "About SpeakTab" || sections[0].Heading == "Informazioni su SpeakTab"))
                sections[0].Heading = AppLocale.Language == "it-IT" ? "Riferimento dei comandi da tastiera" : "Keyboard reference";
            return sections;
        }
    }

    public sealed class KeyboardReferenceForm : EscapeDialog
    {
        public KeyboardReferenceForm(string reference)
        {
            Text = "SpeakTab - Keyboard shortcuts";
            AccessibleName = Text;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(900, 700);
            MinimumSize = new Size(640, 500);
            Font = new Font("Segoe UI", 10F);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 3 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 175));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var topics = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false, HorizontalScrollbar = true,
                AccessibleName = "Keyboard topics", TabIndex = 0 };
            var body = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
                ScrollBars = ScrollBars.Vertical, AccessibleName = "Keyboard topic text", AccessibleRole = AccessibleRole.Text, TabIndex = 1 };
            foreach (var section in KeyboardReferenceDocument.Topics(reference)) topics.Items.Add(section);
            topics.SelectedIndexChanged += delegate
            {
                var section = topics.SelectedItem as GuideSection;
                body.Text = section == null ? "" : section.Heading + "\r\n\r\n" +
                    Regex.Replace(section.Text, @"(?m)^#{3,6}\s+", String.Empty);
                body.SelectionStart = 0;
            };
            topics.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode != Keys.Enter) return;
                body.Focus();
                e.Handled = true;
                e.SuppressKeyPress = true;
            };
            topics.MouseClick += delegate(object sender, MouseEventArgs e)
            {
                // A single click opens the selected topic for reading. Keyboard
                // selection still leaves focus in the list so arrows browse topics.
                if (topics.IndexFromPoint(e.Location) == topics.SelectedIndex &&
                    topics.SelectedIndex >= 0) body.Focus();
            };
            topics.DoubleClick += delegate { body.Focus(); };
            layout.Controls.Add(topics, 0, 0);
            layout.Controls.Add(body, 0, 1);
            var close = new Button { Text = "&Close", AutoSize = true, AccessibleName = "Close keyboard reference",
                DialogResult = DialogResult.Cancel, TabIndex = 2 };
            close.Click += delegate { Close(); };
            layout.Controls.Add(close, 0, 2);
            Controls.Add(layout);
            CancelButton = close;
            Shown += delegate { if (topics.Items.Count > 0) topics.SelectedIndex = 0; topics.Focus(); };
        }
    }
}
