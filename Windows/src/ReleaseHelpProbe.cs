using System;using System.IO;using System.Linq;using System.Text;using System.Windows.Forms;using AccessibleGuitarTabReader;
class ReleaseHelpProbe {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 [STAThread]static int Main(string[] args){string folder=Path.Combine(Path.GetTempPath(),"GuitarHelp-"+Guid.NewGuid());Directory.CreateDirectory(folder);try {
 string[] titles={"User guide","Keyboard shortcuts","Release notes","Feature audit and testing","Screen reader hands-on check","Package verification","Feature walkthrough"};
 foreach(string file in ReleaseHelp.Documents){File.WriteAllText(Path.Combine(folder,file),"Original help fixture: "+file,Encoding.UTF8);Check(ReleaseHelp.Load(folder,file)=="Original help fixture: "+file,"Exact document contents");}
 string sub=Path.Combine(folder,"src");Directory.CreateDirectory(sub);Check(ReleaseHelp.Load(sub,ReleaseHelp.Documents[0]).Contains("Original help fixture"),"Developer parent documents");
 // Single-exe deliveries have no loose documents: the embedded copy serves.
 File.Delete(Path.Combine(folder,ReleaseHelp.Documents[0]));string embeddedGuide=ReleaseHelp.Load(folder,ReleaseHelp.Documents[0]);Check(embeddedGuide.Length>1000&&embeddedGuide.Contains("SpeakTab")&&!embeddedGuide.Contains("Original help fixture")&&!embeddedGuide.Contains("missing"),"Embedded fallback without loose files");
 string empty=Path.Combine(folder,"empty");Directory.CreateDirectory(empty);string embeddedKeys=ReleaseHelp.Load(empty,"Keyboard Shortcuts.txt");Check(embeddedKeys.Length>1000&&!embeddedKeys.Contains("missing"),"Embedded keyboard reference without loose files");
 // Press Release has no shipped file or embedded resource: missing message.
 Check(ReleaseHelp.Load(empty,"Press Release.txt").Contains("missing"),"Missing document explanation");
 // Chinese mode prefers the embedded zh-CN text and localizes the missing message.
 Loc.SetLanguage("zh-CN");try{
  string zhKeys=ReleaseHelp.Load(empty,"Keyboard Shortcuts.txt");Check(zhKeys.Length>1000&&zhKeys.Contains("快捷"),"Embedded zh-CN keyboard reference preferred");
  Check(ReleaseHelp.Load(empty,"Press Release.txt").Contains("缺少"),"Missing message localized");
  File.WriteAllText(Path.Combine(empty,"Keyboard Shortcuts zh-CN.txt"),"Loose zh marker",Encoding.UTF8);Check(ReleaseHelp.Load(empty,"Keyboard Shortcuts.txt")=="Loose zh marker","Loose zh-CN file still wins");
 }finally{Loc.SetLanguage("en-US");}
 Check(ReleaseHelp.Load(empty,"Keyboard Shortcuts.txt")=="Original help fixture: Keyboard Shortcuts.txt"||ReleaseHelp.Load(empty,"Keyboard Shortcuts.txt").Length>1000,"English mode after language restore");
 bool rejected=false;try{ReleaseHelp.Load(folder,"../private.txt");}catch(ArgumentException){rejected=true;}Check(rejected,"Only release documents allowed");
 using(var reader=ReaderProbeSetup.Create()){
 reader.Show();Application.DoEvents();var menu=reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(m=>m.Text.Replace("&","")=="Help");
 foreach(string title in titles){Application.DoEvents();var item=menu.DropDownItems.OfType<ToolStripMenuItem>().Single(m=>m.Text.Replace("&","")==title);Check(item.AccessibleDescription.Contains("Menu keys Alt "),"Accessible menu route");Check(item.Enabled,"Help item is enabled before activation: "+title);bool opened=false;var timer=new Timer{Interval=100};timer.Tick+=delegate{foreach(Form f in Application.OpenForms.Cast<Form>().ToArray())if(f.Text=="SpeakTab - "+title&&f.Visible){opened=true;timer.Stop();f.Close();}};timer.Start();item.PerformClick();timer.Dispose();Check(opened,"Help item opens native document viewer: "+title);}
 if(args.Length>0){var lines=new StringBuilder();foreach(ToolStripMenuItem top in reader.MainMenuStrip.Items){lines.AppendLine(top.Text.Replace("&","").ToUpperInvariant());foreach(ToolStripMenuItem item in top.DropDownItems.OfType<ToolStripMenuItem>())lines.AppendLine(item.AccessibleName);lines.AppendLine();}File.WriteAllText(args[0],lines.ToString());}
 }
 Console.WriteLine("Release help: seven native document actions, accessible routes, exact content, developer layout, missing file and path restriction checks passed.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}finally{Directory.Delete(folder,true);}}
}
