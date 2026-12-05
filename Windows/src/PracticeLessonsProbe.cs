using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AccessibleGuitarTabReader;

class PracticeLessonsProbe
{
    static readonly BindingFlags NonPublic = BindingFlags.Instance | BindingFlags.NonPublic;
    static object Call(object target, string method, params object[] args)
    { return target.GetType().GetMethod(method, NonPublic).Invoke(target, args); }
    static object Field(object target, string name)
    { return target.GetType().GetField(name, NonPublic).GetValue(target); }
    static void Check(bool okay, string message)
    { if (!okay) throw new Exception(message); Console.WriteLine("PASS " + message); }
    static System.Collections.Generic.IEnumerable<Control> Children(Control parent)
    { foreach(Control child in parent.Controls) { yield return child; foreach(var nested in Children(child))yield return nested; } }
    static Button Button(Form form, string title)
    { return Children(form).OfType<Button>().Single(b=>System.Text.RegularExpressions.Regex.Replace(b.Text.Replace("&",""),@" \([A-Z0-9]\)$","")==title); }
    static bool Key(ReaderForm reader, Keys key)
    { return (bool)Call(reader,"ProcessCmdKey",Message.Create(reader.Handle,0x100,new IntPtr((int)(key&Keys.KeyCode)),IntPtr.Zero),key); }

    [STAThread] static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            using (var reader = ReaderProbeSetup.Create())
            {
                reader.Show();
                var help = reader.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(i=>i.Text.Replace("&","")=="Help");
                var command = help.DropDownItems.OfType<ToolStripMenuItem>().Single(i=>i.Text.Replace("&","")=="Guided tutorials...");
                command.PerformClick();
                var tutorials = Application.OpenForms.OfType<TutorialsForm>().Single();
                var guidedTopics = Children(tutorials).OfType<ListBox>().Single();
                guidedTopics.SelectedIndex = 37;
                Button(tutorials, "Checked practice exercises").PerformClick();
                Check(tutorials.Visible && guidedTopics.SelectedIndex == 37, "Opening the separate checked lessons keeps the guided topic selected");
                var lesson = Application.OpenForms.Cast<Form>().Single(f=>f.Text=="SpeakTab checked practice exercises");
                var select = Children(lesson).OfType<ComboBox>().Single();
                var instruction = Children(lesson).OfType<TextBox>().Single(t=>t.AccessibleName=="Current lesson step");
                var result = Children(lesson).OfType<TextBox>().Single(t=>t.AccessibleName=="Step check result");
                Check(select.Items.Count==20 && instruction.Text.Contains("Right Arrow")&&instruction.Text.Contains("beat 1.75"),"The real Help entry opens twenty interactive practice lessons with a fractional-rest navigation step");
                Button(lesson, "Check this step and continue").PerformClick();
                Check(result.Text.Contains("This step needs")&&instruction.Text.Contains("Step 1 of 9"),"Checking before doing the task keeps the current step");
                string fresh=(string)Call(reader,"LessonFile",(string)select.Items[0]);
                string old=Path.Combine(Path.GetDirectoryName(fresh),"Read a MusicXML score.musicxml");
                Directory.CreateDirectory(Path.GetDirectoryName(old));
                typeof(ReaderForm).GetMethod("WriteLessonScore",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{old});
                Button(lesson, "Open this step's task").PerformClick();
                string sample = (string)Field(reader,"currentPath");
                Check(sample==fresh&&sample!=old&&File.Exists(old)&&File.Exists(sample)&&
                    (int)Call(reader,"PositionCount")==13,"The three-measure navigation task keeps an older two-measure practice copy intact");
                typeof(ReaderForm).GetField("conciseReading",NonPublic).SetValue(reader,true);
                Call(reader, "GoToAdjacentPosition", 1);
                var scoreControl=(Control)Field(reader,"eventList");
                var details=(Control)Field(reader,"detailBox");
                scoreControl.Focus();
                Check(reader.SelectNextControl(scoreControl,true,true,true,true)&&details.Focused&&
                    details.AccessibleName=="Beat attributes","Tab from the score opens full Beat attributes even in concise style");
                Button(lesson, "Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 2 of 9"),"A selected written rest at beat 1.75 and full Beat attributes satisfy the first check");
                Call(reader,"FocusScore");
                Call(reader,"GoToAdjacentPosition",-1);
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 3 of 9"),"Left returns to the first C chord");
                Call(reader,"GoToChordChange",1);
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 4 of 9"),"Next chord change skips the repeated C and lands on G");
                Check(Key(reader,Keys.F11),"F11 handles Where am I in the checked lesson");
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 5 of 9"),"Where am I reports the selected G chord's measure");
                Check(Key(reader,Keys.Control|Keys.F11),"Ctrl+F11 handles tempo in the checked lesson");
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 6 of 9"),"Current tempo reports the written 90 BPM change and effective tempo");
                Check(Key(reader,Keys.Control|Keys.D3),"Ctrl+3 handles chosen-style explanation in the checked lesson");
                Check(details.Focused&&details.AccessibleName=="Concise explanation of current notes"&&
                    !String.IsNullOrWhiteSpace(((TextBox)details).Text),"Ctrl+3 keeps the concise accessible label and nonempty chosen-style content");
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 7 of 9"),"Chosen-style Ctrl+3 explanation differs from full Beat attributes");
                Call(reader,"FocusScore");
                Call(reader,"GoToChordChange",-1);
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 8 of 9"),"Previous chord change skips the repeated C and returns to the first C");
                Call(reader, "GoToAdjacentMeasure", 1);
                Button(lesson, "Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 9 of 9"),"Ctrl+PageDown reaches the repeated C at the next measure");
                Call(reader, "GoToAdjacentMeasure", -1);
                Button(lesson, "Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Lesson complete"),"Returning by measure completes the reading lesson");
                string state=(string)Call(reader,"StatePath");
                Call(reader,"Bookmark",false);
                Check(File.Exists(state),"The lesson can create ordinary practice data for its isolated score");
                Check((bool)Call(reader,"DeleteLessonCopy",(string)select.Items[0])&&!File.Exists(sample)&&!File.Exists(state)&&File.Exists(old),"Deleting the new navigation copy preserves the older lesson copy");
                File.Delete(old);
                select.SelectedIndex=8;
                Check(instruction.Text.Contains("Ctrl+Shift+N")&&instruction.Text.Contains("New score")&&instruction.Text.Contains("Tab to Apply reviewed changes"),"The first checked composing step names New score and teaches the Apply button route");
                Button(lesson, "Open this step's task").PerformClick();
                var composer=Application.OpenForms.OfType<ScoreComposerForm>().Single();
                string pianoHelp=(string)Call(composer,"EntryHelp");
                Check(pianoHelp.Contains("Piano note entry")&&pianoHelp.Contains("C4")&&
                    pianoHelp.IndexOf("string pairs",StringComparison.OrdinalIgnoreCase)<0&&
                    pianoHelp.IndexOf("string-fret",StringComparison.OrdinalIgnoreCase)<0&&
                    !System.Text.RegularExpressions.Regex.IsMatch(pianoHelp,@"\b(?:strum\w*|tablature)\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase),
                    "Piano opens its own reference without fretted examples");
                var field=Children(composer).OfType<TextBox>().Single(x=>x.AccessibleName=="Describe music to add or change");
                field.Text="m1 b1 C4 qn p then E4 qn";
                Call(composer,"PreviewDirect");
                Children(composer).OfType<Button>().Single(b=>b.Text.Replace("&","").StartsWith("Apply reviewed changes")).PerformClick();
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 1 of 5")&&result.Text.Contains("E4")&&result.Text.Contains("D4"),
                    "The checked lesson reports the applied E4 and names the expected D4");
                Call(composer,"Undo");
                field.Text="measure 1 beat 1 c4 quarter note p then D4 quarter note";
                Check((bool)Call(composer,"ProcessCmdKey",new Message(),Keys.Control|Keys.Enter),"Ctrl+Enter opens the ordinary review");
                var preview=Children(composer).OfType<TextBox>().Single(x=>x.AccessibleName=="Exact proposed score changes").Text;
                Check(preview.StartsWith("ADD: Piano")&&preview.Contains("c4, quarter; p")&&preview.Contains("D4, quarter")&&
                    !System.Text.RegularExpressions.Regex.IsMatch(preview,@"\b(?:string-fret|guitar|vocal|strum\w*)\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase),
                    "The actual Piano review starts with the proposed notes and has no irrelevant instrument guidance");
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 1 of 5")&&result.Text.Contains("waiting in Review changes"),"The check explains that the preview is waiting for Apply");
                Children(composer).OfType<Button>().Single(b=>b.Text.Replace("&","").StartsWith("Apply reviewed changes")).PerformClick();
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 2 of 5"),"The ordinary Composer checks the marked notes when the pitch name is lowercase");
                var blank=new ComposerDocument();
                foreach(string description in new[]{
                    "measure 1 beat 1 C4 D4 quarter\ncresc. from beat 1 to beat 2",
                    "m1 b1 C4 qn then D4 qn\nget louder from beat 1 to beat 2",
                    "quick m1 b1 C4q D4q\ncrescendo from beat 1 to beat 2"})
                {
                    var combined=ScoreComposer.Apply(blank,ComposerLanguage.Local(blank,new ComposerContext(),description));
                    Check(combined.Events.Count==2&&combined.Spans.Single().Kind=="crescendo"&&
                        ComposerMusicXml.Export(combined).Contains("type=\"crescendo\"")&&blank.Events.Count==0&&blank.Spans.Count==0,
                        "Notes and a real crescendo can be reviewed and exported together without modifying the original score");
                }
                Button(lesson,"Open this step's task").PerformClick();
                field.Text="Get louder from beat 1 to beat 2";
                Call(composer,"PreviewDirect");
                Check(Children(composer).OfType<TextBox>().Single(x=>x.AccessibleName=="Exact proposed score changes").Text.Contains("p to f"),
                    "Plain wording previews a crescendo in the current part and staff");
                Call(composer,"ClearProposal","");
                Exception paletteFailure=null;bool paletteOpened=false;
                using(var timer=new Timer{Interval=25})
                {
                    timer.Tick+=delegate
                    {
                        var dialog=Application.OpenForms.Cast<Form>().LastOrDefault(f=>f.Text=="Composer commands"||f.Text=="Expression over a passage");
                        if(dialog==null)return;
                        try
                        {
                            if(dialog.Text=="Composer commands")
                            {
                                var search=Children(dialog).OfType<TextBox>().Single(t=>t.AccessibleName=="Search commands");
                                var matches=Children(dialog).OfType<ListBox>().Single();
                                search.Text="get louder";
                                Check(matches.Items.Count==1&&matches.SelectedItem.ToString().StartsWith("Add crescendo"),"The palette finds crescendo by plain wording");
                                Button(dialog,"Open command").PerformClick();
                            }
                            else
                            {
                                timer.Stop();
                                Check(Children(dialog).OfType<ComboBox>().Single(c=>c.AccessibleName=="Expression").Text=="crescendo","The palette opens the named expression controls");
                                Children(dialog).OfType<TextBox>().Single(t=>t.AccessibleName=="Start beat").Text="1";
                                Children(dialog).OfType<TextBox>().Single(t=>t.AccessibleName=="End beat").Text="2";
                                Button(dialog,"Preview change").PerformClick();
                                paletteOpened=true;
                            }
                        }
                        catch(Exception ex){paletteFailure=ex;timer.Stop();dialog.Close();}
                    };
                    timer.Start();
                    Check((bool)Call(composer,"ProcessCmdKey",new Message(),Keys.Control|Keys.K),"Ctrl+K is handled in Composer");
                }
                if(paletteFailure!=null)throw paletteFailure;
                Check(paletteOpened,"The command palette previews the selected crescendo");
                Call(composer,"ApplyProposal");
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 3 of 5"),"The checked lesson accepts the crescendo entered through named controls");
                Call(composer,"ReadAddedText");
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 3 of 5"),"The text summary does not satisfy the Reader step");
                Button(lesson,"Open this step's task").PerformClick();
                Application.DoEvents();
                var scoreReader=Application.OpenForms.OfType<ReaderForm>().Single(r=>r!=reader);
                Check(composer.Enabled&&composer.Visible&&!scoreReader.Modal,"Composer stays available while the Reader preview is open");
                Check((int)Call(scoreReader,"PositionCount")>=2,"Lesson opens an actual Reader with musical positions");
                int before=(int)Call(scoreReader,"SelectedGlobalIndex");
                Call(scoreReader,"GoToAdjacentPosition",1);
                Check((int)Call(scoreReader,"SelectedGlobalIndex")==before+1,"Reader arrow navigation moves to the next beat");
                var chart=(BeatChart)Field(scoreReader,"beatChart");
                Check(chart.Beats.Any(beat=>beat.PlaybackNotes.Count>0),"The navigable Reader has the actual pitches for playback");
                Call(scoreReader,"PlayFromSelection");
                Check(Field(scoreReader,"playbackPending")!=null,"The preview starts the regular Reader playback path");
                Call(scoreReader,"StopPlayback");
                Check(!(bool)Call(scoreReader,"NeedsReadingSave"),"Moving and playing in the preview needs no save prompt");
                var source=(TextBox)Field(scoreReader,"sourceBox");source.Modified=true;
                Check((bool)Call(scoreReader,"NeedsReadingSave"),"Actual Reader changes still trigger save protection");source.Modified=false;
                scoreReader.Close();
                Check(!composer.IsDisposed&&((ComposerDocument)Field(composer,"score")).Events.Count==2,"Closing the preview keeps the same practice composition");
                Button(lesson,"Check this step and continue").PerformClick();
                Check(instruction.Text.Contains("Step 4 of 5"),"Opening and returning from the Reader completes Step 3");
                var composerTabs=Children(composer).OfType<TabControl>().Single();
                composerTabs.SelectedIndex=0;
                Check((bool)Call(composer,"ProcessCmdKey",new Message(),Keys.Control|Keys.Tab)&&composerTabs.SelectedIndex==1,"Ctrl+Tab switches Composer pages from the form");
                Check((bool)Call(composer,"ProcessCmdKey",new Message(),Keys.Control|Keys.Shift|Keys.Tab)&&composerTabs.SelectedIndex==0,"Ctrl+Shift+Tab switches back to Score");
                Call(composer,"OpenPracticeTask","score");
                var authored=(ListBox)Field(composer,"events");
                Check(authored.AccessibleName.StartsWith("Applied score reading"),"Checked lesson uses the Composer Score applied reading list");
                authored.SelectedIndex=1;
                Button(composer,"Delete selected event").PerformClick();
                Check(!(bool)Call(composer,"CheckPracticeTask","deletedNote"),"A removal preview leaves both applied notes");
                Call(composer,"ApplyProposal");
                Check((bool)Call(composer,"CheckPracticeTask","deletedNote"),"Applying deletion removes only the chosen note");
                Call(composer,"Undo");
                Check((bool)Call(composer,"CheckPracticeTask","markedNotes"),"Undo restores the deleted note and the other note's marking");
                Check((bool)Call(reader,"DeleteLessonCopy",(string)select.Items[8])&&composer.IsDisposed,"The isolated practice composition can be discarded");
                for(int index=9; index<select.Items.Count; index++)
                {
                    select.SelectedIndex=index;
                    string title=(string)select.SelectedItem;
                    var start=instruction.Text.IndexOf("\r\n\r\n",StringComparison.Ordinal)+4;
                    var end=instruction.Text.IndexOf("\r\n\r\nPress Ctrl+Enter",start,StringComparison.Ordinal);
                    Check(start>3&&end>start,"A keyboard procedure and local phrase are available for "+title);
                    string phrase=instruction.Text.Substring(start,end-start);
                    Button(lesson,"Open this step's task").PerformClick();
                    Application.DoEvents();
                    composer=Application.OpenForms.OfType<ScoreComposerForm>().Single();
                    var compositionField=Children(composer).OfType<TextBox>().Single(x=>x.AccessibleName=="Describe music to add or change");
                    Check(compositionField.Focused&&select.SelectedIndex==index,"The selected exercise opens its own Composer without moving the selection for "+title);
                    compositionField.Text=phrase;
                    Call(composer,"PreviewDirect");
                    Button(lesson,"Check this step and continue").PerformClick();
                    Check(instruction.Text.StartsWith("Step 1 of"),"Review does not count as applied music for "+title);
                    Call(composer,"ApplyProposal");
                    Button(lesson,"Check this step and continue").PerformClick();
                    Check(!instruction.Text.StartsWith("Step 1 of"),"The checked lesson accepts the correctly applied music for "+title+" ("+result.Text+")");
                    if(index==9)
                    {
                        Button(lesson,"Open this step's task").PerformClick();
                        Call(composer,"Undo");
                        Button(lesson,"Check this step and continue").PerformClick();
                        Check(instruction.Text.StartsWith("Step 3 of"),"Undo removes the applied practice note");
                        Call(composer,"Redo");
                        Button(lesson,"Check this step and continue").PerformClick();
                        Check(instruction.Text.StartsWith("Lesson complete"),"Redo restores the applied practice note");
                    }
                    if(index==16||index==17)
                    {
                        string expected=index==16?"bowMarked":"harpMarked";
                        Check(!(bool)Call(composer,"CheckPracticeTask",expected),"The lesson requires the written marking");
                        var score=(ComposerDocument)Field(composer,"score");
                        var note=ComposerJson.Clone(score.Events.Single());
                        if(index==16)note.Bow="down";else note.HarpPedals="D0 C0 B-1 E0 F1 G0 A0";
                        composer.Preview(new ComposerProposal{Actions={new ComposerAction{Op="replace",Id=note.Id,Event=note}}});
                        Call(composer,"ApplyProposal");
                        Button(lesson,"Check this step and continue").PerformClick();
                        Check(instruction.Text.StartsWith("Lesson complete"),"The applied marking completes "+title);
                    }
                    Check((bool)Call(reader,"DeleteLessonCopy",title)&&composer.IsDisposed,"The separate practice copy can be discarded for "+title);
                }
                select.SelectedIndex=4;
                string dynamics=(string)select.SelectedItem;
                Button(lesson,"Open this step's task").PerformClick();
                int[] destinations={1,5,1};
                for(int i=0;i<destinations.Length;i++)
                {
                    Call(reader,"FindMusicalMark","Dynamics",i==2?-1:1);
                    Check((int)Call(reader,"SelectedGlobalIndex")==destinations[i],"Dynamics search lands on the written change and skips inherited levels");
                    Button(lesson,"Check this step and continue").PerformClick();
                }
                Check(instruction.Text.StartsWith("Lesson complete"),"The real marking search finds both supplied dynamics and returns to the earlier one");
                Check((bool)Call(reader,"DeleteLessonCopy",dynamics),"The dynamics practice copy can be deleted");
                lesson.Close();
                reader.Close();
            }
            return 0;
        }
        catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}
    }
}

