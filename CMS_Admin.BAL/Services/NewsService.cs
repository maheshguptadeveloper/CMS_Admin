using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class NewsService : INewsService
    {
        private readonly INewsDal _newsDal;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public NewsService(INewsDal newsDal, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _newsDal = newsDal;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        public List<NewsCategoryDto> GetAllCategories() => _newsDal.GetAllCategories();

        public List<NewsListItemDto> GetAllNews(string? searchText, string? category, string? language, string? status)
            => _newsDal.GetAllNews(searchText, category, language, status);

        public NewsDetailDto? GetNewsById(long newsId) => _newsDal.GetNewsById(newsId);

        public (bool Success, string Message, long? NewNewsId) CreateNews(CreateNewsRequest request, string ipAddress, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2)
                return (false, "News title must be at least 2 characters.", null);

            if (string.IsNullOrWhiteSpace(request.Summary))
                return (false, "News summary is required.", null);

            if (string.IsNullOrWhiteSpace(request.Content))
                return (false, "News content is required.", null);

            if (request.CategoryId <= 0)
                return (false, "Please select a category.", null);

            try
            {
                if (!string.IsNullOrWhiteSpace(request.Image))
                {
                    request.Image = _imageStorageService.SaveBase64Image(request.Image, "news") ?? request.Image;
                }

                var newId = _newsDal.CreateNews(request, ipAddress, createdBy);
                _logger.LogInformation($"News '{request.Title}' (ID: {newId}) created by {createdBy}.", nameof(NewsService));
                return (true, "News created successfully.", newId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating news '{request.Title}'", ex, nameof(NewsService));
                return (false, "Failed to create news. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdateNews(long newsId, UpdateNewsRequest request, string ipAddress, string updatedBy)
        {
            if (newsId <= 0) return (false, "Invalid News ID.");

            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2)
                return (false, "News title must be at least 2 characters.");

            if (string.IsNullOrWhiteSpace(request.Summary))
                return (false, "News summary is required.");

            if (string.IsNullOrWhiteSpace(request.Content))
                return (false, "News content is required.");

            try
            {
                if (!string.IsNullOrWhiteSpace(request.Image))
                {
                    request.Image = _imageStorageService.SaveBase64Image(request.Image, "news") ?? request.Image;
                }

                var ok = _newsDal.UpdateNews(newsId, request, ipAddress, updatedBy);
                if (ok)
                {
                    _logger.LogInformation($"News ID {newsId} updated by {updatedBy}.", nameof(NewsService));
                    return (true, "News updated successfully.");
                }
                return (false, "News not found or no changes made.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating news ID {newsId}", ex, nameof(NewsService));
                return (false, "Failed to update news. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeleteNews(long newsId, string deletedBy)
        {
            if (newsId <= 0) return (false, "Invalid News ID.");
            try
            {
                var ok = _newsDal.DeleteNews(newsId, deletedBy);
                if (ok) return (true, "News deleted successfully.");
                return (false, "News not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting news ID {newsId}", ex, nameof(NewsService));
                return (false, "Failed to delete news.");
            }
        }

        public (bool Success, string Message, bool IsActive, string Status) ToggleStatus(long newsId, string updatedBy)
        {
            if (newsId <= 0) return (false, "Invalid News ID.", false, "Unknown");
            try
            {
                var res = _newsDal.ToggleStatus(newsId, updatedBy);
                if (res.Success) return (true, "News status toggled.", res.IsActive, res.Status);
                return (false, "News not found.", false, "Unknown");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling status for news ID {newsId}", ex, nameof(NewsService));
                return (false, "Failed to toggle status.", false, "Unknown");
            }
        }

        public (bool Success, string Message, bool Featured) ToggleFeatured(long newsId, string updatedBy)
        {
            if (newsId <= 0) return (false, "Invalid News ID.", false);
            try
            {
                var res = _newsDal.ToggleFeatured(newsId, updatedBy);
                if (res.Success) return (true, "News featured state toggled.", res.Featured);
                return (false, "News not found.", false);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling featured for news ID {newsId}", ex, nameof(NewsService));
                return (false, "Failed to toggle featured status.", false);
            }
        }

        public List<NewsToolResultDto> GetLatestNewsForTool(int count)
        {
            int safeCount = count <= 0 ? 5 : Math.Clamp(count, 1, 10);
            try
            {
                var allNews = _newsDal.GetAllNews(null, null, null, "Published");
                if (allNews == null || allNews.Count == 0)
                {
                    return new List<NewsToolResultDto>();
                }

                return allNews
                    .Where(n => n.IsActive && string.Equals(n.Status, "Published", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(n => n.LastUpdated ?? n.DateCreated)
                    .ThenByDescending(n => n.NewsId)
                    .Take(safeCount)
                    .Select(n => new NewsToolResultDto
                    {
                        Id = n.NewsId,
                        Title = n.Title ?? string.Empty,
                        Description = !string.IsNullOrWhiteSpace(n.Summary) ? n.Summary : (!string.IsNullOrWhiteSpace(n.Content) ? n.Content : string.Empty),
                        Date = n.PublishDate.ToString("dd MMMM yyyy"),
                        Source = !string.IsNullOrWhiteSpace(n.Author) ? n.Author : (!string.IsNullOrWhiteSpace(n.Category) ? n.Category : "Anand Nagar City"),
                        IsPublished = true
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving latest news for AI tool calling (count={count})", ex, nameof(NewsService));
                throw;
            }
        }
    }
}
