using System;
using System.Reflection;
using AccessibleGuitarTabReader;

internal static class SearchRelevanceProbe
{
    private static readonly MethodInfo Match = typeof(TabSearchForm).GetMethod(
        "MatchesRequestedSong", BindingFlags.NonPublic | BindingFlags.Static);
    private static readonly MethodInfo Incomplete = typeof(TabSearchForm).GetMethod(
        "IsKnownIncompleteSource", BindingFlags.NonPublic | BindingFlags.Static);
    private static readonly MethodInfo IncompleteContent = typeof(TabSearchForm).GetMethod(
        "IsKnownIncompleteSongContent", BindingFlags.NonPublic | BindingFlags.Static);

    private static bool HasSong(string title, string url, string artist, string song)
    {
        return (bool)Match.Invoke(null, new object[] { title, url, artist, song });
    }

    private static bool KnownIncomplete(string url)
    {
        return (bool)Incomplete.Invoke(null, new object[] { url });
    }

    private static bool ShortContent(string title, string url, SongDownloadPage page)
    {
        return (bool)IncompleteContent.Invoke(null, new object[] { title, url, page });
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception(name);
        Console.WriteLine("PASS: " + name);
    }

    private static void Main()
    {
        Check(Match != null, "Artist and song relevance gate exists");
        Check(Incomplete != null && IncompleteContent != null,
            "Excerpt and preview coverage gates exist");
        const string exact = "https://www.gotabs.com/artist-name/song-title-tab";
        Check(HasSong("Song Title Guitar Tab - Artist Name", exact,
            "Artist Name", "Song Title"), "Exact artist and title result accepted");
        Check(HasSong("Song Title Guitar Tab - Artist Name", exact,
            "Song Title by Artist Name", ""), "Natural one-field query accepted");
        Check(!HasSong("Song Title Guitar Tab - Other Artist",
            "https://www.gotabs.com/other-artist/song-title-tab",
            "Artist Name", "Song Title"), "Different artist rejected");
        Check(!HasSong("Song Title Part Two - Artist Name",
            "https://www.gotabs.com/artist-name/song-title-part-two-tab",
            "Artist Name", "Song Title"), "Longer distinct title rejected");
        Check(HasSong("Song Title Tab by Artist Name", "https://example.com/tab/835",
            "Artist Name", "Song Title"), "Generic title relationship accepted");
        Check(HasSong("Artist Name - Song Title - Guitar Pro tab",
            "https://gtptabs.com/tabs/1/artist-name/song-title.html",
            "Artist Name", "Song Title"), "Structured catalog route accepted");
        Check(!HasSong("Artist Name - Song Title - Guitar Pro tab",
            "https://gtptabs.com/tabs/1/artist-name/song-title.html",
            "Artist Name", "Song Title Again"), "Unrelated longer request rejected");
        Check(KnownIncomplete("https://www.gotabs.com/artist-name/song-title-excerpt"),
            "URL explicitly marked excerpt excluded");
        Check(KnownIncomplete("https://example.com/music/preview/song-title"),
            "URL explicitly marked preview excluded");
        Check(!KnownIncomplete(exact), "Ordinary song page remains eligible");
        const string shortTab = "e|--0--|\nB|--1--|\nG|--0--|\nD|--2--|\nA|--3--|\nE|-----|";
        var shortPage = new SongDownloadPage {
            Url = exact, ChartText = shortTab, Material = "Tab text" };
        Check(!ShortContent("Song Title", exact, shortPage),
            "Short arrangement is not presumed incomplete from measure count");
        Check(ShortContent("Song Title preview", exact, shortPage),
            "Preview-labelled title is excluded");
        shortPage.Material = "Tab excerpt";
        Check(ShortContent("Song Title", exact, shortPage),
            "Excerpt-labelled material is excluded");
    }
}
