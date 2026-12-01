using System;

// MeltySynth 2.4.1 targets .NET Standard 2.1. This compatibility surface lets
// its unchanged source compile against SpeakTab's .NET Framework 4.8 runtime.
namespace MeltySynth
{
    internal static class MathF
    {
        public const float PI = (float)Math.PI;
        public static float Abs(float value) { return Math.Abs(value); }
        public static float Cos(float value) { return (float)Math.Cos(value); }
        public static float Log10(float value) { return (float)Math.Log10(value); }
        public static float Pow(float x, float y) { return (float)Math.Pow(x, y); }
        public static float Sin(float value) { return (float)Math.Sin(value); }
        public static float Sqrt(float value) { return (float)Math.Sqrt(value); }
    }

    internal static class NetFrameworkMath
    {
        public static float Clamp(float value, float minimum, float maximum)
        {
            return Math.Min(maximum, Math.Max(minimum, value));
        }
    }
}
