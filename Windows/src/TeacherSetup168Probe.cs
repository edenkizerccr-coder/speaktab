using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class TeacherSetup168Probe
{
    private static readonly BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
    private static object Get(object target, string name) { return target.GetType().GetField(name, PrivateInstance).GetValue(target); }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }
    private static bool Shortcut(ReaderForm reader, Keys key)
    {
        var method = typeof(ReaderForm).GetMethod("HandleChatShortcut", PrivateInstance);
        return ((Task<bool>)method.Invoke(reader, new object[] { key })).GetAwaiter().GetResult();
    }
    private static void WithSetupDialog(Action open, Action<TeacherVoiceSetupDialog> act)
    {
        bool observed = false;
        Exception failure = null;
        using (var timer = new Timer { Interval = 30 })
        {
            timer.Tick += delegate {
                var dialog = Application.OpenForms.OfType<TeacherVoiceSetupDialog>().FirstOrDefault();
                if (dialog == null) return;
                timer.Stop();
                observed = true;
                try { act(dialog); }
                catch (Exception ex) { failure = ex; dialog.DialogResult = DialogResult.Cancel; dialog.Close(); }
            };
            timer.Start();
            open();
            if (!observed) Application.DoEvents();
            timer.Stop();
        }
        if (failure != null) throw failure;
        Check(observed, "One AI teacher setup dialog opened and closed");
    }
    private static ToolStripMenuItem Child(ToolStripItemCollection items, string start)
    {
        return items.OfType<ToolStripMenuItem>().Single(i =>
            i.Text.Replace("&", "").StartsWith(start, StringComparison.Ordinal));
    }

    [STAThread]
    private static int Main()
    {
        var keyField = typeof(VoiceProfile).GetField("StoragePathOverride", BindingFlags.Static | BindingFlags.NonPublic);
        var preferenceField = typeof(VoicePreferences).GetField("StoragePath", BindingFlags.Static | BindingFlags.NonPublic);
        object oldKeyPath = keyField.GetValue(null), oldPreferencePath = preferenceField.GetValue(null);
        string folder = Path.Combine(Path.GetTempPath(), "SpeakTabTeacherSetup168-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        keyField.SetValue(null, Path.Combine(folder, "voice-key.dat"));
        preferenceField.SetValue(null, Path.Combine(folder, "voice-settings.json"));
        try
        {
            VoiceProfile.Save("old-test-key");
            new VoicePreferences { Voice = "marin", Microphone = "Windows default microphone", Speed = 1 }.Save();
            using (var reader = ReaderProbeSetup.Create())
            {
                var chat = (MainChatPanel)Get(reader, "mainChat");
                var teacher = (PracticeGuideForm)Get(chat, "teacherGuide");
                var teacherKey = (TextBox)Get(teacher, "voiceKey");
                var teacherRemember = (CheckBox)Get(teacher, "remember");
                Check(teacherKey.Text == "old-test-key" && teacherRemember.Checked,
                    "Synthetic saved teacher key loads only into the teacher setup state");
                reader.ShowInTaskbar = false;
                reader.Opacity = 0;
                reader.Show();
                Application.DoEvents();

                WithSetupDialog(() => Check(Shortcut(reader, Keys.Control | Keys.Shift | Keys.K),
                    "Ctrl+Shift+K opens AI teacher setup"), dialog => {
                    var key = (TextBox)Get(dialog, "key");
                    var remember = (CheckBox)Get(dialog, "remember");
                    Check(key.UseSystemPasswordChar && key.Focused && remember.Checked,
                        "Ctrl+Shift+K focuses the masked key in the one setup dialog");
                    key.Text = "cancelled-test-key";
                    remember.Checked = false;
                    ((Button)dialog.CancelButton).PerformClick();
                });
                Check(VoiceProfile.Load() == "old-test-key" && teacherKey.Text == "old-test-key" &&
                    teacherRemember.Checked && VoicePreferences.Load().Voice == "marin",
                    "Cancel discards key, Remember and voice changes");

                var settings = Child(reader.MainMenuStrip.Items, "Settings");
                var teacherSettings = Child(settings.DropDownItems, "AI teacher");
                var setup = Child(teacherSettings.DropDownItems, "AI teacher voice and key setup");
                WithSetupDialog(() => setup.PerformClick(), dialog => {
                    Check(!Application.OpenForms.Cast<Form>().Any(f =>
                        f.GetType().Name == "ReaderSettingDialog"),
                        "Settings opens the setup directly without a confirmation dialog");
                    ((TextBox)Get(dialog, "key")).Text = "new-test-key";
                    ((CheckBox)Get(dialog, "remember")).Checked = true;
                    ((ComboBox)Get(dialog, "voice")).SelectedItem = "cedar";
                    ((Button)Get(dialog, "save")).PerformClick();
                });
                Check(VoiceProfile.Load() == "new-test-key" && teacherKey.Text == "new-test-key" &&
                    teacherRemember.Checked && VoicePreferences.Load().Voice == "cedar",
                    "Save applies the key, Remember choice and AI voice");

                WithSetupDialog(() => Check(Shortcut(reader, Keys.Control | Keys.Alt | Keys.V),
                    "Ctrl+Alt+V reaches the same AI teacher setup"), dialog => {
                    Check(((ComboBox)Get(dialog, "voice")).Focused,
                        "Ctrl+Alt+V focuses the voice choice in the one setup dialog");
                    ((TextBox)Get(dialog, "key")).Text = "session-test-key";
                    ((CheckBox)Get(dialog, "remember")).Checked = false;
                    ((Button)Get(dialog, "save")).PerformClick();
                });
                Check(VoiceProfile.Load() == "" && teacherKey.Text == "session-test-key" &&
                    !teacherRemember.Checked,
                    "Saving with Remember off keeps the key in session but removes the saved copy");
                reader.Close();
            }
            Console.WriteLine("Only synthetic keys in isolated temporary files were used; no microphone or network.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetBaseException());
            return 1;
        }
        finally
        {
            keyField.SetValue(null, oldKeyPath);
            preferenceField.SetValue(null, oldPreferencePath);
        }
    }
}
