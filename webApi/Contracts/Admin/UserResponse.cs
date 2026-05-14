namespace webApi.Contracts.Admin;

public sealed class UserResponse
{
    public Guid UserId { get; init; }

    public string UserName { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string PersonaType { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public IReadOnlyList<string> RoleCodes { get; init; } = [];

    public IReadOnlyList<string> RoleNames { get; init; } = [];
}
