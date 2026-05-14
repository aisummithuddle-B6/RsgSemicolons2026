namespace webApi.Data.Queries;

public sealed class UserRecord
{
    public Guid UserId { get; init; }

    public string UserName { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string PersonaType { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public string RoleCodes { get; init; } = string.Empty;

    public string RoleNames { get; init; } = string.Empty;
}
