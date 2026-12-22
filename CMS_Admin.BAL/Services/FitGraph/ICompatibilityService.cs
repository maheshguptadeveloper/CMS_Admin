using System.Collections.Generic;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph
{
    public interface ICompatibilityService
    {
        List<CompatibilityConnectionTypeDto> GetConnectionTypes();
        List<CustomerOwnedProductDto> GetOwnedProducts(long customerId);
        long RegisterOwnedProduct(long customerId, RegisterOwnedProductRequest request);
        bool DeleteOwnedProduct(long ownedProductId, long customerId);
        CompatibilityCheckResponseDto EvaluateCompatibility(CompatibilityCheckRequest request, long? customerId);
        ProductAskAIResponse AskAboutCompatibility(CompatibilityAskRequest request);
        List<CompatibleProductRecommendationDto> FindVerifiedCompatible(long productId);
        List<CompatibilityHistoryDto> GetHistory(long customerId);
    }
}
