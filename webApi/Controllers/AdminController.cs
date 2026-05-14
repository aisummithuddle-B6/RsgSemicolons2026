using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using webApi.Contracts.Admin;
using webApi.Security;
using webApi.Services;

namespace webApi.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize]
public sealed class AdminController(AdminService adminService) : ControllerBase
{
    [Authorize(Policy = PermissionCatalog.AdminDashboardView)]
    [HttpGet("dashboard")]
    public async Task<ActionResult<AdminDashboardResponse>> GetDashboard(CancellationToken cancellationToken)
    {
        var dashboard = await adminService.GetDashboardAsync(User.GetRequiredTenantId(), cancellationToken);
        return dashboard is null ? NotFound() : Ok(dashboard);
    }

    [Authorize(Policy = PermissionCatalog.AdminPermissionsView)]
    [HttpGet("permissions")]
    public async Task<ActionResult<IReadOnlyList<PermissionResponse>>> GetPermissions(CancellationToken cancellationToken)
    {
        return Ok(await adminService.GetPermissionsAsync(cancellationToken));
    }

    [Authorize(Policy = PermissionCatalog.AdminRolesManage)]
    [HttpGet("roles")]
    public async Task<ActionResult<IReadOnlyList<RoleResponse>>> GetRoles(CancellationToken cancellationToken)
    {
        return Ok(await adminService.GetRolesAsync(User.GetRequiredTenantId(), cancellationToken));
    }

    [Authorize(Policy = PermissionCatalog.AdminRolesManage)]
    [HttpPost("roles")]
    public async Task<ActionResult<RoleResponse>> SaveRole(
        [FromBody] SaveRoleRequest request,
        CancellationToken cancellationToken)
    {
        var role = await adminService.SaveRoleAsync(User.GetRequiredTenantId(), request, cancellationToken);
        return Ok(role);
    }

    [Authorize(Policy = PermissionCatalog.AdminUsersManage)]
    [HttpGet("users")]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetUsers(CancellationToken cancellationToken)
    {
        return Ok(await adminService.GetUsersAsync(User.GetRequiredTenantId(), cancellationToken));
    }

    [Authorize(Policy = PermissionCatalog.AdminUsersManage)]
    [HttpPost("users")]
    public async Task<ActionResult<UserResponse>> SaveUser(
        [FromBody] SaveUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await adminService.SaveUserAsync(
            User.GetRequiredTenantId(),
            User.GetRequiredUserId(),
            request,
            cancellationToken);

        return Ok(user);
    }
}
