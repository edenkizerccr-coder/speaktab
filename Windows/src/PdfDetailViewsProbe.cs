using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Tokens;
using UglyToad.PdfPig.Writer;
using AccessibleGuitarTabReader;

class PdfDetailViewsProbe {
 static void Check(bool value,string message){if(!value)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static bool Near(double a,double b){return Math.Abs(a-b)<.001;}
 static PdfRectangle Bounds(Page page){
  var box=(ArrayToken)page.Dictionary.Data["MediaBox"];
  return new PdfRectangle(((NumericToken)box.Data[0]).Double,((NumericToken)box.Data[1]).Double,((NumericToken)box.Data[2]).Double,((NumericToken)box.Data[3]).Double);
 }
 static RepairAttachment Attachment(byte[] bytes){return new RepairAttachment{Name="Synthetic original page.pdf",Kind="document",MediaType="application/pdf",Data=Convert.ToBase64String(bytes),Text="Original companion text",SourcePage=9,SourcePageCount=20};}
 static byte[] Fixture(bool multiple=false,bool rotated=false){
  var builder=new PdfDocumentBuilder();var font=builder.AddStandard14Font(Standard14Font.Helvetica);
  var page=builder.AddPage(600,800);page.PageSize=new PdfRectangle(50,100,650,900);
  page.AddText("TOP LEFT",14,new PdfPoint(80,820),font);page.AddText("TOP RIGHT",14,new PdfPoint(450,820),font);
  page.AddText("BOTTOM LEFT",14,new PdfPoint(80,150),font);page.AddText("BOTTOM RIGHT",14,new PdfPoint(440,150),font);
  page.DrawRectangle(new PdfPoint(100,200),500,600,2,false);
  page.DrawLine(new PdfPoint(50,500),new PdfPoint(650,500),2);
  if(rotated)page.SetRotation(new PageRotationDegrees(90));
  if(multiple)builder.AddPage(600,800).AddText("OTHER SOURCE PAGE",12,new PdfPoint(20,700),font);
  return builder.Build();
 }
 static void Reject(RepairAttachment attachment,string expected,string description){
  try{PdfDetailViews.Create(attachment);throw new Exception("Unexpectedly accepted: "+description);}
  catch(Exception ex){if(ex.Message.StartsWith("Unexpectedly accepted:"))throw;Check(ex.Message.IndexOf(expected,StringComparison.OrdinalIgnoreCase)>=0,description);}
 }
 static int Main(){try{
  AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs args){
   using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(args.Name).Name+".dll")){
    if(stream==null)return null;var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);
   }
  };
  return Run();
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
 static int Run(){
  string folder=Path.GetFullPath("work/pdf-detail-views-probe-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
  byte[] original=Fixture();byte[] before=(byte[])original.Clone();var source=Attachment(original);string sourceData=source.Data;
  var views=PdfDetailViews.Create(source);byte[] output=Convert.FromBase64String(views.Data);
  File.WriteAllBytes(Path.Combine(folder,"original-vector.pdf"),original);File.WriteAllBytes(Path.Combine(folder,"detail-vector.pdf"),output);
  Check(original.SequenceEqual(before)&&source.Data==sourceData&&source.Name=="Synthetic original page.pdf"&&source.Text=="Original companion text",
   "Detail creation preserves original PDF bytes and attachment fields unchanged");
  Check(views.Kind=="document"&&views.MediaType=="application/pdf"&&views.Name.Contains("same-page detail views")&&views.Text.Contains("SAME SINGLE SOURCE PAGE")&&views.Text.Contains("Do not repeat notes")&&views.Text.Contains("View 1: full original page")&&views.Text.Contains("View 5: lower right detail")&&views.SourcePage==9&&views.SourcePageCount==20,
   "Returned attachment identifies all five views as overlapping views of the same source page");
  using(var input=PdfDocument.Open(original))using(var result=PdfDocument.Open(output)){
   Check(input.NumberOfPages==1&&result.NumberOfPages==5,"Exactly one source page produces one full view followed by four details");
   double[,] boxes={{50,100,650,900},{50,468,374,900},{326,468,650,900},{50,100,374,532},{326,100,650,532}};
   int operations=input.GetPage(1).Operations.Count;
   for(int i=0;i<5;i++){
    var page=result.GetPage(i+1);var box=Bounds(page);
    Check(Near(box.Left,boxes[i,0])&&Near(box.Bottom,boxes[i,1])&&Near(box.Right,boxes[i,2])&&Near(box.Top,boxes[i,3]),
     "Actual bundled writer retains correct original-coordinate MediaBox for view"+(i+1));
    Check(box.Left>=50&&box.Bottom>=100&&box.Right<=650&&box.Top<=900&&page.Rotation.Value==0,
     "View"+(i+1)+" remains inside the source visible bounds without rotation");
    Check(page.Text.Contains("TOP LEFT")&&page.Text.Contains("BOTTOM RIGHT")&&page.Operations.Count>=operations,
     "View"+(i+1)+" preserves original text and vector content resources rather than synthesizing notes");
   }
   var left=Bounds(result.GetPage(2));var right=Bounds(result.GetPage(3));var lower=Bounds(result.GetPage(4));
   Check(Near(left.Right-right.Left,600*.08)&&Near(lower.Top-left.Bottom,800*.08),
    "Adjacent detail quadrants overlap by eight percent of full source width and height");
  }
  string rasterPath=Path.GetFullPath("fixtures/original-jpeg-image-only.pdf");
  byte[] raster=File.ReadAllBytes(rasterPath);var rasterViews=PdfDetailViews.Create(Attachment(raster));
  File.WriteAllBytes(Path.Combine(folder,"original-raster.pdf"),raster);File.WriteAllBytes(Path.Combine(folder,"detail-raster.pdf"),Convert.FromBase64String(rasterViews.Data));
  using(var rasterOriginal=PdfDocument.Open(raster))using(var rasterResult=PdfDocument.Open(Convert.FromBase64String(rasterViews.Data))){
   int count=rasterOriginal.GetPage(1).NumberOfImages;
   Check(count>0&&rasterResult.NumberOfPages==5&&Enumerable.Range(1,5).All(n=>rasterResult.GetPage(n).NumberOfImages==count),
    "All five views preserve the original image objects with no OCR or raster resampling");
  }
  Check(raster.SequenceEqual(File.ReadAllBytes(rasterPath)),"The existing original JPEG PDF fixture is unchanged");
  Reject(Attachment(Fixture(true)),"exactly one","A multi-page input is rejected clearly instead of cropping an arbitrary source page");
  Reject(Attachment(Fixture(false,true)),"rotated","An unsupported rotated source page is rejected clearly");
  Reject(new RepairAttachment{Kind="image",MediaType="image/png",Data=sourceData},"one PDF page","A non-PDF attachment is rejected");
  Reject(new RepairAttachment{Kind="document",MediaType="application/pdf",Data="not base64"},"base64","Invalid attachment encoding is rejected clearly");
  Console.WriteLine("Render-check artifacts: "+folder);
  return 0;
 }
}
