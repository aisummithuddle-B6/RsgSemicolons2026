namespace webApi.Contracts.Admin;

public sealed class RoleResponse
{
    public Guid RoleId { get; init; }

    public string RoleCode { get; init; } = string.Empty;

    public string RoleName { get; init; } = string.Empty;

    public bool IsSystemRole { get; init; }

    public string Status { get; init; } = string.Empty;

    public int UserCount { get; init; }

    public int PermissionCount { get; init; }

    public IReadOnlyList<string> PermissionCodes { get; init; } = [];
}
