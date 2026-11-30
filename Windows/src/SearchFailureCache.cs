using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;
namespace AccessibleGuitarTabReader {
 public static class SearchFailureCache {
  public sealed class Failure{public string Message{get;set;}public long ExpiresTicks{get;set;}}
  private static readonly object gate=new object();
  private static string DefaultPath{get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AccessibleGuitarTabReader","unusable-search-results.json");}}
  private static Dictionary<string,Failure> Read(string path){try{if(!File.Exists(path)||new FileInfo(path).Length>1000000)return new Dictionary<string,Failure>();return new JavaScriptSerializer().Deserialize<Dictionary<string,Failure>>(File.ReadAllText(path))??new Dictionary<string,Failure>();}catch{return new Dictionary<string,Failure>();}}
  public static Dictionary<string,string> Load(string path=null){lock(gate){var result=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);foreach(var item in Read(path??DefaultPath)){Uri uri;if(item.Value!=null && item.Value.ExpiresTicks>DateTime.UtcNow.Ticks && Uri.TryCreate(item.Key,UriKind.Absolute,out uri) && uri.Scheme=="https")result[item.Key]=item.Value.Message;}return result;}}
  public static void Remember(string url,string reason,string path=null){lock(gate){try{string target=path??DefaultPath;var records=new Dictionary<string,Failure>();foreach(var item in Read(target))if(item.Value!=null && item.Value.ExpiresTicks>DateTime.UtcNow.Ticks && records.Count<500)records[item.Key]=item.Value;records[url]=new Failure{Message=reason,ExpiresTicks=DateTime.UtcNow.AddDays(7).Ticks};Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(target)));File.WriteAllText(target,new JavaScriptSerializer().Serialize(records));}catch(IOException){}catch(UnauthorizedAccessException){}}}
 }
}
