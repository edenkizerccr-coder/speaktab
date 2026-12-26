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


    private static void CheckRestoredStart()
    {
        string folder = Path.Combine(Path.GetTempPath(),"playback-origin-" + Guid.NewGuid());
        Directory.CreateDirectory(folder);
        string source = Path.Combine(folder,"timing.musicxml");
        string note="<note><pitch><step>D</step><octave>4</octave></pitch><duration>1</duration><type>quarter</type></note>";
        File.WriteAllText(source,"<score-partwise><part-list><score-part id='P'><part-name>Piano</part-name></score-part></part-list><part id='P'><measure number='1'><attributes><divisions>1</divisions></attributes>"+String.Concat(Enumerable.Repeat(note,4))+"</measure></part></score-partwise>");
        var readerType = typeof(ReaderForm);
        using(var first=ReaderProbeSetup.Create())
        {
            readerType.GetField("practiceStorageOverride",Fields).SetValue(first,folder);
            first.OpenPath(source);
            readerType.GetMethod("GoToGlobalPosition",Fields).Invoke(first,new object[]{2,false});
            readerType.GetMethod("SavePracticePosition",Fields).Invoke(first,null);
        }
        using(var reopened=ReaderProbeSetup.Create())
        {
            readerType.GetField("practiceStorageOverride",Fields).SetValue(reopened,folder);
            reopened.OpenPath(source);
            Check((int)readerType.GetMethod("SelectedGlobalIndex",Fields).Invoke(reopened,null)==2,
                "The saved reader position reopens at beat three");
            var range=readerType.GetMethod("PlaybackRange",Fields);
            var bounds=new object[]{0,0};
            range.Invoke(reopened,bounds);
            Check((int)bounds[0]==0 && (int)bounds[1]==-1,
                "Fresh playback starts at the beginning despite the restored mid-measure reading position");
            var chart=(BeatChart)readerType.GetField("beatChart",Fields).GetValue(reopened);
            var plan=typeof(GuitarPlayback).GetMethod("PlanReading",BindingFlags.Static|BindingFlags.NonPublic);
            var full=(GuitarPlaybackPlan)plan.Invoke(null,new object[]{chart,null,chart.OpenMidiNotes,bounds[0],1d,120,false,bounds[1],false});
            Check(full.Positions.Count==4 && full.Positions[0].Index==0 && full.Sounds.Count==4,"Complete score playback retains the opening notes");
            Press(reopened,Keys.Control|Keys.Shift|Keys.D1);
            range.Invoke(reopened,bounds);
            Check((int)bounds[0]==0 && (int)bounds[1]==-1,"Setting just a loop start keeps ordinary Play at the beginning");
            readerType.GetMethod("GoToGlobalPosition",Fields).Invoke(reopened,new object[]{3,false});
            Press(reopened,Keys.Control|Keys.Shift|Keys.D2);
            range.Invoke(reopened,bounds);
            Check((int)bounds[0]==2 && (int)bounds[1]==4,"An enabled loop keeps the exact selected start and inclusive last beat");
            var loop=(GuitarPlaybackPlan)plan.Invoke(null,new object[]{chart,null,chart.OpenMidiNotes,bounds[0],1d,120,false,bounds[1],false});
            Check(loop.Positions.Select(p=>p.Index).SequenceEqual(new[]{2,3}) && loop.Sounds.First().Start==0,"The first loop attack plays immediately");
            Press(reopened,Keys.Control|Keys.Shift|Keys.D0);
            range.Invoke(reopened,bounds);
            Check((int)bounds[0]==0 && (int)bounds[1]==-1 && (int)readerType.GetMethod("SelectedGlobalIndex",Fields).Invoke(reopened,null)==3,
                "Clearing the loop restores full playback without moving the reading cursor");
        }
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
            CheckRestoredStart();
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
