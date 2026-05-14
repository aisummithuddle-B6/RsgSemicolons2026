namespace webApi.Data.Queries;

public sealed class UserRoleRecord
{
    public Guid RoleId { get; init; }

    public string RoleCode { get; init; } = string.Empty;

    public string RoleName { get; init; } = string.Empty;
}
