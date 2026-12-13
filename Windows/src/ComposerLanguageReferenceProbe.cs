using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Reflection;using System.Text.RegularExpressions;using AccessibleGuitarTabReader;
class ComposerLanguageReferenceProbe {
static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
static ComposerDocument Parse(string text,ComposerDocument d=null,ComposerContext c=null){d=d??new ComposerDocument();return ScoreComposer.Apply(d,ComposerLanguage.Local(d,c??new ComposerContext(),text));}
static void Reject(Action f,string message){bool failed=false;try{f();}catch{failed=true;}Check(failed,message);}
static ComposerDocument Instrument(string kind,string name=null){var d=new ComposerDocument();d.Parts[0]=new ComposerPart{Kind=kind,Name=name??kind,Clef=ComposerInstruments.DefaultClef(kind),Tuning=ComposerInstruments.DefaultTuning(kind)};return d;}
static int Main(){try{
var c=new ComposerContext{Measure=1,Beat=1,Staff=1,Voice=1,Duration="quarter"};
var resets=Parse("measure 2 beat 1 left hand C3 half note; beat 3 D4 quarter note",null,c);
Check(resets.Events.Select(e=>e.Measure).SequenceEqual(new[]{2,2})&&resets.Events.Select(e=>e.Staff).SequenceEqual(new[]{2,1}),"The documented measure carry and staff-default reset are exact");
var independent=Parse("measure 2 beat 1 C4 half note; beat 3 D4 quarter note");Check(independent.Events.Select(e=>e.Beat).SequenceEqual(new[]{1m,3m}),"Separate instructions use their stated beats rather than implicit continuation");
foreach(string duration in new[]{"whole","half","quarter","eighth","sixteenth","16th","thirty-second","thirty second","32nd","sixty-fourth","sixty fourth","64th","128th"})Check(Parse("C4 "+duration+" note").Events.Count==1,"Documented duration word: "+duration);
foreach(string shorthand in new[]{"wn","hn","qn","en","sn","qn.","hn..","/w","/h","/q","/e","/s","/q.","/h.."})Check(Parse("m1 b1 C4 "+shorthand).Events.Count==1,"Documented duration shorthand: "+shorthand);
Reject(()=>Parse("C4 dotted 128th note"),"The documented dotted-128th timing boundary is explicit");Reject(()=>Parse("C4 double dotted 64th note"),"The documented double-dotted-64th timing boundary is explicit");var durationChoices=(string[])typeof(ScoreComposerForm).Assembly.GetType("AccessibleGuitarTabReader.ComposerDialogs").GetMethod("DurationNames").Invoke(null,null);Check(!durationChoices.Contains("dotted 128th")&&durationChoices.Contains("dotted 64th")&&durationChoices.Contains("double dotted 32nd"),"The duration selector offers the supported dotted values and omits invalid subdivisions");
var sequence=Parse("measure 1 beat 1 C4 then D4 then E4 eighth notes triplet");Check(sequence.Events.Count==3&&sequence.Events.All(e=>e.TupletActual==3&&e.TupletNormal==2)&&ScoreComposer.Duration(sequence.Events[0].Duration,3,2)==3360,"The documented three triplet eighth notes fill one quarter-note beat");
var chord=Parse("m1 b1 RH C4+E4+G4 hn");Check(chord.Events.Single().Pitches.Select(p=>p.Name).SequenceEqual(new[]{"C4","E4","G4"}),"The exact short chord example is simultaneous");
var pitched=Parse("measure one beat two C sharp four plus E four quarter note lyric \"Hello\"");Check(pitched.Events.Single().Lyrics.Single().Text=="Hello"&&pitched.Events.Single().Pitches[0].Name=="C#4","Spoken-style pitch words and a quoted single lyric preserve their meanings");
Check(Parse("measure 1 beat 3 rest half note").Events.Single().Rest,"The documented rest phrase occupies a half note");
var six=new ComposerDocument();six.Settings.Numerator=6;six.Settings.Denominator=8;Check(Parse("C4 then D4 quarter notes",six).Events.Select(e=>e.Beat).SequenceEqual(new[]{1m,3m}),"Numbered beats follow the denominator in 6/8");
var g=Parse("E4 string 1 fret 0 quarter note",Instrument("Guitar"));Check(g.Events.Single().Pitches.Single().String==1,"The guitar pitch/string/fret example agrees with its actual tuning");
var uke=Parse("string 4 fret 0 quarter note",Instrument("Ukulele"));Check(uke.Events.Single().Pitches.Single().Name=="G4","Ukulele uses its own explicit high-G tuning");
var drums=Parse("measure 1 beat 1 Bass Drum 1 plus Closed Hi-Hat quarter note; beat 2 Acoustic Snare quarter note",Instrument("Percussion","Drum kit"));Check(drums.Events.Count==2&&drums.Events[0].Pitches.Select(p=>p.PercussionKey).SequenceEqual(new[]{36,42})&&drums.Events[1].Pitches.Single().PercussionKey==38,"The exact drum example preserves simultaneous and successive hits");
foreach(string sound in ComposerPercussion.Names)Check(Parse(sound+" quarter note",Instrument("Percussion","Drum kit")).Events.Single().Pitches.Single().PercussionKey>=35,"Every documented named drum sound is accepted: "+sound);
foreach(string alias in new[]{"kick","kick drum","bass drum","snare","snare drum","closed hat","open hat","hi hat"})Check(Parse(alias+" quarter note",Instrument("Percussion","Drum kit")).Events.Count==1,"Documented drum alternative: "+alias);
foreach(string tempo in new[]{"tempo 96","set tempo 96","tempo to 96","set tempo to 96 bpm"})Check(Parse(tempo).Settings.Tempo==96,"Documented local tempo form: "+tempo);
var selected=Parse("C4 quarter note");c.SelectedId=selected.Events.Single().Id;foreach(string remove in new[]{"delete selected","delete selected event","delete selected note","remove selected","remove selected event","remove selected note"})Check(Parse(remove,selected,c).Events.Count==0,"Documented selected deletion: "+remove);
Reject(()=>Parse("C4 and E4 quarter notes"),"Ambiguous and is rejected as the reference states");Reject(()=>Parse("C4 plus E4 then G4 quarter notes"),"Mixed simultaneous and successive grouping requires separate phrases");Check(Parse("C4 quarter note staccato").Events.Single().Articulation=="staccato","Documented local staccato attaches to its note");Reject(()=>Parse("C4 tie quarter note"),"Tie belongs in pitch-editing lines, not the local description language");Reject(()=>Parse("C4 D4 quarter notes lyric \"Hello\""),"One quoted lyric is not silently distributed across several notes");Reject(()=>Parse("transpose measures 1 through 2 up two semitones"),"Arranging requests require Measure tools or explicit interpretation");
var simultaneous=(List<ComposerPitch>)typeof(ScoreComposerForm).Assembly.GetType("AccessibleGuitarTabReader.ComposerDialogs").GetMethod("ParsePitches").Invoke(null,new object[]{"C4\nE4",new ComposerPart()});Check(simultaneous.Count==2,"The event editing box treats its separate lines as simultaneous pitches");
string language=ComposerLanguageReference.Text,words=ComposerLanguageReference.VoiceWords;foreach(string phrase in VoiceNavigationForm.Commands)Check(words.IndexOf(phrase,StringComparison.OrdinalIgnoreCase)>=0,"Complete voice word reference: "+phrase);foreach(var alias in VoiceNavigationForm.AlternativePhrases)Check(words.IndexOf(alias.Key,StringComparison.OrdinalIgnoreCase)>=0&&words.IndexOf(alias.Value,StringComparison.OrdinalIgnoreCase)>=0,"Complete voice alternative: "+alias.Key);
Check(ScoreComposerForm.HelpText.Contains(language)&&language.Contains("A named measure uses the visible Entry beat")&&language.Contains("A new line or semicolon does not advance the beat")&&language.Contains("Starting position and options")&&language.Contains("Start dictation")&&words.Contains("screen-reader-only"),"The actual composing reference includes language rules and separates the microphone routes");
var select=typeof(ScoreComposerForm).Assembly.GetType("AccessibleGuitarTabReader.AppLocale",true)
 .GetMethod("Select",BindingFlags.NonPublic|BindingFlags.Static);
select.Invoke(null,new object[]{"it-IT"});
try{
 string italian=ComposerLanguageReference.Text;
 string piano=ComposerLanguageReference.PianoText;
 string voice=ComposerLanguageReference.VoiceWords;
 var shortcut=new Regex(@"(?:(?:Ctrl|Alt|Shift)\+)+(?:Page\s*(?:Up|Down)|Left|Right|Enter|Tab|Space|[A-Z0-9])|\bF(?:1[0-2]|[1-9])\b");
 foreach(Match key in shortcut.Matches(language))
  Check(italian.Contains(key.Value),"Italian composing reference preserves "+key.Value);
 Check(italian.StartsWith("RIFERIMENTO PER LA COMPOSIZIONE") && italian.Contains("E4") &&
  italian.Contains("measure 1 beat 1 C4 quarter note then E4 quarter note") &&
  !italian.Contains("A named measure uses the visible Entry beat"),
  "Italian composing reference keeps literal English parser examples but Italian explanation");
 Check(piano.Contains(italian) && piano.Contains("Ctrl+Shift+H") && piano.Contains("pentagramma 2"),
  "Italian piano reference includes piano guidance and the complete composing routes");
 foreach(string phrase in VoiceNavigationForm.Commands)
  Check(voice.IndexOf(phrase,StringComparison.OrdinalIgnoreCase)>=0,"Italian voice reference keeps accepted phrase: "+phrase);
 foreach(var alias in VoiceNavigationForm.AlternativePhrases)
  Check(voice.IndexOf(alias.Key,StringComparison.OrdinalIgnoreCase)>=0&&voice.IndexOf(alias.Value,StringComparison.OrdinalIgnoreCase)>=0,
   "Italian voice reference keeps accepted alternative: "+alias.Key);
 Check(VoiceNavigationForm.ExactPhraseHelp==voice,
  "Italian exact-phrase button opens the complete localized voice reference");
 Check(ScoreLookupCatalog.Guide.StartsWith("TROVARE UNO SPARTITO") &&
  ScoreLookupCatalog.Guide.Contains("Ctrl+Page Down") && !ScoreLookupCatalog.Guide.Contains("Use Ctrl+Shift+F"),
  "Italian notation-source F1 guide preserves score navigation keys");
 Check(ReaderForm.VoiceModeHelp.StartsWith("STRUMENTI VOCALI DI SPEAKTAB") &&
  ReaderForm.VoiceModeHelp.Contains("Ctrl+Shift+X") && !ReaderForm.VoiceModeHelp.Contains("Written ChatGPT"),
  "Italian speech-tools help explains the three microphone routes in Italian");
 string tabs=(string)typeof(ReaderForm)
  .GetProperty("FindTabsText",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
 Check(tabs.StartsWith("COME TROVARE MUSICA LEGGIBILE") && tabs.Contains("Ctrl+O") &&
  tabs.Contains("non disponibile") && !tabs.Contains("HOW TO FIND A TAB"),
  "Italian Find tabs help states the printed-sheet pause and keeps file routes");
 Check(voice.StartsWith("RIFERIMENTO COMPLETO AI COMANDI VOCALI") && voice.Contains("frasi inglesi fisse") &&
  voice.Contains("go to measure NUMBER") && !voice.Contains("These are the fixed words"),
  "Italian voice reference identifies the required English spoken grammar without English explanatory prose");
}finally{select.Invoke(null,new object[]{"en-US"});}
Check(ComposerLanguageReference.Text==language && ComposerLanguageReference.VoiceWords==words,
 "Returning to English restores the complete original references");
string root=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,".."));string manual=File.ReadAllText(Path.Combine(root,"docs/SpeakTab User Manual.txt")).Replace("\r\n","\n");string reference=File.ReadAllText(Path.Combine(root,"docs/Composer language and voice words.txt")).Replace("\r\n","\n");Check(reference.Contains("A new line or semicolon does not advance the beat")&&reference.Contains("Starting position and options")&&reference.Contains("Score tools")&&reference.Contains("Alt+I"),"The dedicated public language reference retains current parser and Composer control rules");Check(manual.Contains("Starting position and options")&&manual.Contains("Score tools")&&manual.Contains("Ctrl+Alt+B")&&manual.Contains("Alt+I"),"The manual integrates Composer controls and the optional ChatGPT route");
return 0;}catch(Exception e){Console.WriteLine(e.GetBaseException());return 1;}}
}
