USE [Mahesh_CMS];
GO
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- =========================================================================
-- Ensure standard roles exist in tblRole
-- =========================================================================
IF NOT EXISTS (SELECT 1 FROM [dbo].[tblRole] WHERE [RoleName] = 'Admin')
BEGIN
    INSERT INTO [dbo].[tblRole] ([CompanyId], [SiteId], [RoleName], [RoleCode], [Description], [IsActive], [IsDeleted], [DateCreated], [CreatedBy], [Id])
    VALUES (1, 1, 'Admin', 'ADMIN_STANDARD', 'Standard Administrator', 1, 0, GETDATE(), 'SYSTEM', NEWID());
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblRole] WHERE [RoleName] = 'Content Manager')
BEGIN
    INSERT INTO [dbo].[tblRole] ([CompanyId], [SiteId], [RoleName], [RoleCode], [Description], [IsActive], [IsDeleted], [DateCreated], [CreatedBy], [Id])
    VALUES (1, 1, 'Content Manager', 'CONTENT_MGR', 'Content and Media Manager', 1, 0, GETDATE(), 'SYSTEM', NEWID());
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblRole] WHERE [RoleName] = 'Editor')
BEGIN
    INSERT INTO [dbo].[tblRole] ([CompanyId], [SiteId], [RoleName], [RoleCode], [Description], [IsActive], [IsDeleted], [DateCreated], [CreatedBy], [Id])
    VALUES (1, 1, 'Editor', 'EDITOR', 'News and Events Editor', 1, 0, GETDATE(), 'SYSTEM', NEWID());
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblRole] WHERE [RoleName] = 'Product Manager')
BEGIN
    INSERT INTO [dbo].[tblRole] ([CompanyId], [SiteId], [RoleName], [RoleCode], [Description], [IsActive], [IsDeleted], [DateCreated], [CreatedBy], [Id])
    VALUES (1, 1, 'Product Manager', 'PROD_MGR', 'Directory and Product Manager', 1, 0, GETDATE(), 'SYSTEM', NEWID());
END
GO

-- =========================================================================
-- 1. use_User_GetAll
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_User_GetAll]
(
    @SearchText NVARCHAR(150) = NULL,
    @Status NVARCHAR(20) = NULL,
    @RoleId BIGINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        u.[UserId],
        u.[CompanyId],
        u.[SiteId],
        u.[RoleId],
        ISNULL(r.[RoleName], 'Unassigned') AS [RoleName],
        ISNULL(r.[RoleCode], 'NONE') AS [RoleCode],
        u.[UserName],
        u.[Email],
        u.[MobileNumber],
        u.[IsActive],
        u.[IsLocked],
        u.[LastLoginDate],
        u.[ProfileImage],
        u.[DateCreated],
        u.[LastUpdated],
        u.[Id]
    FROM [dbo].[tblUser] u WITH (NOLOCK)
    LEFT JOIN [dbo].[tblRole] r WITH (NOLOCK) ON u.[RoleId] = r.[RoleId] AND r.[IsDeleted] = 0
    WHERE u.[IsDeleted] = 0
      AND (@SearchText IS NULL OR @SearchText = '' 
           OR u.[UserName] LIKE '%' + @SearchText + '%' 
           OR u.[Email] LIKE '%' + @SearchText + '%' 
           OR u.[MobileNumber] LIKE '%' + @SearchText + '%'
           OR r.[RoleName] LIKE '%' + @SearchText + '%')
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' 
           OR (@Status = 'Active' AND u.[IsActive] = 1) 
           OR (@Status = 'Inactive' AND u.[IsActive] = 0))
      AND (@RoleId IS NULL OR @RoleId <= 0 OR u.[RoleId] = @RoleId)
    ORDER BY u.[DateCreated] DESC;

    SET NOCOUNT OFF;
END
GO

-- =========================================================================
-- 2. use_User_GetById
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_User_GetById]
(
    @UserId BIGINT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        u.[UserId],
        u.[CompanyId],
        u.[SiteId],
        u.[RoleId],
        ISNULL(r.[RoleName], 'Unassigned') AS [RoleName],
        ISNULL(r.[RoleCode], 'NONE') AS [RoleCode],
        u.[UserName],
        u.[Email],
        u.[MobileNumber],
        u.[IsActive],
        u.[IsLocked],
        u.[LastLoginDate],
        u.[ProfileImage],
        u.[DateCreated],
        u.[LastUpdated],
        u.[Id]
    FROM [dbo].[tblUser] u WITH (NOLOCK)
    LEFT JOIN [dbo].[tblRole] r WITH (NOLOCK) ON u.[RoleId] = r.[RoleId]
    WHERE u.[UserId] = @UserId 
      AND u.[IsDeleted] = 0;

    SET NOCOUNT OFF;
END
GO

-- =========================================================================
-- 3. use_User_Create
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_User_Create]
(
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @RoleId BIGINT,
    @UserName NVARCHAR(128),
    @Email NVARCHAR(150),
    @MobileNumber NVARCHAR(20) = NULL,
    @PasswordHash NVARCHAR(500),
    @PasswordSalt NVARCHAR(200) = NULL,
    @ProfileImage NVARCHAR(500) = NULL,
    @IsActive BIT = 1,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @CreatedBy NVARCHAR(128) = 'ADMIN'
)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM [dbo].[tblUser] WITH (NOLOCK) WHERE [UserName] = @UserName AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Username already exists.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM [dbo].[tblUser] WITH (NOLOCK) WHERE [Email] = @Email AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Email address already exists.', 16, 1);
        RETURN;
    END

    DECLARE @NewId NVARCHAR(64) = NEWID();

    INSERT INTO [dbo].[tblUser]
    (
        [CompanyId],
        [SiteId],
        [RoleId],
        [UserName],
        [Email],
        [MobileNumber],
        [PasswordHash],
        [PasswordSalt],
        [ProfileImage],
        [IsActive],
        [IsLocked],
        [FailedLoginAttempts],
        [PasswordChangedDate],
        [MustChangePassword],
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
        @RoleId,
        @UserName,
        @Email,
        @MobileNumber,
        @PasswordHash,
        @PasswordSalt,
        @ProfileImage,
        @IsActive,
        0,
        0,
        GETDATE(),
        0,
        1,
        1,
        1,
        @IPAddress,
        @CreatedBy,
        GETDATE(),
        0,
        @NewId
    );

    SELECT SCOPE_IDENTITY() AS [NewUserId];

    SET NOCOUNT OFF;
END
GO

-- =========================================================================
-- 4. use_User_Update
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_User_Update]
(
    @UserId BIGINT,
    @RoleId BIGINT,
    @UserName NVARCHAR(128),
    @Email NVARCHAR(150),
    @MobileNumber NVARCHAR(20) = NULL,
    @PasswordHash NVARCHAR(500) = NULL,
    @PasswordSalt NVARCHAR(200) = NULL,
    @ProfileImage NVARCHAR(500) = NULL,
    @IsActive BIT,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[tblUser] WITH (NOLOCK) WHERE [UserId] = @UserId AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('User not found.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM [dbo].[tblUser] WITH (NOLOCK) WHERE [UserName] = @UserName AND [UserId] <> @UserId AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Username is already in use by another user.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM [dbo].[tblUser] WITH (NOLOCK) WHERE [Email] = @Email AND [UserId] <> @UserId AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Email address is already in use by another user.', 16, 1);
        RETURN;
    END

    UPDATE [dbo].[tblUser]
    SET 
        [RoleId] = @RoleId,
        [UserName] = @UserName,
        [Email] = @Email,
        [MobileNumber] = @MobileNumber,
        [PasswordHash] = CASE WHEN @PasswordHash IS NOT NULL AND @PasswordHash <> '' THEN @PasswordHash ELSE [PasswordHash] END,
        [PasswordSalt] = CASE WHEN @PasswordSalt IS NOT NULL AND @PasswordSalt <> '' THEN @PasswordSalt ELSE [PasswordSalt] END,
        [PasswordChangedDate] = CASE WHEN @PasswordHash IS NOT NULL AND @PasswordHash <> '' THEN GETDATE() ELSE [PasswordChangedDate] END,
        [ProfileImage] = CASE WHEN @ProfileImage IS NOT NULL THEN @ProfileImage ELSE [ProfileImage] END,
        [IsActive] = @IsActive,
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = GETDATE()
    WHERE [UserId] = @UserId 
      AND [IsDeleted] = 0;

    SELECT @@ROWCOUNT AS [RowsAffected];

    SET NOCOUNT OFF;
END
GO

-- =========================================================================
-- 5. use_User_Delete
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_User_Delete]
(
    @UserId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN'
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @UserId = 1
    BEGIN
        RAISERROR('Cannot delete primary Administrator.', 16, 1);
        RETURN;
    END

    UPDATE [dbo].[tblUser]
    SET 
        [IsDeleted] = 1,
        [IsActive] = 0,
        [DeletedBy] = @DeletedBy,
        [DateDeleted] = GETDATE()
    WHERE [UserId] = @UserId 
      AND [IsDeleted] = 0;

    SELECT @@ROWCOUNT AS [RowsAffected];

    SET NOCOUNT OFF;
END
GO

-- =========================================================================
-- 6. use_Role_GetAll
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Role_GetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        [RoleId],
        [RoleName],
        [RoleCode],
        [IsActive]
    FROM [dbo].[tblRole] WITH (NOLOCK)
    WHERE [IsDeleted] = 0
    ORDER BY [RoleId] ASC;

    SET NOCOUNT OFF;
END
GO
