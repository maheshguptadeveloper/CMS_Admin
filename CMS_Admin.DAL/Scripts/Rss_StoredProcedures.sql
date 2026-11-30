-- =========================================================================
-- RSS Feeds & Articles Stored Procedures
-- Created for Anand Nagar City CMS - Agentic AI RSS Importer
-- =========================================================================

-- 1. use_RssFeed_GetAll
CREATE OR ALTER PROCEDURE dbo.use_RssFeed_GetAll
    @SearchText NVARCHAR(100) = NULL,
    @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        f.FeedId,
        f.FeedName,
        f.FeedUrl,
        f.Description,
        f.CategoryId,
        c.CategoryName,
        f.FetchIntervalMinutes,
        f.IsActive,
        f.LastFetchDate,
        f.LastFetchStatus,
        f.LastErrorMessage,
        f.LastItemCount,
        f.DateCreated,
        f.CreatedBy,
        f.LastUpdated,
        f.UpdatedBy,
        (SELECT COUNT(1) FROM dbo.tblRssArticle a WHERE a.FeedId = f.FeedId) AS TotalArticlesCount,
        (SELECT COUNT(1) FROM dbo.tblRssArticle a WHERE a.FeedId = f.FeedId AND a.ImportStatus = 'DraftCreated') AS ImportedDraftsCount
    FROM dbo.tblRssFeed f
    LEFT JOIN dbo.tblNewsCategory c ON f.CategoryId = c.CategoryId
    WHERE f.IsDeleted = 0
      AND (@IsActive IS NULL OR f.IsActive = @IsActive)
      AND (@SearchText IS NULL OR f.FeedName LIKE '%' + @SearchText + '%' OR f.FeedUrl LIKE '%' + @SearchText + '%')
    ORDER BY f.FeedId DESC;
END;
GO

-- 2. use_RssFeed_GetById
CREATE OR ALTER PROCEDURE dbo.use_RssFeed_GetById
    @FeedId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        f.FeedId,
        f.FeedName,
        f.FeedUrl,
        f.Description,
        f.CategoryId,
        c.CategoryName,
        f.FetchIntervalMinutes,
        f.IsActive,
        f.LastFetchDate,
        f.LastFetchStatus,
        f.LastErrorMessage,
        f.LastItemCount,
        f.DateCreated,
        f.CreatedBy,
        f.LastUpdated,
        f.UpdatedBy
    FROM dbo.tblRssFeed f
    LEFT JOIN dbo.tblNewsCategory c ON f.CategoryId = c.CategoryId
    WHERE f.FeedId = @FeedId AND f.IsDeleted = 0;
END;
GO

-- 3. use_RssFeed_Create
CREATE OR ALTER PROCEDURE dbo.use_RssFeed_Create
    @FeedName NVARCHAR(150),
    @FeedUrl NVARCHAR(1000),
    @Description NVARCHAR(500) = NULL,
    @CategoryId INT = NULL,
    @FetchIntervalMinutes INT = 60,
    @IsActive BIT = 1,
    @CreatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.tblRssFeed WHERE FeedUrl = @FeedUrl AND IsDeleted = 0)
    BEGIN
        SELECT -1 AS FeedId;
        RETURN;
    END

    INSERT INTO dbo.tblRssFeed (
        FeedName,
        FeedUrl,
        Description,
        CategoryId,
        FetchIntervalMinutes,
        IsActive,
        DateCreated,
        CreatedBy,
        IsDeleted
    )
    VALUES (
        @FeedName,
        @FeedUrl,
        @Description,
        @CategoryId,
        ISNULL(@FetchIntervalMinutes, 60),
        ISNULL(@IsActive, 1),
        SYSUTCDATETIME(),
        @CreatedBy,
        0
    );

    SELECT SCOPE_IDENTITY() AS FeedId;
END;
GO

-- 4. use_RssFeed_Update
CREATE OR ALTER PROCEDURE dbo.use_RssFeed_Update
    @FeedId BIGINT,
    @FeedName NVARCHAR(150),
    @FeedUrl NVARCHAR(1000),
    @Description NVARCHAR(500) = NULL,
    @CategoryId INT = NULL,
    @FetchIntervalMinutes INT = 60,
    @IsActive BIT = 1,
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.tblRssFeed WHERE FeedUrl = @FeedUrl AND FeedId <> @FeedId AND IsDeleted = 0)
    BEGIN
        SELECT -1;
        RETURN;
    END

    UPDATE dbo.tblRssFeed
    SET FeedName = @FeedName,
        FeedUrl = @FeedUrl,
        Description = @Description,
        CategoryId = @CategoryId,
        FetchIntervalMinutes = ISNULL(@FetchIntervalMinutes, 60),
        IsActive = @IsActive,
        LastUpdated = SYSUTCDATETIME(),
        UpdatedBy = @UpdatedBy
    WHERE FeedId = @FeedId AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END;
GO

-- 5. use_RssFeed_Delete
CREATE OR ALTER PROCEDURE dbo.use_RssFeed_Delete
    @FeedId BIGINT,
    @DeletedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.tblRssFeed
    SET IsDeleted = 1,
        DeletedBy = @DeletedBy,
        DateDeleted = SYSUTCDATETIME()
    WHERE FeedId = @FeedId AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END;
GO

-- 6. use_RssFeed_ToggleStatus
CREATE OR ALTER PROCEDURE dbo.use_RssFeed_ToggleStatus
    @FeedId BIGINT,
    @UpdatedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.tblRssFeed
    SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END,
        LastUpdated = SYSUTCDATETIME(),
        UpdatedBy = @UpdatedBy
    WHERE FeedId = @FeedId AND IsDeleted = 0;

    SELECT FeedId, IsActive FROM dbo.tblRssFeed WHERE FeedId = @FeedId;
END;
GO

-- 7. use_RssFeed_UpdateFetchStatus
CREATE OR ALTER PROCEDURE dbo.use_RssFeed_UpdateFetchStatus
    @FeedId BIGINT,
    @LastFetchStatus NVARCHAR(50),
    @LastErrorMessage NVARCHAR(1000) = NULL,
    @LastItemCount INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.tblRssFeed
    SET LastFetchDate = SYSUTCDATETIME(),
        LastFetchStatus = @LastFetchStatus,
        LastErrorMessage = @LastErrorMessage,
        LastItemCount = @LastItemCount
    WHERE FeedId = @FeedId AND IsDeleted = 0;

    SELECT @@ROWCOUNT;
END;
GO

-- 8. use_RssArticle_GetAll
CREATE OR ALTER PROCEDURE dbo.use_RssArticle_GetAll
    @FeedId BIGINT = NULL,
    @SearchText NVARCHAR(150) = NULL,
    @ImportStatus NVARCHAR(50) = NULL,
    @TopCount INT = 50
AS
BEGIN
    SET NOCOUNT ON;

    SET @TopCount = ISNULL(@TopCount, 50);
    IF @TopCount <= 0 OR @TopCount > 200 SET @TopCount = 50;

    SELECT TOP (@TopCount)
        a.ArticleId,
        a.FeedId,
        f.FeedName,
        a.Title,
        a.Summary,
        a.Content,
        a.OriginalUrl,
        a.CanonicalUrl,
        a.ExternalId,
        a.Author,
        a.Source,
        a.PublishDate,
        a.ImageUrl,
        a.AiSummary,
        a.AiSuggestedCategory,
        a.AiSuggestedTags,
        a.ImportStatus,
        a.NewsId,
        a.IsDuplicate,
        a.DateFetched,
        a.DateImported,
        a.ImportedBy
    FROM dbo.tblRssArticle a
    INNER JOIN dbo.tblRssFeed f ON a.FeedId = f.FeedId
    WHERE (@FeedId IS NULL OR a.FeedId = @FeedId)
      AND (@ImportStatus IS NULL OR a.ImportStatus = @ImportStatus)
      AND (@SearchText IS NULL OR a.Title LIKE '%' + @SearchText + '%' OR a.Summary LIKE '%' + @SearchText + '%')
    ORDER BY a.PublishDate DESC, a.ArticleId DESC;
END;
GO

-- 9. use_RssArticle_Upsert
CREATE OR ALTER PROCEDURE dbo.use_RssArticle_Upsert
    @FeedId BIGINT,
    @Title NVARCHAR(500),
    @Summary NVARCHAR(MAX) = NULL,
    @Content NVARCHAR(MAX) = NULL,
    @OriginalUrl NVARCHAR(1000),
    @CanonicalUrl NVARCHAR(1000),
    @ExternalId NVARCHAR(500) = NULL,
    @Author NVARCHAR(150) = NULL,
    @Source NVARCHAR(150) = NULL,
    @PublishDate DATETIME2 = NULL,
    @ImageUrl NVARCHAR(1000) = NULL,
    @IsDuplicate BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.tblRssArticle WHERE CanonicalUrl = @CanonicalUrl)
    BEGIN
        SELECT ArticleId, 1 AS AlreadyExisted FROM dbo.tblRssArticle WHERE CanonicalUrl = @CanonicalUrl;
        RETURN;
    END

    IF @IsDuplicate = 0 AND EXISTS (SELECT 1 FROM dbo.tblNews WHERE IsDeleted = 0 AND Title = @Title)
    BEGIN
        SET @IsDuplicate = 1;
    END

    INSERT INTO dbo.tblRssArticle (
        FeedId,
        Title,
        Summary,
        Content,
        OriginalUrl,
        CanonicalUrl,
        ExternalId,
        Author,
        Source,
        PublishDate,
        ImageUrl,
        ImportStatus,
        IsDuplicate,
        DateFetched
    )
    VALUES (
        @FeedId,
        @Title,
        @Summary,
        @Content,
        @OriginalUrl,
        @CanonicalUrl,
        @ExternalId,
        @Author,
        @Source,
        @PublishDate,
        @ImageUrl,
        CASE WHEN @IsDuplicate = 1 THEN 'Duplicate' ELSE 'Fetched' END,
        @IsDuplicate,
        SYSUTCDATETIME()
    );

    SELECT SCOPE_IDENTITY() AS ArticleId, 0 AS AlreadyExisted;
END;
GO

-- 10. use_RssArticle_GetById
CREATE OR ALTER PROCEDURE dbo.use_RssArticle_GetById
    @ArticleId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        a.ArticleId,
        a.FeedId,
        f.FeedName,
        a.Title,
        a.Summary,
        a.Content,
        a.OriginalUrl,
        a.CanonicalUrl,
        a.ExternalId,
        a.Author,
        a.Source,
        a.PublishDate,
        a.ImageUrl,
        a.AiSummary,
        a.AiSuggestedCategory,
        a.AiSuggestedTags,
        a.ImportStatus,
        a.NewsId,
        a.IsDuplicate,
        a.DateFetched,
        a.DateImported,
        a.ImportedBy
    FROM dbo.tblRssArticle a
    INNER JOIN dbo.tblRssFeed f ON a.FeedId = f.FeedId
    WHERE a.ArticleId = @ArticleId;
END;
GO

-- 11. use_RssArticle_UpdateImport
CREATE OR ALTER PROCEDURE dbo.use_RssArticle_UpdateImport
    @ArticleId BIGINT,
    @NewsId BIGINT,
    @AiSummary NVARCHAR(MAX) = NULL,
    @AiSuggestedCategory NVARCHAR(100) = NULL,
    @AiSuggestedTags NVARCHAR(250) = NULL,
    @ImportedBy NVARCHAR(128) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.tblRssArticle
    SET NewsId = @NewsId,
        ImportStatus = 'DraftCreated',
        AiSummary = ISNULL(@AiSummary, AiSummary),
        AiSuggestedCategory = ISNULL(@AiSuggestedCategory, AiSuggestedCategory),
        AiSuggestedTags = ISNULL(@AiSuggestedTags, AiSuggestedTags),
        DateImported = SYSUTCDATETIME(),
        ImportedBy = @ImportedBy
    WHERE ArticleId = @ArticleId;

    SELECT @@ROWCOUNT;
END;
GO
