namespace webApi.Data.Entities;

public sealed class Permission
{
    public Guid PermissionId { get; set; }

    public string PermissionCode { get; set; } = string.Empty;

    public string PermissionName { get; set; } = string.Empty;

    public string? ModuleName { get; set; }

    public string? Description { get; set; }
}
