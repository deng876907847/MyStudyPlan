using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;

namespace Resilience;

public static class PollySetup
{
    public static IAsyncPolicy<HttpResponseMessage> RetryWithJitter() =>
        HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(r => r.StatusCode == HttpStatusCode.RequestTimeout)
            .WaitAndRetryAsync(3, attempt =>
            {
                var jitter = TimeSpan.FromMilliseconds(Random.Shared.Next(50, 250));
                return TimeSpan.FromMilliseconds(100 * Math.Pow(2, attempt)) + jitter;
            });

    public static IAsyncPolicy<HttpResponseMessage> PerTryTimeout(TimeSpan timeout) =>
        Policy.TimeoutAsync<HttpResponseMessage>(timeout);

    public static IAsyncPolicy<HttpResponseMessage> CircuitBreaker() =>
        HttpPolicyExtensions.HandleTransientHttpError()
            .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));

    public static IAsyncPolicy<HttpResponseMessage> Bulkhead() =>
        Policy.BulkheadAsync<HttpResponseMessage>(maxParallelization: 50, maxQueuingActions: 100);

    public static IAsyncPolicy<HttpResponseMessage> OverallTimeout(TimeSpan timeout) =>
        Policy.TimeoutAsync<HttpResponseMessage>(timeout);

    public static IServiceCollection AddResilientRemoteApi(this IServiceCollection services,
        out Polly.CircuitBreaker.AsyncCircuitBreakerPolicy<HttpResponseMessage> circuitRef)
    {
        var retry = RetryWithJitter();
        var perTryTimeout = PerTryTimeout(TimeSpan.FromSeconds(3));
        var circuit = CircuitBreaker();
        var bulkhead = Bulkhead();
        var overallTimeout = OverallTimeout(TimeSpan.FromSeconds(10));

        circuitRef = circuit;

        services.AddHttpClient("remote", c =>
        {
            c.BaseAddress = new Uri("https://httpbin.org/");
            c.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        })
        .AddPolicyHandler(overallTimeout)
        .AddPolicyHandler(bulkhead)
        .AddPolicyHandler(circuit)
        .AddPolicyHandler(retry)
        .AddPolicyHandler(perTryTimeout);

        return services;
    }
}