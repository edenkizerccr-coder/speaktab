using System;using System.IO;using System.Linq;using System.Text;using System.Reflection;using System.Threading;using System.Threading.Tasks;using System.Collections.Generic;using System.Windows.Forms;using AccessibleGuitarTabReader;
class PdfFidelity99Probe {
 static int checks;static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static void Check(bool pass,string text){if(!pass)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
 static object Call(object o,string name,params object[] a){return o.GetType().GetMethod(name,F).Invoke(o,a);}
 static IEnumerable<Control> Controls(Control c){foreach(Control n in c.Controls){yield return n;foreach(var child in Controls(n))yield return child;}}
 static ChatGptPlanClient EmptyClient(string folder){var c=new ChatGptPlanClient();typeof(ChatGptPlanClient).GetField("storageFolder",F).SetValue(c,folder);typeof(ChatGptPlanClient).GetField("credential",F).SetValue(c,null);return c;}
 static string Xml(string name,int strings=6,string word="Keep this exact source instruction",int measure=1){
  var tuning=new StringBuilder();for(int i=0;i<strings;i++){int midi=64-(strings-1-i)*2;string[] steps={"C","C","D","D","E","F","F","G","G","A","A","B"};int sem=midi%12;bool sharp=new[]{1,3,6,8,10}.Contains(sem);tuning.Append("<staff-tuning line='"+(i+1)+"'><tuning-step>"+steps[sem]+"</tuning-step>"+(sharp?"<tuning-alter>1</tuning-alter>":"")+"<tuning-octave>"+(midi/12-1)+"</tuning-octave></staff-tuning>");}
  string details=strings>0?"<staff-details><staff-lines>"+strings+"</staff-lines>"+tuning+"</staff-details>":"";
  int sounding=strings>0?64-(strings-1)*2+2:60;string[] pitch={"C","C","D","D","E","F","F","G","G","A","A","B"};int tone=sounding%12;
  return "<score-partwise version='4.0'><work><work-title>Synthetic fidelity fixture</work-title></work><part-list><score-part id='P1'><part-name>"+name+"</part-name></score-part></part-list><part id='P1'><measure number='"+measure+"'><attributes><divisions>4</divisions><key><fifths>0</fifths></key><time><beats>4</beats><beat-type>4</beat-type></time><clef><sign>"+(strings>0?"TAB":"G")+"</sign><line>2</line></clef>"+details+"</attributes><direction><direction-type><words>"+word+"</words></direction-type><sound tempo='60'/></direction><note><pitch><step>"+pitch[tone]+"</step>"+(new[]{1,3,6,8,10}.Contains(tone)?"<alter>1</alter>":"")+"<octave>"+(sounding/12-1)+"</octave></pitch><duration>16</duration><voice>1</voice><type>whole</type>"+(strings>0?"<notations><technical><string>"+strings+"</string><fret>2</fret></technical></notations>":"")+"</note></measure></part></score-partwise>";
 }
 static string Json(string xml,string format="musicxml",string notation="mixed"){return InAppRemediation.Json().Serialize(new{summary="Synthetic test",coverage="All requested source music and instructions",coverage_status="complete",missing_ranges="",page_kind="music",source_notation=notation,warnings="Synthetic fixture; not a performance claim",reading_text="Source wording remains in the score",format=format,content=xml});}
 static void Policy(string folder){
  var scope=new RepairAttachment{SourcePage=1,SourcePageCount=1};
  string tab="Fixture\n1|0--|\n2|---|\n3|---|\n4|---|\n5|---|\n6|---|";
  var text=InAppRemediation.Parse(Json(tab,"txt","tablature"));PdfRepairValidation.CheckResult(text,scope);Check(text.Importable&&!text.CanApply&&text.CoverageStatus=="partial","Legacy six-string text remains reviewable but cannot claim complete notation recovery");
  var chart=InAppRemediation.Parse(Json("[Verse]\n[G]Keep every lyric [D]word","txt","chords"));PdfRepairValidation.CheckResult(chart,scope);Check(chart.CanApply,"A genuine chord/lyric chart can remain text without fabricated note rhythm");
  foreach(int count in new[]{4,5,6,7,8,12}){var r=InAppRemediation.Parse(Json(Xml(count+"-string guitar",count)));InAppRemediation.RequireTablature(r);PdfRepairValidation.CheckResult(r,scope);Check(r.CanApply,"MusicXML repair accepts actual "+count+"-string source");}
  var bad=InAppRemediation.Parse(Json(Xml("Guitar").Replace("<duration>16</duration>","<duration>15</duration>")));PdfRepairValidation.CheckResult(bad,scope);Check(!bad.CanApply,"A claimed-complete bar with lost duration is rejected");
  var missing=InAppRemediation.Parse(Json(Xml("Guitar").Replace("<duration>16</duration>","")));PdfRepairValidation.CheckResult(missing,scope);Check(!missing.CanApply,"Missing duration cannot be silently defaulted to a quarter note");
   int calls=0;var result=VisualPdfRepair.RunAsync(new[]{scope},"Recover all data",(page,request,token)=>{calls++;Check(request.Contains("Return MusicXML for every actual notated part in the source PDF")&&!request.Contains("prefer compact six-line ASCII"),"Every repair request asks for full structured source recovery");return Task.FromResult(calls==1?Json(tab,"txt","tablature"):Json(Xml("Guitar")));},null,Path.Combine(folder,"retry"),CancellationToken.None).GetAwaiter().GetResult();
  Check(calls==2&&result.CanApply&&result.Format=="musicxml","A lossy text response is automatically corrected to MusicXML in the same repair");
  Check(result.Content.Contains("Keep this exact source instruction"),"Written source instructions survive page repair and assembly");
  string website=ChatGptConversionHandoff.Prompt("source.pdf","");Check(website.Contains(PdfRepairFidelity.Instructions)&&!website.Contains("Otherwise provide clean monospaced"),"Website and local Work prompts use the same preservation contract");
  string partPolicy=PdfRepairFidelity.Instructions;
  Check(partPolicy.Contains("Inventory every actual part")&&partPolicy.Contains("mixed pitched and percussion")&&partPolicy.Contains("source meter and tempo changes")&&partPolicy.Contains("repeats/endings"),"Repair instructions inspect every actual part and common source facts");
  Check(partPolicy.Contains("percussion played unpitched sound labels")&&partPolicy.Contains("explicit R/L sticking")&&partPolicy.Contains("fretted actual strings")&&partPolicy.Contains("keyboard separate staves")&&partPolicy.Contains("vocals lyric syllable"),"Repair instructions apply conditional percussion, fretted, keyboard and vocal checks");
  Check(partPolicy.Contains("neutral unknown labels")&&partPolicy.Contains("Never turn every hit into snare")&&partPolicy.Contains("missing_ranges")&&partPolicy.Contains("provisional coverage"),"Repair instructions avoid invented instrument facts and report exact uncertainty");
  Check(InAppRemediation.InstructionsFor("Recover the attached score").Contains(partPolicy)&&website.Contains(partPolicy),"In-app and prepared website repair both carry the part-aware source policy");
   string sourcePolicy=PdfRepairFidelity.SourceNotationInstructions;
   Check(sourcePolicy.Contains("Nashville-number chord chart")&&sourcePolicy.Contains("slash-bass degree")&&sourcePolicy.Contains("lyrics only")&&sourcePolicy.Contains("Do not invent bar boundaries"),"Shared source policy distinguishes chart, lyric, staff, tab and mixed source facts");
   Check(InAppRemediation.InstructionsFor("Recover the attached score").Contains(sourcePolicy)&&website.Contains(sourcePolicy)&&RepairDiscussion.Instructions.Contains(sourcePolicy),"Conversion and repair conversation carry the same source recognition instructions");
   Check(ChatGptPlanClient.CapabilityInstructions.Contains("Nashville number chords")&&ChatGptPlanClient.CapabilityInstructions.Contains("inferred four-beat practice count"),"In-app ChatGPT describes number charts and uncertain chord-sheet timing");
 }
 static void Formats(string folder){
  foreach(var item in new[]{new{N="Piano",S=0},new{N="Ukulele",S=4},new{N="Guitar seven",S=7},new{N="Guitar twelve",S=12}}){
   string path=Path.Combine(folder,item.N+".musicxml");File.WriteAllText(path,Xml(item.N,item.S));
   var xml=RepairScoreFormats.Save(path,RepairScoreFormat.MusicXml);Check(xml.ReaderPath==path&&xml.GuitarProPath==null,"MusicXML override keeps full "+item.N+" score");
   var auto=RepairScoreFormats.Save(path,RepairScoreFormat.Automatic);Check(File.Exists(auto.ReaderPath)&&auto.MusicXmlPath==path,"Automatic preserves the "+item.N+" master without user format expertise");
   if(item.S==0||item.N=="Ukulele")Check(auto.ReaderPath==path,"Automatic selects MusicXML for "+item.N);
   var gp=RepairScoreFormats.Save(path,RepairScoreFormat.GuitarProAndMusicXml);Check(gp.GuitarProPath!=null&&File.Exists(gp.GuitarProPath)&&File.Exists(path),"Explicit Guitar Pro choice creates a real GP and keeps "+item.N+" XML");
   GuitarProSong song;string why;Check(GuitarProLoader.TryParse(gp.GuitarProPath,out song,out why),"Saved GP reopens for "+item.N+": "+why);Check(song.Tracks[0].StringCount==item.S,"GP retains actual string count for "+item.N);
   Check(song.Tracks[0].Measures.SelectMany(m=>m.Beats).Any(b=>b.Text.Contains("Keep this exact source instruction")),"GP retains source instruction for "+item.N);
  }
 }
 static void SourceReferences(string folder){
  string xml=Xml("Guitar").Replace("<part-list>","<identification><miscellaneous><miscellaneous-field name='SpeakTab companion page 1'>Retain this companion instruction in GP notices</miscellaneous-field></miscellaneous></identification><part-list>");
  string path=Path.Combine(folder,"source-reference.musicxml");File.WriteAllText(path,xml);
  var result=RepairScoreFormats.Save(path,RepairScoreFormat.GuitarProAndMusicXml);
  var reopened=AlphaTab.Importer.ScoreLoader.LoadScoreFromBytes(new AlphaTab.Core.EcmaScript.Uint8Array(File.ReadAllBytes(result.GuitarProPath)),new AlphaTab.Settings());
  Check((reopened.Notices??"").Contains("Retain this companion instruction in GP notices"),"Guitar Pro retains recovered companion-page wording in its notices");
 }
 static void Navigation(string folder){
  using(var main=ReaderProbeSetup.Create())using(var repair=new RemediationForm("",null,EmptyClient(Path.Combine(folder,"connection"))))using(var composer=new ScoreComposerForm(EmptyClient(Path.Combine(folder,"composer-connection")))){
   main.Show();repair.Show(main);Application.DoEvents();Check(main.Enabled&&!repair.Modal,"Repair can stay open while the main reader remains usable");Check(repair.MainMenuStrip!=null,"Repair has native Alt menus");
   Check(Controls(repair).OfType<ComboBox>().Any(c=>c.AccessibleName=="Repaired score format, Alt+T"&&c.Items.Count==4&&c.SelectedIndex==0),"Repair has accessible automatic-first output choice");
   ScoreWindowNavigation.Return(repair);Application.DoEvents();Check(repair.Visible&&!repair.IsDisposed,"Returning to score keeps repair window open");
   composer.Show(main);Application.DoEvents();var doc=(ComposerDocument)typeof(ScoreComposerForm).GetField("score",F).GetValue(composer);doc.Events.Add(new ComposerEvent{Id="N1",PartId=doc.Parts[0].Id,Measure=1,Beat=1,Duration="quarter",Words="Keep my written instruction",Pitches=new List<ComposerPitch>{new ComposerPitch{Name="C4"}}});Call(composer,"RefreshScore");
   var box=Controls(composer).OfType<TextBox>().Single(b=>(b.AccessibleName??"").StartsWith("Notes already added"));Check(box.ReadOnly&&box.Multiline&&box.Text.Contains("C4")&&box.Text.Contains("Keep my written instruction"),"Composer normal-text view contains applied notes and source words");Call(composer,"ReadAddedText");Check(box.Focused,"Composer direct text-reading action focuses the ordinary text area");
   doc.Events.Clear();Call(composer,"RefreshScore");Check(box.Text.Contains("No notes or rests")&&!box.Text.Contains("Keep my written instruction"),"Text view refreshes after music is removed");
   ScoreWindowNavigation.Return(composer);Application.DoEvents();Check(composer.Visible&&main.Enabled,"Returning to score keeps Composer open");
   repair.Close();composer.Close();main.Close();
  }
 }
 [STAThread]static int Main(){try{string folder=Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??Path.Combine(Path.GetTempPath(),"Pdf99-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);Policy(folder);Formats(folder);SourceReferences(folder);Navigation(folder);Console.WriteLine("COMPLETED "+checks+" fidelity, format and navigation assertions");return 0;}catch(Exception e){Console.WriteLine(e);return 1;}}
}
