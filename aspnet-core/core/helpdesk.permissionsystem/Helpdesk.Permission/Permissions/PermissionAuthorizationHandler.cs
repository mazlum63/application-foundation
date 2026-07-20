using Helpdesk.Permission.Contracts;
using Microsoft.AspNetCore.Authorization;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Helpdesk.Permission.Permissions;

public class PermissionAuthorizationHandler(IPermissionChecker permissionChecker) : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {

        string? userId = context.User.Claims.FirstOrDefault(c => c.Type == Claims.Subject)?.Value;

        if (string.IsNullOrWhiteSpace(userId))
        {
            context.Fail();
            return;
        }

        var result = await permissionChecker.HasUserPermissionAsync(Guid.Parse(userId), requirement.PermissionName);

        if (result)
            context.Succeed(requirement);
        else
            context.Fail();
    }
}