using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    // ONNX Runtime is embedded. Windows supplies its installed Visual C++ dependencies.
    internal sealed class AudioChordOnnx : IDisposable
    {
        private const int ModelCount = 5;
        private const int HeadCount = 6;

        private static readonly int[] HeadDimensions = { 73, 13, 4, 4, 3, 3 };
        private static readonly object NativeLock = new object();
        private static bool nativeReady;
        private static NativeApi native;

        private readonly IntPtr environment;
        private readonly IntPtr sessionOptions;
        private readonly IntPtr memoryInfo;
        private readonly IntPtr[] sessions = new IntPtr[ModelCount];
        private readonly IntPtr inputNameBuffer;
        private readonly IntPtr outputNameBuffer;
        private readonly List<IntPtr> nameStrings = new List<IntPtr>();
        private bool disposed;

        public AudioChordOnnx(CancellationToken token)
        {
            EnsureNative();
            IntPtr logId = AllocUtf8("SpeakTab.AudioChord");
            try
            {
                CheckStatus(native.CreateEnv(3, logId, out environment));
            }
            finally
            {
                Marshal.FreeHGlobal(logId);
            }
            CheckStatus(native.CreateSessionOptions(out sessionOptions));
            int threads = Math.Max(1, Math.Min(Environment.ProcessorCount, 4));
            CheckStatus(native.SetIntraOpNumThreads(sessionOptions, threads));
            CheckStatus(native.SetInterOpNumThreads(sessionOptions, 1));
            CheckStatus(native.SetSessionGraphOptimizationLevel(sessionOptions, 99));
            CheckStatus(native.CreateCpuMemoryInfo(1, 0, out memoryInfo));
            try
            {
                for (int i = 0; i < ModelCount; i++)
                {
                    token.ThrowIfCancellationRequested();
                    byte[] model = ReadGzipResource("chordnet_" + i + ".gz");
                    GCHandle pin = GCHandle.Alloc(model, GCHandleType.Pinned);
                    try
                    {
                        IntPtr session;
                        IntPtr status = native.CreateSessionFromArray(environment, pin.AddrOfPinnedObject(),
                            (UIntPtr)model.Length, sessionOptions, out session);
                        if (status != IntPtr.Zero) throw StatusException(status);
                        sessions[i] = session;
                    }
                    finally
                    {
                        pin.Free();
                    }
                }
                inputNameBuffer = Marshal.AllocHGlobal(IntPtr.Size);
                IntPtr inputName = AllocUtf8("cqt");
                nameStrings.Add(inputName);
                Marshal.WriteIntPtr(inputNameBuffer, inputName);
                string[] outputNames = { "triad", "bass", "seventh", "ninth", "eleventh", "thirteenth" };
                outputNameBuffer = Marshal.AllocHGlobal(HeadCount * IntPtr.Size);
                for (int i = 0; i < HeadCount; i++)
                {
                    IntPtr outputName = AllocUtf8(outputNames[i]);
                    nameStrings.Add(outputName);
                    Marshal.WriteIntPtr(outputNameBuffer, i * IntPtr.Size, outputName);
                }
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        // Returns averaged probabilities for each of the six model heads.
        // Each array is laid out frame-major: frame * headClasses + class.
        public float[][] ComputeEnsemble(float[] input, int frames)
        {
            return ComputeEnsemble(input, frames, CancellationToken.None, null);
        }

        public float[][] ComputeEnsemble(float[] input, int frames, CancellationToken token, Action<int> progress)
        {
            if (disposed) throw new ObjectDisposedException("AudioChordOnnx");
            if (input == null) throw new ArgumentNullException("input");
            if (frames <= 0) throw new ArgumentOutOfRangeException("frames");
            double[][] sums = new double[HeadCount][];
            for (int head = 0; head < HeadCount; head++)
                sums[head] = new double[frames * HeadDimensions[head]];
            IntPtr runOptions;
            CheckStatus(native.CreateRunOptions(out runOptions));
            try
            {
                // ONNX allows termination from another thread. Unregister before freeing the options.
                using (token.Register(delegate
                {
                    IntPtr status = native.RunOptionsSetTerminate(runOptions);
                    if (status != IntPtr.Zero) native.ReleaseStatus(status);
                }))
                {
                    for (int model = 0; model < ModelCount; model++)
                    {
                        token.ThrowIfCancellationRequested();
                        if (progress != null) progress(model * 100 / ModelCount);
                        RunModel(model, input, frames, sums, runOptions, token);
                    }
                }
            }
            finally { native.ReleaseRunOptions(runOptions); }
            if (progress != null) progress(100);
            float[][] result = new float[HeadCount][];
            for (int head = 0; head < HeadCount; head++)
            {
                result[head] = new float[sums[head].Length];
                for (int i = 0; i < sums[head].Length; i++)
                    result[head][i] = (float)(sums[head][i] / ModelCount);
            }
            return result;
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            for (int i = 0; i < sessions.Length; i++)
            {
                if (sessions[i] != IntPtr.Zero)
                {
                    native.ReleaseSession(sessions[i]);
                    sessions[i] = IntPtr.Zero;
                }
            }
            if (inputNameBuffer != IntPtr.Zero) Marshal.FreeHGlobal(inputNameBuffer);
            if (outputNameBuffer != IntPtr.Zero) Marshal.FreeHGlobal(outputNameBuffer);
            for (int i = 0; i < nameStrings.Count; i++) Marshal.FreeHGlobal(nameStrings[i]);
            if (memoryInfo != IntPtr.Zero) native.ReleaseMemoryInfo(memoryInfo);
            if (sessionOptions != IntPtr.Zero) native.ReleaseSessionOptions(sessionOptions);
            if (environment != IntPtr.Zero) native.ReleaseEnv(environment);
        }

        private void RunModel(int modelIndex, float[] input, int frames, double[][] sums,
            IntPtr runOptions, CancellationToken token)
        {
            GCHandle dataHandle = GCHandle.Alloc(input, GCHandleType.Pinned);
            long[] shape = { 1, frames, AudioChordCqt.ModelBins };
            GCHandle shapeHandle = GCHandle.Alloc(shape, GCHandleType.Pinned);
            IntPtr inputValue = IntPtr.Zero;
            IntPtr inputValues = IntPtr.Zero;
            IntPtr outputValues = IntPtr.Zero;
            try
            {
                IntPtr status = native.CreateTensorWithDataAsOrtValue(memoryInfo,
                    dataHandle.AddrOfPinnedObject(), (UIntPtr)((long)input.Length * 4),
                    shapeHandle.AddrOfPinnedObject(), (UIntPtr)3, 1, out inputValue);
                if (status != IntPtr.Zero) throw StatusException(status);
                inputValues = Marshal.AllocHGlobal(IntPtr.Size);
                Marshal.WriteIntPtr(inputValues, inputValue);
                outputValues = Marshal.AllocHGlobal(HeadCount * IntPtr.Size);
                for (int i = 0; i < HeadCount; i++)
                    Marshal.WriteIntPtr(outputValues, i * IntPtr.Size, IntPtr.Zero);
                status = native.Run(sessions[modelIndex], runOptions, inputNameBuffer, inputValues,
                    (UIntPtr)1, outputNameBuffer, (UIntPtr)HeadCount, outputValues);
                if (status != IntPtr.Zero)
                {
                    var error = StatusException(status);
                    token.ThrowIfCancellationRequested();
                    throw error;
                }
                token.ThrowIfCancellationRequested();
                for (int head = 0; head < HeadCount; head++)
                {
                    IntPtr value = Marshal.ReadIntPtr(outputValues, head * IntPtr.Size);
                    if (value == IntPtr.Zero) throw new InvalidOperationException("The chord model did not return an output.");
                    int classes = HeadDimensions[head];
                    IntPtr outputPtr;
                    IntPtr shapeInfo;
                    CheckStatus(native.GetTensorTypeAndShape(value, out shapeInfo));
                    long[] dimensions = null;
                    try
                    {
                        UIntPtr dimensionCount;
                        CheckStatus(native.GetDimensionsCount(shapeInfo, out dimensionCount));
                        int count = (int)dimensionCount;
                        if (count != 3) throw new InvalidOperationException("Unexpected chord model output shape.");
                        dimensions = new long[count];
                        GCHandle dimensionsHandle = GCHandle.Alloc(dimensions, GCHandleType.Pinned);
                        try
                        {
                            CheckStatus(native.GetDimensions(shapeInfo, dimensionsHandle.AddrOfPinnedObject(), (UIntPtr)count));
                        }
                        finally
                        {
                            dimensionsHandle.Free();
                        }
                    }
                    finally
                    {
                        native.ReleaseTensorTypeAndShapeInfo(shapeInfo);
                    }
                    if (dimensions[0] != 1 || dimensions[1] != frames || dimensions[2] != classes)
                        throw new InvalidOperationException("Unexpected chord model output dimensions.");
                    CheckStatus(native.GetTensorMutableData(value, out outputPtr));
                    int valueCount = frames * classes;
                    float[] values = new float[valueCount];
                    Marshal.Copy(outputPtr, values, 0, valueCount);
                    double[] target = sums[head];
                    for (int i = 0; i < valueCount; i++) target[i] += values[i];
                }
            }
            finally
            {
                if (outputValues != IntPtr.Zero)
                {
                    for (int i = 0; i < HeadCount; i++)
                    {
                        IntPtr value = Marshal.ReadIntPtr(outputValues, i * IntPtr.Size);
                        if (value != IntPtr.Zero) native.ReleaseValue(value);
                    }
                    Marshal.FreeHGlobal(outputValues);
                }
                if (inputValues != IntPtr.Zero) Marshal.FreeHGlobal(inputValues);
                if (inputValue != IntPtr.Zero) native.ReleaseValue(inputValue);
                shapeHandle.Free();
                dataHandle.Free();
            }
        }

        private static void EnsureNative()
        {
            if (nativeReady) return;
            lock (NativeLock)
            {
                if (nativeReady) return;
                if (IntPtr.Size != 8)
                    throw new PlatformNotSupportedException(AppLocale.Text("audio.analysis.x64.required",
                        "Chord analysis requires SpeakTab to run in x64 mode on Windows."));
                IntPtr onnx;
                try { onnx = AudioNativeLibrary.Load("onnxruntime.dll"); }
                catch (System.ComponentModel.Win32Exception ex)
                {
                    if (ex.NativeErrorCode == 193)
                        throw new PlatformNotSupportedException(AppLocale.Text("audio.analysis.x64.required",
                            "Chord analysis requires SpeakTab to run in x64 mode on Windows."));
                    if (ex.NativeErrorCode != 126 && ex.NativeErrorCode != 127) throw;
                    throw new InvalidOperationException(AppLocale.Text("audio.analysis.runtime.install",
                        "Chord analysis needs the Microsoft Visual C++ x64 Redistributable. Install or update it from https://aka.ms/vc14/vc_redist.x64.exe, restart SpeakTab, and open the recording again with Ctrl+O."));
                }
                IntPtr getApiBaseAddress = GetProcAddress(onnx, "OrtGetApiBase");
                if (getApiBaseAddress == IntPtr.Zero) throw new InvalidOperationException("The chord runtime entry point is missing.");
                OrtGetApiBaseDelegate getApiBase = (OrtGetApiBaseDelegate)Marshal.GetDelegateForFunctionPointer(
                    getApiBaseAddress, typeof(OrtGetApiBaseDelegate));
                IntPtr basePointer = getApiBase();
                if (basePointer == IntPtr.Zero) throw new InvalidOperationException("The chord runtime did not expose its API.");
                IntPtr getApiAddress = Marshal.ReadIntPtr(basePointer, 0);
                OrtGetApiDelegate getApi = (OrtGetApiDelegate)Marshal.GetDelegateForFunctionPointer(
                    getApiAddress, typeof(OrtGetApiDelegate));
                IntPtr apiPointer = getApi(24);
                if (apiPointer == IntPtr.Zero) throw new InvalidOperationException("The chord runtime API version is not supported.");
                NativeApi api = new NativeApi();
                api.CreateEnv = GetFunction<CreateEnvDelegate>(apiPointer, 3);
                api.CreateSessionFromArray = GetFunction<CreateSessionFromArrayDelegate>(apiPointer, 8);
                api.Run = GetFunction<RunDelegate>(apiPointer, 9);
                api.CreateSessionOptions = GetFunction<CreateSessionOptionsDelegate>(apiPointer, 10);
                api.SetSessionGraphOptimizationLevel = GetFunction<SetIntDelegate>(apiPointer, 23);
                api.SetIntraOpNumThreads = GetFunction<SetIntDelegate>(apiPointer, 24);
                api.SetInterOpNumThreads = GetFunction<SetIntDelegate>(apiPointer, 25);
                api.CreateRunOptions = GetFunction<CreateSessionOptionsDelegate>(apiPointer, 39);
                api.RunOptionsSetTerminate = GetFunction<SetTerminateDelegate>(apiPointer, 46);
                api.ReleaseRunOptions = GetFunction<ReleaseDelegate>(apiPointer, 97);
                api.CreateTensorWithDataAsOrtValue = GetFunction<CreateTensorDelegate>(apiPointer, 49);
                api.GetTensorMutableData = GetFunction<GetTensorMutableDataDelegate>(apiPointer, 51);
                api.GetDimensionsCount = GetFunction<GetDimensionsCountDelegate>(apiPointer, 61);
                api.GetDimensions = GetFunction<GetDimensionsDelegate>(apiPointer, 62);
                api.GetTensorTypeAndShape = GetFunction<GetTensorTypeAndShapeDelegate>(apiPointer, 65);
                api.CreateCpuMemoryInfo = GetFunction<CreateCpuMemoryInfoDelegate>(apiPointer, 69);
                api.ReleaseEnv = GetFunction<ReleaseDelegate>(apiPointer, 92);
                api.ReleaseStatus = GetFunction<ReleaseDelegate>(apiPointer, 93);
                api.ReleaseMemoryInfo = GetFunction<ReleaseDelegate>(apiPointer, 94);
                api.ReleaseSession = GetFunction<ReleaseDelegate>(apiPointer, 95);
                api.ReleaseValue = GetFunction<ReleaseDelegate>(apiPointer, 96);
                api.ReleaseTensorTypeAndShapeInfo = GetFunction<ReleaseDelegate>(apiPointer, 99);
                api.ReleaseSessionOptions = GetFunction<ReleaseDelegate>(apiPointer, 100);
                api.GetErrorMessage = GetFunction<GetErrorMessageDelegate>(apiPointer, 2);
                native = api;
                nativeReady = true;
            }
        }

        private static T GetFunction<T>(IntPtr apiPointer, int index) where T : class
        {
            IntPtr address = Marshal.ReadIntPtr(apiPointer, index * IntPtr.Size);
            return (T)(object)Marshal.GetDelegateForFunctionPointer(address, typeof(T));
        }

        private static void CheckStatus(IntPtr status)
        {
            if (status != IntPtr.Zero) throw StatusException(status);
        }

        private static Exception StatusException(IntPtr status)
        {
            string message = "ONNX Runtime error.";
            try
            {
                IntPtr pointer = native.GetErrorMessage(status);
                if (pointer != IntPtr.Zero)
                {
                    List<byte> bytes = new List<byte>();
                    for (int i = 0; i < 4096; i++)
                    {
                        byte value = Marshal.ReadByte(pointer, i);
                        if (value == 0) break;
                        bytes.Add(value);
                    }
                    if (bytes.Count > 0) message = Encoding.UTF8.GetString(bytes.ToArray());
                }
            }
            finally
            {
                native.ReleaseStatus(status);
            }
            return new InvalidOperationException(message);
        }

        private static IntPtr AllocUtf8(string value)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(value);
            IntPtr pointer = Marshal.AllocHGlobal(bytes.Length + 1);
            Marshal.Copy(bytes, 0, pointer, bytes.Length);
            Marshal.WriteByte(pointer, bytes.Length, 0);
            return pointer;
        }

        private static byte[] ReadGzipResource(string name)
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
            {
                if (stream == null) throw new InvalidOperationException("The chord model resource " + name + " is missing.");
                using (GZipStream gzip = new GZipStream(stream, CompressionMode.Decompress))
                using (MemoryStream output = new MemoryStream())
                {
                    byte[] buffer = new byte[65536];
                    int read;
                    while ((read = gzip.Read(buffer, 0, buffer.Length)) > 0)
                        output.Write(buffer, 0, read);
                    return output.ToArray();
                }
            }
        }

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Ansi)]
        private static extern IntPtr GetProcAddress(IntPtr module, string name);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr OrtGetApiBaseDelegate();

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr OrtGetApiDelegate(uint version);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr CreateEnvDelegate(int severity, IntPtr logId, out IntPtr env);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr CreateSessionOptionsDelegate(out IntPtr options);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr SetTerminateDelegate(IntPtr runOptions);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr SetIntDelegate(IntPtr target, int value);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr CreateSessionFromArrayDelegate(IntPtr env, IntPtr modelData, UIntPtr modelLength,
            IntPtr options, out IntPtr session);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr CreateCpuMemoryInfoDelegate(int allocatorType, int memoryType, out IntPtr info);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr CreateTensorDelegate(IntPtr info, IntPtr data, UIntPtr dataLength, IntPtr shape,
            UIntPtr shapeLength, int elementType, out IntPtr value);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr RunDelegate(IntPtr session, IntPtr runOptions, IntPtr inputNames, IntPtr inputs,
            UIntPtr inputCount, IntPtr outputNames, UIntPtr outputCount, IntPtr outputs);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr GetTensorMutableDataDelegate(IntPtr value, out IntPtr data);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr GetTensorTypeAndShapeDelegate(IntPtr value, out IntPtr info);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr GetDimensionsCountDelegate(IntPtr info, out UIntPtr count);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr GetDimensionsDelegate(IntPtr info, IntPtr dimensions, UIntPtr count);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr GetErrorMessageDelegate(IntPtr status);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate void ReleaseDelegate(IntPtr pointer);

        private sealed class NativeApi
        {
            public CreateEnvDelegate CreateEnv;
            public CreateSessionFromArrayDelegate CreateSessionFromArray;
            public RunDelegate Run;
            public CreateSessionOptionsDelegate CreateSessionOptions;
            public CreateSessionOptionsDelegate CreateRunOptions;
            public SetTerminateDelegate RunOptionsSetTerminate;
            public ReleaseDelegate ReleaseRunOptions;
            public SetIntDelegate SetSessionGraphOptimizationLevel;
            public SetIntDelegate SetIntraOpNumThreads;
            public SetIntDelegate SetInterOpNumThreads;
            public CreateTensorDelegate CreateTensorWithDataAsOrtValue;
            public GetTensorMutableDataDelegate GetTensorMutableData;
            public GetDimensionsCountDelegate GetDimensionsCount;
            public GetDimensionsDelegate GetDimensions;
            public GetTensorTypeAndShapeDelegate GetTensorTypeAndShape;
            public CreateCpuMemoryInfoDelegate CreateCpuMemoryInfo;
            public ReleaseDelegate ReleaseEnv;
            public ReleaseDelegate ReleaseStatus;
            public ReleaseDelegate ReleaseMemoryInfo;
            public ReleaseDelegate ReleaseSession;
            public ReleaseDelegate ReleaseValue;
            public ReleaseDelegate ReleaseTensorTypeAndShapeInfo;
            public ReleaseDelegate ReleaseSessionOptions;
            public GetErrorMessageDelegate GetErrorMessage;
        }
    }
}



