namespace webApi.Contracts.Auth;

public sealed class LoginRequest
{
    public string TenantCode { get; init; } = string.Empty;

    public string UserName { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;
}
