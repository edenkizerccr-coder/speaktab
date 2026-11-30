using System;using System.IO;using System.Reflection;using System.Xml;using AlphaTab;using AlphaTab.Core.EcmaScript;using AlphaTab.Importer;using AlphaTab.Exporter;using AccessibleGuitarTabReader;
class GuitarPro102Diagnostic {
 [STAThread]static int Main(){try{
  string path=System.Environment.GetEnvironmentVariable("SPEAKTAB_GP_FAILURE_INPUT");Console.WriteLine("Loading recovered XML");
  var doc=new XmlDocument{XmlResolver=null};doc.Load(path);
  bool adapted;var score=ScoreLoader.LoadScoreFromBytes(new Uint8Array(RepairScoreFormats.ConverterXml(doc,out adapted)),new Settings());Console.WriteLine("Loaded "+score.Tracks.Count+" tracks");
  typeof(RepairScoreFormats).GetMethod("PreserveWords",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{score,doc});Console.WriteLine("Preserved written instructions");
  var bytes=new Gp7Exporter().Export(score,new Settings());Console.WriteLine("Exported "+bytes.Length+" bytes");return 0;
 }catch(Exception e){Console.WriteLine(e.ToString());Console.WriteLine(e.GetBaseException().ToString());return 1;}}
}
