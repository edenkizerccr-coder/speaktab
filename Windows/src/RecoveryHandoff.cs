using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace AccessibleGuitarTabReader
{
    public static class RecoveryHandoff
    {
        public const string TeacherInstructions="\nRECOVERY FOLLOW-THROUGH: A failed recovery is a diagnostic handoff, not proof that a PDF cannot be interpreted. Read the actual recovery status, exact missing source pages/measures, validation reason and retained-work paths. Explain which method failed and keep useful recovered material available for review. A connection interruption is not an unreadable image; a rejected playable encoding is not a verified wrong source. Continue within the student's current requested recovery through the configured assistant, preserving completed pages. Do not blindly resend the whole PDF, repeat completed pages, or start an unbounded retry after a transport failure. Continue with the existing find_lesson_material or search_guitar_reference tools: research the original creator and title for a legitimate matching Guitar Pro, MusicXML or other supported score, or a documented conversion method. Search only the minimal public title/creator and format question, never the private score or full repair reading. Confirm source arrangement, instrument/part, tuning/capo and coverage before using another file. Another arrangement is an alternative reference and must not silently replace the requested arrangement; get agreement before substituting it unless the student has already delegated choosing a better arrangement. A discovered converter is research, not an integrated or completed conversion. Do not claim to have run a converter or visually verified a score without a successful available tool result. Third-party converters and protected account exports use their normal controls and actual available capabilities. If a required capability is unavailable, explain the exact necessary user step and retain the recovery goal. Use get_current_reading for the latest conversational recovery result. Never call a partial review a finished repair.\n";

        public static bool IsFatal(Exception error)
        {
            return error is OutOfMemoryException||error is StackOverflowException||error is AccessViolationException||error is ThreadAbortException;
        }

        public static string Describe(RepairResult result,string source,string folder,string checkpoints,string stage,Exception error)
        {
            var text=new StringBuilder("RECOVERY NEXT STEPS\r\n");
            text.AppendLine("Source: "+(String.IsNullOrWhiteSpace(source)?"not selected":source));
            if(!String.IsNullOrWhiteSpace(stage))text.AppendLine("Last step: "+stage);
            string evidence=(result==null?"":(result.Validation??"")+" "+(result.MissingRanges??"")+" "+(result.Warnings??""));
            if(error!=null)evidence+=" "+error.GetType().Name+": "+error.Message+" "+error.GetBaseException().Message;
            bool signIn=error is ChatGptSignInRequiredException;
            bool stopped=error is OperationCanceledException||Regex.IsMatch(evidence,@"\b(?:cancelled|canceled|timed out|timeout)\b",RegexOptions.IgnoreCase);
            bool connection=error is HttpRequestException||error is WebException||Regex.IsMatch(evidence,@"\b(?:HttpRequestException|WebException|SocketException|TLS|SSL|decryption|transport|certificate)\b|\bHTTP\s*\d{3}\b|\b(?:connection|network|socket)\s+(?:failed|failure|closed|reset|error|interrupted)\b",RegexOptions.IgnoreCase);
            bool providerStopped=error is IncompleteModelResponseException||Regex.IsMatch(evidence,@"\b(?:max_output_tokens|response incomplete|did not finish this section)\b",RegexOptions.IgnoreCase);
            bool eligible=error==null&&result!=null&&result.CanApply;
            if(signIn)text.AppendLine("Your ChatGPT connection needs to be renewed before repair can continue. This does not establish that the source image is unreadable.");
            else if(connection)text.AppendLine("The connection or provider request failed. This does not establish that the source image is unreadable.");
            else if(stopped)text.AppendLine("Recovery was interrupted, cancelled or timed out. This does not establish that the source image is unreadable.");
            else if(providerStopped)text.AppendLine("The assistant stopped before finishing its response. This does not establish that the source image is unreadable.");
            else if(error!=null)text.AppendLine("Recovery stopped before a usable replacement could be established. See the actual failure below; this is not proof that all recovery methods will fail.");
            else if(eligible)text.AppendLine("The reader accepted the returned structure. This does not establish musical accuracy. If something seems wrong, try AI help if available, or work with a musician or someone who can help correct it.");
            else if(result!=null&&result.TextOnly)text.AppendLine("The returned text can be read in the Reader, but it has no verified chords, notes, beats or measures. This is not a playable score. Compare its words with the original.");
            else if(result!=null&&result.Importable)text.AppendLine("A readable review copy was recovered, but the entire requested scope remains incomplete or unconfirmed.");
            else if(result!=null&&!String.IsNullOrWhiteSpace(result.Content))text.AppendLine("The reader rejected the returned playable score structure. This is not proof that the original notation cannot be interpreted.");
            else text.AppendLine("No dependable playable replacement was established by this attempt. The failed method is not proof that all recovery methods will fail.");
            if(result!=null){
                if(!String.IsNullOrWhiteSpace(result.Coverage))text.AppendLine("Reported coverage: "+result.Coverage);
                text.AppendLine("Unfinished source range: "+(String.IsNullOrWhiteSpace(result.MissingRanges)?result.CompleteRequestedScope?"none reported; structural acceptance still needs checking":"not identified by the assistant; do not assume the entire source was recovered":result.MissingRanges));
                if(!String.IsNullOrWhiteSpace(result.Validation))text.AppendLine("Reader check: "+result.Validation);
                if(!String.IsNullOrWhiteSpace(result.Warnings))text.AppendLine("Recovery cautions: "+result.Warnings);
            }
            if(error!=null)text.AppendLine("Actual failure: "+error.GetType().Name+": "+error.Message+(error.GetBaseException()!=error?" Cause: "+error.GetBaseException().GetType().Name+": "+error.GetBaseException().Message:""));
            if(!eligible)text.AppendLine("No complete repaired score was applied. Original and current reading preserved.");
            if(!String.IsNullOrWhiteSpace(folder))text.AppendLine("Recovery reading and next steps: "+folder);
            if(!String.IsNullOrWhiteSpace(checkpoints)){
                text.AppendLine("Retained page work: "+checkpoints);
                if(Directory.Exists(checkpoints)){
                    var retained=new List<string>();foreach(string path in Directory.GetFiles(checkpoints,"*-reading.txt")){retained.Add(path);if(retained.Count==3)break;}
                    foreach(string path in retained)text.AppendLine("Saved page reading: "+path);
                    if(File.Exists(Path.Combine(checkpoints,"progress.txt")))text.AppendLine("Saved page progress: "+Path.Combine(checkpoints,"progress.txt"));
                    bool detailed=Directory.GetFiles(checkpoints,"*-detail-views.pdf").Length>0;
                    bool encoding=Directory.GetFiles(checkpoints,"*-encoding-rejected-response.json").Length>0;
                    int originals=0;foreach(string path in Directory.GetFiles(checkpoints,"*-response.json"))if(Regex.IsMatch(Path.GetFileName(path),@"^page-\d+-response\.json$"))originals++;
                    if(originals>0)text.AppendLine("Automatic source-page responses saved: "+originals+". Coverage is reported above; a received response alone does not prove complete recovery.");
                    if(encoding)text.AppendLine("Automatic formatting method: one bounded tab-format correction was prepared; "+(Directory.GetFiles(checkpoints,"*-encoding-correction-response.json").Length>0?"a correction response was received.":"no correction response was saved."));
                    if(detailed)text.AppendLine("Automatic visual method: overlapping enlarged detail views were prepared; "+(Directory.GetFiles(checkpoints,"*-detail-response.json").Length>0?"a detail response was received.":"no detail response was saved."));
                }
            }
            string savedProgress=String.IsNullOrWhiteSpace(checkpoints)?null:Path.Combine(checkpoints,PdfRepairCheckpoint.FileName);
            bool hasSavedProgress=savedProgress!=null&&File.Exists(savedProgress);
            if(hasSavedProgress)text.AppendLine("Saved PDF repair progress: "+savedProgress+". Copy saved repair path keeps this location. To reopen later, choose Load saved PDF repair. Loading sends nothing; Continue unfinished repair explicitly sends only unprocessed passages. Already processed passages, including partial ones, are kept; review their reported gaps separately.");
            if(signIn)text.AppendLine("Next step: choose Connect or reconnect ChatGPT in this repair window, finish browser sign-in and return. Your selected file and request stay in place. Reconnecting does not send the PDF. Review retained page progress, then choose Continue unfinished repair when available.");
            else if(eligible)text.AppendLine("Next step: read the coverage and hear the music. If something seems wrong, try available AI help or work with a musician or someone who can help correct it.");
            else if(result!=null&&result.TextOnly)text.AppendLine("Next step: open the returned text in the Reader with its named Open control. Ctrl+1 reads the text. To ask ChatGPT for a new accompaniment, request chord suggestions separately; suggestions are not source chords.");
            else if(hasSavedProgress)text.AppendLine("Next step: review the stop reason and saved music. Choose Continue unfinished repair if unprocessed passages remain. If every passage was processed, review unresolved gaps or separate page files; continuation does not automatically repeat them.");
            else if(connection||stopped||providerStopped)text.AppendLine("Next step: review retained pages and restore the connection or finish the interrupted response. Prepare only the named unfinished pages or passage for a focused continuation; do not automatically resend the entire file or completed pages.");
            else if(Regex.IsMatch(evidence,@"cannot be combined|formats differ|part identities differ",RegexOptions.IgnoreCase))text.AppendLine("Next step: review the separate saved page files and their part/format differences. Do not discard the recovered pages or call the combined reading complete.");
            else if(String.Equals(result==null?"":result.SourceNotation,"unsupported",StringComparison.OrdinalIgnoreCase))text.AppendLine("Next step: retain the original notation and descriptive reading. Research a matching supported score or a documented conversion method that preserves the original string count and parts; do not pad or remove strings.");
            else text.AppendLine("Next method: use the original creator and title to look for a legitimate matching Guitar Pro, MusicXML or other supported score, or research a documented conversion method. Compare the exact arrangement, part, tuning and coverage. Keep a different arrangement as an optional reference unless the student has already delegated choosing a better arrangement or agrees to substitute it.");
            if(!eligible&&!signIn&&!hasSavedProgress){
                text.AppendLine("In Send to AI, you can select another configured file-capable model and press F5 for the selected source. For a continuation, select an excerpt containing the unfinished range and keep completed page files; there is no automatic whole-file resend.");
                text.AppendLine("For another supported score, use File > Find song tabs and chord charts (F2) with the song and artist, then choose the intended arrangement, part and supplied tuning; seek help if unsure. The teacher can also research the original creator or conversion method with its existing music-source tools. A converter link is not a completed or integrated conversion.");
            }
            return text.ToString().TrimEnd();
        }

        public static string Save(RepairResult result,string source,string folder,string checkpoints,string stage,Exception error)
        {
            string report=Describe(result,source,folder,checkpoints,stage,error);
            var destinations=new List<string>();if(!String.IsNullOrWhiteSpace(folder))destinations.Add(folder);
            if(!String.IsNullOrWhiteSpace(checkpoints)&&!String.Equals(checkpoints,folder,StringComparison.OrdinalIgnoreCase))destinations.Add(checkpoints);
            foreach(string destination in destinations){
                try{Directory.CreateDirectory(destination);File.WriteAllText(Path.Combine(destination,"Recovery next steps.txt"),report,new UTF8Encoding(false));}
                catch(IOException ex){report+="\r\nThe next-step report could not be saved at "+destination+": "+ex.Message;}
                catch(UnauthorizedAccessException ex){report+="\r\nThe next-step report could not be saved at "+destination+": "+ex.Message;}
            }
            return report;
        }
    }
}
