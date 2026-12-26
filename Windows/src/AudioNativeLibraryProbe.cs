using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using AccessibleGuitarTabReader;

internal static class AudioNativeLibraryProbe
{
    private static readonly MethodInfo OpenVerified = typeof(ReaderForm).Assembly
        .GetType("AccessibleGuitarTabReader.AudioNativeLibrary", true)
        .GetMethod("OpenVerified", BindingFlags.NonPublic | BindingFlags.Static);

    private static void CheckCopy(string path, byte[] bytes)
    {
        using (var file = (FileStream)OpenVerified.Invoke(null, new object[] { path, bytes }))
        {
            using (var copy = new MemoryStream())
            {
                file.CopyTo(copy);
                if (!bytes.SequenceEqual(copy.ToArray()))
                    throw new InvalidDataException("The returned file differs from the embedded contents.");
            }
            try
            {
                using (File.Open(path, FileMode.Open, FileAccess.Write, FileShare.ReadWrite)) { }
            }
            catch (IOException) { return; }
            throw new InvalidDataException("The file can be modified while the loader is using it.");
        }
    }

    public static int Main()
    {
        string directory = Path.Combine(Path.GetTempPath(), "SpeakTab-AudioCacheTest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "test.dat");
        byte[] expected = { 1, 5, 9, 2 };
        try
        {
            Parallel.For(0, 12, delegate(int i) { CheckCopy(path, expected); });
            File.WriteAllBytes(path, new byte[] { 1, 5, 9, 3 });
            Parallel.For(0, 12, delegate(int i) { CheckCopy(path, expected); });
            Console.WriteLine("Concurrent opens and repair of a same-size stale cache entry passed.");
            return 0;
        }
        finally
        {
            File.Delete(path);
            Directory.Delete(directory);
        }
    }
}
