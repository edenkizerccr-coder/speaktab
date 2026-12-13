using System;using System.IO;using System.IO.Compression;using System.Reflection;using AccessibleGuitarTabReader;
class SpeakTabUpdateProbe {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);Console.WriteLine("PASS: "+message);}
 static string Release(string tag,string url,string digest,bool prerelease){return "{\"tag_name\":\""+tag+"\",\"draft\":false,\"prerelease\":"+(prerelease?"true":"false")+",\"assets\":[{\"name\":\""+SpeakTabUpdates.AssetName+"\",\"browser_download_url\":\""+url+"\",\"digest\":\""+digest+"\",\"size\":115000000}]}";}
 static void Add(ZipArchive zip,string name,string value){var e=zip.CreateEntry(name);using(var w=new StreamWriter(e.Open()))w.Write(value);}
 static int Main(){string root=Path.Combine(Path.GetTempPath(),"SpeakTabUpdaterProbe-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);try{
  string url="https://github.com/edenkizerccr-coder/speaktab/releases/download/v10.14.2/SpeakTab.zip";string digest="sha256:"+new string('a',64);var current=new Version(10,14,1,0);
  var update=SpeakTabUpdates.Parse(Release("v10.14.2",url,digest,false),current);Check(update!=null&&update.Version==new Version(10,14,2,0),"New stable semantic version is normalized and detected");
  Check(SpeakTabUpdates.Parse(Release("v10.14.1",url,digest,false),current)==null,"Same version is not offered");
  Check(SpeakTabUpdates.Parse(Release("v10.14.0",url,digest,false),current)==null,"Older version cannot downgrade app");
  Check(SpeakTabUpdates.Parse(Release("v10.14.2",url,digest,true),current)==null,"Prerelease excluded");
  Check(SpeakTabUpdates.Parse(Release("v10.14.2",url,"",false),current)==null,"Missing digest refused");
  Check(SpeakTabUpdates.Parse(Release("v10.14.2","https://example.com/update.zip",digest,false),current)==null,"Untrusted update host refused");
  string publicUrl="https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.78/SpeakTab-Windows.zip";
  string oldPublicUrl="https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.76/SpeakTab-Windows.zip";
  var priorPublic=new Version(10,14,165,0);var installedPublic=new Version(10,14,166,0);
  var oldPublic=SpeakTabUpdates.Parse(Release("v1.0.76",oldPublicUrl,digest,false),new Version(10,14,163,0));
  Check(oldPublic!=null&&oldPublic.Version==new Version(10,14,164,0)&&SpeakTabVersion.Display(oldPublic.Version)=="1.0.76","Existing public 1.0.76 tag retains its internal identity");
  var publicUpdate=SpeakTabUpdates.Parse(Release("v1.0.78",publicUrl,digest,false),priorPublic);
  Check(publicUpdate!=null&&publicUpdate.Version==installedPublic&&SpeakTabVersion.Display(publicUpdate.Version)=="1.0.78","Public 1.0.78 tag maps to the verified internal package version");
  Check(SpeakTabUpdates.Parse(Release("v1.0.78",publicUrl,digest,false),installedPublic)==null,"Current public release is not offered again");
  Check(SpeakTabUpdates.Parse(Release("v1.0.76",oldPublicUrl,digest,false),installedPublic)==null,"Older public release cannot downgrade the app");
  var futureVersion = new Version(installedPublic.Major, installedPublic.Minor, installedPublic.Build + 1, 0);
  var futureTag = "v" + SpeakTabVersion.Display(futureVersion);
  var nextPublic=SpeakTabUpdates.Parse(Release(futureTag,publicUrl.Replace("v1.0.78",futureTag),digest,false),installedPublic);
  Check(nextPublic!=null&&nextPublic.Version==futureVersion&&SpeakTabVersion.Display(nextPublic.Version)=="1.0.79","Next 1.0 public tag remains visible and updateable");
  var nextMinor=SpeakTabUpdates.Parse(Release("v1.1.0",publicUrl,digest,false),installedPublic);
  Check(nextMinor!=null&&nextMinor.Version==new Version(10,15,88,0)&&SpeakTabVersion.Display(nextMinor.Version)=="1.1.0","Next 1.x public minor version remains visible and updateable");
  Check(SpeakTabUpdates.Parse(Release("v1.0.77-beta",publicUrl,digest,false),priorPublic)==null,"Invalid public tag is refused");
  Check(!SpeakTabUpdates.Allowed("../SpeakTab.exe")&&!SpeakTabUpdates.Allowed("MusicRecognition/../../private.txt")&&!SpeakTabUpdates.Allowed("Saved Readings/song.txt")&&!SpeakTabUpdates.Allowed("voice-settings.json")&&!SpeakTabUpdates.Allowed("C:/SpeakTab.exe"),"Traversal, private data, settings and absolute update paths refused");
  Check(SpeakTabUpdates.Allowed("Italiano/SpeakTab User Guide.txt")&&SpeakTabUpdates.Allowed("Italiano/Keyboard Shortcuts.txt")&&SpeakTabUpdates.Allowed("Italiano/SpeakTab Braille Music Lessons.txt")&&!SpeakTabUpdates.Allowed("Italiano/private.txt")&&!SpeakTabUpdates.Allowed("Italiano/nested/private.txt"),"Italian help is updateable through a narrow document allowlist");
  string zipPath=Path.Combine(root,"good.zip");using(var zip=ZipFile.Open(zipPath,ZipArchiveMode.Create)){ZipFileExtensions.CreateEntryFromFile(zip,typeof(SpeakTabUpdates).Assembly.Location,"SpeakTab.exe");Add(zip,"MusicRecognition/runtime-marker.txt","synthetic runtime");Add(zip,"MusicRecognition/SoundFonts/Airfont_380_final.sf2","synthetic SoundFont");Add(zip,"licenses/AUDIO-ATTRIBUTION.txt","synthetic attribution");Add(zip,"Italiano/SpeakTab User Guide.txt","Guida italiana");}
  string exe=SpeakTabUpdates.Extract(zipPath,Path.Combine(root,"good"),typeof(SpeakTabUpdates).Assembly.GetName().Version);Check(File.Exists(exe),"Complete fixture extracts and verifies executable version without running it");
  var currentBuild=typeof(SpeakTabUpdates).Assembly.GetName().Version;
  var currentTag="v"+SpeakTabVersion.Display(currentBuild);
  var currentPublic=SpeakTabUpdates.Parse(Release(currentTag,publicUrl.Replace("v1.0.78",currentTag),digest,false),new Version(currentBuild.Major,currentBuild.Minor,currentBuild.Build-1,0));
  Check(currentPublic!=null&&currentPublic.Version==currentBuild&&File.Exists(SpeakTabUpdates.Extract(zipPath,Path.Combine(root,"public-tag"),currentPublic.Version)),"Current public tag verifies the matching internal executable version");
  Check(File.Exists(Path.Combine(root,"good","MusicRecognition","SoundFonts","Airfont_380_final.sf2")),"The updater preserves the packaged SoundFont");
  Check(File.ReadAllText(Path.Combine(root,"good","Italiano","SpeakTab User Guide.txt"))=="Guida italiana","The updater preserves the Italian guide");
  bool failed=false;try{SpeakTabUpdates.Extract(zipPath,Path.Combine(root,"bad-version"),new Version(99,0,0,0));}catch(IOException){failed=true;}Check(failed,"Mismatched release and executable version refused");
  string unsafeZip=Path.Combine(root,"unsafe.zip");using(var zip=ZipFile.Open(unsafeZip,ZipArchiveMode.Create))Add(zip,"../escape.txt","unsafe");failed=false;try{SpeakTabUpdates.Extract(unsafeZip,Path.Combine(root,"unsafe"),current);}catch(IOException){failed=true;}Check(failed&&!File.Exists(Path.Combine(root,"escape.txt")),"Unsafe ZIP cannot write outside staging");
  string duplicate=Path.Combine(root,"duplicate.zip");using(var zip=ZipFile.Open(duplicate,ZipArchiveMode.Create)){Add(zip,"SpeakTab.exe","a");Add(zip,"speaktab.exe","b");}failed=false;try{SpeakTabUpdates.Extract(duplicate,Path.Combine(root,"duplicate"),current);}catch(IOException){failed=true;}Check(failed,"Case-insensitive duplicate ZIP entries refused");
  string overlay=Path.Combine(root,"overlay"),dest=Path.Combine(root,"destination"),backup=Path.Combine(root,"backup");Directory.CreateDirectory(overlay);Directory.CreateDirectory(dest);File.WriteAllText(Path.Combine(overlay,"SpeakTab.exe"),"new app");File.WriteAllText(Path.Combine(dest,"SpeakTab.exe"),"old app");File.WriteAllText(Path.Combine(dest,"private-music.txt"),"private canary");SpeakTabUpdates.ApplyFiles(overlay,dest,backup);Check(File.ReadAllText(Path.Combine(dest,"SpeakTab.exe"))=="new app"&&File.ReadAllText(Path.Combine(backup,"SpeakTab.exe"))=="old app"&&File.ReadAllText(Path.Combine(dest,"private-music.txt"))=="private canary","Isolated install replaces app, retains recovery copy and preserves unrelated music");
  File.WriteAllText(Path.Combine(dest,"SpeakTab.exe"),"old app");File.WriteAllText(Path.Combine(overlay,"Keyboard Shortcuts.txt"),"new guide");File.WriteAllText(Path.Combine(dest,"Keyboard Shortcuts.txt"),"old guide");failed=false;using(var locked=new FileStream(Path.Combine(dest,"Keyboard Shortcuts.txt"),FileMode.Open,FileAccess.ReadWrite,FileShare.None)){try{SpeakTabUpdates.ApplyFiles(overlay,dest,Path.Combine(root,"rollback"));}catch(IOException){failed=true;}}Check(failed&&File.ReadAllText(Path.Combine(dest,"SpeakTab.exe"))=="old app"&&File.ReadAllText(Path.Combine(dest,"Keyboard Shortcuts.txt"))=="old guide","Locked-file install fails and restores prior app and guide");
  using(var f=ReaderProbeSetup.Create()){Check(f.Text.Contains("SpeakTab")&&f.AccessibleName=="SpeakTab","Visible and accessible application names are SpeakTab");}
  Check(Assembly.GetAssembly(typeof(ReaderForm)).GetCustomAttribute<AssemblyProductAttribute>().Product=="SpeakTab","Assembly product is SpeakTab");Console.WriteLine("Updater checks passed. No network, production install, restart or private data used.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}finally{Directory.Delete(root,true);}}
}
