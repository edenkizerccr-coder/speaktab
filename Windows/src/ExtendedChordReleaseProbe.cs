using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class ExtendedChordReleaseProbe
{
    static void Check(bool valid,string name)
    {
        if(!valid)throw new Exception(name);
        Console.WriteLine("PASS "+name);
    }
    static ComposerDocument Enter(ComposerDocument score,string phrase)
    {
        var cursor=new ComposerContext {PartId=score.Parts[0].Id,Measure=1,Beat=1,Staff=1,Voice=1,Duration="quarter"};
        return ScoreComposer.Apply(score,ComposerLanguage.Local(score,cursor,phrase));
    }
    static string Part(params string[] measures)
    {
        return "<score-partwise><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list>"+
            "<part id='P1'>"+String.Join("",measures.Select((m,i)=>"<measure number='"+(i+1)+"'>"+m+"</measure>"))+"</part></score-partwise>";
    }
    const string Meter="<attributes><divisions>1</divisions><time><beats>1</beats><beat-type>4</beat-type></time></attributes>";
    static string Note(string pitch){return "<note><pitch><step>"+pitch+"</step><octave>4</octave></pitch><duration>1</duration><type>quarter</type></note>";}
    static void Playback(string file,string xml,int[] expected,bool fallback=false)
    {
        File.WriteAllText(file,xml);
        BeatChart chart;string error;
        Check(MusicXmlLoader.TryImport(file,out chart,out error),"Import score with playback directions");
        var plan=GuitarPlayback.Plan(chart,null,chart.OpenMidiNotes,0,1,60,false);
        Check(plan.Positions.Select(x=>x.Index).SequenceEqual(expected),"Correct encoded playback sequence");
        Check(plan.Notice.Contains(fallback?"could not be resolved":"encoded score jump"),"Playback identifies how the form was handled");
        var loop=GuitarPlayback.Plan(chart,null,chart.OpenMidiNotes,0,1,60,false,2);
        Check(loop.Positions.Select(x=>x.Index).SequenceEqual(new[]{0,1}),"Practice range retains its own boundaries");
    }
    [STAThread]
    static int Main()
    {
        try
        {
            var piano=new ComposerDocument();
            var extension=Enter(piano,"Cmaj9/E chord quarter then A4 minor add9 chord quarter");
            Check(extension.Events[0].Pitches.Select(p=>p.Name).SequenceEqual(new[]{"E3","C4","G4","B4","D5"}),"Piano slash chord has the correct bass and extensions");
            Check(extension.Events[1].Pitches.Select(p=>p.Name).SequenceEqual(new[]{"A4","C5","E5","B5"}),"Minor added ninth has the expected pitches");
            Check(Enter(piano,"Db4 maj9 chord quarter").Events[0].Pitches.Select(p=>p.Name)
                .SequenceEqual(new[]{"Db4","F4","Ab4","C5","Eb5"}),"Flat roots preserve spelling");
            var guitar=new ComposerDocument();
            guitar.Parts=ComposerInstruments.Template(Array.IndexOf(ComposerInstruments.Templates,"Guitar"));
            var shapes=Enter(guitar,"Am(add9) chord quarter then Cmaj9/E chord quarter");
            Check(shapes.Events[0].Pitches.Select(p=>ScoreComposer.Pitch(p.Name)%12).Distinct().OrderBy(x=>x)
                .SequenceEqual(new[]{0,4,9,11}),"Guitar Am add9 retains all four pitch classes");
            Check(shapes.Events[1].Pitches.Min(p=>ScoreComposer.Pitch(p.Name))%12==4&&shapes.Events[1].Pitches.Count==6,
                "Guitar slash chord preserves the lowest sounding E and exact frets");
            Check(LocalChordWords.Shapes.Count==45&&LocalChordWords.Qualities.Length==26,"Named catalogs expose the new shapes and qualities");
            using(var reader=ReaderProbeSetup.Create())
            {
                var navigate=reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(item=>item.Text=="&Navigate");
                Check(!navigate.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.Text.Contains("Braille music preview")),
                    "The Windows Reader has no experimental music Braille panel");
                Check(navigate.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.ShortcutKeys==(Keys.Control|Keys.D2)),
                    "The ordinary reader command remains available");
            }
            string temp=Path.Combine(Path.GetTempPath(),"braille-playback-"+Guid.NewGuid()+".musicxml");
            try
            {
                Playback(temp,Part(Meter+Note("C"),Note("D")+"<sound fine='yes'/>",Note("E")+"<sound dacapo='yes'/>"),
                    new[]{0,1,2,0,1});
                Playback(temp,Part(Meter+Note("C"),"<sound segno='S'/>"+Note("D"),Note("E")+"<sound tocoda='C'/>",
                    Note("F")+"<sound dalsegno='S'/>","<sound coda='C'/>"+Note("G")),new[]{0,1,2,3,1,2,4});
                Playback(temp,Part(Meter+Note("C"),Note("D")+"<sound dalsegno='missing'/>"),new[]{0,1},true);
            }
            finally{File.Delete(temp);}
            return 0;
        }
        catch(Exception error){Console.WriteLine(error);return 1;}
    }
}
