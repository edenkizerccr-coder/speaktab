using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using System.Collections.Generic;using AccessibleGuitarTabReader;
class LoopSetupProbe
{
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}static void Set(object o,string n,object v){o.GetType().GetField(n,F).SetValue(o,v);}static object Call(object o,string n,params object[] args){return o.GetType().GetMethod(n,F).Invoke(o,args);}
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static IEnumerable<Control> All(Control c){foreach(Control child in c.Controls){yield return child;foreach(var nested in All(child))yield return nested;}}
 static string Apply(ReaderForm r,int first,int last,bool keep,bool automatic,int start,int target,int step,int repetitions){return (string)r.GetType().GetMethods(F).Single(m=>m.Name=="ApplyLoopSettings"&&m.GetParameters().Length==8).Invoke(r,new object[]{first,last,keep,automatic,start,target,step,repetitions});}
 static void Dialog(Action open,Action<LoopSettingsForm> inspect,bool apply){Exception failure=null;using(var timer=new Timer{Interval=80}){timer.Tick+=delegate{var f=Application.OpenForms.Cast<Form>().OfType<LoopSettingsForm>().FirstOrDefault();if(f==null)return;timer.Stop();try{inspect(f);if(apply)((Button)f.AcceptButton).PerformClick();else f.DialogResult=DialogResult.Cancel;}catch(Exception ex){failure=ex;f.DialogResult=DialogResult.Cancel;}};timer.Start();open();}if(failure!=null)throw failure;}
 [STAThread]static int Main(){try{Application.EnableVisualStyles();string folder=Path.GetFullPath("work/loop-setup-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);string path=Path.Combine(folder,"original.txt"),music="Original integrated-loop fixture\ne|--0--2--|--3--5--|\nB|--0--2--|--3--5--|\nG|--------|--------|\nD|--------|--------|\nA|--------|--------|\nE|--------|--------|";File.WriteAllText(path,music);
 using(var r=ReaderProbeSetup.Create()){Set(r,"practiceStorageOverride",folder);r.OpenPath(path);r.Show();Application.DoEvents();var plan=(GradualSpeedPlan)Get(r,"gradualSpeed");
 Check(Apply(r,1,2,false,true,60,80,5,2).StartsWith("Loop enabled")&&plan.Enabled&&(int)Get(r,"playbackSpeed")==60&&(bool)Get(r,"loopEnabled"),"One transaction establishes a new range and automatic speed without a separate setup step");
 Set(r,"loopStart",1);Set(r,"loopEnd",2);Call(r,"GoToGlobalPosition",2,false);int position=(int)Call(r,"SelectedGlobalIndex");
 Check(Apply(r,1,2,true,true,55,75,5,2).StartsWith("Loop enabled")&&(int)Get(r,"loopStart")==1&&(int)Get(r,"loopEnd")==2&&(int)Call(r,"SelectedGlobalIndex")==position,"Speed-only change preserves exact partial-beat endpoints and score position");
 Call(r,"AdvanceGradualSpeed");Check(plan.Completed==1,"Existing repetition progress is established");
 Check(Apply(r,1,2,true,true,55,75,5,2).StartsWith("Loop settings unchanged")&&plan.Completed==1,"Unchanged settings do not reset loop progress");
 Check(Apply(r,1,2,true,true,90,70,5,2).Contains("unchanged")&&plan.Start==55&&plan.Target==75&&plan.Completed==1&&(int)Get(r,"playbackSpeed")==55,"Invalid speed plan changes neither endpoints, speed nor repetition progress");
 Check(Apply(r,999,1000,false,true,60,90,5,2).Contains("unchanged")&&(int)Get(r,"loopStart")==1&&plan.Target==75,"Absent measure range cannot partially update the speed plan");
 Dialog(()=>Call(r,"ShowMeasureLoop"),f=>{Check(All(f).OfType<NumericUpDown>().Count()==7,"Loop range, steady speed and four increase values are in one native window");Check(f.KeepRange&&f.UseGradualSpeed,"Reopened setup retains the existing partial range and speed plan");All(f).OfType<NumericUpDown>().Single(n=>n.AccessibleName=="First measure included in loop").Value=2;Check(!f.KeepRange,"Editing a measure intentionally chooses a new whole-measure range");All(f).OfType<NumericUpDown>().Single(n=>n.AccessibleName=="Target playback speed percent").Value=99;},false);
 Check((int)Get(r,"loopStart")==1&&(int)Get(r,"loopEnd")==2&&plan.Target==75&&plan.Completed==1&&(int)Get(r,"playbackSpeed")==55,"Cancel preserves range, automatic speed and repetition progress atomically");
 Dialog(()=>Call(r,"ShowGradualSpeed"),f=>Check(f.Text=="Loop measures"&&All(f).OfType<NumericUpDown>().Any(n=>n.AccessibleName=="First measure included in loop"),"Legacy gradual-speed entry opens the same combined loop setup"),false);
 Dialog(()=>Call(r,"ShowMeasureLoop"),f=>{All(f).OfType<NumericUpDown>().Single(n=>n.AccessibleName=="Starting playback speed percent").Value=60;All(f).OfType<NumericUpDown>().Single(n=>n.AccessibleName=="Target playback speed percent").Value=90;},true);
 Check(plan.Start==60&&plan.Target==90&&(int)Get(r,"playbackSpeed")==60&&(int)Get(r,"loopStart")==1&&(int)Get(r,"loopEnd")==2,"Actual Enable loop button applies speed and preserves checked exact endpoints");
 Check(Apply(r,1,2,true,false,60,90,5,2).StartsWith("Loop enabled")&&!plan.Enabled&&(int)Get(r,"playbackSpeed")==60&&(bool)Get(r,"loopEnabled"),"Turning increases off preserves loop and current speed");
 Call(r,"GoToGlobalPosition",0,false);
 var current=r.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(m=>m.Text.Replace("&","")=="Practice").DropDownItems.OfType<ToolStripMenuItem>().Single(m=>m.Text.Replace("&","")=="Loop current measure");
 Dialog(()=>current.PerformClick(),f=>{Check(f.FirstMeasure==1&&f.LastMeasure==1,"Current-measure command preselects exactly one measure");var steady=All(f).OfType<NumericUpDown>().Single(n=>n.AccessibleName=="Steady loop playback speed percent");Check(steady.Enabled,"Steady speed is editable without enabling automatic increases");steady.Value=75;},true);
 Check((int)Get(r,"playbackSpeed")==75&&!plan.Enabled&&(bool)Get(r,"loopEnabled")&&
  (int)Get(r,"loopStart")==0,"One-measure menu loop applies its chosen steady speed");
 Check(File.ReadAllText(path)==music,"Combined loop setup preserves original music");}
 Console.WriteLine("Integrated loop checks passed. Physical audio and JAWS remain hands-on checks.");return 0;}catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
