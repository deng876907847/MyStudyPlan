using AopSamples;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// 1) 注册业务与装饰器（无需第三方库的基本写法）
builder.Services.AddScoped<IPriceService, PriceService>();
builder.Services.AddScoped<PriceServiceLoggingDecorator>();
// 使用工厂手动装饰（等价于 Scrutor 的 Decorate）
builder.Services.AddScoped<IPriceService>(sp =>
{
    var inner = ActivatorUtilities.CreateInstance<PriceService>(sp);
    var logger = sp.GetRequiredService<ILogger<PriceServiceLoggingDecorator>>();
    return new PriceServiceLoggingDecorator(inner, logger);
});

// 2) MVC 过滤器全局启用（若使用 Controllers）
builder.Services.AddControllers(options =>
{
    options.Filters.Add(new AopSamples.ValidationProblemFilter());
});

// 3) Minimal API 的 Endpoint Filter 示例
var app = builder.Build();
app.MapGet("/price/{sku}", async (string sku, IPriceService svc) =>
{
    var price = await svc.GetPriceAsync(sku);
    return Results.Ok(new { sku, price });
})
.AddEndpointFilter(new AopSamples.ApiKeyEndpointFilter());

app.Run();

// 备注：如果使用 Scrutor，也可这样注册：
// builder.Services.AddScoped<IPriceService, PriceService>();
// builder.Services.Decorate<IPriceService, PriceServiceLoggingDecorator>();