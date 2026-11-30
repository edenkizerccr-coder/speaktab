package org.speaktab.practice;

import android.content.Context;
import android.security.keystore.*;
import android.util.AtomicFile;
import java.io.*;
import java.nio.charset.StandardCharsets;
import java.security.KeyStore;
import java.util.*;
import javax.crypto.*;
import javax.crypto.spec.GCMParameterSpec;
import org.json.*;

/** One atomic encrypted record; independent of readings and the optional API key. */
final class ChatGPTAccounts {
 private final Context context;private final AtomicFile file;
 private final ArrayList<ChatGPTAuth.Account> accounts=new ArrayList<>();private String selected="",pendingClient="";
 ChatGPTAccounts(Context context)throws Exception{
  this.context=context;file=new AtomicFile(new File(context.getFilesDir(),"chatgpt-accounts.bin"));
  byte[] packed;try{packed=file.readFully();}catch(FileNotFoundException e){return;}
  if(packed.length<30||packed[0]!=1)throw new IOException("The saved ChatGPT connection could not be read. Your readings have been kept.");
  Cipher cipher=Cipher.getInstance("AES/GCM/NoPadding");cipher.init(Cipher.DECRYPT_MODE,key(),new GCMParameterSpec(128,Arrays.copyOfRange(packed,1,13)));
  JSONObject data=new JSONObject(new String(cipher.doFinal(Arrays.copyOfRange(packed,13,packed.length)),StandardCharsets.UTF_8));
  if(data.getInt("version")!=1)throw new IOException("Unsupported saved ChatGPT connection.");selected=data.optString("selected");pendingClient=data.optString("pendingClient");JSONArray rows=data.getJSONArray("accounts");for(int i=0;i<rows.length();i++)accounts.add(ChatGPTAuth.Account.read(rows.getJSONObject(i)));
 }
 private SecretKey key()throws Exception{
  String alias="SpeakTabPractice-ChatGPT-sign-in-v1";KeyStore store=KeyStore.getInstance("AndroidKeyStore");store.load(null);if(store.containsAlias(alias))return (SecretKey)store.getKey(alias,null);
  KeyGenerator gen=KeyGenerator.getInstance(KeyProperties.KEY_ALGORITHM_AES,"AndroidKeyStore");gen.init(new KeyGenParameterSpec.Builder(alias,KeyProperties.PURPOSE_ENCRYPT|KeyProperties.PURPOSE_DECRYPT).setBlockModes(KeyProperties.BLOCK_MODE_GCM).setEncryptionPaddings(KeyProperties.ENCRYPTION_PADDING_NONE).setKeySize(256).build());return gen.generateKey();
 }
 synchronized String host(){android.content.SharedPreferences prefs=context.getSharedPreferences("chatgpt-device",0);String id=prefs.getString("host","");if(id.isEmpty()){id="urn:uuid:"+UUID.randomUUID();if(!prefs.edit().putString("host",id).commit())throw new IllegalStateException("Could not save the device sign-in identity.");}return id;}
 synchronized ArrayList<ChatGPTAuth.Account> all()throws Exception{ArrayList<ChatGPTAuth.Account> rows=new ArrayList<>();for(ChatGPTAuth.Account a:accounts)rows.add(a.copy());return rows;}
 synchronized ChatGPTAuth.Account active()throws Exception{for(ChatGPTAuth.Account a:accounts)if(a.client.equals(selected))return a.copy();return null;}
 synchronized ChatGPTAuth.Account pendingRegistration(){if(pendingClient.isEmpty())return null;ChatGPTAuth.Account a=new ChatGPTAuth.Account();a.client=pendingClient;return a;}
 synchronized void registered(String client)throws Exception{String before=pendingClient;pendingClient=client;try{save();}catch(Exception e){pendingClient=before;throw e;}}
 synchronized void put(ChatGPTAuth.Account value,boolean activate)throws Exception{
  ArrayList<ChatGPTAuth.Account> old=all();String prior=selected,priorPending=pendingClient;ChatGPTAuth.Account a=value.copy();int at=-1;
  for(int i=0;i<accounts.size();i++)if(accounts.get(i).client.equals(a.client)){if(!accounts.get(i).subject.equals(a.subject))throw new IOException("A saved ChatGPT registration belongs to a different account.");at=i;break;}
  if(at<0){int number=0;for(ChatGPTAuth.Account row:accounts)number=Math.max(number,row.number);a.number=number+1;accounts.add(a);}else accounts.set(at,a);
  if(activate)selected=a.client;if(a.client.equals(pendingClient))pendingClient="";
  try{save();}catch(Exception e){accounts.clear();accounts.addAll(old);selected=prior;pendingClient=priorPending;throw e;}
 }
 private void save()throws Exception{
  JSONArray rows=new JSONArray();for(ChatGPTAuth.Account a:accounts)rows.put(a.json());byte[] raw=new JSONObject().put("version",1).put("selected",selected).put("pendingClient",pendingClient).put("accounts",rows).toString().getBytes(StandardCharsets.UTF_8);
  Cipher cipher=Cipher.getInstance("AES/GCM/NoPadding");cipher.init(Cipher.ENCRYPT_MODE,key());byte[] iv=cipher.getIV(),encrypted=cipher.doFinal(raw);if(iv.length!=12)throw new IOException("Could not protect the ChatGPT connection.");
  FileOutputStream out=null;try{out=file.startWrite();out.write(1);out.write(iv);out.write(encrypted);file.finishWrite(out);}catch(Exception e){if(out!=null)file.failWrite(out);throw e;}
 }
}
