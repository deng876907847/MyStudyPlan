using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRateLimiter(o =>
{
    o.AddPolicy("ingest", http => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: http.Connection.RemoteIpAddress?.ToString() ?? "anon",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 12, // 每分钟 12 次
            QueueLimit = 0,
            Window = TimeSpan.FromMinutes(1)
        }));
});
var app = builder.Build();

app.UseRateLimiter();

app.MapPost("/ingest", (HttpRequest req, dynamic body) =>
{
    var deviceKey = req.Headers["X-Device-Key"].ToString();
    if (string.IsNullOrEmpty(deviceKey) || deviceKey != Environment.GetEnvironmentVariable("DEVICE_KEY"))
        return Results.Unauthorized();

    // TODO: 验签/HMAC；保存数据
    return Results.Accepted();
})
.RequireRateLimiting("ingest");

app.Run();