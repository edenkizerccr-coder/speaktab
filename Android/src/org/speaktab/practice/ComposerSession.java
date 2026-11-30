package org.speaktab.practice;

import java.util.*;
import org.json.*;

/** Review/Apply and bounded Undo. No stage operation mutates the applied score. */
public final class ComposerSession {
 public ComposerScore score=new ComposerScore();public ComposerLanguage.Cursor cursor=new ComposerLanguage.Cursor();
 public String draft="",projectId=ComposerScore.id("project"),savedAt="";
 public JSONObject formDraft=new JSONObject();
 private ComposerLanguage.Change pending;private String pendingBase="";
 private final ArrayDeque<String> undo=new ArrayDeque<>(),redo=new ArrayDeque<>();
 private static final int HISTORY_CHARS=16000000;
 public interface Commit {void save(String workspace)throws Exception;}
 public boolean hasPending(){return pending!=null;}
 public void stage(ComposerLanguage.Change change)throws Exception{change.score.validate();ComposerScore frozen=change.score.copy();pendingBase=score.json().toString();pending=new ComposerLanguage.Change(frozen,change.cursor.copy(),change.explanation,change.consumesDraft,change.consumedForm);}
 public void discard(){pending=null;pendingBase="";}
 private static void push(ArrayDeque<String> stack,String state){stack.addLast(state);long total=0;for(String s:stack)total+=s.length();while(stack.size()>1&&(stack.size()>50||total>HISTORY_CHARS))total-=stack.removeFirst().length();}
 private ComposerSession next(ComposerScore next,ComposerLanguage.Cursor at,String description)throws Exception{ComposerSession s=new ComposerSession();s.projectId=projectId;s.savedAt=savedAt;s.score=next;s.cursor=at.copy();s.draft=description;s.formDraft=new JSONObject(formDraft.toString());s.repairCursor();return s;}
 public void apply()throws Exception{apply(workspace->{});}
 public void apply(Commit commit)throws Exception{ComposerScore.require(pending!=null,"Preview and review a change first.");ComposerScore.require(pendingBase.equals(score.json().toString()),"The score changed after preview. Create a fresh preview.");ComposerSession next=next(pending.score.copy(),pending.cursor,pending.consumesDraft?"":draft);if(!pending.consumedForm.isEmpty()){next.formDraft.remove(pending.consumedForm);if(next.formDraft.optString("kind").equals(pending.consumedForm))next.formDraft.put("kind","dashboard");}String previous=score.json().toString();commit.save(next.json().toString());push(undo,previous);redo.clear();score=next.score;cursor=next.cursor;draft=next.draft;formDraft=next.formDraft;discard();}
 public void undo()throws Exception{undo(workspace->{});}
 public void undo(Commit commit)throws Exception{ComposerScore.require(!undo.isEmpty(),"No applied change to undo in this session.");ComposerSession next=next(ComposerScore.read(undo.peekLast()),cursor,draft);String previous=score.json().toString();commit.save(next.json().toString());push(redo,previous);undo.removeLast();score=next.score;cursor=next.cursor;discard();}
 public void redo()throws Exception{redo(workspace->{});}
 public void redo(Commit commit)throws Exception{ComposerScore.require(!redo.isEmpty(),"No change to redo in this session.");ComposerSession next=next(ComposerScore.read(redo.peekLast()),cursor,draft);String previous=score.json().toString();commit.save(next.json().toString());push(undo,previous);redo.removeLast();score=next.score;cursor=next.cursor;discard();}
 public void repairCursor(){try{score.part(cursor.part);}catch(Exception e){cursor.part=score.parts.get(0).id;cursor.staff=1;}cursor.measure=Math.max(1,Math.min(score.measures+1,cursor.measure));try{long beat=ComposerScore.beatTicks(cursor.beat);if(beat<0||beat>=score.measureTicks(cursor.measure))cursor.beat="1";}catch(Exception e){cursor.beat="1";}if(cursor.measure>score.measures)cursor.beat="1";cursor.staff=Math.max(1,Math.min(score.part(cursor.part).grand()?2:1,cursor.staff));cursor.voice=Math.max(1,Math.min(4,cursor.voice));try{ComposerScore.duration(cursor.duration);}catch(Exception e){cursor.duration="quarter";}if(!cursor.selected.isEmpty())try{score.event(cursor.selected);}catch(Exception e){cursor.selected="";}}
 public String review()throws Exception{
  ComposerScore.require(pending!=null,"No proposed change is waiting for review.");ComposerScore after=pending.score;StringBuilder report=new StringBuilder(pending.explanation+"\n\nProposed changes. Your applied score is unchanged until Apply.\n");
  if(!score.title.equals(after.title)||score.numerator!=after.numerator||score.denominator!=after.denominator||score.tempo!=after.tempo||score.measures!=after.measures||score.keyFifths!=after.keyFifths||!score.mode.equals(after.mode))report.append("SCORE BEFORE: ").append(score.title).append(", ").append(score.numerator).append('/').append(score.denominator).append(", ").append(score.tempo).append(" BPM, ").append(score.measures).append(" measures, key ").append(score.keyFifths).append(' ').append(score.mode).append(".\nSCORE AFTER: ").append(after.title).append(", ").append(after.numerator).append('/').append(after.denominator).append(", ").append(after.tempo).append(" BPM, ").append(after.measures).append(" measures, key ").append(after.keyFifths).append(' ').append(after.mode).append(".\n");
  if(!score.measureSettings().equals(after.measureSettings()))report.append("MEASURE TIMING: ").append(after.measureSettings().isEmpty()?"No pickup or later time signature changes.":after.measureSettings()).append('\n');
  for(ComposerScore.Part p:after.parts){ComposerScore.Part old=null;try{old=score.part(p.id);}catch(Exception ignored){}if(old==null||!partText(old).equals(partText(p)))report.append(old==null?"ADD PART: ":"CHANGE PART: ").append(old==null?"":partText(old)+" -> ").append(partText(p)).append('\n');}
  for(ComposerScore.Part p:score.parts)try{after.part(p.id);}catch(Exception e){report.append("REMOVE PART: ").append(partText(p)).append('\n');}
  Map<String,ComposerScore.Event> old=new HashMap<>(),fresh=new HashMap<>();for(ComposerScore.Event e:score.events)old.put(e.id,e);for(ComposerScore.Event e:after.events)fresh.put(e.id,e);
  for(ComposerScore.Event e:score.ordered()){ComposerScore.Event next=fresh.get(e.id);if(next==null)report.append("REMOVE: ").append(score.describe(e)).append('\n');else if(!score.describe(e).equals(after.describe(next)))report.append("BEFORE: ").append(score.describe(e)).append("\nAFTER: ").append(after.describe(next)).append('\n');}
  for(ComposerScore.Event e:after.ordered())if(!old.containsKey(e.id))report.append("ADD: ").append(after.describe(e)).append('\n');
  for(ComposerExpression.Span x:score.spans){ComposerExpression.Span next=null;for(ComposerExpression.Span y:after.spans)if(y.id.equals(x.id))next=y;if(next==null)report.append("REMOVE EXPRESSION: ").append(ComposerExpression.describe(score,x)).append('\n');else if(!x.json().toString().equals(next.json().toString()))report.append("EXPRESSION BEFORE: ").append(ComposerExpression.describe(score,x)).append("\nEXPRESSION AFTER: ").append(ComposerExpression.describe(after,next)).append('\n');}for(ComposerExpression.Span x:after.spans){boolean existing=false;for(ComposerExpression.Span y:score.spans)existing|=y.id.equals(x.id);if(!existing)report.append("ADD EXPRESSION: ").append(ComposerExpression.describe(after,x)).append('\n');}
  report.append("\nNext entry: ").append(after.part(pending.cursor.part).name).append(", measure ").append(pending.cursor.measure).append(", beat ").append(pending.cursor.beat).append(".\nApply accepts all these changes. Cancel keeps your score and description. Undo is available after applying.");return report.toString();
 }
 private static String partText(ComposerScore.Part p){return p.name+", "+p.instrument+(p.tuning.length==0?"":", tuning "+String.join(" ",p.tuning)+", capo "+p.capo);}
 public JSONObject json()throws Exception{
  ComposerScore.require(draft.length()<=100000&&formDraft.toString().length()<=100000,"The unfinished description or entry is too large to save. Shorten it or export a text copy first.");
  return new JSONObject().put("workspaceVersion",1).put("projectId",projectId).put("score",score.json()).put("cursor",cursor.json()).put("draft",draft).put("savedAt",savedAt).put("formDraft",formDraft);
 }
 public static ComposerSession read(String text)throws Exception{
  ComposerScore.require(text!=null&&text.length()<=ComposerScore.MAX_CHARS,"This composer workspace is too large.");JSONObject o=new JSONObject(text);ComposerScore.fields(o,"workspaceVersion","projectId","score","cursor","draft","savedAt","formDraft");ComposerScore.require(ComposerScore.integer(o,"workspaceVersion")==1,"Unsupported composer workspace version.");ComposerSession s=new ComposerSession();s.projectId=o.getString("projectId");ComposerScore.require(s.projectId.matches("project[A-Za-z0-9]{1,80}"),"Invalid composer project identity.");s.score=ComposerScore.read(o.getJSONObject("score").toString());s.cursor=ComposerLanguage.Cursor.read(o.getJSONObject("cursor"));s.draft=o.optString("draft");ComposerScore.require(s.draft.length()<=100000,"The saved description is too large.");s.savedAt=o.optString("savedAt");if(o.has("formDraft")){JSONObject form=o.getJSONObject("formDraft");ComposerScore.require(form.length()<=30&&form.toString().length()<=100000,"The saved entry form is too large.");s.formDraft=new JSONObject(form.toString());}s.repairCursor();return s;
 }
}
