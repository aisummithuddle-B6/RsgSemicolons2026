namespace webApi.Contracts.Auth;

public sealed class CurrentUserResponse
{
    public Guid TenantId { get; init; }

    public string TenantCode { get; init; } = string.Empty;

    public string TenantName { get; init; } = string.Empty;

    public string TenantSchemaName { get; init; } = string.Empty;

    public Guid UserId { get; init; }

    public string UserName { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string PersonaType { get; init; } = string.Empty;

    public IReadOnlyList<string> Roles { get; init; } = [];

    public IReadOnlyList<string> Permissions { get; init; } = [];
}
