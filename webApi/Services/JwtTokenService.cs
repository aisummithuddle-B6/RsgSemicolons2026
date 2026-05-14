using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using webApi.Configuration;
using webApi.Contracts.Auth;
using webApi.Data.Queries;
using webApi.Security;

namespace webApi.Services;

public sealed class JwtTokenService(IOptions<JwtOptions> options)
{
    private readonly JwtOptions _options = options.Value;

    public LoginResponse CreateToken(
        AuthenticatedUserRecord user,
        IReadOnlyCollection<string> roles,
        IReadOnlyCollection<string> permissions)
    {
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(_options.ExpirationMinutes);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Email, user.Email),
            new("display_name", user.DisplayName),
            new(CustomClaimTypes.TenantId, user.TenantId.ToString()),
            new(CustomClaimTypes.TenantCode, user.TenantCode),
            new(CustomClaimTypes.TenantName, user.TenantName),
            new(CustomClaimTypes.TenantSchema, user.TenantSchemaName ?? string.Empty),
            new(CustomClaimTypes.Persona, user.PersonaType ?? string.Empty)
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(permissions.Select(permission => new Claim(CustomClaimTypes.Permission, permission)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        var handler = new JwtSecurityTokenHandler();

        return new LoginResponse
        {
            AccessToken = handler.WriteToken(token),
            ExpiresAtUtc = expiresAtUtc,
            User = new CurrentUserResponse
            {
                TenantId = user.TenantId,
                TenantCode = user.TenantCode,
                TenantName = user.TenantName,
                TenantSchemaName = user.TenantSchemaName ?? string.Empty,
                UserId = user.UserId,
                UserName = user.UserName,
                DisplayName = user.DisplayName,
                Email = user.Email,
                PersonaType = user.PersonaType ?? string.Empty,
                Roles = roles.Order().ToArray(),
                Permissions = permissions.Order().ToArray()
            }
        };
    }
}
