package org.speaktab.practice;

import java.io.*;
import java.net.URL;
import java.nio.charset.StandardCharsets;
import java.util.*;
import javax.net.ssl.HttpsURLConnection;
import org.json.*;

/** Documented ChatGPT-plan route: public Responses endpoint, no API-key fallback. */
public final class ChatGPTClient {
 public interface Transport {InputStream request(String path,String access,String body)throws Exception;}
 public interface Progress {void update(String text);}
 private final OnlineConnection.Opener opener;private final Transport transport;private volatile HttpsURLConnection active;private volatile boolean cancelled;private String requestId="";private int taskTimeout=120000;
 public ChatGPTClient(){this(OnlineConnection.DEFAULT);}
 public ChatGPTClient(OnlineConnection.Opener opener){this.opener=opener;transport=this::network;}
 ChatGPTClient(Transport transport){opener=OnlineConnection.DEFAULT;this.transport=transport;}
 public void begin(){cancelled=false;}
 public void cancel(){cancelled=true;HttpsURLConnection c=active;if(c!=null)c.disconnect();}
 private InputStream network(String path,String access,String body)throws Exception{
  if(cancelled)throw new IOException("ChatGPT request cancelled before sending.");
  if(!path.equals("models")&&!path.equals("responses"))throw new IOException("Unsupported ChatGPT endpoint.");
  final HttpsURLConnection c=OnlineConnection.open(opener,new URL("https://api.openai.com/v1/"+path),"ChatGPT answer connection");active=c;
  try{
   c.setInstanceFollowRedirects(false);c.setConnectTimeout(20000);c.setReadTimeout(taskTimeout);c.setRequestProperty("Authorization","Bearer "+access);c.setRequestProperty("Accept",body==null?"application/json":"text/event-stream");
   if(body!=null){byte[] bytes=body.getBytes(StandardCharsets.UTF_8);c.setRequestMethod("POST");c.setRequestProperty("Content-Type","application/json");c.setDoOutput(true);c.setFixedLengthStreamingMode(bytes.length);try(OutputStream out=c.getOutputStream()){out.write(bytes);}}
   int status=c.getResponseCode();requestId=c.getHeaderField("x-request-id");if(requestId==null)requestId="";if(cancelled)throw new IOException("ChatGPT request cancelled.");
   if(status<200||status>=300){String raw="";try(InputStream in=c.getErrorStream()){if(in!=null)raw=new String(ReadingImporter.readBounded(in,1024*1024),StandardCharsets.UTF_8);}throw Failure.http(status,raw,c.getHeaderField("x-request-id"));}
   return new FilterInputStream(c.getInputStream()){@Override public void close()throws IOException{try{super.close();}finally{c.disconnect();active=null;}}};
  }catch(Exception e){c.disconnect();active=null;throw OnlineConnection.explain(e,"ChatGPT answer connection","api.openai.com");}
 }
 public static final class Failure extends IOException {
  public final int status;public final String code,param,requestId;
  private Failure(int status,String code,String param,String requestId,String message){super(message);this.status=status;this.code=code;this.param=param;this.requestId=requestId;}
  static Failure http(int status,String raw,String requestId){String code="",param="";try{JSONObject o=new JSONObject(raw).optJSONObject("error");if(o!=null){code=o.optString("code");param=o.optString("param");}}catch(Exception ignored){}return new Failure(status,code,param,requestId==null?"":requestId,description(status,code));}
  static String description(int status,String code){
   if(code.equals("subscription_sharing_user_not_eligible"))return "ChatGPT plan use is unavailable for this account or workspace. Your connection was kept. Check permission in Connection; no API-key fallback was sent.";
   if(code.equals("subscription_sharing_usage_limit_exceeded")||status==429)return "A ChatGPT usage limit was reached. Check Manage usage; a limit may apply to this app or your plan. No automatic retry or API-key fallback was sent.";
   if(code.equals("subscription_sharing_unsupported_capability"))return "ChatGPT did not accept a feature in this request. No automatic retry or API-key fallback was sent.";
   if(status==401)return "ChatGPT did not accept this connection. Sign in again from Connection. No API-key fallback was sent.";
   if(status==403)return "ChatGPT plan use was not permitted for this request. Check your account and permissions. No API-key fallback was sent.";
   if(status>=500||code.equals("subscription_sharing_usage_unavailable")||code.equals("subscription_sharing_user_unavailable"))return "ChatGPT is temporarily unavailable. Your connection was kept. You can try again later; no automatic retry was sent.";
   return "ChatGPT could not finish the request"+(status>0?" (status "+status+")":"")+". No automatic retry or API-key fallback was sent.";
  }
  public String details(){return getMessage()+(code.matches("[A-Za-z0-9_]{1,150}")?"\nError: "+code:"")+(param.matches("[A-Za-z0-9_.]{1,100}")?"\nField: "+param:"")+(requestId.matches("[A-Za-z0-9_-]{1,200}")?"\nRequest reference: "+requestId:"");}
 }
 public static final class Model {
  public final String slug,name;Model(String slug,String name){this.slug=slug;this.name=name;}
 }
 static ArrayList<Model> catalog(String raw)throws Exception{
  JSONArray models=new JSONObject(raw).getJSONArray("models");ArrayList<Model> result=new ArrayList<>();Set<String> seen=new HashSet<>();
  for(int i=0;i<models.length();i++){JSONObject m=models.getJSONObject(i);String slug=m.optString("slug"),name=m.optString("display_name");if(m.optString("visibility").equals("list")&&!slug.isEmpty()&&seen.add(slug))result.add(new Model(slug,name.isEmpty()?slug:name));}return result;
 }
 public ArrayList<Model> models(String access)throws Exception{try(InputStream in=transport.request("models",access,null)){if(cancelled)throw new IOException("ChatGPT model loading cancelled.");return catalog(new String(ReadingImporter.readBounded(in,2*1024*1024),StandardCharsets.UTF_8));}}
 public static JSONObject request(String model,String input)throws Exception{
  return request(model,new JSONArray().put(new JSONObject().put("role","user").put("content",input)));
 }
 public static JSONObject request(String model,JSONArray input)throws Exception{
  if(model.trim().isEmpty())throw new IOException("Choose a ChatGPT model in Connection.");QuestionConversation.validate(input);
  return new JSONObject().put("model",model.trim()).put("input",input).put("instructions",QuestionPolicy.instructions()).put("store",false).put("stream",true);
 }
 public String ask(String access,String model,JSONArray input,Progress progress)throws Exception{
  if(cancelled)throw new IOException("ChatGPT request cancelled before sending.");try(InputStream in=transport.request("responses",access,request(model,input).toString())){return stream(in,progress);}
 }
 public String ask(String access,String model,String input,Progress progress)throws Exception{
  if(cancelled)throw new IOException("ChatGPT request cancelled before sending.");
  try(InputStream in=transport.request("responses",access,request(model,input).toString())){return stream(in,progress);}
 }
 public String askWithInstructions(String access,String model,String input,String instructions,Progress progress)throws Exception{
  if(cancelled)throw new IOException("ChatGPT request cancelled before sending.");if(instructions==null||instructions.isEmpty()||instructions.length()>16000)throw new IOException("Invalid task instructions.");
  try(InputStream in=transport.request("responses",access,request(model,input).put("instructions",instructions).toString())){return stream(in,progress);}
 }
 public String sendRepairTask(String access,JSONObject body,Progress progress)throws Exception{
  if(cancelled)throw new IOException("Repair request cancelled before sending.");
  if(body.optString("model").trim().isEmpty()||!body.has("input")||body.optString("instructions").length()>16000||body.toString().length()>24*1024*1024)throw new IOException("The repair request is empty or exceeds the local request limit. Nothing was shortened or sent.");
  taskTimeout=900000;try(InputStream in=transport.request("responses",access,body.toString())){return stream(in,progress);}finally{taskTimeout=120000;}
 }
 private String stream(InputStream in,Progress progress)throws Exception{
  Reader reader=new InputStreamReader(in,StandardCharsets.UTF_8);StringBuilder line=new StringBuilder(),data=new StringBuilder();ResponseText.Stream text=new ResponseText.Stream();int total=0;String event="";
  while(true){if(cancelled)throw new IOException("ChatGPT request cancelled. A request already received may count toward your plan usage.");int ch=reader.read();boolean eof=ch==-1;if(!eof&&++total>4*1024*1024)throw new IOException("ChatGPT reply exceeded the local display limit. It was not saved as complete.");
   if(!eof&&ch!='\n'){if(ch!='\r')line.append((char)ch);continue;}
   String l=line.toString();line.setLength(0);
   if(l.isEmpty()){
    if(data.length()>0){String raw=data.toString();data.setLength(0);if(raw.equals("[DONE]"))break;String answer=streamEvent(raw,event,text,progress);event="";if(answer!=null)return answer;}else event="";
   }else if(l.startsWith("data:")){if(data.length()>0)data.append('\n');data.append(l.substring(5).stripLeading());}
   else if(l.startsWith("event:"))event=l.substring(6).trim();
   if(eof){if(data.length()>0&&!data.toString().equals("[DONE]")){String answer=streamEvent(data.toString(),event,text,progress);if(answer!=null)return answer;}break;}
  }
  throw new IOException("The ChatGPT connection ended before a completed answer. No automatic retry was sent."+(text.text().isEmpty()?"":"\n\nPartial answer:\n"+text.text()));
 }
 private String streamEvent(String raw,String event,ResponseText.Stream text,Progress progress)throws Exception{
  JSONObject o=new JSONObject(raw);String type=o.optString("type",event);
  if(type.equals("response.completed")){
   JSONObject response=o.getJSONObject("response");
   try{return ResponseText.finish(response,text.text());}catch(IOException e){throw new IOException(e.getMessage()+"\n"+text.summary()+(requestId.matches("[A-Za-z0-9_-]{1,200}")?"\nRequest reference: "+requestId:""));}
  }
  if(type.equals("response.failed")||type.equals("response.incomplete")||type.equals("error")){
   JSONObject response=o.optJSONObject("response");JSONObject error=response==null?o.optJSONObject("error"):response.optJSONObject("error");if(error==null&&type.equals("error"))error=o;
   String code=error==null?"":error.optString("code"),param=error==null?"":error.optString("param");
   if(!code.isEmpty())throw new Failure(0,code,param,requestId,Failure.description(0,code));
   throw new IOException("The ChatGPT answer did not complete. It was not saved as a finished reply."+(text.text().isEmpty()?"":"\n\nPartial answer:\n"+text.text()));
  }
  if(text.accept(o,type)&&progress!=null)progress.update(text.text());return null;
 }
}
