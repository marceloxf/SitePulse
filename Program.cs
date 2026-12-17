using System.Diagnostics;

var url = "https://marceloxf.dev/";
using var client = new HttpClient{Timeout = TimeSpan.FromSeconds(5)};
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
    Console.WriteLine($"[DOWN] {url}| Error: {ex.Message}");
}


