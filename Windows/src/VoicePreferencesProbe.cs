using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;
class VoicePreferencesProbe
{
    static T Control<T>(object form,string name) { return (T)form.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(form); }
    static void Check(bool ok,string message) { if(!ok)throw new Exception(message); }
    [STAThread] static int Main()
    {
        var field=typeof(VoicePreferences).GetField("StoragePath",BindingFlags.Static|BindingFlags.NonPublic);
        string original=(string)field.GetValue(null);
        string folder=Path.Combine(Path.GetTempPath(),"GuitarVoiceProbe-"+Guid.NewGuid());
        Directory.CreateDirectory(folder); string path=Path.Combine(folder,"preferences.json");field.SetValue(null,path);
        try {
            Check(VoicePreferences.Load()==null,"Fresh user should have no preferences");
            using(var form=new PracticeGuideForm("", "", false, null)) {
                Control<ComboBox>(form,"voice").SelectedItem="cedar";
                Control<ComboBox>(form,"lessonMicrophone").Items.Add("Synthetic microphone");
                Control<ComboBox>(form,"lessonMicrophone").SelectedItem="Synthetic microphone";
                Control<ComboBox>(form,"speechSpeed").SelectedIndex=3;
                Control<CheckBox>(form,"windowsVoice").Checked=true;
                Control<CheckBox>(form,"speak").Checked=false;
                Control<CheckBox>(form,"handsFree").Checked=false;
                Control<CheckBox>(form,"liveLesson").Checked=false;
                form.GetType().GetMethod("SaveVoicePreferences",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(form,null);
            }
            var saved=VoicePreferences.Load();Check(saved.Voice=="cedar"&&saved.Microphone=="Synthetic microphone","Choices were not saved");
            Check(File.ReadAllText(path).IndexOf("key",StringComparison.OrdinalIgnoreCase)<0,"Preferences must contain no key");
            using(var form=new PracticeGuideForm("", "", false, null)) {
                Check((string)Control<ComboBox>(form,"voice").SelectedItem=="cedar","Voice not restored");
                Check(Control<ComboBox>(form,"lessonMicrophone").SelectedIndex==0,"Missing microphone must fall back to default");
                Control<ComboBox>(form,"lessonMicrophone").Items.Add("Synthetic microphone");
                form.GetType().GetMethod("RestoreVoicePreferences",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(form,null);
                Check((string)Control<ComboBox>(form,"lessonMicrophone").SelectedItem=="Synthetic microphone","Microphone not restored by name");
                Check(Control<ComboBox>(form,"speechSpeed").SelectedIndex==3,"Speed not restored");
                Check(Control<CheckBox>(form,"windowsVoice").Checked&&!Control<CheckBox>(form,"speak").Checked&&!Control<CheckBox>(form,"handsFree").Checked&&!Control<CheckBox>(form,"liveLesson").Checked,"Toggles not restored");
            }
            saved.Speed=999;saved.Save();
            using(var form=new PracticeGuideForm("", "", false, null)) Check(Control<ComboBox>(form,"speechSpeed").SelectedIndex==4,"Speed bounds");
            File.WriteAllText(path,"broken");Check(VoicePreferences.Load()==null,"Invalid preferences should use defaults");
            Console.WriteLine("Voice preferences: save/reopen, name matching, missing microphone, toggles, bounds, corrupt file and no-key checks passed.");return 0;
        } catch(Exception ex) { Console.Error.WriteLine(ex);return 1; }
        finally { field.SetValue(null,original);Directory.Delete(folder,true); }
    }
}
