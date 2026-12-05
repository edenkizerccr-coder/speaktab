using System;using System.Collections.Generic;using System.Globalization;using System.Linq;using System.Xml;
namespace AccessibleGuitarTabReader {
public static class ComposerExpression {
    public static readonly string[] Dynamics=MusicalMarks.Codes;
    public static double Gain(string dynamic){return MusicalMarks.Gain(dynamic); }
    public static long At(ComposerDocument d,int measure,decimal beat){ScoreComposer.Require(measure>=1&&measure<=d.Settings.Measures,"An expression is outside the score.");var bar=ScoreComposer.BarAt(d,measure);ScoreComposer.Require(beat>=1&&beat<=bar.Numerator+1,"An expression endpoint is outside its measure.");return ScoreComposer.Start(d,new ComposerEvent{Measure=measure,Beat=beat},ScoreComposer.Starts(d));}
    public static long Begin(ComposerDocument d,ComposerSpan s){return At(d,s.StartMeasure,s.StartBeat);}
    public static long End(ComposerDocument d,ComposerSpan s){return At(d,s.EndMeasure,s.EndBeat);}
    public static string Describe(ComposerDocument d,ComposerSpan s){if(AppLocale.Language=="zh-CN")return ChineseComposerReadout.DescribeSpan(d,s);if(AppLocale.Language=="it-IT")return ItalianComposerReadout.DescribeSpan(d,s);return d.Parts.First(p=>p.Id==s.PartId).Name+", "+s.Kind+", measure "+s.StartMeasure+" beat "+s.StartBeat.ToString("0.########",CultureInfo.InvariantCulture)+" through measure "+s.EndMeasure+" beat "+s.EndBeat.ToString("0.########",CultureInfo.InvariantCulture)+(s.Kind=="crescendo"||s.Kind=="diminuendo"?", "+s.FromDynamic+" to "+s.ToDynamic:"")+(s.Kind=="pedal"?", both piano staves":", staff "+s.Staff+", voice "+s.Voice);}
    internal static ComposerSpan DynamicPhrase(string text, string partId, int staff, int voice, int measure)
    {
        var phrase = System.Text.RegularExpressions.Regex.Match(text,
            @"^(?:add\s+(?:a\s+)?)?(?<kind>crescendo|cresc\.?|decrescendo|decresc\.?|diminuendo|dim\.?|(?:gradually\s+)?get\s+louder|(?:gradually\s+)?get\s+softer)\s+from\s+(?:measure\s+(?<startMeasure>\d+)\s+)?beat\s+(?<startBeat>\d+(?:\.\d+)?)\s+(?:to|through)\s+(?:measure\s+(?<endMeasure>\d+)\s+)?beat\s+(?<endBeat>\d+(?:\.\d+)?)(?:\s+from\s+(?<fromMark>[a-z]+)\s+to\s+(?<toMark>[a-z]+))?[.]?$",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (!phrase.Success) return null;
        var words = phrase.Groups["kind"].Value.ToLowerInvariant();
        bool louder = words.StartsWith("cresc", StringComparison.Ordinal) || words.EndsWith("louder", StringComparison.Ordinal);
        int start = phrase.Groups["startMeasure"].Success
            ? Int32.Parse(phrase.Groups["startMeasure"].Value, CultureInfo.InvariantCulture) : measure;
        return new ComposerSpan
        {
            Kind = louder ? "crescendo" : "diminuendo", PartId = partId,
            Staff = staff, Voice = voice, StartMeasure = start,
            EndMeasure = phrase.Groups["endMeasure"].Success
                ? Int32.Parse(phrase.Groups["endMeasure"].Value, CultureInfo.InvariantCulture) : start,
            StartBeat = Decimal.Parse(phrase.Groups["startBeat"].Value, CultureInfo.InvariantCulture),
            EndBeat = Decimal.Parse(phrase.Groups["endBeat"].Value, CultureInfo.InvariantCulture),
            FromDynamic = phrase.Groups["fromMark"].Success
                ? phrase.Groups["fromMark"].Value.ToLowerInvariant() : louder ? "p" : "f",
            ToDynamic = phrase.Groups["toMark"].Success
                ? phrase.Groups["toMark"].Value.ToLowerInvariant() : louder ? "f" : "p"
        };
    }
    public static void Validate(ComposerDocument d,bool forBraille=false){
        ScoreComposer.Require(d.Spans.Count<=2000,"A score can have up to 2,000 expression ranges.");var ids=new HashSet<string>();var starts=ScoreComposer.Starts(d);
        foreach(var s in d.Spans){ScoreComposer.Require(s!=null&&!String.IsNullOrWhiteSpace(s.Id)&&ids.Add(s.Id),"Each expression needs a unique ID.");var p=d.Parts.FirstOrDefault(x=>x.Id==s.PartId);ScoreComposer.Require(p!=null&&new[]{"crescendo","diminuendo","pedal","slur"}.Contains(s.Kind),"Choose an existing part and supported expression.");ScoreComposer.Require(s.Staff>=1&&s.Staff<=(ComposerInstruments.GrandStaff(p)?2:1)&&s.Voice>=1&&s.Voice<=8,"Choose an existing staff and voice for the expression.");long a=Begin(d,s),b=End(d,s);ScoreComposer.Require(b>a,"The expression must end after it starts.");
            if(s.Kind=="pedal")ScoreComposer.Require(p.Kind=="Piano","Sustain pedal applies to piano parts.");
            if(s.Kind=="crescendo"||s.Kind=="diminuendo")ScoreComposer.Require(Dynamics.Contains(s.FromDynamic)&&Dynamics.Contains(s.ToDynamic)&&(s.Kind=="crescendo"?Gain(s.ToDynamic)>Gain(s.FromDynamic):Gain(s.ToDynamic)<Gain(s.FromDynamic)),"Choose a quieter starting and louder ending dynamic for crescendo, or the reverse for diminuendo.");
            if(s.Kind=="slur"){var notes=d.Events.Where(e=>e.PartId==s.PartId&&e.Staff==s.Staff&&e.Voice==s.Voice&&!e.Rest).ToList();ScoreComposer.Require(notes.Any(e=>ScoreComposer.Start(d,e,starts)==a)&&notes.Any(e=>ScoreComposer.Start(d,e,starts)==b),"Slur endpoints must be note onsets in the chosen staff and voice.");}
        }
        foreach(var lane in d.Spans.GroupBy(s=>s.PartId+"/"+(s.Kind=="pedal"?"pedal":s.Staff+"/"+(s.Kind=="slur"?"slur/"+s.Voice:forBraille?s.Kind:"volume"))))
        {
            long end=-1;
            foreach(var span in lane.OrderBy(s=>Begin(d,s)))
            {
                ScoreComposer.Require(Begin(d,span)>=end,forBraille
                    ? "Overlapping "+span.Kind+" markings in measure "+span.StartMeasure+", staff "+span.Staff+", voice "+span.Voice+"."
                    : "Expression ranges of this type overlap. Finish one before starting another.");
                end=End(d,span);
            }
        }
    }
    static XmlElement E(XmlNode parent,string name,object value=null){var e=parent.OwnerDocument.CreateElement(name);if(value!=null)e.InnerText=Convert.ToString(value,CultureInfo.InvariantCulture);parent.AppendChild(e);return e;}
    static void A(XmlElement e,string name,object value){e.SetAttribute(name,Convert.ToString(value,CultureInfo.InvariantCulture));}
    public static void WriteDirections(XmlElement measure,ComposerDocument d,ComposerPart p,int number){
        var starts=ScoreComposer.Starts(d);
        foreach(var s in d.Spans.Where(s=>s.PartId==p.Id&&s.Kind!="slur"))foreach(bool end in new[]{false,true}){
            int m=end?s.EndMeasure:s.StartMeasure;if(m!=number)continue;long at=end?End(d,s):Begin(d,s);var direction=E(measure,"direction");var type=E(direction,"direction-type");var mark=E(type,s.Kind=="pedal"?"pedal":"wedge");A(mark,"type",end?"stop":s.Kind=="pedal"?"start":s.Kind);if(s.Kind=="pedal")A(mark,"line","yes");else A(mark,"number",1);E(direction,"offset",at-starts[number-1]);E(direction,"staff",s.Staff);
            if(s.Kind=="pedal"){var sound=E(direction,"sound");A(sound,"damper-pedal",end?"no":"yes");}
            else if(!s.HairpinOnly){var dynamic=E(measure,"direction");E(E(E(dynamic,"direction-type"),"dynamics"),end?s.ToDynamic:s.FromDynamic);E(dynamic,"offset",at-starts[number-1]);E(dynamic,"staff",s.Staff);}
        }
    }
    public static void WriteNote(XmlElement note,ComposerDocument d,ComposerEvent e,bool first,bool last){
        if(!first)return;var marks=d.Spans.Where(s=>s.Kind=="slur"&&s.PartId==e.PartId&&s.Staff==e.Staff&&s.Voice==e.Voice&&((s.StartMeasure==e.Measure&&s.StartBeat==e.Beat)||(s.EndMeasure==e.Measure&&s.EndBeat==e.Beat))).ToList();
        if(marks.Count==0&&String.IsNullOrEmpty(e.Stroke)&&!e.Muted)return;var notations=note["notations"]??E(note,"notations");
        foreach(var s in marks.OrderBy(s=>s.EndMeasure==e.Measure&&s.EndBeat==e.Beat?0:1)){var slur=E(notations,"slur");A(slur,"type",s.EndMeasure==e.Measure&&s.EndBeat==e.Beat?"stop":"start");A(slur,"number",1);}
        if(!String.IsNullOrEmpty(e.Stroke)||e.Muted){var technical=notations["technical"]??E(notations,"technical");if(!String.IsNullOrEmpty(e.Stroke))E(technical,e.Stroke=="up"?"up-bow":"down-bow");if(e.Muted)E(technical,"other-technical","Palm mute");}
    }
    public static ComposerProposal Pattern(ComposerDocument d,ComposerContext c,int last,string voicing,string pattern,string duration,bool picking,bool muted){
        var p=d.Parts.First(x=>x.Id==c.PartId);ScoreComposer.Require(ComposerInstruments.Patterns(p),"Choose a guitar or ukulele part for a strum or picking pattern.");var notes=ComposerDialogs.ParsePitches(voicing,p);ScoreComposer.Require(notes.Count>0&&notes.All(n=>n.String>0&&!n.TieNext)&&notes.Select(n=>n.String).Distinct().Count()==notes.Count,"Supply each played string and fret once, without ties.");
        int length=ScoreComposer.Duration(duration);var tokens=pattern.Split(new[]{' ', ',', '\t','\r','\n'},StringSplitOptions.RemoveEmptyEntries);ScoreComposer.Require(tokens.Length>0&&last>=c.Measure&&last<=d.Settings.Measures,"Supply a pattern and an existing measure range.");var proposal=new ComposerProposal{Explanation="Repeat the specified guitar pattern once per measure. Each symbol is one "+duration+". Hyphens are rests. Review the actual notes and strum directions."};
        var starts=ScoreComposer.Starts(d);for(int m=c.Measure;m<=last;m++){ScoreComposer.Require(tokens.Length*length==ScoreComposer.BarLength(ScoreComposer.BarAt(d,m)),"The pattern must fill each selected measure exactly. Use D/U/- for strums or string numbers with + for simultaneous plucks.");for(int i=0;i<tokens.Length;i++){string token=tokens[i].ToUpperInvariant();var e=new ComposerEvent{PartId=p.Id,Measure=m,Staff=1,Voice=c.Voice,Duration=duration,Rest=token=="-",Muted=muted&&token!="-",Words=i==0?"Guitar "+(picking?"picking":"strum")+" pattern: "+pattern:""};int ignored;ScoreComposer.Locate(d,starts[m-1]+i*length,out ignored,out e.Beat);if(!e.Rest){if(picking){foreach(string str in token.Split('+')){int n;ScoreComposer.Require(Int32.TryParse(str,out n),"Picking patterns use string numbers, + for simultaneous plucks, and - for rests.");var pitch=notes.FirstOrDefault(x=>x.String==n);ScoreComposer.Require(pitch!=null,"The pattern uses a string without a supplied fret.");e.Pitches.Add(ComposerJson.Clone(pitch));}}else{ScoreComposer.Require(token=="D"||token=="U","Strum patterns use D for down, U for up, and - for a rest.");e.Stroke=token=="D"?"down":"up";e.Pitches=notes.Select(ComposerJson.Clone).ToList();}}proposal.Actions.Add(new ComposerAction{Op="add",Event=e});}}
        ScoreComposer.Apply(d,proposal);return proposal;
    }
}
public static class ComposerPlayback {
    public static double Seconds(ComposerDocument d,long tick){var starts=ScoreComposer.Starts(d);double seconds=0;for(int m=1;m<=d.Settings.Measures;m++){long amount=Math.Max(0,Math.Min(tick,starts[m])-starts[m-1]);var b=ScoreComposer.BarAt(d,m);double q=(double)amount/ScoreComposer.Quarter;double slope=(b.EndTempo-b.Tempo)*ScoreComposer.Quarter/(double)(starts[m]-starts[m-1]);seconds+=b.EndTempo==0||slope==0?q*60/b.Tempo:60*Math.Log((b.Tempo+slope*q)/b.Tempo)/slope;}return seconds;}
    public static GuitarPlaybackPlan Plan(ComposerDocument d,int from,int to,string partId=""){
        ScoreComposer.Validate(d);ScoreComposer.Require(from>=1&&to>=from&&to<=d.Settings.Measures,"Choose an existing playback range.");ScoreComposer.Require(partId==""||d.Parts.Any(p=>p.Id==partId),"The selected playback part is no longer in the score.");var starts=ScoreComposer.Starts(d);long left=starts[from-1],right=starts[to];double origin=Seconds(d,left),finish=Seconds(d,right);ScoreComposer.Require(finish-origin<=600,"Choose a playback passage of ten minutes or less.");var plan=new GuitarPlaybackPlan{Duration=finish-origin};
        bool anySolo = d.Parts.Any(p=>p.MixSolo);
        foreach(var part in d.Parts.Where(p=>partId==""||p.Id==partId)){
            if (part.MixMuted || part.MixVolume <= 0 || (partId == "" && anySolo && !part.MixSolo)) continue;
            var all=d.Events.Where(e=>e.PartId==part.Id).OrderBy(e=>ScoreComposer.Start(d,e,starts)).ToList();var consumed=new HashSet<string>();
            foreach(var e in all){long at=ScoreComposer.Start(d,e,starts);if(e.Rest)continue;var pitches=(e.Arpeggio=="down"?e.Pitches.OrderByDescending(ScoreComposer.SoundKey):
                    e.Arpeggio=="up"?e.Pitches.OrderBy(ScoreComposer.SoundKey):e.Stroke=="down"?e.Pitches.OrderByDescending(n=>n.String):e.Pitches.OrderBy(n=>n.String)).ToList();
                for(int index=0;index<pitches.Count;index++){var n=pitches[index];string key=e.Id+"/"+ScoreComposer.SoundKey(n)+"/"+n.String;if(consumed.Contains(key))continue;long end=at+ScoreComposer.Duration(e.Duration,e.TupletActual,e.TupletNormal);var current=n;
                    while(current.TieNext){var next=all.First(x=>x.Staff==e.Staff&&x.Voice==e.Voice&&ScoreComposer.Start(d,x,starts)==end);current=next.Pitches.First(x=>ScoreComposer.SameNote(x,n));consumed.Add(next.Id+"/"+ScoreComposer.SoundKey(current)+"/"+current.String);end+=ScoreComposer.Duration(next.Duration,next.TupletActual,next.TupletNormal);}
                    if(at>=right||end<=left)continue;long clipped=Math.Max(at,left);double begin=Seconds(d,clipped)-origin,release=Seconds(d,Math.Min(end,right))-origin;double gain=.85;
                    var volume=all.Where(x=>x.Staff==e.Staff&&ScoreComposer.Start(d,x,starts)<=at&&!String.IsNullOrEmpty(x.Dynamic)).LastOrDefault();long volumeAt=-1;if(volume!=null){volumeAt=ScoreComposer.Start(d,volume,starts);gain=ComposerExpression.Gain(volume.Dynamic);if(volumeAt<at)gain=MusicalMarks.Following(volume.Dynamic);}
                    foreach(var s in d.Spans.Where(s=>s.PartId==part.Id&&s.Staff==e.Staff&&(s.Kind=="crescendo"||s.Kind=="diminuendo")&&ComposerExpression.Begin(d,s)<=at).OrderBy(s=>ComposerExpression.Begin(d,s))){long a=ComposerExpression.Begin(d,s),b=ComposerExpression.End(d,s);if(volumeAt>a)continue;double fraction=Math.Min(1,(at-a)/(double)(b-a));gain=ComposerExpression.Gain(s.FromDynamic)+(ComposerExpression.Gain(s.ToDynamic)-ComposerExpression.Gain(s.FromDynamic))*fraction;}
                    double duration=Math.Max(.01,release-begin);if(e.Articulation=="staccato")duration*=.5;if(e.Articulation=="staccatissimo")duration*=.25;if(e.Articulation=="tenuto")duration*=.98;if(e.Articulation=="accent"||e.Articulation=="strong-accent")gain*=e.Articulation=="accent"?1.18:1.35;
                    if((!String.IsNullOrEmpty(e.Stroke)||!String.IsNullOrEmpty(e.Arpeggio))&&at>=left){double offset=Math.Min(.025,duration/(pitches.Count*3))*index;begin+=offset;duration=Math.Max(.01,duration-offset);}
                    if(e.Muted){duration=Math.Min(duration,.13);gain*=.7;}
                    foreach(var s in d.Spans.Where(s=>s.PartId==part.Id&&s.Kind=="slur"&&s.Staff==e.Staff&&s.Voice==e.Voice)){if(at>=ComposerExpression.Begin(d,s)&&at<ComposerExpression.End(d,s))duration=Math.Min(finish-origin-begin,duration+.035);}
                    if(part.Kind=="Piano")foreach(var s in d.Spans.Where(s=>s.PartId==part.Id&&s.Kind=="pedal")){long a=ComposerExpression.Begin(d,s),b=ComposerExpression.End(d,s);if(end>a&&end<b&&end<=right)duration=Math.Max(duration,Seconds(d,Math.Min(right,b))-origin-begin);}
                    var sound=new GuitarSound{SourceLane=e.PartId+"/"+e.Staff+"/"+e.Voice,Midi=ScoreComposer.SoundKey(n),StringIndex=n.String>0?n.String-1:-1,Start=begin,Duration=Math.Max(.01,Math.Min(duration,plan.Duration-begin)),Gain=gain*Math.Min(100,part.MixVolume)/100.0,EndGainRatio=String.IsNullOrEmpty(e.Dynamic)||!MusicalMarks.Pulse(e.Dynamic)?1:MusicalMarks.Following(e.Dynamic)/Math.Max(.01,MusicalMarks.Gain(e.Dynamic)),ReleaseSeconds=e.Muted?.025:.06,IsPercussion=part.Kind=="Percussion",InstrumentName=ComposerInstruments.PlaybackName(part),MidiProgram=String.IsNullOrEmpty(n.Harmonic)?ComposerInstruments.Program(part):31};ComposerLegato.Link(plan,e,n,sound);ExpressiveEntry.AddSound(plan,e,n,sound);
                }
            }
        }return plan;
    }
}
}

namespace AccessibleGuitarTabReader {
internal static class ExpressiveEntry {
 static System.Text.RegularExpressions.Match Match(string s,string pattern){return System.Text.RegularExpressions.Regex.Match(s,pattern,System.Text.RegularExpressions.RegexOptions.IgnoreCase);}
 public static string TakeGesture(string text,ComposerEvent e){
  var m=Match(text,@"\b(pre[- ]bend|bend)\s+(?:a\s+)?(half|whole)[ -]step(?:,?\s+(?:then\s+)?(release))?\s*$");
  if(m.Success){e.Gesture=m.Groups[1].Value.StartsWith("pre",StringComparison.OrdinalIgnoreCase)?"pre-bend":"bend";if(m.Groups[3].Success)e.Gesture+=" release";e.GestureValue=m.Groups[2].Value.Equals("whole",StringComparison.OrdinalIgnoreCase)?2:1;return text.Remove(m.Index);}
  m=Match(text,@"\b(slide|trill)\s+to\s+(?:fret\s+(\d+)|([A-G](?:#|b)?-?\d))\s*$");
  if(m.Success){e.Gesture=m.Groups[1].Value.ToLowerInvariant()+(m.Groups[2].Success?" fret":" pitch");e.GestureValue=m.Groups[2].Success?int.Parse(m.Groups[2].Value):ScoreComposer.Pitch(m.Groups[3].Value);return text.Remove(m.Index);}
  m=Match(text,@"\b(?:with\s+)?(?:(slight|wide)\s+)?vibrato\s*$");if(m.Success){e.Gesture=m.Groups[1].Success?m.Groups[1].Value.ToLowerInvariant()+" vibrato":"vibrato";return text.Remove(m.Index);}return text;
 }
 public static bool Ramp(ComposerDocument d,string text,ComposerProposal result){
  var m=Match(text,@"^(slow|speed up|ritardando|accelerando)\s+from\s+(\d+)\s+to\s+(\d+)(?:\s+bpm)?\s+(?:over\s+)?measures?\s+(\d+)(?:\s+(?:through|to)\s+(\d+))?$");if(!m.Success)return false;
  int a=int.Parse(m.Groups[2].Value),z=int.Parse(m.Groups[3].Value),first=int.Parse(m.Groups[4].Value),last=m.Groups[5].Success?int.Parse(m.Groups[5].Value):first;
  ScoreComposer.Require(first>=1&&last>=first&&last<=d.Settings.Measures&&a>=20&&z>=20&&a<=300&&z<=300,"Use existing measures and tempos from 20 to 300 BPM.");
  bool slower=m.Groups[1].Value.Equals("slow",StringComparison.OrdinalIgnoreCase)||m.Groups[1].Value.Equals("ritardando",StringComparison.OrdinalIgnoreCase);ScoreComposer.Require(slower?z<a:z>a,"Choose an ending tempo in the requested direction.");
  var starts=ScoreComposer.Starts(d);double length=starts[last]-starts[first-1];
  for(int i=first;i<=last;i++){var pending=result.Actions.LastOrDefault(x=>x.Op=="measure"&&x.Bar.Number==i);var old=pending!=null?pending.Bar:d.Bars.FirstOrDefault(existing=>existing.Number==i);var b=old==null?new ComposerBar{Number=i}:ComposerJson.Clone(old);b.Tempo=a+(int)Math.Round((z-a)*(starts[i-1]-starts[first-1])/length);b.EndTempo=a+(int)Math.Round((z-a)*(starts[i]-starts[first-1])/length);result.Actions.Add(new ComposerAction{Op="measure",Bar=b});}result.Explanation+=" "+text+".";return true;
 }
 static int Interval(ComposerEvent e,ComposerPitch n){return e.Gesture.EndsWith("fret")?e.GestureValue-n.Fret:e.GestureValue-ScoreComposer.SoundKey(n);}
 public static void Validate(ComposerEvent e,ComposerPart p){if(String.IsNullOrEmpty(e.Gesture))return;ScoreComposer.Require(!e.Rest&&e.Pitches.Count==1&&p.Kind!="Percussion","Choose one pitched note for an expressive instruction.");var n=e.Pitches[0];bool target=e.Gesture.StartsWith("trill ")||e.Gesture.StartsWith("slide ");if(target){if(e.Gesture.EndsWith("fret"))ScoreComposer.Require(n.String>0&&e.GestureValue>=0&&e.GestureValue<=36,"Supply the starting string and fret and a target fret from 0 to 36.");int delta=Interval(e,n);if(n.String>0)ScoreComposer.Require(n.Fret+delta>=0&&n.Fret+delta<=36,"The destination must be playable on the selected string.");ScoreComposer.Require(delta!=0&&Math.Abs(delta)<=24&&ScoreComposer.SoundKey(n)+delta>=0&&ScoreComposer.SoundKey(n)+delta<=127,"Choose a different target within two octaves.");}else ScoreComposer.Require(e.Gesture.EndsWith("vibrato")||(new[]{"bend","bend release","pre-bend","pre-bend release"}.Contains(e.Gesture)&&e.GestureValue>=1&&e.GestureValue<=2),"Unsupported pitch instruction.");}
 public static string Description(ComposerEvent e){if(String.IsNullOrEmpty(e.Gesture))return "";if(e.Gesture.EndsWith("vibrato"))return ", "+e.Gesture;if(e.Gesture.Contains(" ")&&(e.Gesture.EndsWith("pitch")||e.Gesture.EndsWith("fret")))return ", "+e.Gesture.Split(' ')[0]+" to "+(e.Gesture.EndsWith("fret")?"fret "+e.GestureValue:ScoreComposer.PitchName(e.GestureValue));return ", "+e.Gesture.Replace(" release","")+" "+(e.GestureValue==1?"half step":"whole step")+(e.Gesture.EndsWith("release")?", then release":"");}
 public static void AddSound(GuitarPlaybackPlan plan,ComposerEvent e,ComposerPitch n,GuitarSound sound){string g=e.Gesture??"";if(g.StartsWith("trill ")){int count=Math.Max(2,Math.Min(2048,(int)Math.Round(sound.Duration*10)));for(int j=0;j<count;j++){var t=sound.Copy();t.Start+=j*sound.Duration/count;t.Duration=sound.Duration/count;t.Midi+=j%2*Interval(e,n);plan.Sounds.Add(t);}return;}
 if(g.EndsWith("vibrato"))sound.PitchCurve=PitchVibrato.Curve(sound.PitchCurve,sound.Duration,g);
 else if(g.StartsWith("slide "))sound.PitchCurve=new double[]{0,0,.25,0,.9,Interval(e,n),1,Interval(e,n)};
 else if(g.Contains("bend")){double a=e.GestureValue;sound.PitchCurve=new double[]{0,g.StartsWith("pre")?a:0,.45,a,.65,a,1,g.EndsWith("release")?0:a};}
 plan.Sounds.Add(sound);}
 static XmlElement Child(XmlElement p,string name,string text=null){var x=p.OwnerDocument.CreateElement(name);if(text!=null)x.InnerText=text;p.AppendChild(x);return x;}
 public static void WriteTempo(XmlElement measure,ComposerBar b){if(b.EndTempo==0)return;var dir=Child(measure,"direction");Child(Child(dir,"direction-type"),"words",b.EndTempo<b.Tempo?"ritardando":"accelerando");int length=ScoreComposer.BarLength(b);for(int i=1;i<=b.Numerator*4;i++){double part=(double)i/(b.Numerator*4);var sound=Child(measure,"sound");sound.SetAttribute("tempo",(b.Tempo+(b.EndTempo-b.Tempo)*part).ToString("0.###",CultureInfo.InvariantCulture));Child(sound,"offset",((int)Math.Round(length*part)).ToString(CultureInfo.InvariantCulture));}}
 public static void WriteSlideArrival(XmlElement measure,ComposerPart part,ComposerEvent e,int voice,int staff){
    var source=e.Pitches[0];int delta=Interval(e,source);var arrival=Child(measure,"note");
    Child(arrival,"grace").SetAttribute("steal-time-previous","10");
    string step;int alter,octave;ScoreComposer.Pitch(ScoreComposer.PitchName(ScoreComposer.SoundKey(source)+delta),out step,out alter,out octave);
    var pitch=Child(arrival,"pitch");Child(pitch,"step",step);if(alter!=0)Child(pitch,"alter",alter.ToString(CultureInfo.InvariantCulture));
    Child(pitch,"octave",(octave+(ComposerInstruments.OctaveStaff(part)?1:0)).ToString(CultureInfo.InvariantCulture));
    Child(arrival,"voice",voice.ToString());Child(arrival,"type","eighth");Child(arrival,"staff",staff.ToString());
    var notation=Child(arrival,"notations");Child(notation,"slide").SetAttribute("type","stop");
    if(source.String>0){var tech=Child(notation,"technical");Child(tech,"string",source.String.ToString());Child(tech,"fret",(source.Fret+delta).ToString());}
 }
 public static void WriteGesture(XmlElement note,ComposerEvent e){if(String.IsNullOrEmpty(e.Gesture))return;var notations=(XmlElement)note.SelectSingleNode("notations")??Child(note,"notations");if(e.Gesture.Contains("bend")){var technical=(XmlElement)notations.SelectSingleNode("technical")??Child(notations,"technical");var bend=Child(technical,"bend");Child(bend,"bend-alter",e.GestureValue.ToString());if(e.Gesture.StartsWith("pre"))Child(bend,"pre-bend");if(e.Gesture.EndsWith("release")){var release=Child(technical,"bend");Child(release,"bend-alter",e.GestureValue.ToString());Child(release,"release");}}else if(e.Gesture.StartsWith("trill")){var trill=Child(Child(notations,"ornaments"),"trill-mark");int interval=Interval(e,e.Pitches[0]);if(interval==1||interval==2)trill.SetAttribute("trill-step",interval==1?"half":"whole");}if(e.Gesture.StartsWith("slide ")){var slide=Child(notations,"slide");slide.SetAttribute("type","start");return;}
 if(e.Gesture.EndsWith("vibrato")){var tech=(XmlElement)notations.SelectSingleNode("technical")??Child(notations,"technical");Child(tech,"other-technical",e.Gesture);return;}
 var mark=Child(notations,"other-notation",Description(e).TrimStart(',', ' '));mark.SetAttribute("type","single");}
}}
