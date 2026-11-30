using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Reflection;using System.Windows.Forms;using System.Xml;using AccessibleGuitarTabReader;
class BassComposerProbe {
static int checks;static void Check(bool b,string s){if(!b)throw new Exception(s);checks++;Console.WriteLine("PASS: "+s);}
static IEnumerable<Control> All(Control c){foreach(Control x in c.Controls){yield return x;foreach(var y in All(x))yield return y;}}
static T Find<T>(Form f,string name)where T:Control{return All(f).OfType<T>().Single(c=>ControlGuide.Normalize(c.AccessibleName)==ControlGuide.Normalize(name));}
static void Rejected(Action a,string s){bool failed=false;try{a();}catch(InvalidOperationException){failed=true;}catch(InvalidDataException){failed=true;}Check(failed,s);}
[STAThread]static int Main(){try{Application.EnableVisualStyles();string folder=Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT");
var d=new ComposerDocument();d.Settings.Measures=2;d.Parts=ComposerInstruments.Template(25);var p=d.Parts[0];
Check(p.Kind=="Bass"&&p.Clef=="F"&&p.Tuning.SequenceEqual(new[]{"G2","D2","A1","E1"}),"Four-string bass template has bass clef and G2 D2 A1 E1 tuning, string 1 first");
Check(ComposerInstruments.Template(26).Select(x=>x.Kind).SequenceEqual(new[]{"Bass","Piano"})&&ComposerInstruments.Template(27).Select(x=>x.Kind).SequenceEqual(new[]{"Voice","Bass"}),"Bass and piano and voice and bass templates have distinct parts");
Check(ComposerInstruments.Template(12).Last().Kind=="Voice"&&ComposerInstruments.Template(12).Last().Name=="Bass"&&ComposerInstruments.Template(16)[0].Kind=="Ukulele"&&ComposerInstruments.Template(24)[0].Kind=="Timpani","Existing template indices and bass singer remain unchanged");
for(int s=4;s>=1;s--)d=ScoreComposer.Apply(d,ComposerLanguage.Local(d,new ComposerContext(),"measure 1 beat "+(5-s)+" string "+s+" fret 0 quarter note"));
Check(d.Events.Select(e=>ScoreComposer.Pitch(e.Pitches[0].Name)).SequenceEqual(new[]{28,33,38,43}),"Actual local entry produces sounding E1 A1 D2 G2");
var xml=new XmlDocument();xml.LoadXml(ComposerMusicXml.Export(d));
Check(xml.SelectSingleNode("//clef/sign").InnerText=="F"&&xml.SelectSingleNode("//transpose/octave-change").InnerText=="-1"&&xml.SelectSingleNode("//note/pitch/octave").InnerText=="2","Staff writes E2 in bass clef with explicit octave-down transposition");
Check(xml.SelectSingleNode("//midi-program").InnerText=="33","Export uses General MIDI acoustic bass program 33");
string staff=Path.Combine(folder,"Original four-string bass staff.musicxml");File.WriteAllText(staff,xml.OuterXml);BeatChart chart;string error;
Check(MusicXmlLoader.TryImport(staff,out chart,out error),"Reader imports bass staff export: "+error);
Check(chart.Beats.SelectMany(b=>b.PlaybackNotes).Select(n=>n.Midi).SequenceEqual(new[]{28,33,38,43}),"Reader recovers sounding bass pitches from octave-transposing staff");
var plan=ComposerPlayback.Plan(d,1,1);Check(plan.Sounds.Count==4&&plan.Sounds.All(n=>n.MidiProgram==32)&&plan.Sounds.Select(n=>n.Midi).SequenceEqual(new[]{28,33,38,43}),"Local playback preserves low pitches and selects bass samples");
var tab=ComposerJson.Clone(d);tab.Parts[0].Tablature=true;xml.LoadXml(ComposerMusicXml.Export(tab));Check(xml.SelectSingleNode("//clef/sign").InnerText=="TAB"&&xml.SelectSingleNode("//staff-lines").InnerText=="4"&&xml.SelectNodes("//staff-tuning").Count==4&&xml.SelectNodes("//transpose").Count==0&&xml.SelectSingleNode("//note/pitch/octave").InnerText=="1","Bass TAB has four lines and actual sounding pitches without double transposition");
string file=Path.Combine(folder,"Original four-string bass TAB.musicxml");File.WriteAllText(file,xml.OuterXml);Check(MusicXmlLoader.TryImport(file,out chart,out error)&&chart.SourceStringCount==4,"Reader imports bass TAB as four strings");
Check(ComposerJson.Write(ComposerMusicXml.ReadProject(file))==ComposerJson.Write(tab),"Exported bass project tuning, pitches and explicit fingerings reopen exactly");
Rejected(()=>ScoreComposer.Apply(tab,ComposerLanguage.Local(tab,new ComposerContext(),"measure 2 beat 1 string 5 fret 0 quarter note")),"Fifth bass string is rejected");
var missing=ComposerJson.Clone(tab);missing.Events[0].Pitches[0].String=0;missing.Events[0].Pitches[0].Fret=-1;Rejected(()=>ScoreComposer.Validate(missing),"TAB requires supplied string and fret");
var mismatch=ComposerJson.Clone(d);mismatch.Events[0].Pitches[0].Name="E2";Rejected(()=>ScoreComposer.Validate(mismatch),"Pitch must agree with the bass tuning, fret and capo");
var custom=new ComposerDocument();custom.Parts=ComposerInstruments.Template(25);custom.Parts[0].Tuning[3]="D1";custom.Parts[0].Capo=2;custom=ScoreComposer.Apply(custom,ComposerLanguage.Local(custom,new ComposerContext(),"measure 1 beat 1 string 4 fret 0 whole note"));Check(custom.Events[0].Pitches[0].Name=="E1","Custom four-string tuning and capo determine actual pitch");
Rejected(()=>ComposerExpression.Pattern(d,new ComposerContext(),1,"string 4 fret 0","4 4 4 4","quarter",true,false),"Guitar or ukulele pattern tool does not silently include bass");
var type=typeof(ScoreComposerForm).Assembly.GetType("AccessibleGuitarTabReader.ComposerEntryWindow");using(var f=(Form)Activator.CreateInstance(type,new object[]{d,new ComposerContext(),null,new Func<ComposerEntryDraft,bool>(x=>true)})){f.Show();Application.DoEvents();Check(Find<NumericUpDown>(f,"Chosen bass string").Maximum==4&&Find<ComboBox>(f,"Choose notes by").Items.Cast<string>().Any(s=>s=="Bass string and fret"),"Actual bass entry controls name bass and offer exactly four strings");f.Close();}
var chord=new ComposerDocument();chord.Parts=ComposerInstruments.Template(25);chord=ScoreComposer.Apply(chord,ComposerLanguage.Local(chord,new ComposerContext(),"measure 1 beat 1 E1+B1 half note\nmeasure 1 beat 3 rest half"));Check(chord.Events.Count==2&&chord.Events[0].Pitches.Count==2&&chord.Events[1].Rest,"Bass pitch entry supports chords and rests");
string project=Path.Combine(folder,"Original bass project.speaktabscore");ComposerWorkspaceStore.Save(project,d,new ComposerWorkspace{Description="measure 2 beat 1 E1 quarter note"});ComposerWorkspace ws;Check(ComposerJson.Write(ComposerWorkspaceStore.Read(project,out ws))==ComposerJson.Write(d)&&ws.Description.Contains("E1"),"Bass project and unfinished description save and reopen");
Check(TutorialContent76.All.Count(x=>x.Title=="Compose a four-string bass part") == 1 &&
      TutorialContent76.All.Single(x=>x.Title=="Compose a four-string bass part").Steps.Length>0,
      "Bass task is available in guided tutorials");Console.WriteLine("TOTAL "+checks);return 0;}catch(Exception e){Console.WriteLine(e.GetBaseException());return 1;}}
}
