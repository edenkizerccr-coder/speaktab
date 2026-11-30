using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AccessibleGuitarTabReader
{
    // This client sends only the prompt provided by its caller. It never reads
    // a score file, stores the API key, or adds source tab text to a request.
    public static class ApiKeyAiClient
    {
        private static readonly Uri ResponsesEndpoint = new Uri("https://api.openai.com/v1/responses");
        private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(30);
        private static readonly HttpClient Client = CreateClient();

        public static Task<string> AskAsync(string apiKey, string model, string prompt, CancellationToken cancellationToken)
        { return SendAsync(apiKey, model, prompt, cancellationToken, false); }

        public static Task<string> SearchSongsAsync(string apiKey, string model, string prompt, CancellationToken cancellationToken)
        { return SendAsync(apiKey, model, prompt, cancellationToken, true); }

        private static async Task<string> SendAsync(
            string apiKey, string model, string prompt, CancellationToken cancellationToken, bool webSearch)
        {
            if (String.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("Enter your OpenAI API key first.", "apiKey");
            if (String.IsNullOrWhiteSpace(prompt))
                throw new ArgumentException("There is no reading to explain.", "prompt");

            string normalizedKey = apiKey.Trim();
            string chosenModel = String.IsNullOrWhiteSpace(model) ? "gpt-6-luna" : model.Trim();
            var serializer = new JavaScriptSerializer { MaxJsonLength = 4 * 1024 * 1024 };
            var body = new Dictionary<string, object>
            {
                { "model", chosenModel },
                { "instructions", ChatGptPlanClient.CapabilityInstructions },
                { "input", prompt },
                { "store", false },
                { "stream", false }
            };
            if (webSearch) body = SongSearchAi.Request(chosenModel, prompt, false);

            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            using (var request = new HttpRequestMessage(HttpMethod.Post, ResponsesEndpoint))
            {
                timeout.CancelAfter(webSearch ? TimeSpan.FromSeconds(120) : RequestTimeout);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", normalizedKey);
                request.Content = new StringContent(serializer.Serialize(body), Encoding.UTF8, "application/json");

                try
                {
                    using (var response = await Client.SendAsync(
                        request, HttpCompletionOption.ResponseContentRead, timeout.Token).ConfigureAwait(false))
                    {
                        string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        if (!response.IsSuccessStatusCode)
                            throw CreateHttpError(response.StatusCode, responseText, normalizedKey);
                        if (webSearch) return responseText;

                        string output = ExtractOutputText(serializer, responseText);
                        if (String.IsNullOrWhiteSpace(output))
                            throw new InvalidOperationException(
                                "OpenAI returned no text explanation. Try the request again or choose another model.");
                        return output.Trim();
                    }
                }
                catch (TaskCanceledException)
                {
                    if (cancellationToken.IsCancellationRequested)
                        throw;
                    throw new TimeoutException(webSearch ? "The AI search timed out after two minutes. No file was downloaded." : "The AI request timed out after 30 seconds. Try again.");
                }
                catch (HttpRequestException ex)
                {
                    throw new InvalidOperationException(
                        "Could not connect to OpenAI. Check your internet connection and try again.", ex);
                }
            }
        }

        private static HttpClient CreateClient()
        {
            var client = new HttpClient();
            client.Timeout = Timeout.InfiniteTimeSpan;
            client.MaxResponseContentBufferSize = 4 * 1024 * 1024;
            return client;
        }

        private static Exception CreateHttpError(HttpStatusCode statusCode, string responseText, string apiKey)
        {
            string detail = null;
            try
            {
                var serializer = new JavaScriptSerializer { MaxJsonLength = 4 * 1024 * 1024 };
                var root = serializer.DeserializeObject(responseText) as IDictionary<string, object>;
                object errorValue;
                if (root != null && root.TryGetValue("error", out errorValue))
                {
                    var error = errorValue as IDictionary<string, object>;
                    if (error != null)
                    {
                        detail = GetString(error, "message");
                        string code = GetString(error, "code");
                        if (!String.IsNullOrWhiteSpace(code))
                            detail = String.IsNullOrWhiteSpace(detail) ? code : detail + " (" + code + ")";
                    }
                    else if (errorValue is string)
                    {
                        detail = (string)errorValue;
                    }
                }
                if (String.IsNullOrWhiteSpace(detail) && root != null)
                    detail = GetString(root, "detail");
            }
            catch (ArgumentException) { }
            catch (InvalidOperationException) { }

            if (String.IsNullOrWhiteSpace(detail))
                detail = "Check your API key, model access, and account usage limits.";
            if (!String.IsNullOrEmpty(apiKey))
                detail = detail.Replace(apiKey, "[redacted]");
            detail = detail.Replace('\r', ' ').Replace('\n', ' ').Trim();
            if (detail.Length > 400)
                detail = detail.Substring(0, 400) + "...";

            return new InvalidOperationException(
                "OpenAI request failed (HTTP " + (int)statusCode + "). " + detail);
        }

        public static string ExtractRepairOutput(string responseText) { return ExtractOutputText(InAppRemediation.Json(), responseText); }

        private static string ExtractOutputText(JavaScriptSerializer serializer, string responseText)
        {
            IDictionary<string, object> root;
            try
            {
                root = serializer.DeserializeObject(responseText) as IDictionary<string, object>;
            }
            catch (ArgumentException ex)
            {
                throw new InvalidOperationException("OpenAI returned a response the reader could not understand.", ex);
            }
            if (root == null)
                throw new InvalidOperationException("OpenAI returned a response the reader could not understand.");

            var text = new StringBuilder();
            object outputValue;
            if (root.TryGetValue("output", out outputValue))
            {
                var outputItems = outputValue as IEnumerable;
                if (outputItems != null)
                {
                    foreach (object itemValue in outputItems)
                    {
                        var item = itemValue as IDictionary<string, object>;
                        if (item == null || GetString(item, "type") != "message") continue;
                        object contentValue;
                        if (!item.TryGetValue("content", out contentValue)) continue;
                        var contentItems = contentValue as IEnumerable;
                        if (contentItems == null) continue;
                        foreach (object contentItemValue in contentItems)
                        {
                            var contentItem = contentItemValue as IDictionary<string, object>;
                            if (contentItem == null || GetString(contentItem, "type") != "output_text") continue;
                            string part = GetString(contentItem, "text");
                            if (String.IsNullOrWhiteSpace(part)) continue;
                            if (text.Length > 0) text.AppendLine();
                            text.Append(part);
                        }
                    }
                }
            }

            if (text.Length > 0) return text.ToString();
            string shortcut = GetString(root, "output_text");
            if (!String.IsNullOrWhiteSpace(shortcut)) return shortcut;

            string status = GetString(root, "status");
            if (status == "failed" || status == "incomplete")
                throw new InvalidOperationException("OpenAI could not finish the explanation (" + status + "). Try again.");
            return String.Empty;
        }

        private static string GetString(IDictionary<string, object> map, string key)
        {
            object value;
            return map != null && map.TryGetValue(key, out value) ? value as string : null;
        }
    }
}
