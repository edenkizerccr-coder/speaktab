using System;using System.IO;using System.Reflection;using AccessibleGuitarTabReader;
class IsolatedProbeRunner {
 [STAThread]static int Main(string[] args){try{
  AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs requested){
   var owner=typeof(ReaderForm).Assembly;
   string simple=new AssemblyName(requested.Name).Name;
   foreach(var loaded in AppDomain.CurrentDomain.GetAssemblies())if(loaded.GetName().Name==simple)return loaded;
   string vendor=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(owner.Location),"..","vendor"));
   if(Directory.Exists(vendor))foreach(string path in Directory.GetFiles(vendor,simple+".dll",SearchOption.AllDirectories))return Assembly.LoadFrom(path);
   using(var stream=owner.GetManifestResourceStream("Embedded."+new AssemblyName(requested.Name).Name+".dll")){
    if(stream==null)return null;var bytes=new byte[stream.Length];int offset=0;
    while(offset<bytes.Length){int read=stream.Read(bytes,offset,bytes.Length-offset);if(read==0)throw new EndOfStreamException();offset+=read;}
    return Assembly.Load(bytes);
   }
  };
  string dir=Path.Combine(Path.GetTempPath(),"SpeakTabProbeSettings-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
  var flags=BindingFlags.Static|BindingFlags.NonPublic;
  typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.RepairedMusic").GetField("SavedReadingsRoot",flags).SetValue(null,Path.Combine(dir,"Saved Readings"));
  typeof(VoicePreferences).GetField("StoragePath",flags).SetValue(null,Path.Combine(dir,"voice-settings.json"));
  typeof(VoiceProfile).GetField("StoragePathOverride",flags).SetValue(null,Path.Combine(dir,"voice-key.dat"));
  typeof(ReaderMicrophoneSettings).GetField("StoragePath",flags).SetValue(null,Path.Combine(dir,"reader-microphone.json"));
  if(args.Length>0 && args[0].StartsWith("--")){typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.Program").GetMethod("Main",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{args});return Environment.ExitCode;}
  var method=Assembly.LoadFrom(Path.GetFullPath(args[0])).EntryPoint;
  object result=method.Invoke(null,method.GetParameters().Length==0?null:new object[]{new string[0]});
  return result is int?(int)result:Environment.ExitCode;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
