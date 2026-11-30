using System;
using System.Collections.Generic;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class PageService : IPageService
    {
        private readonly IPageDal _pageDal;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public PageService(IPageDal pageDal, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _pageDal = pageDal;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        public List<PageListItemDto> GetAllPages(string? searchText, string? language, string? status)
            => _pageDal.GetAllPages(searchText, language, status);

        public PageDetailDto? GetPageById(long pageId) => _pageDal.GetPageById(pageId);

        public (bool Success, string Message, long? NewPageId) CreatePage(CreatePageRequest request, string ipAddress, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2)
                return (false, "Page title must be at least 2 characters.", null);

            if (string.IsNullOrWhiteSpace(request.Summary))
                return (false, "Page summary is required.", null);

            if (string.IsNullOrWhiteSpace(request.Content))
                return (false, "Page content is required.", null);

            try
            {
                if (!string.IsNullOrWhiteSpace(request.CoverImage))
                {
                    request.CoverImage = _imageStorageService.SaveBase64Image(request.CoverImage, "pages") ?? request.CoverImage;
                }

                var newId = _pageDal.CreatePage(request, ipAddress, createdBy);
                _logger.LogInformation($"Page '{request.Title}' (ID: {newId}) created by {createdBy}.", nameof(PageService));
                return (true, "Page created successfully.", newId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating page '{request.Title}'", ex, nameof(PageService));
                return (false, "Failed to create page. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdatePage(long pageId, UpdatePageRequest request, string ipAddress, string updatedBy)
        {
            if (pageId <= 0) return (false, "Invalid Page ID.");

            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2)
                return (false, "Page title must be at least 2 characters.");

            if (string.IsNullOrWhiteSpace(request.Summary))
                return (false, "Page summary is required.");

            if (string.IsNullOrWhiteSpace(request.Content))
                return (false, "Page content is required.");

            try
            {
                if (!string.IsNullOrWhiteSpace(request.CoverImage))
                {
                    request.CoverImage = _imageStorageService.SaveBase64Image(request.CoverImage, "pages") ?? request.CoverImage;
                }

                var ok = _pageDal.UpdatePage(pageId, request, ipAddress, updatedBy);
                if (ok)
                {
                    _logger.LogInformation($"Page ID {pageId} updated by {updatedBy}.", nameof(PageService));
                    return (true, "Page updated successfully.");
                }
                return (false, "Page not found or no changes made.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating page ID {pageId}", ex, nameof(PageService));
                return (false, "Failed to update page. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeletePage(long pageId, string deletedBy)
        {
            if (pageId <= 0) return (false, "Invalid Page ID.");
            try
            {
                var ok = _pageDal.DeletePage(pageId, deletedBy);
                if (ok) return (true, "Page deleted successfully.");
                return (false, "Page not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting page ID {pageId}", ex, nameof(PageService));
                return (false, "Failed to delete page.");
            }
        }

        public (bool Success, string Message, bool IsActive, string Status) ToggleStatus(long pageId, string updatedBy)
        {
            if (pageId <= 0) return (false, "Invalid Page ID.", false, "Unknown");
            try
            {
                var res = _pageDal.ToggleStatus(pageId, updatedBy);
                if (res.Success) return (true, "Page status toggled.", res.IsActive, res.Status);
                return (false, "Page not found.", false, "Unknown");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling status for page ID {pageId}", ex, nameof(PageService));
                return (false, "Failed to toggle status.", false, "Unknown");
            }
        }

        public (bool Success, string Message, bool Featured) ToggleFeatured(long pageId, string updatedBy)
        {
            if (pageId <= 0) return (false, "Invalid Page ID.", false);
            try
            {
                var res = _pageDal.ToggleFeatured(pageId, updatedBy);
                if (res.Success) return (true, "Page featured state toggled.", res.Featured);
                return (false, "Page not found.", false);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling featured for page ID {pageId}", ex, nameof(PageService));
                return (false, "Failed to toggle featured status.", false);
            }
        }
    }
}
