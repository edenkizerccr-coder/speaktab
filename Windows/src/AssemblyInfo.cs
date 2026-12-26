using System.Reflection;

[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]
[assembly: AssemblyTitle("SpeakTab")]
[assembly: AssemblyDescription("SpeakTab - a music reader and composer with PDF OCR, text, Guitar Pro, MusicXML and MuseScore import")]
[assembly: AssemblyProduct("SpeakTab")]
[assembly: AssemblyVersion("10.14.190.0")]
[assembly: AssemblyFileVersion("1.0.102.0")]







[assembly: AssemblyInformationalVersion("1.0.102")]

namespace AccessibleGuitarTabReader {
 public static class SpeakTabVersion {
  public const string Current = "1.0.102";
  // Retain the increasing package assembly number. Public release tags use 1.x;
  // the updater maps them to this number before comparing and verifying the ZIP.
  public static string Display(System.Version version) {
   if (version == typeof(SpeakTabVersion).Assembly.GetName().Version) return Current;
   if (version == new System.Version(10,14,189,0)) return "1.0.101";
   if (version == new System.Version(10,14,188,0)) return "1.0.100";
   if (version == new System.Version(10,14,187,0)) return "1.0.99";
   if (version == new System.Version(10,14,186,0)) return "1.0.98";
   if (version == new System.Version(10,14,185,0)) return "1.0.97";
   if (version == new System.Version(10,14,184,0)) return "1.0.96";
   if (version == new System.Version(10,14,183,0)) return "1.0.95";
   if (version == new System.Version(10,14,182,0)) return "1.0.94";
   if (version == new System.Version(10,14,181,0)) return "1.0.93";
   if (version == new System.Version(10,14,180,0)) return "1.0.92";
   if (version == new System.Version(10,14,179,0)) return "1.0.91";
   if (version == new System.Version(10,14,178,0)) return "1.0.90";
   if (version == new System.Version(10,14,177,0)) return "1.0.89";
   if (version == new System.Version(10,14,155,0)) return "1.0.67";
   if (version == new System.Version(10,14,154,0)) return "1.0.66";
   if (version == new System.Version(10,14,153,0)) return "1.0.65";
   if (version == new System.Version(10,14,152,0)) return "1.0.64";
   if (version == new System.Version(10,14,151,0)) return "1.0.63";
   if (version == new System.Version(10,14,150,0)) return "1.0.62";
   if (version == new System.Version(10,14,149,0)) return "1.0.61";
   if (version == new System.Version(10,14,148,0)) return "1.0.60";
   if (version == new System.Version(10,14,147,0)) return "1.0.59";
   if (version == new System.Version(10,14,146,0)) return "1.0.58";
   if (version == new System.Version(10,14,145,0)) return "1.0.57";
   if (version == new System.Version(10,14,144,0)) return "1.0.56";
   if (version == new System.Version(10,14,143,0)) return "1.0.55";
   if (version == new System.Version(10,14,142,0)) return "1.0.54";
   if (version == new System.Version(10,14,141,0)) return "1.0.53";
   if (version == new System.Version(10,14,140,0)) return "1.0.52";
   if (version == new System.Version(10,14,139,0)) return "1.0.51";
   if (version == new System.Version(10,14,138,0)) return "1.0.50";
   if (version == new System.Version(10,14,137,0)) return "1.0.49";
   if (version == new System.Version(10,14,136,0)) return "1.0.48";
   if (version == new System.Version(10,14,135,0)) return "1.0.47";
   if (version == new System.Version(10,14,134,0)) return "1.0.46";
   if (version == new System.Version(10,14,133,0)) return "1.0.45";
   if (version == new System.Version(10,14,132,0)) return "1.0.44";
   if (version == new System.Version(10,14,131,0)) return "1.0.43";
   if (version == new System.Version(10,14,130,0)) return "1.0.42";
   if (version == new System.Version(10,14,129,0)) return "1.0.41";
   if (version == new System.Version(10,14,128,0)) return "1.0.40";
   if (version == new System.Version(10,14,127,0)) return "1.0.39";
   if (version == new System.Version(10,14,126,0)) return "1.0.38";
   if (version == new System.Version(10,14,125,0)) return "1.0.37";
   if (version == new System.Version(10,14,124,0)) return "1.0.36";
   if (version == new System.Version(10,14,123,0)) return "1.0.35";
   if (version == new System.Version(10,14,120,0)) return "1.0.32";
   if (version == new System.Version(10,14,119,0)) return "1.0.31";
   if (version == new System.Version(10,14,118,0)) return "1.0.30";
   if (version == new System.Version(10,14,117,0)) return "1.0.29";
   if (version == new System.Version(10,14,116,0)) return "1.0.28";
   if (version.Major == 10 && version.Minor == 14 && version.Build >= 89 && version.Build <= 101)
    return "1.0." + (version.Build - 88).ToString();
   if (version.Major == 10 && version.Minor >= 14 && version.Build >= 88)
    return "1." + (version.Minor - 14).ToString() + "." + (version.Build - 88).ToString() +
     (version.Revision > 0 ? "." + version.Revision.ToString() : "");
   return version.ToString(3);
  }
 }
}
