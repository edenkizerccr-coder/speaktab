using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    // Shows accessible progress while the local audio chord analysis runs.
    internal sealed class AudioChordAnalysisForm : EscapeDialog
    {
        private readonly string path;
        private readonly Label label;
        private readonly ProgressBar progress;
        private readonly Button cancel;
        private readonly CancellationTokenSource cancellation = new CancellationTokenSource();

        public AudioChordAnalysisResult Result { get; private set; }
        public Exception Error { get; private set; }

        public AudioChordAnalysisForm(string path)
        {
            this.path = path;
            Text = AppLocale.Text("audio.analysis.title", "Analyze audio for chords");
            AccessibleName = Text;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;
            ClientSize = new Size(520, 170);
            Font = new Font("Segoe UI", 10F);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 3 };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            label = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(480, 0),
                Text = String.Format(AppLocale.Text("audio.analysis.progress", "Analyzing audio... {0}%"), 0),
                AccessibleName = AppLocale.Text("audio.analysis.label", "Audio chord analysis progress")
            };
            layout.Controls.Add(label, 0, 0);
            progress = new ProgressBar
            {
                Dock = DockStyle.Top,
                Height = 24,
                Minimum = 0,
                Maximum = 100,
                Style = ProgressBarStyle.Continuous,
                AccessibleName = AppLocale.Text("audio.analysis.label", "Audio chord analysis progress")
            };
            layout.Controls.Add(progress, 0, 1);
            cancel = new Button
            {
                Text = AppLocale.Text("common.cancel", "Cancel"),
                AutoSize = true,
                DialogResult = DialogResult.Cancel,
                Anchor = AnchorStyles.Right
            };
            cancel.Click += delegate { cancellation.Cancel(); DialogResult = DialogResult.Cancel; Close(); };
            var row = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = true };
            row.Controls.Add(cancel);
            layout.Controls.Add(row, 0, 2);
            Controls.Add(layout);
            CancelButton = cancel;
            FormClosing += delegate { cancellation.Cancel(); };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Task.Run(delegate
            {
                try
                {
                    Result = AudioChordAnalyzer.Analyze(path, delegate(int percent) { Report(percent); }, cancellation.Token);
                }
                catch (OperationCanceledException) { }
                catch (Exception error) { Error = error; }
            }).ContinueWith(delegate
            {
                if (IsDisposed) return;
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        if (IsDisposed) return;
                        if (Result != null || Error != null)
                        {
                            DialogResult = DialogResult.OK;
                            Close();
                        }
                    });
                }
                catch (InvalidOperationException) { }
            });
        }

        private void Report(int percent)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    if (IsDisposed) return;
                    int value = Math.Max(0, Math.Min(100, percent));
                    progress.Value = value;
                    label.Text = String.Format(AppLocale.Text("audio.analysis.progress", "Analyzing audio... {0}%"), value);
                });
            }
            catch (InvalidOperationException) { }
        }
    }
}
