namespace webApi.Data.Queries;

public sealed class SavedRoleRecord
{
    public Guid RoleId { get; init; }

    public string RoleCode { get; init; } = string.Empty;

    public string RoleName { get; init; } = string.Empty;

    public bool IsSystemRole { get; init; }

    public string Status { get; init; } = string.Empty;
}
