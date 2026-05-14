using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using webApi.Contracts.Admin;
using webApi.Data;
using webApi.Data.Queries;

namespace webApi.Services;

public sealed class AdminService(RmisDbContext dbContext, PasswordHasher<object> passwordHasher)
{
    public async Task<AdminDashboardResponse?> GetDashboardAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var dashboardRows = await dbContext.DashboardRecords
            .FromSqlInterpolated($"EXEC cfg.usp_GetAdminDashboard {tenantId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var dashboard = dashboardRows.SingleOrDefault();

        if (dashboard is null)
        {
            return null;
        }

        return new AdminDashboardResponse
        {
            TenantId = dashboard.TenantId,
            TenantCode = dashboard.TenantCode,
            TenantName = dashboard.TenantName,
            TenantSchemaName = dashboard.TenantSchemaName,
            UserCount = dashboard.UserCount,
            RoleCount = dashboard.RoleCount,
            PermissionCount = dashboard.PermissionCount,
            RegisteredSchemaCount = dashboard.RegisteredSchemaCount
        };
    }

    public async Task<IReadOnlyList<PermissionResponse>> GetPermissionsAsync(CancellationToken cancellationToken)
    {
        var records = await dbContext.PermissionRecords
            .FromSqlRaw("EXEC sec.usp_GetPermissions")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return records
            .Select(record => new PermissionResponse
            {
                PermissionId = record.PermissionId,
                PermissionCode = record.PermissionCode,
                PermissionName = record.PermissionName,
                ModuleName = record.ModuleName,
                Description = record.Description
            })
            .ToArray();
    }

    public async Task<IReadOnlyList<RoleResponse>> GetRolesAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var roles = await dbContext.RoleRecords
            .FromSqlInterpolated($"EXEC sec.usp_GetTenantRoles {tenantId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var results = new List<RoleResponse>(roles.Count);
        foreach (var role in roles)
        {
            var permissionRows = await dbContext.PermissionRecords
                .FromSqlInterpolated($"EXEC sec.usp_GetRolePermissions {role.RoleId}")
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            var permissionCodes = permissionRows.Select(item => item.PermissionCode).ToList();

            results.Add(new RoleResponse
            {
                RoleId = role.RoleId,
                RoleCode = role.RoleCode,
                RoleName = role.RoleName,
                IsSystemRole = role.IsSystemRole,
                Status = role.Status,
                UserCount = role.UserCount,
                PermissionCount = role.PermissionCount,
                PermissionCodes = permissionCodes.Order().ToArray()
            });
        }

        return results;
    }

    public async Task<RoleResponse> SaveRoleAsync(Guid tenantId, SaveRoleRequest request, CancellationToken cancellationToken)
    {
        var savedRoleRows = await dbContext.SavedRoleRecords
            .FromSqlInterpolated(
                $"""
                EXEC sec.usp_SaveRole
                    @TenantId={tenantId},
                    @RoleId={request.RoleId},
                    @RoleCode={request.RoleCode},
                    @RoleName={request.RoleName},
                    @Status={request.Status},
                    @IsSystemRole={request.IsSystemRole}
                """)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var savedRole = savedRoleRows.Single();

        var permissionCodesCsv = string.Join(",", request.PermissionCodes.Distinct(StringComparer.OrdinalIgnoreCase));
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC sec.usp_SetRolePermissions @RoleId={savedRole.RoleId}, @PermissionCodesCsv={permissionCodesCsv}",
            cancellationToken);

        var permissionRows = await dbContext.PermissionRecords
            .FromSqlInterpolated($"EXEC sec.usp_GetRolePermissions {savedRole.RoleId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var permissionCodes = permissionRows.Select(item => item.PermissionCode).ToList();

        return new RoleResponse
        {
            RoleId = savedRole.RoleId,
            RoleCode = savedRole.RoleCode,
            RoleName = savedRole.RoleName,
            IsSystemRole = savedRole.IsSystemRole,
            Status = savedRole.Status,
            UserCount = 0,
            PermissionCount = permissionCodes.Count,
            PermissionCodes = permissionCodes.Order().ToArray()
        };
    }

    public async Task<IReadOnlyList<UserResponse>> GetUsersAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var users = await dbContext.UserRecords
            .FromSqlInterpolated($"EXEC sec.usp_GetTenantUsers {tenantId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return users
            .Select(user => new UserResponse
            {
                UserId = user.UserId,
                UserName = user.UserName,
                DisplayName = user.DisplayName,
                Email = user.Email,
                PersonaType = user.PersonaType,
                Status = user.Status,
                RoleCodes = SplitCsv(user.RoleCodes),
                RoleNames = SplitCsv(user.RoleNames)
            })
            .ToArray();
    }

    public async Task<UserResponse> SaveUserAsync(
        Guid tenantId,
        Guid actingUserId,
        SaveUserRequest request,
        CancellationToken cancellationToken)
    {
        string passwordHash = string.Empty;
        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            passwordHash = passwordHasher.HashPassword(new object(), request.Password);
        }

        var savedUserRows = await dbContext.SavedUserRecords
            .FromSqlInterpolated(
                $"""
                EXEC sec.usp_SaveUser
                    @TenantId={tenantId},
                    @UserId={request.UserId},
                    @OrganizationId={null},
                    @UserName={request.UserName},
                    @DisplayName={request.DisplayName},
                    @Email={request.Email},
                    @PersonaType={request.PersonaType},
                    @Status={request.Status},
                    @PasswordHash={passwordHash}
                """)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var savedUser = savedUserRows.Single();

        var roleCodesCsv = string.Join(",", request.RoleCodes.Distinct(StringComparer.OrdinalIgnoreCase));
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC sec.usp_SetUserRoles @UserId={savedUser.UserId}, @RoleCodesCsv={roleCodesCsv}, @AssignedByUserId={actingUserId}",
            cancellationToken);

        var roles = await dbContext.UserRoleRecords
            .FromSqlInterpolated($"EXEC sec.usp_GetUserRoles {savedUser.UserId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return new UserResponse
        {
            UserId = savedUser.UserId,
            UserName = savedUser.UserName,
            DisplayName = savedUser.DisplayName,
            Email = savedUser.Email,
            PersonaType = savedUser.PersonaType,
            Status = savedUser.Status,
            RoleCodes = roles.Select(role => role.RoleCode).ToArray(),
            RoleNames = roles.Select(role => role.RoleName).ToArray()
        };
    }

    private static string[] SplitCsv(string? csv)
    {
        return string.IsNullOrWhiteSpace(csv)
            ? []
            : csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
