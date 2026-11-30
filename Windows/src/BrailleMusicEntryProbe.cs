using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class BrailleMusicEntryProbe
{
    static readonly Type Entry = typeof(ScoreComposer).Assembly.GetType("AccessibleGuitarTabReader.BrailleMusicEntry", true);

    static object Call(string name, params object[] args)
    {
        try { return Entry.GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, args); }
        catch (TargetInvocationException error) { throw error.InnerException; }
    }

    static ComposerDocument Practice(string text) { return (ComposerDocument)Call("Practice", text); }
    static void Check(bool condition, string label) { if (!condition) throw new Exception(label); Console.WriteLine("PASS: " + label); }

    [STAThread]
    static int Main(string[] arguments)
    {
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs request)
        {
            string simple = new AssemblyName(request.Name).Name;
            foreach (string folder in new[] { @"..\vendor\meltysynth", @"..\vendor\pdfprobe" })
            {
                string path = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    folder, simple + ".dll"));
                if (File.Exists(path)) return Assembly.LoadFrom(path);
            }
            return null;
        };
        try { return Run(arguments); }
        catch (Exception error)
        {
            Console.Error.WriteLine("FAIL " + error.GetType().FullName + ": " + error.Message);
            try { Console.Error.WriteLine(error.StackTrace); } catch { }
            return 1;
        }
    }

    static int Run(string[] arguments)
    {
        if (arguments.Length == 1 && arguments[0] == "--reading")
        {
            var checkedAnswers = (string[])Entry.GetField("Answers", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            CheckHelpExercises(checkedAnswers);
            CheckReadingCourse();
            return 0;
        }
        if (arguments.Length == 1)
        {
            CheckReaderScore(arguments[0]);
            return 0;
        }
        if (arguments.Length == 2)
        {
            var converter = Entry.Assembly.GetType("AccessibleGuitarTabReader.PianoBrailleTranscription", true);
            var transcribe = converter.GetMethod("FromMusicXml", BindingFlags.Static | BindingFlags.NonPublic);
            string brf = (string)transcribe.Invoke(null, new object[]{arguments[0]});
            Check(brf.Split(new[]{"\r\n"},StringSplitOptions.RemoveEmptyEntries).All(line=>line.Length<=40) &&
                brf.Contains(".>")&&brf.Contains("_>")&&brf.EndsWith("<K\r\n"),"MusicXML export keeps both hands within the BRF line width");
            if(Path.GetFileName(arguments[0]).Equals("Gymnopedie.mxl",StringComparison.OrdinalIgnoreCase))
                Check(brf.Contains(">LENT ET DOULOUREUX>")&&brf.Contains("#1")&&brf.Contains("#2")&&brf.Contains(">D")&&brf.Contains(">3"),
                    "Satie retains the tempo words, alternate endings, and hairpin directions");
            File.WriteAllText(arguments[1], brf, System.Text.Encoding.ASCII);
            return 0;
        }
        var answers = (string[])Entry.GetField("Answers", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        Check(answers.Length == 23, "Twenty-three checked Braille exercises match the course chooser");
        CheckHelpExercises(answers);
        CheckReadingCourse();
        Console.WriteLine("Course menu and reading lessons verified.");
        for (int i = 0; i < answers.Length; i++) Check((bool)Call("CheckLesson", i, answers[i]), "Exercise " + i);
        Console.WriteLine("All Braille answer validators passed.");
        var score = Practice(answers[7]);
        Console.WriteLine("Treble chord events: " + score.Events.Count);
        Check(score.Events.Single().Pitches.Select(p => p.Name).SequenceEqual(new[] { "E4", "C4" }), "Treble chord");
        Check(Practice((string)Call("DecodeAscii", "^<1\"?:")).Events[1].Pitches[0].Name == "D4", "Computer Braille decode");
        Check(Practice("\u2818\u2823\u2802\u2810\u2839\u2831").Events.Count == 2, "Unicode entry");
        Check(Practice("5 1456 156 1246 12456").Events.All(e => e.Duration == "quarter"), "Complete measure resolves larger durations");
        Check(Practice("6 126 2 5 13456 1356 12346 123456").Events.All(e => e.Duration == "16th"), "Explicit smaller values stay short");
        Check(Practice("45 126 2 5 1456 2456").Events[1].Pitches[0].Name == "B3", "Seventh in same octave resolves as a descending second");
        Check(Practice("45 126 2 146 146 5 12456 16 12456").Events.Select(e => e.Pitches[0].Name).SequenceEqual(new[] { "F##4", "F4" }), "Double sharp and natural");
        Check(Practice("45 126 2 126 126 5 12456").Events[0].Pitches[0].Name == "Fbb4", "Double flat");
        Check(Practice("45 126 2 4 4 246 6 6 1456").Events.Select(e => e.Pitches[0].Name).SequenceEqual(new[] { "A0", "C8" }), "Both ends of the piano keyboard");
        try { Practice("5 1456 156"); throw new Exception("Unexpected guessed incomplete rhythm"); }
        catch (InvalidDataException expected) { Check(expected.Message.Contains("More than one rhythm"), expected.Message); }
        var tripleDotted = Practice("45 126 2 5 1345 3 3 3 6 126 2 13456");
        Check(tripleDotted.Events[0].Duration == "triple dotted half" &&
            tripleDotted.Events[1].Beat == 4.75m, "Three rhythm dots add seven eighths of the original half note");
        var tripleDottedXml = new System.Xml.XmlDocument();
        tripleDottedXml.LoadXml(ComposerMusicXml.Export(tripleDotted));
        Check(tripleDottedXml.SelectNodes("//note[1]/dot").Count == 3, "MusicXML preserves all three dots");
        var tied = Practice(answers[6]);
        Check(tied.Events.Count == 2 && tied.Events[1].Measure == 2 && tied.Events[0].Pitches[0].TieNext, "Tie across measures");
        Check(ComposerMusicXml.Export(tied).Contains("type=\"stop\""), "MusicXML export retains tie");
        var piano = Practice(answers[1]);
        Check(piano.Events.Count == 10 && piano.Events.Count(e => e.Staff == 2) == 2, "Two measures in both hands");
        Check(piano.Events.First(e => e.Staff == 2).Pitches.Select(pitch => pitch.Name).SequenceEqual(new[] { "C3", "G3" }), "Left-hand intervals ascend");
        Check(ComposerPlayback.Plan(piano, 1, 2, "P1").Sounds.Count(sound => sound.Start == 0) == 3, "Both hands sound on beat one");
        const string polyphony = "46 345 5 1456 156 1246 12456 126 345 456 12356 / 5 1256 1246 156 1456 126 345 456 234 2345\n456 345 45 13456 35 / 45 13456 346";
        var voices = Practice(polyphony);
        Check(voices.Events.Count(e => e.Staff == 1 && e.Voice == 2 && e.Beat == 1) == 2, "Each in-accord begins on the same beat");
        Check(voices.Events.Single(e => e.Voice == 2 && e.Beat == 3).Pitches[0].Name == "B3", "Independent voice has its own beat positions");
        var pianoXml = ComposerMusicXml.Export(voices);
        Check(pianoXml.Contains("<backup>") && pianoXml.Contains("<staff>2</staff>") && pianoXml.Contains("<voice>2</voice>"), "MusicXML preserves staves and independent voice");
        var pedaled = Practice("46 345 5 1456 156 1246 12456\n456 345 3 126 14 456 1456 3 125 16 14 1345");
        var pedal = pedaled.Spans.Single();
        Check(pedal.Kind == "pedal" && pedal.Staff == 2 && pedal.StartBeat == 1 && pedal.EndBeat == 2.5m, "Pedal release follows the marked event at its attack");
        Check(ComposerPlayback.Plan(pedaled, 1, 1, "P1").Sounds.Any(sound => sound.Midi == 60 && sound.Duration > .9), "Left-hand pedal sustains the right hand");
        Check(ComposerMusicXml.Export(pedaled).Contains("damper-pedal=\"yes\""), "Pedal reaches MusicXML");
        var dynamics = Practice(answers[11]);
        var sounds = ComposerPlayback.Plan(dynamics, 1, 1, "P1").Sounds;
        Check(dynamics.Events[0].Dynamic == "p" && dynamics.Events[2].Dynamic == "f" && sounds[2].Gain > sounds[0].Gain,
            "Braille dynamics change playback level");
        var dynamicXml = ComposerMusicXml.Export(dynamics);
        Check(dynamicXml.Contains("<p />") && dynamicXml.Contains("<f />"), "Braille dynamics reach MusicXML");
        Check(Practice("345 1234 3 146 5 12456 12456 1256 1456").Events[0].Dynamic == "p", "Dot 3 separates dynamic and accidental");
        Check(((string)Call("LessonFeedback", 11, answers[11].Replace("345 124 5", "345 1234 5"))).Contains("beat 3"),
            "Exercise explains the position of a wrong dynamic");
        Check(((string)Call("LessonFeedback", 12, answers[12].Replace("3 126 14 ", "").Replace(" 16 14", ""))).Contains("pedal"),
            "Exercise checks pedal as well as notes");
        var chordTie = Practice("45 126 2 5 1246 346 46 14 1246 346");
        Check(chordTie.Events[0].Pitches.All(note => note.TieNext), "Ties between chords");
        var oneChordTone = Practice("45 126 2 46 1246 5 346 4 14 1246 5 346");
        Check(oneChordTone.Events[0].Pitches[1].Name == "C4" && oneChordTone.Events[0].Pitches.Count(note => note.TieNext) == 1, "Compound interval and single tied chord tone");
        Check((string)Call("EnteredCells", "5 1456 / 5 156") == "\u2810\u2839\u2800\u2810\u2831", "Readback preserves exact six-dot masks");
        Check((string)Call("EnteredBrf", "5 1456 / 5 156") == "\"? \":\r\n", "BRF preserves cells and blank boundaries");
        var finalLesson = Practice(answers[13]);
        Check(finalLesson.Events.Count == 22 && finalLesson.Events.Count(e => e.Staff == 2) == 6 && finalLesson.Spans.Single().StartMeasure == 3,
            "Four-measure lesson preserves both hands, pedal and voices");
        var triplets = Practice("46 345 3 23 5 145 15 124 12456 1256 1456\n456 345 456 13456 35");
        var upper = triplets.Events.Where(e => e.Staff == 1).ToList();
        Check(upper.Count == 6 && upper.Take(3).All(e => e.Duration == "eighth" && e.TupletActual == 3 && e.TupletNormal == 2) &&
            upper[3].Beat == 2, "Triplet fills beat one of a two-hand measure");
        Check(ComposerMusicXml.Export(triplets).Contains("<actual-notes>3</actual-notes>"), "MusicXML retains triplet timing");
        var waltz = new ComposerDocument();
        waltz.Settings.Numerator = 3;
        var waltzProposal = (ComposerProposal)Call("Build", waltz, new ComposerContext(), "46 345 5 1456 156 1246\n456 345 3 134");
        Check(ScoreComposer.Apply(waltz,waltzProposal).Events.Single(entry=>entry.Staff==2).Duration=="dotted half",
            "A whole-measure rest fills a silent hand in 3/4");
        var shortSlur = Practice("5 1456 14 156 14 1246 12456");
        Check(shortSlur.Spans.Single().Kind == "slur" && shortSlur.Spans.Single().EndBeat == 3 &&
            ComposerMusicXml.Export(shortSlur).Contains("<slur type=\"start\""), "Short slur connects two separate attacks and reaches MusicXML");
        var pause = Practice("146 5 12456 126 123 16 12456 1256 1236");
        var pauseCopy = ComposerJson.Clone(pause);
        string pauseXml = ComposerMusicXml.Export(pauseCopy);
        Check(pauseCopy.Events[0].Fermata && pauseXml.Contains("<fermata") &&
            pauseXml.Contains("<accidental>sharp</accidental>") && pauseXml.Contains("<accidental>natural</accidental>"),
            "Fermata and explicit accidentals survive saved project and MusicXML");
        const string partialVoices = "46 345 45 126 2 5 1456 156 46 13 5 1246 12456 5 2 456 1235\n456 345 456 13456 35";
        var divided = Practice(partialVoices);
        var independent = divided.Events.Single(entry => entry.Staff == 1 && entry.Voice == 2);
        Check(independent.Beat == 3 && independent.Duration == "half" && independent.Pitches[0].Name == "G3",
            "A part-measure in-accord starts both branches on beat three");
        Check(ComposerMusicXml.Export(divided).Contains("<voice>2</voice>"), "MusicXML preserves the part-measure voice");
        try { Practice(partialVoices.Replace("456 1235\n", "456 1256\n")); throw new Exception("Unequal in-accord accepted"); }
        catch (InvalidDataException) { }
        var translation = Entry.Assembly.GetType("AccessibleGuitarTabReader.PianoBrailleTranscription", true);
        var transcribeTriplet = translation.GetMethod("Transcribe", BindingFlags.Static | BindingFlags.NonPublic);
        string tripleBrf = (string)transcribeTriplet.Invoke(null, new object[] { triplets });
        Check(tripleBrf.Contains(".>'2\"DEF") && tripleBrf.Contains("_>_Y9"), "BRF retains triplet and left-hand chord");
        var twoFlats = new ComposerDocument();
        twoFlats.Settings.KeyFifths = -2;
        twoFlats.Settings.Measures = 1;
        var keyAccidentals = ScoreComposer.Apply(twoFlats, (ComposerProposal)Call("Build", twoFlats, new ComposerContext(),
            "5 2456 2456 16 2456 126 2456"));
        string keyBrf = (string)transcribeTriplet.Invoke(null, new object[]{keyAccidentals});
        Check(keyBrf.Contains("<<#D4") && keyBrf.Contains("\"WW*W<W"),
            "The key covers the first two B-flats and the printed natural and flat are preserved");

        var ambiguous = new ComposerDocument();
        ambiguous.Settings.Numerator = 17;
        ambiguous.Settings.Denominator = 32;
        ambiguous.Settings.Measures = 1;
        var halfThenThirtySecond = ScoreComposer.Apply(ambiguous, (ComposerProposal)Call("Build", ambiguous, new ComposerContext(),
            "45 126 2 5 1345 6 126 2 135"));
        string tripletFile = Path.Combine(Path.GetTempPath(), "Braille-triplet-" + Guid.NewGuid() + ".musicxml");
        try
        {
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(halfThenThirtySecond));
            var readMeasures = translation.GetMethod("ReadMeasures", BindingFlags.Static | BindingFlags.NonPublic);
            var liveRows = (System.Collections.IDictionary)readMeasures.Invoke(null, new object[]{tripletFile,0});
            var firstRow = liveRows[0];
            string liveText = (string)firstRow.GetType().GetField("Text", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(firstRow);
            Check(!liveText.Contains(",<1")&&!liveText.Contains("^<1"),"The live panel omits both value signs even for ambiguous rhythms");
            var transcribeFile = translation.GetMethod("FromMusicXml", BindingFlags.Static | BindingFlags.NonPublic);
            string exported = (string)transcribeFile.Invoke(null,new object[]{tripletFile});
            Check(!exported.Contains(",<1")&&!exported.Contains("^<1"),
                "MusicXML to BRF omits both generated value signs even in half-note and 32nd-note passages");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(triplets));
            Check((string)transcribeFile.Invoke(null, new object[] { tripletFile }) == tripleBrf,
                "Triplet and chord survive MusicXML file import and BRF export");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(divided));
            string dividedBrf = (string)transcribeFile.Invoke(null, new object[] { tripletFile });
            Check(dividedBrf.Contains(".K") && dividedBrf.Contains("\"1"), "MusicXML to BRF preserves a part-measure in-accord and division");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(voices));
            string voicedBrf = (string)transcribeFile.Invoke(null, new object[] { tripletFile });
            Check(voicedBrf.Split(new[]{"<>"}, StringSplitOptions.None).Length == 3, "MusicXML to BRF preserves both full-measure in-accords");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(pedaled));
            string pedalBrf = (string)transcribeFile.Invoke(null, new object[] { tripletFile });
            Check(pedalBrf.Contains("_>'<C") && pedalBrf.Contains("*C"), "MusicXML to BRF preserves sustain pedal");
            string hairpinXml = ComposerMusicXml.Export(Practice("5 1456 156 1246 12456"));
            string[] wedgeTypes = { "crescendo", "stop", "diminuendo", "stop" };
            string hairpinDirections = String.Concat(wedgeTypes.Select((type, index) =>
                "<direction><direction-type><wedge type='" + type + "' number='1'/></direction-type><offset>" +
                (index * ScoreComposer.Quarter) + "</offset><staff>1</staff></direction>"));
            hairpinXml = hairpinXml.Insert(hairpinXml.IndexOf("</attributes>") + "</attributes>".Length, hairpinDirections);
            File.WriteAllText(tripletFile, hairpinXml);
            string hairpinBrf = (string)transcribeFile.Invoke(null, new object[]{tripletFile});
            Check(hairpinBrf.Contains(">C\"?>3\":>D\"$>4\"]"), "MusicXML hairpins bracket the affected notes and restate the next octave: " + hairpinBrf);
            var enteredHairpins = Practice("345 14 5 1456 345 25 5 156 345 145 5 1246 345 256 5 12456");
            Check(enteredHairpins.Spans.Select(span => span.Kind).SequenceEqual(new[]{"crescendo","diminuendo"}) &&
                enteredHairpins.Spans[0].EndBeat == 2 && enteredHairpins.Spans[1].EndBeat == 4, "Entered hairpins retain their full range");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(enteredHairpins));
            string enteredHairpinBrf = (string)transcribeFile.Invoke(null, new object[]{tripletFile});
            Check(enteredHairpinBrf == hairpinBrf, "Entered hairpins survive MusicXML and BRF export without adding printed dynamic levels");
            var articulated = Practice("46 345 3 345 1234 3 236 5 1456 46 236 156 456 236 1246 6 236 12456\n456 345 456 13456 35");
            var marks = articulated.Events.Where(entry => entry.Staff == 1).Select(entry => entry.Articulation).ToArray();
            Check(marks.SequenceEqual(new[]{"staccato","accent","tenuto","staccatissimo"}), "Articulation signs are assigned to the right notes");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(articulated));
            string articulationBrf = (string)transcribeFile.Invoke(null, new object[] { tripletFile });
            Check(articulationBrf.Contains(">P'8\"?.8:_8$,8]"), "MusicXML to BRF preserves four distinct articulations and the correct word separator");
            var pickupScore = new ComposerDocument();
            pickupScore.Settings.PickupTicks = ScoreComposer.Quarter;
            pickupScore.Settings.Measures = 2;
            var pickupProposal = (ComposerProposal)Call("Build", pickupScore, new ComposerContext(),
                "46 345 5 1456 / 5 156 1246 12456 1256\n456 345 456 1456 / 456 13456 35");
            var withPickup = ScoreComposer.Apply(pickupScore, pickupProposal);
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(withPickup));
            string pickupBrf = (string)transcribeFile.Invoke(null, new object[] { tripletFile });
            Check(pickupBrf.Contains("\r\nJ .>") && pickupBrf.Contains("\r\nA .>"), "MusicXML to BRF numbers the pickup as measure zero");
            piano.Bars.Add(new ComposerBar { Number = 1, RepeatStart = true });
            piano.Bars.Add(new ComposerBar { Number = 2, RepeatEnd = true });
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(piano));
            string repeatBrf = (string)transcribeFile.Invoke(null, new object[]{tripletFile});
            Check(repeatBrf.Contains("A .>'<7") && repeatBrf.Split(new[]{"<2"}, StringSplitOptions.None).Length == 3,
                "MusicXML to BRF keeps opening and closing repeat signs in both hands");
            var endingXml = new System.Xml.XmlDocument();
            endingXml.LoadXml(ComposerMusicXml.Export(piano));
            foreach (var endingMeasure in new[]{1,2})
            {
                var measure = endingXml.SelectSingleNode("/score-partwise/part/measure[@number='"+endingMeasure+"']");
                var barline = endingXml.CreateElement("barline");
                barline.SetAttribute("location","left");
                measure.InsertAfter(barline,measure.SelectSingleNode("attributes"));
                var endingMark=endingXml.CreateElement("ending");
                endingMark.SetAttribute("type","start");
                endingMark.SetAttribute("number",endingMeasure.ToString());
                barline.AppendChild(endingMark);
            }
            File.WriteAllText(tripletFile,endingXml.OuterXml);
            string alternateBrf=(string)transcribeFile.Invoke(null,new object[]{tripletFile});
            Check(alternateBrf.Contains("#1'<7")&&alternateBrf.Contains("#2\""),"MusicXML to BRF retains the alternate ending numbers");
            var changedKey = Practice(answers[1]);
            changedKey.Settings.KeyFifths = 2;
            changedKey.Bars.Add(new ComposerBar { Number = 2, KeyFifths = -1 });
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(changedKey));
            string changedKeyBrf = (string)transcribeFile.Invoke(null, new object[]{tripletFile});
            Check(changedKeyBrf.Contains("%%#D4") && changedKeyBrf.Contains("**<\r\nB"),
                "MusicXML to BRF cancels the old key and writes the new key");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(finalLesson));
            string finishedBrf = (string)transcribeFile.Invoke(null, new object[]{tripletFile});
            Check(finishedBrf.Contains("A .>'") && finishedBrf.Contains("D .>") && finishedBrf.Contains(">P") &&
                finishedBrf.Contains(">F") && finishedBrf.Contains(".C") && finishedBrf.Contains("<>") &&
                finishedBrf.Contains("*C") && finishedBrf.EndsWith("<K\r\n"),
                "The final composition can be saved as MusicXML, reopened and transcribed to BRF with its musical details");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(shortSlur));
            Check(((string)transcribeFile.Invoke(null, new object[]{tripletFile})).Contains("?C:C$"),
                "MusicXML to BRF preserves the short slur");
            var joined=Practice("5 1456 6 14 156 14 1246 12456");
            Check(joined.Spans.Count==2&&joined.Spans[0].EndBeat==joined.Spans[1].StartBeat,
                "Converging phrases keep their shared note and separate slurs");
            string joinedXml=ComposerMusicXml.Export(joined);
            joinedXml=joinedXml.Insert(joinedXml.IndexOf("</attributes>")+"</attributes>".Length,
                "<direction><direction-type><words>Molto sostenuto</words></direction-type><staff>1</staff></direction>");
            File.WriteAllText(tripletFile,joinedXml);
            string joinedBrf=(string)transcribeFile.Invoke(null,new object[]{tripletFile});
            Check(joinedBrf.Contains("    >MOLTO SOSTENUTO>\r\nA .>")&&joinedBrf.Contains("?,C:C$"),
                "Two slurs and the longer expression survive MusicXML and BRF");
            var longSlur = Practice("56 12 5 1456 156 1246 12456 / 5 1256 45 23 1246 156 1456");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(longSlur));
            string bracketBrf = (string)transcribeFile.Invoke(null, new object[]{tripletFile});
            Check(bracketBrf.Contains(";B\"?") && bracketBrf.Contains("\\^2"), "Braille bracket slur spans a phrase across measures");
            var fingered = Practice("5 1246 13 346 1 136 1236");
            Check(fingered.Events[0].Pitches[0].Finger == 5 && fingered.Events[0].Pitches[1].Finger == 1, "Chord fingers attach to individual pitches");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(fingered));
            Check(((string)transcribeFile.Invoke(null,new object[]{tripletFile})).Contains("$K+A"), "MusicXML to BRF preserves chord fingering");
            var rolled = Practice("345 13 5 1246 346 345 13 13 1246 346 136");
            var rolling = ComposerPlayback.Plan(rolled, 1, 1).Sounds.OrderBy(sound=>sound.Start).ToList();
            Check(rolling.Count == 4 && rolling[0].Midi == 60 && rolling[1].Midi == 64 &&
                rolling[2].Midi == 64 && rolling[3].Midi == 60 && rolling[0].Start < rolling[1].Start &&
                rolling[2].Start < rolling[3].Start, "Piano playback rolls both chords in their entered directions");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(rolled));
            Check(((string)transcribeFile.Invoke(null,new object[]{tripletFile})).Contains(">K\"$+>KK$+"),
                "Piano rolls survive Braille MusicXML export and transcription");
            var guitar = new ComposerDocument();
            guitar.Parts[0].Kind = guitar.Parts[0].Name = "Guitar";
            var guitarEntry = (ComposerProposal)Call("Build", guitar, new ComposerContext(), "5 12356 12 346 1 126 345 456 12346 13");
            guitar = ScoreComposer.Apply(guitar,guitarEntry);
            Check(guitar.Events.Count==2 && guitar.Events[0].Pitches.Select(p=>p.Name).SequenceEqual(new[]{"G3","E3"}) &&
                guitar.Events[1].Pitches[0].Name=="E2" && guitar.Events[1].Pitches[0].Finger==0,
                "Guitar Braille keeps independent voices, open-string fingering and the written octave above sounding pitch");
            string guitarXml=ComposerMusicXml.Export(guitar);
            File.WriteAllText(tripletFile,guitarXml);
            string guitarBrf=(string)transcribeFile.Invoke(null,new object[]{tripletFile});
            Check(guitarXml.Contains("<octave-change>-1</octave-change>") && guitarBrf.Contains("#A \"(B+A<>_&K") &&
                !guitarBrf.Contains(".>"), "Standard guitar MusicXML returns in single-line Braille at the written pitch");
            var cello = new ComposerDocument();
            cello.Parts[0].Kind = cello.Parts[0].Name = "Cello";
            cello.Parts[0].Clef = "G";
            cello = ScoreComposer.Apply(cello,(ComposerProposal)Call("Build",cello,new ComposerContext(),"126 12 456 13456 35"));
            Check(cello.Events[0].Pitches.Select(p=>p.Name).SequenceEqual(new[]{"C3","G3"}),"Cello chords read upward even in treble clef");
            File.WriteAllText(tripletFile,ComposerMusicXml.Export(cello));
            Check(((string)transcribeFile.Invoke(null,new object[]{tripletFile})).Contains("#A <B_Y9"),"Cello retains down-bow and ascending intervals");
            var harp = new ComposerDocument();
            harp.Parts[0].Kind = harp.Parts[0].Name = "Harp";
            string harpEntry=answers[1].Insert(7,"3 345 36 12 2 23 123 2 12 2 23 3 ");
            harp = ScoreComposer.Apply(harp,(ComposerProposal)Call("Build",harp,new ComposerContext(),harpEntry));
            File.WriteAllText(tripletFile,ComposerMusicXml.Export(harp));
            string harpBrf = (string)transcribeFile.Invoke(null,new object[]{tripletFile});
            Check(harp.Events.Any(entry=>entry.Staff==2)&&harpBrf.Contains(">-B12L1B12'\"?:$]")&&harpBrf.Contains("_>_Y9"),
                "Harp retains its seven-pedal diagram and both hands");
            foreach(var instrument in new[]{"Violin","Viola","Timpani","Voice","Ukulele","Bass"})
            {
                var single = new ComposerDocument();
                single.Parts[0].Kind=single.Parts[0].Name=instrument;
                single.Parts[0].Tuning=ComposerInstruments.DefaultTuning(instrument);
                single.Parts[0].Clef=ComposerInstruments.DefaultClef(instrument);
                single=ScoreComposer.Apply(single,(ComposerProposal)Call("Build",single,new ComposerContext(),"456 13456"));
                File.WriteAllText(tripletFile,ComposerMusicXml.Export(single));
                Check(((string)transcribeFile.Invoke(null,new object[]{tripletFile})).Contains("#A _Y"),instrument+" pitched staff uses single-line Braille");
            }
            var quintuplet = Practice("46 345 456 26 3 5 145 15 124 1245 125 135\n456 345 456 13456 35");
            Check(quintuplet.Events.Take(5).All(entry=>entry.TupletActual==5&&entry.TupletNormal==4)&&quintuplet.Events[5].Beat==3,
                "Five eighths in the time of four end on beat three");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(quintuplet));
            Check(((string)transcribeFile.Invoke(null,new object[]{tripletFile})).Contains("_5'\"DEFGH"), "MusicXML to BRF preserves the numbered quintuplet");
            var nine=Practice("456 35 3 5 145 15 124 1245 125 24 245 145 15");
            Check(nine.Events.Count==9&&nine.Events.All(note=>note.TupletActual==9&&note.TupletNormal==8),
                "Nine eighth notes take the time of eight");
            File.WriteAllText(tripletFile,ComposerMusicXml.Export(nine));
            Check(((string)transcribeFile.Invoke(null,new object[]{tripletFile})).Contains("_9'\"DEFGHIJDE"),
                "The nine-note tuplet round-trips through MusicXML and BRF");
            var dense = Practice("46 345 6 126 2 5 " + String.Join(" ", Enumerable.Repeat("12346 13 346 1", 16)) + "\n456 345 456 13456 35");
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(dense));
            string[] wrapped = ((string)transcribeFile.Invoke(null,new object[]{tripletFile})).Split(new[]{"\r\n"}, StringSplitOptions.RemoveEmptyEntries);
            Check(wrapped.Length > 3 && wrapped.All(line => line.Length <= 40) && wrapped[2].StartsWith("     \"") &&
                String.Join("", wrapped).Count(cell => cell == '&') == 16, "A dense hand wraps at whole chord groups and restates the octave");
            var denseHands = Practice("46 345 6 126 2 5 " + String.Join(" ", Enumerable.Repeat("12346 13 346 1", 16)) +
                "\n456 345 6 126 2 456 " + String.Join(" ", Enumerable.Repeat("12346 13 346 1", 16)));
            File.WriteAllText(tripletFile, ComposerMusicXml.Export(denseHands));
            string[] parallels = ((string)transcribeFile.Invoke(null,new object[]{tripletFile})).Split(new[]{"\r\n"}, StringSplitOptions.RemoveEmptyEntries);
            Check(parallels.All(line => line.Length <= 40) && parallels[1].EndsWith("\"") && parallels[2].EndsWith("\"") &&
                parallels[3].StartsWith("A'.>\"") && parallels[4].StartsWith("  _>_") &&
                parallels[1].Count(cell=>cell=='&')==parallels[2].Count(cell=>cell=='&') &&
                String.Join("",parallels).Count(cell=>cell=='&')==32, "Two dense hands divide at the same position and retain every chord");
        }
        finally { File.Delete(tripletFile); }
        try { Practice("23 5 145 15"); throw new Exception("Incomplete triplet accepted"); }
        catch (InvalidDataException expected) { Check(expected.Message.Contains("Complete the triplet"), expected.Message); }
        foreach (var invalid in new[] { answers[1] + " / 456 13456", polyphony.Replace("234 2345", "234"), polyphony.Replace("/ 5 1256", "/ 1256") })
        {
            try { Practice(invalid); throw new Exception("Unexpected invalid piano parallel accepted"); }
            catch (InvalidDataException) { }
        }
        Check(ScoreComposerForm.Render(score, 1, 1, CancellationToken.None).Length > 44, "Applied chord renders PCM");
        Check(!(bool)Call("CheckLesson", 0, "45 126 2 5 1456 1246"), "Different pitch rejected in exercise");
        try { Practice("5 1456 / 156"); throw new Exception("Unexpected early barline"); }
        catch (InvalidDataException) { }
        var target = new ComposerDocument();
        var proposal = (ComposerProposal)Call("Build", target, new ComposerContext { Measure = 5, Beat = 1 }, "45 126 2 5 1456");
        Check(target.Events.Count == 0 && ScoreComposer.Apply(target, proposal).Events[0].Measure == 5, "Proposal is isolated and extends score");
        string path = Path.Combine(Path.GetTempPath(), "Braille-draft-" + Guid.NewGuid() + ".speaktabscore");
        try
        {
            ComposerWorkspaceStore.Save(path, target, new ComposerWorkspace { BrailleDraft = "\"?:", BrailleAscii = true });
            ComposerWorkspace restored;
            ComposerWorkspaceStore.Read(path, out restored);
            Check(restored.BrailleDraft == "\"?:" && restored.BrailleAscii, "Draft mode survives project reopen");
        }
        finally { File.Delete(path); }
        using (var form = new ScoreComposerForm())
        {
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            Exception uiError=null;
            var timer = new System.Windows.Forms.Timer { Interval = 300 };
            timer.Tick += delegate {
                timer.Stop();
                var editor = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.AccessibleName == "Braille music entry");
                try {
                    Check(editor!=null,"Braille dialog did not open");
                    var input = Find(editor, "Braille music cells or numbered dots");
                    Check(input!=null,"Braille input was missing");
                    var sixKey = (CheckBox)Find(editor, "Use six-key Braille input");
                    Check(sixKey != null, "Six-key toggle was missing");
                    sixKey.Checked = true;
                    var onKeyDown = typeof(Control).GetMethod("OnKeyDown", flags);
                    var onKeyUp = typeof(Control).GetMethod("OnKeyUp", flags);
                    foreach (var key in new[] { Keys.F, Keys.J, Keys.K, Keys.L })
                        onKeyDown.Invoke(input, new object[] { new KeyEventArgs(key) });
                    foreach (var key in new[] { Keys.J, Keys.F, Keys.K })
                        onKeyUp.Invoke(input, new object[] { new KeyEventArgs(key) });
                    Check(input.Text == "", "The editor commits only after every dot is released");
                    onKeyUp.Invoke(input, new object[] { new KeyEventArgs(Keys.L) });
                    Check(input.Text == "\u2839", "The editor combines four simultaneous keys into a single Braille cell");
                    sixKey.Checked = false;
                    input.Text = "45 126 2 5 1456 156";
                    var show = (Button)Find(editor, "Show entered Braille cells");
                    var displayCheck = new System.Windows.Forms.Timer { Interval = 200 };
                    displayCheck.Tick += delegate {
                        displayCheck.Stop();
                        var view = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.Text == "Entered Braille music");
                        try {
                            Check(view != null, "Entered Braille preview did not open");
                            var shown = (TextBox)Find(view, "Entered Braille music");
                            var grade = (CheckBox)Find(view, "Use computer Braille display");
                            Check(shown != null && grade != null && shown.Text.Contains("\u2839"), "Preview shows the original Unicode cells");
                            grade.Checked = true;
                            Check(shown.AccessibleName == "Braille music display line" && shown.Text == "^<1\"?:\r\n",
                                "Display mode exposes the unchanged BRF characters to JAWS");
                            grade.Checked = false;
                            Check(shown.Text.Contains("\u2839"), "Display mode can return to Unicode");
                        } catch (Exception error) { uiError = error; }
                        finally { if (view != null) view.Close(); }
                    };
                    Check(show != null, "Show entered Braille cells button was missing");
                    displayCheck.Start();
                    show.PerformClick();
                    displayCheck.Dispose();
                    if (uiError != null) throw uiError;
                    var preview = (Button)Find(editor, "Preview Braille passage");
                    Check(preview!=null,"Preview button was missing");
                    preview.PerformClick();
                    Check(editor.DialogResult==DialogResult.OK,"Preview did not return OK");
                } catch(Exception e) {
                    uiError=e;
                    if(editor!=null)editor.Close();
                }
            };
            timer.Start();
            typeof(ScoreComposerForm).GetMethod("OpenBrailleMusic", flags).Invoke(form, null);
            if(uiError!=null)throw uiError;
            typeof(ScoreComposerForm).GetMethod("ApplyProposal", flags).Invoke(form, null);
            var applied = (ComposerDocument)typeof(ScoreComposerForm).GetField("score", flags).GetValue(form);
            Check(applied.Events.Count == 2, "Composer Braille editor previews and applies");
        }
        string liveScore=Path.Combine(Path.GetTempPath(),"SpeakTab-live-braille-"+Guid.NewGuid().ToString("N")+".musicxml");
        try
        {
            File.WriteAllText(liveScore,ComposerMusicXml.Export(Practice(answers[1])));
            using(var reader=new ReaderForm())
            {
                var flags=BindingFlags.Instance|BindingFlags.NonPublic;
                Check((bool)typeof(ReaderForm).GetMethod("OpenComposerPreview",flags|BindingFlags.Public).Invoke(reader,new object[]{liveScore}),
                    "Reader opens the original MusicXML");
                reader.Show();
                var menu=(ToolStripMenuItem)typeof(ReaderForm).GetField("braillePanelMenu",flags).GetValue(reader);
                Check(menu.Text.Contains("&5"),"Navigate keeps the numeric shortcut for the Braille music panel");
                Check(menu.ShortcutKeys==(Keys.Alt|Keys.Shift|Keys.B),"The Braille panel has the advertised one-step shortcut");
                var processKey=typeof(ReaderForm).GetMethod("ProcessCmdKey",flags);
                Check((bool)processKey.Invoke(reader,new object[]{new Message(),Keys.Alt|Keys.Shift|Keys.B}),
                    "Alt Shift B opens the Braille panel directly");
                var panel=ReaderPanel(reader);
                WaitForPanel(panel,text=>text.Contains("A .>"),"The first measure exposes the full hand lines");
                var computer=(CheckBox)Find(reader,"Use computer Braille display");
                Check(computer.Checked,"Computer Braille is selected on opening the private test panel");
                computer.Checked=false;
                Check(PanelText(panel).Any(cell=>cell>=0x2800&&cell<=0x283f),"The Unicode view is still available");
                computer.Checked=true;
                Check(PanelText(panel).Contains("A .>\"?:$]")&&PanelText(panel).Contains("_>_Y9"),"The panel reads the first measure from the open score");
                MovePanelCaret(panel,PanelText(panel).IndexOf(':'));
                typeof(ReaderForm).GetMethod("FollowBrailleCaret",flags).Invoke(reader,null);
                int selected=(int)typeof(ReaderForm).GetMethod("SelectedGlobalIndex",flags).Invoke(reader,null);
                var chart=(BeatChart)typeof(ReaderForm).GetField("beatChart",flags).GetValue(reader);
                Check(Math.Abs(chart.Beats[selected].PlaybackQuarter-1)<.001,"Moving to the second note's cell selects beat two in the open score");
                typeof(ReaderForm).GetMethod("GoToGlobalPosition",flags).Invoke(reader,new object[]{0,true});
                Check(PanelSelection(panel)==PanelText(panel).IndexOf('"'),"Returning to the first note moves the Braille caret");
                FocusPanel(panel);
                Check((bool)processKey.Invoke(reader,new object[]{new Message(),Keys.Control|Keys.Down}),
                    "Control Down moves to the next beat in the panel");
                Check(panel.ContainsFocus&&PanelSelection(panel)==PanelText(panel).IndexOf(':'),"Braille follows the next beat without leaving the panel");
                Check((bool)processKey.Invoke(reader,new object[]{new Message(),Keys.Control|Keys.Up}),
                    "Control Up moves to the previous beat in the panel");
                Check(panel.ContainsFocus&&PanelSelection(panel)==PanelText(panel).IndexOf('"'),"Braille follows the previous beat without leaving the panel");
                Check(ActivePanelLine(panel).Text.Contains(".>"),"The initial active line holds the whole right hand");
                Check((bool)processKey.Invoke(reader,new object[]{new Message(),Keys.Up}),"Up moves to the time signature");
                Check(ActivePanelLine(panel).Text.Contains("#D4")&&!ActivePanelLine(panel).Text.Contains(".>"),"The signature has its own native edit");
                processKey.Invoke(reader,new object[]{new Message(),Keys.Down});
                Check(ActivePanelLine(panel).Text.Contains("A .>")&&ActivePanelLine(panel).Text.EndsWith("?:$]"),"Down focuses the entire right hand");
                processKey.Invoke(reader,new object[]{new Message(),Keys.Down});
                Check(ActivePanelLine(panel).Text.Contains("_>_Y9"),"Down focuses the entire left hand");
                processKey.Invoke(reader,new object[]{new Message(),Keys.Up});
                Check(ActivePanelLine(panel).Text.Contains("A .>"),"Up returns to the entire right hand");
                Check((bool)typeof(ReaderForm).GetMethod("ProcessCmdKey",flags).Invoke(reader,
                    new object[]{new Message(),Keys.Control|Keys.PageDown}),"The Braille panel handles Control Page Down");
                Check(PanelText(panel).Contains("B .>\"\\$:?")&&PanelText(panel).Contains("_>_Y+"),
                    "Moving in the open score changes the panel to the next measure");
                Check(panel.ContainsFocus,"Measure navigation keeps focus in the Braille panel");
                int selectedBeforeSwitch=(int)typeof(ReaderForm).GetMethod("SelectedGlobalIndex",flags).Invoke(reader,null);
                Check((bool)processKey.Invoke(reader,new object[]{new Message(),Keys.Alt|Keys.Shift|Keys.B}) &&
                    !panel.ContainsFocus && panel.Visible,"The same shortcut returns to the score while the panel stays open");
                processKey.Invoke(reader,new object[]{new Message(),Keys.Alt|Keys.Shift|Keys.B});
                Check(panel.ContainsFocus && ActivePanelLine(panel).Text.Contains("B .>") &&
                    (int)typeof(ReaderForm).GetMethod("SelectedGlobalIndex",flags).Invoke(reader,null)==selectedBeforeSwitch,
                    "Switching both ways preserves the same score position");
                typeof(ReaderForm).GetMethod("ReturnToReading",flags).Invoke(reader,null);
                menu.PerformClick();
                Check(panel.ContainsFocus,"The existing Navigate menu still brings focus back to the panel");
                Check((bool)typeof(ReaderForm).GetMethod("ProcessCmdKey",flags).Invoke(reader,
                    new object[]{new Message(),Keys.Escape}),"Escape closes the Braille panel");
                Check(!panel.Visible,"The Braille panel closes without closing the score");
                var settings = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(item=>item.Text=="&Settings");
                var playback = settings.DropDownItems.OfType<ToolStripMenuItem>().Single(item=>item.Text.Contains("Playback and practice"));
                Check(playback.DropDownItems.OfType<ToolStripMenuItem>().Any(item=>item.Text.Replace("&","").StartsWith("Follow playback")),
                    "Follow playback remains available under Settings");
                var storedCommands = (System.Collections.Generic.HashSet<ToolStripMenuItem>)typeof(ReaderForm)
                    .GetField("settingsCommands",flags).GetValue(reader);
                var follow = storedCommands.Single(item=>item.Text=="&Follow playback");
                var selectedIndex = typeof(ReaderForm).GetMethod("SelectedGlobalIndex",flags);
                var select = typeof(ReaderForm).GetMethod("GoToGlobalPosition",flags);
                var tick = typeof(ReaderForm).GetMethod("OnPlayTick",flags);
                var next = typeof(ReaderForm).GetField("nextPlayIndex",flags);
                var livePlan = typeof(ReaderForm).GetField("playbackPlan",flags);
                typeof(ReaderForm).GetField("practiceStorageOverride",flags).SetValue(reader,
                    Path.Combine(Path.GetTempPath(),"SpeakTab-follow-probe-"+Guid.NewGuid().ToString("N")));
                int secondMeasure = chart.PlaybackMeasures[1].FirstStep;
                follow.Checked=true;
                follow.PerformClick();
                select.Invoke(reader,new object[]{0,false});
                var motion=new GuitarPlaybackPlan{Duration=60};
                motion.Positions.Add(new PlaybackCursor{Index=secondMeasure,Seconds=0});
                livePlan.SetValue(reader,motion);
                next.SetValue(reader,0);
                tick.Invoke(reader,new object[]{reader,EventArgs.Empty});
                Check((int)selectedIndex.Invoke(reader,null)==0,"Follow playback off keeps the score selection while playback time advances");
                follow.PerformClick();
                next.SetValue(reader,0);
                tick.Invoke(reader,new object[]{reader,EventArgs.Empty});
                Check((int)selectedIndex.Invoke(reader,null)==secondMeasure,"Follow playback on advances the regular score to the audible position");
                select.Invoke(reader,new object[]{0,false});
                menu.PerformClick();
                WaitForPanel(panel,text=>text.Contains("A .>"),"The first measure remains readable after enabling playback following");
                MovePanelCaret(panel,PanelText(panel).IndexOf("_>"));
                var initialBraille = PanelText(panel);
                int initialCell = PanelSelection(panel);
                motion.Positions[0].Index=1;
                next.SetValue(reader,0);
                tick.Invoke(reader,new object[]{reader,EventArgs.Empty});
                Check((int)selectedIndex.Invoke(reader,null)==1&&PanelText(panel)==initialBraille&&PanelSelection(panel)==initialCell,
                    "A playing beat advances the score without resetting the Braille line or caret");
                motion.Positions[0].Index=secondMeasure;
                next.SetValue(reader,0);
                tick.Invoke(reader,new object[]{reader,EventArgs.Empty});
                Check(PanelText(panel).Contains("B .>")&&panel.ContainsFocus,
                    "A playing measure switches the Braille measure while the panel stays focused");
                livePlan.SetValue(reader,null);
                reader.Dispose();
            }
            var fault = new System.Xml.XmlDocument();
            fault.Load(liveScore);
            var part = fault.SelectSingleNode("/score-partwise/part");
            foreach(var extra in part.SelectNodes("measure[position()>2]").Cast<System.Xml.XmlNode>().ToArray())
                part.RemoveChild(extra);
            var lastBar = part.SelectSingleNode("measure[2]");
            var thirdBar = lastBar.CloneNode(true);
            thirdBar.Attributes["number"].Value = "3";
            thirdBar.RemoveChild(thirdBar.SelectSingleNode("attributes"));
            part.AppendChild(thirdBar);
            var note = lastBar.SelectSingleNode("note[type]");
            for (int dot=0;dot<4;dot++)note.InsertAfter(fault.CreateElement("dot"),note["type"]);
            fault.Save(liveScore);
            using(var reader=new ReaderForm())
            {
                var flags=BindingFlags.Instance|BindingFlags.NonPublic;
                var menu=(ToolStripMenuItem)typeof(ReaderForm).GetField("braillePanelMenu",flags).GetValue(reader);
                Check((bool)typeof(ReaderForm).GetMethod("OpenComposerPreview",flags|BindingFlags.Public).Invoke(reader,new object[]{liveScore}),
                    "Reader opens a score that has a measure with unsupported notation");
                reader.Show();
                menu.PerformClick();
                var panel=ReaderPanel(reader);
                WaitForPanel(panel,text=>text.Contains("A .>"),"Before the unsupported measure");
                ((CheckBox)Find(reader,"Use computer Braille display")).Checked=true;
                Check(PanelText(panel).Contains("A .>")&&!PanelText(panel).Contains("<K"),"The first measure renders with no false final barline");
                FocusPanel(panel);
                var sendKey=typeof(ReaderForm).GetMethod("ProcessCmdKey",flags);
                sendKey.Invoke(reader,new object[]{new Message(),Keys.Control|Keys.PageDown});
                WaitForPanel(panel,text=>text.Contains("Measure 2")&&text.Contains("more than three rhythm dots"),"Only the unsupported measure reports its error");
                sendKey.Invoke(reader,new object[]{new Message(),Keys.Control|Keys.PageDown});
                WaitForPanel(panel,text=>text.Contains("C .>")&&text.Contains("<K"),"The next measure uses the inherited meter and divisions");
                sendKey.Invoke(reader,new object[]{new Message(),Keys.Control|Keys.PageUp});
                WaitForPanel(panel,text=>text.Contains("Measure 2")&&text.Contains("more than three rhythm dots"),"The error is cached for the right measure");
                sendKey.Invoke(reader,new object[]{new Message(),Keys.Control|Keys.PageUp});
                WaitForPanel(panel,text=>text.Contains("A .>"),"Moving back to the first measure restores its Braille");
            }
        }
        finally { File.Delete(liveScore); }
        Console.WriteLine("Windows Braille lessons, three input modes, ties, chords, PCM, MusicXML, saved draft and native review/apply passed.");
        return 0;
    }

    static void CheckHelpExercises(string[] answers)
    {
        using (var reader = ReaderProbeSetup.Create())
        using (var timer = new System.Windows.Forms.Timer { Interval = 300 })
        {
            reader.Show();
            var help = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(item => item.Text == "&Help");
            var command = help.DropDownItems.OfType<ToolStripMenuItem>()
                .Single(item => item.Text.StartsWith("Braille music course"));
            Check(command.Text.Contains("&8"), "One Braille course is accessible through Help, then 8");
            Exception failure = null;
            timer.Tick += delegate {
                timer.Stop();
                var dialog = Application.OpenForms.Cast<Form>()
                    .FirstOrDefault(form => form.AccessibleName == "Braille music course");
                try
                {
                    Check(dialog != null, "Help opens the exercises directly from the Reader");
                    var choices = (ComboBox)Find(dialog, "Braille music lesson");
                    Check(choices != null && choices.Focused && choices.Items.Count == answers.Length,
                        "Focus starts on the list of all 23 checked exercises");
                    Check(Find(dialog, "Read 22 Braille music lessons") is Button,
                        "The same course offers all 22 read-only reading lessons");
                    Check(Find(dialog, "Preview Braille passage") == null,
                        "Practice opened from Help has no command for changing a score");
                    var input = Find(dialog, "Braille music cells or numbered dots");
                    var check = (Button)Find(dialog, "Check exercise");
                    Check(input != null && check != null, "Checked answer controls are reachable in the course");
                    var readPractice = (Button)Find(dialog, "Read selected practice lesson");
                    var startPractice = (Button)Find(dialog, "Start checked practice");
                    Check(readPractice != null && startPractice != null,
                        "Reading a selected practice lesson is separate from checked entry");
                    var showAnswer = (Button)Find(dialog, "Show example answer");
                    var feedback = Find(dialog, "Braille music feedback");
                    var course = Entry.Assembly.GetType("AccessibleGuitarTabReader.BrailleCourse", true);
                    var courseLessons = (Array)course.GetField("Lessons", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
                    Check(courseLessons.Length == answers.Length, "Course lesson and checked answer counts agree");
                    foreach (int index in new[] { 0, answers.Length - 1 })
                    {
                        int exercise = (int)courseLessons.GetValue(index).GetType()
                            .GetField("Exercise", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(courseLessons.GetValue(index));
                        choices.SelectedIndex = index;
                        showAnswer.PerformClick();
                        Check(feedback.Text.Contains(answers[exercise]), "Show example answer uses the selected Help exercise");
                    }
                    startPractice.PerformClick();
                    Check(input.Focused, "Start checked practice focuses the music-entry field");
                    bool openedReading = false;
                    using (var readingTimer = new System.Windows.Forms.Timer { Interval = 100 })
                    {
                        readingTimer.Tick += delegate {
                            readingTimer.Stop();
                            var reading = Application.OpenForms.Cast<Form>()
                                .FirstOrDefault(form => Find(form, "Selected Braille music practice lesson") != null);
                            if (reading != null)
                            {
                                var body = Find(reading, "Selected Braille music practice lesson");
                                openedReading = body.Text.Contains("Worked example") &&
                                    body.Text.Contains("Example answer in numbered dots");
                                reading.Close();
                            }
                        };
                        readingTimer.Start();
                        readPractice.PerformClick();
                    }
                    Check(openedReading, "Read selected practice lesson opens its worked reading and answer without checking");
                }
                catch (Exception error) { failure = error; }
                finally { if (dialog != null) dialog.Close(); }
            };
            timer.Start();
            command.PerformClick();
            Check(!timer.Enabled, "The Help command opened a modal practice window");
            if (failure != null) throw failure;
        }
    }

    static void CheckReadingCourse()
    {
        var assembly = Entry.Assembly;
        var musicForm = assembly.GetType("AccessibleGuitarTabReader.BrailleMusicForm", true);
        string source = (string)musicForm.GetMethod("ReadReadingLessons", BindingFlags.Static | BindingFlags.NonPublic)
            .Invoke(null, new object[] { AppDomain.CurrentDomain.BaseDirectory });
        var viewer = assembly.GetType("AccessibleGuitarTabReader.BrailleReadingCourseForm", true);
        using (var form = (Form)Activator.CreateInstance(viewer, BindingFlags.Instance | BindingFlags.NonPublic,
            null, new object[] { source }, null))
        {
            var list = (ListBox)Find(form, "Braille music lessons");
            var lesson = (TextBox)Find(form, "Current Braille music lesson");
            var position = (TextBox)Find(form, "Braille reading course position");
            Check(list != null && lesson != null && position != null && list.Items.Count == 22,
                "Reading course has a 22-lesson list, readable lesson text and position");
            form.Show();
            Application.DoEvents();
            Check(list.SelectedIndex == 0 && position.Text.StartsWith("Lesson 1 of 22.") &&
                lesson.Text.StartsWith("Lesson 1 of 22.") && lesson.Focused,
                "Reading course opens at a focused first lesson, not a whole-document introduction");
            ((Button)Find(form, "Next lesson")).PerformClick();
            Check(list.SelectedIndex == 1 && position.Text.StartsWith("Lesson 2 of 22.") && lesson.Focused,
                "Next lesson moves to lesson two and focuses its text");
            var command = viewer.GetMethod("ProcessCmdKey", BindingFlags.Instance | BindingFlags.NonPublic);
            var keys = new object[] { new Message(), Keys.Control | Keys.PageUp };
            Check((bool)command.Invoke(form, keys) && list.SelectedIndex == 0,
                "Ctrl+Page Up returns to lesson one");
            keys = new object[] { new Message(), Keys.Control | Keys.L };
            Check((bool)command.Invoke(form, keys) && list.Focused,
                "Ctrl+L focuses the lesson list");
            Check(Find(form, "Checked practice exercises") is Button,
                "Reading course gives a named route to checked exercises");
            var course = assembly.GetType("AccessibleGuitarTabReader.BrailleCourse", true);
            var lessons = (Array)course.GetField("Lessons", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            var first = lessons.GetValue(0);
            string explanation = (string)first.GetType().GetField("Explanation", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(first);
            Check(explanation.Contains("octave 4 is dot 5") && explanation.Contains("C quarter is dots 1456") &&
                explanation.Contains("quarter rest is dots 1236") && !explanation.Contains("six-dot cell"),
                "First checked exercise teaches music signs before entry and assumes Braille literacy");
            form.Close();
        }
    }

    static void CheckReaderScore(string file)
    {
        const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using(var reader=new ReaderForm())
        {
            var form=typeof(ReaderForm);
            Check((bool)form.GetMethod("OpenComposerPreview", Flags).Invoke(reader,new object[]{file}),"Reader opens the score");
            reader.Show();
            var menu=(ToolStripMenuItem)form.GetField("braillePanelMenu",Flags).GetValue(reader);
            menu.PerformClick();
            var panel=ReaderPanel(reader);
            WaitForPanel(panel,text=>text.Contains(".>"),"Opening measure exposes the music");
            Check(PanelSelection(panel)>PanelLines(panel)[0].Length,"On entry the caret starts on music below its heading");
            ((CheckBox)Find(reader,"Use computer Braille display")).Checked=true;
            var chart=(BeatChart)form.GetField("beatChart",Flags).GetValue(reader);
            var go=form.GetMethod("GoToGlobalPosition",Flags);
            Check(chart.PlaybackMeasures.Count==25,"All 25 printed measures open");
            int widest=0;
            for(int i=0;i<chart.PlaybackMeasures.Count;i++)
            {
                go.Invoke(reader,new object[]{chart.PlaybackMeasures[i].FirstStep,true});
                var lines=PanelLines(panel);
                Check(lines.All(line=>!line.Contains(",<1")&&!line.Contains("^<1")),
                    "Measure "+(i+1)+" omits both value signs in the live Reader");
                int right=Array.FindIndex(lines,line=>line.Contains(".>"));
                int left=Array.FindIndex(lines,line=>line.Contains("_>"));
                Check(right>=0 && left==right+1 && left==lines.Length-1,
                    "Measure "+(i+1)+" shows one complete line for each hand");
                widest=Math.Max(widest,Math.Max(lines[right].Length,lines[left].Length));
                if(i==0)
                {
                    Check(lines[0].Trim()=="<<#D4","The two flats appear in the initial signature");
                    Check(!lines[right].Contains("<")&&!lines[left].Contains("<"),"The first measure has no redundant flat or value signs");
                }
                if(i==13)Check(lines[left].Contains(new String((char)39,3)),"Measure 14 preserves all three rhythm dots on the left-hand line");
            }
            Console.WriteLine("All 25 measures expose both hands in the Reader. Longest line: "+widest+
                " cells. Measure 14 retains the three rhythm dots on the left-hand line.");
        }
    }

    private static readonly BindingFlags PanelFlags=BindingFlags.Instance|BindingFlags.NonPublic;
    static Control ReaderPanel(ReaderForm reader)
    {
        return (Control)typeof(ReaderForm).GetField("braillePanelCells",PanelFlags).GetValue(reader);
    }
    static TextBox ActivePanelLine(Control panel) { return panel.Controls.OfType<TextBox>().Single(line=>line.Focused); }
    static string[] PanelLines(Control panel) { return panel.Controls.OfType<TextBox>().Where(line=>line.Visible).Select(line=>line.Text).ToArray(); }
    static string PanelText(Control panel) { return String.Join("\r\n",PanelLines(panel)); }
    static int PanelSelection(Control panel) { return (int)panel.GetType().GetProperty("SelectionStart",PanelFlags).GetValue(panel,null); }
    static void FocusPanel(Control panel) { panel.GetType().GetMethod("FocusLine",PanelFlags).Invoke(panel,null); }
    static void MovePanelCaret(Control panel,int position) { panel.GetType().GetMethod("MoveToCell",PanelFlags).Invoke(panel,new object[]{position,true}); }

    static void WaitForPanel(Control panel,Func<string,bool> ready,string label)
    {
        var deadline=DateTime.UtcNow.AddSeconds(5);
        while(!ready(PanelText(panel))&&DateTime.UtcNow<deadline)
        {
            Application.DoEvents();
            Thread.Sleep(20);
        }
        Check(ready(PanelText(panel)),label+": "+PanelText(panel));
    }

    static Control Find(Control root, string name)
    {
        if (root.AccessibleName == name || (root.AccessibleName ?? "").StartsWith(name + ", Alt ")) return root;
        return root.Controls.Cast<Control>().Select(control => Find(control, name)).FirstOrDefault(control => control != null);
    }
}
