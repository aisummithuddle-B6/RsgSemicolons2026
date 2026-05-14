using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using webApi.Contracts.Auth;
using webApi.Data;

namespace webApi.Services;

public sealed class AuthService(
    RmisDbContext dbContext,
    PasswordHasher<object> passwordHasher,
    JwtTokenService jwtTokenService)
{
    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var authRows = await dbContext.AuthenticatedUserRecords
            .FromSqlInterpolated($"EXEC sec.usp_AuthenticateUser {request.TenantCode}, {request.UserName}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var user = authRows.SingleOrDefault();

        if (user is null || !string.Equals(user.Status, "Active", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var verification = passwordHasher.VerifyHashedPassword(
            new object(),
            user.PasswordHash,
            request.Password);

        if (verification == PasswordVerificationResult.Failed)
        {
            return null;
        }

        var roleRows = await dbContext.UserRoleRecords
            .FromSqlInterpolated($"EXEC sec.usp_GetUserRoles {user.UserId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var roles = roleRows.Select(record => record.RoleCode).ToList();

        var permissionRows = await dbContext.PermissionRecords
            .FromSqlInterpolated($"EXEC sec.usp_GetUserPermissions {user.UserId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var permissions = permissionRows.Select(record => record.PermissionCode).ToList();

        return jwtTokenService.CreateToken(user, roles, permissions);
    }
}
