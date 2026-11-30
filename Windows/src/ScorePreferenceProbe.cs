using System;using System.Collections;using System.Collections.Generic;using System.Linq;using System.Reflection;using System.Text;using System.Threading;using System.Web.Script.Serialization;using System.Windows.Forms;using AccessibleGuitarTabReader;
class ScorePreferenceProbe {
static BindingFlags f=BindingFlags.NonPublic|BindingFlags.Instance;
static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
static VoiceSongOption Option(string ext,string material){return new VoiceSongOption{Title=material,Material=SongDownloads.MusicFormatLabel(ext)+"; "+material,CheckedPage=new SongDownloadPage{Extension=ext,Material=material}};}
static List<VoiceSongOption> Rank(IEnumerable<VoiceSongOption> options,bool chords){return (List<VoiceSongOption>)typeof(TabSearchForm).GetMethod("RankVoiceOptions",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{options,chords});}
static object Field(object o,string n){return o.GetType().GetField(n,f).GetValue(o);}
[STAThread]static int Main(){try{
VoiceSongOption pdf=Option(".pdf","PDF tab"),chord=Option(".txt","Chord chart"),text=Option(".txt","Plain text tab"),xml=Option(".mxl","Structured score"),gp=Option(".gp5","Guitar Pro tab");
var input=new[]{pdf,chord,text,Option(".txt","Another plain tab"),Option(".pdf","Another PDF"),gp,xml};var ranked=Rank(input,false);
Check(ranked[0]==gp&&ranked[1]==xml&&ranked.Count==5,"Verified Guitar Pro and structured scores rank ahead of PDF/text before the five-option limit");
Check(Rank(input,true)[0]==chord,"Requested chord companion ranks first without replacing score preference");
Check(Rank(new[]{text,chord},true)[0]==chord,"Text tab is not mislabeled as a chord companion by its format label");
string html="<html><body><a href='https://example.com/chart.pdf'>PDF</a>";for(int i=0;i<28;i++)html+="<a href='https://example.com/chart"+i+".txt'>Text</a>";html+="<a href='https://example.com/score.gp5'>Guitar Pro</a><script>var extra='https://example.com/extra.pdf';</script></body></html>";
var page=SongDownloads.InspectBytes(new Uri("https://example.com/song"),Encoding.UTF8.GetBytes(html),"text/html");
Check(page.Links.Count==30&&page.Links[0].Url.EndsWith(".gp5"),"Download links still rank Guitar Pro first when the page reaches its thirty-link limit");
Check(SongDownloads.MusicFormatPriority(".GPX")==5&&SongDownloads.MusicFormatPriority(".gp3")==5&&SongDownloads.MusicFormatPriority(".musicxml")==4,"All supported Guitar Pro generations and MusicXML receive the intended preference");
using(var form=new TabSearchForm()){
var type=typeof(TabSearchForm).GetNestedType("TabLink",BindingFlags.NonPublic);var source=((Array)typeof(TabSearchForm).GetField("Sources",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)).GetValue(0);
Func<string,object> make=ext=>{var item=Activator.CreateInstance(type);type.GetField("Source").SetValue(item,source);type.GetField("Url").SetValue(item,"https://example.com/file"+ext);type.GetField("Title").SetValue(item,ext);type.GetField("ImportVerified").SetValue(item,true);type.GetField("CheckedExtension").SetValue(item,ext);return item;};
var add=typeof(TabSearchForm).GetMethod("AddResult",f);object p=make(".pdf"),g=make(".gp5"),x=make(".mxl");add.Invoke(form,new[]{p});add.Invoke(form,new[]{g});add.Invoke(form,new[]{x});var list=(ListBox)Field(form,"linksBox");
Check(list.Items[0]==g&&list.Items[1]==x&&list.Items[2]==p,"F2 search inserts verified structured scores ahead of earlier PDF results");
Check(g.ToString().Contains("Guitar Pro score"),"Result announces the verified file format for accessible selection");
}
string config=new JavaScriptSerializer().Serialize(LiveGuitarTeacher.SessionConfiguration("marin","Fixture"));Check(config.Contains("SCORE AND COMPANION PREFERENCE")&&config.Contains("lyrics and PDFs remain useful companions")&&config.Contains("\"material\"")&&config.Contains("\"chords\""),"Teacher can request chord companions and prefers scores without claiming professional accuracy");
var panel=new MainChatPanel((q,s)=>"Fixture");panel.Dispose();panel.RefreshModelsAsync().GetAwaiter().GetResult();Check(panel.IsDisposed,"Model refresh after chat disposal leaves the closed window untouched");
Console.WriteLine("Score preference checks passed. Source quality and live search availability remain separate checks.");return 0;
}catch(Exception e){Console.WriteLine("FAIL: "+e.GetBaseException());return 1;}}
}
