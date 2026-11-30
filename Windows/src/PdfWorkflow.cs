using System;using System.IO;using System.Drawing;using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public sealed partial class ReaderForm {
  bool directPdfReading;
  private void ShowPdfWorkflow(string path){
   var form=new EscapeDialog{Text="Read or repair PDF with AI",AccessibleName="PDF reading choices",Size=new Size(780,430),StartPosition=FormStartPosition.CenterParent};
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,Padding=new Padding(12)};layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));form.Controls.Add(layout);
   layout.Controls.Add(new TextBox{Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,AccessibleName="PDF workflow guidance",Text=Path.GetFileName(path)+Loc.T("\r\n\r\nIn-app PDF repair offers a saved ChatGPT account connection or a Claude or Gemini API key. Choose the repair assistant and model before sending. Prepared prompts on the ChatGPT website are a separate route you can use if needed.")+Loc.T("\r\n\r\nThe repair aims to recover the full written music as MusicXML. It checks the actual parts, rhythm and markings, and reports details it cannot read. Keep the original PDF and compare each part of the result with it.\r\n\r\nIf you already have a converted score, close these PDF choices and open the score directly in the Reader with Ctrl+O. Compare it with the original PDF. Conversion may miss notes, timing or instructions; opening or playing a file does not establish musical accuracy. Local recognition is not run automatically.")});
   var buttons=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true};layout.Controls.Add(buttons);
   AddPdfChoice(buttons,"&AI repair inside SpeakTab",delegate{form.Close();ShowRepairWindow(new RemediationForm(path,null,mainChat.Connection,false,mainChat.SelectedModel));});
   AddPdfChoice(buttons,"ChatGPT &website or Work prompts",delegate{form.Close();ShowWebsiteRepairWindow(path);});
   AddPdfChoice(buttons,"Read available PDF &text (limited)",delegate{form.Close();directPdfReading=true;try{OpenPath(path);}finally{directPdfReading=false;}});
   AddPdfChoice(buttons,"Close",delegate{form.Close();});form.FormClosed+=delegate{form.Dispose();};form.Show(this);
  }
  static void AddPdfChoice(Control host,string label,Action action){var button=new Button{Text=label,AutoSize=true};button.Click+=delegate{action();};host.Controls.Add(button);}
  private void ShowWebsiteRepairWindow(string source,WebsiteRepairContext context=null){
   var form=ChatGptConversionHandoff.CreateDialog(source,"",null,context);form.FormClosed+=delegate{var returned=form.DialogResult==DialogResult.OK?form.Tag as string:null;form.Dispose();if(!String.IsNullOrEmpty(returned)&&!IsDisposed)OpenPath(returned);};form.Show(this);
  }
 }
}
