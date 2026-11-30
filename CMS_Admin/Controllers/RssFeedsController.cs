using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services;
using CMS_Admin.Models;

namespace CMS_Admin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RssFeedsController : ControllerBase
    {
        private readonly IRssFeedService _rssFeedService;
        private readonly IFileLoggerService _logger;

        public RssFeedsController(IRssFeedService rssFeedService, IFileLoggerService logger)
        {
            _rssFeedService = rssFeedService;
            _logger = logger;
        }

        private string GetClientIpAddress()
        {
            var forwarded = Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(forwarded))
            {
                return forwarded.Split(',')[0].Trim();
            }
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        }

        private string GetCurrentUser()
        {
            return User.FindFirst(ClaimTypes.Name)?.Value ?? "ADMIN";
        }

        [HttpGet]
        public IActionResult GetAllFeeds([FromQuery] string? search, [FromQuery] bool? isActive)
        {
            try
            {
                var feeds = _rssFeedService.GetAllFeeds(search, isActive);
                return Ok(new ApiResponse<List<RssFeedDto>>
                {
                    Success = true,
                    Message = "RSS Feeds retrieved successfully.",
                    Data = feeds,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in RssFeedsController.GetAllFeeds", ex, nameof(RssFeedsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load RSS feeds.", StatusCode = 500 });
            }
        }

        [HttpGet("{id:long}")]
        public IActionResult GetFeedById(long id)
        {
            try
            {
                var feed = _rssFeedService.GetFeedById(id);
                if (feed == null)
                {
                    return NotFound(new ApiResponse<string> { Success = false, Message = $"RSS Feed ID {id} not found.", StatusCode = 404 });
                }

                return Ok(new ApiResponse<RssFeedDto>
                {
                    Success = true,
                    Message = "RSS Feed retrieved successfully.",
                    Data = feed,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in RssFeedsController.GetFeedById ({id})", ex, nameof(RssFeedsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load RSS feed.", StatusCode = 500 });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateFeed([FromBody] CreateRssFeedRequest request)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Validation failed.";
                return BadRequest(new ApiResponse<string> { Success = false, Message = firstError, StatusCode = 400 });
            }

            try
            {
                var user = GetCurrentUser();
                var result = await _rssFeedService.CreateFeedAsync(request, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { newFeedId = result.NewFeedId },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in RssFeedsController.CreateFeed", ex, nameof(RssFeedsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to create RSS feed.", StatusCode = 500 });
            }
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateFeed(long id, [FromBody] UpdateRssFeedRequest request)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Validation failed.";
                return BadRequest(new ApiResponse<string> { Success = false, Message = firstError, StatusCode = 400 });
            }

            try
            {
                var user = GetCurrentUser();
                var result = await _rssFeedService.UpdateFeedAsync(id, request, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { feedId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in RssFeedsController.UpdateFeed ({id})", ex, nameof(RssFeedsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to update RSS feed.", StatusCode = 500 });
            }
        }

        [HttpDelete("{id:long}")]
        public IActionResult DeleteFeed(long id)
        {
            try
            {
                var user = GetCurrentUser();
                var result = _rssFeedService.DeleteFeed(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { feedId = id },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in RssFeedsController.DeleteFeed ({id})", ex, nameof(RssFeedsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to delete RSS feed.", StatusCode = 500 });
            }
        }

        [HttpPatch("{id:long}/toggle-status")]
        public IActionResult ToggleStatus(long id)
        {
            try
            {
                var user = GetCurrentUser();
                var result = _rssFeedService.ToggleStatus(id, user);
                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = result.Message,
                    Data = new { feedId = id, isActive = result.IsActive },
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in RssFeedsController.ToggleStatus ({id})", ex, nameof(RssFeedsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to toggle feed status.", StatusCode = 500 });
            }
        }

        [HttpPost("{id:long}/fetch-now")]
        public async Task<IActionResult> FetchNow(long id)
        {
            try
            {
                var user = GetCurrentUser();
                var result = await _rssFeedService.FetchFeedNowAsync(id, user);
                if (!result.IsSuccess)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = result.ErrorMessage ?? "Fetch failed.", StatusCode = 400 });
                }

                return Ok(new ApiResponse<RssFetchResultDto>
                {
                    Success = true,
                    Message = $"Feed fetched successfully! {result.ItemsFetched} items retrieved ({result.NewItemsAdded} new, {result.DuplicateCount} duplicates).",
                    Data = result,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in RssFeedsController.FetchNow ({id})", ex, nameof(RssFeedsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to fetch RSS feed.", StatusCode = 500 });
            }
        }

        [HttpGet("articles")]
        public IActionResult GetAllArticles([FromQuery] long? feedId, [FromQuery] string? search, [FromQuery] string? status, [FromQuery] int top = 50)
        {
            try
            {
                var articles = _rssFeedService.GetAllArticles(feedId, search, status, top);
                return Ok(new ApiResponse<List<RssArticleDto>>
                {
                    Success = true,
                    Message = "RSS Articles retrieved successfully.",
                    Data = articles,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in RssFeedsController.GetAllArticles", ex, nameof(RssFeedsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load RSS articles.", StatusCode = 500 });
            }
        }

        [HttpGet("articles/{id:long}")]
        public IActionResult GetArticleById(long id)
        {
            try
            {
                var article = _rssFeedService.GetArticleById(id);
                if (article == null)
                {
                    return NotFound(new ApiResponse<string> { Success = false, Message = $"Article ID {id} not found.", StatusCode = 404 });
                }

                return Ok(new ApiResponse<RssArticleDto>
                {
                    Success = true,
                    Message = "Article retrieved successfully.",
                    Data = article,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in RssFeedsController.GetArticleById ({id})", ex, nameof(RssFeedsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load article.", StatusCode = 500 });
            }
        }

        [HttpPost("articles/import-draft")]
        public async Task<IActionResult> ImportDraft([FromBody] ImportRssDraftRequest request)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Validation failed.";
                return BadRequest(new ApiResponse<string> { Success = false, Message = firstError, StatusCode = 400 });
            }

            try
            {
                var ip = GetClientIpAddress();
                var user = GetCurrentUser();
                var response = await _rssFeedService.ImportArticleAsDraftAsync(request, ip, user);

                if (!response.Success)
                {
                    return BadRequest(new ApiResponse<string> { Success = false, Message = response.Message, StatusCode = 400 });
                }

                return Ok(new ApiResponse<ImportRssDraftResponse>
                {
                    Success = true,
                    Message = response.Message,
                    Data = response,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in RssFeedsController.ImportDraft ({request.ArticleId})", ex, nameof(RssFeedsController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to import article as draft.", StatusCode = 500 });
            }
        }
    }
}
