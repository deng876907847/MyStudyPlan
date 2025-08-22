using Microsoft.AspNetCore.Authorization;

namespace Abac;

public sealed record Document(
    string Id,
    string OwnerId,
    string TenantId,
    string Classification // Public | Internal | Confidential
);

public sealed class CanEditDocumentRequirement : IAuthorizationRequirement
{
    public bool AllowAfterHours { get; }
    public CanEditDocumentRequirement(bool allowAfterHours = false) => AllowAfterHours = allowAfterHours;
}

public sealed class DocumentEditAuthorizationHandler
    : AuthorizationHandler<CanEditDocumentRequirement, Document>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CanEditDocumentRequirement requirement,
        Document resource)
    {
        var userId = context.User.FindFirst("sub")?.Value;
        var roles = context.User.FindAll("role").Select(c => c.Value);
        var tenant = context.User.FindFirst("tenant")?.Value;

        var isOwner = !string.IsNullOrEmpty(userId) && userId == resource.OwnerId;
        var sameTenant = !string.IsNullOrEmpty(tenant) && tenant == resource.TenantId;
        var isConfidential = string.Equals(resource.Classification, "Confidential", StringComparison.OrdinalIgnoreCase);

        var hour = DateTimeOffset.UtcNow.Hour;
        var inBusinessHours = hour is >= 1 and <= 16; // 示例时间窗口（UTC）

        if (sameTenant)
        {
            if (isOwner && (!isConfidential || requirement.AllowAfterHours || inBusinessHours))
                context.Succeed(requirement);

            if (roles.Contains("Editor", StringComparer.OrdinalIgnoreCase) && !isConfidential)
                context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}