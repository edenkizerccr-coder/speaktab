using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
 public sealed class MainChatPanel : UserControl {
  private readonly ChatGptPlanClient client=new ChatGptPlanClient();
  private readonly CancellationTokenSource lifetime=new CancellationTokenSource();
  private readonly ComboBox models;
  private readonly Label connection;
  private readonly Button connect;
  private readonly PracticeGuideForm guide,teacherGuide;
  private readonly TabControl conversations;private readonly TabPage chatPage,teacherPage;
  private readonly Func<string,bool,string> context;
  public Action ReturnToReading { get; set; }
  public event Action<string> StatusChanged;
  public event Action<bool> SpeechMuteChanged;
  public event Action<bool> ConversationTabChanged;
  public Action TogglePlaybackAnnouncementsRequested { get; set; }
  private void TogglePlaybackAnnouncements(){var action=TogglePlaybackAnnouncementsRequested;if(action!=null)action();}
  private bool loading; private bool focusingWrittenQuestion; private volatile bool disposed;
  public MainChatPanel(Func<string,bool,string> context, Func<string> liveContext=null, Func<string,string,string> liveTool=null, Func<string,string,string,CancellationToken,Task<string>> liveAction=null) {
   this.context=context;Dock=DockStyle.Fill;Padding=new Padding(6);AccessibleName="Written ChatGPT questions and AI teacher";
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3};layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));conversations=new TabControl{Dock=DockStyle.Fill,AccessibleName="Conversation"};
   chatPage=new TabPage("Written ChatGPT questions");teacherPage=new TabPage("AI teacher");conversations.TabPages.AddRange(new[]{chatPage,teacherPage});conversations.SelectedIndexChanged+=delegate{var changed=ConversationTabChanged;if(changed!=null)changed(WrittenChatSelected);};Controls.Add(conversations);chatPage.Controls.Add(layout);var speechButtons=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,AccessibleName="Speech controls"};var silence=new Button{Text="Silence ChatGPT speech",AutoSize=true};silence.Click+=delegate{SetSpokenRepliesMuted(true);};var resume=new Button{Text="Resume ChatGPT speech",AutoSize=true};resume.Click+=delegate{SetSpokenRepliesMuted(false);};speechButtons.Controls.Add(silence);speechButtons.Controls.Add(resume);Controls.Add(speechButtons);speechButtons.BringToFront();
   conversations.SelectedIndexChanged+=delegate{speechButtons.Visible=WrittenChatSelected;};
   connection=new Label{Text=client.IsConnected?"Written ChatGPT account connected. Loading models…":"Written ChatGPT is not connected. Press F4 to connect for questions and repair.",AutoSize=true,MaximumSize=new Size(420,0),AccessibleName="Written ChatGPT account connection status"};layout.Controls.Add(connection);
   var row=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Fill,WrapContents=true};layout.Controls.Add(row);
   connect=new Button{Text="Connect ChatGPT for questions and repair (F4)",AutoSize=true};connect.Click+=async delegate{await ConnectAsync();};row.Controls.Add(connect);
   models=new ComboBox{Visible=true,DropDownStyle=ComboBoxStyle.DropDownList,Width=200,AccessibleName="ChatGPT answer model"};row.Controls.Add(models);
   var refresh=new Button{Text="Refresh models",AutoSize=true};refresh.Click+=async delegate{await LoadModelsAsync();};row.Controls.Add(refresh);connect.Visible=true;refresh.Visible=true;connection.Visible=true;
   var exit=new Button{Text="Close chat (Escape)",AutoSize=true,AccessibleName="Close chat, Escape"};exit.Click+=delegate{StopConversation();var action=ReturnToReading;if(action!=null)action();};row.Controls.Add(exit);
   var back=new Button{Text="Return to score (Ctrl+2)",AutoSize=true,AccessibleName="Return to score, Control 2"};back.Click+=delegate{var action=ReturnToReading;if(action!=null)action();};row.Controls.Add(back);
   guide=new PracticeGuideForm("Written ChatGPT questions","",true,AskAsync);guide.LiveReadingContext=liveContext??(()=>context("Describe the current music reading and selected position for a live lesson. This is context, not a student question.",true));guide.LiveReaderTool=liveTool;guide.LiveLessonAction=liveAction;guide.PrepareEmbedded();guide.StatusChanged+=text=>{var handler=StatusChanged;if(handler!=null)handler(text);};layout.Controls.Add(guide);guide.Show();
   guide.ConfigureRoute(false);
   teacherGuide=new PracticeGuideForm("AI teacher","",true,null);teacherGuide.LiveReadingContext=liveContext;teacherGuide.LiveReaderTool=liveTool;teacherGuide.LiveLessonAction=liveAction;teacherGuide.ConfigureRoute(true);teacherGuide.AskChatGptRequested=FocusQuestion;teacherGuide.FocusChatGptAnswerRequested=delegate{conversations.SelectedTab=chatPage;guide.FocusAnswer();};teacherGuide.PrepareEmbedded();teacherPage.Controls.Add(teacherGuide);teacherGuide.Show();teacherGuide.StatusChanged+=text=>{var handler=StatusChanged;if(handler!=null)handler(text);};teacherGuide.ReturnToReading=delegate{var action=ReturnToReading;if(action!=null)action();};
   guide.StartTeacherRequested=async delegate{await HandleShortcutAsync(Keys.F8);};guide.StopTeacherRequested=delegate{teacherGuide.StopConversation();};
   guide.AnswerModelDescription=()=>"ChatGPT plan model "+(SelectedModel??"not selected"); models.SelectedIndexChanged+=delegate { guide.RefreshModelRouting(); }; guide.RefreshModelRouting();
   guide.AskChatGptRequested=FocusQuestion;guide.ReturnToReading=delegate{var action=ReturnToReading;if(action!=null)action();};
   Load+=async delegate{ShortcutAccess.Buttons(this);if(client.IsConnected)await LoadModelsAsync();};
  }
  public string SelectedModel { get { var item=models.SelectedItem as ChatGptPlanModel; return item==null?null:item.Slug; } }
  public string ModelRoutingDescription { get { return guide.ModelRoutingDescription(); } }
  public ChatGptPlanClient Connection { get { return client; } }
  public async Task ConnectAsync(){connection.Visible=true;if(loading || disposed || IsDisposed || Disposing)return;loading=true;connect.Enabled=false;connection.Text="Complete SpeakTab's ChatGPT account sign-in in your browser for written questions and in-app repair.";try{await client.SignInAsync(lifetime.Token);loading=false;await LoadModelsAsync();}catch(Exception ex){if(!disposed && !IsDisposed && !Disposing)connection.Text="Written ChatGPT connection: "+ex.Message;}finally{loading=false;if(!disposed && !IsDisposed && !Disposing)connect.Enabled=true;}}
  private async Task LoadModelsAsync(){if(loading || disposed || IsDisposed || Disposing)return;if(!client.IsConnected){connection.Text="Press F4 to connect written ChatGPT questions first.";return;}loading=true;try{connection.Text="Loading written ChatGPT models…";string previousModel=SelectedModel;var list=await client.ListModelsAsync(lifetime.Token);if(disposed || IsDisposed || Disposing)return;models.Items.Clear();foreach(var model in list)models.Items.Add(model);if(models.Items.Count>0){models.SelectedIndex=0;for(int i=0;i<models.Items.Count;i++)if(((ChatGptPlanModel)models.Items[i]).Slug==previousModel){models.SelectedIndex=i;break;}}connection.Text=models.Items.Count>0?"Written ChatGPT connected: "+client.AccountEmail:"Connected, but no models returned. Refresh models or reconnect.";}catch(Exception ex){if(!disposed && !IsDisposed && !Disposing)connection.Text="Written ChatGPT: "+ex.Message;}finally{loading=false;}}
  public Task RefreshModelsAsync(){conversations.SelectedTab=chatPage;return LoadModelsAsync();}
  private async Task<string> AskAsync(string question,bool suggestions,string history,CancellationToken token){
   if(!client.IsConnected)throw new InvalidOperationException("Press F4 to connect written ChatGPT before sending a question.");
   if(models.Items.Count==0)await LoadModelsAsync();
   var model=models.SelectedItem as ChatGptPlanModel;if(model==null && client.IsConnected){await LoadModelsAsync();model=models.SelectedItem as ChatGptPlanModel;}if(model==null)throw new InvalidOperationException("Choose a ChatGPT model, or connect with F4.");
   string prompt=SpeakTabAppGuide.WrittenMusicTeachingInstructions+
       "\nSupplied reading and current app help (source data):\n"+context(question,suggestions);
   prompt+="\nCURRENT QUESTION TO ANSWER NOW:\n"+question.Trim();
   return await client.AskWrittenQuestionAsync(model.Slug,prompt,token);
  }
  public bool RegularSpeechMuted { get { return guide.SpeechMuted; } }
  public string SetSpokenRepliesMuted(bool muted){guide.SetSpeechMuted(muted,false);var changed=SpeechMuteChanged;if(changed!=null)changed(muted);return muted?"ChatGPT speech silenced. AI teacher, music and microphone unchanged.":"ChatGPT speech resumed for enabled read-aloud. AI teacher, music and microphone unchanged.";}
  public Task<SpokenOnboardingResult> StartSpokenOnboardingAsync(){conversations.SelectedTab=teacherPage;return teacherGuide.StartSpokenOnboardingAsync();}
  public bool LiveTeacherActive { get { return teacherGuide.LiveTeacherActive; } }
  public void SelectTeacherTab(){conversations.SelectedTab=teacherPage;}
  public void SelectWrittenTab(){conversations.SelectedTab=chatPage;}
  public bool ShowTeacherSetupDialog(IWin32Window owner, string focusTarget)
  { return teacherGuide.ShowTeacherSetupDialog(owner,focusTarget); }
  public bool WrittenChatSelected { get { return conversations.SelectedTab==chatPage; } }
  public bool FocusingWrittenQuestion { get { return focusingWrittenQuestion; } }
  public Task<string> ReaderTeacherCommandAsync(string command) { conversations.SelectedTab=teacherPage;return teacherGuide.ReaderTeacherCommandAsync(command); }
  public void StopConversation(){guide.StopConversation();teacherGuide.StopConversation();}
  public void FocusQuestion(){focusingWrittenQuestion=true;try{conversations.SelectedTab=chatPage;guide.FocusQuestion();}finally{focusingWrittenQuestion=false;}}
  public async Task<bool> HandleShortcutAsync(Keys keys){
   if(keys==(Keys.Control|Keys.Alt|Keys.R)||keys==(Keys.Control|Keys.Alt|Keys.W))return false;
   if(keys==Keys.F12){TogglePlaybackAnnouncements();return true;}
   if(keys==(Keys.Control|Keys.Alt|Keys.S)){conversations.SelectedTab=chatPage;return await guide.HandleShortcutAsync(keys);}
   if(keys==Keys.F8){guide.StopConversation();conversations.SelectedTab=teacherPage;teacherGuide.SetConnectionStatus(await teacherGuide.ReaderTeacherCommandAsync("start teacher"));return true;}
   if(keys==Keys.F9){teacherGuide.StopConversation();return true;}
   if(keys==Keys.F5){FocusQuestion();return true;}
   if(keys==(Keys.Control|Keys.Alt|Keys.V) || keys==(Keys.Control|Keys.Alt|Keys.K) || keys==(Keys.Control|Keys.Alt|Keys.F) || keys==(Keys.Control|Keys.Shift|Keys.K))conversations.SelectedTab=teacherPage;
   if(keys==Keys.F6){conversations.SelectedTab=chatPage;return await guide.HandleShortcutAsync(keys);}
   if(keys==(Keys.Control|Keys.Alt|Keys.M)||keys==Keys.F4||keys==(Keys.Control|Keys.Alt|Keys.C))conversations.SelectedTab=chatPage;
if(keys==(Keys.Control|Keys.D2)){var action=ReturnToReading;if(action!=null)action();return true;}if(keys==(Keys.Control|Keys.Alt|Keys.M)){models.Visible=true;models.Focus();return true;}if(keys==(Keys.Control|Keys.Alt|Keys.C)){connection.Visible=true;connection.Focus();guide.SetConnectionStatus(connection.Text);await guide.HandleShortcutAsync(Keys.Control|Keys.Alt|Keys.I);return true;}if(keys==Keys.F4){await ConnectAsync();return true;}return await (conversations.SelectedTab==teacherPage?teacherGuide:guide).HandleShortcutAsync(keys);}
  protected override bool ProcessCmdKey(ref Message msg,Keys keyData){if(keyData==Keys.F12){TogglePlaybackAnnouncements();return true;}if(keyData==Keys.Escape&&ReturnToReading!=null){StopConversation();ReturnToReading();return true;}if(keyData==(Keys.Control|Keys.D2)&&ReturnToReading!=null){ReturnToReading();return true;}return base.ProcessCmdKey(ref msg,keyData);}
  protected override void Dispose(bool disposing){if(disposing && !disposed){disposed=true;guide.Shutdown();teacherGuide.Shutdown();lifetime.Cancel();guide.Dispose();teacherGuide.Dispose();lifetime.Dispose();}base.Dispose(disposing);}
 }
}
