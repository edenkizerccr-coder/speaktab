using System;using System.Linq;using System.IO;using System.Text;using System.Threading;using System.Threading.Tasks;using AccessibleGuitarTabReader;
class TimingPrecisionProbe {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static string Note(int duration,string voice="1"){return "<note><pitch><step>C</step><octave>4</octave></pitch><duration>"+duration+"</duration><voice>"+voice+"</voice></note>";}
 static string Score(int divisions,int beats,string content){return "<score-partwise><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>"+divisions+"</divisions><time><beats>"+beats+"</beats><beat-type>4</beat-type></time></attributes>"+content+"</measure></part></score-partwise>";}
 static string Tuplets(int count,int divisions,int beats,int backup){return Score(divisions,beats,String.Concat(Enumerable.Range(0,count).Select(i=>Note(1)))+"<backup><duration>"+backup+"</duration></backup>"+Note(divisions*beats,"2"));}
 static string Reply(string xml){return InAppRemediation.Json().Serialize(new{summary="Synthetic triplet fixture",coverage="Requested measure",coverage_status="complete",missing_ranges="",page_kind="music",source_notation="staff",warnings="",reading_text="Synthetic fixture",format="musicxml",content=xml});}
 [STAThread]static int Main(string[] args){try{
  string triplets=Tuplets(12,3,4,12);
  if(args.Length>0&&args[0]=="--old"){
   string actual=PdfRepairValidation.Check(triplets,1,1);Console.WriteLine("Installed-check behavior: "+actual);
   Check(actual.Contains("moves before its own beginning"),"The old validator reproduces the false rejection on exact triplet arithmetic");return 0;
  }
  Check(PdfRepairValidation.Check(triplets,1,1)=="","Twelve exact thirds followed by a whole-bar backup retain a valid zero origin");
  Check(PdfRepairValidation.Check(Tuplets(7,7,1,7),1,1)=="","Sevenths also tolerate only arithmetic rounding at the zero origin");
  Check(PdfRepairValidation.Check(Tuplets(12,3,4,13),1,1).Contains("before its own beginning"),"A real one-third-beat backward overrun is still rejected");
  Check(PdfRepairValidation.Check(Score(1000000,4,Note(4000000)+"<backup><duration>4000001</duration></backup>"+Note(4000000,"2")),1,1).Contains("before its own beginning"),"A genuine one-millionth-beat overrun is still rejected");
  Check(PdfRepairValidation.Check(Tuplets(13,3,4,12),1,1).Contains("written meter"),"An overfilled triplet bar is still rejected");
  Check(PdfRepairValidation.Check(triplets,2,2).Contains("measure label"),"The requested source range is still checked");
  string folder=Path.Combine(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT")??Path.GetTempPath(),"TimingPrecision-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
  var scope=new RepairAttachment{Name="Synthetic.pdf",SourcePage=1,SourcePageCount=1,FirstMeasure=1,LastMeasure=1,PageMeasureCount=1};int calls=0;
  var result=VisualPdfRepair.RunAsync(new[]{scope},"Recover the requested measure",(a,q,t)=>{calls++;return Task.FromResult(Reply(triplets));},null,folder,CancellationToken.None).GetAwaiter().GetResult();
  Check(result.CanApply&&calls==1,"A valid triplet passage completes after one simulated reply without correction or detail resends");
  Console.WriteLine("Timing precision and simulated single-passage checks passed; no live provider requests.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
