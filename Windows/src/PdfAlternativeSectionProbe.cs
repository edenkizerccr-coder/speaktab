using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using AccessibleGuitarTabReader;

// Original synthetic piece and an explicitly labelled alternative fingering.
// No downloaded notes, source PDF, model or network call is used.
internal static class PdfAlternativeSectionProbe
{
    private static void Require(bool pass,string message) { if(!pass)throw new Exception(message); }
    private static string MakePdf(bool ligature)
    {
        StringBuilder body=new StringBuilder("0.3 w\n");
        foreach(int bottom in new int[]{600,200})
        {
            for(int row=0;row<6;row++)
            {
                double y=bottom+row*7.5;
                body.Append("42 "+y.ToString(System.Globalization.CultureInfo.InvariantCulture)+" m 267 "+y.ToString(System.Globalization.CultureInfo.InvariantCulture)+" l S\n");
            }
            body.Append("42 "+bottom+" m 42 "+(bottom+37.5).ToString(System.Globalization.CultureInfo.InvariantCulture)+" l S\n");
            body.Append("267 "+bottom+" m 267 "+(bottom+37.5).ToString(System.Globalization.CultureInfo.InvariantCulture)+" l S\n");
        }
        body.Append("BT /F1 12 Tf 42 750 Td (Original study) Tj ET\n");
        body.Append("BT /F1 8 Tf 42 675 Td (14) Tj ET\n");
        body.Append("BT /F1 8 Tf 80 634.5 Td (3) Tj ET\n");
        body.Append("BT /F1 8 Tf 120 627 Td (5) Tj ET\n");
        body.Append("BT /F1 12 Tf 42 315 Td (alternate fingerings) Tj ET\n");
        body.Append("BT /F1 8 Tf 42 275 Td (14) Tj ET\n");
        body.Append("BT /F1 8 Tf 80 227 Td (8) Tj ET\n");
        body.Append("BT /F1 8 Tf 120 219.5 Td (9) Tj ET\n");
        string stream=body.ToString();
        if(ligature)stream=stream.Replace("alternate fingerings","alternate \\256ngerings");
        string path=Path.Combine(Path.GetTempPath(),"SpeakTab-Alternative-"+Guid.NewGuid().ToString("N")+".pdf");
        using(FileStream file=File.Create(path))
        {
            var offsets=new List<long>();
            Action<string> write=delegate(string s){byte[] bytes=Encoding.ASCII.GetBytes(s);file.Write(bytes,0,bytes.Length);};
            Action<int,string> obj=delegate(int id,string s){offsets.Add(file.Position);write(id+" 0 obj\n"+s+"\nendobj\n");};
            write("%PDF-1.4\n");
            obj(1,"<< /Type /Catalog /Pages 2 0 R >>");
            obj(2,"<< /Type /Pages /Kids [3 0 R] /Count 1 >>");
            obj(3,"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595.2 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>");
            obj(4,"<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");
            obj(5,"<< /Length "+Encoding.ASCII.GetByteCount(stream)+" >>\nstream\n"+stream+"endstream");
            long xref=file.Position;write("xref\n0 6\n0000000000 65535 f \n");
            foreach(long offset in offsets)write(offset.ToString("D10")+" 00000 n \n");
            write("trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n"+xref+"\n%%EOF\n");
        }
        return path;
    }
    private static bool Alternative(BeatStep step)
    {
        string text=(step.Section+" "+step.SpokenText+" "+step.Detail).ToLowerInvariant();
        return text.Contains("alternat")&&text.Contains("fingering");
    }
    public static int Main()
    {
        AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs args)
        {
            string name=new AssemblyName(args.Name).Name;
            Assembly loaded=AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a=>a.GetName().Name==name);
            if(loaded!=null)return loaded;
            using(Stream s=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+name+".dll"))
            {
                if(s==null)return null;byte[] b=new byte[s.Length];s.Read(b,0,b.Length);return Assembly.Load(b);
            }
        };
        foreach(bool ligature in new[]{false,true}){
        string path=MakePdf(ligature);
        try
        {
            BeatChart chart;string reason;
            Require(PdfPickingLoader.TryImport(path,out chart,out reason)==PdfPickingImportStatus.Imported,"Synthetic alternative fixture did not import: "+reason);
            Require(chart.Beats.Count==4,"Main and alternative string/fret groups were lost or extra groups invented.");
            Require(chart.Beats[0].Frets.SequenceEqual(new int[]{3,-1,-1,-1,-1,-1})&&chart.Beats[1].Frets.SequenceEqual(new int[]{-1,5,-1,-1,-1,-1}),"Main phrase fret groups changed.");
            Require(chart.Beats[2].Frets.SequenceEqual(new int[]{-1,8,-1,-1,-1,-1})&&chart.Beats[3].Frets.SequenceEqual(new int[]{-1,-1,9,-1,-1,-1}),"Alternative fret groups were discarded or reassigned.");
            Require(!Alternative(chart.Beats[0])&&!Alternative(chart.Beats[1]),"Alternative label leaked backwards into the main phrase.");
            Require(Alternative(chart.Beats[2])&&Alternative(chart.Beats[3]),"Explicit alternate fingerings block was presented as unlabelled main continuation.");
            Require(chart.Beats[2].SpokenText.Contains("bar 14"),"The alternative example lost its printed source measure number.");
            Console.WriteLine("PdfAlternativeSectionProbe passed: main phrase preserved and explicit alternative remains available with its identity.");
        }
        catch(Exception e){Console.WriteLine("FAIL: "+e.GetBaseException().Message);return 1;}
        finally{try{File.Delete(path);}catch(IOException){}}
        }
        return 0;
    }
}
