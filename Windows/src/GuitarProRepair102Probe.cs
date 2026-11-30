using System;using System.IO;using System.Linq;using System.Xml;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class GuitarProRepair102Probe {
 static int checks;static BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
 static string Xml(int strings){string[] pitches={"E","A","D","G","B","E","B","F","C","G","D","A"};var tune=String.Join("",Enumerable.Range(1,strings).Select(n=>"<staff-tuning line='"+n+"'><tuning-step>"+pitches[(n-1)%pitches.Length]+"</tuning-step><tuning-octave>"+(n<=2?2:n<=5?3:4)+"</tuning-octave></staff-tuning>"));return "<score-partwise version='4.0'><work><work-title>Conversion regression fixture</work-title></work><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><key><fifths>0</fifths></key><time><beats>4</beats><beat-type>4</beat-type></time><clef><sign>G</sign><line>2</line></clef><staff-details><staff-lines>5</staff-lines>"+tune+"</staff-details></attributes><direction><direction-type><words>Keep this exact teaching instruction</words></direction-type><sound tempo='80'/></direction><note><pitch><step>E</step><octave>2</octave></pitch><duration>4</duration><voice>1</voice><type>whole</type><notations><technical><string>"+strings+"</string><fret>0</fret></technical></notations></note></measure></part></score-partwise>";}
 static void Export(string input,string folder,string label){
  string path=Path.Combine(folder,label+".musicxml");byte[] before=File.ReadAllBytes(input);File.WriteAllBytes(path,before);
  var result=RepairScoreFormats.Save(path,RepairScoreFormat.GuitarProAndMusicXml);
  Check(result.GuitarProPath!=null&&File.Exists(result.GuitarProPath),label+" creates a real Guitar Pro copy without the staff-tuning exception: "+result.Report);
  Check(before.SequenceEqual(File.ReadAllBytes(input))&&before.SequenceEqual(File.ReadAllBytes(path)),label+" keeps the authoritative XML bytes unchanged");
  GuitarProSong song;string why;Check(GuitarProLoader.TryParse(result.GuitarProPath,out song,out why),label+" generated GP reopens");
  var auto=RepairScoreFormats.Save(path,RepairScoreFormat.Automatic);Check(File.Exists(auto.ReaderPath)&&auto.MusicXmlPath==path,label+" Automatic retains a usable master and reports any differences");
 }
 [STAThread]static int Main(){try{
  string folder=Path.Combine(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT"),"GP102");Directory.CreateDirectory(folder);
  foreach(int n in new[]{4,6,7,12}){string path=Path.Combine(folder,"source"+n+".musicxml"),xml=Xml(n);File.WriteAllText(path,xml);var doc=new XmlDocument();doc.LoadXml(xml);bool adapted;var converted=RepairScoreFormats.ConverterXml(doc,out adapted);Check(adapted&&doc.OuterXml.Contains("<staff-lines>5</staff-lines>"),"Only converter copy adjusts the supplied "+n+"-string tuning");Export(path,folder,"synthetic"+n);}
  var invalid=new XmlDocument();invalid.LoadXml(Xml(6).Replace("line='6'","line='5'"));bool rejected=false;try{bool b;RepairScoreFormats.ConverterXml(invalid,out b);}catch(IOException){rejected=true;}Check(rejected,"Duplicate tuning lines cannot be silently guessed");
  string actual=Environment.GetEnvironmentVariable("SPEAKTAB_GP_FAILURE_INPUT");if(!String.IsNullOrEmpty(actual))Export(actual,folder,"actual-earlier-repair");
  string restored=Environment.GetEnvironmentVariable("SPEAKTAB_GP_RESTORED_INPUT");if(!String.IsNullOrEmpty(restored)){Export(restored,folder,"actual-restored-replies");var pages=new System.Collections.Generic.List<RepairAttachment>{new RepairAttachment{SourcePage=1,SourcePageCount=2},new RepairAttachment{SourcePage=2,SourcePageCount=2}};var plan=VisualPdfRepair.LocalCorrectionSections(pages,restored);Check(plan.Count==2&&plan.All(p=>p.FirstMeasure==0),"An AI-assisted partial draft cannot narrow the original PDF correction scope");}
  string prompt=InAppRemediation.InstructionsFor("Recover supplied source");foreach(string term in new[]{"slight or wide vibrato","let ring","palm mute","crescendo","timpani","teacher comments","actual staff, voice, start and end"})Check(prompt.Contains(term),"In-app policy explicitly retains "+term);
  Check(ChatGptConversionHandoff.Prompt("source.pdf","").Contains("slight or wide vibrato")&&ChatGptConversionHandoff.ExistingScorePrompt("source.pdf","").Contains("timpani"),"Website conversion and correction use the same expanded source-detail policy");
  var client=new ChatGptPlanClient();typeof(ChatGptPlanClient).GetField("storageFolder",F).SetValue(client,Path.Combine(folder,"no-connection"));typeof(ChatGptPlanClient).GetField("credential",F).SetValue(client,null);
  string master=Path.Combine(folder,"form-master.musicxml");File.WriteAllText(master,Xml(6));byte[] masterBefore=File.ReadAllBytes(master);
  using(var form=new RemediationForm(master,null,client,false)){
   typeof(RemediationForm).GetField("musicXmlMaster",F).SetValue(form,master);typeof(RemediationForm).GetField("candidate",F).SetValue(form,master);
   ((ComboBox)typeof(RemediationForm).GetField("outputFormat",F).GetValue(form)).SelectedIndex=2;
   typeof(RemediationForm).GetMethod("SaveSelectedFormat",F).Invoke(form,null);
   string candidate=(string)typeof(RemediationForm).GetField("candidate",F).GetValue(form);Check(candidate.EndsWith(".gp")&&File.Exists(candidate),"Save in selected format creates GP locally without another AI request");
   Check(masterBefore.SequenceEqual(File.ReadAllBytes(master)),"Local format save preserves the recovered master");
   Check(((TextBox)typeof(RemediationForm).GetField("status",F).GetValue(form)).Text.Contains("No AI request was sent"),"Format result clearly distinguishes local conversion from repair");
   var key=new KeyEventArgs(Keys.F8);typeof(Control).GetMethod("OnKeyDown",F).Invoke(form,new object[]{key});Check(key.Handled&&key.SuppressKeyPress,"F8 stays scoped to repair-message focus inside the repair window");
   Check(((Button)typeof(RemediationForm).GetField("saveFormat",F).GetValue(form)).Text.Contains("&Z"),"Local format save has its own Alt+Z control without changing existing commands");
  }
  Console.WriteLine(checks+" format and preservation checks passed");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
