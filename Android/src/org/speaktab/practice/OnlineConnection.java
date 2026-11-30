package org.speaktab.practice;
import java.io.*;import java.net.*;import javax.net.ssl.*;

/** Credential-free transport setup and safe, service-specific network errors. */
public final class OnlineConnection {
 public interface Opener {HttpsURLConnection open(URL url)throws IOException;}
 public static final Opener DEFAULT=url->(HttpsURLConnection)url.openConnection();
 private static final class Trouble extends IOException {Trouble(String message,Throwable cause){super(message,cause);}}
 public static HttpsURLConnection open(Opener opener,URL url,String phase)throws Exception{try{return opener.open(url);}catch(Exception e){throw explain(e,phase,url.getHost());}}
 public static void approved(URL url)throws IOException{if(!url.getProtocol().equals("https")||!url.getHost().equals("auth.openai.com")&&!url.getHost().equals("api.openai.com")||url.getPort()!=-1&&url.getPort()!=443)throw new IOException("Unsupported AI service address.");}
 public static Exception explain(Exception error,String phase,String host){
  if(error instanceof Trouble)return error;
  String detail=null;for(Throwable e=error;e!=null;e=e.getCause()){
   if(e instanceof UnknownHostException){detail="Cannot find "+host+" (host unknown). Android could not resolve this service address. Open Connection, then Check connection. Your question and saved connection were kept.";break;}
   if(e instanceof SSLException){detail="A secure connection to "+host+" could not be verified. Check the device date and connection. Security checks have not been disabled.";break;}
   if(e instanceof SocketTimeoutException){detail="The connection to "+host+" timed out. Your question and saved connection were kept. Try again when the connection is working.";break;}
   if(e instanceof ConnectException){detail="Android could not connect to "+host+". Open Connection, then Check connection. Your question was kept.";break;}
  }
  return detail==null?error:new Trouble(phase+": "+detail,error);
 }
}
