package org.speaktab.practice;

import java.io.*;
import java.net.*;
import javax.net.ssl.HttpsURLConnection;
import java.nio.charset.StandardCharsets;
import java.util.*;
import org.json.*;

/** Personal device key only; no credential is compiled into the application. */
public final class OpenAIClient {
 public interface Transport { String request(String path,String key,String body)throws Exception; }
 private final OnlineConnection.Opener opener;private final Transport transport;private volatile HttpsURLConnection active;private volatile boolean cancelled;
 public OpenAIClient(){this(OnlineConnection.DEFAULT);}
 public OpenAIClient(OnlineConnection.Opener opener){this.opener=opener;transport=this::network;}
 OpenAIClient(Transport transport){opener=OnlineConnection.DEFAULT;this.transport=transport;}
 public void begin(){cancelled=false;}
 public void cancel(){cancelled=true;HttpsURLConnection c=active;if(c!=null)c.disconnect();}
 private String network(String path,String key,String body)throws Exception{
  if(cancelled)throw new IOException("Request cancelled before sending.");
  if(!path.equals("responses")&&!path.equals("models"))throw new IOException("Unsupported OpenAI endpoint.");
  HttpsURLConnection c=OnlineConnection.open(opener,new URL("https://api.openai.com/v1/"+path),"API connection");active=c;
  try{c.setInstanceFollowRedirects(false);c.setConnectTimeout(20000);c.setReadTimeout(120000);c.setRequestProperty("Authorization","Bearer "+key);c.setRequestProperty("Accept","application/json");
   if(body!=null){c.setRequestMethod("POST");c.setRequestProperty("Content-Type","application/json");c.setDoOutput(true);byte[] bytes=body.getBytes(StandardCharsets.UTF_8);c.setFixedLengthStreamingMode(bytes.length);try(OutputStream out=c.getOutputStream()){out.write(bytes);}}
   int status=c.getResponseCode();if(cancelled)throw new IOException("Request cancelled. A request already received by OpenAI may still incur usage.");
   if(status<200||status>=300){if(status==401)throw new IOException("OpenAI did not accept this API key. Check the key in API key settings under Connection.");if(status==429)throw new IOException("OpenAI reports a usage, credit or rate limit. Check your API account before trying again.");if(status==404)throw new IOException("The selected model was not available. Check your model selection.");throw new IOException("OpenAI request failed with status "+status+". No automatic retry was sent.");}
   try(InputStream in=c.getInputStream()){String result=new String(ReadingImporter.readBounded(in,2*1024*1024),StandardCharsets.UTF_8);if(cancelled)throw new IOException("Request cancelled.");return result;}
  }catch(Exception e){throw OnlineConnection.explain(e,"API connection","api.openai.com");}finally{active=null;c.disconnect();}
 }
 public static JSONObject request(String model,String input)throws Exception{
  if(model.trim().isEmpty())throw new IOException("Choose a model in connection settings.");if(input.length()>QuestionPolicy.MAX_INPUT_CHARS)throw new IOException("The whole piece and question are too long. Nothing was shortened or sent.");JSONObject o=new JSONObject();o.put("model",model.trim());o.put("input",input);o.put("instructions",QuestionPolicy.instructions());o.put("store",false);o.put("max_output_tokens",4096);return o;
 }
 public static JSONObject request(String model,JSONArray input)throws Exception{QuestionConversation.validate(input);return request(model,"").put("input",input);}
 public String ask(String key,String model,JSONArray input)throws Exception{if(cancelled)throw new IOException("Request cancelled before sending.");String raw=transport.request("responses",key,request(model,input).toString());if(cancelled)throw new IOException("Request cancelled.");return answer(raw);}
 public String ask(String key,String model,String input)throws Exception{if(cancelled)throw new IOException("Request cancelled before sending.");String raw=transport.request("responses",key,request(model,input).toString());if(cancelled)throw new IOException("Request cancelled.");return answer(raw);}
 public String askWithInstructions(String key,String model,String input,String instructions)throws Exception{if(cancelled)throw new IOException("Request cancelled before sending.");if(instructions==null||instructions.isEmpty()||instructions.length()>16000)throw new IOException("Invalid task instructions.");String raw=transport.request("responses",key,request(model,input).put("instructions",instructions).toString());if(cancelled)throw new IOException("Request cancelled.");return answer(raw);}
 public static String answer(String raw)throws Exception{
  return ResponseText.finish(new JSONObject(raw),"");
 }
 public ArrayList<String> models(String key)throws Exception{if(cancelled)throw new IOException("Request cancelled before sending.");JSONObject o=new JSONObject(transport.request("models",key,null));JSONArray list=o.getJSONArray("data");ArrayList<String> ids=new ArrayList<>();for(int i=0;i<list.length();i++){String id=list.getJSONObject(i).getString("id");if(id.startsWith("gpt-")&&!id.contains("audio")&&!id.contains("realtime")&&!id.contains("image")&&!id.contains("transcribe")&&!id.contains("tts"))ids.add(id);}Collections.sort(ids);return ids;}
}
