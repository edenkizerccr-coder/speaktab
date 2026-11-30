using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class QuietDescriptionsProbe
{
    [DllImport("user32.dll",EntryPoint="PostMessageW")]static extern bool NativePostMessage(IntPtr handle,uint message,IntPtr wParam,IntPtr lParam);
 static bool PostMessage(IntPtr handle,uint message,IntPtr wParam,IntPtr lParam){if(message==0x100)ReaderProbeSetup.NeutralPostedKeyModifiers();return NativePostMessage(handle,message,wParam,lParam);}
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    static string folder;
    static object Get(object target,string name){return target.GetType().GetField(name,Flags).GetValue(target);}
    static void Set(object target,string name,object value){target.GetType().GetField(name,Flags).SetValue(target,value);}
    static object Call(object target,string name,params object[] args){return target.GetType().GetMethod(name,Flags).Invoke(target,args);}
    static void Check(bool okay,string message){if(!okay)throw new Exception(message);Console.WriteLine("PASS: "+message);}
    static int Count(string text,string value){return Regex.Matches(text,Regex.Escape(value),RegexOptions.IgnoreCase).Count;}
    static string Detail(ReaderForm reader,int index){Call(reader,"GoToGlobalPosition",index,false);Application.DoEvents();return ((TextBox)Get(reader,"detailBox")).Text;}
    static void Open(ReaderForm reader,string path){reader.OpenPath(path);var until=DateTime.UtcNow.AddSeconds(15);while((bool)Get(reader,"loadingFile")&&DateTime.UtcNow<until){Application.DoEvents();Thread.Sleep(10);}Check(!(bool)Get(reader,"loadingFile")&&String.Equals((string)Get(reader,"currentPath"),path,StringComparison.OrdinalIgnoreCase),"Real form finishes opening "+Path.GetFileName(path));}
    static void Style(ReaderForm reader,int style){Set(reader,"conciseReading",style==1);Set(reader,"compactReading",style==2);}
    static void Quiet(string text,string message){Check(!Regex.IsMatch(text,@"\bestimated\b",RegexOptions.IgnoreCase)&&Regex.Matches(text,@"(?im)^(?:Measure \d+(?:, (?:practice )?beat [^\r\n]+)?|Beat [^\r\n]+)\.").Count==1&&!Regex.IsMatch(text,@"\bBar \d+, beat ",RegexOptions.IgnoreCase)&&!text.Contains("Details:\r\n"),message);}
    static string Pitch(string pitch,int octave,int duration,string staff,string voice){return "<note><pitch><step>"+pitch+"</step><octave>"+octave+"</octave></pitch><duration>"+duration+"</duration><voice>"+voice+"</voice><staff>"+staff+"</staff></note>";}
    static string Rest(int duration,string staff,string voice){return "<note><rest/><duration>"+duration+"</duration><voice>"+voice+"</voice><staff>"+staff+"</staff></note>";}
    [STAThread] static int Main()
    {
        try{
            Application.EnableVisualStyles();folder=Path.GetFullPath("work/quiet-descriptions-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
            string path=Path.Combine(folder,"four-measures.txt");
            File.WriteAllText(path,"Quiet navigation fixture\ne|--0h2--|--1--|--2--|--3--|\nB|--0---|--1--|--2--|--3--|\nG|------|-----|-----|-----|\nD|------|-----|-----|-----|\nA|------|-----|-----|-----|\nE|------|-----|-----|-----|\n");
            using(var reader=ReaderProbeSetup.Create()){
                Set(reader,"practiceStorageOverride",folder);reader.Show();Open(reader,path);var tab=(TabDocument)Get(reader,"document");Check(tab.MeasureCount==4&&tab.Events.Count>=4,"Real text import spans four measures");
                for(int style=0;style<3;style++){
                    Style(reader,style);string first=Detail(reader,0);Quiet(first,"Text details have one quiet position header in style "+style);
                    Check(Count(first,style==2?"1-0":"String 1, fret 0")==1&&Count(first,style==2?"2-0":"String 2, fret 0")==1&&first.Contains("hammer on to fret 2"),"Each text string row and hammer-on target appears once in style "+style);
                    if(style==0)Check(!first.Contains("Technique help:")&&first.Contains("hammer on to fret 2"),"Full description retains the supplied technique without a repeated definition");
                    var list=(StableScoreList)Get(reader,"eventList");list.Focus();int crossed=0,priorMeasure=tab.Events[0].Measure;
                    for(int i=1;i<tab.Events.Count;i++){
                        PostMessage(list.Handle,0x100,new IntPtr((int)Keys.Right),IntPtr.Zero);PostMessage(list.Handle,0x101,new IntPtr((int)Keys.Right),IntPtr.Zero);Application.DoEvents();
                        var wait=System.Diagnostics.Stopwatch.StartNew();while((int)Call(reader,"SelectedGlobalIndex")!=i&&wait.ElapsedMilliseconds<1500){Application.DoEvents();Thread.Sleep(5);}
                        int selected=(int)Call(reader,"SelectedGlobalIndex");Check(selected==i&&list.Focused,"Native Right Arrow advances with score focus in style "+style+", position "+i+" (actual "+selected+", focused "+list.Focused+")");
                        string current=((TextBox)Get(reader,"detailBox")).Text;Quiet(current,"Repeated text navigation stays quiet in style "+style+", position "+i);
                        Check(!list.SelectedItem.ToString().Contains("estimated"),"Selected score row omits estimated in style "+style+", position "+i);
                        Check((string)Call(reader,"HandleVoiceCommand","read details")==current,"Spoken read-details route uses the same clean description");
                        if(tab.Events[i].Measure!=priorMeasure)crossed++;priorMeasure=tab.Events[i].Measure;
                    }
                    Check(crossed==3,"Native navigation crosses all three measure boundaries in style "+style);
                    File.WriteAllText(Path.Combine(folder,"text-style-"+style+".txt"),first);
                }
                string scorePath=Path.Combine(folder,"techniques.musicxml");
                string xml="<score-partwise><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>2</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes><direction><direction-type><words>Let the chord ring softly; repeat this phrase.</words></direction-type></direction><harmony><root><root-step>E</root-step></root><kind>minor</kind></harmony><note><pitch><step>E</step><octave>4</octave></pitch><duration>3</duration><tie type='start'/><notations><tied type='start'/><technical><string>1</string><fret>0</fret><hammer-on type='start'>H</hammer-on></technical></notations><lyric><text>Every printed word remains</text></lyric></note><note><chord/><pitch><step>B</step><octave>3</octave></pitch><duration>3</duration><notations><technical><string>2</string><fret>0</fret></technical><articulations><accent/></articulations></notations></note><note><pitch><step>E</step><octave>4</octave></pitch><duration>5</duration><tie type='stop'/><notations><tied type='stop'/><technical><string>1</string><fret>0</fret></technical></notations></note></measure><measure number='2'><note><rest/><duration>8</duration></note><barline><repeat direction='backward' times='2'/></barline></measure></part></score-partwise>";
                File.WriteAllText(scorePath,xml);Open(reader,scorePath);var score=(BeatChart)Get(reader,"beatChart");Check(score.Beats.Count>=3,"Structured fixture preserves its separate note, hold and rest positions");
                for(int style=0;style<3;style++){
                    Style(reader,style);string first=Detail(reader,0);Quiet(first,"Structured full/concise/compact detail has one position header in style "+style);
                    Check(Count(first,style==2?"1-0":"String 1, fret 0")==1&&Count(first,style==2?"2-0":"String 2, fret 0")==1,"Structured source string facts appear once in style "+style);
                    Check(first.Contains("measured length: 1.5 quarter-note beats")&&first.Contains("hammer-on (start)")&&first.Contains("tied")&&first.Contains("accent"),"Exact source durations, techniques and tie start survive style "+style);
                    Check(Count(first,"Every printed word remains")==1&&Count(first,"Let the chord ring softly; repeat this phrase.")==1&&Count(first,"Change to Em")==1,"Lyrics, complete written directions and chord appear once in style "+style);
                    string hold=Detail(reader,1);Check(!hold.Contains("String 1, fret 0")&&!hold.Contains("1-0")&&(int)Call(reader,"SelectedGlobalIndex")==score.Beats.Count-1,"Tied continuation does not repeat an attack or beat label; total duration is at the attack");
                    string rest=Detail(reader,score.Beats.Count-1);File.WriteAllText(Path.Combine(folder,"score-observed-"+style+".txt"),first+"\r\n\r\n"+hold+"\r\n\r\n"+rest);Check(Regex.IsMatch(rest,@"\bRest\b",RegexOptions.IgnoreCase)&&rest.IndexOf("repeat",StringComparison.OrdinalIgnoreCase)>=0,"Written rest and repeat remain in style "+style);
                    File.WriteAllText(Path.Combine(folder,"score-style-"+style+".txt"),first+"\r\n\r\n"+hold+"\r\n\r\n"+rest);
                }
                // This is a real form displaying imported-model PDF data, not a
                // formatting-only helper call. It exercises the PDF label path
                // and source technique amounts that some loaders retain as text.
                var pdf=new BeatChart{Title="PDF fixture",TimingIsInferred=true,PdfReadPages=1,PdfTotalPages=1};
                for(int i=0;i<4;i++)pdf.Beats.Add(new BeatStep{Bar=i/2+1,Beat=i%2+1,Frets=new[]{5,8,-1,-1,-1,-1},SpokenText="Page 1, staff 1, bar "+(i/2+1)+", picking position "+(i+1)+": Written notes: string 1 fret 5, slide to fret 7 and string 2 fret 8, bend a full tone.",Detail="Page 1, staff 1, bar "+(i/2+1)+", picking position "+(i+1)+": Written notes: string 1 fret 5, slide to fret 7 and string 2 fret 8, bend a full tone. Written instruction: release gently; let ring.",LyricText="A complete lyric line",LyricCue="A complete"});
                Call(reader,"DisplayBeatChart",pdf,Path.Combine(folder,"fixture.pdf"),false);
                for(int style=0;style<3;style++){
                    Style(reader,style);foreach(int i in new[]{0,1,2,3,0}){
                        string detail=Detail(reader,i);Quiet(detail,"PDF navigation has one quiet header in style "+style+", position "+i);
                        Check(Count(detail,style==2?"1-5":"String 1, fret 5")==1&&Count(detail,style==2?"2-8":"String 2, fret 8")==1&&Count(detail,"slide to fret 7")==1&&Count(detail,"bend a full tone")==1,"PDF fret, slide target and bend amount occur once in style "+style);
                        Check(Count(detail,"release gently; let ring.")==1&&Count(detail,"A complete lyric line")==1,"PDF full instruction and lyric line remain once");
                    }
                    File.WriteAllText(Path.Combine(folder,"pdf-style-"+style+".txt"),Detail(reader,0));
                }
                var namedPdf=new BeatChart{Title="Named altered-tuning strings",TimingIsInferred=true,PdfReadPages=1,PdfTotalPages=1,OpenMidiNotes=new[]{62,57,54,50,45,38},TuningIsSupplied=true};
                var namedStep=new BeatStep{Bar=1,Beat=1,Frets=new[]{5,8,6,0,0,0}};namedPdf.Beats.Add(namedStep);
                foreach(string pitchLabel in new[]{"F sharp","F#","G flat"}){
                    namedStep.Detail="Page 1, staff 1, bar 1, picking position 1: Written notes: D string 1 fret 9 and A string 2 fret 8 and "+pitchLabel+" string 3 fret 6 and D string 4 open and A string 5 open and D string 6 open. Written instruction: let this voicing ring.";namedStep.SpokenText=namedStep.Detail;
                    Call(reader,"DisplayBeatChart",namedPdf,Path.Combine(folder,"named-strings.pdf"),false);
                    for(int style=0;style<3;style++){
                        Style(reader,style);string named=Detail(reader,0);Quiet(named,"Named PDF strings keep one header in style "+style);
                        Check(Count(named,style==2?"1-9":"String 1, fret 9")==1&&!named.Contains(style==2?"1-5":"String 1, fret 5"),"Supplied corrected fret is not followed by the stale typed fret");
                        string musicOnly=named.Replace((string)Call(reader,"OpeningScoreSignatures"),String.Empty);
                        Check(Count(musicOnly,pitchLabel)==1&&Count(named,style==2?"3-6":"String 3, fret 6")==1&&!named.Contains("written note "+pitchLabel),"Spoken or symbolic altered string label is retained once as a string label: "+pitchLabel);
                        Check(namedPdf.OpenMidiNotes.SequenceEqual(new[]{62,57,54,50,45,38}),"Description does not change the supplied altered tuning");
                        File.WriteAllText(Path.Combine(folder,"named-pdf-"+pitchLabel.Replace(" ","-").Replace("#","sharp")+"-style-"+style+".txt"),named);
                    }
                }
                string pianoPath=Path.Combine(folder,"piano.musicxml");
                string piano="<score-partwise><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list><part id='P1'><measure number='1'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time><staves>2</staves><clef number='1'><sign>G</sign><line>2</line></clef><clef number='2'><sign>F</sign><line>4</line></clef></attributes>"+Pitch("C",5,1,"1","1")+Pitch("D",5,1,"1","1")+Pitch("E",5,1,"1","1")+Rest(1,"1","1")+"<backup><duration>4</duration></backup>"+Pitch("C",3,2,"2","5")+Rest(1,"2","5")+Pitch("G",2,1,"2","5")+"</measure></part></score-partwise>";
                File.WriteAllText(pianoPath,piano);Open(reader,pianoPath);
                for(int style=0;style<3;style++){
                    Style(reader,style);string first=Detail(reader,0);Quiet(first,"Piano full/concise/compact description has one header in style "+style);
                    Check(Count(first,"Staff 1")<=1&&Count(first,"Staff 2")<=1&&((BeatChart)Get(reader,"beatChart")).Beats[0].PlaybackNotes.Select(n=>n.SourceStaff).Distinct().Count()==2&&Count(first,"C5")==1&&Count(first,"C3")==1&&first.Contains("measured length: 2 quarter-note beats"),"Piano note facts remain once, with no repeated staff introductions in style "+style);
                    Check(!first.Contains("Together.")&&((BeatChart)Get(reader,"beatChart")).Beats[0].PlaybackNotes.Count==2&&!Regex.IsMatch(first,@"\b(?:right|left) hand\b",RegexOptions.IgnoreCase),"Source coordination remains without assigning hands");
                    string hold=Detail(reader,1);Check(Count(hold,"Hold C3")==0&&((BeatChart)Get(reader,"beatChart")).Beats[0].PlaybackNotes.Any(n=>n.Midi==48&&n.Duration==2),"Ongoing lower-staff hold is not repeated at another staff attack; original duration retained in style "+style);
                    string rest=Detail(reader,2);Check(Count(rest,"written rest, measured length: 1 quarter-note beat")==1&&!rest.Contains("Rest lasting 1 quarter-note beat"),"Voice-specific piano rest replaces duplicate generic rest in style "+style);
                    File.WriteAllText(Path.Combine(folder,"piano-style-"+style+".txt"),first+"\r\n\r\n"+hold+"\r\n\r\n"+rest);
                }
                Check(File.ReadAllText(path).Contains("0h2")&&File.ReadAllText(scorePath)==xml&&File.ReadAllText(pianoPath)==piano,"Navigation styles leave original files unchanged");
            }
            Console.WriteLine("Quiet description checks passed. Evidence: "+folder+". Physical screen-reader speech remains a separate user check.");return 0;
        }catch(Exception error){Console.Error.WriteLine(error.GetBaseException());return 1;}
    }
}


