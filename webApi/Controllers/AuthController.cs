using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using webApi.Contracts.Auth;
using webApi.Security;
using webApi.Services;

namespace webApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(AuthService authService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var response = await authService.LoginAsync(request, cancellationToken);
        if (response is null)
        {
            return Unauthorized(new { message = "Invalid tenant, username, or password." });
        }

        return Ok(response);
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<CurrentUserResponse> Me()
    {
        var response = new CurrentUserResponse
        {
            TenantId = User.GetRequiredTenantId(),
            TenantCode = User.FindFirst(CustomClaimTypes.TenantCode)?.Value ?? string.Empty,
            TenantName = User.FindFirst(CustomClaimTypes.TenantName)?.Value ?? string.Empty,
            TenantSchemaName = User.FindFirst(CustomClaimTypes.TenantSchema)?.Value ?? string.Empty,
            UserId = User.GetRequiredUserId(),
            UserName = User.Identity?.Name ?? string.Empty,
            DisplayName = User.FindFirst("display_name")?.Value ?? string.Empty,
            Email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty,
            PersonaType = User.FindFirst(CustomClaimTypes.Persona)?.Value ?? string.Empty,
            Roles = User.Claims.Where(claim => claim.Type == System.Security.Claims.ClaimTypes.Role).Select(claim => claim.Value).Distinct().Order().ToArray(),
            Permissions = User.Claims.Where(claim => claim.Type == CustomClaimTypes.Permission).Select(claim => claim.Value).Distinct().Order().ToArray()
        };

        return Ok(response);
    }
}
