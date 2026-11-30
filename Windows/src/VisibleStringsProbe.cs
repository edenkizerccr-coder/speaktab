using System;using System.Linq;using System.Reflection;using System.Collections.Generic;using AccessibleGuitarTabReader;
class VisibleStringsProbe {
static BindingFlags f=BindingFlags.NonPublic|BindingFlags.Instance;
static object Get(object r,string n){return r.GetType().GetField(n,f).GetValue(r);}
static object Call(object r,string n,params object[] a){return r.GetType().GetMethod(n,f).Invoke(r,a);}
static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS: "+label);}
static string[] CurrentRows(object reader,StableScoreList list){var groups=(List<int>)Get(reader,"staticRowGroups");int selected=list.SelectedIndex;return Enumerable.Range(0,list.Items.Count).Where(i=>groups[i]==groups[selected]).Select(i=>list.Items[i].ToString()).ToArray();}
[STAThread]static int Main(){try{using(var r=ReaderProbeSetup.Create()){
var c=new BeatChart{Title="Visible strings static fixture"};
c.Beats.Add(new BeatStep{Bar=1,Beat=1,PlaybackQuarter=0,Frets=new[]{-1,0,-1,-1,-1,3}});
c.Beats.Add(new BeatStep{Bar=1,Beat=2,PlaybackQuarter=1,Frets=new[]{-1,-1,-1,2,-1,3}});
c.Beats.Add(new BeatStep{Bar=1,Beat=3,PlaybackQuarter=2,SpokenText="string 3 muted",Frets=new[]{-1,-1,-1,-1,-1,-1}});
c.Beats.Add(new BeatStep{Bar=1,Beat=4,PlaybackQuarter=3,SpokenText="Quarter rest",Frets=new[]{-1,-1,-1,-1,-1,-1}});
Call(r,"DisplayBeatChart",c,null,false);var list=(StableScoreList)Get(r,"eventList");
Check(CurrentRows(r,list).Length==2&&CurrentRows(r,list)[0].Contains("String 2: open"),"Only two supplied strings occur in active first beat");
list.SelectedIndex=1;Call(r,"GoToAdjacentPosition",1);
Check((int)Call(r,"SelectedGlobalIndex")==1&&CurrentRows(r,list).Length==2&&list.SelectedItem.ToString().Contains("String 6:"),"Next beat preserves selected string 6 and two-string group");
Call(r,"GoToAdjacentPosition",1);Check(CurrentRows(r,list).Length==1&&CurrentRows(r,list)[0].Contains("String 3: muted"),"Mute has one accessible active row");
Call(r,"GoToAdjacentPosition",1);Check(CurrentRows(r,list).Length==1&&CurrentRows(r,list)[0].EndsWith("Rest."),"Rest has one accessible active row");
Check(c.Beats.Count==4,"Music model remains four positions");
}return 0;}catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}

