using System;using System.IO;using System.Reflection;using System.Web.Script.Serialization;using AccessibleGuitarTabReader;
class ReleaseIdentityProbe {
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS: "+s);}
 static int Main(){try{
  var current=typeof(ReaderForm).Assembly.GetName().Version;
  Check(current==new Version(10,14,95,0)&&SpeakTabVersion.Display(current)=="1.0.7","Public 1.0.7 identity keeps increasing internal update version");
  string hash=new string('a',64);
  string json=new JavaScriptSerializer().Serialize(new{tag_name="v10.14.95",draft=false,prerelease=false,assets=new[]{new{name="SpeakTab-Windows.zip",browser_download_url="https://github.com/edenkizerccr-coder/speaktab/releases/download/v10.14.95/SpeakTab-Windows.zip",digest="sha256:"+hash,size=12345}}});
  var u=SpeakTabUpdates.Parse(json,new Version(10,14,87,0));
  Check(u!=null&&u.Version==current&&u.Sha256==hash,"Prior release receives the new release with retained checksum validation");
  Check(SpeakTabUpdates.Parse(json,current)==null,"Current 1.0 does not offer itself as another update");
  Check(SpeakTabUpdates.Parse(json.Replace(hash,"invalid"),new Version(10,14,87,0))==null,"Malformed update digest is still refused");
  string root=Path.Combine(Path.GetTempPath(),"ST-layout-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
  string legacySamples=Path.Combine(root,"Samples"),bundledSamples=Path.Combine(root,"MusicRecognition","SpeakTab","Samples");
  Directory.CreateDirectory(legacySamples);Check(ScoreLookupCatalog.FindSamples(root)==legacySamples,"Existing sample folder remains a supported fallback");
  Directory.CreateDirectory(bundledSamples);Check(ScoreLookupCatalog.FindSamples(root)==bundledSamples,"Updater-compatible package finds its complete bundled sample folder");
  string path=Environment.GetEnvironmentVariable("SPEAKTAB_LEGACY_BINARY");
  if(!String.IsNullOrEmpty(path)){
   var legacy=Assembly.LoadFrom(path).GetType("AccessibleGuitarTabReader.SpeakTabUpdates");
   object result=legacy.GetMethod("Parse").Invoke(null,new object[]{json,new Version(10,14,87,0)});
   Check(result!=null&&(Version)result.GetType().GetField("Version").GetValue(result)==current,"Unmodified published 10.14.87 updater discovers Windows 1.0.7");
  }
  return 0;
 }catch(Exception e){Console.Error.WriteLine(e);return 1;}}
}
