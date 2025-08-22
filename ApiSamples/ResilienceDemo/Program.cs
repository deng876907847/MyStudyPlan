using System.Net;
using Resilience;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(o => { o.SingleLine = true; o.TimestampFormat = "HH:mm:ss "; });

// 注册 HttpClient + Polly 策略，并保留熔断器引用以便观察状态
builder.Services.AddResilientRemoteApi(out var circuit);

var app = builder.Build();

app.MapGet("/resilience/retry", async (IHttpClientFactory f) =>
{
    var c = f.CreateClient("remote");
    // httpstat.us 500：稳定返回 500，便于观察重试
    var res = await c.GetAsync("https://httpstat.us/500");
    return Results.Json(new { status = (int)res.StatusCode });
});

app.MapGet("/resilience/timeout", async (IHttpClientFactory f) =>
{
    var c = f.CreateClient("remote");
    // 触发 per-try 3s 超时（httpbin delay 5s）
    try
    {
        var res = await c.GetAsync("delay/5");
        return Results.Json(new { status = (int)res.StatusCode });
    }
    catch (Exception ex)
    {
        return Results.Json(new { error = ex.GetType().Name, message = ex.Message }, statusCode: (int)HttpStatusCode.GatewayTimeout);
    }
});

app.MapGet("/resilience/circuit", async (IHttpClientFactory f) =>
{
    var c = f.CreateClient("remote");
    HttpStatusCode code;
    string? error = null;
    try
    {
        var res = await c.GetAsync("status/500");
        code = res.StatusCode;
    }
    catch (Exception ex)
    {
        code = HttpStatusCode.ServiceUnavailable;
        error = ex.GetType().Name;
    }

    return Results.Json(new
    {
        status = (int)code,
        circuit = circuit.CircuitState.ToString()
    });
});

app.Run("http://0.0.0.0:8082");