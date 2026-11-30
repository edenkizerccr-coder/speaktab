using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class Composer187PianoOverlapProbe {
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static int passed;
    static object Get(object owner,string name){return owner.GetType().GetField(name,Flags).GetValue(owner);}
    static object Call(object owner,string name,params object[] args){return owner.GetType().GetMethod(name,Flags).Invoke(owner,args);}
    static void Check(bool good,string name){if(!good)throw new Exception(name);passed++;Console.WriteLine("PASS: "+name);}
    static IEnumerable<Control> All(Control parent){foreach(Control child in parent.Controls){yield return child;foreach(Control nested in All(child))yield return nested;}}
    static T Named<T>(Form form,string name) where T:Control {return All(form).OfType<T>().Single(control=>control.AccessibleName==name);}
    static void FillUpper(ScoreComposerForm composer){
        var score=(ComposerDocument)Get(composer,"score");
        string[] names={"C4","D4","E4","G4"};
        for(int beat=1;beat<=4;beat++)score.Events.Add(new ComposerEvent{Id="upper"+beat,PartId=score.Parts[0].Id,Measure=1,Beat=beat,Staff=1,Voice=1,Duration="quarter",Pitches=new List<ComposerPitch>{new ComposerPitch{Name=names[beat-1]}}});
        ScoreComposer.Validate(score);
        Call(composer,"RefreshScore");
    }
    static Form Entry(ScoreComposerForm composer,ComposerEntryDraft draft){
        var score=(ComposerDocument)Get(composer,"score");
        var context=new ComposerContext{PartId=score.Parts[0].Id,Measure=1,Beat=1,Staff=1,Voice=1,Duration="quarter"};
        var type=typeof(ScoreComposerForm).Assembly.GetType("AccessibleGuitarTabReader.ComposerEntryWindow");
        Func<ComposerProposal,ComposerDocument> apply=proposal=>(ComposerDocument)Call(composer,"ApplyEnteredNotesDirectly",proposal);
        Func<ComposerDocument> undo=()=>(ComposerDocument)Call(composer,"UndoEnteredNote");
        return (Form)Activator.CreateInstance(type,new object[]{score,context,draft,new Func<ComposerEntryDraft,bool>(value=>true),apply,undo});
    }
    static void TypeAndAdd(Form entry,string typed){
        var box=Named<TextBox>(entry,"Piano note or chord");
        box.Focus();box.Text=typed;Application.DoEvents();
        Call(entry,"AddCurrent",true,false);
        Application.DoEvents();
    }
    static void Close(ScoreComposerForm composer){typeof(ScoreComposerForm).GetField("dirty",Flags).SetValue(composer,false);composer.Close();}
    [STAThread]static int Main(){try{
        Application.EnableVisualStyles();
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            using(var entry=Entry(composer,null)){
                entry.Show(composer);Application.DoEvents();
                TypeAndAdd(entry,"C4 quarter");TypeAndAdd(entry,"C3 whole");
                var notes=((ComposerDocument)Get(composer,"score")).Events;
                Check(notes.Count==2&&notes[0].Staff==1&&notes[0].Measure==1&&notes[0].Beat==1&&notes[1].Staff==2&&notes[1].Measure==1&&notes[1].Beat==1,"Typed C4 then C3 automatically uses independent upper and lower staves at measure 1");
                entry.Close();
            }
            Close(composer);
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();FillUpper(composer);
            using(var entry=Entry(composer,null)){
                entry.Show(composer);Application.DoEvents();
                TypeAndAdd(entry,"C3 whole");
                var score=(ComposerDocument)Get(composer,"score");
                Check(score.Events.Count==5&&score.Events.Last().Staff==2&&score.Events.Last().Measure==1&&score.Events.Last().Beat==1,"Fresh typed C3 goes to lower staff beneath four upper quarters");
                entry.Close();
            }
            Close(composer);
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();FillUpper(composer);
            var score=(ComposerDocument)Get(composer,"score");
            var draft=new ComposerEntryDraft{Current=new ComposerEvent{PartId=score.Parts[0].Id,Staff=1,Voice=1,Measure=1,Beat=1,Duration="quarter"},PianoStaffMode=-1,PianoSelectorPreferred=false,Advanced=false};
            using(var entry=Entry(composer,draft)){
                entry.Show(composer);Application.DoEvents();
                bool automatic=Named<ComboBox>(entry,"Staff").SelectedIndex==0;
                Console.WriteLine("Older draft initial Staff: "+Named<ComboBox>(entry,"Staff").Text);
                TypeAndAdd(entry,"C3 whole");
                score=(ComposerDocument)Get(composer,"score");
                Check(automatic,"Older piano draft opens with Automatic from pitch");
                Check(score.Events.Count==5&&score.Events.Last().Staff==2&&score.Events.Last().Measure==1&&score.Events.Last().Beat==1,"Older draft typed C3 goes to lower staff without voice change");
                entry.Close();
            }
            Close(composer);
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();FillUpper(composer);
            var score=(ComposerDocument)Get(composer,"score");
            var draft=new ComposerEntryDraft{Current=new ComposerEvent{PartId=score.Parts[0].Id,Staff=1,Voice=1,Measure=1,Beat=1,Duration="quarter"},PianoStaffMode=1,PianoSelectorPreferred=false};
            using(var entry=Entry(composer,draft)){
                entry.Show(composer);Application.DoEvents();
                Check(Named<ComboBox>(entry,"Staff").SelectedIndex==1,"Deliberate upper-staff override is preserved");
                var box=Named<TextBox>(entry,"Piano note or chord");box.Focus();box.Text="C3 whole";Application.DoEvents();
                Call(entry,"RefreshPosition","");
                Check(((TextBox)Get(entry,"position")).Text.Contains("upper Piano staff override"),"Position report names the explicit staff override");
                string failure="";try{Call(entry,"AddCurrent",true,false);}catch(Exception error){failure=error.GetBaseException().Message;}
                Check(failure.Contains("upper piano staff")&&failure.Contains("C3 whole")&&failure.Contains("C4 quarter")&&failure.Contains("Automatic from pitch"),"Overlap error names assigned staff and existing note, then explains automatic placement");
                Check(((ComposerDocument)Get(composer,"score")).Events.Count==4,"Rejected same-staff overlap does not add an event");
                entry.Close();
            }
            Close(composer);
        }
        {
            var score=new ComposerDocument();score.Parts=ComposerInstruments.Template(0);
            var part=score.Parts[0];
            score.Events.Add(new ComposerEvent{Id="existingLower",PartId=part.Id,Measure=1,Beat=1,Staff=2,Voice=1,Duration="whole",Pitches=new List<ComposerPitch>{new ComposerPitch{Name="C3"}}});
            var duplicate=new ComposerEvent{Id="secondLower",PartId=part.Id,Measure=1,Beat=1,Staff=2,Voice=1,Duration="whole",Pitches=new List<ComposerPitch>{new ComposerPitch{Name="C3"}}};
            string failure="";try{ScoreComposer.Apply(score,new ComposerProposal{Actions=new List<ComposerAction>{new ComposerAction{Op="add",Event=duplicate}}});}catch(Exception error){failure=error.GetBaseException().Message;}
            Check(failure.Contains("lower piano staff")&&failure.Contains("C3 whole")&&failure.Contains("Edit or remove a note"),"A real duplicate identifies the occupied lower staff rather than prescribing another voice");
            Check(score.Events.Count==1,"Rejected lower-staff duplicate leaves the original score unchanged");
        }
        {
            var score=new ComposerDocument();score.Parts=ComposerInstruments.Template(0);
            var context=new ComposerContext{PartId=score.Parts[0].Id,Measure=1,Beat=1,Staff=1,Voice=1,Duration="quarter"};
            var phrase="measure 1 beat 1 right hand C4 D4 E4 G4 quarter notes\nmeasure 1 beat 1 left hand C3 whole note";
            var applied=ScoreComposer.Apply(score,ComposerLanguage.Local(score,context,phrase));
            Check(applied.Events.Count==5&&applied.Events.Count(e=>e.Staff==1)==4&&applied.Events.Count(e=>e.Staff==2&&e.Measure==1&&e.Beat==1&&e.Duration=="whole")==1,"Local phrase allows four upper quarters and one lower whole without another voice");
        }
        Console.WriteLine("Composer piano overlap checks passed: "+passed);
        return 0;
    }catch(Exception error){Console.WriteLine(error.GetBaseException());return 1;}}
}
