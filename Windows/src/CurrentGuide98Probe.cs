using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class CurrentGuide98Probe {
 static void Check(bool okay,string text){if(!okay)throw new Exception(text);Console.WriteLine("PASS "+text);}
 [STAThread]static int Main(){try{
  string guide=File.ReadAllText("SpeakTab User Guide.txt"),manual=File.ReadAllText("docs/SpeakTab User Manual.txt");
  var sections=UserGuideDocument.Sections(guide);
  Check(sections.Select(s=>s.Heading).SequenceEqual(guide.Split('\n').Where(line=>line.StartsWith("## ",StringComparison.Ordinal)).Select(line=>line.Substring(3).Trim()))&&sections.First().Heading=="Introduction"&&sections.Any(s=>s.Heading=="Appendix A. Windows menus"&&s.Text.Contains("Alt+H")),"Native help exposes real selectable headings and the menu-key overview");
  foreach(string value in new[]{"bass","ukulele","Ctrl+T","Ctrl+2","Ctrl+3","Ctrl+4","Ctrl+PageUp","Ctrl+PageDown","Alt+S, then P, then F","Airfont"})Check(manual.IndexOf(value,StringComparison.OrdinalIgnoreCase)>=0&&guide.IndexOf(value,StringComparison.OrdinalIgnoreCase)>=0,"Manual and guide retain reading route "+value);
  Check(!guide.Contains("chooser currently supports six-string")&&!guide.Contains("part selection still requires supported six-string"),"No guitar-only part restriction remains in help");
  using(var reader=ReaderProbeSetup.Create()){
   string[] names={"File","Navigate","Playback","Practice","ChatGPT, Claude and Gemini","AI teacher","Voice control","Settings","Help"},keys={"F","N","P","R","C","A","V","S","H"};var menus=reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().ToArray();
   Check(menus.Length==names.Length,"All current menus retained");for(int i=0;i<names.Length;i++){int at=menus[i].Text.IndexOf('&');Check(menus[i].Text.Replace("&","")==names[i]&&at>=0&&menus[i].Text.Substring(at+1,1).ToUpperInvariant()==keys[i],"Current menu key "+names[i]);}
  }
  using(var form=new UserGuideForm(guide)){
   form.Show();Application.DoEvents();var layout=form.Controls.OfType<TableLayoutPanel>().Single();var list=layout.Controls.OfType<ListBox>().Single();var body=layout.Controls.OfType<TextBox>().Single(c=>c.AccessibleName=="Guide section");
   Check(list.Focused&&list.Items.Count==sections.Count,"User guide opens on its accessible contents");
   int tuning=sections.FindIndex(s=>s.Heading=="Appendix A. Windows menus");list.SelectedIndex=tuning;Application.DoEvents();Check(body.ReadOnly&&body.Text.Contains("Alt+H")&&form.CancelButton!=null,"Selected topic is readable and Escape is available");
   form.GetType().GetMethod("ProcessCmdKey",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(form,new object[]{new Message(),Keys.Escape});Application.DoEvents();Check(!form.Visible,"Escape returns from guide");
  }
  foreach(var lesson in TutorialContent76.All)foreach(var step in lesson.Steps){Check(step.Contains("\r\n\r\nWhat to do\r\n")&&step.Contains("\r\n\r\nWhat to expect\r\n")&&step.Contains("\r\n\r\nIf something is wrong\r\n"),"Tutorial has action expected result and recovery: "+lesson.Title);Check(!step.Contains(@"\r\n"),"Tutorial paragraph breaks render as text lines");}
  return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
