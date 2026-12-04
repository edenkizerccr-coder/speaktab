using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class HelpMenuOrder188Probe
{
    [STAThread]
    private static int Main()
    {
        try
        {
            typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",
                BindingFlags.Static | BindingFlags.NonPublic).SetValue(null,
                    Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json"));
            using (var reader = ReaderProbeSetup.Create())
            {
                var help = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>()
                    .Single(item => Plain(item) == "Help");
                var items = help.DropDownItems.OfType<ToolStripMenuItem>().ToArray();
                var expected = new[]
                {
                    "Guided tutorials...", "User guide", "Braille music course (8)...",
                    "Keyboard", "Find a command...", "Voice control phrases (X)",
                    "Check for updates", "Report a bug / email the developer"
                };
                Check(items.Select(Plain).SequenceEqual(expected),
                    "Help follows learning, reference, then support order");
                Check(help.DropDownItems[6] is ToolStripSeparator,
                    "Updates and problem reporting have their own section");

                Check(Route(items[0], 'G') &&
                    items[0].ShortcutKeys == (Keys.Control | Keys.Shift | Keys.H),
                    "Alt+H,G and Ctrl+Shift+H open Guided tutorials");
                Check(Route(items[1], 'U') &&
                    items[1].ShortcutKeys == (Keys.Control | Keys.Shift | Keys.U),
                    "Alt+H,U and Ctrl+Shift+U open User guide");
                Check(Route(items[2], '8'), "Alt+H,8 opens the Braille music course");
                Check(Route(items[3], 'K'), "Alt+H,K opens Keyboard");
                Check(Route(items[4], 'F') &&
                    items[4].ShortcutKeys == (Keys.Control | Keys.Alt | Keys.P),
                    "Alt+H,F and Ctrl+Alt+P open Find a command");
                Check(Route(items[5], 'X') &&
                    items[5].ShortcutKeys == (Keys.Control | Keys.Shift | Keys.X),
                    "Alt+H,X and Ctrl+Shift+X open Voice control phrases");
                Check(Route(items[6], 'E'), "Alt+H,E checks for updates");
                Check(Route(items[7], 'B') &&
                    items[7].ShortcutKeys == (Keys.Control | Keys.Shift | Keys.B),
                    "Alt+H,B and Ctrl+Shift+B open problem reporting");

                var keyboard = items[3].DropDownItems.OfType<ToolStripMenuItem>().ToArray();
                Check(keyboard.Length == 1 &&
                    Plain(keyboard[0]) == "Complete keyboard reference" &&
                    Route(keyboard[0], 'C'),
                    "Help > Keyboard shows only the complete reference");
                var aliases = (System.Collections.Generic.Dictionary<char, ToolStripMenuItem>)
                    items[3].DropDown.GetType().GetField("oldCommands", BindingFlags.NonPublic | BindingFlags.Instance)
                    .GetValue(items[3].DropDown);
                Check(aliases.ContainsKey('H') &&
                    Plain(aliases['H']) == "Help for focused control" && aliases['H'].ShortcutKeys == Keys.F1,
                    "Alt+H,K,H remains a hidden F1 help route");
                CheckHelpOpen(reader, delegate {
                    return (bool)items[3].DropDown.GetType()
                        .GetMethod("ProcessMnemonic", BindingFlags.NonPublic | BindingFlags.Instance)
                        .Invoke(items[3].DropDown, new object[] { 'H' });
                }, "Alt+H,K,H opens focused help");
                CheckHelpOpen(reader, delegate { return PressF1(reader); }, "Reader F1 opens focused help");
            }
            using (var composer = new ScoreComposerForm())
                CheckHelpOpen(composer, delegate { return PressF1(composer); }, "Composer F1 opens focused help");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
    }

    private static string Plain(ToolStripMenuItem item)
    {
        return item.Text.Replace("&", "");
    }

    private static bool Route(ToolStripMenuItem item, char letter)
    {
        return item.Text.ToUpperInvariant().Contains("&" + letter) &&
            (item.AccessibleDescription ?? "").Contains("then " + letter);
    }

    private static bool PressF1(Form form)
    {
        object[] args = { Message.Create(form.Handle, 0x0100, IntPtr.Zero, IntPtr.Zero), Keys.F1 };
        return (bool)form.GetType().GetMethod("ProcessCmdKey", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(form, args);
    }

    private static void CheckHelpOpen(Form form, Func<bool> invoke, string description)
    {
        form.Show(); Application.DoEvents();
        bool opened = false;
        using (var timer = new Timer { Interval = 25 })
        {
            timer.Tick += delegate {
                var help = Application.OpenForms.Cast<Form>().FirstOrDefault(item => item.GetType().Name == "HelpForm");
                if (help == null) return;
                opened = true;
                timer.Stop(); help.Close();
            };
            timer.Start();
            bool handled = invoke();
            timer.Stop();
            Check(handled && opened, description);
        }
    }

    private static void Check(bool passed, string description)
    {
        if (!passed) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }
}
