using System;
namespace AccessibleGuitarTabReader {
 public static class SearchSourcePolicy {
  public const string Domains="classicalguitarshed.com, sixstringfingerpicking.com, guitartabs.cc, gtptabs.com, guitartabsexplorer.com, musicnoteslib.com, guitaralliance.net, guitaralliance.com, tabfan.com, gotabs.com, khmerchords.com, chordlines.com";
  public static bool AllowsHost(string host){host=(host??"").TrimEnd('.');foreach(string domain in Domains.Split(',')){string d=domain.Trim();if(host.Equals(d,StringComparison.OrdinalIgnoreCase)||host.EndsWith("."+d,StringComparison.OrdinalIgnoreCase))return true;}return false;}
  public const string BlockedDomains="songsterr.com, guitar-pro.com, musicnotes.com, youtube.com, youtu.be, ultimate-guitar.com, laurenbateman.com, justinguitar.com, cifraclub.com";
  public static bool CanTryImport(string value){Uri uri;if(!Uri.TryCreate(value,UriKind.Absolute,out uri)||!SongDownloads.IsPublicWebAddress(uri))return false;string host=uri.DnsSafeHost.TrimEnd('.');foreach(string entry in BlockedDomains.Split(',')){string d=entry.Trim();if(host.Equals(d,StringComparison.OrdinalIgnoreCase)||host.EndsWith("."+d,StringComparison.OrdinalIgnoreCase))return false;}return true;}  public static bool AllowsUrl(string value){Uri uri;return Uri.TryCreate(value,UriKind.Absolute,out uri)&&SongDownloads.IsPublicWebAddress(uri)&&AllowsHost(uri.DnsSafeHost);}
 }
}
