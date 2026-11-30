using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

internal static class ConversationReturnProbe
{
    private static bool DispatchCommandKey(Control receiver, Control focused, Keys shortcut)
    {
        // WinForms passes this key data from its message preprocessing stage
        // to ProcessCmdKey. This avoids injecting keystrokes into the desktop.
        Message message = Message.Create(focused.Handle, 0x100,
            new IntPtr((int)(shortcut & Keys.KeyCode)), IntPtr.Zero);
        object[] args = { message, shortcut };
        MethodInfo process = receiver.GetType().GetMethod("ProcessCmdKey",
            BindingFlags.NonPublic | BindingFlags.Instance);
        return (bool)process.Invoke(receiver, args);
    }
    private static readonly BindingFlags Flags = BindingFlags.NonPublic | BindingFlags.Instance;
    private static object Get(object target, string name)
    {
        return target.GetType().GetField(name, Flags).GetValue(target);
    }
    private static object Call(object target, string name, params object[] args)
    {
        return target.GetType().GetMethod(name, Flags).Invoke(target, args);
    }
    private static void Check(bool yes, string name)
    {
        if (!yes) throw new Exception(name);
        Console.WriteLine("PASS: " + name);
    }
    private static Button FindReturnButton(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            Button button = child as Button;
            if (button != null && button.AccessibleName != null && button.AccessibleName.StartsWith("Return to score, Control 2",StringComparison.Ordinal)) return button;
            Button nested = FindReturnButton(child);
            if (nested != null) return nested;
        }
        return null;
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            string dir = Path.GetFullPath("work/FeatureAudit1020/ConversationReturnFix/ProbeData");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "conversation-return.txt");
            File.WriteAllText(path,
                "Test score\ne|--0--|--1--|--2--|\nB|--0--|--1--|--2--|\n" +
                "G|-----|-----|-----|\nD|-----|-----|-----|\n" +
                "A|-----|-----|-----|\nE|-----|-----|-----|\n");
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.GetType().GetField("practiceStorageOverride", Flags).SetValue(reader, dir);
                var chat = (MainChatPanel)Get(reader, "mainChat");
                // Do not contact the saved ChatGPT account during this keyboard probe.
                chat.GetType().GetField("loading", Flags).SetValue(chat, true);
                reader.OpenPath(path);
                reader.Show();
                Application.DoEvents();
                var list = (StableScoreList)Get(reader, "eventList");
                Call(reader, "GoToGlobalPosition", 2, true);
                int position = (int)Call(reader, "SelectedGlobalIndex");
                string announcement = list.SelectedItem.ToString();
                Check(position > 0 && list.Focused, "Test score starts at a later selected position");

                var guide = (PracticeGuideForm)Get(chat, "guide");
                var split = (Form)Get(reader, "chatWindow");
                var question = (TextBox)Get(guide, "question");
                Check(!split.Visible && !reader.Contains(chat) && chat.FindForm() == split,
                    "ChatGPT controls belong to a separate window and stay out of the Reader.");
                var toggle = (Task<bool>)Call(reader, "HandleChatShortcut", Keys.Control | Keys.Shift | Keys.C);
                Check(toggle.GetAwaiter().GetResult(), "Chat toggle handled");
                Application.DoEvents();
                Check(split.Visible && split.Owner == reader && question.Focused,
                    "Opening conversation focuses its question in the owned window.");

                guide.GetType().GetField("conversationWanted", Flags).SetValue(guide, true);
                question.Focus();
                Check(question.Focused, "Typed conversation owns focus before Ctrl+2");
                Check(DispatchCommandKey(guide, question, Keys.Control | Keys.D2),
                    "Embedded conversation handles Ctrl+2 command key");
                Application.DoEvents();
                Check(!split.Visible && list.Focused,
                    "Ctrl+2 from typed conversation closes its window and focuses score list");
                Check((int)Call(reader, "SelectedGlobalIndex") == position &&
                    list.SelectedItem.ToString() == announcement,
                    "Returning to score keeps the same measure and time position");
                Check((bool)Get(guide, "conversationWanted"),
                    "Returning to score does not stop the conversation");

                list.Focus();
                Call(reader, "OnReaderKeyDown", reader,
                    new KeyEventArgs(Keys.Control | Keys.Shift | Keys.C));
                Application.DoEvents();
                Check(split.Visible && question.Focused,
                    "Ctrl+Shift+C key handler reopens conversation and focuses its question");
                Check((int)Call(reader, "SelectedGlobalIndex") == position,
                    "Reopening conversation keeps score position");

                Button back = FindReturnButton(chat);
                Check(back != null && back.Visible, "Visible accessible Return to score button exists");
                back.PerformClick();
                Application.DoEvents();
                Check(!split.Visible && list.Focused &&
                    (int)Call(reader, "SelectedGlobalIndex") == position,
                    "Return button uses the same focus-preserving path");
                Call(reader,"HandleChatShortcut",Keys.Control|Keys.Shift|Keys.C); Application.DoEvents();
                guide.GetType().GetField("conversationWanted", Flags).SetValue(guide,true);
                Check(DispatchCommandKey(guide,question,Keys.Escape),"Escape is handled inside embedded chat");Application.DoEvents();
                Check(!split.Visible && list.Focused && !(bool)Get(guide,"conversationWanted") && (int)Call(reader,"SelectedGlobalIndex")==position,"Escape closes chat, stops conversation and preserves score focus and position");
                ((Task<bool>)Call(reader,"HandleChatShortcut",Keys.F9)).GetAwaiter().GetResult();Application.DoEvents();
                Check(!split.Visible,"F9 does not reopen closed chat");
                reader.Close();
            }
            using(var reader=ReaderProbeSetup.Create()){
                var chart=new BeatChart{Title="Original short score"};
                chart.Beats.Add(new BeatStep{Bar=1,Beat=1,PlaybackQuarter=0,SpokenText="beat 1. Duration 1 beat. hammer-on",ChordName="G",IsChange=true,Frets=new[]{3,-1,-1,-1,-1,-1}});
                reader.GetType().GetField("beatChart",Flags).SetValue(reader,chart);
                reader.GetType().GetField("currentPath",Flags).SetValue(reader,"original.mscx");
                Call(reader,"RebuildMeasureChoices",0);
                string spoken=Convert.ToString(((StableScoreList)Get(reader,"eventList")).SelectedItem);
                Check(spoken.Contains("beat 1")&&spoken.Contains("Chord change to G")&&spoken.Contains("hammer-on")&&spoken.IndexOf("written",StringComparison.OrdinalIgnoreCase)<0,"MuseScore beat announces music without repeated written labels");
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine("FAIL: " + error.GetBaseException());
            return 1;
        }
    }
}
