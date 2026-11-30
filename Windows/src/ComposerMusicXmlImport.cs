using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;

namespace AccessibleGuitarTabReader {
    public sealed class CompositionImport {
        public ComposerDocument Score;
        public string Review;
        internal string[] UncopiedDetails;
        internal Dictionary<int,string> BrailleBarlines;
    }

    public static partial class MusicXmlLoader {
        public static bool CanImportComposition(string path) {
            return new[]{".musicxml",".xml",".mxl"}.Contains(Path.GetExtension(path ?? ""), StringComparer.OrdinalIgnoreCase);
        }

        public static CompositionImport ImportComposition(string path) {
            return ImportComposition(path,false);
        }

        internal static CompositionImport ImportComposition(string path,bool forBraille) {
            return ImportComposition(path,forBraille,-1);
        }

        internal static CompositionImport ImportComposition(string path,bool forBraille,int partIndex) {
            return ImportComposition(ReadCompositionDocument(path),path,forBraille,partIndex);
        }

        private static XmlDocument ReadCompositionDocument(string path) {
            ScoreComposer.Require(CanImportComposition(path) && File.Exists(path),
                "Open an original MusicXML score with Ctrl+O before choosing Edit as composition.");
            ScoreComposer.Require(new FileInfo(path).Length <= MaxFileBytes, "The MusicXML file exceeds the import limit.");
            return Path.GetExtension(path).Equals(".mxl", StringComparison.OrdinalIgnoreCase) ? ReadCompressed(path) : ReadPlain(path);
        }

        private static XmlNode CompositionPartAt(XmlNode root,int index) {
            var orderedIds=Children(Child(root,"part-list"),"score-part").Select(part=>Attribute(part,"id")).ToList();
            var parts=Children(root,"part").Where(part=>Children(part,"measure").Any())
                .OrderBy(part=>{int order=orderedIds.IndexOf(Attribute(part,"id"));return order<0?Int32.MaxValue:order;}).ToArray();
            ScoreComposer.Require(index>=0 && index<parts.Length,"This score part is unavailable for Braille music.");
            return parts[index];
        }

        internal static CompositionImport ImportBrailleMeasure(string path,int partIndex,int measureIndex,out int count,out bool earlierPickup) {
            var document=ReadCompositionDocument(path);
            var root=document.DocumentElement;
            ScoreComposer.Require(root!=null && root.LocalName=="score-partwise","Braille music needs a partwise MusicXML score.");
            var part=CompositionPartAt(root,partIndex);
            var measures=Children(part,"measure").ToArray();
            count=measures.Length;
            ScoreComposer.Require(measureIndex>=0 && measureIndex<count,"This score measure is unavailable for Braille music.");
            var target=(XmlElement)measures[measureIndex];
            earlierPickup=measureIndex>0 && (Attribute(measures[0],"implicit")=="yes" || Attribute(measures[0],"number")=="0");
            if(measureIndex>0) {
                string[] settings={"divisions","key","time","staves","clef","staff-details","transpose"};
                // MusicXML measures inherit these settings from the most recent changes.
                var inherited=new Dictionary<Tuple<string,string>,XmlNode>();
                foreach(var attributes in measures.Take(measureIndex).SelectMany(measure=>Children(measure,"attributes")))
                    foreach(var setting in CompositionElements(attributes).Where(item=>settings.Contains(item.LocalName)))
                        inherited[Tuple.Create(setting.LocalName,Attribute(setting,"number"))]=setting;
                foreach(var attributes in CompositionElements(target).TakeWhile(node=>node.LocalName!="note" && node.LocalName!="forward" && node.LocalName!="backup").Where(node=>node.LocalName=="attributes"))
                    foreach(var setting in CompositionElements(attributes))
                        inherited.Remove(Tuple.Create(setting.LocalName,Attribute(setting,"number")));
                if(inherited.Count>0) {
                    var attributes=document.CreateElement("attributes",target.NamespaceURI);
                    foreach(string name in settings)
                        foreach(var setting in inherited.Values.Where(item=>item.LocalName==name))
                            attributes.AppendChild(setting.CloneNode(true));
                    target.PrependChild(attributes);
                }
                target.RemoveAttribute("implicit");
            }
            foreach(var measure in measures.Where(item=>item!=target))part.RemoveChild(measure);
            return ImportComposition(document,path,true,partIndex);
        }

        private static CompositionImport ImportComposition(XmlDocument document,string path,bool forBraille,int partIndex) {
            var root = document.DocumentElement;
            ScoreComposer.Require(root != null && root.LocalName == "score-partwise", "An editable copy needs a partwise MusicXML score.");
            var title = Inner(Child(Child(root,"work"),"work-title"));
            if (String.IsNullOrWhiteSpace(title)) title = Inner(Child(root,"movement-title"));
            if (String.IsNullOrWhiteSpace(title)) title = Path.GetFileNameWithoutExtension(path);
            var result = new ComposerDocument();
            result.Settings.Title = title.Trim();
            result.Parts.Clear();
            var parts = Children(root,"part").ToArray();
            var definitions = Children(Child(root,"part-list"),"score-part").ToDictionary(p => Attribute(p,"id"));
            if(partIndex>=0) parts=new[]{CompositionPartAt(root,partIndex)};
            ScoreComposer.Require(parts.Length >= 1 && parts.Length <= 16, "An editable copy needs 1 to 16 parts.");
            var first = Children(parts[0],"measure").ToArray();
            ScoreComposer.Require(first.Length >= 1 && first.Length <= 500, "An editable copy needs 1 to 500 measures.");
            result.Settings.Measures = first.Length;
            var bars = Enumerable.Range(1,first.Length).Select(n => new ComposerBar{Number=n}).ToArray();
            var notices = new SortedSet<string>();
            var brailleBarlines = new Dictionary<int,string>();
            var tieStops = new List<Tuple<ComposerEvent,ComposerPitch>>();
            var lengths = new int[first.Length];
            var fullRests = new List<Tuple<ComposerEvent,int>>();
            var writtenPedal = new List<Tuple<string,int,int,int,bool>>();
            var writtenWedges = new List<WrittenWedge>();
            var tripletOpenings = new HashSet<ComposerEvent>();
            var tripletClosings = new HashSet<ComposerEvent>();
            var slurs = new List<Tuple<ComposerEvent,string,string>>();
            for(int index=0;index<parts.Length;index++) {
                XmlNode definition;
                ScoreComposer.Require(definitions.TryGetValue(Attribute(parts[index],"id"),out definition), "A score part has no instrument definition.");
                var measures = Children(parts[index],"measure").ToArray();
                ScoreComposer.Require(measures.Select(n => Attribute(n,"number")).SequenceEqual(first.Select(n => Attribute(n,"number"))),
                    "The parts have different measure numbering. An editable copy needs aligned measures.");
                var part = CompositionPart(definition,index);
                if(result.Parts.Any(p=>p.Name.Equals(part.Name,StringComparison.OrdinalIgnoreCase))) part.Name += " (part "+(index+1)+")";
                result.Parts.Add(part);
                int divisions=1, octaveAdjustment=forBraille && ComposerInstruments.OctaveStaff(part)?-1:0;
                var voices = new Dictionary<string,int>();
                for(int m=0;m<measures.Length;m++) {
                    var bar=bars[m];
                    var harpDiagrams = new List<Tuple<int,int,string>>();
                    int cursor=0, furthest=0;
                    ComposerEvent previous=null;
                    var pendingDirections=new List<Tuple<int,int,string,string>>();
                    var events=new List<ComposerEvent>();
                    foreach(XmlNode item in measures[m].ChildNodes.Cast<XmlNode>().Where(n=>n.NodeType==XmlNodeType.Element)) {
                        switch(item.LocalName) {
                        case "attributes":
                            divisions=CompositionInt(item,"divisions",divisions);
                            ScoreComposer.Require(divisions>0,"The score gives invalid MusicXML divisions.");
                            var time=Child(item,"time"); var key=Child(item,"key");
                            if(time!=null || key!=null) ScoreComposer.Require(cursor==0,"Time or key changes inside a measure cannot be copied.");
                            if(time!=null) {
                                ScoreComposer.Require(Children(time,"beats").Count()==1 && Children(time,"beat-type").Count()==1 && Child(time,"interchangeable")==null,
                                    "A compound written time signature cannot be copied.");
                                CompositionSetting(ref bar.Numerator,CompositionInt(time,"beats"));
                                CompositionSetting(ref bar.Denominator,CompositionInt(time,"beat-type"));
                            }
                            if(key!=null) {
                                ScoreComposer.Require(Child(key,"fifths")!=null && Child(key,"key-step")==null,"A custom key signature cannot be copied.");
                                int fifths=CompositionInt(key,"fifths");
                                ScoreComposer.Require(!bar.KeyFifths.HasValue || bar.KeyFifths.Value==fifths,"Parts with different key signatures cannot be copied together.");
                                bar.KeyFifths=fifths;
                                string mode=Inner(Child(key,"mode"));
                                if(mode!=""&&mode!="major"&&(!forBraille||mode!="minor")) notices.Add("key mode labels");
                            }
                            var transpose=Child(item,"transpose");
                            if(transpose!=null) {
                                int shift=CompositionInt(transpose,"octave-change",0);
                                ScoreComposer.Require(ComposerInstruments.OctaveStaff(part) && shift==-1 && CompositionInt(transpose,"chromatic",0)==0 && Child(transpose,"double")==null,
                                    "The instrument transposition cannot be copied safely.");
                                octaveAdjustment=shift;
                            }
                            foreach(var clef in Children(item,"clef")) {
                                string sign=Inner(Child(clef,"sign"));
                                int clefShift=CompositionInt(clef,"clef-octave-change",0);
                                ScoreComposer.Require(sign!="TAB" && sign!="percussion" && (clefShift==0||forBraille&&ComposerInstruments.OctaveStaff(part)&&clefShift==-1),
                                    "Tablature, percussion, or octave clefs need a supported standard staff for an editable copy.");
                                if(!ComposerInstruments.GrandStaff(part) && m==0 && cursor==0 && new[]{"G","F","C"}.Contains(sign))
                                    part.Clef=sign=="C" && CompositionInt(clef,"line",3)==4?"C4":sign;
                                else if(m>0 && !forBraille) notices.Add("clef changes");
                            }
                            var staffDetails=Child(item,"staff-details");
                            if(staffDetails!=null && (!forBraille || !DefaultStaffDetails(staffDetails,part)))
                                notices.Add("custom staff display and tuning settings");
                            break;
                        case "forward": case "backup":
                            cursor += (item.LocalName=="backup"?-1:1)*CompositionTicks(item,"duration",divisions);
                            ScoreComposer.Require(cursor>=0 && cursor<=ScoreComposer.Quarter*128,"A voice moves outside the current measure.");
                            furthest=Math.Max(furthest,cursor); previous=null;
                            break;
                        case "note":
                            ScoreComposer.Require(Child(item,"grace")==null && Child(item,"cue")==null && Child(item,"unpitched")==null,
                                "Measure "+(m+1)+" has grace, cue or unpitched notes. An editable copy would lose notes.");
                            int staff=CompositionInt(item,"staff",1);
                            string writtenVoice=Inner(Child(item,"voice"));
                            if(writtenVoice.Length==0) writtenVoice="1";
                            string lane=staff+":"+writtenVoice;
                            int voice;
                            if(!voices.TryGetValue(lane,out voice)) {
                                voice=voices.Keys.Count(k=>k.StartsWith(staff+":",StringComparison.Ordinal))+1;
                                voices.Add(lane,voice);
                            }
                            int duration=CompositionTicks(item,"duration",divisions);
                            bool chord=Child(item,"chord")!=null;
                            var rest=Child(item,"rest");
                            bool fullRest=rest!=null && Attribute(rest,"measure")=="yes";
                            var ratio=Child(item,"time-modification");
                            var music=new ComposerEvent{Id=ScoreComposer.Id(),PartId=part.Id,Measure=m+1,Staff=staff,Voice=voice,
                                Beat=cursor+1,Rest=rest!=null,SuppliedRest=rest!=null&&Attribute(item,"print-object")=="no",
                                TupletActual=CompositionInt(ratio,"actual-notes",1),TupletNormal=CompositionInt(ratio,"normal-notes",1)};
                            int dots=Children(item,"dot").Count();
                            string writtenType=Inner(Child(item,"type"));
                            if(String.IsNullOrEmpty(writtenType)&&!fullRest) writtenType=CompositionDuration(duration,music.TupletActual,music.TupletNormal);
                            else {
                                ScoreComposer.Require(dots<ScoreComposer.DotPrefixes.Length,
                                    "Measure "+(m+1)+" has a note or rest with more than three rhythm dots.");
                                writtenType=ScoreComposer.DotPrefixes[dots]+writtenType;
                            }
                            music.Duration=fullRest?"whole":writtenType;
                            ScoreComposer.Require(fullRest || ScoreComposer.Duration(music.Duration,music.TupletActual,music.TupletNormal)==duration,
                                "The written rhythm in measure "+(m+1)+" does not match its performed duration.");
                            if(chord) {
                                ScoreComposer.Require(previous!=null && !previous.Rest && !music.Rest && previous.Staff==staff && previous.Voice==voice &&
                                    previous.Duration==music.Duration && previous.TupletActual==music.TupletActual && previous.TupletNormal==music.TupletNormal,
                                    "A chord in measure "+(m+1)+" has different note lengths or crosses staffs.");
                                music=previous;
                            } else {
                                events.Add(music); previous=music; cursor+=duration; furthest=Math.Max(furthest,cursor);
                                if(fullRest) fullRests.Add(Tuple.Create(music,duration));
                            }
                            ComposerPitch writtenTone=null;
                            if(!music.Rest) {
                                var pitch=Child(item,"pitch");
                                string step=Inner(Child(pitch,"step"));
                                int alteration=CompositionInt(pitch,"alter",0);
                                ScoreComposer.Require(step.Length==1 && "CDEFGAB".Contains(step) && alteration>=-2 && alteration<=2,"An unsupported written pitch or microtonal accidental was found.");
                                int octave=CompositionInt(pitch,"octave")+octaveAdjustment;
                                var ties=Children(item,"tie").Concat(Children(item,"notations").SelectMany(n=>Children(n,"tied"))).Select(t=>Attribute(t,"type")).ToArray();
                                var tone=new ComposerPitch{Name=step+new String(alteration<0?'b':'#',Math.Abs(alteration))+octave,
                                    TieNext=ties.Contains("start")||ties.Contains("continue")};
                                music.Pitches.Add(tone);
                                writtenTone=tone;
                                if(ties.Contains("stop")||ties.Contains("continue")) tieStops.Add(Tuple.Create(music,tone));
                            }
                            foreach(var lyric in Children(item,"lyric")) {
                                int verse; string number=Attribute(lyric,"number");
                                if(String.IsNullOrEmpty(number)) verse=1;
                                else ScoreComposer.Require(Int32.TryParse(number,out verse),"A lyric has an unsupported verse identifier.");
                                string syllabic=Inner(Child(lyric,"syllabic"));
                                if(Children(lyric,"text").Count()!=1 || Child(lyric,"elision")!=null) notices.Add("complex lyric joins or extensions");
                                else music.Lyrics.Add(new ComposerLyric{Verse=verse,Text=Inner(Child(lyric,"text")),Syllabic=String.IsNullOrEmpty(syllabic)?"single":syllabic,Extend=Child(lyric,"extend")!=null});
                            }
                            foreach(var mark in Children(item,"notations").SelectMany(n=>CompositionElements(n)).Where(n=>n.LocalName!="tied")) {
                                if(forBraille&&mark.LocalName=="tuplet"&&music.TupletActual==3&&music.TupletNormal==2&&
                                    (Attribute(mark,"type")=="start"||Attribute(mark,"type")=="stop")&&
                                    (Attribute(mark,"number")==""||Attribute(mark,"number")=="1")&&
                                    !CompositionElements(mark).Any()) {
                                    (Attribute(mark,"type")=="start"?tripletOpenings:tripletClosings).Add(music);
                                    continue;
                                }
                                if(mark.LocalName=="fermata" && (Inner(mark)==""||Inner(mark)=="normal")) {
                                    music.Fermata=true;
                                    continue;
                                }
                                if(forBraille && mark.LocalName=="arpeggiate" && part.Kind=="Piano" && writtenTone!=null) {
                                    string direction=Attribute(mark,"direction");
                                    if(direction=="") direction="up";
                                    if((direction=="up"||direction=="down") && (music.Arpeggio.Length==0||music.Arpeggio==direction)) {
                                        music.Arpeggio=direction;
                                        continue;
                                    }
                                }
                                bool stringFingering=forBraille&&(ComposerInstruments.Fretted(part)||ComposerInstruments.Bowed(part));
                                if(forBraille&&mark.LocalName=="technical"&&ComposerInstruments.Bowed(part)&&writtenTone!=null) {
                                    var technical=CompositionElements(mark).ToList();
                                    var bow=technical.FirstOrDefault(n=>n.LocalName=="up-bow"||n.LocalName=="down-bow");
                                    if(bow!=null&&technical.All(n=>n==bow||n.LocalName=="fingering")&&technical.Count<=2) {
                                        int finger=-1;
                                        var markFinger=Child(mark,"fingering");
                                        if(markFinger==null||Int32.TryParse(Inner(markFinger),out finger)&&finger>=0&&finger<=4&&
                                            !markFinger.Attributes.Cast<XmlAttribute>().Any(attribute=>attribute.Name=="alternate"||attribute.Name=="substitution")) {
                                            if(markFinger!=null)writtenTone.Finger=finger;
                                            music.Bow=bow.LocalName=="up-bow"?"up":"down";
                                            continue;
                                        }
                                    }
                                }
                                if(mark.LocalName=="technical" && (part.Kind=="Piano"||stringFingering) && writtenTone!=null &&
                                    CompositionElements(mark).Count()==1 && Child(mark,"fingering")!=null) {
                                    int finger;
                                    if(Int32.TryParse(Inner(Child(mark,"fingering")),out finger) &&
                                        (stringFingering?finger>=0&&finger<=4:finger>=1&&finger<=5) &&
                                        !Child(mark,"fingering").Attributes.Cast<XmlAttribute>().Any(a=>a.Name=="alternate"||a.Name=="substitution")){
                                        writtenTone.Finger=finger;
                                        continue;
                                    }
                                }
                                if(mark.LocalName=="slur" && (Attribute(mark,"type")=="start"||Attribute(mark,"type")=="stop")) {
                                    slurs.Add(Tuple.Create(music,Attribute(mark,"number"),Attribute(mark,"type")));
                                    continue;
                                }
                                if(mark.LocalName=="articulations"&&CompositionElements(mark).Count()==1) {
                                    string articulation=CompositionElements(mark).First().LocalName;
                                    if(BrailleMusicEntry.Articulations.ContainsValue(articulation)&&
                                        (music.Articulation.Length==0||music.Articulation==articulation)) {
                                        music.Articulation=articulation;
                                        continue;
                                    }
                                }
                                notices.Add(mark.LocalName+" notation");
                            }
                            if(Child(item,"notehead")!=null) notices.Add("special noteheads");
                            if(Child(item,"accidental")!=null) {
                                string accidental=Inner(Child(item,"accidental"));
                                if(writtenTone!=null&&new[]{"sharp","flat","natural","double-sharp","sharp-sharp","flat-flat"}.Contains(accidental))
                                    writtenTone.WrittenAccidental=true;
                                else notices.Add("accidental display and cautionary signs");
                            }
                            break;
                        case "direction": case "sound":
                            var sound=item.LocalName=="sound"?item:Child(item,"sound");
                            var offset=Child(item,"offset");
                            if(sound!=null && sound.Attributes.Cast<XmlAttribute>().Any(a=>new[]{"dacapo","dalsegno","tocoda","fine","segno","coda"}.Contains(a.Name)))
                                throw new InvalidDataException("This score contains a D.C., D.S. or Coda route that an editable copy cannot preserve.");
                            string speed=Attribute(sound,"tempo");
                            if(!String.IsNullOrEmpty(speed)) {
                                decimal bpm=0;
                                bool supported=cursor==0 && (offset==null || offset.InnerText.Trim()=="0") &&
                                    Decimal.TryParse(speed,NumberStyles.Number,CultureInfo.InvariantCulture,out bpm) &&
                                    bpm==Decimal.Truncate(bpm) && bpm>=20 && bpm<=300;
                                ScoreComposer.Require(supported || forBraille, "A tempo change is outside the editable measure-start tempo range.");
                                if(supported) CompositionSetting(ref bar.Tempo,(int)bpm);
                            }
                            foreach(var detail in Children(item,"direction-type").SelectMany(n=>CompositionElements(n))) {
                                if(detail.LocalName=="metronome" && !String.IsNullOrEmpty(speed)) continue;
                                if(forBraille&&detail.LocalName=="harp-pedals"&&part.Kind=="Harp") {
                                    var pedals=Children(detail,"pedal-tuning").ToList();
                                    const string order="DCBEFGA";
                                    if(pedals.Count==7&&pedals.Select(p=>Inner(Child(p,"pedal-step"))).Distinct().Count()==7&&
                                        pedals.All(p=>Inner(Child(p,"pedal-step")).Length==1&&order.Contains(Inner(Child(p,"pedal-step")))&&
                                            new[]{"-1","0","1"}.Contains(Inner(Child(p,"pedal-alter"))))) {
                                        int at=cursor+(offset==null?0:CompositionTicks(item,"offset",divisions,true));
                                        string positions=String.Join(" ",pedals.OrderBy(p=>order.IndexOf(Inner(Child(p,"pedal-step"))))
                                            .Select(p=>Inner(Child(p,"pedal-step"))+Inner(Child(p,"pedal-alter"))));
                                        harpDiagrams.Add(Tuple.Create(at,CompositionInt(item,"staff",1),positions));
                                        continue;
                                    }
                                }
                                if(forBraille && detail.LocalName=="wedge" && part.Kind=="Piano") {
                                    string type=Attribute(detail,"type"), style=Attribute(detail,"line-type");
                                    if ((type=="crescendo"||type=="diminuendo"||type=="stop"||type=="continue") &&
                                        Attribute(detail,"niente")!="yes" && (style==""||style=="solid")) {
                                        int at=cursor+(offset==null?0:CompositionTicks(item,"offset",divisions,true));
                                        string number=Attribute(detail,"number");
                                        writtenWedges.Add(new WrittenWedge { Part=part.Id, Measure=m+1, Staff=CompositionInt(item,"staff",1),
                                            Tick=at, Number=number.Length==0?"1":number, Type=type });
                                        continue;
                                    }
                                }
                                if(detail.LocalName=="pedal" && part.Kind=="Piano") {
                                    string type=Attribute(detail,"type");
                                    int ticks=offset==null?0:CompositionTicks(item,"offset",divisions,true);
                                    if(type=="start"||type=="stop") {
                                        writtenPedal.Add(Tuple.Create(part.Id,m+1,CompositionInt(item,"staff",2),cursor+ticks,type=="start"));
                                        continue;
                                    }
                                }
                                string words=detail.LocalName=="words"?Inner(detail):"";
                                if(forBraille&&detail.LocalName=="words"&&String.IsNullOrWhiteSpace(words)) continue;
                                string dynamic=detail.LocalName=="dynamics" && CompositionElements(detail).Count()==1?CompositionElements(detail).First().LocalName:"";
                                if((words.Length>0||dynamic.Length>0) && (offset==null||forBraille)) {
                                    int at=cursor+(offset==null?0:CompositionTicks(item,"offset",divisions,true));
                                    pendingDirections.Add(Tuple.Create(at,CompositionInt(item,"staff",1),words,dynamic));
                                }
                                else notices.Add(detail.LocalName+" directions");
                            }
                            break;
                        case "barline":
                            var ending=Child(item,"ending");
                            if(ending!=null) {
                                ScoreComposer.Require(forBraille,"First and second endings cannot yet be copied into Composer.");
                                string type=Attribute(ending,"type"), location=Attribute(item,"location");
                                ScoreComposer.Require(type=="start"||type=="stop"||type=="discontinue","An alternate ending has an unsupported type.");
                                if(type=="start") {
                                    int next=location=="right"?m+1:m;
                                    ScoreComposer.Require(next<bars.Length,"An alternate ending starts outside the score.");
                                    if(!String.IsNullOrEmpty(bars[next].Volta))
                                        ScoreComposer.Require(bars[next].Volta==Attribute(ending,"number"),"Alternate ending numbers disagree between parts.");
                                    bars[next].Volta=Attribute(ending,"number");
                                    ScoreComposer.Require(!String.IsNullOrWhiteSpace(bars[next].Volta),"An alternate ending has no number.");
                                }
                            }
                            var repeat=Child(item,"repeat");
                            if(repeat!=null) {
                                string direction=Attribute(repeat,"direction");
                                ScoreComposer.Require(direction=="forward" || direction=="backward","A repeat has an unsupported direction.");
                                if(direction=="forward") bar.RepeatStart=true;
                                else {
                                    int times=2;
                                    if(!String.IsNullOrEmpty(Attribute(repeat,"times"))) ScoreComposer.Require(Int32.TryParse(Attribute(repeat,"times"),out times),"A repeat has an invalid play count.");
                                    ScoreComposer.Require(!bar.RepeatEnd || bar.RepeatCount==times,"Repeat play counts disagree between parts.");
                                    bar.RepeatEnd=true;bar.RepeatCount=times;
                                }
                            } else if(Child(item,"bar-style")!=null) {
                                string style=Inner(Child(item,"bar-style")),location=Attribute(item,"location");
                                if(forBraille&&(location==""||location=="right")&&(style=="light-light"||style=="light-heavy")) {
                                    string prior;
                                    ScoreComposer.Require(!brailleBarlines.TryGetValue(m+1,out prior)||prior==style,
                                        "The parts disagree on a double barline.");
                                    brailleBarlines[m+1]=style;
                                } else if(style!="regular"&&(m+1!=result.Settings.Measures||style!="light-heavy"))
                                    notices.Add("custom barline styles");
                            }
                            break;
                        case "print": break;
                        default: notices.Add(item.LocalName+" score details"); break;
                        }
                    }
                    foreach(var mark in harpDiagrams) {
                        var target=events.FirstOrDefault(e=>e.Staff==mark.Item2&&e.Beat==mark.Item1+1);
                        if(target==null||!String.IsNullOrEmpty(target.HarpPedals)) notices.Add("harp pedal directions between events");
                        else target.HarpPedals=mark.Item3;
                    }
                    foreach(var direction in pendingDirections) {
                        var onsets=events.Where(e=>e.Staff==direction.Item2&&e.Beat==direction.Item1+1);
                        var target=forBraille
                            ?onsets.OrderBy(e=>direction.Item4.Length>0&&e.Rest).ThenBy(e=>e.SuppliedRest).FirstOrDefault()
                            :onsets.FirstOrDefault();
                        if(target==null) {notices.Add("directions between notes");continue;}
                        if(direction.Item3.Length>0) target.Words=(target.Words+(forBraille?"\n":" ")+direction.Item3).Trim();
                        if(direction.Item4.Length>0) {
                            if(target.Dynamic.Length==0 && MusicalMarks.Valid(direction.Item4)) target.Dynamic=direction.Item4;
                            else if(!forBraille||target.Dynamic!=direction.Item4) notices.Add("additional dynamic signs at the same position");
                        }
                    }
                    lengths[m]=Math.Max(lengths[m],furthest);
                    result.Events.AddRange(events);
                    ScoreComposer.Require(result.Events.Count<=20000,"The score exceeds the editable event limit.");
                }
            }
            var settings=result.Settings;
            settings.Numerator=bars[0].Numerator>0?bars[0].Numerator:settings.Numerator;
            settings.Denominator=bars[0].Denominator>0?bars[0].Denominator:settings.Denominator;
            settings.KeyFifths=bars[0].KeyFifths??settings.KeyFifths;
            settings.Tempo=bars[0].Tempo>0?bars[0].Tempo:settings.Tempo;
            int meterTop=settings.Numerator, meterUnit=settings.Denominator, keyFifths=settings.KeyFifths, tempo=settings.Tempo;
            foreach(var bar in bars) {
                if(bar.Numerator==meterTop) bar.Numerator=0;
                else if(bar.Numerator>0) meterTop=bar.Numerator;
                if(bar.Denominator==meterUnit) bar.Denominator=0;
                else if(bar.Denominator>0) meterUnit=bar.Denominator;
                if(bar.KeyFifths==keyFifths) bar.KeyFifths=null;
                else if(bar.KeyFifths.HasValue) keyFifths=bar.KeyFifths.Value;
                if(bar.Tempo==tempo) bar.Tempo=0;
                else if(bar.Tempo>0) tempo=bar.Tempo;
            }
            result.Bars.AddRange(bars.Where(b=>b.Numerator!=0||b.Denominator!=0||b.KeyFifths.HasValue||b.Tempo!=0||b.RepeatStart||b.RepeatEnd||b.Volta.Length>0));
            if(Attribute(first[0],"implicit")=="yes" || Attribute(first[0],"number")=="0") {
                if(lengths[0]>0 && lengths[0]<ScoreComposer.BarLength(ScoreComposer.BarAt(result,1))) result.Settings.PickupTicks=lengths[0];
            }
            for(int i=0;i<lengths.Length;i++) ScoreComposer.Require(lengths[i]<=ScoreComposer.BarLength(ScoreComposer.BarAt(result,i+1)),
                "Music in measure "+(i+1)+" exceeds the supplied time signature.");
            foreach(var rest in fullRests) {
                ScoreComposer.Require(rest.Item1.Beat==1 && rest.Item2==ScoreComposer.BarLength(ScoreComposer.BarAt(result,rest.Item1.Measure)),
                    "A full-measure rest has an inconsistent duration.");
                // Unfilled lanes already export as whole-measure rests of the exact written length.
                if(rest.Item1.Words.Length>0||rest.Item1.Dynamic.Length>0) notices.Add("directions attached only to whole-measure rests");
            }
            var rests=new HashSet<ComposerEvent>(fullRests.Select(x=>x.Item1));
            result.Events.RemoveAll(rests.Contains);
            foreach(var music in result.Events) music.Beat=1+(music.Beat-1)*ScoreComposer.BarAt(result,music.Measure).Denominator/(ScoreComposer.Quarter*4m);
            if(tripletOpenings.Count>0||tripletClosings.Count>0)
                foreach(var lane in result.Events.GroupBy(entry=>Tuple.Create(entry.PartId,entry.Staff,entry.Voice,entry.Measure))) {
                    int position=0;
                    foreach(var entry in lane.OrderBy(entry=>entry.Beat)) {
                        if(entry.TupletActual==3&&entry.TupletNormal==2) {
                            if(tripletOpenings.Contains(entry)&&position!=0||tripletClosings.Contains(entry)&&position!=2)
                                notices.Add("triplet brackets with a different grouping");
                            position=(position+1)%3;
                        } else if(position!=0) {
                            notices.Add("triplets with mixed timing");
                            position=0;
                        }
                    }
                    if(position!=0) notices.Add("triplet brackets that cross a bar line or end early");
                }
            foreach(var lane in slurs.GroupBy(mark=>Tuple.Create(mark.Item1.PartId,mark.Item1.Staff,mark.Item1.Voice,mark.Item2))) {
                ComposerEvent from=null;
                foreach(var mark in lane.OrderBy(mark=>mark.Item1.Measure).ThenBy(mark=>mark.Item1.Beat).ThenByDescending(mark=>mark.Item3)) {
                    ComposerEvent note=mark.Item1;
                    if(mark.Item3=="start") {
                        if(from!=null) notices.Add("overlapping slur starts");
                        from=note;
                    } else if(from==null||from==note||from.Rest||note.Rest) {
                        notices.Add("unpaired slurs");
                        from=null;
                    } else {
                        if(!forBraille||!result.Spans.Any(span=>span.Kind=="slur"&&span.PartId==note.PartId&&span.Staff==note.Staff&&span.Voice==note.Voice&&
                            span.StartMeasure==from.Measure&&span.StartBeat==from.Beat&&span.EndMeasure==note.Measure&&span.EndBeat==note.Beat))
                            result.Spans.Add(new ComposerSpan{Id=ScoreComposer.Id(),Kind="slur",PartId=note.PartId,Staff=note.Staff,Voice=note.Voice,
                                StartMeasure=from.Measure,StartBeat=from.Beat,EndMeasure=note.Measure,EndBeat=note.Beat});
                        from=null;
                    }
                }
                if(from!=null) notices.Add("unpaired slurs");
            }
            foreach(var lane in writtenPedal.GroupBy(mark=>mark.Item1)) {
                Tuple<string,int,int,int,bool> down=null;
                foreach(var mark in lane.OrderBy(item=>item.Item2).ThenBy(item=>item.Item4)) {
                    if(mark.Item5) {
                        if(down!=null) notices.Add("overlapping pedal starts");
                        down=mark;
                        continue;
                    }
                    if(down==null||down.Item3!=mark.Item3||down.Item4<0||mark.Item4<0||
                        (down.Item2==mark.Item2&&down.Item4>=mark.Item4)||
                        down.Item4>ScoreComposer.BarLength(ScoreComposer.BarAt(result,down.Item2))||
                        mark.Item4>ScoreComposer.BarLength(ScoreComposer.BarAt(result,mark.Item2))) {
                        notices.Add("unpaired pedal directions");
                        down=null;
                        continue;
                    }
                    result.Spans.Add(new ComposerSpan{Id=ScoreComposer.Id(),Kind="pedal",PartId=lane.Key,Staff=mark.Item3,
                        StartMeasure=down.Item2,EndMeasure=mark.Item2,
                        StartBeat=1+down.Item4*ScoreComposer.BarAt(result,down.Item2).Denominator/(ScoreComposer.Quarter*4m),
                        EndBeat=1+mark.Item4*ScoreComposer.BarAt(result,mark.Item2).Denominator/(ScoreComposer.Quarter*4m)});
                    down=null;
                }
                if(down!=null) notices.Add("unpaired pedal directions");
            }
            AddWrittenWedges(result,writtenWedges,notices);
            ScoreComposer.Validate(result,forBraille);
            var starts=ScoreComposer.Starts(result);
            var byEnd=result.Events.Where(e=>e.Pitches.Any(p=>p.TieNext)).ToLookup(e=>Tuple.Create(e.PartId,e.Staff,e.Voice,ScoreComposer.Start(result,e,starts)+ScoreComposer.Duration(e.Duration,e.TupletActual,e.TupletNormal)));
            foreach(var stop in tieStops) {
                var e=stop.Item1;
                ScoreComposer.Require(byEnd[Tuple.Create(e.PartId,e.Staff,e.Voice,ScoreComposer.Start(result,e,starts))].Any(prior=>prior.Pitches.Any(p=>p.TieNext&&ScoreComposer.SameNote(p,stop.Item2))),
                    "A tie ends without a matching written start in measure "+e.Measure+".");
            }
            var review="Create a separate editable composition from "+result.Settings.Title+".\r\n\r\n"+
                result.Parts.Count+" parts, "+result.Settings.Measures+" measures, "+result.Events.Count+" editable notes, chords and rests.\r\n"+
                String.Join("\r\n",result.Parts.Select(p=>p.Name+": "+p.Kind))+"\r\n\r\nThe original remains available in Reader. Page layout, credits and source measure labels are separate from this editable music copy.";
            if(result.Settings.PickupTicks>0) review+="\r\nThe pickup is measure 1 in Composer.";
            if(notices.Count>0) review+="\r\n\r\nDetails left in the original: "+String.Join(", ",notices)+".";
            return new CompositionImport{Score=result,Review=review,UncopiedDetails=notices.ToArray(),BrailleBarlines=brailleBarlines};
        }

        private sealed class WrittenWedge
        {
            public string Part, Number, Type;
            public int Measure, Staff, Tick;
        }

        private static void AddWrittenWedges(ComposerDocument score, List<WrittenWedge> marks, SortedSet<string> notices)
        {
            if (marks.Count==0) return;
            var starts=ScoreComposer.Starts(score);
            foreach(var lane in marks.GroupBy(mark=>Tuple.Create(mark.Part,mark.Staff,mark.Number))) {
                var openings=new Queue<WrittenWedge>();
                var stopsAt=lane.Where(mark=>mark.Type=="stop").ToLookup(mark=>starts[mark.Measure-1]+mark.Tick);
                foreach(var mark in lane.OrderBy(mark=>starts[mark.Measure-1]+mark.Tick)
                    .ThenBy(mark=>mark.Type=="stop"?0:mark.Type=="continue"?2:1)) {
                    if(mark.Type=="continue") {
                        if(openings.Count==0) notices.Add("unpaired hairpin directions");
                        continue;
                    }
                    if(mark.Type!="stop") {
                        openings.Enqueue(mark);
                        continue;
                    }
                    long tick=starts[mark.Measure-1]+mark.Tick;
                    if(openings.Count>1&&stopsAt[tick].Count()<openings.Count) notices.Add("ambiguous overlapping hairpin directions");
                    var opening=openings.Count>0?openings.Dequeue():null;
                    if(opening==null||opening.Tick<0||mark.Tick<0||opening.Tick>starts[opening.Measure]-starts[opening.Measure-1]||
                        mark.Tick>starts[mark.Measure]-starts[mark.Measure-1]||starts[opening.Measure-1]+opening.Tick>=starts[mark.Measure-1]+mark.Tick) {
                        notices.Add("unpaired hairpin directions");
                        continue;
                    }
                    bool crescendo=opening.Type=="crescendo";
                    long from=starts[opening.Measure-1]+opening.Tick, until=starts[mark.Measure-1]+mark.Tick;
                    var voice=score.Events.Where(entry=>entry.PartId==mark.Part&&entry.Staff==mark.Staff&&!entry.Rest)
                        .Where(entry=>{long attack=ScoreComposer.Start(score,entry,starts);return attack>=from&&attack<until;})
                        .OrderBy(entry=>entry.Voice).Select(entry=>entry.Voice).FirstOrDefault();
                    score.Spans.Add(new ComposerSpan { Id=ScoreComposer.Id(), PartId=mark.Part, Staff=mark.Staff, Kind=opening.Type,
                        Voice=voice==0?1:voice,
                        StartMeasure=opening.Measure, StartBeat=1+opening.Tick*ScoreComposer.BarAt(score,opening.Measure).Denominator/(ScoreComposer.Quarter*4m),
                        EndMeasure=mark.Measure, EndBeat=1+mark.Tick*ScoreComposer.BarAt(score,mark.Measure).Denominator/(ScoreComposer.Quarter*4m),
                        FromDynamic=crescendo?"p":"f", ToDynamic=crescendo?"f":"p", HairpinOnly=true });
                }
                if(openings.Count>0) notices.Add("unpaired hairpin directions");
            }
        }

        private static bool DefaultStaffDetails(XmlNode details, ComposerPart part)
        {
            if (!ComposerInstruments.Fretted(part) || CompositionInt(details,"staff-lines",5)!=5 ||
                CompositionInt(details,"capo",0)!=0 || Attribute(details,"print-object")=="no" ||
                CompositionElements(details).Any(child=>!new[]{"staff-lines","staff-tuning","capo"}.Contains(child.LocalName))) return false;
            var tuning=Children(details,"staff-tuning").ToList();
            if(tuning.Count==0) return true;
            if(tuning.Count!=part.Tuning.Length) return false;
            var seen=new HashSet<int>();
            foreach(var entry in tuning) {
                int line;
                if (!Int32.TryParse(Attribute(entry,"line"),out line) || line<1 || line>part.Tuning.Length || !seen.Add(line)) return false;
                int alteration=CompositionInt(entry,"tuning-alter",0);
                if(alteration < -2 || alteration > 2) return false;
                string name=Inner(Child(entry,"tuning-step"))+new String(alteration<0?'b':'#',Math.Abs(alteration))+Inner(Child(entry,"tuning-octave"));
                if(name!=part.Tuning[part.Tuning.Length-line]) return false;
            }
            return true;
        }

        private static ComposerPart CompositionPart(XmlNode definition,int index) {
            string name=Inner(Child(definition,"part-name"));
            string instrument=Inner(Child(Child(definition,"score-instrument"),"instrument-name"));
            int program=CompositionInt(Child(definition,"midi-instrument"),"midi-program",0)-1;
            string label=(name+" "+instrument).ToLowerInvariant();
            string kind=label.Contains("bass guitar")||label.Contains("electric bass")?"Bass":
                ComposerInstruments.Kinds.FirstOrDefault(k=>k!="Percussion" && k!="Bass" && label.Contains(k.ToLowerInvariant()));
            if(kind==null && (label.Contains("vocal")||label.Contains("choir")||label.Contains("soprano")||label.Contains("tenor")||label.Contains("baritone"))) kind="Voice";
            if(kind==null) {
                if(program>=0&&program<=7)kind="Piano";
                else if(program==22)kind="Harmonica";
                else if(program>=24&&program<=30)kind="Guitar";
                else if(program>=32&&program<=39)kind="Bass";
                else if(program>=40&&program<=42)kind=new[]{"Violin","Viola","Cello"}[program-40];
                else if(program>=46&&program<=47)kind=program==46?"Harp":"Timpani";
                else if(program>=52&&program<=54)kind="Voice";
            }
            ScoreComposer.Require(kind!=null,"The instrument for "+name+" has no editable equivalent in Composer.");
            return new ComposerPart{Id="P"+(index+1),Name=String.IsNullOrWhiteSpace(name)?kind:name,Kind=kind,
                Clef=ComposerInstruments.DefaultClef(kind),Tuning=ComposerInstruments.DefaultTuning(kind),GuitarProgram=program>=26&&program<=30?program:24};
        }

        private static IEnumerable<XmlNode> CompositionElements(XmlNode node) {
            return node.ChildNodes.Cast<XmlNode>().Where(child=>child.NodeType==XmlNodeType.Element);
        }

        private static int CompositionInt(XmlNode node,string tag,int? fallback=null) {
            var child=Child(node,tag);
            if(child==null && fallback.HasValue) return fallback.Value;
            int value;
            if(!Int32.TryParse(Inner(child),NumberStyles.Integer,CultureInfo.InvariantCulture,out value)) throw new InvalidDataException("Missing or unsupported MusicXML "+tag+".");
            return value;
        }

        private static int CompositionTicks(XmlNode node,string tag,int divisions,bool signed=false) {
            decimal value;
            ScoreComposer.Require(Decimal.TryParse(Inner(Child(node,tag)),NumberStyles.Number,CultureInfo.InvariantCulture,out value) &&
                (signed || value>0) && Math.Abs(value)<=128m*divisions,"A written duration or offset is outside the supported range.");
            decimal ticks=value*ScoreComposer.Quarter/divisions;
            ScoreComposer.Require(ticks==Decimal.Truncate(ticks),"The score uses a beat subdivision that cannot be represented exactly.");
            return (int)ticks;
        }

        private static void CompositionSetting(ref int setting,int value) {
            ScoreComposer.Require(value>0 && (setting==0||setting==value),"The parts have conflicting time signatures or tempos.");
            setting=value;
        }

        private static string CompositionDuration(int ticks,int actual,int normal) {
            ScoreComposer.Require(actual>=1 && actual<=9 && normal>=1 && normal<=8,"The tuplet ratio cannot be represented.");
            for(int type=0;type<ScoreComposer.Durations.Length;type++)
                for(int dots=0;dots<ScoreComposer.DotPrefixes.Length;dots++)
                    if(ScoreComposer.WrittenTicks(type,dots,actual,normal)==ticks)
                        return ScoreComposer.DotPrefixes[dots]+ScoreComposer.Durations[type];
            throw new InvalidDataException("A written duration has no supported note value.");
        }
    }
}
