using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.ServiceModel.Syndication;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;
using CMS_Admin.Models.AI;

namespace CMS_Admin.BAL.Services
{
    public class RssFeedService : IRssFeedService
    {
        private readonly IRssDal _rssDal;
        private readonly INewsDal _newsDal;
        private readonly IAIService _aiService;
        private readonly IFileLoggerService _logger;
        private readonly HttpClient _httpClient;

        private const long MaxFeedSizeBytes = 5 * 1024 * 1024; // 5 MB max response limit

        public RssFeedService(
            IRssDal rssDal,
            INewsDal newsDal,
            IAIService aiService,
            IFileLoggerService logger,
            HttpClient httpClient)
        {
            _rssDal = rssDal;
            _newsDal = newsDal;
            _aiService = aiService;
            _logger = logger;
            _httpClient = httpClient;

            if (_httpClient.Timeout == TimeSpan.FromSeconds(100) || _httpClient.Timeout.TotalSeconds > 25)
            {
                _httpClient.Timeout = TimeSpan.FromSeconds(20);
            }
        }

        public List<RssFeedDto> GetAllFeeds(string? search, bool? isActive)
            => _rssDal.GetAllFeeds(search, isActive);

        public RssFeedDto? GetFeedById(long feedId)
            => _rssDal.GetFeedById(feedId);

        public async Task<(bool Success, string Message, long? NewFeedId)> CreateFeedAsync(CreateRssFeedRequest request, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.FeedName) || request.FeedName.Trim().Length < 2)
                return (false, "Feed name must be at least 2 characters.", null);

            var validation = await SafeUrlValidator.ValidateUrlForFetchAsync(request.FeedUrl);
            if (!validation.IsSafe)
            {
                return (false, $"Unsafe or invalid RSS URL: {validation.Reason}", null);
            }

            try
            {
                var newId = _rssDal.CreateFeed(request, createdBy);
                if (newId == -1)
                {
                    return (false, "An active RSS feed with this exact URL already exists.", null);
                }

                _logger.LogInformation($"RSS Feed '{request.FeedName}' (ID: {newId}) created by {createdBy}.", nameof(RssFeedService));
                return (true, "RSS Feed added successfully.", newId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating RSS Feed '{request.FeedName}'", ex, nameof(RssFeedService));
                return (false, "Failed to create RSS Feed. Please check server logs.", null);
            }
        }

        public async Task<(bool Success, string Message)> UpdateFeedAsync(long feedId, UpdateRssFeedRequest request, string updatedBy)
        {
            if (feedId <= 0) return (false, "Invalid Feed ID.");

            if (string.IsNullOrWhiteSpace(request.FeedName) || request.FeedName.Trim().Length < 2)
                return (false, "Feed name must be at least 2 characters.");

            var validation = await SafeUrlValidator.ValidateUrlForFetchAsync(request.FeedUrl);
            if (!validation.IsSafe)
            {
                return (false, $"Unsafe or invalid RSS URL: {validation.Reason}");
            }

            try
            {
                var ok = _rssDal.UpdateFeed(feedId, request, updatedBy);
                if (ok)
                {
                    _logger.LogInformation($"RSS Feed ID {feedId} updated by {updatedBy}.", nameof(RssFeedService));
                    return (true, "RSS Feed updated successfully.");
                }
                return (false, "RSS Feed not found or duplicate URL exists.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating RSS Feed ID {feedId}", ex, nameof(RssFeedService));
                return (false, "Failed to update RSS Feed.");
            }
        }

        public (bool Success, string Message) DeleteFeed(long feedId, string deletedBy)
        {
            if (feedId <= 0) return (false, "Invalid Feed ID.");
            try
            {
                var ok = _rssDal.DeleteFeed(feedId, deletedBy);
                if (ok)
                {
                    _logger.LogInformation($"RSS Feed ID {feedId} deleted by {deletedBy}.", nameof(RssFeedService));
                    return (true, "RSS Feed deleted successfully.");
                }
                return (false, "RSS Feed not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting RSS Feed ID {feedId}", ex, nameof(RssFeedService));
                return (false, "Failed to delete RSS Feed.");
            }
        }

        public (bool Success, string Message, bool IsActive) ToggleStatus(long feedId, string updatedBy)
        {
            if (feedId <= 0) return (false, "Invalid Feed ID.", false);
            try
            {
                var res = _rssDal.ToggleFeedStatus(feedId, updatedBy);
                if (res.Success)
                {
                    _logger.LogInformation($"RSS Feed ID {feedId} status toggled to Active={res.IsActive}.", nameof(RssFeedService));
                    return (true, "RSS Feed status updated.", res.IsActive);
                }
                return (false, "RSS Feed not found.", false);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling status for RSS Feed ID {feedId}", ex, nameof(RssFeedService));
                return (false, "Failed to toggle status.", false);
            }
        }

        public async Task<RssFetchResultDto> FetchFeedNowAsync(long feedId, string fetchedBy)
        {
            var feed = _rssDal.GetFeedById(feedId);
            if (feed == null)
            {
                return new RssFetchResultDto
                {
                    FeedId = feedId,
                    IsSuccess = false,
                    ErrorMessage = "Feed not found."
                };
            }

            return await FetchAndProcessFeedAsync(feed, CancellationToken.None);
        }

        public async Task<List<RssFetchResultDto>> FetchAllActiveFeedsAsync(CancellationToken cancellationToken)
        {
            var activeFeeds = _rssDal.GetAllFeeds(null, isActive: true);
            var results = new List<RssFetchResultDto>();

            foreach (var feed in activeFeeds)
            {
                if (cancellationToken.IsCancellationRequested) break;

                try
                {
                    var res = await FetchAndProcessFeedAsync(feed, cancellationToken);
                    results.Add(res);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Unexpected error fetching feed '{feed.FeedName}'", ex, nameof(RssFeedService));
                    results.Add(new RssFetchResultDto
                    {
                        FeedId = feed.FeedId,
                        FeedName = feed.FeedName,
                        IsSuccess = false,
                        ErrorMessage = ex.Message
                    });
                }
            }

            return results;
        }

        public List<RssArticleDto> GetAllArticles(long? feedId, string? search, string? importStatus, int topCount)
            => _rssDal.GetAllArticles(feedId, search, importStatus, topCount <= 0 ? 50 : topCount);

        public RssArticleDto? GetArticleById(long articleId)
            => _rssDal.GetArticleById(articleId);

        public List<RssToolArticleItemDto> GetRssNewsForTool(string? query, int count, long? feedId)
        {
            int safeCount = Math.Clamp(count <= 0 ? 5 : count, 1, 10);
            var articles = _rssDal.GetAllArticles(feedId, null, null, topCount: 50);

            if (articles == null || articles.Count == 0)
            {
                return new List<RssToolArticleItemDto>();
            }

            IEnumerable<RssArticleDto> filtered = articles;

            if (!string.IsNullOrWhiteSpace(query))
            {
                var cleanTokens = query.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Where(t => t.Length > 2)
                    .Select(t => t.ToLowerInvariant())
                    .ToList();

                if (cleanTokens.Count > 0)
                {
                    filtered = articles.Where(a =>
                    {
                        var fullText = $"{a.Title} {a.Summary} {a.Source}".ToLowerInvariant();
                        return cleanTokens.Any(t => fullText.Contains(t));
                    });
                }
            }

            return filtered
                .OrderByDescending(a => a.PublishDate ?? a.DateFetched)
                .Take(safeCount)
                .Select(a => new RssToolArticleItemDto
                {
                    ArticleId = a.ArticleId,
                    Title = a.Title,
                    Summary = !string.IsNullOrWhiteSpace(a.Summary) ? a.Summary : a.Content,
                    Date = a.PublishDate?.ToString("dd MMMM yyyy") ?? a.DateFetched.ToString("dd MMMM yyyy"),
                    Source = !string.IsNullOrWhiteSpace(a.Source) ? a.Source : a.FeedName,
                    OriginalUrl = a.OriginalUrl,
                    IsAlreadyImported = a.ImportStatus == "DraftCreated" || a.NewsId.HasValue
                })
                .ToList();
        }

        public async Task<ImportRssDraftResponse> ImportArticleAsDraftAsync(ImportRssDraftRequest request, string ipAddress, string importedBy)
        {
            var article = _rssDal.GetArticleById(request.ArticleId);
            if (article == null)
            {
                return new ImportRssDraftResponse { Success = false, Message = "Article not found." };
            }

            if (article.ImportStatus == "DraftCreated" && article.NewsId.HasValue)
            {
                return new ImportRssDraftResponse
                {
                    Success = false,
                    Message = $"Article has already been imported as News Draft (News ID: {article.NewsId.Value}).",
                    CreatedNewsId = article.NewsId
                };
            }

            int targetCategoryId = request.OverrideCategoryId ?? 1; // Default to category 1 (Local News) if not set

            string draftSummary = article.Summary ?? string.Empty;
            string draftContent = !string.IsNullOrWhiteSpace(article.Content) ? article.Content : draftSummary;
            string? suggestedCategory = null;
            string? suggestedTags = null;

            // Optional AI Summarization
            if (request.GenerateAiSummary && _aiService.IsAIEnabled())
            {
                try
                {
                    var sourceText = $"Title: {article.Title}\nSource: {article.Source ?? article.FeedName}\nSnippet: {draftSummary}\nContent: {draftContent}";
                    var aiGen = await _aiService.GenerateContentAsync(new AIContentGenerateRequest
                    {
                        Module = "News",
                        Action = "Summarize",
                        Language = "English",
                        Tone = "Professional",
                        Fields = new Dictionary<string, string>
                        {
                            { "title", article.Title },
                            { "description", draftSummary },
                            { "content", draftContent },
                            { "source", article.Source ?? article.FeedName }
                        },
                        Instructions = "Summarize this RSS news item into a professional municipal draft. Do not invent facts, quotes, or claims not present in the snippet."
                    }, 1);

                    if (aiGen != null && aiGen.Success && aiGen.Data != null)
                    {
                        if (aiGen.Data.TryGetValue("shortDescription", out var sd) && sd != null)
                        {
                            draftSummary = sd.ToString()!;
                        }
                        if (aiGen.Data.TryGetValue("content", out var c) && c != null && !string.IsNullOrWhiteSpace(c.ToString()))
                        {
                            draftContent = c.ToString()!;
                        }
                        if (aiGen.Data.TryGetValue("seoTitle", out var cat) && cat != null)
                        {
                            suggestedCategory = cat.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"AI summarization failed, falling back to raw snippet: {ex.Message}", nameof(RssFeedService));
                }
            }

            // Create News draft in tblNews with Status = "Draft", IsActive = false
            var createNewsReq = new CreateNewsRequest
            {
                Title = article.Title.Length > 250 ? article.Title.Substring(0, 247) + "..." : article.Title,
                Summary = draftSummary.Length > 1000 ? draftSummary.Substring(0, 997) + "..." : draftSummary,
                Content = $"{draftContent}\n\n<p><small><em>Original Source: <a href=\"{article.OriginalUrl}\" target=\"_blank\" rel=\"noopener noreferrer\">{article.Source ?? article.FeedName}</a></em></small></p>",
                CategoryId = targetCategoryId,
                Language = "English",
                Author = !string.IsNullOrWhiteSpace(article.Author) ? article.Author : (article.Source ?? article.FeedName),
                PublishDate = article.PublishDate ?? DateTime.UtcNow,
                Status = "Draft",
                Featured = false,
                Image = !string.IsNullOrWhiteSpace(article.ImageUrl) && !article.ImageUrl.Contains("Golden River Valley Sunset")
                    ? article.ImageUrl
                    : "/Images/news-dummy-placeholder.svg"
            };

            var newNewsId = _newsDal.CreateNews(createNewsReq, ipAddress, importedBy);

            if (newNewsId > 0)
            {
                _rssDal.UpdateArticleImport(article.ArticleId, newNewsId, draftSummary, suggestedCategory, suggestedTags, importedBy);

                _logger.LogInformation($"RSS Article ID {article.ArticleId} ('{article.Title}') imported as News Draft ID {newNewsId} by {importedBy}.", nameof(RssFeedService));

                return new ImportRssDraftResponse
                {
                    Success = true,
                    Message = "News draft created successfully in CMS.",
                    CreatedNewsId = newNewsId,
                    Title = createNewsReq.Title,
                    Summary = createNewsReq.Summary,
                    Status = "Draft"
                };
            }

            return new ImportRssDraftResponse
            {
                Success = false,
                Message = "Failed to save News draft to database."
            };
        }

        private async Task<RssFetchResultDto> FetchAndProcessFeedAsync(RssFeedDto feed, CancellationToken ct)
        {
            var result = new RssFetchResultDto
            {
                FeedId = feed.FeedId,
                FeedName = feed.FeedName
            };

            // SSRF Validation
            var validation = await SafeUrlValidator.ValidateUrlForFetchAsync(feed.FeedUrl);
            if (!validation.IsSafe)
            {
                var error = $"Security check failed: {validation.Reason}";
                _logger.LogWarning($"RSS Feed '{feed.FeedName}' (ID: {feed.FeedId}) aborted: {error}", nameof(RssFeedService));
                _rssDal.UpdateFeedFetchStatus(feed.FeedId, "Failed", error, 0);
                result.IsSuccess = false;
                result.ErrorMessage = error;
                return result;
            }

            _logger.LogInformation($"Starting fetch for RSS Feed '{feed.FeedName}' ({feed.FeedUrl})", nameof(RssFeedService));

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, validation.ValidatedUri);
                request.Headers.Add("User-Agent", "AnandNagarCity-RSS-Reader/1.0 (+http://localhost:4200)");
                request.Headers.Add("Accept", "application/rss+xml, application/atom+xml, text/xml, application/xml;q=0.9, */*;q=0.8");

                using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);

                if (!response.IsSuccessStatusCode)
                {
                    var httpErr = $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}";
                    _rssDal.UpdateFeedFetchStatus(feed.FeedId, "Failed", httpErr, 0);
                    result.IsSuccess = false;
                    result.ErrorMessage = httpErr;
                    return result;
                }

                // Verify response length limit
                if (response.Content.Headers.ContentLength > MaxFeedSizeBytes)
                {
                    var lenErr = $"Feed response exceeded size limit of 5 MB ({response.Content.Headers.ContentLength} bytes).";
                    _rssDal.UpdateFeedFetchStatus(feed.FeedId, "Failed", lenErr, 0);
                    result.IsSuccess = false;
                    result.ErrorMessage = lenErr;
                    return result;
                }

                await using var stream = await response.Content.ReadAsStreamAsync(ct);
                using var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream, ct);
                memoryStream.Position = 0;

                var parsedArticles = ParseFeedStream(memoryStream, feed);
                result.ItemsFetched = parsedArticles.Count;

                int added = 0;
                int duplicates = 0;

                foreach (var a in parsedArticles)
                {
                    // Regional Relevance Filter: Only save articles related to UP, Maharajganj, Anand Nagar, Pharenda
                    if (!IsRegionalArticle(a.Title, a.Summary ?? string.Empty, a.Content ?? string.Empty, feed.CategoryName, feed.FeedName))
                    {
                        continue;
                    }

                    var (articleId, alreadyExisted) = _rssDal.UpsertArticle(a);
                    if (alreadyExisted)
                    {
                        duplicates++;
                    }
                    else
                    {
                        added++;
                    }
                }

                result.NewItemsAdded = added;
                result.DuplicateCount = duplicates;
                result.IsSuccess = true;

                _rssDal.UpdateFeedFetchStatus(feed.FeedId, "Success", null, parsedArticles.Count);
                _logger.LogInformation($"RSS Feed '{feed.FeedName}' fetched: {parsedArticles.Count} total, {added} new, {duplicates} duplicates.", nameof(RssFeedService));
            }
            catch (Exception ex)
            {
                var err = ex.Message.Length > 950 ? ex.Message.Substring(0, 950) : ex.Message;
                _logger.LogError($"Failed to fetch RSS Feed '{feed.FeedName}'", ex, nameof(RssFeedService));
                _rssDal.UpdateFeedFetchStatus(feed.FeedId, "Failed", err, 0);
                result.IsSuccess = false;
                result.ErrorMessage = err;
            }

            return result;
        }

        private List<RssArticleDto> ParseFeedStream(Stream stream, RssFeedDto feed)
        {
            var items = new List<RssArticleDto>();

            // 1. Try standard System.ServiceModel.SyndicationFeed
            try
            {
                using var reader = XmlReader.Create(stream, new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit, // Prevent XML External Entity (XXE)
                    XmlResolver = null,
                    IgnoreWhitespace = true
                });

                var synFeed = SyndicationFeed.Load(reader);
                if (synFeed != null && synFeed.Items != null)
                {
                    foreach (var item in synFeed.Items)
                    {
                        var title = item.Title?.Text ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(title)) continue;

                        var originalUrl = item.Links?.FirstOrDefault()?.Uri?.ToString() ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(originalUrl)) continue;

                        var rawSummary = item.Summary?.Text ?? string.Empty;
                        var summary = StripHtmlTags(rawSummary);

                        var rawContent = string.Empty;
                        if (item.Content is TextSyndicationContent textContent)
                        {
                            rawContent = textContent.Text;
                        }
                        var content = StripHtmlTags(rawContent);

                        DateTime? pubDate = null;
                        if (item.PublishDate != DateTimeOffset.MinValue)
                        {
                            pubDate = item.PublishDate.UtcDateTime;
                        }
                        else if (item.LastUpdatedTime != DateTimeOffset.MinValue)
                        {
                            pubDate = item.LastUpdatedTime.UtcDateTime;
                        }

                        var author = item.Authors?.FirstOrDefault()?.Name;

                        // Comprehensive image extraction
                        string? imageUrl = null;
                        var enclosure = item.Links?.FirstOrDefault(l => l.RelationshipType == "enclosure" && (l.MediaType?.StartsWith("image/") ?? false));
                        if (enclosure != null && enclosure.Uri != null && IsValidImageUrl(enclosure.Uri.ToString()))
                        {
                            imageUrl = enclosure.Uri.ToString();
                        }

                        if (string.IsNullOrWhiteSpace(imageUrl))
                        {
                            var match = ImgRegex.Match(rawSummary);
                            if (match.Success && IsValidImageUrl(match.Groups[1].Value))
                            {
                                imageUrl = match.Groups[1].Value.Trim();
                            }
                        }

                        if (string.IsNullOrWhiteSpace(imageUrl))
                        {
                            var match = ImgRegex.Match(rawContent);
                            if (match.Success && IsValidImageUrl(match.Groups[1].Value))
                            {
                                imageUrl = match.Groups[1].Value.Trim();
                            }
                        }

                        // Default to neutral SVG news placeholder if no image exists in feed
                        if (string.IsNullOrWhiteSpace(imageUrl))
                        {
                            imageUrl = "/Images/news-dummy-placeholder.svg";
                        }

                        items.Add(new RssArticleDto
                        {
                            FeedId = feed.FeedId,
                            FeedName = feed.FeedName,
                            Title = title.Trim(),
                            Summary = summary.Trim(),
                            Content = !string.IsNullOrWhiteSpace(content) ? content.Trim() : summary.Trim(),
                            OriginalUrl = originalUrl.Trim(),
                            CanonicalUrl = SafeUrlValidator.CanonicalizeUrl(originalUrl),
                            ExternalId = item.Id ?? originalUrl,
                            Author = author,
                            Source = feed.FeedName,
                            PublishDate = pubDate ?? DateTime.UtcNow,
                            ImageUrl = imageUrl
                        });
                    }

                    if (items.Count > 0) return items;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"SyndicationFeed load threw: {ex.Message}. Falling back to XDocument XML parser.", nameof(RssFeedService));
            }

            // 2. Fallback: Parse via Linq to XML (XDocument)
            try
            {
                stream.Position = 0;
                var xdoc = XDocument.Load(stream);

                // RSS 2.0 channel/item
                var rssItems = xdoc.Descendants("item");
                foreach (var el in rssItems)
                {
                    var title = el.Element("title")?.Value ?? string.Empty;
                    var link = el.Element("link")?.Value ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(link)) continue;

                    var rawDesc = el.Element("description")?.Value ?? string.Empty;
                    var rawEncoded = el.Elements().FirstOrDefault(e => e.Name.LocalName == "encoded")?.Value ?? string.Empty;

                    var pubDateStr = el.Element("pubDate")?.Value;
                    DateTime? pubDate = null;
                    if (!string.IsNullOrWhiteSpace(pubDateStr) && DateTime.TryParse(pubDateStr, out var parsedDate))
                    {
                        pubDate = parsedDate;
                    }

                    var author = el.Element("author")?.Value ?? el.Elements().FirstOrDefault(e => e.Name.LocalName == "creator")?.Value;

                    // Comprehensive image extraction
                    var imageUrl = ExtractImageFromXElement(el, rawDesc, rawEncoded);
                    if (string.IsNullOrWhiteSpace(imageUrl))
                    {
                        imageUrl = "/Images/news-dummy-placeholder.svg";
                    }

                    items.Add(new RssArticleDto
                    {
                        FeedId = feed.FeedId,
                        FeedName = feed.FeedName,
                        Title = title.Trim(),
                        Summary = StripHtmlTags(rawDesc).Trim(),
                        Content = !string.IsNullOrWhiteSpace(rawEncoded) ? StripHtmlTags(rawEncoded).Trim() : StripHtmlTags(rawDesc).Trim(),
                        OriginalUrl = link.Trim(),
                        CanonicalUrl = SafeUrlValidator.CanonicalizeUrl(link),
                        ExternalId = el.Element("guid")?.Value ?? link,
                        Author = author,
                        Source = feed.FeedName,
                        PublishDate = pubDate ?? DateTime.UtcNow,
                        ImageUrl = imageUrl
                    });
                }
            }
            catch (Exception xmlEx)
            {
                _logger.LogError($"XDocument fallback XML parser also failed: {xmlEx.Message}", xmlEx, nameof(RssFeedService));
            }

            return items;
        }

        private static readonly Regex ImgRegex = new Regex(@"<img[^>]+src=[""']([^""']+)[""']", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly string[] RegionalKeywords = new[]
        {
            "anand nagar", "anandnagar", "pharenda", "farenda",
            "maharajganj", "mahrajganj", "gorakhpur", "purvanchal",
            "uttar pradesh", "u.p.", "up gov", "up government", "lucknow",
            "basti", "siddharthnagar", "nautanwa", "nichlaul", "thuthibari", "campierganj",
            "panchayat", "nagar palika", "yogi", "ayodhya", "varanasi", "prayagraj", "kanpur",
            "दर्जिनिया", "आनंदनगर", "आनंद नगर", "फरेन्दा", "फरेंदा", "महराजगंज", "महाराजगंज",
            "नौतनवा", "निचलौल", "ठूठीबारी", "कैंपियरगंज", "गोरखपुर", "पूर्वांचल",
            "उत्तर प्रदेश", "यूपी", "लखनऊ", "बस्ती", "सिद्धार्थनगर", "नगर पालिका", "पंचायत"
        };

        private static bool IsRegionalArticle(string title, string summary, string content, string? feedCategory, string? feedName)
        {
            var meta = $"{feedCategory} {feedName}".ToLowerInvariant();
            bool isExplicitlyRegionalFeed = meta.Contains("maharajganj") ||
                                           meta.Contains("anand nagar") ||
                                           meta.Contains("anandnagar") ||
                                           meta.Contains("pharenda") ||
                                           meta.Contains("farenda") ||
                                           meta.Contains("uttar pradesh") ||
                                           meta.Contains("up regional");

            var text = $"{title} {summary} {content}".ToLowerInvariant();

            foreach (var kw in RegionalKeywords)
            {
                if (text.Contains(kw)) return true;
            }

            if (isExplicitlyRegionalFeed)
            {
                if (text.Contains("south korea") || text.Contains("saudi-houthi") || text.Contains("hypersonic missile") || text.Contains("bimstec"))
                {
                    return false;
                }
                return true;
            }

            return false;
        }

        private static string? ExtractImageFromXElement(XElement el, string rawDescription, string rawContent)
        {
            var encUrl = el.Element("enclosure")?.Attribute("url")?.Value;
            if (!string.IsNullOrWhiteSpace(encUrl) && IsValidImageUrl(encUrl)) return encUrl.Trim();

            var mediaContent = el.Descendants().FirstOrDefault(d => d.Name.LocalName == "content" && d.Attribute("url") != null);
            if (mediaContent != null)
            {
                var u = mediaContent.Attribute("url")?.Value;
                if (!string.IsNullOrWhiteSpace(u) && IsValidImageUrl(u)) return u.Trim();
            }

            var mediaThumb = el.Descendants().FirstOrDefault(d => d.Name.LocalName == "thumbnail" && d.Attribute("url") != null);
            if (mediaThumb != null)
            {
                var u = mediaThumb.Attribute("url")?.Value;
                if (!string.IsNullOrWhiteSpace(u) && IsValidImageUrl(u)) return u.Trim();
            }

            var match = ImgRegex.Match(rawDescription ?? string.Empty);
            if (match.Success && IsValidImageUrl(match.Groups[1].Value)) return match.Groups[1].Value.Trim();

            match = ImgRegex.Match(rawContent ?? string.Empty);
            if (match.Success && IsValidImageUrl(match.Groups[1].Value)) return match.Groups[1].Value.Trim();

            return null;
        }

        private static bool IsValidImageUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            if (url.Contains("Golden River Valley Sunset")) return false;
            return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                   url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                   url.StartsWith("/", StringComparison.OrdinalIgnoreCase);
        }

        private static string StripHtmlTags(string html)
        {
            if (string.IsNullOrWhiteSpace(html)) return string.Empty;
            var decoded = System.Net.WebUtility.HtmlDecode(html);
            return Regex.Replace(decoded, "<.*?>", string.Empty).Trim();
        }
    }
}
