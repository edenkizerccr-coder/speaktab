using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using AccessibleGuitarTabReader;

internal static class VoiceSongSearchProbe
{
    static void Check(bool condition,string description)
    {
        if(!condition)throw new Exception(description);
        Console.WriteLine("PASS: "+description);
    }
    static string Act(ReaderForm reader,string name,object args,CancellationToken token)
    {
        var method=typeof(ReaderForm).GetMethod("HandleLiveLessonActionAsync",BindingFlags.NonPublic|BindingFlags.Instance);
        var task=(Task<string>)method.Invoke(reader,new object[]{name,new JavaScriptSerializer().Serialize(args),"",token});
        return task.GetAwaiter().GetResult();
    }
    static void Set(ReaderForm reader,string name,object value)
    {
        typeof(ReaderForm).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(reader,value);
    }
    static int Main()
    {
        try
        {
            var config=new JavaScriptSerializer().DeserializeObject(new JavaScriptSerializer().Serialize(LiveGuitarTeacher.SessionConfiguration("marin","No song loaded."))) as Dictionary<string,object>;
            var session=config["session"] as Dictionary<string,object>;
            bool search=false,choose=false,ultimate=false;
            foreach(object entry in (object[])session["tools"])
            {
                var tool=entry as Dictionary<string,object>;
                string name=Convert.ToString(tool["name"]);
                if(name=="search_song")
                {
                    var parameters=tool["parameters"] as Dictionary<string,object>;
                    var properties=parameters["properties"] as Dictionary<string,object>;
                    search=properties.ContainsKey("song_title") && properties.ContainsKey("artist");
                }
                if(name=="open_song_option")choose=true;
                if(name=="open_ultimate_guitar_search")ultimate=true;
            }
            Check(search && choose && ultimate,"Live teacher exposes search, explicit numbered choice and browser-only Ultimate Guitar tools");

            // This route runs without a live API, microphone, browser, search window or user files.
            var reader=(ReaderForm)FormatterServices.GetUninitializedObject(typeof(ReaderForm));
            Set(reader,"lessonSongOptions",new List<VoiceSongOption>());
            string receivedArtist=null,receivedSong=null;
            int searches=0,opens=0;
            VoiceSongOption openedOption=null;
            var option=new VoiceSongOption {Title="Complete synthetic fixture",Url="https://example.com/complete-tab",Material="Tab text",Coverage="Synthetic full-score fixture",IsFullSong=true,CheckedPage=new SongDownloadPage{Url="https://example.com/complete-tab",ChartText="Fixture"}};
            var unverified=new VoiceSongOption {Title="Unverified synthetic fixture",Url="https://example.org/example-artist/example-song-tab",Material="Tab text",Coverage="Full-song coverage unverified",IsFullSong=false,CheckedPage=new SongDownloadPage{Url="https://example.org/example-artist/example-song-tab",ChartText="Fixture"}};
            var excerpt=new VoiceSongOption {Title="Marked song excerpt",Url="https://www.gotabs.com/example-artist/example-song-excerpt",Material="Tab text",Coverage="Known short excerpt",IsFullSong=false,CheckedPage=new SongDownloadPage{Url="https://www.gotabs.com/example-artist/example-song-excerpt",ChartText="Fixture"}};
            var redirectedExcerpt=new VoiceSongOption {Title="Redirected example song excerpt",Url="https://example.net/music-link",Material="Tab text",Coverage="Known short excerpt",IsFullSong=false,CheckedPage=new SongDownloadPage{Url="https://www.gotabs.com/example-artist/example-song-excerpt",ChartText="Fixture"}};
            Set(reader,"lessonSongSearchOverride",new Func<string,string,CancellationToken,Task<List<VoiceSongOption>>>((artist,song,token)=>{searches++;receivedArtist=artist;receivedSong=song;return Task.FromResult(new List<VoiceSongOption>{option,unverified,excerpt,redirectedExcerpt});}));
            Set(reader,"lessonSongOpenOverride",new Func<VoiceSongOption,string>(selected=>{opens++;openedOption=selected;return "Opened fixture";}));
            string listed=Act(reader,"search_song",new{artist=" Example Artist ",song_title=" Example Song "},CancellationToken.None);
            Check(searches==1 && receivedArtist=="Example Artist" && receivedSong=="Example Song" && listed.Contains("Option 1") && listed.Contains("coverage unverified") && opens==0,"Spoken example request returns numbered checked options with coverage caveat and no auto-open");
            Check(Act(reader,"open_song_option",new{option=5},CancellationToken.None).Contains("not in the current") && opens==0,"Unlisted voice choice cannot open music");
            Check(Act(reader,"open_song_option",new{option=3},CancellationToken.None).Contains("known short excerpt") && opens==0,"A known short excerpt cannot open");
            Check(Act(reader,"open_song_option",new{option=4},CancellationToken.None).Contains("known short excerpt") && opens==0,"A redirect to a known short excerpt cannot open");
            Check(Act(reader,"open_song_option",new{option=2},CancellationToken.None)=="Opened fixture" && opens==1 && openedOption==unverified,"Explicitly chosen coverage-unverified music can open with a prior caveat");
            Check(Act(reader,"open_song_option",new{option=1},CancellationToken.None)=="Opened fixture" && opens==2 && openedOption==option,"Explicit spoken choice reaches the correct checked option");
            Check(Act(reader,"search_song",new{artist="",song_title=""},CancellationToken.None).Contains("Say a song title") && searches==1,"Empty voice request cannot launch search");
            Check(Act(reader,"search_song",new{artist=new string('x',201),song_title="Example Song"},CancellationToken.None).Contains("200 characters") && searches==1,"Oversized voice request cannot launch search");
            using(var cancelled=new CancellationTokenSource())
            {
                cancelled.Cancel();bool stopped=false;
                try{Act(reader,"search_song",new{artist="Example Artist",song_title="Example Song"},cancelled.Token);}catch(OperationCanceledException){stopped=true;}
                Check(stopped && searches==1,"Cancelled lesson cannot launch song search");
            }
            Set(reader,"lessonSongSearchOverride",new Func<string,string,CancellationToken,Task<List<VoiceSongOption>>>((artist,song,token)=>Task.FromResult(new List<VoiceSongOption>())));
            string unavailable=Act(reader,"search_song",new{artist="Example Artist",song_title="Example Song"},CancellationToken.None);
            Check(unavailable.Contains("No importable arrangement") && unavailable.Contains("Say open Ultimate Guitar search"),"No public match gives an honest spoken browser option");
            Console.WriteLine("Voice song search checks passed. No network, audio, browser or private music was used.");
            return 0;
        }
        catch(Exception error){Console.WriteLine("FAIL: "+error.GetBaseException());return 1;}
    }
}
