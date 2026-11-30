package org.speaktab.practice;
import android.content.Context;import android.net.*;import java.io.*;import java.net.*;import javax.net.ssl.HttpsURLConnection;

/** Use Android's current default network, with its DNS/proxy/VPN policy intact. */
final class DeviceOnline {
 private final Context context;DeviceOnline(Context context){this.context=context;}
 HttpsURLConnection open(URL url)throws IOException{
  OnlineConnection.approved(url);ConnectivityManager manager=context.getSystemService(ConnectivityManager.class);Network network=manager==null?null:manager.getActiveNetwork();
  URLConnection connection=network==null?url.openConnection():network.openConnection(url);
  if(!(connection instanceof HttpsURLConnection))throw new IOException("The AI service did not provide a secure connection.");return (HttpsURLConnection)connection;
 }
 String check(){
  StringBuilder report=new StringBuilder();ConnectivityManager manager=context.getSystemService(ConnectivityManager.class);Network network=manager==null?null:manager.getActiveNetwork();NetworkCapabilities capabilities=network==null?null:manager.getNetworkCapabilities(network);
  report.append(capabilities!=null&&capabilities.hasCapability(NetworkCapabilities.NET_CAPABILITY_VALIDATED)?"Android reports internet access.\n":"Android has not confirmed internet access. Check Wi-Fi or a sign-in page for this network.\n");
  for(String address:new String[]{"https://auth.openai.com/.well-known/openid-configuration","https://api.openai.com/v1/models"}){
   HttpsURLConnection connection=null;try{URL url=new URL(address);connection=open(url);connection.setInstanceFollowRedirects(false);connection.setConnectTimeout(10000);connection.setReadTimeout(10000);int status=connection.getResponseCode();report.append(url.getHost()).append(": reached securely (HTTP ").append(status).append(").\n");}
   catch(Exception e){report.append(OnlineConnection.explain(e,"Connection check",address.contains("auth.openai")?"auth.openai.com":"api.openai.com").getMessage()).append('\n');}
   finally{if(connection!=null)connection.disconnect();}
  }
  return report.append("This check sends no API key, sign-in token, question or music. A reachable server does not confirm account permission. If a hostname fails here while websites work, the device or network DNS/filter settings need checking.").toString();
 }
}
