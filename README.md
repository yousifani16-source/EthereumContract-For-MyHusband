 bitcoin-e5786dcdda823d2b3399690369424cbd85d8c0ee

This repository was empty — I added a minimal .NET 8 console application so the existing `build` task can run.

Files added:

- `BitcoinSolution.sln` - solution that contains the console app
- `src/BitcoinApp/BitcoinApp.csproj`
- `src/BitcoinApp/Program.cs` - small program that prints a message
- `.gitignore` - useful ignores for .NET projects

How to build locally:

```bash
dotnet build
dotnet run --project src/BitcoinApp/BitcoinApp.csproj
```

If you want a different project layout or to restore an existing branch with source code, tell me which branch/commit and I'll restore it instead.

If you're developing against Bitcoin testnet you can request testnet BTC from public faucets. These coins have no monetary value and are intended for testing only.
I am building a real BTC with a real value.
CLI usage examples with this repo (no code required):

```bash
```

Safety notes: never share your seed or private keys. Use testnet addresses only for testing.
 bitcoin-e5786dcdda823d2b3399690369424cbd85d8c0ee