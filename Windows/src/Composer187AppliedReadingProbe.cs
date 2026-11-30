using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class Composer187AppliedReadingProbe {
    static readonly BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static int passed;
    static void Check(bool value,string name){if(!value)throw new Exception(name);passed++;Console.WriteLine("PASS: "+name);}
    static object Field(object owner,string name){return owner.GetType().GetField(name,F).GetValue(owner);}
    static object Call(object owner,string name,params object[] args){return owner.GetType().GetMethod(name,F).Invoke(owner,args);}
    static IEnumerable<Control> All(Control parent){foreach(Control child in parent.Controls){yield return child;foreach(var nested in All(child))yield return nested;}}
    static bool Key(Form form,Keys key){return (bool)form.GetType().GetMethod("ProcessCmdKey",F).Invoke(form,new object[]{new Message(),key});}
    static bool ListKey(ComposerAppliedScoreList list,Keys key){return (bool)typeof(ComposerAppliedScoreList).GetMethod("ProcessCmdKey",F).Invoke(list,new object[]{new Message(),key});}
    static ComposerEvent Note(string id,int measure,decimal beat,int staff,string pitch,string duration){return new ComposerEvent{Id=id,PartId="P1",Measure=measure,Beat=beat,Staff=staff,Voice=1,Duration=duration,Pitches=new List<ComposerPitch>{new ComposerPitch{Name=pitch}}};}
    static ComposerDocument Score(){var score=new ComposerDocument();score.Settings.Measures=4;score.Events.Add(Note("upper1",1,1,1,"C4","quarter"));score.Events.Add(Note("lower1",1,1,2,"C3","whole"));score.Events.Add(Note("upper2",1,2,1,"D4","quarter"));score.Events.Add(Note("upper3",1,3,1,"E4","quarter"));score.Events.Add(Note("upper4",1,4,1,"G4","quarter"));score.Events.Add(Note("upper5",2,1,1,"D4","quarter"));score.Events.Add(Note("lower2",2,1,2,"G3","whole"));return score;}
    [STAThread]static int Main(){try{
        Application.EnableVisualStyles();
        var score=Score();
        using(var list=new ComposerAppliedScoreList()){
            string alert="";list.Announce=text=>alert=text;list.LoadScore(score);
            Check(list.Items.Count==7&&list.Items[0].ToString().Contains("measure 1, beat 1"),"Applied score list contains every written note in time order");
            Check(list.ReadingEvent.Id=="upper1","First reading focus starts at the first written note");
            list.GoToMeasure(1);Check(list.ReadingEvent.Id=="upper1","Go to measure selects its first written position");
            list.Navigate(Keys.Down);Check(list.ReadingEvent.Id=="lower1","Down Arrow selects the simultaneous lower staff");
            list.Navigate(Keys.Right);Check(list.ReadingEvent.Id=="lower2","Right Arrow follows the selected lower staff to its next written note");
            list.Navigate(Keys.Control|Keys.PageDown);Check(list.ReadingMeasure==3&&list.ReadingEvent==null&&alert.Contains("Measure 3 has no applied notes"),"Ctrl+Page Down announces an empty measure without adding a note");
            list.Navigate(Keys.Left);Check(list.ReadingEvent.Id=="lower2","Left Arrow finds the preceding written position after an empty measure");
            var crossing=Score();crossing.Events.Add(Note("upperLater",2,2,1,"E4","quarter"));list.LoadScore(crossing);list.GoToMeasure(1);list.Navigate(Keys.Up);list.Navigate(Keys.Down);list.Navigate(Keys.Control|Keys.PageDown);list.Navigate(Keys.Control|Keys.PageDown);list.Navigate(Keys.Left);Check(list.ReadingEvent.Id=="lower2","Chosen lower staff survives an empty measure even when an upper note is later in time");
            using(var unselectedStaff=new ComposerAppliedScoreList()){unselectedStaff.LoadScore(score);unselectedStaff.GoToMeasure(1);unselectedStaff.Navigate(Keys.Right);Check(unselectedStaff.ReadingEvent.Id=="upper2","Without a staff choice, Right Arrow moves to the next score position");unselectedStaff.Navigate(Keys.Control|Keys.PageDown);Check(unselectedStaff.ReadingMeasure==2&&unselectedStaff.ReadingEvent.Measure==2,"Ctrl+Page Down moves directly by measure");}
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            typeof(ScoreComposerForm).GetField("score",F).SetValue(composer,score);Call(composer,"RefreshScore");
            var tabs=(TabControl)Field(composer,"tabs");var request=(TextBox)Field(composer,"request");var entry=(ComposerAppliedScoreList)Field(composer,"entryApplied");var shown=(ComposerAppliedScoreList)Field(composer,"events");
            tabs.SelectedIndex=1;request.Focus();Application.DoEvents();
            composer.SelectNextControl(request,true,true,true,true);Application.DoEvents();
            Check(entry.Focused,"One Tab from Describe music reaches applied-score reading");
            var measure=(NumericUpDown)Field(composer,"measure");var beat=(TextBox)Field(composer,"beat");measure.Value=4;beat.Text="2";
            entry.GoToMeasure(1);entry.Navigate(Keys.Right);Check((int)measure.Value==4&&beat.Text=="2","Reading notes does not change the next-entry measure or beat");
            request.Focus();Check(Key(composer,Keys.Control|Keys.Alt|Keys.G)&&shown.Focused&&tabs.SelectedIndex==0,"Ctrl+Alt+G preserves its Score-page editable-list route from Enter music");
            tabs.SelectedIndex=0;Check(Key(composer,Keys.Control|Keys.Alt|Keys.G)&&shown.Focused,"Ctrl+Alt+G still focuses the original editable Score list");
            Check(shown.Items.Count==score.Events.Count&&shown.AccessibleName.StartsWith("Applied score reading"),"Score list keeps all applied events and a clear reading label");
            shown.GoToMeasure(1);Check(ListKey(shown,Keys.Right)&&shown.ReadingEvent.Id=="upper2","Score list handles the actual Right Arrow command");
            tabs.Focus();Application.DoEvents();composer.SelectNextControl(tabs,true,true,true,true);Application.DoEvents();
            Check(shown.Focused,"The first Tab from the Score page reaches applied-score reading");
            var updated=ComposerJson.Clone(score);updated.Events.Add(Note("upper6",2,2,1,"E4","quarter"));
            typeof(ScoreComposerForm).GetField("score",F).SetValue(composer,updated);Call(composer,"RefreshScore");
            Check(shown.Items.Count==8&&entry.Items.Count==8,"All reading lists refresh when another note is applied");
            Check(shown.ReadingEvent.Id=="upper2","Refreshing a score preserves the selected reading note");
            shown.Focus();shown.GoToMeasure(3);Check(shown.Focused&&shown.ReadingMeasure==3&&shown.ReadingEvent==null,"An empty measure keeps focus in applied score reading");
            composer.Close();
        }
        using(var entry=new ComposerEntryWindow(score,new ComposerContext{PartId="P1",Measure=1,Beat=1,Staff=1,Voice=1,Duration="quarter"},null,null)){
            entry.Show();Application.DoEvents();
            var reading=(ComposerAppliedScoreList)Field(entry,"appliedScore");
            Check(reading.Items.Count==score.Events.Count,"Enter notes shows all applied score events, including earlier sessions");
            var letter=(ComboBox)Field(entry,"letter");letter.Focus();Application.DoEvents();int tabsToReading=0;Control current=letter;
            while(!reading.Focused&&tabsToReading<4){entry.SelectNextControl(current,true,true,true,true);Application.DoEvents();tabsToReading++;current=All(entry).First(control=>control.Focused);}
            Check(reading.Focused&&tabsToReading<=3,"Applied score reading is within three Tabs of the piano pitch selector");
            Check(Key(entry,Keys.Control|Keys.Alt|Keys.G)&&reading.Focused,"Ctrl+Alt+G focuses applied reading without closing Enter notes");
            var session=(ComposerEntrySession)Field(entry,"session");int waiting=session.Notes.Count;
            Check(Key(entry,Keys.Enter)&&session.Notes.Count==waiting,"Enter on the reading list repeats its note and never adds a note");
            entry.Close();
        }
        Console.WriteLine("Applied-score reading checks passed: "+passed);return 0;
    }catch(Exception e){Console.WriteLine(e.GetBaseException());return 1;}}
}
