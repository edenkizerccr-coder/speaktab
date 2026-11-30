using System;
using System.IO;
using System.Text;

namespace AccessibleGuitarTabReader {
    internal static class RepairedMusic {
        internal static string SavedReadingsRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saved Readings");
        internal static string Folder { get { return Path.Combine(SavedReadingsRoot, "Repaired Music"); } }
        static string Archive { get { return Path.Combine(SavedReadingsRoot, "AI Repairs"); } }
        static string Index { get { return Path.Combine(Archive, "Repaired Music index"); } }

        internal static string FindForSource(string source) {
            if (String.IsNullOrEmpty(source) || !Directory.Exists(Index)) return null;
            try {
                if (!Path.IsPathRooted(source)) return null;
                string original = Path.GetFullPath(source);
                string found = null;
                foreach (string owner in Directory.EnumerateFiles(Index, "*.musicxml.source")) {
                    if (new FileInfo(owner).Length > 4096 ||
                        !String.Equals(File.ReadAllText(owner, Encoding.UTF8), original, StringComparison.OrdinalIgnoreCase))
                        continue;
                    string score = Path.Combine(Folder, Path.GetFileNameWithoutExtension(owner));
                    if (!File.Exists(score)) continue;
                    if (found != null) return null;
                    found = score;
                }
                return found;
            } catch (IOException) { return null; }
              catch (UnauthorizedAccessException) { return null; }
              catch (ArgumentException) { return null; }
        }

        internal static bool IsMusicXml(string path) {
            string extension = Path.GetExtension(path ?? "");
            return extension.Equals(".musicxml", StringComparison.OrdinalIgnoreCase) || extension.Equals(".xml", StringComparison.OrdinalIgnoreCase);
        }

        internal static string Publish(string master, string source, bool replace) {
            if (!IsMusicXml(master)) return master;
            master = Path.GetFullPath(master);
            if (IsLibraryPath(master)) return master;
            Directory.CreateDirectory(Folder);
            Directory.CreateDirectory(Index);
            string original = Path.GetFullPath(String.IsNullOrWhiteSpace(source) ? master : source);
            string identity = original;
            bool fromLibrary = IsLibraryPath(original);
            if (fromLibrary) {
                string originalOwner = Path.Combine(Index, Path.GetFileName(original) + ".source");
                if (File.Exists(originalOwner) && new FileInfo(originalOwner).Length <= 4096) {
                    string known = File.ReadAllText(originalOwner, Encoding.UTF8);
                    if (Path.IsPathRooted(known)) identity = known;
                }
            }
            string stem = Path.GetFileNameWithoutExtension(fromLibrary ? original : identity).Trim().TrimEnd('.');
            if (stem.Length == 0) stem = "Repaired score";
            if (stem.Length > 120) stem = stem.Substring(0, 120).TrimEnd();
            string temporary = Path.Combine(Index, Guid.NewGuid().ToString("N") + ".tmp");
            try {
                File.Copy(master, temporary);
                string hash = PdfRepairCheckpoint.Hash(temporary);
                for (int copy = 1; ; copy++) {
                    string name = stem + (copy == 1 ? "" : " (" + copy + ")") + ".musicxml";
                    string path = Path.Combine(Folder, name);
                    string owner = Path.Combine(Index, name + ".source");
                    using (var claim = new FileStream(owner, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None)) {
                        string old;
                        using (var reader = new StreamReader(claim, Encoding.UTF8, true, 1024, true)) old = reader.ReadToEnd();
                        if (old.Length != 0 && !String.Equals(old, identity, StringComparison.OrdinalIgnoreCase)) continue;
                        bool exists = File.Exists(path);
                        bool same = exists && PdfRepairCheckpoint.Hash(path) == hash;
                        if (exists && old.Length == 0 && !same && !String.Equals(path, original, StringComparison.OrdinalIgnoreCase)) continue;
                        if (exists && !same && !replace) return master;
                        if (!exists) File.Move(temporary, path);
                        else if (!same) File.Replace(temporary, path, null);
                        string archivePrefix = Path.GetFullPath(Archive) + Path.DirectorySeparatorChar;
                        string link = Path.Combine(Index, name + ".origin");
                        if (master.StartsWith(archivePrefix, StringComparison.OrdinalIgnoreCase))
                            ComposerMusicXml.AtomicWrite(link, master.Substring(archivePrefix.Length));
                        if (old.Length == 0) {
                            byte[] value = Encoding.UTF8.GetBytes(identity);
                            claim.Position = 0;
                            claim.Write(value, 0, value.Length);
                        }
                        return path;
                    }
                }
            } finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }

        internal static string ImportReturned(string path) {
            string folder = Path.Combine(Archive, "Website return " + Guid.NewGuid().ToString("N").Substring(0, 8));
            Directory.CreateDirectory(folder);
            string master = Path.Combine(folder, Path.GetFileNameWithoutExtension(path) + ".musicxml");
            File.Copy(path, master);
            return master;
        }

        internal static string ConversionMaster(string path) {
            if (!IsLibraryPath(path)) return path;
            string origin = RepairOrigin(path);
            return origin != path && PdfRepairCheckpoint.Hash(origin) == PdfRepairCheckpoint.Hash(path) ? origin : ImportReturned(path);
        }

        internal static string PublishOrKeep(string path, string source, bool replace) {
            try { return Publish(path, source, replace); }
            catch (IOException) { return path; }
            catch (UnauthorizedAccessException) { return path; }
        }

        internal static bool IsLibraryPath(string path) {
            return !String.IsNullOrWhiteSpace(path) && String.Equals(Path.GetDirectoryName(Path.GetFullPath(path)), Path.GetFullPath(Folder), StringComparison.OrdinalIgnoreCase);
        }

        internal static string RepairOrigin(string path) {
            if (!IsLibraryPath(path)) return path;
            try {
                string link = Path.Combine(Index, Path.GetFileName(path) + ".origin");
                if (File.Exists(link) && new FileInfo(link).Length <= 4096) {
                    string root = Path.GetFullPath(Archive) + Path.DirectorySeparatorChar;
                    string original = Path.GetFullPath(Path.Combine(root, File.ReadAllText(link, Encoding.UTF8)));
                    if (original.StartsWith(root, StringComparison.OrdinalIgnoreCase) && File.Exists(original)) return original;
                }
            } catch (IOException) { }
              catch (UnauthorizedAccessException) { }
              catch (ArgumentException) { }
            return path;
        }

        internal static string NoticePath(string path) {
            if (!IsLibraryPath(path)) return path + ".repair-notice.txt";
            string origin = RepairOrigin(path);
            if (origin != path) return origin + ".repair-notice.txt";
            Directory.CreateDirectory(Index);
            return Path.Combine(Index, Path.GetFileName(path) + ".repair-notice.txt");
        }
    }
}
