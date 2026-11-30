using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class Composer188EnterKeyProbe {
    [DllImport("user32.dll")]static extern IntPtr GetFocus();
    [DllImport("user32.dll")]static extern bool PostMessage(IntPtr window,uint message,IntPtr key,IntPtr details);
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static int passed;
    static void Check(bool yes,string name){if(!yes)throw new Exception(name);passed++;Console.WriteLine("PASS: "+name);}
    static object Field(object owner,string name){return owner.GetType().GetField(name,Flags).GetValue(owner);}
    static object Call(object owner,string name,params object[] args){return owner.GetType().GetMethod(name,Flags).Invoke(owner,args);}
    static IEnumerable<Control> All(Control parent){foreach(Control child in parent.Controls){yield return child;foreach(var nested in All(child))yield return nested;}}
    static T Named<T>(Form form,string name) where T:Control{return All(form).OfType<T>().Single(control=>control.AccessibleName==name);}
    static Form Entry(ScoreComposerForm composer){
        var score=(ComposerDocument)Field(composer,"score");
        var context=new ComposerContext{PartId=score.Parts[0].Id,Measure=1,Beat=1,Staff=1,Voice=1,Duration="quarter"};
        var type=typeof(ScoreComposerForm).Assembly.GetType("AccessibleGuitarTabReader.ComposerEntryWindow");
        Func<ComposerProposal,ComposerDocument> apply=proposal=>(ComposerDocument)Call(composer,"ApplyEnteredNotesDirectly",proposal);
        Func<ComposerDocument> undo=()=>(ComposerDocument)Call(composer,"UndoEnteredNote");
        return (Form)Activator.CreateInstance(type,new object[]{score,context,null,new Func<ComposerEntryDraft,bool>(value=>true),apply,undo});
    }
    static ComposerDocument Score(ScoreComposerForm composer){return (ComposerDocument)Field(composer,"score");}
    static void Key(Form form,Keys key){
        form.Activate();Application.DoEvents();
        IntPtr focused=GetFocus();if(focused==IntPtr.Zero)throw new Exception("No focused control for key dispatch.");
        if(!PostMessage(focused,0x100,new IntPtr((int)key),new IntPtr(1)))throw new Exception("Could not post key down.");
        if(!PostMessage(focused,0x101,new IntPtr((int)key),new IntPtr(unchecked((int)0xC0000001))))throw new Exception("Could not post key up.");
        Application.DoEvents();
    }
    static void Clean(ScoreComposerForm composer){typeof(ScoreComposerForm).GetField("dirty",Flags).SetValue(composer,false);composer.Close();}

    [STAThread]static int Main(){try{
        Application.EnableVisualStyles();
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            using(var entry=Entry(composer)){
                entry.Show(composer);Application.DoEvents();
                var letter=Named<ComboBox>(entry,"Pitch letter");
                var octave=Named<NumericUpDown>(entry,"Pitch octave");
                var duration=Named<ComboBox>(entry,"Duration");
                var report=(TextBox)Field(entry,"position");
                letter.Focus();Key(entry,Keys.F11);
                Check(letter.Focused&&Score(composer).Events.Count==0&&report.AccessibleName.Contains("Enter adds C4 as quarter note"),"Real F11 reports the selected note and keeps its selector focused");
                Key(entry,Keys.Enter);
                Check(Score(composer).Events.Count==1&&Score(composer).Events[0].Pitches.Single().Name=="C4"&&letter.Focused,"One real Enter after F11 adds C4 exactly once and returns to the selector");
                foreach(string name in new[]{"D","E","G"}){letter.SelectedItem=name;letter.Focus();Key(entry,Keys.Enter);}
                Check(Score(composer).Events.Count==4&&Score(composer).Events.All(note=>note.Staff==1&&note.Measure==1)&&Score(composer).Events.Select(note=>note.Beat).SequenceEqual(new[]{1m,2m,3m,4m}),"Real Enter adds four separate upper-staff quarters without duplication");
                octave.Value=3;letter.SelectedItem="C";duration.SelectedItem="whole";letter.Focus();Key(entry,Keys.F11);
                Check(letter.Focused&&report.Text.Contains("measure 1, beat 1, lower Piano staff"),"F11 leaves the lower-hand selection ready at its independent position");
                Key(entry,Keys.Enter);
                var lower=Score(composer).Events.Last();
                Check(Score(composer).Events.Count==5&&lower.Staff==2&&lower.Measure==1&&lower.Beat==1&&lower.Duration=="whole"&&lower.Pitches.Single().Name=="C3","One real Enter writes the lower whole note below the four upper quarters");
                letter.SelectedItem="D";duration.Focus();Key(entry,Keys.Enter);
                Check(Score(composer).Events.Count==6&&Score(composer).Events.Last().Pitches.Single().Name=="D3"&&letter.Focused,"Real Enter in Duration commits once and returns to Pitch letter");
                var typed=Named<TextBox>(entry,"Piano note or chord");typed.Focus();typed.Text="C4 quarter";Key(entry,Keys.F11);
                Check(typed.Focused&&report.Text.Contains("Enter adds C4 as quarter note"),"F11 in typed note entry retains its text-box focus");
                Key(entry,Keys.Enter);
                Check(Score(composer).Events.Count==7&&Score(composer).Events.Last().Pitches.Single().Name=="C4"&&typed.Focused,"Real Enter in typed piano input adds once and keeps typed entry ready");
                var reading=(ListBox)Field(entry,"appliedScore");reading.Focus();Key(entry,Keys.Enter);
                Check(Score(composer).Events.Count==7&&report.AccessibleName.Contains("Enter here does not add a note"),"Real Enter in Applied score reading never adds a note");
                entry.Close();
            }
            Clean(composer);
        }
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            using(var entry=Entry(composer)){
                entry.Show(composer);Application.DoEvents();
                var letter=Named<ComboBox>(entry,"Pitch letter");
                var review=(CheckBox)Field(entry,"reviewBeforeAdding");
                var report=(TextBox)Field(entry,"position");
                review.Checked=true;letter.Focus();letter.DroppedDown=true;Key(entry,Keys.Enter);
                var session=(ComposerEntrySession)Field(entry,"session");
                Check(Score(composer).Events.Count==0&&session.Notes.Count==0,"Enter in an open pitch list chooses its highlighted item without adding a note");
                letter.DroppedDown=false;letter.Focus();Key(entry,Keys.Enter);
                Check(Score(composer).Events.Count==0&&session.Notes.Count==1&&report.AccessibleName.Contains("not yet in the score")&&report.AccessibleName.Contains("Preview change")&&report.AccessibleName.Contains("Ctrl+Shift+Enter"),"Real Enter in optional review mode clearly says the note is waiting and how to apply it");
                entry.Close();
            }
            Clean(composer);
        }
        Console.WriteLine("Composer real Enter key checks passed: "+passed);return 0;
    }catch(Exception error){Console.WriteLine(error.GetBaseException());return 1;}}
}
