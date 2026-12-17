using System.Diagnostics;
using System.Text.Json;

if (!File.Exists("sites.json"))
{
    Console.WriteLine("Error file sites.json not found");
    return;
}

var json = File.ReadAllText("sites.json");
var urls = JsonSerializer.Deserialize<string[]>(json) ?? [];

if (urls.Length == 0)
{
    Console.WriteLine("No urls configured in sites.json`");
    return;
}

using var client = new HttpClient{Timeout = TimeSpan.FromSeconds(5)};
var storage = new Storage("sitepulse.db");
var tasks = urls.Select(url => CheckSiteAsync(client, url));
var results = await Task.WhenAll(tasks);

foreach (var r in results)
{
    var status = r.IsUp ? "UP" : "DOWN";
    if (r.Error is not null)
        Console.WriteLine($"[{status}] {r.Url} | Error: {r.Error} ({r.LatencyMs} ms)");
    else
        Console.WriteLine($"[{status}] {r.Url} | {r.StatusCode} | {r.LatencyMs} ms");
    storage.Save(r);
}

Console.WriteLine($"Total checks saved: {storage.Count()}");
storage.PrintSummary();

static async Task<CheckResult> CheckSiteAsync(HttpClient client, string url)
{
    var sw = Stopwatch.StartNew();
    try
    {
        var response = await client.GetAsync(url);
        sw.Stop();
        return new CheckResult(url, response.IsSuccessStatusCode, (int)response.StatusCode, sw.ElapsedMilliseconds,null, DateTime.UtcNow);
    }
    catch (Exception ex)
    {
        sw.Stop();
        return new CheckResult(url, false, null, sw.ElapsedMilliseconds, ex.Message, DateTime.UtcNow);
    }
}
public record CheckResult(string Url, bool IsUp, int? StatusCode, long LatencyMs, string? Error, DateTime CheckedAtUtc);
