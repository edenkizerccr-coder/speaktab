using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using AccessibleGuitarTabReader;

// Original synthetic staff drawings only; no downloaded score is a fixture.
internal static class PdfTabGeometryProbe
{
    private static string N(double n) { return n.ToString("0.###", CultureInfo.InvariantCulture); }
    private static void Require(bool pass, string message) { if (!pass) throw new Exception(message); }

    private static string MakePdf(double scale, bool fragmented, bool fiveLineOnly, bool ledgerMarks = false, int stringCount = 6)
    {
        StringBuilder drawing = new StringBuilder("0.3 w\n");
        foreach (double bottom in new double[] {45, 650})
        {
            int lines = fiveLineOnly ? 5 : stringCount;
            for (int row=0; row<lines; row++)
            {
                double y = (bottom + row*7.5)*scale;
                if (fragmented)
                {
                    for(double x=42; x<267; x+=5.5)
                        drawing.Append(N(x*scale)+" "+N(y)+" m "+N(Math.Min(x+5,267)*scale)+" "+N(y)+" l S\n");
                }
                else drawing.Append(N(42*scale)+" "+N(y)+" m "+N(267*scale)+" "+N(y)+" l S\n");
            }
            if(ledgerMarks)
            {
                // A sixth row made from disjoint ledger/beam marks. Duplicate
                // drawing paths inflate a naive length sum above the staff
                // threshold while genuine covered width remains below half.
                double y=(bottom-7.5)*scale;
                for(double x=42;x<267;x+=10)
                    for(int duplicate=0;duplicate<3;duplicate++)
                        drawing.Append(N(x*scale)+" "+N(y)+" m "+N(Math.Min(x+5,267)*scale)+" "+N(y)+" l S\n");
            }
        }
        string path = Path.Combine(Path.GetTempPath(),"SpeakTab-Geometry-"+Guid.NewGuid().ToString("N")+".pdf");
        string stream=drawing.ToString();
        using(FileStream file=File.Create(path))
        {
            var offsets=new List<long>();
            Action<string> write=delegate(string s){byte[] bytes=Encoding.ASCII.GetBytes(s);file.Write(bytes,0,bytes.Length);};
            Action<int,string> obj=delegate(int id,string body){offsets.Add(file.Position);write(id+" 0 obj\n"+body+"\nendobj\n");};
            write("%PDF-1.4\n");
            obj(1,"<< /Type /Catalog /Pages 2 0 R >>");
            obj(2,"<< /Type /Pages /Kids [3 0 R] /Count 1 >>");
            obj(3,"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 "+N(595.2*scale)+" "+N(842*scale)+"] /Resources << >> /Contents 4 0 R >>");
            obj(4,"<< /Length "+Encoding.ASCII.GetByteCount(stream)+" >>\nstream\n"+stream+"endstream");
            long xref=file.Position;write("xref\n0 5\n0000000000 65535 f \n");
            foreach(long offset in offsets)write(offset.ToString("D10")+" 00000 n \n");
            write("trailer\n<< /Size 5 /Root 1 0 R >>\nstartxref\n"+xref+"\n%%EOF\n");
        }
        return path;
    }

    private static int FindSystems(string path, int expectedStrings = 0)
    {
        Assembly app=typeof(ReaderForm).Assembly;
        Type pdf=Type.GetType("UglyToad.PdfPig.PdfDocument, UglyToad.PdfPig",true);
        MethodInfo open=pdf.GetMethods().First(m=>m.Name=="Open" && m.GetParameters().Length==2 && m.GetParameters()[0].ParameterType==typeof(string));
        object document=open.Invoke(null,new object[]{path,null});
        try
        {
            MethodInfo getPage=pdf.GetMethods().First(m=>m.Name=="GetPage" && !m.IsGenericMethod && m.GetParameters().Length==1 && m.GetParameters()[0].ParameterType==typeof(int));
            object page=getPage.Invoke(document,new object[]{1});
            var systems=(ICollection)typeof(PdfPickingLoader).GetMethod("FindTabSystems",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{page});
            if(expectedStrings>0)foreach(object system in systems)Require(((double[])system.GetType().GetField("StringYs").GetValue(system)).Length==expectedStrings,"PDF string group was clipped or padded");
            return systems.Count;
        }
        finally { ((IDisposable)document).Dispose(); }
    }

    public static int Main()
    {
        AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs args)
        {
            string requested=new AssemblyName(args.Name).Name;
            Assembly existing=AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a=>a.GetName().Name==requested);
            if(existing!=null)return existing;
            using(Stream resource=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(args.Name).Name+".dll"))
            {
                if(resource==null)return null;byte[] bytes=new byte[resource.Length];resource.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);
            }
        };
        var paths=new List<string>();
        try
        {
            foreach(double scale in new double[]{1,2})
            {
                string shortSystem=MakePdf(scale,false,false);paths.Add(shortSystem);
                Require(FindSystems(shortSystem)==2,"Short continuation and bottom-margin TAB systems were missed at scale "+scale);
                string splitSystem=MakePdf(scale,true,false);paths.Add(splitSystem);
                Require(FindSystems(splitSystem)==2,"Fragmented TAB rows were missed at scale "+scale);
                string notation=MakePdf(scale,false,true);paths.Add(notation);
                Require(FindSystems(notation)==0,"Five-line notation became six-string TAB at scale "+scale);
                string ledger=MakePdf(scale,false,true,true);paths.Add(ledger);
                Require(FindSystems(ledger)==0,"Notation plus repeated ledger/beam fragments became six-string TAB at scale "+scale);
                foreach(int count in new[]{2,3,4,7,8,12}){
                    string varied=MakePdf(scale,false,false,false,count);paths.Add(varied);
                    Require(FindSystems(varied,count)==2,"Complete "+count+"-string PDF systems were not retained at scale "+scale);
                }
            }
            Console.WriteLine("PdfTabGeometryProbe passed: short systems, low margins, fragmented rows, double scale, five-line and ledger/beam rejection.");
            return 0;
        }
        catch(Exception e) { Console.WriteLine("FAIL: "+e.GetBaseException().Message);return 1; }
        finally { foreach(string path in paths)try{File.Delete(path);}catch(IOException){} }
    }
}
