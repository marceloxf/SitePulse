using System.Diagnostics;

var url = "https://marceloxf.dev";
var client = new HttpClient();
var sw = Stopwatch.StartNew();
var response = await client.GetAsync("https://marceloxf.dev");
sw.Stop();
Console.WriteLine($"[UP] {url} | {(int)response.StatusCode} | {sw.ElapsedMilliseconds} ms");