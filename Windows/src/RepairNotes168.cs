using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    internal static class RepairNotes168
    {
        private const long MaximumNoticeBytes = 5 * 1024 * 1024;
        private static readonly Regex NoticeStart = new Regex(
            @"(?im)^(?:AI-ASSISTED READING|PROVISIONAL READING|LOCAL RECOGNITION REVIEW REQUIRED)\b",
            RegexOptions.Compiled);

        internal static string EmbeddedNotice(string text)
        {
            if (String.IsNullOrWhiteSpace(text)) return String.Empty;
            Match start = NoticeStart.Match(text);
            return start.Success ? text.Substring(start.Index).Trim() : String.Empty;
        }

        internal static string Find(string currentPath, string linkedOriginalPath,
            string savedTextNotes, string scoreImportNotice, out string problem)
        {
            problem = String.Empty;
            string notice = ReadSidecar(currentPath, ref problem);
            if (!String.IsNullOrWhiteSpace(notice)) return notice;
            if (!String.Equals(currentPath, linkedOriginalPath, StringComparison.OrdinalIgnoreCase))
            {
                notice = ReadSidecar(linkedOriginalPath, ref problem);
                if (!String.IsNullOrWhiteSpace(notice)) return notice;
            }
            if (!String.IsNullOrWhiteSpace(savedTextNotes)) return savedTextNotes.Trim();
            return EmbeddedNotice(scoreImportNotice);
        }

        private static string ReadSidecar(string scorePath, ref string problem)
        {
            if (String.IsNullOrWhiteSpace(scorePath)) return String.Empty;
            try
            {
                if (!Path.IsPathRooted(scorePath)) return String.Empty;
                string path = RepairedMusic.NoticePath(scorePath);
                if (!File.Exists(path)) return String.Empty;
                if (new FileInfo(path).Length > MaximumNoticeBytes)
                {
                    problem = "Repair notes are too large to display. File: " + path;
                    return String.Empty;
                }
                return File.ReadAllText(path).Trim();
            }
            catch (IOException ex) { problem = "Repair notes could not be read: " + ex.Message; }
            catch (UnauthorizedAccessException ex) { problem = "Repair notes could not be read: " + ex.Message; }
            catch (ArgumentException ex) { problem = "Repair notes could not be read: " + ex.Message; }
            return String.Empty;
        }
    }

    internal sealed class RepairNotesReviewDialog : EscapeDialog
    {
        internal readonly TextBox Notes;
        internal readonly Button CloseAction;

        internal RepairNotesReviewDialog(string notes)
        {
            Text = "Review repair notes";
            AccessibleName = Text;
            Width = 780;
            Height = 520;
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new System.Drawing.Size(520, 340);
            Notes = new TextBox {
                Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill, AccessibleName = "Repair notes",
                AccessibleDescription = "Read these notes. Escape or Close returns to the score. File, PDF and score repair, Review repair notes opens them again.",
                Text = notes ?? String.Empty, TabIndex = 0
            };
            CloseAction = new Button {
                Text = "&Close", AutoSize = true, Dock = DockStyle.Bottom,
                DialogResult = DialogResult.Cancel, TabIndex = 1
            };
            Controls.Add(Notes);
            Controls.Add(CloseAction);
            CancelButton = CloseAction;
            Shown += delegate { Notes.SelectionStart = 0; Notes.SelectionLength = 0; Notes.Focus(); };
        }
    }

    public sealed partial class ReaderForm
    {
        private string CurrentRepairNotes(out string problem)
        {
            return RepairNotes168.Find(currentPath,
                reopeningSavedReading ? savedOriginalScorePath : null,
                textRepairNotes, beatChart == null ? null : beatChart.ImportNotice,
                out problem);
        }

        private void ShowRepairNotesDialog()
        {
            string problem;
            string notes = CurrentRepairNotes(out problem);
            if (String.IsNullOrWhiteSpace(notes))
            {
                AnnounceReaderStatus(String.IsNullOrWhiteSpace(problem)
                    ? Loc.T("No repair notes are available for the current reading.")
                    : problem);
                return;
            }
            using (var dialog = new RepairNotesReviewDialog(notes)) dialog.ShowDialog(this);
        }

        private void ShowRepairNotesIfNeededOnOpen(string openedPath)
        {
            if (!Visible || IsDisposed || String.IsNullOrWhiteSpace(openedPath)) return;
            string problem;
            string notes = CurrentRepairNotes(out problem);
            if (String.IsNullOrWhiteSpace(notes)) return;
            int generation = openGeneration;
            try
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    if (IsDisposed || openGeneration != generation ||
                        !String.Equals(currentPath, openedPath, StringComparison.OrdinalIgnoreCase)) return;
                    using (var dialog = new RepairNotesReviewDialog(notes)) dialog.ShowDialog(this);
                });
            }
            catch (InvalidOperationException) { }
        }
    }
}
