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
  private readonly ComboBox answerProvider;
  private readonly TextBox claudeKey;
  private readonly Label connection;
  private readonly Button connect;
  private readonly Button refresh;
  private readonly FlowLayoutPanel speechButtons;
  private readonly PracticeGuideForm guide,teacherGuide;
  private readonly TabControl conversations;private readonly TabPage chatPage,teacherPage;
  private readonly Func<string,bool,string> context;
  public Action ReturnToReading { get; set; }
  public event Action<string> StatusChanged;
  public event Action<bool> SpeechMuteChanged;
  public event Action<bool> ConversationTabChanged;
  public Action TogglePlaybackAnnouncementsRequested { get; set; }
  private void TogglePlaybackAnnouncements(){var action=TogglePlaybackAnnouncementsRequested;if(action!=null)action();}
  private bool loading; private bool focusingWrittenQuestion; private volatile bool disposed; private int providerSessionEpoch;
  public MainChatPanel(Func<string,bool,string> context, Func<string> liveContext=null, Func<string,string,string> liveTool=null, Func<string,string,string,CancellationToken,Task<string>> liveAction=null) {
   this.context=context;Dock=DockStyle.Fill;Padding=new Padding(6);AccessibleName="Written AI questions and AI teacher";
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3};layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));conversations=new TabControl{Dock=DockStyle.Fill,AccessibleName="Conversation"};
   chatPage=new TabPage("Written AI questions");teacherPage=new TabPage("AI teacher");conversations.TabPages.AddRange(new[]{chatPage,teacherPage});conversations.SelectedIndexChanged+=delegate{var changed=ConversationTabChanged;if(changed!=null)changed(WrittenChatSelected);};Controls.Add(conversations);chatPage.Controls.Add(layout);speechButtons=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,AccessibleName="Speech controls"};var silence=new Button{Text="Silence answer speech",AutoSize=true};silence.Click+=delegate{SetSpokenRepliesMuted(true);};var resume=new Button{Text="Resume answer speech",AutoSize=true};resume.Click+=delegate{SetSpokenRepliesMuted(false);};speechButtons.Controls.Add(silence);speechButtons.Controls.Add(resume);Controls.Add(speechButtons);speechButtons.BringToFront();
   conversations.SelectedIndexChanged+=delegate{speechButtons.Visible=WrittenChatSelected;};
   connection=new Label{Text=client.IsConnected?"Written ChatGPT account connected. Loading models…":"Written ChatGPT is not connected. Press F4 to connect for questions and repair.",AutoSize=true,MaximumSize=new Size(420,0),AccessibleName="Written ChatGPT account connection status"};layout.Controls.Add(connection);
   var row=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Fill,WrapContents=true};layout.Controls.Add(row);
   row.Controls.Add(new Label{Text=AppLocale.Language=="it-IT"?"Servizio di risposta:":"Answer service:",AutoSize=true});
   answerProvider=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=170,AccessibleName=AppLocale.Language=="it-IT"?"Servizio di risposta: ChatGPT, Claude o Gemini, Ctrl+Alt+J in questa finestra":"Answer service: ChatGPT, Claude, or Gemini, Control Alt J in this window"};answerProvider.Items.AddRange(AppLocale.Language=="it-IT"?new object[]{"Account ChatGPT","Chiave API Claude","Chiave API Gemini"}:new object[]{"ChatGPT account","Claude API key","Gemini API key"});answerProvider.SelectedIndex=0;row.Controls.Add(answerProvider);
   connect=new Button{Text=AppLocale.Language=="it-IT"?"Collega ChatGPT per domande e riparazioni (F4)":"Connect ChatGPT for questions and repair (F4)",AutoSize=true};connect.Click+=async delegate{await ConnectAsync();};row.Controls.Add(connect);
   claudeKey=new TextBox{Width=220,UseSystemPasswordChar=true,Visible=false,AccessibleName="Selected provider API key for written questions, this session only",AccessibleDescription="Enter a Claude Console or Google AI Studio API key for the selected service. Press Enter to load models. Website subscriptions are separate. The key is cleared when this chat closes."};claudeKey.KeyDown+=async delegate(object sender,KeyEventArgs e){if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;await LoadModelsAsync();}};claudeKey.TextChanged+=delegate{if(UsingApiKey){models.Items.Clear();if(UsingGemini){models.Items.Add(GeminiAiClient.SuggestedModel);models.SelectedIndex=0;}}};row.Controls.Add(claudeKey);
   models=new ComboBox{Visible=true,DropDownStyle=ComboBoxStyle.DropDownList,Width=200,AccessibleName="ChatGPT answer model"};row.Controls.Add(models);
   refresh=new Button{Text="Refresh models",AutoSize=true};refresh.Click+=async delegate{await LoadModelsAsync();};row.Controls.Add(refresh);connect.Visible=true;refresh.Visible=true;connection.Visible=true;
   var exit=new Button{Text=AppLocale.Language=="it-IT"?"Chiudi la conversazione (Escape)":"Close chat (Escape)",AutoSize=true,AccessibleName="Close chat, Escape"};exit.Click+=delegate{CloseChat();var action=ReturnToReading;if(action!=null)action();};row.Controls.Add(exit);
   var back=new Button{Text=AppLocale.Language=="it-IT"?"Torna alla partitura (Ctrl+2)":"Return to score (Ctrl+2)",AutoSize=true,AccessibleName="Return to score, Control 2"};back.Click+=delegate{var action=ReturnToReading;if(action!=null)action();};row.Controls.Add(back);
   guide=new PracticeGuideForm("Written AI questions","",true,AskAsync);guide.LiveReadingContext=liveContext??(()=>context("Describe the current music reading and selected position for a live lesson. This is context, not a student question.",true));guide.LiveReaderTool=liveTool;guide.LiveLessonAction=liveAction;guide.PrepareEmbedded();guide.StatusChanged+=text=>{var handler=StatusChanged;if(handler!=null)handler(text);};layout.Controls.Add(guide);guide.Show();
   guide.ConfigureRoute(false);
   teacherGuide=new PracticeGuideForm("AI teacher","",true,null);teacherGuide.LiveReadingContext=liveContext;teacherGuide.LiveReaderTool=liveTool;teacherGuide.LiveLessonAction=liveAction;teacherGuide.ConfigureRoute(true);teacherGuide.AskChatGptRequested=FocusQuestion;teacherGuide.FocusChatGptAnswerRequested=delegate{conversations.SelectedTab=chatPage;guide.FocusAnswer();};teacherGuide.PrepareEmbedded();teacherPage.Controls.Add(teacherGuide);teacherGuide.Show();teacherGuide.StatusChanged+=text=>{var handler=StatusChanged;if(handler!=null)handler(text);};teacherGuide.ReturnToReading=delegate{var action=ReturnToReading;if(action!=null)action();};
   guide.StartTeacherRequested=async delegate{await HandleShortcutAsync(Keys.F8);};guide.StopTeacherRequested=delegate{teacherGuide.StopConversation();};
   guide.AnswerModelDescription=()=> (UsingClaude?"Claude API model ":UsingGemini?"Gemini API model ":"ChatGPT plan model ")+(AnswerModelId??"not selected"); models.SelectedIndexChanged+=delegate { guide.RefreshModelRouting(); }; guide.RefreshModelRouting();
   answerProvider.SelectedIndexChanged+=delegate{UpdateProviderControls();};
   guide.AskChatGptRequested=FocusQuestion;guide.ReturnToReading=delegate{var action=ReturnToReading;if(action!=null)action();};
   UpdateProviderControls();
   Load+=async delegate{ShortcutAccess.Buttons(this);if(client.IsConnected)await LoadModelsAsync();};
  }
  private bool UsingClaude { get { return answerProvider.SelectedIndex==1; } }
  private bool UsingGemini { get { return answerProvider.SelectedIndex==2; } }
  private bool UsingApiKey { get { return answerProvider.SelectedIndex!=0; } }
  public string WrittenServiceName { get { return UsingClaude?"Claude":UsingGemini?"Gemini":"ChatGPT"; } }
  private string AnswerModelId { get { var planModel=models.SelectedItem as ChatGptPlanModel; return planModel!=null?planModel.Slug:models.SelectedItem as string; } }
  // Other Reader features use this value only with the saved ChatGPT connection.
  public string SelectedModel { get { return UsingApiKey?null:AnswerModelId; } }
  public string ModelRoutingDescription { get { return guide.ModelRoutingDescription(); } }
  public ChatGptPlanClient Connection { get { return client; } }
  private void UpdateProviderControls(){
    providerSessionEpoch++;claudeKey.Clear();
    bool claude=UsingClaude,gemini=UsingGemini,api=UsingApiKey,italian=AppLocale.Language=="it-IT";connect.Visible=!api;claudeKey.Visible=api;refresh.Text=italian?(claude?"Carica i modelli Claude":gemini?"Carica i modelli Gemini":"Aggiorna i modelli ChatGPT"):(claude?Loc.T("Load Claude models"):gemini?Loc.T("Load Gemini models"):Loc.T("Refresh ChatGPT models"));
    claudeKey.AccessibleName=italian?(gemini?"Chiave API Google AI Studio per Gemini, solo per questa sessione":"Chiave API Claude Console, solo per questa sessione"):(gemini?Loc.T("Google AI Studio API key for Gemini, this session only"):Loc.T("Claude Console API key for written questions, this session only"));
    claudeKey.AccessibleDescription=italian?"Inserisci la chiave API per il servizio scelto. Il sito e l'API sono separati. La chiave viene cancellata quando chiudi questa conversazione.":Loc.T("Enter the selected provider's API key. Website subscriptions are separate. The key is cleared when this chat closes.");
    models.AccessibleName=italian?(claude?"Modello di risposta Claude":gemini?"Modello di risposta Gemini":"Modello di risposta ChatGPT"):(claude?Loc.T("Claude answer model"):gemini?Loc.T("Gemini answer model"):Loc.T("ChatGPT answer model"));models.Items.Clear();if(gemini){models.Items.Add(GeminiAiClient.SuggestedModel);models.SelectedIndex=0;}
    string name=claude?"Claude":gemini?"Gemini":"ChatGPT";AccessibleName=italian?"Domande scritte a "+name+" e insegnante AI":(claude?Loc.T("Written Claude questions and AI teacher"):gemini?Loc.T("Written Gemini questions and AI teacher"):Loc.T("Written ChatGPT questions and AI teacher"));chatPage.Text=italian?"Domande scritte a "+name:(claude?Loc.T("Written Claude questions"):gemini?Loc.T("Written Gemini questions"):Loc.T("Written ChatGPT questions"));speechButtons.Controls[0].Text=italian?"Disattiva la lettura delle risposte di "+name:(claude?Loc.T("Silence Claude speech"):gemini?Loc.T("Silence Gemini speech"):Loc.T("Silence ChatGPT speech"));speechButtons.Controls[1].Text=italian?"Riattiva la lettura delle risposte di "+name:(claude?Loc.T("Resume Claude speech"):gemini?Loc.T("Resume Gemini speech"):Loc.T("Resume ChatGPT speech"));
    connection.Text=italian?(claude?"Claude richiede una chiave API Console separata per questa sessione. Il sito Claude non collega l'app.":gemini?"Gemini richiede una chiave API Google AI Studio per questa sessione. Il sito Gemini non collega l'app.":client.IsConnected?"Account ChatGPT collegato. Aggiorna i modelli ChatGPT.":"ChatGPT non è collegato. Premi F4 per collegarlo."):(claude?Loc.T("Claude uses a separate Console API key. Enter it for this session, then choose Load Claude models. Claude website sign-in does not connect this app."):gemini?Loc.T("Gemini uses a Google AI Studio API key for this session. Enter it, then ask or choose Load Gemini models. Gemini website sign-in does not connect this app."):client.IsConnected?Loc.T("ChatGPT account connected. Choose Refresh ChatGPT models."):Loc.T("ChatGPT is not connected. Press F4 to connect for questions and repair."));
    guide.SetWrittenProviderName(name);guide.RefreshModelRouting();
    var changed=ConversationTabChanged;if(changed!=null)changed(WrittenChatSelected);
   }
  public async Task ConnectAsync(){connection.Visible=true;if(loading || disposed || IsDisposed || Disposing)return;if(UsingApiKey)answerProvider.SelectedIndex=0;loading=true;connect.Enabled=false;Loc.SetText(connection,"Complete SpeakTab's ChatGPT account sign-in in your browser for written questions and in-app repair.");try{await client.SignInAsync(lifetime.Token);loading=false;await LoadModelsAsync();}catch(Exception ex){if(!disposed && !IsDisposed && !Disposing)connection.Text=Loc.T("Written ChatGPT connection: ")+ex.Message;}finally{loading=false;if(!disposed && !IsDisposed && !Disposing)connect.Enabled=true;}}
  private async Task LoadModelsAsync(){
    if(loading || disposed || IsDisposed || Disposing)return;
    bool claude=UsingClaude,gemini=UsingGemini,api=UsingApiKey;
    if(api && String.IsNullOrWhiteSpace(claudeKey.Text)){connection.Text=gemini?Loc.T("Enter a Google AI Studio API key, then choose Load Gemini models."):Loc.T("Enter a Claude Console API key, then choose Load Claude models.");claudeKey.Focus();return;}
    if(!api && !client.IsConnected){Loc.SetText(connection,"Press F4 to connect written ChatGPT questions first.");return;}
    int epoch=providerSessionEpoch;
    loading=true;try{
     connection.Text=claude?Loc.T("Loading Claude models…"):gemini?Loc.T("Loading Gemini models…"):Loc.T("Loading written ChatGPT models…");string previousModel=AnswerModelId;
     if(api){var available=claude?await ClaudeAiClient.ListModelsAsync(claudeKey.Text,lifetime.Token):await GeminiAiClient.ListModelsAsync(claudeKey.Text,lifetime.Token);if(disposed || IsDisposed || Disposing || claude!=UsingClaude || gemini!=UsingGemini || epoch!=providerSessionEpoch)return;models.Items.Clear();foreach(string item in available)models.Items.Add(item);}
     else{var available=await client.ListModelsAsync(lifetime.Token);if(disposed || IsDisposed || Disposing || api!=UsingApiKey || epoch!=providerSessionEpoch)return;models.Items.Clear();foreach(var item in available)models.Items.Add(item);}
     if(models.Items.Count>0){models.SelectedIndex=0;for(int i=0;i<models.Items.Count;i++){var item=models.Items[i] as ChatGptPlanModel;string id=item!=null?item.Slug:models.Items[i] as string;if(id==previousModel){models.SelectedIndex=i;break;}}}
     connection.Text=api?(models.Items.Count>0?WrittenServiceName+Loc.T(" API key accepted for this session. Choose a model and ask a question."):WrittenServiceName+Loc.T(" returned no available models for this key.")):(models.Items.Count>0?Loc.T("Written ChatGPT connected: ")+client.AccountEmail:Loc.T("Connected, but no models returned. Refresh models or reconnect."));
    }catch(Exception ex){if(!disposed && !IsDisposed && !Disposing && epoch==providerSessionEpoch)connection.Text=(claude?"Claude":gemini?"Gemini":"Written ChatGPT")+": "+ex.Message;}finally{loading=false;}
   }
  public Task RefreshModelsAsync(){conversations.SelectedTab=chatPage;return LoadModelsAsync();}
  private async Task<string> AskAsync(string question,bool suggestions,string history,CancellationToken token){
   bool claude=UsingClaude,gemini=UsingGemini,api=UsingApiKey;
   if(api && String.IsNullOrWhiteSpace(claudeKey.Text))throw new InvalidOperationException(gemini?"Enter a Google AI Studio API key before sending a question.":"Enter a Claude Console API key and load Claude models before sending a question.");
   if(!api && !client.IsConnected)throw new InvalidOperationException("Press F4 to connect written ChatGPT before sending a question.");
   if(models.Items.Count==0)await LoadModelsAsync();
   if(claude!=UsingClaude || gemini!=UsingGemini)throw new InvalidOperationException("Answer service changed. Send the question again with the selected service.");
   string model=AnswerModelId;if(String.IsNullOrWhiteSpace(model))throw new InvalidOperationException(claude?"Choose a Claude model after loading models.":gemini?"Choose a Gemini model.":"Choose a ChatGPT model, or connect with F4.");
   string prompt=SpeakTabAppGuide.WrittenMusicTeachingInstructions+
       "\nSupplied reading and current app help (source data):\n"+context(question,suggestions);
   prompt+="\nCURRENT QUESTION TO ANSWER NOW:\n"+question.Trim();
   string sessionKey=api?claudeKey.Text:null;
   return claude?await ClaudeAiClient.AskAsync(sessionKey,model,prompt,token):gemini?await GeminiAiClient.AskAsync(sessionKey,model,prompt,token):await client.AskWrittenQuestionAsync(model,prompt,token);
  }
  public bool RegularSpeechMuted { get { return guide.SpeechMuted; } }
  public string SetSpokenRepliesMuted(bool muted){guide.SetSpeechMuted(muted,false);var changed=SpeechMuteChanged;if(changed!=null)changed(muted);string name=WrittenServiceName;return muted?name+" speech silenced. AI teacher, music and microphone unchanged.":name+" speech resumed for enabled read-aloud. AI teacher, music and microphone unchanged.";}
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
  public void CloseChat(){StopConversation();providerSessionEpoch++;claudeKey.Clear();if(UsingApiKey){models.Items.Clear();connection.Text=WrittenServiceName+" API key cleared. Enter a new key to ask another question.";}}
  public void FocusQuestion(){focusingWrittenQuestion=true;try{conversations.SelectedTab=chatPage;guide.FocusQuestion();}finally{focusingWrittenQuestion=false;}}
  public async Task<bool> HandleShortcutAsync(Keys keys){
   if(keys==(Keys.Control|Keys.Alt|Keys.R)||keys==(Keys.Control|Keys.Alt|Keys.W))return false;
   if(keys==Keys.F12){TogglePlaybackAnnouncements();return true;}
   if(keys==(Keys.Control|Keys.Alt|Keys.S)){conversations.SelectedTab=chatPage;return await guide.HandleShortcutAsync(keys);}
   if(keys==Keys.F8){guide.StopConversation();conversations.SelectedTab=teacherPage;teacherGuide.SetConnectionStatus(await teacherGuide.ReaderTeacherCommandAsync("start teacher"));return true;}
   if(keys==Keys.F9){teacherGuide.StopConversation();return true;}
   if(keys==Keys.F5){FocusQuestion();return true;}
   if(keys==(Keys.Control|Keys.Alt|Keys.J)){conversations.SelectedTab=chatPage;answerProvider.Focus();return true;}
   if(keys==(Keys.Control|Keys.Alt|Keys.V) || keys==(Keys.Control|Keys.Alt|Keys.K) || keys==(Keys.Control|Keys.Alt|Keys.F) || keys==(Keys.Control|Keys.Shift|Keys.K))conversations.SelectedTab=teacherPage;
   if(keys==Keys.F6){conversations.SelectedTab=chatPage;return await guide.HandleShortcutAsync(keys);}
   if(keys==(Keys.Control|Keys.Alt|Keys.M)||keys==Keys.F4||keys==(Keys.Control|Keys.Alt|Keys.C))conversations.SelectedTab=chatPage;
if(keys==(Keys.Control|Keys.D2)){var action=ReturnToReading;if(action!=null)action();return true;}if(keys==(Keys.Control|Keys.Alt|Keys.M)){models.Visible=true;models.Focus();return true;}if(keys==(Keys.Control|Keys.Alt|Keys.C)){connection.Visible=true;connection.Focus();guide.SetConnectionStatus(connection.Text);await guide.HandleShortcutAsync(Keys.Control|Keys.Alt|Keys.I);return true;}if(keys==Keys.F4){await ConnectAsync();return true;}return await (conversations.SelectedTab==teacherPage?teacherGuide:guide).HandleShortcutAsync(keys);}
  protected override bool ProcessCmdKey(ref Message msg,Keys keyData){if(keyData==(Keys.Control|Keys.Alt|Keys.J)){conversations.SelectedTab=chatPage;answerProvider.Focus();return true;}if(keyData==Keys.F12){TogglePlaybackAnnouncements();return true;}if(keyData==Keys.Escape&&ReturnToReading!=null){CloseChat();ReturnToReading();return true;}if(keyData==(Keys.Control|Keys.D2)&&ReturnToReading!=null){ReturnToReading();return true;}return base.ProcessCmdKey(ref msg,keyData);}
  protected override void Dispose(bool disposing){if(disposing && !disposed){disposed=true;guide.Shutdown();teacherGuide.Shutdown();lifetime.Cancel();claudeKey.Clear();guide.Dispose();teacherGuide.Dispose();lifetime.Dispose();}base.Dispose(disposing);}
 }
}
