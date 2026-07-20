using Xunit;
using BitcoinApp;

namespace BitcoinApp.Tests
{
    public class MessageProviderTests
    {
        [Fact]
        public void GetMessage_ReturnsNonEmptyString()
        {
            var msg = MessageProvider.GetMessage();
            Assert.False(string.IsNullOrWhiteSpace(msg));
        }
    }
}
