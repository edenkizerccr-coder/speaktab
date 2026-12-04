using System;
using System.Linq;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class MenuInventory162Probe
{
    [STAThread]
    private static void Main()
    {
        typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",
            System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)
            .SetValue(null, System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid() + ".json"));
        using (var reader = ReaderProbeSetup.Create())
        {
            // Interface language is added in ReaderForm.OnShown, so inspect the
            // same menu a person receives after the window first appears.
            reader.Show();
            Application.DoEvents();
            Console.WriteLine("Route\tAccess keys\tDirect shortcut\tAccessible description");
            Print(reader.MainMenuStrip.Items, "", "");
        }
    }

    private static void Print(ToolStripItemCollection items, string parent, string keys)
    {
        foreach (var item in items.OfType<ToolStripMenuItem>())
        {
            string name = item.Text.Replace("&", "");
            int mark = item.Text.IndexOf('&');
            string key = mark >= 0 && mark + 1 < item.Text.Length
                ? char.ToUpperInvariant(item.Text[mark + 1]).ToString() : "";
            string path = parent.Length == 0 ? name : parent + " > " + name;
            string route = keys.Length == 0 ? "Alt+" + key : keys + ", " + key;
            string direct = item.ShortcutKeys == Keys.None
                ? item.ShortcutKeyDisplayString
                : ReaderShortcutAction.KeyText(item.ShortcutKeys);
            Console.WriteLine(path + "\t" + route + "\t" + direct + "\t" +
                (item.AccessibleDescription ?? ""));
            Print(item.DropDownItems, path, route);
        }
    }
}
