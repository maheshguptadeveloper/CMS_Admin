using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class EnquiryService : IEnquiryService
    {
        private readonly IEnquiryDal _enquiryDal;
        private readonly IFileLoggerService _logger;

        public EnquiryService(IEnquiryDal enquiryDal, IFileLoggerService logger)
        {
            _enquiryDal = enquiryDal;
            _logger = logger;
        }

        public List<EnquiryListItemDto> GetAllEnquiries(string? searchText, string? enquiryType, string? status)
        {
            return _enquiryDal.GetAllEnquiries(searchText, enquiryType, status);
        }

        public EnquiryDetailDto? GetEnquiryById(long enquiryId)
        {
            return _enquiryDal.GetEnquiryById(enquiryId);
        }

        public (bool Success, string Message, long? NewEnquiryId) CreateEnquiry(CreateEnquiryRequest request, string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(request.FullName) || request.FullName.Trim().Length < 2)
                return (false, "Full Name is required.", null);

            if (string.IsNullOrWhiteSpace(request.Email))
                return (false, "Email address is required.", null);

            if (string.IsNullOrWhiteSpace(request.Subject) || request.Subject.Trim().Length < 3)
                return (false, "Subject must be at least 3 characters.", null);

            if (string.IsNullOrWhiteSpace(request.Message))
                return (false, "Message is required.", null);

            try
            {
                var newEnquiryId = _enquiryDal.CreateEnquiry(request, ipAddress);
                _logger.LogInformation($"Contact enquiry from '{request.FullName}' (ID: {newEnquiryId}) submitted successfully.", nameof(EnquiryService));
                return (true, "Enquiry submitted successfully.", newEnquiryId);
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error creating contact enquiry from '{request.FullName}'", ex, nameof(EnquiryService));
                return (false, ex.Message, null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error creating contact enquiry from '{request.FullName}'", ex, nameof(EnquiryService));
                return (false, "Failed to submit enquiry. Please check server logs.", null);
            }
        }

        public (bool Success, string Message) UpdateEnquiryStatus(long enquiryId, UpdateEnquiryStatusRequest request, string ipAddress, string repliedBy)
        {
            if (enquiryId <= 0)
                return (false, "Invalid Enquiry ID.");

            if (string.IsNullOrWhiteSpace(request.Status))
                return (false, "Status is required.");

            try
            {
                var success = _enquiryDal.UpdateEnquiryStatus(enquiryId, request, ipAddress, repliedBy);
                if (success)
                {
                    _logger.LogInformation($"Enquiry ID {enquiryId} updated to status '{request.Status}' by {repliedBy}.", nameof(EnquiryService));
                    return (true, "Enquiry status updated successfully.");
                }

                return (false, "Enquiry not found or no changes made.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error updating enquiry ID {enquiryId}", ex, nameof(EnquiryService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error updating enquiry ID {enquiryId}", ex, nameof(EnquiryService));
                return (false, "Failed to update enquiry. Please check server logs.");
            }
        }

        public (bool Success, string Message) DeleteEnquiry(long enquiryId, string deletedBy)
        {
            if (enquiryId <= 0)
                return (false, "Invalid Enquiry ID.");

            try
            {
                var success = _enquiryDal.DeleteEnquiry(enquiryId, deletedBy);
                if (success)
                {
                    _logger.LogInformation($"Enquiry ID {enquiryId} deleted successfully by {deletedBy}.", nameof(EnquiryService));
                    return (true, "Enquiry deleted successfully.");
                }

                return (false, "Enquiry not found or already deleted.");
            }
            catch (SqlException ex)
            {
                _logger.LogError($"SQL error deleting enquiry ID {enquiryId}", ex, nameof(EnquiryService));
                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error deleting enquiry ID {enquiryId}", ex, nameof(EnquiryService));
                return (false, "Failed to delete enquiry. Please check server logs.");
            }
        }
    }
}
