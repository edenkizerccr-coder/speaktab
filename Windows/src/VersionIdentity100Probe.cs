using System;using System.Diagnostics;using System.Reflection;using AccessibleGuitarTabReader;
class VersionIdentity100Probe {
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);}
 static int Main(){try{
  var assembly=typeof(ReaderForm).Assembly;var internalVersion=assembly.GetName().Version;
  Check(internalVersion.Equals(new Version(10,14,190,0)),
      "Updater identity is exactly 10.14.190.0 for Windows 1.0.102");
  Check(SpeakTabVersion.Display(new Version(10,14,189,0))=="1.0.101","Previous Windows version 1.0.101 retains its display identity");
  Check(SpeakTabVersion.Display(new Version(10,14,188,0))=="1.0.100","Previous Windows version 1.0.100 retains its display identity");
  Check(SpeakTabVersion.Display(new Version(10,14,187,0))=="1.0.99","Previous Windows version 1.0.99 retains its display identity");
  Check(SpeakTabVersion.Display(new Version(10,14,186,0))=="1.0.98","Previous Windows version 1.0.98 retains its display identity");
  Check(SpeakTabVersion.Display(new Version(10,14,185,0))=="1.0.97","Previous Windows version 1.0.97 keeps its display identity");
  Check(SpeakTabVersion.Display(new Version(10,14,184,0))=="1.0.96",
      "Previous Windows version 1.0.96 keeps its display identity");
  Check(SpeakTabVersion.Display(new Version(10,14,183,0))=="1.0.95",
      "Previous Windows version 1.0.95 keeps its display identity");
  Check(SpeakTabVersion.Display(new Version(10,14,182,0))=="1.0.94",
      "Previous Windows version 1.0.94 keeps its display identity");
  Check(SpeakTabVersion.Display(new Version(10,14,181,0))=="1.0.93",
      "Previous Windows release retains its public version");
  Check(SpeakTabVersion.Display(new Version(10,14,180,0))=="1.0.92",
      "Previous Windows release retains its public version");
  Check(SpeakTabVersion.Display(new Version(10,14,179,0))=="1.0.91",
      "Previous Windows release retains its public version");
  Check(SpeakTabVersion.Display(new Version(10,14,178,0))=="1.0.90",
      "Previous Windows release retains its public version");
  Check(SpeakTabVersion.Display(new Version(10,14,177,0))=="1.0.89",
      "Previous Windows release retains its public version");
  Check(SpeakTabVersion.Display(internalVersion)==SpeakTabVersion.Current,"Current version displays the same version as the build");
  Check(SpeakTabVersion.Display(new Version(10,14,95,0))=="1.0.7"&&SpeakTabVersion.Display(new Version(10,14,96,0))=="1.0.8","Previous releases retain their own public versions");
  Check(SpeakTabVersion.Display(new Version(10,14,149,0))=="1.0.61","Previous installed release retains its public version");
  Check(SpeakTabVersion.Display(new Version(10,14,151,0))=="1.0.63","Earlier Windows release retains its public version");
  Check(SpeakTabVersion.Display(new Version(10,14,152,0))=="1.0.64","Previous Windows release retains its public version");
  Check(SpeakTabVersion.Display(new Version(10,14,153,0))=="1.0.65","Previous Windows release retains its public version");
  Check(SpeakTabVersion.Display(new Version(10,14,154,0))=="1.0.66","Previous Windows release retains its public version");
  Check(SpeakTabVersion.Display(new Version(10,14,155,0))=="1.0.67","Previous Windows release retains its public version");
  Check(SpeakTabVersion.Display(new Version(10,14,156,0))=="1.0.68","Previous Windows release retains its public version");
  var info=FileVersionInfo.GetVersionInfo(assembly.Location);
  Check(info.FileVersion==SpeakTabVersion.Current+".0"&&info.ProductVersion==SpeakTabVersion.Current,"Windows file and product properties show the build version");
  var title=(string)typeof(ReaderForm).GetProperty("ReaderTitle",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null,null);
  Check(title=="SpeakTab "+SpeakTabVersion.Current,"Reader window title shows the build version");
  Console.WriteLine("Version identity checks passed");return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}}
}
