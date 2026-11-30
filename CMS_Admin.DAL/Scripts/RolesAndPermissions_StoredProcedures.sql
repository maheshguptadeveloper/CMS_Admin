-- =========================================================================
-- ROLES & PERMISSIONS DATABASE STORED PROCEDURES
-- Database: Mahesh_CMS
-- Server:   172.22.8.250
-- =========================================================================

-- -------------------------------------------------------------------------
-- STORED PROCEDURE: use_Role_GetAll
-- -------------------------------------------------------------------------
GO
-- =========================================================================
-- 1. use_Role_GetAll
-- =========================================================================
CREATE   PROCEDURE [dbo].[use_Role_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @Status NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        r.[RoleId],
        r.[CompanyId],
        r.[SiteId],
        r.[RoleName],
        r.[RoleCode],
        r.[Description],
        r.[IsActive],
        r.[SortOrder],
        r.[DateCreated],
        r.[LastUpdated],
        r.[Id],
        (SELECT COUNT(DISTINCT rp.[PermissionId]) 
         FROM [dbo].[tblRolePermission] rp WITH (NOLOCK)
         WHERE rp.[RoleId] = r.[RoleId] AND rp.[IsAllowed] = 1 AND rp.[IsDeleted] = 0) AS [PermissionCount],
        (SELECT COUNT(1) 
         FROM [dbo].[tblRolePermission] rp WITH (NOLOCK)
         WHERE rp.[RoleId] = r.[RoleId] AND rp.[IsAllowed] = 1 AND rp.[IsDeleted] = 0) AS [TotalAssignedCount],
        (SELECT COUNT(1) 
         FROM [dbo].[tblUser] u WITH (NOLOCK)
         WHERE u.[RoleId] = r.[RoleId] AND u.[IsDeleted] = 0) AS [UserCount]
    FROM [dbo].[tblRole] r WITH (NOLOCK)
    WHERE r.[IsDeleted] = 0
      AND (@SearchText IS NULL OR @SearchText = '' 
           OR r.[RoleName] LIKE '%' + @SearchText + '%' 
           OR r.[RoleCode] LIKE '%' + @SearchText + '%' 
           OR r.[Description] LIKE '%' + @SearchText + '%')
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' 
           OR (@Status = 'Active' AND r.[IsActive] = 1) 
           OR (@Status = 'Inactive' AND r.[IsActive] = 0))
    ORDER BY r.[SortOrder] ASC, r.[RoleId] ASC;

    SET NOCOUNT OFF;
END;
GO

-- -------------------------------------------------------------------------
-- STORED PROCEDURE: use_Role_GetById
-- -------------------------------------------------------------------------
GO
-- =========================================================================
-- 2. use_Role_GetById
-- =========================================================================
CREATE   PROCEDURE [dbo].[use_Role_GetById]
    @RoleId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    -- Result 1: Role Detail
    SELECT 
        r.[RoleId],
        r.[CompanyId],
        r.[SiteId],
        r.[RoleName],
        r.[RoleCode],
        r.[Description],
        r.[IsActive],
        r.[SortOrder],
        r.[DateCreated],
        r.[LastUpdated],
        r.[CreatedBy],
        r.[UpdatedBy],
        r.[Id]
    FROM [dbo].[tblRole] r WITH (NOLOCK)
    WHERE r.[RoleId] = @RoleId AND r.[IsDeleted] = 0;

    -- Result 2: Assigned Module Permissions
    SELECT 
        rp.[ModuleId],
        rp.[PermissionId],
        rp.[IsAllowed]
    FROM [dbo].[tblRolePermission] rp WITH (NOLOCK)
    WHERE rp.[RoleId] = @RoleId 
      AND rp.[IsAllowed] = 1 
      AND rp.[IsDeleted] = 0;

    SET NOCOUNT OFF;
END;
GO

-- -------------------------------------------------------------------------
-- STORED PROCEDURE: use_Permission_GetMetadata
-- -------------------------------------------------------------------------
GO
-- =========================================================================
-- 3. use_Permission_GetMetadata
-- =========================================================================
CREATE   PROCEDURE [dbo].[use_Permission_GetMetadata]
AS
BEGIN
    SET NOCOUNT ON;

    -- Result 1: All active modules
    SELECT 
        [ModuleId],
        [ParentModuleId],
        [ModuleName],
        [ModuleCode],
        [Route],
        [Icon],
        [SortOrder]
    FROM [dbo].[tblModule] WITH (NOLOCK)
    WHERE [IsActive] = 1 AND [IsDeleted] = 0
    ORDER BY [SortOrder] ASC;

    -- Result 2: All active permissions
    SELECT 
        [PermissionId],
        [PermissionName],
        [PermissionCode],
        [SortOrder]
    FROM [dbo].[tblPermission] WITH (NOLOCK)
    WHERE [IsActive] = 1 AND [IsDeleted] = 0
    ORDER BY [SortOrder] ASC, [PermissionId] ASC;

    SET NOCOUNT OFF;
END;
GO

-- -------------------------------------------------------------------------
-- STORED PROCEDURE: use_Role_Create
-- -------------------------------------------------------------------------
GO
-- =========================================================================
-- 4. use_Role_Create
-- =========================================================================
CREATE   PROCEDURE [dbo].[use_Role_Create]
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @RoleName NVARCHAR(128),
    @RoleCode NVARCHAR(64),
    @Description NVARCHAR(500) = NULL,
    @IsActive BIT = 1,
    @SortOrder INT = 0,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @CreatedBy NVARCHAR(128) = 'ADMIN',
    @PermissionsJson NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- Check duplicate role name
    IF EXISTS (SELECT 1 FROM [dbo].[tblRole] WITH (NOLOCK) WHERE [RoleName] = @RoleName AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('A role with this name already exists.', 16, 1);
        RETURN;
    END

    -- Check duplicate role code
    IF EXISTS (SELECT 1 FROM [dbo].[tblRole] WITH (NOLOCK) WHERE [RoleCode] = @RoleCode AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('A role with this code already exists.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    INSERT INTO [dbo].[tblRole]
    (
        [CompanyId],
        [SiteId],
        [RoleName],
        [RoleCode],
        [Description],
        [IsActive],
        [IsPublished],
        [DisplayOnWeb],
        [SortOrder],
        [IPAddress],
        [CreatedBy],
        [DateCreated],
        [IsDeleted],
        [Id]
    )
    VALUES
    (
        @CompanyId,
        @SiteId,
        @RoleName,
        @RoleCode,
        @Description,
        @IsActive,
        1,
        1,
        @SortOrder,
        @IPAddress,
        @CreatedBy,
        SYSDATETIME(),
        0,
        NEWID()
    );

    DECLARE @NewRoleId BIGINT = SCOPE_IDENTITY();

    -- Insert permissions if JSON array supplied
    IF @PermissionsJson IS NOT NULL AND LEN(@PermissionsJson) > 2
    BEGIN
        INSERT INTO [dbo].[tblRolePermission]
        (
            [RoleId],
            [ModuleId],
            [PermissionId],
            [IsAllowed],
            [IsPublished],
            [DisplayOnWeb],
            [SortOrder],
            [IPAddress],
            [CreatedBy],
            [DateCreated],
            [IsDeleted],
            [Id]
        )
        SELECT 
            @NewRoleId,
            j.[moduleId],
            j.[permissionId],
            1,
            1,
            1,
            0,
            @IPAddress,
            @CreatedBy,
            SYSDATETIME(),
            0,
            NEWID()
        FROM OPENJSON(@PermissionsJson) WITH (
            moduleId BIGINT '$.moduleId',
            permissionId INT '$.permissionId'
        ) j
        INNER JOIN [dbo].[tblModule] m ON j.[moduleId] = m.[ModuleId] AND m.[IsDeleted] = 0
        INNER JOIN [dbo].[tblPermission] p ON j.[permissionId] = p.[PermissionId] AND p.[IsDeleted] = 0;
    END

    COMMIT TRANSACTION;

    SELECT @NewRoleId AS [NewRoleId];

    SET NOCOUNT OFF;
END;
GO

-- -------------------------------------------------------------------------
-- STORED PROCEDURE: use_Role_Update
-- -------------------------------------------------------------------------
GO
-- =========================================================================
-- 5. use_Role_Update
-- =========================================================================
CREATE   PROCEDURE [dbo].[use_Role_Update]
    @RoleId BIGINT,
    @RoleName NVARCHAR(128),
    @RoleCode NVARCHAR(64),
    @Description NVARCHAR(500) = NULL,
    @IsActive BIT = 1,
    @SortOrder INT = 0,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @UpdatedBy NVARCHAR(128) = 'ADMIN',
    @PermissionsJson NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[tblRole] WITH (NOLOCK) WHERE [RoleId] = @RoleId AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Role not found.', 16, 1);
        RETURN;
    END

    -- Check duplicate role name
    IF EXISTS (SELECT 1 FROM [dbo].[tblRole] WITH (NOLOCK) WHERE [RoleName] = @RoleName AND [RoleId] <> @RoleId AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Another role with this name already exists.', 16, 1);
        RETURN;
    END

    -- Check duplicate role code
    IF EXISTS (SELECT 1 FROM [dbo].[tblRole] WITH (NOLOCK) WHERE [RoleCode] = @RoleCode AND [RoleId] <> @RoleId AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Another role with this code already exists.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    UPDATE [dbo].[tblRole]
    SET 
        [RoleName] = @RoleName,
        [RoleCode] = @RoleCode,
        [Description] = @Description,
        [IsActive] = @IsActive,
        [SortOrder] = @SortOrder,
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [RoleId] = @RoleId;

    -- Replace role permissions if JSON is provided
    IF @PermissionsJson IS NOT NULL
    BEGIN
        -- Remove existing active permissions
        DELETE FROM [dbo].[tblRolePermission]
        WHERE [RoleId] = @RoleId;

        IF LEN(@PermissionsJson) > 2
        BEGIN
            INSERT INTO [dbo].[tblRolePermission]
            (
                [RoleId],
                [ModuleId],
                [PermissionId],
                [IsAllowed],
                [IsPublished],
                [DisplayOnWeb],
                [SortOrder],
                [IPAddress],
                [CreatedBy],
                [DateCreated],
                [IsDeleted],
                [Id]
            )
            SELECT 
                @RoleId,
                j.[moduleId],
                j.[permissionId],
                1,
                1,
                1,
                0,
                @IPAddress,
                @UpdatedBy,
                SYSDATETIME(),
                0,
                NEWID()
            FROM OPENJSON(@PermissionsJson) WITH (
                moduleId BIGINT '$.moduleId',
                permissionId INT '$.permissionId'
            ) j
            INNER JOIN [dbo].[tblModule] m ON j.[moduleId] = m.[ModuleId] AND m.[IsDeleted] = 0
            INNER JOIN [dbo].[tblPermission] p ON j.[permissionId] = p.[PermissionId] AND p.[IsDeleted] = 0;
        END
    END

    COMMIT TRANSACTION;

    SELECT 1 AS [Success];

    SET NOCOUNT OFF;
END;
GO

-- -------------------------------------------------------------------------
-- STORED PROCEDURE: use_Role_Delete
-- -------------------------------------------------------------------------
GO
-- =========================================================================
-- 6. use_Role_Delete
-- =========================================================================
CREATE   PROCEDURE [dbo].[use_Role_Delete]
    @RoleId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;

    -- Prevent deleting Super Admin (RoleId = 1)
    IF @RoleId = 1
    BEGIN
        RAISERROR('The primary Administrator role cannot be deleted.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM [dbo].[tblRole] WITH (NOLOCK) WHERE [RoleId] = @RoleId AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Role not found or already deleted.', 16, 1);
        RETURN;
    END

    -- Check if any non-deleted users are assigned this role
    DECLARE @AssignedUsers INT = 0;
    SELECT @AssignedUsers = COUNT(1) FROM [dbo].[tblUser] WITH (NOLOCK) WHERE [RoleId] = @RoleId AND [IsDeleted] = 0;
    IF @AssignedUsers > 0
    BEGIN
        RAISERROR('Cannot delete this role because %d user(s) are currently assigned to it. Please reassign those users first.', 16, 1, @AssignedUsers);
        RETURN;
    END

    BEGIN TRANSACTION;

    UPDATE [dbo].[tblRole]
    SET 
        [IsDeleted] = 1,
        [DeletedBy] = @DeletedBy,
        [DateDeleted] = SYSDATETIME()
    WHERE [RoleId] = @RoleId;

    DELETE FROM [dbo].[tblRolePermission]
    WHERE [RoleId] = @RoleId;

    COMMIT TRANSACTION;

    SELECT 1 AS [Success];

    SET NOCOUNT OFF;
END;
GO

