using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IEnquiryDal
    {
        List<EnquiryListItemDto> GetAllEnquiries(string? searchText, string? enquiryType, string? status);
        EnquiryDetailDto? GetEnquiryById(long enquiryId);
        long CreateEnquiry(CreateEnquiryRequest request, string ipAddress);
        bool UpdateEnquiryStatus(long enquiryId, UpdateEnquiryStatusRequest request, string ipAddress, string repliedBy);
        bool DeleteEnquiry(long enquiryId, string deletedBy);
    }
}
