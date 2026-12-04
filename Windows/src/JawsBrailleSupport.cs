using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    internal static class JawsBrailleSupport
    {
        internal static void Install(IWin32Window owner)
        {
            string caption = Loc.T("Set up Braille for JAWS");
            string app = Path.GetFileNameWithoutExtension(Application.ExecutablePath);
            if (app != "SpeakTab" && app != "SpeakTabBrailleMusic")
            {
                MessageBox.Show(owner, Loc.T("Open SpeakTab.exe from the Windows package to set up Braille."),
                    caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                string profile = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var ready = new List<string>();
                var custom = new List<string>();
                foreach (string version in new[] { "2026", "2027" })
                {
                    string settings = Path.Combine(profile, "Freedom Scientific", "JAWS", version, "Settings", "enu");
                    if (!Directory.Exists(settings)) continue;
                    string target = Path.Combine(settings, app + ".jsb");
                    byte[] bytes;
                    using (Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("SpeakTab.JAWS." + version))
                    using (var copy = new MemoryStream())
                    {
                        resource.CopyTo(copy);
                        bytes = copy.ToArray();
                    }
                    if (File.Exists(target) && !File.ReadAllBytes(target).SequenceEqual(bytes))
                    {
                        custom.Add("JAWS " + version);
                        continue;
                    }
                    if (!File.Exists(target))
                    {
                        using (var file = new FileStream(target, FileMode.CreateNew, FileAccess.Write))
                            file.Write(bytes, 0, bytes.Length);
                    }
                    ready.Add("JAWS " + version);
                }
                var message = new List<string>();
                if (ready.Count > 0)
                    message.Add(Loc.T("Braille setup is ready for ") + String.Join(" and ", ready) +
                        Loc.T(". Reopen SpeakTab and press Alt+Shift+B from the score."));
                if (custom.Count > 0)
                    message.Add(Loc.T("Existing SpeakTab scripts are installed for ") + String.Join(" and ", custom) +
                        Loc.T(". Ask the author of those scripts to integrate SpeakTab's Braille support."));
                if (message.Count == 0)
                    message.Add(Loc.T("Start JAWS 2026 or 2027 with this Windows account, then run this setup again."));
                MessageBox.Show(owner, String.Join(Environment.NewLine + Environment.NewLine, message),
                    caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception error)
            {
                MessageBox.Show(owner, Loc.T("Braille setup could not be completed. ") + error.Message,
                    caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
