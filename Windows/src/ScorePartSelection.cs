using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed partial class ReaderForm
    {
        // Focused UI probes can choose a part without displaying a modal dialog.
        private Func<string, string[], int?> openingPartChoiceOverride;
        private ComboBox musicalPartSelector;
        private Button playPartsButton;
        private Button choosePlaybackPartsButton;
        private string musicalPartSource;
        private bool musicalPartDropDownOpen;

        private void SetUpMusicalPartSelector(TableLayoutPanel layout)
        {
            var row = NewRow();
            row.Controls.Add(NewInlineLabel("Musical part:"));
            musicalPartSelector = new ComboBox {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 250,
                AccessibleName = "Musical part",
                AccessibleDescription = "Choose a part with Up or Down Arrow, then press Enter to read it."
            };
            musicalPartSelector.DropDown += delegate { musicalPartDropDownOpen = true; };
            musicalPartSelector.DropDownClosed += delegate { musicalPartDropDownOpen = false; };
            musicalPartSelector.SelectionChangeCommitted += delegate
            {
                if (musicalPartDropDownOpen) QueueSelectedMusicalPart();
            };
            musicalPartSelector.Leave += delegate { RestoreActiveMusicalPart(); };
            row.Controls.Add(musicalPartSelector);
            playPartsButton = new Button {
                Text = "Play parts together",
                AutoSize = true,
                AccessibleDescription = "Play the checked parts from the current position. All parts are checked the first time."
            };
            playPartsButton.Click += delegate { PlayPartsTogether(); };
            row.Controls.Add(playPartsButton);
            choosePlaybackPartsButton = new Button { Text = "Choose playback parts", AutoSize = true };
            choosePlaybackPartsButton.Click += delegate { ChoosePlaybackParts(); };
            row.Controls.Add(choosePlaybackPartsButton);
            row.Visible = false;
            layout.Controls.Add(row, 0, 4);
        }

        private void RefreshMusicalPartSelector()
        {
            musicalPartSource = null;
            if (beatChart != null && beatChart.AvailablePartNames.Count > 1)
            {
                string original = IsPlayableScorePath(currentPath) ? currentPath :
                    File.Exists(savedOriginalScorePath) && IsPlayableScorePath(savedOriginalScorePath) ? savedOriginalScorePath : null;
                musicalPartSource = original ?? OriginalStructuredScoreForParts(currentPath, savedSourceExtension) ??
                    OriginalScoreForParts(currentPath, savedSourceExtension);
            }
            bool available = File.Exists(musicalPartSource);
            musicalPartSelector.Items.Clear();
            if (available)
            {
                musicalPartSelector.Items.AddRange(beatChart.AvailablePartNames.ToArray());
                RestoreActiveMusicalPart();
            }
            musicalPartSelector.Enabled = available;
            bool canMix = available && PlaybackPartsSource() != null;
            playPartsButton.Visible = canMix && !beatChart.IsMidiImport;
            choosePlaybackPartsButton.Visible = canMix;
            musicalPartSelector.Parent.Visible = available;
            readerLayout.RowStyles[4].Height = available ? 38 : 0;
        }

        private void RestoreActiveMusicalPart()
        {
            int part = beatChart == null ? -1 : beatChart.SelectedPartIndex;
            musicalPartSelector.SelectedIndex = part >= 0 && part < musicalPartSelector.Items.Count ? part : -1;
        }

        private void QueueSelectedMusicalPart()
        {
            int part = musicalPartSelector.SelectedIndex;
            var currentChart = beatChart;
            if (loadingFile || currentChart == null || part < 0 || part == currentChart.SelectedPartIndex) return;
            BeginInvoke((MethodInvoker)delegate
            {
                if (beatChart != currentChart || loadingFile) return;
                string source = musicalPartSource;
                RestoreActiveMusicalPart();
                if (!File.Exists(source))
                {
                    RefreshMusicalPartSelector();
                    AnnounceReaderStatus(Loc.T("The original score could not be found. Press Ctrl+T to locate it."));
                    FocusScore();
                    return;
                }
                SavePracticePosition();
                if (IsGuitarProPath(source)) ImportChosenGuitarPart(source, part + 1);
                else ImportChosenStructuredPart(source, part);
            });
        }

        private bool TryUseMusicalPartSelector(Keys keyData)
        {
            bool choosingParts = choosePlaybackPartsButton.Focused;
            if (playPartsButton.Focused || choosingParts)
            {
                if (keyData == Keys.Enter)
                {
                    (choosingParts ? choosePlaybackPartsButton : playPartsButton).PerformClick();
                    return true;
                }
                if (keyData == (Keys.Shift | Keys.Tab))
                {
                    (choosingParts && playPartsButton.CanSelect ? (Control)playPartsButton : musicalPartSelector).Focus();
                    return true;
                }
                if (keyData == Keys.Tab)
                {
                    if (!choosingParts) choosePlaybackPartsButton.Focus();
                    else FocusScore();
                    return true;
                }
                return false;
            }
            if (!musicalPartSelector.Focused) return false;
            if (keyData == Keys.Enter)
            {
                QueueSelectedMusicalPart();
                musicalPartSelector.DroppedDown = false;
                return true;
            }
            if (keyData == Keys.Escape && !musicalPartSelector.DroppedDown)
            {
                RestoreActiveMusicalPart();
                FocusScore();
                return true;
            }
            if (keyData == (Keys.Shift | Keys.Tab))
            {
                FocusFullBeatDescription();
                return true;
            }
            if (keyData == Keys.Tab)
            {
                if (playPartsButton.CanSelect) playPartsButton.Focus();
                else if (choosePlaybackPartsButton.CanSelect) choosePlaybackPartsButton.Focus();
                else FocusScore();
                return true;
            }
            return false;
        }

        private bool OfferPartChoiceAfterOpening(string path, BeatChart chart)
        {
            if (!Visible || chart == null || chart.IsMidiImport || !IsPlayableScorePath(path) ||
                chart.AvailablePartNames == null || chart.AvailablePartNames.Count <= 1)
                return false;

            string[] names = chart.AvailablePartNames.ToArray();
            int? selected;
            if (openingPartChoiceOverride != null)
                selected = openingPartChoiceOverride(chart.Title, names);
            else
            {
                using (var picker = new ScorePartChoiceForm(chart.Title, names,
                    chart.SelectedPartName, chart.SelectedPartIndex, true))
                    selected = picker.ShowDialog(this) == DialogResult.OK
                        ? (int?)picker.SelectedPartIndex : null;
            }
            if (!selected.HasValue)
            {
                Loc.SetText(statusBox,"Opening cancelled. Choose a part when you reopen the score.");
                eventList.Focus();
                return true;
            }
            if (selected.Value < 0 || selected.Value >= names.Length)
                throw new InvalidOperationException(Loc.T("The chosen musical part is outside this score."));
            if (selected.Value == chart.SelectedPartIndex) return false;
            if (IsGuitarProPath(path)) ImportChosenGuitarPart(path, selected.Value + 1);
            else ImportChosenStructuredPart(path, selected.Value);
            return true;
        }

        private static bool IsStructuredScorePartPath(string path, string savedExtension)
        {
            return IsMusicXmlPath(path) || IsMuseScorePath(path) ||
                   IsMusicXmlPath("score" + savedExtension) ||
                   IsMuseScorePath("score" + savedExtension);
        }

        private static bool IsPlayableScorePath(string path)
        {
            return !String.IsNullOrEmpty(path) && (IsMusicXmlPath(path) || IsMuseScorePath(path) ||
                IsGuitarProPath(path) || IsMidiPath(path));
        }

        private static bool IsMidiPath(string path)
        {
            string extension = Path.GetExtension(path ?? String.Empty);
            return String.Equals(extension, ".mid", StringComparison.OrdinalIgnoreCase) ||
                String.Equals(extension, ".midi", StringComparison.OrdinalIgnoreCase);
        }

        private void ChooseMidiPart()
        {
            if (loadingFile) return;
            if (beatChart.AvailablePartNames.Count < 2 || !File.Exists(musicalPartSource))
            {
                AnnounceReaderStatus(Loc.T("Open the original MIDI file to see all its channel choices."));
                return;
            }
            using (var picker = new ScorePartChoiceForm(beatChart.Title, beatChart.AvailablePartNames.ToArray(),
                beatChart.SelectedPartName, beatChart.SelectedPartIndex))
            {
                if (picker.ShowDialog(this) != DialogResult.OK || picker.SelectedPartIndex == beatChart.SelectedPartIndex) return;
                SavePracticePosition();
                ImportChosenStructuredPart(musicalPartSource, picker.SelectedPartIndex);
            }
        }

        private static bool IsMusicXmlPath(string path)
        {
            string ext = Path.GetExtension(path ?? String.Empty).ToLowerInvariant();
            return ext == ".musicxml" || ext == ".xml" || ext == ".mxl";
        }

        private static bool IsMuseScorePath(string path)
        {
            string ext = Path.GetExtension(path ?? String.Empty).ToLowerInvariant();
            return ext == ".mscx" || ext == ".mscz";
        }

        private static string OriginalStructuredScoreForParts(string path, string sourceExtension)
        {
            if (IsMusicXmlPath(path) || IsMuseScorePath(path) || IsMidiPath(path)) return path;
            if (String.IsNullOrEmpty(path) ||
                (!IsMusicXmlPath("score" + sourceExtension) &&
                 !IsMuseScorePath("score" + sourceExtension) &&
                 !IsMidiPath("score" + sourceExtension))) return null;
            string stem = Regex.Replace(Path.GetFileNameWithoutExtension(path),
                @"-accessible-reading(?:-\d+)?$", String.Empty,
                RegexOptions.IgnoreCase);
            string original = Path.Combine(Path.GetDirectoryName(path), stem + sourceExtension);
            return File.Exists(original) ? original : null;
        }

        private void ChooseStructuredPart()
        {
            if (loadingFile)
            {
                Loc.SetText(statusBox,"Please wait for the current score to finish loading before choosing a musical part.");
                return;
            }
            string readerPath = currentPath;
            string path = !String.IsNullOrEmpty(savedOriginalScorePath) && File.Exists(savedOriginalScorePath) && (IsMusicXmlPath(savedOriginalScorePath) || IsMuseScorePath(savedOriginalScorePath)) ? savedOriginalScorePath : OriginalStructuredScoreForParts(currentPath, savedSourceExtension);
            if (path == null)
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Title = Loc.T("Choose the original MusicXML or MuseScore file; a saved reading contains one selected part");
                    dialog.Filter = "MusicXML or MuseScore scores|*.musicxml;*.xml;*.mxl;*.mscx;*.mscz";
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    path = dialog.FileName;
                }
            }
            int generation = ++openGeneration;
            loadingFile = true;
            statusBox.Text = Loc.T("Finding musical parts in ") + beatChart.Title + Loc.T(". Please wait.");
            statusBox.Focus();
            Task<Tuple<string[], string>> inspection = Task.Factory.StartNew(delegate
            {
                string[] names;
                string error;
                bool ok = IsMuseScorePath(path)
                    ? MuseScoreLoader.TryInspect(path, out names, out error)
                    : MusicXmlLoader.TryInspect(path, out names, out error);
                return Tuple.Create(ok ? names : null, error);
            });
            inspection.ContinueWith(delegate(Task<Tuple<string[], string>> completed)
            {
                if (IsDisposed) return;
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        if (generation != openGeneration || currentPath != readerPath) return;
                        loadingFile = false;
                        string[] names = completed.IsFaulted ? null : completed.Result.Item1;
                        string error = completed.IsFaulted
                            ? completed.Exception.GetBaseException().Message
                            : completed.Result.Item2;
                        if (names == null || names.Length == 0)
                        {
                            statusBox.Text = Loc.T("Could not list the score's readable parts. ") + error;
                            MessageBox.Show(this, statusBox.Text, Loc.T("Choose musical part"),
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        int choice;
                        using (var picker = new ScorePartChoiceForm(beatChart.Title, names,
                            beatChart.SelectedPartName, beatChart.SelectedPartIndex))
                        {
                            if (picker.ShowDialog(this) != DialogResult.OK)
                            {
                                Loc.SetText(statusBox,Loc.T("Musical part was not changed."));
                                eventList.Focus();
                                return;
                            }
                            choice = picker.SelectedPartIndex;
                        }
                        if (choice == beatChart.SelectedPartIndex)
                        {
                            statusBox.Text = Loc.T("Current musical part kept: ") + beatChart.SelectedPartName + Loc.T(".");
                            eventList.Focus();
                            return;
                        }
                        ImportChosenStructuredPart(path, choice);
                    });
                }
                catch (InvalidOperationException) { }
            });
        }

        private void ImportChosenStructuredPart(string path, int partIndex)
        {
            string readerPath = currentPath;
            int generation = ++openGeneration;
            loadingFile = true;
            Loc.SetText(statusBox,Loc.T("Reading the chosen musical part. Please wait."));
            statusBox.Focus();
            Task<OpenResult> task = Task.Factory.StartNew(delegate
            {
                BeatChart chart;
                string error;
                bool ok;
                if (IsMidiPath(path)) ok = MidiScoreLoader.TryImport(path, partIndex, out chart, out error);
                else if (IsMuseScorePath(path)) ok = MuseScoreLoader.TryImport(path, partIndex, out chart, out error);
                else ok = MusicXmlLoader.TryImport(path, partIndex, out chart, out error);
                return new OpenResult { Chart = ok ? chart : null, Error = error };
            });
            task.ContinueWith(delegate(Task<OpenResult> completed)
            {
                if (IsDisposed) return;
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        if (generation != openGeneration || currentPath != readerPath) return;
                        loadingFile = false;
                        OpenResult result = completed.IsFaulted
                            ? new OpenResult { Error = completed.Exception.GetBaseException().Message }
                            : completed.Result;
                        if (result.Chart == null)
                        {
                            statusBox.Text = Loc.T("Could not read that musical part. ") + result.Error;
                            MessageBox.Show(this, statusBox.Text, Loc.T("Choose musical part"),
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        ApplySavedCorrections(path, result.Chart);
                        ApplyStoredChordOverlay(path, result.Chart);
                        reopeningSavedReading = false;
                        savedSourceExtension = null;
                        savedOriginalScorePath = path;
                        DisplayBeatChart(result.Chart, path, false);
                        SaveDescriptionAutomatically();
                    });
                }
                catch (InvalidOperationException) { }
            });
        }
    }
}
