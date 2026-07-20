using Xunit;

namespace BitcoinApp.Tests
{
    public class FaucetRegistryTests
    {
        [Fact]
        public void BuildUrl_KnownSite_ReturnsUrl()
        {
            var url = FaucetRegistry.BuildUrl("blockstream", "tb1qaddress");
            Assert.Contains("blockstream", url);
            Assert.Contains("tb1qaddress", url);
        }

        [Fact]
        public void BuildFirstUrl_ReturnsSomething()
        {
            var url = FaucetRegistry.BuildFirstUrl("tb1qaddress");
            Assert.NotNull(url);
            Assert.Contains("tb1qaddress", url);
        }
    }
}
