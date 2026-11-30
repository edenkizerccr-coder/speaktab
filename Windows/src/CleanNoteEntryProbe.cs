using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using AccessibleGuitarTabReader;

class CleanNoteEntryProbe
{
    private static void Check(bool ok,string message)
    {
        if (!ok) throw new Exception(message);
        Console.WriteLine("PASS "+message);
    }

    private static bool Rejects(Action action)
    {
        try { action(); return false; }
        catch (Exception error) {
            var cause=error.GetBaseException();
            return cause is InvalidOperationException||cause is IOException||cause is InvalidDataException;
        }
    }

    private static void CheckEntry()
    {
        var score=new ComposerDocument();
        var cursor=new ComposerContext {PartId=score.Parts[0].Id,Measure=1,Beat=1,Staff=1,Voice=1,Duration="quarter"};
        var proposal=ComposerLanguage.Local(score,cursor,"quick m1 b1 c4q e4e re g4h");
        var applied=ScoreComposer.Apply(score,proposal);
        Check(applied.Events.Select(e=>e.Beat).SequenceEqual(new decimal[]{1,2,2.5m,3})
            && applied.Events.Select(e=>e.Duration).SequenceEqual(new[]{"quarter","eighth","eighth","half"})
            && applied.Events[2].Rest,"Quick notes and a rest use their own durations and advance correctly");
        var chords=ScoreComposer.Apply(score,ComposerLanguage.Local(score,cursor,"quick b4q C4+E4+G4q."));
        Check(chords.Events[0].Pitches.Single().Name.ToUpperInvariant()=="B4" && chords.Events[1].Pitches.Count==3
            && chords.Events[1].Duration=="dotted quarter","Lowercase B, a chord, and a dotted length are unambiguous");
        var boundary=ScoreComposer.Apply(score,ComposerLanguage.Local(score,cursor,"quick m1 b4 C4h"));
        Check(boundary.Events.Count==2&&boundary.Events[0].Pitches[0].TieNext&&boundary.Events[1].Measure==2,
            "A long note across a barline splits into a valid tie");
        Check(Rejects(()=>ComposerLanguage.Local(score,cursor,"quick C4q E4"))&&score.Events.Count==0,
            "A missing duration stops the whole quick passage");
        Check(ScoreComposer.Apply(score,ComposerLanguage.Local(score,cursor,"measure 1 beat 1 C4 quarter note then E4 eighth note")).Events.Count==2 &&
            ScoreComposer.Apply(score,ComposerLanguage.Local(score,cursor,"m1 b1 C4 qn")).Events.Count==1,
            "Full words and existing shorthand retain their behavior");
        var guitar=new ComposerDocument();
        guitar.Parts=ComposerInstruments.Template(Array.IndexOf(ComposerInstruments.Templates,"Guitar"));
        cursor.PartId=guitar.Parts[0].Id;
        var frets=ScoreComposer.Apply(guitar,ComposerLanguage.Local(guitar,cursor,"quick 1-3+2-1q"));
        Check(frets.Events.Single().Pitches.Select(n=>n.Fret).SequenceEqual(new[]{3,1}),
            "Quick entry preserves both supplied chord fingerings");
    }

    private static string Note(string step,string extra="")
    {
        return "<note>"+(step==""?"<rest/>":"<pitch><step>"+step+"</step><octave>4</octave></pitch>")+
            "<duration>1</duration><voice>1</voice><type>quarter</type>"+extra+"</note>";
    }

    private static void CheckCorrection(string folder)
    {
        string source=Path.Combine(folder,"source.musicxml");
        string xml="<score-partwise version='4.0'><!--Keep this comment--><part-list><score-part id='P1'><part-name>Guitar</part-name></score-part>"+
            "<score-part id='P2'><part-name>Voice</part-name></score-part></part-list>"+
            "<part id='P1'><measure number='8'><attributes><divisions>1</divisions><time><beats>4</beats><beat-type>4</beat-type></time></attributes>"+
            Note("E","<notations><technical><string>1</string><fret>0</fret></technical></notations>")+Note("")+Note("F")+Note("C")+
            "</measure><measure number='9'>"+Note("C")+"</measure></part>"+
            "<part id='P2'><measure number='8'>"+Note("G","<lyric><text>Keep</text></lyric>")+"</measure></part></score-partwise>";
        File.WriteAllText(source,xml);
        var sessionType=typeof(MusicXmlLoader).GetNestedType("CorrectionSession",BindingFlags.NonPublic);
        var kind=typeof(MusicXmlLoader).GetNestedType("CorrectionKind",BindingFlags.NonPublic);
        var session=Activator.CreateInstance(sessionType,new object[]{source,0,0,1.0});
        var preview=sessionType.GetMethod("Preview");
        Func<int,string,string,object> propose=(index,operation,value)=>preview.Invoke(session,new[]{(object)index,Enum.Parse(kind,operation),value});
        Check((int)sessionType.GetField("InitialChoice").GetValue(session)==1,"Correction opens on the selected beat");
        Func<object,string,XmlDocument> save=(change,name)=>{
            var path=Path.Combine(folder,name+".musicxml");
            change.GetType().GetMethod("Save").Invoke(change,new object[]{path});
            BeatChart chart; string error;
            Check(MusicXmlLoader.TryImport(path,0,out chart,out error),"Corrected copy reopens: "+name);
            var doc=new XmlDocument();doc.Load(path);return doc;
        };
        var fret=save(propose(0,"Fret","3"),"fret");
        Check(fret.SelectSingleNode("//part[@id='P1']/measure/note/notations/technical/fret").InnerText=="3" &&
            fret.SelectSingleNode("//part[@id='P1']/measure/note/pitch/step").InnerText=="G","Fret and pitch change by the same interval");
        var pitch=save(propose(1,"Pitch","F#4"),"pitch");
        Check(pitch.SelectSingleNode("//part[@id='P1']/measure[1]/note[2]/pitch/alter").InnerText=="1","A timed rest can become a pitched note");
        var rest=save(propose(2,"Rest",""),"rest");
        Check(rest.SelectSingleNode("//part[@id='P1']/measure[1]/note[3]/rest")!=null&&
            rest.SelectSingleNode("//part[@id='P1']/measure[1]/note[3]/duration").InnerText=="1","Replacing a note with a rest preserves its timing");
        var tie=save(propose(3,"Tie",""),"tie");
        Check(tie.SelectNodes("//tie").Count==2&&tie.SelectNodes("//notations/tied").Count==2,
            "The across-measure tie writes both playback and notation endpoints");
        Check(tie.SelectSingleNode("//part[@id='P2']/measure/note/lyric/text").InnerText=="Keep"&&
            tie.OuterXml.Contains("Keep this comment")&&File.ReadAllText(source)==xml,"Other parts, source comments and the original file are preserved");
        Check(Rejects(()=>propose(0,"Rest",""))&&Rejects(()=>propose(2,"Tie","")),"Unsupported rest and mismatched tie requests are rejected");
        var duplicate=propose(1,"Pitch","E4");
        Check(Rejects(()=>duplicate.GetType().GetMethod("Save").Invoke(duplicate,new object[]{source}))&&
            File.ReadAllText(source)==xml,"The correction cannot overwrite the original");
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            CheckEntry();
            string folder=Path.Combine(Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT"),"clean-notes");
            Directory.CreateDirectory(folder);
            CheckCorrection(folder);
            return 0;
        }
        catch(Exception error) { Console.Error.WriteLine(error.GetBaseException()); return 1; }
    }
}
