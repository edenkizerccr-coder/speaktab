using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MeltySynth;

namespace AccessibleGuitarTabReader
{
    public sealed partial class ReaderForm
    {
        private bool previewNavigation;
        private bool originalAcousticGuitar;
        private CancellationTokenSource navigationPreview;
        private const string BuiltInSoundFontPreference = "built-in";
        private const string AirfontFileName = "Airfont_380_final.sf2";
        private string readerSoundFontPreference = String.Empty;
        private string readerSoundFontPath = String.Empty;
        private SoundFont readerSoundFont;
        private string loadingBankPath;
        private Task<SoundFont> loadingBank;
        private int soundFontChoice;

        private void ApplyReaderSoundFontPreference(string preference)
        {
            readerSoundFontPreference = preference ?? String.Empty;
            readerSoundFontPath = String.Empty;
            if (readerSoundFontPreference == BuiltInSoundFontPreference) return;
            if (File.Exists(readerSoundFontPreference))
            {
                readerSoundFontPath = readerSoundFontPreference;
                return;
            }
            string packagedBank = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                "MusicRecognition", "SoundFonts", AirfontFileName);
            if (File.Exists(packagedBank))
            {
                readerSoundFontPath = packagedBank;
                return;
            }
            string recallBank = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                @"Recall Score\_internal\soundfonts", AirfontFileName);
            if (File.Exists(recallBank)) readerSoundFontPath = recallBank;
        }

        private async Task<SoundFont> SelectedSoundFont()
        {
            if (readerSoundFont != null || readerSoundFontPath.Length == 0) return readerSoundFont;
            string path = readerSoundFontPath;
            if (loadingBankPath != path || loadingBank == null)
            {
                loadingBankPath = path;
                loadingBank = Task.Run(() => MultiInstrumentPlayback.OpenSoundFont(path));
            }
            var request = loadingBank;
            try
            {
                var bank = await request;
                if (readerSoundFontPath != path) return readerSoundFont;
                readerSoundFont = bank;
                return bank;
            }
            finally
            {
                if (ReferenceEquals(loadingBank, request)) loadingBank = null;
            }
        }

        private async void ChooseReaderSoundFont()
        {
            string selected;
            using (var dialog = new OpenFileDialog {
                Title = Loc.T("Choose a General MIDI SoundFont"), Filter = "SoundFont 2 (*.sf2)|*.sf2",
                RestoreDirectory = true, CheckFileExists = true
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                selected = dialog.FileName;
            }
            await SelectReaderSoundFont(selected);
        }

        private async Task SelectReaderSoundFont(string selected)
        {
            int choice = ++soundFontChoice;
            StopPlayback();
            AnnounceReaderStatus(Loc.T("Loading ") + Path.GetFileName(selected) + ".");
            try
            {
                var bank = await Task.Run(() => MultiInstrumentPlayback.OpenSoundFont(selected));
                if (IsDisposed || choice != soundFontChoice) return;
                readerSoundFont = bank;
                ApplyReaderSoundFontPreference(selected);
                SavePracticePreferences();
                AnnounceReaderStatus(String.Format(Loc.T("Reader SoundFont selected. {0}."), Path.GetFileName(selected)));
            }
            catch (Exception ex)
            {
                if (ex is OutOfMemoryException) throw;
                if (!IsDisposed) AnnounceReaderStatus(String.Format(Loc.T("Could not load SoundFont. {0}"), ex.Message));
            }
        }

        private void SetDefaultReaderSoundFont(bool builtIn)
        {
            soundFontChoice++;
            StopPlayback();
            readerSoundFont = null;
            ApplyReaderSoundFontPreference(builtIn ? BuiltInSoundFontPreference : String.Empty);
            SavePracticePreferences();
            AnnounceReaderStatus(readerSoundFontPath.Length == 0
                ? Loc.T("Using the built-in Reader instrument sounds.")
                : String.Format(Loc.T("Using {0} for Reader playback."), Path.GetFileName(readerSoundFontPath)));
        }

        private void SetAcousticGuitarSound(bool original)
        {
            StopPlayback();
            originalAcousticGuitar = original;
            SavePracticePreferences();
            AnnounceReaderStatus(original ? Loc.T("Original acoustic guitar selected.") : Loc.T("SoundFont acoustic guitar selected."));
        }

        private void AddNavigationSoundOptions(ToolStripMenuItem playback)
        {
            var preview = new ToolStripMenuItem("Play notes as you move (&2)") { CheckOnClick = true };
            preview.Click += delegate {
                previewNavigation = preview.Checked;
                if (!previewNavigation) CancelNavigationPreview(true);
                SavePracticePreferences();
                AnnounceReaderStatus(Loc.T("Play notes as you move ") + (previewNavigation ? Loc.T("on.") : Loc.T("off.")));
            };
            playback.DropDownOpening += delegate { preview.Checked = previewNavigation; };
            playback.DropDownItems.Add(preview);
            playback.DropDownItems.Add(NewMenuItem("Choose SoundFont file... (&3)", Keys.None,
                delegate { ChooseReaderSoundFont(); }));
            var builtIn = NewMenuItem("Use built-in sounds (&4)", Keys.None,
                delegate { SetDefaultReaderSoundFont(true); });
            var automatic = NewMenuItem("Use automatic SoundFont (&6)", Keys.None,
                delegate { SetDefaultReaderSoundFont(false); });
            playback.DropDownOpening += delegate {
                builtIn.Checked = readerSoundFontPreference == BuiltInSoundFontPreference;
                automatic.Checked = readerSoundFontPreference.Length == 0;
            };
            playback.DropDownItems.Add(builtIn);
            var guitar = new ToolStripMenuItem("Acoustic guitar sound (&5)");
            var sampled = NewMenuItem("&SoundFont acoustic guitar", Keys.None, delegate { SetAcousticGuitarSound(false); });
            var original = NewMenuItem("&Original acoustic guitar", Keys.None, delegate { SetAcousticGuitarSound(true); });
            guitar.DropDownOpening += delegate {
                sampled.Checked = !originalAcousticGuitar;
                original.Checked = originalAcousticGuitar;
            };
            guitar.DropDownItems.Add(sampled);
            guitar.DropDownItems.Add(original);
            playback.DropDownItems.Add(guitar);
            playback.DropDownItems.Add(automatic);
        }

        private void CancelNavigationPreview(bool stopAudio)
        {
            if (navigationPreview != null)
            {
                navigationPreview.Cancel();
                navigationPreview = null;
            }
            if (stopAudio && playbackPending == null && playbackPlan == null) audio.Stop();
        }

        private async void PreviewMovedPosition(int previous)
        {
            if (!previewNavigation || loadingFile || advancingPlaybackSelection ||
                playbackPending != null || playbackPlan != null) return;
            int selected = SelectedGlobalIndex();
            if (selected < 0 || (previous >= 0 && TimeStart(previous) == TimeStart(selected))) return;
            selected = TimeStart(selected);
            CancelNavigationPreview(true);
            var job = new CancellationTokenSource();
            navigationPreview = job;
            var chart = beatChart;
            var tab = document;
            var tuning = PlaybackTuning();
            int playbackCapo = PlaybackCapo();
            double speed = playbackSpeed / 100.0;
            int bpm = practiceBpm;
            int end = TimeEnd(selected) + 1;
            bool originalGuitar = originalAcousticGuitar;
            bool automaticNylon = readerSoundFontPreference.Length == 0 ||
                readerSoundFontPreference == BuiltInSoundFontPreference;
            try
            {
                var bank = await SelectedSoundFont();
                job.Token.ThrowIfCancellationRequested();
                byte[] wave = await Task.Run(() => {
                    var plan = GuitarPlayback.Plan(chart, tab, tuning, selected, speed, bpm, false, end, true, .28, playbackCapo);
                    if (plan.Sounds.Count == 0) return null;
                    return RenderReaderPlayback(plan, chart, bank, false, job.Token,
                        originalGuitar: originalGuitar, automaticNylon: automaticNylon);
                }, job.Token);
                if (wave != null && !IsDisposed && ReferenceEquals(navigationPreview, job) &&
                    playbackPending == null && playbackPlan == null)
                    audio.PlayWave(wave);
            }
            catch (OperationCanceledException) {}
            catch (Exception ex)
            {
                if (ex is OutOfMemoryException) throw;
                if (!IsDisposed && ReferenceEquals(navigationPreview, job))
                    statusBox.Text = Loc.T("Note preview unavailable. ") + ex.Message;
            }
            finally
            {
                if (ReferenceEquals(navigationPreview, job)) navigationPreview = null;
                job.Dispose();
            }
        }

        internal static byte[] RenderReaderPlayback(GuitarPlaybackPlan plan, BeatChart chart,
            SoundFont bank, bool enhanced, CancellationToken token, bool stereo = true,
            bool originalGuitar = false, bool automaticNylon = false)
        {
            var instrument = chart ?? new BeatChart { SourceInstrumentName = "Acoustic guitar" };
            bool useNylon = MultiInstrumentPlayback.UseRecordedNylonSamples(chart, automaticNylon);
            bool useOriginal = MultiInstrumentPlayback.UseOriginalGuitarSamples(chart, originalGuitar, bank != null);
            byte[] wave = useNylon ? NylonGuitarPlayback.Render(plan, token) :
                useOriginal ? GuitarPlayback.Render(plan, token) :
                MultiInstrumentPlayback.Render(plan, instrument, token, bank, stereo && !enhanced, true);
            if (!enhanced) return wave;
            byte[] improved;
            EnhancedGuitarRenderer.TryEnhance(wave, plan.Sounds.Select(sound => sound.Start), token, out improved);
            return improved;
        }

        private async void ImportWebTab()
        {
            Uri address = null;
            using (var prompt = new ComposerFields("Import tab from web address", "Import tab"))
            {
                var field = prompt.TextField("Public tab page or direct music file address", "");
                prompt.Accept = delegate {
                    address = SongDownloads.TabAddress(field.Text);
                    return address != null;
                };
                if (prompt.ShowDialog(this) != DialogResult.OK) return;
            }
            await ImportWebTabAsync(address);
        }

        private CancellationTokenSource webTabImport;

        private bool CancelWebTabImport()
        {
            if (webTabImport == null || webTabImport.IsCancellationRequested) return false;
            webTabImport.Cancel();
            return true;
        }

        private async Task ImportWebTabAsync(Uri address)
        {
            CancelPendingOpen();
            int request = ++openGeneration;
            var originalText = sourceBox.Text;
            using (var cancellation = new CancellationTokenSource())
            {
                webTabImport = cancellation;
                AnnounceReaderStatus(Loc.T("Opening the tab page. Press Escape to cancel."));
                try
                {
                    var page = await SongDownloads.InspectTabAddressAsync(address.AbsoluteUri, cancellation.Token);
                    if (IsDisposed || request != openGeneration) return;
                    if (sourceBox.Text != originalText)
                    {
                        AnnounceReaderStatus(Loc.T("Tab import canceled because the source text changed."));
                        return;
                    }
                    webTabImport = null;
                    OpenImportedWebTab(page);
                }
                catch (OperationCanceledException)
                {
                    if (!IsDisposed && request == openGeneration)
                        AnnounceReaderStatus(Loc.T("Tab import canceled."));
                }
                catch (Exception ex)
                {
                    if (ex is OutOfMemoryException) throw;
                    if (!IsDisposed && request == openGeneration)
                        AnnounceReaderStatus(String.Format(Loc.T("Could not import the link. {0}"), ex.Message));
                }
                finally
                {
                    if (ReferenceEquals(webTabImport, cancellation)) webTabImport = null;
                }
            }
        }

        private void OpenImportedWebTab(SongDownloadPage page)
        {
            string chart = page.ChartText;
            if (page.FileBytes != null)
            {
                if (page.Extension != ".txt")
                {
                    var url = new Uri(page.Url);
                    string title = Path.GetFileNameWithoutExtension(Uri.UnescapeDataString(url.AbsolutePath));
                    string file = SongDownloads.Save(page, title, SongDownloads.LibraryFolder, false);
                    OpenPath(file);
                    return;
                }
                chart = WebTabClipboard.NormalizeCopiedText(System.Text.Encoding.UTF8.GetString(page.FileBytes), null);
            }
            if (String.IsNullOrWhiteSpace(chart))
                throw new InvalidDataException("No readable tab or chords were found. Try another version or paste the copied music.");
            if (!StartNewTab()) return;
            sourceBox.Text = NormalizeNewlines(chart);
            sourceBox.Modified = false;
            ReadTextAndSave();
            if (HasReading())
                AnnounceReaderStatus(Loc.T("Opened ") + (beatChart != null ? ChineseNarrationText.LocalizeTitle(beatChart.Title) : document.Title) +
                    Loc.T(". Use Left and Right Arrow to read the music."));
        }
    }
}
