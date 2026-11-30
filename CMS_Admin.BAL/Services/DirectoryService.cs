using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class DirectoryService : IDirectoryService
    {
        private readonly IDirectoryDal _directoryDal;
        private readonly IImageStorageService _imageStorageService;
        private readonly IFileLoggerService _logger;

        public DirectoryService(IDirectoryDal directoryDal, IImageStorageService imageStorageService, IFileLoggerService logger)
        {
            _directoryDal = directoryDal;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        public List<DirectoryListItemDto> GetAllDirectories(string? searchText, int? categoryId, string? status)
        {
            return _directoryDal.GetAllDirectories(searchText, categoryId, status);
        }

        public DirectoryDetailDto? GetDirectoryById(long businessId)
        {
            return _directoryDal.GetDirectoryById(businessId);
        }

        public (bool Success, string Message, long? NewBusinessId) CreateDirectory(CreateDirectoryRequest request, string ipAddress, string createdBy)
        {
            if (string.IsNullOrWhiteSpace(request.BusinessName) || request.BusinessName.Trim().Length < 2)
                return (false, "Business Name must be at least 2 characters.", null);

            if (request.CategoryId <= 0)
                return (false, "Valid Category is required.", null);

            if (string.IsNullOrWhiteSpace(request.Phone))
                return (false, "Phone number is required.", null);

            if (string.IsNullOrWhiteSpace(request.Address))
                return (false, "Address is required.", null);

            try
            {
                if (!string.IsNullOrWhiteSpace(request.LogoUrl))
                {
                    request.LogoUrl = _imageStorageService.SaveBase64Image(request.LogoUrl, "directory") ?? request.LogoUrl;
                }
                if (!string.IsNullOrWhiteSpace(request.BannerUrl))
                {
                    request.BannerUrl = _imageStorageService.SaveBase64Image(request.BannerUrl, "directory") ?? request.BannerUrl;
                }

                var newBusinessId = _directoryDal.CreateDirectory(request, ipAddress, createdBy);
                _logger.LogInformation($"Business '{request.BusinessName}' (ID: {newBusinessId}) created successfully by {createdBy}.", nameof(DirectoryService));
                return (true, "Business listing created successfully.", newBusinessId);
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error creating business '{request.BusinessName}'", ex, nameof(DirectoryService));
                return (false, ex.Message, null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error creating business '{request.BusinessName}'", ex, nameof(DirectoryService));
                return (false, "Failed to create business listing. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdateDirectory(long businessId, UpdateDirectoryRequest request, string ipAddress, string updatedBy)
        {
            if (businessId <= 0)
                return (false, "Invalid Business ID.");

            if (string.IsNullOrWhiteSpace(request.BusinessName) || request.BusinessName.Trim().Length < 2)
                return (false, "Business Name must be at least 2 characters.");

            if (request.CategoryId <= 0)
                return (false, "Valid Category is required.");

            if (string.IsNullOrWhiteSpace(request.Phone))
                return (false, "Phone number is required.");

            if (string.IsNullOrWhiteSpace(request.Address))
                return (false, "Address is required.");

            try
            {
                if (!string.IsNullOrWhiteSpace(request.LogoUrl))
                {
                    request.LogoUrl = _imageStorageService.SaveBase64Image(request.LogoUrl, "directory") ?? request.LogoUrl;
                }
                if (!string.IsNullOrWhiteSpace(request.BannerUrl))
                {
                    request.BannerUrl = _imageStorageService.SaveBase64Image(request.BannerUrl, "directory") ?? request.BannerUrl;
                }

                var success = _directoryDal.UpdateDirectory(businessId, request, ipAddress, updatedBy);
                if (success)
                {
                    _logger.LogInformation($"Business ID {businessId} ('{request.BusinessName}') updated successfully by {updatedBy}.", nameof(DirectoryService));
                    return (true, "Business listing updated successfully.");
                }

                return (false, "Business listing not found or no changes made.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error updating business ID {businessId}", ex, nameof(DirectoryService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error updating business ID {businessId}", ex, nameof(DirectoryService));
                return (false, "Failed to update business listing. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeleteDirectory(long businessId, string deletedBy)
        {
            if (businessId <= 0)
                return (false, "Invalid Business ID.");

            try
            {
                var success = _directoryDal.DeleteDirectory(businessId, deletedBy);
                if (success)
                {
                    _logger.LogInformation($"Business ID {businessId} deleted successfully by {deletedBy}.", nameof(DirectoryService));
                    return (true, "Business listing deleted successfully.");
                }

                return (false, "Business listing not found or already deleted.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error deleting business ID {businessId}", ex, nameof(DirectoryService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error deleting business ID {businessId}", ex, nameof(DirectoryService));
                return (false, "Failed to delete business listing. Please check server logs.");
            }
        }

        public (bool Success, string Message, bool? NewStatus) ToggleDirectoryStatus(long businessId, string updatedBy)
        {
            if (businessId <= 0)
                return (false, "Invalid Business ID.", null);

            try
            {
                var newStatus = _directoryDal.ToggleDirectoryStatus(businessId, updatedBy);
                if (newStatus.HasValue)
                {
                    _logger.LogInformation($"Business ID {businessId} status changed to {(newStatus.Value ? "Active" : "Inactive")} by {updatedBy}.", nameof(DirectoryService));
                    return (true, $"Business is now {(newStatus.Value ? "Active" : "Inactive")}.", newStatus);
                }

                return (false, "Business not found.", null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error toggling status for business ID {businessId}", ex, nameof(DirectoryService));
                return (false, "Failed to toggle status.", null);
            }
        }
    }
}
