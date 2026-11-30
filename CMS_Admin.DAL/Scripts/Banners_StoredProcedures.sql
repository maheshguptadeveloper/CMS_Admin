-- =========================================================================
-- BANNER MANAGEMENT DATABASE SCHEMA AND STORED PROCEDURES
-- Database: Mahesh_CMS
-- Server:   172.22.8.250
-- =========================================================================

-- 1. CREATE TABLE tblBanner IF NOT EXISTS
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblBanner')
BEGIN
    CREATE TABLE [dbo].[tblBanner] (
        [BannerId]       BIGINT IDENTITY(1,1) NOT NULL,
        [CompanyId]      BIGINT NOT NULL DEFAULT 1,
        [SiteId]         INT NULL DEFAULT 1,
        [Title]          NVARCHAR(200) NOT NULL,
        [Description]    NVARCHAR(1000) NULL,
        [Image]          NVARCHAR(500) NOT NULL,
        [ButtonText]     NVARCHAR(100) NULL,
        [ButtonLink]     NVARCHAR(500) NULL,
        [StartDate]      DATETIME2 NULL,
        [EndDate]        DATETIME2 NULL,
        [IsActive]       BIT NOT NULL DEFAULT 1,
        [IsPublished]    BIT NOT NULL DEFAULT 1,
        [DisplayOnWeb]   BIT NOT NULL DEFAULT 1,
        [SortOrder]      INT NOT NULL DEFAULT 0,
        [IPAddress]      NVARCHAR(64) NOT NULL DEFAULT '127.0.0.1',
        [CreatedBy]      NVARCHAR(128) NOT NULL DEFAULT 'ADMIN',
        [DateCreated]    DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [UpdatedBy]      NVARCHAR(128) NULL,
        [LastUpdated]    DATETIME2 NULL,
        [IsDeleted]      BIT NOT NULL DEFAULT 0,
        [DeletedBy]      NVARCHAR(128) NULL,
        [DateDeleted]    DATETIME2 NULL,
        [Id]             NVARCHAR(64) NOT NULL DEFAULT NEWID(),

        CONSTRAINT [PK_tblBanner] PRIMARY KEY CLUSTERED ([BannerId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_tblBanner_Status_Sort] 
    ON [dbo].[tblBanner] ([IsDeleted], [IsActive], [SortOrder]);
END;
GO

-- =========================================================================
-- 2. use_Banner_GetAll
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Banner_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @Status NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        b.[BannerId],
        b.[CompanyId],
        b.[SiteId],
        b.[Title],
        b.[Description],
        b.[Image],
        b.[ButtonText],
        b.[ButtonLink],
        b.[StartDate],
        b.[EndDate],
        b.[IsActive],
        b.[SortOrder],
        b.[DateCreated],
        b.[LastUpdated],
        b.[Id]
    FROM [dbo].[tblBanner] b WITH (NOLOCK)
    WHERE b.[IsDeleted] = 0
      AND (
          @SearchText IS NULL 
          OR LTRIM(RTRIM(@SearchText)) = '' 
          OR b.[Title] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
          OR b.[Description] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
      )
      AND (
          @Status IS NULL 
          OR @Status = 'All' 
          OR (@Status = 'Active' AND b.[IsActive] = 1)
          OR (@Status = 'Inactive' AND b.[IsActive] = 0)
      )
    ORDER BY b.[SortOrder] ASC, b.[DateCreated] DESC;

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 3. use_Banner_GetById
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Banner_GetById]
    @BannerId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        b.[BannerId],
        b.[CompanyId],
        b.[SiteId],
        b.[Title],
        b.[Description],
        b.[Image],
        b.[ButtonText],
        b.[ButtonLink],
        b.[StartDate],
        b.[EndDate],
        b.[IsActive],
        b.[SortOrder],
        b.[DateCreated],
        b.[LastUpdated],
        b.[CreatedBy],
        b.[UpdatedBy],
        b.[Id]
    FROM [dbo].[tblBanner] b WITH (NOLOCK)
    WHERE b.[BannerId] = @BannerId 
      AND b.[IsDeleted] = 0;

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 4. use_Banner_Create
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Banner_Create]
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @Title NVARCHAR(200),
    @Description NVARCHAR(1000) = NULL,
    @Image NVARCHAR(500),
    @ButtonText NVARCHAR(100) = NULL,
    @ButtonLink NVARCHAR(500) = NULL,
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL,
    @IsActive BIT = 1,
    @SortOrder INT = 0,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @CreatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF LTRIM(RTRIM(@Title)) = ''
    BEGIN
        RAISERROR('Banner title is required.', 16, 1);
        RETURN;
    END

    INSERT INTO [dbo].[tblBanner]
    (
        [CompanyId],
        [SiteId],
        [Title],
        [Description],
        [Image],
        [ButtonText],
        [ButtonLink],
        [StartDate],
        [EndDate],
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
        LTRIM(RTRIM(@Title)),
        NULLIF(LTRIM(RTRIM(@Description)), ''),
        @Image,
        NULLIF(LTRIM(RTRIM(@ButtonText)), ''),
        NULLIF(LTRIM(RTRIM(@ButtonLink)), ''),
        @StartDate,
        @EndDate,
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

    SELECT SCOPE_IDENTITY() AS [NewBannerId];

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 5. use_Banner_Update
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Banner_Update]
    @BannerId BIGINT,
    @Title NVARCHAR(200),
    @Description NVARCHAR(1000) = NULL,
    @Image NVARCHAR(500) = NULL,
    @ButtonText NVARCHAR(100) = NULL,
    @ButtonLink NVARCHAR(500) = NULL,
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL,
    @IsActive BIT = 1,
    @SortOrder INT = 0,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[tblBanner] WITH (NOLOCK) WHERE [BannerId] = @BannerId AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Banner not found.', 16, 1);
        RETURN;
    END

    UPDATE [dbo].[tblBanner]
    SET 
        [Title] = LTRIM(RTRIM(@Title)),
        [Description] = NULLIF(LTRIM(RTRIM(@Description)), ''),
        [Image] = ISNULL(@Image, [Image]),
        [ButtonText] = NULLIF(LTRIM(RTRIM(@ButtonText)), ''),
        [ButtonLink] = NULLIF(LTRIM(RTRIM(@ButtonLink)), ''),
        [StartDate] = @StartDate,
        [EndDate] = @EndDate,
        [IsActive] = @IsActive,
        [SortOrder] = @SortOrder,
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [BannerId] = @BannerId;

    SELECT 1 AS [Success];

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 6. use_Banner_Delete
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Banner_Delete]
    @BannerId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[tblBanner] WITH (NOLOCK) WHERE [BannerId] = @BannerId AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Banner not found.', 16, 1);
        RETURN;
    END

    UPDATE [dbo].[tblBanner]
    SET 
        [IsDeleted] = 1,
        [DeletedBy] = @DeletedBy,
        [DateDeleted] = SYSDATETIME()
    WHERE [BannerId] = @BannerId;

    SELECT 1 AS [Success];

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 7. use_Banner_ToggleStatus
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Banner_ToggleStatus]
    @BannerId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[tblBanner] WITH (NOLOCK) WHERE [BannerId] = @BannerId AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Banner not found.', 16, 1);
        RETURN;
    END

    UPDATE [dbo].[tblBanner]
    SET 
        [IsActive] = CASE WHEN [IsActive] = 1 THEN 0 ELSE 1 END,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [BannerId] = @BannerId;

    SELECT [IsActive] FROM [dbo].[tblBanner] WITH (NOLOCK) WHERE [BannerId] = @BannerId;

    SET NOCOUNT OFF;
END;
GO
