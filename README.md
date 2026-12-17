# SitePulse

Lightweight .NET uptime and latency monitor CLI backed by SQLite.

## Features

- Concurrent HTTP status and latency checks (`HttpClient`, `Stopwatch`, `Task.WhenAll`)
- External target configuration via `sites.json`
- Persistent SQLite check history with parameterized queries (`Microsoft.Data.Sqlite`)
- Aggregated per-site uptime percentage and average latency (`--stats`)
- Continuous monitoring loop with graceful `Ctrl+C` shutdown (`--watch`)
- Automated unit tests (`xUnit`)

## Usage

Configure target URLs in `sites.json`:

```json
[
  "https://marceloxf.dev",
  "https://github.com/marceloxf"
]
```

```bash
# Run a single check round
dotnet run

# View historical uptime and average latency
dotnet run -- --stats

# Monitor continuously every 10 seconds
dotnet run -- --watch

# Run unit tests
dotnet test SitePulse.Tests/SitePulse.Tests.csproj
```

## License

MIT License — Copyright (c) 2026 Marcelo Ferreira.
