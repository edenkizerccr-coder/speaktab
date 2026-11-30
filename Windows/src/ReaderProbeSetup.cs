using System;using System.IO;using System.Reflection;using System.Windows.Forms;using AccessibleGuitarTabReader;
// Regression fixtures deliberately answer Don't save to the newly added prompt.
// Dedicated workspace tests override this with Save/Cancel and verify the result.
internal static class ReaderProbeSetup {
 // Synthetic unmodified key messages must not inherit a physical modifier
 // held in another app. SetKeyboardState changes this calling thread only.
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool GetKeyboardState(byte[] state);
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetKeyboardState(byte[] state);
 public static void NeutralPostedKeyModifiers(){var state=new byte[256];if(!GetKeyboardState(state))throw new Exception("Cannot read test-thread key state");foreach(int key in new[]{16,17,18,160,161,162,163,164,165})state[key]=0;if(!SetKeyboardState(state))throw new Exception("Cannot set test-thread key state");}
 public static ReaderForm Create() {
  var reader=new ReaderForm();var flags=BindingFlags.Instance|BindingFlags.NonPublic;
  string folder=Path.GetFullPath(Path.Combine("work","reader-isolation-"+Guid.NewGuid().ToString("N")));
  typeof(ReaderForm).GetField("saveReadingPromptOverride",flags).SetValue(reader,new Func<DialogResult>(()=>DialogResult.No));
  typeof(ReaderForm).GetField("workspaceRootOverride",flags).SetValue(reader,Path.Combine(folder,"Songs"));
  typeof(ReaderForm).GetField("teacherProfilePathOverride",flags).SetValue(reader,Path.Combine(folder,"profile.json"));
  typeof(ReaderForm).GetField("practiceStorageOverride",flags).SetValue(reader,Path.Combine(folder,"Practice"));
  // A reader may load the person's chosen style during construction. Synthetic
  // fixtures start from defaults and store any test changes only in this folder.
  typeof(ReaderForm).GetField("conciseReading",flags).SetValue(reader,false);
  typeof(ReaderForm).GetField("compactReading",flags).SetValue(reader,false);
  typeof(ReaderForm).GetField("recallStyleNavigation",flags).SetValue(reader,false);
  typeof(ReaderForm).GetField("previewNavigation",flags).SetValue(reader,false);
  foreach(ToolStripMenuItem top in reader.MainMenuStrip.Items)
   foreach(ToolStripItem entry in top.DropDownItems){var item=entry as ToolStripMenuItem;if(item==null)continue;string name=item.Text.Replace("&",String.Empty);if(name=="Concise explanations"||name.StartsWith("Compact string-fret pairs",StringComparison.Ordinal))item.Checked=false;}
  return reader;
 }
}
