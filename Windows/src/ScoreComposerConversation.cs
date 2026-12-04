using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace AccessibleGuitarTabReader {
public sealed partial class ScoreComposerForm {
    readonly TextBox composerConversation=new TextBox(),composerReply=new TextBox();
    readonly Button sendComposerReply=new Button();string composerQuestion="";int latestComposerReply;
    void BuildComposerConversation(TabPage page){
        var layout=Column(page);
        layout.Controls.Add(new Label{Text="ChatGPT conversation. F6 reads the latest reply or question; use Ctrl+Home to read from the beginning. F5 focuses your answer to a question. Enter in Your reply to ChatGPT sends it; Shift+Enter inserts a new line. Proposed music still needs Review changes and Apply.",AutoSize=true,Dock=DockStyle.Fill});
        var setup=Flow();layout.Controls.Add(setup);Button(setup,"Connect or load ChatGPT models (F4)",async()=>await ConnectModelsAsync());Button(setup,"Load available models",async()=>await ModelsAsync());setup.Controls.Add(Label("ChatGPT model"));model.Width=230;model.DropDownStyle=ComboBoxStyle.DropDownList;model.AccessibleName="ChatGPT model for score interpretation";setup.Controls.Add(model);
        composerConversation.Multiline=true;composerConversation.ReadOnly=true;composerConversation.ScrollBars=ScrollBars.Vertical;composerConversation.Dock=DockStyle.Fill;composerConversation.AccessibleName="ChatGPT composition replies and questions";layout.Controls.Add(composerConversation);
        layout.Controls.Add(Label("Your reply to ChatGPT (F5; Enter sends)"));composerReply.Multiline=true;composerReply.AcceptsReturn=true;composerReply.ScrollBars=ScrollBars.Vertical;composerReply.Dock=DockStyle.Fill;composerReply.MaxLength=20000;composerReply.AccessibleName="Your reply to ChatGPT";composerReply.TextChanged+=delegate{if(!refreshing)dirty=true;};layout.Controls.Add(composerReply);
        var buttons=Flow();layout.Controls.Add(buttons);sendComposerReply.Text="Send reply to ChatGPT (Enter in reply box)";sendComposerReply.AccessibleName=sendComposerReply.Text;sendComposerReply.AutoSize=true;sendComposerReply.Click+=async delegate{await InterpretComposerAsync(true);};buttons.Controls.Add(sendComposerReply);Button(buttons,"Read ChatGPT reply (F6)",ReadComposerReply);Button(buttons,"Answer ChatGPT (F5)",AnswerComposerQuestion);Button(buttons,"Start a new composition request",()=>{ResetComposerConversation();dirty=true;tabs.SelectedIndex=1;request.Focus();status.Text=Loc.T("Conversation cleared. Your original description and applied score are kept. Edit the description and choose Interpret with ChatGPT.");});
        layout.RowStyles.Clear();layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,70));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,30));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
    }
    void EnsureComposerConversationVisible(){if(!tabs.TabPages.Contains(composerConversationPage))tabs.TabPages.Add(composerConversationPage);}
    void FocusComposerChatOptions(){EnsureComposerConversationVisible();tabs.SelectedTab=composerConversationPage;model.Focus();}
    void ReadComposerReply(){if(composerConversation.TextLength==0&&!tabs.TabPages.Contains(composerConversationPage)){status.Text=Loc.T("No ChatGPT conversation is open. Enter notes directly, or choose Interpret with ChatGPT to start one.");request.Focus();return;}EnsureComposerConversationVisible();tabs.SelectedTab=composerConversationPage;composerConversation.Focus();composerConversation.Select(Math.Min(latestComposerReply,composerConversation.TextLength),0);composerConversation.ScrollToCaret();if(composerConversation.TextLength==0)status.Text=Loc.T("No composer reply yet. Describe your music on Enter music and choose Interpret with ChatGPT.");}
    void AnswerComposerQuestion(){if(composerQuestion.Length==0){tabs.SelectedIndex=1;request.Focus();status.Text=Loc.T("No ChatGPT question is waiting. Describe a new request and choose Interpret with ChatGPT.");return;}EnsureComposerConversationVisible();tabs.SelectedTab=composerConversationPage;composerReply.Focus();status.Text=Loc.T("Answer the ChatGPT question here. Enter sends your reply; Shift+Enter starts a new line. F6 reads the question again.");}
    void ResetComposerConversation(){composerQuestion="";clarificationContext="";composerConversation.Clear();composerReply.Clear();latestComposerReply=0;if(tabs.TabPages.Contains(composerConversationPage)){tabs.SelectedIndex=1;tabs.TabPages.Remove(composerConversationPage);}}
    void RestoreComposerConversation(ComposerWorkspace restored){
        composerConversation.Text=restored==null?"":restored.ChatConversation??"";composerReply.Text=restored==null?"":restored.ChatReply??"";composerQuestion=restored==null?"":restored.ChatQuestion??"";
        if(composerConversation.TextLength==0)composerConversation.Text=clarificationContext;
        if(composerQuestion.Length==0&&candidate==null){int at=clarificationContext.LastIndexOf("\r\nQuestion: ",StringComparison.Ordinal);if(at>=0)composerQuestion=clarificationContext.Substring(at+12);}
        latestComposerReply=Math.Max(0,composerConversation.Text.LastIndexOf("ChatGPT:\r\n",StringComparison.Ordinal));
        if(composerConversation.TextLength>0||composerQuestion.Length>0||composerReply.TextLength>0)EnsureComposerConversationVisible();else if(tabs.TabPages.Contains(composerConversationPage))tabs.TabPages.Remove(composerConversationPage);
    }
    void ShowComposerQuestion(string question){
        ScoreComposer.Require(question.Length<=20000,"The ChatGPT question is too long. Your score is unchanged.");composerQuestion=question;
        EnsureComposerConversationVisible();
        if(!clarificationContext.EndsWith("ChatGPT:\r\n"+question,StringComparison.Ordinal)){string next=(clarificationContext.Length==0?"Original composition request:\r\n"+request.Text:clarificationContext)+"\r\n\r\nChatGPT:\r\n"+question;ScoreComposer.Require(next.Length<=50000,"The composer conversation is full. Start a new composition request to continue.");clarificationContext=next;composerConversation.Text=next;}
        latestComposerReply=Math.Max(0,composerConversation.Text.LastIndexOf("ChatGPT:\r\n",StringComparison.Ordinal));dirty=true;ReadComposerReply();status.Text=Loc.T("ChatGPT has a question. F6 reads it; F5 focuses Your reply to ChatGPT. Enter in that box sends your reply. Your score is unchanged.");
    }
    async Task InterpretComposerAsync(bool answering){
        StopDictation();if(pending!=null)return;
        EnsureComposerConversationVisible();
        if(answering&&composerQuestion.Length==0){status.Text=Loc.T("No question is waiting. Describe your music on Enter music and choose Interpret with ChatGPT.");return;}
        if(answering&&String.IsNullOrWhiteSpace(composerReply.Text)){AnswerComposerQuestion();return;}
        try{
            if(model.SelectedItem==null&&InterpretationOverride==null)await ConnectModelsAsync();ScoreComposer.Require(model.SelectedItem!=null||InterpretationOverride!=null,"Load and choose an available ChatGPT model first. Direct entry needs no connection.");
            string user=answering?composerReply.Text:request.Text;ScoreComposer.Require(!String.IsNullOrWhiteSpace(user),"Describe the change first.");
            string original=ComposerJson.Write(score),description=request.Text,reply=composerReply.Text,history=clarificationContext,question=composerQuestion;
            string prompt=ComposerLanguage.Prompt(score,Context(),answering?"Answer to your latest composition question:\n"+user:user,answering?history:"");
            ClearProposal("");pending=new CancellationTokenSource(TimeSpan.FromMinutes(3));ai.Enabled=local.Enabled=sendComposerReply.Enabled=false;status.Text=answering?Loc.T("Sending your reply with the original request and earlier questions. Nothing is applied automatically."):Loc.T("Interpreting your request. Your score and request are sent to the selected ChatGPT model. Stop cancels; nothing is applied automatically.");
            var selected=model.SelectedItem as ChatGptPlanModel;string output=InterpretationOverride!=null?await InterpretationOverride(selected==null?"test":selected.Slug,prompt,pending.Token):await connection.ComposeScoreAsync(selected.Slug,prompt,pending.Token);
            if(closing)return;pending.Token.ThrowIfCancellationRequested();ScoreComposer.Require(original==ComposerJson.Write(score)&&description==request.Text&&reply==composerReply.Text&&history==clarificationContext&&question==composerQuestion,"The score, description or reply changed while interpreting. The response was discarded; send the current request again.");
            var proposal=ComposerLanguage.ReadResponse(output);if(String.IsNullOrWhiteSpace(proposal.Clarification)&&proposal.Actions.Count>0){var checkedScore=ScoreComposer.Apply(score,proposal);ComposerMusicXml.Export(checkedScore);}
            string response=String.IsNullOrWhiteSpace(proposal.Clarification)?proposal.Explanation:proposal.Clarification;string next=(answering?history+"\r\n\r\nYour reply:\r\n":"Original composition request:\r\n")+user+"\r\n\r\nChatGPT:\r\n"+response;
            ScoreComposer.Require(next.Length<=50000&&(proposal.Clarification??"").Length<=20000,"The composer conversation is full. Your answer is kept. Start a new composition request to continue.");
            ScoreComposer.Require(!String.IsNullOrWhiteSpace(response)||proposal.Actions.Count>0,"ChatGPT returned neither an explanation, question nor proposed edits. Your reply is kept.");
            clarificationContext=next;composerConversation.Text=next;latestComposerReply=Math.Max(0,next.LastIndexOf("ChatGPT:\r\n",StringComparison.Ordinal));composerQuestion="";composerReply.Clear();dirty=true;
            if(String.IsNullOrWhiteSpace(proposal.Clarification)&&proposal.Actions.Count==0){ReadComposerReply();status.Text=Loc.T("ChatGPT replied without proposing a score change. F6 reads the reply. Your applied score is unchanged.");}else {Preview(proposal);if(candidate!=null)candidateUsesDescription=true;}
        }catch(OperationCanceledException){if(!closing)status.Text=Loc.T("Interpretation cancelled. Your question and unsent reply are kept; the score is unchanged.");}
        catch(Exception e){if(!closing){ClearProposal("");status.Text=e.GetBaseException().Message;status.Focus();}}
        finally{if(pending!=null){pending.Dispose();pending=null;}if(!closing)ai.Enabled=local.Enabled=sendComposerReply.Enabled=true;}
    }
}
}
