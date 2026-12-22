using System.Collections.Generic;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph
{
    public class FitGraphCatalogueService : IFitGraphCatalogueService
    {
        private readonly IFitGraphCatalogueDal _dal;

        public FitGraphCatalogueService(IFitGraphCatalogueDal dal)
        {
            _dal = dal;
        }

        public List<FitCategoryDto> GetCategories() => _dal.GetCategories();
        public List<FitBrandDto> GetBrands() => _dal.GetBrands();
        public FitProductSearchResultDto SearchProducts(FitProductSearchQuery query) => _dal.SearchProducts(query);
        public FitProductDetailDto? GetProductById(long productId) => _dal.GetProductById(productId);
        public FitStorefrontConfigDto GetStorefrontConfig() => _dal.GetStorefrontConfig();
        public FitCatalogueFiltersDto GetFilters(int? categoryId) => _dal.GetFilters(categoryId);
        public FitCompatibilityResultDto CheckCompatibility(long productId, long targetProductId) => _dal.CheckCompatibility(productId, targetProductId);
        public FitProductAlternativesDto GetAlternatives(long productId) => _dal.GetAlternatives(productId);
        public FitProductReviewSummaryDto GetReviews(long productId) => _dal.GetReviews(productId);
        public long AddReview(long productId, long customerId, string reviewerName, CreateProductReviewRequest request) => _dal.AddReview(productId, customerId, reviewerName, request);
        public List<FitProductQuestionDto> GetQuestions(long productId) => _dal.GetQuestions(productId);
        public long AddQuestion(long productId, long? customerId, string askerName, string questionText) => _dal.AddQuestion(productId, customerId, askerName, questionText);

        public ProductAskAIResponse AskAboutProduct(long productId, string question)
        {
            var p = _dal.GetProductById(productId);
            if (p == null)
            {
                return new ProductAskAIResponse { Answer = "Product not found in the database.", IsVerifiedData = false };
            }

            var q = question.ToLowerInvariant();
            var verifiedNote = p.IsVerified
                ? "This record is marked Verified in the catalogue."
                : "Note: This is a development/demo entry (Unverified) — verify manufacturer specs before production.";

            if (q.Contains("compatible"))
            {
                return new ProductAskAIResponse
                {
                    Answer = $"Use the Check Product Compatibility tool below to verify {p.ProductName} against your existing devices. {verifiedNote}",
                    IsVerifiedData = p.IsVerified
                };
            }

            if (q.Contains("alternative") || q.Contains("better"))
            {
                var alts = _dal.GetAlternatives(productId);
                var count = alts.Similar.Count + alts.Better.Count + alts.Budget.Count;
                return new ProductAskAIResponse
                {
                    Answer = count > 0
                        ? $"There are {alts.Better.Count} higher-tier and {alts.Budget.Count} budget alternatives in {p.CategoryName} listed in the Alternatives section below."
                        : $"No other active alternatives were found in {p.CategoryName}.",
                    IsVerifiedData = p.IsVerified
                };
            }

            if (q.Contains("warranty") || q.Contains("price") || q.Contains("stock"))
            {
                return new ProductAskAIResponse
                {
                    Answer = $"{p.ProductName} ({p.Sku}) is currently priced at ₹{p.Price:N0} with {p.StockQuantity} unit(s) in stock and {p.WarrantyMonths ?? 0} month(s) standard warranty. {verifiedNote}",
                    IsVerifiedData = p.IsVerified
                };
            }

            var specCount = p.Attributes.Count;
            var verifiedSpecs = p.Attributes.Count(a => a.IsVerified);
            return new ProductAskAIResponse
            {
                Answer = $"{p.ProductName} ({p.BrandName ?? p.CategoryName}) has {specCount} recorded specification(s) ({verifiedSpecs} verified) and {p.StockQuantity} unit(s) available at ₹{p.Price:N0}. {verifiedNote}",
                IsVerifiedData = p.IsVerified
            };
        }

        public FitCompareResponseDto CompareProducts(FitCompareRequest request)
        {
            var ids = (request?.ProductIds ?? new List<long>()).Distinct().Take(4).ToList();
            var products = _dal.GetProductsForComparison(ids);
            var response = new FitCompareResponseDto { Products = products };
            if (products.Count == 0) return response;

            response.IsMixedCategories = products.Select(p => p.CategoryId).Distinct().Count() > 1;
            response.LowestPriceProductId = products.OrderBy(p => p.Price).First().ProductId;
            response.HighestStockProductId = products.OrderByDescending(p => p.StockQuantity).First().ProductId;
            response.LongestWarrantyProductId = products.OrderByDescending(p => p.WarrantyMonths ?? 0).First().ProductId;

            // Build dynamic specification rows across all compared products
            var allKeys = products.SelectMany(p => p.Attributes.Select(a => a.AttributeKey))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(k => k)
                .ToList();

            foreach (var key in allKeys)
            {
                var row = new FitCompareSpecRowDto { AttributeKey = key };
                foreach (var p in products)
                {
                    var attr = p.Attributes.FirstOrDefault(a => string.Equals(a.AttributeKey, key, StringComparison.OrdinalIgnoreCase));
                    row.Values[p.ProductId] = attr != null
                        ? (string.IsNullOrWhiteSpace(attr.Unit) ? attr.AttributeValue : $"{attr.AttributeValue} {attr.Unit}")
                        : "Specification information not available.";
                }
                row.HasDifference = row.Values.Values.Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1;
                response.SpecRows.Add(row);
            }

            response.Alternatives = _dal.GetCompareAlternatives(ids);

            var lowest = products.First(p => p.ProductId == response.LowestPriceProductId);
            var highest = products.OrderByDescending(p => p.Price).First();
            var priceDiff = highest.Price - lowest.Price;

            response.AISummary = response.IsMixedCategories
                ? $"Comparing {products.Count} products across multiple categories. Common attributes (price, stock, warranty) are aligned below."
                : $"Comparing {products.Count} {products[0].CategoryName} product(s) from the live database. Prices range from ₹{lowest.Price:N0} ({lowest.ProductName}) to ₹{highest.Price:N0} ({highest.ProductName}).";

            response.PriceVsValueNote = priceDiff > 0
                ? $"{lowest.ProductName} is ₹{priceDiff:N0} lower in price than {highest.ProductName}. Verify whether extra specifications justify the higher price."
                : "All selected products are currently listed at the same price.";

            var unverifiedCount = products.Count(p => !p.IsVerified);
            response.LimitationsNote = unverifiedCount > 0
                ? $"{unverifiedCount} of {products.Count} selected product(s) are marked Demo Spec (Unverified). Missing hardware specs are disclosed as 'Specification information not available.'"
                : "All selected products are verified; check individual spec rows for any missing fields.";

            if (!string.IsNullOrWhiteSpace(request?.Requirement))
            {
                response.RequirementVerdict = EvaluateRequirement(products, request.Requirement);
            }

            return response;
        }

        public ProductAskAIResponse AskAboutComparison(FitCompareAskRequest request)
        {
            var ids = (request?.ProductIds ?? new List<long>()).Distinct().Take(4).ToList();
            var products = _dal.GetProductsForComparison(ids);
            if (products.Count == 0)
            {
                return new ProductAskAIResponse { Answer = "Please select at least one product to compare first.", IsVerifiedData = false };
            }

            var answer = EvaluateRequirement(products, request?.Question ?? string.Empty);
            return new ProductAskAIResponse { Answer = answer, IsVerifiedData = products.All(p => p.IsVerified) };
        }

        private static string EvaluateRequirement(List<FitProductDetailDto> products, string requirement)
        {
            var lower = requirement.ToLowerInvariant();
            var lowest = products.OrderBy(p => p.Price).First();
            var inStock = products.Where(p => p.StockQuantity > 0).ToList();

            if (lower.Contains("budget") || lower.Contains("cheap") || lower.Contains("price") || lower.Contains("worth"))
            {
                return $"{lowest.ProductName} is the lowest-priced option at ₹{lowest.Price:N0} ({lowest.StockQuantity} in stock). Detailed performance benchmarks are not recorded in the database to assert whether a higher price yields faster speed.";
            }

            if (lower.Contains(".net") || lower.Contains("visual studio") || lower.Contains("programming") || lower.Contains("coding"))
            {
                var laptops = products.Where(p => p.CategoryName.Contains("Laptop", StringComparison.OrdinalIgnoreCase)).ToList();
                if (laptops.Count == 0)
                {
                    return "None of the currently selected products are in the Laptops category. Add laptops to compare for .NET / Visual Studio development.";
                }
                var bestStock = laptops.OrderByDescending(p => p.StockQuantity).First();
                return $"Among your selected laptops, {bestStock.ProductName} (₹{bestStock.Price:N0}, {bestStock.StockQuantity} in stock) is available. Note: CPU/RAM specifications are not yet populated in the demo catalogue, so verify 16GB+ RAM before purchasing for Visual Studio.";
            }

            var availNote = inStock.Count > 0
                ? $"{inStock[0].ProductName} (₹{inStock[0].Price:N0}) is in stock with {inStock[0].StockQuantity} unit(s)."
                : "None of the selected products are currently in stock.";

            return $"Evaluated {products.Count} database product(s) against your requirement: {availNote} Any missing specifications are marked unavailable rather than assumed.";
        }

        public StorefrontOffersDto GetPublicOffers() => _dal.GetPublicOffers();

        public ValidateCouponResponseDto ValidateCoupon(string code, decimal orderAmount)
            => _dal.ValidateCoupon(code, orderAmount);
    }
}
