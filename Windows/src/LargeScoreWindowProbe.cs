using System;using System.Windows.Forms;using AccessibleGuitarTabReader;
class LargeScoreWindowProbe{
 static void Check(bool ok,string text){if(!ok)throw new Exception(text);Console.WriteLine("PASS: "+text);}
 [STAThread] static int Main(){try{
  using(var form=new Form())using(var list=new StableScoreList()){
   form.Controls.Add(list);list.Dock=DockStyle.Fill;form.Show();Application.DoEvents();
   list.BeginUpdate();for(int n=0;n<9019;n++)list.Items.Add("Exact original score row "+n);list.SelectedIndex=0;list.EndUpdate();
   var native=(ListView)list;
   Check(list.Items.Count==9019&&native.Items.Count<=384,"all 9019 logical rows retained with a bounded native accessibility tree");
   var identity=native.Items[1];list.SelectedIndex=1;list.SelectedIndex=2;
   Check(Object.ReferenceEquals(identity,native.Items[1]),"ordinary arrows retain existing native item identities");
   for(int n=0;n<9019;n++){
    list.SelectedIndex=n;
    if(list.SelectedIndex!=n||Convert.ToString(list.SelectedItem)!="Exact original score row "+n||native.SelectedItems.Count!=1||native.SelectedItems[0].Text!="Exact original score row "+n||native.Items.Count>384)throw new Exception("Forward native/logical mismatch at "+n);
   }
   Check(true,"every row remains reachable forward across native-window boundaries with exact text and one selection");
   for(int n=9018;n>=0;n--){list.SelectedIndex=n;if(list.SelectedIndex!=n||native.SelectedItems[0].Text!="Exact original score row "+n)throw new Exception("Backward mismatch at "+n);}
   Check(true,"every row remains reachable backward across boundaries");
   foreach(int n in new[]{4509,9018,0,384,383,768,1}){list.SelectedIndex=n;if(list.SelectedIndex!=n||native.SelectedItems[0].Text!="Exact original score row "+n)throw new Exception("Jump mismatch");}
   Check(true,"distant and boundary jumps select the exact intended native row");
   list.BeginUpdate();list.Items.Clear();for(int n=0;n<8;n++)list.Items.Add("Short score "+n);list.SelectedIndex=7;list.EndUpdate();
   Check(list.Items.Count==8&&native.Items.Count==8&&list.SelectedIndex==7&&native.SelectedItems[0].Text=="Short score 7","replacing a large score restores the complete short list without stale offsets");
  }return 0;
 }catch(Exception e){Console.Error.WriteLine(e);return 1;}}
}
