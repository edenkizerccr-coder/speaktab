using System;using System.Linq;
namespace AccessibleGuitarTabReader {
public static class FeatureTutorials {
 public const int ComposerStart=14;
 public static readonly int BrailleReadingTopic=Array.IndexOf(TutorialContent76.Topics,"Read and follow a score in Braille music");
 public static readonly int BrailleEntryTopic=Array.IndexOf(TutorialContent76.Topics,"Enter and check a passage in Braille music");
 public static readonly int HarmonicaTabTopic=Array.IndexOf(TutorialContent76.Topics,"Read a ten-hole harmonica tab");
 public const string ShortPianoExample="m1 b1 RH C4+E4+G4 hn\r\nb3 RH G4+B4+D4 hn\r\nb1 LH C3+C2 wn\r\nm2 b1 RH C4 qn\r\nb2 RH D4 hn\r\nb4 RH E4 qn\r\nb1 LH E3+E2 wn";
 public const string PianoExample="measure 1 beat 1 right hand C4 plus E4 plus G4 half notes\r\nbeat 3 right hand G4 plus B4 plus D4 half notes\r\nbeat 1 left hand C3 plus C2 whole notes\r\nmeasure 2 beat 1 right hand C4 quarter note\r\nbeat 2 right hand D4 half note\r\nbeat 4 right hand E4 quarter note\r\nbeat 1 left hand E3 plus E2 whole notes";
 public const string GuitarExample="measure 1 beat 1 string 6 fret 0 half note\r\nbeat 3 string 5 fret 2 half note\r\nmeasure 2 beat 1 string 4 fret 2 half note\r\nbeat 3 string 3 fret 0 half note";
 public const string VocalExample="measure 1 beat 1 C4 quarter note lyric \"Hel\"\r\nbeat 2 D4 quarter note lyric \"lo\"\r\nbeat 3 E4 half note lyric \"world\"";
 public static readonly string[] Topics=TutorialContent76.Topics.Skip(ComposerStart).ToArray();
 public static readonly string[] Lessons=TutorialContent76.Lessons.Skip(ComposerStart).ToArray();
 public static int TopicForCommand(string path) {
 string s=(path??"").Replace("&","").ToLowerInvariant();
 if(s=="ask or correct reading text (ctrl+r)")return 10;
 if(s.StartsWith("navigate > ")&&s.Contains("braille music panel"))return BrailleReadingTopic;
 if(s.StartsWith("composer > ")&&s.Contains("braille music"))return BrailleEntryTopic;
 if(s.StartsWith("file > ")&&s.Contains("return to composer"))return 14;
 if(s.StartsWith("file > export...")||s.StartsWith("file > export music files"))return 9;
 if(s.Contains("import tab from web address"))return 4;
 if(s.StartsWith("file > ")&&s.Contains("import harmonica tab"))return HarmonicaTabTopic;
 if(s.StartsWith("file > ")){if(s.Contains("find scores")||s.Contains("find notation")||s.Contains("classical")||s.Contains("instrument scores"))return 29;if(s.Contains("new score"))return 14;if(s.Contains("import pdf")||s.Contains("sheet music"))return 11;if(s.Contains("musical part"))return 22;if(s.Contains("companion")||s.Contains("manage reference file")||s.Contains("attach copied")||s.Contains("match copied")||s.Contains("braille"))return 24;if(s.Contains("remediate")||s.Contains("repair")||s.Contains("ask or fix")||s.Contains("ask about or correct")||s.Contains("correct music in a copy")||s.Contains("edit as composition"))return 10;if(s.Contains("find music")||s.Contains("find tabs")||s.Contains("find song tabs")||s.Contains("paste copied")||s.Contains("import tab from web address"))return 4;if(s.Contains("saved")||s.Contains("save file")||s.Contains("save reading")||s.Contains("my readings")||s.Contains("export reading")||s.Contains("export midi"))return 9;if(s.Contains("exit"))return 28;if(s=="file > open..."||s=="file > open file..."||s=="open"||s=="open..."||s.Contains("open tab")||s.Contains("open music file")||s.Contains("practice demo")||s.Contains("new tab")||s.Contains("read tab"))return 0;return -1;}
 if(s.StartsWith("navigate > ")){if(s.Contains("piano staff")||s.Contains("score information")||s.Contains("tuning"))return 22;if(s.Contains("describe current music")||s.Contains("move through sections"))return 3;return 2;}
 if(s.StartsWith("playback > "))return s.Contains("settings")||s.Contains("instrument sound")?25:5;
 if(s.StartsWith("practice > ")){if(s.Contains("drums"))return 25;if(s.Contains("concise")||s.Contains("compact"))return 8;if(s.Contains("import summary"))return 10;if(s.Contains("skip empty"))return 2;if(s.Contains("loop")||s.Contains("count-in")||s.Contains("automatic playback speed")||s.Contains("speed-increase status"))return 6;if(s.Contains("playback speed"))return 5;if(s.Contains("bookmark")||s.Contains("write or edit a note")||s.Contains("practice reminder")||s.Contains("practice note")||s.Contains("practice position"))return 23;return -1;}
 if(s.StartsWith("chatgpt > ")||s.StartsWith("chatgpt and claude > ")||s.StartsWith("chatgpt, claude and gemini > "))return 12;
 if(s.StartsWith("ai teacher > "))return 26;
 if(s.StartsWith("voice control > "))return 7;
 if(s.StartsWith("voice > "))return s.Contains("free reader")||s.Contains("voice control")||s.Contains("navigation voice")||s.Contains("exact microphone")||s.Contains("spoken reader")||s.Contains("which voice mode")?7:26;
 if(s.StartsWith("settings > reading > "))return 2;
 if(s.StartsWith("settings > saved readings > "))return 9;
 if(s.StartsWith("settings > playback and practice > "))return 25;
 if(s.StartsWith("settings > chatgpt > ")||s.StartsWith("settings > chatgpt and claude > ")||s.StartsWith("settings > chatgpt, claude and gemini > "))return 12;
 if(s.StartsWith("settings > ai teacher > "))return s.Contains("reference file")?24:26;
 if(s.StartsWith("settings > voice control > "))return 7;
 if(s.StartsWith("settings > keyboard > "))return 13;
 if(s.StartsWith("settings > voice and chatgpt > "))return 26;
 if(s.StartsWith("settings > "))return s.Contains("braille")?BrailleReadingTopic:1;
 if(s.StartsWith("help > keyboard > ")||s.StartsWith("help > find a command"))return 1;
 if(s.StartsWith("help > ")&&s.Contains("voice control phrases"))return 7;
 if(s.StartsWith("help > ")&&s.Contains("braille music course"))return BrailleReadingTopic;
 if(s.StartsWith("help > "))return 28;
 if(s.StartsWith("composer > ")){
 if(s.Contains("speaktab menu"))return 1;
 if(s.Contains("choose model")||s.Contains("connect or load chatgpt"))return 21;
 if(s.Contains("chatgpt reply")||s.Contains("answer chatgpt")||s.Contains("send reply")||s.Contains("new composition request")||s.Contains("connection and chatgpt")||s.Contains("connect / load models"))return 21;
 if(s.Contains("harmonic"))return 17;
 if(s.Contains("return to composer")||s.Contains("return to reader")||s.Contains("return to score"))return 14;
 if(s.Contains("guided tutorials")||s.Contains("how to compose")||s.Contains("composer commands")||s.Contains("new score")||s.Contains("score settings")||s.Contains("time and key signature"))return 14;
 if(s.Contains("interpret")||s.Contains("dictation")||s.Contains("load available models"))return 21;
 if(s.Contains("violin or harp")||s.Contains("string or harp"))return 31;if(s.Contains("aligned voices"))return 32;if(s.Contains("lyrics"))return 30;if(s.Contains("guitar or ukulele pattern"))return 33;if(s.Contains("guitar pattern"))return 17;
 if(s.Contains("lyrics")||s.Contains("add part")||s.Contains("part settings")||s.Contains("remove part"))return 18;
 if(s.Contains("undo")||s.Contains("redo")||s.Contains("edit selected")||s.Contains("delete selected")||s.Contains("measure tools")||s.Contains("expression"))return 19;
 if(s=="composer > open... (ctrl+o)"||s.Contains("save project")||s.Contains("open project")||s.Contains("export musicxml")||s.Contains("export midi")||s.Contains("export guitar pro")||s.Contains("read added notes")||s.Contains("read score")||s.Contains("play score")||s.Contains("stop")||s.Contains("hear proposed"))return 20;
 if(s.Contains("choose notes and rhythm")||s.Contains("add notes")||s.Contains("preview direct")||s.Contains("preview described music")||s.Contains("apply reviewed")||s.Contains("discard proposal"))return 15;
 }
 return -1;
 }
}
}
