using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services;
using CMS_Admin.Models;
using CMS_Admin.Models.AI;
using System.Threading.Tasks;

namespace CMS_Admin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class PublicController : ControllerBase
    {
        private readonly IBannerService _bannerService;
        private readonly INewsService _newsService;
        private readonly IEventService _eventService;
        private readonly IDirectoryService _directoryService;
        private readonly ICategoryService _categoryService;
        private readonly IPageService _pageService;
        private readonly IAlbumService _albumService;
        private readonly IMediaService _mediaService;
        private readonly IEnquiryService _enquiryService;
        private readonly IPublicPortalService _publicPortalService;
        private readonly IFileLoggerService _logger;

        public PublicController(
            IBannerService bannerService,
            INewsService newsService,
            IEventService eventService,
            IDirectoryService directoryService,
            ICategoryService categoryService,
            IPageService pageService,
            IAlbumService albumService,
            IMediaService mediaService,
            IEnquiryService enquiryService,
            IPublicPortalService publicPortalService,
            IFileLoggerService logger)
        {
            _bannerService = bannerService;
            _newsService = newsService;
            _eventService = eventService;
            _directoryService = directoryService;
            _categoryService = categoryService;
            _pageService = pageService;
            _albumService = albumService;
            _mediaService = mediaService;
            _enquiryService = enquiryService;
            _publicPortalService = publicPortalService;
            _logger = logger;
        }

        // ==========================================
        // 0. DYNAMIC NAVIGATION MENU
        // ==========================================
        [HttpGet("menu")]
        public IActionResult GetMenu()
        {
            try
            {
                var menuTree = _publicPortalService.GetPublicMenuTree();
                return Ok(new ApiResponse<List<PublicMenuDto>>
                {
                    Success = true,
                    Message = "Public navigation menu retrieved successfully.",
                    Data = menuTree,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetMenu", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load navigation menu.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 0.1 EXPLORE PLACES & ATTRACTIONS
        // ==========================================
        [HttpGet("explore")]
        public IActionResult GetExplore([FromQuery] string? search)
        {
            try
            {
                var items = _publicPortalService.GetAllExploreItems(isActiveOnly: true, searchText: search);
                return Ok(new ApiResponse<List<ExploreItemDto>>
                {
                    Success = true,
                    Message = "Explore places retrieved successfully.",
                    Data = items,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetExplore", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load explore items.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 0.2 TRANSPORT CONNECTIVITY
        // ==========================================
        [HttpGet("transport")]
        public IActionResult GetTransport([FromQuery] string? category)
        {
            try
            {
                var items = _publicPortalService.GetAllTransport(isActiveOnly: true, category: category);
                return Ok(new ApiResponse<List<TransportDto>>
                {
                    Success = true,
                    Message = "Transport connectivity items retrieved successfully.",
                    Data = items,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetTransport", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load transport items.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 0.3 DYNAMIC HOME SECTIONS
        // ==========================================
        [HttpGet("home-sections")]
        public IActionResult GetHomeSections()
        {
            try
            {
                var sections = _publicPortalService.GetAllHomeSections(isActiveOnly: true)
                    .OrderBy(s => s.DisplayOrder)
                    .ToList();

                return Ok(new ApiResponse<List<HomeSectionDto>>
                {
                    Success = true,
                    Message = "Home sections retrieved successfully.",
                    Data = sections,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetHomeSections", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load home sections.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 1. BANNERS (Hero Carousel)
        // ==========================================
        [HttpGet("banners")]
        public IActionResult GetBanners()
        {
            try
            {
                var banners = _bannerService.GetAllBanners(null, "Published")
                    .Where(b => b.IsActive)
                    .OrderBy(b => b.SortOrder)
                    .ToList();

                return Ok(new ApiResponse<List<BannerListItemDto>>
                {
                    Success = true,
                    Message = "Public banners retrieved successfully.",
                    Data = banners,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetBanners", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load banners.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 2. NEWS & UPDATES
        // ==========================================
        [HttpGet("news")]
        public IActionResult GetNews([FromQuery] string? search, [FromQuery] string? category, [FromQuery] string? language)
        {
            try
            {
                var newsList = _newsService.GetAllNews(search, category, language, "Published")
                    .Where(n => n.IsActive)
                    .OrderByDescending(n => n.PublishDate)
                    .ToList();

                return Ok(new ApiResponse<List<NewsListItemDto>>
                {
                    Success = true,
                    Message = "Public news retrieved successfully.",
                    Data = newsList,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetNews", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load news.", StatusCode = 500 });
            }
        }

        [HttpGet("news/categories")]
        public IActionResult GetNewsCategories()
        {
            try
            {
                var categories = _newsService.GetAllCategories();
                return Ok(new ApiResponse<List<NewsCategoryDto>>
                {
                    Success = true,
                    Message = "News categories retrieved successfully.",
                    Data = categories,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetNewsCategories", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load categories.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 3. EVENTS
        // ==========================================
        [HttpGet("events")]
        public IActionResult GetEvents([FromQuery] string? search, [FromQuery] string? category)
        {
            try
            {
                var events = _eventService.GetAllEvents(search, category, null)
                    .Where(e => e.IsActive && !string.Equals(e.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(e => e.EventDate)
                    .ToList();

                return Ok(new ApiResponse<List<EventListItemDto>>
                {
                    Success = true,
                    Message = "Public events retrieved successfully.",
                    Data = events,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetEvents", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load events.", StatusCode = 500 });
            }
        }

        [HttpGet("events/categories")]
        public IActionResult GetEventCategories()
        {
            try
            {
                var categories = _eventService.GetAllCategories();
                return Ok(new ApiResponse<List<EventCategoryDto>>
                {
                    Success = true,
                    Message = "Event categories retrieved successfully.",
                    Data = categories,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetEventCategories", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load categories.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 4. BUSINESS & SERVICE DIRECTORY
        // ==========================================
        [HttpGet("directory")]
        public IActionResult GetDirectory([FromQuery] string? search, [FromQuery] int? categoryId)
        {
            try
            {
                var items = _directoryService.GetAllDirectories(search, categoryId, "Approved")
                    .Where(d => d.IsActive)
                    .OrderByDescending(d => d.IsFeatured)
                    .ThenBy(d => d.BusinessName)
                    .ToList();

                return Ok(new ApiResponse<List<DirectoryListItemDto>>
                {
                    Success = true,
                    Message = "Directory listings retrieved successfully.",
                    Data = items,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetDirectory", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load directory.", StatusCode = 500 });
            }
        }

        [HttpGet("directory/categories")]
        public IActionResult GetDirectoryCategories()
        {
            try
            {
                var categories = _categoryService.GetAllCategories(null, "Directory", "Active");
                return Ok(new ApiResponse<List<CategoryListItemDto>>
                {
                    Success = true,
                    Message = "Directory categories retrieved successfully.",
                    Data = categories,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetDirectoryCategories", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load directory categories.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 5. PAGES (About, Explore, Transport)
        // ==========================================
        [HttpGet("pages/{slug}")]
        public IActionResult GetPageBySlug(string slug)
        {
            try
            {
                var allPages = _pageService.GetAllPages(null, null, "Published");
                var page = allPages.FirstOrDefault(p => string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase) && p.IsActive);

                if (page == null)
                {
                    return NotFound(new ApiResponse<string> { Success = false, Message = $"Page with slug '{slug}' not found.", StatusCode = 404 });
                }

                // Retrieve full page details
                var pageDetail = _pageService.GetPageById(page.PageId);

                return Ok(new ApiResponse<PageDetailDto>
                {
                    Success = true,
                    Message = "Page retrieved successfully.",
                    Data = pageDetail ?? new PageDetailDto
                    {
                        PageId = page.PageId,
                        Title = page.Title,
                        Slug = page.Slug,
                        Summary = page.Summary,
                        Content = page.Content,
                        Language = page.Language,
                        Author = page.Author,
                        PublishDate = page.PublishDate,
                        Status = page.Status,
                        Featured = page.Featured,
                        CoverImage = page.CoverImage,
                        IsActive = page.IsActive,
                        DateCreated = page.DateCreated,
                        LastUpdated = page.LastUpdated
                    },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in PublicController.GetPageBySlug ({slug})", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load page.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 6. PHOTO GALLERY
        // ==========================================
        [HttpGet("gallery")]
        public IActionResult GetGallery()
        {
            try
            {
                var albums = _albumService.GetAllAlbums(null, null, "Published")
                    .Where(a => a.IsActive)
                    .OrderByDescending(a => a.Featured)
                    .ToList();

                var media = _mediaService.GetAllMedia(null, "Image", null, "Active")
                    .Where(m => m.IsActive)
                    .OrderByDescending(m => m.UploadDate)
                    .ToList();

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Gallery data retrieved successfully.",
                    Data = new
                    {
                        albums = albums,
                        media = media
                    },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetGallery", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load gallery.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 7. CITY INFORMATION & STATS (DYNAMIC)
        // ==========================================
        [HttpGet("city-info")]
        public IActionResult GetCityInfo()
        {
            try
            {
                var cityData = _publicPortalService.GetPublicCityInfo();

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "City information retrieved successfully.",
                    Data = cityData,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetCityInfo", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load city info.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 8. CONTACT / PROJECT ENQUIRY SUBMISSION
        // ==========================================
        [HttpPost("enquiry")]
        public IActionResult SubmitEnquiry([FromBody] CreateEnquiryRequest request)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Validation failed.";
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = firstError,
                    StatusCode = 400
                });
            }

            try
            {
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
                var result = _enquiryService.CreateEnquiry(request, ipAddress);

                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 400
                    });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Your enquiry has been received successfully! Our team will contact you soon.",
                    Data = new { enquiryId = result.NewEnquiryId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.SubmitEnquiry", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to submit enquiry.", StatusCode = 500 });
            }
        }

        // ==========================================
        // 13. ASK MAAHI - PUBLIC CITIZEN AI CHATBOT
        // ==========================================
        [HttpGet("ai-status")]
        public async Task<IActionResult> GetAiStatus([FromServices] IAIService aiService)
        {
            try
            {
                var status = await aiService.GetStatusAsync();
                return Ok(new ApiResponse<AIStatusDto>
                {
                    Success = true,
                    Message = "AI status retrieved successfully.",
                    Data = status,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.GetAiStatus", ex, nameof(PublicController));
                return Ok(new ApiResponse<AIStatusDto>
                {
                    Success = true,
                    Message = "AI status check completed with fallback.",
                    Data = new AIStatusDto
                    {
                        IsEnableAI = aiService.IsAIEnabled(),
                        Provider = "Ollama",
                        Model = aiService.GetModelName(),
                        IsAvailable = false
                    },
                    StatusCode = 200
                });
            }
        }

        [HttpPost("ai-chat")]
        public async Task<IActionResult> PublicAiChat([FromBody] AIChatRequest request, [FromServices] IAIService aiService)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Message cannot be empty.",
                    StatusCode = 400
                });
            }

            try
            {
                var response = await aiService.ChatAsync(request, 0);
                return Ok(new ApiResponse<AIChatResponse>
                {
                    Success = response.Success,
                    Message = response.Success ? "Response generated successfully." : (response.ErrorMessage ?? "Failed to get AI response."),
                    Data = response,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in PublicController.PublicAiChat", ex, nameof(PublicController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An internal server error occurred while processing chat request: " + ex.Message,
                    StatusCode = 500
                });
            }
        }
    }
}
