using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class PracticeLoopShortcut168Probe
{
    private const string ActionId = "Practice > Stop automatic playback speed increases";
    private static readonly Keys Shortcut = Keys.Control | Keys.Shift | Keys.D8;
    private static readonly BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic;

    private static void Check(bool passed, string message)
    {
        if (!passed) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    private static T Field<T>(object owner, string name)
    {
        return (T)owner.GetType().GetField(name, Instance).GetValue(owner);
    }

    private static void Set(object owner, string name, object value)
    {
        owner.GetType().GetField(name, Instance).SetValue(owner, value);
    }

    private static bool Press(ReaderForm reader, Keys key)
    {
        var message = Message.Create(reader.Handle, 0x100,
            new IntPtr((int)(key & Keys.KeyCode)), IntPtr.Zero);
        return (bool)reader.GetType().GetMethod("ProcessCmdKey", Instance)
            .Invoke(reader, new object[] { message, key });
    }

    [STAThread]
    static int Main()
    {
        var overrideField = typeof(ReaderForm).GetField("ShortcutSettingsPathOverride", Static);
        string folder = Path.GetFullPath(Path.Combine("work", "practice-loop-key-" + Guid.NewGuid().ToString("N")));
        string settings = Path.Combine(folder, "keys.json");
        try
        {
            Application.EnableVisualStyles();
            Directory.CreateDirectory(folder);
            File.WriteAllText(settings, "{}");
            overrideField.SetValue(null, settings);
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.Show();
                Application.DoEvents();
                var actions = Field<List<ReaderShortcutAction>>(reader, "readerShortcutActions");
                var action = actions.Single(a => a.Id == ActionId);
                Check(action.BasicKey == Keys.None && action.DefaultKey == Shortcut &&
                    action.Key == Shortcut && action.Item.ShortcutKeys == Shortcut &&
                    ReaderShortcutStore.Validate(actions, action, Shortcut) == null &&
                    actions.Where(a => a.Key != Keys.None).GroupBy(a => a.Key).All(g => g.Count() == 1),
                    "Ctrl+Shift+8 is an editable, collision-free direct key for Stop automatic playback speed increases");
                Check(action.Item.AccessibleName.Contains("Ctrl+Shift+8") &&
                    action.Item.AccessibleDescription.Contains("Ctrl+Shift+8"),
                    "Menu accessibility text includes the direct shortcut");

                var plan = Field<GradualSpeedPlan>(reader, "gradualSpeed");
                plan.Configure(50, 100, 10, 3);
                Set(reader, "playbackSpeed", 70);
                Set(reader, "loopEnabled", true);
                Set(reader, "loopStart", 0);
                Set(reader, "loopEnd", 1);
                using (var pending = new CancellationTokenSource())
                {
                    Set(reader, "playbackPending", pending);
                    Check(Press(reader, Shortcut) && !plan.Enabled &&
                        Field<int>(reader, "playbackSpeed") == 70 &&
                        Field<bool>(reader, "loopEnabled") &&
                        Field<int>(reader, "loopStart") == 0 &&
                        Field<int>(reader, "loopEnd") == 1 &&
                        Object.ReferenceEquals(Field<CancellationTokenSource>(reader, "playbackPending"), pending) &&
                        !pending.IsCancellationRequested,
                        "Shortcut stops increases without stopping pending playback, clearing loop, or changing speed");
                    Set(reader, "playbackPending", null);
                }
            }

            File.WriteAllText(settings,
                "{\"Practice > Bookmark this position\":" + (int)Shortcut + "}");
            using (var reader = ReaderProbeSetup.Create())
            {
                var actions = Field<List<ReaderShortcutAction>>(reader, "readerShortcutActions");
                Check(actions.Single(a => a.Id == "Practice > Bookmark this position").Key == Shortcut &&
                    actions.Single(a => a.Id == ActionId).Key == Keys.None,
                    "Older saved custom keys take priority over the new optional default");
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
        finally
        {
            overrideField.SetValue(null, null);
        }
    }
}
