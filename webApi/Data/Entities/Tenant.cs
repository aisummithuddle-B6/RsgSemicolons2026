namespace webApi.Data.Entities;

public sealed class Tenant
{
    public Guid TenantId { get; set; }

    public string TenantCode { get; set; } = string.Empty;

    public string TenantName { get; set; } = string.Empty;

    public string? TenantType { get; set; }

    public string Status { get; set; } = "Active";

    public string? TenantSchemaName { get; set; }
}
