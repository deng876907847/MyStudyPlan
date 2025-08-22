using Microsoft.Extensions.Logging;

namespace AopSamples;

// 业务接口
public interface IPriceService
{
    Task<decimal> GetPriceAsync(string sku, CancellationToken ct = default);
}

// 真实实现
public sealed class PriceService : IPriceService
{
    public Task<decimal> GetPriceAsync(string sku, CancellationToken ct = default)
        => Task.FromResult(99.9m);
}

// 装饰器（AOP）：在不改动业务实现的情况下附加日志/计时/指标
public sealed class PriceServiceLoggingDecorator : IPriceService
{
    private readonly IPriceService _inner;
    private readonly ILogger<PriceServiceLoggingDecorator> _logger;

    public PriceServiceLoggingDecorator(IPriceService inner, ILogger<PriceServiceLoggingDecorator> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public async Task<decimal> GetPriceAsync(string sku, CancellationToken ct = default)
    {
        var start = DateTime.UtcNow;
        try
        {
            var price = await _inner.GetPriceAsync(sku, ct);
            _logger.LogInformation("GetPrice sku={Sku} price={Price} durationMs={Duration}",
                sku, price, (DateTime.UtcNow - start).TotalMilliseconds);
            return price;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetPrice failed sku={Sku} durationMs={Duration}",
                sku, (DateTime.UtcNow - start).TotalMilliseconds);
            throw;
        }
    }
}