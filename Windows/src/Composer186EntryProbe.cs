using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Xml;
using AccessibleGuitarTabReader;

class Composer186EntryProbe {
    static readonly BindingFlags F=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static object Get(object owner,string name){return owner.GetType().GetField(name,F).GetValue(owner);}
    static object Call(object owner,string name,params object[] args){return owner.GetType().GetMethod(name,F).Invoke(owner,args);}
    static void Check(bool yes,string name){if(!yes)throw new Exception(name);Console.WriteLine("PASS: "+name);}
    static IEnumerable<Control> All(Control parent){foreach(Control control in parent.Controls){yield return control;foreach(Control child in All(control))yield return child;}}
    static T Named<T>(Form form,string name)where T:Control{return All(form).OfType<T>().Single(control=>ControlGuide.Normalize(control.AccessibleName)==ControlGuide.Normalize(name));}
    static bool Key(Form form,Keys key){var msg=new Message();return (bool)form.GetType().GetMethod("ProcessCmdKey",F).Invoke(form,new object[]{msg,key});}
    static void Enter(Form form){typeof(Form).GetMethod("ProcessDialogKey",F).Invoke(form,new object[]{Keys.Enter});Application.DoEvents();}
    static Form Entry(ScoreComposerForm composer){
        var score=(ComposerDocument)Get(composer,"score");
        var context=new ComposerContext{PartId=score.Parts[0].Id,Measure=1,Beat=1,Staff=1,Voice=1,Duration="quarter"};
        var type=typeof(ScoreComposerForm).Assembly.GetType("AccessibleGuitarTabReader.ComposerEntryWindow");
        Func<ComposerProposal,ComposerDocument> apply=proposal=>(ComposerDocument)Call(composer,"ApplyEnteredNotesDirectly",proposal);
        Func<ComposerDocument> undo=()=>(ComposerDocument)Call(composer,"UndoEnteredNote");
        return (Form)Activator.CreateInstance(type,new object[]{score,context,null,new Func<ComposerEntryDraft,bool>(value=>true),apply,undo});
    }
    static void Typed(Form entry,string text){var box=Named<TextBox>(entry,"Piano note or chord");box.Text=text;box.Focus();Application.DoEvents();Enter(entry);}
    static void Selected(Form entry,string pitch,string length){
        var letter=Named<ComboBox>(entry,"Pitch letter");var octave=Named<NumericUpDown>(entry,"Pitch octave");
        var duration=Named<ComboBox>(entry,"Duration");letter.SelectedItem=pitch.Substring(0,1);octave.Value=Int32.Parse(pitch.Substring(1));duration.SelectedItem=length;
        letter.Focus();Application.DoEvents();Enter(entry);
        Check(letter.Focused,"Selector focus remains on Pitch letter after "+pitch);
    }
    static void VerifyTwoMeasures(ComposerDocument score){
        Check(score.Events.Count==10,"Two measures have ten separate piano events");
        foreach(int m in new[]{1,2}){
            var upper=score.Events.Where(e=>e.Measure==m&&e.Staff==1).OrderBy(e=>e.Beat).ToList();
            var lower=score.Events.Where(e=>e.Measure==m&&e.Staff==2).ToList();
            Check(upper.Count==4&&upper.All(e=>e.Duration=="quarter")&&upper.Select(e=>e.Beat).SequenceEqual(new[]{1m,2m,3m,4m}),"Measure "+m+" has four upper quarter notes");
            Check(upper.Select(e=>e.Pitches.Single().Name).SequenceEqual(m==1?new[]{"C4","D4","E4","G4"}:new[]{"D4","E4","F4","G4"}),"Measure "+m+" has the specified right-hand pitches");
            Check(lower.Count==1&&lower[0].Beat==1&&lower[0].Duration=="whole"&&lower[0].Pitches.Single().Name==(m==1?"C3":"G3"),"Measure "+m+" has its separate left-hand whole note");
        }
        var xml=new XmlDocument();xml.LoadXml(ComposerMusicXml.Export(score));
        foreach(int m in new[]{1,2}){
            var notes=xml.SelectNodes("/score-partwise/part/measure[@number='"+m+"']/note").Cast<XmlNode>().Where(n=>n.SelectSingleNode("pitch")!=null).ToList();
            Check(notes.Count(n=>n.SelectSingleNode("staff").InnerText=="1"&&n.SelectSingleNode("type").InnerText=="quarter")==4&&notes.Count(n=>n.SelectSingleNode("staff").InnerText=="2"&&n.SelectSingleNode("type").InnerText=="whole")==1,"MusicXML measure "+m+" has correct staff and note values");
        }
    }
    static void Clean(ScoreComposerForm composer){typeof(ScoreComposerForm).GetField("dirty",F).SetValue(composer,false);composer.Close();}
    [STAThread]static int Main(){try{
        Application.EnableVisualStyles();
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            Check(Key(composer,Keys.F11)&&((TextBox)Get(composer,"status")).Focused&&((TextBox)Get(composer,"status")).Text.Contains("Enter music page")&&((TextBox)Get(composer,"status")).Text.Contains("Ctrl+E opens note selection"),"Composer F11 reports current page and next direct action");
            Check(Key(composer,Keys.Enter)&&((TextBox)Get(composer,"request")).Focused,"Enter from Composer F11 report returns to the current page");
            Check(Key(composer,Keys.Control|Keys.D)&&((TextBox)Get(composer,"request")).Focused,"Ctrl+D focuses Describe music in Composer");
            Check(Key(composer,Keys.Control|Keys.Alt|Keys.G)&&((ListBox)Get(composer,"events")).Focused,"Ctrl+Alt+G focuses Authored music list");
            var tabs=(TabControl)Get(composer,"tabs");
            Check(!tabs.TabPages.Cast<TabPage>().Any(page=>page.Text=="ChatGPT conversation"),"ChatGPT conversation stays hidden before explicit invocation");
            composer.InterpretationOverride=(model,prompt,token)=>System.Threading.Tasks.Task.FromResult("{\"clarification\":\"Which notes?\"}");
            Check(Key(composer,Keys.Alt|Keys.I)&&tabs.TabPages.Cast<TabPage>().Any(page=>page.Text=="ChatGPT conversation"),"Composer Alt+I explicitly opens optional ChatGPT route");
            using(var entry=Entry(composer)){
                entry.Show(composer);Application.DoEvents();
                var letter=Named<ComboBox>(entry,"Pitch letter");
                var position=(TextBox)Get(entry,"position");
                Check(letter.Visible&&letter.Focused,"Piano selector is visible and initially focused");
                Check(Key(entry,Keys.F11)&&letter.Focused&&position.Text.Contains("You are at measure 1, beat 1, upper Piano staff")&&position.Text.Contains("Enter adds C4 as quarter note"),"F11 reports current Piano place without leaving the selector");
                Check(Key(entry,Keys.Control|Keys.Alt|Keys.B)&&Named<ComboBox>(entry,"Beat where the next note begins").Focused,"Ctrl+Alt+B focuses Beat");
                Check(Key(entry,Keys.Enter)&&letter.Focused&&((ComposerDocument)Get(composer,"score")).Events.Count==0,"Enter in Beat returns to Piano pitch without adding");
                Check(Key(entry,Keys.Control|Keys.Alt|Keys.U)&&Named<ComboBox>(entry,"Duration").Focused,"Ctrl+Alt+U focuses Duration");
                typeof(Form).GetMethod("ProcessDialogKey",F).Invoke(entry,new object[]{Keys.Tab});Application.DoEvents();
                Check(letter.Focused,"One Tab from Duration reaches Pitch letter in Piano entry");
                typeof(Form).GetMethod("ProcessDialogKey",F).Invoke(entry,new object[]{Keys.Tab});Application.DoEvents();
                Check(Named<NumericUpDown>(entry,"Pitch octave").ContainsFocus,"One Tab from Pitch letter reaches Pitch octave");
                Check(Key(entry,Keys.Control|Keys.M)&&Named<NumericUpDown>(entry,"Measure where the next note begins").Focused,"Ctrl+M focuses Measure");
                Check(Key(entry,Keys.Enter)&&letter.Focused&&((ComposerDocument)Get(composer,"score")).Events.Count==0,"Enter in Measure returns to Piano pitch without adding a note");
                var nextUpper=new[]{new[]{"C4","1","2"},new[]{"D4","1","3"},new[]{"E4","1","4"},new[]{"G4","2","1"}};
                foreach(var step in nextUpper){Selected(entry,step[0],"quarter");Check(position.Text.Contains("You are at measure "+step[1]+", beat "+step[2]+", upper Piano staff")&&letter.AccessibleDescription.Contains("measure "+step[1]+", beat "+step[2])&&position.AccessibleName.Contains("Added "+step[0]+" quarter note")&&position.AccessibleRole==AccessibleRole.Alert,"After "+step[0]+" the app announces upper measure "+step[1]+" beat "+step[2]);}
                var octave=Named<NumericUpDown>(entry,"Pitch octave");
                octave.Value=3;
                Check(position.AccessibleRole==AccessibleRole.Alert&&position.AccessibleName.Contains("Lower hand ready: measure 1, beat 1")&&letter.AccessibleDescription.Contains("measure 1, beat 1, lower Piano staff"),"Changing selector to the lower hand announces its independent measure 1 beat 1");
                Selected(entry,"C3","whole");
                Check(position.Text.Contains("You are at measure 2, beat 1, lower Piano staff")&&position.AccessibleName.Contains("Added C3 whole note"),"After lower C3 whole the app announces lower measure 2 beat 1");
                octave.Value=4;
                Check(position.AccessibleRole==AccessibleRole.Alert&&position.AccessibleName.Contains("Upper hand ready: measure 2, beat 1")&&letter.AccessibleDescription.Contains("measure 2, beat 1, upper Piano staff"),"Changing selector back to the upper hand announces its independent measure 2 beat 1");
                foreach(var pitch in new[]{"D4","E4","F4","G4"})Selected(entry,pitch,"quarter");
                Selected(entry,"G3","whole");
                Check(Key(entry,Keys.Control|Keys.Z)&&((ComposerDocument)Get(composer,"score")).Events.Count==9&&letter.Focused,"Ctrl+Z from Pitch letter removes the last added note and stays in selector entry");
                Selected(entry,"G3","whole");
                var textUndo=Named<TextBox>(entry,"Piano note or chord");textUndo.Text="unfinished C3";textUndo.Focus();Application.DoEvents();
                Key(entry,Keys.Control|Keys.Z);
                Check(((ComposerDocument)Get(composer,"score")).Events.Count==10,"Ctrl+Z in Piano note text does not remove an applied score event");
                Check(Key(entry,Keys.Control|Keys.Alt|Keys.Z)&&((ComposerDocument)Get(composer,"score")).Events.Count==9&&textUndo.Focused,"Ctrl+Alt+Z removes last score note directly from typed Piano field");
                textUndo.Clear();letter.Focus();
                Selected(entry,"G3","whole");
                VerifyTwoMeasures((ComposerDocument)Get(composer,"score"));
                Check(Key(entry,Keys.Control|Keys.E)&&Named<TextBox>(entry,"Piano note or chord").Focused,"Ctrl+E focuses typed Piano note or chord");
                Check(Key(entry,Keys.Control|Keys.Alt|Keys.D)&&Named<ComboBox>(entry,"Dynamic").Focused,"Ctrl+Alt+D reveals and focuses Dynamic");
                Check(Key(entry,Keys.Control|Keys.Alt|Keys.W)&&Named<TextBox>(entry,"Written direction or note").Focused,"Ctrl+Alt+W reveals and focuses Written direction");
                entry.Close();
            }
            Check(((ListBox)Get(composer,"events")).Items.Count==10,"Composer score list shows all ten added events");
            bool jumped=false;
            using(var timer=new Timer{Interval=30}){
                timer.Tick+=delegate{
                    var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Text=="Go to measure");
                    if(dialog==null)return;
                    timer.Stop();Named<NumericUpDown>(dialog,"Measure").Value=2;((Button)dialog.AcceptButton).PerformClick();jumped=true;
                };
                timer.Start();Check(Key(composer,Keys.Control|Keys.G)&&jumped,"Ctrl+G opens a direct Go to measure dialog");
            }
            var list=(ListBox)Get(composer,"events");
            Check(list.Focused&&list.SelectedIndex>=0&&((ComposerEvent)((List<ComposerEvent>)Get(composer,"shown"))[list.SelectedIndex]).Measure==2,"Go to measure selects an existing event in measure 2");
            bool editOpened=false;
            using(var timer=new Timer{Interval=30}){
                timer.Tick+=delegate{
                    var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Text=="Edit musical event");
                    if(dialog==null)return;
                    timer.Stop();editOpened=true;((Button)dialog.CancelButton).PerformClick();
                };
                timer.Start();Check(Key(composer,Keys.Enter)&&editOpened,"Enter on Authored music opens Edit selected event");
            }
            Clean(composer);
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            using(var entry=Entry(composer)){
                entry.Show(composer);Application.DoEvents();
                foreach(var pitch in new[]{"C4 quarter","D4 quarter","E4 quarter","G4 quarter"})Typed(entry,pitch);
                Typed(entry,"C3 whole");
                foreach(var pitch in new[]{"D4 quarter","E4 quarter","F4 quarter","G4 quarter"})Typed(entry,pitch);
                Typed(entry,"G3 whole");
                VerifyTwoMeasures((ComposerDocument)Get(composer,"score"));
                entry.Close();
            }
            Clean(composer);
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            using(var entry=Entry(composer)){
                entry.Show(composer);Application.DoEvents();
                var measure=Named<NumericUpDown>(entry,"Measure where the next note begins");
                var octave=Named<NumericUpDown>(entry,"Pitch octave");
                var letter=Named<ComboBox>(entry,"Pitch letter");
                var position=(TextBox)Get(entry,"position");
                Check(Key(entry,Keys.Control|Keys.M)&&measure.Focused,"Ctrl+M focuses a user-selected measure before any notes");
                measure.Value=3;Check(Key(entry,Keys.Enter)&&letter.Focused,"Enter from selected measure returns to the pitch selector");
                Check(Key(entry,Keys.F11)&&letter.Focused&&position.Text.Contains("measure 3, beat 1"),"F11 reports the manually selected empty measure 3 without moving focus");
                Selected(entry,"C4","quarter");Selected(entry,"D4","quarter");
                octave.Value=3;
                Check(position.AccessibleName.Contains("Lower hand ready: measure 3, beat 1"),"Untouched lower hand can begin in working measure 3 without filling measures 1 or 2");
                Check(Key(entry,Keys.F11)&&letter.Focused&&position.Text.Contains("measure 3, beat 1, lower Piano staff"),"F11 confirms sparse lower hand begins at measure 3 beat 1");
                Selected(entry,"C3","whole");
                var score=(ComposerDocument)Get(composer,"score");
                Check(score.Events.Count==3&&score.Events.All(e=>e.Measure==3)&&score.Events.Count(e=>e.Staff==2)==1,"Sparse score keeps both hands in measure 3 and leaves measures 1 and 2 empty");
                Key(entry,Keys.Control|Keys.M);measure.Value=1;Key(entry,Keys.Enter);
                Check(Key(entry,Keys.F11)&&letter.Focused&&position.Text.Contains("measure 1, beat 1, lower Piano staff"),"Ctrl+M can return lower hand to an earlier empty measure");
                Selected(entry,"G3","whole");
                score=(ComposerDocument)Get(composer,"score");
                Check(score.Events.Count(e=>e.Measure==1&&e.Staff==2)==1&&score.Events.All(e=>e.Measure!=2),"Backfilling lower measure 1 does not create measure 2 notes or alter measure 3");
                Key(entry,Keys.Control|Keys.M);measure.Value=3;Key(entry,Keys.Enter);octave.Value=4;
                var beat=Named<ComboBox>(entry,"Beat where the next note begins");
                Check(Key(entry,Keys.Control|Keys.Alt|Keys.B)&&beat.Focused,"Ctrl+Alt+B focuses Beat after returning to measure 3");
                beat.Text="3";Key(entry,Keys.Enter);
                Check(Key(entry,Keys.F11)&&letter.Focused&&position.Text.Contains("measure 3, beat 3, upper Piano staff"),"F11 confirms the selected upper-hand resume place");
                Selected(entry,"E4","quarter");
                score=(ComposerDocument)Get(composer,"score");
                Check(score.Events.Any(e=>e.Staff==1&&e.Measure==3&&e.Beat==3&&e.Pitches.Single().Name=="E4")&&score.Events.All(e=>e.Measure!=2),"Upper hand resumes in measure 3 beat 3 without filling skipped measures");
                entry.Close();
            }
            Clean(composer);
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            using(var entry=Entry(composer)){
                entry.Show(composer);Application.DoEvents();
                Selected(entry,"C4","quarter");
                var octave=Named<NumericUpDown>(entry,"Pitch octave");
                var position=(TextBox)Get(entry,"position");
                octave.Value=3;
                Check(position.AccessibleName.Contains("Lower hand ready: measure 1, beat 1"),"Selecting lower hand in a shared measure announces its own first beat");
                Selected(entry,"C3","whole");
                octave.Value=4;
                Check(position.AccessibleName.Contains("Upper hand ready: measure 1, beat 2"),"Returning to upper hand in shared measure restores its next beat");
                var score=(ComposerDocument)Get(composer,"score");
                Check(score.Events.Count==2&&score.Events.All(e=>e.Measure==1)&&score.Events.Select(e=>e.Staff).OrderBy(staff=>staff).SequenceEqual(new[]{1,2}),"Both hands can have independent notes in the same measure");
                entry.Close();
            }
            Clean(composer);
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            using(var entry=Entry(composer)){
                entry.Show(composer);Application.DoEvents();
                var letter=Named<ComboBox>(entry,"Pitch letter");var octave=Named<NumericUpDown>(entry,"Pitch octave");
                Check(Key(entry,Keys.Control|Keys.Alt|Keys.A),"Ctrl+Alt+A queues the selected C4 pitch");
                octave.Value=3;letter.SelectedItem="G";
                Check(Key(entry,Keys.Control|Keys.Alt|Keys.A),"Ctrl+Alt+A queues a second selected pitch without advancing");
                Check(((ComposerDocument)Get(composer,"score")).Events.Count==0&&Named<NumericUpDown>(entry,"Measure where the next note begins").Value==1,"Selector chord tones do not add or advance before Enter");
                var report=(TextBox)Get(entry,"position");
                Check(Key(entry,Keys.F11)&&letter.Focused&&report.Text.Contains("both Piano staves")&&report.Text.Contains("Enter adds C4 plus G3 as quarter chord"),"F11 reports both staves and leaves the selected chord ready for Enter");
                Enter(entry);
                Check(((ComposerDocument)Get(composer,"score")).Events.Count==2&&((ComposerDocument)Get(composer,"score")).Events.Select(e=>e.Staff).OrderBy(n=>n).SequenceEqual(new[]{1,2}),"Selector cross-staff chord commits both staves on one Enter");
                entry.Close();
            }
            Clean(composer);
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            using(var entry=Entry(composer)){
                entry.Show(composer);Application.DoEvents();
                Typed(entry,"C4 quarter");Typed(entry,"C3 whole");
                var measure=Named<NumericUpDown>(entry,"Measure where the next note begins");
                var beat=Named<ComboBox>(entry,"Beat where the next note begins");
                measure.Value=1;beat.Text="2";
                Typed(entry,"D4 quarter");
                var box=Named<TextBox>(entry,"Piano note or chord");box.Text="G3 whole";box.Focus();Application.DoEvents();
                Check(measure.Value==1&&beat.Text=="1","Explicit earlier measure remains active when switching to the other piano staff");
                entry.Close();
            }
            Clean(composer);
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            var score=(ComposerDocument)Get(composer,"score");
            var context=new ComposerContext{PartId=score.Parts[0].Id,Measure=1,Beat=1,Staff=1,Voice=1,Duration="quarter"};
            Call(composer,"ApplyEnteredNotesDirectly",ComposerLanguage.Local(score,context,"measure 1 beat 1 C4 quarter"));
            score=(ComposerDocument)Get(composer,"score");
            string path=Path.Combine(Path.GetTempPath(),"SpeakTab186Workflow-"+Guid.NewGuid().ToString("N")+".speaktabscore");
            typeof(ScoreComposerForm).GetField("path",F).SetValue(composer,path);
            Call(composer,"Save");
            ComposerWorkspace workspace;var reopened=ComposerWorkspaceStore.Read(path,out workspace);
            Check(reopened.Events.Count==1&&reopened.Events[0].Pitches.Single().Name=="C4","Ctrl+S project save path retains the applied note for reopening");
            string xml=Path.ChangeExtension(path,"musicxml");File.WriteAllText(xml,ComposerMusicXml.Export(score));
            BeatChart chart;string error;
            Check(MusicXmlLoader.TryImport(xml,out chart,out error)&&chart.Beats.SelectMany(beat=>beat.PlaybackNotes).Any(note=>note.Midi==60),"MusicXML export reopens as a readable C4 score");
            Check(ComposerPlayback.Plan(score,1,1).Sounds.Any(),"Applied score produces a playable sound plan");
            Check(Key(composer,Keys.Control|Keys.Alt|Keys.Enter),"Ctrl+Alt+Enter opens the applied score in Reader");
            Application.DoEvents();
            var reader=(ReaderForm)Get(composer,"scorePreview");
            Check(reader!=null&&reader.Visible&&reader.Text.StartsWith("Composition in Reader"),"Reader opens the applied composition for normal reading");
            reader.Close();File.Delete(path);File.Delete(xml);
            Clean(composer);
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            using(var entry=Entry(composer)){
                entry.Show(composer);Application.DoEvents();
                Key(entry,Keys.Control|Keys.Alt|Keys.D);Named<ComboBox>(entry,"Dynamic").SelectedItem="mf";
                Key(entry,Keys.Control|Keys.Alt|Keys.W);Named<TextBox>(entry,"Written direction or note").Text="gently";
                Named<ComboBox>(entry,"Pitch letter").Focus();Enter(entry);
                var eventOne=((ComposerDocument)Get(composer,"score")).Events.Single();
                Check(eventOne.Dynamic=="mf"&&eventOne.Words=="gently"&&Named<ComboBox>(entry,"Dynamic").Text==""&&Named<TextBox>(entry,"Written direction or note").Text=="","Dynamic and written direction attach once, then clear for the next note");
                entry.Close();
            }
            Clean(composer);
        }
        {
            var score=new ComposerDocument();
            var context=new ComposerContext{PartId=score.Parts[0].Id,Measure=1,Beat=1,Staff=1,Voice=1,Duration="quarter"};
            var shorthand=ScoreComposer.Apply(score,ComposerLanguage.Local(score,context,"C4 qn"));
            Check(shorthand.Events.Count==1&&shorthand.Events[0].Pitches.Single().Name=="C4"&&shorthand.Events[0].Duration=="quarter"&&shorthand.Events[0].Measure==1&&shorthand.Events[0].Beat==1,"Local Describe accepts bare C4 qn as one quarter note at current place");
            var mixed=ComposerLanguage.Local(score,context,"measure 1 beat 1 C4+G3 whole note");
            var result=ScoreComposer.Apply(score,mixed);
            Check(result.Events.Count==2&&result.Events.Select(e=>e.Staff).OrderBy(n=>n).SequenceEqual(new[]{1,2}),"Local Describe C4+G3 whole splits automatically across piano staves");
            var explicitLower=ComposerLanguage.Local(score,context,"measure 1 beat 1 left hand C4+G3 whole note");
            var lowerScore=ScoreComposer.Apply(score,explicitLower);
            Check(lowerScore.Events.Count==1&&lowerScore.Events[0].Staff==2&&lowerScore.Events[0].Pitches.Count==2,"Explicit left hand keeps a mixed-range chord together on the named staff");
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            using(var entry=Entry(composer)){
                entry.Show(composer);Application.DoEvents();
                Typed(entry,"C4+G3 whole");
                var score=(ComposerDocument)Get(composer,"score");
                Check(score.Events.Count==2&&score.Events.All(e=>e.Measure==1&&e.Beat==1&&e.Duration=="whole")&&score.Events.Select(e=>e.Staff).OrderBy(n=>n).SequenceEqual(new[]{1,2}),"Typed mixed chord adds two simultaneous staff events in one action");
                var xml=new XmlDocument();xml.LoadXml(ComposerMusicXml.Export(score));
                Check(xml.SelectNodes("/score-partwise/part/measure[@number='1']/note[staff='1']").Count==1&&xml.SelectNodes("/score-partwise/part/measure[@number='1']/note[staff='2']").Count==1,"Mixed chord exports one note on each piano staff");
                Call(entry,"RemoveLast");Application.DoEvents();
                Check(((ComposerDocument)Get(composer,"score")).Events.Count==0,"One Remove last undoes both mixed-chord staff events");
                Typed(entry,"C4+E4 whole");
                Check(((ComposerDocument)Get(composer,"score")).Events.Count==1&&((ComposerDocument)Get(composer,"score")).Events[0].Pitches.Count==2,"Same-staff chord remains one event");
                entry.Close();
            }
            Clean(composer);
        }
        foreach(string kind in new[]{"Guitar","Voice","Percussion"}){
            using(var composer=new ScoreComposerForm()){
                var score=(ComposerDocument)Get(composer,"score");score.Parts[0].Kind=kind;score.Parts[0].Name=kind;
                if(kind=="Guitar")score.Parts[0].Tuning=ComposerInstruments.DefaultTuning(kind);
                composer.Show();Application.DoEvents();
                using(var entry=Entry(composer)){
                    entry.Show(composer);Application.DoEvents();
                    Check(Named<ComboBox>(entry,"Pitch letter").Visible==(kind!="Percussion"),kind+" has its relevant pitch selector visibility");
                    Check(Named<ComboBox>(entry,"Percussion sound").Visible==(kind=="Percussion"),kind+" has its relevant percussion selector visibility");
                    entry.Close();
                }
                Clean(composer);
            }
        }
        Console.WriteLine("Composer 1.0.86 focused probe passed.");return 0;
    }catch(Exception error){Console.Error.WriteLine(error.GetBaseException());return 1;}}
}
