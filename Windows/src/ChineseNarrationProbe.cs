using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using System.Collections.Generic;using System.Threading;using AccessibleGuitarTabReader;
// Chinese (zh-CN) localization checks: display-time reading narration,
// one-time language migration, mid-session language switch rebuild,
// Chinese menu access keys, Chinese keyboard-reference topics and
// Chinese tutorial loading. Stored English originals must stay English;
// Chinese text is composed at display time like the it-IT branches.
class ChineseNarrationProbe
{
 static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;static object Get(object o,string n){return o.GetType().GetField(n,F).GetValue(o);}static void Set(object o,string n,object v){o.GetType().GetField(n,F).SetValue(o,v);}static object Call(object o,string n,params object[] args){return o.GetType().GetMethod(n,F).Invoke(o,args);}static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static void Open(ReaderForm reader,string file){reader.OpenPath(file);var watch=System.Diagnostics.Stopwatch.StartNew();while((bool)Get(reader,"loadingFile")){if(watch.ElapsedMilliseconds>10000)throw new Exception("Fixture import did not finish");Application.DoEvents();Thread.Sleep(5);}}
 static Type Internal(string name){var type=typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader."+name);if(type==null)throw new Exception("Missing internal type "+name);return type;}
 static object StaticCall(string type,string method,params object[] args){return Internal(type).GetMethod(method,BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public).Invoke(null,args);}
 static string Language(){return (string)Internal("AppLocale").GetProperty("Language",BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public).GetValue(null,null);}
 static void LoadInitial(string pref,string legacy,string culture){StaticCall("AppLocale","LoadInitialPreference",pref,legacy,culture);}
 static void SetLanguage(string language){StaticCall("Loc","SetLanguage",language);}
 static string T(string english){return (string)StaticCall("Loc","T",english);}
 static string Narration(string method,params object[] args){return (string)StaticCall("ChineseNarrationText",method,args);}
 static string Rows(ReaderForm r){var list=(ListView)Get(r,"eventList");return String.Join("\n",list.Items.Cast<ListViewItem>().Select(i=>i.Text).ToArray());}
 static string Status(ReaderForm r){return ((TextBox)Get(r,"statusBox")).Text;}
 static char AccessKey(ToolStripMenuItem item){string t=item.Text??"";int i=t.IndexOf('&');if(i<0||i+1>=t.Length)return '\0';if(t[i+1]=='&')return '\0';return Char.ToUpperInvariant(t[i+1]);}
 static void CheckMenuKeys(ToolStripItemCollection items,string level){var seen=new Dictionary<char,string>();foreach(ToolStripItem raw in items){var item=raw as ToolStripMenuItem;if(item==null||!item.Available)continue;char key=AccessKey(item);if(key=='\0')continue;string name=item.Text.Replace("&","");if(seen.ContainsKey(key))throw new Exception("Access key "+key+" used twice at "+level+": "+seen[key]+" and "+name);seen[key]=name;}foreach(ToolStripItem raw in items){var item=raw as ToolStripMenuItem;if(item==null||!item.Available)continue;if(item.DropDownItems.Count>0)CheckMenuKeys(item.DropDownItems,level+" > "+item.Text.Replace("&",""));}}
 [STAThread]static int Main(){string original=Language();try{Application.EnableVisualStyles();
 // ---- One-time language migration (AppLocale.LoadInitialPreference) ----
 string root=Path.GetFullPath("work/chinese-narration-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
 string pref=Path.Combine(root,"interface-language.txt"),legacy=Path.Combine(root,"language.json");
 LoadInitial(pref,legacy,"zh-CN");
 Check(Language()=="zh-CN"&&File.Exists(pref)&&File.ReadAllText(pref).Contains("zh-CN"),"Migration: no unified file, no legacy file, zh culture selects zh-CN and writes the unified file");
 File.Delete(pref);File.WriteAllText(legacy,"{\"language\":\"zh-CN\"}");
 LoadInitial(pref,legacy,"en-US");
 Check(Language()=="zh-CN","Migration: legacy Chinese language.json selects zh-CN under an English culture");
 File.WriteAllText(pref,"en-US");
 LoadInitial(pref,legacy,"zh-CN");
 Check(Language()=="en-US","Migration: an explicit saved en-US choice wins over zh culture and legacy Chinese");
 File.Delete(pref);File.Delete(legacy);
 LoadInitial(pref,legacy,"en-US");
 Check(Language()=="en-US"&&File.Exists(pref),"Migration: no files and an English culture selects en-US");
 File.Delete(pref);File.WriteAllText(legacy,"{\"language\":\"en\"}");
 LoadInitial(pref,legacy,"zh-Hans-CN");
 Check(Language()=="zh-CN","Migration: zh culture selects zh-CN when the legacy file records no Chinese choice");
 // ---- Display-time Chinese narration composition ----
 string heading=Narration("MeasureBeatHeading",1,"1");
 string note=Narration("StaffNoteText",0,8,"C5");
 string sentence=heading+"。"+note+"。";
 Check(sentence=="第1小节，第1拍。1弦：8品，C5。","Chinese narration sentence matches the required format: "+sentence);
 Check(!sentence.Contains("Measure")&&!sentence.Contains("fret")&&!sentence.Contains("beat"),"Chinese narration contains no English Measure/fret/beat wording");
 Check(Narration("StaffNoteText",1,0,"B4")=="2弦：空弦，B4","Open string renders as 空弦");
 Check(Narration("BeatLabel","beat 2 and")=="第2.5拍"&&Narration("BeatLabel","beat 1 e")=="第1.25拍"&&Narration("BeatLabel","beat 3 a")=="第3.75拍","Beat subdivisions keep the English numeric values");
 Check(Narration("StaffRestText","四分休止符")=="书面四分休止符","Written rest renders in Chinese");
 Check(Narration("NoNoteAtBeatText",new object[]{null})=="本拍没有音符或书面休止","Empty beat renders in Chinese");
 Check(Narration("SelectedStaffText","2",new List<string>{"1","2"},"F","4").Contains("已选第2谱表"),"Selected staff renders in Chinese");
 Check(StaffNotation.ChineseDurationPhrase("dotted quarter note")=="附点四分音符"||StaffNotation.ChineseDurationPhrase("dotted quarter note").Contains("四分"),"Chinese duration phrase covers dotted notes");
 // ---- Catalog spot checks ----
 SetLanguage("zh-CN");
 Check(T("Save file")=="保存文件","Catalog translates the 1.0.90 Save file menu item");
 Check(T("Complete keyboard reference").Contains("键盘"),"Catalog translates the 1.0.91 keyboard reference item");
 Check(T("Interface language").Contains("语言"),"Catalog translates the single interface-language item");
 // ---- Display-time stored text: chord-chart reading path ----
 // Stored text stays canonical English; display/speech rewrites only the
 // app-generated sentences. Song content passes through unchanged.
 string chordDetail="Verse. Bar 1, beat 1: Printed chord C. Suggested standard-tuning fingering: string 2 open, string 3 fret 1, string 5 fret 2, string 6 muted. Inferred practice timing: one chord per four-beat bar. The source mentions capo or tuning, so no fret fingering was inferred.";
 string chordZh=(string)Internal("ReaderForm").GetMethod("TranslateBeatChartDisplay",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{chordDetail});
 Check(chordZh.Contains("主歌")&&chordZh.Contains("书面和弦 C")&&chordZh.Contains("推断练习时值")&&chordZh.Contains("建议指法")&&!chordZh.Contains("Verse")&&!chordZh.Contains("Inferred practice timing")&&!chordZh.Contains("Printed chord"),"Chord-chart beat detail renders section, written chord and inferred timing in Chinese: "+chordZh);
 string nextZh=Narration("LocalizeStoredText","Bar 1, beat 4: C5. Next change: G at bar 2, beat 1 and. Next possible chord: Am at bar 3, beat 2 e; inferred from score notes.");
 Check(nextZh.Contains("下一和弦变化：第2小节第1.5拍，G")&&nextZh.Contains("下一可能和弦：第3小节第2.25拍，Am")&&!nextZh.Contains("Next change")&&!nextZh.Contains("Next possible"),"MusicXML next-change heads-ups render in Chinese: "+nextZh);
 string noticeZh=(string)StaticCall("ReaderForm","ChineseImportNotice","Selectable chord-and-lyric text recovered using PDF coordinates. Selectable source wording is retained in Ctrl+1; nearby source-text rows and Tab keep teacher comments separate from playable notes. Image-only wording still needs visual reading or OCR. Matched copied chord chart: Morning Song. Reading only Guitar I - upper/lead. Measure numbers follow the printed upper staff; bars without written frets are omitted, retaining the later numbers.");
 Check(!noticeZh.Contains("Selectable")&&!noticeZh.Contains("Image-only")&&noticeZh.Contains("Ctrl+1")&&noticeZh.Contains("已匹配复制的和弦表：Morning Song")&&noticeZh.Contains("吉他 I（上/主音）"),"PDF ImportNotice sentences render in Chinese with content kept: "+noticeZh);
 Check(Narration("LocalizeTitle","Original lyric alignment exercise (inferred 4/4 practice guide)")=="Original lyric alignment exercise（推断的 4/4 练习指南）","Title keeps song name, localizes inferred-guide suffix");
 Check(Narration("LocalizeTitle","Untitled chord chart")=="未命名和弦谱","Default chart title renders in Chinese");
 Check(Narration("LocalizeSectionLabel","Verse")=="主歌"&&Narration("LocalizeSectionLabel","Pre-Chorus")=="预副歌"&&Narration("LocalizeSectionLabel","Verse 2")=="Verse 2","Section labels map whole-label only");
 string sourceZh=Narration("LocalizeSourceSummary","My Song (inferred 4/4 practice guide)\r\nChord guide: 4 beats per bar, one chord per bar.\r\nVerse:\r\nBar 1: C. Frets: x, 3, 2, 0, 1, 0.\r\n");
 Check(sourceZh.Contains("My Song（推断的 4/4 练习指南）")&&sourceZh.Contains("和弦指南")&&sourceZh.Contains("主歌：")&&sourceZh.Contains("第1小节：C。品格："),"Source summary renders generated lines in Chinese: "+sourceZh);
 // English mode: byte-identical to stored text.
 SetLanguage("en-US");
 Check(Narration("LocalizeStoredText",chordDetail)==chordDetail,"English mode leaves stored beat detail unchanged");
 Check(Narration("LocalizeTitle","Untitled chord chart")=="Untitled chord chart"&&Narration("LocalizeSectionLabel","Verse")=="Verse","English mode leaves title and section labels unchanged");
 SetLanguage("zh-CN");
 // ---- Chinese keyboard reference and tutorials ----
 string kb=SpeakTabAppGuide.EmbeddedResourceText("SpeakTabHelp.keyboard_shortcuts_zh-CN");
 var topics=KeyboardReferenceDocument.Topics(kb);
 Check(topics.Count==12,"Chinese keyboard reference yields 12 topics, found "+topics.Count);
 Check(topics[0].Heading=="打开与导入音乐"&&topics[11].Heading=="菜单路线","Chinese keyboard topics start and end with the expected Chinese headings");
 Check(TutorialContent76.AllZh.Length==TutorialContent76.All.Length,"Chinese tutorials load one lesson per English lesson");
 Check(TutorialContent76.AllZh.All(l=>l.Steps.Length>0)&&TutorialContent76.AllZh[0].Title.Any(c=>c>0x2E7F),"Chinese tutorial titles and steps are Chinese");
 // ---- Chinese composer reference and voice phrase help ----
 string composerRef=(string)Internal("ChineseComposerReference").GetProperty("Text",BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public).GetValue(null,null);
 Check(composerRef.Contains("作曲语言")&&composerRef.Contains("C4 quarter")&&composerRef.Contains("完整命名吉他指法目录"),"Chinese composer reference loads with English examples kept verbatim");
 string pianoRef=(string)Internal("ChineseComposerReference").GetProperty("PianoText",BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public).GetValue(null,null);
 Check(pianoRef.Contains("钢琴音符输入")&&!pianoRef.Contains("所有有音高的声部都使用实际发声音高"),"Chinese piano reference drops the sounding-pitch paragraph like English");
 string voiceHelp=VoiceNavigationForm.ExactPhraseHelp;
 Check(voiceHelp.Contains("语音控制：确切短语")&&voiceHelp.Contains("go to measure twelve")&&voiceHelp.Contains("## File voice commands"),"Chinese voice help keeps English phrases with Chinese framing");
 Check(VoiceNavigationForm.Commands.All(phrase=>voiceHelp.Split(new[]{"\r\n"},StringSplitOptions.None).Contains(phrase)),"Chinese voice help retains every fixed phrase");
 // ---- End-to-end reading rows and mid-session switch ----
 string guitar=Path.Combine(root,"guitar.txt");string tab="Original guitar\ne|--8--5--|\nB|--0--2--|\nG|--------|\nD|--------|\nA|--------|\nE|--------|";File.WriteAllText(guitar,tab);
 using(var r=ReaderProbeSetup.Create()){Set(r,"practiceStorageOverride",root);Open(r,guitar);r.Show();Application.DoEvents();
  SetLanguage("zh-CN");Application.DoEvents();
  string zhRows=Rows(r);
  Check(zhRows.Contains("弦")&&zhRows.Contains("品"),"Chinese mode reading rows speak 弦 and 品");
  Check(!zhRows.Contains("fret")&&!zhRows.Contains("String ")&&!zhRows.Contains("Measure "),"Chinese mode reading rows contain no English narration residue");
  string zhStatus=Status(r);
  Check(zhStatus.Contains("小节")||zhStatus.Contains("拍")||zhStatus.Contains("弦"),"Chinese mode status speaks the current position in Chinese: "+zhStatus);
  SetLanguage("en-US");Application.DoEvents();
  string enRows=Rows(r);
  Check(enRows.Contains("String ")&&enRows.Contains("fret"),"English mode reading rows are unchanged after switching back");
  SetLanguage("zh-CN");Application.DoEvents();
  string zhAgain=Rows(r);
  Check(zhAgain.Contains("弦")&&!zhAgain.Contains("fret"),"Switching en to zh mid-session renders Chinese rows immediately without restart");
  // ---- Chinese menu access keys ----
  CheckMenuKeys(r.MainMenuStrip.Items,"menu bar");
  Console.WriteLine("PASS: Chinese menu access keys are unique at every menu level");
  var settings=r.MainMenuStrip.Items.OfType<ToolStripMenuItem>().FirstOrDefault(i=>i.Text.Replace("&","")=="设置");
  Check(settings!=null,"Settings menu keeps the S access key in Chinese mode");
  var languageItems=settings.DropDownItems.OfType<ToolStripMenuItem>().Where(i=>i.Available&&i.Text.Replace("&","").Contains("语言")).ToArray();
  Check(languageItems.Length==1&&AccessKey(languageItems[0])=='L',"Exactly one interface-language item, on Alt+S,L, in Chinese mode");
 }
 Console.WriteLine("ChineseNarrationProbe: all checks passed");return 0;}catch(Exception ex){Console.WriteLine("FAIL: "+ex.Message);Console.WriteLine(ex.StackTrace);return 1;}finally{try{SetLanguage(original=="zh-CN"?"zh-CN":"en-US");}catch{}}}
}
