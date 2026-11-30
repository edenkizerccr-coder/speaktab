using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

// Native-event regression for the prepopulated, immutable score-row design.
class SelectionAnnouncementProbe
{
    [DllImport("user32.dll",EntryPoint="PostMessageW")]
    static extern bool NativePostMessage(IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam);
    static bool PostMessage(IntPtr hwnd,uint message,IntPtr wParam,IntPtr lParam){if(message==0x100)ReaderProbeSetup.NeutralPostedKeyModifiers();return NativePostMessage(hwnd,message,wParam,lParam);}
    delegate void WinEventCallback(IntPtr hook, uint ev, IntPtr hwnd, int obj, int child, uint thread, uint time);
    [DllImport("user32.dll")]
    static extern IntPtr SetWinEventHook(uint min, uint max, IntPtr module, WinEventCallback callback, uint process, uint thread, uint flags);
    [DllImport("user32.dll")]
    static extern bool UnhookWinEvent(IntPtr hook);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int GetWindowText(IntPtr hwnd, StringBuilder text, int size);

    static WinEventCallback eventCallback;
    static readonly BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
    static object Get(object reader, string field) { return reader.GetType().GetField(field, F).GetValue(reader); }
    static object Call(object reader, string method, params object[] args) { return reader.GetType().GetMethod(method, F).Invoke(reader, args); }
    static void Check(bool ok, string description)
    {
        if (!ok) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }
    static void Right(StableScoreList list)
    {
        PostMessage(list.Handle, 0x100, new IntPtr((int)Keys.Right), IntPtr.Zero);
        PostMessage(list.Handle, 0x101, new IntPtr((int)Keys.Right), IntPtr.Zero);
        Application.DoEvents();
    }

    [STAThread]
    static int Main()
    {
        try
        {
            string folder = Path.GetFullPath("work/static-selection-announcement-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            string source = Path.Combine(folder, "new-reading.musicxml");
            string notes = "";
            for (int i = 0; i < 4; i++)
                notes += "<note><pitch><step>F</step><alter>1</alter><octave>4</octave></pitch><duration>1</duration><voice>1</voice><staff>1</staff></note>";
            string xml = "<score-partwise><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions></attributes>" + notes + "</measure></part></score-partwise>";
            File.WriteAllText(source, xml);
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.OpenPath(source);
                reader.Show();
                Application.DoEvents();
                var list = (StableScoreList)Get(reader, "eventList");
                var status = (TextBox)Get(reader, "statusBox");
                var detail = (TextBox)Get(reader, "detailBox");
                list.Focus(); Application.DoEvents();
                detail.Focus(); Application.DoEvents();
                list.Focus(); Application.DoEvents();

                var primaryRows = (Dictionary<int, int>)Get(reader, "staticFirstRow");
                Check(primaryRows.Count == 4 && list.Items.Count >= 4,
                    "Four genuine attacks have four prepopulated beat groups");
                var originalItems = ((ListView)list).Items.Cast<ListViewItem>().ToArray();
                var originalLabels = originalItems.Select(item => item.Text).ToArray();
                int nativeDetailEvents = 0, scoreNameChanges = 0, scoreUpdates = 0;
                int scoreCreates = 0, scoreDestroys = 0, scoreFocus = 0, scoreSelection = 0;
                eventCallback = (hook, ev, hwnd, obj, child, thread, time) =>
                {
                    if (hwnd == detail.Handle) nativeDetailEvents++;
                    if (hwnd != list.Handle) return;
                    if (ev == 0x8000) scoreCreates++;
                    if (ev == 0x8001) scoreDestroys++;
                    if (ev == 0x8005) scoreFocus++;
                    if (ev == 0x8006 || ev == 0x8007) scoreSelection++;
                    if (ev == 0x800C) scoreNameChanges++;
                    if (ev == 0x8004 || ev == 0x800A || ev == 0x800D || ev == 0x800E) scoreUpdates++;
                };
                IntPtr hookHandle = SetWinEventHook(0x8000, 0x8017, IntPtr.Zero,
                    eventCallback, (uint)System.Diagnostics.Process.GetCurrentProcess().Id, 0, 0);
                Check(hookHandle != IntPtr.Zero, "Native accessibility event observation is active");
                int detailChanges = 0;
                detail.TextChanged += (s, e) => detailChanges++;
                string listName = list.AccessibilityObject.Name;
                Check(listName == "Notes and chords", "List accessibility name stays independent of the beat");
                status.Text = "Explicit operation result";
                int statusChanges = 0, listFocusEvents = 0;
                status.TextChanged += (s, e) => statusChanges++;
                list.GotFocus += (s, e) => listFocusEvents++;

                for (int i = 1; i < 4; i++)
                {
                    Right(list);
                    Console.WriteLine("Arrow state: position="+Call(reader,"SelectedGlobalIndex")+" expected="+i+" focused="+list.Focused+" modifiers="+Control.ModifierKeys);
                    Check((int)Call(reader, "SelectedGlobalIndex") == i && list.Focused,
                        "One Right Arrow advances one genuine attack and retains score focus");
                    var horizontalRows=(Dictionary<int,int>)Get(reader,"staticStaffFirstRow");
                    Check(Object.ReferenceEquals(((ListView)list).Items[list.SelectedIndex], originalItems[horizontalRows[i]]),
                        "Right selects the original native row rather than recreating it");
                    string selectedText = list.SelectedItem.ToString();
                    Check(selectedText.Contains("F sharp4") &&
                        selectedText.IndexOf("F sharp4", StringComparison.Ordinal) ==
                        selectedText.LastIndexOf("F sharp4", StringComparison.Ordinal),
                        "Selected row contains its F-sharp phrase once");
                    Check(list.AccessibilityObject.Name == listName,
                        "Arrow movement does not change the list accessibility name");
                }

                UnhookWinEvent(hookHandle);
                Console.WriteLine("EVENTS create=" + scoreCreates + " destroy=" + scoreDestroys +
                    " focus=" + scoreFocus + " selection=" + scoreSelection +
                    " name=" + scoreNameChanges + " update=" + scoreUpdates +
                    " detail=" + nativeDetailEvents);
                Check(list.Items.Count == originalItems.Length &&
                    ((ListView)list).Items.Cast<ListViewItem>().SequenceEqual(originalItems) &&
                    ((ListView)list).Items.Cast<ListViewItem>().Select(item => item.Text).SequenceEqual(originalLabels),
                    "All native row identities and labels remain unchanged after navigation");
                Check(scoreCreates == 0 && scoreDestroys == 0,
                    "Horizontal movement produces no native row creation or destruction");
                Check(scoreNameChanges == 0,
                    "Horizontal movement produces no native row name changes");
                Check(scoreUpdates == 0,
                    "Horizontal movement produces no native row reorder, state, description, or value changes");
                Check(nativeDetailEvents == 0 && detailChanges == 0,
                    "Unfocused explanation emits no native or managed text changes");
                Check(detail.Text.Contains("F sharp4"),
                    "Complete current explanation remains available for copy and voice");
                detail.Focus();
                Application.DoEvents();
                var nativeText = new StringBuilder(4096);
                GetWindowText(detail.Handle, nativeText, nativeText.Capacity);
                Check(detail.Focused && nativeText.ToString() == detail.Text,
                    "Complete explanation is native text when focused for screen readers and Braille");
                Check(statusChanges == 0 && status.Text == "Explicit operation result",
                    "Arrow navigation does not echo the phrase into status");
                Check(listFocusEvents == 0,
                    "Arrow navigation does not re-focus the score control");
                Check(((BeatChart)Get(reader, "beatChart")).Beats.Count == 4,
                    "Four same-pitch events remain four separate source attacks");
            }
            Check(File.ReadAllText(source) == xml, "Original score file is unchanged");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }
}

