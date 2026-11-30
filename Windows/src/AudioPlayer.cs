using System;
using System.IO;
using System.Media;

namespace AccessibleGuitarTabReader
{
    /// <summary>
    /// Plays built-in instrument samples without an external MIDI device.
    /// Both arrays use displayed string order: high e, B, G, D, A, low E.
    /// A fret of -1 mutes that string; openMidiNotes contains the open pitch
    /// for each string (for example 64, 59, 55, 50, 45, 40 in standard tuning).
    /// </summary>
    public sealed class AudioPlayer : IDisposable
    {
        private const int StringCount = 6;


        private readonly object sync = new object();
        private SoundPlayer player;
        private MemoryStream stream;
        private bool disposed;
        private string lastError;
        public bool EnhancedGuitarSound { get; set; }

        public string LastError
        {
            get { lock (sync) { return lastError; } }
        }

        /// <summary>
        /// Starts a new chord asynchronously. Calling this again stops the
        /// preceding preview. Full chart playback uses one continuous rendered WAV.
        /// </summary>
        public void Play(int[] frets, int[] openMidiNotes)
        {
            if (frets == null || frets.Length != StringCount)
                throw new ArgumentException("Exactly six frets are required.", "frets");
            if (openMidiNotes == null || openMidiNotes.Length != StringCount)
                throw new ArgumentException("Exactly six open MIDI notes are required.", "openMidiNotes");

            lock (sync)
            {
                ThrowIfDisposed();
                StopCore();
                lastError = null;

                int activeCount = 0;
                for (int i = 0; i < StringCount; i++)
                    if (frets[i] >= 0) activeCount++;
                if (activeCount == 0) return;

                try
                {
                    // SoundPlayer.Play returns after starting playback. Keep
                    // the backing stream alive until Stop, the next Play, or
                    // Dispose so asynchronous playback can finish safely.
                    var plan = new GuitarPlaybackPlan { Duration = 1.7 }; int order = 0;
                    for (int s=5;s>=0;s--) if(frets[s]>=0) plan.Sounds.Add(new GuitarSound { Midi=openMidiNotes[s]+frets[s],StringIndex=s,Start=order++*.012,Duration=1.5 });
                    byte[] wave = MultiInstrumentPlayback.Render(plan, new BeatChart { SourceInstrumentName = "Acoustic guitar" },
                        System.Threading.CancellationToken.None, stereo: !EnhancedGuitarSound);
                    if (EnhancedGuitarSound)
                    {
                        byte[] enhanced;
                        EnhancedGuitarRenderer.TryEnhance(wave,
                            plan.Sounds.ConvertAll(sound => sound.Start),
                            System.Threading.CancellationToken.None, out enhanced);
                        wave = enhanced;
                    }
                    stream = new MemoryStream(wave, false);
                    player = new SoundPlayer(stream);
                    player.Play();
                }
                catch (Exception ex)
                {
                    if (ex is OutOfMemoryException || ex is StackOverflowException)
                        throw;
                    lastError = ex.Message;
                    StopCore();
                }
            }
        }

        public void Stop()
        {
            lock (sync)
            {
                if (!disposed) StopCore();
            }
        }

        public void PlayWave(byte[] wave)
        {
            lock(sync)
            {
                ThrowIfDisposed();StopCore();lastError=null;
                try { stream=new MemoryStream(wave,false);player=new SoundPlayer(stream);player.Load();player.Play(); }
                catch(Exception ex) { lastError=ex.Message;StopCore(); }
            }
        }

        public void Dispose()
        {
            lock (sync)
            {
                if (disposed) return;
                StopCore();
                disposed = true;
            }
        }

        private void ThrowIfDisposed()
        {
            if (disposed) throw new ObjectDisposedException("AudioPlayer");
        }

        private void StopCore()
        {
            SoundPlayer oldPlayer = player;
            MemoryStream oldStream = stream;
            player = null;
            stream = null;
            if (oldPlayer != null)
            {
                // Audio device failures must not prevent keyboard use of the app.
                try { oldPlayer.Stop(); } catch (Exception) { }
                try { oldPlayer.Dispose(); } catch (Exception) { }
            }
            if (oldStream != null) oldStream.Dispose();
        }

    }
}
