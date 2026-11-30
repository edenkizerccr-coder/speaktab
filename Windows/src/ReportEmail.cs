using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
namespace AccessibleGuitarTabReader {
 public static class ReportEmail {
  public const string Recipient="edenkizer0718@gmail.com";
  public static string BuildBody(string description,string fileType,int positions,string category){
   string clean=Regex.Replace(description??"",@"\b(?:sk-[A-Za-z0-9_-]{8,}|Bearer\s+[A-Za-z0-9._-]{8,})","[secret removed]",RegexOptions.IgnoreCase);
   var body=new StringBuilder();body.AppendLine("SpeakTab bug report");body.AppendLine("App version: "+typeof(ReaderForm).Assembly.GetName().Version);body.AppendLine("Windows: "+Environment.OSVersion.Version);body.AppendLine("File type: "+fileType);body.AppendLine("Imported positions: "+positions);body.AppendLine("Problem category: "+category);body.AppendLine();body.AppendLine("What happened / expected behavior:");body.AppendLine(clean);body.AppendLine();body.AppendLine("No song contents, source path, API key or login credentials were collected for this report.");return body.ToString();
  }
  public static string Mailto(string body){return "mailto:"+Recipient+"?subject="+Uri.EscapeDataString("SpeakTab bug report")+"&body="+Uri.EscapeDataString(body);}
  public static string OpenDraft(string sourcePath,BeatChart chart,TabDocument document,string problem,string description){
   if(String.IsNullOrWhiteSpace(description))throw new ArgumentException("Describe the problem first.");
   string type=String.IsNullOrWhiteSpace(sourcePath)?"Pasted or built-in reading":Path.GetExtension(sourcePath);
   int count=chart!=null?chart.Beats.Count:document!=null?document.Events.Count:0;
   string body=BuildBody(description,type,count,ReaderUpdateRequests.SafeProblemCategory(problem));
   Process.Start(new ProcessStartInfo(Mailto(body)){UseShellExecute=true});
   return "Email draft opened to "+Recipient+". Review it and press Send in your email app. Nothing was sent automatically.";
  }
 }
}
