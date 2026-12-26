using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace AccessibleGuitarTabReader
{
    internal static class AudioLocalLyricRecognition
    {
        internal static List<AudioLyricCue> TryRecognize(string audioPath, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var empty = new List<AudioLyricCue>();
            try
            {
                string venv = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "SpeakTab Audio Chords", ".venv");
                string settings = Path.Combine(venv, "pyvenv.cfg");
                string packages = Path.Combine(venv, "Lib", "site-packages");
                string cache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "SpeakTab", "Whisper Models", "models--mobiuslabsgmbh--faster-whisper-large-v3-turbo");
                if (!File.Exists(audioPath) || !File.Exists(settings) || !Directory.Exists(cache) ||
                    !Directory.Exists(Path.Combine(packages, "faster_whisper"))) return empty;

                // Launch the actual interpreter, not the venv's Windows launcher.
                // Killing this process on Cancel also stops native model inference.
                string interpreterHome = null;
                bool includeSystem = false;
                foreach (string line in File.ReadAllLines(settings))
                {
                    int equals = line.IndexOf('=');
                    if (equals < 0) continue;
                    string key = line.Substring(0, equals).Trim();
                    string value = line.Substring(equals + 1).Trim();
                    if (String.Equals(key, "home", StringComparison.OrdinalIgnoreCase)) interpreterHome = value;
                    if (String.Equals(key, "include-system-site-packages", StringComparison.OrdinalIgnoreCase))
                        Boolean.TryParse(value, out includeSystem);
                }
                if (String.IsNullOrWhiteSpace(interpreterHome) || !Path.IsPathRooted(interpreterHome)) return empty;
                string python = Path.Combine(interpreterHome, "python.exe");
                if (!File.Exists(python)) return empty;
                var start = new ProcessStartInfo(python, "-I -S -B -X utf8 -")
                {
                    UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden,
                    RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8
                };
                start.WorkingDirectory = venv;
                start.EnvironmentVariables["SPEAKTAB_LYRIC_FILE"] = Path.GetFullPath(audioPath);
                start.EnvironmentVariables["SPEAKTAB_LYRIC_PACKAGES"] = packages;
                start.EnvironmentVariables["SPEAKTAB_LYRIC_INCLUDE_SYSTEM"] = includeSystem ? "1" : "0";
                start.EnvironmentVariables["SPEAKTAB_LYRIC_CACHE"] = cache;
                start.EnvironmentVariables["HF_HUB_OFFLINE"] = "1";
                start.EnvironmentVariables["TRANSFORMERS_OFFLINE"] = "1";
                start.EnvironmentVariables["HF_HUB_DISABLE_TELEMETRY"] = "1";
                string worker;
                using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SpeakTab.AudioLocalLyricRecognition.py"))
                {
                    if (stream == null) return empty;
                    using (var reader = new StreamReader(stream, Encoding.UTF8)) worker = reader.ReadToEnd();
                }
                using (var process = new Process { StartInfo = start })
                {
                    if (!process.Start()) return empty;
                    using (cancellationToken.Register(delegate
                    {
                        try { process.Kill(); }
                        catch (InvalidOperationException) { }
                        catch (Win32Exception) { }
                    }))
                    {
                        // Consume diagnostic output without exposing a recording's path or words.
                        process.BeginErrorReadLine();
                        // Write raw UTF-8 without a BOM regardless of the Windows console code page.
                        var script = new UTF8Encoding(false).GetBytes(worker);
                        using (Stream input = process.StandardInput.BaseStream) input.Write(script, 0, script.Length);
                        string result = process.StandardOutput.ReadToEnd();
                        process.WaitForExit();
                        cancellationToken.ThrowIfCancellationRequested();
                        if (process.ExitCode != 0 || String.IsNullOrWhiteSpace(result)) return empty;
                        var serializer = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };
                        return serializer.Deserialize<List<AudioLyricCue>>(result) ?? empty;
                    }
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            catch (Win32Exception) { }
            catch (InvalidOperationException) { }
            catch (ArgumentException) { }
            cancellationToken.ThrowIfCancellationRequested();
            return empty;
        }
    }
}

