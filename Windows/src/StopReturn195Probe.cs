using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class StopReturn195Probe
{
    private static readonly BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindow(string className, string windowName);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindowEx(IntPtr parent, IntPtr childAfter, string className, string windowName);
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, uint message, IntPtr wParam, IntPtr lParam);

    private static object Field(object owner, string name)
    {
        return owner.GetType().GetField(name, Flags).GetValue(owner);
    }

    private static object Call(object owner, string name, params object[] args)
    {
        return owner.GetType().GetMethod(name, Flags).Invoke(owner, args);
    }

    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        Console.WriteLine("PASS " + description);
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            string folder = Path.Combine(Path.GetTempPath(), "stop-return-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, "synthetic-stop.txt");
            File.WriteAllText(path, "e|--0--2--|\nB|--1--3--|\nG|--------|\nD|--------|\nA|--------|\nE|--------|\n");
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.OpenPath(path);
                reader.Show();
                Application.DoEvents();
                var score = (Control)Field(reader, "eventList");
                var status = (TextBox)Field(reader, "statusBox");
                var list = (StableScoreList)score;
                Check(list.Items.Count > 0, "Synthetic reading has navigable notes");
                int selected = list.SelectedIndex;

                status.Focus();
                Call(reader, "OnStopClick", reader, EventArgs.Empty);
                Check(score.Focused && list.SelectedIndex == selected,
                    "Direct Stop returns to the same Reader note");
                Check(status.AccessibleRole != AccessibleRole.Alert && status.Text.Contains("Playback stopped"),
                    "Ordinary Stop leaves a reviewable status without a screen-reader alert");

                status.Focus();
                var playback = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                    .First(item => item.Text.Replace("&", "") == "Playback");
                playback.DropDownItems.OfType<ToolStripMenuItem>()
                    .First(item => item.Text.Replace("&", "") == "Stop").PerformClick();
                Check(score.Focused && list.SelectedIndex == selected,
                    "Playback menu Stop returns to the same Reader note");

                status.Focus();
                var escape = new KeyEventArgs(Keys.Escape);
                Call(reader, "OnReaderKeyDown", status, escape);
                Check(escape.SuppressKeyPress && score.Focused && list.SelectedIndex == selected,
                    "Escape Stop returns to the same Reader note");

                foreach(string phrase in new[] { "stop", "stop music" })
                {
                    status.Focus();
                    string response=(string)Call(reader,"HandleVoiceCommand",phrase);
                    Check(response=="Playback stopped."&&score.Focused&&list.SelectedIndex==selected,
                        "Voice command "+phrase+" returns to the same Reader note");
                }

                int pressedOkay = 0;
                DateTime start = DateTime.UtcNow;
                using (var closer = new System.Threading.Timer(delegate(object state)
                {
                    IntPtr dialog = FindWindow("#32770", "SpeakTab playback error");
                    if (dialog != IntPtr.Zero)
                    {
                        IntPtr okay = FindWindowEx(dialog, IntPtr.Zero, "Button", null);
                        if (okay != IntPtr.Zero)
                        {
                            Interlocked.Exchange(ref pressedOkay, 1);
                            SendMessage(okay, 0x00F5, IntPtr.Zero, IntPtr.Zero); // BM_CLICK
                        }
                    }
                    if ((DateTime.UtcNow - start).TotalSeconds > 8) Environment.Exit(3);
                }, null, 50, 50))
                {
                    status.Focus();
                    Call(reader, "ShowPlaybackError", "Synthetic playback error.");
                }
                Check(pressedOkay == 1 && score.Focused && list.SelectedIndex == selected &&
                      status.Text == "Synthetic playback error.",
                    "Playback error has an OK action and returns to the same Reader note");
                reader.Close();
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
    }
}
