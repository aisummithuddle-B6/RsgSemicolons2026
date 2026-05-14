namespace webApi.Contracts.Admin;

public sealed class AdminDashboardResponse
{
    public Guid TenantId { get; init; }

    public string TenantCode { get; init; } = string.Empty;

    public string TenantName { get; init; } = string.Empty;

    public string TenantSchemaName { get; init; } = string.Empty;

    public int UserCount { get; init; }

    public int RoleCount { get; init; }

    public int PermissionCount { get; init; }

    public int RegisteredSchemaCount { get; init; }
}
