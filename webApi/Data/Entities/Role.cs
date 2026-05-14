namespace webApi.Data.Entities;

public sealed class Role
{
    public Guid RoleId { get; set; }

    public Guid TenantId { get; set; }

    public string RoleCode { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    public bool IsSystemRole { get; set; }

    public string Status { get; set; } = "Active";
}
