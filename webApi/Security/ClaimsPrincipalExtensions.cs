using System.Security.Claims;

namespace webApi.Security;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetRequiredUserId(this ClaimsPrincipal principal)
    {
        return Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("Missing user id claim."));
    }

    public static Guid GetRequiredTenantId(this ClaimsPrincipal principal)
    {
        return Guid.Parse(principal.FindFirstValue(CustomClaimTypes.TenantId)
            ?? throw new InvalidOperationException("Missing tenant id claim."));
    }
}
