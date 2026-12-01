using System;

namespace MeltySynth
{
    // SpeakTab's C# 5 compiler cannot name Span<T> safely. Keep that runtime
    // boundary inside the separately compiled synthesizer library.
    public static class NetFrameworkArrayRenderer
    {
        public static void Render(Synthesizer synthesizer, float[] left, float[] right)
        {
            if (synthesizer == null) throw new ArgumentNullException("synthesizer");
            if (left == null || right == null) throw new ArgumentNullException("output");
            synthesizer.Render(left, right);
        }
    }
}
