package org.speaktab.practice;
import java.io.*;import java.util.*;import org.json.*;
/** Uses the user's explicitly selected plan or API connection, never a fallback. */
public final class RepairClient {
 public static final class Connection {public final String secret,model,route;public Connection(String secret,String model,String route){this.secret=secret;this.model=model;this.route=route;}}
 private final ChatGPTClient client;
 public RepairClient(OnlineConnection.Opener opener){client=new ChatGPTClient(opener);client.begin();}
 RepairClient(ChatGPTClient.Transport transport){client=new ChatGPTClient(transport);client.begin();}
 public void cancel(){client.cancel();}
 public static JSONObject request(String model,byte[] file,String filename,String prompt,String instructions,boolean discussion)throws Exception{
  if(file.length>12*1024*1024)throw new IOException("This repair attachment exceeds12 MB. Keep it and use the prepared website route or a smaller source.");
  JSONArray content=new JSONArray();content.put(new JSONObject().put("type","input_file").put("filename",filename).put("file_data","data:application/pdf;base64,"+Base64.getEncoder().encodeToString(file)));
  if(!filename.toLowerCase(Locale.ROOT).endsWith(".pdf"))content.getJSONObject(0).put("file_data","data:application/xml;base64,"+Base64.getEncoder().encodeToString(file));
  content.put(new JSONObject().put("type","input_text").put("text",prompt));
  return new JSONObject().put("model",model).put("input",new JSONArray().put(new JSONObject().put("role","user").put("content",content))).put("instructions",instructions).put("store",false).put("stream",true).put("max_output_tokens",discussion?8192:32768);
 }
 public String send(Connection connection,byte[] file,String filename,String prompt,boolean discussion)throws Exception{
  if(!connection.route.equals("ChatGPT")&&!connection.route.equals("API"))throw new IOException("Choose a saved ChatGPT plan or API connection explicitly.");
  try{JSONObject body=request(connection.model,file,filename,prompt,discussion?RepairPolicy.DISCUSSION:RepairPolicy.instructions(),discussion);if(connection.route.equals("ChatGPT"))body.remove("max_output_tokens");return client.sendRepairTask(connection.secret,body,partial->{});}catch(ChatGPTClient.Failure e){throw new IOException(e.details());}
 }
}
