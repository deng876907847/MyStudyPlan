using System.Net.Http.Json;

var apiBase = Environment.GetEnvironmentVariable("INGEST_URL") ?? "http://localhost:8080";
var deviceKey = Environment.GetEnvironmentVariable("DEVICE_KEY") ?? "dev-change-me";
var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

while (true)
{
    var payload = new
    {
        deviceId = "pi-01",
        temperature = 20 + Random.Shared.NextDouble() * 10,
        ts = DateTimeOffset.UtcNow
    };

    using var req = new HttpRequestMessage(HttpMethod.Post, $"{apiBase}/ingest");
    req.Headers.Add("X-Device-Key", deviceKey);
    req.Content = JsonContent.Create(payload);

    try
    {
        var res = await client.SendAsync(req);
        Console.WriteLine($"{DateTime.Now:HH:mm:ss} {res.StatusCode}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Send failed: {ex.Message}");
    }

    await Task.Delay(TimeSpan.FromSeconds(5));
}