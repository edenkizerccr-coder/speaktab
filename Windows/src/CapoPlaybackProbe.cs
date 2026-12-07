using System;using System.IO;using System.Linq;using System.Text;using System.Reflection;using System.Threading;using System.Windows.Forms;using System.Collections.Generic;using AccessibleGuitarTabReader;
// Capo-aware playback: a tab written for a capo must sound at capo pitch
// while reading still reports written strings and frets. Detection covers
// English and Chinese header statements (header only, never lyrics),
// MusicXML <capo>, the manual override, piano/percussion exclusion, tie
// preservation under shift, and saved-reading persistence.
class CapoPlaybackProbe {
static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}
static object Call(object o,string n,params object[] args){return o.GetType().GetMethod(n,F).Invoke(o,args);}
static void Open(ReaderForm reader,string file){reader.OpenPath(file);var watch=System.Diagnostics.Stopwatch.StartNew();while((bool)Get(reader,"loadingFile")){if(watch.ElapsedMilliseconds>10000)throw new Exception("Fixture import did not finish");Application.DoEvents();Thread.Sleep(5);}}
static Type Internal(string name){var type=typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader."+name);if(type==null)throw new Exception("Missing internal type "+name);return type;}
static void SetLanguage(string language){Internal("Loc").GetMethod("SetLanguage",BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public).Invoke(null,new object[]{language});}
static char AccessKey(ToolStripMenuItem item){string t=item.Text??"";int i=t.IndexOf('&');if(i<0||i+1>=t.Length)return '\0';if(t[i+1]=='&')return '\0';return Char.ToUpperInvariant(t[i+1]);}
static void CheckMenuKeys(ToolStripItemCollection items,string level){var seen=new Dictionary<char,string>();foreach(ToolStripItem raw in items){var item=raw as ToolStripMenuItem;if(item==null||!item.Available)continue;char key=AccessKey(item);if(key=='\0')continue;string name=item.Text.Replace("&","");if(seen.ContainsKey(key))throw new Exception("Access key "+key+" used twice at "+level+": "+seen[key]+" and "+name);seen[key]=name;}foreach(ToolStripItem raw in items){var item=raw as ToolStripMenuItem;if(item==null||!item.Available)continue;if(item.DropDownItems.Count>0)CheckMenuKeys(item.DropDownItems,level+" > "+item.Text.Replace("&",""));}}
static ToolStripMenuItem CapoItem(ReaderForm r){foreach(ToolStripMenuItem top in r.MainMenuStrip.Items)foreach(ToolStripItem entry in top.DropDownItems){var item=entry as ToolStripMenuItem;if(item==null)continue;string name=item.Text.Replace("&","");if(name.Contains("Capo for playback")||name.Contains("播放变调夹"))return item;}return null;}
static readonly int[] Standard={64,59,55,50,45,40};
static string Tab(string header){return "Capo check\n"+header+"\ne|---0---|\nB|---1---|\nG|---0---|\nD|-------|\nA|-------|\nE|---3---|\n";}
static int[] Sounds(GuitarPlaybackPlan plan){return plan.Sounds.OrderBy(s=>s.Start).ThenBy(s=>s.StringIndex).Select(s=>s.Midi).ToArray();}
static int Main(){try{
// (a) Chinese header: detected and sounds a whole tone up.
var zh=TabParser.Parse(Tab("变调夹：2品"));
Check(zh.Capo==2,"Chinese header 变调夹：2品 detects capo 2");
Check(zh.Events.Count==1,"Chinese capo tab parses one event");
var planA=GuitarPlayback.Plan(null,zh,Standard,0,1,90,false);
Check(Sounds(planA).SequenceEqual(new[]{66,62,57,45}),"Capo 2 tab sounds written+2 (66,62,57,45), got "+String.Join(",",Sounds(planA)));
Check(planA.Notice.Contains("Capo 2"),"Capo 2 playback notice names the capo");
// Reading narration stays written: event frets unchanged by playback.
Check(zh.Events[0].Frets.SequenceEqual(new[]{0,1,0,-1,-1,3}),"Reading frets stay written after capo playback");
// (b) No header: written pitch.
var plain=TabParser.Parse(Tab(""));
Check(plain.Capo==0,"Tab without capo header detects capo 0");
var planB=GuitarPlayback.Plan(null,plain,Standard,0,1,90,false);
Check(Sounds(planB).SequenceEqual(new[]{64,60,55,43}),"No-capo tab sounds at written pitch");
Check(!planB.Notice.Contains("Capo"),"No-capo playback notice has no capo sentence");
// (c) Override: +3 regardless of detection.
var planC=GuitarPlayback.Plan(null,plain,Standard,0,1,90,false,-1,false,0,3);
Check(Sounds(planC).SequenceEqual(new[]{67,63,58,46}),"Override capo 3 sounds written+3");
var planC0=GuitarPlayback.Plan(null,zh,Standard,0,1,90,false,-1,false,0,0);
Check(Sounds(planC0).SequenceEqual(new[]{64,60,55,43}),"Override capo 0 silences a detected capo");
// (e) English headers.
Check(TabParser.Parse(Tab("Capo fret 2")).Capo==2,"English header Capo fret 2 detects capo 2");
Check(TabParser.Parse(Tab("Capo: 3")).Capo==3,"English header Capo: 3 detects capo 3");
Check(TabParser.Parse(Tab("capo 4")).Capo==4,"English header capo 4 detects capo 4");
Check(TabParser.Parse(Tab("变调夹 5品")).Capo==5,"Chinese header 变调夹 5品 detects capo 5");
Check(TabParser.Parse(Tab("夹2品")).Capo==2,"Chinese header 夹2品 detects capo 2");
// Header limit: a capo mentioned after the staff block is not a header.
string late=Tab("")+"Sing along, capo 2 in the second verse\n";
Check(TabParser.Parse(late).Capo==0,"Capo mentioned after the staff block is not detected");
// (d) MusicXML fixture: <capo>2</capo> bakes sounding pitches.
BeatChart chart;string error;
Check(MusicXmlLoader.TryImport(Path.Combine("fixtures","capo-guitar.musicxml"),out chart,out error),"capo-guitar.musicxml imports: "+error);
Check(chart.Capo==2,"MusicXML capo reads into chart.Capo");
Check(chart.OpenMidiNotes[5]==42&&chart.OpenMidiNotes[0]==66,"MusicXML open-string pitches include capo 2");
var planD=GuitarPlayback.Plan(chart,null,chart.OpenMidiNotes,0,1,90,false);
Check(Sounds(planD).SequenceEqual(new[]{42,66,69,62}),"MusicXML capo plan sounds at capo pitch, got "+String.Join(",",Sounds(planD)));
Check(planD.Notice.Contains("Capo 2"),"MusicXML capo playback notice names the capo");
var planD0=GuitarPlayback.Plan(chart,null,chart.OpenMidiNotes,0,1,90,false,-1,false,0,0);
Check(Sounds(planD0).SequenceEqual(new[]{40,64,67,60}),"MusicXML override 0 sounds at written pitch");
chart.CapoOverride=3;
var planD3=GuitarPlayback.Plan(chart,null,chart.OpenMidiNotes,0,1,90,false,-1,false,0,3);
Check(Sounds(planD3).SequenceEqual(new[]{43,67,70,63}),"MusicXML override 3 sounds at fingering+3");
// Piano and percussion notes never shift; string notes do.
var mixed=new BeatChart{Title="Mixed",PlaybackEndQuarter=1};
var beat=new BeatStep{PlaybackQuarter=0};
beat.PlaybackNotes.Add(new PlaybackNote{Midi=64,StringIndex=0,Duration=1});
beat.PlaybackNotes.Add(new PlaybackNote{Midi=60,StringIndex=-1,Duration=1});
beat.PlaybackNotes.Add(new PlaybackNote{Midi=38,StringIndex=5,Duration=1,IsPercussion=true});
mixed.Beats.Add(beat);
var planM=GuitarPlayback.Plan(mixed,null,Standard,0,1,90,false,-1,false,0,3);
Check(planM.Sounds.Single(s=>s.StringIndex==0).Midi==67,"String note shifts with capo override");
Check(planM.Sounds.Single(s=>s.StringIndex==-1).Midi==60,"Piano note does not shift with capo override");
Check(planM.Sounds.Single(s=>s.IsPercussion).Midi==38,"Percussion note does not shift with capo override");
// Ties survive the shift: one sustained sound, shifted once.
var tied=new BeatChart{Title="Tied",PlaybackEndQuarter=2};
var first=new BeatStep{PlaybackQuarter=0};first.PlaybackNotes.Add(new PlaybackNote{Midi=64,StringIndex=0,Duration=1,TieStart=true});
var second=new BeatStep{PlaybackQuarter=1};second.PlaybackNotes.Add(new PlaybackNote{Midi=64,StringIndex=0,Duration=1,Tie=true});
tied.Beats.Add(first);tied.Beats.Add(second);
var planT=GuitarPlayback.Plan(tied,null,Standard,0,1,60,false,-1,false,0,2);
Check(planT.Sounds.Count==1&&planT.Sounds[0].Midi==66,"Tied string note stays one shifted sound");
// Saved readings persist Capo and CapoOverride; old saves default to 0/-1.
var saved=new SavedReadingData{Chart=chart,SourceText="x"};
string encoded=SavedReadingStore.Encode("report",saved);
var decoded=SavedReadingStore.Decode(encoded);
Check(decoded.Chart.Capo==2&&decoded.Chart.CapoOverride==3,"Saved reading keeps Capo and CapoOverride");
string marker="\n## REOPENABLE READING DATA\n";
string normalized=encoded.Replace("\r\n","\n");
int at=normalized.LastIndexOf(marker,StringComparison.Ordinal);
string xml=Encoding.UTF8.GetString(Convert.FromBase64String(normalized.Substring(at+marker.Length).Trim()));
string oldXml=xml.Replace("<Capo>2</Capo>","").Replace("<CapoOverride>3</CapoOverride>","");
Check(oldXml!=xml,"Saved XML carries Capo elements to strip for the old-save check");
string oldEncoded=normalized.Substring(0,at+marker.Length)+Convert.ToBase64String(Encoding.UTF8.GetBytes(oldXml))+"\n";
var oldDecoded=SavedReadingStore.Decode(oldEncoded);
Check(oldDecoded.Chart.Capo==0&&oldDecoded.Chart.CapoOverride==-1,"Old saved reading without capo elements defaults to 0/-1");
// Menu route, access keys, and practice-state persistence through the form.
string originalLanguage=(string)Internal("AppLocale").GetProperty("Language",BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public).GetValue(null,null);
try{
Application.EnableVisualStyles();
using(var r=ReaderProbeSetup.Create()){
r.Show();Application.DoEvents();
var item=CapoItem(r);
Check(item!=null,"Practice menu contains the capo item");
Check(AccessKey(item)=='K',"Capo menu item uses access key K in English");
CheckMenuKeys(r.MainMenuStrip.Items,"menu bar");
SetLanguage("zh-CN");Application.DoEvents();
item=CapoItem(r);
Check(item!=null&&item.Text.Replace("&","").Contains("播放变调夹"),"Capo menu item is Chinese in zh-CN");
Check(AccessKey(item)=='K',"Capo menu item keeps access key K in zh-CN");
CheckMenuKeys(r.MainMenuStrip.Items,"menu bar");
SetLanguage("en-US");Application.DoEvents();
string fixture=Path.Combine("fixtures","capo-guitar.musicxml");
Open(r,fixture);
Check((int)Call(r,"PlaybackCapo")==2,"Opened MusicXML capo reading plays at capo 2");
Call(r,"ApplyPlaybackCapo",0,true);
Check((int)Call(r,"PlaybackCapo")==0,"Capo override 0 applies to the open reading");
Open(r,fixture);
Check((int)Call(r,"PlaybackCapo")==0,"Capo override 0 survives reopening through practice state");
string tabPath=Path.Combine(Path.GetTempPath(),"capo-check-"+Guid.NewGuid().ToString("N")+".txt");
File.WriteAllText(tabPath,Tab("变调夹：2品"));
Open(r,tabPath);
Check((int)Call(r,"PlaybackCapo")==2,"Opened Chinese capo tab plays at capo 2");
Call(r,"ApplyPlaybackCapo",3,true);
Check((int)Call(r,"PlaybackCapo")==3&&(int)Get(r,"textCapo")==3,"Capo override 3 applies to the text tab");
Open(r,tabPath);
Check((int)Call(r,"PlaybackCapo")==3,"Text tab capo override survives reopening");
File.Delete(tabPath);
}
}finally{try{SetLanguage(originalLanguage=="zh-CN"?"zh-CN":"en-US");}catch{}}
Console.WriteLine("CapoPlaybackProbe: all checks passed");
return 0;}catch(Exception ex){Console.WriteLine("FAIL: "+ex.Message);Console.WriteLine(ex.StackTrace);return 1;}}
}
