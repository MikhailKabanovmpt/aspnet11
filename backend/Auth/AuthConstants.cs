namespace OnlineStoreApi.Auth;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string User = "User";
}

/// <summary>Имена claims в JWT (без автоматического переименования на стороне ASP.NET).</summary>
public static class AppClaims
{
    public const string UserId = "sub";
    public const string Login = "unique_name";
    public const string Role = "role";
}

public static class AuthPolicies
{
    /// <summary>Role-based policy: только роль Admin.</summary>
    public const string AdminOnly = "AdminOnly";

    /// <summary>
    /// Resource-based policy: владелец ресурса или Admin.
    /// Применяется императивно через IAuthorizationService.AuthorizeAsync(user, resource, policy),
    /// а не атрибутом [Authorize] (в атрибуте ресурса ещё нет).
    /// </summary>
    public const string OwnerOrAdmin = "OwnerOrAdmin";
}

public static class RateLimitPolicies
{
    public const string Login = "login";
}

public static class CorsPolicies
{
    public const string Frontend = "Frontend";
}
