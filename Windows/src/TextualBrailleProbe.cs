using System;using System.Linq;using AccessibleGuitarTabReader;
class TextualBrailleProbe {
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static int Main(){try{
  string contracted=TextualBraille.Translate("the and for with\nString 1, fret 3.");
  Check(contracted.StartsWith("! & = )\r\n"),"Actual bundled Liblouis produces known UEB grade 2 contractions by default");
  Check(contracted.Contains("#A")&&contracted.Contains("#C"),"Textual fret numbers retain numeric indicators");
  string grade1=TextualBraille.Translate("the and for with",false);Check(grade1.StartsWith("THE AND FOR WITH"),"Optional uncontracted output uses its own table");
  string prose=TextualBraille.Prose(SavedReadingStore.Header+"\n# Song\n## Measure 1\nString 1 fret 3\n## IMPORTED SOURCE TEXT OR SCORE SUMMARY\nPRIVATE-RAW-TAB\n## REOPENABLE READING DATA\nPRIVATE-PAYLOAD");
  Check(prose.Contains("String 1 fret 3")&&!prose.Contains("PRIVATE")&&!prose.Contains(SavedReadingStore.Header),"Textual export includes reading prose without tab diagrams or serialized payload");
  string pages=TextualBraille.Paginate(new string('A',90)+"\n"+String.Join("\n",Enumerable.Repeat("ONE",30).ToArray()),40,25);
  Check(pages.Contains("\f")&&pages.Split(new[]{'\r','\n','\f'},StringSplitOptions.RemoveEmptyEntries).All(l=>l.Length<=40),"BRF wraps to forty cells and paginates after twenty-five lines");
  return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}}
}
