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
    public static class ClaudeAiClient
    {
        private static readonly HttpClient Client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = Timeout.InfiniteTimeSpan, MaxResponseContentBufferSize = 4 * 1024 * 1024 };
        public static Dictionary<string, object> Request(string model, string prompt)
        {
            if (String.IsNullOrWhiteSpace(model)) throw new ArgumentException("Load Claude models or enter a model ID first.");
            return new Dictionary<string, object> {
                { "model", model.Trim() }, { "max_tokens", 1600 }, { "stream", false },
                { "system", ChatGptPlanClient.CapabilityInstructions },
                { "messages", new object[] { new Dictionary<string, object> { { "role", "user" }, { "content", prompt } } } }
            };
        }
        private static async Task<string> SendAsync(string key, string path, object body, CancellationToken token)
        {
            if (String.IsNullOrWhiteSpace(key)) throw new ArgumentException("Enter your Anthropic API key in the Claude key field.");
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(token))
            using (var request = new HttpRequestMessage(body == null ? HttpMethod.Get : HttpMethod.Post, "https://api.anthropic.com/v1/" + path))
            {
                timeout.CancelAfter(TimeSpan.FromSeconds(90));
                request.Headers.Add("x-api-key", key.Trim()); request.Headers.Add("anthropic-version", "2023-06-01");
                if (body != null) request.Content = new StringContent(new JavaScriptSerializer().Serialize(body), Encoding.UTF8, "application/json");
                try
                {
                    using (var response = await Client.SendAsync(request, timeout.Token).ConfigureAwait(false))
                    {
                        string text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        if (!response.IsSuccessStatusCode) throw new InvalidOperationException("Claude request failed (HTTP " + (int)response.StatusCode + "). " + ProviderError(text, key));
                        return text;
                    }
                }
                catch (TaskCanceledException) { if (token.IsCancellationRequested) throw; throw new TimeoutException("Claude did not respond within 90 seconds. Try again or choose another model."); }
            }
        }
        public static async Task<string> AskAsync(string key, string model, string prompt, CancellationToken token)
        { return ExtractAnswer(await SendAsync(key, "messages", Request(model, prompt), token).ConfigureAwait(false)); }
        public static async Task<List<string>> ListModelsAsync(string key, CancellationToken token)
        {
            var models = new List<string>(); string after = null;
            for (int page = 0; page < 10; page++)
            {
                var root = Parse(await SendAsync(key, "models?limit=100" + (after == null ? "" : "&after_id=" + Uri.EscapeDataString(after)), null, token).ConfigureAwait(false));
                foreach (object item in Array(root, "data"))
                {
                    var row = item as IDictionary<string, object>; string id = Str(row, "id");
                    if (id.Length > 0 && Str(row, "lifecycle") != "retired" && !models.Contains(id)) models.Add(id);
                }
                object more; string next = Str(root, "last_id");
                if (!root.TryGetValue("has_more", out more) || !Object.Equals(more, true) || next.Length == 0 || next == after) break;
                after = next;
            }
            return models;
        }
        public static string ExtractAnswer(string json)
        {
            var root = Parse(json); var answer = new StringBuilder();
            foreach (object item in Array(root, "content")) { var block = item as IDictionary<string, object>; if (Str(block, "type") == "text") answer.AppendLine(Str(block, "text")); }
            if (answer.Length == 0) throw new InvalidOperationException("Claude returned no text answer. Try another question or model.");
            if (Str(root, "stop_reason") == "max_tokens") answer.AppendLine("[Answer reached its length limit. Ask for a shorter explanation or a follow-up.]");
            return answer.ToString().Trim();
        }
        internal static string ProviderError(string json, string key)
        {
            string message = "Check the provider key, model access, and account credits.";
            try { var root = Parse(json); object error; if (root.TryGetValue("error", out error)) { string detail = Str(error as IDictionary<string, object>, "message"); if (detail.Length > 0) message = detail; } } catch (Exception) { }
            if (!String.IsNullOrEmpty(key)) message = message.Replace(key.Trim(), "[redacted]");
            message = message.Replace('\r', ' ').Replace('\n', ' '); return message.Length > 400 ? message.Substring(0, 400) : message;
        }
        private static IDictionary<string, object> Parse(string json) { return new JavaScriptSerializer { MaxJsonLength = 4 * 1024 * 1024 }.DeserializeObject(json) as IDictionary<string, object> ?? new Dictionary<string, object>(); }
        private static string Str(IDictionary<string, object> row, string key) { object value; return row != null && row.TryGetValue(key, out value) ? value as string ?? "" : ""; }
        private static IEnumerable Array(IDictionary<string, object> row, string key) { object value; return row.TryGetValue(key, out value) ? value as IEnumerable ?? new object[0] : new object[0]; }
    }
}
