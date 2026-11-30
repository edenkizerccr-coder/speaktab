package org.speaktab.practice;

import java.io.IOException;
import java.util.*;
import org.json.*;

/** Only designated user-visible answer/refusal text; reasoning and tool arguments are never answers. */
public final class ResponseText {
 private ResponseText(){}
 private static String part(JSONObject value){String type=value.optString("type");return type.equals("output_text")?value.optString("text"):type.equals("refusal")?value.optString("refusal"):"";}
 private static boolean assistant(JSONObject item){return item.optString("type").equals("message")&&item.optString("role","assistant").equals("assistant");}
 public static String extract(JSONObject response){
  StringBuilder result=new StringBuilder();JSONArray output=response.optJSONArray("output");
  if(output!=null)for(int i=0;i<output.length();i++){JSONObject item=output.optJSONObject(i);if(item==null||!assistant(item))continue;JSONArray content=item.optJSONArray("content");if(content==null)continue;for(int j=0;j<content.length();j++){JSONObject p=content.optJSONObject(j);if(p==null)continue;String text=part(p);if(!text.trim().isEmpty()){if(result.length()>0)result.append("\n\n");result.append(text);}}}
  return result.toString();
 }
 public static String finish(JSONObject response,String streamed)throws Exception{
  String text=extract(response),status=response.optString("status");
  if(!status.equals("completed")){String partial=text.trim().isEmpty()?streamed:text;throw new IOException("The answer did not complete ("+safe(status)+"). It was not treated as a finished reply."+(partial.trim().isEmpty()?"":"\n\nPartial answer:\n"+partial));}
  if(!text.trim().isEmpty())return text;
  if(!streamed.trim().isEmpty())return streamed;
  throw new IOException("OpenAI completed the request without a readable text answer. No automatic retry was sent. "+summary(response));
 }
 private static String safe(String text){
  if(Arrays.asList("completed","incomplete","failed","in_progress","queued","cancelled","message","reasoning","output_text","refusal","input_text","function_call","function_call_output","custom_tool_call","web_search_call","file_search_call","code_interpreter_call","image_generation_call","computer_call","local_shell_call","shell_call","apply_patch_call","mcp_call","mcp_list_tools","mcp_approval_request","compaction","error").contains(text))return text;
  return text.matches("response\\.(created|in_progress|completed|failed|incomplete|(output_text|refusal|content_part|output_item|reasoning_summary_text|function_call_arguments)\\.(added|delta|done))")?text:"unknown";
 }
 public static String summary(JSONObject response){
  LinkedHashSet<String> items=new LinkedHashSet<>(),parts=new LinkedHashSet<>();JSONArray output=response.optJSONArray("output");
  if(output!=null)for(int i=0;i<output.length();i++){JSONObject item=output.optJSONObject(i);if(item==null)continue;items.add(safe(item.optString("type")));JSONArray content=item.optJSONArray("content");if(content!=null)for(int j=0;j<content.length();j++){JSONObject p=content.optJSONObject(j);if(p!=null)parts.add(safe(p.optString("type")));}}
  return "Response status: "+safe(response.optString("status"))+". Output types: "+(items.isEmpty()?"none":String.join(", ",items))+". Content types: "+(parts.isEmpty()?"none":String.join(", ",parts))+".";
 }
 public static final class Stream {
  private final TreeMap<Integer,TreeMap<Integer,StringBuilder>> messages=new TreeMap<>();
  private final LinkedHashSet<String> events=new LinkedHashSet<>();
  private StringBuilder at(int output,int content){return messages.computeIfAbsent(output,k->new TreeMap<>()).computeIfAbsent(content,k->new StringBuilder());}
  private void put(int output,int content,String text,boolean append){StringBuilder b=at(output,content);if(!append){if(text.trim().isEmpty()&&b.length()>0)return;b.setLength(0);}b.append(text);}
  public boolean accept(JSONObject event,String type){
   if(events.size()<24)events.add(safe(type));int output=event.optInt("output_index",0),content=event.optInt("content_index",0);
   if(type.equals("response.output_text.delta")||type.equals("response.refusal.delta")){put(output,content,event.optString("delta"),true);return true;}
   if(type.equals("response.output_text.done")||type.equals("response.refusal.done")){String field=type.equals("response.refusal.done")?"refusal":"text";if(event.has(field)){put(output,content,event.optString(field),false);return true;}return false;}
   if(type.equals("response.content_part.done")||type.equals("response.content_part.added")){JSONObject value=event.optJSONObject("part");if(value!=null){String text=part(value);if(!text.isEmpty()){put(output,content,text,false);return true;}}return false;}
   if(type.equals("response.output_item.done")||type.equals("response.output_item.added")){JSONObject item=event.optJSONObject("item");if(item==null||!assistant(item))return false;JSONArray values=item.optJSONArray("content");boolean changed=false;if(values!=null)for(int i=0;i<values.length();i++){JSONObject value=values.optJSONObject(i);if(value==null)continue;String text=part(value);if(!text.isEmpty()){put(output,i,text,false);changed=true;}}return changed;}
   return false;
  }
  public String text(){StringBuilder result=new StringBuilder();for(TreeMap<Integer,StringBuilder> message:messages.values())for(StringBuilder part:message.values())if(!part.toString().trim().isEmpty()){if(result.length()>0)result.append("\n\n");result.append(part);}return result.toString();}
  public String summary(){return "Stream event types: "+(events.isEmpty()?"none":String.join(", ",events))+". Received answer characters: "+text().length()+".";}
 }
}
