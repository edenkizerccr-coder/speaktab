using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class SettingsArrow168Probe
{
    private static ToolStripMenuItem Item(ToolStripItemCollection items, string name)
    {
        return items.OfType<ToolStripMenuItem>().Single(i => i.Text.Replace("&", "") == name);
    }

    private static void Check(bool result, string description)
    {
        if (!result) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }

    private static void CheckRightArrow(Form owner, string window)
    {
        var menu = owner.MainMenuStrip;
        var settings = Item(menu.Items, "Settings");
        var help = Item(menu.Items, "Help");
        var reading = Item(settings.DropDownItems, "Reading");
        Check(settings.DropDown.GetType().Name == "SettingsGroupDropDown",
            window + " uses the Settings keyboard handler");
        owner.Activate();
        owner.BringToFront();
        menu.Focus();
        settings.Select();
        settings.ShowDropDown();
        reading.Select();
        Check(settings.DropDown.Visible && reading.Selected,
            window + " highlights a first-level Settings group");
        var process = settings.DropDown.GetType().GetMethod("ProcessCmdKey",
            BindingFlags.Instance | BindingFlags.NonPublic);
        object[] args = { Message.Create(settings.DropDown.Handle, 0x0100,
            new IntPtr((int)Keys.Right), IntPtr.Zero), Keys.Right };
        Check(process != null && (bool)process.Invoke(settings.DropDown, args),
            window + " handles Right Arrow on the first-level Settings list");
        Check(help.DropDown.Visible && !settings.DropDown.Visible,
            window + " Right Arrow opens the next top-level Help menu");
        help.HideDropDown();
        Application.DoEvents();
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            using (var reader = ReaderProbeSetup.Create())
            using (var composer = new ScoreComposerForm())
            {
                reader.ShowInTaskbar = false;
                reader.Opacity = 0;
                reader.Show();
                Application.DoEvents();
                composer.ShowInTaskbar = false;
                composer.Opacity = 1;
                composer.Show(reader);
                Application.DoEvents();
                CheckRightArrow(composer, "Composer");
                composer.Close();
                Application.DoEvents();
                CheckRightArrow(reader, "Reader");
                reader.Close();
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetBaseException());
            return 1;
        }
    }
}
