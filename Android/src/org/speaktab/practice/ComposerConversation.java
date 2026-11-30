package org.speaktab.practice;
import org.json.*;
/** Saved, bounded composition-only conversation; no operation applies music. */
public final class ComposerConversation {
 public static JSONObject state(ComposerSession session)throws Exception{JSONObject s=session.formDraft.optJSONObject("conversation");if(s==null){s=new JSONObject();session.formDraft.put("conversation",s);}return s;}
 public static String prompt(ComposerSession session,boolean answering)throws Exception{
  JSONObject s=state(session);String request=session.draft;
  if(answering){ComposerScore.require(!s.optString("question").isEmpty(),"No composition question is waiting.");ComposerScore.require(!s.optString("reply").trim().isEmpty(),"Enter your answer in Your reply to ChatGPT, then choose Send reply to ChatGPT.");request="Answer to your latest composition question:\n"+s.optString("reply")+"\nEARLIER COMPOSITION CONVERSATION:\n"+s.optString("history");}
  return ComposerLanguage.prompt(session.score,session.cursor,request);
 }
 public static boolean accept(ComposerSession session,ComposerLanguage.Cursor cursor,String answer,String sent,boolean answering)throws Exception{
  JSONObject response=ComposerLanguage.responseObject(answer);String question=response.optString("clarification");JSONArray actions=response.getJSONArray("actions");ComposerScore.require(question.isEmpty()||actions.length()==0,"The reply both asked a question and supplied edits. Nothing was applied.");ComposerScore.require(question.length()<=20000,"The composition question is too long. Your answer was kept.");
  ComposerLanguage.Change proposed=question.isEmpty()&&actions.length()>0?ComposerLanguage.response(session.score,cursor,answer):null;
  JSONObject before=state(session);String text=(answering?before.optString("history")+"\n\nYour reply:\n":"Original composition request:\n")+sent+"\n\nChatGPT:\n"+(question.isEmpty()?response.optString("explanation"):question);ComposerScore.require(text.length()<=50000,"The composition conversation is full. Your answer was kept. Start a new composition request to continue.");
  JSONObject next=new JSONObject().put("history",text).put("question",question).put("reply","");
  if(proposed!=null)session.stage(proposed);else session.discard();session.formDraft.put("conversation",next);return proposed!=null;
 }
}
