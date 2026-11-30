using System;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class OpenShortcutProbe
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
    private const int KeyDown = 0x100, KeyChar = 0x102, Close = 0x10;
    private delegate bool EnumWindow(IntPtr window, IntPtr parameter);
    [DllImport("user32.dll")] private static extern bool EnumThreadWindows(uint thread, EnumWindow callback, IntPtr parameter);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr window, StringBuilder text, int length);
    [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);
    [StructLayout(LayoutKind.Sequential)]
    private struct QueuedMessage
    {
        public IntPtr Window;
        public uint Code;
        public IntPtr WParam, LParam;
        public uint Time;
        public int X, Y;
        public uint Private;
    }
    [DllImport("user32.dll")] private static extern bool PeekMessage(out QueuedMessage message, IntPtr window, uint minimum, uint maximum, uint remove);
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();

    private sealed class KeyListener : NativeWindow, IDisposable
    {
        public int CharacterCount;
        public KeyListener(IntPtr handle) { AssignHandle(handle); }
        protected override void WndProc(ref Message message)
        {
            if (message.Msg == KeyChar && message.WParam.ToInt32() == 15)
            {
                CharacterCount++;
                return;
            }
            base.WndProc(ref message);
        }
        public void Dispose() { ReleaseHandle(); }
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.Show();
                var source = (Control)typeof(ReaderForm).GetField("sourceBox", Instance).GetValue(reader);
                source.Focus();
                Application.DoEvents();
                CheckRoute(reader, source, false, Keys.Control | Keys.O, false);
                CheckRoute(reader, source, true, Keys.Control | Keys.O, false);
                CheckRoute(reader, source, true, Keys.Control | Keys.Shift | Keys.O, false);
                CheckRoute(reader, source, false, Keys.Control | Keys.Shift | Keys.O, true);
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }

    private static void CheckRoute(ReaderForm reader, Control source, bool inputFallback, Keys shortcut, bool directProcess)
    {
        bool inKeyHandler = true, opened = false, openedInsideKeyHandler = false, handled = false;
        var deadline = DateTime.UtcNow.AddSeconds(4);
        using (var listener = new KeyListener(source.Handle))
        using (var timer = new Timer { Interval = 40 })
        {
            timer.Tick += delegate
            {
                EnumThreadWindows(GetCurrentThreadId(), delegate(IntPtr window, IntPtr ignored)
                {
                    var title = new StringBuilder(100);
                    GetWindowText(window, title, title.Capacity);
                    if (title.ToString() != "Open") return true;
                    opened = true;
                    openedInsideKeyHandler = inKeyHandler;
                    timer.Stop();
                    PostMessage(window, Close, IntPtr.Zero, IntPtr.Zero);
                    return false;
                }, IntPtr.Zero);
            };
            timer.Start();
            try
            {
                var message = Message.Create(source.Handle, KeyDown, new IntPtr((int)Keys.O), IntPtr.Zero);
                if (inputFallback)
                {
                    // TranslateMessage queues the character before dispatching KeyDown.
                    PostMessage(source.Handle, KeyChar, new IntPtr(15), IntPtr.Zero);
                    var key = new KeyEventArgs(shortcut);
                    typeof(ReaderForm).GetMethod("OnReaderKeyDown", Instance).Invoke(reader, new object[] { source, key });
                    handled = key.SuppressKeyPress;
                    // WinForms discards queued character messages after KeyDown returns.
                    QueuedMessage discarded;
                    if (handled)
                        while (PeekMessage(out discarded, source.Handle, KeyChar, KeyChar, 1)) { }
                }
                else if (directProcess)
                {
                    handled = (bool)typeof(ReaderForm).GetMethod("ProcessCmdKey", Instance)
                        .Invoke(reader, new object[] { message, shortcut });
                }
                else
                {
                    var file = (ToolStripMenuItem)reader.MainMenuStrip.Items[0];
                    var open = file.DropDownItems.OfType<ToolStripMenuItem>().Single(item => item.ShortcutKeys == shortcut);
                    handled = (bool)typeof(ToolStripMenuItem).GetMethod("ProcessCmdKey", Instance)
                        .Invoke(open, new object[] { message, shortcut });
                }
            }
            finally { inKeyHandler = false; }
            while (!opened && DateTime.UtcNow < deadline)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
            }
            Console.WriteLine("{0} {1}: dialog opened inside key handler = {2}; pending control characters delivered = {3}.",
                shortcut, inputFallback ? "KeyDown fallback" : directProcess ? "reader command key" : "Command accelerator",
                openedInsideKeyHandler, listener.CharacterCount);
            if (!handled || !opened) throw new InvalidOperationException(
                "Ctrl+O did not open its native picker. Handled = " + handled + "; picker found = " + opened + ".");
            if (openedInsideKeyHandler || listener.CharacterCount != 0)
                throw new InvalidOperationException("The picker ran before Ctrl+O was fully processed.");
        }
    }
}
