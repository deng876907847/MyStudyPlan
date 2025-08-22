using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AopSamples;

// MVC 过滤器：统一验证失败 → ProblemDetails
public sealed class ValidationProblemFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.ModelState.IsValid)
        {
            context.Result = new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState));
            return;
        }
        await next();
    }
}

// Minimal API Endpoint Filter：示例 API Key 校验（演示用途）
public sealed class ApiKeyEndpointFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext ctx, EndpointFilterDelegate next)
    {
        var expected = Environment.GetEnvironmentVariable("API_KEY");
        var provided = ctx.HttpContext.Request.Headers["X-Api-Key"].ToString();
        if (string.IsNullOrWhiteSpace(expected) || provided != expected)
            return Results.Unauthorized();
        return await next(ctx);
    }
}