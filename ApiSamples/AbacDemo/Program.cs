using System.Security.Claims;
using Abac;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("Document.Edit", p => p.Requirements.Add(new CanEditDocumentRequirement(allowAfterHours: false)));
});
builder.Services.AddSingleton<IAuthorizationHandler, DocumentEditAuthorizationHandler>();
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(o => { o.SingleLine = true; o.TimestampFormat = "HH:mm:ss "; });

var app = builder.Build();

// 模拟认证：从请求头构造 ClaimsPrincipal（X-User / X-Tenant / X-Roles）
app.Use(async (ctx, next) =>
{
    var user = ctx.Request.Headers["X-User"].ToString();
    var tenant = ctx.Request.Headers["X-Tenant"].ToString();
    var roles = ctx.Request.Headers["X-Roles"].ToString(); // 逗号分隔

    if (!string.IsNullOrWhiteSpace(user))
    {
        var claims = new List<Claim> { new("sub", user) };
        if (!string.IsNullOrWhiteSpace(tenant)) claims.Add(new("tenant", tenant));
        if (!string.IsNullOrWhiteSpace(roles))
        {
            foreach (var r in roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                claims.Add(new Claim("role", r));
        }
        ctx.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "demo"));
    }

    await next();
});

// 内存中的示例文档
var docs = new Dictionary<string, Document>
{
    ["1"] = new("1", OwnerId: "u1", TenantId: "t1", Classification: "Public"),
    ["2"] = new("2", OwnerId: "u2", TenantId: "t1", Classification: "Confidential"),
    ["3"] = new("3", OwnerId: "u3", TenantId: "t2", Classification: "Internal"),
};

app.MapGet("/docs/{id}", (string id) =>
{
    return docs.TryGetValue(id, out var doc) ? Results.Ok(doc) : Results.NotFound();
});

app.MapPut("/docs/{id}", async (string id, EditDto dto, IAuthorizationService auth, ClaimsPrincipal user) =>
{
    if (!docs.TryGetValue(id, out var doc))
        return Results.NotFound();

    var decision = await auth.AuthorizeAsync(user, doc, new CanEditDocumentRequirement());
    if (!decision.Succeeded)
        return Results.Forbid();

    // 简化：仅修改标题，不持久化
    return Results.Ok(new { id, title = dto.Title, editedBy = user.FindFirst("sub")?.Value });
});

app.Run("http://0.0.0.0:8081");

public record EditDto(string Title);