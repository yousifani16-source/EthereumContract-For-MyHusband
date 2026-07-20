using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace BitcoinApp.Tests
{
    class MockHandler : DelegatingHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
        public MockHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_responder(request));
        }
    }

    public class BitcoinRpcClientTests
    {
        [Fact]
        public async Task GetBlockCount_ReturnsValue()
        {
            var rsp = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"result\": 12345, \"error\": null, \"id\": \"1\"}")
            };

            using var http = new HttpClient(new MockHandler(_ => rsp));
            var client = new BitcoinApp.BitcoinRpcClient(http, "http://localhost");

            var count = await client.SendRpcAsync<long>("getblockcount");
            Assert.Equal(12345L, count);
        }

        [Fact]
        public async Task GetChainInfo_ReturnsObject()
        {
            var payload = "{\"result\": {\"chain\":\"main\",\"blocks\":100}, \"error\": null, \"id\": \"1\"}";
            var rsp = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(payload)
            };

            using var http = new HttpClient(new MockHandler(_ => rsp));
            var client = new BitcoinApp.BitcoinRpcClient(http, "http://localhost");

            var obj = await client.SendRpcAsync<System.Text.Json.JsonElement>("getblockchaininfo");
            Assert.True(obj.TryGetProperty("chain", out var chain));
            Assert.Equal("main", chain.GetString());
        }

        [Fact]
        public async Task SendsBasicAuth_WhenUrlContainsCredentials()
        {
            HttpRequestMessage captured = null;
            var rsp = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"result\": 1, \"error\": null, \"id\": \"1\"}")
            };

            var handler = new MockHandler(req =>
            {
                captured = req;
                return rsp;
            });

            using var http = new HttpClient(handler);
            var client = new BitcoinApp.BitcoinRpcClient(http, "http://user:pass@localhost");

            var val = await client.SendRpcAsync<int>("getblockcount");
            Assert.Equal(1, val);
            Assert.NotNull(captured);
            Assert.True(captured!.Headers.Authorization != null);
            Assert.Equal("Basic", captured.Headers.Authorization.Scheme);
        }
    }
}
