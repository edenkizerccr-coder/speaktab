using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class HandsFreeReturnProbe
{
    static readonly BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    static object Get(object target, string name) { return target.GetType().GetField(name, Private).GetValue(target); }
    static void Set(object target, string name, object value) { target.GetType().GetField(name, Private).SetValue(target, value); }
    static object Call(object target, string name, params object[] args) { return target.GetType().GetMethod(name, Private).Invoke(target, args); }
    static void Check(bool value, string message) { if (!value) throw new Exception(message); Console.WriteLine("PASS: " + message); }
    static bool Key(Control target, Keys keys)
    {
        Message message = Message.Create(target.Handle, 0x100, new IntPtr((int)(keys & Keys.KeyCode)), IntPtr.Zero);
        return (bool)Call(target, "ProcessCmdKey", message, keys);
    }
    static Button ReturnButton(Control target)
    {
        foreach (Control child in target.Controls)
        {
            Button button = child as Button;
            if (button != null && button.Text.Replace("&", "").Contains("Return to music")) return button;
            button = ReturnButton(child);
            if (button != null) return button;
        }
        return null;
    }
    static string Say(VoiceNavigationForm voice, string text)
    { return ((Task<string>)Call(voice, "ProcessSpokenCommandAsync", text)).GetAwaiter().GetResult(); }
    static void Reopen(ReaderForm reader, VoiceNavigationForm expected)
    {
        Call(reader, "ShowVoiceCommands"); Application.DoEvents();
        Check(Object.ReferenceEquals(Get(reader, "voiceNavigation"), expected) && expected.Visible && !expected.IsDisposed,
            "Reopening restores the same hands-free window");
    }
    static void Returned(ReaderForm reader, VoiceNavigationForm voice, object engine, int position, string route)
    {
        Application.DoEvents();
        Check(!voice.Visible && !voice.IsDisposed && voice.DialogResult == DialogResult.None,
            route + " hides the command window without dialog cancellation or disposal");
        Check(voice.IsListening && Object.ReferenceEquals(Get(voice, "engine"), engine),
            route + " retains the same recognition engine");
        Check(((StableScoreList)Get(reader, "eventList")).Focused && (int)Call(reader, "SelectedGlobalIndex") == position,
            route + " returns focus to the same score position");
    }
    [STAThread] static int Main()
    {
        var storage = typeof(ReaderMicrophoneSettings).GetField("StoragePath", BindingFlags.NonPublic | BindingFlags.Static);
        string prior = (string)storage.GetValue(null);
        try
        {
            string folder = Path.Combine(Path.GetTempPath(), "SpeakTabHandsFreeReturn-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            storage.SetValue(null, Path.Combine(folder, "reader.json"));
            Application.EnableVisualStyles();
            using (var reader = ReaderProbeSetup.Create())
            {
                Set(reader, "practiceStorageOverride", folder);
                Set(Get(reader, "mainChat"), "loading", true);
                var chart = new BeatChart { Title = "Original hands-free return test" };
                for (int bar = 1; bar <= 3; bar++)
                    chart.Beats.Add(new BeatStep { Bar = bar, Beat = 1, PlaybackQuarter = bar - 1,
                        SpokenText = "Original measure " + bar, ChordName = "G", IsChange = true,
                        Frets = new[] { 3, -1, -1, -1, -1, -1 } });
                Set(reader, "beatChart", chart); Call(reader, "RebuildMeasureChoices", 0);
                reader.Show(); Application.DoEvents();
                Call(reader, "GoToGlobalPosition", 1, true);
                int position = (int)Call(reader, "SelectedGlobalIndex");
                Call(reader, "ShowVoiceCommands"); Application.DoEvents();
                var voice = (VoiceNavigationForm)Get(reader, "voiceNavigation");
                Check(!voice.IsListening, "Opening hands-free help never starts microphone capture");
                // A real Windows recognition engine with no input selected and no recognition
                // started exercises ownership/disposal without recording the user's microphone.
                var engineField = typeof(VoiceNavigationForm).GetField("engine", Private);
                object engine = Activator.CreateInstance(engineField.FieldType, new object[] { CultureInfo.GetCultureInfo("en-US") });
                engineField.SetValue(voice, engine);
                Check(Key(voice, Keys.Escape), "Hands-free window handles Escape directly");
                Returned(reader, voice, engine, position, "Escape");
                Say(voice, "go to measure three");
                Check((int)Call(reader, "SelectedGlobalIndex") == 2 && voice.IsListening,
                    "Numbered voice navigation still dispatches after returning to score");
                Call(reader, "OnReaderKeyDown", reader, new KeyEventArgs(Keys.Control | Keys.Left));
                Check((int)Call(reader, "SelectedGlobalIndex") == 1 && voice.IsListening,
                    "Keyboard measure navigation works while the same listener remains on");
                Reopen(reader, voice);
                var status=(TextBox)Get(voice,"status");status.Focus();
                Message escape=Message.Create(status.Handle,0x100,new IntPtr((int)Keys.Escape),IntPtr.Zero);
                Check((bool)Call(status,"ProcessCmdKey",escape,Keys.Escape),"Focused multiline status routes Escape through its parent command handler");
                Returned(reader,voice,engine,position,"Escape from status text");
                Reopen(reader,voice);
                Message dialogEscape=Message.Create(voice.Handle,0x100,new IntPtr((int)Keys.Escape),IntPtr.Zero);
                Check((bool)Call(voice,"ProcessDialogKey",Keys.Escape),"Dialog-key Escape path is handled without CancelButton");
                Returned(reader,voice,engine,position,"Dialog Escape");
                Reopen(reader, voice);
                Check(Key(voice, Keys.Control | Keys.D2), "Hands-free window handles Ctrl+2 directly");
                Returned(reader, voice, engine, position, "Ctrl+2");
                Reopen(reader, voice);
                ReturnButton(voice).PerformClick();
                Returned(reader, voice, engine, position, "Return button");
                Reopen(reader, voice);
                voice.Close();
                Returned(reader, voice, engine, position, "Window close");
                Say(voice, "stop listening");
                Check(!voice.IsListening, "Spoken stop listening still disposes the listener explicitly");
                Reopen(reader, voice); Key(voice, Keys.Escape); Application.DoEvents();
                Check(!voice.IsListening && ((StableScoreList)Get(reader, "eventList")).Focused,
                    "Returning while microphone is off does not turn it on");
                Reopen(reader, voice);
                engine = Activator.CreateInstance(engineField.FieldType, new object[] { CultureInfo.GetCultureInfo("en-US") });
                engineField.SetValue(voice, engine);
                Call(reader,"ReturnToReading");
                Call(reader,"OnReaderKeyDown",reader,new KeyEventArgs(Keys.Control|Keys.Alt|Keys.L));
                Check(!((Form)Get(reader,"chatWindow")).Visible,"Reader microphone shortcut does not open conversation panel");
                Check(!voice.IsListening, "Ctrl+Alt+L still deliberately stops an on listener");
                var readerStatus=(TextBox)Get(reader,"statusBox");
                Check(readerStatus.Text=="Voice control off." && readerStatus.AccessibleName==readerStatus.Text && readerStatus.AccessibleRole==AccessibleRole.Alert,"Microphone off uses explicit native accessible announcement");
                engine=Activator.CreateInstance(engineField.FieldType,new object[]{CultureInfo.GetCultureInfo("en-US")});engineField.SetValue(voice,engine);
                Reopen(reader,voice);Key(voice,Keys.Control|Keys.Alt|Keys.L);
                Check(!voice.IsListening && readerStatus.AccessibleName=="Voice control off.","Command-window shortcut shares the stop and announcement path");

                engine = Activator.CreateInstance(engineField.FieldType, new object[] { CultureInfo.GetCultureInfo("en-US") });
                engineField.SetValue(voice, engine);
                Key(voice, Keys.Escape); reader.Close(); Application.DoEvents();
                Check(voice.IsDisposed && !voice.IsListening, "Exiting the reader closes the owned window and stops recognition");
            }
            Console.WriteLine("No microphone input, live AI, screen reader or Braille device was used. Those remain hands-on checks.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
        finally { storage.SetValue(null, prior); }
    }
}
