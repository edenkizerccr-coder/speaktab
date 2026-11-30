using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using AccessibleGuitarTabReader;

/// <summary>
/// Short original test phrase rendered with SpeakTab's already-licensed samples.
/// This is a listening comparison only; it is not part of the application build.
/// </summary>
internal static class EnhancedGuitarActualAB
{
    private static GuitarSound Note(int midi, int stringIndex, double start, double duration)
    {
        return new GuitarSound
        {
            Midi = midi, StringIndex = stringIndex, Start = start,
            Duration = duration, Gain = .75
        };
    }

    public static int Main(string[] args)
    {
        if (args.Length != 2) return 2;
        string readerAssembly = args[1];
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs request)
        {
            return request.Name.StartsWith("AccessibleGuitarTabReader-Windows-v10.14.0-handoff,",
                StringComparison.OrdinalIgnoreCase)
                ? Assembly.LoadFrom(readerAssembly) : null;
        };
        return Run(args[0]);
    }

    private static int Run(string outputFolder)
    {
        try
        {
            var plan = new GuitarPlaybackPlan { Duration = 4.0 };
            // Original exercise: two low-to-high plucks and two single notes.
            plan.Sounds.Add(Note(40, 5, .10, 1.20));
            plan.Sounds.Add(Note(47, 4, .13, 1.18));
            plan.Sounds.Add(Note(55, 2, .16, 1.15));
            plan.Sounds.Add(Note(59, 1, .19, 1.12));
            plan.Sounds.Add(Note(64, 0, .22, 1.10));
            plan.Sounds.Add(Note(48, 4, 1.55, 1.10));
            plan.Sounds.Add(Note(55, 2, 1.58, 1.08));
            plan.Sounds.Add(Note(60, 1, 1.61, 1.05));
            plan.Sounds.Add(Note(64, 0, 1.64, 1.02));
            plan.Sounds.Add(Note(67, 0, 2.85, .75));
            byte[] original = GuitarPlayback.Render(plan, CancellationToken.None);
            byte[] enhanced;
            if (!EnhancedGuitarRenderer.TryEnhance(original,
                plan.Sounds.Select(sound => sound.Start), CancellationToken.None,
                out enhanced)) throw new Exception("Enhanced renderer declined valid sample WAV.");
            Directory.CreateDirectory(outputFolder);
            File.WriteAllBytes(Path.Combine(outputFolder, "licensed-guitar-original.wav"), original);
            File.WriteAllBytes(Path.Combine(outputFolder, "licensed-guitar-enhanced.wav"), enhanced);
            Console.WriteLine("Created 4-second A/B using existing licensed guitar samples.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }
}
