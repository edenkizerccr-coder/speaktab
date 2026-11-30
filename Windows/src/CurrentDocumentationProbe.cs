using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Text.RegularExpressions;using System.Windows.Forms;using AccessibleGuitarTabReader;
class CurrentDocumentationProbe {
 static readonly List<string> rows=new List<string>();
 static void Walk(ToolStripItemCollection items,string parent,string keys){foreach(var i in items.OfType<ToolStripMenuItem>()){string path=parent.Length==0?i.Text.Replace("&",""):parent+" > "+i.Text.Replace("&","");int at=i.Text.IndexOf('&');string access=keys+(keys.Length==0?"Alt+":", then ")+(at<0?"?":i.Text.Substring(at+1,1).ToUpperInvariant());if(i.DropDownItems.OfType<ToolStripMenuItem>().Any())Walk(i.DropDownItems,path,access);else rows.Add("Menu route: "+path+(path.EndsWith(".",StringComparison.Ordinal)?"":".")+" Menu access: "+access+".");}}
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 [STAThread]static int Main(){try{
  using(var reader=ReaderProbeSetup.Create())Walk(reader.MainMenuStrip.Items,"","");
  string manual=File.ReadAllText("docs/SpeakTab User Manual.txt"),keyboard=File.ReadAllText("Keyboard Shortcuts.txt"),guide=File.ReadAllText("SpeakTab User Guide.txt"),walk=File.ReadAllText("Feature Walkthrough.txt"),startup=File.ReadAllText("docs/SpeakTab Startup Tutorial.txt");
  string appendix=manual.Substring(manual.IndexOf("## Appendix A. Windows menus",StringComparison.Ordinal));
  appendix=appendix.Substring(0,appendix.IndexOf("## Appendix B. Windows keyboard shortcuts",StringComparison.Ordinal));
  var missingRoutes=rows.Where(row=>{
   string access=Regex.Match(row,@"Menu access: (.*)\.$").Groups[1].Value;
   return !appendix.Contains("- "+access+":");
  }).ToArray();
  Check(rows.Count>0&&missingRoutes.Length==0,"Full current manual covers all "+rows.Count+" leaf menu access routes. Missing: "+String.Join(" | ",missingRoutes.Take(5).ToArray()));
  foreach(var row in rows)Check(keyboard.Contains(row),"Keyboard guide agrees with actual menu: "+row);
  foreach(var text in new[]{manual,keyboard,guide,walk,startup,File.ReadAllText("docs/SpeakTab Quick Start.txt")}){
   Check(text.Contains(SpeakTabVersion.Display(typeof(ReaderForm).Assembly.GetName().Version))&&text.Contains("F5")&&text.Contains("Enter")&&text.Contains("F6")&&text.Contains("F12"),"Active guide identifies the actual application version and current question, answer and silence controls");
   Check(!Regex.IsMatch(text,@"F5\s+(?:sends|asks)\s+(?:a\s+)?(?:ChatGPT\s+)?question|press F5 to (?:ask|send)\s+(?:a\s+)?question|Ctrl\+S saves the change",RegexOptions.IgnoreCase),"Active guide has no obsolete main-chat send or saved-loop instructions; repair-window F5 remains valid");
  }
  string flatWalk=Regex.Replace(walk,@"\s+"," ").Trim();
  for(int i=0;i<TutorialContent76.All.Length;i++){
   var lesson=TutorialContent76.All[i];
   Check(walk.Contains(lesson.Title)&&flatWalk.Contains(Regex.Replace(lesson.Introduction,@"\s+"," ").Trim())&&
    lesson.Steps.All(step=>flatWalk.Contains(Regex.Replace(step,@"\s+"," ").Trim())),
    "Published tutorial wording matches actual lesson "+i+": "+lesson.Title);
  }
  for(int i=0;i<WelcomeForm.Topics.Length;i++)Check(startup.Replace("\r","").Contains(WelcomeForm.Pages[i].Replace("\r","")),"Startup guide matches actual welcome topic "+i);
  foreach(var phrase in new[]{"open file","next beat","next measure","stop listening"})Check(manual.IndexOf(phrase,StringComparison.OrdinalIgnoreCase)>=0,"Core voice phrase retained: "+phrase);
  Check(manual.Contains("A tie sustains the same pitch"),"Tie instructions remain in the composition reference");
  Check(guide.Contains("contracted")&&guide.Contains("MusicXML")&&guide.Contains("Prepare repair on ChatGPT website"),"Current guide retains braille, structured music and score-repair coverage");
  Console.WriteLine("Current manual, startup, tutorials and controls agree without network or microphone use.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}


