package org.speaktab.practice;

import java.io.*;
import java.net.*;
import java.nio.charset.StandardCharsets;
import java.security.*;
import java.util.*;
import javax.net.ssl.HttpsURLConnection;
import org.json.*;
import com.nimbusds.jose.*;
import com.nimbusds.jose.crypto.RSASSAVerifier;
import com.nimbusds.jose.jwk.*;
import com.nimbusds.jwt.*;

/** Public-client OAuth. Secrets never enter diagnostics or the loopback response. */
public final class ChatGPTAuth {
 public static final String ISSUER="https://auth.openai.com", RESOURCE="https://api.openai.com/v1";
 public static final String DIRECT="chatgpt.tokens.use.direct";
 public static final String SCOPES="openid profile email offline_access resource.invoke "+DIRECT;
 public interface Transport {String request(String path,Map<String,String> form)throws Exception;}
 private final OnlineConnection.Opener opener;private final Transport transport;
 private volatile HttpsURLConnection active;
 private volatile boolean cancelled;
 private String jwks="";private long jwksAt;
 public ChatGPTAuth(){this(OnlineConnection.DEFAULT);}
 public ChatGPTAuth(OnlineConnection.Opener opener){this.opener=opener;transport=this::network;}
 ChatGPTAuth(Transport transport){opener=OnlineConnection.DEFAULT;this.transport=transport;}
 public void begin(){cancelled=false;}
 public void cancel(){cancelled=true;HttpsURLConnection c=active;if(c!=null)c.disconnect();}
 static String random(){byte[] b=new byte[32];new SecureRandom().nextBytes(b);return Base64.getUrlEncoder().withoutPadding().encodeToString(b);}
 static boolean same(String a,String b){return a!=null&&b!=null&&MessageDigest.isEqual(a.getBytes(StandardCharsets.UTF_8),b.getBytes(StandardCharsets.UTF_8));}
 static String form(Map<String,String> values)throws Exception{StringBuilder b=new StringBuilder();for(Map.Entry<String,String> v:values.entrySet()){if(b.length()>0)b.append('&');b.append(URLEncoder.encode(v.getKey(),"UTF-8")).append('=').append(URLEncoder.encode(v.getValue(),"UTF-8"));}return b.toString();}
 static Map<String,String> fields(String... values){Map<String,String> m=new LinkedHashMap<>();for(int i=0;i<values.length;i+=2)m.put(values[i],values[i+1]);return m;}
 private String network(String path,Map<String,String> values)throws Exception{
  if(cancelled)throw new IOException("ChatGPT sign-in cancelled.");
  if(!Arrays.asList("/.well-known/openid-configuration","/.well-known/jwks.json","/api/accounts/oauth/token","/api/accounts/oauth/revoke").contains(path))throw new IOException("Unsupported sign-in endpoint.");
  HttpsURLConnection c=OnlineConnection.open(opener,new URL(ISSUER+path),"ChatGPT sign-in connection");active=c;
  try{c.setInstanceFollowRedirects(false);c.setConnectTimeout(20000);c.setReadTimeout(30000);c.setRequestProperty("Accept","application/json");
   if(values!=null){byte[] data=form(values).getBytes(StandardCharsets.UTF_8);c.setRequestMethod("POST");c.setRequestProperty("Content-Type","application/x-www-form-urlencoded");c.setDoOutput(true);c.setFixedLengthStreamingMode(data.length);try(OutputStream out=c.getOutputStream()){out.write(data);}}
   int status=c.getResponseCode();InputStream stream=status>=200&&status<300?c.getInputStream():c.getErrorStream();String body="";
   if(stream!=null)try(InputStream in=stream){body=new String(ReadingImporter.readBounded(in,1024*1024),StandardCharsets.UTF_8);}
   if(cancelled)throw new IOException("ChatGPT sign-in cancelled.");
   if(status<200||status>=300){String code="";try{Object e=new JSONObject(body).opt("error");code=e instanceof JSONObject?((JSONObject)e).optString("code"):e instanceof String?(String)e:"";}catch(Exception ignored){}
    throw new Failure(status,code);
   }return body;
  }catch(Exception e){throw OnlineConnection.explain(e,"ChatGPT sign-in connection","auth.openai.com");}finally{active=null;c.disconnect();}
 }
 public static final class Failure extends IOException {
  public final int status;public final String code;
  Failure(int status,String code){super("ChatGPT sign-in service returned "+status+(code.matches("[a-zA-Z0-9_]{1,100}")?" ("+code+")":"")+". Please try signing in again, or check your connection.");this.status=status;this.code=code;}
  public boolean unusable(){return Arrays.asList("invalid_grant","invalid_refresh_token","token_expired","refresh_token_expired","refresh_token_invalidated","refresh_token_reused").contains(code);}
 }
 public static final class Account {
  public String client="",subject="",email="",idToken="",access="",refresh="",scopes="",model="";
  public long expiresAt;public int number;public boolean welcomed;
  public boolean permitted(){return Arrays.asList(scopes.split("\\s+")).contains(DIRECT);}
  public boolean signedIn(){return !access.isEmpty();}
  public String label(){return (email.isEmpty()?"ChatGPT":email)+", saved account "+number;}
  JSONObject json()throws Exception{return new JSONObject().put("client",client).put("subject",subject).put("email",email).put("idToken",idToken).put("access",access).put("refresh",refresh).put("scopes",scopes).put("model",model).put("expiresAt",expiresAt).put("number",number).put("welcomed",welcomed);}
  static Account read(JSONObject o)throws Exception{Account a=new Account();a.client=o.getString("client");a.subject=o.getString("subject");a.email=o.optString("email");a.idToken=o.optString("idToken");a.access=o.optString("access");a.refresh=o.optString("refresh");a.scopes=o.optString("scopes");a.model=o.optString("model");a.expiresAt=o.optLong("expiresAt");a.number=o.optInt("number");a.welcomed=o.optBoolean("welcomed");return a;}
  public Account copy()throws Exception{return read(json());}
  public void clearTokens(){idToken="";access="";refresh="";scopes="";expiresAt=0;}
 }
 public static final class Attempt implements AutoCloseable {
  final String state=random(),nonce=random(),verifier=random(),host;final Account previous;
  final ServerSocket server;final String redirect;final boolean consent;
  private volatile boolean closed;
  public Attempt(String host,Account previous,boolean consent)throws Exception{
   if(!host.matches("urn:uuid:[0-9a-fA-F-]{36}"))throw new IOException("Could not prepare the device sign-in identity.");
   this.host=host;this.previous=previous==null?null:previous.copy();this.consent=consent;
   server=new ServerSocket();server.bind(new InetSocketAddress(InetAddress.getByName("127.0.0.1"),0),4);server.setSoTimeout(1000);
   redirect="http://127.0.0.1:"+server.getLocalPort()+"/auth/callback";
  }
  public String authorizationUrl()throws Exception{
   Map<String,String> p=fields("client_id",previous==null?"dynamic_agent_client":previous.client,"ext_agent_host_id",host,"response_type","code","redirect_uri",redirect,"scope",SCOPES,"resource",RESOURCE,"state",state,"nonce",nonce,"code_challenge_method","S256","code_challenge",Base64.getUrlEncoder().withoutPadding().encodeToString(MessageDigest.getInstance("SHA-256").digest(verifier.getBytes(StandardCharsets.US_ASCII))));
   if(previous==null)p.put("agent_name_hint","SpeakTab");
   else{if(!previous.idToken.isEmpty())p.put("id_token_hint",previous.idToken);if(!previous.email.isEmpty())p.put("login_hint",previous.email);}
   if(consent)p.put("prompt","consent");
   return ISSUER+"/api/accounts/authorize?"+form(p);
  }
  Map<String,String> validateCallback(String target)throws Exception{
   URI uri=new URI(target);if(uri.isAbsolute()||!"/auth/callback".equals(uri.getRawPath())||uri.getRawFragment()!=null)throw new IOException("Unexpected sign-in callback.");
   Map<String,String> p=new HashMap<>();String q=uri.getRawQuery();if(q==null)throw new IOException("Incomplete sign-in callback.");
   for(String pair:q.split("&")){String[] v=pair.split("=",2);String key=URLDecoder.decode(v[0],"UTF-8");if(p.put(key,URLDecoder.decode(v.length==2?v[1]:"","UTF-8"))!=null)throw new IOException("Repeated sign-in callback field.");}
   if(!same(state,p.get("state")))throw new IOException("Sign-in state did not match.");
   if(p.containsKey("error"))throw new Denied();
   String id=p.get("client_id");if(previous!=null){if(id!=null&&!same(id,previous.client))throw new IOException("Sign-in returned a different account registration.");id=previous.client;}
   if(id==null||id.equals("dynamic_agent_client")||!id.matches("[A-Za-z0-9_.:-]{1,256}"))throw new IOException("ChatGPT registration did not complete. Start sign-in again.");
   if(p.getOrDefault("code","").isEmpty())throw new IOException("No sign-in code was returned.");p.put("client_id",id);return p;
  }
  private boolean matchesCallbackState(String target){try{URI uri=new URI(target);if(uri.isAbsolute()||!"/auth/callback".equals(uri.getRawPath())||uri.getRawQuery()==null)return false;String value=null;int count=0;for(String pair:uri.getRawQuery().split("&")){String[] parts=pair.split("=",2);if(URLDecoder.decode(parts[0],"UTF-8").equals("state")){count++;value=URLDecoder.decode(parts.length==2?parts[1]:"","UTF-8");}}return count==1&&same(state,value);}catch(Exception e){return false;}}
  public Map<String,String> awaitCallback()throws Exception{
   long end=System.currentTimeMillis()+8*60*1000;
   while(!closed&&System.currentTimeMillis()<end){
    try(Socket socket=server.accept()){
     socket.setSoTimeout(3000);InputStream in=socket.getInputStream();ByteArrayOutputStream bytes=new ByteArrayOutputStream();int b,ending=0;boolean complete=false;
     while(bytes.size()<20000&&(b=in.read())!=-1){bytes.write(b);ending=(ending<<8)|b;if(ending==0x0D0A0D0A){complete=true;break;}}
     String line=new String(bytes.toByteArray(),StandardCharsets.US_ASCII).split("\r\n",2)[0];String[] parts=line.split(" ",3);
     Map<String,String> result=null;Exception denied=null;String message="This sign-in response was not accepted. Return to SpeakTab for the connection status.";
     if(complete&&parts.length==3&&parts[0].equals("GET"))try{result=validateCallback(parts[1]);message="Browser permission received. Activate Return to SpeakTab below. SpeakTab will verify and save the connection before reporting Connected.";}catch(Denied e){denied=e;message="Sign-in cancelled. Activate Return to SpeakTab below.";}catch(Exception e){if(matchesCallbackState(parts[1]))denied=e;}
     byte[] body=("<!doctype html><html lang=\"en\"><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width\"><title>SpeakTab</title><body><h1>SpeakTab</h1><p>"+message+"</p><p><a href=\"speaktab-brailletrial://signin-return\">Return to SpeakTab</a></p></body></html>").getBytes(StandardCharsets.UTF_8);
     OutputStream out=socket.getOutputStream();out.write(("HTTP/1.1 200 OK\r\nContent-Type: text/html; charset=utf-8\r\nCache-Control: no-store\r\nContent-Security-Policy: default-src 'none'\r\nReferrer-Policy: no-referrer\r\nConnection: close\r\nContent-Length: "+body.length+"\r\n\r\n").getBytes(StandardCharsets.US_ASCII));out.write(body);out.flush();
     if(denied!=null)throw denied;if(result!=null)return result;
    }catch(SocketTimeoutException ignored){}
   }throw new IOException(closed?"ChatGPT sign-in cancelled.":"ChatGPT sign-in timed out. Choose Continue with ChatGPT to try again.");
  }
  @Override public void close(){closed=true;try{server.close();}catch(Exception ignored){}}
 }
 static final class Denied extends IOException {Denied(){super("ChatGPT sign-in was cancelled or permission was declined. No question was sent.");}}
 private synchronized String keys(String kid)throws Exception{
  boolean missing=true;try{missing=JWKSet.parse(jwks).getKeyByKeyId(kid)==null;}catch(Exception ignored){}
  if(jwks.isEmpty()||System.currentTimeMillis()-jwksAt>60*60*1000||missing){jwks=transport.request("/.well-known/jwks.json",null);jwksAt=System.currentTimeMillis();}return jwks;
 }
 static JWTClaimsSet verify(String token,String client,String nonce,String jwks,long now)throws Exception{
  SignedJWT jwt=SignedJWT.parse(token);JWSHeader h=jwt.getHeader();
  if(!JWSAlgorithm.RS256.equals(h.getAlgorithm())||h.getKeyID()==null||(h.getCriticalParams()!=null&&!h.getCriticalParams().isEmpty()))throw new IOException("ChatGPT identity used an unsupported signature.");
  JWK key=JWKSet.parse(jwks).getKeyByKeyId(h.getKeyID());
  if(!(key instanceof RSAKey)||(key.getKeyUse()!=null&&!KeyUse.SIGNATURE.equals(key.getKeyUse()))||(key.getAlgorithm()!=null&&!JWSAlgorithm.RS256.equals(key.getAlgorithm()))||!jwt.verify(new RSASSAVerifier(((RSAKey)key).toRSAPublicKey())))throw new IOException("ChatGPT identity signature was not accepted.");
  JWTClaimsSet c=jwt.getJWTClaimsSet();long skew=30000;
  String authorized=c.getStringClaim("azp");
  if(!ISSUER.equals(c.getIssuer())||!c.getAudience().contains(client)||(authorized!=null&&!authorized.equals(client))||(c.getAudience().size()>1&&!client.equals(authorized))||c.getSubject()==null||c.getSubject().isEmpty()||c.getExpirationTime()==null||c.getExpirationTime().getTime()<now-skew||(c.getNotBeforeTime()!=null&&c.getNotBeforeTime().getTime()>now+skew)||(c.getIssueTime()!=null&&c.getIssueTime().getTime()>now+skew)||(nonce!=null&&!same(nonce,c.getStringClaim("nonce"))))throw new IOException("ChatGPT identity could not be verified. Check the device date and try signing in again.");
  return c;
 }
 private JWTClaimsSet identity(String token,String client,String nonce)throws Exception{String kid=SignedJWT.parse(token).getHeader().getKeyID();return verify(token,client,nonce,keys(kid),System.currentTimeMillis());}
 public Account exchange(Attempt attempt,Map<String,String> callback)throws Exception{
  JSONObject token=new JSONObject(transport.request("/api/accounts/oauth/token",fields("grant_type","authorization_code","client_id",callback.get("client_id"),"code",callback.get("code"),"code_verifier",attempt.verifier,"redirect_uri",attempt.redirect,"resource",RESOURCE)));
  Account a=attempt.previous==null?new Account():attempt.previous.copy();a.client=callback.get("client_id");
  String id=token.getString("id_token");JWTClaimsSet c=identity(id,a.client,attempt.nonce);
  if(attempt.previous!=null&&!attempt.previous.subject.isEmpty()&&!same(c.getSubject(),attempt.previous.subject))throw new IOException("A different ChatGPT account signed in. Your existing connection was kept. Use a different account from settings instead.");
  a.subject=c.getSubject();a.email=c.getStringClaim("email")==null?"":c.getStringClaim("email");a.idToken=id;applyTokens(a,token,false);return a;
 }
 static void applyTokens(Account a,JSONObject token,boolean refresh)throws Exception{
  String access=token.getString("access_token");long life=token.getLong("expires_in");
  if(access.isEmpty()||life<=0||life>86400||!token.optString("token_type").equalsIgnoreCase("Bearer"))throw new IOException("ChatGPT returned an incomplete connection. Sign in again.");
  a.access=access;a.expiresAt=System.currentTimeMillis()+life*1000;a.scopes=token.optString("scope",refresh?a.scopes:"");
  a.refresh=token.optString("refresh_token",refresh?a.refresh:"");
 }
 public synchronized Account refresh(Account before)throws Exception{
  if(before.refresh.isEmpty())throw new IOException("Please sign in to ChatGPT again to renew this connection.");
  JSONObject token=new JSONObject(transport.request("/api/accounts/oauth/token",fields("grant_type","refresh_token","client_id",before.client,"refresh_token",before.refresh,"resource",RESOURCE)));
  Account a=before.copy();if(token.has("id_token")){String id=token.getString("id_token");JWTClaimsSet c=identity(id,a.client,null);if(!same(a.subject,c.getSubject()))throw new IOException("ChatGPT renewed a different identity. Sign in again.");a.idToken=id;}
  applyTokens(a,token,true);return a;
 }
 public void revoke(Account a)throws Exception{
  if(a.refresh.isEmpty())return;
  JSONObject discovery=new JSONObject(transport.request("/.well-known/openid-configuration",null));
  if(!ISSUER.equals(discovery.optString("issuer"))||!(ISSUER+"/api/accounts/oauth/revoke").equals(discovery.optString("revocation_endpoint")))throw new IOException("Could not verify the ChatGPT sign-out service.");
  transport.request("/api/accounts/oauth/revoke",fields("token",a.refresh,"token_type_hint","refresh_token","client_id",a.client));
 }
}
