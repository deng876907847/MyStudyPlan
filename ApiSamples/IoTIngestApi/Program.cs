using System.Net.Mime;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Kestrel & URLs
builder.WebHost.UseKestrel();
builder.Configuration.AddEnvironmentVariables();

// Logging: 内置控制台结构化日志
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(o =>
{
    o.SingleLine = true;
    o.TimestampFormat = "HH:mm:ss ";
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks();

// 速率限制（按远端 IP 分区）
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("ingest", http =>
        RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "anon",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 12, // 每分钟 12 次
                QueueLimit = 0,
                Window = TimeSpan.FromMinutes(1)
            }));
});

var app = builder.Build();

// RequestId 中间件：贯通日志
app.Use(async (ctx, next) =>
{
    const string HeaderName = "X-Request-ID";
    if (!ctx.Request.Headers.TryGetValue(HeaderName, out var rid) || string.IsNullOrWhiteSpace(rid))
    {
        rid = Guid.NewGuid().ToString("n");
        ctx.Response.Headers[HeaderName] = rid;
    }
    using (app.Logger.BeginScope(new Dictionary<string, object> { ["RequestId"] = rid.ToString() }))
    {
        await next();
    }
});

// 基础安全头（适度）
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["Referrer-Policy"] = "no-referrer";
    await next();
});

app.UseRateLimiter();

app.MapHealthChecks("/health");

app.MapPost("/ingest", (HttpRequest req, IngestDto body, ILoggerFactory lf) =>
{
    var logger = lf.CreateLogger("Ingest");
    var deviceKey = req.Headers["X-Device-Key"].ToString();
    var expected = Environment.GetEnvironmentVariable("DEVICE_KEY");

    if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrWhiteSpace(deviceKey) || deviceKey != expected)
    {
        return Results.Unauthorized();
    }

    // 在这里做持久化/队列等，这里先简单打印
    logger.LogInformation("Device {DeviceId} Temp {Temp:F2} at {Ts:o}", body.DeviceId, body.Temperature, body.Ts);

    return Results.Accepted();
})
.RequireRateLimiting("ingest")
.Accepts<IngestDto>(MediaTypeNames.Application.Json)
.Produces(StatusCodes.Status202Accepted)
.Produces(StatusCodes.Status401Unauthorized)
.Produces(StatusCodes.Status429TooManyRequests);

app.Run("http://0.0.0.0:8080");

public record IngestDto(string DeviceId, double Temperature, DateTimeOffset Ts);