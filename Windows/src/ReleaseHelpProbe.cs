using System;using System.IO;using System.Linq;using System.Text;using System.Windows.Forms;using AccessibleGuitarTabReader;
class ReleaseHelpProbe {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 [STAThread]static int Main(string[] args){string folder=Path.Combine(Path.GetTempPath(),"GuitarHelp-"+Guid.NewGuid());Directory.CreateDirectory(folder);try {
 string[] titles={"User guide","Keyboard commands"};
 foreach(string file in ReleaseHelp.Documents){File.WriteAllText(Path.Combine(folder,file),"Original help fixture: "+file,Encoding.UTF8);Check(ReleaseHelp.Load(folder,file)=="Original help fixture: "+file,"Exact document contents");}
 string italianFolder=Path.Combine(folder,"Italiano");Directory.CreateDirectory(italianFolder);
 foreach(string file in ReleaseHelp.Documents)File.WriteAllText(Path.Combine(italianFolder,file),"Documento italiano: "+file,Encoding.UTF8);
 var select=typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale",true)
  .GetMethod("Select",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
 select.Invoke(null,new object[]{"it-IT"});
 foreach(string file in ReleaseHelp.Documents)Check(ReleaseHelp.Load(folder,file)=="Documento italiano: "+file,"Italian opens only its matching document: "+file);
 File.Delete(Path.Combine(italianFolder,ReleaseHelp.Documents[0]));
 Check(ReleaseHelp.Load(folder,ReleaseHelp.Documents[0]).Contains("in italiano"),"Missing Italian document never falls back to English");
 select.Invoke(null,new object[]{"en-US"});
 string sub=Path.Combine(folder,"src");Directory.CreateDirectory(sub);Check(ReleaseHelp.Load(sub,ReleaseHelp.Documents[0]).Contains("Original help fixture"),"Developer parent documents");
 File.Delete(Path.Combine(folder,ReleaseHelp.Documents[0]));Check(ReleaseHelp.Load(folder,ReleaseHelp.Documents[0]).Contains("missing"),"Missing document explanation");
 bool rejected=false;try{ReleaseHelp.Load(folder,"../private.txt");}catch(ArgumentException){rejected=true;}Check(rejected,"Only release documents allowed");
 using(var reader=ReaderProbeSetup.Create()){
 reader.Show();Application.DoEvents();select.Invoke(null,new object[]{"en-US"});var menu=reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(m=>m.Text.Replace("&","")=="Help");
 foreach(string title in titles){Application.DoEvents();var item=menu.DropDownItems.OfType<ToolStripMenuItem>().FirstOrDefault(m=>m.Text.Replace("&","")==title);Check(item!=null,"Help menu includes "+title+"; actual: "+String.Join(", ",menu.DropDownItems.OfType<ToolStripMenuItem>().Select(m=>m.Text.Replace("&",""))));Check(item.AccessibleDescription.Contains("Menu keys Alt "),"Accessible menu route");Check(item.Enabled,"Help item is enabled before activation: "+title);item.PerformClick();Application.DoEvents();string windowTitle=title=="Keyboard commands"?"SpeakTab - Keyboard shortcuts":"SpeakTab - User guide";var opened=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Text==windowTitle&&f.Visible);Check(opened!=null,"Help item opens native document viewer: "+title);opened.Close();}
 if(args.Length>0){var lines=new StringBuilder();foreach(ToolStripMenuItem top in reader.MainMenuStrip.Items){lines.AppendLine(top.Text.Replace("&","").ToUpperInvariant());foreach(ToolStripMenuItem item in top.DropDownItems.OfType<ToolStripMenuItem>())lines.AppendLine(item.AccessibleName);lines.AppendLine();}File.WriteAllText(args[0],lines.ToString());}
 }
 Console.WriteLine("Release help: both native document actions, all seven exact document loads, accessible routes, developer layout, missing file and path restriction checks passed.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}finally{Directory.Delete(folder,true);}}
}
