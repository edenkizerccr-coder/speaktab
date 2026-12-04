using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class PianoShortcutIdMigrationProbe
{
    static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    [STAThread]
    static int Main()
    {
        var overrideField = typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",
            BindingFlags.Static | BindingFlags.NonPublic);
        object previousOverride = overrideField.GetValue(null);
        try
        {
            string path = Path.Combine(Path.GetTempPath(),
                "piano-shortcut-migration-" + Guid.NewGuid().ToString("N") + ".json");
            var previousKey = Keys.Control | Keys.Alt | Keys.Shift | Keys.F6;
            var nextKey = Keys.Control | Keys.Alt | Keys.Shift | Keys.F7;
            File.WriteAllText(path,
                "{\"Navigate > Piano staff > Previous beat on selected staff\":" + (int)previousKey +
                ",\"Navigate > Piano staff > Next beat on selected staff\":" + (int)nextKey + "}");
            overrideField.SetValue(null, path);
            using (var reader = ReaderProbeSetup.Create())
            {
                var actions = (List<ReaderShortcutAction>)typeof(ReaderForm)
                    .GetField("readerShortcutActions", BindingFlags.Instance | BindingFlags.NonPublic)
                    .GetValue(reader);
                var previous = actions.Single(action => action.Id ==
                    "Navigate > Piano staff > Previous written note or rest on selected staff");
                var next = actions.Single(action => action.Id ==
                    "Navigate > Piano staff > Next written note or rest on selected staff");
                Check(previous.Key == previousKey && next.Key == nextKey,
                    "Saved selected-staff shortcuts survive the action label change");
                Check(actions.All(action => !action.Id.EndsWith("beat on selected staff", StringComparison.Ordinal)),
                    "Renamed actions do not leave duplicate old shortcut entries");
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
        finally { overrideField.SetValue(null, previousOverride); }
    }
}
