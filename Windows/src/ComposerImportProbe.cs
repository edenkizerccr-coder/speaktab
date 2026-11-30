using System;
using System.IO;
using System.Linq;
using System.Xml;
using AccessibleGuitarTabReader;

public static class ComposerImportProbe {
    static void Check(bool condition,string test) {
        if(!condition)throw new Exception(test);
        Console.WriteLine("PASS: "+test);
    }
    static void Reject(Action run,string test) {
        try{run();}catch(InvalidDataException){Console.WriteLine("PASS: "+test);return;}
        throw new Exception(test);
    }
    static string Note(string pitch,string length="quarter",string extra="",int staff=1) {
        string body=pitch.Length==0?"<rest/>":"<pitch><step>"+pitch[0]+"</step><octave>"+pitch[1]+"</octave></pitch>";
        return "<note>"+(extra.StartsWith("<chord/>")?"<chord/>":"")+body+"<duration>"+(length=="half"?2:1)+"</duration>"+
            (extra.StartsWith("<chord/>")?"":extra)+"<type>"+length+"</type><staff>"+staff+"</staff></note>";
    }
    public static int Main() {
        try {
            string folder=Path.Combine(Path.GetTempPath(),"SpeakTabImport-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
            string path=Path.Combine(folder,"Outside score.musicxml");
            string start="<score-partwise version='4.0'><work><work-title>Editable piano</work-title></work><part-list><score-part id='P1'><part-name>Piano</part-name></score-part></part-list><part id='P1'>";
            string pickup="<measure number='0' implicit='yes'><attributes><divisions>1</divisions><key><fifths>1</fifths></key><time><beats>4</beats><beat-type>4</beat-type></time><staves>2</staves></attributes>"+
                Note("G4","quarter","<tie type='start'/>")+"<backup><duration>1</duration></backup>"+Note("G3","quarter","",2)+"</measure>";
            string second="<measure number='1'>"+Note("G4","quarter","<tie type='stop'/>")+Note("B4","quarter","<chord/>")+Note("","quarter")+Note("A4","half")+
                "<backup><duration>4</duration></backup>"+Note("C3","half","",2)+Note("D3","half","",2)+"</measure>";
            string xml=start+pickup+second+"</part></score-partwise>";
            File.WriteAllText(path,xml);
            var result=MusicXmlLoader.ImportComposition(path);var score=result.Score;
            Check(score.Settings.Title=="Editable piano"&&score.Settings.PickupTicks==10080&&ScoreComposer.Starts(score).SequenceEqual(new long[]{0,10080,50400}),"Imports a one-quarter pickup and starts the next measure at its real position");
            Check(score.Events.Count==7&&score.Events.Any(e=>e.Staff==2)&&score.Events.Any(e=>e.Rest),"Imports both staves, separate lanes and a written rest");
            Check(score.Events.First().Pitches[0].TieNext&&score.Events.Any(e=>e.Pitches.Count==2),"Preserves a cross-measure tie and a written chord");
            Check(ScoreComposer.BarAt(score,1).KeyFifths==1,"Preserves the key signature");
            var target=score.Events.Single(e=>e.Measure==2&&e.Staff==1&&e.Beat==3);
            target.Pitches[0].Name="C5";
            string project=Path.Combine(folder,"edited.speaktabscore");ComposerMusicXml.SaveProject(project,score);
            var reopened=ComposerMusicXml.ReadProject(project);
            var rendered=new XmlDocument();rendered.LoadXml(ComposerMusicXml.Export(reopened));
            Check(rendered.SelectSingleNode("//measure[@implicit='yes']")!=null&&rendered.SelectSingleNode("//pitch[step='C' and octave='5']")!=null,"Edit, save, reopen and export preserve the pickup and edited pitch");
            Check(File.ReadAllText(path)==xml,"The original file is unchanged");
            File.WriteAllText(path,xml.Replace("<chord/>","<grace/>"));
            Reject(()=>MusicXmlLoader.ImportComposition(path),"Refuses a grace-note score that would lose notes");
            File.WriteAllText(path,xml.Replace("<measure number='1'>","<measure number='1'><barline><ending number='1' type='start'/></barline>"));
            Reject(()=>MusicXmlLoader.ImportComposition(path),"Refuses an unsupported alternate ending");
            string personal=Environment.GetEnvironmentVariable("SPEAKTAB_IMPORT_PERSONAL");
            if(!String.IsNullOrEmpty(personal)) {
                var example=MusicXmlLoader.ImportComposition(personal).Score;
                Check(example.Settings.Measures==15&&example.Events.Select(e=>e.Staff).Distinct().Count()==2,"Local two-hand score imports all fifteen measures");
                Check(ScoreComposer.BarAt(example,6).Numerator==2&&ScoreComposer.BarAt(example,7).Numerator==4,"Preserves the local score's meter changes");
                ComposerMusicXml.Export(example);
            }
            return 0;
        } catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
