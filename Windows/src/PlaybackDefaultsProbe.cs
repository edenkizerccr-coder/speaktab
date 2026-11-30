using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class PlaybackDefaultsProbe
{
    private static readonly BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    [STAThread]
    private static void Main()
    {
        string folder = Path.Combine(Path.GetTempPath(), "speak-tab-defaults-" + Guid.NewGuid());
        Directory.CreateDirectory(folder);
        using (var reader = ReaderProbeSetup.Create())
        {
            Set(reader, "practiceStorageOverride", folder);
            Set(reader, "playbackSpeed", 120);
            using (var timer = new Timer { Interval = 30 })
            {
                timer.Tick += delegate
                {
                    var dialog = Application.OpenForms.OfType<Form>().FirstOrDefault(f => f.Text == "Default playback settings");
                    if (dialog == null) return;
                    timer.Stop();
                    var controls = dialog.Controls[0].Controls;
                    controls.OfType<NumericUpDown>().Single(c => c.AccessibleName == "Playback speed percent").Value = 75;
                    controls.OfType<NumericUpDown>().Single(c => c.AccessibleName == "Practice beats per minute").Value = 80;
                    controls.OfType<CheckBox>().Single(c => c.Text.StartsWith("Steady down-strums")).Checked = false;
                    controls.OfType<CheckBox>().Single(c => c.Text == "Enhanced acoustic guitar sound").Checked = true;
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };
                timer.Start();
                PlaybackMenu(reader).Single(i => i.Text.StartsWith("Default speed")).PerformClick();
            }
            Check((int)Get(reader, "playbackSpeed") == 120, "Saving defaults must leave the open reading alone.");
            PlaybackMenu(reader).Single(i => i.Text == "Apply playback defaults to this reading").PerformClick();
            CheckDefaults(reader);
        }
        using (var restarted = ReaderProbeSetup.Create())
        {
            Set(restarted, "practiceStorageOverride", folder);
            Call(restarted, "LoadPracticePreferences");
            CheckDefaults(restarted);

            string tab = Path.Combine(folder, "test.tab");
            File.WriteAllText(tab, "e|--0--2--|\nB|--------|\nG|--------|\nD|--------|\nA|--------|\nE|--------|\n");
            Set(restarted, "playbackSpeed", 110);
            restarted.OpenPath(tab);
            CheckDefaults(restarted);

            Set(restarted, "playbackSpeed", 130);
            Call(restarted, "SavePracticePosition");
            Set(restarted, "playbackSpeed", 75);
            Call(restarted, "RestorePracticePosition");
            Check((int)Get(restarted, "playbackSpeed") == 130, "Saved reading speed must take precedence.");
            Call(restarted, "StartNewTab");
            CheckDefaults(restarted);
        }
        Console.WriteLine("Playback defaults persist, apply to new readings and preserve saved reading settings.");
    }

    private static ToolStripMenuItem[] PlaybackMenu(ReaderForm reader)
    {
        var settings = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(i => i.Text == "&Settings");
        return settings.DropDownItems.OfType<ToolStripMenuItem>()
            .Single(i => i.Text == "&Playback and practice").DropDownItems.OfType<ToolStripMenuItem>().ToArray();
    }

    private static void CheckDefaults(ReaderForm reader)
    {
        Check((int)Get(reader, "playbackSpeed") == 75 && (int)Get(reader, "practiceBpm") == 80 &&
            !(bool)Get(reader, "practiceStrum") && (bool)Get(reader, "enhancedGuitarSound"), "Expected applied defaults.");
    }

    private static void Check(bool ok, string detail) { if (!ok) throw new Exception(detail); }
    private static object Get(ReaderForm reader, string member) { return typeof(ReaderForm).GetField(member, Hidden).GetValue(reader); }
    private static void Set(ReaderForm reader, string member, object value) { typeof(ReaderForm).GetField(member, Hidden).SetValue(reader, value); }
    private static object Call(ReaderForm reader, string member) { return typeof(ReaderForm).GetMethod(member, Hidden).Invoke(reader, null); }
}
