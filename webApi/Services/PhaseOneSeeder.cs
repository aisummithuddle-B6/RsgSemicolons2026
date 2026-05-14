using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using webApi.Data;
using webApi.Data.Entities;
using webApi.Security;

namespace webApi.Services;

public sealed class PhaseOneSeeder(RmisDbContext dbContext, PasswordHasher<object> passwordHasher, ILogger<PhaseOneSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var tenant = await EnsureTenantAsync(cancellationToken);
        await EnsurePermissionsAsync(cancellationToken);
        var roles = await EnsureRolesAsync(tenant.TenantId, cancellationToken);
        await EnsureTenantSchemaRegistryAsync(tenant.TenantId, cancellationToken);
        await EnsureUsersAsync(tenant.TenantId, roles, cancellationToken);
    }

    private async Task<Tenant> EnsureTenantAsync(CancellationToken cancellationToken)
    {
        var tenant = await dbContext.Tenants.SingleOrDefaultAsync(t => t.TenantCode == "DEMO", cancellationToken);
        if (tenant is not null)
        {
            return tenant;
        }

        tenant = new Tenant
        {
            TenantId = Guid.NewGuid(),
            TenantCode = "DEMO",
            TenantName = "Demo RMIS Tenant",
            TenantType = "Internal",
            Status = "Active",
            TenantSchemaName = "tenant_demo"
        };

        dbContext.Tenants.Add(tenant);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded demo tenant {TenantCode}.", tenant.TenantCode);
        return tenant;
    }

    private async Task EnsurePermissionsAsync(CancellationToken cancellationToken)
    {
        var existingCodes = await dbContext.Permissions
            .Select(permission => permission.PermissionCode)
            .ToHashSetAsync(cancellationToken);

        foreach (var seed in PermissionCatalog.Seeds.Where(seed => !existingCodes.Contains(seed.Code)))
        {
            dbContext.Permissions.Add(new Permission
            {
                PermissionId = Guid.NewGuid(),
                PermissionCode = seed.Code,
                PermissionName = seed.Name,
                ModuleName = seed.ModuleName,
                Description = seed.Name
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<Dictionary<string, Role>> EnsureRolesAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var desiredRoles = new[]
        {
            new RoleSeed("ADMIN", "Admin", true, "Active"),
            new RoleSeed("OPERATIONS_TEAM", "Operations Team", true, "Active"),
            new RoleSeed("SUPPORT_TEAM", "Support Team", true, "Active"),
            new RoleSeed("ADJUSTER", "Adjuster", true, "Active"),
            new RoleSeed("EMPLOYEE_SUPERVISOR", "Employee Supervisor", true, "Active")
        };

        var roles = await dbContext.Roles
            .Where(role => role.TenantId == tenantId)
            .ToDictionaryAsync(role => role.RoleCode, cancellationToken);

        foreach (var roleSeed in desiredRoles.Where(roleSeed => !roles.ContainsKey(roleSeed.RoleCode)))
        {
            var role = new Role
            {
                RoleId = Guid.NewGuid(),
                TenantId = tenantId,
                RoleCode = roleSeed.RoleCode,
                RoleName = roleSeed.RoleName,
                IsSystemRole = roleSeed.IsSystemRole,
                Status = roleSeed.Status
            };
            roles[role.RoleCode] = role;
            dbContext.Roles.Add(role);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var permissionMap = await dbContext.Permissions.ToDictionaryAsync(permission => permission.PermissionCode, cancellationToken);
        await EnsureRolePermissionsAsync(roles["ADMIN"], PermissionCatalog.Seeds.Select(seed => seed.Code), permissionMap, cancellationToken);
        await EnsureRolePermissionsAsync(roles["OPERATIONS_TEAM"], [PermissionCatalog.OperationsMonitor], permissionMap, cancellationToken);
        await EnsureRolePermissionsAsync(roles["SUPPORT_TEAM"], [PermissionCatalog.SupportDiagnosticsRead], permissionMap, cancellationToken);
        await EnsureRolePermissionsAsync(roles["ADJUSTER"], [PermissionCatalog.ClaimsAssignedRead, PermissionCatalog.ClaimsAssignedUpdate], permissionMap, cancellationToken);
        await EnsureRolePermissionsAsync(roles["EMPLOYEE_SUPERVISOR"], [PermissionCatalog.IncidentsSubmit, PermissionCatalog.IncidentsSupervisorReview], permissionMap, cancellationToken);

        return roles;
    }

    private async Task EnsureRolePermissionsAsync(
        Role role,
        IEnumerable<string> permissionCodes,
        IReadOnlyDictionary<string, Permission> permissionMap,
        CancellationToken cancellationToken)
    {
        var existingRolePermissionIds = await dbContext.RolePermissions
            .Where(rolePermission => rolePermission.RoleId == role.RoleId)
            .Select(rolePermission => rolePermission.PermissionId)
            .ToHashSetAsync(cancellationToken);

        foreach (var code in permissionCodes)
        {
            var permissionId = permissionMap[code].PermissionId;
            if (existingRolePermissionIds.Contains(permissionId))
            {
                continue;
            }

            dbContext.RolePermissions.Add(new RolePermission
            {
                RolePermissionId = Guid.NewGuid(),
                RoleId = role.RoleId,
                PermissionId = permissionId,
                GrantType = "Allow"
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureTenantSchemaRegistryAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        if (await dbContext.TenantSchemaRegistries.AnyAsync(registry => registry.TenantId == tenantId, cancellationToken))
        {
            return;
        }

        dbContext.TenantSchemaRegistries.AddRange(
            new TenantSchemaRegistry
            {
                TenantSchemaRegistryId = Guid.NewGuid(),
                TenantId = tenantId,
                SchemaPurpose = "Operational",
                SchemaName = "tenant_demo"
            },
            new TenantSchemaRegistry
            {
                TenantSchemaRegistryId = Guid.NewGuid(),
                TenantId = tenantId,
                SchemaPurpose = "Staging",
                SchemaName = "tenant_demo_stg"
            });

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureUsersAsync(Guid tenantId, IReadOnlyDictionary<string, Role> roles, CancellationToken cancellationToken)
    {
        var users = new[]
        {
            new UserSeed("admin", "RMIS Admin", "admin@demo.local", "admin", "P@ssw0rd!", "ADMIN"),
            new UserSeed("opslead", "Operations Lead", "ops@demo.local", "operations-team", "P@ssw0rd!", "OPERATIONS_TEAM"),
            new UserSeed("support1", "Support Analyst", "support@demo.local", "support-team", "P@ssw0rd!", "SUPPORT_TEAM"),
            new UserSeed("adjuster1", "Primary Adjuster", "adjuster@demo.local", "adjuster", "P@ssw0rd!", "ADJUSTER"),
            new UserSeed("supervisor1", "Employee Supervisor", "supervisor@demo.local", "employee-supervisor", "P@ssw0rd!", "EMPLOYEE_SUPERVISOR")
        };

        foreach (var seed in users)
        {
            var user = await dbContext.Users.SingleOrDefaultAsync(
                item => item.TenantId == tenantId && item.UserName == seed.UserName,
                cancellationToken);

            if (user is null)
            {
                user = new AppUser
                {
                    UserId = Guid.NewGuid(),
                    TenantId = tenantId,
                    UserName = seed.UserName,
                    DisplayName = seed.DisplayName,
                    Email = seed.Email,
                    PersonaType = seed.PersonaType,
                    Status = "Active",
                    PasswordHash = passwordHasher.HashPassword(new object(), seed.Password)
                };

                dbContext.Users.Add(user);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            if (!await dbContext.UserRoles.AnyAsync(
                    userRole => userRole.UserId == user.UserId && userRole.RoleId == roles[seed.RoleCode].RoleId,
                    cancellationToken))
            {
                dbContext.UserRoles.Add(new UserRole
                {
                    UserRoleId = Guid.NewGuid(),
                    UserId = user.UserId,
                    RoleId = roles[seed.RoleCode].RoleId
                });
                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }
    }

    private sealed record RoleSeed(string RoleCode, string RoleName, bool IsSystemRole, string Status);

    private sealed record UserSeed(
        string UserName,
        string DisplayName,
        string Email,
        string PersonaType,
        string Password,
        string RoleCode);
}
