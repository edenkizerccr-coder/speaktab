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
        const string exact = "https://www.gotabs.com/north-band/harbor-song-tab";
        Check(HasSong("Harbor Song Guitar Tab - North Band", exact,
            "North Band", "Harbor Song"), "Exact artist and title result accepted");
        Check(HasSong("Harbor Song Guitar Tab - North Band", exact,
            "Harbor Song by North Band", ""), "Natural one-field query accepted");
        Check(!HasSong("Harbor Song Guitar Tab - South Band",
            "https://www.gotabs.com/south-band/harbor-song-tab",
            "North Band", "Harbor Song"), "Different artist rejected");
        Check(!HasSong("Harbor Song Part Two - North Band",
            "https://www.gotabs.com/north-band/harbor-song-part-two-tab",
            "North Band", "Harbor Song"), "Longer distinct title rejected");
        Check(HasSong("Harbor Song Tab by North Band", "https://example.com/tab/835",
            "North Band", "Harbor Song"), "Generic title relationship accepted");
        Check(HasSong("North Band - Harbor Song - Guitar Pro tab",
            "https://gtptabs.com/tabs/1/north-band/harbor-song.html",
            "North Band", "Harbor Song"), "Structured catalog route accepted");
        Check(!HasSong("North Band - Harbor Song - Guitar Pro tab",
            "https://gtptabs.com/tabs/1/north-band/harbor-song.html",
            "North Band", "Harbor Song Again"), "Unrelated longer request rejected");
        Check(KnownIncomplete("https://www.gotabs.com/north-band/harbor-song-excerpt"),
            "URL explicitly marked excerpt excluded");
        Check(KnownIncomplete("https://example.com/music/preview/harbor-song"),
            "URL explicitly marked preview excluded");
        Check(!KnownIncomplete(exact), "Ordinary song page remains eligible");
        const string shortTab = "e|--0--|\nB|--1--|\nG|--0--|\nD|--2--|\nA|--3--|\nE|-----|";
        var shortPage = new SongDownloadPage {
            Url = exact, ChartText = shortTab, Material = "Tab text" };
        Check(!ShortContent("Harbor Song", exact, shortPage),
            "Short arrangement is not presumed incomplete from measure count");
        Check(ShortContent("Harbor Song preview", exact, shortPage),
            "Preview-labelled title is excluded");
        shortPage.Material = "Tab excerpt";
        Check(ShortContent("Harbor Song", exact, shortPage),
            "Excerpt-labelled material is excluded");
    }
}