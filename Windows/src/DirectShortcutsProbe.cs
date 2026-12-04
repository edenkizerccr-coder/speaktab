using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Windows.Forms;using AccessibleGuitarTabReader;
class DirectShortcutsProbe
{
 static BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Field(object o,string n){return o.GetType().GetField(n,f).GetValue(o);}
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static IEnumerable<Control> All(Control root){foreach(Control c in root.Controls){yield return c;foreach(var d in All(c))yield return d;}}
 static Button Button(Form d,string prefix){return All(d).OfType<Button>().Single(b=>b.AccessibleName.StartsWith(prefix));}
 static bool Key(ReaderForm r,Keys key){Message m=Message.Create(r.Handle,0x100,new IntPtr((int)(key&Keys.KeyCode)),IntPtr.Zero);return (bool)r.GetType().GetMethod("ProcessCmdKey",f).Invoke(r,new object[]{m,key});}
 static List<ReaderShortcutAction> Actions(ReaderForm r){return (List<ReaderShortcutAction>)Field(r,"readerShortcutActions");}
 static ReaderShortcutAction Action(List<ReaderShortcutAction> a,string suffix){return a.Single(x=>x.Id.EndsWith(" > "+suffix));}
 [STAThread]static int Main(){try{
  Application.EnableVisualStyles();string folder=Path.GetFullPath("work/custom-shortcuts-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);string settings=Path.Combine(folder,"keys.json");
  var overrideField=typeof(ReaderForm).GetField("ShortcutSettingsPathOverride",BindingFlags.Static|BindingFlags.NonPublic);overrideField.SetValue(null,settings);
  string file=Path.Combine(folder,"original.txt");string music="Practice\ne|--0--2--3--|\nB|-----------|\nG|-----------|\nD|-----------|\nA|-----------|\nE|-----------|";File.WriteAllText(file,music);
  Keys chosen=Keys.Control|Keys.Alt|Keys.Shift|Keys.F11;
  using(var r=ReaderProbeSetup.Create()){
   r.GetType().GetField("practiceStorageOverride",f).SetValue(r,folder);r.OpenPath(file);r.Show();Application.DoEvents();var a=Actions(r);Check(a.Single(x=>x.Id=="File > Find classical and instrument scores (Q)...").DisplayId=="File > Find notation (Q)..."&&a.Single(x=>x.Id=="File > Find classical and instrument scores (Q)...").Key==(Keys.Control|Keys.Shift|Keys.F),"Notation score search keeps its stored action ID and Ctrl+Shift+F while displaying its new name");Check(a.Single(x=>x.Id=="Help > Report a bug / email Eden").DisplayId=="Help > Report a bug / email the developer","Contact wording changes without losing its legacy stored action ID");var loop=Action(a,"Loop current measure");
   int optionalDefaults = a.Count(x => x.BasicKey == Keys.None && x.DefaultKey != Keys.None);
   var dispatch=(Dictionary<Keys,ToolStripMenuItem>)Field(r,"directReaderShortcuts");
   var settingItems=(HashSet<ToolStripMenuItem>)Field(r,"settingsCommands");
   int fixedSettings=a.Count(x=>x.BasicKey!=Keys.None&&x.Key!=Keys.None&&settingItems.Contains(x.Item));
   int fixedDetached=a.Count(x=>x.BasicKey!=Keys.None&&x.Key!=Keys.None&&x.Item.Owner==null&&!settingItems.Contains(x.Item));
   Check(optionalDefaults > 0 && fixedSettings > 0 && fixedDetached > 0 &&
       dispatch.Count == optionalDefaults + fixedSettings + fixedDetached &&
       a.Where(x => x.BasicKey == Keys.None).All(x => x.Key == x.DefaultKey),
       "Optional defaults remain editable; basic keys, including hidden Ctrl+R, remain fixed");
   foreach(var route in new[]{
    new{Id="Voice > Voice settings",Key=Keys.Control|Keys.Alt|Keys.O},
    new{Id="Voice > Choose AI voice",Key=Keys.Control|Keys.Alt|Keys.V},
    new{Id="Voice > Speak answers on/off",Key=Keys.Control|Keys.Alt|Keys.S},
    new{Id="Voice > Continue listening on/off",Key=Keys.Control|Keys.Alt|Keys.H}
   }){
    var action=a.Single(x=>x.Id==route.Id);
    ToolStripMenuItem bound;
    Check(action.BasicKey==route.Key&&action.Key==route.Key&&settingItems.Contains(action.Item)&&
      dispatch.TryGetValue(route.Key,out bound)&&Object.ReferenceEquals(bound,action.Item),
      "Existing voice command remains directly bound after Settings reparenting: "+route.Id);
   }
   Check(Action(a,"Beats and chords").Key==(Keys.Control|Keys.D2)&&Action(a,"Play from selection").Key==(Keys.Control|Keys.P),"Established basic score and playback shortcuts remain assigned");
   Check(ReaderShortcutStore.Validate(a,loop,Keys.Control|Keys.P)!=null&&ReaderShortcutStore.Validate(a,loop,Keys.Control|Keys.C)!=null,"Basic and text-editing keys cannot be overwritten");
   Check(ReaderShortcutStore.Validate(a,loop,Keys.Insert)!=null&&ReaderShortcutStore.Validate(a,loop,Keys.CapsLock)!=null,"Screen-reader modifier keys cannot be assigned");
   Check(ReaderShortcutStore.Validate(a,loop,chosen)==null,"User can choose an optional combination without an app conflict");
   using(var d=new ReaderShortcutSettingsForm(a,settings)){
    d.Show(r);Application.DoEvents();var find=All(d).OfType<TextBox>().Single(t=>t.AccessibleName=="Find an action to customize");var list=All(d).OfType<ListBox>().Single();
    Check(find.Focused,"Keyboard settings starts in its labelled search field");find.Text="Loop current measure";Check(list.Items.Count==1,"Action search narrows the accessible list");
    var box=All(d).OfType<TextBox>().Single(t=>t.AccessibleName=="New shortcut");
    typeof(Control).GetMethod("OnKeyDown",f).Invoke(box,new object[]{new KeyEventArgs(chosen)});Button(d,"Assign shortcut").PerformClick();
    Check(d.Actions.Single(x=>x.Id==loop.Id).Key==chosen,"Capture and Assign stages the user's selected combination");
    var other=d.Actions.Single(x=>x.Id.EndsWith(" > Where am I"));Check(ReaderShortcutStore.Validate(d.Actions,other,chosen)!=null,"Duplicate custom assignments identify the existing action");
    Check(!File.Exists(settings),"Assignment is not persisted before Save and close");Button(d,"Save shortcuts").PerformClick();Check(d.DialogResult==DialogResult.OK&&File.Exists(settings),"Save and close persists optional assignments");
   }
   using(var d=new ReaderShortcutSettingsForm(a,settings)){d.Show(r);Application.DoEvents();Button(d,"Restore optional default").PerformClick();Button(d,"Cancel shortcut").PerformClick();Check(ReaderShortcutStore.Load(settings).ContainsKey(loop.Id),"Cancel discards unsaved reset without changing saved settings");}
   Check(File.ReadAllText(file)==music,"Shortcut editing preserves source music");
  }
  using(var r=ReaderProbeSetup.Create()){
   r.GetType().GetField("practiceStorageOverride",f).SetValue(r,folder);r.OpenPath(file);r.Show();Application.DoEvents();var a=Actions(r);var loop=Action(a,"Loop current measure");
   Check(loop.Key==chosen&&loop.Item.AccessibleName.Contains(new KeysConverter().ConvertToString(chosen)),"Restart restores saved keys and accessible menu labels");
   bool sawLoopSettings=false,keyRan=false;
   using(var acceptLoop=new System.Windows.Forms.Timer{Interval=50}){acceptLoop.Tick+=delegate{var dialog=Application.OpenForms.OfType<LoopSettingsForm>().FirstOrDefault();if(dialog==null)return;sawLoopSettings=true;acceptLoop.Stop();((Button)dialog.AcceptButton).PerformClick();};acceptLoop.Start();keyRan=Key(r,chosen);acceptLoop.Stop();}
   Check(keyRan&&sawLoopSettings&&(bool)Field(r,"loopEnabled"),"User-assigned shortcut opens one-measure speed options and enables the loop");
   using(var d=new ReaderShortcutSettingsForm(a,settings)){d.Show(r);Application.DoEvents();var find=All(d).OfType<TextBox>().Single(t=>t.AccessibleName=="Find an action to customize");find.Text="Loop current measure";Check(Button(d,"Clear selected optional").Enabled,"Selected optional shortcut can be cleared");Button(d,"Clear selected optional").PerformClick();Check(d.Actions.Single(x=>x.Id==loop.Id).Key==Keys.None,"Clear stages an unassigned optional shortcut");Button(d,"Save shortcuts").PerformClick();Check(d.DialogResult==DialogResult.OK,"Save closes the shortcut editor");}
   Check(ReaderShortcutStore.Load(settings).ContainsKey(loop.Id)&&ReaderShortcutStore.Load(settings)[loop.Id]==0,"Clear and Save explicitly stores a cleared default");
  }
  using(var r=ReaderProbeSetup.Create()){Check(Action(Actions(r),"Loop current measure").Key==Keys.None,"Cleared default remains unassigned after restart");}
  File.WriteAllText(settings,"broken json");using(var r=ReaderProbeSetup.Create()){
   var actions=Actions(r);
   Check(actions.Where(x=>x.BasicKey==Keys.None).All(x=>x.Key==x.DefaultKey),"Malformed settings restore the documented optional defaults");}
  using(var r=ReaderProbeSetup.Create()){
   var a=Actions(r);var loop=Action(a,"Loop current measure");var location=Action(a,"Where am I");
   Keys first=loop.DefaultKey, second=location.DefaultKey;loop.Key=second;location.Key=first;ReaderShortcutStore.Save(settings,a);
  }
  using(var r=ReaderProbeSetup.Create()){var a=Actions(r);Check(Action(a,"Loop current measure").Key==Action(a,"Where am I").DefaultKey&&Action(a,"Where am I").Key==Action(a,"Loop current measure").DefaultKey,"Swapped default assignments reload without stale default collisions");}
  File.WriteAllText(settings,"{}");
  using(var r=ReaderProbeSetup.Create()){
   var chart=new BeatChart{Title="Chord and lyric navigation",SourceText="Original words remain here"};
   chart.Beats.Add(new BeatStep{Bar=1,Beat=1,ChordName="C",IsChange=true,LyricText="Opening words",LyricCue="Opening",LyricIsVocal=true});
   chart.Beats.Add(new BeatStep{Bar=1,Beat=2,ChordName="C",IsChange=false});
   chart.Beats.Add(new BeatStep{Bar=2,Beat=1,ChordName="C",IsChange=true});
   chart.Beats.Add(new BeatStep{Bar=3,Beat=1,ChordName="G",IsChange=true,LyricText="All the words for this chord",LyricCue="this chord",LyricIsVocal=true});
   r.GetType().GetMethod("DisplayBeatChart",f).Invoke(r,new object[]{chart,null,false});r.Show();Application.DoEvents();
   var list=(Control)Field(r,"eventList");list.Focus();Application.DoEvents();
   var next=Action(Actions(r),"Next chord change");
   Check(next.Key==(Keys.Alt|Keys.Right)&&next.Item.ShortcutKeys==(Keys.Alt|Keys.Right)&&next.Item.AccessibleName.Contains("Alt+Right"),"Next chord has a visible and accessible direct Alt+Right shortcut");
   Check(Key(r,Keys.Alt|Keys.Right)&&(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==3,"Alt+Right skips repeated C across the measure boundary and reaches G");
   Check(Key(r,Keys.Alt|Keys.Shift|Keys.L),"Lyrics shortcut dispatches from the selected chord");
   var status=(TextBox)Field(r,"statusBox");
   Check(status.Focused&&status.Text=="Printed lyrics: All the words for this chord"&&(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==3,"Lyrics-only result contains the complete supplied words without source inspection or changing position");
   Check(Key(r,Keys.Alt|Keys.Left)&&(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==0,"Alt+Left works directly from the lyric result without opening a menu");
   var source=(TextBox)Field(r,"sourceBox");source.ReadOnly=false;source.Focus();Application.DoEvents();
   Check(!Key(r,Keys.V)&&(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==0,"V remains ordinary typing and is not a chord shortcut");
   Check(Key(r,Keys.Alt|Keys.Right)&&(int)r.GetType().GetMethod("SelectedGlobalIndex",f).Invoke(r,null)==3,"Alt+Right works directly elsewhere in the reader as a real menu shortcut");
   Check(TutorialContent76.All[3].Steps[2].Contains("Alt+Shift+L")&&TutorialContent76.All[3].Steps[2].Contains("Alt+Right Arrow")&&!TutorialContent76.All[3].Steps[2].Contains("Ctrl+1")&&!TutorialContent76.All[3].Steps[2].Contains("press V"),"Lesson 4 step 3 directly explains chord movement and lyrics without requiring source inspection");
  }
  overrideField.SetValue(null,null);Console.WriteLine("Custom shortcut checks passed. JAWS/NVDA and operating-system interception are not detected or physically tested.");return 0;
 }catch(Exception e){Console.WriteLine(e.GetBaseException());return 1;}}
}

