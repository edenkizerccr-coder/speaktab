using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class ScoreLoadNotificationsProbe
{
    static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
    static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}
    static object Call(object o,string n,params object[] args){return o.GetType().GetMethod(n,F).Invoke(o,args);}
    static void Check(bool ok,string text){if(!ok)throw new Exception(text);Console.WriteLine("PASS: "+text);}
    static bool HasMeasureSelector(Control parent)
    {
        if (parent.AccessibleName == "Measure selector" || parent.AccessibleName == "Bar or measure number") return true;
        foreach (Control child in parent.Controls)
            if (HasMeasureSelector(child)) return true;
        return false;
    }
    [STAThread] static int Main()
    {
        try
        {
            string folder=Path.GetFullPath("work/score-load-notifications-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            string source=Path.Combine(folder,"long-score.musicxml");
            var xml=new StringBuilder("<score-partwise><part-list><score-part id='P1'><part-name>Violin</part-name></score-part></part-list><part id='P1'>");
            for(int i=1;i<=800;i++)xml.Append("<measure number='"+i+"'><attributes><divisions>1</divisions></attributes><note><pitch><step>C</step><octave>5</octave></pitch><duration>4</duration><voice>1</voice></note></measure>");
            xml.Append("</part></score-partwise>");File.WriteAllText(source,xml.ToString());
            using(var r=ReaderProbeSetup.Create())
            {
                var caption=(Label)Get(r,"listLabel");
                int stagedCaptions=0;
                caption.TextChanged+=delegate{if((bool)Get(r,"buildingStaticScoreRows"))stagedCaptions++;};
                r.Show();
                Application.DoEvents();
                Check(!HasMeasureSelector(r),"Reader has no persistent measure controls");
                for(int run=0;run<2;run++)
                {
                    r.OpenPath(source);
                    while((bool)Get(r,"loadingFile")){Application.DoEvents();System.Threading.Thread.Sleep(10);}
                    var choices=(System.Collections.IList)Get(r,"measureChoices");
                    Check(choices.Count==800,"all 800 measures retained on open "+run);
                    Check(stagedCaptions==0,"detached row generation does not change the live caption");
                    var chart=(BeatChart)Get(r,"beatChart");var list=(StableScoreList)Get(r,"eventList");
                    Check(chart.Beats.Count==800 && list.Items.Count>=800,"all score positions and native rows materialized");
                    Call(r,"GoToGlobalPosition",799,false);
                    Check((int)Get(r,"selectedMeasureIndex")==799,"last measure navigation retains the current measure");
                    Call(r,"GoToGlobalPosition",0,false);
                    Check((int)Get(r,"selectedMeasureIndex")==0,"first measure navigation retains the current measure");
                    foreach (Keys shortcut in new[] { Keys.Control | Keys.G, Keys.Control | Keys.M })
                    {
                        list.Focus();
                        var key = new KeyEventArgs(shortcut);
                        bool dialogFocused = false;
                        using (var timer = new System.Windows.Forms.Timer { Interval = 50 })
                        {
                            timer.Tick += delegate
                            {
                                var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.Text == "Go to measure");
                                if (dialog == null) return;
                                timer.Stop();
                                var panel = dialog.Controls.OfType<FlowLayoutPanel>().Single();
                                var field = panel.Controls.OfType<TextBox>().Single();
                                dialogFocused = field.Focused && field.AccessibleName == "Measure number";
                                field.Text = "400";
                                bool handled = (bool)typeof(Form).GetMethod("ProcessDialogKey", F)
                                    .Invoke(dialog, new object[] { Keys.Enter });
                                if (!handled) dialog.DialogResult = DialogResult.Cancel;
                            };
                            timer.Start();
                            Call(r, "OnReaderKeyDown", r, key);
                        }
                        Check(key.SuppressKeyPress && dialogFocused, shortcut + " focuses the Go to measure dialog");
                        Check((int)Call(r,"SelectedGlobalIndex")==399 && list.Focused,"Enter jumps to measure 400 and returns to the score");
                    }
                    Call(r,"GoToAdjacentMeasure",1);
                    Check((int)Get(r,"selectedMeasureIndex")==400 && list.Focused,"Next measure moves forward and keeps score focus");
                    Call(r,"GoToAdjacentMeasure",-1);
                    Check((int)Call(r,"SelectedGlobalIndex")==399 && list.Focused,"Previous measure moves back and keeps score focus");
                }
            }
            return 0;
        }
        catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}
    }
}
