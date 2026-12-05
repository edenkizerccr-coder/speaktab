using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace AccessibleGuitarTabReader {
public sealed class ComposerSettings {
    public string Title="Untitled score"; public int Numerator=4,Denominator=4,KeyFifths=0,Tempo=88,Measures=4;
    public int PickupTicks;
    // Explicit major reference for number-chord entry. A key signature alone
    // also names a relative minor and cannot select this for the user.
    public string NashvilleTonic="";
}
public sealed class ComposerPart {
    public string Id="P1",Name="Piano",Kind="Piano",Clef="G";
    public bool Tablature; public int Capo;
    public int MixVolume = 100, GuitarProgram = 24;
    public bool MixMuted, MixSolo;
    public string[] Tuning=new[]{"E4","B3","G3","D3","A2","E2"};
}
public sealed class ComposerBar {
    public int EndTempo,PickupTicks; public int Number=1,Numerator,Denominator,Tempo; public int? KeyFifths;
    public bool RepeatStart,RepeatEnd; public int RepeatCount=2; public string Words="", Volta="";
}
public sealed class ComposerPitch {
    public string Harmonic="";public int HarmonicTouch;
    public string Name="C4"; public int PercussionKey=-1; public int String,Fret=-1,Finger=-1,ViolinString; public bool TieNext,WrittenAccidental;
}
public sealed class ComposerLyric {
    public int Verse=1; public string Text="",Syllabic="single"; public bool Extend;
}
public sealed class ComposerEvent {
    public string Id="",PartId="P1";public int Measure=1,Staff=1,Voice=1;public decimal Beat=1;
    public string Duration="quarter";public int TupletActual=1,TupletNormal=1;
    public bool Rest,SuppliedRest,Fermata;public List<ComposerPitch> Pitches=new List<ComposerPitch>();
    public string Arpeggio="";
    public List<ComposerLyric> Lyrics=new List<ComposerLyric>();
    public string Legato="";public string Gesture=""; public int GestureValue; public string Bow="",HarpPedals=""; public string Words="",Dynamic="",Articulation="",ChordSymbol="",Stroke="";public bool Muted;
}
public sealed class ComposerSpan {
    public string Id="",Kind="crescendo",PartId="P1",FromDynamic="p",ToDynamic="f";
    public int Staff=1,Voice=1,StartMeasure=1,EndMeasure=1;public decimal StartBeat=1,EndBeat=4;
    public bool HairpinOnly;
}
public sealed class ComposerDocument {
    public int Version=1;public ComposerSettings Settings=new ComposerSettings();
    public List<ComposerPart> Parts=new List<ComposerPart>{new ComposerPart()};
    public List<ComposerBar> Bars=new List<ComposerBar>();public List<ComposerSpan> Spans=new List<ComposerSpan>();
    public List<ComposerEvent> Events=new List<ComposerEvent>();
}
public sealed class ComposerAction {
    public string Op="",Id="",PartId="",Text="";public int From=1,To=1,Destination=1,Number=1,Semitones;
    public ComposerEvent Event;public ComposerPart Part;public ComposerBar Bar;public ComposerSettings Settings;
    public ComposerLyric Lyric;public ComposerSpan Span;
}
public sealed class ComposerProposal {
    public string Explanation="",Clarification="";public List<ComposerAction> Actions=new List<ComposerAction>();
}
public sealed class ComposerContext {
    public string PartId="P1",Duration="quarter",SelectedId="";public int Measure=1,Staff=1,Voice=1;public decimal Beat=1;
}
public static class ComposerJson {
    public static JavaScriptSerializer Serializer(){return new JavaScriptSerializer{MaxJsonLength=16000000,RecursionLimit=80};}
    public static string Write(object value){var serializer=Serializer();return serializer.Serialize(Canonical(serializer.DeserializeObject(serializer.Serialize(value))));}
    static object Canonical(object value){var map=value as Dictionary<string,object>;if(map!=null){var sorted=new SortedDictionary<string,object>(StringComparer.Ordinal);foreach(var pair in map)sorted.Add(pair.Key,Canonical(pair.Value));return sorted;}var array=value as object[];if(array!=null)return array.Select(Canonical).ToArray();return value;}
    public static T Read<T>(string text){if(String.IsNullOrWhiteSpace(text)||text.Length>16000000)throw new IOException("The score data is empty or too large.");object value=Serializer().DeserializeObject(text);CheckFields(value,typeof(T),"score");return Serializer().Deserialize<T>(text);}
    public static T Clone<T>(T value){return Read<T>(Write(value));}
    static void CheckFields(object value,Type type,string path){
        if(value==null)return;type=Nullable.GetUnderlyingType(type)??type;
        if(type.IsPrimitive||type==typeof(string)||type==typeof(decimal))return;
        if(type.IsArray||type.IsGenericType&&type.GetGenericTypeDefinition()==typeof(List<>)){
            Type element=type.IsArray?type.GetElementType():type.GetGenericArguments()[0];var list=value as System.Collections.IEnumerable;if(list==null||value is string)throw new IOException(path+" must be a list.");foreach(var child in list)CheckFields(child,element,path+" item");return;
        }
        var data=value as Dictionary<string,object>;if(data==null)throw new IOException(path+" must be an object.");
        foreach(var pair in data){var field=type.GetField(pair.Key,BindingFlags.Instance|BindingFlags.Public);if(field==null)throw new IOException("Unrecognized score detail '"+pair.Key+"'. Nothing was applied; ask for a supported representation.");CheckFields(pair.Value,field.FieldType,path+"."+pair.Key);}
    }
}
public static class ScoreComposer {
    public const int Quarter=10080;
    public static readonly string[] Durations={"whole","half","quarter","eighth","16th","32nd","64th","128th"};
    internal static readonly string[] DotPrefixes={"","dotted ","double dotted ","triple dotted "};
    internal static int SplitDurationDots(ref string duration) {
        for(int dots=1;dots<DotPrefixes.Length;dots++) {
            string prefix=DotPrefixes[dots];
            if(!duration.StartsWith(prefix,StringComparison.Ordinal)) continue;
            duration=duration.Substring(prefix.Length);
            return dots;
        }
        return 0;
    }
    internal static decimal WrittenTicks(int type,int dots,int actual,int normal) {
        int divisor=1<<dots;
        return BaseTicks[type]*(2m*divisor-1)*normal/(divisor*actual);
    }
    public static readonly int[] BaseTicks={40320,20160,10080,5040,2520,1260,630,315};
    public static string Id(){return "e"+Guid.NewGuid().ToString("N").Substring(0,12);}
    public static void Require(bool ok,string text){if(!ok)throw new InvalidDataException(TranslateRequirement(text));}
    static string TranslateRequirement(string text){
        if(!Loc.IsChinese||String.IsNullOrEmpty(text))return text;
        string whole=Loc.T(text);
        if(!String.Equals(whole,text,StringComparison.Ordinal))return whole;
        string[][] prefixes={
            new[]{"A chord in measure ","第"},
            new[]{"Braille music needs support for ","盲文音乐需要支持："},
            new[]{"Cannot place ","无法放置："},
            new[]{"Direct entry does not understand '","直接输入不理解 '"},
            new[]{"The instrument for ","乐器："},
            new[]{"The last section does not reach the end of measure ","最后一段未到达第"},
            new[]{"This score needs Braille signs for ","此乐谱需要盲文符号："},
            new[]{"Unsupported sign at cell ","格处不受支持的符号："}};
        foreach(string[] pair in prefixes){
            if(text.StartsWith(pair[0],StringComparison.Ordinal)){
                string rest=text.Substring(pair[0].Length);
                if(pair[0]=="A chord in measure ")return pair[1]+rest.Replace(" has different note lengths or crosses staffs.","小节的和弦有不同的音符长度或跨越谱表。").Replace(" has ","小节的和弦有");
                if(pair[0]=="The last section does not reach the end of measure ")return pair[1]+rest+"小节末尾";
                return pair[1]+rest;
            }
        }
        return text;
    }
    public static int Pitch(string value,out string step,out int alter,out int octave){
        var m=Regex.Match((value??"").Trim(),@"^([A-Ga-g])([#bx♯♭]{0,2})(-?\d)$");
        Require(m.Success,"Use a pitch with an octave, such as C4, F#4 or Bb3. C4 is middle C.");
        step=m.Groups[1].Value.ToUpperInvariant();alter=0;foreach(char c in m.Groups[2].Value)alter+=c=='b'||c=='♭'?-1:c=='x'?2:1;
        Require(Math.Abs(alter)<=2,"Use no more than a double accidental.");octave=Int32.Parse(m.Groups[3].Value,CultureInfo.InvariantCulture);
        int midi=(octave+1)*12+new[]{0,2,4,5,7,9,11}["CDEFGAB".IndexOf(step)]+alter;
        Require(midi>=0&&midi<=127,"Pitch is outside the supported MIDI range.");return midi;
    }
    public static bool SamePitch(string a,string b){string sa,sb;int aa,ab,oa,ob;Pitch(a,out sa,out aa,out oa);Pitch(b,out sb,out ab,out ob);return sa==sb&&aa==ab&&oa==ob;}
    public static int SoundKey(ComposerPitch n){return n.PercussionKey>=0?n.PercussionKey:Pitch(n.Name);}
    public static string NoteName(ComposerPitch n){return n.PercussionKey>=0?ComposerPercussion.Name(n.PercussionKey):n.Name;}
    public static bool SameNote(ComposerPitch a,ComposerPitch b){return (a.PercussionKey>=0||b.PercussionKey>=0?a.PercussionKey>=0&&a.PercussionKey==b.PercussionKey:SamePitch(a.Name,b.Name))&&(a.String==0||b.String==0||a.String==b.String);}
    public static int Pitch(string value){string s;int a,o;return Pitch(value,out s,out a,out o);}
    public static string PitchName(int midi){Require(midi>=0&&midi<=127,"Transposition would leave the supported pitch range.");return new[]{"C","C#","D","D#","E","F","F#","G","G#","A","A#","B"}[midi%12]+(midi/12-1).ToString(CultureInfo.InvariantCulture);}
    public static int Duration(string value,int actual=1,int normal=1){
        string v=(value??"").ToLowerInvariant().Trim().Replace(" note","").Replace("sixteenth","16th").Replace("thirty-second","32nd").Replace("thirty second","32nd").Replace("sixty-fourth","64th").Replace("sixty fourth","64th");
        int dots=SplitDurationDots(ref v);
        int i=Array.IndexOf(Durations,v);Require(i>=0,"Choose whole, half, quarter, eighth, 16th, 32nd, 64th or 128th, with up to three rhythm dots.");
        Require(actual>=1&&actual<=9&&normal>=1&&normal<=8,"Tuplet counts must be between 1 and 9 actual notes and 1 and 8 normal notes.");
        decimal ticks=WrittenTicks(i,dots,actual,normal);
        Require(ticks>=1&&ticks==Decimal.Truncate(ticks),"This duration cannot be represented precisely. Choose a supported note length and tuplet ratio.");return (int)ticks;
    }
    public static ComposerBar BarAt(ComposerDocument score,int number){
        var bar=new ComposerBar{Number=number,Numerator=score.Settings.Numerator,Denominator=score.Settings.Denominator,Tempo=score.Settings.Tempo,KeyFifths=score.Settings.KeyFifths,PickupTicks=number==1?score.Settings.PickupTicks:0};
        foreach(var change in score.Bars.Where(b=>b.Number<=number).OrderBy(b=>b.Number)){
            if(change.Numerator>0)bar.Numerator=change.Numerator;if(change.Denominator>0)bar.Denominator=change.Denominator;if(change.Tempo>0)bar.Tempo=change.Tempo;if(change.KeyFifths.HasValue)bar.KeyFifths=change.KeyFifths;
            if(change.EndTempo>0){if(change.Number<number)bar.Tempo=change.EndTempo;else bar.EndTempo=change.EndTempo;}
            if(change.Number==number){bar.RepeatStart=change.RepeatStart;bar.RepeatEnd=change.RepeatEnd;bar.RepeatCount=change.RepeatCount;bar.Words=change.Words;bar.Volta=change.Volta;}
        }return bar;
    }
    public static int BarLength(ComposerBar bar){return bar.PickupTicks>0?bar.PickupTicks:Quarter*4*bar.Numerator/bar.Denominator;}
    public static long[] Starts(ComposerDocument score){var start=new long[score.Settings.Measures+1];for(int i=0;i<score.Settings.Measures;i++)start[i+1]=start[i]+BarLength(BarAt(score,i+1));return start;}
    public static long Start(ComposerDocument score,ComposerEvent e,long[] starts){var bar=BarAt(score,e.Measure);decimal offset=(e.Beat-1)*Quarter*4/bar.Denominator;decimal exact=Decimal.Round(offset);Require(Math.Abs(offset-exact)<0.001m,"Beat subdivisions must have a supported exact timing. A rounded triplet may use at least eight decimal places.");return starts[e.Measure-1]+(long)exact;}
    public static void Locate(ComposerDocument score,long absolute,out int measure,out decimal beat){var starts=Starts(score);int i=0;while(i<score.Settings.Measures-1&&absolute>=starts[i+1])i++;measure=i+1;beat=1+(absolute-starts[i])*(decimal)BarAt(score,measure).Denominator/(Quarter*4);}
    public static List<string> Validate(ComposerDocument score){return Validate(score,false);}
    internal static List<string> Validate(ComposerDocument score,bool forBraille){
        Require(score!=null&&score.Version==1&&score.Settings!=null&&score.Parts!=null&&score.Bars!=null&&score.Events!=null&&score.Spans!=null,"This is not a supported SpeakTab score project.");
        Require(score.Settings.Measures>=1&&score.Settings.Measures<=500,"Choose between 1 and 500 measures.");
        Require(!String.IsNullOrWhiteSpace(score.Settings.Title)&&score.Settings.Title.Length<=200,"Give the score a title of 1 to 200 characters.");
        Require(String.IsNullOrEmpty(score.Settings.NashvilleTonic) ||
            NashvilleNumbers.ValidTonic(score.Settings.NashvilleTonic),
            "Choose a supported Nashville major tonic in Score settings.");
        Require(score.Parts.Count>=1&&score.Parts.Count<=16,"A score needs between 1 and 16 parts.");Require(score.Events.Count<=20000,"This score exceeds 20,000 authored events.");
        Require(score.Bars.All(b=>b!=null&&b.Number>=1&&b.Number<=score.Settings.Measures)&&score.Bars.Select(b=>b.Number).Distinct().Count()==score.Bars.Count,"Measure settings must refer to unique existing measures.");
        for(int n=1;n<=score.Settings.Measures;n++){var b=BarAt(score,n);Require(b.Numerator>=1&&b.Numerator<=32&&new[]{1,2,4,8,16,32}.Contains(b.Denominator),"Use a supported time signature: 1–32 beats and a power-of-two beat unit through 32.");Require(b.EndTempo==0 || (b.EndTempo>=20 && b.EndTempo<=300),"End tempo must be 20 to 300 BPM.");Require(b.Tempo>=20&&b.Tempo<=300,"Tempo must be 20–300 quarter notes per minute.");Require(b.KeyFifths>=-7&&b.KeyFifths<=7,"Key signatures range from seven flats to seven sharps.");Require(b.RepeatCount>=2&&b.RepeatCount<=8,"Written repeats support 2–8 total plays.");Require((b.Words??"").Length<=4000,"Measure text is too long.");}
        var opening=BarAt(score,1);
        Require(score.Settings.PickupTicks>=0 && score.Settings.PickupTicks<Quarter*4*opening.Numerator/opening.Denominator,
            "A pickup must be shorter than the first full measure.");
        Require(score.Parts.All(p=>p!=null),"A part entry is empty.");Require(score.Parts.Select(p=>p.Id).Distinct(StringComparer.Ordinal).Count()==score.Parts.Count,"Each part needs its own ID.");Require(score.Parts.Select(p=>p.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count()==score.Parts.Count,"Give each part a distinct name so entry and playback can identify it.");
        foreach(var p in score.Parts){Require(p!=null&&Regex.IsMatch(p.Id??"",@"^[A-Za-z][A-Za-z0-9_-]{0,30}$"),"Part IDs must start with a letter and contain letters, numbers, underscores or hyphens.");Require(p.MixVolume>=0&&p.MixVolume<=100,"Part volume must be between 0 and 100 percent.");Require(ComposerInstruments.Kinds.Contains(p.Kind),"Choose a supported type: Piano, Guitar, Bass, Ukulele, Voice, Violin, Viola, Cello, Harp, Percussion, Timpani or Harmonica.");Require(!String.IsNullOrWhiteSpace(p.Name)&&p.Name.Length<=80,"Each part needs a name of up to 80 characters.");Require(p.Kind=="Percussion"?p.Clef=="percussion":new[]{"G","F","C","C4"}.Contains(p.Clef),"Choose treble, bass, alto or tenor clef; unpitched percussion uses its percussion clef.");if(ComposerInstruments.Fretted(p)){Require(p.Tuning!=null&&p.Tuning.Length==ComposerInstruments.StringCount(p),"Guitar uses six open strings; bass and ukulele use four. Supply every sounding pitch in string 1 first order.");foreach(string note in p.Tuning)Pitch(note);Require(p.Capo>=0&&p.Capo<=12,"Capo must be 0–12.");}}
        var ids=new HashSet<string>(StringComparer.Ordinal);var starts=Starts(score);var warnings=new List<string>();
        foreach(var e in score.Events){Require(e!=null&&Regex.IsMatch(e.Id??"",@"^[A-Za-z][A-Za-z0-9_-]{0,50}$")&&ids.Add(e.Id),"Each event needs a unique ID.");var p=score.Parts.FirstOrDefault(x=>x.Id==e.PartId);Require(p!=null,"An event refers to a missing part.");Require(e.Measure>=1&&e.Measure<=score.Settings.Measures,"An event is outside the score's measures.");var b=BarAt(score,e.Measure);Require(e.Beat>=1&&e.Beat<b.Numerator+1&&Start(score,e,starts)<starts[e.Measure],"A note at measure "+e.Measure+", beat "+e.Beat.ToString("0.########",CultureInfo.InvariantCulture)+" does not fit the "+b.Numerator+"/"+b.Denominator+" time signature there. Move or edit that note, or keep the old time signature.");Require(e.Staff>=1&&e.Staff<=(ComposerInstruments.GrandStaff(p)?2:1)&&e.Voice>=1&&e.Voice<=8,"Choose staff 1–2 for piano or harp, staff 1 for other parts, and rhythm line 1–8.");int length=Duration(e.Duration,e.TupletActual,e.TupletNormal);Require(Start(score,e,starts)+length<=starts.Last(),"A note at measure "+e.Measure+", beat "+e.Beat.ToString("0.########",CultureInfo.InvariantCulture)+" extends beyond the end of the score. Add a measure, shorten the note, or keep the old time signature.");Require(e.Pitches!=null&&e.Lyrics!=null,"Event pitch and lyric lists are required.");Require(e.Rest?e.Pitches.Count==0:e.Pitches.Count>=1&&e.Pitches.Count<=12,"A rest has no pitches; a note or chord needs 1–12 pitches.");Require(e.Pitches.All(n=>n!=null)&&e.Lyrics.All(l=>l!=null),"A pitch or lyric entry is empty.");Require(e.Pitches.Select(SoundKey).Distinct().Count()==e.Pitches.Count||ComposerInstruments.Fretted(p)&&e.Pitches.All(n=>n.String>0)&&e.Pitches.Select(n=>n.String).Distinct().Count()==e.Pitches.Count,"Repeated sounding pitches need different explicitly supplied guitar, bass or ukulele strings.");var strings=new HashSet<int>();foreach(var note in e.Pitches){if(p.Kind=="Percussion"){Require(note.PercussionKey>=35&&note.PercussionKey<=81&&String.IsNullOrWhiteSpace(note.Name)&&note.String==0&&note.Fret==-1,"Unpitched percussion needs a named General MIDI sound, without a pitched note or fingering.");continue;}Require(note.PercussionKey==-1,"An unpitched percussion sound cannot be placed on a pitched part.");string writtenStep;int writtenAlter,writtenOctave;int midi=Pitch(note.Name,out writtenStep,out writtenAlter,out writtenOctave);Require(writtenOctave>=0&&writtenOctave+(ComposerInstruments.OctaveStaff(p)?1:0)<=9,"The written pitch must fit MusicXML octaves 0–9.");Require(note.String>=0,"String numbers cannot be negative.");if(note.String>0){Require(ComposerInstruments.Fretted(p)&&note.String<=ComposerInstruments.StringCount(p)&&note.Fret>=0&&note.Fret<=36&&strings.Add(note.String),"Use one note per supplied instrument string: guitar 1–6, or bass or ukulele 1–4, and frets 0–36.");Require(midi==ComposerHarmonics.Expected(p,note),"Pitch "+note.Name+" does not match string "+note.String+", fret "+note.Fret+", tuning and capo.");}else {Require(note.Fret==-1,"A supplied fret also needs a string.");Require(String.IsNullOrEmpty(note.Harmonic)&&note.HarmonicTouch==0,"A harmonic needs an explicit string, base fret and touching fret.");}if(ComposerInstruments.Fretted(p)&&p.Tablature)Require(note.String>0,"Fretted-instrument TAB needs an explicit string/fret for every pitch. Choose staff notation or supply the fingering.");}
            ComposerInstruments.Validate(p,e);Require(e.Lyrics.Select(l=>l.Verse).Distinct().Count()==e.Lyrics.Count,"An event can have only one syllable per lyric verse.");foreach(var lyric in e.Lyrics){Require(!e.Rest&&lyric.Verse>=1&&lyric.Verse<=20&&!String.IsNullOrWhiteSpace(lyric.Text)&&lyric.Text.Length<=500,"Lyrics need a note, a verse number 1–20 and up to 500 characters.");Require(new[]{"single","begin","middle","end"}.Contains(lyric.Syllabic),"Choose single, begin, middle or end for a lyric syllable.");}
            Require(String.IsNullOrEmpty(e.Arpeggio) || (e.Arpeggio=="up"||e.Arpeggio=="down") && p.Kind=="Piano" && e.Pitches.Count>=2,
                "An arpeggio needs a piano chord and an upward or downward direction.");
            ExpressiveEntry.Validate(e,p);Require(MusicalMarks.Valid(e.Dynamic),"Use a supported dynamic.");Require(new[]{"","staccato","tenuto","accent","strong-accent","staccatissimo"}.Contains(e.Articulation??""),"Use a supported articulation.");Require(new[]{"","down","up"}.Contains(e.Stroke??"")&&(String.IsNullOrEmpty(e.Stroke)&&!e.Muted||ComposerInstruments.Fretted(p)&&!e.Rest&&e.Pitches.All(n=>n.String>0)),"Strums and muting need guitar, bass or ukulele notes with supplied strings and frets.");Require((e.Words??"").Length<=4000&&(e.ChordSymbol??"").Length<=40,"Source directions or chord symbols are too long.");
        }
        ComposerLegato.Validate(score);
        foreach(var lane in score.Events.GroupBy(e=>e.PartId+"/"+e.Staff+"/"+e.Voice)){
            var events=lane.OrderBy(e=>Start(score,e,starts)).ToList();long end=-1;ComposerEvent preceding=null;
            foreach(var e in events){
                long at=Start(score,e,starts);
                if(at<end){
                    var part=score.Parts.First(p=>p.Id==e.PartId);
                    string staffName=ComposerInstruments.GrandStaff(part)?(e.Staff==2?"lower ":"upper ")+part.Kind.ToLowerInvariant()+" staff":part.Name+" staff";
                    string existing=preceding.Rest?"a "+preceding.Duration+" rest":String.Join(" plus ",preceding.Pitches.Select(NoteName))+" "+preceding.Duration;
                    string added=e.Rest?"a "+e.Duration+" rest":String.Join(" plus ",e.Pitches.Select(NoteName))+" "+e.Duration;
                    string advice=part.Kind=="Piano"?" For ordinary piano placement, choose Staff: Automatic from pitch. ":" ";
                    Require(false,"Cannot place "+added+" at measure "+e.Measure+", beat "+e.Beat.ToString("0.########",CultureInfo.InvariantCulture)+" on the "+staffName+". It overlaps "+existing+" at measure "+preceding.Measure+", beat "+preceding.Beat.ToString("0.########",CultureInfo.InvariantCulture)+" on rhythm line "+e.Voice+"."+advice+"Edit or remove a note, or choose another beat. Use a second rhythm line only for independent notes that you intend to overlap on the same staff.");
                }
                end=at+Duration(e.Duration,e.TupletActual,e.TupletNormal);preceding=e;
                foreach(var pitch in e.Pitches.Where(n=>n.TieNext)){var next=events.FirstOrDefault(n=>Start(score,n,starts)==end);Require(next!=null&&next.Pitches.Any(n=>SameNote(n,pitch)),"A tie from "+NoteName(pitch)+" needs the same spelled pitch in the same staff and voice immediately afterward.");}
            }
        }
        ComposerExpression.Validate(score,forBraille);if(score.Events.Count==0)warnings.Add("The score is empty. Export will contain measure rests.");
        return warnings;
    }
    public static ComposerDocument Apply(ComposerDocument current,ComposerProposal proposal){
        Require(proposal!=null&&proposal.Actions!=null,"No proposed changes were returned.");Require(String.IsNullOrWhiteSpace(proposal.Clarification),proposal.Clarification);Require(proposal.Actions.Count>=1&&proposal.Actions.Count<=2000,"A proposal needs 1–2,000 explicit changes.");
        var score=ComposerJson.Clone(current);
        foreach(var a in proposal.Actions){Require(a!=null,"Empty score action.");switch(a.Op){
        case "span":Require(a.Span!=null,"An expression range is required.");var span=ComposerJson.Clone(a.Span);if(String.IsNullOrEmpty(span.Id))span.Id=Id();score.Spans.RemoveAll(s=>s.Id==span.Id);score.Spans.Add(span);break;
        case "delete_span":Require(score.Spans.RemoveAll(s=>s.Id==a.Id)==1,"The expression no longer exists.");break;
        case "add":Require(a.Event!=null,"Add needs an event.");var added=ComposerJson.Clone(a.Event);if(String.IsNullOrWhiteSpace(added.Id))added.Id=Id();score.Events.Add(added);break;
        case "replace":Require(a.Event!=null,"Replace needs an event.");var old=score.Events.FirstOrDefault(e=>e.Id==a.Id);Require(old!=null,"The event to replace no longer exists.");var replacement=ComposerJson.Clone(a.Event);replacement.Id=old.Id;score.Events[score.Events.IndexOf(old)]=replacement;break;
        case "delete":Require(score.Events.RemoveAll(e=>e.Id==a.Id)==1,"The event to delete no longer exists.");break;
        case "settings":Require(a.Settings!=null,"Score settings are missing.");score.Settings=ComposerJson.Clone(a.Settings);break;
        case "part":Require(a.Part!=null,"Part details are missing.");var part=score.Parts.FirstOrDefault(p=>p.Id==a.Part.Id);if(part==null)score.Parts.Add(ComposerJson.Clone(a.Part));else score.Parts[score.Parts.IndexOf(part)]=ComposerJson.Clone(a.Part);break;
        case "remove_part":Require(score.Parts.RemoveAll(p=>p.Id==a.PartId)==1,"The part to remove no longer exists.");score.Events.RemoveAll(e=>e.PartId==a.PartId);score.Spans.RemoveAll(s=>s.PartId==a.PartId);break;
        case "measure":Require(a.Bar!=null,"Measure settings are missing.");score.Bars.RemoveAll(b=>b.Number==a.Bar.Number);score.Bars.Add(ComposerJson.Clone(a.Bar));break;
        case "lyrics":var target=score.Events.FirstOrDefault(e=>e.Id==a.Id);Require(target!=null&&a.Lyric!=null,"Choose an existing note and supply the lyric.");target.Lyrics.RemoveAll(l=>l.Verse==a.Lyric.Verse);if(!String.IsNullOrEmpty(a.Lyric.Text))target.Lyrics.Add(ComposerJson.Clone(a.Lyric));break;
        case "insert_measures":Require(score.Settings.PickupTicks==0||a.From>1,"Clear the pickup in Score settings before changing the first measure.");Require(a.Number>0&&a.Number<=500-score.Settings.Measures&&a.From>=1&&a.From<=score.Settings.Measures+1,"Choose an insertion point and a positive measure count, keeping at most 500 measures.");CheckCut(score,a.From,"");foreach(var e in score.Events.Where(e=>e.Measure>=a.From))e.Measure+=a.Number;foreach(var b in score.Bars.Where(b=>b.Number>=a.From))b.Number+=a.Number;foreach(var s in score.Spans){if(s.StartMeasure>=a.From)s.StartMeasure+=a.Number;if(s.EndMeasure>=a.From)s.EndMeasure+=a.Number;}score.Settings.Measures+=a.Number;break;
        case "delete_measures":Require(score.Settings.PickupTicks==0||a.From>1,"Clear the pickup in Score settings before changing the first measure.");Range(score,a);CheckCut(score,a.From,"");CheckCut(score,a.To+1,"");Require(!score.Spans.Any(s=>s.StartMeasure<=a.To&&s.EndMeasure>=a.From),"Remove or adjust expressions crossing the deleted measures first.");int count=a.To-a.From+1;score.Events.RemoveAll(e=>e.Measure>=a.From&&e.Measure<=a.To);score.Bars.RemoveAll(b=>b.Number>=a.From&&b.Number<=a.To);foreach(var e in score.Events.Where(e=>e.Measure>a.To))e.Measure-=count;foreach(var b in score.Bars.Where(b=>b.Number>a.To))b.Number-=count;foreach(var s in score.Spans.Where(s=>s.StartMeasure>a.To)){s.StartMeasure-=count;s.EndMeasure-=count;}score.Settings.Measures-=count;break;
        case "copy_measures":Range(score,a);CheckCut(score,a.From,a.PartId);CheckCut(score,a.To+1,a.PartId);Require(!score.Spans.Any(s=>(a.PartId==""||s.PartId==a.PartId)&&s.StartMeasure<=a.To&&s.EndMeasure>=a.From&&(s.StartMeasure<a.From||s.EndMeasure>a.To)),"Copy the whole expression range, or remove that expression before copying.");Require(a.Destination>=1&&a.Destination+a.To-a.From<=500,"Choose a valid copy destination.");var copies=score.Events.Where(e=>e.Measure>=a.From&&e.Measure<=a.To&&(a.PartId==""||e.PartId==a.PartId)).Select(ComposerJson.Clone).ToList();foreach(var e in copies){e.Id=Id();e.Measure+=a.Destination-a.From;score.Events.Add(e);}foreach(var s in score.Spans.Where(s=>s.StartMeasure>=a.From&&s.EndMeasure<=a.To&&(a.PartId==""||s.PartId==a.PartId)).Select(ComposerJson.Clone).ToList()){s.Id=Id();s.StartMeasure+=a.Destination-a.From;s.EndMeasure+=a.Destination-a.From;score.Spans.Add(s);}score.Settings.Measures=Math.Max(score.Settings.Measures,a.Destination+a.To-a.From);break;
        case "transpose":Range(score,a);Require(a.Semitones>=-48&&a.Semitones<=48,"Transpose by at most four octaves at once.");foreach(var e in score.Events.Where(e=>e.Measure>=a.From&&e.Measure<=a.To&&(a.PartId==""||e.PartId==a.PartId))){var p=score.Parts.First(x=>x.Id==e.PartId);foreach(var n in e.Pitches){if(n.PercussionKey>=0)continue;n.Name=PitchName(Pitch(n.Name)+a.Semitones);if(n.String>0){Require(String.IsNullOrEmpty(n.Harmonic),"Choose new harmonic string, base fret and touching fret explicitly before transposing this passage.");n.Fret+=a.Semitones;Require(n.Fret>=0&&n.Fret<=36,"Transposition leaves the supplied guitar string's fret range. Choose new fingerings first.");}}}break;
        default:throw new InvalidDataException("Unsupported score change: "+a.Op+". Nothing was applied.");
        }}Validate(score);return score;
    }
    static void CheckCut(ComposerDocument s,int measure,string partId){var starts=Starts(s);long cut=starts[measure-1];Require(!s.Events.Any(e=>(String.IsNullOrEmpty(partId)||e.PartId==partId)&&(Start(s,e,starts)<cut&&Start(s,e,starts)+Duration(e.Duration,e.TupletActual,e.TupletNormal)>cut||Start(s,e,starts)+Duration(e.Duration,e.TupletActual,e.TupletNormal)==cut&&e.Pitches.Any(n=>n.TieNext))),"A note or rest crosses this measure boundary. Include the whole event, or split and review it explicitly before arranging these measures.");}
    static void Range(ComposerDocument s,ComposerAction a){Require(a.From>=1&&a.To>=a.From&&a.To<=s.Settings.Measures,"Choose an existing ordered measure range.");}
    private static string DisplayNoteName(ComposerPitch note){return AppLocale.UseSolfege&&note.PercussionKey<0?ItalianMusicReadout.PitchName(NoteName(note)):NoteName(note);}
    public static string Describe(ComposerDocument score,ComposerEvent e){if(AppLocale.Language=="zh-CN")return ChineseComposerReadout.Describe(score,e);if(AppLocale.Language=="it-IT")return ItalianComposerReadout.Describe(score,e);return DescribeEnglish(score,e);}
    public static string DescribeEnglish(ComposerDocument score,ComposerEvent e){var p=score.Parts.First(x=>x.Id==e.PartId);return p.Name+", measure "+e.Measure+", beat "+e.Beat.ToString("0.########",CultureInfo.InvariantCulture)+", "+(ComposerInstruments.GrandStaff(p)?(e.Staff==2?"lower ":"upper ")+p.Kind.ToLowerInvariant()+" staff (staff "+e.Staff+")":"single staff")+", rhythm line "+e.Voice+(e.Voice==1?" (normal entry)":"")+": "+(e.Rest?"rest":String.Join(" plus ",e.Pitches.Select(n=>DisplayNoteName(n)+(n.String>0?" (string "+n.String+", fret "+n.Fret+")":"")+ComposerHarmonics.Description(n)+(n.TieNext?" tied to next":""))))+", "+e.Duration+(e.TupletActual!=e.TupletNormal?", tuplet "+e.TupletActual+" in "+e.TupletNormal:"")+(e.Lyrics.Count>0?"; "+String.Join("; ",e.Lyrics.Select(l=>(e.Lyrics.Count>1?"verse "+l.Verse+": ":"lyric: ")+l.Text+" ("+l.Syllabic+")")):"")+(String.IsNullOrEmpty(e.ChordSymbol)?"":"; chord symbol "+e.ChordSymbol)+(String.IsNullOrEmpty(e.Dynamic)?"":"; "+e.Dynamic)+(String.IsNullOrEmpty(e.Articulation)?"":"; "+e.Articulation)+(String.IsNullOrEmpty(e.Stroke)?"":"; "+e.Stroke+" strum")+(e.Muted?"; muted":"")+(String.IsNullOrEmpty(e.Legato)?"":"; "+e.Legato+" from preceding note")+(String.IsNullOrEmpty(e.Words)?"":"; "+e.Words)+ComposerInstruments.Marks(e)+ExpressiveEntry.Description(e);}
}
}
