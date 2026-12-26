using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace AccessibleGuitarTabReader
{
    // WinMM owns each prepared header until reset/close or WHDR_DONE.
    internal sealed class LiveVoiceAudio : IDisposable
    {
        [StructLayout(LayoutKind.Sequential, Pack=2)] struct Format { public ushort tag, channels; public uint rate, bytes; public ushort align, bits, extra; }
        [StructLayout(LayoutKind.Sequential)] struct Header { public IntPtr data; public uint length, recorded; public UIntPtr user; public uint flags, loops; public IntPtr next; public UIntPtr reserved; }
        [StructLayout(LayoutKind.Sequential)] struct Position { public uint type, value, unused; }
        [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)] struct InputCaps { public ushort manufacturer, product; public uint version; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string name; public uint formats; public ushort channels, reserved; }
        [DllImport("winmm.dll")] static extern uint waveInGetNumDevs();
        [DllImport("winmm.dll",CharSet=CharSet.Unicode)] static extern uint waveInGetDevCaps(UIntPtr device,out InputCaps caps,uint size);
        [DllImport("winmm.dll")] static extern uint waveInOpen(out IntPtr handle, uint device, ref Format format, IntPtr callback, IntPtr instance, uint flags);
        [DllImport("winmm.dll")] static extern uint waveInPrepareHeader(IntPtr h, IntPtr p, uint n);
        [DllImport("winmm.dll")] static extern uint waveInUnprepareHeader(IntPtr h, IntPtr p, uint n);
        [DllImport("winmm.dll")] static extern uint waveInAddBuffer(IntPtr h, IntPtr p, uint n);
        [DllImport("winmm.dll")] static extern uint waveInStart(IntPtr h);
        [DllImport("winmm.dll")] static extern uint waveInReset(IntPtr h);
        [DllImport("winmm.dll")] static extern uint waveInClose(IntPtr h);
        [DllImport("winmm.dll")] static extern uint waveOutOpen(out IntPtr handle, uint device, ref Format format, IntPtr callback, IntPtr instance, uint flags);
        [DllImport("winmm.dll")] static extern uint waveOutPrepareHeader(IntPtr h, IntPtr p, uint n);
        [DllImport("winmm.dll")] static extern uint waveOutUnprepareHeader(IntPtr h, IntPtr p, uint n);
        [DllImport("winmm.dll")] static extern uint waveOutWrite(IntPtr h, IntPtr p, uint n);
        [DllImport("winmm.dll")] static extern uint waveOutPause(IntPtr h);
        [DllImport("winmm.dll")] static extern uint waveOutRestart(IntPtr h);
        [DllImport("winmm.dll")] static extern uint waveOutReset(IntPtr h);
        [DllImport("winmm.dll")] static extern uint waveOutClose(IntPtr h);
        [DllImport("winmm.dll")] static extern uint waveOutGetPosition(IntPtr h, ref Position p, uint n);
        sealed class Buffer
        {
            public IntPtr header, data;
            public Buffer(int length) { data=Marshal.AllocHGlobal(length); header=Marshal.AllocHGlobal((int)Size); Marshal.StructureToPtr(new Header{data=data,length=(uint)length},header,false); }
            public Header Read(){return (Header)Marshal.PtrToStructure(header,typeof(Header));}
            public void Free(){Marshal.FreeHGlobal(header);Marshal.FreeHGlobal(data);}
        }
        static readonly uint Size=(uint)Marshal.SizeOf(typeof(Header));
        readonly object gate=new object();
        readonly Format speakerFormat;

        public LiveVoiceAudio() : this(24000, 1) { }

        internal LiveVoiceAudio(uint rate, ushort channels)
        {
            speakerFormat = Pcm(rate);
            speakerFormat.channels = channels;
            speakerFormat.align = (ushort)(channels * 2);
            speakerFormat.bytes = rate * speakerFormat.align;
        }
        readonly AutoResetEvent inputSignal=new AutoResetEvent(false), outputSignal=new AutoResetEvent(false);
        readonly List<Buffer> input=new List<Buffer>(), output=new List<Buffer>();
        IntPtr inputHandle, outputHandle;
        CancellationTokenSource lifetime=new CancellationTokenSource();
        Task pump;
        bool disposed;
        bool outputPaused;
        int outputVolume = 100;
        long submitted;
        LiveMicrophonePcmConverter converter;
        public event Action<byte[]> Captured;
        public event Action<Exception> Failed;
        static Format Pcm(uint rate=24000){return new Format{tag=1,channels=1,rate=rate,bytes=rate*2,align=2,bits=16};}
        static void Check(uint result,string action){if(result!=0)throw new InvalidOperationException(action+" failed (Windows audio code "+result+"). Check the selected Windows audio device.");}
        public static string[] Microphones()
        {
            var names=new List<string>();for(uint i=0;i<waveInGetNumDevs();i++){InputCaps caps;uint result=waveInGetDevCaps(new UIntPtr(i),out caps,(uint)Marshal.SizeOf(typeof(InputCaps)));names.Add(result==0?caps.name:"Microphone "+(i+1));}return names.ToArray();
        }
        public void Open(bool microphone,int device=-1,bool speakers=true)
        {
            lock(gate)
            {
                if(speakers)EnsureSpeakers();
                if(microphone)
                {
                    uint result=32,rate=24000;
                    foreach(uint candidate in new uint[]{24000,48000,44100}){
                        rate=candidate;var inputFormat=Pcm(rate);
                        result=waveInOpen(out inputHandle,device<0?UInt32.MaxValue:(uint)device,ref inputFormat,inputSignal.SafeWaitHandle.DangerousGetHandle(),IntPtr.Zero,0x50000);
                        if(result!=32)break;
                    }
                    Check(result,"Opening microphone (24, 48 or 44.1 kHz mono)");
                    converter=new LiveMicrophonePcmConverter((int)rate);
                    for(int i=0;i<6;i++){var b=new Buffer((int)(rate/10*2));input.Add(b);Check(waveInPrepareHeader(inputHandle,b.header,Size),"Preparing microphone");Check(waveInAddBuffer(inputHandle,b.header,Size),"Queuing microphone");}
                    Check(waveInStart(inputHandle),"Starting microphone");
                }
                pump=Task.Run((Action)Pump);
            }
        }
        void Pump()
        {
            try
            {
                while(!lifetime.IsCancellationRequested)
                {
                    WaitHandle.WaitAny(new WaitHandle[]{inputSignal,outputSignal,lifetime.Token.WaitHandle},100);
                    var captured=new List<byte[]>();
                    lock(gate)
                    {
                        if(disposed)return;
                        foreach(var b in input)
                        {
                            var h=b.Read();if((h.flags&1)==0)continue;
                            if(h.recorded>0){var data=new byte[h.recorded];Marshal.Copy(h.data,data,0,data.Length);var pcm=converter.Convert(data);if(pcm.Length>0)captured.Add(pcm);}
                            Check(waveInAddBuffer(inputHandle,b.header,Size),"Continuing microphone");
                        }
                        ReclaimOutput();
                    }
                    foreach(var data in captured){var handler=Captured;if(handler!=null)handler(data);}
                }
            }
            catch(Exception e){if(!lifetime.IsCancellationRequested){var handler=Failed;if(handler!=null)handler(e);}}
        }
        void EnsureSpeakers()
        {
            if(outputHandle!=IntPtr.Zero)return;
            var format=speakerFormat;Check(waveOutOpen(out outputHandle,UInt32.MaxValue,ref format,outputSignal.SafeWaitHandle.DangerousGetHandle(),IntPtr.Zero,0x50000),"Opening speakers");
            if (outputPaused) Check(waveOutPause(outputHandle), "Pausing playback");
        }

        internal void SetOutputPaused(bool paused)
        {
            lock (gate)
            {
                if (disposed || outputPaused == paused) return;
                if (outputHandle != IntPtr.Zero)
                    Check(paused ? waveOutPause(outputHandle) : waveOutRestart(outputHandle),
                        paused ? "Pausing playback" : "Resuming playback");
                outputPaused = paused;
            }
        }
        internal void SetOutputVolume(int percent)
        {
            if (percent < 0) percent = 0;
            if (percent > 100) percent = 100;
            lock (gate) { outputVolume = percent; }
        }
        static byte[] ScalePcm16(byte[] pcm, int percent)
        {
            byte[] result = new byte[pcm.Length];
            int length = pcm.Length & ~1;
            for (int i = 0; i < length; i += 2)
            {
                short sample = (short)(pcm[i] | (pcm[i + 1] << 8));
                int scaled = (sample * percent) / 100;
                if (scaled > 32767) scaled = 32767;
                else if (scaled < -32768) scaled = -32768;
                result[i] = (byte)(scaled & 0xFF);
                result[i + 1] = (byte)((scaled >> 8) & 0xFF);
            }
            if ((pcm.Length & 1) != 0) result[pcm.Length - 1] = pcm[pcm.Length - 1];
            return result;
        }
        void ReclaimOutput()
        {
            for(int i=output.Count-1;i>=0;i--)if((output[i].Read().flags&1)!=0){var b=output[i];Check(waveOutUnprepareHeader(outputHandle,b.header,Size),"Releasing played audio");b.Free();output.RemoveAt(i);}
        }
        public void Write(byte[] pcm)
        {
            if(pcm==null || pcm.Length==0)return;
            lock(gate)
            {
                if(disposed) return;
                EnsureSpeakers();
                ReclaimOutput();
                // Bound queued playback so a broken stream cannot grow memory indefinitely.
                if(submitted-PlayedBytes()>speakerFormat.bytes*120)throw new InvalidOperationException("Live voice playback fell too far behind. Stop and restart conversation.");
                byte[] data = outputVolume == 100 ? pcm : ScalePcm16(pcm, outputVolume);
                var b=new Buffer(data.Length);Marshal.Copy(data,0,b.data,data.Length);
                try{Check(waveOutPrepareHeader(outputHandle,b.header,Size),"Preparing live speech");output.Add(b);Check(waveOutWrite(outputHandle,b.header,Size),"Playing live speech");submitted+=data.Length;}
                catch{if(!output.Contains(b))b.Free();throw;}
            }
        }
        long PlayedBytes(){var p=new Position{type=4};if(outputHandle==IntPtr.Zero)return 0;Check(waveOutGetPosition(outputHandle,ref p,12),"Checking live playback");if(p.type==4)return p.value;if(p.type==2)return (long)p.value*speakerFormat.align;if(p.type==1)return (long)p.value*speakerFormat.bytes/1000;throw new InvalidOperationException("Windows returned an unsupported audio position format.");}
        public int PlayedMilliseconds {get{lock(gate){return (int)(Math.Min(submitted,PlayedBytes())*1000/speakerFormat.bytes);}}}
        public int SubmittedMilliseconds {get{lock(gate){return (int)(submitted*1000/speakerFormat.bytes);}}}
        public bool Playing {get{lock(gate){return !disposed && submitted>PlayedBytes();}}}
        public void Clear()
        {
            lock(gate){if(disposed || outputHandle==IntPtr.Zero)return;Check(waveOutReset(outputHandle),"Stopping live speech");ReclaimOutput();submitted=0;}
        }
        public void Dispose()
        {
            lock(gate)
            {
                if(disposed)return;disposed=true;lifetime.Cancel();
                if(inputHandle!=IntPtr.Zero){waveInReset(inputHandle);foreach(var b in input){waveInUnprepareHeader(inputHandle,b.header,Size);b.Free();}input.Clear();waveInClose(inputHandle);inputHandle=IntPtr.Zero;}
                if(outputHandle!=IntPtr.Zero){waveOutReset(outputHandle);foreach(var b in output){waveOutUnprepareHeader(outputHandle,b.header,Size);b.Free();}output.Clear();waveOutClose(outputHandle);outputHandle=IntPtr.Zero;}
            }
            // The pump can be invoking Failed on its own thread. Never join it here.
            if(pump!=null)pump.ContinueWith(t=>{inputSignal.Dispose();outputSignal.Dispose();lifetime.Dispose();});
            else {inputSignal.Dispose();outputSignal.Dispose();lifetime.Dispose();}
        }
    }
}
