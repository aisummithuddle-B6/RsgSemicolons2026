namespace webApi.Security;

public static class PermissionCatalog
{
    public const string AdminDashboardView = "admin.dashboard.view";
    public const string AdminUsersManage = "admin.users.manage";
    public const string AdminRolesManage = "admin.roles.manage";
    public const string AdminPermissionsView = "admin.permissions.view";
    public const string AdminSchemasView = "admin.schemas.view";
    public const string AdminSchemasManage = "admin.schemas.manage";
    public const string ScreenAdminDashboard = "screen.admin.dashboard";
    public const string ScreenAdminUsers = "screen.admin.users";
    public const string ScreenAdminRoles = "screen.admin.roles";
    public const string OperationsMonitor = "operations.monitor";
    public const string SupportDiagnosticsRead = "support.diagnostics.read";
    public const string ClaimsAssignedRead = "claims.assigned.read";
    public const string ClaimsAssignedUpdate = "claims.assigned.update";
    public const string IncidentsSubmit = "incidents.submit";
    public const string IncidentsSupervisorReview = "incidents.employee-supervisor.review";

    public static IReadOnlyList<PermissionSeed> Seeds { get; } =
    [
        new(AdminDashboardView, "View admin dashboard", "Security"),
        new(AdminUsersManage, "Manage users", "Security"),
        new(AdminRolesManage, "Manage roles", "Security"),
        new(AdminPermissionsView, "View permissions", "Security"),
        new(AdminSchemasView, "View tenant schemas", "Security"),
        new(AdminSchemasManage, "Manage tenant schemas", "Security"),
        new(ScreenAdminDashboard, "View admin dashboard screen", "UI"),
        new(ScreenAdminUsers, "View user management screen", "UI"),
        new(ScreenAdminRoles, "View role management screen", "UI"),
        new(OperationsMonitor, "Monitor operational ingestion and workflow health", "Operations"),
        new(SupportDiagnosticsRead, "Read support diagnostics and audit detail", "Support"),
        new(ClaimsAssignedRead, "Read assigned claims and incidents", "Claims"),
        new(ClaimsAssignedUpdate, "Update assigned claims and incidents", "Claims"),
        new(IncidentsSubmit, "Submit incidents", "Incidents"),
        new(IncidentsSupervisorReview, "Review employee incidents as supervisor", "Incidents")
    ];
}

public sealed record PermissionSeed(string Code, string Name, string ModuleName);
