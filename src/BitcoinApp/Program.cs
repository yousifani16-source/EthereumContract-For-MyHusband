
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Diagnostics;

namespace BitcoinApp
{
    class Program
    {
        static async Task<int> Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: bitcoinapp <command> [--rpc <url>]\nCommands: chaininfo, blockcount, faucet");
                return 1;
            }

            var cmd = args[0].ToLowerInvariant();
            string rpcUrl = Environment.GetEnvironmentVariable("BITCOIN_RPC_URL") ?? "http://127.0.0.1:8332";

            for (int i = 1; i < args.Length; i++)
            {
                if (args[i] == "--rpc" && i + 1 < args.Length)
                {
                    rpcUrl = args[i + 1];
                    i++;
                }
            }

            using var http = new HttpClient();
            var client = new BitcoinRpcClient(http, rpcUrl);

            try
            {
                switch (cmd)
                {
                    case "chaininfo":
                    {
                        var result = await client.SendRpcAsync<object>("getblockchaininfo");
                        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(result, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
                        break;
                    }
                    case "blockcount":
                    {
                        var result = await client.SendRpcAsync<long>("getblockcount");
                        Console.WriteLine(result);
                        break;
                    }
                    case "faucet":
                    {
                        // Subcommands: list | open <site|address> [<address>]
                        var sub = args.Length > 1 ? args[1].ToLowerInvariant() : string.Empty;
                        if (sub == "list")
                        {
                            foreach (var kv in FaucetRegistry.GetAll())
                            {
                                Console.WriteLine($"{kv.Key}: {kv.Value}");
                            }
                            break;
                        }

                        if (sub == "open")
                        {
                            // Usage: faucet open <site> <address>
                            if (args.Length < 3)
                            {
                                Console.WriteLine("Usage: bitcoinapp faucet open <site> <address>");
                                return 6;
                            }

                            var site = args[2];
                            var address = args.Length > 3 ? args[3] : string.Empty;
                            var url = FaucetRegistry.BuildUrl(site, address);
                            if (url == null)
                            {
                                Console.WriteLine($"Unknown faucet site: {site}");
                                return 7;
                            }

                            Console.WriteLine($"Opening faucet URL: {url}");
                            ProgramHelpers.OpenUrl(url);
                            break;
                        }

                        // default: open first registry entry with given address
                        var addressDefault = args.Length > 1 ? args[1] : string.Empty;
                        if (string.IsNullOrWhiteSpace(addressDefault))
                        {
                            Console.WriteLine("Usage: bitcoinapp faucet <address>  OR: bitcoinapp faucet list | open <site> <address>");
                            return 4;
                        }

                        var defaultUrl = FaucetRegistry.BuildFirstUrl(addressDefault);
                        if (defaultUrl == null)
                        {
                            Console.WriteLine("No faucets available");
                            return 8;
                        }

                        Console.WriteLine($"Opening faucet URL: {defaultUrl}");
                        ProgramHelpers.OpenUrl(defaultUrl);
                        break;
                    }
                    default:
                        Console.WriteLine($"Unknown command: {cmd}");
                        return 2;
                }

                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Error: " + ex.Message);
                return 3;
            }
        }
    }

    static class ProgramHelpers
    {
        public static void OpenUrl(string url)
        {
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    Process.Start(new ProcessStartInfo("cmd", $"/c start {url.Replace("\"", "\"\"")}") { CreateNoWindow = true });
                }
                else if (OperatingSystem.IsMacOS())
                {
                    Process.Start("open", url);
                }
                else
                {
                    Process.Start("xdg-open", url);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not open URL: " + ex.Message);
            }
        }
    }
}

