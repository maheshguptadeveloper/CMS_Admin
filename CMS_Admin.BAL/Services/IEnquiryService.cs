using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IEnquiryService
    {
        List<EnquiryListItemDto> GetAllEnquiries(string? searchText, string? enquiryType, string? status);
        EnquiryDetailDto? GetEnquiryById(long enquiryId);
        (bool Success, string Message, long? NewEnquiryId) CreateEnquiry(CreateEnquiryRequest request, string ipAddress);
        (bool Success, string Message) UpdateEnquiryStatus(long enquiryId, UpdateEnquiryStatusRequest request, string ipAddress, string repliedBy);
        (bool Success, string Message) DeleteEnquiry(long enquiryId, string deletedBy);
    }
}
