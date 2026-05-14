SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

DROP PROCEDURE IF EXISTS sec.usp_AuthenticateUser;
GO
CREATE PROCEDURE sec.usp_AuthenticateUser
    @TenantCode NVARCHAR(50),
    @UserName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1)
        t.TenantId,
        t.TenantCode,
        t.TenantName,
        t.TenantSchemaName,
        u.UserId,
        u.UserName,
        u.DisplayName,
        u.Email,
        u.PersonaType,
        u.Status,
        u.PasswordHash
    FROM cfg.Tenant t
    INNER JOIN sec.[User] u ON u.TenantId = t.TenantId
    WHERE t.TenantCode = @TenantCode
      AND u.UserName = @UserName;
END;
GO

DROP PROCEDURE IF EXISTS sec.usp_GetUserRoles;
GO
CREATE PROCEDURE sec.usp_GetUserRoles
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.RoleId,
        r.RoleCode,
        r.RoleName
    FROM sec.UserRole ur
    INNER JOIN sec.Role r ON r.RoleId = ur.RoleId
    WHERE ur.UserId = @UserId
    ORDER BY r.RoleName;
END;
GO

DROP PROCEDURE IF EXISTS sec.usp_GetUserPermissions;
GO
CREATE PROCEDURE sec.usp_GetUserPermissions
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT
        p.PermissionId,
        p.PermissionCode,
        p.PermissionName,
        p.ModuleName,
        p.Description
    FROM sec.UserRole ur
    INNER JOIN sec.RolePermission rp ON rp.RoleId = ur.RoleId
    INNER JOIN sec.Permission p ON p.PermissionId = rp.PermissionId
    WHERE ur.UserId = @UserId
      AND rp.GrantType = 'Allow'
    ORDER BY p.PermissionCode;
END;
GO

DROP PROCEDURE IF EXISTS cfg.usp_GetAdminDashboard;
GO
CREATE PROCEDURE cfg.usp_GetAdminDashboard
    @TenantId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.TenantId,
        t.TenantCode,
        t.TenantName,
        t.TenantSchemaName,
        (
            SELECT COUNT(*)
            FROM sec.[User] u
            WHERE u.TenantId = t.TenantId
        ) AS UserCount,
        (
            SELECT COUNT(*)
            FROM sec.Role r
            WHERE r.TenantId = t.TenantId
        ) AS RoleCount,
        (
            SELECT COUNT(*)
            FROM sec.Permission
        ) AS PermissionCount,
        (
            SELECT COUNT(*)
            FROM cfg.TenantSchemaRegistry tsr
            WHERE tsr.TenantId = t.TenantId
        ) AS RegisteredSchemaCount
    FROM cfg.Tenant t
    WHERE t.TenantId = @TenantId;
END;
GO

DROP PROCEDURE IF EXISTS sec.usp_GetTenantUsers;
GO
CREATE PROCEDURE sec.usp_GetTenantUsers
    @TenantId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.UserId,
        u.UserName,
        u.DisplayName,
        u.Email,
        u.PersonaType,
        u.Status,
        STRING_AGG(r.RoleCode, ',') WITHIN GROUP (ORDER BY r.RoleCode) AS RoleCodes,
        STRING_AGG(r.RoleName, ', ') WITHIN GROUP (ORDER BY r.RoleName) AS RoleNames
    FROM sec.[User] u
    LEFT JOIN sec.UserRole ur ON ur.UserId = u.UserId
    LEFT JOIN sec.Role r ON r.RoleId = ur.RoleId
    WHERE u.TenantId = @TenantId
    GROUP BY
        u.UserId,
        u.UserName,
        u.DisplayName,
        u.Email,
        u.PersonaType,
        u.Status
    ORDER BY u.DisplayName;
END;
GO

DROP PROCEDURE IF EXISTS sec.usp_GetTenantRoles;
GO
CREATE PROCEDURE sec.usp_GetTenantRoles
    @TenantId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.RoleId,
        r.RoleCode,
        r.RoleName,
        r.IsSystemRole,
        r.Status,
        COUNT(DISTINCT ur.UserId) AS UserCount,
        COUNT(DISTINCT rp.PermissionId) AS PermissionCount
    FROM sec.Role r
    LEFT JOIN sec.UserRole ur ON ur.RoleId = r.RoleId
    LEFT JOIN sec.RolePermission rp ON rp.RoleId = r.RoleId AND rp.GrantType = 'Allow'
    WHERE r.TenantId = @TenantId
    GROUP BY
        r.RoleId,
        r.RoleCode,
        r.RoleName,
        r.IsSystemRole,
        r.Status
    ORDER BY r.RoleName;
END;
GO

DROP PROCEDURE IF EXISTS sec.usp_GetPermissions;
GO
CREATE PROCEDURE sec.usp_GetPermissions
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PermissionId,
        PermissionCode,
        PermissionName,
        ModuleName,
        Description
    FROM sec.Permission
    ORDER BY ModuleName, PermissionCode;
END;
GO

DROP PROCEDURE IF EXISTS sec.usp_GetRolePermissions;
GO
CREATE PROCEDURE sec.usp_GetRolePermissions
    @RoleId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.PermissionId,
        p.PermissionCode,
        p.PermissionName,
        p.ModuleName,
        p.Description
    FROM sec.RolePermission rp
    INNER JOIN sec.Permission p ON p.PermissionId = rp.PermissionId
    WHERE rp.RoleId = @RoleId
      AND rp.GrantType = 'Allow'
    ORDER BY p.PermissionCode;
END;
GO

DROP PROCEDURE IF EXISTS sec.usp_SaveRole;
GO
CREATE PROCEDURE sec.usp_SaveRole
    @TenantId UNIQUEIDENTIFIER,
    @RoleId UNIQUEIDENTIFIER = NULL,
    @RoleCode NVARCHAR(50),
    @RoleName NVARCHAR(150),
    @Status NVARCHAR(30),
    @IsSystemRole BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF @RoleId IS NULL
    BEGIN
        SET @RoleId = NEWID();

        INSERT INTO sec.Role (
            RoleId,
            TenantId,
            RoleCode,
            RoleName,
            IsSystemRole,
            Status
        )
        VALUES (
            @RoleId,
            @TenantId,
            @RoleCode,
            @RoleName,
            @IsSystemRole,
            @Status
        );
    END
    ELSE
    BEGIN
        UPDATE sec.Role
        SET
            RoleCode = @RoleCode,
            RoleName = @RoleName,
            Status = @Status,
            IsSystemRole = @IsSystemRole
        WHERE RoleId = @RoleId
          AND TenantId = @TenantId;
    END;

    SELECT
        RoleId,
        RoleCode,
        RoleName,
        IsSystemRole,
        Status
    FROM sec.Role
    WHERE RoleId = @RoleId;
END;
GO

DROP PROCEDURE IF EXISTS sec.usp_SetRolePermissions;
GO
CREATE PROCEDURE sec.usp_SetRolePermissions
    @RoleId UNIQUEIDENTIFIER,
    @PermissionCodesCsv NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM sec.RolePermission
    WHERE RoleId = @RoleId;

    INSERT INTO sec.RolePermission (
        RolePermissionId,
        RoleId,
        PermissionId,
        GrantType
    )
    SELECT
        NEWID(),
        @RoleId,
        p.PermissionId,
        'Allow'
    FROM STRING_SPLIT(COALESCE(@PermissionCodesCsv, ''), ',') s
    INNER JOIN sec.Permission p
        ON p.PermissionCode = LTRIM(RTRIM(s.value))
    WHERE LTRIM(RTRIM(s.value)) <> '';
END;
GO

DROP PROCEDURE IF EXISTS sec.usp_SaveUser;
GO
CREATE PROCEDURE sec.usp_SaveUser
    @TenantId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER = NULL,
    @OrganizationId UNIQUEIDENTIFIER = NULL,
    @UserName NVARCHAR(100),
    @DisplayName NVARCHAR(200),
    @Email NVARCHAR(256),
    @PersonaType NVARCHAR(50),
    @Status NVARCHAR(30),
    @PasswordHash NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    IF @UserId IS NULL
    BEGIN
        SET @UserId = NEWID();

        INSERT INTO sec.[User] (
            UserId,
            TenantId,
            OrganizationId,
            UserName,
            DisplayName,
            Email,
            PersonaType,
            Status,
            PasswordHash
        )
        VALUES (
            @UserId,
            @TenantId,
            @OrganizationId,
            @UserName,
            @DisplayName,
            @Email,
            @PersonaType,
            @Status,
            @PasswordHash
        );
    END
    ELSE
    BEGIN
        UPDATE sec.[User]
        SET
            OrganizationId = @OrganizationId,
            UserName = @UserName,
            DisplayName = @DisplayName,
            Email = @Email,
            PersonaType = @PersonaType,
            Status = @Status,
            PasswordHash = CASE
                WHEN NULLIF(@PasswordHash, '') IS NULL THEN PasswordHash
                ELSE @PasswordHash
            END
        WHERE UserId = @UserId
          AND TenantId = @TenantId;
    END;

    SELECT
        UserId,
        UserName,
        DisplayName,
        Email,
        PersonaType,
        Status
    FROM sec.[User]
    WHERE UserId = @UserId;
END;
GO

DROP PROCEDURE IF EXISTS sec.usp_SetUserRoles;
GO
CREATE PROCEDURE sec.usp_SetUserRoles
    @UserId UNIQUEIDENTIFIER,
    @RoleCodesCsv NVARCHAR(MAX),
    @AssignedByUserId UNIQUEIDENTIFIER = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM sec.UserRole
    WHERE UserId = @UserId;

    INSERT INTO sec.UserRole (
        UserRoleId,
        UserId,
        RoleId,
        AssignedByUserId
    )
    SELECT
        NEWID(),
        @UserId,
        r.RoleId,
        @AssignedByUserId
    FROM STRING_SPLIT(COALESCE(@RoleCodesCsv, ''), ',') s
    INNER JOIN sec.Role r
        ON r.RoleCode = LTRIM(RTRIM(s.value))
    WHERE LTRIM(RTRIM(s.value)) <> '';
END;
GO
