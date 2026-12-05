using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;

namespace AccessibleGuitarTabReader
{
    internal sealed class ReadingFormatDialog : EscapeDialog
    {
        internal readonly ListBox Formats;

        internal ReadingFormatDialog(string title, string label, string[] formats)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            Width = 560;
            Height = 275;
            Formats = new ListBox { Dock = DockStyle.Fill, AccessibleName = label };
            Formats.Items.AddRange(formats);
            Formats.SelectedIndex = 0;
            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
            var save = new Button { Text = "&Continue", DialogResult = DialogResult.OK, AutoSize = true };
            var cancel = new Button { Text = "C&ancel", DialogResult = DialogResult.Cancel, AutoSize = true };
            actions.Controls.AddRange(new Control[] { save, cancel });
            Controls.Add(Formats);
            Controls.Add(actions);
            AcceptButton = save;
            CancelButton = cancel;
            Shown += delegate { Formats.Focus(); };
        }

        internal static int ChooseExport(IWin32Window owner, string title, params string[] formats)
        {
            using (var dialog = new ReadingFormatDialog(title, "Export format", formats))
                return dialog.ShowDialog(owner) == DialogResult.OK ? dialog.Formats.SelectedIndex : -1;
        }
    }

    internal static class ReadingWordExport
    {
        private const string Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        private const string OfficeRelationship = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/";
        private const string PackageRelationship = "http://schemas.openxmlformats.org/package/2006/relationships";
        private const string WordContent = "application/vnd.openxmlformats-officedocument.wordprocessingml.";

        internal static void Save(string path, string title, IEnumerable<PracticeExchangePosition> positions,
            string introduction, string source)
        {
            path = Path.GetFullPath(path);
            string temporary = Path.Combine(Path.GetDirectoryName(path), Path.GetRandomFileName());
            try
            {
                using (var output = new FileStream(temporary, FileMode.CreateNew))
                using (var package = new ZipArchive(output, ZipArchiveMode.Create))
                {
                    WritePart(package, "[Content_Types].xml",
                        "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                        "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                        "<Override PartName=\"/word/document.xml\" ContentType=\"" + WordContent + "document.main+xml\"/>" +
                        "<Override PartName=\"/word/styles.xml\" ContentType=\"" + WordContent + "styles+xml\"/></Types>");
                    WritePart(package, "_rels/.rels", Relationship("officeDocument", "word/document.xml"));
                    WritePart(package, "word/_rels/document.xml.rels", Relationship("styles", "styles.xml"));
                    WritePart(package, "word/styles.xml",
                        "<w:styles xmlns:w=\"" + Word + "\">" +
                        "<w:style w:type=\"paragraph\" w:default=\"1\" w:styleId=\"Normal\"><w:name w:val=\"Normal\"/></w:style>" +
                        Style("Title", "Title", null, 40) +
                        Style("Heading1", "heading 1", 0, 32) +
                        Style("Heading2", "heading 2", 1, 26) + "</w:styles>");
                    using (var document = XmlWriter.Create(package.CreateEntry("word/document.xml").Open(),
                        new XmlWriterSettings { CloseOutput = true, Encoding = new UTF8Encoding(false) }))
                    {
                        document.WriteStartElement("w", "document", Word);
                        document.WriteStartElement("w", "body", Word);
                        Paragraph(document, title, "Title");
                        Lines(document, introduction);
                        int measure = Int32.MinValue;
                        foreach (var position in positions)
                        {
                            if (position.Measure != measure)
                            {
                                measure = position.Measure;
                                Paragraph(document, "Measure " + measure, "Heading1");
                            }
                            Paragraph(document, Regex.Replace(position.Beat, @"^B(?=[0-9?])", "Beat "), "Heading2");
                            Lines(document, position.Text);
                            if (!String.IsNullOrWhiteSpace(position.Note))
                                Lines(document, "Practice note: " + position.Note);
                        }
                        if (!String.IsNullOrWhiteSpace(source))
                        {
                            Paragraph(document, "Imported source text", "Heading1");
                            Lines(document, source);
                        }
                        document.WriteEndElement();
                        document.WriteEndElement();
                    }
                }
                if (File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }

        private static string Relationship(string type, string target)
        {
            return "<Relationships xmlns=\"" + PackageRelationship + "\"><Relationship Id=\"rId1\" Type=\"" +
                OfficeRelationship + type + "\" Target=\"" + target + "\"/></Relationships>";
        }

        private static string Style(string id, string name, int? outline, int size)
        {
            return "<w:style w:type=\"paragraph\" w:styleId=\"" + id + "\"><w:name w:val=\"" + name +
                "\"/><w:basedOn w:val=\"Normal\"/><w:next w:val=\"Normal\"/><w:qFormat/><w:pPr><w:keepNext/><w:keepLines/>" +
                "<w:spacing w:before=\"200\" w:after=\"80\"/>" +
                (outline.HasValue ? "<w:outlineLvl w:val=\"" + outline.Value + "\"/>" : "") +
                "</w:pPr><w:rPr><w:b/><w:sz w:val=\"" + size + "\"/></w:rPr></w:style>";
        }

        private static void WritePart(ZipArchive package, string path, string xml)
        {
            using (var writer = new StreamWriter(package.CreateEntry(path).Open(), new UTF8Encoding(false)))
                writer.Write(xml);
        }

        private static void Lines(XmlWriter writer, string text)
        {
            if (String.IsNullOrWhiteSpace(text)) return;
            foreach (string line in text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
                Paragraph(writer, line, null);
        }

        private static void Paragraph(XmlWriter writer, string text, string style)
        {
            writer.WriteStartElement("w", "p", Word);
            if (style != null)
            {
                writer.WriteStartElement("w", "pPr", Word);
                writer.WriteStartElement("w", "pStyle", Word);
                writer.WriteAttributeString("w", "val", Word, style);
                writer.WriteEndElement();
                writer.WriteEndElement();
            }
            writer.WriteStartElement("w", "r", Word);
            writer.WriteStartElement("w", "t", Word);
            writer.WriteAttributeString("xml", "space", "http://www.w3.org/XML/1998/namespace", "preserve");
            writer.WriteString(Regex.Replace(text ?? "", @"[\u0000-\u0008\u000B\u000C\u000E-\u001F\uFFFE\uFFFF]", ""));
            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.WriteEndElement();
        }
    }

    public sealed partial class ReaderForm
    {
        private void WritePracticeWord(string path)
        {
            ReadingWordExport.Save(path, beatChart == null ? document.Title : ChineseNarrationText.LocalizeTitle(beatChart.Title),
                PracticeExchangePositions(), ExchangeIntroduction(), ExchangeSource());
        }
    }
}
