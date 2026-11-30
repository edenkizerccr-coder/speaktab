using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class SearchOpenProbe
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static void Check(bool pass, string message)
    {
        if (!pass) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }
    private static FieldInfo Field(object target, string name)
    {
        FieldInfo field = target.GetType().GetField(name, Private);
        if (field == null) throw new Exception("Missing field " + name);
        return field;
    }
    private static T Get<T>(object target, string name) { return (T)Field(target, name).GetValue(target); }
    private static void Set(object target, string name, object value) { target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).SetValue(target, value); }
    private static void RunTask(object target, string method)
    {
        var task = (Task)target.GetType().GetMethod(method, Private).Invoke(target, method == "DownloadSelectedAsync" ? new object[] { false } : new object[0]);
        DateTime limit = DateTime.UtcNow.AddSeconds(15);
        while (!task.IsCompleted && DateTime.UtcNow < limit) { Application.DoEvents(); Thread.Sleep(10); }
        Check(task.IsCompleted, method + " finished");
        task.GetAwaiter().GetResult();
    }
    private static object Source(TabSearchForm form, string domain)
    {
        return Get<ComboBox>(form, "sourceBox").Items.Cast<object>()
            .First(item => (string)item.GetType().GetField("Domain").GetValue(item) == domain);
    }
    private static void AddTabResult(TabSearchForm form, object source, string url, bool browserOnly)
    {
        var type = typeof(TabSearchForm).GetNestedType("TabLink", BindingFlags.NonPublic);
        object link = Activator.CreateInstance(type, true);
        Set(link, "Source", source); Set(link, "Title", "Original fixture");
        Set(link, "Url", url); Set(link, "Kind", browserOnly ? "website" : "text tab");
        Set(link, "AccessType", "Free"); Set(link, "BrowserOnly", browserOnly);
        Set(link, "ContentType", browserOnly ? "Website page" : "Text TAB");
        var rows = Get<ListBox>(form, "linksBox"); rows.Items.Add(link); rows.SelectedIndex = 0;
    }
    [STAThread]
    private static int Main()
    {
        try
        {
            string folder = Path.Combine(Path.GetTempPath(), "SpeakTab-search-open-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            string tabText = "Fixture\ne|--0--2--3--|\nB|-----------|\nG|-----------|\nD|-----------|\nA|-----------|\nE|-----------|";
            string tabPath;
            using (var form = new TabSearchForm())
            {
                string address = "https://gtptabs.com/probe/example.txt";
                var page = new SongDownloadPage { Url = address, ChartText = tabText, Material = "Text TAB" };
                Field(form, "InspectPageForTest").SetValue(form,
                    new Func<string, CancellationToken, Task<SongDownloadPage>>((url, token) => Task.FromResult(page)));
                Field(form, "SavePageForTest").SetValue(form,
                    new Func<SongDownloadPage, string, bool, string>((music, title, text) => SongDownloads.Save(music, title, folder, text)));
                AddTabResult(form, Source(form, "gtptabs.com"), address, false);
                RunTask(form, "DownloadSelectedAsync");
                tabPath = form.DownloadedFilePath;
                Check(tabPath != null && File.Exists(tabPath) && File.ReadAllText(tabPath) == tabText,
                    "Enter on an importable tab result saves the selected music file and returns its open path");
            }
            using (var form = new TabSearchForm())
            {
                string opened = null;
                Field(form, "BrowserLauncherForTest").SetValue(form,
                    new Func<string, string, bool>((url, label) => { opened = url; return true; }));
                AddTabResult(form, Source(form, "ultimate-guitar.com"), "https://www.ultimate-guitar.com/search.php", true);
                RunTask(form, "DownloadSelectedAsync");
                Check(opened != null && Get<TextBox>(form, "statusBox").Text.Contains("No score was saved") &&
                    Get<TextBox>(form, "statusBox").Text.Contains("website page") && form.DownloadedFilePath == null,
                    "website-only tab result opens a page and explicitly says no score was saved");
            }
            string scorePath;
            using (var form = new ScoreLookupForm())
            {
                Get<ComboBox>(form, "source").SelectedIndex = 1;
                string address = "https://raw.githubusercontent.com/OpenScore/Lieder/main/probe.musicxml";
                var result = new ScoreLookupResult { Composer = "Fixture", Title = "Original score", Description = "Test score" };
                result.Files.Add(new ScoreLookupFile { Name = "MusicXML — full score", Url = address });
                var rows = Get<ListBox>(form, "results"); rows.Items.Add(result); rows.SelectedIndex = 0;
                byte[] bytes = File.ReadAllBytes(Path.Combine("Samples", "01-Piano.musicxml"));
                Field(form, "FileDownloadForTest").SetValue(form,
                    new Func<string, CancellationToken, Task<SongDownloadPage>>((url, token) => Task.FromResult(
                        new SongDownloadPage { Url = url, Extension = ".musicxml", FileBytes = bytes, Material = "MusicXML score" })));
                Field(form, "SaveFileForTest").SetValue(form,
                    new Func<SongDownloadPage, string, string>((page, title) => SongDownloads.Save(page, title, folder, false)));
                RunTask(form, "DownloadAsync");
                scorePath = form.DownloadedFilePath;
                Check(scorePath != null && File.Exists(scorePath) && File.ReadAllBytes(scorePath).SequenceEqual(bytes),
                    "Enter on an OpenScore result saves the selected MusicXML file and returns its open path");
            }
            using (var form = new ScoreLookupForm())
            {
                string opened = null;
                form.BrowserOpenOverride = url => opened = url;
                RunTask(form, "SearchAsync");
                Check(opened != null && Get<TextBox>(form, "status").Text.Contains("No score was opened or saved"),
                    "website score search opens a page and explicitly says no score opened in SpeakTab");
            }
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.OpenPath(tabPath);
                Check(Get<ListView>(reader, "eventList").Items.Count > 0 &&
                    Get<TextBox>(reader, "statusBox").Text.Contains("3 tab note groups"),
                    "the selected tab path opens as a playable text-tab reading");
                reader.OpenPath(scorePath);
                Check(Get<BeatChart>(reader, "beatChart") != null, "the selected OpenScore MusicXML path opens as a playable reading");
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
