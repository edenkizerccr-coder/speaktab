using System;using System.Collections.Generic;using System.Linq;using System.Reflection;using System.Threading;using System.Threading.Tasks;using System.Windows.Forms;using AccessibleGuitarTabReader;
class ComposerEntryProbe {
static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}
static void Set(object o,string n,object v){o.GetType().GetField(n,F).SetValue(o,v);}
static object Call(object o,string n,params object[] a){return o.GetType().GetMethod(n,F).Invoke(o,a);}
static void Check(bool ok,string s){if(!ok)throw new Exception(s);Console.WriteLine("PASS: "+s);}
static void Reject(Action a,string s){bool rejected=false;try{a();}catch{rejected=true;}Check(rejected,s);}
static ComposerDocument Entry(ComposerDocument s,string text){return ScoreComposer.Apply(s,ComposerLanguage.Local(s,new ComposerContext(),text));}
static IEnumerable<Control> All(Control c){foreach(Control child in c.Controls){yield return child;foreach(var x in All(child))yield return x;}}
[STAThread]static int Main(){try{
 var empty=new ComposerDocument();string unchanged=ComposerJson.Write(empty);
 var spelled=Entry(empty,"measure one beat two right hand C sharp four plus E four quarter note lyric \"one sharp word\"");
 var e=spelled.Events.Single();Check(e.Measure==1&&e.Beat==2&&e.Pitches[0].Name=="C#4"&&e.Pitches[1].Name=="E4"&&e.Lyrics[0].Text=="one sharp word","Spoken pitch and position spellings preserve the quoted lyric");
 Check(Entry(empty,"middle C half note").Events.Single().Pitches.Single().Name=="C4","Middle C resolves to the stated C4 convention");
 Check(Entry(empty,"C double   flat four quarter note").Events.Single().Pitches.Single().Name=="Cbb4","Double accidentals survive flexible spacing");
 Check(Entry(empty,"C4 then D4 then E4 eighth notes").Events.Select(n=>n.Beat).SequenceEqual(new[]{1m,1.5m,2m}),"Then advances the exact written duration");
 Reject(()=>Entry(empty,"measure 1 beat 5 C4 quarter note"),"An out-of-range beat cannot silently move into another measure");
 Reject(()=>Entry(empty,"measure 0 beat 1 C4 quarter note"),"Measure zero is rejected");
 Reject(()=>Entry(empty,"measure 5 beat 1 C4 quarter note"),"Entry outside the score asks for more measures");
 Reject(()=>Entry(empty,"C4 and E4 quarter notes"),"Ambiguous and asks for chord or sequence wording");
 Reject(()=>Entry(empty,"C4 plus E4 then G4 quarter notes"),"A chord followed by a note needs separate explicit instructions");
 Reject(()=>Entry(empty,"C4 quarter note glissando"),"Unsupported musical directions cannot be partly applied");
 Check(ComposerJson.Write(empty)==unchanged,"Rejected and proposed entries leave the original document intact");
 var crossing=Entry(empty,"measure 1 beat 4 C4 half note");
 foreach(string op in new[]{"copy_measures","delete_measures"})Reject(()=>ScoreComposer.Apply(crossing,new ComposerProposal{Actions=new List<ComposerAction>{new ComposerAction{Op=op,From=2,To=2,Destination=3}}}),"Arrange operation "+op+" cannot cut off a crossing note");
 Reject(()=>ScoreComposer.Apply(crossing,new ComposerProposal{Actions=new List<ComposerAction>{new ComposerAction{Op="insert_measures",From=2,Number=1}}}),"Inserting inside a crossing note asks for an explicit split");
 var moved=ScoreComposer.Apply(crossing,new ComposerProposal{Actions=new List<ComposerAction>{new ComposerAction{Op="insert_measures",From=1,Number=2}}});
 Check(moved.Settings.Measures==6&&moved.Events.Single().Measure==3&&moved.Events.Single().Duration=="half","Insertion before a complete event preserves its duration and moves its measure");
 var duplicate=ComposerJson.Clone(empty);duplicate.Parts.Add(new ComposerPart{Id="P2",Name="piano"});Reject(()=>ScoreComposer.Validate(duplicate),"Part names must identify one unique destination");
 using(var f=new ScoreComposerForm()){
  f.Show();Application.DoEvents();var shortScore=new ComposerDocument();shortScore.Settings.Measures=1;Set(f,"score",shortScore);Call(f,"RefreshScore");((ComboBox)Get(f,"staff")).SelectedIndex=1;
  using(var timer=new System.Windows.Forms.Timer{Interval=30}){
   timer.Tick+=delegate{var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(x=>x.Text=="Create a new score");if(dialog==null)return;timer.Stop();All(dialog).OfType<ComboBox>().Single(x=>x.AccessibleName=="Parts").SelectedItem="Voice and piano";All(dialog).OfType<Button>().Single(x=>x.Text.Replace("&","")=="Create score").PerformClick();};
   timer.Start();Call(f,"NewScore");
  }
  var created=(ComposerDocument)Get(f,"score");Check(created.Settings.Measures==4&&created.Parts.Select(p=>p.Kind).SequenceEqual(new[]{"Voice","Piano"})&&((ComboBox)Get(f,"staff")).SelectedIndex==0&&((NumericUpDown)Get(f,"playTo")).Value==4,"New score resets a short project's numeric ranges and entry staff");
  var request=(TextBox)Get(f,"request");request.Text="Propose one note";var response=new TaskCompletionSource<string>();f.InterpretationOverride=(model,prompt,token)=>response.Task;var task=(Task)Call(f,"InterpretAsync");Call(f,"Stop");response.SetResult(ComposerJson.Write(new ComposerProposal{Actions=new List<ComposerAction>{new ComposerAction{Op="add",Event=new ComposerEvent{PartId="P1",Pitches=new List<ComposerPitch>{new ComposerPitch{Name="C4"}}}}}}));
  var deadline=DateTime.UtcNow.AddSeconds(10);while(!task.IsCompleted&&DateTime.UtcNow<deadline){Application.DoEvents();Thread.Sleep(5);}Check(task.IsCompleted,"Cancelled interpretation completes promptly");task.GetAwaiter().GetResult();Check(Get(f,"candidate")==null&&created.Events.Count==0,"Cancelled interpretation cannot offer a late response even when a provider ignores cancellation");
  Set(f,"dirty",false);f.Close();
 }
 Console.WriteLine("Entry ambiguity, arrangement boundaries, cancellation and native New score checks complete. No provider or microphone used.");return 0;
}catch(Exception ex){Console.WriteLine(ex.GetBaseException());return 1;}}
}
