using System;using System.Reflection;
class ReleaseGate {
 [STAThread] static int Main(string[] args){try{
  Environment.SetEnvironmentVariable("GUITAR_READER_DATA_DIR",System.IO.Path.GetFullPath("work/offline-test-state"));
  AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs e){using(var stream=typeof(AccessibleGuitarTabReader.ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(e.Name).Name+".dll")){if(stream==null)return null;var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);}};
  if(args.Length==3 && args[0]=="--pdf-import"){var worker=typeof(AccessibleGuitarTabReader.ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.PdfImportWorker");worker.GetMethod("Run",BindingFlags.Public|BindingFlags.Static).Invoke(null,new object[]{args[1],args[2]});return 0;}
  if(!System.IO.Directory.Exists(AccessibleGuitarTabReader.ScoreLookupCatalog.FindSamples(AppDomain.CurrentDomain.BaseDirectory)))throw new Exception("Included practice samples are unavailable from the built app.");
  Check(typeof(RepairHandoffProbe),new object[0]);
  Check(typeof(CurrentIssuesProbe),new object[]{new string[0]});
  Check(typeof(InAppRepairProbe),new object[]{new string[0]});
  Check(typeof(MenuSearchProbe),new object[0]);
  Check(typeof(SearchRelevanceProbe),new object[0]);
  Check(typeof(LyricLineProbe),new object[0]);
  Check(typeof(PdfOcrProbe),new object[0]);
  Check(typeof(PdfFallbackProbe),new object[0]);
  Check(typeof(SparseScoreProbe),new object[0]);
  Check(typeof(MainChatProbe),new object[0]);
  Console.WriteLine("RELEASE CHECKS PASSED: lyrics, AI repair, menus, source restrictions, PDF import and conversation.");return 0;
 }catch(Exception e){Console.WriteLine("RELEASE BLOCKED: "+e.GetBaseException().Message);return 1;}}
 static void Check(Type type,object[] args){var method=type.GetMethod("Main",BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Static);object result=method.Invoke(null,args);if(result is int&&(int)result!=0)throw new Exception(type.Name+" failed.");}
}
