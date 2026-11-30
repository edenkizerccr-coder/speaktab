using System;
using System.IO;
using System.Reflection;
using System.Threading;
using AccessibleGuitarTabReader;
class GuitarPracticeLinkProbe {
 [STAThread] static int Main(){
  try{
   var flags=BindingFlags.Instance|BindingFlags.NonPublic;
   string path=Path.GetFullPath("../GuitarLinkCheck/Original.gp");
   using(var reader=ReaderProbeSetup.Create()){
    reader.OpenPath(path);
    reader.GetType().GetMethod("SaveRequestedPositionNote",flags).Invoke(reader,new object[]{"Original Guitar Pro practice note",CancellationToken.None});
    reader.GetType().GetMethod("Bookmark",flags).Invoke(reader,new object[]{false});
    if(!(bool)reader.GetType().GetMethod("SaveCurrentWorkspace",flags).Invoke(reader,new object[]{null}))throw new Exception("Windows did not save the Guitar Pro reading");
    string reading=(string)reader.GetType().GetField("lastSavedPath",flags).GetValue(reader);
    File.Copy(reading,Path.GetFullPath("../GuitarLinkCheck/Original.txt"));
   }
   Console.WriteLine("Actual Windows Guitar Pro saved reading contains a practice note and bookmark.");return 0;
  }catch(Exception e){Console.WriteLine(e.GetBaseException());return 1;}
 }
}
