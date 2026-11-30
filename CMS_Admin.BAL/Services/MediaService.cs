using System;
using System.Collections.Generic;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class MediaService : IMediaService
    {
        private readonly IMediaDal _mediaDal;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public MediaService(IMediaDal mediaDal, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _mediaDal = mediaDal;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        public List<MediaCategoryDto> GetAllCategories() => _mediaDal.GetAllCategories();

        public List<MediaListItemDto> GetAllMedia(string? searchText, string? fileType, string? category, string? status)
            => _mediaDal.GetAllMedia(searchText, fileType, category, status);

        public MediaDetailDto? GetMediaById(long mediaId) => _mediaDal.GetMediaById(mediaId);

        public (bool Success, string Message, long? NewMediaId) CreateMedia(CreateMediaRequest request, string ipAddress, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.FileName))
                return (false, "File name is required.", null);

            if (string.IsNullOrWhiteSpace(request.FileUrl))
                return (false, "File URL or content is required.", null);

            try
            {
                if (request.FileUrl.StartsWith("data:"))
                {
                    request.FileUrl = _imageStorageService.SaveBase64Image(request.FileUrl, "media") ?? request.FileUrl;
                }

                if (!string.IsNullOrWhiteSpace(request.FileUrl) && !request.FileUrl.StartsWith("data:"))
                {
                    request.Thumbnail = request.FileUrl;
                }
                else if (!string.IsNullOrWhiteSpace(request.Thumbnail) && request.Thumbnail.StartsWith("data:"))
                {
                    request.Thumbnail = _imageStorageService.SaveBase64Image(request.Thumbnail, "media") ?? request.FileUrl;
                }

                var newId = _mediaDal.CreateMedia(request, ipAddress, createdBy);
                _logger.LogInformation($"Media '{request.FileName}' (ID: {newId}) created by {createdBy}.", nameof(MediaService));
                return (true, "Media uploaded successfully.", newId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating media '{request.FileName}'", ex, nameof(MediaService));
                return (false, "Failed to upload media. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdateMedia(long mediaId, UpdateMediaRequest request, string ipAddress, string updatedBy)
        {
            if (mediaId <= 0) return (false, "Invalid Media ID.");

            if (string.IsNullOrWhiteSpace(request.FileName))
                return (false, "File name is required.");

            try
            {
                if (!string.IsNullOrWhiteSpace(request.FileUrl) && request.FileUrl.StartsWith("data:"))
                {
                    request.FileUrl = _imageStorageService.SaveBase64Image(request.FileUrl, "media") ?? request.FileUrl;
                }

                if (!string.IsNullOrWhiteSpace(request.FileUrl) && !request.FileUrl.StartsWith("data:"))
                {
                    request.Thumbnail = request.FileUrl;
                }
                else if (!string.IsNullOrWhiteSpace(request.Thumbnail) && request.Thumbnail.StartsWith("data:"))
                {
                    request.Thumbnail = _imageStorageService.SaveBase64Image(request.Thumbnail, "media") ?? request.Thumbnail;
                }

                var ok = _mediaDal.UpdateMedia(mediaId, request, ipAddress, updatedBy);
                if (ok)
                {
                    _logger.LogInformation($"Media ID {mediaId} updated by {updatedBy}.", nameof(MediaService));
                    return (true, "Media updated successfully.");
                }
                return (false, "Media not found or no changes made.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating media ID {mediaId}", ex, nameof(MediaService));
                return (false, "Failed to update media. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeleteMedia(long mediaId, string deletedBy)
        {
            if (mediaId <= 0) return (false, "Invalid Media ID.");
            try
            {
                var ok = _mediaDal.DeleteMedia(mediaId, deletedBy);
                if (ok) return (true, "Media deleted successfully.");
                return (false, "Media not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting media ID {mediaId}", ex, nameof(MediaService));
                return (false, "Failed to delete media.");
            }
        }

        public (bool Success, string Message, bool IsActive, string Status) ToggleStatus(long mediaId, string updatedBy)
        {
            if (mediaId <= 0) return (false, "Invalid Media ID.", false, "Unknown");
            try
            {
                var res = _mediaDal.ToggleStatus(mediaId, updatedBy);
                if (res.Success) return (true, "Media status toggled.", res.IsActive, res.Status);
                return (false, "Media not found.", false, "Unknown");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling status for media ID {mediaId}", ex, nameof(MediaService));
                return (false, "Failed to toggle status.", false, "Unknown");
            }
        }
    }
}
