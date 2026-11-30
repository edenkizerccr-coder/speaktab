using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using AccessibleGuitarTabReader;

internal static class LessonReferenceProbe
{
    private static void Check(bool condition,string description){if(!condition)throw new Exception(description);Console.WriteLine("PASS: "+description);}
    private static string Hash(string path){using(var sha=SHA256.Create())return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path)));}
    [STAThread] private static int Main()
    {
        try
        {
            string folder=Path.GetFullPath(Path.Combine("work","lesson-reference-probe-"+Guid.NewGuid().ToString("N")));Directory.CreateDirectory(folder);
            string tab=Path.Combine(folder,"alternate.txt");
            File.WriteAllText(tab,"Alternate test\r\ne|--0--x--|\r\nB|--------|\r\nG|--------|\r\nD|--------|\r\nA|--------|\r\nE|--------|\r\n",Encoding.UTF8);
            string before=Hash(tab);
            var reference=LessonReference.LoadAsync(tab,CancellationToken.None).GetAwaiter().GetResult();
            string context=reference.ReadContext();
            Check(reference.Label=="alternate.txt","Reference label contains the selected filename");
            Check(context.Contains("muted") && context.Contains("String 1"),"Written muted string is preserved alongside pitched tab notes");
            Check(context.Contains("exact rhythm") || context.Contains("Exact timestamp"),"Tab timing uncertainty is explicit");
            Check(Hash(tab)==before && Directory.GetFiles(folder).Length==1,"Loading a reference leaves source unchanged and creates no exported reading");
            string xml=Path.Combine(folder,"score.musicxml");
            File.WriteAllText(xml,"<score-partwise version='4.0'><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes><note><pitch><step>E</step><octave>4</octave></pitch><duration>1</duration><notations><technical><string>1</string><fret>0</fret></technical></notations></note></measure><measure number='2'><note><rest/><duration>4</duration></note></measure></part></score-partwise>",Encoding.UTF8);
            string xmlBefore=Hash(xml);
            var score=LessonReference.LoadAsync(xml,CancellationToken.None).GetAwaiter().GetResult();
            string rest=score.ReadContext(2,2,60000);
            Check(rest.IndexOf("rest",StringComparison.OrdinalIgnoreCase)>=0 && rest.Contains("measure 2"),"Alternate score context preserves explicit rests");
            Check(!rest.Contains("Reference position 1,"),"Targeted measure context excludes other measure positions");
            Check(Hash(xml)==xmlBefore && Directory.GetFiles(folder).Length==2,"Score reference loading is read-only and does not auto-export");
            string raw=Path.Combine(folder,"notes.txt");File.WriteAllText(raw,String.Join(" ",Enumerable.Repeat("Reference sentence without musical notation.",150).ToArray()));
            var rawReference=LessonReference.LoadAsync(raw,CancellationToken.None).GetAwaiter().GetResult();
            string bounded=rawReference.ReadContext(1024);
            Check(bounded.Length<=1024 && bounded.Contains("TRUNCATED"),"Context limit is enforced with an explicit omission marker");
            using(var cancelled=new CancellationTokenSource())
            {
                cancelled.Cancel();bool threw=false;try{LessonReference.LoadAsync(tab,cancelled.Token).GetAwaiter().GetResult();}catch(OperationCanceledException){threw=true;}
                Check(threw,"Cancelled reference loads cannot publish a snapshot");
            }
            Console.WriteLine("Alternate lesson reference checks passed. No network, microphone, active reader, or original song files were used.");return 0;
        }
        catch(Exception exception){Console.WriteLine("FAIL: "+exception.GetBaseException());return 1;}
    }
}
