using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
namespace AccessibleGuitarTabReader {
public static class ComposerInstruments {
    public static readonly string[] Kinds={"Piano","Guitar","Voice","Violin","Harp","Ukulele","Viola","Cello","Percussion","Timpani","Bass","Harmonica"};
    public static readonly string[] Templates={"Piano","Guitar","Solo voice (one singer)","Voice and piano","Voice and guitar","Voice, piano and guitar","Violin","Harp","Violin and piano","Violin and harp","Voice and harp","Violin, harp and piano","SATB choir","SATB choir and piano","Barbershop quartet","Barbershop quartet and piano","Ukulele","Voice and ukulele","Ukulele and piano","Viola","Cello","String quartet","Drum kit or unpitched percussion","Piano and drum kit","Timpani","Bass (four-string instrument)","Bass and piano","Voice and bass","Harmonica","Guitar and harmonica"};
    public static List<ComposerPart> Template(int index){
        ScoreComposer.Require(index>=0&&index<Templates.Length,"Choose a score template.");
        var result=new List<ComposerPart>();
        if(index>=28){foreach(string kind in new[]{"Harmonica","Guitar,Harmonica"}[index-28].Split(','))result.Add(new ComposerPart{Id="P"+(result.Count+1),Name=kind,Kind=kind,Clef=DefaultClef(kind),Tuning=DefaultTuning(kind)});}
        else if(index>=25){foreach(string kind in new[]{"Bass","Bass,Piano","Voice,Bass"}[index-25].Split(','))result.Add(new ComposerPart{Id="P"+(result.Count+1),Name=kind,Kind=kind,Clef=DefaultClef(kind),Tuning=DefaultTuning(kind)});}
        else if(index>=19){if(index==21){result.Add(new ComposerPart{Id="P1",Name="Violin 1",Kind="Violin"});result.Add(new ComposerPart{Id="P2",Name="Violin 2",Kind="Violin"});result.Add(new ComposerPart{Id="P3",Name="Viola",Kind="Viola",Clef="C"});result.Add(new ComposerPart{Id="P4",Name="Cello",Kind="Cello",Clef="F"});}else{string[] types=index==19?new[]{"Viola"}:index==20?new[]{"Cello"}:index==22?new[]{"Percussion"}:index==23?new[]{"Piano","Percussion"}:new[]{"Timpani"};foreach(string kind in types)result.Add(new ComposerPart{Id="P"+(result.Count+1),Name=kind=="Percussion"?"Drum kit":kind,Kind=kind,Clef=DefaultClef(kind)});}}
        else if(index>=12&&index<=15){bool barbershop=index>=14;string[] names=barbershop?new[]{"Tenor","Lead","Baritone","Bass"}:new[]{"Soprano","Alto","Tenor","Bass"};for(int i=0;i<4;i++)result.Add(new ComposerPart{Id="P"+(i+1),Name=names[i],Kind="Voice",Clef=i>=2?"F":"G"});if(index==13||index==15)result.Add(new ComposerPart{Id="P5",Name="Piano",Kind="Piano"});}
        else{string[] kinds=index>=16?new[]{"Ukulele","Voice,Ukulele","Ukulele,Piano"}[index-16].Split(','):new[]{"Piano","Guitar","Voice","Voice,Piano","Voice,Guitar","Voice,Piano,Guitar","Violin","Harp","Violin,Piano","Violin,Harp","Voice,Harp","Violin,Harp,Piano"}[index].Split(',');foreach(string kind in kinds)result.Add(new ComposerPart{Id="P"+(result.Count+1),Name=kind,Kind=kind,Tuning=DefaultTuning(kind)});}
        return result;
    }
    public static bool Bowed(ComposerPart p){return p.Kind=="Violin"||p.Kind=="Viola"||p.Kind=="Cello";}
    public static string DefaultClef(string kind){return kind=="Viola"?"C":kind=="Cello"||kind=="Timpani"||kind=="Bass"?"F":kind=="Percussion"?"percussion":"G";}
    public static string ClefSign(string clef){return clef=="C4"?"C":clef;}
    public static int ClefLine(string clef){return clef=="C"?3:clef=="C4"||clef=="F"?4:2;}
    public static bool Fretted(ComposerPart p){return p.Kind=="Guitar"||p.Kind=="Ukulele"||p.Kind=="Bass";}
    public static bool Patterns(ComposerPart p){return p.Kind=="Guitar"||p.Kind=="Ukulele";}
    public static bool OctaveStaff(ComposerPart p){return (p.Kind=="Guitar"||p.Kind=="Bass")&&!p.Tablature;}
    public static int StringCount(ComposerPart p){return p.Kind=="Ukulele"||p.Kind=="Bass"?4:6;}
    public static string[] DefaultTuning(string kind){return kind=="Harmonica"?new string[0]:kind=="Bass"?new[]{"G2","D2","A1","E1"}:kind=="Ukulele"?new[]{"A4","E4","C4","G4"}:new[]{"E4","B3","G3","D3","A2","E2"};}
    public static bool GrandStaff(ComposerPart p){return p.Kind=="Piano"||p.Kind=="Harp";}
    public static string[] StaffNames(ComposerPart p){return GrandStaff(p)?new[]{"Upper "+p.Kind.ToLowerInvariant()+" staff (staff 1)","Lower "+p.Kind.ToLowerInvariant()+" staff (staff 2)"}:new[]{"Single staff (staff 1)"};}
    public static string PlaybackName(ComposerPart part){
        if(part.Kind!="Guitar") return part.Kind;
        string electric=MultiInstrumentPlayback.ElectricGuitarName(Program(part));
        return electric.Length==0?"Acoustic Guitar":electric;
    }
    public static int Program(ComposerPart p){return p.Kind=="Guitar"&&p.GuitarProgram>=26&&p.GuitarProgram<=30?p.GuitarProgram:p.Kind=="Bass"?32:Fretted(p)?24:p.Kind=="Voice"?52:p.Kind=="Violin"?40:p.Kind=="Viola"?41:p.Kind=="Cello"?42:p.Kind=="Timpani"?47:p.Kind=="Harp"?46:p.Kind=="Harmonica"?22:0;}
    public static void Validate(ComposerPart part,ComposerEvent note){
        ScoreComposer.Require(new[]{"","up","down"}.Contains(note.Bow??""),"Choose no bow mark, up or down.");
        ScoreComposer.Require(String.IsNullOrEmpty(note.Bow)||Bowed(part)&&!note.Rest,"Bowing marks need a violin, viola or cello note.");
        ScoreComposer.Require(String.IsNullOrEmpty(note.HarpPedals)||part.Kind=="Harp","Harp pedal settings belong to a harp part.");
        if(!String.IsNullOrEmpty(note.HarpPedals)){var pedals=note.HarpPedals.Split(' ');ScoreComposer.Require(pedals.Length==7,"Harp pedals need all seven settings in D C B E F G A order.");for(int i=0;i<7;i++)ScoreComposer.Require(new[]{"-1","0","1"}.Any(a=>pedals[i]=="DCBEFGA"[i]+a),"Use harp pedal -1 flat, 0 natural or 1 sharp in D C B E F G A order.");}
        foreach(var p in note.Pitches){
            if(part.Kind=="Piano"){
                ScoreComposer.Require((p.Finger==-1||p.Finger>=1&&p.Finger<=5)&&p.ViolinString==0,"Piano fingers are numbered 1 through 5.");
                continue;
            }
            ScoreComposer.Require(p.Finger>=-1&&p.Finger<=4&&p.ViolinString>=0&&p.ViolinString<=4,"Bowed-string fingering is open 0 through 4; supplied strings are numbered 1 through 4.");
            ScoreComposer.Require((p.Finger==-1||Bowed(part)||Fretted(part)&&!part.Tablature) &&
                (p.ViolinString==0||Bowed(part)),"Use fingerings on bowed or fretted standard-staff parts and string marks on bowed parts.");
        }
    }
    public static string Marks(ComposerEvent e){return (String.IsNullOrEmpty(e.Bow)?"":"; "+e.Bow+" bow")+(String.IsNullOrEmpty(e.HarpPedals)?"":"; harp pedals "+e.HarpPedals)+String.Concat(e.Pitches.Select(p=>(p.Finger>=0?"; "+p.Name+" finger "+p.Finger:"")+(p.ViolinString>0?"; "+p.Name+" string "+p.ViolinString:"")));}
    static XmlElement E(XmlNode n,string name,object value=null){var e=n.OwnerDocument.CreateElement(name);if(value!=null)e.InnerText=Convert.ToString(value,System.Globalization.CultureInfo.InvariantCulture);n.AppendChild(e);return e;}
    public static void WritePedals(XmlElement measure,ComposerEvent note){if(String.IsNullOrEmpty(note.HarpPedals))return;var d=E(measure,"direction");var pedals=E(E(d,"direction-type"),"harp-pedals");foreach(string setting in note.HarpPedals.Split(' ')){var p=E(pedals,"pedal-tuning");E(p,"pedal-step",setting.Substring(0,1));E(p,"pedal-alter",Int32.Parse(setting.Substring(1)));}E(d,"staff",note.Staff);}
    public static void WriteNote(XmlElement note,ComposerEvent ev,ComposerPitch pitch,bool first,bool firstPitch){if(!first)return;if((String.IsNullOrEmpty(ev.Bow)||!firstPitch)&&pitch.Finger<0&&pitch.ViolinString==0)return;var n=note.SelectSingleNode("notations") as XmlElement??E(note,"notations");var t=n.SelectSingleNode("technical") as XmlElement??E(n,"technical");if(firstPitch&&!String.IsNullOrEmpty(ev.Bow))E(t,ev.Bow=="up"?"up-bow":"down-bow");if(pitch.Finger>=0)E(t,"fingering",pitch.Finger);if(pitch.ViolinString>0)E(t,"string",pitch.ViolinString);}
}
internal static partial class ComposerDialogs {
    public static ComposerProposal InstrumentTools(IWin32Window owner,ComposerDocument score,ComposerEvent selected){
        ScoreComposer.Require(selected!=null,"Enter and apply music, select its note or rest on Score, then choose String or harp markings.");var part=score.Parts.First(p=>p.Id==selected.PartId);ScoreComposer.Require(ComposerInstruments.Bowed(part)||part.Kind=="Harp","Select a violin, viola, cello or harp event. Add the intended part first if needed.");
        var note=ComposerJson.Clone(selected);using(var f=new ComposerFields(part.Kind+" markings at the selected event")){
            f.Add("Selected position",new Label{AutoSize=true,MaximumSize=new Size(450,0),Text=ScoreComposer.Describe(score,selected)});
            ComboBox bow=null,finger=null,violinString=null,pitch=null;NumericUpDown[] pedals=null;CheckBox includePedals=null;int prior=0;
            if(ComposerInstruments.Bowed(part)){
                ScoreComposer.Require(!note.Rest,"Select a violin, viola or cello note for bowing or fingering.");bow=f.Choice("Bow direction",new[]{"No bow mark","Down bow","Up bow"},note.Bow=="down"?"Down bow":note.Bow=="up"?"Up bow":"No bow mark");
                pitch=f.Choice("Pitch to mark in this note or chord",note.Pitches.Select(p=>p.Name).ToArray(),note.Pitches[0].Name);
                finger=f.Choice("Finger for this pitch",new[]{"Unspecified","0 — open string","1","2","3","4"},"Unspecified");violinString=f.Choice("String for this pitch",new[]{"Unspecified"}.Concat((part.Kind=="Violin"?new[]{"E","A","D","G"}:new[]{"A","D","G","C"}).Select((s,i)=>(i+1)+" — "+s+" string")).ToArray(),"Unspecified");
                Action load=()=>{finger.SelectedIndex=note.Pitches[prior].Finger+1;violinString.SelectedIndex=note.Pitches[prior].ViolinString;};load();pitch.SelectedIndexChanged+=delegate{note.Pitches[prior].Finger=finger.SelectedIndex-1;note.Pitches[prior].ViolinString=violinString.SelectedIndex;prior=pitch.SelectedIndex;load();};
                f.Add("What these marks mean",new Label{AutoSize=true,MaximumSize=new Size(450,0),Text="Bowing applies to this event. Choose each pitch in a double stop or chord to mark its finger and string. These are your written choices; SpeakTab does not calculate bowed-string positions or verify that a fingering is playable. Marks export to MusicXML; bow direction does not change the preview sound."});
            }else{
                includePedals=f.Flag("Write a seven-pedal setting at this position",!String.IsNullOrEmpty(note.HarpPedals));pedals=new NumericUpDown[7];string[] values=String.IsNullOrEmpty(note.HarpPedals)?new[]{"D0","C0","B0","E0","F0","G0","A0"}:note.HarpPedals.Split(' ');
                for(int i=0;i<7;i++){pedals[i]=f.Number("Pedal "+"DCBEFGA"[i]+": -1 flat, 0 natural, 1 sharp",Int32.Parse(values[i].Substring(1)),-1,1);pedals[i].Enabled=includePedals.Checked;}includePedals.CheckedChanged+=delegate{foreach(var p in pedals)p.Enabled=includePedals.Checked;};
                f.Add("Harp pedal meaning",new Label{AutoSize=true,MaximumSize=new Size(450,0),Text="D C B are the left-foot pedals; E F G A are the right-foot pedals. This writes your seven-pedal setting at the selected position. It does not change entered pitches, check pedal feasibility or retune playback. A lever harp can use Written direction below instead. Upper and lower harp staves are selected during note entry. Piano sustain pedal is a separate feature and is not a harp pedal."});
            }
            var direction=f.Choice("Optional written playing direction",ComposerInstruments.Bowed(part)?new[]{"Keep current direction","arco","pizzicato","con sordino","senza sordino","sul ponticello","sul tasto","tremolo"}:new[]{"Keep current direction","laissez vibrer","étouffé","près de la table","harmonics","glissando"},"Keep current direction");var words=f.TextField("Written direction at this event",note.Words,true);direction.SelectedIndexChanged+=delegate{if(direction.SelectedIndex>0)words.Text=direction.Text;};
            f.Add("Directions and expression",new Label{AutoSize=true,MaximumSize=new Size(450,0),Text="Selecting a preset replaces the Written direction field; edit it to combine instructions if needed. These words print and export without synthesizing the named technique. Enter every intended pitch yourself for a glissando. Use Expression over passage for a slur, crescendo or diminuendo, and Edit selected event for dynamics, articulation and ties."});
            ComposerProposal result=null;f.Accept=delegate{if(ComposerInstruments.Bowed(part)){note.Bow=bow.SelectedIndex==1?"down":bow.SelectedIndex==2?"up":"";note.Pitches[prior].Finger=finger.SelectedIndex-1;note.Pitches[prior].ViolinString=violinString.SelectedIndex;}else note.HarpPedals=includePedals.Checked?String.Join(" ",Enumerable.Range(0,7).Select(i=>"DCBEFGA"[i]+pedals[i].Value.ToString(System.Globalization.CultureInfo.InvariantCulture))):"";note.Words=words.Text;result=new ComposerProposal{Explanation="Change the written "+part.Kind.ToLowerInvariant()+" markings at the selected event. Entered pitches and durations are unchanged.",Actions=new List<ComposerAction>{new ComposerAction{Op="replace",Id=note.Id,Event=note}}};ScoreComposer.Apply(score,result);return true;};return f.ShowDialog(owner)==DialogResult.OK?result:null;
        }
    }
}
}
