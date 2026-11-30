package org.speaktab.practice;
import java.util.*;import java.util.regex.*;
public final class LocalChordWords {
public static final LinkedHashMap<String,String> SHAPES=new LinkedHashMap<>();static {SHAPES.put("G","6-3, 5-2, 4-0, 3-0, 2-3, 1-3");SHAPES.put("C","5-3, 4-2, 3-0, 2-1, 1-0");SHAPES.put("D","4-0, 3-2, 2-3, 1-2");SHAPES.put("A","5-0, 4-2, 3-2, 2-2, 1-0");SHAPES.put("E","6-0, 5-2, 4-2, 3-1, 2-0, 1-0");SHAPES.put("Am","5-0, 4-2, 3-2, 2-1, 1-0");SHAPES.put("Dm","4-0, 3-2, 2-3, 1-1");SHAPES.put("Em","6-0, 5-2, 4-2, 3-0, 2-0, 1-0");SHAPES.put("F","6-1, 5-3, 4-3, 3-2, 2-1, 1-1");SHAPES.put("Bm","5-2, 4-4, 3-4, 2-3, 1-2");SHAPES.put("G7","6-3, 5-2, 4-0, 3-0, 2-0, 1-1");SHAPES.put("C7","5-3, 4-2, 3-3, 2-1, 1-0");SHAPES.put("D7","4-0, 3-2, 2-1, 1-2");SHAPES.put("A7","5-0, 4-2, 3-0, 2-2, 1-0");SHAPES.put("E7","6-0, 5-2, 4-0, 3-1, 2-0, 1-0");SHAPES.put("B7","5-2, 4-1, 3-2, 2-0, 1-2");SHAPES.put("Cmaj7","5-3, 4-2, 3-0, 2-0, 1-0");SHAPES.put("Am7","5-0, 4-2, 3-0, 2-1, 1-0");SHAPES.put("Em7","6-0, 5-2, 4-2, 3-0, 2-3, 1-0");SHAPES.put("Dsus2","4-0, 3-2, 2-3, 1-0");SHAPES.put("Dsus4","4-0, 3-2, 2-3, 1-3");SHAPES.put("Asus2","5-0, 4-2, 3-2, 2-0, 1-0");SHAPES.put("Asus4","5-0, 4-2, 3-2, 2-3, 1-0");
 SHAPES.put("Cadd9","5-3, 4-2, 3-0, 2-3, 1-3");
 SHAPES.put("Gadd9","6-3, 5-2, 4-0, 3-2, 2-0, 1-3");
 SHAPES.put("Dadd9","5-5, 4-4, 3-2, 2-3, 1-0");
 SHAPES.put("Aadd9","5-0, 4-2, 3-4, 2-2, 1-0");
 SHAPES.put("Eadd9","6-0, 5-2, 4-4, 3-1, 2-0, 1-0");
 SHAPES.put("Am(add9)","5-0, 4-2, 3-4, 2-1, 1-0");
 SHAPES.put("Dm(add9)","5-5, 4-3, 3-2, 2-5, 1-5");
 SHAPES.put("Em(add9)","6-0, 5-2, 4-4, 3-0, 2-0, 1-0");
 SHAPES.put("Cmaj9","5-3, 4-2, 3-4, 2-3, 1-3");
 SHAPES.put("Cmaj9/E","6-0, 5-3, 4-5, 3-4, 2-3, 1-0");
 SHAPES.put("Em9","6-0, 5-2, 4-0, 3-0, 2-0, 1-2");
 SHAPES.put("D9","5-5, 4-4, 3-5, 2-5, 1-5");
 SHAPES.put("Gmaj7","6-3, 5-2, 4-0, 3-0, 2-0, 1-2");
 SHAPES.put("Dmaj7","4-0, 3-2, 2-2, 1-2");
 SHAPES.put("Dm7","4-0, 3-2, 2-1, 1-1");
 SHAPES.put("Amaj7","5-0, 4-2, 3-1, 2-2, 1-0");
 SHAPES.put("Emaj7","6-0, 5-2, 4-1, 3-1, 2-0, 1-0");
 SHAPES.put("C/E","6-0, 5-3, 4-2, 3-0, 2-1, 1-0");
 SHAPES.put("G/B","5-2, 4-0, 3-0, 2-0, 1-3");
 SHAPES.put("D/F#","6-2, 4-0, 3-2, 2-3, 1-2");
 SHAPES.put("Fmaj7","4-3, 3-2, 2-1, 1-0");
 SHAPES.put("E7#9","6-0, 5-7, 4-6, 3-7, 2-8");
}
private static String quality(String s){s=s.toLowerCase(Locale.ROOT).trim().replaceAll("\\s+"," ");switch(s){case "maj":return "major";case "min":case "m":return "minor";case "dim":return "diminished";case "aug":return "augmented";case "dominant seventh":case "dominant7":return "7";case "maj7":case "major7":return "major seventh";case "m7":case "min7":case "minor7":return "minor seventh";case "dim7":return "diminished seventh";case "m7b5":return "half diminished";case "sixth":return "6";case "m6":return "minor sixth";case "suspended second":case "suspended 2":return "sus2";case "suspended fourth":case "suspended 4":return "sus4";case "m(add9)":return "minor add9"; case "madd9":return "minor add9"; case "(add9)":return "add9"; case "maj9":return "major ninth"; case "major9":return "major ninth"; case "m9":return "minor ninth"; case "min9":return "minor ninth"; case "minor9":return "minor ninth"; case "dominant ninth":return "9"; case "dominant eleventh":return "11"; case "dominant thirteenth":return "13";default:return s;}}
public static String piano(String root,String quality){quality=quality(quality);int[] intervals,degrees={0,2,4};switch(quality){case "major":intervals=new int[]{0,4,7};break;case "minor":intervals=new int[]{0,3,7};break;case "diminished":intervals=new int[]{0,3,6};break;case "augmented":intervals=new int[]{0,4,8};break;case "sus2":intervals=new int[]{0,2,7};degrees=new int[]{0,1,4};break;case "sus4":intervals=new int[]{0,5,7};degrees=new int[]{0,3,4};break;case "7":intervals=new int[]{0,4,7,10};degrees=new int[]{0,2,4,6};break;case "major seventh":intervals=new int[]{0,4,7,11};degrees=new int[]{0,2,4,6};break;case "minor seventh":intervals=new int[]{0,3,7,10};degrees=new int[]{0,2,4,6};break;case "diminished seventh":intervals=new int[]{0,3,6,9};degrees=new int[]{0,2,4,6};break;case "half diminished":intervals=new int[]{0,3,6,10};degrees=new int[]{0,2,4,6};break;case "6":intervals=new int[]{0,4,7,9};degrees=new int[]{0,2,4,5};break;case "minor sixth":intervals=new int[]{0,3,7,9};degrees=new int[]{0,2,4,5};break;case "add9":intervals=new int[]{0,4,7,14};degrees=new int[]{0,2,4,8};break;
  case "minor add9": intervals=new int[]{0,3,7,14}; degrees=new int[]{0,2,4,8}; break;
  case "add11": intervals=new int[]{0,4,7,17}; degrees=new int[]{0,2,4,10}; break;
  case "9": intervals=new int[]{0,4,7,10,14}; degrees=new int[]{0,2,4,6,8}; break;
  case "major ninth": intervals=new int[]{0,4,7,11,14}; degrees=new int[]{0,2,4,6,8}; break;
  case "minor ninth": intervals=new int[]{0,3,7,10,14}; degrees=new int[]{0,2,4,6,8}; break;
  case "11": intervals=new int[]{0,4,7,10,14,17}; degrees=new int[]{0,2,4,6,8,10}; break;
  case "13": intervals=new int[]{0,4,7,10,14,21}; degrees=new int[]{0,2,4,6,8,12}; break;
  case "7b5": intervals=new int[]{0,4,6,10}; degrees=new int[]{0,2,4,6}; break;
  case "7#5": intervals=new int[]{0,4,8,10}; degrees=new int[]{0,2,4,6}; break;
  case "7b9": intervals=new int[]{0,4,7,10,13}; degrees=new int[]{0,2,4,6,8}; break;
  case "7#9": intervals=new int[]{0,4,7,10,15}; degrees=new int[]{0,2,4,6,8}; break;
  case "7#11": intervals=new int[]{0,4,7,10,18}; degrees=new int[]{0,2,4,6,10}; break;
  default:throw new IllegalArgumentException("Use a listed root-position chord quality or supply exact pitches.");}String canonical=ComposerScore.canonicalPitch(root),letters="CDEFGAB";int at=letters.indexOf(canonical.charAt(0)),octave=Integer.parseInt(canonical.substring(1).replaceFirst("^[#bx]+","")),midi=ComposerScore.pitchValue(canonical);ArrayList<String> notes=new ArrayList<>();for(int i=0;i<intervals.length;i++){int position=at+degrees[i],oct=octave+position/7;String natural=String.valueOf(letters.charAt(position%7))+oct;int accidental=midi+intervals[i]-ComposerScore.pitchValue(natural);ComposerScore.require(accidental>=-2&&accidental<=2,"Spell this unusual chord explicitly.");StringBuilder spelled=new StringBuilder().append(letters.charAt(position%7));
   for(int sign=0;sign<Math.abs(accidental);sign++)spelled.append(accidental<0?'b':'#');
   notes.add(spelled.append(oct).toString());}return String.join(" plus ",notes);}
public static String normalize(String text){String[] numbers={"zero","one","two","three","four","five","six","seven","eight","nine"};for(int i=0;i<numbers.length;i++){text=text.replaceAll("(?i)\\b(measure|bar|beat|staff|voice|string|fret)\\s+"+numbers[i]+"\\b","$1 "+i);text=text.replaceAll("(?i)\\b([A-G])\\s+(?:(sharp|flat|natural)\\s+)?"+numbers[i]+"\\b","$1 $2 "+i);}text=text.replaceAll("(?i)\\b([A-G])\\s+sharp\\s+(\\d)\\b","$1#$2").replaceAll("(?i)\\b([A-G])\\s+flat\\s+(\\d)\\b","$1b$2").replaceAll("(?i)\\b([A-G])\\s+(?:natural\\s+)?(\\d)\\b","$1$2").replaceAll("(?i)\\bmiddle\\s+C\\b","C4");return text;}
private static boolean extended(String q){return Arrays.asList("minor add9","add9","add11","9","major ninth","minor ninth","11","13","7b5","7#5","7b9","7#9","7#11").contains(q);}
private static String suffix(String q){switch(q){
 case "major":return "";case "minor":return "m";case "major seventh":return "maj7";case "minor seventh":return "m7";
 case "major ninth":return "maj9";case "minor ninth":return "m9";case "minor add9":return "m(add9)";default:return q;}}
private static String canonicalClass(String value){return value.substring(0,1).toUpperCase(Locale.ROOT)+value.substring(1);}
private static String expandNashville(ComposerScore score,ComposerLanguage.Cursor cursor,String text){
 Pattern phrase=Pattern.compile("(?i)\\bNashville\\s+([#b]?[1-7][A-Za-z0-9#b+°øΔ()\\-]*(?:/[#b]?[1-7])?)\\s+chord(?:\\s+octave\\s+(-?\\d{1,2}))?\\b");
 Matcher found=phrase.matcher(text);StringBuffer out=new StringBuffer();
 while(found.find()){
  ComposerScore.require(NashvilleNumbers.supportedTonic(score.nashvilleTonic),"Choose Nashville major tonic in Composer before entering a number chord. Use F3 and Enter on Nashville major tonic.");
  String literal=NashvilleNumbers.toChord(found.group(1),score.nashvilleTonic);
  ComposerScore.require(!literal.isEmpty(),"Check the Nashville number and slash bass. Use 1 through 7, optional b or #, and a supported chord quality.");
  String upper=literal,lower="";int slash=literal.indexOf('/');if(slash>=0){upper=literal.substring(0,slash);lower=literal.substring(slash+1);}
  Matcher named=Pattern.compile("^([A-G](?:#|b)?)(.*)$").matcher(upper);
  ComposerScore.require(named.matches(),"The Nashville chord could not be spelled in the chosen tonic.");
  String root=named.group(1),suffix=named.group(2),replacement;
  ComposerScore.Part part=score.part(cursor.part);
  if(part.instrument.equals("Guitar")){
   ComposerScore.require(found.group(2)==null,"Guitar Nashville shapes do not use a root octave. Remove octave and preview again.");
   replacement=literal+" chord";
  }else{
   ComposerScore.require(found.group(2)!=null,"Give a root octave for this part, such as Nashville 6m chord octave 4 quarter.");
   replacement=root+found.group(2)+" "+quality(suffix.isEmpty()?"major":suffix)+(lower.isEmpty()?"":"/"+lower)+" chord";
  }
  found.appendReplacement(out,Matcher.quoteReplacement(replacement));
 }
 found.appendTail(out);return out.toString();
}
private static String voiced(String root,String quality,String bass){
 String chord=piano(root,quality);
 if(bass==null)return chord;
 int rootPitch=ComposerScore.pitchValue(root);
 if(!Character.isDigit(bass.charAt(bass.length()-1))){
  int octave=Integer.parseInt(ComposerScore.canonicalPitch(root).substring(1).replaceFirst("^[#bx]+",""));
  String name=bass;
  bass=name+octave;
  if(ComposerScore.pitchValue(bass)>=rootPitch)bass=name+(octave-1);
 }
 int bassPitch=ComposerScore.pitchValue(bass);
 ComposerScore.require(bassPitch<rootPitch,"Choose a slash bass below the chord root.");
 StringJoiner notes=new StringJoiner(" plus ").add(bass);
 for(String note:chord.split(" plus "))if(ComposerScore.pitchValue(note)%12!=bassPitch%12)notes.add(note);
 return notes.toString();
}
public static String expand(ComposerScore score,ComposerLanguage.Cursor cursor,String request){ComposerScore.Part part=score.part(cursor.part);String[] pieces=request.split("(\"[^\"]*\")",-1);Matcher quoted=Pattern.compile("\"[^\"]*\"").matcher(request);StringBuilder result=new StringBuilder();String quality="m\\(add9\\)|\\(add9\\)|dominant thirteenth|dominant eleventh|dominant ninth|major ninth|minor ninth|minor add9|major9|minor9|add11|madd9|7#11|maj9|min9|7#5|7#9|7b5|7b9|11|13|m9|9|major seventh|minor seventh|diminished seventh|dominant seventh|half diminished|suspended second|suspended fourth|minor sixth|major7|minor7|maj7|min7|m7b5|dim7|dominant7|sus2|sus4|add9|major|minor|diminished|augmented|sixth|maj|min|dim|aug|m7|m6|7|6|m";
for(String piece:pieces){String text=expandNashville(score,cursor,normalize(piece));text=text.replaceAll("(?i)\\bhemidemisemiquavers?\\b","64th notes");text=text.replaceAll("(?i)\\bdemisemiquavers?\\b","32nd notes");text=text.replaceAll("(?i)\\bsemiquavers?\\b","16th notes");text=text.replaceAll("(?i)\\bsemibreves?\\b","whole notes");text=text.replaceAll("(?i)\\bcrotchets?\\b","quarter notes");text=text.replaceAll("(?i)\\bquavers?\\b","eighth notes");text=text.replaceAll("(?i)\\bminims?\\b","half notes");
text=text.replaceAll("(?i)\\b(up|down)\\s*st(?:ur|ru)m\\b","$1strum");String[] fractions={"one","two","three","four"};for(int i=0;i<fractions.length;i++)text=text.replaceAll("(?i)\\b"+fractions[i]+"\\s+and\\s+(?:a\\s+)?half\\b",(i+1)+".5");text=text.replaceAll("(?i)\\bhalf[ \\t]+(?:a[ \\t]+)?beat\\b(?![ \\t]*\\d)","0.5 beats").replaceAll("(?i)\\bfor\\s+a\\s+beat\\b","for 1 beat");Matcher piano=Pattern.compile("\\b([A-G](?:##|bb|#|b)?[0-9])\\s*("+quality+")(?:/([A-G](?:#|b)?-?[0-9]?))?\\s+chord\\b",Pattern.CASE_INSENSITIVE).matcher(text);StringBuffer expanded=new StringBuffer();while(piano.find())piano.appendReplacement(expanded,Matcher.quoteReplacement(voiced(piano.group(1),piano.group(2),piano.group(3))));piano.appendTail(expanded);text=expanded.toString();Matcher guitar=Pattern.compile("\\b(?:(open|standard)\\s+)?([A-G](?:#|b)?)(?:\\s*("+quality+"))?(?:/([A-G](?:#|b)?))?\\s+chord(\\s+shape)?\\b",Pattern.CASE_INSENSITIVE).matcher(text);expanded=new StringBuffer();while(guitar.find()){int nearest=-1;for(ComposerScore.Part role:score.parts){Matcher named=Pattern.compile("\\b(?:part\\s+)?"+Pattern.quote(role.name)+"(?:\\s+part)?\\b",Pattern.CASE_INSENSITIVE).matcher(text.substring(0,guitar.start()));while(named.find()){if(text.substring(0,named.start()).matches("(?is).*(?:dynamic|dynamics|marked)\\s*$"))continue;if(named.start()>nearest){nearest=named.start();part=role;}}}String q=quality(guitar.group(3)==null?"major":guitar.group(3)),bass=guitar.group(4);
if(!part.instrument.equals("Guitar")&&(bass!=null||extended(q))){
 guitar.appendReplacement(expanded,Matcher.quoteReplacement(voiced(canonicalClass(guitar.group(2))+"4",q,bass)));
 continue;
}
ComposerScore.require(part.instrument.equals("Guitar"),"Give a piano chord's root octave, for example C4 major chord, or list its pitches with plus.");ComposerScore.require(Arrays.equals(part.tuning,new String[]{"E4","B3","G3","D3","A2","E2"}),"Named guitar shapes require standard tuning. Supply explicit pairs for another tuning.");ComposerScore.require(part.capo==0||guitar.group(5)!=null,"With a capo say chord shape explicitly, or supply string-fret pairs.");String key=canonicalClass(guitar.group(2))+suffix(q)+(bass==null?"":"/"+canonicalClass(bass)),value=SHAPES.get(key);ComposerScore.require(value!=null,"That guitar shape is not in the local catalog. Supply its string-fret pairs.");guitar.appendReplacement(expanded,Matcher.quoteReplacement(value));}guitar.appendTail(expanded);result.append(expanded);if(quoted.find())result.append(quoted.group());}return result.toString();}
}
