-- =========================================================================
-- EVENT MANAGEMENT DATABASE SCHEMA AND STORED PROCEDURES
-- Database: Mahesh_CMS
-- Server:   172.22.8.250
-- =========================================================================

-- 1. MASTER TABLE: tblEventCategory
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblEventCategory')
BEGIN
    CREATE TABLE [dbo].[tblEventCategory] (
        [CategoryId]    INT IDENTITY(1,1) NOT NULL,
        [CategoryName]  NVARCHAR(100) NOT NULL,
        [CategoryCode]  NVARCHAR(50) NOT NULL,
        [DisplayOrder]  INT NOT NULL DEFAULT 0,
        [IsActive]      BIT NOT NULL DEFAULT 1,
        [DateCreated]   DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [IsDeleted]     BIT NOT NULL DEFAULT 0,

        CONSTRAINT [PK_tblEventCategory] PRIMARY KEY CLUSTERED ([CategoryId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_tblEventCategory_Active] 
    ON [dbo].[tblEventCategory] ([IsDeleted], [IsActive], [DisplayOrder]);
END;
GO

-- SEED tblEventCategory
IF NOT EXISTS (SELECT 1 FROM [dbo].[tblEventCategory])
BEGIN
    INSERT INTO [dbo].[tblEventCategory] ([CategoryName], [CategoryCode], [DisplayOrder], [IsActive])
    VALUES
        ('Festival',   'FESTIVAL',   1, 1),
        ('Community',  'COMMUNITY',  2, 1),
        ('Cultural',   'CULTURAL',   3, 1),
        ('Health',     'HEALTH',     4, 1),
        ('Sports',     'SPORTS',     5, 1),
        ('Education',  'EDUCATION',  6, 1),
        ('Other',      'OTHER',      7, 1);
END;
GO

-- 2. MASTER TABLE: tblEventStatus
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblEventStatus')
BEGIN
    CREATE TABLE [dbo].[tblEventStatus] (
        [StatusId]      INT IDENTITY(1,1) NOT NULL,
        [StatusName]    NVARCHAR(50) NOT NULL,
        [StatusCode]    NVARCHAR(50) NOT NULL,
        [DisplayOrder]  INT NOT NULL DEFAULT 0,
        [IsActive]      BIT NOT NULL DEFAULT 1,
        [DateCreated]   DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

        CONSTRAINT [PK_tblEventStatus] PRIMARY KEY CLUSTERED ([StatusId] ASC)
    );
END;
GO

-- SEED tblEventStatus
IF NOT EXISTS (SELECT 1 FROM [dbo].[tblEventStatus])
BEGIN
    INSERT INTO [dbo].[tblEventStatus] ([StatusName], [StatusCode], [DisplayOrder], [IsActive])
    VALUES
        ('Upcoming',  'UPCOMING',  1, 1),
        ('Completed', 'COMPLETED', 2, 1),
        ('Cancelled', 'CANCELLED', 3, 1);
END;
GO

-- 3. MAIN TABLE: tblEvent
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblEvent')
BEGIN
    CREATE TABLE [dbo].[tblEvent] (
        [EventId]       BIGINT IDENTITY(1,1) NOT NULL,
        [CompanyId]     BIGINT NOT NULL DEFAULT 1,
        [SiteId]        INT NULL DEFAULT 1,
        [Title]         NVARCHAR(200) NOT NULL,
        [Description]   NVARCHAR(MAX) NULL,
        [CategoryId]    INT NOT NULL,
        [CategoryName]  NVARCHAR(100) NULL,
        [EventDate]     DATE NOT NULL,
        [StartTime]     NVARCHAR(20) NULL,
        [EndTime]       NVARCHAR(20) NULL,
        [Location]      NVARCHAR(300) NOT NULL,
        [Organizer]     NVARCHAR(200) NULL,
        [Image]         NVARCHAR(500) NULL,
        [StatusId]      INT NOT NULL DEFAULT 1,
        [Status]        NVARCHAR(50) NOT NULL DEFAULT 'Upcoming',
        [IsActive]      BIT NOT NULL DEFAULT 1,
        [IPAddress]     NVARCHAR(64) NOT NULL DEFAULT '127.0.0.1',
        [CreatedBy]     NVARCHAR(128) NOT NULL DEFAULT 'ADMIN',
        [DateCreated]   DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [UpdatedBy]     NVARCHAR(128) NULL,
        [LastUpdated]   DATETIME2 NULL,
        [IsDeleted]     BIT NOT NULL DEFAULT 0,
        [DeletedBy]     NVARCHAR(128) NULL,
        [DateDeleted]   DATETIME2 NULL,
        [Id]            NVARCHAR(64) NOT NULL DEFAULT NEWID(),

        CONSTRAINT [PK_tblEvent] PRIMARY KEY CLUSTERED ([EventId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_tblEvent_Filters] 
    ON [dbo].[tblEvent] ([IsDeleted], [IsActive], [EventDate] DESC);
END;
GO

-- SEED Initial Events if empty
IF NOT EXISTS (SELECT 1 FROM [dbo].[tblEvent])
BEGIN
    INSERT INTO [dbo].[tblEvent] 
    (
        [CompanyId], [SiteId], [Title], [Description], [CategoryId], [CategoryName],
        [EventDate], [StartTime], [EndTime], [Location], [Organizer], [Image],
        [StatusId], [Status], [IsActive], [CreatedBy]
    )
    VALUES
    (
        1, 1, 'Ganeshotsav Celebration', 
        'Community Ganeshotsav celebration with cultural activities and local programs.',
        1, 'Festival', '2026-09-15', '06:00 PM', '10:00 PM', 
        'Anand Nagar Main Ground', 'Anand Nagar Community', '/Images/Golden River Valley Sunset.png',
        2, 'Completed', 1, 'SEED'
    ),
    (
        1, 1, 'Community Cleanliness Drive', 
        'A community initiative to keep Anand Nagar clean and beautiful.',
        2, 'Community', '2026-10-10', '07:00 AM', '10:00 AM', 
        'Anand Nagar Market Area', 'Anand Nagar Municipality', '/Images/Golden River Valley Sunset.png',
        1, 'Upcoming', 1, 'SEED'
    ),
    (
        1, 1, 'Festive Season Celebration', 
        'Join the community for festive celebrations and cultural activities.',
        1, 'Festival', '2026-10-20', '05:00 PM', '09:00 PM', 
        'City Community Hall', 'Anand Nagar Cultural Committee', '/Images/Golden River Valley Sunset.png',
        1, 'Upcoming', 1, 'SEED'
    ),
    (
        1, 1, 'Community Health Initiative', 
        'Free health awareness and community wellness program.',
        4, 'Health', '2026-11-05', '09:00 AM', '01:00 PM', 
        'Anand Nagar Community Hall', 'Community Health Team', '/Images/Golden River Valley Sunset.png',
        1, 'Upcoming', 1, 'SEED'
    ),
    (
        1, 1, 'Local Cultural Program', 
        'A cultural evening celebrating local traditions and talent.',
        3, 'Cultural', '2026-11-15', '06:00 PM', '09:00 PM', 
        'Anand Nagar Town Hall', 'Local Cultural Committee', '/Images/Golden River Valley Sunset.png',
        1, 'Upcoming', 1, 'SEED'
    );
END;
GO

-- =========================================================================
-- 4. use_EventCategory_GetAll
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_EventCategory_GetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        [CategoryId],
        [CategoryName],
        [CategoryCode],
        [DisplayOrder]
    FROM [dbo].[tblEventCategory] WITH (NOLOCK)
    WHERE [IsDeleted] = 0 AND [IsActive] = 1
    ORDER BY [DisplayOrder] ASC, [CategoryName] ASC;

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 5. use_EventStatus_GetAll
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_EventStatus_GetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        [StatusId],
        [StatusName],
        [StatusCode],
        [DisplayOrder]
    FROM [dbo].[tblEventStatus] WITH (NOLOCK)
    WHERE [IsActive] = 1
    ORDER BY [DisplayOrder] ASC;

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 6. use_Event_GetAll
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Event_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @Category NVARCHAR(100) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        e.[EventId],
        e.[CompanyId],
        e.[SiteId],
        e.[Title],
        e.[Description],
        e.[CategoryId],
        ISNULL(c.[CategoryName], e.[CategoryName]) AS [Category],
        e.[EventDate],
        e.[StartTime],
        e.[EndTime],
        e.[Location],
        e.[Organizer],
        e.[Image],
        e.[StatusId],
        e.[Status],
        e.[IsActive],
        e.[DateCreated],
        e.[LastUpdated],
        e.[Id]
    FROM [dbo].[tblEvent] e WITH (NOLOCK)
    LEFT JOIN [dbo].[tblEventCategory] c WITH (NOLOCK) ON e.[CategoryId] = c.[CategoryId]
    WHERE e.[IsDeleted] = 0
      AND (
          @SearchText IS NULL 
          OR LTRIM(RTRIM(@SearchText)) = '' 
          OR e.[Title] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
          OR e.[Description] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
          OR e.[Location] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
          OR e.[Organizer] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
      )
      AND (
          @Category IS NULL 
          OR @Category = 'All' 
          OR e.[CategoryName] = @Category
          OR c.[CategoryName] = @Category
      )
      AND (
          @Status IS NULL 
          OR @Status = 'All' 
          OR e.[Status] = @Status
      )
    ORDER BY e.[EventDate] DESC, e.[EventId] DESC;

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 7. use_Event_GetById
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Event_GetById]
    @EventId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        e.[EventId],
        e.[CompanyId],
        e.[SiteId],
        e.[Title],
        e.[Description],
        e.[CategoryId],
        ISNULL(c.[CategoryName], e.[CategoryName]) AS [Category],
        e.[EventDate],
        e.[StartTime],
        e.[EndTime],
        e.[Location],
        e.[Organizer],
        e.[Image],
        e.[StatusId],
        e.[Status],
        e.[IsActive],
        e.[DateCreated],
        e.[LastUpdated],
        e.[CreatedBy],
        e.[UpdatedBy],
        e.[Id]
    FROM [dbo].[tblEvent] e WITH (NOLOCK)
    LEFT JOIN [dbo].[tblEventCategory] c WITH (NOLOCK) ON e.[CategoryId] = c.[CategoryId]
    WHERE e.[EventId] = @EventId 
      AND e.[IsDeleted] = 0;

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 8. use_Event_Create
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Event_Create]
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @Title NVARCHAR(200),
    @Description NVARCHAR(MAX) = NULL,
    @CategoryId INT,
    @EventDate DATE,
    @StartTime NVARCHAR(20) = NULL,
    @EndTime NVARCHAR(20) = NULL,
    @Location NVARCHAR(300),
    @Organizer NVARCHAR(200) = NULL,
    @Image NVARCHAR(500) = NULL,
    @Status NVARCHAR(50) = 'Upcoming',
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @CreatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF LTRIM(RTRIM(@Title)) = ''
    BEGIN
        RAISERROR('Event title is required.', 16, 1);
        RETURN;
    END

    IF @EventDate IS NULL
    BEGIN
        RAISERROR('Event date is required.', 16, 1);
        RETURN;
    END

    IF LTRIM(RTRIM(@Location)) = ''
    BEGIN
        RAISERROR('Event location is required.', 16, 1);
        RETURN;
    END

    -- Resolve CategoryName
    DECLARE @ResolvedCategoryName NVARCHAR(100);
    SELECT @ResolvedCategoryName = [CategoryName]
    FROM [dbo].[tblEventCategory] WITH (NOLOCK)
    WHERE [CategoryId] = @CategoryId;

    IF @ResolvedCategoryName IS NULL
    BEGIN
        SET @ResolvedCategoryName = 'Other';
        SET @CategoryId = ISNULL((SELECT TOP 1 [CategoryId] FROM [dbo].[tblEventCategory] WHERE [CategoryName] = 'Other'), 7);
    END

    -- Resolve StatusId
    DECLARE @ResolvedStatusId INT = 1;
    SELECT @ResolvedStatusId = [StatusId]
    FROM [dbo].[tblEventStatus] WITH (NOLOCK)
    WHERE [StatusName] = @Status;

    IF @ResolvedStatusId IS NULL
    BEGIN
        SET @ResolvedStatusId = 1;
        SET @Status = 'Upcoming';
    END

    INSERT INTO [dbo].[tblEvent]
    (
        [CompanyId],
        [SiteId],
        [Title],
        [Description],
        [CategoryId],
        [CategoryName],
        [EventDate],
        [StartTime],
        [EndTime],
        [Location],
        [Organizer],
        [Image],
        [StatusId],
        [Status],
        [IsActive],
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
        @CategoryId,
        @ResolvedCategoryName,
        @EventDate,
        NULLIF(LTRIM(RTRIM(@StartTime)), ''),
        NULLIF(LTRIM(RTRIM(@EndTime)), ''),
        LTRIM(RTRIM(@Location)),
        NULLIF(LTRIM(RTRIM(@Organizer)), ''),
        NULLIF(LTRIM(RTRIM(@Image)), ''),
        @ResolvedStatusId,
        @Status,
        1,
        @IPAddress,
        @CreatedBy,
        SYSDATETIME(),
        0,
        NEWID()
    );

    SELECT SCOPE_IDENTITY() AS [NewEventId];

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 9. use_Event_Update
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Event_Update]
    @EventId BIGINT,
    @Title NVARCHAR(200),
    @Description NVARCHAR(MAX) = NULL,
    @CategoryId INT,
    @EventDate DATE,
    @StartTime NVARCHAR(20) = NULL,
    @EndTime NVARCHAR(20) = NULL,
    @Location NVARCHAR(300),
    @Organizer NVARCHAR(200) = NULL,
    @Image NVARCHAR(500) = NULL,
    @Status NVARCHAR(50) = 'Upcoming',
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[tblEvent] WITH (NOLOCK) WHERE [EventId] = @EventId AND [IsDeleted] = 0)
    BEGIN
        RAISERROR('Event not found.', 16, 1);
        RETURN;
    END

    IF LTRIM(RTRIM(@Title)) = ''
    BEGIN
        RAISERROR('Event title is required.', 16, 1);
        RETURN;
    END

    IF @EventDate IS NULL
    BEGIN
        RAISERROR('Event date is required.', 16, 1);
        RETURN;
    END

    IF LTRIM(RTRIM(@Location)) = ''
    BEGIN
        RAISERROR('Event location is required.', 16, 1);
        RETURN;
    END

    -- Resolve CategoryName
    DECLARE @ResolvedCategoryName NVARCHAR(100);
    SELECT @ResolvedCategoryName = [CategoryName]
    FROM [dbo].[tblEventCategory] WITH (NOLOCK)
    WHERE [CategoryId] = @CategoryId;

    IF @ResolvedCategoryName IS NULL
    BEGIN
        SET @ResolvedCategoryName = 'Other';
        SET @CategoryId = ISNULL((SELECT TOP 1 [CategoryId] FROM [dbo].[tblEventCategory] WHERE [CategoryName] = 'Other'), 7);
    END

    -- Resolve StatusId
    DECLARE @ResolvedStatusId INT = 1;
    SELECT @ResolvedStatusId = [StatusId]
    FROM [dbo].[tblEventStatus] WITH (NOLOCK)
    WHERE [StatusName] = @Status;

    IF @ResolvedStatusId IS NULL
    BEGIN
        SET @ResolvedStatusId = 1;
        SET @Status = 'Upcoming';
    END

    UPDATE [dbo].[tblEvent]
    SET 
        [Title] = LTRIM(RTRIM(@Title)),
        [Description] = NULLIF(LTRIM(RTRIM(@Description)), ''),
        [CategoryId] = @CategoryId,
        [CategoryName] = @ResolvedCategoryName,
        [EventDate] = @EventDate,
        [StartTime] = NULLIF(LTRIM(RTRIM(@StartTime)), ''),
        [EndTime] = NULLIF(LTRIM(RTRIM(@EndTime)), ''),
        [Location] = LTRIM(RTRIM(@Location)),
        [Organizer] = NULLIF(LTRIM(RTRIM(@Organizer)), ''),
        [Image] = ISNULL(@Image, [Image]),
        [StatusId] = @ResolvedStatusId,
        [Status] = @Status,
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [EventId] = @EventId 
      AND [IsDeleted] = 0;

    SELECT @@ROWCOUNT AS [RowsAffected];

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 10. use_Event_Delete
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Event_Delete]
    @EventId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[tblEvent]
    SET 
        [IsDeleted] = 1,
        [DeletedBy] = @DeletedBy,
        [DateDeleted] = SYSDATETIME()
    WHERE [EventId] = @EventId 
      AND [IsDeleted] = 0;

    SELECT @@ROWCOUNT AS [RowsAffected];

    SET NOCOUNT OFF;
END;
GO

-- =========================================================================
-- 11. use_Event_ToggleStatus
-- =========================================================================
CREATE OR ALTER PROCEDURE [dbo].[use_Event_ToggleStatus]
    @EventId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[tblEvent]
    SET 
        [IsActive] = CASE WHEN [IsActive] = 1 THEN 0 ELSE 1 END,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [EventId] = @EventId 
      AND [IsDeleted] = 0;

    SELECT 
        [EventId],
        [IsActive],
        [Status]
    FROM [dbo].[tblEvent] WITH (NOLOCK)
    WHERE [EventId] = @EventId;

    SET NOCOUNT OFF;
END;
GO
