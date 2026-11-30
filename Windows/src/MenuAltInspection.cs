using System;using System.IO;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
class MenuAltInspection {
 [STAThread]static void Main(){string dir=Path.Combine(Path.GetTempPath(),"SpeakTabAltMenu-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);string file=Path.Combine(dir,"Menu keyboard test.txt");File.WriteAllText(file,"Keyboard menu test\ne|--0--2--3--|\nB|-----------|\nG|-----------|\nD|-----------|\nA|-----------|\nE|-----------|");using(var r=ReaderProbeSetup.Create()){var chat=typeof(ReaderForm).GetField("mainChat",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(r);chat.GetType().GetField("loading",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(chat,true);r.OpenPath(file);Application.Run(r);}}
}
