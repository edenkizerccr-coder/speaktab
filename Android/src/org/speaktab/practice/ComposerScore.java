package org.speaktab.practice;

import java.math.*;
import java.util.*;
import java.util.regex.*;
import org.json.*;

/** Editable, bounded pitched-music model, independent of Activity and imported readings. */
public final class ComposerScore {
 public static final int QUARTER=10080,MAX_EVENTS=20000,MAX_CHARS=16000000;
 public static final String FORMAT="SpeakTab Android composer";
 public static final String[] INSTRUMENTS={"Piano","Guitar","Ukulele","Bass","Voice","Violin","Viola","Cello","Harp","Percussion","Timpani"};
 public static final String[] KEYS={"C flat","G flat","D flat","A flat","E flat","B flat","F","C","G","D","A","E","B","F sharp","C sharp"};
 public String title="Untitled score",mode="major",nashvilleTonic="";
 public int numerator=4,denominator=4,tempo=88,measures=4,keyFifths;
 public int pickupTicks;
 public final TreeMap<Integer,Meter> meters=new TreeMap<>();
 public static final class Meter {
  public final int numerator,denominator;
  public Meter(int numerator,int denominator){this.numerator=numerator;this.denominator=denominator;}
  long ticks(){return (long)QUARTER*4*numerator/denominator;}
 }
 public final ArrayList<Part> parts=new ArrayList<>();
 public final ArrayList<ComposerExpression.Span> spans=new ArrayList<>();
 public final ArrayList<Event> events=new ArrayList<>();
 public ComposerScore(){parts.add(new Part("p1","Piano","Piano"));}
 public static void require(boolean ok,String message){if(!ok)throw new IllegalArgumentException(message);}
 public static String id(String prefix){return prefix+UUID.randomUUID().toString().replace("-","");}
 public static final class Part {
  public String id,name,instrument;public int capo;public String[] tuning;public boolean standardStaff;
  public Part(String id,String name,String instrument){this.id=id;this.name=name;this.instrument=instrument;tuning=defaultTuning(instrument);}
  public boolean writtenOctave(){return standardStaff&&(instrument.equals("Guitar")||instrument.equals("Bass"));}
  public boolean grand(){return instrument.equals("Piano")||instrument.equals("Harp");}
  public int program(){switch(instrument){case "Guitar":return 24;case "Ukulele":return 24;case "Bass":return 32;case "Voice":return 53;case "Violin":return 40;case "Viola":return 41;case "Cello":return 42;case "Harp":return 46;case "Timpani":return 47;default:return 0;}}
 }
 public static String[] defaultTuning(String instrument){switch(instrument){case "Guitar":return new String[]{"E4","B3","G3","D3","A2","E2"};case "Ukulele":return new String[]{"A4","E4","C4","G4"};case "Bass":return new String[]{"G2","D2","A1","E1"};default:return new String[0];}}
 public static final class Pitch {
  public int percussionKey=-1;public String harmonic="";public int harmonicTouch;public String name;public int string,fret=-1,finger=-1,bowedString;public boolean tieNext,writtenAccidental;
  public Pitch(String name){this.name=canonicalPitch(name);}
 }
 public static final class Event {
  public String id=ComposerScore.id("e"),part="p1",beat="1",duration="quarter",lyric="",words="";
  public String vibrato="";public String legato="";public String dynamic="",articulation="";public String stroke="",bow="";public int[] harpPedals;
  public int measure=1,staff=1,voice=1;public final ArrayList<Pitch> pitches=new ArrayList<>();
  public boolean fermata; public String arpeggio="";
  public boolean rest(){return pitches.isEmpty();}
 }
 public static boolean bowed(Part part){return part.instrument.equals("Violin")||part.instrument.equals("Viola")||part.instrument.equals("Cello");}
 public static String[] bowedStrings(Part part){return part.instrument.equals("Violin")?new String[]{"E","A","D","G"}:new String[]{"A","D","G","C"};}
 public static final String[] HARP_PEDALS={"D","C","B","E","F","G","A"};
 public static void retainMarkings(Event before,Event after){
  if(!after.rest()){after.bow=before.bow;after.stroke=before.stroke;}after.harpPedals=before.harpPedals==null?null:before.harpPedals.clone();
  for(Pitch next:after.pitches)for(Pitch old:before.pitches)if(next.name.equals(old.name)){next.finger=old.finger;next.bowedString=old.bowedString;next.tieNext=old.tieNext;break;}
 }
 public static final class Duration {
  public final String type;public final int dots,actual,normal,ticks;
  Duration(String type,int dots,int actual,int normal,int ticks){this.type=type;this.dots=dots;this.actual=actual;this.normal=normal;this.ticks=ticks;}
 }
 public static Duration duration(String text){
  require(text!=null&&text.length()<=80,"Choose a supported note duration.");
  String s=text.trim().toLowerCase(Locale.ROOT).replaceAll("\\s+"," ").replace("sixteenth","16th").replace("thirty-second","32nd").replace("sixty-fourth","64th");
  if(s.matches("\\d+(?:\\.\\d+)? beats?")){BigDecimal value=new BigDecimal(s.split(" ")[0]).multiply(BigDecimal.valueOf(QUARTER));require(value.signum()>0&&value.compareTo(BigDecimal.valueOf(QUARTER*2000L))<=0&&value.remainder(BigDecimal.valueOf(315)).signum()==0,"Use a positive beat length expressible through 128th notes.");return new Duration("quarter",0,1,1,value.intValueExact());}
  int dots=0,actual=1,normal=1;
  if(s.startsWith("triple dotted ")){dots=3;s=s.substring(14);}else if(s.startsWith("double dotted ")){dots=2;s=s.substring(14);}else if(s.startsWith("dotted ")){dots=1;s=s.substring(7);}
  if(s.endsWith(" triplet")){actual=3;normal=2;s=s.substring(0,s.length()-8);}else if(s.endsWith(" quintuplet")){actual=5;normal=4;s=s.substring(0,s.length()-11);}else if(s.endsWith(" septuplet")){actual=7;normal=4;s=s.substring(0,s.length()-10);}else if(s.endsWith(" nonuplet")){actual=9;normal=8;s=s.substring(0,s.length()-9);}
  String[] names={"whole","half","quarter","eighth","16th","32nd","64th","128th"};int at=Arrays.asList(names).indexOf(s);
  require(at>=0,"Use whole, half, quarter, eighth, 16th, 32nd, 64th or 128th, optionally dotted or triplet.");
  int ticks=writtenDurationTicks(at,dots,actual,normal);
  require(ticks>0,"This duration is outside the supported timing grid.");return new Duration(s,dots,actual,normal,ticks);
 }
 static int writtenDurationTicks(int typeIndex,int dots,int actual,int normal){
  long top=4L*QUARTER*(16-(8>>dots))*normal;
  long bottom=(8L<<typeIndex)*actual;
  return top%bottom==0?(int)(top/bottom):0;
 }
 static String rhythmDots(int dots){
  return dots==3?"triple dotted ":dots==2?"double dotted ":dots==1?"dotted ":"";
 }
 public static String canonicalPitch(String value){
  String s=value.trim().replace('♯','#').replace('♭','b');Matcher m=Pattern.compile("^([A-Ga-g])((?:#{1,2}|b{1,2}|x)?)(-?\\d{1,2})$").matcher(s);
  require(m.matches(),"Give a pitch and octave, such as C4, F#4 or Bb3. C4 is middle C.");
  String result=m.group(1).toUpperCase(Locale.ROOT)+m.group(2)+Integer.parseInt(m.group(3));pitchValue(result);return result;
 }
 public static int pitchValue(String value){
  Matcher m=Pattern.compile("^([A-Ga-g])((?:#{1,2}|b{1,2}|x)?)(-?\\d{1,2})$").matcher(value.replace('♯','#').replace('♭','b'));
  require(m.matches(),"Use a pitch with octave, such as C4 or Bb3.");int alter=0;for(char c:m.group(2).toCharArray())alter+=c=='b'?-1:c=='x'?2:1;
  int midi=(Integer.parseInt(m.group(3))+1)*12+new int[]{0,2,4,5,7,9,11}["CDEFGAB".indexOf(m.group(1).toUpperCase(Locale.ROOT))]+alter;
  require(midi>=0&&midi<=127,"Pitch is outside the supported MIDI range.");return midi;
 }
 public static String pitchName(int midi){require(midi>=0&&midi<=127,"Pitch is outside the supported MIDI range.");return new String[]{"C","C#","D","D#","E","F","F#","G","G#","A","A#","B"}[midi%12]+(midi/12-1);}
 public long measureTicks(){return (long)QUARTER*4*numerator/denominator;}
 public Meter meterAt(int measure){Map.Entry<Integer,Meter> change=meters.floorEntry(measure);return change==null?new Meter(numerator,denominator):change.getValue();}
 public long measureTicks(int measure){return measure==1&&pickupTicks>0?pickupTicks:meterAt(measure).ticks();}
 public long measureStart(int measure){
  long total=0,ticks=measureTicks();int from=1;
  for(Map.Entry<Integer,Meter> change:meters.headMap(measure,false).entrySet()){
   total+=(change.getKey()-from)*ticks;from=change.getKey();ticks=change.getValue().ticks();
  }
  if(measure>1&&pickupTicks>0)total+=pickupTicks-meterAt(1).ticks();
  return total+(measure-from)*ticks;
 }
 public int measureAt(long tick){
  int low=1,high=measures+1;
  while(low<high){int middle=(low+high+1)/2;if(measureStart(middle)<=tick)low=middle;else high=middle-1;}
  return low;
 }
 private static boolean validMeter(int beats,int unit){return beats>=1&&beats<=32&&Arrays.asList(1,2,4,8,16).contains(unit);}
 public static long beatTicks(String beat){
  require(beat!=null&&beat.matches("\\d{1,3}(?:\\.\\d{1,8})?"),"Use a beat number with up to eight decimal places, such as 1 or 2.5.");
  try{BigDecimal ticks=new BigDecimal(beat.trim()).subtract(BigDecimal.ONE).multiply(BigDecimal.valueOf(QUARTER));long rounded=ticks.setScale(0,RoundingMode.HALF_UP).longValueExact();require(ticks.subtract(BigDecimal.valueOf(rounded)).abs().compareTo(new BigDecimal("0.001"))<=0,"The beat is outside the supported timing grid.");return rounded;}
  catch(NumberFormatException|ArithmeticException e){throw new IllegalArgumentException("Enter a valid beat, such as 1, 2.5 or 1.33333333.");}
 }
 public long start(Event event){return measureStart(event.measure)+beatTicks(event.beat);}
 public long end(Event event){return start(event)+duration(event.duration).ticks;}
 public String beatAt(long tick){return BigDecimal.valueOf(tick-measureStart(measureAt(tick))).divide(BigDecimal.valueOf(QUARTER),8,RoundingMode.HALF_UP).add(BigDecimal.ONE).stripTrailingZeros().toPlainString();}
 public Part part(String id){for(Part p:parts)if(p.id.equals(id))return p;throw new IllegalArgumentException("Choose an existing part.");}
 public Event event(String id){for(Event e:events)if(e.id.equals(id))return e;throw new IllegalArgumentException("That score event no longer exists.");}
 public ArrayList<Event> ordered(){ArrayList<Event> result=new ArrayList<>(events);result.sort(Comparator.comparingLong(this::start).thenComparing(e->e.part).thenComparingInt(e->e.staff).thenComparingInt(e->e.voice).thenComparing(e->e.id));return result;}
 public void validate(){validate(false);}
 void validate(boolean forBraille){
  require(title!=null&&!title.trim().isEmpty()&&title.length()<=1000,"Give the score a title of 1 to 1000 characters.");
  require(validMeter(numerator,denominator),"Use a time signature with 1 to 32 beats and denominator 1, 2, 4, 8 or 16.");
  require(tempo>=10&&tempo<=1000&&measures>=1&&measures<=500,"Choose 10 to 1000 quarter notes per minute and 1 to 500 measures.");
  for(Map.Entry<Integer,Meter> change:meters.entrySet()){
   Meter meter=change.getValue();require(change.getKey()>=2&&change.getKey()<=measures&&validMeter(meter.numerator,meter.denominator),"Place a valid meter change in measure 2 or later.");
  }
  require(pickupTicks>=0&&pickupTicks<measureTicks(),"The pickup must be shorter than the opening full measure.");
  require(keyFifths>=-7&&keyFifths<=7&&(mode.equals("major")||mode.equals("minor")),"Choose a supported major or minor key signature.");
  require(nashvilleTonic.isEmpty()||NashvilleNumbers.supportedTonic(nashvilleTonic),"Choose a supported Nashville major tonic.");
  require(parts.size()>=1&&parts.size()<=16&&events.size()<=MAX_EVENTS,"Use 1 to 16 parts and at most 20000 score events.");
  HashSet<String> ids=new HashSet<>();
  for(Part p:parts){require(p.id.matches("[A-Za-z][A-Za-z0-9_-]{0,80}")&&ids.add(p.id),"Part identities must be unique.");require(p.name!=null&&!p.name.trim().isEmpty()&&p.name.length()<=200&&Arrays.asList(INSTRUMENTS).contains(p.instrument),"Give each part a name and choose a supported instrument.");require(p.capo>=0&&p.capo<=12,"Capo must be 0 to 12.");require(p.tuning!=null&&p.tuning.length==defaultTuning(p.instrument).length,"The tuning does not match the selected instrument.");for(String pitch:p.tuning)pitchValue(pitch);if(p.tuning.length==0)require(p.capo==0,"Capo is available on fretted parts.");}
  HashMap<String,Long> priorEnd=new HashMap<>();
  for(Event e:ordered()){
   require(e.id.matches("[A-Za-z][A-Za-z0-9_-]{0,80}")&&ids.add(e.id),"Event identities must be unique.");Part p=part(e.part);require(e.measure>=1&&e.measure<=measures&&beatTicks(e.beat)>=0&&beatTicks(e.beat)<measureTicks(e.measure),"Choose a position inside an existing measure. Beats use quarter-note units.");
   require(e.staff>=1&&e.staff<=(p.grand()?2:1)&&e.voice>=1&&e.voice<=4,"Choose a valid staff and voice 1 to 4.");
   require(end(e)<=measureStart(measures+1),"A note extends beyond the score. Add more measures first.");
   require(e.lyric!=null&&e.lyric.length()<=2000&&e.words!=null&&e.words.length()<=2000,"Lyrics and written directions must be at most 2000 characters per event.");
   require(e.bow!=null&&Arrays.asList("","up","down").contains(e.bow),"Choose no bow mark, up bow or down bow.");
   require(e.bow.isEmpty()||bowed(p)&&!e.rest(),"A bow mark needs a pitched Violin, Viola or Cello event. Clear the mark before changing to another instrument.");
   if(e.harpPedals!=null){require(p.instrument.equals("Harp")&&e.harpPedals.length==7,"A harp pedal diagram needs a Harp event and all seven pedal choices.");for(int value:e.harpPedals)require(value>=-1&&value<=1,"Choose flat, natural or sharp for every harp pedal.");}
   require(e.arpeggio.isEmpty()||(e.arpeggio.equals("up")||e.arpeggio.equals("down"))&&p.instrument.equals("Piano")&&e.pitches.size()>=2,"An arpeggio needs a piano chord and an upward or downward direction.");
   require(!e.rest()||e.lyric.isEmpty(),"A rest cannot carry a sung lyric.");require(e.pitches.size()<=32,"Use at most 32 pitches in a chord.");HashSet<Integer> pitches=new HashSet<>(),strings=new HashSet<>();
   require(Vibrato.valid(e.vibrato),"Choose slight or wide vibrato, or leave it empty.");require(e.vibrato.isEmpty()||!e.rest()&&!p.instrument.equals("Percussion"),"Vibrato needs pitched notes.");require(MusicalMarks.valid(e.dynamic),"Choose a supported dynamic mark.");require(Arrays.asList("","staccato","staccatissimo","tenuto","accent","strong-accent").contains(e.articulation),"Choose a supported articulation or a written direction.");require(Arrays.asList("","up","down").contains(e.stroke)&&(e.stroke.isEmpty()||p.tuning.length>0&&!e.rest()&&e.pitches.stream().allMatch(n->n.string>0)),"Strums need supplied fretted string pairs.");for(Pitch n:e.pitches){if(p.instrument.equals("Piano"))require((n.finger==-1||n.finger>=1&&n.finger<=5)&&n.bowedString==0,"Piano fingers are numbered 1 through 5.");else{require(n.finger>=-1&&n.finger<=4&&n.bowedString>=0&&n.bowedString<=4,"Choose unspecified or finger 0 to 4, and unspecified or string 1 to 4.");require((n.finger==-1||bowed(p)||p.standardStaff&&p.tuning.length>0)&&(n.bowedString==0||bowed(p)),"Use fingerings on bowed or fretted standard-staff parts and string marks on bowed parts.");}if(p.instrument.equals("Percussion")){require(n.percussionKey>=35&&n.percussionKey<=81&&n.name.isEmpty()&&n.string==0&&n.fret==-1&&n.finger==-1&&n.bowedString==0&&n.harmonic.isEmpty(),"Unpitched percussion needs a named sound without pitched notes or fingerings.");require(pitches.add(n.percussionKey),"A simultaneous hit cannot repeat the same percussion sound.");continue;}require(n.percussionKey==-1,"A named percussion sound needs a Percussion part; Timpani uses pitches.");int midi=pitchValue(n.name);require(pitches.add(midi),"A chord contains the same sounding pitch twice.");require((n.string==0&&n.fret==-1)||(n.string>=1&&n.string<=p.tuning.length&&n.fret>=0&&n.fret<=36),"Choose an existing string and fret 0 to 36, or a pitch without fingering.");if(n.string==0)require(n.harmonic.isEmpty()&&n.harmonicTouch==0,"A harmonic needs an explicit string, base fret and touching fret.");if(n.string>0){require(strings.add(n.string),"A chord cannot use the same string twice.");require(midi==ComposerHarmonics.expected(p,n),"A pitch disagrees with its supplied string, fret, tuning or capo.");}}
   String lane=e.part+"/"+e.staff+"/"+e.voice;Long previous=priorEnd.get(lane);require(previous==null||start(e)>=previous,"Two events overlap in the same part, staff and voice. Use one chord, another voice, or move a note.");priorEnd.put(lane,end(e));
  }
  new ComposerTies(this);ComposerLegato.validate(this);ComposerExpression.validate(this,forBraille);
 }
 public String describe(Event e){
  StringJoiner notes=new StringJoiner(" plus ");for(Pitch n:e.pitches)notes.add((n.percussionKey>=0?ComposerPercussion.name(n.percussionKey):n.name)+(n.string==0?"":" (string "+n.string+", fret "+n.fret+")")+ComposerHarmonics.describe(n)+(n.tieNext?" (ties forward)":"")+(n.finger<0?"":" (finger "+n.finger+")")+(n.bowedString==0?"":" (written string "+n.bowedString+")"));
  return "Measure "+e.measure+", beat "+e.beat+", "+part(e.part).name+", staff "+e.staff+", voice "+e.voice+": "+(e.rest()?"rest":notes.toString())+", "+e.duration+(e.legato.isEmpty()?"":"; "+e.legato+" from preceding note")+(e.vibrato.isEmpty()?"":"; "+e.vibrato+" vibrato")+(e.dynamic.isEmpty()?"":"; dynamic: "+e.dynamic)+(e.articulation.isEmpty()?"":"; "+e.articulation)+(e.stroke.isEmpty()?"":"; "+e.stroke+" strum")+(e.lyric.isEmpty()?"":"; lyric: "+e.lyric)+(e.words.isEmpty()?"":"; direction: "+e.words)+(e.bow.isEmpty()?"":"; "+e.bow+" bow")+(e.harpPedals==null?"":"; harp pedal diagram: "+pedalDescription(e.harpPedals))+".";
 }
 public static String pedalDescription(int[] values){StringJoiner text=new StringJoiner(", ");for(int i=0;i<HARP_PEDALS.length;i++)text.add(HARP_PEDALS[i]+" "+(values[i]<0?"flat":values[i]>0?"sharp":"natural"));return text.toString();}
 public String measureSettings(){
  StringBuilder text=new StringBuilder();
  if(pickupTicks>0)text.append("Pickup length in quarter notes ").append(BigDecimal.valueOf(pickupTicks).divide(BigDecimal.valueOf(QUARTER),8,RoundingMode.HALF_UP).stripTrailingZeros().toPlainString()).append(". ");
  for(Map.Entry<Integer,Meter> change:meters.entrySet())text.append("Measure ").append(change.getKey()).append(" changes to ").append(change.getValue().numerator).append('/').append(change.getValue().denominator).append(". ");
  return text.toString().trim();
 }
 public String report(){StringBuilder s=new StringBuilder(title+"\n"+numerator+"/"+denominator+", "+tempo+" quarter notes per minute, "+measures+" measures. Key signature "+keyFifths+" fifths, "+mode+".\nBeats use quarter-note units; 1 is the start of a measure.\n");if(!nashvilleTonic.isEmpty())s.append("Nashville major tonic for number-chord entry: ").append(nashvilleTonic).append(".\n");if(!measureSettings().isEmpty())s.append(measureSettings()).append('\n');for(Part p:parts)s.append(p.id).append(": ").append(p.name).append(" — ").append(p.instrument).append(p.tuning.length==0?"":"; tuning, string 1 first: "+String.join(" ",p.tuning)+", capo "+p.capo).append('\n');for(Event e:ordered())s.append(describe(e)).append('\n');for(ComposerExpression.Span x:spans)s.append("Expression: ").append(ComposerExpression.describe(this,x)).append('\n');if(events.isEmpty())s.append("No notes entered yet. Unfilled time is rest.\n");return s.toString();}
 static int integer(JSONObject o,String key)throws Exception{Object value=o.get(key);require(value instanceof Number,"Expected a whole number for "+key+".");try{return new BigDecimal(value.toString()).intValueExact();}catch(NumberFormatException|ArithmeticException e){throw new IllegalArgumentException("Expected a whole number for "+key+".");}}
 static void fields(JSONObject o,String... allowed){Set<String> names=new HashSet<>(Arrays.asList(allowed));for(Iterator<String> i=o.keys();i.hasNext();){String key=i.next();require(names.contains(key),"Unsupported score detail: "+key+". Nothing was applied.");}}
 public JSONObject json()throws Exception{
  validate();JSONObject o=new JSONObject().put("format",FORMAT).put("version",1).put("title",title).put("numerator",numerator).put("denominator",denominator).put("tempo",tempo).put("measures",measures).put("keyFifths",keyFifths).put("mode",mode);if(!nashvilleTonic.isEmpty())o.put("nashvilleTonic",nashvilleTonic);JSONArray ps=new JSONArray(),es=new JSONArray();
  for(Part p:parts)ps.put(new JSONObject().put("id",p.id).put("name",p.name).put("instrument",p.instrument).put("capo",p.capo).put("tuning",new JSONArray(Arrays.asList(p.tuning))).put("standardStaff",p.standardStaff));
  for(Event e:events){JSONArray ns=new JSONArray();for(Pitch n:e.pitches){JSONObject pitch=new JSONObject().put("name",n.name).put("string",n.string).put("fret",n.fret);if(n.percussionKey>=0)pitch.put("percussionKey",n.percussionKey);if(n.tieNext)pitch.put("tieNext",true);if(n.writtenAccidental)pitch.put("writtenAccidental",true);if(n.finger>=0)pitch.put("finger",n.finger);if(n.bowedString>0)pitch.put("bowedString",n.bowedString);if(!n.harmonic.isEmpty())pitch.put("harmonic",n.harmonic).put("harmonicTouch",n.harmonicTouch);ns.put(pitch);}JSONObject event=new JSONObject().put("id",e.id).put("part",e.part).put("measure",e.measure).put("beat",e.beat).put("staff",e.staff).put("voice",e.voice).put("duration",e.duration).put("pitches",ns).put("lyric",e.lyric).put("words",e.words);if(!e.vibrato.isEmpty())event.put("vibrato",e.vibrato);if(!e.legato.isEmpty())event.put("legato",e.legato);if(!e.dynamic.isEmpty())event.put("dynamic",e.dynamic);if(!e.articulation.isEmpty())event.put("articulation",e.articulation);if(!e.stroke.isEmpty())event.put("stroke",e.stroke);if(!e.bow.isEmpty())event.put("bow",e.bow);if(e.fermata)event.put("fermata",true);if(!e.arpeggio.isEmpty())event.put("arpeggio",e.arpeggio);if(e.harpPedals!=null){JSONArray pedals=new JSONArray();for(int value:e.harpPedals)pedals.put(value);event.put("harpPedals",pedals);}es.put(event);}
  if(pickupTicks>0)o.put("pickupTicks",pickupTicks);
  if(!meters.isEmpty()){
   JSONArray changes=new JSONArray();
   for(Map.Entry<Integer,Meter> change:meters.entrySet())changes.put(new JSONObject().put("measure",change.getKey()).put("numerator",change.getValue().numerator).put("denominator",change.getValue().denominator));
   o.put("meters",changes);
  }
  JSONArray ranges=new JSONArray();for(ComposerExpression.Span x:spans)ranges.put(x.json());return o.put("parts",ps).put("events",es).put("spans",ranges);
 }
 public static ComposerScore read(String text)throws Exception{
  require(text!=null&&text.length()<=MAX_CHARS,"This composer project is too large.");JSONObject o=new JSONObject(text);fields(o,"format","version","title","numerator","denominator","tempo","measures","keyFifths","mode","nashvilleTonic","parts","events","spans","pickupTicks","meters");require(o.getString("format").equals(FORMAT)&&integer(o,"version")==1,"Open an Android composer project. Use MusicXML to exchange music with other programs.");ComposerScore s=new ComposerScore();s.parts.clear();s.title=o.getString("title");s.numerator=integer(o,"numerator");s.denominator=integer(o,"denominator");s.tempo=integer(o,"tempo");s.measures=integer(o,"measures");s.keyFifths=integer(o,"keyFifths");s.mode=o.getString("mode");s.nashvilleTonic=o.optString("nashvilleTonic");
  if(o.has("pickupTicks"))s.pickupTicks=integer(o,"pickupTicks");
  if(o.has("meters")){
   JSONArray changes=o.getJSONArray("meters");require(changes.length()<500,"Too many meter changes.");
   for(int i=0;i<changes.length();i++){
    JSONObject change=changes.getJSONObject(i);fields(change,"measure","numerator","denominator");
    require(s.meters.put(integer(change,"measure"),new Meter(integer(change,"numerator"),integer(change,"denominator")))==null,"A measure has duplicate meter changes.");
   }
  }
  JSONArray ps=o.getJSONArray("parts"),es=o.getJSONArray("events");require(ps.length()<=16&&es.length()<=MAX_EVENTS,"This project exceeds the part or event limit.");
  for(int i=0;i<ps.length();i++){JSONObject p=ps.getJSONObject(i);fields(p,"id","name","instrument","capo","tuning","standardStaff");Part part=new Part(p.getString("id"),p.getString("name"),p.getString("instrument"));part.capo=integer(p,"capo");part.standardStaff=p.optBoolean("standardStaff");JSONArray tuning=p.getJSONArray("tuning");require(tuning.length()<=12,"Invalid tuning.");part.tuning=new String[tuning.length()];for(int j=0;j<tuning.length();j++)part.tuning[j]=canonicalPitch(tuning.getString(j));s.parts.add(part);}
  for(int i=0;i<es.length();i++){JSONObject e=es.getJSONObject(i);fields(e,"id","part","measure","beat","staff","voice","duration","pitches","lyric","words","vibrato","legato","dynamic","articulation","stroke","bow","harpPedals","fermata","arpeggio");Event event=new Event();event.id=e.getString("id");event.part=e.getString("part");event.measure=integer(e,"measure");event.beat=e.getString("beat");event.staff=integer(e,"staff");event.voice=integer(e,"voice");event.duration=e.getString("duration");event.lyric=e.getString("lyric");event.words=e.getString("words");event.vibrato=e.optString("vibrato");event.legato=e.optString("legato");event.dynamic=e.optString("dynamic");event.articulation=e.optString("articulation");event.stroke=e.optString("stroke","");event.fermata=e.optBoolean("fermata");event.arpeggio=e.optString("arpeggio");event.bow=e.has("bow")?e.getString("bow"):"";if(e.has("harpPedals")){JSONArray pedals=e.getJSONArray("harpPedals");require(pedals.length()==7,"A harp pedal diagram needs exactly seven choices.");event.harpPedals=new int[7];for(int j=0;j<7;j++){Object v=pedals.get(j);require(v instanceof Number,"A harp pedal choice must be a whole number.");event.harpPedals[j]=new BigDecimal(v.toString()).intValueExact();}}JSONArray ns=e.getJSONArray("pitches");require(ns.length()<=32,"Too many pitches in a chord.");for(int j=0;j<ns.length();j++){JSONObject n=ns.getJSONObject(j);fields(n,"tieNext","name","string","fret","finger","bowedString","harmonic","harmonicTouch","percussionKey","writtenAccidental");Pitch pitch=n.has("percussionKey")?ComposerPercussion.hit(integer(n,"percussionKey")):new Pitch(n.getString("name"));require(!n.has("percussionKey")||n.getString("name").isEmpty(),"A percussion sound cannot also contain a pitched name.");pitch.harmonic=n.optString("harmonic");pitch.harmonicTouch=n.has("harmonicTouch")?integer(n,"harmonicTouch"):0;pitch.string=integer(n,"string");pitch.fret=integer(n,"fret");pitch.finger=n.has("finger")?integer(n,"finger"):-1;pitch.tieNext=n.has("tieNext")&&n.getBoolean("tieNext");pitch.writtenAccidental=n.optBoolean("writtenAccidental");pitch.bowedString=n.has("bowedString")?integer(n,"bowedString"):0;event.pitches.add(pitch);}s.events.add(event);}
  JSONArray ranges=o.optJSONArray("spans");if(ranges!=null){require(ranges.length()<=2000,"Too many expressions.");for(int i=0;i<ranges.length();i++)s.spans.add(ComposerExpression.Span.read(ranges.getJSONObject(i)));}
  s.validate();return s;
 }
 public ComposerScore copy()throws Exception{return read(json().toString());}
}
