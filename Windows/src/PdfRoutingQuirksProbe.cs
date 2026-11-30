using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using AccessibleGuitarTabReader;
internal static class PdfRoutingQuirksProbe
{
    static void Check(bool ok,string message){if(!ok)throw new Exception(message);Console.WriteLine("PASS: "+message);}
    static IEnumerable<Control> All(Control c){foreach(Control child in c.Controls){yield return child;foreach(Control nested in All(child))yield return nested;}}
    static string Root(){var d=new DirectoryInfo(Environment.CurrentDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"work","PdfExpansion1071-27")))d=d.Parent;if(d==null)throw new DirectoryNotFoundException("PDF expansion corpus absent");return d.FullName;}
    [STAThread] static int Main(){try{
        AppDomain.CurrentDomain.AssemblyResolve+=delegate(object s,ResolveEventArgs e){using(var stream=typeof(ReaderForm).Assembly.GetManifestResourceStream("Embedded."+new AssemblyName(e.Name).Name+".dll")){if(stream==null)return null;var bytes=new byte[stream.Length];stream.Read(bytes,0,bytes.Length);return Assembly.Load(bytes);}};
        string corpus=Path.Combine(Root(),"work","PdfExpansion1071-27");
        string path=Path.Combine(corpus,"Originals","MoreUkulele01","Original.pdf");byte[] before=File.ReadAllBytes(path);
        BeatChart c;string error;Check(PdfPickingLoader.TryImport(path,out c,out error)==PdfPickingImportStatus.Imported&&c.TimingIsInferred,"Bracketed chord sheet uses chord/lyric recovery, not false six-string tab");
        Check(c.PdfTotalPages==2&&c.PdfReadPages==2,"Both full original PDF pages contribute readable music");
        var expected=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(File.ReadAllText(Path.Combine(corpus,"ChordSequenceCheck.json")));
        string[] sequence=((System.Collections.IEnumerable)expected["expected"]).Cast<object>().Select(x=>x.ToString()).ToArray();
        Check(sequence.Length==200&&c.Beats.Where(b=>b.Beat==1).Select(b=>b.ChordName).SequenceEqual(sequence),"All 200 printed chord markers match independent extraction, including superscripts and angle brackets");
        Check(c.Beats.Any(b=>b.LyricText.Contains("Nothing really"))&&c.Beats.Any(b=>b.LyricText.Contains("wind")),"Final-page lyrics retained through the ending");
        var reopened=SavedReadingStore.Decode(SavedReadingStore.Encode("Full chord reading",new SavedReadingData{Chart=c,SourceText=c.SourceText,SourceExtension=".pdf"})).Chart;
        for(int i=0;i<c.Beats.Count;i++)if(reopened.Beats[i].LyricText!=c.Beats[i].LyricText){Console.WriteLine("Lyric newline diagnostic: "+new JavaScriptSerializer().Serialize(new{original=c.Beats[i].LyricText,reopened=reopened.Beats[i].LyricText}));break;}
        Check(reopened.Beats.Select(b=>b.ChordName+"|"+(b.LyricText??"").Replace("\r\n","\n")).SequenceEqual(c.Beats.Select(b=>b.ChordName+"|"+(b.LyricText??"").Replace("\r\n","\n"))),"Save/reopen retains every recovered chord and lyric after standard XML newline normalization");
        Check(before.SequenceEqual(File.ReadAllBytes(path)),"Original PDF unchanged");
        string drums=Path.Combine(corpus,"Originals","MoreDrums01","Original.pdf"),text;
        Check(PdfTextLoader.TryExtract(drums,out text,out error),"All-page percussion text extraction completes");
        Check(!ChordFileLoader.TryParse(text,out c,out error)&&error.Contains("rehearsal"),"Legacy percussion glyphs and dynamics cannot become false F chords");
        string temp=Path.Combine(Path.GetTempPath(),"SheetVerse27-"+Guid.NewGuid().ToString("N")+".musicxml");
        string one="<score-partwise><part-list><score-part id='V'><part-name>Voice</part-name></score-part></part-list><part id='V'><measure number='1'><note><pitch><step>C</step><octave>4</octave></pitch><duration>1</duration><lyric number='1'><text>Hello</text></lyric></note></measure></part></score-partwise>";
        File.WriteAllText(temp,one);var sheet=SheetScore.Read(temp);
        Check(sheet.Notes[0].Description.Contains("lyric Hello")&&!sheet.Notes[0].Description.Contains("verse")&&!sheet.Notes[0].Context.Contains("Verse 1"),"Recognition window suppresses the sole verse label in rows and details");
        Check(File.ReadAllText(temp)==one,"Single-verse presentation leaves source metadata intact");
        File.WriteAllText(temp,one.Replace("</note>","<lyric number='2'><text>Goodbye</text></lyric></note>"));sheet=SheetScore.Read(temp);
        Check(sheet.Notes[0].Description.Contains("verse 1: Hello")&&sheet.Notes[0].Description.Contains("verse 2: Goodbye"),"Multiple written verses remain distinguishable and complete");
        using(var form=new SheetMusicReaderForm()){
            Check(All(form).OfType<Button>().Any(b=>b.Text=="Fix reading with AI in SpeakTab")&&All(form).OfType<Button>().Any(b=>b.Text=="Use ChatGPT website instead"),"Recognition offers a recommended help action and separate alternatives");
            var flags=BindingFlags.NonPublic|BindingFlags.Instance;typeof(SheetMusicReaderForm).GetField("scorePath",flags).SetValue(form,"previous-score.mxl");
            var loading=form.LoadScoreAsync(temp+"-missing.musicxml");var until=DateTime.UtcNow.AddSeconds(30);
            while(!loading.IsCompleted&&DateTime.UtcNow<until){Application.DoEvents();System.Threading.Thread.Sleep(10);}
            Check(loading.IsCompleted,"Failed source finishes without a blocking prompt");loading.GetAwaiter().GetResult();
            typeof(SheetMusicReaderForm).GetMethod("PrepareConnectedCorrection",flags).Invoke(form,null);
            Check(form.RemediationRecognizedPath==null&&form.RemediationWarnings.Contains("could not open"),"Failed new source never attaches the previous score and carries its failure into help");
        }
        return 0;
    }catch(Exception e){Console.WriteLine(e.GetBaseException());return 1;}}
}
