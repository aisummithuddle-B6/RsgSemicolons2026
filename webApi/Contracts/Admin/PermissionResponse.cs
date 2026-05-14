namespace webApi.Contracts.Admin;

public sealed class PermissionResponse
{
    public Guid PermissionId { get; init; }

    public string PermissionCode { get; init; } = string.Empty;

    public string PermissionName { get; init; } = string.Empty;

    public string ModuleName { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;
}
