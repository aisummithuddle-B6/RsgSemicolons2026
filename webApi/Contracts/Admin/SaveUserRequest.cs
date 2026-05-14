namespace webApi.Contracts.Admin;

public sealed class SaveUserRequest
{
    public Guid? UserId { get; init; }

    public string UserName { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string PersonaType { get; init; } = string.Empty;

    public string Status { get; init; } = "Active";

    public string Password { get; init; } = string.Empty;

    public IReadOnlyList<string> RoleCodes { get; init; } = [];
}
