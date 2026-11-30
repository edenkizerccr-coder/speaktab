using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using AccessibleGuitarTabReader;
class AppGuidanceProbe
{
    static BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
    static object Field(object o, string name) { return o.GetType().GetField(name, flags).GetValue(o); }
    static object Call(object o, string name, params object[] args) { return o.GetType().GetMethod(name, flags).Invoke(o, args); }
    static void Check(bool condition, string text) { if (!condition) throw new Exception(text); Console.WriteLine("PASS: " + text); }
    static string Query(ReaderForm r, string name, object args) { return (string)Call(r, "ReadLiveLessonTool", name, new JavaScriptSerializer().Serialize(args)); }
    static string Act(ReaderForm r, string action, int measure = 0, int end = 0, CancellationToken token = default(CancellationToken))
    { var args = new Dictionary<string, object> { { "action", action } }; if (measure != 0) args["measure"] = measure; if (end != 0) args["end_measure"] = end; return ((Task<string>)Call(r, "HandleLiveLessonActionAsync", "reader_action", new JavaScriptSerializer().Serialize(args), "", token)).GetAwaiter().GetResult(); }
    static int Position(ReaderForm r) { return (int)Call(r, "SelectedGlobalIndex"); }
    [STAThread] static int Main(string[] arguments)
    {
        var storage = typeof(ReaderForm).GetField("ShortcutSettingsPathOverride", BindingFlags.NonPublic | BindingFlags.Static);
        try {
            if (arguments.Length == 2) {
                string extracted = SpeakTabUpdates.Extract(arguments[0], arguments[1], typeof(ReaderForm).Assembly.GetName().Version);
                Check(File.Exists(extracted), "Actual complete distribution extracts through the updater's path and version validation");
                return 0;
            }
            Application.EnableVisualStyles();
            string folder = Path.GetFullPath(Path.Combine("work", "app-guidance-" + Guid.NewGuid().ToString("N"))); Directory.CreateDirectory(folder);
            storage.SetValue(null, Path.Combine(folder, "keys.json"));
            string path = Path.Combine(folder, "original.txt"), music = "App guidance original\ne|--0--2--|--3--5--|\nB|--------|--------|\nG|--------|--------|\nD|--------|--------|\nA|--------|--------|\nE|--------|--------|"; File.WriteAllText(path, music);
            foreach (string document in SpeakTabAppGuide.Documents) {
                string content = SpeakTabAppGuide.Document(document);
                Check(content.Length > 500, "Complete embedded reference exists: " + document);
                string page = SpeakTabAppGuide.ManualPage(document, Math.Max(0, content.Length - 50));
                Check(page.EndsWith(content.Substring(Math.Max(0, content.Length - 50))), "Final page is reachable without truncation: " + document);
            }
            Check(ReleaseHelp.Documents.All(name => SpeakTabUpdates.Allowed(name)), "Updater accepts every shipped public help document and remains an explicit allowlist");
            Check(SpeakTabUpdates.ManualUpdateHelp.Contains("extract EVERYTHING into a new folder") && SpeakTabUpdates.ManualUpdateHelp.Contains("10.14.11"), "Manual update instructions explain the older guide-file issue and complete extraction");
            using (var updateWindow = new UpdateForm())
                Check(updateWindow.Controls.OfType<FlowLayoutPanel>().SelectMany(p => p.Controls.Cast<Control>()).OfType<Button>().Any(b => b.AccessibleName == "Open official SpeakTab downloads for a manual update"), "Update window provides a labelled manual-download fallback without starting a download");
            Check(SpeakTabAppGuide.ManualPage(-1).Contains("outside"), "Invalid manual offsets are refused");
            var config = new JavaScriptSerializer().Serialize(LiveGuitarTeacher.SessionConfiguration("marin", "Original test context"));
            Check(config.Contains("get_app_help") && config.Contains("get_app_manual") && config.Contains("reader_action") && config.Contains("additionalProperties"), "Live session exposes app reference and bounded reader tools");
            Check(config.Contains("guidance questions") || config.Contains("Guidance questions"), "Live instructions distinguish a guidance question from an action request");
            using (var r = ReaderProbeSetup.Create()) {
                r.GetType().GetField("practiceStorageOverride", flags).SetValue(r, folder);
                Check(Query(r, "get_app_help", new { query = "shortcuts" }).Contains("Customize keyboard shortcuts"), "App help works before music is loaded");
                Check(Act(r, "next measure").Contains("Open music first"), "Empty reading refuses movement honestly");
                Check(Query(r, "get_app_manual", new { document = "feature_walkthrough", start_character = 0 }).Contains("fourteen local lessons"), "Full current walkthrough is available to the teacher");
                r.OpenPath(path); r.Show(); Application.DoEvents();
                var split = (Form)Field(r, "chatWindow"); split.Show(r);
                var chat = (MainChatPanel)Field(r, "mainChat"); var guide = Field(chat, "guide"); var question = (TextBox)Field(guide, "question"); question.Focus();
                Check(question.Focused, "Test starts inside the existing conversation");
                var fake = new LiveGuitarTeacher(() => Task.FromResult("Test context"));
                guide.GetType().GetField("teacher", flags).SetValue(guide, fake); bool ended = false; fake.Ended += delegate { ended = true; };
                try {
                    int first = Position(r); Query(r, "get_app_help", new { query = "loop measures" });
                    Check(Position(r) == first && question.Focused, "App instruction lookup does not move music or leave conversation");
                    var all = (List<ReaderShortcutAction>)Field(r, "readerShortcutActions"); var loop = all.Single(a => a.Id == "Practice > Loop current measure");
                    loop.Key = Keys.Control | Keys.Alt | Keys.Shift | Keys.F11; Call(r, "ApplyReaderShortcuts");
                    string help = Query(r, "get_app_help", new { query = "Loop current measure" });
                    Check(help.Contains("Direct shortcut " + ReaderShortcutAction.KeyText(loop.Key)), "Teacher sees the actual reassigned key, not only its factory default");
                    loop.Key = Keys.None; Call(r, "ApplyReaderShortcuts");
                    Check(Query(r, "get_app_help", new { query = "Loop current measure" }).Contains("Practice > Loop current measure. Direct shortcut unassigned"), "Teacher sees a cleared shortcut as unassigned");
                    Act(r, "next beat"); Check(Position(r) == first + 1 && question.Focused && split.Visible, "Live action moves one beat while keeping chat visible and focused");
                    Act(r, "previous beat"); Check(Position(r) == first, "Live action returns one beat");
                    Act(r, "next measure"); Check(Position(r) == 2, "Live action uses actual source measure navigation");
                    string absent = Act(r, "jump to measure", 999); Check(absent.Contains("not present") && Position(r) == 2, "Missing measure does not move or claim success");
                    Act(r, "jump to measure", 1); Check(Position(r) == 0, "Explicit measure jump works");
                    Act(r, "set loop start"); Act(r, "next beat"); Act(r, "set loop end"); Check((bool)Field(r, "loopEnabled"), "Conversation sets inclusive beat loop through the existing practice actions");
                    Act(r, "clear loop"); Check(!(bool)Field(r, "loopEnabled"), "Conversation clears repeat");
                    Act(r, "bookmark here"); int bookmark = Position(r); Act(r, "previous beat"); Act(r, "go to bookmark"); Check(Position(r) == bookmark, "Conversation bookmark returns to the same source position");
                    string invalid = Act(r, "loop measures", 2, 1); Check(invalid.Contains("unchanged") && !(bool)Field(r, "loopEnabled"), "Invalid loop endpoints preserve the loop state");
                    Check(Act(r, "open file").Contains("not supported"), "Reader action cannot invoke arbitrary file or account operations");
                    bool cancelled = false; int before = Position(r); try { Act(r, "next beat", 0, 0, new CancellationToken(true)); } catch (OperationCanceledException) { cancelled = true; }
                    Check(cancelled && Position(r) == before, "Cancelled live action does not navigate");
                    Check(!ended && Object.ReferenceEquals(Field(guide, "teacher"), fake), "Reader actions preserve the same live teacher connection");
                    string regular = (string)Call(r, "BuildMainChatPrompt", "How do I loop measures in SpeakTab?", false);
                    Check(regular.Contains("REGULAR ANSWER MODE") && regular.Contains("CURRENT COMMAND KEYS"), "Regular typed/spoken answers receive app knowledge and truthful action limits");
                    Act(r, "prepare test report"); Application.DoEvents(); var report = (FeatureTestReportForm)Field(r, "featureTestReport");
                    Check(report != null && report.Visible && report.ReportText.Contains("Result: Not tested") && !ended, "Optional report opens locally without sending or ending the lesson"); report.Close();
                    Check(File.ReadAllText(path) == music, "App guidance and actions preserve original source music");
                } finally { guide.GetType().GetField("teacher", flags).SetValue(guide, null); fake.Dispose(); }
            }
            Check(FeatureTestReportForm.Areas.All(a => FeatureTestReportForm.Template().Contains(a)), "Optional report includes every test area with no preclaimed passes");
            Check(FeatureTestReportForm.EmailDraftUri().StartsWith("mailto:" + ReportEmail.Recipient) && FeatureTestReportForm.EmailDraftUri().Contains("subject="), "Optional email uses the existing verified recipient and a draft URI");
            Console.WriteLine("App guide, complete references, navigation, conversation continuity and report checks passed. No live API, microphone, physical screen reader or email send was used.");
            return 0;
        } catch (Exception ex) { Console.WriteLine(ex.GetBaseException()); return 1; }
        finally { storage.SetValue(null, null); }
    }
}
