package org.speaktab.practice;

import android.app.*;
import android.content.Intent;
import android.content.pm.ServiceInfo;
import android.net.Uri;
import android.os.*;

/** Keeps only the user-started loopback OAuth handoff active while its browser is visible. */
public final class ChatGPTSignInService extends Service {
 private static final String CHANNEL="speaktab-chatgpt-signin",CANCEL="org.speaktab.practice.CANCEL_SIGN_IN";
 private static final int NOTICE=71;
 private final Handler handler=new Handler(Looper.getMainLooper());
 private SignInSession session;private long version;private String shown="";private boolean foreground;
 private final Runnable poll=this::check;
 @Override public void onCreate(){super.onCreate();
  session=MainActivity.currentSignInSession();if(session==null||!session.status().running){stopSelf();return;}version=session.status().version;
  try{NotificationManager manager=getSystemService(NotificationManager.class);manager.createNotificationChannel(new NotificationChannel(CHANNEL,"ChatGPT sign-in",NotificationManager.IMPORTANCE_LOW));
   startForeground(NOTICE,notification("Completing your ChatGPT sign-in. Return to SpeakTab for its status."),ServiceInfo.FOREGROUND_SERVICE_TYPE_SPECIAL_USE);foreground=true;
  }catch(Exception e){session.fail("Android could not keep ChatGPT sign-in active while the browser is open. Return to SpeakTab and try again.");stopSelf();}
 }
 @Override public int onStartCommand(Intent intent,int flags,int startId){
  if(intent!=null&&CANCEL.equals(intent.getAction())){if(session!=null&&session.status().version==version)session.cancel();stopSelf();return START_NOT_STICKY;}
  if(!foreground){stopSelf();return START_NOT_STICKY;}SignInSession current=MainActivity.currentSignInSession();if(current!=null&&current.status().running){session=current;version=current.status().version;}check();return START_NOT_STICKY;
 }
 private Notification notification(String message){
  Intent open=new Intent(this,MainActivity.class).setAction(Intent.ACTION_VIEW).setData(Uri.parse("speaktab-brailletrial://signin-return")).addFlags(Intent.FLAG_ACTIVITY_CLEAR_TOP|Intent.FLAG_ACTIVITY_SINGLE_TOP);
  PendingIntent back=PendingIntent.getActivity(this,NOTICE,open,PendingIntent.FLAG_UPDATE_CURRENT|PendingIntent.FLAG_IMMUTABLE);
  PendingIntent cancel=PendingIntent.getService(this,NOTICE,new Intent(this,ChatGPTSignInService.class).setAction(CANCEL),PendingIntent.FLAG_UPDATE_CURRENT|PendingIntent.FLAG_IMMUTABLE);
  return new Notification.Builder(this,CHANNEL).setSmallIcon(android.R.drawable.ic_lock_lock).setContentTitle("SpeakTab ChatGPT sign-in").setContentText(message).setStyle(new Notification.BigTextStyle().bigText(message)).setContentIntent(back).setOngoing(true).setOnlyAlertOnce(true).setVisibility(Notification.VISIBILITY_PRIVATE).addAction(new Notification.Action.Builder(null,"Cancel sign-in",cancel).build()).build();
 }
 private void check(){
  handler.removeCallbacks(poll);if(session==null){stopSelf();return;}session.checkTimeout();SignInSession.Status state=session.status();
  if(!state.running||state.version!=version){stopSelf();return;}
  if(!shown.equals(state.message)){shown=state.message;try{getSystemService(NotificationManager.class).notify(NOTICE,notification(shown));}catch(SecurityException ignored){/* Foreground state remains valid if notification display is disabled. */}}
  handler.postDelayed(poll,500);
 }
 @Override public void onTaskRemoved(Intent rootIntent){if(session!=null&&session.status().version==version)session.cancel();stopSelf();super.onTaskRemoved(rootIntent);}
 @Override public void onDestroy(){handler.removeCallbacks(poll);if(session!=null&&session.status().running&&session.status().version==version)session.fail("Android stopped the ChatGPT sign-in task before it finished. Your question and existing connection were kept.");if(foreground)stopForeground(STOP_FOREGROUND_REMOVE);super.onDestroy();}
 @Override public IBinder onBind(Intent intent){return null;}
}
