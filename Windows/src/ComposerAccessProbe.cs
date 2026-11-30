using System;using System.Linq;using AccessibleGuitarTabReader;
class ComposerAccessProbe {
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);}
 static ComposerDocument Score(){var s=new ComposerDocument();s.Parts[0].Kind="Guitar";s.Parts[0].Name="Guitar";s.Parts[0].Tablature=true;return s;}
 static ComposerDocument Parse(string text){var s=Score();return ScoreComposer.Apply(s,ComposerLanguage.Local(s,new ComposerContext(),text));}
 static void Reject(string text){try{Parse(text);}catch{Console.WriteLine("PASS rejected "+text);return;}throw new Exception("Accepted invalid phrase: "+text);}
 static int Main(){try{
 string pairs="6-3, 5-2, 4-0, 3-0, 2-3, 1-3";
 var s=Parse("measure 1, beat 1, "+pairs+", 2.5 beats then repeat chord for 1.5 beats");
 Check(s.Events.All(e=>e.Pitches.Count==6),"all six exact string-fret pairs retained");
 Check(s.Events.Sum(e=>ScoreComposer.Duration(e.Duration))==4*ScoreComposer.Quarter,"exact four-beat total");
 var attacks=s.Events.Where(e=>!s.Events.Any(p=>ScoreComposer.Start(s,p,ScoreComposer.Starts(s))+ScoreComposer.Duration(p.Duration)==ScoreComposer.Start(s,e,ScoreComposer.Starts(s))&&p.Pitches.All(n=>n.TieNext))).ToList();
 Check(attacks.Count==2&&attacks[0].Beat==1&&attacks[1].Beat==3.5m,"two chord attacks at beats 1 and 3.5");
 s=Parse("measure 1 beat 1 downstrum "+pairs+" for two and a half beats then upstroke repeat chord for one and a half beats");
 Check(s.Events.Count(e=>e.Stroke=="down")==1&&s.Events.Count(e=>e.Stroke=="up")==1,"down and up attacks, no extra strum on tied continuation");
 s=Parse("6-3 plus 5-2 half then same chord quarter");Check(s.Events.Count==2,"named lengths and same chord");
 s=Parse("measure 1 beat 4 6-3 for 2 beats");Check(s.Events.Count==2&&s.Events[0].Pitches[0].TieNext&&s.Events[1].Measure==2,"tie across a barline");
 Reject("7-3 quarter");Reject("6-37 quarter");Reject("6-3 plus 6-2 quarter");Reject("6-3 for 0 beats");Reject("6-3 for 2 beats magically");Reject("6-3 upstrum downstrum quarter");
 Console.WriteLine("ALL PASSED");return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}}
}
