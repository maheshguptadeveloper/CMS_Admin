using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class BannerService : IBannerService
    {
        private readonly IBannerDal _bannerDal;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public BannerService(IBannerDal bannerDal, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _bannerDal = bannerDal;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        public List<BannerListItemDto> GetAllBanners(string? searchText, string? status)
        {
            return _bannerDal.GetAllBanners(searchText, status);
        }

        public BannerDetailDto? GetBannerById(long bannerId)
        {
            return _bannerDal.GetBannerById(bannerId);
        }

        public (bool Success, string Message, long? NewBannerId) CreateBanner(CreateBannerRequest request, string ipAddress, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2 || request.Title.Trim().Length > 200)
                return (false, "Banner title must be between 2 and 200 characters long.", null);

            if (string.IsNullOrWhiteSpace(request.Image))
                return (false, "Banner image is required.", null);

            if (request.StartDate.HasValue && request.EndDate.HasValue && request.StartDate.Value > request.EndDate.Value)
                return (false, "Start date cannot be after end date.", null);

            try
            {
                // Save base64 image if uploaded directly as data URI
                request.Image = _imageStorageService.SaveBase64Image(request.Image, "banners") ?? request.Image;

                var newBannerId = _bannerDal.CreateBanner(request, ipAddress, createdBy);
                _logger.LogInformation($"Banner '{request.Title}' (ID: {newBannerId}) created successfully by {createdBy}.", nameof(BannerService));
                return (true, "Banner created successfully.", newBannerId);
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error creating banner '{request.Title}'", ex, nameof(BannerService));
                return (false, ex.Message, null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error creating banner '{request.Title}'", ex, nameof(BannerService));
                return (false, "Failed to create banner. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdateBanner(long bannerId, UpdateBannerRequest request, string ipAddress, string updatedBy)
        {
            if (bannerId <= 0)
                return (false, "Invalid Banner ID.");

            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2 || request.Title.Trim().Length > 200)
                return (false, "Banner title must be between 2 and 200 characters long.");

            if (request.StartDate.HasValue && request.EndDate.HasValue && request.StartDate.Value > request.EndDate.Value)
                return (false, "Start date cannot be after end date.");

            try
            {
                if (!string.IsNullOrWhiteSpace(request.Image))
                {
                    request.Image = _imageStorageService.SaveBase64Image(request.Image, "banners") ?? request.Image;
                }

                var success = _bannerDal.UpdateBanner(bannerId, request, ipAddress, updatedBy);
                if (success)
                {
                    _logger.LogInformation($"Banner ID {bannerId} ('{request.Title}') updated successfully by {updatedBy}.", nameof(BannerService));
                    return (true, "Banner updated successfully.");
                }

                return (false, "Banner not found or no changes made.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error updating banner ID {bannerId}", ex, nameof(BannerService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error updating banner ID {bannerId}", ex, nameof(BannerService));
                return (false, "Failed to update banner. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeleteBanner(long bannerId, string deletedBy)
        {
            if (bannerId <= 0)
                return (false, "Invalid Banner ID.");

            try
            {
                var success = _bannerDal.DeleteBanner(bannerId, deletedBy);
                if (success)
                {
                    _logger.LogInformation($"Banner ID {bannerId} deleted successfully by {deletedBy}.", nameof(BannerService));
                    return (true, "Banner deleted successfully.");
                }

                return (false, "Banner not found or already deleted.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error deleting banner ID {bannerId}", ex, nameof(BannerService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error deleting banner ID {bannerId}", ex, nameof(BannerService));
                return (false, "Failed to delete banner. Please check server logs.");
            }
        }

        public (bool Success, string Message, bool? NewStatus) ToggleBannerStatus(long bannerId, string updatedBy)
        {
            if (bannerId <= 0)
                return (false, "Invalid Banner ID.", null);

            try
            {
                var newStatus = _bannerDal.ToggleBannerStatus(bannerId, updatedBy);
                if (newStatus.HasValue)
                {
                    _logger.LogInformation($"Banner ID {bannerId} status changed to {(newStatus.Value ? "Active" : "Inactive")} by {updatedBy}.", nameof(BannerService));
                    return (true, $"Banner is now {(newStatus.Value ? "Active" : "Inactive")}.", newStatus);
                }

                return (false, "Banner not found.", null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling status for banner ID {bannerId}", ex, nameof(BannerService));
                return (false, "Failed to toggle banner status.", null);
            }
        }
    }
}
