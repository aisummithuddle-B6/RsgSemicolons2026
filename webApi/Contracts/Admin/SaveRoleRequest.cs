namespace webApi.Contracts.Admin;

public sealed class SaveRoleRequest
{
    public Guid? RoleId { get; init; }

    public string RoleCode { get; init; } = string.Empty;

    public string RoleName { get; init; } = string.Empty;

    public string Status { get; init; } = "Active";

    public bool IsSystemRole { get; init; }

    public IReadOnlyList<string> PermissionCodes { get; init; } = [];
}
