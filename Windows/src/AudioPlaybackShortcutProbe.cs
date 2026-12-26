using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class AudioPlaybackShortcutProbe
{
    private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;
    private const Keys Modifiers = Keys.Control | Keys.Alt;

    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }

    private static Dictionary<string, ReaderShortcutAction> Actions(ReaderForm reader)
    {
        var actions = (List<ReaderShortcutAction>)typeof(ReaderForm)
            .GetField("readerShortcutActions", Fields).GetValue(reader);
        return actions.ToDictionary(action => action.Id);
    }

    private static bool Press(ReaderForm reader, Keys key)
    {
        var message = new Message();
        return (bool)typeof(ReaderForm).GetMethod("ProcessCmdKey", Fields)
            .Invoke(reader, new object[] { message, key });
    }

    [STAThread]
    private static int Main()
    {
        var pathField = typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",
            BindingFlags.Static | BindingFlags.NonPublic);
        object oldPath = pathField.GetValue(null);
        string path = Path.Combine(Path.GetTempPath(), "playback-keys-" + Guid.NewGuid() + ".json");
        var commands = new[] {
            new { Volume = "Volume up 10%", Existing = "Help > User guide", Key = Modifiers | Keys.Oemplus },
            new { Volume = "Volume down 10%", Existing = "Practice > Bookmark this position", Key = Modifiers | Keys.OemMinus },
            new { Volume = "Mute or unmute playback", Existing = "Playback > Current playback speed", Key = Modifiers | Keys.Space },
            new { Volume = "Current playback volume", Existing = "Playback > Play checked parts (M)", Key = Modifiers | Keys.OemPeriod }
        };
        try
        {
            pathField.SetValue(null, path);
            using (var reader = ReaderProbeSetup.Create())
            {
                var actions = Actions(reader);
                foreach (var command in commands)
                {
                    var action = actions["Playback > " + command.Volume];
                    Check(action.Key == command.Key && action.Item.ShortcutKeys == command.Key,
                        command.Volume + " has its factory shortcut");
                }
                var volume = typeof(ReaderForm).GetField("playbackVolume", Fields);
                Check(Press(reader, Modifiers | Keys.OemMinus) && (int)volume.GetValue(reader) == 90,
                    "Volume down dispatches once");
                Check(Press(reader, Modifiers | Keys.Oemplus) && (int)volume.GetValue(reader) == 100,
                    "Volume up dispatches once");
                Check(Press(reader, Modifiers | Keys.Space) &&
                    (bool)typeof(ReaderForm).GetField("playbackMuted", Fields).GetValue(reader),
                    "Mute toggles music playback");
                Check(Press(reader, Modifiers | Keys.OemPeriod), "Current volume is available directly");
            }
            var saved = commands.ToDictionary(command => command.Existing, command => (int)command.Key);
            File.WriteAllText(path, new JavaScriptSerializer().Serialize(saved));
            using (var reader = ReaderProbeSetup.Create())
            {
                var actions = Actions(reader);
                foreach (var command in commands)
                {
                    var existing = actions[command.Existing];
                    var volume = actions["Playback > " + command.Volume];
                    Check(existing.Key == command.Key && existing.Item.ShortcutKeys == command.Key &&
                        volume.Key == Keys.None && volume.Item.ShortcutKeys == Keys.None,
                        command.Existing + " keeps its personal shortcut");
                }
                Check(Press(reader, Modifiers | Keys.Space) &&
                    !(bool)typeof(ReaderForm).GetField("playbackMuted", Fields).GetValue(reader),
                    "Saved speed report handles the key without muting music");
                actions["Playback > Mute or unmute playback"].Item.PerformClick();
                Check((bool)typeof(ReaderForm).GetField("playbackMuted", Fields).GetValue(reader),
                    "The mute menu still works when its factory key is occupied");
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
        finally { pathField.SetValue(null, oldPath); File.Delete(path); }
    }
}
