using System;using System.Collections.Generic;using System.Linq;using System.Text.RegularExpressions;
namespace AccessibleGuitarTabReader {public static class LocalChordWords {
 public static readonly Dictionary<string,string> Shapes=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase){
 {"G","6-3, 5-2, 4-0, 3-0, 2-3, 1-3"},{"C","5-3, 4-2, 3-0, 2-1, 1-0"},{"D","4-0, 3-2, 2-3, 1-2"},{"A","5-0, 4-2, 3-2, 2-2, 1-0"},{"E","6-0, 5-2, 4-2, 3-1, 2-0, 1-0"},{"Am","5-0, 4-2, 3-2, 2-1, 1-0"},{"Dm","4-0, 3-2, 2-3, 1-1"},{"Em","6-0, 5-2, 4-2, 3-0, 2-0, 1-0"},{"F","6-1, 5-3, 4-3, 3-2, 2-1, 1-1"},{"Bm","5-2, 4-4, 3-4, 2-3, 1-2"},{"G7","6-3, 5-2, 4-0, 3-0, 2-0, 1-1"},{"C7","5-3, 4-2, 3-3, 2-1, 1-0"},{"D7","4-0, 3-2, 2-1, 1-2"},{"A7","5-0, 4-2, 3-0, 2-2, 1-0"},{"E7","6-0, 5-2, 4-0, 3-1, 2-0, 1-0"},{"B7","5-2, 4-1, 3-2, 2-0, 1-2"},{"Cmaj7","5-3, 4-2, 3-0, 2-0, 1-0"},{"Am7","5-0, 4-2, 3-0, 2-1, 1-0"},{"Em7","6-0, 5-2, 4-2, 3-0, 2-3, 1-0"},{"Dsus2","4-0, 3-2, 2-3, 1-0"},{"Dsus4","4-0, 3-2, 2-3, 1-3"},{"Asus2","5-0, 4-2, 3-2, 2-0, 1-0"},{"Asus4","5-0, 4-2, 3-2, 2-3, 1-0"},
 {"Cadd9","5-3, 4-2, 3-0, 2-3, 1-3"},
 {"Gadd9","6-3, 5-2, 4-0, 3-2, 2-0, 1-3"},
 {"Dadd9","5-5, 4-4, 3-2, 2-3, 1-0"},
 {"Aadd9","5-0, 4-2, 3-4, 2-2, 1-0"},
 {"Eadd9","6-0, 5-2, 4-4, 3-1, 2-0, 1-0"},
 {"Am(add9)","5-0, 4-2, 3-4, 2-1, 1-0"},
 {"Dm(add9)","5-5, 4-3, 3-2, 2-5, 1-5"},
 {"Em(add9)","6-0, 5-2, 4-4, 3-0, 2-0, 1-0"},
 {"Cmaj9","5-3, 4-2, 3-4, 2-3, 1-3"},
 {"Cmaj9/E","6-0, 5-3, 4-5, 3-4, 2-3, 1-0"},
 {"Em9","6-0, 5-2, 4-0, 3-0, 2-0, 1-2"},
 {"D9","5-5, 4-4, 3-5, 2-5, 1-5"},
 {"Gmaj7","6-3, 5-2, 4-0, 3-0, 2-0, 1-2"},
 {"Dmaj7","4-0, 3-2, 2-2, 1-2"},
 {"Dm7","4-0, 3-2, 2-1, 1-1"},
 {"Amaj7","5-0, 4-2, 3-1, 2-2, 1-0"},
 {"Emaj7","6-0, 5-2, 4-1, 3-1, 2-0, 1-0"},
 {"C/E","6-0, 5-3, 4-2, 3-0, 2-1, 1-0"},
 {"G/B","5-2, 4-0, 3-0, 2-0, 1-3"},
 {"D/F#","6-2, 4-0, 3-2, 2-3, 1-2"},
 {"Fmaj7","4-3, 3-2, 2-1, 1-0"},
 {"E7#9","6-0, 5-7, 4-6, 3-7, 2-8"}};
 public static readonly string[] Qualities={"major","minor","diminished","augmented","sus2","sus4","7","major seventh","minor seventh","diminished seventh","half diminished","6","minor sixth","add9","minor add9","add11","9","major ninth","minor ninth","11","13","7b5","7#5","7b9","7#9","7#11"};
 static string Quality(string s){s=Regex.Replace(s.ToLowerInvariant(),@"\s+"," ").Trim();switch(s){case "maj":return "major";case "min":case "m":return "minor";case "dim":return "diminished";case "aug":return "augmented";case "dominant seventh":case "dominant7":return "7";case "maj7":case "major7":return "major seventh";case "m7":case "min7":case "minor7":return "minor seventh";case "dim7":return "diminished seventh";case "m7b5":return "half diminished";case "sixth":return "6";case "m6":return "minor sixth";case "suspended second":case "suspended 2":return "sus2";case "suspended fourth":case "suspended 4":return "sus4";case "m(add9)":return "minor add9"; case "madd9":return "minor add9"; case "(add9)":return "add9"; case "maj9":return "major ninth"; case "major9":return "major ninth"; case "m9":return "minor ninth"; case "min9":return "minor ninth"; case "minor9":return "minor ninth"; case "dominant ninth":return "9"; case "dominant eleventh":return "11"; case "dominant thirteenth":return "13";default:return s;}}
 public static string Piano(string root,string quality){quality=Quality(quality);int[] intervals,degrees=new[]{0,2,4};switch(quality){case "major":intervals=new[]{0,4,7};break;case "minor":intervals=new[]{0,3,7};break;case "diminished":intervals=new[]{0,3,6};break;case "augmented":intervals=new[]{0,4,8};break;case "sus2":intervals=new[]{0,2,7};degrees=new[]{0,1,4};break;case "sus4":intervals=new[]{0,5,7};degrees=new[]{0,3,4};break;case "7":intervals=new[]{0,4,7,10};degrees=new[]{0,2,4,6};break;case "major seventh":intervals=new[]{0,4,7,11};degrees=new[]{0,2,4,6};break;case "minor seventh":intervals=new[]{0,3,7,10};degrees=new[]{0,2,4,6};break;case "diminished seventh":intervals=new[]{0,3,6,9};degrees=new[]{0,2,4,6};break;case "half diminished":intervals=new[]{0,3,6,10};degrees=new[]{0,2,4,6};break;case "6":intervals=new[]{0,4,7,9};degrees=new[]{0,2,4,5};break;case "minor sixth":intervals=new[]{0,3,7,9};degrees=new[]{0,2,4,5};break;case "add9":intervals=new[]{0,4,7,14};degrees=new[]{0,2,4,8};break;
  case "minor add9": intervals=new[]{0,3,7,14}; degrees=new[]{0,2,4,8}; break;
  case "add11": intervals=new[]{0,4,7,17}; degrees=new[]{0,2,4,10}; break;
  case "9": intervals=new[]{0,4,7,10,14}; degrees=new[]{0,2,4,6,8}; break;
  case "major ninth": intervals=new[]{0,4,7,11,14}; degrees=new[]{0,2,4,6,8}; break;
  case "minor ninth": intervals=new[]{0,3,7,10,14}; degrees=new[]{0,2,4,6,8}; break;
  case "11": intervals=new[]{0,4,7,10,14,17}; degrees=new[]{0,2,4,6,8,10}; break;
  case "13": intervals=new[]{0,4,7,10,14,21}; degrees=new[]{0,2,4,6,8,12}; break;
  case "7b5": intervals=new[]{0,4,6,10}; degrees=new[]{0,2,4,6}; break;
  case "7#5": intervals=new[]{0,4,8,10}; degrees=new[]{0,2,4,6}; break;
  case "7b9": intervals=new[]{0,4,7,10,13}; degrees=new[]{0,2,4,6,8}; break;
  case "7#9": intervals=new[]{0,4,7,10,15}; degrees=new[]{0,2,4,6,8}; break;
  case "7#11": intervals=new[]{0,4,7,10,18}; degrees=new[]{0,2,4,6,10}; break;
  default:throw new InvalidOperationException("Use a listed root-position chord quality or supply its exact pitches.");}
 string step;int alter,octave;int midi=ScoreComposer.Pitch(root,out step,out alter,out octave);string letters="CDEFGAB";int at=letters.IndexOf(step);var notes=new List<string>();for(int i=0;i<intervals.Length;i++){int position=at+degrees[i],oct=octave+position/7;string natural=letters[position%7]+oct.ToString();int accidental=midi+intervals[i]-ScoreComposer.Pitch(natural);ScoreComposer.Require(accidental>=-2&&accidental<=2,"Spell this unusual chord explicitly with pitch names.");notes.Add(letters[position%7]+(accidental<0?new string('b',-accidental):new string('#',accidental))+oct);}return String.Join(" plus ",notes);
 }
 static bool Extended(string q){return new[]{"minor add9","add9","add11","9","major ninth","minor ninth","11","13","7b5","7#5","7b9","7#9","7#11"}.Contains(q);}
 static string Suffix(string q){switch(q){
 case "major":return "";case "minor":return "m";case "major seventh":return "maj7";case "minor seventh":return "m7";
 case "major ninth":return "maj9";case "minor ninth":return "m9";case "minor add9":return "m(add9)";default:return q;}}
 static string Voiced(string root,string quality,string bass){
  string chord=Piano(root,quality);
  if(String.IsNullOrEmpty(bass))return chord;
  int rootPitch=ScoreComposer.Pitch(root);
  if(!Char.IsDigit(bass[bass.Length-1])){
   string step;int alter,octave;
   ScoreComposer.Pitch(root,out step,out alter,out octave);
   bass+=octave.ToString();
   if(ScoreComposer.Pitch(bass)>=rootPitch)bass=bass.TrimEnd('0','1','2','3','4','5','6','7','8','9','-')+(octave-1);
  }
  int bassPitch=ScoreComposer.Pitch(bass);
  ScoreComposer.Require(bassPitch<rootPitch,"Choose a slash bass below the chord root.");
  return String.Join(" plus ",new[]{bass}.Concat(chord.Split(new[]{" plus "},StringSplitOptions.None)
   .Where(note=>ScoreComposer.Pitch(note)%12!=bassPitch%12)));
 }
 public static string Expand(ComposerDocument score,ComposerContext cursor,string request){var part=score.Parts.First(p=>p.Id==cursor.PartId);string[] pieces=Regex.Split(request,"(\"[^\"]*\")");for(int i=0;i<pieces.Length;i+=2){string text=pieces[i];text=Regex.Replace(text,@"\bhemidemisemiquavers?\b","64th notes",RegexOptions.IgnoreCase);text=Regex.Replace(text,@"\bdemisemiquavers?\b","32nd notes",RegexOptions.IgnoreCase);text=Regex.Replace(text,@"\bsemiquavers?\b","16th notes",RegexOptions.IgnoreCase);text=Regex.Replace(text,@"\bsemibreves?\b","whole notes",RegexOptions.IgnoreCase);text=Regex.Replace(text,@"\bcrotchets?\b","quarter notes",RegexOptions.IgnoreCase);text=Regex.Replace(text,@"\bquavers?\b","eighth notes",RegexOptions.IgnoreCase);text=Regex.Replace(text,@"\bminims?\b","half notes",RegexOptions.IgnoreCase);text=ComposerLanguage.NormalizePhrase(text);text=Regex.Replace(text,@"\b(\d+)\s+and\s+(?:a\s+)?half\b","$1.5",RegexOptions.IgnoreCase);
 text=Regex.Replace(text,@"\b(up|down)\s*st(?:ur|ru)m\b",m=>m.Groups[1].Value+"strum",RegexOptions.IgnoreCase);text=Regex.Replace(text,@"\b(one|two|three|four)\s+and\s+(?:a\s+)?half\b",m=>(Array.IndexOf(new[]{"one","two","three","four"},m.Groups[1].Value.ToLowerInvariant())+1)+".5",RegexOptions.IgnoreCase);text=Regex.Replace(text,@"\bhalf[ \t]+(?:a[ \t]+)?beat\b(?![ \t]*\d)","0.5 beats",RegexOptions.IgnoreCase);text=Regex.Replace(text,@"\bfor\s+a\s+beat\b","for 1 beat",RegexOptions.IgnoreCase);
 string quality=@"m\(add9\)|\(add9\)|dominant thirteenth|dominant eleventh|dominant ninth|major ninth|minor ninth|minor add9|major9|minor9|add11|madd9|7#11|maj9|min9|7#5|7#9|7b5|7b9|11|13|m9|9|major seventh|minor seventh|diminished seventh|dominant seventh|half diminished|suspended second|suspended fourth|minor sixth|major7|minor7|maj7|min7|m7b5|dim7|dominant7|sus2|sus4|add9|major|minor|diminished|augmented|sixth|maj|min|dim|aug|m7|m6|7|6|m";
 text=Regex.Replace(text,@"\b([A-G](?:##|bb|#|b)?[0-9])\s*("+quality+@")(?:/([A-G](?:#|b)?-?[0-9]?))?\s+chord\b",m=>Voiced(m.Groups[1].Value,m.Groups[2].Value,m.Groups[3].Value),RegexOptions.IgnoreCase);
 text=Regex.Replace(text,@"\b(?:(open|standard)\s+)?([A-G](?:#|b)?)(?:\s*("+quality+@"))?(?:/([A-G](?:#|b)?))?\s+chord(\s+shape)?\b",m=>{int nearest=-1;foreach(var role in score.Parts)foreach(Match named in Regex.Matches(text.Substring(0,m.Index),@"\b(?:part\s+)?"+Regex.Escape(role.Name)+@"(?:\s+part)?\b",RegexOptions.IgnoreCase)){string prefix=text.Substring(0,named.Index);if(Regex.IsMatch(prefix,@"(?:dynamic|dynamics|marked)\s*$",RegexOptions.IgnoreCase))continue;if(named.Index>nearest){nearest=named.Index;part=role;}}string q=Quality(m.Groups[3].Success?m.Groups[3].Value:"major"),bass=m.Groups[4].Value;
 if(part.Kind!="Guitar"&&(bass.Length>0||Extended(q)))return Voiced(m.Groups[2].Value+"4",q,bass);
 ScoreComposer.Require(part.Kind=="Guitar","Give a piano chord's root octave, for example C4 major chord, or list its pitches with plus.");ScoreComposer.Require(part.Tuning.SequenceEqual(new[]{"E4","B3","G3","D3","A2","E2"}),"Named guitar shapes require standard six-string tuning. With another tuning, supply explicit string-fret pairs.");ScoreComposer.Require(part.Capo==0||m.Groups[5].Success,"With a capo, say chord shape explicitly, or supply exact string-fret pairs; a shape name does not guarantee the sounding key.");string key=m.Groups[2].Value+Suffix(q)+(bass.Length==0?"":"/"+bass),value;ScoreComposer.Require(Shapes.TryGetValue(key,out value),"That named guitar shape is not in the local catalog. Supply its string-fret pairs.");return value;},RegexOptions.IgnoreCase);pieces[i]=text;}return String.Join("",pieces);}
}}
