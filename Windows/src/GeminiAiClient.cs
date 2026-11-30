using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AccessibleGuitarTabReader
{
    // Google AI Studio API keys are used only in the current window, never saved here.
    public static class GeminiAiClient
    {
        public const string SuggestedModel = "gemini-3.5-flash-lite";
        private static readonly HttpClient Client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        { Timeout = Timeout.InfiniteTimeSpan, MaxResponseContentBufferSize = 8 * 1024 * 1024 };
        private const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta/";

        private static JavaScriptSerializer Json() { return new JavaScriptSerializer { MaxJsonLength = 50 * 1024 * 1024 }; }
        private static IDictionary<string, object> Object(object value) { return value as IDictionary<string, object>; }
        private static string Str(IDictionary<string, object> row, string name)
        { object value; return row != null && row.TryGetValue(name, out value) ? value as string ?? "" : ""; }
        private static IEnumerable Items(IDictionary<string, object> row, string name)
        { object value; return row != null && row.TryGetValue(name, out value) ? value as IEnumerable ?? new object[0] : new object[0]; }
        private static IDictionary<string, object> Parse(string json)
        { return Object(Json().DeserializeObject(json)) ?? new Dictionary<string, object>(); }

        public static object Request(string prompt, RepairAttachment attachment = null, string instructions = null)
        {
            var parts = new List<object>();
            if (attachment != null && (attachment.Kind == "document" || attachment.Kind == "image"))
                parts.Add(new Dictionary<string, object> { { "inlineData", new Dictionary<string, object> {
                    { "mimeType", attachment.MediaType }, { "data", attachment.Data } } } });
            string source = attachment != null && attachment.Kind == "text" ? "\nSOURCE MATERIAL:\n" + attachment.Text : "";
            parts.Add(new Dictionary<string, object> { { "text", prompt + source } });
            var body = new Dictionary<string, object> { { "contents", new object[] {
                new Dictionary<string, object> { { "role", "user" }, { "parts", parts.ToArray() } } } } };
            if (!String.IsNullOrWhiteSpace(instructions)) body.Add("systemInstruction", new Dictionary<string, object> {
                { "parts", new object[] { new Dictionary<string, object> { { "text", instructions } } } } });
            return body;
        }
        private static async Task<string> SendAsync(string key, string path, object body, CancellationToken token, TimeSpan? limit = null)
        {
            if (String.IsNullOrWhiteSpace(key)) throw new ArgumentException("Enter a Google AI Studio API key for this session.");
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(token))
            using (var request = new HttpRequestMessage(body == null ? HttpMethod.Get : HttpMethod.Post, BaseUrl + path))
            {
                TimeSpan wait = limit ?? TimeSpan.FromSeconds(90);
                timeout.CancelAfter(wait);
                request.Headers.Add("x-goog-api-key", key.Trim());
                if (body != null) request.Content = new StringContent(Json().Serialize(body), Encoding.UTF8, "application/json");
                try
                {
                    using (var response = await Client.SendAsync(request, HttpCompletionOption.ResponseContentRead, timeout.Token).ConfigureAwait(false))
                    {
                        string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        token.ThrowIfCancellationRequested();
                        if (!response.IsSuccessStatusCode) throw new InvalidOperationException("Gemini request failed (HTTP " + (int)response.StatusCode + "). " + ClaudeAiClient.ProviderError(json, key));
                        return json;
                    }
                }
                catch (OperationCanceledException) { if (token.IsCancellationRequested) throw; throw new TimeoutException("Gemini did not respond within " + (wait.TotalMinutes >= 2 ? ((int)wait.TotalMinutes).ToString() + " minutes" : "90 seconds") + ". Try again or use a smaller passage."); }
            }
        }
        public static async Task<List<string>> ListModelsAsync(string key, CancellationToken token)
        {
            var models = new List<string>(); string page = null;
            for (int i = 0; i < 20; i++)
            {
                string path = "models?pageSize=100" + (page == null ? "" : "&pageToken=" + Uri.EscapeDataString(page));
                var root = Parse(await SendAsync(key, path, null, token).ConfigureAwait(false));
                foreach (string model in ExtractTextModelIds(root)) if (!models.Contains(model)) models.Add(model);
                string next = Str(root, "nextPageToken"); if (next.Length == 0 || next == page) break; page = next;
            }
            models.Sort(StringComparer.Ordinal);
            if (models.Remove(SuggestedModel)) models.Insert(0, SuggestedModel);
            return models;
        }
        public static List<string> ExtractTextModelIds(string json) { return ExtractTextModelIds(Parse(json)); }
        private static List<string> ExtractTextModelIds(IDictionary<string, object> root)
        {
            var list = new List<string>();
            foreach (object item in Items(root, "models"))
            {
                var row = Object(item); string name = Str(row, "name");
                if (!name.StartsWith("models/gemini-", StringComparison.Ordinal)) continue;
                string id = name.Substring(7), lower = name.ToLowerInvariant();
                if (lower.Contains("image") || lower.Contains("audio") || lower.Contains("tts") ||
                    lower.Contains("live") || lower.Contains("video") || lower.Contains("embedding")) continue;
                bool supported = false;
                foreach (object method in Items(row, "supportedGenerationMethods"))
                    if (String.Equals(method as string, "generateContent", StringComparison.Ordinal)) supported = true;
                if (supported && !list.Contains(id)) list.Add(id);
            }
            return list;
        }
        public static async Task<string> AskAsync(string key, string model, string prompt, CancellationToken token)
        { return ExtractAnswer(await SendAsync(key, ModelPath(model), Request(prompt, null, ChatGptPlanClient.CapabilityInstructions), token).ConfigureAwait(false)); }
        public static async Task<string> RepairAsync(string key, string model, RepairAttachment attachment, string prompt, string instructions, CancellationToken token)
        { return ExtractAnswer(await SendAsync(key, ModelPath(model), Request(prompt, attachment, instructions), token, TimeSpan.FromMinutes(30)).ConfigureAwait(false)); }
        private static string ModelPath(string model)
        {
            if (String.IsNullOrWhiteSpace(model)) throw new ArgumentException("Choose a Gemini model.");
            string id = model.Trim(); if (id.StartsWith("models/", StringComparison.Ordinal)) id = id.Substring(7);
            if (id.Length == 0 || !System.Text.RegularExpressions.Regex.IsMatch(id, "^[A-Za-z0-9._-]+$")) throw new ArgumentException("Choose a valid Gemini model ID.");
            return "models/" + id + ":generateContent";
        }
        public static string ExtractAnswer(string json)
        {
            var root = Parse(json); var text = new StringBuilder();
            foreach (object candidate in Items(root, "candidates"))
            {
                var row = Object(candidate);
                foreach (object part in Items(Object(row == null ? null : row.ContainsKey("content") ? row["content"] : null), "parts"))
                { string line = Str(Object(part), "text"); if (line.Length > 0) text.Append(line); }
                if (text.Length > 0)
                {
                    string finish = Str(row, "finishReason");
                    if (finish.Length > 0 && finish != "STOP") throw new InvalidOperationException("Gemini returned an incomplete answer (" + finish + "). Try a smaller passage.");
                    return text.ToString().Trim();
                }
            }
            throw new InvalidOperationException("Gemini returned no text. Try another question or model.");
        }
    }
}
