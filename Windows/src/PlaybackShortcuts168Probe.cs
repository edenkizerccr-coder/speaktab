using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class PlaybackShortcuts168Probe
{
    private static readonly BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic;
    private const string MixId = "Playback > Play checked parts (M)";
    private const string SpeedId = "Playback > Current playback speed";

    private static void Check(bool passed, string description)
    {
        if (!passed) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }

    private static T Field<T>(object owner, string name)
    {
        return (T)owner.GetType().GetField(name, Instance).GetValue(owner);
    }

    private static List<ReaderShortcutAction> Actions(ReaderForm reader)
    {
        return Field<List<ReaderShortcutAction>>(reader, "readerShortcutActions");
    }

    private static bool Key(ReaderForm reader, Keys shortcut)
    {
        var message = Message.Create(reader.Handle, 0x100,
            new IntPtr((int)(shortcut & Keys.KeyCode)), IntPtr.Zero);
        return (bool)reader.GetType().GetMethod("ProcessCmdKey", Instance)
            .Invoke(reader, new object[] { message, shortcut });
    }

    [STAThread]
    static int Main()
    {
        var mixKey = Keys.Control | Keys.Shift | Keys.M;
        var speedKey = Keys.Control | Keys.Shift | Keys.F8;
        var config = typeof(ReaderForm).GetField("ShortcutSettingsPathOverride", Static);
        string folder = Path.GetFullPath(Path.Combine("work", "playback-shortcuts-" + Guid.NewGuid().ToString("N")));
        string settings = Path.Combine(folder, "keys.json");
        try
        {
            Application.EnableVisualStyles();
            Directory.CreateDirectory(folder);
            File.WriteAllText(settings, "{}");
            config.SetValue(null, settings);
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.Show();
                Application.DoEvents();
                var actions = Actions(reader);
                var mix = actions.Single(action => action.Id == MixId);
                var speed = actions.Single(action => action.Id == SpeedId);
                Check(mix.BasicKey == Keys.None && mix.DefaultKey == mixKey && mix.Key == mixKey &&
                    mix.Item.ShortcutKeys == mixKey &&
                    speed.BasicKey == Keys.None && speed.DefaultKey == speedKey && speed.Key == speedKey &&
                    speed.Item.ShortcutKeys == speedKey,
                    "Both Playback commands have editable direct defaults in the live menu and shortcut registry");
                Check(actions.Where(action => action.Key != Keys.None)
                    .GroupBy(action => action.Key).All(group => group.Count() == 1) &&
                    ReaderShortcutStore.Validate(actions, mix, mixKey) == null &&
                    ReaderShortcutStore.Validate(actions, speed, speedKey) == null,
                    "The full built-in and optional shortcut registry has no collision or reserved-key conflict");
                Check(mix.Item.AccessibleName.Contains("Ctrl+Shift+M") &&
                    speed.Item.AccessibleName.Contains("Ctrl+Shift+F8") &&
                    mix.Item.AccessibleDescription.Contains("Ctrl+Shift+M") &&
                    speed.Item.AccessibleDescription.Contains("Ctrl+Shift+F8"),
                    "Menu names and explanations teach both direct keys");
                Field<TextBox>(reader, "sourceBox").Focus();
                reader.GetType().GetField("playbackSpeed", Instance).SetValue(reader, 85);
                var status = Field<TextBox>(reader, "statusBox");
                Check(Key(reader, speedKey) && status.Focused &&
                    status.Text == "Playback speed 85 percent." &&
                    status.AccessibleRole == AccessibleRole.Alert &&
                    status.AccessibleName == status.Text,
                    "The speed key announces the current percentage and focuses readable status text");
                Check(Key(reader, mixKey) && status.Focused &&
                    status.Text.StartsWith("Open an original MusicXML", StringComparison.Ordinal),
                    "The mix key runs the checked-parts command and explains when a score is needed");
            }
            File.WriteAllText(settings, "{\"Playback > Current playback speed\":" +
                (int)(Keys.Control | Keys.Shift | Keys.F11) + "}");
            using (var reader = ReaderProbeSetup.Create())
            {
                Check(Actions(reader).Single(action => action.Id == SpeedId).Key == speedKey,
                    "The former JAWS-conflicting factory key migrates to Ctrl+Shift+F8");
            }
            // Simulate saved keys from an older release. Those assignments must
            // win even when new Playback defaults use the same combinations.
            File.WriteAllText(settings,
                "{\"Practice > Loop current measure\":" + (int)mixKey +
                ",\"Practice > Bookmark this position\":" + (int)speedKey + "}");
            using (var reader = ReaderProbeSetup.Create())
            {
                var actions = Actions(reader);
                Check(actions.Single(action => action.Id == "Practice > Loop current measure").Key == mixKey &&
                    actions.Single(action => action.Id == "Practice > Bookmark this position").Key == speedKey &&
                    actions.Single(action => action.Id == MixId).Key == Keys.None &&
                    actions.Single(action => action.Id == SpeedId).Key == Keys.None,
                    "Existing customized commands keep their keys before new optional defaults are assigned");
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
            config.SetValue(null, null);
        }
    }
}
