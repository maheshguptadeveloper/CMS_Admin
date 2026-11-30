using System;
using System.Collections.Generic;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class AlbumService : IAlbumService
    {
        private readonly IAlbumDal _albumDal;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public AlbumService(IAlbumDal albumDal, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _albumDal = albumDal;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        public List<AlbumListItemDto> GetAllAlbums(string? searchText, string? language, string? status)
            => _albumDal.GetAllAlbums(searchText, language, status);

        public AlbumDetailDto? GetAlbumById(long albumId) => _albumDal.GetAlbumById(albumId);

        public (bool Success, string Message, long? NewAlbumId) CreateAlbum(CreateAlbumRequest request, string ipAddress, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2)
                return (false, "Album title must be at least 2 characters.", null);

            try
            {
                if (!string.IsNullOrWhiteSpace(request.CoverImage))
                {
                    request.CoverImage = _imageStorageService.SaveBase64Image(request.CoverImage, "albums") ?? request.CoverImage;
                }

                var newId = _albumDal.CreateAlbum(request, ipAddress, createdBy);
                _logger.LogInformation($"Album '{request.Title}' (ID: {newId}) created by {createdBy}.", nameof(AlbumService));
                return (true, "Album created successfully.", newId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating album '{request.Title}'", ex, nameof(AlbumService));
                return (false, "Failed to create album. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdateAlbum(long albumId, UpdateAlbumRequest request, string ipAddress, string updatedBy)
        {
            if (albumId <= 0) return (false, "Invalid Album ID.");

            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2)
                return (false, "Album title must be at least 2 characters.");

            try
            {
                if (!string.IsNullOrWhiteSpace(request.CoverImage))
                {
                    request.CoverImage = _imageStorageService.SaveBase64Image(request.CoverImage, "albums") ?? request.CoverImage;
                }

                var ok = _albumDal.UpdateAlbum(albumId, request, ipAddress, updatedBy);
                if (ok)
                {
                    _logger.LogInformation($"Album ID {albumId} updated by {updatedBy}.", nameof(AlbumService));
                    return (true, "Album updated successfully.");
                }
                return (false, "Album not found or no changes made.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating album ID {albumId}", ex, nameof(AlbumService));
                return (false, "Failed to update album. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeleteAlbum(long albumId, string deletedBy)
        {
            if (albumId <= 0) return (false, "Invalid Album ID.");
            try
            {
                var ok = _albumDal.DeleteAlbum(albumId, deletedBy);
                if (ok) return (true, "Album deleted successfully.");
                return (false, "Album not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting album ID {albumId}", ex, nameof(AlbumService));
                return (false, "Failed to delete album.");
            }
        }

        public (bool Success, string Message, bool IsActive, string Status) ToggleStatus(long albumId, string updatedBy)
        {
            if (albumId <= 0) return (false, "Invalid Album ID.", false, "Unknown");
            try
            {
                var res = _albumDal.ToggleStatus(albumId, updatedBy);
                if (res.Success) return (true, "Album status toggled.", res.IsActive, res.Status);
                return (false, "Album not found.", false, "Unknown");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling status for album ID {albumId}", ex, nameof(AlbumService));
                return (false, "Failed to toggle status.", false, "Unknown");
            }
        }

        public (bool Success, string Message, bool Featured) ToggleFeatured(long albumId, string updatedBy)
        {
            if (albumId <= 0) return (false, "Invalid Album ID.", false);
            try
            {
                var res = _albumDal.ToggleFeatured(albumId, updatedBy);
                if (res.Success) return (true, "Album featured state toggled.", res.Featured);
                return (false, "Album not found.", false);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling featured for album ID {albumId}", ex, nameof(AlbumService));
                return (false, "Failed to toggle featured status.", false);
            }
        }
    }
}
