using System;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    internal static class AudioNativeLibrary
    {
        // Resolve dependencies from Windows, never from the cache or current directory.
        private const uint LoadLibrarySearchSystem32 = 0x00000800;

        internal static IntPtr Load(string name)
        {
            byte[] expected;
            using (Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream(name + ".gz"))
            {
                if (resource == null) throw new InvalidOperationException("Missing embedded audio component: " + name);
                using (var gzip = new GZipStream(resource, CompressionMode.Decompress))
                using (var output = new MemoryStream())
                {
                    gzip.CopyTo(output);
                    expected = output.ToArray();
                }
            }
            string version;
            using (var hash = SHA256.Create())
                version = BitConverter.ToString(hash.ComputeHash(expected)).Replace("-", "");
            string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SpeakTab", "AudioRuntime", version);
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, name);
            using (FileStream verified = OpenVerified(path, expected))
            {
                IntPtr module = LoadLibraryEx(verified.Name, IntPtr.Zero, LoadLibrarySearchSystem32);
                if (module == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
                return module;
            }
        }

        // Keep the verified copy read-locked until Windows has mapped it.
        internal static FileStream OpenVerified(string path, byte[] expected)
        {
            // Serialize publication across independent Reader processes, including
            // replacing a corrupt copy that another process would otherwise open.
            using (var mutex = new Mutex(false, @"Local\SpeakTab.AudioRuntime.CacheUpdate"))
            {
                bool entered;
                try { entered = mutex.WaitOne(TimeSpan.FromSeconds(15)); }
                catch (AbandonedMutexException) { entered = true; }
                if (!entered) throw new IOException("Timed out waiting for the audio component cache.");
                try { return PublishAndVerify(path, expected); }
                finally { mutex.ReleaseMutex(); }
            }
        }

        private static FileStream PublishAndVerify(string path, byte[] expected)
        {
            FileStream file = OpenMatching(path, expected);
            if (file != null) return file;
            string pending = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var output = new FileStream(pending, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    output.Write(expected, 0, expected.Length);
                try
                {
                    if (File.Exists(path)) File.Replace(pending, path, null);
                    else File.Move(pending, path);
                }
                catch (IOException)
                {
                    // Another Reader may have published and locked the same component.
                    file = OpenMatching(path, expected);
                    if (file != null) return file;
                    throw;
                }
                file = OpenMatching(path, expected);
                if (file == null) throw new InvalidDataException("Could not verify the cached audio component.");
                return file;
            }
            finally { File.Delete(pending); }
        }

        private static FileStream OpenMatching(string path, byte[] expected)
        {
            FileStream file;
            try { file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read); }
            catch (FileNotFoundException) { return null; }
            bool matches = false;
            try
            {
                if (file.Length != expected.Length) return null;
                byte[] buffer = new byte[65536];
                int offset = 0;
                int count;
                while ((count = file.Read(buffer, 0, buffer.Length)) != 0)
                {
                    for (int i = 0; i < count; ++i)
                        if (buffer[i] != expected[offset + i]) return null;
                    offset += count;
                }
                matches = offset == expected.Length;
                if (matches) file.Position = 0;
                return matches ? file : null;
            }
            finally { if (!matches) file.Dispose(); }
        }

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr LoadLibraryEx(string path, IntPtr file, uint flags);
    }
}
