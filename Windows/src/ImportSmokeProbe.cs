using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class ImportSmokeProbe
{
    [STAThread]
    private static int Main(string[] args)
    {
        AppDomain.CurrentDomain.AssemblyResolve += ResolveEmbedded;
        if (GuitarProImportWorker.IsWorkerCommand(args))
        {
            GuitarProImportWorker.Run(args[1], args[2]);
            return 0;
        }
        if (PdfImportWorker.IsWorkerCommand(args))
        {
            PdfImportWorker.Run(args[1], args[2]);
            return 0;
        }
        if (args.Length > 1 || (args.Length == 1 && !File.Exists(args[0]))) return 2;
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using (ReaderForm form = ReaderProbeSetup.Create())
        {
            BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            if (args.Length == 1) form.OpenPath(args[0]);
            else typeof(ReaderForm).GetMethod("LoadDreams", flags).Invoke(form, null);
            StableScoreList list = (StableScoreList)typeof(ReaderForm).GetField("eventList", flags).GetValue(form);
            BeatChart chart = (BeatChart)typeof(ReaderForm).GetField("beatChart", flags).GetValue(form);
            TabDocument tab = (TabDocument)typeof(ReaderForm).GetField("document", flags).GetValue(form);
            TextBox savedFileBox = (TextBox)typeof(ReaderForm).GetField("savedFileBox", flags).GetValue(form);
            IntPtr formHandle = form.Handle;
            IntPtr listHandle = list.Handle;
            Console.WriteLine("File=" + (args.Length == 1 ? Path.GetFileName(args[0]) : "built-in Dreams"));
            Console.WriteLine("Kind=" + (chart != null ? "chord-beat-chart" : tab != null ? "fret-tab" : "none"));
            if (tab != null) Console.WriteLine("Title=" + tab.Title);
            Console.WriteLine("Items=" + list.Items.Count);
            Console.WriteLine("ListAccessibleName=" + list.AccessibleName);
            Console.WriteLine("ListAccessibleRole=" + list.AccessibleRole);
            Console.WriteLine("ListAccessibleDescription=" + list.AccessibleDescription);
            Console.WriteLine("SavedPathAccessibleName=" + savedFileBox.AccessibleName);
            Console.WriteLine("ListAccessibilityChildCount=" + list.AccessibilityObject.GetChildCount());
            if (list.Items.Count > 0 && list.AccessibilityObject.GetChildCount() > 0)
                Console.WriteLine("FirstAccessibleItem=" + list.AccessibilityObject.GetChild(0).Name);
            if (args.Length == 1)
            {
                Console.WriteLine("SavedPath=" + savedFileBox.Text);
                Console.WriteLine("SavedExists=" + File.Exists(savedFileBox.Text));
                if (!File.Exists(savedFileBox.Text)) return 3;
                string saved = File.ReadAllText(savedFileBox.Text);
                if (saved.Length < 50 || !saved.Contains("reader's explanations")) return 4;
            }
            Console.WriteLine("First=" + (list.Items.Count > 0 ? list.Items[0] : ""));
            if (chart != null)
            {
                int cues = 0;
                int firstGCue = -1;
                for (int i = 0; i < chart.Beats.Count; i++)
                {
                    BeatStep step = chart.Beats[i];
                    if (!String.IsNullOrWhiteSpace(step.LyricCue)) cues++;
                    if (firstGCue < 0 && step.ChordName == "G" &&
                        !String.IsNullOrWhiteSpace(step.LyricCue)) firstGCue = i;
                }
                Console.WriteLine("LyricCues=" + cues);
                Console.WriteLine("TimingInferred=" + chart.TimingIsInferred);
                if (firstGCue >= 0)
                    Console.WriteLine("FirstGCue=" + chart.Beats[firstGCue].SpokenText);
            }
            return list.Items.Count > 0 ? 0 : 1;
        }
    }

    private static Assembly ResolveEmbedded(object sender, ResolveEventArgs args)
    {
        string name = new AssemblyName(args.Name).Name;
        string resourceName = "Embedded." + name + ".dll";
        using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
        {
            if (stream == null) return null;
            byte[] bytes = new byte[stream.Length];
            int offset = 0;
            while (offset < bytes.Length)
            {
                int count = stream.Read(bytes, offset, bytes.Length - offset);
                if (count == 0) throw new EndOfStreamException(resourceName);
                offset += count;
            }
            return Assembly.Load(bytes);
        }
    }
}
