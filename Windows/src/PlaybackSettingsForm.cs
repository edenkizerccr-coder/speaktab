using System;using System.Linq;using System.Drawing;using System.Windows.Forms;
namespace AccessibleGuitarTabReader
{
    public sealed class PlaybackSettingsForm : EscapeDialog
    {
        private NumericUpDown speed,bpm;private CheckBox strum,enhancedSound;private ComboBox instrumentSound;
        public string InstrumentSound { get { return instrumentSound.SelectedIndex<=0?String.Empty:Convert.ToString(instrumentSound.SelectedItem); } }
        public void FocusInstrumentSound(){instrumentSound.Focus();}
        public int Speed { get { return (int)speed.Value; } }
        public int Bpm { get { return (int)bpm.Value; } }
        public bool Strum { get { return strum.Checked; } }
        public bool EnhancedSound { get { return enhancedSound.Checked; } }
        public PlaybackSettingsForm(int speedValue,int bpmValue,bool useStrum):this(speedValue,bpmValue,useStrum,null,0,false){}
        public PlaybackSettingsForm(int speedValue,int bpmValue,bool useStrum,BeatChart chart,double quarter):this(speedValue,bpmValue,useStrum,chart,quarter,false){}
        public PlaybackSettingsForm(int speedValue,int bpmValue,bool useStrum,BeatChart chart,double quarter,bool useEnhancedSound,bool defaultsOnly=false)
        {
            Text=defaultsOnly ? "Default playback settings" : "Playback settings";AccessibleName=Text;Size=new Size(680,600);MinimumSize=Size;Font=new Font("Segoe UI",11);StartPosition=FormStartPosition.CenterParent;
            var panel=new FlowLayoutPanel{FlowDirection=FlowDirection.TopDown,WrapContents=false,Dock=DockStyle.Fill,Padding=new Padding(16),AutoScroll=true};Controls.Add(panel);
            var soundDescription=new Label{AutoSize=true,MaximumSize=new Size(590,0),AccessibleName="Selected playback sound",Visible=!defaultsOnly};panel.Controls.Add(soundDescription);
            panel.Controls.Add(new Label{Text="Instrument sound for this reading:",AutoSize=true,Visible=!defaultsOnly});
            instrumentSound=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=440,AccessibleName="Instrument sound for this reading",Enabled=chart!=null,Visible=!defaultsOnly,Tag="LocNoTranslate"};
            instrumentSound.Items.Add("Automatic (use the score instrument)");instrumentSound.Items.AddRange(PlaybackSoundSettings.Choices);
            int choice=chart==null?-1:Array.IndexOf(PlaybackSoundSettings.Choices,chart.PlaybackSound);instrumentSound.SelectedIndex=choice+1;panel.Controls.Add(instrumentSound);
            panel.Controls.Add(new Label{Text=defaultsOnly ? "These settings apply to new readings. A reading with saved playback settings uses its own values. To use these defaults in an open reading, return to Settings and choose Apply playback defaults to this reading." : "Automatic uses the score instrument. Apply confirms your settings; Ctrl+S saves them with the reading.",AutoSize=true,MaximumSize=new Size(590,0)});
            if(!defaultsOnly)
                Explain(panel, "Instrument sound", "Automatic uses the instrument named in the score. Choosing another sound changes only how existing notes are played; it cannot add missing notes or parts. Apply confirms it. Ctrl+S saves it with the reading.");
            panel.Controls.Add(new Label{Text="Playback speed, percent (100 = normal):",AutoSize=true});
            speed=new NumericUpDown{Minimum=25,Maximum=200,Increment=10,Value=speedValue,AccessibleName="Playback speed percent",Width=160};panel.Controls.Add(speed);
            Explain(panel, "Playback speed", "100 percent plays at the score's tempo. 50 percent takes twice as long. This scales the written or practice tempo throughout playback.");
            panel.Controls.Add(new Label{Text="Practice tempo when no score tempo is supplied, BPM:",AutoSize=true});
            bpm=new NumericUpDown{Minimum=30,Maximum=240,Value=bpmValue,AccessibleName="Practice beats per minute",Width=160};panel.Controls.Add(bpm);
            Explain(panel, "Practice tempo", "Enter quarter-note beats per minute for music that gives no tempo. Written tempo marks take priority. Playback speed then scales the result.");
            var tempoSummary=new TextBox{Multiline=true,ReadOnly=true,Width=600,Height=125,ScrollBars=ScrollBars.Vertical,AccessibleName="Written practice and effective tempo"};
            Action refreshTempo=delegate{tempoSummary.Text=PlaybackTempoDescription.Describe(chart,Speed,Bpm,quarter);};
            speed.ValueChanged+=delegate{refreshTempo();};bpm.ValueChanged+=delegate{refreshTempo();};refreshTempo();panel.Controls.Add(tempoSummary);
            strum=new CheckBox{Text="Steady down-strums for chord-only charts (practice suggestion)",AutoSize=true,Checked=useStrum};panel.Controls.Add(strum);
            Explain(panel, "Steady down-strums", "Add even down-strums for practice when a chord chart has no written strumming rhythm. Written note rhythms retain their timing.");
            enhancedSound=new CheckBox{Text="Enhanced acoustic guitar sound",AutoSize=true,Checked=useEnhancedSound,AccessibleName="Enhanced acoustic guitar sound"};panel.Controls.Add(enhancedSound);
            var enhancedHelp = Explain(panel, "Enhanced acoustic guitar sound", "Add stereo room sound to the supported acoustic guitar playback. Leave unchecked for the standard guitar sound.");
            Action refreshSound=delegate{Loc.SetComposedText(soundDescription,PlaybackSoundSettings.Description(chart,InstrumentSound)+" Written rhythm and rests are used when available. Supported barline repeats and numbered endings play as written. Other jumps and expressive techniques may be approximate.",PlaybackSoundSettings.DescriptionChinese(chart,InstrumentSound)+"可用时使用书面节奏与休止。受支持的小节线反复与编号结尾按书面演奏。其他跳转与表现技巧可能近似。");bool guitar=PlaybackSoundSettings.GuitarOptions(chart,InstrumentSound);enhancedHelp.Visible=enhancedSound.Enabled=enhancedSound.Visible=guitar;};instrumentSound.SelectedIndexChanged+=delegate{refreshSound();};refreshSound();
            var row=new FlowLayoutPanel{AutoSize=true};var ok=new Button{Text=defaultsOnly ? "Save defaults" : "Apply",DialogResult=DialogResult.OK,AutoSize=true};var cancel=new Button{Text="Cancel",DialogResult=DialogResult.Cancel,AutoSize=true};row.Controls.Add(ok);row.Controls.Add(cancel);panel.Controls.Add(row);AcceptButton=ok;CancelButton=cancel;Loc.ApplyToForm(this);
        }

        private static TextBox Explain(FlowLayoutPanel panel, string title, string text)
        {
            var explanation = ReaderSettingDialog.CreateExplanation(title, text);
            explanation.Dock = DockStyle.None;
            explanation.Width = 585;
            panel.Controls.Add(explanation);
            return explanation;
        }
    }
    public static class PlaybackSoundSettings
    {
        private static BeatChart Preview(BeatChart chart,string choice){return chart==null?null:new BeatChart{Beats=chart.Beats,PlaybackSound=choice??String.Empty,SourceInstrumentName=chart.SourceInstrumentName,SelectedPartName=chart.SelectedPartName,SourceStringCount=chart.SourceStringCount};}
        public static bool GuitarOptions(BeatChart chart,string choice){var preview=Preview(chart,choice);return chart==null||Override(preview)=="Guitar"||(Override(preview).Length==0&&StaffNotation.DisplayInstrument(preview)=="Guitar"&&Instrument(preview)=="Guitar");}
        public static string Description(BeatChart chart,string choice){var preview=Preview(chart,choice);if(chart==null||GuitarOptions(chart,choice))return "Sound: acoustic guitar. Reader SoundFont in Settings chooses the bank; the two guitar sounds work only in built-in mode.";if(Instrument(preview)=="Piano/keyboard")return "Sound: piano or keyboard playback.";if(Instrument(preview)=="Guitar")return "Sound: guitar playback. Reader SoundFont in Settings chooses the sound bank.";string name;return MultiInstrumentPlayback.TryGetSoundName(preview,out name)?"Sound: "+name+".":"Choose an instrument sound for this reading.";}
        public static string DescriptionChinese(BeatChart chart,string choice){var preview=Preview(chart,choice);if(chart==null||GuitarOptions(chart,choice))return "声音：原声吉他。设置中的读谱器 SoundFont 选择音色库；两种吉他声音仅在内置模式下工作。";if(Instrument(preview)=="Piano/keyboard")return "声音：钢琴或键盘播放。";if(Instrument(preview)=="Guitar")return "声音：吉他播放。设置中的读谱器 SoundFont 选择音色库。";string name;return MultiInstrumentPlayback.TryGetSoundName(preview,out name)?"声音："+ChineseSoundName(name)+"。":"为此读谱选择乐器声音。";}
        static string ChineseSoundName(string name){
            switch(name){
                case "Drum kit": return "鼓组";
                case "Ukulele": return "尤克里里";
                case "Wordless ah choir": return "无词啊合唱";
                case "Bassoon": return "巴松管";
                case "Bass clarinet": return "低音单簧管";
                case "Clarinet": return "单簧管";
                case "Recorder": return "竖笛";
                case "Piccolo": return "短笛";
                case "Flute": return "长笛";
                case "Oboe": return "双簧管";
                case "English horn": return "英国管";
                case "Saxophone": return "萨克斯管";
                case "Violin": return "小提琴";
                case "Viola": return "中提琴";
                case "Cello": return "大提琴";
                case "Double bass": return "低音提琴";
                case "String ensemble": return "弦乐合奏";
                case "Timpani": return "定音鼓";
                case "Harp": return "竖琴";
                case "Trumpet": return "小号";
                case "Trombone": return "长号";
                case "French horn": return "圆号";
                case "Tuba": return "大号";
                case "Harmonica": return "口琴";
                case "Organ": return "管风琴";
                case "Accordion": return "手风琴";
                case "Banjo": return "班卓琴";
                case "Acoustic bass": return "原声贝斯";
                case "Bass guitar": return "贝斯吉他";
                case "Marimba": return "马林巴";
                case "Xylophone": return "木琴";
                case "Glockenspiel": return "钟琴";
                case "Vibraphone": return "颤音琴";
                case "Tubular bells": return "管钟";
                case "Steel drums": return "钢鼓";
                case "Piano": return "钢琴";
                case "Acoustic guitar": return "原声吉他";
                default:
                    if(name.StartsWith("Source MIDI program ",StringComparison.Ordinal))return "来源 MIDI 音色 "+name.Substring("Source MIDI program ".Length);
                    return name;
            }
        }
        public static readonly string[] Choices=new string[]{"Guitar","Piano/keyboard","Violin","Viola","Cello","Double bass","Harp","Flute","Piccolo","Recorder","Oboe","Clarinet","Bassoon","Saxophone","Trumpet","Trombone","French horn","Tuba","Organ","Accordion","Harmonica","Banjo","Ukulele","Electric bass","Marimba","Xylophone","Glockenspiel","Vibraphone","Timpani","Drum kit","Wordless choir"}.Concat(MultiInstrumentPlayback.ElectricGuitars).ToArray();
        public static string Override(BeatChart chart){return chart!=null&&Array.IndexOf(Choices,chart.PlaybackSound)>=0?chart.PlaybackSound:String.Empty;}
        public static string Instrument(BeatChart chart) {
            string selected = Override(chart);
            if (selected.Length > 0) return selected;
            string supplied = StaffNotation.DisplayInstrument(chart);
            if (supplied != "Guitar" && StaffNotation.HasSuppliedFrets(chart)) return supplied;
            string original = StaffNotation.Instrument(chart);
            if (chart == null || original != "Guitar") return original;
            var note = chart.Beats.SelectMany(beat => beat.PlaybackNotes).FirstOrDefault();
            if (note == null) return original;
            string electric = MultiInstrumentPlayback.ElectricGuitarName(note.MidiProgram);
            if (electric.Length > 0) return electric;
            if (chart.Beats.Any(b => b.PlaybackNotes.Any(n => (n.PitchCurve != null && n.PitchCurve.Length > 0) || Math.Abs(n.StartGain-n.EndGain)>.0001))) return "Expressive guitar";
            return original;
        }
    }
}

