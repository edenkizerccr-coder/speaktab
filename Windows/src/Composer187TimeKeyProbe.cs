using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Xml;
using AccessibleGuitarTabReader;

class Composer187TimeKeyProbe {
    static readonly BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static int passed;
    static void Check(bool ok,string name){if(!ok)throw new Exception(name);passed++;Console.WriteLine("PASS: "+name);}
    static object Get(object owner,string name){return owner.GetType().GetField(name,F).GetValue(owner);}
    static object Call(object owner,string name,params object[] args){return owner.GetType().GetMethod(name,F).Invoke(owner,args);}
    static IEnumerable<Control> All(Control parent){foreach(Control child in parent.Controls){yield return child;foreach(Control nested in All(child))yield return nested;}}
    static T Named<T>(Form form,string name)where T:Control{return All(form).OfType<T>().Single(control=>control.AccessibleName==name);}
    static bool Key(Form form,Keys key){var msg=new Message();return (bool)form.GetType().GetMethod("ProcessCmdKey",F).Invoke(form,new object[]{msg,key});}
    static void WithDialog(ScoreComposerForm composer,string title,Action<Form> edit,Action open){
        Exception error=null;bool appeared=false;
        using(var timer=new Timer{Interval=25}){
            timer.Tick+=delegate{
                var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(form=>form.Text==title);
                if(dialog==null)return;
                timer.Stop();appeared=true;
                try{edit(dialog);((Button)dialog.AcceptButton).PerformClick();}
                catch(Exception e){error=e;dialog.DialogResult=DialogResult.Cancel;dialog.Close();}
            };
            timer.Start();open();timer.Stop();
        }
        if(error!=null)throw error;
        Check(appeared,title+" opened");
    }
    [STAThread]static int Main(){try{
        Application.EnableVisualStyles();
        using(var composer=new ScoreComposerForm()){
            composer.Show();Application.DoEvents();
            var tabs=(TabControl)Get(composer,"tabs");tabs.SelectedIndex=0;Application.DoEvents();
            Check(All(composer).OfType<Button>().Any(button=>button.AccessibleName=="Time and key signature (Ctrl+Shift+T)"&&button.Visible),"Score shows a direct Time and key signature button without taking an existing Alt command");
            WithDialog(composer,"Create a new score",dialog=>{
                var template=Named<ComboBox>(dialog,"Parts");
                var beats=Named<NumericUpDown>(dialog,"Time signature: beats per measure");
                var unit=Named<ComboBox>(dialog,"Time signature: beat unit");
                var key=Named<ComboBox>(dialog,"Key signature");
                Check(template.Focused,"New score starts at the instrument choice");
                Check(beats.Value==4&&unit.Text=="4"&&key.SelectedIndex==7,"New score defaults to 4/4 with no sharps or flats");
                Check(beats.AccessibleDescription.Contains("Top number")&&unit.AccessibleDescription.Contains("Bottom number")&&key.AccessibleDescription.Contains("C major or A minor"),"Time and key fields explain their meaning to screen readers");
                beats.Value=3;unit.SelectedItem="4";key.SelectedIndex=8;
            },()=>Call(composer,"NewScore"));
            var score=(ComposerDocument)Get(composer,"score");
            Check(score.Settings.Numerator==3&&score.Settings.Denominator==4&&score.Settings.KeyFifths==1,"Fresh score stores 3/4 and the one-sharp key signature");
            var opening=ScoreComposer.BarAt(score,1);
            Check(opening.Numerator==3&&opening.Denominator==4&&opening.KeyFifths==1,"Measure 1 uses the chosen new-score signatures");
            WithDialog(composer,"Time signature and key signature",dialog=>{
                var beats=Named<NumericUpDown>(dialog,"Time signature: beats per measure");
                var unit=Named<ComboBox>(dialog,"Time signature: beat unit");
                var key=Named<ComboBox>(dialog,"Key signature");
                Check(beats.Focused&&beats.Value==3&&unit.Text=="4"&&key.SelectedIndex==8,"Ctrl+Shift+T focuses current time and key choices directly");
                beats.Value=6;unit.SelectedItem="8";key.SelectedIndex=5;
            },()=>Check(Key(composer,Keys.Control|Keys.Shift|Keys.T),"Ctrl+Shift+T is handled from Enter music"));
            Check(tabs.SelectedTab.Text=="Review changes","Time and key change opens Review changes");
            var candidate=(ComposerDocument)Get(composer,"candidate");
            Check(score.Settings.Numerator==3&&candidate.Settings.Numerator==6&&candidate.Settings.Denominator==8&&candidate.Settings.KeyFifths==-2,"Preview keeps original score unchanged and proposes 6/8 with two flats");
            Check(Key(composer,Keys.Control|Keys.Shift|Keys.Enter),"Ctrl+Shift+Enter applies reviewed time and key");
            score=(ComposerDocument)Get(composer,"score");
            Check(score.Settings.Numerator==6&&score.Settings.Denominator==8&&score.Settings.KeyFifths==-2,"Applied score stores 6/8 with two flats");
            var xml=new XmlDocument();xml.LoadXml(ComposerMusicXml.Export(score));
            Check(xml.SelectSingleNode("/score-partwise/part/measure[@number='1']/attributes/time/beats").InnerText=="6"&&
                xml.SelectSingleNode("/score-partwise/part/measure[@number='1']/attributes/time/beat-type").InnerText=="8"&&
                xml.SelectSingleNode("/score-partwise/part/measure[@number='1']/attributes/key/fifths").InnerText=="-2",
                "MusicXML measure 1 exports the applied 6/8 and two-flat key signature");
            var occupied=ComposerJson.Clone(score);
            occupied.Events.Add(new ComposerEvent{Id="timekey1",PartId=occupied.Parts[0].Id,Measure=1,Beat=6,Staff=1,Voice=1,Duration="eighth",Pitches=new List<ComposerPitch>{new ComposerPitch{Name="C4"}}});
            Check(ScoreComposer.Validate(occupied)!=null,"An eighth note on beat 6 fits 6/8");
            var invalid=ComposerJson.Clone(occupied.Settings);invalid.Numerator=3;invalid.Denominator=4;
            bool rejected=false;string message="";
            try{ScoreComposer.Apply(occupied,new ComposerProposal{Actions=new List<ComposerAction>{new ComposerAction{Op="settings",Settings=invalid}}});}
            catch(Exception e){rejected=true;message=e.GetBaseException().Message;}
            Check(rejected&&message.Contains("measure 1, beat 6")&&message.Contains("3/4"),"Changing meter rejects an existing note that no longer fits, with a clear position and meter");
            Check(occupied.Settings.Numerator==6&&occupied.Settings.Denominator==8,"Rejected meter leaves the original score unchanged");
            typeof(ScoreComposerForm).GetField("dirty",F).SetValue(composer,false);composer.Close();
        }
        Console.WriteLine("Time/key UI and score checks passed: "+passed);
        return 0;
    }catch(Exception e){Console.WriteLine(e.GetBaseException());return 1;}}
}
