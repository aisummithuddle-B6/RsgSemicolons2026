namespace webApi.Data.Entities;

public sealed class TenantSchemaRegistry
{
    public Guid TenantSchemaRegistryId { get; set; }

    public Guid TenantId { get; set; }

    public string SchemaPurpose { get; set; } = string.Empty;

    public string SchemaName { get; set; } = string.Empty;
}
