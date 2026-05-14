namespace webApi.Data.Entities;

public sealed class AppUser
{
    public Guid UserId { get; set; }

    public Guid TenantId { get; set; }

    public Guid? OrganizationId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PersonaType { get; set; }

    public string Status { get; set; } = "Active";

    public string? PasswordHash { get; set; }
}
