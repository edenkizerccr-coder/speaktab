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
        const string exact = "https://www.gotabs.com/example-artist/example-song-tab";
        Check(HasSong("Example Song Guitar Tab - Example Artist", exact,
            "Example Artist", "Example Song"), "Exact artist and title result accepted");
        Check(HasSong("Example Song Guitar Tab - Example Artist", exact,
            "Example Song by Example Artist", ""), "Natural one-field query accepted");
        Check(!HasSong("Example Song Guitar Tab - Other Artist",
            "https://www.gotabs.com/other-example-artist/example-song-tab",
            "Example Artist", "Example Song"), "Different artist rejected");
        Check(!HasSong("Example Song Part Two - Example Artist",
            "https://www.gotabs.com/example-artist/example-song-part-two-tab",
            "Example Artist", "Example Song"), "Longer distinct title rejected");
        Check(HasSong("Example Song Tab by Example Artist", "https://example.com/tab/example",
            "Example Artist", "Example Song"), "Generic title relationship accepted");
        Check(HasSong("Example Artist - Example Song - Guitar Pro tab",
            "https://gtptabs.com/tabs/1/example-artist/example-song.html",
            "Example Artist", "Example Song"), "Structured catalog route accepted");
        Check(!HasSong("Example Artist - Example Song - Guitar Pro tab",
            "https://gtptabs.com/tabs/1/example-artist/example-song.html",
            "Example Artist", "Example Song Again"), "Unrelated longer request rejected");
        Check(KnownIncomplete("https://www.gotabs.com/example-artist/example-song-excerpt"),
            "URL explicitly marked excerpt excluded");
        Check(KnownIncomplete("https://example.com/music/preview/example-song"),
            "URL explicitly marked preview excluded");
        Check(!KnownIncomplete(exact), "Ordinary song page remains eligible");
        const string shortTab = "e|--0--|\nB|--1--|\nG|--0--|\nD|--2--|\nA|--3--|\nE|-----|";
        var shortPage = new SongDownloadPage {
            Url = exact, ChartText = shortTab, Material = "Tab text" };
        Check(!ShortContent("Example Song", exact, shortPage),
            "Short arrangement is not presumed incomplete from measure count");
        Check(ShortContent("Example Song preview", exact, shortPage),
            "Preview-labelled title is excluded");
        shortPage.Material = "Tab excerpt";
        Check(ShortContent("Example Song", exact, shortPage),
            "Excerpt-labelled material is excluded");
    }
}
