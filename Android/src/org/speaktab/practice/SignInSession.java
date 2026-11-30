package org.speaktab.practice;

import java.util.Map;
import java.util.concurrent.*;
import java.util.function.LongSupplier;

/** Owns browser sign-in independently of any Android Activity or screen. */
public final class SignInSession {
 public interface Store {
  void registered(String client)throws Exception;
  void connected(ChatGPTAuth.Account account)throws Exception;
  void pending(boolean value);
 }
 public static final class Status {
  public final long version;public final boolean running,success;public final String message;
  Status(long version,boolean running,boolean success,String message){this.version=version;this.running=running;this.success=success;this.message=message;}
 }
 private final ChatGPTAuth auth;private final Store store;private final Executor executor;private final LongSupplier clock;
 private ChatGPTAuth.Attempt attempt;private long version,deadline;private Status status=new Status(0,false,false,"");
 public SignInSession(ChatGPTAuth auth,Store store,Executor executor){this(auth,store,executor,()->System.nanoTime()/1000000);}
 SignInSession(ChatGPTAuth auth,Store store,Executor executor,LongSupplier clock){this.auth=auth;this.store=store;this.executor=executor;this.clock=clock;}
 public synchronized Status status(){return status;}
 public synchronized String start(String host,ChatGPTAuth.Account previous)throws Exception{
  if(attempt!=null)throw new java.io.IOException("A ChatGPT sign-in is already waiting for the browser. Return to that sign-in or cancel it first.");
  auth.begin();ChatGPTAuth.Attempt next=new ChatGPTAuth.Attempt(host,previous,previous!=null&&!previous.permitted());
  try{String url=next.authorizationUrl();long token=++version;attempt=next;deadline=clock.getAsLong()+8*60*1000;status=new Status(token,true,false,"Waiting for the browser to return permission to SpeakTab. Signing in on the website alone does not finish this step.");store.pending(true);executor.execute(()->finish(next,token));return url;}
  catch(Exception e){attempt=null;next.close();store.pending(false);throw e;}
 }
 private synchronized boolean phase(ChatGPTAuth.Attempt expected,long token,String message){if(attempt!=expected||version!=token)return false;status=new Status(token,true,false,message);return true;}
 private void finish(ChatGPTAuth.Attempt expected,long token){
  try{
   Map<String,String> callback=expected.awaitCallback();
   if(!phase(expected,token,"Browser permission received. Verifying and securely saving the ChatGPT connection."))return;
   // Keep an issued registration even if exchange fails, so the next attempt can reuse it.
   synchronized(this){if(attempt!=expected||version!=token)return;if(expected.previous==null||expected.previous.subject.isEmpty())store.registered(callback.get("client_id"));}
   ChatGPTAuth.Account account=auth.exchange(expected,callback);
   synchronized(this){if(attempt!=expected||version!=token)return;store.connected(account);attempt=null;store.pending(false);status=new Status(token,false,account.permitted(),account.permitted()?"ChatGPT connected. Plan permission is enabled. You can send your question.":"ChatGPT identity connected, but plan permission was not granted. Choose Continue with ChatGPT and allow plan usage.");}
  }catch(Exception e){synchronized(this){if(attempt!=expected||version!=token)return;attempt=null;store.pending(false);String detail=e instanceof java.io.IOException?e.getMessage():"ChatGPT identity verification failed. Check the device date and try again.";status=new Status(token,false,false,"ChatGPT did not connect. "+detail+" Your question and existing connection were kept.");}}
  finally{expected.close();}
 }
 public synchronized void cancel(){fail("ChatGPT sign-in cancelled. Your question and existing connection were kept.");}
 public synchronized void checkTimeout(){if(attempt!=null&&clock.getAsLong()>=deadline)fail("ChatGPT sign-in timed out before the connection was saved. Your question and existing connection were kept. Continue with ChatGPT to try again.");}
 public synchronized void fail(String message){ChatGPTAuth.Attempt old=attempt;if(old==null)return;attempt=null;auth.cancel();old.close();store.pending(false);status=new Status(++version,false,false,message);}
}
