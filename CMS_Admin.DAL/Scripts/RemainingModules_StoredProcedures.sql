-- =========================================================================
-- REMAINING MODULES: NEWS, PAGES, ALBUMS, MEDIA
-- Database: Mahesh_CMS
-- Server:   172.22.8.250
-- =========================================================================

-- =========================================================================
-- 1. MODULE: NEWS & UPDATES
-- =========================================================================

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblNewsCategory')
BEGIN
    CREATE TABLE [dbo].[tblNewsCategory] (
        [CategoryId]    INT IDENTITY(1,1) NOT NULL,
        [CategoryName]  NVARCHAR(100) NOT NULL,
        [CategoryCode]  NVARCHAR(50) NOT NULL,
        [DisplayOrder]  INT NOT NULL DEFAULT 0,
        [IsActive]      BIT NOT NULL DEFAULT 1,
        [DateCreated]   DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [IsDeleted]     BIT NOT NULL DEFAULT 0,

        CONSTRAINT [PK_tblNewsCategory] PRIMARY KEY CLUSTERED ([CategoryId] ASC)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblNewsCategory])
BEGIN
    INSERT INTO [dbo].[tblNewsCategory] ([CategoryName], [CategoryCode], [DisplayOrder], [IsActive])
    VALUES
        ('Local News',   'LOCAL_NEWS',   1, 1),
        ('Development',  'DEVELOPMENT',  2, 1),
        ('Community',    'COMMUNITY',    3, 1),
        ('Events',       'EVENTS',       4, 1),
        ('Transport',    'TRANSPORT',    5, 1),
        ('Education',    'EDUCATION',    6, 1),
        ('Health',       'HEALTH',       7, 1),
        ('Business',     'BUSINESS',     8, 1),
        ('Government',   'GOVERNMENT',   9, 1),
        ('Other',        'OTHER',        10, 1);
END;
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblNews')
BEGIN
    CREATE TABLE [dbo].[tblNews] (
        [NewsId]        BIGINT IDENTITY(1,1) NOT NULL,
        [CompanyId]     BIGINT NOT NULL DEFAULT 1,
        [SiteId]        INT NULL DEFAULT 1,
        [Title]         NVARCHAR(250) NOT NULL,
        [Summary]       NVARCHAR(1000) NOT NULL,
        [Content]       NVARCHAR(MAX) NOT NULL,
        [CategoryId]    INT NOT NULL,
        [CategoryName]  NVARCHAR(100) NULL,
        [Language]      NVARCHAR(50) NOT NULL DEFAULT 'English',
        [Author]        NVARCHAR(100) NOT NULL DEFAULT 'Admin',
        [PublishDate]   DATE NOT NULL,
        [Status]        NVARCHAR(50) NOT NULL DEFAULT 'Draft',
        [Featured]      BIT NOT NULL DEFAULT 0,
        [Image]         NVARCHAR(500) NULL,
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

        CONSTRAINT [PK_tblNews] PRIMARY KEY CLUSTERED ([NewsId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_tblNews_Filters] 
    ON [dbo].[tblNews] ([IsDeleted], [Status], [PublishDate] DESC);
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblNews])
BEGIN
    INSERT INTO [dbo].[tblNews]
    (
        [Title], [Summary], [Content], [CategoryId], [CategoryName], [Language],
        [Author], [PublishDate], [Status], [Featured], [Image], [CreatedBy]
    )
    VALUES
    (
        'Anand Nagar Development Update',
        'Latest development activities and important updates from Anand Nagar.',
        'Detailed information about the latest development activities and important infrastructure updates from Anand Nagar.',
        2, 'Development', 'English', 'Admin', '2026-10-01', 'Published', 1, '/Images/Golden River Valley Sunset.png', 'SEED'
    ),
    (
        N'आनंद नगर में स्वच्छता अभियान',
        N'शहर में स्वच्छता और जागरूकता को बढ़ावा देने के लिए विशेष अभियान आयोजित किया गया।',
        N'आनंद नगर में स्वच्छता और जागरूकता को बढ़ावा देने के लिए नगर पालिका और नागरिकों द्वारा विशेष अभियान आयोजित किया गया।',
        3, 'Community', 'Hindi', 'Admin', '2026-09-28', 'Published', 0, '/Images/Golden River Valley Sunset.png', 'SEED'
    ),
    (
        'New Railway Service Update',
        'Important information about railway services and connectivity from Anand Nagar.',
        'Important information regarding railway services, timing changes, and travel updates connecting Anand Nagar.',
        5, 'Transport', 'English', 'Admin', '2026-09-25', 'Published', 1, '/Images/Golden River Valley Sunset.png', 'SEED'
    ),
    (
        'Community Health Initiative',
        'A community health initiative is being organized for local residents.',
        'Free medical health check-up camp, blood donation and wellness awareness for Anand Nagar residents.',
        7, 'Health', 'English', 'Admin', '2026-09-22', 'Draft', 0, '/Images/Golden River Valley Sunset.png', 'SEED'
    );
END;
GO

-- News Stored Procedures
CREATE OR ALTER PROCEDURE [dbo].[use_NewsCategory_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [CategoryId], [CategoryName], [CategoryCode], [DisplayOrder]
    FROM [dbo].[tblNewsCategory] WITH (NOLOCK)
    WHERE [IsDeleted] = 0 AND [IsActive] = 1
    ORDER BY [DisplayOrder] ASC, [CategoryName] ASC;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_News_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @Category NVARCHAR(100) = NULL,
    @Language NVARCHAR(50) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        n.[NewsId], n.[CompanyId], n.[SiteId], n.[Title], n.[Summary], n.[Content],
        n.[CategoryId], ISNULL(c.[CategoryName], n.[CategoryName]) AS [Category],
        n.[Language], n.[Author], n.[PublishDate], n.[Status], n.[Featured],
        n.[Image], n.[IsActive], n.[DateCreated], n.[LastUpdated], n.[Id]
    FROM [dbo].[tblNews] n WITH (NOLOCK)
    LEFT JOIN [dbo].[tblNewsCategory] c WITH (NOLOCK) ON n.[CategoryId] = c.[CategoryId]
    WHERE n.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR n.[Title] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR n.[Summary] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@Category IS NULL OR @Category = '' OR @Category = 'All' 
           OR n.[CategoryName] = @Category OR c.[CategoryName] = @Category)
      AND (@Language IS NULL OR @Language = '' OR @Language = 'All' OR n.[Language] = @Language)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR n.[Status] = @Status)
    ORDER BY n.[PublishDate] DESC, n.[NewsId] DESC;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_News_GetById]
    @NewsId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        n.[NewsId], n.[CompanyId], n.[SiteId], n.[Title], n.[Summary], n.[Content],
        n.[CategoryId], ISNULL(c.[CategoryName], n.[CategoryName]) AS [Category],
        n.[Language], n.[Author], n.[PublishDate], n.[Status], n.[Featured],
        n.[Image], n.[IsActive], n.[DateCreated], n.[LastUpdated], n.[CreatedBy], n.[UpdatedBy], n.[Id]
    FROM [dbo].[tblNews] n WITH (NOLOCK)
    LEFT JOIN [dbo].[tblNewsCategory] c WITH (NOLOCK) ON n.[CategoryId] = c.[CategoryId]
    WHERE n.[NewsId] = @NewsId AND n.[IsDeleted] = 0;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_News_Create]
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @Title NVARCHAR(250),
    @Summary NVARCHAR(1000),
    @Content NVARCHAR(MAX),
    @CategoryId INT,
    @Language NVARCHAR(50) = 'English',
    @Author NVARCHAR(100) = 'Admin',
    @PublishDate DATE,
    @Status NVARCHAR(50) = 'Draft',
    @Featured BIT = 0,
    @Image NVARCHAR(500) = NULL,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @CreatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CatName NVARCHAR(100);
    SELECT @CatName = [CategoryName] FROM [dbo].[tblNewsCategory] WHERE [CategoryId] = @CategoryId;
    IF @CatName IS NULL SET @CatName = 'Other';

    INSERT INTO [dbo].[tblNews]
    (
        [CompanyId], [SiteId], [Title], [Summary], [Content], [CategoryId], [CategoryName],
        [Language], [Author], [PublishDate], [Status], [Featured], [Image], [IsActive],
        [IPAddress], [CreatedBy], [DateCreated], [IsDeleted], [Id]
    )
    VALUES
    (
        @CompanyId, @SiteId, LTRIM(RTRIM(@Title)), LTRIM(RTRIM(@Summary)), @Content, @CategoryId, @CatName,
        @Language, @Author, @PublishDate, @Status, @Featured, @Image, 1,
        @IPAddress, @CreatedBy, SYSDATETIME(), 0, NEWID()
    );

    SELECT SCOPE_IDENTITY() AS [NewNewsId];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_News_Update]
    @NewsId BIGINT,
    @Title NVARCHAR(250),
    @Summary NVARCHAR(1000),
    @Content NVARCHAR(MAX),
    @CategoryId INT,
    @Language NVARCHAR(50) = 'English',
    @Author NVARCHAR(100) = 'Admin',
    @PublishDate DATE,
    @Status NVARCHAR(50) = 'Draft',
    @Featured BIT = 0,
    @Image NVARCHAR(500) = NULL,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CatName NVARCHAR(100);
    SELECT @CatName = [CategoryName] FROM [dbo].[tblNewsCategory] WHERE [CategoryId] = @CategoryId;
    IF @CatName IS NULL SET @CatName = 'Other';

    UPDATE [dbo].[tblNews]
    SET [Title] = LTRIM(RTRIM(@Title)),
        [Summary] = LTRIM(RTRIM(@Summary)),
        [Content] = @Content,
        [CategoryId] = @CategoryId,
        [CategoryName] = @CatName,
        [Language] = @Language,
        [Author] = @Author,
        [PublishDate] = @PublishDate,
        [Status] = @Status,
        [Featured] = @Featured,
        [Image] = ISNULL(@Image, [Image]),
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [NewsId] = @NewsId AND [IsDeleted] = 0;

    SELECT @@ROWCOUNT AS [RowsAffected];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_News_Delete]
    @NewsId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblNews]
    SET [IsDeleted] = 1, [DeletedBy] = @DeletedBy, [DateDeleted] = SYSDATETIME()
    WHERE [NewsId] = @NewsId AND [IsDeleted] = 0;
    SELECT @@ROWCOUNT AS [RowsAffected];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_News_ToggleStatus]
    @NewsId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblNews]
    SET [IsActive] = CASE WHEN [IsActive] = 1 THEN 0 ELSE 1 END,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [NewsId] = @NewsId AND [IsDeleted] = 0;

    SELECT [NewsId], [IsActive], [Status] FROM [dbo].[tblNews] WHERE [NewsId] = @NewsId;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_News_ToggleFeatured]
    @NewsId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblNews]
    SET [Featured] = CASE WHEN [Featured] = 1 THEN 0 ELSE 1 END,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [NewsId] = @NewsId AND [IsDeleted] = 0;

    SELECT [NewsId], [Featured] FROM [dbo].[tblNews] WHERE [NewsId] = @NewsId;
    SET NOCOUNT OFF;
END;
GO


-- =========================================================================
-- 2. MODULE: STATIC PAGES
-- =========================================================================

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblPage')
BEGIN
    CREATE TABLE [dbo].[tblPage] (
        [PageId]        BIGINT IDENTITY(1,1) NOT NULL,
        [CompanyId]     BIGINT NOT NULL DEFAULT 1,
        [SiteId]        INT NULL DEFAULT 1,
        [Title]         NVARCHAR(250) NOT NULL,
        [Slug]          NVARCHAR(250) NOT NULL,
        [Summary]       NVARCHAR(1000) NOT NULL,
        [Content]       NVARCHAR(MAX) NOT NULL,
        [Language]      NVARCHAR(50) NOT NULL DEFAULT 'English',
        [Author]        NVARCHAR(100) NOT NULL DEFAULT 'Admin',
        [PublishDate]   DATE NOT NULL,
        [Status]        NVARCHAR(50) NOT NULL DEFAULT 'Draft',
        [Featured]      BIT NOT NULL DEFAULT 0,
        [CoverImage]    NVARCHAR(500) NULL,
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

        CONSTRAINT [PK_tblPage] PRIMARY KEY CLUSTERED ([PageId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_tblPage_Slug] 
    ON [dbo].[tblPage] ([IsDeleted], [Slug]);
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblPage])
BEGIN
    INSERT INTO [dbo].[tblPage]
    (
        [Title], [Slug], [Summary], [Content], [Language], [Author],
        [PublishDate], [Status], [Featured], [CoverImage], [CreatedBy]
    )
    VALUES
    (
        'About Anand Nagar', 'about-anand-nagar',
        'Learn about Anand Nagar, its history, people, culture and development.',
        'Detailed information about Anand Nagar, including its rich history, culture, people, landmark places and upcoming developments.',
        'English', 'Admin', '2026-10-01', 'Published', 1, '/Images/Golden River Valley Sunset.png', 'SEED'
    ),
    (
        N'आनंद नगर के बारे में', 'anand-nagar-ke-bare-mein',
        N'आनंद नगर के इतिहास, संस्कृति, लोगों और विकास के बारे में जानें।',
        N'आनंद नगर के इतिहास, संस्कृति, प्रमुख स्थलों और विकास से जुड़ी विस्तृत और आधिकारिक जानकारी।',
        'Hindi', 'Admin', '2026-09-28', 'Published', 0, '/Images/Golden River Valley Sunset.png', 'SEED'
    ),
    (
        'Explore Anand Nagar', 'explore-anand-nagar',
        'Discover temples, attractions, important places and local experiences.',
        'Explore the important places, ancient temples, natural attractions and heritage experiences available across Anand Nagar.',
        'English', 'Admin', '2026-09-25', 'Published', 1, '/Images/Golden River Valley Sunset.png', 'SEED'
    );
END;
GO

-- Pages Stored Procedures
CREATE OR ALTER PROCEDURE [dbo].[use_Page_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @Language NVARCHAR(50) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.[PageId], p.[CompanyId], p.[SiteId], p.[Title], p.[Slug], p.[Summary], p.[Content],
        p.[Language], p.[Author], p.[PublishDate], p.[Status], p.[Featured],
        p.[CoverImage], p.[IsActive], p.[DateCreated], p.[LastUpdated], p.[Id]
    FROM [dbo].[tblPage] p WITH (NOLOCK)
    WHERE p.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR p.[Title] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR p.[Slug] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
           OR p.[Summary] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@Language IS NULL OR @Language = '' OR @Language = 'All' OR p.[Language] = @Language)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR p.[Status] = @Status)
    ORDER BY p.[PublishDate] DESC, p.[PageId] DESC;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Page_GetById]
    @PageId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.[PageId], p.[CompanyId], p.[SiteId], p.[Title], p.[Slug], p.[Summary], p.[Content],
        p.[Language], p.[Author], p.[PublishDate], p.[Status], p.[Featured],
        p.[CoverImage], p.[IsActive], p.[DateCreated], p.[LastUpdated], p.[CreatedBy], p.[UpdatedBy], p.[Id]
    FROM [dbo].[tblPage] p WITH (NOLOCK)
    WHERE p.[PageId] = @PageId AND p.[IsDeleted] = 0;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Page_Create]
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @Title NVARCHAR(250),
    @Slug NVARCHAR(250),
    @Summary NVARCHAR(1000),
    @Content NVARCHAR(MAX),
    @Language NVARCHAR(50) = 'English',
    @Author NVARCHAR(100) = 'Admin',
    @PublishDate DATE,
    @Status NVARCHAR(50) = 'Draft',
    @Featured BIT = 0,
    @CoverImage NVARCHAR(500) = NULL,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @CreatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF LTRIM(RTRIM(@Slug)) = ''
        SET @Slug = LOWER(REPLACE(LTRIM(RTRIM(@Title)), ' ', '-'));

    INSERT INTO [dbo].[tblPage]
    (
        [CompanyId], [SiteId], [Title], [Slug], [Summary], [Content],
        [Language], [Author], [PublishDate], [Status], [Featured], [CoverImage], [IsActive],
        [IPAddress], [CreatedBy], [DateCreated], [IsDeleted], [Id]
    )
    VALUES
    (
        @CompanyId, @SiteId, LTRIM(RTRIM(@Title)), LTRIM(RTRIM(@Slug)), LTRIM(RTRIM(@Summary)), @Content,
        @Language, @Author, @PublishDate, @Status, @Featured, @CoverImage, 1,
        @IPAddress, @CreatedBy, SYSDATETIME(), 0, NEWID()
    );

    SELECT SCOPE_IDENTITY() AS [NewPageId];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Page_Update]
    @PageId BIGINT,
    @Title NVARCHAR(250),
    @Slug NVARCHAR(250),
    @Summary NVARCHAR(1000),
    @Content NVARCHAR(MAX),
    @Language NVARCHAR(50) = 'English',
    @Author NVARCHAR(100) = 'Admin',
    @PublishDate DATE,
    @Status NVARCHAR(50) = 'Draft',
    @Featured BIT = 0,
    @CoverImage NVARCHAR(500) = NULL,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF LTRIM(RTRIM(@Slug)) = ''
        SET @Slug = LOWER(REPLACE(LTRIM(RTRIM(@Title)), ' ', '-'));

    UPDATE [dbo].[tblPage]
    SET [Title] = LTRIM(RTRIM(@Title)),
        [Slug] = LTRIM(RTRIM(@Slug)),
        [Summary] = LTRIM(RTRIM(@Summary)),
        [Content] = @Content,
        [Language] = @Language,
        [Author] = @Author,
        [PublishDate] = @PublishDate,
        [Status] = @Status,
        [Featured] = @Featured,
        [CoverImage] = ISNULL(@CoverImage, [CoverImage]),
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [PageId] = @PageId AND [IsDeleted] = 0;

    SELECT @@ROWCOUNT AS [RowsAffected];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Page_Delete]
    @PageId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblPage]
    SET [IsDeleted] = 1, [DeletedBy] = @DeletedBy, [DateDeleted] = SYSDATETIME()
    WHERE [PageId] = @PageId AND [IsDeleted] = 0;
    SELECT @@ROWCOUNT AS [RowsAffected];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Page_ToggleStatus]
    @PageId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblPage]
    SET [IsActive] = CASE WHEN [IsActive] = 1 THEN 0 ELSE 1 END,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [PageId] = @PageId AND [IsDeleted] = 0;

    SELECT [PageId], [IsActive], [Status] FROM [dbo].[tblPage] WHERE [PageId] = @PageId;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Page_ToggleFeatured]
    @PageId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblPage]
    SET [Featured] = CASE WHEN [Featured] = 1 THEN 0 ELSE 1 END,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [PageId] = @PageId AND [IsDeleted] = 0;

    SELECT [PageId], [Featured] FROM [dbo].[tblPage] WHERE [PageId] = @PageId;
    SET NOCOUNT OFF;
END;
GO


-- =========================================================================
-- 3. MODULE: ALBUMS
-- =========================================================================

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblAlbum')
BEGIN
    CREATE TABLE [dbo].[tblAlbum] (
        [AlbumId]       BIGINT IDENTITY(1,1) NOT NULL,
        [CompanyId]     BIGINT NOT NULL DEFAULT 1,
        [SiteId]        INT NULL DEFAULT 1,
        [Title]         NVARCHAR(250) NOT NULL,
        [Slug]          NVARCHAR(250) NOT NULL,
        [Description]   NVARCHAR(MAX) NULL,
        [Language]      NVARCHAR(50) NOT NULL DEFAULT 'English',
        [CoverImage]    NVARCHAR(500) NULL,
        [PhotoCount]    INT NOT NULL DEFAULT 0,
        [PublishDate]   DATE NOT NULL,
        [Author]        NVARCHAR(100) NOT NULL DEFAULT 'Admin',
        [Status]        NVARCHAR(50) NOT NULL DEFAULT 'Draft',
        [Featured]      BIT NOT NULL DEFAULT 0,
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

        CONSTRAINT [PK_tblAlbum] PRIMARY KEY CLUSTERED ([AlbumId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_tblAlbum_Filters] 
    ON [dbo].[tblAlbum] ([IsDeleted], [Status], [PublishDate] DESC);
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblAlbum])
BEGIN
    INSERT INTO [dbo].[tblAlbum]
    (
        [Title], [Slug], [Description], [Language], [CoverImage], [PhotoCount],
        [PublishDate], [Author], [Status], [Featured], [CreatedBy]
    )
    VALUES
    (
        'Anand Nagar City Life', 'anand-nagar-city-life',
        'A collection of photographs showing daily life and activities in Anand Nagar.',
        'English', '/Images/Anand Nagar Community Cleanup Drive.png', 18,
        '2026-09-15', 'Admin', 'Published', 1, 'SEED'
    ),
    (
        N'आनंद नगर की झलकियां', 'anand-nagar-ki-jhalkiyan',
        N'आनंद नगर के प्रमुख स्थानों और दैनिक जीवन की तस्वीरों का संग्रह।',
        'Hindi', '/Images/Anand Nagar Community Cleanup Drive.png', 24,
        '2026-09-10', 'Admin', 'Published', 1, 'SEED'
    ),
    (
        'Festivals & Celebrations', 'festivals-celebrations',
        'Photos from festivals, cultural programs and celebrations in Anand Nagar.',
        'English', '/Images/Anand Nagar Community Cleanup Drive.png', 32,
        '2026-09-05', 'Admin', 'Published', 0, 'SEED'
    );
END;
GO

-- Albums Stored Procedures
CREATE OR ALTER PROCEDURE [dbo].[use_Album_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @Language NVARCHAR(50) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        a.[AlbumId], a.[CompanyId], a.[SiteId], a.[Title], a.[Slug], a.[Description],
        a.[Language], a.[CoverImage], a.[PhotoCount], a.[PublishDate], a.[Author],
        a.[Status], a.[Featured], a.[IsActive], a.[DateCreated], a.[LastUpdated], a.[Id]
    FROM [dbo].[tblAlbum] a WITH (NOLOCK)
    WHERE a.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR a.[Title] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR a.[Slug] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%'
           OR a.[Description] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@Language IS NULL OR @Language = '' OR @Language = 'All' OR a.[Language] = @Language)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR a.[Status] = @Status)
    ORDER BY a.[PublishDate] DESC, a.[AlbumId] DESC;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Album_GetById]
    @AlbumId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        a.[AlbumId], a.[CompanyId], a.[SiteId], a.[Title], a.[Slug], a.[Description],
        a.[Language], a.[CoverImage], a.[PhotoCount], a.[PublishDate], a.[Author],
        a.[Status], a.[Featured], a.[IsActive], a.[DateCreated], a.[LastUpdated], a.[CreatedBy], a.[UpdatedBy], a.[Id]
    FROM [dbo].[tblAlbum] a WITH (NOLOCK)
    WHERE a.[AlbumId] = @AlbumId AND a.[IsDeleted] = 0;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Album_Create]
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @Title NVARCHAR(250),
    @Slug NVARCHAR(250),
    @Description NVARCHAR(MAX) = NULL,
    @Language NVARCHAR(50) = 'English',
    @CoverImage NVARCHAR(500) = NULL,
    @PhotoCount INT = 0,
    @PublishDate DATE,
    @Author NVARCHAR(100) = 'Admin',
    @Status NVARCHAR(50) = 'Draft',
    @Featured BIT = 0,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @CreatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF LTRIM(RTRIM(@Slug)) = ''
        SET @Slug = LOWER(REPLACE(LTRIM(RTRIM(@Title)), ' ', '-'));

    INSERT INTO [dbo].[tblAlbum]
    (
        [CompanyId], [SiteId], [Title], [Slug], [Description],
        [Language], [CoverImage], [PhotoCount], [PublishDate], [Author],
        [Status], [Featured], [IsActive],
        [IPAddress], [CreatedBy], [DateCreated], [IsDeleted], [Id]
    )
    VALUES
    (
        @CompanyId, @SiteId, LTRIM(RTRIM(@Title)), LTRIM(RTRIM(@Slug)), @Description,
        @Language, @CoverImage, @PhotoCount, @PublishDate, @Author,
        @Status, @Featured, 1,
        @IPAddress, @CreatedBy, SYSDATETIME(), 0, NEWID()
    );

    SELECT SCOPE_IDENTITY() AS [NewAlbumId];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Album_Update]
    @AlbumId BIGINT,
    @Title NVARCHAR(250),
    @Slug NVARCHAR(250),
    @Description NVARCHAR(MAX) = NULL,
    @Language NVARCHAR(50) = 'English',
    @CoverImage NVARCHAR(500) = NULL,
    @PhotoCount INT = 0,
    @PublishDate DATE,
    @Author NVARCHAR(100) = 'Admin',
    @Status NVARCHAR(50) = 'Draft',
    @Featured BIT = 0,
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF LTRIM(RTRIM(@Slug)) = ''
        SET @Slug = LOWER(REPLACE(LTRIM(RTRIM(@Title)), ' ', '-'));

    UPDATE [dbo].[tblAlbum]
    SET [Title] = LTRIM(RTRIM(@Title)),
        [Slug] = LTRIM(RTRIM(@Slug)),
        [Description] = @Description,
        [Language] = @Language,
        [CoverImage] = ISNULL(@CoverImage, [CoverImage]),
        [PhotoCount] = @PhotoCount,
        [PublishDate] = @PublishDate,
        [Author] = @Author,
        [Status] = @Status,
        [Featured] = @Featured,
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [AlbumId] = @AlbumId AND [IsDeleted] = 0;

    SELECT @@ROWCOUNT AS [RowsAffected];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Album_Delete]
    @AlbumId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblAlbum]
    SET [IsDeleted] = 1, [DeletedBy] = @DeletedBy, [DateDeleted] = SYSDATETIME()
    WHERE [AlbumId] = @AlbumId AND [IsDeleted] = 0;
    SELECT @@ROWCOUNT AS [RowsAffected];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Album_ToggleStatus]
    @AlbumId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblAlbum]
    SET [IsActive] = CASE WHEN [IsActive] = 1 THEN 0 ELSE 1 END,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [AlbumId] = @AlbumId AND [IsDeleted] = 0;

    SELECT [AlbumId], [IsActive], [Status] FROM [dbo].[tblAlbum] WHERE [AlbumId] = @AlbumId;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Album_ToggleFeatured]
    @AlbumId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblAlbum]
    SET [Featured] = CASE WHEN [Featured] = 1 THEN 0 ELSE 1 END,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [AlbumId] = @AlbumId AND [IsDeleted] = 0;

    SELECT [AlbumId], [Featured] FROM [dbo].[tblAlbum] WHERE [AlbumId] = @AlbumId;
    SET NOCOUNT OFF;
END;
GO


-- =========================================================================
-- 4. MODULE: MEDIA GALLERY
-- =========================================================================

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblMediaCategory')
BEGIN
    CREATE TABLE [dbo].[tblMediaCategory] (
        [CategoryId]    INT IDENTITY(1,1) NOT NULL,
        [CategoryName]  NVARCHAR(100) NOT NULL,
        [CategoryCode]  NVARCHAR(50) NOT NULL,
        [DisplayOrder]  INT NOT NULL DEFAULT 0,
        [IsActive]      BIT NOT NULL DEFAULT 1,
        [DateCreated]   DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [IsDeleted]     BIT NOT NULL DEFAULT 0,

        CONSTRAINT [PK_tblMediaCategory] PRIMARY KEY CLUSTERED ([CategoryId] ASC)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblMediaCategory])
BEGIN
    INSERT INTO [dbo].[tblMediaCategory] ([CategoryName], [CategoryCode], [DisplayOrder], [IsActive])
    VALUES
        ('City',     'CITY',     1, 1),
        ('Places',   'PLACES',   2, 1),
        ('Events',   'EVENTS',   3, 1),
        ('News',     'NEWS',     4, 1),
        ('Gallery',  'GALLERY',  5, 1),
        ('Other',    'OTHER',    6, 1);
END;
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblMedia')
BEGIN
    CREATE TABLE [dbo].[tblMedia] (
        [MediaId]       BIGINT IDENTITY(1,1) NOT NULL,
        [CompanyId]     BIGINT NOT NULL DEFAULT 1,
        [SiteId]        INT NULL DEFAULT 1,
        [FileName]      NVARCHAR(250) NOT NULL,
        [FileType]      NVARCHAR(50) NOT NULL DEFAULT 'Image',
        [FileUrl]       NVARCHAR(500) NOT NULL,
        [Thumbnail]     NVARCHAR(500) NULL,
        [FileSize]      NVARCHAR(50) NULL,
        [AltText]       NVARCHAR(250) NULL,
        [CategoryId]    INT NOT NULL,
        [CategoryName]  NVARCHAR(100) NULL,
        [UploadedBy]    NVARCHAR(100) NOT NULL DEFAULT 'Admin',
        [UploadDate]    DATE NOT NULL DEFAULT CAST(SYSDATETIME() AS DATE),
        [Status]        NVARCHAR(50) NOT NULL DEFAULT 'Active',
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

        CONSTRAINT [PK_tblMedia] PRIMARY KEY CLUSTERED ([MediaId] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_tblMedia_Filters] 
    ON [dbo].[tblMedia] ([IsDeleted], [FileType], [Status]);
END;
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblMedia])
BEGIN
    INSERT INTO [dbo].[tblMedia]
    (
        [FileName], [FileType], [FileUrl], [Thumbnail], [FileSize], [AltText],
        [CategoryId], [CategoryName], [UploadedBy], [UploadDate], [Status], [CreatedBy]
    )
    VALUES
    (
        'anand-nagar-city.jpg', 'Image', '/Images/Golden River Valley Sunset.png', '/Images/Golden River Valley Sunset.png',
        '1.2 MB', 'Anand Nagar City View', 1, 'City', 'Admin', '2026-10-01', 'Active', 'SEED'
    ),
    (
        'railway-station.jpg', 'Image', '/Images/Golden River Valley Sunset.png', '/Images/Golden River Valley Sunset.png',
        '850 KB', 'Anand Nagar Railway Station', 2, 'Places', 'Admin', '2026-09-28', 'Active', 'SEED'
    ),
    (
        'community-event.jpg', 'Image', '/Images/Golden River Valley Sunset.png', '/Images/Golden River Valley Sunset.png',
        '1.5 MB', 'Community Cleanup Event', 3, 'Events', 'Admin', '2026-09-20', 'Active', 'SEED'
    );
END;
GO

-- Media Stored Procedures
CREATE OR ALTER PROCEDURE [dbo].[use_MediaCategory_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [CategoryId], [CategoryName], [CategoryCode], [DisplayOrder]
    FROM [dbo].[tblMediaCategory] WITH (NOLOCK)
    WHERE [IsDeleted] = 0 AND [IsActive] = 1
    ORDER BY [DisplayOrder] ASC, [CategoryName] ASC;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Media_GetAll]
    @SearchText NVARCHAR(100) = NULL,
    @FileType NVARCHAR(50) = NULL,
    @Category NVARCHAR(100) = NULL,
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        m.[MediaId], m.[CompanyId], m.[SiteId], m.[FileName], m.[FileType],
        m.[FileUrl], m.[Thumbnail], m.[FileSize], m.[AltText],
        m.[CategoryId], ISNULL(c.[CategoryName], m.[CategoryName]) AS [Category],
        m.[UploadedBy], m.[UploadDate], m.[Status], m.[IsActive],
        m.[DateCreated], m.[LastUpdated], m.[Id]
    FROM [dbo].[tblMedia] m WITH (NOLOCK)
    LEFT JOIN [dbo].[tblMediaCategory] c WITH (NOLOCK) ON m.[CategoryId] = c.[CategoryId]
    WHERE m.[IsDeleted] = 0
      AND (@SearchText IS NULL OR LTRIM(RTRIM(@SearchText)) = '' 
           OR m.[FileName] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%' 
           OR m.[AltText] LIKE '%' + LTRIM(RTRIM(@SearchText)) + '%')
      AND (@FileType IS NULL OR @FileType = '' OR @FileType = 'All' OR m.[FileType] = @FileType)
      AND (@Category IS NULL OR @Category = '' OR @Category = 'All' 
           OR m.[CategoryName] = @Category OR c.[CategoryName] = @Category)
      AND (@Status IS NULL OR @Status = '' OR @Status = 'All' OR m.[Status] = @Status)
    ORDER BY m.[UploadDate] DESC, m.[MediaId] DESC;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Media_GetById]
    @MediaId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        m.[MediaId], m.[CompanyId], m.[SiteId], m.[FileName], m.[FileType],
        m.[FileUrl], m.[Thumbnail], m.[FileSize], m.[AltText],
        m.[CategoryId], ISNULL(c.[CategoryName], m.[CategoryName]) AS [Category],
        m.[UploadedBy], m.[UploadDate], m.[Status], m.[IsActive],
        m.[DateCreated], m.[LastUpdated], m.[CreatedBy], m.[UpdatedBy], m.[Id]
    FROM [dbo].[tblMedia] m WITH (NOLOCK)
    LEFT JOIN [dbo].[tblMediaCategory] c WITH (NOLOCK) ON m.[CategoryId] = c.[CategoryId]
    WHERE m.[MediaId] = @MediaId AND m.[IsDeleted] = 0;
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Media_Create]
    @CompanyId BIGINT = 1,
    @SiteId INT = 1,
    @FileName NVARCHAR(250),
    @FileType NVARCHAR(50) = 'Image',
    @FileUrl NVARCHAR(500),
    @Thumbnail NVARCHAR(500) = NULL,
    @FileSize NVARCHAR(50) = NULL,
    @AltText NVARCHAR(250) = NULL,
    @CategoryId INT,
    @UploadedBy NVARCHAR(100) = 'Admin',
    @Status NVARCHAR(50) = 'Active',
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @CreatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CatName NVARCHAR(100);
    SELECT @CatName = [CategoryName] FROM [dbo].[tblMediaCategory] WHERE [CategoryId] = @CategoryId;
    IF @CatName IS NULL SET @CatName = 'Other';

    IF @Thumbnail IS NULL SET @Thumbnail = @FileUrl;

    INSERT INTO [dbo].[tblMedia]
    (
        [CompanyId], [SiteId], [FileName], [FileType], [FileUrl], [Thumbnail],
        [FileSize], [AltText], [CategoryId], [CategoryName],
        [UploadedBy], [UploadDate], [Status], [IsActive],
        [IPAddress], [CreatedBy], [DateCreated], [IsDeleted], [Id]
    )
    VALUES
    (
        @CompanyId, @SiteId, LTRIM(RTRIM(@FileName)), @FileType, @FileUrl, @Thumbnail,
        @FileSize, @AltText, @CategoryId, @CatName,
        @UploadedBy, CAST(SYSDATETIME() AS DATE), @Status, 1,
        @IPAddress, @CreatedBy, SYSDATETIME(), 0, NEWID()
    );

    SELECT SCOPE_IDENTITY() AS [NewMediaId];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Media_Update]
    @MediaId BIGINT,
    @FileName NVARCHAR(250),
    @FileType NVARCHAR(50) = 'Image',
    @FileUrl NVARCHAR(500) = NULL,
    @Thumbnail NVARCHAR(500) = NULL,
    @FileSize NVARCHAR(50) = NULL,
    @AltText NVARCHAR(250) = NULL,
    @CategoryId INT,
    @Status NVARCHAR(50) = 'Active',
    @IPAddress NVARCHAR(64) = '127.0.0.1',
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CatName NVARCHAR(100);
    SELECT @CatName = [CategoryName] FROM [dbo].[tblMediaCategory] WHERE [CategoryId] = @CategoryId;
    IF @CatName IS NULL SET @CatName = 'Other';

    UPDATE [dbo].[tblMedia]
    SET [FileName] = LTRIM(RTRIM(@FileName)),
        [FileType] = @FileType,
        [FileUrl] = ISNULL(@FileUrl, [FileUrl]),
        [Thumbnail] = ISNULL(@Thumbnail, [Thumbnail]),
        [FileSize] = ISNULL(@FileSize, [FileSize]),
        [AltText] = @AltText,
        [CategoryId] = @CategoryId,
        [CategoryName] = @CatName,
        [Status] = @Status,
        [IPAddress] = @IPAddress,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [MediaId] = @MediaId AND [IsDeleted] = 0;

    SELECT @@ROWCOUNT AS [RowsAffected];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Media_Delete]
    @MediaId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblMedia]
    SET [IsDeleted] = 1, [DeletedBy] = @DeletedBy, [DateDeleted] = SYSDATETIME()
    WHERE [MediaId] = @MediaId AND [IsDeleted] = 0;
    SELECT @@ROWCOUNT AS [RowsAffected];
    SET NOCOUNT OFF;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[use_Media_ToggleStatus]
    @MediaId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblMedia]
    SET [IsActive] = CASE WHEN [IsActive] = 1 THEN 0 ELSE 1 END,
        [UpdatedBy] = @UpdatedBy,
        [LastUpdated] = SYSDATETIME()
    WHERE [MediaId] = @MediaId AND [IsDeleted] = 0;

    SELECT [MediaId], [IsActive], [Status] FROM [dbo].[tblMedia] WHERE [MediaId] = @MediaId;
    SET NOCOUNT OFF;
END;
GO
