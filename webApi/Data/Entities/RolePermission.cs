namespace webApi.Data.Entities;

public sealed class RolePermission
{
    public Guid RolePermissionId { get; set; }

    public Guid RoleId { get; set; }

    public Guid PermissionId { get; set; }

    public string GrantType { get; set; } = "Allow";
}
