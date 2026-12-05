using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    internal sealed class MidiPedalSignal : EventArgs
    {
        internal readonly int Status;
        internal readonly int Number;
        internal MidiPedalSignal(int status, int number) { Status = status; Number = number; }
        internal string Description {
            get {
                string type = (Status & 0xF0) == 0xB0 ? "Control change " :
                    (Status & 0xF0) == 0xC0 ? "Program change " : "Note ";
                return type + Number + ", MIDI channel " + ((Status & 15) + 1);
            }
        }
    }

    // Trigger only on a fresh press. MIDI note releases and low CC values
    // rearm the pedal; a held pedal cannot repeat navigation by itself.
    internal sealed class MidiPedalPressFilter
    {
        private readonly Dictionary<int, bool> held = new Dictionary<int, bool>();
        private readonly Dictionary<int, long> lastPress = new Dictionary<int, long>();
        internal MidiPedalSignal Accept(uint packed, long nowTicks)
        {
            int status = (int)(packed & 255), number = (int)((packed >> 8) & 127);
            int value = (int)((packed >> 16) & 127), kind = status & 0xF0;
            if (kind != 0x80 && kind != 0x90 && kind != 0xB0 && kind != 0xC0) return null;
            int normalized = (kind == 0x80 ? 0x90 : kind) | (status & 15);
            int key = (normalized << 8) | number;
            long prior;
            if (kind == 0xC0)
            {
                if (lastPress.TryGetValue(key, out prior) && nowTicks - prior < TimeSpan.TicksPerMillisecond * 120)
                    return null;
                lastPress[key] = nowTicks;
                return new MidiPedalSignal(normalized, number);
            }
            bool down = kind == 0x90 ? value > 0 : kind == 0xB0 && value >= 64;
            if (!down) { held[key] = false; return null; }
            bool alreadyHeld;
            bool repeated = held.TryGetValue(key, out alreadyHeld) && alreadyHeld;
            if (repeated && kind == 0x90) return null;
            // Some footswitches send a high CC on each press with no low CC.
            // Accept a later high message while blocking contact bounce.
            if (repeated && lastPress.TryGetValue(key, out prior) &&
                nowTicks - prior < TimeSpan.TicksPerMillisecond * 550) return null;
            held[key] = true;
            if (lastPress.TryGetValue(key, out prior) && nowTicks - prior < TimeSpan.TicksPerMillisecond * 90)
                return null;
            lastPress[key] = nowTicks;
            return new MidiPedalSignal(normalized, number);
        }
    }

    internal sealed class MidiPedalDevice
    {
        internal int Index;
        internal string Name;
        public override string ToString() { return Name + " (MIDI input " + (Index + 1) + ")"; }
    }

    internal sealed class MidiFootPedalInput : IDisposable
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct MidiInCaps
        {
            public ushort Manufacturer, Product;
            public uint DriverVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
            public uint Support;
        }
        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate void MidiInCallback(IntPtr handle, uint message, IntPtr instance, IntPtr data, IntPtr timestamp);
        [DllImport("winmm.dll", EntryPoint = "midiInGetNumDevs")]
        private static extern uint GetDeviceCount();
        [DllImport("winmm.dll", EntryPoint = "midiInGetDevCapsW", CharSet = CharSet.Unicode)]
        private static extern int GetDeviceCaps(uint index, out MidiInCaps caps, uint size);
        [DllImport("winmm.dll", EntryPoint = "midiInOpen")]
        private static extern int OpenInput(out IntPtr handle, uint index, MidiInCallback callback, IntPtr instance, uint flags);
        [DllImport("winmm.dll", EntryPoint = "midiInStart")]
        private static extern int StartInput(IntPtr handle);
        [DllImport("winmm.dll", EntryPoint = "midiInStop")]
        private static extern int StopInput(IntPtr handle);
        [DllImport("winmm.dll", EntryPoint = "midiInReset")]
        private static extern int ResetInput(IntPtr handle);
        [DllImport("winmm.dll", EntryPoint = "midiInClose")]
        private static extern int CloseInput(IntPtr handle);

        private const uint CallbackFunction = 0x00030000, MidiData = 0x3C3, MidiClose = 0x3C2;
        private readonly MidiInCallback callback;
        private readonly MidiPedalPressFilter filter = new MidiPedalPressFilter();
        private IntPtr handle;
        private volatile bool disposed;
        internal event EventHandler<MidiPedalSignal> Pressed;
        internal event EventHandler Disconnected;

        internal static List<MidiPedalDevice> Devices()
        {
            var devices = new List<MidiPedalDevice>();
            uint count = GetDeviceCount();
            for (uint i = 0; i < count; i++)
            {
                MidiInCaps caps;
                if (GetDeviceCaps(i, out caps, (uint)Marshal.SizeOf(typeof(MidiInCaps))) == 0)
                    devices.Add(new MidiPedalDevice { Index = (int)i, Name = caps.Name ?? "MIDI input" });
            }
            return devices;
        }

        internal MidiFootPedalInput(int deviceIndex)
        {
            callback = Receive;
            int result = OpenInput(out handle, (uint)deviceIndex, callback, IntPtr.Zero, CallbackFunction);
            if (result != 0) throw new InvalidOperationException("MIDI input could not open (Windows error " + result + "). Close another app using the pedal, then try again.");
            result = StartInput(handle);
            if (result != 0)
            {
                CloseInput(handle); handle = IntPtr.Zero;
                throw new InvalidOperationException("MIDI input could not start (Windows error " + result + ").");
            }
        }

        private void Receive(IntPtr source, uint message, IntPtr instance, IntPtr data, IntPtr timestamp)
        {
            if (disposed) return;
            try
            {
                if (message == MidiClose)
                {
                    var disconnected = Disconnected;
                    if (disconnected != null) disconnected(this, EventArgs.Empty);
                    return;
                }
                if (message != MidiData) return;
                MidiPedalSignal signal;
                lock (filter) signal = filter.Accept(unchecked((uint)data.ToInt64()), DateTime.UtcNow.Ticks);
                var handler = Pressed;
                if (signal != null && handler != null) handler(this, signal);
            }
            catch { /* A driver callback must never throw across the native boundary. */ }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            if (handle == IntPtr.Zero) return;
            StopInput(handle); ResetInput(handle); CloseInput(handle); handle = IntPtr.Zero;
            GC.KeepAlive(callback);
        }
    }

    internal sealed class MidiPedalBinding
    {
        public string Action;
        public int Status;
        public int Number;
        internal bool Matches(MidiPedalSignal signal) { return Status == signal.Status && Number == signal.Number; }
        internal string Description { get { return new MidiPedalSignal(Status, Number).Description; } }
    }

    internal sealed class MidiFootPedalSettings
    {
        internal static readonly string[] CommonActions = { "Next beat", "Previous beat", "Next measure", "Previous measure", "Play or pause", "Stop playback", "Where am I" };
        internal static string StoragePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AccessibleGuitarTabReader", "midi-foot-pedal.json");
        public bool Enabled;
        public int DeviceIndex = -1;
        public string DeviceName = "";
        public List<MidiPedalBinding> Bindings = new List<MidiPedalBinding>();
        internal static MidiFootPedalSettings Load()
        {
            try
            {
                var settings = new JavaScriptSerializer().Deserialize<MidiFootPedalSettings>(File.ReadAllText(StoragePath));
                if (settings != null)
                {
                    if (settings.Bindings == null) settings.Bindings = new List<MidiPedalBinding>();
                    if (settings.DeviceName == null) settings.DeviceName = "";
                    settings.Bindings = settings.Bindings.Where(b => b != null && !String.IsNullOrWhiteSpace(b.Action) &&
                        b.Number >= 0 && b.Number <= 127 && ((b.Status & 0xF0) == 0x90 ||
                        (b.Status & 0xF0) == 0xB0 || (b.Status & 0xF0) == 0xC0)).ToList();
                    return settings;
                }
            }
            catch { }
            return new MidiFootPedalSettings();
        }
        internal void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(StoragePath));
            string temporary = StoragePath + ".tmp";
            File.WriteAllText(temporary, new JavaScriptSerializer().Serialize(this));
            if (File.Exists(StoragePath)) File.Replace(temporary, StoragePath, null);
            else File.Move(temporary, StoragePath);
        }
        internal MidiPedalDevice FindDevice(IEnumerable<MidiPedalDevice> devices)
        {
            var list = devices.ToList();
            var exact = list.FirstOrDefault(d => d.Index == DeviceIndex && d.Name == DeviceName);
            return exact ?? list.FirstOrDefault(d => d.Name == DeviceName && DeviceName.Length > 0);
        }
    }

    internal sealed class MidiFootPedalSettingsForm : EscapeDialog
    {
        private readonly MidiFootPedalSettings settings;
        private readonly ComboBox device = new ComboBox();
        private readonly CheckBox enabled = new CheckBox();
        private readonly TextBox search = new TextBox();
        private readonly ListBox actions = new ListBox();
        private readonly ReaderStatusBox status = new ReaderStatusBox();
        private readonly List<string> allActions;
        private List<string> visibleActions = new List<string>();
        private MidiFootPedalInput input;
        private string learningAction;

        internal MidiFootPedalSettingsForm(MidiFootPedalSettings current, IEnumerable<string> availableActions)
        {
            settings = current;
            allActions = MidiFootPedalSettings.CommonActions.Concat(availableActions)
                .Distinct(StringComparer.Ordinal).ToList();
            settings.Bindings.RemoveAll(b => !allActions.Contains(b.Action));
            Text = AccessibleName = "MIDI foot pedal control";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(660, 560); MinimumSize = new Size(510, 460);
            Font = new Font("Segoe UI", 10F);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(14), AutoScroll = true };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(new Label { AutoSize = true, Text = "Choose a MIDI input, select an action, then choose Learn selected action and press its pedal." }, 0, 0);
            enabled.Text = "&Enable MIDI foot pedal control"; enabled.AutoSize = true; enabled.Checked = settings.Enabled;
            layout.Controls.Add(enabled, 0, 1);
            layout.Controls.Add(new Label { AutoSize = true, Text = "MIDI input device" }, 0, 2);
            device.DropDownStyle = ComboBoxStyle.DropDownList; device.Dock = DockStyle.Top;
            device.AccessibleName = "MIDI input device";
            var devices = MidiFootPedalInput.Devices();
            foreach (var item in devices) device.Items.Add(item);
            layout.Controls.Add(device, 0, 3);
            search.AccessibleName = "Find a pedal action";
            search.Dock = DockStyle.Top;
            search.TextChanged += delegate { RefreshActions(); };
            layout.Controls.Add(search, 0, 4);
            layout.Controls.Add(new Label { AutoSize = true, Text = "Pedal actions and assigned messages. Type a name above to narrow the list." }, 0, 5);
            actions.Dock = DockStyle.Fill; actions.IntegralHeight = false;
            actions.AccessibleName = "Pedal actions and assigned messages";
            layout.Controls.Add(actions, 0, 6);
            var controls = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = true };
            var learn = new Button { Text = "&Learn selected action", AutoSize = true };
            learn.Click += delegate { BeginLearning(); };
            var clear = new Button { Text = "&Clear selected action", AutoSize = true };
            clear.Click += delegate { ClearSelected(); };
            controls.Controls.Add(learn); controls.Controls.Add(clear); layout.Controls.Add(controls, 0, 7);
            status.ReadOnly = true; status.TabStop = false; status.Dock = DockStyle.Top; status.Height = 45;
            status.AccessibleName = "MIDI pedal status"; layout.Controls.Add(status, 0, 8);
            layout.Controls.Add(new Label { AutoSize = true, MaximumSize = new Size(590, 0),
                Text = "For private speech, set your screen reader's audio output to your earphones. This setting does not change Windows sound devices. Test your pedal and audio before playing." }, 0, 9);
            var finish = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
            var save = new Button { Text = "&Save", AutoSize = true };
            save.Click += delegate { Save(); };
            finish.Controls.Add(cancel); finish.Controls.Add(save); layout.Controls.Add(finish, 0, 10);
            Controls.Add(layout); CancelButton = cancel;
            RefreshActions();
            var selected = settings.FindDevice(devices);
            if (selected != null) device.SelectedItem = devices.First(d => d.Index == selected.Index);
            device.SelectedIndexChanged += delegate { OpenSelectedDevice(); };
            Shown += delegate { device.Focus(); OpenSelectedDevice(); };
            FormClosed += delegate { if (input != null) input.Dispose(); };
        }

        private void Report(string message) { status.Announce(message); }
        private void RefreshActions()
        {
            string selected = actions.SelectedIndex >= 0 && actions.SelectedIndex < visibleActions.Count
                ? visibleActions[actions.SelectedIndex] : null;
            visibleActions = allActions.Where(a => a.IndexOf(search.Text, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            actions.Items.Clear();
            foreach (string action in visibleActions)
            {
                var binding = settings.Bindings.FirstOrDefault(b => b.Action == action);
                actions.Items.Add(action + ": " + (binding == null ? "not assigned" : binding.Description));
            }
            if (actions.Items.Count > 0) actions.SelectedIndex = Math.Max(0, visibleActions.IndexOf(selected));
        }
        private void OpenSelectedDevice()
        {
            if (input != null) { input.Dispose(); input = null; }
            learningAction = null;
            var selected = device.SelectedItem as MidiPedalDevice;
            if (selected == null) { Report("Choose a MIDI input device to learn a pedal."); return; }
            try
            {
                input = new MidiFootPedalInput(selected.Index);
                input.Pressed += delegate(object sender, MidiPedalSignal signal) {
                    if (IsDisposed || !IsHandleCreated) return;
                    try { BeginInvoke((MethodInvoker)delegate { Receive(signal); }); }
                    catch (InvalidOperationException) { }
                };
                input.Disconnected += delegate {
                    if (IsDisposed || !IsHandleCreated) return;
                    try { BeginInvoke((MethodInvoker)delegate { Report("MIDI input closed. Reconnect the pedal and choose the device again."); }); }
                    catch (InvalidOperationException) { }
                };
                Report("MIDI input ready. Choose an action, then Learn selected action.");
            }
            catch (Exception error) { Report(error.Message); }
        }
        private void BeginLearning()
        {
            if (actions.SelectedIndex < 0 || input == null) { Report("Choose a working MIDI input and an action first."); return; }
            learningAction = visibleActions[actions.SelectedIndex];
            Report("Learning " + learningAction + ". Press and release its pedal once.");
        }
        private void Receive(MidiPedalSignal signal)
        {
            if (learningAction == null) { Report("Received " + signal.Description + ". Choose Learn selected action to assign it."); return; }
            string action = learningAction;
            settings.Bindings.RemoveAll(b => b.Action == action || b.Matches(signal));
            settings.Bindings.Add(new MidiPedalBinding { Action = action, Status = signal.Status, Number = signal.Number });
            learningAction = null; RefreshActions();
            Report(action + " assigned to " + signal.Description + ". Save when ready.");
        }
        private void ClearSelected()
        {
            if (actions.SelectedIndex < 0) return;
            string action = visibleActions[actions.SelectedIndex];
            settings.Bindings.RemoveAll(b => b.Action == action);
            learningAction = null; RefreshActions(); Report(action + " cleared.");
        }
        private void Save()
        {
            var selected = device.SelectedItem as MidiPedalDevice;
            if (enabled.Checked && (selected == null || input == null)) { Report("Choose a working MIDI input before enabling pedals."); return; }
            if (enabled.Checked && settings.Bindings.Count == 0) { Report("Assign at least one pedal action before enabling pedals."); return; }
            settings.Enabled = enabled.Checked;
            settings.DeviceIndex = selected == null ? -1 : selected.Index;
            settings.DeviceName = selected == null ? "" : selected.Name;
            try { settings.Save(); DialogResult = DialogResult.OK; Close(); }
            catch (Exception error) { Report("Pedal settings could not be saved. " + error.Message); }
        }
    }

    public sealed partial class ReaderForm
    {
        private MidiFootPedalInput midiFootPedalInput;
        private void InitializeMidiFootPedalControl()
        {
            Shown += delegate { StartMidiFootPedal(); };
            Disposed += delegate { StopMidiFootPedal(); };
        }
        private void StopMidiFootPedal()
        {
            if (midiFootPedalInput != null) { midiFootPedalInput.Dispose(); midiFootPedalInput = null; }
        }
        private void StartMidiFootPedal()
        {
            StopMidiFootPedal();
            var settings = MidiFootPedalSettings.Load();
            if (!settings.Enabled) return;
            try
            {
                var selected = settings.FindDevice(MidiFootPedalInput.Devices());
                if (selected == null) { AnnounceReaderStatus(Loc.T("Saved MIDI foot pedal is unavailable. Open Settings > Playback and practice > MIDI foot pedal control (Ctrl+Alt+F7) to select it.")); return; }
                midiFootPedalInput = new MidiFootPedalInput(selected.Index);
                midiFootPedalInput.Pressed += delegate(object sender, MidiPedalSignal signal) {
                    if (IsDisposed || !IsHandleCreated) return;
                    try { BeginInvoke((MethodInvoker)delegate {
                        if (ReferenceEquals(sender, midiFootPedalInput)) RunMidiFootPedal(settings, signal);
                    }); }
                    catch (InvalidOperationException) { }
                };
                midiFootPedalInput.Disconnected += delegate(object sender, EventArgs args) {
                    if (IsDisposed || !IsHandleCreated) return;
                    try { BeginInvoke((MethodInvoker)delegate {
                        if (ReferenceEquals(sender, midiFootPedalInput))
                            AnnounceReaderStatus(Loc.T("MIDI foot pedal disconnected. Reconnect it, then open MIDI foot pedal control with Ctrl+Alt+F7."));
                    }); }
                    catch (InvalidOperationException) { }
                };
            }
            catch (Exception error) { AnnounceReaderStatus(Loc.T("MIDI foot pedal unavailable. ") + error.Message); }
        }
        private void ShowMidiFootPedalSettings()
        {
            StopMidiFootPedal();
            DialogResult result;
            using (var dialog = new MidiFootPedalSettingsForm(MidiFootPedalSettings.Load(), MidiPedalAvailableActions()))
                result = dialog.ShowDialog(this);
            StartMidiFootPedal();
            if (result == DialogResult.OK)
                AnnounceReaderStatus(MidiFootPedalSettings.Load().Enabled ? "MIDI foot pedal control saved and on." : "MIDI foot pedal control saved and off.");
        }
        private static bool IsMidiPedalCommand(ReaderShortcutAction action)
        {
            if (action == null || action.Item == null || action.Item.Owner == null ||
                action.Id.IndexOf("...", StringComparison.Ordinal) >= 0 ||
                action.Id.IndexOf("MIDI foot pedal", StringComparison.OrdinalIgnoreCase) >= 0) return false;
            if (action.Id.StartsWith("Navigate > ", StringComparison.Ordinal))
                return action.Id.IndexOf("Return to open Composer", StringComparison.OrdinalIgnoreCase) < 0;
            if (action.Id.StartsWith("Playback > ", StringComparison.Ordinal))
                return action.Id.IndexOf("settings", StringComparison.OrdinalIgnoreCase) < 0 &&
                    action.Id.IndexOf("parts", StringComparison.OrdinalIgnoreCase) < 0;
            if (action.Id.StartsWith("Practice > ", StringComparison.Ordinal))
                return action.Id.IndexOf("loop", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    action.Id.IndexOf("bookmark", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    action.Id.IndexOf("speed", StringComparison.OrdinalIgnoreCase) >= 0;
            return false;
        }
        private IEnumerable<string> MidiPedalAvailableActions()
        {
            return readerShortcutActions.Where(IsMidiPedalCommand).Select(a => a.Id)
                .OrderBy(a => a, StringComparer.CurrentCultureIgnoreCase).ToArray();
        }
        private void RunMidiFootPedal(MidiFootPedalSettings settings, MidiPedalSignal signal)
        {
            if (IsDisposed || !Visible || !Enabled || Form.ActiveForm != this) return;
            var binding = settings.Bindings.FirstOrDefault(b => b.Matches(signal));
            if (binding == null) return;
            if (!MidiFootPedalSettings.CommonActions.Contains(binding.Action))
            {
                var command = readerShortcutActions.FirstOrDefault(a => a.Id == binding.Action && IsMidiPedalCommand(a));
                if (command == null || !command.Item.Enabled) { AnnounceReaderStatus(Loc.T("This pedal action is unavailable in the current reading.")); return; }
                int before = SelectedGlobalIndex();
                command.Item.PerformClick();
                if (binding.Action.StartsWith("Navigate > ", StringComparison.Ordinal) &&
                    PositionCount() > 0 && SelectedGlobalIndex() != before)
                    AnnounceReaderStatus(ShortPositionForDisplay(Math.Max(0, SelectedGlobalIndex())));
                return;
            }
            if (binding.Action == "Play or pause") { AnnounceReaderStatus(ReaderPlayPause(null)); return; }
            if (binding.Action == "Stop playback") { OnStopClick(this, EventArgs.Empty); return; }
            if (PositionCount() == 0) { AnnounceReaderStatus(Loc.T("Open a score before using this pedal action.")); return; }
            if (binding.Action == "Where am I") { AnnounceReaderStatus(ShortPositionForDisplay(Math.Max(0, SelectedGlobalIndex()))); return; }
            int prior = SelectedGlobalIndex();
            StopPlayback();
            if (binding.Action == "Next beat") MoveToAdjacentPosition(1, false);
            else if (binding.Action == "Previous beat") MoveToAdjacentPosition(-1, false);
            else if (binding.Action == "Next measure") MoveToAdjacentMeasure(1, false);
            else if (binding.Action == "Previous measure") MoveToAdjacentMeasure(-1, false);
            int selected = SelectedGlobalIndex();
            AnnounceReaderStatus(selected == prior ? statusBox.Text : ShortPositionForDisplay(Math.Max(0, selected)));
        }
    }
}
