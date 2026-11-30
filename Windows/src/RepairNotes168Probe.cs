using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class RepairNotes168Probe
{
    private static void Check(bool condition, string label)
    {
        if (!condition) throw new Exception(label);
        Console.WriteLine("PASS: " + label);
    }

    private static string Find(Type type, string score, string linked,
        string saved, string imported, out string problem)
    {
        var method = type.GetMethod("Find", BindingFlags.Static | BindingFlags.NonPublic);
        object[] values = { score, linked, saved, imported, null };
        string result = (string)method.Invoke(null, values);
        problem = (string)values[4];
        return result;
    }

    private static void ObserveDialog(Action open, string expectedNotes, bool asyncOpen)
    {
        bool seen = false;
        Exception failure = null;
        using (var timer = new System.Windows.Forms.Timer { Interval = 40 })
        {
            timer.Tick += delegate
            {
                Form dialog = Application.OpenForms.Cast<Form>().LastOrDefault(form =>
                    form.Modal && form.Text == "Review repair notes");
                if (dialog == null) return;
                seen = true;
                try
                {
                    TextBox body = dialog.Controls.OfType<TextBox>().Single();
                    Check(body.Text == expectedNotes && body.ReadOnly,
                        "Opened repair-notes dialog shows the exact saved text");
                    dialog.Controls.OfType<Button>().Single().PerformClick();
                }
                catch (Exception error) { failure = error; dialog.DialogResult = DialogResult.Cancel; }
                timer.Stop();
            };
            timer.Start();
            open();
            if (asyncOpen)
                for (int count = 0; count < 250 && !seen && failure == null; count++)
                { Application.DoEvents(); Thread.Sleep(20); }
            timer.Stop();
        }
        if (failure != null) throw failure;
        Check(seen, asyncOpen
            ? "Opening a repaired score shows its notes automatically"
            : "Review repair notes menu reopens notes after Close");
    }

    [STAThread]
    private static int Main()
    {
        string folder = Path.Combine(Path.GetTempPath(), "speaktab-repair-notes-" + Guid.NewGuid().ToString("N"));
        try
        {
            Application.EnableVisualStyles();
            Directory.CreateDirectory(folder);
            string score = Path.Combine(folder, "repaired.musicxml");
            string sidecar = score + ".repair-notice.txt";
            string ack = sidecar + ".ack";
            string note = "PROVISIONAL READING. Measure 2 needs review.\r\nMissing or uncertain ranges: measure 2.";
            File.WriteAllText(sidecar, note);
            File.WriteAllText(ack, "Acknowledged by an older version");

            var assembly = typeof(ReaderForm).Assembly;
            Type source = assembly.GetType("AccessibleGuitarTabReader.RepairNotes168", true);
            string problem;
            Check(Find(source, score, null, null, null, out problem) == note && problem.Length == 0,
                "Exact saved repair notes remain available despite a legacy acknowledgement file");

            Type dialogType = assembly.GetType("AccessibleGuitarTabReader.RepairNotesReviewDialog", true);
            using (var dialog = (Form)Activator.CreateInstance(dialogType,
                BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { note }, null))
            {
                TextBox body = dialog.Controls.OfType<TextBox>().Single();
                Button close = dialog.Controls.OfType<Button>().Single();
                Check(body.ReadOnly && body.TabStop && body.AccessibleName == "Repair notes" && body.Text == note,
                    "Repair notes are complete read-only screen-reader text");
                Check(close.Text.Contains("Close") && dialog.CancelButton == close &&
                    !dialog.Controls.OfType<Button>().Any(button => button.Text.Contains("cknowledge")),
                    "Dialog has Close and no acknowledge or dismiss action");
                dialog.Show(); Application.DoEvents();
                Check(dialog.ActiveControl == body, "Repair notes receive initial keyboard focus");
                Type escapeType = assembly.GetType("AccessibleGuitarTabReader.EscapeDialog", true);
                MethodInfo escape = escapeType.GetMethod("ProcessCmdKey", BindingFlags.Instance | BindingFlags.NonPublic);
                object[] arguments = { Message.Create(IntPtr.Zero, 0, IntPtr.Zero, IntPtr.Zero), Keys.Escape };
                Check((bool)escape.Invoke(dialog, arguments) && dialog.DialogResult == DialogResult.Cancel && !dialog.Visible,
                    "Escape closes the repair notes dialog");
            }
            Check(File.ReadAllText(sidecar) == note && File.Exists(ack),
                "Closing the dialog neither changes notes nor writes or removes acknowledgement state");

            string xml = "<score-partwise version='4.0'><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes><note><pitch><step>C</step><octave>4</octave></pitch><duration>1</duration><type>quarter</type></note></measure></part></score-partwise>";
            File.WriteAllText(score, xml);
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.Show(); Application.DoEvents();
                ObserveDialog(() => reader.OpenPath(score), note, true);
                ToolStripMenuItem fileMenu = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                    .Single(item => item.Text.Replace("&", "") == "File");
                ToolStripMenuItem repairGroup = fileMenu.DropDownItems.OfType<ToolStripMenuItem>()
                    .Single(item => item.Text.Replace("&", "").StartsWith("PDF and score repair"));
                ToolStripMenuItem review = repairGroup.DropDownItems.OfType<ToolStripMenuItem>()
                    .Single(item => item.Text.Replace("&", "").StartsWith("Review repair notes"));
                ObserveDialog(() => review.PerformClick(), note, false);
            }
            Check(File.ReadAllText(sidecar) == note && File.Exists(ack),
                "Automatic viewing and reopening leave the repair notes unchanged");

            File.Delete(sidecar);
            Check(Find(source, score, null, note, null, out problem) == note,
                "Saved Text reading can restore its embedded repair notes without a sidecar");
            Check(Find(source, score, null, null,
                "Import coverage.\r\n" + note, out problem) == note,
                "MusicXML embedded repair notice is available after another import message");
            Check(Find(source, score, null, null, "Ordinary import summary.", out problem) == String.Empty,
                "Unrelated music does not trigger a repair-notes dialog");
            Console.WriteLine("Repair notes checks passed.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
        finally
        {
            try
            {
                foreach (string path in Directory.GetFiles(folder)) File.Delete(path);
                Directory.Delete(folder);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
