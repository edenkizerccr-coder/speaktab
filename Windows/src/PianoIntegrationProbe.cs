using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using AccessibleGuitarTabReader;

internal static class PianoIntegrationProbe
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
    private static string Hash(byte[] bytes)
    {
        using (var digest = SHA256.Create())
            return BitConverter.ToString(digest.ComputeHash(bytes)).Replace("-", "");
    }
    private static BeatChart Score(string instrument, int stringIndex)
    {
        var chart = new BeatChart {
            SelectedPartName = instrument,
            SourceInstrumentName = instrument,
            PlaybackEndQuarter = 1
        };
        var beat = new BeatStep { Bar = 1, Beat = 1, PlaybackQuarter = 0 };
        beat.PlaybackNotes.Add(new PlaybackNote {
            Midi = 60, StringIndex = stringIndex, Duration = 1
        });
        chart.Beats.Add(beat);
        return chart;
    }
    private static byte[] Route(BeatChart chart)
    {
        var plan = GuitarPlayback.Plan(chart, null, chart.OpenMidiNotes, 0, 1, 120, false);
        Check(plan.Sounds.Count == 1 && plan.Sounds[0].Midi == 60, "Playback plan changed");
        return StaffNotation.Instrument(chart) == "Piano/keyboard"
            ? PianoPlayback.Render(plan, CancellationToken.None)
            : GuitarPlayback.Render(plan, CancellationToken.None);
    }
    public static void Main()
    {
        var assembly = typeof(PianoPlayback).Assembly;
        var names = assembly.GetManifestResourceNames();
        Check(names.Contains("PianoSamples"), "Embedded piano bank missing");
        Check(names.Contains("GuitarSamples"), "Embedded guitar bank missing");
        byte[] asset;
        using (var stream = assembly.GetManifestResourceStream("PianoSamples"))
        using (var memory = new MemoryStream())
        {
            stream.CopyTo(memory);
            asset = memory.ToArray();
        }
        Check(Hash(asset) == "C2AD8119A5BBA5F87DAC0D61FD837164019FF3B58168F563A96C6E52E0DFCDDF",
            "Embedded piano bank does not match reviewed asset");
        var piano = Score("Acoustic Grand Piano", -1);
        var guitar = Score("Acoustic Guitar", 0);
        Check(StaffNotation.Instrument(piano) == "Piano/keyboard", "Piano classification");
        Check(StaffNotation.Instrument(guitar) == "Guitar", "Guitar classification");
        var pianoWave = Route(piano);
        var guitarWave = Route(guitar);
        Check(pianoWave.Length == guitarWave.Length && pianoWave.Length > 44, "WAV output length");
        Check(Hash(pianoWave) != Hash(guitarWave), "Piano fell through to guitar sound");
        Console.WriteLine("PASS embedded PianoSamples SHA256 " + Hash(asset));
        Console.WriteLine("PASS piano score WAV " + pianoWave.Length + " bytes SHA256 " + Hash(pianoWave));
        Console.WriteLine("PASS guitar score WAV " + guitarWave.Length + " bytes SHA256 " + Hash(guitarWave));
    }
}

