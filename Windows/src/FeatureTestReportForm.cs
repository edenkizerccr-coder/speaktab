using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader
{
    public sealed class FeatureTestReportForm : EscapeDialog
    {
        public static readonly string[] Areas = { "Keyboard focus and JAWS/NVDA/Braille", "Open each supported import format and choose a part", "Source completeness, lyrics, notes, chords, rhythm and import warnings", "Note/measure/chord/section/string navigation", "Explanations, concise reading and compact notation", "Playback, speed and stopping", "Measure and beat loops, count-in and bookmarks", "Practice notes and saved practice position", "Save, reopen, export and original-file preservation", "Find music, checked downloads and browser-only sources", "Review/repair, corrections and alternate references", "Menus, command palette and all context keys", "Custom shortcuts: assign, reassign, clear, restore, cancel and reopen", "Help, all tutorials, read-aloud and stopping audio", "Free offline microphone commands and Windows speech", "Regular AI answers and optional cloud speech", "Live AI: full app guide and task-by-task instruction", "Live AI: reader navigation while chat/microphone remain active", "Live AI: source/reference tools, boundaries and cancellation", "Update/recovery and failure messages", "Optional test report review, copy, save and email draft" };
        readonly TextBox report, status;
        public string ReportText { get { return report.Text; } }
        public static string Template()
        {
            var text = new StringBuilder("SpeakTab feature test results\r\nApp version: " + typeof(ReaderForm).Assembly.GetName().Version + "\r\nTest date: \r\nWindows / screen reader / Braille or audio setup (optional): \r\n\r\nFor each area, replace Not tested only after observing the result. Add the exact step, expected behavior, actual result and last announcement for failures. Partial testing stays Not tested or is described as partial.\r\n\r\n");
            foreach (string area in Areas) text.AppendLine(area + "\r\nResult: Not tested\r\nNotes: \r\n");
            return text.ToString();
        }
        public static string ReviewedReport(string text) { return Regex.Replace(text ?? "", @"\b(?:sk-[A-Za-z0-9_-]{8,}|Bearer\s+[A-Za-z0-9._-]{8,})", "[secret removed]", RegexOptions.IgnoreCase); }
        public static string EmailDraftUri() { return "mailto:" + ReportEmail.Recipient + "?subject=" + Uri.EscapeDataString("SpeakTab bug or feature test results") + "&body=" + Uri.EscapeDataString("Please paste the bug details or feature test results copied by SpeakTab here. Review them, remove anything private, and send when ready."); }
        public FeatureTestReportForm(string previous)
        {
            Text = AccessibleName = "SpeakTab feature test report"; Size = new Size(900, 680); MinimumSize = new Size(650, 480); Font = new Font("Segoe UI", 10); StartPosition = FormStartPosition.CenterParent;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75)); layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); Controls.Add(layout);
            var introLabel = new Label { AutoSize = true, MaximumSize = new Size(820, 0) };
            Loc.SetComposedText(introLabel,
                "Record your observed results here. No music, source paths, account details or settings are collected automatically. Review your typed notes before sharing. Email copies the full report and opens a short draft to " + ReportEmail.Recipient + "; paste the report and press Send yourself.",
                Loc.T("Record your observed results here. No music, source paths, account details or settings are collected automatically. Review your typed notes before sharing. Email copies the full report and opens a short draft to ") + ReportEmail.Recipient + Loc.T("; paste the report and press Send yourself."));
            layout.Controls.Add(introLabel, 0, 0);
            report = new TextBox { Dock = DockStyle.Fill, Multiline = true, AcceptsReturn = true, ScrollBars = ScrollBars.Vertical, MaxLength = 60000, AccessibleName = "Feature test results", Text = previous ?? Template() }; layout.Controls.Add(report, 0, 1);
            status = new TextBox { ReadOnly = true, Multiline = true, Dock = DockStyle.Fill, AccessibleName = "Test report status", Text = "Alt+Tab switches to the reader while you test." }; layout.Controls.Add(status, 0, 2);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true }; layout.Controls.Add(buttons, 0, 3);
            var copy = new Button { Text = "&Copy reviewed report", AutoSize = true, AccessibleName = "Copy reviewed feature test report" }; copy.Click += delegate { try { Clipboard.SetText(ReviewedReport(report.Text)); Loc.SetText(status, "Report copied."); } catch (Exception ex) { status.Text = Loc.T("Could not copy the report. ") + ex.Message; } status.Focus(); }; buttons.Controls.Add(copy);
            var save = new Button { Text = "&Save report...", AutoSize = true, AccessibleName = "Save reviewed feature test report to a chosen file" }; save.Click += delegate { using (var picker = new SaveFileDialog { Title = Loc.T("Save feature test results"), FileName = "SpeakTab feature test results.txt", Filter = "Text report|*.txt", DefaultExt = "txt", AddExtension = true }) { if (picker.ShowDialog(this) != DialogResult.OK) return; try { File.WriteAllText(picker.FileName, ReviewedReport(report.Text), new UTF8Encoding(false)); Loc.SetText(status, "Report saved."); } catch (Exception ex) { status.Text = Loc.T("Report was not saved. ") + ex.Message; } status.Focus(); } }; buttons.Controls.Add(save);
            var email = new Button { Text = "&Email bug or test results to the developer...", AutoSize = true, AccessibleName = "Open email draft to the developer" }; email.Click += delegate { try { Clipboard.SetText(ReviewedReport(report.Text)); Process.Start(new ProcessStartInfo(EmailDraftUri()) { UseShellExecute = true }); status.Text = Loc.T("Full report copied. Email draft opened to ") + ReportEmail.Recipient + Loc.T(". Paste the report, review it and press Send in your email app."); } catch (Exception ex) { status.Text = Loc.T("Could not open an email draft. ") + ex.Message + Loc.T(" Use Copy reviewed report and paste into your email to ") + ReportEmail.Recipient + Loc.T("."); } status.Focus(); }; buttons.Controls.Add(email);
            var close = new Button { Text = "&Close", AutoSize = true, DialogResult = DialogResult.Cancel, AccessibleName = "Close test report" }; close.Click += delegate { Close(); }; buttons.Controls.Add(close); CancelButton = close;
            Shown += delegate { report.Focus(); report.Select(0, 0); };
        }
    }
    public partial class ReaderForm
    {
        private FeatureTestReportForm featureTestReport;
        private string featureTestReportText;
        private void ShowFeatureTestReport()
        {
            if (featureTestReport != null && !featureTestReport.IsDisposed) { featureTestReport.Activate(); return; }
            var opened = new FeatureTestReportForm(featureTestReportText); featureTestReport = opened;
            opened.FormClosed += delegate { featureTestReportText = opened.ReportText; if (Object.ReferenceEquals(featureTestReport, opened)) featureTestReport = null; };
            opened.Show(this);
        }
    }
}
