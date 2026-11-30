using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AccessibleGuitarTabReader
{
    // Discovery and importing are separate: a useful lesson/video page need not
    // be an importable arrangement, and discovery never changes the active score.
    internal static class LessonSourceSearch
    {
        public static async Task<string> FindAsync(string key,string query,CancellationToken token)
        {
            if(String.IsNullOrWhiteSpace(query) || query.Length>900)
                return "Supply a focused song-source or guitar-lesson search of at most 900 characters.";
            token.ThrowIfCancellationRequested();
            string prompt="Find useful public alternate arrangements, tab/chord sources, or guitar lesson pages/videos for: "+query+
                "\nGive source links and distinguish the song/artist, arrangement, tuning/capo and free versus account/paid access when verified. Different versions are references, not corrections to the loaded file. For videos, use only verified accessible page text or captions; label metadata-only results and unverified captions. Never claim to have watched, heard, transcribed, or verified a video's musical performance. Do not invent notation or bypass access restrictions.";
            string result=await GuitarReferenceSearch.FindAsync(key,prompt,token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            return result+"\nDiscovery only: no file has been imported and the loaded arrangement is unchanged. Video links do not establish that video audio was heard or transcribed; only explicitly verified accessible text/captions may support an explanation.";
        }

        public static async Task<LessonReference> LoadUrlAsync(string url,CancellationToken token)
        {
            Uri address;
            if(!Uri.TryCreate(url,UriKind.Absolute,out address) || !SongDownloads.IsPublicWebAddress(address))
                throw new InvalidOperationException("Use a public HTTPS music-file or chart-page address.");
            if(!SearchSourcePolicy.CanTryImport(address.AbsoluteUri))
                throw new InvalidOperationException("That source is available for discovery but is not supported for direct import. Choose an accessible tab/chart file or attach a local export.");
            token.ThrowIfCancellationRequested();

            // InspectAsync performs manual redirect handling, public-address DNS
            // checks at each hop, content checks, download limits and timeouts.
            var page=await SongDownloads.InspectAsync(address.AbsoluteUri,token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            if(page==null || !SearchSourcePolicy.CanTryImport(page.Url))
                throw new InvalidOperationException("The source redirected to a location that is not supported for direct import.");
            string failure=null;
            bool usable=await Task.Run(()=>SongImportCheck.CheckFile(page,out failure),token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            if(!usable)throw new InvalidOperationException("The source did not produce an importable reference: "+failure);

            var finalAddress=new Uri(page.Url);
            string name=Uri.UnescapeDataString(Path.GetFileNameWithoutExtension(finalAddress.AbsolutePath));
            string title="Lesson reference - "+finalAddress.Host+(String.IsNullOrWhiteSpace(name)?"":" - "+name);
            string folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Saved Readings","Lesson References");
            // Save uses CreateNew and a unique suffix, preserving existing music
            // and retaining a .source.txt provenance note beside the new file.
            string path=SongDownloads.Save(page,title,folder,page.FileBytes==null);
            token.ThrowIfCancellationRequested();
            return await LessonReference.LoadAsync(path,token).ConfigureAwait(false);
        }
    }
}
