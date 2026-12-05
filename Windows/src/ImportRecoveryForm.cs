using System;
using System.Drawing;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed class ImportRecoveryForm : EscapeDialog
    {
        public string ChosenAction { get; private set; }

        public ImportRecoveryForm(string problem) : this(problem, false) { }

        public ImportRecoveryForm(string problem, bool offerSheetMusic)
        {
            Text = "This file needs help";
            AccessibleName = Text;
            Size = new Size(740, 340);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10);

            var panel = new TableLayoutPanel {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(12)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(panel);
            panel.Controls.Add(new TextBox {
                Multiline = true, ReadOnly = true, Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Vertical,
                AccessibleName = "What could not be read and available choices",
                Text = problem + "\r\n\r\n" +
                    (offerSheetMusic
                        ? Loc.T("Local sheet reading stays on this computer and may miss or misread notes. ")
                        : String.Empty) +
                    "PDF workflow: review the pages before conversion. Choose one complete presentation of the piece; keep duplicate notation/tab editions, alternate examples and instruction pages out of the main sequence. Prefer a matching structured score, or convert the selected pages with PlayScore or another notation recognizer. Keep the original PDF with the XML. Check notes, rhythm, repeats and completeness; opening or playing does not prove accuracy. Use optional AI repair against the PDF for specific errors.\r\n\r\n" +
                    (problem.IndexOf("optional AI", StringComparison.OrdinalIgnoreCase) >= 0
                        ? String.Empty
                        : Loc.T("Optional AI repair may help. It sends a separate copy to the provider you choose; ") +
                          Loc.T("the original is preserved. If something sounds or seems wrong, try available AI help or work with a musician or someone who can help correct it."))
            });
            var row = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            panel.Controls.Add(row);
            if (offerSheetMusic)
            {
                var sheet = new Button { Text = "&Read printed sheet locally", AutoSize = true };
                sheet.Click += delegate {
                    ChosenAction = "sheet";
                    DialogResult = DialogResult.OK;
                    Close();
                };
                row.Controls.Add(sheet);
                AcceptButton = sheet;
            }
            var repair = new Button { Text = "Repair with &AI (optional)", AutoSize = true };
            repair.Click += delegate {
                ChosenAction = "repair";
                DialogResult = DialogResult.OK;
                Close();
            };
            row.Controls.Add(repair);
            if (!offerSheetMusic) AcceptButton = repair;
            var search = new Button { Text = "&Find another version", AutoSize = true };
            search.Click += delegate {
                ChosenAction = "search";
                DialogResult = DialogResult.OK;
                Close();
            };
            row.Controls.Add(search);
            var close = new Button { Text = "Cancel", AutoSize = true,
                                     DialogResult = DialogResult.Cancel };
            row.Controls.Add(close);
            CancelButton = close;
        }
    }
}
