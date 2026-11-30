using System;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace AccessibleGuitarTabReader {
 public static class PdfRepairConnection {
  // Limits apply to one attempt at one passage, never to the complete PDF.
  public static readonly TimeSpan PassageTimeout=TimeSpan.FromMinutes(30);
  public static readonly TimeSpan StreamQuietTimeout=TimeSpan.FromMinutes(10);
  public static async Task<string> ReadLineAsync(Func<Task<string>> read,CancellationToken token,TimeSpan quietTimeout) {
   token.ThrowIfCancellationRequested();
   using(var wait=CancellationTokenSource.CreateLinkedTokenSource(token)){
    Task<string> line=read();Task delay=Task.Delay(quietTimeout,wait.Token);
    Task first=await Task.WhenAny(line,delay).ConfigureAwait(false);
    token.ThrowIfCancellationRequested();
    if(first!=line)throw new TimeoutException("No new reply data arrived within the waiting limit. Saved passages are kept.");
    wait.Cancel();
    return await line.ConfigureAwait(false);
   }
  }
  public static string RequireCompletedStream(string line,bool completed) {
   if(line==null&&!completed)throw new IOException("The response stream ended before the answer completed. Saved passages are kept.");
   return line;
  }
  public static bool Retryable(Exception error) {
   if(error is ChatGptSignInRequiredException||error is IncompleteModelResponseException)return false;
   for(var e=error;e!=null;e=e.InnerException){
    if(e is HttpRequestException||e is SocketException||e is TimeoutException||e is OperationCanceledException)return true;
    if(e is IOException){string s=e.Message.ToLowerInvariant();if(s.Contains("transport connection")||s.Contains("connection was closed")||s.Contains("unexpected end")||s.Contains("response stream"))return true;}
   }
   return false;
  }
  public static async Task<string> SendAsync(Func<CancellationToken,Task<string>> send,CancellationToken token,Action<string> progress,Action<Exception,int,TimeSpan> record=null) {
   const int retries=2;
   for(int attempt=0;;attempt++){
    token.ThrowIfCancellationRequested();
    var elapsed=Stopwatch.StartNew();
    try{return await send(token).ConfigureAwait(false);}
    catch(Exception error){
     token.ThrowIfCancellationRequested();
     if(attempt>=retries||!Retryable(error))throw;
     if(record!=null)record(error,attempt+1,elapsed.Elapsed);
     if(progress!=null)progress("Connection interrupted. Restarting the connection; retry "+(attempt+1)+" of "+retries+" for this passage only. Saved passages are kept. Cancel repair stops waiting.");
    }
    await Task.Delay(attempt==0?2000:6000,token).ConfigureAwait(false);
   }
  }
 }
}
