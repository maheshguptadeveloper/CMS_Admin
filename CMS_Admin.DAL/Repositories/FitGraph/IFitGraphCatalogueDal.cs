using System.Collections.Generic;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.DAL.Repositories.FitGraph
{
    public interface IFitGraphCatalogueDal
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
        List<FitProductDetailDto> GetProductsForComparison(List<long> productIds);
        List<FitProductListItemDto> GetCompareAlternatives(List<long> productIds);
        StorefrontOffersDto GetPublicOffers();
        ValidateCouponResponseDto ValidateCoupon(string code, decimal orderAmount);
    }
}
