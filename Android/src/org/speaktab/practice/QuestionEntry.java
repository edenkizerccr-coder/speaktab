package org.speaktab.practice;
import java.io.IOException;
/** Direct user-selected sending; no review step and no billing-route fallback. */
public final class QuestionEntry {
 public static final String CHATGPT="chatgpt",API="api";
 public static final class Draft {public final String route,question,request;Draft(String route,String question,String request){this.route=route;this.question=question;this.request=request;}}
 public static Draft prepare(String route,Reading reading,String question,int scope,String first,String last)throws Exception{
  if(!route.equals(CHATGPT)&&!route.equals(API))throw new IOException("Choose ChatGPT plan or API key in Connection.");
  if(question.trim().isEmpty())throw new IOException("Enter a question first.");
  String q=question.trim();return new Draft(route,q,QuestionContext.build(reading,q,scope,first,last));
 }
 public static boolean enter(boolean hasText,boolean keyEvent,boolean down,int repeats,boolean modified,boolean enterOrSend){return hasText&&enterOrSend&&!modified&&(!keyEvent||down&&repeats==0);}
}
