using Microsoft.EntityFrameworkCore;
using webApi.Data.Entities;
using webApi.Data.Queries;

namespace webApi.Data;

public sealed class RmisDbContext(DbContextOptions<RmisDbContext> options) : DbContext(options)
{
    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<AppUser> Users => Set<AppUser>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<TenantSchemaRegistry> TenantSchemaRegistries => Set<TenantSchemaRegistry>();

    public DbSet<AuthenticatedUserRecord> AuthenticatedUserRecords => Set<AuthenticatedUserRecord>();

    public DbSet<PermissionRecord> PermissionRecords => Set<PermissionRecord>();

    public DbSet<UserRoleRecord> UserRoleRecords => Set<UserRoleRecord>();

    public DbSet<RoleRecord> RoleRecords => Set<RoleRecord>();

    public DbSet<SavedRoleRecord> SavedRoleRecords => Set<SavedRoleRecord>();

    public DbSet<UserRecord> UserRecords => Set<UserRecord>();

    public DbSet<SavedUserRecord> SavedUserRecords => Set<SavedUserRecord>();

    public DbSet<DashboardRecord> DashboardRecords => Set<DashboardRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>().ToTable("Tenant", "cfg").HasKey(x => x.TenantId);
        modelBuilder.Entity<AppUser>().ToTable("User", "sec").HasKey(x => x.UserId);
        modelBuilder.Entity<Role>().ToTable("Role", "sec").HasKey(x => x.RoleId);
        modelBuilder.Entity<Permission>().ToTable("Permission", "sec").HasKey(x => x.PermissionId);
        modelBuilder.Entity<RolePermission>().ToTable("RolePermission", "sec").HasKey(x => x.RolePermissionId);
        modelBuilder.Entity<UserRole>().ToTable("UserRole", "sec").HasKey(x => x.UserRoleId);
        modelBuilder.Entity<TenantSchemaRegistry>().ToTable("TenantSchemaRegistry", "cfg").HasKey(x => x.TenantSchemaRegistryId);

        modelBuilder.Entity<AuthenticatedUserRecord>().HasNoKey().ToView(null);
        modelBuilder.Entity<PermissionRecord>().HasNoKey().ToView(null);
        modelBuilder.Entity<UserRoleRecord>().HasNoKey().ToView(null);
        modelBuilder.Entity<RoleRecord>().HasNoKey().ToView(null);
        modelBuilder.Entity<SavedRoleRecord>().HasNoKey().ToView(null);
        modelBuilder.Entity<UserRecord>().HasNoKey().ToView(null);
        modelBuilder.Entity<SavedUserRecord>().HasNoKey().ToView(null);
        modelBuilder.Entity<DashboardRecord>().HasNoKey().ToView(null);
    }
}
