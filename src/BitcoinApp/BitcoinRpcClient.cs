using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BitcoinApp
{
    public class BitcoinRpcClient
    {
        private readonly HttpClient _http;
        private readonly string _url;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public BitcoinRpcClient(HttpClient httpClient, string url)
        {
            _http = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _url = url ?? throw new ArgumentNullException(nameof(url));
            _http.DefaultRequestHeaders.Accept.Clear();
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // parse basic auth from URL if provided (e.g. http://user:pass@host:port)
            if (Uri.TryCreate(_url, UriKind.Absolute, out var uri) && !string.IsNullOrEmpty(uri.UserInfo))
            {
                var userInfo = uri.UserInfo.Split(':', 2);
                var username = Uri.UnescapeDataString(userInfo[0]);
                var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty;
                var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
                _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", token);
            }
        }

        public async Task<T> SendRpcAsync<T>(string method, params object[] parameters)
        {
            var req = new
            {
                jsonrpc = "1.0",
                id = Guid.NewGuid().ToString(),
                method = method,
                @params = parameters
            };


            var content = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json");

            // simple retry/backoff policy
            const int maxAttempts = 3;
            var attempt = 0;
            while (true)
            {
                attempt++;
                try
                {
                    using var resp = await _http.PostAsync(_url, content).ConfigureAwait(false);
                    var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (!resp.IsSuccessStatusCode)
                    {
                        // for server errors, optionally retry
                        if ((int)resp.StatusCode >= 500 && attempt < maxAttempts)
                        {
                            await Task.Delay(200 * attempt).ConfigureAwait(false);
                            continue;
                        }

                        throw new HttpRequestException($"RPC call failed: {resp.StatusCode} - {body}");
                    }

                    using var doc = JsonDocument.Parse(body);
                    if (doc.RootElement.TryGetProperty("error", out var err) && !err.ValueKind.Equals(JsonValueKind.Null))
                    {
                        throw new InvalidOperationException($"RPC error: {err}");
                    }

                    if (!doc.RootElement.TryGetProperty("result", out var result))
                    {
                        throw new InvalidOperationException("RPC response missing 'result' field");
                    }

                    return result.Deserialize<T>(_jsonOptions)!;
                }
                catch (HttpRequestException) when (attempt < maxAttempts)
                {
                    await Task.Delay(200 * attempt).ConfigureAwait(false);
                    continue;
                }
                catch (TaskCanceledException) when (attempt < maxAttempts)
                {
                    await Task.Delay(200 * attempt).ConfigureAwait(false);
                    continue;
                }
            }
        }
    }
}
