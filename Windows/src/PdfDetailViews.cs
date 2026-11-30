using System;
using System.Globalization;
using System.IO;
using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Tokens;
using UglyToad.PdfPig.Writer;

namespace AccessibleGuitarTabReader {
 public static class PdfDetailViews {
  // These are views of one existing source page, not five source pages.
  // The document writer copies its original vector/image resources; only the
  // output MediaBox changes. No OCR, note guessing, resampling or source edit.
  public static RepairAttachment Create(RepairAttachment singlePage) {
   if(singlePage==null||singlePage.Kind!="document"||singlePage.MediaType!="application/pdf")
    throw new ArgumentException("Choose one PDF page for overlapping detail views.");
   byte[] original;
   try{original=Convert.FromBase64String(singlePage.Data??"");}
   catch(FormatException ex){throw new IOException("The source PDF attachment is not valid base64.",ex);}
   if(original.Length==0)throw new IOException("The source PDF page is empty.");
   using(var document=PdfDocument.Open(original)) {
    if(document.NumberOfPages!=1)throw new IOException("Detail views require exactly one original PDF page; split multiple pages first.");
    var page=document.GetPage(1);
    if(page.Rotation.Value!=0)throw new IOException("Overlapping detail views do not yet support a rotated PDF page; the original page is preserved.");
    // This bundled reader normalizes MediaBox.Bounds to a zero origin. The
    // page dictionary retains the actual source coordinates used by content.
    var media=ReadBox(page.Dictionary,"MediaBox",null);var crop=ReadBox(page.Dictionary,"CropBox",media);
    double left=Math.Max(media.Left,crop.Left),bottom=Math.Max(media.Bottom,crop.Bottom);
    double right=Math.Min(media.Right,crop.Right),top=Math.Min(media.Top,crop.Top);
    if(!Finite(left)||!Finite(bottom)||!Finite(right)||!Finite(top)||right<=left||top<=bottom)
     throw new IOException("The PDF page has invalid or empty visible coordinates; detail views were not created.");
    double width=right-left,height=top-bottom;
    if(!Finite(width)||!Finite(height))throw new IOException("The PDF page has unsupported coordinate dimensions; detail views were not created.");
    // Adjacent half-page views overlap by eight percent of the full page in
    // both directions, so notes near a quadrant boundary remain visible twice.
    var boxes=new[]{
     new PdfRectangle(left,bottom,right,top),
     new PdfRectangle(left,bottom+height*.46,left+width*.54,top),
     new PdfRectangle(left+width*.46,bottom+height*.46,right,top),
     new PdfRectangle(left,bottom,left+width*.54,bottom+height*.54),
     new PdfRectangle(left+width*.46,bottom,right,bottom+height*.54)
    };
    string[] labels={"full original page","upper left detail","upper right detail","lower left detail","lower right detail"};
    var builder=new PdfDocumentBuilder();
    var provenance=new StringBuilder("DETAIL VIEWS OF THE SAME SINGLE SOURCE PAGE. View 1 is the full original visible page. Views 2-5 overlap; they are enlargements for inspection, not additional music or new pages. Do not repeat notes seen in more than one view. Original attachment: ");
    provenance.Append(singlePage.Name??"unnamed PDF").Append(". PDF coordinates use the original bottom-left origin.");
    for(int i=0;i<boxes.Length;i++) {
     var box=boxes[i];
     if(box.Left<left||box.Bottom<bottom||box.Right>right||box.Top>top||box.Width<=0||box.Height<=0)
      throw new IOException("A PDF detail view would fall outside the original visible page; no cropped attachment was returned.");
     var copied=builder.AddPage(box.Width,box.Height);copied.PageSize=box;copied.CopyFrom(page);
     provenance.Append("\nView ").Append(i+1).Append(": ").Append(labels[i]).Append("; bounds ")
      .Append(box.Left.ToString("0.###",CultureInfo.InvariantCulture)).Append(", ")
      .Append(box.Bottom.ToString("0.###",CultureInfo.InvariantCulture)).Append(", ")
      .Append(box.Right.ToString("0.###",CultureInfo.InvariantCulture)).Append(", ")
      .Append(box.Top.ToString("0.###",CultureInfo.InvariantCulture)).Append('.');
    }
    byte[] built=builder.Build();
    using(var verified=PdfDocument.Open(built)){
     if(verified.NumberOfPages!=5)throw new IOException("The PDF writer did not preserve all five same-page views; the original is preserved.");
     for(int i=0;i<boxes.Length;i++){
      var actual=ReadBox(verified.GetPage(i+1).Dictionary,"MediaBox",null);var expected=boxes[i];
      if(!Near(actual.Left,expected.Left)||!Near(actual.Bottom,expected.Bottom)||!Near(actual.Right,expected.Right)||!Near(actual.Top,expected.Top))
       throw new IOException("The PDF writer did not preserve the requested detail crop coordinates; no misleading full-page duplicates were returned.");
     }
    }
    return new RepairAttachment{Name=Path.GetFileNameWithoutExtension(singlePage.Name??"Original page")+" - same-page detail views.pdf",Kind="document",MediaType="application/pdf",Data=Convert.ToBase64String(built),Text=provenance.ToString(),SourcePage=singlePage.SourcePage,SourcePageCount=singlePage.SourcePageCount,FirstMeasure=singlePage.FirstMeasure,LastMeasure=singlePage.LastMeasure,PageMeasureCount=singlePage.PageMeasureCount};
   }
  }
  static bool Finite(double value){return !Double.IsNaN(value)&&!Double.IsInfinity(value);}
  static bool Near(double a,double b){return Math.Abs(a-b)<.001;}
  static PdfRectangle ReadBox(DictionaryToken dictionary,string name,PdfRectangle? fallback){
   IToken token;
   if(!dictionary.Data.TryGetValue(name,out token)){
    if(fallback.HasValue)return fallback.Value;
    throw new IOException("Detail views require explicit source page coordinates; split this PDF into standalone pages first.");
   }
   var array=token as ArrayToken;
   if(array==null||array.Length!=4)throw new IOException("The PDF has unsupported "+name+" coordinates; no cropped views were returned.");
   var values=new double[4];
   for(int i=0;i<4;i++){
    var number=array.Data[i] as NumericToken;
    if(number==null||!Finite(number.Double))throw new IOException("The PDF has invalid "+name+" coordinates; no cropped views were returned.");
    values[i]=number.Double;
   }
   if(values[2]<=values[0]||values[3]<=values[1])throw new IOException("The PDF page has invalid or empty visible coordinates; detail views were not created.");
   return new PdfRectangle(values[0],values[1],values[2],values[3]);
  }
 }
}
