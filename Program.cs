using System.Diagnostics;

string[] urls =
[
    "https://marceloxf.dev",
    "https://github.com/marceloxf",
    "https://marceloxf.dev/xxxx"
];
using var client = new HttpClient{Timeout = TimeSpan.FromSeconds(5)};

foreach (var url in urls)
{
    await CheckSiteAsync(client, url);
}

static async Task CheckSiteAsync(HttpClient client, string url)
{
    var sw = Stopwatch.StartNew();
    try
    {
        var response = await client.GetAsync(url);
        sw.Stop();
        var status = response.IsSuccessStatusCode ? "UP" : "DOWN";
        Console.WriteLine($"[{status}] {url} | {(int)response.StatusCode} | {sw.ElapsedMilliseconds} ms");
    }
    catch (Exception ex)
    {
        sw.Stop();
        Console.WriteLine($"[DOWN] {url} | Error: {ex.Message}");
    }
}
