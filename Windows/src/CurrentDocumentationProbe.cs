using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Text.RegularExpressions;using System.Windows.Forms;using AccessibleGuitarTabReader;
class CurrentDocumentationProbe {
 static readonly List<string> rows=new List<string>();
 static readonly HashSet<string> aliases=new HashSet<string>();
 static string Normalize(string value){return Regex.Replace(value.ToLowerInvariant(),@"[^a-z0-9]+"," ").Trim();}
 static void Walk(ToolStripItemCollection items,string parent,string keys){foreach(var i in items.OfType<ToolStripMenuItem>()){string path=parent.Length==0?i.Text.Replace("&",""):parent+" > "+i.Text.Replace("&","");int at=i.Text.IndexOf('&');string access=keys+(keys.Length==0?"Alt+":", then ")+(at<0?"?":i.Text.Substring(at+1,1).ToUpperInvariant());
  var drop=i.DropDown;
  if(drop!=null){var field=drop.GetType().GetField("previousCommands",BindingFlags.NonPublic|BindingFlags.Instance)??drop.GetType().GetField("oldCommands",BindingFlags.NonPublic|BindingFlags.Instance);var commands=field==null?null:field.GetValue(drop) as IDictionary<char,ToolStripMenuItem>;if(commands!=null)foreach(var pair in commands)aliases.Add(access+", then "+Char.ToUpperInvariant(pair.Key));}
  if(i.DropDownItems.OfType<ToolStripMenuItem>().Any())Walk(i.DropDownItems,path,access);else rows.Add("Menu route: "+path+(path.EndsWith(".",StringComparison.Ordinal)?"":".")+" Menu access: "+access+".");}}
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
  string menuIndex=keyboard.Substring(keyboard.IndexOf("## Menu routes",StringComparison.Ordinal));
  int legacyAt=menuIndex.IndexOf("### Legacy compatibility keys",StringComparison.Ordinal);
  if(legacyAt>=0)menuIndex=menuIndex.Substring(0,legacyAt);
  var indexedRoutes=Regex.Matches(menuIndex,@"(?m)^(Alt\+[A-Z0-9](?:, then [A-Z0-9]){1,4}): ([^\r\n]+)\r?$")
   .Cast<Match>().GroupBy(m=>m.Groups[1].Value).ToDictionary(g=>g.Key,g=>g.Select(m=>m.Groups[2].Value).ToArray());
  var missingKeyboard=rows.Where(row=>{
   string access=Regex.Match(row,@"Menu access: (.*)\.$").Groups[1].Value;
   string leaf=Regex.Match(row,@"Menu route: (.*)\. Menu access:").Groups[1].Value.Split('>').Last().Trim().TrimEnd('.');
   leaf=Regex.Replace(leaf,@"\s*\([^)]*\)",String.Empty);
   int printedRoute=leaf.IndexOf("Alt+",StringComparison.Ordinal);
   if(printedRoute>=0)leaf=leaf.Substring(0,printedRoute);
   leaf=leaf.Trim().TrimEnd(' ','-','–','—','.');
   string[] actions;
   if(!indexedRoutes.TryGetValue(access,out actions))return true;
   string menuName=Normalize(leaf);
   return !actions.Any(action=>Normalize(action).StartsWith(menuName,StringComparison.Ordinal) ||
    access=="Alt+F, then E"&&action=="Open current score in Composer for editing");
  }).ToArray();
  Check(rows.Count>0&&missingKeyboard.Length==0,"Keyboard reference covers all "+rows.Count+" live menu routes and names. Missing: "+String.Join(" | ",missingKeyboard.Take(5).ToArray()));
  var allIndexedRoutes=new HashSet<string>(Regex.Matches(keyboard,@"(?m)^(Alt\+[A-Z0-9](?:, then [A-Z0-9]){1,4}): [^\r\n]+\r?$")
   .Cast<Match>().Select(m=>m.Groups[1].Value));
  var missingAliases=aliases.Where(route=>!allIndexedRoutes.Contains(route)).OrderBy(route=>route).ToArray();
  Check(aliases.Count>0&&missingAliases.Length==0,"Keyboard reference includes all "+aliases.Count+" retained menu aliases. Missing: "+String.Join(" | ",missingAliases.Take(10).ToArray()));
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


