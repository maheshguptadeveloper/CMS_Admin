using System.Collections.Generic;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph
{
    public interface ICompatibilityDal
    {
        List<CompatibilityConnectionTypeDto> GetConnectionTypes();
        List<CustomerOwnedProductDto> GetOwnedProducts(long customerId);
        long RegisterOwnedProduct(long customerId, RegisterOwnedProductRequest request);
        bool DeleteOwnedProduct(long ownedProductId, long customerId);
        void SaveHistory(long? customerId, long? ownedProductId, long? productAId, long productBId, string productAName, string productBName, string? connectionType, string status, string summary);
        List<CompatibilityHistoryDto> GetHistory(long customerId);
        List<CompatibleProductRecommendationDto> FindVerifiedCompatible(long productId);
    }
}
