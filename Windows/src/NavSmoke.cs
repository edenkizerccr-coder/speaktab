using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class NavSmoke
{
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            MethodInfo resolver = typeof(Program).GetMethod("ResolveEmbeddedAssembly",
                BindingFlags.Static | BindingFlags.NonPublic);
            AppDomain.CurrentDomain.AssemblyResolve +=
                (ResolveEventHandler)Delegate.CreateDelegate(typeof(ResolveEventHandler), resolver);
            if (PdfImportWorker.IsWorkerCommand(args))
            {
                PdfImportWorker.Run(args[1], args[2]);
                return 0;
            }
            if (GuitarProImportWorker.IsWorkerCommand(args))
            {
                int part = 0;
                if (args.Length == 4) Int32.TryParse(args[3], out part);
                GuitarProImportWorker.Run(args[1], args[2], part);
                return 0;
            }
            using (ReaderForm form = new ReaderForm())
            {
                List<ChordMeasure> measures = new List<ChordMeasure>();
                measures.Add(new ChordMeasure { ChordName = "G" });
                measures.Add(new ChordMeasure { ChordName = "Am" });
                measures.Add(new ChordMeasure { ChordName = "G" });
                BeatChart chart = BeatChart.FromMeasures("Navigation test", measures);
                Call(form, "DisplayBeatChart", chart, null, false);
                StableScoreList positions = (StableScoreList)Field(form, "eventList");
                var measuresInReader = (System.Collections.IList)Field(form, "measureChoices");
                Check(measuresInReader.Count == 3, "three measures");
                Check(positions.Items.Count == chart.Beats.Count,
                      "score list includes every beat (visible " +
                      positions.Items.Count + ", total " + chart.Beats.Count + ")");
                Check(positions.Items[0].ToString().Contains("Measure 1, beat 1"),
                      "first score row names its measure and beat");
                Call(form, "GoToAdjacentMeasure", 1);
                Check((int)Field(form, "selectedMeasureIndex") == 1, "next measure chosen");
                Check((int)Call(form, "SelectedGlobalIndex") == 4, "measure two starts at score index four");
                Call(form, "GoToAdjacentPosition", -1);
                Check((int)Field(form, "selectedMeasureIndex") == 0 && (int)Call(form, "SelectedGlobalIndex") == 3,
                      "left crosses to preceding measure");
                Call(form, "GoToGlobalPosition", 11, false);
                Check((int)Field(form, "selectedMeasureIndex") == 2 && (int)Call(form, "SelectedGlobalIndex") == 11,
                      "last score position selects last measure and beat");
                string grouped = (string)Call(form, "BuildDescriptionText");
                Check(grouped.IndexOf("## M1", StringComparison.Ordinal) >= 0 &&
                      grouped.IndexOf("## M2", StringComparison.Ordinal) >= 0,
                      "description export is grouped by measure");

                BeatChart repeated = new BeatChart();
                foreach (int number in new int[] { 1, 2, 1 })
                    repeated.Beats.Add(new BeatStep { Bar = number, Beat = 1,
                        SpokenText = "Play a note.", Detail = "Play a note." });
                Call(form, "DisplayBeatChart", repeated, null, false);
                Check(measuresInReader.Count == 3, "repeated measure numbers stay separate");
                Call(form, "GoToGlobalPosition", 2, false);
                Check((int)Field(form, "selectedMeasureIndex") == 2 && (int)Call(form, "SelectedGlobalIndex") == 2,
                      "later repeated measure maps to its own stop");

                string tab = "e|--0--|--1--|\nB|--1--|--1--|\nG|--0--|--2--|\nD|--2--|--3--|\nA|--3--|--3--|\nE|-----|-----|";
                TabDocument document = TabParser.Parse(tab);
                Field(form, "beatChart", null);
                Field(form, "document", document);
                Call(form, "RefreshEventNames");
                Check(measuresInReader.Count == 2, "text tab has two measure choices");
                Check(positions.Items.Count > 0, "text tab first measure has positions");
                Call(form, "GoToAdjacentMeasure", 1);
                Check((int)Field(form, "selectedMeasureIndex") == 1 && positions.Items.Count > 0,
                      "text tab next measure populated");

                GuitarProSong sample = new GuitarProSong { Title = "Navigation practice", Format = "Synthetic score" };
                GuitarProTrack sampleTrack = new GuitarProTrack { Number = 1, Name = "Guitar",
                    IsStringed = true, StringCount = 6, Tuning = new[] { 64, 59, 55, 50, 45, 40 } };
                for (int bar = 1; bar <= 3; bar++)
                {
                    GuitarProMeasure measure = new GuitarProMeasure { Number = bar,
                        Numerator = 4, Denominator = 4 };
                    GuitarProBeat beat = new GuitarProBeat { Number = 1, VoiceNumber = 1,
                        StartTicks = (bar - 1) * 3840, DurationTicks = 960, BeatPosition = 1 };
                    beat.Notes.Add(new GuitarProNote { StringNumber = 1, Fret = bar - 1,
                        MidiPitch = 64 + bar - 1 });
                    measure.Beats.Add(beat);
                    sampleTrack.Measures.Add(measure);
                }
                sample.Tracks.Add(sampleTrack);
                BeatChart sampleChart;
                string sampleError;
                Check(GuitarProLoader.ConvertToChart(sample, 1, out sampleChart, out sampleError),
                      "synthetic Guitar Pro model converted: " + sampleError);
                Call(form, "DisplayBeatChart", sampleChart, null, false);
                Check(measuresInReader.Count == 3, "synthetic score has three measure choices");
                Check(positions.Items.Count >= sampleChart.Beats.Count,
                      "synthetic score has readable rows for its beats");
                Check(form.Text.IndexOf("Navigation practice", StringComparison.OrdinalIgnoreCase) >= 0,
                      "synthetic score title is in window");

                string pdf = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","fixtures","optional-fingerstyle.pdf");
                if (File.Exists(pdf))
                {
                    MethodInfo readFile = typeof(ReaderForm).GetMethod("ReadFilePart",
                        BindingFlags.Static | BindingFlags.NonPublic);
                    object result = readFile.Invoke(null, new object[] { pdf, 1 });
                    FieldInfo chartField = result.GetType().GetField("Chart",
                        BindingFlags.Instance | BindingFlags.Public);
                    FieldInfo errorField = result.GetType().GetField("Error",
                        BindingFlags.Instance | BindingFlags.Public);
                    BeatChart picked = (BeatChart)chartField.GetValue(result);
                    Check(picked != null, "picking PDF imported: " + errorField.GetValue(result));
                    Check(picked.Beats.Count > 500, "picking PDF has many positions");
                    Call(form, "DisplayBeatChart", picked, pdf, false);
                    Check(measuresInReader.Count > 50, "picking PDF has measure choices");
                    Check(positions.Items.Count < picked.Beats.Count,
                          "PDF list shows only one measure");
                    Console.WriteLine("Picking PDF integration passed: " + picked.Beats.Count +
                        " positions; " + measuresInReader.Count + " measure choices.");
                }
                string chordPdf = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    "..", "fixtures", "original-diagram-lyric-chart.pdf");
                if (File.Exists(chordPdf))
                {
                    MethodInfo readFile = typeof(ReaderForm).GetMethod("ReadFile",
                        BindingFlags.Static | BindingFlags.NonPublic);
                    object result = readFile.Invoke(null, new object[] { chordPdf });
                    FieldInfo textField = result.GetType().GetField("Text",
                        BindingFlags.Instance | BindingFlags.Public);
                    FieldInfo errorField = result.GetType().GetField("Error",
                        BindingFlags.Instance | BindingFlags.Public);
                    string extracted = (string)textField.GetValue(result);
                    Check(!String.IsNullOrWhiteSpace(extracted),
                          "chord PDF falls back to text: " + errorField.GetValue(result));
                    Console.WriteLine("Chord PDF fallback passed: " + extracted.Length +
                        " extracted characters.");
                }
                Console.WriteLine("Navigation smoke passed: measure selection, cross-measure position, score index mapping, text tab, synthetic score.");
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    private static object Call(object target, string name, params object[] args)
    {
        MethodInfo method = target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
        if (method == null) throw new Exception("Missing method: " + name);
        try { return method.Invoke(target, args); }
        catch (TargetInvocationException ex) { throw ex.InnerException; }
    }

    private static object Field(object target, string name)
    {
        FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        if (field == null) throw new Exception("Missing field: " + name);
        return field.GetValue(target);
    }

    private static void Field(object target, string name, object value)
    {
        FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        if (field == null) throw new Exception("Missing field: " + name);
        field.SetValue(target, value);
    }

    private static void Check(bool okay, string message)
    {
        if (!okay) throw new Exception("Failed: " + message);
    }
}
