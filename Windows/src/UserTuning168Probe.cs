using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Xml;
using AccessibleGuitarTabReader;

internal static class UserTuning168Probe
{
    private static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    private static object Field(object instance,string name)
    { return instance.GetType().GetField(name,Private).GetValue(instance); }
    private static object Call(object instance,string name,params object[] args)
    { return instance.GetType().GetMethod(name,Private).Invoke(instance,args); }
    private static IEnumerable<Control> All(Control root)
    { foreach(Control child in root.Controls){yield return child;foreach(Control nested in All(child))yield return nested;} }
    private static void Check(bool condition,string name)
    { if(!condition)throw new Exception(name);Console.WriteLine("PASS: "+name); }
    private static void TuningDialog(ReaderForm reader,Action<Form> inspect)
    {
        Exception failure=null;bool seen=false;
        using(var timer=new System.Windows.Forms.Timer{Interval=60})
        {
            timer.Tick+=delegate
            {
                var dialog=Application.OpenForms.Cast<Form>().LastOrDefault(f=>f.Modal&&f.Text=="SpeakTab - Tuning");
                if(dialog==null)return;
                timer.Stop();seen=true;
                try{inspect(dialog);}catch(Exception error){failure=error;dialog.DialogResult=DialogResult.Cancel;}
            };
            timer.Start();Call(reader,"FocusCurrentTuning");timer.Stop();
        }
        if(failure!=null)throw failure;
        Check(seen,"Ctrl+4 opened the Tuning dialog");
    }
    private static int[] Playback(ReaderForm reader)
    { return (int[])Field(reader,"openMidiNotes"); }
    [STAThread]private static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            string folder=Path.GetFullPath("work/user-tuning-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            string tab=Path.Combine(folder,"numeric.txt");
            File.WriteAllText(tab,"Unknown source tuning\n1|--0--|\n2|--0--|\n3|--0--|\n4|--0--|\n5|--0--|\n6|--0--|");
            using(var reader=ReaderProbeSetup.Create())
            {
                reader.OpenPath(tab);reader.Show();Application.DoEvents();
                Check(((string)Call(reader,"TextTabTuningDescription")).Contains("Source tuning cannot be determined"),
                    "Numeric text tab does not invent source tuning");
                int[] before=(int[])Playback(reader).Clone();
                TuningDialog(reader,dialog=>
                {
                    var body=All(dialog).OfType<TextBox>().Single(c=>c.AccessibleName=="Tuning and source availability");
                    var entry=All(dialog).OfType<TextBox>().Single(c=>c.AccessibleName=="User-provided tuning, high to low");
                    Check(body.Focused&&body.Text.Contains("Source tuning cannot be determined"),
                        "Tuning opens on the readable source-status explanation");
                    Check(dialog.SelectNextControl(body,true,true,true,true)&&entry.Focused,
                        "One Tab from source status reaches the user-provided tuning entry");
                    entry.Text="Drop D";
                    All(dialog).OfType<Button>().Single(c=>c.Text.Replace("&","")=="Use entered tuning").PerformClick();
                });
                Check((string)Field(reader,"userProvidedTuning")=="Drop D"&&Playback(reader).SequenceEqual(new[]{64,59,55,50,45,38}),
                    "Drop D entry changes text-tab practice playback and retains user provenance");
                Check(((TextBox)Field(reader,"statusBox")).Text.Contains("Ctrl+S")&&
                    ((TextBox)Field(reader,"statusBox")).Text.Contains("choose Text"),
                    "Tuning entry explains the explicit Text save route");
                Check((bool)Call(reader,"NeedsReadingSave"),"Unsaved tuning change is detected before leaving");
                Call(reader,"Bookmark",false);
                Check(((XmlDocument)Call(reader,"ReadState")).DocumentElement.GetAttribute("bookmark")=="0",
                    "Practice bookmark is recorded before saving the Text reading");
                TuningDialog(reader,dialog=>
                {
                    var entry=All(dialog).OfType<TextBox>().Single(c=>c.AccessibleName=="User-provided tuning, high to low");
                    entry.Text="DADGAD";
                    All(dialog).OfType<Button>().Single(c=>c.Text.Replace("&","")=="Close").PerformClick();
                });
                Check((string)Field(reader,"userProvidedTuning")=="Drop D"&&Playback(reader).SequenceEqual(new[]{64,59,55,50,45,38}),
                    "Close cancels a new entry without changing tuning or playback");
                var parser=typeof(ReaderForm).Assembly.GetType("AccessibleGuitarTabReader.UserTuningInput");
                object[] invalid={"E B G",null,null,null};
                Check(!(bool)parser.GetMethod("TryText",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,invalid)&&
                    ((string)invalid[3]).Contains("exactly six"),
                    "Invalid text tuning gets specific recovery guidance and no playback conversion");
                object[] namedNotes={"E B G D A E",null,null,null};
                Check((bool)parser.GetMethod("TryText",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,namedNotes)&&
                    ((int[])namedNotes[1]).SequenceEqual(new[]{64,59,55,50,45,40})&&
                    ((string)namedNotes[2]).Contains("inferred"),
                    "Six familiar note names work without octaves and disclose the inferred register");
                Check((bool)Call(reader,"SaveCurrentWorkspace",new object[]{null}),
                    "Explicit Text reading save succeeds with the user tuning");
                string saved=(string)Field(reader,"lastSavedPath");
                var stored=SavedReadingStore.Decode(File.ReadAllText(saved));
                Check(stored.UserProvidedTuning=="Drop D"&&stored.Tuning.SequenceEqual(new[]{64,59,55,50,45,38}),
                    "Saved reading stores provenance and the selected playback pitches separately");
                string travelFolder=Path.Combine(folder,"travel-text");Directory.CreateDirectory(travelFolder);
                string travelCopy=Path.Combine(travelFolder,"numeric-saved.txt");File.Copy(saved,travelCopy);
                string unavailable=tab+".unavailable";File.Move(tab,unavailable);
                using(var traveler=ReaderProbeSetup.Create())
                {
                    traveler.OpenPath(travelCopy);Application.DoEvents();
                    Check(Field(traveler,"document")!=null&&
                        (string)Field(traveler,"userProvidedTuning")=="Drop D"&&
                        Playback(traveler).SequenceEqual(new[]{64,59,55,50,45,38})&&
                        !File.Exists(tab),
                        "Copied Text reading retains tab music, entered tuning and playback without its original file");
                    Check(((XmlDocument)Call(traveler,"ReadState")).DocumentElement.GetAttribute("bookmark")=="0",
                        "Copied Text reading restores its embedded bookmark without the original file");
                    Call(traveler,"Bookmark",true);
                    Check(!((TextBox)Field(traveler,"statusBox")).Text.Contains("No bookmark"),
                        "Reopened copied Text reading can use its restored bookmark");
                }
                File.Move(unavailable,tab);
                reader.OpenPath(saved);Application.DoEvents();
                Check((string)Field(reader,"userProvidedTuning")=="Drop D"&&
                    Playback(reader).SequenceEqual(new[]{64,59,55,50,45,38})&&
                    ((string)Call(reader,"TextTabTuningDescription")).Contains("User-provided tuning"),
                    "Reopened Text reading restores its user tuning and playback");
                reader.OpenPath(tab);Application.DoEvents();
                Check((string)Field(reader,"userProvidedTuning")=="Drop D"&&Playback(reader).SequenceEqual(new[]{64,59,55,50,45,38}),
                    "Opening the original text tab restores its matching saved workspace tuning");
                string other=Path.Combine(folder,"other.txt");
                File.WriteAllText(other,"Different tune\n1|--1--|\n2|--1--|\n3|--1--|\n4|--1--|\n5|--1--|\n6|--1--|");
                reader.OpenPath(other);Application.DoEvents();
                Check(String.IsNullOrEmpty((string)Field(reader,"userProvidedTuning")),
                    "Opening an unrelated text reading clears the previous user tuning");
                Check(!before.SequenceEqual(new[]{64,59,55,50,45,38}),
                    "Fixture began with a distinct default playback tuning");
            }
            var chart=new BeatChart{Title="Untuned guitar",SourceInstrumentName="Guitar",SelectedPartName="Guitar",SourceStringCount=6};
            chart.Beats.Add(new BeatStep{Bar=1,Beat=1,Frets=new[]{0,-1,-1,-1,-1,-1},SpokenText="Measure 1, beat 1, string 1 open"});
            string originalScore=Path.Combine(folder,"untuned.musicxml");
            File.WriteAllText(originalScore,"<score-partwise>Temporary original fixture</score-partwise>");
            using(var reader=ReaderProbeSetup.Create())
            {
                Call(reader,"DisplayBeatChart",chart,originalScore,false);reader.Show();Application.DoEvents();
                int[] scorePitches=(int[])Playback(reader).Clone();
                TuningDialog(reader,dialog=>
                {
                    var body=All(dialog).OfType<TextBox>().Single(c=>c.AccessibleName=="Tuning and source availability");
                    var entry=All(dialog).OfType<TextBox>().Single(c=>c.AccessibleName=="User-provided tuning, high to low");
                    Check(body.Focused&&body.Text.Contains("does not supply string tuning"),
                        "Unknown structured-score source tuning is announced before entry");
                    entry.Text="Drop D";
                    All(dialog).OfType<Button>().Single(c=>c.Text.Replace("&","")=="Use entered tuning note").PerformClick();
                });
                Check((string)Field(reader,"userProvidedTuning")=="Drop D"&&Playback(reader).SequenceEqual(scorePitches),
                    "Structured user tuning note leaves score playback pitches unchanged");
                Check((bool)Call(reader,"NeedsReadingSave"),"Unsaved structured tuning note is detected");
                Check((bool)Call(reader,"SaveCurrentWorkspace",new object[]{null}),
                    "Explicit structured reading save retains the user note");
                string saved=(string)Field(reader,"lastSavedPath");
                var stored=SavedReadingStore.Decode(File.ReadAllText(saved));
                Check(stored.UserProvidedTuning=="Drop D", "Structured note persists as user-provided provenance");
                string travelFolder=Path.Combine(folder,"travel-score");Directory.CreateDirectory(travelFolder);
                string travelCopy=Path.Combine(travelFolder,"guitar-saved.txt");File.Copy(saved,travelCopy);
                File.Move(originalScore,originalScore+".unavailable");
                using(var traveler=ReaderProbeSetup.Create())
                {
                    traveler.OpenPath(travelCopy);Application.DoEvents();
                    var opened=(BeatChart)Field(traveler,"beatChart");
                    Check(opened!=null&&opened.SelectedPartName=="Guitar"&&
                        (string)Field(traveler,"userProvidedTuning")=="Drop D"&&
                        Playback(traveler).SequenceEqual(scorePitches)&&!File.Exists(originalScore),
                        "Copied Text reading keeps selected guitar part and user note without the original score");
                }
                Call(reader,"DisplayBeatChart",chart,originalScore,false);
                Call(reader,"ReadingReadyForSave");
                Check((string)Field(reader,"userProvidedTuning")=="Drop D"&&Playback(reader).SequenceEqual(scorePitches),
                    "Matching original score restores its saved user note without changing playback");
                Call(reader,"DisplayBeatChart",chart,Path.Combine(folder,"different.musicxml"),false);
                Check(String.IsNullOrEmpty((string)Field(reader,"userProvidedTuning")),
                    "Different score reading clears the previous part's tuning note");
                foreach(string part in new[]{"Bass","Ukulele"})
                {
                    chart.SourceInstrumentName=part;chart.SelectedPartName=part;
                    chart.SourceStringCount=0;chart.Beats[0].Frets=new[]{-1,-1,-1,-1,-1,-1};
                    Call(reader,"DisplayBeatChart",chart,part=="Bass"?originalScore:
                        Path.Combine(folder,"untuned-"+part+".musicxml"),false);
                    Call(reader,"ReadingReadyForSave");
                    Check((bool)Call(reader,"CanEnterStructuredTuning")&&
                        ((string)Call(reader,"ImportedTuningDescription")).Contains("does not supply string tuning")&&
                        String.IsNullOrEmpty((string)Field(reader,"userProvidedTuning")),
                        "Untuned "+part+" offers its own entry without inheriting another part's note");
                }
                chart.SourceInstrumentName="Piano";chart.SelectedPartName="Piano";
                Call(reader,"DisplayBeatChart",chart,Path.Combine(folder,"piano.musicxml"),false);
                Check(!(bool)Call(reader,"CanEnterStructuredTuning"),
                    "Piano part does not offer a guitar tuning entry");
                var first=SavedReadingStore.Encode("Report",new SavedReadingData{Chart=chart,UserProvidedTuning="Drop D"});
                var second=SavedReadingStore.Encode("Report",new SavedReadingData{Chart=chart,UserProvidedTuning="DADGAD"});
                Check(SavedReadingStore.MusicFingerprint(first)==SavedReadingStore.MusicFingerprint(second)&&
                    !SavedReadingStore.SameContent(first,second),
                    "Personal tuning note changes saved content but not the music fingerprint");
            }
            Console.WriteLine("User-provided tuning checks passed.");return 0;
        }
        catch(Exception error){Console.Error.WriteLine(error.GetBaseException());return 1;}
    }
}
