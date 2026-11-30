using System;
using System.Collections.Generic;
namespace AccessibleGuitarTabReader {
    // Keep a fractional position and the boundary sample across WinMM buffers.
    public sealed class LiveMicrophonePcmConverter {
        readonly int rate;readonly List<short> samples=new List<short>();long position;
        public LiveMicrophonePcmConverter(int rate){if(rate!=24000&&rate!=48000&&rate!=44100)throw new ArgumentOutOfRangeException("rate");this.rate=rate;}
        public byte[] Convert(byte[] pcm){
            if(pcm==null || pcm.Length%2!=0)throw new ArgumentException("Expected complete mono PCM16 samples.");
            if(rate==24000)return (byte[])pcm.Clone();
            for(int i=0;i<pcm.Length;i+=2)samples.Add((short)(pcm[i]|pcm[i+1]<<8));
            var output=new List<byte>();
            while(position+24000<(long)samples.Count*24000){int index=(int)(position/24000);double fraction=(position%24000)/24000.0;short value=(short)Math.Round(samples[index]+(samples[index+1]-samples[index])*fraction);output.Add((byte)(value&255));output.Add((byte)((value>>8)&255));position+=rate;}
            int remove=Math.Min((int)(position/24000),samples.Count);if(remove>0){samples.RemoveRange(0,remove);position-=(long)remove*24000;}
            return output.ToArray();
        }
    }
}
