package org.speaktab.practice;

import java.io.IOException;
import java.util.*;
import org.json.*;

/** In-memory, explicitly resettable history. A completed reply alone becomes a turn. */
public final class QuestionConversation {
 private String key="";private long generation;private final ArrayList<String[]> turns=new ArrayList<>();
 public static final class Pending {
  public final String question;public final JSONArray input;private final String key;private final long generation;
  private Pending(String key,long generation,String question,JSONArray input){this.key=key;this.generation=generation;this.question=question;this.input=input;}
 }
 public synchronized void bind(String next){if(!key.equals(next)){key=next;clear();}}
 public synchronized void clear(){generation++;turns.clear();}
 public synchronized int size(){return turns.size();}
 public synchronized Pending prepare(String next,String question,String fullContext)throws Exception{
  bind(next);JSONArray input=new JSONArray();long count=fullContext.length();
  for(String[] turn:turns){count+=turn[0].length()+turn[1].length();input.put(message("user",turn[0])).put(message("assistant",turn[1]));}
  if(count>QuestionPolicy.MAX_INPUT_CHARS)throw new IOException("The whole piece and conversation exceed this app's request limit. Nothing was shortened or sent. Start a new conversation to clear earlier answers; the whole open piece will still be included.");
  input.put(message("user",fullContext));return new Pending(key,generation,question,input);
 }
 public synchronized boolean complete(Pending pending,String answer){
  if(!pending.key.equals(key)||pending.generation!=generation||answer==null||answer.trim().isEmpty())return false;
  turns.add(new String[]{pending.question,answer});return true;
 }
 private static JSONObject message(String role,String text)throws Exception{return new JSONObject().put("role",role).put("content",text);}
 public static void validate(JSONArray input)throws Exception{
  long count=0;if(input.length()==0)throw new IOException("The question is empty.");
  for(int i=0;i<input.length();i++){JSONObject item=input.getJSONObject(i);String role=item.getString("role");if(!role.equals("user")&&!role.equals("assistant"))throw new IOException("Unsupported conversation message.");count+=item.getString("content").length();}
  if(count>QuestionPolicy.MAX_INPUT_CHARS)throw new IOException("The whole piece and conversation are too long. Nothing was shortened or sent.");
 }
}
