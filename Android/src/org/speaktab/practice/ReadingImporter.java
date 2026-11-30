package org.speaktab.practice;

import java.io.*;
import java.nio.*;
import java.nio.charset.*;
import java.security.*;
import java.util.*;
import java.util.regex.*;
import java.util.zip.*;
import javax.xml.parsers.*;
import org.w3c.dom.*;
import alphaTab.importer.ScoreLoader;
import alphaTab.core.ecmaScript.Uint8Array;
import alphaTab.model.*;

/** All imports run locally. No source file is modified. */
public final class ReadingImporter {
 public static final int MAX_FILE=8*1024*1024;
 public static final String HEADER="# SPEAKTAB SAVED READING 1", MARKER="\n## REOPENABLE READING DATA\n";
 public static byte[] readBounded(InputStream in,int max)throws IOException{ByteArrayOutputStream b=new ByteArrayOutputStream();byte[] block=new byte[16384];for(int n;(n=in.read(block))!=-1;){if(b.size()+n>max)throw new IOException("The file size limit is "+(max/1024/1024)+" MB.");b.write(block,0,n);}return b.toByteArray();}
 public static String decode(byte[] b)throws Exception{
  int offset=0;Charset c=StandardCharsets.UTF_8;
  if(b.length>=3&&(b[0]&255)==239&&(b[1]&255)==187&&(b[2]&255)==191)offset=3;
  else if(b.length>=2&&(b[0]&255)==255&&(b[1]&255)==254){c=StandardCharsets.UTF_16LE;offset=2;}
  else if(b.length>=2&&(b[0]&255)==254&&(b[1]&255)==255){c=StandardCharsets.UTF_16BE;offset=2;}
  try{return c.newDecoder().onMalformedInput(CodingErrorAction.REPORT).onUnmappableCharacter(CodingErrorAction.REPORT).decode(ByteBuffer.wrap(b,offset,b.length-offset)).toString();}catch(CharacterCodingException e){throw new IOException("Text encoding was not recognized. Export the reading as UTF-8 text or Markdown.");}
 }
 public static ArrayList<Reading> load(byte[] bytes,String name)throws Exception{
  if(bytes.length==0||bytes.length>MAX_FILE)throw new IOException("Choose a nonempty file up to 8 MB.");
  String ext=name.toLowerCase(Locale.ROOT);ArrayList<Reading> result;
  if(ext.endsWith(".gp")||ext.endsWith(".gpx")||ext.matches(".*\\.gp[345]$")||ext.endsWith(".xml")||ext.endsWith(".musicxml")||ext.endsWith(".mxl"))result=score(bytes,name);
  else if(ext.endsWith(".txt")||ext.endsWith(".md")){String text=decode(bytes);result=new ArrayList<>();result.add(text.startsWith(HEADER)?saved(text,name):text(text,name));}
  else throw new IOException("Choose a supported Guitar Pro, MusicXML, PDF, text or Markdown file, or an exported Android composer project (.speaktab-android-score).");
  String digest=hex(MessageDigest.getInstance("SHA-256").digest(bytes));
  for(int i=0;i<result.size();i++){Reading r=result.get(i);r.id=digest+"-"+i;r.originalName=name;if(!ScorePracticeText.supported(name))r.presentationVersion=ScorePracticeText.VERSION;if(r.positions.isEmpty())throw new IOException("No readable positions were found in this file.");}
  return result;
 }
 private static String hex(byte[] bytes){StringBuilder s=new StringBuilder();for(byte b:bytes)s.append(String.format(Locale.ROOT,"%02x",b&255));return s.toString();}
 static Element child(Element e,String name){if(e==null)return null;for(Node n=e.getFirstChild();n!=null;n=n.getNextSibling())if(n instanceof Element&&n.getNodeName().equals(name))return (Element)n;return null;}
 static String value(Element e,String name){Element n=child(e,name);return n==null?"":n.getTextContent();}
 static org.w3c.dom.Document xml(byte[] b)throws Exception{
  String text=decode(b);if(Pattern.compile("<!\\s*(DOCTYPE|ENTITY)\\b",Pattern.CASE_INSENSITIVE).matcher(text).find())throw new IOException("Saved reading XML must not contain a document type or entity definition.");
  DocumentBuilderFactory f=DocumentBuilderFactory.newInstance();f.setNamespaceAware(false);f.setExpandEntityReferences(false);
  DocumentBuilder p=f.newDocumentBuilder();p.setEntityResolver((publicId,systemId)->new org.xml.sax.InputSource(new StringReader("")));return p.parse(new org.xml.sax.InputSource(new StringReader(text)));
 }
 static Reading saved(String original,String name)throws Exception{
  String normalized=original.replace("\r\n","\n");int at=normalized.lastIndexOf(MARKER);if(at<0)throw new IOException("Saved reading data is missing. Import a complete saved reading or a clean text export.");
  Element root=savedRoot(normalized,at);
  String report=normalized.substring(HEADER.length()+1,at).stripTrailing();Reading r=text(DesktopPractice.musicalReport(report),name,false);r.fullText=report;Element chart=child(root,"Chart");String title=value(chart,"Title");if(!title.isEmpty())r.title=title;
  String notice=value(chart,"ImportNotice");if(!notice.isEmpty()&&!r.introduction.contains(notice))r.introduction+="\n"+notice;
  if(r.positions.size()==1&&r.positions.get(0).measure.isEmpty()&&chart!=null){
   Element beats=child(chart,"Beats");if(beats!=null){r.positions.clear();int ordinal=-1;String last="";for(Node n=beats.getFirstChild();n!=null;n=n.getNextSibling())if(n instanceof Element){Element b=(Element)n;String m=value(b,"Bar"),beat=value(b,"Beat");if(!last.equals(m)){ordinal++;last=m;}String detail=value(b,"Detail");if(detail.isEmpty())detail=value(b,"SpokenText");Reading.Position p=new Reading.Position(ordinal,m,beat,detail);r.positions.add(p);}}
  }
  DesktopPractice.restore(r,chart,child(root,"Workspace"));
  r.introduction="Imported SpeakTab reading. Check the saved place, position notes and bookmarks. Notes without a matching beat are in General practice notes.\n"+r.introduction;
  r.openingFacts=savedOpeningFacts(root);if(!r.openingFacts.isEmpty())r.readingIntroduction=r.openingFacts+"\n"+r.introduction;
  return r;
 }
 static Element savedRoot(String normalized,int at)throws Exception{
  String encoded=normalized.substring(at+MARKER.length()).trim();byte[] data=Base64.getMimeDecoder().decode(encoded);Element root=xml(data).getDocumentElement();if(!root.getNodeName().equals("SavedReadingData")||!value(root,"Version").equals("1"))throw new IOException("Unsupported saved reading data.");
  return root;
 }
 static String savedOpeningFacts(Element root){
  String source=value(root,"SourceText").split("(?m)^(?:Measure |M\\d|Bar )",2)[0];
  Matcher match=Pattern.compile("(?im)^Capo at fret (\\d+)\\.?[ \\t]*$").matcher(source);
  if(!match.find())return "";int capo;try{capo=Integer.parseInt(match.group(1));}catch(Exception e){return "";}
  if(capo<0||capo>36)return "";String capoText=capo==0?"No capo.":"Capo at fret "+capo+".";
  // Windows GP saved Tuning contains capo-adjusted playback pitches. Only the
  // documented GP source path plus an explicit saved capo authorizes inversion.
  if(!value(root,"SourceExtension").toLowerCase(Locale.ROOT).matches("\\.(gp[345]?|gpx)"))return capoText;
  Element tuning=child(root,"Tuning");if(tuning==null)return capoText;ArrayList<String> pitches=new ArrayList<>();
  try{for(Node n=tuning.getFirstChild();n!=null;n=n.getNextSibling())if(n instanceof Element&&n.getNodeName().equals("int")){int midi=Integer.parseInt(n.getTextContent().trim())-capo;if(midi<0||midi>127)return capoText;pitches.add(pitch(midi));}}catch(Exception e){return capoText;}
  if(pitches.isEmpty()||pitches.size()>16)return capoText;
  return "Tuning before capo, strings 1 to "+pitches.size()+": "+String.join(", ",pitches)+".\n"+capoText;
 }
 private static final Pattern MEASURE=Pattern.compile("^(?:#{1,3}\\s*)?(?:M|Measure\\s+)(\\d+[A-Za-z]?)(?:[,. :]*)$",Pattern.CASE_INSENSITIVE);
 private static final Pattern POSITION=Pattern.compile("^(?:#{1,3}\\s*)?(?:(?:M|Measure\\s+)(\\d+[A-Za-z]?)[,. :]*\\s*)?(?:B|Beat\\s+)(\\d+(?:\\.\\d+)?)(.*)$",Pattern.CASE_INSENSITIVE);
 static Reading text(String original,String name)throws Exception{return text(original,name,true);}
 private static Reading text(String original,String name,boolean chartEnabled)throws Exception{
  if(original.indexOf('\0')>=0)throw new IOException("This file contains binary data. Choose a text reading or a supported music file.");Reading r=new Reading();r.title=name;r.fullText=original;String measure="";int ordinal=-1;Reading.Position current=null;StringBuilder intro=new StringBuilder();boolean note=false;int sourcePosition=-1;
  for(String line:original.replace("\r","").split("\n",-1)){
   if(line.startsWith("<!-- speaktab-reading:"))continue;
   Matcher marker=Pattern.compile("^<!-- speaktab-position: (\\d+) -->$").matcher(line);
   if(marker.matches()){sourcePosition=Integer.parseInt(marker.group(1));if(current!=null)current.sourceKey=String.valueOf(sourcePosition);continue;}
   if(line.equals("<!-- speaktab-note:start -->")){note=true;continue;}if(line.equals("<!-- speaktab-note:end -->")){note=false;continue;}
   if(note&&current!=null){current.note+=(current.note.isEmpty()?"":"\n")+line;continue;}
   String cleaned=line.trim();Matcher m=MEASURE.matcher(cleaned),p=POSITION.matcher(cleaned);
   if(m.matches()){if(!measure.equals(m.group(1))){ordinal++;measure=m.group(1);}current=null;continue;}
   if(p.matches()&&(!measure.isEmpty()||p.group(1)!=null)){
    if(p.group(1)!=null&&!p.group(1).equals(measure)){ordinal++;measure=p.group(1);}
    current=new Reading.Position(Math.max(0,ordinal),measure,p.group(2),p.group(3).replaceFirst("^[.:, ]+", ""));r.positions.add(current);continue;
   }
   if(current!=null)current.text+=(current.text.isEmpty()?"":"\n")+line;else intro.append(line).append('\n');
  }
  r.introduction=intro.toString().stripTrailing();if(r.positions.isEmpty()){
   ArrayList<Reading.Position> chart=chartEnabled?ChartText.positions(original):new ArrayList<>();
   if(!chart.isEmpty()){r.positions.addAll(chart);r.introduction="Text chord chart. Chart line labels and chord order follow the supplied text; no measures, beats, notes or durations were inferred. The full original text remains available.";}
   else {r.positions.add(new Reading.Position(0,"","",original));r.introduction="This text has no recognized measure and beat labels. Full text is available as one passage.";}
  }else if(chartEnabled)for(Reading.Position position:r.positions)ChartText.annotate(position);
  return r;
 }
 static ArrayList<Reading> score(byte[] bytes,String name)throws Exception{
  ArrayList<ArrayList<String>> sourceLabels=musicXmlLabels(bytes,name),writtenMajorKeys=musicXmlMajorTonics(bytes,name);SourceNotation sourceNotation=SourceNotation.load(bytes,name);WrittenPitchSpelling writtenPitches=WrittenPitchSpelling.load(bytes,name);
  byte[] decoder=HarmonicXml.decoderBytes(bytes);if(name.toLowerCase(Locale.ROOT).matches(".*\\.(xml|musicxml|mxl)$"))decoder=MusicXmlTools.decoderInput(MusicXmlTools.source(decoder,name));Uint8Array input=new Uint8Array((double)decoder.length);for(int i=0;i<decoder.length;i++)input.set(i,decoder[i]&255);
  Score score=ScoreLoader.loadScoreFromBytes(input,null);HarmonicXml.apply(bytes,score);ArrayList<Reading> readings=new ArrayList<>();int trackIndex=0;
  for(Track track:score.getTracks()){
   Reading r=new Reading();r.sourceTrackIndex=trackIndex;r.title=(score.getTitle().isEmpty()?name:score.getTitle())+" — "+(track.getName().isEmpty()?"Part "+(trackIndex+1):track.getName());
   StringBuilder intro=new StringBuilder("Part: "+track.getName()+".\nArtist: "+score.getArtist()+"\nTempo: "+num(score.getTempo())+" quarter notes per minute.\n");
   intro.append(score.getNotices()).append('\n').append(score.getInstructions()).append('\n');
   intro.append("Prototype import using alphaTab 1.8.4. Positions and lengths use quarter-note beats. ").append(sourceLabels.isEmpty()?"Measures are numbered in file order. ":"MusicXML measure labels are retained. ").append("Original file retained. Some source directions, spelling and formatting may differ; musical completeness has not been verified.\n");
   TreeMap<String,Reading.Position> positions=new TreeMap<>();ScorePracticeText practice=new ScorePracticeText();practice.sourceLengths=SourceNoteLengths.load(bytes,name,track);practice.guitarPro=name.toLowerCase(Locale.ROOT).matches(".*\\.(gp[345]?|gpx)$");TreeMap<String,String> details=new TreeMap<>();
   for(Staff staff:track.getStaves()){
    int si=(int)staff.getIndex();if(ScorePracticeText.vocal(track))intro.append("Vocal staff ").append(si+1).append(". ");else intro.append("Staff ").append(si+1).append(ScorePracticeText.fretted(track)?": capo "+num(staff.getCapo())+". ":". ");
    if(staff.getTuning().getLength()>0&&ScorePracticeText.fretted(track)){intro.append("Tuning high to low: ");for(int i=0;i<staff.getTuning().getLength();i++)intro.append(pitch((int)staff.getTuning().get(i))).append(i+1<staff.getTuning().getLength()?", ":". ");}intro.append('\n');
    for(Bar bar:staff.getBars()){
     int mi=(int)bar.getIndex();MasterBar mb=bar.getMasterBar();
     for(Voice voice:bar.getVoices())for(Beat b:voice.getBeats()){
      if(b.isEmpty())continue;String key=String.format(Locale.ROOT,"%08d:%012.3f",mi,b.getDisplayStart());Reading.Position p=positions.get(key);
      if(p==null){String label=trackIndex<sourceLabels.size()&&mi<sourceLabels.get(trackIndex).size()?sourceLabels.get(trackIndex).get(mi):String.valueOf(mi+1);p=new Reading.Position(mi,label,num(1+b.getDisplayStart()/960),"");p.writtenTonic=trackIndex<writtenMajorKeys.size()&&mi<writtenMajorKeys.get(trackIndex).size()?writtenMajorKeys.get(trackIndex).get(mi):!name.toLowerCase(Locale.ROOT).matches(".*\\.(xml|musicxml|mxl)$")&&mb.getKeySignatureType()==KeySignatureType.Major?NashvilleNumbers.tonicForFifths(mb.getKeySignature().getValue()):"";positions.put(key,p);}
      practice.add(key,b,mb);
      for(Note written:b.getNotes())if(!written.isDead()&&!written.isPercussion()){
       String spelling=writtenPitches.name(trackIndex,mi,b.getDisplayStart()/960,si+1,(int)written.getRealValue());
       if(!spelling.isEmpty())practice.writtenNames.put(written,spelling);
      }
      if(b.getHasChord())p.chordName=b.getChord().getName();
      String suppliedLyric=GuitarReadingText.lyrics(b);if(!suppliedLyric.isEmpty()&&!Arrays.asList(p.lyricText.split(" / ")).contains(suppliedLyric))p.lyricText+=(p.lyricText.isEmpty()?"":" / ")+suppliedLyric;
      ArrayList<String> marks=new ArrayList<>();if(practice.guitarPro){String d=GuitarReadingText.dynamic(b),g=GuitarReadingText.gradual(b);if(!d.isEmpty())marks.add("Dynamics: "+d);if(!g.isEmpty())marks.add(g);}
      if(b.getText()!=null&&!b.getText().isEmpty())marks.add(b.getText());for(Note marked:b.getNotes()){if(marked.isLetRing())marks.add("let ring");String cues=GuitarReadingText.techniques(marked,false);if(!cues.isEmpty())marks.add(cues.substring(2));}
      if(!marks.isEmpty())p.markingText+=(p.markingText.isEmpty()?"":"\n")+String.join(". ",marks);
      p.detailText+=(p.detailText.isEmpty()?"":"\n")+GuitarReadingText.fullBeat(b,practice.sourceLengths,practice.writtenNames);
      ArrayList<int[]> stringOffsets=new ArrayList<>();StringBuilder s=new StringBuilder();s.append("Staff ").append(si+1).append(", voice ").append((int)voice.getIndex()+1).append(": ");
      if(b.isRest())s.append("Rest, ").append(num(b.getDisplayDuration()/960)).append(" quarter-note beats. ");
      for(Note n:b.getNotes()){
       if(n.isDead())s.append("Muted note");else if(n.isPercussion())s.append(ScorePracticeText.percussionName(n));else s.append(practice.pitchName(n));
       if(n.isStringed()&&ScorePracticeText.fretted(track)){s.append(", string ");int offset=s.length();s.append(num(n.getString()));stringOffsets.add(new int[]{offset,s.length(),ScorePracticeText.stringNumber(n)});s.append(", fret ").append(num(n.getFret()));}
       s.append(", ").append(num(b.getDisplayDuration()/960)).append(" quarter-note beats");
       if(n.isTieDestination())s.append(", tie continuation");if(n.isTieOrigin())s.append(", tied onward, complete tied length ").append(num(tiedLength(n))).append(" quarter-note beats");if(n.isPalmMute())s.append(", palm mute");if(n.isLetRing())s.append(", let ring");if(n.isHammerPullOrigin())s.append(", hammer-on or pull-off");if(n.isHammerPullDestination())s.append(", hammer-on or pull-off arrival");if(n.isHarmonic())s.append(", harmonic ").append(n.getHarmonicType());if(n.getHasBend())s.append(", bend ").append(n.getBendType());if(n.isStaccato())s.append(", staccato");if(n.isTrill())s.append(", trill");if(n.getSlideOutType().getValue()!=0||n.getSlideInType().getValue()!=0)s.append(", slide");if(n.getVibrato().getValue()!=0)s.append(", vibrato");if(n.getOrnament().getValue()!=0)s.append(", ").append(n.getOrnament());s.append(". ");
      }
      if(b.getGraceType().getValue()!=0)s.append("Grace notes. ");if(b.getHasChord())s.append("Chord: ").append(b.getChord().getName()).append(". ");if(b.getText()!=null&&!b.getText().isEmpty())s.append(b.getText()).append(". ");if(b.getLyrics()!=null)for(String lyric:b.getLyrics())if(lyric!=null&&!lyric.isEmpty())s.append("Lyrics: ").append(lyric).append(". ");if(b.getBrushType().getValue()!=0)s.append("Brush: ").append(b.getBrushType()).append(". ");if(b.getPickStroke().getValue()!=0)s.append("Pick stroke: ").append(b.getPickStroke()).append(". ");
      if(b.getIndex()==0){s.append("Time ").append(num(mb.getTimeSignatureNumerator())).append('/').append(num(mb.getTimeSignatureDenominator())).append(". ");if(mb.isRepeatStart())s.append("Repeat starts. ");if(mb.isRepeatEnd())s.append("Repeat ends, total plays ").append(num(mb.getRepeatCount())).append(". ");if(mb.getSection()!=null)s.append("Section: ").append(mb.getSection().getText()).append(". ");}
      StringBuilder physical=new StringBuilder(s.toString());for(int i=stringOffsets.size()-1;i>=0;i--){int[] offset=stringOffsets.get(i);physical.replace(offset[0],offset[1],String.valueOf(offset[2]));}details.put(key,details.getOrDefault(key,"")+(details.containsKey(key)?"\n":"")+physical.toString().trim());
      p.text+=(p.text.isEmpty()?"":"\n")+s.toString().trim();
     }
    }
   }
r.introduction=intro.toString();r.positions.addAll(positions.values());StringBuilder full=new StringBuilder(r.title+"\n"+r.introduction+"\n");for(Reading.Position p:r.positions)full.append(p.label()).append(": ").append(p.text).append('\n');r.fullText=full.toString();r.openingFacts=ScorePracticeText.openingFacts(track);r.readingIntroduction=practice.introduction(score,track);if(ScorePracticeText.vocal(track)&&r.positions.stream().noneMatch(pos->!pos.lyricText.isEmpty()))r.readingIntroduction+="\nNo lyric syllables were supplied for this vocal part in the decoded score.";if(practice.guitarPro)for(int i=0;i<r.positions.size();i++)r.positions.get(i).likelyWord=GuitarLyricWords.infer(r.positions,i);StringBuilder quiet=new StringBuilder(r.title+"\n"+r.readingIntroduction+"\n");for(Map.Entry<String,Reading.Position> entry:positions.entrySet()){Reading.Position p=entry.getValue();String boundary=practice.boundaries(entry.getKey());if(!boundary.isEmpty())p.markingText+=(p.markingText.isEmpty()?"":"\n")+boundary;Set<String> expression=practice.expressionCues(entry.getKey());if(!expression.isEmpty())p.detailText+="\n"+String.join("\n",expression);p.readingText=practice.text(entry.getKey());p.pairText=practice.pairs(entry.getKey());p.quietTieOnly=practice.quietTieOnly(entry.getKey());if(!p.quietTieOnly)quiet.append(p.label()).append(": ").append(p.readingText).append('\n');}r.practiceFullText=quiet.toString();StringBuilder detail=new StringBuilder(r.title+"\n"+r.introduction+"\n");for(Map.Entry<String,Reading.Position> entry:positions.entrySet())detail.append(entry.getValue().label()).append(": ").append(entry.getValue().detailText).append('\n');r.detailedFullText=detail.toString();r.presentationVersion=ScorePracticeText.VERSION;WrittenKeySignature.apply(bytes,name,trackIndex,r);sourceNotation.apply(trackIndex,r);if(!r.positions.isEmpty())readings.add(r);trackIndex++;
  }
  return readings;
 }
 /** An omitted key is unknown; a supplied minor key is not silently treated as a major tonic. */
 static ArrayList<ArrayList<String>> musicXmlMajorTonics(byte[] bytes,String name)throws Exception{
  ArrayList<ArrayList<String>> parts=new ArrayList<>();if(!name.toLowerCase(Locale.ROOT).matches(".*\\.(xml|musicxml|mxl)$"))return parts;
  org.w3c.dom.Document source=MusicXmlTools.source(bytes,name);
  for(Element part:MusicXmlTools.children(source.getDocumentElement(),"part")){
   ArrayList<String> tonics=new ArrayList<>();String current="";
   for(Element measure:MusicXmlTools.children(part,"measure")){
    for(Element attributes:MusicXmlTools.children(measure,"attributes"))for(Element key:MusicXmlTools.children(attributes,"key")){
     String mode=value(key,"mode").trim().toLowerCase(Locale.ROOT);int fifths;
     try{fifths=Integer.parseInt(value(key,"fifths").trim());}catch(Exception e){current="";continue;}
     current=(mode.isEmpty()||mode.equals("major"))?NashvilleNumbers.tonicForFifths(fifths):"";
    }
    tonics.add(current);
   }
   parts.add(tonics);
  }
  return parts;
 }
 static double tiedLength(Note note){double total=0;HashSet<Note> seen=new HashSet<>();while(note!=null&&seen.add(note)&&seen.size()<10000){total+=note.getBeat().getDisplayDuration()/960;note=note.getTieDestination();}return total;}
 static ArrayList<ArrayList<String>> musicXmlLabels(byte[] bytes,String name)throws Exception{
  ArrayList<ArrayList<String>> labels=new ArrayList<>();if(!name.toLowerCase(Locale.ROOT).matches(".*\\.(xml|musicxml|mxl)$"))return labels;
  byte[] source=bytes;
  if(name.toLowerCase(Locale.ROOT).endsWith(".mxl")){
   HashMap<String,byte[]> entries=new HashMap<>();int total=0;
   try(ZipInputStream z=new ZipInputStream(new ByteArrayInputStream(bytes))){for(ZipEntry e;(e=z.getNextEntry())!=null;){if(e.isDirectory())continue;byte[] data=readBounded(z,32*1024*1024);total+=data.length;if(total>32*1024*1024)throw new IOException("Expanded MusicXML exceeds 32 MB.");entries.put(e.getName(),data);}}
   byte[] container=entries.get("META-INF/container.xml");if(container==null)throw new IOException("Compressed MusicXML has no container description.");NodeList roots=xml(container).getElementsByTagName("rootfile");if(roots.getLength()==0)throw new IOException("Compressed MusicXML has no score root.");source=entries.get(((Element)roots.item(0)).getAttribute("full-path"));if(source==null)throw new IOException("Compressed MusicXML score root was not found.");
  }
  // A standard MusicXML external DTD declaration is optional. Remove that declaration only;
  // entity definitions are rejected, and no external resource is fetched.
  String text=decode(source);if(text.contains("<!ENTITY")||text.matches("(?s).*<!DOCTYPE[^>]*\\[.*"))throw new IOException("MusicXML entity definitions are not supported.");text=text.replaceFirst("(?s)<!DOCTYPE[^>]*>","");Element root=xml(text.getBytes(StandardCharsets.UTF_8)).getDocumentElement();
  if(root.getNodeName().equals("score-partwise"))for(Node n=root.getFirstChild();n!=null;n=n.getNextSibling())if(n instanceof Element&&n.getNodeName().equals("part")){ArrayList<String> measures=new ArrayList<>();for(Node m=n.getFirstChild();m!=null;m=m.getNextSibling())if(m instanceof Element&&m.getNodeName().equals("measure")){String number=((Element)m).getAttribute("number");measures.add(number.isEmpty()?String.valueOf(measures.size()+1):number);}labels.add(measures);}
  return labels;
 }
 static String num(double d){return java.math.BigDecimal.valueOf(d).stripTrailingZeros().toPlainString();}
 static String pitch(int midi){String[] names={"C","C sharp","D","D sharp","E","F","F sharp","G","G sharp","A","A sharp","B"};return names[Math.floorMod(midi,12)]+(Math.floorDiv(midi,12)-1);}
}
