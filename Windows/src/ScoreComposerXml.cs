using System;using System.Collections.Generic;using System.Globalization;using System.IO;using System.Linq;using System.Text;using System.Xml;
namespace AccessibleGuitarTabReader {
public static class ComposerMusicXml {
    public const string ProjectField="SpeakTab authored score project";
    sealed class Piece {public int Ticks,Dots,Actual=1,Normal=1;public string Type;}
    static XmlElement E(XmlNode parent,string name,object value=null){var doc=parent as XmlDocument??parent.OwnerDocument;var e=doc.CreateElement(name);if(value!=null)e.InnerText=Convert.ToString(value,CultureInfo.InvariantCulture);parent.AppendChild(e);return e;}
    static void A(XmlElement e,string name,object value){e.SetAttribute(name,Convert.ToString(value,CultureInfo.InvariantCulture));}
    static List<Piece> Pieces(int ticks,int actual,int normal,bool gap){
        var options=new List<Piece>();var ratios=new List<int[]>{new[]{actual,normal}};
        if(gap)ratios.AddRange(new[]{new[]{3,2},new[]{5,4},new[]{7,4},new[]{9,8}});
        foreach(var ratio in ratios)for(int i=0;i<ScoreComposer.BaseTicks.Length;i++)for(int dots=0;dots<ScoreComposer.DotPrefixes.Length;dots++){
            decimal length=ScoreComposer.WrittenTicks(i,dots,ratio[0],ratio[1]);
            if(length==Decimal.Truncate(length))options.Add(new Piece{Ticks=(int)length,Type=ScoreComposer.Durations[i],Dots=dots,Actual=ratio[0],Normal=ratio[1]});
        }
        options=options.OrderByDescending(p=>p.Ticks).ThenBy(p=>p.Actual==p.Normal?0:1).ToList();var result=new List<Piece>();
        while(ticks>0){var p=options.FirstOrDefault(x=>x.Ticks<=ticks);ScoreComposer.Require(p!=null,"A note or gap cannot be notated exactly at this subdivision. Choose a supported beat subdivision.");result.Add(p);ticks-=p.Ticks;}return result;
    }
    public static string Export(ComposerDocument score){
        ScoreComposer.Validate(score);var doc=new XmlDocument();doc.AppendChild(doc.CreateXmlDeclaration("1.0","utf-8",null));var root=E(doc,"score-partwise");A(root,"version","4.0");E(E(root,"work"),"work-title",score.Settings.Title);
        var identification=E(root,"identification");E(E(identification,"encoding"),"software","SpeakTab score composer");var field=E(E(identification,"miscellaneous"),"miscellaneous-field",ComposerJson.Write(score));A(field,"name",ProjectField);
        var partList=E(root,"part-list");int channel=1;
        foreach(var part in score.Parts){var p=E(partList,"score-part");A(p,"id",part.Id);E(p,"part-name",part.Name);
            if(part.Kind=="Percussion"){var keys=score.Events.Where(e=>e.PartId==part.Id).SelectMany(e=>e.Pitches).Select(n=>n.PercussionKey).Distinct().OrderBy(k=>k).ToList();if(keys.Count==0)keys.Add(38);foreach(int key in keys){var instrument=E(p,"score-instrument");A(instrument,"id",part.Id+"_D"+key);E(instrument,"instrument-name",ComposerPercussion.Name(key));}foreach(int key in keys){var midi=E(p,"midi-instrument");A(midi,"id",part.Id+"_D"+key);E(midi,"midi-channel",10);E(midi,"midi-unpitched",key+1);}}
            else{var instrument=E(p,"score-instrument");A(instrument,"id",part.Id+"_I");E(instrument,"instrument-name",ComposerInstruments.PlaybackName(part));var midi=E(p,"midi-instrument");A(midi,"id",part.Id+"_I");if(channel==10)channel++;E(midi,"midi-channel",channel<=16?channel++:1);E(midi,"midi-program",ComposerInstruments.Program(part)+1);}}
        var starts=ScoreComposer.Starts(score);
        foreach(var part in score.Parts){var p=E(root,"part");A(p,"id",part.Id);var events=score.Events.Where(e=>e.PartId==part.Id).ToList();
            for(int number=1;number<=score.Settings.Measures;number++){
                var bar=ScoreComposer.BarAt(score,number);long begin=starts[number-1],end=starts[number];int length=(int)(end-begin);var measure=E(p,"measure");A(measure,"number",number);if(bar.PickupTicks>0)A(measure,"implicit","yes");
                var attributes=E(measure,"attributes");E(attributes,"divisions",ScoreComposer.Quarter);E(E(attributes,"key"),"fifths",bar.KeyFifths);var time=E(attributes,"time");E(time,"beats",bar.Numerator);E(time,"beat-type",bar.Denominator);
                if(number==1){if(ComposerInstruments.GrandStaff(part))E(attributes,"staves",2);int staves=ComposerInstruments.GrandStaff(part)?2:1;for(int staff=1;staff<=staves;staff++){var clef=E(attributes,"clef");if(staves>1)A(clef,"number",staff);E(clef,"sign",ComposerInstruments.Fretted(part)&&part.Tablature?"TAB":staff==2?"F":ComposerInstruments.ClefSign(part.Clef));if(part.Kind!="Percussion")E(clef,"line",ComposerInstruments.Fretted(part)&&part.Tablature?5:staff==2?4:ComposerInstruments.ClefLine(part.Clef));}
                    if(ComposerInstruments.Fretted(part)){
                        var details=E(attributes,"staff-details");E(details,"staff-lines",part.Tablature?ComposerInstruments.StringCount(part):5);
                        for(int line=1;line<=ComposerInstruments.StringCount(part);line++){string step;int alter,octave;ScoreComposer.Pitch(part.Tuning[ComposerInstruments.StringCount(part)-line],out step,out alter,out octave);var tuning=E(details,"staff-tuning");A(tuning,"line",line);E(tuning,"tuning-step",step);if(alter!=0)E(tuning,"tuning-alter",alter);E(tuning,"tuning-octave",octave);}if(part.Capo>0)E(details,"capo",part.Capo);
                        if(ComposerInstruments.OctaveStaff(part)){var trans=E(attributes,"transpose");E(trans,"diatonic",0);E(trans,"chromatic",0);E(trans,"octave-change",-1);}
                    }
                }
                var tempo=E(measure,"direction");var metronome=E(E(tempo,"direction-type"),"metronome");E(metronome,"beat-unit","quarter");E(metronome,"per-minute",bar.Tempo);A(E(tempo,"sound"),"tempo",bar.Tempo);
                if(!String.IsNullOrWhiteSpace(bar.Words))Words(measure,bar.Words,1);
                if(number==1&&ComposerInstruments.Fretted(part)&&part.Capo>0)Words(measure,"Capo "+part.Capo+". Fret numbers are relative to the capo.",1);
                ExpressiveEntry.WriteTempo(measure,bar);ComposerExpression.WriteDirections(measure,score,part,number);
                if(bar.RepeatStart){var line=E(measure,"barline");A(line,"location","left");A(E(line,"repeat"),"direction","forward");}
                bool firstLane=true;
                for(int staff=1;staff<=(ComposerInstruments.GrandStaff(part)?2:1);staff++){
                    var voices=events.Where(e=>e.Staff==staff).Select(e=>e.Voice).Distinct().OrderBy(v=>v).ToList();if(voices.Count==0)voices.Add(1);
                    foreach(int voice in voices){if(!firstLane)E(E(measure,"backup"),"duration",length);firstLane=false;int cursor=0;
                        var lane=events.Where(e=>e.Staff==staff&&e.Voice==voice).OrderBy(e=>ScoreComposer.Start(score,e,starts)).ToList();
                        foreach(var ev in lane){long at=ScoreComposer.Start(score,ev,starts);long finish=at+ScoreComposer.Duration(ev.Duration,ev.TupletActual,ev.TupletNormal);if(finish<=begin||at>=end)continue;
                            int offset=(int)Math.Max(0,at-begin);if(offset>cursor)Rest(measure,offset-cursor,staff,voice,false);
                            long cutStart=Math.Max(begin,at),cutEnd=Math.Min(end,finish);var pieces=Pieces((int)(cutEnd-cutStart),ev.TupletActual,ev.TupletNormal,false);int used=0;
                            if(cutStart==at){ComposerInstruments.WritePedals(measure,ev);if(!String.IsNullOrEmpty(ev.Words))Words(measure,ev.Words,staff);if(!String.IsNullOrEmpty(ev.ChordSymbol))Harmony(measure,ev.ChordSymbol,staff);if(!String.IsNullOrEmpty(ev.Dynamic)){var direction=E(measure,"direction");E(E(E(direction,"direction-type"),"dynamics"),ev.Dynamic);E(direction,"staff",staff);}}
                            foreach(var piece in pieces){if(ev.Rest){WriteRest(measure,piece,staff,voice,ev.SuppliedRest);if(ev.Fermata&&used+piece.Ticks==cutEnd-cutStart)E(E(measure.LastChild,"notations"),"fermata");}else{
                                    var previous=lane.FirstOrDefault(e=>ScoreComposer.Start(score,e,starts)+ScoreComposer.Duration(e.Duration,e.TupletActual,e.TupletNormal)==at);
                                    for(int noteIndex=0;noteIndex<ev.Pitches.Count;noteIndex++){
                                        var source=ev.Pitches[noteIndex];var note=E(measure,"note");if(noteIndex>0)E(note,"chord");if(part.Kind=="Percussion"){var unpitched=E(note,"unpitched");string place=ComposerPercussion.Display(source.PercussionKey);E(unpitched,"display-step",place.Substring(0,1));E(unpitched,"display-octave",place.Substring(1));}else{string step;int alter,octave;ScoreComposer.Pitch(source.Name,out step,out alter,out octave);if(ComposerInstruments.OctaveStaff(part))octave++;var pitch=E(note,"pitch");E(pitch,"step",step);if(alter!=0)E(pitch,"alter",alter);E(pitch,"octave",octave);}E(note,"duration",piece.Ticks);
                                        bool stop=cutStart+used>at||previous!=null&&previous.Pitches.Any(n=>ScoreComposer.SameNote(n,source)&&n.TieNext);bool start=cutStart+used+piece.Ticks<finish||source.TieNext;
                                        if(stop)A(E(note,"tie"),"type","stop");if(start)A(E(note,"tie"),"type","start");if(part.Kind=="Percussion")A(E(note,"instrument"),"id",part.Id+"_D"+source.PercussionKey);E(note,"voice",(staff-1)*8+voice);NoteType(note,piece);if(part.Kind=="Percussion"&&ComposerPercussion.CrossHead(source.PercussionKey))E(note,"notehead","x");E(note,"staff",staff);
                                        if(stop||start||source.String>0||!String.IsNullOrEmpty(ev.Articulation)&&cutStart+used==at){var notations=E(note,"notations");if(stop)A(E(notations,"tied"),"type","stop");if(start)A(E(notations,"tied"),"type","start");if(!String.IsNullOrEmpty(ev.Articulation)&&cutStart+used==at)E(E(notations,"articulations"),ev.Articulation);if(source.String>0){var technical=E(notations,"technical");E(technical,"string",source.String);E(technical,"fret",source.Fret);ComposerHarmonics.Write(technical,source);}}
                                        if(source.WrittenAccidental&&cutStart+used==at){
                                            string writtenStep;int writtenAlter,writtenOctave;ScoreComposer.Pitch(source.Name,out writtenStep,out writtenAlter,out writtenOctave);
                                            E(note,"accidental",new[]{"flat-flat","flat","natural","sharp","double-sharp"}[writtenAlter+2]);note.InsertBefore(note.LastChild,note["staff"]);
                                        }
                                        if(cutStart+used==at && noteIndex==0)ComposerLegato.Write(note,score,ev);ExpressiveEntry.WriteGesture(note,ev);ComposerInstruments.WriteNote(note,ev,source,cutStart+used==at,noteIndex==0);if(noteIndex==0)ComposerExpression.WriteNote(note,score,ev,cutStart+used==at,cutStart+used+piece.Ticks==finish);
                                        if(noteIndex==0&&ev.Fermata&&cutStart+used+piece.Ticks==finish)E(note["notations"]??E(note,"notations"),"fermata");
                                        if(cutStart+used==at&&!String.IsNullOrEmpty(ev.Arpeggio))
                                            E(note["notations"]??E(note,"notations"),"arpeggiate").SetAttribute("direction",ev.Arpeggio);
                                        if(noteIndex==0&&cutStart+used==at)foreach(var l in ev.Lyrics.OrderBy(l=>l.Verse)){var lyric=E(note,"lyric");A(lyric,"number",l.Verse);E(lyric,"syllabic",l.Syllabic);E(lyric,"text",l.Text);if(l.Extend)E(lyric,"extend");}
                                    }
                                }used+=piece.Ticks;
                            }
                            if((ev.Gesture??"").StartsWith("slide ") && cutEnd==finish){
                                var origin=(XmlElement)measure.LastChild;
                                ExpressiveEntry.WriteSlideArrival(measure,part,ev,(staff-1)*8+voice,staff);
                                var arrival=(XmlElement)measure.LastChild;
                                var finalPiece=pieces.Last();
                                int typeIndex=Array.IndexOf(ScoreComposer.Durations,finalPiece.Type);
                                if(typeIndex>=0 && typeIndex+1<ScoreComposer.Durations.Length && finalPiece.Ticks%2==0 && !ev.Pitches[0].TieNext){
                                    string shorter=ScoreComposer.Durations[typeIndex+1];string ticks=(finalPiece.Ticks/2).ToString(CultureInfo.InvariantCulture);
                                    origin["duration"].InnerText=ticks;origin["type"].InnerText=shorter;
                                    arrival.RemoveChild(arrival["grace"]);var duration=doc.CreateElement("duration");duration.InnerText=ticks;arrival.InsertBefore(duration,arrival["voice"]);arrival["type"].InnerText=shorter;
                                    foreach(XmlNode detail in origin.SelectNodes("dot|time-modification"))arrival.InsertBefore(detail.CloneNode(true),arrival["staff"]);
                                }
                            }
                            cursor=(int)(cutEnd-begin);
                        }
                        if(cursor<length)Rest(measure,length-cursor,staff,voice,cursor==0);
                    }
                }
                if(bar.RepeatEnd){var line=E(measure,"barline");A(line,"location","right");var repeat=E(line,"repeat");A(repeat,"direction","backward");A(repeat,"times",bar.RepeatCount);}
            }
        }
        var settings=new XmlWriterSettings{Indent=true,Encoding=new UTF8Encoding(false),OmitXmlDeclaration=false};using(var memory=new MemoryStream()){using(var writer=XmlWriter.Create(memory,settings))doc.Save(writer);return Encoding.UTF8.GetString(memory.ToArray());}
    }
    static void NoteType(XmlElement note,Piece piece){E(note,"type",piece.Type);for(int dot=0;dot<piece.Dots;dot++)E(note,"dot");if(piece.Actual!=piece.Normal){var mod=E(note,"time-modification");E(mod,"actual-notes",piece.Actual);E(mod,"normal-notes",piece.Normal);}}
    static void Rest(XmlElement measure,int ticks,int staff,int voice,bool whole){if(whole){var note=E(measure,"note");A(E(note,"rest"),"measure","yes");E(note,"duration",ticks);E(note,"voice",(staff-1)*8+voice);E(note,"staff",staff);}else foreach(var piece in Pieces(ticks,1,1,true))WriteRest(measure,piece,staff,voice,true);}
    static void WriteRest(XmlElement measure,Piece p,int staff,int voice,bool supplied){var note=E(measure,"note");if(supplied)A(note,"print-object","no");E(note,"rest");E(note,"duration",p.Ticks);E(note,"voice",(staff-1)*8+voice);NoteType(note,p);E(note,"staff",staff);}
    static void Words(XmlElement measure,string text,int staff){var d=E(measure,"direction");E(E(d,"direction-type"),"words",text);E(d,"staff",staff);}
    static void Harmony(XmlElement measure,string text,int staff){
        var m=System.Text.RegularExpressions.Regex.Match(text,@"^([A-G])([#b]?)(.*?)(?:/([A-G])([#b]?))?$");
        var kinds=new Dictionary<string,string>{{"","major"},{"m","minor"},{"min","minor"},{"maj","major"},{"7","dominant"},{"maj7","major-seventh"},{"m7","minor-seventh"},{"dim","diminished"},{"dim7","diminished-seventh"},{"m7b5","half-diminished"},{"aug","augmented"},{"sus2","suspended-second"},{"sus4","suspended-fourth"},{"6","major-sixth"},{"m6","minor-sixth"},{"9","dominant-ninth"},{"maj9","major-ninth"},{"m9","minor-ninth"},{"11","dominant-11th"},{"13","dominant-13th"}};
        string kind;if(!m.Success||!kinds.TryGetValue(m.Groups[3].Value,out kind)){Words(measure,"Chord symbol: "+text,staff);return;}var harmony=E(measure,"harmony");var root=E(harmony,"root");E(root,"root-step",m.Groups[1].Value);if(m.Groups[2].Length>0)E(root,"root-alter",m.Groups[2].Value=="#"?1:-1);A(E(harmony,"kind",kind),"text",m.Groups[3].Value);if(m.Groups[4].Length>0){var bass=E(harmony,"bass");E(bass,"bass-step",m.Groups[4].Value);if(m.Groups[5].Length>0)E(bass,"bass-alter",m.Groups[5].Value=="#"?1:-1);}E(harmony,"staff",staff);
    }
    public static ComposerDocument ReadProject(string path){
        var info=new FileInfo(path);ScoreComposer.Require(info.Exists&&info.Length<=64000000,"Project file is missing or larger than 64 MB.");string text=File.ReadAllText(path);ComposerDocument score;
        if(text.TrimStart().StartsWith("<",StringComparison.Ordinal)){
            var settings=new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=64000000};var doc=new XmlDocument{XmlResolver=null};using(var reader=XmlReader.Create(new StringReader(text),settings))doc.Load(reader);
            var field=doc.SelectSingleNode("score-partwise/identification/miscellaneous/miscellaneous-field[@name='"+ProjectField+"']");ScoreComposer.Require(field!=null,"This MusicXML was not saved by the score composer. Open it in the existing reader; arbitrary imported-score editing is not yet supported here.");score=ComposerJson.Read<ComposerDocument>(field.InnerText);
            var fresh=new XmlDocument();fresh.LoadXml(Export(score));
            string actual=String.Join("",doc.SelectNodes("score-partwise/part-list|score-partwise/part").Cast<XmlNode>().Select(n=>n.OuterXml));
            string expected=String.Join("",fresh.SelectNodes("score-partwise/part-list|score-partwise/part").Cast<XmlNode>().Select(n=>n.OuterXml));
            ScoreComposer.Require(actual==expected,"This MusicXML has changed outside the composer. Its embedded project may be outdated. Open the MusicXML in the reader or open the original .speaktabscore project; outside edits will not be silently discarded.");
        }else {var data=ComposerJson.Serializer().DeserializeObject(text) as System.Collections.Generic.Dictionary<string,object>;if(data!=null&&data.ContainsKey("Format")){ComposerWorkspace workspace;return ComposerWorkspaceStore.Read(path,out workspace);}score=ComposerJson.Read<ComposerDocument>(text);}
        ScoreComposer.Validate(score);return score;
    }
    public static void SaveProject(string path,ComposerDocument score){ScoreComposer.Validate(score);AtomicWrite(path,ComposerJson.Write(score));}
    public static void AtomicWrite(string path,string text){string full=Path.GetFullPath(path);string temporary=full+".writing-"+Guid.NewGuid().ToString("N");try{File.WriteAllText(temporary,text,new UTF8Encoding(false));if(File.Exists(full))File.Replace(temporary,full,full+".backup",true);else File.Move(temporary,full);}finally{if(File.Exists(temporary))File.Delete(temporary);}}
}
}
