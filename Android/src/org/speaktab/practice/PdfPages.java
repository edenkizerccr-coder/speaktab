package org.speaktab.practice;
import android.graphics.*;import android.graphics.pdf.*;import android.os.ParcelFileDescriptor;import java.io.*;
/** Renders source pages locally for visual AI input; this is not note recognition. */
final class PdfPages implements RepairJob.PageSource {
 private final PdfRenderer renderer;
 PdfPages(File file)throws IOException{renderer=new PdfRenderer(ParcelFileDescriptor.open(file,ParcelFileDescriptor.MODE_READ_ONLY));if(renderer.getPageCount()>500){renderer.close();throw new IOException("This PDF exceeds500 pages. Use a smaller source or the website route.");}}
 public int count(){return renderer.getPageCount();}
 public byte[] page(int index)throws Exception{try(PdfRenderer.Page page=renderer.openPage(index)){double scale=2000.0/Math.max(page.getWidth(),page.getHeight());int width=Math.max(1,(int)Math.ceil(page.getWidth()*scale)),height=Math.max(1,(int)Math.ceil(page.getHeight()*scale));Bitmap bitmap=Bitmap.createBitmap(width,height,Bitmap.Config.ARGB_8888);try{bitmap.eraseColor(Color.WHITE);page.render(bitmap,null,null,PdfRenderer.Page.RENDER_MODE_FOR_DISPLAY);PdfDocument doc=new PdfDocument();try{PdfDocument.Page output=doc.startPage(new PdfDocument.PageInfo.Builder(width,height,1).create());output.getCanvas().drawBitmap(bitmap,0,0,null);doc.finishPage(output);ByteArrayOutputStream bytes=new ByteArrayOutputStream();doc.writeTo(bytes);return bytes.toByteArray();}finally{doc.close();}}finally{bitmap.recycle();}}}
 @Override public void close(){renderer.close();}
}
