using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using System.Drawing;

namespace AccessibleGuitarTabReader
{
    public static class WindowsReaderVoice
    {
        public static async Task SpeakAsync(string text, CancellationToken token, int rate = 2)
        {
            token.ThrowIfCancellationRequested();
            using (var speech = new System.Speech.Synthesis.SpeechSynthesizer())
            {
                var finished = new TaskCompletionSource<bool>();
                speech.SpeakCompleted += delegate(object sender, System.Speech.Synthesis.SpeakCompletedEventArgs e)
                {
                    if (e.Cancelled || token.IsCancellationRequested) finished.TrySetCanceled();
                    else if (e.Error != null) finished.TrySetException(e.Error);
                    else finished.TrySetResult(true);
                };
                speech.Rate=Math.Max(-10,Math.Min(10,rate));
                speech.SetOutputToDefaultAudioDevice();
                speech.SpeakAsync(text ?? String.Empty);
                using (token.Register(delegate { speech.SpeakAsyncCancelAll(); }))
                    await finished.Task;
            }
        }
    }

    public sealed class ReaderMicrophoneSettings
    {
        public bool RequireWakeWord;
        internal static string StoragePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AccessibleGuitarTabReader","reader-microphone.json");
        public static ReaderMicrophoneSettings Load() { try { return new JavaScriptSerializer().Deserialize<ReaderMicrophoneSettings>(File.ReadAllText(StoragePath))??new ReaderMicrophoneSettings(); } catch { return new ReaderMicrophoneSettings(); } }
        public void Save() {
            Directory.CreateDirectory(Path.GetDirectoryName(StoragePath));string temporary=StoragePath+".tmp";
            File.WriteAllText(temporary,new JavaScriptSerializer().Serialize(this));
            if(File.Exists(StoragePath))File.Replace(temporary,StoragePath,null);else File.Move(temporary,StoragePath);
        }
    }
    public sealed class VoicePreferences
    {
        public string Voice = "marin";
        public string Microphone = "Windows default microphone";
        public bool WindowsVoice;
        public bool Speak = false;
        public bool RegularSpeak;
        public bool TeacherSpeak=true;
        public bool HandsFree = true;
        public bool LiveLesson = true;
        public int Speed = 1;
        internal static string StoragePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AccessibleGuitarTabReader", "voice-settings.json");
        public static VoicePreferences Load()
        {
            try { return new JavaScriptSerializer().Deserialize<VoicePreferences>(File.ReadAllText(StoragePath)); }
            catch { return null; }
        }
        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(StoragePath));
            string temporary = StoragePath + ".tmp";
            File.WriteAllText(temporary, new JavaScriptSerializer().Serialize(this));
            if (File.Exists(StoragePath)) File.Replace(temporary, StoragePath, null);
            else File.Move(temporary, StoragePath);
        }
    }

    public static class VoiceProfile
    {
        internal static string StoragePathOverride;
        private static string PathName { get { return StoragePathOverride??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AccessibleGuitarTabReader","voice-key.dat"); } }
        private static readonly byte[] entropy=Encoding.UTF8.GetBytes("GuitarReaderVoiceKey1");
        public static string Load()
        {
            try { if(!File.Exists(PathName))return "";return Encoding.UTF8.GetString(System.Security.Cryptography.ProtectedData.Unprotect(File.ReadAllBytes(PathName),entropy,System.Security.Cryptography.DataProtectionScope.CurrentUser)); }
            catch { return ""; }
        }
        public static void Save(string key)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(PathName));
            File.WriteAllBytes(PathName,System.Security.Cryptography.ProtectedData.Protect(Encoding.UTF8.GetBytes(key.Trim()),entropy,System.Security.Cryptography.DataProtectionScope.CurrentUser));
        }
        public static void Forget(){if(File.Exists(PathName))File.Delete(PathName);}
    }
    public sealed class AiSetupForm : EscapeDialog
    {
        public AiSetupForm()
        {
            Text = "Set up AI and natural voice"; AccessibleName = Text; Size = new Size(800, 620); MinimumSize = Size; StartPosition = FormStartPosition.CenterParent; Font = new Font("Segoe UI", 10);
            var text = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, AccessibleName = "Step by step AI key setup",
                Text = "VOICE CONTROL WITHOUT AN AI ACCOUNT\r\nCtrl+Alt+L toggles local Voice control. Voice control > Voice control window shows its listening status. Speak a supported reader command, such as next measure or stop music. It uses Windows English speech recognition and microphone permission. It needs no AI account." +
                    "\r\n\r\n" +
                    "WRITTEN CHATGPT QUESTIONS AND REPAIR\r\nF4 or Settings > ChatGPT > Connect ChatGPT for questions and repair opens ChatGPT account sign-in in your browser. F5 focuses the written question; type it and press Enter to send. F6 focuses the full written answer. Ctrl+Shift+C opens written questions or returns to the score. Ctrl+Alt+M chooses a model for questions in Settings > ChatGPT; the in-app repair window has its own model choice. The saved ChatGPT account connection can also be used for in-app PDF or score repair. This sign-in does not provide the live AI teacher API key." +
                    "\r\n\r\n" +
                    "LIVE AI TEACHER\r\nThe teacher uses a separate provider API key and microphone. Ctrl+Alt+O opens Settings > AI teacher > AI teacher voice and key setup. Ctrl+Shift+K opens the same dialog at the masked AI teacher API access key field. Choose the teacher voice and microphone, then use Save or Cancel. Ctrl+Alt+K opens the dialog at Save or activates Save while it is open. F8 starts the teacher; F9 ends the teacher and its microphone. Opening written ChatGPT questions or returning to the score leaves an active teacher running until F9. Provider charges can apply." +
                    "\r\n\r\n" +
                    "TEACHER API KEY SETUP\r\nUse the OpenAI voice key dashboard below to create a provider API key. Ctrl+Shift+K opens the AI teacher setup dialog at the masked key field. In the same dialog, choose whether to remember the key, then Save or Cancel. Remember stores it securely for this Windows account; leaving Remember off keeps it for this session only and removes an older saved key. Ctrl+Alt+K opens the setup dialog at Save. Keep the key private. Saving it does not start the microphone or make a purchase." +
                    "\r\n\r\n" +
                    "OTHER REPAIR PROVIDERS\r\nSome in-app repair windows also offer separate OpenAI, Claude or Gemini API key modes. Choose the provider and model in that repair window. The written ChatGPT account connection and the AI teacher key do not automatically configure those modes. The Claude key setup button below opens provider instructions." +
                    "\r\n\r\n" +
                    "CHATGPT WEBSITE HANDOFF\r\nA prepared ChatGPT website request uses a separate browser session. Opening the handoff does not send a question or attach a file. Sign in and submit it on that website if you choose to use it." };
            var row = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50 };
            string[] labels = { "OpenAI voice key dashboard", "Claude key setup" }; string[] urls = { "https://platform.openai.com/api-keys", "https://platform.claude.com/docs/en/get-api-key" };
            for (int i = 0; i < labels.Length; i++) { string url = urls[i]; var b = new Button { Text = labels[i], AutoSize = true }; b.Click += delegate { try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true }); } catch (Exception ex) { MessageBox.Show(this, ex.Message + "\r\n" + url); } }; row.Controls.Add(b); }
            var close = new Button { Text = "Return to app", DialogResult = DialogResult.Cancel, AutoSize = true }; row.Controls.Add(close); CancelButton = close; Controls.Add(text); Controls.Add(row);
        }
    }

    public static class NaturalVoiceClient
    {
        private static readonly HttpClient Client = CreateVoiceClient();
        private static HttpClient CreateVoiceClient()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            return new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = Timeout.InfiniteTimeSpan, MaxResponseContentBufferSize = 20 * 1024 * 1024 };
        }
        public static string ConnectionFailure(Exception error, string key)
        {
            var detail = new StringBuilder();
            for(var current=error;current!=null;current=current.InnerException)
            {
                string message=current.Message;
                if(!String.IsNullOrWhiteSpace(key))message=message.Replace(key,"[private key]");
                message=System.Text.RegularExpressions.Regex.Replace(message,@"sk-[A-Za-z0-9_-]+","[private key]");
                if(detail.Length>0)detail.Append(" ");
                detail.Append(message);
            }
            return "Could not connect to the OpenAI voice service. " + detail +
                " No billing response was received, so this does not establish whether API credits are available. Check your internet connection and try again.";
        }
        public static Dictionary<string, object> SpeechRequest(string text, string voice, double speed = 1.25)
        {
            if (String.IsNullOrWhiteSpace(text) || text.Length > 4096) throw new ArgumentException("Speak a nonempty passage of at most 4096 characters.");
            return new Dictionary<string, object> { { "model", "gpt-4o-mini-tts" }, { "input", text }, { "voice", voice }, { "response_format", "wav" }, { "speed", speed },
                { "instructions", "Speak as a calm, friendly music teacher. Use a natural conversational pace with short pauses between instructions. Pronounce chord names and string numbers clearly. Read the text faithfully, including any uncertainty." } };
        }
        public static List<string> SpeechChunks(string text)
        {
            var chunks = new List<string>(); text = (text ?? "").Trim();
            while (text.Length > 0)
            {
                int length = Math.Min(900, text.Length);
                if (length < text.Length) { int space = text.LastIndexOfAny(new[] { '\n', '.', ' ', '?' }, length - 1, length); if (space > 150) length = space + 1; }
                chunks.Add(text.Substring(0, length)); text = text.Substring(length).TrimStart();
            }
            return chunks;
        }
        public static async Task<byte[]> SpeakAsync(string key, string text, string voice, CancellationToken token, double speed = 1.25)
        {
            var body = new StringContent(new JavaScriptSerializer().Serialize(SpeechRequest(text, voice, speed)), Encoding.UTF8, "application/json");
            return await SendAsync(key, "speech", body, token).ConfigureAwait(false);
        }
        public static async Task<string> TranscribeAsync(string key, byte[] wav, CancellationToken token)
        {
            if (wav == null || wav.Length < 44 || wav.Length > 24 * 1024 * 1024) throw new ArgumentException("The microphone did not produce a usable recording.");
            var body = new MultipartFormDataContent();
            body.Add(new StringContent("gpt-4o-mini-transcribe"), "model"); body.Add(new StringContent("json"), "response_format");
            body.Add(new StringContent("A guitar student asking about chords, frets, strings, a chorus, a measure, or chord changes."), "prompt");
            var audio = new ByteArrayContent(wav); audio.Headers.ContentType = new MediaTypeHeaderValue("audio/wav"); body.Add(audio, "file", "question.wav");
            string json = Encoding.UTF8.GetString(await SendAsync(key, "transcriptions", body, token).ConfigureAwait(false));
            var response = new JavaScriptSerializer().DeserializeObject(json) as IDictionary<string, object>; object value;
            string text = response != null && response.TryGetValue("text", out value) ? value as string : null;
            if (String.IsNullOrWhiteSpace(text)) throw new InvalidOperationException("No speech was recognized. Try again or type the question.");
            return text.Trim();
        }
        private static async Task<byte[]> SendAsync(string key, string method, HttpContent body, CancellationToken token)
        {
            using (body)
            {
                if (String.IsNullOrWhiteSpace(key)) throw new ArgumentException("Enter an OpenAI API key in Voice settings. The ChatGPT sign-in and Claude key are separate from this voice connection.");
                using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(token))
                using (var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/audio/" + method))
                {
                    timeout.CancelAfter(TimeSpan.FromSeconds(method == "speech" ? 30 : 90)); request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key.Trim()); request.Content = body;
                    HttpResponseMessage received;
                    try { received = await Client.SendAsync(request, timeout.Token).ConfigureAwait(false); }
                    catch (OperationCanceledException) { if(token.IsCancellationRequested)throw;throw new InvalidOperationException("The voice service timed out. Check your internet connection and try Test voice again."); }
                    catch (HttpRequestException ex) { throw new InvalidOperationException(ConnectionFailure(ex,key)); }
                    using (var response = received)
                    {
                        if (!response.IsSuccessStatusCode)
                        {
                            string detail = ClaudeAiClient.ProviderError(await response.Content.ReadAsStringAsync().ConfigureAwait(false), key);
                            string help = (int)response.StatusCode == 401 ? " The voice service needs a valid API key, not your ChatGPT or Google password. Open the voice key dashboard and choose Continue with Google if that is your normal sign-in method." :
                                (int)response.StatusCode == 429 ? " Check API credits and usage limits on the dashboard; ChatGPT plan limits and API credits are separate." : "";
                            throw new InvalidOperationException("Natural voice failed (HTTP " + (int)response.StatusCode + "). " + detail + help);
                        }
                        byte[] bytes = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                        if (method == "speech" && (bytes.Length < 44 || Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF")) throw new InvalidOperationException("The voice service did not return playable WAV audio.");
                        return bytes;
                    }
                }
            }
        }
    }

    public sealed class MicrophoneRecording : IDisposable
    {
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)] private static extern int mciSendString(string command, StringBuilder result, int length, IntPtr callback);
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)] private static extern bool mciGetErrorString(int error, StringBuilder text, int length);
        private readonly string alias = "guitarMic" + Guid.NewGuid().ToString("N");
        private bool open;
        private void Command(string command) { int code = mciSendString(command, null, 0, IntPtr.Zero); if (code != 0) { var text = new StringBuilder(512); mciGetErrorString(code, text, text.Capacity); throw new InvalidOperationException("Microphone: " + text + " Check Windows microphone permission and the default input device."); } }
        public void Start()
        {
            try { Command("open new type waveaudio alias " + alias); open = true; Command("set " + alias + " time format milliseconds format tag pcm channels 1 samplespersec 16000 bitspersample 16 alignment 2 bytespersec 32000"); Command("record " + alias); }
            catch { Dispose(); throw; }
        }
        public byte[] Finish()
        {
            if (!open) throw new InvalidOperationException("Recording has not started.");
            string file = Path.Combine(Path.GetTempPath(), "guitar-question-" + Guid.NewGuid().ToString("N") + ".wav");
            try { Command("stop " + alias); Command("save " + alias + " \"" + file + "\""); return File.ReadAllBytes(file); }
            finally { Dispose(); if (File.Exists(file)) File.Delete(file); }
        }
        public void Dispose() { if (open) { mciSendString("close " + alias, null, 0, IntPtr.Zero); open = false; } }
    }
}

