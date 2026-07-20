using System;
using System.Collections.Generic;
using System.Web;

namespace BitcoinApp
{
    public static class FaucetRegistry
    {
        // curated list of testnet faucets that accept address as query param
        private static readonly Dictionary<string, string> _sites = new(StringComparer.OrdinalIgnoreCase)
        {
            { "faucet.bitcoin.testnet", "https://testnet-faucet.mempool.co/?address={0}" },
            { "blockstream", "https://blockstream.info/testnet/faucet?to={0}" },
            { "coinfaucet", "https://coinfaucet.eu/en/btc-testnet/?address={0}" }
        };

        public static IReadOnlyDictionary<string, string> GetAll() => _sites;

        public static string? BuildUrl(string siteKey, string address)
        {
            if (!_sites.TryGetValue(siteKey, out var tpl)) return null;
            return string.Format(tpl, HttpUtility.UrlEncode(address ?? string.Empty));
        }

        public static string? BuildFirstUrl(string address)
        {
            foreach (var kv in _sites)
            {
                return string.Format(kv.Value, HttpUtility.UrlEncode(address ?? string.Empty));
            }

            return null;
        }
    }
}
