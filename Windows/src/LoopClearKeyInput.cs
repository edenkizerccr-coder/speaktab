using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public partial class ReaderForm
    {
        private const Keys ClearLoopKey = Keys.Control | Keys.Shift | Keys.D0;
        private const int RawInputMessage = 0x00FF;
        private const uint ReadInputPacket = 0x10000003;
        private const uint KeyboardInput = 1;
        private const ushort KeyBreak = 1;
        private static readonly uint RawHeaderSize = (uint)Marshal.SizeOf(typeof(RawInputHeader));
        private static readonly uint RawPacketSize = (uint)Marshal.SizeOf(typeof(RawKeyboardPacket));

        private ToolStripMenuItem clearLoopMenu;
        private bool rawZeroDown, rawClearPending, legacyClearDuringPress;
        private int? lastLegacyClearMessageTime;

        [StructLayout(LayoutKind.Sequential)]
        private struct RawInputDevice
        {
            public ushort UsagePage, Usage;
            public uint Flags;
            public IntPtr Window;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RawInputHeader
        {
            public uint Type, Size;
            public IntPtr Device, Param;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RawKeyboardPacket
        {
            public RawInputHeader Header;
            public ushort ScanCode, Flags, Reserved, VirtualKey;
            public uint Message, ExtraInformation;
        }

        [DllImport("user32.dll")]
        private static extern bool RegisterRawInputDevices(ref RawInputDevice device, uint count, uint size);

        [DllImport("user32.dll")]
        private static extern uint GetRawInputData(IntPtr input, uint command, out RawKeyboardPacket packet, ref uint size, uint headerSize);

        [DllImport("user32.dll")]
        private static extern int GetMessageTime();

        [DllImport("user32.dll")]
        private static extern short GetKeyState(int virtualKey);

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            // Register the active Reader because Windows allows one keyboard
            // receiver per process. Default flags preserve ordinary key messages.
            var keyboard = new RawInputDevice { UsagePage = 1, Usage = 6, Window = Handle };
            RegisterRawInputDevices(ref keyboard, 1, (uint)Marshal.SizeOf(typeof(RawInputDevice)));
        }

        protected override void OnDeactivate(EventArgs e)
        {
            ResetRawLoopClear();
            base.OnDeactivate(e);
        }

        private bool CanUseRawLoopClear()
        {
            return Enabled && ContainsFocus && clearLoopMenu != null && clearLoopMenu.Enabled &&
                clearLoopMenu.ShortcutKeys == ClearLoopKey && MainMenuStrip != null &&
                !MainMenuStrip.Items.OfType<ToolStripMenuItem>().Any(item => item.DropDown.Visible);
        }

        private void ReadLoopClearRawInput(IntPtr input)
        {
            uint size = RawPacketSize;
            RawKeyboardPacket packet;
            uint read = GetRawInputData(input, ReadInputPacket, out packet, ref size, RawHeaderSize);
            if (read == uint.MaxValue || read < RawPacketSize || packet.Header.Type != KeyboardInput)
                return;
            Keys modifiers = ModifierKeys;
            if (GetKeyState((int)Keys.LWin) < 0 || GetKeyState((int)Keys.RWin) < 0) modifiers |= Keys.Alt;
            ObserveLoopClearRawKey((Keys)packet.VirtualKey, (packet.Flags & KeyBreak) == 0, modifiers, GetMessageTime());
        }

        private void RecordLegacyLoopClear(int messageTime)
        {
            lastLegacyClearMessageTime = messageTime;
            if (rawZeroDown) legacyClearDuringPress = true;
        }

        private void ObserveLoopClearRawKey(Keys key, bool pressed, Keys modifiers, int messageTime)
        {
            if (key != Keys.D0) return;
            if (pressed)
            {
                if (rawZeroDown) return;
                rawZeroDown = true;
                rawClearPending = (modifiers | key) == ClearLoopKey;
                legacyClearDuringPress = lastLegacyClearMessageTime == messageTime;
                return;
            }

            // Wait for zero to be released so the ordinary key route has a
            // chance to clear first. Both paths invoke the same menu command.
            bool clear = rawClearPending && !legacyClearDuringPress;
            ResetRawLoopClear();
            if (clear && CanUseRawLoopClear()) clearLoopMenu.PerformClick();
        }

        private void ResetRawLoopClear()
        {
            rawZeroDown = rawClearPending = legacyClearDuringPress = false;
            lastLegacyClearMessageTime = null;
        }
    }
}

