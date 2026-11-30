using System;using System.IO;using System.Linq;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class WelcomeProbe {
 static void Check(bool ok,string text){if(!ok)throw new Exception(text);Console.WriteLine("PASS: "+text);}
 static T Get<T>(object target,string name){return (T)target.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(target);}
 [STAThread]static int Main(){string folder=Path.Combine(Path.GetTempPath(),"speaktab-welcome-"+Guid.NewGuid().ToString("N"));try{
 string file=Path.Combine(folder,"welcome.txt");Check(WelcomePreferences.ShouldShow(file)&&!WelcomePreferences.ShowEveryTime(file),"first ordinary launch offers local introduction once");
 Check(WelcomePreferences.Save(file,false)&&!WelcomePreferences.ShouldShow(file),"dismissal is remembered without enabling repeated startup");
 Check(WelcomePreferences.Save(file,true)&&WelcomePreferences.ShouldShow(file)&&WelcomePreferences.ShowEveryTime(file),"startup option persists independently of song settings");
 Check(WelcomeForm.Topics[1]=="Begin with a music file"&&WelcomeForm.Topics[2]=="Choose music to open","file opening precedes optional search detail");
 Check(WelcomeForm.Topics.Length==10&&WelcomeForm.Pages.Length==10,"ten task-focused introduction topics include one optional connected-tools page");
 Check(!System.Text.RegularExpressions.Regex.IsMatch(WelcomeForm.Pages[0],@"(ChatGPT|AI)",System.Text.RegularExpressions.RegexOptions.IgnoreCase),"opening introduction focuses on music without advertising optional connected features");
 using(var reader=ReaderProbeSetup.Create()){
  var split=Get<Form>(reader,"chatWindow");var intro=Get<Label>(reader,"introLabel");
  Check(!split.Visible&&Get<TableLayoutPanel>(reader,"readerLayout").AccessibleName=="Music reader","initial reader keeps the optional chat panel closed and out of its accessible name");
  Check(intro.Text.IndexOf("ChatGPT",StringComparison.OrdinalIgnoreCase)<0&&intro.Text.IndexOf("Optional AI",StringComparison.OrdinalIgnoreCase)<0&&intro.Text.Contains("Ctrl+O")&&intro.Text.Contains("Alt+F, then F")&&
   WelcomeForm.Pages[0].Contains("Ctrl+Shift+N"),"initial reader and Welcome explain opening, finding and composing with the actual commands");
 }
 using(var form=new WelcomeForm(false)){
 var topics=Get<ListBox>(form,"topics");var page=Get<TextBox>(form,"page");
 Check(topics.AccessibleName=="Introduction topics"&&page.ReadOnly&&page.Multiline&&page.TabStop,"native named topic list and selectable read-only page text");
 for(int i=0;i<WelcomeForm.Topics.Length;i++){topics.SelectedIndex=i;Check(page.Text==WelcomeForm.Pages[i]&&page.SelectionStart==0,"topic "+i+" updates complete page at its start");}
 var layout=(TableLayoutPanel)form.Controls[0];var actions=layout.Controls.OfType<FlowLayoutPanel>().Single();var buttons=actions.Controls.OfType<Button>().ToArray();
 Check(buttons.Length==1&&buttons[0]==form.CancelButton&&buttons[0].Text.Replace("&","")=="Close introduction","Welcome has one dismiss control and no task buttons");
 Check(!form.ShowAtStartup&&form.CancelButton!=null,"Escape dismissal and unchecked repeat-startup default");
 Check(WelcomeForm.Pages[0].Contains("Ctrl+O")&&WelcomeForm.Pages[0].Contains("Alt+F, then F")&&WelcomeForm.Pages[0].Contains("Ctrl+D")&&WelcomeForm.Pages[0].Contains("Ctrl+Shift+H")&&WelcomeForm.Pages[0].Contains("F1: Explain the control that has focus")&&!WelcomeForm.Pages.Any(p=>p.Contains("Try included music")||p.Contains("Continue to reader")),"Introduction names immediate Reader commands and focused-control help");
 Check(WelcomeForm.Pages[0].Contains("Uncheck Show this introduction whenever SpeakTab starts to go directly to the Reader on future launches.")&&WelcomeForm.Pages[0].Contains("Alt+S, then W: Open Show welcome guide at startup; Tab to Open welcome guide now, then press Space.")&&WelcomeForm.Pages[6].Contains("Open welcome guide now"),"Welcome explains future Reader startup and the exact way to reopen the introduction");
 form.Show();form.Activate();Application.DoEvents();Check(topics.Focused,"introduction opens with focus on topic navigation");
 using(var image=new System.Drawing.Bitmap(form.Width,form.Height)){topics.SelectedIndex=0;Application.DoEvents();form.DrawToBitmap(image,new System.Drawing.Rectangle(0,0,form.Width,form.Height));image.Save(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),"Welcome-preview.png"));}
 form.Size=form.MinimumSize;form.PerformLayout();Application.DoEvents();Check(page.Width>500&&page.Height>120,"readable page remains available at minimum window size");
 ((Button)form.CancelButton).PerformClick();Application.DoEvents();Check(!form.Visible&&form.SelectedAction==WelcomeAction.Continue,"Close introduction dismisses Welcome without starting another action");
 }
 Check(WelcomeForm.Pages[2].Contains(".gp3")&&WelcomeForm.Pages[2].Contains(".mxl")&&WelcomeForm.Pages[2].Contains("Ctrl+2: Focus Notes and chords")&&WelcomeForm.Pages[2].Contains("Ctrl+V: Import the copied music")&&!WelcomeForm.Pages[2].Contains("Alt+I for Import text"),"import formats and direct copied-webpage route explained");
 Check(WelcomeForm.Pages[1].IndexOf("Ctrl+O",StringComparison.Ordinal)<WelcomeForm.Pages[1].IndexOf("Alt+F, then F",StringComparison.Ordinal)&&WelcomeForm.Pages[3].Contains("Ctrl+Page Down")&&WelcomeForm.Pages[3].Contains("Ctrl+Page Up")&&!WelcomeForm.Pages[1].Contains("More notation sources")&&WelcomeForm.Pages[3].Contains("Ctrl+2")&&WelcomeForm.Pages[6].Contains("Open welcome guide now"),"opening a file and measure reading precede optional search");
 Check(WelcomeForm.Pages[9].Contains("provider charges")&&WelcomeForm.Pages.Take(9).Sum(p=>p.Length)>WelcomeForm.Pages[9].Length*5,"paid tools occupy a small separate portion");
 Check(WelcomeForm.Pages[2].Contains("voice, keyboards, drums and other instruments")&&WelcomeForm.Pages[2].Contains("Ctrl+4")&&WelcomeForm.Pages[6].Contains("Choose Introduction in Guide headings")&&WelcomeForm.Pages[4].Contains("grace-note pitches"),"Startup explains available Guitar Pro parts, tuning, guide navigation and written grace notices");
 Check(WelcomeForm.Pages[7].Contains("Open provisional reading")&&WelcomeForm.Pages[8].Contains("Convert original file")&&WelcomeForm.Pages[8].Contains("Correct previous ChatGPT result")&&WelcomeForm.Pages[9].Contains("Sign in to the website separately"),"Current startup covers provisional recovery, both ChatGPT tasks and separate browser sign-in");
 Console.WriteLine("Welcome checks passed; physical screen-reader listening remains pending.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}finally{if(Directory.Exists(folder))Directory.Delete(folder,true);}}
}
