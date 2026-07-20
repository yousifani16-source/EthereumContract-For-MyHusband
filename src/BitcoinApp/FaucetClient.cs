using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BitcoinApp
{
    public class FaucetClient
    {
        private readonly HttpClient _http;
        private readonly string _url;

        public FaucetClient(HttpClient httpClient, string url)
        {
            _http = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _url = url ?? throw new ArgumentNullException(nameof(url));
        }

        public async Task<string> RequestTestnetAsync(string address)
        {
            var payload = new { address };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            using var resp = await _http.PostAsync(_url, content).ConfigureAwait(false);
            var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Faucet request failed: {resp.StatusCode} - {body}");
            }

            return body;
        }
    }
}
