using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    internal static class MidiSaveDialog
    {
        internal static string Choose(IWin32Window owner, string title, string stem)
        {
            using (var dialog = new SaveFileDialog
            {
                Title = title,
                FileName = stem + ".mid",
                Filter = "MIDI file (*.mid;*.midi)|*.mid;*.midi",
                DefaultExt = "mid",
                AddExtension = true,
                OverwritePrompt = true,
                RestoreDirectory = true
            })
                return dialog.ShowDialog(owner) == DialogResult.OK ? dialog.FileName : null;
        }
    }

    public sealed partial class ReaderForm
    {
        private bool exportingReadingMidi;

        private async void ExportReadingMidi()
        {
            if (exportingReadingMidi) return;
            if (loadingFile || !HasReading())
            {
                statusBox.Text = Loc.T("Open a reading and choose the musical part to export.");
                statusBox.Focus();
                return;
            }

            var chart = beatChart;
            string source = PlaybackPartsSource();
            string title = chart == null || String.IsNullOrWhiteSpace(chart.Title) ? SafeReadingStem() : chart.Title;
            int readingIndex = source == null ? 0 : chart.SelectedPartIndex;
            int offset = source == null ? 0 : FirstPlaybackPartIndex;
            string[] names = source == null
                ? new[] { chart != null && !String.IsNullOrWhiteSpace(chart.SelectedPartName) ? chart.SelectedPartName : title }
                : chart.AvailablePartNames.Skip(offset).ToArray();
            int[] initial = source == null ? new[] { 0 } : InitialPlaybackParts(source).Select(index => index - offset).ToArray();
            int[] selected;
            int speed;
            using (var choices = new PlaybackPartsDialog(names, readingIndex - offset, initial, true, playbackSpeed))
            {
                if (choices.ShowDialog(this) != DialogResult.OK) return;
                selected = choices.CheckedParts.Select(index => index + offset).ToArray();
                speed = choices.ExportSpeed;
            }
            bool selectedOtherParts = source != null &&
                (selected.Length != 1 || selected[0] != readingIndex);
            string stem = SafeReadingStem() + (speed == 100 ? "" : " - " + speed + " percent");
            string destination = MidiSaveDialog.Choose(this, "Export MIDI", stem);
            if (destination == null) return;
            var tab = document;
            var tuning = (int[])PlaybackTuning().Clone();
            int playbackCapo = PlaybackCapo();
            int bpm = practiceBpm;
            bool strum = practiceStrum;
            exportingReadingMidi = true;
            statusBox.Text = Loc.T("Exporting MIDI.");
            statusBox.Focus();
            try
            {
                string timing = await Task.Run(() =>
                {
                    var tempos = chart == null ? null : chart.PlaybackTempos;
                    BeatChart exportChart = chart;
                    bool written = NativeMidiExport.HasWrittenTiming(chart);
                    string note = "";
                    byte[] data = null;
                    if (source != null && (written || selectedOtherParts))
                    {
                        try
                        {
                            var parts = LoadPlaybackParts(source, chart.AvailablePartNames.Count, CancellationToken.None);
                            if (chart.SelectedPartIndex >= 0 && chart.SelectedPartIndex < parts.Length &&
                                parts[chart.SelectedPartIndex].HasUnmappedPercussion)
                                exportChart = parts[chart.SelectedPartIndex];
                            tempos = ScorePartMix.WrittenTempos(parts, true);
                            if (selectedOtherParts)
                            {
                                if (selected.Contains(chart.SelectedPartIndex)) parts[chart.SelectedPartIndex] = exportChart;
                                data = NativeMidiExport.SelectedParts(title, parts, selected, tempos, bpm, speed);
                                written = true;
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            if (selectedOtherParts) throw;
                            note = " Used the selected part's tempo information.";
                        }
                    }
                    if (data == null) data = NativeMidiExport.Reading(title, exportChart, tab, tuning, bpm, strum, tempos, speed, playbackCapo);
                    NativeMidiExport.Save(destination, data);
                    if (!written) return Loc.T(" Timing follows the practice settings.");
                    return note + (!tempos.Any(t => t.Quarter <= 0 && t.Bpm > 0)
                        ? Loc.T(" No starting tempo was written. The export uses the practice tempo scaled by the export speed.") : "");
                });
                if (!IsDisposed) AnnounceReaderStatus(Loc.T("MIDI saved to ") + destination + Loc.T(" at ") + speed + Loc.T(" percent speed.") + timing);
            }
            catch (Exception error)
            {
                if (RecoveryHandoff.IsFatal(error)) throw;
                if (!IsDisposed) AnnounceReaderStatus(Loc.T("Could not export MIDI. ") + error.Message);
            }
            finally { exportingReadingMidi = false; }
        }
    }

    public sealed partial class ScoreComposerForm
    {
        private bool exportingCompositionMidi;

        private async void ExportCompositionMidi()
        {
            if (exportingCompositionMidi || !ConfirmAppliedExport("Export MIDI")) return;
            string destination = MidiSaveDialog.Choose(this, "Export all applied parts as MIDI", SafeName(score.Settings.Title));
            if (destination == null) return;
            await ExportCompositionMidiToAsync(destination);
        }

        private async void ExportCompositionMidiTo(string destination)
        {
            if (exportingCompositionMidi || !ConfirmAppliedExport("Save as MIDI")) return;
            await ExportCompositionMidiToAsync(destination);
        }

        private async System.Threading.Tasks.Task ExportCompositionMidiToAsync(string destination)
        {
            exportingCompositionMidi = true;
            status.Text = Loc.T("Exporting all applied parts as MIDI.");
            status.Focus();
            try
            {
                var snapshot = ComposerJson.Clone(score);
                await Task.Run(() => NativeMidiExport.Save(destination, NativeMidiExport.Composition(snapshot)));
                if (!IsDisposed) status.Text = Loc.T("MIDI saved to ") + destination + Loc.T(". Exported all applied parts.");
            }
            catch (Exception error)
            {
                if (RecoveryHandoff.IsFatal(error)) throw;
                if (!IsDisposed) status.Text = Loc.T("Could not export MIDI. ") + error.Message;
            }
            finally { exportingCompositionMidi = false; }
        }
    }
}
