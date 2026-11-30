using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public sealed class PasteSongTextForm : EscapeDialog {
  private readonly TextBox text,status;
  public string NormalizedText{get;private set;}
  public PasteSongTextForm(){
   Text="Paste tab or chord text from a page";AccessibleName=Text;Size=new Size(850,620);MinimumSize=new Size(650,450);StartPosition=FormStartPosition.CenterParent;Font=new Font("Segoe UI",10);KeyPreview=true;
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=4,Padding=new Padding(10)};Controls.Add(layout);layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,75));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
   layout.Controls.Add(new Label{Text="Copy the actual tab or chord text from the page. If the page contains only the music, Ctrl+A selects it; then press Ctrl+C. On a mixed page, select only the music text and press Ctrl+C. Return here, choose Paste clipboard (Alt+A), then Tab to Import text and press Space. Text inside a picture cannot be copied this way.",AutoSize=true,MaximumSize=new Size(780,0)});
   text=new TextBox{Multiline=true,AcceptsReturn=true,AcceptsTab=true,ScrollBars=ScrollBars.Both,WordWrap=false,Dock=DockStyle.Fill,MaxLength=1000000,Font=new Font("Consolas",10),AccessibleName="Paste the actual tab or chord chart text here"};layout.Controls.Add(text);
   status=new TextBox{Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,AccessibleName="Paste and import status",Text="Paste the music text, then Tab to Import text and press Space."};layout.Controls.Add(status);
   var row=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Fill};layout.Controls.Add(row);
   var paste=new Button{Text="&Paste clipboard",AccessibleName="Paste clipboard",AutoSize=true};paste.Click+=delegate{string value,reason;if(WebTabClipboard.TryGetTabText(out value,out reason)){text.Text=value;Loc.SetText(status,"Tab or chord text found. Tab to Import text and press Space.");}else status.Text=reason;text.Focus();};row.Controls.Add(paste);
   var import=new Button{Text="Import text",AccessibleName="Import text",AutoSize=true};import.Click+=delegate{TryImport();};row.Controls.Add(import);
   var cancel=new Button{Text="Cancel",AutoSize=true,DialogResult=DialogResult.Cancel};row.Controls.Add(cancel);CancelButton=cancel;
   KeyDown+=delegate(object sender,KeyEventArgs e){if(IsPasteClipboardAlias(e.KeyData)){e.SuppressKeyPress=true;paste.PerformClick();}};Shown+=delegate{text.Focus();};
  }
  internal static bool IsPasteClipboardAlias(Keys key){return key==(Keys.Alt|Keys.A);}
  private void TryImport(){string normalized,reason;if(Regex.IsMatch(text.Text,@"\bsk-[A-Za-z0-9_-]{8,}")){Loc.SetText(status,"This looks like an API key. Do not paste keys into a music import box.");return;}if(!WebTabClipboard.TryNormalizeCopiedText(text.Text,null,out normalized,out reason)){status.Text=reason;return;}NormalizedText=normalized;DialogResult=DialogResult.OK;Close();}
 }
}
