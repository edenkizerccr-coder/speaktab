using System;using System.Linq;using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public static class ScoreWindowNavigation {
  public static ReaderForm Reader(Form form){for(Form f=form.Owner;f!=null;f=f.Owner){var reader=f as ReaderForm;if(reader!=null)return reader;}return null;}
  public static bool Return(Form form){var reader=Reader(form);if(reader==null||!reader.Enabled)return false;reader.ActivateScoreReading();return true;}
  public static void Attach(Form form){
   var main=Reader(form);if(main==null||form.Modal||form.MainMenuStrip!=null)return;
   var menu=new MenuStrip();foreach(var item in main.MainMenuStrip.Items.OfType<ToolStripMenuItem>())menu.Items.Add(Copy(item,main));
   form.MainMenuStrip=menu;form.Controls.Add(menu);menu.Dock=DockStyle.Top;form.Controls.SetChildIndex(menu,form.Controls.Count-1);
   var returnItem=new ToolStripMenuItem(Loc.T("Return to score, keep this window open (Ctrl+2)"));Loc.SeedMenuOriginal(returnItem,"Return to score, keep this window open (Ctrl+2)");returnItem.Click+=delegate{Return(form);};menu.Items.Add(returnItem);
  }
  static ToolStripMenuItem Copy(ToolStripMenuItem source,ReaderForm main){
   var item=new ToolStripMenuItem(source.Text){AccessibleName=source.AccessibleName,Enabled=source.Enabled,Checked=source.Checked};Loc.SeedMenuItem(item,source);
   item.ShortcutKeyDisplayString=source.ShortcutKeys==Keys.None?source.ShortcutKeyDisplayString:new KeysConverter().ConvertToString(source.ShortcutKeys);
   foreach(ToolStripItem child in source.DropDownItems){var nested=child as ToolStripMenuItem;if(nested!=null)item.DropDownItems.Add(Copy(nested,main));else if(child is ToolStripSeparator)item.DropDownItems.Add(new ToolStripSeparator());}
   if(item.DropDownItems.Count==0)item.Click+=delegate{main.Activate();source.PerformClick();};
   item.DropDownOpening+=delegate{for(int i=0;i<item.DropDownItems.Count;i++){var target=item.DropDownItems[i] as ToolStripMenuItem;var original=source.DropDownItems[i] as ToolStripMenuItem;if(target!=null&&original!=null){target.Enabled=original.Enabled;target.Checked=original.Checked;}}};return item;
  }
 }
}
