using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace BitcoinApp.Tests
{
    public class FaucetClientTests
    {
        [Fact]
        public async Task RequestTestnetAsync_Succeeds()
        {
            var rsp = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"status\":\"ok\",\"txid\":\"abc123\"}")
            };

            var handler = new MockHandler(_ => rsp);
            using var http = new HttpClient(handler);
            var client = new BitcoinApp.FaucetClient(http, "http://faucet.local/request");

            var body = await client.RequestTestnetAsync("tb1qaddress");
            Assert.Contains("txid", body);
        }

        [Fact]
        public async Task RequestTestnetAsync_Fails_Throws()
        {
            var rsp = new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("{\"status\":\"error\",\"message\":\"invalid address\"}")
            };

            var handler = new MockHandler(_ => rsp);
            using var http = new HttpClient(handler);
            var client = new BitcoinApp.FaucetClient(http, "http://faucet.local/request");

            await Assert.ThrowsAsync<HttpRequestException>(() => client.RequestTestnetAsync("bad"));
        }
    }
}
