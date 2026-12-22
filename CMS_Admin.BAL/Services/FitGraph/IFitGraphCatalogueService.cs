using System.Collections.Generic;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph
{
    public interface IFitGraphCatalogueService
    {
        List<FitCategoryDto> GetCategories();
        List<FitBrandDto> GetBrands();
        FitProductSearchResultDto SearchProducts(FitProductSearchQuery query);
        FitProductDetailDto? GetProductById(long productId);
        FitStorefrontConfigDto GetStorefrontConfig();
        FitCatalogueFiltersDto GetFilters(int? categoryId);
        FitCompatibilityResultDto CheckCompatibility(long productId, long targetProductId);
        FitProductAlternativesDto GetAlternatives(long productId);
        FitProductReviewSummaryDto GetReviews(long productId);
        long AddReview(long productId, long customerId, string reviewerName, CreateProductReviewRequest request);
        List<FitProductQuestionDto> GetQuestions(long productId);
        long AddQuestion(long productId, long? customerId, string askerName, string questionText);
        ProductAskAIResponse AskAboutProduct(long productId, string question);
        FitCompareResponseDto CompareProducts(FitCompareRequest request);
        ProductAskAIResponse AskAboutComparison(FitCompareAskRequest request);
        StorefrontOffersDto GetPublicOffers();
        ValidateCouponResponseDto ValidateCoupon(string code, decimal orderAmount);
    }
}
