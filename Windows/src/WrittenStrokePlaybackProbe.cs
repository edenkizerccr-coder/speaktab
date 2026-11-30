using System;using System.IO;using System.Linq;using System.Threading;using AccessibleGuitarTabReader;
class WrittenStrokePlaybackProbe {
 static int[] tuning={64,59,55,50,45,40};
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static BeatChart Fixture(){var c=new BeatChart{SourceInstrumentName="Acoustic Guitar",PlaybackEndQuarter=3};c.PlaybackTempos.Add(new PlaybackTempo{Quarter=0,Bpm=120});for(int i=0;i<3;i++){var b=new BeatStep{Bar=1,Beat=i+1,PlaybackQuarter=i,WrittenStroke=i==0?"Downstroke":i==1?"Upstroke":""};for(int s=0;s<6;s++)b.PlaybackNotes.Add(new PlaybackNote{Midi=tuning[s],StringIndex=s,Duration=1});c.Beats.Add(b);}return c;}
 static GuitarPlaybackPlan Plan(BeatChart c,double speed=1,int start=0,int end=-1){return GuitarPlayback.Plan(c,null,tuning,start,speed,120,false,end);}
 static int Main(){try {
  var c=Fixture();var p=Plan(c);Check(p.Sounds.Count==18,"No chord pitches added or dropped");
  var down=p.Sounds.Take(6).OrderBy(s=>s.Start).ToArray();var up=p.Sounds.Skip(6).Take(6).OrderBy(s=>s.Start).ToArray();
  Check(down.Select(s=>s.StringIndex).SequenceEqual(new[]{5,4,3,2,1,0}),"Downstroke sounds low strings toward high strings");
  Check(up.Select(s=>s.StringIndex).SequenceEqual(new[]{0,1,2,3,4,5}),"Upstroke sounds high strings toward low strings");
  Check(p.Sounds.Skip(12).All(s=>s.Start==1),"Unmarked chord stays simultaneous");
  Check(p.Positions.Select(x=>x.Seconds).SequenceEqual(new[]{0.0,.5,1.0}),"Score cursor keeps written beat times");
  Check(p.Sounds.Take(6).All(s=>Math.Abs(s.Start+s.Duration-.5)<1e-9)&&p.Sounds.Skip(6).Take(6).All(s=>Math.Abs(s.Start+s.Duration-1)<1e-9),"Directional attack offsets preserve written note endpoints");
  Check(Plan(c,2).Sounds.Take(6).Max(s=>s.Start)<down.Max(s=>s.Start),"Stroke width follows practice speed");
  var loop=Plan(c,1,1,2);Check(loop.Sounds.Count==6&&loop.Sounds.OrderBy(s=>s.Start).First().StringIndex==0&&loop.Sounds.All(s=>s.Start+s.Duration<=.5+1e-9),"Loop beginning at upstroke retains direction and loop boundary");
  c.PlaybackMeasures.Add(new PlaybackMeasure{FirstStep=0,AfterStep=3,StartQuarter=0,EndQuarter=3,RepeatStart=true,RepeatEnd=true,RepeatCount=2});
  var repeat=Plan(c);Check(repeat.Sounds.Count==36&&repeat.Sounds.Skip(18).Take(6).OrderBy(s=>s.Start).Select(s=>s.StringIndex).SequenceEqual(new[]{5,4,3,2,1,0})&&repeat.Sounds.Skip(24).Take(6).OrderBy(s=>s.Start).Select(s=>s.StringIndex).SequenceEqual(new[]{0,1,2,3,4,5}),"Written repeats retain both stroke directions on each pass");
  var tied=Fixture();foreach(var n in tied.Beats[1].PlaybackNotes)n.Tie=true;Check(Plan(tied).Sounds.Count==12,"Tied continuation is not picked again");
  var single=Fixture();single.Beats[0].PlaybackNotes.RemoveRange(1,5);Check(Plan(single).Sounds[0].Start==0,"One note does not acquire a fake multi-string roll");
  var conflicting=Fixture();conflicting.Beats[0].WrittenStroke="Downstroke; Upward brush";Check(Plan(conflicting).Sounds.Take(6).All(s=>s.Start==0),"Contradictory written directions are not silently guessed");
  string folder=Environment.GetEnvironmentVariable("SPEAKTAB_STRUMMING_FIXTURE_ROOT");
  if(String.IsNullOrWhiteSpace(folder))Console.WriteLine("SKIP: Set SPEAKTAB_STRUMMING_FIXTURE_ROOT to a local folder of genuine Guitar Pro strumming lessons.");
  else {
   Check(Directory.Exists(folder),"Real strumming fixture folder exists");
   string[] files=Directory.GetFiles(folder,"*.gp");Check(files.Length>0,"Real strumming fixture folder contains Guitar Pro scores");
   foreach(string file in files){BeatChart chart;string reason;Check(GuitarProLoader.TryParseChart(file,0,out chart,out reason),"Real lesson imports for audio: "+Path.GetFileName(file));var plan=Plan(chart);Check(plan.Sounds.All(s=>s.Start>=0&&s.Duration>0&&!Double.IsNaN(s.Start)),"Real score has valid directional audio times");}
  }
  var audio=Fixture();audio.Beats.RemoveAt(2);audio.PlaybackEndQuarter=2;
  string output=Environment.GetEnvironmentVariable("COMPOSER_TEST_OUTPUT");if(String.IsNullOrWhiteSpace(output))output=Path.GetTempPath();Directory.CreateDirectory(output);
  File.WriteAllBytes(Path.Combine(output,"Down-then-up-demo.wav"),GuitarPlayback.Render(Plan(audio),CancellationToken.None));
  Console.WriteLine("Written-stroke playback checks passed; local WAV generated without microphone or network.");return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}}
}
