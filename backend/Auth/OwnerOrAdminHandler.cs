using Microsoft.AspNetCore.Authorization;

namespace OnlineStoreApi.Auth;

/// <summary>
/// Пропускает администратора к любому ресурсу, а обычного пользователя — только к его собственному
/// (Id из claim "sub" должен совпасть с владельцем ресурса).
/// </summary>
public class OwnerOrAdminHandler : AuthorizationHandler<OwnerOrAdminRequirement, IOwnedResource>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OwnerOrAdminRequirement requirement,
        IOwnedResource resource)
    {
        if (context.User.IsInRole(AppRoles.Admin))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var sub = context.User.FindFirst(AppClaims.UserId)?.Value;
        if (int.TryParse(sub, out var userId) && userId == resource.OwnerId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
