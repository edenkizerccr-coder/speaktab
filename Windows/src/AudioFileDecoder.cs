using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Runtime.InteropServices;

namespace AccessibleGuitarTabReader
{
    // Try the installed Windows codecs first, then the optional offline decoder.
    internal static class AudioFileDecoder
    {
        private const int SfmRead = 0x10;
        private const long MaxAnalysisSeconds = 30L * 60L;

        public static bool IsSupportedExtension(string path)
        {
            string extension = Path.GetExtension(path ?? String.Empty).ToLowerInvariant();
            return extension == ".wav" || extension == ".wave" || extension == ".mp3" ||
                extension == ".flac" || extension == ".ogg" || extension == ".oga" ||
                extension == ".opus" || extension == ".m4a" || extension == ".aac" ||
                extension == ".wma" || extension == ".aif" || extension == ".aiff" ||
                extension == ".aifc" || extension == ".mp4" || extension == ".m4b";
        }

        public static float[] LoadMono(string path, int targetRate, out int originalRate, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            string extension = Path.GetExtension(path ?? String.Empty).ToLowerInvariant();
            if (extension == ".wav" || extension == ".wave")
            {
                try { return AudioChordAnalyzer.LoadWavMono(path, targetRate, out originalRate, token); }
                catch (InvalidDataException) { }
            }
            float[] mono;
            int sampleRate;
            try
            {
                mono = DecodeMonoWithMediaFoundation(path, out sampleRate, token);
            }
            catch (Exception error)
            {
                if (!CanTryOptionalDecoder(error)) throw;
                token.ThrowIfCancellationRequested();
                RequireSupportedFallback(extension);
                mono = DecodeMonoWithSndFile(path, out sampleRate, token);
            }
            originalRate = sampleRate;
            return AudioChordResampler.ResampleToTarget(mono, sampleRate, targetRate, token);
        }

        public static AudioPcmData LoadPcm16(string path, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            string extension = Path.GetExtension(path ?? String.Empty).ToLowerInvariant();
            if (extension == ".wav" || extension == ".wave")
            {
                try { return WavPcmFile.Load(path, token); }
                catch (InvalidDataException) { }
            }
            try { return DecodePcmWithMediaFoundation(path, token); }
            catch (Exception error)
            {
                if (!CanTryOptionalDecoder(error)) throw;
                token.ThrowIfCancellationRequested();
                RequireSupportedFallback(extension);
                return DecodePcmWithSndFile(path, token);
            }
        }

        private static bool CanTryOptionalDecoder(Exception error)
        {
            return error is NotSupportedException || error is DllNotFoundException ||
                error is EntryPointNotFoundException || error is COMException;
        }

        private static void RequireSupportedFallback(string extension)
        {
            if (extension == ".m4a" || extension == ".aac" || extension == ".wma" ||
                extension == ".mp4" || extension == ".m4b")
                throw new InvalidDataException(AppLocale.Text("audio.decoder.windows",
                    "Windows could not decode this recording. Check that it plays in Windows Media Player, or open a PCM WAV copy with Ctrl+O."));
        }

        private static float[] DecodeMonoWithSndFile(string path, out int sampleRate, CancellationToken token)
        {
            SndFileApi api = SndFileApi.Instance;
            SfInfo info;
            IntPtr handle = api.Open(path, out info);
            if (handle == IntPtr.Zero) throw new InvalidDataException(api.ErrorMessage(IntPtr.Zero));
            try
            {
                if (info.SampleRate <= 0 || info.Channels <= 0) throw new InvalidDataException("The audio file has an invalid format.");
                long maxFrames = (long)info.SampleRate * MaxAnalysisSeconds;
                if (info.Frames > maxFrames) throw new InvalidDataException("The audio file is longer than the 30-minute analysis limit.");
                int channels = info.Channels;
                int chunkFrames = 8192;
                int bufferSamples = chunkFrames * channels;
                IntPtr native = Marshal.AllocHGlobal(bufferSamples * sizeof(float));
                float[] buffer = new float[bufferSamples];
                float[] mono = info.Frames > 0 && info.Frames <= Int32.MaxValue ? new float[(int)info.Frames] : null;
                List<float> dynamic = mono == null ? new List<float>() : null;
                int written = 0;
                try
                {
                    while (true)
                    {
                        token.ThrowIfCancellationRequested();
                        long read = api.ReadFloat(handle, native, chunkFrames);
                        if (read <= 0) break;
                        int count = (int)(read * channels);
                        Marshal.Copy(native, buffer, 0, count);
                        if (mono != null && written + read > mono.Length)
                            Array.Resize(ref mono, written + (int)read);
                        for (int frame = 0; frame < read; frame++)
                        {
                            double sum = 0.0;
                            int offset = frame * channels;
                            for (int channel = 0; channel < channels; channel++) sum += buffer[offset + channel];
                            float value = (float)(sum / channels);
                            if (mono != null) mono[written + frame] = value;
                            else dynamic.Add(value);
                        }
                        written += (int)read;
                        if (written > maxFrames) throw new InvalidDataException("The audio file is longer than the 30-minute analysis limit.");
                    }
                }
                finally
                {
                    Marshal.FreeHGlobal(native);
                }
                if (written == 0) throw new InvalidDataException("The audio file contains no samples.");
                sampleRate = info.SampleRate;
                if (mono != null)
                {
                    if (written != mono.Length) Array.Resize(ref mono, written);
                    return mono;
                }
                return dynamic.ToArray();
            }
            finally
            {
                api.Close(handle);
            }
        }

        private static AudioPcmData DecodePcmWithSndFile(string path, CancellationToken token)
        {
            SndFileApi api = SndFileApi.Instance;
            SfInfo info;
            IntPtr handle = api.Open(path, out info);
            if (handle == IntPtr.Zero) throw new InvalidDataException(api.ErrorMessage(IntPtr.Zero));
            try
            {
                if (info.SampleRate <= 0 || info.Channels <= 0) throw new InvalidDataException("The audio file has an invalid format.");
                long maxFrames = (long)info.SampleRate * MaxAnalysisSeconds;
                if (info.Frames > maxFrames) throw new InvalidDataException("The audio file is too long to play.");
                int channels = info.Channels;
                int outChannels = channels == 2 ? 2 : 1;
                int chunkFrames = 8192;
                int bufferSamples = chunkFrames * channels;
                IntPtr native = Marshal.AllocHGlobal(bufferSamples * sizeof(short));
                short[] buffer = new short[bufferSamples];
                byte[] pcm = info.Frames > 0 && info.Frames <= Int32.MaxValue / (outChannels * 2)
                    ? new byte[(int)info.Frames * outChannels * 2] : null;
                MemoryStream dynamic = pcm == null ? new MemoryStream() : null;
                long writtenFrames = 0;
                try
                {
                    while (true)
                    {
                        token.ThrowIfCancellationRequested();
                        long read = api.ReadShort(handle, native, chunkFrames);
                        if (read <= 0) break;
                        int count = (int)(read * channels);
                        Marshal.Copy(native, buffer, 0, count);
                        if (pcm != null && (writtenFrames + read) * outChannels * 2 > pcm.Length)
                            Array.Resize(ref pcm, (int)((writtenFrames + read) * outChannels * 2));
                        for (int frame = 0; frame < read; frame++)
                        {
                            int offset = frame * channels;
                            if (outChannels == 2)
                            {
                                short left = buffer[offset];
                                short right = channels > 1 ? buffer[offset + 1] : left;
                                WritePcm16(pcm, dynamic, writtenFrames * 4, left);
                                WritePcm16(pcm, dynamic, writtenFrames * 4 + 2, right);
                            }
                            else
                            {
                                int sum = 0;
                                for (int channel = 0; channel < channels; channel++) sum += buffer[offset + channel];
                                short mono = (short)(sum / channels);
                                WritePcm16(pcm, dynamic, writtenFrames * 2, mono);
                            }
                            writtenFrames++;
                        }
                        if (writtenFrames > maxFrames) throw new InvalidDataException("The audio file is too long to play.");
                    }
                }
                finally
                {
                    Marshal.FreeHGlobal(native);
                }
                if (writtenFrames == 0) throw new InvalidDataException("The audio file contains no samples.");
                byte[] result = pcm != null ? pcm : dynamic.ToArray();
                if (pcm != null && result.Length != (int)(writtenFrames * outChannels * 2))
                    Array.Resize(ref result, (int)(writtenFrames * outChannels * 2));
                AudioPcmData data = new AudioPcmData();
                data.SampleRate = info.SampleRate;
                data.Channels = outChannels;
                data.Pcm16 = result;
                data.DurationSeconds = (double)writtenFrames / info.SampleRate;
                return data;
            }
            finally
            {
                api.Close(handle);
            }
        }

        private static void WritePcm16(byte[] pcm, MemoryStream dynamic, long offset, short value)
        {
            if (pcm != null)
            {
                int index = (int)offset;
                pcm[index] = (byte)(value & 0xFF);
                pcm[index + 1] = (byte)((value >> 8) & 0xFF);
            }
            else
            {
                dynamic.WriteByte((byte)(value & 0xFF));
                dynamic.WriteByte((byte)((value >> 8) & 0xFF));
            }
        }

        private static float[] DecodeMonoWithMediaFoundation(string path, out int sampleRate, CancellationToken token)
        {
            byte[] pcm;
            int channels;
            MediaFoundationDecoder.DecodePcm16(path, out sampleRate, out channels, out pcm, token);
            if (channels <= 0) throw new InvalidDataException("The audio file has an invalid channel layout.");
            int frames = pcm.Length / (channels * 2);
            if (frames == 0) throw new InvalidDataException("The audio file contains no samples.");
            float[] mono = new float[frames];
            for (int frame = 0; frame < frames; frame++)
            {
                if ((frame & 4095) == 0) token.ThrowIfCancellationRequested();
                double sum = 0.0;
                int offset = frame * channels * 2;
                for (int channel = 0; channel < channels; channel++)
                {
                    short sample = (short)(pcm[offset + channel * 2] | (pcm[offset + channel * 2 + 1] << 8));
                    sum += sample / 32768.0;
                }
                mono[frame] = (float)(sum / channels);
            }
            return mono;
        }

        private static AudioPcmData DecodePcmWithMediaFoundation(string path, CancellationToken token)
        {
            int sampleRate, channels;
            byte[] pcm;
            MediaFoundationDecoder.DecodePcm16(path, out sampleRate, out channels, out pcm, token);
            if (channels <= 0) throw new InvalidDataException("The audio file has an invalid channel layout.");
            int frames = pcm.Length / (channels * 2);
            if (frames == 0) throw new InvalidDataException("The audio file contains no samples.");
            int outChannels = channels == 2 ? 2 : 1;
            byte[] output;
            if (outChannels == channels)
            {
                output = pcm;
            }
            else
            {
                output = new byte[frames * 2];
                for (int frame = 0; frame < frames; frame++)
                {
                    if ((frame & 4095) == 0) token.ThrowIfCancellationRequested();
                    int sum = 0;
                    int offset = frame * channels * 2;
                    for (int channel = 0; channel < channels; channel++)
                        sum += (short)(pcm[offset + channel * 2] | (pcm[offset + channel * 2 + 1] << 8));
                    short mono = (short)(sum / channels);
                    output[frame * 2] = (byte)(mono & 0xFF);
                    output[frame * 2 + 1] = (byte)((mono >> 8) & 0xFF);
                }
            }
            AudioPcmData data = new AudioPcmData();
            data.SampleRate = sampleRate;
            data.Channels = outChannels;
            data.Pcm16 = output;
            data.DurationSeconds = (double)frames / sampleRate;
            return data;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SfInfo
        {
            public long Frames;
            public int SampleRate;
            public int Channels;
            public int Format;
            public int Sections;
            public int Seekable;
        }

        private sealed class SndFileApi
        {
            private static readonly object Sync = new object();
            private static SndFileApi instance;
            private readonly IntPtr module;
            private readonly OpenDelegate open;
            private readonly ReadFloatDelegate readFloat;
            private readonly ReadShortDelegate readShort;
            private readonly CloseDelegate close;
            private readonly ErrorDelegate error;

            public static SndFileApi Instance
            {
                get
                {
                    if (instance != null) return instance;
                    lock (Sync)
                    {
                        if (instance == null) instance = new SndFileApi(
                            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                            AppDomain.CurrentDomain.BaseDirectory);
                        return instance;
                    }
                }
            }

            private SndFileApi(string localAppData, string applicationDirectory)
            {
                const string expected = "4e3bd2de8e1485110eaebef8e1239471f73d608773831c323bf528e05645655e";
                string destination = Path.Combine(localAppData,
                    "SpeakTab", "Codecs", "libsndfile-1.2.2", "sndfile.dll");
                if (!File.Exists(destination))
                    destination = Path.Combine(applicationDirectory, "sndfile.dll");
                string recovery = AppLocale.Text("audio.decoder.optional",
                    @"Windows could not decode this recording. Open a PCM WAV copy with Ctrl+O, or copy bin\sndfile.dll from the official libsndfile-1.2.2-win64.zip beside the SpeakTab executable and try again.");
                if (!File.Exists(destination))
                    throw new InvalidDataException(recovery);
                // Keep the verified file locked against writes or replacement until the loader maps it.
                using (FileStream file = new FileStream(destination, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (SHA256 sha = SHA256.Create())
                {
                    string actual = BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "");
                    if (!String.Equals(expected, actual, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException(String.Format(AppLocale.Text("audio.decoder.mismatch",
                            "The optional decoder at {0} does not match the official 64-bit libsndfile 1.2.2 DLL. Replace that file with bin\\sndfile.dll from libsndfile-1.2.2-win64.zip, then open the recording again with Ctrl+O."), destination));
                    const uint SearchSystem32 = 0x00000800;
                    module = LoadLibraryEx(destination, IntPtr.Zero, SearchSystem32);
                    if (module == IntPtr.Zero)
                        throw new InvalidDataException(recovery);
                }
                open = (OpenDelegate)GetDelegate("sf_wchar_open", typeof(OpenDelegate));
                readFloat = (ReadFloatDelegate)GetDelegate("sf_readf_float", typeof(ReadFloatDelegate));
                readShort = (ReadShortDelegate)GetDelegate("sf_readf_short", typeof(ReadShortDelegate));
                close = (CloseDelegate)GetDelegate("sf_close", typeof(CloseDelegate));
                error = (ErrorDelegate)GetDelegate("sf_strerror", typeof(ErrorDelegate));
            }

            private Delegate GetDelegate(string name, Type type)
            {
                IntPtr address = GetProcAddress(module, name);
                if (address == IntPtr.Zero) throw new InvalidOperationException("The audio decoder entry point is missing: " + name);
                return Marshal.GetDelegateForFunctionPointer(address, type);
            }

            public IntPtr Open(string path, out SfInfo info)
            {
                return open(path, SfmRead, out info);
            }

            public long ReadFloat(IntPtr handle, IntPtr buffer, long frames)
            {
                return readFloat(handle, buffer, frames);
            }

            public long ReadShort(IntPtr handle, IntPtr buffer, long frames)
            {
                return readShort(handle, buffer, frames);
            }

            public void Close(IntPtr handle)
            {
                close(handle);
            }

            public string ErrorMessage(IntPtr handle)
            {
                IntPtr pointer = error(handle);
                if (pointer == IntPtr.Zero) return "Could not decode the audio file.";
                List<byte> bytes = new List<byte>();
                for (int i = 0; i < 2048; i++)
                {
                    byte value = Marshal.ReadByte(pointer, i);
                    if (value == 0) break;
                    bytes.Add(value);
                }
                return System.Text.Encoding.UTF8.GetString(bytes.ToArray()).Trim();
            }

            [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
            private static extern IntPtr LoadLibraryEx(string path, IntPtr file, uint flags);

            [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Ansi)]
            private static extern IntPtr GetProcAddress(IntPtr module, string name);

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate IntPtr OpenDelegate([MarshalAs(UnmanagedType.LPWStr)] string path, int mode, out SfInfo info);

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate long ReadFloatDelegate(IntPtr handle, IntPtr buffer, long frames);

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate long ReadShortDelegate(IntPtr handle, IntPtr buffer, long frames);

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void CloseDelegate(IntPtr handle);

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate IntPtr ErrorDelegate(IntPtr handle);
        }

        private static class MediaFoundationDecoder
        {
            private static readonly object StartupLock = new object();
            private static bool started;
            private static Guid MF_MT_MAJOR_TYPE = new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
            private static Guid MF_MT_SUBTYPE = new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
            private static Guid MFMediaType_Audio = new Guid("73647561-0000-0010-8000-00AA00389B71");
            private static Guid MFAudioFormat_PCM = new Guid("00000001-0000-0010-8000-00AA00389B71");
            private static Guid MF_MT_AUDIO_NUM_CHANNELS = new Guid("37e48bf5-645e-4c5b-89de-ada9e29b696a");
            private static Guid MF_MT_AUDIO_SAMPLES_PER_SECOND = new Guid("5faeeae7-0290-4c31-9e8a-c534f68d9dba");
            private static Guid MF_MT_AUDIO_BITS_PER_SAMPLE = new Guid("f2deb57f-40fa-4764-aa33-ed4f2d1ff669");
            private const uint FirstAudioStream = 0xFFFFFFFD;

            public static void DecodePcm16(string path, out int sampleRate, out int channels, out byte[] pcm, CancellationToken token)
            {
                EnsureStarted();
                IMFSourceReader reader = null;
                IMFMediaType type = null;
                IMFMediaType current = null;
                try
                {
                    Check(MFCreateSourceReaderFromURL(path, IntPtr.Zero, out reader), "Opening audio file");
                    Check(MFCreateMediaType(out type), "Creating audio format");
                    Guid major = MFMediaType_Audio;
                    Guid subtype = MFAudioFormat_PCM;
                    Check(type.SetGUID(ref MF_MT_MAJOR_TYPE, ref major), "Setting audio major type");
                    Check(type.SetGUID(ref MF_MT_SUBTYPE, ref subtype), "Setting PCM output type");
                    Check(type.SetUINT32(ref MF_MT_AUDIO_BITS_PER_SAMPLE, 16), "Selecting 16-bit PCM output");
                    Check(reader.SetCurrentMediaType(FirstAudioStream, IntPtr.Zero, type), "Selecting PCM output");
                    Check(reader.GetCurrentMediaType(FirstAudioStream, out current), "Reading output format");
                    uint rate, channelCount, bits;
                    Check(current.GetUINT32(ref MF_MT_AUDIO_SAMPLES_PER_SECOND, out rate), "Reading sample rate");
                    Check(current.GetUINT32(ref MF_MT_AUDIO_NUM_CHANNELS, out channelCount), "Reading channel count");
                    Check(current.GetUINT32(ref MF_MT_AUDIO_BITS_PER_SAMPLE, out bits), "Reading sample width");
                    if (rate == 0 || rate > Int32.MaxValue || channelCount == 0 || channelCount > UInt16.MaxValue || bits != 16)
                        throw new NotSupportedException("The audio decoder returned an unsupported PCM format.");
                    sampleRate = (int)rate;
                    channels = (int)channelCount;
                    long maxBytes = Math.Min(Int32.MaxValue, (long)sampleRate * MaxAnalysisSeconds * channels * 2);
                    MemoryStream output = new MemoryStream();
                    int emptyReads = 0;
                    while (true)
                    {
                        token.ThrowIfCancellationRequested();
                        uint actual, flags;
                        long timestamp;
                        IMFSample sample;
                        Check(reader.ReadSample(FirstAudioStream, 0, out actual, out flags, out timestamp, out sample), "Reading audio");
                        if (sample != null)
                        {
                            emptyReads = 0;
                            IMFMediaBuffer buffer = null;
                            try
                            {
                                Check(sample.ConvertToContiguousBuffer(out buffer), "Reading audio buffer");
                                IntPtr pointer;
                                uint maxLength, currentLength;
                                Check(buffer.Lock(out pointer, out maxLength, out currentLength), "Locking audio buffer");
                                try
                                {
                                    if (currentLength > maxBytes - output.Length)
                                        throw new InvalidDataException("The audio file is too long to play.");
                                    byte[] chunk = new byte[currentLength];
                                    Marshal.Copy(pointer, chunk, 0, (int)currentLength);
                                    output.Write(chunk, 0, chunk.Length);
                                }
                                finally
                                {
                                    buffer.Unlock();
                                }
                            }
                            finally
                            {
                                if (buffer != null) Marshal.ReleaseComObject(buffer);
                                Marshal.ReleaseComObject(sample);
                            }
                        }
                        else
                        {
                            emptyReads++;
                            if (emptyReads > 100) break;
                        }
                        if ((flags & 2) != 0) break;
                    }
                    pcm = output.ToArray();
                    if (pcm.Length == 0) throw new InvalidDataException("The audio file contains no samples.");
                }
                finally
                {
                    if (current != null) Marshal.ReleaseComObject(current);
                    if (type != null) Marshal.ReleaseComObject(type);
                    if (reader != null) Marshal.ReleaseComObject(reader);
                }
            }

            private static void EnsureStarted()
            {
                if (started) return;
                lock (StartupLock)
                {
                    if (started) return;
                    Check(MFStartup(0x00020070, 0), "Starting Windows Media Foundation");
                    started = true;
                }
            }

            private static void Check(int hr, string action)
            {
                if (hr < 0) throw new NotSupportedException(action + " failed (Windows Media Foundation code 0x" + hr.ToString("X8") + ").");
            }

            [DllImport("mfplat.dll")]
            private static extern int MFStartup(uint version, uint flags);

            [DllImport("mfplat.dll")]
            private static extern int MFCreateMediaType(out IMFMediaType type);

            [DllImport("mfreadwrite.dll", CharSet = CharSet.Unicode)]
            private static extern int MFCreateSourceReaderFromURL(string url, IntPtr attributes, out IMFSourceReader reader);

            [ComImport, Guid("2cd2d921-c447-44a7-a13c-4adabfc247e3"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
            private interface IMFAttributes
            {
                [PreserveSig] int GetItem(ref Guid guidKey, IntPtr value);
                [PreserveSig] int GetItemType(ref Guid guidKey, out int type);
                [PreserveSig] int CompareItem(ref Guid guidKey, IntPtr value, out bool result);
                [PreserveSig] int Compare(IMFAttributes theirs, int matchType, out bool result);
                [PreserveSig] int GetUINT32(ref Guid guidKey, out uint value);
                [PreserveSig] int GetUINT64(ref Guid guidKey, out ulong value);
                [PreserveSig] int GetDouble(ref Guid guidKey, out double value);
                [PreserveSig] int GetGUID(ref Guid guidKey, out Guid value);
                [PreserveSig] int GetStringLength(ref Guid guidKey, out uint length);
                [PreserveSig] int GetString(ref Guid guidKey, IntPtr value, uint bufferSize, out uint length);
                [PreserveSig] int GetAllocatedString(ref Guid guidKey, out IntPtr value, out uint length);
                [PreserveSig] int GetBlobSize(ref Guid guidKey, out uint size);
                [PreserveSig] int GetBlob(ref Guid guidKey, IntPtr buffer, uint bufferSize, out uint size);
                [PreserveSig] int GetAllocatedBlob(ref Guid guidKey, out IntPtr buffer, out uint size);
                [PreserveSig] int GetUnknown(ref Guid guidKey, ref Guid riid, out IntPtr value);
                [PreserveSig] int SetItem(ref Guid guidKey, IntPtr value);
                [PreserveSig] int DeleteItem(ref Guid guidKey);
                [PreserveSig] int DeleteAllItems();
                [PreserveSig] int SetUINT32(ref Guid guidKey, uint value);
                [PreserveSig] int SetUINT64(ref Guid guidKey, ulong value);
                [PreserveSig] int SetDouble(ref Guid guidKey, double value);
                [PreserveSig] int SetGUID(ref Guid guidKey, ref Guid value);
                [PreserveSig] int SetString(ref Guid guidKey, [MarshalAs(UnmanagedType.LPWStr)] string value);
                [PreserveSig] int SetBlob(ref Guid guidKey, IntPtr buffer, uint size);
                [PreserveSig] int SetUnknown(ref Guid guidKey, [MarshalAs(UnmanagedType.IUnknown)] object value);
                [PreserveSig] int LockStore();
                [PreserveSig] int UnlockStore();
                [PreserveSig] int GetCount(out uint count);
                [PreserveSig] int GetItemByIndex(uint index, out Guid guidKey, IntPtr value);
                [PreserveSig] int CopyAllItems(IMFAttributes destination);
            }

            [ComImport, Guid("44ae0fa8-ea31-4109-8d2e-4cae4997c555"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
            private interface IMFMediaType : IMFAttributes { }

            [ComImport, Guid("c40a00f2-b93a-4d80-ae8c-5a1c634f58e4"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
            private interface IMFSample
            {
                [PreserveSig] int A0(); [PreserveSig] int A1(); [PreserveSig] int A2(); [PreserveSig] int A3(); [PreserveSig] int A4();
                [PreserveSig] int A5(); [PreserveSig] int A6(); [PreserveSig] int A7(); [PreserveSig] int A8(); [PreserveSig] int A9();
                [PreserveSig] int A10(); [PreserveSig] int A11(); [PreserveSig] int A12(); [PreserveSig] int A13(); [PreserveSig] int A14();
                [PreserveSig] int A15(); [PreserveSig] int A16(); [PreserveSig] int A17(); [PreserveSig] int A18(); [PreserveSig] int A19();
                [PreserveSig] int A20(); [PreserveSig] int A21(); [PreserveSig] int A22(); [PreserveSig] int A23(); [PreserveSig] int A24();
                [PreserveSig] int A25(); [PreserveSig] int A26(); [PreserveSig] int A27(); [PreserveSig] int A28(); [PreserveSig] int A29();
                [PreserveSig] int GetSampleFlags(out uint flags);
                [PreserveSig] int SetSampleFlags(uint flags);
                [PreserveSig] int GetSampleTime(out long time);
                [PreserveSig] int SetSampleTime(long time);
                [PreserveSig] int GetSampleDuration(out long duration);
                [PreserveSig] int SetSampleDuration(long duration);
                [PreserveSig] int GetBufferCount(out uint count);
                [PreserveSig] int GetBufferByIndex(uint index, out IMFMediaBuffer buffer);
                [PreserveSig] int ConvertToContiguousBuffer(out IMFMediaBuffer buffer);
            }

            [ComImport, Guid("045FA593-8799-42b8-BC8D-8968C6453507"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
            private interface IMFMediaBuffer
            {
                [PreserveSig] int Lock(out IntPtr buffer, out uint maxLength, out uint currentLength);
                [PreserveSig] int Unlock();
                [PreserveSig] int GetCurrentLength(out uint length);
                [PreserveSig] int SetCurrentLength(uint length);
                [PreserveSig] int GetMaxLength(out uint length);
            }

            [ComImport, Guid("70ae66f2-c809-4e4f-8915-bdcb406b7993"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
            private interface IMFSourceReader
            {
                [PreserveSig] int GetStreamSelection(uint streamIndex, [MarshalAs(UnmanagedType.Bool)] out bool selected);
                [PreserveSig] int SetStreamSelection(uint streamIndex, [MarshalAs(UnmanagedType.Bool)] bool selected);
                [PreserveSig] int GetNativeMediaType(uint streamIndex, uint mediaTypeIndex, out IMFMediaType type);
                [PreserveSig] int GetCurrentMediaType(uint streamIndex, out IMFMediaType type);
                [PreserveSig] int SetCurrentMediaType(uint streamIndex, IntPtr reserved, IMFMediaType type);
                [PreserveSig] int SetCurrentPosition(Guid timeFormat, IntPtr position);
                [PreserveSig] int ReadSample(uint streamIndex, uint controlFlags, out uint actualStreamIndex, out uint streamFlags, out long timestamp, out IMFSample sample);
                [PreserveSig] int Flush(uint streamIndex);
                [PreserveSig] int GetServiceForStream(uint streamIndex, ref Guid service, ref Guid riid, out IntPtr value);
                [PreserveSig] int GetPresentationAttribute(uint streamIndex, ref Guid attribute, IntPtr value);
            }
        }
    }
}
