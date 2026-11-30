using System;using System.Diagnostics;using System.Reflection;using AccessibleGuitarTabReader;
class VersionIdentity98Probe {
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);}
 static int Main(){try{
  var assembly=typeof(ReaderForm).Assembly;var internalVersion=assembly.GetName().Version;
  Check(internalVersion==new Version(10,14,98,0),"Updater retains its compatible increasing internal version");
  Check(SpeakTabVersion.Display(internalVersion)=="1.0.10","Current version displays the same public version as downloads");
  Check(SpeakTabVersion.Display(new Version(10,14,95,0))=="1.0.7"&&SpeakTabVersion.Display(new Version(10,14,96,0))=="1.0.8","Previous releases retain their own public versions");
  var info=FileVersionInfo.GetVersionInfo(assembly.Location);
  Check(info.FileVersion=="1.0.10.0"&&info.ProductVersion=="1.0.10","Windows file and product properties show the public version");
  var title=(string)typeof(ReaderForm).GetProperty("ReaderTitle",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null,null);
  Check(title=="SpeakTab 1.0.10","Reader window title shows SpeakTab 1.0.10");
  Console.WriteLine("Version identity checks passed");return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}}
}
